// Copyright (c) 2026 LanDen Labs - Dennis Lang

using System.Text;

namespace WebCleanerNS;

/// <summary>
/// Saves a list as a CSV file.
/// </summary>
internal static class CsvExport
{
    /// <summary>Ask for a file name and save the rows. Returns the file name, or null when canceled or failed.</summary>
    public static string? Export(IWin32Window owner, string title, IEnumerable<string> headers, IEnumerable<IEnumerable<string>> rows)
    {
        using SaveFileDialog dialog = new() { Title = title, DefaultExt = "csv", Filter = "CSV|*.csv|Any|*.*" };
        if (dialog.ShowDialog(owner) != DialogResult.OK)
            return null;

        try
        {
            // With a byte order mark, so that Excel recognizes UTF-8
            using StreamWriter writer = new(dialog.FileName, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            writer.WriteLine(ToLine(headers));
            foreach (IEnumerable<string> row in rows)
                writer.WriteLine(ToLine(row));
            return dialog.FileName;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(owner, ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }
    }

    public static string? Export(IWin32Window owner, string title, ListView listView) =>
        Export(owner, title,
            listView.Columns.Cast<ColumnHeader>().Select(column => column.Text),
            listView.Items.Cast<ListViewItem>().Select(item => item.SubItems.Cast<ListViewItem.ListViewSubItem>().Select(field => field.Text)));

    private static string ToLine(IEnumerable<string> fields) => string.Join(',', fields.Select(Quote));

    private static string Quote(string field) =>
        field.AsSpan().ContainsAny(",\"\r\n") ? $"\"{field.Replace("\"", "\"\"")}\"" : field;
}
