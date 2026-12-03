// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

using Microsoft.Build.Framework;

#nullable enable

// All file system access in this file uses absolute paths (from XamarinTask.GetFullPath or the 'FullPath' metadata),
// but the analyzer doesn't know that XamarinTask.GetFullPath returns an absolute path.
#pragma warning disable MSBuildTask0003

namespace Xamarin.MacDev.Tasks {
	// This task merges the 'runtimeOptions.configProperties' from a '*.runtimeconfig.dev.json' file on top of
	// the ones from the main '*.runtimeconfig.json' file, writing the merged result to an output file.
	//
	// We do this because we hand the runtime configuration directly to the runtime (bypassing hostfxr), and
	// hostfxr is what would normally merge the dev file (which contains Debug-only switches such as Hot Reload)
	// into the main runtime configuration. The dev values win, matching hostfxr's behavior.
	[MSBuildMultiThreadableTask]
	public class MergeRuntimeConfigFiles : XamarinTask {
		[Required]
		public string RuntimeConfigFile { get; set; } = "";

		public string? RuntimeConfigDevFile { get; set; }

		[Required]
		public string OutputFile { get; set; } = "";

		JsonNode? TryParse (string path)
		{
			try {
				var documentOptions = new JsonDocumentOptions {
					AllowTrailingCommas = true,
					CommentHandling = JsonCommentHandling.Skip,
				};
				using var stream = File.OpenRead (GetFullPath (path));
				return JsonNode.Parse (stream, documentOptions: documentOptions);
			} catch (Exception e) {
				Log.LogError (MSBStrings.E7186 /* Could not read the runtime configuration file '{0}': {1} */, path, e.Message);
				return null;
			}
		}

		public override bool Execute ()
		{
			if (TryParse (RuntimeConfigFile) is not JsonObject mainObject) {
				if (!Log.HasLoggedErrors)
					Log.LogError (MSBStrings.E7188 /* The runtime configuration file '{0}' is not a valid JSON object. */, RuntimeConfigFile);
				return false;
			}

			var devFile = RuntimeConfigDevFile;
			if (devFile is not null && devFile.Length > 0 && File.Exists (GetFullPath (devFile))) {
				var devNode = TryParse (devFile);
				if (devNode is null)
					return false; // TryParse already logged an error.
				var devConfigProperties = (devNode as JsonObject)? ["runtimeOptions"]? ["configProperties"] as JsonObject;
				if (devConfigProperties is not null && devConfigProperties.Count > 0) {
					var runtimeOptions = mainObject ["runtimeOptions"] as JsonObject;
					if (runtimeOptions is null) {
						runtimeOptions = new JsonObject ();
						mainObject ["runtimeOptions"] = runtimeOptions;
					}

					var configProperties = runtimeOptions ["configProperties"] as JsonObject;
					if (configProperties is null) {
						configProperties = new JsonObject ();
						runtimeOptions ["configProperties"] = configProperties;
					}

					foreach (var property in devConfigProperties)
						configProperties [property.Key] = property.Value?.DeepClone ();
				}
			}

			var outputFile = GetFullPath (OutputFile);
			var outputDirectory = Path.GetDirectoryName (outputFile);
			if (outputDirectory is not null && outputDirectory.Length > 0)
				Directory.CreateDirectory (outputDirectory);

			using (var stream = File.Create (outputFile))
			using (var writer = new Utf8JsonWriter (stream, new JsonWriterOptions { Indented = true }))
				mainObject.WriteTo (writer);

			return !Log.HasLoggedErrors;
		}
	}
}
