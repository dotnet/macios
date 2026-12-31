// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.
//
// iobluetoothui.cs: Bindings for the IOBluetoothUI framework (macOS only).
//
// APIs that were deprecated in macOS 10.9 or earlier (including all the
// *Ref-based accessors) are not bound.

using AppKit;
using Foundation;
using IOBluetooth;
using ObjCRuntime;

namespace IOBluetoothUI {

	[NoMacCatalyst]
	[BaseType (typeof (NSWindowController))]
	[DisableDefaultCtor]
	interface IOBluetoothDeviceSelectorController {
		[Static]
		[NullAllowed, Export ("deviceSelector")]
		IOBluetoothDeviceSelectorController DeviceSelector { get; }

		[Export ("runModal")]
		int RunModal ();

		[Export ("beginSheetModalForWindow:modalDelegate:didEndSelector:contextInfo:")]
		int BeginSheetModal (NSWindow sheetWindow, [NullAllowed] NSObject modalDelegate, [NullAllowed] Selector didEndSelector, IntPtr contextInfo);

		[NullAllowed, Export ("getResults")]
		IOBluetoothDevice [] Results { get; }

		[Export ("getOptions")]
		IOBluetoothServiceBrowserControllerOptions Options { get; [Bind ("setOptions:")] set; }

		// const IOBluetoothDeviceSearchAttributes *
		[Internal]
		[Export ("setSearchAttributes:")]
		void _SetSearchAttributes (IntPtr searchAttributes);

		// const IOBluetoothDeviceSearchAttributes *
		[Internal]
		[Export ("getSearchAttributes")]
		IntPtr _GetSearchAttributes ();

		[Export ("addAllowedUUID:")]
		void AddAllowedUuid (IOBluetoothSdpUuid allowedUuid);

		[Export ("addAllowedUUIDArray:")]
		void AddAllowedUuids (IOBluetoothSdpUuid [] allowedUuids);

		[Export ("clearAllowedUUIDs")]
		void ClearAllowedUuids ();

		[NullAllowed, Export ("getTitle")]
		string Title { get; [Bind ("setTitle:")] set; }

		[NullAllowed, Export ("getHeader")]
		string Header { get; [Bind ("setHeader:")] set; }

		[NullAllowed, Export ("getDescriptionText")]
		string DescriptionText { get; [Bind ("setDescriptionText:")] set; }

		[NullAllowed, Export ("getPrompt")]
		string Prompt { get; [Bind ("setPrompt:")] set; }

		[NullAllowed, Export ("getCancel")]
		string Cancel { get; [Bind ("setCancel:")] set; }
	}

	[NoMacCatalyst]
	[BaseType (typeof (NSWindowController))]
	[DisableDefaultCtor]
	interface IOBluetoothObjectPushUIController {
		[Export ("initObjectPushWithBluetoothDevice:withFiles:delegate:")]
		NativeHandle Constructor (IOBluetoothDevice device, string [] files, NSObject delegateObject);

		[Export ("runModal")]
		void RunModal ();

		[Export ("runPanel")]
		void RunPanel ();

		[Export ("beginSheetModalForWindow:modalDelegate:didEndSelector:contextInfo:")]
		int BeginSheetModal (NSWindow sheetWindow, [NullAllowed] NSObject modalDelegate, [NullAllowed] Selector didEndSelector, IntPtr contextInfo);

		[Export ("stop")]
		void Stop ();

		[NullAllowed, Export ("getTitle")]
		string Title { get; [Bind ("setTitle:")] set; }

		[Export ("setIconImage:")]
		void SetIconImage (NSImage image);

		[NullAllowed, Export ("getDevice")]
		IOBluetoothDevice Device { get; }

		[Export ("isTransferInProgress")]
		bool IsTransferInProgress { get; }
	}

	[NoMacCatalyst]
	[BaseType (typeof (NSWindowController))]
	[DisableDefaultCtor]
	interface IOBluetoothPairingController {
		[Static]
		[NullAllowed, Export ("pairingController")]
		IOBluetoothPairingController PairingController { get; }

		[Export ("runModal")]
		int RunModal ();

		[NullAllowed, Export ("getResults")]
		IOBluetoothDevice [] Results { get; }

		[Export ("getOptions")]
		IOBluetoothServiceBrowserControllerOptions Options { get; [Bind ("setOptions:")] set; }

		// const IOBluetoothDeviceSearchAttributes *
		[Internal]
		[Export ("setSearchAttributes:")]
		void _SetSearchAttributes (IntPtr searchAttributes);

		// const IOBluetoothDeviceSearchAttributes *
		[Internal]
		[Export ("getSearchAttributes")]
		IntPtr _GetSearchAttributes ();

