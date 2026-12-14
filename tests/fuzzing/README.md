# Fuzzing

This directory contains fuzzers for some of our parsers. They use
[SharpFuzz](https://github.com/Metalnem/sharpfuzz) and run in
[OneFuzz](https://eng.ms/docs/cloud-ai-platform/microsoft-specialized-clouds-msc/msc-security/security-fundamentals/the-onefuzz-service/onefuzz/fuzzeronboarding/notwindows/fuzzing-dotnet-code.html).

| Fuzzer  | File                      | What it fuzzes                                                       |
|---------|---------------------------|----------------------------------------------------------------------|
| `macho` | `Fuzzers/MachOFuzzer.cs`  | The Mach-O and static library parsers in `tools/common/MachO.cs`.    |

## Why we fuzz

Fuzzing isn't required by SDL for the current targets: these parsers run during
a developer's build on native files selected as project inputs, and don't
currently process network input or cross a privilege boundary. Findings are
normally build reliability bugs, but should be triaged against the specific
caller and input source. If a caller changes to process lower-trust input,
reassess the security impact. Each fuzzer documents this scope in a comment.

We fuzz anyway because it finds real bugs, and because having a working setup
makes it easy to add fuzzers for code that does need it.

## CI

The `fuzzing` stage in `tools/devops/automation/run-nightly-codeql.yml` runs
on Sundays, and in every manual build of that pipeline. It builds the drop and
submits it to OneFuzz, which fuzzes the
targets and files Azure DevOps bugs (assigned using the `AdoTemplate` in
`Program.cs`) for every distinct crash or hang. If the same crash is found
again, OneFuzz updates the existing bug instead of filing a new one.

## Running locally

The harness targets .NET 10, because OneFuzz runs a released .NET version. If
your SDK only has a newer runtime, set `DOTNET_ROLL_FORWARD=Major`.

Build:

```shell
dotnet build tests/fuzzing/macios-fuzzing.csproj
```

If building with `--no-restore`, first run `dotnet restore` for the fuzzing
project so the isolated `assembly-preparer` assets are available.

Run a fuzzer with a file or a directory of files (for instance to reproduce a
bug filed by OneFuzz):

```shell
dotnet tests/fuzzing/bin/Debug/net10.0/macios-fuzzing.dll macho path/to/input
```

Create the drop that's submitted to OneFuzz:

```shell
dotnet tests/fuzzing/bin/Debug/net10.0/macios-fuzzing.dll --prepare path/to/drop tests/fuzzing/seeds
```

The seed directory is checked for symlinks before the drop is created. Keep the
drop directory outside both the harness build output and the seed directory.

To fuzz locally you need Linux and
[libfuzzer-dotnet](https://github.com/Metalnem/libfuzzer-dotnet) (it doesn't
build on macOS). First create an instrumented copy of the harness in a
temporary directory:

```shell
fuzzing_dir=$(dotnet tests/fuzzing/bin/Debug/net10.0/macios-fuzzing.dll --instrument)
```

The instrumented copy only works when run by libfuzzer-dotnet. Since
libfuzzer-dotnet passes a single argument to the target, use a small wrapper
script:

```shell
cat > "$fuzzing_dir/run.sh" <<EOF
#!/bin/bash
exec dotnet "$fuzzing_dir/macios-fuzzing.dll" "\$1"
EOF
chmod +x "$fuzzing_dir/run.sh"
mkdir -p /tmp/corpus /tmp/findings
libfuzzer-dotnet --target_path="$fuzzing_dir/run.sh" --target_arg=macho -timeout=30 -artifact_prefix=/tmp/findings/ /tmp/corpus tests/fuzzing/seeds/macho
```

## Adding a fuzzer

1. Add a class that implements `IFuzzer` in `Fuzzers/`, with a comment that
   explains whether its findings are security bugs.
2. Add it to the `fuzzers` list in `Program.cs`.
3. Add a few small, valid inputs to `seeds/<name>/`.
4. If it fuzzes code in a new assembly, add that assembly to
   `targetAssemblies` in `Program.cs`.
