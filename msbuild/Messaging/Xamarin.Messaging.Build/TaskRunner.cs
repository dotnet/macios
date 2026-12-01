using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Build.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Xamarin.Messaging.Build.Contracts;
using Xamarin.Messaging.Build.Properties;
using Xamarin.Messaging.Build.Serialization;

#nullable enable

namespace Xamarin.Messaging.Build {
	internal class TaskRunner : ITaskRunner {
		static readonly ITracer tracer = Tracer.Get<TaskRunner> ();

		readonly ITaskSerializer serializer;
		readonly List<Type> tasks = new List<Type> ();

		internal TaskRunner (ITaskSerializer serializer)
		{
			this.serializer = serializer;
			SetDotNetVariables ();
		}

		internal IEnumerable<Type> Tasks => tasks.AsReadOnly ();

		internal void LoadTasks (Assembly assembly) => tasks.AddRange (assembly.GetTypes ());

		internal void LoadXamarinTasks () => LoadTasks (typeof (MacDev.Tasks.XamarinTask).Assembly);

		public ExecuteTaskResult Execute (string taskName, string inputs)
		{
			var taskType = tasks.FirstOrDefault (x => string.Equals (x.FullName, taskName, StringComparison.OrdinalIgnoreCase));

			if (taskType is null) {
				throw new ArgumentException (string.Format (Resources.TaskRunner_Execute_Error, taskName), nameof (taskName));
			}

			var task = (Task) serializer.Deserialize (RemoveTaskEnvironment (inputs), taskType);
			var buildEngine = new BuildEngine ();

			task.BuildEngine = buildEngine;

			var result = new ExecuteTaskResult ();

			result.Result = task.Execute ();
			result.Output = serializer.SerializeOutputs (task);
			result.LogEntries = buildEngine.LogEntries;

			return result;
		}

		// Newer MSBuild versions add a 'TaskEnvironment' property to built-in tasks such as MakeDir.
		// The serialized value describes the Windows machine and can't be deserialized, so remove it
		// and let the task use its default value, which uses the current process' environment.
		internal static string RemoveTaskEnvironment (string inputs)
		{
			if (!inputs.Contains ("\"TaskEnvironment\"", StringComparison.Ordinal))
				return inputs;

			using var reader = new JsonTextReader (new StringReader (inputs)) { DateParseHandling = DateParseHandling.None };
			var json = JObject.Load (reader);
			if (!json.Remove ("TaskEnvironment"))
				return inputs;

			return json.ToString (Formatting.None);
		}

		void SetDotNetVariables ()
		{
			var xmaSdkRootPath = MessagingContext.SdksPath;
			var xmaDotNetRootPath = Path.Combine (xmaSdkRootPath, "dotnet");
			var xmaDotNetPath = default (string);

			if (IsValidDotNetInstallation (xmaDotNetRootPath)) {
				xmaDotNetPath = GetDotNetPath (xmaDotNetRootPath);
			} else {
				//In case the XMA dotnet has not been installed yet, we use the default dotnet installation
				xmaDotNetPath = GetDefaultDotNetPath ();
				xmaDotNetRootPath = Path.GetDirectoryName (xmaDotNetPath)!;
			}

			//We want to define a custom home for dotnet only if it's the Pair To Mac SDK installation
			if (xmaDotNetRootPath.StartsWith (MessagingContext.BasePath, StringComparison.OrdinalIgnoreCase)) {
				//The custom home is used for storing caches and not mix them with the global installation (NuGet, dotnet, etc.)
				Environment.SetEnvironmentVariable ("DOTNET_CUSTOM_HOME", Path.Combine (xmaSdkRootPath, ".home"));
			}

			var pathContent = GetPathContent ();
			//We add the XMA dotnet path first so it has priority over the default dotnet installation
			var newPathContent = $"{xmaDotNetRootPath}:{pathContent}";

			//Override the PATH with the XMA dotnet in it, just in case it's used internally by dotnet
			Environment.SetEnvironmentVariable ("PATH", newPathContent);
			//Deprecated dotnet environment variable. We still preserve ir for backwards compatibility with other components that haven't deprecated it yet (like dotnet ILLink)
			Environment.SetEnvironmentVariable ("DOTNET_HOST_PATH", xmaDotNetPath);
			//Custom environment variable for internal iOS SDK usage
			Environment.SetEnvironmentVariable ("DOTNET_CUSTOM_PATH", xmaDotNetPath);

			tracer.Info ($"Using dotnet: {xmaDotNetPath}");
			tracer.Info ($"Current PATH: {newPathContent}");
		}

		string GetDefaultDotNetPath ()
		{
			var dotnetRootPath = "/usr/local/share/dotnet";

			if (IsValidDotNetInstallation (dotnetRootPath)) {
				return GetDotNetPath (dotnetRootPath);
			}

			var dotnetPath = "dotnet";
			var pathContent = GetPathContent ();
			var pathElements = pathContent.Split (new string [] { ":" }, StringSplitOptions.RemoveEmptyEntries);

			foreach (var pathElement in pathElements) {
				try {
					if (IsValidDotNetInstallation (pathElement)) {
						dotnetPath = GetDotNetPath (pathElement);
						break;
					}
				} catch {
					//If we can't read a directory for any reason just skip it
				}
			}

			return dotnetPath;
		}

		string GetPathContent () => Environment.GetEnvironmentVariable ("PATH") ?? "";

		bool IsValidDotNetInstallation (string rootPath) => File.Exists (GetDotNetPath (rootPath));

		string GetDotNetPath (string rootPath) => Path.Combine (rootPath, "dotnet");
	}
}
