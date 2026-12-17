// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.Build.Framework;

using Xamarin.Localization.MSBuild;

namespace Xamarin.MacDev.Tasks {
	// Compares the current build inputs with the ones saved by the last successful build,
	// which the _SaveBuildInputs target writes as one 'Name=Value' line per input.
	[MSBuildMultiThreadableTask]
	public class CompareBuildInputs : XamarinTask {
		// The item spec is the name of the input, and the 'Value' metadata is its value.
		[Required]
		public ITaskItem [] BuildInputs { get; set; } = [];

		[Required]
		public string BuildInputsFile { get; set; } = "";

		[Output]
		public bool BuildInputsChanged { get; set; }

		public override bool Execute ()
		{
			var buildInputsFile = GetFullPath (BuildInputsFile);
			// The targets only run this task when there's a record of what the previous builds created, but the saved
			// inputs file can still be missing:
			// * The previous build failed or was cancelled after a reset, because the reset deletes the file first.
			// * No build has saved its inputs yet, for instance because the first build failed, or because the previous
			//   builds used an earlier SDK or set ResetBuildOnInputChange=false.
			if (!File.Exists (buildInputsFile)) {
				Log.LogMessage (MessageImportance.High, MSBStrings.M7297); // Deleting the app's previous build output, because there's no record of the build inputs of the last successful build.
				BuildInputsChanged = true;
				return true;
			}

			// The order of the inputs doesn't matter, so sort the lines before comparing them. Compare the lines, not the
			// parsed values, so that a change on any line of a multi-line value is noticed.
			var previous = GetSortedLines (File.ReadAllText (buildInputsFile));
			var current = GetSortedLines (string.Concat (BuildInputs.Select (v => $"{v.ItemSpec}={v.GetMetadata ("Value")}\n")));
			if (previous.SequenceEqual (current))
				return true;

			var previousValues = ParseLines (previous);
			var currentValues = ParseLines (current);
			var changes = previousValues.Keys
				.Union (currentValues.Keys)
				.OrderBy (name => name, StringComparer.Ordinal)
				.Where (name => GetValue (previousValues, name) != GetValue (currentValues, name))
				.Select (name => $"{name} ('{GetValue (previousValues, name)}' -> '{GetValue (currentValues, name)}')");
			Log.LogMessage (MessageImportance.High, MSBStrings.M7296, string.Join (", ", changes)); // Deleting the app's previous build output, because these build inputs changed since the last successful build: {0}
			BuildInputsChanged = true;
			return true;
		}

		static string [] GetSortedLines (string contents)
		{
			return contents
				.Replace ("\r\n", "\n")
				.Split (new [] { '\n' }, StringSplitOptions.RemoveEmptyEntries)
				.OrderBy (line => line, StringComparer.Ordinal)
				.ToArray ();
		}

		static Dictionary<string, string> ParseLines (IEnumerable<string> lines)
		{
			var rv = new Dictionary<string, string> (StringComparer.Ordinal);
			foreach (var line in lines) {
				var separator = line.IndexOf ('=');
				if (separator > 0)
					rv [line.Substring (0, separator)] = line.Substring (separator + 1);
			}
			return rv;
		}

		// Returns null for a missing input, so that an added or removed input is listed even if its value is empty.
		static string? GetValue (Dictionary<string, string> values, string name)
		{
			return values.TryGetValue (name, out var value) ? value : null;
		}
	}
}
