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

	/// <summary>A window controller that shows a panel for selecting a Bluetooth device.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (NSWindowController))]
	[DisableDefaultCtor]
	interface IOBluetoothDeviceSelectorController {
		/// <summary>Gets a new device selector controller.</summary>
		/// <value>A new controller, or <see langword="null" /> if it could not be created.</value>
		[Static]
		[NullAllowed, Export ("deviceSelector")]
		IOBluetoothDeviceSelectorController DeviceSelector { get; }

		/// <summary>Shows the device selector panel as a modal dialog and waits until it is dismissed.</summary>
		/// <returns>-1000 (kIOBluetoothUISuccess) if the user selected a device, or -1001 (kIOBluetoothUIUserCanceledErr) if the user canceled.</returns>
		[Export ("runModal")]
		int RunModal ();

		/// <summary>Shows the device selector panel as a sheet on the specified window.</summary>
		/// <param name="sheetWindow">The window to attach the sheet to.</param>
		/// <param name="modalDelegate">The object that receives the callback when the sheet ends, or <see langword="null" />.</param>
		/// <param name="didEndSelector">The selector to call on <paramref name="modalDelegate" /> when the sheet ends, or <see langword="null" />.</param>
		/// <param name="contextInfo">A pointer-sized value that is passed to <paramref name="didEndSelector" />.</param>
		/// <returns>0 (kIOReturnSuccess) if the sheet was shown; otherwise an IOReturn error code.</returns>
		[Export ("beginSheetModalForWindow:modalDelegate:didEndSelector:contextInfo:")]
		int BeginSheetModal (NSWindow sheetWindow, [NullAllowed] NSObject modalDelegate, [NullAllowed] Selector didEndSelector, IntPtr contextInfo);

		/// <summary>Gets the devices the user selected.</summary>
		/// <value>The selected devices, or <see langword="null" /> if no device was selected.</value>
		[NullAllowed, Export ("getResults")]
		IOBluetoothDevice [] Results { get; }

		/// <summary>Gets or sets the options that control the panel.</summary>
		/// <value>The options for the panel.</value>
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

		/// <summary>Adds a service UUID to the list of services a device must support to be shown.</summary>
		/// <param name="allowedUuid">The service UUID to allow.</param>
		[Export ("addAllowedUUID:")]
		void AddAllowedUuid (IOBluetoothSdpUuid allowedUuid);

		/// <summary>Adds several service UUIDs to the list of services a device must support to be shown.</summary>
		/// <param name="allowedUuids">The service UUIDs to allow.</param>
		[Export ("addAllowedUUIDArray:")]
		void AddAllowedUuids (IOBluetoothSdpUuid [] allowedUuids);

		/// <summary>Removes all service UUIDs from the list of allowed services.</summary>
		[Export ("clearAllowedUUIDs")]
		void ClearAllowedUuids ();

		/// <summary>Gets or sets the title of the panel.</summary>
		/// <value>The title of the panel, or <see langword="null" /> to use the default title.</value>
		[NullAllowed, Export ("getTitle")]
		string Title { get; [Bind ("setTitle:")] set; }

		/// <summary>Gets or sets the header text of the panel.</summary>
		/// <value>The header text, or <see langword="null" /> to use the default text.</value>
		[NullAllowed, Export ("getHeader")]
		string Header { get; [Bind ("setHeader:")] set; }

		/// <summary>Gets or sets the descriptive text shown in the panel.</summary>
		/// <value>The descriptive text, or <see langword="null" /> to use the default text.</value>
		[NullAllowed, Export ("getDescriptionText")]
		string DescriptionText { get; [Bind ("setDescriptionText:")] set; }

		/// <summary>Gets or sets the prompt text of the panel's default button.</summary>
		/// <value>The prompt text, or <see langword="null" /> to use the default text.</value>
		[NullAllowed, Export ("getPrompt")]
		string Prompt { get; [Bind ("setPrompt:")] set; }

		/// <summary>Gets or sets the text of the panel's cancel button.</summary>
		/// <value>The cancel button text, or <see langword="null" /> to use the default text.</value>
		[NullAllowed, Export ("getCancel")]
		string Cancel { get; [Bind ("setCancel:")] set; }
	}

	/// <summary>A window controller that shows a panel for sending files to a Bluetooth device.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (NSWindowController))]
	[DisableDefaultCtor]
	interface IOBluetoothObjectPushUIController {
		/// <summary>Creates a controller that sends files to a Bluetooth device.</summary>
		/// <param name="device">The device to send the files to.</param>
		/// <param name="files">The paths of the files to send.</param>
		/// <param name="delegateObject">The delegate object that receives notifications about the transfer.</param>
		[Export ("initObjectPushWithBluetoothDevice:withFiles:delegate:")]
		NativeHandle Constructor (IOBluetoothDevice device, string [] files, NSObject delegateObject);

		/// <summary>Shows the panel as a modal dialog and waits until it is dismissed.</summary>
		[Export ("runModal")]
		void RunModal ();

		/// <summary>Shows the panel as a non-modal window.</summary>
		[Export ("runPanel")]
		void RunPanel ();

		/// <summary>Shows the panel as a sheet on the specified window.</summary>
		/// <param name="sheetWindow">The window to attach the sheet to.</param>
		/// <param name="modalDelegate">The object that receives the callback when the sheet ends, or <see langword="null" />.</param>
		/// <param name="didEndSelector">The selector to call on <paramref name="modalDelegate" /> when the sheet ends, or <see langword="null" />.</param>
		/// <param name="contextInfo">A pointer-sized value that is passed to <paramref name="didEndSelector" />.</param>
		/// <returns>0 (kIOReturnSuccess) if the sheet was shown; otherwise an IOReturn error code.</returns>
		[Export ("beginSheetModalForWindow:modalDelegate:didEndSelector:contextInfo:")]
		int BeginSheetModal (NSWindow sheetWindow, [NullAllowed] NSObject modalDelegate, [NullAllowed] Selector didEndSelector, IntPtr contextInfo);

		/// <summary>Stops the transfer and closes the panel.</summary>
		[Export ("stop")]
		void Stop ();

		/// <summary>Gets or sets the title of the panel.</summary>
		/// <value>The title of the panel, or <see langword="null" /> to use the default title.</value>
		[NullAllowed, Export ("getTitle")]
		string Title { get; [Bind ("setTitle:")] set; }

		/// <summary>Sets the icon shown in the panel.</summary>
		/// <param name="image">The icon image.</param>
		[Export ("setIconImage:")]
		void SetIconImage (NSImage image);

		/// <summary>Gets the device the files are sent to.</summary>
		/// <value>The target device, or <see langword="null" /> if there is none.</value>
		[NullAllowed, Export ("getDevice")]
		IOBluetoothDevice Device { get; }

		/// <summary>Gets a value that indicates whether a transfer is in progress.</summary>
		/// <value><see langword="true" /> if a transfer is in progress; otherwise, <see langword="false" />.</value>
		[Export ("isTransferInProgress")]
		bool IsTransferInProgress { get; }
	}

	/// <summary>A window controller that shows a panel for pairing with a Bluetooth device.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (NSWindowController))]
	[DisableDefaultCtor]
	interface IOBluetoothPairingController {
		/// <summary>Gets a new pairing controller.</summary>
		/// <value>A new controller, or <see langword="null" /> if it could not be created.</value>
		[Static]
		[NullAllowed, Export ("pairingController")]
		IOBluetoothPairingController PairingController { get; }

		/// <summary>Shows the pairing panel as a modal dialog and waits until it is dismissed.</summary>
		/// <returns>-1000 (kIOBluetoothUISuccess) if the user selected a device to pair with, or -1001 (kIOBluetoothUIUserCanceledErr) if the user canceled.</returns>
		[Export ("runModal")]
		int RunModal ();

		/// <summary>Gets the devices the user selected.</summary>
		/// <value>The selected devices, or <see langword="null" /> if no device was selected.</value>
		[NullAllowed, Export ("getResults")]
		IOBluetoothDevice [] Results { get; }

		/// <summary>Gets or sets the options that control the panel.</summary>
		/// <value>The options for the panel.</value>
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

		/// <summary>Adds a service UUID to the list of services a device must support to be shown.</summary>
		/// <param name="allowedUuid">The service UUID to allow.</param>
		[Export ("addAllowedUUID:")]
		void AddAllowedUuid (IOBluetoothSdpUuid allowedUuid);

		/// <summary>Adds several service UUIDs to the list of services a device must support to be shown.</summary>
		/// <param name="allowedUuids">The service UUIDs to allow.</param>
		[Export ("addAllowedUUIDArray:")]
		void AddAllowedUuids (IOBluetoothSdpUuid [] allowedUuids);

		/// <summary>Removes all service UUIDs from the list of allowed services.</summary>
		[Export ("clearAllowedUUIDs")]
		void ClearAllowedUuids ();

		/// <summary>Gets or sets the title of the panel.</summary>
		/// <value>The title of the panel, or <see langword="null" /> to use the default title.</value>
		[NullAllowed, Export ("getTitle")]
		string Title { get; [Bind ("setTitle:")] set; }

		/// <summary>Gets or sets the descriptive text shown in the panel.</summary>
		/// <value>The descriptive text, or <see langword="null" /> to use the default text.</value>
		[NullAllowed, Export ("getDescriptionText")]
		string DescriptionText { get; [Bind ("setDescriptionText:")] set; }

		/// <summary>Gets or sets the prompt text of the panel's default button.</summary>
		/// <value>The prompt text, or <see langword="null" /> to use the default text.</value>
		[NullAllowed, Export ("getPrompt")]
		string Prompt { get; [Bind ("setPrompt:")] set; }
	}

	/// <summary>A window controller that shows a panel for browsing the services of Bluetooth devices.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (NSWindowController))]
	[DisableDefaultCtor]
	interface IOBluetoothServiceBrowserController {
		/// <summary>Creates a new service browser controller.</summary>
		/// <param name="options">The options that control the panel.</param>
		/// <returns>A new controller, or <see langword="null" /> if it could not be created.</returns>
		[Static]
		[Export ("serviceBrowserController:")]
		[return: NullAllowed]
		IOBluetoothServiceBrowserController Create (IOBluetoothServiceBrowserControllerOptions options);

		/// <summary>Shows the service browser panel as a modal dialog and waits until it is dismissed.</summary>
		/// <returns>-1000 (kIOBluetoothUISuccess) if the user selected a service, or -1001 (kIOBluetoothUIUserCanceledErr) if the user canceled.</returns>
		[Export ("runModal")]
		int RunModal ();

		/// <summary>Shows the service browser panel as a sheet on the specified window.</summary>
		/// <param name="sheetWindow">The window to attach the sheet to.</param>
		/// <param name="modalDelegate">The object that receives the callback when the sheet ends, or <see langword="null" />.</param>
		/// <param name="didEndSelector">The selector to call on <paramref name="modalDelegate" /> when the sheet ends, or <see langword="null" />.</param>
		/// <param name="contextInfo">A pointer-sized value that is passed to <paramref name="didEndSelector" />.</param>
		/// <returns>0 (kIOReturnSuccess) if the sheet was shown; otherwise an IOReturn error code.</returns>
		[Export ("beginSheetModalForWindow:modalDelegate:didEndSelector:contextInfo:")]
		int BeginSheetModal (NSWindow sheetWindow, [NullAllowed] NSObject modalDelegate, [NullAllowed] Selector didEndSelector, IntPtr contextInfo);

		/// <summary>Gets the services the user selected.</summary>
		/// <value>The selected service records, or <see langword="null" /> if no service was selected.</value>
		[NullAllowed, Export ("getResults")]
		IOBluetoothSdpServiceRecord [] Results { get; }

		/// <summary>Gets or sets the options that control the panel.</summary>
		/// <value>The options for the panel.</value>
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

		/// <summary>Adds a service UUID to the list of services that are shown.</summary>
		/// <param name="allowedUuid">The service UUID to allow.</param>
		[Export ("addAllowedUUID:")]
		void AddAllowedUuid (IOBluetoothSdpUuid allowedUuid);

		/// <summary>Adds several service UUIDs to the list of services that are shown.</summary>
		/// <param name="allowedUuids">The service UUIDs to allow.</param>
		[Export ("addAllowedUUIDArray:")]
		void AddAllowedUuids (IOBluetoothSdpUuid [] allowedUuids);

		/// <summary>Removes all service UUIDs from the list of allowed services.</summary>
		[Export ("clearAllowedUUIDs")]
		void ClearAllowedUuids ();

		/// <summary>Gets or sets the title of the panel.</summary>
		/// <value>The title of the panel, or <see langword="null" /> to use the default title.</value>
		[NullAllowed, Export ("getTitle")]
		string Title { get; [Bind ("setTitle:")] set; }

		/// <summary>Gets or sets the descriptive text shown in the panel.</summary>
		/// <value>The descriptive text, or <see langword="null" /> to use the default text.</value>
		[NullAllowed, Export ("getDescriptionText")]
		string DescriptionText { get; [Bind ("setDescriptionText:")] set; }

		/// <summary>Gets or sets the prompt text of the panel's default button.</summary>
		/// <value>The prompt text, or <see langword="null" /> to use the default text.</value>
		[NullAllowed, Export ("getPrompt")]
		string Prompt { get; [Bind ("setPrompt:")] set; }
	}

	/// <summary>A view that displays a Bluetooth passkey during pairing.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (NSView))]
	interface IOBluetoothPasskeyDisplay {
		/// <summary>Gets or sets a value that indicates whether passkey notifications are used.</summary>
		/// <value><see langword="true" /> if passkey notifications are used; otherwise, <see langword="false" />.</value>
		[Export ("usePasskeyNotificaitons")]
		bool UsePasskeyNotifications { get; set; }

		/// <summary>Gets or sets a value that indicates whether the pairing request came from the remote device.</summary>
		/// <value><see langword="true" /> if the request is incoming; otherwise, <see langword="false" />.</value>
		[Export ("isIncomingRequest")]
		bool IsIncomingRequest { get; set; }

		/// <summary>Gets or sets the passkey that is displayed.</summary>
		/// <value>The passkey, or <see langword="null" /> if there is none.</value>
		[NullAllowed, Export ("passkey", ArgumentSemantic.Copy)]
		string Passkey { get; set; }

		/// <summary>Gets or sets the image of the return key.</summary>
		/// <value>The image, or <see langword="null" /> to use the default image.</value>
		[NullAllowed, Export ("returnImage", ArgumentSemantic.Retain)]
		NSImage ReturnImage { get; set; }

		/// <summary>Gets or sets the image of the return key when it is highlighted.</summary>
		/// <value>The image, or <see langword="null" /> to use the default image.</value>
		[NullAllowed, Export ("returnHighlightImage", ArgumentSemantic.Retain)]
		NSImage ReturnHighlightImage { get; set; }

		/// <summary>Gets or sets the view that is centered in the display.</summary>
		/// <value>The centered view, or <see langword="null" /> if there is none.</value>
		[NullAllowed, Export ("centeredView", ArgumentSemantic.Assign)]
		NSView CenteredView { get; set; }

		/// <summary>Gets or sets the layout constraint of the background image.</summary>
		/// <value>The layout constraint, or <see langword="null" /> if there is none.</value>
		[NullAllowed, Export ("backgroundImageConstraint", ArgumentSemantic.Assign)]
		NSLayoutConstraint BackgroundImageConstraint { get; set; }

		/// <summary>Gets the shared passkey display view.</summary>
		/// <value>The shared passkey display view.</value>
		[Static]
		[Export ("sharedDisplayView")]
		IOBluetoothPasskeyDisplay SharedDisplayView { get; }

		/// <summary>Sets the passkey to display for a device.</summary>
		/// <param name="passkey">The passkey to display.</param>
		/// <param name="device">The device that is being paired.</param>
		/// <param name="isSsp">Whether the pairing uses Secure Simple Pairing.</param>
		[Export ("setPasskey:forDevice:usingSSP:")]
		void SetPasskey (string passkey, IOBluetoothDevice device, bool isSsp);

		/// <summary>Moves the passkey indicator forward by one position.</summary>
		[Export ("advancePasskeyIndicator")]
		void AdvancePasskeyIndicator ();

		/// <summary>Moves the passkey indicator back by one position.</summary>
		[Export ("retreatPasskeyIndicator")]
		void RetreatPasskeyIndicator ();

		/// <summary>Resets the passkey indicator to its initial position.</summary>
		[Export ("resetPasskeyIndicator")]
		void ResetPasskeyIndicator ();
	}

	/// <summary>A text field cell that is ignored by accessibility technologies.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (NSTextFieldCell))]
	interface IOBluetoothAccessibilityIgnoredTextFieldCell {
	}

	/// <summary>An image cell that is ignored by accessibility technologies.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (NSImageCell))]
	interface IOBluetoothAccessibilityIgnoredImageCell {
	}
}
