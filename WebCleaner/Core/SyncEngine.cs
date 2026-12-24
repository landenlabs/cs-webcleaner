// Copyright (c) 2026 LanDen Labs - Dennis Lang

namespace WebCleanerNS.Core;

public enum SyncAction { Download, Upload, Verify }

/// <summary>Outcome for one file. File is its new state, IsSame the outcome of a verification.</summary>
public sealed record SyncResult(CompareRow Row, string? Error, SiteFile? File = null, bool? IsSame = null);

/// <summary>
/// Copies files between the local directory and the site, and compares their content.
/// Files are never deleted. A file that gets replaced is first copied to a backup directory.
/// </summary>
public sealed class SyncEngine
{
    private readonly string _localRoot;
    private readonly FtpProfile? _ftpProfile;
    private readonly Uri? _webBase;

    /// <summary>Receives the replaced files, one directory per run.</summary>
    public string BackupDirectory { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WebCleaner", "backup",
        DateTime.Now.ToString("yyyy-MM-dd_HHmmss"));

    /// <param name="ftpProfile">Null to read from the web site instead.</param>
    public SyncEngine(string localRoot, FtpProfile? ftpProfile, Uri? webBase)
    {
        if (ftpProfile is null && webBase is null)
            throw new ArgumentException("A remote site is required.");
        (_localRoot, _ftpProfile, _webBase) = (localRoot, ftpProfile, webBase);
    }

    /// <summary>Process the rows in order. A failure is reported for its file and does not stop the others.</summary>
    public IAsyncEnumerable<IReadOnlyList<SyncResult>> RunAsync(SyncAction action, IReadOnlyList<CompareRow> rows, CancellationToken cancellationToken) =>
        Batcher.RunAsync<SyncResult>(async (writer, token) =>
        {
            await using FtpSite? ftp = _ftpProfile is null ? null : await FtpSite.ConnectAsync(_ftpProfile, token).ConfigureAwait(false);
            foreach (CompareRow row in rows)
            {
                token.ThrowIfCancellationRequested();
                SyncResult result;
                try
                {
                    result = action switch
                    {
                        SyncAction.Download => await DownloadAsync(ftp, row, token).ConfigureAwait(false),
                        SyncAction.Upload => await UploadAsync(ftp, row, token).ConfigureAwait(false),
                        _ => await VerifyAsync(ftp, row, token).ConfigureAwait(false),
                    };
                }
                catch (Exception ex) when (!token.IsCancellationRequested)
                {
                    result = new SyncResult(row, ex.InnerException is null ? ex.Message : $"{ex.Message} {ex.InnerException.Message}");
                }
                writer.TryWrite(result);
            }
        }, cancellationToken);

