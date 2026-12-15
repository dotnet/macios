using System.Collections.Generic;

using Xamarin.Bundler;
using Xamarin.Utils;

#nullable enable

namespace Xamarin.Linker {
	// The static registrar may need access to information that has been linked away,
	// in particular types and interfaces, so we need to store those somewhere
	// so that the static registrar can access them.
	public class ComputeNativeBuildFlagsStep : ConfigurationAwareStep {
		protected override string Name { get; } = "Compute Native Build Flags";
		protected override int ErrorCode { get; } = 2340;

		protected override void TryEndProcess ()
		{
			base.TryEndProcess ();

			if (Configuration.Application.XamarinRuntime == XamarinRuntime.MonoVM && Configuration.Platform is ApplePlatform.iOS or ApplePlatform.MacCatalyst) {
				Configuration.WriteOutputForMSBuild ("_LinkerFrameworks", [
					new MSBuildItem ("GSS", new Dictionary<string, string> { { "IsWeak", "false" } }),
				]);
			}

			// Tell MSBuild about any additional linker flags we found
			var linkerFlags = new List<MSBuildItem> ();
			foreach (var asm in Configuration.Application.Assemblies) {
				if (asm.LinkerFlags is null)
					continue;
				foreach (var arg in asm.LinkerFlags) {
					var item = new MSBuildItem (
						arg,
						new Dictionary<string, string> {
							{ "Assembly", asm.Identity }
						}
					);
					linkerFlags.Add (item);
				}
			}
			Configuration.WriteOutputForMSBuild ("_AssemblyLinkerFlags", linkerFlags);

			if (Configuration.Application.CustomLinkFlags?.Count > 0)
				Configuration.Application.DeadStrip = false;

			var mainLinkerFlags = new List<MSBuildItem> ();
			if (Configuration.Application.DeadStrip) {
				mainLinkerFlags.Add (new MSBuildItem ("-dead_strip"));
			}
			Configuration.WriteOutputForMSBuild ("_AssemblyLinkerFlags", mainLinkerFlags);

		}
	}
}
