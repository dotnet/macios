//
// MAEnums.cs: enumarations for iOS (7+) MediaAccessibility framework
//
// Authors:
//   Aaron Bockover (abock@xamarin.com)
//
// Copyright 2013, 2015 Xamarin Inc.

using CoreFoundation;
using CoreGraphics;
using CoreText;

namespace MediaAccessibility {

	/// <summary>Enumerates values that indicate whether to use the system's or the user's caption appearance settings.</summary>
	[Native]
	public enum MACaptionAppearanceDomain : long {
		/// <summary>The system defaults, which don't change during a user session. Use these for comparison, not to render captions.</summary>
		Default = 0,
		/// <summary>The user's preferences. Use these to render captions.</summary>
		User = 1,
		/// <summary>Represents the caption appearance preferences for video conferencing.</summary>
		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		VideoConferencing = 2,
	}

	/// <summary>Enumerates values that indicate whether to display captions only for translation, always, or only if an audio track language differs from the system.</summary>
	[Native]
	public enum MACaptionAppearanceDisplayType : long {
		/// <summary>Display only forced captions, such as translations of foreign-language dialog.</summary>
		ForcedOnly = 0,
		/// <summary>Display captions in the system language when the language of the audio track is different, if such captions are available.</summary>
		Automatic = 1,
		/// <summary>Always display the best available captions, whether closed captions, SDH or subtitles.</summary>
		AlwaysOn = 2,
	}

	/// <summary>Enumerates values that indicate whether to override a setting with the value that is supplied by the media, if present.</summary>
	[Native]
	public enum MACaptionAppearanceBehavior : long {
		/// <summary>The preference value overrides any value defined by the content, the app or elsewhere.</summary>
		UseValue = 0,
		/// <summary>A value defined by the content, the app or elsewhere overrides the preference value; the preference value is only used when no other value is defined.</summary>
		UseContentIfAvailable = 1,
	}

	/// <summary>Enumerated values that control the font for the captions.</summary>
	[Native]
	public enum MACaptionAppearanceFontStyle : long {
		/// <summary>The default font style.</summary>
		Default = 0,
		/// <summary>A monospaced font with serifs, similar to Courier.</summary>
		MonospacedWithSerif = 1,
		/// <summary>A proportional font with serifs, similar to Times New Roman.</summary>
		ProportionalWithSerif = 2,
		/// <summary>A monospaced font without serifs, similar to Helvetica Monospaced.</summary>
		MonospacedWithoutSerif = 3,
		/// <summary>A proportional font without serifs, similar to Arial.</summary>
		ProportionalWithoutSerif = 4,
		/// <summary>A casual font, similar to Dom and Impress.</summary>
		Casual = 5,
		/// <summary>A cursive font, similar to Coronet and Marigold.</summary>
		Cursive = 6,
		/// <summary>A small capitals font, similar to Engravers Gothic.</summary>
		SmallCapital = 7,
	}

	/// <summary>Enumerates values that indicate whether to raise caption text, use drop shadows on them, or etc.</summary>
	[Native]
	public enum MACaptionAppearanceTextEdgeStyle : long {
		/// <summary>The text edge style isn't defined.</summary>
		Undefined = 0,
		/// <summary>The text edges have no special style.</summary>
		None = 1,
		/// <summary>The text appears raised.</summary>
		Raised = 2,
		/// <summary>The text appears depressed (engraved).</summary>
		Depressed = 3,
		/// <summary>The text has a uniform outline.</summary>
		Uniform = 4,
		/// <summary>The text has a drop shadow.</summary>
		DropShadow = 5,
	}
}
