// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

namespace Xamarin.Tests {
	[TestFixture]
	public class AnalyzerTest : TestBaseClass {
		[TestCase (ApplePlatform.iOS, "iossimulator-arm64")]
		[TestCase (ApplePlatform.TVOS, "tvossimulator-arm64")]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64")]
		[TestCase (ApplePlatform.MacOSX, "osx-arm64")]
		public void SdkLoadsAnalyzer (ApplePlatform platform, string runtimeIdentifier)
		{
			// This tests SDK analyzer integration, not APL1000/APL1001/APL1002 specifically: we just need an analyzer warning.
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifier);

			var project = GetProjectPath ("AnalyzerTest");
			Clean (project);
			var properties = GetDefaultProperties (runtimeIdentifier);
			properties ["TestTargetFramework"] = platform.ToFramework ();
			var result = DotNet.AssertBuild (project, properties);

			var warnings = BinLog.GetBuildLogWarnings (result.BinLogPath).ToArray ();
			if (platform == ApplePlatform.MacOSX) {
				Assert.That (warnings.Select (v => v.Code), Does.Contain ("APL1001"), result.StandardOutput);
				Assert.That (warnings.Select (v => v.Code), Does.Contain ("APL1002"), result.StandardOutput);
			} else {
				Assert.That (warnings.Select (v => v.Code), Does.Contain ("APL1000"), result.StandardOutput);
			}
		}
	}
}
