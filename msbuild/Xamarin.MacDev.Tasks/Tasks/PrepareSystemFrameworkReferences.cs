// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Linq;
using System.Text;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;
using Xamarin.Localization.MSBuild;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	public class PrepareSystemFrameworkReferences : XamarinTask {
		[Required]
		public string IntermediateOutputPath { get; set; } = "";

		public ITaskItem []? NativeReferences { get; set; }

		#region Output

		[Output]
		public ITaskItem? LinkWithAttributes { get; set; }

		#endregion

		void AppendLinkTargetProperty (StringBuilder builder, ITaskItem item)
		{
			LinkTarget target;
			string value;

			value = item.GetMetadata ("LinkTarget");
			if (string.IsNullOrEmpty (value))
				return;

			if (!Enum.TryParse (value, out target)) {
				Log.LogError (7101, item.ItemSpec, MSBStrings.E7101, "LinkTarget", value); // Unknown property '{0}' with value '{1}'.
				return;
			}

			var targets = target.ToString ().Split (',');

			builder.Append (", LinkTarget = ");
			for (int i = 0; i < targets.Length; i++) {
				if (i > 0)
					builder.Append (" | ");
				builder.AppendFormat ("LinkTarget.{0}", targets [i].Trim ());
			}
		}

		bool GetBoolean (ITaskItem item, string property, bool defaultValue)
		{
			var text = item.GetMetadata (property);
			bool value;

			if (string.IsNullOrEmpty (text))
				return defaultValue;

			bool.TryParse (text, out value);

			return value;
		}

		void AppendBooleanProperty (StringBuilder builder, ITaskItem item, string property, bool defaultValue = false)
		{
			if (GetBoolean (item, property, defaultValue))
				builder.AppendFormat (", {0} = true", property);
		}

		void AppendStringProperty (StringBuilder builder, ITaskItem item, string property, string? additionalValue = null, bool firstProperty = false)
		{
			var value = item.GetMetadata (property);
			if (additionalValue is not null)
				value = string.IsNullOrEmpty (value) ? additionalValue : value + " " + additionalValue;

			if (string.IsNullOrEmpty (value))
				return;

			if (property == "Frameworks" || property == "WeakFrameworks")
				value = value.Replace ('\t', ' ');

			builder.AppendFormat ("{0}{1} = \"", firstProperty ? "" : ", ", property);
			for (int i = 0; i < value.Length; i++) {
				if (value [i] == '\r') {
					builder.Append ("\\r");
					continue;
				}
				if (value [i] == '\n') {
					builder.Append ("\\n");
					continue;
				}
				if (value [i] == '\\' || value [i] == '"')
					builder.Append ('\\');
				builder.Append (value [i]);
			}
			builder.Append ('"');
		}

		public override bool Execute ()
		{
			if (NativeReferences is null || NativeReferences.Length == 0)
				return !Log.HasLoggedErrors;

			var text = new StringBuilder ();

			foreach (var reference in NativeReferences.Where (v => v.IsSystemFramework ())) {
				var path = reference.ItemSpec;
				text.Append ("[assembly: ObjCRuntime.LinkWith (");
				AppendStringProperty (text, reference, "Frameworks", Path.GetFileNameWithoutExtension (path.Replace ('\\', '/').TrimEnd ('/')), firstProperty: true);
				AppendLinkTargetProperty (text, reference);
				AppendBooleanProperty (text, reference, "IsCxx");
				AppendBooleanProperty (text, reference, "LinkWithSwiftSystemLibraries");
				AppendBooleanProperty (text, reference, "NeedsGccExceptionHandling");
				AppendBooleanProperty (text, reference, "SmartLink", true);
				AppendBooleanProperty (text, reference, "ForceLoad");
				AppendStringProperty (text, reference, "WeakFrameworks");
				AppendStringProperty (text, reference, "LinkerFlags");
				text.Append (")]");
				text.AppendLine ();
			}

			bool skipLinkWithGeneration = false;
			string linkWithText = text.ToString ();
			var linkWithPath = Path.Combine (IntermediateOutputPath, "SystemFrameworkLinkWithAttributes.cs");
			if (File.Exists (linkWithPath)) {
				string existingLinkWithText = File.ReadAllText (linkWithPath);
				skipLinkWithGeneration = String.Equals (existingLinkWithText, linkWithText, StringComparison.Ordinal);
			}
			if (!skipLinkWithGeneration) {
				Directory.CreateDirectory (IntermediateOutputPath);
				File.WriteAllText (linkWithPath, linkWithText);
			}

			LinkWithAttributes = new TaskItem (linkWithPath);

			return !Log.HasLoggedErrors;
		}
	}
}
