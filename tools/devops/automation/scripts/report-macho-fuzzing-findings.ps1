<#
    .SYNOPSIS
        Files Azure DevOps bugs for crashes and hangs found by tests/fuzzing/MachO/run.sh.

    .DESCRIPTION
        Crashes are replayed with the uninstrumented harness and grouped by exception
        type and top stack frame, and hangs are grouped together. Each group gets one
        bug; if an active bug with the same title already exists, a comment is added
        instead. The script fails if anything was found, so the build shows the problem.
#>
param
(
    [Parameter(Mandatory)]
    [string]
    $FindingsDirectory,

    [Parameter(Mandatory)]
    [string]
    $Dotnet,

    [Parameter(Mandatory)]
    [string]
    $ArtifactName
)

Import-Module "$PSScriptRoot/MaciosCI.psd1"

function Get-CrashSignature {
    param ([string] $InputPath)

    $stdout = New-TemporaryFile
    $stderr = New-TemporaryFile
    try {
        $process = Start-Process -FilePath $Dotnet -ArgumentList @("$FindingsDirectory/replay/MachO.Fuzz.dll", "--replay", $InputPath) -RedirectStandardOutput $stdout -RedirectStandardError $stderr -NoNewWindow -PassThru
        if (-not $process.WaitForExit(60000)) {
            $process.Kill($true)
            return @{ Signature = "timeout"; Output = "" }
        }
        $output = Get-Content -Raw $stderr
        if ($process.ExitCode -eq 0) {
            return @{ Signature = "crash that doesn't reproduce outside AFL++"; Output = $output }
        }

        $type = "unknown exception"
        if ($output -match "Unhandled exception\. ([^:\s]+)") {
            $type = $Matches[1]
        }
        $frame = ""
        if ($output -match "(?m)^\s+at ([^(\r\n]+)") {
            $frame = " in $($Matches[1].Trim())"
        }
        return @{ Signature = "$type$frame"; Output = $output }
    } finally {
        Remove-Item $stdout, $stderr
    }
}

$aflDirectory = Join-Path $FindingsDirectory "default"
$groups = [ordered]@{}

foreach ($file in Get-ChildItem -Path (Join-Path $aflDirectory "crashes") -Filter "id*" -ErrorAction SilentlyContinue) {
    $result = Get-CrashSignature -InputPath $file.FullName
    if (-not $groups.Contains($result.Signature)) {
        $groups[$result.Signature] = @{ Files = @(); Output = $result.Output }
    }
    $groups[$result.Signature].Files += $file
}

foreach ($file in Get-ChildItem -Path (Join-Path $aflDirectory "hangs") -Filter "id*" -ErrorAction SilentlyContinue) {
    if (-not $groups.Contains("timeout")) {
        $groups["timeout"] = @{ Files = @(); Output = "" }
    }
    $groups["timeout"].Files += $file
}

if ($groups.Count -eq 0) {
    Write-Host "The fuzzer didn't find any crashes or hangs."
    exit 0
}

$buildUrl = "$Env:SYSTEM_TEAMFOUNDATIONCOLLECTIONURI$Env:SYSTEM_TEAMPROJECT/_build/results?buildId=$Env:BUILD_BUILDID"
$failedToReport = $false

foreach ($signature in $groups.Keys) {
    $group = $groups[$signature]
    $title = "[Fuzzing] Mach-O parser: $signature"
    if ($title.Length -gt 255) {
        $title = $title.Substring(0, 255)
    }

    $sample = $group.Files[0]
    $fileNames = ($group.Files | ForEach-Object { [System.Net.WebUtility]::HtmlEncode($_.Name) }) -join "<br />"
    $message = @"
<div>The nightly fuzzing build found $($group.Files.Count) input(s) that make the Mach-O parser fail: <b>$([System.Net.WebUtility]::HtmlEncode($signature))</b>.</div>
<div><br /></div>
<div>Build: <a href='$buildUrl'>$buildUrl</a></div>
<div>The inputs are in the '$ArtifactName' artifact of that build:</div>
<div>$fileNames</div>
<div><br /></div>
<div>To reproduce, run <code>dotnet MachO.Fuzz.dll --replay &lt;input&gt;</code> from the 'replay' directory in the same artifact, or build tests/fuzzing/MachO.</div>
"@
    if ($sample.Length -le 4096) {
        $base64 = [Convert]::ToBase64String([System.IO.File]::ReadAllBytes($sample.FullName))
        $message += "<div><br /></div><div>Base64 of $([System.Net.WebUtility]::HtmlEncode($sample.Name)):</div><pre>$base64</pre>"
    }
    if (-not [string]::IsNullOrEmpty($group.Output)) {
        $message += "<div><br /></div><div>Replay output:</div><pre>$([System.Net.WebUtility]::HtmlEncode($group.Output))</pre>"
    }

    Write-Host "##vso[task.logissue type=error]$title ($($group.Files.Count) input(s))"
    $workItemId = Find-AzureDevOpsWorkItemWithTitle -Title $title
    if ($workItemId -gt 0) {
        Write-Host "There's already an active work item ($workItemId) for this problem, adding a comment."
        $url = New-AzureDevOpsWorkItemComment -WorkItemId $workItemId -Comment $message
    } else {
        $url = New-AzureDevOpsWorkItem -Title $title -Message $message
    }

    if ([string]::IsNullOrEmpty($url)) {
        $failedToReport = $true
    } else {
        Write-Host "Reported: $url"
    }
}

if ($failedToReport) {
    Write-Host "##vso[task.logissue type=error]Failed to report one or more fuzzing findings to Azure DevOps."
}
exit 1
