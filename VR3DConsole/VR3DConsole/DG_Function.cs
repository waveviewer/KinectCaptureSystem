using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace VR3DConsole
{
    public static class DG_Function
    {
        //****************************************************************************************************************
        //CRC编码表
        //
        //****************************************************************************************************************
        private static readonly UInt16[] crc_table =
        {
            0x0000, 0x1021, 0x2042, 0x3063, 0x4084, 0x50a5, 0x60c6, 0x70e7,
            0x8108, 0x9129, 0xa14a, 0xb16b, 0xc18c, 0xd1ad, 0xe1ce, 0xf1ef,
            0x1231, 0x0210, 0x3273, 0x2252, 0x52b5, 0x4294, 0x72f7, 0x62d6,
            0x9339, 0x8318, 0xb37b, 0xa35a, 0xd3bd, 0xc39c, 0xf3ff, 0xe3de,
            0x2462, 0x3443, 0x0420, 0x1401, 0x64e6, 0x74c7, 0x44a4, 0x5485,
            0xa56a, 0xb54b, 0x8528, 0x9509, 0xe5ee, 0xf5cf, 0xc5ac, 0xd58d,
            0x3653, 0x2672, 0x1611, 0x0630, 0x76d7, 0x66f6, 0x5695, 0x46b4,
            0xb75b, 0xa77a, 0x9719, 0x8738, 0xf7df, 0xe7fe, 0xd79d, 0xc7bc,
            0x48c4, 0x58e5, 0x6886, 0x78a7, 0x0840, 0x1861, 0x2802, 0x3823,
            0xc9cc, 0xd9ed, 0xe98e, 0xf9af, 0x8948, 0x9969, 0xa90a, 0xb92b,
            0x5af5, 0x4ad4, 0x7ab7, 0x6a96, 0x1a71, 0x0a50, 0x3a33, 0x2a12,
            0xdbfd, 0xcbdc, 0xfbbf, 0xeb9e, 0x9b79, 0x8b58, 0xbb3b, 0xab1a,
            0x6ca6, 0x7c87, 0x4ce4, 0x5cc5, 0x2c22, 0x3c03, 0x0c60, 0x1c41,
            0xedae, 0xfd8f, 0xcdec, 0xddcd, 0xad2a, 0xbd0b, 0x8d68, 0x9d49,
            0x7e97, 0x6eb6, 0x5ed5, 0x4ef4, 0x3e13, 0x2e32, 0x1e51, 0x0e70,
            0xff9f, 0xefbe, 0xdfdd, 0xcffc, 0xbf1b, 0xaf3a, 0x9f59, 0x8f78,
            0x9188, 0x81a9, 0xb1ca, 0xa1eb, 0xd10c, 0xc12d, 0xf14e, 0xe16f,
            0x1080, 0x00a1, 0x30c2, 0x20e3, 0x5004, 0x4025, 0x7046, 0x6067,
            0x83b9, 0x9398, 0xa3fb, 0xb3da, 0xc33d, 0xd31c, 0xe37f, 0xf35e,
            0x02b1, 0x1290, 0x22f3, 0x32d2, 0x4235, 0x5214, 0x6277, 0x7256,
            0xb5ea, 0xa5cb, 0x95a8, 0x8589, 0xf56e, 0xe54f, 0xd52c, 0xc50d,
            0x34e2, 0x24c3, 0x14a0, 0x0481, 0x7466, 0x6447, 0x5424, 0x4405,
            0xa7db, 0xb7fa, 0x8799, 0x97b8, 0xe75f, 0xf77e, 0xc71d, 0xd73c,
            0x26d3, 0x36f2, 0x0691, 0x16b0, 0x6657, 0x7676, 0x4615, 0x5634,
            0xd94c, 0xc96d, 0xf90e, 0xe92f, 0x99c8, 0x89e9, 0xb98a, 0xa9ab,
            0x5844, 0x4865, 0x7806, 0x6827, 0x18c0, 0x08e1, 0x3882, 0x28a3,
            0xcb7d, 0xdb5c, 0xeb3f, 0xfb1e, 0x8bf9, 0x9bd8, 0xabbb, 0xbb9a,
            0x4a75, 0x5a54, 0x6a37, 0x7a16, 0x0af1, 0x1ad0, 0x2ab3, 0x3a92,
            0xfd2e, 0xed0f, 0xdd6c, 0xcd4d, 0xbdaa, 0xad8b, 0x9de8, 0x8dc9,
            0x7c26, 0x6c07, 0x5c64, 0x4c45, 0x3ca2, 0x2c83, 0x1ce0, 0x0cc1,
            0xef1f, 0xff3e, 0xcf5d, 0xdf7c, 0xaf9b, 0xbfba, 0x8fd9, 0x9ff8,
            0x6e17, 0x7e36, 0x4e55, 0x5e74, 0x2e93, 0x3eb2, 0x0ed1, 0x1ef0
        };


        //****************************************************************************************************************
        //计算一个byte数组的CRC校验值
        //
        //****************************************************************************************************************
        public static byte CheckRxdStr(string str, out string datStr)
        {
            string Head, Len, Tail, CRC, Dat;
            str = DeleteMark(str);
            Head = str.Substring(0, 2);
            Tail = str.Substring(str.Length - 2, 2);
            CRC = str.Substring(str.Length - 6, 4);
            Len = str.Substring(2, 2);
            Dat = str.Substring(4, str.Length - 10);
            datStr = Dat;
            if (string.Compare(Head, "55", true) == 0)//判断头是否正确，不区分大小写
            {
                if (string.Compare(Tail, "fe", true) == 0)//判断尾是否正确
                {
                    if (Convert.ToByte(Len) == Dat.Length / 2)//判断数据个数是否正确
                    {
                        if (string.Compare(CRC, GetStrCrc(Dat), true) == 0)//判断CRC校验
                        {

                            return 1;
                        }
                        else
                            return 0;
                    }
                    else
                        return 0;
                }
                else
                    return 0;
            }
            else
                return 0;
        }

        //****************************************************************************************************************
        //获取一个字符串的CRC值
        //输出CRC十六进制形式的字符串
        //****************************************************************************************************************
        public static string GetStrCrc(string str)
        {
            byte temp = 0;
            byte[] crcdat = new byte[2];
            UInt16 crc = 0;
            UInt16 i;
            str = DeleteMark(str);//除去所有的标记符号“ ”“，”“,” 
            if (HexCheck(str))
            {
                str = HexStr(str);
                byte[] abc = HexStrToByte(str);
                for (i = 0; i < str.Length / 2; i++)
                {
                    temp = (byte)(crc / 256);
                    crc <<= 8;
                    crc ^= crc_table[temp ^ (abc[i])];
                }
            }
            crcdat[0] = (byte)(crc / 256);
            crcdat[1] = (byte)(crc % 256);
            str = "" + GetHexString(crcdat, 0, 2);
            str = DeleteMark(str);
            return str;
        }

        //****************************************************************************************************************
        //计算一个byte数组的CRC校验值
        //
        //****************************************************************************************************************
        public static string GetSendStr(string str)
        {
            byte temp = 0;
            byte[] crcdat = new byte[2];
            UInt16 crc = 0;
            UInt16 i;
            str = DeleteMark(str);//除去所有的标记符号“ ”“，”“,” 
            if (HexCheck(str))
            {
                str = HexStr(str);
                byte[] abc = HexStrToByte(str);
                for (i = 0; i < str.Length / 2; i++)
                {
                    temp = (byte)(crc / 256);
                    crc <<= 8;
                    crc ^= crc_table[temp ^ (abc[i])];
                }
            }
            crcdat[0] = (byte)(crc / 256);
            crcdat[1] = (byte)(crc % 256);
            string len = Convert.ToString(str.Length / 2, 16);
            if (len.Length < 2) len = "0" + len;
            str = "55" + len + str + GetHexString(crcdat, 0, 2) + "fe";
            str = DeleteMark(str);
            return str;
        }

        //****************************************************************************************************************
        //将十进制形式的字符串型转化成32位十六进制形式的字符串
        //
        //****************************************************************************************************************
        public static string StrTenTo32bitHex(string str10)
        {
            string str;
            byte[] temp = { 0, 0, 0, 0 };
            Int32 freq = Convert.ToInt32(str10);
            byte[] byteArray = BitConverter.GetBytes(freq);
            temp[0] = byteArray[3]; temp[1] = byteArray[2]; temp[2] = byteArray[1]; temp[3] = byteArray[0];
            str = "" + GetHexString(temp, 0, 4);
            return str;
        }

        //****************************************************************************************************************
        //将十进制形式的字符串型转化成8位十六进制形式的字符串
        //
        //****************************************************************************************************************
        public static string StrTenTo8bitHex(string str10)
        {
            string str;
            byte[] temp = { 0, 0, 0, 0 };
            Int32 freq = Convert.ToInt32(str10);
            byte[] byteArray = BitConverter.GetBytes(freq);
            temp[0] = byteArray[3]; temp[1] = byteArray[2]; temp[2] = byteArray[1]; temp[3] = byteArray[0];
            str = "" + GetHexString(temp, 3, 1);
            return str;
        }

        //****************************************************************************************************************
        //获取当前时间
        //ms = 0：时：分：秒    ms = 1： 时：分：秒 毫秒  ms = 2： 年-月-日 时：分
        //****************************************************************************************************************
        public static string NowTime(int ms)
        {
            System.DateTime currentTime = new System.DateTime();
            currentTime = System.DateTime.Now;
            if (ms == 0)
                return currentTime.ToString();
            else if (ms == 1)
                return currentTime.ToString() + " " + currentTime.Millisecond.ToString();
            else if (ms == 2)
                return currentTime.ToString("g");
            else
                return currentTime.ToString();
        }

        //****************************************************************************************************************
        //去除字符串空格、逗号函数
        //****************************************************************************************************************
        public static string DeleteMark(string str)
        {
            str = str.Replace(" ", "");  //去除空格
            str = str.Replace("，", ""); //去除中文逗号
            str = str.Replace(",", "");  //去除英文逗号
            str = str.Replace(".", ""); //去除英文句号
            str = str.Replace(";", ""); //去除英文分号
            str = str.Replace("；", "");//去除中文分号
            return str;
        }

        //****************************************************************************************************************
        //    Function:   Str_Add_Blank()
        //    Operate :   加空格，奇数长度倒数第二位添“0”
        //****************************************************************************************************************
        public static string Str_Add_Blank(string str)
        {
            int i, len;
            str = HexStr(str);//字符串转化成十六进制字符串
            len = str.Length / 2;

            for (i = 0; i < len; i++)
                str = str.Insert(2 + 3 * i, " ");
            return str;
        }

        /************************************************************************************************************************
        Function:   HexCheck()
        Operate :   判断字符串中是否有非法十六进制字符
        ************************************************************************************************************************/
        public static bool HexCheck(string str)
        {
            int i, len = str.Length;
            byte[] tempdata = Encoding.UTF8.GetBytes(str);
            for (i = 0; i < len; i++)
            {
                byte temp = tempdata[i];
                if (temp <= 102)
                {
                    if (temp >= 97)
                    {
                        ;//此字符正确小写字母
                    }
                    else
                    {
                        if (temp <= 70)
                        {
                            if (temp >= 65)
                            {
                                ;//此字符正确大写字母
                            }
                            else
                            {
                                if (temp <= 57)
                                {
                                    if (temp >= 47)
                                    {
                                        ;//此字符为数字
                                    }
                                    else
                                    {
                                        return false;
                                    }
                                }
                                else
                                {
                                    return false;
                                }
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        /************************************************************************************************************************
        Function:   StrNone()
        Operate :   空字符串返回ture，非空字符串返回false
        ************************************************************************************************************************/
        public static bool NoneStr(string str)
        {
            if (str == "")
                return true;
            else
                return false;
        }

        /************************************************************************************************************************
        Function:   GetHexString()
        Operate :   将接受到得byte数组转化成十六进制显示
        调用方法    str = "" + GetHexString(byteArray, 0, 4);
        ************************************************************************************************************************/
        public static StringBuilder GetHexString(byte[] data, int offset, int length)
        {
            StringBuilder sb = new StringBuilder(length * 3);
            for (int i = offset; i < (offset + length); i++)
            {
                sb.Append(data[i].ToString("X2") + " ");
            }
            return sb;
        }

        /************************************************************************************************************************
        Function:   HexStr()
        Operate :   将字符串转换成十六进制字符串
        ************************************************************************************************************************/
        public static string HexStr(string str)
        {
            str = DeleteMark(str);// 删除字符串中的空格、中英文逗号
            int len = str.Length;

            if (len % 2 != 0)//判断倒数第二位是否需要加“0”
            {
                str = str.Insert(len - 1, "0");
                len++;
            }
            return str;
        }

        /************************************************************************************************************************
        Function:   HexStrToByte()
        Operate :   将十六进制的字符串转化成Byte数组
        ************************************************************************************************************************/
        public static byte[] HexStrToByte(string str)
        {
            byte[] data;
            int i, len;
            str = HexStr(str);
            len = str.Length;

            data = new byte[len / 2];//定义data数组的长度

            for (i = 0; i < str.Length / 2; i++)
            {
                int nh = (byte)str[i * 2];//取高位
                nh = Alpha(nh);
                int nl = (byte)(str[i * 2 + 1]);//取地位
                nl = Alpha(nl);
                data[i] = (byte)(nh * 16 + nl);//将16进制转换成10进制

            }
            return data;

        }

        /************************************************************************************************************************
        Function:   Alpha(int abc)
        Operate :   判断十六进制字符是字母还是数字，输出对应的数值
        ************************************************************************************************************************/
        public static int Alpha(int abc)
        {
            if ((abc >= 65) && (abc <= 70))//大写字母
                abc -= 55;
            else if ((abc >= 97) && (abc <= 102))//小写字母
                abc -= 87;
            else//数字
                abc -= 48;
            return abc;
        }
        /************************************************************************************************************************
        Function:   CharToAsc()
        Operate :   字符转换成ASCII
        ************************************************************************************************************************/
        public static int CharToAsc(string character)
        {
            System.Text.ASCIIEncoding asciiEncoding = new System.Text.ASCIIEncoding();
            int intAsciiCode = (int)asciiEncoding.GetBytes(character)[0];
            return (intAsciiCode);
        }

        /************************************************************************************************************************
        Function:   AscToChar()
        Operate :   ASCII码转字符：//if (asciiCode >= 0 && asciiCode <= 255)
        ************************************************************************************************************************/
        public static string AscToChar(int asciiCode)
        {
            System.Text.ASCIIEncoding asciiEncoding = new System.Text.ASCIIEncoding();
            byte[] byteArray = new byte[] { (byte)asciiCode };
            string strCharacter = asciiEncoding.GetString(byteArray);
            return (strCharacter);
        }

        /************************************************************************************************************************
        Function:   DG_Error(string str)
        Operate :   提示框
        ************************************************************************************************************************/
        public static void DG_Error(string str)
        {
            throw new Exception(str);
        }

        /************************************************************************************************************************
        Function:   MsgBox(string str)
        Operate :   提示框
        ************************************************************************************************************************/
        public static void MsgBox(string str)
        {
            MessageBox.Show(str);
        }

        /************************************************************************************************************************
        Function:   NewLine()
        Operate :   换行操作
        ************************************************************************************************************************/
        public static string NewLine()
        {
            return "\r\n";
        }

        /************************************************************************************************************************
        Function:   NewLine()
        Operate :   换行操作
        ************************************************************************************************************************/
        public static System.Drawing.Color RGB(int R, int G, int B)
        {
            return System.Drawing.Color.FromArgb(R, G, B);
        }

        /************************************************************************************************************************
        Function:   Delay(int ms)
        Operate :   毫秒级延时
        ************************************************************************************************************************/
        public static void Delay(int ms)
        {
            System.Threading.Thread.Sleep(ms);//延时100ms
        }

        /************************************************************************************************************************
        Function:   SoftValid()
        Operate :   判断软件是否在有效期内
        ************************************************************************************************************************/
        public static Boolean SoftValid()
        {
            System.DateTime currentTime = new System.DateTime();
            currentTime = System.DateTime.Now;

            Int32 Tvalid = (Int32)Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\tryTimes", "UseTimes", 0); //获取软件有效期
            if (currentTime.Year * 10000 + currentTime.Month * 100 + currentTime.Day < Tvalid) //判断但前时间是否在有效期内
            {   //未过期
                return true;
            }
            else//过期
            {
                return false;
            }
        }

        /************************************************************************************************************************
        Function:   SoftValidAdd(int AddYear)
        Operate :   延长软件有效期
        ************************************************************************************************************************/
        public static void SoftValidAdd(int AddYear)
        {
            System.DateTime currentTime = new System.DateTime();
            currentTime = System.DateTime.Now;
            Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\tryTimes", "UseTimes", (currentTime.Year + AddYear) * 1000 + currentTime.Month * 100 + currentTime.Day);//将软件使用次数写入注册表
        }

        /************************************************************************************************************************
                MatchCollection mc = Regex.Matches(str_tx, @"(?i)[\da-f]{2}");//只用正则得到有效的十六进制数
                List<byte> buf = new List<byte>();//填充到这个临时列表中
                foreach (Match m in mc)//依次添加到列表中
                    buf.Add(byte.Parse(m.Value));
         ************************************************************************************************************************/
    }
}
