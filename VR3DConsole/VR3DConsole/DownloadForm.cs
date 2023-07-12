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
using System.Threading;

namespace VR3DConsole
{
    public partial class DownloadForm : Form
    {
        CaptureInfo captureinfo;
        string photopath;
        Dictionary<string, List<string>> sourcefiles = new Dictionary<string, List<string>>();
        List<string> sourcedirectories = new List<string>();
        List<string> capturenums = new List<string>();
        double totalphotonums = 0;
        double downloadednums = 0;
        bool timerflag = true;
        bool filesisfull = false;
        public DownloadForm(CaptureInfo captureinfo)
        {
            InitializeComponent();
            this.captureinfo = captureinfo;
            photopath = captureinfo.PicFolderPath;
            if (!Directory.Exists(photopath))
            {
                Directory.CreateDirectory(photopath);
            }
        }

        private void Init()
        {
            sourcefiles.Clear();
            sourcedirectories.Clear();
            capturenums.Clear();
            listView1.Items.Clear();
            totalphotonums = 0;
            downloadednums = 0;
            foreach (User u in captureinfo.TerminalUsers)
            {
                sourcedirectories.Add("\\\\" + u.PCName + "\\Picture\\" + captureinfo.datestring + "\\" + captureinfo.ProjectName);
                //MessageBox.Show(u.PCName);
            }
            string[] sourcesubdires0 = Directory.GetDirectories(sourcedirectories[0]);
            foreach (string s in sourcesubdires0)
            {
                try
                {
                    if (Directory.GetFiles(s).Length > 0)
                    {
                        capturenums.Add(GetdirName(s));
                        sourcefiles.Add(capturenums[capturenums.Count - 1], new List<string>());
                    }
                }
                catch { }
            }

            foreach (string s in sourcedirectories)
            {
                try
                {
                    string[] sourcesubdires = Directory.GetDirectories(s);
                    foreach (string st in sourcesubdires)
                    {
                        try
                        {
                            if (Directory.GetFiles(st).Length > 0)
                                foreach (string str in capturenums)
                                {
                                    if (GetdirName(st) == str)
                                    {
                                        string[] singlefiles = Directory.GetFiles(st);
                                        foreach (string stri in singlefiles)
                                        {
                                            sourcefiles[str].Add(stri);
                                        }
                                    }
                                }
                        }
                        catch { }
                    }
                }
                catch { }
            }

            foreach (string s in capturenums)
            {
                ListViewItem lvi = new ListViewItem(s);
                lvi.SubItems.Add(sourcefiles[s].Count.ToString());
                listView1.Items.Add(lvi);
                totalphotonums += sourcefiles[s].Count;
            }
        }

        private string GetdirName(string path)
        {
            DirectoryInfo di = new DirectoryInfo(path);
            return di.Name;
        }

        private void Downloadall()
        {
            foreach (string s in capturenums)
            {
                string numphotopath = photopath + "\\" + s;
                if (!Directory.Exists(numphotopath))
                {
                    Directory.CreateDirectory(numphotopath);
                }
                foreach (string st in sourcefiles[s])
                {
                    File.Copy(st, numphotopath + "\\" + Path.GetFileName(st));
                    downloadednums++;
                    double pvalue = (downloadednums / totalphotonums) * 100;
                    Updateprogressbar((int)pvalue);
                }
            }
        }

        private void DownloadOne(object target)
        {
            string sourcedir = (string)target;
            try
            {
                string[] dirs = Directory.GetDirectories(sourcedir);
                foreach (string d in dirs)
                {
                    string dname = GetdirName(d);
                    string numphotopath = photopath + "\\" + dname;
                    if (!Directory.Exists(numphotopath))
                    {
                        Directory.CreateDirectory(numphotopath);
                    }
                    string[] files = Directory.GetFiles(d);
                    foreach (string f in files)
                    {
                        try
                        {
                            File.Copy(f, numphotopath + "\\" + Path.GetFileName(f));
                            downloadednums++;
                            double pvalue = (downloadednums / totalphotonums) * 100;
                            Updateprogressbar((int)pvalue);
                        }
                        catch { }
                    }
                }
            }
            catch { }
        }

        void Updateprogressbar(int value)
        {
            progressBar1.BeginInvoke((Action)delegate 
            {
                if (value > progressBar1.Maximum || value < progressBar1.Minimum)
                    progressBar1.Value = 0;
                else
                    progressBar1.Value = value;
            });
            

        }

        private void backgroundWorkerDownload_DoWork(object sender, DoWorkEventArgs e)
        {
            Downloadall();
        }

        private void DownloadForm_Load(object sender, EventArgs e)
        {
            timerInitialize.Start();
        }

        private void timerInitialize_Tick(object sender, EventArgs e)
        {
            if (timerflag)
            {
                timerInitialize.Interval = 1500;
                if (captureinfo.CaptureFull)
                {
                    Init();
                    timerflag = false;
                    foreach (string s in capturenums)
                    {
                        if (sourcefiles[s].Count != captureinfo.CameraNum)
                        {
                            timerflag = true;
                            break;
                        }
                    }
                }
                else
                {
                    Init();
                    timerflag = false;
                    timerInitialize.Interval = 1;
                }
            }
            else
            {
                filesisfull = true;
                timerInitialize.Stop();
                buttonDownload.PerformClick();
            }
        }

        private void buttonDownload_Click(object sender, EventArgs e)
        {
            if (filesisfull)
            {
                //buttonDownload.Enabled = false;
                //backgroundWorkerDownload.RunWorkerAsync();
                foreach(string sds in sourcedirectories)
                {
                    ParameterizedThreadStart ParStart = new ParameterizedThreadStart(DownloadOne);
                    Thread myThread = new Thread(ParStart);
                    myThread.IsBackground = true;
                    myThread.Start((object)sds);
                }
            }
            else
            {
                if(MessageBox.Show("文件似乎不全，一定要下载吗?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    if (timerInitialize.Enabled) timerInitialize.Stop();
                    //buttonDownload.Enabled = false;
                    //backgroundWorkerDownload.RunWorkerAsync();
                    foreach (string sds in sourcedirectories)
                    {
                        ParameterizedThreadStart ParStart = new ParameterizedThreadStart(DownloadOne);
                        Thread myThread = new Thread(ParStart);
                        myThread.IsBackground = true;
                        myThread.Start((object)sds);
                    }
                }
            }
            timerCheck.Start();
            buttonDownload.Enabled = false;
        }

        private void backgroundWorkerDownload_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void timerCheck_Tick(object sender, EventArgs e)
        {            
            int num = 0;
            string[] dirs = Directory.GetDirectories(captureinfo.PicFolderPath);
            if (dirs.Length > 0)
            {
                foreach (string d in dirs)
                {
                    string[] files = Directory.GetFiles(d);
                    if (files.Length > 0)
                    {
                        foreach (string f in files)
                        {
                            if (Path.GetExtension(f).ToUpper() == ".CR2" || Path.GetExtension(f) == ".CR3" || Path.GetExtension(f) == ".JPG")
                            {
                                num++;
                            }
                        }
                    }
                }
            }

            if (downloadednums >= totalphotonums || num == totalphotonums)
            {
                timerCheck.Stop();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void DownloadForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
    }


}
