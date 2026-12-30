// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

using NUnit.Framework;

using Xamarin.Tests;

#nullable enable

namespace Cecil.Tests {
	[TestFixture]
	[Parallelizable]
	public class ApiBaselineFreshnessTest {
		// The stable comparison line can be older than the branch's build target.
		const string StableDotNetLine = "net11.0";
		const int PageSize = 50;
		const int MaxPages = 20;

		static readonly string [] Platforms = ["iOS", "tvOS", "MacCatalyst", "macOS"];
		static readonly string [] ServiceIndexes = [
			"https://api.nuget.org/v3/index.json",
			"https://packagefeedproxy.microsoft.io/nuget/v3/index.json",
		];

		record Baseline (string Text, Version DotNet, Version Sdk, Version Package)
		{
			public (Version, Version, Version) Key => (DotNet, Sdk, Package);
		}

		[Test]
		public async Task StableReferencePacksAreCurrent ()
		{
			var config = File.ReadAllText (Path.Combine (Configuration.SourceRoot, "Make.config"));
			Baseline [] baselines;
			try {
				baselines = Platforms.Select (platform => ReadBaseline (config, platform)).ToArray ();
			} catch (InvalidDataException ex) {
				ReportFailure (config, ex.Message);
				return;
			}
			using var client = new HttpClient ();
			var errors = new List<string> ();
			foreach (var index in ServiceIndexes) {
				Baseline [] published;
				try {
					using var timeout = new CancellationTokenSource (TimeSpan.FromSeconds (20));
					var endpoint = await GetSearchEndpoint (client, index, timeout.Token);
					published = await Task.WhenAll (Platforms.Select (platform => FindLatest (client, endpoint, platform, timeout.Token)));
				} catch (Exception ex) when (ex is HttpRequestException or IOException or InvalidDataException or JsonException or OperationCanceledException) {
					errors.Add ($"{index}: {ex.Message}");
					continue;
				}

				foreach (var error in errors)
					TestContext.WriteLine ($"Skipping NuGet feed: {error}");
				var failures = new List<string> ();
				var unverified = new List<string> ();
				for (var i = 0; i < Platforms.Length; i++) {
					var current = baselines [i];
					var latest = published [i];
					var comparison = current.Key.CompareTo (latest.Key);
					if (comparison < 0)
						failures.Add ($"{Platforms [i]}: update {current.Text} to {latest.Text} in Make.config.");
					else if (comparison > 0)
						unverified.Add ($"{Platforms [i]}: configured {current.Text} is newer than the latest result {latest.Text}.");
				}
				if (failures.Count > 0)
					ReportFailure (config, string.Join (Environment.NewLine, failures));
				if (unverified.Count > 0)
					Assert.Ignore ($"API baseline verification unavailable:{Environment.NewLine}{string.Join (Environment.NewLine, unverified)}");
				return;
			}

			Assert.Ignore ($"API baseline verification unavailable:{Environment.NewLine}{string.Join (Environment.NewLine, errors)}");
		}

		static Baseline ReadBaseline (string config, string platform)
		{
			var matches = Regex.Matches (config, $@"^STABLE_NUGET_VERSION_{platform}[ \t]*=[ \t]*(?<value>net(?<dotnet>[0-9]+\.[0-9]+)_(?<sdk>[0-9]+\.[0-9]+)/(?<package>[0-9]+(?:\.[0-9]+){{2,3}}))[ \t]*\r?$", RegexOptions.Multiline);
			if (matches.Count == 1) {
				var groups = matches [0].Groups;
				if (Version.TryParse (groups ["dotnet"].Value, out var dotnet) &&
					Version.TryParse (groups ["sdk"].Value, out var sdk) &&
					Version.TryParse (groups ["package"].Value, out var package))
					return new Baseline (groups ["value"].Value, dotnet, sdk, Normalize (package));
			}
			throw new InvalidDataException ($"Expected one valid STABLE_NUGET_VERSION_{platform} in Make.config.");
		}

		static void ReportFailure (string config, string message)
		{
			var releaseBranch = Regex.Match (config, @"^NUGET_RELEASE_BRANCH[ \t]*=[ \t]*(\S+)[ \t]*\r?$", RegexOptions.Multiline);
			if (releaseBranch.Success && IsReleaseBranch (releaseBranch.Groups [1].Value))
				Assert.Fail (message);
			Assert.Inconclusive (message);
		}

