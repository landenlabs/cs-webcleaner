// Copyright (c) 2026 LanDen Labs - Dennis Lang

using System.ComponentModel;
using System.Diagnostics;

namespace WebCleanerNS;

/// <summary>
/// Starts other programs.
/// </summary>
internal static class Shell
{
    /// <summary>Open a web page in the default browser. Links come from web pages, so nothing else is started.</summary>
    public static void OpenUrl(IWin32Window owner, string url)
    {
        if (Uri.TryCreate(url, UriKind.Absolute, out Uri? uri) && uri.Scheme is "http" or "https")
            Start(owner, new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
        else
            MessageBox.Show(owner, $"Not a web address: {url}", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    /// <summary>Show a file in Explorer.</summary>
    public static void ShowInExplorer(IWin32Window owner, string path) =>
        Start(owner, new ProcessStartInfo("explorer.exe", $"/select,\"{path}\""));

    private static void Start(IWin32Window owner, ProcessStartInfo info)
    {
        try
        {
            using Process? process = Process.Start(info);
        }
        catch (Exception ex) when (ex is Win32Exception or IOException)
        {
            MessageBox.Show(owner, ex.Message, Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
