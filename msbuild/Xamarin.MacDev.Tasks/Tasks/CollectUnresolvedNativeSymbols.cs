// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.Build.Framework;

#nullable enable

// All file system access in this file uses absolute paths (from XamarinTask.GetFullPath or the 'FullPath' metadata),
// but the analyzer doesn't know that XamarinTask.GetFullPath returns an absolute path.
#pragma warning disable MSBuildTask0003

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
				Log.LogError ("StaticLibrary is required.");
				return false;
			}

			var path = StaticLibrary.ItemSpec;
			var fullPath = StaticLibrary.GetMetadata ("FullPath");
			if (!File.Exists (fullPath)) {
				Log.LogError ("Static library not found: {0}", path);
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
