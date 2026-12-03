#!/usr/bin/env bash
set -euo pipefail

script_dir="$(cd "$(dirname "$0")" && pwd)"
repo_root="$(cd "$script_dir/../../.." && pwd)"
dotnet_root="$repo_root/builds/downloads/dotnet"
dotnet="$dotnet_root/dotnet"
duration="${1:-60}"
findings_dir="${2:-$script_dir/findings/$(date +%Y%m%d-%H%M%S)}"

if [[ ! -x "$dotnet" ]]; then
	echo "The repository-pinned .NET SDK is required; run 'make -C builds dotnet' first." >&2
	exit 1
fi

if ! command -v afl-fuzz >/dev/null 2>&1; then
	echo "afl-fuzz is required; install AFL++ before running this harness." >&2
	exit 1
fi

afl_version="$(afl-fuzz --version 2>/dev/null || true)"
if [[ "$(uname -s)" == "Darwin" && "$afl_version" == *"++5.03"* ]]; then
	echo "AFL++ 5.03 uses POSIX shared memory on macOS, which is incompatible with SharpFuzz 2.3.0; use AFL++ v5.02c or earlier." >&2
	exit 1
fi

build_dir="$(mktemp -d "${TMPDIR:-/tmp}/macios-macho-fuzz.XXXXXX")"
trap 'rm -rf -- "$build_dir"' EXIT

export DOTNET_ROOT="$dotnet_root"
export PATH="$dotnet_root:$PATH"
cd "$script_dir"
"$dotnet" tool restore
"$dotnet" publish MachO.Fuzz.csproj --configuration Release --output "$build_dir/publish"

mkdir "$build_dir/corpus"
"$dotnet" "$build_dir/publish/MachO.Fuzz.dll" --write-seeds "$build_dir/corpus"
"$dotnet" "$build_dir/publish/MachO.Fuzz.dll" --smoke "$build_dir/corpus"

# Keep an uninstrumented copy to replay findings with.
cp -R "$build_dir/publish" "$build_dir/replay"
DOTNET_ROLL_FORWARD=Major "$dotnet" tool run sharpfuzz -- "$build_dir/publish/assembly-preparer.dll"
mkdir -p "$(dirname "$findings_dir")"
AFL_I_DONT_CARE_ABOUT_MISSING_CRASHES=1 AFL_SKIP_BIN_CHECK=1 AFL_SKIP_CPUFREQ=1 afl-fuzz -i "$build_dir/corpus" -o "$findings_dir" -m none -G 1048576 -t 2000 -V "$duration" -- "$dotnet" "$build_dir/publish/MachO.Fuzz.dll"
cp -R "$build_dir/replay" "$findings_dir/replay"
