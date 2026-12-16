// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.Build.Framework;

using Xamarin.Localization.MSBuild;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	// Merges privacy manifests (PrivacyInfo.xcprivacy): the required reasons for the accessed APIs are combined,
	// while for all other keys the first manifest that has the key wins.
	public class MergePrivacyManifests : XamarinTask {
		const string AccessedApiTypesKey = "NSPrivacyAccessedAPITypes";
		const string AccessedApiTypeKey = "NSPrivacyAccessedAPIType";
		const string AccessedApiTypeReasonsKey = "NSPrivacyAccessedAPITypeReasons";

		// The privacy manifests to merge. Files that don't exist are ignored.
		[Required]
		public ITaskItem [] Manifests { get; set; } = [];

		[Required]
		public string OutputManifest { get; set; } = "";

		public override bool Execute ()
		{
			var result = new PDictionary ();
			var accessedApiTypes = new PArray ();

			foreach (var item in Manifests) {
				if (!File.Exists (item.ItemSpec))
					continue;

				PDictionary manifest;
				try {
					manifest = PDictionary.OpenFile (item.ItemSpec);
				} catch (Exception e) {
					Log.LogError (7292, item.ItemSpec, MSBStrings.E7292 /* Could not load the privacy manifest '{0}': {1} */, item.ItemSpec, e.Message);
					return false;
				}

				foreach (var kvp in manifest) {
					if (kvp.Key == AccessedApiTypesKey) {
						if (kvp.Value is PArray array)
							MergeAccessedApiTypes (accessedApiTypes, array);
					} else if (!result.ContainsKey (kvp.Key)) {
						result.Add (kvp.Key, kvp.Value.Clone ());
					}
				}
			}

			result [AccessedApiTypesKey] = accessedApiTypes;

			Directory.CreateDirectory (Path.GetDirectoryName (Path.GetFullPath (OutputManifest))!);
			// Only write the file if it changed, so that the framework isn't modified on every build.
			var contents = result.ToXml ();
			if (!File.Exists (OutputManifest) || File.ReadAllText (OutputManifest) != contents)
				File.WriteAllText (OutputManifest, contents);

			return !Log.HasLoggedErrors;
		}

		static void MergeAccessedApiTypes (PArray result, PArray input)
		{
			foreach (var entry in input.OfType<PDictionary> ()) {
				if (!entry.TryGetValue<PString> (AccessedApiTypeKey, out var apiType)) {
					result.Add (entry.Clone ());
					continue;
				}

				var existing = result.OfType<PDictionary> ().FirstOrDefault (v => v.TryGetValue<PString> (AccessedApiTypeKey, out var t) && t.Value == apiType.Value);
				if (existing is null) {
					result.Add (entry.Clone ());
					continue;
				}

				if (!entry.TryGetValue<PArray> (AccessedApiTypeReasonsKey, out var reasons))
					continue;
				if (!existing.TryGetValue<PArray> (AccessedApiTypeReasonsKey, out var existingReasons)) {
					existingReasons = new PArray ();
					existing [AccessedApiTypeReasonsKey] = existingReasons;
				}
				foreach (var reason in reasons.OfType<PString> ()) {
					if (!existingReasons.OfType<PString> ().Any (v => v.Value == reason.Value))
						existingReasons.Add (new PString (reason.Value));
				}
			}
		}
	}
}
