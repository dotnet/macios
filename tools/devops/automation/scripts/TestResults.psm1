using module ".\\GitHub.psm1"

class TestSuite {
    [string] $Label
    [TestConfiguration[]] $TestConfigurations

    TestSuite (
        [string] $label
    )
    {
        $this.Label = $label
    }

    [string]
    ToString() {
        return $this.Label
    }
}

class TestConfiguration {
    [TestSuite] $Suite
    [string] $Title
    [string] $Platform
    [string] $Context
    [string] $TestStage
    [string] $DisplayName
    [bool] $IsMacTest

    TestConfiguration (
        [TestSuite] $suite,
        [string] $title,
        [string] $platform,
        [string] $context,
        [string] $testStage
    )
    {
        $this.Suite = $suite
        $this.Title = $title
        $this.Platform = $platform
        $this.Context = $context
        $this.TestStage = $testStage
        $this.DisplayName = ""
        $this.IsMacTest = $false
    }
    
    [string]
    ToString() {
        return "$($this.Suite.Label) : $($this.Title) - $($this.Platform) - $($this.Context) - $($this.TestStage)"
    }
}

class TestResult {
    [string] $ResultsPath # path to the file with the results
    [string] $CommitOid
    [string] $TestsJobStatus # the value of the env var that lets us know if the tests passed or not can be null or empty
    [TestConfiguration] $TestConfiguration
    [int] $Attempt
    [string] $Label
    [string] $Title
    [string] $Platform
    [string] $Context
    [string] $TestStage
    [string] $DisplayName
    [bool] $IsMacTest
    [bool] $VSDropsPublishFailed
    hidden [int] $Passed
    hidden [int] $Failed
    hidden [bool] $Skipped = $false
    hidden [string[]] $NotTestSummaryLabels = @()

    TestResult (
        [string] $path,
        [string] $status,
        [TestConfiguration] $testConfiguration,
        [int] $attempt
    ) {
        $this.ResultsPath = $path
        $this.TestsJobStatus = $status
        $this.TestConfiguration = $testConfiguration
        $this.Attempt = $attempt
        $this.Passed = -1
        $this.Failed = -1
        $this.Label = $testConfiguration.Suite.Label
        $this.Title = $testConfiguration.Title
        $this.Platform = $testConfiguration.Platform
        $this.Context = $testConfiguration.Context
        $this.TestStage = $testConfiguration.TestStage
        $this.DisplayName = $testConfiguration.DisplayName
        $this.IsMacTest = $testConfiguration.IsMacTest
        Write-Host "TestsResult::new($path, $status, $testConfiguration, $attempt) Label: $($this.Label) Platform: $($this.Platform) Title: $($this.Title) Context: $($this.Context)"
    }

