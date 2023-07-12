using Microsoft.Azure.Kinect.Sensor;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using OpenCvSharp;
using System.Threading;
using System.Net;
using System.Net.Sockets;
using System.Data.SqlTypes;

namespace KinectDataCapture
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : System.Windows.Window
    {
        private List<KinectViewModel> viewModels = new List<KinectViewModel>();
        private List<System.Windows.Controls.Image> images = new List<System.Windows.Controls.Image>();
        Infomation captureinfo = new Infomation();
        Queue<string> transfiles = new Queue<string>();
        Queue<string> transDepthfiles = new Queue<string>();
        bool issub = false;
        string TransExtension = ".png";

        bool isMain = false;
        bool ispreview = false;
        bool isgrabing = false;
        string inipath = System.AppDomain.CurrentDomain.BaseDirectory + "\\config.ini";

        string Terminalname = string.Empty;
        #region UpDownMode
        int localport = 10001;
        string localip;//本地ip地址
        private UdpClient receiveUdpClient;
        private IPEndPoint clientIPEndPoint;
        //IntPtr cameralist;
        //int CameraCount;
        string projectname = "Defalt";
        string Consoleip = "192.168.11.230";//服务器端IP
        //List<string> PicturePaths = new List<string>();
        SendMStoConsole smc;
        SendMStoConsole smcHeart;
        Thread threadReceive;
        string DataPath;
        bool receive = true;
        Log log = new Log(System.AppDomain.CurrentDomain.BaseDirectory + "\\Kinect.log");
        
        #endregion


        public MyCommand PreviewCommand { get; set; }
        public MyCommand PressNewCommand { get; set; }
        public MyCommand PressStartCaptureCommand { get; set; }
        public MyCommand PressExitCommand { get; set; }
        public MyCommand PressCheckNumCommand { get; set; }
        public MyCommand PressFinishProjectCommand { get; set; }
        public MyCommand PressTransCommand { get; set; }

        [DllImport("Kernel32")]
        private static extern int GetPrivateProfileString(string lpAppName, string lpKeyName, string lpDefalt, StringBuilder lpReturnedString, int nSize, string lpFileName);

        private string GetINIString(string lappname, string key, string path)
        {
            StringBuilder temp = new StringBuilder();
            GetPrivateProfileString(lappname, key, "Empty", temp, 255, path);
            return temp.ToString();
        }
        private void SaveRGB(string rawfile, string dstfile, int width, int height, bool isBGRA = true)
        {
            byte[] srcdata = File.ReadAllBytes(rawfile);
            Mat image = new Mat(height, width, MatType.CV_8UC4, srcdata);
            Cv2.ImWrite(dstfile, image);
            image.Dispose();
        }

        private long GetDiskLeft()
        {
            long freespace = 0;
            DriveInfo[] disk = DriveInfo.GetDrives();
            List<DriveInfo> Harddisk = new List<DriveInfo>();
            foreach (DriveInfo di in disk)
            {
                if (di.DriveType == DriveType.Fixed)
                {
                    if (di.TotalSize > 1024l * 1024l * 1024l * 1024l)
                        Harddisk.Add(di);
                }
            }
            if (Harddisk.Count > 0)
            {
                freespace = Harddisk[0].TotalFreeSpace;
                foreach (DriveInfo did in Harddisk)
                {
                    if (did.TotalFreeSpace < freespace)
                    {
                        freespace = did.TotalFreeSpace;
                    }
                }
            }
            //else
            //{
            //    DriveInfo lastdisk = Harddisk[Harddisk.Count - 1];
            //    freespace = lastdisk.TotalFreeSpace;
            //}
            return freespace;
        }

        private void DeleteAll()
        {
            if (Directory.Exists(captureinfo.BasePath1))
            {
                string[] dirs1 = Directory.GetDirectories(captureinfo.BasePath1);
                foreach (string dir in dirs1)
                {
                    try
                    {
                        Directory.Delete(dir, true);
                    }
                    catch(Exception ex) { log.WriteLog(ex.Message); }
                }
            }
            if (Directory.Exists(captureinfo.BasePath2) && captureinfo.BasePath2 != captureinfo.BasePath1)
            {
                string[] dirs2 = Directory.GetDirectories(captureinfo.BasePath2);
                foreach (string dir in dirs2)
                {
                    try
                    {
                        Directory.Delete(dir, true);
                    }
                    catch (Exception ex) { log.WriteLog(ex.Message); }
                }
            }
        }
        private void NewTask(string projectname, string datestring,int colorflag,int depthflag)
        {
            captureinfo.ProjectPath1 = captureinfo.BasePath1 + "\\" + datestring + "\\" + projectname;
            captureinfo.ProjectPath2 = captureinfo.BasePath2 + "\\" + datestring + "\\" + projectname;
            captureinfo.ProjectName = projectname;
            for (int i = 0; i < viewModels.Count; i++)
            {
                if (i < viewModels.Count / 2)
                {
                    viewModels[i].CaptureDir = captureinfo.ProjectPath1 + "\\" + viewModels[i].SN;
                }
                else
                {
                    viewModels[i].CaptureDir = captureinfo.ProjectPath2 + "\\" + viewModels[i].SN;
                }
                if (!Directory.Exists(viewModels[i].CaptureDir)) Directory.CreateDirectory(viewModels[i].CaptureDir);
                switch(colorflag)
                {
                    case 0:
                        viewModels[i].colorResolution = ColorResolution.R720p;
                        break;
                    case 1:
                        viewModels[i].colorResolution = ColorResolution.R1080p;
                        break;
                    case 2:
                        viewModels[i].colorResolution = ColorResolution.R1440p;
                        break;
                    case 3:
                        viewModels[i].colorResolution = ColorResolution.R2160p;
                        break;
                    case 4:
                        viewModels[i].colorResolution = ColorResolution.R1536p;
                        break;
                    case 5:
                        viewModels[i].colorResolution = ColorResolution.R3072p;
                        break;
                }
                switch(depthflag)
                {
                    case 0:
                        viewModels[i].depthMode = DepthMode.WFOV_2x2Binned;
                        break;
                    case 1:
                        viewModels[i].depthMode = DepthMode.NFOV_2x2Binned;
                        break;
                }
                viewModels[i].StartCamera(issub);

            }
            isgrabing = true;
            for (int i = 0; i < viewModels.Count; i++)
            {
                string openstatus = string.Empty;
                string storagestatus = string.Empty;
                if (viewModels[i].m_bIsOpen) openstatus = "已打开";
                else openstatus = "未打开";
                if (viewModels[i].m_bGrabbing) storagestatus = "采集打开";
                else storagestatus = "采集关闭";
                smc.SendMessage(string.Format("CaptureInfo,{0},{1},{2},{3}", Terminalname, viewModels[i].SN, openstatus, storagestatus));
            }
            foreach (KinectViewModel model in viewModels)
            {
                model.StartCapture();
            }
            //this.Dispatcher.Invoke((Action)delegate 
            //{
            //    buttonNew.IsEnabled = false;
            //    buttonPreview.IsEnabled = false;
            //    buttonCapture.IsEnabled = true;
            //    buttonCheckNums.IsEnabled = true;
            //    buttonFinishProject.IsEnabled = true;
            //});           
        }

        void RunNet()
        {
            if (File.Exists(inipath))
            {
                localip = GetINIString("LocalInfo", "TerminalIP", inipath);
                if (localip == "Empty")
                {
                    //获取本机IP（IPv4）
                    IPAddress[] IPList = Dns.GetHostAddresses("");
                    IPAddress LocalIP;
                    foreach (IPAddress ip in IPList)
                    {
                        if (ip.AddressFamily == AddressFamily.InterNetwork)
                        {
                            LocalIP = ip;
                            localip = LocalIP.ToString();
                        }
                    }
                }
            }
            else
            {
                //获取本机IP（IPv4）
                IPAddress[] IPList = Dns.GetHostAddresses("");
                IPAddress LocalIP;
                foreach (IPAddress ip in IPList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        LocalIP = ip;
                        localip = LocalIP.ToString();
                    }
                }
            }


            //ConsoleIPT = new IPEndPoint(IPAddress.Parse(Consoleip), consoleport);
            StartListen();//开始监听
        }

        private void StartListen()
        {
            //将本机IP和端口实例化为本机网络节点
            IPAddress clientIp = IPAddress.Parse(localip);
            clientIPEndPoint = new IPEndPoint(clientIp, localport);
            //开始接收线程
            receiveUdpClient = new UdpClient(clientIPEndPoint);
            //backgroundWorkerListener.RunWorkerAsync();
            threadReceive = new Thread(ThreadListen);
            threadReceive.IsBackground = true;
            threadReceive.Start();
            log.WriteLog(string.Format("主监听线程({0})启动", clientIPEndPoint.ToString()));
        }

        private void ThreadListen()
        {
            IPEndPoint remoteIPEndPoint = new IPEndPoint(IPAddress.Parse(Consoleip), localport);
            while (receive)
            {
                try
                {
                    byte[] receiveBytes = receiveUdpClient.Receive(ref remoteIPEndPoint);
                    string message = Encoding.Unicode.GetString(receiveBytes, 0, receiveBytes.Length);
                    string[] splitString = message.Split(',');
                    log.WriteLog(string.Format("{0}:[{1}]", remoteIPEndPoint, message));
                    //if (splitString[0] != "Heart")
                    //{
                    //    log.WriteLog(string.Format("{0}:[{1}]", remoteIPEndPoint, message));
                    //}
                    switch (splitString[0])
                    {
                        case "shutdown":
                            System.Diagnostics.Process.Start("shutdown", "-s -t 0");
                            break;
                        case "NewTask":
                            //this.Dispatcher.Invoke((Action)delegate {  });
                            int colorflag = 0, depthflag = 0;
                            try
                            {
                                colorflag = Convert.ToInt32(splitString[3]);
                                depthflag = Convert.ToInt32(splitString[4]);
                            }
                            catch { }
                            NewTask(splitString[1], splitString[2], colorflag, depthflag);
                            break;
                        case "StartPreview":
                            this.Dispatcher.Invoke((Action)delegate
                            {
                                foreach (KinectViewModel model in viewModels)
                                {
                                    model.isPreviewing = true;
                                    model.StartPreview();
                                }
                                buttonPreview.Content = "停止预览";
                                ispreview = true;
                            });
                            break;
                        case "StopPreview":
                            this.Dispatcher.Invoke((Action)delegate
                            {
                                foreach (KinectViewModel model in viewModels)
                                {
                                    //model.isPreviewing = false;
                                    model.StopPreview();
                                }
                                //foreach (KinectViewModel model in viewModels)
                                //{
                                //    model.StopCamera();
                                //}
                                buttonPreview.Content = "开始预览";
                                ispreview = false;
                            });
                            break;
                        case "StartGrab":
                            this.Dispatcher.Invoke((Action)delegate
                            {
                                foreach (KinectViewModel model in viewModels)
                                {
                                    model.StartCapture();
                                }
                                //buttonCapture.Content = "停止采集";
                                isgrabing = true;

                                for (int i = 0; i < viewModels.Count; i++)
                                {
                                    string openstatus = string.Empty;
                                    string storagestatus = string.Empty;
                                    if (viewModels[i].m_bIsOpen) openstatus = "已打开";
                                    else openstatus = "未打开";
                                    if (viewModels[i].m_bGrabbing) storagestatus = "采集打开";
                                    else storagestatus = "采集关闭";
                                    smc.SendMessage(string.Format("CaptureInfo,{0},{1},{2},{3}", Terminalname, viewModels[i].SN, openstatus, storagestatus));
                                }
                            });
                            break;
                        case "StopGrab":
                            this.Dispatcher.Invoke((Action)delegate
                            {
                                foreach (KinectViewModel model in viewModels)
                                {
                                    model.StopCapture();
                                }
                                //buttonCapture.Content = "开始采集";
                                isgrabing = false;

                                for (int i = 0; i < viewModels.Count; i++)
                                {
                                    string openstatus = string.Empty;
                                    string storagestatus = string.Empty;
                                    if (viewModels[i].m_bIsOpen) openstatus = "已打开";
                                    else openstatus = "未打开";
                                    if (viewModels[i].m_bGrabbing) storagestatus = "采集打开";
                                    else storagestatus = "采集关闭";
                                    smc.SendMessage(string.Format("CaptureInfo,{0},{1},{2},{3}", Terminalname, viewModels[i].SN, openstatus, storagestatus));
                                }
                            });
                            break;
                        case "GetPicNum":
                            this.Dispatcher.Invoke((Action)delegate
                            {
                                CheckNum();
                            });
                            break;
                        case "Close":
                            this.Dispatcher.Invoke((Action)delegate
                            {
                                try
                                {                                   
                                    Exit();
                                }
                                catch { }
                            });
                            break;
                        case "GetCamInfo":
                            try
                            {
                                for (int i = 0; i < viewModels.Count; i++)
                                {
                                    string openstatus = string.Empty;
                                    string storagestatus = string.Empty;
                                    if (viewModels[i].m_bIsOpen) openstatus = "已打开";
                                    else openstatus = "未打开";
                                    if (viewModels[i].m_bGrabbing) storagestatus = "采集打开";
                                    else storagestatus = "采集关闭";
                                    smc.SendMessage(string.Format("CamInfo,{0},{1},{2},{3}", Terminalname, viewModels[i].SN, openstatus, storagestatus));
                                }
                            }
                            catch (Exception ex)
                            {
                                log.WriteLog(ex.Message);
                            }
                            break;
                        case "CheckNum":
                            try
                            {
                                this.Dispatcher.Invoke((Action)delegate
                                {
                                    CheckNum();
                                    for (int i = 0; i < viewModels.Count; i++)
                                    {
                                        smc.SendMessage(string.Format("CaptureNum,{0},{1},{2},{3}", Terminalname, viewModels[i].SN, viewModels[i].ColorNum, viewModels[i].DepthNum));
                                    }
                                });
                            }
                            catch (Exception ex)
                            {
                                log.WriteLog(ex.Message);
                            }
                            break;
                        case "FinishProject":
                            try
                            {
                                this.Dispatcher.Invoke((Action)delegate
                                {
                                    foreach (KinectViewModel model in viewModels)
                                    {
                                        model.StopCamera();
                                    }
                                    for (int i = 0; i < viewModels.Count; i++)
                                    {
                                        string openstatus = string.Empty;
                                        string storagestatus = string.Empty;
                                        if (viewModels[i].m_bIsOpen) openstatus = "已打开";
                                        else openstatus = "未打开";
                                        if (viewModels[i].m_bGrabbing) storagestatus = "采集打开";
                                        else storagestatus = "采集关闭";
                                        smc.SendMessage(string.Format("CaptureInfo,{0},{1},{2},{3}", Terminalname, viewModels[i].SN, openstatus, storagestatus));
                                    }
                                });
                            }
                            catch (Exception ex)
                            {
                                log.WriteLog(ex.Message);
                            }
                            break;
                        case "DelAllData":
                            DeleteAll();
                            smc.SendMessage(string.Format("DeleteAllComplete,{0}", Terminalname));
                            break;
                        case "TransAll":
                            this.Dispatcher.Invoke((Action)delegate
                            {
                                foreach (KinectViewModel model in viewModels)
                                {
                                    Task.Run(() => { model.TransAllRGB(); });
                                    Task.Run(() => { model.TransAllDepth(); });
                                }
                            });
                            break;
                        case "Heart":
                            try
                            {
                                string leftdisk = GetDiskLeft().ToString();
                                smcHeart.SendMessageThreading(string.Format("Heart,{0},{1},{2}", Terminalname, leftdisk, viewModels.Count));
                            }
                            catch { }
                            break;
                    }
                }
                catch (Exception se)
                {
                    log.WriteLog(se.ToString());
                }
            }
        }
        public MainWindow()
        {
            InitializeComponent();
            if (File.Exists(inipath))
            {
                string basepath1 = GetINIString("BasePath", "BasePath1", inipath);
                string basepath2 = GetINIString("BasePath", "BasePath2", inipath);
                TransExtension = GetINIString("LocalInfo", "TransExtension", inipath);
                issub = bool.Parse(GetINIString("LocalInfo", "isSub", inipath));
                Terminalname = GetINIString("LocalInfo", "Terminalname", inipath);
                localport = int.Parse(GetINIString("LocalInfo", "TerminalPort", inipath));
                Consoleip = GetINIString("LocalInfo", "Consoleip", inipath);
                isMain = bool.Parse(GetINIString("isMain", "isMain", inipath));
                if (basepath1 != "Empty") captureinfo.BasePath1 = basepath1;
                if (basepath2 != "Empty") captureinfo.BasePath2 = basepath2;
            }
            else
            {
                this.Close();
            }
            if (!isMain)
            {
                buttonNew.Visibility = Visibility.Collapsed;
                buttonCapture.Visibility = Visibility.Collapsed;
            }
            DataContext = this;
            images.Add(Image1);
            images.Add(Image2);
            images.Add(Image3);
            images.Add(Image4);
            images.Add(Image5);
            images.Add(Image6);
            //string datestring = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            //Basepath1 = @"G:\Datas\" + datestring;
            //Basepath2 = @"H:\Datas\" + datestring;
            int count = Device.GetInstalledCount();
            if (count == 0)
            {
                Application.Current.Shutdown();
            }
            else if (count <= 6)
            {
                for (int i = 0; i < count; i++)
                {
                    string basepath = captureinfo.BasePath1;
                    if (i < count / 2)
                    {
                        basepath = captureinfo.BasePath1;
                    }
                    else
                    {
                        basepath = captureinfo.BasePath2;
                    }
                    Device devce = Device.Open(i);
                    KinectViewModel model = new KinectViewModel(devce, basepath);
                    images[i].DataContext = model;
                    viewModels.Add(model);
                }
                listviewCamera.ItemsSource = viewModels;
            }
            else
            {
                MessageBox.Show("数量超出范围！");
                this.Close();
            }
            PreviewCommand = new MyCommand(StartPreview);
            PressStartCaptureCommand = new MyCommand(StartCapture);
            PressNewCommand = new MyCommand(PressNew);
            PressExitCommand = new MyCommand(Exit);
            PressCheckNumCommand = new MyCommand(CheckNum);
            PressFinishProjectCommand = new MyCommand(FinishProject);
            PressTransCommand = new MyCommand(PressTrans);

            smc = new SendMStoConsole(inipath, log);
            smcHeart = new SendMStoConsole(inipath, log);
            RunNet();
        }
        private void Window_Closed(object sender, EventArgs e)
        {
            foreach (KinectViewModel model in viewModels)
            {
                model?.Dispose();
            }
        }
        private void StartPreview()
        {
            if (!ispreview)
            {
                foreach (KinectViewModel model in viewModels)
                {
                    model.isPreviewing = true;
                    model.StartPreview();
                }
                buttonPreview.Content = "停止预览";
                ispreview = true;
            }
            else
            {
                foreach (KinectViewModel model in viewModels)
                {
                    //model.isPreviewing = false;
                    model.StopPreview();
                }
                //foreach (KinectViewModel model in viewModels)
                //{
                //    model.StopCamera();
                //}
                buttonPreview.Content = "开始预览";
                ispreview = false;
            }
        }

        private void PressNew()
        {
            NewWindow newWindow = new NewWindow(captureinfo);
            if (newWindow.ShowDialog() == true)
            {
                for (int i = 0; i < viewModels.Count; i++)
                {
                    if (i < viewModels.Count / 2)
                    {
                        viewModels[i].CaptureDir = captureinfo.ProjectPath1 + "\\" + viewModels[i].SN;
                    }
                    else
                    {
                        viewModels[i].CaptureDir = captureinfo.ProjectPath2 + "\\" + viewModels[i].SN;
                    }
                    if (!Directory.Exists(viewModels[i].CaptureDir)) Directory.CreateDirectory(viewModels[i].CaptureDir);
                    viewModels[i].StartCamera(issub);
                    
                }
                isgrabing = false;
                buttonNew.IsEnabled = false;
                buttonPreview.IsEnabled = false;
                buttonCapture.IsEnabled = true;
                buttonCheckNums.IsEnabled = true;
                buttonFinishProject.IsEnabled = true;
            }
        }

        private void StartCapture()
        {
            //if (!isgrabing)
            //{
            //    foreach (KinectViewModel model in viewModels)
            //    {
            //        model.StartCapture();
            //    }
            //    buttonCapture.Content = "停止采集";
            //    isgrabing = true;
            //}
            //else
            //{
            //    foreach (KinectViewModel model in viewModels)
            //    {
            //        model.StopCapture();
            //    }
            //    buttonCapture.Content = "开始采集";
            //    isgrabing = false;
            //}

            foreach (KinectViewModel model in viewModels)
            {
                model.StopCapture();
            }
            isgrabing = false;

            buttonCapture.IsEnabled = false;
        }

        private void Exit()
        {
            foreach (KinectViewModel model in viewModels)
            {
                model?.Dispose();
            }
            Application.Current.Shutdown();
        }

        private void CheckNum()
        {
            foreach (KinectViewModel model in viewModels)
            {
                string[] cfiles = Directory.GetFiles(model.ColorPath);
                int colorcount = 0;
                foreach (string cfile in cfiles)
                {
                    if (System.IO.Path.GetExtension(cfile).ToLower() == ".raw")
                    {
                        colorcount++;
                    }
                }
                model.ColorNum = colorcount.ToString();

                string[] dfiles = Directory.GetFiles(model.DepthPath);
                int depthcount = 0;
                foreach (string dfile in dfiles)
                {
                    if (System.IO.Path.GetExtension(dfile).ToLower() == ".raw")
                    {
                        depthcount++;
                    }
                }
                model.DepthNum = depthcount.ToString();
            }
            
        }

        private void FinishProject()
        {
            foreach (KinectViewModel model in viewModels)
            {
                model.StopCamera();
            }
            buttonNew.IsEnabled = true;
            buttonPreview.IsEnabled = true;
            buttonCapture.IsEnabled = false;
            buttonCheckNums.IsEnabled = false;
            buttonFinishProject.IsEnabled = false;
        }

        private void Trans()
        {
            while (transfiles.Count > 0)
            {
                string rawfile = transfiles.Dequeue();
                string rawfiledir = System.IO.Path.GetDirectoryName(rawfile);
                string rawfiledirname = rawfiledir.Substring(rawfiledir.LastIndexOf("\\") + 1);
                string dstdir = rawfiledir.Replace(rawfiledirname, "ColorPNG");
                if (!Directory.Exists(dstdir)) Directory.CreateDirectory(dstdir);
                string dstfile = System.IO.Path.Combine(dstdir, System.IO.Path.GetFileName(rawfile).Replace(System.IO.Path.GetExtension(rawfile), TransExtension));
                SaveRGB(rawfile, dstfile, 1920, 1080);
            }
            
        }

        private void PressTrans()
        {
            TransWindow newWindow = new TransWindow(captureinfo);
            if (newWindow.ShowDialog() == true)
            {
                if (captureinfo.projectInfos.Count > 0)
                {
                    //buttonTrans.IsEnabled = false;
                    transfiles.Clear();
                    foreach (ProjectInfos pi in captureinfo.projectInfos)
                    {
                        if (pi.Chosen)
                        {
                            if (Directory.Exists(captureinfo.BasePath1))
                            {
                                string projectpath1 = captureinfo.BasePath1 + "\\" + pi.DateStr + "\\" + pi.ProjectName;
                                if (Directory.Exists(projectpath1))
                                {
                                    string[] camdirs = Directory.GetDirectories(projectpath1);
                                    foreach (string camdir in camdirs) 
                                    {
                                        string RGBdir1 = camdir + "\\Color";
                                        if (Directory.Exists(RGBdir1))
                                        {
                                            string[] files = Directory.GetFiles(RGBdir1);
                                            foreach (string file in files)
                                            {
                                                if (System.IO.Path.GetExtension(file).ToLower().Equals(".raw"))
                                                {
                                                    transfiles.Enqueue(file);                                                   
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            if (Directory.Exists(captureinfo.BasePath2) && captureinfo.BasePath2 != captureinfo.BasePath1)
                            {
                                string projectpath2 = captureinfo.BasePath2 + "\\" + pi.DateStr + "\\" + pi.ProjectName;
                                if (Directory.Exists(projectpath2))
                                {
                                    string[] camdirs = Directory.GetDirectories(projectpath2);
                                    foreach (string camdir in camdirs)
                                    {
                                        string RGBdir2 = camdir + "\\Color";
                                        if (Directory.Exists(RGBdir2))
                                        {
                                            string[] files = Directory.GetFiles(RGBdir2);
                                            foreach (string file in files)
                                            {
                                                if (System.IO.Path.GetExtension(file).ToLower().Equals(".raw"))
                                                {
                                                    transfiles.Enqueue(file);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        
                    }
                    Thread thread = new Thread(new ThreadStart(Trans));
                    thread.IsBackground = true;
                    thread.Start();
                }               
            }
        }
    }
}
