// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Xamarin.Tests;
using Xamarin.Utils;
using Xunit;

namespace Microsoft.Macios.Bindings.Analyzer.Tests;

public class FixedPointerEscapeAnalyzerTests {
	static CSharpCompilation CreateCompilation (string source, params string [] defines)
		=> CSharpCompilation.Create (
			"FixedPointerTests",
			[CSharpSyntaxTree.ParseText (source, new CSharpParseOptions (LanguageVersion.Latest, preprocessorSymbols: defines))],
			[MetadataReference.CreateFromFile (typeof (object).Assembly.Location)],
			new CSharpCompilationOptions (OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true));

	static Task<ImmutableArray<Diagnostic>> Analyze (Compilation compilation)
		=> compilation.WithAnalyzers (ImmutableArray.Create<DiagnosticAnalyzer> (new FixedPointerEscapeAnalyzer ()))
			.GetAnalyzerDiagnosticsAsync ();

	[Theory]
	[InlineData ("IntPtr", "fixed (byte* p = bytes) return (IntPtr) p;")]
	[InlineData ("byte*", "fixed (byte* p = bytes) return p;")]
	[InlineData ("void*", "fixed (byte* p = bytes) return (void*) (p + 1);")]
	[InlineData ("nint", "fixed (byte* p = bytes) return (nint) p;")]
	[InlineData ("UIntPtr", "fixed (byte* p = bytes) return new UIntPtr (p);")]
	[InlineData ("IntPtr", "fixed (byte* p = bytes) return new IntPtr (p);")]
	[InlineData ("byte*", "fixed (byte* p = bytes) return &p[1];")]
	[InlineData ("IntPtr", "fixed (byte* p = bytes) { var alias = (IntPtr) p; return alias; }")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; return alias;")]
	[InlineData ("IntPtr", "IntPtr alias = IntPtr.Zero; fixed (byte* p = bytes) { if (bytes.Length > 1) alias = (IntPtr) p; } return alias;")]
	[InlineData ("IntPtr", "fixed (byte* p = bytes) return bytes.Length > 1 ? (IntPtr) p : IntPtr.Zero;")]
	[InlineData ("IntPtr", "IntPtr alias = IntPtr.Zero; fixed (byte* p = bytes) { while (bytes.Length > 1) { alias = (IntPtr) p; break; } } return alias;")]
	[InlineData ("byte*", "fixed (byte* p = bytes, q = bytes) return q;")]
	[InlineData ("long", "fixed (byte* p = bytes) return (long) p + 1;")]
	[InlineData ("nint", "nint alias = 0; fixed (byte* p = bytes) alias += (nint) p; return alias;")]
	[InlineData ("byte*", "fixed (byte* p = bytes, q = bytes) return &(bytes.Length > 1 ? p : q)[1];")]
	[InlineData ("void*", "fixed (byte* p = bytes) return ((IntPtr) p).ToPointer ();")]
	[InlineData ("long", "fixed (byte* p = bytes) return ((IntPtr) p).ToInt64 ();")]
	[InlineData ("IntPtr", "fixed (byte* p = bytes) return IntPtr.Add ((IntPtr) p, 1);")]
	[InlineData ("IntPtr", "fixed (byte* p = bytes) return IntPtr.Subtract ((IntPtr) p, 1);")]
	[InlineData ("byte*", "fixed (byte* p = bytes) { byte* alias = p; return alias++; }")]
	[InlineData ("byte*", "fixed (byte* p = bytes) { byte* alias = p; return ++alias; }")]
	[InlineData ("byte*", "fixed (byte* p = bytes) { byte* alias = p; return alias--; }")]
	[InlineData ("byte*", "fixed (byte* p = bytes) { byte* alias = p; return --alias; }")]
	[InlineData ("nint", "fixed (byte* p = bytes) { nint alias = (nint) p; return alias++; }")]
	[InlineData ("byte*", "fixed (byte* p = bytes) return p - (nint) p;")]
	[InlineData ("IntPtr", "IntPtr alias = IntPtr.Zero; try { bytes[0] = 1; } finally { fixed (byte* p = bytes) alias = (IntPtr) p; } return alias;")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; try { bytes[0] = 1; } catch { return alias; } return IntPtr.Zero;")]
	[InlineData ("IntPtr", "IntPtr alias = IntPtr.Zero; try { fixed (byte* p = bytes) alias = (IntPtr) p; throw new Exception (); } catch { return alias; }")]
	[InlineData ("IntPtr", "IntPtr alias = IntPtr.Zero; try { try { bytes[0] = 1; } finally { fixed (byte* p = bytes) alias = (IntPtr) p; } } catch { return alias; } return IntPtr.Zero;")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; try { return alias; } finally { alias = IntPtr.Zero; }")]
	[InlineData ("IntPtr", "IntPtr alias = IntPtr.Zero; try { bytes[0] = 1; } finally { nint offset = 1; fixed (byte* p = bytes) alias = (IntPtr) (p + offset); } return alias;")]
	[InlineData ("IntPtr", "IntPtr alias = IntPtr.Zero; try { bytes[0] = 1; } finally { try { bytes[0] = 2; } finally { fixed (byte* p = bytes) alias = (IntPtr) p; } } return alias;")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; try { throw new Exception (); } catch when (bytes.Length > 0) { return alias; } return IntPtr.Zero;")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; int zero = 0; try { _ = 1 / zero; } catch { return alias; } return IntPtr.Zero;")]
	[InlineData ("IntPtr", "fixed (byte* p = bytes) parameter = (IntPtr) p; return parameter;")]
	[InlineData ("IntPtr", "IntPtr alias = IntPtr.Zero; try { fixed (byte* p = bytes) Native (alias = (IntPtr) p); } catch { return alias; } return IntPtr.Zero;")]
	[InlineData ("IntPtr", "IntPtr alias = IntPtr.Zero; try { fixed (byte* p = bytes) { if (Native (alias = (IntPtr) p) == IntPtr.Zero) return IntPtr.Zero; } } catch { return alias; } return IntPtr.Zero;")]
	[InlineData ("byte*", "fixed (byte* p = bytes) return (byte*) ((nuint) p & ~(nuint) 3);")]
	[InlineData ("nuint", "fixed (byte* p = bytes) return (nuint) p | 3;")]
	[InlineData ("nuint", "fixed (byte* p = bytes) return ((nuint) p ^ 3) >> 1;")]
	[InlineData ("nuint", "fixed (byte* p = bytes) return ~((nuint) p << 1);")]
	[InlineData ("byte*", "fixed (byte* p = bytes) return (byte*) (+(nint) p);")]
	[InlineData ("nint", "fixed (byte* p = bytes) return -(nint) p;")]
	[InlineData ("byte*", "byte* origin = null; fixed (byte* p = bytes) return (byte*) ((nint) p - (nint) origin);")]
	[InlineData ("IntPtr", "IntPtr alias = IntPtr.Zero; ref IntPtr r = ref alias; fixed (byte* p = bytes) alias = (IntPtr) p; return r;")]
	[InlineData ("IntPtr", "IntPtr alias = IntPtr.Zero; ref IntPtr r = ref alias; fixed (byte* p = bytes) r = (IntPtr) p; return alias;")]
	[InlineData ("IntPtr", "IntPtr alias = IntPtr.Zero; fixed (byte* p = bytes) (alias, _) = ((IntPtr) p, 0); return alias;")]
	[InlineData ("IntPtr", "IntPtr first = IntPtr.Zero, second; fixed (byte* p = bytes) second = (IntPtr) p; (first, second) = (second, first); return first;")]
	[InlineData ("IntPtr", "IntPtr alias = IntPtr.Zero; void Set () { fixed (byte* p = bytes) alias = (IntPtr) p; } Set (); return alias;")]
	[InlineData ("IntPtr", "IntPtr alias = IntPtr.Zero; void Set () { fixed (byte* p = bytes) alias = (IntPtr) p; } void Forward () { Set (); } Forward (); return alias;")]
	[InlineData ("IntPtr", "IntPtr alias = IntPtr.Zero; void Set () { fixed (byte* p = bytes) alias = (IntPtr) p; throw new Exception (); } try { Set (); } catch { return alias; } return IntPtr.Zero;")]
	public async Task ReturningFixedPointer (string returnType, string body)
	{
		var compilation = CreateCompilation ($"using System; unsafe class Test {{ byte[] bytes = new byte[4]; static IntPtr Native (IntPtr value) => throw new Exception (); {returnType} Method (IntPtr parameter = default) {{ {body} }} }}");
		Assert.Empty (compilation.GetDiagnostics ().Where (d => d.Severity == DiagnosticSeverity.Error));
		var diagnostic = Assert.Single (await Analyze (compilation));
		Assert.Equal ("RBI0043", diagnostic.Id);
		Assert.Equal (DiagnosticSeverity.Error, diagnostic.Severity);
		Assert.StartsWith ("Do not return a pointer obtained from a fixed statement;", diagnostic.GetMessage ());
	}

	[Theory]
	[InlineData ("IntPtr", "fixed (byte* p = bytes) return Native (p);")]
	[InlineData ("IntPtr", "fixed (byte* p = bytes) { Native (p); return IntPtr.Zero; }")]
	[InlineData ("int", "fixed (byte* p = bytes) return *p;")]
	[InlineData ("int", "fixed (byte* p = bytes) return p[1];")]
	[InlineData ("bool", "fixed (byte* p = bytes) return p is not null;")]
	[InlineData ("long", "fixed (byte* p = bytes) return (p + 1) - p;")]
	[InlineData ("nint", "fixed (byte* p = bytes) return (nint) (p + 1) - (nint) p;")]
	[InlineData ("long", "fixed (byte* p = bytes) return (long) (nint) (p + 1) - (long) (nint) p;")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; try { bytes[0] = 1; } finally { alias = IntPtr.Zero; } return alias;")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; try { bytes[0] = 1; } finally { nint cleared = 0; alias = cleared; } return alias;")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; try { try { bytes[0] = 1; } finally { alias = IntPtr.Zero; } } catch { return alias; } return IntPtr.Zero;")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; try { bytes[0] = 1; } finally { try { bytes[0] = 2; } finally { alias = IntPtr.Zero; } } return alias;")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; try { throw new Exception (); } catch when ((alias = IntPtr.Zero) == IntPtr.Zero) { return alias; } return IntPtr.Zero;")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; alias = IntPtr.Zero; return alias;")]
	[InlineData ("IntPtr", "fixed (byte* p = bytes) { var alias = (IntPtr) p; alias = IntPtr.Zero; return alias; }")]
	[InlineData ("byte*", "return (byte*) 123;")]
	[InlineData ("IntPtr", "return System.Runtime.InteropServices.Marshal.AllocHGlobal (4);")]
	[InlineData ("byte*", "fixed (byte* p = bytes) return &((byte*) Native (p))[0];")]
	[InlineData ("string", "fixed (byte* p = bytes) return ((IntPtr) p).ToString ();")]
	[InlineData ("IntPtr", "fixed (byte* p = bytes) parameter = (IntPtr) p; parameter = IntPtr.Zero; return parameter;")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; try { Native (alias = IntPtr.Zero); } catch { return alias; } return IntPtr.Zero;")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; IntPtr Local () { alias = IntPtr.Zero; return alias; } return Local ();")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; Func<IntPtr> f = () => { alias = IntPtr.Zero; return alias; }; return f ();")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; alias = IntPtr.Zero; IntPtr Local () => alias; return Local ();")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; alias = IntPtr.Zero; Func<IntPtr> f = () => alias; return f ();")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; Func<IntPtr> f = () => alias; alias = IntPtr.Zero; return f ();")]
	[InlineData ("bool", "fixed (byte* p = bytes) return ((nuint) p & 3) == 0;")]
	[InlineData ("IntPtr", "IntPtr alias = IntPtr.Zero; Func<IntPtr> f = () => alias; var result = f (); fixed (byte* p = bytes) alias = (IntPtr) p; return result;")]
	[InlineData ("IntPtr", "IntPtr alias = IntPtr.Zero; IntPtr Local () => alias; Func<IntPtr> f = Local; var result = f (); fixed (byte* p = bytes) alias = (IntPtr) p; return result;")]
	[InlineData ("IntPtr", "IntPtr alias = IntPtr.Zero; Func<IntPtr> f = () => alias; var result = f (); fixed (byte* p = bytes) alias = (IntPtr) p; Func<IntPtr> other = () => IntPtr.Zero; other (); return result;")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; ref IntPtr r = ref alias; r = IntPtr.Zero; return alias;")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; ref IntPtr r = ref alias; alias = IntPtr.Zero; return r;")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; (alias, _) = (IntPtr.Zero, 0); return alias;")]
	[InlineData ("IntPtr", "IntPtr first = IntPtr.Zero, second; fixed (byte* p = bytes) second = (IntPtr) p; (first, second) = (second, first); return second;")]
	[InlineData ("IntPtr", "IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; void Clear () { alias = IntPtr.Zero; } Clear (); return alias;")]
	public async Task NoEscape (string returnType, string body)
	{
		var compilation = CreateCompilation ($"using System; unsafe class Test {{ byte[] bytes = new byte[4]; static IntPtr Native (byte* p) => IntPtr.Zero; static IntPtr Native (IntPtr value) => throw new Exception (); {returnType} Method (IntPtr parameter = default) {{ {body} }} }}");
		Assert.Empty (compilation.GetDiagnostics ().Where (d => d.Severity == DiagnosticSeverity.Error));
		Assert.Empty (await Analyze (compilation));
	}

	[Theory]
	[InlineData ("IntPtr Property { get { fixed (byte* p = bytes) return (IntPtr) p; } }")]
	[InlineData ("IntPtr Method () { IntPtr Local () { fixed (byte* p = bytes) return (IntPtr) p; } return Local (); }")]
	[InlineData ("IntPtr Method () { Func<IntPtr> f = () => { fixed (byte* p = bytes) return (IntPtr) p; }; return f (); }")]
	[InlineData ("Func<IntPtr> Method () => () => { fixed (byte* p = bytes) return (IntPtr) p; };")]
	[InlineData ("Func<IntPtr> Property => () => { fixed (byte* p = bytes) return (IntPtr) p; };")]
	[InlineData ("static Func<IntPtr> field = () => { var bytes = new byte[4]; fixed (byte* p = bytes) return (IntPtr) p; };")]
	[InlineData ("static Func<IntPtr> Property { get; } = () => { var bytes = new byte[4]; fixed (byte* p = bytes) return (IntPtr) p; };")]
	[InlineData ("IntPtr Method () { IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; IntPtr Local () => alias; return Local (); }")]
	[InlineData ("IntPtr Method () { IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; Func<IntPtr> f = () => alias; return f (); }")]
	[InlineData ("IntPtr Method () { IntPtr alias = IntPtr.Zero; Func<IntPtr> f = () => alias; fixed (byte* p = bytes) alias = (IntPtr) p; return f (); }")]
	[InlineData ("IntPtr Method () { IntPtr alias = IntPtr.Zero; IntPtr Local () => alias; Func<IntPtr> f = Local; fixed (byte* p = bytes) alias = (IntPtr) p; return f (); }")]
	[InlineData ("Func<IntPtr> Method () { IntPtr alias = IntPtr.Zero; Func<IntPtr> f = () => alias; fixed (byte* p = bytes) alias = (IntPtr) p; return f; }")]
	[InlineData ("IntPtr Method () { IntPtr alias = IntPtr.Zero; Func<IntPtr> f = () => alias; var copy = f; fixed (byte* p = bytes) alias = (IntPtr) p; return copy (); }")]
	[InlineData ("IntPtr Method () { IntPtr alias; fixed (byte* p = bytes) alias = (IntPtr) p; IntPtr Local () { var result = alias; alias = IntPtr.Zero; return result; } return Local (); }")]
	public async Task AccessorsAndNestedFunctions (string member)
	{
		var compilation = CreateCompilation ($"using System; unsafe class Test {{ byte[] bytes = new byte[4]; {member} }}");
		Assert.Empty (compilation.GetDiagnostics ().Where (d => d.Severity == DiagnosticSeverity.Error));
		Assert.Equal ("RBI0043", Assert.Single (await Analyze (compilation)).Id);
	}

	[Theory]
	[InlineData (ApplePlatform.iOS, false)]
	[InlineData (ApplePlatform.TVOS, false)]
	[InlineData (ApplePlatform.MacOSX, false)]
	[InlineData (ApplePlatform.MacCatalyst, false)]
	[InlineData (ApplePlatform.iOS, true)]
	[InlineData (ApplePlatform.TVOS, true)]
	[InlineData (ApplePlatform.MacOSX, true)]
	[InlineData (ApplePlatform.MacCatalyst, true)]
	public async Task RepositorySources (ApplePlatform platform, bool nextMajor)
	{
		var framework = TargetFramework.GetTargetFramework (platform);
		Assert.True (Configuration.TryGetPlatformPreprocessorSymbolsRsp (framework, out var rspFile));
		Assert.True (File.Exists (rspFile), $"Build the platform first to generate {rspFile}");
		var arguments = CSharpCommandLineParser.Default.Parse ([$"@{rspFile}", "/target:library", "RepositoryScan.cs"], Path.Combine (Configuration.SourceRoot, "src"), null);
		Assert.Empty (arguments.Errors);
		var platformDefines = platform switch {
			ApplePlatform.iOS => new [] { "IOS", "__IOS__" },
			ApplePlatform.TVOS => new [] { "TVOS", "__TVOS__" },
			ApplePlatform.MacOSX => new [] { "MONOMAC", "__MACOS__" },
			ApplePlatform.MacCatalyst => new [] { "IOS", "__IOS__", "MACCATALYST", "__MACCATALYST__" },
			_ => throw new ArgumentOutOfRangeException (nameof (platform)),
		};
		var defines = arguments.ParseOptions.PreprocessorSymbolNames.Concat (platformDefines).Append ("NET")
			.Concat (Enumerable.Range (6, Configuration.DotNetVersion.Major - 5).Select (version => $"NET{version}_0_OR_GREATER"))
			.Where (symbol => symbol != "XAMCORE_5_0").Distinct ().ToArray ();
		if (nextMajor)
			defines = defines.Append ("XAMCORE_5_0").ToArray ();
		var files = new [] { "src", "msbuild", "tools", "tests", "runtime" }
			.SelectMany (directory => Directory.EnumerateFiles (Path.Combine (Configuration.SourceRoot, directory), "*.cs", SearchOption.AllDirectories));
		foreach (var file in files) {
			var source = File.ReadAllText (file);
			if (!source.Contains ("fixed", StringComparison.Ordinal))
				continue;
			var compilation = CreateCompilation (source, defines).AddSyntaxTrees (
				CSharpSyntaxTree.ParseText ("global using System; global using System.Runtime.InteropServices;"));
			var diagnostics = await Analyze (compilation);
			Assert.True (diagnostics.IsEmpty, $"{file}: {string.Join (Environment.NewLine, diagnostics)}");
		}
	}
}
