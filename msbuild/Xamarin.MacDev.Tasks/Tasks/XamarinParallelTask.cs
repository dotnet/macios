using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using Xamarin.Localization.MSBuild;
using Xamarin.Utils;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	public abstract class XamarinParallelTask : XamarinTask {
		// How many tasks we execute in parallel. Default is number of processors / 2.
		public string MaxDegreeOfParallelism { get; set; } = string.Empty;

		protected virtual string MaxDegreeOfParallelismPropertyName => nameof (MaxDegreeOfParallelism);

		int GetMaxDegreeOfParallelism ()
		{
			if (!string.IsNullOrEmpty (MaxDegreeOfParallelism)) {
				if (int.TryParse (MaxDegreeOfParallelism, NumberStyles.Integer, CultureInfo.InvariantCulture, out var max)) {
					if (max > 0 || max == -1)
						return max;
					Log.LogWarning (7122, null, MSBStrings.W7122 /* The value '{0}' for the property '{1}' must be -1 or a positive integer. Falling back to the default value (number of processors / 2). */, MaxDegreeOfParallelism, MaxDegreeOfParallelismPropertyName);
				} else {
					Log.LogWarning (7121, null, MSBStrings.W7121 /* Unable to parse the value '{0}' for the property '{1}'. Falling back to the default value (number of processors / 2). */, MaxDegreeOfParallelism, MaxDegreeOfParallelismPropertyName);
				}
			}
			return Math.Max (Environment.ProcessorCount / 2, 1);
		}

		protected void ForEach<TSource> (IEnumerable<TSource> source, Action<TSource> body)
		{
			var options = new ParallelOptions { MaxDegreeOfParallelism = GetMaxDegreeOfParallelism () };
			Parallel.ForEach (source, options, body);
		}
	}
}
