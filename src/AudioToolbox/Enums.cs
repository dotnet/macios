
#nullable enable

namespace AudioToolbox {
	/// <summary>Identifies music device audio unit selectors.</summary>
	[MacCatalyst (13, 1)]
	public enum MusicDeviceSelector : uint {
		/// <summary>The start of the selector range reserved for music devices.</summary>
		Range = 0x0100,
		/// <summary>Sends a MIDI channel message to a music device.</summary>
		MidiEvent = 0x0101,
		/// <summary>Sends a MIDI system-exclusive message to a music device.</summary>
		SysEx = 0x0102,
		/// <summary>Prepares an instrument for playback.</summary>
		PrepareInstrument = 0x0103,
		/// <summary>Releases an instrument's resources.</summary>
		ReleaseInstrument = 0x0104,
		/// <summary>Starts a note and returns its instance identifier.</summary>
		StartNote = 0x0105,
		/// <summary>Stops a note using its instance identifier.</summary>
		StopNote = 0x0106,
		/// <summary>Sends a MIDI event list to a music device.</summary>
		MidiEventList = 0x0107,
	}

	/// <summary>Enumerates the flags of an audio setting.</summary>
	[MacCatalyst (13, 1)]
	[Flags]
	public enum AudioSettingsFlags : uint {
		/// <summary>The parameter is meant for expert users.</summary>
		ExpertParameter = (1u << 0),
		/// <summary>The parameter shouldn't be shown to the user.</summary>
		InvisibleParameter = (1u << 1),
		/// <summary>The parameter controls other parameters.</summary>
		MetaParameter = (1u << 2),
		/// <summary>The parameter is meant to be shown in the user interface.</summary>
		UserInterfaceParameter = (1u << 3),
	}

	/// <summary>Enumerates the output types of a spatial mixer audio unit.</summary>
	[TV (14, 0)]
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	public enum AUSpatialMixerOutputType : uint {
		/// <summary>Render for headphones.</summary>
		Headphones = 1,
		/// <summary>Render for the device's built-in speakers.</summary>
		BuiltInSpeakers = 2,
		/// <summary>Render for external speakers.</summary>
		ExternalSpeakers = 3,
	}

	/// <summary>Enumerates how a point source is rendered when it's inside the listener's head.</summary>
	[TV (14, 0)]
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	public enum AUSpatialMixerPointSourceInHeadMode : uint {
		/// <summary>The source is rendered as a single mono signal.</summary>
		Mono = 0,
		/// <summary>The source bypasses spatialization and is rendered as is.</summary>
		Bypass = 1,
	}

	/// <summary>Enumerates how a spatial mixer audio unit renders an audio source.</summary>
	[TV (14, 0)]
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	public enum AUSpatialMixerSourceMode : uint {
		/// <summary>Spatialize the source if it's mono, otherwise leave it as is.</summary>
		SpatializeIfMono = 0,
		/// <summary>Don't spatialize the source; mix it as is.</summary>
		Bypass = 1,
		/// <summary>Treat the source as a single point in space.</summary>
		PointSource = 2,
		/// <summary>Treat the source as an ambient bed that's fixed relative to the listener's environment.</summary>
		AmbienceBed = 3,
	}

	/// <summary>Enumerates whether a spatial mixer audio unit uses a personalized head-related transfer function (HRTF).</summary>
	[TV (16, 0)]
	[iOS (16, 0)]
	[MacCatalyst (16, 0)]
	public enum AUSpatialMixerPersonalizedHrtfMode : uint {
		/// <summary>Don't use a personalized HRTF.</summary>
		[iOS (18, 0), TV (18, 0), MacCatalyst (18, 0)]
		Off = 0,
		/// <summary>Use a personalized HRTF.</summary>
		[iOS (18, 0), TV (18, 0), MacCatalyst (18, 0)]
		On = 1,
		/// <summary>Use a personalized HRTF if it's available.</summary>
		[iOS (18, 0), TV (18, 0), MacCatalyst (18, 0)]
		Auto = 2,
	}

