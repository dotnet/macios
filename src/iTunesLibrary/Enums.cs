// Copyright 2018, Microsoft Corp.
//
// Permission is hereby granted, free of charge, to any person obtaining
// a copy of this software and associated documentation files (the
// "Software"), to deal in the Software without restriction, including
// without limitation the rights to use, copy, modify, merge, publish,
// distribute, sublicense, and/or sell copies of the Software, and to
// permit persons to whom the Software is furnished to do so, subject to
// the following conditions:
// 
// The above copyright notice and this permission notice shall be
// included in all copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
// EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
// MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND
// NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE
// LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION
// OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION
// WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
//
//

namespace iTunesLibrary {

	/// <summary>Specifies the format of the image data of an <see cref="ITLibArtwork" />.</summary>
	[Native]
	public enum ITLibArtworkFormat : ulong {
		/// <summary>The image data format is unknown.</summary>
		None = 0,
		/// <summary>The image data is a bitmap.</summary>
		Bitmap = 1,
		/// <summary>The image data is a JPEG image.</summary>
		Jpeg = 2,
		/// <summary>The image data is a JPEG 2000 image.</summary>
		Jpeg2000 = 3,
		/// <summary>The image data is a GIF image.</summary>
		Gif = 4,
		/// <summary>The image data is a PNG image.</summary>
		Png = 5,
		/// <summary>The image data is a BMP image.</summary>
		Bmp = 6,
		/// <summary>The image data is a TIFF image.</summary>
		Tiff = 7,
		/// <summary>The image data is a PICT image.</summary>
		Pict = 8,
	}

	/// <summary>Specifies the media kind of an <see cref="ITLibMediaItem" />.</summary>
	[Native]
	public enum ITLibMediaItemMediaKind : ulong {
		/// <summary>The media kind is unknown.</summary>
		Unknown = 1,
		/// <summary>The media item is a song.</summary>
		Song = 2,
		/// <summary>The media item is a movie.</summary>
		Movie = 3,
		/// <summary>The media item is an audio or video podcast.</summary>
		Podcast = 4,
		/// <summary>The media item is an audiobook.</summary>
		Audiobook = 5,
		/// <summary>The media item is a PDF file that is part of a music album.</summary>
		PdfBooklet = 6,
		/// <summary>The media item is a music video.</summary>
		MusicVideo = 7,
		/// <summary>The media item is a TV show.</summary>
		TVShow = 8,
		/// <summary>The media item is a QuickTime movie with embedded Flash. This value is deprecated.</summary>
		InteractiveBooklet = 9,
		/// <summary>The media item is a movie that isn't from the iTunes Store.</summary>
		HomeVideo = 12,
		/// <summary>The media item is an iOS ringtone.</summary>
		Ringtone = 14,
		/// <summary>The media item is an iTunes Extra or an iTunes LP.</summary>
		DigitalBooklet = 15,
		/// <summary>The media item is an iPhone or iPod touch app.</summary>
		iOSApplication = 16,
		/// <summary>The media item is a voice memo recorded on an iPod or iPhone.</summary>
		VoiceMemo = 17,
		/// <summary>The media item is an iTunes U audio or video file.</summary>
		iTunesU = 18,
		/// <summary>The media item is an EPUB or iBooks Author book.</summary>
		Book = 19,
		/// <summary>The media item is a PDF file that is treated as a book, unless the user changes it.</summary>
		PdfBook = 20,
		/// <summary>The media item is an iOS alert tone that isn't a protected ringtone.</summary>
		AlertTone = 21,
	}

	/// <summary>Specifies the content rating of the lyrics of an <see cref="ITLibMediaItem" />.</summary>
	[Native]
	public enum ITLibMediaItemLyricsContentRating : ulong {
		/// <summary>The lyrics have no rating.</summary>
		None = 0,
		/// <summary>The lyrics contain explicit language.</summary>
		Explicit = 1,
		/// <summary>The lyrics don't contain explicit language.</summary>
		Clean = 2,
	}

	/// <summary>Specifies the location type of an <see cref="ITLibMediaItem" />.</summary>
	[Native]
	public enum ITLibMediaItemLocationType : ulong {
		/// <summary>The location type is unknown.</summary>
		Unknown = 0,
		/// <summary>The location is a local file.</summary>
		File = 1,
		/// <summary>The location is a URL, for example for a podcast.</summary>
		Url = 2,
		/// <summary>The location is a remote file.</summary>
		Remote = 3,
	}

