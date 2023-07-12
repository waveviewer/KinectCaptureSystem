using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace VR3DConsole
{
    public partial class BackupForm : Form
    {
        CaptureInfo captureInfo;
        public BackupForm(CaptureInfo captureInfo)
        {
            InitializeComponent();
            this.captureInfo = captureInfo;
        }

        private void buttonCancle_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BackupForm_Load(object sender, EventArgs e)
        {
            captureInfo.BackupFiles.Clear();
            captureInfo.DeleteFiles.Clear();
            comboBoxRows.Items.Clear();
            string[] rowdirs = Directory.GetDirectories(captureInfo.BasePath);
            if (rowdirs.Length > 0)
            {
                for (int i = 0; i < rowdirs.Length; i++)
                {
                    string dname = rowdirs[i].Substring(rowdirs[i].LastIndexOf('\\') + 1);
                    comboBoxRows.Items.Add(dname);
                }
            }

            if (!string.IsNullOrEmpty(captureInfo.datestring))
            {
                for (int i = 0; i < comboBoxRows.Items.Count; i++)
                {
                    if (comboBoxRows.Items[i].ToString() == captureInfo.datestring)
                    {
                        comboBoxRows.SelectedIndex = i;
                    }
                }
            }
        }

        private void comboBoxRows_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            string rowdir = captureInfo.BasePath + "\\" + comboBoxRows.Text;
            if (Directory.Exists(rowdir))
            {
                listViewProjects.Items.Clear();
                string[] projectdirs = Directory.GetDirectories(rowdir);
                if (projectdirs.Length > 0)
                {
                    for (int i = 0; i < projectdirs.Length; i++)
                    {
                        string[] item = new string[2];
                        item[0] = (i + 1).ToString();
                        item[1] = projectdirs[i].Substring(projectdirs[i].LastIndexOf('\\') + 1);
                        listViewProjects.Items.Add(new ListViewItem(item));
                        listViewProjects.Items[listViewProjects.Items.Count - 1].Checked = true;
                    }
                }
            }
        }

        private void buttonBackup_Click(object sender, EventArgs e)
        {
            captureInfo.BackupFiles.Clear();
            captureInfo.DeleteFiles.Clear();
            captureInfo.TransMode = checkBoxRawCopyMode.Checked;
            foreach (ListViewItem lvi in listViewProjects.Items)
            {
                if (lvi.Checked)
                {
                    captureInfo.BackupFiles.Add(string.Format("{0}\\{1}", comboBoxRows.Text, lvi.SubItems[1].Text));
                }
            }
            captureInfo.isBackup = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            captureInfo.BackupFiles.Clear();
            captureInfo.DeleteFiles.Clear();
            foreach (ListViewItem lvi in listViewProjects.Items)
            {
                if (lvi.Checked)
                {
                    captureInfo.DeleteFiles.Add(string.Format("{0}\\{1}", comboBoxRows.Text, lvi.SubItems[1].Text));
                }
            }
            captureInfo.isBackup = false;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonChooseAll_Click(object sender, EventArgs e)
        {
            if (listViewProjects.Items.Count > 0)
            {
                for (int i = 0; i < listViewProjects.Items.Count; i++)
                {
                    listViewProjects.Items[i].Checked = true;
                }
            }
        }

        private void buttonChooseNone_Click(object sender, EventArgs e)
        {
            if (listViewProjects.Items.Count > 0)
            {
                for (int i = 0; i < listViewProjects.Items.Count; i++)
                {
                    listViewProjects.Items[i].Checked = false;
                }
            }
        }
    }
}
