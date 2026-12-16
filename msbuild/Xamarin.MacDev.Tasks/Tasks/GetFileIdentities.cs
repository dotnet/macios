// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System;
using System.IO;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

namespace Xamarin.MacDev.Tasks {
	public class GetFileIdentities : XamarinTask {
		[Required]
		public ITaskItem [] Files { get; set; } = [];

		[Output]
		public ITaskItem [] Items { get; set; } = [];

		public override bool Execute ()
		{
			var items = new ITaskItem [Files.Length];
			for (var i = 0; i < Files.Length; i++) {
				var file = new FileInfo (Files [i].GetMetadata ("FullPath"));
				if (!file.Exists) {
					Log.LogError (158, file.FullName, MSBStrings.E0158, file.FullName); // The file '{0}' does not exist.
					return false;
				}

				var item = new TaskItem (Files [i]);
				item.SetMetadata ("Value", FormattableString.Invariant ($"{file.Length}|{file.LastWriteTimeUtc.Ticks}"));
				items [i] = item;
			}

			Items = items;
			return true;
		}
	}
}
