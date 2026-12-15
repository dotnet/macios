# Native host frameworks: design

This document describes how `BuildAppleNativeHost` is implemented. [README.md](README.md) has the
overview, and [pending/](pending/) has the open items.

## Overview

```mermaid
flowchart LR
  A[BuildAppleNativeHost<br>outer build] --> B[inner build per<br>runtime identifier]
  B --> C[C# compile, ILC,<br>trimmable-static registrar]
  C --> D[headers, module map,<br>exported symbols]
  C --> E[Swift overlay]
  D --> F[link framework<br>-dynamiclib]
  E --> F
  F --> G[framework bundle:<br>resources, Info.plist,<br>privacy manifest]
  G --> H[outer build: universal<br>frameworks, xcframework,<br>signing, host-manifest.json]
```

Each inner build is a NativeAOT build that's very close to a NativeAOT app build: the "app
bundle" is a framework, and the native executable is a dynamic library without `main`. Reusing
the app build means resources, `Info.plist`, dSYMs, native references and the registrar all work
the same way they do for apps, without a separate pipeline.

## MSBuild

All the logic is in `dotnet/targets/Microsoft.Sdk.HostLibrary.targets`, imported from
`Xamarin.Shared.Sdk.targets`. Inner builds have `_IsAppleNativeHostBuild=true`.

### Outer build

`BuildAppleNativeHost`:

1. Validates the project (`_ValidateAppleNativeHost`): `AppleNativeHost=true`, `OutputType=Library`,
   not an app extension, building on a Mac and not remotely, NativeAOT (not `PublishAot=false` or
   `UseMonoRuntime=true`), and the `trimmable-static` registrar. These are errors MT7280-MT7285.
2. Runs one inner build per runtime identifier (`_BuildAppleNativeHostInnerBuilds`). The runtime
   identifiers come from `RuntimeIdentifier`, `RuntimeIdentifiers` or a default per platform
   (device and simulator for iOS and tvOS, arm64 and x64 for macOS and Mac Catalyst). Inner builds
   get `PublishAot=true` and `_IsPublishing=true`, so they use NativeAOT even though they're
   builds (not publishes), and even for simulator runtime identifiers.
3. Merges the frameworks for the same platform variant (device, simulator, or desktop) into
   universal frameworks with `MergeAppBundles`, including the dSYMs.
4. Creates the `.xcframework` with `xcodebuild -create-xcframework` (the `CreateXcFramework` task,
   which now accepts frameworks with debug symbols). With a single runtime identifier the output
   is a plain `.framework`, and `AppleNativeHostCreateXcFramework` can override this choice.
5. Signs each framework, with `CodesignKey` or ad hoc. Xcode signs it again when it's embedded.
6. Writes `host-manifest.json` and adds the output to `@(ApplicationArtifact)`.

The outer build's output isn't part of any inner build's `FileWrites`, so `_CleanAppleNativeHost`
removes it when the project is cleaned.

Restore must know about the NativeAOT runtime packs, so the targets file sets `PublishAot`,
`SelfContained`, `_IsPublishing` and the default `RuntimeIdentifiers` during restore when
`AppleNativeHost=true`.

Project references are part of the framework's public API. They're built as normal libraries:
the inner build's global properties (`_IsAppleNativeHostBuild`, `PublishAot`, `_IsPublishing`)
are removed for them.

### Multiple target frameworks

Workload targets aren't imported in the outer build of a project with `TargetFrameworks`, so the
workload's `AutoImport.props` adds `Microsoft.Sdk.HostLibrary.CrossTargeting.targets` through
`CustomAfterMicrosoftCommonCrossTargetingTargets`. It keeps any existing value by importing it.
That file's `BuildAppleNativeHost` finds the Apple platform target frameworks (error MT7289 if
there are none), and runs `BuildAppleNativeHost` for the first one, passing all of them. That build
runs the inner builds for every target framework and puts them in one `.xcframework` in
`bin/<configuration>/`. With `-f <tfm>` the normal single-platform build runs instead. If the
project itself sets `CustomAfterMicrosoftCommonCrossTargetingTargets`, our value is overwritten,
and `BuildAppleNativeHost` doesn't exist in the outer build.

### Inner build changes

The inner build reuses the app build, with these differences (mostly in `Xamarin.Shared.Sdk.targets`
and `Xamarin.Shared.targets`, conditioned on `_IsAppleNativeHostBuild`):

* The bundle is `<Module>.framework`. Desktop frameworks use the versioned layout
  (`Versions/A`, `Versions/Current` and the top-level symlinks).
* The binary is linked with `-dynamiclib`, `-install_name @rpath/<Module>.framework/<Module>`,
  `-application_extension` and an exported symbols list.
* `Info.plist` is compiled as a framework (`CFBundlePackageType=FMWK`, no app-only keys such as
  `LSRequiresIPhoneOS` and no orientation warnings).
* App-only steps are skipped: `PkgInfo`, entitlements, debug settings, the root directory check,
  and packing library resources.
