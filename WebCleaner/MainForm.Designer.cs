namespace WebCleanerNS
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.statusTx = new System.Windows.Forms.TextBox();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.statusProgBar = new System.Windows.Forms.ProgressBar();
            this.webMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.browseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.browseWebMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.exportWebMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.copyPathWebMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.ftpMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ftpBrowseMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.ftpExportMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.ftpCopyMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.localMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.localExploreMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.localExportMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.localCopyMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.sortImages = new System.Windows.Forms.ImageList(this.components);
            this.closeBtn = new System.Windows.Forms.Button();
            this.mainToolStrip = new System.Windows.Forms.ToolStrip();
            this.fileToolBtn = new System.Windows.Forms.ToolStripDropDownButton();
            this.optionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeToolBtn = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.abortToolBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator21 = new System.Windows.Forms.ToolStripSeparator();
            this.filler1 = new System.Windows.Forms.ToolStripLabel();
            this.webPanelBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator19 = new System.Windows.Forms.ToolStripSeparator();
            this.ftpPanelBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.localPanelBtn = new System.Windows.Forms.ToolStripButton();
            this.filler2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.topVsplit = new System.Windows.Forms.SplitContainer();
            this.webBg = new System.Windows.Forms.Panel();
            this.browserHistory = new System.Windows.Forms.ComboBox();
            this.webPath = new System.Windows.Forms.TextBox();
            this.webToolStrip = new System.Windows.Forms.ToolStrip();
            this.scanWebBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.abortWebBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.webViewers = new System.Windows.Forms.TabControl();
            this.tabWebBrowser = new System.Windows.Forms.TabPage();
            this.browserStatus = new System.Windows.Forms.TextBox();
            this.webBrowser = new System.Windows.Forms.WebBrowser();
            this.tabWebList = new System.Windows.Forms.TabPage();
            this.webFileStatus = new System.Windows.Forms.TextBox();
            this.webFileView = new System.Windows.Forms.ListView();
            this.colbh_page = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colbh_link = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colbh_path = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colbh_extn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colbh_zone = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colbh_local = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colbh_extra = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colbh_imgAlt = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colbh_imgWidth = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colbh_imgHeight = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colbh_status = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colbh_imgSize = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colbh_imgDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabWebTree = new System.Windows.Forms.TabPage();
            this.webTreeToolBar = new System.Windows.Forms.ToolStrip();
            this.webTreeOpenBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.webTreeCloseBtn = new System.Windows.Forms.ToolStripSplitButton();
            this.toolStripSeparator9 = new System.Windows.Forms.ToolStripSeparator();
            this.webTreeCollapseSingleBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator10 = new System.Windows.Forms.ToolStripSeparator();
            this.webTreeStatus = new System.Windows.Forms.TextBox();
            this.webTreeView = new System.Windows.Forms.TreeView();
            this.webTreeMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.openAllNodesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeAllNodesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabWebReport = new System.Windows.Forms.TabPage();
            this.webReport = new System.Windows.Forms.WebBrowser();
            this.ftpLocalSplitter = new System.Windows.Forms.SplitContainer();
            this.ftpBg = new System.Windows.Forms.Panel();
            this.ftpPath = new System.Windows.Forms.TextBox();
            this.ftpHistory = new System.Windows.Forms.ComboBox();
            this.ftpToolStrip = new System.Windows.Forms.ToolStrip();
            this.cfgFtpBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.scanFtpBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.abortFtpBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.ftpViewers = new System.Windows.Forms.TabControl();
            this.tabFtpList = new System.Windows.Forms.TabPage();
            this.ftpListStatus = new System.Windows.Forms.TextBox();
            this.ftpListView = new System.Windows.Forms.ListView();
            this.colf_path = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colf_file = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colf_ext = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colf_size = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colf_date = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabFtpTree = new System.Windows.Forms.TabPage();
            this.ftpTreeToolBar = new System.Windows.Forms.ToolStrip();
            this.ftpTreeOpenBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator11 = new System.Windows.Forms.ToolStripSeparator();
            this.ftpTreeCloseBtn = new System.Windows.Forms.ToolStripSplitButton();
            this.toolStripSeparator12 = new System.Windows.Forms.ToolStripSeparator();
            this.ftpTreeCollapseSingleBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator13 = new System.Windows.Forms.ToolStripSeparator();
            this.ftpTreeStatus = new System.Windows.Forms.TextBox();
            this.ftpTreeView = new System.Windows.Forms.TreeView();
            this.localBg = new System.Windows.Forms.Panel();
            this.localViewers = new System.Windows.Forms.TabControl();
            this.tabLocalList = new System.Windows.Forms.TabPage();
            this.localListStatus = new System.Windows.Forms.TextBox();
            this.localListView = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabLocalTree = new System.Windows.Forms.TabPage();
            this.localTreeStatus = new System.Windows.Forms.TextBox();
            this.localTreeView = new System.Windows.Forms.TreeView();
            this.localTreeToolBar = new System.Windows.Forms.ToolStrip();
            this.localTreeOpenBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator16 = new System.Windows.Forms.ToolStripSeparator();
            this.localTreeCloseBtn = new System.Windows.Forms.ToolStripSplitButton();
            this.toolStripSeparator17 = new System.Windows.Forms.ToolStripSeparator();
            this.localTreeCollapseSingleBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator18 = new System.Windows.Forms.ToolStripSeparator();
            this.localPath = new System.Windows.Forms.TextBox();
            this.localHistory = new System.Windows.Forms.ComboBox();
            this.localToolStrip = new System.Windows.Forms.ToolStrip();
            this.scanLocalBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator14 = new System.Windows.Forms.ToolStripSeparator();
            this.abortLocalBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator15 = new System.Windows.Forms.ToolStripSeparator();
            this.titleBg = new System.Windows.Forms.Panel();
            this.bubbleBox = new System.Windows.Forms.PictureBox();
            this.logo = new System.Windows.Forms.Panel();
            this.title = new System.Windows.Forms.Label();
            this.webMenu.SuspendLayout();
            this.ftpMenu.SuspendLayout();
            this.localMenu.SuspendLayout();
            this.mainToolStrip.SuspendLayout();
            this.topVsplit.Panel1.SuspendLayout();
            this.topVsplit.Panel2.SuspendLayout();
            this.topVsplit.SuspendLayout();
            this.webBg.SuspendLayout();
            this.webToolStrip.SuspendLayout();
            this.webViewers.SuspendLayout();
            this.tabWebBrowser.SuspendLayout();
            this.tabWebList.SuspendLayout();
            this.tabWebTree.SuspendLayout();
            this.webTreeToolBar.SuspendLayout();
            this.webTreeMenu.SuspendLayout();
            this.tabWebReport.SuspendLayout();
            this.ftpLocalSplitter.Panel1.SuspendLayout();
            this.ftpLocalSplitter.Panel2.SuspendLayout();
            this.ftpLocalSplitter.SuspendLayout();
            this.ftpBg.SuspendLayout();
            this.ftpToolStrip.SuspendLayout();
            this.ftpViewers.SuspendLayout();
            this.tabFtpList.SuspendLayout();
            this.tabFtpTree.SuspendLayout();
            this.ftpTreeToolBar.SuspendLayout();
            this.localBg.SuspendLayout();
            this.localViewers.SuspendLayout();
            this.tabLocalList.SuspendLayout();
            this.tabLocalTree.SuspendLayout();
            this.localTreeToolBar.SuspendLayout();
            this.localToolStrip.SuspendLayout();
            this.titleBg.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bubbleBox)).BeginInit();
            this.SuspendLayout();
            // 
            // statusTx
            // 
            this.statusTx.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.statusTx.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.statusTx.Location = new System.Drawing.Point(9, 486);
            this.statusTx.Name = "statusTx";
            this.statusTx.ReadOnly = true;
            this.statusTx.Size = new System.Drawing.Size(962, 20);
            this.statusTx.TabIndex = 2;
            // 
            // timer
            // 
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // statusProgBar
            // 
            this.statusProgBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.statusProgBar.Location = new System.Drawing.Point(10, 95);
            this.statusProgBar.Name = "statusProgBar";
            this.statusProgBar.Size = new System.Drawing.Size(940, 16);
            this.statusProgBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.statusProgBar.TabIndex = 5;
            this.statusProgBar.Visible = false;
            // 
            // webMenu
            // 
            this.webMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.browseToolStripMenuItem,
            this.copyToolStripMenuItem,
            this.exportToolStripMenuItem});
            this.webMenu.Name = "webLinkMenu";
            this.webMenu.Size = new System.Drawing.Size(130, 70);
            // 
            // browseToolStripMenuItem
            // 
            this.browseToolStripMenuItem.Name = "browseToolStripMenuItem";
            this.browseToolStripMenuItem.Size = new System.Drawing.Size(129, 22);
            this.browseToolStripMenuItem.Text = "Browse";
            this.browseToolStripMenuItem.Click += new System.EventHandler(this.browseWebLinkMenu_Click);
            // 
            // copyToolStripMenuItem
            // 
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(129, 22);
            this.copyToolStripMenuItem.Text = "Export List";
            this.copyToolStripMenuItem.Click += new System.EventHandler(this.exportWebLinkMenu_Click);
            // 
            // exportToolStripMenuItem
            // 
            this.exportToolStripMenuItem.Name = "exportToolStripMenuItem";
            this.exportToolStripMenuItem.Size = new System.Drawing.Size(129, 22);
            this.exportToolStripMenuItem.Text = "Copy Path";
            this.exportToolStripMenuItem.Click += new System.EventHandler(this.copyPathWebLinkMenu_Click);
            // 
            // browseWebMenu
            // 
            this.browseWebMenu.Name = "browseWebMenu";
            this.browseWebMenu.Size = new System.Drawing.Size(155, 22);
            this.browseWebMenu.Text = "Browse";
            this.browseWebMenu.Click += new System.EventHandler(this.browseWebLinkMenu_Click);
            // 
            // exportWebMenu
            // 
            this.exportWebMenu.Name = "exportWebMenu";
            this.exportWebMenu.Size = new System.Drawing.Size(155, 22);
            this.exportWebMenu.Text = "Export List";
            this.exportWebMenu.Click += new System.EventHandler(this.exportWebLinkMenu_Click);
            // 
            // copyPathWebMenu
            // 
            this.copyPathWebMenu.Name = "copyPathWebMenu";
            this.copyPathWebMenu.Size = new System.Drawing.Size(155, 22);
            this.copyPathWebMenu.Text = "Copy Path";
            this.copyPathWebMenu.Click += new System.EventHandler(this.copyPathWebLinkMenu_Click);
            // 
            // ftpMenu
            // 
            this.ftpMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ftpBrowseMenu,
            this.ftpExportMenu,
            this.ftpCopyMenu});
            this.ftpMenu.Name = "ftpMenu";
            this.ftpMenu.Size = new System.Drawing.Size(130, 70);
            // 
            // ftpBrowseMenu
            // 
            this.ftpBrowseMenu.Name = "ftpBrowseMenu";
            this.ftpBrowseMenu.Size = new System.Drawing.Size(129, 22);
            this.ftpBrowseMenu.Text = "Browse";
            this.ftpBrowseMenu.Click += new System.EventHandler(this.ftpBrowseMenu_Click);
            // 
            // ftpExportMenu
            // 
            this.ftpExportMenu.Name = "ftpExportMenu";
            this.ftpExportMenu.Size = new System.Drawing.Size(129, 22);
            this.ftpExportMenu.Text = "Export List";
            this.ftpExportMenu.Click += new System.EventHandler(this.ftpExportMenu_Click);
            // 
            // ftpCopyMenu
            // 
            this.ftpCopyMenu.Name = "ftpCopyMenu";
            this.ftpCopyMenu.Size = new System.Drawing.Size(129, 22);
            this.ftpCopyMenu.Text = "Copy Path";
            this.ftpCopyMenu.Click += new System.EventHandler(this.ftpCopyMenu_Click);
            // 
            // localMenu
            // 
            this.localMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.localExploreMenu,
            this.localExportMenu,
            this.localCopyMenu});
            this.localMenu.Name = "localMenu";
            this.localMenu.Size = new System.Drawing.Size(130, 70);
            // 
            // localExploreMenu
            // 
            this.localExploreMenu.Name = "localExploreMenu";
            this.localExploreMenu.Size = new System.Drawing.Size(129, 22);
            this.localExploreMenu.Text = "Explore";
            this.localExploreMenu.Click += new System.EventHandler(this.localExploreMenu_Click);
            // 
            // localExportMenu
            // 
            this.localExportMenu.Name = "localExportMenu";
            this.localExportMenu.Size = new System.Drawing.Size(129, 22);
            this.localExportMenu.Text = "Export List";
            this.localExportMenu.Click += new System.EventHandler(this.localExportMenu_Click);
            // 
            // localCopyMenu
            // 
            this.localCopyMenu.Name = "localCopyMenu";
            this.localCopyMenu.Size = new System.Drawing.Size(129, 22);
            this.localCopyMenu.Text = "Copy Path";
            this.localCopyMenu.Click += new System.EventHandler(this.localCopyMenu_Click);
            // 
            // sortImages
            // 
            this.sortImages.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("sortImages.ImageStream")));
            this.sortImages.TransparentColor = System.Drawing.Color.Transparent;
            this.sortImages.Images.SetKeyName(0, "upBW.png");
            this.sortImages.Images.SetKeyName(1, "downBW.png");
            this.sortImages.Images.SetKeyName(2, "up2BW.png");
            this.sortImages.Images.SetKeyName(3, "down2BW.png");
            this.sortImages.Images.SetKeyName(4, "none.png");
            // 
            // closeBtn
            // 
            this.closeBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.closeBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.closeBtn.BackgroundImage = global::WebCleanerNS.Properties.Resources.hbar;
            this.closeBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.closeBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.closeBtn.Location = new System.Drawing.Point(977, 484);
            this.closeBtn.Margin = new System.Windows.Forms.Padding(0);
            this.closeBtn.Name = "closeBtn";
            this.closeBtn.Size = new System.Drawing.Size(75, 26);
            this.closeBtn.TabIndex = 3;
            this.closeBtn.Text = "Close";
            this.closeBtn.UseVisualStyleBackColor = false;
            this.closeBtn.Click += new System.EventHandler(this.closeBtn_Click);
            // 
            // mainToolStrip
            // 
            this.mainToolStrip.BackColor = System.Drawing.Color.Transparent;
            this.mainToolStrip.BackgroundImage = global::WebCleanerNS.Properties.Resources.hbarDBlue;
            this.mainToolStrip.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.mainToolStrip.GripMargin = new System.Windows.Forms.Padding(0);
            this.mainToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolBtn,
            this.toolStripSeparator1,
            this.abortToolBtn,
            this.toolStripSeparator21,
            this.filler1,
            this.webPanelBtn,
            this.toolStripSeparator19,
            this.ftpPanelBtn,
            this.toolStripSeparator3,
            this.localPanelBtn,
            this.filler2,
            this.toolStripButton1});
            this.mainToolStrip.Location = new System.Drawing.Point(0, 0);
            this.mainToolStrip.Name = "mainToolStrip";
            this.mainToolStrip.Size = new System.Drawing.Size(1064, 28);
            this.mainToolStrip.TabIndex = 1;
            this.mainToolStrip.Text = " ";
            // 
            // fileToolBtn
            // 
            this.fileToolBtn.BackColor = System.Drawing.Color.Transparent;
            this.fileToolBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.fileToolBtn.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.optionsToolStripMenuItem,
            this.closeToolBtn});
            this.fileToolBtn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fileToolBtn.ForeColor = System.Drawing.Color.White;
            this.fileToolBtn.Image = ((System.Drawing.Image)(resources.GetObject("fileToolBtn.Image")));
            this.fileToolBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.fileToolBtn.Name = "fileToolBtn";
            this.fileToolBtn.Size = new System.Drawing.Size(47, 25);
            this.fileToolBtn.Text = "File";
            // 
            // optionsToolStripMenuItem
            // 
            this.optionsToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(92)))), ((int)(((byte)(143)))));
            this.optionsToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            this.optionsToolStripMenuItem.Size = new System.Drawing.Size(135, 26);
            this.optionsToolStripMenuItem.Text = "Options";
            // 
            // closeToolBtn
            // 
            this.closeToolBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(92)))), ((int)(((byte)(143)))));
            this.closeToolBtn.ForeColor = System.Drawing.Color.White;
            this.closeToolBtn.Name = "closeToolBtn";
            this.closeToolBtn.Size = new System.Drawing.Size(135, 26);
            this.closeToolBtn.Text = "Close";
            this.closeToolBtn.Click += new System.EventHandler(this.closeBtn_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 28);
            // 
            // abortToolBtn
            // 
            this.abortToolBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.abortToolBtn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.abortToolBtn.ForeColor = System.Drawing.Color.White;
            this.abortToolBtn.Image = ((System.Drawing.Image)(resources.GetObject("abortToolBtn.Image")));
            this.abortToolBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.abortToolBtn.Name = "abortToolBtn";
            this.abortToolBtn.Size = new System.Drawing.Size(90, 25);
            this.abortToolBtn.Text = "Abort Scan";
            this.abortToolBtn.Click += new System.EventHandler(this.abortScanBtn_Click);
            // 
            // toolStripSeparator21
            // 
            this.toolStripSeparator21.Name = "toolStripSeparator21";
            this.toolStripSeparator21.Size = new System.Drawing.Size(6, 28);
            // 
            // filler1
            // 
            this.filler1.AutoSize = false;
            this.filler1.Name = "filler1";
            this.filler1.Size = new System.Drawing.Size(50, 25);
            // 
            // webPanelBtn
            // 
            this.webPanelBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.webPanelBtn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.webPanelBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.webPanelBtn.Image = ((System.Drawing.Image)(resources.GetObject("webPanelBtn.Image")));
            this.webPanelBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.webPanelBtn.Name = "webPanelBtn";
            this.webPanelBtn.Size = new System.Drawing.Size(37, 25);
            this.webPanelBtn.Text = "WEB";
            this.webPanelBtn.Click += new System.EventHandler(this.webPanelBtn_Click);
            // 
            // toolStripSeparator19
            // 
            this.toolStripSeparator19.Name = "toolStripSeparator19";
            this.toolStripSeparator19.Size = new System.Drawing.Size(6, 28);
            // 
            // ftpPanelBtn
            // 
            this.ftpPanelBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.ftpPanelBtn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ftpPanelBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ftpPanelBtn.Image = ((System.Drawing.Image)(resources.GetObject("ftpPanelBtn.Image")));
            this.ftpPanelBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ftpPanelBtn.Name = "ftpPanelBtn";
            this.ftpPanelBtn.Size = new System.Drawing.Size(31, 25);
            this.ftpPanelBtn.Text = "FTP";
            this.ftpPanelBtn.Click += new System.EventHandler(this.ftpPanelBtn_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 28);
            // 
            // localPanelBtn
            // 
            this.localPanelBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.localPanelBtn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.localPanelBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.localPanelBtn.Image = ((System.Drawing.Image)(resources.GetObject("localPanelBtn.Image")));
            this.localPanelBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.localPanelBtn.Name = "localPanelBtn";
            this.localPanelBtn.Size = new System.Drawing.Size(39, 25);
            this.localPanelBtn.Text = "Local";
            this.localPanelBtn.Click += new System.EventHandler(this.localPanelBtn_Click);
            // 
            // filler2
            // 
            this.filler2.AutoSize = false;
            this.filler2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.filler2.Image = ((System.Drawing.Image)(resources.GetObject("filler2.Image")));
            this.filler2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.filler2.Name = "filler2";
            this.filler2.Size = new System.Drawing.Size(50, 25);
            this.filler2.Text = " ";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripButton1.ForeColor = System.Drawing.Color.White;
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(78, 25);
            this.toolStripButton1.Text = "Compare";
            this.toolStripButton1.ToolTipText = "compareBtn";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // topVsplit
            // 
            this.topVsplit.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.topVsplit.BackColor = System.Drawing.Color.DimGray;
            this.topVsplit.BackgroundImage = global::WebCleanerNS.Properties.Resources.vbar;
            this.topVsplit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.topVsplit.Location = new System.Drawing.Point(9, 112);
            this.topVsplit.Name = "topVsplit";
            // 
            // topVsplit.Panel1
            // 
            this.topVsplit.Panel1.Controls.Add(this.webBg);
            this.topVsplit.Panel1MinSize = 0;
            // 
            // topVsplit.Panel2
            // 
            this.topVsplit.Panel2.Controls.Add(this.ftpLocalSplitter);
            this.topVsplit.Panel2MinSize = 0;
            this.topVsplit.Size = new System.Drawing.Size(1043, 368);
            this.topVsplit.SplitterDistance = 418;
            this.topVsplit.SplitterWidth = 6;
            this.topVsplit.TabIndex = 0;
            // 
            // webBg
            // 
            this.webBg.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.webBg.BackgroundImage = global::WebCleanerNS.Properties.Resources.tabBg;
            this.webBg.Controls.Add(this.browserHistory);
            this.webBg.Controls.Add(this.webPath);
            this.webBg.Controls.Add(this.webToolStrip);
            this.webBg.Controls.Add(this.webViewers);
            this.webBg.Location = new System.Drawing.Point(0, 0);
            this.webBg.Name = "webBg";
            this.webBg.Size = new System.Drawing.Size(414, 364);
            this.webBg.TabIndex = 6;
            // 
            // browserHistory
            // 
            this.browserHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.browserHistory.DropDownWidth = 400;
            this.browserHistory.FormattingEnabled = true;
            this.browserHistory.Location = new System.Drawing.Point(0, 25);
            this.browserHistory.Margin = new System.Windows.Forms.Padding(0);
            this.browserHistory.Name = "browserHistory";
            this.browserHistory.Size = new System.Drawing.Size(21, 21);
            this.browserHistory.TabIndex = 8;
            this.browserHistory.SelectedIndexChanged += new System.EventHandler(this.browserHistory_SelectedIndexChanged);
            // 
            // webPath
            // 
            this.webPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.webPath.BackColor = System.Drawing.Color.Silver;
            this.webPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.webPath.ForeColor = System.Drawing.Color.Black;
            this.webPath.Location = new System.Drawing.Point(22, 24);
            this.webPath.Margin = new System.Windows.Forms.Padding(1);
            this.webPath.Name = "webPath";
            this.webPath.Size = new System.Drawing.Size(391, 22);
            this.webPath.TabIndex = 7;
            this.webPath.KeyUp += new System.Windows.Forms.KeyEventHandler(this.browserURL_KeyUp);
            // 
            // webToolStrip
            // 
            this.webToolStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.webToolStrip.BackgroundImage = global::WebCleanerNS.Properties.Resources.hbar;
            this.webToolStrip.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.webToolStrip.GripMargin = new System.Windows.Forms.Padding(0);
            this.webToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.scanWebBtn,
            this.toolStripSeparator5,
            this.abortWebBtn,
            this.toolStripSeparator2});
            this.webToolStrip.Location = new System.Drawing.Point(0, 0);
            this.webToolStrip.Name = "webToolStrip";
            this.webToolStrip.Size = new System.Drawing.Size(414, 25);
            this.webToolStrip.Stretch = true;
            this.webToolStrip.TabIndex = 6;
            // 
            // scanWebBtn
            // 
            this.scanWebBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.scanWebBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.scanWebBtn.Image = ((System.Drawing.Image)(resources.GetObject("scanWebBtn.Image")));
            this.scanWebBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.scanWebBtn.Name = "scanWebBtn";
            this.scanWebBtn.Size = new System.Drawing.Size(63, 22);
            this.scanWebBtn.Text = "Web Scan";
            this.scanWebBtn.ToolTipText = "Verify all links in WEB List are reachable.";
            this.scanWebBtn.Click += new System.EventHandler(this.webScanBtn_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 25);
            // 
            // abortWebBtn
            // 
            this.abortWebBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.abortWebBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.abortWebBtn.Enabled = false;
            this.abortWebBtn.Image = ((System.Drawing.Image)(resources.GetObject("abortWebBtn.Image")));
            this.abortWebBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.abortWebBtn.Name = "abortWebBtn";
            this.abortWebBtn.Size = new System.Drawing.Size(69, 22);
            this.abortWebBtn.Text = "Abort Scan";
            this.abortWebBtn.Click += new System.EventHandler(this.abortScanBtn_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // webViewers
            // 
            this.webViewers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.webViewers.Controls.Add(this.tabWebBrowser);
            this.webViewers.Controls.Add(this.tabWebList);
            this.webViewers.Controls.Add(this.tabWebTree);
            this.webViewers.Controls.Add(this.tabWebReport);
            this.webViewers.Location = new System.Drawing.Point(0, 49);
            this.webViewers.Name = "webViewers";
            this.webViewers.SelectedIndex = 0;
            this.webViewers.Size = new System.Drawing.Size(415, 315);
            this.webViewers.TabIndex = 5;
            // 
            // tabWebBrowser
            // 
            this.tabWebBrowser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tabWebBrowser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabWebBrowser.Controls.Add(this.browserStatus);
            this.tabWebBrowser.Controls.Add(this.webBrowser);
            this.tabWebBrowser.Location = new System.Drawing.Point(4, 22);
            this.tabWebBrowser.Name = "tabWebBrowser";
            this.tabWebBrowser.Padding = new System.Windows.Forms.Padding(3);
            this.tabWebBrowser.Size = new System.Drawing.Size(407, 289);
            this.tabWebBrowser.TabIndex = 0;
            this.tabWebBrowser.Text = "Browser";
            // 
            // browserStatus
            // 
            this.browserStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.browserStatus.BackColor = System.Drawing.Color.Silver;
            this.browserStatus.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.browserStatus.Location = new System.Drawing.Point(3, 267);
            this.browserStatus.Margin = new System.Windows.Forms.Padding(1);
            this.browserStatus.Name = "browserStatus";
            this.browserStatus.ReadOnly = true;
            this.browserStatus.Size = new System.Drawing.Size(398, 20);
            this.browserStatus.TabIndex = 3;
            // 
            // webBrowser
            // 
            this.webBrowser.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.webBrowser.Location = new System.Drawing.Point(3, 4);
            this.webBrowser.Margin = new System.Windows.Forms.Padding(1);
            this.webBrowser.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowser.Name = "webBrowser";
            this.webBrowser.Size = new System.Drawing.Size(398, 261);
            this.webBrowser.TabIndex = 4;
            // 
            // tabWebList
            // 
            this.tabWebList.Controls.Add(this.webFileStatus);
            this.tabWebList.Controls.Add(this.webFileView);
            this.tabWebList.Location = new System.Drawing.Point(4, 22);
            this.tabWebList.Name = "tabWebList";
            this.tabWebList.Size = new System.Drawing.Size(407, 289);
            this.tabWebList.TabIndex = 3;
            this.tabWebList.Text = "List";
            this.tabWebList.UseVisualStyleBackColor = true;
            // 
            // webFileStatus
            // 
            this.webFileStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.webFileStatus.BackColor = System.Drawing.Color.Silver;
            this.webFileStatus.Location = new System.Drawing.Point(0, 265);
            this.webFileStatus.Margin = new System.Windows.Forms.Padding(0);
            this.webFileStatus.Name = "webFileStatus";
            this.webFileStatus.ReadOnly = true;
            this.webFileStatus.Size = new System.Drawing.Size(407, 20);
            this.webFileStatus.TabIndex = 4;
            // 
            // webFileView
            // 
            this.webFileView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.webFileView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colbh_page,
            this.colbh_link,
            this.colbh_path,
            this.colbh_extn,
            this.colbh_zone,
            this.colbh_local,
            this.colbh_extra,
            this.colbh_imgAlt,
            this.colbh_imgWidth,
            this.colbh_imgHeight,
            this.colbh_status,
            this.colbh_imgSize,
            this.colbh_imgDate});
            this.webFileView.ContextMenuStrip = this.webMenu;
            this.webFileView.FullRowSelect = true;
            this.webFileView.GridLines = true;
            this.webFileView.Location = new System.Drawing.Point(2, 0);
            this.webFileView.Margin = new System.Windows.Forms.Padding(0);
            this.webFileView.Name = "webFileView";
            this.webFileView.Size = new System.Drawing.Size(405, 262);
            this.webFileView.SmallImageList = this.sortImages;
            this.webFileView.TabIndex = 3;
            this.webFileView.UseCompatibleStateImageBehavior = false;
            this.webFileView.View = System.Windows.Forms.View.Details;
            this.webFileView.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ColumnSort_Click);
            this.webFileView.DoubleClick += new System.EventHandler(this.webView_DoubleClick);
            this.webFileView.KeyUp += new System.Windows.Forms.KeyEventHandler(this.webView_KeyUp);
            // 
            // colbh_page
            // 
            this.colbh_page.Text = "Page";
            // 
            // colbh_link
            // 
            this.colbh_link.Text = "Link";
            // 
            // colbh_path
            // 
            this.colbh_path.Text = "Path";
            // 
            // colbh_extn
            // 
            this.colbh_extn.Text = "Ext";
            this.colbh_extn.Width = 30;
            // 
            // colbh_zone
            // 
            this.colbh_zone.Text = "Zone";
            this.colbh_zone.Width = 40;
            // 
            // colbh_local
            // 
            this.colbh_local.Text = "Loc";
            this.colbh_local.Width = 30;
            // 
            // colbh_extra
            // 
            this.colbh_extra.Text = "Extra";
            this.colbh_extra.Width = 40;
            // 
            // colbh_imgAlt
            // 
            this.colbh_imgAlt.Text = "ImgAlt";
            this.colbh_imgAlt.Width = 50;
            // 
            // colbh_imgWidth
            // 
            this.colbh_imgWidth.Text = "Width";
            this.colbh_imgWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colbh_imgWidth.Width = 50;
            // 
            // colbh_imgHeight
            // 
            this.colbh_imgHeight.Text = "Height";
            this.colbh_imgHeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colbh_imgHeight.Width = 50;
            // 
            // colbh_status
            // 
            this.colbh_status.Text = "Status";
            // 
            // colbh_imgSize
            // 
            this.colbh_imgSize.Text = "Size";
            this.colbh_imgSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // colbh_imgDate
            // 
            this.colbh_imgDate.Text = "Date";
            // 
            // tabWebTree
            // 
            this.tabWebTree.Controls.Add(this.webTreeToolBar);
            this.tabWebTree.Controls.Add(this.webTreeStatus);
            this.tabWebTree.Controls.Add(this.webTreeView);
            this.tabWebTree.Location = new System.Drawing.Point(4, 22);
            this.tabWebTree.Name = "tabWebTree";
            this.tabWebTree.Size = new System.Drawing.Size(407, 289);
            this.tabWebTree.TabIndex = 4;
            this.tabWebTree.Text = "Tree";
            this.tabWebTree.UseVisualStyleBackColor = true;
            // 
            // webTreeToolBar
            // 
            this.webTreeToolBar.BackgroundImage = global::WebCleanerNS.Properties.Resources.hbarBW;
            this.webTreeToolBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.webTreeToolBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.webTreeOpenBtn,
            this.toolStripSeparator8,
            this.webTreeCloseBtn,
            this.toolStripSeparator9,
            this.webTreeCollapseSingleBtn,
            this.toolStripSeparator10});
            this.webTreeToolBar.Location = new System.Drawing.Point(0, 0);
            this.webTreeToolBar.Name = "webTreeToolBar";
            this.webTreeToolBar.Size = new System.Drawing.Size(407, 25);
            this.webTreeToolBar.TabIndex = 8;
            this.webTreeToolBar.Text = "Open";
            // 
            // webTreeOpenBtn
            // 
            this.webTreeOpenBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.webTreeOpenBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.webTreeOpenBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.webTreeOpenBtn.Name = "webTreeOpenBtn";
            this.webTreeOpenBtn.Size = new System.Drawing.Size(40, 22);
            this.webTreeOpenBtn.Text = "Open";
            this.webTreeOpenBtn.Click += new System.EventHandler(this.webTreeOpenAllBtn_Click);
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(6, 25);
            // 
            // webTreeCloseBtn
            // 
            this.webTreeCloseBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.webTreeCloseBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.webTreeCloseBtn.Name = "webTreeCloseBtn";
            this.webTreeCloseBtn.Size = new System.Drawing.Size(52, 22);
            this.webTreeCloseBtn.Text = "Close";
            this.webTreeCloseBtn.ButtonClick += new System.EventHandler(this.webTreeCloseAllBtn_ButtonClick);
            // 
            // toolStripSeparator9
            // 
            this.toolStripSeparator9.Name = "toolStripSeparator9";
            this.toolStripSeparator9.Size = new System.Drawing.Size(6, 25);
            // 
            // webTreeCollapseSingleBtn
            // 
            this.webTreeCollapseSingleBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.webTreeCollapseSingleBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.webTreeCollapseSingleBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.webTreeCollapseSingleBtn.Name = "webTreeCollapseSingleBtn";
            this.webTreeCollapseSingleBtn.Size = new System.Drawing.Size(91, 22);
            this.webTreeCollapseSingleBtn.Text = "Collapse Single";
            this.webTreeCollapseSingleBtn.Click += new System.EventHandler(this.webTreeCollapseSingleBtn_Click);
            // 
            // toolStripSeparator10
            // 
            this.toolStripSeparator10.Name = "toolStripSeparator10";
            this.toolStripSeparator10.Size = new System.Drawing.Size(6, 25);
            // 
            // webTreeStatus
            // 
            this.webTreeStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.webTreeStatus.BackColor = System.Drawing.Color.Silver;
            this.webTreeStatus.Location = new System.Drawing.Point(2, 269);
            this.webTreeStatus.Margin = new System.Windows.Forms.Padding(0);
            this.webTreeStatus.Name = "webTreeStatus";
            this.webTreeStatus.ReadOnly = true;
            this.webTreeStatus.Size = new System.Drawing.Size(402, 20);
            this.webTreeStatus.TabIndex = 7;
            // 
            // webTreeView
            // 
            this.webTreeView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.webTreeView.ContextMenuStrip = this.webTreeMenu;
            this.webTreeView.Location = new System.Drawing.Point(3, 31);
            this.webTreeView.Name = "webTreeView";
            this.webTreeView.Size = new System.Drawing.Size(401, 235);
            this.webTreeView.TabIndex = 6;
            this.webTreeView.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.webTreeView_NodeMouseClick);
            // 
            // webTreeMenu
            // 
            this.webTreeMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.browseWebMenu,
            this.exportWebMenu,
            this.copyPathWebMenu,
            this.openAllNodesToolStripMenuItem,
            this.closeAllNodesToolStripMenuItem});
            this.webTreeMenu.Name = "webTreeMenu";
            this.webTreeMenu.Size = new System.Drawing.Size(156, 114);
            // 
            // openAllNodesToolStripMenuItem
            // 
            this.openAllNodesToolStripMenuItem.Name = "openAllNodesToolStripMenuItem";
            this.openAllNodesToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.openAllNodesToolStripMenuItem.Text = "Open All nodes";
            this.openAllNodesToolStripMenuItem.Click += new System.EventHandler(this.openAllNodesWebTreeMenu_Click);
            // 
            // closeAllNodesToolStripMenuItem
            // 
            this.closeAllNodesToolStripMenuItem.Name = "closeAllNodesToolStripMenuItem";
            this.closeAllNodesToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.closeAllNodesToolStripMenuItem.Text = "Close All nodes";
            this.closeAllNodesToolStripMenuItem.Click += new System.EventHandler(this.closeAllNodesWebTreeMenu_Click);
            // 
            // tabWebReport
            // 
            this.tabWebReport.Controls.Add(this.webReport);
            this.tabWebReport.Location = new System.Drawing.Point(4, 22);
            this.tabWebReport.Name = "tabWebReport";
            this.tabWebReport.Size = new System.Drawing.Size(407, 289);
            this.tabWebReport.TabIndex = 5;
            this.tabWebReport.Text = "Report";
            this.tabWebReport.UseVisualStyleBackColor = true;
            // 
            // webReport
            // 
            this.webReport.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.webReport.Location = new System.Drawing.Point(3, 3);
            this.webReport.MinimumSize = new System.Drawing.Size(20, 20);
            this.webReport.Name = "webReport";
            this.webReport.Size = new System.Drawing.Size(401, 287);
            this.webReport.TabIndex = 0;
            // 
            // ftpLocalSplitter
            // 
            this.ftpLocalSplitter.BackgroundImage = global::WebCleanerNS.Properties.Resources.vbar;
            this.ftpLocalSplitter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ftpLocalSplitter.Location = new System.Drawing.Point(0, 0);
            this.ftpLocalSplitter.Name = "ftpLocalSplitter";
            // 
            // ftpLocalSplitter.Panel1
            // 
            this.ftpLocalSplitter.Panel1.Controls.Add(this.ftpBg);
            this.ftpLocalSplitter.Panel1MinSize = 0;
            // 
            // ftpLocalSplitter.Panel2
            // 
            this.ftpLocalSplitter.Panel2.Controls.Add(this.localBg);
            this.ftpLocalSplitter.Panel2.Controls.Add(this.localToolStrip);
            this.ftpLocalSplitter.Panel2MinSize = 0;
            this.ftpLocalSplitter.Size = new System.Drawing.Size(615, 364);
            this.ftpLocalSplitter.SplitterDistance = 344;
            this.ftpLocalSplitter.SplitterWidth = 6;
            this.ftpLocalSplitter.TabIndex = 2;
            // 
            // ftpBg
            // 
            this.ftpBg.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ftpBg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(72)))), ((int)(((byte)(123)))));
            this.ftpBg.BackgroundImage = global::WebCleanerNS.Properties.Resources.pinkBg;
            this.ftpBg.Controls.Add(this.ftpPath);
            this.ftpBg.Controls.Add(this.ftpHistory);
            this.ftpBg.Controls.Add(this.ftpToolStrip);
            this.ftpBg.Controls.Add(this.ftpViewers);
            this.ftpBg.Location = new System.Drawing.Point(0, 0);
            this.ftpBg.Name = "ftpBg";
            this.ftpBg.Size = new System.Drawing.Size(344, 364);
            this.ftpBg.TabIndex = 1;
            // 
            // ftpPath
            // 
            this.ftpPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ftpPath.BackColor = System.Drawing.Color.Silver;
            this.ftpPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ftpPath.Location = new System.Drawing.Point(26, 24);
            this.ftpPath.Margin = new System.Windows.Forms.Padding(1);
            this.ftpPath.Name = "ftpPath";
            this.ftpPath.ReadOnly = true;
            this.ftpPath.Size = new System.Drawing.Size(317, 22);
            this.ftpPath.TabIndex = 3;
            // 
            // ftpHistory
            // 
            this.ftpHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ftpHistory.DropDownWidth = 400;
            this.ftpHistory.FormattingEnabled = true;
            this.ftpHistory.Location = new System.Drawing.Point(4, 25);
            this.ftpHistory.Margin = new System.Windows.Forms.Padding(0);
            this.ftpHistory.Name = "ftpHistory";
            this.ftpHistory.Size = new System.Drawing.Size(21, 21);
            this.ftpHistory.TabIndex = 4;
            this.ftpHistory.SelectedIndexChanged += new System.EventHandler(this.ftpCombo_SelectedIndexChanged);
            // 
            // ftpToolStrip
            // 
            this.ftpToolStrip.BackgroundImage = global::WebCleanerNS.Properties.Resources.hbarPink;
            this.ftpToolStrip.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ftpToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cfgFtpBtn,
            this.toolStripSeparator7,
            this.scanFtpBtn,
            this.toolStripSeparator4,
            this.abortFtpBtn,
            this.toolStripSeparator6});
            this.ftpToolStrip.Location = new System.Drawing.Point(0, 0);
            this.ftpToolStrip.Name = "ftpToolStrip";
            this.ftpToolStrip.Size = new System.Drawing.Size(344, 25);
            this.ftpToolStrip.TabIndex = 1;
            this.ftpToolStrip.Text = "toolStrip1";
            // 
            // cfgFtpBtn
            // 
            this.cfgFtpBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.cfgFtpBtn.Image = ((System.Drawing.Image)(resources.GetObject("cfgFtpBtn.Image")));
            this.cfgFtpBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cfgFtpBtn.Name = "cfgFtpBtn";
            this.cfgFtpBtn.Size = new System.Drawing.Size(47, 22);
            this.cfgFtpBtn.Text = "Config";
            this.cfgFtpBtn.Click += new System.EventHandler(this.ftpCfgBtn_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(6, 25);
            // 
            // scanFtpBtn
            // 
            this.scanFtpBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.scanFtpBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.scanFtpBtn.Image = ((System.Drawing.Image)(resources.GetObject("scanFtpBtn.Image")));
            this.scanFtpBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.scanFtpBtn.Name = "scanFtpBtn";
            this.scanFtpBtn.Size = new System.Drawing.Size(59, 22);
            this.scanFtpBtn.Text = "FTP Scan";
            this.scanFtpBtn.ToolTipText = "Load all files available at and below ftp location.";
            this.scanFtpBtn.Click += new System.EventHandler(this.ftpScanBtn_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 25);
            // 
            // abortFtpBtn
            // 
            this.abortFtpBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.abortFtpBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.abortFtpBtn.Enabled = false;
            this.abortFtpBtn.Image = ((System.Drawing.Image)(resources.GetObject("abortFtpBtn.Image")));
            this.abortFtpBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.abortFtpBtn.Name = "abortFtpBtn";
            this.abortFtpBtn.Size = new System.Drawing.Size(69, 22);
            this.abortFtpBtn.Text = "Abort Scan";
            this.abortFtpBtn.Click += new System.EventHandler(this.abortScanBtn_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(6, 25);
            // 
            // ftpViewers
            // 
            this.ftpViewers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ftpViewers.Controls.Add(this.tabFtpList);
            this.ftpViewers.Controls.Add(this.tabFtpTree);
            this.ftpViewers.Location = new System.Drawing.Point(0, 50);
            this.ftpViewers.Name = "ftpViewers";
            this.ftpViewers.SelectedIndex = 0;
            this.ftpViewers.Size = new System.Drawing.Size(341, 314);
            this.ftpViewers.TabIndex = 0;
            this.ftpViewers.DoubleClick += new System.EventHandler(this.webView_DoubleClick);
            this.ftpViewers.KeyUp += new System.Windows.Forms.KeyEventHandler(this.webView_KeyUp);
            // 
            // tabFtpList
            // 
            this.tabFtpList.BackColor = System.Drawing.Color.Transparent;
            this.tabFtpList.Controls.Add(this.ftpListStatus);
            this.tabFtpList.Controls.Add(this.ftpListView);
            this.tabFtpList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.tabFtpList.Location = new System.Drawing.Point(4, 22);
            this.tabFtpList.Name = "tabFtpList";
            this.tabFtpList.Size = new System.Drawing.Size(333, 288);
            this.tabFtpList.TabIndex = 2;
            this.tabFtpList.Text = "List";
            // 
            // ftpListStatus
            // 
            this.ftpListStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ftpListStatus.BackColor = System.Drawing.Color.Silver;
            this.ftpListStatus.Location = new System.Drawing.Point(3, 265);
            this.ftpListStatus.Name = "ftpListStatus";
            this.ftpListStatus.ReadOnly = true;
            this.ftpListStatus.Size = new System.Drawing.Size(327, 20);
            this.ftpListStatus.TabIndex = 1;
            // 
            // ftpListView
            // 
            this.ftpListView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ftpListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colf_path,
            this.colf_file,
            this.colf_ext,
            this.colf_size,
            this.colf_date,
            this.col_type});
            this.ftpListView.ContextMenuStrip = this.ftpMenu;
            this.ftpListView.FullRowSelect = true;
            this.ftpListView.GridLines = true;
            this.ftpListView.Location = new System.Drawing.Point(3, 4);
            this.ftpListView.Margin = new System.Windows.Forms.Padding(0);
            this.ftpListView.Name = "ftpListView";
            this.ftpListView.Size = new System.Drawing.Size(327, 263);
            this.ftpListView.SmallImageList = this.sortImages;
            this.ftpListView.TabIndex = 0;
            this.ftpListView.UseCompatibleStateImageBehavior = false;
            this.ftpListView.View = System.Windows.Forms.View.Details;
            this.ftpListView.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ColumnSort_Click);
            // 
            // colf_path
            // 
            this.colf_path.Text = "Path";
            // 
            // colf_file
            // 
            this.colf_file.Text = "File";
            // 
            // colf_ext
            // 
            this.colf_ext.Text = "Ext";
            // 
            // colf_size
            // 
            this.colf_size.Text = "Size";
            this.colf_size.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // colf_date
            // 
            this.colf_date.Text = "Date";
            // 
            // col_type
            // 
            this.col_type.Text = "Type";
            // 
            // tabFtpTree
            // 
            this.tabFtpTree.Controls.Add(this.ftpTreeToolBar);
            this.tabFtpTree.Controls.Add(this.ftpTreeStatus);
            this.tabFtpTree.Controls.Add(this.ftpTreeView);
            this.tabFtpTree.Location = new System.Drawing.Point(4, 22);
            this.tabFtpTree.Name = "tabFtpTree";
            this.tabFtpTree.Size = new System.Drawing.Size(333, 288);
            this.tabFtpTree.TabIndex = 3;
            this.tabFtpTree.Text = "Tree";
            this.tabFtpTree.UseVisualStyleBackColor = true;
            // 
            // ftpTreeToolBar
            // 
            this.ftpTreeToolBar.BackgroundImage = global::WebCleanerNS.Properties.Resources.hbarBW;
            this.ftpTreeToolBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ftpTreeToolBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ftpTreeOpenBtn,
            this.toolStripSeparator11,
            this.ftpTreeCloseBtn,
            this.toolStripSeparator12,
            this.ftpTreeCollapseSingleBtn,
            this.toolStripSeparator13});
            this.ftpTreeToolBar.Location = new System.Drawing.Point(0, 0);
            this.ftpTreeToolBar.Name = "ftpTreeToolBar";
            this.ftpTreeToolBar.Size = new System.Drawing.Size(333, 25);
            this.ftpTreeToolBar.TabIndex = 10;
            this.ftpTreeToolBar.Text = "Open";
            // 
            // ftpTreeOpenBtn
            // 
            this.ftpTreeOpenBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ftpTreeOpenBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.ftpTreeOpenBtn.ForeColor = System.Drawing.Color.Purple;
            this.ftpTreeOpenBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ftpTreeOpenBtn.Name = "ftpTreeOpenBtn";
            this.ftpTreeOpenBtn.Size = new System.Drawing.Size(40, 22);
            this.ftpTreeOpenBtn.Text = "Open";
            this.ftpTreeOpenBtn.Click += new System.EventHandler(this.ftpTreeOpenBtn_Click);
            // 
            // toolStripSeparator11
            // 
            this.toolStripSeparator11.Name = "toolStripSeparator11";
            this.toolStripSeparator11.Size = new System.Drawing.Size(6, 25);
            // 
            // ftpTreeCloseBtn
            // 
            this.ftpTreeCloseBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.ftpTreeCloseBtn.ForeColor = System.Drawing.Color.Purple;
            this.ftpTreeCloseBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ftpTreeCloseBtn.Name = "ftpTreeCloseBtn";
            this.ftpTreeCloseBtn.Size = new System.Drawing.Size(52, 22);
            this.ftpTreeCloseBtn.Text = "Close";
            this.ftpTreeCloseBtn.ButtonClick += new System.EventHandler(this.ftpTreeCloseBtn_ButtonClick);
            // 
            // toolStripSeparator12
            // 
            this.toolStripSeparator12.Name = "toolStripSeparator12";
            this.toolStripSeparator12.Size = new System.Drawing.Size(6, 25);
            // 
            // ftpTreeCollapseSingleBtn
            // 
            this.ftpTreeCollapseSingleBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ftpTreeCollapseSingleBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.ftpTreeCollapseSingleBtn.ForeColor = System.Drawing.Color.Purple;
            this.ftpTreeCollapseSingleBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ftpTreeCollapseSingleBtn.Name = "ftpTreeCollapseSingleBtn";
            this.ftpTreeCollapseSingleBtn.Size = new System.Drawing.Size(91, 22);
            this.ftpTreeCollapseSingleBtn.Text = "Collapse Single";
            this.ftpTreeCollapseSingleBtn.Click += new System.EventHandler(this.ftpTreeCollapseSingleBtn_Click);
            // 
            // toolStripSeparator13
            // 
            this.toolStripSeparator13.Name = "toolStripSeparator13";
            this.toolStripSeparator13.Size = new System.Drawing.Size(6, 25);
            // 
            // ftpTreeStatus
            // 
            this.ftpTreeStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ftpTreeStatus.BackColor = System.Drawing.Color.Silver;
            this.ftpTreeStatus.Location = new System.Drawing.Point(3, 268);
            this.ftpTreeStatus.Margin = new System.Windows.Forms.Padding(0);
            this.ftpTreeStatus.Name = "ftpTreeStatus";
            this.ftpTreeStatus.ReadOnly = true;
            this.ftpTreeStatus.Size = new System.Drawing.Size(330, 20);
            this.ftpTreeStatus.TabIndex = 6;
            // 
            // ftpTreeView
            // 
            this.ftpTreeView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ftpTreeView.ContextMenuStrip = this.ftpMenu;
            this.ftpTreeView.ForeColor = System.Drawing.Color.Purple;
            this.ftpTreeView.Location = new System.Drawing.Point(3, 30);
            this.ftpTreeView.Name = "ftpTreeView";
            this.ftpTreeView.Size = new System.Drawing.Size(327, 235);
            this.ftpTreeView.TabIndex = 5;
            this.ftpTreeView.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.webTreeView_NodeMouseClick);
            // 
            // localBg
            // 
            this.localBg.BackgroundImage = global::WebCleanerNS.Properties.Resources.greenBg;
            this.localBg.Controls.Add(this.localViewers);
            this.localBg.Controls.Add(this.localPath);
            this.localBg.Controls.Add(this.localHistory);
            this.localBg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.localBg.Location = new System.Drawing.Point(0, 25);
            this.localBg.Name = "localBg";
            this.localBg.Size = new System.Drawing.Size(265, 339);
            this.localBg.TabIndex = 8;
            // 
            // localViewers
            // 
            this.localViewers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.localViewers.Controls.Add(this.tabLocalList);
            this.localViewers.Controls.Add(this.tabLocalTree);
            this.localViewers.Location = new System.Drawing.Point(0, 28);
            this.localViewers.Name = "localViewers";
            this.localViewers.SelectedIndex = 0;
            this.localViewers.Size = new System.Drawing.Size(265, 311);
            this.localViewers.TabIndex = 7;
            // 
            // tabLocalList
            // 
            this.tabLocalList.Controls.Add(this.localListStatus);
            this.tabLocalList.Controls.Add(this.localListView);
            this.tabLocalList.Location = new System.Drawing.Point(4, 22);
            this.tabLocalList.Name = "tabLocalList";
            this.tabLocalList.Padding = new System.Windows.Forms.Padding(3);
            this.tabLocalList.Size = new System.Drawing.Size(257, 285);
            this.tabLocalList.TabIndex = 0;
            this.tabLocalList.Text = "List";
            this.tabLocalList.UseVisualStyleBackColor = true;
            // 
            // localListStatus
            // 
            this.localListStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.localListStatus.BackColor = System.Drawing.Color.Silver;
            this.localListStatus.Location = new System.Drawing.Point(3, 262);
            this.localListStatus.Name = "localListStatus";
            this.localListStatus.ReadOnly = true;
            this.localListStatus.Size = new System.Drawing.Size(254, 20);
            this.localListStatus.TabIndex = 2;
            // 
            // localListView
            // 
            this.localListView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.localListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6});
            this.localListView.ContextMenuStrip = this.localMenu;
            this.localListView.FullRowSelect = true;
            this.localListView.GridLines = true;
            this.localListView.Location = new System.Drawing.Point(3, 3);
            this.localListView.Margin = new System.Windows.Forms.Padding(0);
            this.localListView.Name = "localListView";
            this.localListView.Size = new System.Drawing.Size(258, 257);
            this.localListView.SmallImageList = this.sortImages;
            this.localListView.TabIndex = 1;
            this.localListView.UseCompatibleStateImageBehavior = false;
            this.localListView.View = System.Windows.Forms.View.Details;
            this.localListView.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ColumnSort_Click);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Path";
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "File";
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Ext";
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Size";
            this.columnHeader4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Date";
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Type";
            // 
            // tabLocalTree
            // 
            this.tabLocalTree.Controls.Add(this.localTreeStatus);
            this.tabLocalTree.Controls.Add(this.localTreeView);
            this.tabLocalTree.Controls.Add(this.localTreeToolBar);
            this.tabLocalTree.Location = new System.Drawing.Point(4, 22);
            this.tabLocalTree.Name = "tabLocalTree";
            this.tabLocalTree.Padding = new System.Windows.Forms.Padding(3);
            this.tabLocalTree.Size = new System.Drawing.Size(257, 285);
            this.tabLocalTree.TabIndex = 1;
            this.tabLocalTree.Text = "Tree";
            this.tabLocalTree.UseVisualStyleBackColor = true;
            // 
            // localTreeStatus
            // 
            this.localTreeStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.localTreeStatus.BackColor = System.Drawing.Color.Silver;
            this.localTreeStatus.Location = new System.Drawing.Point(3, 262);
            this.localTreeStatus.Margin = new System.Windows.Forms.Padding(0);
            this.localTreeStatus.Name = "localTreeStatus";
            this.localTreeStatus.ReadOnly = true;
            this.localTreeStatus.Size = new System.Drawing.Size(245, 20);
            this.localTreeStatus.TabIndex = 13;
            // 
            // localTreeView
            // 
            this.localTreeView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.localTreeView.ContextMenuStrip = this.localMenu;
            this.localTreeView.LineColor = System.Drawing.Color.Green;
            this.localTreeView.Location = new System.Drawing.Point(3, 31);
            this.localTreeView.Name = "localTreeView";
            this.localTreeView.Size = new System.Drawing.Size(245, 231);
            this.localTreeView.TabIndex = 12;
            this.localTreeView.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.webTreeView_NodeMouseClick);
            // 
            // localTreeToolBar
            // 
            this.localTreeToolBar.BackgroundImage = global::WebCleanerNS.Properties.Resources.hbarBW;
            this.localTreeToolBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.localTreeToolBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.localTreeOpenBtn,
            this.toolStripSeparator16,
            this.localTreeCloseBtn,
            this.toolStripSeparator17,
            this.localTreeCollapseSingleBtn,
            this.toolStripSeparator18});
            this.localTreeToolBar.Location = new System.Drawing.Point(3, 3);
            this.localTreeToolBar.Name = "localTreeToolBar";
            this.localTreeToolBar.Size = new System.Drawing.Size(251, 25);
            this.localTreeToolBar.TabIndex = 11;
            this.localTreeToolBar.Text = "Open All";
            // 
            // localTreeOpenBtn
            // 
            this.localTreeOpenBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.localTreeOpenBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.localTreeOpenBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.localTreeOpenBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.localTreeOpenBtn.Name = "localTreeOpenBtn";
            this.localTreeOpenBtn.Size = new System.Drawing.Size(40, 22);
            this.localTreeOpenBtn.Text = "Open";
            this.localTreeOpenBtn.Click += new System.EventHandler(this.localTreeOpenAllBtn_Click);
            // 
            // toolStripSeparator16
            // 
            this.toolStripSeparator16.Name = "toolStripSeparator16";
            this.toolStripSeparator16.Size = new System.Drawing.Size(6, 25);
            // 
            // localTreeCloseBtn
            // 
            this.localTreeCloseBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.localTreeCloseBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.localTreeCloseBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.localTreeCloseBtn.Name = "localTreeCloseBtn";
            this.localTreeCloseBtn.Size = new System.Drawing.Size(52, 22);
            this.localTreeCloseBtn.Text = "Close";
            this.localTreeCloseBtn.ButtonClick += new System.EventHandler(this.localTreeCloseAllBtn_ButtonClick);
            // 
            // toolStripSeparator17
            // 
            this.toolStripSeparator17.Name = "toolStripSeparator17";
            this.toolStripSeparator17.Size = new System.Drawing.Size(6, 25);
            // 
            // localTreeCollapseSingleBtn
            // 
            this.localTreeCollapseSingleBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.localTreeCollapseSingleBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.localTreeCollapseSingleBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.localTreeCollapseSingleBtn.Name = "localTreeCollapseSingleBtn";
            this.localTreeCollapseSingleBtn.Size = new System.Drawing.Size(91, 22);
            this.localTreeCollapseSingleBtn.Text = "Collapse Single";
            this.localTreeCollapseSingleBtn.Click += new System.EventHandler(this.localTreeCollapseSingleBtn_Click);
            // 
            // toolStripSeparator18
            // 
            this.toolStripSeparator18.Name = "toolStripSeparator18";
            this.toolStripSeparator18.Size = new System.Drawing.Size(6, 25);
            // 
            // localPath
            // 
            this.localPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.localPath.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.localPath.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystemDirectories;
            this.localPath.BackColor = System.Drawing.Color.Silver;
            this.localPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.localPath.Location = new System.Drawing.Point(25, 2);
            this.localPath.Margin = new System.Windows.Forms.Padding(1);
            this.localPath.Name = "localPath";
            this.localPath.Size = new System.Drawing.Size(239, 22);
            this.localPath.TabIndex = 5;
            this.localPath.KeyUp += new System.Windows.Forms.KeyEventHandler(this.localPath_KeyUp);
            this.localPath.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.localPath_PreviewKeyDown);
            // 
            // localHistory
            // 
            this.localHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.localHistory.DropDownWidth = 400;
            this.localHistory.FormattingEnabled = true;
            this.localHistory.Location = new System.Drawing.Point(1, 2);
            this.localHistory.Margin = new System.Windows.Forms.Padding(0);
            this.localHistory.Name = "localHistory";
            this.localHistory.Size = new System.Drawing.Size(23, 21);
            this.localHistory.TabIndex = 6;
            this.localHistory.SelectedIndexChanged += new System.EventHandler(this.localHistory_SelectedIndexChanged);
            // 
            // localToolStrip
            // 
            this.localToolStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.localToolStrip.BackgroundImage = global::WebCleanerNS.Properties.Resources.hbarGreen;
            this.localToolStrip.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.localToolStrip.GripMargin = new System.Windows.Forms.Padding(0);
            this.localToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.scanLocalBtn,
            this.toolStripSeparator14,
            this.abortLocalBtn,
            this.toolStripSeparator15});
            this.localToolStrip.Location = new System.Drawing.Point(0, 0);
            this.localToolStrip.Name = "localToolStrip";
            this.localToolStrip.Size = new System.Drawing.Size(265, 25);
            this.localToolStrip.Stretch = true;
            this.localToolStrip.TabIndex = 7;
            // 
            // scanLocalBtn
            // 
            this.scanLocalBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.scanLocalBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.scanLocalBtn.Image = ((System.Drawing.Image)(resources.GetObject("scanLocalBtn.Image")));
            this.scanLocalBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.scanLocalBtn.Name = "scanLocalBtn";
            this.scanLocalBtn.Size = new System.Drawing.Size(61, 22);
            this.scanLocalBtn.Text = "Disk Scan";
            this.scanLocalBtn.ToolTipText = "Scan directories and itemize files.";
            this.scanLocalBtn.Click += new System.EventHandler(this.scanLocalBtn_Click);
            // 
            // toolStripSeparator14
            // 
            this.toolStripSeparator14.Name = "toolStripSeparator14";
            this.toolStripSeparator14.Size = new System.Drawing.Size(6, 25);
            // 
            // abortLocalBtn
            // 
            this.abortLocalBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.abortLocalBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.abortLocalBtn.Enabled = false;
            this.abortLocalBtn.Image = ((System.Drawing.Image)(resources.GetObject("abortLocalBtn.Image")));
            this.abortLocalBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.abortLocalBtn.Name = "abortLocalBtn";
            this.abortLocalBtn.Size = new System.Drawing.Size(69, 22);
            this.abortLocalBtn.Text = "Abort Scan";
            this.abortLocalBtn.Click += new System.EventHandler(this.abortLocalBtn_Click);
            // 
            // toolStripSeparator15
            // 
            this.toolStripSeparator15.Name = "toolStripSeparator15";
            this.toolStripSeparator15.Size = new System.Drawing.Size(6, 25);
            // 
            // titleBg
            // 
            this.titleBg.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.titleBg.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("titleBg.BackgroundImage")));
            this.titleBg.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.titleBg.Controls.Add(this.bubbleBox);
            this.titleBg.Controls.Add(this.logo);
            this.titleBg.Controls.Add(this.title);
            this.titleBg.Location = new System.Drawing.Point(8, 24);
            this.titleBg.Margin = new System.Windows.Forms.Padding(0);
            this.titleBg.Name = "titleBg";
            this.titleBg.Size = new System.Drawing.Size(1042, 80);
            this.titleBg.TabIndex = 7;
            // 
            // bubbleBox
            // 
            this.bubbleBox.BackColor = System.Drawing.Color.Transparent;
            this.bubbleBox.Enabled = false;
            this.bubbleBox.Image = global::WebCleanerNS.Properties.Resources.abubbles_up;
            this.bubbleBox.InitialImage = null;
            this.bubbleBox.Location = new System.Drawing.Point(3, -4);
            this.bubbleBox.Name = "bubbleBox";
            this.bubbleBox.Size = new System.Drawing.Size(96, 96);
            this.bubbleBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bubbleBox.TabIndex = 8;
            this.bubbleBox.TabStop = false;
            // 
            // logo
            // 
            this.logo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.logo.BackColor = System.Drawing.Color.Transparent;
            this.logo.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("logo.BackgroundImage")));
            this.logo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.logo.Location = new System.Drawing.Point(943, -4);
            this.logo.Margin = new System.Windows.Forms.Padding(0);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(96, 96);
            this.logo.TabIndex = 6;
            this.logo.Click += new System.EventHandler(this.logo_Click);
            // 
            // title
            // 
            this.title.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.title.BackColor = System.Drawing.Color.Transparent;
            this.title.Font = new System.Drawing.Font("Segoe Print", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.title.ForeColor = System.Drawing.Color.White;
            this.title.Location = new System.Drawing.Point(0, 0);
            this.title.Margin = new System.Windows.Forms.Padding(0);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(1041, 81);
            this.title.TabIndex = 4;
            this.title.Text = "Web Cleaner v1.0";
            this.title.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.title.Click += new System.EventHandler(this.title_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(92)))), ((int)(((byte)(143)))));
            this.ClientSize = new System.Drawing.Size(1064, 512);
            this.Controls.Add(this.closeBtn);
            this.Controls.Add(this.statusProgBar);
            this.Controls.Add(this.mainToolStrip);
            this.Controls.Add(this.topVsplit);
            this.Controls.Add(this.titleBg);
            this.Controls.Add(this.statusTx);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "WebCleaner";
            this.webMenu.ResumeLayout(false);
            this.ftpMenu.ResumeLayout(false);
            this.localMenu.ResumeLayout(false);
            this.mainToolStrip.ResumeLayout(false);
            this.mainToolStrip.PerformLayout();
            this.topVsplit.Panel1.ResumeLayout(false);
            this.topVsplit.Panel2.ResumeLayout(false);
            this.topVsplit.ResumeLayout(false);
            this.webBg.ResumeLayout(false);
            this.webBg.PerformLayout();
            this.webToolStrip.ResumeLayout(false);
            this.webToolStrip.PerformLayout();
            this.webViewers.ResumeLayout(false);
            this.tabWebBrowser.ResumeLayout(false);
            this.tabWebBrowser.PerformLayout();
            this.tabWebList.ResumeLayout(false);
            this.tabWebList.PerformLayout();
            this.tabWebTree.ResumeLayout(false);
            this.tabWebTree.PerformLayout();
            this.webTreeToolBar.ResumeLayout(false);
            this.webTreeToolBar.PerformLayout();
            this.webTreeMenu.ResumeLayout(false);
            this.tabWebReport.ResumeLayout(false);
            this.ftpLocalSplitter.Panel1.ResumeLayout(false);
            this.ftpLocalSplitter.Panel2.ResumeLayout(false);
            this.ftpLocalSplitter.Panel2.PerformLayout();
            this.ftpLocalSplitter.ResumeLayout(false);
            this.ftpBg.ResumeLayout(false);
            this.ftpBg.PerformLayout();
            this.ftpToolStrip.ResumeLayout(false);
            this.ftpToolStrip.PerformLayout();
            this.ftpViewers.ResumeLayout(false);
            this.tabFtpList.ResumeLayout(false);
            this.tabFtpList.PerformLayout();
            this.tabFtpTree.ResumeLayout(false);
            this.tabFtpTree.PerformLayout();
            this.ftpTreeToolBar.ResumeLayout(false);
            this.ftpTreeToolBar.PerformLayout();
            this.localBg.ResumeLayout(false);
            this.localBg.PerformLayout();
            this.localViewers.ResumeLayout(false);
            this.tabLocalList.ResumeLayout(false);
            this.tabLocalList.PerformLayout();
            this.tabLocalTree.ResumeLayout(false);
            this.tabLocalTree.PerformLayout();
            this.localTreeToolBar.ResumeLayout(false);
            this.localTreeToolBar.PerformLayout();
            this.localToolStrip.ResumeLayout(false);
            this.localToolStrip.PerformLayout();
            this.titleBg.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bubbleBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.SplitContainer topVsplit;
        private System.Windows.Forms.TextBox statusTx;
        private System.Windows.Forms.Button closeBtn;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.WebBrowser webBrowser;
        private System.Windows.Forms.TextBox browserStatus;
        private System.Windows.Forms.TabControl ftpViewers;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.ProgressBar statusProgBar;
        private System.Windows.Forms.TabPage tabFtpList;
        private System.Windows.Forms.ToolStripDropDownButton fileToolBtn;
        private System.Windows.Forms.ToolStripMenuItem closeToolBtn;
        private System.Windows.Forms.ToolStrip mainToolStrip;
        private System.Windows.Forms.Panel logo;
        private System.Windows.Forms.Panel ftpBg;
        private System.Windows.Forms.Panel titleBg;
        private System.Windows.Forms.TextBox ftpListStatus;
        private System.Windows.Forms.ListView ftpListView;
        private System.Windows.Forms.ColumnHeader colf_path;
        private System.Windows.Forms.ColumnHeader colf_file;
        private System.Windows.Forms.ColumnHeader colf_ext;
        private System.Windows.Forms.ColumnHeader colf_size;
        private System.Windows.Forms.ColumnHeader colf_date;
        private System.Windows.Forms.ColumnHeader col_type;
        private System.Windows.Forms.TextBox webFileStatus;
        private System.Windows.Forms.ListView webFileView;
        private System.Windows.Forms.ColumnHeader colbh_page;
        private System.Windows.Forms.ColumnHeader colbh_link;
        private System.Windows.Forms.ColumnHeader colbh_extn;
        private System.Windows.Forms.ColumnHeader colbh_imgAlt;
        private System.Windows.Forms.ColumnHeader colbh_imgWidth;
        private System.Windows.Forms.ColumnHeader colbh_imgHeight;
        private System.Windows.Forms.ContextMenuStrip webMenu;
        private System.Windows.Forms.ToolStripMenuItem browseWebMenu;
        private System.Windows.Forms.ToolStripMenuItem exportWebMenu;
        private System.Windows.Forms.ToolStripMenuItem optionsToolStripMenuItem;
        private System.Windows.Forms.TabControl webViewers;
        private System.Windows.Forms.TabPage tabWebBrowser;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton abortToolBtn;
        private System.Windows.Forms.Panel webBg;
        private System.Windows.Forms.ComboBox ftpHistory;
        private System.Windows.Forms.TextBox ftpPath;
        private System.Windows.Forms.TextBox ftpTreeStatus;
        private System.Windows.Forms.TreeView ftpTreeView;
        private System.Windows.Forms.SplitContainer ftpLocalSplitter;
        private System.Windows.Forms.ComboBox browserHistory;
        private System.Windows.Forms.TextBox webPath;
        private System.Windows.Forms.ToolStrip webToolStrip;
        private System.Windows.Forms.ToolStripButton scanWebBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripButton abortWebBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.TabPage tabWebList;
        private System.Windows.Forms.TabPage tabWebTree;
        private System.Windows.Forms.TabPage tabFtpTree;
        private System.Windows.Forms.ToolStrip ftpToolStrip;
        private System.Windows.Forms.ToolStripButton cfgFtpBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripButton scanFtpBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton abortFtpBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ColumnHeader colbh_zone;
        private System.Windows.Forms.ColumnHeader colbh_local;
        private System.Windows.Forms.ColumnHeader colbh_extra;
        private System.Windows.Forms.ColumnHeader colbh_path;
        private System.Windows.Forms.ColumnHeader colbh_status;
        private System.Windows.Forms.TextBox webTreeStatus;
        private System.Windows.Forms.TreeView webTreeView;
        private System.Windows.Forms.ToolStrip webTreeToolBar;
        private System.Windows.Forms.ToolStripButton webTreeOpenBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripSplitButton webTreeCloseBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator9;
        private System.Windows.Forms.ToolStripButton webTreeCollapseSingleBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator10;
        private System.Windows.Forms.ToolStripMenuItem copyPathWebMenu;
        private System.Windows.Forms.ToolStrip ftpTreeToolBar;
        private System.Windows.Forms.ToolStripButton ftpTreeOpenBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator11;
        private System.Windows.Forms.ToolStripSplitButton ftpTreeCloseBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator12;
        private System.Windows.Forms.ToolStripButton ftpTreeCollapseSingleBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator13;
        private System.Windows.Forms.ToolStrip localToolStrip;
        private System.Windows.Forms.ToolStripButton scanLocalBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator14;
        private System.Windows.Forms.ToolStripButton abortLocalBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator15;
        private System.Windows.Forms.Panel localBg;
        private System.Windows.Forms.TextBox localPath;
        private System.Windows.Forms.ComboBox localHistory;
        private System.Windows.Forms.TabControl localViewers;
        private System.Windows.Forms.TabPage tabLocalList;
        private System.Windows.Forms.TabPage tabLocalTree;
        private System.Windows.Forms.ListView localListView;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ToolStrip localTreeToolBar;
        private System.Windows.Forms.ToolStripButton localTreeOpenBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator16;
        private System.Windows.Forms.ToolStripSplitButton localTreeCloseBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator17;
        private System.Windows.Forms.ToolStripButton localTreeCollapseSingleBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator18;
        private System.Windows.Forms.TreeView localTreeView;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator21;
        private System.Windows.Forms.ToolStripLabel filler1;
        private System.Windows.Forms.ToolStripButton webPanelBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator19;
        private System.Windows.Forms.ToolStripButton ftpPanelBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton localPanelBtn;
        private System.Windows.Forms.TextBox localListStatus;
        private System.Windows.Forms.TextBox localTreeStatus;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ContextMenuStrip ftpMenu;
        private System.Windows.Forms.ContextMenuStrip localMenu;
        private System.Windows.Forms.ToolStripMenuItem ftpBrowseMenu;
        private System.Windows.Forms.ToolStripMenuItem ftpExportMenu;
        private System.Windows.Forms.ToolStripMenuItem ftpCopyMenu;
        private System.Windows.Forms.ToolStripMenuItem localExploreMenu;
        private System.Windows.Forms.ToolStripMenuItem localExportMenu;
        private System.Windows.Forms.ToolStripMenuItem localCopyMenu;
        private System.Windows.Forms.ImageList sortImages;
        private System.Windows.Forms.ToolStripButton filler2;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ColumnHeader colbh_imgSize;
        private System.Windows.Forms.ColumnHeader colbh_imgDate;
        private System.Windows.Forms.PictureBox bubbleBox;
        private System.Windows.Forms.TabPage tabWebReport;
        private System.Windows.Forms.WebBrowser webReport;
        private System.Windows.Forms.ContextMenuStrip webTreeMenu;
        private System.Windows.Forms.ToolStripMenuItem openAllNodesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem closeAllNodesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem browseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportToolStripMenuItem;
    }
}

