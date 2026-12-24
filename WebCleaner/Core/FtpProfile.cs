// Copyright (c) 2026 LanDen Labs - Dennis Lang

namespace WebCleanerNS.Core;

public enum FtpSecurity
{
    /// <summary>FTPS: plain connect, then switch to TLS before the login (port 21).</summary>
    ExplicitTls,
    /// <summary>FTPS: TLS from the start (port 990).</summary>
    ImplicitTls,
    /// <summary>Plain FTP. Password and files are sent unencrypted.</summary>
    None,
}

/// <summary>
/// How to reach a site by FTP.
/// </summary>
public sealed record FtpProfile
{
    public string Name { get; init; } = "";
    /// <summary>Host name or address, optionally with a port: "ftp.example.com" or "ftp.example.com:2121".</summary>
    public string Server { get; init; } = "";
    public string User { get; init; } = "";
    public string Password { get; init; } = "";
    /// <summary>Server directory that holds the root of the web site, such as "public_html".</summary>
    public string Directory { get; init; } = "";
    public FtpSecurity Security { get; init; }
    /// <summary>SHA-256 of a certificate the user accepted although it could not be verified.</summary>
    public string TrustedCertificate { get; init; } = "";

    public (string Host, int Port) Endpoint
    {
        get
        {
            string server = Server.Trim();
            int scheme = server.IndexOf("://", StringComparison.Ordinal);
            if (scheme >= 0)
                server = server[(scheme + 3)..];
            server = server.TrimEnd('/');

            int colon = server.LastIndexOf(':');
            return colon > 0 && server.IndexOf(':') == colon && int.TryParse(server[(colon + 1)..], out int port)
                ? (server[..colon], port)
                : (server, 0);      // 0 = default port
        }
    }

    // The default would print the password.
    public override string ToString() => $"{Name} ({User}@{Server}/{Directory})";
}
