// Copyright (c) 2026 LanDen Labs - Dennis Lang

namespace WebCleanerNS.Core;

/// <summary>
/// The latest inventory of each source. Null means that the source was not scanned.
/// Only used on the UI thread.
/// </summary>
public sealed class SiteData
{
    public string LocalRoot { get; private set; } = "";
    public Dictionary<string, SiteFile>? Local { get; private set; }

    public FtpProfile? FtpProfile { get; private set; }
    public Dictionary<string, SiteFile>? Ftp { get; private set; }

    public Uri? WebBase { get; private set; }
    public Dictionary<string, WebFile>? Web { get; private set; }
    /// <summary>The links were followed, so a file without a link really has none.</summary>
    public bool IsWebCrawled { get; private set; }

    /// <summary>Result of comparing content byte by byte: true when local and remote are identical.</summary>
    public Dictionary<string, bool> Verified { get; } = new(StringComparer.Ordinal);

    /// <summary>An inventory was replaced or a file in it changed.</summary>
    public event EventHandler? Changed;

    public void SetLocal(string root, IEnumerable<SiteFile>? files)
    {
        LocalRoot = root;
        Local = ToDictionary(files);
        Verified.Clear();
        OnChanged();
    }

    public void SetFtp(FtpProfile? profile, IEnumerable<SiteFile>? files)
    {
        FtpProfile = profile;
        Ftp = ToDictionary(files);
        Verified.Clear();
        OnChanged();
    }

    public void SetWeb(Uri? baseUrl, Dictionary<string, WebFile>? files, bool isCrawled)
    {
        IsWebCrawled = isCrawled;
        WebBase = baseUrl;
        Web = files;
        Verified.Clear();
        OnChanged();
    }

    public void OnChanged() => Changed?.Invoke(this, EventArgs.Empty);

    private static Dictionary<string, SiteFile>? ToDictionary(IEnumerable<SiteFile>? files)
    {
        if (files is null)
            return null;
        Dictionary<string, SiteFile> result = new(StringComparer.Ordinal);
        foreach (SiteFile file in files)
            result[file.Path] = file;
        return result;
    }
}
