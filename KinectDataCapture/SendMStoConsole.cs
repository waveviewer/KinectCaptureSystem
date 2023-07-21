using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using IniParser;
using IniParser.Model;
namespace KinectDataCapture
{
    internal class SendMStoConsole
    {
        int localport = 10001;
        private UdpClient sendUdpClient;
        private UdpClient sendHeartClient;
        //private IPEndPoint clientIPEndPoint;
        string Consoleip = "192.168.11.230";//服务器端IP
        int heartconsoleport = 9999;
        int consoleport = 9800;//服务器端端口
        string localip;//本地ip地址
        IPEndPoint ConsoleIPT;
        IPEndPoint HeartConsoleIPT;
        string inipath;
        Log log;

        //[DllImport("Kernel32")]
        //private static extern int GetPrivateProfileString(string lpAppName, string lpKeyName, string lpDefalt, StringBuilder lpReturnedString, int nSize, string lpFileName);
        //private string GetINIString(string lappname, string key, string path)
        //{
        //    StringBuilder temp = new StringBuilder();
        //    GetPrivateProfileString(lappname, key, "Empty", temp, 255, path);
        //    return temp.ToString();
        //}
        private string GetINIString(string lappname, string key, string path)
        {
            // GetPrivateProfileString(lappname, key, "Empty", temp, 255, path);
            var parser = new FileIniDataParser();
            IniData data = parser.ReadFile(path);
            string temp = data[lappname][key];
            if (temp == null)
            {
                Console.WriteLine("Error: can't find the key");
                return "Empty";
            }
            else
            {
                Console.WriteLine("Find the key");
                return temp;
            }
        }
        public SendMStoConsole(string inipath, Log log)
        {
            this.inipath = inipath;
            this.log = log;
            if (File.Exists(inipath))
            {
                Consoleip = GetINIString("LocalInfo", "Consoleip", inipath);
                localport = int.Parse(GetINIString("LocalInfo", "TerminalPort", inipath));
                RunNet();
            }
            else
            {
                log.WriteLog("配置文件缺失！");
            }
        }

        void RunNet()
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

            ConsoleIPT = new IPEndPoint(IPAddress.Parse(Consoleip), consoleport);
            HeartConsoleIPT = new IPEndPoint(IPAddress.Parse(Consoleip), heartconsoleport);
        }

        /// <summary>
        /// 反馈信息到控制端
        /// </summary>
        private void SendMsgToConsole(object obj)
        {
            try
            {
                string message = (string)obj;
                byte[] sendbyte = Encoding.Unicode.GetBytes(message);
                sendUdpClient.Send(sendbyte, sendbyte.Length, ConsoleIPT);
                sendUdpClient.Close();
            }
            catch (SocketException se)
            {
                log.WriteLog("发送失败" + "(" + se.ToString() + ")");
                return;
            }
        }

        public void SendMessage(string str)
        {
            try
            {
                sendUdpClient = new UdpClient(0);
                SendMsgToConsole(str);
            }
            catch (SocketException se)
            {
                log.WriteLog(se.ToString());
            }
        }

        private void SendHeartToConsole(object obj)
        {
            try
            {
                string message = (string)obj;
                byte[] sendbyte = Encoding.Unicode.GetBytes(message);
                sendHeartClient.Send(sendbyte, sendbyte.Length, HeartConsoleIPT);
                sendHeartClient.Close();
            }
            catch (SocketException se)
            {
                log.WriteLog("发送失败" + "(" + se.ToString() + ")");
                return;
            }
        }

        public void SendMessageThreading(string str)
        {
            try
            {
                sendHeartClient = new UdpClient(0);
                Thread sendMsgThread = new Thread(SendHeartToConsole);
                sendMsgThread.Start(str);
            }
            catch (SocketException se)
            {
                log.WriteLog(se.ToString());
            }
        }
    }
}
