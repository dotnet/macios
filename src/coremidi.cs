//
// coremidi.cs: API definition for CoreMidi's Foundation based types
//
// Authors:
//   Miguel de Icaza
//
// Copyright 2012 Xamarin Inc
//
//
// Permission is hereby granted, free of charge, to any person obtaining
// a copy of this software and associated documentation files (the
// "Software"), to deal in the Software without restriction, including
// without limitation the rights to use, copy, modify, merge, publish,
// distribute, sublicense, and/or sell copies of the Software, and to
// permit persons to whom the Software is furnished to do so, subject to
// the following conditions:
// 
// The above copyright notice and this permission notice shall be
// included in all copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
// EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
// MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND
// NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE
// LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION
// OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION
// WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
//
using CoreGraphics;

using MidiObjectRef = System.Int32;
using MidiEndpointRef = System.Int32;
using MidiUmpFunctionBlockId = System.Byte;
using MidiUmpGroupNumber = System.Byte;
using MidiChannelNumber = System.Byte;

#if TVOS
using MidiEndpoint = System.Object;
using MidiCIDeviceIdentification = System.Object;
using MidiCIDeviceIdentification_Blittable = System.Object;
using MidiCIProfileId = System.Object;
using Midi2DeviceManufacturer = System.Object;
using Midi2DeviceRevisionLevel = System.Object;
#endif

namespace CoreMidi {


	/// <summary>An enumeration whose values specify which hosts are eligible to connect to a MIDI network session.</summary>
	/// <remarks>To be added.</remarks>
	[TV (15, 0)]
	[MacCatalyst (13, 1)]
	// NSUInteger -> MIDINetworkSession.h
	[Native]
	public enum MidiNetworkConnectionPolicy : ulong {
		/// <summary>To be added.</summary>
		NoOne,
		/// <summary>To be added.</summary>
		HostsInContactsList,
		/// <summary>To be added.</summary>
		Anyone,
	}

	/// <summary>Enumerates the MIDI protocol versions.</summary>
	[iOS (14, 0), TV (15, 0)]
	[MacCatalyst (14, 0)]
	[NativeName ("MIDIProtocolID")]
	public enum MidiProtocolId {
		/// <summary>MIDI 1.0.</summary>
		Protocol_1_0 = 1,
		/// <summary>MIDI 2.0.</summary>
		Protocol_2_0 = 2,
	}

	/// <summary>Enumerates the status values of MIDI channel voice messages.</summary>
	[iOS (14, 0), TV (15, 0)]
	[MacCatalyst (14, 0)]
	[NativeName ("MIDICVStatus")]
	public enum MidiCVStatus : uint {
		/// <summary>A registered parameter number controller message.</summary>
		RegisteredPnc = 0,
		/// <summary>An assignable parameter number controller message.</summary>
		AssignablePnc = 1,
		/// <summary>A registered per-note controller message.</summary>
		RegisteredControl = 2,
		/// <summary>An assignable per-note controller message.</summary>
		AssignableControl = 3,
		/// <summary>A relative registered parameter number controller message.</summary>
		RelRegisteredControl = 4,
		/// <summary>A relative assignable parameter number controller message.</summary>
		RelAssignableControl = 5,
		/// <summary>A per-note pitch bend message.</summary>
		PerNotePitchBend = 6,
		// 7 is not present in the headers..
		/// <summary>A note off message.</summary>
		NoteOff = 8,
		/// <summary>A note on message.</summary>
		NoteOn = 9,
		/// <summary>A polyphonic key pressure message.</summary>
		PolyPressure = 10,
		/// <summary>A control change message.</summary>
		ControlChange = 11,
		/// <summary>A program change message.</summary>
		ProgramChange = 12,
		/// <summary>A channel pressure message.</summary>
		ChannelPressure = 13,
		/// <summary>A pitch bend message.</summary>
		PitchBend = 14,
		/// <summary>A per-note management message.</summary>
		PerNoteMgmt = 15,
	}

