using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WebCleanerNS
{
    /// <summary>
    /// FTP configuration.
    /// 
    /// Author: Dennis Lang - 2011
    /// https://landenlabs.com/
    /// </summary>
    public partial class FtpDlg : Form
    {
        public FtpDlg()
        {
            InitializeComponent();
            this.titleBg.Parent = this.title;
            this.titleBg.Location = new Point(2, 2);
            this.Text = "FTP Cfg " + MainForm.ProductNameAndVersion();
        }

        public class FtpCfg
        {
            public string nameId;
            public string server;
            public string user;
            public string password;
            public string directory;

            public string[]  ToArray()
            {
                return new string[] { nameId, server, user, password, directory};
            }

        };

        List<FtpCfg> cfgList = new List<FtpCfg>();

        public List<FtpCfg> ConfigurationList
        {
            set { this.cfgList = value; UpdateCombo(); }
            get { return this.cfgList; }
        }

        private void UpdateCombo()
        {
            this.ftpCombo.Items.Clear();
            foreach (FtpCfg ftpCfg in this.cfgList)
            {
                if (!this.ftpCombo.Items.Contains(ftpCfg.nameId))
                    this.ftpCombo.Items.Add(ftpCfg.nameId);
            }
            if (this.ftpCombo.Items.Count != 0)
                this.ftpCombo.SelectedIndex = 0;
        }

        public string NameId
        {
            set { this.nameTx.Text = value; this.ftpCombo.Text = value; }
            get { return this.nameTx.Text; }
        }
        public string Server
        {
            set { this.serverTx.Text = value; }
            get { return this.serverTx.Text; }
        }
        public string User
        {
            set { this.userTx.Text = value; }
            get { return this.userTx.Text; }
        }
        public string Password
        {
            set { this.passwordTx.Text = value; }
            get { return this.passwordTx.Text; }
        }
        public string Directory
        {
            set { this.directoryTx.Text = value; }
            get { return this.directoryTx.Text; }
        }

        public FtpCfg Cfg
        {
            set
            {
                NameId = value.nameId;
                Server = value.server;
                User = value.user;
                Password = value.password;
                Directory = value.directory;
            }

            get
            {
                return new FtpCfg() { nameId = NameId, server = Server, user = User, password = Password };
            }
        }

        public FtpCfg CfgFor(string nameId)
        {
            ftpCombo.SelectedIndex = ftpCombo.FindString(nameId);
            return Cfg;
        }

        private void ftpCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
             FtpCfg ftpCfg = cfgList.Find(delegate(FtpCfg fc) { return fc.nameId == ftpCombo.Text; });
             if (ftpCfg != null)
             {
                 Cfg = ftpCfg;
             }
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            FtpCfg ftpCfg = Cfg;
            FtpCfg oldCfg = cfgList.Find(delegate(FtpCfg fc) { return fc.nameId == ftpCfg.nameId; });
            if (oldCfg != null)
                cfgList.Remove(oldCfg);
            cfgList.Insert(0, ftpCfg);
            UpdateCombo();
        }

        private void delBtn_Click(object sender, EventArgs e)
        {
            FtpCfg oldCfg = cfgList.Find(delegate(FtpCfg fc) { return fc.nameId == ftpCombo.Text; });
            if (oldCfg != null)
            {
                cfgList.Remove(oldCfg);
                UpdateCombo();
            }
        }

        private void acceptBtn_Click(object sender, EventArgs e)
        {
            addBtn_Click(sender, e);   
        }
       
    }
}
