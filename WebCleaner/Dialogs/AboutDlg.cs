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
    /// Display version and author information.
    /// 
    /// Author: Dennis Lang - 2011
    /// https://landenlabs.com/
    /// </summary>
    public partial class AboutDlg : Form
    {
        public AboutDlg()
        {
            InitializeComponent();
            this.Text = "About " + MainForm.ProductNameAndVersion();
            productTx.Text = MainForm.ProductNameAndVersion();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(webLink.Text);
        }
    }
}
