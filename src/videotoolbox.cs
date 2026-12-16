////
// VideoToolbox core types and enumerations
//
// Author: Miguel de Icaza (miguel@xamarin.com)
//         Alex Soto (alex.soto@xamarin.com)
//
// Copyright 2014 Xamarin Inc
//
using System.Collections.Generic;
using System.ComponentModel;

using AVFoundation;
using CoreGraphics;
using CoreMedia;
using CoreVideo;
using Metal;

namespace VideoToolbox {

	interface VTSession : INativeObject { }
	interface VTDecompressionSession : VTSession { }

	/// <summary>A class that encapsulates keys necessary for compression sessions. Used by <see cref="VideoToolbox.VTCompressionProperties" /></summary>
	[MacCatalyst (13, 1)]
	[Static]
	interface VTCompressionPropertyKey {
		// Buffers

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_NumberOfPendingFrames")]
		NSString NumberOfPendingFrames { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_PixelBufferPoolIsShared")]
		NSString PixelBufferPoolIsShared { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_VideoEncoderPixelBufferAttributes")]
		NSString VideoEncoderPixelBufferAttributes { get; }

		// Frame dependency

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_MaxKeyFrameInterval")]
		NSString MaxKeyFrameInterval { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_MaxKeyFrameIntervalDuration")]
		NSString MaxKeyFrameIntervalDuration { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_AllowTemporalCompression")]
		NSString AllowTemporalCompression { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_AllowFrameReordering")]
		NSString AllowFrameReordering { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Field ("kVTCompressionPropertyKey_AllowOpenGOP")]
		NSString AllowOpenGop { get; }

		// Rate control

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_AverageBitRate")]
		NSString AverageBitRate { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_DataRateLimits")]
		NSString DataRateLimits { get; } // NSArray of an even number of CFNumbers alternating [int, double](bytes, seconds] Read/write

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_Quality")]
		NSString Quality { get; }

		[MacCatalyst (13, 1)]
		[Field ("kVTCompressionPropertyKey_TargetQualityForAlpha")]
		NSString TargetQualityForAlpha { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_MoreFramesBeforeStart")]
		NSString MoreFramesBeforeStart { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_MoreFramesAfterEnd")]
		NSString MoreFramesAfterEnd { get; }

		// Bitstream configuration

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_ProfileLevel")]
		NSString ProfileLevel { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_H264EntropyMode")]
		[MacCatalyst (13, 1)]
		NSString H264EntropyMode { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_Depth")]
		NSString Depth { get; }

		[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
		[Field ("kVTCompressionPropertyKey_PreserveAlphaChannel")]
		NSString PreserveAlphaChannel { get; }

		// Runtime restrictions

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_MaxFrameDelayCount")]
		NSString MaxFrameDelayCount { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_MaxH264SliceBytes")]
		NSString MaxH264SliceBytes { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_RealTime")]
		[MacCatalyst (13, 1)]
		NSString RealTime { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_MaximizePowerEfficiency")]
		[MacCatalyst (13, 1)]
		NSString MaximizePowerEfficiency { get; }

		// Hints

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_SourceFrameCount")]
		NSString SourceFrameCount { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_ExpectedFrameRate")]
		NSString ExpectedFrameRate { get; }

		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("kVTCompressionPropertyKey_MaximumRealTimeFrameRate")]
		NSString MaximumRealTimeFrameRate { get; }

		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		[Field ("kVTCompressionPropertyKey_BaseLayerFrameRateFraction")]
		NSString BaseLayerFrameRateFraction { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_ExpectedDuration")]
		NSString ExpectedDuration { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Field ("kVTCompressionPropertyKey_BaseLayerFrameRate")]
		NSString BaseLayerFrameRate { get; }

		[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
		[Field ("kVTCompressionPropertyKey_ReferenceBufferCount")]
		NSString ReferenceBufferCount { get; }

		[Mac (14, 4), iOS (17, 4), TV (17, 4), MacCatalyst (17, 4)]
		[Field ("kVTCompressionPropertyKey_CalculateMeanSquaredError")]
		NSString CalculateMeanSquaredError { get; }

		// Hardware acceleration
		// Hardware acceleration is default behavior on iOS. No opt-in required.

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_UsingHardwareAcceleratedVideoEncoder")]
		NSString UsingHardwareAcceleratedVideoEncoder { get; } // CFBoolean Read

		// Clean aperture and pixel aspect ratio

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_CleanAperture")]
		NSString CleanAperture { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_PixelAspectRatio")]
		NSString PixelAspectRatio { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_FieldCount")]
		NSString FieldCount { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_FieldDetail")]
		NSString FieldDetail { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_AspectRatio16x9")]
		NSString AspectRatio16x9 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_ProgressiveScan")]
		NSString ProgressiveScan { get; }

		// Color

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_ColorPrimaries")]
		NSString ColorPrimaries { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_TransferFunction")]
		NSString TransferFunction { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_YCbCrMatrix")]
		NSString YCbCrMatrix { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_ICCProfile")]
		NSString ICCProfile { get; }

		// AlphaChannelMode

		[MacCatalyst (13, 1)]
		[Field ("kVTCompressionPropertyKey_AlphaChannelMode")]
		NSString AlphaChannelMode { get; }

		[MacCatalyst (13, 1)]
		[Field ("kVTCompressionPropertyKey_GammaLevel")]
		NSString GammaLevel { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Field ("kVTCompressionPropertyKey_MasteringDisplayColorVolume")]
		NSString MasteringDisplayColorVolume { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Field ("kVTCompressionPropertyKey_ContentLightLevelInfo")]
		NSString ContentLightLevelInfo { get; }

		// Pre-compression processing

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_PixelTransferProperties")]
		NSString PixelTransferProperties { get; }

		// Multi-pass

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_MultiPassStorage")]
		[MacCatalyst (13, 1)]
		NSString MultiPassStorage { get; }

		// Encoder information

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTCompressionPropertyKey_EncoderID")]
		[MacCatalyst (13, 1)]
		NSString EncoderId { get; }

		[NoiOS, NoTV, NoMacCatalyst]
		[Field ("kVTCompressionPropertyKey_RecommendedParallelizationLimit")]
		NSString RecommendedParallelizationLimit { get; }

		[iOS (26, 0), TV (26, 0), MacCatalyst (26, 0)]
		[Field ("kVTCompressionPropertyKey_RecommendedParallelizedSubdivisionMinimumFrameCount")]
		NSString RecommendedParallelizedSubdivisionMinimumFrameCount { get; }

		[iOS (26, 0), TV (26, 0), MacCatalyst (26, 0)]
		[Field ("kVTCompressionPropertyKey_RecommendedParallelizedSubdivisionMinimumDuration")]
		NSString RecommendedParallelizedSubdivisionMinimumDuration { get; }

		[MacCatalyst (13, 1)]
		[Field ("kVTCompressionPropertyKey_UsingGPURegistryID")]
		NSString UsingGpuRegistryId { get; }

		[TV (14, 0), iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[Field ("kVTCompressionPropertyKey_HDRMetadataInsertionMode")]
		NSString HdrMetadataInsertionMode { get; }

		[TV (14, 0), iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[Field ("kVTCompressionPropertyKey_PrioritizeEncodingSpeedOverQuality")]
		NSString PrioritizeEncodingSpeedOverQuality { get; }

		[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
		[Field ("kVTCompressionPropertyKey_ConstantBitRate")]
		NSString ConstantBitRate { get; }

		[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
		[Field ("kVTCompressionPropertyKey_EstimatedAverageBytesPerFrame")]
		NSString EstimatedAverageBytesPerFrame { get; }

		[iOS (14, 1)]
		[TV (14, 2)]
		[MacCatalyst (14, 1)]
		[Field ("kVTCompressionPropertyKey_PreserveDynamicHDRMetadata")]
		NSString PreserveDynamicHdrMetadata { get; }

		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		[Field ("kVTVideoEncoderSpecification_EnableLowLatencyRateControl")]
		NSString EnableLowLatencyRateControl { get; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Field ("kVTCompressionPropertyKey_BaseLayerBitRateFraction")]
		NSString BaseLayerBitRateFraction { get; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Field ("kVTCompressionPropertyKey_EnableLTR")]
		NSString EnableLtr { get; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Field ("kVTCompressionPropertyKey_MaxAllowedFrameQP")]
		NSString MaxAllowedFrameQP { get; }

		[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
		[Field ("kVTCompressionPropertyKey_MinAllowedFrameQP")]
		NSString MinAllowedFrameQP { get; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Field ("kVTCompressionPropertyKey_SupportsBaseFrameQP")]
		NSString SupportsBaseFrameQP { get; }

		[TV (15, 4), iOS (15, 4), MacCatalyst (15, 4)]
		[Field ("kVTCompressionPropertyKey_OutputBitDepth")]
		NSString OutputBitDepth { get; }

		[NoTV, Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("kVTCompressionPropertyKey_ProjectionKind")]
		NSString ProjectionKind { get; }

		[NoTV, Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("kVTCompressionPropertyKey_ViewPackingKind")]
		NSString ViewPackingKind { get; }

		[NoTV, Mac (15, 0), NoiOS, NoMacCatalyst]
		[Field ("kVTCompressionPropertyKey_SuggestedLookAheadFrameCount")]
		NSString SuggestedLookAheadFrameCount { get; }

		[NoTV, Mac (15, 0), NoiOS, NoMacCatalyst]
		[Field ("kVTCompressionPropertyKey_SpatialAdaptiveQPLevel")]
		NSString SpatialAdaptiveQPLevel { get; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Field ("kVTCompressionPropertyKey_MVHEVCVideoLayerIDs")]
		NSString MvHevcVideoLayerIds { get; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Field ("kVTCompressionPropertyKey_MVHEVCViewIDs")]
		NSString MvHevcViewIds { get; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Field ("kVTCompressionPropertyKey_MVHEVCLeftAndRightViewIDs")]
		NSString MvHevcLeftAndRightViewIds { get; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Field ("kVTCompressionPropertyKey_HeroEye")]
		NSString HeroEye { get; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Field ("kVTCompressionPropertyKey_StereoCameraBaseline")]
		NSString StereoCameraBaseline { get; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Field ("kVTCompressionPropertyKey_HorizontalDisparityAdjustment")]
		NSString HorizontalDisparityAdjustment { get; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Field ("kVTCompressionPropertyKey_HasLeftStereoEyeView")]
		NSString HasLeftStereoEyeView { get; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Field ("kVTCompressionPropertyKey_HasRightStereoEyeView")]
		NSString HasRightStereoEyeView { get; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Field ("kVTCompressionPropertyKey_HorizontalFieldOfView")]
		NSString HorizontalFieldOfView { get; }

		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kVTCompressionPropertyKey_VariableBitRate")]
		NSString VariableBitRate { get; }

		// VBV = Video Buffering Verifier
		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kVTCompressionPropertyKey_VBVMaxBitRate")]
		NSString VbvMaxBitRate { get; }

		// VBV = Video Buffering Verifier
		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kVTCompressionPropertyKey_VBVBufferDuration")]
		NSString VbvBufferDuration { get; }

		// VBV = Video Buffering Verifier
		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kVTCompressionPropertyKey_VBVInitialDelayPercentage")]
		NSString VbvInitialDelayPercentage { get; }

		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kVTCompressionPropertyKey_CameraCalibrationDataLensCollection")]
		NSString CameraCalibrationDataLensCollection { get; }

		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kVTCompressionPropertyKey_SupportedPresetDictionaries")]
		NSString SupportedPresetDictionaries { get; }

		[TV (27, 0), MacCatalyst (27, 0), Mac (27, 0), iOS (27, 0)]
		[Field ("kVTCompressionPropertyKey_ConstantQualityFactor")]
		NSString ConstantQualityFactor { get; }

		[TV (27, 0), MacCatalyst (27, 0), Mac (27, 0), iOS (27, 0)]
		[Field ("kVTCompressionPropertyKey_LogTransferFunction")]
		NSString LogTransferFunction { get; }
	}

	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[Static]
	interface VTCompressionPresetKey {
		[Field ("kVTCompressionPreset_HighQuality")]
		NSString HighQuality { get; }

		[Field ("kVTCompressionPreset_Balanced")]
		NSString Balanced { get; }

		[Field ("kVTCompressionPreset_HighSpeed")]
		NSString HighSpeed { get; }

		[Field ("kVTCompressionPreset_VideoConferencing")]
		NSString VideoConferencing { get; }

		[TV (27, 0), MacCatalyst (27, 0), Mac (27, 0), iOS (27, 0)]
		[Field ("kVTCompressionPreset_ConsistentQuality")]
		NSString ConsistentQuality { get; }
	}

	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[StrongDictionary ("VTCompressionPresetKey", Suffix = "")]
	interface VTCompressionPreset {
		// FIXME: investigate stronger typing that NSDictionary
		/// <summary>Gets or sets the encoder settings for the high-quality compression preset.</summary>
		NSDictionary HighQuality { get; set; }
		/// <summary>Gets or sets the encoder settings for the preset that balances quality and encoding speed.</summary>
		NSDictionary Balanced { get; set; }
		/// <summary>Gets or sets the encoder settings for the high-speed compression preset.</summary>
		NSDictionary HighSpeed { get; set; }
		/// <summary>Gets or sets the encoder settings for the low-latency video conferencing preset.</summary>
		NSDictionary VideoConferencing { get; set; }

		/// <summary>Gets or sets the encoder settings for the preset that maintains consistent quality across frames.</summary>
		[TV (27, 0), MacCatalyst (27, 0), Mac (27, 0), iOS (27, 0)]
		NSDictionary ConsistentQuality { get; set; }
	}

	/// <summary>Enumerates how the alpha channel is stored in video.</summary>
	[MacCatalyst (13, 1)]
	enum VTAlphaChannelMode {
		/// <summary>The color values aren't premultiplied by the alpha value.</summary>
		[Field ("kVTAlphaChannelMode_StraightAlpha")]
		StraightAlpha,
		/// <summary>The color values are premultiplied by the alpha value.</summary>
		[DefaultEnumValue]
		[Field ("kVTAlphaChannelMode_PremultipliedAlpha")]
		PremultipliedAlpha,
	}

	/// <summary>Strongly typed set of options for compression sessions</summary>
	/// <remarks>Setters change only this dictionary; they do not make read-only VideoToolbox properties writable.</remarks>
	[MacCatalyst (13, 1)]
	[StrongDictionary ("VTCompressionPropertyKey")]
	interface VTCompressionProperties {

		/// <summary>Gets or sets the number of frames reported as pending in the compression session.</summary>
		[Export ("NumberOfPendingFrames")]
		int NumberOfPendingFrames { get; set; }

		/// <summary>Gets or sets the value indicating whether the encoder and session client share a pixel buffer pool.</summary>
		[Export ("PixelBufferPoolIsShared")]
		bool PixelBufferPoolIsShared { get; set; }

		/// <summary>Gets or sets the encoder's pixel buffer attributes stored in the dictionary.</summary>
		[Export ("VideoEncoderPixelBufferAttributes")]
		NSDictionary VideoEncoderPixelBufferAttributes { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("MaxKeyFrameInterval")]
		int MaxKeyFrameInterval { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("MaxKeyFrameIntervalDuration")]
		double MaxKeyFrameIntervalDuration { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("AllowTemporalCompression")]
		bool AllowTemporalCompression { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("AllowFrameReordering")]
		bool AllowFrameReordering { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Export ("AllowOpenGop")]
		bool AllowOpenGop { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("AverageBitRate")]
		int AverageBitRate { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("Quality")]
		float Quality { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("MoreFramesBeforeStart")]
		bool MoreFramesBeforeStart { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("MoreFramesAfterEnd")]
		bool MoreFramesAfterEnd { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("Depth")]
		CMPixelFormat Depth { get; set; }

		[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
		[Export ("PreserveAlphaChannel")]
		bool PreserveAlphaChannel { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("MaxFrameDelayCount")]
		int MaxFrameDelayCount { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("MaxH264SliceBytes")]
		int MaxH264SliceBytes { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Export ("RealTime")]
		bool RealTime { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Export ("MaximizePowerEfficiency")]
		bool MaximizePowerEfficiency { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("SourceFrameCount")]
		uint SourceFrameCount { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("ExpectedFrameRate")]
		double ExpectedFrameRate { get; set; }

		/// <summary>Gets or sets the maximum rate, in frames per second, at which frames may be submitted during real-time encoding.</summary>
		/// <remarks>This option applies only when real-time encoding is enabled.</remarks>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Export ("MaximumRealTimeFrameRate")]
		double MaximumRealTimeFrameRate { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("ExpectedDuration")]
		double ExpectedDuration { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Export ("BaseLayerFrameRate")]
		double BaseLayerFrameRate { get; set; }

		/// <summary>Gets or sets the maximum number of reference buffers the encoder may use.</summary>
		[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
		[Export ("ReferenceBufferCount")]
		long ReferenceBufferCount { get; set; }

		/// <summary>Gets or sets whether the encoder calculates mean squared error metrics for encoded frames.</summary>
		[Mac (14, 4), iOS (17, 4), TV (17, 4), MacCatalyst (17, 4)]
		[Export ("CalculateMeanSquaredError")]
		bool CalculateMeanSquaredError { get; set; }

		/// <summary>Gets or sets the value reporting whether the compression session uses a hardware-accelerated encoder.</summary>
		[Export ("UsingHardwareAcceleratedVideoEncoder")]
		bool UsingHardwareAcceleratedVideoEncoder { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("CleanAperture")]
		NSDictionary CleanAperture { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("PixelAspectRatio")]
		NSDictionary PixelAspectRatio { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("FieldCount")]
		VTFieldCount FieldCount { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("AspectRatio16x9")]
		bool AspectRatio16x9 { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("ProgressiveScan")]
		bool ProgressiveScan { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("ICCProfile")]
		NSData ICCProfile { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Export ("MasteringDisplayColorVolume")]
		NSData MasteringDisplayColorVolume { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Export ("ContentLightLevelInfo")]
		NSData ContentLightLevelInfo { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("PixelTransferProperties")]
		NSDictionary PixelTransferProperties { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Export ("EncoderId")]
		string EncoderId { get; set; }

		/// <summary>Gets or sets the encoder's recommended number of parallel compression sessions stored in the dictionary.</summary>
		[NoiOS, NoTV, NoMacCatalyst]
		[Export ("RecommendedParallelizationLimit")]
		int RecommendedParallelizationLimit { get; set; }

		/// <summary>Gets or sets the recommended minimum frame count for each parallel encoding subdivision.</summary>
		[iOS (26, 0), TV (26, 0), MacCatalyst (26, 0)]
		[Export ("RecommendedParallelizedSubdivisionMinimumFrameCount")]
		ulong RecommendedParallelizedSubdivisionMinimumFrameCount { get; set; }

		/// <summary>Gets or sets the recommended minimum duration of each parallel encoding subdivision, stored as a CMTime dictionary.</summary>
		[iOS (26, 0), TV (26, 0), MacCatalyst (26, 0)]
		[Export ("RecommendedParallelizedSubdivisionMinimumDuration")]
		NSDictionary RecommendedParallelizedSubdivisionMinimumDuration { get; set; }

		[MacCatalyst (13, 1)]
		[Export ("TargetQualityForAlpha")]
		float TargetQualityForAlpha { get; set; }

		[MacCatalyst (13, 1)]
		[Export ("GammaLevel")]
		double GammaLevel { get; set; }

		/// <summary>Gets or sets the GPU registry identifier reported by the encoder.</summary>
		[MacCatalyst (13, 1)]
		[Export ("UsingGpuRegistryId")]
		uint UsingGpuRegistryId { get; set; }

		[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
		[Export ("ConstantBitRate")]
		long ConstantBitRate { get; set; }

		/// <summary>Gets or sets the encoder's estimated average encoded frame size, in bytes, stored in the dictionary.</summary>
		[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
		[Export ("EstimatedAverageBytesPerFrame")]
		long EstimatedAverageBytesPerFrame { get; set; }

		[iOS (14, 1)]
		[TV (14, 2)]
		[MacCatalyst (14, 1)]
		[Export ("PreserveDynamicHdrMetadata")]
		bool PreserveDynamicHdrMetadata { get; set; }

		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		[Export ("EnableLowLatencyRateControl")]
		bool EnableLowLatencyRateControl { get; set; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("BaseLayerBitRateFraction")]
		float BaseLayerBitRateFraction { get; set; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("EnableLtr")]
		bool EnableLtr { get; set; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("MaxAllowedFrameQP")]
		uint MaxAllowedFrameQP { get; set; }

		/// <summary>Gets or sets the minimum allowed quantization parameter for encoded frames.</summary>
		[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
		[Export ("MinAllowedFrameQP")]
		uint MinAllowedFrameQP { get; set; }

		/// <summary>Gets or sets the value reporting whether the encoder supports base frame quantization parameter requests.</summary>
		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("SupportsBaseFrameQP")]
		bool SupportsBaseFrameQP { get; set; }

		[TV (15, 4), iOS (15, 4), MacCatalyst (15, 4)]
		[Export ("OutputBitDepth")]
		bool OutputBitDepth { get; set; }

		/// <summary>Gets or sets the projection kind signaled in the encoded video's format description.</summary>
		[NoTV, Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Export ("ProjectionKind")]
#if XAMCORE_5_0
		VTProjectionKind /* NSString */ ProjectionKind { get; set; }
#else
		CMFormatDescriptionProjectionKind /* NSString */ ProjectionKind { get; set; }
#endif

		/// <summary>Gets or sets the view packing kind signaled in the encoded video's format description.</summary>
		[NoTV, Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Export ("ViewPackingKind")]
#if XAMCORE_5_0
		VTViewPackingKind /* NSString */ ViewPackingKind { get; set; }
#else
		CMFormatDescriptionViewPackingKind /* NSString */ ViewPackingKind { get; set; }
#endif

		/// <summary>Gets or sets the suggested number of frames the encoder retains for look-ahead analysis.</summary>
		[NoTV, Mac (15, 0), NoiOS, NoMacCatalyst]
		[Export ("SuggestedLookAheadFrameCount")]
		nint /* NSNumber */ SuggestedLookAheadFrameCount { get; set; }

		/// <summary>Gets or sets the level of spatial adaptation applied to the quantization parameter.</summary>
		[NoTV, Mac (15, 0), NoiOS, NoMacCatalyst]
		[Export ("SpatialAdaptiveQPLevel")]
		VTQPModulationLevel /* NSNumber */ SpatialAdaptiveQPLevel { get; set; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Export ("MvHevcVideoLayerIds")]
		NSNumber [] MvHevcVideoLayerIds { get; set; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Export ("MvHevcViewIds")]
		NSNumber [] MvHevcViewIds { get; set; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Export ("MvHevcLeftAndRightViewIds")]
		NSNumber [] MvHevcLeftAndRightViewIds { get; set; }

		/// <summary>Gets or sets the primary eye signaled in the encoded stereoscopic video's format description.</summary>
		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Export ("HeroEye")]
#if XAMCORE_5_0
		VTHeroEye HeroEye { get; set; }
#else
		[Obsolete ("Use the strongly typed 'VTHeroEye' instead.")]
		string HeroEye { get; set; }
#endif

#if !XAMCORE_6_0
		/// <summary>Gets or sets the primary eye signaled in the encoded stereoscopic video's format description.</summary>
#if XAMCORE_5_0
		[Obsolete ("Use 'HeroEye' instead.")]
#endif
		[NoTV, MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Export ("HeroEye")]
		VTHeroEye VTHeroEye { get; set; }
#endif

		/// <summary>Gets or sets the stereo camera baseline signaled in the encoded video's format description.</summary>
		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Export ("StereoCameraBaseline")]
		uint StereoCameraBaseline { get; set; }

		/// <summary>Gets or sets the horizontal disparity adjustment signaled in the encoded video's format description.</summary>
		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Export ("HorizontalDisparityAdjustment")]
		int HorizontalDisparityAdjustment { get; set; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Export ("HasLeftStereoEyeView")]
		bool HasLeftStereoEyeView { get; set; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Export ("HasRightStereoEyeView")]
		bool HasRightStereoEyeView { get; set; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Export ("HorizontalFieldOfView")]
		uint HorizontalFieldOfView { get; set; }

		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Export ("VariableBitRate")]
		uint VariableBitRate { get; set; }

		// VBV = Video Buffering Verifier
		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Export ("VbvMaxBitRate")]
		uint VbvMaxBitRate { get; set; }

		// VBV = Video Buffering Verifier
		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Export ("VbvBufferDuration")]
		float VbvBufferDuration { get; set; }

		// VBV = Video Buffering Verifier
		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Export ("VbvInitialDelayPercentage")]
		float VbvInitialDelayPercentage { get; set; }

		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Export ("CameraCalibrationDataLensCollection")]
		VTCompressionPropertyCameraCalibration [] CameraCalibrationDataLensCollection { get; set; }

		/// <summary>Gets or sets the dictionary of supported compression presets and their encoder settings.</summary>
		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Export ("SupportedPresetDictionaries")]
		VTCompressionPreset SupportedPresetDictionaries { get; set; }

		[TV (27, 0), MacCatalyst (27, 0), Mac (27, 0), iOS (27, 0)]
		[Export ("ConstantQualityFactor")]
		float ConstantQualityFactor { get; set; }

		/// <summary>Gets or sets the log transfer function identifier declared for the compressed content.</summary>
		/// <value>
		///   The log curve identifier, or <see langword="null" /> if none is specified.
		///   Setting this property to <see langword="null" /> removes the dictionary entry.
		/// </value>
		/// <remarks>
		///   Use this property to store or read identifiers without a corresponding <see cref="CMFormatDescriptionLogTransferFunction" /> value.
		///   See <see cref="LogTransferFunction" /> for the requirements when configuring a compression session.
		/// </remarks>
		[TV (27, 0), MacCatalyst (27, 0), Mac (27, 0), iOS (27, 0)]
		// not strongly typed to CMFormatDescriptionLogTransferFunction because other values are allowed as well
		[Export ("LogTransferFunction")]
		string WeakLogTransferFunction { get; set; }

		/// <summary>Gets or sets the log transfer function declared for the compressed content.</summary>
		/// <value>
		///   The log transfer function, or <see langword="null" /> if none is specified.
		///   Setting this property to <see langword="null" /> removes the dictionary entry.
		/// </value>
		/// <exception cref="NotSupportedException">
		///   The getter encountered an identifier without a corresponding <see cref="CMFormatDescriptionLogTransferFunction" /> value.
		/// </exception>
		/// <remarks>
		///   When a log transfer function is specified for a <see cref="VTCompressionSession" />,
		///   source image buffers must have exactly that log transfer function, or encoding fails.
		///   Use <see cref="WeakLogTransferFunction" /> to access identifiers that are not represented by the enum.
		/// </remarks>
		[TV (27, 0), MacCatalyst (27, 0), Mac (27, 0), iOS (27, 0)]
		[Export ("LogTransferFunction")]
		CMFormatDescriptionLogTransferFunction LogTransferFunction { get; set; }
	}

	/// <summary>Enumerates the lens algorithms used in camera calibration data.</summary>
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	enum VTCameraCalibrationLensAlgorithmKind {
		/// <summary>A parametric lens model.</summary>
		[Field ("kVTCameraCalibrationLensAlgorithmKind_ParametricLens")]
		ParametricLens,
	}

	/// <summary>Enumerates the lens domains used in camera calibration data.</summary>
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	enum VTCameraCalibrationLensDomain {
		/// <summary>The color domain.</summary>
		[Field ("kVTCameraCalibrationLensDomain_Color")]
		Color,
	}

	/// <summary>Enumerates the roles of a lens in camera calibration data.</summary>
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	enum VTCameraCalibrationLensRole {
		/// <summary>The lens is the only lens of a single-lens camera.</summary>
		[Field ("kVTCameraCalibrationLensRole_Mono")]
		Mono,

		/// <summary>The lens is the left lens of a stereo camera.</summary>
		[Field ("kVTCameraCalibrationLensRole_Left")]
		Left,

		/// <summary>The lens is the right lens of a stereo camera.</summary>
		[Field ("kVTCameraCalibrationLensRole_Right")]
		Right,
	}

	/// <summary>Enumerates the origins of the extrinsic parameters in camera calibration data.</summary>
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	enum VTCameraCalibrationExtrinsicOriginSource {
		/// <summary>The origin is the baseline of a stereo camera system.</summary>
		[Field ("kVTCameraCalibrationExtrinsicOriginSource_StereoCameraSystemBaseline")]
		StereoCameraSystemBaseline,
	}

	// There's an almost identical mirror of this class in CoreMedia (as CMCompressionPropertyCameraCalibrationKey),
	// which should probably be updated if this class is updated.
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[Static]
	interface VTCompressionPropertyCameraCalibrationKey {
		[Field ("kVTCompressionPropertyCameraCalibrationKey_LensAlgorithmKind")]
		NSString LensAlgorithmKind { get; } // VTCameraCalibrationLensAlgorithmKind

		[Field ("kVTCompressionPropertyCameraCalibrationKey_LensDomain")]
		NSString LensDomain { get; } // VTCameraCalibrationLensDomain

		[Field ("kVTCompressionPropertyCameraCalibrationKey_LensIdentifier")]
		NSString LensIdentifier { get; } // int

		[Field ("kVTCompressionPropertyCameraCalibrationKey_LensRole")]
		NSString LensRole { get; } // kVTCameraCalibrationLensRole

		[Field ("kVTCompressionPropertyCameraCalibrationKey_LensDistortions")]
		NSString LensDistortions { get; } // float[]

		[Field ("kVTCompressionPropertyCameraCalibrationKey_RadialAngleLimit")]
		NSString RadialAngleLimit { get; } // float

		[Field ("kVTCompressionPropertyCameraCalibrationKey_LensFrameAdjustmentsPolynomialX")]
		NSString LensFrameAdjustmentsPolynomialX { get; } // float[]

		[Field ("kVTCompressionPropertyCameraCalibrationKey_LensFrameAdjustmentsPolynomialY")]
		NSString LensFrameAdjustmentsPolynomialY { get; } // float[]

		[Field ("kVTCompressionPropertyCameraCalibrationKey_IntrinsicMatrix")]
		NSString IntrinsicMatrix { get; }

		[Field ("kVTCompressionPropertyCameraCalibrationKey_IntrinsicMatrixProjectionOffset")]
		NSString IntrinsicMatrixProjectionOffset { get; } // float

		[Field ("kVTCompressionPropertyCameraCalibrationKey_IntrinsicMatrixReferenceDimensions")]
		NSString IntrinsicMatrixReferenceDimensions { get; } // "CGSize dictionary" = ??

		[Field ("kVTCompressionPropertyCameraCalibrationKey_ExtrinsicOriginSource")]
		NSString ExtrinsicOriginSource { get; } // VTCameraCalibrationExtrinsicOriginSource

		[Field ("kVTCompressionPropertyCameraCalibrationKey_ExtrinsicOrientationQuaternion")]
		NSString ExtrinsicOrientationQuaternion { get; } // float[]

		// There's an almost identical mirror of this class in CoreMedia (as CMCompressionPropertyCameraCalibrationKey),
		// which should probably be updated if this class is updated.
	}

	// There's an almost identical mirror of this class in CoreMedia (as CMCompressionPropertyCameraCalibrationKey),
	// which should probably be updated if this class is updated.
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[StrongDictionary ("VTCompressionPropertyCameraCalibrationKey", Suffix = "")]
	interface VTCompressionPropertyCameraCalibration {
		VTCameraCalibrationLensAlgorithmKind LensAlgorithmKind { get; set; }
		VTCameraCalibrationLensDomain LensDomain { get; set; }
		int LensIdentifier { get; set; }
		VTCameraCalibrationLensRole LensRole { get; set; }
		float [] LensDistortions { get; set; } // CFArray[CFNumber(float)]
		float RadialAngleLimit { get; set; }
		float [] LensFrameAdjustmentsPolynomialX { get; set; } // CFArray[CFNumber(float)]
		float [] LensFrameAdjustmentsPolynomialY { get; set; } // CFArray[CFNumber(float)]
		NMatrix3 IntrinsicMatrix { get; set; }
		float IntrinsicMatrixProjectionOffset { get; set; }
		CGSizeDictionary IntrinsicMatrixReferenceDimensions { get; set; }
		VTCameraCalibrationExtrinsicOriginSource ExtrinsicOriginSource { get; set; }
		float [] ExtrinsicOrientationQuaternion { get; set; } // CFArray[CFNumber(float)]

		// There's an almost identical mirror of this class in CoreMedia (as CMCompressionPropertyCameraCalibrationKey),
		// which should probably be updated if this class is updated.
	}

	/// <summary>Enumerates the hero eye of stereoscopic video, the eye whose view is used for monoscopic display.</summary>
	[NoTV, MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	enum VTHeroEye {
		/// <summary>The left eye.</summary>
		[Field ("kVTHeroEye_Left")]
		Left,

		/// <summary>The right eye.</summary>
		[Field ("kVTHeroEye_Right")]
		Right,
	}

	/// <summary>Enumerates the projections of video.</summary>
	[NoTV, MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	enum VTProjectionKind {
		/// <summary>Standard rectilinear (flat) projection.</summary>
		[Field ("kVTProjectionKind_Rectilinear")]
		Rectilinear,

		/// <summary>Equirectangular projection, covering 360 degrees.</summary>
		[Field ("kVTProjectionKind_Equirectangular")]
		Equirectangular,

		/// <summary>Half equirectangular projection, covering 180 degrees.</summary>
		[Field ("kVTProjectionKind_HalfEquirectangular")]
		HalfEquirectangular,

		/// <summary>A parametric immersive projection.</summary>
		[Field ("kVTProjectionKind_ParametricImmersive")]
		ParametricImmersive,

		/// <summary>The Apple Immersive Video projection.</summary>
		[NoTV, MacCatalyst (27, 0), Mac (27, 0), iOS (27, 0)]
		[Field ("kVTProjectionKind_AppleImmersiveVideo")]
		AppleImmersiveVideo,
	}

	/// <summary>Enumerates how the views of stereoscopic video are packed into a single frame.</summary>
	[NoTV, MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	enum VTViewPackingKind {
		/// <summary>The views are packed side by side.</summary>
		[Field ("kVTViewPackingKind_SideBySide")]
		SideBySide,

		/// <summary>The views are packed one over the other.</summary>
		[Field ("kVTViewPackingKind_OverUnder")]
		OverUnder,
	}

	/// <summary>Enumerates the levels of quantization parameter (QP) modulation of an encoder.</summary>
	[NoTV, Mac (15, 0), NoiOS, NoMacCatalyst]
	public enum VTQPModulationLevel {
		/// <summary>The encoder decides whether to use QP modulation.</summary>
		Default = -1,
		/// <summary>QP modulation is disabled.</summary>
		Disable = 0,
	}

	/// <summary>A class that encapsulates keys necessary by <see cref="VideoToolbox.VTProfileLevel" />.</summary>
	[MacCatalyst (13, 1)]
	[Static]
	interface VTProfileLevelKeys {
		// HEVC

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Field ("kVTProfileLevel_HEVC_Main_AutoLevel")]
		NSString Hevc_Main_AutoLevel { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Field ("kVTProfileLevel_HEVC_Main10_AutoLevel")]
		NSString Hevc_Main10_AutoLevel { get; }

		[TV (15, 4), iOS (15, 4), MacCatalyst (15, 4)]
		[Field ("kVTProfileLevel_HEVC_Main42210_AutoLevel")]
		NSString Hevc_Main42210_AutoLevel { get; }

		[Field ("kVTProfileLevel_HEVC_Monochrome_AutoLevel")]
		NSString Hevc_Monochrome_AutoLevel { get; }

		[MacCatalyst (13, 0)]
		[Field ("kVTProfileLevel_HEVC_Monochrome10_AutoLevel")]
		NSString Hevc_Monochrome10_AutoLevel { get; }

		// H264

		/// <summary>The key for H.264, baseline profile, level 1.3.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Baseline_1_3")]
		NSString H264_Baseline_1_3 { get; }

		/// <summary>The key for H.264, baseline profile, level 3.0.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Baseline_3_0")]
		NSString H264_Baseline_3_0 { get; }

		/// <summary>The key for H.264, baseline profile, level 3.1.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Baseline_3_1")]
		NSString H264_Baseline_3_1 { get; }

		/// <summary>The key for H.264, baseline profile, level 3.2.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Baseline_3_2")]
		NSString H264_Baseline_3_2 { get; }

		/// <summary>The key for H.264, baseline profile, level 4.0.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Baseline_4_0")]
		[MacCatalyst (13, 1)]
		NSString H264_Baseline_4_0 { get; }

		/// <summary>The key for H.264, baseline profile, level 4.1.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Baseline_4_1")]
		NSString H264_Baseline_4_1 { get; }

		/// <summary>The key for H.264, baseline profile, level 4.2.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Baseline_4_2")]
		[MacCatalyst (13, 1)]
		NSString H264_Baseline_4_2 { get; }

		/// <summary>The key for H.264, baseline profile, level 5.0.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Baseline_5_0")]
		[MacCatalyst (13, 1)]
		NSString H264_Baseline_5_0 { get; }

		/// <summary>The key for H.264, baseline profile, level 5.1.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Baseline_5_1")]
		[MacCatalyst (13, 1)]
		NSString H264_Baseline_5_1 { get; }

		/// <summary>The key for H.264, baseline profile, level 5.2.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Baseline_5_2")]
		[MacCatalyst (13, 1)]
		NSString H264_Baseline_5_2 { get; }

		/// <summary>The key for H.264, baseline profile, with automatically determined level.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Baseline_AutoLevel")]
		[MacCatalyst (13, 1)]
		NSString H264_Baseline_AutoLevel { get; }

		/// <summary>The key for H.264, main profile, level 3.0.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Main_3_0")]
		NSString H264_Main_3_0 { get; }

		/// <summary>The key for H.264, main profile, level 3.1.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Main_3_1")]
		NSString H264_Main_3_1 { get; }

		/// <summary>The key for H.264, main profile, level 3.2.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Main_3_2")]
		NSString H264_Main_3_2 { get; }

		/// <summary>The key for H.264, main profile, level 4.0.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Main_4_0")]
		NSString H264_Main_4_0 { get; }

		/// <summary>The key for H.264, main profile, level 4.1.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Main_4_1")]
		NSString H264_Main_4_1 { get; }

		/// <summary>The key for H.264, main profile, level 4.2.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Main_4_2")]
		[MacCatalyst (13, 1)]
		NSString H264_Main_4_2 { get; }

		/// <summary>The key for H.264, main profile, level 5.0.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Main_5_0")]
		NSString H264_Main_5_0 { get; }

		/// <summary>The key for H.264, main profile, level 5.1.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Main_5_1")]
		[MacCatalyst (13, 1)]
		NSString H264_Main_5_1 { get; }

		/// <summary>The key for H.264, main profile, level 5.2.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Main_5_2")]
		[MacCatalyst (13, 1)]
		NSString H264_Main_5_2 { get; }

		/// <summary>The key for H.264, main profile, with automatically determined level.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Main_AutoLevel")]
		[MacCatalyst (13, 1)]
		NSString H264_Main_AutoLevel { get; }

		/// <summary>The key for H.264, extended profile, level 5.0.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Extended_5_0")]
		NSString H264_Extended_5_0 { get; }

		/// <summary>The key for H.264, extended profile, with automatically determined level.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_Extended_AutoLevel")]
		[MacCatalyst (13, 1)]
		NSString H264_Extended_AutoLevel { get; }

		/// <summary>The key for H.264, high profile, level 3.0.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_High_3_0")]
		[MacCatalyst (13, 1)]
		NSString H264_High_3_0 { get; }

		/// <summary>The key for H.264, high profile, level 3.1.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_High_3_1")]
		[MacCatalyst (13, 1)]
		NSString H264_High_3_1 { get; }

		/// <summary>The key for H.264, high profile, level 3.2.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_High_3_2")]
		[MacCatalyst (13, 1)]
		NSString H264_High_3_2 { get; }

		/// <summary>The key for H.264, high profile, level 4.0.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_High_4_0")]
		[MacCatalyst (13, 1)]
		NSString H264_High_4_0 { get; }

		/// <summary>The key for H.264, high profile, level 4.1.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_High_4_1")]
		[MacCatalyst (13, 1)]
		NSString H264_High_4_1 { get; }

		/// <summary>The key for H.264, high profile, level 4.2.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_High_4_2")]
		[MacCatalyst (13, 1)]
		NSString H264_High_4_2 { get; }

		/// <summary>The key for H.264, high profile, level 5.0.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_High_5_0")]
		NSString H264_High_5_0 { get; }

		/// <summary>The key for H.264, high profile, level 5.1.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_High_5_1")]
		[MacCatalyst (13, 1)]
		NSString H264_High_5_1 { get; }

		/// <summary>The key for H.264, high profile, level 5.2.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_High_5_2")]
		[MacCatalyst (13, 1)]
		NSString H264_High_5_2 { get; }

		/// <summary>The key for H.264, high profile, with automatically determined level.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H264_High_AutoLevel")]
		[MacCatalyst (13, 1)]
		NSString H264_High_AutoLevel { get; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Field ("kVTProfileLevel_H264_ConstrainedBaseline_AutoLevel")]
		NSString H264_ConstrainedBaseline_AutoLevel { get; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Field ("kVTProfileLevel_H264_ConstrainedHigh_AutoLevel")]
		NSString H264_ConstrainedHigh_AutoLevel { get; }

		// MP4V

		/// <summary>The key for MPEG-4 video, simple profile, level 0.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_MP4V_Simple_L0")]
		NSString MP4V_Simple_L0 { get; }

		/// <summary>The key for MPEG-4 video, simple profile, level 1.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_MP4V_Simple_L1")]
		NSString MP4V_Simple_L1 { get; }

		/// <summary>The key for MPEG-4 video, simple profile, level 2.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_MP4V_Simple_L2")]
		NSString MP4V_Simple_L2 { get; }

		/// <summary>The key for MPEG-4 video, simple profile, level 3.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_MP4V_Simple_L3")]
		NSString MP4V_Simple_L3 { get; }

		/// <summary>The key for MPEG-4 video, main profile, level 2.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_MP4V_Main_L2")]
		NSString MP4V_Main_L2 { get; }

		/// <summary>The key for MPEG-4 video, main profile, level 3.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_MP4V_Main_L3")]
		NSString MP4V_Main_L3 { get; }

		/// <summary>The key for MPEG-4 video, main profile, level 4.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_MP4V_Main_L4")]
		NSString MP4V_Main_L4 { get; }

		/// <summary>The key for MPEG-4 video, advanced simple profile, level 0.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_MP4V_AdvancedSimple_L0")]
		NSString MP4V_AdvancedSimple_L0 { get; }

		/// <summary>The key for MPEG-4 video, advanced simple profile, level 1.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_MP4V_AdvancedSimple_L1")]
		NSString MP4V_AdvancedSimple_L1 { get; }

		/// <summary>The key for MPEG-4 video, advanced simple profile, level 2.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_MP4V_AdvancedSimple_L2")]
		NSString MP4V_AdvancedSimple_L2 { get; }

		/// <summary>The key for MPEG-4 video, advanced simple profile, level 3.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_MP4V_AdvancedSimple_L3")]
		NSString MP4V_AdvancedSimple_L3 { get; }

		/// <summary>The key for MPEG-4 video, advanced simple profile, level 4.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_MP4V_AdvancedSimple_L4")]
		NSString MP4V_AdvancedSimple_L4 { get; }

		// H263

		/// <summary>The key for H.263, profile 0, level 1.0.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H263_Profile0_Level10")]
		NSString H263_Profile0_Level10 { get; }

		/// <summary>The key for H.263, profile 0, level 4.5.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H263_Profile0_Level45")]
		NSString H263_Profile0_Level45 { get; }

		/// <summary>The key for H.263, profile 3, level 4.5.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTProfileLevel_H263_Profile3_Level45")]
		NSString H263_Profile3_Level45 { get; }
	}

	/// <summary>A class that encapsulates keys necessary by <see cref="VideoToolbox.VTH264EntropyMode" />.</summary>
	[Static]
	[MacCatalyst (13, 1)]
	interface VTH264EntropyModeKeys {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTH264EntropyMode_CAVLC")]
		NSString CAVLC { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTH264EntropyMode_CABAC")]
		NSString CABAC { get; }
	}

	/// <summary>Strongly typed representation of a video encoder.</summary>
	[MacCatalyst (13, 1)]
	[StrongDictionary ("VTVideoEncoderSpecificationKeys")]
	interface VTVideoEncoderSpecification {

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[iOS (17, 4), TV (17, 4), MacCatalyst (17, 4)]
		[Export ("EnableHardwareAcceleratedVideoEncoder")]
		bool EnableHardwareAcceleratedVideoEncoder { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[iOS (17, 4), TV (17, 4), MacCatalyst (17, 4)]
		[Export ("RequireHardwareAcceleratedVideoEncoder")]
		bool RequireHardwareAcceleratedVideoEncoder { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("EncoderID")]
		string EncoderID { get; set; }

		[MacCatalyst (13, 1)]
		[Export ("RequiredEncoderGpuRegistryId")]
		uint RequiredEncoderGpuRegistryId { get; set; }

		[MacCatalyst (13, 1)]
		[Export ("PreferredEncoderGpuRegistryId")]
		uint PreferredEncoderGpuRegistryId { get; set; }
	}

	/// <summary>A class that encapsulates keys necessary by <see cref="VideoToolbox.VTVideoEncoderSpecification" />.</summary>
	[MacCatalyst (13, 1)]
	[Static]
	interface VTVideoEncoderSpecificationKeys {

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTVideoEncoderSpecification_EnableHardwareAcceleratedVideoEncoder")]
		[iOS (17, 4), TV (17, 4), MacCatalyst (17, 4)]
		NSString EnableHardwareAcceleratedVideoEncoder { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTVideoEncoderSpecification_RequireHardwareAcceleratedVideoEncoder")]
		[iOS (17, 4), TV (17, 4), MacCatalyst (17, 4)]
		NSString RequireHardwareAcceleratedVideoEncoder { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTVideoEncoderSpecification_EncoderID")]
		NSString EncoderID { get; }

		[MacCatalyst (13, 1)]
		[Field ("kVTVideoEncoderSpecification_RequiredEncoderGPURegistryID")]
		NSString RequiredEncoderGpuRegistryId { get; }

		[MacCatalyst (13, 1)]
		[Field ("kVTVideoEncoderSpecification_PreferredEncoderGPURegistryID")]
		NSString PreferredEncoderGpuRegistryId { get; }
	}

	/// <summary>Strongly typed set of options.</summary>
	[MacCatalyst (13, 1)]
	[StrongDictionary ("VTEncodeFrameOptionKey")]
	interface VTEncodeFrameOptions {

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("ForceKeyFrame")]
		bool ForceKeyFrame { get; set; }
	}

	/// <summary>A class that encapsulates keys necessary by <see cref="VideoToolbox.VTEncodeFrameOptions" /></summary>
	[MacCatalyst (13, 1)]
	[Static]
	interface VTEncodeFrameOptionKey {
		// Per-frame configuration

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTEncodeFrameOptionKey_ForceKeyFrame")]
		NSString ForceKeyFrame { get; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Field ("kVTEncodeFrameOptionKey_AcknowledgedLTRTokens")]
		NSString AcknowledgedLtrTokens { get; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Field ("kVTEncodeFrameOptionKey_BaseFrameQP")]
		NSString BaseFrameQP { get; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Field ("kVTEncodeFrameOptionKey_ForceLTRRefresh")]
		NSString ForceLtrRefresh { get; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Field ("kVTSampleAttachmentKey_RequireLTRAcknowledgementToken")]
		NSString RequireLtrAcknowledgementToken { get; }
	}

	[Static]
	interface VTSampleAttachmentKey {
		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Field ("kVTSampleAttachmentKey_RequireLTRAcknowledgementToken")]
		NSString RequireLtrAcknowledgementToken { get; }

		[iOS (17, 4), TV (17, 4), Mac (14, 4), MacCatalyst (17, 4)]
		[Field ("kVTSampleAttachmentKey_QualityMetrics")]
		NSString QualityMetrics { get; }
	}

	[Static]
	[iOS (17, 4), TV (17, 4), Mac (14, 4), MacCatalyst (17, 4)]
	interface VTSampleAttachmentQualityMetricsKey {
		[Field ("kVTSampleAttachmentQualityMetricsKey_LumaMeanSquaredError")]
		NSString LumaMeanSquaredError { get; }

		[Field ("kVTSampleAttachmentQualityMetricsKey_ChromaBlueMeanSquaredError")]
		NSString ChromaBlueMeanSquaredError { get; }

		[Field ("kVTSampleAttachmentQualityMetricsKey_ChromaRedMeanSquaredError")]
		NSString ChromaRedMeanSquaredError { get; }
	}

	/// <summary>A class that encapsulates keys necessary for decompression sessions. Used by <see cref="VideoToolbox.VTDecompressionProperties" /></summary>
	[MacCatalyst (13, 1)]
	[Static]
	interface VTDecompressionPropertyKey {
		// Pixel buffer pools

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_PixelBufferPool")]
		NSString PixelBufferPool { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_PixelBufferPoolIsShared")]
		NSString PixelBufferPoolIsShared { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_OutputPoolRequestedMinimumBufferCount")]
		[MacCatalyst (13, 1)]
		NSString OutputPoolRequestedMinimumBufferCount { get; }

		// Asynchronous state

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_NumberOfFramesBeingDecoded")]
		NSString NumberOfFramesBeingDecoded { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_MinOutputPresentationTimeStampOfFramesBeingDecoded")]
		NSString MinOutputPresentationTimeStampOfFramesBeingDecoded { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_MaxOutputPresentationTimeStampOfFramesBeingDecoded")]
		NSString MaxOutputPresentationTimeStampOfFramesBeingDecoded { get; }

		// Content

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_ContentHasInterframeDependencies")]
		NSString ContentHasInterframeDependencies { get; }

		// Hardware acceleration
		// hardware acceleration is default behavior on iOS.  no opt-in required.

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_UsingHardwareAcceleratedVideoDecoder")]
		[MacCatalyst (13, 1)]
		NSString UsingHardwareAcceleratedVideoDecoder { get; }

		// Decoder behavior

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_RealTime")]
		[MacCatalyst (13, 1)]
		NSString RealTime { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_MaximizePowerEfficiency")]
		[MacCatalyst (13, 1)]
		NSString MaximizePowerEfficiency { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_ThreadCount")]
		NSString ThreadCount { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_FieldMode")]
		NSString FieldMode { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionProperty_FieldMode_BothFields")]
		NSString FieldMode_BothFields { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionProperty_FieldMode_TopFieldOnly")]
		NSString FieldMode_TopFieldOnly { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionProperty_FieldMode_BottomFieldOnly")]
		NSString FieldMode_BottomFieldOnly { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionProperty_FieldMode_SingleField")]
		NSString FieldMode_SingleField { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionProperty_FieldMode_DeinterlaceFields")]
		NSString FieldMode_DeinterlaceFields { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_DeinterlaceMode")]
		NSString DeinterlaceMode { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionProperty_DeinterlaceMode_VerticalFilter")]
		NSString DeinterlaceMode_VerticalFilter { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionProperty_DeinterlaceMode_Temporal")]
		NSString DeinterlaceMode_Temporal { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_ReducedResolutionDecode")]
		NSString ReducedResolutionDecode { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_ReducedCoefficientDecode")]
		NSString ReducedCoefficientDecode { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_ReducedFrameDelivery")]
		NSString ReducedFrameDelivery { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_OnlyTheseFrames")]
		NSString OnlyTheseFrames { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionProperty_OnlyTheseFrames_AllFrames")]
		NSString OnlyTheseFrames_AllFrames { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionProperty_OnlyTheseFrames_NonDroppableFrames")]
		NSString OnlyTheseFrames_NonDroppableFrames { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionProperty_OnlyTheseFrames_IFrames")]
		NSString OnlyTheseFrames_IFrames { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionProperty_OnlyTheseFrames_KeyFrames")]
		NSString OnlyTheseFrames_KeyFrames { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Field ("kVTDecompressionProperty_TemporalLevelLimit")]
		NSString TemporalLevelLimit { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_SuggestedQualityOfServiceTiers")]
		NSString SuggestedQualityOfServiceTiers { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_SupportedPixelFormatsOrderedByQuality")]
		NSString SupportedPixelFormatsOrderedByQuality { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_SupportedPixelFormatsOrderedByPerformance")]
		NSString SupportedPixelFormatsOrderedByPerformance { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_PixelFormatsWithReducedResolutionSupport")]
		NSString PixelFormatsWithReducedResolutionSupport { get; }

		[MacCatalyst (13, 1)]
		[Field ("kVTDecompressionPropertyKey_UsingGPURegistryID")]
		NSString UsingGpuRegistryId { get; }

		//Post-decompression processing

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionPropertyKey_PixelTransferProperties")]
		NSString PixelTransferProperties { get; }

		[iOS (14, 1)]
		[TV (14, 2)]
		[MacCatalyst (14, 1)]
		[Field ("kVTDecompressionPropertyKey_PropagatePerFrameHDRDisplayMetadata")]
		NSString PropagatePerFrameHdrDisplayMetadata { get; }

		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		[Field ("kVTDecompressionPropertyKey_GeneratePerFrameHDRDisplayMetadata")]
		NSString GeneratePerFrameHdrDisplayMetadata { get; }

		[iOS (18, 0), TV (18, 0), MacCatalyst (18, 0), Mac (15, 0)]
		[Field ("kVTDecompressionPropertyKey_AllowBitstreamToChangeFrameDimensions")]
		NSString AllowBitstreamToChangeFrameDimensions { get; }

		/// <summary>Gets the option key for requesting stricter bitstream conformance validation.</summary>
		[iOS (27, 3), TV (27, 3), MacCatalyst (27, 3), Mac (27, 3)]
		[Field ("kVTDecompressionPropertyKey_EnableStrictBitstreamValidation")]
		NSString EnableStrictBitstreamValidation { get; }

		[NoiOS, NoTV, NoMacCatalyst, Mac (15, 0)]
		[Field ("kVTDecompressionPropertyKey_DecoderProducesRAWOutput")]
		NSString DecoderProducesRawOutput { get; }

		[NoiOS, NoTV, NoMacCatalyst, Mac (15, 0)]
		[Field ("kVTDecompressionPropertyKey_RequestRAWOutput")]
		NSString RequestRawWOutput { get; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Field ("kVTDecompressionPropertyKey_RequestedMVHEVCVideoLayerIDs")]
		NSString RequestedMvHevcVideoLayerIds { get; }
	}

	/// <summary>Strongly typed set of options for decompression sessions.</summary>
	/// <remarks>Setters change only this dictionary; they do not make read-only VideoToolbox properties writable.</remarks>
	[MacCatalyst (13, 1)]
	[StrongDictionary ("VTDecompressionPropertyKey")]
	interface VTDecompressionProperties {

		/// <summary>Gets or sets the value indicating whether the decoder and session client share a pixel buffer pool.</summary>
		[Export ("PixelBufferPoolIsShared")]
		bool PixelBufferPoolIsShared { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("OutputPoolRequestedMinimumBufferCount")]
		uint OutputPoolRequestedMinimumBufferCount { get; set; }

		/// <summary>Gets or sets the number of frames reported as being decoded by the decompression session.</summary>
		[Export ("NumberOfFramesBeingDecoded")]
		uint NumberOfFramesBeingDecoded { get; set; }

		/// <summary>Gets or sets the earliest output presentation timestamp of frames being decoded, stored as a CMTime dictionary.</summary>
		[Export ("MinOutputPresentationTimeStampOfFramesBeingDecoded")]
		NSDictionary MinOutputPresentationTimeStampOfFramesBeingDecoded { get; set; }

		/// <summary>Gets or sets the latest output presentation timestamp of frames being decoded, stored as a CMTime dictionary.</summary>
		[Export ("MaxOutputPresentationTimeStampOfFramesBeingDecoded")]
		NSDictionary MaxOutputPresentationTimeStampOfFramesBeingDecoded { get; set; }

		/// <summary>Gets or sets the value reporting whether the content being decoded has dependencies between frames.</summary>
		[Export ("ContentHasInterframeDependencies")]
		bool ContentHasInterframeDependencies { get; set; }

		// Hardware acceleration
		// hardware acceleration is default behavior on iOS.  no opt-in required.

		/// <summary>Gets or sets the value reporting whether the decompression session uses a hardware-accelerated decoder.</summary>
		[Export ("UsingHardwareAcceleratedVideoDecoder")]
		[MacCatalyst (13, 1)]
		bool UsingHardwareAcceleratedVideoDecoder { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Export ("RealTime")]
		bool RealTime { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Export ("MaximizePowerEfficiency")]
		bool MaximizePowerEfficiency { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("ThreadCount")]
		uint ThreadCount { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[StrongDictionary]
		[Export ("ReducedResolutionDecode")]
		VTDecompressionResolutionOptions ReducedResolutionDecode { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("ReducedCoefficientDecode")]
		uint ReducedCoefficientDecode { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("ReducedFrameDelivery")]
		float ReducedFrameDelivery { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Export ("TemporalLevelLimit")]
		int TemporalLevelLimit { get; set; }

		/// <summary>Gets or sets the suggested decoder property dictionaries, ordered from highest to lowest quality of service.</summary>
		[Export ("SuggestedQualityOfServiceTiers")]
		NSDictionary [] SuggestedQualityOfServiceTiers { get; set; }

		/// <summary>Gets or sets the supported pixel formats ordered from highest to lowest quality.</summary>
		[Export ("SupportedPixelFormatsOrderedByQuality")]
		CMPixelFormat [] SupportedPixelFormatsOrderedByQuality { get; set; }

		/// <summary>Gets or sets the supported pixel formats ordered from fastest to slowest decoding.</summary>
		[Export ("SupportedPixelFormatsOrderedByPerformance")]
		CMPixelFormat [] SupportedPixelFormatsOrderedByPerformance { get; set; }

		/// <summary>Gets or sets the pixel formats reported as supporting reduced-resolution decoding.</summary>
		[Export ("PixelFormatsWithReducedResolutionSupport")]
		CMPixelFormat [] PixelFormatsWithReducedResolutionSupport { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Advice ("Use Strongly typed version PixelTransferSettings")]
		[Export ("PixelTransferProperties")]
		NSDictionary PixelTransferProperties { get; set; }

		// VTPixelTransferProperties are available in iOS 9 radar://22614931 https://trello.com/c/bTl6hRu9
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[StrongDictionary]
		[MacCatalyst (13, 1)]
		[Export ("PixelTransferProperties")]
		VTPixelTransferProperties PixelTransferSettings { get; set; }

		/// <summary>Gets or sets the GPU registry identifier reported by the decoder.</summary>
		[MacCatalyst (13, 1)]
		[Export ("UsingGpuRegistryId")]
		uint UsingGpuRegistryId { get; set; }

		[iOS (14, 1)]
		[TV (14, 2)]
		[MacCatalyst (14, 1)]
		[Export ("PropagatePerFrameHdrDisplayMetadata")]
#if XAMCORE_5_0
		bool PropagatePerFrameHdrDisplayMetadata { get; set; }
#else
		bool PropagatePerFrameHhrDisplayMetadata { get; set; }
#endif

		/// <summary>Gets or sets whether to generate per-frame HDR display metadata and attach it to decoded pixel buffers.</summary>
		[Export ("GeneratePerFrameHdrDisplayMetadata")]
		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		bool GeneratePerFrameHdrDisplayMetadata { get; set; }

		/// <summary>Gets or sets whether the bitstream may change the decoded frame dimensions.</summary>
		[Export ("AllowBitstreamToChangeFrameDimensions")]
		[iOS (18, 0), TV (18, 0), MacCatalyst (18, 0), Mac (15, 0)]
		bool AllowBitstreamToChangeFrameDimensions { get; set; }

		/// <summary>Gets or sets whether to request stricter bitstream conformance validation.</summary>
		[Export ("EnableStrictBitstreamValidation")]
		[iOS (27, 3), TV (27, 3), MacCatalyst (27, 3), Mac (27, 3)]
		bool EnableStrictBitstreamValidation { get; set; }

		/// <summary>Gets or sets the value reporting whether the decoder can produce RAW output requiring further processing.</summary>
		[Export ("DecoderProducesRawOutput")]
		[NoiOS, NoTV, NoMacCatalyst, Mac (15, 0)]
		bool DecoderProducesRawOutput { get; set; }

		/// <summary>Gets or sets whether to request unprocessed RAW output from a decoder that supports it.</summary>
		[Export ("RequestRawWOutput")]
		[NoiOS, NoTV, NoMacCatalyst, Mac (15, 0)]
		bool RequestRawWOutput { get; set; }

		/// <summary>Gets or sets the MV-HEVC video layer identifiers requested for decoding.</summary>
		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		[Export ("RequestedMvHevcVideoLayerIds")]
		NSNumber [] RequestedMvHevcVideoLayerIds { get; set; }
	}

	/// <summary>Strongly typed set of options.</summary>
	[MacCatalyst (13, 1)]
	[StrongDictionary ("VTVideoDecoderSpecificationKeys")]
	interface VTVideoDecoderSpecification {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("EnableHardwareAcceleratedVideoDecoder")]
		bool EnableHardwareAcceleratedVideoDecoder { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("RequireHardwareAcceleratedVideoDecoder")]
		bool RequireHardwareAcceleratedVideoDecoder { get; set; }

		/// <summary>Gets or sets the registry identifier of the GPU that must be used for video decoding.</summary>
		[Export ("RequiredDecoderGpuRegistryId")]
		NSNumber RequiredDecoderGpuRegistryId { get; set; }

		/// <summary>Gets or sets the registry identifier of the preferred GPU for video decoding.</summary>
		[Export ("PreferredDecoderGpuRegistryId")]
		NSNumber PreferredDecoderGpuRegistryId { get; set; }
	}

	/// <summary>A class that encapsulates keys necessary by <see cref="VideoToolbox.VTVideoDecoderSpecification" />.</summary>
	[MacCatalyst (13, 1)]
	[Static]
	interface VTVideoDecoderSpecificationKeys {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTVideoDecoderSpecification_EnableHardwareAcceleratedVideoDecoder")]
		NSString EnableHardwareAcceleratedVideoDecoder { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTVideoDecoderSpecification_RequireHardwareAcceleratedVideoDecoder")]
		NSString RequireHardwareAcceleratedVideoDecoder { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTVideoDecoderSpecification_RequiredDecoderGPURegistryID")]
		NSString RequiredDecoderGpuRegistryId { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTVideoDecoderSpecification_PreferredDecoderGPURegistryID")]
		NSString PreferredDecoderGpuRegistryId { get; }
	}

	/// <summary>Strongly typed set of options used by <see cref="VideoToolbox.VTDecompressionProperties.ReducedResolutionDecode" />.</summary>
	[MacCatalyst (13, 1)]
	[StrongDictionary ("VTDecompressionResolutionKeys")]
	interface VTDecompressionResolutionOptions {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("Width")]
		float Width { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("Height")]
		float Height { get; set; }
	}

	/// <summary>A class that encapsulates keys necessary by <see cref="VideoToolbox.VTEncodeFrameOptions" />.</summary>
	[MacCatalyst (13, 1)]
	[Static]
	interface VTDecompressionResolutionKeys {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionResolutionKey_Width")]
		NSString Width { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDecompressionResolutionKey_Height")]
		NSString Height { get; }
	}

	// VTSession.h
	/// <summary>Strongly typed set of options.</summary>
	[MacCatalyst (13, 1)]
	[StrongDictionary ("VTPropertyKeys")]
	interface VTPropertyOptions {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("ShouldBeSerialized")]
		bool ShouldBeSerialized { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("SupportedValueMinimumKey")]
		NSNumber SupportedValueMinimum { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("SupportedValueMaximumKey")]
		NSNumber SupportedValueMaximum { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("SupportedValueListKey")]
		NSNumber [] SupportedValueList { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("DocumentationKey")]
		NSString Documentation { get; set; }
	}

	/// <summary>A class that encapsulates keys necessary by <see cref="VideoToolbox.VTPropertyOptions" />.</summary>
	[MacCatalyst (13, 1)]
	[Static]
	interface VTPropertyKeys {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTPropertyTypeKey")]
		NSString Type { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTPropertyReadWriteStatusKey")]
		NSString ReadWriteStatus { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTPropertyShouldBeSerializedKey")]
		NSString ShouldBeSerialized { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTPropertySupportedValueMinimumKey")]
		NSString SupportedValueMinimumKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTPropertySupportedValueMaximumKey")]
		NSString SupportedValueMaximumKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTPropertySupportedValueListKey")]
		NSString SupportedValueListKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTPropertyDocumentationKey")]
		NSString DocumentationKey { get; }
	}

	/// <summary>A class that encapsulates keys necessary by <see cref="VideoToolbox.VTPropertyType" />.</summary>
	[MacCatalyst (13, 1)]
	[Static]
	interface VTPropertyTypeKeys {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTPropertyType_Boolean")]
		NSString Boolean { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTPropertyType_Enumeration")]
		NSString Enumeration { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTPropertyType_Number")]
		NSString Number { get; }
	}

	/// <summary>A class that encapsulates keys necessary by <see cref="VideoToolbox.VTPropertyOptions.ReadWriteStatus" />.</summary>
	[MacCatalyst (13, 1)]
	[Static]
	interface VTPropertyReadWriteStatusKeys {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTPropertyReadWriteStatus_ReadOnly")]
		NSString ReadOnly { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTPropertyReadWriteStatus_ReadWrite")]
		NSString ReadWrite { get; }
	}

	// VTVideoEncoderList.h
	[MacCatalyst (13, 1)]
	[Static]
	[Internal]
	interface VTVideoEncoderList {
		[Field ("kVTVideoEncoderList_CodecName")]
		NSString CodecName { get; }

		[Field ("kVTVideoEncoderList_CodecType")]
		NSString CodecType { get; }

		[Field ("kVTVideoEncoderList_DisplayName")]
		NSString DisplayName { get; }

		[Field ("kVTVideoEncoderList_EncoderID")]
		NSString EncoderID { get; }

		[Field ("kVTVideoEncoderList_EncoderName")]
		NSString EncoderName { get; }

		[MacCatalyst (13, 1)]
		[Field ("kVTVideoEncoderList_GPURegistryID")]
		NSString GpuRegistryId { get; }

		[MacCatalyst (13, 1)]
		[Field ("kVTVideoEncoderList_SupportedSelectionProperties")]
		NSString SupportedSelectionProperties { get; }

		[MacCatalyst (13, 1)]
		[Field ("kVTVideoEncoderList_PerformanceRating")]
		NSString PerformanceRating { get; }

		[MacCatalyst (13, 1)]
		[Field ("kVTVideoEncoderList_QualityRating")]
		NSString QualityRating { get; }

		[MacCatalyst (13, 1)]
		[Field ("kVTVideoEncoderList_InstanceLimit")]
		NSString InstanceLimit { get; }

		[MacCatalyst (13, 1)]
		[Field ("kVTVideoEncoderList_IsHardwareAccelerated")]
		NSString IsHardwareAccelerated { get; }

		[iOS (14, 2)]
		[TV (14, 2)]
		[MacCatalyst (14, 2)]
		[Field ("kVTVideoEncoderList_SupportsFrameReordering")]
		NSString SupportsFrameReordering { get; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Field ("kVTVideoEncoderListOption_IncludeStandardDefinitionDVEncoders")]
		NSString IncludeStandardDefinitionDVEncoders { get; }

		// VTVideoEncoder.cs should be updated when new constants are added here
		// some are missing https://github.com/dotnet/macios/issues/9904
	}

	// VTMultiPassStorage.h
	/// <summary>A class that encapsulates keys necessary by <see cref="VideoToolbox.VTMultiPassStorageCreationOptions" /></summary>
	[MacCatalyst (13, 1)]
	[Static]
	interface VTMultiPassStorageCreationOptionKeys {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTMultiPassStorageCreationOption_DoNotDelete")]
		NSString DoNotDelete { get; }
	}

	/// <summary>Strongly typed set of options.</summary>
	[MacCatalyst (13, 1)]
	[StrongDictionary ("VTMultiPassStorageCreationOptionKeys")]
	interface VTMultiPassStorageCreationOptions {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("DoNotDelete")]
		bool DoNotDelete { get; set; }
	}

	// VTPixelTransferProperties are available in iOS 9 radar://22614931 https://trello.com/c/bTl6hRu9
	/// <summary>Strongly typed set of options used by <see cref="VideoToolbox.VTDecompressionProperties.PixelTransferSettings" />.</summary>
	[MacCatalyst (13, 1)]
	[StrongDictionary ("VTPixelTransferPropertyKeys")]
	interface VTPixelTransferProperties {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[StrongDictionary]
		[Export ("DestinationCleanAperture")]
		AVVideoCleanApertureSettings DestinationCleanAperture { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[StrongDictionary]
		[Export ("DestinationPixelAspectRatio")]
		AVVideoPixelAspectRatioSettings DestinationPixelAspectRatio { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Export ("DestinationICCProfile")]
		NSData DestinationICCProfile { get; set; }

		[MacCatalyst (13, 1)]
		[Export ("RealTime")]
		bool RealTime { get; set; }
	}

	// VTPixelTransferProperties are available in iOS 9 radar://22614931 https://trello.com/c/bTl6hRu9
	/// <summary>A class that encapsulates keys needed by <see cref="VideoToolbox.VTPixelTransferProperties" />.</summary>
	[MacCatalyst (13, 1)]
	[Static]
	[AdvancedAttribute]
	interface VTPixelTransferPropertyKeys {

		// ScalingMode

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTPixelTransferPropertyKey_ScalingMode")]
		NSString ScalingMode { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTScalingMode_Normal")]
		NSString ScalingMode_Normal { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTScalingMode_CropSourceToCleanAperture")]
		NSString ScalingMode_CropSourceToCleanAperture { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTScalingMode_Letterbox")]
		NSString ScalingMode_Letterbox { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTScalingMode_Trim")]
		NSString ScalingMode_Trim { get; }

		// DestinationCleanAperture

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTPixelTransferPropertyKey_DestinationCleanAperture")]
		NSString DestinationCleanAperture { get; }

		// DestinationCleanAperture

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTPixelTransferPropertyKey_DestinationPixelAspectRatio")]
		NSString DestinationPixelAspectRatio { get; }

		// DownsamplingMode

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTPixelTransferPropertyKey_DownsamplingMode")]
		NSString DownsamplingMode { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDownsamplingMode_Decimate")]
		NSString DownsamplingMode_Decimate { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTDownsamplingMode_Average")]
		NSString DownsamplingMode_Average { get; }

		// DestinationColorPrimaries

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Field ("kVTPixelTransferPropertyKey_DestinationColorPrimaries")]
		NSString DestinationColorPrimaries { get; }

		// DestinationColorPrimaries

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Field ("kVTPixelTransferPropertyKey_DestinationTransferFunction")]
		NSString DestinationTransferFunction { get; }

		// DestinationICCProfile

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[Field ("kVTPixelTransferPropertyKey_DestinationICCProfile")]
		NSString DestinationICCProfile { get; }

		// DestinationYCbCrMatrix

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kVTPixelTransferPropertyKey_DestinationYCbCrMatrix")]
		NSString DestinationYCbCrMatrix { get; }

		[MacCatalyst (13, 1)]
		[Field ("kVTPixelTransferPropertyKey_RealTime")]
		NSString RealTime { get; }
	}

	[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
	[StrongDictionary ("VTPixelRotationPropertyKeys")]
	interface VTPixelRotationProperties {
		[Export ("FlipHorizontalOrientation")]
		bool FlipHorizontalOrientation { get; set; }

		[Export ("FlipVerticalOrientation")]
		bool FlipVerticalOrientation { get; set; }
	}

	[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
	[Static]
	[Advanced]
	interface VTPixelRotationPropertyKeys {

		// Rotation

		[Field ("kVTPixelRotationPropertyKey_Rotation")]
		NSString Rotation { get; }

		// FlipHorizontalOrientation

		[Field ("kVTPixelRotationPropertyKey_FlipHorizontalOrientation")]
		NSString FlipHorizontalOrientation { get; }

		// FlipVerticalOrientation

		[Field ("kVTPixelRotationPropertyKey_FlipVerticalOrientation")]
		NSString FlipVerticalOrientation { get; }
	}

	/// <summary>Enumerates the HDR formats for which per-frame metadata can be generated.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	public enum VTHdrPerFrameMetadataGenerationHdrFormatType {
		/// <summary>Dolby Vision.</summary>
		[Field ("kVTHDRPerFrameMetadataGenerationHDRFormatType_DolbyVision")]
		DolbyVision,
	}

	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[Static]
	interface VTHdrPerFrameMetadataGenerationOptionsKey {
		[Field ("kVTHDRPerFrameMetadataGenerationOptionsKey_HDRFormats")]
		NSString HdrFormats { get; }

	}

	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[StrongDictionary ("VTHdrPerFrameMetadataGenerationOptionsKey")]
	interface VTHdrPerFrameMetadataGenerationOptions {
		[Export ("HdrFormats")]
		VTHdrPerFrameMetadataGenerationHdrFormatType HdrFormats { get; set; }
	}

	[NoTV, NoiOS, NoMacCatalyst, Mac (15, 0)]
	[Static]
	interface VTExtensionPropertiesKey {
		[Field ("kVTExtensionProperties_ExtensionIdentifierKey")]
		NSString ExtensionIdentifier { get; }

		[Field ("kVTExtensionProperties_ExtensionNameKey")]
		NSString ExtensionName { get; }

		[Field ("kVTExtensionProperties_ContainingBundleNameKey")]
		NSString ContainingBundleName { get; }

		[Field ("kVTExtensionProperties_ExtensionURLKey")]
		NSString ExtensionUrl { get; }

		[Field ("kVTExtensionProperties_ContainingBundleURLKey")]
		NSString ContainingBundleUrl { get; }

		[Field ("kVTExtensionProperties_CodecNameKey")]
		NSString CodecName { get; }
	}

	[NoTV, NoiOS, NoMacCatalyst, Mac (15, 0)]
	[StrongDictionary ("VTExtensionPropertiesKey")]
	interface VTDecoderExtensionProperties {
		[Export ("ExtensionIdentifier")]
		string ExtensionIdentifier { get; set; }

		[Export ("ExtensionName")]
		string ExtensionName { get; set; }

		[Export ("ContainingBundleName")]
		string ContainingBundleName { get; set; }

		[Export ("ExtensionUrl")]
		NSUrl ExtensionUrl { get; set; }

		[Export ("ContainingBundleUrl")]
		NSUrl ContainingBundleUrl { get; set; }

		[Export ("CodecName")]
		string CodecName { get; set; }
	}

	[NoTV, NoiOS, NoMacCatalyst, Mac (15, 0)]
	[Static]
	interface VTRawProcessingParameterKey {
		[Field ("kVTRAWProcessingParameter_Key")]
		NSString Key { get; }

		[Field ("kVTRAWProcessingParameter_Name")]
		NSString Name { get; }

		[Field ("kVTRAWProcessingParameter_Description")]
		NSString Description { get; }

		[Field ("kVTRAWProcessingParameter_Enabled")]
		NSString Enabled { get; }

		[Field ("kVTRAWProcessingParameter_ValueType")]
		NSString ValueType { get; }

		[Field ("kVTRAWProcessingParameter_ListArray")]
		NSString ListArray { get; }

		[Field ("kVTRAWProcessingParameter_SubGroup")]
		NSString SubGroup { get; }

		[Field ("kVTRAWProcessingParameter_MaximumValue")]
		NSString MaximumValue { get; }

		[Field ("kVTRAWProcessingParameter_MinimumValue")]
		NSString MinimumValue { get; }

		[Field ("kVTRAWProcessingParameter_InitialValue")]
		NSString InitialValue { get; }

		[Field ("kVTRAWProcessingParameter_NeutralValue")]
		NSString NeutralValue { get; }

		[Field ("kVTRAWProcessingParameter_CameraValue")]
		NSString CameraValue { get; }

		[Field ("kVTRAWProcessingParameter_CurrentValue")]
		NSString CurrentValue { get; }
	}

	[NoTV, NoiOS, NoMacCatalyst, Mac (15, 0)]
	[Static]
	interface VTRawProcessingParameterListElementKey {
		[Field ("kVTRAWProcessingParameterListElement_Label")]
		NSString Label { get; }

		[Field ("kVTRAWProcessingParameterListElement_Description")]
		NSString Description { get; }

		[Field ("kVTRAWProcessingParameterListElement_ListElementID")]
		NSString ListElementId { get; }
	}

	[NoTV, NoiOS, NoMacCatalyst, Mac (15, 0)]
	[StrongDictionary ("VTRawProcessingParameterListElementKey")]
	interface VTRawProcessingParametersListElement {
		[Export ("Label")]
		string Label { get; set; }

		[Export ("Description")]
		string Description { get; set; }

		[Export ("ListElementId")]
		nint ListElementId { get; set; }
	}

	[NoTV, NoiOS, NoMacCatalyst, Mac (15, 0)]
	[Static]
	interface VTRawProcessingParameterValueTypeKey {
		[Field ("kVTRAWProcessingParameterValueType_Boolean")]
		NSString Boolean { get; }

		[Field ("kVTRAWProcessingParameterValueType_Integer")]
		NSString Integer { get; }

		[Field ("kVTRAWProcessingParameterValueType_Float")]
		NSString Float { get; }

		[Field ("kVTRAWProcessingParameterValueType_List")]
		NSString List { get; }

		[Field ("kVTRAWProcessingParameterValueType_SubGroup")]
		NSString SubGroup { get; }
	}

	[NoTV, NoiOS, NoMacCatalyst, Mac (15, 0)]
	[StrongDictionary ("VTRawProcessingParameterValueTypeKey")]
	interface VTRawProcessingParameterValueType {
		[Export ("Boolean")]
		bool Boolean { get; set; }

		[Export ("Integer")]
		int Integer { get; set; }

		[Export ("Float")]
		float Float { get; set; }

		[Export ("List")]
		NSObject [] List { get; set; }

		[Export ("SubGroup")]
		NSDictionary SubGroup { get; set; }
	}

	[NoTV, NoiOS, NoMacCatalyst, Mac (15, 0)]
	[StrongDictionary ("VTRawProcessingParameterKey")]
	interface VTRawProcessingParameters {
		[Export ("Key")]
		string Key { get; set; }

		[Export ("Name")]
		string Name { get; set; }

		[Export ("Description")]
		string Description { get; set; }

		[Export ("Enabled")]
		bool Enabled { get; set; }

		[Export ("ValueType")]
		VTRawProcessingParameterValueType ValueType { get; set; }

		// FIXME: Generated code doesn't compile
		// [Export ("ListArray")]
		// VTRawProcessingParametersListElement [] ListArray { get; set; }

		// FIXME: Generated code doesn't compile
		// [Export ("SubGroup")]
		// VTRawProcessingParameters[] SubGroup { get; set; }

		[Export ("MaximumValue")]
		NSObject MaximumValue { get; set; }

		[Export ("MinimumValue")]
		NSObject MinimumValue { get; set; }

		[Export ("InitialValue")]
		NSObject InitialValue { get; set; }

		[Export ("NeutralValue")]
		NSObject NeutralValue { get; set; }

		[Export ("CameraValue")]
		NSObject CameraValue { get; set; }

		[Export ("CurrentValue")]
		NSObject CurrentValue { get; set; }
	}

	[NoTV, NoiOS, NoMacCatalyst, Mac (15, 0)]
	[Static]
	interface VTRawProcessingPropertyKey {
		[Field ("kVTRAWProcessingPropertyKey_MetalDeviceRegistryID")]
		NSString MetalDeviceRegistryId { get; }

		[Field ("kVTRAWProcessingPropertyKey_OutputColorAttachments")]
		NSString OutputColorAttachments { get; }

		[Mac (26, 0)]
		[Field ("kVTRAWProcessingPropertyKey_MetadataForSidecarFile")]
		NSString MetadataForSidecarFile { get; }
	}

	[NoTV, NoiOS, NoMacCatalyst, Mac (15, 0)]
	[StrongDictionary ("VTRawProcessingPropertyKey", Suffix = "")]
	interface VTRawProcessingProperty {
		ulong MetalDeviceRegistryId { get; set; }

		/// <summary>Gets or sets the dictionary of color attachments reported for the RAW processor's output pixel buffers.</summary>
		NSDictionary OutputColorAttachments { get; set; }

		/// <summary>Gets or sets the RAW processor's processing metadata, formatted as the complete contents of a sidecar file.</summary>
		[Mac (26, 0)]
		NSData MetadataForSidecarFile { get; set; }
	}

	[MacCatalyst (13, 1)]
	[StrongDictionary ("VTSampleAttachmentKey", Suffix = "")]
	interface VTSampleAttachments {
		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		NSNumber RequireLtrAcknowledgementToken { get; set; }

		/// <summary>Gets or sets the quality metrics attached to an encoded sample.</summary>
		[iOS (17, 4), TV (17, 4), Mac (14, 4), MacCatalyst (17, 4)]
		VTSampleAttachmentQualityMetrics QualityMetrics { get; set; }
	}

	[StrongDictionary ("VTSampleAttachmentQualityMetricsKey", Suffix = "")]
	[iOS (17, 4), TV (17, 4), Mac (14, 4), MacCatalyst (17, 4)]
	interface VTSampleAttachmentQualityMetrics {
		// This can be either CFNumber or CFArray, so we have to bind it as NSObject
		/// <summary>Gets or sets the encoded luma channel's mean squared error.</summary>
		/// <value>A number for single-view video, or an array of numbers containing one value per view for multiview video.</value>
		NSObject LumaMeanSquaredError { get; set; }

		// This can be either CFNumber or CFArray, so we have to bind it as NSObject
		/// <summary>Gets or sets the encoded blue chroma channel's mean squared error.</summary>
		/// <value>A number for single-view video, or an array of numbers containing one value per view for multiview video.</value>
		NSObject ChromaBlueMeanSquaredError { get; set; }

		// This can be either CFNumber or CFArray, so we have to bind it as NSObject
		/// <summary>Gets or sets the string stored for the encoded red chroma channel's mean squared error entry.</summary>
		NSString ChromaRedMeanSquaredError { get; set; }
	}

	[MacCatalyst (26, 0), TV (26, 0), iOS (26, 0), Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	interface VTFrameProcessor {
		[Export ("startSessionWithConfiguration:error:")]
		bool StartSession (IVTFrameProcessorConfiguration configuration, [NullAllowed] out NSError error);

		[Export ("processWithParameters:error:")]
		bool Process (IVTFrameProcessorParameters parameters, [NullAllowed] out NSError error);

		[Async]
		[Export ("processWithParameters:completionHandler:")]
		void Process (IVTFrameProcessorParameters parameters, VTFrameProcessorProcessHandler completionHandler);

		[MacCatalyst (26, 0), TV (26, 0), iOS (26, 0), Mac (26, 0)]
		[Export ("processWithParameters:frameOutputHandler:")]
		void Process (IVTFrameProcessorParameters parameters, VTFrameProcessorProcessFrameOutputHandler frameOutputHandler);

		[Export ("processWithCommandBuffer:parameters:")]
		void Process (IMTLCommandBuffer commandBuffer, IVTFrameProcessorParameters parameters);

		[Export ("endSession")]
		void EndSession ();
	}

	delegate void VTFrameProcessorProcessHandler (IVTFrameProcessorParameters parameters, [NullAllowed] NSError error);
	delegate void VTFrameProcessorProcessFrameOutputHandler (IVTFrameProcessorParameters parameters, CMTime presentationTimeStamp, bool isFinalOutput, [NullAllowed] NSError error);

	[MacCatalyst (26, 0), TV (26, 0), iOS (26, 0), Mac (15, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface VTFrameProcessorConfiguration {
#if !XAMCORE_5_0
		[NoMacCatalyst, NoTV, NoiOS]
		[Deprecated (PlatformName.MacCatalyst, 26, 0, "Use 'Supported' instead.")]
		[Static, Abstract]
		[Export ("processorSupported")]
		bool ProcessorSupported { get; }
#endif

		[Abstract]
		[Export ("frameSupportedPixelFormats")]
		NSNumber [] WeakFrameSupportedPixelFormats { get; }

		CVPixelFormatType [] FrameSupportedPixelFormats {
			[Wrap ("Array.ConvertAll (this.WeakFrameSupportedPixelFormats, (v) => (CVPixelFormatType) v.UInt32Value);")]
			get;
		}

		[Abstract]
		[Export ("sourcePixelBufferAttributes")]
		NSDictionary WeakSourcePixelBufferAttributes { get; }

		[Wrap ("WeakSourcePixelBufferAttributes")]
		CVPixelBufferAttributes SourcePixelBufferAttributes { get; }

		[Abstract]
		[Export ("destinationPixelBufferAttributes")]
		NSDictionary WeakDestinationPixelBufferAttributes { get; }

		[Wrap ("WeakDestinationPixelBufferAttributes")]
		CVPixelBufferAttributes DestinationPixelBufferAttributes { get; }

		[Export ("nextFrameCount")]
		nint NextFrameCount { get; }

		[Export ("previousFrameCount")]
		nint PreviousFrameCount { get; }

		[Static]
		[Export ("maximumDimensions")]
		CMVideoDimensions MaximumDimensions { get; }

		[Static]
		[Export ("minimumDimensions")]
		CMVideoDimensions MinimumDimensions { get; }
	}

	interface IVTFrameProcessorConfiguration { }

	/// <summary>Enumerates the errors of a frame processor.</summary>
	[MacCatalyst (18, 4), TV (26, 0), iOS (26, 0), Mac (15, 4)]
	[ErrorDomain ("VTFrameProcessorErrorDomain")] // this field is only available in Mac Catalyst for Mac Catalyst 26+
	[Native]
	public enum VTFrameProcessorError : long {
		/// <summary>An unknown error occurred.</summary>
		UnknownError = -19730,
		/// <summary>The resolution isn't supported.</summary>
		UnsupportedResolution = -19731,
		/// <summary>The session hasn't been started.</summary>
		SessionNotStarted = -19732,
		/// <summary>The session is already active.</summary>
		SessionAlreadyActive = -19733,
		/// <summary>A fatal error occurred.</summary>
		FatalError = -19734,
		/// <summary>An error occurred in the session.</summary>
		SessionLevelError = -19735,
		/// <summary>Initialization failed.</summary>
		InitializationFailed = -19736,
		/// <summary>The input isn't supported.</summary>
		UnsupportedInput = -19737,
		/// <summary>Memory allocation failed.</summary>
		MemoryAllocationFailure = -19738,
		/// <summary>The revision isn't supported.</summary>
		RevisionNotSupported = -19739,
		/// <summary>An error occurred while processing a frame.</summary>
		ProcessingError = -19740,
		/// <summary>A parameter is invalid.</summary>
		InvalidParameterError = -19741,
		/// <summary>The frame timing is invalid.</summary>
		InvalidFrameTiming = -19742,
		/// <summary>Downloading an asset failed.</summary>
		AssetDownloadFailed = -19743,
	}

	[MacCatalyst (26, 0), TV (26, 0), iOS (26, 0), Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface VTFrameProcessorFrame {
		[Export ("initWithBuffer:presentationTimeStamp:")]
		NativeHandle Constructor (CVPixelBuffer buffer, CMTime presentationTimeStamp);

		[Export ("buffer")]
		CVPixelBuffer Buffer { get; }

		[Export ("presentationTimeStamp")]
		CMTime PresentationTimeStamp { get; }
	}

	[MacCatalyst (26, 0), TV (26, 0), iOS (26, 0), Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface VTFrameProcessorOpticalFlow {
		[Export ("initWithForwardFlow:backwardFlow:")]
		NativeHandle Constructor (CVPixelBuffer forwardFlow, CVPixelBuffer backwardFlow);

		[Export ("forwardFlow")]
		CVPixelBuffer ForwardFlow { get; }

		[Export ("backwardFlow")]
		CVPixelBuffer BackwardFlow { get; }
	}

	[MacCatalyst (26, 0), TV (26, 0), iOS (26, 0), Mac (15, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface VTFrameProcessorParameters {
		[Abstract]
		[Export ("sourceFrame")]
		VTFrameProcessorFrame SourceFrame { get; }

		[MacCatalyst (26, 0), TV (26, 0), iOS (26, 0), Mac (26, 0)]
		[Export ("destinationFrame")]
		VTFrameProcessorFrame DestinationFrame { get; }

		[MacCatalyst (26, 0), TV (26, 0), iOS (26, 0), Mac (26, 0)]
		[Export ("destinationFrames")]
		VTFrameProcessorFrame [] DestinationFrames { get; }
	}

	interface IVTFrameProcessorParameters { }

	/// <summary>Enumerates the quality priorities of frame rate conversion.</summary>
	[MacCatalyst (18, 4), NoTV, iOS (26, 0), Mac (15, 4)]
	[Native]
	public enum VTFrameRateConversionConfigurationQualityPrioritization : long {
		/// <summary>A balance between speed and quality.</summary>
		Normal = 1,
		/// <summary>Prioritize quality.</summary>
		Quality = 2,
	}

	/// <summary>Enumerates the revisions of the frame rate conversion algorithm.</summary>
	[MacCatalyst (18, 4), NoTV, iOS (26, 0), Mac (15, 4)]
	[Native]
	public enum VTFrameRateConversionConfigurationRevision : long {
		/// <summary>The first revision.</summary>
		Revision1 = 1,
	}

	/// <summary>Enumerates the order in which frames are submitted for frame rate conversion.</summary>
	[MacCatalyst (18, 4), NoTV, iOS (26, 0), Mac (15, 4)]
	[Native]
	public enum VTFrameRateConversionParametersSubmissionMode : long {
		/// <summary>Frames are submitted in any order.</summary>
		Random = 1,
		/// <summary>Frames are submitted in sequential order.</summary>
		Sequential = 2,
		/// <summary>Frames are submitted in sequential order, and the reference frames don't change.</summary>
		SequentialReferencesUnchanged = 3,
	}

	[UnsupportedSimulator ("ios")]
	[UnsupportedSimulator ("tvos")]
	[MacCatalyst (18, 4), NoTV, iOS (26, 0), Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface VTFrameRateConversionConfiguration : VTFrameProcessorConfiguration {
		[Export ("initWithFrameWidth:frameHeight:usePrecomputedFlow:qualityPrioritization:revision:")]
		NativeHandle Constructor (nint frameWidth, nint frameHeight, bool usePrecomputedFlow, VTFrameRateConversionConfigurationQualityPrioritization qualityPrioritization, VTFrameRateConversionConfigurationRevision revision);

		[Export ("frameWidth")]
		nint FrameWidth { get; }

		[Export ("frameHeight")]
		nint FrameHeight { get; }

		[Export ("usePrecomputedFlow")]
		bool UsePrecomputedFlow { get; }

		[Export ("qualityPrioritization")]
		VTFrameRateConversionConfigurationQualityPrioritization QualityPrioritization { get; }

		[Export ("revision")]
		VTFrameRateConversionConfigurationRevision Revision { get; }

		[Static]
		[Export ("supportedRevisions")]
		NSIndexSet WeakSupportedRevisions { get; }

		[Static]
		[Wrap ("WeakSupportedRevisions.ToInt64EnumHashSet<VTFrameRateConversionConfigurationRevision> ()")]
		HashSet<VTFrameRateConversionConfigurationRevision> SupportedRevisions { get; }

		[Static]
		[Export ("defaultRevision")]
		VTFrameRateConversionConfigurationRevision DefaultRevision { get; }

		[MacCatalyst (26, 0), iOS (26, 0), Mac (26, 0)]
		[Static]
		[Export ("supported")]
		bool Supported { [Bind ("isSupported")] get; }
	}

	[UnsupportedSimulator ("ios")]
	[UnsupportedSimulator ("tvos")]
	[MacCatalyst (18, 4), NoTV, iOS (26, 0), Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface VTFrameRateConversionParameters : VTFrameProcessorParameters {
		[Export ("initWithSourceFrame:nextFrame:opticalFlow:interpolationPhase:submissionMode:destinationFrames:")]
		NativeHandle Constructor (VTFrameProcessorFrame sourceFrame, VTFrameProcessorFrame nextFrame, [NullAllowed] VTFrameProcessorOpticalFlow opticalFlow, NSNumber [] interpolationPhase, VTFrameRateConversionParametersSubmissionMode submissionMode, VTFrameProcessorFrame [] destinationFrame);

		[NullAllowed, Export ("nextFrame")]
		VTFrameProcessorFrame NextFrame { get; }

		[NullAllowed, Export ("opticalFlow")]
		VTFrameProcessorOpticalFlow OpticalFlow { get; }

		[BindAs (typeof (float []))]
		[Export ("interpolationPhase")]
		NSNumber [] InterpolationPhase { get; }

		[Export ("submissionMode")]
		VTFrameRateConversionParametersSubmissionMode SubmissionMode { get; }
	}

	/// <summary>Enumerates the quality priorities of motion blur.</summary>
	[MacCatalyst (18, 4), NoTV, iOS (26, 0), Mac (15, 4)]
	[Native]
	public enum VTMotionBlurConfigurationQualityPrioritization : long {
		/// <summary>A balance between speed and quality.</summary>
		Normal = 1,
		/// <summary>Prioritize quality.</summary>
		Quality = 2,
	}

	/// <summary>Enumerates the revisions of the motion blur algorithm.</summary>
	[MacCatalyst (18, 4), NoTV, iOS (26, 0), Mac (15, 4)]
	[Native]
	public enum VTMotionBlurConfigurationRevision : long {
		/// <summary>The first revision.</summary>
		Revision1 = 1,
	}

	/// <summary>Enumerates the order in which frames are submitted for motion blur.</summary>
	[MacCatalyst (18, 4), NoTV, iOS (26, 0), Mac (15, 4)]
	[Native]
	public enum VTMotionBlurParametersSubmissionMode : long {
		/// <summary>Frames are submitted in any order.</summary>
		Random = 1,
		/// <summary>Frames are submitted in sequential order.</summary>
		Sequential = 2,
	}

	[UnsupportedSimulator ("ios")]
	[UnsupportedSimulator ("tvos")]
	[MacCatalyst (26, 0), NoTV, iOS (26, 0), Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface VTMotionBlurConfiguration : VTFrameProcessorConfiguration {
		[Export ("initWithFrameWidth:frameHeight:usePrecomputedFlow:qualityPrioritization:revision:")]
		NativeHandle Constructor (nint frameWidth, nint frameHeight, bool usePrecomputedFlow, VTMotionBlurConfigurationQualityPrioritization qualityPrioritization, VTMotionBlurConfigurationRevision revision);

		[Export ("frameWidth")]
		nint FrameWidth { get; }

		[Export ("frameHeight")]
		nint FrameHeight { get; }

		[Export ("usePrecomputedFlow")]
		bool UsePrecomputedFlow { get; }

		[Export ("qualityPrioritization")]
		VTMotionBlurConfigurationQualityPrioritization QualityPrioritization { get; }

		[Export ("revision")]
		VTMotionBlurConfigurationRevision Revision { get; }

		[Static]
		[Export ("supportedRevisions")]
		NSIndexSet WeakSupportedRevisions { get; }

		[Static]
		[Wrap ("WeakSupportedRevisions.ToInt64EnumHashSet<VTMotionBlurConfigurationRevision> ()")]
		HashSet<VTMotionBlurConfigurationRevision> SupportedRevisions { get; }

		[Static]
		[Export ("defaultRevision")]
		VTMotionBlurConfigurationRevision DefaultRevision { get; }

		[MacCatalyst (26, 0), iOS (26, 0), Mac (26, 0)]
		[Static]
		[Export ("supported")]
		bool Supported { [Bind ("isSupported")] get; }
	}

	[UnsupportedSimulator ("ios")]
	[UnsupportedSimulator ("tvos")]
	[MacCatalyst (26, 0), NoTV, iOS (26, 0), Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface VTMotionBlurParameters : VTFrameProcessorParameters {
		[Export ("initWithSourceFrame:nextFrame:previousFrame:nextOpticalFlow:previousOpticalFlow:motionBlurStrength:submissionMode:destinationFrame:")]
		NativeHandle Constructor (VTFrameProcessorFrame sourceFrame, [NullAllowed] VTFrameProcessorFrame nextFrame, [NullAllowed] VTFrameProcessorFrame previousFrame, [NullAllowed] VTFrameProcessorOpticalFlow nextOpticalFlow, [NullAllowed] VTFrameProcessorOpticalFlow previousOpticalFlow, nint motionBlurStrength, VTMotionBlurParametersSubmissionMode submissionMode, VTFrameProcessorFrame destinationFrame);

		[NullAllowed, Export ("nextFrame")]
		VTFrameProcessorFrame NextFrame { get; }

		[NullAllowed, Export ("previousFrame")]
		VTFrameProcessorFrame PreviousFrame { get; }

		[NullAllowed, Export ("nextOpticalFlow")]
		VTFrameProcessorOpticalFlow NextOpticalFlow { get; }

		[NullAllowed, Export ("previousOpticalFlow")]
		VTFrameProcessorOpticalFlow PreviousOpticalFlow { get; }

		[Export ("motionBlurStrength")]
		nint MotionBlurStrength { get; }

		[Export ("submissionMode")]
		VTMotionBlurParametersSubmissionMode SubmissionMode { get; }
	}

	/// <summary>Enumerates the quality priorities of optical flow.</summary>
	[MacCatalyst (18, 4), NoTV, iOS (26, 0), Mac (15, 4)]
	[Native]
	public enum VTOpticalFlowConfigurationQualityPrioritization : long {
		/// <summary>A balance between speed and quality.</summary>
		Normal = 1,
		/// <summary>Prioritize quality.</summary>
		Quality = 2,
	}

	/// <summary>Enumerates the revisions of the optical flow algorithm.</summary>
	[MacCatalyst (18, 4), NoTV, iOS (26, 0), Mac (15, 4)]
	[Native]
	public enum VTOpticalFlowConfigurationRevision : long {
		/// <summary>The first revision.</summary>
		Revision1 = 1,
	}

	/// <summary>Enumerates the order in which frames are submitted for optical flow.</summary>
	[MacCatalyst (18, 4), NoTV, iOS (26, 0), Mac (15, 4)]
	[Native]
	public enum VTOpticalFlowParametersSubmissionMode : long {
		/// <summary>Frames are submitted in any order.</summary>
		Random = 1,
		/// <summary>Frames are submitted in sequential order.</summary>
		Sequential = 2,
	}

	[UnsupportedSimulator ("ios")]
	[UnsupportedSimulator ("tvos")]
	[MacCatalyst (26, 0), NoTV, iOS (26, 0), Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface VTOpticalFlowConfiguration : VTFrameProcessorConfiguration {
		[Export ("initWithFrameWidth:frameHeight:qualityPrioritization:revision:")]
		NativeHandle Constructor (nint frameWidth, nint frameHeight, VTOpticalFlowConfigurationQualityPrioritization qualityPrioritization, VTOpticalFlowConfigurationRevision revision);

		[Export ("frameWidth")]
		nint FrameWidth { get; }

		[Export ("frameHeight")]
		nint FrameHeight { get; }

		[Export ("qualityPrioritization")]
		VTOpticalFlowConfigurationQualityPrioritization QualityPrioritization { get; }

		[Export ("revision")]
		VTOpticalFlowConfigurationRevision Revision { get; }

		[Static]
		[Export ("supportedRevisions")]
		NSIndexSet WeakSupportedRevisions { get; }

		[Static]
		[Wrap ("WeakSupportedRevisions.ToInt64EnumHashSet<VTOpticalFlowConfigurationRevision> ()")]
		HashSet<VTOpticalFlowConfigurationRevision> SupportedRevisions { get; }

		[Static]
		[Export ("defaultRevision")]
		VTOpticalFlowConfigurationRevision DefaultRevision { get; }

		[MacCatalyst (26, 0), NoTV, iOS (26, 0), Mac (26, 0)]
		[Static]
		[Export ("supported")]
		bool Supported { [Bind ("isSupported")] get; }
	}

	[UnsupportedSimulator ("ios")]
	[UnsupportedSimulator ("tvos")]
	[MacCatalyst (26, 0), NoTV, iOS (26, 0), Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface VTOpticalFlowParameters : VTFrameProcessorParameters {
		[Export ("initWithSourceFrame:nextFrame:submissionMode:destinationOpticalFlow:")]
		NativeHandle Constructor (VTFrameProcessorFrame sourceFrame, VTFrameProcessorFrame nextFrame, VTOpticalFlowParametersSubmissionMode submissionMode, VTFrameProcessorOpticalFlow destinationOpticalFlow);

		[Export ("nextFrame")]
		VTFrameProcessorFrame NextFrame { get; }

		[Export ("submissionMode")]
		VTOpticalFlowParametersSubmissionMode SubmissionMode { get; }

		[Export ("destinationOpticalFlow")]
		VTFrameProcessorOpticalFlow DestinationOpticalFlow { get; }
	}

	[UnsupportedSimulator ("ios")]
	[UnsupportedSimulator ("tvos")]
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface VTLowLatencyFrameInterpolationConfiguration : VTFrameProcessorConfiguration {
		/// <summary>Create a new <see cref="VTLowLatencyFrameInterpolationConfiguration" /> instance, specifying the number of interpolated frames.</summary>
		/// <param name="frameWidth">The frame width for the new <see cref="VTLowLatencyFrameInterpolationConfiguration" /> instance.</param>
		/// <param name="frameHeight">The frame height for the new <see cref="VTLowLatencyFrameInterpolationConfiguration" /> instance.</param>
		/// <param name="numberOfInterpolatedFrames">The number of interpolated frames for the new <see cref="VTLowLatencyFrameInterpolationConfiguration" /> instance.</param>
		/// <returns>A new <see cref="VTLowLatencyFrameInterpolationConfiguration" /> instance.</returns>
		[FactoryMethod]
		[Export ("initWithFrameWidth:frameHeight:numberOfInterpolatedFrames:")]
		NativeHandle CreateWithNumberOfInterpolatedFrames (nint frameWidth, nint frameHeight, nint numberOfInterpolatedFrames);

		/// <summary>Create a new <see cref="VTLowLatencyFrameInterpolationConfiguration" /> instance, specifying the spatial scale factor.</summary>
		/// <param name="frameWidth">The frame width for the new <see cref="VTLowLatencyFrameInterpolationConfiguration" /> instance.</param>
		/// <param name="frameHeight">The frame height for the new <see cref="VTLowLatencyFrameInterpolationConfiguration" /> instance.</param>
		/// <param name="spatialScaleFactor">The spatial scale factor for the new <see cref="VTLowLatencyFrameInterpolationConfiguration" /> instance.</param>
		/// <returns>A new <see cref="VTLowLatencyFrameInterpolationConfiguration" /> instance.</returns>
		[FactoryMethod]
		[Export ("initWithFrameWidth:frameHeight:spatialScaleFactor:")]
		NativeHandle CreateWithSpatialScaleFactor (nint frameWidth, nint frameHeight, nint spatialScaleFactor);

		[Export ("frameWidth")]
		nint FrameWidth { get; }

		[Export ("frameHeight")]
		nint FrameHeight { get; }

		[Export ("spatialScaleFactor")]
		nint SpatialScaleFactor { get; }

		[Export ("numberOfInterpolatedFrames")]
		nint NumberOfInterpolatedFrames { get; }

		[Static]
		[Export ("supported")]
		bool Supported { [Bind ("isSupported")] get; }

		[TV (27, 0), MacCatalyst (27, 0), Mac (27, 0), iOS (27, 0)]
		[Static]
		[Export ("maximumDimensionForSpatialScaleFactor:")]
		nint GetMaximumDimension (nint spatialScaleFactor);

		[TV (27, 0), MacCatalyst (27, 0), Mac (27, 0), iOS (27, 0)]
		[Static]
		[Export ("maximumPixelCountForSpatialScaleFactor:")]
		nint GetMaximumPixelCount (nint spatialScaleFactor);
	}

	[UnsupportedSimulator ("ios")]
	[UnsupportedSimulator ("tvos")]
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface VTLowLatencyFrameInterpolationParameters : VTFrameProcessorParameters {
		[Export ("initWithSourceFrame:previousFrame:interpolationPhase:destinationFrames:")]
		NativeHandle Constructor (VTFrameProcessorFrame sourceFrame, VTFrameProcessorFrame previousFrame, [BindAs (typeof (float []))] NSNumber [] interpolationPhase, VTFrameProcessorFrame [] destinationFrames);

		[Export ("previousFrame")]
		VTFrameProcessorFrame PreviousFrame { get; }

		[Export ("interpolationPhase")]
		[BindAs (typeof (float []))]
		NSNumber [] InterpolationPhase { get; }
	}

	[UnsupportedSimulator ("ios")]
	[UnsupportedSimulator ("tvos")]
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface VTLowLatencySuperResolutionScalerConfiguration : VTFrameProcessorConfiguration {
		[Export ("initWithFrameWidth:frameHeight:scaleFactor:")]
		NativeHandle Constructor (nint frameWidth, nint frameHeight, float scaleFactor);

		[Export ("frameWidth")]
		nint FrameWidth { get; }

		[Export ("frameHeight")]
		nint FrameHeight { get; }

		[Export ("scaleFactor")]
		float ScaleFactor { get; }

		[Static]
		[Export ("supported")]
		bool Supported { [Bind ("isSupported")] get; }

		/// <summary>Gets the spatial scale factors supported by the low-latency super-resolution scaler.</summary>
		[TV (27, 0), MacCatalyst (27, 0), Mac (27, 0), iOS (27, 0)]
		[Static]
		[Export ("supportedScaleFactors")]
		[BindAs (typeof (float []))]
		NSNumber [] SupportedScaleFactors { get; }

#if XAMCORE_5_0
		/// <summary>Gets the supported spatial scale factors for the specified source-frame dimensions.</summary>
		/// <param name="frameWidth">The source-frame width.</param>
		/// <param name="frameHeight">The source-frame height.</param>
		/// <returns>The supported spatial scale factors, or an empty array if the dimensions are unsupported.</returns>
		[Static]
		[Export ("supportedScaleFactorsForFrameWidth:frameHeight:")]
		[return: BindAs (typeof (float []))]
		NSNumber [] GetSupportedScaleFactors (nint frameWidth, nint frameHeight);
#else
		/// <summary>Gets the supported spatial scale factors as native number objects for the specified source-frame dimensions.</summary>
		/// <param name="frameWidth">The source-frame width.</param>
		/// <param name="frameHeight">The source-frame height.</param>
		/// <returns>The supported spatial scale factors as native number objects, or an empty array if the dimensions are unsupported.</returns>
		[Static]
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Export ("supportedScaleFactorsForFrameWidth:frameHeight:")]
		NSNumber [] GetWeakSupportedScaleFactors (nint frameWidth, nint frameHeight);

		/// <summary>Gets the supported spatial scale factors for the specified source-frame dimensions.</summary>
		/// <param name="frameWidth">The source-frame width.</param>
		/// <param name="frameHeight">The source-frame height.</param>
		/// <returns>The supported spatial scale factors with fractional values truncated, or an empty array if the dimensions are unsupported.</returns>
		[Static]
		[Advice ("Fractional scale factors are truncated; use 'GetSupportedFloatScaleFactors' instead.")]
		[Wrap ("Array.ConvertAll (GetWeakSupportedScaleFactors (frameWidth, frameHeight), v => v.NIntValue)")]
		nint [] GetSupportedScaleFactors (nint frameWidth, nint frameHeight);

		/// <summary>Gets the supported spatial scale factors without truncating fractional values.</summary>
		/// <param name="frameWidth">The source-frame width.</param>
		/// <param name="frameHeight">The source-frame height.</param>
		/// <returns>The supported spatial scale factors, or an empty array if the dimensions are unsupported.</returns>
		[Static]
		[Wrap ("Array.ConvertAll (GetWeakSupportedScaleFactors (frameWidth, frameHeight), v => v.FloatValue)")]
		float [] GetSupportedFloatScaleFactors (nint frameWidth, nint frameHeight);
#endif

		/// <summary>Gets the maximum source-frame dimension for a spatial scale factor.</summary>
		/// <param name="spatialScaleFactor">The spatial scale factor to query.</param>
		/// <returns>The maximum dimension in pixels, or zero if the scale factor or processor is unsupported.</returns>
		[TV (27, 0), MacCatalyst (27, 0), Mac (27, 0), iOS (27, 0)]
		[Static]
		[Export ("maximumDimensionForSpatialScaleFactor:")]
		nint GetMaximumDimension (float spatialScaleFactor);

		/// <summary>Gets the maximum source-frame pixel count for a spatial scale factor.</summary>
		/// <param name="spatialScaleFactor">The spatial scale factor to query.</param>
		/// <returns>The maximum pixel count, or zero if the scale factor or processor is unsupported.</returns>
		[TV (27, 0), MacCatalyst (27, 0), Mac (27, 0), iOS (27, 0)]
		[Static]
		[Export ("maximumPixelCountForSpatialScaleFactor:")]
		nint GetMaximumPixelCount (float spatialScaleFactor);
	}

	[UnsupportedSimulator ("ios")]
	[UnsupportedSimulator ("tvos")]
	[NoTV, MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface VTSuperResolutionScalerConfiguration : VTFrameProcessorConfiguration {
		[Export ("initWithFrameWidth:frameHeight:scaleFactor:inputType:usePrecomputedFlow:qualityPrioritization:revision:")]
		NativeHandle Constructor (nint frameWidth, nint frameHeight, nint scaleFactor, VTSuperResolutionScalerConfigurationInputType inputType, bool usePrecomputedFlow, VTSuperResolutionScalerConfigurationQualityPrioritization qualityPrioritization, VTSuperResolutionScalerConfigurationRevision revision);

		[Export ("frameWidth")]
		nint FrameWidth { get; }

		[Export ("frameHeight")]
		nint FrameHeight { get; }

		[Export ("inputType")]
		VTSuperResolutionScalerConfigurationInputType InputType { get; }

		[Export ("precomputedFlow")]
		bool PrecomputedFlow { [Bind ("usesPrecomputedFlow")] get; }

		[Export ("scaleFactor")]
		nint ScaleFactor { get; }

		[Export ("qualityPrioritization")]
		VTSuperResolutionScalerConfigurationQualityPrioritization QualityPrioritization { get; }

		[Export ("revision")]
		VTSuperResolutionScalerConfigurationRevision Revision { get; }

		[Static]
		[Export ("supportedRevisions")]
		NSIndexSet SupportedRevisions { get; }

		[Static]
		[Export ("defaultRevision")]
		VTSuperResolutionScalerConfigurationRevision DefaultRevision { get; }

		[Export ("configurationModelStatus")]
		VTSuperResolutionScalerConfigurationModelStatus ConfigurationModelStatus { get; }

		[Async]
		[Export ("downloadConfigurationModelWithCompletionHandler:")]
		void DownloadConfigurationModel (VTSuperResolutionScalerConfigurationDownloadConfigurationModelCallback completionHandler);

		[Export ("configurationModelPercentageAvailable")]
		float ConfigurationModelPercentageAvailable { get; }

		[Static]
		[Export ("supported")]
		bool Supported { [Bind ("isSupported")] get; }

#if XAMCORE_5_0
		/// <summary>Gets the spatial scale factors supported by the super-resolution scaler.</summary>
		[Static]
		[Export ("supportedScaleFactors")]
		[BindAs (typeof (nint []))]
		NSNumber [] SupportedScaleFactors { get; }
#else
		/// <summary>Gets the spatial scale factors supported by the super-resolution scaler as native number objects.</summary>
		[Static]
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Export ("supportedScaleFactors")]
		NSNumber [] WeakSupportedScaleFactors { get; }

		/// <summary>Gets the integral spatial scale factors as floating-point values for binary compatibility.</summary>
		[Static]
		[Wrap ("Array.ConvertAll (WeakSupportedScaleFactors, v => v.FloatValue)")]
		float [] SupportedScaleFactors { get; }

		/// <summary>Gets the spatial scale factors using the native integer type from the platform declaration.</summary>
		[Static]
		[Wrap ("Array.ConvertAll (WeakSupportedScaleFactors, v => v.NIntValue)")]
		nint [] SupportedIntegerScaleFactors { get; }
#endif
	}

	delegate void VTSuperResolutionScalerConfigurationDownloadConfigurationModelCallback ([NullAllowed] NSError error);

	[UnsupportedSimulator ("ios")]
	[UnsupportedSimulator ("tvos")]
	[MacCatalyst (26, 0), NoTV, Mac (26, 0), iOS (26, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface VTSuperResolutionScalerParameters : VTFrameProcessorParameters {
		[Export ("initWithSourceFrame:previousFrame:previousOutputFrame:opticalFlow:submissionMode:destinationFrame:")]
		NativeHandle Constructor (VTFrameProcessorFrame sourceFrame, [NullAllowed] VTFrameProcessorFrame previousFrame, [NullAllowed] VTFrameProcessorFrame previousOutputFrame, [NullAllowed] VTFrameProcessorOpticalFlow opticalFlow, VTSuperResolutionScalerParametersSubmissionMode submissionMode, VTFrameProcessorFrame destinationFrame);

		[NullAllowed, Export ("previousFrame")]
		VTFrameProcessorFrame PreviousFrame { get; }

		[NullAllowed, Export ("previousOutputFrame")]
		VTFrameProcessorFrame PreviousOutputFrame { get; }

		[NullAllowed, Export ("opticalFlow")]
		VTFrameProcessorOpticalFlow OpticalFlow { get; }

		[Export ("submissionMode")]
		VTSuperResolutionScalerParametersSubmissionMode SubmissionMode { get; }
	}

	[UnsupportedSimulator ("ios")]
	[UnsupportedSimulator ("tvos")]
	[MacCatalyst (26, 0), NoTV, Mac (26, 0), iOS (26, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface VTTemporalNoiseFilterConfiguration : VTFrameProcessorConfiguration {
		[Export ("initWithFrameWidth:frameHeight:sourcePixelFormat:")]
		NativeHandle Constructor (nint frameWidth, nint frameHeight, CMPixelFormat sourcePixelFormat);

		[Export ("frameWidth")]
		nint FrameWidth { get; }

		[Export ("frameHeight")]
		nint FrameHeight { get; }

		[Static]
		[Export ("supportedSourcePixelFormats")]
		[BindAs (typeof (CMPixelFormat []))]
		NSNumber [] SupportedSourcePixelFormats { get; }

		[Static]
		[Export ("supported")]
		bool Supported { [Bind ("isSupported")] get; }
	}

	[UnsupportedSimulator ("ios")]
	[UnsupportedSimulator ("tvos")]
	[MacCatalyst (26, 0), NoTV, Mac (26, 0), iOS (26, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface VTTemporalNoiseFilterParameters : VTFrameProcessorParameters {
		[Export ("initWithSourceFrame:nextFrames:previousFrames:destinationFrame:filterStrength:hasDiscontinuity:")]
		NativeHandle Constructor (VTFrameProcessorFrame sourceFrame, VTFrameProcessorFrame [] nextFrames, VTFrameProcessorFrame [] previousFrames, VTFrameProcessorFrame destinationFrame, float filterStrength, byte hasDiscontinuity);

		[Export ("nextFrames")]
		VTFrameProcessorFrame [] NextFrames { get; }

		[Export ("previousFrames")]
		VTFrameProcessorFrame [] PreviousFrames { get; }

		[Export ("filterStrength")]
		float FilterStrength { get; set; }

		[Export ("hasDiscontinuity")]
		bool HasDiscontinuity { get; set; }
	}

	/// <summary>Enumerates the flags of a frame submitted for motion estimation.</summary>
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[Flags]
	public enum VTMotionEstimationFrameFlags : uint {
		/// <summary>No flags.</summary>
		None = 0,
		/// <summary>The current buffer will be the reference buffer for the next frame.</summary>
		CurrentBufferWillBeNextReferenceBuffer = 1u << 0,
	}

	/// <summary>Enumerates the flags of motion estimation results.</summary>
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[Flags]
	public enum VTMotionEstimationInfoFlags : uint {
		/// <summary>No flags.</summary>
		None = 0,
		/// <summary>Reserved.</summary>
		Reserved0 = 1u << 0,
	}

	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[Static]
	interface VTMotionEstimationSessionCreationOptionKey {
		[Field ("kVTMotionEstimationSessionCreationOption_MotionVectorSize")]
		NSString MotionVectorSize { get; }

		[Field ("kVTMotionEstimationSessionCreationOption_UseMultiPassSearch")]
		NSString UseMultiPassSearch { get; }

		[Field ("kVTMotionEstimationSessionCreationOption_Label")]
		NSString Label { get; }
	}

	[UnsupportedSimulator ("ios")]
	[UnsupportedSimulator ("tvos")]
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface VTLowLatencySuperResolutionScalerParameters : VTFrameProcessorParameters {
		[Export ("initWithSourceFrame:destinationFrame:")]
		NativeHandle Constructor (VTFrameProcessorFrame sourceFrame, VTFrameProcessorFrame destinationFrame);
	}

	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[StrongDictionary ("VTMotionEstimationSessionCreationOptionKey", Suffix = "")]
	interface VTMotionEstimationSessionCreationOption {
		[Field ("kVTMotionEstimationSessionCreationOption_MotionVectorSize")]
		nint MotionVectorSize { get; set; }

		[Field ("kVTMotionEstimationSessionCreationOption_UseMultiPassSearch")]
		bool UseMultiPassSearch { get; set; }

		[Field ("kVTMotionEstimationSessionCreationOption_Label")]
		string Label { get; set; }
	}

	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[Static]
	interface VTDecodeFrameOptionKey {
		[Field ("kVTDecodeFrameOptionKey_ContentAnalyzerRotation")]
		NSString ContentAnalyzerRotation { get; }

		[Field ("kVTDecodeFrameOptionKey_ContentAnalyzerCropRectangle")]
		NSString ContentAnalyzerCropRectangle { get; }
	}

	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[StrongDictionary ("VTDecodeFrameOptionKey", Suffix = "")]
	interface VTDecodeFrameOptions {
		nint ContentAnalyzerRotation { get; set; }
		CGRectDictionary ContentAnalyzerCropRectangle { get; set; }
	}

	/// <summary>Enumerates the quality priorities of the super resolution scaler.</summary>
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[Native]
	public enum VTSuperResolutionScalerConfigurationQualityPrioritization : long {
		/// <summary>A balance between speed and quality.</summary>
		Normal = 1,
	}

	/// <summary>Enumerates the revisions of the super resolution scaler algorithm.</summary>
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[Native]
	public enum VTSuperResolutionScalerConfigurationRevision : long {
		/// <summary>The first revision.</summary>
		Revision1 = 1,
	}

	/// <summary>Enumerates the types of input of the super resolution scaler.</summary>
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[Native]
	public enum VTSuperResolutionScalerConfigurationInputType : long {
		/// <summary>The input is video.</summary>
		Video = 1,
		/// <summary>The input is a still image.</summary>
		Image = 2,
	}

	/// <summary>Enumerates the statuses of the machine learning model of the super resolution scaler.</summary>
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[Native]
	public enum VTSuperResolutionScalerConfigurationModelStatus : long {
		/// <summary>The model must be downloaded.</summary>
		DownloadRequired = 0,
		/// <summary>The model is being downloaded.</summary>
		Downloading = 1,
		/// <summary>The model is ready to use.</summary>
		Ready = 2,
	}

	/// <summary>Enumerates the order in which frames are submitted to the super resolution scaler.</summary>
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[Native]
	public enum VTSuperResolutionScalerParametersSubmissionMode : long {
		/// <summary>Frames are submitted in any order.</summary>
		Random = 1,
		/// <summary>Frames are submitted in sequential order.</summary>
		Sequential = 2,
	}
}
