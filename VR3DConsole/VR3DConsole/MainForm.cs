using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
//using SendMessagetoClient;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using LogFile;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;


namespace VR3DConsole
{
    public partial class MainForm : Form
    {
        #region 字段和属性
        string inipath = Application.StartupPath + "\\config.ini";
        int capturedcount;
        int camerasum = 0;
        int capturesum = 0;
        int ownersum = 0;
        int cameracount_config = 0;
        int terminalcount_config = 0;
        int RoFlip = 0;
        RotateFlipType rotype = RotateFlipType.Rotate90FlipNone;
        string previewname = string.Empty;
        string previewpath = string.Empty;
        bool delpreview = false;
        int startindex = 0;
        //int distance_horizontali = 3;
        //int distance_horizontal = 6;
        //int distance_longitudinal = 10;
        //Dictionary<string,bool> terminaldelcomplete = new Dictionary<string,bool>();
        int totaldele = 0;
        int delecomplete = 0;
        List<string> cameranames = new List<string>();
        Dictionary<string, int> cameraindexs = new Dictionary<string, int>();
        Dictionary<string, int> terminalindexs = new Dictionary<string, int>();
        CaptureInfo captureinfo = new CaptureInfo();
        Log log = new Log(Application.StartupPath + "\\CameraConsole.log");
        Log logH = new Log(Application.StartupPath + "\\Heart.log");
        List<string> previewPicPath = new List<string>();
        int previewIndex;
        int timerrepairflag = 0;
        RepairForm rf = null;
        string datestring = DateTime.Now.ToString("yyyyMMdd");
        bool isLighted = false;
        RecordController record = new RecordController();
        string ExposureTime4D = "200", Gain4D = "9";
        string ExposureTimeOLAT = "2000", GainOLAT = "4";
        DelayInfoForm dif = null;
        bool isPreviewing = false;
        int messagereportnum = 0;
        DisplayForm df = null;
        bool isGrabing = false;
        int GrabTimerflag = 0;
        bool debugmode = false;
        private delegate void SetButton(bool en);
        private delegate void Addlistbox(string str);
        private delegate void SetPictureBox(string str);

        #endregion

        [DllImport("Kernel32")]
        private static extern int GetPrivateProfileString(string lpAppName, string lpKeyName, string lpDefalt, StringBuilder lpReturnedString, int nSize, string lpFileName);

        private string GetINIString(string lappname, string key, string path)
        {
            StringBuilder temp = new StringBuilder();
            GetPrivateProfileString(lappname, key, "Empty", temp, 255, path);
            return temp.ToString();
        }
        public MainForm()
        {
            InitializeComponent();
            //this.FormBorderStyle = FormBorderStyle.None;
            //this.WindowState = FormWindowState.Maximized;
            captureinfo.SamplingRate = 48000;
            captureinfo.Bit = 16;
            captureinfo.Thoroughfare = 2;
        }

        public int COM_TXD(string str_tx, Boolean mode)
        {
            int n = str_tx.Length;
            if (mode)//十六进制发送
            {
                if (n % 2 != 0)
                    n++;
                comm.Write(DG_Function.HexStrToByte(str_tx), 0, n / 2);//转换列表为数组后发送
                return n;
            }
            else
            {
                comm.Write(str_tx); //comm.WriteLine(txSend.Text);   //末尾加换行符
                n = str_tx.Length;
                return n;
            }
        }

        private void StartLight()
        {
            NoParaCmdTrans("F4");
        }

        private void SetDelay(int delay) 
        {
            if (delay > 0 && delay <= 10)
            {
                string delaystr = delay.ToString("X2");
                NoParaCmdTrans(delaystr);
            }
        }

        private void Bee() 
        {
            NoParaCmdTrans("00");
        }

        private void StopLight()
        {
            string str = "0", IDstr = "FF", CMDstr = "F3";

            str = IDstr + CMDstr;

            str = DG_Function.GetSendStr(str);
            if (str != "")
            {
                //定义一个变量，记录发送了几个字节
                int n = 0;
                //16进制发送

                str = DG_Function.DeleteMark(str);
                if (DG_Function.HexCheck(str))//判断十六进制字符串中是否有非法字符
                {
                    n = COM_TXD(str, true);//记录发送的字节数
                }
                else
                    MessageBox.Show("发送区内有非法十六进制字符！", "ERROR");

            }
            else
            {
                MessageBox.Show("发送区不能为空！", "ERROR");
            }
        }

        private void StartinitialLight()
        {
            string str = "0", IDstr = "FF", CMDstr = "F8";

            str = IDstr + CMDstr;

            str = DG_Function.GetSendStr(str);
            if (str != "")
            {
                //定义一个变量，记录发送了几个字节
                int n = 0;
                //16进制发送

                str = DG_Function.DeleteMark(str);
                if (DG_Function.HexCheck(str))//判断十六进制字符串中是否有非法字符
                {
                    n = COM_TXD(str, true);//记录发送的字节数
                }
                else
                    MessageBox.Show("发送区内有非法十六进制字符！", "ERROR");

            }
            else
            {
                MessageBox.Show("发送区不能为空！", "ERROR");
            }
        }

        private void StopinitialLight()
        {
            string str = "0", IDstr = "FF", CMDstr = "F9";

            str = IDstr + CMDstr;

            str = DG_Function.GetSendStr(str);
            if (str != "")
            {
                //定义一个变量，记录发送了几个字节
                int n = 0;
                //16进制发送

                str = DG_Function.DeleteMark(str);
                if (DG_Function.HexCheck(str))//判断十六进制字符串中是否有非法字符
                {
                    n = COM_TXD(str, true);//记录发送的字节数
                }
                else
                    MessageBox.Show("发送区内有非法十六进制字符！", "ERROR");

            }
            else
            {
                MessageBox.Show("发送区不能为空！", "ERROR");
            }
        }

        private void OneLight()
        {
            string str = "0", IDstr = "FF", CMDstr = "F1";

            str = IDstr + CMDstr;

            str = DG_Function.GetSendStr(str);
            if (str != "")
            {
                //定义一个变量，记录发送了几个字节
                int n = 0;
                //16进制发送

                str = DG_Function.DeleteMark(str);
                if (DG_Function.HexCheck(str))//判断十六进制字符串中是否有非法字符
                {
                    n = COM_TXD(str, true);//记录发送的字节数
                }
                else
                    MessageBox.Show("发送区内有非法十六进制字符！", "ERROR");

            }
            else
            {
                MessageBox.Show("发送区不能为空！", "ERROR");
            }
        }

        /// <summary>
        /// 发送PBR点灯命令
        /// </summary>
        /// <param name="pbrCode"></param>
        public void NoParaCmdTrans(string pbrCode)
        {
            string str = "0", IDstr = "FF", CMDstr = pbrCode;
            //if (SelectAll.Checked)
                IDstr = "FF";
            //if (SelectID.Checked)
            //    IDstr = plough.StrTenTo8bitHex(LEDID.Text);
            str = IDstr + CMDstr;
            str = DG_Function.GetSendStr(str);
            int n = 0;
            str = DG_Function.DeleteMark(str);
            if (DG_Function.HexCheck(str))//判断十六进制字符串中是否有非法字符
                n = COM_TXD(str, true);//记录发送的字节数
        }
       

        private void FreshInfo()
        {
            bool allconnected = true;
            foreach (User u in captureinfo.TerminalUsers)
            {
                allconnected = allconnected && u.Connected;
            }

            foreach (User u in captureinfo.TerminalUsers)
            {
                if (allconnected)
                {
                    if (!u.Resored)
                    {
                        if (u.HeartTimes < 2)
                        {
                            u.HeartTimes++;
                        }
                        else
                        {
                            u.HeartTimes = 0;
                            u.Connected = false;
                            foreach (ListViewItem lvi in listViewTerminal.Items)
                            {
                                if (lvi.SubItems[0].Text == u.UserName)
                                {
                                    lvi.SubItems[3].Text = "——";
                                    lvi.SubItems[2].Text = "——";
                                    lvi.SubItems[2].BackColor = Color.Yellow;
                                    lvi.SubItems[1].Text = "未连接";
                                    lvi.SubItems[1].BackColor = Color.Yellow;
                                    lvi.SubItems[0].BackColor = Color.Yellow;
                                }
                            }
                        }
                    }
                    else
                    {
                        u.Resored = false;
                        //log.WriteLog(string.Format("发出：Heart,{0}", DateTime.Now));
                    }

                }
                SendMessages(string.Format("Heart,{0}", DateTime.Now), u.UserIPEndPoint);
                log.WriteLog(string.Format("向{0}发出：Heart,{1}", u.UserIPEndPoint, DateTime.Now));
            }
        }

        private void Addlistboxreport(string str)
        {
            if (listBoxReport.InvokeRequired)
            {
                Addlistbox al = Addlistboxreport;
                listBoxReport.Invoke(al, str);
            }
            else
            {
                listBoxReport.Items.Add(DateTime.Now.ToString() + '|' + str);
            }
        }

        private void SendMsgToUsers(object obj, IPEndPoint Ipt)//发送消息到各工控机
        {
            try
            {
                string message = (string)obj;
                byte[] sendbyte = Encoding.Unicode.GetBytes(message);
                captureinfo.sendUdpClient.Send(sendbyte, sendbyte.Length, Ipt);
                captureinfo.sendUdpClient.Close();
            }
            catch
            {
                return;
            }
        }