	/// <summary>Enumerates the message types of a Universal MIDI Packet (UMP).</summary>
	[iOS (14, 0), TV (15, 0)]
	[MacCatalyst (14, 0)]
	[NativeName ("MIDIMessageType")]
	public enum MidiMessageType : uint {
		/// <summary>A utility message.</summary>
		Utility = 0,
		/// <summary>A system common or system real-time message.</summary>
		System = 1,
		/// <summary>A MIDI 1.0 channel voice message.</summary>
		ChannelVoice1 = 2,
		/// <summary>A 7-bit system exclusive message.</summary>
		SysEx = 3,
		/// <summary>A MIDI 2.0 channel voice message.</summary>
		ChannelVoice2 = 4,
		/// <summary>A 128-bit data message.</summary>
		Data128 = 5,
		/// <summary>A flex data message.</summary>
		FlexData = 0xD,
		/// <summary>An alias for <see cref="Stream" />.</summary>
#if !XAMCORE_5_0
		[Deprecated (PlatformName.iOS, 18, 0, message: "Use 'Stream' instead.")]
		[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "Use 'Stream' instead.")]
		[Deprecated (PlatformName.TvOS, 18, 0, message: "Use 'Stream' instead.")]
		[Deprecated (PlatformName.MacOSX, 15, 0, message: "Use 'Stream' instead.")]
		UnknownF = Stream,
#endif
		/// <summary>A UMP stream message.</summary>
		Stream = 0xF,
		/// <summary>An invalid message type.</summary>
		Invalid = 0xFF,
	}

	/// <summary>Enumerates the status values of system exclusive messages.</summary>
	[iOS (14, 0), TV (15, 0)]
	[MacCatalyst (14, 0)]
	[NativeName ("MIDISysExStatus")]
	public enum MidiSysExStatus : uint {
		/// <summary>The message contains the complete system exclusive data.</summary>
		Complete = 0,
		/// <summary>The message contains the start of the system exclusive data.</summary>
		Start = 1,
		/// <summary>The message contains a continuation of the system exclusive data.</summary>
		Continue = 2,
		/// <summary>The message contains the end of the system exclusive data.</summary>
		End = 3,
		/// <summary>The message is the header of a mixed data set.</summary>
		MixedDataSetHeader = 8,
		/// <summary>The message is the payload of a mixed data set.</summary>
		MixedDataSetPayload = 9,
	}

	/// <summary>Enumerates the status values of MIDI system messages.</summary>
	[iOS (14, 0), TV (15, 0)]
	[MacCatalyst (14, 0)]
	[NativeName ("MIDISystemStatus")]
	public enum MidiSystemStatus : uint {
		/// <summary>Marks the start of a system exclusive message.</summary>
		StartOfExclusive = 240,
		/// <summary>Marks the end of a system exclusive message.</summary>
		EndOfExclusive = 247,
		/// <summary>A MIDI time code quarter frame message.</summary>
		Mtc = 241,
		/// <summary>A song position pointer message.</summary>
		SongPosPointer = 242,
		/// <summary>A song select message.</summary>
		SongSelect = 243,
		/// <summary>A tune request message.</summary>
		TuneRequest = 246,
		/// <summary>A timing clock message.</summary>
		TimingClock = 248,
		/// <summary>A message that starts playback.</summary>
		Start = 250,
		/// <summary>A message that continues playback.</summary>
		Continue = 251,
		/// <summary>A message that stops playback.</summary>
		Stop = 252,
		/// <summary>An active sensing message.</summary>
		ActiveSending = 254,
		/// <summary>A system reset message.</summary>
		SystemReset = 255,
	}

	/// <summary>Enumerates the kinds of attributes that can be attached to a MIDI 2.0 note.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), TV (15, 0)]
	[NativeName ("MIDINoteAttribute")]
	public enum MidiNoteAttribute : byte {
		/// <summary>The note has no attribute.</summary>
		None = 0,
		/// <summary>The attribute is defined by the device manufacturer.</summary>
		ManufacturerSpecific = 1,
		/// <summary>The attribute is defined by a MIDI-CI profile.</summary>
		ProfileSpecific = 2,
		/// <summary>The attribute is a pitch.</summary>
		Pitch = 3,
	}

	/// <summary>Enumerates the options of a per-note management message.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), TV (15, 0)]
	[NativeName ("MIDIPerNoteManagementOptions")]
	[Flags]
	public enum MidiPerNoteManagementOptions : byte {
		/// <summary>Reset the per-note controllers to their default values.</summary>
		Reset = 1 << 0,
		/// <summary>Detach the per-note controllers from the note.</summary>
		Detach = 1 << 1,
	}

	/// <summary>Enumerates the options of a program change message.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), TV (15, 0)]
	[NativeName ("MIDIProgramChangeOptions")]
	[Flags]
	public enum MidiProgramChangeOptions : byte {
		/// <summary>The bank value in the message is valid.</summary>
		BankValid = 1 << 0,
	}

	/// <summary>Enumerates the status values of MIDI utility messages.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), TV (15, 0)]
	[NativeName ("MIDIUtilityStatus")]
	public enum MidiUtilityStatus : uint {
		/// <summary>A message that does nothing.</summary>
		Noop = 0,
		/// <summary>A jitter reduction clock message.</summary>
		JitterReductionClock = 1,
		/// <summary>A jitter reduction timestamp message.</summary>
		JitterReductionTimestamp = 2,
		/// <summary>A message that sets the number of delta clockstamp ticks per quarter note.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		DeltaClockstampTicksPerQuarterNote = 0x3,
		/// <summary>A message that gives the number of ticks since the last event.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		TicksSinceLastEvent = 0x4,
	}

	/// <summary>Enumerates the status values of UMP stream messages.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[NativeName ("UMPStreamMessageStatus")]
	public enum UmpStreamMessageStatus : uint {
		/// <summary>A message that asks for information about an endpoint.</summary>
		EndpointDiscovery = 0x00,
		/// <summary>A message that provides information about an endpoint.</summary>
		EndpointInfoNotification = 0x01,
		/// <summary>A message that provides the identity of a device.</summary>
		DeviceIdentityNotification = 0x02,
		/// <summary>A message that provides the name of an endpoint.</summary>
		EndpointNameNotification = 0x03,
		/// <summary>A message that provides the product instance identifier of an endpoint.</summary>
		ProductInstanceIDNotification = 0x04,
		/// <summary>A message that requests a stream configuration.</summary>
		StreamConfigurationRequest = 0x05,
		/// <summary>A message that provides the stream configuration.</summary>
		StreamConfigurationNotification = 0x06,
		/// <summary>A message that asks for information about function blocks.</summary>
		FunctionBlockDiscovery = 0x10,
		/// <summary>A message that provides information about a function block.</summary>
		FunctionBlockInfoNotification = 0x11,
		/// <summary>A message that provides the name of a function block.</summary>
		FunctionBlockNameNotification = 0x12,
		/// <summary>A message that marks the start of a clip.</summary>
		StartOfClip = 0x20,
		/// <summary>A message that marks the end of a clip.</summary>
		EndOfClip = 0x21,
	}

	/// <summary>Enumerates whether a function block works as a MIDI 1.0 port, and its bandwidth limits.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[NativeName ("MIDIUMPFunctionBlockMIDI1Info")]
	public enum MidiUmpFunctionBlockMidi1Info {
		/// <summary>The function block isn't a MIDI 1.0 port.</summary>
		NotMidi1 = 0,
		/// <summary>The function block is a MIDI 1.0 port without a bandwidth limit.</summary>
		UnrestrictedBandwidth = 1,
		/// <summary>The function block is a MIDI 1.0 port limited to the bandwidth of a MIDI 1.0 connection.</summary>
		RestrictedBandwidth = 2,
	}

	/// <summary>Enumerates the hints a function block gives about how a user interface should present it.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[NativeName ("MIDIUMPFunctionBlockUIHint")]
	public enum MidiUmpFunctionBlockUIHint {
		/// <summary>There's no hint.</summary>
		Unknown = 0,
		/// <summary>The function block mainly receives data.</summary>
		Receiver = 1,
		/// <summary>The function block mainly sends data.</summary>
		Sender = 2,
		/// <summary>The function block both sends and receives data.</summary>
		SenderReceiver = 3,
	}

	/// <summary>Enumerates the data directions of a function block.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[NativeName ("MIDIUMPFunctionBlockDirection")]
	public enum MidiUmpFunctionBlockDirection {
		/// <summary>The direction is unknown.</summary>
		Unknown = 0,
		/// <summary>The function block receives data.</summary>
		Input = 1,
		/// <summary>The function block sends data.</summary>
		Output = 2,
		/// <summary>The function block both sends and receives data.</summary>
		Bidirectional = 3,
	}

	/// <summary>Enumerates how a UMP stream message is split across packets.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[NativeName ("UMPStreamMessageFormat")]
	public enum UmpStreamMessageFormat : byte {
		/// <summary>The message is contained in a single packet.</summary>
		Complete = 0x00,
		/// <summary>The packet contains the start of the message.</summary>
		Start = 0x01,
		/// <summary>The packet contains a continuation of the message.</summary>
		Continuing = 0x02,
		/// <summary>The packet contains the end of the message.</summary>
		End = 0x03,
	}

	/// <summary>Enumerates the MIDI Capability Inquiry (MIDI-CI) categories a device supports.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[NativeName ("MIDICICategoryOptions")]
	public enum MidiCICategoryOptions : byte /* MIDIUInteger7 = typedef UInt8 MIDIUInteger7;   //! 7  bits usable; allowed values 0x0~0x7F */ {
		/// <summary>The device supports protocol negotiation.</summary>
		ProtocolNegotiation = (1 << 1),
		/// <summary>The device supports profile configuration.</summary>
		ProfileConfigurationSupported = (1 << 2),
		/// <summary>The device supports property exchange.</summary>
		PropertyExchangeSupported = (1 << 3),
		/// <summary>The device supports process inquiry.</summary>
		ProcessInquirySupported = (1 << 4),
	}

	/// <summary>Enumerates the kinds of devices that a MIDI-CI device can be.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[NativeName ("MIDICIDeviceType")]
	public enum MidiCIDeviceType : byte /* UInt8 */ {
		/// <summary>The device type is unknown.</summary>
		Unknown = 0,
		/// <summary>A device that uses the legacy MIDI 1.0 protocol.</summary>
		LegacyMidi1,
		/// <summary>A virtual device.</summary>
		Virtual,
		/// <summary>A USB MIDI device.</summary>
		UsbMidi,
	}

	/// <summary>Enumerates the MIDI-CI profile message types.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[NativeName ("MIDICIProfileMessageType")]
	public enum MidiCIProfileMessageType : byte /* MIDIUInteger7 = typedef UInt8 MIDIUInteger7;   //! 7  bits usable; allowed values 0x0~0x7F */ {
		/// <summary>A message that asks which profiles a device has.</summary>
		ProfileInquiry = 0x20,
		/// <summary>A reply to a profile inquiry.</summary>
		ReplyToProfileInquiry = 0x21,
		/// <summary>A message that turns a profile on.</summary>
		SetProfileOn = 0x22,
		/// <summary>A message that turns a profile off.</summary>
		SetProfileOff = 0x23,
		/// <summary>A message that reports that a profile was turned on.</summary>
		ProfileEnabledReport = 0x24,
		/// <summary>A message that reports that a profile was turned off.</summary>
		ProfileDisabledReport = 0x25,
		/// <summary>A message that reports that a profile was added.</summary>
		ProfileAdded = 0x26,
		/// <summary>A message that reports that a profile was removed.</summary>
		ProfileRemoved = 0x27,
		/// <summary>A message that asks for details about a profile.</summary>
		DetailsInquiry = 0x28,
		/// <summary>A reply to a profile details inquiry.</summary>
		ReplyToDetailsInquiry = 0x29,
		/// <summary>A message that carries data specific to a profile.</summary>
		ProfileSpecificData = 0x2F,
	}

	/// <summary>Enumerates the MIDI-CI property exchange message types.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[NativeName ("MIDICIPropertyExchangeMessageType")]
	public enum MidiCIPropertyExchangeMessageType : byte /* MIDIUInteger7 = typedef UInt8 MIDIUInteger7;   //! 7  bits usable; allowed values 0x0~0x7F */ {
		/// <summary>A message that asks which property exchange capabilities a device has.</summary>
		InquiryPropertyExchangeCapabilities = 0x30,
		/// <summary>A reply to a property exchange capabilities inquiry.</summary>
		ReplyToPropertyExchangeCapabilities = 0x31,
		/// <summary>Reserved for a message that asks whether property data is available.</summary>
		InquiryHasPropertyData_Reserved = 0x32,
		/// <summary>Reserved for a reply to the message that asks whether property data is available.</summary>
		InquiryReplyToHasPropertyData_Reserved = 0x33,
		/// <summary>A message that asks for property data.</summary>
		InquiryGetPropertyData = 0x34,
		/// <summary>A reply to a message that asks for property data.</summary>
		ReplyToGetProperty = 0x35,
		/// <summary>A message that sets property data.</summary>
		InquirySetPropertyData = 0x36,
		/// <summary>A reply to a message that sets property data.</summary>
		ReplyToSetPropertyData = 0x37,
		/// <summary>A message that starts or ends a subscription to property changes.</summary>
		Subscription = 0x38,
		/// <summary>A reply to a subscription message.</summary>
		ReplyToSubscription = 0x39,
		/// <summary>A message that notifies another device about an event.</summary>
		Notify = 0x3F,
	}

	/// <summary>Enumerates the MIDI-CI process inquiry message types.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[NativeName ("MIDICIProcessInquiryMessageType")]
	public enum MidiCIProcessInquiryMessageType : byte /* MIDIUInteger7 = typedef UInt8 MIDIUInteger7;   //! 7  bits usable; allowed values 0x0~0x7F */ {
		/// <summary>A message that asks which process inquiry capabilities a device has.</summary>
		InquiryProcessInquiryCapabilities = 0x40,
		/// <summary>A reply to a process inquiry capabilities message.</summary>
		ReplyToProcessInquiryCapabilities = 0x41,
		/// <summary>A message that asks for a report of the current MIDI messages.</summary>
		InquiryMidiMessageReport = 0x42,
		/// <summary>A reply to a MIDI message report inquiry.</summary>
		ReplyToMidiMessageReport = 0x43,
		/// <summary>A message that marks the end of a MIDI message report.</summary>
		EndOfMidiMessageReport = 0x44,
	}

	/// <summary>Enumerates the MIDI-CI management message types.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[NativeName ("MIDICIManagementMessageType")]
	public enum MidiCIManagementMessageType : byte /* MIDIUInteger7 = typedef UInt8 MIDIUInteger7;   //! 7  bits usable; allowed values 0x0~0x7F */ {
		/// <summary>A message that discovers other MIDI-CI devices.</summary>
		Discovery = 0x70,
		/// <summary>A reply to a discovery message.</summary>
		ReplyToDiscovery = 0x71,
		/// <summary>A message that asks for information about an endpoint.</summary>
		InquiryEndpointInformation = 0x72,
		/// <summary>A reply to an endpoint information inquiry.</summary>
		ReplyToEndpointInformation = 0x73,
		/// <summary>A message that acknowledges a previous message.</summary>
		MIDICIACK = 0x7D,
		/// <summary>A message that invalidates a MIDI-CI unique identifier (MUID).</summary>
		InvalidateMUID = 0x7E,
		/// <summary>A message that rejects a previous message.</summary>
		MIDICINAK = 0x7F,
	}

	/// <summary>Enumerates the scopes a MIDI-CI profile can apply to.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[NativeName ("MIDICIProfileType")]
	public enum MidiCIProfileType : byte /* UInt8  */ {
		/// <summary>The profile applies to a single channel.</summary>
		SingleChannel = 1,
		/// <summary>The profile applies to a group.</summary>
		Group = 2,
		/// <summary>The profile applies to a function block.</summary>
		FunctionBlock = 3,
		/// <summary>The profile applies to multiple channels.</summary>
		Multichannel = 4,
	}

	/// <summary>Enumerates what backs a MIDI-CI object.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[NativeName ("MIDIUMPCIObjectBackingType")]
	public enum MidiUmpCIObjectBackingType : byte /* UInt8  */ {
		/// <summary>The backing is unknown.</summary>
		Unknown = 0,
		/// <summary>The object is backed by a virtual device.</summary>
		Virtual,
		/// <summary>The object is backed by a driver device.</summary>
		DriverDevice,
		/// <summary>The object is backed by a USB MIDI device.</summary>
		UsbMidi,
	}

	/// <summary>Enumerates the special request identifiers used in MIDI-CI property exchange.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[NativeName ("MIDICIPropertyExchangeRequestID")]
	public enum MidiCIPropertyExchangeRequestID : byte /* UInt8  */ {
		/// <summary>The identifier of a request that couldn't be processed.</summary>
		BadRequest = 0xFF,
	}

	/// <summary>A remote MIDI host.</summary>
	///     
	///     <related type="externalDocumentation" href="https://developer.apple.com/library/ios/documentation/CoreMidi/Reference/MIDINetworkHost_ClassReference/index.html">Apple documentation for <c>MIDINetworkHost</c></related>
	[NoTV]
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject), Name = "MIDINetworkHost")]
	[DisableDefaultCtor]
	interface MidiNetworkHost {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("name", ArgumentSemantic.Retain)]
		string Name { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("address", ArgumentSemantic.Retain)]
		string Address { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("port")]
		nint Port { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[NullAllowed]
		[Export ("netServiceName", ArgumentSemantic.Retain)]
		string NetServiceName { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[NullAllowed]
		[Export ("netServiceDomain", ArgumentSemantic.Retain)]
		string NetServiceDomain { get; }

		/// <param name="hostName">To be added.</param>
		///         <param name="netService">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[Static]
		[Export ("hostWithName:netService:")]
		MidiNetworkHost Create (string hostName, NSNetService netService);

		/// <param name="hostName">To be added.</param>
		///         <param name="netServiceName">To be added.</param>
		///         <param name="netServiceDomain">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[Static]
		[Export ("hostWithName:netServiceName:netServiceDomain:")]
		MidiNetworkHost Create (string hostName, string netServiceName, string netServiceDomain);

		/// <param name="hostName">To be added.</param>
		/// <param name="address">To be added.</param>
		/// <param name="port">To be added.</param>
		/// <summary>To be added.</summary>
		/// <returns>To be added.</returns>
		/// <remarks>To be added.</remarks>
		[Static]
		[Export ("hostWithName:address:port:")]
		MidiNetworkHost Create (string hostName, string address, nint port);

		/// <param name="other">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[Export ("hasSameAddressAs:")]
		bool HasSameAddressAs (MidiNetworkHost other);
	}

	/// <summary>Global methods and constants for using CoreMidi.</summary>
	[NoTV]
	[MacCatalyst (13, 1)]
	[Static]
	interface Midi {
		[Field ("MIDINetworkNotificationContactsDidChange")]
		[Notification]
		NSString NetworkNotificationContactsDidChange { get; }

		[Field ("MIDINetworkNotificationSessionDidChange")]
		[Notification]
		NSString NetworkNotificationSessionDidChange { get; }

		/// <summary>Represents the value associated with the constant MIDINetworkBonjourServiceType</summary>
		///         <value>
		///         </value>
		///         <remarks>You can pass this type to <see cref="Foundation.NSNetServiceBrowser.SearchForServices(System.String,System.String)" /> to find MIDI devices available
		///         over bonjour.</remarks>
		[Field ("MIDINetworkBonjourServiceType")]
		NSString NetworkBonjourServiceType { get; }
	}

	/// <summary>A connection to a MIDI network host, using a <see cref="CoreMidi.MidiNetworkSession" />.</summary>
	///     
	///     <related type="externalDocumentation" href="https://developer.apple.com/library/ios/documentation/CoreMidi/Reference/MIDINetworkConnection_ClassReference/index.html">Apple documentation for <c>MIDINetworkConnection</c></related>
	[NoTV]
	[MacCatalyst (13, 1)]
	[DisableDefaultCtor]
	[BaseType (typeof (NSObject), Name = "MIDINetworkConnection")]
	interface MidiNetworkConnection {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("host", ArgumentSemantic.Retain)]
		MidiNetworkHost Host { get; }

		/// <param name="host">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[Static, Export ("connectionWithHost:")]
		MidiNetworkConnection FromHost (MidiNetworkHost host);
	}

	/// <summary>A singleton class that maintains the <see cref="CoreMidi.MidiNetworkConnection" />s between various MIDI entities.</summary>
	///     
	///     <related type="externalDocumentation" href="https://developer.apple.com/library/ios/documentation/CoreMidi/Reference/MIDINetworkSession_ClassReference/index.html">Apple documentation for <c>MIDINetworkSession</c></related>
	[NoTV]
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject), Name = "MIDINetworkSession")]
	// default 'init' crash the application
	[DisableDefaultCtor]
	interface MidiNetworkSession {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("enabled")]
		bool Enabled { [Bind ("isEnabled")] get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("networkPort")]
		nint NetworkPort { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("networkName")]
		string NetworkName { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("localName")]
		string LocalName { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("connectionPolicy")]
		MidiNetworkConnectionPolicy ConnectionPolicy { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Export ("defaultSession")]
		MidiNetworkSession DefaultSession { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("contacts")]
		NSSet Contacts { get; }

		/// <param name="contact">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[Export ("addContact:")]
		bool AddContact (MidiNetworkHost contact);

		/// <param name="contact">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[Export ("removeContact:")]
		bool RemoveContact (MidiNetworkHost contact);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("connections")]
		NSSet Connections { get; }

		/// <param name="connection">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[Export ("addConnection:")]
		bool AddConnection (MidiNetworkConnection connection);

		/// <param name="connection">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[Export ("removeConnection:")]
		bool RemoveConnection (MidiNetworkConnection connection);

		[Export ("sourceEndpoint")]
		[Internal]
		int /* MIDIObjectRef = UInt32 */ _SourceEndpoint { get; }

		[Wrap ("new MidiEndpoint (_SourceEndpoint)")]
		MidiEndpoint GetSourceEndpoint ();

		[Export ("destinationEndpoint")]
		[Internal]
		int /* MIDIObjectRef = UInt32 */ _DestinationEndpoint { get; }

		[Wrap ("new MidiEndpoint (_DestinationEndpoint)")]
		MidiEndpoint GetDestinationEndPoint ();
	}

	[NoTV]
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject), Name = "MIDICIProfile")]
	[DisableDefaultCtor]
	interface MidiCIProfile : NSSecureCoding {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("name")]
		string Name { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("profileID")]
		NSData ProfileId { get; }

		/// <param name="data">To be added.</param>
		/// <param name="inName">To be added.</param>
		/// <summary>To be added.</summary>
		/// <remarks>To be added.</remarks>
		[Export ("initWithData:name:")]
		NativeHandle Constructor (NSData data, string inName);

		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[Export ("initWithData:")]
		NativeHandle Constructor (NSData data);

		/* Notifications */
		[NoTV, Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MIDICIProfileWasUpdatedNotification")]
		[Notification]
		NSString WasUpdatedNotification { get; }

		[NoTV, Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MIDICIProfileWasRemovedNotification")]
		[Notification]
		NSString WasRemovedNotification { get; }
	}

	[NoTV]
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject), Name = "MIDICIProfileState")]
	[DisableDefaultCtor]
	interface MidiCIProfileState : NSSecureCoding {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("enabledProfiles")]
		MidiCIProfile [] EnabledProfiles { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("disabledProfiles")]
		MidiCIProfile [] DisabledProfiles { get; }

		/// <param name="enabled">To be added.</param>
		/// <param name="disabled">To be added.</param>
		/// <summary>To be added.</summary>
		/// <remarks>To be added.</remarks>
		[Export ("initWithEnabledProfiles:disabledProfiles:")]
		NativeHandle Constructor (MidiCIProfile [] enabled, MidiCIProfile [] disabled);

		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[Export ("initWithChannel:enabledProfiles:disabledProfiles:")]
		[Deprecated (PlatformName.iOS, 18, 0, message: "Use the other constructor instead (without the 'midiChannelNumber' parameter).")]
		[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "Use the other constructor instead (without the 'midiChannelNumber' parameter).")]
		[Deprecated (PlatformName.MacOSX, 15, 0, message: "Use the other constructor instead (without the 'midiChannelNumber' parameter).")]
		NativeHandle Constructor (byte midiChannelNumber, MidiCIProfile [] enabled, MidiCIProfile [] disabled);

		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[Export ("midiChannel")]
		byte MidiChannel { get; }
	}

	delegate void MidiCIProfileChangedHandler (MidiCISession session, byte channel, MidiCIProfile profile, bool enabled);
	delegate void MidiCIProfileSpecificDataHandler (MidiCISession session, byte channel, MidiCIProfile profile, NSData data);
	delegate void MidiCISessionDisconnectHandler ([NullAllowed] MidiCISession session, [NullAllowed] NSError error);

	[NoTV]
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject), Name = "MIDICISession")]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.iOS, 18, 0, message: "No longer supported.")]
	[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "No longer supported.")]
	[Deprecated (PlatformName.MacOSX, 15, 0, message: "No longer supported.")]
	interface MidiCISession {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("entity")]
		uint Entity { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("supportsProfileCapability")]
		bool SupportsProfileCapability { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("supportsPropertyCapability")]
		bool SupportsPropertyCapability { get; }