	/// <summary>Specifies the play status of an <see cref="ITLibMediaItem" />.</summary>
	[Native]
	public enum ITLibMediaItemPlayStatus : ulong {
		/// <summary>The media item has been played, or its play status isn't tracked.</summary>
		None = 0,
		/// <summary>The media item has been partially played.</summary>
		PartiallyPlayed = 1,
		/// <summary>The media item hasn't been played. The user can also set this status manually.</summary>
		Unplayed = 2,
	}

	/// <summary>Specifies the kind of a distinguished playlist, such as the built-in Music or Movies playlists.</summary>
	[Native]
	public enum ITLibDistinguishedPlaylistKind : ulong {
		/// <summary>The playlist isn't a distinguished playlist.</summary>
		None = 0,
		/// <summary>The playlist contains all the movies in the library.</summary>
		Movies = 1,
		/// <summary>The playlist contains all the TV shows in the library.</summary>
		TVShows = 2,
		/// <summary>The playlist contains all the music in the library.</summary>
		Music = 3,
		/// <summary>The playlist contains all the audiobooks in the library.</summary>
		Audiobooks = 4,
		/// <summary>The playlist contains all the books in the library. This is the same value as <see cref="Audiobooks" />.</summary>
		Books = Audiobooks,
		/// <summary>The playlist contains all the ringtones in the library.</summary>
		Ringtones = 5,
		/// <summary>The playlist contains all the podcasts in the library.</summary>
		Podcasts = 7,
		/// <summary>The playlist contains all the voice memos in the library.</summary>
		VoiceMemos = 14,
		/// <summary>The playlist contains all the user's purchases from the iTunes Store.</summary>
		Purchases = 16,
		/// <summary>The playlist contains the user's iTunes U items.</summary>
		iTunesU = 26,
		/// <summary>The playlist is the default 90s music playlist.</summary>
		NightiesMusic = 42,
		/// <summary>The playlist is the default Top Rated smart playlist.</summary>
		MyTopRated = 43,
		/// <summary>The playlist is the default 25 Most Played smart playlist.</summary>
		Top25MostPlayed = 44,
		/// <summary>The playlist is the default Recently Played smart playlist.</summary>
		RecentlyPlayed = 45,
		/// <summary>The playlist is the default Recently Added smart playlist.</summary>
		RecentlyAdded = 46,
		/// <summary>The playlist is the default Music Videos smart playlist.</summary>
		MusicVideos = 47,
		/// <summary>The playlist is the default Classical Music smart playlist.</summary>
		ClassicalMusic = 48,
		/// <summary>The playlist contains all the music videos in the library. This isn't the same as the default Music Videos smart playlist.</summary>
		LibraryMusicVideos = 49,
		/// <summary>The playlist contains all the home videos in the library.</summary>
		HomeVideos = 50,
		/// <summary>The playlist contains all the user's iOS apps.</summary>
		Applications = 51,
		/// <summary>The playlist contains the user's loved songs.</summary>
		LovedSongs = 52,
		/// <summary>The playlist is the default Music Shows and Movies smart playlist.</summary>
		MusicShowsAndMovies = 53,
	}

	/// <summary>Specifies the kind of an <see cref="ITLibPlaylist" />.</summary>
	[Native]
	public enum ITLibPlaylistKind : ulong {
		/// <summary>A normal playlist, created by the user or by iTunes.</summary>
		Regular,
		/// <summary>A smart playlist, whose contents are generated from a set of rules.</summary>
		Smart,
		/// <summary>A saved Genius playlist.</summary>
		Genius,
		/// <summary>A playlist folder, created by the user or by iTunes.</summary>
		Folder,
		/// <summary>A Genius Mix playlist.</summary>
		GeniusMix,
	}

	/// <summary>Specifies the features that an iTunes library supports.</summary>
	[Native]
	public enum ITLibExportFeature : ulong {
		/// <summary>No features are supported.</summary>
		ITLibExportFeatureNone = 0,
	}

	/// <summary>Specifies options for loading an <see cref="ITLibrary" />.</summary>
	[Native]
	public enum ITLibInitOptions : ulong {
		/// <summary>Load the library immediately when the <see cref="ITLibrary" /> instance is created.</summary>
		None = 0,
		/// <summary>Don't load the library until data is requested for the first time.</summary>
		LazyLoadData = 1,
	}

