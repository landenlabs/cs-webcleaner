// Copyright (c) 2026 LanDen Labs - Dennis Lang

using System.Buffers;

namespace WebCleanerNS.Core;

/// <summary>
/// Conversions between local paths, server paths and URLs.
/// </summary>
public static class SitePath
{
    private static readonly SearchValues<char> InvalidNameChars = SearchValues.Create(Path.GetInvalidFileNameChars());

    private static readonly HashSet<string> ReservedNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "CON", "PRN", "AUX", "NUL",
        "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
        "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9",
    };

    /// <summary>Path of a local file relative to root, with forward slashes.</summary>
    public static string FromLocal(string root, string fullPath) =>
        Path.GetRelativePath(root, fullPath).Replace('\\', '/');

    /// <summary>
    /// Full local path of a site file. Paths come from a server, so anything that is not a plain name below root is refused.
    /// </summary>
    public static string ToLocal(string root, string relativePath)
    {
        foreach (string name in relativePath.Split('/'))
        {
            if (name.Length == 0 || name is "." or ".." || name.EndsWith('.') || name.EndsWith(' ')
                || name.AsSpan().ContainsAny(InvalidNameChars)
                || ReservedNames.Contains(name.Split('.')[0].TrimEnd()))
            {
                throw new IOException($"\"{relativePath}\" is not a valid Windows file name.");
            }
        }

        return Path.GetFullPath(Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar)));
    }

    /// <summary>Join an FTP directory and a relative path.</summary>
    public static string Combine(string directory, string relativePath) =>
        directory.Length == 0 ? relativePath : $"{directory.TrimEnd('/')}/{relativePath}";

    /// <summary>The directory of a page: everything up to the last slash.</summary>
    public static Uri BaseOf(Uri page) => new(page, ".");

    /// <summary>True when url is on the site that starts at baseUrl. http/https and a leading "www." make no difference.</summary>
    public static bool IsInSite(Uri baseUrl, Uri url) =>
        IsWeb(url)
        && SiteHost(url).Equals(SiteHost(baseUrl), StringComparison.OrdinalIgnoreCase)
        && PathOf(url).StartsWith(PathOf(baseUrl), StringComparison.Ordinal);

    public static bool IsWeb(Uri url) => url.Scheme == Uri.UriSchemeHttp || url.Scheme == Uri.UriSchemeHttps;

    /// <summary>
    /// Path of url relative to baseUrl, without query. Empty or ending in a slash when url is a directory.
    /// Null when url is not part of the site.
    /// </summary>
    public static string? FromUrl(Uri baseUrl, Uri url) =>
        IsInSite(baseUrl, url) ? Uri.UnescapeDataString(PathOf(url)[PathOf(baseUrl).Length..]) : null;

    public static Uri ToUrl(Uri baseUrl, string relativePath) =>
        new(baseUrl, "./" + string.Join('/', relativePath.Split('/').Select(Uri.EscapeDataString)));

    /// <summary>Same key for http and https, with and without "www.", without repeated slashes and without fragment.</summary>
    public static string UrlKey(Uri url)
    {
        string port = url.IsDefaultPort ? "" : ":" + url.Port;
        return $"//{SiteHost(url).ToLowerInvariant()}{port}{PathOf(url)}{url.Query}";
    }

    /// <summary>Web servers read "//photos///a.jpg" as "/photos/a.jpg".</summary>
    private static string PathOf(Uri url)
    {
        string path = url.AbsolutePath;
        while (path.Contains("//", StringComparison.Ordinal))
            path = path.Replace("//", "/", StringComparison.Ordinal);
        return path;
    }

    private static string SiteHost(Uri url) =>
        url.Host.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ? url.Host[4..] : url.Host;
}
