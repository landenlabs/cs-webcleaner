// Copyright (c) 2026 LanDen Labs - Dennis Lang

namespace WebCleanerNS;

partial class FtpDlg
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
        this.title = new System.Windows.Forms.Label();
        this.cancelBtn = new System.Windows.Forms.Button();
        this.acceptBtn = new System.Windows.Forms.Button();
        this.table = new System.Windows.Forms.TableLayoutPanel();
        this.directoryTx = new System.Windows.Forms.TextBox();
        this.label4 = new System.Windows.Forms.Label();
        this.passwordTx = new System.Windows.Forms.TextBox();
        this.label3 = new System.Windows.Forms.Label();
        this.userTx = new System.Windows.Forms.TextBox();
        this.label2 = new System.Windows.Forms.Label();
        this.label1 = new System.Windows.Forms.Label();
        this.serverTx = new System.Windows.Forms.TextBox();
        this.label6 = new System.Windows.Forms.Label();
        this.securityCombo = new System.Windows.Forms.ComboBox();
        this.label5 = new System.Windows.Forms.Label();
        this.nameTx = new System.Windows.Forms.TextBox();
        this.ftpCombo = new System.Windows.Forms.ComboBox();
        this.addBtn = new System.Windows.Forms.Button();
        this.delBtn = new System.Windows.Forms.Button();
        this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
        this.titleBg = new System.Windows.Forms.Label();
        this.table.SuspendLayout();
        this.SuspendLayout();
        // 
        // title
        // 
        this.title.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
        | System.Windows.Forms.AnchorStyles.Right)));
        this.title.BackColor = System.Drawing.Color.Transparent;
        this.title.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.title.Location = new System.Drawing.Point(1, -1);
        this.title.Name = "title";
        this.title.Size = new System.Drawing.Size(475, 31);
        this.title.TabIndex = 0;
        this.title.Text = "FTP Configuration";
        this.title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // cancelBtn
        // 
        this.cancelBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this.cancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.cancelBtn.Location = new System.Drawing.Point(390, 267);
        this.cancelBtn.Name = "cancelBtn";
        this.cancelBtn.Size = new System.Drawing.Size(75, 23);
        this.cancelBtn.TabIndex = 8;
        this.cancelBtn.Text = "Cancel";
        this.toolTip1.SetToolTip(this.cancelBtn, "Cancel changes");
        this.cancelBtn.UseVisualStyleBackColor = true;
        // 
        // acceptBtn
        // 
        this.acceptBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this.acceptBtn.DialogResult = System.Windows.Forms.DialogResult.OK;
        this.acceptBtn.Location = new System.Drawing.Point(309, 267);
        this.acceptBtn.Name = "acceptBtn";
        this.acceptBtn.Size = new System.Drawing.Size(75, 23);
        this.acceptBtn.TabIndex = 7;
        this.acceptBtn.Text = "Accept";
        this.toolTip1.SetToolTip(this.acceptBtn, "Accept configuration for next FTP scan");
        this.acceptBtn.UseVisualStyleBackColor = true;
        this.acceptBtn.Click += new System.EventHandler(this.acceptBtn_Click);
        // 
        // table
        // 
        this.table.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
        | System.Windows.Forms.AnchorStyles.Right)));
        this.table.BackColor = System.Drawing.Color.Transparent;
        this.table.ColumnCount = 2;
        this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.table.Controls.Add(this.label6, 0, 5);
        this.table.Controls.Add(this.securityCombo, 1, 5);
        this.table.Controls.Add(this.directoryTx, 1, 4);
        this.table.Controls.Add(this.label4, 0, 4);
        this.table.Controls.Add(this.passwordTx, 1, 3);
        this.table.Controls.Add(this.label3, 0, 3);
        this.table.Controls.Add(this.userTx, 1, 2);
        this.table.Controls.Add(this.label2, 0, 2);
        this.table.Controls.Add(this.label1, 0, 1);
        this.table.Controls.Add(this.serverTx, 1, 1);
        this.table.Controls.Add(this.label5, 0, 0);
        this.table.Controls.Add(this.nameTx, 1, 0);
        this.table.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.table.ForeColor = System.Drawing.Color.White;
        this.table.Location = new System.Drawing.Point(13, 60);
        this.table.Name = "table";
        this.table.RowCount = 6;
        this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.table.Size = new System.Drawing.Size(452, 180);
        this.table.TabIndex = 3;
        // 
        // directoryTx
        // 
        this.directoryTx.Dock = System.Windows.Forms.DockStyle.Fill;
        this.directoryTx.Location = new System.Drawing.Point(229, 123);
        this.directoryTx.Name = "directoryTx";
        this.directoryTx.Size = new System.Drawing.Size(220, 22);
        this.directoryTx.TabIndex = 5;
        // 
        // label4
        // 
        this.label4.AutoSize = true;
        this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
        this.label4.Location = new System.Drawing.Point(3, 120);
        this.label4.Name = "label4";
        this.label4.Size = new System.Drawing.Size(220, 30);
        this.label4.TabIndex = 6;
        this.label4.Text = "Directory:";
        this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // passwordTx
        // 
        this.passwordTx.Dock = System.Windows.Forms.DockStyle.Fill;
        this.passwordTx.Location = new System.Drawing.Point(229, 93);
        this.passwordTx.Name = "passwordTx";
        this.passwordTx.Size = new System.Drawing.Size(220, 22);
        this.passwordTx.TabIndex = 4;
        this.passwordTx.UseSystemPasswordChar = true;
        // 
        // label3
        // 
        this.label3.AutoSize = true;
        this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
        this.label3.Location = new System.Drawing.Point(3, 90);
        this.label3.Name = "label3";
        this.label3.Size = new System.Drawing.Size(220, 30);
        this.label3.TabIndex = 4;
        this.label3.Text = "Password:";
        this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // userTx
        // 
        this.userTx.Dock = System.Windows.Forms.DockStyle.Fill;
        this.userTx.Location = new System.Drawing.Point(229, 63);
        this.userTx.Name = "userTx";
        this.userTx.Size = new System.Drawing.Size(220, 22);
        this.userTx.TabIndex = 3;
        // 
        // label2
        // 
        this.label2.AutoSize = true;
        this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
        this.label2.Location = new System.Drawing.Point(3, 60);
        this.label2.Name = "label2";
        this.label2.Size = new System.Drawing.Size(220, 30);
        this.label2.TabIndex = 2;
        this.label2.Text = "User:";
        this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.label1.Location = new System.Drawing.Point(3, 30);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(220, 30);
        this.label1.TabIndex = 0;
        this.label1.Text = "Server (name or ip):";
        this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // serverTx
        // 
        this.serverTx.Dock = System.Windows.Forms.DockStyle.Fill;
        this.serverTx.Location = new System.Drawing.Point(229, 33);
        this.serverTx.Name = "serverTx";
        this.serverTx.Size = new System.Drawing.Size(220, 22);
        this.serverTx.TabIndex = 2;
        // 
        // label6
        // 
        this.label6.AutoSize = true;
        this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
        this.label6.Name = "label6";
        this.label6.TabIndex = 9;
        this.label6.Text = "Security:";
        this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // securityCombo
        // 
        this.securityCombo.Dock = System.Windows.Forms.DockStyle.Fill;
        this.securityCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.securityCombo.Name = "securityCombo";
        this.securityCombo.TabIndex = 6;
        // 
        // label5
        // 
        this.label5.AutoSize = true;
        this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
        this.label5.Location = new System.Drawing.Point(3, 0);
        this.label5.Name = "label5";
        this.label5.Size = new System.Drawing.Size(220, 30);
        this.label5.TabIndex = 8;
        this.label5.Text = "Name:";
        this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // nameTx
        // 
        this.nameTx.Dock = System.Windows.Forms.DockStyle.Fill;
        this.nameTx.Location = new System.Drawing.Point(229, 3);
        this.nameTx.Name = "nameTx";
        this.nameTx.Size = new System.Drawing.Size(220, 22);
        this.nameTx.TabIndex = 1;
        // 
        // ftpCombo
        // 
        this.ftpCombo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
        | System.Windows.Forms.AnchorStyles.Right)));
        this.ftpCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.ftpCombo.FormattingEnabled = true;
        this.ftpCombo.Location = new System.Drawing.Point(12, 33);
        this.ftpCombo.Name = "ftpCombo";
        this.ftpCombo.Size = new System.Drawing.Size(453, 21);
        this.ftpCombo.TabIndex = 10;
        this.ftpCombo.SelectedIndexChanged += new System.EventHandler(this.ftpCombo_SelectedIndexChanged);
        // 
        // addBtn
        // 
        this.addBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.addBtn.Location = new System.Drawing.Point(12, 267);
        this.addBtn.Name = "addBtn";
        this.addBtn.Size = new System.Drawing.Size(75, 23);
        this.addBtn.TabIndex = 6;
        this.addBtn.Text = "Add";
        this.toolTip1.SetToolTip(this.addBtn, "Add or Update Server configuration");
        this.addBtn.UseVisualStyleBackColor = true;
        this.addBtn.Click += new System.EventHandler(this.addBtn_Click);
        // 
        // delBtn
        // 
        this.delBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.delBtn.Location = new System.Drawing.Point(93, 267);
        this.delBtn.Name = "delBtn";
        this.delBtn.Size = new System.Drawing.Size(75, 23);
        this.delBtn.TabIndex = 9;
        this.delBtn.Text = "Delete";
        this.toolTip1.SetToolTip(this.delBtn, "Delete current Server configuration");
        this.delBtn.UseVisualStyleBackColor = true;
        this.delBtn.Click += new System.EventHandler(this.delBtn_Click);
        // 
        // titleBg
        // 
        this.titleBg.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
        | System.Windows.Forms.AnchorStyles.Right)));
        this.titleBg.BackColor = System.Drawing.Color.Transparent;
        this.titleBg.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.titleBg.ForeColor = System.Drawing.Color.White;
        this.titleBg.Location = new System.Drawing.Point(1, 121);
        this.titleBg.Name = "titleBg";
        this.titleBg.Size = new System.Drawing.Size(475, 31);
        this.titleBg.TabIndex = 7;
        this.titleBg.Text = "FTP Configuration";
        this.titleBg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // FtpDlg
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(92)))), ((int)(((byte)(143)))));
        this.BackgroundImage = global::WebCleanerNS.Properties.Resources.earthBanner;
        this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        this.ClientSize = new System.Drawing.Size(477, 302);
        this.AcceptButton = this.acceptBtn;
        this.CancelButton = this.cancelBtn;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Controls.Add(this.delBtn);
        this.Controls.Add(this.addBtn);
        this.Controls.Add(this.ftpCombo);
        this.Controls.Add(this.table);
        this.Controls.Add(this.acceptBtn);
        this.Controls.Add(this.cancelBtn);
        this.Controls.Add(this.title);
        this.Controls.Add(this.titleBg);
        this.Name = "FtpDlg";
        this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
        this.Text = "FtpDlg";
        this.table.ResumeLayout(false);
        this.table.PerformLayout();
        this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Label title;
    private System.Windows.Forms.Button cancelBtn;
    private System.Windows.Forms.Button acceptBtn;
    private System.Windows.Forms.TableLayoutPanel table;
    private System.Windows.Forms.TextBox directoryTx;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.TextBox passwordTx;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.TextBox userTx;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.TextBox serverTx;
    private System.Windows.Forms.TextBox nameTx;
    private System.Windows.Forms.ToolTip toolTip1;
    private System.Windows.Forms.ComboBox ftpCombo;
    private System.Windows.Forms.Button addBtn;
    private System.Windows.Forms.Button delBtn;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.ComboBox securityCombo;
    private System.Windows.Forms.Label titleBg;
}
