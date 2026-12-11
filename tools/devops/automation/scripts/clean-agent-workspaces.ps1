function Get-Directories([string] $Directory, [string] $Pattern) {
    return [IO.Directory]::EnumerateDirectories($Directory, "${Pattern}*", [IO.SearchOption]::AllDirectories)
}

function Get-MountPoints([string] $Directory, [string[]] $MountPointPatterns) {
    $mountPoints = @()
    $MountPointPatterns | ForEach-Object {
      $mountPoints += Get-Directories -Directory $Directory -Pattern $_
    }

    return $mountPoints
}

function Unmount-MountPoints([string] $AgentBuildDirectory) {
  Write-Host "Enumerating mount points under '${AgentBuildDirectory}'"
  $mountPoints = Get-MountPoints -Directory $AgentBuildDirectory -MountPointPatterns @('tmp', 'Visual Studio ')
  $mountPoints | ForEach-Object {
      Write-Host "Mount Point: $_"
      Write-Host "UNMOUNTING: $_"
      try {
          if ([IO.Directory]::Exists($_)) {       # Since we enumerate all directories (recursively) we might be attempting to unmount a child directory where its parent has already been unmounted/deleted
            Write-Host "hdiutil unmount $_"
            hdiutil unmount $_
            if ([IO.Directory]::Exists($_)) {
              Write-Host "DELETING: $_"
              [IO.Directory]::Delete($_, $true)
            } else {
              Write-Host "Mount point '$_' successfully unmounted and removed"
            }
          } else {
            Write-Host "WARNING: Directory '$_' does not exist. It may have been unmounted/deleted if its parent directory was unmounted/deleted"
          }
      } catch {
          Write-Host "ERROR: EXCEPTION: Unmount and delete mount point: $($_.Exception.message)"
      }
  }
}

try {
  $agentHomeDirectory = "${env:AGENT_HOMEDIRECTORY}"
  Write-Host "Agent home directory: ${agentHomeDirectory}"

  if ([string]::IsNullOrEmpty($agentHomeDirectory)) {
    Write-Host "ERROR: AGENT_HOMEDIRECTORY environment variable not set. Exiting ..."
    exit
  }

  $agentWorkDirectory = "${env:AGENT_WORKFOLDER}"
  Write-Host "Agent work directory: ${agentWorkDirectory}"

  $agentBuildDirectory = "${env:AGENT_BUILDDIRECTORY}"   # Example: Mac: ~/azdo/_work/1
  Write-Host "Agent build directory: ${agentBuildDirectory}"

  if ([string]::IsNullOrEmpty($agentBuildDirectory)) {
    Write-Host "ERROR: AGENT_BUILDDIRECTORY environment variable not set. Exiting ..."
    exit
  }

  if (-not ([IO.Directory]::Exists($agentWorkDirectory))) {
    Write-Host "WARNING: Exiting. Nothing to cleanse. Agent work directory not found: ${agentWorkDirectory}"
    exit
  }

  $agentWorkspaces = [IO.Directory]::EnumerateDirectories($agentWorkDirectory)
  $agentWorkspaces | ForEach-Object {
      $dirName = [IO.Path]::GetFileName($_)
      $dirNameParts = $dirName.Split(".")

      $workspace = 0
      if ([int]::TryParse($dirNameParts[0], [ref]$workspace)) {
          Write-Host "Agent workspace (build directory): ${workspace}"
          if ($_ -ne $agentBuildDirectory) {                                        # Avoid deleting the agent directory we're currently running from
              if ($dirNameParts.Count -eq 1 -or $dirNameParts[1] -eq 'backup') {    # Only delete numerical agent build directories or backups of such directories such as '1.backup'
                  $agentDirectoryBeingCleansed = $_
                  Write-Host "DELETING: ${agentDirectoryBeingCleansed}"

                  try {
                    [IO.Directory]::Delete($agentDirectoryBeingCleansed, $true)     # Recursive
                  } catch {
                    $platformName = "$env:PLATFORM_NAME"
                    Write-Host "Platform.Name: ${platformName}"

                    if ($platformName -eq 'Mac') {
                      # A recursive delete will not delete a mount point directory, which is read-only. The delete will delete everything else, but will throw an exception leaving the mount point directory behind
                      # Assume the exception occurred because a mount point directory could not be deleted. Enumerate any tmp* mount point directories, unmount and delete them
                      Unmount-MountPoints -AgentBuildDirectory $agentDirectoryBeingCleansed

                      try {
                        Write-Host "DELETING: ${agentDirectoryBeingCleansed}"
                        [IO.Directory]::Delete($agentDirectoryBeingCleansed, $true)
                      } catch {
                        Write-Host "ERROR: EXCEPTION: $($_.Exception.message)"
                      }
                    } else {
                      Write-Host "ERROR: EXCEPTION: $($_.Exception.message)"
                    }
                  }

                  if ([IO.Directory]::Exists($agentDirectoryBeingCleansed)) {
                    Write-Host "ERROR: Directory '${agentDirectoryBeingCleansed}' still exists after being cleansed"
                    Write-Host "-------------------------------------------------------------------------------"
                    Write-Host "DIRECTORY CONTENTS: ${agentDirectoryBeingCleansed}"
                    Write-Host "-------------------------------------------------------------------------------"
                    $files = [IO.Directory]::EnumerateFiles($agentDirectoryBeingCleansed, '*', [IO.SearchOption]::AllDirectories)
                    $files | ForEach-Object {
                      Write-Host $_
                    }
                  }
              } else {
                  Write-Host "Skip deleting '$_' since it is not a agent build directory of the form '$($dirNameParts[0])' or '$($dirNameParts[0]).backup'"
              }
          } else {
              Write-Host "Skip deleting '$_' since it is the current agent build directory"
          }
      } else {
          Write-Host "WARNING: Not an agent build directory: $_"
      }
  }
} catch {
  Write-Host "ERROR: EXCEPTION: $($_.Exception.message)"
}
