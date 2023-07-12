using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.IO;

namespace KinectDataCapture
{
    /// <summary>
    /// TransWindow.xaml 的交互逻辑
    /// </summary>
    public partial class TransWindow : Window
    {
        internal Infomation captureinfo;
        internal TransWindow(Infomation captureinfo)
        {
            InitializeComponent();
            this.captureinfo = captureinfo;
            if (Directory.Exists(captureinfo.BasePath1))
            {
                string[] datedirs = Directory.GetDirectories(captureinfo.BasePath1);
                foreach (string datedir in datedirs)
                {
                    string datename = datedir.Substring(datedir.LastIndexOf('\\') + 1);
                    if (!cbRows.Items.Contains(datename))
                    {
                        cbRows.Items.Add(datename);
                    }
                }
            }
            if (Directory.Exists(captureinfo.BasePath2) && captureinfo.BasePath2 != captureinfo.BasePath1)
            {
                string[] datedirs = Directory.GetDirectories(captureinfo.BasePath2);
                foreach (string datedir in datedirs)
                {
                    string datename = datedir.Substring(datedir.LastIndexOf('\\') + 1);
                    if (!cbRows.Items.Contains(datename))
                    {
                        cbRows.Items.Add(datename);
                    }
                }
            }

            if (cbRows.Items.Count > 0) cbRows.SelectedIndex = cbRows.Items.Count - 1;
        }

        private void cbxxxx_Clicked(object sender, RoutedEventArgs e)
        {

        }

        private void cbRows_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            captureinfo.projectInfos.Clear();
            string datestr = string.Empty;
            if (!string.IsNullOrEmpty(cbRows.Items[cbRows.SelectedIndex].ToString()))
            {
                datestr = cbRows.Items[cbRows.SelectedIndex].ToString();
                string datepath1 = captureinfo.BasePath1 + "\\" + cbRows.Items[cbRows.SelectedIndex].ToString();
                string datepath2 = captureinfo.BasePath2 + "\\" + cbRows.Items[cbRows.SelectedIndex].ToString();
                //List<string> projectdirs = new List<string>();
                if (Directory.Exists(datepath1))
                {
                    string[] projectdirs1 = Directory.GetDirectories(datepath1);
                    foreach (string projectdir in projectdirs1)
                    {
                        //if (!projectdirs.Contains(projectdir))
                        //    projectdirs.Add(projectdir);
                        string projectname = projectdir.Substring(projectdir.LastIndexOf('\\') + 1);
                        string[] camdirs = Directory.GetDirectories(projectdir);
                        int colornum = 0, depthnum = 0;
                        foreach (string camdir in camdirs)
                        {
                            string colordir = camdir + "\\Color";
                            string depthdir = camdir + "\\Depth";

                            if (Directory.Exists(colordir))
                            {
                                string[] files = Directory.GetFiles(colordir);
                                foreach (string file in files)
                                {
                                    if (System.IO.Path.GetExtension(file).ToLower().Equals(".raw"))
                                    {
                                        colornum++;
                                    }
                                }
                            }
                            if (Directory.Exists(depthdir))
                            {
                                string[] files = Directory.GetFiles(depthdir);
                                foreach (string file in files)
                                {
                                    if (System.IO.Path.GetExtension(file).ToLower().Equals(".raw"))
                                    {
                                        depthnum++;
                                    }
                                }
                            }
                        }
                        captureinfo.projectInfos.Add(new ProjectInfos(true, projectname, colornum.ToString(), depthnum.ToString(), datestr));
                    }
                }
                if (Directory.Exists(datepath2) && datepath2 != datepath1)
                {
                    string[] projectdirs2 = Directory.GetDirectories(datepath2);
                    foreach (string projectdir in projectdirs2)
                    {
                        //if (!projectdirs.Contains(projectdir))
                        //    projectdirs.Add(projectdir);
                        string projectname = projectdir.Substring(projectdir.LastIndexOf('\\') + 1);
                        string[] camdirs = Directory.GetDirectories(projectdir);
                        int colornum = 0, depthnum = 0;
                        foreach (string camdir in camdirs)
                        {
                            string colordir = camdir + "\\Color";
                            string depthdir = camdir + "\\Depth";

                            if (Directory.Exists(colordir))
                            {
                                string[] files = Directory.GetFiles(colordir);
                                foreach (string file in files)
                                {
                                    if (System.IO.Path.GetExtension(file).ToLower().Equals(".raw"))
                                    {
                                        colornum++;
                                    }
                                }
                            }
                            if (Directory.Exists(depthdir))
                            {
                                string[] files = Directory.GetFiles(depthdir);
                                foreach (string file in files)
                                {
                                    if (System.IO.Path.GetExtension(file).ToLower().Equals(".raw"))
                                    {
                                        depthnum++;
                                    }
                                }
                            }
                        }
                        bool result = false;
                        foreach (ProjectInfos projectinfo in captureinfo.projectInfos)
                        {
                            if (projectinfo.ProjectName == projectname)
                            {
                                int colorint = Convert.ToInt32(projectinfo.ColorNum);
                                colorint += colornum;

                                int depthint = Convert.ToInt32(projectinfo.DepthNum);
                                depthint += depthnum;

                                projectinfo.ColorNum = colorint.ToString();
                                projectinfo.DepthNum = depthint.ToString();
                                result = true;
                            }
                        }

                        if (!result)
                        {
                            captureinfo.projectInfos.Add(new ProjectInfos(true, projectname, colornum.ToString(), depthnum.ToString(), datestr));
                        }
                    }
                }
                ListviewProjects.ItemsSource = captureinfo.projectInfos;
            }
            
        }

        private void buttonCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void buttonOK_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }
    }
}
