<#
    .SYNOPSIS
        Files a GitHub issue (or comments on an existing open issue) about a failed Address Sanitizer run.

    .DESCRIPTION
        Nobody watches the weekly Address Sanitizer run, so failures must be reported somewhere
        people will see them. To avoid filing a new issue every week for the same problem, this
        script adds a comment to an open issue with the same title if there is one.

    .PARAMETER Token
        The GitHub token to use.

    .PARAMETER ReportDirectory
        The directory with the Address Sanitizer reports and the failures.txt file written by run-asan-tests.sh.
#>
param (
    [Parameter (Mandatory)]
    [string] $Token,

    [Parameter (Mandatory)]
    [string] $ReportDirectory,

    [string] $Repository = "dotnet/macios",

    [string] $Title = "Weekly Address Sanitizer run failed"
)

$ErrorActionPreference = "Stop"

$headers = @{
    Authorization = "token $Token"
    Accept = "application/vnd.github+json"
}

$buildUrl = "$Env:SYSTEM_COLLECTIONURI$Env:SYSTEM_TEAMPROJECT/_build/results?buildId=$Env:BUILD_BUILDID"

$body = [System.Text.StringBuilder]::new()
$body.AppendLine("The weekly Address Sanitizer run failed: [build $Env:BUILD_BUILDNUMBER]($buildUrl) (commit $Env:BUILD_SOURCEVERSION).") | Out-Null
$body.AppendLine() | Out-Null

$failuresFile = Join-Path $ReportDirectory "failures.txt"
if (Test-Path $failuresFile) {
    $body.AppendLine("Failures:") | Out-Null
    $body.AppendLine() | Out-Null
    foreach ($line in Get-Content $failuresFile) {
        $body.AppendLine("* $line") | Out-Null
    }
} else {
    $body.AppendLine("The job failed before the test script finished (for instance because the build failed, or a step timed out). See the build log for details.") | Out-Null
}

# Don't include the reports themselves: this is a public issue, and the reports may describe
# security problems. The build (and its artifacts) are only visible internally.
$reports = @(Get-ChildItem -Path $ReportDirectory -Filter "asan.*" -File -ErrorAction SilentlyContinue)
$body.AppendLine() | Out-Null
$body.AppendLine("Address Sanitizer wrote $($reports.Length) report(s). The reports and test logs are in the build's ``asan-reports`` artifact.") | Out-Null

$query = [System.Uri]::EscapeDataString("repo:$Repository is:issue is:open in:title `"$Title`"")
$search = Invoke-RestMethod -Uri "https://api.github.com/search/issues?q=$query" -Headers $headers -Method "GET"
$existing = $search.items | Where-Object { $_.title -eq $Title } | Select-Object -First 1

if ($existing) {
    $payload = @{ body = $body.ToString() } | ConvertTo-Json
    Invoke-RestMethod -Uri "https://api.github.com/repos/$Repository/issues/$($existing.number)/comments" -Headers $headers -Method "POST" -Body $payload -ContentType "application/json" | Out-Null
    Write-Host "Added a comment to the existing issue: $($existing.html_url)"
} else {
    $payload = @{ title = $Title; body = $body.ToString() } | ConvertTo-Json
    $issue = Invoke-RestMethod -Uri "https://api.github.com/repos/$Repository/issues" -Headers $headers -Method "POST" -Body $payload -ContentType "application/json"
    Write-Host "Filed a new issue: $($issue.html_url)"
}
