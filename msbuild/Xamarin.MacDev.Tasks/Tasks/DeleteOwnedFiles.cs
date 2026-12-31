// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Linq;

using Microsoft.Build.Evaluation;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using Xamarin.Messaging.Build.Client;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	public class DeleteOwnedFiles : GetOwnedFiles {
		public bool TreatErrorsAsWarnings { get; set; }

		[Output]
		public ITaskItem []? DeletedFiles { get; set; }

		public override bool Execute ()
		{
			if (!FilterFiles ())
				return false;

			var delete = new Microsoft.Build.Tasks.Delete {
				BuildEngine = BuildEngine,
				Files = (OwnedFiles ?? []).Select (file => new TaskItem (ProjectCollection.Escape (GetFullPath (file.ItemSpec)))).ToArray (),
				TreatErrorsAsWarnings = TreatErrorsAsWarnings,
			};
			var result = delete.Execute ();
			DeletedFiles = delete.DeletedFiles;

			if (!ShouldExecuteRemotely ())
				return result;
			var client = BuildConnection.GetAsync (BuildEngine4).Result.GetClient (SessionId);
			if (!client.IsConnected)
				return result;

			var localOwnedFiles = OwnedFiles;
			var localDeletedFiles = DeletedFiles;
			try {
				return ExecuteRemotely () && result;
			} finally {
				OwnedFiles = localOwnedFiles;
				DeletedFiles = localDeletedFiles;
			}
		}
	}
}
