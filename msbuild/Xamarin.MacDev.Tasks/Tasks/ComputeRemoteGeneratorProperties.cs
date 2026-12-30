using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security;

using Microsoft.Build.Framework;
using Microsoft.Build.Tasks;

using Xamarin.Localization.MSBuild;
using Xamarin.Messaging.Build.Client;
using Xamarin.Utils;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	public class ComputeRemoteGeneratorProperties : XamarinTask, ITaskCallback, ICancelableTask {
		// Inputs
		[Required]
		public string IntermediateOutputPath { get; set; } = string.Empty;

		public string TargetFrameworkIdentifier { get; set; } = string.Empty;

		// The version of the Microsoft.<platform> package, when the project gets the platform from NuGet instead of a workload.
		public string? ApplePackageVersion { get; set; }

		// The NuGet package root on the Mac (where builds from Windows expect the Microsoft.<platform> packages).
		public string? NuGetPackageRoot { get; set; }

		public string UseFloatingTargetPlatformVersion { get; set; } = string.Empty;

		// Outputs
		[Output]
		public string BaseLibDllPath { get; set; } = string.Empty;

		[Output]
		public string BGenToolExe { get; set; } = string.Empty;

		[Output]
		public string BGenToolPath { get; set; } = string.Empty;

		[Output]
		public string DotNetCscCompiler { get; set; } = string.Empty;

		[Output]
		public string GeneratorAttributeAssembly { get; set; } = string.Empty;

		public override bool Execute ()
		{
			if (ShouldExecuteRemotely ())
				return ExecuteRemotely ();

			ComputeProperties ();

			return !Log.HasLoggedErrors;
		}

		// Several properties can only be calculated when executed on the mac, so here
		// we execute a sub-build that computes those properties.
		void ComputeProperties ()
		{
			var projectDir = Path.GetFullPath (Path.Combine (IntermediateOutputPath, $"ComputeRemoteGeneratorProperties"));
			var projectPath = Path.Combine (projectDir, "ComputeRemoteGeneratorProperties.csproj");
			var outputFile = Path.Combine (projectDir, "ComputedProperties.txt");
			var binlog = Path.Combine (projectDir, "ComputeRemoteGeneratorProperties.binlog");
			string csproj;

			if (Directory.Exists (projectDir))
				Directory.Delete (projectDir, true);
			Directory.CreateDirectory (projectDir);

			var packageReference = "";
			if (!string.IsNullOrEmpty (ApplePackageVersion)) {
				// The PackageReference is split across multiple lines so that builds/create-csproj-for-all-packagereferences.sh doesn't pick it up.
				packageReference = $@"
	<ItemGroup>
		<PackageReference
			Include=""Microsoft.{PlatformName}""
			Version=""{ApplePackageVersion}"" />
	</ItemGroup>";
				if (!string.IsNullOrEmpty (NuGetPackageRoot)) {
					packageReference += $@"
	<PropertyGroup>
		<RestorePackagesPath>{SecurityElement.Escape (NuGetPackageRoot)}</RestorePackagesPath>
	</PropertyGroup>";
				}
			}

			csproj = $@"<?xml version=""1.0"" encoding=""utf-8""?>
<Project Sdk=""Microsoft.NET.Sdk"">
	<PropertyGroup>
		<TargetFramework>net{TargetFramework.Version}-{PlatformName.ToLower ()}</TargetFramework>
		<IsBindingProject>true</IsBindingProject>
	</PropertyGroup>{packageReference}
</Project>";

			File.WriteAllText (projectPath, csproj);

			var arguments = new List<string> ();
			var environment = default (Dictionary<string, string?>);
			var executable = this.GetDotNetPath ();
			var workingDirectory = Path.GetDirectoryName (executable);

			arguments.Add ("build");

			var customHome = Environment.GetEnvironmentVariable ("DOTNET_CUSTOM_HOME");

			if (!string.IsNullOrEmpty (customHome)) {
				environment = new Dictionary<string, string?> { { "HOME", customHome } };
			}

			arguments.Add ("/p:OutputFilePath=" + outputFile);
			arguments.Add ("/t:_WriteRemoteGeneratorProperties");
			if (!string.IsNullOrEmpty (TargetFrameworkIdentifier))
				arguments.Add ($"/p:TargetFrameworkIdentifier={TargetFrameworkIdentifier}");
			if (!string.IsNullOrEmpty (UseFloatingTargetPlatformVersion))
				arguments.Add ($"/p:UseFloatingTargetPlatformVersion={UseFloatingTargetPlatformVersion}");
			arguments.Add ($"/p:_PlatformName={PlatformName}");
			arguments.Add ($"/bl:{binlog}");

			arguments.Add (projectPath);

			ExecuteAsync (executable, arguments, workingDirectory: workingDirectory, environment: environment).Wait ();
			if (!File.Exists (outputFile)) {
				Log.LogError (7120, null, MSBStrings.E7120 /* Unable to compute the remote generator properties. Please file an issue at https://github.com/dotnet/macios/issues/new and attach the following file: {0} */, binlog);
				return;
			}
			var computedPropertes = File.ReadAllLines (outputFile);
			foreach (var line in computedPropertes) {
				var property = line.Substring (0, line.IndexOf ('='));
				var value = line.Substring (property.Length + 1);

				Log.LogMessage (MessageImportance.Low, $"Computed the property {property}={value}");

				switch (property) {
				case "BaseLibDllPath":
					BaseLibDllPath = value;
					break;
				case "BGenToolExe":
					BGenToolExe = value;
					break;
				case "BGenToolPath":
					BGenToolPath = value;
					break;
				case "_DotNetCscCompiler":
					DotNetCscCompiler = value;
					break;
				case "_GeneratorAttributeAssembly":
					GeneratorAttributeAssembly = value;
					break;
				default:
					Log.LogError (7101, null, MSBStrings.E7101 /* Unknown property '{0}' with value '{1}'. */, property, value);
					break;
				}
			}
		}

		public void Cancel ()
		{
			if (ShouldExecuteRemotely ())
				BuildConnection.CancelAsync (BuildEngine4).Wait ();
		}

		public bool ShouldCopyToBuildServer (ITaskItem item)
		{
			return false;
		}

		public bool ShouldCreateOutputFile (ITaskItem item) => false;

		public IEnumerable<ITaskItem> GetAdditionalItemsToBeCopied () => Enumerable.Empty<ITaskItem> ();
	}
}