* A runtime identifier is required.
* `AppleNativeHostModuleName` defaults to `AssemblyName`, turned into a valid C identifier.
* Dynamic frameworks and libraries from native references aren't copied into the framework (iOS
  and tvOS don't support nested frameworks). The build prints message M7287 that lists them.
  Static ones are linked in.

## Generated code

### Start-up code (`tools/common/Target.cs`)

In host mode the generated `main.mm` doesn't have `main ()`, the `xamarin_initialize_callbacks`
constructor is `static`, and an empty `__managed__Main` is emitted (as for NativeAOT app
extensions built from class libraries).

### C header, module map and exported symbols

`tools/dotnet-linker/Steps/GenerateNativeHostFilesStep.cs` runs in the assembly preparer after the
registrar step (with `trimmable-static` the registrar runs after ILC). It looks at the project's
assembly and the assemblies of referenced projects (not NuGet packages, not the SDK or the BCL),
and writes:

* The umbrella header `<Module>.h`, which includes `dotnet_host.h` and has:
  * a C prototype for every public static `[UnmanagedCallersOnly (EntryPoint = "...")]` method in a
    public type (nested public types count),
  * the enums (`CF_ENUM`, or `CF_OPTIONS` for `[Flags]`), structs and function pointer types those
    prototypes use, named `<Module>_<Type>` and `<Module>_<Method>_<parameter>`,
  * the Objective-C declarations of the exposed classes (from the static registrar, see below),
  * the XML documentation (`<summary>`) from the C# code, as `///` comments.
* `module.modulemap`, a framework module with `<Module>.h` as the umbrella header.
* The exported symbols list: the `dotnet_host_*` functions, the entry points, the Objective-C
  class and metaclass symbols, and the Swift overlay's symbols. Everything else (libxamarin, the
  NativeAOT runtime, `SystemNative_*`, ...) stays hidden, which avoids clashes with the app.

Type mapping for the C functions:

| C#                                                 | C                                            |
|----------------------------------------------------|----------------------------------------------|
| `sbyte`, `byte`, `short`, ..., `ulong`             | `int8_t`, `uint8_t`, `int16_t`, ..., `uint64_t` |
| `float`, `double`                                  | `float`, `double`                            |
| `IntPtr` / `nint`                                  | `void * _Nullable`                           |
| `UIntPtr` / `nuint`                                | `uintptr_t`                                  |
| `T*`                                               | `T * _Nullable` (`const T *` with `[In]`)    |
| `delegate* unmanaged<...>`                         | a function pointer `typedef`                 |
| enum                                               | `CF_ENUM` / `CF_OPTIONS`                     |
| struct with sequential layout                      | a C `struct`                                 |
| anything else, for instance a struct with explicit layout, a packed struct, or a struct with auto-properties | warning MT2581: exported, but not in the header |

Two methods with the same entry point give warning MT2582.

### Objective-C classes (`tools/common/StaticRegistrar.cs`)

The static registrar already knows every registered class. `registrar.h` is an internal header
(ivars, internal types, `#pragma`s), so the registrar now also writes separate public declarations
for the public `NSObject` subclasses in the exposed assemblies:

