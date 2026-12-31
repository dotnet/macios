// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Diagnostics;
using System.Text;
using System.Text.Json;

using NUnit.Framework;

namespace DiagnosticDocumentation.Tests;

[TestFixture]
public class DocumentationTests {
	string root = "";
	string docs = "";

	[SetUp]
	public void SetUp ()
	{
		root = Path.Combine (Path.GetTempPath (), "diagnostic docs " + Guid.NewGuid ().ToString ("N"));
		docs = Path.Combine (root, "docs");
		Directory.CreateDirectory (Path.Combine (docs, "messages"));
		Directory.CreateDirectory (Path.Combine (docs, "website"));
		Directory.CreateDirectory (Path.Combine (docs, "includes", "diagnostics"));
		Directory.CreateDirectory (Path.Combine (root, "tools", "mtouch"));
		Directory.CreateDirectory (Path.Combine (root, "src"));
		File.WriteAllText (Path.Combine (root, "tools", "mtouch", "Errors.resx"), "<root><data name=\"MX0003\"><value>Shared message</value></data></root>");
		File.WriteAllText (Path.Combine (root, "src", "Resources.resx"), "<root/>");
		WriteJson ("allocations.json", new [] { new Allocation ("MX0003", ["MT0003", "MM0003"]) });
		WriteJson<Renumbering []> ("renumberings.json", []);
		WriteJson ("legacy-indexes.json", new [] {
			new LegacyIndex ("mtouch-errors.md", "---\ntitle: \"Legacy\"\n---", "# Legacy", [
				new LegacyCategory ("## MT0xxx: tool errors", [new LegacyEntry ("MT0003", ["### MT0003: Shared message"])])
			])
		});
		WritePage ("MT0003");
		WritePage ("MM0003");
	}

	[TearDown]
	public void TearDown ()
	{
		Directory.Delete (root, true);
	}

	void WriteJson<T> (string name, T value)
	{
		File.WriteAllText (Path.Combine (docs, "messages", name), JsonSerializer.Serialize (value));
	}

	void WritePage (string code, string meaning = "shared", string body = "\n## Issue\n\nAn issue.\n\n## Solution\n\nA solution.\n")
	{
		var metadata = new Dictionary<string, object> {
			["title"] = code,
			["description"] = code + " diagnostic",
			["ms.date"] = "10/19/2026",
			["f1_keywords"] = new [] { code },
			["diagnostic_message"] = "Shared message",
			["diagnostic_id"] = meaning,
			["diagnostic_status"] = "current",
			["diagnostic_category"] = code [..2] + "0xxx: tool errors",
		};
		var text = "---\n" + string.Concat (metadata.Select (v => v.Key + ": " + JsonSerializer.Serialize (v.Value) + "\n")) + "---\n\n# " + code + "\n" + body;
		File.WriteAllText (Path.Combine (docs, "messages", code.ToLowerInvariant () + ".md"), text);
	}

	Documentation Validated (string? source = null)
	{
		var documentation = new Documentation (root, source ?? docs);
		documentation.Validate ();
		return documentation;
	}

	[Test]
	public void GeneratesDeterministicallyAndChecksWithoutWriting ()
	{
		Validated ().Generate (true, false);
		var index = Path.Combine (docs, "messages", "index.md");
		var expected = File.ReadAllText (index);
		var timestamp = File.GetLastWriteTimeUtc (index);
		Validated ().Generate (false, false);
		Assert.That (File.GetLastWriteTimeUtc (index), Is.EqualTo (timestamp), "check must not rewrite files");
		Validated ().Generate (true, false);
		Assert.That (File.ReadAllText (index), Is.EqualTo (expected));
		var legacy = File.ReadAllText (Path.Combine (docs, "website", "mtouch-errors.md"));
		Assert.That (legacy, Does.Contain ("name=\"MT0003\""));
		Assert.That (legacy, Does.Contain ("id=\"mt0003-shared-message\""));
		Assert.That (legacy, Does.Contain ("https://learn.microsoft.com/dotnet/ios/messages/mt0003"));
	}

