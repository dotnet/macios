//
// AutomaticAssessmentConfiguration C# bindings
//
// Authors:
//	Alex Soto <alexsoto@microsoft.com>
//	TJ Lambert <TJ.Lambert@microsoft.com>
//
// Copyright (c) Microsoft Corporation.
//

namespace AutomaticAssessmentConfiguration {

	/// <summary>Enumerates the errors reported by an assessment session.</summary>
	[ErrorDomain ("AEAssessmentErrorDomain")]
	[iOS (13, 4)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum AEAssessmentErrorCode : long {
		/// <summary>An unknown error occurred.</summary>
		Unknown = 1,
		/// <summary>The platform doesn't support this assessment session.</summary>
		UnsupportedPlatform = 2,
		/// <summary>Multiple participants aren't supported.</summary>
		MultipleParticipantsNotSupported = 3,
		/// <summary>Updating the configuration of a running session isn't supported.</summary>
		ConfigurationUpdatesNotSupported = 4,
		/// <summary>The required participants aren't available.</summary>
		RequiredParticipantsNotAvailable = 5,
	}

	[Static]
	public interface AEAssessmentErrorKeys {
		[Field ("AENotInstalledParticipantsKey")]
		NSString NotInstalledParticipants { get; set; }

		[Field ("AERestrictedSystemParticipantsKey")]
		NSString RestrictedSystemParticipants { get; set; }
	}

	/// <summary>Enumerates the autocorrect modes that can be allowed during an assessment.</summary>
	[iOS (14, 0)]
	[MacCatalyst (18, 0)]
	[Mac (15, 0)]
	[Native]
	enum AEAutocorrectMode : long {
		/// <summary>No autocorrection.</summary>
		None = 0,
		/// <summary>Spelling autocorrection.</summary>
		Spelling = 1 << 0,
		/// <summary>Punctuation autocorrection.</summary>
		Punctuation = 1 << 1,
	}

	/// <summary>Enumerates the types of user accounts.</summary>
	[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
	[Native]
	enum AEUserAccountType : long {
		/// <summary>Any type of account.</summary>
		Any = 0,
		/// <summary>A standard account.</summary>
		Standard = 1,
		/// <summary>A guest account.</summary>
		Guest = 2,
	}

	/// <summary>Enumerates the items of the Apple menu.</summary>
	[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
	enum AEAppleMenuItem {
		/// <summary>The About This Mac item.</summary>
		[Field ("AEAppleMenuItemAboutThisMac")]
		AboutThisMac,

		/// <summary>The App Store item.</summary>
		[Field ("AEAppleMenuItemAppStore")]
		AppStore,

		/// <summary>The Force Quit item.</summary>
		[Field ("AEAppleMenuItemForceQuit")]
		ForceQuit,

		/// <summary>The Location item.</summary>
		[Field ("AEAppleMenuItemLocation")]
		Location,

		/// <summary>The Lock Screen item.</summary>
		[Field ("AEAppleMenuItemLockScreen")]
		LockScreen,

		/// <summary>The Log Out item.</summary>
		[Field ("AEAppleMenuItemLogout")]
		Logout,

		/// <summary>The Recent Items item.</summary>
		[Field ("AEAppleMenuItemRecent")]
		Recent,

		/// <summary>The Restart item.</summary>
		[Field ("AEAppleMenuItemRestart")]
		Restart,

		/// <summary>The Shut Down item.</summary>
		[Field ("AEAppleMenuItemShutDown")]
		ShutDown,

		/// <summary>The Sleep item.</summary>
		[Field ("AEAppleMenuItemSleep")]
		Sleep,

		/// <summary>The System Information item.</summary>
		[Field ("AEAppleMenuItemSystemInformation")]
		SystemInformation,

		/// <summary>The System Settings item.</summary>
		[Field ("AEAppleMenuItemSystemSettings")]
		SystemSettings,
	}

	/// <summary>Enumerates the items of the menu bar.</summary>
	[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
	enum AEMenuBarItem {
		/// <summary>The battery item.</summary>
		[Field ("AEMenuBarItemBattery")]
		Battery,

		/// <summary>The Bluetooth item.</summary>
		[Field ("AEMenuBarItemBluetooth")]
		Bluetooth,

		/// <summary>The clock item.</summary>
		[Field ("AEMenuBarItemClock")]
		Clock,

		/// <summary>The displays item.</summary>
		[Field ("AEMenuBarItemDisplays")]
		Displays,

		/// <summary>The keyboard item.</summary>
		[Field ("AEMenuBarItemKeyboard")]
		Keyboard,

		/// <summary>The volume item.</summary>
		[Field ("AEMenuBarItemVolume")]
		Volume,

		/// <summary>The Wi-Fi item.</summary>
		[Field ("AEMenuBarItemWifi")]
		Wifi,
	}

	[iOS (13, 4)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	interface AEAssessmentConfiguration : NSCopying {

		[Mac (15, 0), iOS (14, 0)]
		[MacCatalyst (18, 0)]
		[Export ("autocorrectMode")]
		AEAutocorrectMode AutocorrectMode { get; set; }

		[Mac (15, 0), iOS (14, 0)]
		[MacCatalyst (18, 0)]
		[Export ("allowsSpellCheck")]
		bool AllowsSpellCheck { get; set; }

		[Mac (15, 0), iOS (14, 0)]
		[MacCatalyst (18, 0)]
		[Export ("allowsPredictiveKeyboard")]
		bool AllowsPredictiveKeyboard { get; set; }

		[Mac (15, 0), iOS (14, 0)]
		[MacCatalyst (18, 0)]
		[Export ("allowsKeyboardShortcuts")]
		bool AllowsKeyboardShortcuts { get; set; }

		[NoMac, iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[Export ("allowsActivityContinuation")]
		bool AllowsActivityContinuation { get; set; }

		[Mac (27, 0), iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[Export ("allowsDictation")]
		bool AllowsDictation { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowsAccessibilityAlternativeInputMethods")]
		bool AllowsAccessibilityAlternativeInputMethods { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowsAccessibilityBackgroundSounds")]
		bool AllowsAccessibilityBackgroundSounds { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowsAccessibilityFullKeyboardAccess")]
		bool AllowsAccessibilityFullKeyboardAccess { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowsAccessibilityHoverText")]
		bool AllowsAccessibilityHoverText { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowsAccessibilityLiveSpeech")]
		bool AllowsAccessibilityLiveSpeech { get; set; }

		[MacCatalyst (27, 0), Mac (27, 0), iOS (27, 0)]
		[Export ("allowsAccessibilitySpokenContent")]
		bool AllowsAccessibilitySpokenContent { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowsAccessibilitySwitchControl")]
		bool AllowsAccessibilitySwitchControl { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowsAccessibilityVoiceControl")]
		bool AllowsAccessibilityVoiceControl { get; set; }

		[MacCatalyst (27, 0), Mac (27, 0), iOS (27, 0)]
		[Export ("allowsAccessibilityVoiceOver")]
		bool AllowsAccessibilityVoiceOver { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowsAccessibilityZoom")]
		bool AllowsAccessibilityZoom { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowsUserScriptExecution")]
		bool AllowsUserScriptExecution { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowsAutoFill")]
		bool AllowsAutoFill { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowsStructuralInput")]
		bool AllowsStructuralInput { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowsForceQuitKeyboardShortcuts")]
		bool AllowsForceQuitKeyboardShortcuts { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[NullAllowed, Export ("allowedDirectoriesAndFiles", ArgumentSemantic.Copy)]
		NSSet<NSUrl> AllowedDirectoriesAndFiles { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowsDock")]
		bool AllowsDock { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowsMenuBar")]
		bool AllowsMenuBar { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[NullAllowed, Export ("allowedAppleMenuItems", ArgumentSemantic.Copy)]
		NSSet<NSString> AllowedAppleMenuItems { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[NullAllowed, Export ("allowedMenuBarItems", ArgumentSemantic.Copy)]
		NSSet<NSString> AllowedMenuBarItems { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowsOnlyParticipantsToRun")]
		bool AllowsOnlyParticipantsToRun { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowsLockdownMode")]
		bool AllowsLockdownMode { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowsPrivateRelay")]
		bool AllowsPrivateRelay { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowsVirtualMachine")]
		bool AllowsVirtualMachine { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("requiresManagedDevice")]
		bool RequiresManagedDevice { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("requiresReleaseOS")]
		bool RequiresReleaseOS { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("requiresSIP")]
		bool RequiresSip { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("requiresSingleUser")]
		bool RequiresSingleUser { get; set; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("requiresUserAccountType")]
		AEUserAccountType RequiresUserAccountType { get; set; }

		[NoiOS, MacCatalyst (26, 1), Mac (26, 1)]
		[Export ("allowsAccessibilityKeyboard")]
		bool AllowsAccessibilityKeyboard { get; set; }

		[MacCatalyst (26, 1), Mac (26, 1), iOS (26, 1)]
		[Export ("allowsAccessibilityLiveCaptions")]
		bool AllowsAccessibilityLiveCaptions { get; set; }

		[MacCatalyst (26, 1), Mac (26, 1), iOS (26, 1)]
		[Export ("allowsAccessibilityReader")]
		bool AllowsAccessibilityReader { get; set; }

		[NoMac, iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[Deprecated (PlatformName.iOS, 27, 0, message: "Use 'AllowsAccessibilitySpokenContent' instead.")]
		[Deprecated (PlatformName.MacCatalyst, 27, 0, message: "Use 'AllowsAccessibilitySpokenContent' instead.")]
		[Export ("allowsAccessibilitySpeech")]
		bool AllowsAccessibilitySpeech { get; set; }

		[NoMac, iOS (26, 0)]
		[NoMacCatalyst]
		[Export ("allowsAccessibilityTypingFeedback")]
		bool AllowsAccessibilityTypingFeedback { get; set; }

		[NoMac, iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[Export ("allowsPasswordAutoFill")]
		bool AllowsPasswordAutoFill { get; set; }

		[NoMac, iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[Export ("allowsContinuousPathKeyboard")]
		bool AllowsContinuousPathKeyboard { get; set; }

		[iOS (17, 5), MacCatalyst (15, 0)]
		[Export ("configurationsByApplication", ArgumentSemantic.Copy)]
		NSDictionary<AEAssessmentApplication, AEAssessmentParticipantConfiguration> ConfigurationsByApplication { get; }

		[iOS (17, 5), MacCatalyst (15, 0)]
		[Export ("mainParticipantConfiguration", ArgumentSemantic.Strong)]
		AEAssessmentParticipantConfiguration MainParticipantConfiguration { get; }

		[iOS (17, 5), MacCatalyst (15, 0)]
		[Export ("removeApplication:")]
		void Remove (AEAssessmentApplication application);

		[iOS (17, 5), MacCatalyst (15, 0)]
		[Export ("setConfiguration:forApplication:")]
		void SetConfiguration (AEAssessmentParticipantConfiguration configuration, AEAssessmentApplication application);

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("configurationsByBinaryExecutable", ArgumentSemantic.Copy)]
		NSDictionary<AEAssessmentBinaryExecutable, AEAssessmentBinaryExecutableConfiguration> ConfigurationsByBinaryExecutable { get; }

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("removeBinaryExecutable:")]
		void Remove (AEAssessmentBinaryExecutable binaryExecutable);

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("setConfiguration:forBinaryExecutable:")]
		void SetConfiguration (AEAssessmentBinaryExecutableConfiguration configuration, AEAssessmentBinaryExecutable binaryExecutable);

		[NoiOS, MacCatalyst (26, 1), Mac (26, 1)]
		[Export ("allowsScreenshots")]
		bool AllowsScreenshots { get; set; }

		/// <summary>Gets or sets a value that determines whether the emoji keyboard is allowed during an assessment session.</summary>
		[MacCatalyst (27, 0), Mac (27, 0), iOS (26, 4)]
		[Export ("allowsEmojiKeyboard")]
		bool AllowsEmojiKeyboard { get; set; }
	}

	[iOS (13, 4)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface AEAssessmentSession {

		[MacCatalyst (17, 5), Mac (14, 5), iOS (17, 5)]
		[Static]
		[Export ("supportsMultipleParticipants")]
		bool SupportsMultipleParticipants { get; }

		[MacCatalyst (17, 5), Mac (14, 5), iOS (17, 5)]
		[Static]
		[Export ("supportsConfigurationUpdates")]
		bool SupportsConfigurationUpdates { get; }

		[Wrap ("WeakDelegate")]
		[NullAllowed]
		IAEAssessmentSessionDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		[Export ("active")]
		bool Active { [Bind ("isActive")] get; }

		[Export ("initWithConfiguration:")]
		NativeHandle Constructor (AEAssessmentConfiguration configuration);

		[iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("configuration", ArgumentSemantic.Copy)]
		AEAssessmentConfiguration Configuration { get; }

		[iOS (17, 5), MacCatalyst (15, 0)]
		[Export ("updateToConfiguration:")]
		void Update (AEAssessmentConfiguration configuration);

		[Export ("begin")]
		void Begin ();

		[Export ("end")]
		void End ();
	}

	interface IAEAssessmentSessionDelegate { }

	[iOS (13, 4)]
	[MacCatalyst (14, 0)]
	[Protocol, Model]
	[BaseType (typeof (NSObject))]
	interface AEAssessmentSessionDelegate {

		[Export ("assessmentSessionDidBegin:")]
		void DidBegin (AEAssessmentSession session);

		[Export ("assessmentSession:failedToBeginWithError:")]
		void FailedToBegin (AEAssessmentSession session, NSError error);

		[Export ("assessmentSession:wasInterruptedWithError:")]
		void WasInterrupted (AEAssessmentSession session, NSError error);

		[Export ("assessmentSessionDidEnd:")]
		void DidEnd (AEAssessmentSession session);

		[iOS (17, 5), MacCatalyst (15, 0)]
		[Export ("assessmentSessionDidUpdate:")]
		void DidUpdate (AEAssessmentSession session);

		[iOS (17, 5), MacCatalyst (15, 0)]
		[Export ("assessmentSession:failedToUpdateToConfiguration:error:")]
		void FailedToUpdate (AEAssessmentSession session, AEAssessmentConfiguration configuration, NSError error);
	}

	[iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject))]
#if XAMCORE_5_0
	[DisableDefaultCtor]
#endif
	interface AEAssessmentApplication : NSCopying {
		[iOS (17, 5)]
		[MacCatalyst (15, 0)]
		[Export ("initWithBundleIdentifier:")]
		NativeHandle Constructor (string bundleIdentifier);

		[iOS (27, 0)]
		[NoMacCatalyst] // header says it's available in Mac Catalyst, Apple's documentation + xtro says it's not, so don't add it for now.
		[Export ("initWithBundleIdentifier:teamIdentifier:")]
		NativeHandle Constructor (string bundleIdentifier, [NullAllowed] string TeamIdentifier);

		[Export ("bundleIdentifier")]
		string BundleIdentifier { get; }

		[iOS (27, 0)]
		[NullAllowed, Export ("teamIdentifier")]
		string TeamIdentifier { get; }

		[Export ("requiresSignatureValidation")]
		bool RequiresSignatureValidation { get; set; }
	}

	[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface AEAssessmentBinaryExecutable : NSCopying {
		[Export ("initWithBinaryExecutableURL:")]
		NativeHandle Constructor (NSUrl binaryExecutableUrl);

		[Export ("initWithBinaryExecutableURL:teamIdentifier:")]
		NativeHandle Constructor (NSUrl binaryExecutableUrl, [NullAllowed] string teamIdentifier);

		[Export ("binaryExecutableURL", ArgumentSemantic.Copy)]
		NSUrl BinaryExecutableUrl { get; }

		[NullAllowed, Export ("teamIdentifier")]
		string TeamIdentifier { get; }

		[Export ("requiresSignatureValidation")]
		bool RequiresSignatureValidation { get; set; }
	}

	[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
	[BaseType (typeof (NSObject))]
	interface AEAssessmentBinaryExecutableConfiguration : NSCopying {
		[Export ("allowsNetworkAccess")]
		bool AllowsNetworkAccess { get; set; }

		[Export ("required")]
		bool Required {
			[Bind ("isRequired")]
			get;
			set;
		}
	}

	[iOS (17, 5), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject))]
	interface AEAssessmentParticipantConfiguration : NSCopying {
		[Export ("allowsNetworkAccess")]
		bool AllowsNetworkAccess { get; set; }

		[Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Export ("configurationInfo", ArgumentSemantic.Copy)]
		NSDictionary<NSString, NSObject> ConfigurationInfo { get; set; }

		[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0)]
		[Export ("required")]
		bool Required {
			[Bind ("isRequired")]
			get;
			set;
		}

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowedMenuItemsForLanguageIdentifier:")]
		[return: NullAllowed]
		NSSet<NSString> GetAllowedMenuItems (string languageIdentifier);

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("setAllowedMenuItems:forLanguageIdentifier:")]
		void SetAllowedMenuItems ([NullAllowed] NSSet<NSString> menuItems, string languageIdentifier);

		[NoiOS, MacCatalyst (27, 0), Mac (27, 0)]
		[Export ("allowedMenuItemLanguageIdentifiers", ArgumentSemantic.Copy)]
		NSSet<NSString> AllowedMenuItemLanguageIdentifiers { get; }
	}
}
