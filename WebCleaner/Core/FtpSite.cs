// Copyright (c) 2026 LanDen Labs - Dennis Lang

using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using FluentFTP;

namespace WebCleanerNS.Core;

/// <summary>The FTP server's certificate cannot be verified. The user can choose to trust it.</summary>
public sealed class UntrustedCertificateException(string subject, string issuer, DateTime expires, string sha256, string problem)
    : Exception($"The certificate of the FTP server cannot be verified: {problem}")
{
    public string Subject { get; } = subject;
    public string Issuer { get; } = issuer;
    public DateTime Expires { get; } = expires;
    public string Sha256 { get; } = sha256;
}

/// <summary>
/// One FTP or FTPS connection. Paths are relative to the directory of the profile.
/// </summary>
public sealed class FtpSite : IAsyncDisposable
{
    private readonly AsyncFtpClient _client;
    private readonly string _directory;

    private FtpSite(AsyncFtpClient client, string directory) => (_client, _directory) = (client, directory);

    public static async Task<FtpSite> ConnectAsync(FtpProfile profile, CancellationToken cancellationToken)
    {
        (string host, int port) = profile.Endpoint;
        FtpConfig config = new()
        {
            EncryptionMode = profile.Security switch
            {
                FtpSecurity.ExplicitTls => FtpEncryptionMode.Explicit,
                FtpSecurity.ImplicitTls => FtpEncryptionMode.Implicit,
                _ => FtpEncryptionMode.None,
            },
            DataConnectionType = FtpDataConnectionType.AutoPassive,
            ConnectTimeout = 20_000,
            ReadTimeout = 30_000,
            DataConnectionConnectTimeout = 20_000,
            DataConnectionReadTimeout = 30_000,
            TimeConversion = FtpDate.UTC,
            RetryAttempts = 2,
            // FTP paths are not URL encoded; "100%25.txt" is a file name like any other.
            SanitizeUrlEncoding = false,
        };

        AsyncFtpClient client = new(host, profile.User, profile.Password, port, config);
        UntrustedCertificateException? untrusted = null;
        client.ValidateCertificate += (_, e) =>
        {
            using X509Certificate2 certificate = X509CertificateLoader.LoadCertificate(e.Certificate.GetRawCertData());
            string sha256 = certificate.GetCertHashString(HashAlgorithmName.SHA256);
            e.Accept = e.PolicyErrors == SslPolicyErrors.None
                || sha256.Equals(profile.TrustedCertificate, StringComparison.OrdinalIgnoreCase);
            if (!e.Accept)
            {
                untrusted = new UntrustedCertificateException(certificate.Subject, certificate.Issuer, certificate.NotAfter,
                    sha256, e.PolicyErrors.ToString());
            }
        };

        try
        {
            await client.Connect(cancellationToken).ConfigureAwait(false);
            return new FtpSite(client, profile.Directory.Trim().Replace('\\', '/').TrimEnd('/'));
        }
        catch (Exception)
        {
            await client.DisposeAsync().ConfigureAwait(false);
            if (untrusted is not null)
                throw untrusted;
            throw;
        }
    }

    /// <summary>Inventory of the site. Links are not followed: hosting accounts often have one that loops (www -> public_html).</summary>
    public static IAsyncEnumerable<IReadOnlyList<SiteFile>> ScanAsync(FtpProfile profile, CancellationToken cancellationToken) =>
        Batcher.RunAsync<SiteFile>(async (writer, token) =>
        {
            await using FtpSite site = await ConnectAsync(profile, token).ConfigureAwait(false);
            string root = site._directory;
            if (root.Length != 0 && !await site._client.DirectoryExists(root, token).ConfigureAwait(false))
                throw new DirectoryNotFoundException($"The FTP server has no directory \"{root}\".");

            Queue<string> directories = new([""]);
            while (directories.TryDequeue(out string? directory))
            {
                token.ThrowIfCancellationRequested();
                string serverDirectory = directory.Length == 0 ? root : site.ServerPath(directory);
                FtpListItem[] items = await site._client
                    .GetListing(serverDirectory, FtpListOption.AllFiles, token).ConfigureAwait(false);
                foreach (FtpListItem item in items)
                {
                    if (item.Name is "." or ".." or "")
                        continue;
                    string path = SitePath.Combine(directory, item.Name);
                    if (item.Type == FtpObjectType.Directory)
                        directories.Enqueue(path);
                    else if (item.Type == FtpObjectType.File)
                        writer.TryWrite(new SiteFile(path, item.Size, ValidDate(item.Modified)));
                }
            }
        }, cancellationToken);

    /// <summary>Current size and date of a file, or null when there is no such file.</summary>
    public async Task<SiteFile?> FindAsync(string path, CancellationToken cancellationToken)
    {
        string serverPath = ServerPath(path);
        if (!await _client.FileExists(serverPath, cancellationToken).ConfigureAwait(false))
            return null;
        long size = await _client.GetFileSize(serverPath, -1, cancellationToken).ConfigureAwait(false);
        DateTime modified = await _client.GetModifiedTime(serverPath, cancellationToken).ConfigureAwait(false);
        return new SiteFile(path, size, ValidDate(modified));
    }

    public async Task DownloadAsync(string path, Stream target, CancellationToken cancellationToken)
    {
        if (!await _client.DownloadStream(target, ServerPath(path), token: cancellationToken).ConfigureAwait(false))
            throw new IOException($"Could not download {path}.");
    }

    /// <summary>
    /// Write a file in place, which keeps its permissions on the server (scripts must stay executable), and check its size.
    /// </summary>
    public async Task UploadAsync(string localPath, string path, CancellationToken cancellationToken)
    {
        string serverPath = ServerPath(path);
        FtpStatus status = await _client.UploadFile(localPath, serverPath, FtpRemoteExists.Overwrite, createRemoteDir: true,
            token: cancellationToken).ConfigureAwait(false);
        long expected = new FileInfo(localPath).Length;
        long actual = await _client.GetFileSize(serverPath, -1, cancellationToken).ConfigureAwait(false);
        if (status != FtpStatus.Success || (actual >= 0 && actual != expected))
            throw new IOException($"Upload of {path} is incomplete: the server has {actual:N0} of {expected:N0} bytes.");
    }

    /// <summary>Set the date of a file. Not all servers support it; then the date stays the time of the upload.</summary>
    public async Task<bool> TrySetModifiedAsync(string path, DateTime modifiedUtc, CancellationToken cancellationToken)
    {
        try
        {
            await _client.SetModifiedTime(ServerPath(path), modifiedUtc, cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (FluentFTP.Exceptions.FtpException)
        {
            return false;
        }
    }

    public ValueTask DisposeAsync() => _client.DisposeAsync();

    private string ServerPath(string path) => SitePath.Combine(_directory, path);

    private static DateTime? ValidDate(DateTime date) => date.Year > 1970 ? DateTime.SpecifyKind(date, DateTimeKind.Utc) : null;
}
