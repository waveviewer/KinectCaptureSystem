# Install .NET SDK on Ubuntu 20.04

https://learn.microsoft.com/en-us/dotnet/core/install/linux-ubuntu-2004 

* DotNet 7.0

``` bash
wget https://packages.microsoft.com/config/ubuntu/20.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb
```

``` bash
sudo apt-get update && \
  sudo apt-get install -y dotnet-sdk-7.0

sudo apt-get update && \
  sudo apt-get install -y aspnetcore-runtime-7.0
```

# Install Kinect Azure SDK

https://github.com/juancarlosmiranda/azure_kinect_notes 

``` bash
./install_azure.sh
```


# Kernel32 dll alternative

Since only one function `GetPrivateProfileString()` is imported from kernel32.dll to load config.ini.

Use crossplatform package `ini-parser-netstandard==2.5.2` and reimplement the function `GetINIString()`.

```
dotnet add package ini-parser-netstandard --version 2.5.2
```
