// Copyright (c) 2026 LanDen Labs - Dennis Lang

namespace WebCleanerNS.Core;

public enum CompareStatus
{
    Same,
    /// <summary>Different size; the local file has the later date.</summary>
    LocalNewer,
    /// <summary>Different size; the remote file has the later date.</summary>
    RemoteNewer,
    /// <summary>Different, but the dates do not tell which one is newer.</summary>
    Different,
    LocalOnly,
    RemoteOnly,
    /// <summary>The names differ only in upper/lower case: one file on Windows, two on most web servers.</summary>
    CaseDiffers,
    /// <summary>A page links to a file that does not exist anywhere.</summary>
    BrokenLink,
    /// <summary>The site was crawled and no page links to this file.</summary>
    NotLinked,
    /// <summary>The file is on both sides, but the web server does not tell its size.</summary>
    Unknown,
    /// <summary>Only one source was scanned.</summary>
    NotCompared,
}

public sealed record CompareRow(string Path, SiteFile? Local, SiteFile? Ftp, WebFile? Web, CompareStatus Status, bool IsVerified)
{
    /// <summary>Name on the server, when it differs from Path in case.</summary>
    public string? RemotePath { get; init; }
}

/// <summary>
/// Matches the local, FTP and web inventories by path.
/// </summary>
public static class SiteComparer
{
    /// <summary>FTP listings may round dates to minutes.</summary>
    private static readonly TimeSpan DateTolerance = TimeSpan.FromMinutes(1);

    private static readonly string[] DefaultDocuments = ["index.html", "index.htm", "index.php", "default.html", "default.htm"];

    public static List<CompareRow> Compare(SiteData data, bool useLocal = true, bool useFtp = true, bool useWeb = true)
    {
        Dictionary<string, SiteFile>? local = useLocal ? data.Local : null;
        Dictionary<string, SiteFile>? ftp = useFtp ? data.Ftp : null;
        Dictionary<string, WebFile>? web = useWeb ? ResolveDirectories(data.Web, local, ftp) : null;

        SortedSet<string> paths = new(StringComparer.Ordinal);
        paths.UnionWith(local?.Keys ?? Enumerable.Empty<string>());
        paths.UnionWith(ftp?.Keys ?? Enumerable.Empty<string>());
        paths.UnionWith(web?.Keys ?? Enumerable.Empty<string>());

        List<CompareRow> rows = new(paths.Count);
        foreach (string path in paths)
        {
            SiteFile? localFile = local?.GetValueOrDefault(path);
            SiteFile? ftpFile = ftp?.GetValueOrDefault(path);
            WebFile? webFile = web?.GetValueOrDefault(path);
            bool? verified = data.Verified.TryGetValue(path, out bool same) ? same : null;
            CompareStatus status = GetStatus(localFile, ftpFile, webFile, local is not null, ftp is not null, web is not null, data.IsWebCrawled, verified);
            rows.Add(new CompareRow(path, localFile, ftpFile, webFile, status, verified is not null));
        }
        return MergeCaseDifferences(rows);
    }

    private static CompareStatus GetStatus(SiteFile? local, SiteFile? ftp, WebFile? web, bool hasLocal, bool hasFtp, bool hasWeb,
        bool isCrawled, bool? verified)
    {
        if ((hasLocal ? 1 : 0) + (hasFtp ? 1 : 0) + (hasWeb ? 1 : 0) < 2)
            return CompareStatus.NotCompared;

        if (local is null && ftp is null)
            return web!.Presence == WebPresence.Missing ? CompareStatus.BrokenLink : CompareStatus.RemoteOnly;

        if (!hasLocal)      // FTP and web show the same server; what is left to find are the files nobody links to
            return web is { Presence: not WebPresence.Exists } ? CompareStatus.Unknown : NotLinkedOr(web?.IsLinked == true, CompareStatus.Same);

        if (hasFtp)         // FTP sees the files themselves, so it decides
        {
            if (local is null)
                return CompareStatus.RemoteOnly;
            return ftp is null ? CompareStatus.LocalOnly
                : GetStatus(local, ftp.Size, ftp.ModifiedUtc, verified);
        }

        if (web is null)
            return NotLinkedOr(false, CompareStatus.NotCompared);
        return web switch
        {
            { Presence: WebPresence.Missing } => CompareStatus.LocalOnly,
            { Presence: WebPresence.Unknown } or { Size: null } => CompareStatus.Unknown,
            _ => GetStatus(local!, web.Size.Value, web.ModifiedUtc, verified),
        };

        CompareStatus NotLinkedOr(bool isLinked, CompareStatus otherwise) => isCrawled && !isLinked ? CompareStatus.NotLinked : otherwise;
    }

