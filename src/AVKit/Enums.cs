
#nullable enable

namespace AVKit {

#if MONOMAC
	// this enum only exists for OSX (not iOS)
	/// <summary>Determines which user interface elements are visible in the AVPlayerView</summary>
	[Native]
	public enum AVPlayerViewControlsStyle : long {
		/// <summary>Do not show any controls.</summary>
		None,
		/// <summary>Use inline controls.</summary>
		Inline,
		/// <summary>Use floating cnotrols.</summary>
		Floating,
		/// <summary>Use minimal controls.</summary>
		Minimal,
		/// <summary>Use the default style (Inline)</summary>
		Default = Inline,
	}
#endif

	// The version of the AVError.h header file in the tvOS SDK is much newer than in the iOS SDKs,
	// (copyright 2016 vs 2019), so this is reflecting the tvOS SDK.
	/// <summary>Enumeration of error states that can occur while using AVKit.</summary>
	[NoMac]
	[MacCatalyst (13, 1)]
	[Native]
	[ErrorDomain ("AVKitErrorDomain")]
	public enum AVKitError : long {
		/// <summary>No error occurred.</summary>
		None = 0,
		/// <summary>An unknown error occurred.</summary>
		Unknown = -1000,
		/// <summary>Picture in Picture failed to start.</summary>
		PictureInPictureStartFailed = -1001,
		/// <summary>The content rating of the media is missing or isn't recognized.</summary>
		ContentRatingUnknown = -1100,
		/// <summary>Restriction settings don't allow access to the content, but the user can override them by entering the passcode.</summary>
		ContentDisallowedByPasscode = -1101,
		/// <summary>An installed profile sets restrictions that don't allow access to the content, and the user can't override them by entering the passcode.</summary>
		ContentDisallowedByProfile = -1102,
		/// <summary>The recording failed.</summary>
		RecordingFailed = -1200,
	}

	/// <summary>Enumerates which audio route is selected.</summary>
	[NoTV]
	[NoMac]
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVAudioSessionRouteSelection : long {
		/// <summary>No route is selected.</summary>
		None = 0,
		/// <summary>The local route, such as the device's speaker, is selected.</summary>
		Local = 1,
		/// <summary>An external route, such as a wireless speaker, is selected.</summary>
		External = 2,
	}

	/// <summary>Enumerates the states of the button of a route picker view.</summary>
	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[Native]
	public enum AVRoutePickerViewButtonState : long {
		/// <summary>The normal state.</summary>
		Normal,
		/// <summary>The normal state, while the button is highlighted.</summary>
		NormalHighlighted,
		/// <summary>The active state, which means that a route other than the local device is in use.</summary>
		Active,
		/// <summary>The active state, while the button is highlighted.</summary>
		ActiveHighlighted,
	}

	/// <summary>Enumerates the reasons the state of the legible media options menu changed.</summary>
	[NoTV, Mac (26, 4), iOS (26, 4), MacCatalyst (26, 4)]
	[Native]
	public enum AVLegibleMediaOptionsMenuStateChangeReason : long {
		/// <summary>There's no specific reason.</summary>
		None = 0,
		/// <summary>The language of the selected option doesn't match the language of the audio.</summary>
		LanguageMismatch,
	}

	/// <summary>Enumerates the contents of the legible media options menu.</summary>
	[Flags]
	[NoTV, Mac (26, 4), iOS (26, 4), MacCatalyst (26, 4)]
	[Native]
	public enum AVLegibleMediaOptionsMenuContents : long {
		/// <summary>The legible media options, such as subtitles and captions.</summary>
		Legible = 1L << 0,
		/// <summary>The option to change the appearance of captions.</summary>
		CaptionAppearance = 1L << 1,
		/// <summary>All the contents.</summary>
		All = Legible | CaptionAppearance,
	}

	/// <summary>Enumerates the playback states of a playback user interface.</summary>
	[NoTV, NoMac, iOS (27, 0), MacCatalyst (27, 0)]
	[Native]
	public enum AVPlaybackUserInterfacePlaybackState : long {
		/// <summary>Normal playback.</summary>
		Normal = 0,
		/// <summary>The user is scanning through the content.</summary>
		Scanning,
		/// <summary>The user is scrubbing through the content.</summary>
		Scrubbing,
	}

	/// <summary>Enumerates the seek capabilities of a playback user interface.</summary>
	[Flags]
	[NoTV, NoMac, iOS (27, 0), MacCatalyst (27, 0)]
	[Native]
	public enum AVPlaybackUserInterfaceSeekCapabilities : ulong {
		/// <summary>No seek capabilities.</summary>
		None = 0,
		/// <summary>The user can scan forward.</summary>
		ScanForward = 1uL << 0,
		/// <summary>The user can scan backward.</summary>
		ScanBackward = 1uL << 1,
		/// <summary>The user can seek to a specific time.</summary>
		Seek = 1uL << 2,
	}

	/// <summary>Enumerates the types of segments on a playback timeline.</summary>
	[NoTV, NoMac, iOS (27, 0), MacCatalyst (27, 0)]
	[Native]
	public enum AVPlaybackUserInterfaceTimelineSegmentType : long {
		/// <summary>The primary content.</summary>
		Primary = 0,
		/// <summary>An advertisement.</summary>
		Advertisement,
		/// <summary>Bonus content.</summary>
		Bonus,
		/// <summary>The credits.</summary>
		Credits,
		/// <summary>An introduction.</summary>
		Intro,
		/// <summary>A recap of earlier content.</summary>
		Recap,
		/// <summary>A trailer.</summary>
		Trailer,
		/// <summary>Any other kind of content.</summary>
		Other,
	}

}
