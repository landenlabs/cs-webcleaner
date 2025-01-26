using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

using System.Net;
using System.Web;
using System.IO;
using System.Threading;
using System.Xml;
using System.Xml.XPath;
using System.Text.RegularExpressions;
using System.Collections;

using System.Net.NetworkInformation;

// MD5
using System.Security.Cryptography;
using System.Diagnostics;

namespace WebCleanerNS
{
    /// <summary>
    /// Main UI for WebCleaner
    /// 
    /// Author: Dennis Lang - 2011
    /// https://landenlabs.com/
    /// </summary>
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            this.webFileView.ListViewItemSorter = new ListViewColumnSorter(ListViewColumnSorter.SortDataType.eAuto);
            this.ftpListView.ListViewItemSorter = new ListViewColumnSorter(ListViewColumnSorter.SortDataType.eAuto);
            this.localListView.ListViewItemSorter = new ListViewColumnSorter(ListViewColumnSorter.SortDataType.eAuto);

            ListViewHelper.EnableDoubleBuffer(this.webFileView);
            ListViewHelper.EnableDoubleBuffer(this.ftpListView);
            ListViewHelper.EnableDoubleBuffer(this.localListView);

            TreeViewHelper.EnableDoubleBuffer(this.webTreeView);
            TreeViewHelper.EnableDoubleBuffer(this.ftpTreeView);
            TreeViewHelper.EnableDoubleBuffer(this.localTreeView);

