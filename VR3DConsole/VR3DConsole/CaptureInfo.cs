using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.IO;
using System.Net.Sockets;

namespace VR3DConsole
{
    public class CaptureInfo
    {
        string projectname;
        string basepath;
        string calipath;
        List<User> terminalusers = new List<User>();
        bool receiving = false;
        bool projected = false;
        bool firststart = true;
        bool calimode = false;
        Dictionary<string, uint> ShutterSpeeds = new Dictionary<string, uint>();
        Dictionary<string, uint> Apertures = new Dictionary<string, uint>();
        Dictionary<string, uint> ISOs = new Dictionary<string, uint>();
        public List<string> DeleteFiles = new List<string>();
        public List<string> BackupFiles = new List<string>();
        string trashpath = string.Empty;
        string backuppath1 = string.Empty;
        string backuppath2 = string.Empty;
        int colorindex = 0, depthindex = 0;

        public int ColorIndex
        {
            get { return colorindex; }
            set { colorindex = value; }
        }

        public int DepthIndex
        {
            get { return depthindex; }
            set { depthindex = value; }
        }
        public string datestring
        {
            get; set;
        }
        public string ProjectName
        {
            get { return projectname; }
            set { projectname = value; }
        }

        public bool Projected
        {
            get { return projected; }
            set { projected = value; }
        }

        public bool CaliMode
        {
            get { return calimode; }
            set { calimode = value; }
        }

        public string BasePath
        {
            get { return basepath; }
            set { basepath = value; }
        }

        public string CaliPath
        {
            get { return calipath; }
            set { calipath = value; }
        }

        public string TrashPath
        {
            get { return trashpath; }
            set { trashpath = value; }
        }
        public string BackupPath1
        {
            get { return backuppath1;}
            set { backuppath1 = value; }
        }
        public string BackupPath2
        {
            get { return backuppath2; }
            set { backuppath2 = value; }
        }
        public List<User> TerminalUsers
        {
            get { return terminalusers; }
            set { terminalusers = value; }
        }

        public bool Receiving
        {
            get { return receiving; }
            set { receiving = value; }
        }

        public bool FirstStart
        {
            get { return firststart; }
            set { firststart = value; }
        }

        public Dictionary<string, uint> SHUTTERSPEEDS
        {
            get { return ShutterSpeeds; }
        }

        public string PicFolderPath { get; set; }
        public string previewpath { get; set; }

        public bool isBackup { get; set; }
        public bool CalibrationMode { get; set; }

        //public Dictionary<uint,string> ATSHUTTERSPEEDS
        //{
        //    get { return ATShutterSpeeds; }
        //}

        public Dictionary<string, uint> APERTURES
        {
            get { return Apertures; }
        }

        public Dictionary<string, uint> ISOS
        {
            get { return ISOs; }
        }

        public bool CaptureFull { get; set; }

        public int CameraNum { get; set; }

        public string RecordFile { get; set; }
        public int Recordcount { get; set; }

        public int SamplingRate { get; set; }
        public int Bit { get; set; }
        public int Thoroughfare { get; set; }

        public UdpClient receiveUdpClient { get; set; }
        public UdpClient heartUdpClient { get; set; }
        public IPEndPoint clientIPEndPoint { get; set; }
        public IPEndPoint heartIPEndPoint { get; set; }
        public UdpClient sendUdpClient { get; set; }
        public bool TransMode { get; set; }
        public CaptureInfo()
        {
            InitializeAEs();
            CalibrationMode = false;
            isBackup = false;
        }

