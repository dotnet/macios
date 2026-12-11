# https://docs.microsoft.com/en-us/azure/devops/pipelines/build/variables?view=azure-devops&tabs=yaml
$homeDirectory = "${env:AGENT_HOMEDIRECTORY}"
$buildDirectory = "${env:AGENT_BUILDDIRECTORY}"   # Example: Mac: ~/azdo/_work/1

Write-Host "Agent home directory: ${homeDirectory}"
Write-Host "Agent build directory: ${buildDirectory}"

$platformName = "$env:PLATFORM_NAME"
Write-Host "Platform.Name: ${platformName}"

if (-not ([string]::IsNullOrEmpty($homeDirectory))) {
    if ($platformName -eq 'Windows') {
        Write-Host "Windows"

        $agentDrive = $homeDirectory.Substring(0, 2)
        Write-Host "Agent drive: ${agentDrive}"

        # https://dev.azure.com/devdiv/DevDiv/_git/DeploymentScripts?path=%2FScripts%2FVirtualMachine%2FGetDiskSpace.ps1
        $disks = Get-WmiObject Win32_LogicalDisk
        $disks | ForEach-Object {
                $deviceID = $_.DeviceID
                if ($agentDrive -eq $deviceID) {
                    $driveType = $_.DriveType
                    $volumeName = $_.VolumeName
                    $size = [double]$_.Size
                    $free = [double]$_.FreeSpace

                    if($_.Freespace -ne $null)
                    {
                        [double] $percentFree = ($_.FreeSpace/$_.Size) * 100
                    } else {
                        [double] $percentFree = 0.0
                    }

                    Write-Host "deviceID: ${deviceID}"
                    Write-Host "driveType: ${driveType}"
                    Write-Host "volumeName: ${volumeName}"
                    Write-Host "size: ${size}"
                    Write-Host "free: ${free}"
                    Write-Host "percentFree: ${percentFree}"
                }
        }
    } else {
        Write-Host "IsMacOS: ${IsMacOS}"

        # Mac: df -h /System/Volumes/Data
        #
        # Filesystem      Size   Used  Avail Capacity iused      ifree %iused  Mounted on
        # /dev/disk1s10  918Gi  6.4Gi  892Gi     1%  134955 9621358805    0%   /System/Volumes/Data

        <#
        $results = @"
    Filesystem      Size   Used  Avail Capacity iused      ifree %iused  Mounted on
    /dev/disk1s10  918Gi  6.4Gi  892Gi     1%  134955 9621358805    0%   /System/Volumes/Data
    "@
    #>
        Write-Host "Disk space report for the agent home directory: ${homeDirectory}"
        $results = $(df -h "$homeDirectory")

        $lines = $results.Split([Environment]::NewLine, [System.StringSplitOptions]::RemoveEmptyEntries)
        $items = $lines[1].Split(' ', [System.StringSplitOptions]::RemoveEmptyEntries)      # Note: $lines[0] are the column titles; $lines[1] is the data
        $fileSystem = $items[0]
        $size = $items[1]
        $used = $items[2]
        $free = $items[3]
        $mountedPoint = $items[8]

        Write-Host "fileSystem: ${fileSystem}"
        Write-Host "size: ${size}"
        Write-Host "used: ${used}"
        Write-Host "free: ${free}"
        Write-Host "mountedPoint: ${mountedPoint}"
    }
} else {
    Write-Host "The AGENT_BUILDDIRECTORY environment variable is not set"
}