            this.Text = ProductNameAndVersion();
            InitData();
        }


        #region ==== Data ====
        bool abortScan = false;
        Microsoft.Win32.RegistryKey regKey;
        Stopwatch requestTimer = new Stopwatch();
        Stopwatch responseTimer = new Stopwatch();
        enum ScanCmd { eScanNone, eScanHTTP, eScanFTP, eScanLocal };
        ScanCmd scanCmd = ScanCmd.eScanNone;
        Regex regexQuote = new Regex(@"[^\""]*\""([^\""]+)\""");
        MD5 md5 = MD5.Create();
        string ignoreStr = "Ignore";
        string okStr = "OK";
        string missingStr = "Missing";

        #region  ----- Web data -----
        int maxWebLinkCount = 1000;                                 // ToDo - move to option cfg
        bool doUpdateWebInfo = true;
        bool doScanWeb = false;
        string webBasePage = string.Empty;
        Uri webLastUrl = null;
        List<string> webPages = new List<string>();
        class WebMsg
        {
            public enum Action { eRequest, eResponse };
            public WebMsg(Uri u, Action a)
            { uri = u; action = a; }

            public Uri uri;
            public Action action;
            public bool isChild;
            public string response;
        }
        Queue<WebMsg> webQueue = new Queue<WebMsg>();
        bool webBrowserBgDone = true;
        int webResponseCnt = 0;
        int webFailCount = 0;
        int webGoodCount = 0;
        WebBrowser webBrowserBg = new WebBrowser();
    
        int WebColpage;
        int WebColhref;
        int WebColpath;
        int WebColextn;
        int WebColzone;
        int WebCollocal;
        int WebColextra;
        int WebColimgAlt;
        int WebColimgWidth;
        int WebColimgHeight;
        int WebColStatus;

        // URL(data:[<MIME-type>][;charset=<encoding>][;base64],<data>)
        // URL(path)
        Regex regexValidUrl = new Regex(@"url\(([^(,]*)([^(]*)\)");     // ToDo - move to option cfg
        Regex regexHtmlExtn = new Regex(@"\.(html|htm|asp|aspx|jsp|cgi|php)");  // ToDo - move to option cfg
        Regex regexIgnoreUrl = new Regex("data:");                      // ToDo - move to option cfg
        #endregion

        #region ----- FTP data -----
        Regex regexFtp = new Regex(@" *([drwx-]+) +([0-9]+) +([0-9]+) +([0-9]+) +([0-9]+) +([A-Z].. [0-9]+ [0-9]+:[0-9]+) +(.*)");
        FtpUtil.ThreadItem ftpThreadItem = null;
        FtpDlg ftpDlg = new FtpDlg();
        FtpDlg.FtpCfg ftpCfg = null;
        #endregion
        #endregion

        #region ==== Close and Init methods and About Dialog

        private void closeBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            SaveToRegistry();
            base.OnClosing(e);
        }

        /// <summary>
        /// Initialize extra data members.
        /// </summary>
        void InitData()
        {   
            // Load previous settings saved in registry
            string appName = Application.ProductName;
            this.regKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\" + appName);
            this.LoadFromRegistry();

            // Setup network and webpage stuff.
            HttpWebRequest.DefaultCachePolicy = new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.CacheIfAvailable);

#if false
            Regex anyReg = null;
            // Regex imageReg = new Regex("[^.]+[.][^.]+");
            Regex imageReg = new Regex("[^.]+[.](jpeg|jpg|gif|png|bmp|php)");
            Regex videoReg = new Regex("[^.]+[.](mov|wmv|swf|flv|mpg|mpeg|mp4|mp2|avi|rm)");
#endif

            int defConnections = System.Net.ServicePointManager.DefaultConnectionLimit;
            System.Net.ServicePointManager.DefaultConnectionLimit = 20;

#if false
            TcpConnectionInformation[] tcpConnections = IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpConnections();
            foreach (TcpConnectionInformation info in tcpConnections)
            {
                Console.WriteLine("Local : " + info.LocalEndPoint.Address.ToString()
                + ":" + info.LocalEndPoint.Port.ToString()
                + "\nRemote : " + info.RemoteEndPoint.Address.ToString()
                + ":" + info.RemoteEndPoint.Port.ToString()
                + "\nState : " + info.State.ToString() + "\n\n");
                }
                Console.ReadLine();
            }
#endif

            this.webBrowser.DocumentCompleted += new WebBrowserDocumentCompletedEventHandler(webBrowser_DocumentCompleted);
            this.webBrowser.ScriptErrorsSuppressed = true;
            ResetBrowserBg();

            // Extract web link column indexes.
            WebColpage =       this.colbh_page.Index;
            WebColhref =       this.colbh_link.Index;
            WebColpath =       this.colbh_path.Index;
            WebColextn =       this.colbh_extn.Index;
            WebColzone =       this.colbh_zone.Index;
            WebCollocal =      this.colbh_local.Index;
            WebColextra =      this.colbh_extra.Index;
            WebColimgAlt =     this.colbh_imgAlt.Index;
            WebColimgWidth =   this.colbh_imgWidth.Index;
            WebColimgHeight =  this.colbh_imgHeight.Index;
            WebColStatus =     this.colbh_status.Index;

            scanCmd = ScanCmd.eScanNone;
            this.scanFtpBtn.Enabled = true;
        }

        AboutDlg aboutDlg = null;
        private void logo_Click(object sender, EventArgs e)
        {
            this.aboutDlg = new AboutDlg();
            this.aboutDlg.Show();
        }

        private void title_Click(object sender, EventArgs e)
        {
            this.aboutDlg = new AboutDlg();
            this.aboutDlg.Show();
        }
        #endregion

        #region ===== General Purpose Helper routines =====

        #region ----- List Functions
        /// <summary>
        /// Column header click fires sort.
        /// Supports two tier sorting.
        /// </summary>
        private void ColumnSort_Click(object sender, ColumnClickEventArgs e)
        {
            ListView listView = sender as ListView;
            ListViewColumnSorter sorter = listView.ListViewItemSorter as ListViewColumnSorter;
            if (sorter == null)
                return;

            if (listView.Groups.Count != 0)
                MessageBox.Show("Sorting does not work when in 'Group' mode");

            // Determine if clicked column is already the column that is being sorted.
            if (e.Column == sorter.SortColumn1)
            {
                // Reverse the current sort direction for this column.
                if (sorter.Order1 == SortOrder.Ascending)
                    sorter.Order1 = SortOrder.Descending;
                else
                    sorter.Order1 = SortOrder.Ascending;
            }
            else
            {
                // Set the column number that is to be sorted; default to ascending.
                sorter.SortColumn2 = sorter.SortColumn1;
                sorter.Order2 = sorter.Order1;
                sorter.SortColumn1 = e.Column;
                sorter.Order1 = SortOrder.Ascending;
            }

            // Clear old arrows and set new arrow
            foreach (ColumnHeader colHdr in listView.Columns)
                colHdr.ImageIndex = 4;

            if (sorter.SortColumn1 != sorter.SortColumn2)
                listView.Columns[sorter.SortColumn2].ImageIndex = (sorter.Order2 == SortOrder.Ascending) ? 2 : 3;

            listView.Columns[sorter.SortColumn1].ImageIndex = (sorter.Order1 == SortOrder.Ascending) ? 0 : 1;

            // Perform the sort with these new sort options.
            if (listView != null)
                listView.Sort();
        }

        private bool FindItemInColumn(ListView listView, string toFind, int column)
        {
            if (listView.Items.Count != 0)
            foreach (ListViewItem lvItem in listView.Items)
            {
                if (lvItem.SubItems[column].Text == toFind)
                    return true;
            }
            return false;
        }
        #endregion

        #region ---- Tree Functions
        string TreeFullKey(TreeNode node)
        {
            StringBuilder strings = new StringBuilder();
            while (node.Parent != null)
            {
                if (strings.Length != 0)
                    strings.Insert(0, "\\");
                strings.Insert(0, node.Name);
                node = node.Parent;
            }
            return strings.ToString();
        }

        int TreeOpenDepth(TreeNode node, int depth)
        {
            int branchDepth = depth;
            if (node.IsExpanded)
            {
                depth++;
                foreach (TreeNode childNode in node.Nodes)
                {
                    branchDepth = Math.Max(TreeOpenDepth(childNode, depth), branchDepth);
                }
            }
            return branchDepth;
        }

        void TreeCloseDepth(TreeNode node, int depth, int closeDepth)
        {
            if (node.IsExpanded)
            {
                depth++;
                if (depth <= closeDepth)
                {
                    foreach (TreeNode childNode in node.Nodes)
                        TreeCloseDepth(childNode, depth, closeDepth);
                }
                else
                {
                    node.Collapse();
                }
            }
        }

        void TreeOpenDepth(TreeNode node, int depth, int openDepth)
        {
            depth++;
            node.Expand();
            if (depth < openDepth)
            {
                foreach (TreeNode childNode in node.Nodes)
                    TreeOpenDepth(childNode, depth, openDepth);
            }
        }

        void TreeOpenDepth(TreeView treeView)
        {
            if (treeView.Nodes.Count != 0)
            {
                int openDepth = TreeOpenDepth(treeView.Nodes[0], 0);
                TreeOpenDepth(treeView.Nodes[0], 0, openDepth + 1);
                treeView.SelectedNode.EnsureVisible();
            }
        }

        private void TreeCollapseSingle(TreeNode node)
        {
            if (node.Nodes.Count == 0)
            {
                while (node.Parent != null && node.Parent.Nodes.Count == 1)
                {
                    node.Parent.Name = node.Parent.Name + "\\" + node.Name;
                    node.Parent.Text = node.Parent.Text + "\\" + node.Text;
                    node.Parent.BackColor = node.BackColor;
                    node = node.Parent;
                    node.Nodes[0].Remove();
                }
            }
            else
            {
                foreach (TreeNode childNode in node.Nodes)
                {
                    TreeCollapseSingle(childNode);
                }
            }
        }
        #endregion

        /// <summary>
        /// Convert relative url path to absolution.
        /// </summary>
        /// <param name="urlStr"></param>
        /// <param name="basePath"></param>
        /// <returns></returns>
        private string AbsolutePath(string urlStr, Uri basePath)
        {
            bool isRelative = true;
            if (Uri.IsWellFormedUriString(urlStr, UriKind.RelativeOrAbsolute) && urlStr.Contains(':'))
            {
                try
                {
                    Uri bgUrl = new Uri(urlStr);
                    isRelative = !bgUrl.IsAbsoluteUri;
                }
                catch (Exception ex)
                {
                }
            }

            int pos = urlStr.IndexOf('#');
            if (pos != -1)
                urlStr = urlStr.Remove(pos);

            if (isRelative)
            {
                urlStr = basePath.AbsoluteUri.Substring(0, basePath.AbsoluteUri.LastIndexOf('/') + 1) + urlStr;
                Uri uri = new Uri(urlStr);
                urlStr = uri.AbsoluteUri;
                if (urlStr.Contains(".."))
                {
                    string[] parts = urlStr.Split('/');
                    int outIdx = 0;
                    for (int inIdx = 0; inIdx != parts.Length; inIdx++)
                    {
                        if (parts[inIdx].Equals(".."))
                            outIdx--;
                        else
                            parts[outIdx++] = parts[inIdx];
                    }
                    urlStr = string.Join("/", parts, 0, outIdx);
                }
            }

            return urlStr.ToLower();
        }

        private string GetLink(string path)
        {
            int pos = path.IndexOfAny(new char[] { '?', '#', ',' });
            if (pos != -1)
                path = path.Remove(pos);
            return path;
        }

        private string GetExtra(string path)
        {
            if (path.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                return string.Empty;

            int pos = path.IndexOfAny(new char[] { '?', '#' });
            if (pos != -1)
                return path.Remove(0, pos);
            return string.Empty;
        }

        private string GetExtension(string path)
        {
            return Path.GetExtension(GetLink(path));
        }

        private string GetLocal(string localPath, string path)
        {
            if (path.StartsWith(localPath, StringComparison.OrdinalIgnoreCase))
                return "LocalDir";

            Uri localUri = new Uri(localPath);
            Uri testUri = new Uri(path);
            if (localUri.Host.Equals(testUri.Host, StringComparison.OrdinalIgnoreCase))
                return "LocalHost";

            return "Remote";
        }

        private string RemoveHTLEscapeCodes(string rawString)
        {
            // ToDo - add additional escape sequences.
            return rawString.Replace("&amp;", "&");
        }
        #endregion

        #region ==== Manage registry to save and restore application settings

        string keyWeb = "web";
        string keyFtp = "ftp";
        string keyDir = "dir";

        /// <summary>
        /// Load Registry and restore application state
        /// </summary>
        private void LoadFromRegistry()
        {
            int tagIdx = 0;
            string urlStr = null;
            RegistryKey regUrl = this.regKey.CreateSubKey(keyWeb);
            while ((urlStr = regUrl.GetValue(tagIdx.ToString("000"), null) as string) != null)
            {
                this.browserHistory.Items.Add(urlStr);
                tagIdx++;
            }

            LoadFtpFromRegistry();
            LoadDirFromRegistry();
        }

        private void LoadFtpFromRegistry()
        {
            int tagIdx = 0;
            string ftpStr = null;
            RegistryKey regFtp = this.regKey.CreateSubKey(keyFtp);
            List<FtpDlg.FtpCfg> ftpCfgList = new List<FtpDlg.FtpCfg>();
            this.ftpHistory.Items.Clear();

            while ((ftpStr = regFtp.GetValue(tagIdx.ToString("000"), null) as string) != null)
            {
                string[] fields = ftpStr.Split('|');
                if (fields.Length >= 5)
                {
                    FtpDlg.FtpCfg ftpCfg = new FtpDlg.FtpCfg() { nameId = fields[0], server = fields[1], user = fields[2], password = fields[3], directory = fields[4] };
                    ftpCfgList.Add(ftpCfg);
                    this.ftpHistory.Items.Add(ftpCfg.nameId);
                }
                tagIdx++;
            }

            if (this.ftpDlg != null)
                this.ftpDlg.ConfigurationList = ftpCfgList;

            if (this.ftpHistory.Items.Count != 0)
                this.ftpHistory.SelectedIndex = 0;     // TODO - remember and restore last selected ftp nameId
        }

        private void LoadDirFromRegistry()
        {
            int tagIdx = 0;
            string dirStr = null;
            RegistryKey regDir = this.regKey.CreateSubKey(keyDir);

            while ((dirStr = regDir.GetValue(tagIdx.ToString("000"), null) as string) != null)
            {
                if (this.localHistory.Items.Count == 0 || this.localHistory.FindString(dirStr) == -1)
                {
                    this.localHistory.Items.Add(dirStr);
                }
                tagIdx++;
            }

            if (this.localHistory.Items.Count != 0)
                this.localHistory.SelectedIndex = 0;     // TODO - remember and restore last selected ftp nameId
        }

        /// <summary>
        /// Save application state to registry
        /// </summary>
        private void SaveToRegistry()
        {
            try
            {
                string appName = Application.ProductName;
                Microsoft.Win32.Registry.CurrentUser.DeleteSubKeyTree(@"Software\" + appName);
                this.regKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\" + appName);
            }
            catch { }

            int urlCnt = this.browserHistory.Items.Count;
            RegistryKey regUrl = this.regKey.CreateSubKey(keyWeb);
            for (int tagIdx = 0; tagIdx != urlCnt; tagIdx++)
            {
                string urlStr = this.browserHistory.Items[tagIdx].ToString();
                regUrl.SetValue(tagIdx.ToString("000"), urlStr);
            }

            if (this.ftpDlg != null)
            {
                int ftpCnt = this.ftpDlg.ConfigurationList.Count;
                RegistryKey regFtp = this.regKey.CreateSubKey(keyFtp);
                for (int tagIdx = 0; tagIdx != ftpCnt; tagIdx++)
                {
                    string ftpStr = String.Join("|", this.ftpDlg.ConfigurationList[tagIdx].ToArray());
                    regFtp.SetValue(tagIdx.ToString("000"), ftpStr);
                }

                this.ftpDlg.Close();
                this.ftpDlg = null;
            }

            int dirCnt = this.localHistory.Items.Count;
            RegistryKey regDir = this.regKey.CreateSubKey(keyDir);
            for (int tagIdx = 0; tagIdx != dirCnt; tagIdx++)
            {
                regDir.SetValue(tagIdx.ToString("000"), this.localHistory.Items[tagIdx].ToString());
            }
        }

        static public string ProductNameAndVersion()
        {
            string appName = Application.ProductName;
            string appVern = Application.ProductVersion;
            return appName + "V" + appVern.Substring(0, 3); //  Get part of versoin string "n.n"
        }

        private void openRegistry_Click(object sender, EventArgs e)
        {
            string appName = Application.ProductName;

            // Preset last place RegEdit visited to our registry section
            RegistryKey regEditKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Applets\Regedit");
            if (System.Environment.OSVersion.Version.Major >= 6)
                regEditKey.SetValue("LastKey", @"Computer\HKEY_CURRENT_USER\Software\" + appName);
            else
                regEditKey.SetValue("LastKey", @"My Computer\HKEY_CURRENT_USER\Software\" + appName);
            regEditKey.Close();

            // Launch RegEdit which will default at the last place it was (our stuff).
            System.Diagnostics.Process.Start("regedit.exe");
        }

        string GetMd5Hash(string str)
        {
            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5.ComputeHash(Encoding.UTF8.GetBytes(str));
            string hashStr = string.Empty;
            StringBuilder strBuilder = new StringBuilder();
            foreach (byte value in data)
            {
                strBuilder.Append(value.ToString("x2"));
            }

            return strBuilder.ToString();
        }
        #endregion

        private void timer_Tick(object sender, EventArgs e)
        {
            switch (this.scanCmd)
            {
                case ScanCmd.eScanHTTP:
                    if (this.webBrowserBgDone)
                    {
                        lock (webQueue)
                        {
                            if (webQueue.Count != 0)
                            {
                                WebMsg webMsg = webQueue.Dequeue();
                                switch (webMsg.action)
                                {
                                    case WebMsg.Action.eRequest:
                                        string ext = GetExtension(webMsg.uri.AbsoluteUri);
                                        bool ignore = webMsg.uri.Query.Contains("?");
                                        if (!ignore)
                                        {
                                            if (webMsg.isChild && (regexHtmlExtn.IsMatch(ext) || ext.Length == 0))
                                            {
                                                System.Diagnostics.Debug.WriteLine("Drill into " + webMsg.uri.AbsoluteUri);
                                                this.webBrowserBgDone = false;
                                                this.requestTimer.Reset();
                                                this.requestTimer.Start();
                                                this.statusTx.Text = webMsg.uri.AbsolutePath;
                                                webBrowserBg.Navigate(webMsg.uri);
                                            }
                                            else
                                            {
                                                this.webResponseCnt++;
                                                System.Diagnostics.Debug.WriteLine(this.webResponseCnt + " Add " + webMsg.uri.AbsoluteUri); // #####
                                                HttpWebRequest webRequest = (HttpWebRequest)HttpWebRequest.Create(webMsg.uri);
                                                webRequest.Timeout = 2 * 1000;
                                                webRequest.AllowAutoRedirect = false;
                                                webRequest.BeginGetResponse(new AsyncCallback(WebFinishRequest), webRequest);
                                            }
                                        }
                                        break;

                                    case WebMsg.Action.eResponse:
                                        this.webResponseCnt--;
                                        System.Diagnostics.Debug.WriteLine(this.webResponseCnt + " done " + webMsg.uri.AbsoluteUri); // #####

                                        WebSetStatus(webMsg.uri.AbsoluteUri, webMsg.response);
                                        break;
                                }
                            }
                            else if (responseTimer.IsRunning && responseTimer.Elapsed.Seconds > 10)
                            {
                            }
                            else // if (webResponseCnt == 0)
                            {
                                this.scanCmd = ScanCmd.eScanNone;
                            }
                        }
                    }
                    else if (requestTimer.IsRunning && requestTimer.Elapsed.Seconds > 10)
                    {
                        requestTimer.Stop();
                        this.statusTx.Text = "Timed out " + webBrowserBg.Url.AbsolutePath;
                        ListViewItem item = this.webFileView.FindItemWithText(webBrowserBg.Url.AbsolutePath, true, 0);
                        if (item != null)
                        {
                            // TODO - mark in red, 
                            System.Diagnostics.Debug.WriteLine("bad href");
                        }
                        ResetBrowserBg();
                        webBrowserBgDone = true;
                    }
                    break;

                case ScanCmd.eScanFTP:
                    /*
                    attribute   ? ??????    ????    Size Date         file
                    drwxr-xr-x  2 360664    1001    4096 Dec 21 04:10 .tmp_sess_dir
                     * 
                     0 = path
                     1 = file
                     2 = ext
                     3 = size
                     4 = date
                     5 = type
                     */
                    lock (ftpThreadItem.ftpInfo.m_fileList)
                    {
                        if (ftpThreadItem.ftpInfo.m_fileList.Count != 0)
                        {
                            string lastFile = string.Empty;
                            foreach (string path in ftpThreadItem.ftpInfo.m_fileList)
                            {
                                string[] fileParts = path.Split('|');
                                ListViewItem ftpItem = ftpListView.Items.Add(fileParts[0]);
                                ftpItem.SubItems.Add(Path.GetFileName(fileParts[0]));
                                ftpItem.SubItems.Add(Path.GetExtension(fileParts[0]));
                                ftpItem.SubItems.Add(fileParts[1]);
                                ftpItem.SubItems.Add(fileParts[2]);
                                ftpItem.SubItems.Add("file");
                                lastFile = path;

                                string[] folders = fileParts[0].Split(new char[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
                                TreeNode node = ftpTreeView.Nodes[0];
                                foreach (string folder in folders)
                                {
                                    if (folder.Length != 0)
                                    {
                                        TreeNode[] nodes = node.Nodes.Find(folder, true);
                                        if (nodes.Length == 0)
                                            node = node.Nodes.Add(folder, folder);
                                        else
                                            node = nodes[0];
                                        node.Expand();
                                        node.EnsureVisible();
                                    }
                                }
                            }
                            this.statusTx.Text = string.Format("FTP {0} {1} {2}", ftpThreadItem.ftpInfo.m_nameId,
                                ftpThreadItem.ftpInfo.m_host, lastFile);
                            ftpThreadItem.ftpInfo.m_fileList.Clear();
                            ftpListStatus.Text = ftpListView.Items.Count.ToString("#,##0");
                        }
                    }
                    if (ftpThreadItem.IsDone)
                        this.scanCmd = ScanCmd.eScanNone;
                    break;

                default:
                    timer.Stop();
                    this.scanWebBtn.Enabled =
                    this.scanFtpBtn.Enabled = true;
                    this.abortToolBtn.Enabled =
                    this.abortWebBtn.Enabled =
                    this.abortFtpBtn.Enabled = false;
                    this.statusProgBar.Visible = this.bubbleBox.Enabled = false;
                    this.statusTx.Text = "Scan Completed";
                    break;
            }
        }
        
        private void abortScanBtn_Click(object sender, EventArgs e)
        {
            this.abortScan = true;
            switch (scanCmd)
            {
                case ScanCmd.eScanHTTP:
                    webBrowser.Stop();
                    lock (webQueue)
                        webQueue.Clear();
                    webResponseCnt = 0;
                    break;
                case ScanCmd.eScanFTP:
                    if (this.ftpThreadItem != null)
                    {
                        this.ftpThreadItem.ftpInfo.m_abort = true;
                        if (this.ftpThreadItem.ftpInfo != null && this.ftpThreadItem.ftpInfo.m_reqFTP != null)
                            this.ftpThreadItem.ftpInfo.m_reqFTP.Abort();
                    }
                    break;
                case ScanCmd.eScanLocal:
                    break;
            }
        }

        #region ==== Web Browser, List, Tree 

        /// <summary>
        /// Process 'enter' in browser url text box, update history and open browser.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void browserURL_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                webBrowser.Navigate(webPath.Text);

                bool found = false;
                foreach (string hist in browserHistory.Items)
                {
                    found = (hist == webPath.Text);
                    if (found)
                        break;

                }

                if (!found)
                {
                    browserHistory.Items.Add(webPath.Text);
                }
            }
        }

        private void webTreeView_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                TreeView treeView = sender as TreeView;
                treeView.SelectedNode = e.Node;
            }
        }
        /// <summary>
        /// Web Browser history selected, load and parse page.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void browserHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            BrowsePage((string)browserHistory.SelectedItem);
        }

        /// <summary>
        /// View url in web browser, saving link in history.
        /// </summary>
        /// <param name="url"></param>
        private void BrowsePage(string url)
        {
            BrowseCurrentUrl(url);
            webBrowser.Navigate(webPath.Text);
        }

        /// <summary>
        /// Load url into web browser.
        /// </summary>
        /// <param name="url"></param>
        void BrowseCurrentUrl(string url)
        {
            url = RemoveHTLEscapeCodes(url);

            webPath.Text = url;
            if (browserHistory.Items.Contains(url) == false && browserHistory.Items.Count < 20)
                browserHistory.Items.Add(url);
        }

        /// <summary>
        /// Web browser page loading completed, parse page styles, images and links.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void webBrowser_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
            if (this.webBrowser.Url != null)
                BrowseCurrentUrl(this.webBrowser.Url.AbsoluteUri);
            WebParsePage( );
        }

        /// <summary>
        /// Background web browser page loading completed, parse page styles, images and links.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void webBrowserBg_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
            if (this.webBrowserBg.Url.IsFile || !string.IsNullOrEmpty(this.webBrowserBg.Url.Host))
            {
                WebParseTree(this.webBrowserBg, true);
            }
            webBrowserBgDone = true;
            requestTimer.Stop();
        }

        void WebFinishRequest(IAsyncResult result)
        {
            string status = this.missingStr;
            string hrefStr = "-";
            try
            {
                HttpWebRequest webRequest = result.AsyncState as HttpWebRequest;
                hrefStr = webRequest.RequestUri.AbsoluteUri;
                HttpWebResponse webResponse = webRequest.EndGetResponse(result) as HttpWebResponse;
                // hrefStr = webResponse != null ? webResponse.ResponseUri.AbsoluteUri : this.missingStr;
                status = webResponse.StatusDescription;
                if (webResponse.StatusCode == HttpStatusCode.Found && webResponse.Headers["Location"].ToLower().Contains("error"))
                {
                    Uri uri = new Uri(webResponse.Headers["Location"]);
                    status = uri.PathAndQuery;
                }
            }
            catch (Exception ex)
            {
                status = ex.Message;
            }

            WebEnqueueResponse(hrefStr, status);
#if false
            if (webResponse.StatusCode != HttpStatusCode.OK)
            {
                // What to do with bad response.
                System.Diagnostics.Debug.WriteLine(webResponse.StatusDescription);
            }

            string contentType = webResponse.ContentType;
            System.Diagnostics.Debug.WriteLine("Get " + contentType + " " + hrefStr);

            // Stream resStream = webResponse.GetResponseStream();
#endif
        }

        /// <summary>
        /// Parse page styles, images and links.
        /// </summary>
        const string none = "-";
        private void WebParsePage()
        {
            try
            {
                if (webLastUrl == this.webBrowser.Url)
                {
                    doUpdateWebInfo = true;
                    return;
                }

                this.webLastUrl = this.webBrowser.Url;

                if (!this.doUpdateWebInfo)
                {
                    this.doUpdateWebInfo = true;
                    this.webBrowser.Document.BackColor = Color.DarkBlue;
                    return;
                }

                this.webFileView.Items.Clear();
                this.webPages.Clear();
                WebUpdateStatus();
                this.webTreeView.Nodes.Clear();
                this.webTreeView.Nodes.Add(this.webBrowser.Url.AbsoluteUri);
                this.webGoodCount = this.webFailCount = 0;

                this.webReport.DocumentText = "<html><h2>Web Report</h2></html>";

                if (this.webBrowser.Url == null)
                    return;

                this.webPath.Text = this.webBrowser.Url.AbsoluteUri;
                this.webBasePage = this.webBrowser.Url.AbsoluteUri.Substring(0, this.webBrowser.Url.AbsoluteUri.LastIndexOf('/') + 1).ToLower();
                WebParseTree(this.webBrowser, this.doScanWeb);
                WebSetStatus(this.webBasePage, this.okStr);
                this.doScanWeb = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        #region ==== Web Tree Tool Bar
        private void webTreeOpenAllBtn_Click(object sender, EventArgs e)
        {
            TreeOpenDepth(this.webTreeView);
        }

        private void webTreeCloseAllBtn_ButtonClick(object sender, EventArgs e)
        {
            if (this.localTreeView.Nodes.Count != 0)
            {
                int openDepth = TreeOpenDepth(this.webTreeView.Nodes[0], 0);
                TreeCloseDepth(this.webTreeView.Nodes[0], 0, openDepth - 1);
            }
        }

        private void webTreeCollapseSingleBtn_Click(object sender, EventArgs e)
        {
            if (webTreeView.Nodes.Count != 0)
                TreeCollapseSingle(webTreeView.Nodes[0]);
        }

       
        #endregion

        private void WebUpdateTree(string path)
        {
            string[] folders = path.Split(new char[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
            if (webTreeView.Nodes.Count == 0)
                webTreeView.Nodes.Add(string.Empty);
            TreeNode node = webTreeView.Nodes[0];
            foreach (string folder in folders)
            {
                if (folder.Length != 0)
                {
                    TreeNode[] nodes = node.Nodes.Find(folder, true);
                    if (nodes.Length == 0)
                        node = node.Nodes.Add(folder, folder);
                    else
                        node = nodes[0];
                    node.Expand();
                    node.EnsureVisible();
                }
            }
        }

        private TreeNode FindNode(TreeNode[] nodes, string[] path, int pathIdx)
        {
            if (pathIdx >= path.Length)
                return nodes[0];

            foreach (TreeNode node in nodes)
            {
                TreeNode[] nextNodes = node.Nodes.Find(path[pathIdx], true);
                if (nodes.Length != 0)
                    return FindNode(nextNodes, path, pathIdx+1);
            }

            return null;
        }
        
        private TreeNode FindNode(TreeNodeCollection baseNodes, string path)
        {
            if (string.IsNullOrEmpty(path) || baseNodes.Count == 0)
                return null;

            string[] folders = path.Split(new char[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
            TreeNode[] nodes = new TreeNode[] { baseNodes[0] };
            return FindNode(nodes, folders, 0);
        }

        private bool WebAddFile(string zone, string page, string path)
        {
            if (!FindItemInColumn(this.webFileView, path, WebColhref))
            {
                if (GetLocal(this.webBasePage, path) == "Remote")
                    System.Diagnostics.Debug.WriteLine("Remote");

                ListViewItem fileItem = this.webFileView.Items.Add(page);   // 0 = page
                fileItem.SubItems.Add(path);                                // 1 = link (href)
                fileItem.SubItems.Add(GetLink(path));                       // 2 = path
                fileItem.SubItems.Add(GetExtension(path));                  // 3 = extn
                fileItem.SubItems.Add(zone);                                // 4 = zone
                fileItem.SubItems.Add(GetLocal(this.webBasePage, path));    // 5 = local
                fileItem.SubItems.Add(GetExtra(path));                      // 6 = extra
                WebUpdateTree(GetLink(path));
                return true;
            }

            return false;
        }

        private void WebAddImage(string zone, string page, mshtml.HTMLImg img)
        {
            if (!FindItemInColumn(this.webFileView, img.src, WebColhref))
            {
                ListViewItem imgItem = this.webFileView.Items.Add(page);       // 0 WebColpage;
                imgItem.SubItems.Add(img.src);                                 // 1 link (href)
                imgItem.SubItems.Add(GetLink(img.src));                        // 2 path
                imgItem.SubItems.Add(GetExtension(img.src));                   // 3 extn
                imgItem.SubItems.Add("Image");                                 // 4 zone
                imgItem.SubItems.Add(GetLocal(this.webBasePage, img.src));     // 5 local
                imgItem.SubItems.Add(GetExtra(img.src));                       // 6 extra
                imgItem.SubItems.Add(img.alt);                                 // 7 alt
                imgItem.SubItems.Add(img.width.ToString());                    // 8 WebColimgWidth
                imgItem.SubItems.Add(img.height.ToString());                   // 9 WebColimgHeight
                imgItem.SubItems.Add(okStr);                                   // 10 status
                imgItem.SubItems.Add(img.fileSize);                            // 11 fileSize

                string fileModDtStr = "none";
                try
                {
                    fileModDtStr = img.fileModifiedDate;
                }
                catch
                {  }

                imgItem.SubItems.Add(fileModDtStr);                         // 12 date

                if (img.parentElement is mshtml.HTMLAnchorElement)
                {
                    mshtml.HTMLAnchorElement parentHtml = (mshtml.HTMLAnchorElement)img.parentElement;
                    // imgItem.SubItems[3].Text = parentHtml.href;
                }

                WebUpdateTree(GetLink(img.src));
            }
        }

        private void WebSetStatus(string hrefStr, string response)
        {
            ListViewItem item = null;
            foreach (ListViewItem lvItem in this.webFileView.Items)
            {
                if (lvItem.SubItems[WebColhref].Text == hrefStr)
                {
                    item = lvItem;
                    break;
                }
            }

            if (item == null)
            {
                System.Diagnostics.Debug.WriteLine("missing status for " + hrefStr);
                return;
            }

            if (response == "Found")
                response = "Not Found";     // 404 error, should never get here, handled in response.

            TreeNode node = FindNode(webTreeView.Nodes, GetLink(hrefStr));
            bool addStatus = item.SubItems.Count <= WebColStatus;
            bool cntStatus = item.BackColor == this.webFileView.BackColor;

            if (response == this.okStr)
            {
                if (cntStatus)
                {
                    item.BackColor = Color.LightGreen;
                    if (node != null)
                        node.BackColor = Color.LightGreen;
                    this.webGoodCount++;
                    response = string.Format("OK #{0}", this.webGoodCount);
                }
            }
            else if (response == this.ignoreStr)
            {
                if (cntStatus)
                {
                    item.BackColor = Color.LightBlue;
                    if (node != null)
                        node.BackColor = Color.LightBlue;
                }
            }
            else
            {
                if (cntStatus)
                {
                    item.BackColor = Color.LightPink;
                    if (node != null)
                        node.BackColor = Color.LightPink;
                    this.webFailCount++;
                }
            }

            while (item.SubItems.Count <= WebColStatus)
                item.SubItems.Add(string.Empty);

            if (string.IsNullOrEmpty(item.SubItems[WebColStatus].Text))
                item.SubItems[WebColStatus].Text = response;

            WebUpdateStatus();
        }

        /// <summary>
        /// Parse page styles, images and links, optionally recursing into links to travers web tree.
        /// </summary>
        /// <param name="browser"></param>
        /// <param name="recurse"></param>
        private void WebParseTree(WebBrowser browser, bool recurse)
        {
            // HtmlElement body = browser.Document.GetElementsByTagName("body")[0];
            string page = browser.Url.AbsoluteUri;
            if (this.abortScan || webPages.Contains(page))
                return;
            webPages.Add(page);
            WebSetStatus(page, this.okStr);
            mshtml.HTMLDocument domDoc = browser.Document.DomDocument as mshtml.HTMLDocument;

            if (domDoc != null)
            {
                //
                // ----------- Extract links from Scripts -----------
                //
                try
                {
                    foreach (mshtml.IHTMLScriptElement script in domDoc.scripts)
                    {
                        if (this.abortScan || this.webFileView.Items.Count > this.maxWebLinkCount)
                            break;

                        string scriptPath = script.src != null ? script.src : string.Empty;
                        scriptPath = AbsolutePath(scriptPath, browser.Document.Url);
                        WebAddFile("Scripts " + script.type, page, scriptPath);

                        if (recurse)    // Optionally recurse.
                        {
                            // Queue href for loading.
                            bool isChild = scriptPath.StartsWith(webPath.Text, StringComparison.OrdinalIgnoreCase);
                            WebEnqueueRequest(scriptPath, isChild);
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex.Message);
                }

                //
                // ----------- Extract links from Style Sheets -----------
                //
                try
                {
                    foreach (mshtml.IHTMLStyleSheet styleSheet in domDoc.styleSheets)
                    {
                        // URL(data:[<MIME-type>][;charset=<encoding>][;base64],<data>)
                        // URL(path)
                        foreach (Match item in regexValidUrl.Matches(styleSheet.cssText))
                        {
                            if (this.abortScan || this.webFileView.Items.Count > this.maxWebLinkCount)
                                break;
                            string urlStr = item.Groups[1].Value;
                            if (item.Groups[2].Value.Length > 100)
                            {
                                // If URL has a data payload, compute its MD5
                                urlStr += " {" + GetMd5Hash(item.Groups[2].Value) + "}";
                            }
                            if (urlStr.Length > 100)
                                System.Diagnostics.Debug.WriteLine(urlStr);

                            if (regexQuote.IsMatch(urlStr))
                                urlStr = regexQuote.Matches(urlStr)[0].Groups[1].Value;

                            string stylePath = AbsolutePath(urlStr, browser.Document.Url);
                            WebAddFile("Style", page, stylePath);

                            if (recurse)    // Optionally recurse.
                            {
                                // Queue href for loading.
                                bool isChild = stylePath.StartsWith(webPath.Text, StringComparison.OrdinalIgnoreCase);
                                WebEnqueueRequest(stylePath, isChild);
                            }
                        }
                    }

                    string style_bgImage = domDoc.body.style.backgroundImage;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex.Message);
                }
            }

            //
            // ----------- Extract image links  -----------
            //
            foreach (HtmlElement elem in browser.Document.Images)
            {
                if (this.abortScan || this.webFileView.Items.Count > this.maxWebLinkCount)
                    break;
                try
                {
                    mshtml.HTMLImg img;
                    img = (mshtml.HTMLImg)elem.DomElement;
                    WebAddImage("Image", page, img);
                    WebSetStatus(img.src, img.width != 0 ? this.okStr : "Missing");
                }
                catch (Exception ex)
                {
                    this.webFileView.Items.Add(ex.Message);
                }
            }

            //
            // ----------- Extract links  -----------
            //
            foreach (HtmlElement elem in browser.Document.Links)
            {
                mshtml.HTMLAnchorElement anchor;
                anchor = (mshtml.HTMLAnchorElement)elem.DomElement;

                string hrefStr = AbsolutePath(anchor.href, browser.Document.Url);
                bool ignore = browser.Document.Url.AbsoluteUri.Contains('?');

                if (!ignore)
                if (!FindItemInColumn(this.webFileView, hrefStr, WebColhref))
                {
                    if (WebAddFile("Link", page, hrefStr))
                    {
                        if (recurse)    // Optionally recurse
                        {
                            // Queue href for loading.
                            bool isChild = hrefStr.StartsWith(webPath.Text, StringComparison.OrdinalIgnoreCase);
                            WebEnqueueRequest(hrefStr, isChild);
                        }
                    }

                    if (anchor.hasChildNodes())
                    {
                        mshtml.IHTMLDOMNode node = anchor.firstChild;
                        while (node != null && !this.abortScan && this.webFileView.Items.Count < this.maxWebLinkCount)
                        {
                            if (node is mshtml.HTMLImg)
                            {
                                WebAddFile("Link", page, hrefStr);
                                mshtml.HTMLImg img = node as mshtml.HTMLImg;
                                if (img != null)
                                {
                                    try
                                    {
                                        WebAddImage("Link", page, img);
                                    }
                                    catch (Exception ex)
                                    {
                                        System.Diagnostics.Debug.WriteLine(ex.Message);
                                    }
                                }
                                else
                                {
                                    System.Diagnostics.Debug.WriteLine("Not an image");
                                }
                            }
                            if (node == anchor.lastChild)
                                break;

                            node = node.nextSibling;
                        }
                    }

#if false
                    string val2 = string.Empty;

                    // get something from the html  
                    string key = " alt=";
                    int keyIdx = anchor.innerHTML.IndexOf(key, StringComparison.OrdinalIgnoreCase);
                    if (keyIdx != -1)
                    {
                        keyIdx += key.Length;
                        char c = anchor.innerHTML[keyIdx];
                        if (c == '\'' || c == '\"')
                            keyIdx++;
                        else
                            c = ' ';

                        int keyEnd = anchor.innerHTML.IndexOf(c, keyIdx);
                        if (keyEnd != -1)
                        {
                            val2 = anchor.innerHTML.Substring(keyIdx, keyEnd - keyIdx);
                        }
                    }

                    item.SubItems.Add(val2);
#endif
                }

                // this.broHrefView.Items.Add(elem.OuterHtml);
            }
            WebUpdateStatus();
        }

        private void WebEnqueueRequest(string hrefStr, bool isChild)
        {
            // string extn = GetExtension(hrefStr);
            if (!regexIgnoreUrl.IsMatch(hrefStr))
            {
                lock (webQueue)
                {
                    if (hrefStr.Contains("res"))
                        System.Diagnostics.Trace.WriteLine(hrefStr);
                    Uri webUri;
                    if (Uri.TryCreate(hrefStr, UriKind.Absolute, out webUri) &&
                        webUri.IsAbsoluteUri && webUri.HostNameType == UriHostNameType.Dns)
                    {
                        // System.Diagnostics.Debug.WriteLine("Enqueue " + hrefStr);    // #####
                        WebMsg webMsg = new WebMsg(new Uri(hrefStr), WebMsg.Action.eRequest);
                        webMsg.isChild = isChild;
                        webQueue.Enqueue(webMsg);
                    }
                    else
                    {
                        WebSetStatus(hrefStr, this.ignoreStr);
                    }
                }
            }
            else
            {
                WebSetStatus(hrefStr, this.ignoreStr);
            }
        }

        private void WebEnqueueResponse(string hrefStr, string result)
        {
            // string extn = GetExtension(hrefStr);
            if (!regexIgnoreUrl.IsMatch(hrefStr))
            {
                lock (webQueue)
                {
                    // System.Diagnostics.Debug.WriteLine("Enqueue " + hrefStr);    // #####
                    WebMsg webMsg = new WebMsg(new Uri(hrefStr), WebMsg.Action.eResponse);
                    webMsg.response = result;
                    webQueue.Enqueue(webMsg);
                }
            }
            else
            {
                WebSetStatus(hrefStr, this.ignoreStr);
            }
        }

        private void webScanBtn_Click(object sender, EventArgs e)
        {
            lock (webQueue)
                webQueue.Clear();

            foreach (ListViewItem hrefItem in this.webFileView.Items)
            {
                string hrefStr = hrefItem.SubItems[WebColhref].Text;
                bool isChild = hrefStr.StartsWith(this.webBasePage, StringComparison.OrdinalIgnoreCase);
                WebEnqueueRequest(hrefStr, isChild);
            }

            if (webQueue.Count != 0)
            {
                this.doScanWeb = true;
                this.abortScan = this.scanWebBtn.Enabled = this.scanFtpBtn.Enabled = false;
                this.abortToolBtn.Enabled = this.abortWebBtn.Enabled = true;
                this.statusProgBar.Visible = this.bubbleBox.Enabled =  true;
                this.webResponseCnt = 0;
                this.statusTx.Text = "HTTP Scan Started";
                scanCmd = ScanCmd.eScanHTTP;
                this.timer.Start();
            }
        }

        private void webView_DoubleClick(object sender, EventArgs e)
        {
            if (this.webFileView.SelectedItems.Count != 0)
            {
                string url = webFileView.SelectedItems[0].SubItems[WebColhref].Text;
                this.doUpdateWebInfo = false;
                this.webBrowser.Navigate(url);
            }
        }

        private void webView_KeyUp(object sender, KeyEventArgs e)
        {
            string url = (webFileView.SelectedItems.Count != 0) ?
                webFileView.SelectedItems[0].SubItems[WebColhref].Text : string.Empty;

            if (e.Control)
            {
                if (webFileView.SelectedItems.Count != 0)
                {
                    switch (e.KeyCode)
                    {
                        case Keys.C:
                            Clipboard.SetText(url);
                            break;
                        case Keys.V:
                            webFileView.SelectedItems[0].SubItems[WebColhref].Text = Clipboard.GetText();
                            break;
                    }

                }
            }
            else
            {
                if (webFileView.SelectedItems.Count != 0)
                {
                    switch (e.KeyCode)
                    {
                        case Keys.Up:
                        case Keys.Down:
                        case Keys.Space:
                            this.webPath.Text = url;
                            // Todo - update pulldown url
                            this.doUpdateWebInfo = false;
                            this.webBrowser.Navigate(url);
                            break;
                    }
                }
            }

        }

        static string StringFromStream(Stream inStream)
        {
            string tempString = null;
            int count = 0;
            StringBuilder sb = new StringBuilder();
            byte[] buf = new byte[15000];

            do
            {
                // fill the buffer with data
                count = inStream.Read(buf, 0, buf.Length);

                // make sure we read some data
                if (count != 0)
                {
                    // translate from bytes to ASCII text
                    tempString = Encoding.ASCII.GetString(buf, 0, count);

                    // save results
                    sb.Append(tempString);
                }
            }
            while (count > 0); // any more data to read?

            return sb.ToString();
        }

        string MD5FromStream(Stream inStream)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] md5Bytes = md5.ComputeHash(inStream);

            StringBuilder strBuilder = new StringBuilder();
            foreach (byte value in md5Bytes)
            {
                strBuilder.Append(value.ToString("x2"));
            }

            return strBuilder.ToString();
        }

        static Stream WebLoadObject(string strURL)
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(strURL);

                // execute the request
                request.UserAgent = "Mozilla/5.0 (Windows NT 6.1; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/39.0.2171.71 Safari/537.36";
                //     request.AllowAutoRedirect = false; 
                //     request.MaximumAutomaticRedirections = 1;
                request.Timeout = 5000;
                request.ServicePoint.ConnectionLeaseTimeout = 5000;
                request.ServicePoint.MaxIdleTime = 5000;

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                bool okay =  (response.StatusCode == HttpStatusCode.OK);

                if (okay && request.AllowAutoRedirect && !response.ResponseUri.Equals(request.RequestUri))
                {
                    // Note - if you disable redirect you also break functional page links.
                    //
                    // Try and detect ISP Domain Helper service mapping a failed page load to a 
                    // user friendly error presentation page. 
                    // Comcast example: comcast.com/site/error/error_xxx.html
                    // See xfinity DNSSEC is enhanced security
                   
                    if (response.ResponseUri.GetLeftPart(UriPartial.Path).ToLower().Contains("error"))
                    {
                        response.Close();
                        return null;
                    }
                }

                if (!okay)
                {
                    // What to do with bad response.
                    System.Diagnostics.Debug.WriteLine(response.StatusDescription);
                }

                string contentType = response.ContentType;
                System.Diagnostics.Debug.WriteLine("Get " + contentType);

                Stream resStream = response.GetResponseStream();
                // retVal = StringFromStream(resStream);
                return resStream;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return null; 
        }

        bool browserBgInit = false;
        private void ResetBrowserBg()
        {
            // webBrowser = new WebBrowser();
            webBrowserBg.Stop();

            if (!browserBgInit)
            {
                browserBgInit = true;
                webBrowserBg.Navigate(string.Empty);
                webBrowserBg.DocumentCompleted += new WebBrowserDocumentCompletedEventHandler(webBrowserBg_DocumentCompleted);

                webBrowserBg.ScriptErrorsSuppressed = true;

                // Subscribe to Event(s) with the WindowsInterop Class
                WindowsInterop.SecurityAlertDialogWillBeShown +=
                    new GenericDelegate<Boolean, Boolean>(this.WindowsInterop_SecurityAlertDialogWillBeShown);

                WindowsInterop.ConnectToDialogWillBeShown +=
                    new GenericDelegate<String, String, Boolean>(this.WindowsInterop_ConnectToDialogWillBeShown);
            }
        }

        #region ===== Web List View Context menu
        private string GetDefaultBrowser()
        {
            string browser = string.Empty;
            RegistryKey key = null;
            try
            {
                key = Registry.ClassesRoot.OpenSubKey(@"HTTP\shell\open\command", false);

                //trim off quotes
                browser = key.GetValue(null).ToString().ToLower().Replace("\"", "");
                if (!browser.EndsWith("exe"))
                {
                    //get rid of everything after the ".exe"
                    browser = browser.Substring(0, browser.LastIndexOf(".exe") + 4);
                }
            }
            finally
            {
                if (key != null) key.Close();
            }
            return browser;
        }

        private string GetPathForMenu(object sender, int col, ListView listView, TreeView treeView)
        {
            ToolStripItem item = sender as ToolStripItem;
            ContextMenuStrip menuStrip = item.Owner as ContextMenuStrip;
            string caller = menuStrip.SourceControl.Text;

            string hrefStr = string.Empty;
            if (menuStrip.SourceControl is ListView)
            {
                if (listView.SelectedItems.Count != 0)
                {
                    hrefStr = listView.SelectedItems[0].SubItems[col].Text;
                }
            }
            else
            {
                if (treeView.SelectedNode.Nodes.Count == 0)
                {
                    hrefStr = TreeFullKey(treeView.SelectedNode);
                }
                else
                {
                    while (treeView.SelectedNode.Nodes.Count != 0)
                    {
                        treeView.SelectedNode = treeView.SelectedNode.Nodes[0];
                    }
                }
            }

            return hrefStr;
        }

        private void copyPathWebLinkMenu_Click(object sender, EventArgs e)
        {
            string hrefStr = GetPathForMenu(sender, WebColhref, this.webFileView, this.webTreeView);
            if (hrefStr.Length != 0)
            {
                Clipboard.SetData(DataFormats.Text, (Object)hrefStr);
                this.statusTx.Text = hrefStr;
            }
        }
    
        private void browseWebLinkMenu_Click(object sender, EventArgs e)
        {
            string hrefStr = GetPathForMenu(sender, WebColhref, this.webFileView, this.webTreeView);

            if (hrefStr.Length != 0)
            {
#if true
                Process process = new Process();
                process.StartInfo.FileName = GetDefaultBrowser();
                process.StartInfo.Arguments = hrefStr;
                process.Start();
#else
                System.Diagnostics.Process.Start(hrefStr);
#endif
            }
        }

        private void exportWebLinkMenu_Click(object sender, EventArgs e)
        {
            ListViewExt.ExportDialog(this.webFileView, "WEB Link List");
        }

        private void openAllNodesWebTreeMenu_Click(object sender, EventArgs e)
        {
            if (this.webTreeView.SelectedNode != null)
            {
                this.webTreeView.SelectedNode.ExpandAll();
            }
        }

        private void CollapseAll(TreeNode baseNode)
        {
            baseNode.Collapse();
            foreach (TreeNode node in baseNode.Nodes)
            {
                CollapseAll(node);
            }
        }

        private void closeAllNodesWebTreeMenu_Click(object sender, EventArgs e)
        {
            if (this.webTreeView.SelectedNode != null)
            {
                CollapseAll(this.webTreeView.SelectedNode);
            }
        }

        #endregion

        private Boolean WindowsInterop_SecurityAlertDialogWillBeShown(Boolean blnIsSSLDialog)
        {
            // Return true to ignore and not show the 
            // "Security Alert" dialog to the user
            return true;
        }

        private Boolean WindowsInterop_ConnectToDialogWillBeShown(ref String sUsername, ref String sPassword)
        {
            // (Fill in the blanks in order to be able 
            // to return the appropriate Username and Password)
            sUsername = "";
            sPassword = "";

            // Return true to auto populate credentials and not 
            // show the "Connect To ..." dialog to the user
            return true;
        }
        private void WebUpdateStatus()
        {
            if (this.webGoodCount == 0 && this.webFailCount == 0)
                this.webFileStatus.Text = string.Format("{0:#,##0}", webFileView.Items.Count);
            else
                this.webFileStatus.Text = string.Format("{0:#,##0} = Good[{1:#,##0}] + Fail[{2:#,##0}] + Ignore[{3:#,##0}]",
                    webFileView.Items.Count, this.webGoodCount, this.webFailCount, webFileView.Items.Count - this.webGoodCount - this.webFailCount);
        }
        #endregion

        #region ===== FTP 
        private void ftpCfgBtn_Click(object sender, EventArgs e)
        {
            if (ftpDlg.ShowDialog() == DialogResult.OK)
            {
                ftpCfg = ftpDlg.Cfg;
                ftpHistory.Items.Clear();
                foreach (FtpDlg.FtpCfg cfgItem in ftpDlg.ConfigurationList)
                {
                    ftpHistory.Items.Add(cfgItem.nameId);
                }
                ftpHistory.SelectedIndex = ftpHistory.FindString(ftpCfg.nameId);
            }
        }

        FtpUtil ftpUtil = null;
        private void ftpScanBtn_Click(object sender, EventArgs e)
        {
            if (this.ftpCfg == null)
                ftpCfgBtn_Click(sender, e);

            if (this.ftpCfg == null)
                return;

            this.ftpUtil = new FtpUtil();
            FtpUtil.FtpInfo ftpInfo = FtpUtil.GetFtpInfo(this.ftpCfg.nameId, this.ftpCfg.server, this.ftpCfg.user, this.ftpCfg.password);
            ftpThreadItem = ftpUtil.GetFileTreeByThread(ftpInfo, this.ftpCfg.directory);
            ftpListView.Items.Clear();
            ftpTreeView.Nodes.Clear();
            ftpTreeView.Nodes.Add(this.ftpCfg.nameId);

            this.abortScan =
            this.scanWebBtn.Enabled =
            this.scanFtpBtn.Enabled = false;
            this.abortToolBtn.Enabled = 
            this.abortFtpBtn.Enabled = true;
            this.statusProgBar.Visible = this.bubbleBox.Enabled = true;
            this.statusTx.Text = "FTP Scan Started";
            scanCmd = ScanCmd.eScanFTP;
            this.timer.Start();
        }

        private void ftpCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.ftpPath.Text = (string)ftpHistory.SelectedItem;
            this.ftpCfg = this.ftpDlg.CfgFor(this.ftpPath.Text);
        }

        #region ---- FTP Tree ToolBar
        private void ftpTreeOpenBtn_Click(object sender, EventArgs e)
        {
            TreeOpenDepth(this.ftpTreeView);
        }

        private void ftpTreeCloseBtn_ButtonClick(object sender, EventArgs e)
        {
            if (this.ftpTreeView.Nodes.Count != 0)
            {
                int openDepth = TreeOpenDepth(this.ftpTreeView.Nodes[0], 0);
                TreeCloseDepth(this.ftpTreeView.Nodes[0], 0, openDepth - 1);
                this.ftpTreeView.SelectedNode.EnsureVisible();
            }
        }

        private void ftpTreeCollapseSingleBtn_Click(object sender, EventArgs e)
        {
            if (this.ftpTreeView.Nodes.Count != 0)
                TreeCollapseSingle(this.ftpTreeView.Nodes[0]);
        }
        #endregion

        #endregion

        #region ==== Local Directory Routines
        private void localPath_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
                e.IsInputKey = true;
        }

        private void localPath_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LocalFiles(localPath.Text, false);

                bool found = false;
                foreach (string hist in localHistory.Items)
                {
                    found = (hist == localPath.Text);
                    if (found)
                        break;

                }

                if (!found)
                {
                    localHistory.Items.Add(localPath.Text);
                }
            }
        }

        private void LocalUpdateStatus()
        {
            this.localListStatus.Text = this.localListView.Items.Count.ToString("#,##0");
        }

        private void LocalFiles(string baseDir, bool recurse)
        {
            this.localPath.Text = baseDir;

            this.localListView.Items.Clear();
            this.localTreeView.Nodes.Clear();
            this.localTreeView.Nodes.Add("");
            LocalUpdateStatus();

            ScanDirectory(new DirectoryInfo(baseDir), recurse);
            LocalUpdateStatus();
        }

        private void LocalUpdateTree(string path)
        {
            string[] folders = path.Split(new char[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
            if (localTreeView.Nodes.Count == 0)
                localTreeView.Nodes.Add(string.Empty);
            TreeNode node = localTreeView.Nodes[0];
            foreach (string folder in folders)
            {
                if (folder.Length != 0)
                {
                    TreeNode[] nodes = node.Nodes.Find(folder, true);
                    if (nodes.Length == 0)
                        node = node.Nodes.Add(folder, folder);
                    else
                        node = nodes[0];
                    node.Expand();
                    node.EnsureVisible();
                }
            }
        }

        private void ScanDirectory(DirectoryInfo dirInfo, bool recurse)
        {
			try
			{
				foreach (FileInfo fileInfo in dirInfo.GetFiles())
				{
					/*
						0 = path
						1 = file
						2 = ext
						3 = size
						4 = date
						5 = type
						*/
					ListViewItem localItem = localListView.Items.Add(fileInfo.FullName);
					localItem.SubItems.Add(fileInfo.Name);
					localItem.SubItems.Add(fileInfo.Extension);
					localItem.SubItems.Add(fileInfo.Length.ToString());
					localItem.SubItems.Add(fileInfo.LastWriteTime.ToString("s"));
					LocalUpdateTree(fileInfo.FullName);
					// localItem.SubItems.Add("file");
				}
			} catch (Exception ignore)
			{

			}

            if (recurse)
            {
                foreach (DirectoryInfo subdir in dirInfo.GetDirectories())
                {
                    ScanDirectory(subdir, recurse);
                }
            }
        }

        private void localHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.localPath.Text = (string)localHistory.SelectedItem;
            LocalFiles(localPath.Text, false);
        }

        private void scanLocalBtn_Click(object sender, EventArgs e)
        {
            LocalFiles(localPath.Text, true);
        }

        private void abortLocalBtn_Click(object sender, EventArgs e)
        {
        }

        #region ----- Local Tree ToolBar
        private void localTreeCloseAllBtn_ButtonClick(object sender, EventArgs e)
        {
            TreeOpenDepth(this.localTreeView);
        }

        private void localTreeOpenAllBtn_Click(object sender, EventArgs e)
        {
            if (this.localTreeView.Nodes.Count != 0)
            {
                int openDepth = TreeOpenDepth(this.localTreeView.Nodes[0], 0);
                TreeOpenDepth(this.localTreeView.Nodes[0], 0, openDepth + 1);
            }
        }

        private void localTreeCollapseSingleBtn_Click(object sender, EventArgs e)
        {
            if (this.localTreeView.Nodes.Count != 0)
                TreeCollapseSingle(this.localTreeView.Nodes[0]);
        }
        #endregion
        #endregion

        private void ftpBrowseMenu_Click(object sender, EventArgs e)
        {
            string hrefStr = GetPathForMenu(sender, 1, this.ftpListView, this.ftpTreeView);
            if (hrefStr.Length != 0)
            {
#if true
                Process process = new Process();
                process.StartInfo.FileName = GetDefaultBrowser();
                process.StartInfo.Arguments = hrefStr;
                process.Start();
#else
                System.Diagnostics.Process.Start(hrefStr);
#endif
            }
        }

        private void ftpExportMenu_Click(object sender, EventArgs e)
        {
            ListViewExt.ExportDialog(this.ftpListView, "FTP File List");
        }

        private void ftpCopyMenu_Click(object sender, EventArgs e)
        {
            string hrefStr = GetPathForMenu(sender, 1, this.ftpListView, this.ftpTreeView);
            if (hrefStr.Length != 0)
            {
                Clipboard.SetData(DataFormats.Text, (Object)hrefStr);
                this.statusTx.Text = hrefStr;
            }
        }

        private void localExploreMenu_Click(object sender, EventArgs e)
        {
            string hrefStr = GetPathForMenu(sender, 0, this.localListView, this.localTreeView);
            if (hrefStr.Length != 0)
            {
#if true
                // string dir = Path.GetDirectoryName(hrefStr);
                System.Diagnostics.Process.Start("explorer.exe", "/select," + hrefStr);
#else
                Process process = new Process();
                process.StartInfo.FileName = "Explorer";
                process.StartInfo.Arguments = hrefStr;
                process.Start();
#endif
            }
        }

        private void localExportMenu_Click(object sender, EventArgs e)
        {
            ListViewExt.ExportDialog(this.localListView, "Local File List");
        }

        private void localCopyMenu_Click(object sender, EventArgs e)
        {
            string hrefStr = GetPathForMenu(sender, 1, this.localListView, this.localTreeView);
            if (hrefStr.Length != 0)
            {
                Clipboard.SetData(DataFormats.Text, (Object)hrefStr);
                this.statusTx.Text = hrefStr;
            }
        }

        CompareDlg compareDlg = null;
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            CompareDlg.CompareItem compareItem = 
                new CompareDlg.CompareItem() { webList = this.webFileView, ftpList = this.ftpListView, localList = this.localListView };
            compareDlg = new CompareDlg(compareItem);
            compareDlg.Show();
        }

        bool []splitClosed= new bool[] { false, false, false };

        private void webPanelBtn_Click(object sender, EventArgs e)
        {
            splitClosed[0] = !splitClosed[0];
            topVsplit.Panel1Collapsed = splitClosed[0];
            webPanelBtn.BackColor = splitClosed[0] ? Color.Gray : Color.Transparent;
        }

        private void ftpPanelBtn_Click(object sender, EventArgs e)
        {
            splitClosed[1] = !splitClosed[1];
            topVsplit.Panel2Collapsed = (splitClosed[1] && splitClosed[2]);
            this.ftpLocalSplitter.Panel1Collapsed = splitClosed[1];
            this.ftpLocalSplitter.Panel2Collapsed = splitClosed[2];
            ftpPanelBtn.BackColor = splitClosed[1] ? Color.Gray : Color.Transparent;
        }

        private void localPanelBtn_Click(object sender, EventArgs e)
        {
            splitClosed[2] = !splitClosed[2];
            topVsplit.Panel2Collapsed = (splitClosed[1] && splitClosed[2]);
            this.ftpLocalSplitter.Panel1Collapsed = splitClosed[1];
            this.ftpLocalSplitter.Panel2Collapsed = splitClosed[2];
            localPanelBtn.BackColor = splitClosed[2] ? Color.Gray : Color.Transparent;
        }

  
    }
}
