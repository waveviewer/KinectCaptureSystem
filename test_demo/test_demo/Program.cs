// main function
//
// 2023/07/14 Zhonghq Create file
//  

using System;
using System.Runtime.InteropServices;
using System.Text;
using IniParser;
using IniParser.Model;

namespace ConsoleApp3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            string iniparser(string lappname, string key, string path)
            {
                // GetPrivateProfileString(lappname, key, "Empty", temp, 255, path);
                var parser = new FileIniDataParser();
                IniData data = parser.ReadFile(path);
                string temp = data[lappname][key];
                if(temp == null)
                {
                    Console.WriteLine("Error: can't find the key");
                    return "Empty";
                } else {
                    Console.WriteLine("Find the key");
                    return temp;
                }
            }
            string inipath = "/home/user/Desktop/KinectCaptureSystem/test_demo/config.ini";
            string localip = iniparser("LocalInfo", "TerminalIP", inipath);
            Console.WriteLine(localip);

            string path = System.IO.Path.Combine("a","b","c");
            Console.WriteLine(path);
            path = string.Format("{0}{1}{2}{3}","a",System.IO.Path.DirectorySeparatorChar,"b","d");
            Console.WriteLine(path);

            path = "123" + System.IO.Path.DirectorySeparatorChar + "5.png";
            Console.WriteLine(path);
        }
    }
}