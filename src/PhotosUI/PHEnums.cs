
namespace PhotosUI {

	/// <summary>Enumerates how live photo playback will occur in a <see cref="PhotosUI.PHLivePhotoView" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PHLivePhotoViewPlaybackStyle : long {
		/// <summary>This is an invalid value. Do not use.</summary>
		Undefined = 0,
		/// <summary>Indicates that the full Live Photo, with sound, will be played.</summary>
		Full,
		/// <summary>Indicates that a short teaser, without sound, will be played.</summary>
		Hint,
	}

#if MONOMAC
	/// <summary>Specifies how a <see cref="PHLivePhotoView" /> fits its content within its bounds.</summary>
	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[Native]
	public enum PHLivePhotoViewContentMode : long {
		/// <summary>Scales the Live Photo to fit within the view's bounds while preserving its aspect ratio.</summary>
		AspectFit,
		/// <summary>Scales the Live Photo to fill the view's bounds while preserving its aspect ratio; some content may be cropped.</summary>
		AspectFill,
	}
#else
	/// <summary>Flagging enumeration that controls appearance of the playback badge on <see cref="PhotosUI.PHLivePhotoView" /> objects.</summary>
	[NoMac]
	[MacCatalyst (13, 1)]
	[Native]
	[Flags] // NS_OPTIONS
	public enum PHLivePhotoBadgeOptions : ulong {
		/// <summary>Indicates no badge.</summary>
		None = 0,
		/// <summary>Indicates a badge that will be placed over animated content.</summary>
		OverContent = 1 << 0,
		/// <summary>Indicates a badge for assets for which Live Photo content is disabled.</summary>
		LiveOff = 1 << 1,
	}
