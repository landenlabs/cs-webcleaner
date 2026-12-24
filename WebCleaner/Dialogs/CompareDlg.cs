// Copyright (c) 2026 LanDen Labs - Dennis Lang

using WebCleanerNS.Core;

namespace WebCleanerNS;

/// <summary>
/// Compares the scanned inventories file by file, and syncs the selected files.
///
/// Author: Dennis Lang - 2011
/// https://landenlabs.com/
/// </summary>
internal sealed partial class CompareDlg : Form
{
    private const int MaxShownErrors = 15;

    private enum Source { Any, Local, Ftp, Web }

    /// <summary>How to show and sort a column.</summary>
    private sealed record ColumnSpec(string Title, int Width, Source Source, Func<CompareRow, string> Text,
        Func<CompareRow, IComparable?>? Key = null, bool AlignRight = false);

    private static readonly ColumnSpec[] AllColumns =
    [
        new("Path", 300, Source.Any, row => row.RemotePath is null ? row.Path : $"{row.Path}  (server: {row.RemotePath})"),
        new("Status", 130, Source.Any, StatusText),
        new("Local size", 80, Source.Local, row => Format.Size(row.Local?.Size), row => row.Local?.Size, true),
        new("Local date", 120, Source.Local, row => Format.Date(row.Local?.ModifiedUtc), row => row.Local?.ModifiedUtc),
        new("FTP size", 80, Source.Ftp, row => Format.Size(row.Ftp?.Size), row => row.Ftp?.Size, true),
        new("FTP date", 120, Source.Ftp, row => Format.Date(row.Ftp?.ModifiedUtc), row => row.Ftp?.ModifiedUtc),
        new("Web size", 80, Source.Web, row => Format.Size(row.Web?.Size), row => row.Web?.Size, true),
        new("Web date", 120, Source.Web, row => Format.Date(row.Web?.ModifiedUtc), row => row.Web?.ModifiedUtc),
        new("Web status", 90, Source.Web, row => row.Web?.Status ?? ""),
        new("Linked", 50, Source.Web, row => row.Web?.IsLinked == true ? "yes" : ""),
    ];

    private sealed record FilterItem(string Name, int Count, Func<CompareRow, bool> Matches)
    {
        public override string ToString() => $"{Name} ({Count:N0})";
    }

    private readonly SiteData _data;
    private readonly Func<Uri?> _enteredSite;
    private readonly Action _filesChanged;
    private readonly ScanJob _job = new("Sync");
    private readonly Image _onImage = Properties.Resources.on;      // each access to a resource creates another bitmap
    private readonly Image _offImage = Properties.Resources.off;

    private List<CompareRow> _rows = [];        // all
    private List<CompareRow> _shown = [];       // filtered and sorted
    private ColumnSpec[] _columns = [];
    private ColumnSpec _sortColumn = AllColumns[0];
    private bool _sortDescending;
    private bool _isFilling;
    private bool _closeWhenDone;

