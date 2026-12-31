// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.IO;
using System.Linq;
using Microsoft.Build.Utilities;

using NUnit.Framework;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class PrepareSystemFrameworkReferencesTaskTests : TestBase {
		[TestCase ("/System/Library/Frameworks/ScriptingBridge.framework")]
		[TestCase ("/System/Library/Frameworks/ScriptingBridge.framework/")]
		[TestCase (@"\System\Library\Frameworks\ScriptingBridge.framework\")]
		public void SystemFramework (string path)
		{
			var framework = new TaskItem (path);
			framework.SetMetadata ("Kind", "Framework");
			framework.SetMetadata ("Frameworks", "Foundation");
			framework.SetMetadata ("WeakFrameworks", "AppKit");
			framework.SetMetadata ("LinkerFlags", "-lz");
			var task = CreateTask<PrepareSystemFrameworkReferences> ();
			task.IntermediateOutputPath = Cache.CreateTemporaryDirectory ();
			task.NativeReferences = [framework];

			ExecuteTask (task);

			var attributes = task.LinkWithAttributes ?? throw new AssertionException ("No generated attributes");
			Assert.That (File.ReadAllText (attributes.ItemSpec), Is.EqualTo (
				"[assembly: ObjCRuntime.LinkWith (Frameworks = \"Foundation ScriptingBridge\", SmartLink = true, WeakFrameworks = \"AppKit\", LinkerFlags = \"-lz\")]" + System.Environment.NewLine), "LinkWith");
		}

		[Test]
		public void TabSeparatedFrameworks ()
		{
			var framework = new TaskItem ("/System/Library/Frameworks/ScriptingBridge.framework");
			framework.SetMetadata ("Kind", "Framework");
			framework.SetMetadata ("Frameworks", "Foundation\tAppKit");
			framework.SetMetadata ("WeakFrameworks", "ScreenSaver\tWebKit");
			var task = CreateTask<PrepareSystemFrameworkReferences> ();
			task.IntermediateOutputPath = Cache.CreateTemporaryDirectory ();
			task.NativeReferences = [framework];

			ExecuteTask (task);

			var attributes = task.LinkWithAttributes ?? throw new AssertionException ("No generated attributes");
			Assert.That (File.ReadAllText (attributes.ItemSpec), Is.EqualTo (
				"[assembly: ObjCRuntime.LinkWith (Frameworks = \"Foundation AppKit ScriptingBridge\", SmartLink = true, WeakFrameworks = \"ScreenSaver WebKit\")]" + System.Environment.NewLine), "Normalized framework lists");
		}

		[TestCase ("\n", "\\n")]
		[TestCase ("\r", "\\r")]
		[TestCase ("\r\n", "\\r\\n")]
		public void MultilineLinkerFlags (string newline, string escapedNewline)
		{
			var framework = new TaskItem ("/System/Library/Frameworks/ScriptingBridge.framework");
			framework.SetMetadata ("Kind", "Framework");
			framework.SetMetadata ("LinkerFlags", "-ObjC" + newline + "-lz");
			var task = CreateTask<PrepareSystemFrameworkReferences> ();
			task.IntermediateOutputPath = Cache.CreateTemporaryDirectory ();
			task.NativeReferences = [framework];

			ExecuteTask (task);

			var attributes = task.LinkWithAttributes ?? throw new AssertionException ("No generated attributes");
			Assert.That (File.ReadAllText (attributes.ItemSpec), Does.Contain ($"LinkerFlags = \"-ObjC{escapedNewline}-lz\""), "Escaped linker flags");
		}

		[Test]
		public void InvalidLinkTarget ()
		{
			var framework = new TaskItem ("/System/Library/Frameworks/ScriptingBridge.framework");
			framework.SetMetadata ("Kind", "Framework");
			framework.SetMetadata ("LinkTarget", "Invalid");
			var task = CreateTask<PrepareSystemFrameworkReferences> ();
			task.IntermediateOutputPath = Cache.CreateTemporaryDirectory ();
			task.NativeReferences = [framework];

			ExecuteTask (task, expectedErrorCount: 1);

			var error = Engine.Logger.ErrorEvents.Single ();
			Assert.That (error.Code, Is.EqualTo ("MT7101"), "Diagnostic code");
			Assert.That (error.File, Is.EqualTo (framework.ItemSpec), "Diagnostic file");
			Assert.That (error.Message, Is.EqualTo ("Unknown property 'LinkTarget' with value 'Invalid'."), "Diagnostic message");
		}

		[TestCase ("Custom.framework", "Framework")]
		[TestCase ("/Library/Frameworks/Custom.framework", "Framework")]
		[TestCase ("/System/Library/FrameworksExtra/Custom.framework", "Framework")]
		[TestCase ("/System/Library/Frameworks/Custom.a", "Static")]
		public void NonSystemReference (string path, string kind)
		{
			var reference = new TaskItem (path);
			reference.SetMetadata ("Kind", kind);
			var task = CreateTask<PrepareSystemFrameworkReferences> ();
			task.IntermediateOutputPath = Cache.CreateTemporaryDirectory ();
			task.NativeReferences = [reference];

			ExecuteTask (task);

			var attributes = task.LinkWithAttributes ?? throw new AssertionException ("No generated attributes");
			Assert.That (File.ReadAllText (attributes.ItemSpec), Is.Empty, "Bundled references must use the resource manifest");
		}
	}
}
