// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.Build.Framework;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	// See docs/code/native-symbols.md and docs/code/class-handles.md for an overview of native symbol handling.
	[MSBuildMultiThreadableTask]
	public class CollectUnresolvedNativeSymbols : XamarinTask {
		public ITaskItem? StaticLibrary { get; set; }

		[Required]
		public string OutputFile { get; set; } = "";

		public override bool Execute ()
		{
			if (StaticLibrary is null) {
				Log.LogError (7242, null, MSBStrings.E7242); // StaticLibrary is required.
				return false;
			}

			var path = StaticLibrary.ItemSpec;
			var fullPath = StaticLibrary.GetMetadata ("FullPath");
			if (!File.Exists (fullPath)) {
				Log.LogError (7243, null, MSBStrings.E7243, path); // Static library not found: {0}
				return false;
			}

			var symbols = Xamarin.StaticLibrary.GetUnresolvedSymbols (fullPath);
			Log.LogMessage (MessageImportance.Low, "Found {0} unresolved symbols in {1}", symbols.Count, path);

			var lines = symbols.OrderBy (s => s).ToArray ();
			var outputFile = GetFullPath (OutputFile);
			if (File.Exists (outputFile)) {
				var existing = File.ReadAllLines (outputFile);
				if (existing.SequenceEqual (lines))
					return !Log.HasLoggedErrors;
			}

			var dir = Path.GetDirectoryName (outputFile);
			if (!string.IsNullOrEmpty (dir))
				Directory.CreateDirectory (dir);
			File.WriteAllLines (outputFile, lines);

			return !Log.HasLoggedErrors;
		}
	}
}
