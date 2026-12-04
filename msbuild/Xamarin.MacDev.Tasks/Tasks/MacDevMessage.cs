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

		/// <summary>
		/// An optional numeric error/warning code (for example 7207, which is shown as 'MT7207').
		/// </summary>
		public int ErrorCode { get; set; }

		public bool Error { get; set; }
		public bool Warning { get; set; }

		public override bool Execute ()
		{
			var msg = MSBStrings.ResourceManager.GetString (ResourceName, MSBStrings.Culture) ?? $"Could not find the resource '{ResourceName}'.";
			var args = FormatArguments.Select (v => v.ItemSpec).ToArray ();
			var message = string.Format (msg, args);
			if (Error) {
				if (ErrorCode != 0)
					Log.LogError (ErrorCode, null, message);
				else
					Log.LogError (message);
			} else if (Warning) {
				if (ErrorCode != 0)
					Log.LogWarning (ErrorCode, null, message);
				else
					Log.LogWarning (message);
			} else {
				Log.LogMessage (message);
			}
			return !Log.HasLoggedErrors;
		}
	}
}
