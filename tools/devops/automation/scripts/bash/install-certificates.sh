#!/bin/bash

set -eo pipefail
umask 077
keychain=builder.keychain
cert_dir="$(mktemp -d "$AGENT_TEMPDIRECTORY/macios-certificates.XXXXXX")"
trap 'rm -f "$cert_dir"/dia.p12 "$cert_dir"/dii.p12 "$cert_dir"/id.p12 "$cert_dir"/md.p12; rmdir "$cert_dir"' EXIT

security create-keychain -p "$KEYCHAIN_PASSWORD" "$keychain"
printf '%s' "$DEVELOPER_ID_APPLICATION" | base64 --decode > "$cert_dir/dia.p12"
printf '%s' "$DEVELOPER_ID_INSTALLER" | base64 --decode > "$cert_dir/dii.p12"
printf '%s' "$IPHONE_DEVELOPER" | base64 --decode > "$cert_dir/id.p12"
printf '%s' "$MAC_DEVELOPER" | base64 --decode > "$cert_dir/md.p12"

for cert in dia dii id md; do
  security import "$cert_dir/$cert.p12" -t agg -k "$keychain" -P "" -A
done

keychain_list="$(security list-keychains)"
keychains=()
found=false
while IFS= read -r line; do
  if [[ "$line" =~ ^[[:space:]]*\"(.*)\"[[:space:]]*$ ]]; then
    path="${BASH_REMATCH[1]}"
    keychains+=("$path")
    case "$path" in
      */builder.keychain|*/builder.keychain-db) found=true ;;
    esac
  fi
done <<< "$keychain_list"
if ! $found; then
  security list-keychains -s "${keychains[@]}" "$keychain"
fi
security default-keychain -s "$keychain"
security set-keychain-settings -lut 7200
security set-key-partition-list -k "$KEYCHAIN_PASSWORD" -S apple-tool:,apple:,codesign: "$keychain"
