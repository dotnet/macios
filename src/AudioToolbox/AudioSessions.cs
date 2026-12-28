// 
// AudioSessions.cs:
//
// Authors: Mono Team
//     
// Copyright 2009 Novell, Inc
// Copyright 2011, 2012 Xamarin Inc.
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

using System.Collections.Generic;
using System.ComponentModel;
using CoreFoundation;

#nullable enable

namespace AudioToolbox {

	/// <summary>Status codes returned by the legacy audio session API.</summary>
	public enum AudioSessionErrors { // Implictly cast to OSType 
		/// <summary>The operation succeeded.</summary>
		None = 0,
		/// <summary>The audio session API has not been initialized.</summary>
		NotInitialized = 0x21696e69, // '!ini',
		/// <summary>The audio session API was initialized more than once.</summary>
		AlreadyInitialized = 0x696e6974, // 'init',
		/// <summary>Audio session initialization failed.</summary>
		InitializationError = 0x696e693f, // 'ini?',
		/// <summary>The property, its value, or the requested way of accessing it is not supported.</summary>
		UnsupportedPropertyError = 0x7074793f, // 'pty?',
		/// <summary>The property data has the wrong size.</summary>
		BadPropertySizeError = 0x2173697a, // '!siz',
		/// <summary>The operation requires an active audio session.</summary>
		NotActiveError = 0x21616374, // '!act',
		/// <summary>The required audio hardware is unavailable.</summary>
		NoHardwareError = 0x6e6f6877, // 'nohw'
		/// <summary>The audio session's category does not support the operation, or the session is inactive.</summary>
		IncompatibleCategory = 0x21636174, // '!cat'
		/// <summary>The operation requires an explicitly set audio session category, but none was set.</summary>
		NoCategorySet = 0x3f636174, // '?cat'
#if XAMCORE_5_0
		/// <summary>The audio session encountered an unspecified error.</summary>
		UnspecifiedError = 0x77686174, // 'what'
#else
		/// <summary>The audio session encountered an unspecified error.</summary>
		/// <remarks>Use <see cref="UnspecifiedError2" /> instead.</remarks>
		[EditorBrowsable (EditorBrowsableState.Never)]
		[Obsolete ("Use 'UnspecifiedError2' instead.")]
		UnspecifiedError = 0x77686371, // Preserve the legacy value for compatibility.

		/// <summary>The audio session encountered an unspecified error.</summary>
		UnspecifiedError2 = 0x77686174, // 'what'
#endif
	}

	/// <summary>An enumeration whose values represent the beginning and end of an audio session interruption.</summary>
	public enum AudioSessionInterruptionState { // UInt32 in AudioSessionInterruptionListener
		/// <summary>The interruption ended.</summary>
		End = 0,
		/// <summary>The interruption began.</summary>
		Begin = 1,
	}

	/// <summary>Categories for your audio session.</summary>
	public enum AudioSessionCategory { // UInt32 AudioSessionPropertyID
		/// <summary>
		/// 	    Use this category if playing audio is not your
		/// 	    application's main use and if your application can be used
		/// 	    with the sound off.  This allows background music to be
		/// 	    mixed with the audio your application produces.
		/// 	  </summary>
		AmbientSound = 0x616d6269, // 'ambi'
		/// <summary>
		/// 	    This is the default audio session category.
		/// 	  </summary>
		SoloAmbientSound = 0x736f6c6f, // 'solo'
		/// <summary>
		/// 	    Use this if the main use of your application is to play back music.
		/// 	  </summary>
		MediaPlayback = 0x6d656469, // 'medi'
		/// <summary>
		/// 	    Used to record audio.   This will prevent background audio and messages from playing back.
		/// 	  </summary>
		RecordAudio = 0x72656361, // 'reca'
		/// <summary>
		/// 	    Used to perform both playback and recording at the same time, for example for live chat applications.   
		/// 	  </summary>
		PlayAndRecord = 0x706c6172, // 'plar'
		/// <summary>
		/// 	    Use this category when you want to use the hardware accelerated audio support to perform audio conversions.   
		/// 	  </summary>
		AudioProcessing = 0x70726f63, // 'proc'
	}

	/// <summary>Possible values to override the audio route</summary>
	public enum AudioSessionRoutingOverride { // UInt32 AudioSessionPropertyID
		/// <summary>Use the normal audio route.</summary>
		None = 0,
		/// <summary>Send audio to the built-in speaker.  If a headset is plugged when this value is set, the microphone is also redirected to the built-in microphone.</summary>
		Speaker = 0x73706b72, // 'spkr'
	}

