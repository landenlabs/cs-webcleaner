// Copyright (c) 2026 LanDen Labs - Dennis Lang

using Microsoft.Web.WebView2.Core;
using WebCleanerNS.Core;
using LinkState = WebCleanerNS.Core.LinkState;

namespace WebCleanerNS;

/// <summary>
/// Main UI for WebCleaner
///
/// Author: Dennis Lang - 2011
/// https://landenlabs.com/
/// </summary>
internal sealed partial class MainForm : Form
{
    private const int MaxHistory = 20;

    private readonly AppSettings _settings = AppSettings.Load();
    private readonly SiteData _data = new();

    // The three sources can be scanned at the same time.
    private readonly ScanJob _webJob = new("Web scan");
    private readonly ScanJob _ftpJob = new("FTP scan");
    private readonly ScanJob _localJob = new("Disk scan");
    private ScanJob[] Jobs => [_webJob, _ftpJob, _localJob];

    private readonly PathTree _webTree;
    private readonly PathTree _ftpTree;
    private readonly PathTree _localTree;
    private readonly Dictionary<ListView, ListViewColumnSorter> _sorters;

    private FtpProfile? _ftpProfile;
    private CompareDlg? _compareDlg;
    private bool _closeWhenDone;

    public MainForm()
    {
        InitializeComponent();
        Text = Program.NameAndVersion;
        title.Text = Program.NameAndVersion;

        _webTree = new PathTree(webTreeView);
        _ftpTree = new PathTree(ftpTreeView);
        _localTree = new PathTree(localTreeView);
        _sorters = new() { [webFileView] = new(), [ftpListView] = new(), [localListView] = new() };
        foreach (Control control in (Control[])[webFileView, ftpListView, localListView, webTreeView, ftpTreeView, localTreeView])
            control.EnableDoubleBuffer();
        webFileView.FillWidth(colbh_page, colbh_link, colbh_path);
        ftpListView.FillWidth(colf_path, colf_file);
        localListView.FillWidth(columnHeader1, columnHeader2);

        ShowHistory(browserHistory, _settings.Urls);
        ShowHistory(localHistory, _settings.Directories);
        webPath.Text = _settings.Urls.FirstOrDefault() ?? "";
        localPath.Text = _settings.Directories.FirstOrDefault() ?? "";
        ShowFtpProfiles(_settings.LastFtpProfile);
    }

    #region ==== Open and close

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        SharePanelWidth();
        try
        {
            // By default the data directory is next to the program, which may be read-only.
            string directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WebCleaner", "WebView2");
            CoreWebView2Environment environment = await CoreWebView2Environment.CreateAsync(null, directory);
            await webBrowser.EnsureCoreWebView2Async(environment);
            await webReport.EnsureCoreWebView2Async(environment);
            webBrowser.CoreWebView2.StatusBarTextChanged += (_, _) => browserStatus.Text = webBrowser.CoreWebView2.StatusBarText;
            webBrowser.NavigationCompleted += (_, args) => browserStatus.Text =
                args.IsSuccess ? webBrowser.Source.AbsoluteUri : $"{webBrowser.Source.AbsoluteUri}: {args.WebErrorStatus}";
        }
        catch (Exception ex) when (!IsDisposed)
        {
            // Everything except the preview works without it.
            browserStatus.Text = $"No web preview: {ex.Message}";
        }
        catch (Exception)
        {
            // closed during the start
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (e.Cancel)
            return;

        SaveSettings();
        if (Jobs.Any(job => job.IsRunning))
        {
            foreach (ScanJob job in Jobs)
                job.Abort();
            if (e.CloseReason != CloseReason.WindowsShutDown)
            {
                _closeWhenDone = true;      // RunAsync closes the window when the last job has ended
                e.Cancel = true;
            }
        }
    }

