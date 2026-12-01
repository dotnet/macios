#Requires -Version 7.4

param
(
    [Parameter(Mandatory)]
    [String]
    $SourceVersion,

    [String]
    $SourceBranch,

    [String]
    $IsPr
)

$ErrorActionPreference = "Stop"
$PSNativeCommandUseErrorActionPreference = $true

if($IsPr.ToLower() -eq "true") {
    Write-Host "Working on a PR, Undoing the github merge with main."

    # GitHub's merge commit has the target branch first and the queued PR head second.
    $commit = git rev-parse --verify "$SourceVersion^2"

    if ([string]::IsNullOrWhiteSpace($SourceBranch)) {
        # Pipeline-resource triggers retain the PR ref but not System.PullRequest.SourceBranch.
        if ($Env:BUILD_SOURCEBRANCH -match '^refs/pull/([0-9]+)/merge$') {
            $SourceBranch = "pull/$($Matches[1])/head"
            Write-Host "PR source branch unavailable; using local branch $SourceBranch."
        } else {
            throw "The PR source branch or a refs/pull/<number>/merge build ref is required."
        }
    }
    $branch = $SourceBranch -replace '^refs/heads/', ''
    git check-ref-format --branch $branch | Out-Null

    Write-Host "Checking out queued PR commit $commit on branch $branch"
    git checkout -B $branch $commit
    git submodule update --recursive --init
    git clean -xffd
    git submodule foreach --recursive git clean -xffd
    $hash = git rev-parse HEAD

    Write-Host "##vso[task.setvariable variable=GIT_HASH;isOutput=true]$hash"
} else {
    Write-Host "Working on a branch, using current commit"
    $hash = git rev-parse HEAD
    Write-Host "##vso[task.setvariable variable=GIT_HASH;isOutput=true]$hash"
}