	[Test]
	public void AcceptsAllPublicPrefixes ()
	{
		WritePage ("BI0003");
		WritePage ("MX0003");
		Assert.DoesNotThrow (() => Validated ());
	}

	[Test]
	public void RejectsConflictingCurrentMeanings ()
	{
		WritePage ("MM0003", "unrelated");
		Assert.That (() => Validated (), Throws.TypeOf<InvalidDataException> ().With.Message.Contains ("Conflicting current diagnostic number"));
	}

	[Test]
	public void RejectsMissingResourceDocumentation ()
	{
		File.Delete (Path.Combine (docs, "messages", "mm0003.md"));
		Assert.That (() => Validated (), Throws.TypeOf<InvalidDataException> ().With.Message.Contains ("no documentation for MM0003"));
	}

	[Test]
	public void RejectsNewUnmappedResource ()
	{
		File.WriteAllText (Path.Combine (root, "src", "Resources.resx"), "<root><data name=\"BI1234\"><value>New error</value></data></root>");
		Assert.That (() => Validated (), Throws.TypeOf<InvalidDataException> ().With.Message.Contains ("Undocumented diagnostic resource allocations: BI1234"));
	}

	[Test]
	public void RejectsAnAllocationMappedToAnUnrelatedNumber ()
	{
		WriteJson ("allocations.json", new [] { new Allocation ("MX0003", ["MT0004"]) });
		WritePage ("MT0004");
		Assert.That (() => Validated (), Throws.TypeOf<InvalidDataException> ().With.Message.Contains ("Invalid public-code mapping"));
	}

	[TestCase ("throw ErrorHelper.CreateError (1234, argument);")]
	[TestCase ("throw ErrorHelper.CreateError (1234 /* message */, argument);")]
	[TestCase ("throw ErrorHelper.CreateError (1234\n/* message */\n, argument);")]
	public void RejectsAnUndocumentedNumericEmitter (string statement)
	{
		var directory = Path.Combine (root, "src", "bgen");
		Directory.CreateDirectory (directory);
		File.WriteAllText (Path.Combine (directory, "Emitter.cs"), statement);
		Assert.That (() => Validated (), Throws.TypeOf<InvalidDataException> ().With.Message.Contains ("undocumented emitted diagnostic BI1234"));
	}

	[TestCase ("Log.LogError (1234, null, message);")]
	[TestCase ("log.LogWarning (1234, null, message);")]
	[TestCase ("Log.LogMessage (MessageImportance.Low, 1234, null, 0, message);")]
	public void RejectsAnUndocumentedMsBuildEmitter (string statement)
	{
		var directory = Path.Combine (root, "msbuild", "Xamarin.MacDev.Tasks");
		Directory.CreateDirectory (directory);
		File.WriteAllText (Path.Combine (directory, "Emitter.cs"), statement);
		Assert.That (() => Validated (), Throws.TypeOf<InvalidDataException> ().With.Message.Contains ("undocumented emitted diagnostic MT1234"));
	}

	[Test]
	public void RequiresCurrentDocumentationForAnMsBuildEmitter ()
	{
		var path = Path.Combine (docs, "messages", "mt0003.md");
		File.WriteAllText (path, File.ReadAllText (path).Replace ("\"current\"", "\"historical\""));
		var directory = Path.Combine (root, "msbuild", "Xamarin.MacDev.Tasks");
		Directory.CreateDirectory (directory);
		File.WriteAllText (Path.Combine (directory, "Emitter.cs"), "Log.LogError (3, null, message);");
		Assert.That (() => Validated (), Throws.TypeOf<InvalidDataException> ().With.Message.Contains ("emitted MSBuild diagnostic MT0003 must have current documentation"));
	}

