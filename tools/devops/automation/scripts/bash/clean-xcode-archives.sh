#!/bin/bash

function ShowXcodeArchivesContent() {
    echo "Xcode archives contents: /Users/$USER/Library/Developer/Xcode/Archives"
    echo "-----------------------------------------------------------------------------------------------------------"
    sudo ls -l "/Users/$USER/Library/Developer/Xcode/Archives"
    sudo du -sh "/Users/$USER/Library/Developer/Xcode/Archives"
    sudo df -h "/Users/$USER/Library/Developer/Xcode/Archives"
}

cleanseXcodeArchives=true
echo "cleanseXcodeArchives: ${cleanseXcodeArchives}"

if $cleanseXcodeArchives ; then
  if [[ -d "/Users/$USER/Library/Developer/Xcode/Archives" ]]; then
    echo "Agent-Cleanser: Cleansing the Xcode archives"

    ShowXcodeArchivesContent

    DAYS_OLDER_THAN=2

    echo "-----------------------------------------------------------------------------------------------------------"
    echo "Cleansing content older than ${DAYS_OLDER_THAN} days under /Users/$USER/Library/Developer/Xcode/Archives"
    echo "-----------------------------------------------------------------------------------------------------------"

    find "/Users/$USER/Library/Developer/Xcode/Archives" -depth 1 -name "*" -type d -mtime +${DAYS_OLDER_THAN} -print0 | xargs -0 rm -rf

    ShowXcodeArchivesContent
  else
    echo "Agent-Cleanser: Xcode archives not found. Skipping cleanse. Archives: /Users/$USER/Library/Developer/Xcode/Archives"
  fi
else
  echo "Agent-Cleanser: Skipping cleansing of Xcode archives. CleanseXcodeArchives is set to false. Archives: /Users/$USER/Library/Developer/Xcode/Archives"
fi
