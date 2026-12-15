//
// AUEnums.cs: AudioUnit enumerations
//
// Authors:
//   AKIHIRO Uehara (u-akihiro@reinforce-lab.com)
//   Marek Safar (marek.safar@gmail.com)
//
// Copyright 2010 Reinforce Lab.
// Copyright 2011-2013 Xamarin Inc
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

using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Threading;
using AudioToolbox;
using CoreFoundation;

#nullable enable

namespace AudioUnit {
	/// <summary>An enumeration whose values specify the status of an <see cref="AudioUnit" />.</summary>
	public enum AudioUnitStatus { // Implictly cast to OSType
		/// <summary>The operation completed successfully.</summary>
		NoError = 0,
		/// <summary>The operation completed successfully. This is the same as <see cref="NoError" />.</summary>
		OK = NoError,
		/// <summary>The file wasn't found.</summary>
		FileNotFound = -43,
		/// <summary>One or more parameters are invalid.</summary>
		ParameterError = -50,
		/// <summary>The property isn't supported.</summary>
		InvalidProperty = -10879,
		/// <summary>The parameter isn't supported.</summary>
		InvalidParameter = -10878,
		/// <summary>The specified element isn't valid.</summary>
		InvalidElement = -10877,
		/// <summary>There's no connection. This usually means that the audio unit was asked to render, but it has no input to get data from.</summary>
		NoConnection = -10876,
		/// <summary>The audio unit couldn't be initialized.</summary>
		FailedInitialization = -10875,
		/// <summary>The audio unit was asked to render more frames than its maximum number of frames per slice.</summary>
		TooManyFramesToProcess = -10874,
		/// <summary>A file the audio unit uses as a data source is invalid.</summary>
		InvalidFile = -10871,
		/// <summary>An input or output format isn't supported.</summary>
		FormatNotSupported = -10868,
		/// <summary>The operation requires the audio unit to be initialized, but it isn't.</summary>
		Uninitialized = -10867,
		/// <summary>The specified scope is invalid.</summary>
		InvalidScope = -10866,
		/// <summary>The property can't be written.</summary>
		PropertyNotWritable = -10865,
		/// <summary>The audio unit can't perform the requested action right now, but it might be able to later. This is usually returned while the audio unit is reconfiguring its internal state.</summary>
		CannotDoInCurrentContext = -10863,
		/// <summary>The property is valid, but the provided value isn't.</summary>
		InvalidPropertyValue = -10851,
		/// <summary>The property is valid, but it doesn't have a valid value at this time.</summary>
		PropertyNotInUse = -10850,
		/// <summary>The operation can't be performed because the audio unit is initialized.</summary>
		Initialized = -10849,
		/// <summary>The offline render operation is invalid, for example because the audio unit needs to be preflighted but it hasn't been.</summary>
		InvalidOfflineRender = -10848,
		/// <summary>The audio unit isn't authorized and can't be used in its current state.</summary>
		Unauthorized = -10847,
		/// <summary>The audio unit produced more MIDI output during rendering than fits in the allocated buffer.</summary>
		MidiOutputBufferFull = -66753,
		/// <summary>The audio unit didn't complete the render request in time.</summary>
		RenderTimeout = -66745,
		/// <summary>The parameter value isn't supported, for example because it's NaN or infinite.</summary>
		InvalidParameterValue = -66743,
		/// <summary>The specified identifier didn't match any audio unit extension.</summary>
		ExtensionNotFound = -66744,
		/// <summary>The file path isn't supported, because it's too long or contains invalid characters.</summary>
		InvalidFilePath = -66742,
		/// <summary>A required key is missing from a dictionary.</summary>
		MissingKey = -66741,
		/// <summary>The operation can't be performed on an audio unit instance that was created with the deprecated Component Manager.</summary>
		ComponentManagerNotSupported = -66740,
		/// <summary>A voice processing audio unit couldn't be initialized, because another one is already initialized.</summary>
		MultipleVoiceProcessors = -66635,
	}

	/// <summary>Enumerates status values returned by audio component functions, such as the functions used to publish and use inter-app audio components.</summary>
	public enum AudioComponentStatus { // Implictly cast to OSType
		/// <summary>The operation completed successfully.</summary>
		OK = 0,
		/// <summary>The component description passed when publishing an audio component isn't unique.</summary>
		DuplicateDescription = -66752,
		/// <summary>The component type passed when publishing an audio component isn't supported.</summary>
		UnsupportedType = -66751,
		/// <summary>The published audio component can only have one instance.</summary>
		TooManyInstances = -66750,
		/// <summary>The audio component instance timed out.</summary>
		InstanceTimedOut = -66754,
		/// <summary>The implementation of the audio component instance isn't available, most likely because the process that published it isn't running anymore.</summary>
		InstanceInvalidated = -66749,
		/// <summary>The operation isn't permitted. The app might be missing the <c>inter-app-audio</c> entitlement, the host app might be missing <c>audio</c> in its <c>UIBackgroundModes</c>, or the app might be trying to register a component that isn't declared in its <c>Info.plist</c>.</summary>
		NotPermitted = -66748,
		/// <summary>The host didn't render in time, and must uninitialize and reinitialize the audio unit.</summary>
		InitializationTimedOut = -66747,
		/// <summary>The format is invalid. The sample rate of the formats of an inter-app audio unit's elements must match the sample rate of the hardware.</summary>
		InvalidFormat = -66746,
		/// <summary>The audio unit didn't complete the render request in time.</summary>
		[MacCatalyst (13, 1)]
		RenderTimeout = -66745,
	}

	/// <summary>An enumeration whose values specify whether to use a hardware or software encoder.</summary>
	public enum AudioCodecManufacturer : uint  // Implictly cast to OSType in CoreAudio.framework - CoreAudioTypes.h
	{
		/// <summary>Apple software audio codecs.</summary>
		AppleSoftware = 0x6170706c, // 'appl'
		/// <summary>Apple hardware audio codecs.</summary>
		AppleHardware = 0x61706877, // 'aphw'
	}

	/// <summary>Enumerates instrument types.</summary>
	public enum InstrumentType : byte // UInt8 in AUSamplerInstrumentData
	{
		/// <summary>A preset from a DLS bank file. The bank MSB, bank LSB and preset ID must be specified.</summary>
		DLSPreset = 1,
		/// <summary>A preset from a SoundFont 2 bank file. The bank MSB, bank LSB and preset ID must be specified.</summary>
		SF2Preset = DLSPreset,
		/// <summary>A native Apple <c>.aupreset</c> file created with the custom view of the sampler audio unit.</summary>
		AUPreset = 2,
		/// <summary>An audio file used to create a default instrument with the file as its only sample.</summary>
		Audiofile = 3,
		/// <summary>A Logic or GarageBand sampler instrument.</summary>
		EXS24 = 4,
	}

	/// <summary>The unit of measure used by an audio unit parameter.</summary>
	public enum AudioUnitParameterUnit // UInt32 AudioUnitParameterUnit
	{
		/// <summary>A value without a specific unit, usually between 0.0 and 1.0.</summary>
		Generic = 0,
		/// <summary>An integer value, for example the index of a menu item.</summary>
		Indexed = 1,
		/// <summary>A Boolean value, where 0.0 means <see langword="false" /> and any other value means <see langword="true" />.</summary>
		Boolean = 2,
		/// <summary>A percentage, usually from 0 to 100, but sometimes from -50 to +50.</summary>
		Percent = 3,
		/// <summary>An absolute or relative time, in seconds.</summary>
		Seconds = 4,
		/// <summary>A number of sample frames, where one sample frame is 1.0 divided by the sample rate in seconds.</summary>
		SampleFrames = 5,
		/// <summary>A phase, from -180 to 180 degrees.</summary>
		Phase = 6,
		/// <summary>A rate multiplier, for example for playback speed (2.0 means twice as fast).</summary>
		Rate = 7,
		/// <summary>An absolute frequency or pitch, in cycles per second.</summary>
		Hertz = 8,
		/// <summary>A relative pitch, in cents.</summary>
		Cents = 9,
		/// <summary>A relative pitch, in semitones. This is useful for coarse detuning.</summary>
		RelativeSemiTones = 10,
		/// <summary>An absolute pitch, as a MIDI note number. The exact frequency may depend on the tuning table.</summary>
		MIDINoteNumber = 11,
		/// <summary>A generic MIDI controller value, from 0 to 127.</summary>
		MIDIController = 12,
		/// <summary>A logarithmic relative gain, in decibels.</summary>
		Decibels = 13,
		/// <summary>A linear relative gain.</summary>
		LinearGain = 14,
		/// <summary>An angle, from -180 to 180 degrees. This is similar to <see cref="Phase" />, but more general, for example for a 3D coordinate system.</summary>
		Degrees = 15,
		/// <summary>A crossfade between two sources, from 0 to 100. The sources are mixed according to <c>sqrt(x)</c> and <c>sqrt(1.0 - x)</c>, where <c>x</c> is the value divided by 100.</summary>
		EqualPowerCrossfade = 16,
		/// <summary>A mixer fader value, from 0.0 to 1.0, where the linear gain is <c>pow(x, 3.0)</c> to simulate the response of a mixer channel fader.</summary>
		MixerFaderCurve1 = 17,
		/// <summary>A standard left to right mixer pan.</summary>
		Pan = 18,
		/// <summary>A distance, in meters.</summary>
		Meters = 19,
		/// <summary>An absolute frequency, in cents, where <c>absoluteCents = 1200 * log2(f / 440) + 6900</c> for a frequency <c>f</c> in hertz.</summary>
		AbsoluteCents = 20,
		/// <summary>A relative pitch, in octaves, where 1 octave is 1200 cents.</summary>
		Octaves = 21,
		/// <summary>A tempo, in beats per minute.</summary>
		BPM = 22,
		/// <summary>A time relative to the tempo, in beats. For example, 1.0 at 120 BPM is half a second.</summary>
		Beats = 23,
		/// <summary>A time, in milliseconds.</summary>
		Milliseconds = 24,
		/// <summary>A ratio, for example a compression or expansion ratio.</summary>
		Ratio = 25,
		/// <summary>A custom unit, for parameters that present a custom unit name.</summary>
		CustomUnit = 26,
		/// <summary>A generic MIDI 2.0 controller value, with a 32-bit range.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
		MIDI2Controller = 27,
	}

