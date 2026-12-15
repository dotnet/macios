# Xcode build integration (phase 1b)

## Context

[#27473](https://github.com/dotnet/macios/issues/27473) asks for normal Xcode builds: a Swift app
references the .NET project, and pressing Run in Xcode (or `xcodebuild`) builds it. Android has
the same plan with a Gradle script ([dotnet/android#13787](https://github.com/dotnet/android/issues/13787)).
Only the prebuilt framework (phase 1a) is implemented.

The original design:

* The SDK ships an Xcode script and an `.xcconfig`. `dotnet msbuild -getProperty:AppleNativeHostXcodeScript`
  returns the script's location (Android: `AndroidNativeHostGradleScript`).
* An optional `dotnet new apple-host-init` template wires it into an Xcode project
  (Android: `android-host-init`).
* The script maps Xcode settings to MSBuild (`CONFIGURATION`, `PLATFORM_NAME` + `ARCHS` to
  `RuntimeIdentifier`, the deployment target, a per-destination output path), runs
  `dotnet build -t:BuildAppleNativeHost` with a single runtime identifier before Swift compiles,
  and installs the files listed in `host-manifest.json` before Xcode signs the app.

Known hard parts:

* Build order: the module must exist before Swift compiles `import MyLibrary`. A scheme
  pre-action isn't enough.
* User script sandboxing (`ENABLE_USER_SCRIPT_SANDBOXING`, on by default): restore writes to the
  NuGet cache and may need the network, and the inputs aren't known statically.
* Finding `dotnet` without the user's login shell `PATH`, and honoring `global.json`.
* Signing and archiving order, parallel destinations, and cleaning only our files.

## Options

1. Implement the script, the query property and the template as designed, matching Android.
2. Ship only documentation for a hand-written Run Script build phase that calls `dotnet build`.
3. Ship a Swift package plugin instead of a script.

## Recommendation

Option 1, in a separate PR, after agreeing on the details with the Android team. Option 2 is a
useful first step for the docs in the meantime.