* Only members the user declared (not the registrar's internal ones, such as `xamarinGetGCHandle`).
* `__attribute__((objc_subclassing_restricted))` on every class, so Swift and Objective-C can't
  subclass it. This only goes into the public header: `registrar.mm` doesn't compile if a class
  with a managed subclass is marked in `registrar.h`.
* Nullability, inside `NS_ASSUME_NONNULL_BEGIN/END`. It comes from `NullableAttribute` /
  `NullableContextAttribute` and `[NullAllowed]`. Code without nullability annotations is treated
  as nullable. Constructors return a nonnull `instancetype`.
* `nint`/`nuint` become `NSInteger`/`NSUInteger` (not `void *`), arrays become `NSArray<T *> *`,
  and object properties are `strong`.
* Only platform protocols are listed in the declaration, and only the frameworks the declarations
  need are imported.

### Swift overlay

`dotnet/nativehost/DotNetHost.swift` is compiled into every framework, per architecture, with
`swiftc -import-underlying-module -enable-library-evolution -emit-module-interface`, and linked
into the binary. The `.swiftinterface` goes into `Modules/<Module>.swiftmodule/`, so later Swift
compilers can read it. The overlay provides `DotNetHost.initialize ()` (`@MainActor`, throws
`DotNetHostError`), `DotNetHost.isInitialized` and `DotNetHost.lastError`. The C start-up
functions are `swift_private` in `dotnet_host.h`, so Swift code uses the overlay.

The overlay is compiled with the deployment target the linker ends up using (see
[pending/swift-overlay-deployment-target.md](pending/swift-overlay-deployment-target.md)), and
recompiled when its arguments change (they're written to a file that's an input of the compile
target).

## Runtime

### `dotnet_host.h`

The fixed start-up API, shipped in the SDK and copied into every framework:

* `dotnet_host_initialize (abi_version, payload_path)`, and `dotnet_host_initialize_default ()`,
  which passes `DOTNET_HOST_ABI_VERSION` and `NULL`.
* `dotnet_host_is_initialized ()`, `dotnet_host_get_last_error ()`.
* `dotnet_host_free (ptr)`, for memory that managed code allocated with
  `Marshal.StringToCoTaskMemUTF8`, `Marshal.AllocCoTaskMem` or `NativeMemory.Alloc`.
* `DotNetHostStatus`: `Success`, `AlreadyInitializing`, `NotMainThread`, `RuntimeConflict`,
  `AbiMismatch`, `PayloadNotFound` and `InitializationFailed`.

### `dotnet_host_initialize` (`runtime/monotouch-main.m`)

It does what `xamarin_main` does to start the runtime, and nothing that assumes it owns the
process:

| `xamarin_main` step                                                      | Host mode |
|--------------------------------------------------------------------------|-----------|
| `xamarin_setup`, `xamarin_bridge_setup`, `xamarin_initialize_cocoa_threads`, `xamarin_vm_initialize`, `xamarin_bridge_initialize`, `xamarin_initialize` | yes |
| `XamarinGCSupport` (collect on memory warnings)                          | yes, and kept alive (it's not autoreleased) |
| `chdir` to the app bundle, `DYLD_BIND_AT_LAUNCH`, command-line arguments | no        |
| `mono_jit_exec` / managed `Main`, `UIApplicationMain`                    | no        |
| `xamarin_bridge_shutdown`                                                | no, the runtime stays alive |

Other behavior:

* It must be called on the main thread (`NotMainThread` otherwise).
* A second call returns the first call's result. A failed start can't be retried.
* The state (including the last error) is only modified on the main thread. A call on another
  thread returns `NotMainThread` without changing it.
* The uncaught Objective-C exception handler that's installed when .NET starts calls the
  handler that was there before (for instance the app's crash reporter). If starting .NET fails,
  the app's handler is restored.
* Before starting, it checks whether another image in the process has registered libxamarin's
  `XamarinGCSupport` class (another .NET host, or a .NET app that loads the framework), and
  returns `RuntimeConflict` if so. Objective-C class names are global, so two copies can't work.
* A managed exception in `Runtime.Initialize` or while registering the platform assembly is
  returned as `InitializationFailed` (with the exception in `dotnet_host_get_last_error ()`)
  instead of aborting the process (`xamarin_process_host_initialization_exception` in
  `runtime/runtime.m`).
* Exported functions don't check whether .NET was started. Calling them first is undefined
  behavior.

## Resources and the privacy manifest

Resources (`BundleResource` and the other resource item types) go into the framework, because
the normal app resource targets run with the framework as the bundle. Code must load them from the
framework's bundle (`NSBundle.FromClass`), because `NSBundle.MainBundle` is the app's (or the app
extension's) bundle.

The framework always has a `PrivacyInfo.xcprivacy`. The default one
(`dotnet/nativehost/PrivacyInfo.xcprivacy`) lists the required reasons for the APIs the BCL uses
(see [required-reasons-bcl.md](../required-reasons-bcl.md)). If the project has its own (a `PrivacyInfo.xcprivacy`
bundle resource), the `MergePrivacyManifests` task merges the two: the required reasons for each accessed API type are
combined, and the project's values win for other keys. If the project's file can't be loaded, the
build fails with error MT7288.

## App extensions

The framework is linked with `-application_extension`, and the Swift overlay is compiled with
`-application-extension`, so Xcode doesn't warn when an app extension links it. libxamarin doesn't
call extension-unavailable APIs such as `UIApplication.sharedApplication`. The tests link the
consumers with `-fapplication-extension -Wl,-application_extension` to check this. Managed code
that calls extension-unavailable APIs isn't caught, the same as in Swift.

## host-manifest.json

Written next to the output, for tools and build integrations:

```json
{
"formatVersion": 1,
"moduleName": "MyLibrary",
"bundleIdentifier": "com.example.mylibrary",
"runtime": "NativeAOT",
"abiVersion": 1,
"platforms": [ { "platform": "iOS", "sdkVersion": "27.2", "minimumOSVersion": "15.0", "runtimeIdentifiers": [ "ios-arm64", "iossimulator-arm64" ] } ],
"filesToEmbed": [ "MyLibrary.xcframework" ]
}
```

`sdkVersion` is the Apple SDK version the slice was built against. `filesToEmbed` only lists the
native host itself, not the dynamic frameworks and libraries the project references (see
[pending/dynamic-native-references.md](pending/dynamic-native-references.md)).

## Tests

`tests/dotnet/UnitTests/NativeHostTest.cs`, using `tests/dotnet/NativeHostLibrary`:

* `BuildAndRun`: every platform with the default runtime identifiers, plus macOS with a single
  runtime identifier. It checks the layout, `Info.plist`, the merged privacy manifest, resources,
  the header (C and Objective-C declarations, nullability, imports, documentation), the exported
  symbols, and `host-manifest.json`. It compiles an Objective-C consumer with
  `-Werror=nullability-completeness` and as an app extension, checks that subclassing from
  Objective-C fails, and runs the consumer on macOS and Mac Catalyst.
* `Swift`: a Swift consumer on macOS, and checks that subclassing from Swift fails.
* `MultipleTargetFrameworks`: an iOS + macOS project, with and without `-f`.
* `InvalidConfiguration`: the validation errors.
