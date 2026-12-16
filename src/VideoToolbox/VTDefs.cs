//
// VideoToolbox core enumerations
//
// Authors: 
// 		Miguel de Icaza (miguel@xamarin.com)
//		Alex Soto (alex.soto@xamarin.com)
//
// Copyright 2014 Xamarin Inc
//

namespace VideoToolbox {

	// untyped enum -> VTErrors.h
	/// <summary>Possible VideoToolbox API errors.</summary>
	public enum VTStatus {
		/// <summary>No error.</summary>
		Ok,
		/// <summary>The property isn't supported.</summary>
		PropertyNotSupported = -12900,
		/// <summary>The property is read-only.</summary>
		PropertyReadOnly = -12901,
		/// <summary>A parameter is invalid.</summary>
		Parameter = -12902,
		/// <summary>The session is invalid, for example because it was invalidated.</summary>
		InvalidSession = -12903,
		/// <summary>A memory allocation failed.</summary>
		AllocationFailed = -12904,
		/// <summary>The pixel transfer isn't supported.</summary>
		PixelTransferNotSupported = -12905,
		/// <summary>A suitable video decoder couldn't be found.</summary>
		CouldNotFindVideoDecoder = -12906,
		/// <summary>The video decoder or encoder instance couldn't be created.</summary>
		CouldNotCreateInstance = -12907,
		/// <summary>A suitable video encoder couldn't be found.</summary>
		CouldNotFindVideoEncoder = -12908,
		/// <summary>The video decoder received bad data.</summary>
		VideoDecoderBadData = -12909,
		/// <summary>The video decoder doesn't support the data format.</summary>
		VideoDecoderUnsupportedDataFormat = -12910,
		/// <summary>The video decoder malfunctioned.</summary>
		VideoDecoderMalfunction = -12911,
		/// <summary>The video encoder malfunctioned.</summary>
		VideoEncoderMalfunction = -12912,
		/// <summary>The video decoder isn't available right now.</summary>
		VideoDecoderNotAvailableNow = -12913,
		/// <summary>Pixel rotation isn't supported. Use <see cref="PixelRotationNotSupported" /> instead.</summary>
		[Obsolete ("Use PixelRotationNotSupported enum value instead.")]
		ImageRotationNotSupported = -12914,
		/// <summary>Pixel rotation isn't supported.</summary>
		PixelRotationNotSupported = -12914,
		/// <summary>The video encoder isn't available right now.</summary>
		VideoEncoderNotAvailableNow = -12915,
		/// <summary>Changing the format description isn't supported.</summary>
		FormatDescriptionChangeNotSupported = -12916,
		/// <summary>The source doesn't have enough color data.</summary>
		InsufficientSourceColorData = -12917,
		/// <summary>The color correction data couldn't be created.</summary>
		CouldNotCreateColorCorrectionData = -12918,
		/// <summary>The ColorSync transform conversion failed.</summary>
		ColorSyncTransformConvertFailed = -12919,
		/// <summary>The video decoder isn't authorized to decode the content.</summary>
		VideoDecoderAuthorization = -12210,
		/// <summary>The video encoder isn't authorized to encode the content.</summary>
		VideoEncoderAuthorization = -12211,
		/// <summary>The pixel transfer for color correction failed.</summary>
		ColorCorrectionPixelTransferFailed = -12212,
#if XAMCORE_5_0
		/// <summary>The multipass storage identifier does not match the expected identifier.</summary>
		MultiPassStorageIdentifierMismatch = -12213,
#else
		/// <summary>The legacy value for a multipass storage identifier mismatch. Use <see cref="MultiPassStorageIdentifierMismatch2" /> for the correct native value.</summary>
		[Obsolete ("This value is incorrect. Use 'MultiPassStorageIdentifierMismatch2' instead.")]
		MultiPassStorageIdentifierMismatch = -12913,
		/// <summary>The multipass storage identifier does not match the expected identifier.</summary>
		MultiPassStorageIdentifierMismatch2 = -12213,
#endif
		/// <summary>The multi-pass storage is invalid.</summary>
		MultiPassStorageInvalid = -12214,
		/// <summary>The frame silo received a frame with an invalid timestamp.</summary>
		FrameSiloInvalidTimeStamp = -12215,
		/// <summary>The time range for the frame silo is invalid.</summary>
		FrameSiloInvalidTimeRange = -12216,
		/// <summary>A suitable temporal filter couldn't be found.</summary>
		CouldNotFindTemporalFilter = -12217,
		/// <summary>The pixel transfer isn't permitted.</summary>
		PixelTransferNotPermitted = -12218,
		/// <summary>The image rotation for color correction failed.</summary>
		ColorCorrectionImageRotationFailed = -12219,
		/// <summary>The video decoder was removed.</summary>
		VideoDecoderRemoved = -17690,
		/// <summary>The session malfunctioned.</summary>
		SessionMalfunction = -17691,
		/// <summary>The video decoder requires Rosetta to run.</summary>
		[MacCatalyst (13, 1)]
		DecoderNeedsRosetta = -17692,
		/// <summary>The video encoder requires Rosetta to run.</summary>
		[MacCatalyst (13, 1)]
		EncoderNeedsRosetta = -17693,
		/// <summary>The video decoder is missing a reference frame needed to decode the frame.</summary>
		[iOS (15, 0), MacCatalyst (15, 0), TV (15, 0)]
		VideoDecoderReferenceMissing = -17694,
		/// <summary>The video decoder couldn't send a message to the output callback.</summary>
		[iOS (15, 0), MacCatalyst (15, 0), TV (15, 0)]
		VideoDecoderCallbackMessaging = -17695,
		/// <summary>The video decoder failed with an unknown error.</summary>
		[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
		VideoDecoderUnknownErr = -17696,
		/// <summary>The video decoder or encoder extension is disabled.</summary>
		ExtensionDisabledErr = -17697,
		/// <summary>The video layer identifiers for the MV-HEVC (multiview HEVC) video encoder don't match.</summary>
		VideoEncoderMVHEVCVideoLayerIDsMismatchErr = -17698,
		/// <summary>The tagged buffer group couldn't be output.</summary>
		CouldNotOutputTaggedBufferGroupErr = -17699,
		/// <summary>A suitable video decoder or encoder extension couldn't be found.</summary>
		CouldNotFindExtensionErr = -19510,
		/// <summary>A video decoder or encoder extension conflicts with another extension.</summary>
		ExtensionConflictErr = -19511,
		/// <summary>The video encoder requires the auto white balance to be locked, but it isn't.</summary>
		VideoEncoderAutoWhiteBalanceNotLockedErr = -19512,
	}

