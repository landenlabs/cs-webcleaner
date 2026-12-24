// Copyright (c) 2026 LanDen Labs - Dennis Lang

namespace WebCleanerNS;

/// <summary>
/// Main program for WebCleaner
///
/// Author: Dennis Lang - 2011
/// https://landenlabs.com/
/// </summary>
internal static class Program
{
    /// <summary>"WebCleaner v2.0.0"</summary>
    public static string NameAndVersion => $"{Application.ProductName} v{Application.ProductVersion.Split('+')[0]}";

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
