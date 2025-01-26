namespace WebCleanerNS 
{
    partial class CompareDlg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CompareDlg));
            this.closeBtn = new System.Windows.Forms.Button();
            this.statusTx = new System.Windows.Forms.TextBox();
            this.title = new System.Windows.Forms.Label();
            this.listView = new System.Windows.Forms.ListView();
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader10 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.mainPanel = new System.Windows.Forms.Panel();
            this.toolBar = new System.Windows.Forms.ToolStrip();
            this.webBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.ftpBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.localBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.filler1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.pathBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.nameBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.sizeBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.dateBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.sumListView = new System.Windows.Forms.ListView();
            this.sumColSrc = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.sumColDir = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.sumColFile = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.sumColSize = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.sumColNewest = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.logo = new System.Windows.Forms.PictureBox();
            this.panelBg = new System.Windows.Forms.Panel();
            this.mainPanel.SuspendLayout();
            this.toolBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.panelBg.SuspendLayout();
            this.SuspendLayout();
            // 
            // closeBtn
            // 
            this.closeBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.closeBtn.Location = new System.Drawing.Point(983, 472);
            this.closeBtn.Name = "closeBtn";
            this.closeBtn.Size = new System.Drawing.Size(75, 23);
            this.closeBtn.TabIndex = 0;
            this.closeBtn.Text = "Close";
            this.closeBtn.UseVisualStyleBackColor = true;
            this.closeBtn.Click += new System.EventHandler(this.closeBtn_Click);
            // 
            // statusTx
            // 
            this.statusTx.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.statusTx.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.statusTx.Location = new System.Drawing.Point(12, 474);
            this.statusTx.Name = "statusTx";
            this.statusTx.ReadOnly = true;
            this.statusTx.Size = new System.Drawing.Size(965, 20);
            this.statusTx.TabIndex = 1;
            // 
            // title
            // 
            this.title.BackColor = System.Drawing.Color.Transparent;
            this.title.Dock = System.Windows.Forms.DockStyle.Fill;
            this.title.Font = new System.Drawing.Font("Segoe Print", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.title.ForeColor = System.Drawing.Color.White;
            this.title.Location = new System.Drawing.Point(0, 0);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(610, 76);
            this.title.TabIndex = 4;
            this.title.Text = "File Comparison";
            this.title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // listView
            // 
            this.listView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader7,
            this.columnHeader8,
            this.columnHeader9,
            this.columnHeader10});
            this.listView.FullRowSelect = true;
            this.listView.GridLines = true;
            this.listView.Location = new System.Drawing.Point(0, 28);
            this.listView.Name = "listView";
            this.listView.Size = new System.Drawing.Size(1046, 317);
            this.listView.TabIndex = 5;
            this.listView.UseCompatibleStateImageBehavior = false;
            this.listView.View = System.Windows.Forms.View.Details;
            // 
            // mainPanel
            // 
            this.mainPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.mainPanel.Controls.Add(this.toolBar);
            this.mainPanel.Controls.Add(this.listView);
            this.mainPanel.Location = new System.Drawing.Point(12, 118);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(1046, 348);
            this.mainPanel.TabIndex = 6;
            // 
            // toolBar
            // 
            this.toolBar.BackgroundImage = global::WebCleanerNS.Properties.Resources.hbarBW;
            this.toolBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.toolBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.webBtn,
            this.toolStripSeparator2,
            this.ftpBtn,
            this.toolStripSeparator1,
            this.localBtn,
            this.toolStripSeparator3,
            this.filler1,
            this.toolStripSeparator8,
            this.pathBtn,
            this.toolStripSeparator5,
            this.nameBtn,
            this.toolStripSeparator4,
            this.sizeBtn,
            this.toolStripSeparator6,
            this.dateBtn,
            this.toolStripSeparator7});
            this.toolBar.Location = new System.Drawing.Point(0, 0);
            this.toolBar.Name = "toolBar";
            this.toolBar.Size = new System.Drawing.Size(1046, 25);
            this.toolBar.TabIndex = 0;
            this.toolBar.Text = "toolStrip2";
            // 
            // webBtn
            // 
            this.webBtn.Checked = true;
            this.webBtn.CheckOnClick = true;
            this.webBtn.CheckState = System.Windows.Forms.CheckState.Checked;
            this.webBtn.Image = global::WebCleanerNS.Properties.Resources.onBlue;
            this.webBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.webBtn.Name = "webBtn";
            this.webBtn.Size = new System.Drawing.Size(51, 22);
            this.webBtn.Text = "WEB";
            this.webBtn.Click += new System.EventHandler(this.webBtn_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // ftpBtn
            // 
            this.ftpBtn.Checked = true;
            this.ftpBtn.CheckOnClick = true;
            this.ftpBtn.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ftpBtn.Image = global::WebCleanerNS.Properties.Resources.onPink;
            this.ftpBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ftpBtn.Name = "ftpBtn";
            this.ftpBtn.Size = new System.Drawing.Size(47, 22);
            this.ftpBtn.Text = "FTP";
            this.ftpBtn.Click += new System.EventHandler(this.ftpBtn_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // localBtn
            // 
            this.localBtn.Checked = true;
            this.localBtn.CheckOnClick = true;
            this.localBtn.CheckState = System.Windows.Forms.CheckState.Checked;
            this.localBtn.Image = global::WebCleanerNS.Properties.Resources.onGreen;
            this.localBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.localBtn.Name = "localBtn";
            this.localBtn.Size = new System.Drawing.Size(55, 22);
            this.localBtn.Text = "Local";
            this.localBtn.Click += new System.EventHandler(this.localBtn_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // filler1
            // 
            this.filler1.AutoSize = false;
            this.filler1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.filler1.Image = ((System.Drawing.Image)(resources.GetObject("filler1.Image")));
            this.filler1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.filler1.Name = "filler1";
            this.filler1.Size = new System.Drawing.Size(50, 22);
            this.filler1.Text = " ";
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(6, 25);
            // 
            // pathBtn
            // 
            this.pathBtn.Checked = true;
            this.pathBtn.CheckOnClick = true;
            this.pathBtn.CheckState = System.Windows.Forms.CheckState.Checked;
            this.pathBtn.Image = global::WebCleanerNS.Properties.Resources.on;
            this.pathBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pathBtn.Name = "pathBtn";
            this.pathBtn.Size = new System.Drawing.Size(51, 22);
            this.pathBtn.Text = "Path";
            this.pathBtn.Click += new System.EventHandler(this.pathBtn_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 25);
            // 
            // nameBtn
            // 
            this.nameBtn.CheckOnClick = true;
            this.nameBtn.Image = global::WebCleanerNS.Properties.Resources.off;
            this.nameBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.nameBtn.Name = "nameBtn";
            this.nameBtn.Size = new System.Drawing.Size(59, 22);
            this.nameBtn.Text = "Name";
            this.nameBtn.Click += new System.EventHandler(this.nameBtn_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 25);
            // 
            // sizeBtn
            // 
            this.sizeBtn.Checked = true;
            this.sizeBtn.CheckOnClick = true;
            this.sizeBtn.CheckState = System.Windows.Forms.CheckState.Checked;
            this.sizeBtn.Image = global::WebCleanerNS.Properties.Resources.on;
            this.sizeBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.sizeBtn.Name = "sizeBtn";
            this.sizeBtn.Size = new System.Drawing.Size(47, 22);
            this.sizeBtn.Text = "Size";
            this.sizeBtn.Click += new System.EventHandler(this.sizeBtn_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(6, 25);
            // 
            // dateBtn
            // 
            this.dateBtn.Checked = true;
            this.dateBtn.CheckOnClick = true;
            this.dateBtn.CheckState = System.Windows.Forms.CheckState.Checked;
            this.dateBtn.Image = global::WebCleanerNS.Properties.Resources.on;
            this.dateBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.dateBtn.Name = "dateBtn";
            this.dateBtn.Size = new System.Drawing.Size(51, 22);
            this.dateBtn.Text = "Date";
            this.dateBtn.Click += new System.EventHandler(this.dateBtn_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(6, 25);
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
            this.sumListView.Location = new System.Drawing.Point(12, 25);
            this.sumListView.Name = "sumListView";
            this.sumListView.Size = new System.Drawing.Size(348, 76);
            this.sumListView.TabIndex = 7;
            this.sumListView.UseCompatibleStateImageBehavior = false;
            this.sumListView.View = System.Windows.Forms.View.Details;
            // 
            // sumColSrc
            // 
            this.sumColSrc.Text = "Source";
            // 
            // sumColDir
            // 
            this.sumColDir.Text = "#Dir";
            this.sumColDir.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // sumColFile
            // 
            this.sumColFile.Text = "#Files";
            this.sumColFile.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // sumColSize
            // 
            this.sumColSize.Text = "Size";
            this.sumColSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // sumColNewest
            // 
            this.sumColNewest.Text = "Newest";
            this.sumColNewest.Width = 100;
            // 
            // logo
            // 
            this.logo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.logo.Image = ((System.Drawing.Image)(resources.GetObject("logo.Image")));
            this.logo.Location = new System.Drawing.Point(982, 25);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(76, 76);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 8;
            this.logo.TabStop = false;
            // 
            // panelBg
            // 
            this.panelBg.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelBg.BackgroundImage = global::WebCleanerNS.Properties.Resources.earthBanner;
            this.panelBg.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panelBg.Controls.Add(this.title);
            this.panelBg.Location = new System.Drawing.Point(366, 25);
            this.panelBg.Name = "panelBg";
            this.panelBg.Size = new System.Drawing.Size(610, 76);
            this.panelBg.TabIndex = 9;
            // 
            // CompareDlg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1070, 507);
            this.Controls.Add(this.logo);
            this.Controls.Add(this.sumListView);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.statusTx);
            this.Controls.Add(this.closeBtn);
            this.Controls.Add(this.panelBg);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "CompareDlg";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.Text = "WebCleaner - Comparison";
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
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
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.ToolStrip toolBar;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.ColumnHeader columnHeader9;
        private System.Windows.Forms.ColumnHeader columnHeader10;
        private System.Windows.Forms.ToolStripButton webBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton ftpBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton localBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton filler1;
        private System.Windows.Forms.ToolStripButton pathBtn;
        private System.Windows.Forms.ListView sumListView;
        private System.Windows.Forms.ColumnHeader sumColSrc;
        private System.Windows.Forms.ColumnHeader sumColDir;
        private System.Windows.Forms.ColumnHeader sumColFile;
        private System.Windows.Forms.ColumnHeader sumColSize;
        private System.Windows.Forms.ColumnHeader sumColNewest;
        private System.Windows.Forms.ToolStripButton nameBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton sizeBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripButton dateBtn;
        private System.Windows.Forms.PictureBox logo;
        private System.Windows.Forms.Panel panelBg;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
    }
}