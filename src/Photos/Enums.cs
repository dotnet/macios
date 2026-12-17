using System.ComponentModel;

namespace Photos {
	// NSInteger -> PHImageManager.h
	/// <summary>Enumerates values that control how images are displayed.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHImageContentMode : long {
		/// <summary>Scales the image to fill the target area and crops any excess.</summary>
		AspectFit = 0,
		/// <summary>Scales the image so that one dimension completely fills the target area in one direction. The other dimension may be padded, and the entire image will be visible.</summary>
		AspectFill = 1,
		/// <summary>The image is neither scaled nor cropped.</summary>
		Default = AspectFit,
	}

	// NSInteger -> PHImageManager.h
	/// <summary>Enumerates values that control whether to retrieve edited or unedited versions of images.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHImageRequestOptionsVersion : long {
		/// <summary>Return the edited version of the image.</summary>
		Current = 0,
		/// <summary>Return the unadjusted image.</summary>
		Unadjusted,
		/// <summary>Return the highest quality version of the image.</summary>
		Original,
	}

	// NSInteger -> PHImageManager.h
	/// <summary>Enumerates values that control the desired balance between speed and quality when retrieving image data.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHImageRequestOptionsDeliveryMode : long {
		/// <summary>Progressively obtain the highest available quality by repeatedly calling the image loading handler.</summary>
		Opportunistic = 0,
		/// <summary>Obtain the highest quality image available, regardless of delivery time.</summary>
		HighQualityFormat = 1,
		/// <summary>Obtain a low quality image if a high quality image is not immediately available.</summary>
		FastFormat = 2,
	}

	// NSInteger -> PHImageManager.h
	/// <summary>Enumerates values that control the speed and accuracy of image resizing operations.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHImageRequestOptionsResizeMode : long {
		/// <summary>Do not resize the image.</summary>
		None = 0,
		/// <summary>Resize the image approximately, but quickly.</summary>
		Fast,
		/// <summary>Resize the image exactly.</summary>
		Exact,
	}

	// NSInteger -> PHImageManager.h
	/// <summary>Enumerates values that control whether to return the edited or original version of a video asset.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHVideoRequestOptionsVersion : long {
		/// <summary>Return the current version, with edits.</summary>
		Current = 0,
		/// <summary>Return the original version, without edits.</summary>
		Original,
	}

	// NSInteger -> PHImageManager.h
	/// <summary>Enumerates values that balance the load time and quality of video when requesting video data.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHVideoRequestOptionsDeliveryMode : long {
		/// <summary>Photos returns the data that is most appropriate for the request and network conditions.</summary>
		Automatic = 0,
		/// <summary>Photos provides high quality, but possibly larger video data..</summary>
		HighQualityFormat = 1,
		/// <summary>Photos provides medium quality image data.</summary>
		MediumQualityFormat = 2,
		/// <summary>Photos provides fast, lower quality video data.</summary>
		FastFormat = 3,
	}

	// NSInteger -> PhotosTypes.h
	/// <summary>Enumerates values that indicate whether a collection is a moment list, folder, or smart folder.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHCollectionListType : long {
		/// <summary>The collection is a moment list.</summary>
		[Deprecated (PlatformName.iOS, 13, 0)]
		[Deprecated (PlatformName.TvOS, 13, 0)]
		[Unavailable (PlatformName.MacOSX)]
		[Deprecated (PlatformName.MacCatalyst, 13, 1)]
		MomentList = 1,
		/// <summary>The collection is a folder.</summary>
		Folder = 2,
		/// <summary>The collection is a smart folder.</summary>
		SmartFolder = 3,
	}

	/// <summary>Enumerates values that indicate the subtype of the collection.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHCollectionListSubtype : long {
		/// <summary>The collection is a moment list cluster.</summary>
		[Deprecated (PlatformName.iOS, 13, 0)]
		[Deprecated (PlatformName.TvOS, 13, 0)]
		[Unavailable (PlatformName.MacOSX)]
		[Deprecated (PlatformName.MacCatalyst, 13, 1)]
		MomentListCluster = 1,

		/// <summary>The collection is a moment list year.</summary>
		[Deprecated (PlatformName.iOS, 13, 0)]
		[Deprecated (PlatformName.TvOS, 13, 0)]
		[Unavailable (PlatformName.MacOSX)]
		[Deprecated (PlatformName.MacCatalyst, 13, 1)]
		MomentListYear = 2,

		/// <summary>The collection is a regular folder.</summary>
		RegularFolder = 100,

		/// <summary>The root folder that contains the user's top-level albums and folders.</summary>
		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		RootFolder = 101,

		/// <summary>The collection is a smart folder of events.</summary>
		SmartFolderEvents = 200,
		/// <summary>The collection is a smart folder of faces.</summary>
		SmartFolderFaces = 201,

		/// <summary>Matches any collection list subtype. Use this value when fetching collection lists of any subtype.</summary>
		Any = Int64.MaxValue,
	}

	// NSUInteger -> PhotosTypes.h
	/// <summary>Enumerates values that describe the editing operations that can be performed on a collection.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHCollectionEditOperation : long {
		/// <summary>No capabilities are specified.</summary>
		None = 0,
		/// <summary>Content can be deleted from the collection.</summary>
		DeleteContent = 1,
		/// <summary>Content can be removed from the collection without being permanently deleted.</summary>
		RemoveContent = 2,
		/// <summary>Content can be added to the collection.</summary>
		AddContent = 3,
		/// <summary>The collection can create new content or duplicate existing content.</summary>
		CreateContent = 4,
		/// <summary>Content can be rearranged within the collection.</summary>
		RearrangeContent = 5,
		/// <summary>The collection can be deleted.</summary>
		Delete = 6,
		/// <summary>Content within the collection can be renamed.</summary>
		Rename = 7,
	}

	// NSInteger -> PhotosTypes.h
	/// <summary>Enumerates varieties of <see cref="Photos.PHAssetCollection" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHAssetCollectionType : long {
		/// <summary>A collection of related songs.</summary>
		Album = 1,
		/// <summary>A collection of songs whose relatedness was algorithmically determined.</summary>
		SmartAlbum = 2,

		/// <summary>A collection of photos taken at a particular time.</summary>
		[Deprecated (PlatformName.iOS, 13, 0)]
		[Deprecated (PlatformName.TvOS, 13, 0)]
		[Unavailable (PlatformName.MacOSX)]
		[Deprecated (PlatformName.MacCatalyst, 13, 1)]
		Moment = 3,
	}

	// NSInteger -> PhotosTypes.h
	/// <summary>Enumerates values that describe the particular subtype (For example, time lapses, bursts, shared collections in the cloud, and etc.) of an asset collection.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHAssetCollectionSubtype : long {
		/// <summary>Album created in Photos app.</summary>
		AlbumRegular = 2,
		/// <summary>An event synced to the device from iPhoto.</summary>
		AlbumSyncedEvent = 3,
		/// <summary>A faces group synced from iPhoto.</summary>
		AlbumSyncedFaces = 4,
		/// <summary>An album synced to the device from iPhoto.</summary>
		AlbumSyncedAlbum = 5,
		/// <summary>Album imported from a camera or other external device.</summary>
		AlbumImported = 6,
		/// <summary>The user's iCloud Photo Stream.</summary>
		AlbumMyPhotoStream = 100,
		/// <summary>A shared iCloud album.</summary>
		AlbumCloudShared = 101,
		/// <summary>A smart album of no particular subtype.</summary>
		SmartAlbumGeneric = 200,
		/// <summary>A smart album that holds all the panoramas in the library.</summary>
		SmartAlbumPanoramas = 201,
		/// <summary>A smart album that holds all the videos in the library.</summary>
		SmartAlbumVideos = 202,
		/// <summary>A smart album that holds all assets marked as a favorite.</summary>
		SmartAlbumFavorites = 203,
		/// <summary>A smart album that contains all the timelapse videos in the library.</summary>
		SmartAlbumTimelapses = 204,
		/// <summary>A smart album that holds all assets hidden from Moments view.</summary>
		SmartAlbumAllHidden = 205,
		/// <summary>A smart album that holds recently added assets.</summary>
		SmartAlbumRecentlyAdded = 206,
		/// <summary>A smart album that holds all the burst sequences in the library.</summary>
		SmartAlbumBursts = 207,
		/// <summary>A smart album that contains all the slow-motion videos in the library.</summary>
		SmartAlbumSlomoVideos = 208,
		/// <summary>A smart album that holds all the assets created by the user (as opposed to, for instance, iCloud Shared Albums).</summary>
		SmartAlbumUserLibrary = 209,
		/// <summary>A smart album that holds self portraits.</summary>
		[MacCatalyst (13, 1)]
		SmartAlbumSelfPortraits = 210,
		/// <summary>A smart album that holds screenshots.</summary>
		[MacCatalyst (13, 1)]
		SmartAlbumScreenshots = 211,
		/// <summary>A smart album that groups Depth Effect images.</summary>
		[MacCatalyst (13, 1)]
		SmartAlbumDepthEffect = 212,
		/// <summary>A smart album that groups Live Photo images.</summary>
		[MacCatalyst (13, 1)]
		SmartAlbumLivePhotos = 213,
		/// <summary>A smart album that holds all the animated images, such as GIFs, in the library.</summary>
		[MacCatalyst (13, 1)]
		SmartAlbumAnimated = 214,
		/// <summary>A smart album that holds all the Live Photos that use the long exposure effect.</summary>
		[MacCatalyst (13, 1)]
		SmartAlbumLongExposures = 215,
		/// <summary>A smart album that holds the assets that couldn't be uploaded to iCloud Photos.</summary>
		[MacCatalyst (13, 1)]
		SmartAlbumUnableToUpload = 216,
		/// <summary>A smart album that holds all the RAW photos in the library.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
		SmartAlbumRAW = 217,
		/// <summary>A smart album that holds all the videos recorded in Cinematic mode.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
		SmartAlbumCinematic = 218,
		/// <summary>A smart album that holds all the spatial photos and videos in the library.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		SmartAlbumSpatial = 219,
		/// <summary>A smart album that holds all the screen recordings in the library.</summary>
		[iOS (14, 0), MacCatalyst (14, 0), TV (14, 0)]
		SmartAlbumScreenRecordings = 220,

		/// <summary>Matches any asset collection subtype. Use this value when fetching asset collections of any subtype.</summary>
		Any = Int64.MaxValue,
	}

	// NSUInteger -> PhotosTypes.h
	/// <summary>Enumerates values that indicate whether an operation edits or deletes an asset, changes its properties, or performs no action on the asset.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHAssetEditOperation : long {
		/// <summary>The edit performs no operation on the asset.</summary>
		None = 0,
		/// <summary>The edit deletes the asset.</summary>
		Delete = 1,
		/// <summary>The edit changes the content of the asset.</summary>
		Content = 2,
		/// <summary>The edit changes the asset's properties.</summary>
		Properties = 3,
		/// <summary>Indicates whether video playback can be enabled or disabled for a Live Photo.</summary>
		[TV (27, 3), Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		SetLivePhotoVideoPlaybackEnabled = 4,
	}

	// NSInteger -> PhotosTypes.h
	/// <summary>Enumerates the forms of <see cref="Photos.PHAsset" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHAssetMediaType : long {
		/// <summary>The type of the asset is unknown.</summary>
		Unknown = 0,
		/// <summary>The asset is a photo or another type of image.</summary>
		Image = 1,
		/// <summary>The asset is a video.</summary>
		Video = 2,
		/// <summary>The asset is an audio file.</summary>
		Audio = 3,
	}

	// NSUInteger -> PhotosTypes.h
	/// <summary>Enumerates values that describe media subtypes. (HDR, panorama, streaming video, and etc.)</summary>
	[MacCatalyst (13, 1)]
	[Native]
	[Flags]
	public enum PHAssetMediaSubtype : ulong {
		/// <summary>No specific subtype.</summary>
		None = 0,
		/// <summary>A panoramic photo.</summary>
		PhotoPanorama = (1 << 0),
		/// <summary>A high-dynamic-range photo.</summary>
		PhotoHDR = (1 << 1),
		/// <summary>A screenshot.</summary>
		[MacCatalyst (13, 1)]
		Screenshot = (1 << 2),
		/// <summary>A Live Photo.</summary>
		[MacCatalyst (13, 1)]
		PhotoLive = (1 << 3),
		/// <summary>A Depth Effect photo.</summary>
		[MacCatalyst (13, 1)]
		PhotoDepthEffect = (1 << 4),
		/// <summary>An animated image, such as a GIF.</summary>
		[TV (11, 0), Mac (10, 15), iOS (11, 0), MacCatalyst (13, 1)]
		PhotoAnimation = (1 << 6),
		/// <summary>A spatial photo or video.</summary>
		[TV (16, 0), Mac (13, 0), iOS (16, 0), MacCatalyst (16, 0)]
		SpatialMedia = (1 << 10),
#if !XAMCORE_5_0
		/// <summary>An obsolete name for <see cref="SpatialMedia" />.</summary>
		[TV (16, 0), Mac (13, 0), iOS (16, 0), MacCatalyst (16, 0)]
		[Obsolete ("Use 'SpatialMedia' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		SmartAlbumSpatial = SpatialMedia,
#endif
		/// <summary>A streaming video.</summary>
		VideoStreamed = (1 << 16),
		/// <summary>A video recorded at a frame rate greater than 30FPS.</summary>
		VideoHighFrameRate = (1 << 17),
		/// <summary>A timelapse video.</summary>
		VideoTimelapse = (1 << 18),
		/// <summary>A screen recording.</summary>
		[MacCatalyst (13, 1)]
		VideoScreenRecording = (1 << 19),
		/// <summary>A video recorded in Cinematic mode.</summary>
		[TV (15, 0), Mac (12, 0), iOS (15, 0), MacCatalyst (15, 0)]
		VideoCinematic = (1 << 21),
	}

	// NSUInteger -> PhotosTypes.h
	/// <summary>Indicates whether the Photos app or the user selected an asset as a favorite.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	[Flags]
	public enum PHAssetBurstSelectionType : ulong {
		/// <summary>The asset was not picked as a favorite.</summary>
		None = 0,
		/// <summary>The Photos app picked the asset as a favorite.</summary>
		AutoPick = (1 << 0),
		/// <summary>The user picked the asset as a favorite.</summary>
		UserPick = (1 << 1),
	}

	/// <summary>Enumerates which original resource to use for an asset that has both a compressed and a raw version.</summary>
	[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
	[Native]
	public enum PHOriginalResourceChoice : long {
		/// <summary>The compressed version, such as a JPEG image.</summary>
		Compressed = 0,
		/// <summary>The raw version.</summary>
		Raw = 1,
	}

	/// <summary>Enumerates how an asset has been adjusted.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	public enum PHAssetAdjustmentsState : long {
		/// <summary>The asset hasn't been adjusted.</summary>
		None = 0,
		/// <summary>The user adjusted the asset.</summary>
		UserAdjusted = 2,
		/// <summary>The camera automatically adjusted the asset.</summary>
		CameraAutoAdjusted = 3,
	}

	/// <summary>Enumerates the star ratings that can be given to an asset.</summary>
	[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
	[Native]
	public enum PHAssetRating : long {
		/// <summary>The asset has no rating.</summary>
		Unset = 0,
		/// <summary>A rating of one star.</summary>
		One,
		/// <summary>A rating of two stars.</summary>
		Two,
		/// <summary>A rating of three stars.</summary>
		Three,
		/// <summary>A rating of four stars.</summary>
		Four,
		/// <summary>A rating of five stars.</summary>
		Five,
	}

	/// <summary>Enumerates the current authorization allowed by the application user.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHAuthorizationStatus : long {
		/// <summary>The user has not interacted with the permissions dialog.</summary>
		NotDetermined,
		/// <summary>Access is denied and the user cannot change permission.</summary>
		Restricted,
		/// <summary>The user has denied access.</summary>
		Denied,
		/// <summary>The user has granted access.</summary>
		Authorized,
		/// <summary>The user has granted limited access: the app can access the photos and videos the user selected, as well as any assets the app creates.</summary>
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		Limited,
	}

	/// <summary>Enumerates types of <see cref="Photos.PHAssetResource" /> data.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHAssetResourceType : long {
		/// <summary>Photo data.</summary>
		Photo = 1,
		/// <summary>Video data.</summary>
		Video = 2,
		/// <summary>Audio data.</summary>
		Audio = 3,
		/// <summary>Photo data in an alternate format (such as JPEG for a RAW photo).</summary>
		AlternatePhoto = 4,
		/// <summary>Photo data in the highest quality and size available.</summary>
		FullSizePhoto = 5,
		/// <summary>Video data in the highest quality and size available.</summary>
		FullSizeVideo = 6,
		/// <summary>Data used to reconstruct edits to an asset.</summary>
		AdjustmentData = 7,
		/// <summary>An unaltered copy of the original photo.</summary>
		AdjustmentBasePhoto = 8,
		/// <summary>Original video data for a Live Photo.</summary>
		[MacCatalyst (13, 1)]
		PairedVideo = 9,
		/// <summary>The current video data for an edited Live Photo, rendered with the edits applied.</summary>
		[MacCatalyst (13, 1)]
		FullSizePairedVideo = 10,
		/// <summary>The unaltered video data for a Live Photo that was used as the input to the most recent edit.</summary>
		[MacCatalyst (13, 1)]
		AdjustmentBasePairedVideo = 11,
		/// <summary>The unaltered video data that was used as the input to the most recent edit.</summary>
		[MacCatalyst (13, 1)]
		AdjustmentBaseVideo = 12,
		/// <summary>A temporary, lower-quality photo that's used while the final photo is still being processed.</summary>
		[iOS (17, 0), TV (17, 0)]
		[MacCatalyst (17, 0)]
		PhotoProxy = 19,
	}

	/// <summary>Enumerates the means by which an asset entered the Photos library.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHAssetSourceType : ulong {
		/// <summary>Unknown.</summary>
		None = 0,
		/// <summary>From the user's manin Photos library.</summary>
		UserLibrary = (1 << 0),
		/// <summary>An iCloud shared album.</summary>
		CloudShared = (1 << 1),
		/// <summary>Synced via iTunes.</summary>
		iTunesSynced = (1 << 2),
	}

	/// <summary>Enumerates Live Photo frame types.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHLivePhotoFrameType : long {
		/// <summary>Indicates that the frame is a still photo.</summary>
		Photo,
		/// <summary>Indicates that the frame is a video frame.</summary>
		Video,
	}

	/// <summary>Enumerates the ways an asset can be played back or displayed.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHAssetPlaybackStyle : long {
		/// <summary>The asset's playback style is unknown or not supported.</summary>
		Unsupported = 0,
		/// <summary>The asset is displayed as a still image.</summary>
		Image = 1,
		/// <summary>The asset is displayed as an animated image, such as a GIF.</summary>
		ImageAnimated = 2,
		/// <summary>The asset is played back as a Live Photo.</summary>
		LivePhoto = 3,
		/// <summary>The asset is played back as a video.</summary>
		Video = 4,
		/// <summary>The asset is played back as a looping video, such as a Live Photo with the loop or bounce effect.</summary>
		VideoLooping = 5,
	}

	/// <summary>Enumerates the playback variations of an asset.</summary>
	[TV (11, 0), Mac (10, 15), iOS (11, 0), MacCatalyst (13, 1)]
	[Native]
	public enum PHAssetPlaybackVariation : long {
		/// <summary>The asset has no playback variation.</summary>
		None = 0,
		/// <summary>The asset plays as a loop.</summary>
		AutoLoop = 1,
		/// <summary>The asset plays forward and then backward, in a loop.</summary>
		Mirror = 2,
		/// <summary>The asset shows a long exposure effect.</summary>
		LongExposure = 3,
	}

	/// <summary>Enumerates the types of text in a <see cref="PhotosUI.PHProjectTextElement" />.</summary>
	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[Native]
	public enum PHProjectTextElementType : long {
		/// <summary>Body text.</summary>
		Body = 0,
		/// <summary>A title.</summary>
		Title,
		/// <summary>A subtitle.</summary>
		Subtitle,
	}

	/// <summary>Enumerates the sources from which the user created a Photos project.</summary>
	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[Native]
	public enum PHProjectCreationSource : long {
		/// <summary>The source of the project is undefined.</summary>
		Undefined = 0,
		/// <summary>The project was created from assets the user selected.</summary>
		UserSelection = 1,
		/// <summary>The project was created from an album.</summary>
		Album = 2,
		/// <summary>The project was created from a memory.</summary>
		Memory = 3,
		/// <summary>The project was created from a moment.</summary>
		Moment = 4,
		/// <summary>The project was created from an existing project.</summary>
		Project = 20,
		/// <summary>The project was created from an existing book project.</summary>
		ProjectBook = 21,
		/// <summary>The project was created from an existing calendar project.</summary>
		ProjectCalendar = 22,
		/// <summary>The project was created from an existing card project.</summary>
		ProjectCard = 23,
		/// <summary>The project was created from an existing print order project.</summary>
		ProjectPrintOrder = 24,
		/// <summary>The project was created from an existing slideshow project.</summary>
		ProjectSlideshow = 25,
		/// <summary>The project was created from an existing project made by a project extension.</summary>
		ProjectExtension = 26,
	}

	/// <summary>Enumerates the types of sections in a Photos project.</summary>
	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[Native]
	public enum PHProjectSectionType : long {
		/// <summary>The type of the section is undefined. Photos uses this value when the project has only one section, with no suggested pagination or structure.</summary>
		Undefined = 0,
		/// <summary>The cover or title section of a project, such as the cover of a book.</summary>
		Cover = 1,
		/// <summary>A content section, such as a page of a book.</summary>
		Content = 2,
		/// <summary>An auxiliary section, such as the cover flap of a book.</summary>
		Auxiliary = 3,
	}

	/// <summary>Enumerates the errors that can occur when editing a Live Photo.</summary>
	[NoMacCatalyst]
	[NoiOS]
	[NoTV]
	[Native ("PHLivePhotoEditingErrorCode")]
	[ErrorDomain ("PHLivePhotoEditingErrorDomain")]
	public enum PHLivePhotoEditingError : long {
		/// <summary>An unknown error occurred.</summary>
		[Deprecated (PlatformName.MacOSX, 10, 15, message: "Use 'PHPhotosError.InternalError' instead.")]
		Unknown,
		/// <summary>The editing operation was canceled.</summary>
		[Deprecated (PlatformName.MacOSX, 10, 15, message: "Use 'PHPhotosError.UserCancelled' instead.")]
		Aborted,
	}

	/// <summary>Enumerates the values of the EXIF <c>CustomRendered</c> tag, which describes any special processing applied to an image. The EXIF standard only defines <see cref="NotCustom" /> and <see cref="Custom" />; the other values are Apple-specific.</summary>
	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	public enum FigExifCustomRenderedValue : short {
		/// <summary>The image was processed normally.</summary>
		NotCustom = 0,
		/// <summary>The image was processed with custom rendering.</summary>
		Custom = 1,
		/// <summary>The image is a high dynamic range (HDR) image, saved without the normally exposed (EV0) image.</summary>
		HdrImage = 2,
		/// <summary>The image is the HDR image of an HDR capture that also kept the normally exposed (EV0) image.</summary>
		HdrPlusEV0_HdrImage = 3,
		/// <summary>The image is the normally exposed (EV0) image of an HDR capture that also kept the HDR image.</summary>
		HdrPlusEV0_EV0Image = 4,
		/// <summary>The image is a panorama.</summary>
		PanoramaImage = 6,
		/// <summary>The image has a shallow depth of field (SDOF) effect, such as a Portrait mode photo.</summary>
		SdofImage = 7,
		/// <summary>The image is the shallow depth of field (SDOF) image of a capture that also kept the original image.</summary>
		SdofPlusOriginal_SdofImage = 8,
		/// <summary>The image is the original image of a capture that also kept a shallow depth of field (SDOF) image.</summary>
		SdofPlusOriginal_OriginalImage = 9,
	}

	/// <summary>Enumerates the error codes reported by the Photos framework.</summary>
	[ErrorDomain ("PHPhotosErrorDomain")]
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHPhotosError : long {
		/// <summary>An internal error occurred.</summary>
		InternalError = -1,
		/// <summary>The user cancelled the operation.</summary>
		UserCancelled = 3072,
		/// <summary>The volume that contains the photo library is offline.</summary>
		LibraryVolumeOffline = 3114,
		/// <summary>The photo library is unavailable because the user moved, renamed, or deleted the system photo library.</summary>
		RelinquishingLibraryBundleToWriter = 3142,
		/// <summary>The system photo library is being switched.</summary>
		SwitchingSystemPhotoLibrary = 3143,
		/// <summary>The request needs network access, and network access wasn't enabled.</summary>
		NetworkAccessRequired = 3164,
		/// <summary>A network error occurred.</summary>
		NetworkError = 3169,
		/// <summary>No object was found for the identifier.</summary>
		IdentifierNotFound = 3201,
		/// <summary>More than one object was found for the identifier.</summary>
		MultipleIdentifiersFound = 3202,
		/// <summary>The requested change isn't supported.</summary>
		ChangeNotSupported = 3300,
		/// <summary>The operation was interrupted.</summary>
		OperationInterrupted = 3301,
		/// <summary>The resource is invalid.</summary>
		InvalidResource = 3302,
		/// <summary>A required resource is missing.</summary>
		MissingResource = 3303,
		/// <summary>There isn't enough space to complete the operation.</summary>
		NotEnoughSpace = 3305,
		/// <summary>The request isn't supported for this asset.</summary>
		RequestNotSupportedForAsset = 3306,
		/// <summary>A limit was exceeded.</summary>
		LimitExceeded = 3307,
		/// <summary>Access to the photo library is restricted.</summary>
		AccessRestricted = 3310,
		/// <summary>The user denied access to the photo library.</summary>
		AccessUserDenied = 3311,
		/// <summary>The photo library is inside a File Provider sync root, which isn't supported.</summary>
		LibraryInFileProviderSyncRoot = 5423,
		/// <summary>The persistent change token has expired.</summary>
		PersistentChangeTokenExpired = 3105,
		/// <summary>The details of the persistent changes aren't available.</summary>
		PersistentChangeDetailsUnavailable = 3210,
	}

	/// <summary>Enumerates the levels of access an app can request to the photo library.</summary>
	[TV (14, 0), iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum PHAccessLevel : long {
		/// <summary>The app can only add items to the photo library.</summary>
		AddOnly = 1,
		/// <summary>The app can read from and write to the photo library.</summary>
		ReadWrite = 2,
	}

	/// <summary>Enumerates the types of objects in the photo library.</summary>
	[TV (16, 0), iOS (16, 0)]
	[MacCatalyst (16, 0)]
	[Native]
	public enum PHObjectType : long {
		/// <summary>An asset, such as a photo or video.</summary>
		Asset = 1,
		/// <summary>A collection of assets, such as an album or moment.</summary>
		AssetCollection = 2,
		/// <summary>A list of collections.</summary>
		CollectionList = 3,
	}
}
