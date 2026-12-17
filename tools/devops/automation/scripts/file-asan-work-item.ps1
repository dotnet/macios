<#
    .SYNOPSIS
        Files an Azure DevOps work item (or comments on an existing active work item) about a failed Address Sanitizer run.

    .DESCRIPTION
        Nobody watches the weekly Address Sanitizer run, so failures must be reported somewhere
        people will see them. The reports may describe security problems, so they're filed as
        (private) Azure DevOps work items, not as (public) GitHub issues.

        To avoid filing a new work item every week for the same problem, this script adds a
        comment to an active work item with the same title if there is one.

        The ACCESSTOKEN environment variable must contain a token that can create work items.

    .PARAMETER ReportDirectory
        The directory with the Address Sanitizer reports and the failures.txt file written by run-asan-tests.sh.
#>
param (
    [Parameter (Mandatory)]
    [string] $ReportDirectory,

    [string] $Title = "[CI] Weekly Address Sanitizer run failed"
)

$ErrorActionPreference = "Stop"

Import-Module "$PSScriptRoot/MaciosCI.psd1"

function Add-Line ([string] $Html = "") {
    $body.AppendLine("<div>$Html</div>") | Out-Null
}

$buildUrl = "$Env:SYSTEM_COLLECTIONURI$Env:SYSTEM_TEAMPROJECT/_build/results?buildId=$Env:BUILD_BUILDID"
$maxReportLength = 20000

$body = [System.Text.StringBuilder]::new()
Add-Line "The weekly Address Sanitizer run failed: <a href='$buildUrl'>build $Env:BUILD_BUILDNUMBER</a> (commit $Env:BUILD_SOURCEVERSION)."
Add-Line "<br />"

$failuresFile = Join-Path $ReportDirectory "failures.txt"
if (Test-Path $failuresFile) {
    Add-Line "Failures:"
    $body.AppendLine("<ul>") | Out-Null
    foreach ($line in Get-Content $failuresFile) {
        $body.AppendLine("<li>$([System.Net.WebUtility]::HtmlEncode($line))</li>") | Out-Null
    }
    $body.AppendLine("</ul>") | Out-Null
} else {
    Add-Line "The job failed before the test script finished (for instance because the build failed, or a step timed out). See the build log for details."
}

# Only include the first few reports, to keep the work item at a reasonable size.
$reports = @(Get-ChildItem -Path $ReportDirectory -Filter "asan.*" -File -ErrorAction SilentlyContinue)
foreach ($report in ($reports | Select-Object -First 5)) {
    $content = Get-Content -Raw $report.FullName
    if ($content.Length -gt $maxReportLength) {
        $content = $content.Substring(0, $maxReportLength) + "`n[...]"
    }
    Add-Line "<br />"
    Add-Line "<b>$([System.Net.WebUtility]::HtmlEncode($report.Name))</b>:"
    $body.AppendLine("<pre>$([System.Net.WebUtility]::HtmlEncode($content))</pre>") | Out-Null
}

if ($reports.Length -gt 5) {
    Add-Line "$($reports.Length - 5) more report(s) not shown."
}

Add-Line "<br />"
Add-Line "All the reports and test logs are in the build's <code>asan-reports</code> artifact."

$message = $body.ToString()
$workItemId = Find-AzureDevOpsWorkItemWithTitle -Title $Title
if ($workItemId -gt 0) {
    $url = New-AzureDevOpsWorkItemComment -WorkItemId $workItemId -Comment $message | Select-Object -Last 1
} else {
    $url = New-AzureDevOpsWorkItem -Title $Title -Message $message | Select-Object -Last 1
}

# The functions above log errors instead of throwing, so check the result here.
if (-not $url) {
    throw "Failed to file a work item about the failed Address Sanitizer run."
}
Write-Host "Reported the failure in $url"