	/// <summary>Identifies the properties of an <see cref="ITLibMediaItem" />.</summary>
	public enum MediaItemProperty {
		/// <summary>The title of the album.</summary>
		[Field ("ITLibMediaItemPropertyAlbumTitle")]
		AlbumTitle,
		/// <summary>The title of the album that should be used for sorting.</summary>
		[Field ("ITLibMediaItemPropertySortAlbumTitle")]
		SortAlbumTitle,
		/// <summary>The artist associated with the album.</summary>
		[Field ("ITLibMediaItemPropertyAlbumArtist")]
		AlbumArtist,
		/// <summary>The rating of the album.</summary>
		[Field ("ITLibMediaItemPropertyAlbumRating")]
		AlbumRating,
		/// <summary>Whether the rating of the album is computed.</summary>
		[Field ("ITLibMediaItemPropertyAlbumRatingComputed")]
		AlbumRatingComputed,
		/// <summary>The artist associated with the album that should be used for sorting.</summary>
		[Field ("ITLibMediaItemPropertySortAlbumArtist")]
		SortAlbumArtist,
		/// <summary>Whether the album is gapless.</summary>
		[Field ("ITLibMediaItemPropertyAlbumIsGapless")]
		AlbumIsGapless,
		/// <summary>Whether the album is a compilation.</summary>
		[Field ("ITLibMediaItemPropertyAlbumIsCompilation")]
		AlbumIsCompilation,
		/// <summary>The number of discs in the album.</summary>
		[Field ("ITLibMediaItemPropertyAlbumDiscCount")]
		AlbumDiscCount,
		/// <summary>The number of the disc that contains the media item.</summary>
		[Field ("ITLibMediaItemPropertyAlbumDiscNumber")]
		AlbumDiscNumber,
		/// <summary>The number of tracks in the album.</summary>
		[Field ("ITLibMediaItemPropertyAlbumTrackCount")]
		AlbumTrackCount,
		/// <summary>The name of the artist.</summary>
		[Field ("ITLibMediaItemPropertyArtistName")]
		ArtistName,
		/// <summary>The name of the artist that should be used for sorting.</summary>
		[Field ("ITLibMediaItemPropertySortArtistName")]
		SortArtistName,
		/// <summary>Whether the video is high definition.</summary>
		[Field ("ITLibMediaItemPropertyVideoIsHD")]
		VideoIsHD,
		/// <summary>The width of the video.</summary>
		[Field ("ITLibMediaItemPropertyVideoWidth")]
		VideoWidth,
		/// <summary>The height of the video.</summary>
		[Field ("ITLibMediaItemPropertyVideoHeight")]
		VideoHeight,
		/// <summary>The name of the TV series that the video belongs to.</summary>
		[Field ("ITLibMediaItemPropertyVideoSeries")]
		VideoSeries,
		/// <summary>The name of the TV series that the video belongs to, for sorting.</summary>
		[Field ("ITLibMediaItemPropertyVideoSortSeries")]
		VideoSortSeries,
		/// <summary>The TV season that the video belongs to.</summary>
		[Field ("ITLibMediaItemPropertyVideoSeason")]
		VideoSeason,
		/// <summary>The TV episode of the video.</summary>
		[Field ("ITLibMediaItemPropertyVideoEpisode")]
		VideoEpisode,
		/// <summary>The order of the TV episode of the video.</summary>
		[Field ("ITLibMediaItemPropertyVideoEpisodeOrder")]
		VideoEpisodeOrder,
		/// <summary>Whether the media item has artwork.</summary>
		[Field ("ITLibMediaItemPropertyHasArtwork")]
		HasArtwork,
		/// <summary>The bit rate of the media item, in kbps.</summary>
		[Field ("ITLibMediaItemPropertyBitRate")]
		BitRate,
		/// <summary>The tempo of the media item, in beats per minute.</summary>
		[Field ("ITLibMediaItemPropertyBeatsPerMinute")]
		BeatsPerMinute,
		/// <summary>The podcast category of the media item.</summary>
		[Field ("ITLibMediaItemPropertyCategory")]
		Category,
		/// <summary>The comments associated with the media item.</summary>
		[Field ("ITLibMediaItemPropertyComments")]
		Comments,
		/// <summary>The name of the composer.</summary>
		[Field ("ITLibMediaItemPropertyComposer")]
		Composer,
		/// <summary>The name of the composer that should be used for sorting.</summary>
		[Field ("ITLibMediaItemPropertySortComposer")]
		SortComposer,
		/// <summary>The extended content rating of the media item.</summary>
		[Field ("ITLibMediaItemPropertyContentRating")]
		ContentRating,
		/// <summary>The content rating of the lyrics, as an <see cref="ITLibMediaItemLyricsContentRating" /> value.</summary>
		[Field ("ITLibMediaItemPropertyLyricsContentRating")]
		LyricsContentRating,
		/// <summary>The date and time the media item was added to the library.</summary>
		[Field ("ITLibMediaItemPropertyAddedDate")]
		AddedDate,
		/// <summary>The date and time the media item was last modified.</summary>
		[Field ("ITLibMediaItemPropertyModifiedDate")]
		ModifiedDate,
		/// <summary>The podcast description of the media item.</summary>
		[Field ("ITLibMediaItemPropertyDescription")]
		Description,
		/// <summary>Whether the user has disabled the media item.</summary>
		[Field ("ITLibMediaItemPropertyIsUserDisabled")]
		IsUserDisabled,
		/// <summary>The type of the file that the media item refers to.</summary>
		[Field ("ITLibMediaItemPropertyFileType")]
		FileType,
		/// <summary>The genre of the media item.</summary>
		[Field ("ITLibMediaItemPropertyGenre")]
		Genre,
		/// <summary>The grouping of the media item.</summary>
		[Field ("ITLibMediaItemPropertyGrouping")]
		Grouping,
		/// <summary>Whether the media item is a video.</summary>
		[Field ("ITLibMediaItemPropertyIsVideo")]
		IsVideo,
		/// <summary>The file kind of the media item, such as MPEG audio file.</summary>
		[Field ("ITLibMediaItemPropertyKind")]
		Kind,
		/// <summary>The title of the media item.</summary>
		[Field ("ITLibMediaItemPropertyTitle")]
		Title,
		/// <summary>The title of the media item that should be used for sorting.</summary>
		[Field ("ITLibMediaItemPropertySortTitle")]
		SortTitle,
		/// <summary>The volume normalization energy applied to the media item.</summary>
		[Field ("ITLibMediaItemPropertyVolumeNormalizationEnergy")]
		VolumeNormalizationEnergy,
		/// <summary>The number of times the media item has been played.</summary>
		[Field ("ITLibMediaItemPropertyPlayCount")]
		PlayCount,
		/// <summary>The date and time the media item was last played.</summary>
		[Field ("ITLibMediaItemPropertyLastPlayDate")]
		LastPlayDate,
		/// <summary>The play status of the media item, as an <see cref="ITLibMediaItemPlayStatus" /> value.</summary>
		[Field ("ITLibMediaItemPropertyPlayStatus")]
		PlayStatus,
		/// <summary>Whether the media item is DRM protected.</summary>
		[Field ("ITLibMediaItemPropertyIsDRMProtected")]
		IsDrmProtected,
		/// <summary>Whether the media item was purchased.</summary>
		[Field ("ITLibMediaItemPropertyIsPurchased")]
		IsPurchased,
		/// <summary>The number of movements in the work.</summary>
		[Field ("ITLibMediaItemPropertyMovementCount")]
		MovementCount,
		/// <summary>The name of the movement.</summary>
		[Field ("ITLibMediaItemPropertyMovementName")]
		MovementName,
		/// <summary>The number of the movement in the work.</summary>
		[Field ("ITLibMediaItemPropertyMovementNumber")]
		MovementNumber,
		/// <summary>The rating of the media item.</summary>
		[Field ("ITLibMediaItemPropertyRating")]
		Rating,
		/// <summary>Whether the rating of the media item is computed.</summary>
		[Field ("ITLibMediaItemPropertyRatingComputed")]
		RatingComputed,
		/// <summary>The date the media item was released.</summary>
		[Field ("ITLibMediaItemPropertyReleaseDate")]
		ReleaseDate,
		/// <summary>The sample rate of the media item, in samples per second.</summary>
		[Field ("ITLibMediaItemPropertySampleRate")]
		SampleRate,
		/// <summary>The size of the media item on disk, in bytes. Use <see cref="FileSize" /> instead.</summary>
		[Field ("ITLibMediaItemPropertySize")]
		Size,
		/// <summary>The size of the media item on disk, in bytes.</summary>
		[Field ("ITLibMediaItemPropertyFileSize")]
		FileSize,
		/// <summary>The number of times the media item has been skipped.</summary>
		[Field ("ITLibMediaItemPropertyUserSkipCount")]
		UserSkipCount,
		/// <summary>The date and time the media item was last skipped.</summary>
		[Field ("ITLibMediaItemPropertySkipDate")]
		SkipDate,
		/// <summary>The time where playback starts, in milliseconds.</summary>
		[Field ("ITLibMediaItemPropertyStartTime")]
		StartTime,
		/// <summary>The time where playback stops, in milliseconds.</summary>
		[Field ("ITLibMediaItemPropertyStopTime")]
		StopTime,
		/// <summary>The length of the media item, in milliseconds.</summary>
		[Field ("ITLibMediaItemPropertyTotalTime")]
		TotalTime,
		/// <summary>The position of the media item in its album.</summary>
		[Field ("ITLibMediaItemPropertyTrackNumber")]
		TrackNumber,
		/// <summary>The location type of the media item, as an <see cref="ITLibMediaItemLocationType" /> value.</summary>
		[Field ("ITLibMediaItemPropertyLocationType")]
		LocationType,
		/// <summary>The voice-over language of the media item.</summary>
		[Field ("ITLibMediaItemPropertyVoiceOverLanguage")]
		VoiceOverLanguage,
		/// <summary>The volume adjustment used for the media item.</summary>
		[Field ("ITLibMediaItemPropertyVolumeAdjustment")]
		VolumeAdjustment,
		/// <summary>The name of the work.</summary>
		[Field ("ITLibMediaItemPropertyWork")]
		Work,
		/// <summary>The year the media item was released.</summary>
		[Field ("ITLibMediaItemPropertyYear")]
		Year,
		/// <summary>The media kind of the media item, as an <see cref="ITLibMediaItemMediaKind" /> value.</summary>
		[Field ("ITLibMediaItemPropertyMediaKind")]
		MediaKind,
		/// <summary>The location of the media item on disk.</summary>
		[Field ("ITLibMediaItemPropertyLocation")]
		Location,
		/// <summary>The artwork of the media item.</summary>
		[Field ("ITLibMediaItemPropertyArtwork")]
		Artwork,
	}

