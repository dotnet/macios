//
// This file contains definitions used in the MediaPlayer namespace
//
// Authors:
//   Miguel de Icaza
//
// Copyright 2009, Novell, Inc.
// Copyright 2011-2015 Xamarin, Inc.
//


#nullable enable

namespace MediaPlayer {
	// NSInteger -> MPMoviePlayerController.h
	/// <summary>An enumeration of possible states in which the <see cref="MediaPlayer.MPMoviePlayerController" /> may be. Used with the <see cref="MediaPlayer.MPMoviePlayerController.PlaybackState" /> property.</summary>
	[NoMac]
	[NoTV]
	[Deprecated (PlatformName.iOS, 9, 0)]
	[MacCatalyst (13, 1)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1)]
	[Native]
	public enum MPMoviePlaybackState : long {
		/// <summary>Playback is stopped.</summary>
		Stopped,
		/// <summary>The movie is playing.</summary>
		Playing,
		/// <summary>Playback is paused.</summary>
		Paused,
		/// <summary>Playback was interrupted.</summary>
		Interrupted,
		/// <summary>The player is seeking forward.</summary>
		SeekingForward,
		/// <summary>The player is seeking backward.</summary>
		SeekingBackward,
	}

	// NSInteger -> MPMoviePlayerController.h
	/// <summary>An enumeration whose values reflect a movie's load state. Used in the <see cref="MediaPlayer.MPMoviePlayerController.LoadState" /> property.</summary>
	[NoMac]
	[NoTV]
	[Deprecated (PlatformName.iOS, 9, 0)]
	[MacCatalyst (13, 1)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1)]
	[Native]
	public enum MPMovieLoadState : long {
		/// <summary>The load state is unknown.</summary>
		Unknown = 0,
		/// <summary>Enough data has been loaded to start playback.</summary>
		Playable = 1 << 0,
		/// <summary>Enough data has been loaded to play through to the end without stopping. Playback starts automatically in this state if autoplay is enabled.</summary>
		PlaythroughOK = 1 << 1,
		/// <summary>Data loading has stalled. Playback is paused automatically in this state if it had started.</summary>
		Stalled = 1 << 2,
	}

	// NSInteger -> MPMoviePlayerController.h
	/// <summary>An enumeration that specifies whether a movie should repeat or not. Used with the <see cref="MediaPlayer.MPMoviePlayerController.RepeatMode" /> property.</summary>
	[NoMac]
	[NoTV]
	[Deprecated (PlatformName.iOS, 9, 0)]
	[MacCatalyst (13, 1)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1)]
	[Native]
	public enum MPMovieRepeatMode : long {
		/// <summary>The movie doesn't repeat.</summary>
		None,
		/// <summary>The movie repeats when it reaches the end.</summary>
		One,
	}

	// NSInteger -> MPMoviePlayerController.h
	/// <summary>An enumeration whose values specify various modes for the <see cref="MediaPlayer.MPMoviePlayerController.ControlStyle" /> property.</summary>
	[NoMac]
	[NoTV]
	[Deprecated (PlatformName.iOS, 9, 0)]
	[MacCatalyst (13, 1)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1)]
	[Native]
	public enum MPMovieControlStyle : long {
		/// <summary>No playback controls are shown.</summary>
		None,
		/// <summary>Shows playback controls for a movie in an embedded view.</summary>
		Embedded,
		/// <summary>Shows playback controls for a movie played in full screen.</summary>
		Fullscreen,
		/// <summary>The default style, which is the same as <see cref="Embedded" />.</summary>
		Default = Embedded,
	}

	// NSInteger -> MPMoviePlayerController.h
	/// <summary>An enumeration whose values specify various ways a movie may have finished.</summary>
	[NoMac]
	[NoTV]
	[Deprecated (PlatformName.iOS, 9, 0)]
	[MacCatalyst (13, 1)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1)]
	[Native]
	public enum MPMovieFinishReason : long {
		/// <summary>The movie reached its end.</summary>
		PlaybackEnded,
		/// <summary>An error occurred during playback.</summary>
		PlaybackError,
		/// <summary>The user stopped playback.</summary>
		UserExited,
	}

	// NSInteger -> MPMoviePlayerController.h
	/// <summary>An enumeration that specifies the movie's media types. Used with the <see cref="MediaPlayer.MPMoviePlayerController.MovieMediaTypes" /> property.</summary>
	[NoMac]
	[NoTV]
	[Deprecated (PlatformName.iOS, 9, 0)]
	[MacCatalyst (13, 1)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1)]
	[Native ("MPMovieMediaTypeMask")]
	[Flags]
	public enum MPMovieMediaType : long {
		/// <summary>The movie has no media.</summary>
		None = 0,
		/// <summary>The movie has video.</summary>
		Video = 1 << 0,
		/// <summary>The movie has audio.</summary>
		Audio = 1 << 1,
	}

	// NSInteger -> MPMoviePlayerController.h
	/// <summary>An enumeration that specifies whether a movie's data is provided by a file or streaming. Used with the <see cref="MediaPlayer.MPMoviePlayerController.SourceType" /> property.</summary>
	[NoMac]
	[NoTV]
	[Deprecated (PlatformName.iOS, 9, 0)]
	[MacCatalyst (13, 1)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1)]
	[Native]
	public enum MPMovieSourceType : long {
		/// <summary>The source type is unknown.</summary>
		Unknown,
		/// <summary>The movie is loaded from a file.</summary>
		File,
		/// <summary>The movie is streamed.</summary>
		Streaming,
	}

	// NSInteger -> MPMoviePlayerController.h
	/// <summary>An enumeration that specifies which frame to use when generating thumbnails.</summary>
	[NoMac]
	[NoTV]
	[Deprecated (PlatformName.iOS, 9, 0)]
	[MacCatalyst (13, 1)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1)]
	[Native]
	public enum MPMovieTimeOption : long {
		/// <summary>Use the key frame nearest to the requested time.</summary>
		NearestKeyFrame,
		/// <summary>Use the frame at the exact requested time.</summary>
		Exact,
	}

	// NSUInteger -> MPMediaItem.h
	/// <summary>An enumeration whose values specify various types of media.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	[Flags]
	public enum MPMediaType : ulong {
		/// <summary>Music.</summary>
		Music = 1 << 0,
		/// <summary>Audio podcasts.</summary>
		Podcast = 1 << 1,
		/// <summary>Audiobooks.</summary>
		AudioBook = 1 << 2,
		/// <summary>Audio content from iTunes U.</summary>
		AudioITunesU = 1 << 3,
		/// <summary>Any type of audio.</summary>
		AnyAudio = 0x00ff,

		/// <summary>Movies.</summary>
		[MacCatalyst (13, 1)]
		Movie = 1 << 8,
		/// <summary>TV shows.</summary>
		[MacCatalyst (13, 1)]
		TVShow = 1 << 9,
		/// <summary>Video podcasts.</summary>
		[MacCatalyst (13, 1)]
		VideoPodcast = 1 << 10,
		/// <summary>Music videos.</summary>
		[MacCatalyst (13, 1)]
		MusicVideo = 1 << 11,
		/// <summary>Video content from iTunes U.</summary>
		[MacCatalyst (13, 1)]
		VideoITunesU = 1 << 12,
		/// <summary>Home videos.</summary>
		[MacCatalyst (13, 1)]
		HomeVideo = 1 << 13,
		/// <summary>Any type of video.</summary>
		[MacCatalyst (13, 1)]
		TypeAnyVideo = 0xff00,
		/// <summary>Any type of media.</summary>
		Any = 0xFFFFFFFFFFFFFFFF,
	}

	// NSInteger -> MPMediaPlaylist.h
	/// <summary>An enumeration whose values specify various types of playlist.</summary>
	[NoMac]
	[NoTV]
	[MacCatalyst (13, 1)]
	[Native]
	[Flags]
	public enum MPMediaPlaylistAttribute : long {
		/// <summary>The playlist has no special attributes.</summary>
		None = 0,
		/// <summary>The playlist was created on the device, instead of being synced from a computer.</summary>
		OnTheGo = (1 << 0), // if set, the playlist was created on a device rather than synced from iTunes
		/// <summary>The playlist is a smart playlist, whose contents are chosen by rules.</summary>
		Smart = (1 << 1),
		/// <summary>The playlist is a Genius playlist.</summary>
		Genius = (1 << 2),
	};

	// NSInteger -> MPMediaQuery.h
	/// <summary>An enumeration whose values specify various ways in which media can be logically grouped.</summary>
	[NoMac]
	[NoTV]
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPMediaGrouping : long {
		/// <summary>Group by title.</summary>
		Title,
		/// <summary>Group by album.</summary>
		Album,
		/// <summary>Group by artist.</summary>
		Artist,
		/// <summary>Group by album artist.</summary>
		AlbumArtist,
		/// <summary>Group by composer.</summary>
		Composer,
		/// <summary>Group by genre.</summary>
		Genre,
		/// <summary>Group by playlist.</summary>
		Playlist,
		/// <summary>Group by podcast title.</summary>
		PodcastTitle,
	}

	// NSInteger -> MPMediaQuery.h
	/// <summary>An enumeration whose values specifies a comparison-type to be used with a <see cref="MediaPlayer.MPMediaPredicate" />.</summary>
	[NoMac]
	[NoTV]
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPMediaPredicateComparison : long {
		/// <summary>The property value must be equal to the predicate value.</summary>
		EqualsTo,
		/// <summary>The property value must contain the predicate value.</summary>
		Contains,
	}

	// NSInteger -> MPMoviePlayerController.h
	/// <summary>An enumeration of video scaling modes. Used with the <see cref="MediaPlayer.MPMoviePlayerController.ScalingMode" /> property.</summary>
	[NoMac]
	[NoTV]
	[Deprecated (PlatformName.iOS, 9, 0)]
	[MacCatalyst (13, 1)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1)]
	[Native]
	public enum MPMovieScalingMode : long {
		/// <summary>The movie isn't scaled.</summary>
		None,
		/// <summary>Scale the movie uniformly until one dimension fits the view.</summary>
		AspectFit,
		/// <summary>Scale the movie uniformly until it fills the view. Part of the movie might be clipped.</summary>
		AspectFill,
		/// <summary>Scale the movie non-uniformly so that both dimensions exactly match the view.</summary>
		Fill,
	}

	// untyped enum -> MPMoviePlayerController.h
	/// <summary>Application developers should not use this deprecated class, but instead use <see cref="MediaPlayer.MPMovieControlStyle" />.</summary>
	[NoMac]
	[MacCatalyst (13, 1)]
	public enum MPMovieControlMode {
		/// <summary>Show the standard playback controls.</summary>
		Default,
		/// <summary>Show only the volume control.</summary>
		VolumeOnly,
		/// <summary>Don't show any controls.</summary>
		Hidden,
	}

	// NSInteger -> /MPMusicPlayerController.h
	/// <summary>An enumeration of states in which the <see cref="MediaPlayer.MPMusicPlayerController" /> may be. Used with the <see cref="MediaPlayer.MPMusicPlayerController.PlaybackState" /> property.</summary>
	[NoMac]
	[TV (14, 0)]
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPMusicPlaybackState : long {
		/// <summary>Playback is stopped.</summary>
		Stopped,
		/// <summary>Music is playing.</summary>
		Playing,
		/// <summary>Playback is paused.</summary>
		Paused,
		/// <summary>Playback was interrupted.</summary>
		Interrupted,
		/// <summary>The player is seeking forward.</summary>
		SeekingForward,
		/// <summary>The player is seeking backward.</summary>
		SeekingBackward,
	}

	// NSInteger -> /MPMusicPlayerController.h
	/// <summary>An enumeration of music repeat modes. Used with the <see cref="MediaPlayer.MPMusicPlayerController.RepeatMode" /> property.</summary>
	[NoMac]
	[TV (14, 0)]
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPMusicRepeatMode : long {
		/// <summary>Use the user's preferred repeat mode.</summary>
		Default,
		/// <summary>Don't repeat.</summary>
		None,
		/// <summary>Repeat the current item.</summary>
		One,
		/// <summary>Repeat the current playlist.</summary>
		All,
	}

	// NSInteger -> /MPMusicPlayerController.h
	/// <summary>An enumeration of shuffle modes for use with the <see cref="MediaPlayer.MPMusicPlayerController.ShuffleMode" /> property.</summary>
	[NoMac]
	[TV (14, 0)]
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPMusicShuffleMode : long {
		/// <summary>Use the user's preferred shuffle mode.</summary>
		Default,
		/// <summary>Don't shuffle.</summary>
		Off,
		/// <summary>Shuffle songs.</summary>
		Songs,
		/// <summary>Shuffle albums.</summary>
		Albums,
	}