		static bool IsReleaseBranch (string releaseBranch)
		{
			var branch = Environment.GetEnvironmentVariable ("BUILD_SOURCEBRANCH");
			if (string.IsNullOrEmpty (branch))
				branch = Environment.GetEnvironmentVariable ("BRANCH_NAME");
			if (string.IsNullOrEmpty (branch)) {
				var status = ExecutionHelper.Execute ("git", ["rev-parse", "--abbrev-ref", "HEAD"], out StringBuilder output, Configuration.SourceRoot, TimeSpan.FromSeconds (5));
				if (status != 0) {
					TestContext.WriteLine ($"Could not determine the current branch: {output}");
					return false;
				}
				branch = output.ToString ().Trim ();
			}
			return branch == releaseBranch || branch == $"refs/heads/{releaseBranch}";
		}

		static async Task<Uri> GetSearchEndpoint (HttpClient client, string index, CancellationToken cancellationToken)
		{
			using var response = await client.GetStreamAsync (index, cancellationToken);
			using var json = await JsonDocument.ParseAsync (response, cancellationToken: cancellationToken);
			foreach (var resource in GetArray (json.RootElement, "resources").EnumerateArray ()) {
				var type = GetString (resource, "@type");
				var address = GetString (resource, "@id");
				if (type?.Split ('/', 2) [0] == "SearchQueryService" &&
					Uri.TryCreate (address, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps && uri.Host.Length > 0)
					return uri;
			}
			throw new InvalidDataException ("The service index has no HTTPS SearchQueryService.");
		}

		static async Task<Baseline> FindLatest (HttpClient client, Uri endpoint, string platform, CancellationToken cancellationToken)
		{
			var prefix = $"Microsoft.{platform}.Ref.{StableDotNetLine}";
			var idPattern = new Regex ($@"^{Regex.Escape (prefix)}_([0-9]+\.[0-9]+)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
			var dotnet = Version.Parse (StableDotNetLine [3..]);
			var query = new UriBuilder (endpoint);
			var existingQuery = query.Query.TrimStart ('?');
			if (existingQuery.Length > 0)
				existingQuery += "&";
			Baseline? latest = null;
			for (var page = 0; page < MaxPages; page++) {
				query.Query = $"{existingQuery}q={Uri.EscapeDataString (prefix)}&prerelease=false&semVerLevel=2.0.0&skip={page * PageSize}&take={PageSize}";
				using var response = await client.GetStreamAsync (query.Uri, cancellationToken);
				using var json = await JsonDocument.ParseAsync (response, cancellationToken: cancellationToken);
				var results = GetArray (json.RootElement, "data");
				// The proxy may report zero hits even when another page is available.
				if (results.GetArrayLength () == 0)
					return latest ?? throw new InvalidDataException ($"No stable reference pack found for {prefix}.");
				foreach (var entry in results.EnumerateArray ()) {
					var id = GetString (entry, "id") ?? throw new InvalidDataException ($"Missing package ID in results for {prefix}.");
					var match = idPattern.Match (id);
					if (!match.Success)
						continue;
					var value = GetString (entry, "version") ?? throw new InvalidDataException ($"Missing version for {id}.");
					var version = Regex.Match (value, @"^([0-9]+(?:\.[0-9]+){2,3})(-[0-9A-Za-z.-]+)?(?:\+[0-9A-Za-z.-]+)?$");
					if (!version.Success || !Version.TryParse (version.Groups [1].Value, out var package))
						throw new InvalidDataException ($"Invalid version '{value}' for {id}.");
					if (version.Groups [2].Success)
						continue;
					if (!Version.TryParse (match.Groups [1].Value, out var sdk))
						throw new InvalidDataException ($"Invalid SDK band in {id}.");
					var candidate = new Baseline ($"{StableDotNetLine}_{sdk}/{value}", dotnet, sdk, Normalize (package));
					if (latest is null || candidate.Key.CompareTo (latest.Key) > 0)
						latest = candidate;
				}
			}
			throw new InvalidDataException ($"Search for {prefix} did not finish within {MaxPages} pages.");
		}

		static Version Normalize (Version version) => new Version (version.Major, version.Minor, version.Build, Math.Max (0, version.Revision));

		static JsonElement GetArray (JsonElement element, string name)
		{
			if (element.ValueKind == JsonValueKind.Object && element.TryGetProperty (name, out var value) && value.ValueKind == JsonValueKind.Array)
				return value;
			throw new InvalidDataException ($"Expected a '{name}' array in the NuGet response.");
		}

		static string? GetString (JsonElement element, string name) =>
			element.ValueKind == JsonValueKind.Object && element.TryGetProperty (name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString () : null;
	}
}
