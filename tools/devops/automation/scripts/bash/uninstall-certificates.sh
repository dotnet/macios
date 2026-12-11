#!/bin/bash

set -o pipefail
keychain=builder.keychain
keychain_user="/Users/$USER/Library/Keychains/$keychain-db"
keychain_shared="/Library/Keychains/$keychain-db"
keychain_list="$(security list-keychains)" || exit 1
listed=false
if printf '%s\n' "$keychain_list" | sed -e 's/^[[:space:]]*"//' -e 's/"[[:space:]]*$//' | grep -Fxq "$keychain_user"; then
  listed=true
fi

failed=0
security -v default-keychain -s login.keychain || failed=1
keychain_file=""
if [[ -e "$keychain_user" ]]; then
  keychain_file="$keychain_user"
elif [[ -e "$keychain_shared" ]]; then
  keychain_file="$keychain_shared"
fi

if $listed; then
  security -v unlock-keychain -p "$KEYCHAIN_PASSWORD" "$keychain_file" || failed=1
  security -v delete-keychain "$keychain_file" || failed=1
fi
if [[ -n "$keychain_file" && -e "$keychain_file" ]]; then
  echo "Removing remaining keychain file: $keychain_file"
  sudo rm -f "$keychain_file" || failed=1
fi
exit "$failed"
