#!/bin/bash

cleanseProvisionatorCache=true
echo "cleanseProvisionatorCache: ${cleanseProvisionatorCache}"

if $cleanseProvisionatorCache ; then
  if [[ -d "/Users/$USER/Library/caches/com.xamarin.provisionator/Provisions" ]]; then
    echo "Agent-Cleanser: Cleansing the Provisionator cache"
    echo "Provisionator cache contents: /Users/$USER/Library/caches/com.xamarin.provisionator/Provisions"
    echo "-----------------------------------------------------------------------------------------------------------"
    sudo ls -l "/Users/$USER/Library/caches/com.xamarin.provisionator/Provisions"
    sudo du -sh "/Users/$USER/Library/caches/com.xamarin.provisionator/Provisions"
    sudo df -h "/Users/$USER/Library/caches/com.xamarin.provisionator/Provisions"
    echo "-----------------------------------------------------------------------------------------------------------"
    echo "Cleansing /Users/$USER/Library/caches/com.xamarin.provisionator/Provisions"
    echo "-----------------------------------------------------------------------------------------------------------"
    sudo rm -rf "/Users/$USER/Library/caches/com.xamarin.provisionator/Provisions"
    sudo df -h "/Users/$USER/Library/caches/com.xamarin.provisionator"
  else
    echo "Agent-Cleanser: Provisionator cache not found. Skipping cleanse. Cache: /Users/$USER/Library/caches/com.xamarin.provisionator/Provisions"
  fi
else
  echo "Agent-Cleanser: Skipping cleansing of the Provisionator cache. CleanseProvisionatorCache is set to false. Cache: /Users/$USER/Library/caches/com.xamarin.provisionator/Provisions"
fi
