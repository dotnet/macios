// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using Xamarin.Build;
using Xamarin.Bundler;
using Xamarin.Localization.MSBuild;
using Xamarin.Utils;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	// This task is not supposed to be remoted (it doesn't need to run on a Mac).
	public class PrepareAssemblies : XamarinTask {
		const string ErrorPrefix = "MX";

		#region Inputs
		[Required]
		public ITaskItem [] InputAssemblies { get; set; } = [];

		public ITaskItem [] UnpackedResources { get; set; } = [];

		public string MakeReproPath { get; set; } = "";

		// The value of the $(_DynamicRegistrationSupported) MSBuild property. During post-processing this is
		// how the value DetectApiUsageStep computed during the preparation pass is passed back to
		// the assembly-preparer (the native main file is generated during post-processing, and it must agree
		// with the managed side about whether the dynamic registrar is available).
		public string DynamicRegistrationSupported { get; set; } = "";

		public string OutputDirectory { get; set; } = "";

		[Required]
		public ITaskItem? OptionsFile { get; set; }
		#endregion

		public bool PostProcessing { get; set; }

		// The original assemblies from before preparation and trimming, used during post-processing to read
		// selected registrar attributes removed during trimming.
		public ITaskItem [] PreTrimAssemblies { get; set; } = [];

		// When set (to ILC's output object file), its defined and unresolved symbols are used to determine
		// which trampolines, P/Invokes, and Objective-C classes survived ILC. This is passed only when
		// postprocessing runs after ILC (trimmable-static registrar + NativeAOT).
		public string NativeAOTObjectFile { get; set; } = "";

		#region Outputs
		[Output]
		public ITaskItem [] OutputAssemblies { get; set; } = [];
		#endregion

		Dictionary<AssemblyPreparerInfo, ITaskItem> map = new ();

		AssemblyPreparerInfo GetAssemblyInfo (ITaskItem item)
		{
			var inputPath = item.ItemSpec;
			var outputPath = Path.Combine (OutputDirectory, Path.GetFileName (inputPath));
			var isTrimmableString = item.GetMetadata ("IsTrimmable");
			var isTrimmable = string.IsNullOrEmpty (isTrimmableString) ? (bool?) null : string.Equals (isTrimmableString, "true", StringComparison.OrdinalIgnoreCase);
			var trimMode = item.GetMetadata ("TrimMode");
			var originalInputPath = item.GetMetadata ("OriginalItemSpec");
			var rv = new AssemblyPreparerInfo (inputPath, outputPath, originalInputPath, isTrimmable, trimMode);
			map [rv] = item;
			return rv;
		}

		public override bool Execute ()
		{
			// Capture Console usage and show an error if anything uses Console.[Error.]Write*
			using var consoleToLog = ConsoleToTaskWriter.EnsureNoConsoleUsage (Log);
			var success = false;
			var msbuildOutputFile = "";

			try {
				var infos = InputAssemblies.Select (GetAssemblyInfo).ToArray ();
				using var preparer = new AssemblyPreparer (this, infos, OptionsFile?.ItemSpec ?? "");
				preparer.UnpackedResources = new HashSet<(Guid ModuleVersionId, string ResourceName)> (
					UnpackedResources.Select (v => (Guid.Parse (v.GetMetadata ("BundledInModule")), v.GetMetadata ("EmbeddedResourceName"))));
				msbuildOutputFile = PostProcessing ? preparer.Configuration.MSBuildPostProcessOutputFile : preparer.Configuration.MSBuildOutputFile;
				preparer.MakeReproPath = MakeReproPath;
				preparer.PreTrimAssemblies.AddRange (PreTrimAssemblies.Select (v => v.ItemSpec));

				if (!string.IsNullOrEmpty (DynamicRegistrationSupported)) {
					var dynamicRegistrationSupported = string.Equals (DynamicRegistrationSupported, "true", StringComparison.OrdinalIgnoreCase);
					preparer.Configuration.DynamicRegistrationSupported = dynamicRegistrationSupported;
					preparer.Configuration.Application.Optimizations.RemoveDynamicRegistrar = !dynamicRegistrationSupported;
				}
				bool rv;
				List<ProductException> exceptions;

				if (PostProcessing) {
					if (!string.IsNullOrEmpty (NativeAOTObjectFile)) {
						var definedSymbols = Xamarin.StaticLibrary.GetDefinedSymbols (NativeAOTObjectFile);
						var unresolvedSymbols = Xamarin.StaticLibrary.GetUnresolvedSymbols (NativeAOTObjectFile);

						// Determine which UnmanagedCallersOnly trampolines survived ILC by inspecting the
						// defined symbols in ILC's output object file. The native symbols have a leading
						// underscore that we strip to match the managed entry-point names.
						var survivingSymbols = new HashSet<string> ();
						foreach (var symbol in definedSymbols) {
							var name = symbol.StartsWith ("_", StringComparison.Ordinal) ? symbol.Substring (1) : symbol;
							survivingSymbols.Add (name);
						}
						preparer.Configuration.Application.SurvivingTrampolineSymbols = survivingSymbols;

						// ILC emits P/Invoke fixup records for imported methods that survived trimming.
						// Keep those alongside unresolved symbols so postprocessing can identify the
						// frameworks required by both indirect and direct P/Invokes.
						var survivingPInvokeSymbols = new HashSet<string> ();
						foreach (var symbol in definedSymbols) {
							var name = symbol.StartsWith ("_", StringComparison.Ordinal) ? symbol.Substring (1) : symbol;
							if (name.StartsWith ("__pinvoke_", StringComparison.Ordinal))
								survivingPInvokeSymbols.Add (name);
						}
						foreach (var symbol in unresolvedSymbols) {
							var name = symbol.StartsWith ("_", StringComparison.Ordinal) ? symbol.Substring (1) : symbol;
							survivingPInvokeSymbols.Add (name);
						}
						preparer.Configuration.Application.NativeAOTSurvivingPInvokeSymbols = survivingPInvokeSymbols;

						// A class whose trampolines were all trimmed away by ILC must still be registered if
						// managed code that survived ILC looks up its class handle, because the generated
						// inlined Class.GetHandle native code references the Objective-C class.
						var referencedClasses = new HashSet<string> ();
						var categoryFrameworks = new HashSet<string> ();
						foreach (var classSymbol in CollectPostILTrimInformation.FilterToClassSymbols (unresolvedSymbols)) {
							referencedClasses.Add (CollectPostILTrimInformation.GetClassName (classSymbol));
							if (CollectPostILTrimInformation.TryGetCategoryFramework (classSymbol, out var categoryFramework))
								categoryFrameworks.Add (categoryFramework);
						}
						preparer.Configuration.Application.ClassesReferencedByInlinedClassGetHandle = referencedClasses;
						preparer.Configuration.Application.NativeAOTCategoryFrameworks = categoryFrameworks;
					}
					rv = preparer.PostProcess (out exceptions);
				} else {
					rv = preparer.Prepare (out exceptions);
				}

				var totalDuration = TimeSpan.Zero;
				foreach (var step in preparer.StepExecutions) {
					totalDuration += step.Duration;
					Log.LogMessage (MessageImportance.Low, $"{step.Duration.ToString (@"hh\:mm\:ss\.fffffff")} {step.Name}: {(step.ModifiedAssemblies ? " ✏️ modified one or more assemblies" : " ✅ did not modify any assemblies")}");
				}
				Log.LogMessage (MessageImportance.Low, $"{totalDuration.ToString (@"hh\:mm\:ss\.fffffff")} Total for all steps");

				foreach (var pe in exceptions) {
					if (pe.IsError (this)) {
						((IToolLog) this).LogError (pe);
					} else {
						((IToolLog) this).LogWarning (pe);
					}
				}

				var outputAssemblies = preparer.Assemblies.Select (v => {
					var item = new TaskItem (v.OutputPath);
					map [v].CopyMetadataTo (item);
					item.SetMetadata ("BeforePrepareAssembliesPath", v.InputPath);
					return (ITaskItem) item;
				}).ToList ();

				outputAssemblies.AddRange (preparer.AddedAssemblies.Select (v => {
					var rv = new TaskItem (v.Path);
					var relativePath = preparer.Configuration.AssemblyPublishDir + Path.GetFileName (v.Path);
					rv.SetMetadata ("PostprocessAssembly", "true");
					rv.SetMetadata ("OriginalRelativePath", relativePath);
					rv.SetMetadata ("RelativePath", relativePath);
					if (v.OriginatingAssembly is not null) {
						var originatingAssembly = preparer.Assemblies.SingleOrDefault (assembly => assembly.InputPath == v.OriginatingAssembly);
						originatingAssembly ??= preparer.Assemblies.SingleOrDefault (assembly => assembly.IsCILAssembly && Path.GetFileName (assembly.InputPath) == Path.GetFileName (v.OriginatingAssembly));
						var originatingItem = originatingAssembly is null ? null : map [originatingAssembly];
						if (originatingItem is null) {
							Log.LogMessage (MessageImportance.Low, $"Could not find originating assembly for {v.Path} with originating assembly name {v.OriginatingAssembly}");
						} else {
							var metadata = originatingItem.MetadataNames.Cast<string> ().ToList ();
							if (metadata.Contains ("TrimMode"))
								rv.SetMetadata ("TrimMode", originatingItem.GetMetadata ("TrimMode"));
							if (metadata.Contains ("IsTrimmable"))
								rv.SetMetadata ("IsTrimmable", originatingItem.GetMetadata ("IsTrimmable"));
						}
					}
					return rv;
				}));

				OutputAssemblies = outputAssemblies.ToArray ();
				if (!rv && !Log.HasLoggedErrors)
					Log.LogError (192, null, MSBStrings.E0192); // The PrepareAssemblies task failed without reporting a specific error. Please rebuild with increased verbosity for more details.
				success = rv && !Log.HasLoggedErrors;
				return success;
			} catch (Exception e) {
				IEnumerable<Exception> exceptions = e is AggregateException aggregate ? aggregate.Flatten ().InnerExceptions : new [] { e };
				foreach (var exception in exceptions)
					((IToolLog) this).LogException (exception);
				return false;
			} finally {
				if (!success && !string.IsNullOrEmpty (msbuildOutputFile))
					File.Delete (msbuildOutputFile);
			}
		}
	}
}