#if !MONOMAC
	/// <param name="property">The property kind.</param>
	/// <param name="value">The value associated with the property</param>
	/// <param name="stop">Reference value, can be used to stop the enumeration.</param>
	/// <summary>The delegate to be used as the <c>enumerator</c> argument to <see cref="MPMediaEntity.EnumerateValues(Foundation.NSSet,MediaPlayer.MPMediaItemEnumerator)" />.</summary>
#else
	/// <param name="property">The property kind.</param>
	/// <param name="value">The value associated with the property</param>
	/// <param name="stop">Reference value, can be used to stop the enumeration.</param>
	/// <summary>The delegate to be used as the <c>enumerator</c> argument to <see cref="MPMediaItem.EnumerateValues(Foundation.NSSet,MediaPlayer.MPMediaItemEnumerator)" />.</summary>
#endif
	public delegate void MPMediaItemEnumerator (string property, NSObject value, ref bool stop);

	/// <summary>Specifies how the items in the queue are shuffled during playback.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPShuffleType : long {
		/// <summary>Nothing is shuffled.</summary>
		Off,
		/// <summary>Individual items are shuffled.</summary>
		Items,
		/// <summary>Collections, such as albums, are shuffled.</summary>
		Collections,
	}

	/// <summary>Specifies how the items in the queue are repeated during playback.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPRepeatType : long {
		/// <summary>Nothing is repeated.</summary>
		Off,
		/// <summary>The current item is repeated.</summary>
		One,
		/// <summary>The current container or playlist is repeated.</summary>
		All,
	}

	/// <summary>Specifies how long a change to a language option lasts.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPChangeLanguageOptionSetting : long {
		/// <summary>The language option isn't changed.</summary>
		None,
		/// <summary>The change applies only to the item that's currently playing.</summary>
		NowPlayingItemOnly,
		/// <summary>The change applies to all future playback.</summary>
		Permanent,
	}

	// NSInteger -> MPRemoteCommand.h
	/// <summary>Enumerates values that indicate whether a command succeeded, failed, or cannot play the kind of media requested.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPRemoteCommandHandlerStatus : long {
		/// <summary>Indicates that the command succeeded.</summary>
		Success = 0,
		/// <summary>Indicates that there was no such content to play.</summary>
		NoSuchContent = 100,
		/// <summary>Indicates that no item was playing, so the command could not be meaningfuly received.</summary>
		[MacCatalyst (13, 1)]
		NoActionableNowPlayingItem = 110,
		/// <summary>The command couldn't run because a required device, such as headphones, isn't available.</summary>
		[MacCatalyst (13, 1)]
		DeviceNotFound = 120,
		/// <summary>Indicates that the command failed.</summary>
		CommandFailed = 200,
	}

	// NSUInteger -> MPRemoteCommandEvent.h
	/// <summary>Enumerates values that indicate whether the command began or ended a seek operation.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPSeekCommandEventType : ulong {
		/// <summary>The command started a seek operation.</summary>
		BeginSeeking,
		/// <summary>The command ended a seek operation.</summary>
		EndSeeking,
	}

	/// <summary>Specifies the kind of a language option for the item that's currently playing.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPNowPlayingInfoLanguageOptionType : ulong {
		/// <summary>An audio language option.</summary>
		Audible,
		/// <summary>A text language option, such as subtitles.</summary>
		Legible,
	}

	/// <summary>Enumerates error codes in the Media Player domain.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	[ErrorDomain ("MPErrorDomain")]
	public enum MPErrorCode : long {
		/// <summary>An unknown error occurred.</summary>
		Unknown,
		/// <summary>Permission was denied.</summary>
		PermissionDenied,
		/// <summary>iCloud services were not enabled.</summary>
		CloudServiceCapabilityMissing,
		/// <summary>A connection to the network could not be established.</summary>
		NetworkConnectionFailed,
		/// <summary>The identifier was not found in the storefront.</summary>
		NotFound,
		/// <summary>The operation was not supported.</summary>
		NotSupported,
		/// <summary>The operation was cancelled.</summary>
		Cancelled,
		/// <summary>A request timed out.</summary>
		RequestTimedOut,
	}

	/// <summary>Enumerates the status of the application's permission to access the media library.</summary>
	[NoMac]
	[NoTV]
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPMediaLibraryAuthorizationStatus : long {
		/// <summary>The user has not interacted with the permissions dialog.</summary>
		NotDetermined = 0,
		/// <summary>The user has denied permission.</summary>
		Denied,
		/// <summary>Access is denied and the user may not change permission.</summary>
		Restricted,
		/// <summary>The user has granted permission.</summary>
		Authorized,
	}

	/// <summary>Specifies the type of media that's currently playing.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPNowPlayingInfoMediaType : ulong {
		/// <summary>There is no Now Playing item.</summary>
		None = 0,
		/// <summary>Audio is playing.</summary>
		Audio,
		/// <summary>Video is playing.</summary>
		Video,
	}

	/// <summary>Specifies the playback state of the app that's currently playing media.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPNowPlayingPlaybackState : ulong {
		/// <summary>The playback state is unknown.</summary>
		Unknown = 0,
		/// <summary>Media is playing.</summary>
		Playing,
		/// <summary>Playback is paused.</summary>
		Paused,
		/// <summary>Playback is stopped.</summary>
		Stopped,
		/// <summary>Playback was interrupted.</summary>
		Interrupted,
	}
}