	// uint32_t -> VTErrors.h
	/// <summary>Flags to control the decoder in a decompression session.</summary>
	[Flags]
	public enum VTDecodeFrameFlags : uint {
		/// <summary>No flags.</summary>
		None = 0,
		/// <summary>Allow the video decoder to decode frames asynchronously.</summary>
		EnableAsynchronousDecompression = 1 << 0,
		/// <summary>A hint that no image buffer should be emitted for this frame.</summary>
		DoNotOutputFrame = 1 << 1,
		/// <summary>A hint that the video decoder can use a low-power mode that can't decode faster than real time.</summary>
		OneTimeRealTimePlayback = 1 << 2,
		/// <summary>Allow the video decoder to delay frames indefinitely, until delayed frames are flushed or the session is invalidated. If this flag isn't set, the video decoder must emit every frame once it's decoded.</summary>
		EnableTemporalProcessing = 1 << 3,
	}

	// UInt32 -> VTErrors.h
	/// <summary>Flags for status reporting in decoding sessions.</summary>
	[Flags]
	public enum VTDecodeInfoFlags : uint {
		/// <summary>No flags.</summary>
		None = 0,
		/// <summary>The frame was decoded asynchronously.</summary>
		Asynchronous = 1 << 0,
		/// <summary>The frame was dropped.</summary>
		FrameDropped = 1 << 1,
		/// <summary>The image buffer can safely be modified.</summary>
		ImageBufferModifiable = 1 << 2,
		/// <summary>A leading frame after a sync frame was dropped because it couldn't be decoded, for example after a seek. When this flag is set, <see cref="FrameDropped" /> is set too.</summary>
		SkippedLeadingFrameDropped = 1 << 3,
		/// <summary>The frame was decoded successfully, but the decoded content wasn't provided to the output callback. The image buffer may be null or contain only black pixels.</summary>
		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		FrameInterrupted = 1 << 4,
	}