        /// <summary>
        /// 拷贝文件夹
        /// </summary>
        /// <param name="srcdir"></param>
        /// <param name="desdir"></param>
        public void CopyDirectory(string srcdir, string desdir)
        {
            string folderName = srcdir.Substring(srcdir.LastIndexOf("\\") + 1);

            string desfolderdir = desdir + "\\" + folderName;

            if (desdir.LastIndexOf("\\") == (desdir.Length - 1))
            {
                desfolderdir = desdir + folderName;
            }
            string[] filenames = Directory.GetFileSystemEntries(srcdir);

            foreach (string file in filenames)// 遍历所有的文件和目录
            {
                if (Directory.Exists(file))// 先当作目录处理如果存在这个目录就递归Copy该目录下面的文件
                {

                    string currentdir = desfolderdir + "\\" + file.Substring(file.LastIndexOf("\\") + 1);
                    if (!Directory.Exists(currentdir))
                    {
                        Directory.CreateDirectory(currentdir);
                    }

                    CopyDirectory(file, desfolderdir);
                }

                else // 否则直接copy文件
                {
                    string srcfileName = file.Substring(file.LastIndexOf("\\") + 1);

                    srcfileName = desfolderdir + "\\" + srcfileName;

                    if (!Directory.Exists(desfolderdir))
                    {
                        Directory.CreateDirectory(desfolderdir);
                    }

                    File.Copy(file, srcfileName);
                }
            }//foreach
        }//function end

