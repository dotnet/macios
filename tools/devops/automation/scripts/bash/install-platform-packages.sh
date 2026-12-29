#!/bin/bash -eux

set -o pipefail
IFS=$'\n\t '

env | sort

# This script can be executed locally by downloading the 'not-signed-package'
# artifact from an Azure DevOps build, and then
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
elif ! compgen -G "$ARTIFACTS_PATH/${MACIOS_UPLOAD_PREFIX}not-signed-package/*.nupkg" >/dev/null; then
  echo "No artifacts found in $ARTIFACTS_PATH/not-signed-package"
  echo "If you're running this locally, download the '${MACIOS_UPLOAD_PREFIX}not-signed-package' artifact and extract it into $ARTIFACTS_PATH/${MACIOS_UPLOAD_PREFIX}not-signed-package"
  exit 1
fi

#  Start working
make global.json

make -C builds dotnet

var=$(make -C "${REPO_FOLDER}/tools/devops" print-variable VARIABLE=DOTNET)
DOTNET=${var#*=}
echo "Using dotnet found at $DOTNET"

var=$(make -C "${REPO_FOLDER}/tools/devops" print-variable VARIABLE=DOTNET_PLATFORMS)
DOTNET_PLATFORMS=${var#*=}
echo "Dotnet platforms are '$DOTNET_PLATFORMS'"

var=$(make -C "${REPO_FOLDER}/tools/devops" print-abspath-variable VARIABLE=DOTNET_NUPKG_DIR)
DOTNET_NUPKG_DIR=${var#*=}
echo "Using nuget dir $DOTNET_NUPKG_DIR"

mkdir -p "$DOTNET_NUPKG_DIR"
ls -R "$ARTIFACTS_PATH/${MACIOS_UPLOAD_PREFIX}not-signed-package"
cp "$ARTIFACTS_PATH/${MACIOS_UPLOAD_PREFIX}not-signed-package/"*.nupkg "$DOTNET_NUPKG_DIR"
ls -R "$DOTNET_NUPKG_DIR"

var=$(make -C "${REPO_FOLDER}/tools/devops" print-variable VARIABLE=DOTNET_DIR)
DOTNET_DIR=${var#*=}

make -C dotnet install-legacy-workloads
mkdir -p "$DOTNET_DIR/library-packs"
cp "$ARTIFACTS_PATH/${MACIOS_UPLOAD_PREFIX}not-signed-package/ApplePlatformPackageVersions.props" "$DOTNET_DIR/library-packs/"
cp "$DOTNET_NUPKG_DIR"/*.nupkg "$DOTNET_DIR/library-packs/"

if compgen -G "$DOTNET_NUPKG_DIR/Microsoft.*.Templates.*.nupkg" >/dev/null; then
  DOTNET_CLI_HOME="$DOTNET_DIR/cli-home" "$DOTNET" new install --force "$DOTNET_NUPKG_DIR"/Microsoft.*.Templates.*.nupkg
fi

# Tests inspect SDK, reference, and runtime packs in the SDK's packs directory.
var=$(make -C "${REPO_FOLDER}/tools/devops" print-variable VARIABLE=DOTNET_TFM)
DOTNET_TFM=${var#*=}
for platform in $DOTNET_PLATFORMS; do
  version=$(sed -n "s|.*<Microsoft${platform}PackageVersion>\\(.*\\)</Microsoft${platform}PackageVersion>.*|\\1|p" "$DOTNET_DIR/library-packs/ApplePlatformPackageVersions.props")
  if test -n "$version"; then
    # Don't trace the logging command, Azure DevOps would parse the trace too.
    set +x
    echo "##vso[task.setvariable variable=$(echo "$platform" | tr '[:lower:]' '[:upper:]')_PLATFORM_PACKAGE_VERSION;]$version"
    set -x
  fi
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

# mlaunch is redistributed in the local feed, but is not published as a macios artifact.
if [[ " $DOTNET_PLATFORMS " == *" iOS "* || " $DOTNET_PLATFORMS " == *" tvOS "* || -n "${REMOTE_TEST_NUGET_PACKAGES:-}" ]]; then
  make -C "${REPO_FOLDER}/tools/mlaunch" download
  var=$(make -C "${REPO_FOLDER}/tools/devops" -f Makefile -f ../../mk/xamarin.mk print-variable VARIABLE=MLAUNCH_NUGET_VERSION)
  MLAUNCH_NUGET_VERSION=${var#*=}
  MLAUNCH_NUPKG="${REPO_FOLDER}/packages/microsoft.tools.mlaunch/$MLAUNCH_NUGET_VERSION/microsoft.tools.mlaunch.$MLAUNCH_NUGET_VERSION.nupkg"
  cp "$MLAUNCH_NUPKG" "$DOTNET_DIR/library-packs/"
fi

# Builds from Windows look for our packages in the Mac's NuGet cache.
if test -n "${REMOTE_TEST_NUGET_PACKAGES:-}"; then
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
