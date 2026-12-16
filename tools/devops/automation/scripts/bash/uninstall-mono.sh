#!/bin/bash

set -e

if [[ -d "/Library/Frameworks/Mono.framework" ]]; then
  echo "Agent-Cleanser: Uninstalling mono"
  sudo rm -rf  /Library/Frameworks/Mono.framework
  echo "Agent-Cleanser: Forget all Mono packages"
  if ! sudo /usr/sbin/pkgutil --forget com.xamarin.mono-MDK.pkg; then
    echo "##vso[task.logissue type=warning]Failed to forget the Mono package receipt."
  fi
  echo "Agent-Cleanser: Mono uninstalled"
else
  echo "Agent-Cleanser: Mono not found. Skipping uninstall"
fi