    private static CompareStatus GetStatus(SiteFile local, long remoteSize, DateTime? remoteDate, bool? verified)
    {
        if (verified ?? local.Size == remoteSize)
            return CompareStatus.Same;
        TimeSpan? localIsNewerBy = local.ModifiedUtc - remoteDate;
        return localIsNewerBy > DateTolerance ? CompareStatus.LocalNewer
            : localIsNewerBy < -DateTolerance ? CompareStatus.RemoteNewer
            : CompareStatus.Different;
    }

    /// <summary>A link to "photos/" shows photos/index.html; use that name when the file is known.</summary>
    private static Dictionary<string, WebFile>? ResolveDirectories(Dictionary<string, WebFile>? web,
        Dictionary<string, SiteFile>? local, Dictionary<string, SiteFile>? ftp)
    {
        if (web is null)
            return null;
        Dictionary<string, WebFile> result = new(StringComparer.Ordinal);
        foreach (WebFile file in web.Values)
        {
            string directory = file.Path;
            if (directory.Length != 0 && !directory.EndsWith('/'))
            {
                // "photos" without a slash redirects to "photos/"
                if (Path.GetExtension(directory).Length != 0 || IsKnown(directory))
                {
                    Add(file);
                    continue;
                }
                directory += "/";
            }
            string? document = DefaultDocuments.Select(name => directory + name).FirstOrDefault(IsKnown);
            Add(document is null ? file with { Path = file.Path.Length == 0 ? "/" : file.Path } : file with { Path = document });
        }
        return result;

        bool IsKnown(string path) => local?.ContainsKey(path) == true || ftp?.ContainsKey(path) == true;

        void Add(WebFile file)
        {
            if (result.TryGetValue(file.Path, out WebFile? other))
            {
                WebFile better = file.Presence == WebPresence.Exists && (other.Presence != WebPresence.Exists || other.Size is null) ? file : other;
                file = better with { IsLinked = file.IsLinked || other.IsLinked };
            }
            result[file.Path] = file;
        }
    }

    /// <summary>
    /// Combine a file that is only local with one that is only remote when just the case of the name differs.
    /// </summary>
    private static List<CompareRow> MergeCaseDifferences(List<CompareRow> rows)
    {
        ILookup<string, CompareRow> withoutLocal = rows
            .Where(row => row.Status is CompareStatus.RemoteOnly or CompareStatus.BrokenLink)
            .ToLookup(row => row.Path, StringComparer.OrdinalIgnoreCase);
        if (withoutLocal.Count == 0)
            return rows;

        HashSet<CompareRow> merged = new(ReferenceEqualityComparer.Instance);
        List<CompareRow> result = new(rows.Count);
        foreach (CompareRow row in rows)
        {
            if (row is { Local: not null, Status: CompareStatus.LocalOnly or CompareStatus.NotLinked }
                && withoutLocal[row.Path].FirstOrDefault(other => !merged.Contains(other)) is { } remote)
            {
                merged.Add(remote);
                result.Add(row with
                {
                    Ftp = remote.Ftp,
                    Web = remote.Web ?? row.Web,
                    Status = CompareStatus.CaseDiffers,
                    RemotePath = remote.Path,
                });
            }
            else
            {
                result.Add(row);
            }
        }
        result.RemoveAll(merged.Contains);
        return result;
    }
}
