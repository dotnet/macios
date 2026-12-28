#!/bin/bash -eux

set -o pipefail
IFS=$'\n\t '

env | sort

# This script can be executed locally by downloading the 'WorkloadRollback'
# and 'not-signed-package' artifacts from an Azure DevOps build, and then
# extracting the files into the <repo>/../artifacts directory.

# If BUILD_SOURCESDIRECTORY is not set, it's likely we're executing locally.
# In which case we can figure out where we are from the current git checkout
# (and also set BUILD_SOURCESDIRECTORY accordingly, since the rest of the
# script needs it).
if test -z "${BUILD_SOURCESDIRECTORY:-}"; then
  BUILD_SOURCESDIRECTORY="$(git rev-parse --show-toplevel)/.."
fi
# If BUILD_REPOSITORY_TITLE is not set, it's likely we're executing locally.
# In which case we can figure out where we are from the current git checkout
if test -z "${BUILD_REPOSITORY_TITLE:-}"; then
  BUILD_REPOSITORY_TITLE="$(basename "$(git remote get-url --push origin)")"
fi

# Don't assume we're in the right directory (makes it easier to run the script
# locally).
if [[ "$BUILD_SOURCESDIRECTORY" == *"$BUILD_REPOSITORY_TITLE" ]]; then
  REPO_FOLDER=$BUILD_SOURCESDIRECTORY
else
  REPO_FOLDER=$BUILD_SOURCESDIRECTORY/$BUILD_REPOSITORY_TITLE
fi
cd "${REPO_FOLDER}"


# Validate a few things
ARTIFACTS_PATH=$BUILD_SOURCESDIRECTORY/artifacts
if ! test -d "$ARTIFACTS_PATH"; then
  echo "The path to the artifects ($ARTIFACTS_PATH) does not exist!"
  exit 1
elif [[ $(find "$ARTIFACTS_PATH/${MACIOS_UPLOAD_PREFIX}not-signed-package" -type f -name '*.nupkg' -or -name '*.pkg' -or -name '*.zip' | wc -l) -lt 1 ]]; then
  echo "No artifacts found in $ARTIFACTS_PATH/not-signed-package"
  echo "If you're running this locally, download the '${MACIOS_UPLOAD_PREFIX}not-signed-package' artifact and extract it into $ARTIFACTS_PATH/${MACIOS_UPLOAD_PREFIX}not-signed-package"
  exit 1
fi

ROLLBACK_PATH="$ARTIFACTS_PATH/${MACIOS_UPLOAD_PREFIX}WorkloadRollback/WorkloadRollback.json"
if ! test -f "$ROLLBACK_PATH"; then
  echo "The rollback file $ROLLBACK_PATH does not exist!"
  exit 1
fi

#  Start working
make global.json

make -C builds dotnet

