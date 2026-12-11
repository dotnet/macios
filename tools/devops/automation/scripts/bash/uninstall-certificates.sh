#!/bin/bash

set -o pipefail
keychain=builder.keychain
keychain_user="/Users/$USER/Library/Keychains/$keychain-db"
keychain_shared="/Library/Keychains/$keychain-db"
keychain_list="$(security list-keychains)" || exit 1
keychains=()
listed_user=false
listed_shared=false
while IFS= read -r line; do
  if [[ "$line" =~ ^[[:space:]]*\"(.*)\"[[:space:]]*$ ]]; then
    path="${BASH_REMATCH[1]}"
    case "$path" in
      "$keychain_user") listed_user=true ;;
      "$keychain_shared") listed_shared=true ;;
      *) keychains+=("$path") ;;
    esac
  fi
done <<< "$keychain_list"

failed=0
security -v default-keychain -s login.keychain || failed=1
remove_stale=false
for location in user shared; do
  if [[ "$location" == user ]]; then
    keychain_file="$keychain_user"
    listed=$listed_user
  else
    keychain_file="$keychain_shared"
    listed=$listed_shared
  fi
  if $listed; then
    if [[ -e "$keychain_file" ]]; then
      security unlock-keychain -p "$KEYCHAIN_PASSWORD" "$keychain_file" || failed=1
      security -v delete-keychain "$keychain_file" || failed=1
    fi
    # Also remove stale entries when the keychain file is already gone.
    remove_stale=true
  fi
  if [[ -e "$keychain_file" ]]; then
    echo "Removing remaining keychain file: $keychain_file"
    sudo rm -f "$keychain_file" || failed=1
  fi
done
if $remove_stale; then
  security list-keychains -s "${keychains[@]}" || failed=1
fi
exit "$failed"
