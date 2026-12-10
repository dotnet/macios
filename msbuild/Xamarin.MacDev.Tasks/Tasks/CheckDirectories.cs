// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using Xamarin.Messaging.Build.Client;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	public class CheckDirectories : XamarinTask, ITaskCallback, ICancelableTask {
		[Required]
		public ITaskItem [] Directories { get; set; } = [];

		[Output]
		public ITaskItem [] InvalidDirectories { get; set; } = [];

		public override bool Execute ()
		{
			if (ShouldExecuteRemotely ()) {
				return ExecuteRemotely (out var _, (taskRunner) => {
					taskRunner.FixReferencedItems (this, Directories);
				});
			}

			InvalidDirectories = Directories
				.Where (directory => !Directory.Exists (directory.ItemSpec) ||
					(!string.IsNullOrEmpty (directory.GetMetadata ("ExpectedFile")) && !File.Exists (directory.GetMetadata ("ExpectedFile").Replace ('\\', Path.DirectorySeparatorChar))))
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
