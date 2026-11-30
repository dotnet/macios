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

	[Native]
	public enum TVTopShelfContentStyle : long {
		Inset = 1,
		Sectioned = 2,
	}

	[Native]
	[Flags]
	public enum TVContentItemImageTrait : ulong {
		UserInterfaceStyleLight = (1 << 8),
		UserInterfaceStyleDark = (2 << 8),
		ScreenScale1x = (1 << 12),
		ScreenScale2x = (2 << 12),
	}
}