	/// <summary>The reason for AudioSession route change event to be raised.</summary>
	public enum AudioSessionRouteChangeReason { // UInt32 AudioSessionPropertyID
		/// <summary>The route changed, but there is no information about why.</summary>
		Unknown = 0,
		/// <summary>A new audio device has been plugged.</summary>
		NewDeviceAvailable = 1,
		/// <summary>The previous device is no longer available.</summary>
		OldDeviceUnavailable = 2,
		/// <summary>The AudioSession category has changed.</summary>
		CategoryChange = 3,
		/// <summary>The audio route was overridden, for example by switching from the receiver to the speaker.</summary>
		Override = 4,
		/// <summary>Device has woken up from sleep</summary>
		WakeFromSleep = 6,
		/// <summary>There is no audio device for the current set category in the audio session.  For example, recording when there is no microphone available.</summary>
		NoSuitableRouteForCategory = 7,
		/// <summary>The same input and output ports are in use, but their configuration changed.</summary>
		RouteConfigurationChange = 8,
	}

	/// <summary>An enumeration whose values indicate whether the application should resume after an interruption.</summary>
	public enum AudioSessionInterruptionType { // UInt32 AudioSessionInterruptionType
		/// <summary>Playback can resume when the interruption ends.</summary>
		ShouldResume = 1769108333, // 'irsm'
		/// <summary>Playback should not automatically resume when the interruption ends.</summary>
		ShouldNotResume = 561148781, // '!rsm'
	}

	// Should be internal with AudioSessionPropertyListener public
	/// <summary>An enumeration whose values specify properties for audio sessions.</summary>
	public enum AudioSessionProperty { // typedef UInt32 AudioSessionPropertyID
		/// <summary>The requested hardware sample rate, in hertz. The actual rate may differ.</summary>
		PreferredHardwareSampleRate = 0x68777372,
		/// <summary>The requested hardware I/O buffer duration, in seconds. The actual duration may differ.</summary>
		PreferredHardwareIOBufferDuration = 0x696f6264,
		/// <summary>The category of the audio session.</summary>
		AudioCategory = 0x61636174, // 'acat'
		/// <summary>The name of the current audio route. Use <see cref="AudioSessionProperty.AudioRouteDescription" /> instead.</summary>
		[Deprecated (PlatformName.iOS, 5, 0)]
		[Deprecated (PlatformName.MacOSX, 10, 7)]
		[Deprecated (PlatformName.TvOS, 9, 0)]
		[Deprecated (PlatformName.MacCatalyst, 13, 1)]
		AudioRoute = 0x726f7574,
		/// <summary>Reports the reason for a route change and the previous and current routes. Only available in the property change callback.</summary>
		AudioRouteChange = 0x726f6368,
		/// <summary>The current hardware sample rate, in hertz.</summary>
		CurrentHardwareSampleRate = 0x63687372,
		/// <summary>The current number of hardware input channels.</summary>
		CurrentHardwareInputNumberChannels = 0x63686963,
		/// <summary>The current number of hardware output channels.</summary>
		CurrentHardwareOutputNumberChannels = 0x63686f63,
		/// <summary>The current hardware output volume.</summary>
		CurrentHardwareOutputVolume = 0x63686f76,
		/// <summary>The current hardware input latency, in seconds.</summary>
		CurrentHardwareInputLatency = 0x63696c74,
		/// <summary>The current hardware output latency, in seconds.</summary>
		CurrentHardwareOutputLatency = 0x636f6c74,
		/// <summary>The current hardware I/O buffer duration, in seconds.</summary>
		CurrentHardwareIOBufferDuration = 0x63686264,
		/// <summary>Whether another app is playing audio.</summary>
		OtherAudioIsPlaying = 0x6f746872,
		/// <summary>The override for the current audio route.</summary>
		OverrideAudioRoute = 0x6f767264,
		/// <summary>Whether audio input is available.</summary>
		AudioInputAvailable = 0x61696176,
		/// <summary>Notifies a property change callback that the audio server exited. This property cannot be read or set.</summary>
		ServerDied = 0x64696564,
		/// <summary>Whether to lower the volume of other mixable audio when this session plays sound.</summary>
		[Deprecated (PlatformName.iOS, 7, 0)]
		[Deprecated (PlatformName.MacOSX, 10, 9)]
		[Deprecated (PlatformName.TvOS, 9, 0)]
		[Deprecated (PlatformName.MacCatalyst, 13, 1)]
		OtherMixableAudioShouldDuck = 0x6475636b,
		/// <summary>Overrides whether the session's category allows other apps to play audio while this session is active.</summary>
		OverrideCategoryMixWithOthers = 0x636d6978,
		/// <summary>Overrides whether the play-and-record category defaults to the speaker instead of the receiver when no other route is connected.</summary>
		OverrideCategoryDefaultToSpeaker = 0x6373706b, //'cspk'
		/// <summary>Overrides whether paired Bluetooth devices are available for input in the record and play-and-record categories.</summary>
		OverrideCategoryEnableBluetoothInput = 0x63626c75, //'cblu'
		/// <summary>Indicates whether playback should resume. Read this only in the callback that reports the end of an interruption.</summary>
		InterruptionType = 0x74797065,      // 'type'
		/// <summary>The audio session mode used with the current category.</summary>
		Mode = 0x6d6f6465,
		/// <summary>The selectable input sources for an attached accessory that supports source selection.</summary>
		InputSources = 0x73726373,      // 'srcs'
		/// <summary>The selectable output destinations for an attached accessory that supports destination selection.</summary>
		OutputDestinations = 0x64737473,        // 'dsts'
		/// <summary>The identifier of the selected input source, from the sources listed by <see cref="AudioSessionProperty.InputSources" />.</summary>
		InputSource = 0x69737263,       // 'isrc'
		/// <summary>The identifier of the selected output destination, from the destinations listed by <see cref="AudioSessionProperty.OutputDestinations" />.</summary>
		OutputDestination = 0x6f647374,     // 'odst'
		/// <summary>Whether the current input supports gain control.</summary>
		InputGainAvailable = 0x69676176,        // 'igav'
		/// <summary>The system-wide gain for the current input, from 0 (lowest) to 1 (highest). Valid only if the input supports gain control.</summary>
		InputGainScalar = 0x69677363,       // 'igsc'
		/// <summary>A dictionary describing the inputs and outputs of the current audio route.</summary>
		AudioRouteDescription = 0x63726172,     // 'crar'
	}

