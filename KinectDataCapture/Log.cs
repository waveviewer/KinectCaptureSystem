using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KinectDataCapture
{
    internal class Log
    {
        string logpath;

        public string LogPath
        {
            get { return logpath; }
            set { logpath = value; }
        }
        public Log(string logpath)
        {
            this.logpath = logpath;
        }

        /// <summary>
        /// 写日志
        /// <param name="logType">日志类型</param>
        /// <param name="msg">日志内容</param>
        /// </summary>
        public void WriteLog(string msg)
        {
            System.IO.StreamWriter sw = null;
            try
            {
                if (File.Exists(logpath))
                {
                    //同一天同一类日志以追加形式保存
                    sw = System.IO.File.AppendText(logpath);
                    sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss: ") + msg);
                }
                else
                {
                    sw = new StreamWriter(logpath);
                    sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss: ") + msg);
                }

                sw.Close();
            }
            catch
            { }
        }
    }
}
