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
		/// <summary>To be added.</summary>
		Default = 0,
		/// <summary>To be added.</summary>
		MonospacedWithSerif = 1,
		/// <summary>To be added.</summary>
		ProportionalWithSerif = 2,
		/// <summary>To be added.</summary>
		MonospacedWithoutSerif = 3,
		/// <summary>To be added.</summary>
		ProportionalWithoutSerif = 4,
		/// <summary>To be added.</summary>
		Casual = 5,
		/// <summary>To be added.</summary>
		Cursive = 6,
		/// <summary>To be added.</summary>
		SmallCapital = 7,
	}

	/// <summary>Enumerates values that indicate whether to raise caption text, use drop shadows on them, or etc.</summary>
	[Native]
	public enum MACaptionAppearanceTextEdgeStyle : long {
		/// <summary>To be added.</summary>
		Undefined = 0,
		/// <summary>To be added.</summary>
		None = 1,
		/// <summary>To be added.</summary>
		Raised = 2,
		/// <summary>To be added.</summary>
		Depressed = 3,
		/// <summary>To be added.</summary>
		Uniform = 4,
		/// <summary>To be added.</summary>
		DropShadow = 5,
	}
}
