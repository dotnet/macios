//
// SSEnums.cs: SafariServices framework enums
//
// Authors:
//   Sebastien Pouliot  <sebastien@xamarin.com>
//
// Copyright 2013-2014, 2016 Xamarin Inc.
// Copyright 2019 Microsoft Corporation
//

namespace SafariServices {

	// NSInteger -> SSReadingList.h
	/// <summary>Enumerates errors that can occur when adding a URL to the Safari Reading List.</summary>
	[NoMac]
	[MacCatalyst (14, 0)]
	[Native ("SSReadingListErrorCode")]
	[ErrorDomain ("SSReadingListErrorDomain")]
	public enum SSReadingListError : long {
		/// <summary>The URL scheme is not supported by the Safari Reading List.</summary>
		UrlSchemeNotAllowed = 1,
	}

	/// <summary>Enumerates errors that can occur when working with content blockers.</summary>
	[NoMac]
	[Deprecated (PlatformName.iOS, 10, 0, message: "Use 'SFErrorCode' enum.")]
	[MacCatalyst (13, 4)]
	[Deprecated (PlatformName.MacCatalyst, 13, 4, message: "Use 'SFErrorCode' enum.")]
	[Native]
	[ErrorDomain ("SFContentBlockerErrorDomain")]
	public enum SFContentBlockerErrorCode : long {
		/// <summary>No error occurred.</summary>
		Ok = 0,
		/// <summary>No content blocker was found for the specified bundle ID, or the content blocker belongs to another app.</summary>
		NoExtensionFound = 1,
		/// <summary>The content blocker returned an extension item that didn't contain an attachment.</summary>
		NoAttachmentFound = 2,
		/// <summary>An error occurred that prevented the content blocker from loading.</summary>
		LoadingInterrupted = 3,
	}

	/// <summary>Enumerates errors that that Safari can encounter when working with content blockers or app extensions.</summary>
	[Introduced (PlatformName.MacCatalyst, 13, 4)]
	[Native]
	[ErrorDomain ("SFErrorDomain")]
	public enum SFErrorCode : long {
		/// <summary>No error occurred.</summary>
		Ok = 0,
		/// <summary>No blocker or extension was found for the specified bundle ID, or the specified extension is owned by someone else.</summary>
		NoExtensionFound = 1,
		/// <summary>The blocker returned an extension item that did not contain an attachment.</summary>
		NoAttachmentFound = 2,
		/// <summary>An error occurred that prevented the blocker or extension from loading.</summary>
		LoadingInterrupted = 3,
		/// <summary>An internal error occurred.</summary>
		InternalError = 4,
		/// <summary>The app is missing an entitlement.</summary>
		MissingEntitlement = 5,
		/// <summary>The maximum number of allowed attempts to load the extension has been exceeded.</summary>
		MaximumAttemptsExceeded = 6,
	}

	/// <summary>Enumerates the errors that can occur when accessing Safari settings.</summary>
	[NoTV, NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
	[Native]
	[ErrorDomain ("SFSafariSettingsErrorDomain")]
	public enum SFSafariSettingsError : long {
		/// <summary>The app isn't allowed to access Safari settings.</summary>
		NotAllowed,
		/// <summary>Accessing Safari settings failed.</summary>
		Failed,
	}

	/// <summary>Specifies the title of the dismiss button in a Safari view controller.</summary>
	[NoMac]
	[MacCatalyst (13, 1)]
	[Native]
	public enum SFSafariViewControllerDismissButtonStyle : long {
		/// <summary>Displays a button labeled Done.</summary>
		Done,
		/// <summary>Displays a button labeled Close.</summary>
		Close,
		/// <summary>Displays a button labeled Cancel.</summary>
		Cancel,
	}

	/// <summary>Enumerates the errors that an authentication session can report.</summary>
	[NoMac]
	[Native]
	[ErrorDomain ("SFAuthenticationErrorDomain")]
	[Deprecated (PlatformName.iOS, 12, 0, message: "Use 'ASWebAuthenticationSessionErrorCode' instead.")]
	[MacCatalyst (13, 1)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'ASWebAuthenticationSessionErrorCode' instead.")]
	public enum SFAuthenticationError : long {
		/// <summary>The user canceled the login, either by canceling the permission alert or by dismissing the authentication web page.</summary>
		CanceledLogin = 1,
	}
}
