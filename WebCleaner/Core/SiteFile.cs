// Copyright (c) 2026 LanDen Labs - Dennis Lang

namespace WebCleanerNS.Core;

/// <summary>
/// One file of the local or FTP inventory. The path is relative to the scanned root and uses forward slashes.
/// </summary>
public sealed record SiteFile(string Path, long Size, DateTime? ModifiedUtc);

/// <summary>What the web server says about a file.</summary>
public enum WebPresence { Exists, Missing, Unknown }

/// <summary>
/// One file of the web inventory. The size is only known for static content: the server rewrites pages
/// (server side includes, PHP), so their transferred size says nothing about the file on disk.
/// </summary>
public sealed record WebFile(string Path, WebPresence Presence, string Status, long? Size, DateTime? ModifiedUtc, bool IsLinked);
