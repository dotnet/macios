param(
    [Parameter(Mandatory)]
    [string] $Path
)

$ErrorActionPreference = 'Stop'

if (!(Test-Path -LiteralPath $Path -PathType Container)) {
    return
}

$binlogs = @(Get-ChildItem -LiteralPath $Path -Recurse -Force -File -Filter '*.binlog')
if (!$binlogs.Count) {
    return
}

$tokens = @(
    Get-ChildItem env: |
        Where-Object { $_.Name -like 'BINLOG_SECRET_*' -and $_.Value -and $_.Value -notmatch '^\$\(.*\)$' } |
        Select-Object -ExpandProperty Value -Unique |
        ForEach-Object { "-p:$_" }
)

# Use an isolated manifest and feed configuration, not the build's SDK or NuGet configuration.
$toolDirectory = Join-Path ([IO.Path]::GetTempPath()) "macios-binlog-redaction-$([Guid]::NewGuid())"
New-Item -ItemType Directory -Path $toolDirectory | Out-Null
Push-Location -LiteralPath $toolDirectory
try {
    Set-Content -LiteralPath NuGet.config -Value @'
<configuration>
  <packageSources>
    <clear />
    <add key="dotnet-public" value="https://pkgs.dev.azure.com/dnceng/public/_packaging/dotnet-public/nuget/v3/index.json" />
  </packageSources>
</configuration>
'@
    & dotnet new tool-manifest
    if ($LASTEXITCODE -ne 0) {
        throw "Could not create the binlogtool manifest (exit code $LASTEXITCODE)."
    }
    & dotnet tool install binlogtool --local --version 1.0.34 --configfile NuGet.config
    if ($LASTEXITCODE -ne 0) {
        throw "Could not install binlogtool (exit code $LASTEXITCODE)."
    }

    foreach ($binlog in $binlogs) {
        if ($binlog.Attributes -band [IO.FileAttributes]::ReparsePoint) {
            throw 'Cannot redact a linked binlog.'
        }

        # Tool diagnostics can contain unredacted data.
        & dotnet tool run binlogtool redact "--input:$($binlog.FullName)" --in-place @tokens *> $null
        if ($LASTEXITCODE -ne 0) {
            throw "Could not redact '$($binlog.FullName)' (exit code $LASTEXITCODE)."
        }
    }
    Write-Host "Redacted $($binlogs.Count) binlog(s)."
} finally {
    Pop-Location
    Remove-Item -LiteralPath $toolDirectory -Recurse -Force
}