#if XAMCORE_5_0
		[Export ("deviceIdentification")]
		MidiCIDeviceIdentification DeviceIdentification { get; }
#else
		[Internal]
		[Export ("deviceIdentification")]
		MidiCIDeviceIdentification_Blittable _DeviceIdentification { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Wrap ("_DeviceIdentification.ToMidiCIDeviceIdentification ()", IsVirtual = true)]
		MidiCIDeviceIdentification DeviceIdentification { get; }
#endif

		/// <param name="channel">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[Export ("profileStateForChannel:")]
		MidiCIProfileState GetProfileState (byte channel);

		/// <param name="profile">To be added.</param>
		///         <param name="channel">To be added.</param>
		///         <param name="outError">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[Export ("enableProfile:onChannel:error:")]
		bool EnableProfile (MidiCIProfile profile, byte channel, [NullAllowed] out NSError outError);

		/// <param name="profile">To be added.</param>
		///         <param name="channel">To be added.</param>
		///         <param name="outError">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[Export ("disableProfile:onChannel:error:")]
		bool DisableProfile (MidiCIProfile profile, byte channel, [NullAllowed] out NSError outError);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[NullAllowed, Export ("profileChangedCallback", ArgumentSemantic.Assign)]
		MidiCIProfileChangedHandler ProfileChangedCallback { get; set; }

		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[Export ("initWithDiscoveredNode:dataReadyHandler:disconnectHandler:")]
		NativeHandle Constructor (MidiCIDiscoveredNode discoveredNode, Action dataReadyHandler, MidiCISessionDisconnectHandler disconnectHandler);

		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[Export ("sendProfile:onChannel:profileData:")]
		bool SendProfile (MidiCIProfile profile, byte channel, NSData profileSpecificData);

		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[Export ("deviceInfo")]
		MidiCIDeviceInfo DeviceInfo { get; }

		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[BindAs (typeof (ulong))]
		[Export ("maxSysExSize")]
		NSNumber MaxSysExSize { get; }

		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[BindAs (typeof (int))]
		[Export ("maxPropertyRequests")]
		NSNumber MaxPropertyRequests { get; }

		[Internal]
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[Export ("midiDestination")]
		MidiObjectRef _MidiDestination { get; }

		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[NullAllowed, Export ("profileSpecificDataHandler", ArgumentSemantic.Copy)]
		MidiCIProfileSpecificDataHandler ProfileSpecificDataHandler { get; set; }
	}

	[iOS (14, 0), NoTV]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject), Name = "MIDICIDeviceInfo")]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.iOS, 18, 0, message: "No longer supported.")]
	[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "No longer supported.")]
	[Deprecated (PlatformName.MacOSX, 15, 0, message: "No longer supported.")]
	interface MidiCIDeviceInfo : NSSecureCoding {
		[Export ("manufacturerID")]
		NSData ManufacturerId { get; }

		[Export ("family")]
		NSData Family { get; }

		[Export ("modelNumber")]
		NSData ModelNumber { get; }

		[Export ("revisionLevel")]
		NSData RevisionLevel { get; }

		[Internal]
		[Export ("midiDestination")]
		MidiObjectRef _MidiDestination { get; }

		[Wrap ("new MidiEndpoint (_MidiDestination)")]
		MidiEndpoint GetMidiDestination ();

		[Internal]
		[Export ("initWithDestination:manufacturer:family:model:revision:")]
		NativeHandle Constructor (MidiObjectRef midiDestination, NSData manufacturer, NSData family, NSData modelNumber, NSData revisionLevel);

		[Wrap ("this (midiDestination?.Handle ?? throw new ArgumentNullException (nameof (midiDestination)), manufacturer, family, modelNumber, revisionLevel)")]
		NativeHandle Constructor (MidiEndpoint midiDestination, NSData manufacturer, NSData family, NSData modelNumber, NSData revisionLevel);
	}

	[iOS (14, 0), NoTV]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject), Name = "MIDICIDiscoveredNode")]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.iOS, 18, 0, message: "No longer supported.")]
	[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "No longer supported.")]
	[Deprecated (PlatformName.MacOSX, 15, 0, message: "No longer supported.")]
	interface MidiCIDiscoveredNode : NSSecureCoding {
		[Internal]
		[Export ("destination")]
		MidiObjectRef _Destination { get; }

		[Wrap ("new MidiEndpoint (_Destination)")]
		MidiEndpoint GetDestination ();

		[Export ("deviceInfo")]
		MidiCIDeviceInfo DeviceInfo { get; }

		[Export ("supportsProfiles")]
		bool SupportsProfiles { get; }

		[Export ("supportsProperties")]
		bool SupportsProperties { get; }

		[Export ("maximumSysExSize")]
		[BindAs (typeof (ulong))]
		NSNumber MaximumSysExSize { get; }
	}

	delegate void MidiCIDiscoveryResponseDelegate (MidiCIDiscoveredNode [] discoveredNodes);

	[iOS (14, 0), NoTV]
	[MacCatalyst (14, 0)]
	[DisableDefaultCtor]
	[BaseType (typeof (NSObject), Name = "MIDICIDiscoveryManager")]
	[Deprecated (PlatformName.iOS, 18, 0, message: "No longer supported.")]
	[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "No longer supported.")]
	[Deprecated (PlatformName.MacOSX, 15, 0, message: "No longer supported.")]
	interface MidiCIDiscoveryManager {
		[Static]
		[Export ("sharedInstance")]
		MidiCIDiscoveryManager SharedInstance { get; }

		[Export ("discoverWithHandler:")]
		void Discover (MidiCIDiscoveryResponseDelegate completedHandler);
	}

	interface IMidiCIProfileResponderDelegate { }

	[iOS (14, 0), NoTV]
	[MacCatalyst (14, 0)]
	[Protocol, Model]
	[BaseType (typeof (NSObject), Name = "MIDICIProfileResponderDelegate")]
	interface MidiCIProfileResponderDelegate {
		[Abstract]
		[Export ("connectInitiator:withDeviceInfo:")]
		bool ConnectInitiator (NSNumber initiatorMuid, MidiCIDeviceInfo deviceInfo);

		[Abstract]
		[Export ("initiatorDisconnected:")]
		void InitiatorDisconnected (NSNumber initiatorMuid);

		[Export ("willSetProfile:onChannel:enabled:")]
		bool WillSetProfile (MidiCIProfile profile, byte channel, bool shouldEnable);

		[Export ("handleDataForProfile:onChannel:data:")]
		void HandleData (MidiCIProfile profile, byte channel, NSData inData);
	}

	[iOS (14, 0), NoTV]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject), Name = "MIDICIResponder")]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.iOS, 18, 0, message: "No longer supported.")]
	[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "No longer supported.")]
	[Deprecated (PlatformName.MacOSX, 15, 0, message: "No longer supported.")]
	interface MidiCIResponder {
		[BindAs (typeof (int []))]
		[Export ("initiators")]
		NSNumber [] Initiators { get; }

		[Wrap ("WeakProfileDelegate")]
		IMidiCIProfileResponderDelegate ProfileDelegate { get; }

		[Export ("profileDelegate", ArgumentSemantic.Retain)]
		NSObject WeakProfileDelegate { get; }

		[Export ("deviceInfo")]
		MidiCIDeviceInfo DeviceInfo { get; }

		[Export ("initWithDeviceInfo:profileDelegate:profileStates:supportProperties:")]
		NativeHandle Constructor (MidiCIDeviceInfo deviceInfo, IMidiCIProfileResponderDelegate @delegate, MidiCIProfileState [] profileList, bool propertiesSupported);

		[Export ("notifyProfile:onChannel:isEnabled:")]
		bool NotifyProfile (MidiCIProfile profile, byte channel, bool enabledState);

		[Export ("sendProfile:onChannel:profileData:")]
		bool SendProfile (MidiCIProfile profile, byte channel, NSData profileSpecificData);

		[Export ("start")]
		bool Start ();

		[Export ("stop")]
		void Stop ();
	}

	[Internal]
	[NoTV, NoiOS, NoMacCatalyst]
	enum MidiDriverProperty {
		[Field ("kMIDIDriverPropertyUsesSerial")]
		UsesSerial,
	}

	[Internal]
	enum MidiProperty {
		[NoTV]
		[Field ("kMIDIPropertyName")]
		Name,

		[NoTV]
		[Field ("kMIDIPropertyManufacturer")]
		Manufacturer,

		[NoTV]
		[Field ("kMIDIPropertyModel")]
		Model,

		[NoTV]
		[Field ("kMIDIPropertyUniqueID")]
		UniqueId,

		[NoTV]
		[Field ("kMIDIPropertyDeviceID")]
		DeviceId,

		[NoTV]
		[Field ("kMIDIPropertyReceiveChannels")]
		ReceiveChannels,

		[NoTV]
		[Field ("kMIDIPropertyTransmitChannels")]
		TransmitChannels,

		[NoTV]
		[Field ("kMIDIPropertyMaxSysExSpeed")]
		MaxSysExSpeed,

		[NoTV]
		[Field ("kMIDIPropertyAdvanceScheduleTimeMuSec")]
		AdvanceScheduleTimeMuSec,

		[NoTV]
		[Field ("kMIDIPropertyIsEmbeddedEntity")]
		IsEmbeddedEntity,

		[NoTV]
		[Field ("kMIDIPropertyIsBroadcast")]
		IsBroadcast,

		[NoTV]
		[Field ("kMIDIPropertySingleRealtimeEntity")]
		SingleRealtimeEntity,

		[NoTV]
		[Field ("kMIDIPropertyConnectionUniqueID")]
		ConnectionUniqueId,

		[NoTV]
		[Field ("kMIDIPropertyOffline")]
		Offline,

		[NoTV]
		[Field ("kMIDIPropertyPrivate")]
		Private,

		[NoTV]
		[Field ("kMIDIPropertyDriverOwner")]
		DriverOwner,

		[NoiOS, NoTV, NoMacCatalyst]
		[Field ("kMIDIPropertyFactoryPatchNameFile")]
		FactoryPatchNameFile,

		[NoiOS, NoTV, NoMacCatalyst]
		[Field ("kMIDIPropertyUserPatchNameFile")]
		UserPatchNameFile,

		[NoTV]
		[Field ("kMIDIPropertyNameConfiguration")]
		NameConfiguration,

		[NoTV]
		[Field ("kMIDIPropertyNameConfigurationDictionary")]
		NameConfigurationDictionary,

		[NoTV]
		[Field ("kMIDIPropertyImage")]
		Image,

		[NoTV]
		[Field ("kMIDIPropertyDriverVersion")]
		DriverVersion,

		[NoTV]
		[Field ("kMIDIPropertySupportsGeneralMIDI")]
		SupportsGeneralMidi,

		[NoTV]
		[Field ("kMIDIPropertySupportsMMC")]
		SupportsMmc,

		[NoTV]
		[Field ("kMIDIPropertyCanRoute")]
		CanRoute,

		[NoTV]
		[Field ("kMIDIPropertyReceivesClock")]
		ReceivesClock,

		[NoTV]
		[Field ("kMIDIPropertyReceivesMTC")]
		ReceivesMtc,

		[NoTV]
		[Field ("kMIDIPropertyReceivesNotes")]
		ReceivesNotes,

		[NoTV]
		[Field ("kMIDIPropertyReceivesProgramChanges")]
		ReceivesProgramChanges,

		[NoTV]
		[Field ("kMIDIPropertyReceivesBankSelectMSB")]
		ReceivesBankSelectMsb,

		[NoTV]
		[Field ("kMIDIPropertyReceivesBankSelectLSB")]
		ReceivesBankSelectLsb,

		[NoTV]
		[Field ("kMIDIPropertyTransmitsClock")]
		TransmitsClock,

		[NoTV]
		[Field ("kMIDIPropertyTransmitsMTC")]
		TransmitsMtc,

		[NoTV]
		[Field ("kMIDIPropertyTransmitsNotes")]
		TransmitsNotes,

		[NoTV]
		[Field ("kMIDIPropertyTransmitsProgramChanges")]
		TransmitsProgramChanges,

		[NoTV]
		[Field ("kMIDIPropertyTransmitsBankSelectMSB")]
		TransmitsBankSelectMsb,

		[NoTV]
		[Field ("kMIDIPropertyTransmitsBankSelectLSB")]
		TransmitsBankSelectLsb,

		[NoTV]
		[Field ("kMIDIPropertyPanDisruptsStereo")]
		PanDisruptsStereo,

		[NoTV]
		[Field ("kMIDIPropertyIsSampler")]
		IsSampler,

		[NoTV]
		[Field ("kMIDIPropertyIsDrumMachine")]
		IsDrumMachine,

		[NoTV]
		[Field ("kMIDIPropertyIsMixer")]
		IsMixer,

		[NoTV]
		[Field ("kMIDIPropertyIsEffectUnit")]
		IsEffectUnit,

		[NoTV]
		[Field ("kMIDIPropertyMaxReceiveChannels")]
		MaxReceiveChannels,

		[NoTV]
		[Field ("kMIDIPropertyMaxTransmitChannels")]
		MaxTransmitChannels,

		[NoTV]
		[Field ("kMIDIPropertyDriverDeviceEditorApp")]
		DriverDeviceEditorApp,

		[NoTV]
		[Field ("kMIDIPropertySupportsShowControl")]
		SupportsShowControl,

		[NoTV]
		[Field ("kMIDIPropertyDisplayName")]
		DisplayName,

		[NoTV]
		[Field ("kMIDIPropertyProtocolID")]
		ProtocolId,

		[iOS (17, 0), MacCatalyst (17, 0), NoTV]
		[Field ("kMIDIPropertyUMPActiveGroupBitmap")]
		UmpActiveGroupBitmap,

		[iOS (17, 0), MacCatalyst (17, 0), NoTV]
		[Field ("kMIDIPropertyUMPCanTransmitGroupless")]
		UmpCanTransmitGroupless,

		[Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0), NoTV]
		[Field ("kMIDIPropertyAssociatedEndpoint")]
		AssociatedEndpoint,
	}

	[NoTV, Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[BaseType (typeof (NSObject), Name = "MIDICIDevice")]
	[DisableDefaultCtor]
	interface MidiCIDevice {
		[Export ("deviceInfo")]
		Midi2DeviceInfo DeviceInfo { get; }

		[Export ("MUID")]
		/* MIDICIMUID -> MIDIUInteger28 -> UInt32 */
		uint Muid { get; }

		[Export ("supportsProtocolNegotiation")]
		bool SupportsProtocolNegotiation { get; }

		[Export ("supportsProfileConfiguration")]
		bool SupportsProfileConfiguration { get; }

		[Export ("supportsPropertyExchange")]
		bool SupportsPropertyExchange { get; }

		[Export ("supportsProcessInquiry")]
		bool SupportsProcessInquiry { get; }

		[Export ("maxSysExSize")]
		nuint MaxSysExSize { get; }

		[Export ("maxPropertyExchangeRequests")]
		nuint MaxPropertyExchangeRequests { get; }

		[Export ("deviceType")]
		MidiCIDeviceType DeviceType { get; }

		[Export ("profiles")]
		MidiUmpCIProfile [] Profiles { get; }

		/* Notifications */
		[Field ("MIDICIDeviceWasAddedNotification")]
		[Notification]
		NSString WasAddedNotification { get; }

		[Field ("MIDICIDeviceWasRemovedNotification")]
		[Notification]
		NSString WasRemovedNotification { get; }

	}

	[NoTV, Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[BaseType (typeof (NSObject), Name = "MIDICIDeviceManager")]
	[DisableDefaultCtor]
	interface MidiCIDeviceManager {
		[Static]
		[Export ("sharedInstance")]
		MidiCIDeviceManager SharedInstance { get; }

		[Export ("discoveredCIDevices", ArgumentSemantic.Copy)]
		MidiCIDevice [] DiscoveredCIDevices { get; }

	}

	[NoTV, Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[BaseType (typeof (NSObject), Name = "MIDIUMPCIProfile")]
	[DisableDefaultCtor]
	interface MidiUmpCIProfile {
		[Export ("name")]
		string Name { get; }

		[Export ("profileID")]
		MidiCIProfileId ProfileId { get; }

		[Export ("profileType")]
		MidiCIProfileType ProfileType { get; }

		[Export ("groupOffset")]
		MidiUmpGroupNumber GroupOffset { get; }

		[Export ("firstChannel")]
		MidiChannelNumber FirstChannel { get; }

		[Export ("enabledChannelCount")]
		ushort /* MIDIUInteger14 */ EnabledChannelCount { get; }

		[Export ("totalChannelCount")]
		ushort /* MIDIUInteger14 */ TotalChannelCount { get; }

		[Export ("isEnabled")]
		bool IsEnabled { get; }

		[Export ("setProfileState:enabledChannelCount:error:")]
		bool SetProfileState (bool isEnabled, ushort enabledChannelCount, out NSError error);
	}

	[NoTV, Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[BaseType (typeof (NSObject), Name = "MIDI2DeviceInfo")]
	[DisableDefaultCtor]
	interface Midi2DeviceInfo {
		[Export ("manufacturerID")]
		Midi2DeviceManufacturer ManufacturerId { get; }

		[Export ("family")]
		ushort /* MIDIUInteger14 */ Family { get; }

		[Export ("modelNumber")]
		ushort /* MIDIUInteger14 */ ModelNumber { get; }

		[Export ("revisionLevel")]
		Midi2DeviceRevisionLevel RevisionLevel { get; }

		[Export ("initWithManufacturerID:family:modelNumber:revisionLevel:")]
		NativeHandle Constructor (Midi2DeviceManufacturer manufacturerId, ushort family, ushort modelNumber, Midi2DeviceRevisionLevel revisionLevel);
	}

	/// <summary>Enumerates the protocols supported by a Universal MIDI Packet (UMP) endpoint.</summary>
	[Flags]
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[NativeName ("MIDIUMPProtocolOptions")]
	public enum MidiUmpProtocolOptions : byte /* MIDIUInteger4 */ {
		/// <summary>The endpoint supports MIDI 1.0.</summary>
		SupportedProtocolMidi1 = 1,
		/// <summary>The endpoint supports MIDI 2.0.</summary>
		SupportedProtocolMidi2 = 1 << 1,
	}

	[NoTV, Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[BaseType (typeof (NSObject), Name = "MIDIUMPEndpoint")]
	[DisableDefaultCtor]
	interface MidiUmpEndpoint {
		[Export ("name")]
		string Name { get; }

		[Export ("MIDIProtocol")]
		MidiProtocolId MidiProtocol { get; }

		[Export ("supportedMIDIProtocols")]
		MidiUmpProtocolOptions SupportedMidiProtocols { get; }

		[Export ("MIDIDestination")]
		MidiEndpointRef MidiDestination { get; }

		[Export ("MIDISource")]
		MidiEndpointRef MidiSource { get; }

		[Export ("deviceInfo")]
		Midi2DeviceInfo DeviceInfo { get; }

		[Export ("productInstanceID")]
		string ProductInstanceId { get; }

		[Export ("hasStaticFunctionBlocks")]
		bool HasStaticFunctionBlocks { get; }

		[Export ("hasJRTSReceiveCapability")]
		bool HasJrtsReceiveCapability { get; }

		[Export ("hasJRTSTransmitCapability")]
		bool HasJrtsTransmitCapability { get; }

		[Export ("endpointType")]
		MidiUmpCIObjectBackingType EndpointType { get; }

		[Export ("functionBlocks", ArgumentSemantic.Copy)]
		MidiUmpFunctionBlock [] FunctionBlocks { get; set; }

		/* Notifications */
		[Notification]
		[Field ("MIDIUMPEndpointWasAddedNotification")]
		NSString WasAddedNotification { get; }

		[Notification]
		[Field ("MIDIUMPEndpointWasRemovedNotification")]
		NSString WasRemovedNotification { get; }

		[Notification]
		[Field ("MIDIUMPEndpointWasUpdatedNotification")]
		NSString WasUpdatedNotification { get; }
	}

	[NoTV, Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[BaseType (typeof (NSObject), Name = "MIDIUMPFunctionBlock")]
	[DisableDefaultCtor]
	interface MidiUmpFunctionBlock {
		[Export ("name")]
		string Name { get; }

		[Export ("functionBlockID")]
		MidiUmpFunctionBlockId FunctionBlockId { get; }

		[Export ("direction")]
		MidiUmpFunctionBlockDirection Direction { get; }

		[Export ("firstGroup")]
		MidiUmpGroupNumber FirstGroup { get; }

		[Export ("totalGroupsSpanned")]
		byte /* MIDIUInteger7 */ TotalGroupsSpanned { get; }

		[Export ("maxSysEx8Streams")]
		byte MaxSysEx8Streams { get; }

		[Export ("MIDI1Info")]
		MidiUmpFunctionBlockMidi1Info Midi1Info { get; }

		[Export ("UIHint")]
		MidiUmpFunctionBlockUIHint UIHint { get; }

		[Export ("UMPEndpoint", ArgumentSemantic.Weak), NullAllowed]
		MidiUmpEndpoint UmpEndpoint { get; }

		[Export ("midiCIDevice", ArgumentSemantic.Weak), NullAllowed]
		MidiCIDevice MidiCIDevice { get; }

		[Export ("isEnabled")]
		bool IsEnabled { get; }

		/* Notifications */
		[Notification]
		[Field ("MIDIUMPFunctionBlockWasUpdatedNotification")]
		NSString WasUpdatedNotification { get; }
	}

	[NoTV, Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[Static]
	interface MidiCIDeviceManagerDictionaryKey {
		[Field ("MIDICIDeviceObjectKey")]
		NSString CIDeviceObject { get; }

		[Field ("MIDICIProfileObjectKey")]
		NSString CIProfileObjectKey { get; }
	}

	[NoTV, Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[Static]
	interface MidiUmpEndpointManagerDictionaryKey {
		[Field ("MIDIUMPEndpointObjectKey")]
		NSString UmpEndpointObject { get; }

		[Field ("MIDIUMPFunctionBlockObjectKey")]
		NSString UmpFunctionBlockObject { get; }
	}

	[NoTV, Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[BaseType (typeof (NSObject), Name = "MIDIUMPEndpointManager")]
	[DisableDefaultCtor]
	interface MidiUmpEndpointManager {
		[Static]
		[Export ("sharedInstance")]
		MidiUmpEndpointManager SharedInstance { get; }

		[Export ("UMPEndpoints", ArgumentSemantic.Copy)]
		MidiUmpEndpoint [] UmpEndpoints { get; }
	}

	delegate void MidiReceiveBlock (IntPtr eventList, IntPtr srcConnRefCon);

	[NoTV, Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[BaseType (typeof (MidiUmpEndpoint), Name = "MIDIUMPMutableEndpoint")]
	[DisableDefaultCtor]
	interface MidiUmpMutableEndpoint {
		[Export ("mutableFunctionBlocks", ArgumentSemantic.Copy)]
		MidiUmpMutableFunctionBlock [] MutableFunctionBlocks { get; set; }

		[Export ("isEnabled")]
		bool IsEnabled { get; }

		[Export ("initWithName:deviceInfo:productInstanceID:MIDIProtocol:destinationCallback:")]
		NativeHandle Constructor (string name, Midi2DeviceInfo deviceInfo, string productInstanceId, MidiProtocolId midiProtocol, MidiReceiveBlock destinationCallback);

		[Export ("setName:error:")]
		bool SetName (string name, out NSError error);

		[Export ("registerFunctionBlocks:markAsStatic:error:")]
		bool RegisterFunctionBlocks (MidiUmpMutableFunctionBlock [] functionBlocks, bool markAsStatic, out NSError error);

		[Export ("setEnabled:error:")]
		bool SetEnabled (bool isEnabled, out NSError error);
	}

	[NoTV, Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[BaseType (typeof (MidiUmpFunctionBlock), Name = "MIDIUMPMutableFunctionBlock")]
	[DisableDefaultCtor]
	interface MidiUmpMutableFunctionBlock {
		[Export ("UMPEndpoint", ArgumentSemantic.Weak), NullAllowed]
		MidiUmpMutableEndpoint UmpEndpoint { get; }

		[Export ("initWithName:direction:firstGroup:totalGroupsSpanned:maxSysEx8Streams:MIDI1Info:UIHint:isEnabled:")]
		NativeHandle Constructor (string name, MidiUmpFunctionBlockDirection direction, MidiUmpGroupNumber firstGroup, byte /* MIDIUInteger7 */ totalGroupsSpanned, byte /* MIDIUInteger7 */ maxSysEx8Streams, MidiUmpFunctionBlockMidi1Info midi1Info, MidiUmpFunctionBlockUIHint uiHint, bool isEnabled);

		[Export ("setEnabled:error:")]
		bool SetEnabled (bool isEnabled, out NSError error);

		[Export ("setName:error:")]
		bool SetName (string name, out NSError error);

		[Export ("reconfigureWithFirstGroup:direction:MIDI1Info:UIHint:error:")]
		bool ReconfigureWithFirstGroup (MidiUmpGroupNumber firstGroup, MidiUmpFunctionBlockDirection direction, MidiUmpFunctionBlockMidi1Info midi1Info, MidiUmpFunctionBlockUIHint uiHint, out NSError error);
	}
}
