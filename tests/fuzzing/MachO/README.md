# Mach-O and archive fuzzing

This harness runs the production `MachO` and `StaticLibrary` readers against
coverage-guided mutations of thin and fat Mach-O files and `ar` archives. It
targets the parser assembly used by the build tools, not a reimplementation.

On macOS, use AFL++ v5.02c or earlier. AFL++ 5.03 switched to POSIX shared
memory, which is incompatible with the System V shared-memory runner in
SharpFuzz 2.3.0. For example, build the compatible version from source:

```sh
git clone --depth 1 --branch v5.02c https://github.com/AFLplusplus/AFLplusplus.git /tmp/AFLplusplus
make -C /tmp/AFLplusplus afl-fuzz
PATH="/tmp/AFLplusplus:$PATH" \
tests/fuzzing/MachO/run.sh
```

The optional first argument sets the fuzzing duration in seconds (default: 60).
The optional second argument selects the AFL++ findings directory. Findings
are kept under `tests/fuzzing/MachO/findings/` by default; generated corpus and
build files are temporary.

The harness ignores exceptions the parser uses to reject invalid input
(`ProductException`, `ArgumentException`, `EndOfStreamException`,
`FormatException`, and `OverflowException`). Other exceptions, hangs, and
process failures remain AFL++ findings. Inputs are capped at 1 MiB and AFL++ uses
a 2-second per-input timeout. It runs without a process memory limit because
the .NET runtime cannot start reliably under AFL++'s address-space limit. The
script skips AFL++'s native-binary check because instrumentation is in the
managed parser assembly, and acknowledges the macOS crash-reporter warning
without changing system settings.