	[TestCase (false)]
	[TestCase (true)]
	public void RequiresBothCurrentPrefixesForLinkedAndRuntimeEmitters (bool runtime)
	{
		string source;
		if (runtime) {
			source = Path.Combine (root, "src", "Foundation", "NSObject2.cs");
		} else {
			var project = Path.Combine (root, "tools", "assembly-preparer");
			Directory.CreateDirectory (project);
			File.WriteAllText (Path.Combine (project, "assembly-preparer.csproj"), "<Project><ItemGroup><Compile Include=\"../linker/MobileExtensions.cs\" /></ItemGroup></Project>");
			source = Path.Combine (root, "tools", "linker", "MobileExtensions.cs");
		}
		Directory.CreateDirectory (Path.GetDirectoryName (source) ?? root);
		File.WriteAllText (source, "throw ErrorHelper.CreateError (1234, message);");
		WritePage ("MT1234");
		Assert.That (() => Validated (), Throws.TypeOf<InvalidDataException> ().With.Message.Contains ("MM1234 must have current documentation"));
		WritePage ("MM1234");
		var page = Path.Combine (docs, "messages", "mm1234.md");
		File.WriteAllText (page, File.ReadAllText (page).Replace ("\"current\"", "\"historical\""));
		Assert.That (() => Validated (), Throws.TypeOf<InvalidDataException> ().With.Message.Contains ("MM1234 must have current documentation"));
		WritePage ("MM1234");
		Assert.DoesNotThrow (() => Validated ());
	}

	[TestCase ("src/ObjCRuntime/Runtime.cs", "throw new RuntimeException (1234, true, message);")]
	[TestCase ("src/ObjCRuntime/Registrar.cs", "throw CreateException (1234, method, message);")]
	[TestCase ("runtime/trampolines.m", "xamarin_get_exception_for_parameter (1234, exception, message);")]
	[TestCase ("runtime/delegates.inc.t4", "xamarin_create_product_exception (1234, message);")]
	[TestCase ("tools/dotnet-linker/Steps/ManagedRegistrarStep.cs", "il.Emit (OpCodes.Ldc_I4, 1234); il.Emit (OpCodes.Ldstr, message); il.Emit (OpCodes.Call, abr.Runtime_CreateRuntimeException);")]
	[TestCase ("src/bgen/AttributeManager.cs", "code = 1234; return ErrorHelper.CreateError (code, args);")]
	public void RejectsHistoricalIndirectAndRuntimeEmitters (string relative, string statement)
	{
		var path = Path.Combine (root, relative);
		Directory.CreateDirectory (Path.GetDirectoryName (path) ?? root);
		File.WriteAllText (path, statement);
		var code = relative.StartsWith ("src/bgen/", StringComparison.Ordinal) ? "BI1234" : "MT1234";
		WritePage (code);
		WritePage ("MM1234");
		var page = Path.Combine (docs, "messages", code.ToLowerInvariant () + ".md");
		File.WriteAllText (page, File.ReadAllText (page).Replace ("\"current\"", "\"historical\""));
		if (!code.StartsWith ("BI", StringComparison.Ordinal))
			File.WriteAllText (Path.Combine (docs, "messages", "mm1234.md"), File.ReadAllText (page).Replace ("MT1234", "MM1234"));
		Assert.That (() => Validated (), Throws.TypeOf<InvalidDataException> ().With.Message.Contains ("must have current documentation"));
		WritePage (code);
		WritePage ("MM1234");
		Assert.DoesNotThrow (() => Validated ());
	}

	[TestCase ("protected override int ErrorCode { get; } = 1234;")]
	[TestCase ("protected override int ErrorCode { get => 1234; }")]
	public void ChecksComputedLinkerVariantsWithBitwiseOr (string statement)
	{
		var directory = Path.Combine (root, "tools", "dotnet-linker");
		Directory.CreateDirectory (directory);
		File.WriteAllText (Path.Combine (directory, "Step.cs"), statement);
		foreach (var code in new [] { "MT1234", "MM1234" })
			WritePage (code);
		Assert.That (() => Validated (), Throws.TypeOf<InvalidDataException> ().With.Message.Contains ("MT1235 must have current documentation"));
		foreach (var code in new [] { "MT1235", "MM1235" })
			WritePage (code);
		Assert.DoesNotThrow (() => Validated (), "1234 | 2 is 1234, not 1236");
	}

