# File layout

## Microsoft.NET.Sdk._platform_

* WorkloadManifest.json: workload manifest that describes the different
  workloads for _platform_.
* WorkloadManifest.targets: imports Microsoft._platform_.Sdk if we're building
  for _platform_ (based on `TargetPlatformIdentifier`).

### Documentation

* [.NET Optional SDK
  Workloads](https://github.com/dotnet/designs/blob/main/accepted/2020/workloads/workloads.md)
* [Workload
  resolvers](https://github.com/dotnet/designs/blob/main/accepted/2020/workloads/workload-resolvers.md)
* [Workload manifests](https://github.com/dotnet/designs/pull/120)

## Microsoft._platform_.Sdk

These files are imported into every project that references Microsoft.NET.Sdk:

Files are imported in the following order:

1. Sdk/AutoImport.props: automatically imported into _every build_ that
   references Microsoft.NET.Sdk. It has strict restrictions on what it can do,
   to make sure it doesn't break builds for other SDKs. It imports
   Microsoft._platform_.Sdk.DefaultItems.props, where the default inclusion
   itemgroups are defined.

2. The user's `.csproj`.

3. Some early parts of `Microsoft.NET.Sdk` / `Sdk.targets`.

4. WorkloadManifest.targets:

    * Sdk/Sdk.props: imported by WorkloadManifest.targets
    * targets/Microsoft._platform_.Sdk.SupportedTargetPlatforms.props: lists which
      versions of _platform_ are supported
    * targets/Xamarin.Shared.Sdk.TargetFrameworkInference.props: some TargetFramework
      logic.
    * targets/Microsoft._platform_.Sdk.Versions.props: declares various properties related to
      version information.
    * targets/Xamarin.Shared.Sdk.props: imports other props files.

    We try to do as little as possible in this stage; only set properties and
    item groups that the rest of `Microsoft.NET.Sdk` requires.

5. The rest of `Microsoft.NET.Sdk` / `Sdk.targets`.

6. `targets/Microsoft._platform_.Sdk.targets`

    * targets/Microsoft._platform_.Sdk.targets: contains logic specific to _platform_.
    * targets/Xamarin.Shared.Sdk.DefaultItems.targets: contains logic to enable the
      default behavior we want.
    * targets/Xamarin.Shared.Sdk.Publish.targets: contains logic to publish the
      app bundle.
    * targets/Xamarin.Shared.Sdk.targets: all of the build logic shared between all
      platforms.

## Microsoft._platform_.Ref

Contains reference assemblies.

## Microsoft._platform_.Runtime.[runtimeIdentifier]

Contains implementation assemblies and native bits.

## Microsoft._platform.Templates

Contains project & item templates for each platform.

## .NET 12 NuGet packages

Starting with .NET 12, projects reference `Microsoft.iOS`, `Microsoft.tvOS`,
`Microsoft.MacCatalyst`, or `Microsoft.macOS` with `PackageReference`.
These packages contain only dependency groups for the supported target frameworks.
For example, `Microsoft.iOS` depends on:

* `Microsoft.iOS.net12.0`: SDK build logic, tools, and analyzers.
* `Microsoft.iOS.net12.0.Ref.27.2`: reference and managed implementation assemblies
  under `ref/net12.0-ios27.2` and `lib/net12.0-ios27.2`.
* `Microsoft.iOS.net12.0.Runtime.<rid>.27.2`: native libraries and headers under
  `runtimes/<rid>/native`.
* `Microsoft.iOS.net12.0.Windows`: Windows build tasks and remoting targets.
* `Microsoft.Tools.Mlaunch`: the existing device and simulator launcher package.

The other platforms use the same layout, without the Windows package. Only iOS
and tvOS depend on mlaunch. Build logic is imported through `buildTransitive`.
The runtime package targets select the exact runtime identifier, so device and
simulator native libraries are not mixed by NuGet's RID fallback.

`Microsoft.Tools.Mlaunch` currently comes from the public `dotnet-eng` feed.
It must also be published to nuget.org before iOS and tvOS packages can be
consumed with only nuget.org configured. The transitional workload includes a
copy in `library-packs` for offline restore.
The shared `Microsoft.NET.Sdk.Apple` manifest declares this pack once; the iOS
and tvOS manifests depend on it.
The installer bundles include the library-pack feed and shared manifest, and
the shared manifest is also listed in VS insertion and workload rollback files.

`make -C dotnet platform-packages` packages the existing `_build` staging
directories and writes the new packages to `_build/nupkgs`. The existing workload
packs and installers are still produced. .NET 11 continues to use workload SDK
imports. For .NET 12, the transitional workload installs the new packages as
library packs and supplies defaults needed during restore, when package build
imports are unavailable.

After editing build targets, run `make -C dotnet`. This also refreshes the local
SDK's `library-packs` feed and removes extracted copies of these package versions
from the repository's NuGet cache.

Fully workload-free restore also requires the separate dotnet/sdk changes that
infer the target platform package and version and skip workload checks. Those
changes are not implemented in this repository.

Windows remoting uses the Mac's NuGet cache rather than its workload pack
directory. The packages must also be restored on the Mac. The cache defaults to
`/Users/$(ServerUser)/.nuget/packages/`; set `_NuGetPackageRootRemoteDirectory`
when the Mac uses another location.
