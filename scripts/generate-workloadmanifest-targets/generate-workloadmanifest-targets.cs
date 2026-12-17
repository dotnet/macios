// arguments are: <platform> <outputPath>

using System.IO;
using System.Xml;

var expectedArgumentCount = 8;
if (args.Length != expectedArgumentCount) {
	Console.WriteLine ($"Need {expectedArgumentCount} arguments, got {args.Length}");
	return 1;
}

var argumentIndex = 0;
var platform = args [argumentIndex++];
var outputPath = args [argumentIndex++];
var windowsPlatforms = args [argumentIndex++].Split (new char [] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
var hasWindows = Array.IndexOf (windowsPlatforms, platform) >= 0;
var currentApiVersion = args [argumentIndex++];
var supportedApiVersions = args [argumentIndex++].Split (' ', StringSplitOptions.RemoveEmptyEntries);
var betaApiVersions = args [argumentIndex++].Split (' ', StringSplitOptions.RemoveEmptyEntries);
var packageVersion = args [argumentIndex++];
var runtimeIdentifiers = args [argumentIndex++].Replace (' ', ';');

var platformLowerCase = platform.ToLowerInvariant ();

var supportedTFMs = new List<string> ();
supportedTFMs.AddRange (supportedApiVersions.Select (v => v.Replace ('-', '_')));
supportedTFMs.Sort ();

var betaTFMs = betaApiVersions.Select (v => v.Replace ('-', '_')).OrderBy (v => v).ToList ();

var supportedTFVs = new List<string> ();

var tfmToTpvAndTfv = new Func<string, (string Tfv, string Tpv)> (tfm => {
	var tfv = tfm.Replace ("net", "");
	var sep = tfv.IndexOfAny (new char [] { '-', '_' });
	var tpv = "";
	if (sep >= 0) {
		tpv = tfv.Substring (sep + 1);
		tfv = tfv.Substring (0, sep);
	}
	return (tfv, tpv);
});

// Validate that every beta api version must also be a supported api version
var unsupportedBetaVersions = betaApiVersions.Except (supportedApiVersions);
if (unsupportedBetaVersions.Any ()) {
	Console.WriteLine ($"The variable BETA_API_VERSIONS_{platform.ToUpperInvariant ()} contains values not in SUPPORTED_API_VERSIONS_{platform.ToUpperInvariant ()}: {string.Join (", ", unsupportedBetaVersions)}");
	return 1;
}

// Find the latest TFM for each major .NET version, except beta versions.
// We import the workload for this TFM if there's no TPV specified in the TargetFramework.
var groupedByMajorDotNetVersion = supportedTFMs.
										Except (betaTFMs).
										Where (v => v.IndexOfAny (new char [] { '-', '_' }) >= 0).
										GroupBy (v => v.Split (new char [] { '-', '_' }) [0]);
var highestTpvPerMajorDotNet = groupedByMajorDotNetVersion.
			Select (gr => {
				var max = gr.OrderByDescending (el => {
					var rv = tfmToTpvAndTfv (el);
					return float.Parse (rv.Tpv, System.Globalization.CultureInfo.InvariantCulture);
				}).First ();
				return max;
			}).
			ToHashSet ();
var lowestTpvPerMajorDotNet = groupedByMajorDotNetVersion.
			Select (gr => {
				var min = gr.OrderBy (el => {
					var rv = tfmToTpvAndTfv (el);
					return float.Parse (rv.Tpv, System.Globalization.CultureInfo.InvariantCulture);
				}).First ();
				return min;
			}).
			ToHashSet ();

using (var writer = new StreamWriter (outputPath)) {
	writer.WriteLine ($"<Project>");
	writer.WriteLine ($"	<!-- Load the correct workload depending on the TargetPlatformVersion -->");
	foreach (var tfm in supportedTFMs) {
		var parsed = tfmToTpvAndTfv (tfm);
		var tfv = parsed.Tfv;
		var tpv = parsed.Tpv;
		supportedTFVs.Add (tfv);
		var workloadVersion = tfm;
		if (Version.Parse (tfv).Major >= 12)
			continue;
		if (int.Parse (tfv.Split ('.') [0]) >= 10 && lowestTpvPerMajorDotNet.TryGetValue (tfm, out var lowest) && lowest.Split ('_') [1] == tpv) {
			writer.WriteLine ($"	<ImportGroup Condition=\" '$(TargetPlatformIdentifier)' == '{platform}' And '$(UsingAppleNETSdk)' != 'true' And $([MSBuild]::VersionEquals($(TargetFrameworkVersion), '{tfv}')) And ('$(TargetPlatformVersion)' == '{tpv}' Or ('$(TargetPlatformVersion)' == '' And '$(OutputType)' == 'Library' And '$(IsAppExtension)' != 'true' And '$(UseFloatingTargetPlatformVersion)' != 'true' And '$(BundleOriginalResources)' != 'false'))\">");
		} else {
			writer.WriteLine ($"	<ImportGroup Condition=\" '$(TargetPlatformIdentifier)' == '{platform}' And '$(UsingAppleNETSdk)' != 'true' And $([MSBuild]::VersionEquals($(TargetFrameworkVersion), '{tfv}')) And '$(TargetPlatformVersion)' == '{tpv}'\">");
		}
		writer.WriteLine ($"		<Import Project=\"Sdk.props\" Sdk=\"Microsoft.{platform}.Sdk.{workloadVersion}\" />");
		if (hasWindows)
			writer.WriteLine ($"		<Import Project=\"Sdk.props\" Sdk=\"Microsoft.{platform}.Windows.Sdk.Aliased.{tfm}\" Condition=\" $([MSBuild]::IsOSPlatform('windows'))\" />");
		writer.WriteLine ($"	</ImportGroup>");
		writer.WriteLine ();
	}

	writer.WriteLine ($"	<!-- If no TargetPlatformVersion is specified, load a default workload depending on the target framework version, and that workload will validate the TargetPlatformVersion value and show an error if applicable -->");
	foreach (var tfm in highestTpvPerMajorDotNet) {
		var parsed = tfmToTpvAndTfv (tfm);
		var tfv = parsed.Tfv;
		var tpv = parsed.Tpv;
		var workloadVersion = tfm;

		if (Version.Parse (tfv).Major >= 12) {
			writer.WriteLine ($"	<PropertyGroup Condition=\" '$(TargetPlatformIdentifier)' == '{platform}' And $([MSBuild]::VersionEquals($(TargetFrameworkVersion), '{tfv}')) \">");
			writer.WriteLine ($"		<Microsoft{platform}PackageVersion>{packageVersion}</Microsoft{platform}PackageVersion>");
			writer.WriteLine ($"		<TargetPlatformIdentifier>{platform}</TargetPlatformIdentifier>");
			writer.WriteLine ($"		<TargetPlatformSupported>true</TargetPlatformSupported>");
			writer.WriteLine ($"		<TargetPlatformVersion Condition=\" '$(TargetPlatformVersion)' == '' \">{tpv}</TargetPlatformVersion>");
			writer.WriteLine ($"		<EffectiveTargetPlatformVersion Condition=\" '$(EffectiveTargetPlatformVersion)' == '' \">$(TargetPlatformVersion)</EffectiveTargetPlatformVersion>");
			writer.WriteLine ($"		<RuntimeIdentifiers Condition=\" '$(ExcludeRestorePackageImports)' == 'true' And '$(RuntimeIdentifier)' == '' And '$(RuntimeIdentifiers)' == '' And ('$(OutputType)' == 'Exe' Or '$(IsAppExtension)' == 'true') \">{runtimeIdentifiers}</RuntimeIdentifiers>");
			// The platform package's build files aren't imported during restore, so set the properties restore needs here too.
			writer.WriteLine ($"		<_RuntimeIdentifierUsesAppHost>false</_RuntimeIdentifierUsesAppHost>");
			writer.WriteLine ($"		<UseAppHost>false</UseAppHost>");
			writer.WriteLine ($"		<_RequiresILLinkPack Condition=\" '$(_RequiresILLinkPack)' == '' \">true</_RequiresILLinkPack>");
			writer.WriteLine ($"		<PublishAotUsingRuntimePack Condition=\" '$(PublishAot)' == 'true' \">true</PublishAotUsingRuntimePack>");
			if (platform != "macOS")
				writer.WriteLine ($"		<PublishReadyToRun Condition=\" '$(PublishReadyToRun)' == '' And ('$(PublishAot)' != 'true' Or '$(_IsPublishing)' != 'true') \">true</PublishReadyToRun>");
			writer.WriteLine ($"	</PropertyGroup>");
			// The platform package lists the supported versions, but it isn't used if the TargetPlatformVersion is invalid, so list them here too to get the correct error.
			writer.WriteLine ($"	<ItemGroup Condition=\" '$(TargetPlatformIdentifier)' == '{platform}' And $([MSBuild]::VersionEquals($(TargetFrameworkVersion), '{tfv}')) And '$(UsingApplePackageSdk)' != 'true' \">");
			writer.WriteLine ($"		<SdkSupportedTargetPlatformVersion Include=\"{tpv}\" />");
			writer.WriteLine ($"	</ItemGroup>");
			writer.WriteLine ($"	<Target Name=\"_Check{platform}PackageReference\" BeforeTargets=\"_CheckForInvalidConfigurationAndPlatform\" DependsOnTargets=\"_CheckForInvalidTargetPlatformVersion\" Condition=\" '$(TargetPlatformIdentifier)' == '{platform}' And $([MSBuild]::VersionEquals($(TargetFrameworkVersion), '{tfv}')) And '$(UsingApplePackageSdk)' != 'true' \">");
			writer.WriteLine ($"		<Error Text=\"A PackageReference to Microsoft.{platform} is required for .NET {tfv}. Add a reference to Microsoft.{platform} version $(Microsoft{platform}PackageVersion).\" />");
			writer.WriteLine ($"	</Target>");
			writer.WriteLine ();
			continue;
		}

		writer.WriteLine ($"	<ImportGroup Condition=\" '$(TargetPlatformIdentifier)' == '{platform}' And '$(UsingAppleNETSdk)' != 'true' And $([MSBuild]::VersionEquals($(TargetFrameworkVersion), '{tfv}'))\">");
		writer.WriteLine ($"		<Import Project=\"Sdk.props\" Sdk=\"Microsoft.{platform}.Sdk.{workloadVersion}\" />");
		if (hasWindows)
			writer.WriteLine ($"		<Import Project=\"Sdk.props\" Sdk=\"Microsoft.{platform}.Windows.Sdk.Aliased.{tfm}\" Condition=\" $([MSBuild]::IsOSPlatform('windows'))\" />");
		writer.WriteLine ($"	</ImportGroup>");
		writer.WriteLine ();
	}

	writer.WriteLine ($"	<!-- Detect if the target framework version is outside our supported range, and show the corresponding error -->");
	var earliestSupportedTFV = supportedTFVs.Select (v => Version.Parse (v)).OrderBy (v => v).First ();
	var latestSupportedTFV = supportedTFVs.Select (v => Version.Parse (v)).OrderBy (v => v).Last ();
	var legacyApiVersion = supportedTFMs.LastOrDefault (v => Version.Parse (tfmToTpvAndTfv (v).Tfv).Major < 12) ?? currentApiVersion;
	writer.WriteLine ($"	<ImportGroup Condition=\" '$(TargetPlatformIdentifier)' == '{platform}' And '$(UsingAppleNETSdk)' != 'true'\">");
	writer.WriteLine ($"		<Import Project=\"Sdk-eol.props\" Sdk=\"Microsoft.{platform}.Sdk.{legacyApiVersion}\" Condition=\" $([MSBuild]::VersionLessThan($(TargetFrameworkVersion), '{earliestSupportedTFV}'))\" />");
	writer.WriteLine ($"		<Import Project=\"Sdk.props\" Sdk=\"Microsoft.{platform}.Sdk.{legacyApiVersion}\" Condition=\" $([MSBuild]::VersionGreaterThan($(TargetFrameworkVersion), '{latestSupportedTFV}'))\" />");
	writer.WriteLine ($"	</ImportGroup>");
	writer.WriteLine ();
	writer.WriteLine ($"	<ItemGroup Condition=\" '$(TargetFrameworkIdentifier)' == '.NETCoreApp' and $([MSBuild]::VersionGreaterThanOrEquals($(TargetFrameworkVersion), '6.0')) \">");
	writer.WriteLine ($"		<SdkSupportedTargetPlatformIdentifier Include=\"{platformLowerCase}\" DisplayName=\"{platform}\" />");
	writer.WriteLine ($"	</ItemGroup>");

	writer.WriteLine ($"</Project>");
	writer.WriteLine ();
}

return 0;