		[Export ("addAllowedUUID:")]
		void AddAllowedUuid (IOBluetoothSdpUuid allowedUuid);

		[Export ("addAllowedUUIDArray:")]
		void AddAllowedUuids (IOBluetoothSdpUuid [] allowedUuids);

		[Export ("clearAllowedUUIDs")]
		void ClearAllowedUuids ();

		[NullAllowed, Export ("getTitle")]
		string Title { get; [Bind ("setTitle:")] set; }

		[NullAllowed, Export ("getDescriptionText")]
		string DescriptionText { get; [Bind ("setDescriptionText:")] set; }

		[NullAllowed, Export ("getPrompt")]
		string Prompt { get; [Bind ("setPrompt:")] set; }
	}

	[NoMacCatalyst]
	[BaseType (typeof (NSWindowController))]
	[DisableDefaultCtor]
	interface IOBluetoothServiceBrowserController {
		[Static]
		[Export ("serviceBrowserController:")]
		[return: NullAllowed]
		IOBluetoothServiceBrowserController Create (IOBluetoothServiceBrowserControllerOptions options);

		[Export ("runModal")]
		int RunModal ();

		[Export ("beginSheetModalForWindow:modalDelegate:didEndSelector:contextInfo:")]
		int BeginSheetModal (NSWindow sheetWindow, [NullAllowed] NSObject modalDelegate, [NullAllowed] Selector didEndSelector, IntPtr contextInfo);

		[NullAllowed, Export ("getResults")]
		IOBluetoothSdpServiceRecord [] Results { get; }

		[Export ("getOptions")]
		IOBluetoothServiceBrowserControllerOptions Options { get; [Bind ("setOptions:")] set; }

		// const IOBluetoothDeviceSearchAttributes *
		[Internal]
		[Export ("setSearchAttributes:")]
		void _SetSearchAttributes (IntPtr searchAttributes);

		// const IOBluetoothDeviceSearchAttributes *
		[Internal]
		[Export ("getSearchAttributes")]
		IntPtr _GetSearchAttributes ();

		[Export ("addAllowedUUID:")]
		void AddAllowedUuid (IOBluetoothSdpUuid allowedUuid);

		[Export ("addAllowedUUIDArray:")]
		void AddAllowedUuids (IOBluetoothSdpUuid [] allowedUuids);

		[Export ("clearAllowedUUIDs")]
		void ClearAllowedUuids ();

		[NullAllowed, Export ("getTitle")]
		string Title { get; [Bind ("setTitle:")] set; }

		[NullAllowed, Export ("getDescriptionText")]
		string DescriptionText { get; [Bind ("setDescriptionText:")] set; }

		[NullAllowed, Export ("getPrompt")]
		string Prompt { get; [Bind ("setPrompt:")] set; }
	}

	[NoMacCatalyst]
	[BaseType (typeof (NSView))]
	interface IOBluetoothPasskeyDisplay {
		[Export ("usePasskeyNotificaitons")]
		bool UsePasskeyNotifications { get; set; }

		[Export ("isIncomingRequest")]
		bool IsIncomingRequest { get; set; }

		[NullAllowed, Export ("passkey", ArgumentSemantic.Copy)]
		string Passkey { get; set; }

		[NullAllowed, Export ("returnImage", ArgumentSemantic.Retain)]
		NSImage ReturnImage { get; set; }

		[NullAllowed, Export ("returnHighlightImage", ArgumentSemantic.Retain)]
		NSImage ReturnHighlightImage { get; set; }

		[NullAllowed, Export ("centeredView", ArgumentSemantic.Assign)]
		NSView CenteredView { get; set; }

		[NullAllowed, Export ("backgroundImageConstraint", ArgumentSemantic.Assign)]
		NSLayoutConstraint BackgroundImageConstraint { get; set; }

		[Static]
		[Export ("sharedDisplayView")]
		IOBluetoothPasskeyDisplay SharedDisplayView { get; }

		[Export ("setPasskey:forDevice:usingSSP:")]
		void SetPasskey (string passkey, IOBluetoothDevice device, bool isSsp);

		[Export ("advancePasskeyIndicator")]
		void AdvancePasskeyIndicator ();

		[Export ("retreatPasskeyIndicator")]
		void RetreatPasskeyIndicator ();

		[Export ("resetPasskeyIndicator")]
		void ResetPasskeyIndicator ();
	}

	[NoMacCatalyst]
	[BaseType (typeof (NSTextFieldCell))]
	interface IOBluetoothAccessibilityIgnoredTextFieldCell {
	}

	[NoMacCatalyst]
	[BaseType (typeof (NSImageCell))]
	interface IOBluetoothAccessibilityIgnoredImageCell {
	}
}
