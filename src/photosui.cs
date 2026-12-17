using CoreGraphics;
using CoreLocation;
#if !MONOMAC
using UIKit;
using NSView = Foundation.NSObject;
using PHLivePhotoViewContentMode = Foundation.NSObject;
using XView = UIKit.UIView;
#else
using AppKit;
using UITouch = Foundation.NSObject;
using UIImage = AppKit.NSImage;
using UIColor = AppKit.NSColor;
using UIGestureRecognizer = Foundation.NSObject;
using PHLivePhotoBadgeOptions = Foundation.NSObject;
using UIPhotoSearchSuggestion = Foundation.NSObject;
using UIViewController = AppKit.NSViewController;
using XView = AppKit.NSView;
#endif
using MapKit;
using Photos;

namespace PhotosUI {
	[NoTV]
	[MacCatalyst (14, 0)]
	[Protocol]
	interface PHContentEditingController {

		/// <param name="adjustmentData">To be added.</param>
		/// <summary>To be added.</summary>
		/// <returns>To be added.</returns>
		/// <remarks>To be added.</remarks>
		[Abstract]
		[Export ("canHandleAdjustmentData:")]
		bool CanHandleAdjustmentData (PHAdjustmentData adjustmentData);

		/// <param name="contentEditingInput">To be added.</param>
		/// <param name="placeholderImage">To be added.</param>
		/// <summary>To be added.</summary>
		/// <remarks>To be added.</remarks>
		[Abstract]
		[Export ("startContentEditingWithInput:placeholderImage:")]
		void StartContentEditing (PHContentEditingInput contentEditingInput, UIImage placeholderImage);

		/// <param name="completionHandler">To be added. This parameter can be <see langword="null" />.</param>
		/// <summary>To be added.</summary>
		/// <remarks>To be added.</remarks>
		[Abstract]
		[Export ("finishContentEditingWithCompletionHandler:")]
		void FinishContentEditing (Action<PHContentEditingOutput> completionHandler);

		/// <summary>To be added.</summary>
		/// <remarks>To be added.</remarks>
		[Abstract]
		[Export ("cancelContentEditing")]
		void CancelContentEditing ();

		/// <summary>To be added.</summary>
		/// <value>To be added.</value>
		/// <remarks>To be added.</remarks>
		[Abstract]
		[Export ("shouldShowCancelConfirmation")]
		bool ShouldShowCancelConfirmation { get; }
	}

	/// <summary>An <see cref="XView" /> that displays a <see cref="PHLivePhoto" />.</summary>
	/// <related type="externalDocumentation" href="https://developer.apple.com/reference/PhotosUI/PHLivePhotoView">Apple documentation for <c>PHLivePhotoView</c></related>
	[MacCatalyst (13, 1)]
	[BaseType (typeof (XView))]
	interface PHLivePhotoView {

		// inlined (designated initializer)
		/// <param name="frame">Frame used by the view, expressed in iOS points.</param>
		/// <summary>Initializes the PHLivePhotoView with the specified frame.</summary>
		/// <remarks>
		///           <para>This constructor is used to programmatically create a new instance of PHLivePhotoView with the specified dimension in the frame.   The object will only be displayed once it has been added to a view hierarchy by calling AddSubview in a containing view.</para>
		///           <para>This constructor is not invoked when deserializing objects from storyboards or XIB files; instead, the constructor that takes an NSCoder parameter is invoked.</para>
		///         </remarks>
		[Export ("initWithFrame:")]
		NativeHandle Constructor (CGRect frame);

		[NoMac]
		[MacCatalyst (13, 1)]
		[Static]
		[Export ("livePhotoBadgeImageWithOptions:")]
		UIImage GetLivePhotoBadgeImage (PHLivePhotoBadgeOptions badgeOptions);

		/// <summary>An instance of the PhotosUI.IPHLivePhotoViewDelegate model class which acts as the class delegate.</summary>
		///         <value>The instance of the PhotosUI.IPHLivePhotoViewDelegate model class</value>
		///         <remarks>
		///           <para>The delegate instance assigned to this object will be used to handle events or provide data on demand to this class.</para>
		///           <para>When setting the Delegate or WeakDelegate values events will be delivered to the specified instance instead of being delivered to the C#-style events</para>
		///           <para>This is the strongly typed version of the object, developers should use the WeakDelegate property instead if they want to merely assign a class derived from NSObject that has been decorated with [Export] attributes.</para>
		///         </remarks>
		[Wrap ("WeakDelegate")]
		[NullAllowed]
		IPHLivePhotoViewDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		[NullAllowed, Export ("livePhoto", ArgumentSemantic.Strong)]
		PHLivePhoto LivePhoto { get; set; }

		[NoMac]
		[MacCatalyst (13, 1)]
		[Export ("playbackGestureRecognizer", ArgumentSemantic.Strong)]
		UIGestureRecognizer PlaybackGestureRecognizer { get; }

		/// <summary>Gets or sets a Boolean value that controls whether sound is muted for the Live Photo. Default is <see langword="false" />.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("muted")]
		bool Muted { [Bind ("isMuted")] get; set; }

