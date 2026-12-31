---
title: .NET for iOS, Mac Catalyst, macOS, and tvOS build items
description: This document lists all the MSBuild items specific to .NET for iOS, Mac Catalyst, macOS, and tvOS
ms.date: 12/05/2024
---

# Build items for iOS, Mac Catalyst, macOS and tvOS

Build items control how .NET for iOS, Mac Catalyst, macOS, and tvOS
application or library projects are built.

## AdditionalAppExtensions

An item group that contains any additional app extensions to copy into the app bundle.

The following metadata can be set:

* Include: The path to the build directory for the Xcode app extension project.
* Name: The name of the extension.
* BuildOutput: This value is appended to the `Include` value to produce the location of the appex bundle. Typically Xcode will place simulator and device builds in different locations, so this can be used to have a single `AdditionalAppExtensions` entry pointing to two different appex bundles, depending on whether building for the simulator or device.
* CodesignEntitlements: Specifies the entitlements to use when signing the app extension. The default value is '%(Name).entitlements' in the 'Include' build directory (if this file exists).
* CodesignWarnIfNoEntitlements: A warning will be produced if no `CodesignEntitlements` value is set. This property can be set to `false` to silence this warning.

Example:

```xml
<ItemGroup>
    <AdditionalAppExtensions Include="path/to/my.appex">
        <Name>MyAppExtensionName</Name>
        <BuildOutput Condition="'$(SdkIsSimulator)' == 'false'">DerivedData/MyAppExtensionName/Build/Products/Debug-iphoneos</BuildOutput>
        <BuildOutput Condition="'$(SdkIsSimulator)' == 'true'">DerivedData/MyAppExtensionName/Build/Products/Debug-iphonesimulator</BuildOutput>
        <CodesignEntitlements>path/to/Entitlements-appextension.plist</CodesignEntitlements>
        <CodesignWarnIfNoEntitlements>false</CodesignWarnIfNoEntitlements>
    </AdditionalAppExtensions>
</ItemGroup>
```

