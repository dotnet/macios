// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.
//
// iobluetooth.cs: Bindings for the IOBluetooth framework (macOS only).
//
// APIs that were deprecated in macOS 10.9 or earlier (including all the
// *Ref-based accessors) are not bound.

using CoreBluetooth;
using Foundation;
using ObjCRuntime;

namespace IOBluetooth {

	/// <summary>Base class for the Bluetooth objects that represent devices and channels.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface IOBluetoothObject : NSCopying {
	}

	/// <summary>A registration for a Bluetooth notification, such as a device connecting or disconnecting.</summary>
	/// <remarks>Dispose the object to stop receiving the notification.</remarks>
	[NoMacCatalyst]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface IOBluetoothUserNotification {
		[Internal]
		[Export ("unregister")]
		void _Unregister ();
	}

	/// <summary>Callbacks for the asynchronous operations of an <c>IOBluetoothDevice</c>.</summary>
	[NoMacCatalyst]
	[Protocol (BackwardsCompatibleCodeGeneration = false), Model]
	[BaseType (typeof (NSObject))]
	interface IOBluetoothDeviceAsyncCallbacks {
		/// <summary>Called when a remote name request has completed.</summary>
		/// <param name="device">The device the request was made on.</param>
		/// <param name="status">The status of the request: 0 on success, otherwise an IOReturn error code.</param>
		[Abstract]
		[Export ("remoteNameRequestComplete:status:")]
		void RemoteNameRequestComplete (IOBluetoothDevice device, int status);

		/// <summary>Called when a connection attempt has completed.</summary>
		/// <param name="device">The device that was being connected to.</param>
		/// <param name="status">The status of the connection attempt: 0 on success, otherwise an IOReturn error code.</param>
		[Abstract]
		[Export ("connectionComplete:status:")]
		void ConnectionComplete (IOBluetoothDevice device, int status);

		/// <summary>Called when a service discovery (SDP) query has completed.</summary>
		/// <param name="device">The device the query was made on.</param>
		/// <param name="status">The status of the query: 0 on success, otherwise an IOReturn error code.</param>
		[Abstract]
		[Export ("sdpQueryComplete:status:")]
		void SdpQueryComplete (IOBluetoothDevice device, int status);
	}

	/// <summary>A remote Bluetooth device.</summary>
	/// <remarks>Use this class to query information about a device, connect to it, and look up its services.</remarks>
	[NoMacCatalyst]
	[BaseType (typeof (IOBluetoothObject))]
	[DisableDefaultCtor]
	interface IOBluetoothDevice : NSCoding, NSSecureCoding {
		/// <summary>Requests a notification when any device connects.</summary>
		/// <param name="observer">The object to notify.</param>
		/// <param name="selector">The selector to invoke on <paramref name="observer" /> when a device connects.</param>
		/// <returns>A registration object; dispose it to stop receiving notifications. Returns <see langword="null" /> if the registration failed.</returns>
		[Static]
		[Export ("registerForConnectNotifications:selector:")]
		[return: NullAllowed]
		IOBluetoothUserNotification RegisterForConnectNotifications (NSObject observer, Selector selector);

		/// <summary>Requests a notification when this device disconnects.</summary>
		/// <param name="observer">The object to notify.</param>
		/// <param name="selector">The selector to invoke on <paramref name="observer" /> when the device disconnects.</param>
		/// <returns>A registration object; dispose it to stop receiving notifications. Returns <see langword="null" /> if the registration failed.</returns>
		[Export ("registerForDisconnectNotification:selector:")]
		[return: NullAllowed]
		IOBluetoothUserNotification RegisterForDisconnectNotification (NSObject observer, Selector selector);

		/// <summary>Gets the device with the specified Bluetooth address.</summary>
		/// <param name="address">The Bluetooth address of the device.</param>
		/// <returns>The device, or <see langword="null" /> if it could not be created.</returns>
		[Static]
		[Export ("deviceWithAddress:")]
		[return: NullAllowed]
		IOBluetoothDevice Create (ref BluetoothDeviceAddress address);

		/// <summary>Gets the device with the specified Bluetooth address string.</summary>
		/// <param name="addressString">The Bluetooth address as a string, such as "00-11-22-33-44-55".</param>
		/// <returns>The device, or <see langword="null" /> if it could not be created.</returns>
		[Static]
		[Export ("deviceWithAddressString:")]
		[return: NullAllowed]
		IOBluetoothDevice Create (string addressString);

		[Internal]
		[Export ("openL2CAPChannelSync:withPSM:delegate:")]
		int _OpenL2capChannelSync (out IntPtr newChannel, ushort psm, [NullAllowed] NSObject channelDelegate);

		[Internal]
		[Export ("openL2CAPChannelAsync:withPSM:delegate:")]
		int _OpenL2capChannelAsync (out IntPtr newChannel, ushort psm, [NullAllowed] NSObject channelDelegate);

		[Internal]
		[Export ("openL2CAPChannelSync:withPSM:withConfiguration:delegate:")]
		int _OpenL2capChannelSyncWithConfiguration (out IntPtr newChannel, ushort psm, [NullAllowed] NSDictionary channelConfiguration, [NullAllowed] NSObject channelDelegate);

		[Internal]
		[Export ("openL2CAPChannelAsync:withPSM:withConfiguration:delegate:")]
		int _OpenL2capChannelAsyncWithConfiguration (out IntPtr newChannel, ushort psm, [NullAllowed] NSDictionary channelConfiguration, [NullAllowed] NSObject channelDelegate);

		[Internal]
		[Export ("sendL2CAPEchoRequest:length:")]
		int _SendL2capEchoRequest (IntPtr data, ushort length);

		[Internal]
		[Export ("openRFCOMMChannelSync:withChannelID:delegate:")]
		int _OpenRfcommChannelSync (out IntPtr rfcommChannel, byte channelId, [NullAllowed] NSObject channelDelegate);

		[Internal]
		[Export ("openRFCOMMChannelAsync:withChannelID:delegate:")]
		int _OpenRfcommChannelAsync (out IntPtr rfcommChannel, byte channelId, [NullAllowed] NSObject channelDelegate);

		/// <summary>Gets the 24-bit class of device value of the device.</summary>
		/// <value>The class of device value, which combines the service class and the major and minor device classes.</value>
		[Export ("classOfDevice")]
		uint ClassOfDevice { get; }

		/// <summary>Gets the major service class of the device.</summary>
		/// <value>The major service class bits of the class of device value.</value>
		[Export ("serviceClassMajor")]
		uint ServiceClassMajor { get; }

		/// <summary>Gets the major device class of the device.</summary>
		/// <value>The major device class, such as computer, phone or audio.</value>
		[Export ("deviceClassMajor")]
		uint DeviceClassMajor { get; }

		/// <summary>Gets the minor device class of the device.</summary>
		/// <value>The minor device class, which refines the major device class.</value>
		[Export ("deviceClassMinor")]
		uint DeviceClassMinor { get; }

		/// <summary>Gets the name of the device.</summary>
		/// <value>The name of the device, or <see langword="null" /> if the name isn't known.</value>
		[NullAllowed, Export ("name")]
		string Name { get; }

		/// <summary>Gets the name of the device, or its address if the name isn't known.</summary>
		/// <value>The name of the device, or its address string if there is no name. Can be <see langword="null" />.</value>
		[NullAllowed, Export ("nameOrAddress")]
		string NameOrAddress { get; }

		/// <summary>Gets the time the name of the device was last updated.</summary>
		/// <value>The time of the last name update, or <see langword="null" /> if the name was never updated.</value>
		[NullAllowed, Export ("lastNameUpdate", ArgumentSemantic.Copy)]
		NSDate LastNameUpdate { get; }

		// const BluetoothDeviceAddress *
		[Internal]
		[Export ("getAddress")]
		IntPtr _GetAddress ();

		/// <summary>Gets the address of the device as a string.</summary>
		/// <value>The Bluetooth address, formatted like "00-11-22-33-44-55", or <see langword="null" /> if it isn't available.</value>
		[NullAllowed, Export ("addressString")]
		string AddressString { get; }

		/// <summary>Gets the page scan repetition mode of the device, as last reported by an inquiry.</summary>
		/// <value>The page scan repetition mode.</value>
		[Export ("getPageScanRepetitionMode")]
		byte PageScanRepetitionMode { get; }

		/// <summary>Gets the page scan period mode of the device, as last reported by an inquiry.</summary>
		/// <value>The page scan period mode.</value>
		[Export ("getPageScanPeriodMode")]
		byte PageScanPeriodMode { get; }

		/// <summary>Gets the page scan mode of the device, as last reported by an inquiry.</summary>
		/// <value>The page scan mode.</value>
		[Export ("getPageScanMode")]
		byte PageScanMode { get; }

		/// <summary>Gets the clock offset of the device, as last reported by an inquiry.</summary>
		/// <value>The clock offset.</value>
		[Export ("getClockOffset")]
		ushort ClockOffset { get; }

		/// <summary>Gets the time the device was last seen by an inquiry.</summary>
		/// <value>The time of the last inquiry update, or <see langword="null" /> if the device was never found by an inquiry.</value>
		[NullAllowed, Export ("getLastInquiryUpdate")]
		NSDate LastInquiryUpdate { get; }

		/// <summary>Gets the RSSI (received signal strength indicator) of the connection, relative to the golden receive power range.</summary>
		/// <value>The RSSI value. Only meaningful while the device is connected.</value>
		[Export ("RSSI")]
		sbyte Rssi { get; }

		/// <summary>Gets the raw RSSI (received signal strength indicator) of the connection.</summary>
		/// <value>The raw RSSI value in dBm. Only meaningful while the device is connected.</value>
		[Export ("rawRSSI")]
		sbyte RawRssi { get; }

		/// <summary>Gets a value that indicates whether the device is currently connected.</summary>
		/// <value><see langword="true" /> if there is a baseband connection to the device; otherwise <see langword="false" />.</value>
		[Export ("isConnected")]
		bool IsConnected { get; }

		/// <summary>Opens a baseband connection to the device, and waits until the connection is complete.</summary>
		/// <returns>0 (<c>kIOReturnSuccess</c>) on success, otherwise an IOReturn error code.</returns>
		[Export ("openConnection")]
		int OpenConnection ();

		/// <summary>Starts opening a baseband connection to the device, without waiting for it to complete.</summary>
		/// <param name="target">An object that is told when the connection attempt completes (it must implement the connection-complete callback), or <see langword="null" />.</param>
		/// <returns>0 (<c>kIOReturnSuccess</c>) if the attempt was started, otherwise an IOReturn error code.</returns>
		[Export ("openConnection:")]
		int OpenConnection ([NullAllowed] NSObject target);

		/// <summary>Starts opening a baseband connection to the device, using the specified page timeout and authentication requirement.</summary>
		/// <param name="target">An object that is told when the connection attempt completes (it must implement the connection-complete callback), or <see langword="null" />.</param>
		/// <param name="pageTimeout">How long to wait for the device to respond, in units of 0.625 ms.</param>
		/// <param name="authenticationRequired">Whether to authenticate the device when the connection is made.</param>
		/// <returns>0 (<c>kIOReturnSuccess</c>) if the attempt was started, otherwise an IOReturn error code.</returns>
		[Export ("openConnection:withPageTimeout:authenticationRequired:")]
		int OpenConnection ([NullAllowed] NSObject target, ushort pageTimeout, bool authenticationRequired);

		/// <summary>Closes the baseband connection to the device.</summary>
		/// <returns>0 (<c>kIOReturnSuccess</c>) on success, otherwise an IOReturn error code.</returns>
		[Export ("closeConnection")]
		int CloseConnection ();

		/// <summary>Starts a request for the name of the device.</summary>
		/// <param name="target">An object that is told when the request completes (it must implement the remote-name-request-complete callback), or <see langword="null" />.</param>
		/// <returns>0 (<c>kIOReturnSuccess</c>) if the request was started, otherwise an IOReturn error code.</returns>
		[Export ("remoteNameRequest:")]
		int RequestRemoteName ([NullAllowed] NSObject target);

		/// <summary>Starts a request for the name of the device, using the specified page timeout.</summary>
		/// <param name="target">An object that is told when the request completes (it must implement the remote-name-request-complete callback), or <see langword="null" />.</param>
		/// <param name="pageTimeout">How long to wait for the device to respond, in units of 0.625 ms.</param>
		/// <returns>0 (<c>kIOReturnSuccess</c>) if the request was started, otherwise an IOReturn error code.</returns>
		[Export ("remoteNameRequest:withPageTimeout:")]
		int RequestRemoteName ([NullAllowed] NSObject target, ushort pageTimeout);

		/// <summary>Requests that the connection to the device is authenticated.</summary>
		/// <returns>0 (<c>kIOReturnSuccess</c>) on success, otherwise an IOReturn error code.</returns>
		[Export ("requestAuthentication")]
		int RequestAuthentication ();

		/// <summary>Gets the connection handle of the baseband connection to the device.</summary>
		/// <value>The connection handle. Only meaningful while the device is connected.</value>
		[Export ("connectionHandle")]
		ushort ConnectionHandle { get; }

		/// <summary>Gets a value that indicates whether the connection to the device was initiated by the device.</summary>
		/// <value><see langword="true" /> if the connection is incoming; otherwise <see langword="false" />.</value>
		[Export ("isIncoming")]
		bool IsIncoming { get; }

		/// <summary>Gets the link type of the connection to the device.</summary>
		/// <value>The link type of the connection. Only meaningful while the device is connected.</value>
		[Export ("getLinkType")]
		byte LinkType { get; }

		/// <summary>Gets the encryption mode of the connection to the device.</summary>
		/// <value>The encryption mode of the connection. Only meaningful while the device is connected.</value>
		[Export ("getEncryptionMode")]
		byte EncryptionMode { get; }

		/// <summary>Starts a service discovery (SDP) query on the device.</summary>
		/// <param name="target">An object that is told when the query completes (it must implement the SDP-query-complete callback), or <see langword="null" />.</param>
		/// <returns>0 (<c>kIOReturnSuccess</c>) if the query was started, otherwise an IOReturn error code.</returns>
		[Export ("performSDPQuery:")]
		int PerformSdpQuery ([NullAllowed] NSObject target);

		/// <summary>Starts a service discovery (SDP) query on the device, limited to the specified UUIDs.</summary>
		/// <param name="target">An object that is told when the query completes (it must implement the SDP-query-complete callback), or <see langword="null" />.</param>
		/// <param name="uuids">The UUIDs of the services to look for, or <see langword="null" /> to get all services.</param>
		/// <returns>0 (<c>kIOReturnSuccess</c>) if the query was started, otherwise an IOReturn error code.</returns>
		[Export ("performSDPQuery:uuids:")]
		int PerformSdpQuery ([NullAllowed] NSObject target, [NullAllowed] IOBluetoothSdpUuid [] uuids);

		/// <summary>Gets the services found on the device by the last service discovery (SDP) query.</summary>
		/// <value>The service records, or <see langword="null" /> if no query has been performed.</value>
		[NullAllowed, Export ("services")]
		IOBluetoothSdpServiceRecord [] Services { get; }

		/// <summary>Gets the time of the last service discovery (SDP) query on the device.</summary>
		/// <value>The time of the last query, or <see langword="null" /> if no query has been performed.</value>
		[NullAllowed, Export ("getLastServicesUpdate")]
		NSDate LastServicesUpdate { get; }

		/// <summary>Gets the service record for the specified service UUID.</summary>
		/// <param name="sdpUuid">The UUID of the service.</param>
		/// <returns>The service record, or <see langword="null" /> if the device has no such service or no query has been performed.</returns>
		[return: NullAllowed]
		[Export ("getServiceRecordForUUID:")]
		IOBluetoothSdpServiceRecord GetServiceRecord (IOBluetoothSdpUuid sdpUuid);

		/// <summary>Gets the devices the user has marked as favorites.</summary>
		/// <value>The favorite devices, or <see langword="null" /> if there are none.</value>
		[Static]
		[NullAllowed, Export ("favoriteDevices")]
		IOBluetoothDevice [] FavoriteDevices { get; }

		/// <summary>Gets a value that indicates whether the device is a favorite.</summary>
		/// <value><see langword="true" /> if the device is a favorite; otherwise <see langword="false" />.</value>
		[Export ("isFavorite")]
		bool IsFavorite { get; }

		/// <summary>Adds the device to the list of favorite devices.</summary>
		/// <returns>0 (<c>kIOReturnSuccess</c>) on success, otherwise an IOReturn error code.</returns>
		[Export ("addToFavorites")]
		int AddToFavorites ();

		/// <summary>Removes the device from the list of favorite devices.</summary>
		/// <returns>0 (<c>kIOReturnSuccess</c>) on success, otherwise an IOReturn error code.</returns>
		[Export ("removeFromFavorites")]
		int RemoveFromFavorites ();

		/// <summary>Gets the most recently accessed devices.</summary>
		/// <param name="numDevices">The maximum number of devices to return. Use 0 to get all recent devices.</param>
		/// <returns>The recent devices, most recent first, or <see langword="null" /> if there are none.</returns>
		[Static]
		[Export ("recentDevices:")]
		[return: NullAllowed]
		IOBluetoothDevice [] GetRecentDevices (nuint numDevices);

		/// <summary>Gets the time the device was last accessed.</summary>
		/// <value>The time of the last access, or <see langword="null" /> if the device wasn't accessed recently.</value>
		[NullAllowed, Export ("recentAccessDate")]
		NSDate RecentAccessDate { get; }

		/// <summary>Gets the devices that are paired with this computer.</summary>
		/// <value>The paired devices, or <see langword="null" /> if there are none.</value>
		[Static]
		[NullAllowed, Export ("pairedDevices")]
		IOBluetoothDevice [] PairedDevices { get; }

		/// <summary>Gets a value that indicates whether the device is paired with this computer.</summary>
		/// <value><see langword="true" /> if the device is paired; otherwise <see langword="false" />.</value>
		[Export ("isPaired")]
		bool IsPaired { get; }

		/// <summary>Sets the link supervision timeout of the connection to the device.</summary>
		/// <param name="timeout">The timeout, in units of 0.625 ms.</param>
		/// <returns>0 (<c>kIOReturnSuccess</c>) on success, otherwise an IOReturn error code.</returns>
		[Export ("setSupervisionTimeout:")]
		int SetSupervisionTimeout (ushort timeout);

		/// <summary>Gets the service record of the hands-free audio gateway service of the device.</summary>
		/// <value>The service record, or <see langword="null" /> if the device doesn't provide the service.</value>
		[NullAllowed, Export ("handsFreeAudioGatewayServiceRecord")]
		IOBluetoothSdpServiceRecord HandsFreeAudioGatewayServiceRecord { get; }

		/// <summary>Gets a value that indicates whether the device is a hands-free audio gateway.</summary>
		/// <value><see langword="true" /> if the device provides the hands-free audio gateway service; otherwise <see langword="false" />.</value>
		[Export ("handsFreeAudioGateway")]
		bool IsHandsFreeAudioGateway { [Bind ("isHandsFreeAudioGateway")] get; }

		/// <summary>Gets the service record of the hands-free device service of the device.</summary>
		/// <value>The service record, or <see langword="null" /> if the device doesn't provide the service.</value>
		[NullAllowed, Export ("handsFreeDeviceServiceRecord")]
		IOBluetoothSdpServiceRecord HandsFreeDeviceServiceRecord { get; }

		/// <summary>Gets a value that indicates whether the device is a hands-free device.</summary>
		/// <value><see langword="true" /> if the device provides the hands-free device service; otherwise <see langword="false" />.</value>
		[Export ("handsFreeDevice")]
		bool IsHandsFreeDevice { [Bind ("isHandsFreeDevice")] get; }
	}

	interface IIOBluetoothDeviceInquiryDelegate { }

	/// <summary>Receives events from an <c>IOBluetoothDeviceInquiry</c>.</summary>
	[NoMacCatalyst]
	[Protocol (BackwardsCompatibleCodeGeneration = false), Model]
	[BaseType (typeof (NSObject))]
	interface IOBluetoothDeviceInquiryDelegate {
		/// <summary>Called when the inquiry has started.</summary>
		/// <param name="sender">The inquiry that started.</param>
		[Export ("deviceInquiryStarted:")]
		void DeviceInquiryStarted (IOBluetoothDeviceInquiry sender);

		/// <summary>Called when the inquiry has found a device.</summary>
		/// <param name="sender">The inquiry that found the device.</param>
		/// <param name="device">The device that was found.</param>
		[Export ("deviceInquiryDeviceFound:device:")]
		void DeviceInquiryDeviceFound (IOBluetoothDeviceInquiry sender, IOBluetoothDevice device);

		/// <summary>Called when the inquiry starts to update the names of the devices it found.</summary>
		/// <param name="sender">The inquiry that is updating names.</param>
		/// <param name="devicesRemaining">The number of devices whose names will be updated.</param>
		[Export ("deviceInquiryUpdatingDeviceNamesStarted:devicesRemaining:")]
		void DeviceInquiryUpdatingDeviceNamesStarted (IOBluetoothDeviceInquiry sender, uint devicesRemaining);

		/// <summary>Called when the name of a device has been updated.</summary>
		/// <param name="sender">The inquiry that is updating names.</param>
		/// <param name="device">The device whose name was updated.</param>
		/// <param name="devicesRemaining">The number of devices whose names still have to be updated.</param>
		[Export ("deviceInquiryDeviceNameUpdated:device:devicesRemaining:")]
		void DeviceInquiryDeviceNameUpdated (IOBluetoothDeviceInquiry sender, IOBluetoothDevice device, uint devicesRemaining);

		/// <summary>Called when the inquiry has completed.</summary>
		/// <param name="sender">The inquiry that completed.</param>
		/// <param name="error">0 (<c>kIOReturnSuccess</c>) if the inquiry completed successfully, otherwise an IOReturn error code.</param>
		/// <param name="aborted"><see langword="true" /> if the inquiry was stopped before it completed on its own; otherwise <see langword="false" />.</param>
		[Export ("deviceInquiryComplete:error:aborted:")]
		void DeviceInquiryComplete (IOBluetoothDeviceInquiry sender, int error, bool aborted);
	}

	/// <summary>Searches for nearby Bluetooth devices.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface IOBluetoothDeviceInquiry {
		/// <summary>Gets or sets the object that receives events from the inquiry.</summary>
		/// <value>The delegate, or <see langword="null" /> if there is none.</value>
		[NullAllowed, Wrap ("WeakDelegate")]
		IIOBluetoothDeviceInquiryDelegate Delegate { get; set; }

		/// <summary>Gets or sets the object that receives events from the inquiry, without strong typing.</summary>
		/// <value>The delegate, or <see langword="null" /> if there is none.</value>
		[NullAllowed, Export ("delegate", ArgumentSemantic.Assign)]
		NSObject WeakDelegate { get; set; }

		/// <summary>Creates a new inquiry with the specified delegate.</summary>
		/// <param name="delegateObject">The object that receives events from the inquiry, or <see langword="null" />.</param>
		/// <returns>The new inquiry.</returns>
		[Static]
		[Export ("inquiryWithDelegate:")]
		IOBluetoothDeviceInquiry Create ([NullAllowed] IIOBluetoothDeviceInquiryDelegate delegateObject);

		/// <summary>Creates a new inquiry with the specified delegate.</summary>
		/// <param name="delegateObject">The object that receives events from the inquiry, or <see langword="null" />.</param>
		[Export ("initWithDelegate:")]
		NativeHandle Constructor ([NullAllowed] IIOBluetoothDeviceInquiryDelegate delegateObject);

		/// <summary>Starts the inquiry.</summary>
		/// <returns>0 (<c>kIOReturnSuccess</c>) if the inquiry was started, otherwise an IOReturn error code.</returns>
		[Export ("start")]
		int Start ();

		/// <summary>Stops the inquiry.</summary>
		/// <returns>0 (<c>kIOReturnSuccess</c>) on success, otherwise an IOReturn error code.</returns>
		[Export ("stop")]
		int Stop ();

		/// <summary>Gets or sets how long the inquiry runs.</summary>
		/// <value>The length of the inquiry, in seconds. The default is 10.</value>
		[Export ("inquiryLength")]
		byte InquiryLength { get; set; }

		/// <summary>Gets or sets the kinds of devices to search for.</summary>
		/// <value>The kinds of devices to search for.</value>
		[Export ("searchType", ArgumentSemantic.Assign)]
		IOBluetoothDeviceSearchTypes SearchType { get; set; }

		/// <summary>Gets or sets whether the inquiry requests the names of the devices it finds.</summary>
		/// <value><see langword="true" /> to request the names of new devices after the inquiry; otherwise <see langword="false" />.</value>
		[Export ("updateNewDeviceNames")]
		bool UpdateNewDeviceNames { get; set; }

		/// <summary>Gets the devices found by the inquiry.</summary>
		/// <value>The devices found so far, or <see langword="null" /> if none were found.</value>
		[NullAllowed, Export ("foundDevices")]
		IOBluetoothDevice [] FoundDevices { get; }

		/// <summary>Removes all devices found by previous inquiries.</summary>
		[Export ("clearFoundDevices")]
		void ClearFoundDevices ();

		/// <summary>Sets the criteria devices must match to be found by the inquiry.</summary>
		/// <param name="serviceClassMajor">The major service class to search for.</param>
		/// <param name="majorDeviceClass">The major device class to search for.</param>
		/// <param name="minorDeviceClass">The minor device class to search for.</param>
		[Export ("setSearchCriteria:majorDeviceClass:minorDeviceClass:")]
		void SetSearchCriteria (uint serviceClassMajor, uint majorDeviceClass, uint minorDeviceClass);
	}

	interface IIOBluetoothDevicePairDelegate { }

	/// <summary>Receives events from an <c>IOBluetoothDevicePair</c>.</summary>
	[NoMacCatalyst]
	[Protocol (BackwardsCompatibleCodeGeneration = false), Model]
	[BaseType (typeof (NSObject))]
	interface IOBluetoothDevicePairDelegate {
		/// <summary>Called when pairing has started.</summary>
		/// <param name="sender">The pairing object that started.</param>
		[Export ("devicePairingStarted:")]
		void DevicePairingStarted (NSObject sender);

		/// <summary>Called when a connection to the device is being made for pairing.</summary>
		/// <param name="sender">The pairing object.</param>
		[Export ("devicePairingConnecting:")]
		void DevicePairingConnecting (NSObject sender);

		/// <summary>Called when the connection to the device for pairing has been made.</summary>
		/// <param name="sender">The pairing object.</param>
		[Export ("devicePairingConnected:")]
		void DevicePairingConnected (NSObject sender);

		/// <summary>Called when the device asks for a PIN code.</summary>
		/// <param name="sender">The pairing object.</param>
		/// <remarks>Reply with the PIN code by calling <c>ReplyPinCode</c> on the pairing object.</remarks>
		[Export ("devicePairingPINCodeRequest:")]
		void DevicePairingPinCodeRequest (NSObject sender);

		/// <summary>Called when the user has to confirm that a numeric value matches the one shown on the device.</summary>
		/// <param name="sender">The pairing object.</param>
		/// <param name="numericValue">The value to show to the user.</param>
		/// <remarks>Reply with the user's answer by calling <c>ReplyUserConfirmation</c> on the pairing object.</remarks>
		[Export ("devicePairingUserConfirmationRequest:numericValue:")]
		void DevicePairingUserConfirmationRequest (NSObject sender, uint numericValue);

		/// <summary>Called when a passkey has to be shown to the user, who must enter it on the device.</summary>
		/// <param name="sender">The pairing object.</param>
		/// <param name="passkey">The passkey to show to the user.</param>
		[Export ("devicePairingUserPasskeyNotification:passkey:")]
		void DevicePairingUserPasskeyNotification (NSObject sender, uint passkey);

		/// <summary>Called when pairing has finished.</summary>
		/// <param name="sender">The pairing object.</param>
		/// <param name="error">0 (<c>kIOReturnSuccess</c>) if pairing succeeded, otherwise an IOReturn error code.</param>
		[Export ("devicePairingFinished:error:")]
		void DevicePairingFinished (NSObject sender, int error);

		/// <summary>Called when Secure Simple Pairing has completed.</summary>
		/// <param name="sender">The pairing object.</param>
		/// <param name="status">The Bluetooth status code of the pairing: 0 on success.</param>
		[Export ("deviceSimplePairingComplete:status:")]
		void DeviceSimplePairingComplete (NSObject sender, byte status);
	}

	/// <summary>Pairs this computer with a Bluetooth device.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface IOBluetoothDevicePair : CBCentralManagerDelegate {
		/// <summary>Gets or sets the object that receives events from the pairing.</summary>
		/// <value>The delegate, or <see langword="null" /> if there is none.</value>
		[NullAllowed, Wrap ("WeakDelegate")]
		IIOBluetoothDevicePairDelegate Delegate { get; set; }

		/// <summary>Gets or sets the object that receives events from the pairing, without strong typing.</summary>
		/// <value>The delegate, or <see langword="null" /> if there is none.</value>
		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		/// <summary>Creates a pairing object for the specified device.</summary>
		/// <param name="device">The device to pair with.</param>
		/// <returns>The new pairing object.</returns>
		[Static]
		[Export ("pairWithDevice:")]
		IOBluetoothDevicePair Create (IOBluetoothDevice device);

		/// <summary>Starts pairing with the device.</summary>
		/// <returns>0 (<c>kIOReturnSuccess</c>) if pairing was started, otherwise an IOReturn error code.</returns>
		[Export ("start")]
		int Start ();

		/// <summary>Stops pairing with the device.</summary>
		[Export ("stop")]
		void Stop ();

		/// <summary>Gets or sets the device to pair with.</summary>
		/// <value>The device, or <see langword="null" /> if none is set.</value>
		[NullAllowed, Export ("device")]
		IOBluetoothDevice Device { get; set; }

		/// <summary>Replies to a PIN code request from the device.</summary>
		/// <param name="pinCodeSize">The number of bytes in <paramref name="pinCode" /> that are used.</param>
		/// <param name="pinCode">The PIN code to send to the device.</param>
		[Export ("replyPINCode:PINCode:")]
		void ReplyPinCode (nuint pinCodeSize, ref BluetoothPinCode pinCode);

		/// <summary>Replies to a user confirmation request.</summary>
		/// <param name="reply"><see langword="true" /> if the user confirmed that the values match; otherwise <see langword="false" />.</param>
		[Export ("replyUserConfirmation:")]
		void ReplyUserConfirmation (bool reply);
	}

	/// <summary>Receives results of requests made to an <c>IOBluetoothHostController</c>.</summary>
	[NoMacCatalyst]
	[Protocol (IsInformal = true, BackwardsCompatibleCodeGeneration = false)]
	interface IOBluetoothHostControllerDelegate {
		/// <summary>Called when a request to read the RSSI of a device has completed.</summary>
		/// <param name="controller">The host controller that made the request.</param>
		/// <param name="device">The device whose RSSI was read.</param>
		/// <param name="info">The RSSI information.</param>
		/// <param name="error">0 (<c>kIOReturnSuccess</c>) on success, otherwise an IOReturn error code.</param>
		[Export ("readRSSIForDeviceComplete:device:info:error:")]
		void ReadRssiForDeviceComplete (NSObject controller, IOBluetoothDevice device, ref BluetoothHciRssiInfo info, int error);

		/// <summary>Called when a request to read the link quality of a device has completed.</summary>
		/// <param name="controller">The host controller that made the request.</param>
		/// <param name="device">The device whose link quality was read.</param>
		/// <param name="info">The link quality information.</param>
		/// <param name="error">0 (<c>kIOReturnSuccess</c>) on success, otherwise an IOReturn error code.</param>
		[Export ("readLinkQualityForDeviceComplete:device:info:error:")]
		void ReadLinkQualityForDeviceComplete (NSObject controller, IOBluetoothDevice device, ref BluetoothHciLinkQualityInfo info, int error);
	}

	/// <summary>Represents the Bluetooth hardware of this computer.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface IOBluetoothHostController {
		/// <summary>Gets or sets the object that receives results of requests made to the host controller.</summary>
		/// <value>The delegate, or <see langword="null" /> if there is none.</value>
		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		/// <summary>Gets the default host controller of this computer.</summary>
		/// <value>The default host controller, or <see langword="null" /> if there is none.</value>
		[Static]
		[NullAllowed, Export ("defaultController")]
		IOBluetoothHostController DefaultController { get; }

		/// <summary>Gets the power state of the host controller.</summary>
		/// <value>The power state.</value>
		[Export ("powerState")]
		BluetoothHciPowerState PowerState { get; }

		/// <summary>Gets the class of device value of this computer.</summary>
		/// <value>The 24-bit class of device value.</value>
		[Export ("classOfDevice")]
		uint ClassOfDevice { get; }

		/// <summary>Sets the class of device value of this computer for a limited time.</summary>
		/// <param name="classOfDevice">The new class of device value.</param>
		/// <param name="seconds">How long the new value is used, in seconds.</param>
		/// <returns>0 (<c>kIOReturnSuccess</c>) on success, otherwise an IOReturn error code.</returns>
		[Export ("setClassOfDevice:forTimeInterval:")]
		int SetClassOfDevice (uint classOfDevice, double seconds);

		/// <summary>Gets the Bluetooth address of the host controller as a string.</summary>
		/// <value>The address, or <see langword="null" /> if it isn't available.</value>
		[NullAllowed, Export ("addressAsString")]
		string AddressAsString { get; }

		/// <summary>Gets the name of the host controller.</summary>
		/// <value>The name, or <see langword="null" /> if it isn't available.</value>
		[NullAllowed, Export ("nameAsString")]
		string NameAsString { get; }

		[Notification]
		[Field ("IOBluetoothHostControllerPoweredOnNotification", "IOBluetooth")]
		NSString PoweredOnNotification { get; }

		[Notification]
		[Field ("IOBluetoothHostControllerPoweredOffNotification", "IOBluetooth")]
		NSString PoweredOffNotification { get; }
	}

	/// <summary>A universally unique identifier (UUID) used by the Bluetooth Service Discovery Protocol (SDP).</summary>
	[NoMacCatalyst]
	[BaseType (typeof (NSData), Name = "IOBluetoothSDPUUID")]
	[DisableDefaultCtor]
	interface IOBluetoothSdpUuid {
		/// <summary>Creates a UUID from raw data.</summary>
		/// <param name="data">The bytes of the UUID. The length must be 2, 4, or 16 bytes.</param>
		/// <returns>A new UUID, or <see langword="null" /> if the data is not valid.</returns>
		[Static]
		[Export ("uuidWithData:")]
		[return: NullAllowed]
		IOBluetoothSdpUuid Create (NSData data);

		/// <summary>Creates a 16-bit UUID.</summary>
		/// <param name="uuid16">The 16-bit UUID value.</param>
		/// <returns>A new UUID, or <see langword="null" /> if it could not be created.</returns>
		[Static]
		[Export ("uuid16:")]
		[return: NullAllowed]
		IOBluetoothSdpUuid Create (ushort uuid16);

		/// <summary>Creates a 32-bit UUID.</summary>
		/// <param name="uuid32">The 32-bit UUID value.</param>
		/// <returns>A new UUID, or <see langword="null" /> if it could not be created.</returns>
		[Static]
		[Export ("uuid32:")]
		[return: NullAllowed]
		IOBluetoothSdpUuid Create (uint uuid32);

		/// <summary>Creates a 16-bit UUID.</summary>
		/// <param name="uuid16">The 16-bit UUID value.</param>
		[Export ("initWithUUID16:")]
		NativeHandle Constructor (ushort uuid16);

		/// <summary>Creates a 32-bit UUID.</summary>
		/// <param name="uuid32">The 32-bit UUID value.</param>
		[Export ("initWithUUID32:")]
		NativeHandle Constructor (uint uuid32);

		/// <summary>Gets a UUID with the same value, expanded or reduced to the given length.</summary>
		/// <param name="newLength">The new length in bytes. Must be 2, 4, or 16.</param>
		/// <returns>A UUID of the requested length, or <see langword="null" /> if this UUID can't be converted to that length.</returns>
		[Export ("getUUIDWithLength:")]
		[return: NullAllowed]
		IOBluetoothSdpUuid GetUuid (uint newLength);

		/// <summary>Compares this UUID with another one.</summary>
		/// <param name="otherUuid">The UUID to compare with.</param>
		/// <returns><see langword="true" /> if both UUIDs represent the same value, even if their lengths differ; otherwise <see langword="false" />.</returns>
		[Export ("isEqualToUUID:")]
		bool IsEqualTo (IOBluetoothSdpUuid otherUuid);
	}

	/// <summary>An attribute of a Bluetooth Service Discovery Protocol (SDP) service record: an attribute ID paired with a data element.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (NSObject), Name = "IOBluetoothSDPServiceAttribute")]
	[DisableDefaultCtor]
	interface IOBluetoothSdpServiceAttribute : NSCoding, NSSecureCoding {
		/// <summary>Creates a service attribute from an ID and a value.</summary>
		/// <param name="attributeId">The attribute ID.</param>
		/// <param name="attributeElementValue">The value of the attribute. It's converted to a data element.</param>
		/// <returns>A new service attribute, or <see langword="null" /> if it could not be created.</returns>
		[Static]
		[Export ("withID:attributeElementValue:")]
		[return: NullAllowed]
		IOBluetoothSdpServiceAttribute Create (ushort attributeId, NSObject attributeElementValue);

		/// <summary>Creates a service attribute from an ID and a data element.</summary>
		/// <param name="attributeId">The attribute ID.</param>
		/// <param name="attributeElement">The data element holding the value of the attribute.</param>
		/// <returns>A new service attribute, or <see langword="null" /> if it could not be created.</returns>
		[Static]
		[Export ("withID:attributeElement:")]
		[return: NullAllowed]
		IOBluetoothSdpServiceAttribute Create (ushort attributeId, IOBluetoothSdpDataElement attributeElement);

		/// <summary>Creates a service attribute from an ID and a value.</summary>
		/// <param name="attributeId">The attribute ID.</param>
		/// <param name="attributeElementValue">The value of the attribute. It's converted to a data element.</param>
		[Export ("initWithID:attributeElementValue:")]
		NativeHandle Constructor (ushort attributeId, NSObject attributeElementValue);

		/// <summary>Creates a service attribute from an ID and a data element.</summary>
		/// <param name="attributeId">The attribute ID.</param>
		/// <param name="attributeElement">The data element holding the value of the attribute.</param>
		[Export ("initWithID:attributeElement:")]
		NativeHandle Constructor (ushort attributeId, IOBluetoothSdpDataElement attributeElement);

		/// <summary>Gets the ID of this attribute.</summary>
		/// <value>The attribute ID.</value>
		[Export ("getAttributeID")]
		ushort AttributeId { get; }

		/// <summary>Gets the data element holding the value of this attribute.</summary>
		/// <value>The data element with the attribute's value.</value>
		[Export ("getDataElement")]
		IOBluetoothSdpDataElement DataElement { get; }

		/// <summary>Gets the data element holding the ID of this attribute.</summary>
		/// <value>The data element with the attribute's ID.</value>
		[Export ("getIDDataElement")]
		IOBluetoothSdpDataElement IdDataElement { get; }
	}

	/// <summary>A typed value in a Bluetooth Service Discovery Protocol (SDP) service record.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (NSObject), Name = "IOBluetoothSDPDataElement")]
	[DisableDefaultCtor]
	interface IOBluetoothSdpDataElement : NSCoding, NSSecureCoding {
		/// <summary>Creates a data element from a value.</summary>
		/// <param name="element">The value. The element type is chosen from the type of this object (for instance a number, string, data, array or dictionary).</param>
		/// <returns>A new data element, or <see langword="null" /> if it could not be created.</returns>
		[Static]
		[Export ("withElementValue:")]
		[return: NullAllowed]
		IOBluetoothSdpDataElement Create (NSObject element);

		/// <summary>Creates a data element with an explicit type, size and value.</summary>
		/// <param name="type">The type of the element.</param>
		/// <param name="sizeDescriptor">The SDP size descriptor of the element.</param>
		/// <param name="size">The size of the element in bytes.</param>
		/// <param name="value">The value of the element.</param>
		/// <returns>A new data element, or <see langword="null" /> if it could not be created.</returns>
		[Static]
		[Export ("withType:sizeDescriptor:size:value:")]
		[return: NullAllowed]
		IOBluetoothSdpDataElement Create (BluetoothSdpDataElementType type, byte sizeDescriptor, uint size, NSObject value);

		/// <summary>Creates a data element from a value.</summary>
		/// <param name="element">The value. The element type is chosen from the type of this object (for instance a number, string, data, array or dictionary).</param>
		[Export ("initWithElementValue:")]
		NativeHandle Constructor (NSObject element);

		/// <summary>Creates a data element with an explicit type, size and value.</summary>
		/// <param name="type">The type of the element.</param>
		/// <param name="sizeDescriptor">The SDP size descriptor of the element.</param>
		/// <param name="size">The size of the element in bytes.</param>
		/// <param name="value">The value of the element.</param>
		[Export ("initWithType:sizeDescriptor:size:value:")]
		NativeHandle Constructor (BluetoothSdpDataElementType type, byte sizeDescriptor, uint size, NSObject value);

		/// <summary>Gets the type of this data element.</summary>
		/// <value>The SDP type descriptor.</value>
		[Export ("getTypeDescriptor")]
		BluetoothSdpDataElementType TypeDescriptor { get; }

		/// <summary>Gets the size descriptor of this data element.</summary>
		/// <value>The SDP size descriptor.</value>
		[Export ("getSizeDescriptor")]
		byte SizeDescriptor { get; }

		/// <summary>Gets the size of this data element.</summary>
		/// <value>The size of the element in bytes.</value>
		[Export ("getSize")]
		uint Size { get; }

		/// <summary>Gets the value of this element as a number.</summary>
		/// <value>The number, or <see langword="null" /> if the element isn't a number.</value>
		[NullAllowed, Export ("getNumberValue")]
		NSNumber NumberValue { get; }

		/// <summary>Gets the value of this element as raw data.</summary>
		/// <value>The data, or <see langword="null" /> if the element doesn't hold data.</value>
		[NullAllowed, Export ("getDataValue")]
		NSData DataValue { get; }

		/// <summary>Gets the value of this element as a string.</summary>
		/// <value>The string, or <see langword="null" /> if the element isn't a string.</value>
		[NullAllowed, Export ("getStringValue")]
		string StringValue { get; }

		/// <summary>Gets the value of this element as an array of data elements.</summary>
		/// <value>The elements of the array, or <see langword="null" /> if the element isn't a data element sequence or alternative.</value>
		[NullAllowed, Export ("getArrayValue")]
		IOBluetoothSdpDataElement [] ArrayValue { get; }

		/// <summary>Gets the value of this element as a UUID.</summary>
		/// <value>The UUID, or <see langword="null" /> if the element isn't a UUID.</value>
		[NullAllowed, Export ("getUUIDValue")]
		IOBluetoothSdpUuid UuidValue { get; }

		/// <summary>Gets the value of this element as an object.</summary>
		/// <value>The value, whose type depends on the type of the element, or <see langword="null" /> if there's no value.</value>
		[NullAllowed, Export ("getValue")]
		NSObject Value { get; }

		/// <summary>Checks whether this element is, or contains, the specified data element.</summary>
		/// <param name="dataElement">The data element to look for.</param>
		/// <returns><see langword="true" /> if this element is equal to, or contains, <paramref name="dataElement" />; otherwise <see langword="false" />.</returns>
		[Export ("containsDataElement:")]
		bool ContainsDataElement (IOBluetoothSdpDataElement dataElement);

		/// <summary>Checks whether this element is, or contains, the specified value.</summary>
		/// <param name="value">The value to look for.</param>
		/// <returns><see langword="true" /> if this element is equal to, or contains, <paramref name="value" />; otherwise <see langword="false" />.</returns>
		[Export ("containsValue:")]
		bool ContainsValue (NSObject value);
	}

	/// <summary>A Bluetooth Service Discovery Protocol (SDP) service record, describing a service offered by a Bluetooth device.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (NSObject), Name = "IOBluetoothSDPServiceRecord")]
	[DisableDefaultCtor]
	interface IOBluetoothSdpServiceRecord : NSCoding, NSSecureCoding {
		/// <summary>Publishes a new service record on the local device.</summary>
		/// <param name="serviceDict">A dictionary describing the service record: the keys are attribute names and the values are the attribute values.</param>
		/// <returns>The published service record, or <see langword="null" /> if it could not be published.</returns>
		[Static]
		[Export ("publishedServiceRecordWithDictionary:")]
		[return: NullAllowed]
		IOBluetoothSdpServiceRecord CreatePublished (NSDictionary serviceDict);

		/// <summary>Removes this service record from the local SDP server.</summary>
		/// <returns>0 on success (<c>kIOReturnSuccess</c>); otherwise an IOReturn error code.</returns>
		[Export ("removeServiceRecord")]
		int RemoveServiceRecord ();

		/// <summary>Creates a service record from a dictionary.</summary>
		/// <param name="serviceDict">A dictionary describing the service record.</param>
		/// <param name="device">The remote device the service record belongs to, or <see langword="null" /> if it's a local service record.</param>
		/// <returns>A new service record, or <see langword="null" /> if it could not be created.</returns>
		[Static]
		[Export ("withServiceDictionary:device:")]
		[return: NullAllowed]
		IOBluetoothSdpServiceRecord Create (NSDictionary serviceDict, [NullAllowed] IOBluetoothDevice device);

		/// <summary>Creates a service record from a dictionary.</summary>
		/// <param name="serviceDict">A dictionary describing the service record.</param>
		/// <param name="device">The remote device the service record belongs to, or <see langword="null" /> if it's a local service record.</param>
		[Export ("initWithServiceDictionary:device:")]
		NativeHandle Constructor (NSDictionary serviceDict, [NullAllowed] IOBluetoothDevice device);

		/// <summary>Gets the device this service record belongs to.</summary>
		/// <value>The remote device, or <see langword="null" /> if the service record is local.</value>
		[NullAllowed, Export ("device", ArgumentSemantic.Retain)]
		IOBluetoothDevice Device { get; }

		/// <summary>Gets the attributes of this service record.</summary>
		/// <value>A dictionary of service attributes, keyed by attribute ID.</value>
		[NullAllowed, Export ("attributes", ArgumentSemantic.Copy)]
		NSDictionary<NSNumber, IOBluetoothSdpServiceAttribute> Attributes { get; }

		/// <summary>Gets the data element for an attribute of this service record.</summary>
		/// <param name="attributeId">The ID of the attribute.</param>
		/// <returns>The data element of the attribute, or <see langword="null" /> if there's no such attribute.</returns>
		[return: NullAllowed]
		[Export ("getAttributeDataElement:")]
		IOBluetoothSdpDataElement GetAttributeDataElement (ushort attributeId);

		/// <summary>Gets the name of the service.</summary>
		/// <value>The service name, or <see langword="null" /> if the service record doesn't have one.</value>
		[NullAllowed, Export ("getServiceName")]
		string ServiceName { get; }

		/// <summary>Gets the RFCOMM channel ID of the service.</summary>
		/// <param name="rfcommChannelId">On return, the RFCOMM channel ID.</param>
		/// <returns>0 on success (<c>kIOReturnSuccess</c>), or an IOReturn error code if the service doesn't use RFCOMM.</returns>
		[Export ("getRFCOMMChannelID:")]
		int GetRfcommChannelId (out byte rfcommChannelId);

		/// <summary>Gets the L2CAP protocol/service multiplexer (PSM) of the service.</summary>
		/// <param name="psm">On return, the L2CAP PSM.</param>
		/// <returns>0 on success (<c>kIOReturnSuccess</c>), or an IOReturn error code if the service doesn't use L2CAP.</returns>
		[Export ("getL2CAPPSM:")]
		int GetL2capPsm (out ushort psm);

		/// <summary>Gets the handle of this service record.</summary>
		/// <param name="serviceRecordHandle">On return, the service record handle.</param>
		/// <returns>0 on success (<c>kIOReturnSuccess</c>), or an IOReturn error code if the handle is not available.</returns>
		[Export ("getServiceRecordHandle:")]
		int GetServiceRecordHandle (out uint serviceRecordHandle);

		/// <summary>Checks whether this service record contains the specified 16-bit UUID.</summary>
		/// <param name="uuid16">The 16-bit UUID to look for.</param>
		/// <returns><see langword="true" /> if the UUID is found in the service record; otherwise <see langword="false" />.</returns>
		[Export ("matchesUUID16:")]
		bool MatchesUuid16 (ushort uuid16);

		/// <summary>Checks whether this service record contains all the specified UUIDs.</summary>
		/// <param name="uuidArray">The UUIDs to look for.</param>
		/// <returns><see langword="true" /> if all the UUIDs are found in the service record; otherwise <see langword="false" />.</returns>
		[Export ("matchesUUIDArray:")]
		bool MatchesUuidArray (IOBluetoothSdpUuid [] uuidArray);

		/// <summary>Checks whether this service record matches a search pattern.</summary>
		/// <param name="searchArray">An array of UUIDs. Each element is an alternative: the service record matches if it contains at least one of the UUIDs.</param>
		/// <returns><see langword="true" /> if the service record matches the search pattern; otherwise <see langword="false" />.</returns>
		[Export ("matchesSearchArray:")]
		bool MatchesSearchArray (IOBluetoothSdpUuid [] searchArray);

		/// <summary>Checks whether this service record has at least one of the specified services.</summary>
		/// <param name="array">The UUIDs of the services to look for.</param>
		/// <returns><see langword="true" /> if the service record contains at least one of the UUIDs; otherwise <see langword="false" />.</returns>
		[Export ("hasServiceFromArray:")]
		bool HasServiceFromArray (IOBluetoothSdpUuid [] array);

		/// <summary>Gets the hands-free features supported by the service.</summary>
		/// <value>A bit mask of the supported hands-free features. This is only meaningful for hands-free service records.</value>
		[Export ("handsFreeSupportedFeatures")]
		ushort HandsFreeSupportedFeatures { get; }

		/// <summary>Gets the attributes of this service record, sorted by attribute ID.</summary>
		/// <value>The sorted array of service attributes.</value>
		[NullAllowed, Export ("sortedAttributes", ArgumentSemantic.Copy)]
		IOBluetoothSdpServiceAttribute [] SortedAttributes { get; }
	}

	/// <summary>An L2CAP (Logical Link Control and Adaptation Protocol) channel to a remote Bluetooth device.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (IOBluetoothObject), Name = "IOBluetoothL2CAPChannel")]
	[DisableDefaultCtor]
	interface IOBluetoothL2capChannel : NSPortDelegate {
		/// <summary>Registers for notifications when any L2CAP channel is opened.</summary>
		/// <param name="target">The object to notify.</param>
		/// <param name="selector">The selector to call on <paramref name="target" />.</param>
		/// <returns>A user notification object, which can be used to unregister, or <see langword="null" /> on failure.</returns>
		[Static]
		[Export ("registerForChannelOpenNotifications:selector:")]
		[return: NullAllowed]
		IOBluetoothUserNotification RegisterForChannelOpenNotifications (NSObject target, Selector selector);

		/// <summary>Registers for notifications when an L2CAP channel with the given PSM and direction is opened.</summary>
		/// <param name="target">The object to notify.</param>
		/// <param name="selector">The selector to call on <paramref name="target" />.</param>
		/// <param name="psm">The protocol/service multiplexer (PSM) of the channels to watch.</param>
		/// <param name="direction">The direction of the channels to watch.</param>
		/// <returns>A user notification object, which can be used to unregister, or <see langword="null" /> on failure.</returns>
		[Static]
		[Export ("registerForChannelOpenNotifications:selector:withPSM:direction:")]
		[return: NullAllowed]
		IOBluetoothUserNotification RegisterForChannelOpenNotifications (NSObject target, Selector selector, ushort psm, IOBluetoothUserNotificationChannelDirection direction);

		/// <summary>Gets the L2CAP channel with the given object ID.</summary>
		/// <param name="objectId">The object ID of the channel.</param>
		/// <returns>The channel, or <see langword="null" /> if there's no channel with that ID.</returns>
		[Static]
		[Export ("withObjectID:")]
		[return: NullAllowed]
		IOBluetoothL2capChannel Create (nuint objectId);

		/// <summary>Closes the channel.</summary>
		/// <returns>0 on success (<c>kIOReturnSuccess</c>); otherwise an IOReturn error code.</returns>
		[Export ("closeChannel")]
		int CloseChannel ();

		/// <summary>Gets the maximum transmission unit (MTU) for outgoing data.</summary>
		/// <value>The maximum size, in bytes, of a packet sent to the remote device.</value>
		[Export ("outgoingMTU")]
		ushort OutgoingMtu { get; }

		/// <summary>Gets the maximum transmission unit (MTU) for incoming data.</summary>
		/// <value>The maximum size, in bytes, of a packet received from the remote device.</value>
		[Export ("incomingMTU")]
		ushort IncomingMtu { get; }

		/// <summary>Asks the remote device to use a different outgoing MTU.</summary>
		/// <param name="remoteMtu">The MTU to request.</param>
		/// <returns>0 on success (<c>kIOReturnSuccess</c>); otherwise an IOReturn error code.</returns>
		[Export ("requestRemoteMTU:")]
		int RequestRemoteMtu (ushort remoteMtu);

		[Internal]
		[Export ("writeAsync:length:refcon:")]
		int _WriteAsync (IntPtr data, ushort length, IntPtr refcon);

		[Internal]
		[Export ("writeSync:length:")]
		int _WriteSync (IntPtr data, ushort length);

		/// <summary>Sets the delegate that receives channel events.</summary>
		/// <param name="channelDelegate">The delegate, or <see langword="null" /> to remove the current delegate.</param>
		/// <returns>0 on success (<c>kIOReturnSuccess</c>); otherwise an IOReturn error code.</returns>
		[Export ("setDelegate:")]
		int SetDelegate ([NullAllowed] NSObject channelDelegate);

		/// <summary>Sets the delegate that receives channel events, and the channel configuration.</summary>
		/// <param name="channelDelegate">The delegate, or <see langword="null" /> to remove the current delegate.</param>
		/// <param name="channelConfiguration">A dictionary with the channel configuration, or <see langword="null" /> to use the default configuration.</param>
		/// <returns>0 on success (<c>kIOReturnSuccess</c>); otherwise an IOReturn error code.</returns>
		[Export ("setDelegate:withConfiguration:")]
		int SetDelegate ([NullAllowed] NSObject channelDelegate, [NullAllowed] NSDictionary channelConfiguration);

		/// <summary>Gets the delegate that receives channel events.</summary>
		/// <value>The delegate, or <see langword="null" /> if none is set.</value>
		[NullAllowed, Export ("delegate")]
		NSObject WeakDelegate { get; }

		/// <summary>Gets the remote device this channel is connected to.</summary>
		/// <value>The remote device.</value>
		[NullAllowed, Export ("device", ArgumentSemantic.Retain)]
		IOBluetoothDevice Device { get; }

		/// <summary>Gets the object ID of the channel.</summary>
		/// <value>An ID that identifies the channel; it can be passed to <c>Create</c> to get the channel again.</value>
		[Export ("objectID", ArgumentSemantic.Assign)]
		nuint ObjectId { get; }

		/// <summary>Gets the protocol/service multiplexer (PSM) of the channel.</summary>
		/// <value>The L2CAP PSM.</value>
		[Export ("PSM", ArgumentSemantic.Assign)]
		ushort Psm { get; }

		/// <summary>Gets the local channel ID.</summary>
		/// <value>The channel ID on the local side of the connection.</value>
		[Export ("localChannelID", ArgumentSemantic.Assign)]
		ushort LocalChannelId { get; }

		/// <summary>Gets the remote channel ID.</summary>
		/// <value>The channel ID on the remote side of the connection.</value>
		[Export ("remoteChannelID", ArgumentSemantic.Assign)]
		ushort RemoteChannelId { get; }

		/// <summary>Gets whether the channel was opened by the remote device.</summary>
		/// <value><see langword="true" /> if the remote device opened the channel; <see langword="false" /> if it was opened locally.</value>
		[Export ("isIncoming")]
		bool IsIncoming { get; }

		/// <summary>Registers for a notification when this channel is closed.</summary>
		/// <param name="observer">The object to notify.</param>
		/// <param name="selector">The selector to call on <paramref name="observer" />.</param>
		/// <returns>A user notification object, which can be used to unregister, or <see langword="null" /> on failure.</returns>
		[Export ("registerForChannelCloseNotification:selector:")]
		[return: NullAllowed]
		IOBluetoothUserNotification RegisterForChannelCloseNotification (NSObject observer, Selector selector);

		/// <summary>Notification posted when an L2CAP channel is published.</summary>
		/// <value>The notification name.</value>
		[Notification]
		[Field ("IOBluetoothL2CAPChannelPublishedNotification", "IOBluetooth")]
		NSString PublishedNotification { get; }

		/// <summary>Notification posted when an L2CAP channel is terminated.</summary>
		/// <value>The notification name.</value>
		[Notification]
		[Field ("IOBluetoothL2CAPChannelTerminatedNotification", "IOBluetooth")]
		NSString TerminatedNotification { get; }
	}

	interface IIOBluetoothL2capChannelDelegate { }

	/// <summary>Delegate that receives events from an L2CAP channel.</summary>
	[NoMacCatalyst]
	[Protocol (BackwardsCompatibleCodeGeneration = false, Name = "IOBluetoothL2CAPChannelDelegate"), Model]
	[BaseType (typeof (NSObject))]
	interface IOBluetoothL2capChannelDelegate {
		/// <summary>Called when data is received on the channel.</summary>
		/// <param name="l2capChannel">The channel that received the data.</param>
		/// <param name="dataPointer">A pointer to the received data.</param>
		/// <param name="dataLength">The length of the received data, in bytes.</param>
		[Export ("l2capChannelData:data:length:")]
		void ChannelData (IOBluetoothL2capChannel l2capChannel, IntPtr dataPointer, nuint dataLength);

		/// <summary>Called when opening the channel has finished.</summary>
		/// <param name="l2capChannel">The channel being opened.</param>
		/// <param name="error">0 if the channel was opened successfully; otherwise an IOReturn error code.</param>
		[Export ("l2capChannelOpenComplete:status:")]
		void ChannelOpenComplete (IOBluetoothL2capChannel l2capChannel, int error);

		/// <summary>Called when the channel has been closed.</summary>
		/// <param name="l2capChannel">The channel that was closed.</param>
		[Export ("l2capChannelClosed:")]
		void ChannelClosed (IOBluetoothL2capChannel l2capChannel);

		/// <summary>Called when the channel has been reconfigured, for instance when the MTU changed.</summary>
		/// <param name="l2capChannel">The channel that was reconfigured.</param>
		[Export ("l2capChannelReconfigured:")]
		void ChannelReconfigured (IOBluetoothL2capChannel l2capChannel);

		/// <summary>Called when an asynchronous write has finished.</summary>
		/// <param name="l2capChannel">The channel the data was written to.</param>
		/// <param name="refcon">The reference value passed to the write call.</param>
		/// <param name="error">0 if the write succeeded; otherwise an IOReturn error code.</param>
		[Export ("l2capChannelWriteComplete:refcon:status:")]
		void ChannelWriteComplete (IOBluetoothL2capChannel l2capChannel, IntPtr refcon, int error);

		/// <summary>Called when space becomes available in the channel's transmit queue, after a write was rejected because the queue was full.</summary>
		/// <param name="l2capChannel">The channel with available queue space.</param>
		[Export ("l2capChannelQueueSpaceAvailable:")]
		void ChannelQueueSpaceAvailable (IOBluetoothL2capChannel l2capChannel);
	}

	/// <summary>An RFCOMM channel (a serial-port emulation over Bluetooth) to a remote Bluetooth device.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (IOBluetoothObject), Name = "IOBluetoothRFCOMMChannel")]
	[DisableDefaultCtor]
	interface IOBluetoothRfcommChannel : NSPortDelegate, NSStreamDelegate {
		/// <summary>Registers for notifications when any RFCOMM channel is opened.</summary>
		/// <param name="target">The object to notify.</param>
		/// <param name="selector">The selector to call on <paramref name="target" />.</param>
		/// <returns>A user notification object, which can be used to unregister, or <see langword="null" /> on failure.</returns>
		[Static]
		[Export ("registerForChannelOpenNotifications:selector:")]
		[return: NullAllowed]
		IOBluetoothUserNotification RegisterForChannelOpenNotifications (NSObject target, Selector selector);

		/// <summary>Registers for notifications when an RFCOMM channel with the given channel ID and direction is opened.</summary>
		/// <param name="target">The object to notify.</param>
		/// <param name="selector">The selector to call on <paramref name="target" />.</param>
		/// <param name="channelId">The RFCOMM channel ID of the channels to watch.</param>
		/// <param name="direction">The direction of the channels to watch.</param>
		/// <returns>A user notification object, which can be used to unregister, or <see langword="null" /> on failure.</returns>
		[Static]
		[Export ("registerForChannelOpenNotifications:selector:withChannelID:direction:")]
		[return: NullAllowed]
		IOBluetoothUserNotification RegisterForChannelOpenNotifications (NSObject target, Selector selector, byte channelId, IOBluetoothUserNotificationChannelDirection direction);

		/// <summary>Gets the RFCOMM channel with the given object ID.</summary>
		/// <param name="objectId">The object ID of the channel.</param>
		/// <returns>The channel, or <see langword="null" /> if there's no channel with that ID.</returns>
		[Static]
		[Export ("withObjectID:")]
		[return: NullAllowed]
		IOBluetoothRfcommChannel Create (nuint objectId);

		/// <summary>Closes the channel.</summary>
		/// <returns>0 on success (<c>kIOReturnSuccess</c>); otherwise an IOReturn error code.</returns>
		[Export ("closeChannel")]
		int CloseChannel ();

		/// <summary>Gets whether the channel is open.</summary>
		/// <value><see langword="true" /> if the channel is open; otherwise <see langword="false" />.</value>
		[Export ("isOpen")]
		bool IsOpen { get; }

		/// <summary>Gets the maximum transmission unit (MTU) of the channel.</summary>
		/// <value>The maximum size, in bytes, of a packet that can be sent on the channel.</value>
		[Export ("getMTU")]
		ushort Mtu { get; }

		/// <summary>Gets whether the remote device has paused transmission on the channel.</summary>
		/// <value><see langword="true" /> if transmission is paused (flow control is on); otherwise <see langword="false" />.</value>
		[Export ("isTransmissionPaused")]
		bool IsTransmissionPaused { get; }

		[Internal]
		[Export ("writeAsync:length:refcon:")]
		int _WriteAsync (IntPtr data, ushort length, IntPtr refcon);

		[Internal]
		[Export ("writeSync:length:")]
		int _WriteSync (IntPtr data, ushort length);

		/// <summary>Sets the serial port parameters of the channel.</summary>
		/// <param name="speed">The baud rate.</param>
		/// <param name="dataBits">The number of data bits (5 to 8).</param>
		/// <param name="parity">The parity type.</param>
		/// <param name="stopBits">The number of stop bits (1 or 2).</param>
		/// <returns>0 on success (<c>kIOReturnSuccess</c>); otherwise an IOReturn error code.</returns>
		[Export ("setSerialParameters:dataBits:parity:stopBits:")]
		int SetSerialParameters (uint speed, byte dataBits, BluetoothRfcommParityType parity, byte stopBits);

		/// <summary>Sends a line status (error) notification to the remote device.</summary>
		/// <param name="lineStatus">The line status to send.</param>
		/// <returns>0 on success (<c>kIOReturnSuccess</c>); otherwise an IOReturn error code.</returns>
		[Export ("sendRemoteLineStatus:")]
		int SendRemoteLineStatus (BluetoothRfcommLineStatus lineStatus);

		/// <summary>Sets the delegate that receives channel events.</summary>
		/// <param name="channelDelegate">The delegate, or <see langword="null" /> to remove the current delegate.</param>
		/// <returns>0 on success (<c>kIOReturnSuccess</c>); otherwise an IOReturn error code.</returns>
		[Export ("setDelegate:")]
		int SetDelegate ([NullAllowed] NSObject channelDelegate);

		/// <summary>Gets the delegate that receives channel events.</summary>
		/// <value>The delegate, or <see langword="null" /> if none is set.</value>
		[NullAllowed, Export ("delegate")]
		NSObject WeakDelegate { get; }

		/// <summary>Gets the RFCOMM channel ID.</summary>
		/// <value>The RFCOMM channel ID.</value>
		[Export ("getChannelID")]
		byte ChannelId { get; }

		/// <summary>Gets whether the channel was opened by the remote device.</summary>
		/// <value><see langword="true" /> if the remote device opened the channel; <see langword="false" /> if it was opened locally.</value>
		[Export ("isIncoming")]
		bool IsIncoming { get; }

		/// <summary>Gets the remote device this channel is connected to.</summary>
		/// <value>The remote device.</value>
		[NullAllowed, Export ("getDevice")]
		IOBluetoothDevice Device { get; }

		/// <summary>Gets the object ID of the channel.</summary>
		/// <value>An ID that identifies the channel; it can be passed to <c>Create</c> to get the channel again.</value>
		[Export ("getObjectID")]
		nuint ObjectId { get; }

		/// <summary>Registers for a notification when this channel is closed.</summary>
		/// <param name="observer">The object to notify.</param>
		/// <param name="selector">The selector to call on <paramref name="observer" />.</param>
		/// <returns>A user notification object, which can be used to unregister, or <see langword="null" /> on failure.</returns>
		[Export ("registerForChannelCloseNotification:selector:")]
		[return: NullAllowed]
		IOBluetoothUserNotification RegisterForChannelCloseNotification (NSObject observer, Selector selector);
	}

	interface IIOBluetoothRfcommChannelDelegate { }

	/// <summary>Delegate that receives events from an RFCOMM channel.</summary>
	[NoMacCatalyst]
	[Protocol (BackwardsCompatibleCodeGeneration = false, Name = "IOBluetoothRFCOMMChannelDelegate"), Model]
	[BaseType (typeof (NSObject))]
	interface IOBluetoothRfcommChannelDelegate {
		/// <summary>Called when data is received on the channel.</summary>
		/// <param name="rfcommChannel">The channel that received the data.</param>
		/// <param name="dataPointer">A pointer to the received data.</param>
		/// <param name="dataLength">The length of the received data, in bytes.</param>
		[Export ("rfcommChannelData:data:length:")]
		void ChannelData (IOBluetoothRfcommChannel rfcommChannel, IntPtr dataPointer, nuint dataLength);

		/// <summary>Called when opening the channel has finished.</summary>
		/// <param name="rfcommChannel">The channel being opened.</param>
		/// <param name="error">0 if the channel was opened successfully; otherwise an IOReturn error code.</param>
		[Export ("rfcommChannelOpenComplete:status:")]
		void ChannelOpenComplete (IOBluetoothRfcommChannel rfcommChannel, int error);

		/// <summary>Called when the channel has been closed.</summary>
		/// <param name="rfcommChannel">The channel that was closed.</param>
		[Export ("rfcommChannelClosed:")]
		void ChannelClosed (IOBluetoothRfcommChannel rfcommChannel);

		/// <summary>Called when the control signals (such as DTR, RTS, CTS or DCD) of the channel changed.</summary>
		/// <param name="rfcommChannel">The channel whose control signals changed.</param>
		[Export ("rfcommChannelControlSignalsChanged:")]
		void ChannelControlSignalsChanged (IOBluetoothRfcommChannel rfcommChannel);

		/// <summary>Called when the flow control state of the channel changed.</summary>
		/// <param name="rfcommChannel">The channel whose flow control state changed.</param>
		[Export ("rfcommChannelFlowControlChanged:")]
		void ChannelFlowControlChanged (IOBluetoothRfcommChannel rfcommChannel);

		/// <summary>Called when an asynchronous write has finished.</summary>
		/// <param name="rfcommChannel">The channel the data was written to.</param>
		/// <param name="refcon">The reference value passed to the write call.</param>
		/// <param name="error">0 if the write succeeded; otherwise an IOReturn error code.</param>
		[Export ("rfcommChannelWriteComplete:refcon:status:")]
		void ChannelWriteComplete (IOBluetoothRfcommChannel rfcommChannel, IntPtr refcon, int error);

		/// <summary>Called when an asynchronous write has finished, and reports how many bytes were written.</summary>
		/// <param name="rfcommChannel">The channel the data was written to.</param>
		/// <param name="refcon">The reference value passed to the write call.</param>
		/// <param name="error">0 if the write succeeded; otherwise an IOReturn error code.</param>
		/// <param name="length">The number of bytes that were written.</param>
		[Export ("rfcommChannelWriteComplete:refcon:status:bytesWritten:")]
		void ChannelWriteComplete (IOBluetoothRfcommChannel rfcommChannel, IntPtr refcon, int error, nuint length);

		/// <summary>Called when space becomes available in the channel's transmit queue, after a write was rejected because the queue was full.</summary>
		/// <param name="rfcommChannel">The channel with available queue space.</param>
		[Export ("rfcommChannelQueueSpaceAvailable:")]
		void ChannelQueueSpaceAvailable (IOBluetoothRfcommChannel rfcommChannel);
	}

	/// <summary>Names of the indicators that a Hands-Free device reports and that an audio gateway can set.</summary>
	[NoMacCatalyst]
	enum IOBluetoothHandsFreeIndicator {
		/// <summary>Indicates whether cellular service is available.</summary>
		[Field ("IOBluetoothHandsFreeIndicatorService", "IOBluetooth")]
		Service,

		/// <summary>Indicates whether a call is active.</summary>
		[Field ("IOBluetoothHandsFreeIndicatorCall", "IOBluetooth")]
		Call,

		/// <summary>Indicates the state of call setup (for instance an incoming or outgoing call that has not been answered yet).</summary>
		[Field ("IOBluetoothHandsFreeIndicatorCallSetup", "IOBluetooth")]
		CallSetup,

		/// <summary>Indicates the call hold state.</summary>
		[Field ("IOBluetoothHandsFreeIndicatorCallHeld", "IOBluetooth")]
		CallHeld,

		/// <summary>Indicates the signal strength.</summary>
		[Field ("IOBluetoothHandsFreeIndicatorSignal", "IOBluetooth")]
		Signal,

		/// <summary>Indicates whether the phone is roaming.</summary>
		[Field ("IOBluetoothHandsFreeIndicatorRoam", "IOBluetooth")]
		Roam,

		/// <summary>Indicates the battery charge level.</summary>
		[Field ("IOBluetoothHandsFreeIndicatorBattChg", "IOBluetooth")]
		BatteryCharge,
	}

	// The keys of the dictionary passed to IOBluetoothHandsFreeDeviceDelegate.CurrentCall.
	/// <summary>Keys of the dictionary that describes a call, as passed to the current call callback.</summary>
	[NoMacCatalyst]
	[Static]
	interface IOBluetoothHandsFreeCallKeys {
		/// <summary>Key for the index of the call.</summary>
		/// <value>The key for the call index.</value>
		[Field ("IOBluetoothHandsFreeCallIndex", "IOBluetooth")]
		NSString Index { get; }

		/// <summary>Key for the direction of the call (mobile originated or mobile terminated).</summary>
		/// <value>The key for the call direction.</value>
		[Field ("IOBluetoothHandsFreeCallDirection", "IOBluetooth")]
		NSString Direction { get; }

		/// <summary>Key for the status of the call (for instance active, held, dialing or incoming).</summary>
		/// <value>The key for the call status.</value>
		[Field ("IOBluetoothHandsFreeCallStatus", "IOBluetooth")]
		NSString Status { get; }

		/// <summary>Key for the mode of the call (voice, data or fax).</summary>
		/// <value>The key for the call mode.</value>
		[Field ("IOBluetoothHandsFreeCallMode", "IOBluetooth")]
		NSString Mode { get; }

		/// <summary>Key for whether the call is part of a multiparty (conference) call.</summary>
		/// <value>The key for the multiparty flag.</value>
		[Field ("IOBluetoothHandsFreeCallMultiparty", "IOBluetooth")]
		NSString Multiparty { get; }

		/// <summary>Key for the phone number of the call.</summary>
		/// <value>The key for the call number.</value>
		[Field ("IOBluetoothHandsFreeCallNumber", "IOBluetooth")]
		NSString Number { get; }

		/// <summary>Key for the address type of the phone number.</summary>
		/// <value>The key for the number type.</value>
		[Field ("IOBluetoothHandsFreeCallType", "IOBluetooth")]
		NSString Type { get; }

		/// <summary>Key for the name associated with the call, if any.</summary>
		/// <value>The key for the call name.</value>
		[Field ("IOBluetoothHandsFreeCallName", "IOBluetooth")]
		NSString Name { get; }
	}

	// The keys of the dictionary passed to IOBluetoothHandsFreeDeviceDelegate.IncomingSms.
	/// <summary>Keys of the dictionary that describes an SMS message (in PDU format), as passed to the incoming SMS callback.</summary>
	[NoMacCatalyst]
	[Static]
	interface IOBluetoothSmsPduKeys {
		/// <summary>Key for the address of the service center.</summary>
		/// <value>The key for the service center address.</value>
		[Field ("IOBluetoothPDUServicCenterAddress", "IOBluetooth")]
		NSString ServiceCenterAddress { get; }

		/// <summary>Key for the address type of the service center.</summary>
		/// <value>The key for the service center address type.</value>
		[Field ("IOBluetoothPDUServiceCenterAddressType", "IOBluetooth")]
		NSString ServiceCenterAddressType { get; }

		/// <summary>Key for the type of the PDU.</summary>
		/// <value>The key for the PDU type.</value>
		[Field ("IOBluetoothPDUType", "IOBluetooth")]
		NSString Type { get; }

		/// <summary>Key for the address of the sender of the message.</summary>
		/// <value>The key for the originating address.</value>
		[Field ("IOBluetoothPDUOriginatingAddress", "IOBluetooth")]
		NSString OriginatingAddress { get; }

		/// <summary>Key for the address type of the sender of the message.</summary>
		/// <value>The key for the originating address type.</value>
		[Field ("IOBluetoothPDUOriginatingAddressType", "IOBluetooth")]
		NSString OriginatingAddressType { get; }

		/// <summary>Key for the protocol identifier of the message.</summary>
		/// <value>The key for the protocol identifier.</value>
		[Field ("IOBluetoothPDUProtocolID", "IOBluetooth")]
		NSString ProtocolId { get; }

		/// <summary>Key for the time stamp of the message.</summary>
		/// <value>The key for the time stamp.</value>
		[Field ("IOBluetoothPDUTimestamp", "IOBluetooth")]
		NSString Timestamp { get; }

		/// <summary>Key for the character encoding of the message.</summary>
		/// <value>The key for the encoding.</value>
		[Field ("IOBluetoothPDUEncoding", "IOBluetooth")]
		NSString Encoding { get; }

		/// <summary>Key for the user data (the text) of the message.</summary>
		/// <value>The key for the user data.</value>
		[Field ("IOBluetoothPDUUserData", "IOBluetooth")]
		NSString UserData { get; }
	}

	interface IIOBluetoothHandsFreeDelegate { }

	/// <summary>Delegate that receives connection events from a Hands-Free object.</summary>
	[NoMacCatalyst]
	[Protocol (BackwardsCompatibleCodeGeneration = false), Model]
	[BaseType (typeof (NSObject))]
	interface IOBluetoothHandsFreeDelegate {
		/// <summary>Called when the service level connection has been established.</summary>
		/// <param name="device">The Hands-Free object that raised the event.</param>
		/// <param name="status">The IOReturn status of the connection attempt. 0 (kIOReturnSuccess) indicates success.</param>
		[Export ("handsFree:connected:")]
		void Connected (IOBluetoothHandsFree device, [BindAs (typeof (int))] NSNumber status);

		/// <summary>Called when the service level connection has been closed.</summary>
		/// <param name="device">The Hands-Free object that raised the event.</param>
		/// <param name="status">The IOReturn status of the disconnection. 0 (kIOReturnSuccess) indicates success.</param>
		[Export ("handsFree:disconnected:")]
		void Disconnected (IOBluetoothHandsFree device, [BindAs (typeof (int))] NSNumber status);

		/// <summary>Called when the SCO (audio) connection has been opened.</summary>
		/// <param name="device">The Hands-Free object that raised the event.</param>
		/// <param name="status">The IOReturn status of the connection attempt. 0 (kIOReturnSuccess) indicates success.</param>
		[Export ("handsFree:scoConnectionOpened:")]
		void ScoConnectionOpened (IOBluetoothHandsFree device, [BindAs (typeof (int))] NSNumber status);

		/// <summary>Called when the SCO (audio) connection has been closed.</summary>
		/// <param name="device">The Hands-Free object that raised the event.</param>
		/// <param name="status">The IOReturn status of the disconnection. 0 (kIOReturnSuccess) indicates success.</param>
		[Export ("handsFree:scoConnectionClosed:")]
		void ScoConnectionClosed (IOBluetoothHandsFree device, [BindAs (typeof (int))] NSNumber status);
	}

	/// <summary>Base class for Hands-Free Profile objects. It manages the connection, the audio connection, the volume and the supported features.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface IOBluetoothHandsFree {
		/// <summary>Gets or sets the features that this object supports, as a bit mask.</summary>
		/// <value>The bit mask of supported features.</value>
		[Export ("supportedFeatures")]
		uint SupportedFeatures { get; set; }

		/// <summary>Gets or sets the input (microphone) volume.</summary>
		/// <value>The input volume, between 0 and 1.</value>
		[Export ("inputVolume")]
		float InputVolume { get; set; }

		/// <summary>Gets or sets whether the input (microphone) is muted.</summary>
		/// <value><see langword="true" /> if the input is muted; otherwise <see langword="false" />.</value>
		[Export ("inputMuted")]
		bool InputMuted { [Bind ("isInputMuted")] get; set; }

		/// <summary>Gets or sets the output (speaker) volume.</summary>
		/// <value>The output volume, between 0 and 1.</value>
		[Export ("outputVolume")]
		float OutputVolume { get; set; }

		/// <summary>Gets or sets whether the output (speaker) is muted.</summary>
		/// <value><see langword="true" /> if the output is muted; otherwise <see langword="false" />.</value>
		[Export ("outputMuted")]
		bool OutputMuted { [Bind ("isOutputMuted")] get; set; }

		/// <summary>Gets the Bluetooth device this object is connected to.</summary>
		/// <value>The remote Bluetooth device.</value>
		[Export ("device", ArgumentSemantic.Retain)]
		IOBluetoothDevice Device { get; }

		/// <summary>Gets the features supported by the remote device, as a bit mask.</summary>
		/// <value>The bit mask of features supported by the remote device.</value>
		[Export ("deviceSupportedFeatures")]
		uint DeviceSupportedFeatures { get; }

		/// <summary>Gets the SMS services supported by the remote device, as a bit mask.</summary>
		/// <value>The bit mask of SMS services supported by the remote device.</value>
		[Export ("deviceSupportedSMSServices")]
		uint DeviceSupportedSmsServices { get; }

		/// <summary>Gets the call hold modes supported by the remote device, as a bit mask.</summary>
		/// <value>The bit mask of call hold modes supported by the remote device.</value>
		[Export ("deviceCallHoldModes")]
		uint DeviceCallHoldModes { get; }

		/// <summary>Gets the current SMS mode.</summary>
		/// <value>The current SMS mode.</value>
		[Export ("SMSMode")]
		IOBluetoothSmsMode SmsMode { get; }

		/// <summary>Gets whether SMS support is enabled.</summary>
		/// <value><see langword="true" /> if SMS support is enabled; otherwise <see langword="false" />.</value>
		[Export ("SMSEnabled")]
		bool SmsEnabled { [Bind ("isSMSEnabled")] get; }

		/// <summary>Gets or sets the strongly typed delegate that receives events from this object.</summary>
		/// <value>The delegate, or <see langword="null" />.</value>
		[NullAllowed, Wrap ("WeakDelegate")]
		IIOBluetoothHandsFreeDelegate Delegate { get; set; }

		/// <summary>Gets or sets the weakly typed delegate that receives events from this object.</summary>
		/// <value>The delegate, or <see langword="null" />.</value>
		[NullAllowed, Export ("delegate", ArgumentSemantic.Assign)]
		NSObject WeakDelegate { get; set; }

		[Internal]
		[Export ("indicator:")]
		int _GetIndicator (NSString indicatorName);

		[Internal]
		[Export ("setIndicator:value:")]
		void _SetIndicator (NSString indicatorName, int value);

		/// <summary>Creates a new Hands-Free object for the specified device.</summary>
		/// <param name="device">The remote Bluetooth device.</param>
		/// <param name="delegateObject">The delegate that receives events, or <see langword="null" />.</param>
		[Export ("initWithDevice:delegate:")]
		NativeHandle Constructor (IOBluetoothDevice device, [NullAllowed] IIOBluetoothHandsFreeDelegate delegateObject);

		/// <summary>Opens the service level connection to the remote device.</summary>
		[Export ("connect")]
		void Connect ();

		/// <summary>Closes the service level connection to the remote device.</summary>
		[Export ("disconnect")]
		void Disconnect ();

		/// <summary>Gets whether the service level connection is open.</summary>
		/// <value><see langword="true" /> if the service level connection is open; otherwise <see langword="false" />.</value>
		[Export ("connected")]
		bool Connected { [Bind ("isConnected")] get; }

		/// <summary>Opens the SCO (audio) connection to the remote device.</summary>
		[Export ("connectSCO")]
		void ConnectSco ();

		/// <summary>Closes the SCO (audio) connection to the remote device.</summary>
		[Export ("disconnectSCO")]
		void DisconnectSco ();

		/// <summary>Gets whether the SCO (audio) connection is open.</summary>
		/// <value><see langword="true" /> if the SCO connection is open; otherwise <see langword="false" />.</value>
		[Export ("isSCOConnected")]
		bool IsScoConnected { get; }
	}

	interface IIOBluetoothHandsFreeAudioGatewayDelegate { }

	/// <summary>Delegate that receives events from a Hands-Free audio gateway.</summary>
	[NoMacCatalyst]
	[Protocol (BackwardsCompatibleCodeGeneration = false), Model]
	[BaseType (typeof (NSObject))]
	interface IOBluetoothHandsFreeAudioGatewayDelegate : IOBluetoothHandsFreeDelegate {
		/// <summary>Called when the Hands-Free device asks to hang up the current call.</summary>
		/// <param name="device">The audio gateway that raised the event.</param>
		/// <param name="hangup">The value sent with the hang-up request.</param>
		[Export ("handsFree:hangup:")]
		void Hangup (IOBluetoothHandsFreeAudioGateway device, [BindAs (typeof (int))] NSNumber hangup);

		/// <summary>Called when the Hands-Free device asks to redial the last number.</summary>
		/// <param name="device">The audio gateway that raised the event.</param>
		/// <param name="redial">The value sent with the redial request.</param>
		[Export ("handsFree:redial:")]
		void Redial (IOBluetoothHandsFreeAudioGateway device, [BindAs (typeof (int))] NSNumber redial);
	}

	/// <summary>Implements the audio gateway role of the Hands-Free Profile (the side that, for instance, acts as a phone).</summary>
	[NoMacCatalyst]
	[BaseType (typeof (IOBluetoothHandsFree))]
	[DisableDefaultCtor]
	interface IOBluetoothHandsFreeAudioGateway {
		/// <summary>Creates a new audio gateway for the specified device.</summary>
		/// <param name="device">The remote Bluetooth device.</param>
		/// <param name="delegateObject">The delegate that receives events, or <see langword="null" />.</param>
		[Export ("initWithDevice:delegate:")]
		NativeHandle Constructor (IOBluetoothDevice device, [NullAllowed] IIOBluetoothHandsFreeAudioGatewayDelegate delegateObject);

		/// <summary>Creates an indicator that is reported to the Hands-Free device.</summary>
		/// <param name="indicatorName">The name of the indicator.</param>
		/// <param name="minValue">The minimum value of the indicator.</param>
		/// <param name="maxValue">The maximum value of the indicator.</param>
		/// <param name="currentValue">The initial value of the indicator.</param>
		[Export ("createIndicator:min:max:currentValue:")]
		void CreateIndicator (string indicatorName, int minValue, int maxValue, int currentValue);

		/// <summary>Processes an AT command received from the Hands-Free device.</summary>
		/// <param name="atCommand">The AT command to process.</param>
		[Export ("processATCommand:")]
		void ProcessAtCommand (string atCommand);

		/// <summary>Sends an "OK" response to the Hands-Free device.</summary>
		[Export ("sendOKResponse")]
		void SendOkResponse ();

		/// <summary>Sends a response to the Hands-Free device.</summary>
		/// <param name="response">The response to send.</param>
		[Export ("sendResponse:")]
		void SendResponse (string response);

		/// <summary>Sends a response to the Hands-Free device, optionally followed by an "OK" response.</summary>
		/// <param name="response">The response to send.</param>
		/// <param name="withOk"><see langword="true" /> to also send an "OK" response after the response; otherwise <see langword="false" />.</param>
		[Export ("sendResponse:withOK:")]
		void SendResponse (string response, bool withOk);
	}

	interface IIOBluetoothHandsFreeDeviceDelegate { }

	/// <summary>Delegate that receives events from a Hands-Free device.</summary>
	[NoMacCatalyst]
	[Protocol (BackwardsCompatibleCodeGeneration = false), Model]
	[BaseType (typeof (NSObject))]
	interface IOBluetoothHandsFreeDeviceDelegate : IOBluetoothHandsFreeDelegate {
		/// <summary>Called when the availability of cellular service changes.</summary>
		/// <param name="device">The Hands-Free device that raised the event.</param>
		/// <param name="isServiceAvailable"><see langword="true" /> if service is available; otherwise <see langword="false" />.</param>
		[Export ("handsFree:isServiceAvailable:")]
		void IsServiceAvailable (IOBluetoothHandsFreeDevice device, [BindAs (typeof (bool))] NSNumber isServiceAvailable);

		/// <summary>Called when a call becomes active or ends.</summary>
		/// <param name="device">The Hands-Free device that raised the event.</param>
		/// <param name="isCallActive"><see langword="true" /> if a call is active; otherwise <see langword="false" />.</param>
		[Export ("handsFree:isCallActive:")]
		void IsCallActive (IOBluetoothHandsFreeDevice device, [BindAs (typeof (bool))] NSNumber isCallActive);

		/// <summary>Called when the call setup state changes.</summary>
		/// <param name="device">The Hands-Free device that raised the event.</param>
		/// <param name="callSetupMode">The new call setup state: 0 for no call setup in progress, 1 for an incoming call, 2 for an outgoing call, and 3 for an outgoing call that is ringing at the remote end.</param>
		[Export ("handsFree:callSetupMode:")]
		void CallSetupMode (IOBluetoothHandsFreeDevice device, [BindAs (typeof (int))] NSNumber callSetupMode);

		/// <summary>Called when the call hold state changes.</summary>
		/// <param name="device">The Hands-Free device that raised the event.</param>
		/// <param name="callHoldState">The new call hold state: 0 for no held calls, 1 for a held call together with an active call, and 2 for a held call without an active call.</param>
		[Export ("handsFree:callHoldState:")]
		void CallHoldState (IOBluetoothHandsFreeDevice device, [BindAs (typeof (int))] NSNumber callHoldState);

		/// <summary>Called when the signal strength changes.</summary>
		/// <param name="device">The Hands-Free device that raised the event.</param>
		/// <param name="signalStrength">The new signal strength, from 0 to 5.</param>
		[Export ("handsFree:signalStrength:")]
		void SignalStrength (IOBluetoothHandsFreeDevice device, [BindAs (typeof (int))] NSNumber signalStrength);

		/// <summary>Called when the roaming state changes.</summary>
		/// <param name="device">The Hands-Free device that raised the event.</param>
		/// <param name="isRoaming"><see langword="true" /> if the phone is roaming; otherwise <see langword="false" />.</param>
		[Export ("handsFree:isRoaming:")]
		void IsRoaming (IOBluetoothHandsFreeDevice device, [BindAs (typeof (bool))] NSNumber isRoaming);

		/// <summary>Called when the battery charge level changes.</summary>
		/// <param name="device">The Hands-Free device that raised the event.</param>
		/// <param name="batteryCharge">The new battery charge level, from 0 to 5.</param>
		[Export ("handsFree:batteryCharge:")]
		void BatteryCharge (IOBluetoothHandsFreeDevice device, [BindAs (typeof (int))] NSNumber batteryCharge);

		/// <summary>Called when there is an incoming call.</summary>
		/// <param name="device">The Hands-Free device that raised the event.</param>
		/// <param name="number">The phone number of the caller.</param>
		[Export ("handsFree:incomingCallFrom:")]
		void IncomingCallFrom (IOBluetoothHandsFreeDevice device, string number);

		/// <summary>Called each time the phone rings for an incoming call.</summary>
		/// <param name="device">The Hands-Free device that raised the event.</param>
		/// <param name="ringAttempt">The number of the ring attempt.</param>
		[Export ("handsFree:ringAttempt:")]
		void RingAttempt (IOBluetoothHandsFreeDevice device, [BindAs (typeof (int))] NSNumber ringAttempt);

		/// <summary>Called with the description of a call, in response to a request for the current call list.</summary>
		/// <param name="device">The Hands-Free device that raised the event.</param>
		/// <param name="currentCall">A dictionary that describes the call. The keys are defined in <c>IOBluetoothHandsFreeCallKeys</c>.</param>
		[Export ("handsFree:currentCall:")]
		void CurrentCall (IOBluetoothHandsFreeDevice device, NSDictionary currentCall);

		/// <summary>Called with the subscriber number, in response to a request for it.</summary>
		/// <param name="device">The Hands-Free device that raised the event.</param>
		/// <param name="subscriberNumber">The subscriber number.</param>
		[Export ("handsFree:subscriberNumber:")]
		void SubscriberNumber (IOBluetoothHandsFreeDevice device, string subscriberNumber);

		/// <summary>Called when an SMS message has been received.</summary>
		/// <param name="device">The Hands-Free device that raised the event.</param>
		/// <param name="sms">A dictionary that describes the message. The keys are defined in <c>IOBluetoothSmsPduKeys</c>.</param>
		[Export ("handsFree:incomingSMS:")]
		void IncomingSms (IOBluetoothHandsFreeDevice device, NSDictionary sms);

		/// <summary>Called when the remote device sends a result code that was not handled otherwise.</summary>
		/// <param name="device">The Hands-Free device that raised the event.</param>
		/// <param name="resultCode">The unhandled result code.</param>
		[Export ("handsFree:unhandledResultCode:")]
		void UnhandledResultCode (IOBluetoothHandsFreeDevice device, string resultCode);
	}

	/// <summary>Implements the Hands-Free device role of the Hands-Free Profile (for instance a headset or a car kit that controls a phone).</summary>
	[NoMacCatalyst]
	[BaseType (typeof (IOBluetoothHandsFree))]
	[DisableDefaultCtor]
	interface IOBluetoothHandsFreeDevice {
		/// <summary>Creates a new Hands-Free device for the specified remote device.</summary>
		/// <param name="device">The remote Bluetooth device (the audio gateway).</param>
		/// <param name="delegateObject">The delegate that receives events, or <see langword="null" />.</param>
		[Export ("initWithDevice:delegate:")]
		NativeHandle Constructor (IOBluetoothDevice device, [NullAllowed] IIOBluetoothHandsFreeDeviceDelegate delegateObject);

		/// <summary>Dials the specified phone number.</summary>
		/// <param name="number">The phone number to dial.</param>
		[Export ("dialNumber:")]
		void DialNumber (string number);

		/// <summary>Dials the number stored at the specified memory location of the phone.</summary>
		/// <param name="memoryLocation">The memory location of the number to dial.</param>
		[Export ("memoryDial:")]
		void MemoryDial (int memoryLocation);

		/// <summary>Redials the last number.</summary>
		[Export ("redial")]
		void Redial ();

		/// <summary>Ends the current call.</summary>
		[Export ("endCall")]
		void EndCall ();

		/// <summary>Accepts the incoming call.</summary>
		[Export ("acceptCall")]
		void AcceptCall ();

		/// <summary>Accepts the incoming call on the phone itself, instead of on this device.</summary>
		[Export ("acceptCallOnPhone")]
		void AcceptCallOnPhone ();

		/// <summary>Sends a DTMF tone to the remote end of the current call.</summary>
		/// <param name="character">The DTMF character to send (0-9, A-D, # or *).</param>
		[Export ("sendDTMF:")]
		void SendDtmf (string character);

		/// <summary>Requests the subscriber number from the phone. The result is delivered to the delegate.</summary>
		[Export ("subscriberNumber")]
		void RequestSubscriberNumber ();

		/// <summary>Requests the list of current calls from the phone. The result is delivered to the delegate.</summary>
		[Export ("currentCallList")]
		void RequestCurrentCallList ();

		/// <summary>Releases all held calls.</summary>
		[Export ("releaseHeldCalls")]
		void ReleaseHeldCalls ();

		/// <summary>Releases all active calls and accepts the held or waiting call.</summary>
		[Export ("releaseActiveCalls")]
		void ReleaseActiveCalls ();

		/// <summary>Releases a specific call.</summary>
		/// <param name="index">The index of the call to release.</param>
		[Export ("releaseCall:")]
		void ReleaseCall (int index);

		/// <summary>Places the active calls on hold and accepts the held or waiting call.</summary>
		[Export ("holdCall")]
		void HoldCall ();

		/// <summary>Places all calls except the specified one on hold.</summary>
		/// <param name="index">The index of the call that stays active.</param>
		[Export ("placeAllOthersOnHold:")]
		void PlaceAllOthersOnHold (int index);

		/// <summary>Adds a held call to the active conversation.</summary>
		[Export ("addHeldCall")]
		void AddHeldCall ();

		/// <summary>Connects the active call with the held call and disconnects this device from both.</summary>
		[Export ("callTransfer")]
		void TransferCall ();

		/// <summary>Transfers the audio of the current call to the computer.</summary>
		[Export ("transferAudioToComputer")]
		void TransferAudioToComputer ();

		/// <summary>Transfers the audio of the current call to the phone.</summary>
		[Export ("transferAudioToPhone")]
		void TransferAudioToPhone ();

		/// <summary>Sends an SMS message.</summary>
		/// <param name="number">The phone number of the recipient.</param>
		/// <param name="message">The text of the message.</param>
		[Export ("sendSMS:message:")]
		void SendSms (string number, string message);

		/// <summary>Sends an AT command to the phone.</summary>
		/// <param name="atCommand">The AT command to send.</param>
		[Export ("sendATCommand:")]
		void SendAtCommand (string atCommand);

		/// <summary>Sends an AT command to the phone, and calls the specified selector on the target when the response arrives or the timeout expires.</summary>
		/// <param name="atCommand">The AT command to send.</param>
		/// <param name="timeout">The time in seconds to wait for a response.</param>
		/// <param name="selector">The selector to call on <paramref name="target" /> with the response.</param>
		/// <param name="target">The object on which to call <paramref name="selector" />.</param>
		[Export ("sendATCommand:timeout:selector:target:")]
		void SendAtCommand (string atCommand, float timeout, Selector selector, NSObject target);
	}

	/// <summary>Base class for OBEX (Object Exchange) sessions.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (NSObject), Name = "OBEXSession")]
	[DisableDefaultCtor]
	interface ObexSession {
		/// <summary>Gets the maximum packet length that can be used in this session.</summary>
		/// <value>The maximum packet length, in bytes.</value>
		[Export ("getMaxPacketLength")]
		ushort MaxPacketLength { get; }

		/// <summary>Gets whether the session has an open OBEX connection.</summary>
		/// <value><see langword="true" /> if an OBEX connection is open; otherwise <see langword="false" />.</value>
		[Export ("hasOpenOBEXConnection")]
		bool HasOpenObexConnection { get; }
	}

	/// <summary>An OBEX session that runs over a Bluetooth RFCOMM channel.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (ObexSession), Name = "IOBluetoothOBEXSession")]
	[DisableDefaultCtor]
	interface IOBluetoothObexSession : IOBluetoothRfcommChannelDelegate {
		/// <summary>Creates a session from an SDP service record.</summary>
		/// <param name="serviceRecord">The service record of the OBEX service to connect to.</param>
		/// <returns>The new session, or <see langword="null" /> if it could not be created.</returns>
		[Static]
		[Export ("withSDPServiceRecord:")]
		[return: NullAllowed]
		IOBluetoothObexSession Create (IOBluetoothSdpServiceRecord serviceRecord);

		/// <summary>Creates a session for a device and an RFCOMM channel ID.</summary>
		/// <param name="device">The remote Bluetooth device.</param>
		/// <param name="channelId">The RFCOMM channel ID of the OBEX service.</param>
		/// <returns>The new session, or <see langword="null" /> if it could not be created.</returns>
		[Static]
		[Export ("withDevice:channelID:")]
		[return: NullAllowed]
		IOBluetoothObexSession Create (IOBluetoothDevice device, byte channelId);

		/// <summary>Creates a session from an SDP service record.</summary>
		/// <param name="serviceRecord">The service record of the OBEX service to connect to.</param>
		[Export ("initWithSDPServiceRecord:")]
		NativeHandle Constructor (IOBluetoothSdpServiceRecord serviceRecord);

		/// <summary>Creates a session for a device and an RFCOMM channel ID.</summary>
		/// <param name="device">The remote Bluetooth device.</param>
		/// <param name="channelId">The RFCOMM channel ID of the OBEX service.</param>
		[Export ("initWithDevice:channelID:")]
		NativeHandle Constructor (IOBluetoothDevice device, byte channelId);

		/// <summary>Gets the RFCOMM channel used by this session.</summary>
		/// <value>The RFCOMM channel, or <see langword="null" /> if there is none.</value>
		[NullAllowed, Export ("getRFCOMMChannel")]
		IOBluetoothRfcommChannel RfcommChannel { get; }

		/// <summary>Gets the remote device of this session.</summary>
		/// <value>The remote device, or <see langword="null" /> if there is none.</value>
		[NullAllowed, Export ("getDevice")]
		IOBluetoothDevice Device { get; }

		/// <summary>Gets whether the remote device of this session is a Mac.</summary>
		/// <value><see langword="true" /> if the remote device is a Mac; otherwise <see langword="false" />.</value>
		[Export ("isSessionTargetAMac")]
		bool IsSessionTargetAMac { get; }
	}

	/// <summary>Keys of the dictionaries that describe transfer progress and folder listing entries in OBEX file transfer callbacks.</summary>
	[NoMacCatalyst]
	[Static]
	interface ObexFileTransferServicesKeys {
		/// <summary>Key for the number of bytes transferred so far.</summary>
		/// <value>The key for the transferred byte count.</value>
		[Field ("kFTSProgressBytesTransferredKey", "IOBluetooth")]
		NSString ProgressBytesTransferred { get; }

		/// <summary>Key for the total number of bytes to transfer.</summary>
		/// <value>The key for the total byte count.</value>
		[Field ("kFTSProgressBytesTotalKey", "IOBluetooth")]
		NSString ProgressBytesTotal { get; }

		/// <summary>Key for the percentage of the transfer that is complete.</summary>
		/// <value>The key for the progress percentage.</value>
		[Field ("kFTSProgressPercentageKey", "IOBluetooth")]
		NSString ProgressPercentage { get; }

		/// <summary>Key for the estimated time remaining.</summary>
		/// <value>The key for the estimated time.</value>
		[Field ("kFTSProgressEstimatedTimeKey", "IOBluetooth")]
		NSString ProgressEstimatedTime { get; }

		/// <summary>Key for the time elapsed since the transfer started.</summary>
		/// <value>The key for the elapsed time.</value>
		[Field ("kFTSProgressTimeElapsedKey", "IOBluetooth")]
		NSString ProgressTimeElapsed { get; }

		/// <summary>Key for the transfer rate.</summary>
		/// <value>The key for the transfer rate.</value>
		[Field ("kFTSProgressTransferRateKey", "IOBluetooth")]
		NSString ProgressTransferRate { get; }

		/// <summary>Key for the name of an item in a folder listing.</summary>
		/// <value>The key for the item name.</value>
		[Field ("kFTSListingNameKey", "IOBluetooth")]
		NSString ListingName { get; }

		/// <summary>Key for the type of an item in a folder listing (for instance file or folder).</summary>
		/// <value>The key for the item type.</value>
		[Field ("kFTSListingTypeKey", "IOBluetooth")]
		NSString ListingType { get; }

		/// <summary>Key for the size of an item in a folder listing.</summary>
		/// <value>The key for the item size.</value>
		[Field ("kFTSListingSizeKey", "IOBluetooth")]
		NSString ListingSize { get; }
	}

	/// <summary>Delegate methods that receive the results of OBEX file transfer operations.</summary>
	[NoMacCatalyst]
	[Protocol (IsInformal = true, BackwardsCompatibleCodeGeneration = false, Name = "OBEXFileTransferServicesDelegate")]
	interface ObexFileTransferServicesDelegate {
		/// <summary>Called when a connection attempt completes.</summary>
		/// <param name="services">The file transfer services object that raised the event.</param>
		/// <param name="error">The error code. 0 indicates success.</param>
		[Export ("fileTransferServicesConnectionComplete:error:")]
		void ConnectionComplete (ObexFileTransferServices services, int error);

		/// <summary>Called when a disconnection completes.</summary>
		/// <param name="services">The file transfer services object that raised the event.</param>
		/// <param name="error">The error code. 0 indicates success.</param>
		[Export ("fileTransferServicesDisconnectionComplete:error:")]
		void DisconnectionComplete (ObexFileTransferServices services, int error);

		/// <summary>Called when an abort request completes.</summary>
		/// <param name="services">The file transfer services object that raised the event.</param>
		/// <param name="error">The error code. 0 indicates success.</param>
		[Export ("fileTransferServicesAbortComplete:error:")]
		void AbortComplete (ObexFileTransferServices services, int error);

		/// <summary>Called when a request to remove an item completes.</summary>
		/// <param name="services">The file transfer services object that raised the event.</param>
		/// <param name="error">The error code. 0 indicates success.</param>
		/// <param name="itemName">The name of the removed item, or <see langword="null" />.</param>
		[Export ("fileTransferServicesRemoveItemComplete:error:removedItem:")]
		void RemoveItemComplete (ObexFileTransferServices services, int error, [NullAllowed] string itemName);

		/// <summary>Called when a request to create a folder completes.</summary>
		/// <param name="services">The file transfer services object that raised the event.</param>
		/// <param name="error">The error code. 0 indicates success.</param>
		/// <param name="folderName">The name of the created folder, or <see langword="null" />.</param>
		[Export ("fileTransferServicesCreateFolderComplete:error:folder:")]
		void CreateFolderComplete (ObexFileTransferServices services, int error, [NullAllowed] string folderName);

		/// <summary>Called when a request to change the current folder completes.</summary>
		/// <param name="services">The file transfer services object that raised the event.</param>
		/// <param name="error">The error code. 0 indicates success.</param>
		/// <param name="path">The new current path, or <see langword="null" />.</param>
		[Export ("fileTransferServicesPathChangeComplete:error:finalPath:")]
		void PathChangeComplete (ObexFileTransferServices services, int error, [NullAllowed] string path);

		/// <summary>Called when a request for a folder listing completes.</summary>
		/// <param name="services">The file transfer services object that raised the event.</param>
		/// <param name="error">The error code. 0 indicates success.</param>
		/// <param name="listing">An array of dictionaries that describe the items in the folder, or <see langword="null" />. The keys are defined in <c>ObexFileTransferServicesKeys</c>.</param>
		[Export ("fileTransferServicesRetrieveFolderListingComplete:error:listing:")]
		void RetrieveFolderListingComplete (ObexFileTransferServices services, int error, [NullAllowed] NSDictionary [] listing);

		/// <summary>Called when the preparation of a file for transfer completes.</summary>
		/// <param name="services">The file transfer services object that raised the event.</param>
		/// <param name="error">The error code. 0 indicates success.</param>
		[Export ("fileTransferServicesFilePreparationComplete:error:")]
		void FilePreparationComplete (ObexFileTransferServices services, int error);

		/// <summary>Called periodically while a file is being sent.</summary>
		/// <param name="services">The file transfer services object that raised the event.</param>
		/// <param name="progressDescription">A dictionary that describes the progress. The keys are defined in <c>ObexFileTransferServicesKeys</c>.</param>
		[Export ("fileTransferServicesSendFileProgress:transferProgress:")]
		void SendFileProgress (ObexFileTransferServices services, NSDictionary progressDescription);

		/// <summary>Called when sending a file completes.</summary>
		/// <param name="services">The file transfer services object that raised the event.</param>
		/// <param name="error">The error code. 0 indicates success.</param>
		[Export ("fileTransferServicesSendFileComplete:error:")]
		void SendFileComplete (ObexFileTransferServices services, int error);

		/// <summary>Called periodically while a remote file is being copied to the local computer.</summary>
		/// <param name="services">The file transfer services object that raised the event.</param>
		/// <param name="progressDescription">A dictionary that describes the progress. The keys are defined in <c>ObexFileTransferServicesKeys</c>.</param>
		[Export ("fileTransferServicesCopyRemoteFileProgress:transferProgress:")]
		void CopyRemoteFileProgress (ObexFileTransferServices services, NSDictionary progressDescription);

		/// <summary>Called when copying a remote file to the local computer completes.</summary>
		/// <param name="services">The file transfer services object that raised the event.</param>
		/// <param name="error">The error code. 0 indicates success.</param>
		[Export ("fileTransferServicesCopyRemoteFileComplete:error:")]
		void CopyRemoteFileComplete (ObexFileTransferServices services, int error);
	}

	/// <summary>Performs OBEX file transfer operations (such as the file transfer and object push profiles) with a remote device.</summary>
	[NoMacCatalyst]
	[BaseType (typeof (NSObject), Name = "OBEXFileTransferServices")]
	[DisableDefaultCtor]
	interface ObexFileTransferServices {
		/// <summary>Gets or sets the weakly typed delegate that receives the results of the operations.</summary>
		/// <value>The delegate, or <see langword="null" />.</value>
		[NullAllowed, Export ("delegate", ArgumentSemantic.Assign)]
		NSObject WeakDelegate { get; set; }

		/// <summary>Creates a file transfer services object for the specified session.</summary>
		/// <param name="session">The OBEX session to use.</param>
		/// <returns>The new object, or <see langword="null" /> if it could not be created.</returns>
		[Static]
		[Export ("withOBEXSession:")]
		[return: NullAllowed]
		ObexFileTransferServices Create (IOBluetoothObexSession session);

		/// <summary>Creates a file transfer services object for the specified session.</summary>
		/// <param name="session">The OBEX session to use.</param>
		[Export ("initWithOBEXSession:")]
		NativeHandle Constructor (IOBluetoothObexSession session);

		/// <summary>Gets the current folder path on the remote device.</summary>
		/// <value>The current path, or <see langword="null" /> if there is none.</value>
		[NullAllowed, Export ("currentPath")]
		string CurrentPath { get; }

		/// <summary>Gets whether an operation is in progress.</summary>
		/// <value><see langword="true" /> if an operation is in progress; otherwise <see langword="false" />.</value>
		[Export ("isBusy")]
		bool IsBusy { get; }

		/// <summary>Gets whether there is a connection to the remote device.</summary>
		/// <value><see langword="true" /> if connected; otherwise <see langword="false" />.</value>
		[Export ("isConnected")]
		bool IsConnected { get; }

		/// <summary>Connects to the file transfer (FTP) service of the remote device.</summary>
		/// <returns>0 (kIOReturnSuccess) if the request was started; otherwise an IOReturn error code. The result is delivered to the delegate.</returns>
		[Export ("connectToFTPService")]
		int ConnectToFtpService ();

		/// <summary>Connects to the object push service of the remote device.</summary>
		/// <returns>0 (kIOReturnSuccess) if the request was started; otherwise an IOReturn error code. The result is delivered to the delegate.</returns>
		[Export ("connectToObjectPushService")]
		int ConnectToObjectPushService ();

		/// <summary>Disconnects from the remote device.</summary>
		/// <returns>0 (kIOReturnSuccess) if the request was started; otherwise an IOReturn error code. The result is delivered to the delegate.</returns>
		[Export ("disconnect")]
		int Disconnect ();

		/// <summary>Changes the current folder to the root folder.</summary>
		/// <returns>0 (kIOReturnSuccess) if the request was started; otherwise an IOReturn error code. The result is delivered to the delegate.</returns>
		[Export ("changeCurrentFolderToRoot")]
		int ChangeCurrentFolderToRoot ();

		/// <summary>Changes the current folder to its parent folder.</summary>
		/// <returns>0 (kIOReturnSuccess) if the request was started; otherwise an IOReturn error code. The result is delivered to the delegate.</returns>
		[Export ("changeCurrentFolderBackward")]
		int ChangeCurrentFolderBackward ();

		/// <summary>Changes the current folder to a sub-folder of the current folder.</summary>
		/// <param name="dirName">The name of the folder to change to.</param>
		/// <returns>0 (kIOReturnSuccess) if the request was started; otherwise an IOReturn error code. The result is delivered to the delegate.</returns>
		[Export ("changeCurrentFolderForwardToPath:")]
		int ChangeCurrentFolderForward (string dirName);

		/// <summary>Creates a folder in the current folder.</summary>
		/// <param name="dirName">The name of the folder to create.</param>
		/// <returns>0 (kIOReturnSuccess) if the request was started; otherwise an IOReturn error code. The result is delivered to the delegate.</returns>
		[Export ("createFolder:")]
		int CreateFolder (string dirName);

		/// <summary>Removes a file or folder from the current folder.</summary>
		/// <param name="itemName">The name of the item to remove.</param>
		/// <returns>0 (kIOReturnSuccess) if the request was started; otherwise an IOReturn error code. The result is delivered to the delegate.</returns>
		[Export ("removeItem:")]
		int RemoveItem (string itemName);

		/// <summary>Requests a listing of the current folder.</summary>
		/// <returns>0 (kIOReturnSuccess) if the request was started; otherwise an IOReturn error code. The result is delivered to the delegate.</returns>
		[Export ("retrieveFolderListing")]
		int RetrieveFolderListing ();

		/// <summary>Sends a local file to the remote device.</summary>
		/// <param name="localPathAndName">The full path of the local file.</param>
		/// <returns>0 (kIOReturnSuccess) if the request was started; otherwise an IOReturn error code. The result is delivered to the delegate.</returns>
		[Export ("sendFile:")]
		int SendFile (string localPathAndName);

		/// <summary>Copies a file from the current folder on the remote device to the local computer.</summary>
		/// <param name="remoteFileName">The name of the remote file.</param>
		/// <param name="localPathAndName">The full local path to copy the file to.</param>
		/// <returns>0 (kIOReturnSuccess) if the request was started; otherwise an IOReturn error code. The result is delivered to the delegate.</returns>
		[Export ("copyRemoteFile:toLocalPath:")]
		int CopyRemoteFile (string remoteFileName, string localPathAndName);

		/// <summary>Sends data to the remote device as a file.</summary>
		/// <param name="data">The data to send.</param>
		/// <param name="type">The MIME type of the data, or <see langword="null" />.</param>
		/// <param name="name">The name of the file on the remote device.</param>
		/// <returns>0 (kIOReturnSuccess) if the request was started; otherwise an IOReturn error code. The result is delivered to the delegate.</returns>
		[Export ("sendData:type:name:")]
		int SendData (NSData data, [NullAllowed] string type, string name);

		/// <summary>Retrieves the default vCard of the remote device and saves it to a local file.</summary>
		/// <param name="localPathAndName">The full local path to save the vCard to.</param>
		/// <returns>0 (kIOReturnSuccess) if the request was started; otherwise an IOReturn error code. The result is delivered to the delegate.</returns>
		[Export ("getDefaultVCard:")]
		int GetDefaultVCard (string localPathAndName);

		/// <summary>Aborts the operation that is in progress.</summary>
		/// <returns>0 (kIOReturnSuccess) if the request was started; otherwise an IOReturn error code. The result is delivered to the delegate.</returns>
		[Export ("abort")]
		int Abort ();
	}
}