#endif
	/// <summary>Enumerates the project categories supported by a Photos project extension.</summary>
	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	public enum PHProjectCategory {
		/// <summary>Indicates support for book projects.</summary>
		[Field ("PHProjectCategoryBook")]
		Book,
		/// <summary>Indicates support for calendar projects.</summary>
		[Field ("PHProjectCategoryCalendar")]
		Calendar,
		/// <summary>Indicates support for card projects.</summary>
		[Field ("PHProjectCategoryCard")]
		Card,
		/// <summary>Indicates support for print projects.</summary>
		[Field ("PHProjectCategoryPrints")]
		Prints,
		/// <summary>Indicates support for slideshow projects.</summary>
		[Field ("PHProjectCategorySlideshow")]
		Slideshow,
		/// <summary>Indicates support for wall decor projects.</summary>
		[Field ("PHProjectCategoryWallDecor")]
		WallDecor,
		/// <summary>Indicates support for other project types.</summary>
		[Field ("PHProjectCategoryOther")]
		Other,
		/// <summary>Indicates that a project type description data source provides descriptions for all project types.</summary>
		[NoMacCatalyst]
		[Field ("PHProjectCategoryUndefined")]
		Undefined,
	}

	/// <summary>Enumerates how the picker represents selected assets.</summary>
	[NoTV]
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum PHPickerConfigurationAssetRepresentationMode : long {
		/// <summary>The picker chooses the representation.</summary>
		Automatic = 0,
		/// <summary>The current representation of the asset is used, avoiding transcoding if possible.</summary>
		Current = 1,
		/// <summary>A representation that's compatible with most apps is used, which may require transcoding.</summary>
		Compatible = 2,
	}

	/// <summary>Enumerates the modes of a photo picker.</summary>
	[NoTV, iOS (17, 0), MacCatalyst (17, 0)]
	[Native]
	public enum PHPickerMode : long {
		/// <summary>The default mode.</summary>
		Default = 0,
		/// <summary>A compact mode.</summary>
		Compact = 1,
	}

	/// <summary>Enumerates the capabilities that can be disabled in a photo picker (see <see cref="PHPickerConfiguration.DisabledCapabilities" />). Values can be combined.</summary>
	[Flags, NoTV, iOS (17, 0), MacCatalyst (17, 0)]
	[Native]
	public enum PHPickerCapabilities : ulong {
		/// <summary>No capabilities are disabled.</summary>
		None = 0,
		/// <summary>Disables searching.</summary>
		Search = 1 << 0,
		/// <summary>Disables the staging area for the selected items.</summary>
		StagingArea = 1 << 1,
		/// <summary>Disables navigating collections.</summary>
		CollectionNavigation = 1 << 2,
		/// <summary>Disables selection actions.</summary>
		SelectionActions = 1 << 3,
		/// <summary>Disables the intervention for sensitive content.</summary>
		SensitivityAnalysisIntervention = 1uL << 4,
		/// <summary>Automatically updates whether the picker can be dismissed interactively.</summary>
		[Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		AutomaticModalInPresentation = 1uL << 5,
		/// <summary>Automatically updates the picker's preferred content size.</summary>
		[Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		AutomaticPreferredContentSize = 1uL << 6,
		/// <summary>The sidebar used for navigation.</summary>
		[Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		Sidebar = 1uL << 7,
	}

	/// <summary>Enumerates the metadata that can be removed from picked assets. Values can be combined.</summary>
	[NoTV, Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
	[Flags]
	[Native]
	public enum PHPickerMetadataOptions : ulong {
		/// <summary>No metadata is removed.</summary>
		None = 0,
		/// <summary>The location is removed.</summary>
		RemoveLocation = 1 << 0,
		/// <summary>The captions are removed.</summary>
		RemoveCaptions = 1 << 1,
		/// <summary>Removes metadata marking an asset as an Apple Reference Image.</summary>
		[Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		RemoveAppleReferenceImage = 1uL << 2,
		/// <summary>Removes keyword metadata.</summary>
		RemoveKeywords = 1uL << 3,
	}

	/// <summary>Specifies the recommended minimum dimension of a picker result thumbnail.</summary>
	[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
	[Native]
	public enum PHPickerResultThumbnailSize : long {
		/// <summary>A minimum dimension of approximately 100 pixels.</summary>
		Small = 1,
		/// <summary>A minimum dimension of approximately 360 pixels.</summary>
		Standard = 2,
	}

	/// <summary>Specifies the primary button displayed by a photo picker.</summary>
	[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
	[Native]
	public enum PHPickerPrimaryButtonType : long {
		/// <summary>The system chooses the button based on context.</summary>
		Automatic = 0,
		/// <summary>No primary button is displayed.</summary>
		None = 1,
		/// <summary>An Add button.</summary>
		Add = 2,
		/// <summary>A Done button.</summary>
		Done = 3,
		/// <summary>An Edit button.</summary>
		Edit = 4,
		/// <summary>A Save button.</summary>
		Save = 5,
		/// <summary>A Next button.</summary>
		Next = 6,
		/// <summary>A Choose button.</summary>
		Choose = 7,
		/// <summary>A Continue button.</summary>
		Continue = 8,
	}

	/// <summary>Specifies the secondary button displayed by a photo picker.</summary>
	[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
	[Native]
	public enum PHPickerSecondaryButtonType : long {
		/// <summary>The system chooses the button based on context.</summary>
		Automatic = 0,
		/// <summary>No secondary button is displayed.</summary>
		None = 1,
		/// <summary>A Cancel button.</summary>
		Cancel = 2,
		/// <summary>A Back button.</summary>
		Back = 3,
		/// <summary>A Close button.</summary>
		Close = 4,
		/// <summary>A Clear button that clears the selection.</summary>
		Clear = 5,
	}

	/// <summary>Identifies errors reported by PhotosUI operations.</summary>
	[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
	[ErrorDomain ("PHPhotosUIErrorDomain")]
	[Native]
	public enum PHPhotosUIError : long {
		/// <summary>No album matches the supplied local identifier in the specified library.</summary>
		AssetCollectionNotFound = 1,
		/// <summary>The user cannot add content to the target album.</summary>
		AssetCollectionNotWritable = 2,
		/// <summary>Album creation did not produce an asset collection.</summary>
		AssetCollectionCreationFailed = 3,
		/// <summary>The shared album cannot accept content until migration completes.</summary>
		SharedAlbumMigrationInProgress = 100,
		/// <summary>The operation requires iCloud Photos, which is not enabled on the device.</summary>
		ICloudPhotosNotEnabled = 101,
	}

	/// <summary>Enumerates who can access a shared album.</summary>
	[NoTV, Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
	[Native]
	public enum PHSharedAlbumCreationSharingPolicy : long {
		/// <summary>Only invited people can access the album.</summary>
		Private = 0,
		/// <summary>Anyone with the link can access the album.</summary>
		Public = 1,
	}
}
