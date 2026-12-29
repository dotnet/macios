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

	/// <summary>Specifies how the user responded to an automatic correction.</summary>
	[NoMacCatalyst]
	[Native]
	public enum NSCorrectionResponse : long {
		/// <summary>The user didn't respond.</summary>
		None,
		/// <summary>The user accepted the correction.</summary>
		Accepted,
		/// <summary>The user rejected the correction.</summary>
		Rejected,
		/// <summary>The user ignored the correction and kept going.</summary>
		Ignored,
		/// <summary>The user accepted the correction, and then changed the corrected word to something other than the original word.</summary>
		Edited,
		/// <summary>The user accepted the correction, and then reverted it back to the original word.</summary>
		Reverted,
	}

	/// <summary>Specifies how the search text is matched by a <see cref="NSTextFinder" />.</summary>
	[NoMacCatalyst]
	[Native]
	public enum NSTextFinderMatchingType : long {
		/// <summary>Matches text that contains the search text.</summary>
		Contains = 0,
		/// <summary>Matches text that starts with the search text.</summary>
		StartsWith = 1,
		/// <summary>Matches text that is the search text as a full word.</summary>
		FullWord = 2,
		/// <summary>Matches text that ends with the search text.</summary>
		EndsWith = 3,
	}

	/// <summary>Enumerates the character collections that map character identifiers (CIDs) to glyphs.</summary>
	[NoMacCatalyst]
	[Native]
	public enum NSCharacterCollection : ulong {
		/// <summary>The identity mapping, where the character identifier is the glyph.</summary>
		IdentityMapping = 0,

		/// <summary>The Adobe-CNS1 character collection (traditional Chinese).</summary>
		AdobeCns1 = 1,

		/// <summary>The Adobe-GB1 character collection (simplified Chinese).</summary>
		AdobeGb1 = 2,

		/// <summary>The Adobe-Japan1 character collection.</summary>
		AdobeJapan1 = 3,

		/// <summary>The Adobe-Japan2 character collection.</summary>
		AdobeJapan2 = 4,

		/// <summary>The Adobe-Korea1 character collection.</summary>
		AdobeKorea1 = 5,
	}

	/// <summary>Specifies which spelling and grammar indicators to show for text with the spelling state attribute.</summary>
	[NoMacCatalyst]
	[Flags]
	[Native]
	public enum NSSpellingState : long {
		/// <summary>No indicator is shown.</summary>
		None = 0x0,
		/// <summary>The spelling indicator is shown.</summary>
		Spelling = 0x1,
		/// <summary>The grammar indicator is shown.</summary>
		Grammar = 0x2,
	}
}