    private void SaveSettings()
    {
        try
        {
            _settings.LastFtpProfile = _ftpProfile?.Name ?? "";
            _settings.Save();
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException or System.Security.SecurityException)
        {
            MessageBox.Show(this, $"The settings could not be saved: {ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void closeBtn_Click(object? sender, EventArgs e) => Close();

    private void about_Click(object? sender, EventArgs e)
    {
        using AboutForm about = new();
        about.ShowDialog(this);
    }

    /// <summary>Move a value to the top of its history.</summary>
    private static void AddHistory(ComboBox combo, List<string> history, string value)
    {
        history.Remove(value);
        history.Insert(0, value);
        if (history.Count > MaxHistory)
            history.RemoveRange(MaxHistory, history.Count - MaxHistory);
        ShowHistory(combo, history);
    }

    private static void ShowHistory(ComboBox combo, List<string> history)
    {
        combo.Items.Clear();
        combo.Items.AddRange([.. history]);
    }

    #endregion

    #region ==== Jobs

    /// <summary>Run a scan and report how it ended. Returns true when it completed.</summary>
    private async Task<bool> RunAsync(ScanJob job, Func<CancellationToken, Task> scan)
    {
        if (job.IsRunning)
            return false;

        bool completed = false;
        try
        {
            Task<bool> run = job.RunAsync(scan);
            UpdateButtons();
            completed = await run;
            statusTx.Text = completed ? $"{job.Name} completed" : $"{job.Name} aborted";
        }
        catch (Exception ex)
        {
            string message = ex.InnerException is null ? ex.Message : $"{ex.Message}\n{ex.InnerException.Message}";
            statusTx.Text = $"{job.Name} failed: {ex.Message}";
            if (!_closeWhenDone)
                MessageBox.Show(this, message, job.Name, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        UpdateButtons();
        if (_closeWhenDone && !Jobs.Any(other => other.IsRunning))
            BeginInvoke(Close);
        return completed;
    }

    private void UpdateButtons()
    {
        scanWebBtn.Enabled = !_webJob.IsRunning;
        abortWebBtn.Enabled = _webJob.IsRunning;
        scanFtpBtn.Enabled = cfgFtpBtn.Enabled = ftpHistory.Enabled = !_ftpJob.IsRunning;
        abortFtpBtn.Enabled = _ftpJob.IsRunning;
        scanLocalBtn.Enabled = !_localJob.IsRunning;
        abortLocalBtn.Enabled = _localJob.IsRunning;
        abortToolBtn.Enabled = statusProgBar.Visible = bubbleBox.Enabled = Jobs.Any(job => job.IsRunning);
    }

    private void abortScanBtn_Click(object? sender, EventArgs e)
    {
        foreach (ScanJob job in Jobs)
            job.Abort();
    }

    private void abortWebBtn_Click(object? sender, EventArgs e) => _webJob.Abort();
    private void abortFtpBtn_Click(object? sender, EventArgs e) => _ftpJob.Abort();
    private void abortLocalBtn_Click(object? sender, EventArgs e) => _localJob.Abort();

    #endregion

    #region ==== Web

    /// <summary>The entered address. "https://" is assumed when it has no scheme.</summary>
    private Uri? EnteredUrl()
    {
        string text = webPath.Text.Trim();
        if (text.Length != 0 && !text.Contains("://"))
            text = "https://" + text;
        return Uri.TryCreate(text, UriKind.Absolute, out Uri? url) && SitePath.IsWeb(url) ? url : null;
    }

    private Uri? RequireUrl()
    {
        Uri? url = EnteredUrl();
        if (url is null)
        {
            MessageBox.Show(this, "Enter the address of a web page, such as https://landenlabs.com/", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            webPath.Focus();
        }
        return url;
    }

    private async void browserURL_KeyUp(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
            await ShowPageAsync();
    }

    private async void browserHistory_SelectionChangeCommitted(object? sender, EventArgs e)
    {
        webPath.Text = (string)browserHistory.SelectedItem!;
        await ShowPageAsync();
    }

    /// <summary>Show the entered page in the browser and list its links.</summary>
    private async Task ShowPageAsync()
    {
        if (_webJob.IsRunning || RequireUrl() is not { } url)
            return;
        AddHistory(browserHistory, _settings.Urls, url.AbsoluteUri);
        webPath.Text = url.AbsoluteUri;
        Navigate(url);

        _data.SetWeb(null, null, isCrawled: false);
        await RunAsync(_webJob, async token =>
        {
            statusTx.Text = $"Reading {url}";
            url = await WebSite.ResolveAsync(url, token);
            ClearWeb(url);
            AddWebLinks(await WebSite.ReadPageAsync(url, token));
        });
    }

    private async void webScanBtn_Click(object? sender, EventArgs e)
    {
        if (RequireUrl() is not { } url)
            return;
        AddHistory(browserHistory, _settings.Urls, url.AbsoluteUri);
        webPath.Text = url.AbsoluteUri;

        // An incomplete inventory would make files look missing, so there is none until the scan is complete.
        _data.SetWeb(null, null, isCrawled: false);
        List<WebLink> links = [];
        bool completed = await RunAsync(_webJob, async token =>
        {
            statusTx.Text = $"Web scan of {url}";
            url = await WebSite.ResolveAsync(url, token);
            ClearWeb(url);
            Navigate(url);
            await foreach (IReadOnlyList<WebLink> batch in WebSite.CrawlAsync(url, token))
            {
                links.AddRange(batch);
                AddWebLinks(batch);
                statusTx.Text = $"Web scan: {links.Count:N0} links   {batch[^1].Url}";
            }
        });
        if (IsDisposed)
            return;

        Uri baseUrl = SitePath.BaseOf(url);
        if (completed)
            _data.SetWeb(baseUrl, WebSite.ToInventory(baseUrl, links), isCrawled: true);
        if (links.Count != 0 && webReport.CoreWebView2 is { } report)
            report.NavigateToString(WebReport.Build(url, links, completed));
    }

    private void ClearWeb(Uri url)
    {
        webFileView.Items.Clear();
        _webTree.Clear(SitePath.BaseOf(url).AbsoluteUri);
        ShowWebStatus();
    }

    private void AddWebLinks(IReadOnlyList<WebLink> links)
    {
        webFileView.BeginUpdate();
        webTreeView.BeginUpdate();
        webFileView.Items.AddRange([.. links.Select(ToItem)]);

        Uri baseUrl = new(webTreeView.Nodes[0].Text);
        foreach (WebLink link in links)
        {
            string path = SitePath.FromUrl(baseUrl, link.Url) ?? $"{link.Url.Scheme}://{link.Url.Host}{link.Url.AbsolutePath}".Replace("//", "/");
            _webTree.Add(path, link.Url.AbsoluteUri, LinkColor(link.State));
        }
        if (!webTreeView.Nodes[0].IsExpanded)
            webTreeView.Nodes[0].Expand();
        webTreeView.EndUpdate();
        webFileView.EndUpdate();
        ShowWebStatus();
    }

    private static ListViewItem ToItem(WebLink link)
    {
        string path = link.Url.IsAbsoluteUri && SitePath.IsWeb(link.Url) ? link.Url.GetLeftPart(UriPartial.Path) : link.Url.AbsoluteUri;
        ListViewItem item = new(
        [
            link.Page,
            link.Url.AbsoluteUri,
            path,
            SitePath.IsWeb(link.Url) ? Path.GetExtension(link.Url.AbsolutePath) : "",
            link.Zone.ToString(),
            link.IsInSite ? "Site" : "Remote",
            link.Url.Query,
            link.Alt,
            link.Width,
            link.Height,
            link.Status,
            Format.Size(link.Size),
            Format.Date(link.ModifiedUtc),
        ])
        { Tag = link };
        if (LinkColor(link.State) is { } color)
            (item.BackColor, item.ForeColor) = (color, Color.Black);
        return item;
    }

    private static Color? LinkColor(LinkState state) => state switch
    {
        LinkState.Ok => Color.LightGreen,
        LinkState.Broken => Color.LightPink,
        LinkState.Refused => Color.Khaki,
        LinkState.Ignored => Color.LightBlue,
        _ => null,
    };

    private void ShowWebStatus()
    {
        ILookup<LinkState, WebLink> links = webFileView.Items.Cast<ListViewItem>().Select(item => (WebLink)item.Tag!).ToLookup(link => link.State);
        int total = webFileView.Items.Count;
        webFileStatus.Text = links[LinkState.NotChecked].Count() == total
            ? $"{total:N0}"
            : $"{total:N0} = Good[{links[LinkState.Ok].Count():N0}] + Fail[{links[LinkState.Broken].Count():N0}] + Refused[{links[LinkState.Refused].Count():N0}] + Ignore[{links[LinkState.Ignored].Count():N0}]";
        webTreeStatus.Text = webFileStatus.Text;
    }

    private void Navigate(Uri url)
    {
        if (webBrowser.CoreWebView2 is { } browser && SitePath.IsWeb(url))
            browser.Navigate(url.AbsoluteUri);
    }

    private Uri? SelectedLink => webFileView.SelectedItems.Count == 0 ? null : ((WebLink)webFileView.SelectedItems[0].Tag!).Url;

    private void webView_DoubleClick(object? sender, EventArgs e)
    {
        if (SelectedLink is { } url)
        {
            Navigate(url);
            webViewers.SelectedTab = tabWebBrowser;
        }
    }

    private void webView_KeyUp(object? sender, KeyEventArgs e)
    {
        if (SelectedLink is not { } url)
            return;
        if (e.KeyData == (Keys.Control | Keys.C))
            Clipboard.SetText(url.AbsoluteUri);
        else if (e.KeyData is Keys.Space or Keys.Up or Keys.Down)
            Navigate(url);
    }

    #endregion

    #region ==== FTP

    private void ShowFtpProfiles(string selectedName)
    {
        ftpHistory.Items.Clear();
        ftpHistory.Items.AddRange([.. _settings.FtpProfiles.Select(profile => profile.Name)]);
        SelectFtpProfile(_settings.FtpProfiles.Find(profile => profile.Name == selectedName) ?? _settings.FtpProfiles.FirstOrDefault());
    }

    private void SelectFtpProfile(FtpProfile? profile)
    {
        _ftpProfile = profile;
        ftpPath.Text = profile?.ToString() ?? "";
    }

    private void ftpHistory_SelectionChangeCommitted(object? sender, EventArgs e) =>
        SelectFtpProfile(_settings.FtpProfiles[ftpHistory.SelectedIndex]);

    private void ftpCfgBtn_Click(object? sender, EventArgs e) => ConfigureFtp();

    private void ConfigureFtp()
    {
        using FtpDlg dialog = new(_settings.FtpProfiles, _ftpProfile?.Name ?? "");
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        _settings.FtpProfiles.Clear();
        _settings.FtpProfiles.AddRange(dialog.Profiles);
        ShowFtpProfiles(dialog.Selected?.Name ?? "");
        SaveSettings();
    }

    private async void ftpScanBtn_Click(object? sender, EventArgs e)
    {
        if (_ftpProfile is null)
            ConfigureFtp();
        if (_ftpProfile is null)
            return;

        _data.SetFtp(null, null);
        List<SiteFile> files = [];
        bool completed = await RunAsync(_ftpJob, async token =>
        {
            try
            {
                await ScanAsync(token);
            }
            catch (UntrustedCertificateException ex) when (TrustCertificate(ex))
            {
                await ScanAsync(token);
            }
        });
        if (completed && !IsDisposed)
            _data.SetFtp(_ftpProfile, files);

        async Task ScanAsync(CancellationToken token)
        {
            FtpProfile profile = _ftpProfile;
            statusTx.Text = $"FTP scan: connecting to {profile.Server}";
            files.Clear();
            ClearFiles(ftpListView, _ftpTree, profile.Name, ftpListStatus, ftpTreeStatus);
            await foreach (IReadOnlyList<SiteFile> batch in FtpSite.ScanAsync(profile, token))
            {
                files.AddRange(batch);
                AddFiles(ftpListView, ftpTreeView, _ftpTree, batch, ftpListStatus, ftpTreeStatus);
                statusTx.Text = $"FTP scan: {files.Count:N0} files   {batch[^1].Path}";
            }
        }
    }

    /// <summary>
    /// Ask whether to accept a certificate that cannot be verified. Hosting providers often use the certificate
    /// of the machine, which does not match the name of the site.
    /// </summary>
    private bool TrustCertificate(UntrustedCertificateException ex)
    {
        FtpProfile profile = _ftpProfile!;
        string text = $"{ex.Message}\n\nServer: {profile.Server}\nCertificate: {ex.Subject}\nIssued by: {ex.Issuer}\nExpires: {ex.Expires:d}\nSHA-256: {ex.Sha256}\n\n"
            + "Your password is sent to this server. Trust this certificate from now on?";
        if (MessageBox.Show(this, text, "FTP certificate", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return false;

        FtpProfile trusted = profile with { TrustedCertificate = ex.Sha256 };
        _settings.FtpProfiles[_settings.FtpProfiles.IndexOf(profile)] = trusted;
        SelectFtpProfile(trusted);
        return true;
    }

    #endregion

    #region ==== Local directory

    private async void localPath_KeyUp(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
            await ScanLocalAsync(recurse: false);
    }

    private async void localHistory_SelectionChangeCommitted(object? sender, EventArgs e)
    {
        localPath.Text = (string)localHistory.SelectedItem!;
        await ScanLocalAsync(recurse: false);
    }

    private async void scanLocalBtn_Click(object? sender, EventArgs e) => await ScanLocalAsync(recurse: true);

    private async Task ScanLocalAsync(bool recurse)
    {
        if (_localJob.IsRunning)
            return;
        string root = localPath.Text.Trim();
        if (!Directory.Exists(root))
        {
            MessageBox.Show(this, $"Directory not found: {root}", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            localPath.Focus();
            return;
        }
        root = Path.GetFullPath(root);
        AddHistory(localHistory, _settings.Directories, root);
        localPath.Text = root;

        _data.SetLocal(root, null);
        ClearFiles(localListView, _localTree, root, localListStatus, localTreeStatus);
        List<SiteFile> files = [];
        bool completed = await RunAsync(_localJob, async token =>
        {
            await foreach (IReadOnlyList<SiteFile> batch in LocalScanner.ScanAsync(root, recurse, token))
            {
                files.AddRange(batch);
                AddFiles(localListView, localTreeView, _localTree, batch, localListStatus, localTreeStatus);
                statusTx.Text = $"Disk scan: {files.Count:N0} files";
            }
        });
        // The files of one directory are only shown; comparing needs all of them.
        if (completed && recurse && !IsDisposed)
            _data.SetLocal(root, files);
    }

    #endregion

    #region ==== File lists and trees

    private static void ClearFiles(ListView listView, PathTree tree, string root, params TextBox[] statusBoxes)
    {
        listView.Items.Clear();
        tree.Clear(root);
        foreach (TextBox box in statusBoxes)
            box.Text = "0";
    }

    private static void AddFiles(ListView listView, TreeView treeView, PathTree tree, IReadOnlyList<SiteFile> files, params TextBox[] statusBoxes)
    {
        listView.BeginUpdate();
        treeView.BeginUpdate();
        listView.Items.AddRange([.. files.Select(file => new ListViewItem(
        [
            file.Path,
            Path.GetFileName(file.Path),
            Path.GetExtension(file.Path),
            Format.Size(file.Size),
            Format.Date(file.ModifiedUtc),
        ])
        { Tag = file })]);
        foreach (SiteFile file in files)
            tree.Add(file.Path);
        if (!treeView.Nodes[0].IsExpanded)
            treeView.Nodes[0].Expand();
        treeView.EndUpdate();
        listView.EndUpdate();
        foreach (TextBox box in statusBoxes)
            box.Text = listView.Items.Count.ToString("N0");
    }

    /// <summary>Show the inventories again after files were copied.</summary>
    private void ShowSyncedFiles()
    {
        if (!_localJob.IsRunning && _data.Local is { } local)
        {
            ClearFiles(localListView, _localTree, _data.LocalRoot);
            AddFiles(localListView, localTreeView, _localTree, [.. local.Values], localListStatus, localTreeStatus);
        }
        if (!_ftpJob.IsRunning && _data.Ftp is { } ftp)
        {
            ClearFiles(ftpListView, _ftpTree, _data.FtpProfile!.Name);
            AddFiles(ftpListView, ftpTreeView, _ftpTree, [.. ftp.Values], ftpListStatus, ftpTreeStatus);
        }
    }

    private void ColumnSort_Click(object? sender, ColumnClickEventArgs e)
    {
        ListView listView = (ListView)sender!;
        _sorters[listView].SortBy(listView, e.Column);
    }

    private void webTreeOpenAllBtn_Click(object? sender, EventArgs e) => PathTree.OpenLevel(webTreeView);
    private void webTreeCloseAllBtn_ButtonClick(object? sender, EventArgs e) => PathTree.CloseLevel(webTreeView);
    private void ftpTreeOpenBtn_Click(object? sender, EventArgs e) => PathTree.OpenLevel(ftpTreeView);
    private void ftpTreeCloseBtn_ButtonClick(object? sender, EventArgs e) => PathTree.CloseLevel(ftpTreeView);
    private void localTreeOpenAllBtn_Click(object? sender, EventArgs e) => PathTree.OpenLevel(localTreeView);
    private void localTreeCloseAllBtn_ButtonClick(object? sender, EventArgs e) => PathTree.CloseLevel(localTreeView);

    // Combining nodes while the scan still adds to them would lose files.
    private void webTreeCollapseSingleBtn_Click(object? sender, EventArgs e)
    {
        if (!_webJob.IsRunning)
            PathTree.CollapseSingle(webTreeView);
    }

    private void ftpTreeCollapseSingleBtn_Click(object? sender, EventArgs e)
    {
        if (!_ftpJob.IsRunning)
            PathTree.CollapseSingle(ftpTreeView);
    }

    private void localTreeCollapseSingleBtn_Click(object? sender, EventArgs e)
    {
        if (!_localJob.IsRunning)
            PathTree.CollapseSingle(localTreeView);
    }

    private void webTreeView_NodeMouseClick(object? sender, TreeNodeMouseClickEventArgs e)
    {
        if (e.Button == MouseButtons.Right)
            ((TreeView)sender!).SelectedNode = e.Node;      // the context menu works on the selection
    }

    private void openAllNodesWebTreeMenu_Click(object? sender, EventArgs e) => webTreeView.SelectedNode?.ExpandAll();
    private void closeAllNodesWebTreeMenu_Click(object? sender, EventArgs e) => webTreeView.SelectedNode?.Collapse(ignoreChildren: false);

    #endregion

    #region ==== Context menus

    /// <summary>The selected path or URL of the list or tree that shows the menu.</summary>
    private static string? SelectedPath(object? sender) =>
        ((sender as ToolStripItem)?.Owner as ContextMenuStrip)?.SourceControl switch
        {
            ListView { SelectedItems.Count: > 0 } list => list.SelectedItems[0].Tag switch
            {
                WebLink link => link.Url.AbsoluteUri,
                SiteFile file => file.Path,
                _ => null,
            },
            TreeView tree => tree.SelectedNode?.Tag as string,
            _ => null,
        };

    private void CopyText(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return;
        Clipboard.SetText(text);
        statusTx.Text = text;
    }

    private void copyPathWebLinkMenu_Click(object? sender, EventArgs e) => CopyText(SelectedPath(sender));
    private void ftpCopyMenu_Click(object? sender, EventArgs e) => CopyText(SelectedPath(sender));
    private void localCopyMenu_Click(object? sender, EventArgs e) => CopyText(LocalFullPath(sender));

    private void browseWebLinkMenu_Click(object? sender, EventArgs e)
    {
        if (SelectedPath(sender) is { } url)
            Shell.OpenUrl(this, url);
    }

    /// <summary>Show an FTP file on the web site.</summary>
    private void ftpBrowseMenu_Click(object? sender, EventArgs e)
    {
        if (SelectedPath(sender) is { } path && EnteredSite() is { } site)
            Shell.OpenUrl(this, SitePath.ToUrl(site, path).AbsoluteUri);
    }

    private Uri? EnteredSite() => _data.WebBase ?? (EnteredUrl() is { } url ? SitePath.BaseOf(url) : null);

    private string? LocalFullPath(object? sender) =>
        SelectedPath(sender) is { } path ? Path.GetFullPath(Path.Combine(localTreeView.Nodes[0].Text, path)) : null;

    private void localExploreMenu_Click(object? sender, EventArgs e)
    {
        if (LocalFullPath(sender) is { } path)
            Shell.ShowInExplorer(this, path);
    }

    private void exportWebLinkMenu_Click(object? sender, EventArgs e) => CsvExport.Export(this, "WEB Link List", webFileView);
    private void ftpExportMenu_Click(object? sender, EventArgs e) => CsvExport.Export(this, "FTP File List", ftpListView);
    private void localExportMenu_Click(object? sender, EventArgs e) => CsvExport.Export(this, "Local File List", localListView);

    #endregion

    #region ==== Tool bar

    private void compareBtn_Click(object? sender, EventArgs e)
    {
        if (_compareDlg is null || _compareDlg.IsDisposed)
        {
            _compareDlg = new CompareDlg(_data, EnteredSite, ShowSyncedFiles) { Icon = Icon };
            _compareDlg.Show(this);
        }
        else
        {
            _compareDlg.Activate();
        }
    }

    // Each of the buttons hides or shows its panel.
    private void webPanelBtn_Click(object? sender, EventArgs e) => TogglePanel(webPanelBtn);
    private void ftpPanelBtn_Click(object? sender, EventArgs e) => TogglePanel(ftpPanelBtn);
    private void localPanelBtn_Click(object? sender, EventArgs e) => TogglePanel(localPanelBtn);

    private void TogglePanel(ToolStripButton button)
    {
        button.BackColor = IsHidden(button) ? Color.Transparent : Color.Gray;
        bool web = !IsHidden(webPanelBtn), ftp = !IsHidden(ftpPanelBtn), local = !IsHidden(localPanelBtn);

        // A split container always shows one of its panels, so hide the container when both are off.
        topVsplit.Visible = web || ftp || local;
        topVsplit.Panel2Collapsed = !ftp && !local;
        topVsplit.Panel1Collapsed = !web;
        ftpLocalSplitter.Panel1Collapsed = !ftp;
        ftpLocalSplitter.Panel2Collapsed = !local;
        SharePanelWidth();

        static bool IsHidden(ToolStripButton button) => button.BackColor == Color.Gray;
    }

    /// <summary>
    /// Give the visible panels the same width. From there on the splitters keep the proportions when the window is resized.
    /// </summary>
    private void SharePanelWidth()
    {
        int right = (ftpLocalSplitter.Panel1Collapsed ? 0 : 1) + (ftpLocalSplitter.Panel2Collapsed ? 0 : 1);
        if (!topVsplit.Panel1Collapsed && !topVsplit.Panel2Collapsed)
        {
            int splitters = right * topVsplit.SplitterWidth;
            topVsplit.SplitterDistance = Math.Max(0, (topVsplit.ClientSize.Width - splitters) / (right + 1));
        }
        if (right == 2)
            ftpLocalSplitter.SplitterDistance = Math.Max(0, (ftpLocalSplitter.ClientSize.Width - ftpLocalSplitter.SplitterWidth) / 2);
    }

    #endregion
}