		[Export ("startPlaybackWithStyle:")]
		void StartPlayback (PHLivePhotoViewPlaybackStyle playbackStyle);

		[Export ("stopPlayback")]
		void StopPlayback ();

		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		[Export ("stopPlaybackAnimated:")]
		void StopPlayback (bool animated);

		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		[Export ("contentMode", ArgumentSemantic.Assign)]
		PHLivePhotoViewContentMode ContentMode { get; set; }

		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		[Export ("audioVolume")]
		float AudioVolume { get; set; }

		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		[NullAllowed, Export ("livePhotoBadgeView", ArgumentSemantic.Strong)]
		NSView LivePhotoBadgeView { get; }

		[TV (17, 0), iOS (17, 0), MacCatalyst (17, 0)]
		[Export ("contentsRect", ArgumentSemantic.Assign)]
		CGRect ContentsRect { get; set; }
	}

	interface IPHLivePhotoViewDelegate { }

	/// <summary>Delegate object for <see cref="PhotosUI.PHLivePhotoView" /> objects that adds methods for responding to playback beginning and ending.</summary>
	///     
	///     <related type="externalDocumentation" href="https://developer.apple.com/reference/PhotosUI/PHLivePhotoViewDelegate">Apple documentation for <c>PHLivePhotoViewDelegate</c></related>
	[MacCatalyst (13, 1)]
	[Protocol, Model]
	[BaseType (typeof (NSObject))]
	interface PHLivePhotoViewDelegate {
		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("livePhotoView:canBeginPlaybackWithStyle:")]
		bool CanBeginPlayback (PHLivePhotoView livePhotoView, PHLivePhotoViewPlaybackStyle playbackStyle);

		/// <param name="livePhotoView">To be added.</param>
		/// <param name="playbackStyle">To be added.</param>
		/// <summary>Method that is called just before playback begins.</summary>
		/// <remarks>To be added.</remarks>
		[Export ("livePhotoView:willBeginPlaybackWithStyle:")]
		void WillBeginPlayback (PHLivePhotoView livePhotoView, PHLivePhotoViewPlaybackStyle playbackStyle);

		/// <param name="livePhotoView">To be added.</param>
		/// <param name="playbackStyle">To be added.</param>
		/// <summary>Method that is called aftr playback ends.</summary>
		/// <remarks>To be added.</remarks>
		[Export ("livePhotoView:didEndPlaybackWithStyle:")]
		void DidEndPlayback (PHLivePhotoView livePhotoView, PHLivePhotoViewPlaybackStyle playbackStyle);

