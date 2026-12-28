#!/bin/bash -ex

# env var should have been defined by the CI
if test -z "$XAM_TOP"; then
    echo "Variable XAM_TOP is missing."
    exit 1
fi

cd "$XAM_TOP"

DOTNET_NUPKG_DIR=$(make -C tools/devops print-abspath-variable VARIABLE=DOTNET_NUPKG_DIR | grep "^DOTNET_NUPKG_DIR=" | sed -e 's/^DOTNET_NUPKG_DIR=//')

rm -rf ../package/
mkdir -p ../package/
rm -rf ../symbols/
mkdir -p ../symbols/
cp -c "$DOTNET_NUPKG_DIR"/*.nupkg ../package/
mv ../package/*.symbols.nupkg ../symbols/
if compgen -G 'dotnet/nupkgs/*.symbols.nupkg' > /dev/null; then
    cp -c dotnet/nupkgs/*.symbols.nupkg ../symbols/
fi
if test -f "$DOTNET_NUPKG_DIR"/ApplePlatformPackageVersions.props; then
    cp -c "$DOTNET_NUPKG_DIR"/ApplePlatformPackageVersions.props ../package/
fi
cp -c dotnet/Workloads/SignList.xml ../package/
cp -c dotnet/Workloads/SignList.targets ../package/
