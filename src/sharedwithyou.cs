//
// SharedWithYou C# bindings
//
// Authors:
//	Manuel de la Pena Saenz <mandel@microsoft.com>
//
// Copyright 2022 Microsoft Corporation All rights reserved.
//

using AVFoundation;
using CoreFoundation;
using CoreGraphics;
using SharedWithYouCore;
using UniformTypeIdentifiers;

#if MONOMAC
using AppKit;
using UIViewController = AppKit.NSViewController;
using UIView = AppKit.NSView;
using UIMenu = AppKit.NSMenu;
using UIImage = AppKit.NSImage;
using ICloudSharingControllerDelegate = AppKit.INSCloudSharingServiceDelegate;
using UIWindow = AppKit.NSWindow;
using UIBarButtonItem = Foundation.NSObject;
#else
using UIKit;
using ICloudSharingControllerDelegate = UIKit.IUICloudSharingControllerDelegate;
using NSMenuItem = Foundation.NSObject;
using NSToolbarItem = Foundation.NSObject;
#endif

namespace SharedWithYou {

	/// <summary>Enumerates the background styles of an attribution view.</summary>
	[TV (16, 0), iOS (16, 0), MacCatalyst (16, 0)]
	[Native]
	public enum SWAttributionViewBackgroundStyle : long {
		/// <summary>The default background.</summary>
		Default = 0,
		/// <summary>A solid color background.</summary>
		Color,
		/// <summary>A material background.</summary>
		Material,
	}

	/// <summary>Enumerates the contexts in which an attribution view is displayed.</summary>
	[TV (16, 0), iOS (16, 0), MacCatalyst (16, 0)]
	[Native]
	public enum SWAttributionViewDisplayContext : long {
		/// <summary>The view is displayed in a summary, such as a list.</summary>
		Summary = 0,
		/// <summary>The view is displayed in a detailed view.</summary>
		Detail,
	}

	/// <summary>Enumerates the horizontal alignments of an attribution view.</summary>
	[TV (16, 0), iOS (16, 0), MacCatalyst (16, 0)]
	[Native]
	public enum SWAttributionViewHorizontalAlignment : long {
		/// <summary>The default alignment.</summary>
		Default = 0,
		/// <summary>Aligned to the leading edge.</summary>
		Leading,
		/// <summary>Aligned to the center.</summary>
		Center,
		/// <summary>Aligned to the trailing edge.</summary>
		Trailing,
	}

	/// <summary>Enumerates the errors reported by the highlight center.</summary>
	[TV (16, 0), iOS (16, 0)]
	[MacCatalyst (16, 0)]
	[Native]
	public enum SWHighlightCenterErrorCode : long {
		/// <summary>There's no error.</summary>
		NoError = 0,
		/// <summary>An internal error occurred.</summary>
		InternalError,
		/// <summary>The URL is invalid.</summary>
		InvalidURL,
		/// <summary>Access was denied.</summary>
		AccessDenied,
	}

	/// <summary>Enumerates what triggered a highlight change event.</summary>
	[NoTV, iOS (16, 0), MacCatalyst (16, 0)]
	[Native]
	public enum SWHighlightChangeEventTrigger : long {
		/// <summary>The content was edited.</summary>
		Edit = 1,
		/// <summary>A comment was added.</summary>
		Comment = 2,
	}

	/// <summary>Enumerates what triggered a highlight membership event.</summary>
	[NoTV, iOS (16, 0), MacCatalyst (16, 0)]
	[Native]
	public enum SWHighlightMembershipEventTrigger : long {
		/// <summary>A collaborator was added.</summary>
		AddedCollaborator = 1,
		/// <summary>A collaborator was removed.</summary>
		RemovedCollaborator = 2,
	}

	/// <summary>Enumerates what triggered a highlight persistence event.</summary>
	[NoTV, iOS (16, 0), MacCatalyst (16, 0)]
	[Native]
	public enum SWHighlightPersistenceEventTrigger : long {
		/// <summary>The content was created.</summary>
		Created = 1,
		/// <summary>The content was deleted.</summary>
		Deleted = 2,
		/// <summary>The content was renamed.</summary>
		Renamed = 3,
		/// <summary>The content was moved.</summary>
		Moved = 4,
	}

	[TV (16, 0), iOS (16, 0), MacCatalyst (16, 0)]
	[BaseType (typeof (UIView))]
	interface SWAttributionView {

		[DesignatedInitializer]
		[Export ("initWithFrame:")]
		NativeHandle Constructor (CGRect frame);

