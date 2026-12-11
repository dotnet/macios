if ($IsWindows) {
    $platformName = "Windows"
} elseif ($IsMacOS) {
    $platformName = "Mac"
} elseif ($IsLinux) {
    $platformName = 'Linux'
}
Write-Host "Setting Platform.Name: ${platformName}"
Write-Host "##vso[task.setvariable variable=Platform.Name]$platformName"
