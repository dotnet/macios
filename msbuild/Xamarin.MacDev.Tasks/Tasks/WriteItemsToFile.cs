using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;
using Microsoft.Build.Tasks;
using System.Xml.Linq;

namespace Xamarin.MacDev.Tasks {
	[MSBuildMultiThreadableTask]
	public class WriteItemsToFile : XamarinTask {
		// These are computed properties instead of static fields, because static fields aren't allowed in multithreadable tasks.
		static XNamespace XmlNs => XNamespace.Get ("http://schemas.microsoft.com/developer/msbuild/2003");

		static XName ProjectElementName => XmlNs + "Project";
		static XName ItemGroupElementName => XmlNs + "ItemGroup";
		const string IncludeAttributeName = "Include";

		#region Inputs

		public ITaskItem [] Items { get; set; } = Array.Empty<ITaskItem> ();

		public string ItemName { get; set; } = string.Empty;

		[Output]
		[Required]
		public ITaskItem? File { get; set; }

		public bool Overwrite { get; set; }

		public bool IncludeMetadata { get; set; }

		#endregion

		public override bool Execute ()
		{
			Write (this, File?.ItemSpec, Items, ItemName, Overwrite, IncludeMetadata);
			return true;
		}

		public static void Write (Task task, string? file, IEnumerable<ITaskItem> items, string itemName, bool overwrite, bool includeMetadata)
		{
			if (file is null) {
				task.Log.LogWarning (7262, null, MSBStrings.W7262, itemName); // No output file to write to for item {0}
				return;
			}

			var document = new XDocument (
				new XElement (ProjectElementName,
					new XElement (ItemGroupElementName,
						items.Select (item => CreateElementFromItem (item, itemName, includeMetadata)))));

			var path = GetFullPath (file);

			if (overwrite && System.IO.File.Exists (path))
				System.IO.File.Delete (path);

			var directory = Path.GetDirectoryName (path);
			if (!string.IsNullOrEmpty (directory))
				Directory.CreateDirectory (directory);

			document.Save (path);
		}

		static XElement CreateElementFromItem (ITaskItem item, string itemName, bool includeMetadata)
		{
			return new XElement (XmlNs + itemName,
				new XAttribute (IncludeAttributeName, item.ItemSpec),
					CreateMetadataFromItem (item, includeMetadata));
		}

		static IEnumerable<XElement> CreateMetadataFromItem (ITaskItem item, bool includeMetadata)
		{
			if (includeMetadata) {
				var metadata = item.CloneCustomMetadata ();

				return metadata.Keys
					.OfType<object> ()
					.Select (key => new XElement (XmlNs + (key.ToString () ?? ""), metadata [key]?.ToString ()));
			}

			return Enumerable.Empty<XElement> ();
		}
	}
}