		[NullAllowed, Export ("highlight", ArgumentSemantic.Strong)]
		SWHighlight Highlight { get; set; }

		[Export ("displayContext", ArgumentSemantic.Assign)]
		SWAttributionViewDisplayContext DisplayContext { get; set; }

		[Export ("horizontalAlignment", ArgumentSemantic.Assign)]
		SWAttributionViewHorizontalAlignment HorizontalAlignment { get; set; }

		[Export ("backgroundStyle", ArgumentSemantic.Assign)]
		SWAttributionViewBackgroundStyle BackgroundStyle { get; set; }

		[Export ("preferredMaxLayoutWidth")]
		nfloat PreferredMaxLayoutWidth { get; set; }

		[Export ("highlightMenu", ArgumentSemantic.Strong)]
		UIMenu HighlightMenu { get; }

		[NullAllowed, Export ("menuTitleForHideAction", ArgumentSemantic.Strong)]
		string MenuTitleForHideAction { get; set; }

		[NullAllowed, Export ("supplementalMenu", ArgumentSemantic.Strong)]
		UIMenu SupplementalMenu { get; set; }

		[NoMac, NoiOS, NoMacCatalyst]
		[Export ("enablesMarquee")]
		bool EnablesMarquee { get; set; }
	}

	[TV (16, 0), iOS (16, 0), MacCatalyst (16, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface SWHighlight : NSSecureCoding, NSCopying {

		[NoTV]
		[MacCatalyst (13, 1)]
		[Field ("SWCollaborationMetadataTypeIdentifier")]
		NSString MetadataTypeIdentifier { get; }

		/// <summary>Gets the type identifier that signals the system to use the app's local document version for a copy representation.</summary>
		[NoTV, iOS (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
		[Field ("SWCopyRepresentationTypeIdentifier", "SharedWithYouCore")]
		NSString CopyRepresentationTypeIdentifier { get; }

		[Export ("identifier", ArgumentSemantic.Copy)]
		NSObject/*<NSSecureCoding, NSCopying>*/ Identifier { get; }

		[Export ("URL", ArgumentSemantic.Copy)]
		NSUrl Url { get; }
	}

	interface ISWHighlightCenterDelegate { }

	[TV (16, 0), iOS (16, 0), MacCatalyst (16, 0)]
	[Protocol, Model]
	[BaseType (typeof (NSObject))]
	interface SWHighlightCenterDelegate {
		[Abstract]
		[Export ("highlightCenterHighlightsDidChange:")]
		void HighlightsDidChange (SWHighlightCenter highlightCenter);
	}

	[TV (16, 0), iOS (16, 0), MacCatalyst (16, 0)]
	[BaseType (typeof (NSObject))]
	interface SWHighlightCenter {
		[Wrap ("WeakDelegate")]
		[NullAllowed]
		ISWHighlightCenterDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		[Export ("highlights", ArgumentSemantic.Copy)]
		SWHighlight [] Highlights { get; }

		[Static]
		[Export ("highlightCollectionTitle")]
		string HighlightCollectionTitle { get; }

		[Static]
		[Export ("systemCollaborationSupportAvailable")]
		bool SystemCollaborationSupportAvailable { [Bind ("isSystemCollaborationSupportAvailable")] get; }

		[Async]
		[Export ("getHighlightForURL:completionHandler:")]
		void GetHighlight (NSUrl urL, Action<SWHighlight, NSError> completionHandler);

		[NoTV]
		[MacCatalyst (13, 1)]
		[Export ("collaborationHighlightForIdentifier:error:")]
		[return: NullAllowed]
		SWCollaborationHighlight GetCollaborationHighlight (string collaborationIdentifier, [NullAllowed] out NSError error);

		[NoTV]
		[MacCatalyst (13, 1)]
		[Async]
		[Export ("getCollaborationHighlightForURL:completionHandler:")]
		void GetCollaborationHighlight (NSUrl url, Action<SWCollaborationHighlight, NSError> completionHandler);

		[NoTV]
		[MacCatalyst (13, 1)]
		[Export ("postNoticeForHighlightEvent:")]
		void PostNotice (ISWHighlightEvent @event);

		[iOS (16, 1), NoTV]
		[MacCatalyst (16, 1)]
		[Export ("clearNoticesForHighlight:")]
		void ClearNotices (SWCollaborationHighlight highlight);

		[NoTV]
		[MacCatalyst (13, 1)]
		[Async]
		[Export ("getSignedIdentityProofForCollaborationHighlight:usingData:completionHandler:")]
		void GetSignedIdentityProof (SWCollaborationHighlight collaborationHighlight, NSData data, Action<SWSignedPersonIdentityProof, NSError> completionHandler);
	}

	[NoTV, NoiOS, NoMacCatalyst]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface SWRemoveParticipantAlert {
		[Static]
		[Export ("showAlertWithParticipant:highlight:inWindow:")]
		void ShowAlert (SWPerson participant, SWCollaborationHighlight highlight, [NullAllowed] UIWindow window);
	}

	[NoMac, NoTV, iOS (16, 0), MacCatalyst (16, 0)]
	[BaseType (typeof (UIViewController))]
	[DisableDefaultCtor]
	interface SWRemoveParticipantAlertController {
		[Static]
		[Export ("alertControllerWithParticipant:highlight:")]
		SWRemoveParticipantAlertController Create (SWPerson participant, SWCollaborationHighlight highlight);
	}

	interface ISWCollaborationViewDelegate { }

	[NoTV, iOS (16, 0), MacCatalyst (16, 0)]
	[Protocol, Model]
	[BaseType (typeof (NSObject))]
	interface SWCollaborationViewDelegate {

		// [DesignatedInitializer]
		// [Export ("initWithFrame:")]
		// NativeHandle Constructor (CGRect frame);

		[Export ("collaborationViewShouldPresentPopover:")]
		bool ShouldPresentPopover (SWCollaborationView collaborationView);

		[Export ("collaborationViewWillPresentPopover:")]
		void WillPresentPopover (SWCollaborationView collaborationView);

		[Export ("collaborationViewDidDismissPopover:")]
		void DidDismissPopover (SWCollaborationView collaborationView);
	}

	[NoTV, iOS (16, 0), MacCatalyst (16, 0)]
	[BaseType (typeof (UIView))]
	interface SWCollaborationView {

		[DesignatedInitializer]
		[Export ("initWithFrame:")]
		NativeHandle Constructor (CGRect frame);

		[Wrap ("WeakCloudSharingDelegate")]
		[NullAllowed]
		ICloudSharingControllerDelegate CloudSharingDelegate { get; set; }

		[NullAllowed, Export ("cloudSharingDelegate", ArgumentSemantic.Weak)]
		NSObject WeakCloudSharingDelegate { get; set; }

		[Export ("setContentView:")]
		void SetContentView (UIView detailViewListContentView);

		[Export ("initWithItemProvider:")]
		NativeHandle Constructor (NSItemProvider itemProvider);

		[Export ("activeParticipantCount")]
		nuint ActiveParticipantCount { get; set; }

		/// <summary>Gets or sets whether the collaboration button displays the participant count.</summary>
		/// <value><see langword="true" /> to display the count; otherwise, <see langword="false" />. The default is <see langword="true" />.</value>
		[iOS (27, 2), Mac (27, 2), MacCatalyst (27, 2)]
		[Export ("showsParticipantCount")]
		bool ShowsParticipantCount { get; set; }

		/// <summary>Gets or sets the number of pending access requests.</summary>
		[iOS (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
		[Export ("pendingAccessRequestsCount")]
		nuint PendingAccessRequestsCount { get; set; }

		[Wrap ("WeakDelegate")]
		[NullAllowed]
		ISWCollaborationViewDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		[Export ("headerTitle")]
		string HeaderTitle { get; set; }

		[Export ("headerSubtitle")]
		string HeaderSubtitle { get; set; }

		[Export ("headerImage", ArgumentSemantic.Strong)]
		UIImage HeaderImage { get; set; }

		[NoiOS, NoMacCatalyst]
		[Export ("menuFormRepresentation")]
		NSMenuItem MenuFormRepresentation { get; }

		[NoMac]
		[MacCatalyst (13, 1)]
		[Wrap ("WeakCloudSharingControllerDelegate")]
		[NullAllowed]
		ICloudSharingControllerDelegate CloudSharingControllerDelegate { get; set; }

		[NoMac]
		[MacCatalyst (13, 1)]
		[NullAllowed, Export ("cloudSharingControllerDelegate", ArgumentSemantic.Weak)]
		NSObject WeakCloudSharingControllerDelegate { get; set; }

		[NoiOS, NoMacCatalyst]
		[Wrap ("WeakCloudSharingServiceDelegate")]
		[NullAllowed]
		ICloudSharingControllerDelegate CloudSharingServiceDelegate { get; set; }

		[NoiOS, NoMacCatalyst]
		[NullAllowed, Export ("cloudSharingServiceDelegate", ArgumentSemantic.Weak)]
		NSObject WeakCloudSharingServiceDelegate { get; set; }

		// should not be Async
		[Export ("dismissPopover:")]
		void DismissPopover ([NullAllowed] Action callback);

		[Export ("manageButtonTitle")]
		string ManageButtonTitle { get; set; }

		[Export ("setShowManageButton:")]
		void SetShowManageButton (bool showManageButton);
	}

	/// <summary>A bar button item that presents collaboration details.</summary>
	[NoTV, NoMac, iOS (27, 3), MacCatalyst (27, 3)]
	[BaseType (typeof (UIBarButtonItem))]
	[DisableDefaultCtor]
	interface SWCollaborationBarButtonItem {
		/// <summary>Creates a collaboration bar button item for an item provider.</summary>
		/// <param name="itemProvider">The item provider describing the collaboration.</param>
		[Export ("initWithItemProvider:")]
		NativeHandle Constructor (NSItemProvider itemProvider);

		/// <summary>Gets or sets the delegate for the built-in cloud-sharing controller.</summary>
		/// <remarks>Keep a strong reference to the delegate while it is in use.</remarks>
		[Wrap ("WeakCloudSharingControllerDelegate")]
		[NullAllowed]
		ICloudSharingControllerDelegate CloudSharingControllerDelegate { get; set; }

		/// <summary>Gets or sets the weakly held delegate for the built-in cloud-sharing controller.</summary>
		[NullAllowed, Export ("cloudSharingControllerDelegate", ArgumentSemantic.Weak)]
		NSObject WeakCloudSharingControllerDelegate { get; set; }

		/// <summary>Gets or sets the number of active participants.</summary>
		[Export ("activeParticipantCount")]
		nint ActiveParticipantCount { get; set; }

		/// <summary>Gets or sets whether the collaboration button displays the participant count.</summary>
		[Export ("showsParticipantCount")]
		bool ShowsParticipantCount { get; set; }

		/// <summary>Gets or sets the number of pending access requests.</summary>
		[Export ("pendingAccessRequestsCount")]
		nint PendingAccessRequestsCount { get; set; }

		/// <summary>Gets or sets whether the detail view displays the built-in manage-share button.</summary>
		[Export ("showManageButton")]
		bool ShowManageButton { get; set; }

		/// <summary>Gets or sets the title of the built-in manage-share button.</summary>
		[Export ("manageButtonTitle", ArgumentSemantic.Copy)]
		string ManageButtonTitle { get; set; }

		/// <summary>Gets or sets additional content for the collaboration detail view.</summary>
		[NullAllowed, Export ("detailViewListContent", ArgumentSemantic.Strong)]
		UIView DetailViewListContent { get; set; }

		/// <summary>Dismisses the collaboration popover.</summary>
		/// <param name="animated">Whether to animate the dismissal.</param>
		/// <param name="completion">An optional handler invoked when dismissal completes.</param>
		[Async (XmlDocs = """
			<summary>Asynchronously dismisses the collaboration popover.</summary>
			<param name="animated">Whether to animate the dismissal.</param>
			<returns>A task that completes when the popover dismissal finishes.</returns>
			""")]
		[Export ("dismissPopoverAnimated:completion:")]
		void DismissPopover (bool animated, [NullAllowed] Action completion);
	}

	/// <summary>A toolbar item that presents collaboration details.</summary>
	[NoTV, NoiOS, NoMacCatalyst, Mac (27, 3)]
	[BaseType (typeof (NSToolbarItem))]
	[DisableDefaultCtor]
	interface SWCollaborationToolbarItem {
		/// <summary>Creates a collaboration toolbar item with the specified identifier.</summary>
		/// <param name="itemIdentifier">The toolbar item's identifier.</param>
		[DesignatedInitializer]
		[Export ("initWithItemIdentifier:")]
		NativeHandle Constructor (string itemIdentifier);

		/// <summary>Creates a collaboration toolbar item for an item provider.</summary>
		/// <param name="itemProvider">The item provider describing the collaboration.</param>
		[Export ("initWithItemProvider:")]
		NativeHandle Constructor (NSItemProvider itemProvider);

		/// <summary>Gets or sets the number of active participants.</summary>
		[Export ("activeParticipantCount")]
		nint ActiveParticipantCount { get; set; }

		/// <summary>Gets or sets whether the collaboration button displays the participant count.</summary>
		[Export ("showsParticipantCount")]
		bool ShowsParticipantCount { get; set; }

		/// <summary>Gets or sets the number of pending access requests.</summary>
		[Export ("pendingAccessRequestsCount")]
		nint PendingAccessRequestsCount { get; set; }

		/// <summary>Gets or sets whether the detail view displays the built-in manage-share button.</summary>
		[Export ("showManageButton")]
		bool ShowManageButton { get; set; }

		/// <summary>Gets or sets the title of the built-in manage-share button.</summary>
		[Export ("manageButtonTitle", ArgumentSemantic.Copy)]
		string ManageButtonTitle { get; set; }

		/// <summary>Gets or sets additional content for the collaboration detail view.</summary>
		[NullAllowed, Export ("detailViewListContent", ArgumentSemantic.Strong)]
		UIView DetailViewListContent { get; set; }

		/// <summary>Dismisses the collaboration popover.</summary>
		/// <param name="animated">Whether to animate the dismissal.</param>
		/// <param name="completion">An optional handler invoked when dismissal completes.</param>
		[Async (XmlDocs = """
			<summary>Asynchronously dismisses the collaboration popover.</summary>
			<param name="animated">Whether to animate the dismissal.</param>
			<returns>A task that completes when the popover dismissal finishes.</returns>
			""")]
		[Export ("dismissPopoverAnimated:completion:")]
		void DismissPopover (bool animated, [NullAllowed] Action completion);
	}

	[NoTV, iOS (16, 0), MacCatalyst (16, 0)]
	[BaseType (typeof (SWHighlight))]
	interface SWCollaborationHighlight : NSSecureCoding, NSCopying {
		[Export ("collaborationIdentifier")]
		string CollaborationIdentifier { get; }

		[NullAllowed, Export ("title")]
		string Title { get; }

		[Export ("creationDate", ArgumentSemantic.Copy)]
		NSDate CreationDate { get; }

		[Export ("contentType", ArgumentSemantic.Copy)]
		UTType ContentType { get; }
	}

	interface ISWHighlightEvent { }

	[NoTV, iOS (16, 0), MacCatalyst (16, 0)]
	[Protocol]
	interface SWHighlightEvent : NSSecureCoding, NSCopying {
		[Abstract]
		[Export ("highlightURL", ArgumentSemantic.Copy)]
		NSUrl HighlightUrl { get; }
	}

	[NoTV, iOS (16, 0), MacCatalyst (16, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface SWHighlightChangeEvent : SWHighlightEvent {
		[Export ("changeEventTrigger", ArgumentSemantic.Assign)]
		SWHighlightChangeEventTrigger ChangeEventTrigger { get; }

		[Export ("initWithHighlight:trigger:")]
		NativeHandle Constructor (SWHighlight highlight, SWHighlightChangeEventTrigger trigger);
	}

	[NoTV, iOS (16, 0), MacCatalyst (16, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface SWHighlightMembershipEvent : SWHighlightEvent {
		[Export ("membershipEventTrigger", ArgumentSemantic.Assign)]
		SWHighlightMembershipEventTrigger MembershipEventTrigger { get; }

		[Export ("initWithHighlight:trigger:")]
		NativeHandle Constructor (SWHighlight highlight, SWHighlightMembershipEventTrigger trigger);
	}

	[NoTV, iOS (16, 0), MacCatalyst (16, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface SWHighlightMentionEvent : SWHighlightEvent {
		[Export ("mentionedPersonHandle", ArgumentSemantic.Strong)]
		string MentionedPersonHandle { get; }

		[Export ("initWithHighlight:mentionedPersonCloudKitShareHandle:")]
		NativeHandle Constructor (SWHighlight highlight, string handle);

		[Export ("initWithHighlight:mentionedPersonIdentity:")]
		NativeHandle Constructor (SWHighlight highlight, SWPersonIdentity identity);
	}

	[NoTV, iOS (16, 0), MacCatalyst (16, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface SWHighlightPersistenceEvent : SWHighlightEvent {
		[Export ("persistenceEventTrigger", ArgumentSemantic.Assign)]
		SWHighlightPersistenceEventTrigger PersistenceEventTrigger { get; }

		[Export ("initWithHighlight:trigger:")]
		NativeHandle Constructor (SWHighlight highlight, SWHighlightPersistenceEventTrigger trigger);
	}


}
