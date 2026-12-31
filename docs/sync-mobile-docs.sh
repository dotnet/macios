#!/bin/bash
# Copyright (c) Microsoft Corporation.
# Licensed under the MIT License.
set -eu


REVERSE=
DOTNET_MOBILEDOCS_PATH=
while [ -n "${1:-}" ]; do
	case $1 in
		-h | --help)
			echo "$(basename "$0"): [-r | --reverse]"
			echo "    Copy the docs that go to our website from this repository to the correct location in the dotnet/docs-mobile repository."
			echo ""
			echo "    Options:"
			echo "        -h --help:                 Show this help"
			echo "        -v | --verbose:            Enable verbose script"
			echo "        --docs-mobile-repo=<path>: The path to the dotnet/docs-mobile repository. The script will try to to find this path if not specified."
			echo "        -r | --reverse:            Copy editable docs from dotnet/docs-mobile; verify and regenerate diagnostic indexes."
			exit 0
			;;
		-v | --verbose)
			set -x
			shift
			;;
		-r | --reverse)
			REVERSE=1
			shift
			;;
		--docs-mobile-repo=*)
			DOTNET_MOBILEDOCS_PATH="${1#*=}"
			shift
			;;
		--docs-mobile-repo)
			if [ "$#" -lt 2 ] || [ -z "$2" ]; then
				echo "--docs-mobile-repo requires a path." >&2
				exit 1
			fi
			DOTNET_MOBILEDOCS_PATH="$2"
			shift 2
			;;
		*)
			echo "Unknown argument: $1"
			exit 1
			;;
	esac
done

if test -n "${DOTNET_MOBILEDOCS_PATH:-}"; then
	if ! test -d "$DOTNET_MOBILEDOCS_PATH"; then
		echo "The directory '$DOTNET_MOBILEDOCS_PATH' does not exist."
		exit 1
	fi
	# resolve DOTNET_MOBILEDOCS_PATH to a full path (because we're changing the current directory later)
	pushd . > /dev/null
	cd "$DOTNET_MOBILEDOCS_PATH"
	DOTNET_MOBILEDOCS_PATH=$(pwd)
	popd > /dev/null
fi

cd "$(dirname "${BASH_SOURCE[0]}")"

if test -z "${DOTNET_MOBILEDOCS_PATH:-}"; then
	current=$(pwd)

	parent=$(dirname "$current")
	while true; do
		if [[ $parent == $current ]]; then
			echo "Unable to determine the location of the dotnet/docs-mobile repository."
			exit 1
		fi

		DOTNET_MOBILEDOCS_PATH=$current/dotnet/docs-mobile
		if test -d "$DOTNET_MOBILEDOCS_PATH"; then
			break;
		fi

		current=$parent
		parent=$(dirname "$current")
	done
fi

if ! test -d "$DOTNET_MOBILEDOCS_PATH/docs/ios"; then
	echo "Expected a docs-mobile checkout with docs/ios: $DOTNET_MOBILEDOCS_PATH" >&2
	exit 1
fi

if test -z "$REVERSE"; then
	bash ./update-diagnostic-docs.sh check
	SOURCE=.
	DESTINATION="$DOTNET_MOBILEDOCS_PATH/docs/ios"
else
	if ! test -d "$DOTNET_MOBILEDOCS_PATH/docs/ios/building-apps"; then
		echo "The incoming building-apps directory is missing." >&2
		exit 1
	fi
	bash ./update-diagnostic-docs.sh check-incoming "$DOTNET_MOBILEDOCS_PATH/docs/ios"
	SOURCE="$DOTNET_MOBILEDOCS_PATH/docs/ios"
	DESTINATION=.
fi

# Copy only the owned publishing content; manifests and authoring instructions stay here.
if test -d "$SOURCE/messages"; then
	mkdir -p "$DESTINATION/messages" "$DESTINATION/includes/diagnostics"
	for file in "$SOURCE/messages/"*.md; do
		if ! test -f "$file"; then
			continue
		fi
		if [ "$(basename "$file")" != README.md ]; then
			cp "$file" "$DESTINATION/messages/"
		fi
	done
	for file in "$SOURCE/includes/diagnostics/"*.md; do
		if ! test -f "$file"; then
			continue
		fi
		cp "$file" "$DESTINATION/includes/diagnostics/"
	done
fi

if test -z "$REVERSE"; then
	echo "Copying docs/building-apps/* to $DOTNET_MOBILEDOCS_PATH/docs/ios/building-apps"
	cp -R building-apps "$DOTNET_MOBILEDOCS_PATH/docs/ios/"
	echo "✅ Successfully copied docs/building-apps/* to $DOTNET_MOBILEDOCS_PATH/docs/ios/building-apps."
else
	echo "Copying $DOTNET_MOBILEDOCS_PATH/docs/ios/building-apps/* to docs/building-apps"
	cp -R "$DOTNET_MOBILEDOCS_PATH/docs/ios/building-apps" .
	bash ./update-diagnostic-docs.sh
	echo "✅ Successfully copied $DOTNET_MOBILEDOCS_PATH/docs/ios/building-apps to docs/building-apps."
fi
echo "✅ Successfully synchronized diagnostic pages and shared includes."
