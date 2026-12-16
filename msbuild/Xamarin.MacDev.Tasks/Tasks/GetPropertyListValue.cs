using System;
using System.Globalization;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using Xamarin.MacDev;
using Xamarin.Localization.MSBuild;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	[MSBuildMultiThreadableTask]
	public class GetPropertyListValue : XamarinTask {
		#region Inputs

		[Required]
		public string PropertyListFile { get; set; } = "";

		[Required]
		public string Property { get; set; } = "";

		#endregion Inputs

		#region Outputs

		[Output]
		public string Value { get; set; } = "";

		#endregion Outputs

		public override bool Execute ()
		{
			PArray? array = null;
			PDictionary? dict;
			PObject? value;
			string [] path;
			int i = 0;

			path = Property.TrimStart (':').Split (new [] { ':' });

			if (path.Length == 0) {
				Log.LogError (MSBStrings.E0152);
				return false;
			}

			if (!TryOpenPList (PropertyListFile, out dict))
				return false;
			value = dict;

			do {
				if (dict is not null) {
					if (!dict.TryGetValue (path [i], out value)) {
						var item = i > 0 ? string.Join ("/", path, 0, i - 1) : PropertyListFile;
						Log.LogError (MSBStrings.E0153, item, path [i]);
						return false;
					}
				} else if (array is not null) {
					int arrayIndex;

					if (!int.TryParse (path [i], out arrayIndex)) {
						Log.LogError (MSBStrings.E0145, path [i]);
						return false;
					}

					if (arrayIndex < 0 || arrayIndex >= array.Count) {
						var item = i > 0 ? string.Join ("/", path, 0, i - 1) : PropertyListFile;
						Log.LogError (MSBStrings.E0155, item);
						return false;
					}

					value = array [arrayIndex];
				} else {
					Log.LogError (MSBStrings.E0156, value?.Type);
					return false;
				}

				dict = value as PDictionary;
				array = value as PArray;
				i++;
			} while (i < path.Length);

			if (array is not null || dict is not null || value.Type is PObjectType.Data) {
				Log.LogError (MSBStrings.E0157, value.Type.ToString ().ToLowerInvariant ());
				return false;
			}

			if (value is PDate date) {
				// This is the date format used in plists.
				Value = date.Value.ToUniversalTime ().ToString ("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
			} else if (value is IPValueObject pvalue) {
				Value = Convert.ToString (pvalue.Value, CultureInfo.InvariantCulture) ?? string.Empty;
			} else {
				Value = value.ToString () ?? string.Empty;
			}

			return !Log.HasLoggedErrors;
		}
	}
}
