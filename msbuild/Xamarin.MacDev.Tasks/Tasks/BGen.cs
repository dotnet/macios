// Copyright (C) 2011,2012 Xamarin, Inc. All rights reserved.

using System;
using System.IO;
using System.Collections.Generic;
using System.Threading;

using Microsoft.Build.Framework;
using Microsoft.Build.Tasks;

using Xamarin.Utils;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	public class BGen : XamarinTask, ICancelableTask {
		CancellationTokenSource? cancellationTokenSource;

		[Required]
		public string BGenToolPath { get; set; } = string.Empty;

		[Required]
		public string BGenToolExe { get; set; } = string.Empty;

		public ITaskItem [] AdditionalLibPaths { get; set; } = Array.Empty<ITaskItem> ();

		[Required]
		public string BaseLibDll { get; set; } = string.Empty;

		public string AttributeAssembly { get; set; } = string.Empty;

		[Required]
		public ITaskItem? CompiledApiDefinitionAssembly { get; set; }

		public bool EmitDebugInformation { get; set; }

		public string ExtraArgs { get; set; } = string.Empty;

		[Required]
		public string GeneratedSourcesDir { get; set; } = string.Empty;

		[Required]
		public string GeneratedSourcesFileList { get; set; } = string.Empty;

		public string Namespace { get; set; } = string.Empty;

		public ITaskItem [] NativeLibraries { get; set; } = Array.Empty<ITaskItem> ();

		public string OutputAssembly { get; set; } = string.Empty;

		public bool ProcessEnums { get; set; }

		public bool UseExternalProcess { get; set; }

		[Required]
		public string ProjectDir { get; set; } = string.Empty;

		public ITaskItem [] References { get; set; } = Array.Empty<ITaskItem> ();

		[Required]
		public string ResponseFilePath { get; set; } = string.Empty;

		protected virtual void HandleReferences (List<string> cmd)
		{
			if (References is not null) {
				foreach (var item in References)
					cmd.Add ($"-r:{Path.GetFullPath (item.ItemSpec)}");
			}
		}

		public virtual List<string> GenerateCommandLineArguments ()
		{
			var cmd = new List<string> ();

#if DEBUG
			cmd.Add ("/v");
#endif

			var compiledApiDefinitionAssembly = CompiledApiDefinitionAssembly?.ItemSpec;
#if NET
			if (!string.IsNullOrEmpty (compiledApiDefinitionAssembly))
#else
			if (compiledApiDefinitionAssembly is not null && !string.IsNullOrEmpty (compiledApiDefinitionAssembly))
#endif
				cmd.Add ($"/compiled-api-definition-assembly:{compiledApiDefinitionAssembly}");

			cmd.Add ("/nostdlib");
			if (!string.IsNullOrEmpty (BaseLibDll))
				cmd.Add ($"/baselib:{BaseLibDll}");
			if (!string.IsNullOrEmpty (OutputAssembly))
				cmd.Add ($"/out:{OutputAssembly}");

			cmd.Add ($"/attributelib:{AttributeAssembly}");

			if (!string.IsNullOrEmpty (BaseLibDll)) {
				var dir = Path.GetDirectoryName (BaseLibDll);
				cmd.Add ($"/lib:{dir}");
			}

			if (ProcessEnums)
				cmd.Add ("/process-enums");

			if (EmitDebugInformation)
				cmd.Add ("/debug");

			if (!string.IsNullOrEmpty (Namespace))
				cmd.Add ($"/ns:{Namespace}");

			//cmd.AppendSwitch ("/e");

			if (AdditionalLibPaths is not null) {
				foreach (var item in AdditionalLibPaths)
					cmd.Add ($"/lib:{Path.GetFullPath (item.ItemSpec)}");
			}

			HandleReferences (cmd);

			if (!string.IsNullOrEmpty (GeneratedSourcesDir))
				cmd.Add ($"/tmpdir:{Path.GetFullPath (GeneratedSourcesDir)}");

			if (!string.IsNullOrEmpty (GeneratedSourcesFileList))
				cmd.Add ($"/sourceonly:{Path.GetFullPath (GeneratedSourcesFileList)}");

			cmd.Add ($"/target-framework={TargetFrameworkMoniker}");

			if (!string.IsNullOrEmpty (ExtraArgs)) {
				var extraArgs = StringUtils.ParseArguments (ExtraArgs);
				var target = OutputAssembly;

				var customTags = new Dictionary<string, string> (StringComparer.OrdinalIgnoreCase) {
					{ "projectdir",   ProjectDir },
					// Apparently msbuild doesn't propagate the solution path, so we can't get it.
					// { "solutiondir",  proj.ParentSolution is not null ? proj.ParentSolution.BaseDirectory : proj.BaseDirectory },
				};
				// OutputAssembly is optional so it can be null
				if (!string.IsNullOrEmpty (target)) {
					var d = Path.GetDirectoryName (target)!;
					var n = Path.GetFileName (target);
					customTags.Add ("targetpath", Path.Combine (d, n));
					customTags.Add ("targetdir", d);
					customTags.Add ("targetname", n);
					customTags.Add ("targetext", Path.GetExtension (target));
				}

				for (int i = 0; i < extraArgs.Length; i++) {
					var argument = extraArgs [i];
					cmd.Add (StringParserService.Parse (argument, customTags));
				}
			}

			VerbosityUtils.RenderVerbosity (cmd, Verbosity);

			return CommandLineArgumentBuilder.CreateResponseFile (this, ResponseFilePath, cmd, null);
		}

		public override bool Execute ()
		{
			var compiledApiDefinitionAssembly = CompiledApiDefinitionAssembly;
			if (compiledApiDefinitionAssembly is null || string.IsNullOrEmpty (compiledApiDefinitionAssembly.ItemSpec)) {
				Log.LogError (7244, null, MSBStrings.E7244); // A compiled API definition assembly is required.
				return false;
			}
			if (string.IsNullOrEmpty (GeneratedSourcesDir) || string.IsNullOrEmpty (GeneratedSourcesFileList)) {
				Log.LogError (7245, null, MSBStrings.E7245); // A generated sources directory and file list are required.
				return false;
			}

			AttributeAssembly = PathUtils.ConvertToMacPath (AttributeAssembly);
			BaseLibDll = PathUtils.ConvertToMacPath (BaseLibDll);

			var args = GenerateCommandLineArguments ();
			if (Log.HasLoggedErrors)
				return false;

			if (UseExternalProcess) {
				var customHome = Environment.GetEnvironmentVariable ("DOTNET_CUSTOM_HOME");
				var env = new Dictionary<string, string?> ();
				if (!string.IsNullOrEmpty (customHome))
					env ["HOME"] = customHome;

				var bgenPath = PathUtils.ConvertToMacPath (BGenToolPath);
				var bgenExe = PathUtils.ConvertToMacPath (BGenToolExe);
				args.Insert (0, Path.Combine (bgenPath, bgenExe));
				var executable = this.GetDotNetPath ();

				cancellationTokenSource = new CancellationTokenSource ();
				var execution = ExecuteAsync (executable, args, environment: env, cancellationToken: cancellationTokenSource.Token).Result;
				using (var output = new StringReader (execution.Output.MergedOutput))
					Log.LogMessagesFromStream (output, MessageImportance.Low);
				return !Log.HasLoggedErrors;
			}

			var exitCode = ExecuteBGen (args);
			if (exitCode != 0 && !Log.HasLoggedErrors)
				Log.LogError (7202, null, MSBStrings.E7202 /* The binding generator failed for unknown reasons. Please file an issue at https://github.com/dotnet/macios/issues/new/choose. */);
			return exitCode == 0 && !Log.HasLoggedErrors;
		}

		protected virtual int ExecuteBGen (List<string> args)
		{
			return BindingTouch.Run (args.ToArray (), this);
		}

		public void Cancel ()
		{
			cancellationTokenSource?.Cancel ();
		}
	}
}
