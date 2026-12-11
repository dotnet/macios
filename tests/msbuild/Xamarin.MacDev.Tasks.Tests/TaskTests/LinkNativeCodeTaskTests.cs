// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Linq;

using NUnit.Framework;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class LinkNativeCodeTaskTests : TestBase {
		public class LinkerOutputTask : LinkNativeCode {
			public string LinkerOutput { get; set; } = "";

			public override bool Execute ()
			{
				LogLinkerErrors ("clang++", 1, LinkerOutput);
				return !Log.HasLoggedErrors;
			}
		}

		[TestCase ("        in inlined-class-gethandle.o")]
		[TestCase ("      _xamarin_Class_GetHandle_NoSuchClass42_Native in /path with spaces/inlined-class-gethandle.o")]
		[TestCase ("      _xamarin_Class_GetHandle_NoSuchClass42_Native in inlined-class-gethandle.o")]
		public void UndefinedInlinedClass (string reference)
		{
			var task = CreateTask<LinkerOutputTask> ();
			task.LinkerOutput = "Undefined symbols for architecture arm64:\n" +
				"  \"_OBJC_CLASS_$_NoSuchClass42\", referenced from:\n" +
				reference + "\nld: symbol(s) not found for architecture arm64";

			ExecuteTask (task, 2);

			var errors = Engine.Logger.ErrorEvents;
			Assert.That (errors [0].Message, Does.Contain (task.LinkerOutput.Replace ("\n", Environment.NewLine)), "native error");
			Assert.That (errors [1].Code, Does.EndWith ("7203"), "error code");
			Assert.That (errors [1].Message, Does.Contain ("'NoSuchClass42'"), "class name");
			Assert.That (errors [1].Message, Does.Contain ("https://learn.microsoft.com/dotnet/ios/building-apps/build-properties#inlineclassgethandle"), "documentation");
		}

		[TestCase ("_OBJC_CLASS_$_Unrelated", "registrar.o")]
		[TestCase ("_OBJC_METACLASS_$_Unrelated", "inlined-class-gethandle.o")]
		[TestCase ("_Unrelated", "inlined-class-gethandle.o")]
		[TestCase ("_OBJC_CLASS_$_Unrelated", "not-inlined-class-gethandle.o")]
		[TestCase ("_OBJC_CLASS_$_Unrelated", "inlined-class-gethandle.o.other")]
		public void UnrelatedUndefinedSymbol (string symbol, string objectFile)
		{
			var task = CreateTask<LinkerOutputTask> ();
			task.LinkerOutput = $"Undefined symbols for architecture arm64:\n  \"{symbol}\", referenced from:\n        in {objectFile}";

			ExecuteTask (task, 1);
		}

		[Test]
		public void MultipleSymbolsBeyondDisplayLimit ()
		{
			var task = CreateTask<LinkerOutputTask> ();
			task.LinkerOutput = string.Join ("\n", Enumerable.Repeat ("ld: warning: an unrelated warning", 30)) + "\n" +
				string.Join ("\n", Enumerable.Repeat ("  \"_Unrelated\", referenced from:\n        in other.o", 15)) + "\n" +
				"  \"_OBJC_CLASS_$_First\", referenced from:\n        in inlined-class-gethandle.o\n" +
				"  \"_OBJC_CLASS_$_First\", referenced from:\n        in inlined-class-gethandle.o\n" +
				"  \"_OBJC_CLASS_$_NotInlined\", referenced from:\n        in registrar.o\n" +
				"  \"_Unrelated\", referenced from:\n        in inlined-class-gethandle.o\n" +
				"  \"_OBJC_CLASS_$_Second\", referenced from:\n        in inlined-class-gethandle.o\n";

			ExecuteTask (task, 3);

			var errors = Engine.Logger.ErrorEvents;
			Assert.That (errors [0].Message, Does.Not.Contain ("_OBJC_CLASS_$_First"), "native output truncated");
			Assert.That (errors [1].Message, Does.Contain ("'First'"), "first class");
			Assert.That (errors [2].Message, Does.Contain ("'Second'"), "second class");
		}
	}
}
