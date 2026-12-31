$ErrorActionPreference = 'Stop'
Import-Module "$PSScriptRoot/MaciosCI.psd1"

# Zip up all the binlogs into one file
Invoke-SshCommand `
  -RemoteHost "$Env:MAC_AGENT_IP" `
  -RemoteUserName "$Env:MAC_AGENT_USER" `
  -- `
  "$Env:MAC_AGENT_BUILD_SOURCESDIRECTORY/$Env:BUILD_REPOSITORY_TITLE/tests/dotnet/Windows/collect-binlogs.sh"

$tempDirectory = Join-Path $Env:AGENT_TEMPDIRECTORY "remote-binlogs-$([Guid]::NewGuid())"
New-Item -ItemType Directory -Path $tempDirectory | Out-Null
try {
  $rawZip = Join-Path $tempDirectory 'raw.zip'
  Invoke-SshDownload `
    -RemoteHost "$Env:MAC_AGENT_IP" `
    -RemoteUserName "$Env:MAC_AGENT_USER" `
    -Source "/Users/$Env:MAC_AGENT_USER/remote_build_testing/windows-remote-logs.zip" `
    -Target $rawZip

  $logs = Join-Path $tempDirectory 'logs'
  [IO.Compression.ZipFile]::ExtractToDirectory($rawZip, $logs)
  & "$PSScriptRoot/redact-binlogs.ps1" -Path $logs

  $redactedZip = Join-Path $tempDirectory 'windows-remote-logs.zip'
  [IO.Compression.ZipFile]::CreateFromDirectory($logs, $redactedZip)
  $binlogArtifact = "$Env:BUILD_ARTIFACTSTAGINGDIRECTORY/windows-binlogs"
  $htmlReport = "$Env:BUILD_SOURCESDIRECTORY/$Env:BUILD_REPOSITORY_TITLE/jenkins-results"
  New-Item -ItemType Directory -Force -Path $binlogArtifact, $htmlReport | Out-Null
  Copy-Item -LiteralPath $redactedZip -Destination $binlogArtifact
  Copy-Item -LiteralPath $redactedZip -Destination $htmlReport
} finally {
  Remove-Item -LiteralPath $tempDirectory -Recurse -Force
}
