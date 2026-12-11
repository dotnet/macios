#!/bin/bash

if [[ -d "/Library/Frameworks/Mono.framework" ]]; then
  echo "Agent-Cleanser: Uninstalling mono"
  sudo rm -rf  /Library/Frameworks/Mono.framework
  echo "Agent-Cleanser: Forget all Mono packages"
  /usr/sbin/pkgutil --forget com.xamarin.mono-MDK.pkg
  echo "Agent-Cleanser: Mono uninstalled"
else
  echo "Agent-Cleanser: Mono not found. Skipping uninstall"
fi
