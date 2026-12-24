// Copyright (c) 2026 LanDen Labs - Dennis Lang

namespace WebCleanerNS.Core;

/// <summary>Where on a page a link was found.</summary>
public enum LinkZone { Start, Link, Image, Script, Style, Media, Frame }

public enum LinkState
{
    /// <summary>Listed only, not requested.</summary>
    NotChecked,
    Ok,
    Broken,
    /// <summary>The server refuses to answer now (too many requests, or busy), which says nothing about the link.</summary>
    Refused,
    /// <summary>Not a web address, such as mailto:, or the scan limit was reached.</summary>
    Ignored,
}

/// <summary>
/// A link found on a page of the site, and what happened when it was requested.
/// </summary>
public sealed record WebLink(Uri Url, string Page, LinkZone Zone)
{
    /// <summary>The link points into the scanned part of the site.</summary>
    public bool IsInSite { get; init; }
    public string Alt { get; init; } = "";
    public string Width { get; init; } = "";
    public string Height { get; init; } = "";

    public LinkState State { get; init; }
    public string Status { get; init; } = "";
    public long? Size { get; init; }
    public DateTime? ModifiedUtc { get; init; }
    /// <summary>The response is a file as stored on the server, so its size can be compared.</summary>
    public bool IsStatic { get; init; }
}