var=$(make --no-print-directory -s -C "${REPO_FOLDER}/tools/devops" print-variable VARIABLE=DOTNET)
DOTNET=${var#*=}
echo "Using dotnet found at $DOTNET"

var=$(make --no-print-directory -s -C "${REPO_FOLDER}/tools/devops" print-variable VARIABLE=DOTNET_PLATFORMS)
DOTNET_PLATFORMS=${var#*=}
echo "Dotnet platforms are '$DOTNET_PLATFORMS'"

var=$(make --no-print-directory -s -C "${REPO_FOLDER}/tools/devops" print-abspath-variable VARIABLE=DOTNET_NUPKG_DIR)
DOTNET_NUPKG_DIR=${var#*=}
echo "Using nuget dir $DOTNET_NUPKG_DIR"

echo "Rollback file contents:"
cat "$ROLLBACK_PATH"

mkdir -p "$DOTNET_NUPKG_DIR"
ls -R "$ARTIFACTS_PATH/${MACIOS_UPLOAD_PREFIX}not-signed-package"
cp "$ARTIFACTS_PATH/${MACIOS_UPLOAD_PREFIX}not-signed-package/"*.nupkg "$DOTNET_NUPKG_DIR"
cp "$ARTIFACTS_PATH/${MACIOS_UPLOAD_PREFIX}not-signed-package/"*.pkg "$DOTNET_NUPKG_DIR" 2>/dev/null || true
cp "$ARTIFACTS_PATH/${MACIOS_UPLOAD_PREFIX}not-signed-package/"*.zip "$DOTNET_NUPKG_DIR" 2>/dev/null || true
ls -R "$DOTNET_NUPKG_DIR"

NUGET_SOURCES=$(grep https://pkgs.dev.azure.com ./NuGet.config | sed -e 's/.*value="//'  -e 's/".*//')
SOURCES=()
for source in $NUGET_SOURCES; do
  SOURCES+=(--source)
  SOURCES+=("$source")
done

PLATFORMS=()
for platform in $DOTNET_PLATFORMS; do
  CURRENT=$(echo "$platform" | tr "[:upper:]" "[:lower:]")
  PLATFORMS+=("$CURRENT")
done

for platform in $DOTNET_PLATFORMS; do
  unzip -l "$DOTNET_NUPKG_DIR"/Microsoft."$platform".Bundle.*.zip
  # Each bundle contains the shared Microsoft.NET.Sdk.Apple manifest, so overwrite existing files instead of prompting.
  unzip -o "$DOTNET_NUPKG_DIR"/Microsoft."$platform".Bundle.*.zip -d tmpdir
  rsync -av tmpdir/dotnet/sdk-manifests/* "${REPO_FOLDER}"/builds/downloads/dotnet-*/sdk-manifests/
done

# The rollback file lists the shared Microsoft.NET.Sdk.Apple manifest, which only the iOS and tvOS bundles contain,
# so install it even if neither iOS nor tvOS is enabled.
if grep -q '"microsoft.net.sdk.apple"' "$ROLLBACK_PATH"; then
  for bundle in "$DOTNET_NUPKG_DIR"/Microsoft.iOS.Bundle.*.zip "$DOTNET_NUPKG_DIR"/Microsoft.tvOS.Bundle.*.zip; do
    if test -f "$bundle"; then
      unzip -o "$bundle" 'dotnet/sdk-manifests/*/microsoft.net.sdk.apple/*' -d tmpdir-apple
      rsync -av tmpdir-apple/dotnet/sdk-manifests/* "${REPO_FOLDER}"/builds/downloads/dotnet-*/sdk-manifests/
      break
    fi
  done
fi
find "${REPO_FOLDER}"/builds/downloads/dotnet-*

# PLATFORMS may be empty/no values
set +u
if [ ${#PLATFORMS[@]} -gt 0 ]; then
  $DOTNET workload install --from-rollback-file "$ROLLBACK_PATH" --source "$DOTNET_NUPKG_DIR" "${SOURCES[@]}" --verbosity diag "${PLATFORMS[@]}"
fi
set -u

var=$(make --no-print-directory -s -C "${REPO_FOLDER}/tools/devops" print-variable VARIABLE=DOTNET_DIR)
DOTNET_DIR=${var#*=}

# The workloads don't install our sdk, ref and runtime packs (projects get them from NuGet),
# but the tests still look for them in the packs directory, so extract them there.
var=$(make -C "${REPO_FOLDER}/tools/devops" print-variable VARIABLE=DOTNET_TFM)
DOTNET_TFM=${var#*=}
for platform in $DOTNET_PLATFORMS; do
  for nupkg in "$DOTNET_NUPKG_DIR"/Microsoft."$platform".*."$DOTNET_TFM"_*.nupkg; do
    if ! test -f "$nupkg"; then
      continue
    fi
    nuspec=$(unzip -p "$nupkg" '*.nuspec')
    id=$(echo "$nuspec" | sed -n 's|.*<id>\(.*\)</id>.*|\1|p')
    version=$(echo "$nuspec" | sed -n 's|.*<version>\(.*\)</version>.*|\1|p')
    version=${version%%+*}
    mkdir -p "$DOTNET_DIR/packs/$id/$version"
    unzip -o -q "$nupkg" -d "$DOTNET_DIR/packs/$id/$version"
  done
done

# Builds from Windows look for our packages in the Mac's NuGet cache, so install them there (using NuGet's layout).
if test -n "${REMOTE_TEST_NUGET_PACKAGES:-}"; then
  # The upstream mlaunch package isn't in the build output, so download it.
  make -C "${REPO_FOLDER}/tools/mlaunch" download
  var=$(make -C "${REPO_FOLDER}/tools/devops" -f Makefile -f ../../mk/xamarin.mk print-variable VARIABLE=MLAUNCH_NUGET_VERSION)
  MLAUNCH_NUGET_VERSION=${var#*=}
  MLAUNCH_NUPKG="${REPO_FOLDER}/packages/microsoft.tools.mlaunch/$MLAUNCH_NUGET_VERSION/microsoft.tools.mlaunch.$MLAUNCH_NUGET_VERSION.nupkg"
  for nupkg in "$DOTNET_NUPKG_DIR"/*.nupkg "$MLAUNCH_NUPKG"; do
    nuspec=$(unzip -p "$nupkg" '*.nuspec')
    id=$(echo "$nuspec" | sed -n 's|.*<id>\(.*\)</id>.*|\1|p')
    if ! [[ "$id" =~ ^Microsoft\.(iOS|tvOS|MacCatalyst|macOS)(\.net[0-9.]+(\..*)?)?$ || "$id" == "Microsoft.Tools.Mlaunch" ]]; then
      continue
    fi
    version=$(echo "$nuspec" | sed -n 's|.*<version>\(.*\)</version>.*|\1|p')
    lid=$(echo "$id" | tr '[:upper:]' '[:lower:]')
    # NuGet removes build metadata ('+...') from the version in the cache's directory names
    lversion=$(echo "${version%%+*}" | tr '[:upper:]' '[:lower:]')
    dir="$REMOTE_TEST_NUGET_PACKAGES/$lid/$lversion"
    rm -rf "$dir"
    mkdir -p "$dir"
    unzip -o -q "$nupkg" -d "$dir"
    # Like NuGet, make the extracted files executable by the owner.
    chmod -R u+x "$dir"
    cp "$nupkg" "$dir/$lid.$lversion.nupkg"
    hash=$(openssl dgst -sha512 -binary "$nupkg" | base64)
    echo -n "$hash" > "$dir/$lid.$lversion.nupkg.sha512"
    echo "{\"version\": 2, \"contentHash\": \"$hash\", \"source\": \"$DOTNET_NUPKG_DIR\"}" > "$dir/.nupkg.metadata"
    echo "Installed $id $version into $dir"
  done
fi

ls -lR "$DOTNET_DIR"
