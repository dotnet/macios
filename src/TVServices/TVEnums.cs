// Copyright 2015 Xamarin Inc.

using CoreGraphics;

#nullable enable

namespace TVServices {

	/// <summary>Enumerates the shapes of a content item image.</summary>
	[Native]
	public enum TVContentItemImageShape : long {
		/// <summary>No specific shape.</summary>
		None = 0,
		/// <summary>A poster shape.</summary>
		Poster,
		/// <summary>A square shape.</summary>
		Square,
		/// <summary>A standard-definition television shape.</summary>
		Sdtv,
		/// <summary>A high-definition television shape.</summary>
		Hdtv,
		/// <summary>A wide shape.</summary>
		Wide,
		/// <summary>An extra wide shape.</summary>
		ExtraWide,
	}

	/// <summary>Enumerates the styles of the content on the top shelf.</summary>
	[Native]
	public enum TVTopShelfContentStyle : long {
		/// <summary>The content is shown as a single row of inset items.</summary>
		Inset = 1,
		/// <summary>The content is shown in sections.</summary>
		Sectioned = 2,
	}

	/// <summary>Enumerates the traits an image of a content item is made for.</summary>
	[Native]
	[Flags]
	public enum TVContentItemImageTrait : ulong {
		/// <summary>The image is made for the light user interface style.</summary>
		UserInterfaceStyleLight = (1 << 8),
		/// <summary>The image is made for the dark user interface style.</summary>
		UserInterfaceStyleDark = (2 << 8),
		/// <summary>The image is made for a screen scale of 1x.</summary>
		ScreenScale1x = (1 << 12),
		/// <summary>The image is made for a screen scale of 2x.</summary>
		ScreenScale2x = (2 << 12),
	}
}
