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
			if (!File.Exists (buildInputsFile)) {
				Log.LogMessage (MessageImportance.High, MSBStrings.M7297); // Deleting the app's previous build output, because there's no record of the build inputs of the last successful build.
				BuildInputsChanged = true;
				return true;
			}

			var previous = File.ReadAllText (buildInputsFile).Replace ("\r\n", "\n");
			var current = string.Concat (BuildInputs.Select (v => $"{v.ItemSpec}={v.GetMetadata ("Value")}\n")).Replace ("\r\n", "\n");
			if (previous == current)
				return true;

			var previousValues = ParseLines (previous);
			var currentValues = ParseLines (current);
			var changes = previousValues.Keys
				.Union (currentValues.Keys)
				.Where (name => GetValue (previousValues, name) != GetValue (currentValues, name))
				.Select (name => $"{name} ('{GetValue (previousValues, name)}' -> '{GetValue (currentValues, name)}')");
			Log.LogMessage (MessageImportance.High, MSBStrings.M7296, string.Join (", ", changes)); // Deleting the app's previous build output, because these build inputs changed since the last successful build: {0}
			BuildInputsChanged = true;
			return true;
		}

		static Dictionary<string, string> ParseLines (string contents)
		{
			var rv = new Dictionary<string, string> (StringComparer.Ordinal);
			foreach (var line in contents.Split (new [] { '\n' }, StringSplitOptions.RemoveEmptyEntries)) {
				var separator = line.IndexOf ('=');
				if (separator > 0)
					rv [line.Substring (0, separator)] = line.Substring (separator + 1);
			}
			return rv;
		}

		static string GetValue (Dictionary<string, string> values, string name)
		{
			return values.TryGetValue (name, out var value) ? value : "";
		}
	}
}
