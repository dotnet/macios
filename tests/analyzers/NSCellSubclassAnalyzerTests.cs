// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.Macios.Analyzers;
using NUnit.Framework;

namespace Microsoft.Macios.Analyzers.Tests {
	[TestFixture]
	public class NSCellSubclassAnalyzerTests {
		const string bindings = """
			namespace ObjCRuntime {
				public struct NativeHandle {}
			}
			namespace Foundation {
				public class ModelAttribute : System.Attribute {}
				public class ProtocolAttribute : System.Attribute {}
				public class RegisterAttribute : System.Attribute {
					public RegisterAttribute (string name, bool isWrapper = false) { }
					public bool IsWrapper { get; set; }
				}
				public class ExportAttribute : System.Attribute {
					public ExportAttribute (string selector) {}
				}
				public class NSZone {}
				[Protocol]
				public interface INSCopying {
					[Export ("copyWithZone:")]
					NSObject Copy (NSZone zone);
				}
				public class NSObject {
					[Export ("copyWithZone:")]
					public virtual NSObject Copy (NSZone zone) => this;
				}
			}
			namespace AppKit {
				[Foundation.Register ("NSCell", true)]
				public class NSCell : Foundation.NSObject, Foundation.INSCopying {
					public NSCell () {}
					protected NSCell (ObjCRuntime.NativeHandle handle) {}
				}
				[Foundation.Register ("NSButtonCell", IsWrapper = true)]
				public class NSButtonCell : NSCell {}
			}
			""";

		static readonly MetadataReference coreLibrary = MetadataReference.CreateFromFile (typeof (object).Assembly.Location);
		static readonly MetadataReference platform = CreatePlatformReference ();

		static CSharpCompilation CreateCompilation (string source, bool referencePlatform)
		{
			return CSharpCompilation.Create ("Test",
				[CSharpSyntaxTree.ParseText (source, new CSharpParseOptions (LanguageVersion.CSharp12))],
				referencePlatform ? [coreLibrary, platform] : [coreLibrary],
				new CSharpCompilationOptions (OutputKind.DynamicallyLinkedLibrary));
		}

		static MetadataReference CreatePlatformReference ()
		{
			using var stream = new MemoryStream ();
			var result = CreateCompilation (bindings, false).Emit (stream);
			Assert.That (result.Success, Is.True, string.Join ("\n", result.Diagnostics));
			return MetadataReference.CreateFromImage (stream.ToArray ());
		}

		static async Task<ImmutableArray<Diagnostic>> Analyze (string source, bool referencePlatform = true, string? warningId = null, ReportDiagnostic warningLevel = ReportDiagnostic.Default, string? firstSource = null, string firstPath = "Cell.designer.cs")
		{
			var compilation = CreateCompilation (source, referencePlatform);
			if (firstSource is not null) {
				var firstTree = CSharpSyntaxTree.ParseText (firstSource, new CSharpParseOptions (LanguageVersion.CSharp12), path: firstPath);
				compilation = compilation.RemoveAllSyntaxTrees ().AddSyntaxTrees (new [] { firstTree }.Concat (compilation.SyntaxTrees));
			}
			Assert.That (compilation.GetDiagnostics ().Where (v => v.Severity == DiagnosticSeverity.Error), Is.Empty, "Compiler errors");
			if (warningId is not null)
				compilation = compilation.WithOptions (compilation.Options.WithSpecificDiagnosticOptions (
					ImmutableDictionary<string, ReportDiagnostic>.Empty.Add (warningId, warningLevel)));
			return await compilation.WithAnalyzers (ImmutableArray.Create<DiagnosticAnalyzer> (new NSCellSubclassAnalyzer ())).GetAnalyzerDiagnosticsAsync ();
		}

		[TestCase ("class Cell : NSCell {}", "APL1001,APL1002")]
		[TestCase ("class Cell : NSCell { protected Cell (NativeHandle handle) : base (handle) {} }", "APL1002")]
		[TestCase ("class Cell : NSCell { public override NSObject Copy (NSZone zone) => base.Copy (zone); }", "APL1001")]
		[TestCase ("class Cell : NSButtonCell {}", "APL1001,APL1002")]
		[TestCase ("class Cell : NSCell { protected Cell (System.IntPtr handle) {} public override NSObject Copy (NSZone zone) => base.Copy (zone); }", "APL1001")]
		[TestCase ("class Cell : NSCell { protected Cell (NativeHandle handle, bool owns) : base (handle) {} public override NSObject Copy (NSZone zone) => base.Copy (zone); }", "APL1001")]
		[TestCase ("partial class Cell : NSCell {} partial class Cell {}", "APL1001,APL1002")]
		[TestCase ("class Cell () : NSCell {}", "APL1001,APL1002")]
		public async Task MissingMembers (string source, string expectedIds)
		{
			var diagnostics = await Analyze ("using AppKit; using Foundation; using ObjCRuntime;\n" + source);
			Assert.That (diagnostics.Select (v => v.Id), Is.EquivalentTo (expectedIds.Split (',')));
			foreach (var diagnostic in diagnostics) {
				Assert.That (diagnostic.Severity, Is.EqualTo (DiagnosticSeverity.Warning));
				Assert.That (diagnostic.Location.SourceTree?.GetText ().ToString (diagnostic.Location.SourceSpan), Is.EqualTo ("Cell"));
				Assert.That (diagnostic.GetMessage (), Does.StartWith ("The NSCell subclass 'Cell'"));
			}
		}