        public void SendMessages(string str, IPEndPoint ipt)
        {
            try
            {
                captureinfo.sendUdpClient = new UdpClient(0);
                SendMsgToUsers(str, ipt);
            }
            catch (SocketException se)
            {
                log.WriteLog(se.ToString());
            }
        }
        private string GetBasePath()
        {
            string basepath;
            DriveInfo[] disk = DriveInfo.GetDrives();
            List<DriveInfo> Harddisk = new List<DriveInfo>();
            foreach (DriveInfo di in disk)
            {
                if (di.DriveType == DriveType.Fixed)
                {
                    Harddisk.Add(di);
                }
            }
            DriveInfo lastdisk = Harddisk[Harddisk.Count - 1];
            foreach (DriveInfo d in Harddisk)
            {
                if (d.AvailableFreeSpace > lastdisk.AvailableFreeSpace) lastdisk = d;
            }
            basepath = lastdisk.Name + "VR3DProject";
            return basepath;
        }

        private void AllowToCapture()
        {
            SendMessages(string.Format("AllowToCapture,{0}", DateTime.Now.ToString()), captureinfo.TerminalUsers[terminalindexs["Terminal01"]].UserIPEndPoint);
            capturesum = 0;
            this.BeginInvoke((Action)delegate 
            {
                for (int i = 0; i < listViewCameras.Items.Count; i++)
                {
                    listViewCameras.Items[i].SubItems[7].BackColor = Color.DarkGray;
                }
            });
            
            captureinfo.Receiving = false;

            foreach(User u in captureinfo.TerminalUsers)
            {
                foreach(string s in u.camnames)
                {
                    if (u.camdownloadinfos[s] == false)
                    {
                        Addlistboxreport(string.Format("{0}的{1}传输故障，请检查!", u.UserName, s));
                        log.WriteLog(string.Format("{0}的{1}传输故障，请检查!", u.UserName, s));
                        break;
                    }
                }
                foreach (string s in u.camnames)
                {
                    u.camdownloadinfos[s] = false;
                }
            }
            
            //this.Invoke((Action)delegate
            //{
            //    if (!timerHeartDelay.Enabled) timerHeartDelay.Start();
            //});
        }

        private void ForbidToCapture()
        {
            SendMessages(string.Format("ForbidToCapture,{0}", DateTime.Now.ToString()), captureinfo.TerminalUsers[terminalindexs["Terminal01"]].UserIPEndPoint);
            capturesum = 0;
        }

