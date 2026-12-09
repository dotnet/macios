//
// Enums.cs: Enums definitions for CoreBluetooth
//
// Authors:
//   Miguel de Icaza (miguel@xamarin.com)
//   Marek Safar (marek.safar@gmail.com)
//
// Copyright 2011-2014 Xamarin Inc
//

#nullable enable

namespace CoreBluetooth {

	/// <summary>Represents the current state of a <see cref="CBManager" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum CBManagerState : long {
		/// <summary>The state is unknown; an update is imminent.</summary>
		Unknown = 0,
		/// <summary>The connection to the system Bluetooth service was momentarily lost; an update is imminent.</summary>
		Resetting,
		/// <summary>The platform does not support the Bluetooth Low Energy role of the manager.</summary>
		Unsupported,
		/// <summary>The app is not authorized to use the Bluetooth Low Energy role.</summary>
		Unauthorized,
		/// <summary>Bluetooth is powered off.</summary>
		PoweredOff,
		/// <summary>Bluetooth is powered on and available to use.</summary>
		PoweredOn,
	}

	// NSInteger -> CBCentralManager.h
	/// <summary>Enumerates possible states of a <see cref="CoreBluetooth.CBCentralManager" />.</summary>
	[Deprecated (PlatformName.iOS, 10, 0, message: "Use 'CBManagerState' instead.")]
	[MacCatalyst (13, 1)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'CBManagerState' instead.")]
	[Native]
	public enum CBCentralManagerState : long {
		/// <summary>The state is unknown; an update is imminent.</summary>
		Unknown = CBManagerState.Unknown,
		/// <summary>The connection to the system Bluetooth service was momentarily lost; an update is imminent.</summary>
		Resetting = CBManagerState.Resetting,
		/// <summary>The platform doesn't support the Bluetooth Low Energy role of the manager.</summary>
		Unsupported = CBManagerState.Unsupported,
		/// <summary>The app isn't authorized to use the Bluetooth Low Energy role.</summary>
		Unauthorized = CBManagerState.Unauthorized,
		/// <summary>Bluetooth is powered off.</summary>
		PoweredOff = CBManagerState.PoweredOff,
		/// <summary>Bluetooth is powered on and available to use.</summary>
		PoweredOn = CBManagerState.PoweredOn,
	}

	// NSInteger -> CBPeripheralManager.h
	/// <summary>Enumerates the possible states of the <see cref="CoreBluetooth.CBPeripheralManager" />.</summary>
	[Deprecated (PlatformName.iOS, 10, 0, message: "Use 'CBManagerState' instead.")]
	[MacCatalyst (13, 1)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'CBManagerState' instead.")]
	[Native]
	public enum CBPeripheralManagerState : long {
		/// <summary>The state is unknown; an update is imminent.</summary>
		Unknown = CBManagerState.Unknown,
		/// <summary>The connection to the system Bluetooth service was momentarily lost; an update is imminent.</summary>
		Resetting = CBManagerState.Resetting,
		/// <summary>The platform doesn't support the Bluetooth Low Energy role of the manager.</summary>
		Unsupported = CBManagerState.Unsupported,
		/// <summary>The app isn't authorized to use the Bluetooth Low Energy role.</summary>
		Unauthorized = CBManagerState.Unauthorized,
		/// <summary>Bluetooth is powered off.</summary>
		PoweredOff = CBManagerState.PoweredOff,
		/// <summary>Bluetooth is powered on and available to use.</summary>
		PoweredOn = CBManagerState.PoweredOn,
	}

	// NSInteger -> CBPeripheralManager.h
	/// <summary>Enumerates the possible connection states of a <see cref="CoreBluetooth.CBPeripheral" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum CBPeripheralState : long {
		/// <summary>Indicates that the peripheral is not connected.</summary>
		Disconnected,
		/// <summary>Indicates that the peripheral is connecting.</summary>
		Connecting,
		/// <summary>Indicates that the peripheral is connected.</summary>
		Connected,
		/// <summary>Indicates that the peripheral is disconnecting.</summary>
		[MacCatalyst (13, 1)]
		Disconnecting,
	}

	// NSUInteger -> CBCharacteristic.h
	/// <summary>The possible properties of a characteristic. A characteristic may have multiple properties.</summary>
	[MacCatalyst (13, 1)]
	[Flags]
	[Native]
	public enum CBCharacteristicProperties : ulong {
		/// <summary>Permits broadcasts of the characteristic value using a characteristic configuration descriptor. Not allowed for local characteristics.</summary>
		Broadcast = 1,
		/// <summary>Permits reads of the characteristic value.</summary>
		Read = 2,
		/// <summary>Permits writes of the characteristic value without a response.</summary>
		WriteWithoutResponse = 4,
		/// <summary>Permits writes of the characteristic value.</summary>
		Write = 8,
		/// <summary>Permits notifications of the characteristic value without a response.</summary>
		Notify = 16,
		/// <summary>Permits indications of the characteristic value.</summary>
		Indicate = 32,
		/// <summary>Permits signed writes of the characteristic value.</summary>
		AuthenticatedSignedWrites = 64,
		/// <summary>Indicates that additional characteristic properties are defined in the extended properties descriptor. Not allowed for local characteristics.</summary>
		ExtendedProperties = 128,
		/// <summary>Only trusted devices can enable notifications of the characteristic value.</summary>
		[MacCatalyst (13, 1)]
		NotifyEncryptionRequired = 0x100,
		/// <summary>Only trusted devices can enable indications of the characteristic value.</summary>
		[MacCatalyst (13, 1)]
		IndicateEncryptionRequired = 0x200,
	}

	/// <summary>Errors possible during Bluetooth LE transactions.</summary>
	[MacCatalyst (13, 1)]
	[ErrorDomain ("CBErrorDomain")]
	[Native] // NSInteger -> CBError.h
	public enum CBError : long {
		/// <summary>The same value as <see cref="CoreBluetooth.CBError.Unknown" />: an unknown error occurred.</summary>
		None = 0,
		/// <summary>An unknown error occurred.</summary>
		Unknown = 0,
		/// <summary>The specified parameters are invalid.</summary>
		InvalidParameters,
		/// <summary>The specified attribute handle is invalid.</summary>
		InvalidHandle,
		/// <summary>The device isn't connected.</summary>
		NotConnected,
		/// <summary>The device ran out of space.</summary>
		OutOfSpace,
		/// <summary>The operation was canceled.</summary>
		OperationCancelled,
		/// <summary>The connection timed out.</summary>
		ConnectionTimeout,
		/// <summary>The peripheral disconnected.</summary>
		PeripheralDisconnected,
		/// <summary>The specified UUID isn't allowed.</summary>
		UUIDNotAllowed,
		/// <summary>The peripheral is already advertising.</summary>
		AlreadyAdvertising,
		/// <summary>The connection failed.</summary>
		ConnectionFailed,
		/// <summary>The device has reached the maximum number of connections.</summary>
		ConnectionLimitReached,
		/// <summary>The device is unknown.</summary>
		UnknownDevice,
		/// <summary>The operation isn't supported.</summary>
		OperationNotSupported,
		/// <summary>The remote device removed its pairing information.</summary>
		PeerRemovedPairingInformation,
		/// <summary>Encrypting the connection timed out.</summary>
		EncryptionTimedOut,
		/// <summary>The device is already paired with the maximum number of Bluetooth Low Energy devices.</summary>
		TooManyLEPairedDevices = 16,
		/// <summary>The app exceeded the number of GATT notifications it can receive while in the background.</summary>
		LEGattExceededBackgroundNotificationLimit = 17,
		/// <summary>The app is close to exceeding the number of GATT notifications it can receive while in the background.</summary>
		LEGattNearBackgroundNotificationLimit = 18,
		/// <summary>The channel sounding session configuration failed.</summary>
		ChannelSoundingConfigurationFailed = 19,
		/// <summary>The channel sounding procedure failed.</summary>
		ChannelSoundingProcedureFailed = 20,
	}

	/// <summary>Errors returned by a GATT server.</summary>
	[MacCatalyst (13, 1)]
	[ErrorDomain ("CBATTErrorDomain")]
	[Native] // NSInteger -> CBError.h
	public enum CBATTError : long {
		/// <summary>The ATT request succeeded.</summary>
		Success = 0,
		/// <summary>The attribute handle is invalid.</summary>
		InvalidHandle,
		/// <summary>The value of the attribute can't be read.</summary>
		ReadNotPermitted,
		/// <summary>The value of the attribute can't be written.</summary>
		WriteNotPermitted,
		/// <summary>The attribute protocol data unit (PDU) is invalid.</summary>
		InvalidPdu,
		/// <summary>Reading or writing the value of the attribute requires authentication.</summary>
		InsufficientAuthentication,
		/// <summary>The attribute server doesn't support the request.</summary>
		RequestNotSupported,
		/// <summary>The specified offset is past the end of the value of the attribute.</summary>
		InvalidOffset,
		/// <summary>Reading or writing the value of the attribute requires authorization.</summary>
		InsufficientAuthorization,
		/// <summary>The prepare queue is full, because too many prepare write requests are queued.</summary>
		PrepareQueueFull,
		/// <summary>No attribute was found in the specified range of attribute handles.</summary>
		AttributeNotFound,
		/// <summary>The attribute can't be read or written with a read blob request.</summary>
		AttributeNotLong,
		/// <summary>The encryption key size used to encrypt the link is too small.</summary>
		InsufficientEncryptionKeySize,
		/// <summary>The length of the value of the attribute is invalid for the operation.</summary>
		InvalidAttributeValueLength,
		/// <summary>The ATT request ran into an unlikely error and didn't complete.</summary>
		UnlikelyError,
		/// <summary>Reading or writing the value of the attribute requires encryption.</summary>
		InsufficientEncryption,
		/// <summary>The attribute type isn't a supported grouping attribute.</summary>
		UnsupportedGroupType,
		/// <summary>There aren't enough resources to complete the ATT request.</summary>
		InsufficientResources,
	}

	// NSInteger -> CBPeripheral.h
	/// <summary>Enumerates the possible types of writes to a characteristic's value.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum CBCharacteristicWriteType : long {
		/// <summary>Writes the characteristic value and receives a response with the result of the write.</summary>
		WithResponse,
		/// <summary>Writes the characteristic value without a response; delivery is best-effort and may not be guaranteed.</summary>
		WithoutResponse,
	}

	/// <summary>Specifies the role that a peripheral assumes in a channel sounding session.</summary>
	[NoTV, NoMac, iOS (27, 0), MacCatalyst (27, 0)]
	[Native]
	public enum CBChannelSoundingSessionConfigurationRole : long {
		/// <summary>The peripheral acts as the initiator for the channel sounding session.</summary>
		Initiator = 0,
	}

	// NSUInteger -> CBCharacteristic.h
	/// <summary>Enumerates the read, write, and encryption permissions for a characteristic's values.</summary>
	[MacCatalyst (13, 1)]
	[Flags]
	[Native]
	public enum CBAttributePermissions : ulong {
		/// <summary>Allows read access to the attribute.</summary>
		Readable = 1,
		/// <summary>Allows write access to the attribute.</summary>
		Writeable = 1 << 1,
		/// <summary>Requires a trusted device to read the attribute.</summary>
		ReadEncryptionRequired = 1 << 2,
		/// <summary>Requires a trusted device to write the attribute.</summary>
		WriteEncryptionRequired = 1 << 3,
	}

	// NSInteger -> CBPeripheralManager.h
	/// <summary>The connection latency of the <see cref="CoreBluetooth.CBPeripheralManager" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum CBPeripheralManagerConnectionLatency : long {
		/// <summary>Prioritizes rapid communication over battery life.</summary>
		Low = 0,
		/// <summary>Balances communication frequency and battery life.</summary>
		Medium,
		/// <summary>Prioritizes battery life over rapid communication.</summary>
		High,
	}

	/// <summary>Enumerates the connection events of a peripheral.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum CBConnectionEvent : long {
		/// <summary>The peripheral disconnected.</summary>
		Disconnected = 0,
		/// <summary>The peripheral connected.</summary>
		Connected = 1,
	}

	/// <summary>Enumerates the device-specific features of a central manager.</summary>
	[Flags, NoMac]
	[MacCatalyst (13, 1)]
	[Native]
	public enum CBCentralManagerFeature : ulong {
		/// <summary>The hardware supports extended scans and enhanced connection creation.</summary>
		ExtendedScanAndConnect = 1uL << 0,
		/// <summary>The hardware and region support channel sounding.</summary>
		[NoTV, iOS (27, 0), MacCatalyst (27, 0)]
		ChannelSounding = 1uL << 10,
	}

	/// <summary>Enumerates the user's Bluetooth authorization status for the app.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum CBManagerAuthorization : long {
		/// <summary>The user hasn't made a choice about this app using Bluetooth yet.</summary>
		NotDetermined = 0,
		/// <summary>The app isn't authorized to use Bluetooth, and the user can't change that. For example, parental controls might be active.</summary>
		Restricted,
		/// <summary>The user denied this app the use of Bluetooth.</summary>
		Denied,
		/// <summary>The user authorized this app to always use Bluetooth.</summary>
		AllowedAlways,
	}
}
