// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;
using System.Xml.Linq;

using Mono.Cecil;

using Xamarin.Tests;

namespace GeneratorTests {
	[TestFixture]
	public class LocalizationTests {
		[TestCase ("cs", "cs-CZ")]
		[TestCase ("de", "de-DE")]
		[TestCase ("es", "es-ES")]
		[TestCase ("fr", "fr-FR")]
		[TestCase ("it", "it-IT")]
		[TestCase ("ja", "ja-JP")]
		[TestCase ("ko", "ko-KR")]
		[TestCase ("pl", "pl-PL")]
		[TestCase ("pt-BR", "pt-BR")]
		[TestCase ("ru", "ru-RU")]
		[TestCase ("tr", "tr-TR")]
		[TestCase ("zh-Hans", "zh-CN")]
		[TestCase ("zh-Hant", "zh-TW")]
		public void SatelliteResources (string language, string cultureName)
		{
			var manager = new ResourceManager ("bgen.Resources", typeof (BindingTouch).Assembly);
			var culture = CultureInfo.GetCultureInfo (cultureName);
			var source = ReadResources (XDocument.Load (Path.Combine (Configuration.SourceRoot, "src", "Resources.resx")));
			var entries = ReadResources (XDocument.Load (Path.Combine (Configuration.SourceRoot, "src", "TranslatedAssemblies", $"Resources.{language}.resx")));
			foreach (var platform in Configuration.GetIncludedPlatforms ()) {
				var sdkRoot = Configuration.GetSdkRoot (platform);
				foreach (var satellite in new [] {
					Path.Combine (sdkRoot, "lib", "bgen", language, "bgen.resources.dll"),
					Path.Combine (sdkRoot, "msbuild", "netstandard2.0", language, "Xamarin.MacDev.Tasks.resources.dll"),
					Path.Combine (sdkRoot, "msbuild", Configuration.DotNetTfm, language, "Xamarin.MacDev.Tasks.resources.dll"),
				}) {
					Assert.That (satellite, Does.Exist, "Installed satellite");
					using var assembly = AssemblyDefinition.ReadAssembly (satellite);
					var resource = assembly.MainModule.Resources.OfType<EmbeddedResource> ().Single (v => v.Name == $"bgen.Resources.{language}.resources");
					using var stream = resource.GetResourceStream ();
					using var reader = new ResourceReader (stream);
					var installedEntries = reader.Cast<DictionaryEntry> ().ToDictionary (v => (string) v.Key, v => (string?) v.Value);
					Assert.That (installedEntries.Keys, Is.EquivalentTo (entries.Keys), $"Installed resource keys: {satellite}");
					foreach (var entry in entries)
						Assert.That (installedEntries [entry.Key], Is.EqualTo (entry.Value), $"Installed resource: {satellite}: {entry.Key}");
				}
			}

			using var resources = manager.GetResourceSet (CultureInfo.GetCultureInfo (language), true, false)
				?? throw new InvalidOperationException ($"Missing bgen satellite resources for {language}.");

			foreach (var entry in entries) {
				Assert.That (resources.GetString (entry.Key), Is.EqualTo (entry.Value), $"{language}: {entry.Key}");
				Assert.That (manager.GetString (entry.Key, culture), Is.EqualTo (entry.Value), $"{cultureName}: {entry.Key}");
			}

			foreach (var entry in source) {
				if (!entries.ContainsKey (entry.Key))
					Assert.That (manager.GetString (entry.Key, culture), Is.EqualTo (entry.Value), $"English fallback: {cultureName}: {entry.Key}");
			}
		}

		static Dictionary<string, string> ReadResources (XDocument document)
		{
			return document.Descendants ("data").ToDictionary (
				v => v.Attribute ("name")?.Value ?? throw new InvalidOperationException ("Missing resource name."),
				v => v.Element ("value")?.Value ?? throw new InvalidOperationException ("Missing resource value."));
		}
	}
}