    [bool] IsSuccess() {
        Write-Host "`t$($this.GetLabelWithSuffix(`"`")) - IsSuccess()"
        if ($this.NotTestSummaryLabels.Contains($this.Label)) {
            Write-Host "`t`t$($this.Label) - Found special label $($this.Label), checking only status."
            return $this.TestsJobStatus -eq "Succeeded"
        } else {
            $hasResultsPath = Test-Path $this.ResultsPath -PathType Leaf
            Write-Host "`t`t$($this.GetLabelWithSuffix(`"`")) - Path $($this.ResultsPath) exists? $hasResultsPath"
            Write-Host "`t`t$($this.GetLabelWithSuffix(`"`")) - Test status: $($this.TestsJobStatus)"
            return $hasResultsPath -and ($this.TestsJobStatus -eq "Succeeded")
        }
    }

    [string] GetAttemptText() {
        if ($this.Attempt -gt 1) {
            return " [attempt $($this.Attempt)]"
        }
        return ""
    }

    [string] GetLabelSuffix() {
        if ($this.Title -like "*_multiple") {
            return " (Multiple platforms)"
        } elseif ($this.Platform -eq "") {
            return ""
        } else {
            return " ($($this.Platform))"
        }
    }

    [string] GetLabelWithSuffix([string] $infix) {
        $name = if ($this.DisplayName) { $this.DisplayName } else { $this.Label }
        return $name + $infix + $this.GetLabelSuffix()
    }

    [void] WriteComment($stringBuilder) {
        if (-not (Test-Path $this.ResultsPath -PathType Leaf)) {
             $stringBuilder.AppendLine(":fire: Tests failed catastrophically on $($this.Context) (no summary found).")
        } else {
            if ($this.TestsJobStatus -eq "") {
                $stringBuilder.AppendLine(":x: Tests didn't execute on $($this.Context).")
            } elseif ($this.IsSuccess()) {
                $stringBuilder.AppendLine(":white_check_mark: Tests passed on $($this.Context).")
                $stringBuilder.AppendLine("")
                foreach ($line in Get-Content -Path $this.ResultsPath)
                {
                    $stringBuilder.AppendLine($line)
                }
            } else {
                $stringBuilder.AppendLine(":x: Tests failed on $($this.Context)")
                $stringBuilder.AppendLine("")
                foreach ($line in Get-Content -Path $this.ResultsPath)
                {
                    $stringBuilder.AppendLine($line)
                }
            }
        }

    }

    [object] GetStatus() {
        $status = $null
        Write-Host "$($this.Title) - Getting status"
        if (-not (Test-Path $this.ResultsPath -PathType Leaf)) {
            $status = [GitHubStatus]::new("failure", "Tests failed catastrophically on $($this.Context) (no summary found).", $this.Context)
        } else {
            if ($this.TestsJobStatus -eq "") {
                $status = [GitHubStatus]::new("error", "Tests didn't execute on $($this.Context).", $this.Context)
            } elseif ($this.IsSuccess()) {
                $status = [GitHubStatus]::new("success", "All tests passed on $($this.Context).", $this.Context)
            } else {
                $status = [GitHubStatus]::new("error", "Tests failed on $($this.Context).", $this.Context)
            }
        }
        return $status
    }

    [object] GetPassedTests() {
        Write-Host "$($this.Title) - GetPassedTests()"
        if ($this.Passed -eq -1 -or $this.Failed -eq -1) {
            Write-Host "`t$($this.Title) - Calculate results."
            # the result file is diff if the result was a success or not
            if ($this.IsSuccess()) {
                Write-Host "`t$($this.Title) - IsSuccess() => TRUE"
                $this.Failed = 0
                if ($this.NotTestSummaryLabels.Contains($this.Label)) {
                    Write-Host "`t`t$($this.Title) - Found special label $($this.Label), adding a single pass."
                    $this.Passed = 1
                } else {
                    # in this case, the file contains a single line with the number and the following
                    # pattern:
                    # "# :tada: All 69 tests passed :tada:"
                    $regexp = "(# :tada: All )(?<passed>[0-9]+)( tests passed :tada:)"
                    $content = Get-Content $this.ResultsPath | Select -First 1
                    if ($content -eq "# No tests selected.") {
                        Write-Host "`t`tNo tests selected"
                        $this.Passed = 0
                    } elseif ($content -match $regexp) {
                        $this.Passed = $matches.passed -as [int]
                        Write-Host "`tPassed tests count: $($this.Passed)"
                    } elseif ($content -match "Tests skipped, incorrect beta version") {
                        # The tests were skipped because the OS is a beta version that
                        # doesn't match the expected build version (see run-packaged-macos-tests).
                        Write-Host "`t`tTests skipped due to beta version mismatch"
                        $this.Passed = 0
                        $this.Skipped = $true
                    } else {
                        throw "Unable to understand the test result '$content' for test '$($this.GetLabelWithSuffix(`"`"))'"
                    }
                }
            } else {
                Write-Host "`t$($this.GetLabelWithSuffix(`"`")) - IsSuccess() => FALSE"
                $fileIsPresent = Test-Path $this.ResultsPath -PathType Leaf
                if ($this.TestsJobStatus -eq "" -or -not (Test-Path $this.ResultsPath -PathType Leaf)) {
                    Write-Host "`t`tTests job status: $($this.TestsJobStatus)"
                    Write-Host "`t`tNot Found results path: $fileIsPresent"
                    $this.Passed = -2
                    $this.Failed = -2
                } else {
                    if ($this.NotTestSummaryLabels.Contains($this.Label)) {
                        Write-Host "`t`tFound special label $($this.Label), adding a single fail."
                        $this.Passed = 0
                        $this.Failed = 1
                    } else {
                        # in this case, the file contains a lot more data, since it has the result summary + the list of
                        # failing tests, for example:
                        #
                        # # Test results
                        # <details>
                        # <summary>4 tests failed, 144 tests passed.</summary>
                        #
                        ## Failed tests
                        #
                        # * fsharp/watchOS 32-bits - simulator/Debug: Crashed
                        # * introspection/watchOS 32-bits - simulator/Debug: Crashed
                        # * dont link/watchOS 32-bits - simulator/Debug: Crashed
                        # * mono-native-compat/watchOS 32-bits - simulator/Debug: Crashed
                        #</details>
                        #
                        # first, we do know that the line we are looking for has <summary> so we find the line (I do not trust
                        # the format so we loop)
                        $content = ""
                        foreach ($line in Get-Content -Path $this.ResultsPath)
                        {
                            if ($line.Contains("<summary>")){
                                $content = $line
                                break
                            }
                        }
                        if ($content) {
                            # we need to parse with a regexp the following
                            # <summary>4 tests failed, 144 tests passed.</summary>
                            $regexp = "(\<summary\>)(?<failed>[0-9]+)( tests failed, )(?<passed>[0-9]+)( tests passed\.\</summary\>)"
                            if ($content -match $regexp) {
                                Write-Host "`t`tMatched regexpt."
                                $this.Passed = $matches.passed -as [int]
                                $this.Failed = $matches.failed -as [int]
                            } else {
                                Write-Host "`t`tAdding a single fail because unexpected <summary> contents found: $($content)"
                                $this.Passed = 0
                                $this.Failed = 1
                            }
                        } else {
                            Write-Host "`t`tNo <summary> found, adding a single fail"
                            $this.Passed = 0
                            $this.Failed = 1
                        }
                    }
                }
            }
        }
        Write-Host "`t$($this.GetLabelWithSuffix(`"`")) - Passed: $($this.Passed) Failed: $($this.Failed)"
        return [PSCustomObject]@{
            Passed = $this.Passed
            Failed = $this.Failed
        }
    }
}

class ParallelTestsResults {
    [string] $BuildFailureMessage
    [string] $Context
    [string] $VSDropsIndex
    [TestResult[]] $Results
    [string] $LinuxBuildStatus
    [string] $BuildMacTestsStatus

    ParallelTestsResults (
        [TestResult[]] $results,
        [string] $context,
        [string] $vsDropsIndex
    ) {
        $this.Results = $results
        $this.Context = $context
        $this.VSDropsIndex = $vsDropsIndex
    }

    ParallelTestsResults (
        [string] $buildFailureMessage
    ) {
        $this.BuildFailureMessage = $buildFailureMessage
    }

    [string] GetTestCommitOid() {
        $commits = @($this.Results | Where-Object { $_.Attempt -gt 0 } | Select-Object -ExpandProperty CommitOid -Unique)
        if ($commits.Count -eq 1) {
            return $commits[0]
        }
        return ""
    }

    [object] GetFailingTests() {
        $failingTests = [System.Collections.ArrayList]@()
        foreach ($result in $this.Results) {
            if (-not $result.IsSuccess()) {
                $failingTests.Add($result)
            }
        }
        return $failingTests
    }

    [object] GetSuccessfulTests() {
        $successfulTests = [System.Collections.ArrayList]@()
        foreach ($result in $this.Results) {
            if ($result.IsSuccess()) {
                $successfulTests.Add($result)
            }
        }
        return $successfulTests
    }

    [bool] IsSuccess() {
        if (-not [string]::IsNullOrEmpty($this.BuildFailureMessage)) {
            return $false
        }
        if (-not [string]::IsNullOrEmpty($this.LinuxBuildStatus) -and $this.LinuxBuildStatus -ne "Succeeded") {
            return $false
        }
        $failingTests = $this.GetFailingTests()
        return $failingTests.Count -eq 0
    }

    [string] GetTotalTestCount() {
        # each test result knows the failure and the passes.
        $passedTests = 0
        $failedTests = 0
        $crashedTests = 0
        foreach($r in $this.Results)
        {
            $result = $r.GetPassedTests()
            if ($result.Passed -eq -2 -or $result.Failed -eq -2) {
                $crashedTests += 1
            } else {
                $passedTests += $result.Passed
                $failedTests += $result.Failed
            }
        }

        # we return the patterns we already know
        if ($failedTests -eq 0 -and $crashedTests -eq 0) {
            return ":tada: All $passedTests tests passed :tada:"
        } else {
            return "$crashedTests tests crashed, $failedTests tests failed, $passedTests tests passed."
        }
    }

    [string] GetDownloadLinks($testResult) {
        $artifactUrl = "$Env:SYSTEM_TEAMFOUNDATIONCOLLECTIONURI$Env:SYSTEM_TEAMPROJECT/_apis/build/builds/$Env:BUILD_BUILDID/artifacts?artifactName=HtmlReport-$($testResult.TestStage)$($testResult.Title)-$($testResult.Attempt)&api-version=6.0&`$format=zip"
        if ($testResult.VSDropsPublishFailed) {
            $downloadInfo = "(:warning: Html Report Publish failed :warning:) [Download]($artifactUrl)"
        } else {
            $dropsIndex = "$($this.VSDropsIndex)/$($testResult.TestStage)$($testResult.Title)-$($testResult.Attempt)/;/tests/vsdrops_index.html"
            $downloadInfo = "[Html Report (VSDrops)]($dropsIndex) [Download]($artifactUrl)"
        }
        return $downloadInfo
    }

    [void] PrintSuccessMessage($testResult, $stringBuilder) {
        $downloadInfo = $this.GetDownloadLinks($testResult)
        $result = $testResult.GetPassedTests()
        $attemptText = $testResult.GetAttemptText()
        if ($testResult.Skipped) {
            $stringBuilder.AppendLine(":warning: $($testResult.GetLabelWithSuffix(`"`")): Tests skipped, incorrect beta version.$attemptText $downloadInfo")
        } elseif ($result.Passed -eq 0) {
            $stringBuilder.AppendLine(":warning: $($testResult.GetLabelWithSuffix(`"`")): No tests selected.$attemptText $downloadInfo")
        } else {
            $stringBuilder.AppendLine(":white_check_mark: $($testResult.GetLabelWithSuffix(`"`")): All $($result.Passed) tests passed.$attemptText $downloadInfo")
        }
    }

    [void] WriteComment($stringBuilder) {
        if (-not [string]::IsNullOrEmpty($this.BuildFailureMessage)) {
            $pipelineLink = "$Env:SYSTEM_TEAMFOUNDATIONCOLLECTIONURI$Env:SYSTEM_TEAMPROJECT/_build/index?buildId=$Env:BUILD_BUILDID"
            $stringBuilder.AppendLine("[comment]: <> (This is a test result report added by Azure DevOps)")
            $stringBuilder.AppendLine()
            $stringBuilder.AppendLine("# :x: Build failure :x:")
            $stringBuilder.AppendLine()
            $stringBuilder.AppendLine("Build result: [$($this.BuildFailureMessage)]($($pipelineLink))")
            return
        }

        $stringBuilder.AppendLine("[comment]: <> (This is a test result report added by Azure DevOps)")
        $stringBuilder.AppendLine()

        # Split results into regular tests and macOS tests
        $regularResults = @($this.Results | Where-Object { -not $_.IsMacTest })
        # Sort macOS tests by the version number extracted from the TestStage (e.g. mac_12_m1 => 12)
        $macResults = @($this.Results | Where-Object { $_.IsMacTest } | Sort-Object { if ($_.TestStage -match '_(\d+)_') { [int]$matches[1] } else { 0 } })

        $stringBuilder.AppendLine("# Test results")
        # We need to add a small summary at the top. We check if it was a success, if that is
        # the case, we just need to state it and
        $failingTests = $this.GetFailingTests()

        if ($failingTests.Count -eq 0) {
            $stringBuilder.AppendLine(":white_check_mark: All tests passed on $($this.Context).")
            $stringBuilder.AppendLine("")
            $stringBuilder.AppendLine($this.GetTotalTestCount())
            # enumerate the tests context and its tests, since it is nice to know
            $stringBuilder.AppendLine("")
            $stringBuilder.AppendLine("## Tests counts")
            foreach($r in $regularResults)
            {
                $this.PrintSuccessMessage($r, $stringBuilder)
            }
            if ($macResults.Count -gt 0) {
                $stringBuilder.AppendLine("")
                $stringBuilder.AppendLine("## macOS tests")
                $stringBuilder.AppendLine("")
                foreach ($r in $macResults) {
                    $this.PrintSuccessMessage($r, $stringBuilder)
                }
            }
        } else {
            $stringBuilder.AppendLine(":x: Tests failed on $($this.Context)")
            $stringBuilder.AppendLine("")
            $stringBuilder.AppendLine($this.GetTotalTestCount())
            $stringBuilder.AppendLine("")
            $stringBuilder.AppendLine("## Failures")
            $stringBuilder.AppendLine("")
            # Show non-mac failures first, then mac failures sorted by version
            $regularFailures = @($failingTests | Where-Object { -not $_.IsMacTest })
            $macFailures = @($failingTests | Where-Object { $_.IsMacTest } | Sort-Object { if ($_.TestStage -match '_(\d+)_') { [int]$matches[1] } else { 0 } })
            $sortedFailures = @($regularFailures) + @($macFailures)
            # loop over all results and add the content
            foreach ($r in $sortedFailures)
            {
                $attemptText = $r.GetAttemptText()
                $stringBuilder.AppendLine("### :x: $($r.GetLabelWithSuffix(`" tests`"))$attemptText")
                $stringBuilder.AppendLine("")
                # print diff messages if the tests crash or if the tests did indeed fail
                # get the result, if -1, we had a crash, else we print the result
                $result = $r.GetPassedTests()
                if ($result.Passed -eq -2 -or $result.Failed -eq -2) {
                    if ($r.IsMacTest -and -not [string]::IsNullOrEmpty($this.BuildMacTestsStatus) -and $this.BuildMacTestsStatus -ne "Succeeded") {
                        $pipelineLink = "$Env:SYSTEM_TEAMFOUNDATIONCOLLECTIONURI$Env:SYSTEM_TEAMPROJECT/_build/results?buildId=$Env:BUILD_BUILDID"
                        $stringBuilder.AppendLine(":warning: Tests did not run because the [Build macOS tests]($pipelineLink) job failed.")
                    } else {
                        $stringBuilder.AppendLine(":fire: Failed catastrophically on $($r.Context) (no summary found).")
                    }
                    $stringBuilder.AppendLine("")
                    $stringBuilder.AppendLine($this.GetDownloadLinks($r))
                    $stringBuilder.AppendLine("")
                } else {
                    $addSummary = $true
                    $addDetails = $true
                    $startLine = -1
                    if (Test-Path -Path $r.ResultsPath -PathType Leaf) {
                        $resultLines = @(Get-Content -Path $r.ResultsPath)
                        for ($i = 0; $i -lt $resultLines.Length; $i++) {
                            $line = $resultLines[$i]
                            if ($line.Contains("<details>")) {
                                if ($startLine -eq -1) {
                                    $startLine = $i
                                }
                                $addDetails = $false
                            } elseif ($line.Contains("<summary>")) {
                                if ($startLine -eq -1) {
                                    $startLine = $i
                                }
                                $addSummary = $false
                            } elseif ($line.Contains("## Failed tests")) {
                                $startLine = $i + 1
                                break
                            }
                            if (($addDetails -eq $false) -and ($addSummary -eq $false)) {
                                break
                            }
                        }
                    } else {
                        $resultLines = @("Test has no summary file.")
                    }

                    if ($addDetails) {
                        $stringBuilder.AppendLine("<details>")
                    }
                    if ($addSummary) {
                        $stringBuilder.AppendLine("<summary>$($result.Failed) tests failed, $($result.Passed) tests passed.</summary>")
                    }
                    if ($startLine -eq -1) {
                        # No <details>, <summary>, or ## Failed tests found in the file.
                        # The file likely has the success format (e.g. "# :tada: All N tests passed :tada:"),
                        # which would be misleading in a failure section. Show a job failure message instead.
                        $stringBuilder.AppendLine("Test results reported success, but the tests job failed.")
                    } else {
                        for ($i = $startLine; $i -lt $resultLines.Length; $i++) {
                            $stringBuilder.AppendLine($resultLines[$i])
                        }
                    }
                    if ($addDetails) {
                        $stringBuilder.AppendLine("</details>")
                    }

                    $stringBuilder.AppendLine("")
                    $stringBuilder.AppendLine($this.GetDownloadLinks($r))
                    $stringBuilder.AppendLine("")
                }
            }
            $successfulTests = @($this.GetSuccessfulTests() | Where-Object { -not $_.IsMacTest })
            $stringBuilder.AppendLine("## Successes")
            $stringBuilder.AppendLine("")
            foreach ($r in $successfulTests) {
                $this.PrintSuccessMessage($r, $stringBuilder)
            }
            if ($macResults.Count -gt 0) {
                $macSuccesses = @($this.GetSuccessfulTests() | Where-Object { $_.IsMacTest } | Sort-Object { if ($_.TestStage -match '_(\d+)_') { [int]$matches[1] } else { 0 } })
                $stringBuilder.AppendLine("")
                $stringBuilder.AppendLine("## macOS tests")
                $stringBuilder.AppendLine("")
                foreach ($r in $macSuccesses) {
                    $this.PrintSuccessMessage($r, $stringBuilder)
                }
                # macOS failures are already included in the Failures section above
            }
        }

        # Add Linux build verification status
        if (-not [string]::IsNullOrEmpty($this.LinuxBuildStatus)) {
            $pipelineLink = "$Env:SYSTEM_TEAMFOUNDATIONCOLLECTIONURI$Env:SYSTEM_TEAMPROJECT/_build/results?buildId=$Env:BUILD_BUILDID"
            $stringBuilder.AppendLine("")
            $stringBuilder.AppendLine("## Linux Build Verification")
            $stringBuilder.AppendLine("")
            if ($this.LinuxBuildStatus -eq "Succeeded") {
                $stringBuilder.AppendLine(":white_check_mark: [Linux build succeeded]($pipelineLink)")
            } else {
                $stringBuilder.AppendLine(":x: [Linux build $($this.LinuxBuildStatus.ToLower())]($pipelineLink)")
            }
        }

        $stringBuilder.AppendLine()
    }

    static [ParallelTestsResults] Create(
            [string]
            $Path,
            [string]
            $StageDependencies,
            [string]
            $UploadPrefix="",
            [string]
            $Context,
            [string]
            $VSDropsIndex
        )
    {

        Write-Host "Stage dependencies:`n$($StageDependencies)"
        Write-Host "Test Summaries:"
        Get-ChildItem $Path -Recurse *.md | Select-Object -Property FullName | Format-Table | Out-String | Write-Host

        $stageDep = $StageDependencies | ConvertFrom-Json -AsHashtable

        $matrix = $stageDep.configure_build.configure.outputs["test_matrix.TEST_MATRIX"] | ConvertFrom-Json -AsHashtable
        $suites = [System.Collections.SortedList]::new()
        foreach ($title in $matrix.Keys) {
            Write-Host "Got title: $title"
            $entry = $matrix[$title]
            Write-Host "Got title: $title with entry: $( $entry | ConvertTo-Json -Depth 100 )"
            $platform = $entry["TEST_PLATFORM"]
            $label = $entry["LABEL"]
            $testStage = $entry["TEST_STAGE"]

            if ($suites.Contains($label)) {
                $suite = $suites[$label]
            } else {
                $suite = [TestSuite]::new($label)
                $suites[$label] = $suite
            }
            $testConfig = [TestConfiguration]::new($suite, $title, $platform, "$Context - $title", $testStage)
            if ($entry.ContainsKey("DISPLAY_NAME")) {
                $testConfig.DisplayName = $entry["DISPLAY_NAME"]
            }
            if ($entry.ContainsKey("IS_MAC_TEST") -and $entry["IS_MAC_TEST"] -eq "true") {
                $testConfig.IsMacTest = $true
            }
            $suite.TestConfigurations += $testConfig
            Write-Host "Added test config: $( $testConfig.Title )"
            Write-Host "To suite: $( $suite.Label )"
            Write-Host "Which now has $($suite.TestConfigurations.Length) configuration:"
            Write-Host $( $suite.TestConfigurations | Select-Object -ExpandProperty Title )
        }

        Write-Host "Test suites:"
        Write-Host $suites.Keys

        $tests = [System.Collections.SortedList]::new()
        foreach ($kvp in $stageDep.GetEnumerator()) {
            $candidate = $kvp.Value
            if ($candidate.tests.outputs -eq $null) {
                Write-Host "Stage dependency $($kvp.Name) is not a test dependency"
                continue
            }
            Write-Host "Stage dependency $($kvp.Name) is a test dependency"

            $testStage = $kvp.Name
            $outputs = $candidate.tests.outputs

            Write-Host "Outputs for $($testStage):  $( $outputs | ConvertTo-Json -Depth 100 )"
            foreach ($name in $outputs.Keys) {
                if ($name.EndsWith(".TESTS_LABEL")) {
                    $label = $outputs[$name]

                    $dotCount = $name.Split('.').Length - 1
                    if ($dotCount -eq 1) {
                        $jobName = $testStage
                        $commitKey = "fix_commit.GIT_HASH"
                        $statusKey = $outputs.Keys | Where-Object { $_.EndsWith(".TESTS_JOBSTATUS") } | Sort-Object | Select-Object -Last 1
                        $botKey = $outputs.Keys | Where-Object { $_.EndsWith(".TESTS_BOT") }
                        $platformKey = $outputs.Keys | Where-Object { $_.EndsWith(".TESTS_PLATFORM") }
                        $attemptKey = $outputs.Keys | Where-Object { $_.EndsWith(".TESTS_ATTEMPT") }
                        $titleKey = $outputs.Keys | Where-Object { $_.EndsWith(".TESTS_TITLE") }
                        $vsdropsPublishedKey = $outputs.Keys | Where-Object { $_.EndsWith(".VSDROPS_PUBLISHED") } | Sort-Object | Select-Object -Last 1
                    } else {
                        # matrix job
                        $jobName = $name.Substring(0, $name.IndexOf('.'))
                        $commitKey = "$jobName.fix_commit.GIT_HASH"
                        $statusKey = $outputs.Keys | Where-Object { $_.StartsWith($jobName + ".") -and $_.EndsWith(".TESTS_JOBSTATUS") } | Sort-Object | Select-Object -Last 1
                        $botKey = $outputs.Keys | Where-Object { $_.StartsWith($jobName + ".") -and $_.EndsWith(".TESTS_BOT") }
                        $platformKey = $outputs.Keys | Where-Object { $_.StartsWith($jobName + ".") -and $_.EndsWith(".TESTS_PLATFORM") }
                        $attemptKey = $outputs.Keys | Where-Object { $_.StartsWith($jobName + ".") -and $_.EndsWith(".TESTS_ATTEMPT") }
                        $titleKey = $outputs.Keys | Where-Object { $_.StartsWith($jobName + ".") -and $_.EndsWith(".TESTS_TITLE") }
                        $vsdropsPublishedKey = $outputs.Keys | Where-Object { $_.StartsWith($jobName + ".") -and $_.EndsWith(".VSDROPS_PUBLISHED") } | Sort-Object | Select-Object -Last 1
                    }

                    Write-Host "Keys for Label='$label' and JobName='$jobName' (dotCount=$dotCount): TitleKey='$titleKey'  StatusKey=$statusKey BotKey=$botKey PlatformKey=$platformKey AttemptKey=$attemptKey"

                    if (-not $titleKey) {
                        Write-Host "Missing TESTS_TITLE value for this entry"
                        continue
                    }

                    $status =  if ($statusKey -eq $null) { "NotFound"} else { $outputs[$statusKey] }
                    $bot = if ($botKey -eq $null) { "NotFound" } else { $outputs[$botKey] }
                    $platform = if ($platformKey -eq $null) { "NotFound" } else { $outputs[$platformKey] }
                    $attempt = if ($attemptKey -eq $null) { -2 } else { [int]$outputs[$attemptKey] }
                    $title = if ($titleKey -eq $null) { "NotFound" } else { $outputs[$titleKey] }
                    $vsdropsPublished = if ($vsdropsPublishedKey -eq $null) { $null } else { $outputs[$vsdropsPublishedKey] }
                    $testResult = [PSCustomObject]@{
                        Label = $label
                        Title = $title
                        Status = $status
                        Bot = $bot
                        Platform = $platform
                        Attempt = $attempt
                        TestStage = $testStage
                        CommitOid = $outputs[$commitKey]
                        VSDropsPublished = $vsdropsPublished
                    }
                    if ($tests.Contains($label)) {
                        $testInfo = $tests[$label]
                    } else {
                        $testInfo = [System.Collections.SortedList]::new()
                        $tests[$label] = $testInfo
                    }
                    $testInfo[$title] = $testResult
                    Write-Host "Added $label to tests ($title) Name: $name status: $($testResult.Status) bot: $($testResult.Bot) Platform: $($testResult.Platform) Attempt: $($testResult.Attempt)"
                }
            }
        }

        $testResults = [System.Collections.ArrayList]@()
        foreach ($suite in $suites.Values | Sort-Object -Property Label) {
            $label = $suite.Label
            Write-Host "Processing results for $label with $($suite.TestConfigurations.Length) configurations"
            foreach ($testConfig in $suite.TestConfigurations | Sort-Object -Property Title) {
                $title = $testConfig.Title
                $testResult = $null
                Write-Host "`tProcessing config '$title':"
                $testConfig | Out-String
                if ($tests.Contains($label)) {
                    $testInfo = $tests[$label]
                    Write-Host "`t`tFound results for label '$label':"
                    $testInfo | Out-String
                    if ($testInfo.Contains($title)) {
                        $testResult = $testInfo[$title]
                        Write-Host "`t`tFound results for title '$title': $testResult"
                    } else {
                        Write-Host "`t`tFound NO results for title: $title"
                        Write-Host $testInfo
                    }
                } else {
                    Write-Host "`tFound NO results for label: $label"
                }


                $platform = $testConfig.Platform
                $title = $testConfig.Title
                if ($null -eq $testResult) {
                    $result = [TestResult]::new($null, "None", $testConfig, -1)
                } else {
                    $status = $testResult.Status
                    $testAttempt = $testResult.Attempt
                    $testStage = $testResult.TestStage

                    $testSummaryPath = Join-Path "$Path" "${UploadPrefix}TestSummary-$testStage$($title.Replace('-','_'))-$testAttempt" "TestSummary.md"

                    Write-Host "`t`tTest results for $label on attempt $testAttempt is '$status' in $testSummaryPath"

                    if (-not (Test-Path -Path $testSummaryPath -PathType Leaf)) {
                        Write-Host "`t`tWARNING: Path $testSummaryPath does not exist"
                    }

                    $result = [TestResult]::new($testSummaryPath, $status, $testConfig, $testAttempt)
                    $result.CommitOid = $testResult.CommitOid
                    $result.VSDropsPublishFailed = ($testResult.VSDropsPublished -eq "Failed")
                }

                $testResults += $result
            }
        }

        $result = [ParallelTestsResults]::new($testResults, $Context, $VSDropsIndex)

        # Extract the Linux build verification status from stage dependencies
        if ($stageDep.ContainsKey("linux_build_verification")) {
            $linuxStage = $stageDep["linux_build_verification"]
            if ($linuxStage.ContainsKey("linux_build")) {
                $linuxJob = $linuxStage["linux_build"]
                if ($linuxJob.ContainsKey("result")) {
                    $result.LinuxBuildStatus = $linuxJob["result"]
                    Write-Host "Linux build verification status: $($result.LinuxBuildStatus)"
                }
            }
        }

        # Extract the Build macOS tests status from stage dependencies
        if ($stageDep.ContainsKey("build_macos_tests")) {
            $buildMacStage = $stageDep["build_macos_tests"]
            if ($buildMacStage.ContainsKey("build_macos_tests_job")) {
                $buildMacJob = $buildMacStage["build_macos_tests_job"]
                if ($buildMacJob.ContainsKey("result")) {
                    $result.BuildMacTestsStatus = $buildMacJob["result"]
                    Write-Host "Build macOS tests status: $($result.BuildMacTestsStatus)"
                }
            }
        }

        return $result
    }
}

<#
    .SYNOPSIS
        Creates a new TestResults object.
#>
function New-TestResults {
    param (
        [string]
        $Path,
        [string]
        $Status,
        [string]
        $Label,
        [string]
        $Title,
        [string]
        $Platform,
        [string]
        $Context,
        [int]
        $Attempt,
        [string]
        $TestStage
    )
    return [TestResult]::new($Path, $Status, [TestConfiguration]::new($Label, $Title, $Platform, $Context), $Attempt)
}

<#
    .SYNOPSIS
        Creates a new ParallelTestsResult object.
#>
function New-ParallelTestsResults {
    param (
        [Parameter(Mandatory)]
        [string]
        $Path,
        [Parameter(Mandatory)]
        [string]
        $StageDependencies,        
        [string]
        $UploadPrefix="",
        [string]
        $Context,
        [string]
        $VSDropsIndex
    )
    return [ParallelTestsResults]::Create($Path, $StageDependencies, $UploadPrefix, $Context, $VSDropsIndex)
}

Export-ModuleMember -Function New-TestResults
Export-ModuleMember -Function New-ParallelTestsResults
