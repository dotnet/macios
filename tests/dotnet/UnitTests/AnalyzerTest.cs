// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

namespace Xamarin.Tests {
	[TestFixture]
	public class AnalyzerTest : TestBaseClass {
		[TestCase (ApplePlatform.iOS, "iossimulator-arm64")]
		[TestCase (ApplePlatform.TVOS, "tvossimulator-arm64")]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64")]
		public void SdkLoadsAnalyzer (ApplePlatform platform, string runtimeIdentifier)
		{
			// This tests SDK analyzer integration, not APL1000 specifically: we just need an analyzer warning.
			// macOS is excluded because APL1000 uses UIKit and no other analyzer warning is available there.
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifier);

			var project = GetProjectPath ("AnalyzerTest");
			Clean (project);
			var properties = GetDefaultProperties (runtimeIdentifier);
			properties ["TestTargetFramework"] = platform.ToFramework ();
			var result = DotNet.AssertBuild (project, properties);

			var warnings = BinLog.GetBuildLogWarnings (result.BinLogPath).ToArray ();
			Assert.That (warnings.Select (v => v.Code), Does.Contain ("APL1000"), result.StandardOutput);
		}
	}
}