        private void InitializeAEs()
        {
            ShutterSpeeds.Add("Bulb", 0x0C);
            ShutterSpeeds.Add("30", 0x10);
            ShutterSpeeds.Add("25", 0x13);
            ShutterSpeeds.Add("20", 0x14);
            ShutterSpeeds.Add("20(1/3)", 0x15);
            ShutterSpeeds.Add("15", 0x18);
            ShutterSpeeds.Add("13", 0x1B);
            ShutterSpeeds.Add("10", 0x1C);
            ShutterSpeeds.Add("10(1/3)", 0x1D);
            ShutterSpeeds.Add("8", 0x20);
            ShutterSpeeds.Add("6(1/3)", 0x23);
            ShutterSpeeds.Add("6", 0x24);
            ShutterSpeeds.Add("5", 0x25);
            ShutterSpeeds.Add("4", 0x28);
            ShutterSpeeds.Add("3”2", 0x2B);
            ShutterSpeeds.Add("3", 0x2C);
            ShutterSpeeds.Add("2”5", 0x2D);
            ShutterSpeeds.Add("2", 0x30);
            ShutterSpeeds.Add("1”6", 0x33);
            ShutterSpeeds.Add("1”5", 0x34);
            ShutterSpeeds.Add("1”3", 0x35);
            ShutterSpeeds.Add("1", 0x38);
            ShutterSpeeds.Add("0”8", 0x3B);
            ShutterSpeeds.Add("0”7", 0x3C);
            ShutterSpeeds.Add("0”6", 0x3D);
            ShutterSpeeds.Add("0”5", 0x40);
            ShutterSpeeds.Add("0”4", 0x43);
            ShutterSpeeds.Add("0”3", 0x44);
            ShutterSpeeds.Add("0”3(1/3)", 0x45);
            ShutterSpeeds.Add("1/4", 0x48);
            ShutterSpeeds.Add("1/5", 0x4B);
            ShutterSpeeds.Add("1/6", 0x4C);
            ShutterSpeeds.Add("1/6(1/3)", 0x4D);
            ShutterSpeeds.Add("1/8", 0x50);
            ShutterSpeeds.Add("1/10(1/3)", 0x53);
            ShutterSpeeds.Add("1/10", 0x54);
            ShutterSpeeds.Add("1/25", 0x5D);
            ShutterSpeeds.Add("1/30", 0x60);
            ShutterSpeeds.Add("1/40", 0x63);
            ShutterSpeeds.Add("1/45", 0x64);
            ShutterSpeeds.Add("1/50", 0x65);
            ShutterSpeeds.Add("1/60", 0x68);
            ShutterSpeeds.Add("1/80", 0x6B);
            ShutterSpeeds.Add("1/90", 0x6C);
            ShutterSpeeds.Add("1/100", 0x6D);
            ShutterSpeeds.Add("1/125", 0x70);
            ShutterSpeeds.Add("1/160", 0x73);
            ShutterSpeeds.Add("1/180", 0x74);
            ShutterSpeeds.Add("1/200", 0x75);
            ShutterSpeeds.Add("1/250", 0x78);
            ShutterSpeeds.Add("1/320", 0x7B);
            ShutterSpeeds.Add("1/350", 0x7C);
            ShutterSpeeds.Add("1/400", 0x7D);
            ShutterSpeeds.Add("1/500", 0x80);
            ShutterSpeeds.Add("1/640", 0x83);
            ShutterSpeeds.Add("1/750", 0x84);
            ShutterSpeeds.Add("1/800", 0x85);
            ShutterSpeeds.Add("1/1000", 0x88);
            ShutterSpeeds.Add("1/1250", 0x8B);
            ShutterSpeeds.Add("1/1500", 0x8C);
            ShutterSpeeds.Add("1/1600", 0x8D);
            ShutterSpeeds.Add("1/2000", 0x90);
            ShutterSpeeds.Add("1/2500", 0x93);
            ShutterSpeeds.Add("1/3000", 0x94);
            ShutterSpeeds.Add("1/3200", 0x95);
            ShutterSpeeds.Add("1/4000", 0x98);
            ShutterSpeeds.Add("1/5000", 0x9B);
            ShutterSpeeds.Add("1/6000", 0x9C);
            ShutterSpeeds.Add("1/6400", 0x9D);
            ShutterSpeeds.Add("1/8000", 0xA0);
            ShutterSpeeds.Add("Not valid", 0xffffffff);
            Apertures.Add("1", 0x08);
            Apertures.Add("1.1", 0x0B);
            Apertures.Add("1.2", 0x0C);
            Apertures.Add("1.2(1/3)", 0x0D);
            Apertures.Add("1.4", 0x10);
            Apertures.Add("1.6", 0x13);
            Apertures.Add("1.8", 0x14);
            Apertures.Add("1.8(1/3)", 0x15);
            Apertures.Add("2", 0x18);
            Apertures.Add("2.2", 0x1B);
            Apertures.Add("2.5", 0x1C);
            Apertures.Add("2.5(1/3)", 0x1D);
            Apertures.Add("2.8", 0x20);
            Apertures.Add("3.2", 0x23);
            Apertures.Add("3.5", 0x24);
            Apertures.Add("3.5(1/3)", 0x25);
            Apertures.Add("4", 0x28);
            Apertures.Add("4.5(1/3)", 0x2B);
            Apertures.Add("4.5", 0x2C);
            Apertures.Add("5.0", 0x2D);
            Apertures.Add("5.6", 0x30);
            Apertures.Add("6.3", 0x33);
            Apertures.Add("6.7", 0x34);
            Apertures.Add("7.1", 0x35);
            Apertures.Add("8", 0x38);
            Apertures.Add("9", 0x3B);
            Apertures.Add("9.5", 0x3C);
            Apertures.Add("10", 0x3D);
            Apertures.Add("11", 0x40);
            Apertures.Add("13(1/3)", 0x43);
            Apertures.Add("13", 0x44);
            Apertures.Add("14", 0x45);
            Apertures.Add("16", 0x48);
            Apertures.Add("18", 0x4B);
            Apertures.Add("19", 0x4C);
            Apertures.Add("20", 0x4D);
            Apertures.Add("22", 0x50);
            Apertures.Add("25", 0x53);
            Apertures.Add("27", 0x54);
            Apertures.Add("29", 0x55);
            Apertures.Add("32", 0x58);
            Apertures.Add("36", 0x5B);
            Apertures.Add("38", 0x5C);
            Apertures.Add("40", 0x5D);
            Apertures.Add("45", 0x60);
            Apertures.Add("51", 0x63);
            Apertures.Add("54", 0x64);
            Apertures.Add("57", 0x65);
            Apertures.Add("64", 0x68);
            Apertures.Add("72", 0x6B);
            Apertures.Add("76", 0x6C);
            Apertures.Add("80", 0x6D);
            Apertures.Add("91", 0x70);
            Apertures.Add("Not valid", 0xffffffff);
            ISOs.Add("6", 0x00000028);
            ISOs.Add("12", 0x00000030);
            ISOs.Add("25", 0x00000038);
            ISOs.Add("50", 0x00000040);
            ISOs.Add("100", 0x00000048);
            ISOs.Add("125", 0x0000004b);
            ISOs.Add("160", 0x0000004d);
            ISOs.Add("200", 0x00000050);
            ISOs.Add("250", 0x00000053);
            ISOs.Add("320", 0x00000055);
            ISOs.Add("400", 0x00000058);
            ISOs.Add("500", 0x0000005b);
            ISOs.Add("640", 0x0000005d);
            ISOs.Add("800", 0x00000060);
            ISOs.Add("1000", 0x00000063);
            ISOs.Add("1250", 0x00000065);
            ISOs.Add("1600", 0x00000068);
            ISOs.Add("3200", 0x00000070);
            ISOs.Add("6400", 0x00000078);
            ISOs.Add("12800", 0x00000080);
            ISOs.Add("25600", 0x00000088);
            ISOs.Add("51200", 0x00000090);
            ISOs.Add("102400", 0x00000098);
            ISOs.Add("Not valid", 0xffffffff);

            //ATShutterSpeeds.Add(0x0C,"Bulb");
            //ATShutterSpeeds.Add(0x10,"30");
            //ATShutterSpeeds.Add(0x13,"25");
            //ATShutterSpeeds.Add(0x14,"20");
            //ATShutterSpeeds.Add(0x15,"20(1/3)");
            //ATShutterSpeeds.Add(0x18,"15");
            //ATShutterSpeeds.Add(0x1B,"13");
            //ATShutterSpeeds.Add(0x1C,"10");
            //ATShutterSpeeds.Add(0x1D,"10(1/3)");
            //ATShutterSpeeds.Add(0x20,"8");
            //ATShutterSpeeds.Add(0x23,"6(1/3)");
            //ATShutterSpeeds.Add(0x24,"6");
            //ATShutterSpeeds.Add(0x25,"5");
            //ATShutterSpeeds.Add(0x28,"4");
            //ATShutterSpeeds.Add(0x2B,"3”2");
            //ATShutterSpeeds.Add(0x2C,"3");
            //ATShutterSpeeds.Add(0x2D,"2”5");
            //ATShutterSpeeds.Add(0x30,"2");
            //ATShutterSpeeds.Add(0x33,"1”6");
            //ATShutterSpeeds.Add(0x34,"1”5");
            //ATShutterSpeeds.Add(0x35,"1”3");
            //ATShutterSpeeds.Add(0x38,"1");
            //ATShutterSpeeds.Add(0x3B,"0”8");
            //ATShutterSpeeds.Add(0x3C,"0”7");
            //ATShutterSpeeds.Add(0x3D,"0”6");
            //ATShutterSpeeds.Add(0x40,"0”5");
            //ATShutterSpeeds.Add(0x43,"0”4");
            //ATShutterSpeeds.Add(0x44,"0”3");
            //ATShutterSpeeds.Add(0x45,"0”3(1/3)");
            //ATShutterSpeeds.Add(0x48,"1/4");
            //ATShutterSpeeds.Add(0x4B,"1/5");
            //ATShutterSpeeds.Add(0x4C,"1/6");
            //ATShutterSpeeds.Add(0x4D,"1/6(1/3)");
            //ATShutterSpeeds.Add(0x50,"1/8");
            //ATShutterSpeeds.Add(0x53,"1/10(1/3)");
            //ATShutterSpeeds.Add(0x54,"1/10");
            //ATShutterSpeeds.Add(0x5D,"1/25");
            //ATShutterSpeeds.Add(0x60,"1/30");
            //ATShutterSpeeds.Add(0x63,"1/40");
            //ATShutterSpeeds.Add(0x64,"1/45");
            //ATShutterSpeeds.Add(0x65,"1/50");
            //ATShutterSpeeds.Add(0x68,"1/60");
            //ATShutterSpeeds.Add(0x6B,"1/80");
            //ATShutterSpeeds.Add(0x6C,"1/90");
            //ATShutterSpeeds.Add(0x6D,"1/100");
            //ATShutterSpeeds.Add(0x70,"1/125");
            //ATShutterSpeeds.Add(0x73,"1/160");
            //ATShutterSpeeds.Add(0x74,"1/180");
            //ATShutterSpeeds.Add(0x75,"1/200");
            //ATShutterSpeeds.Add(0x78,"1/250");
            //ATShutterSpeeds.Add(0x7B,"1/320");
            //ATShutterSpeeds.Add(0x7C,"1/350");
            //ATShutterSpeeds.Add(0x7D,"1/400");
            //ATShutterSpeeds.Add(0x80,"1/500");
            //ATShutterSpeeds.Add(0x83,"1/640");
            //ATShutterSpeeds.Add(0x84,"1/750");
            //ATShutterSpeeds.Add(0x85,"1/800");
            //ATShutterSpeeds.Add(0x88,"1/1000");
            //ATShutterSpeeds.Add(0x8B,"1/1250");
            //ATShutterSpeeds.Add(0x8C,"1/1500");
            //ATShutterSpeeds.Add(0x8D,"1/1600");
            //ATShutterSpeeds.Add(0x90,"1/2000");
            //ATShutterSpeeds.Add(0x93,"1/2500");
            //ATShutterSpeeds.Add(0x94,"1/3000");
            //ATShutterSpeeds.Add(0x95,"1/3200");
            //ATShutterSpeeds.Add(0x98,"1/4000");
            //ATShutterSpeeds.Add(0x9B,"1/5000");
            //ATShutterSpeeds.Add(0x9C,"1/6000");
            //ATShutterSpeeds.Add(0x9D,"1/6400");
            //ATShutterSpeeds.Add(0xA0,"1/8000");
            //ATShutterSpeeds.Add(0xffffffff,"Not valid");
        }
    }