	/// <summary>The fine detail over the audio mode, an extension to the AudioSession Category</summary>
	/// <remarks>
	///   This property is used to do the fine-level control over
	///   the audio session. The major component is determined by
	///   the category of the audio session, and this is used to tune whether the session
	///   behaves in the default mode, Voice Chat, Video Recording or is being
	///   used in Measurement mode (where you get raw data, without
	///   any gain changes for Audio).
	/// </remarks>
	public enum AudioSessionMode { // UInt32 AudioSessionPropertyID
		/// <summary>
		///
		/// 	  The default value uses the same settings that existed in the
		/// 	  pre iOS 5.0 days.  If there is more than one microphone on
		/// 	  the device, the primary one is used.
		///
		/// 	</summary>
		Default = 0x64666c74,
		/// <summary>
		///  Used when you want to perform voice chats over a network connection. The audio stack is configured for voice recording, the default system microphone is used and sets the <see cref="AudioSessionProperty.OverrideCategoryEnableBluetoothInput" /> property to true.
		/// </summary>
		VoiceChat = 0x76636374,
		/// <summary>Configures the audio for video recording, and uses the microphone closer to the camera as its input.</summary>
		VideoRecording = 0x76726364,
		/// <summary>Used when you want to measure the audio, so no gains are applied to the data. This is used when setting the category to <see cref="AudioSessionCategory.PlayAndRecord" /> or <see cref="AudioSessionCategory.RecordAudio" /> values.</summary>
		Measurement = 0x6d736d74,   // 'msmt'
		/// <summary>Set by GameKit, users should not set this directly.  Use VoiceChat instead. </summary>
		GameChat = 0x676d6374,  // 'gmct'
	}

	/// <summary>Flags passed to AudioSession's SetActive method.</summary>
	[Deprecated (PlatformName.iOS, 6, 0)]
	[Deprecated (PlatformName.TvOS, 9, 0)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1)]
	public enum AudioSessionActiveFlags : uint // UInt32 in AudioSessionSetActiveWithFlags
	{
		/// <summary>If this value is set, the operating system might notify and resume background applications that were playing audio back.</summary>
		NotifyOthersOnDeactivation = (1 << 0),
	}

	/// <summary>The available audio input sources on the device.</summary>
	public enum AudioSessionInputRouteKind { // UInt32 AudioSessionPropertyID
		/// <summary>No input device.</summary>
		None,
		/// <summary>Line input</summary>
		LineIn,
		/// <summary>The built-in microphone (this device is not available on iPod touch devices for example).</summary>
		BuiltInMic,
		/// <summary>Headset based microphone</summary>
		HeadsetMic,
		/// <summary>Bluetooth based microphone</summary>
		BluetoothHFP,
		/// <summary>Microphone connected through USB (connected either through the Lightning or 30-pin ports).</summary>
		USBAudio,
	}

	/// <summary>An enumeration whose values specify different kinds of output routes. </summary>
	public enum AudioSessionOutputRouteKind { // UInt32           (set only) in AudioSession.h
		/// <summary>No output route.</summary>
		None,
		/// <summary>A line-level output.</summary>
		LineOut,
		/// <summary>Headphones or the headphone output of a headset.</summary>
		Headphones,
		/// <summary>Output to a Bluetooth Hands-Free Profile device.</summary>
		BluetoothHFP,
		/// <summary>Output to a Bluetooth Advanced Audio Distribution Profile device.</summary>
		BluetoothA2DP,
		/// <summary>The device's built-in earpiece.</summary>
		BuiltInReceiver,
		/// <summary>The device's built-in loudspeaker.</summary>
		BuiltInSpeaker,
		/// <summary>Output to a USB audio device.</summary>
		USBAudio,
		/// <summary>Output over HDMI.</summary>
		HDMI,
		/// <summary>Output to a remote AirPlay device.</summary>
		AirPlay,
	}
}
