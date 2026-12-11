#!/bin/bash -eu

# Builds and runs test apps for macOS and Mac Catalyst against an SDK built
# with Address Sanitizer ('./configure --enable-address-sanitizer').
#
# The script fails if:
# * Address Sanitizer reported any problems.
# * A test app didn't run to completion (for instance because it crashed).
# Ordinary test failures are only reported as warnings, because the purpose
# of this job is to find memory errors.
#
# Any Address Sanitizer reports are written to $ASAN_REPORT_DIR (default:
# <repository root>/asan-reports), together with the test logs.

cd "$(dirname "${BASH_SOURCE[0]}")/../../../../.."
TOP=$(pwd)

TESTS=(monotouch-test introspection)
PLATFORMS=(macOS MacCatalyst)

ASAN_REPORT_DIR=${ASAN_REPORT_DIR:-$TOP/asan-reports}
rm -rf "$ASAN_REPORT_DIR"
mkdir -p "$ASAN_REPORT_DIR"

if ! grep -q "^ENABLE_ADDRESS_SANITIZER=1" configure.inc 2>/dev/null; then
	echo "##vso[task.logissue type=error]The build wasn't configured with --enable-address-sanitizer."
	exit 1
fi

# Make the test projects link with the Address Sanitizer runtime (see tests/common/shared-dotnet.csproj).
export EnableAddressSanitizer=true

# log_path: write reports to files, so that we can find them after the test run (and not lose them in the test output).
# detect_leaks=0: LeakSanitizer isn't supported on macOS.
export ASAN_OPTIONS="log_path=$ASAN_REPORT_DIR/asan:halt_on_error=1:detect_leaks=0:print_summary=1"

FAILURES=()
TEST_FAILURES=()

for test in "${TESTS[@]}"; do
	for platform in "${PLATFORMS[@]}"; do
		name="$test-$platform"
		dir="$TOP/tests/$test/dotnet/$platform"
		log="$ASAN_REPORT_DIR/$name.log"

		echo "Building $name..."
		if ! make -C "$dir" build > "$ASAN_REPORT_DIR/$name-build.log" 2>&1; then
			tail -n 100 "$ASAN_REPORT_DIR/$name-build.log"
			echo "##vso[task.logissue type=error]Failed to build $name."
			FAILURES+=("$name: build failed")
			continue
		fi

		executable=$(make -s --no-print-directory -C "$dir" print-executable | tr -d '"')
		if ! otool -L "$executable" | grep -q "libclang_rt.asan"; then
			echo "##vso[task.logissue type=error]$name doesn't link with the Address Sanitizer runtime."
			FAILURES+=("$name: not linked with Address Sanitizer")
			continue
		fi

		echo "Running $name..."
		rc=0
		make -C "$dir" run-bare 2>&1 | tee "$log" || true
		rc=${PIPESTATUS[0]}
		reason=$(grep -oE "\[run-bare\] .*$" "$log" | tail -1 || true)

		# The test apps exit with code 1 if any tests failed, so any other non-zero exit code
		# (or a signal) means the app crashed, possibly after printing the test summary.
		if ! grep -qE "(^|] )Tests run:" "$log"; then
			echo "##vso[task.logissue type=error]$name didn't run to completion ($reason)."
			FAILURES+=("$name: the test run didn't complete ($reason)")
		elif [[ $rc -ne 0 ]] && ! grep -qE "\[run-bare\] Error 1$" "$log"; then
			echo "##vso[task.logissue type=error]$name crashed after the test run ($reason)."
			FAILURES+=("$name: the app crashed after the test run ($reason)")
		elif grep -qE "(^|] )Tests run:.* Failed: [1-9]" "$log"; then
			echo "##vso[task.logissue type=warning]$name had test failures."
			TEST_FAILURES+=("$name")
		fi
	done
done

if compgen -G "$ASAN_REPORT_DIR/asan.*" > /dev/null; then
	for report in "$ASAN_REPORT_DIR"/asan.*; do
		echo "Address Sanitizer report: $report"
		cat "$report"
		echo "##vso[task.logissue type=error]Address Sanitizer found a problem: $(grep -m1 "^SUMMARY:" "$report" || echo "see $(basename "$report")")"
	done
	FAILURES+=("Address Sanitizer reported problems")
fi

if [[ ${#TEST_FAILURES[@]} -gt 0 ]]; then
	echo "Test failures (not caused by Address Sanitizer reports) in: ${TEST_FAILURES[*]}"
fi

if [[ ${#FAILURES[@]} -gt 0 ]]; then
	echo "Failures:"
	printf '    %s\n' "${FAILURES[@]}"
	# This file is used when filing an issue about the failures.
	printf '%s\n' "${FAILURES[@]}" > "$ASAN_REPORT_DIR/failures.txt"
	exit 1
fi

echo "No Address Sanitizer problems found."
