//
// NSStatusBar.cs: Proprietary extensions to MonoMac NSStatusBar
//
// Authors:
//   Aaron Bockover (abock@xamarin.com)
//
// Copyright 2012 Xamarin Inc
//

#if !__MACCATALYST__

#nullable enable

namespace AppKit {
	/// <summary>Specifies a predefined length for a status item created with <see cref="NSStatusBar.CreateStatusItem(NSStatusItemLength)" />.</summary>
	public enum NSStatusItemLength {
		/// <summary>The status item's width changes to fit its content.</summary>
		Variable = -1,
		/// <summary>The status item's width is the same as the status bar's thickness.</summary>
		Square = -2,
	}

	public partial class NSStatusBar {
		/// <param name="length">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public NSStatusItem CreateStatusItem (NSStatusItemLength length)
		{
			return CreateStatusItem ((float) length);
		}
	}
}
#endif // !__MACCATALYST__
