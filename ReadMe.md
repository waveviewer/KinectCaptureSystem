# Preliminary
## Install on Ubuntu 20.04

Copied from https://learn.microsoft.com/en-us/dotnet/core/install/linux-ubuntu-2004 

### Install DotNet 7.0

``` bash
wget https://packages.microsoft.com/config/ubuntu/20.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

sudo apt-get update && \
  sudo apt-get install -y dotnet-sdk-7.0

sudo apt-get update && \
  sudo apt-get install -y aspnetcore-runtime-7.0
```

### Install Kinect Azure SDK

The project already includes an installation script `install_azure.sh`, which is copied form https://github.com/juancarlosmiranda/azure_kinect_notes 

``` bash
./install_azure.sh
```

## Install on Ubuntu 22.04
### Install DotNet 7.0
``` bash
sudo apt-get update
sudo apt-get install -y dotnet-sdk-7.0
sudo apt-get install -y aspnetcore-runtime-7.0
```
### Install Kinect Azure SDK
Use script from https://github.com/juancarlosmiranda/azure_kinect_notes 
Reboot the machine after installation.

If success, remove 18.04 and 20.04 PPA from sourcs.list.


# Build & Run
```
git clone git@github.com:waveviewer/KinectCaptureSystem.git
cd KinectCaptureSystem/KinectDataCapture

# check build info
dotnet build  

# run
./bin/x64/Debug/net7.0/KinectDataCapture
```

# Notes
## Kernel32 dll alternative

Since only one function `GetPrivateProfileString()` is imported from kernel32.dll to load config.ini.

Use crossplatform package `ini-parser-netstandard==2.5.2` and reimplement the function `GetINIString()`.

```
dotnet add package ini-parser-netstandard --version 2.5.2
```
## fire wall settings

please allow the firewall on ubuntu to permit the message from master machine by setting:
```
sudo ufw allow from 172.16.9.86 (ip of master machine)
```

## Error & Environment Config
### libusb error
Reference from `https://github.com/microsoft/Azure-Kinect-Sensor-SDK/issues/485`.

1. modify '/etc/default/grub'
```
# change GRUB_CMDLINE_LINUX_DEFAULT="quiet splash" 
GRUB_CMDLINE_LINUX_DEFAULT="quiet splash usbcore.usbfs_memory_mb=1000"
```
2. update linux grub

```
sudo update-grub
```
3. reboot machine

### depth-engine error
If you run this program on the machine itself with one connected monitor, this error would not appear. 
But if you run it via SSH, you should first set the environment variable `DISPLAY=:1`.

```
export DISPLAY=:1
./bin/x64/Debug/net7.0/KinectDataCapture
```

Reference from `https://github.com/microsoft/Azure-Kinect-Sensor-SDK/issues/810`
One reasonable explanation:
Due to Ubuntu's graphic settings, SSH would not invoke display libraries like lib-opengl. However, the depth engine 'libdepthengine.so' relies on a usable OpenGL context.

Solution in https://learn.microsoft.com/en-us/azure/Kinect-dk/troubleshooting#using-azure-kinect-on-headless-linux-system

1. Enable autologin
```
sudo vi /etc/gdm3/custom.conf
# uncomment 
AutomaticLoginEnable = true
AutomaticLogin = kinect03
```

2. reboot the machine without any connected monitors

3. set DISPLAY env variable
```
export DISPLAY:=0
```

### opencv-sharp4 env config
On ubuntu 18.04, the latest verison of OpenCV-Sharp is 4.6.0, install nuget package `OpenCvSharp4` and `OpenCvSharp4.runtime.ubuntu.18.04-x64`
```
dotnet add package OpenCvSharp4.runtime.ubuntu.18.04-x64 --version 4.6.0.20220608
dotnet add package OpenCvSharp4 --version 4.6.0.20220608
```
Check the dependency of OpencvSharp via 
```
ldd libOpenCvSharpExtern.so | grep not
```

The installed `libOpenCvSharpExtern.so` may be lack of dependency `libtesseract.so.4`. You need to install it manually.
```
sudo apt install tesseract-ocr
sudo apt install libtesseract-dev
```

# Config.ini 

TerminalPort: port of slave machine, is 10000+n，n denoted the n-th slave machine. Align with the definition of
Consoleip: ip of master device, checked by ```ipconfig``` 172.16.9.86
TerminalIP: ip of slave device, checked by ```ifconfig``` 172.16.9.85


DepthMode
Hardware Settings https://learn.microsoft.com/zh-cn/azure/kinect-dk/hardware-specification 


 **模式**             | **分辨率**  | **FoI**   | **FPS**   | **工作范围**       | **曝光时间** 
--------------------|-----------|-----------|-----------|------------------|-----------
 NFOV 非装箱           | 640x576   | 75°x65°   | 0、5、15、30 | 0\.5 \- 3\.86 米  | 12\.8 毫秒  
 NFOV 2x2 装箱 \(SW\) | 320x288   | 75°x65°   | 0、5、15、30 | 0\.5 \- 5\.46 米  | 12\.8 毫秒  
 WFOV 2x2 装箱        | 512x512   | 120°x120° | 0、5、15、30 | 0\.25 \- 2\.88 米 | 12\.8 毫秒  
 WFOV 非装箱           | 1024x1024 | 120°x120° | 0、5、15    | 0\.25 \- 2\.21 米 | 20\.3 毫秒  
 被动 IR              | 1024x1024 | 空值        | 0、5、15、30 | 空值               | 1\.6 毫秒   


 **RGB 相机分辨率 \(HxV\)** | **纵横比** | **格式选项**        | **帧速率 \(FPS\)** | **额定 FOV \(HxV\)（处理后）** 
-----------------------|---------|-----------------|-----------------|--------------------------
 3840x2160             | 16:09   | MJPEG           | 0、5、15、30       | 90°x59°                  
 2560x1440             | 16:09   | MJPEG           | 0、5、15、30       | 90°x59°                  
 1920x1080             | 16:09   | MJPEG           | 0、5、15、30       | 90°x59°                  
 1280x720              | 16:09   | MJPEG/YUY2/NV12 | 0、5、15、30       | 90°x59°                  
 4096x3072             | 4:03    | MJPEG           | 0、5、15          | 90°x74\.3°               


# 分辨率-fps-带宽
* 1280x720 30fps 950 MBps ✔️

(1280x720x32x1.5)x30x6 = 972000 KBps = 949.21875 MBps

* 1920x1080 30fps 2140 MBps ✔️

(1920x1080x32x1.5)x30x6 = 2187000 KBps = 2135.7421875 MBps

* 2560x1440 30fps 3800 MBps

(2560x1440x32x1.5)x30x6= 3888000 KBps = 3796.875 MBps

* 3840x2160 30fps 8550 MBps

(3840x2160x32x1.5)x30x6= 8748000 KBps = 8542.96875 MBps

* 4096x3072 15fps 6480 MBps

(4096x3072x32x1.5)x15x6= 6635520 KBps = 6480 MBps

* 2560x1440 15fps 1900 MBps

(2560x1440x32x1.5)x15x6= 1944000 KBps = 1898.4925 MBps

# 实际使用

