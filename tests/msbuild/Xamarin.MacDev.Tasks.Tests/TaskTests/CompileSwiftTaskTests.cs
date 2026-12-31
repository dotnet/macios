// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.IO;
using System.Linq;

using Microsoft.Build.Utilities;
using NUnit.Framework;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class CompileSwiftTaskTests : TestBase {
		[Test]
		public void CopiesEmptyUserFilesButNotGeneratedFiles ()
		{
			var directory = Cache.CreateTemporaryDirectory ();
			var userSource = Path.Combine (directory, "User.swift");
			var userHeader = Path.Combine (directory, "User.h");
			var generatedSource = Path.Combine (directory, "Generated.swift");
			var generatedHeader = Path.Combine (directory, "Generated.h");
			foreach (var path in new [] { userSource, userHeader, generatedSource, generatedHeader })
				File.WriteAllText (path, "");

			var userItem = new TaskItem (userSource);
			userItem.SetMetadata ("BridgingHeader", userHeader);
			var generatedItem = new TaskItem (generatedSource);
			generatedItem.SetMetadata ("BridgingHeader", generatedHeader);
			generatedItem.SetMetadata ("IsGeneratedOnBuildServer", "true");

			var task = CreateTask<CompileSwift> ();
			task.Sources = new [] { userItem, generatedItem };

			Assert.That (task.ShouldCopyToBuildServer (userItem), Is.True, "Empty user source");
			Assert.That (task.ShouldCopyToBuildServer (generatedItem), Is.False, "Generated source");
			Assert.That (task.GetAdditionalItemsToBeCopied ().Select (v => v.ItemSpec), Is.EqualTo (new [] { userHeader }), "Bridging headers");
		}
	}
}