	/// <summary>Enumerates how much other audio is reduced while a voice processing audio unit is active.</summary>
	[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
	public enum AUVoiceIOOtherAudioDuckingLevel : uint {
		/// <summary>Use the system's default ducking level.</summary>
		Default = 0,
		/// <summary>Apply the minimum amount of ducking.</summary>
		Min = 10,
		/// <summary>Apply a moderate amount of ducking.</summary>
		Mid = 20,
		/// <summary>Apply the maximum amount of ducking.</summary>
		Max = 30,
	}

	/// <summary>This enum specifies properties for <see cref="AudioUnitSubType.AUAudioMix" /> audio units.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), NoTV]
	public enum AUAudioMixProperty {
		/// <summary>Remix the data from the file asset, using an <see cref="NSData" />.</summary>
		SpatialAudioMixMetadata = 5000,
		/// <summary>If spatialization is enabled or not. Specified with a <see langword="uint" />, which is either 0 (false) or 1 (true).</summary>
		EnableSpatialization = 5001,
	}

	/// <summary>This enum specifies parameters for <see cref="AudioUnitSubType.AUAudioMix" /> audio units.</summary>
	public enum AUAudioMixParameter {
		/// <summary>Get or set the style of the audio mixing, using a value of the <see cref="AUAudioMixRenderingStyle" /> enum.</summary>
		[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), NoTV]
		Style = 0,
		/// <summary>The remix amount, which is a <see langword="float" />, with valid values ranging from 0.0f to 1.0f. The default value is 0.5f.</summary>
		[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), NoTV]
		RemixAmount = 1,
	}

	/// <summary>This enum provides the possible values for the <see cref="AUAudioMixParameter.Style" /> parameter.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), NoTV]
	public enum AUAudioMixRenderingStyle : uint {
		/// <summary>Render with a cinematic style. This is the default value.</summary>
		Cinematic = 0,
		/// <summary>Render with a studio style.</summary>
		Studio = 1,
		/// <summary>Render with an in-frame style.</summary>
		InFrame = 2,
		/// <summary>Render the background only with a cinematic style.</summary>
		CinematicBackgroundStem = 3,
		/// <summary>Render the foreground only with a cinematic style.</summary>
		CinematicForegroundStem = 4,
		/// <summary>Render the foreground only with a stydio style.</summary>
		StudioForegroundStem = 5,
		/// <summary>Render the foreground only with an in-frame style.</summary>
		InFrameForegroundStem = 6,
		/// <summary>Render with a standard style.</summary>
		Standard = 7,
		/// <summary>Render the background only with a studio style.</summary>
		StudioBackgroundStem = 8,
		/// <summary>Render the background only with an in-frame style.</summary>
		InFrameBackgroundStem = 9,
	}

	/// <summary>Enumerates the properties of an audio codec.</summary>
	public enum AudioCodecPropertyId : uint {
		/// <summary>The size of the input buffer, in bytes.</summary>
		InputBufferSize = 0x74627566, // 'tbuf'
		/// <summary>The number of frames in a packet.</summary>
		PacketFrameSize = 0x70616b66, // 'pakf'
		/// <summary>Whether the size of packets can vary.</summary>
		HasVariablePacketByteSizes = 0x76706b3f, // 'vpk?'
		/// <summary>Whether packets depend on previous packets.</summary>
		EmploysDependentPackets = 0x64706b3f, // 'dpk?'
		/// <summary>The maximum size of a packet, in bytes.</summary>
		MaximumPacketByteSize = 0x70616b62, // 'pakb'
		/// <summary>The size limit of packets for variable bit rate (VBR) encoding.</summary>
		PacketSizeLimitForVbr = 0x70616b6c, // 'pakl'
		/// <summary>The current input format.</summary>
		CurrentInputFormat = 0x69666d74, // 'ifmt'
		/// <summary>The current output format.</summary>
		CurrentOutputFormat = 0x6f666d74, // 'ofmt'
		/// <summary>The magic cookie, which contains the codec's configuration data.</summary>
		MagicCookie = 0x6b756b69, // 'kuki'
		/// <summary>The amount of the input buffer that is in use, in bytes.</summary>
		UsedInputBufferSize = 0x75627566, // 'ubuf'
		/// <summary>Whether the codec is initialized.</summary>
		IsInitialized = 0x696e6974, // 'init'
		/// <summary>The current target bit rate.</summary>
		CurrentTargetBitRate = 0x62726174, // 'brat'
		/// <summary>The current input sample rate.</summary>
		CurrentInputSampleRate = 0x63697372, // 'cisr'
		/// <summary>The current output sample rate.</summary>
		CurrentOutputSampleRate = 0x636f7372, // 'cosr'
		/// <summary>The quality setting.</summary>
		QualitySetting = 0x73726371, // 'srcq'
		/// <summary>The range of bit rates that can be used with the current settings.</summary>
		ApplicableBitRateRange = 0x62727461, // 'brta'
		/// <summary>The range of bit rates that is recommended for the current settings.</summary>
		RecommendedBitRateRange = 0x62727472, // 'brtr'
		/// <summary>The input sample rates that can be used with the current settings.</summary>
		ApplicableInputSampleRates = 0x69737261, // 'isra'
		/// <summary>The output sample rates that can be used with the current settings.</summary>
		ApplicableOutputSampleRates = 0x6f737261, // 'osra'
		/// <summary>The number of zeros appended to the end of the last input packet to complete its encoding.</summary>
		PaddedZeros = 0x70616430, // 'pad0'
		/// <summary>The method used to prime the codec.</summary>
		PrimeMethod = 0x70726d6d, // 'prmm'
		/// <summary>Information about the priming of the codec.</summary>
		PrimeInfo = 0x7072696d, // 'prim'
		/// <summary>The current input channel layout.</summary>
		CurrentInputChannelLayout = 0x69636c20, // 'icl '
		/// <summary>The current output channel layout.</summary>
		CurrentOutputChannelLayout = 0x6f636c20, // 'ocl '
		/// <summary>The codec's settings, as a dictionary.</summary>
		Settings = 0x61637320, // 'acs '
		/// <summary>The list of formats the codec supports.</summary>
		FormatList = 0x6163666c, // 'acfl'
		/// <summary>The bit rate control mode.</summary>
		BitRateControlMode = 0x61636266, // 'acbf'
		/// <summary>The sound quality to use for variable bit rate (VBR) encoding.</summary>
		SoundQualityForVbr = 0x76627271, // 'vbrq'
		/// <summary>The bit rate to use for variable bit rate (VBR) encoding.</summary>
		BitRateForVbr = 0x76627262, // 'vbrb'
		/// <summary>The delay mode of the codec.</summary>
		DelayMode = 0x646d6f64, // 'dmod'
		/// <summary>Adjusts the local quality of the encoded audio.</summary>
		AdjustLocalQuality = 0x5e71616c, // '^qal'
		/// <summary>The dynamic range control mode.</summary>
		DynamicRangeControlMode = 0x6d647263, // 'mdrc'
		/// <summary>Adjusts the compression profile.</summary>
		AdjustCompressionProfile = 0x5e70726f, // '^pro'
		/// <summary>The constant used to calculate the program target level.</summary>
		ProgramTargetLevelConstant = 0x70746c63, // 'ptlc'
		/// <summary>Adjusts the constant used to calculate the program target level.</summary>
		AdjustTargetLevelConstant = 0x5e746c63, // '^tlc'
		/// <summary>The program target level.</summary>
		ProgramTargetLevel = 0x7070746c, // 'pptl'
		/// <summary>Adjusts the program target level.</summary>
		AdjustTargetLevel = 0x5e70746c, // '^ptl'
		/// <summary>The dynamic range control configuration.</summary>
		[iOS (26, 0), TV (26, 0), Mac (26, 0), MacCatalyst (26, 0)]
		DynamicRangeControlConfiguration = 0x63647263, // 'cdrc'
		/// <summary>The content source of the audio.</summary>
		[iOS (26, 0), TV (26, 0), Mac (26, 0), MacCatalyst (26, 0)]
		ContentSource = 0x63737263, // 'csrc'
		/// <summary>The frequency of audio synchronization packets (ASP).</summary>
		[iOS (26, 0), TV (26, 0), Mac (26, 0), MacCatalyst (26, 0)]
		AspFrequency = 0x61737066, // 'aspf'
	}

	/// <summary>Specifies the dynamic range compression configuration for encoded audio.</summary>
	[iOS (26, 0), TV (26, 0), Mac (26, 0), MacCatalyst (26, 0)]
	public enum AudioCodecDynamicRangeControlConfiguration : uint {
		/// <summary>Disable dynamic range compression.</summary>
		None = 0,
		/// <summary>Apply dynamic range compression for music.</summary>
		Music = 1,
		/// <summary>Apply dynamic range compression for speech.</summary>
		Speech = 2,
		/// <summary>Apply dynamic range compression for movie soundtracks.</summary>
		Movie = 3,
		/// <summary>Apply dynamic range compression for audio capture (live encoding).</summary>
		Capture = 4,
	}

	/// <summary>Identifies the type and origin of audio content reported to a codec.</summary>
	[iOS (26, 0), TV (26, 0), Mac (26, 0), MacCatalyst (26, 0)]
	public enum AudioCodecContentSource : int {
		/// <summary>The content source is unspecified.</summary>
		Unspecified = -1,
		/// <summary>A reserved content source index.</summary>
		Reserved = 0,
		/// <summary>Traditional audio captured by an Apple device.</summary>
		AppleCaptureTraditional = 1,
		/// <summary>Spatial audio captured by an Apple device.</summary>
		AppleCaptureSpatial = 2,
		/// <summary>A spatial capture format reserved for Apple use.</summary>
		AppleCaptureSpatialEnhanced = 3,
		/// <summary>Traditional Apple music or music video content, such as stereo or multichannel audio.</summary>
		AppleMusicTraditional = 4,
		/// <summary>Spatial Apple music or music video content.</summary>
		AppleMusicSpatial = 5,
		/// <summary>Traditional Apple professional audio-visual content encoded offline, such as stereo or multichannel audio.</summary>
		AppleAVTraditionalOffline = 6,
		/// <summary>Spatial Apple professional audio-visual content encoded offline.</summary>
		AppleAVSpatialOffline = 7,
		/// <summary>Traditional Apple professional live audio-visual content, such as stereo or multichannel audio.</summary>
		AppleAVTraditionalLive = 8,
		/// <summary>Spatial Apple professional live audio-visual content.</summary>
		AppleAVSpatialLive = 9,
		/// <summary>Apple passthrough content; use only when source information is unavailable.</summary>
		ApplePassthrough = 10,

		/// <summary>Traditional audio captured by a device.</summary>
		CaptureTraditional = 33,
		/// <summary>Spatial audio captured by a device.</summary>
		CaptureSpatial = 34,
		/// <summary>A spatial capture format reserved for future use.</summary>
		CaptureSpatialEnhanced = 35,
		/// <summary>Traditional music or music video content, such as stereo or multichannel audio.</summary>
		MusicTraditional = 36,
		/// <summary>Spatial music or music video content.</summary>
		MusicSpatial = 37,
		/// <summary>Traditional professional audio-visual content encoded offline, such as stereo or multichannel audio.</summary>
		AVTraditionalOffline = 38,
		/// <summary>Spatial professional audio-visual content encoded offline.</summary>
		AVSpatialOffline = 39,
		/// <summary>Traditional professional live audio-visual content, such as stereo or multichannel audio.</summary>
		AVTraditionalLive = 40,
		/// <summary>Spatial professional live audio-visual content.</summary>
		AVSpatialLive = 41,
		/// <summary>Passthrough content; use only when source information is unavailable.</summary>
		Passthrough = 42,
	}
}
