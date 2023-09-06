# Install DotNet 7.0
``` bash
sudo apt-get update
sudo apt-get install -y dotnet-sdk-7.0
sudo apt-get install -y aspnetcore-runtime-7.0
```

# Install Kinect Azure SDK
Use script from https://github.com/juancarlosmiranda/azure_kinect_notes 
Reboot the machine after installation.

If success, remove 18.04 and 20.04 PPA from sourcs.list.

# fire wall settings

please allow the firewall on ubuntu to permit the message from master machine by setting:
```
sudo ufw allow from 172.16.9.86 (ip of master machine)
```

# libusb setting
Reference from `https://github.com/microsoft/Azure-Kinect-Sensor-SDK/issues/485`.

1. modify '/etc/default/grub'
```
# change GRUB_CMDLINE_LINUX_DEFAULT="quiet splash" 
GRUB_CMDLINE_LINUX_DEFAULT="quiet splash usbcore.usbfs_memory_mb=512"
```
2. update linux grub

```
sudo update-grub
```
3. reboot machine

# Build & Run
```
git clone git@github.com:waveviewer/KinectCaptureSystem.git
cd KinectCaptureSystem/KinectDataCapture

# check build info
dotnet build  
dotnet build --configuration Release

# run
./bin/x64/Debug/net7.0/KinectDataCapture
```