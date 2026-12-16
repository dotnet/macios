# CoreCLR support

## Context

Native hosts are NativeAOT only. Android's first version uses CoreCLR. CoreCLR on Apple platforms
needs the runtime as several dynamic frameworks (`libcoreclr` and five `System.*.Native`
libraries, plus an R2R framework), because the runtime packs don't have static libraries
([#26707](https://github.com/dotnet/macios/issues/26707)). iOS doesn't support nested
frameworks, so the app would have to embed all of them. CoreCLR also doesn't export
`[UnmanagedCallersOnly (EntryPoint = ...)]` methods as native symbols, so the C functions would
need generated stubs, and the runtime's bundle lookups (`[NSBundle mainBundle]`) would have to
point at the framework.

`dotnet_host_initialize` already takes a `payload_path` (must be `NULL` today) so a CoreCLR mode
can be added without breaking the ABI.

## Options

1. Stay NativeAOT only.
2. Add CoreCLR with companion frameworks listed in `host-manifest.json` (`filesToEmbed`).
3. Add CoreCLR once dotnet/runtime ships static libraries, so the framework stays self-contained.

## Recommendation

Option 1 for the first version, then option 3 if there's demand (mostly for faster builds and no
trimming warnings).