    /// <param name="enteredSite">The site to check when no web scan was made.</param>
    /// <param name="filesChanged">Called after files were copied.</param>
    public CompareDlg(SiteData data, Func<Uri?> enteredSite, Action filesChanged)
    {
        _data = data;
        _enteredSite = enteredSite;
        _filesChanged = filesChanged;
        InitializeComponent();
        listView.EnableDoubleBuffer();
        _data.Changed += Data_Changed;
        Compare();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _data.Changed -= Data_Changed;      // the data outlives this window and would keep it in memory
        base.Dispose(disposing);
        if (disposing)
        {
            _onImage.Dispose();
            _offImage.Dispose();
            logo.Image?.Dispose();
            panelBg.BackgroundImage?.Dispose();
            toolBar.BackgroundImage?.Dispose();
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (_job.IsRunning && !e.Cancel)
        {
            _job.Abort();
            if (e.CloseReason != CloseReason.WindowsShutDown)
            {
                _closeWhenDone = true;      // let the current file finish properly
                e.Cancel = true;
            }
        }
    }

    private void closeBtn_Click(object? sender, EventArgs e) => Close();

    #region ==== Comparison

    private void Data_Changed(object? sender, EventArgs e)
    {
        if (!_job.IsRunning)
            Compare();
    }

    private void Compare()
    {
        foreach (ToolStripButton button in (ToolStripButton[])[webBtn, ftpBtn, localBtn])
            button.Image = button.Checked ? _onImage : _offImage;

        _rows = SiteComparer.Compare(_data, localBtn.Checked, ftpBtn.Checked, webBtn.Checked);
        FillSummary();
        FillColumns();
        FillFilter();
        ShowRows();

        int sources = _columns.Select(column => column.Source).Where(source => source != Source.Any).Distinct().Count();
        statusTx.Text = sources switch
        {
            0 => "Nothing to compare. Scan the web site, the FTP server or the local directory first.",
            1 => "Only one source. Scan another one, or use \"Check on web\".",
            _ => string.Join("   ", _rows.CountBy(row => row.Status).OrderBy(pair => pair.Key).Select(pair => $"{StatusName(pair.Key)}: {pair.Value:N0}")),
        };
    }

    private void FillSummary()
    {
        sumListView.BeginUpdate();
        sumListView.Items.Clear();
        if (_data.Web is { } web)
            Add("WEB", [.. web.Values.Where(file => file.Presence == WebPresence.Exists).Select(file => (file.Path, file.Size, file.ModifiedUtc))]);
        if (_data.Ftp is { } ftp)
            Add("FTP", [.. ftp.Values.Select(file => (file.Path, (long?)file.Size, file.ModifiedUtc))]);
        if (_data.Local is { } local)
            Add("Local", [.. local.Values.Select(file => (file.Path, (long?)file.Size, file.ModifiedUtc))]);
        sumListView.EndUpdate();

        void Add(string name, List<(string Path, long? Size, DateTime? Modified)> files) =>
            sumListView.Items.Add(new ListViewItem(
            [
                name,
                files.Select(file => file.Path[..(file.Path.LastIndexOf('/') + 1)]).Distinct().Count().ToString("N0"),
                files.Count.ToString("N0"),
                Format.Size(files.Sum(file => file.Size)),
                Format.Date(files.Max(file => file.Modified)),
            ]));
    }

    private void FillColumns()
    {
        ColumnSpec[] columns = [.. AllColumns.Where(column => column.Source switch
        {
            Source.Local => localBtn.Checked && _data.Local is not null,
            Source.Ftp => ftpBtn.Checked && _data.Ftp is not null,
            Source.Web => webBtn.Checked && _data.Web is not null,
            _ => true,
        })];
        if (columns.SequenceEqual(_columns))
            return;     // keep the widths the user chose

        _columns = columns;
        listView.VirtualListSize = 0;
        listView.Columns.Clear();
        foreach (ColumnSpec column in columns)
        {
            listView.Columns.Add(new ColumnHeader
            {
                Text = column.Title,
                Width = LogicalToDeviceUnits(column.Width),
                TextAlign = column.AlignRight ? HorizontalAlignment.Right : HorizontalAlignment.Left,
            });
        }
    }

    private void FillFilter()
    {
        string selected = (filterCombo.SelectedItem as FilterItem)?.Name ?? "";
        List<FilterItem> filters = [New("All files", _ => true), New("Differences", IsDifference)];
        filters.AddRange(_rows.Select(row => row.Status).Distinct().Order().Select(status => New(StatusName(status), row => row.Status == status)));

        _isFilling = true;
        filterCombo.Items.Clear();
        filterCombo.Items.AddRange([.. filters]);
        filterCombo.SelectedIndex = Math.Max(0, filters.FindIndex(filter => filter.Name == selected));
        _isFilling = false;

        FilterItem New(string name, Func<CompareRow, bool> matches) => new(name, _rows.Count(matches), matches);
    }

    private static bool IsDifference(CompareRow row) => row.Status is CompareStatus.LocalNewer or CompareStatus.RemoteNewer
        or CompareStatus.Different or CompareStatus.LocalOnly or CompareStatus.RemoteOnly or CompareStatus.CaseDiffers;

    /// <summary>Apply filter and sort order, keeping the selection.</summary>
    private void ShowRows()
    {
        HashSet<string> selected = [.. SelectedRows().Select(row => row.Path)];
        Func<CompareRow, bool> matches = (filterCombo.SelectedItem as FilterItem)?.Matches ?? (_ => true);
        Func<CompareRow, IComparable?> key = _sortColumn.Key ?? _sortColumn.Text;
        IComparer<IComparable?> comparer = Comparer<IComparable?>.Create((x, y) =>
            x is string text ? string.Compare(text, y as string, StringComparison.OrdinalIgnoreCase) : Comparer<IComparable?>.Default.Compare(x, y));

        IEnumerable<CompareRow> rows = _rows.Where(matches);
        listView.SelectedIndices.Clear();
        _shown = [.. _sortDescending ? rows.OrderByDescending(key, comparer) : rows.OrderBy(key, comparer)];
        listView.VirtualListSize = _shown.Count;
        if (selected.Count != 0)
        {
            for (int index = 0; index < _shown.Count; index++)
                if (selected.Contains(_shown[index].Path))
                    listView.SelectedIndices.Add(index);
        }

        for (int index = 0; index < _columns.Length; index++)
            listView.Columns[index].Text = _columns[index].Title + (_columns[index] != _sortColumn ? "" : _sortDescending ? " ▼" : " ▲");
        listView.Invalidate();
        UpdateButtons();
    }

    private List<CompareRow> SelectedRows() =>
        [.. listView.SelectedIndices.Cast<int>().Where(index => index < _shown.Count).Select(index => _shown[index])];

    private static string StatusName(CompareStatus status) => status switch
    {
        CompareStatus.LocalNewer => "Local newer",
        CompareStatus.RemoteNewer => "Remote newer",
        CompareStatus.LocalOnly => "Local only",
        CompareStatus.RemoteOnly => "Remote only",
        CompareStatus.CaseDiffers => "Upper/lower case differs",
        CompareStatus.BrokenLink => "Broken link",
        CompareStatus.NotLinked => "No page links to it",
        CompareStatus.Unknown => "Size unknown",
        CompareStatus.NotCompared => "Not compared",
        _ => status.ToString(),
    };

    private static string StatusText(CompareRow row) => StatusName(row.Status) + (row.IsVerified ? " (verified)" : "");

    private static Color StatusColor(CompareStatus status) => status switch
    {
        CompareStatus.Same => Color.LightGreen,
        CompareStatus.LocalNewer or CompareStatus.LocalOnly => Color.LightGoldenrodYellow,
        CompareStatus.RemoteNewer or CompareStatus.RemoteOnly => Color.LightBlue,
        CompareStatus.Different or CompareStatus.CaseDiffers or CompareStatus.BrokenLink => Color.LightPink,
        CompareStatus.NotLinked => Color.Gainsboro,
        _ => SystemColors.Window,
    };

    private void listView_RetrieveVirtualItem(object? sender, RetrieveVirtualItemEventArgs e)
    {
        CompareRow row = _shown[e.ItemIndex];
        e.Item = new ListViewItem([.. _columns.Select(column => column.Text(row))])
        {
            BackColor = StatusColor(row.Status),
            ForeColor = Color.Black,
        };
    }

    private void listView_ColumnClick(object? sender, ColumnClickEventArgs e)
    {
        ColumnSpec column = _columns[e.Column];
        _sortDescending = column == _sortColumn && !_sortDescending;
        _sortColumn = column;
        ShowRows();
    }

    private void listView_SelectionChanged(object? sender, EventArgs e) => UpdateButtons();

    private void listView_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyData == (Keys.Control | Keys.A))
        {
            SelectAll();
            e.SuppressKeyPress = true;
        }
        else if (e.KeyData == (Keys.Control | Keys.C) && SelectedRows() is { Count: > 0 } rows)
        {
            Clipboard.SetText(string.Join(Environment.NewLine, rows.Select(row => row.Path)));
        }
    }

    private void SelectAll()
    {
        listView.BeginUpdate();
        for (int index = 0; index < _shown.Count; index++)
            listView.SelectedIndices.Add(index);
        listView.EndUpdate();
    }

    private void sourceBtn_Click(object? sender, EventArgs e) => Compare();

    private void filterCombo_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_isFilling)
            ShowRows();
    }

    private void exportBtn_Click(object? sender, EventArgs e)
    {
        if (CsvExport.Export(this, "File comparison", _columns.Select(column => column.Title),
            _shown.Select(row => _columns.Select(column => column.Text(row)))) is { } fileName)
        {
            statusTx.Text = $"Saved {fileName}";
        }
    }

    #endregion

    #region ==== Sync

    /// <summary>Copy from FTP when it is part of the comparison, otherwise from the web site.</summary>
    private bool UseFtp => ftpBtn.Checked && _data.Ftp is not null;

    private void UpdateButtons()
    {
        bool idle = !_job.IsRunning;
        bool selected = idle && listView.SelectedIndices.Count != 0;
        webBtn.Enabled = ftpBtn.Enabled = localBtn.Enabled = filterCombo.Enabled = idle;
        checkWebBtn.Enabled = idle && (_data.Local is not null || _data.Ftp is not null);
        verifyBtn.Enabled = downloadBtn.Enabled = selected && _data.Local is not null;
        uploadBtn.Enabled = selected && _data.Local is not null && UseFtp;
        abortBtn.Enabled = !idle;
    }

    private async void checkWebBtn_Click(object? sender, EventArgs e)
    {
        if ((_data.WebBase ?? _enteredSite()) is not { } site)
        {
            MessageBox.Show(this, "Enter the address of the web site in the main window first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        HashSet<string> paths = new(StringComparer.Ordinal);
        paths.UnionWith(_data.Local?.Keys ?? Enumerable.Empty<string>());
        paths.UnionWith(_data.Ftp?.Keys ?? Enumerable.Empty<string>());
        bool isCrawled = _data.IsWebCrawled;
        Dictionary<string, WebFile> web = _data.Web is null ? new(StringComparer.Ordinal) : new(_data.Web, StringComparer.Ordinal);

        await RunAsync("Check", async token =>
        {
            int done = 0;
            await foreach (IReadOnlyList<WebFile> batch in WebSite.ProbeAsync(site, paths, token))
            {
                foreach (WebFile file in batch)
                    web[file.Path] = file with { IsLinked = web.GetValueOrDefault(file.Path)?.IsLinked == true };
                done += batch.Count;
                statusTx.Text = $"Checking {site}: {done:N0} of {paths.Count:N0}";
            }
            _data.SetWeb(site, web, isCrawled);     // only a complete check replaces the inventory
        });
    }

    private async void verifyBtn_Click(object? sender, EventArgs e) => await SyncAsync(SyncAction.Verify);
    private async void downloadBtn_Click(object? sender, EventArgs e) => await SyncAsync(SyncAction.Download);
    private async void uploadBtn_Click(object? sender, EventArgs e) => await SyncAsync(SyncAction.Upload);
    private void abortBtn_Click(object? sender, EventArgs e) => _job.Abort();

    private async Task SyncAsync(SyncAction action)
    {
        bool useFtp = UseFtp;
        List<CompareRow> selected = SelectedRows();
        List<CompareRow> rows = [.. selected.Where(IsEligible)];
        if (rows.Count == 0)
        {
            MessageBox.Show(this, action switch
            {
                SyncAction.Verify => "None of the selected files is on both sides.",
                SyncAction.Upload => "None of the selected files needs an upload.",
                _ => "None of the selected files needs a download.",
            } + (useFtp || action == SyncAction.Upload ? ""
                : "\n\nThe web server generates pages, so their originals can only be read by FTP.")
              + "\n\nFiles whose names differ in upper/lower case must be renamed first.",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        SyncEngine engine = new(_data.LocalRoot, useFtp ? _data.FtpProfile : null, _data.WebBase);
        if (action != SyncAction.Verify && !Confirm(action, engine, rows, selected.Count - rows.Count, useFtp))
            return;

        // A new scan replaces these; results belong to the inventories the job started with.
        Dictionary<string, SiteFile> local = _data.Local!;
        Dictionary<string, SiteFile>? ftp = _data.Ftp;
        List<string> errors = [];
        int done = 0;
        await RunAsync(action.ToString(), async token =>
        {
            await foreach (IReadOnlyList<SyncResult> batch in engine.RunAsync(action, rows, token))
            {
                foreach (SyncResult result in batch)
                    Apply(result);
                done += batch.Count;
                statusTx.Text = $"{action}: {done:N0} of {rows.Count:N0}   {batch[^1].Row.Path}";
            }
        });
        if (IsDisposed)
            return;

        if (_data.Local == local && _data.Ftp == ftp)
            Compare();
        if (action != SyncAction.Verify)
            _filesChanged();
        statusTx.Text = $"{action}: {done - errors.Count:N0} of {rows.Count:N0} files done, {errors.Count:N0} failed.";
        if (errors.Count != 0)
        {
            MessageBox.Show(this, $"{errors.Count:N0} files failed:\n\n{string.Join('\n', errors.Take(MaxShownErrors))}"
                + (errors.Count > MaxShownErrors ? "\n..." : ""), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        bool IsEligible(CompareRow row)
        {
            bool onRemote = useFtp ? row.Ftp is not null : row.Web is { Presence: WebPresence.Exists, Size: not null };
            return row.Status != CompareStatus.CaseDiffers && action switch
            {
                SyncAction.Verify => onRemote && row.Local is not null,
                SyncAction.Download => onRemote && row.Status != CompareStatus.Same,
                _ => row.Local is not null && row.Status != CompareStatus.Same,
            };
        }

        void Apply(SyncResult result)
        {
            string path = result.Row.Path;
            if (result.Error is not null)
            {
                errors.Add($"{path}: {result.Error}");
                return;
            }
            if (action == SyncAction.Download)
                local[path] = result.File!;
            else if (action == SyncAction.Upload)
                ftp![path] = result.File!;
            if (_data.Local == local && _data.Ftp == ftp)
                _data.Verified[path] = result.IsSame ?? true;
        }
    }

    private bool Confirm(SyncAction action, SyncEngine engine, List<CompareRow> rows, int skipped, bool useFtp)
    {
        bool download = action == SyncAction.Download;
        string remote = useFtp ? _data.FtpProfile!.ToString() : _data.WebBase!.ToString();
        int replaced = rows.Count(row => download ? row.Local is not null : row.Ftp is not null);
        int newer = rows.Count(row => row.Status == (download ? CompareStatus.LocalNewer : CompareStatus.RemoteNewer));
        long size = rows.Sum(row => download ? (useFtp ? row.Ftp!.Size : row.Web!.Size!.Value) : row.Local!.Size);

        string text = $"{action} {rows.Count:N0} files ({size:N0} bytes)?\n\n"
            + $"From: {(download ? remote : _data.LocalRoot)}\nTo: {(download ? _data.LocalRoot : remote)}\n";
        if (replaced != 0)
            text += $"\n{replaced:N0} existing files are replaced. They are first saved in\n{engine.BackupDirectory}\n";
        if (newer != 0)
            text += $"\nWarning: {newer:N0} files to be replaced are NEWER than their replacement.\n";
        if (skipped != 0)
            text += $"\n{skipped:N0} selected files are skipped: they are the same, or cannot be copied.\n";
        return MessageBox.Show(this, text, Text, MessageBoxButtons.YesNo,
            newer != 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }

    private async Task RunAsync(string name, Func<CancellationToken, Task> work)
    {
        if (_job.IsRunning)
            return;
        try
        {
            Task<bool> run = _job.RunAsync(work);
            UpdateButtons();
            if (await run)
                Compare();
            else
                statusTx.Text = $"{name} aborted.";
        }
        catch (Exception ex)
        {
            statusTx.Text = $"{name} failed: {ex.Message}";
            if (!_closeWhenDone)
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        UpdateButtons();
        if (_closeWhenDone)
            Close();
    }

    #endregion
}
