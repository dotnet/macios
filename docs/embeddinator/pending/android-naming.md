# Shared names with .NET for Android

## Context

The names follow [#27473](https://github.com/dotnet/macios/issues/27473) and the Android proposal
([dotnet/android#13787](https://github.com/dotnet/android/issues/13787)), with "Android"
replaced by "Apple". Neither SDK has shipped them, so they should be agreed with the Android team
before they're documented as stable.

| Concept               | .NET for Android (proposed)          | .NET for Apple (implemented)                     |
|-----------------------|--------------------------------------|--------------------------------------------------|
| Opt-in property       | `AndroidNativeHost`                  | `AppleNativeHost`                                |
| Target                | `BuildAndroidNativeHost`             | `BuildAppleNativeHost`                           |
| Output                | host AAR                             | `.framework` / `.xcframework`                    |
| File next to output   | `host-dependencies.json`             | `host-manifest.json` (different content: no package dependencies) |
| Start .NET            | `DotNetHost.initialize (Context)`    | `DotNetHost.initialize ()` (Swift), `dotnet_host_initialize` (C) |
| Is it started?        | `DotNetHost.isInitialized ()`        | `DotNetHost.isInitialized`, `dotnet_host_is_initialized ()` |
| Failure               | `DotNetHostInitializationException`  | `DotNetHostError` (Swift), `DotNetHostStatus` + `dotnet_host_get_last_error ()` (C) |
| Output path           | (not named)                          | `AppleNativeHostOutputPath`                      |
| Module name           | n/a                                  | `AppleNativeHostModuleName`                      |
| Reported artifact     | (not decided)                        | `@(ApplicationArtifact)`, `PackageFormat` = `framework` / `xcframework` |
| Build integration     | Gradle script                        | Xcode script (not implemented)                   |

## Options

1. Keep these names, and ask the Android team to confirm them (and to report the host AAR through
   `@(ApplicationArtifact)` too).
2. Wait for the Android team before the first preview, and rename if needed.

## Recommendation

Option 1: post the table on #27473 and dotnet/android#13787. The names are easy to change before
the first preview.
