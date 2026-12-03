// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using Xamarin.Utils;

// All file system access in this file uses absolute paths (from XamarinTask.GetFullPath or the 'FullPath' metadata),
// but the analyzer doesn't know that XamarinTask.GetFullPath returns an absolute path.
#pragma warning disable MSBuildTask0003

namespace Xamarin.MacDev.Tasks {
	// Computes SHA-256 hashes for R2R inputs, reusing cached hashes until each file's timestamp or length changes.
	[MSBuildMultiThreadableTask]
	public class GetCachedFileHash : XamarinTask {
		sealed class CacheEntry {
			public CacheEntry () { }

			public long Length { get; set; }
			public long LastWriteTimeUtcTicks { get; set; }
			public string Hash { get; set; } = "";
		}

		[Required]
		public ITaskItem [] Files { get; set; } = [];

		[Required]
		public string CacheFile { get; set; } = "";

		[Output]
		public ITaskItem [] Items { get; set; } = [];

		[Output]
		public int FilesHashed { get; set; }

		public override bool Execute ()
		{
			var cacheFile = GetFullPath (CacheFile);
			var cacheNeedsWriting = !File.Exists (cacheFile);
			var cached = new Dictionary<string, CacheEntry> (StringComparer.Ordinal);
			if (!cacheNeedsWriting) {
				try {
					cached = JsonSerializer.Deserialize<Dictionary<string, CacheEntry>> (File.ReadAllText (cacheFile))
						?? throw new JsonException (MSBStrings.E7193);
				} catch (JsonException e) {
					Log.LogWarning (MSBStrings.W7194, CacheFile, e.Message);
					cacheNeedsWriting = true;
				}
			}

			var current = new Dictionary<string, CacheEntry> (StringComparer.Ordinal);
			var filesToHash = new List<(ITaskItem Item, string Path)> ();
			foreach (var file in Files) {
				var info = new FileInfo (file.GetMetadata ("FullPath"));
				if (!info.Exists) {
					Log.LogError (MSBStrings.E7195, file.ItemSpec);
					return false;
				}

				if (cached.TryGetValue (info.FullName, out var entry)) {
					if (entry is null) {
						Log.LogWarning (MSBStrings.W7196, info.FullName, CacheFile);
					} else if (entry.Length == info.Length && entry.LastWriteTimeUtcTicks == info.LastWriteTimeUtc.Ticks) {
						if (IsValidHash (entry.Hash)) {
							file.SetMetadata ("FileHash", entry.Hash);
							file.SetMetadata ("FileHashAlgorithm", "SHA256");
							current [info.FullName] = entry;
							continue;
						}
						Log.LogWarning (MSBStrings.W7196, info.FullName, CacheFile);
					}
				}
				filesToHash.Add ((file, info.FullName));
				current [info.FullName] = new CacheEntry {
					Length = info.Length,
					LastWriteTimeUtcTicks = info.LastWriteTimeUtc.Ticks,
				};
			}

			foreach (var (file, path) in filesToHash) {
				var hash = ComputeHash (path);
				file.SetMetadata ("FileHash", hash);
				current [path].Hash = hash;
			}

			if (cacheNeedsWriting || filesToHash.Count > 0 || current.Count != cached.Count) {
				PathUtils.CreateDirectoryForFile (cacheFile);
				File.WriteAllText (cacheFile, JsonSerializer.Serialize (current));
			}

			FilesHashed = filesToHash.Count;
			Log.LogMessage (MessageImportance.Low, MSBStrings.M7197, FilesHashed, Files.Length);
			Items = Files;
			return !Log.HasLoggedErrors;
		}

		// Computes the hash the same way as MSBuild's GetFileHash task (SHA256, upper-case hex).
		// We don't use the GetFileHash task, because it resolves relative paths against the current directory.
		static string ComputeHash (string path)
		{
			using var stream = File.OpenRead (path);
			using var sha = SHA256.Create ();
			return BitConverter.ToString (sha.ComputeHash (stream)).Replace ("-", "");
		}

		static bool IsValidHash (string hash)
		{
			if (hash is null || hash.Length != 64)
				return false;

			foreach (var c in hash) {
				if (c < '0' || (c > '9' && c < 'A') || c > 'F')
					return false;
			}
			return true;
		}
	}
}