An example solution can be found here: [TestApplication](https://github.com/chamons/xamarin-ios-swift-extension/tree/master/App/net6/TestApplication).

## AlternateAppIcon

The `AlternateAppIcon` item group can be used to specify alternate app icons.

The `Include` metadata must point to the filename of an `.appiconset` (for
iOS, macOS and Mac Catalyst) or `.imagestack` (for tvOS) image resource
inside an asset catalog.

Example:

```xml
<ItemGroup>
    <!-- The value to put in here for the "Resources/MyImages.xcassets/MyAlternateAppIcon.appiconset" resource would be "MyAlternateAppIcon" -->
    <AlternateAppIcon Include="MyAlternateAppIcon" />
</ItemGroup>
```

See also:
* The [AppIcon](build-properties.md#appicon) property.
* The [IncludeAllAppIcons](build-properties.md#includeallappicons) property.

## AtlasTexture

An item group that contains atlas textures.

## AppManifestEntry

An item group that contains entries to add to the app manifest (Info.plist).

These entries are processed last and override entries from the main app
manifest, partial app manifests, and generated values.

The following types are supported:

```xml
<ItemGroup>
    <AppManifestEntry Include="BooleanKey" Type="Boolean" Value="true" />
    <AppManifestEntry Include="StringKey" Type="String" Value="stringvalue" />
    <AppManifestEntry Include="StringArrayKey" Type="StringArray" Value="a;b" />
    <AppManifestEntry Include="StringArrayKeyWithCustomSeparator" Type="StringArray" Value="a|b" ArraySeparator="|" />
    <AppManifestEntry Include="KeyToRemove" Type="Remove" />
</ItemGroup>
```

Boolean values may be `true` or `false` (case-insensitive). String arrays use a
semicolon as the default separator, which can be changed with the
`ArraySeparator` metadata.

## BGenReferencePath

The list of assembly references to pass to the `bgen` tool (binding generator).

Typically this is handled automatically by adding references as
`ProjectReference` or `PackageReference` items instead.

## BundleResource

Files to be copied to the app bundle.

See also:

* https://github.com/dotnet/macios/blob/main/dotnet/BundleContents.md

## CodesignBundle

Additional bundles inside the final app that should be signed.

The purpose is to include in the app signing any other bundles that are copied manually (for instance through custom MSBuild targets during the build) to the app bundle.

The path to include is the path to the app bundle to sign inside the main app bundle, including the app bundle name itself.

Example:

```xml
<ItemGroup>
    <CodesignBundle Include="$(AssemblyName).app/Contents/SharedSupport/MyCustomBundle.app" />
</ItemGroup>
```

There are several pieces of metadata that can be set on the `CodesignBundle` item to direct how signing occurs:

* [CodesignAllocate](build-properties.md#codesignallocate)
* [CodesignEntitlements](build-properties.md#codesignentitlements)
* [CodesignExtraArgs](build-properties.md#codesignextraargs)
* [CodesignKeychain](build-properties.md#codesignkeychain)
* [CodesignResourceRules](build-properties.md#codesignresourcerules)
* [CodesignSigningKey](build-properties.md#codesignkey)
* [CodesignUseHardenedRuntime](build-properties.md#usehardenedruntime)
* [CodesignUseSecureTimestamp](build-properties.md#usehardenedruntime)

Example:

```xml
<ItemGroup>
    <CodesignBundle Include="$(AssemblyName).app/Contents/SharedSupport/MyCustomBundle.app">
        <CodesignEntitlements>path/to/Entitlements.plist</CodesignEntitlements>
    </CodesignBundle>
</ItemGroup>
```

Any metadata not set will use the corresponding property instead (for instance if the `CodesignSigningKey` metadata is not set, the value of the `CodesignSigningKey` property will be used instead.)

## CodesignItem

Additional native files inside the app bundle that should be signed. This can
be used for command-line tools such as `ffmpeg` in macOS and Mac Catalyst apps.
It does not copy files into the app bundle or enable running subprocesses on
iOS or tvOS.

The `Include` path is relative to the root of the app bundle, without the app
bundle name. In an app extension project, it is relative to that extension's
bundle. Files must be copied into the bundle before signing.

For example:

```xml
<ItemGroup>
    <Content Include="tools/ffmpeg"
             PublishFolderType="RootDirectory"
             TargetPath="Contents/MacOS/ffmpeg" />
    <CodesignItem Include="Contents/MacOS/ffmpeg">
        <CodesignEntitlements>Helper.entitlements</CodesignEntitlements>
        <CodesignExtraArgs>--identifier=com.example.myapp.ffmpeg</CodesignExtraArgs>
    </CodesignItem>
</ItemGroup>
```

To discover multiple binaries, set `Include` to a directory inside the bundle
and specify `FilePattern`:

```xml
<ItemGroup>
    <CodesignItem Include="Contents/Helpers" FilePattern="**/*" />
    <CodesignItem Include="Contents/Helpers/ffmpeg"
                  CodesignEntitlements="Helper.entitlements" />
</ItemGroup>
```

`FilePattern` is relative to the included directory and supports MSBuild
wildcards: `*`, `?`, and `**` for recursive directory matching. The search runs
on the Mac after the bundle is created, including for remote builds. Do not
put output-directory wildcards in `Include`: MSBuild expands those before
signing, against the project directory. Searches only enter directories that
can match the pattern; `*` searches the included directory without entering
its subdirectories.

Discovery selects Mach-O executables, dynamic libraries, and loadable bundles,
including universal binaries. It ignores other files, such as text files,
object files, and static libraries. An explicitly included file must exist and
be one of these supported types; a discovery directory must also exist.
Use [CodesignBundle](#codesignbundle) for application bundles.

Both `Include` and `FilePattern` must be relative paths without `..` segments.
Signing outside the owning app bundle is an error, including paths that escape
through symbolic links. Directory searches do not follow directory symlinks.

The signing metadata listed under [CodesignBundle](#codesignbundle) is also
supported. Unspecified settings use the app's signing settings, except for
`CodesignEntitlements`, which is **not inherited**. Set it explicitly for
helpers that need entitlements. Relative entitlement paths are resolved
against the project that declares the item. For sandboxed helpers, see
[Apple's helper tool guidance](https://developer.apple.com/documentation/xcode/embedding-a-helper-tool-in-a-sandboxed-app);
the main app's entitlements are generally not appropriate for its helpers.

Explicit file settings take precedence over directory discovery and automatic
library discovery. Duplicate file requests with different settings produce a
warning. [SkipCodesignItems](#skipcodesignitems) can exclude files or
directories. Files are signed before their enclosing bundles, using the
existing incremental signing behavior.

Signing alone does not guarantee notarization or App Store approval. Binaries
must also have suitable architectures, dependencies, entitlements, and bundle
locations. In particular, Apple recommends `Contents/MacOS` for helper tools.

## Collada

An item group that contains collada assets.

## Content

Resources (files) to be copied to the app bundle.

They will be placed in the the following directory inside the app bundle:

* /Resources: iOS and tvOS
* /Contents/Resources: macOS and Mac Catalyst

It's possible to set the `Link` metadata to a path relative to the target
directory to change the location in the app bundle.

Example:

```xml
<ItemGroup>
    <Content Include="Readme.txt" Link="Documentation/Readme.txt" />
</ItemGroup>
```

would place the file in the following location:

* /Resources/Documentation/Readme.txt: iOS, tvOS
* /Contents/Resources/Documentation/Readme.txt: macOS, Mac Catalyst

See also:

* https://github.com/dotnet/macios/blob/main/dotnet/BundleContents.md

## CoreMLModel

An item group that contains CoreML models.

## CustomEntitlements

An item group that contains custom entitlements to add to the app.

These entitlements are processed last, and will override any other
entitlements, either from the file specified with the
[CodesignEntitlements](build-properties.md#codesignentitlements) property, or
from the provisioning profile in use (if any).

This is the format:

```xml
<ItemGroup>
    <CustomEntitlements Include="name.of.entitlement" Type="Boolean" Value="true" /> <!-- value can be 'false' too (case doesn't matter) -->
    <CustomEntitlements Include="name.of.entitlement" Type="String" Value="stringvalue" />
    <CustomEntitlements Include="name.of.entitlement" Type="StringArray" Value="a;b" /> <!-- array of strings, separated by semicolon -->
    <CustomEntitlements Include="name.of.entitlement" Type="StringArray" Value="a😁b" ArraySeparator="😁" /> <!-- array of strings, separated by 😁 -->
    <CustomEntitlements Include="name.of.entitlement" Type="Remove" /> <!-- This will remove the corresponding entitlement  -->
</ItemGroup>
```

## ITunesArtwork

An item group that contains iTunes artwork for IPAs.

Only applicable to iOS and tvOS projects.

## ITunesMetadata

Only applicable to iOS and tvOS projects.

## ImageAsset

An item group that contains image assets, including files inside asset catalogs
(\*.xcassets) and Icon Composer directories (\*.icon).

The `XSAppIconAssets` and `XSLaunchImageAssets` keys in `Info.plist` select
assets by name; the directory part of each value is ignored. This also applies
to asset catalogs outside the project directory or linked into the project.
On iOS, a name that does not match an included asset causes an `actool` error,
even if the directory part does not match any catalog. Remove stale keys from
`Info.plist` if those assets are no longer used.

If `XSAppIconAssets` or `XSLaunchImageAssets` in Info.plist refers to a missing
directory, the build emits warning MT7239, including on incremental builds.
These paths are relative to the project directory.

## InterfaceDefinition

An item group that contains interface definitions (\*.xib or \*.storyboard files).

## LinkDescription

Additional xml files to pass to the trimmer.

This is the same as setting [TrimmerRootDescriptor](/dotnet/core/deploying/trimming/trimming-options?#root-descriptors).

## LinkerArgument

Additional arguments to pass to the native linker (`ld`) when compiling the main executable for an app or app extension.

Example 1 (to link with the `AudioToolbox` framework):

```xml
<ItemGroup>
    <LinkerArgument Include="-framework" />
    <LinkerArgument Include="AudioToolbox" />
</ItemGroup>
```

Example 2 (to link with a custom static library):

```xml
<ItemGroup>
    <LinkerArgument Include="$(MSBuildProjectDirectory)/libCustom.a" />
</ItemGroup>
```

Each argument to the linker is a separate `LinkerArgument`, and arguments must not be quoted.

All the arguments will be passed to the native linker in the order they're
added to the `LinkerArgument` item group, but the exact location within all
the arguments passed to the native linker is not defined.

The native executable will be rebuilt automatically if the set of
`LinkerArgument` changes between builds, but if a `LinkerArgument` points to a
file (such as a static library), and that file changes, this change will not
be detected and the native executable will not be rebuilt automatically.

## Metal

An item group that contains metal assets.

## MlaunchAdditionalArguments

An item group that contains extra arguments to the `mlaunch` tool, which is used to launch apps on device and in the simulator. The `mlaunch` tool is considered an internal tool, and behaviour may change at any time.

> [!NOTE]
> This only applies when launching the app from the command line (`dotnet run` or `dotnet build -t:Run`), not when launching from the IDE.

## MlaunchEnvironmentVariables

An item group that contains environment variables that will be set when the app is launched, either on device or in the simulator.

> [!NOTE]
> This only applies when launching the app from the command line (`dotnet run` or `dotnet build -t:Run`), not when launching from the IDE.

## ApplicationArtifact

An item group that contains final application artifacts produced by Apple platform builds and publishes. The item identity is the absolute path to the artifact. This can include:

* `.app` app bundles for iOS, tvOS, macOS, and Mac Catalyst apps.
* `.ipa` packages when [BuildIpa](build-properties.md#buildipa) is enabled.
* `.pkg` installer packages when [CreatePackage](build-properties.md#createpackage) is enabled.
* `.xcarchive` directories when [ArchiveOnBuild](build-properties.md#archiveonbuild) is enabled.

The following metadata is set:

* `PackageFormat`: The artifact format. Possible values are `app`, `ipa`, `pkg`, and `xcarchive`.
* `IsDirectory`: `true` for `.app` and `.xcarchive` outputs; `false` for `.ipa` and `.pkg` outputs.
* `PlatformName`: The Apple platform name, such as `iOS`, `tvOS`, `macOS`, or `MacCatalyst`.
* `BundleIdentifier`: The resolved app bundle identifier.
* `ApplicationId`: The resolved app bundle identifier.
* `ApplicationTitle`: The final `CFBundleDisplayName` value.
* `ApplicationName`: The final `CFBundleDisplayName` value, falling back to `CFBundleName` when `CFBundleDisplayName` isn't set.
* `ApplicationDisplayVersion`: The final `CFBundleShortVersionString` value.
* `ApplicationVersion`: The final `CFBundleVersion` value.

The shared application metadata is read from the compiled app bundle
`Info.plist`, so values supplied by a custom manifest take precedence over
single-project properties. Values that are resolved or localized by Apple at a
later stage are returned as written in the compiled manifest; the build does
not choose a locale.

Example:

```xml
<Target Name="WriteApplicationArtifacts" AfterTargets="Build">
    <WriteLinesToFile
        File="$(OutputPath)application-artifacts.txt"
        Lines="@(ApplicationArtifact->'%(Identity)|%(PackageFormat)')"
        Overwrite="true" />
</Target>
```

See also the [GetApplicationArtifacts](build-targets.md#getapplicationartifacts) target.

## NativeReference

An item group that contains any native references that should be linked into
or linked with when building the native executable. `NativeReference` can be
used in both binding projects (`IsBindingProject=true`) and application
projects.

The `Include` attribute can point to:

* Static libraries (`*.a`).
* Dynamic libraries (`*.dylib`).
* Frameworks (`*.framework`).
* XCFrameworks (`*.xcframework`) or compressed XCFrameworks (`*.xcframework.zip`).

For an `.xcframework`, `Include` should point to the `.xcframework` root
directory (or `.xcframework.zip` archive), not to a slice inside it. At build
time, the SDK reads the XCFramework's `Info.plist` and automatically selects
the slice matching the target platform (`ios`, `tvos`, `macos`), platform
variant (`simulator` or `maccatalyst`, when applicable), and target
architecture (`arm64`, `x86_64`).

For frameworks, set the `Kind` metadata to `Framework` and specify the path to
the `.framework` directory or the library inside it. To link a system framework
by name instead, use [LinkerArgument](#linkerargument) items with `-framework`
followed by the framework name.

Native framework directory names must use the lowercase `.framework` extension.
Other capitalization, such as `.Framework` or `.FRAMEWORK`, produces warning
`MT7200` because the framework may not be linked or bundled
correctly. Rename the directory and update the reference to use `.framework`.

The following metadata can be set on `NativeReference` items:

* `Kind`: The type of native binary: `Static` (`*.a`), `Dynamic` (`*.dylib`), or `Framework` (`*.framework`). Required for all `NativeReference` items in binding projects (`IsBindingProject=true`), and for direct `*.a` and `*.dylib` `NativeReference` items in application projects. In application projects, `Kind` is inferred automatically for `*.framework`, `*.xcframework`, and `*.xcframework.zip` items from the resolved native binary.
* `SmartLink`: A boolean value indicating whether the native linker can strip unused symbols (`-dead_strip`). Defaults to `true`. Only applies to legacy embedded binding references (`[LinkWith]`); ignored for sidecar binding resource packages (`NoBindingEmbedding=true`, the default) and direct application `NativeReference` items.
* `ForceLoad`: A boolean value indicating whether `-force_load` should be passed to the native linker for a static library. Defaults to `false`.
* `Frameworks`: A space-separated list of Apple frameworks (without the `.framework` extension) that the native library depends on and must be linked with.
* `WeakFrameworks`: A space-separated list of Apple frameworks that should be weakly linked (`-weak_framework`).
* `LinkerFlags`: Additional command-line flags to pass to the native linker (for example, `-lc++` or `-lsqlite3`).
* `IsCxx`: A boolean value indicating whether the native library uses C++. Defaults to `false`. Accepted for compatibility; the native linker always links using `clang++`, so setting this metadata has no additional effect.
* `NeedsGccExceptionHandling`: A boolean value indicating whether the native library requires linking with `-lgcc_eh`. Defaults to `false`.
* `LinkWithSwiftSystemLibraries`: A boolean value indicating whether the native library requires linking with the Swift system libraries. Defaults to `false`.
* `NoDSymUtil`: A boolean value that overrides the project-level [NoDSymUtil](build-properties.md#nodsymutil) property for this specific framework or dynamic library.
* `NoSymbolStrip`: A boolean value that overrides the project-level [NoSymbolStrip](build-properties.md#nosymbolstrip) property for this specific framework or dynamic library.

Example (referencing a single `.xcframework` containing a `.framework` in a binding project):

```xml
<ItemGroup>
    <NativeReference Include="NativeLibs/MyFramework.xcframework">
        <Kind>Framework</Kind>
        <Frameworks>Foundation UIKit</Frameworks>
    </NativeReference>
</ItemGroup>
```

> [!NOTE]
> An `.xcframework` bundle can contain `.framework` bundles, static `.a` libraries, or `.dylib` dynamic libraries. Set `Kind` to match what the slice contains (`Framework`, `Static`, or `Dynamic`).

Example (referencing multiple `.xcframework` items in a single binding project, such as a primary SDK and its native dependency XCFrameworks):

```xml
<ItemGroup>
    <NativeReference Include="NativeLibs/MyPrimarySdk.xcframework">
        <Kind>Framework</Kind>
    </NativeReference>
    <NativeReference Include="NativeLibs/MyDependencyA.xcframework">
        <Kind>Framework</Kind>
    </NativeReference>
    <NativeReference Include="NativeLibs/MyDependencyB.xcframework">
        <Kind>Static</Kind>
        <ForceLoad>True</ForceLoad>
    </NativeReference>
</ItemGroup>
```

Supporting dependency XCFrameworks included as `NativeReference` items in a
binding project are automatically packaged into the binding resource package
and linked/bundled into the consuming app. You do not need to write C# API
definitions (`ApiDefinition.cs`) for native dependency XCFrameworks unless you
want to expose their APIs directly to C# callers.

> [!IMPORTANT]
> When an application project references a binding project via `ProjectReference` or a binding NuGet package via `PackageReference`, the binding's native references are carried transitively through its binding resource package (`$(AssemblyName).resources` or `$(AssemblyName).resources.zip`). Do **not** duplicate the binding's `NativeReference` items in the consuming application project.

See also:

* [CompressBindingResourcePackage](build-properties.md#compressbindingresourcepackage)
* [NoBindingEmbedding](build-properties.md#nobindingembedding)
* [Use and distribute native libraries](/dotnet/ios/binding-libs/)
* [Bind and distribute XCFrameworks](/dotnet/ios/binding-libs/xcframeworks)

## ObjcBindingApiDefinition

An item group that lists all the API definitions for binding projects.

## ObjcBindingCoreSource

An item group that lists all the core source code for binding projects.

## ObjCBindingNativeFramework

This item group is no longer supported in .NET 12+ and is ignored.
Use [NativeReference](#nativereference) to include native frameworks in binding projects instead.

## ObjcBindingNativeLibrary

An item group that lists all the native libraries that should be included in a binding project.

This item group is deprecated. Use [NativeReference](#nativereference) instead.
It produces a build warning when targeting .NET 12 or earlier, and a build error when targeting .NET 13 or later.

## PartialAppManifest

`PartialAppManifest` can be used to add additional partial app manifests that
will be merged with the main app manifest (Info.plist).

Any values in the partial app manifests will override values in the main app
manifest unless the `Overwrite` metadata is set to `false`.

If the same value is specified in multiple partial app manifests, it's
undetermined which one will be the one used.

```xml
<ItemGroup>
    <PartialAppManifest Include="my-partial-manifest.plist" Overwrite="false" />
</ItemGroup>
```

If the developer needs to execute a target to compute what to add to the
`PartialAppManifest` item group, it's possible to make sure this target is
executed before the `PartialAppManifest` items are procesed by adding it to
the `CollectAppManifestsDependsOn` property:

```xml
<PropertyGroup>
    <CollectAppManifestsDependsOn>
        AddPartialAppManifests;
        $(CollectAppManifestsDependsOn);
    </CollectAppManifestsDependsOn>
</PropertyGroup>
<Target Name="AddPartialAppManifests">
    <ItemGroup>
        <PartialAppManifest Include="MyPartialAppManifest.plist" />
    </ItemGroup>
</Target>
```

## ReferenceNativeSymbol

The item group `ReferenceNativeSymbol` can be used to specify how we should
handle a given native symbol: either ignore it, or ask the native linker to
keep it (by passing the symbol as `-u ...` or in a symbol file to the native
linker).

There are two supported types of metadata:

* `SymbolType`: either `ObjectiveCClass`, `Function` or `Field`. Used to
  compute the complete native name of a symbol (for instance, the native
  symbol for the Objective-C class `MyClass` is `_OBJC_CLASS_$_MyClass`,
  while for a function `MyFunction` it's just `_MyFunction`.
* `SymbolMode`: either `Ignore` or not set. `Ignore` means to not pass the given
  symbol to the native linker, the default is to do so.

`SymbolType` is required, while `SymbolMode` isn't.

Example symbol to keep:

```xml
<ItemGroup>
    <ReferenceNativeSymbol Include="MyClass" SymbolType="ObjectiveCClass" />
</ItemGroup>
```

Example symbol to ignore:

```xml
<ItemGroup>
    <ReferenceNativeSymbol Include="MyClass" SymbolType="ObjectiveCClass" SymbolMode="Ignore" />
</ItemGroup>
```

### SkipCodesignItems

An item group that specifies files or directories in the app bundle that should not be signed.

The purpose is to exclude from signing files and directories that are copied
manually (for instance through custom MSBuild targets in the project file) to
the app bundle, and which are already signed.

The path to include is the path to the file or directory relative to the root
of the app bundle.

Example:

```xml
<ItemGroup>
    <SkipCodesignItems Include="Contents/SharedSupport/mysignedlibrary.dylib" />
</ItemGroup>
```

Applicable to all platforms.

## SwiftSource

The item group `SwiftSource` contains Swift source files that are compiled
(with `swiftc`) and linked into the app's native executable.

```xml
<ItemGroup>
    <SwiftSource Include="MyCode.swift" />
</ItemGroup>
```

C# code can call Swift code exported with `@_cdecl` using `[DllImport ("__Internal")]`.

The Swift files are compiled with Swift 5 language mode.

The following metadata is supported:

* `ModuleName`: the name of the Swift module the file is compiled into. All
  files with the same module name are compiled together, into the same module.
  Default: the [AssemblyName](/dotnet/core/project-sdk/msbuild-props) with any
  characters that aren't valid in a Swift identifier replaced by underscores.
* `BridgingHeader`: the path to an Objective-C header file to import into the
  Swift module (this is passed as `-import-objc-header` to `swiftc`). This
  makes it possible for Swift code to use Objective-C classes, including classes
  implemented in C# (and exported to Objective-C using the `[Register]` attribute).
* `AdditionalArguments`: any additional arguments to pass to `swiftc` when
  compiling the Swift module.

All the files in a Swift module must have the same `BridgingHeader` and
`AdditionalArguments` values.

When building remotely from Windows, only the bridging header itself is copied
to the Mac, not any other headers it includes.

Example:

```xml
<ItemGroup>
    <SwiftSource Include="Swift/*.swift" ModuleName="MySwiftCode" BridgingHeader="Swift/BridgingHeader.h" AdditionalArguments="-D MY_DEFINE" />
</ItemGroup>
```

> [!NOTE]
> Referencing an Objective-C class implemented in C# from Swift requires the
> class to exist when the native executable is linked, which means a static
> registrar must be used (`static`, `managed-static` or `trimmable-static`).

The app's native executable already has a `main` function (which initializes
.NET), so a Swift `@main` entry point doesn't replace it. However, an app
extension calls `NSExtensionMain` once .NET has been initialized, and for
[ExtensionKit](https://developer.apple.com/documentation/extensionkit)
extensions `NSExtensionMain` calls the Swift `@main` entry point. This means an
ExtensionKit extension can be started by adding a Swift file like this to the
`SwiftSource` item group:

```swift
import ExtensionFoundation

@main
struct MyExtension: AppExtension {
    // ...
}
```

FSKit extensions (where `EXAppExtensionAttributes/EXExtensionPointIdentifier`
in the Info.plist is `com.apple.fskit.fsmodule`) don't need any Swift code: the
build finds the class that subclasses `FSUnaryFileSystem`, and generates the
Swift code needed to start the extension.

Applicable to all platforms.

## UnmanagedEntryPointsAssembly

For NativeAOT builds, `UnmanagedEntryPointsAssembly` specifies assemblies whose
methods with `[UnmanagedCallersOnly (EntryPoint = "...")]` are exported to native
code. Use assembly names without a file extension:

```xml
<ItemGroup>
    <UnmanagedEntryPointsAssembly Include="MyLibrary" />
</ItemGroup>
```

User assemblies, the platform assembly, and assemblies containing generated
registrar callbacks are included automatically. Unrelated SDK/framework assemblies
are not scanned automatically; add them explicitly if their named entry points
are needed. Methods without an `EntryPoint` name do not require this item.

## XcodeProject

`<XcodeProject>` can be used to build and consume the outputs
of Xcode framework projects created in Xcode or elsewehere.

Building these items from Windows requires a connection to a Mac. For iOS binding
projects built using Pair to Mac, the Xcode project sources are copied to the
Mac and built there. The Mac zips the resulting XCFrameworks, and the
`.xcframework.zip` files are copied back to Windows to create the binding
resource packages. Apps use the XCFrameworks on the Mac directly, so nothing
is zipped or copied back to Windows.

The `Include` metadata should point to the path of the XCODEPROJ file to be built.

```xml
<ItemGroup>
  <XcodeProject Include="path/to/MyProject.xcodeproj" SchemeName="MyLibrary" />
</ItemGroup>
```

The following MSBuild metadata are supported:

- `%(SchemeName)`: The name of the build scheme or target that should be used to build the project.

- `%(Configuration)`: The name of the configuration to use to build the project.
    The default value is `Release`.

- `%(CreateNativeReference)`: Output XCFRAMEWORK files will be added as a `@(NativeReference)` to the project.
    This includes frameworks installed in the Xcode archive as dependencies of the selected scheme.
    Metadata supported by `@(NativeReference)` like `%(Kind)`, `%(Frameworks)`, or `%(SmartLink)` will be forwarded if set.
    The default value is `true`.

- `%(OutputPath)`: Can be set to override the XCARCHIVE and XCFRAMEWORK output path of the Xcode project.
    The default value is `$(IntermediateOutputPath)xcode/{SchemeName}-{Hash}`.

This build action was introduced in .NET 9.
