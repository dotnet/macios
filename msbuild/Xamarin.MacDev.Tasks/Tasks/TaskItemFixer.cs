using System;
using System.Collections.Generic;
using Microsoft.Build.Framework;

namespace Xamarin.MacDev.Tasks {
	public static class TaskItemFixer {
		public static void ReplaceItemSpecsWithBuildServerPath (IEnumerable<ITaskItem> items, string sessionId)
		{
			foreach (var item in items) {
				var buildSessionId = item.GetMetadata ("BuildSessionId");
				var buildServerPath = item.GetMetadata ("BuildServerPath");

				if (!string.IsNullOrEmpty (buildSessionId) && buildSessionId != sessionId && !string.IsNullOrEmpty (buildServerPath)) {
					item.ItemSpec = buildServerPath;
				}
			}
		}
	}
}
