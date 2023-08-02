param (
    [Parameter(Mandatory=$true, Position=0)]
    [string]$NetworkIPRange,

    [Parameter(Mandatory=$true, Position=1)]
    [string]$Netmask,

    [int]$Start = 1,
    [int]$Stop = 254
)

# Function to check if the IP address is responsive
function Test-RemoteHost {
    param([string] $IPAddress)
    $pingResult = Test-Connection -Count 1 -Quiet $IPAddress
    return $pingResult
}

# Call the function to get active machines in the network
Write-Host "networkRange: " $NetworkIPRange
$IPRangeObj = [System.Net.IPAddress]::Parse($NetworkIPRange)
$NetmaskObj = [System.Net.IPAddress]::Parse($Netmask)
$IPRangeInt = [System.BitConverter]::ToUInt32($IPRangeObj.GetAddressBytes(), 0)
$NetmaskInt = [System.BitConverter]::ToUInt32($NetmaskObj.GetAddressBytes(), 0)

# Calculate the subnet address (Subnet Range Start)
$subnetAddressInt = $IPRangeInt -band $NetmaskInt
$subnetAddressBytes = [System.BitConverter]::GetBytes($subnetAddressInt)
$subnetAddress = [System.Net.IPAddress]::new($subnetAddressBytes).ToString()
Write-Host "subnetAddress: " $subnetAddress

# Calculate the IP address of the broadcast address (Subnet Range End)
$broadcastAddressInt = $subnetAddressInt -bor (-bnot $NetmaskInt)
$broadcastAddressBytes = [System.BitConverter]::GetBytes($broadcastAddressInt)
$broadcastAddress = [System.Net.IPAddress]::new($broadcastAddressBytes).ToString()
Write-Host "broadcastAddress: " $broadcastAddress

# Get the IP addresses in the specified range
$lastDotIndex = $subnetAddress.LastIndexOf('.')
$firstPart = $subnetAddress.Substring(0, $lastDotIndex)
$ipAddresses = @()
for ($i = $Start; $i -le $Stop; $i++) { 
    $ip = $firstPart + "." + $i
    $ipAddresses += $ip.ToString()
}

# Discover active machines in the network
$activeMachines = @()
foreach ($ip in $ipAddresses) {
    if (Test-RemoteHost -IPAddress $ip) {
        Write-Host "$ip is active"
        # Uncomment the following line if you want to add active machines to an array
        $activeMachines += $ip
    }
}

# Save the ARP info to a text file (Optional)
Write-Host "Saving the ARP info to a text file"
$fileName = "ActiveMachines.txt"
$arpOutput = arp -a
$arpOutput | Out-File -FilePath $fileName
