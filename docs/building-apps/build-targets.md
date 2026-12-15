---
title: .NET for iOS, Mac Catalyst, macOS, and tvOS build targets
description: This document lists all the MSBuild targets specific to .NET for iOS, Mac Catalyst, macOS, and tvOS
ms.date: 12/05/2024
---

# Build targets for iOS, Mac Catalyst, macOS and tvOS

The following build targets are defined in .NET for iOS, Mac Catalyst, macOS, and tvOS projects.

## Build (Default)

Builds the source code within a project and all dependencies.

## BuildAppleNativeHost

Builds the project as a native framework (a "native host") that apps written in Swift or Objective-C can use.

The project must be a library project (`OutputType=Library`) with the [AppleNativeHost](build-properties.md#applenativehost) property set to `true`:

```xml
<PropertyGroup>
  <TargetFramework>net12.0-ios</TargetFramework>
  <OutputType>Library</OutputType>
  <AppleNativeHost>true</AppleNativeHost>
  <ApplicationId>com.example.mylibrary</ApplicationId>
</PropertyGroup>
```

```shell
$ dotnet build -t:BuildAppleNativeHost -c Release
```

Pass `-c Release` to build an optimized framework: the target uses the project's configuration, which is `Debug` by default.

The framework contains the compiled managed code and the .NET runtime (NativeAOT is always used, and the `trimmable-static` registrar is required), so nothing else is needed to use it. It's a dynamic framework, and it can also be used from app extensions.

By default the target builds for these runtime identifiers, and creates an `.xcframework`:

| Platform     | Runtime identifiers                   |
|--------------|---------------------------------------|
| iOS          | `ios-arm64;iossimulator-arm64`        |
| tvOS         | `tvos-arm64;tvossimulator-arm64`      |
| Mac Catalyst | `maccatalyst-arm64;maccatalyst-x64`   |
| macOS        | `osx-arm64;osx-x64`                   |

If the project has multiple target frameworks (`TargetFrameworks`), the target builds every Apple platform target framework, and puts all of them in a single `.xcframework` in the output directory (`bin/<configuration>`). Other target frameworks are ignored. Pass a target framework (for example `-f net12.0-ios`) to build only that platform. Building all the target frameworks doesn't work if the project sets the `CustomAfterMicrosoftCommonCrossTargetingTargets` property, because the SDK uses it to add the target to the project.

Set the `RuntimeIdentifier` property to build a `.framework` for a single runtime identifier, or the `RuntimeIdentifiers` property to build for a different set of runtime identifiers. See also [AppleNativeHostCreateXcFramework](build-properties.md#applenativehostcreatexcframework), [AppleNativeHostModuleName](build-properties.md#applenativehostmodulename) and [AppleNativeHostOutputPath](build-properties.md#applenativehostoutputpath).

The framework exposes:

* Public static methods with the `[UnmanagedCallersOnly (EntryPoint = "...")]` attribute in public types, as C functions. The framework's header declares these functions, together with any structs, enums and function pointer types they use.
* Public `NSObject` subclasses, as Objective-C classes. These classes can't be subclassed from Swift or Objective-C.

The Objective-C declarations have nullability annotations based on the C# nullability annotations: types that aren't annotated (code without `#nullable enable`) are nullable. Pointers in the C function declarations are always nullable.

Only the API in the project itself and in referenced projects is exposed (not the API in NuGet packages).

The app must call `dotnet_host_initialize` (`DotNetHost.initialize ()` in Swift, which is `@MainActor` and throws a `DotNetHostError` if .NET can't be started) on the main thread to start .NET, before using anything else from the framework. In Swift, the C functions to start .NET are only available through `DotNetHost`.

```swift
import MyLibrary

try DotNetHost.initialize ()
```

```objc
#import <MyLibrary/MyLibrary.h>

if (dotnet_host_initialize_default () != DotNetHostStatusSuccess)
    NSLog (@"Failed to start .NET: %s", dotnet_host_get_last_error ());
```

Strings or other memory allocated in managed code with `Marshal.StringToCoTaskMemUTF8`, `Marshal.AllocCoTaskMem` or `NativeMemory.Alloc` and returned to native code must be freed with `dotnet_host_free`.

Resources (such as `BundleResource` items) are copied into the framework. Use the framework's bundle (for example `NSBundle.FromClass (new Class (typeof (MyNSObjectSubclass)))`) to load them, because `NSBundle.MainBundle` is the app's bundle.

The framework includes a privacy manifest (`PrivacyInfo.xcprivacy`) with the required reasons for the APIs .NET uses. If the project has its own `PrivacyInfo.xcprivacy` file, the two are merged: the required reasons for the accessed APIs are combined, and the project's values win for all other keys.

`dotnet_host_initialize` returns `DotNetHostStatusInitializationFailed` if managed code throws an exception while .NET is starting, and `dotnet_host_get_last_error` returns the exception's details.

Dynamic frameworks and libraries the project references aren't included in the framework, the app must embed them as well. Static libraries and frameworks are linked into the framework.

Only one native host (or other .NET app or library) can be loaded in a process; `dotnet_host_initialize` returns `DotNetHostStatusRuntimeConflict` if it detects another one.

The target also writes a `host-manifest.json` file next to the framework or xcframework, which describes it (the module name, the bundle identifier, the platforms with their runtime identifiers, minimum OS versions and the Apple SDK versions they were built with, and the native host itself, in `filesToEmbed`). Dynamic frameworks and libraries the project references aren't listed yet; the build prints them in a message instead.

The target adds the framework or xcframework to the [ApplicationArtifact](build-items.md#applicationartifact) item group (with `PackageFormat` set to `framework` or `xcframework`, and `PlatformName` set to the platforms in it).

This target is only supported when building on a Mac.

## Clean

Removes all files generated by the build process.

## ComputeAvailableDevices

Queries and returns a list of available iOS or tvOS devices and simulators that can be used with `dotnet run`.

This target is called automatically by the .NET SDK's `dotnet run` command to
support device selection via the `--device` option. It returns a `@(Devices)`
item group where each device has the following metadata:

- **Description**: The name of the device (e.g., "iPhone 16 - iOS 26.0" for simulators, "My iPhone 16" for physical devices)
- **Type**: Either "Device" or "Simulator"
- **OSVersion**: The OS version of the device
- **UDID**: The UDID of the device
- **RuntimeIdentifier**: The RuntimeIdentifier of the device

For example, to list all available devices:

```shell
$ dotnet build -t:ComputeAvailableDevices
```

This target is part of the [.NET SDK device selection specification](https://github.com/dotnet/sdk/blob/2b9fc02a265c735f2132e4e3626e94962e48bdf5/documentation/specs/dotnet-run-for-maui.md) and enables commands like:

```shell
$ dotnet run --device UDID
```

Added in .NET 11.

## DeployToDevice

Deploys an already-built iOS or tvOS app to a device or simulator without
building it again. A specific deployment target can be selected with the
`$(Device)` property.

```dotnetcli
dotnet build -t:DeployToDevice project.csproj -p:Device=<udid>
```

The .NET SDK calls this target during `dotnet run`, including when the
`--no-build` option is specified.

Hot Reload startup hooks are copied to a physical device when computing launch
arguments, after deployment. Calling `DeployToDevice` alone does not prepare
the startup hooks or the Hot Reload launch environment.

Added in .NET 11.

## GetApplicationArtifacts

Builds the project and returns the `@(ApplicationArtifact)` item group. This
target always runs `Build` first so platform `.app`, `.ipa`, `.pkg`, and
`.xcarchive` artifacts are produced and collected before any custom metadata
extension targets run. The `Publish` target returns the same item group for
artifacts it creates.

The returned item group reflects the artifacts the current invocation is
configured to build; it does not scan for `.ipa`, `.pkg`, or `.xcarchive` files
left on disk by a previous build. The `.app` bundle is always collected for an
application project (excluding app extension and watch app projects), while the
`.ipa`, `.pkg`, and `.xcarchive` outputs are only collected when
[BuildIpa](build-properties.md#buildipa),
[CreatePackage](build-properties.md#createpackage), or
[ArchiveOnBuild](build-properties.md#archiveonbuild) (respectively) is enabled in
the same invocation. The `Publish` target enables `BuildIpa` (mobile) or
`CreatePackage` (desktop) by default.

```shell
$ dotnet build MyApp.csproj -t:GetApplicationArtifacts -getItem:ApplicationArtifact
$ dotnet build MyApp.csproj -t:Publish -getItem:ApplicationArtifact
```

See [ApplicationArtifact](build-items.md#applicationartifact) for supported metadata.

Targets that need to add or update `@(ApplicationArtifact)` metadata before
`GetApplicationArtifacts` or `Publish` returns can append to
[GetApplicationArtifactsDependsOn](build-properties.md#getapplicationartifactsdependson).

## Run

Builds the source code within a project and all dependencies, and then deploys and runs it
on a default simulator/device. A specific deployment target can be set by using the `$(Device)` property.

```dotnetcli
dotnet build -t:Run project.csproj -p:Device=<udid>
```