	[Test]
	public void ChecksDiagnosticsEmittedByTargets ()
	{
		var directory = Path.Combine (root, "dotnet", "targets");
		Directory.CreateDirectory (directory);
		File.WriteAllText (Path.Combine (directory, "Sdk.targets"), "<Project><Target Name=\"Check\"><MacDevMessage Code=\"MT1234\" /></Target></Project>");
		Assert.That (() => Validated (), Throws.TypeOf<InvalidDataException> ().With.Message.Contains ("MT1234 must have current documentation"));
		WritePage ("MT1234");
		Assert.DoesNotThrow (() => Validated ());
	}

	[Test]
	public void RejectsAnEmitterUsingARetiredBindingNumber ()
	{
		var path = Path.Combine (docs, "messages", "bi0003.md");
		WritePage ("BI0003");
		File.WriteAllText (path, File.ReadAllText (path).Replace ("\"current\"", "\"historical\""));
		var directory = Path.Combine (root, "src", "bgen");
		Directory.CreateDirectory (directory);
		File.WriteAllText (Path.Combine (directory, "Emitter.cs"), "throw new BindingException (3, true, argument);");
		Assert.That (() => Validated (), Throws.TypeOf<InvalidDataException> ().With.Message.Contains ("emits historical binding diagnostic BI0003"));
	}

	[Test]
	public void PreservesAliasesAndDuplicateHeadingFragments ()
	{
		WriteJson ("legacy-indexes.json", new [] {
			new LegacyIndex ("mtouch-errors.md", "---\ntitle: \"Legacy\"\n---", "# Legacy", [
				new LegacyCategory ("## MT0xxx: tool errors", [new LegacyEntry ("MT0003", ["### MT0003: Shared message", "### MT0003: Shared message"])])
			], new Dictionary<string, string> { ["MM202x"] = "MM0003" })
		});
		Validated ().Generate (true, false);
		var legacy = File.ReadAllText (Path.Combine (docs, "website", "mtouch-errors.md"));
		Assert.That (legacy, Does.Contain ("name=\"MM202x\""));
		Assert.That (legacy, Does.Contain ("id=\"mt0003-shared-message-1\""));
	}

	[TestCase ("Please [file a bug report](https://github.com/dotnet/macios/issues/new) with a test case", "please-file-a-bug-report-with-a-test-case")]
	[TestCase (@"Use --sdkroot=\<path>", "use---sdkrootpath")]
	[TestCase ("ReadOnlySpan&lt;char&gt;", "readonlyspanchar")]
	[TestCase ("<a name='MT0003'/>ReadOnlySpan&#60;char&#62;", "readonlyspanchar")]
	public void HeadingFragmentsUseRenderedText (string heading, string fragment)
	{
		WriteJson ("legacy-indexes.json", new [] {
			new LegacyIndex ("mtouch-errors.md", "---\ntitle: \"Legacy\"\n---", "# Legacy", [
				new LegacyCategory ("## MT0xxx: tool errors", [new LegacyEntry ("MT0003", ["### MT0003: " + heading])])
			])
		});
		Validated ().Generate (true, false);
		var legacy = File.ReadAllText (Path.Combine (docs, "website", "mtouch-errors.md"));
		Assert.That (legacy, Does.Contain ($"id=\"mt0003-{fragment}\""));
	}

	[TestCase ("diagnostic_status: \"current\"", "diagnostic_status: \"maybe\"")]
	[TestCase ("f1_keywords: [\"MT0003\"]", "f1_keywords: [\"MM0003\"]")]
	[TestCase ("diagnostic_id: \"shared\"", "diagnostic_id: \"\"")]
	public void RejectsInvalidMetadata (string from, string to)
	{
		var path = Path.Combine (docs, "messages", "mt0003.md");
		File.WriteAllText (path, File.ReadAllText (path).Replace (from, to));
		Assert.That (() => Validated (), Throws.TypeOf<InvalidDataException> ());
	}

	[Test]
	public void RejectsDuplicateMetadata ()
	{
		var path = Path.Combine (docs, "messages", "mt0003.md");
		File.WriteAllText (path, File.ReadAllText (path).Replace ("diagnostic_status:", "title: \"duplicate\"\ndiagnostic_status:"));
		Assert.That (() => Validated (), Throws.TypeOf<InvalidDataException> ().With.Message.Contains ("duplicate metadata"));
	}

