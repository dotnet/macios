//
// Enums.cs
//
// Authors:
//   Israel Soto (issoto@microsoft.com)
//   Rolf Bjarne Kvinge (rolf@xamarin.com)
//
// Copyright 2022, 2024 Microsoft Corporation.
//

namespace DeviceDiscoveryExtension {

	/// <summary>Enumerates the protocols a device supports.</summary>
	[Mac (15, 0), iOS (16, 0), MacCatalyst (18, 0), NoTV]
	[Native]
	public enum DDDeviceProtocol : long {
		/// <summary>An invalid protocol.</summary>
		Invalid = 0,
		/// <summary>The DIAL protocol.</summary>
		Dial = 1,
	}

	/// <summary>Enumerates the categories of a device.</summary>
	[Mac (15, 0), iOS (16, 0), MacCatalyst (18, 0), NoTV]
	[Native]
	public enum DDDeviceCategory : long {
		/// <summary>A hi-fi speaker.</summary>
		HiFiSpeaker = 0,
		/// <summary>Multiple hi-fi speakers.</summary>
		HiFiSpeakerMultiple = 1,
		/// <summary>A TV with a media box.</summary>
		TvWithMediaBox = 2,
		/// <summary>A TV.</summary>
		Tv = 3,
		/// <summary>A laptop computer.</summary>
		LaptopComputer = 4,
		/// <summary>A desktop computer.</summary>
		DesktopComputer = 5,
		/// <summary>A device set up with AccessorySetupKit.</summary>
		[iOS (18, 0)]
		AccessorySetup = 6,
	}

	/// <summary>Enumerates the states of a device.</summary>
	[Mac (15, 0), iOS (16, 0), MacCatalyst (18, 0), NoTV]
	[Native]
	public enum DDDeviceState : long {
		/// <summary>The device is in an invalid or unapproved state.</summary>
		Invalid = 0,
		/// <summary>The user selected the device.</summary>
		Activating = 10,
		/// <summary>The device is authorized and connected.</summary>
		Activated = 20,
		/// <summary>The user authorized the device.</summary>
		Authorized = 25,
		/// <summary>The device is being invalidated.</summary>
		Invalidating = 30,
	}

	/// <summary>Enumerates the media playback states of a device.</summary>
	[Mac (15, 0), iOS (16, 0), MacCatalyst (18, 0), NoTV]
	[Native]
	public enum DDDeviceMediaPlaybackState : long {
		/// <summary>The device isn't playing any media content.</summary>
		NoContent = 0,
		/// <summary>Playback of media content is paused.</summary>
		Paused = 1,
		/// <summary>Media content is playing.</summary>
		Playing = 2,
	}

	/// <summary>Enumerates the error codes of the device discovery extension.</summary>
	[Mac (15, 0), iOS (16, 0), MacCatalyst (18, 0), NoTV]
	[ErrorDomain ("DDErrorDomain")]
	[Native]
	public enum DDErrorCode : long {
		/// <summary>The operation succeeded.</summary>
		Success = 0,
		/// <summary>An unknown failure occurred.</summary>
		Unknown = 350000,
		/// <summary>A parameter is invalid.</summary>
		BadParameter = 350001,
		/// <summary>A value or operation isn't supported.</summary>
		Unsupported = 350002,
		/// <summary>The session or operation timed out.</summary>
		Timeout = 350003,
		/// <summary>An internal problem occurred.</summary>
		Internal = 350004,
		/// <summary>A required entitlement is missing.</summary>
		MissingEntitlement = 350005,
		/// <summary>The app doesn't have permission to perform the operation.</summary>
		Permission = 350006,
		// Next, // don't bind 'Next', it's not static and we'd have to break compat if it were ever to change
	}

	/// <summary>Enumerates the types of device discovery events.</summary>
	[Mac (15, 0), iOS (16, 0), MacCatalyst (18, 0), NoTV]
	[Native]
	public enum DDEventType : long {
		/// <summary>An unknown event.</summary>
		Unknown = 0,
		/// <summary>A device was found.</summary>
		DeviceFound = 40,
		/// <summary>A device was lost.</summary>
		DeviceLost = 41,
		/// <summary>A device changed.</summary>
		DeviceChanged = 42,
	}

	/// <summary>Enumerates the capabilities a device supports.</summary>
	[Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0), NoTV]
	[Native]
	[Flags]
	public enum DDDeviceSupports : ulong {
		/// <summary>The device supports Bluetooth Low Energy pairing.</summary>
		BluetoothPairingLE = 1 << 1,
		/// <summary>The device supports bringing up classic transport profiles when the low energy transport of the peripheral is connected.</summary>
		BluetoothTransportBridging = 1 << 2,
		/// <summary>The device supports the Bluetooth Low Energy HID service.</summary>
		[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0)]
		BluetoothHid = (1uL << 3),
	}

	/// <summary>Enumerates the roles of a Wi-Fi Aware service.</summary>
	[Native]
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), NoTV]
	public enum DDDeviceWiFiAwareServiceRole : long {
		/// <summary>The device subscribes to the service.</summary>
		Subscriber = 10,
		/// <summary>The device publishes the service.</summary>
		Publisher = 20,
	}
}
