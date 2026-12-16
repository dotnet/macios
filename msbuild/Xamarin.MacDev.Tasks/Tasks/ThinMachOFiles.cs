// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.Build.Framework;

using Xamarin.Localization.MSBuild;
using Xamarin.Messaging.Build.Client;
using Xamarin.Utils;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	// Removes every architecture that isn't in TargetArchitectures from the Mach-O files in the given directories.
	//
	// The directories are copied with 'ditto --arch', which is supposed to do this already, but the result isn't
	// guaranteed: ditto on macOS 27.0 ignores '--arch' and copies universal binaries unchanged. An embedded
	// framework with extra slices is rejected by App Store validation (ITMS-90087), so make sure here.
	public class ThinMachOFiles : XamarinTask, ITaskCallback {
		#region Inputs

		[Required]
		public ITaskItem [] Directories { get; set; } = [];

		// A comma-separated list of architectures, in the format of the 'TargetArchitectures' property.
		[Required]
		public string TargetArchitectures { get; set; } = "";

		#endregion

		public override bool Execute ()
		{
			if (ShouldExecuteRemotely ())
				return ExecuteRemotely ();

			var targetArchitectures = ParseArchitectures (TargetArchitectures);
			if (targetArchitectures.Count == 0)
				return true;

			foreach (var directory in Directories) {
				var path = Path.GetFullPath (directory.ItemSpec);
				if (!Directory.Exists (path))
					continue;
				ThinDirectory (path, targetArchitectures);
			}

			return !Log.HasLoggedErrors;
		}

		static HashSet<Abi> ParseArchitectures (string value)
		{
			var rv = new HashSet<Abi> ();
			foreach (var arch in value.Split (new char [] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)) {
				if (Enum.TryParse<Abi> (arch.Trim (), true, out var abi))
					rv.Add (abi & Abi.ArchMask);
			}
			rv.Remove (Abi.None);
			return rv;
		}

		void ThinDirectory (string directory, HashSet<Abi> targetArchitectures)
		{
			foreach (var file in Directory.GetFiles (directory)) {
				if (PathUtils.IsSymlink (file))
					continue;
				ThinFile (file, targetArchitectures);
			}

			foreach (var subdirectory in Directory.GetDirectories (directory)) {
				// Versioned frameworks link 'Versions/Current' to the real version directory, don't process it twice.
				if (PathUtils.IsSymlink (subdirectory))
					continue;
				ThinDirectory (subdirectory, targetArchitectures);
			}
		}

		void ThinFile (string file, HashSet<Abi> targetArchitectures)
		{
			if (!MachO.IsMachOFile (file))
				return;

			var architectures = MachO.GetArchitectures (this, file).Select (v => v & Abi.ArchMask).Distinct ().ToList ();
			var keep = architectures.Where (targetArchitectures.Contains).ToList ();
			// Nothing to remove, or nothing would be left: either way there's nothing we can do.
			if (keep.Count == 0 || keep.Count == architectures.Count)
				return;

			var remove = architectures.Where (v => !targetArchitectures.Contains (v));
			Log.LogMessage (MessageImportance.Normal, MSBStrings.M7300, file, string.Join (", ", remove.Select (v => v.AsArchString ())), string.Join (", ", keep.Select (v => v.AsArchString ())));

			var args = new List<string> ();
			args.Add ("lipo");
			args.Add (file);
			if (keep.Count == 1) {
				args.Add ("-thin");
				args.Add (keep [0].AsArchString ());
			} else {
				foreach (var arch in keep) {
					args.Add ("-extract");
					args.Add (arch.AsArchString ());
				}
			}
			args.Add ("-output");
			args.Add (file);
			ExecuteAsync ("xcrun", args).Wait ();
		}

		public IEnumerable<ITaskItem> GetAdditionalItemsToBeCopied () => [];

		public bool ShouldCopyToBuildServer (ITaskItem item) => false;

		public bool ShouldCreateOutputFile (ITaskItem item) => false;
	}
}