	[TestCase ("\n")]
	[TestCase ("\r\n")]
	public void ExpandsSharedIncludes (string newline)
	{
		var include = Path.Combine (docs, "includes", "diagnostics", "shared.md");
		File.WriteAllText (include, "\n## Issue\n\nShared issue\n\n## Solution\n\nShared solution\n".Replace ("\n", newline));
		WritePage ("MT0003", body: "\n[!INCLUDE [Shared](../includes/diagnostics/shared.md)]\n");
		Assert.DoesNotThrow (() => Validated ());
	}

	[TestCase ("includes/diagnostics/nested/shared.md")]
	[TestCase ("includes/other/shared.md")]
	[TestCase ("includes/diagnostics/shared.txt")]
	public void RejectsIncludesThatAreNotSynchronized (string relative)
	{
		var include = Path.Combine (docs, relative);
		Directory.CreateDirectory (Path.Combine (docs, Path.GetDirectoryName (relative) ?? ""));
		File.WriteAllText (include, "\n## Issue\n\nShared issue\n\n## Solution\n\nShared solution\n");
		WritePage ("MT0003", body: "\n[!INCLUDE [Shared](../" + relative + ")]\n");
		Assert.That (() => Validated (), Throws.TypeOf<InvalidDataException> ().With.Message.Contains ("immediate .md files in docs/includes/diagnostics"));
	}

	[Test]
	public void AcceptsCrLfPagesAndIndexesWithoutWriting ()
	{
		Validated ().Generate (true, false);
		var paths = Directory.GetFiles (Path.Combine (docs, "messages"), "*.md")
			.Concat (Directory.GetFiles (Path.Combine (docs, "website"), "*.md")).ToArray ();
		foreach (var path in paths)
			File.WriteAllText (path, File.ReadAllText (path).Replace ("\n", "\r\n"));
		var expected = paths.Select (File.ReadAllText).ToArray ();
		Validated ().Generate (false, false);
		Assert.That (paths.Select (File.ReadAllText), Is.EqualTo (expected), "check must preserve CRLF files");
		File.AppendAllText (Path.Combine (docs, "messages", "index.md"), "Independent edit.\r\n");
		Assert.That (() => Validated ().Generate (false, false), Throws.TypeOf<InvalidDataException> ().With.Message.Contains ("index-only edits"));
	}

	[Test]
	public void RejectsCyclicIncludes ()
	{
		File.WriteAllText (Path.Combine (docs, "includes", "diagnostics", "shared.md"), "[!INCLUDE [Shared](shared.md)]");
		WritePage ("MT0003", body: "\n[!INCLUDE [Shared](../includes/diagnostics/shared.md)]\n");
		Assert.That (() => Validated (), Throws.TypeOf<InvalidDataException> ().With.Message.Contains ("Cyclic"));
	}

	[TestCase ("[Missing](missing.md)", "missing link target")]
	[TestCase ("[!INCLUDE [Missing](../includes/diagnostics/missing.md)]", "missing link target")]
	[TestCase ("[Old](~/ios/foo.md)", "legacy site-root")]
	public void RejectsBrokenLinks (string link, string error)
	{
		WritePage ("MT0003", body: "\n## Issue\n\n" + link + "\n\n## Solution\n\nFix it.\n");
		Assert.That (() => Validated (), Throws.TypeOf<InvalidDataException> ().With.Message.Contains (error));
	}

	[Test]
	public void RejectsStaleIndex ()
	{
		var documentation = Validated ();
		documentation.Generate (true, false);
		File.AppendAllText (Path.Combine (docs, "messages", "index.md"), "An independent index edit.\n");
		Assert.That (() => documentation.Generate (false, false), Throws.TypeOf<InvalidDataException> ().With.Message.Contains ("index-only edits"));
	}

	[Test]
	public void ReservesRenumberedDiagnostic ()
	{
		WriteJson ("renumberings.json", new [] { new Renumbering ("MT0003", "MT0004", "A genuine conflict.") });
		WritePage ("MT0004");
		Assert.That (() => Validated (), Throws.TypeOf<InvalidDataException> ().With.Message.Contains ("historical diagnostic reservation"));
	}

