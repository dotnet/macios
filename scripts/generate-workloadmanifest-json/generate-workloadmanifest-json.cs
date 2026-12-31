// arguments are: <platform> <outputPath>

using System.IO;
using System.Xml;

var expectedArgumentCount = 11;
if (args.Length != expectedArgumentCount) {
	Console.WriteLine ($"Need {expectedArgumentCount} arguments, got {args.Length}");
	return 1;
}

var argumentIndex = 0;
var platform = args [argumentIndex++];
var version = args [argumentIndex++];
var net8Version = args [argumentIndex++];
var runtimeIdentifiers = args [argumentIndex++].Split (new char [] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
var outputPath = args [argumentIndex++];
var windowsPlatforms = args [argumentIndex++].Split (new char [] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
var hasWindows = Array.IndexOf (windowsPlatforms, platform) >= 0;
var currentApiVersion = args [argumentIndex++];
var supportedApiVersions = args [argumentIndex++].Split (new char [] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
var versionsPropsPath = args [argumentIndex++];
var ridNoArch = args [argumentIndex++];
var appleManifestVersion = args [argumentIndex++];

var platformLowerCase = platform.ToLowerInvariant ();
string [] runtimeWorkloadIdentifiers = platform switch {
	"iOS" => ["ios-arm64", "iossimulator-arm64", "iossimulator-x64"],
	"tvOS" => ["tvos-arm64", "tvossimulator-arm64", "tvossimulator-x64"],
	"MacCatalyst" => ["maccatalyst-arm64", "maccatalyst-x64"],
	_ => [],
};

var allApiVersions = new List<string> (supportedApiVersions);
allApiVersions = allApiVersions.Select (v => v.Replace ('-', '_')).ToList ();

var versionsPropsTable = File.ReadAllLines (versionsPropsPath).
				Where (v => v.Count (f => f == '>') > 1).
				Select (v => {
					var split = v.Trim ().Split (new char [] { '<', '>', '/' }, StringSplitOptions.RemoveEmptyEntries);
					var name = split [0];
					var value = split [1];
					return new Tuple<string, string> (name, value);
				}).
				ToDictionary (v => v.Item1, v => v.Item2, StringComparer.OrdinalIgnoreCase);

var sortedAllApiVersions = allApiVersions.
				Select (v => {
					v = v.Replace ("net", "");
					v = v [0..v.IndexOf ('_')];
					return v;
				}).
				Select (Version.Parse).
				Distinct ().
				OrderBy (v => v).
				ToArray ();
var latestDotNetVersion = sortedAllApiVersions.Last ().Major;
var useLibraryPacks = latestDotNetVersion >= 12;
var sdkApiVersions = allApiVersions.Where (v => Version.Parse (v.Split ('_') [0].Replace ("net", "")).Major < 12).ToArray ();
if (!useLibraryPacks)
	sdkApiVersions = allApiVersions.ToArray ();
var libraryPacks = new List<string> ();
if (useLibraryPacks) {
	var tfm = currentApiVersion.Split ('_') [0];
	var api = currentApiVersion.Split ('_') [1];
	libraryPacks.Add ($"Microsoft.{platform}");
	libraryPacks.Add ($"Microsoft.{platform}.{tfm}");
	libraryPacks.Add ($"Microsoft.{platform}.{tfm}.Ref.{api}");
	foreach (var rid in runtimeIdentifiers)
		libraryPacks.Add ($"Microsoft.{platform}.{tfm}.Runtime.{rid}.{api}");
	if (hasWindows)
		libraryPacks.Add ($"Microsoft.{platform}.{tfm}.Windows");
}

var failed = false;
using (TextWriter writer = new StreamWriter (outputPath)) {
	writer.WriteLine ($"{{");
	writer.WriteLine ($"	\"version\": \"{version}\",");
	if (useLibraryPacks && (platform == "iOS" || platform == "tvOS")) {
		writer.WriteLine ($"	\"depends-on\": {{ \"Microsoft.NET.Sdk.Apple\": \"{appleManifestVersion}\" }},");
	}
	writer.WriteLine ($"	\"workloads\": {{");
	writer.WriteLine ($"		\"{platformLowerCase}\": {{");
	writer.WriteLine ($"			\"description\": \".NET SDK Workload for building {platform} applications.\",");
	writer.WriteLine ($"			\"packs\": [");
	foreach (var package in libraryPacks)
		writer.WriteLine ($"				\"{package}\",");
	foreach (var tfm in sdkApiVersions) {
		writer.WriteLine ($"				\"Microsoft.{platform}.Sdk.{(tfm == "net8.0" ? "net8" : tfm)}\",");
	}
	if (hasWindows) {
		foreach (var tfm in sdkApiVersions) {
			writer.WriteLine ($"				\"Microsoft.{platform}.Windows.Sdk.Aliased.{(tfm == "net8.0" ? "net8" : tfm)}\",");
		}
	}
	if (!useLibraryPacks) {
		writer.WriteLine ($"				\"Microsoft.{platform}.Ref.{currentApiVersion}\",");
		writer.WriteLine ($"				\"Microsoft.{platform}.Runtime.{ridNoArch}.{currentApiVersion}\",");
		foreach (var rid in runtimeIdentifiers) {
			writer.WriteLine ($"				\"Microsoft.{platform}.Runtime.{rid}.{currentApiVersion}\",");
		}
	}
	foreach (var dotnetVersion in sortedAllApiVersions) {
		writer.WriteLine ($"				\"Microsoft.NET.Runtime.MonoTargets.Sdk.net{dotnetVersion.Major}\",");
		if (platform != "macOS") {
			// Runtime targets import every compiler SDK on macOS, including for CoreCLR and arm64-only builds.
			foreach (var rid in runtimeWorkloadIdentifiers) {
				writer.WriteLine ($"				\"Microsoft.NETCore.App.Runtime.AOT.Cross.net{dotnetVersion.Major}.{rid}\",");
			}
		}
		if (platform != "macOS" && dotnetVersion.Major < 11) {
			writer.WriteLine ($"				\"Microsoft.NET.Runtime.MonoAOTCompiler.Task.net{dotnetVersion.Major}\",");
			foreach (var rid in runtimeWorkloadIdentifiers) {
				writer.WriteLine ($"				\"Microsoft.NETCore.App.Runtime.Mono.net{dotnetVersion.Major}.{rid}\",");
			}
		}
	}
	writer.WriteLine ($"				\"Microsoft.{platform}.Templates.net9\"");
	if (useLibraryPacks && (platform == "iOS" || platform == "tvOS")) {
		writer.WriteLine ($"			],");
		writer.WriteLine ($"			\"extends\": [ \"microsoft-net-sdk-apple-tools\" ]");
	} else {
		writer.WriteLine ($"			]");
	}
	writer.WriteLine ($"		}},");
	writer.WriteLine ($"	}},");
	writer.WriteLine ($"	\"packs\": {{");
	foreach (var package in libraryPacks) {
		writer.WriteLine ($"		\"{package}\": {{");
		writer.WriteLine ($"			\"kind\": \"library\",");
		writer.WriteLine ($"			\"version\": \"{version}\"");
		writer.WriteLine ($"		}},");
	}
	foreach (var tfmVersion in sdkApiVersions) {
		string? apiVersion = null;
		var tfm = tfmVersion;
		if (tfm == currentApiVersion) {
			apiVersion = version;
		} else if (tfm == "net8.0") {
			apiVersion = net8Version;
		} else {
			var propsPackageName = $"Microsoft{platform}Sdk" + tfm.Replace ("-", "").Replace (".", "") + "PackageVersion";
			if (!versionsPropsTable.TryGetValue (propsPackageName, out apiVersion)) {
				Console.Error.WriteLine ($"❌ Unable to find a package version for {platform}/{tfm} in {versionsPropsPath}. Package name: {propsPackageName}");
				apiVersion = "?";
				failed = true;
			}
		}
		writer.WriteLine ($"		\"Microsoft.{platform}.Sdk.{(tfm == "net8.0" ? "net8" : tfm)}\": {{");
		writer.WriteLine ($"			\"kind\": \"sdk\",");
		writer.WriteLine ($"			\"version\": \"{apiVersion}\",");
		if (tfm == "net8.0") {
			writer.WriteLine ($"			\"alias-to\": {{");
			writer.WriteLine ($"				\"any\": \"Microsoft.{platform}.Sdk\"");
			writer.WriteLine ($"			}}");
		}
		writer.WriteLine ($"		}},");
		if (hasWindows) {
			writer.WriteLine ($"		\"Microsoft.{platform}.Windows.Sdk.Aliased.{(tfm == "net8.0" ? "net8" : tfm)}\": {{");
			writer.WriteLine ($"			\"kind\": \"sdk\",");
			writer.WriteLine ($"			\"version\": \"{apiVersion}\",");
			writer.WriteLine ($"			\"alias-to\": {{");
			if (tfm == "net8.0") {
				writer.WriteLine ($"				\"win-x64\": \"Microsoft.{platform}.Windows.Sdk\",");
				writer.WriteLine ($"				\"win-x86\": \"Microsoft.{platform}.Windows.Sdk\",");
				writer.WriteLine ($"				\"win-arm64\": \"Microsoft.{platform}.Windows.Sdk\",");
			} else {
				writer.WriteLine ($"				\"win-x64\": \"Microsoft.{platform}.Windows.Sdk.{tfm}\",");
				writer.WriteLine ($"				\"win-x86\": \"Microsoft.{platform}.Windows.Sdk.{tfm}\",");
				writer.WriteLine ($"				\"win-arm64\": \"Microsoft.{platform}.Windows.Sdk.{tfm}\",");
			}
			writer.WriteLine ($"			}}");
			writer.WriteLine ($"		}},");
		}
	}
	if (!useLibraryPacks) {
		writer.WriteLine ($"		\"Microsoft.{platform}.Ref.{currentApiVersion}\": {{");
		writer.WriteLine ($"			\"kind\": \"framework\",");
		writer.WriteLine ($"			\"version\": \"{version}\"");
		writer.WriteLine ($"		}},");
		writer.WriteLine ($"		\"Microsoft.{platform}.Runtime.{ridNoArch}.{currentApiVersion}\": {{");
		writer.WriteLine ($"			\"kind\": \"framework\",");
		writer.WriteLine ($"			\"version\": \"{version}\"");
		writer.WriteLine ($"		}},");
		foreach (var rid in runtimeIdentifiers) {
			writer.WriteLine ($"		\"Microsoft.{platform}.Runtime.{rid}.{currentApiVersion}\": {{");
			writer.WriteLine ($"			\"kind\": \"framework\",");
			writer.WriteLine ($"			\"version\": \"{version}\"");
			writer.WriteLine ($"		}},");
		}
	}
	writer.WriteLine ($"		\"Microsoft.{platform}.Templates.net9\": {{");
	writer.WriteLine ($"			\"kind\": \"template\",");
	writer.WriteLine ($"			\"version\": \"{version}\",");
	writer.WriteLine ($"			\"alias-to\": {{");
	writer.WriteLine ($"				\"any\": \"Microsoft.{platform}.Templates\",");
	writer.WriteLine ($"			}}");
	writer.WriteLine ($"		}}");
	writer.WriteLine ($"	}}");
	writer.WriteLine ($"}}");
}

return failed ? 1 : 0;