    public class User
    {
        string userName;
        IPEndPoint userIPEndPoint;
        int cameracount;
        string pcName;
        bool connected = false;
        System.Windows.Forms.Label pb;
        int heartcount = 0;
        int hearttimeout = 0;
        //PanelControler pctrl;
        string freespace = null;
        bool newformload = false;
        bool downerprojected = false;
        bool restored = false;
        int hearttimes = 0;

        public Dictionary<string, bool> camdownloadinfos = new Dictionary<string, bool>();
        public List<string> camnames = new List<string>();

        //public List<string> CapturedNames
        //{
        //    get { return capturednames; }
        //}

        public string UserName
        {
            get { return userName; }
        }

        public string FreeSpace
        {
            get { return freespace; }
            set { freespace = value; }
        }

        public bool NewFoamLoad
        {
            get { return newformload; }
            set { newformload = value; }
        }

        public bool Connected
        {
            get { return connected; }
            set
            {
                connected = value;
                //if (connected)
                //{
                //    if (pb.BackColor != System.Drawing.Color.Green && newformload)
                //        SetPB(System.Drawing.Color.Green, freespace);
                //    heartcount = heartcount + 1;
                //}
                //else
                //{
                //    if (newformload)
                //        SetPB(System.Drawing.Color.Red, "None");
                //    //pctrl.SetTerminalPB(UserName, System.Drawing.Color.Red);
                //    cameracount = 0;
                //}
            }
        }
        public bool Resored
        {
            get { return restored; }
            set { restored = value; }
        }
        public bool DownerProjected
        {
            get { return downerprojected; }
            set { downerprojected = value; }
        }

