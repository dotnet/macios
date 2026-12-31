// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

using NUnit.Framework;

using Xamarin.Tests;
using Xamarin.Utils;

#nullable enable

namespace Cecil.Tests {
	[TestFixture]
	[Parallelizable]
	public class ApiBaselineFreshnessTest {
		const int PageSize = 50;
		const int MaxPages = 20;
		const string NuGetServiceIndex = "https://api.nuget.org/v3/index.json";

		static readonly string [] ServiceIndexes = [
			NuGetServiceIndex,
			"https://packagefeedproxy.microsoft.io/nuget/v3/index.json",
		];

		record Baseline (string Text, Version DotNet, Version Sdk, Version Package) {
			public (Version, Version, Version) Key => (DotNet, Sdk, Package);
		}

		[Test]
		public async Task StableReferencePacksAreCurrent ()
		{
			Configuration.IgnoreIfAnyIgnoredPlatforms ();
			var platforms = Configuration.GetIncludedPlatforms ().Select (platform => platform.AsString ()).ToArray ();
			var dotnetTfm = Configuration.DotNetTfm;
			var dotnetVersion = Configuration.DotNetVersion;
			Baseline [] baselines;
			try {
				baselines = platforms.Select (ReadBaseline).ToArray ();
			} catch (InvalidDataException ex) {
				ReportFailure (ex.Message);
				return;
			}

			// Query all feeds at the same time, so that an unreachable feed doesn't delay the others.
			using var client = new HttpClient ();
			using var timeout = new CancellationTokenSource (TimeSpan.FromSeconds (20));
			var feeds = await Task.WhenAll (ServiceIndexes.Select (index => QueryFeed (client, index, platforms, dotnetTfm, dotnetVersion, timeout.Token)));

			var failures = new List<string> ();
			var errors = new List<string> ();
			var pending = Enumerable.Range (0, platforms.Length).ToList ();
			for (var f = 0; f < ServiceIndexes.Length && pending.Count > 0; f++) {
				var index = ServiceIndexes [f];
				var unresolved = new List<int> ();
				foreach (var i in pending) {
					var (latest, error) = feeds [f] [i];
					var current = baselines [i];
					// A newer match proves staleness, even if the rest of the search failed.
					if (latest is not null && current.Key.CompareTo (latest.Key) < 0) {
						failures.Add ($"{platforms [i]}: {current.Text} in Make.config is stale. {index} lists a newer version: {latest.Text}.");
						continue;
					}
					if (error is not null) {
						errors.Add ($"{index}: {platforms [i]}: {error}");
					} else if (latest is not null && current.Key.CompareTo (latest.Key) > 0) {
						errors.Add ($"{index}: {platforms [i]}: the feed returned {latest.Text}, which is older than the configured {current.Text}.");
					} else if (index != NuGetServiceIndex) {
						// The proxy search can omit published packs, so no newer match does not prove the pin is current.
						errors.Add ($"{index}: {platforms [i]}: the proxy found no newer pack, but its search can omit published packs.");
					} else {
						continue;
					}
					unresolved.Add (i);
				}
				pending = unresolved;
			}

			if (failures.Count > 0) {
				foreach (var error in errors)
					TestContext.WriteLine ($"Could not verify with NuGet feed: {error}");
				ReportFailure (string.Join (Environment.NewLine, failures));
			}
			if (pending.Count > 0)
				Assert.Ignore ($"API baseline verification unavailable:{Environment.NewLine}{string.Join (Environment.NewLine, errors)}");
		}

		static Baseline ReadBaseline (string platform)
		{
			var name = $"STABLE_NUGET_VERSION_{platform}";
			var value = Configuration.GetVariable (name, "");
			var match = Regex.Match (value, @"^net(?<dotnet>[0-9]+\.[0-9]+)_(?<sdk>[0-9]+\.[0-9]+)/(?<package>[0-9]+(?:\.[0-9]+){2,3})$");
			if (match.Success &&
				Version.TryParse (match.Groups ["dotnet"].Value, out var dotnet) &&
				Version.TryParse (match.Groups ["sdk"].Value, out var sdk) &&
				Version.TryParse (match.Groups ["package"].Value, out var package))
				return new Baseline (value, dotnet, sdk, Normalize (package));
			throw new InvalidDataException ($"Invalid {name} value: '{value}'.");
		}

		static async Task<(Baseline? Latest, string? Error) []> QueryFeed (HttpClient client, string index, string [] platforms, string dotnetTfm, Version dotnetVersion, CancellationToken cancellationToken)
		{
			Uri endpoint;
			try {
				endpoint = await GetSearchEndpoint (client, index, cancellationToken);
			} catch (Exception ex) when (IsFeedError (ex)) {
				return platforms.Select (_ => ((Baseline?) null, (string?) ex.Message)).ToArray ();
			}
			return await Task.WhenAll (platforms.Select (platform => FindLatest (client, endpoint, platform, dotnetTfm, dotnetVersion, cancellationToken)));
		}

		static bool IsFeedError (Exception ex) =>
			ex is HttpRequestException or IOException or InvalidDataException or JsonException or OperationCanceledException;

		static void ReportFailure (string message)
		{
			if (Configuration.IsStableRelease)
				Assert.Fail (message);
			Assert.Inconclusive (message);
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

		// Returns the newest stable pack found, and an error if the search didn't complete.
		static async Task<(Baseline? Latest, string? Error)> FindLatest (HttpClient client, Uri endpoint, string platform, string dotnetTfm, Version dotnetVersion, CancellationToken cancellationToken)
		{
			var prefix = $"Microsoft.{platform}.Ref.{dotnetTfm}";
			var idPattern = new Regex ($@"^{Regex.Escape (prefix)}_([0-9]+\.[0-9]+)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
			var query = new UriBuilder (endpoint);
			var existingQuery = query.Query.TrimStart ('?');
			if (existingQuery.Length > 0)
				existingQuery += "&";
			Baseline? latest = null;
			try {
				for (var page = 0; page < MaxPages; page++) {
					query.Query = $"{existingQuery}q={Uri.EscapeDataString (prefix)}&prerelease=false&semVerLevel=2.0.0&skip={page * PageSize}&take={PageSize}";
					using var response = await client.GetStreamAsync (query.Uri, cancellationToken);
					using var json = await JsonDocument.ParseAsync (response, cancellationToken: cancellationToken);
					var results = GetArray (json.RootElement, "data");
					// The proxy can report totalHits=0 with results, so stop at an empty page.
					if (results.GetArrayLength () == 0)
						return (latest, latest is null ? $"No stable reference pack found for {prefix}." : null);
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
						var candidate = new Baseline ($"{dotnetTfm}_{sdk}/{value}", dotnetVersion, sdk, Normalize (package));
						if (latest is null || candidate.Key.CompareTo (latest.Key) > 0)
							latest = candidate;
					}
				}
			} catch (Exception ex) when (IsFeedError (ex)) {
				return (latest, ex.Message);
			}
			return (latest, $"Search for {prefix} did not finish within {MaxPages} pages.");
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