	/// <summary>Flagging enumeration used with <see cref="AudioUnitParameterInfo.Flags" />.</summary>
	[Flags]
	public enum AudioUnitParameterFlag : uint // UInt32 in AudioUnitParameterInfo
	{
		/// <summary>The audio unit generated the parameter name dynamically. In native code, the host must release the name when it's done with it. <see cref="AudioUnitParameterInfo.Flags" /> never contains this flag, because the name is released automatically.</summary>
		CFNameRelease = (1 << 4),

		/// <summary>The parameter isn't saved in presets.</summary>
		[MacCatalyst (13, 1)]
		OmitFromPresets = (1 << 13),
		/// <summary>The host should plot the history of the parameter's values, for example for a meter.</summary>
		PlotHistory = (1 << 14),
		/// <summary>The parameter is a read-only meter.</summary>
		MeterReadOnly = (1 << 15),

		// bit positions 18,17,16 are set aside for display scales. bit 19 is reserved.
		/// <summary>A mask for the bits that specify how the parameter's values should be scaled for display.</summary>
		DisplayMask = (7 << 16) | (1 << 22),
		/// <summary>The parameter's values should be displayed on a square root scale.</summary>
		DisplaySquareRoot = (1 << 16),
		/// <summary>The parameter's values should be displayed on a squared scale.</summary>
		DisplaySquared = (2 << 16),
		/// <summary>The parameter's values should be displayed on a cubed scale.</summary>
		DisplayCubed = (3 << 16),
		/// <summary>The parameter's values should be displayed on a cube root scale.</summary>
		DisplayCubeRoot = (4 << 16),
		/// <summary>The parameter's values should be displayed on an exponential scale.</summary>
		DisplayExponential = (5 << 16),

		/// <summary>The parameter belongs to a clump (a group of related parameters), and the clump ID is valid.</summary>
		HasClump = (1 << 20),
		/// <summary>The audio unit can provide string representations of the parameter's values.</summary>
		ValuesHaveStrings = (1 << 21),

		/// <summary>The parameter's values should be displayed on a logarithmic scale.</summary>
		DisplayLogarithmic = (1 << 22),

		/// <summary>Hints to the host that the parameter should be controlled with the highest available resolution, because a 7-bit resolution (such as a single MIDI control message) is too coarse.</summary>
		IsHighResolution = (1 << 23),
		/// <summary>Changing the parameter in real time causes a glitch or another undesirable effect.</summary>
		NonRealTime = (1 << 24),
		/// <summary>The parameter can be ramped.</summary>
		CanRamp = (1 << 25),
		/// <summary>The parameter is obscure, and a user interface should only display it in an expert mode.</summary>
		ExpertMode = (1 << 26),
		/// <summary>The parameter has a valid name string. <see cref="AudioUnitParameterInfo.Flags" /> never contains this flag.</summary>
		HasCFNameString = (1 << 27),
		/// <summary>Changing the parameter may change any number of other parameters in the audio unit.</summary>
		IsGlobalMeta = (1 << 28),
		/// <summary>Changing the parameter may change other parameters in the same element.</summary>
		IsElementMeta = (1 << 29),
		/// <summary>The parameter can be read.</summary>
		IsReadable = (1 << 30),
		/// <summary>The parameter can be written.</summary>
		IsWritable = ((uint) 1 << 31),
	}

	/// <summary>Enumerates values used by <see cref="AudioUnitParameterInfo" />. Currenty reserved for system use.</summary>
	public enum AudioUnitClumpID // UInt32 in AudioUnitParameterInfo
	{
		/// <summary>The clump ID reserved for system use. Audio unit developers shouldn't use this value.</summary>
		System = 0,
	}

	/// <summary>Enumerates audio object property selectors.</summary>
	[MacCatalyst (13, 1)]
	[NoTV]
	[NoiOS]
	public enum AudioObjectPropertySelector : uint {
		/// <summary>The list of audio devices. This is the same as <see cref="AudioObjectPropertySelector.Devices" />.</summary>
		PropertyDevices = 1684370979, // 'dev#'
		/// <summary>The list of audio devices.</summary>
		Devices = 1684370979, // 'dev#'
		/// <summary>The default input device.</summary>
		DefaultInputDevice = 1682533920, // 'dIn '
		/// <summary>The default output device.</summary>
		DefaultOutputDevice = 1682929012, // 'dOut'
		/// <summary>The device used for system sounds, such as alerts.</summary>
		DefaultSystemOutputDevice = 1934587252, // 'sOut'
		/// <summary>Translates a device UID to the ID of the device.</summary>
		TranslateUIDToDevice = 1969841252, // 'uidd'
		/// <summary>Whether stereo is mixed down to mono.</summary>
		MixStereoToMono = 1937010031, // 'stmo'
		/// <summary>The list of audio plug-ins.</summary>
		PlugInList = 1886152483, // 'plg#'
		/// <summary>Translates a bundle ID to the ID of the plug-in.</summary>
		TranslateBundleIDToPlugIn = 1651074160, // 'bidp'
		/// <summary>The list of transport managers.</summary>
		TransportManagerList = 1953326883, // 'tmg#'
		/// <summary>Translates a bundle ID to the ID of the transport manager.</summary>
		TranslateBundleIDToTransportManager = 1953325673, // 'tmbi'
		/// <summary>The list of audio boxes.</summary>
		BoxList = 1651472419, // 'box#'
		/// <summary>Translates a box UID to the ID of the box.</summary>
		TranslateUIDToBox = 1969841250, // 'uidb'
		/// <summary>The list of clock devices.</summary>
		ClockDeviceList = 1668049699, //'clk#'
		/// <summary>Translates a clock device UID to the ID of the clock device.</summary>
		TranslateUidToClockDevice = 1969841251, // 'uidc',
#if !XAMCORE_5_0
		/// <summary>Whether the current process contains the main instance of the audio hardware system. Deprecated; use <see cref="AudioObjectPropertySelector.ProcessIsMain" /> instead.</summary>
		[MacCatalyst (13, 1)] // This is required for .NET, because otherwise the generator thinks it's not available because it's not available on iOS.
		[Deprecated (PlatformName.iOS, 15, 0, message: "Use the 'ProcessIsMain' element instead.")]
		[Deprecated (PlatformName.TvOS, 15, 0, message: "Use the 'ProcessIsMain' element instead.")]
		[Deprecated (PlatformName.MacCatalyst, 15, 0, message: "Use the 'ProcessIsMain' element instead.")]
		[Deprecated (PlatformName.MacOSX, 12, 0, message: "Use the 'ProcessIsMain' element instead.")]
		[Obsolete ("Use the 'ProcessIsMain' element instead.")]
		ProcessIsMaster = 1835103092, // 'mast'
#endif // !XAMCORE_5_0
		/// <summary>Whether the current process contains the main instance of the audio hardware system.</summary>
		[NoiOS]
		[MacCatalyst (15, 0), NoTV]
		ProcessIsMain = 1835100526, // 'main'
		/// <summary>Whether the audio hardware system is initializing or exiting.</summary>
		IsInitingOrExiting = 1768845172, // 'inot'
		/// <summary>Used to tell the audio hardware system that the effective user ID of the process changed.</summary>
		UserIDChanged = 1702193508, // 'euid'
		/// <summary>Whether the audio of the process is audible.</summary>
		ProcessIsAudible = 1886221684, // 'pmut'
		/// <summary>Whether the CPU is allowed to idle sleep while audio is playing.</summary>
		SleepingIsAllowed = 1936483696, // 'slep'
		/// <summary>Whether the audio hardware system may unload itself after a period of inactivity.</summary>
		UnloadingIsAllowed = 1970170980, // 'unld'
		/// <summary>Whether the audio hardware system may automatically take hog mode for the process.</summary>
		HogModeIsAllowed = 1752131442, // 'hogr'
		/// <summary>Whether the user's login session is an active console session or a headless session.</summary>
		UserSessionIsActiveOrHeadless = 1970496882, // 'user'
		/// <summary>Notifies that the audio service was restarted.</summary>
		ServiceRestarted = 1936880500, // 'srst'
		/// <summary>How aggressively the system may optimize to save power.</summary>
		PowerHint = 1886353256, // 'powh'
		/// <summary>The actual sample rate of a device.</summary>
		ActualSampleRate = 1634955892,// 'asrt',
		/// <summary>The clock device of a device.</summary>
		ClockDevice = 1634755428, // 'apcd',
		/// <summary>The OS workgroup of the I/O thread of a device.</summary>
		IOThreadOSWorkgroup = 1869838183, // 'oswg'
		/// <summary>Whether the audio of the process is muted.</summary>
		[NoiOS]
		[MacCatalyst (15, 0), NoTV]
		ProcessMute = 1634758765, // 'appm'
		/// <summary>Whether the input of the process is muted.</summary>
		[MacCatalyst (17, 0), NoTV]
		InputMute = 1852403056, //pmin
	}

	/// <summary>Enumerates the scopes of audio object properties.</summary>
	[MacCatalyst (13, 1)]
	[NoTV]
	[NoiOS]
	public enum AudioObjectPropertyScope : uint {
		/// <summary>Properties that apply to the object as a whole. All objects have a global scope, and for most it's their only scope.</summary>
		Global = 1735159650, // 'glob'
		/// <summary>Properties that apply to the input side of the object.</summary>
		Input = 1768845428, // 'inpt'
		/// <summary>Properties that apply to the output side of the object.</summary>
		Output = 1869968496, // 'outp'
		/// <summary>Properties that apply to the play-through side of the object.</summary>
		PlayThrough = 1886679669, // 'ptru'
	}

	/// <summary>Identifies an element of an audio object property.</summary>
	[MacCatalyst (13, 1)]
	[NoTV]
	[NoiOS]
	public enum AudioObjectPropertyElement : uint {
		/// <summary>The main element of the audio object.</summary>
		Main = 0, // 0
	}