		[TestCase ("abstract class Cell : NSCell {}")]
		[TestCase ("[Model] class Cell : NSCell {}")]
		[TestCase ("[Register (\"Cell\", true)] class Cell : NSCell {}")]
		[TestCase ("[Register (\"Cell\", IsWrapper = true)] class Cell : NSCell {}")]
		[TestCase ("class Cell : NSObject {}")]
		[TestCase ("class Cell : NSCell { protected Cell (NativeHandle handle) : base (handle) {} public override NSObject Copy (NSZone zone) => base.Copy (zone); }")]
		[TestCase ("class Cell : NSCell { protected Cell (NativeHandle handle) : base (handle) {} [Export (\"copyWithZone:\")] public NSObject CopyCell (NSZone zone) => base.Copy (zone); }")]
		[TestCase ("class Cell (NativeHandle handle) : NSCell (handle) { public override NSObject Copy (NSZone zone) => base.Copy (zone); }")]
		[TestCase ("partial class Cell : NSCell { protected Cell (NativeHandle handle) : base (handle) {} } partial class Cell { public override NSObject Copy (NSZone zone) => base.Copy (zone); }")]
		[TestCase ("abstract class Base : NSCell { public override NSObject Copy (NSZone zone) => base.Copy (zone); } class Cell : Base { protected Cell (NativeHandle handle) {} }")]
		public async Task CompleteOrExcluded (string source)
		{
			Assert.That (await Analyze ("using AppKit; using Foundation; using ObjCRuntime;\n" + source), Is.Empty);
		}

		[Test]
		public async Task DerivedExportAttribute ()
		{
			Assert.That (await Analyze ("""
				using AppKit;
				using Foundation;
				using ObjCRuntime;
				class CopyExportAttribute : ExportAttribute {
					public CopyExportAttribute (string selector) : base (selector) {}
				}
				class Cell : NSCell {
					protected Cell (NativeHandle handle) : base (handle) {}
					[CopyExport ("copyWithZone:")]
					public NSObject CopyCell (NSZone zone) => base.Copy (zone);
				}
				"""), Is.Empty);
		}

		[TestCase ("NSObject INSCopying.Copy (NSZone zone) => base.Copy (zone);")]
		[TestCase ("public new NSObject Copy (NSZone zone) => base.Copy (zone);")]
		public async Task ProtocolCopyImplementation (string implementation)
		{
			Assert.That (await Analyze ("using AppKit; using Foundation; using ObjCRuntime;\n" +
				"class Cell : NSCell, INSCopying { protected Cell (NativeHandle handle) : base (handle) {} " + implementation + " }"), Is.Empty);
		}

		[TestCase ("public new virtual NSObject Copy (NSZone zone) => base.Copy (zone);", false)]
		[TestCase ("[Export (\"other:\")] public new virtual NSObject Copy (NSZone zone) => base.Copy (zone);", true)]
		[TestCase ("public new virtual NSObject Copy (object zone) => this;", true)]
		[TestCase ("public new virtual object Copy (NSZone zone) => this;", true)]
		public async Task InheritedProtocolCopy (string implementation, bool expectWarning)
		{
			var diagnostics = await Analyze ("using AppKit; using Foundation; using ObjCRuntime;\n" +
				"class Cell : NSCell { protected Cell (NativeHandle handle) : base (handle) {} " + implementation + " }");
			string [] expected = expectWarning ? ["APL1002"] : [];
			Assert.That (diagnostics.Select (v => v.Id), Is.EquivalentTo (expected));
		}

		[Test]
		public async Task ExportOnlyOnOverride ()
		{
			var diagnostics = await Analyze ("""
				using AppKit;
				using Foundation;
				using ObjCRuntime;
				abstract class BaseCell : NSCell {
					public virtual NSObject CopyCell (NSZone zone) => this;
				}
				class Cell : BaseCell {
					protected Cell (NativeHandle handle) {}
					[Export ("copyWithZone:")]
					public override NSObject CopyCell (NSZone zone) => this;
				}
				""");
			Assert.That (diagnostics.Select (v => v.Id), Is.EqualTo (new [] { "APL1002" }));
		}

