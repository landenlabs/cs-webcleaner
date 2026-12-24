// Copyright (c) 2026 LanDen Labs - Dennis Lang

using System.IO.Enumeration;

namespace WebCleanerNS.Core;

/// <summary>
/// Inventory of a local directory.
/// </summary>
public static class LocalScanner
{
    public static IAsyncEnumerable<IReadOnlyList<SiteFile>> ScanAsync(string root, bool recurse, CancellationToken cancellationToken)
    {
        root = Path.GetFullPath(root);
        if (!Directory.Exists(root))
            throw new DirectoryNotFoundException($"Directory not found: {root}");

        return Batcher.RunAsync<SiteFile>((writer, token) =>
        {
            EnumerationOptions options = new()
            {
                RecurseSubdirectories = recurse,
                IgnoreInaccessible = true,
                AttributesToSkip = FileAttributes.None,
            };
            FileSystemEnumerable<SiteFile> files = new(root, ToSiteFile, options)
            {
                ShouldIncludePredicate = (ref FileSystemEntry entry) => !entry.IsDirectory,
                // Links to directories can loop.
                ShouldRecursePredicate = (ref FileSystemEntry entry) => (entry.Attributes & FileAttributes.ReparsePoint) == 0,
            };

            foreach (SiteFile file in files)
            {
                token.ThrowIfCancellationRequested();
                writer.TryWrite(file);
            }
            return Task.CompletedTask;
        }, cancellationToken);

        SiteFile ToSiteFile(ref FileSystemEntry entry) =>
            new(SitePath.FromLocal(root, entry.ToFullPath()), entry.Length, entry.LastWriteTimeUtc.UtcDateTime);
    }
}
