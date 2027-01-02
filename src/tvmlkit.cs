// Copyright 2015 Xamarin Inc.
// Copyright 2018 Microsoft Corporation

using System.ComponentModel;
using AVFoundation;
using JavaScriptCore;
using UIKit;

namespace TVMLKit {

	/// <summary>Enumerates the types of colors in a TVML element.</summary>
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Native]
	public enum TVColorType : long {
		/// <summary>No color.</summary>
		None,
		/// <summary>A single plain color.</summary>
		Plain,
		/// <summary>A linear gradient from top to bottom.</summary>
		LinearGradientTopToBottom,
		/// <summary>A linear gradient from left to right.</summary>
		LinearGradientLeftToRight,
	}

	/// <summary>Enumerates the alignments of a TVML element.</summary>
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Native]
	public enum TVElementAlignment : long {
		/// <summary>The alignment isn't defined.</summary>
		Undefined,
		/// <summary>Aligned to the left.</summary>
		Left,
		/// <summary>Aligned to the center.</summary>
		Center,
		/// <summary>Aligned to the right.</summary>
		Right,
		/// <summary>Aligned to the leading edge.</summary>
		Leading,
		/// <summary>Aligned to the trailing edge.</summary>
		Trailing,
	}

	/// <summary>Enumerates the vertical alignments of the content of a TVML element.</summary>
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Native]
	public enum TVElementContentAlignment : long {
		/// <summary>The alignment isn't defined.</summary>
		Undefined,
		/// <summary>Aligned to the top.</summary>
		Top,
		/// <summary>Aligned to the center.</summary>
		Center,
		/// <summary>Aligned to the bottom.</summary>
		Bottom,
	}

	/// <summary>Enumerates the positions of a TVML element.</summary>
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Native]
	public enum TVElementPosition : long {
		/// <summary>The position isn't defined.</summary>
		Undefined,
		/// <summary>The center.</summary>
		Center,
		/// <summary>The top.</summary>
		Top,
		/// <summary>The bottom.</summary>
		Bottom,
		/// <summary>The left.</summary>
		Left,
		/// <summary>The right.</summary>
		Right,
		/// <summary>The top left.</summary>
		TopLeft,
		/// <summary>The top right.</summary>
		TopRight,
		/// <summary>The bottom left.</summary>
		BottomLeft,
		/// <summary>The bottom right.</summary>
		BottomRight,
		/// <summary>The header.</summary>
		Header,
		/// <summary>The footer.</summary>
		Footer,
		/// <summary>The leading edge.</summary>
		Leading,
		/// <summary>The trailing edge.</summary>
		Trailing,
		/// <summary>The top leading corner.</summary>
		TopLeading,
		/// <summary>The top trailing corner.</summary>
		TopTrailing,
		/// <summary>The bottom leading corner.</summary>
		BottomLeading,
		/// <summary>The bottom trailing corner.</summary>
		BottomTrailing,
	}

	/// <summary>Enumerates the types of events on a TVML element.</summary>
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Native]
	public enum TVElementEventType : long {
		/// <summary>The user pressed the Play button.</summary>
		Play = 1,
		/// <summary>The user selected the element.</summary>
		Select,
		/// <summary>The user pressed and held the select button on the element.</summary>
		HoldSelect,
		/// <summary>The element was highlighted.</summary>
		Highlight,
		/// <summary>The element changed.</summary>
		Change,
	}

	/// <summary>Enumerates which parts of a TVML element need to be updated.</summary>
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Native]
	public enum TVElementUpdateType : long {
		/// <summary>No update is needed.</summary>
		None,
		/// <summary>An element in the subtree changed, without changing the order of the element's immediate children.</summary>
		Subtree,
		/// <summary>The styles may have changed because media queries were evaluated again.</summary>
		Styles,
		/// <summary>Children were added, removed, or replaced, so their order changed.</summary>
		Children,
		/// <summary>The element and its subtree changed.</summary>
		Self,
	}

	/// <summary>Enumerates the properties of a TVML element that can be reset.</summary>
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Native]
	public enum TVElementResettableProperty : long {
		/// <summary>The update type.</summary>
		UpdateType,
		/// <summary>The automatic highlight identifier.</summary>
		AutoHighlightIdentifier,
	}

	/// <summary>Enumerates the types of images in a TVML element.</summary>
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Native]
	public enum TVImageType : long {
		/// <summary>A regular image.</summary>
		Image,
		/// <summary>A full-screen image.</summary>
		Fullscreen,
		/// <summary>A decorative image.</summary>
		Decoration,
		/// <summary>A hero image.</summary>
		Hero,
	}

	/// <summary>Enumerates the errors reported by TVMLKit.</summary>
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Native]
	[ErrorDomain ("TVMLKitErrorDomain")]
	public enum TVMLKitError : long {
		/// <summary>An unknown error occurred.</summary>
		Unknown = 1,
		/// <summary>The Internet isn't available.</summary>
		InternetUnavailable,
		/// <summary>The app failed to launch.</summary>
		FailedToLaunch,
		/// <summary>The last error code. This is a marker value and isn't returned as an error.</summary>
		Last,
	}

	/// <summary>Enumerates the value types of a TVML view element style.</summary>
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Native]
	public enum TVViewElementStyleType : long {
		/// <summary>An integer.</summary>
		Integer = 1,
		/// <summary>A double.</summary>
		Double,
		/// <summary>A point.</summary>
		Point,
		/// <summary>A string.</summary>
		String,
		/// <summary>A color.</summary>
		Color,
		/// <summary>A URL.</summary>
		Url,
		/// <summary>A transform.</summary>
		Transform,
		/// <summary>Edge insets.</summary>
		EdgeInsets,
	}

	/// <summary>Enumerates the styles of a TVML text element.</summary>
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Native]
	public enum TVTextElementStyle : long {
		/// <summary>No style.</summary>
		None,
		/// <summary>A title.</summary>
		Title,
		/// <summary>A subtitle.</summary>
		Subtitle,
		/// <summary>A description.</summary>
		Description,
		/// <summary>A decoration.</summary>
		Decoration,
	}

	/// <summary>Enumerates the states of playback.</summary>
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Native]
	public enum TVPlaybackState : long {
		/// <summary>The state isn't defined.</summary>
		Undefined,
		/// <summary>Playback is about to begin.</summary>
		Begin,
		/// <summary>The media is loading.</summary>
		Loading,
		/// <summary>The media is playing.</summary>
		Playing,
		/// <summary>Playback is paused.</summary>
		Paused,
		/// <summary>Playback is scanning.</summary>
		Scanning,
		/// <summary>Playback is fast-forwarding.</summary>
		FastForwarding,
		/// <summary>Playback is rewinding.</summary>
		Rewinding,
		/// <summary>Playback has ended.</summary>
		End,
	}

	/// <summary>Enumerates the repeat modes of a playlist.</summary>
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Native]
	public enum TVPlaylistRepeatMode : long {
		/// <summary>The playlist doesn't repeat.</summary>
		None = 0,
		/// <summary>The whole playlist repeats.</summary>
		All,
		/// <summary>The current item repeats.</summary>
		One,
	}

	/// <summary>Enumerates what happens when playback reaches the end of a playlist.</summary>
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Native]
	public enum TVPlaylistEndAction : long {
		/// <summary>Playback stops.</summary>
		Stop = 0,
		/// <summary>Playback pauses.</summary>
		Pause,
		/// <summary>Playback waits for more items to be added.</summary>
		WaitForMoreItems,
	}

	/// <summary>Enumerates the types of media items.</summary>
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	public enum TVMediaItemType {
		// NS_TYPED_EXTENSIBLE_ENUM
		/// <summary>The type is a custom value that isn't known.</summary>
		[DefaultEnumValue]
		UnknownCustomExtension = -1,
		/// <summary>No type.</summary>
		None,
		/// <summary>An audio item.</summary>
		[Field ("TVMediaItemTypeAudio")]
		Audio,
		/// <summary>A video item.</summary>
		[Field ("TVMediaItemTypeVideo")]
		Video,
	}

	/// <summary>Enumerates the domains of content ratings of a media item.</summary>
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	public enum TVMediaItemContentRatingDomain {
		// NS_TYPED_EXTENSIBLE_ENUM
		/// <summary>The domain is a custom value that isn't known.</summary>
		[DefaultEnumValue]
		UnknownCustomExtension = -1,
		/// <summary>No domain.</summary>
		[Field (null)] // property is nullable
		None,
		/// <summary>The movie domain.</summary>
		[Field ("TVMediaItemContentRatingDomainMovie")]
		Movie,
		/// <summary>The TV show domain.</summary>
		[Field ("TVMediaItemContentRatingDomainTVShow")]
		TVShow,
		/// <summary>The music domain.</summary>
		[Field ("TVMediaItemContentRatingDomainMusic")]
		Music,
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (NSObject))]
	interface TVApplicationControllerContext : NSCopying {
		[Export ("javaScriptApplicationURL", ArgumentSemantic.Copy)]
		NSUrl JavaScriptApplicationUrl { get; set; }

		[NullAllowed, Export ("storageIdentifier")]
		string StorageIdentifier { get; set; }

		[Export ("launchOptions", ArgumentSemantic.Copy)]
		NSDictionary<NSString, NSObject> LaunchOptions { get; set; }

		[TV (14, 0)]
		[Export ("supportsPictureInPicturePlayback")]
		bool SupportsPictureInPicturePlayback { get; set; }
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Protocol, Model]
	[BaseType (typeof (NSObject))]
	interface TVApplicationControllerDelegate {
		[Export ("appController:evaluateAppJavaScriptInContext:")]
		void EvaluateAppJavaScript (TVApplicationController appController, JSContext jsContext);

		[Export ("appController:didFinishLaunchingWithOptions:")]
		void DidFinishLaunching (TVApplicationController appController, [NullAllowed] NSDictionary<NSString, NSObject> options);

		[Export ("appController:didFailWithError:")]
		void DidFail (TVApplicationController appController, NSError error);

		[Export ("appController:didStopWithOptions:")]
		void DidStop (TVApplicationController appController, [NullAllowed] NSDictionary<NSString, NSObject> options);

		[Export ("playerForAppController:")]
		[return: NullAllowed]
		TVPlayer GetPlayer (TVApplicationController appController);
	}

	interface ITVApplicationControllerDelegate { }

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TVApplicationController {
		[Export ("initWithContext:window:delegate:")]
		[DesignatedInitializer]
		NativeHandle Constructor (TVApplicationControllerContext context, [NullAllowed] UIWindow window, [NullAllowed] ITVApplicationControllerDelegate @delegate);

		[NullAllowed, Export ("window")]
		UIWindow Window { get; }

		[Export ("context")]
		TVApplicationControllerContext Context { get; }

		[Wrap ("WeakDelegate")]
		[NullAllowed]
		ITVApplicationControllerDelegate Delegate { get; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; }

		[Export ("navigationController")]
		UINavigationController NavigationController { get; }

		[Export ("evaluateInJavaScriptContext:completion:")]
		[Async]
		void Evaluate (Action<JSContext> evaluation, [NullAllowed] Action<bool> completion);

		[Export ("stop")]
		void Stop ();
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (NSObject))]
	interface TVColor : NSCopying {
		[Export ("colorType")]
		TVColorType ColorType { get; }

		[NullAllowed, Export ("color")]
		UIColor Color { get; }

		[NullAllowed, Export ("gradientColors")]
		UIColor [] GradientColors { get; }

		[NullAllowed, Export ("gradientPoints")]
		NSNumber [] GradientPoints { get; }
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (NSObject))]
	interface TVElementFactory {
		// FIXME: provide System.Type overload
		[Static]
		[Export ("registerViewElementClass:forElementName:")]
		void RegisterViewElementClass (Class elementClass, string elementName);
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (NSObject))]
	interface TVViewElementStyle : NSCopying {
		// FIXME: badly named, unsure of return value
		[Export ("valueForStyleProperty:")]
		[return: NullAllowed]
		NSObject ValueForStyleProperty (string name);

		[NullAllowed, Export ("backgroundColor")]
		TVColor BackgroundColor { get; }

		[NullAllowed, Export ("color")]
		TVColor Color { get; }

		[Export ("fontSize")]
		nfloat FontSize { get; }

		// FIXME: that's likely an (existing?) set of constants
		[NullAllowed, Export ("fontWeight")]
		NSString FontWeight { get; }

		[Export ("height")]
		nfloat Height { get; }

		[Export ("margin")]
		UIEdgeInsets Margin { get; }

		[Export ("focusMargin")]
		UIEdgeInsets FocusMargin { get; }

		[Export ("maxHeight")]
		nfloat MaxHeight { get; }

		[Export ("maxWidth")]
		nfloat MaxWidth { get; }

		[Export ("minHeight")]
		nfloat MinHeight { get; }

		[Export ("minWidth")]
		nfloat MinWidth { get; }

		[Export ("padding")]
		UIEdgeInsets Padding { get; }

		[Export ("textAlignment")]
		UITextAlignment TextAlignment { get; }

		[Export ("width")]
		nfloat Width { get; }

		[Export ("alignment")]
		TVElementAlignment Alignment { get; }

		[Export ("contentAlignment")]
		TVElementContentAlignment ContentAlignment { get; }

		[NullAllowed, Export ("highlightColor")]
		TVColor HighlightColor { get; }

		[NullAllowed, Export ("imageTreatmentName")]
		string ImageTreatmentName { get; }

		[Export ("interitemSpacing")]
		nfloat InteritemSpacing { get; }

		[NullAllowed, Export ("textHighlightStyle")]
		string TextHighlightStyle { get; }

		[Export ("textMinimumScaleFactor")]
		nfloat TextMinimumScaleFactor { get; }

		[Export ("position")]
		TVElementPosition Position { get; }

		[NullAllowed, Export ("ratingStyle")]
		string RatingStyle { get; }

		[Export ("maxTextLines")]
		nuint MaxTextLines { get; }

		[NullAllowed, Export ("textStyle")]
		string TextStyle { get; }

		[NullAllowed, Export ("tintColor")]
		TVColor TintColor { get; }
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (NSObject))]
	interface TVViewElement : NSCopying {
		[Export ("elementIdentifier")]
		string ElementIdentifier { get; }

		[Export ("elementName")]
		string ElementName { get; }

		[NullAllowed, Export ("parentViewElement", ArgumentSemantic.Weak)]
		TVViewElement ParentViewElement { get; }

		[NullAllowed, Export ("childViewElements")]
		TVViewElement [] ChildViewElements { get; }

		[NullAllowed, Export ("attributes")]
		NSDictionary<NSString, NSString> Attributes { get; }

		[NullAllowed, Export ("style")]
		TVViewElementStyle Style { get; }

		[NullAllowed, Export ("autoHighlightIdentifier")]
		string AutoHighlightIdentifier { get; }

		[Export ("disabled")]
		bool Disabled {
			[Bind ("isDisabled")]
			get;
			set;
		}

		[Internal]
		[Sealed]
		[Export ("updateType")]
		TVElementUpdateType _UpdateType { get; }

		[Export ("resetProperty:")]
		void Reset (TVElementResettableProperty resettableProperty);

		[Export ("dispatchEventOfType:canBubble:cancellable:extraInfo:completion:")]
		[Async (ResultType = typeof (TVViewElementDispatchResult))]
		void DispatchEvent (TVElementEventType type, bool canBubble, bool isCancellable, [NullAllowed] NSDictionary<NSString, NSObject> extraInfo, [NullAllowed] Action<bool, bool> completion);

		[Export ("dispatchEventWithName:canBubble:cancellable:extraInfo:completion:")]
		[Async (ResultType = typeof (TVViewElementDispatchResult))]
		void DispatchEvent (string eventName, bool canBubble, bool isCancellable, [NullAllowed] NSDictionary<NSString, NSObject> extraInfo, [NullAllowed] Action<bool, bool> completion);

		[Export ("elementData")]
		NSDictionary<NSString, NSObject> ElementData { get; }
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (TVViewElement))]
	interface TVImageElement {
		[NullAllowed, Export ("URL")]
		NSUrl Url { get; }

		[NullAllowed, Export ("srcset")]
		NSDictionary<NSString, NSUrl> SourceSet { get; }

		[Export ("imageType")]
		TVImageType ImageType { get; }
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Protocol]
	interface TVInterfaceCreating {
		[Export ("viewForElement:existingView:")]
		[return: NullAllowed]
		UIView GetViewForElement (TVViewElement element, [NullAllowed] UIView existingView);

		[Export ("viewControllerForElement:existingViewController:")]
		[return: NullAllowed]
		UIViewController GetViewControllerForElement (TVViewElement element, [NullAllowed] UIViewController existingViewController);

		[Export ("URLForResource:")]
		[return: NullAllowed]
		NSUrl GetUrlForResource (string resourceName);

		[Export ("imageForResource:")]
		[return: NullAllowed]
		UIImage GetImageForResource (string resourceName);

		[Export ("collectionViewCellClassForElement:")]
		[return: NullAllowed]
		Class GetCollectionViewCellClass (TVViewElement element);

		[Export ("playerViewControllerForPlayer:")]
		[return: NullAllowed]
		UIViewController GetPlayerViewController (TVPlayer player);
	}

	interface ITVInterfaceCreating { }

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (NSObject))]
	interface TVInterfaceFactory : TVInterfaceCreating {
		[Static]
		[Export ("sharedInterfaceFactory")]
		TVInterfaceFactory SharedInterfaceFactory { get; }

		[NullAllowed, Export ("extendedInterfaceCreator", ArgumentSemantic.Strong)]
		ITVInterfaceCreating ExtendedInterfaceCreator { get; set; }
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (NSObject))]
	interface TVStyleFactory {
		[Static]
		[Export ("registerStyle:withType:inherited:")]
		void RegisterStyle (string styleName, TVViewElementStyleType type, bool inherited);
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (TVViewElement))]
	interface TVTextElement {
		[NullAllowed, Export ("attributedText")]
		NSAttributedString AttributedText { get; }

		[Export ("textStyle")]
		TVTextElementStyle TextStyle { get; }

		[Export ("attributedStringWithFont:")]
		NSAttributedString GetAttributedString (UIFont font);

		[Export ("attributedStringWithFont:foregroundColor:textAlignment:")]
		NSAttributedString GetAttributedString (UIFont font, [NullAllowed] UIColor foregroundColor, UITextAlignment alignment);
	}

	interface ITVPlaybackEventMarshaling { }

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Protocol]
	interface TVPlaybackEventMarshaling {
		[Abstract]
		[NullAllowed, Export ("properties", ArgumentSemantic.Strong)]
		NSDictionary<NSString, NSObject> Properties { get; }

		[Export ("processReturnJSValue:inContext:")]
		void ProcessReturn (JSValue value, JSContext jsContext);
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TVPlaybackCustomEventUserInfo : TVPlaybackEventMarshaling {
		[Export ("initWithProperties:expectsReturnValue:")]
		NativeHandle Constructor ([NullAllowed] NSDictionary<NSString, NSObject> properties, bool expectsReturnValue);

		[Export ("expectsReturnValue")]
		bool ExpectsReturnValue { get; set; }

		[NullAllowed, Export ("returnValue", ArgumentSemantic.Strong)]
		NSObject ReturnValue { get; }
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TVPlaylist {
		[Export ("mediaItems", ArgumentSemantic.Copy)]
		TVMediaItem [] MediaItems { get; }

		[Export ("endAction", ArgumentSemantic.Assign)]
		TVPlaylistEndAction EndAction { get; }

		[Export ("repeatMode", ArgumentSemantic.Assign)]
		TVPlaylistRepeatMode RepeatMode { get; }

		[NullAllowed, Export ("userInfo", ArgumentSemantic.Copy)]
		NSDictionary<NSString, NSObject> UserInfo { get; }
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TVMediaItem {
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[NullAllowed, Export ("type", ArgumentSemantic.Strong)]
		NSString /* NS_TYPED_EXTENSIBLE_ENUM */ WeakType { get; }

		[Wrap ("TVMediaItemTypeExtensions.GetValue (WeakType!)")]
		TVMediaItemType Type { get; }

		[NullAllowed, Export ("url", ArgumentSemantic.Strong)]
		NSUrl Url { get; }

		[NullAllowed, Export ("title", ArgumentSemantic.Strong)]
		string Title { get; }

		[NullAllowed, Export ("subtitle", ArgumentSemantic.Strong)]
		string Subtitle { get; }

		[NullAllowed, Export ("itemDescription", ArgumentSemantic.Strong)]
		string ItemDescription { get; }

		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[NullAllowed, Export ("contentRatingDomain", ArgumentSemantic.Strong)]
		NSString /* NS_TYPED_EXTENSIBLE_ENUM */ WeakContentRatingDomain { get; }

		[Wrap ("TVMediaItemContentRatingDomainExtensions.GetValue (WeakContentRatingDomain)")]
		TVMediaItemContentRatingDomain ContentRatingDomain { get; }

		[NullAllowed, Export ("contentRatingRanking", ArgumentSemantic.Strong)]
		NSNumber ContentRatingRanking { get; }

		[NullAllowed, Export ("artworkImageURL", ArgumentSemantic.Strong)]
		NSUrl ArtworkImageUrl { get; }

		[Export ("containsExplicitContent")]
		bool ExplicitContent { get; }

		/// <summary>Gets the resume time.</summary>
		/// <value>The resume time, in seconds.</value>
		[Export ("resumeTime")]
		/* NSInterval */
		double ResumeTime { get; }

		[Export ("interstitials", ArgumentSemantic.Strong)]
		TVTimeRange [] Interstitials { get; }

		[Export ("highlightGroups", ArgumentSemantic.Strong)]
		TVHighlightGroup [] HighlightGroups { get; }

		[Export ("userInfo", ArgumentSemantic.Strong)]
		NSDictionary<NSString, NSObject> UserInfo { get; }
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TVTimeRange {
		/// <summary>Gets the start time.</summary>
		/// <value>The start time, in seconds.</value>
		[Export ("startTime")]
		/* NSInterval */
		double StartTime { get; }

		/// <summary>Gets the end time.</summary>
		/// <value>The end time, in seconds.</value>
		[Export ("endTime")]
		/* NSInterval */
		double EndTime { get; }

		/// <summary>Gets the duration.</summary>
		/// <value>The duration, in seconds.</value>
		[Export ("duration")]
		/* NSInterval */
		double Duration { get; }
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TVHighlightGroup {
		[NullAllowed, Export ("localizedName", ArgumentSemantic.Strong)]
		string LocalizedName { get; }

		[Export ("highlights", ArgumentSemantic.Strong)]
		TVHighlight [] Highlights { get; }
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TVHighlight {
		[NullAllowed, Export ("localizedName", ArgumentSemantic.Strong)]
		string LocalizedName { get; }

		[NullAllowed, Export ("highlightDescription", ArgumentSemantic.Strong)]
		string HighlightDescription { get; }

		[Export ("timeRange", ArgumentSemantic.Strong)]
		TVTimeRange TimeRange { get; }

		[NullAllowed, Export ("imageURL", ArgumentSemantic.Strong)]
		NSUrl ImageUrl { get; }
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TVPlayer {
		[Export ("initWithPlayer:")]
		NativeHandle Constructor (AVPlayer player);

		[Export ("player", ArgumentSemantic.Strong)]
		AVPlayer Player { get; }

		[NullAllowed, Export ("playlist", ArgumentSemantic.Strong)]
		TVPlaylist Playlist { get; }

		[Export ("state", ArgumentSemantic.Assign)]
		TVPlaybackState State { get; }

		[NullAllowed, Export ("currentMediaItem", ArgumentSemantic.Strong)]
		TVMediaItem CurrentMediaItem { get; }

		[NullAllowed, Export ("nextMediaItem", ArgumentSemantic.Strong)]
		TVMediaItem NextMediaItem { get; }

		[NullAllowed, Export ("previousMediaItem", ArgumentSemantic.Strong)]
		TVMediaItem PreviousMediaItem { get; }

		[Async]
		[Export ("dispatchEvent:userInfo:completion:")]
		void DispatchEvent (string @event, [NullAllowed] ITVPlaybackEventMarshaling userInfo, [NullAllowed] Action<bool> completion);

		[Export ("pause")]
		void Pause ();

		[Export ("next")]
		void Next ();

		[Export ("previous")]
		void Previous ();

		[Export ("changeToMediaItemAtIndex:")]
		void ChangeToMediaItem (nint index);

		[Export ("presentWithAnimation:")]
		void Present (bool animated);
	}

	/// <summary>Enumerates the errors that can occur when working with a TVML document.</summary>
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Native]
	[ErrorDomain ("TVDocumentErrorDomain")]
	public enum TVDocumentError : long {
		/// <summary>The operation failed.</summary>
		Failed,
		/// <summary>The operation was canceled.</summary>
		Cancelled,
	}

	interface ITVBrowserViewControllerDataSource { }

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Protocol]
	[Model]
	[BaseType (typeof (NSObject))]
	interface TVBrowserViewControllerDataSource {
		[Abstract]
		[Export ("browserViewController:documentViewControllerForElement:")]
		[return: NullAllowed]
		TVDocumentViewController GetCorrespondingDocumentViewController (TVBrowserViewController browserViewController, TVViewElement viewElement);
	}

	interface ITVBrowserViewControllerDelegate { }

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Protocol]
	[Model]
	[BaseType (typeof (NSObject))]
	interface TVBrowserViewControllerDelegate {
		[Export ("browserViewController:willCenterOnViewElement:")]
		void WillCenterOnViewElement (TVBrowserViewController browserViewController, TVViewElement viewElement);

		[Export ("browserViewController:didCenterOnViewElement:")]
		void DidCenterOnViewElement (TVBrowserViewController browserViewController, TVViewElement viewElement);
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (UIViewController))]
	[DisableDefaultCtor]
	interface TVBrowserViewController {

		// inlined from base class
		[DesignatedInitializer]
		[Export ("initWithNibName:bundle:")]
		NativeHandle Constructor ([NullAllowed] string nibName, [NullAllowed] NSBundle bundle);

		[Export ("viewElement", ArgumentSemantic.Strong)]
		TVViewElement ViewElement { get; }

		[Export ("cornerRadius")]
		nfloat CornerRadius { get; set; }

		[Export ("interitemSpacing")]
		nfloat InteritemSpacing { get; set; }

		[Export ("maskInset", ArgumentSemantic.Assign)]
		UIEdgeInsets MaskInset { get; set; }

		[Export ("centeredViewElement", ArgumentSemantic.Strong)]
		TVViewElement CenteredViewElement { get; set; }

		[Wrap ("WeakDelegate")]
		[NullAllowed]
		ITVBrowserViewControllerDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		[Wrap ("WeakDataSource")]
		[NullAllowed]
		ITVBrowserViewControllerDataSource DataSource { get; set; }

		[NullAllowed, Export ("dataSource", ArgumentSemantic.Weak)]
		NSObject WeakDataSource { get; set; }

		[Static]
		[Export ("viewControllerForElement:")]
		[return: NullAllowed]
		TVBrowserViewController GetCorrespondingViewController (TVViewElement viewElement);
	}

	interface ITVDocumentViewControllerDelegate { }

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[Protocol]
	[Model]
	[BaseType (typeof (NSObject))]
	interface TVDocumentViewControllerDelegate {

		[Export ("documentViewControllerWillUpdate:")]
		void WillUpdate (TVDocumentViewController documentViewController);

		[Export ("documentViewControllerDidUpdate:")]
		void DidUpdate (TVDocumentViewController documentViewController);

		[Export ("documentViewController:didUpdateWithContext:")]
		void DidUpdate (TVDocumentViewController documentViewController, NSDictionary<NSString, NSObject> context);

		[Export ("documentViewController:didFailUpdateWithError:")]
		void DidFailUpdate (TVDocumentViewController documentViewController, NSError error);

		[Export ("documentViewController:handleEvent:withElement:")]
		bool HandleEvent (TVDocumentViewController documentViewController, NSString /* TVDocumentEvent */ @event, TVViewElement element);
	}

	/// <summary>Enumerates the events that can be dispatched for a TVML document.</summary>
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	enum TVDocumentEvent {
		/// <summary>The user pressed the Play button.</summary>
		[Field ("TVDocumentEventPlay")]
		Play,
		/// <summary>The user selected an element.</summary>
		[Field ("TVDocumentEventSelect")]
		Select,
		/// <summary>The user pressed and held the select button on an element.</summary>
		[Field ("TVDocumentEventHoldSelect")]
		HoldSelect,
		/// <summary>An element was highlighted.</summary>
		[Field ("TVDocumentEventHighlight")]
		Highlight,
		/// <summary>The document was loaded.</summary>
		[Field ("TVDocumentEventLoad")]
		Load,
		/// <summary>The document was unloaded.</summary>
		[Field ("TVDocumentEventUnload")]
		Unload,
		/// <summary>The document appeared.</summary>
		[Field ("TVDocumentEventAppear")]
		Appear,
		/// <summary>The document disappeared.</summary>
		[Field ("TVDocumentEventDisappear")]
		Disappear,
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (UIViewController))]
	[DisableDefaultCtor]
	interface TVDocumentViewController {

		// initWithNibName:bundle: and initWithCoder: are both marked as unavailable (and not inlined)

		[Export ("documentContext", ArgumentSemantic.Strong)]
		NSDictionary<NSString, NSObject> DocumentContext { get; }

		[NullAllowed, Export ("appController", ArgumentSemantic.Weak)]
		TVApplicationController AppController { get; }

		[Wrap ("WeakDelegate")]
		[NullAllowed]
		ITVDocumentViewControllerDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		[Static]
		[Export ("viewControllerWithContext:forAppController:")]
		TVDocumentViewController CreateViewController (NSDictionary<NSString, NSObject> context, TVApplicationController appController);

		[Export ("updateUsingContext:")]
		void Update (NSDictionary<NSString, NSObject> context);
	}

	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use SwiftUI or UIKit instead.")]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TVBrowserTransitionAnimator : UIViewControllerAnimatedTransitioning {
	}
}
