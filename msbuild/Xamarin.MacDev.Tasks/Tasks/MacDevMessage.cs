using System;
using System.Linq;
using System.Resources;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using Xamarin.Localization.MSBuild;

namespace Xamarin.MacDev.Tasks {

	/// <summary>
	/// Provides a localizable way to log a message from an MSBuild target.
	/// </summary>
	[MSBuildMultiThreadableTask]
	public class MacDevMessage : Task {

		/// <summary>
		/// The name of the resource from Properties\Resources.resx that contains the message
		/// </summary>
		[Required]
		public string ResourceName { get; set; } = string.Empty;

		/// <summary>
		/// The string format arguments to use for any numbered format items in the resource provided by ResourceName
		/// </summary>
		public ITaskItem [] FormatArguments { get; set; } = Array.Empty<ITaskItem> ();

		public bool Error { get; set; }
		public bool Warning { get; set; }

		public string Code { get; set; } = "";

		/// <summary>
		/// The importance of the message (if it's neither an error nor a warning): 'High', 'Normal' (the default) or 'Low'.
		/// </summary>
		public string Importance { get; set; } = string.Empty;

		public override bool Execute ()
		{
			var msg = MSBStrings.ResourceManager.GetString (ResourceName, MSBStrings.Culture) ?? $"Could not find the resource '{ResourceName}'.";
			var args = FormatArguments.Select (v => v.ItemSpec).ToArray ();
			var message = string.Format (msg, args);
			if (Error) {
				Log.LogError (null, Code, null, null, 0, 0, 0, 0, message);
			} else if (Warning) {
				Log.LogWarning (null, Code, null, null, 0, 0, 0, 0, message);
			} else {
				if (!Enum.TryParse<MessageImportance> (Importance, true, out var importance))
					importance = MessageImportance.Normal;
				Log.LogMessage (importance, message);
			}
			return !Log.HasLoggedErrors;
		}
	}
}