        public void shutdownDowners()
        {
            foreach (User u in captureinfo.TerminalUsers)
            {
                if (!checkBoxForcetoshut.Checked)
                {
                    SendMessages(string.Format("shutdown,{0}", DateTime.Now.ToString()), u.UserIPEndPoint);
                    log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + string.Format("shutdown,{0}", DateTime.Now.ToString()));
                }
                else
                {
                    IPEndPoint endPoint = new IPEndPoint(u.UserIPEndPoint.Address, 5467);
                    SendMessages(string.Format("shutdown,{0}", DateTime.Now.ToString()), endPoint);
                    log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + string.Format("shutdown,{0}", DateTime.Now.ToString()));
                }
            }
        }

        private int GetCameraSUM()
        {
            int sum = 0;
            foreach (User u in captureinfo.TerminalUsers)
            {
                sum = sum + u.CameraCount;
            }
            return sum;
        }

        private void ConvertImage(string fileName)
        {
            ImageCodecInfo _jpgImageCodec = GetJpegCodec();
            int _bufferSize = 512 * 1024;
            string outputFolder = Path.GetDirectoryName(fileName);
            using (FileStream fi = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read, _bufferSize, FileOptions.None))
            {
                // Start address is at offset 0x62, file size at 0x7A, orientation at 0x6E
                fi.Seek(0x62, SeekOrigin.Begin);
                BinaryReader br = new BinaryReader(fi);
                UInt32 jpgStartPosition = br.ReadUInt32();  // 62
                br.ReadUInt32();  // 66
                br.ReadUInt32();  // 6A
                UInt32 orientation = br.ReadUInt32() & 0x000000FF; // 6E
                br.ReadUInt32();  // 72
                br.ReadUInt32();  // 76
                Int32 fileSize = br.ReadInt32();  // 7A

                fi.Seek(jpgStartPosition, SeekOrigin.Begin);

                string baseName = Path.GetFileNameWithoutExtension(fileName);
                string jpgName = Path.Combine(outputFolder, baseName + ".jpg");

                Bitmap bitmap = new Bitmap(new PartialStream(fi, jpgStartPosition, fileSize));

                try
                {
                    if (_jpgImageCodec != null && (orientation == 8 || orientation == 6))
                    {
                        if (orientation == 8)
                            bitmap.RotateFlip(RotateFlipType.Rotate270FlipNone);
                        else
                            bitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    }
                }
                catch 
                {
                    // Image Skipped
                }

                EncoderParameters ep = new EncoderParameters(1);
                ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 100L);
                bitmap.Save(jpgName, _jpgImageCodec, ep);
                try
                {
                    File.Delete(fileName);
                }
                catch { }
            }
        }
        private ImageCodecInfo GetJpegCodec()
        {
            foreach (ImageCodecInfo c in ImageCodecInfo.GetImageEncoders())
            {
                if (c.CodecName.ToLower().Contains("jpeg")
                    || c.FilenameExtension.ToLower().Contains("*.jpg")
                    || c.FormatDescription.ToLower().Contains("jpeg")
                    || c.MimeType.ToLower().Contains("image/jpeg"))
                    return c;
            }

            return null;
        }

        private void InitialzeNet()
        {
            string defaltip = "192.168.11.230";

            if(File.Exists(inipath))
            {
                try
                {
                    defaltip = GetINIString("LocalIP", "IP", inipath);
                }
                catch
                {
                    defaltip = "192.168.11.230";
                }
            }
            else
            {
                defaltip = "192.168.11.230";
            }
            try
            {
                IPAddress clientIp = IPAddress.Parse(defaltip);
                captureinfo.clientIPEndPoint = new IPEndPoint(clientIp, 9800);
                captureinfo.receiveUdpClient = new UdpClient(captureinfo.clientIPEndPoint);
                Thread threadReceive = new Thread(ReceiveMessage);
                threadReceive.IsBackground = true;
                threadReceive.Start();
                captureinfo.heartIPEndPoint = new IPEndPoint(clientIp, 9999);
                captureinfo.heartUdpClient = new UdpClient(captureinfo.heartIPEndPoint);
                Thread heartReceive = new Thread(ReceiveMessageHeart);
                heartReceive.IsBackground = true;
                heartReceive.Start();
                //timerHeart.Start();
                log.WriteLog(string.Format("客户线程({0})启动", captureinfo.clientIPEndPoint.ToString()));
                FreshInfo();
            }
            catch (Exception ex)
            {
                Addlistboxreport(ex.Message);
                MessageBox.Show("请注意网卡设置或者网络连接状态，程序即将关闭！");
                Application.Exit();
            }
        }

        private void ReceiveMessage()
        {
            IPEndPoint remoteIPEndPoint = new IPEndPoint(IPAddress.Any, 9800);
            while (true)
            {
                try
                {
                    byte[] receiveBytes = captureinfo.receiveUdpClient.Receive(ref remoteIPEndPoint);
                    string message = Encoding.Unicode.GetString(receiveBytes, 0, receiveBytes.Length);
                    log.WriteLog(string.Format("{0}:[{1}]", remoteIPEndPoint.ToString(), message));
                    string[] splitString = message.Split(',');
                    switch (splitString[0])
                    {
                        case "Warning":
                            if (splitString[1] == "StateError")
                            {
                                try
                                {
                                    Addlistboxreport(string.Format("{0}的{1}报错：{2}|可能是相机掉线", splitString[2], splitString[3], splitString[4]));
                                    log.WriteLog(string.Format("{0}的{1}报错：{2}|可能是相机掉线", splitString[2], splitString[3], splitString[4]));
                                }
                                catch (Exception ex)
                                {
                                    Addlistboxreport(ex.Message);
                                    log.WriteLog(ex.Message);
                                }
                            }
                            else
                            {
                                Addlistboxreport(message);
                            }
                            break;

                        case "TerminalCamCount":
                            this.Invoke((Action)delegate
                            {
                                foreach (ListViewItem lvi in listViewTerminal.Items)
                                {
                                    if (lvi.SubItems[0].Text == splitString[1])
                                    {
                                        lvi.SubItems[3].Text = splitString[2];
                                        lvi.SubItems[2].Text = "——";
                                        lvi.SubItems[2].BackColor = Color.Yellow;
                                        lvi.SubItems[1].Text = "未连接";
                                        lvi.SubItems[1].BackColor = Color.Yellow;
                                        lvi.SubItems[0].BackColor = Color.Yellow;
                                    }
                                }
                            });
                            foreach (User us in captureinfo.TerminalUsers)
                            {
                                if (us.UserName == splitString[1])
                                {
                                    us.Connected = false;
                                }
                            }
                            break;

                        case "AgentRestore":
                            if (splitString.Length == 2)
                                Addlistboxreport(splitString[1]);
                            else if (splitString.Length == 3)
                            {
                                this.Invoke((Action)delegate
                                {
                                    Addlistboxreport(splitString[2]);
                                    foreach (ListViewItem lvi in listViewTerminal.Items)
                                    {
                                        if (lvi.SubItems[0].Text == splitString[1])
                                        {
                                            lvi.SubItems[1].Text = "未连接";
                                            lvi.SubItems[2].Text = "——";
                                            lvi.SubItems[3].Text = "——";
                                            lvi.SubItems[2].BackColor = Color.Red;
                                            lvi.SubItems[3].BackColor = Color.Red;
                                            lvi.SubItems[0].BackColor = listViewTerminal.BackColor;
                                        }
                                    }

                                    foreach (ListViewItem lvi in listViewCameras.Items)
                                    {
                                        if (lvi.SubItems[0].Text == splitString[1])
                                        {
                                            lvi.SubItems[1].Text = "未读取";
                                            lvi.SubItems[3].Text = "未读取";
                                            lvi.SubItems[4].Text = "未读取";
                                            lvi.SubItems[5].Text = "未读取";
                                            lvi.SubItems[6].Text = "未读取";
                                            lvi.SubItems[7].Text = "未读取";
                                            lvi.SubItems[8].Text = "未读取";
                                            lvi.SubItems[9].Text = "未读取";
                                            lvi.SubItems[10].Text = "未读取";
                                            lvi.SubItems[11].Text = "未读取";
                                            lvi.SubItems[12].Text = "未读取";

                                        }
                                    }

                                });
                            }
                            //string[] splitmess = splitString[1].Split(':');
                            //foreach (User us in captureinfo.TerminalUsers)
                            //{
                            //    if (us.UserName == splitmess[0])
                            //    {
                            //        us.Resored = true;
                            //    }
                            //}
                            break;

                        case "CamInfo":
                            try
                            {
                                listViewCameras.Invoke((Action)delegate
                                {
                                    string[] citem = new string[5];
                                    citem[0] = splitString[1];
                                    citem[1] = splitString[2];
                                    citem[2] = "0";
                                    citem[3] = splitString[3];
                                    citem[4] = splitString[4];
                                    listViewCameras.Items.Add(new ListViewItem(citem));
                                });
                            }
                            catch (Exception ex)
                            {
                                Addlistboxreport(ex.Message);
                                log.WriteLog(ex.Message);
                            }
                            break;
                        case "CaptureInfo":
                            try
                            {
                                listViewCameras.Invoke((Action)delegate
                                {
                                    foreach (ListViewItem lvi in listViewCameras.Items)
                                    {
                                        if (lvi.SubItems[1].Text == splitString[2])
                                        {
                                            lvi.SubItems[3].Text = splitString[3];
                                            lvi.SubItems[4].Text = splitString[4];
                                        }
                                    }
                                });
                            }
                            catch (Exception ex)
                            {
                                Addlistboxreport(ex.Message);
                                log.WriteLog(ex.Message);
                            }
                            break;
                        case "CaptureNum":
                            this.Invoke((Action)delegate
                            {
                                foreach (ListViewItem lvi in listViewCameras.Items)
                                {
                                    try
                                    {
                                        if (lvi.SubItems[1].Text == splitString[2])
                                        {
                                            if (splitString[3] == splitString[4])
                                            {
                                                lvi.SubItems[2].Text = splitString[3];
                                            }
                                            else
                                            {
                                                lvi.SubItems[2].Text = splitString[3] + "|" + splitString[4];
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Addlistboxreport(ex.Message);
                                        log.WriteLog(ex.Message);
                                    }
                                }
                            });
                            break;
                        case "SuccessRate":
                            this.Invoke((Action)delegate
                            {
                                foreach (ListViewItem lvi in listViewTerminal.Items)
                                {
                                    if (lvi.SubItems[0].Text == splitString[1])
                                    {
                                        lvi.SubItems[5].Text = splitString[2] + "%";
                                        break;
                                    }
                                }
                            });
                            break;
                        case "SuccessUploadCali":
                            Addlistboxreport(string.Format("{0}的Calibration文件上传完毕！", splitString[1]));
                            break;
                        case "DelChosenCompeleted":
                            Addlistboxreport(splitString[1]);
                            messagereportnum++;
                            if (messagereportnum == 5)
                            {
                                if (df != null)
                                {
                                    try
                                    {
                                        this.Invoke((Action)delegate 
                                        {
                                            df.Close();
                                        });
                                    }
                                    catch { }  
                                }
                            }
                            break;
                        case "DeleteAllComplete":
                            delecomplete++;
                            Addlistboxreport(string.Format("{0}删除完成", splitString[1]));
                            if (delecomplete == totaldele)
                            {
                                this.Invoke((Action)delegate
                                {
                                    buttonGrab.Enabled = false;
                                    buttonQuit.Enabled = true;
                                    buttonLight.Enabled = false;
                                    buttonCheckPara.Enabled = true;
                                    buttonNew.Enabled = false;
                                    buttonFinishProject.Enabled = false;
                                    buttonPreview.Enabled = true;
                                    contextMenuStrip1.Enabled = true;
                                });
                            }
                            break;
                            //case "DelCompeleted":
                            //    Addlistboxreport(splitString[1]+"删除完毕！");
                            //    bool result = false;
                            //    foreach (User u in captureinfo.TerminalUsers)
                            //    {
                            //        if (u.Connected)
                            //        {
                            //            if (u.UserName == splitString[1])
                            //            {
                            //                u.isDeleting = false;
                            //            }
                            //            result = result || u.isDeleting;
                            //        }                                
                            //    }
                            //    if (!result)
                            //    {
                            //        this.Invoke((Action)delegate 
                            //        {
                            //            buttonCheckPara.Enabled =buttonOpenDir.Enabled = buttonDownload.Enabled = buttonGetCaptureNum.Enabled = contextMenuStrip1.Enabled = groupBox3.Enabled = true;
                            //        });                               
                            //    }
                            //    break;
                    }
                }
                catch (SocketException se)
                {
                    log.WriteLog(se.ToString());
                }
            }
        }

        private void ReceiveMessageHeart()
        {
            IPEndPoint remoteIPEndPoint = new IPEndPoint(IPAddress.Any, 9999);
            while (true)
            {
                try
                {
                    byte[] receiveBytes = captureinfo.heartUdpClient.Receive(ref remoteIPEndPoint);
                    string message = Encoding.Unicode.GetString(receiveBytes, 0, receiveBytes.Length);
                    logH.WriteLog(DateTime.Now.ToString() + '|' + string.Format("{0}:[{1}]", remoteIPEndPoint.ToString(), message));
                    string[] splitString = message.Split(',');
                    switch (splitString[0])
                    {
                        case "Heart":
                            //foreach (User u in captureinfo.TerminalUsers)
                            //{
                            //    if (u.UserName == splitString[1])
                            //    {
                            //        if (u.Connected == true && captureinfo.Projected && !u.DownerProjected)
                            //        {
                            //            smc.SendMessages(string.Format("Check,{0}", captureinfo.ProjectName), u.UserIPEndPoint);
                            //            log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + string.Format("Check,{0}", captureinfo.ProjectName));
                            //            u.DownerProjected = true;
                            //        }
                            //        Int64 freespace = Int64.Parse(splitString[2]) / (1024 * 1024 * 1024);
                            //        u.FreeSpace = freespace.ToString();
                            //        u.Connected = true;
                            //        //u.HeartCount = u.HeartCount + 1;
                            //        break;
                            //    }
                            //}
                            try
                            {
                                User u = captureinfo.TerminalUsers[terminalindexs[splitString[1]]];
                                u.Resored = true;
                                Int64 freespace = Int64.Parse(splitString[2]) / (1024 * 1024 * 1024);
                                u.FreeSpace = freespace.ToString();
                                listViewTerminal.Invoke((Action)delegate
                                {
                                    listViewTerminal.Items[terminalindexs[splitString[1]]].SubItems[2].Text = u.FreeSpace;
                                    listViewTerminal.Items[terminalindexs[splitString[1]]].SubItems[2].BackColor = Color.DarkGray;
                                    listViewTerminal.Items[terminalindexs[splitString[1]]].SubItems[3].Text = splitString[3];
                                    listViewTerminal.Items[terminalindexs[splitString[1]]].SubItems[3].BackColor = Color.DarkGray;
                                    listViewTerminal.Items[terminalindexs[splitString[1]]].SubItems[0].BackColor = Color.LimeGreen;
                                });

                                if (!u.Connected)
                                {
                                    u.Connected = true;
                                    listViewTerminal.Invoke((Action)delegate
                                    {
                                        listViewTerminal.Items[terminalindexs[splitString[1]]].SubItems[1].Text = "已连接";
                                        listViewTerminal.Items[terminalindexs[splitString[1]]].SubItems[1].BackColor = Color.DarkGray;

                                    });
                                }
                            }
                            catch (Exception ex)
                            {
                                Addlistboxreport(ex.Message);
                                log.WriteLog(ex.Message);
                            }
                            break;
                        
                    }
                }
                catch (SocketException se)
                {
                    log.WriteLog(se.Message);
                }
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if(File.Exists(inipath))
            {
                cameranames.Clear();
                listViewCameras.Items.Clear();
                if (File.Exists(inipath))
                {
                    try
                    {
                        captureinfo.BasePath = GetINIString("BasePath", "BasePath", inipath);
                        captureinfo.TrashPath = GetINIString("BasePath", "TrashPath", inipath);
                        captureinfo.BackupPath1 = GetINIString("BasePath", "RecordBackup1", inipath);
                        captureinfo.BackupPath2 = GetINIString("BasePath", "RecordBackup2", inipath);
                        captureinfo.SamplingRate = Convert.ToInt32(GetINIString("Audio", "SamplingRate", inipath));
                        captureinfo.Bit = Convert.ToInt32(GetINIString("Audio", "Bit", inipath));
                        captureinfo.Thoroughfare = Convert.ToInt32(GetINIString("Audio", "Thoroughfare", inipath));
                        string debugmodestr = GetINIString("Mode", "DebugMode", inipath);
                        if (debugmodestr != "Empty")
                        {
                            debugmode = bool.Parse(debugmodestr);
                        }
                        else
                        {
                            debugmode = false;
                        }

                    }
                    catch
                    {
                        captureinfo.BasePath = GetBasePath();
                    }
                }
                else
                {
                    captureinfo.BasePath = GetBasePath();
                }
                captureinfo.datestring = datestring = DateTime.Now.ToString("yyyyMMdd");
                captureinfo.TerminalUsers.Clear();
                if (int.TryParse(GetINIString("Terminal", "TerminalCount", inipath), out terminalcount_config))
                {
                    for (int i = 1; i <= terminalcount_config; i++)
                    {
                        string Terminalname = string.Format("Terminal{0}", i.ToString("D2"));
                        string PCname = GetINIString("TerminalIP", Terminalname, inipath);
                        IPAddress Terminalip = IPAddress.Parse(PCname);
                        int Terminalport = 10000 + i;
                        captureinfo.TerminalUsers.Add(new User(Terminalname, PCname, new IPEndPoint(Terminalip, Terminalport), 0));
                        string shouldconnectednum = GetINIString("Terminal", Terminalname, inipath);
                        string[] item = new string[6];
                        item[0] = Terminalname;
                        item[1] = "未连接";
                        item[2] = "——";
                        item[3] = "——";
                        item[4] = shouldconnectednum;
                        item[5] = "0";
                        ListViewItem lvi = new ListViewItem(item);
                        lvi.UseItemStyleForSubItems = false;
                        lvi.SubItems[1].BackColor = lvi.SubItems[2].BackColor = Color.Red;
                        listViewTerminal.Items.Add(lvi);
                        terminalindexs.Add(Terminalname, i - 1);
                        //comboBoxRestart.Items.Add(Terminalname);
                        //comboBoxDowners.Items.Add(Terminalname);

                        //string camsstr = GetINIString("TerminalCam", Terminalname, inipath);
                        //string[] camnames = camsstr.Split(',');
                        //foreach (string cn in camnames)
                        //{
                        //    string[] citem = new string[5];
                        //    citem[0] = Terminalname;
                        //    citem[1] = "未读取";
                        //    citem[2] = cn;
                        //    citem[3] = "未读取";

                        //    cameranames.Add(cn);
                        //    listViewCameras.Items.Add(new ListViewItem(citem));
                        //    //comboBoxOperateParm.Items.Add(cn);
                        //}
                        //comboBoxOperateParm.Items.Add("All");
                        //comboBoxOperateParm.SelectedIndex = comboBoxOperateParm.Items.Count - 1;
                    }
                    comboBoxRestart.Items.Add("All");
                    comboBoxDowners.Items.Add("All");
                    comboBoxRestart.SelectedIndex = comboBoxRestart.Items.Count - 1;
                    comboBoxDowners.SelectedIndex = comboBoxDowners.Items.Count - 1;
                    comboBoxRestart.Enabled = comboBoxDowners.Enabled = true;
                    buttonRestart.Enabled = buttonStartDowner.Enabled = buttonShutDowners.Enabled = true;
                }
                comm.PortName = GetINIString("COM", "PortName", inipath);
                try
                {
                    comm.Open();
                    if (comm.IsOpen)
                    {
                        buttonLight.Visible = true;
                    }
                }
                catch { }
                InitialzeNet();
                captureinfo.datestring = datestring;
                //ExposureTime4D = GetINIString("Para4D", "ExposureTime", inipath);
                //Gain4D = GetINIString("Para4D", "Gain", inipath);
                //ExposureTimeOLAT = GetINIString("ParaOLAT", "ExposureTime", inipath);
                //GainOLAT = GetINIString("ParaOLAT", "Gain", inipath);
                //Addlistboxreport(string.Format("4D参数为：{0},{1}", ExposureTime4D, Gain4D));
                //if (string.IsNullOrEmpty(ExposureTime4D)) ExposureTime4D = "200";
                //if (string.IsNullOrEmpty(Gain4D)) Gain4D = "9";
                //if (string.IsNullOrEmpty(ExposureTimeOLAT)) ExposureTimeOLAT = "2000";
                //if (string.IsNullOrEmpty(GainOLAT)) GainOLAT = "4";
            }
            else
            {
                MessageBox.Show("配置文件缺失！");
            }
            //this.FormBorderStyle = FormBorderStyle.None;
        }

        private void buttonNew_Click(object sender, EventArgs e)
        {
            captureinfo.datestring = datestring = DateTime.Now.ToString("yyyyMMdd");
            NewForm nf = new NewForm(captureinfo, "4D");
            if (nf.ShowDialog() == DialogResult.OK)
            {
                captureinfo.PicFolderPath = captureinfo.BasePath + "\\" + captureinfo.datestring + "\\" + captureinfo.ProjectName;
                if (!Directory.Exists(captureinfo.PicFolderPath))
                {
                    Directory.CreateDirectory(captureinfo.PicFolderPath);
                }
                //captureinfo.RecordFile = captureinfo.PicFolderPath + "\\" + captureinfo.ProjectName + ".wav";
                //captureinfo.Recordcount = 0;
                //captureinfo.previewpath = captureinfo.BasePath + "\\" + captureinfo.ProjectName + "\\Preview";
                //if (!Directory.Exists(captureinfo.previewpath))
                //{
                //    Directory.CreateDirectory(captureinfo.previewpath);
                //}

                //for (int i = 0; i < listViewCameras.Items.Count; i++)
                //{
                //    listViewCameras.Items[i].SubItems[6].Text = "未连接";
                //    listViewCameras.Items[i].SubItems[6].BackColor = Color.Red;
                //}
                //if (timerHeart.Enabled) timerHeart.Stop();
                foreach (User u in captureinfo.TerminalUsers)
                {
                    if(u.Connected)
                    {
                        SendMessages(string.Format("NewTask,{0},{1},{2},{3}", captureinfo.ProjectName, captureinfo.datestring, captureinfo.ColorIndex, captureinfo.DepthIndex), u.UserIPEndPoint);
                        log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + string.Format("NewTask,{0},{1},{2},{3}", captureinfo.ProjectName, captureinfo.datestring, captureinfo.ColorIndex, captureinfo.DepthIndex));
                    }
                }
                previewpath = string.Empty;
                //buttonOpenDir.Enabled = true;
                buttonLight.Enabled = true;
                buttonPreview.Enabled = false;
                buttonGrab.Enabled = true;
                buttonNew.Enabled = false;
                buttonCheckPara.Enabled = false;
                buttonGetCaptureNum.Enabled = false;
                buttonFinishProject.Enabled = false;
                //buttonDownload.Enabled = true;
                if (captureinfo.CalibrationMode)
                {
                    buttonLight.Text = "标定触发";
                }
                else
                {
                    buttonLight.Text = "开始触发";
                }
                    

                foreach (User u in captureinfo.TerminalUsers)
                {
                    //Addlistboxreport(string.Format("{0}当前有效Cam有{1}个", u.UserName, u.camdownloadinfos.Count));
                    foreach(string s in u.camnames)
                    {
                        u.camdownloadinfos[s] = false;
                    }
                }
                for (int i = 0; i < listViewCameras.Items.Count; i++)
                {
                    
                    listViewCameras.Items[i].SubItems[2].Text = "0";
                }
                //foreach (ListViewItem lvi in listViewTerminal.Items)
                //{
                //    lvi.SubItems[5].Text = "0";
                //}
                capturesum = ownersum = 0;
                //foreach (User u in captureinfo.TerminalUsers)
                //{
                //    if (u.Connected)
                //    {
                //        SendMessages("SetExposureTime,All," + ExposureTime4D, u.UserIPEndPoint);
                //        log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + "SetExposureTime,All," + ExposureTime4D);
                //    }
                //}
                //timerSetGain4D.Start();
                //Delayapp();
                labelCurrentProject.Text = captureinfo.ProjectName;
                if (isGrabing)
                {
                    isGrabing = false;
                    buttonGrab.Text = "准备存储";
                }
                Delayapp(2);
            }
        }

        private void buttonQuit_Click(object sender, EventArgs e)
        {
            //DialogResult dialogResult = MessageBox.Show("关闭下位机吗?", "确认", MessageBoxButtons.YesNoCancel);
            //if (dialogResult == DialogResult.Yes)
            //{
            //    shutdownDowners();
            //    if (buttonStartPreview.Text == "停止预览")
            //    {
            //        buttonStartPreview.PerformClick();
            //    }
            //    if (buttonReadytoStorage.Text == "停止存储")
            //    {
            //        buttonReadytoStorage.PerformClick();
            //    }
            //}
            //else if (dialogResult == DialogResult.Cancel)
            //{
            //    return;                
            //}
            ForbidToCapture();
            Application.Exit();
        }

        private void buttonCapture_Click(object sender, EventArgs e)
        {
            //timerHeartDelay.Stop();
            //timerHeart.Stop();
            StartLight();
        }

        private void buttonCheckPara_Click(object sender, EventArgs e)
        {
            listViewCameras.Items.Clear();
            //for (int i = 0; i < listViewCameras.Items.Count; i++)
            //{
            //    listViewCameras.Items[i].SubItems[1].Text = "未获取";
            //    listViewCameras.Items[i].SubItems[3].Text = "未获取";
            //    listViewCameras.Items[i].SubItems[4].Text = "未获取";
            //    listViewCameras.Items[i].SubItems[5].Text = "未获取";
            //    listViewCameras.Items[i].SubItems[6].Text = "未获取";
            //    listViewCameras.Items[i].SubItems[7].Text = "未获取";
            //    listViewCameras.Items[i].SubItems[8].Text = "未获取";
            //    listViewCameras.Items[i].SubItems[9].Text = "未获取";
            //    listViewCameras.Items[i].SubItems[11].Text = "未获取";
            //    listViewCameras.Items[i].SubItems[12].Text = "未获取";
            //    listViewCameras.Items[i].SubItems[10].Text = "未获取";
            //}
            //if (timerHeart.Enabled) timerHeart.Stop();
            foreach (User u in captureinfo.TerminalUsers)
            {
                if (u.Connected)
                {
                    SendMessages(string.Format("GetCamInfo,{0}", DateTime.Now), u.UserIPEndPoint);
                    log.WriteLog(string.Format("向{0}发出：{1}", u.UserIPEndPoint, string.Format("GetCamInfo,{0}", DateTime.Now)));
                }
            }
            //if (!timerHeartDelay.Enabled) timerHeartDelay.Start();
            buttonNew.Enabled = true;
            buttonPreview.Enabled = true;
            buttonGrab.Enabled = false;
            buttonLight.Enabled = false;
            buttonGetCaptureNum.Enabled = false;
            SetDate();
            FreshInfo();
        }



        private void buttonGetSDImage_Click(object sender, EventArgs e)
        {
            foreach (User u in captureinfo.TerminalUsers)
            {
                if (u.Connected)
                {
                    SendMessages(string.Format("GetSDImage,{0}", DateTime.Now.ToString("HHmmss")), u.UserIPEndPoint);
                    log.WriteLog(DateTime.Now.ToString() + '|' + "向" + u.UserIPEndPoint.ToString() + "发出" + '：' + string.Format("GetSDImage,{0}", DateTime.Now.ToString("HHmmss")));
                }
            }
        }

        private void buttonAllowCap_Click(object sender, EventArgs e)
        {
            //if (timerHeart.Enabled) timerHeart.Stop();
            AllowToCapture();
            //if (!timerHeartDelay.Enabled) timerHeartDelay.Start();
        }

        private void 清除下位机所有数据慎重ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("删除后无法恢复，确定吗?", "确认信息", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                totaldele = 0;
                delecomplete = 0;
                //if (timerHeart.Enabled) timerHeart.Stop();
                foreach (User u in captureinfo.TerminalUsers)
                {
                    if (u.Connected)
                    {
                        totaldele++;
                        SendMessages(string.Format("DelAllData,{0}", DateTime.Now.ToString()), u.UserIPEndPoint);
                        log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + string.Format("DelAllData,{0}", DateTime.Now.ToString()));
                        u.isDeleting = true;
                    }
                }
                buttonCheckPara.Enabled = buttonNew.Enabled = buttonLight.Enabled = buttonPreview.Enabled = buttonGrab.Enabled = buttonGetCaptureNum.Enabled = contextMenuStrip1.Enabled = buttonFinishProject.Enabled = false;
                //if (!timerHeartDelay.Enabled) timerHeartDelay.Start();
            }
            
        }

        private void buttonOpenDir_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("explorer", captureinfo.PicFolderPath);
        }

        private void buttonRestart_Click(object sender, EventArgs e)
        {
            if (comboBoxRestart.SelectedIndex >= 0)
            {
                if (comboBoxRestart.Text == "All")
                {
                    foreach (User u in captureinfo.TerminalUsers)
                    {
                        IPEndPoint endPoint = new IPEndPoint(u.UserIPEndPoint.Address, 5467);
                        SendMessages(string.Format("Restart,{0}", DateTime.Now.ToString()), endPoint);
                        log.WriteLog("向" + endPoint.ToString() + "发出" + '：' + string.Format("Restart,{0}", DateTime.Now.ToString()));
                        //timerRestart.Start();
                    }
                }
                else
                {
                    foreach (User u in captureinfo.TerminalUsers)
                    {
                        if (u.UserName == comboBoxRestart.Text)
                        {
                            IPEndPoint iPEnd = new IPEndPoint(u.UserIPEndPoint.Address, 5467);
                            SendMessages(string.Format("Restart,{0}", DateTime.Now.ToString()), iPEnd);
                            log.WriteLog("向" + iPEnd.ToString() + "发出" + '：' + string.Format("Restart,{0}", DateTime.Now.ToString()));
                        }
                    }
                    foreach (ListViewItem lvi in listViewTerminal.Items)
                    {
                        if (lvi.SubItems[0].Text == comboBoxRestart.Text)
                        {
                            lvi.SubItems[1].Text = "——";
                            lvi.SubItems[1].BackColor = Color.Red;
                            lvi.SubItems[2].Text = "——";
                            lvi.SubItems[2].BackColor = Color.Red;
                            lvi.SubItems[3].Text = "——";
                        }
                    }
                    foreach (ListViewItem lvi in listViewCameras.Items)
                    {
                        if (lvi.SubItems[1].Text == comboBoxRestart.Text)
                        {
                            lvi.SubItems[1].Text = "——";
                            lvi.SubItems[6].Text = "——";
                        }
                    }
                }

                Addlistboxreport("已向对应下位机下发重启命令!");
            }
            else
            {
                MessageBox.Show("请选择一个要重启的下位机!");
            }
        }

        private void timerCapture_Tick(object sender, EventArgs e)
        {
            SendMessages(string.Format("AllCapture,{0}", DateTime.Now.ToString()), captureinfo.TerminalUsers[terminalindexs["Terminal01"]].UserIPEndPoint);
            log.WriteLog("向" + captureinfo.TerminalUsers[terminalindexs["Terminal01"]].UserIPEndPoint.ToString() + "发出" + '：' + string.Format("AllCapture,{0}", DateTime.Now.ToString()));
            buttonLight.Enabled = true;
            timerCapture.Stop();
        }

        private void buttonStartDowner_Click(object sender, EventArgs e)
        {
            if (comboBoxDowners.SelectedIndex >= 0)
            {
                if (comboBoxDowners.Text == "All")
                {
                    foreach (User u in captureinfo.TerminalUsers)
                    {
                        if (!u.Connected)
                        {
                            IPEndPoint endPoint = new IPEndPoint(u.UserIPEndPoint.Address, 5467);
                            SendMessages(string.Format("StartDowner,{0}", DateTime.Now.ToString()), endPoint);
                            log.WriteLog("向" + endPoint.ToString() + "发出" + '：' + string.Format("StartDowner,{0}", DateTime.Now.ToString()));
                        }
                        else
                        {
                            Addlistboxreport("下位机软件已打开!");
                        }
                    }
                    timerStartDownerDelay.Interval = 90000;
                }
                else
                {
                    foreach (User u in captureinfo.TerminalUsers)
                    {
                        if (u.UserName == comboBoxDowners.Text && !u.Connected)
                        {
                            IPEndPoint iPEnd = new IPEndPoint(u.UserIPEndPoint.Address, 5467);
                            SendMessages(string.Format("StartDowner,{0}", DateTime.Now.ToString()), iPEnd);
                            log.WriteLog("向" + iPEnd.ToString() + "发出" + '：' + string.Format("StartDowner,{0}", DateTime.Now.ToString()));
                        }
                        else if(u.UserName == comboBoxDowners.Text && u.Connected)
                        {
                            Addlistboxreport("该下位机软件已打开!");
                        }
                    }
                    timerStartDownerDelay.Interval = 30000;
                }
                Addlistboxreport("已向对应下位机下发开始命令!");
                buttonStartDowner.Enabled = buttonShutDowners.Enabled = false;
                timerStartDownerDelay.Start();
            }
            else
            {
                MessageBox.Show("请选择一个下位机!");
            }
        }

        private void timerStartDownerDelay_Tick(object sender, EventArgs e)
        {
            buttonStartDowner.Enabled = buttonShutDowners.Enabled = true;
            timerStartDownerDelay.Stop();
        }

        private void comboBoxDowners_SelectedIndexChanged(object sender, EventArgs e)
        {
            buttonStartDowner.Enabled = true;
            buttonShutDowners.Enabled = true;
        }

        private void timerRestart_Tick(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void buttonShutDowners_Click(object sender, EventArgs e)
        {
            if (comboBoxDowners.SelectedIndex >= 0)
            {
                if (comboBoxDowners.Text == "All")
                {
                    foreach (User u in captureinfo.TerminalUsers)
                    {
                        if (!checkBoxForcetoshut.Checked)
                        {
                            //IPEndPoint endPoint = new IPEndPoint(u.UserIPEndPoint.Address, 5467);
                            SendMessages(string.Format("ShutDowner,{0}", DateTime.Now.ToString()), u.UserIPEndPoint);
                            log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + string.Format("ShutDowner,{0}", DateTime.Now.ToString()));
                            u.Connected = false;
                        }
                        else
                        {
                            IPEndPoint endPoint = new IPEndPoint(u.UserIPEndPoint.Address, 5467);
                            SendMessages(string.Format("ShutDowner,{0}", DateTime.Now.ToString()), endPoint);
                            log.WriteLog("向" + endPoint.ToString() + "发出" + '：' + string.Format("ShutDowner,{0}", DateTime.Now.ToString()));
                            u.Connected = false;
                        }
                    
                    }
                    //timerRestart.Start();
                }
                else
                {
                    foreach (User u in captureinfo.TerminalUsers)
                    {
                        if (u.UserName == comboBoxDowners.Text && !checkBoxForcetoshut.Checked)
                        {
                            //IPEndPoint iPEnd = new IPEndPoint(u.UserIPEndPoint.Address, 5467);
                            SendMessages(string.Format("ShutDowner,{0}", DateTime.Now.ToString()), u.UserIPEndPoint);
                            log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + string.Format("ShutDowner,{0}", DateTime.Now.ToString()));
                            u.Connected = false;
                        }
                        else if (u.UserName == comboBoxDowners.Text && checkBoxForcetoshut.Checked)
                        {
                            IPEndPoint endPoint = new IPEndPoint(u.UserIPEndPoint.Address, 5467);
                            SendMessages(string.Format("ShutDowner,{0}", DateTime.Now.ToString()), endPoint);
                            log.WriteLog("向" + endPoint.ToString() + "发出" + '：' + string.Format("ShutDowner,{0}", DateTime.Now.ToString()));
                            u.Connected = false;
                        }
                       
                    }
                    foreach (ListViewItem lvi in listViewTerminal.Items)
                    {
                        if (lvi.SubItems[0].Text == comboBoxDowners.Text)
                        {
                            lvi.SubItems[1].Text = "——";
                            lvi.SubItems[1].BackColor = Color.Red;
                            lvi.SubItems[2].Text = "——";
                            lvi.SubItems[2].BackColor = Color.Red;
                            lvi.SubItems[3].Text = "——";
                        }
                    }
                    foreach (ListViewItem lvi in listViewCameras.Items)
                    {
                        if (lvi.SubItems[1].Text == comboBoxDowners.Text)
                        {
                            lvi.SubItems[1].Text = "——";
                            lvi.SubItems[6].Text = "——";
                        }
                    }
                }
                Addlistboxreport("已向对应下位机下发关闭命令!");
                buttonShutDowners.Enabled = buttonStartDowner.Enabled = false;
                timerShutDownerDelay.Start();
                //if (timerHeart.Interval != 3000) timerHeart.Interval = 3000;
            }
            else
            {
                MessageBox.Show("请选择一个下位机!");
            }
        }

        //private void timerHeart_Tick(object sender, EventArgs e)
        //{
        //    bool allconnected = true;
        //    foreach (User u in captureinfo.TerminalUsers)
        //    {
        //        allconnected = allconnected && u.Connected;
        //    }
        //    if (allconnected)
        //    {
        //        if (timerHeart.Interval != 4000) timerHeart.Interval = 4000;
        //    }
        //    else
        //    {
        //        if (timerHeart.Interval != 2000) timerHeart.Interval = 2000;

        //    }
        //    foreach (User u in captureinfo.TerminalUsers)
        //    {
        //        if (allconnected)
        //        {
        //            if (!u.Resored)
        //            {
        //                if (u.HeartTimes < 2)
        //                {
        //                    u.HeartTimes++;
        //                }
        //                else
        //                {
        //                    u.HeartTimes = 0;
        //                    u.Connected = false;
        //                    foreach (ListViewItem lvi in listViewTerminal.Items)
        //                    {
        //                        if (lvi.SubItems[0].Text == u.UserName)
        //                        {
        //                            lvi.SubItems[3].Text = "——";
        //                            lvi.SubItems[2].Text = "——";
        //                            lvi.SubItems[2].BackColor = Color.Yellow;
        //                            lvi.SubItems[1].Text = "未连接";
        //                            lvi.SubItems[1].BackColor = Color.Yellow;
        //                            lvi.SubItems[0].BackColor = Color.Yellow;
        //                        }
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                u.Resored = false;
        //                //log.WriteLog(string.Format("发出：Heart,{0}", DateTime.Now));
        //            }
                    
        //        }              
        //        SendMessages(string.Format("Heart,{0}", DateTime.Now), u.UserIPEndPoint);
        //        //log.WriteLog(string.Format("向{0}发出：Heart,{1}", u.UserIPEndPoint, DateTime.Now));
        //    }
            
            
        //}

        private void timerShutDownerDelay_Tick(object sender, EventArgs e)
        {
            buttonShutDowners.Enabled = buttonStartDowner.Enabled = true;
            timerShutDownerDelay.Stop();
        }

        //private void timerHeartDelay_Tick(object sender, EventArgs e)
        //{
        //    if (!timerHeart.Enabled) timerHeart.Start();
        //    timerHeartDelay.Stop();
        //}

        private void timerRepair_Tick(object sender, EventArgs e)
        {
            switch (timerrepairflag)
            {
                case 0:
                    if (timerRepair.Interval != 10000) timerRepair.Interval = 10000;
                    groupBox1.Enabled = groupBox2.Enabled = false;
                    panel3.Enabled = false;
                    foreach (User u in captureinfo.TerminalUsers)
                    {
                        if (!u.Connected)
                        {
                            IPEndPoint endPoint = new IPEndPoint(u.UserIPEndPoint.Address, 5467);
                            SendMessages(string.Format("ShutDowner,{0}", DateTime.Now.ToString()), endPoint);
                            log.WriteLog("向" + endPoint.ToString() + "发出" + '：' + string.Format("ShutDowner,{0}", DateTime.Now.ToString()));
                            u.Connected = false;
                        }
                    }
                    timerrepairflag = 1;
                    break;
                case 1:
                    foreach (User u in captureinfo.TerminalUsers)
                    {
                        if (!u.Connected)
                        {
                            IPEndPoint endPoint = new IPEndPoint(u.UserIPEndPoint.Address, 5467);
                            SendMessages(string.Format("StartDowner,{0}", DateTime.Now.ToString()), endPoint);
                            log.WriteLog("向" + endPoint.ToString() + "发出" + '：' + string.Format("StartDowner,{0}", DateTime.Now.ToString()));
                        }
                    }
                    if (timerRepair.Interval != 15000) timerRepair.Interval = 15000;
                    timerrepairflag = 2;
                    break;
                case 2:
                    if (timerRepair.Interval != 2000) timerRepair.Interval = 2000;
                    if (rf != null) rf.Close();
                    groupBox1.Enabled = groupBox2.Enabled = true;
                    panel3.Enabled = true;
                    ForbidToCapture();
                    timerrepairflag = 3;
                    break;
                case 3:
                    rf = null;
                    timerrepairflag = 0;
                    timerRepair.Stop();
                    this.Visible = true;
                    MessageBox.Show("尝试修复完成，暂时无法拍摄，检查是否下载完数据！");
                    break;

            }
        }

        private void buttonRepair_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("修复可能需要30秒，确定修复吗?", "修复", MessageBoxButtons.YesNoCancel);
            if (dialogResult == DialogResult.Yes)
            {
                rf = new RepairForm();
                rf.Show();
                this.Visible = false;
                timerRepair.Start();
            }
            else if (dialogResult == DialogResult.Cancel)
            {
                return;
            }
        }

        private void buttonNewOLAT_Click(object sender, EventArgs e)
        {
            //if (File.Exists(inipath))
            //{
            //    try
            //    {
            //        captureinfo.BasePath = GetINIString("BasePath", "BasePath", inipath);
            //    }
            //    catch
            //    {
            //        captureinfo.BasePath = GetBasePath();
            //    }
            //}
            //else
            //{
            //    captureinfo.BasePath = GetBasePath();
            //}
            captureinfo.datestring = datestring = DateTime.Now.ToString("yyyyMMdd");
            NewForm nf = new NewForm(captureinfo, "OLAT");
            if (nf.ShowDialog() == DialogResult.OK)
            {
                captureinfo.PicFolderPath = captureinfo.BasePath + "\\" + captureinfo.datestring + "\\" + captureinfo.ProjectName + "\\Records";
                if (!Directory.Exists(captureinfo.PicFolderPath))
                {
                    Directory.CreateDirectory(captureinfo.PicFolderPath);
                }
                //captureinfo.previewpath = captureinfo.BasePath + "\\" + captureinfo.ProjectName + "\\Preview";
                //if (!Directory.Exists(captureinfo.previewpath))
                //{
                //    Directory.CreateDirectory(captureinfo.previewpath);
                //}

                //for (int i = 0; i < listViewCameras.Items.Count; i++)
                //{
                //    listViewCameras.Items[i].SubItems[6].Text = "未连接";
                //    listViewCameras.Items[i].SubItems[6].BackColor = Color.Red;
                //}
                //if (timerHeart.Enabled) timerHeart.Stop();
                foreach (User u in captureinfo.TerminalUsers)
                {
                    if (u.Connected)
                    {
                        SendMessages(string.Format("NewTask,{0},{1}", captureinfo.ProjectName, captureinfo.datestring), u.UserIPEndPoint);
                        log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + string.Format("NewTask,{0},{1}", captureinfo.ProjectName, captureinfo.datestring));
                    }
                }
                previewpath = string.Empty;
                buttonPreview.Enabled = buttonGrab.Enabled = true;
                buttonNew.Enabled = false;
                buttonLight.Enabled = false;
                buttonGetCaptureNum.Enabled = true;
                foreach (User u in captureinfo.TerminalUsers)
                {
                    //Addlistboxreport(string.Format("{0}当前有效Cam有{1}个", u.UserName, u.camdownloadinfos.Count));
                    foreach (string s in u.camnames)
                    {
                        u.camdownloadinfos[s] = false;
                    }
                }
                for (int i = 0; i < listViewCameras.Items.Count; i++)
                {

                    listViewCameras.Items[i].SubItems[10].Text = "0";
                }
                foreach (ListViewItem lvi in listViewTerminal.Items)
                {
                    lvi.SubItems[5].Text = "0";
                }
                capturesum = ownersum = 0;
                foreach (User u in captureinfo.TerminalUsers)
                {
                    if (u.Connected)
                    {
                        SendMessages("SetExposureTime,All," + ExposureTimeOLAT, u.UserIPEndPoint);
                        log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + "SetExposureTime,All," + ExposureTimeOLAT);
                    }
                }
                timerSetGainOLAT.Start();
                Delayapp(1);
                labelCurrentProject.Text = captureinfo.ProjectName;
            }
        }

        private void buttonStartPreview_Click(object sender, EventArgs e)
        {
            if (buttonPreview.Text == "开始预览")
            {
                foreach (User u in captureinfo.TerminalUsers)
                {
                    if (u.Connected)
                    {
                        SendMessages("StartPreview,0", u.UserIPEndPoint);
                        log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + "Preview,0");
                    }
                }
                buttonPreview.Text = "停止预览";
                buttonGrab.Enabled = false;
                buttonQuit.Enabled = false;
                buttonLight.Enabled = false;
                buttonCheckPara.Enabled = false;
                buttonNew.Enabled = false;
                buttonFinishProject.Enabled = false;
                isPreviewing = true;
            }
            else
            {
                foreach (User u in captureinfo.TerminalUsers)
                {
                    if (u.Connected)
                    {
                        SendMessages("StopPreview,0", u.UserIPEndPoint);
                        log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + "Preview,0");
                    }
                }
                buttonPreview.Text = "开始预览";
                buttonGrab.Enabled = false;
                buttonQuit.Enabled = true;
                buttonLight.Enabled = false;
                buttonCheckPara.Enabled = true;
                buttonNew.Enabled = false;
                buttonFinishProject.Enabled = false;
                isPreviewing = false;
            }
            Delayapp(2);
        }

        private void buttonReadytoStorage_Click(object sender, EventArgs e)
        {
            //if (buttonGrab.Text == "准备存储")
            //{
            //    foreach (User u in captureinfo.TerminalUsers)
            //    {
            //        if (u.Connected)
            //        {
            //            SendMessages("StartGrab,0", u.UserIPEndPoint);
            //            log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + "StartGrab,0");
            //        }
            //    }
            //    buttonGrab.Text = "停止存储";
            //    //buttonGrab.Enabled = false;
            //    buttonPreview.Enabled = false;
            //    buttonCheckPara.Enabled = buttonNew.Enabled = false;
            //    buttonLight.Enabled = true;
            //    buttonQuit.Enabled = false;
            //    buttonFinishProject.Enabled = false;
            //    isGrabing = true;
            //    buttonGetCaptureNum.Enabled = false;
            //    清除下位机所有数据慎重ToolStripMenuItem.Enabled = false;
            //}
            //else
            //{
            //    foreach (User u in captureinfo.TerminalUsers)
            //    {
            //        if (u.Connected)
            //        {
            //            SendMessages("StopGrab,0", u.UserIPEndPoint);
            //            log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + "StopGrab,0");
            //        }
            //    }
            //    buttonGrab.Text = "准备存储";
            //    buttonPreview.Enabled = false;
            //    buttonCheckPara.Enabled = buttonNew.Enabled = false;
            //    buttonLight.Enabled = false;
            //    buttonQuit.Enabled = true;
            //    buttonGetCaptureNum.Enabled = true;
            //    清除下位机所有数据慎重ToolStripMenuItem.Enabled = true;
            //    buttonGrab.Enabled = false;
            //    buttonFinishProject.Enabled = true;
            //    isGrabing = false;
            //}
            //Delayapp(2);
            foreach (User u in captureinfo.TerminalUsers)
            {
                if (u.Connected)
                {
                    SendMessages("StopGrab,0", u.UserIPEndPoint);
                    log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + "StopGrab,0");
                }
            }
            buttonPreview.Enabled = false;
            buttonCheckPara.Enabled = buttonNew.Enabled = false;
            buttonLight.Enabled = false;
            buttonQuit.Enabled = true;
            buttonGetCaptureNum.Enabled = true;
            清除下位机所有数据慎重ToolStripMenuItem.Enabled = true;
            buttonGrab.Enabled = false;
            buttonFinishProject.Enabled = true;
            isGrabing = false;
            Bee();
        }

        private void buttonOLAT_Click(object sender, EventArgs e)
        {
            NoParaCmdTrans("FD");
        }

        private void buttonGetCaptureNum_Click(object sender, EventArgs e)
        {
            foreach (User u in captureinfo.TerminalUsers)
            {
                if (u.Connected)
                {
                    SendMessages("CheckNum,0", u.UserIPEndPoint);
                    log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + "CheckNum,0");
                }
            }
        }

        private void buttonRecord_Click(object sender, EventArgs e)
        {
            if (buttonRecord.Text == "开始录音")
            {
                record.StartRecord(captureinfo.RecordFile, captureinfo.SamplingRate, captureinfo.Bit, captureinfo.Thoroughfare);
                buttonRecord.Text = "停止录音";
            }
            else
            {
                record.StopRecord();
                buttonRecord.Text = "开始录音";
            }
        }

        private void timerSetGain4D_Tick(object sender, EventArgs e)
        {
            foreach (User u in captureinfo.TerminalUsers)
            {
                if (u.Connected)
                {
                    SendMessages("SetGain,All," + Gain4D, u.UserIPEndPoint);
                    log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + "SetGain,All," + Gain4D);
                }
            }
            timerSetGain4D.Stop();
        }

        private void timerSetGainOLAT_Tick(object sender, EventArgs e)
        {
            foreach (User u in captureinfo.TerminalUsers)
            {
                if (u.Connected)
                {
                    SendMessages("SetGain,All," + GainOLAT, u.UserIPEndPoint);
                    log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + "SetGain,All," + GainOLAT);
                }
            }
            timerSetGainOLAT.Stop();
        }

        private void 一键转换ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (User u in captureinfo.TerminalUsers)
            {
                if (u.Connected)
                {
                    SendMessages(string.Format("ConvertAll,{0}", DateTime.Now.ToString()), u.UserIPEndPoint);
                    log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + string.Format("ConvertAll,{0}", DateTime.Now.ToString()));
                }
            }
        }

        //private void buttonU4D_Click(object sender, EventArgs e)
        //{
        //    if (timerHeart.Enabled) timerHeart.Stop();
        //    if (!captureinfo.CalibrationMode)
        //    {
        //        if (!isLighted)
        //        {
        //            if (comm.IsOpen)
        //            {
        //                if (!isPreviewing)
        //                {
        //                    captureinfo.Recordcount++;
        //                    captureinfo.RecordFile = captureinfo.PicFolderPath + "\\" + captureinfo.ProjectName + "_" + captureinfo.Recordcount + ".wav";
        //                    try
        //                    {
        //                        record.StartRecord(captureinfo.RecordFile, captureinfo.SamplingRate, captureinfo.Bit, captureinfo.Thoroughfare);
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        log.WriteLog(ex.ToString());
        //                        MessageBox.Show("注意麦克风连接！");
        //                    }
        //                }
                        
        //                StartU4D();
        //                isLighted = true;
        //                buttonGrab.Enabled = false;
        //                buttonGetCaptureNum.Enabled = false;
        //                buttonLight.Enabled = false;
        //                if (buttonPreview.Text == "停止预览")
        //                {
        //                    buttonPreview.Enabled = false;
        //                }
        //            }
        //        }
        //        else
        //        {
        //            if (comm.IsOpen)
        //            {
        //                StopLight();
        //                isLighted = false;
        //                buttonGrab.Enabled = true;
        //                buttonGetCaptureNum.Enabled = true;
        //                buttonLight.Enabled = true;
        //                if (!isPreviewing)
        //                {
        //                    try
        //                    {
        //                        record.StopRecord();
        //                    }
        //                    catch { }
        //                }
        //                if (buttonPreview.Text == "停止预览")
        //                {
        //                    buttonPreview.Enabled = true;
        //                    buttonGrab.Enabled = false;
        //                }
        //            }

        //        }
        //    }
        //    else
        //    {
        //        NoParaCmdTrans("F6");
        //    }
            
        //}

        private void timerAllDelay_Tick(object sender, EventArgs e)
        {
            dif.Close();
            groupBox4.Enabled = panel3.Enabled = true;
            timerAllDelay.Stop();
        }

        private void backgroundWorkerBackupRecords_DoWork(object sender, DoWorkEventArgs e)
        {
            if (captureinfo.isBackup)
            {
                foreach (string s in captureinfo.BackupFiles)
                {
                    string backupdir1 = captureinfo.BackupPath1 + "\\" + s;
                    if (!Directory.Exists(backupdir1)) Directory.CreateDirectory(backupdir1);
                    string srcdir1 = captureinfo.BasePath + "\\" + s;
                    if (Directory.Exists(srcdir1))
                    {
                        string[] dirs1 = Directory.GetDirectories(srcdir1);
                        foreach (string d1 in dirs1)
                        {
                            string dstdir = backupdir1 + "\\" + d1.Substring(d1.LastIndexOf('\\') + 1);
                            if (!Directory.Exists(dstdir)) Directory.CreateDirectory(dstdir);
                            string[] files = Directory.GetFiles(d1);
                            foreach (string f in files)
                            {
                                try
                                {
                                    File.Copy(f, dstdir + "\\" + Path.GetFileName(f));
                                }
                                catch { }
                            }
                        }
                    }

                    if (captureinfo.BackupPath2 != captureinfo.BackupPath1)
                    {
                        string backupdir2 = captureinfo.BackupPath2 + "\\" + s;
                        if (!Directory.Exists(backupdir2)) Directory.CreateDirectory(backupdir2);
                        string srcdir2 = captureinfo.BasePath + "\\" + s;
                        if (Directory.Exists(srcdir2))
                        {
                            string[] dirs2 = Directory.GetDirectories(srcdir2);
                            foreach (string d2 in dirs2)
                            {
                                string dstdir = backupdir2 + "\\" + d2.Substring(d2.LastIndexOf('\\') + 1);
                                if (!Directory.Exists(dstdir)) Directory.CreateDirectory(dstdir);
                                string[] files = Directory.GetFiles(d2);
                                foreach (string f in files)
                                {
                                    try
                                    {
                                        File.Copy(f, dstdir + "\\" + Path.GetFileName(f));
                                    }
                                    catch { }
                                }
                            }
                        }
                    }

                }
            }
                
        }

        private void backgroundWorkerBackupRecords_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            
        }

        private void backgroundWorkerDeleteDirs_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!captureinfo.isBackup)
            {
                if (captureinfo.DeleteFiles.Count > 0)
                {
                    foreach (string d in captureinfo.DeleteFiles)
                    {
                        string dir = captureinfo.BasePath + "\\" + d;
                        if (Directory.Exists(dir))
                        {
                            string[] recorddirs = Directory.GetDirectories(dir);
                            bool result = true;
                            foreach (string rd in recorddirs)
                            {
                                string backupdir = captureinfo.BackupPath1 + "\\" + d + "\\" + rd.Substring(rd.LastIndexOf('\\') + 1);
                                string[] files = Directory.GetFiles(rd);
                                foreach (string f in files)
                                {
                                    string backupfile = backupdir + "\\" + Path.GetFileName(f);
                                    if (!File.Exists(backupfile))
                                    {
                                        try
                                        {
                                            if (!Directory.Exists(backupdir)) Directory.CreateDirectory(backupdir);
                                            File.Copy(f, backupfile);
                                        }
                                        catch (Exception ex)
                                        {
                                            MessageBox.Show(ex.Message);
                                            result = false;
                                        }
                                    }
                                }
                            }
                            try
                            {
                                if (result)
                                    Directory.Delete(dir, true);
                            }
                            catch (Exception ex)
                            {
                                log.WriteLog(ex.Message);
                                Addlistboxreport(ex.Message);
                            }
                        }
                    }
                }
            }       
        }

        private void backgroundWorkerDeleteDirs_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            
        }


        private void SetDate()
        {
            string yearstr = DateTime.Now.ToString("yy");
            string monthstr = DateTime.Now.ToString("MM");
            string daystr = DateTime.Now.ToString("dd");

            yearstr = DG_Function.StrTenTo8bitHex(yearstr);
            monthstr = DG_Function.StrTenTo8bitHex(monthstr);
            daystr = DG_Function.StrTenTo8bitHex(daystr);

            string ss = yearstr + monthstr + daystr;

            string str = "0", IDstr = "FF", CMDstr = "A2";

            str = IDstr + CMDstr + ss;

            str = DG_Function.GetSendStr(str);
            if (str != "")
            {
                //定义一个变量，记录发送了几个字节
                int n = 0;
                //16进制发送

                str = DG_Function.DeleteMark(str);
                if (DG_Function.HexCheck(str))//判断十六进制字符串中是否有非法字符
                {
                    n = COM_TXD(str, true);//记录发送的字节数
                }
                else
                    MessageBox.Show("发送区内有非法十六进制字符！", "ERROR");

            }
            else
            {
                MessageBox.Show("发送区不能为空！", "ERROR");
            }
        }

        private void timerGrab_Tick(object sender, EventArgs e)
        {
            switch (GrabTimerflag)
            {
                case 0:
                    dif = new DelayInfoForm(12);
                    dif.FormBorderStyle = FormBorderStyle.None;
                    dif.Show();
                    timerGrab.Interval = 1500;
                    foreach (User u in captureinfo.TerminalUsers)
                    {
                        if (u.Connected)
                        {
                            SendMessages("ReadyToStorage,0", u.UserIPEndPoint);
                            log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + "ReadyToStorage,0");
                        }
                    }                  
                    GrabTimerflag = 1;
                    break;
                case 1:
                    timerGrab.Interval = 4000;
                    StartinitialLight();
                    GrabTimerflag = 2;
                    break;
                case 2:
                    timerGrab.Interval = 500;
                    StopinitialLight();
                    GrabTimerflag = 3;
                    break;
                case 3:
                    timerGrab.Interval = 1000;
                    foreach (User u in captureinfo.TerminalUsers)
                    {
                        if (u.Connected)
                        {
                            SendMessages("ReadyToStorage,0", u.UserIPEndPoint);
                            log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + "ReadyToStorage,0");
                        }
                    }
                    GrabTimerflag = 4;
                    break;
                case 4:
                    timerGrab.Interval = 2000;
                    foreach (User u in captureinfo.TerminalUsers)
                    {
                        if (u.Connected)
                        {
                            SendMessages("DelCurrentData,0", u.UserIPEndPoint);
                            log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + "DelCurrentData,0");
                        }
                    }
                    GrabTimerflag = 5;
                    break;
                case 5:
                    timerGrab.Interval = 3000;
                    foreach (User u in captureinfo.TerminalUsers)
                    {
                        if (u.Connected)
                        {
                            SendMessages("ReadyToStorage,0", u.UserIPEndPoint);
                            log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + "ReadyToStorage,0");
                        }
                    }
                    GrabTimerflag = 6;
                    break;
                case 6:
                    GrabTimerflag = 0;
                    buttonGrab.Enabled = true;
                    buttonLight.Enabled = true;
                    timerGrab.Stop();
                    break;
            }
        }

        private void buttonFinishProject_Click(object sender, EventArgs e)
        {
            StartLight();
            foreach (User u in captureinfo.TerminalUsers)
            {
                if (u.Connected)
                {
                    SendMessages("FinishProject,0", u.UserIPEndPoint);
                    log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + "FinishProject,0");
                }
            }
            buttonLight.Enabled = false;
            buttonPreview.Enabled = true;
            buttonGrab.Enabled = false;
            buttonNew.Enabled = false;
            buttonCheckPara.Enabled = true;
            buttonGetCaptureNum.Enabled = false;
            buttonFinishProject.Enabled = false;
            Delayapp(2);
        }

        private void 转换所有数据ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("使用此功能，DepthMode必须为WFOV2x2装箱", "确认", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                foreach (User u in captureinfo.TerminalUsers)
                {
                    if (u.Connected)
                    {
                        SendMessages("TransAll,0", u.UserIPEndPoint);
                        log.WriteLog("向" + u.UserIPEndPoint.ToString() + "发出" + '：' + "TransAll,0");
                    }
                }
            }
                
            
        }

        private void comboBoxSetDelay_SelectedIndexChanged(object sender, EventArgs e)
        {
            int delay = comboBoxSetDelay.SelectedIndex + 1;
            SetDelay(delay);
        }

        private void StartU4D()
        {
            string str = "0", IDstr = "FF", CMDstr = "F5";

            str = IDstr + CMDstr + "08";

            str = DG_Function.GetSendStr(str);
            if (str != "")
            {
                //定义一个变量，记录发送了几个字节
                int n = 0;
                //16进制发送

                str = DG_Function.DeleteMark(str);
                if (DG_Function.HexCheck(str))//判断十六进制字符串中是否有非法字符
                {
                    n = COM_TXD(str, true);//记录发送的字节数
                }
                else
                    MessageBox.Show("发送区内有非法十六进制字符！", "ERROR");

            }
            else
            {
                MessageBox.Show("发送区不能为空！", "ERROR");
            }
        }

        private void Delayapp(int inverval)
        {
            dif = new DelayInfoForm(inverval);
            dif.FormBorderStyle = FormBorderStyle.None;
            //groupBox3.Enabled = groupBox4.Enabled = panel3.Enabled = false;
            dif.ShowDialog();
            //timerAllDelay.Start();
        }
    }
}
