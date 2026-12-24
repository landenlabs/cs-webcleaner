<!-- Copyright (c) 2026 LanDen Labs - Dennis Lang -->
### C# WebCleaner - compare and sync a web site with a local copy <!-- VERSION -->v2.0.0 - <!-- DATE -->24-Dec-2026

## Author / credits
![LanDen Labs](screens/landenlabs.webp)

Author:
  Dennis Lang 2009-2026
  https://landenlabs.com

## Description

WebCleaner takes an inventory of a web site in up to three ways, compares them by path and copies the files that differ.

| Panel | Source | What it finds |
| --- | --- | --- |
| **Web Scan** | HTTP | Follows the links of the site, and checks the links to other sites |
| **FTP Scan** | FTP or FTPS | All files on the server |
| **Disk Scan** | Local directory | All files of the local copy |

![Main window](screens/main.png)

### Features include:
 * List and tree view of every scan, sortable, with CSV export
 * Broken link report
 * Compare any two sources, or all three
 * Finds files that no page links to, and names that differ only in upper/lower case
 * Download and upload the selected files
 * All scans can be aborted, and run without blocking the window

## Usage

1. Enter the address of the site, such as `https://landenlabs.com`, and press **Web Scan**.
2. Press **Config** to enter the FTP server, user, password and directory, then **FTP Scan**.
3. Enter the local directory and press **Disk Scan**.
4. Press **Compare**. Two of the three scans are enough.

The three panels start with the same width; drag the bars between them to change it. The **WEB**, **FTP** and **Local** buttons hide a panel.

### Compare window

![Compare window](screens/compare.png)

| Button | Action |
| --- | --- |
| **Check on web** | Ask the web server for every known file, whether or not a page links to it |
| **Verify content** | Compare the content of the selected files, not only the size |
| **Download selected** | Copy from the site to the local directory |
| **Upload selected** | Copy from the local directory to the site, by FTP |

Sync is careful:
 * It asks first, and never deletes a file.
 * A file that is replaced is first saved in `%LOCALAPPDATA%\WebCleaner\backup`.
 * A file that changed since the scan is skipped.

### Good to know
 * Files are compared by **size**. The date only tells which one is newer. An edit that keeps the size shows as *Same* until you use **Verify content**.
 * Without FTP, the web server is all there is to go by. It does not tell the size of pages it generates (PHP, server-side includes), so these show as *Unknown* and are never downloaded over HTTP.
 * Some servers refuse requests with `429 Too Many Requests`. These links are listed as *refused*, not as broken.
 * FTP without TLS sends the password unencrypted. TLS is the default; a certificate that is not trusted has to be confirmed once.
 * Settings are in the registry under `HKEY_CURRENT_USER\Software\WebCleaner`. FTP passwords are encrypted for your Windows account.

## Requirements
 * Windows 10 or 11, 64-bit
 * [.NET 11 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/11.0)
 * [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) for the page preview and the report; part of Windows 11

## Build

With the .NET 11 SDK:

```
dotnet build WebCleaner.sln
build.bat c:\my\bin
```

`build.bat` makes a single `WebCleaner.exe` and copies it to the given directory, or to `%BINDIR%`.

Libraries: [AngleSharp](https://github.com/AngleSharp/AngleSharp) (MIT), [FluentFTP](https://github.com/robinrodricks/FluentFTP) (MIT), [WebView2](https://www.nuget.org/packages/Microsoft.Web.WebView2) (Microsoft).

## About

![About](screens/about.png)

## License

Copyright (c) 2026 LanDen Labs - Dennis Lang

[Apache License 2.0](LICENSE)
