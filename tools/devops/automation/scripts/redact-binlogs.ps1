param(
    [Parameter(Mandatory)]
    [string] $Path,

    [string] $DotnetPath = 'dotnet'
)

$ErrorActionPreference = 'Stop'

if (!(Test-Path -LiteralPath $Path -PathType Container)) {
    return
}

$binlogs = @(Get-ChildItem -LiteralPath $Path -Recurse -Force -File | Where-Object { $_.Extension -ieq '.binlog' })
if (!$binlogs.Count) {
    return
}

$tokens = @(
    Get-ChildItem env: |
        Where-Object { $_.Name -like 'BINLOG_SECRET_*' -and $_.Value -and $_.Value -notmatch '^\$\(.*\)$' } |
        Select-Object -ExpandProperty Value -Unique |
        ForEach-Object { "-p:$_" }
)

# Resolve the SDK outside the checkout's global.json and use an isolated feed configuration.
$toolDirectory = Join-Path ([IO.Path]::GetTempPath()) "macios-binlog-redaction-$([Guid]::NewGuid())"
New-Item -ItemType Directory -Path $toolDirectory | Out-Null
$previousRollForwardToPrerelease = $env:DOTNET_ROLL_FORWARD_TO_PRERELEASE
Push-Location -LiteralPath $toolDirectory
try {
    # The build SDK may only have a newer preview runtime, while binlogtool targets .NET 10.
    $env:DOTNET_ROLL_FORWARD_TO_PRERELEASE = '1'
    Set-Content -LiteralPath NuGet.config -Value @'
<configuration>
  <packageSources>
    <clear />
    <add key="dotnet-public" value="https://pkgs.dev.azure.com/dnceng/public/_packaging/dotnet-public/nuget/v3/index.json" />
  </packageSources>
</configuration>
'@
    & $DotnetPath tool install binlogtool --tool-path tools --version 1.0.34 --configfile NuGet.config
    if ($LASTEXITCODE -ne 0) {
        throw "Could not install binlogtool (exit code $LASTEXITCODE)."
    }
    $binlogTool = @(Get-ChildItem -LiteralPath tools -Recurse -Force -File -Filter BinlogTool.dll)
    if ($binlogTool.Count -ne 1) {
        throw "Could not find BinlogTool.dll ($($binlogTool.Count) matches)."
    }

    if ($binlogs | Where-Object { $_.Attributes -band [IO.FileAttributes]::ReparsePoint }) {
        throw 'Cannot redact a linked binlog.'
    }

    # Pass the secrets in a response file to keep them off the command line, and redact all binlogs in a
    # single run. binlogtool splits the response file on whitespace, so quote every argument.
    $arguments = @('--in-place') + @($binlogs | ForEach-Object { "--input:$($_.FullName)" }) + $tokens
    if ($arguments | Where-Object { $_ -match '["\r\n]' }) {
        throw 'Cannot redact a secret or path that contains a double quote or a line break.'
    }
    $responseFile = Join-Path $toolDirectory 'redact.rsp'
    Set-Content -LiteralPath $responseFile -Value ($arguments | ForEach-Object { "`"$_`"" })

    # Run the tool directly: 'dotnet tool run' would expand the response file and pass the secrets
    # on the tool's command line. Tool diagnostics can contain unredacted data.
    & $DotnetPath exec --roll-forward Major $binlogTool[0].FullName redact "@$responseFile" *> $null
    if ($LASTEXITCODE -ne 0) {
        throw "Could not redact the binlogs (exit code $LASTEXITCODE)."
    }
    Write-Host "Redacted $($binlogs.Count) binlog(s)."
} finally {
    $env:DOTNET_ROLL_FORWARD_TO_PRERELEASE = $previousRollForwardToPrerelease
    Pop-Location
    Remove-Item -LiteralPath $toolDirectory -Recurse -Force
}