	[Test]
	public void CommandReportsInvalidInputWithoutAnUnhandledException ()
	{
		Assert.That (Program.Main (["check", root]), Is.EqualTo (1), "missing generated index");
		Assert.That (Program.Main ([]), Is.EqualTo (1), "invalid arguments");
	}

	static string RepositoryRoot ()
	{
		var path = new DirectoryInfo (TestContext.CurrentContext.TestDirectory);
		while (path is not null && !File.Exists (Path.Combine (path.FullName, "docs", "sync-mobile-docs.sh")))
			path = path.Parent;
		return path?.FullName ?? throw new InvalidOperationException ("Cannot find the repository root.");
	}

	void PrepareSyncFixture ()
	{
		var repository = RepositoryRoot ();
		foreach (var name in new [] { "sync-mobile-docs.sh", "update-diagnostic-docs.sh" })
			File.Copy (Path.Combine (repository, "docs", name), Path.Combine (docs, name));
		var project = Path.Combine (root, "scripts", "diagnostic-docs");
		Directory.CreateDirectory (project);
		File.Copy (Path.Combine (repository, "scripts", "diagnostic-docs", "Program.cs"), Path.Combine (project, "Program.cs"));
		File.WriteAllText (Path.Combine (project, "diagnostic-docs.csproj"), "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><TargetFramework>net$(BundledNETCoreAppTargetFrameworkVersion)</TargetFramework><OutputType>Exe</OutputType><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup></Project>");
		Directory.CreateDirectory (Path.Combine (docs, "building-apps"));
		File.WriteAllText (Path.Combine (docs, "building-apps", "sample.md"), "Original build documentation.\n");
		File.WriteAllText (Path.Combine (docs, "includes", "diagnostics", "shared.md"), "Shared guidance.\n");
		Validated ().Generate (true, false);
	}

	(int ExitCode, string Output) RunSync (string destination, bool reverse = false)
	{
		var repository = RepositoryRoot ();
		var sdk = Path.Combine (repository, "builds", "downloads", "dotnet", "dotnet");
		var start = new ProcessStartInfo ("bash") {
			WorkingDirectory = root,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			UseShellExecute = false,
		};
		start.Environment ["DOTNET"] = File.Exists (sdk) ? sdk : "dotnet";
		start.ArgumentList.Add (Path.Combine (docs, "sync-mobile-docs.sh"));
		start.ArgumentList.Add ("--docs-mobile-repo");
		start.ArgumentList.Add (destination);
		if (reverse)
			start.ArgumentList.Add ("--reverse");
		using var process = new Process { StartInfo = start };
		var output = new StringBuilder ();
		DataReceivedEventHandler capture = (_, args) => {
			lock (output) {
				output.AppendLine (args.Data);
			}
		};
		process.OutputDataReceived += capture;
		process.ErrorDataReceived += capture;
		process.Start ();
		process.BeginOutputReadLine ();
		process.BeginErrorReadLine ();
		if (!process.WaitForExit (120_000)) {
			process.Kill (true);
			Assert.Fail ("Sync did not finish.");
		}
		process.WaitForExit ();
		return (process.ExitCode, output.ToString ());
	}