	/// <summary>Identifies the properties of an <see cref="ITLibPlaylist" />.</summary>
	public enum ITLibPlaylistProperty {
		/// <summary>The name of the playlist.</summary>
		[Field ("ITLibPlaylistPropertyName")]
		Name,
		/// <summary>Whether every item in the playlist is exposed through this API.</summary>
		[Field ("ITLibPlaylistPropertyAllItemsPlaylist")]
		AllItemsPlaylist,
		/// <summary>The distinguished kind of the playlist, as an <see cref="ITLibDistinguishedPlaylistKind" /> value.</summary>
		[Field ("ITLibPlaylistPropertyDistinguisedKind")]
		DistinguisedKind,
		/// <summary>Whether the playlist is the primary library playlist. Use <see cref="Primary" /> instead.</summary>
		[Deprecated (PlatformName.MacOSX, 12, 0, message: "Use 'Primary' instead.")]
		[Field ("ITLibPlaylistPropertyMaster")]
		Master,
		/// <summary>The persistent identifier of the parent playlist.</summary>
		[Field ("ITLibPlaylistPropertyParentPersistentID")]
		ParentPersistentId,
		/// <summary>Whether the playlist is the primary library playlist.</summary>
		[Field ("ITLibPlaylistPropertyPrimary")]
		Primary,
		/// <summary>Whether the playlist is visible in the user interface.</summary>
		[Field ("ITLibPlaylistPropertyVisible")]
		Visible,
		/// <summary>The media items in the playlist.</summary>
		[Field ("ITLibPlaylistPropertyItems")]
		Items,
		/// <summary>The kind of the playlist, as an <see cref="ITLibPlaylistKind" /> value.</summary>
		[Field ("ITLibPlaylistPropertyKind")]
		Kind,
	}

	/// <summary>Identifies the properties of an <see cref="ITLibMediaEntity" />.</summary>
	public enum ITLibMediaEntityProperty {
		/// <summary>The persistent identifier of the media entity.</summary>
		[Field ("ITLibMediaEntityPropertyPersistentID")]
		PersistentId,
	}
}