    private async Task<SyncResult> DownloadAsync(FtpSite? ftp, CompareRow row, CancellationToken token)
    {
        string target = SitePath.ToLocal(_localRoot, row.Path);
        CheckLocalUnchanged(row, target);

        // Complete the download before touching the existing file.
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        string temporary = $"{target}.{Guid.NewGuid():N}.tmp";
        try
        {
            await using (FileStream stream = new(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
                await ReadRemoteAsync(ftp, row, stream, token).ConfigureAwait(false);

            if ((ftp is null ? row.Web?.ModifiedUtc : row.Ftp?.ModifiedUtc) is { } modified)
                File.SetLastWriteTimeUtc(temporary, modified);
            if (row.Local is not null)
                File.Copy(target, BackupPath("local", row.Path), overwrite: true);
            File.Move(temporary, target, overwrite: row.Local is not null);
        }
        finally
        {
            File.Delete(temporary);     // does nothing after the move
        }
        return new SyncResult(row, null, LocalFile(row.Path, target));
    }

    private async Task<SyncResult> UploadAsync(FtpSite? ftp, CompareRow row, CancellationToken token)
    {
        if (ftp is null)
            throw new InvalidOperationException("Uploading needs FTP.");
        string source = SitePath.ToLocal(_localRoot, row.Path);
        CheckLocalUnchanged(row, source);

        SiteFile? existing = await ftp.FindAsync(row.Path, token).ConfigureAwait(false);
        if (existing?.Size != row.Ftp?.Size)
            throw new IOException("The file on the server changed since the scan. Scan again.");
        if (existing is not null)
        {
            await using FileStream backup = new(BackupPath("remote", row.Path), FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);
            await ftp.DownloadAsync(row.Path, backup, token).ConfigureAwait(false);
        }

        await ftp.UploadAsync(source, row.Path, token).ConfigureAwait(false);
        SiteFile local = LocalFile(row.Path, source);
        bool dated = await ftp.TrySetModifiedAsync(row.Path, local.ModifiedUtc!.Value, token).ConfigureAwait(false);
        return new SyncResult(row, null, dated ? local : local with { ModifiedUtc = DateTime.UtcNow });
    }

    private async Task<SyncResult> VerifyAsync(FtpSite? ftp, CompareRow row, CancellationToken token)
    {
        string localPath = SitePath.ToLocal(_localRoot, row.Path);
        await using FileStream local = new(localPath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true);
        await using CompareStream compare = new(local);
        await ReadRemoteAsync(ftp, row, compare, token).ConfigureAwait(false);
        return new SyncResult(row, null, IsSame: compare.IsSame);
    }

    private async Task ReadRemoteAsync(FtpSite? ftp, CompareRow row, Stream target, CancellationToken token)
    {
        if (ftp is not null)
            await ftp.DownloadAsync(row.Path, target, token).ConfigureAwait(false);
        else
            await WebSite.DownloadAsync(SitePath.ToUrl(_webBase!, row.Path), target, token).ConfigureAwait(false);
    }

    private static void CheckLocalUnchanged(CompareRow row, string fullPath)
    {
        FileInfo info = new(fullPath);
        bool unchanged = row.Local is null ? !info.Exists
            : info.Exists && info.Length == row.Local.Size && info.LastWriteTimeUtc == row.Local.ModifiedUtc;
        if (!unchanged)
            throw new IOException("The local file changed since the scan. Scan again.");
    }

    private string BackupPath(string side, string path)
    {
        string backup = SitePath.ToLocal(Path.Combine(BackupDirectory, side), path);
        Directory.CreateDirectory(Path.GetDirectoryName(backup)!);
        return backup;
    }

    private static SiteFile LocalFile(string path, string fullPath)
    {
        FileInfo info = new(fullPath);
        return new SiteFile(path, info.Length, info.LastWriteTimeUtc);
    }

    /// <summary>Compares what is written to it with another stream, without storing it.</summary>
    private sealed class CompareStream(Stream expected) : Stream
    {
        private readonly byte[] _buffer = new byte[81920];
        private bool _differs;
        private long _length;

        public bool IsSame => !_differs && _length == expected.Length;

        public override void Write(ReadOnlySpan<byte> data)
        {
            _length += data.Length;
            while (!_differs && data.Length > 0)
            {
                Span<byte> chunk = _buffer.AsSpan(0, Math.Min(data.Length, _buffer.Length));
                int count = expected.ReadAtLeast(chunk, chunk.Length, throwOnEndOfStream: false);
                _differs = !data[..chunk.Length].SequenceEqual(chunk[..count]);
                data = data[chunk.Length..];
            }
        }

        public override void Write(byte[] buffer, int offset, int count) => Write(buffer.AsSpan(offset, count));
        public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        {
            Write(buffer.AsSpan(offset, count));
            return Task.CompletedTask;
        }
        public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
        {
            Write(buffer.Span);
            return ValueTask.CompletedTask;
        }

        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => _length;
        public override long Position { get => _length; set => throw new NotSupportedException(); }
        public override void Flush() { }
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
    }
}
