// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.Build.Framework;

using Xamarin.Localization.MSBuild;

namespace Xamarin.MacDev.Tasks {
	// Compares the current build inputs with the ones saved by the previous build, which the
	// _ResetBuildIfInputsChanged target writes as one 'Name=Value' line per input.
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
			// inputs file is missing if those builds didn't save their inputs: for instance if they used an earlier SDK,
			// set ResetBuildOnInputChange=false, or ran on Windows without a connection to a Mac.
			if (!File.Exists (buildInputsFile)) {
				Log.LogMessage (MessageImportance.High, MSBStrings.M7297); // Deleting the app's previous build output, because there's no record of the build inputs the previous build used.
				BuildInputsChanged = true;
				return true;
			}

			// The order of the inputs doesn't matter, so compare them by name.
			var previous = ParseInputs (File.ReadAllText (buildInputsFile));
			var current = ParseInputs (string.Concat (BuildInputs.Select (v => $"{v.ItemSpec}={v.GetMetadata ("Value")}\n")));
			var changes = previous.Keys
				.Union (current.Keys)
				.OrderBy (name => name, StringComparer.Ordinal)
				.Where (name => GetValue (previous, name) != GetValue (current, name))
				.Select (name => $"{name} ('{GetValue (previous, name)}' -> '{GetValue (current, name)}')")
				.ToArray ();
			if (changes.Length == 0)
				return true;

			Log.LogMessage (MessageImportance.High, MSBStrings.M7296, string.Join (", ", changes)); // Deleting the app's previous build output, because these build inputs changed since the previous build: {0}
			BuildInputsChanged = true;
			return true;
		}

		// Each input is a 'Name=Value' line. A value can span several lines, so a line without '=' belongs to the input before it.
		static Dictionary<string, string> ParseInputs (string contents)
		{
			var rv = new Dictionary<string, string> (StringComparer.Ordinal);
			string? name = null;
			foreach (var line in contents.Replace ("\r\n", "\n").Split (new [] { '\n' }, StringSplitOptions.RemoveEmptyEntries)) {
				var separator = line.IndexOf ('=');
				if (separator > 0) {
					name = line.Substring (0, separator);
					rv [name] = line.Substring (separator + 1);
				} else if (name is not null) {
					rv [name] += "\n" + line;
				}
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