	// UInt32 -> VTErrors.h
	/// <summary>Encoding status flags.</summary>
	[Flags]
	public enum VTEncodeInfoFlags : uint {
		/// <summary>The frame was encoded asynchronously.</summary>
		Asynchronous = 1 << 0,
		/// <summary>The frame was dropped.</summary>
		FrameDropped = 1 << 1,
	}

	// uint32_t -> VTCompressionSession.h
	/// <summary>Specifies options for controlling an encoder in multipass compression sessions.</summary>
	[Flags]
	public enum VTCompressionSessionOptionFlags : uint {
		/// <summary>Begins the final pass of a multipass compression session.</summary>
		BeginFinalPass = 1 << 0,
	}

	// Strongly Typed VTProfileLevelKey
	/// <summary>Strongly typed set of options used by <see cref="VideoToolbox.VTCompressionProperties.ProfileLevel" />.</summary>
	public enum VTProfileLevel {
		/// <summary>The protocol, profile, and level have not been set.</summary>
		Unset,
		/// <summary>The H.264 compression format, baseline profile, level 1.3.</summary>
		H264Baseline13,
		/// <summary>The H.264 compression format, baseline profile, level 3.0.</summary>
		H264Baseline30,
		/// <summary>The H.264 compression format, baseline profile, level 3.1.</summary>
		H264Baseline31,
		/// <summary>The H.264 compression format, baseline profile, level 3.2.</summary>
		H264Baseline32,
		/// <summary>The H.264 compression format, baseline profile, level 4.0.</summary>
		H264Baseline40,
		/// <summary>The H.264 compression format, baseline profile, level 4.1.</summary>
		H264Baseline41,
		/// <summary>The H.264 compression format, baseline profile, level 4.2.</summary>
		H264Baseline42,
		/// <summary>The H.264 compression format, baseline profile, level 5.0.</summary>
		H264Baseline50,
		/// <summary>The H.264 compression format, baseline profile, level 5.1.</summary>
		H264Baseline51,
		/// <summary>The H.264 compression format, baseline profile, level 5.2.</summary>
		H264Baseline52,
		/// <summary>The H.264 compression format, baseline profile. Determine the level automatically.</summary>
		H264BaselineAutoLevel,
		/// <summary>The H.264 compression format, main profile, level 3.0.</summary>
		H264Main30,
		/// <summary>The H.264 compression format, main profile, level 3.1.</summary>
		H264Main31,
		/// <summary>The H.264 compression format, main profile, level 3.2.</summary>
		H264Main32,
		/// <summary>The H.264 compression format, main profile, level 4.0.</summary>
		H264Main40,
		/// <summary>The H.264 compression format, main profile, level 4.1.</summary>
		H264Main41,
		/// <summary>The H.264 compression format, main profile, level 4.2.</summary>
		H264Main42,
		/// <summary>The H.264 compression format, main profile, level 5.0.</summary>
		H264Main50,
		/// <summary>The H.264 compression format, main profile, level 5.1.</summary>
		H264Main51,
		/// <summary>The H.264 compression format, main profile, level 5.2.</summary>
		H264Main52,
		/// <summary>The H.264 compression format, main profile. Determine the level automatically.</summary>
		H264MainAutoLevel,
		/// <summary>The H.264 compression format, extended profile, level 5.0.</summary>
		H264Extended50,
		/// <summary>The H.264 compression format, extended profile. Determine the level automatically.</summary>
		H264ExtendedAutoLevel,
		/// <summary>The H.264 compression format, high profile, level 3.0.</summary>
		H264High30,
		/// <summary>The H.264 compression format, high profile, level 3.1.</summary>
		H264High31,
		/// <summary>The H.264 compression format, high profile, level 3.2.</summary>
		H264High32,
		/// <summary>The H.264 compression format, high profile, level 4.0.</summary>
		H264High40,
		/// <summary>The H.264 compression format, high profile, level 4.1.</summary>
		H264High41,
		/// <summary>The H.264 compression format, high profile, level 4.2.</summary>
		H264High42,
		/// <summary>The H.264 compression format, high profile, level 5.0.</summary>
		H264High50,
		/// <summary>The H.264 compression format, high profile, level 5.1.</summary>
		H264High51,
		/// <summary>The H.264 compression format, high profile, level 5.2.</summary>
		H264High52,
		/// <summary>The H.264 compression format, high profile. Determine the level automatically.</summary>
		H264HighAutoLevel,
		/// <summary>The MPEG-4 simple profile, level 0.</summary>
		MP4VSimpleL0,
		/// <summary>The MPEG-4 simple profile, level 1.</summary>
		MP4VSimpleL1,
		/// <summary>The MPEG-4 simple profile, level 2.</summary>
		MP4VSimpleL2,
		/// <summary>The MPEG-4 simple profile, level 3.</summary>
		MP4VSimpleL3,
		/// <summary>The MPEG-4 main profile, level 2.</summary>
		MP4VMainL2,
		/// <summary>The MPEG-4 main profile, level 3.</summary>
		MP4VMainL3,
		/// <summary>The MPEG-4 main profile, level 4.</summary>
		MP4VMainL4,
		/// <summary>The MPEG-4 advanced simple profile, level 0.</summary>
		MP4VAdvancedSimpleL0,
		/// <summary>The MPEG-4 advanced simple profile, level 1.</summary>
		MP4VAdvancedSimpleL1,
		/// <summary>The MPEG-4 advanced simple profile, level 2.</summary>
		MP4VAdvancedSimpleL2,
		/// <summary>The MPEG-4 advanced simple profile, level 3.</summary>
		MP4VAdvancedSimpleL3,
		/// <summary>The MPEG-4 advanced simple profile, level 4.</summary>
		MP4VAdvancedSimpleL4,
		/// <summary>The H.263 compression format, profile 0, level 1.0.</summary>
		H263Profile0Level10,
		/// <summary>The H.263 compression format, profile 0, level 4.5.</summary>
		H263Profile0Level45,
		/// <summary>The H.263 compression format, profile 3, level 4.5.</summary>
		H263Profile3Level45,
		/// <summary>The HEVC compression format, main profile. Determine the level automatically.</summary>
		[MacCatalyst (13, 1)]
		HevcMainAutoLevel,
		/// <summary>The HEVC compression format, main 10 profile. Determine the level automatically.</summary>
		[MacCatalyst (13, 1)]
		HevcMain10AutoLevel,
	}