	[Test]
	public void SyncRoundTripAndIndependentIndexEdit ()
	{
		PrepareSyncFixture ();
		var destination = Path.Combine (root, "mobile docs");
		var ios = Path.Combine (destination, "docs", "ios");
		Directory.CreateDirectory (ios);
		File.WriteAllText (Path.Combine (ios, "unrelated.md"), "Do not touch.");
		var result = RunSync (destination);
		Assert.That (result.ExitCode, Is.EqualTo (0), result.Output);
		Assert.That (File.Exists (Path.Combine (ios, "messages", "mt0003.md")), Is.True);
		Assert.That (File.Exists (Path.Combine (ios, "messages", "allocations.json")), Is.False);
		Assert.That (File.ReadAllText (Path.Combine (ios, "unrelated.md")), Is.EqualTo ("Do not touch."));
		result = RunSync (destination);
		Assert.That (result.ExitCode, Is.EqualTo (0), result.Output);
		foreach (var path in Directory.GetFiles (Path.Combine (ios, "messages"), "*.md"))
			File.WriteAllText (path, File.ReadAllText (path).Replace ("\n", "\r\n"));
		result = RunSync (destination, true);
		Assert.That (result.ExitCode, Is.EqualTo (0), result.Output);
		var incomingPage = Path.Combine (ios, "messages", "mt0003.md");
		File.AppendAllText (incomingPage, "\nA new explanation.\n");
		result = RunSync (destination, true);
		Assert.That (result.ExitCode, Is.EqualTo (0), result.Output);
		Assert.That (File.ReadAllText (Path.Combine (docs, "messages", "mt0003.md")), Does.Contain ("A new explanation."));
		File.WriteAllText (incomingPage, File.ReadAllText (incomingPage).Replace ("diagnostic_message: \"Shared message\"", "diagnostic_message: \"Changed message\""));
		result = RunSync (destination, true);
		Assert.That (result.ExitCode, Is.Not.EqualTo (0), "Changing index metadata must require regenerating the incoming index.");
		var incoming = Validated (ios);
		incoming.Generate (true, true);
		result = RunSync (destination, true);
		Assert.That (result.ExitCode, Is.EqualTo (0), result.Output);
		Assert.That (File.ReadAllText (Path.Combine (docs, "messages", "index.md")), Does.Contain ("Changed message"));
		File.AppendAllText (Path.Combine (ios, "messages", "index.md"), "Independent edit.\n");
		File.WriteAllText (Path.Combine (ios, "building-apps", "sample.md"), "Must not be copied.");
		result = RunSync (destination, true);
		Assert.That (result.ExitCode, Is.Not.EqualTo (0), result.Output);
		Assert.That (result.Output, Does.Contain ("index-only edits"));
		Assert.That (File.ReadAllText (Path.Combine (docs, "building-apps", "sample.md")), Is.EqualTo ("Original build documentation.\n"));
	}

	[Test]
	public void RejectsNonPublishingDestinationBeforeCopying ()
	{
		PrepareSyncFixture ();
		var result = RunSync (root);
		Assert.That (result.ExitCode, Is.Not.EqualTo (0), result.Output);
		Assert.That (result.Output, Does.Contain ("Expected a docs-mobile checkout"));
	}

	[Test]
	public void SyncWithoutSharedIncludes ()
	{
		PrepareSyncFixture ();
		File.Delete (Path.Combine (docs, "includes", "diagnostics", "shared.md"));
		var destination = Path.Combine (root, "mobile docs");
		var ios = Path.Combine (destination, "docs", "ios");
		Directory.CreateDirectory (ios);
		var result = RunSync (destination);
		Assert.That (result.ExitCode, Is.EqualTo (0), result.Output);
		Directory.Delete (Path.Combine (ios, "includes"), true);
		result = RunSync (destination, true);
		Assert.That (result.ExitCode, Is.EqualTo (0), result.Output);
	}

