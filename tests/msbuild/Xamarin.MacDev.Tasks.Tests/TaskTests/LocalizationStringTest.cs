using System;
using System.IO;
using System.Reflection;
using Microsoft.Build.Construction;
using Microsoft.Build.Evaluation;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;
using NUnit.Framework;
using System.Globalization;
using System.Threading;
using System.Collections.Generic;
using Xamarin.Localization.MSBuild;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Xamarin.Tests;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class LocalizationStringTest : TestBase {
		[TestCase ("cs-CZ", "došlo k chybě: neznámý formát image")]
		[TestCase ("de-DE", "Unbekanntes Imageformat.")]
		[TestCase ("en-US", "Unknown image format.")]
		[TestCase ("es-ES", "formato de imagen desconocido.")]
		[TestCase ("fr-FR", "format d'image inconnu.")]
		[TestCase ("it-IT", "Formato immagine sconosciuto.")]
		[TestCase ("ja-JP", "の読み込みでエラーが発生しました: 画像の形式が不明です。")]
		[TestCase ("ko-KR", "을(를) 로드하는 동안 오류 발생: 알 수 없는 이미지 형식입니다.")]
		[TestCase ("pl-PL", "nieznany format obrazu.")]
		[TestCase ("pt-BR", "formato de imagem desconhecido.")]
		[TestCase ("ru-RU", "неизвестный формат изображения.")]
		[TestCase ("tr-TR", "yüklenirken hata oluştu: Görüntü biçimi bilinmiyor.")]
		[TestCase ("zh-CN", "时出错: 未知图像格式")]
		[TestCase ("zh-TW", "時發生錯誤: 未知的映像格式。")]
		public void AllSupportedTranslations (string culture, string errorMessage)
		{
			CultureInfo originalUICulture = Thread.CurrentThread.CurrentUICulture;
			CultureInfo originalCulture = Thread.CurrentThread.CurrentCulture;
			CultureInfo newCulture;
			try {
				newCulture = new CultureInfo (culture);
				Thread.CurrentThread.CurrentUICulture = newCulture;
				var task = CreateTask<CollectITunesArtwork> ();
				task.ITunesArtwork = new TaskItem [] { new TaskItem (Assembly.GetExecutingAssembly ().Location) };

				ExecuteTask (task, 1);
				bool isTranslated = Engine.Logger.ErrorEvents [0].Message?.Contains (errorMessage) == true;
				Assert.That (isTranslated, Is.True, $"Should contain \"{errorMessage}\", but instead has value: \"{Engine.Logger.ErrorEvents [0].Message}\"");
			} finally {
				Thread.CurrentThread.CurrentUICulture = originalUICulture;
				Thread.CurrentThread.CurrentCulture = originalCulture;
			}
		}

		[TestCase ("cs-CZ")]
		[TestCase ("de-DE")]
		[TestCase ("es-ES")]
		[TestCase ("fr-FR")]
		[TestCase ("it-IT")]
		[TestCase ("ja-JP")]
		[TestCase ("ko-KR")]
		[TestCase ("pl-PL")]
		[TestCase ("pt-BR")]
		[TestCase ("ru-RU")]
		[TestCase ("tr-TR")]
		[TestCase ("zh-CN")]
		[TestCase ("zh-TW")]
		public void SpecificErrorTranslation (string culture)
		{
			// insert which error code you'd like to test
			string errorCode = "E0007";
			CultureInfo originalUICulture = Thread.CurrentThread.CurrentUICulture;
			CultureInfo originalCulture = Thread.CurrentThread.CurrentCulture;

			try {
				Assert.That (string.IsNullOrEmpty (errorCode), Is.False, "Error code is null or empty");
				string? englishError = TranslateError ("en-US", errorCode);
				string? newCultureError = TranslateError (culture, errorCode);

				Assert.That (newCultureError, Is.Not.EqualTo (englishError), $"\"{errorCode}\" is not translated in {culture}.");
			} catch (NullReferenceException) {
				Assert.Fail ($"Error code \"{errorCode}\" was not found");
			} finally {
				Thread.CurrentThread.CurrentUICulture = originalUICulture;
				Thread.CurrentThread.CurrentCulture = originalCulture;
			}
		}

		private string? TranslateError (string culture, string errorCode)
		{
			CultureInfo cultureInfo = new CultureInfo (culture);
			Thread.CurrentThread.CurrentUICulture = cultureInfo;
			PropertyInfo? propertyInfo = typeof (MSBStrings).GetProperty (errorCode);
			return (string?) propertyInfo?.GetValue (null, null);
		}

		readonly string [] ignoreList = {
			"ResourceManager",
			"Culture",
		};

		[Test]
		public void UpdatedResources ()
		{
			var resxPath = Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Localization.MSBuild", "MSBStrings.resx");
			var xml = XDocument.Load (resxPath);
			var resxNames = xml.Root?.Descendants ().Where (n => n.Name == "data").Select (n => n.Attribute ("name")?.Value ?? "") ?? Enumerable.Empty<string> ();
			var resxHashSet = new HashSet<string> (resxNames);
			var resourceNames = typeof (MSBStrings).GetProperties ().Select (s => s.Name);
			var resourceHashSet = new HashSet<string> (resourceNames);

			var errorsNotInResources = string.Join (" ", resxHashSet.Where (n => !resourceHashSet.Contains (n) && !ignoreList.Contains (n)));
			var errorsNotInResx = string.Join (" ", resourceHashSet.Where (n => !resxHashSet.Contains (n) && !ignoreList.Contains (n)));

			Assert.That (errorsNotInResources, Is.Empty, $"The following error(s) were found in MSBStrings.resx but not through the MSBStrings resource. Try to recompile the msbuild project and then the test project\n{errorsNotInResources}");
			Assert.That (errorsNotInResx, Is.Empty, $"The following error(s) were found in the MSBStrings resource but not in MSBStrings.resx. Try to recompile the msbuild project and then the test project\n{errorsNotInResx}");
		}

		[TestCase ("msbuild/Xamarin.Localization.MSBuild/MSBStrings.resx", true)]
		[TestCase ("tools/mtouch/Errors.resx", false)]
		public void ResourcesAreUniqueAndSorted (string relativePath, bool sortAlphabetically)
		{
			var resxPath = Path.Combine (Configuration.RootPath, relativePath);
			ResxAssertions.AssertEntriesAreUniqueAndSorted (resxPath, sortAlphabetically);
		}

		[TestCase ("E0191", true, "MT0191")]
		[TestCase ("W7260", false, "MT7260")]
		public void MacDevMessageLogsDiagnosticCodes (string resourceName, bool error, string expectedCode)
		{
			var task = CreateTask<MacDevMessage> ();
			task.ResourceName = resourceName;
			task.Error = error;
			task.Warning = !error;
			task.FormatArguments = [new TaskItem ("iOS"), new TaskItem ("1.0"), new TaskItem ("27.0"), new TaskItem ("26.0")];

			ExecuteTask (task, error ? 1 : 0);

			var code = error ? Engine.Logger.ErrorEvents.Single ().Code : Engine.Logger.WarningsEvents.Single ().Code;
			Assert.That (code, Is.EqualTo (expectedCode));
		}

		[TestCase ("")]
		[TestCase (@"Assets\Images;Other/Images")]
		public void MacDevMessageFormatsMetadataArguments (string resourcePrefix)
		{
			var error = BuildDiagnosticTarget ("msbuild/Xamarin.Shared/Xamarin.Shared.targets", "_ValidateResourcePrefixCount", new Dictionary<string, string> {
				{ "_ResourcePrefixCount", "4" },
				{ "_ResourcePrefix", resourcePrefix },
			});

			Assert.That (error.Code, Is.EqualTo ("MT7257"));
			Assert.That (error.Message, Is.EqualTo ($"AppBundleResourcePrefix supports up to 3 semicolon-separated paths, but 4 were specified: '{resourcePrefix}'. Please reduce the number of resource prefix paths."));
		}

		[Test]
		public void MacDevMessagePreservesEmptyMiddleArgument ()
		{
			var error = BuildDiagnosticTarget ("dotnet/targets/Xamarin.Shared.Sdk.targets", "_ComputePublishTrimmed", new Dictionary<string, string> {
				{ "_PlatformName", "macOS" },
				{ "_PublishTrimmedError", "true" },
				{ "PublishTrimmed", "" },
			});

			Assert.That (error.Code, Is.EqualTo ("MT7245"));
			Assert.That (error.Message, Is.EqualTo ("macOS projects do not support setting 'PublishTrimmed' to any value (current value: ). Use the 'LinkMode' property to configure trimming behavior instead."));
		}

		BuildErrorEventArgs BuildDiagnosticTarget (string targetsPath, string target, Dictionary<string, string> properties)
		{
			var root = ProjectRootElement.Create (Engine.ProjectCollection);
			var propertyGroup = root.AddPropertyGroup ();
			propertyGroup.AddProperty ("_TaskAssemblyName", typeof (MacDevMessage).Assembly.Location);
			foreach (var property in properties)
				propertyGroup.AddProperty (property.Key, property.Value);
			root.AddImport (Path.Combine (Configuration.RootPath, targetsPath));
			var project = new Project (root, null, null, Engine.ProjectCollection);
			var logger = new DiagnosticLogger ();

			Assert.That (project.Build (target, new [] { logger }), Is.False, "Expected the diagnostic target to fail");
			Assert.That (logger.Errors, Has.Count.EqualTo (1), string.Join ("\n", logger.Errors.Select (v => v.Message)));
			return logger.Errors [0];
		}

		class DiagnosticLogger : Microsoft.Build.Utilities.Logger {
			public List<BuildErrorEventArgs> Errors { get; } = [];

			public override void Initialize (IEventSource eventSource)
			{
				eventSource.ErrorRaised += (sender, e) => Errors.Add (e);
			}
		}
	}
}