	/// <summary>An enumeration whose values specify a kind of <see cref="AudioUnit" />.</summary>
	[Internal]
	enum AudioUnitPropertyIDType { // UInt32 AudioUnitPropertyID
								   // Audio Unit Properties
		/// <summary>To be added.</summary>
		ClassInfo = 0,
		/// <summary>To be added.</summary>
		MakeConnection = 1,
		/// <summary>To be added.</summary>
		SampleRate = 2,
		/// <summary>To be added.</summary>
		ParameterList = 3,
		/// <summary>To be added.</summary>
		ParameterInfo = 4,
		/// <summary>To be added.</summary>
		CPULoad = 6,
		/// <summary>To be added.</summary>
		StreamFormat = 8,
		/// <summary>To be added.</summary>
		ElementCount = 11,
		/// <summary>To be added.</summary>
		Latency = 12,
		/// <summary>To be added.</summary>
		SupportedNumChannels = 13,
		/// <summary>To be added.</summary>
		MaximumFramesPerSlice = 14,
		/// <summary>To be added.</summary>
		ParameterValueStrings = 16,
		/// <summary>To be added.</summary>
		AudioChannelLayout = 19,
		/// <summary>To be added.</summary>
		TailTime = 20,
		/// <summary>To be added.</summary>
		BypassEffect = 21,
		/// <summary>To be added.</summary>
		LastRenderError = 22,
		/// <summary>To be added.</summary>
		SetRenderCallback = 23,
		/// <summary>To be added.</summary>
		FactoryPresets = 24,
		/// <summary>To be added.</summary>
		RenderQuality = 26,
		/// <summary>To be added.</summary>
		HostCallbacks = 27,
		/// <summary>To be added.</summary>
		InPlaceProcessing = 29,
		/// <summary>To be added.</summary>
		ElementName = 30,
		/// <summary>To be added.</summary>
		SupportedChannelLayoutTags = 32,
		/// <summary>To be added.</summary>
		PresentPreset = 36,
		/// <summary>To be added.</summary>
		DependentParameters = 45,
		/// <summary>To be added.</summary>
		InputSampleInOutput = 49,
		/// <summary>To be added.</summary>
		ShouldAllocateBuffer = 51,
		/// <summary>To be added.</summary>
		FrequencyResponse = 52,
		/// <summary>To be added.</summary>
		ParameterHistoryInfo = 53,
		/// <summary>To be added.</summary>
		Nickname = 54,
		/// <summary>To be added.</summary>
		OfflineRender = 37,
		/// <summary>To be added.</summary>
		[MacCatalyst (13, 1)]
		ParameterIDName = 34,
		/// <summary>To be added.</summary>
		[MacCatalyst (13, 1)]
		ParameterStringFromValue = 33,
		/// <summary>To be added.</summary>
		ParameterClumpName = 35,
		/// <summary>To be added.</summary>
		[MacCatalyst (13, 1)]
		ParameterValueFromString = 38,
		/// <summary>To be added.</summary>
		ContextName = 25,
		/// <summary>To be added.</summary>
		PresentationLatency = 40,
		/// <summary>To be added.</summary>
		ClassInfoFromDocument = 50,
		/// <summary>To be added.</summary>
		RequestViewController = 56,
		/// <summary>To be added.</summary>
		ParametersForOverview = 57,
		/// <summary>To be added.</summary>
		[MacCatalyst (13, 1)]
		SupportsMpe = 58,
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
		LastRenderSampleTime = 61,
		[iOS (14, 5), TV (14, 5)]
		[MacCatalyst (14, 5)]
		LoadedOutOfProcess = 62,
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
		MIDIOutputEventListCallback = 63,
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
		AudioUnitMIDIProtocol = 64,
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
		HostMIDIProtocol = 65,

#if MONOMAC
		/// <summary>To be added.</summary>
		FastDispatch = 5,
		/// <summary>To be added.</summary>
		SetExternalBuffer = 15,
		/// <summary>To be added.</summary>
		GetUIComponentList = 18,
		/// <summary>To be added.</summary>
		CocoaUI = 31,
		/// <summary>To be added.</summary>
		IconLocation = 39,
		/// <summary>To be added.</summary>
		AUHostIdentifier = 46,
		/// <summary>To be added.</summary>
		MIDIOutputCallbackInfo = 47,
		/// <summary>To be added.</summary>
		MIDIOutputCallback = 48,
#else
		/// <summary>To be added.</summary>
		RemoteControlEventListener = 100,
		/// <summary>To be added.</summary>
		IsInterAppConnected = 101,
		/// <summary>To be added.</summary>
		PeerURL = 102,
#endif // MONOMAC

		// Output Unit
		/// <summary>To be added.</summary>
		IsRunning = 2001,

		// OS X Availability
#if MONOMAC

		// Music Effects and Instruments
		/// <summary>To be added.</summary>
		AllParameterMIDIMappings = 41,
		/// <summary>To be added.</summary>
		AddParameterMIDIMapping = 42,
		/// <summary>To be added.</summary>
		RemoveParameterMIDIMapping = 43,
		/// <summary>To be added.</summary>
		HotMapParameterMIDIMapping = 44,

		// Music Device
		/// <summary>To be added.</summary>
		MIDIXMLNames = 1006,
		/// <summary>To be added.</summary>
		PartGroup = 1010,
		/// <summary>To be added.</summary>
		DualSchedulingMode = 1013,
		/// <summary>To be added.</summary>
		SupportsStartStopNote = 1014,

		// Offline Unit
		/// <summary>To be added.</summary>
		InputSize = 3020,
		/// <summary>To be added.</summary>
		OutputSize = 3021,
		/// <summary>To be added.</summary>
		StartOffset = 3022,
		/// <summary>To be added.</summary>
		PreflightRequirements = 3023,
		/// <summary>To be added.</summary>
		PreflightName = 3024,

		// Translation Service
		/// <summary>To be added.</summary>
		FromPlugin = 4000,
		/// <summary>To be added.</summary>
		OldAutomation = 4001,

#endif // MONOMAC

		// Apple Specific Properties
		// AUConverter
		/// <summary>To be added.</summary>
		SampleRateConverterComplexity = 3014,

		// AUHAL and device units
		/// <summary>To be added.</summary>
		CurrentDevice = 2000,
		/// <summary>To be added.</summary>
		ChannelMap = 2002, // this will also work with AUConverter
		/// <summary>To be added.</summary>
		EnableIO = 2003,
		/// <summary>To be added.</summary>
		StartTime = 2004,
		/// <summary>To be added.</summary>
		SetInputCallback = 2005,
		/// <summary>To be added.</summary>
		HasIO = 2006,
		/// <summary>To be added.</summary>
		StartTimestampsAtZero = 2007, // this will also work with AUConverter

#if !MONOMAC
		/// <summary>To be added.</summary>
		MIDICallbacks = 2010,
		/// <summary>To be added.</summary>
		HostReceivesRemoteControlEvents = 2011,
		/// <summary>To be added.</summary>
		RemoteControlToHost = 2012,
		/// <summary>To be added.</summary>
		HostTransportState = 2013,
		/// <summary>To be added.</summary>
		NodeComponentDescription = 2014,
#endif // !MONOMAC

		// AUVoiceProcessing unit
		/// <summary>To be added.</summary>
		BypassVoiceProcessing = 2100,
		/// <summary>To be added.</summary>
		VoiceProcessingEnableAGC = 2101,
		/// <summary>To be added.</summary>
		MuteOutput = 2104,
		[iOS (15, 0), MacCatalyst (15, 0), NoMac, NoTV]
		MutedSpeechActivityEventListener = 2106,

		// AUNBandEQ unit
		/// <summary>To be added.</summary>
		NumberOfBands = 2200,
		/// <summary>To be added.</summary>
		MaxNumberOfBands = 2201,
		/// <summary>To be added.</summary>
		BiquadCoefficients = 2203,

		// Mixers
		// General mixers
		/// <summary>To be added.</summary>
		MeteringMode = 3007,

		// Matrix Mixer
		/// <summary>To be added.</summary>
		MatrixLevels = 3006,
		/// <summary>To be added.</summary>
		MatrixDimensions = 3009,
		/// <summary>To be added.</summary>
		MeterClipping = 3011,
		/// <summary>To be added.</summary>
		[MacCatalyst (13, 1)]
		InputAnchorTimeStamp = 3016,

