// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using Xamarin.Messaging.Build.Client;
using Xamarin.Utils;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	public class FilterFilesInDirectories : XamarinTask, ITaskCallback, ICancelableTask {
		[Required]
		public ITaskItem [] Directories { get; set; } = [];

		[Required]
		public ITaskItem [] Files { get; set; } = [];

		[Output]
		public ITaskItem [] FilteredFiles { get; set; } = [];

		public override bool Execute ()
		{
			if (ShouldExecuteRemotely ()) {
				return ExecuteRemotely (out var _, (taskRunner) => {
					taskRunner.FixReferencedItems (this, Files);
					taskRunner.FixReferencedItems (this, Directories);
				});
			}

			var frameworkDirectories = Directories
				.Where (directory => string.Equals (directory.GetMetadata ("ReplaceDestinationDirectory"), "true", StringComparison.OrdinalIgnoreCase))
				.Select (directory => directory.GetMetadata ("TargetDirectory"))
				.Where (directory => string.Equals (Path.GetExtension (directory.TrimEnd ('\\', '/')), ".framework", StringComparison.OrdinalIgnoreCase))
				.ToArray ();

			FilteredFiles = Files
				.Where (file => frameworkDirectories.Any (directory => PathUtils.IsPathContained (directory, file.GetMetadata ("DestinationPath"))))
				.ToArray ();

			return !Log.HasLoggedErrors;
		}

		public void Cancel ()
		{
			if (ShouldExecuteRemotely ())
				BuildConnection.CancelAsync (BuildEngine4).Wait ();
		}

		public IEnumerable<ITaskItem> GetAdditionalItemsToBeCopied () => Enumerable.Empty<ITaskItem> ();

		public bool ShouldCopyToBuildServer (ITaskItem item) => false;

		public bool ShouldCreateOutputFile (ITaskItem item) => false;
	}
}
