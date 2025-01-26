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
    /// Display file inventory comparison
    /// 
    /// Author: Dennis Lang - 2011
    /// https://landenlabs.com/
    /// </summary>
    public partial class CompareDlg : Form
    {
        public class CompareItem
        {
            public ListView webList;
            public ListView ftpList;
            public ListView localList;

            public enum ColName { ePath=0, eName, eSize, eDate, eLast };
            public bool[] columns = new bool[] { true, false, true, true };
        };

        CompareItem compareItem;
        public class ColSpec
        {
            public string name;
            public int width;
        };
        Dictionary<CompareItem.ColName, ColSpec> colSpecStr;
        int numColumns;
        int numSources;

        public CompareDlg(CompareItem cmpItem)
        {
            this.compareItem = cmpItem;
            InitializeComponent();

            InitData();
            UpdateReport();
        }

        private void closeBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void InitData()
        {
            colSpecStr = new Dictionary<CompareItem.ColName, ColSpec>();

            colSpecStr.Add(CompareItem.ColName.ePath, new ColSpec() { name = "Path", width = 50 });
            colSpecStr.Add(CompareItem.ColName.eName, new ColSpec() { name = "Name", width = 50 });
            colSpecStr.Add(CompareItem.ColName.eSize, new ColSpec() { name = "Size", width = 50 });
            colSpecStr.Add(CompareItem.ColName.eDate, new ColSpec() { name = "Date", width = 50 });
        }

        private void UpdateReport()
        {
            this.sumListView.Items.Clear();
            ListViewItem lvItem;

            if (this.compareItem.webList != null && this.compareItem.webList.Items.Count != 0)
            {
                lvItem = this.sumListView.Items.Add("WEB");
                lvItem.SubItems.Add("");
                lvItem.SubItems.Add(this.compareItem.webList.Items.Count.ToString("#,##0"));
            }

            if (this.compareItem.ftpList != null && this.compareItem.ftpList.Items.Count != 0)
            {
                lvItem = this.sumListView.Items.Add("FTP");
                lvItem.SubItems.Add("");
                lvItem.SubItems.Add(this.compareItem.ftpList.Items.Count.ToString("#,##0"));
            }

            if (this.compareItem.localList != null && this.compareItem.localList.Items.Count != 0)
            {
                lvItem = this.sumListView.Items.Add("Local");
                lvItem.SubItems.Add("");
                lvItem.SubItems.Add(this.compareItem.localList.Items.Count.ToString("#,##0"));
            }

            this.numSources = 0;
            bool[] sources = new bool[3] { webBtn.Checked, ftpBtn.Checked, localBtn.Checked };
            int[] offsets = new int[3];

            int offset = 0;
            for (int srcIdx = 0; srcIdx != 3; srcIdx++)
            {
                offsets[srcIdx] = offset;
                if (sources[srcIdx])
                {
                    this.numSources++;
                    offset++;
                }
            }

            this.listView.BeginUpdate();
            this.listView.Columns.Clear();
            this.listView.Items.Clear();
            this.numColumns = 0;

            for (CompareItem.ColName colName = CompareItem.ColName.ePath; colName != CompareItem.ColName.eLast; colName++ )
            {
                if (this.compareItem.columns[(int)colName])
                {
                    this.numColumns++;
                    foreach (bool srcOn in sources)
                    {
                        if (srcOn)
                        {
                            ColumnHeader colHeader = new ColumnHeader();
                            colHeader.Text = colSpecStr[colName].name;
                            colHeader.Width = colSpecStr[colName].width;

                            this.listView.Columns.Add(colHeader);
                        }
                    }
                }
            }

            if (webBtn.Checked)
                AddWebList(offsets[0]);
            if (ftpBtn.Checked)
                AddFtpList(offsets[1]);
            if (localBtn.Checked)
                AddLocalList(offsets[2]);

            this.listView.EndUpdate();
            // this.listView.Refresh();
        }

        private ListViewItem FindItem(string key)
        {
            ListViewItem mstItem = this.listView.Items.Add(""); 
            while (mstItem.SubItems.Count != this.numColumns * this.numSources)
                mstItem.SubItems.Add(string.Empty);
            return mstItem;
        }

        private void AddWebList(int offset)
        {
            bool showSize = this.compareItem.columns[(int)CompareItem.ColName.eSize];
            bool showDate = this.compareItem.columns[(int)CompareItem.ColName.eDate];

            // 0 = page
            // 1 = link
            // 2 = path
            // 3 = ext
            // 4 = Zone
            // 5 = local
            // 6 = extra
            // 7 = alt
            // 8 = width
            // 9 = height
            // 10 = status
            // 11 = size
            // 12 = date
            // 
            foreach (ListViewItem listVw in this.compareItem.webList.Items)
            {
                if (listVw.SubItems.Count > 2)
                {
                    ListViewItem mstItem = FindItem(listVw.SubItems[0].Text);

                    mstItem.SubItems[offset].Text = listVw.SubItems[2].Text;

                    int col = 1;
                    if (listVw.SubItems.Count > 11 && showSize)
                    {
                        mstItem.SubItems[1 * this.numSources + offset].Text = listVw.SubItems[11].Text;
                        col++;
                    }
                    if (listVw.SubItems.Count > 12 && showDate)
                        mstItem.SubItems[col * this.numSources + offset].Text = listVw.SubItems[12].Text;
                }
            }
        }

        private void AddFtpList(int offset)
        {
            bool showSize = this.compareItem.columns[(int)CompareItem.ColName.eSize];
            bool showDate = this.compareItem.columns[(int)CompareItem.ColName.eDate];

            foreach (ListViewItem listVw in this.compareItem.ftpList.Items)
            {
                ListViewItem mstItem = FindItem(listVw.SubItems[0].Text);

                mstItem.SubItems[offset].Text = listVw.SubItems[0].Text;    // path
                int col = 1;
                if (showSize)
                {
                    mstItem.SubItems[1 * this.numSources + offset].Text = listVw.SubItems[3].Text;
                    col++;
                }
                if (showDate)
                    mstItem.SubItems[col * this.numSources + offset].Text = listVw.SubItems[4].Text;
            }
        }

        private void AddLocalList(int offset)
        {
            bool showSize = this.compareItem.columns[(int)CompareItem.ColName.eSize];
            bool showDate = this.compareItem.columns[(int)CompareItem.ColName.eDate];

            foreach (ListViewItem listVw in this.compareItem.localList.Items)
            {
                ListViewItem mstItem = FindItem(listVw.SubItems[0].Text);

                mstItem.SubItems[offset].Text = listVw.SubItems[0].Text;    // path
                int col = 1;
                if (showSize)
                {
                    mstItem.SubItems[1 * this.numSources + offset].Text = listVw.SubItems[3].Text;
                    col++;
                }
                if (showDate)
                    mstItem.SubItems[col * this.numSources + offset].Text = listVw.SubItems[4].Text;
            }
        }

        private void webBtn_Click(object sender, EventArgs e)
        {
            webBtn.Image = webBtn.Checked ? 
                global::WebCleanerNS.Properties.Resources.onBlue :
                global::WebCleanerNS.Properties.Resources.off;

            UpdateReport();
        }

        private void ftpBtn_Click(object sender, EventArgs e)
        {
            ftpBtn.Image = ftpBtn.Checked ?
                global::WebCleanerNS.Properties.Resources.onPink :
                global::WebCleanerNS.Properties.Resources.off;
            UpdateReport();
        }

        private void localBtn_Click(object sender, EventArgs e)
        {
            localBtn.Image = localBtn.Checked ?
                global::WebCleanerNS.Properties.Resources.onGreen :
                global::WebCleanerNS.Properties.Resources.off;
            UpdateReport();
        }

        private void pathBtn_Click(object sender, EventArgs e)
        {
            pathBtn.Image = pathBtn.Checked ?
                global::WebCleanerNS.Properties.Resources.on :
                global::WebCleanerNS.Properties.Resources.off;
            this.compareItem.columns[(int)CompareItem.ColName.ePath] = pathBtn.Checked;
            UpdateReport();
        }

        private void nameBtn_Click(object sender, EventArgs e)
        {
            nameBtn.Image = nameBtn.Checked ?
               global::WebCleanerNS.Properties.Resources.on :
               global::WebCleanerNS.Properties.Resources.off;
            this.compareItem.columns[(int)CompareItem.ColName.eName] = nameBtn.Checked;
            UpdateReport();
        }

        private void sizeBtn_Click(object sender, EventArgs e)
        {
            sizeBtn.Image = sizeBtn.Checked ?
               global::WebCleanerNS.Properties.Resources.on :
               global::WebCleanerNS.Properties.Resources.off;
            this.compareItem.columns[(int)CompareItem.ColName.eSize] = sizeBtn.Checked;
            UpdateReport();
        }

        private void dateBtn_Click(object sender, EventArgs e)
        {
            dateBtn.Image = dateBtn.Checked ?
               global::WebCleanerNS.Properties.Resources.on :
               global::WebCleanerNS.Properties.Resources.off;
            this.compareItem.columns[(int)CompareItem.ColName.eDate] = dateBtn.Checked;
            UpdateReport();
        }
    }
}
