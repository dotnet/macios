using System;
using System.Linq;
using Microsoft.Build.Utilities;

using NUnit.Framework;

using Xamarin.MacDev.Tasks;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class ParseBundlerArgumentsTests : TestBase {
		class CustomParseBundlerArguments : ParseBundlerArguments { }

		[Test]
		public void NoExtraArgs ()
		{
			var task = CreateTask<CustomParseBundlerArguments> ();
			ExecuteTask (task);
			Assert.That (task.NoSymbolStrip, Is.EqualTo ("false"), "nosymbolstrip");
			Assert.That (task.NoDSymUtil, Is.EqualTo ("false"), "nodsymutil");

			task = CreateTask<CustomParseBundlerArguments> ();
			task.ExtraArgs = string.Empty;
			ExecuteTask (task);
			Assert.That (task.NoSymbolStrip, Is.EqualTo ("false"), "nosymbolstrip");
			Assert.That (task.NoDSymUtil, Is.EqualTo ("false"), "nodsymutil");
		}

		[TestCase ("--aot")]
		[TestCase ("--aot:full")]
		public void MonoAotOption (string option)
		{
			var task = CreateTask<CustomParseBundlerArguments> ();
			task.ExtraArgs = option;
			ExecuteTask (task, expectedErrorCount: 1);
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Is.EqualTo ("The --aot option is not supported because Mono AOT compilation has been removed."));
		}

		[TestCase ("--nostrip", null)]
		[TestCase ("-nostrip:true", null)]
		[TestCase ("/nostrip=1", null)]
		[TestCase ("--nostrip:false", "true")]
		[TestCase ("-nostrip:0", "true")]
		[TestCase ("/nostrip=no", "true")]
		public void LegacyAssemblyILStrippingOption (string option, string? requested)
		{
			var task = CreateTask<CustomParseBundlerArguments> ();
			task.ExtraArgs = option;
			ExecuteTask (task);
			Assert.That (task.AssemblyILStrippingRequested, Is.EqualTo (requested));
		}

		[TestCase ("--custom_bundle_name --nostrip:false", "--nostrip:false")]
		[TestCase ("--custom_bundle_name=--nostrip:false", "--nostrip:false")]
		public void BundleNameDoesNotRequestAssemblyILStripping (string option, string expectedName)
		{
			var task = CreateTask<CustomParseBundlerArguments> ();
			task.ExtraArgs = option;
			ExecuteTask (task);
			Assert.That (task.CustomBundleName, Is.EqualTo (expectedName));
			Assert.That (task.AssemblyILStrippingRequested, Is.Null);
		}

		[TestCase ("--marshal-managed-exceptions --nostrip:false")]
		[TestCase ("--marshal-objectivec-exceptions --nostrip:false")]
		[TestCase ("--registrar --nostrip:false")]
		[TestCase ("--setenv --nostrip:false")]
		[TestCase ("--xml --nostrip:false")]
		[TestCase ("--gcc_flags --nostrip:false")]
		[TestCase ("--link_flags --nostrip:false")]
		public void RequiredValueDoesNotRequestAssemblyILStripping (string option)
		{
			var task = CreateTask<CustomParseBundlerArguments> ();
			task.ExtraArgs = option;
			ExecuteTask (task);
			Assert.That (task.AssemblyILStrippingRequested, Is.Null, option);
		}

		[Test]
		public void NoSymbolStrip ()
		{
			var true_variations = new string [] {
				"--nosymbolstrip",
				"-nosymbolstrip",
				"/nosymbolstrip",
				"/nosymbolstrip symbol1", // the argument to nosymbolstrip is optional, which means that any subsequent arguments are considered separate options.
			};
			var false_variations = new string [] {
				"--nosymbolstrip:symbol1",
				"-nosymbolstrip:symbol2",
				"/nosymbolstrip:symbol3",
				"--nosymbolstrip=symbol1",
				"-nosymbolstrip=symbol2",
				"/nosymbolstrip=symbol3",
			};

			foreach (var variation in false_variations) {
				var task = CreateTask<CustomParseBundlerArguments> ();
				task.ExtraArgs = variation;
				ExecuteTask (task, message: "execute: " + variation);
				Assert.That (task.NoSymbolStrip, Is.EqualTo ("false"), "nosymbolstrip: " + variation);
				Assert.That (task.NoDSymUtil, Is.EqualTo ("false"), "nodsymutil: " + variation);
			}

			foreach (var variation in true_variations) {
				var task = CreateTask<CustomParseBundlerArguments> ();
				task.ExtraArgs = variation;
				ExecuteTask (task, message: "execute: " + variation);
				Assert.That (task.NoSymbolStrip, Is.EqualTo ("true"), "nosymbolstrip: " + variation);
				Assert.That (task.NoDSymUtil, Is.EqualTo ("false"), "nodsymutil: " + variation);
			}
		}

		[Test]
		public void NoDSymUtil ()
		{
			var true_variations = new string [] {
				"--dsym:false",
				"-dsym:0",
				"/dsym:no",
				"--dsym=disable",
			};
			var false_variations = new string [] {
				"--dsym:yes",
				"-dsym:1",
				"/dsym:true",
				"--dsym=enable",
				"-dsym",
				"/dsym",
				"--dsym",
				"--dsym true",
				"--dsym false", // the argument to dsym is optional, which means that any subsequent arguments are considered separate options.
			};

			foreach (var variation in false_variations) {
				var task = CreateTask<CustomParseBundlerArguments> ();
				task.ExtraArgs = variation;
				ExecuteTask (task, message: "execute: " + variation);
				Assert.That (task.NoSymbolStrip, Is.EqualTo ("false"), "nosymbolstrip: " + variation);
				Assert.That (task.NoDSymUtil, Is.EqualTo ("false"), "nodsymutil: " + variation);
			}

			foreach (var variation in true_variations) {
				var task = CreateTask<CustomParseBundlerArguments> ();
				task.ExtraArgs = variation;
				ExecuteTask (task, message: "execute: " + variation);
				Assert.That (task.NoSymbolStrip, Is.EqualTo ("false"), "nosymbolstrip: " + variation);
				Assert.That (task.NoDSymUtil, Is.EqualTo ("true"), "nodsymutil: " + variation);
			}
		}

		[Test]
		[TestCase ("--marshal-managed-exceptions", "", null)]
		[TestCase ("--marshal-managed-exceptions:", "", null)]
		[TestCase ("--marshal-managed-exceptions:default", "default", null)]
		[TestCase ("--marshal-managed-exceptions default", "default", null)]
		[TestCase ("--marshal-managed-exceptions:dummy", "dummy", null)]
		[TestCase ("-marshal-managed-exceptions:dummy", "dummy", null)]
		[TestCase ("/marshal-managed-exceptions:dummy", "dummy", null)]
		[TestCase ("/marshal-managed-exceptions:dummy", "dummy", "existing")]
		[TestCase ("--marshal-managed-exceptions", "", "existing")]
		[TestCase ("--marshal-managed-exceptions:", "", "existing")]
		[TestCase ("--marshal-objectivec-exceptions:", "existing", "existing")]
		public void MarshalManagedExceptionMode (string input, string output, string existingValue)
		{
			var task = CreateTask<CustomParseBundlerArguments> ();
			task.MarshalManagedExceptionMode = existingValue;
			task.ExtraArgs = input;
			ExecuteTask (task, message: input);
			Assert.That (task.MarshalManagedExceptionMode, Is.EqualTo (output), output);
		}

		[Test]
		[TestCase ("--marshal-objectivec-exceptions", "", null)]
		[TestCase ("--marshal-objectivec-exceptions:", "", null)]
		[TestCase ("--marshal-objectivec-exceptions:default", "default", null)]
		[TestCase ("--marshal-objectivec-exceptions default", "default", null)]
		[TestCase ("--marshal-objectivec-exceptions:dummy", "dummy", null)]
		[TestCase ("-marshal-objectivec-exceptions:dummy", "dummy", null)]
		[TestCase ("/marshal-objectivec-exceptions:dummy", "dummy", null)]
		[TestCase ("/marshal-objectivec-exceptions:dummy", "dummy", "existing")]
		[TestCase ("--marshal-objectivec-exceptions", "", "existing")]
		[TestCase ("--marshal-objectivec-exceptions:", "", "existing")]
		[TestCase ("--marshal-managed-exceptions:", "existing", "existing")]
		public void MarshalObjetiveCExceptionMode (string input, string output, string existingValue)
		{
			var task = CreateTask<CustomParseBundlerArguments> ();
			task.MarshalObjectiveCExceptionMode = existingValue;
			task.ExtraArgs = input;
			ExecuteTask (task, message: input);
			Assert.That (task.MarshalObjectiveCExceptionMode, Is.EqualTo (output), output);
		}

		[Test]
		[TestCase ("--optimize", "")]
		[TestCase ("--optimize:", "")]
		[TestCase ("--optimize:default", "default")]
		[TestCase ("--optimize default", "")] // // the argument to optimize is optional, which means that any subsequent arguments are considered separate options.
		[TestCase ("--optimize:dummy", "dummy")]
		[TestCase ("-optimize:dummy", "dummy")]
		[TestCase ("/optimize:dummy", "dummy")]
		[TestCase ("/optimize:dummy1 -optimize:dummy2", "dummy1,dummy2")]
		[TestCase ("/optimize:+all,-none -optimize:allornone", "+all,-none,allornone")]
		public void Optimize (string input, string output)
		{
			var task = CreateTask<CustomParseBundlerArguments> ();
			task.ExtraArgs = input;
			ExecuteTask (task, message: input);
			Assert.That (task.Optimize, Is.EqualTo (output), output);
		}

		[TestCase ("--registrar", "")]
		[TestCase ("--registrar:static", "static")]
		[TestCase ("--registrar static", "static")]
		[TestCase ("--registrar:default", "default")]
		[TestCase ("--registrar=dynamic,trace", "dynamic,trace")]
		[TestCase ("-registrar:dummy", "dummy")]
		[TestCase ("/registrar:dummy", "dummy")]
		[TestCase ("/registrar:dummy1 /registrar:dummy2", "dummy2")]
		public void Registrar (string input, string output)
		{
			var task = CreateTask<CustomParseBundlerArguments> ();
			task.ExtraArgs = input;
			ExecuteTask (task, message: input);
			Assert.That (task.Registrar, Is.EqualTo (output), output);
		}

		[TestCase ("--xml", null, "")]
		[TestCase ("--xml", "", "")]
		[TestCase ("--xml:abc", null, "abc")]
		[TestCase ("--xml abc", null, "abc")]
		[TestCase ("--xml:abc --xml:def", null, "abc;def")]
		[TestCase ("--xml:abc --xml:def", "123", "123;abc;def")]
		[TestCase ("--xml:abc --xml:def", "123;456", "123;456;abc;def")]
		[TestCase ("-xml:dummy", null, "dummy")]
		[TestCase ("/xml:dummy", null, "dummy")]
		[TestCase ("/xml:dummy1 /xml:dummy2", null, "dummy1;dummy2")]
		[TestCase ("/xml:/path/a /xml:/path/b", null, "/path/a;/path/b")]
		public void XmlDefinitions (string input, string existing, string output)
		{
			XmlDefinitionsTest (input, existing, output);
		}

		void XmlDefinitionsTest (string input, string existing, string output)
		{
			var task = CreateTask<CustomParseBundlerArguments> ();
			if (existing is not null)
				task.XmlDefinitions = existing.Split (new char [] { ';' }, StringSplitOptions.RemoveEmptyEntries).Select (v => new TaskItem (v)).ToArray ();
			task.ExtraArgs = input;
			ExecuteTask (task, message: input);
			Assert.That (string.Join (";", task.XmlDefinitions.Select (v => v.ItemSpec).ToArray ()), Is.EqualTo (output), output);
		}

		[TestCase ("/xml:\\path\\a /xml:/path/b", null, "/path/a;/path/b")]
		public void XmlDefinitionsWindows (string input, string existing, string output)
		{
			if (Environment.OSVersion.Platform != PlatformID.Win32NT)
				Assert.Ignore ("This test is only applicable on Windows");
			XmlDefinitionsTest (input, existing, output);
		}

		[TestCase ("--custom_bundle_name", "")]
		[TestCase ("--custom_bundle_name:", "")]
		[TestCase ("--custom_bundle_name=", "")]
		[TestCase ("--custom_bundle_name=abc", "abc")]
		[TestCase ("--custom_bundle_name abc", "abc")]
		public void CustomBundleName (string input, string output)
		{
			var task = CreateTask<CustomParseBundlerArguments> ();
			task.ExtraArgs = input;
			ExecuteTask (task, message: input);
			Assert.That (task.CustomBundleName, Is.EqualTo (output), output);
		}

		[TestCase ("--gcc_flags -dead_strip", new string [] { "-dead_strip" })]
		[TestCase ("--gcc_flags=-dead_strip", new string [] { "-dead_strip" })]
		[TestCase ("-gcc_flags -dead_strip", new string [] { "-dead_strip" })]
		[TestCase ("-gcc_flags=-dead_strip", new string [] { "-dead_strip" })]
		[TestCase ("--link_flags -dead_strip", new string [] { "-dead_strip" })]
		[TestCase ("--link_flags=-dead_strip", new string [] { "-dead_strip" })]
		[TestCase ("-link_flags -dead_strip", new string [] { "-dead_strip" })]
		[TestCase ("-link_flags=-dead_strip", new string [] { "-dead_strip" })]
		[TestCase ("--gcc_flags \"-dead_strip -v\"", new string [] { "-dead_strip", "-v" })]
		public void CustomLinkFlags (string input, string [] output)
		{
			var task = CreateTask<CustomParseBundlerArguments> ();
			task.ExtraArgs = input;
			ExecuteTask (task, message: input);
			Assert.That (task.CustomLinkFlags.Select (v => v.ItemSpec).ToArray (), Is.EquivalentTo (output), string.Join (" ", output));
		}

		[TestCase ("-v", "1")]
		[TestCase ("/v", "1")]
		[TestCase ("/q", "-1")]
		[TestCase ("-vvvv", "4")]
		[TestCase ("-qqq", "-3")]
		[TestCase ("", null)]
		public void Verbosity (string input, string output)
		{
			var task = CreateTask<CustomParseBundlerArguments> ();
			task.ExtraArgs = input;
			ExecuteTask (task, message: input);
			Assert.That (task.BundlerVerbosity, Is.EqualTo (output), "Equality");
		}

		[TestCase ("--nowarn", "-1")]
		[TestCase ("--nowarn:123", "123")]
		[TestCase ("--nowarn:1,2,3", "1,2,3")]
		[TestCase ("--nowarn:1 --nowarn:2", "1,2")]
		[TestCase ("/nowarn:1 --nowarn:2", "1,2")]
		[TestCase ("--nowarn:1 --nowarn", "1,-1")]
		public void NoWarn (string input, string output)
		{
			var task = CreateTask<CustomParseBundlerArguments> ();
			task.ExtraArgs = input;
			ExecuteTask (task, message: input);
			Assert.That (task.NoWarn, Is.EqualTo (output), output);
		}

		[TestCase ("--warnaserror", "-1")]
		[TestCase ("--warnaserror:123", "123")]
		[TestCase ("--warnaserror:1,2,3", "1,2,3")]
		[TestCase ("--warnaserror:1 --warnaserror:2", "1,2")]
		[TestCase ("/warnaserror:1 --warnaserror:2", "1,2")]
		[TestCase ("--warnaserror:1 --warnaserror", "1,-1")]
		public void WarnAsError (string input, string output)
		{
			var task = CreateTask<CustomParseBundlerArguments> ();
			task.ExtraArgs = input;
			ExecuteTask (task, message: input);
			Assert.That (task.WarnAsError, Is.EqualTo (output), output);
		}
	}
}