		[Test]
		public async Task NonProtocolCopyImplementation ()
		{
			var diagnostics = await Analyze ("""
				using AppKit;
				using Foundation;
				using ObjCRuntime;
				interface ICopy {
					[Export ("copyWithZone:")]
					NSObject Copy (NSZone zone);
				}
				class Cell : NSCell, ICopy {
					protected Cell (NativeHandle handle) : base (handle) {}
					NSObject ICopy.Copy (NSZone zone) => base.Copy (zone);
				}
				""");
			Assert.That (diagnostics.Select (v => v.Id), Is.EqualTo (new [] { "APL1002" }));
		}

		[TestCase ("Cell.designer.cs", "")]
		[TestCase ("Cell.cs", "// <auto-generated/>\n")]
		public async Task GeneratedFirstPartialDeclaration (string path, string header)
		{
			var diagnostics = await Analyze ("partial class Cell : AppKit.NSCell {}",
				firstSource: header + "partial class Cell {}", firstPath: path);
			Assert.That (diagnostics.Select (v => v.Id), Is.EquivalentTo (new [] { "APL1001", "APL1002" }));
			foreach (var diagnostic in diagnostics) {
				Assert.That (diagnostic.Location.SourceTree?.FilePath, Is.Not.EqualTo (path));
				Assert.That (diagnostic.Location.SourceTree?.GetText ().ToString (diagnostic.Location.SourceSpan), Is.EqualTo ("Cell"));
			}
		}

		[TestCase (true)]
		[TestCase (false)]
		public async Task PartialDeclarationPragma (bool suppressFirst)
		{
			const string declaration = "partial class Cell : AppKit.NSCell {}";
			var firstSource = (suppressFirst ? "#pragma warning disable APL1001\n" : "") + declaration;
			var source = (suppressFirst ? "" : "#pragma warning disable APL1001\n") + declaration;
			for (var i = 0; i < 20; i++) {
				var diagnostics = await Analyze (source, firstSource: firstSource, firstPath: "First.cs");
				Assert.That (diagnostics.Select (v => v.Id), Is.EquivalentTo (suppressFirst ? new [] { "APL1002" } : new [] { "APL1001", "APL1002" }));
				Assert.That (diagnostics.Select (v => v.Location.SourceTree?.FilePath), Is.All.EqualTo ("First.cs"));
			}
		}

		[TestCase ("public new NSObject Copy (NSZone zone) => base.Copy (zone);")]
		[TestCase ("[Export (\"other:\")] public NSObject CopyCell (NSZone zone) => base.Copy (zone);")]
		[TestCase ("[Export (\"copyWithZone:\")] public static NSObject CopyCell (NSZone zone) => null;")]
		public async Task NonExportedOrStaticCopy (string member)
		{
			var diagnostics = await Analyze ("using AppKit; using Foundation; using ObjCRuntime;\n" +
				"class Cell : NSCell { protected Cell (NativeHandle handle) : base (handle) {} " + member + " }");
			Assert.That (diagnostics.Select (v => v.Id), Is.EqualTo (new [] { "APL1002" }));
		}

		[Test]
		public async Task ConstructorsAreNotInherited ()
		{
			var diagnostics = await Analyze ("""
				using AppKit;
				using Foundation;
				using ObjCRuntime;
				class Base : NSCell {
					protected Base (NativeHandle handle) : base (handle) {}
					public override NSObject Copy (NSZone zone) => base.Copy (zone);
				}
				class Cell : Base { public Cell () : base (default) {} }
				""");
			Assert.That (diagnostics.Select (v => v.Id), Is.EqualTo (new [] { "APL1001" }));
		}

		[Test]
		public async Task NoAppKitReference ()
		{
			Assert.That (await Analyze ("class Cell {}", referencePlatform: false), Is.Empty);
		}

		[Test]
		public async Task GeneratedCode ()
		{
			Assert.That (await Analyze ("// <auto-generated/>\nclass Cell : AppKit.NSCell {}"), Is.Empty);
		}

		[TestCase ("APL1001", ReportDiagnostic.Suppress)]
		[TestCase ("APL1002", ReportDiagnostic.Suppress)]
		[TestCase ("APL1001", ReportDiagnostic.Error)]
		[TestCase ("APL1002", ReportDiagnostic.Error)]
		public async Task WarningLevels (string id, ReportDiagnostic level)
		{
			var diagnostics = await Analyze ("class Cell : AppKit.NSCell {}", warningId: id, warningLevel: level);
			Assert.That (diagnostics.Count (v => v.Id == id), Is.EqualTo (level == ReportDiagnostic.Suppress ? 0 : 1));
			if (level == ReportDiagnostic.Error)
				Assert.That (diagnostics.Single (v => v.Id == id).Severity, Is.EqualTo (DiagnosticSeverity.Error));
			Assert.That (diagnostics.Count (v => v.Id != id && v.Severity == DiagnosticSeverity.Warning), Is.EqualTo (1));
		}
	}
}