	// Strongly Typed VTH264EntropyModeKeys
	/// <summary>Strongly typed set of options used by <see cref="VideoToolbox.VTCompressionProperties.H264EntropyMode" />.</summary>
	public enum VTH264EntropyMode {
		/// <summary>The entropy mode isn't set.</summary>
		Unset,
		/// <summary>Context-adaptive variable-length coding (CAVLC).</summary>
		Cavlc,
		/// <summary>Context-adaptive binary arithmetic coding (CABAC).</summary>
		Cabac,
	}

	// Strongly Typed kVTCompressionPropertyKey_FieldCount
	/// <summary>Frame encoding options.</summary>
	public enum VTFieldCount {
		/// <summary>Progressive frames, with a single field per frame.</summary>
		Progressive = 1,
		/// <summary>Interlaced frames, with two fields per frame.</summary>
		Interlaced = 2,
	}

	// Strongly Typed kVTCompressionPropertyKey_FieldDetail
	/// <summary>Field ordering options.</summary>
	public enum VTFieldDetail {
		/// <summary>The field ordering isn't set.</summary>
		Unset,
		/// <summary>The fields are stored separately, and the top field is displayed first.</summary>
		TemporalTopFirst,
		/// <summary>The fields are stored separately, and the bottom field is displayed first.</summary>
		TemporalBottomFirst,
		/// <summary>The fields are interleaved, and the field that contains the first line is displayed first.</summary>
		SpatialFirstLineEarly,
		/// <summary>The fields are interleaved, and the field that contains the first line is displayed last.</summary>
		SpatialFirstLineLate,
	}