		/// <summary>Gets the additional minimum touch duration before playback starts.</summary>
		/// <param name="livePhotoView">The live photo view.</param>
		/// <param name="touch">The touch.</param>
		/// <param name="playbackStyle">The playback style.</param>
		/// <returns>The time interval, in seconds.</returns>
		[NoMac]
		[MacCatalyst (13, 1)]
		[Export ("livePhotoView:extraMinimumTouchDurationForTouch:withStyle:")]
		double GetExtraMinimumTouchDuration (PHLivePhotoView livePhotoView, UITouch touch, PHLivePhotoViewPlaybackStyle playbackStyle);
	}

	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[Static]
	interface PHProjectType {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("PHProjectTypeUndefined")]
		NSString Undefined { get; }
	}

	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[DisableDefaultCtor]
	[BaseType (typeof (NSExtensionContext))]
	interface PHProjectExtensionContext : NSSecureCoding, NSCopying {

		[Export ("photoLibrary")]
		PHPhotoLibrary PhotoLibrary { get; }

		[Export ("project")]
		PHProject Project { get; }

		[NoMacCatalyst]
		[Export ("showEditorForAsset:")]
		void ShowEditor (PHAsset asset);

		[NoMacCatalyst]
		[Export ("updatedProjectInfoFromProjectInfo:completion:")]
		NSProgress UpdatedProjectInfo ([NullAllowed] PHProjectInfo existingProjectInfo, Action<PHProjectInfo> completionHandler);
	}

	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[DisableDefaultCtor]
	[BaseType (typeof (PHProjectElement))]
	interface PHProjectJournalEntryElement : NSSecureCoding {

		[Export ("date")]
		NSDate Date { get; }

		[NullAllowed, Export ("assetElement")]
		PHProjectAssetElement AssetElement { get; }

		[NullAllowed, Export ("textElement")]
		PHProjectTextElement TextElement { get; }
	}

	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[DisableDefaultCtor]
	[BaseType (typeof (PHProjectElement))]
	interface PHProjectTextElement : NSSecureCoding {

		[Export ("text")]
		string Text { get; }

		[NullAllowed, Export ("attributedText")]
		NSAttributedString AttributedText { get; }

		[Export ("textElementType")]
		PHProjectTextElementType TextElementType { get; }
	}

	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[Protocol]
	interface PHProjectExtensionController {

		/// <summary>To be added.</summary>
		/// <returns>To be added.</returns>
		/// <remarks>To be added.</remarks>
		[Deprecated (PlatformName.MacOSX, 10, 14)]
		[Export ("supportedProjectTypes", ArgumentSemantic.Copy)]
		PHProjectTypeDescription [] GetSupportedProjectTypes ();

		/// <param name="extensionContext">To be added.</param>
		/// <param name="projectInfo">To be added.</param>
		/// <param name="completion">To be added.</param>
		/// <summary>To be added.</summary>
		/// <remarks>To be added.</remarks>
		[Abstract]
		[Export ("beginProjectWithExtensionContext:projectInfo:completion:")]
		void BeginProject (PHProjectExtensionContext extensionContext, PHProjectInfo projectInfo, Action<NSError> completion);

		/// <param name="extensionContext">To be added.</param>
		/// <param name="completion">To be added.</param>
		/// <summary>To be added.</summary>
		/// <remarks>To be added.</remarks>
		[Abstract]
		[Export ("resumeProjectWithExtensionContext:completion:")]
		void ResumeProject (PHProjectExtensionContext extensionContext, Action<NSError> completion);

		/// <param name="completion">To be added.</param>
		/// <summary>To be added.</summary>
		/// <remarks>To be added.</remarks>
		[Abstract]
		[Export ("finishProjectWithCompletionHandler:")]
		void FinishProject (Action completion);

		/// <param name="category">To be added.</param>
		/// <param name="invalidator">To be added.</param>
		/// <summary>To be added.</summary>
		/// <returns>To be added.</returns>
		/// <remarks>To be added.</remarks>
		[Protected]
		[NoMacCatalyst]
		[Export ("typeDescriptionDataSourceForCategory:invalidator:")]
		IPHProjectTypeDescriptionDataSource GetTypeDescriptionDataSource (NSString category, IPHProjectTypeDescriptionInvalidator invalidator);

		[Wrap ("GetTypeDescriptionDataSource (category.GetConstant(), invalidator)")]
		IPHProjectTypeDescriptionDataSource GetTypeDescriptionDataSource (PHProjectCategory category, IPHProjectTypeDescriptionInvalidator invalidator);
	}

	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface PHProjectTypeDescription : NSSecureCoding {

		[Export ("projectType")]
		NSString ProjectType { get; }

		[Export ("localizedTitle")]
		string LocalizedTitle { get; }

		[NullAllowed, Export ("localizedDescription")]
		string LocalizedDescription { get; }

		[NullAllowed, Export ("image", ArgumentSemantic.Copy)]
		UIImage Image { get; }

		[Export ("subtypeDescriptions", ArgumentSemantic.Copy)]
		PHProjectTypeDescription [] SubtypeDescriptions { get; }

		[Export ("initWithProjectType:title:description:image:subtypeDescriptions:")]
		[DesignatedInitializer]
		NativeHandle Constructor (NSString projectType, string localizedTitle, [NullAllowed] string localizedDescription, [NullAllowed] UIImage image, PHProjectTypeDescription [] subtypeDescriptions);

		[Export ("initWithProjectType:title:description:image:")]
		NativeHandle Constructor (NSString projectType, string localizedTitle, [NullAllowed] string localizedDescription, [NullAllowed] UIImage image);

		[NoMacCatalyst]
		[Export ("initWithProjectType:title:attributedDescription:image:subtypeDescriptions:")]
		[DesignatedInitializer]
		NativeHandle Constructor (NSString projectType, string localizedTitle, [NullAllowed] NSAttributedString localizedAttributedDescription, [NullAllowed] UIImage image, PHProjectTypeDescription [] subtypeDescriptions);

		[NoMacCatalyst]
		[Export ("initWithProjectType:title:attributedDescription:image:canProvideSubtypes:")]
		[DesignatedInitializer]
		NativeHandle Constructor (NSString projectType, string localizedTitle, [NullAllowed] NSAttributedString localizedAttributedDescription, [NullAllowed] UIImage image, bool canProvideSubtypes);

		[NoMacCatalyst]
		[Export ("initWithProjectType:title:description:image:canProvideSubtypes:")]
		[DesignatedInitializer]
		NativeHandle Constructor (NSString projectType, string localizedTitle, [NullAllowed] string localizedDescription, [NullAllowed] UIImage image, bool canProvideSubtypes);

		[NoMacCatalyst]
		[Export ("canProvideSubtypes")]
		bool CanProvideSubtypes { get; }

		[NoMacCatalyst]
		[NullAllowed, Export ("localizedAttributedDescription", ArgumentSemantic.Copy)]
		NSAttributedString LocalizedAttributedDescription { get; }
	}

	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface PHProjectRegionOfInterest : NSSecureCoding {

		[Export ("rect")]
		CGRect Rect { get; }

		[Export ("weight")]
		double Weight { get; }

		[Export ("identifier")]
		string Identifier { get; }

		[NoMacCatalyst]
		[Export ("quality")]
		double Quality { get; }
	}

	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface PHProjectElement : NSSecureCoding {

		[Export ("weight")]
		double Weight { get; }

		[Export ("placement")]
		CGRect Placement { get; }
	}

	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[DisableDefaultCtor]
	[BaseType (typeof (PHProjectElement))]
	interface PHProjectAssetElement : NSSecureCoding {

		[Export ("cloudAssetIdentifier")]
		PHCloudIdentifier CloudAssetIdentifier { get; }

		[Export ("annotation")]
		string Annotation { get; }

		[Export ("cropRect")]
		CGRect CropRect { get; }

		[Export ("regionsOfInterest")]
		PHProjectRegionOfInterest [] RegionsOfInterest { get; }

		[NoMacCatalyst]
		[Export ("horizontallyFlipped")]
		bool HorizontallyFlipped { get; }

		[NoMacCatalyst]
		[Export ("verticallyFlipped")]
		bool VerticallyFlipped { get; }
	}

	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface PHProjectInfo : NSSecureCoding {

		[Export ("creationSource")]
		PHProjectCreationSource CreationSource { get; }

		[Export ("projectType")]
		NSString ProjectType { get; }

		[Export ("sections")]
		PHProjectSection [] Sections { get; }

		[NoMacCatalyst]
		[Export ("brandingEnabled")]
		bool BrandingEnabled { get; }

		[NoMacCatalyst]
		[Export ("pageNumbersEnabled")]
		bool PageNumbersEnabled { get; }

		[NoMacCatalyst]
		[NullAllowed, Export ("productIdentifier")]
		string ProductIdentifier { get; }

		[NoMacCatalyst]
		[NullAllowed, Export ("themeIdentifier")]
		string ThemeIdentifier { get; }
	}

	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface PHProjectSection : NSSecureCoding {

		[Export ("sectionContents")]
		PHProjectSectionContent [] SectionContents { get; }

		[Export ("sectionType")]
		PHProjectSectionType SectionType { get; }

		[Export ("title")]
		string Title { get; }
	}

	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface PHProjectSectionContent : NSSecureCoding {

		[Export ("elements")]
		PHProjectElement [] Elements { get; }

		[Export ("numberOfColumns")]
		nint NumberOfColumns { get; }

		[Export ("aspectRatio")]
		double AspectRatio { get; }

		[Export ("cloudAssetIdentifiers")]
		PHCloudIdentifier [] CloudAssetIdentifiers { get; }

		[NoMacCatalyst]
		[NullAllowed, Export ("backgroundColor")]
		UIColor BackgroundColor { get; }
	}

	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[DisableDefaultCtor]
	[BaseType (typeof (PHProjectElement))]
	interface PHProjectMapElement : NSSecureCoding {
		[Export ("mapType")]
		MKMapType MapType { get; }

		[Export ("centerCoordinate")]
		CLLocationCoordinate2D CenterCoordinate { get; }

		[Export ("heading")]
		double Heading { get; }

		[Export ("pitch")]
		nfloat Pitch { get; }

		[Export ("altitude")]
		double Altitude { get; }

		[Export ("annotations", ArgumentSemantic.Copy)]
		IMKAnnotation [] Annotations { get; }
	}

	interface IPHProjectTypeDescriptionDataSource { }
	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[Protocol, Model]
	[BaseType (typeof (NSObject))]
	interface PHProjectTypeDescriptionDataSource {
		/// <param name="projectType">To be added.</param>
		/// <summary>To be added.</summary>
		/// <returns>To be added.</returns>
		/// <remarks>To be added.</remarks>
		[Abstract]
		[Export ("subtypesForProjectType:")]
		PHProjectTypeDescription [] GetSubtypes (NSString projectType);

		/// <param name="projectType">To be added.</param>
		/// <summary>To be added.</summary>
		/// <returns>To be added.</returns>
		/// <remarks>To be added.</remarks>
		[Abstract]
		[Export ("typeDescriptionForProjectType:")]
		[return: NullAllowed]
		PHProjectTypeDescription GetTypeDescription (NSString projectType);

		/// <param name="projectType">To be added.</param>
		/// <summary>To be added.</summary>
		/// <returns>To be added.</returns>
		/// <remarks>To be added.</remarks>
		[Abstract]
		[Export ("footerTextForSubtypesOfProjectType:")]
		[return: NullAllowed]
		NSAttributedString GetFooterTextForSubtypes (NSString projectType);

		/// <summary>To be added.</summary>
		/// <remarks>To be added.</remarks>
		[Export ("extensionWillDiscardDataSource")]
		void WillDiscardDataSource ();
	}

	interface IPHProjectTypeDescriptionInvalidator { }
	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[Protocol]
	interface PHProjectTypeDescriptionInvalidator {
		/// <param name="projectType">To be added.</param>
		/// <summary>To be added.</summary>
		/// <remarks>To be added.</remarks>
		[Abstract]
		[Export ("invalidateTypeDescriptionForProjectType:")]
		void InvalidateTypeDescription (NSString projectType);

		/// <param name="projectType">To be added.</param>
		/// <summary>To be added.</summary>
		/// <remarks>To be added.</remarks>
		[Abstract]
		[Export ("invalidateFooterTextForSubtypesOfProjectType:")]
		void InvalidateFooterTextForSubtypes (NSString projectType);
	}

	[NoMac]
	[NoTV]
	[DisableDefaultCtor]
	[NoMacCatalyst]
	[Obsoleted (PlatformName.iOS, 14, 0)] // Removed from headers completely
	[BaseType (typeof (NSExtensionContext))]
	interface PHEditingExtensionContext {
	}

	interface IPHPickerViewControllerDelegate { }

	[NoTV, iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Protocol, Model]
	[BaseType (typeof (NSObject))]
	interface PHPickerViewControllerDelegate {
		[Abstract]
		[Export ("picker:didFinishPicking:")]
		void DidFinishPicking (PHPickerViewController picker, PHPickerResult [] results);

		/// <summary>Called when the user taps the primary button.</summary>
		/// <param name="picker">The picker whose primary button was tapped.</param>
		/// <remarks>The picker is not automatically dismissed.</remarks>
		[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[Export ("pickerDidPerformPrimaryAction:")]
		void DidPerformPrimaryAction (PHPickerViewController picker);

		/// <summary>Called when the user taps the secondary button.</summary>
		/// <param name="picker">The picker whose secondary button was tapped.</param>
		/// <remarks>The picker is not automatically dismissed.</remarks>
		[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[Export ("pickerDidPerformSecondaryAction:")]
		void DidPerformSecondaryAction (PHPickerViewController picker);
	}

	[NoTV, iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (UIViewController))]
	[Advice ("This type should not be subclassed.")]
	[DisableDefaultCtor]
	interface PHPickerViewController {
		[Export ("configuration", ArgumentSemantic.Copy)]
		PHPickerConfiguration Configuration { get; }

		[Wrap ("WeakDelegate")]
		IPHPickerViewControllerDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		[Export ("initWithConfiguration:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PHPickerConfiguration configuration);

		[NoTV, iOS (16, 0)]
		[MacCatalyst (16, 0)]
		[Export ("deselectAssetsWithIdentifiers:")]
		void DeselectAssets (string [] identifiers);

		[NoTV, iOS (16, 0)]
		[MacCatalyst (16, 0)]
		[Export ("moveAssetWithIdentifier:afterAssetWithIdentifier:")]
		void MoveAsset (string identifier, [NullAllowed] string afterIdentifier);

		[NoTV, iOS (17, 0), MacCatalyst (17, 0)]
		[Export ("updatePickerUsingConfiguration:")]
		void UpdatePicker (PHPickerUpdateConfiguration configuration);

		[NoTV, iOS (17, 0), MacCatalyst (17, 0)]
		[Export ("scrollToInitialPosition")]
		void ScrollToInitialPosition ();

		[NoTV, iOS (17, 0), MacCatalyst (17, 0)]
		[Export ("zoomIn")]
		void ZoomIn ();

		[NoTV, iOS (17, 0), MacCatalyst (17, 0)]
		[Export ("zoomOut")]
		void ZoomOut ();
	}

	[NoTV, iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[Advice ("This type should not be subclassed.")]
	interface PHPickerConfiguration : NSCopying {
		[Export ("preferredAssetRepresentationMode", ArgumentSemantic.Assign)]
		PHPickerConfigurationAssetRepresentationMode PreferredAssetRepresentationMode { get; set; }

		[iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("selection", ArgumentSemantic.Assign)]
		PHPickerConfigurationSelection Selection { get; set; }

		[Export ("selectionLimit")]
		nint SelectionLimit { get; set; }

		/// <summary>Gets or sets the minimum number of items that should be selected.</summary>
		/// <remarks>The default, <see cref="NSRange.NotFound" />, means one item without preselection and zero with preselection.</remarks>
		[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[Export ("minimumSelectionLimit")]
		nint MinimumSelectionLimit { get; set; }

		[NullAllowed, Export ("filter", ArgumentSemantic.Copy)]
		PHPickerFilter Filter { get; set; }

		[Export ("initWithPhotoLibrary:")]
		NativeHandle Constructor (PHPhotoLibrary photoLibrary);

		[iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("preselectedAssetIdentifiers", ArgumentSemantic.Copy)]
		string [] PreselectedAssetIdentifiers { get; set; }

		[iOS (17, 0), MacCatalyst (17, 0)]
		[Export ("mode", ArgumentSemantic.Assign)]
		PHPickerMode Mode { get; set; }

		[iOS (17, 0), MacCatalyst (17, 0)]
		[Export ("edgesWithoutContentMargins", ArgumentSemantic.Assign)]
		NSDirectionalRectEdge EdgesWithoutContentMargins { get; set; }

		[iOS (17, 0), MacCatalyst (17, 0)]
		[Export ("disabledCapabilities", ArgumentSemantic.Assign)]
		PHPickerCapabilities DisabledCapabilities { get; set; }

		[NoTV, Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Export ("metadataOptions", ArgumentSemantic.Assign)]
		PHPickerMetadataOptions MetadataOptions { get; set; }

		[NoTV, Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[NullAllowed, Export ("searchText", ArgumentSemantic.Copy)]
		PHPickerSearchText SearchText { get; set; }

		/// <summary>Gets or sets the primary button type. The default is <see cref="PHPickerPrimaryButtonType.Automatic" />.</summary>
		[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[Export ("primaryButtonType", ArgumentSemantic.Assign)]
		PHPickerPrimaryButtonType PrimaryButtonType { get; set; }

		/// <summary>Gets or sets the secondary button type. The default is <see cref="PHPickerSecondaryButtonType.Automatic" />.</summary>
		[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[Export ("secondaryButtonType", ArgumentSemantic.Assign)]
		PHPickerSecondaryButtonType SecondaryButtonType { get; set; }

		/// <summary>Gets or sets the aspect ratio of items in the picker, or <see langword="null" /> to use the default.</summary>
		[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[NullAllowed, Export ("aspectRatio", ArgumentSemantic.Copy)]
		PHPickerAspectRatio AspectRatio { get; set; }

		/// <summary>Gets or sets the identifier of the collection whose items can be shown.</summary>
		/// <remarks>A <see langword="null" /> or unresolved identifier allows items from any collection.</remarks>
		[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[NullAllowed, Export ("containerIdentifier", ArgumentSemantic.Copy)]
		string ContainerIdentifier { get; set; }

		/// <summary>Gets or sets the localized picker title, or <see langword="null" /> to use the default.</summary>
		[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[NullAllowed, Export ("title", ArgumentSemantic.Copy)]
		string Title { get; set; }

		/// <summary>Gets or sets the localized prompt shown when the picker is presented. The default is <see langword="null" />.</summary>
		[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[NullAllowed, Export ("prompt", ArgumentSemantic.Copy)]
		string Prompt { get; set; }
	}

	[NoTV, Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface PHPickerSearchText : NSCopying {
		/// <summary>Gets or sets whether to focus the search field when the picker opens or its search text is updated. The default is <see langword="false" />.</summary>
		[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[Export ("prefersAutomaticFocus")]
		bool PrefersAutomaticFocus { get; set; }

		[Export ("initWithString:")]
		NativeHandle Constructor (string text);

		/// <summary>Creates search text from a photo search suggestion.</summary>
		/// <param name="suggestion">The photo search suggestion.</param>
		[NoTV, NoMacCatalyst, NoMac, iOS (27, 0)]
		[Export ("initWithPhotoSearchSuggestion:")]
		NativeHandle Constructor (UIPhotoSearchSuggestion suggestion);
	}

	[NoTV, iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[Advice ("This type should not be subclassed.")]
	[DisableDefaultCtor]
	interface PHPickerFilter : NSCopying {
		[Static]
		[Export ("imagesFilter")]
		PHPickerFilter ImagesFilter { get; }

		[Static]
		[Export ("videosFilter")]
		PHPickerFilter VideosFilter { get; }

		[Static]
		[Export ("livePhotosFilter")]
		PHPickerFilter LivePhotosFilter { get; }

		[Static]
		[Export ("anyFilterMatchingSubfilters:")]
		PHPickerFilter GetAnyFilterMatchingSubfilters (PHPickerFilter [] subfilters);

		[NoTV, iOS (16, 0)]
		[MacCatalyst (16, 0)]
		[Static]
		[Export ("depthEffectPhotosFilter")]
		PHPickerFilter DepthEffectPhotosFilter { get; }

		[NoTV, iOS (16, 0)]
		[MacCatalyst (16, 0)]
		[Static]
		[Export ("burstsFilter")]
		PHPickerFilter BurstsFilter { get; }

		[NoTV, iOS (15, 0)]
		[MacCatalyst (15, 0)]
		[Static]
		[Export ("panoramasFilter")]
		PHPickerFilter PanoramasFilter { get; }

		[NoTV, iOS (15, 0)]
		[MacCatalyst (15, 0)]
		[Static]
		[Export ("screenshotsFilter")]
		PHPickerFilter ScreenshotsFilter { get; }

		[NoTV, iOS (15, 0)]
		[MacCatalyst (15, 0)]
		[Static]
		[Export ("screenRecordingsFilter")]
		PHPickerFilter ScreenRecordingsFilter { get; }

		[NoTV, iOS (16, 0)]
		[MacCatalyst (16, 0)]
		[Static]
		[Export ("cinematicVideosFilter")]
		PHPickerFilter CinematicVideosFilter { get; }

		[NoTV, iOS (15, 0)]
		[MacCatalyst (15, 0)]
		[Static]
		[Export ("slomoVideosFilter")]
		PHPickerFilter SlomoVideosFilter { get; }

		[NoTV, iOS (15, 0)]
		[MacCatalyst (15, 0)]
		[Static]
		[Export ("timelapseVideosFilter")]
		PHPickerFilter TimelapseVideosFilter { get; }

		[NoTV, Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Static]
		[Export ("spatialMediaFilter")]
		PHPickerFilter SpatialMediaFilter { get; }

		/// <summary>Gets a filter for media with a landscape aspect ratio.</summary>
		[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[Static]
		[Export ("landscapeAspectRatioFilter")]
		PHPickerFilter LandscapeAspectRatioFilter { get; }

		/// <summary>Gets a filter for media with a portrait aspect ratio.</summary>
		[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[Static]
		[Export ("portraitAspectRatioFilter")]
		PHPickerFilter PortraitAspectRatioFilter { get; }

		[NoTV, iOS (15, 0)]
		[MacCatalyst (15, 0)]
		[Static]
		[Export ("playbackStyleFilter:")]
		PHPickerFilter GetPlaybackStyleFilter (PHAssetPlaybackStyle playbackStyle);

		[NoTV, iOS (15, 0)]
		[MacCatalyst (15, 0)]
		[Static]
		[Export ("allFilterMatchingSubfilters:")]
		PHPickerFilter GetAllFilterMatchingSubfilters (PHPickerFilter [] subfilters);

		[NoTV, iOS (15, 0)]
		[MacCatalyst (15, 0)]
		[Static]
		[Export ("notFilterOfSubfilter:")]
		PHPickerFilter GetNotFilterOfSubfilter (PHPickerFilter subfilter);
	}

	/// <summary>Handles the result of a picker thumbnail image URL request.</summary>
	/// <param name="url">The temporary thumbnail file URL, or <see langword="null" /> if unavailable. Copy the file synchronously before this handler returns or awaits to keep it.</param>
	/// <param name="error">An error describing a failed request, or <see langword="null" /> on success.</param>
	[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
	delegate void PHPickerResultThumbnailImageUrlHandler ([NullAllowed] NSUrl url, [NullAllowed] NSError error);

	[NoTV, iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[Advice ("This type should not be subclassed.")]
	[DisableDefaultCtor]
	interface PHPickerResult {
		[Export ("itemProvider")]
		NSItemProvider ItemProvider { get; }

		[NullAllowed, Export ("assetIdentifier")]
		string AssetIdentifier { get; }

		/// <summary>Requests a thumbnail file URL using the preferred size.</summary>
		/// <param name="preferredSize">The recommended minimum thumbnail dimension.</param>
		/// <param name="resultHandler">Receives the temporary file URL and any error. Copy the file before the handler returns to keep it.</param>
		/// <remarks>The thumbnail file is removed when the result handler returns. Copy the file synchronously before returning or awaiting an asynchronous operation.</remarks>
		[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[Export ("requestThumbnailImageURLForPreferredSize:resultHandler:")]
		void RequestThumbnailImageUrl (PHPickerThumbnailSize preferredSize, PHPickerResultThumbnailImageUrlHandler resultHandler);
	}

	[NoTV, NoMac, iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Category]
	[BaseType (typeof (PHPhotoLibrary))]
	interface PHPhotoLibrary_PhotosUISupport {
		[Export ("presentLimitedLibraryPickerFromViewController:")]
		void PresentLimitedLibraryPicker (UIViewController controller);

		[Async]
		[iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("presentLimitedLibraryPickerFromViewController:completionHandler:")]
		void PresentLimitedLibraryPicker (UIViewController controller, Action<string []> completionHandler);
	}

	/// <summary>Enumerates the selection behaviors of a photo picker.</summary>
	[NoTV, iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum PHPickerConfigurationSelection : long {
		/// <summary>The default selection behavior.</summary>
		Default = 0,
		/// <summary>Selected items are numbered in the order they were selected.</summary>
		Ordered = 1,
		/// <summary>Selections are delivered as the user makes them.</summary>
		[iOS (17, 0), MacCatalyst (17, 0)]
		Continuous = 2,
		/// <summary>Selections are delivered as the user makes them, and selected items are numbered in order.</summary>
		[iOS (17, 0), MacCatalyst (17, 0)]
		ContinuousAndOrdered = 3,
	}

	[NoTV, iOS (17, 0), MacCatalyst (17, 0)]
	[BaseType (typeof (NSObject))]
	interface PHPickerUpdateConfiguration : NSCopying, NSSecureCoding {
		[Export ("selectionLimit")]
		nint SelectionLimit { get; set; }

		/// <summary>Gets or sets the minimum number of items that should be selected.</summary>
		/// <remarks>The default, <see cref="NSRange.NotFound" />, means one item without preselection and zero with preselection.</remarks>
		[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[Export ("minimumSelectionLimit")]
		nint MinimumSelectionLimit { get; set; }

		[Export ("edgesWithoutContentMargins", ArgumentSemantic.Assign)]
		NSDirectionalRectEdge EdgesWithoutContentMargins { get; set; }

		[NoTV, Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[NullAllowed, Export ("searchText", ArgumentSemantic.Copy)]
		PHPickerSearchText SearchText { get; set; }

		/// <summary>Gets or sets the localized picker title, or <see langword="null" /> to use the default.</summary>
		[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[NullAllowed, Export ("title", ArgumentSemantic.Copy)]
		string Title { get; set; }

		/// <summary>Gets or sets the localized prompt shown when the picker is presented. The default is <see langword="null" />.</summary>
		[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[NullAllowed, Export ("prompt", ArgumentSemantic.Copy)]
		string Prompt { get; set; }

		/// <summary>Gets or sets the primary button type. The default is <see cref="PHPickerPrimaryButtonType.Automatic" />.</summary>
		[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[Export ("primaryButtonType", ArgumentSemantic.Assign)]
		PHPickerPrimaryButtonType PrimaryButtonType { get; set; }

		/// <summary>Gets or sets the secondary button type. The default is <see cref="PHPickerSecondaryButtonType.Automatic" />.</summary>
		[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[Export ("secondaryButtonType", ArgumentSemantic.Assign)]
		PHPickerSecondaryButtonType SecondaryButtonType { get; set; }

		/// <summary>Gets or sets the identifier of the collection of items to show.</summary>
		/// <remarks>The default is <see langword="null" />. An unresolved identifier is treated as <see langword="null" />.</remarks>
		[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[NullAllowed, Export ("containerIdentifier", ArgumentSemantic.Copy)]
		string ContainerIdentifier { get; set; }
	}

	/// <summary>Specifies the aspect ratio of items shown by a photo picker.</summary>
	[NoTV, Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface PHPickerAspectRatio : NSCopying {
		/// <summary>Gets an aspect ratio based on the device.</summary>
		[Static]
		[Export ("deviceAspectRatio")]
		PHPickerAspectRatio DeviceAspectRatio { get; }

		/// <summary>Creates a custom aspect ratio from an item's width divided by its height.</summary>
		/// <param name="aspectRatio">The ratio of width to height, which must be greater than zero.</param>
		[Export ("initWithAspectRatio:")]
		[DesignatedInitializer]
		NativeHandle Constructor (nfloat aspectRatio);
	}

	[NoTV, Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface PHSharedAlbumCreationConfiguration {
		[Export ("initWithPhotoLibrary:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PHPhotoLibrary photoLibrary);

		[Export ("photoLibrary")]
		PHPhotoLibrary PhotoLibrary { get; }

		[NullAllowed, Export ("defaultTitle", ArgumentSemantic.Copy)]
		string DefaultTitle { get; set; }

		[Export ("defaultPolicy", ArgumentSemantic.Assign)]
		PHSharedAlbumCreationSharingPolicy DefaultPolicy { get; set; }
	}

	[NoTV, Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface PHSharedAlbumCreationResult {
		[Export ("albumIdentifier")]
		string AlbumIdentifier { get; }

		[Export ("albumURL")]
		NSUrl AlbumUrl { get; }
	}

	interface IPHSharedAlbumCreationViewControllerDelegate { }

	[NoTV, Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
	[Protocol (BackwardsCompatibleCodeGeneration = false), Model]
	[BaseType (typeof (NSObject))]
	interface PHSharedAlbumCreationViewControllerDelegate {
		[Abstract]
		[Export ("sharedAlbumCreationViewController:didCompleteWithError:")]
		void DidComplete (PHSharedAlbumCreationViewController creationViewController, [NullAllowed] NSError error);
	}

	[NoTV, Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
	[BaseType (typeof (UIViewController))]
	[DisableDefaultCtor]
	interface PHSharedAlbumCreationViewController {
		[Export ("initWithConfiguration:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PHSharedAlbumCreationConfiguration configuration);

		[Wrap ("WeakDelegate")]
		[NullAllowed]
		IPHSharedAlbumCreationViewControllerDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		[NullAllowed, Export ("creationResult", ArgumentSemantic.Copy)]
		PHSharedAlbumCreationResult CreationResult { get; }
	}

	interface IPHSharedAlbumCustomizationViewControllerDelegate { }

	[NoTV, Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
	[Protocol (BackwardsCompatibleCodeGeneration = false), Model]
	[BaseType (typeof (NSObject))]
	interface PHSharedAlbumCustomizationViewControllerDelegate {
		[Abstract]
		[Export ("sharedAlbumCustomizationViewController:didCompleteWithError:")]
		void DidComplete (PHSharedAlbumCustomizationViewController customizationViewController, [NullAllowed] NSError error);
	}

	[NoTV, Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
	[BaseType (typeof (UIViewController))]
	[DisableDefaultCtor]
	interface PHSharedAlbumCustomizationViewController {
		[Export ("initWithAlbumIdentifier:photoLibrary:")]
		[DesignatedInitializer]
		NativeHandle Constructor (string albumIdentifier, PHPhotoLibrary photoLibrary);

		[Wrap ("WeakDelegate")]
		[NullAllowed]
		IPHSharedAlbumCustomizationViewControllerDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		[Export ("albumIdentifier", ArgumentSemantic.Copy)]
		string AlbumIdentifier { get; }
	}

	interface IPHSharedAlbumPostingViewControllerDelegate { }

	[NoTV, Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
	[Protocol (BackwardsCompatibleCodeGeneration = false), Model]
	[BaseType (typeof (NSObject))]
	interface PHSharedAlbumPostingViewControllerDelegate {
		[Abstract]
		[Export ("sharedAlbumPostingViewController:didCompleteWithError:")]
		void DidComplete (PHSharedAlbumPostingViewController postingViewController, [NullAllowed] NSError error);
	}

	[NoTV, Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
	[BaseType (typeof (UIViewController))]
	[DisableDefaultCtor]
	interface PHSharedAlbumPostingViewController {
		[Export ("initWithItems:defaultAlbumIdentifier:photoLibrary:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PHPickerResult [] items, [NullAllowed] string defaultAlbumIdentifier, PHPhotoLibrary photoLibrary);

		[Wrap ("WeakDelegate")]
		[NullAllowed]
		IPHSharedAlbumPostingViewControllerDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		[NullAllowed, Export ("albumIdentifier", ArgumentSemantic.Copy)]
		string AlbumIdentifier { get; }
	}
}
