// Copyright (c) 2026 LanDen Labs - Dennis Lang

using System.Globalization;

namespace WebCleanerNS;

/// <summary>
/// Texts shown in lists.
/// </summary>
internal static class Format
{
    public const string DatePattern = "yyyy-MM-dd HH:mm:ss";

    public static string Size(long? size) => size?.ToString("N0") ?? "";

    /// <summary>Local time.</summary>
    public static string Date(DateTime? utc) => utc?.ToLocalTime().ToString(DatePattern, CultureInfo.InvariantCulture) ?? "";
}
