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
    public partial class NewForm : Form
    {
        CaptureInfo captureinfo;
        string sbasepath = null;
        //Dictionary<string, int> terminalindexs = new Dictionary<string, int>();
        public NewForm(CaptureInfo captureinfo,string Headstring)
        {
            InitializeComponent();
            this.captureinfo = captureinfo;
            sbasepath = textBoxPath.Text = captureinfo.BasePath;
            textBoxProjectName.Text = string.Format("{0}_{1}", Headstring,DateTime.Now.ToString("yyyyMMddHHmmss"));
            checkBoxCali.Checked = captureinfo.CalibrationMode;
            comboBoxRGB.SelectedIndex = captureinfo.ColorIndex;
            comboBoxDepth.SelectedIndex = captureinfo.DepthIndex;
            //foreach(User u in captureinfo.TerminalUsers)
            //{
            //    string[] item = new string[5];
            //    item[0] = u.UserName;
            //    item[1] = u.PCName;
            //    item[2] = u.UserIPEndPoint.Port.ToString();
            //    item[3] = "未连接";
            //    item[4] = "——";
            //    ListViewItem lvi = new ListViewItem(item);
            //    lvi.UseItemStyleForSubItems = false;
            //    lvi.SubItems[3].BackColor = lvi.SubItems[4].BackColor = Color.Red;
            //    listViewTerminal.Items.Add(lvi);
            //    terminalindexs.Add(u.UserName, listViewTerminal.Items.Count - 1);
            //}
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void buttonChoosePath_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                textBoxPath.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            captureinfo.BasePath = textBoxPath.Text;
            captureinfo.ProjectName = textBoxProjectName.Text;
            captureinfo.Projected = true;
            captureinfo.ColorIndex = comboBoxRGB.SelectedIndex;
            captureinfo.DepthIndex = comboBoxDepth.SelectedIndex;
            string projectpath = captureinfo.BasePath + "\\" + captureinfo.datestring + "\\" + captureinfo.ProjectName;
            if (!Directory.Exists(projectpath))
            {
                Directory.CreateDirectory(projectpath);
            }
            //captureinfo.CaliMode = false;
            //mf.SetFolders();
            DialogResult = DialogResult.OK;
        }

        private void checkBoxCali_CheckedChanged(object sender, EventArgs e)
        {
            captureinfo.CalibrationMode = checkBoxCali.Checked;
            if (captureinfo.CalibrationMode)
            {
                textBoxPath.Text = sbasepath;
                textBoxPath.ReadOnly = true;
                //buttonChoosePath.Enabled = false;
                textBoxProjectName.Text = string.Format("{0}_{1}", "Calibration", DateTime.Now.ToString("yyyyMMddHHmmss"));
            }
            else
            {
                //textBoxPath.Text = sbasepath;
                textBoxPath.ReadOnly = false;
                //buttonChoosePath.Enabled = true;
            }
        }
    }
}
