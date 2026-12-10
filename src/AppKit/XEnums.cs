//
// Enums.cs: enums for AppKit
//
// Authors:
//   Aaron Bockover (abock@xamarin.com)
//
// Copyright 2012 Xamarin Inc

#nullable enable

namespace AppKit {

	/// <summary>Specifies the rendering quality to use for printing.</summary>
	[NoMacCatalyst]
	[Native]
	public enum NSPrintRenderingQuality : long {
		/// <summary>Render at the best possible quality, no matter how slow that is.</summary>
		Best,
		/// <summary>Give up as little rendering quality as possible to keep the user interface responsive.</summary>
		Responsive,
	}

	/// <summary>Specifies the kind of correction indicator to show.</summary>
	[NoMacCatalyst]
	[Native]
	public enum NSCorrectionIndicatorType : long {
		/// <summary>The indicator shows a proposed correction.</summary>
		Default = 0,
		/// <summary>The indicator offers to revert to the original text after a correction was made.</summary>
		Reversion,
		/// <summary>The indicator shows multiple alternatives the user can choose from.</summary>
		Guesses,
	}

	[NoMacCatalyst]
	[Native]
	public enum NSCorrectionResponse : long {
		/// <summary>To be added.</summary>
		None,
		/// <summary>To be added.</summary>
		Accepted,
		/// <summary>To be added.</summary>
		Rejected,
		/// <summary>To be added.</summary>
		Ignored,
		/// <summary>To be added.</summary>
		Edited,
		/// <summary>To be added.</summary>
		Reverted,
	}

	[NoMacCatalyst]
	[Native]
	public enum NSTextFinderMatchingType : long {
		/// <summary>To be added.</summary>
		Contains = 0,
		/// <summary>To be added.</summary>
		StartsWith = 1,
		/// <summary>To be added.</summary>
		FullWord = 2,
		/// <summary>To be added.</summary>
		EndsWith = 3,
	}

	[NoMacCatalyst]
	[Native]
	public enum NSCharacterCollection : ulong {
		/// <summary>Identity mapping (CID == NSGlyph)</summary>
		IdentityMapping = 0,

		/// <summary>Adobe-CNS1</summary>
		AdobeCns1 = 1,

		/// <summary>Adobe-GB1</summary>
		AdobeGb1 = 2,

		/// <summary>Adobe-Japan1</summary>
		AdobeJapan1 = 3,

		/// <summary>Adobe-Japan2</summary>
		AdobeJapan2 = 4,

		/// <summary>Adobe-Korea1</summary>
		AdobeKorea1 = 5,
	}

	[NoMacCatalyst]
	[Flags]
	[Native]
	public enum NSSpellingState : long {
		/// <summary>To be added.</summary>
		None = 0x0,
		/// <summary>To be added.</summary>
		Spelling = 0x1,
		/// <summary>To be added.</summary>
		Grammar = 0x2,
	}
}