	// Strongly Typed kVTCompressionPropertyKey_ColorPrimaries
	/// <summary>Represents color primaries in compressed sample buffers</summary>
	public enum VTColorPrimaries {
		/// <summary>The color primaries aren't set.</summary>
		Unset,
		/// <summary>The ITU-R BT.709-2 color primaries.</summary>
		ItuR7092,
		/// <summary>The EBU Tech. 3213 color primaries.</summary>
		Ebu3213,
		/// <summary>The SMPTE C color primaries.</summary>
		SmpteC,
		/// <summary>The P22 phosphor color primaries.</summary>
		P22,
	}

	// Strongly Typed kVTCompressionPropertyKey_TransferFunction
	/// <summary>Strongly typed set of options used by <see cref="VideoToolbox.VTCompressionProperties.TransferFunction" />.</summary>
	public enum VTTransferFunction {
		/// <summary>The transfer function isn't set.</summary>
		Unset,
		/// <summary>The ITU-R BT.709-2 transfer function.</summary>
		ItuR7092,
		/// <summary>The SMPTE 240M-1995 transfer function.</summary>
		Smpte240M1955,
		/// <summary>A transfer function described by a gamma value.</summary>
		UseGamma,
	}

	// Strongly Typed kVTCompressionPropertyKey_YCbCrMatrix
	/// <summary>Colorimetry for compressed content.</summary>
	public enum VTYCbCrMatrix {
		/// <summary>The YCbCr matrix isn't set.</summary>
		Unset,
		/// <summary>The ITU-R BT.709-2 YCbCr matrix.</summary>
		ItuR7092,
		/// <summary>The ITU-R BT.601-4 YCbCr matrix.</summary>
		ItuR6014,
		/// <summary>The SMPTE 240M-1995 YCbCr matrix.</summary>
		Smpte240M1955,
	}

	// Strongly Typed kVTDecompressionPropertyKey_FieldMode
	/// <summary>Decoder field mode options.</summary>
	public enum VTFieldMode {
		/// <summary>The field mode isn't set.</summary>
		Unset,
		/// <summary>Output both fields.</summary>
		BothFields,
		/// <summary>Output only the top field.</summary>
		TopFieldOnly,
		/// <summary>Output only the bottom field.</summary>
		BottomFieldOnly,
		/// <summary>Output a single field, either the top or the bottom one, whichever is most appropriate.</summary>
		SingleField,
		/// <summary>Deinterlace the fields, using the mode specified by <see cref="VTDeinterlaceMode" />.</summary>
		DeinterlaceFields,
	}

	// Strongly Typed kVTDecompressionPropertyKey_DeinterlaceMode
	/// <summary>Deinterlacing techniques.</summary>
	public enum VTDeinterlaceMode {
		/// <summary>The deinterlace mode isn't set.</summary>
		Unset,
		/// <summary>Apply a vertical filter to each interlaced frame. This is the default mode.</summary>
		VerticalFilter,
		/// <summary>Apply a filter that uses multiple frames, which gives better results at the cost of a pipeline delay. This mode requires <see cref="VTDecodeFrameFlags.EnableTemporalProcessing" />; otherwise a non-temporal mode is used.</summary>
		Temporal,
	}

	// Strongly Typed kVTDecompressionPropertyKey_OnlyTheseFrames
	/// <summary>Strongly typed set of options used by <see cref="VideoToolbox.VTDecompressionProperties.OnlyTheseFrames" />.</summary>
	public enum VTOnlyTheseFrames {
		/// <summary>The frame filter isn't set.</summary>
		Unset,
		/// <summary>Deliver all frames.</summary>
		AllFrames,
		/// <summary>Deliver only frames that can't be dropped.</summary>
		NonDroppableFrames,
		/// <summary>Deliver only I-frames.</summary>
		IFrames,
		/// <summary>Deliver only key frames.</summary>
		KeyFrames,
	}

