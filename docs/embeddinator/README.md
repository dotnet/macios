# Native host frameworks ("Embeddinator")

This directory describes the native host feature: building a .NET for iOS, tvOS, macOS or Mac
Catalyst library project into a native framework that Swift and Objective-C apps can use.
"Embeddinator" is the working name (after the archived
[Embeddinator-4000](https://github.com/mono/Embeddinator-4000)). In code and in the documentation
the feature is called "native host" (`AppleNativeHost`, `BuildAppleNativeHost`,
`dotnet_host_initialize`).

Related issues:

* [#15217](https://github.com/dotnet/macios/issues/15217): produce a self-contained native framework from a .NET project.
* [#27422](https://github.com/dotnet/macios/issues/27422): a supported way to start .NET for iOS from a native `main`.
* [#27473](https://github.com/dotnet/macios/issues/27473): .NET library hosting in native Apple apps, including Xcode build integration.
* [dotnet/android#13787](https://github.com/dotnet/android/issues/13787): the same feature for .NET for Android. We use the same names, with "Android" replaced by "Apple".

Contents:

* This file: what the feature does, how to use it, and what's in and out of scope.
* [design.md](design.md): how it's implemented.
* [pending/](pending/): open questions and work that still needs a design. There's one file per
  item, each with context, options and a recommendation, so each one can be answered in a review
  comment.

Reference documentation:

* [BuildAppleNativeHost](../building-apps/build-targets.md#buildapplenativehost): the target, the start-up API, resources, the privacy manifest and `host-manifest.json`.
* [AppleNativeHost](../building-apps/build-properties.md#applenativehost), [AppleNativeHostCreateXcFramework](../building-apps/build-properties.md#applenativehostcreatexcframework), [AppleNativeHostModuleName](../building-apps/build-properties.md#applenativehostmodulename) and [AppleNativeHostOutputPath](../building-apps/build-properties.md#applenativehostoutputpath).
* [ApplicationArtifact](../building-apps/build-items.md#applicationartifact).
* Errors and warnings: [MT7284-MT7290, MT7292 and MT7293](../website/mtouch-errors.md#MT7284), [MT2581 and MT2582](../website/mtouch-errors.md#MT2581).

## What it does

A library project opts in:

```xml
<PropertyGroup>
  <TargetFramework>net12.0-ios</TargetFramework>
  <OutputType>Library</OutputType>
  <AppleNativeHost>true</AppleNativeHost>
  <ApplicationId>com.example.mylibrary</ApplicationId>
</PropertyGroup>
```

and is built with:

```shell
dotnet build -t:BuildAppleNativeHost -c Release
```

The result is `MyLibrary.xcframework`, or a single `MyLibrary.framework` when building for one
runtime identifier. It contains the compiled managed code and the .NET runtime (NativeAOT), so
nothing else is needed. The app:

1. Embeds the framework ("Embed & Sign" in Xcode).
2. Starts .NET once, on the main thread:

   ```swift
   import MyLibrary

   try DotNetHost.initialize ()
   ```

   ```objc
   #import <MyLibrary/MyLibrary.h>

   if (dotnet_host_initialize_default () != DotNetHostStatusSuccess)
       NSLog (@"Failed to start .NET: %s", dotnet_host_get_last_error ());
   ```

3. Calls what the library exposes:
   * Public static methods with `[UnmanagedCallersOnly (EntryPoint = "...")]` in public types become
     C functions.
   * Public `NSObject` subclasses become Objective-C classes, which Swift can use too. They can't
     be subclassed from Swift or Objective-C.

The framework has generated headers (with nullability annotations and the XML documentation from
the C# code), a module map, and a small Swift overlay (`DotNetHost`), so `import MyLibrary` works
in Swift.

A project with multiple target frameworks (`TargetFrameworks`) can build all its Apple platforms
into one `.xcframework`.

## Scope

In the first version:

| Area                 | Decision                                                                                          |
|----------------------|---------------------------------------------------------------------------------------------------|
| Runtime              | NativeAOT only. The framework is a single self-contained binary.                                  |
| Registrar            | Only the `trimmable-static` registrar.                                                            |
| Output               | Dynamic `.framework` / `.xcframework` only (no static libraries or static frameworks).           |
| When it's built      | Only by the `BuildAppleNativeHost` target. `Build` and `Publish` work as for any library.         |
| Configuration        | The project's configuration (`Debug` by default), so docs and samples pass `-c Release`.         |
| Platforms            | iOS and tvOS (device and simulator), Mac Catalyst, macOS.                                        |
| Exposed API          | Public `[UnmanagedCallersOnly]` methods (as C functions) and public `NSObject` subclasses.        |
| Start-up             | `dotnet_host_initialize` must be called on the main thread. Exported functions don't check whether .NET was started. |
| App extensions       | The framework works from Xcode app extensions (it's linked with `-application_extension`). The C# project itself can't be an app extension. |
| Native references    | Static libraries and frameworks are linked into the framework. Dynamic ones aren't embedded: the app must embed them. |
| Privacy manifest     | A default `PrivacyInfo.xcprivacy` for the APIs .NET uses, merged with the project's own.          |
| Bundle identifier    | Required (`ApplicationId` or `CFBundleIdentifier`), like for apps.                               |
| Build machine        | A Mac. Remote builds from Windows aren't supported.                                              |
| Hosts per process    | One. A second .NET host (or a .NET app that loads a host) is detected at start-up and reported.   |

Not in the first version (the [pending/](pending/) directory covers the ones that need a decision):

* CoreCLR.
* C# projects that are app extensions.
* Building remotely from Windows.
* Xcode build integration, where Xcode builds the .NET project (phase 1b in #27473).
* Exposing other C# APIs (generics, `Task`, collections) to Swift.
* More than one .NET host in a process.
* Managed debugging. NativeAOT doesn't support it, but native debugging with the dSYM works.
* watchOS.

## Tests and samples

* `tests/dotnet/NativeHostLibrary`: a native host library for each platform, a project with
  multiple target frameworks, and Objective-C and Swift consumers.
* `tests/dotnet/UnitTests/NativeHostTest.cs`: builds the library and checks the framework (layout,
  `Info.plist`, privacy manifest, headers, exported symbols, `host-manifest.json`). It also compiles
  the consumers (including as an app extension), checks that subclassing the exposed classes fails,
  and runs the consumers on macOS and Mac Catalyst.
* End-to-end samples, which also serve as test solutions, are in
  [dotnet/macios-samples](https://github.com/dotnet/macios-samples).
