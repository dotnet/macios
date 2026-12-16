using System;
using System.Collections.Generic;
using System.IO;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using Xamarin.Localization.MSBuild;
using Xamarin.Utils;

namespace Xamarin.MacDev.Tasks {
	public class LinkerOptions {
		public List<string> Arguments { get; private set; }
		public HashSet<string> WeakFrameworks { get; private set; }
		public HashSet<string> Frameworks { get; private set; }
		public bool Cxx { get; set; }
		public bool DeadStrip { get; private set; } = true;

		public LinkerOptions ()
		{
			Arguments = new List<string> ();
			WeakFrameworks = new HashSet<string> ();
			Frameworks = new HashSet<string> ();
		}

		public void BuildNativeReferenceFlags (TaskLoggingHelper Log, ITaskItem [] NativeReferences)
		{
			if (NativeReferences is null)
				return;

			var libraryPaths = new HashSet<string> ();
			foreach (var item in NativeReferences) {
				var value = item.GetMetadata ("Kind");
				NativeReferenceKind kind;
				bool boolean;

				if (string.IsNullOrEmpty (value) || !Enum.TryParse (value, out kind)) {
					Log.LogWarning (51, null, MSBStrings.W0051, item.ItemSpec); // Unknown native reference type for '{0}'.
					continue;
				}

				if (kind == NativeReferenceKind.Static) {
					value = item.GetMetadata ("ForceLoad");

					if (!string.IsNullOrEmpty (value) && bool.TryParse (value, out boolean) && boolean) {
						Arguments.Add ("-force_load");
					}

					Arguments.Add (item.ItemSpec);

					value = item.GetMetadata ("IsCxx");

					if (!string.IsNullOrEmpty (value) && bool.TryParse (value, out boolean) && boolean)
						Cxx = true;
				} else if (kind == NativeReferenceKind.Framework) {
					var path = item.ItemSpec;
					// in case the full path to the library is given (msbuild)
					if (!path.EndsWith (".framework", StringComparison.OrdinalIgnoreCase))
						path = Path.GetDirectoryName (path)!;
					if (string.IsNullOrEmpty (path) || !path.EndsWith (".framework", StringComparison.OrdinalIgnoreCase)) {
						Log.LogError (7204, null, MSBStrings.E7204, item.ItemSpec); // The native framework reference '{0}' must be a path to a .framework directory or its library. To link a system framework, use LinkerArgument items instead: '-framework' followed by the framework name.
						continue;
					}
					Frameworks.Add (path);
				} else if (kind == NativeReferenceKind.Dynamic) {
					var path = item.ItemSpec;
					var directory = Path.GetDirectoryName (path);
					var lib = Path.GetFileName (path);
					if (lib.StartsWith ("lib", StringComparison.Ordinal)) {
						if (!string.IsNullOrEmpty (directory) && !libraryPaths.Contains (directory)) {
							Arguments.Add ("-L" + directory);
							libraryPaths.Add (directory);
						}
						// remove extension + "lib" prefix
						if (lib.EndsWith (".dylib", StringComparison.OrdinalIgnoreCase))
							lib = Path.GetFileNameWithoutExtension (lib);
						Arguments.Add ("-l" + lib.Substring (3));
					} else {
						Arguments.Add (path);
					}
				} else {
					Log.LogWarning (52, null, MSBStrings.W0052, item.ItemSpec); // Dynamic native references are not supported: '{0}'
					continue;
				}

				value = item.GetMetadata ("SmartLink");
				if (bool.TryParse (value, out boolean) && !boolean)
					DeadStrip = false;

				value = item.GetMetadata ("NeedsGccExceptionHandling");
				if (!string.IsNullOrEmpty (value) && bool.TryParse (value, out boolean) && boolean) {
					if (!Arguments.Contains ("-lgcc_eh"))
						Arguments.Add ("-lgcc_eh");
				}

				value = item.GetMetadata ("WeakFrameworks");
				if (!string.IsNullOrEmpty (value)) {
					foreach (var framework in value.Split (' ', '\t'))
						WeakFrameworks.Add (framework);
				}

				value = item.GetMetadata ("Frameworks");
				if (!string.IsNullOrEmpty (value)) {
					foreach (var framework in value.Split (' ', '\t'))
						Frameworks.Add (framework);
				}

				// Note: these get merged into gccArgs by our caller
				value = item.GetMetadata ("LinkerFlags");
				if (!string.IsNullOrEmpty (value)) {
					var linkerFlags = StringUtils.ParseArguments (value);

					foreach (var flag in linkerFlags)
						Arguments.Add (flag);
				}
			}
		}
	}
}