        public string PCName
        {
            get { return pcName; }
            set { pcName = value; }
        }

        public IPEndPoint UserIPEndPoint
        {
            get { return userIPEndPoint; }
        }

        public int CameraCount
        {
            get { return cameracount; }
            set { cameracount = value; }
        }

        public System.Windows.Forms.Label PB
        {
            get { return pb; }
            set { pb = value; }
        }

        public int HeartCount
        {
            get { return heartcount; }
            set { heartcount = value; }
        }

        public int HeartTimes 
        {
            get { return hearttimes; }
            set { hearttimes = value; }
        }

        public bool isDeleting { get; set; }
        //public PanelControler PCtrl
        //{
        //    get { return pctrl; }
        //    set { pctrl = value; }
        //}

        public User(string name, string pcname, IPEndPoint ipEndPoint, int count)
        {
            userName = name;
            pcName = pcname;
            userIPEndPoint = ipEndPoint;
            cameracount = count;
        }


        private delegate void SetPb(System.Drawing.Color c, string str);
        public void SetPB(System.Drawing.Color c, string str)
        {
            if (pb.InvokeRequired)
            {
                SetPb sp = SetPB;
                pb.Invoke(sp, c, str);
            }
            else
            {
                pb.BackColor = c;
                pb.Text = str;
            }
        }


        public void JudgeTimeout()
        {
            if (hearttimeout != heartcount)
            {
                hearttimeout = heartcount;
            }
            else
            {
                if (heartcount > 0)
                    Connected = false;
            }
        }
    }
}
