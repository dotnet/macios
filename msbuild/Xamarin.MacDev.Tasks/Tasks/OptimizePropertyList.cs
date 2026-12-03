using System.IO;

using Microsoft.Build.Framework;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	[MSBuildMultiThreadableTask]
	public class OptimizePropertyList : XamarinTask {
		#region Inputs

		[Required]
		public ITaskItem? Input { get; set; }

		[Required]
		[Output]
		public ITaskItem? Output { get; set; }

		#endregion

		public override bool Execute ()
		{
			var input = Input!.ItemSpec;

			var plist = PObject.FromFile (Input.GetMetadata ("FullPath"));
			if (plist is null) {
				Log.LogError (null, null, null, input, 0, 0, 0, 0, "Could not parse the property list '{0}'.", input);
				return false;
			}

			var outputPath = Output!.GetMetadata ("FullPath");
			var outputDirectory = Path.GetDirectoryName (outputPath);
			if (!string.IsNullOrEmpty (outputDirectory))
				Directory.CreateDirectory (outputDirectory);
			plist.Save (outputPath, binary: true);
			return true;
		}
	}
}