	[Test]
	public void ReverseSyncAcceptsOlderSnapshotAndValidatesOverlayBeforeCopying ()
	{
		PrepareSyncFixture ();
		var destination = Path.Combine (root, "mobile docs");
		var ios = Path.Combine (destination, "docs", "ios");
		Directory.CreateDirectory (ios);
		var result = RunSync (destination);
		Assert.That (result.ExitCode, Is.EqualTo (0), result.Output);
		WritePage ("MT0004");
		File.WriteAllText (Path.Combine (root, "src", "Resources.resx"), "<root><data name=\"MX0004\"><value>New local message</value></data></root>");
		WriteJson ("allocations.json", new [] { new Allocation ("MX0003", ["MT0003", "MM0003"]), new Allocation ("MX0004", ["MT0004"]) });
		var source = Path.Combine (root, "msbuild", "Xamarin.MacDev.Tasks");
		Directory.CreateDirectory (source);
		File.WriteAllText (Path.Combine (source, "Emitter.cs"), "Log.LogError (4, null, message);");
		Validated ().Generate (true, false);
		File.WriteAllText (Path.Combine (ios, "building-apps", "sample.md"), "Imported build documentation.\n");
		result = RunSync (destination, true);
		Assert.That (result.ExitCode, Is.EqualTo (0), result.Output);
		Assert.That (File.ReadAllText (Path.Combine (docs, "building-apps", "sample.md")), Is.EqualTo ("Imported build documentation.\n"));
		Assert.That (File.Exists (Path.Combine (docs, "messages", "mt0004.md")), Is.True);
		Assert.That (File.ReadAllText (Path.Combine (docs, "messages", "index.md")), Does.Contain ("MT0004"));

		WritePage ("MM0004", "different");
		var conflicting = Path.Combine (ios, "messages", "mm0004.md");
		File.Move (Path.Combine (docs, "messages", "mm0004.md"), conflicting);
		var incoming = new Documentation (root, ios);
		incoming.Validate (false);
		incoming.Generate (true, true);
		File.WriteAllText (Path.Combine (ios, "building-apps", "sample.md"), "Must not be copied.");
		result = RunSync (destination, true);
		Assert.That (result.ExitCode, Is.Not.EqualTo (0), result.Output);
		Assert.That (result.Output, Does.Contain ("Conflicting current diagnostic number"));
		Assert.That (File.Exists (Path.Combine (docs, "messages", "mm0004.md")), Is.False);
		Assert.That (File.ReadAllText (Path.Combine (docs, "building-apps", "sample.md")), Is.EqualTo ("Imported build documentation.\n"));
	}

	[Test]
	public void FirstReverseSyncImportsBuildingAppsWithoutDiagnostics ()
	{
		PrepareSyncFixture ();
		var destination = Path.Combine (root, "mobile docs");
		var ios = Path.Combine (destination, "docs", "ios");
		Directory.CreateDirectory (Path.Combine (ios, "building-apps"));
		Directory.CreateDirectory (Path.Combine (ios, "includes", "diagnostics"));
		File.WriteAllText (Path.Combine (ios, "includes", "diagnostics", "shared.md"), "No diagnostic changes to import.");
		File.WriteAllText (Path.Combine (ios, "building-apps", "sample.md"), "Existing docs-mobile edits.\n");
		var result = RunSync (destination, true);
		Assert.That (result.ExitCode, Is.EqualTo (0), result.Output);
		Assert.That (File.ReadAllText (Path.Combine (docs, "building-apps", "sample.md")), Is.EqualTo ("Existing docs-mobile edits.\n"));
		Assert.That (File.Exists (Path.Combine (docs, "messages", "mt0003.md")), Is.True);
		Assert.That (File.ReadAllText (Path.Combine (docs, "includes", "diagnostics", "shared.md")), Is.EqualTo ("Shared guidance.\n"));

		Directory.CreateDirectory (Path.Combine (ios, "messages"));
		File.WriteAllText (Path.Combine (ios, "building-apps", "sample.md"), "Must not be copied.");
		result = RunSync (destination, true);
		Assert.That (result.ExitCode, Is.Not.EqualTo (0), result.Output);
		Assert.That (result.Output, Does.Contain ("No diagnostic pages found"));
		Assert.That (File.ReadAllText (Path.Combine (docs, "building-apps", "sample.md")), Is.EqualTo ("Existing docs-mobile edits.\n"));
	}

	[Test]
	public void ForwardSyncDoesNotCopyWhenValidationFails ()
	{
		PrepareSyncFixture ();
		File.AppendAllText (Path.Combine (docs, "messages", "index.md"), "Independent edit.\n");
		var destination = Path.Combine (root, "mobile docs");
		var ios = Path.Combine (destination, "docs", "ios");
		Directory.CreateDirectory (ios);
		var result = RunSync (destination);
		Assert.That (result.ExitCode, Is.Not.EqualTo (0), result.Output);
		Assert.That (Directory.Exists (Path.Combine (ios, "messages")), Is.False);
		Assert.That (Directory.Exists (Path.Combine (ios, "building-apps")), Is.False);
	}
}