	// Strongly Typed kVTPropertyTypeKey
	/// <summary>Strongly typed set of options.</summary>
	public enum VTPropertyType {
		/// <summary>The property type isn't set.</summary>
		Unset,
		/// <summary>The property value is one of a list of strings.</summary>
		Enumeration,
		/// <summary>The property value is a Boolean.</summary>
		Boolean,
		/// <summary>The property value is a number.</summary>
		Number,
	}

	// Strongly Typed kVTPropertyReadWriteStatusKey
	/// <summary>Strongly typed set of options used by <see cref="VideoToolbox.VTPropertyOptions.ReadWriteStatus" />.</summary>
	public enum VTReadWriteStatus {
		/// <summary>The read-write status isn't set.</summary>
		Unset,
		/// <summary>The property is read-only.</summary>
		ReadOnly,
		/// <summary>The property can be read and written.</summary>
		ReadWrite,
	}

	public struct VTDataRateLimit {
		public uint NumberOfBytes { get; set; }
		public double Seconds { get; set; }

		public VTDataRateLimit (uint numberOfBytes, double seconds) : this ()
		{
			NumberOfBytes = numberOfBytes;
			Seconds = seconds;
		}
	}

	/// <summary>Image scaling options.</summary>
	[MacCatalyst (13, 1)]
	public enum VTScalingMode {
		/// <summary>The scaling mode isn't set.</summary>
		Unset,
		/// <summary>Stretch the full source image to the full destination image.</summary>
		Normal,
		/// <summary>Scale the clean aperture of the source image to the clean aperture of the destination image.</summary>
		CropSourceToCleanAperture,
		/// <summary>Scale the clean aperture of the source image to fit inside the clean aperture of the destination image, preserving the aspect ratio. The rest of the destination image is filled with black.</summary>
		Letterbox,
		/// <summary>Scale the clean aperture of the source image to completely fill the clean aperture of the destination image, preserving the aspect ratio and cropping anything that doesn't fit.</summary>
		Trim,
	}

	/// <summary>Chroma downsampling techniques.</summary>
	[MacCatalyst (13, 1)]
	public enum VTDownsamplingMode {
		/// <summary>The downsampling mode isn't set.</summary>
		Unset,
		/// <summary>Drop the extra samples. This is the default mode.</summary>
		Decimate,
		/// <summary>Average the samples.</summary>
		Average,
	}

	/// <summary>Enumerates how HDR metadata is inserted into encoded video.</summary>
	[TV (14, 0), iOS (14, 0)]
	[MacCatalyst (14, 0)]
	public enum HdrMetadataInsertionMode {
		/// <summary>Don't insert HDR metadata.</summary>
		[Field ("kVTHDRMetadataInsertionMode_None")]
		None,
		/// <summary>Insert HDR metadata automatically, if needed.</summary>
		[Field ("kVTHDRMetadataInsertionMode_Auto")]
		Auto,

		/// <summary>Ask that the content's standard dynamic range (SDR) be preserved.</summary>
		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kVTHDRMetadataInsertionMode_RequestSDRRangePreservation")]
		RequestSdrRangePreservation,

	}

	/// <summary>Enumerates the rotations of video.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
	public enum VTRotation {
		/// <summary>No rotation.</summary>
		[DefaultEnumValue]
		[Field ("kVTRotation_0")]
		Zero,
		/// <summary>Rotated 90 degrees clockwise.</summary>
		[Field ("kVTRotation_CW90")]
		ClockwiseNinety,
		/// <summary>Rotated 180 degrees.</summary>
		[Field ("kVTRotation_180")]
		OneHundredAndEighty,
		/// <summary>Rotated 90 degrees counterclockwise.</summary>
		[Field ("kVTRotation_CCW90")]
		CounterclockwiseNinety,
	}
}