		// SpatialMixer
		/// <summary>To be added.</summary>
		ReverbRoomType = 10,
		/// <summary>To be added.</summary>
		UsesInternalReverb = 1005,
		/// <summary>To be added.</summary>
		SpatializationAlgorithm = 3000,
		SpatialMixerRenderingFlags = 3003,
		SpatialMixerSourceMode = 3005,
		SpatialMixerDistanceParams = 3010,
#if !XAMCORE_5_0
		/// <summary>To be added.</summary>
		[Obsolete ("Use 'SpatialMixerDistanceParams' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		DistanceParams = SpatialMixerDistanceParams,
		/// <summary>Developers should not use this deprecated field. </summary>
		[Obsolete ("Use 'SpatialMixerAttenuationCurve' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		AttenuationCurve = SpatialMixerAttenuationCurve,
		/// <summary>To be added.</summary>
		[Obsolete ("Use 'SpatialMixerRenderingFlags' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		RenderingFlags = SpatialMixerRenderingFlags,
#endif
		SpatialMixerAttenuationCurve = 3013,
		SpatialMixerOutputType = 3100,
		SpatialMixerPointSourceInHeadMode = 3103,
		[iOS (18, 0), TV (18, 0), MacCatalyst (18, 0)]
		SpatialMixerEnableHeadTracking = 3111,
		[iOS (18, 0), TV (18, 0), MacCatalyst (18, 0)]
		SpatialMixerPersonalizedHrtfMode = 3113,
		[iOS (18, 0), TV (18, 0), MacCatalyst (18, 0)]
		SpatialMixerAnyInputIsUsingPersonalizedHrtf = 3116,

		// AUScheduledSoundPlayer
		/// <summary>To be added.</summary>
		ScheduleAudioSlice = 3300,
		/// <summary>To be added.</summary>
		ScheduleStartTimeStamp = 3301,
		/// <summary>To be added.</summary>
		CurrentPlayTime = 3302,

		// AUAudioFilePlayer
		/// <summary>To be added.</summary>
		ScheduledFileIDs = 3310,
		/// <summary>To be added.</summary>
		ScheduledFileRegion = 3311,
		/// <summary>To be added.</summary>
		ScheduledFilePrime = 3312,
		/// <summary>To be added.</summary>
		ScheduledFileBufferSizeFrames = 3313,
		/// <summary>To be added.</summary>
		ScheduledFileNumberBuffers = 3314,

#if MONOMAC
		// OS X-specific Music Device Properties
		/// <summary>To be added.</summary>
		SoundBankData = 1008,
		/// <summary>To be added.</summary>
		StreamFromDisk = 1011,
		/// <summary>To be added.</summary>
		SoundBankFSRef = 1012,

#endif // !MONOMAC

		// Music Device Properties
		/// <summary>To be added.</summary>
		InstrumentName = 1001,
		/// <summary>To be added.</summary>
		InstrumentNumber = 1004,

		// Music Device Properties used by DLSMusicDevice and AUMIDISynth
		/// <summary>To be added.</summary>
		InstrumentCount = 1000,
		/// <summary>To be added.</summary>
		BankName = 1007,
		/// <summary>To be added.</summary>
		SoundBankURL = 1100,

		// AUMIDISynth
		/// <summary>To be added.</summary>
		MidiSynthEnablePreload = 4119,

		// AUSampler
		/// <summary>To be added.</summary>
		LoadInstrument = 4102,
		/// <summary>To be added.</summary>
		LoadAudioFiles = 4101,

		// AUDeferredRenderer
		/// <summary>To be added.</summary>
		DeferredRendererPullSize = 3320,
		/// <summary>To be added.</summary>
		DeferredRendererExtraLatency = 3321,
		/// <summary>To be added.</summary>
		DeferredRendererWaitFrames = 3322,

#if MONOMAC
		// AUNetReceive
		/// <summary>To be added.</summary>
		Hostname = 3511,
		/// <summary>To be added.</summary>
		NetReceivePassword = 3512,

		// AUNetSend
		/// <summary>To be added.</summary>
		PortNum = 3513,
		/// <summary>To be added.</summary>
		TransmissionFormat = 3514,
		/// <summary>To be added.</summary>
		TransmissionFormatIndex = 3515,
		/// <summary>To be added.</summary>
		ServiceName = 3516,
		/// <summary>To be added.</summary>
		Disconnect = 3517,
		/// <summary>To be added.</summary>
		NetSendPassword = 3518,
#endif // MONOMAC
	}

	/// <summary>An enumeration whose values represent adjustable attributes such as pitch or volume.</summary>
	public enum AudioUnitParameterType // UInt32 in AudioUnitParameterInfo
	{
		// AUMixer3D unit
		/// <summary>The azimuth of an input bus of the 3D mixer audio unit, in degrees, from -180 to 180.</summary>
		Mixer3DAzimuth = 0,
		/// <summary>The elevation of an input bus of the 3D mixer audio unit, in degrees, from -90 to 90.</summary>
		Mixer3DElevation = 1,
		/// <summary>The distance of an input bus of the 3D mixer audio unit, in meters, from 0 to 10000.</summary>
		Mixer3DDistance = 2,
		/// <summary>The gain of an input or output bus of the 3D mixer audio unit, in decibels, from -120 to 20.</summary>
		Mixer3DGain = 3,
		/// <summary>The playback rate of an input bus of the 3D mixer audio unit, from 0.5 to 2.0.</summary>
		Mixer3DPlaybackRate = 4,
#if MONOMAC
		/// <summary>The dry/wet equal-power reverb blend of an input bus of the 3D mixer audio unit, in percent, from 0 to 100.</summary>
		Mixer3DReverbBlend = 5,
		/// <summary>The global reverb gain of the 3D mixer audio unit, in decibels, from -40 to 40.</summary>
		Mixer3DGlobalReverbGain = 6,
		/// <summary>The occlusion attenuation of an input bus of the 3D mixer audio unit, in decibels at 5 kHz, from -100 to 0. Occlusion is a low-pass filter applied before the reverb send, so it muffles both the direct and the reverb sound. A value of 0 means no filtering.</summary>
		Mixer3DOcclusionAttenuation = 7,
		/// <summary>The obstruction attenuation of an input bus of the 3D mixer audio unit, in decibels at 5 kHz, from -100 to 0. Obstruction is a low-pass filter applied after the reverb send, so it only muffles the direct sound. A value of 0 means no filtering.</summary>
		Mixer3DObstructionAttenuation = 8,
		/// <summary>The minimum gain of an input or output bus of the 3D mixer audio unit, in decibels, from -120 to 20.</summary>
		Mixer3DMinGain = 9,
		/// <summary>The maximum gain of an input or output bus of the 3D mixer audio unit, in decibels, from -120 to 20.</summary>
		Mixer3DMaxGain = 10,
		/// <summary>The read-only average power level before mixing, in decibels, of the first channel of the 3D mixer audio unit. Add the channel number to get the parameter for another channel.</summary>
		Mixer3DPreAveragePower = 1000,
		/// <summary>The read-only peak hold level before mixing, in decibels, of the first channel of the 3D mixer audio unit. Add the channel number to get the parameter for another channel.</summary>
		Mixer3DPrePeakHoldLevel = 2000,
		/// <summary>The read-only average power level after mixing, in decibels, of the first channel of the 3D mixer audio unit. Add the channel number to get the parameter for another channel.</summary>
		Mixer3DPostAveragePower = 3000,
		/// <summary>The read-only peak hold level after mixing, in decibels, of the first channel of the 3D mixer audio unit. Add the channel number to get the parameter for another channel.</summary>
		Mixer3DPostPeakHoldLevel = 4000,
#else
		/// <summary>Whether an input bus of the 3D mixer audio unit is enabled. This legacy parameter isn't available on Mac Catalyst.</summary>
		Mixer3DEnable = 5,
		/// <summary>The minimum gain constraint of an input bus of the 3D mixer audio unit, from 0 to 1. This legacy parameter isn't available on Mac Catalyst.</summary>
		Mixer3DMinGain = 6,
		/// <summary>The maximum gain constraint of an input bus of the 3D mixer audio unit, from 0 to 1. This legacy parameter isn't available on Mac Catalyst.</summary>
		Mixer3DMaxGain = 7,
		/// <summary>The dry/wet equal-power reverb blend of an input bus of the 3D mixer audio unit, in percent, from 0 to 100. This legacy parameter isn't available on Mac Catalyst.</summary>
		Mixer3DReverbBlend = 8,
		/// <summary>The global reverb gain of the 3D mixer audio unit, in decibels, from -40 to 40. This legacy parameter isn't available on Mac Catalyst.</summary>
		Mixer3DGlobalReverbGain = 9,
		/// <summary>The occlusion attenuation of an input bus of the 3D mixer audio unit, in decibels at 5 kHz, from -100 to 0. Occlusion is a low-pass filter applied before the reverb send, so it muffles both the direct and the reverb sound. A value of 0 means no filtering. This legacy parameter isn't available on Mac Catalyst.</summary>
		Mixer3DOcclusionAttenuation = 10,
		/// <summary>The obstruction attenuation of an input bus of the 3D mixer audio unit, in decibels at 5 kHz, from -100 to 0. Obstruction is a low-pass filter applied after the reverb send, so it only muffles the direct sound. A value of 0 means no filtering. This legacy parameter isn't available on Mac Catalyst.</summary>
		Mixer3DObstructionAttenuation = 11,
#endif

		// AUSpatialMixer unit
		/// <summary>The azimuth of an input bus of the spatial mixer audio unit, in degrees, from -180 to 180.</summary>
		SpatialAzimuth = 0,
		/// <summary>The elevation of an input bus of the spatial mixer audio unit, in degrees, from -90 to 90.</summary>
		SpatialElevation = 1,
		/// <summary>The distance of an input bus of the spatial mixer audio unit, in meters, from 0 to 10000.</summary>
		SpatialDistance = 2,
		/// <summary>The gain of an input or output bus of the spatial mixer audio unit, in decibels, from -120 to 20.</summary>
		SpatialGain = 3,
		/// <summary>The playback rate of an input bus of the spatial mixer audio unit, from 0.5 to 2.0.</summary>
		SpatialPlaybackRate = 4,
		/// <summary>Whether an input bus of the spatial mixer audio unit is enabled.</summary>
		SpatialEnable = 5,
		/// <summary>The minimum gain constraint of an input bus of the spatial mixer audio unit, from 0 to 10.</summary>
		SpatialMinGain = 6,
		/// <summary>The maximum gain constraint of an input bus of the spatial mixer audio unit, from 0 to 10.</summary>
		SpatialMaxGain = 7,
		/// <summary>The dry/wet equal-power reverb blend of an input bus of the spatial mixer audio unit, in percent, from 0 to 100.</summary>
		SpatialReverbBlend = 8,
		/// <summary>The global reverb gain of the spatial mixer audio unit, in decibels, from -40 to 40.</summary>
		SpatialGlobalReverbGain = 9,
		/// <summary>The occlusion attenuation of an input bus of the spatial mixer audio unit, in decibels at 5 kHz, from -100 to 0. Occlusion is a low-pass filter applied before the reverb send, so it muffles both the direct and the reverb sound. A value of 0 means no filtering.</summary>
		SpatialOcclusionAttenuation = 10,
		/// <summary>The obstruction attenuation of an input bus of the spatial mixer audio unit, in decibels at 5 kHz, from -100 to 0. Obstruction is a low-pass filter applied after the reverb send, so it only muffles the direct sound. A value of 0 means no filtering.</summary>
		SpatialObstructionAttenuation = 11,

		// Reverb applicable to the 3DMixer or AUSpatialMixer
		/// <summary>The frequency of the reverb filter of the spatial mixer audio unit, in hertz, from 10 to 20000.</summary>
		ReverbFilterFrequency = 14,
		/// <summary>The bandwidth of the reverb filter of the spatial mixer audio unit, in octaves, from 0.05 to 4.0.</summary>
		ReverbFilterBandwidth = 15,
		/// <summary>The gain of the reverb filter of the spatial mixer audio unit, in decibels, from -18 to 18.</summary>
		ReverbFilterGain = 16,
		/// <summary>The type of the reverb filter of the spatial mixer audio unit, as an index into the N-band equalizer filter types.</summary>
		[MacCatalyst (13, 1)]
		ReverbFilterType = 17,
		/// <summary>Whether the reverb filter of the spatial mixer audio unit is enabled.</summary>
		[MacCatalyst (13, 1)]
		ReverbFilterEnable = 18,

		// AUMultiChannelMixer
		/// <summary>The volume of a bus of the multichannel mixer audio unit, as a linear gain.</summary>
		MultiChannelMixerVolume = 0,
		/// <summary>Whether a bus of the multichannel mixer audio unit is enabled.</summary>
		MultiChannelMixerEnable = 1,
		/// <summary>The pan of a bus of the multichannel mixer audio unit, from -1 (left) to 1 (right). This only applies when the output isn't mono.</summary>
		MultiChannelMixerPan = 2,

		// AUMatrixMixer unit
		/// <summary>The volume of the matrix mixer audio unit.</summary>
		MatrixMixerVolume = 0,
		/// <summary>Whether a bus of the matrix mixer audio unit is enabled.</summary>
		MatrixMixerEnable = 1,

		// AudioDeviceOutput, DefaultOutputUnit, and SystemOutputUnit units
		/// <summary>The volume of an output audio unit, as a linear gain from 0 to 1.</summary>
		HALOutputVolume = 14,

		// AUTimePitch, AUTimePitch (offline), AUPitch units
		/// <summary>The playback rate of the time-pitch audio unit.</summary>
		TimePitchRate = 0,
#if MONOMAC
		/// <summary>The pitch shift of the time-pitch audio unit.</summary>
		TimePitchPitch = 1,
		/// <summary>The effect blend of the pitch audio unit.</summary>
		TimePitchEffectBlend = 2,
#endif

		// AUNewTimePitch
		/// <summary>The playback rate of the new time-pitch audio unit, from 1/32 to 32.</summary>
		NewTimePitchRate = 0,
		/// <summary>The pitch shift of the new time-pitch audio unit, in cents, from -2400 to 2400.</summary>
		NewTimePitchPitch = 1,
		/// <summary>The smoothness of the output of the new time-pitch audio unit, from 3 to 32. Higher values sound smoother, but use more CPU.</summary>
		NewTimePitchOverlap = 4,
		/// <summary>Whether the new time-pitch audio unit uses peak locking to keep spectral phase coherence, which uses more CPU but results in a less reverberant sound.</summary>
		NewTimePitchEnablePeakLocking = 6,

		// AUSampler unit
		/// <summary>The gain of the sampler audio unit, in decibels, from -90 to 12.</summary>
		AUSamplerGain = 900,
		/// <summary>The coarse tuning of the sampler audio unit, in semitones, from -24 to 24.</summary>
		AUSamplerCoarseTuning = 901,
		/// <summary>The fine tuning of the sampler audio unit, in cents, from -99 to 99.</summary>
		AUSamplerFineTuning = 902,
		/// <summary>The pan of the sampler audio unit, from -1 (left) to 1 (right).</summary>
		AUSamplerPan = 903,

		// AUBandpass
		/// <summary>The center frequency of the band-pass filter audio unit, in hertz, from 20 to half the sample rate.</summary>
		BandpassCenterFrequency = 0,
		/// <summary>The bandwidth of the band-pass filter audio unit, in cents, from 100 to 12000.</summary>
		BandpassBandwidth = 1,

		// AUHipass
		/// <summary>The cutoff frequency of the high-pass filter audio unit, in hertz, from 10 to half the sample rate.</summary>
		HipassCutoffFrequency = 0,
		/// <summary>The resonance of the high-pass filter audio unit, in decibels, from -20 to 40.</summary>
		HipassResonance = 1,

		// AULowpass
		/// <summary>The cutoff frequency of the low-pass filter audio unit, in hertz, from 10 to half the sample rate.</summary>
		LowPassCutoffFrequency = 0,
		/// <summary>The resonance of the low-pass filter audio unit, in decibels, from -20 to 40.</summary>
		LowPassResonance = 1,

		// AUHighShelfFilter
		/// <summary>The cutoff frequency of the high-shelf filter audio unit, in hertz, from 10000 to half the sample rate.</summary>
		HighShelfCutOffFrequency = 0,
		/// <summary>The gain of the high-shelf filter audio unit, in decibels, from -40 to 40.</summary>
		HighShelfGain = 1,

		// AULowShelfFilter
		/// <summary>The cutoff frequency of the low-shelf filter audio unit, in hertz, from 10 to 200.</summary>
		AULowShelfCutoffFrequency = 0,
		/// <summary>The gain of the low-shelf filter audio unit, in decibels, from -40 to 40.</summary>
		AULowShelfGain = 1,

#if !XAMCORE_5_0 // I can't find this value in the headers anymore
		/// <summary>The decay time of the DC filter audio unit. This audio unit isn't available anymore.</summary>
		[Obsoleted (PlatformName.iOS, 7, 0)]
		[Obsoleted (PlatformName.MacCatalyst, 13, 1)]
		AUDCFilterDecayTime = 0,
#endif

		// AUParametricEQ
		/// <summary>The center frequency of the parametric equalizer audio unit, in hertz, from 20 to half the sample rate.</summary>
		ParametricEQCenterFreq = 0,
		/// <summary>The Q factor of the parametric equalizer audio unit, from 0.1 to 20.</summary>
		ParametricEQQ = 1,
		/// <summary>The gain of the parametric equalizer audio unit, in decibels, from -20 to 20.</summary>
		ParametricEQGain = 2,

		// AUPeakLimiter
		/// <summary>The attack time of the peak limiter audio unit, in seconds, from 0.001 to 0.03.</summary>
		LimiterAttackTime = 0,
		/// <summary>The decay time of the peak limiter audio unit, in seconds, from 0.001 to 0.06.</summary>
		LimiterDecayTime = 1,
		/// <summary>The gain applied before limiting by the peak limiter audio unit, in decibels, from -40 to 40.</summary>
		LimiterPreGain = 2,

		// AUDynamicsProcessor
		/// <summary>The threshold of the dynamics processor audio unit, in decibels, from -40 to 20.</summary>
		DynamicsProcessorThreshold = 0,
		/// <summary>The headroom of the dynamics processor audio unit, in decibels, from 0.1 to 40. Lower values result in more compression.</summary>
		DynamicsProcessorHeadRoom = 1,
		/// <summary>The expansion ratio of the dynamics processor audio unit, from 1 to 50.</summary>
		DynamicsProcessorExpansionRatio = 2,
		/// <summary>The expansion threshold of the dynamics processor audio unit, in decibels.</summary>
		DynamicsProcessorExpansionThreshold = 3,
		/// <summary>The attack time of the dynamics processor audio unit, in seconds, from 0.0001 to 0.2.</summary>
		DynamicsProcessorAttackTime = 4,
		/// <summary>The release time of the dynamics processor audio unit, in seconds, from 0.01 to 3.</summary>
		DynamicsProcessorReleaseTime = 5,
		/// <summary>The overall gain of the dynamics processor audio unit, in decibels, from -40 to 40. Use <see cref="DynamicsProcessorOverallGain" /> instead.</summary>
		[Deprecated (PlatformName.iOS, 15, 0, message: "Use 'DynamicsProcessorOverallGain' instead.")]
		[Deprecated (PlatformName.TvOS, 15, 0, message: "Use 'DynamicsProcessorOverallGain' instead.")]
		[Deprecated (PlatformName.MacOSX, 12, 0, message: "Use 'DynamicsProcessorOverallGain' instead.")]
		[Deprecated (PlatformName.MacCatalyst, 15, 0, message: "Use 'DynamicsProcessorOverallGain' instead.")]
		DynamicsProcessorMasterGain = 6,
		/// <summary>The overall gain of the dynamics processor audio unit, in decibels, from -40 to 40.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
		DynamicsProcessorOverallGain = 6,
		/// <summary>The read-only amount of compression applied by the dynamics processor audio unit, in decibels.</summary>
		DynamicsProcessorCompressionAmount = 1000,
		/// <summary>The read-only input amplitude of the dynamics processor audio unit, in decibels.</summary>
		DynamicsProcessorInputAmplitude = 2000,
		/// <summary>The read-only output amplitude of the dynamics processor audio unit, in decibels.</summary>
		DynamicsProcessorOutputAmplitude = 3000,

		// AUVarispeed
		/// <summary>The playback rate of the varispeed audio unit, from 0.25 to 4.</summary>
		VarispeedPlaybackRate = 0,
		/// <summary>The playback rate of the varispeed audio unit, as a pitch change in cents, from -2400 to 2400.</summary>
		VarispeedPlaybackCents = 1,

		// Distortion unit 
		/// <summary>The delay of the distortion audio unit, in milliseconds, from 0.1 to 500.</summary>
		DistortionDelay = 0,
		/// <summary>The decay rate of the distortion audio unit, from 0.1 to 50.</summary>
		DistortionDecay = 1,
		/// <summary>The delay mix of the distortion audio unit, in percent, from 0 to 100.</summary>
		DistortionDelayMix = 2,
		/// <summary>The decimation of the distortion audio unit, in percent, from 0 to 100.</summary>
		DistortionDecimation = 3,
		/// <summary>The rounding of the distortion audio unit, in percent, from 0 to 100.</summary>
		DistortionRounding = 4,
		/// <summary>The decimation mix of the distortion audio unit, in percent, from 0 to 100.</summary>
		DistortionDecimationMix = 5,
		/// <summary>The linear term of the polynomial distortion of the distortion audio unit, as a linear gain from 0 to 1.</summary>
		DistortionLinearTerm = 6,
		/// <summary>The squared term of the polynomial distortion of the distortion audio unit, as a linear gain from 0 to 20.</summary>
		DistortionSquaredTerm = 7,
		/// <summary>The cubic term of the polynomial distortion of the distortion audio unit, as a linear gain from 0 to 20.</summary>
		DistortionCubicTerm = 8,
		/// <summary>The polynomial distortion mix of the distortion audio unit, in percent, from 0 to 100.</summary>
		DistortionPolynomialMix = 9,
		/// <summary>The first ring modulator frequency of the distortion audio unit, in hertz, from 0.5 to 8000.</summary>
		DistortionRingModFreq1 = 10,
		/// <summary>The second ring modulator frequency of the distortion audio unit, in hertz, from 0.5 to 8000.</summary>
		DistortionRingModFreq2 = 11,
		/// <summary>The ring modulator balance of the distortion audio unit, in percent, from 0 to 100.</summary>
		DistortionRingModBalance = 12,
		/// <summary>The ring modulator mix of the distortion audio unit, in percent, from 0 to 100.</summary>
		DistortionRingModMix = 13,
		/// <summary>The soft clip gain of the distortion audio unit, in decibels, from -80 to 20.</summary>
		DistortionSoftClipGain = 14,
		/// <summary>The final dry/wet mix of the distortion audio unit, in percent, from 0 to 100.</summary>
		DistortionFinalMix = 15,

		// AUDelay
		/// <summary>The wet/dry mix of the delay audio unit, as an equal-power crossfade from 0 to 100.</summary>
		DelayWetDryMix = 0,
		/// <summary>The delay time of the delay audio unit, in seconds, from 0 to 2.</summary>
		DelayTime = 1,
		/// <summary>The feedback of the delay audio unit, in percent, from -100 to 100.</summary>
		DelayFeedback = 2,
		/// <summary>The cutoff frequency of the low-pass filter of the delay audio unit, in hertz, from 10 to half the sample rate.</summary>
		DelayLopassCutoff = 3,

		// AUNBandEQ
		/// <summary>The overall gain of the N-band equalizer audio unit, in decibels, from -96 to 24.</summary>
		AUNBandEQGlobalGain = 0,
		/// <summary>Whether the first band of the N-band equalizer audio unit is bypassed. Add the band index to get the parameter for another band.</summary>
		AUNBandEQBypassBand = 1000,
		/// <summary>The filter type of the first band of the N-band equalizer audio unit. Add the band index to get the parameter for another band.</summary>
		AUNBandEQFilterType = 2000,
		/// <summary>The frequency of the first band of the N-band equalizer audio unit, in hertz, from 20 to half the sample rate. Add the band index to get the parameter for another band.</summary>
		AUNBandEQFrequency = 3000,
		/// <summary>The gain of the first band of the N-band equalizer audio unit, in decibels, from -96 to 24. Add the band index to get the parameter for another band.</summary>
		AUNBandEQGain = 4000,
		/// <summary>The bandwidth of the first band of the N-band equalizer audio unit, in octaves, from 0.05 to 5. Add the band index to get the parameter for another band.</summary>
		AUNBandEQBandwidth = 5000,

		// AURandomUnit
		/// <summary>The first bound of the random audio unit.</summary>
		RandomBoundA = 0,
		/// <summary>The second bound of the random audio unit.</summary>
		RandomBoundB = 1,
		/// <summary>The curve of the random audio unit.</summary>
		RandomCurve = 2,

#if !MONOMAC
		// iOS reverb
		/// <summary>The dry/wet mix of the reverb audio unit, as a crossfade from 0 to 100.</summary>
		Reverb2DryWetMix = 0,
		/// <summary>The gain of the reverb audio unit, in decibels, from -20 to 20.</summary>
		Reverb2Gain = 1,
		/// <summary>The minimum delay time of the reverb audio unit, in seconds, from 0.0001 to 1.</summary>
		Reverb2MinDelayTime = 2,
		/// <summary>The maximum delay time of the reverb audio unit, in seconds, from 0.0001 to 1.</summary>
		Reverb2MaxDelayTime = 3,
		/// <summary>The decay time of the reverb audio unit at 0 Hz, in seconds, from 0.001 to 20.</summary>
		Reverb2DecayTimeAt0Hz = 4,
		/// <summary>The decay time of the reverb audio unit at the Nyquist frequency (half the sample rate), in seconds, from 0.001 to 20.</summary>
		Reverb2DecayTimeAtNyquist = 5,
		/// <summary>The number of random reflections of the reverb audio unit, from 1 to 1000.</summary>
		Reverb2RandomizeReflections = 6,
		/// <summary>Controls whether the reverb unit uses legacy processing behavior.</summary>
		Reverb2LegacyMode = 7,
#endif

		// RoundTripAAC
		/// <summary>The format used by the round-trip AAC audio unit: AAC, HE-AAC or HE-AACv2.</summary>
		RoundTripAacFormat = 0,
		/// <summary>The encoding strategy used by the round-trip AAC audio unit.</summary>
		RoundTripAacEncodingStrategy = 1,
		/// <summary>The bit rate or quality used by the round-trip AAC audio unit, depending on the encoding strategy.</summary>
		RoundTripAacRateOrQuality = 2,

		// Spacial Mixer
		/// <summary>The azimuth of an input bus of the spatial mixer audio unit, in degrees, from -180 to 180.</summary>
		SpacialMixerAzimuth = 0,
		/// <summary>The elevation of an input bus of the spatial mixer audio unit, in degrees, from -90 to 90.</summary>
		Elevation = 1,
		/// <summary>The distance of an input bus of the spatial mixer audio unit, in meters, from 0 to 10000.</summary>
		Distance = 2,
		/// <summary>The gain of an input or output bus of the spatial mixer audio unit, in decibels, from -120 to 20.</summary>
		Gain = 3,
		/// <summary>The playback rate of an input bus of the spatial mixer audio unit, from 0.5 to 2.0.</summary>
		PlaybackRate = 4,
		/// <summary>Whether an input bus of the spatial mixer audio unit is enabled.</summary>
		Enable = 5,
		/// <summary>The minimum gain constraint of an input bus of the spatial mixer audio unit, from 0 to 10.</summary>
		MinGain = 6,
		/// <summary>The maximum gain constraint of an input bus of the spatial mixer audio unit, from 0 to 10.</summary>
		MaxGain = 7,
		/// <summary>The dry/wet equal-power reverb blend of an input bus of the spatial mixer audio unit, in percent, from 0 to 100.</summary>
		ReverbBlend = 8,
		/// <summary>The global reverb gain of the spatial mixer audio unit, in decibels, from -40 to 40.</summary>
		GlobalReverbGain = 9,
		/// <summary>The occlusion attenuation of an input bus of the spatial mixer audio unit, in decibels at 5 kHz, from -100 to 0. Occlusion is a low-pass filter applied before the reverb send, so it muffles both the direct and the reverb sound. A value of 0 means no filtering.</summary>
		OcclusionAttenuation = 10,
#if !XAMCORE_5_0
		/// <summary>The occlusion attenuation of an input bus of the spatial mixer audio unit. Use <see cref="OcclusionAttenuation" /> instead.</summary>
		[Obsolete ("Use 'OcclusionAttenuation' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		OcclussionAttenuation = OcclusionAttenuation,
#endif
		/// <summary>The obstruction attenuation of an input bus of the spatial mixer audio unit, in decibels at 5 kHz, from -100 to 0. Obstruction is a low-pass filter applied after the reverb send, so it only muffles the direct sound. A value of 0 means no filtering.</summary>
		ObstructionAttenuation = 11,
	}

	/// <summary>Enumerates attenuation modes.</summary>
	[MacCatalyst (13, 1)]
	public enum SpatialMixerAttenuation {
		/// <summary>A power attenuation curve.</summary>
		Power = 0,
		/// <summary>An exponential attenuation curve.</summary>
		Exponential = 1,
		/// <summary>An inverse attenuation curve.</summary>
		Inverse = 2,
		/// <summary>A linear attenuation curve.</summary>
		Linear = 3,
	}

	/// <summary>Flagging enumeration used to control spatial mixing.</summary>
	[Flags]
	[MacCatalyst (13, 1)]
	public enum SpatialMixerRenderingFlags {
		/// <summary>Applies an interaural delay, the difference in arrival time of a sound between the left and right ears.</summary>
		InterAuralDelay = (1 << 0),
		/// <summary>Attenuates the sound based on its distance from the listener.</summary>
		[Deprecated (PlatformName.iOS, 9, 0)]
		[Deprecated (PlatformName.TvOS, 9, 0)]
		[Deprecated (PlatformName.MacCatalyst, 13, 1)]
		[Deprecated (PlatformName.MacOSX, 10, 11)]
		DistanceAttenuation = (1 << 2),
	}

	/// <summary>Enumerates timing flags for rendering audio slices.</summary>
	[Flags]
	public enum ScheduledAudioSliceFlag {
		/// <summary>The audio unit is done with the slice.</summary>
		Complete = 0x01,
		/// <summary>Some part of the slice was played.</summary>
		BeganToRender = 0x02,
		/// <summary>Some part of the slice wasn't played, because it was scheduled too late.</summary>
		BeganToRenderLate = 0x04,

		/// <summary>The slice should loop indefinitely.</summary>
		[MacCatalyst (13, 1)]
		Loop = 0x08,
		/// <summary>The slice should interrupt any previously scheduled slice. By default, a slice scheduled after a playing slice isn't played until the playing slice is done.</summary>
		[MacCatalyst (13, 1)]
		Interrupt = 0x10,
		/// <summary>The slice should interrupt any previously scheduled slice, but only at a loop point in that slice.</summary>
		[MacCatalyst (13, 1)]
		InterruptAtLoop = 0x20,
	}

	/// <summary>An enumeration whose values specify roles and contexts for audio unit properties.</summary>
	public enum AudioUnitScopeType { // UInt32 AudioUnitScope
		/// <summary>The context for characteristics that apply to the audio unit as a whole.</summary>
		Global = 0,
		/// <summary>The context for audio data that comes into the audio unit.</summary>
		Input = 1,
		/// <summary>The context for audio data that leaves the audio unit.</summary>
		Output = 2,
		/// <summary>A context specific to the control scope of parameters, for example MIDI channels.</summary>
		Group = 3,
		/// <summary>A distinct rendering context, for example a single timbre in a multitimbral instrument, or a single loop in a looper unit.</summary>
		Part = 4,
		/// <summary>A context for changes to an individual note. The element ID is the unique note ID returned when the note was started.</summary>
		Note = 5,
		/// <summary>A context that works as a layer within a part, and allows grouped control of <see cref="LayerItem" /> parameters, for example the percussive attack layer of an electric organ instrument.</summary>
		Layer = 6,
		/// <summary>A context that represents an individual element within a layer, for example an individual sample zone, envelope generator or filter in a synthesizer.</summary>
		LayerItem = 7,
	}

	/// <summary>An enumeration whose values specify configuration flags for audio-unit rendering.</summary>
	[Flags]
	public enum AudioUnitRenderActionFlags { // UInt32 AudioUnitRenderActionFlags
		/// <summary>The render notification callback is called before the render operation.</summary>
		PreRender = (1 << 2),
		/// <summary>The render notification callback is called after the render operation.</summary>
		PostRender = (1 << 3),
		/// <summary>The buffer only contains silence. This is only a hint: the originator of the buffer must still fill it with zeroes.</summary>
		OutputIsSilence = (1 << 4),
		/// <summary>An offline audio unit is being preflighted, which happens before the actual offline rendering. This is for offline processing that needs to see all the audio data first, such as normalizing an audio file.</summary>
		OfflinePreflight = (1 << 5),
		/// <summary>An offline audio unit was preflighted successfully, and should now process the input data.</summary>
		OfflineRender = (1 << 6),
		/// <summary>An offline audio unit completed its preflight or render operations.</summary>
		OfflineComplete = (1 << 7),
		/// <summary>The render operation of the audio unit returned an error. The error is available through the last render error property, and the audio data passed to the post-render notification is invalid.</summary>
		PostRenderError = (1 << 8),
		/// <summary>The arguments passed to the render operation aren't checked. This saves time when the caller is sure the arguments are correct.</summary>
		DoNotCheckRenderArgs = (1 << 9),
	}

	/// <summary>Enumerates events relating to remote control commands.</summary>
	public enum AudioUnitRemoteControlEvent // Unused?
	{
		/// <summary>Toggles between playing and pausing the host's transport.</summary>
		TogglePlayPause = 1,
		/// <summary>Toggles recording in the host's transport.</summary>
		ToggleRecord = 2,
		/// <summary>Rewinds the host's transport.</summary>
		Rewind = 3,
	}

	/// <summary>Enumerates audio unit bus types.</summary>
	[Native]
	public enum AudioUnitBusType : long {
		/// <summary>An input bus.</summary>
		Input = 1,
		/// <summary>An output bus.</summary>
		Output = 2,
	}

	/// <summary>Enumerates flag values that describe the state of an audio transport.</summary>
	[Native]
	public enum AUHostTransportStateFlags : ulong {
		/// <summary>Indicates that a state change has occurred, such as a stop, start, seek, or other change since the host transport state block was last called.</summary>
		Changed = 1,
		/// <summary>Indicates that the transport is moving.</summary>
		Moving = 2,
		/// <summary>Indicates that the host is able to record, or is currently recording.</summary>
		Recording = 4,
		/// <summary>Indicates that the host is cycling.</summary>
		Cycling = 8,
	}

	/// <summary>Specifies sample times for scheduling audio unit events.</summary>
	public enum AUEventSampleTime : long {
		/// <summary>Schedules the event to occur immediately.</summary>
		Immediate = unchecked((long) 0xffffffff00000000),
	}

	/// <summary>Enumerates options that can be used while instantiating a <see cref="AUAudioUnit" />.</summary>
	[MacCatalyst (13, 1)]
	public enum AudioComponentInstantiationOptions : uint {
		/// <summary>Requests that the audio unit is loaded into a separate extension process.</summary>
		OutOfProcess = 1,
		/// <summary>Requests that the audio unit is loaded into the current process.</summary>
		[NoiOS, NoTV, NoMacCatalyst]
		InProcess = 2,
		/// <summary>Indicates that the audio unit was loaded into a separate process.</summary>
		[iOS (14, 5), TV (14, 5), NoMac]
		[MacCatalyst (14, 5)]
		LoadedRemotely = 1u << 31,
	}

	/// <summary>Enumerates audio unit bus input-output capabilities.</summary>
	[Native]
	public enum AUAudioUnitBusType : long {
		/// <summary>Indicates an input bus.</summary>
		Input = 1,
		/// <summary>Indicates an output bus.</summary>
		Output = 2,
	}

	/// <summary>Enumerates options that describe an audio unit parameter, as returned by <see cref="AUParameter.Flags" />.</summary>
	public enum AudioUnitParameterOptions : uint {
		/// <summary>The audio unit generated the parameter name dynamically. In native code, the host must release the name when it's done with it.</summary>
		CFNameRelease = (1 << 4),
		/// <summary>The parameter isn't saved in presets.</summary>
		OmitFromPresets = (1 << 13),
		/// <summary>The host should plot the history of the parameter's values, for example for a meter.</summary>
		PlotHistory = (1 << 14),
		/// <summary>The parameter is a read-only meter.</summary>
		MeterReadOnly = (1 << 15),
		/// <summary>A mask for the bits that specify how the parameter's values should be scaled for display.</summary>
		DisplayMask = (7 << 16) | (1 << 22),
		/// <summary>The parameter's values should be displayed on a square root scale.</summary>
		DisplaySquareRoot = (1 << 16),
		/// <summary>The parameter's values should be displayed on a squared scale.</summary>
		DisplaySquared = (2 << 16),
		/// <summary>The parameter's values should be displayed on a cubed scale.</summary>
		DisplayCubed = (3 << 16),
		/// <summary>The parameter's values should be displayed on a cube root scale.</summary>
		DisplayCubeRoot = (4 << 16),
		/// <summary>The parameter's values should be displayed on an exponential scale.</summary>
		DisplayExponential = (5 << 16),
		/// <summary>The parameter belongs to a clump (a group of related parameters), and the clump ID is valid.</summary>
		HasClump = (1 << 20),
		/// <summary>The audio unit can provide string representations of the parameter's values.</summary>
		ValuesHaveStrings = (1 << 21),
		/// <summary>The parameter's values should be displayed on a logarithmic scale.</summary>
		DisplayLogarithmic = (1 << 22),
		/// <summary>Hints to the host that the parameter should be controlled with the highest available resolution, because a 7-bit resolution (such as a single MIDI control message) is too coarse.</summary>
		IsHighResolution = (1 << 23),
		/// <summary>Changing the parameter in real time causes a glitch or another undesirable effect.</summary>
		NonRealTime = (1 << 24),
		/// <summary>The parameter can be ramped.</summary>
		CanRamp = (1 << 25),
		/// <summary>The parameter is obscure, and a user interface should only display it in an expert mode.</summary>
		ExpertMode = (1 << 26),
		/// <summary>The parameter has a valid name string.</summary>
		HasCFNameString = (1 << 27),
		/// <summary>Changing the parameter may change any number of other parameters in the audio unit.</summary>
		IsGlobalMeta = (1 << 28),
		/// <summary>Changing the parameter may change other parameters in the same element.</summary>
		IsElementMeta = (1 << 29),
		/// <summary>The parameter can be read.</summary>
		IsReadable = (1 << 30),
		/// <summary>The parameter can be written.</summary>
		IsWritable = unchecked((uint) 1 << 31),
	}

	/// <summary>Enumerates the results of validating an audio component.</summary>
	public enum AudioComponentValidationResult : uint {
		/// <summary>The validation result is unknown.</summary>
		Unknown = 0,
		/// <summary>The audio component passed validation.</summary>
		Passed,
		/// <summary>The audio component failed validation.</summary>
		Failed,
		/// <summary>The validation timed out before it completed.</summary>
		TimedOut,
		/// <summary>The audio component failed validation when it was opened, because it isn't authorized.</summary>
		UnauthorizedErrorOpen,
		/// <summary>The audio component failed validation when it was initialized, because it isn't authorized.</summary>
		UnauthorizedErrorInit,
	}

	/// <summary>Enumerates the distance attenuation curves of the spatial mixer audio unit.</summary>
	public enum AUSpatialMixerAttenuationCurve : uint {
		/// <summary>A power attenuation curve.</summary>
		Power = 0,
		/// <summary>An exponential attenuation curve.</summary>
		Exponential = 1,
		/// <summary>An inverse attenuation curve.</summary>
		Inverse = 2,
		/// <summary>A linear attenuation curve.</summary>
		Linear = 3,
	}

	/// <summary>Enumerates the rendering options of an input bus of the 3D mixer audio unit.</summary>
	public enum AU3DMixerRenderingFlags : uint {
		/// <summary>Applies an interaural delay, the difference in arrival time of a sound between the left and right ears.</summary>
		InterAuralDelay = (1 << 0),
		/// <summary>Applies a Doppler shift, based on the movement of the sound relative to the listener.</summary>
		DopplerShift = (1 << 1),
		/// <summary>Attenuates the sound based on its distance from the listener.</summary>
		DistanceAttenuation = (1 << 2),
		/// <summary>Applies a filter based on the distance of the sound from the listener.</summary>
		DistanceFilter = (1 << 3),
		/// <summary>Diffuses the sound based on its distance from the listener.</summary>
		DistanceDiffusion = (1 << 4),
		/// <summary>Attenuates the sound linearly based on its distance from the listener.</summary>
		LinearDistanceAttenuation = (1 << 5),
		/// <summary>Uses a constant reverb blend, regardless of the distance of the sound from the listener.</summary>
		ConstantReverbBlend = (1 << 6),
	}

	/// <summary>Enumerates the room types (factory presets) of the reverb used internally by Apple audio units.</summary>
	public enum AUReverbRoomType : uint {
		/// <summary>A small room.</summary>
		SmallRoom = 0,
		/// <summary>A medium room.</summary>
		MediumRoom = 1,
		/// <summary>A large room.</summary>
		LargeRoom = 2,
		/// <summary>A medium hall.</summary>
		MediumHall = 3,
		/// <summary>A large hall.</summary>
		LargeHall = 4,
		/// <summary>A plate reverb.</summary>
		Plate = 5,
		/// <summary>A medium chamber.</summary>
		MediumChamber = 6,
		/// <summary>A large chamber.</summary>
		LargeChamber = 7,
		/// <summary>A cathedral.</summary>
		Cathedral = 8,
		/// <summary>An alternative large room.</summary>
		LargeRoom2 = 9,
		/// <summary>An alternative medium hall.</summary>
		MediumHall2 = 10,
		/// <summary>A third medium hall.</summary>
		MediumHall3 = 11,
		/// <summary>An alternative large hall.</summary>
		LargeHall2 = 12,
		/// <summary>A general-purpose outdoor reverberation environment.</summary>
		[iOS (27, 0), TV (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
		OutdoorGeneral = 24,
	}

	/// <summary>Enumerates the flags of a scheduled audio slice.</summary>
	public enum AUScheduledAudioSliceFlags : uint {
		/// <summary>The audio unit is done with the slice.</summary>
		Complete = 1,
		/// <summary>Some part of the slice was played.</summary>
		BeganToRender = 2,
		/// <summary>Some part of the slice wasn't played, because it was scheduled too late.</summary>
		BeganToRenderLate = 4,
		/// <summary>The slice should loop indefinitely.</summary>
		Loop = 8,
		/// <summary>The slice should interrupt any previously scheduled slice. By default, a slice scheduled after a playing slice isn't played until the playing slice is done.</summary>
		Interrupt = 16,
		/// <summary>The slice should interrupt any previously scheduled slice, but only at a loop point in that slice.</summary>
		InterruptAtLoop = 32,
	}

	/// <summary>Enumerates the algorithms a spatial mixer can use to position a sound.</summary>
	public enum AUSpatializationAlgorithm : uint {
		/// <summary>Equal-power panning.</summary>
		EqualPowerPanning = 0,
		/// <summary>A spherical head model.</summary>
		SphericalHead = 1,
		/// <summary>A head-related transfer function (HRTF).</summary>
		Hrtf = 2,
		/// <summary>A sound field.</summary>
		SoundField = 3,
		/// <summary>Vector-based amplitude panning.</summary>
		VectorBasedPanning = 4,
		/// <summary>Passes stereo through without spatialization.</summary>
		StereoPassThrough = 5,
		/// <summary>A high-quality head-related transfer function (HRTF).</summary>
		HrtfHQ = 6,
		/// <summary>Chooses the algorithm based on the output type.</summary>
		[iOS (14, 0)]
		[TV (14, 0)]
		[MacCatalyst (14, 0)]
		UseOutputType = 7,
	}

	/// <summary>Enumerates attentuation curve types.</summary>
	public enum AU3DMixerAttenuationCurve : uint {
		/// <summary>Indicates an equal-power attenuation curve.</summary>
		Power = 0,
		/// <summary>Indicates an exponential attenuation curve.</summary>
		Exponential = 1,
		/// <summary>Indicates an inverse attenuation curve.</summary>
		Inverse = 2,
		/// <summary>Indicates a linear attenuation curve.</summary>
		Linear = 3,
	}

	/// <summary>Enumerates the rendering options of an input bus of the spatial mixer audio unit.</summary>
	public enum AUSpatialMixerRenderingFlags : uint {
		/// <summary>Applies an interaural delay, the difference in arrival time of a sound between the left and right ears.</summary>
		InterAuralDelay = (1 << 0),
		/// <summary>Attenuates the sound based on its distance from the listener.</summary>
		DistanceAttenuation = (1 << 2),
	}

	/// <summary>Enumerates the types of parameter automation events. Hosts can use the touch and release events to know when a user interface gesture, such as touching and releasing a fader, starts and ends.</summary>
	[MacCatalyst (13, 1)]
	public enum AUParameterAutomationEventType : uint {
		/// <summary>The event contains an updated value for the parameter.</summary>
		Value = 0,
		/// <summary>The event marks the start of a touch gesture on a user interface element.</summary>
		Touch = 1,
		/// <summary>The event marks the end of a touch gesture on a user interface element.</summary>
		Release = 2,
	}

	/// <summary>Enumerates the speech activity events that a voice processing audio unit can report.</summary>
	[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
	public enum AUVoiceIOSpeechActivityEvent : uint {
		/// <summary>Speech started.</summary>
		Started = 0,
		/// <summary>Speech ended.</summary>
		Ended = 1,
	}

	/// <summary>Enumerates the types of audio unit events.</summary>
	[iOS (16, 0), TV (16, 0), MacCatalyst (16, 0)]
	public enum AudioUnitEventType : uint {
		/// <summary>The value of a parameter changed.</summary>
		ParameterValueChange = 0,
		/// <summary>The user started changing a parameter.</summary>
		BeginParameterChangeGesture = 1,
		/// <summary>The user finished changing a parameter.</summary>
		EndParameterChangeGesture = 2,
		/// <summary>A property changed.</summary>
		PropertyChange = 3,
	}


	/// <summary>Enumerates the subtypes of the audio units that Apple provides.</summary>
	public enum AudioUnitSubType : uint {
		/// <summary>An audio unit that converts between linear PCM formats (sample rate, bit depth and interleaving).</summary>
		AUConverter = 0x636F6E76, // 'conv'
		/// <summary>An audio unit that controls the playback rate. A faster rate also results in a higher pitch.</summary>
		Varispeed = 0x76617269, // 'vari'
		/// <summary>An audio unit that gets its input on a different thread than the thread its render method is called on. This adds a delay of one buffer between input and output.</summary>
		DeferredRenderer = 0x64656672, // 'defr'
		/// <summary>An audio unit that duplicates its single input bus to two output buses.</summary>
		Splitter = 0x73706C74, // 'splt'
		/// <summary>An audio unit that sends its input bus to any number of output buses. This is more lightweight than <see cref="Splitter" />, even for two output buses.</summary>
		MultiSplitter = 0x6D73706C, // 'mspl'
		/// <summary>An audio unit that merges two input buses into a single output bus.</summary>
		Merger = 0x6D657267, // 'merg'
		/// <summary>An audio unit that provides good quality time stretching and pitch shifting, using less CPU than the time-pitch audio unit.</summary>
		NewTimePitch = 0x6E757470, // 'nutp'
		/// <summary>An audio unit that provides time-domain time stretching.</summary>
		AUiPodTimeOther = 0x6970746F, // 'ipto'
		/// <summary>An audio unit that encodes and decodes AAC data, to preview how audio sounds after AAC compression.</summary>
		RoundTripAac = 0x72616163, // 'raac'
		/// <summary>A generic output audio unit, which provides the start and stop API and converts between linear PCM formats.</summary>
		GenericOutput = 0x67656E72, // 'genr'
		/// <summary>An input and output audio unit that processes voice: it removes the audio played by the device from the incoming audio. Bus 0 is used for output, and bus 1 for input.</summary>
		VoiceProcessingIO = 0x7670696F, // 'vpio'
		/// <summary>A monotimbral sampler synthesizer that supports full interactive editing of its state.</summary>
		Sampler = 0x73616D70, // 'samp'
		/// <summary>A multitimbral, General MIDI compatible sampler synthesizer that can load instruments from DLS or SoundFont sample banks.</summary>
		MidiSynth = 0x6D73796E, // 'msyn'
		/// <summary>A peak limiter.</summary>
		PeakLimiter = 0x6C6D7472, // 'lmtr'
		/// <summary>A dynamics compressor and expander.</summary>
		DynamicsProcessor = 0x64636D70, // 'dcmp'
		/// <summary>A filter that passes frequencies below a cutoff frequency.</summary>
		LowPassFilter = 0x6C706173, // 'lpas'
		/// <summary>A filter that passes frequencies above a cutoff frequency.</summary>
		HighPassFilter = 0x68706173, // 'hpas'
		/// <summary>A filter that passes frequencies between a low and a high cutoff frequency.</summary>
		BandPassFilter = 0x62706173, // 'bpas'
		/// <summary>A filter that can be used to implement a treble control.</summary>
		HighShelfFilter = 0x68736866, // 'hshf'
		/// <summary>A filter that can be used to implement a bass control.</summary>
		LowShelfFilter = 0x6C736866, // 'lshf'
		/// <summary>A parametric equalizer.</summary>
		ParametricEQ = 0x706D6571, // 'pmeq'
		/// <summary>A distortion effect.</summary>
		Distortion = 0x64697374, // 'dist'
		/// <summary>A delay effect.</summary>
		Delay = 0x64656C79, // 'dely'
		/// <summary>An audio unit that delays its input by a specified number of samples.</summary>
		SampleDelay = 0x73646C79, // 'sdly'
		/// <summary>A graphic equalizer with a configurable number of bands, and a configurable filter type per band.</summary>
		NBandEQ = 0x6E626571, // 'nbeq'
		/// <summary>A mixer with any number of input buses, each with any number of channels, and one output bus with any number of channels.</summary>
		MultiChannelMixer = 0x6D636D78, // 'mcmx'
		/// <summary>A mixer with any number of input and output buses, each with any number of channels. The mix is controlled as a matrix of input, cross-point, output and global volumes.</summary>
		MatrixMixer = 0x6D786D78, // 'mxmx'
		/// <summary>A mixer that pans mono inputs in 3D space, and passes stereo inputs directly through to the output. It has a single output bus with 2, 4, 5, 6, 7 or 8 channels, and a built-in reverb.</summary>
		SpatialMixer = 0x3364656D, // '3dem'
		/// <summary>A generator that plays slices of audio scheduled at specific times.</summary>
		ScheduledSoundPlayer = 0x7373706C, // 'sspl'
		/// <summary>A generator that plays an audio file.</summary>
		AudioFilePlayer = 0x6166706C, // 'afpl'
		/// <summary>A light reverb.</summary>
		Reverb2 = 0x72766232, // 'rvb2'
		/// <summary>An audio unit that can be used to isolate a sound type.</summary>
		[iOS (16, 0), MacCatalyst (16, 0), NoTV]
		AUSoundIsolation = 0x766f6973, // 'vois'
		/// <summary>An audio unit that supports AudioMix separate-and-remix.</summary>
		[iOS (26, 0), Mac (26, 0), MacCatalyst (26, 0), NoTV]
		AUAudioMix = 0x616d6978, // 'amix'
#if MONOMAC
		/// <summary>An output audio unit that interfaces with any audio device (also known as AUHAL). Bus 0 is used to send output to the device, and bus 1 to receive input from the device.</summary>
		HALOutput = 0x6168616C, // 'ahal'
		/// <summary>An output audio unit that tracks the default output device selected by the user.</summary>
		DefaultOutput = 0x64656620, // 'def '
		/// <summary>An output audio unit that tracks the output device the user selected for system sounds, such as alerts.</summary>
		SystemOutput = 0x73797320, // 'sys '
		/// <summary>A multitimbral synthesizer that can use DLS or SoundFont sample banks.</summary>
		DLSSynth = 0x646C7320, // 'dls '
		/// <summary>An audio unit that provides high-quality time stretching and pitch shifting.</summary>
		TimePitch = 0x746D7074, // 'tmpt'
		/// <summary>A graphic equalizer with 10 or 31 bands.</summary>
		GraphicEQ = 0x67726571, // 'greq'
		/// <summary>A compressor and expander with 4 bands.</summary>
		MultiBandCompressor = 0x6D636D70, // 'mcmp'
		/// <summary>A reverb that can simulate different spaces.</summary>
		MatrixReverb = 0x6D726576, // 'mrev'
		/// <summary>An audio unit that changes the pitch.</summary>
		Pitch = 0x746D7074, // 'tmpt'
		/// <summary>A filter that combines five filters (low, three mids and high).</summary>
		AUFilter = 0x66696C74, // 'filt
		/// <summary>An audio unit that sends audio over the network, or to another app, to a <see cref="NetReceive" /> audio unit.</summary>
		NetSend = 0x6E736E64, // 'nsnd'
		/// <summary>An audio unit that plays a short tone in gaps between speech, like the tones a walkie-talkie makes.</summary>
		RogerBeep = 0x726F6772, // 'rogr'
		/// <summary>A mixer with mono or stereo inputs and a single stereo output.</summary>
		StereoMixer = 0x736D7872, // 'smxr'
		/// <summary>A panner that uses a spherical head model to pan to a stereo output.</summary>
		SphericalHeadPanner = 0x73706872, // 'sphr'
		/// <summary>A panner that pans between the two closest adjacent channels in 3D space to a surround output.</summary>
		VectorPanner = 0x76626173, // 'vbas'
		/// <summary>A panner that uses a sound field to pan to a surround output.</summary>
		SoundFieldPanner = 0x616D6269, // 'ambi'
		/// <summary>A panner that uses a generic head-related transfer function (HRTF) model to pan to a stereo output.</summary>
		HRTFPanner = 0x68727466, // 'hrtf'
		/// <summary>A generator that receives the audio sent by a <see cref="NetSend" /> audio unit.</summary>
		NetReceive = 0x6E726376, // 'nrcv'
#endif
	}

	/// <summary>Enumerates the quality of the drift compensation of a device in an aggregate device.</summary>
	[MacCatalyst (17, 0), NoTV, NoiOS]
	public enum AudioAggregateDriftCompensation : uint {
		/// <summary>The lowest quality.</summary>
		MinQuality = 0,
		/// <summary>Low quality.</summary>
		LowQuality = 0x20,
		/// <summary>Medium quality.</summary>
		MediumQuality = 0x40,
		/// <summary>High quality.</summary>
		HighQuality = 0x60,
		/// <summary>The highest quality.</summary>
		MaxQuality = 0x7F,
	}
}
