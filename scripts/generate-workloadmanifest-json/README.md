# generate-workloadmanifest-json

This script generates the `WorkloadManifest.json` file, which is a file that describes what's in a workload.

The generated manifest references the shared `Microsoft.NET.Runtime.MonoTargets.Sdk` packs directly for supported .NET versions before .NET 12. The .NET 11 runtime workload manifest imports this SDK for Apple projects without checking `UseMonoRuntime`, so CoreCLR projects also need the pack for those imports to succeed. Installing it does not select Mono as the runtime. Extending the runtime workloads instead would inherit their host-platform restrictions and prevent installation on Linux.

The mobile workloads also reference the AOT cross-compiler packs because the runtime workload targets still import their SDKs on macOS, including for CoreCLR. Host-specific aliases omit these packs on unsupported hosts without preventing workload installation.

`Make.config` provides the compiler SDK RIDs to the generator. The list includes every RID whose compiler SDK the runtime workload targets import, even when the local build excludes devices, simulators, or x64.

For frameworks older than .NET 11, the mobile workloads additionally reference the Mono runtime and AOT task packs required by those frameworks. .NET 11 and later do not install those Mono runtime or AOT task packs.

More information about workload manifests can be found here:
https://github.com/dotnet/designs/blob/main/accepted/2020/workloads/workload-manifest.md
