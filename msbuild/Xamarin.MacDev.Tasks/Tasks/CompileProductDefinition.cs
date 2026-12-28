using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using Xamarin.MacDev;
using Xamarin.Localization.MSBuild;
using Xamarin.Utils;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	[MSBuildMultiThreadableTask]
	public class CompileProductDefinition : XamarinTask {
		#region Inputs

		public string ProductDefinition { get; set; } = "";

		[Required]
		public string OutputDirectory { get; set; } = "";

		[Required]
		public string TargetArchitectures { get; set; } = "";

		[Required]
		public string AppManifest { get; set; } = "";
		#endregion

		#region Outputs

		[Output]
		public ITaskItem? CompiledProductDefinition { get; set; }

		#endregion

		protected TargetArchitecture architectures;

		public override bool Execute ()
		{
			PDictionary plist;

			if (File.Exists (GetFullPath (ProductDefinition))) {
				if (!TryOpenPList (ProductDefinition, out var openedPlist))
					return false;
				plist = openedPlist;
			} else {
				plist = new PDictionary ();
			}

			if (!string.IsNullOrEmpty (TargetArchitectures) && !Enum.TryParse (TargetArchitectures, out architectures)) {
				LogProductDefinitionError (12, MSBStrings.E0012, TargetArchitectures); // Could not parse TargetArchitectures '{0}'
				return false;
			}

			// productbuild can do a guess of the targeted architectures if not provided, but the guess
			// is very simple : on Catalina and lower, it will suppose it's x86_64 (even with an arm64 slice).
			HashSet<string> archStrings = new HashSet<string> (architectures.ToArray ().Select (a => a.ToNativeArchitecture ()));
			if (plist.TryGetValue<PArray> (ProductDefinitionKeys.Architectures, out var archArray)) {
				var existingArchs = archArray.ToStringArray ();
				if (!archStrings.SetEquals (existingArchs)) {
					LogProductDefinitionWarning (7072, MSBStrings.E7072, string.Join (", ", existingArchs), string.Join (", ", archStrings)); // Package product requirement file contains architectures ({0}) which mismatches with target architectures ({1})
				}
			}

			if (archArray is null) {
				archArray = new PArray ();
				foreach (var arch in archStrings) {
					archArray.Add (new PString (arch));
				}
			}
			plist [ProductDefinitionKeys.Architectures] = archArray;

			if (!plist.TryGetValue<PArray> (ProductDefinitionKeys.MinimumSystemVersion, out var osVersionArray)) {
				var minOSVersion = GetMinimumOSVersion ();
				if (minOSVersion is not null) {
					osVersionArray = new PArray ();
					osVersionArray.Add (new PString (minOSVersion));
				}
			}
			if (osVersionArray is not null)
				plist [ProductDefinitionKeys.MinimumSystemVersion] = osVersionArray;

			CompiledProductDefinition = new TaskItem (Path.Combine (OutputDirectory, "Product.plist"));
			if (!File.Exists (GetFullPath (CompiledProductDefinition.ItemSpec)) ||
				!File.ReadAllBytes (GetFullPath (CompiledProductDefinition.ItemSpec)).SequenceEqual (plist.ToByteArray (false)))
				plist.Save (GetFullPath (CompiledProductDefinition.ItemSpec), true, false);

			return !Log.HasLoggedErrors;
		}

		private string? GetMinimumOSVersion ()
		{
			if (!TryOpenPList (AppManifest, out var plist))
				return null;

			return plist.GetMinimumSystemVersion ();
		}

		protected void LogProductDefinitionError (int code, string format, params object [] args)
		{
			// Log an error linking to the Product.plist file
			Log.LogError (code, ProductDefinition, format, args);
		}

		protected void LogProductDefinitionWarning (int code, string format, params object [] args)
		{
			// Log a warning linking to the Product.plist file
			Log.LogWarning (code, ProductDefinition, format, args);
		}
	}

	public static class ProductDefinitionKeys {
		public const string Architectures = "arch";
		public const string MinimumSystemVersion = "os";
	}
}
