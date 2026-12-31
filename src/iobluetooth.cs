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

	[NoMacCatalyst]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface IOBluetoothObject : NSCopying {
	}

	[NoMacCatalyst]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface IOBluetoothUserNotification {
		[Internal]
		[Export ("unregister")]
		void _Unregister ();
	}

	[NoMacCatalyst]
	[Protocol (BackwardsCompatibleCodeGeneration = false), Model]
	[BaseType (typeof (NSObject))]
	interface IOBluetoothDeviceAsyncCallbacks {
		[Abstract]
		[Export ("remoteNameRequestComplete:status:")]
		void RemoteNameRequestComplete (IOBluetoothDevice device, int status);

		[Abstract]
		[Export ("connectionComplete:status:")]
		void ConnectionComplete (IOBluetoothDevice device, int status);

		[Abstract]
		[Export ("sdpQueryComplete:status:")]
		void SdpQueryComplete (IOBluetoothDevice device, int status);
	}

	[NoMacCatalyst]
	[BaseType (typeof (IOBluetoothObject))]
	[DisableDefaultCtor]
	interface IOBluetoothDevice : NSCoding, NSSecureCoding {
		[Static]
		[Export ("registerForConnectNotifications:selector:")]
		[return: NullAllowed]
		IOBluetoothUserNotification RegisterForConnectNotifications (NSObject observer, Selector selector);

		[Export ("registerForDisconnectNotification:selector:")]
		[return: NullAllowed]
		IOBluetoothUserNotification RegisterForDisconnectNotification (NSObject observer, Selector selector);

		[Static]
		[Export ("deviceWithAddress:")]
		[return: NullAllowed]
		IOBluetoothDevice Create (ref BluetoothDeviceAddress address);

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

		[Export ("classOfDevice")]
		uint ClassOfDevice { get; }

		[Export ("serviceClassMajor")]
		uint ServiceClassMajor { get; }

		[Export ("deviceClassMajor")]
		uint DeviceClassMajor { get; }

		[Export ("deviceClassMinor")]
		uint DeviceClassMinor { get; }

		[NullAllowed, Export ("name")]
		string Name { get; }

		[NullAllowed, Export ("nameOrAddress")]
		string NameOrAddress { get; }

		[NullAllowed, Export ("lastNameUpdate", ArgumentSemantic.Copy)]
		NSDate LastNameUpdate { get; }

		// const BluetoothDeviceAddress *
		[Internal]
		[Export ("getAddress")]
		IntPtr _GetAddress ();

		[NullAllowed, Export ("addressString")]
		string AddressString { get; }

		[Export ("getPageScanRepetitionMode")]
		byte PageScanRepetitionMode { get; }

		[Export ("getPageScanPeriodMode")]
		byte PageScanPeriodMode { get; }

		[Export ("getPageScanMode")]
		byte PageScanMode { get; }

		[Export ("getClockOffset")]
		ushort ClockOffset { get; }

		[NullAllowed, Export ("getLastInquiryUpdate")]
		NSDate LastInquiryUpdate { get; }

		[Export ("RSSI")]
		sbyte Rssi { get; }

		[Export ("rawRSSI")]
		sbyte RawRssi { get; }

		[Export ("isConnected")]
		bool IsConnected { get; }

		[Export ("openConnection")]
		int OpenConnection ();

		[Export ("openConnection:")]
		int OpenConnection ([NullAllowed] NSObject target);

		[Export ("openConnection:withPageTimeout:authenticationRequired:")]
		int OpenConnection ([NullAllowed] NSObject target, ushort pageTimeout, bool authenticationRequired);

		[Export ("closeConnection")]
		int CloseConnection ();

		[Export ("remoteNameRequest:")]
		int RequestRemoteName ([NullAllowed] NSObject target);

		[Export ("remoteNameRequest:withPageTimeout:")]
		int RequestRemoteName ([NullAllowed] NSObject target, ushort pageTimeout);

		[Export ("requestAuthentication")]
		int RequestAuthentication ();

		[Export ("connectionHandle")]
		ushort ConnectionHandle { get; }

		[Export ("isIncoming")]
		bool IsIncoming { get; }

		[Export ("getLinkType")]
		byte LinkType { get; }

		[Export ("getEncryptionMode")]
		byte EncryptionMode { get; }

		[Export ("performSDPQuery:")]
		int PerformSdpQuery ([NullAllowed] NSObject target);

		[Export ("performSDPQuery:uuids:")]
		int PerformSdpQuery ([NullAllowed] NSObject target, [NullAllowed] IOBluetoothSdpUuid [] uuids);

		[NullAllowed, Export ("services")]
		IOBluetoothSdpServiceRecord [] Services { get; }

		[NullAllowed, Export ("getLastServicesUpdate")]
		NSDate LastServicesUpdate { get; }

		[return: NullAllowed]
		[Export ("getServiceRecordForUUID:")]
		IOBluetoothSdpServiceRecord GetServiceRecord (IOBluetoothSdpUuid sdpUuid);

		[Static]
		[NullAllowed, Export ("favoriteDevices")]
		IOBluetoothDevice [] FavoriteDevices { get; }

		[Export ("isFavorite")]
		bool IsFavorite { get; }

		[Export ("addToFavorites")]
		int AddToFavorites ();

		[Export ("removeFromFavorites")]
		int RemoveFromFavorites ();

		[Static]
		[Export ("recentDevices:")]
		[return: NullAllowed]
		IOBluetoothDevice [] GetRecentDevices (nuint numDevices);

		[NullAllowed, Export ("recentAccessDate")]
		NSDate RecentAccessDate { get; }

		[Static]
		[NullAllowed, Export ("pairedDevices")]
		IOBluetoothDevice [] PairedDevices { get; }

		[Export ("isPaired")]
		bool IsPaired { get; }

		[Export ("setSupervisionTimeout:")]
		int SetSupervisionTimeout (ushort timeout);

		[NullAllowed, Export ("handsFreeAudioGatewayServiceRecord")]
		IOBluetoothSdpServiceRecord HandsFreeAudioGatewayServiceRecord { get; }

		[Export ("handsFreeAudioGateway")]
		bool IsHandsFreeAudioGateway { [Bind ("isHandsFreeAudioGateway")] get; }

		[NullAllowed, Export ("handsFreeDeviceServiceRecord")]
		IOBluetoothSdpServiceRecord HandsFreeDeviceServiceRecord { get; }

		[Export ("handsFreeDevice")]
		bool IsHandsFreeDevice { [Bind ("isHandsFreeDevice")] get; }
	}

	interface IIOBluetoothDeviceInquiryDelegate { }

	[NoMacCatalyst]
	[Protocol (BackwardsCompatibleCodeGeneration = false), Model]
	[BaseType (typeof (NSObject))]
	interface IOBluetoothDeviceInquiryDelegate {
		[Export ("deviceInquiryStarted:")]
		void DeviceInquiryStarted (IOBluetoothDeviceInquiry sender);

		[Export ("deviceInquiryDeviceFound:device:")]
		void DeviceInquiryDeviceFound (IOBluetoothDeviceInquiry sender, IOBluetoothDevice device);

		[Export ("deviceInquiryUpdatingDeviceNamesStarted:devicesRemaining:")]
		void DeviceInquiryUpdatingDeviceNamesStarted (IOBluetoothDeviceInquiry sender, uint devicesRemaining);

		[Export ("deviceInquiryDeviceNameUpdated:device:devicesRemaining:")]
		void DeviceInquiryDeviceNameUpdated (IOBluetoothDeviceInquiry sender, IOBluetoothDevice device, uint devicesRemaining);

		[Export ("deviceInquiryComplete:error:aborted:")]
		void DeviceInquiryComplete (IOBluetoothDeviceInquiry sender, int error, bool aborted);
	}

	[NoMacCatalyst]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface IOBluetoothDeviceInquiry {
		[NullAllowed, Wrap ("WeakDelegate")]
		IIOBluetoothDeviceInquiryDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Assign)]
		NSObject WeakDelegate { get; set; }

		[Static]
		[Export ("inquiryWithDelegate:")]
		IOBluetoothDeviceInquiry Create ([NullAllowed] IIOBluetoothDeviceInquiryDelegate delegateObject);

		[Export ("initWithDelegate:")]
		NativeHandle Constructor ([NullAllowed] IIOBluetoothDeviceInquiryDelegate delegateObject);

		[Export ("start")]
		int Start ();

		[Export ("stop")]
		int Stop ();

		[Export ("inquiryLength")]
		byte InquiryLength { get; set; }

		[Export ("searchType", ArgumentSemantic.Assign)]
		IOBluetoothDeviceSearchTypes SearchType { get; set; }

		[Export ("updateNewDeviceNames")]
		bool UpdateNewDeviceNames { get; set; }

		[NullAllowed, Export ("foundDevices")]
		IOBluetoothDevice [] FoundDevices { get; }

		[Export ("clearFoundDevices")]
		void ClearFoundDevices ();

		[Export ("setSearchCriteria:majorDeviceClass:minorDeviceClass:")]
		void SetSearchCriteria (uint serviceClassMajor, uint majorDeviceClass, uint minorDeviceClass);
	}

	interface IIOBluetoothDevicePairDelegate { }

	[NoMacCatalyst]
	[Protocol (BackwardsCompatibleCodeGeneration = false), Model]
	[BaseType (typeof (NSObject))]
	interface IOBluetoothDevicePairDelegate {
		[Export ("devicePairingStarted:")]
		void DevicePairingStarted (NSObject sender);

		[Export ("devicePairingConnecting:")]
		void DevicePairingConnecting (NSObject sender);

		[Export ("devicePairingConnected:")]
		void DevicePairingConnected (NSObject sender);

		[Export ("devicePairingPINCodeRequest:")]
		void DevicePairingPinCodeRequest (NSObject sender);

		[Export ("devicePairingUserConfirmationRequest:numericValue:")]
		void DevicePairingUserConfirmationRequest (NSObject sender, uint numericValue);

		[Export ("devicePairingUserPasskeyNotification:passkey:")]
		void DevicePairingUserPasskeyNotification (NSObject sender, uint passkey);

		[Export ("devicePairingFinished:error:")]
		void DevicePairingFinished (NSObject sender, int error);

		[Export ("deviceSimplePairingComplete:status:")]
		void DeviceSimplePairingComplete (NSObject sender, byte status);
	}

	[NoMacCatalyst]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface IOBluetoothDevicePair : CBCentralManagerDelegate {
		[NullAllowed, Wrap ("WeakDelegate")]
		IIOBluetoothDevicePairDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		[Static]
		[Export ("pairWithDevice:")]
		IOBluetoothDevicePair Create (IOBluetoothDevice device);

		[Export ("start")]
		int Start ();

		[Export ("stop")]
		void Stop ();

		[NullAllowed, Export ("device")]
		IOBluetoothDevice Device { get; set; }

		[Export ("replyPINCode:PINCode:")]
		void ReplyPinCode (nuint pinCodeSize, ref BluetoothPinCode pinCode);

		[Export ("replyUserConfirmation:")]
		void ReplyUserConfirmation (bool reply);
	}

	[NoMacCatalyst]
	[Protocol (IsInformal = true, BackwardsCompatibleCodeGeneration = false)]
	interface IOBluetoothHostControllerDelegate {
		[Export ("readRSSIForDeviceComplete:device:info:error:")]
		void ReadRssiForDeviceComplete (NSObject controller, IOBluetoothDevice device, ref BluetoothHciRssiInfo info, int error);

		[Export ("readLinkQualityForDeviceComplete:device:info:error:")]
		void ReadLinkQualityForDeviceComplete (NSObject controller, IOBluetoothDevice device, ref BluetoothHciLinkQualityInfo info, int error);
	}

	[NoMacCatalyst]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface IOBluetoothHostController {
		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		[Static]
		[NullAllowed, Export ("defaultController")]
		IOBluetoothHostController DefaultController { get; }

		[Export ("powerState")]
		BluetoothHciPowerState PowerState { get; }

		[Export ("classOfDevice")]
		uint ClassOfDevice { get; }

		[Export ("setClassOfDevice:forTimeInterval:")]
		int SetClassOfDevice (uint classOfDevice, double seconds);

		[NullAllowed, Export ("addressAsString")]
		string AddressAsString { get; }

		[NullAllowed, Export ("nameAsString")]
		string NameAsString { get; }

		[Notification]
		[Field ("IOBluetoothHostControllerPoweredOnNotification", "IOBluetooth")]
		NSString PoweredOnNotification { get; }

		[Notification]
		[Field ("IOBluetoothHostControllerPoweredOffNotification", "IOBluetooth")]
		NSString PoweredOffNotification { get; }
	}

	[NoMacCatalyst]
	[BaseType (typeof (NSData), Name = "IOBluetoothSDPUUID")]
	[DisableDefaultCtor]
	interface IOBluetoothSdpUuid {
		[Static]
		[Export ("uuidWithData:")]
		[return: NullAllowed]
		IOBluetoothSdpUuid Create (NSData data);

		[Static]
		[Export ("uuid16:")]
		[return: NullAllowed]
		IOBluetoothSdpUuid Create (ushort uuid16);

		[Static]
		[Export ("uuid32:")]
		[return: NullAllowed]
		IOBluetoothSdpUuid Create (uint uuid32);

		[Export ("initWithUUID16:")]
		NativeHandle Constructor (ushort uuid16);

		[Export ("initWithUUID32:")]
		NativeHandle Constructor (uint uuid32);

		[Export ("getUUIDWithLength:")]
		[return: NullAllowed]
		IOBluetoothSdpUuid GetUuid (uint newLength);

		[Export ("isEqualToUUID:")]
		bool IsEqualTo (IOBluetoothSdpUuid otherUuid);
	}

	[NoMacCatalyst]
	[BaseType (typeof (NSObject), Name = "IOBluetoothSDPServiceAttribute")]
	[DisableDefaultCtor]
	interface IOBluetoothSdpServiceAttribute : NSCoding, NSSecureCoding {
		[Static]
		[Export ("withID:attributeElementValue:")]
		[return: NullAllowed]
		IOBluetoothSdpServiceAttribute Create (ushort attributeId, NSObject attributeElementValue);

		[Static]
		[Export ("withID:attributeElement:")]
		[return: NullAllowed]
		IOBluetoothSdpServiceAttribute Create (ushort attributeId, IOBluetoothSdpDataElement attributeElement);

		[Export ("initWithID:attributeElementValue:")]
		NativeHandle Constructor (ushort attributeId, NSObject attributeElementValue);

		[Export ("initWithID:attributeElement:")]
		NativeHandle Constructor (ushort attributeId, IOBluetoothSdpDataElement attributeElement);

		[Export ("getAttributeID")]
		ushort AttributeId { get; }

		[Export ("getDataElement")]
		IOBluetoothSdpDataElement DataElement { get; }

		[Export ("getIDDataElement")]
		IOBluetoothSdpDataElement IdDataElement { get; }
	}

	[NoMacCatalyst]
	[BaseType (typeof (NSObject), Name = "IOBluetoothSDPDataElement")]
	[DisableDefaultCtor]
	interface IOBluetoothSdpDataElement : NSCoding, NSSecureCoding {
		[Static]
		[Export ("withElementValue:")]
		[return: NullAllowed]
		IOBluetoothSdpDataElement Create (NSObject element);

		[Static]
		[Export ("withType:sizeDescriptor:size:value:")]
		[return: NullAllowed]
		IOBluetoothSdpDataElement Create (BluetoothSdpDataElementType type, byte sizeDescriptor, uint size, NSObject value);

		[Export ("initWithElementValue:")]
		NativeHandle Constructor (NSObject element);

		[Export ("initWithType:sizeDescriptor:size:value:")]
		NativeHandle Constructor (BluetoothSdpDataElementType type, byte sizeDescriptor, uint size, NSObject value);

		[Export ("getTypeDescriptor")]
		BluetoothSdpDataElementType TypeDescriptor { get; }

		[Export ("getSizeDescriptor")]
		byte SizeDescriptor { get; }

		[Export ("getSize")]
		uint Size { get; }

		[NullAllowed, Export ("getNumberValue")]
		NSNumber NumberValue { get; }

		[NullAllowed, Export ("getDataValue")]
		NSData DataValue { get; }

		[NullAllowed, Export ("getStringValue")]
		string StringValue { get; }

		[NullAllowed, Export ("getArrayValue")]
		IOBluetoothSdpDataElement [] ArrayValue { get; }

		[NullAllowed, Export ("getUUIDValue")]
		IOBluetoothSdpUuid UuidValue { get; }

		[NullAllowed, Export ("getValue")]
		NSObject Value { get; }

		[Export ("containsDataElement:")]
		bool ContainsDataElement (IOBluetoothSdpDataElement dataElement);

		[Export ("containsValue:")]
		bool ContainsValue (NSObject value);
	}

	[NoMacCatalyst]
	[BaseType (typeof (NSObject), Name = "IOBluetoothSDPServiceRecord")]
	[DisableDefaultCtor]
	interface IOBluetoothSdpServiceRecord : NSCoding, NSSecureCoding {
		[Static]
		[Export ("publishedServiceRecordWithDictionary:")]
		[return: NullAllowed]
		IOBluetoothSdpServiceRecord CreatePublished (NSDictionary serviceDict);

		[Export ("removeServiceRecord")]
		int RemoveServiceRecord ();

		[Static]
		[Export ("withServiceDictionary:device:")]
		[return: NullAllowed]
		IOBluetoothSdpServiceRecord Create (NSDictionary serviceDict, [NullAllowed] IOBluetoothDevice device);

		[Export ("initWithServiceDictionary:device:")]
		NativeHandle Constructor (NSDictionary serviceDict, [NullAllowed] IOBluetoothDevice device);

		[NullAllowed, Export ("device", ArgumentSemantic.Retain)]
		IOBluetoothDevice Device { get; }

		[NullAllowed, Export ("attributes", ArgumentSemantic.Copy)]
		NSDictionary<NSNumber, IOBluetoothSdpServiceAttribute> Attributes { get; }

		[return: NullAllowed]
		[Export ("getAttributeDataElement:")]
		IOBluetoothSdpDataElement GetAttributeDataElement (ushort attributeId);

		[NullAllowed, Export ("getServiceName")]
		string ServiceName { get; }

		[Export ("getRFCOMMChannelID:")]
		int GetRfcommChannelId (out byte rfcommChannelId);

		[Export ("getL2CAPPSM:")]
		int GetL2capPsm (out ushort psm);

		[Export ("getServiceRecordHandle:")]
		int GetServiceRecordHandle (out uint serviceRecordHandle);

		[Export ("matchesUUID16:")]
		bool MatchesUuid16 (ushort uuid16);

		[Export ("matchesUUIDArray:")]
		bool MatchesUuidArray (IOBluetoothSdpUuid [] uuidArray);

		[Export ("matchesSearchArray:")]
		bool MatchesSearchArray (IOBluetoothSdpUuid [] searchArray);

		[Export ("hasServiceFromArray:")]
		bool HasServiceFromArray (IOBluetoothSdpUuid [] array);

		[Export ("handsFreeSupportedFeatures")]
		ushort HandsFreeSupportedFeatures { get; }

		[NullAllowed, Export ("sortedAttributes", ArgumentSemantic.Copy)]
		IOBluetoothSdpServiceAttribute [] SortedAttributes { get; }
	}

	[NoMacCatalyst]
	[BaseType (typeof (IOBluetoothObject), Name = "IOBluetoothL2CAPChannel")]
	[DisableDefaultCtor]
	interface IOBluetoothL2capChannel : NSPortDelegate {
		[Static]
		[Export ("registerForChannelOpenNotifications:selector:")]
		[return: NullAllowed]
		IOBluetoothUserNotification RegisterForChannelOpenNotifications (NSObject target, Selector selector);

		[Static]
		[Export ("registerForChannelOpenNotifications:selector:withPSM:direction:")]
		[return: NullAllowed]
		IOBluetoothUserNotification RegisterForChannelOpenNotifications (NSObject target, Selector selector, ushort psm, IOBluetoothUserNotificationChannelDirection direction);

		[Static]
		[Export ("withObjectID:")]
		[return: NullAllowed]
		IOBluetoothL2capChannel Create (nuint objectId);

		[Export ("closeChannel")]
		int CloseChannel ();

		[Export ("outgoingMTU")]
		ushort OutgoingMtu { get; }

		[Export ("incomingMTU")]
		ushort IncomingMtu { get; }

		[Export ("requestRemoteMTU:")]
		int RequestRemoteMtu (ushort remoteMtu);

		[Internal]
		[Export ("writeAsync:length:refcon:")]
		int _WriteAsync (IntPtr data, ushort length, IntPtr refcon);

		[Internal]
		[Export ("writeSync:length:")]
		int _WriteSync (IntPtr data, ushort length);

		[Export ("setDelegate:")]
		int SetDelegate ([NullAllowed] NSObject channelDelegate);

		[Export ("setDelegate:withConfiguration:")]
		int SetDelegate ([NullAllowed] NSObject channelDelegate, [NullAllowed] NSDictionary channelConfiguration);

		[NullAllowed, Export ("delegate")]
		NSObject WeakDelegate { get; }

		[NullAllowed, Export ("device", ArgumentSemantic.Retain)]
		IOBluetoothDevice Device { get; }

		[Export ("objectID", ArgumentSemantic.Assign)]
		nuint ObjectId { get; }

		[Export ("PSM", ArgumentSemantic.Assign)]
		ushort Psm { get; }

		[Export ("localChannelID", ArgumentSemantic.Assign)]
		ushort LocalChannelId { get; }

		[Export ("remoteChannelID", ArgumentSemantic.Assign)]
		ushort RemoteChannelId { get; }

		[Export ("isIncoming")]
		bool IsIncoming { get; }

		[Export ("registerForChannelCloseNotification:selector:")]
		[return: NullAllowed]
		IOBluetoothUserNotification RegisterForChannelCloseNotification (NSObject observer, Selector selector);

		[Notification]
		[Field ("IOBluetoothL2CAPChannelPublishedNotification", "IOBluetooth")]
		NSString PublishedNotification { get; }

		[Notification]
		[Field ("IOBluetoothL2CAPChannelTerminatedNotification", "IOBluetooth")]
		NSString TerminatedNotification { get; }
	}

	interface IIOBluetoothL2capChannelDelegate { }

	[NoMacCatalyst]
	[Protocol (BackwardsCompatibleCodeGeneration = false, Name = "IOBluetoothL2CAPChannelDelegate"), Model]
	[BaseType (typeof (NSObject))]
	interface IOBluetoothL2capChannelDelegate {
		[Export ("l2capChannelData:data:length:")]
		void ChannelData (IOBluetoothL2capChannel l2capChannel, IntPtr dataPointer, nuint dataLength);

		[Export ("l2capChannelOpenComplete:status:")]
		void ChannelOpenComplete (IOBluetoothL2capChannel l2capChannel, int error);

		[Export ("l2capChannelClosed:")]
		void ChannelClosed (IOBluetoothL2capChannel l2capChannel);

		[Export ("l2capChannelReconfigured:")]
		void ChannelReconfigured (IOBluetoothL2capChannel l2capChannel);

		[Export ("l2capChannelWriteComplete:refcon:status:")]
		void ChannelWriteComplete (IOBluetoothL2capChannel l2capChannel, IntPtr refcon, int error);

		[Export ("l2capChannelQueueSpaceAvailable:")]
		void ChannelQueueSpaceAvailable (IOBluetoothL2capChannel l2capChannel);
	}

	[NoMacCatalyst]
	[BaseType (typeof (IOBluetoothObject), Name = "IOBluetoothRFCOMMChannel")]
	[DisableDefaultCtor]
	interface IOBluetoothRfcommChannel : NSPortDelegate, NSStreamDelegate {
		[Static]
		[Export ("registerForChannelOpenNotifications:selector:")]
		[return: NullAllowed]
		IOBluetoothUserNotification RegisterForChannelOpenNotifications (NSObject target, Selector selector);

		[Static]
		[Export ("registerForChannelOpenNotifications:selector:withChannelID:direction:")]
		[return: NullAllowed]
		IOBluetoothUserNotification RegisterForChannelOpenNotifications (NSObject target, Selector selector, byte channelId, IOBluetoothUserNotificationChannelDirection direction);

		[Static]
		[Export ("withObjectID:")]
		[return: NullAllowed]
		IOBluetoothRfcommChannel Create (nuint objectId);

		[Export ("closeChannel")]
		int CloseChannel ();

		[Export ("isOpen")]
		bool IsOpen { get; }

		[Export ("getMTU")]
		ushort Mtu { get; }

		[Export ("isTransmissionPaused")]
		bool IsTransmissionPaused { get; }

		[Internal]
		[Export ("writeAsync:length:refcon:")]
		int _WriteAsync (IntPtr data, ushort length, IntPtr refcon);

		[Internal]
		[Export ("writeSync:length:")]
		int _WriteSync (IntPtr data, ushort length);

		[Export ("setSerialParameters:dataBits:parity:stopBits:")]
		int SetSerialParameters (uint speed, byte dataBits, BluetoothRfcommParityType parity, byte stopBits);

		[Export ("sendRemoteLineStatus:")]
		int SendRemoteLineStatus (BluetoothRfcommLineStatus lineStatus);

		[Export ("setDelegate:")]
		int SetDelegate ([NullAllowed] NSObject channelDelegate);

		[NullAllowed, Export ("delegate")]
		NSObject WeakDelegate { get; }

		[Export ("getChannelID")]
		byte ChannelId { get; }

		[Export ("isIncoming")]
		bool IsIncoming { get; }

		[NullAllowed, Export ("getDevice")]
		IOBluetoothDevice Device { get; }

		[Export ("getObjectID")]
		nuint ObjectId { get; }

		[Export ("registerForChannelCloseNotification:selector:")]
		[return: NullAllowed]
		IOBluetoothUserNotification RegisterForChannelCloseNotification (NSObject observer, Selector selector);
	}

	interface IIOBluetoothRfcommChannelDelegate { }

	[NoMacCatalyst]
	[Protocol (BackwardsCompatibleCodeGeneration = false, Name = "IOBluetoothRFCOMMChannelDelegate"), Model]
	[BaseType (typeof (NSObject))]
	interface IOBluetoothRfcommChannelDelegate {
		[Export ("rfcommChannelData:data:length:")]
		void ChannelData (IOBluetoothRfcommChannel rfcommChannel, IntPtr dataPointer, nuint dataLength);

		[Export ("rfcommChannelOpenComplete:status:")]
		void ChannelOpenComplete (IOBluetoothRfcommChannel rfcommChannel, int error);

		[Export ("rfcommChannelClosed:")]
		void ChannelClosed (IOBluetoothRfcommChannel rfcommChannel);

		[Export ("rfcommChannelControlSignalsChanged:")]
		void ChannelControlSignalsChanged (IOBluetoothRfcommChannel rfcommChannel);

		[Export ("rfcommChannelFlowControlChanged:")]
		void ChannelFlowControlChanged (IOBluetoothRfcommChannel rfcommChannel);

		[Export ("rfcommChannelWriteComplete:refcon:status:")]
		void ChannelWriteComplete (IOBluetoothRfcommChannel rfcommChannel, IntPtr refcon, int error);

		[Export ("rfcommChannelWriteComplete:refcon:status:bytesWritten:")]
		void ChannelWriteComplete (IOBluetoothRfcommChannel rfcommChannel, IntPtr refcon, int error, nuint length);

		[Export ("rfcommChannelQueueSpaceAvailable:")]
		void ChannelQueueSpaceAvailable (IOBluetoothRfcommChannel rfcommChannel);
	}

	[NoMacCatalyst]
	enum IOBluetoothHandsFreeIndicator {
		[Field ("IOBluetoothHandsFreeIndicatorService", "IOBluetooth")]
		Service,

		[Field ("IOBluetoothHandsFreeIndicatorCall", "IOBluetooth")]
		Call,

		[Field ("IOBluetoothHandsFreeIndicatorCallSetup", "IOBluetooth")]
		CallSetup,

		[Field ("IOBluetoothHandsFreeIndicatorCallHeld", "IOBluetooth")]
		CallHeld,

		[Field ("IOBluetoothHandsFreeIndicatorSignal", "IOBluetooth")]
		Signal,

		[Field ("IOBluetoothHandsFreeIndicatorRoam", "IOBluetooth")]
		Roam,

		[Field ("IOBluetoothHandsFreeIndicatorBattChg", "IOBluetooth")]
		BatteryCharge,
	}

	// The keys of the dictionary passed to IOBluetoothHandsFreeDeviceDelegate.CurrentCall.
	[NoMacCatalyst]
	[Static]
	interface IOBluetoothHandsFreeCallKeys {
		[Field ("IOBluetoothHandsFreeCallIndex", "IOBluetooth")]
		NSString Index { get; }

		[Field ("IOBluetoothHandsFreeCallDirection", "IOBluetooth")]
		NSString Direction { get; }

		[Field ("IOBluetoothHandsFreeCallStatus", "IOBluetooth")]
		NSString Status { get; }

		[Field ("IOBluetoothHandsFreeCallMode", "IOBluetooth")]
		NSString Mode { get; }

		[Field ("IOBluetoothHandsFreeCallMultiparty", "IOBluetooth")]
		NSString Multiparty { get; }

		[Field ("IOBluetoothHandsFreeCallNumber", "IOBluetooth")]
		NSString Number { get; }

		[Field ("IOBluetoothHandsFreeCallType", "IOBluetooth")]
		NSString Type { get; }

		[Field ("IOBluetoothHandsFreeCallName", "IOBluetooth")]
		NSString Name { get; }
	}

	// The keys of the dictionary passed to IOBluetoothHandsFreeDeviceDelegate.IncomingSms.
	[NoMacCatalyst]
	[Static]
	interface IOBluetoothSmsPduKeys {
		[Field ("IOBluetoothPDUServicCenterAddress", "IOBluetooth")]
		NSString ServiceCenterAddress { get; }

		[Field ("IOBluetoothPDUServiceCenterAddressType", "IOBluetooth")]
		NSString ServiceCenterAddressType { get; }

		[Field ("IOBluetoothPDUType", "IOBluetooth")]
		NSString Type { get; }

		[Field ("IOBluetoothPDUOriginatingAddress", "IOBluetooth")]
		NSString OriginatingAddress { get; }

		[Field ("IOBluetoothPDUOriginatingAddressType", "IOBluetooth")]
		NSString OriginatingAddressType { get; }

		[Field ("IOBluetoothPDUProtocolID", "IOBluetooth")]
		NSString ProtocolId { get; }

		[Field ("IOBluetoothPDUTimestamp", "IOBluetooth")]
		NSString Timestamp { get; }

		[Field ("IOBluetoothPDUEncoding", "IOBluetooth")]
		NSString Encoding { get; }

		[Field ("IOBluetoothPDUUserData", "IOBluetooth")]
		NSString UserData { get; }
	}

	interface IIOBluetoothHandsFreeDelegate { }

	[NoMacCatalyst]
	[Protocol (BackwardsCompatibleCodeGeneration = false), Model]
	[BaseType (typeof (NSObject))]
	interface IOBluetoothHandsFreeDelegate {
		[Export ("handsFree:connected:")]
		void Connected (IOBluetoothHandsFree device, [BindAs (typeof (int))] NSNumber status);

		[Export ("handsFree:disconnected:")]
		void Disconnected (IOBluetoothHandsFree device, [BindAs (typeof (int))] NSNumber status);

		[Export ("handsFree:scoConnectionOpened:")]
		void ScoConnectionOpened (IOBluetoothHandsFree device, [BindAs (typeof (int))] NSNumber status);

		[Export ("handsFree:scoConnectionClosed:")]
		void ScoConnectionClosed (IOBluetoothHandsFree device, [BindAs (typeof (int))] NSNumber status);
	}

	[NoMacCatalyst]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface IOBluetoothHandsFree {
		[Export ("supportedFeatures")]
		uint SupportedFeatures { get; set; }

		[Export ("inputVolume")]
		float InputVolume { get; set; }

		[Export ("inputMuted")]
		bool InputMuted { [Bind ("isInputMuted")] get; set; }

		[Export ("outputVolume")]
		float OutputVolume { get; set; }

		[Export ("outputMuted")]
		bool OutputMuted { [Bind ("isOutputMuted")] get; set; }

		[Export ("device", ArgumentSemantic.Retain)]
		IOBluetoothDevice Device { get; }

		[Export ("deviceSupportedFeatures")]
		uint DeviceSupportedFeatures { get; }

		[Export ("deviceSupportedSMSServices")]
		uint DeviceSupportedSmsServices { get; }

		[Export ("deviceCallHoldModes")]
		uint DeviceCallHoldModes { get; }

		[Export ("SMSMode")]
		IOBluetoothSmsMode SmsMode { get; }

		[Export ("SMSEnabled")]
		bool SmsEnabled { [Bind ("isSMSEnabled")] get; }

		[NullAllowed, Wrap ("WeakDelegate")]
		IIOBluetoothHandsFreeDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Assign)]
		NSObject WeakDelegate { get; set; }

		[Internal]
		[Export ("indicator:")]
		int _GetIndicator (NSString indicatorName);

		[Internal]
		[Export ("setIndicator:value:")]
		void _SetIndicator (NSString indicatorName, int value);

		[Export ("initWithDevice:delegate:")]
		NativeHandle Constructor (IOBluetoothDevice device, [NullAllowed] IIOBluetoothHandsFreeDelegate delegateObject);

		[Export ("connect")]
		void Connect ();

		[Export ("disconnect")]
		void Disconnect ();

		[Export ("connected")]
		bool Connected { [Bind ("isConnected")] get; }

		[Export ("connectSCO")]
		void ConnectSco ();

		[Export ("disconnectSCO")]
		void DisconnectSco ();

		[Export ("isSCOConnected")]
		bool IsScoConnected { get; }
	}

	interface IIOBluetoothHandsFreeAudioGatewayDelegate { }

	[NoMacCatalyst]
	[Protocol (BackwardsCompatibleCodeGeneration = false), Model]
	[BaseType (typeof (NSObject))]
	interface IOBluetoothHandsFreeAudioGatewayDelegate : IOBluetoothHandsFreeDelegate {
		[Export ("handsFree:hangup:")]
		void Hangup (IOBluetoothHandsFreeAudioGateway device, [BindAs (typeof (int))] NSNumber hangup);

		[Export ("handsFree:redial:")]
		void Redial (IOBluetoothHandsFreeAudioGateway device, [BindAs (typeof (int))] NSNumber redial);
	}

	[NoMacCatalyst]
	[BaseType (typeof (IOBluetoothHandsFree))]
	[DisableDefaultCtor]
	interface IOBluetoothHandsFreeAudioGateway {
		[Export ("initWithDevice:delegate:")]
		NativeHandle Constructor (IOBluetoothDevice device, [NullAllowed] IIOBluetoothHandsFreeAudioGatewayDelegate delegateObject);

		[Export ("createIndicator:min:max:currentValue:")]
		void CreateIndicator (string indicatorName, int minValue, int maxValue, int currentValue);

		[Export ("processATCommand:")]
		void ProcessAtCommand (string atCommand);

		[Export ("sendOKResponse")]
		void SendOkResponse ();

		[Export ("sendResponse:")]
		void SendResponse (string response);

		[Export ("sendResponse:withOK:")]
		void SendResponse (string response, bool withOk);
	}

	interface IIOBluetoothHandsFreeDeviceDelegate { }

	[NoMacCatalyst]
	[Protocol (BackwardsCompatibleCodeGeneration = false), Model]
	[BaseType (typeof (NSObject))]
	interface IOBluetoothHandsFreeDeviceDelegate : IOBluetoothHandsFreeDelegate {
		[Export ("handsFree:isServiceAvailable:")]
		void IsServiceAvailable (IOBluetoothHandsFreeDevice device, [BindAs (typeof (bool))] NSNumber isServiceAvailable);

		[Export ("handsFree:isCallActive:")]
		void IsCallActive (IOBluetoothHandsFreeDevice device, [BindAs (typeof (bool))] NSNumber isCallActive);

		[Export ("handsFree:callSetupMode:")]
		void CallSetupMode (IOBluetoothHandsFreeDevice device, [BindAs (typeof (int))] NSNumber callSetupMode);

		[Export ("handsFree:callHoldState:")]
		void CallHoldState (IOBluetoothHandsFreeDevice device, [BindAs (typeof (int))] NSNumber callHoldState);

		[Export ("handsFree:signalStrength:")]
		void SignalStrength (IOBluetoothHandsFreeDevice device, [BindAs (typeof (int))] NSNumber signalStrength);

		[Export ("handsFree:isRoaming:")]
		void IsRoaming (IOBluetoothHandsFreeDevice device, [BindAs (typeof (bool))] NSNumber isRoaming);

		[Export ("handsFree:batteryCharge:")]
		void BatteryCharge (IOBluetoothHandsFreeDevice device, [BindAs (typeof (int))] NSNumber batteryCharge);

		[Export ("handsFree:incomingCallFrom:")]
		void IncomingCallFrom (IOBluetoothHandsFreeDevice device, string number);

		[Export ("handsFree:ringAttempt:")]
		void RingAttempt (IOBluetoothHandsFreeDevice device, [BindAs (typeof (int))] NSNumber ringAttempt);

		[Export ("handsFree:currentCall:")]
		void CurrentCall (IOBluetoothHandsFreeDevice device, NSDictionary currentCall);

		[Export ("handsFree:subscriberNumber:")]
		void SubscriberNumber (IOBluetoothHandsFreeDevice device, string subscriberNumber);

		[Export ("handsFree:incomingSMS:")]
		void IncomingSms (IOBluetoothHandsFreeDevice device, NSDictionary sms);

		[Export ("handsFree:unhandledResultCode:")]
		void UnhandledResultCode (IOBluetoothHandsFreeDevice device, string resultCode);
	}

	[NoMacCatalyst]
	[BaseType (typeof (IOBluetoothHandsFree))]
	[DisableDefaultCtor]
	interface IOBluetoothHandsFreeDevice {
		[Export ("initWithDevice:delegate:")]
		NativeHandle Constructor (IOBluetoothDevice device, [NullAllowed] IIOBluetoothHandsFreeDeviceDelegate delegateObject);

		[Export ("dialNumber:")]
		void DialNumber (string number);

		[Export ("memoryDial:")]
		void MemoryDial (int memoryLocation);

		[Export ("redial")]
		void Redial ();

		[Export ("endCall")]
		void EndCall ();

		[Export ("acceptCall")]
		void AcceptCall ();

		[Export ("acceptCallOnPhone")]
		void AcceptCallOnPhone ();

		[Export ("sendDTMF:")]
		void SendDtmf (string character);

		[Export ("subscriberNumber")]
		void RequestSubscriberNumber ();

		[Export ("currentCallList")]
		void RequestCurrentCallList ();

		[Export ("releaseHeldCalls")]
		void ReleaseHeldCalls ();

		[Export ("releaseActiveCalls")]
		void ReleaseActiveCalls ();

		[Export ("releaseCall:")]
		void ReleaseCall (int index);

		[Export ("holdCall")]
		void HoldCall ();

		[Export ("placeAllOthersOnHold:")]
		void PlaceAllOthersOnHold (int index);

		[Export ("addHeldCall")]
		void AddHeldCall ();

		[Export ("callTransfer")]
		void TransferCall ();

		[Export ("transferAudioToComputer")]
		void TransferAudioToComputer ();

		[Export ("transferAudioToPhone")]
		void TransferAudioToPhone ();

		[Export ("sendSMS:message:")]
		void SendSms (string number, string message);

		[Export ("sendATCommand:")]
		void SendAtCommand (string atCommand);

		[Export ("sendATCommand:timeout:selector:target:")]
		void SendAtCommand (string atCommand, float timeout, Selector selector, NSObject target);
	}

	[NoMacCatalyst]
	[BaseType (typeof (NSObject), Name = "OBEXSession")]
	[DisableDefaultCtor]
	interface ObexSession {
		[Export ("getMaxPacketLength")]
		ushort MaxPacketLength { get; }

		[Export ("hasOpenOBEXConnection")]
		bool HasOpenObexConnection { get; }
	}

	[NoMacCatalyst]
	[BaseType (typeof (ObexSession), Name = "IOBluetoothOBEXSession")]
	[DisableDefaultCtor]
	interface IOBluetoothObexSession : IOBluetoothRfcommChannelDelegate {
		[Static]
		[Export ("withSDPServiceRecord:")]
		[return: NullAllowed]
		IOBluetoothObexSession Create (IOBluetoothSdpServiceRecord serviceRecord);

		[Static]
		[Export ("withDevice:channelID:")]
		[return: NullAllowed]
		IOBluetoothObexSession Create (IOBluetoothDevice device, byte channelId);

		[Export ("initWithSDPServiceRecord:")]
		NativeHandle Constructor (IOBluetoothSdpServiceRecord serviceRecord);

		[Export ("initWithDevice:channelID:")]
		NativeHandle Constructor (IOBluetoothDevice device, byte channelId);

		[NullAllowed, Export ("getRFCOMMChannel")]
		IOBluetoothRfcommChannel RfcommChannel { get; }

		[NullAllowed, Export ("getDevice")]
		IOBluetoothDevice Device { get; }

		[Export ("isSessionTargetAMac")]
		bool IsSessionTargetAMac { get; }
	}

	[NoMacCatalyst]
	[Static]
	interface ObexFileTransferServicesKeys {
		[Field ("kFTSProgressBytesTransferredKey", "IOBluetooth")]
		NSString ProgressBytesTransferred { get; }

		[Field ("kFTSProgressBytesTotalKey", "IOBluetooth")]
		NSString ProgressBytesTotal { get; }

		[Field ("kFTSProgressPercentageKey", "IOBluetooth")]
		NSString ProgressPercentage { get; }

		[Field ("kFTSProgressEstimatedTimeKey", "IOBluetooth")]
		NSString ProgressEstimatedTime { get; }

		[Field ("kFTSProgressTimeElapsedKey", "IOBluetooth")]
		NSString ProgressTimeElapsed { get; }

		[Field ("kFTSProgressTransferRateKey", "IOBluetooth")]
		NSString ProgressTransferRate { get; }

		[Field ("kFTSListingNameKey", "IOBluetooth")]
		NSString ListingName { get; }

		[Field ("kFTSListingTypeKey", "IOBluetooth")]
		NSString ListingType { get; }

		[Field ("kFTSListingSizeKey", "IOBluetooth")]
		NSString ListingSize { get; }
	}

	[NoMacCatalyst]
	[Protocol (IsInformal = true, BackwardsCompatibleCodeGeneration = false, Name = "OBEXFileTransferServicesDelegate")]
	interface ObexFileTransferServicesDelegate {
		[Export ("fileTransferServicesConnectionComplete:error:")]
		void ConnectionComplete (ObexFileTransferServices services, int error);

		[Export ("fileTransferServicesDisconnectionComplete:error:")]
		void DisconnectionComplete (ObexFileTransferServices services, int error);

		[Export ("fileTransferServicesAbortComplete:error:")]
		void AbortComplete (ObexFileTransferServices services, int error);

		[Export ("fileTransferServicesRemoveItemComplete:error:removedItem:")]
		void RemoveItemComplete (ObexFileTransferServices services, int error, [NullAllowed] string itemName);

		[Export ("fileTransferServicesCreateFolderComplete:error:folder:")]
		void CreateFolderComplete (ObexFileTransferServices services, int error, [NullAllowed] string folderName);

		[Export ("fileTransferServicesPathChangeComplete:error:finalPath:")]
		void PathChangeComplete (ObexFileTransferServices services, int error, [NullAllowed] string path);

		[Export ("fileTransferServicesRetrieveFolderListingComplete:error:listing:")]
		void RetrieveFolderListingComplete (ObexFileTransferServices services, int error, [NullAllowed] NSDictionary [] listing);

		[Export ("fileTransferServicesFilePreparationComplete:error:")]
		void FilePreparationComplete (ObexFileTransferServices services, int error);

		[Export ("fileTransferServicesSendFileProgress:transferProgress:")]
		void SendFileProgress (ObexFileTransferServices services, NSDictionary progressDescription);

		[Export ("fileTransferServicesSendFileComplete:error:")]
		void SendFileComplete (ObexFileTransferServices services, int error);

		[Export ("fileTransferServicesCopyRemoteFileProgress:transferProgress:")]
		void CopyRemoteFileProgress (ObexFileTransferServices services, NSDictionary progressDescription);

		[Export ("fileTransferServicesCopyRemoteFileComplete:error:")]
		void CopyRemoteFileComplete (ObexFileTransferServices services, int error);
	}

	[NoMacCatalyst]
	[BaseType (typeof (NSObject), Name = "OBEXFileTransferServices")]
	[DisableDefaultCtor]
	interface ObexFileTransferServices {
		[NullAllowed, Export ("delegate", ArgumentSemantic.Assign)]
		NSObject WeakDelegate { get; set; }

		[Static]
		[Export ("withOBEXSession:")]
		[return: NullAllowed]
		ObexFileTransferServices Create (IOBluetoothObexSession session);

		[Export ("initWithOBEXSession:")]
		NativeHandle Constructor (IOBluetoothObexSession session);

		[NullAllowed, Export ("currentPath")]
		string CurrentPath { get; }

		[Export ("isBusy")]
		bool IsBusy { get; }

		[Export ("isConnected")]
		bool IsConnected { get; }

		[Export ("connectToFTPService")]
		int ConnectToFtpService ();

		[Export ("connectToObjectPushService")]
		int ConnectToObjectPushService ();

		[Export ("disconnect")]
		int Disconnect ();

		[Export ("changeCurrentFolderToRoot")]
		int ChangeCurrentFolderToRoot ();

		[Export ("changeCurrentFolderBackward")]
		int ChangeCurrentFolderBackward ();

		[Export ("changeCurrentFolderForwardToPath:")]
		int ChangeCurrentFolderForward (string dirName);

		[Export ("createFolder:")]
		int CreateFolder (string dirName);

		[Export ("removeItem:")]
		int RemoveItem (string itemName);

		[Export ("retrieveFolderListing")]
		int RetrieveFolderListing ();

		[Export ("sendFile:")]
		int SendFile (string localPathAndName);

		[Export ("copyRemoteFile:toLocalPath:")]
		int CopyRemoteFile (string remoteFileName, string localPathAndName);

		[Export ("sendData:type:name:")]
		int SendData (NSData data, [NullAllowed] string type, string name);

		[Export ("getDefaultVCard:")]
		int GetDefaultVCard (string localPathAndName);

		[Export ("abort")]
		int Abort ();
	}
}
