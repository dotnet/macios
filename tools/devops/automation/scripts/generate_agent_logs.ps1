param
(

    [Parameter(Mandatory)]
    [String]
    $Style,

    [Parameter(Mandatory)]
    [String]
    $Output,

    [String]
    $Predicate
)

try {
  $date = Get-Date
  $end=$date.ToString("yyyy-MM-dd HH:mm:ss")
  $start=$date.AddHours(-1).ToString("yyyy-MM-dd HH:mm:ss")

  if (-not $Predicate) {
      Write-Host "Executing: log show --style $Style --start `"$start`" --end `"$end`" > $Output"
      log show --style $Style --start "$start" --end "$end" > $Output
  } else {
      Write-Host "Executing: log show --predicate $Predicate --style $Style --start `"$start`" --end `"$end`" > $Output"
      log show --predicate $Predicate --style $Style --start "$start" --end "$end" > $Output
  }
} catch {
    # Create the output file, because we later try to upload it as an artifact, and *not* uploading
    # if there's *no* file is much harder than just creating the file.
    Write-Host "Exception occurred: $_" | Tee-Object -FilePath $Output -Append
}
