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

namespace KinectDataCapture
{
    /// <summary>
    /// NewWindow.xaml 的交互逻辑
    /// </summary>
    public partial class NewWindow : Window
    {
        Infomation captureinfo;
        internal NewWindow(Infomation captureinfo)
        {
            InitializeComponent();
            string datestring = DateTime.Now.ToString("yyyyMMdd");
            this.captureinfo = captureinfo;
            labelBasepath1.Content = captureinfo.BasePath1 + "\\" + datestring;
            labelBasepath2.Content = captureinfo.BasePath2 + "\\" + datestring;
            textboxProjectName.Text = string.Format("Data_{0}", DateTime.Now.ToString("yyyyMMdd_HHmmss"));
        }

        private void buttonCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void buttonOK_Click(object sender, RoutedEventArgs e)
        {
            captureinfo.ProjectName = textboxProjectName.Text;
            captureinfo.ProjectPath1 = labelBasepath1.Content + "\\" + captureinfo.ProjectName;
            captureinfo.ProjectPath2 = labelBasepath2.Content + "\\" + captureinfo.ProjectName;
            this.DialogResult = true;
            this.Close();
        }
    }
}
