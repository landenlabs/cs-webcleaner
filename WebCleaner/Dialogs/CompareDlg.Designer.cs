// Copyright (c) 2026 LanDen Labs - Dennis Lang

namespace WebCleanerNS;

partial class CompareDlg
{
    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.closeBtn = new System.Windows.Forms.Button();
        this.statusTx = new System.Windows.Forms.TextBox();
        this.title = new System.Windows.Forms.Label();
        this.listView = new System.Windows.Forms.ListView();
        this.toolBar = new System.Windows.Forms.ToolStrip();
        this.webBtn = new System.Windows.Forms.ToolStripButton();
        this.ftpBtn = new System.Windows.Forms.ToolStripButton();
        this.localBtn = new System.Windows.Forms.ToolStripButton();
        this.separator1 = new System.Windows.Forms.ToolStripSeparator();
        this.filterLabel = new System.Windows.Forms.ToolStripLabel();
        this.filterCombo = new System.Windows.Forms.ToolStripComboBox();
        this.separator2 = new System.Windows.Forms.ToolStripSeparator();
        this.checkWebBtn = new System.Windows.Forms.ToolStripButton();
        this.verifyBtn = new System.Windows.Forms.ToolStripButton();
        this.separator3 = new System.Windows.Forms.ToolStripSeparator();
        this.downloadBtn = new System.Windows.Forms.ToolStripButton();
        this.uploadBtn = new System.Windows.Forms.ToolStripButton();
        this.separator4 = new System.Windows.Forms.ToolStripSeparator();
        this.abortBtn = new System.Windows.Forms.ToolStripButton();
        this.exportBtn = new System.Windows.Forms.ToolStripButton();
        this.sumListView = new System.Windows.Forms.ListView();
        this.sumColSrc = new System.Windows.Forms.ColumnHeader();
        this.sumColDir = new System.Windows.Forms.ColumnHeader();
        this.sumColFile = new System.Windows.Forms.ColumnHeader();
        this.sumColSize = new System.Windows.Forms.ColumnHeader();
        this.sumColNewest = new System.Windows.Forms.ColumnHeader();
        this.logo = new System.Windows.Forms.PictureBox();
        this.panelBg = new System.Windows.Forms.Panel();
        this.toolBar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
        this.panelBg.SuspendLayout();
        this.SuspendLayout();
        // 
        // closeBtn
        // 
        this.closeBtn.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this.closeBtn.Location = new System.Drawing.Point(983, 531);
        this.closeBtn.Name = "closeBtn";
        this.closeBtn.Size = new System.Drawing.Size(75, 23);
        this.closeBtn.TabIndex = 4;
        this.closeBtn.Text = "Close";
        this.closeBtn.UseVisualStyleBackColor = true;
        this.closeBtn.Click += new System.EventHandler(this.closeBtn_Click);
        // 
        // statusTx
        // 
        this.statusTx.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.statusTx.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
        this.statusTx.Location = new System.Drawing.Point(12, 533);
        this.statusTx.Name = "statusTx";
        this.statusTx.ReadOnly = true;
        this.statusTx.Size = new System.Drawing.Size(965, 20);
        this.statusTx.TabIndex = 3;
        // 
        // title
        // 
        this.title.BackColor = System.Drawing.Color.Transparent;
        this.title.Dock = System.Windows.Forms.DockStyle.Fill;
        this.title.Font = new System.Drawing.Font("Segoe Print", 20.25F);
        this.title.ForeColor = System.Drawing.Color.White;
        this.title.Name = "title";
        this.title.TabIndex = 4;
        this.title.Text = "File Comparison";
        this.title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // listView
        // 
        this.listView.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.listView.FullRowSelect = true;
        this.listView.GridLines = true;
        this.listView.Location = new System.Drawing.Point(12, 128);
        this.listView.Name = "listView";
        this.listView.Size = new System.Drawing.Size(1046, 398);
        this.listView.TabIndex = 2;
        this.listView.UseCompatibleStateImageBehavior = false;
        this.listView.View = System.Windows.Forms.View.Details;
        this.listView.VirtualMode = true;
        this.listView.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.listView_ColumnClick);
        this.listView.RetrieveVirtualItem += new System.Windows.Forms.RetrieveVirtualItemEventHandler(this.listView_RetrieveVirtualItem);
        this.listView.SelectedIndexChanged += new System.EventHandler(this.listView_SelectionChanged);
        this.listView.VirtualItemsSelectionRangeChanged += new System.Windows.Forms.ListViewVirtualItemsSelectionRangeChangedEventHandler(this.listView_SelectionChanged);
        this.listView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listView_KeyDown);
        // 
        // toolBar
        // 
        this.toolBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.toolBar.AutoSize = false;
        this.toolBar.BackgroundImage = global::WebCleanerNS.Properties.Resources.hbarBW;
        this.toolBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        this.toolBar.Dock = System.Windows.Forms.DockStyle.None;
        this.toolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
        this.toolBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.webBtn,
        this.ftpBtn,
        this.localBtn,
        this.separator1,
        this.filterLabel,
        this.filterCombo,
        this.separator2,
        this.checkWebBtn,
        this.verifyBtn,
        this.separator3,
        this.downloadBtn,
        this.uploadBtn,
        this.separator4,
        this.abortBtn,
        this.exportBtn});
        this.toolBar.Location = new System.Drawing.Point(12, 101);
        this.toolBar.Name = "toolBar";
        this.toolBar.Size = new System.Drawing.Size(1046, 27);
        this.toolBar.TabIndex = 1;
        // 
        // webBtn
        // 
        this.webBtn.Checked = true;
        this.webBtn.CheckOnClick = true;
        this.webBtn.Name = "webBtn";
        this.webBtn.Text = "WEB";
        this.webBtn.ToolTipText = "Include the web scan";
        this.webBtn.Click += new System.EventHandler(this.sourceBtn_Click);
        // 
        // ftpBtn
        // 
        this.ftpBtn.Checked = true;
        this.ftpBtn.CheckOnClick = true;
        this.ftpBtn.Name = "ftpBtn";
        this.ftpBtn.Text = "FTP";
        this.ftpBtn.ToolTipText = "Include the FTP scan";
        this.ftpBtn.Click += new System.EventHandler(this.sourceBtn_Click);
        // 
        // localBtn
        // 
        this.localBtn.Checked = true;
        this.localBtn.CheckOnClick = true;
        this.localBtn.Name = "localBtn";
        this.localBtn.Text = "Local";
        this.localBtn.ToolTipText = "Include the disk scan";
        this.localBtn.Click += new System.EventHandler(this.sourceBtn_Click);
        // 
        // filterLabel
        // 
        this.filterLabel.BackColor = System.Drawing.Color.Transparent;
        this.filterLabel.Name = "filterLabel";
        this.filterLabel.Text = "Show:";
        // 
        // filterCombo
        // 
        this.filterCombo.AutoSize = false;
        this.filterCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.filterCombo.MaxDropDownItems = 16;
        this.filterCombo.Name = "filterCombo";
        this.filterCombo.Size = new System.Drawing.Size(190, 23);
        this.filterCombo.SelectedIndexChanged += new System.EventHandler(this.filterCombo_SelectedIndexChanged);
        // 
        // checkWebBtn
        // 
        this.checkWebBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.checkWebBtn.Name = "checkWebBtn";
        this.checkWebBtn.Text = "Check on web";
        this.checkWebBtn.ToolTipText = "Ask the web server for every local and FTP file, whether or not a page links to it.";
        this.checkWebBtn.Click += new System.EventHandler(this.checkWebBtn_Click);
        // 
        // verifyBtn
        // 
        this.verifyBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.verifyBtn.Name = "verifyBtn";
        this.verifyBtn.Text = "Verify content";
        this.verifyBtn.ToolTipText = "Compare the content of the selected files, not only their size.";
        this.verifyBtn.Click += new System.EventHandler(this.verifyBtn_Click);
        // 
        // downloadBtn
        // 
        this.downloadBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.downloadBtn.Name = "downloadBtn";
        this.downloadBtn.Text = "Download selected";
        this.downloadBtn.ToolTipText = "Copy the selected files from the site to the local directory.";
        this.downloadBtn.Click += new System.EventHandler(this.downloadBtn_Click);
        // 
        // uploadBtn
        // 
        this.uploadBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.uploadBtn.Name = "uploadBtn";
        this.uploadBtn.Text = "Upload selected";
        this.uploadBtn.ToolTipText = "Copy the selected files from the local directory to the site by FTP.";
        this.uploadBtn.Click += new System.EventHandler(this.uploadBtn_Click);
        // 
        // abortBtn
        // 
        this.abortBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.abortBtn.Enabled = false;
        this.abortBtn.Name = "abortBtn";
        this.abortBtn.Text = "Abort";
        this.abortBtn.Click += new System.EventHandler(this.abortBtn_Click);
        // 
        // exportBtn
        // 
        this.exportBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.exportBtn.Name = "exportBtn";
        this.exportBtn.Text = "Export";
        this.exportBtn.ToolTipText = "Save the shown rows as a CSV file.";
        this.exportBtn.Click += new System.EventHandler(this.exportBtn_Click);
        // 
        // sumListView
        // 
        this.sumListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
        this.sumColSrc,
        this.sumColDir,
        this.sumColFile,
        this.sumColSize,
        this.sumColNewest});
        this.sumListView.FullRowSelect = true;
        this.sumListView.GridLines = true;
        this.sumListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
        this.sumListView.Location = new System.Drawing.Point(12, 12);
        this.sumListView.Name = "sumListView";
        this.sumListView.Size = new System.Drawing.Size(392, 82);
        this.sumListView.TabIndex = 0;
        this.sumListView.UseCompatibleStateImageBehavior = false;
        this.sumListView.View = System.Windows.Forms.View.Details;
        // 
        // sumColSrc
        // 
        this.sumColSrc.Text = "Source";
        this.sumColSrc.Width = 55;
        // 
        // sumColDir
        // 
        this.sumColDir.Text = "#Dir";
        this.sumColDir.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        this.sumColDir.Width = 50;
        // 
        // sumColFile
        // 
        this.sumColFile.Text = "#Files";
        this.sumColFile.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        this.sumColFile.Width = 55;
        // 
        // sumColSize
        // 
        this.sumColSize.Text = "Size";
        this.sumColSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        this.sumColSize.Width = 95;
        // 
        // sumColNewest
        // 
        this.sumColNewest.Text = "Newest";
        this.sumColNewest.Width = 125;
        // 
        // logo
        // 
        this.logo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this.logo.Image = global::WebCleanerNS.Properties.Resources.WebCleaner;
        this.logo.Location = new System.Drawing.Point(976, 12);
        this.logo.Name = "logo";
        this.logo.Size = new System.Drawing.Size(82, 82);
        this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.logo.TabIndex = 8;
        this.logo.TabStop = false;
        // 
        // panelBg
        // 
        this.panelBg.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.panelBg.BackgroundImage = global::WebCleanerNS.Properties.Resources.earthBanner;
        this.panelBg.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        this.panelBg.Controls.Add(this.title);
        this.panelBg.Location = new System.Drawing.Point(410, 12);
        this.panelBg.Name = "panelBg";
        this.panelBg.Size = new System.Drawing.Size(560, 82);
        this.panelBg.TabIndex = 9;
        // 
        // CompareDlg
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.SystemColors.ActiveCaption;
        this.ClientSize = new System.Drawing.Size(1070, 564);
        this.Controls.Add(this.logo);
        this.Controls.Add(this.sumListView);
        this.Controls.Add(this.toolBar);
        this.Controls.Add(this.listView);
        this.Controls.Add(this.statusTx);
        this.Controls.Add(this.closeBtn);
        this.Controls.Add(this.panelBg);
        this.MinimumSize = new System.Drawing.Size(700, 350);
        this.Name = "CompareDlg";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "WebCleaner - Comparison";
        this.toolBar.ResumeLayout(false);
        this.toolBar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
        this.panelBg.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Button closeBtn;
    private System.Windows.Forms.TextBox statusTx;
    private System.Windows.Forms.Label title;
    private System.Windows.Forms.ListView listView;
    private System.Windows.Forms.ToolStrip toolBar;
    private System.Windows.Forms.ToolStripButton webBtn;
    private System.Windows.Forms.ToolStripButton ftpBtn;
    private System.Windows.Forms.ToolStripButton localBtn;
    private System.Windows.Forms.ToolStripSeparator separator1;
    private System.Windows.Forms.ToolStripLabel filterLabel;
    private System.Windows.Forms.ToolStripComboBox filterCombo;
    private System.Windows.Forms.ToolStripSeparator separator2;
    private System.Windows.Forms.ToolStripButton checkWebBtn;
    private System.Windows.Forms.ToolStripButton verifyBtn;
    private System.Windows.Forms.ToolStripSeparator separator3;
    private System.Windows.Forms.ToolStripButton downloadBtn;
    private System.Windows.Forms.ToolStripButton uploadBtn;
    private System.Windows.Forms.ToolStripSeparator separator4;
    private System.Windows.Forms.ToolStripButton abortBtn;
    private System.Windows.Forms.ToolStripButton exportBtn;
    private System.Windows.Forms.ListView sumListView;
    private System.Windows.Forms.ColumnHeader sumColSrc;
    private System.Windows.Forms.ColumnHeader sumColDir;
    private System.Windows.Forms.ColumnHeader sumColFile;
    private System.Windows.Forms.ColumnHeader sumColSize;
    private System.Windows.Forms.ColumnHeader sumColNewest;
    private System.Windows.Forms.PictureBox logo;
    private System.Windows.Forms.Panel panelBg;
}
