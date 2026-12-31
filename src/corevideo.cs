//
// corevideo.cs: Definitions for CoreVideo
//
// Copyright 2014 Xamarin Inc. All rights reserved.
// Copyright 2020 Microsoft Corporation
//

using CoreGraphics;
using Metal;

namespace CoreVideo {

#if XAMCORE_5_0
	struct CVTime { }
#else
	struct CVTime2 { }
#endif

	[Static]
	[Internal]
	interface CVTimeFields {
		[Field ("kCVZeroTime")]
#if XAMCORE_5_0
		CVTime ZeroTime { get; }
#else
		CVTime2 ZeroTime { get; }
#endif

		[Field ("kCVIndefiniteTime")]
#if XAMCORE_5_0
		CVTime IndefiniteTime { get; }
#else
		CVTime2 IndefiniteTime { get; }
#endif
	}

	/// <summary>Manages pixel buffer pool allocation settings.</summary>
	[Partial]
	interface CVPixelBufferPoolAllocationSettings {

		[Internal]
		[Field ("kCVPixelBufferPoolAllocationThresholdKey")]
		NSString ThresholdKey { get; }
	}

	/// <summary>A Core Video data buffer, containing video, audio, or other type of data.</summary>
	[Partial]
	interface CVBuffer {

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVBufferMovieTimeKey")]
		NSString MovieTimeKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVBufferTimeValueKey")]
		NSString TimeValueKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVBufferTimeScaleKey")]
		NSString TimeScaleKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVBufferPropagatedAttachmentsKey")]
		NSString PropagatedAttachmentsKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVBufferNonPropagatedAttachmentsKey")]
		NSString NonPropagatedAttachmentsKey { get; }
	}

	/// <summary>A <see cref="CoreVideo.CVBuffer" /> that stores image data.</summary>
	[Partial]
	interface CVImageBuffer : CVBuffer {

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferCGColorSpaceKey")]
		NSString CGColorSpaceKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferGammaLevelKey")]
		NSString GammaLevelKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferCleanApertureKey")]
		NSString CleanApertureKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferPreferredCleanApertureKey")]
		NSString PreferredCleanApertureKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferCleanApertureWidthKey")]
		NSString CleanApertureWidthKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferCleanApertureHeightKey")]
		NSString CleanApertureHeightKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferCleanApertureHorizontalOffsetKey")]
		NSString CleanApertureHorizontalOffsetKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferCleanApertureVerticalOffsetKey")]
		NSString CleanApertureVerticalOffsetKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferFieldCountKey")]
		NSString FieldCountKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferFieldDetailKey")]
		NSString FieldDetailKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferFieldDetailTemporalTopFirst")]
		NSString FieldDetailTemporalTopFirst { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferFieldDetailTemporalBottomFirst")]
		NSString FieldDetailTemporalBottomFirst { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferFieldDetailSpatialFirstLineEarly")]
		NSString FieldDetailSpatialFirstLineEarly { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferFieldDetailSpatialFirstLineLate")]
		NSString FieldDetailSpatialFirstLineLate { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferPixelAspectRatioKey")]
		NSString PixelAspectRatioKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferPixelAspectRatioHorizontalSpacingKey")]
		NSString PixelAspectRatioHorizontalSpacingKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferPixelAspectRatioVerticalSpacingKey")]
		NSString PixelAspectRatioVerticalSpacingKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferDisplayDimensionsKey")]
		NSString DisplayDimensionsKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferDisplayWidthKey")]
		NSString DisplayWidthKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferDisplayHeightKey")]
		NSString DisplayHeightKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferYCbCrMatrixKey")]
		NSString YCbCrMatrixKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferYCbCrMatrix.ItuR709_2.GetConstant ()")]
		NSString YCbCrMatrix_ITU_R_709_2 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferYCbCrMatrix.ItuR601_4.GetConstant ()")]
		NSString YCbCrMatrix_ITU_R_601_4 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferYCbCrMatrix.Smpte240M1995.GetConstant ()")]
		NSString YCbCrMatrix_SMPTE_240M_1995 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferYCbCrMatrix.DciP3.GetConstant ()")]
		NSString YCbCrMatrix_DCI_P3 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferYCbCrMatrix.P3D65.GetConstant ()")]
		NSString YCbCrMatrix_P3_D65 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferYCbCrMatrix.ItuR2020.GetConstant ()")]
		NSString YCbCrMatrix_ITU_R_2020 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferColorPrimaries.DciP3.GetConstant ()")]
		NSString ColorPrimaries_DCI_P3 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferColorPrimaries.ItuR2020.GetConstant ()")]
		NSString ColorPrimaries_ITU_R_2020 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferColorPrimaries.P3D65.GetConstant ()")]
		NSString ColorPrimaries_P3_D65 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferChromaSubsamplingKey")]
		NSString ChromaSubsamplingKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferChromaSubsampling_420")]
		NSString ChromaSubsampling_420 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferChromaSubsampling_422")]
		NSString ChromaSubsampling_422 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferChromaSubsampling_411")]
		NSString ChromaSubsampling_411 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferTransferFunctionKey")]
		NSString TransferFunctionKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferTransferFunction.ItuR709_2.GetConstant ()")]
		NSString TransferFunction_ITU_R_709_2 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferTransferFunction.Smpte240M1995.GetConstant ()")]
		NSString TransferFunction_SMPTE_240M_1995 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferTransferFunction.UseGamma.GetConstant ()")]
		NSString TransferFunction_UseGamma { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferTransferFunction.ItuR2020.GetConstant ()")]
		NSString TransferFunction_ITU_R_2020 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferTransferFunction.SmpteST428_1.GetConstant ()")]
		NSString TransferFunction_SMPTE_ST_428_1 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferTransferFunction.SRgb.GetConstant ()")]
		NSString TransferFunction_sRGB { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferTransferFunction.SmpteST2084PQ.GetConstant ()")]
		NSString TransferFunction_SMPTE_ST_2084_PQ { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferTransferFunction.ItuR2100Hlg.GetConstant ()")]
		NSString TransferFunction_ITU_R_2100_HLG { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferChromaLocationTopFieldKey")]
		NSString ChromaLocationTopFieldKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferChromaLocationBottomFieldKey")]
		NSString ChromaLocationBottomFieldKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferChromaLocation_Left")]
		NSString ChromaLocation_Left { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferChromaLocation_Center")]
		NSString ChromaLocation_Center { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferChromaLocation_TopLeft")]
		NSString ChromaLocation_TopLeft { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferChromaLocation_Top")]
		NSString ChromaLocation_Top { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferChromaLocation_BottomLeft")]
		NSString ChromaLocation_BottomLeft { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferChromaLocation_Bottom")]
		NSString ChromaLocation_Bottom { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferChromaLocation_DV420")]
		NSString ChromaLocation_DV420 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferColorPrimariesKey")]
		NSString ColorPrimariesKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferColorPrimaries.ItuR709_2.GetConstant ()")]
		NSString ColorPrimaries_ITU_R_709_2 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferColorPrimaries.Ebu3213.GetConstant ()")]
		NSString ColorPrimaries_EBU_3213 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferColorPrimaries.SmpteC.GetConstant ()")]
		NSString ColorPrimaries_SMPTE_C { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Static]
		[Wrap ("CVImageBufferColorPrimaries.P22.GetConstant ()")]
		NSString ColorPrimaries_P22 { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferAlphaChannelIsOpaque")]
		NSString AlphaChannelIsOpaque { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferMasteringDisplayColorVolumeKey")]
		NSString MasteringDisplayColorVolumeKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVImageBufferContentLightLevelInfoKey")]
		NSString ContentLightLevelInfoKey { get; }

		[Field ("kCVImageBufferAlphaChannelModeKey")]
		NSString AlphaChannelModeKey { get; }

		[TV (15, 0), iOS (15, 0)]
		[Field ("kCVImageBufferRegionOfInterestKey")]
		NSString RegionOfInterestKey { get; }

		[TV (15, 0), iOS (15, 0)]
		[Field ("kCVImageBufferAmbientViewingEnvironmentKey")]
		NSString AmbientViewingEnvironmentKey { get; }

		[TV (17, 2), Mac (14, 2), iOS (17, 2), MacCatalyst (17, 2)]
		[Field ("kCVImageBufferLogTransferFunctionKey")]
		NSString LogTransferFunctionKey { get; }

		[TV (17, 2), Mac (14, 2), iOS (17, 2), MacCatalyst (17, 2)]
		[Field ("kCVImageBufferLogTransferFunction_AppleLog")]
		NSString LogTransferFunctionAppleLogKey { get; }

		[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kCVImageBufferLogTransferFunction_AppleLog2")]
		NSString LogTransferFunctionAppleLog2Key { get; }

		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("kCVImageBufferSceneIlluminationKey")]
		NSString SceneIlluminationKey { get; }

		[Mac (15, 0), NoiOS, NoTV, NoMacCatalyst]
		[Field ("kCVImageBufferPostDecodeProcessingSequenceMetadataKey")]
		NSString PostDecodeProcessingSequenceMetadataKey { get; }

		[Mac (15, 0), NoiOS, NoTV, NoMacCatalyst]
		[Field ("kCVImageBufferPostDecodeProcessingFrameMetadataKey")]
		NSString PostDecodeProcessingFrameMetadataKey { get; }

		[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kCVImageBufferDisplayMaskRectangleKey")]
		NSString DisplayMaskRectangleKey { get; }

		[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kCVImageBufferDisplayMaskRectangleStereoLeftKey")]
		NSString DisplayMaskRectangleStereoLeftKey { get; }

		[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kCVImageBufferDisplayMaskRectangleStereoRightKey")]
		NSString DisplayMaskRectangleStereoRightKey { get; }

		[TV (17, 0), Mac (14, 0), iOS (17, 0)]
		[Field ("kCVImageBufferHorizontalDisparityAdjustmentKey")]
		NSString HorizontalDisparityAdjustmentKey { get; }
	}

	/// <summary>Enumerates the transfer functions that can be specified for an image buffer.</summary>
	/// <remarks>Use <see cref="CoreVideo.CVImageBuffer.GetCodePoint(CoreVideo.CVImageBufferTransferFunction)" /> and <see cref="CoreVideo.CVImageBuffer.GetTransferFunctionOption(System.Int32)" /> to convert between these values and their standard integer code points. Some values don't have their own code point, so converting a value to a code point and back doesn't always return the original value.</remarks>
	enum CVImageBufferTransferFunction {

		/// <summary>The transfer function is unknown. This corresponds to code point 2.</summary>
		[Field (null)]
		Unknown = 2, // 2 (the code point for "unknown")

		/// <summary>The ITU-R BT.709-2 transfer function.</summary>
		[Field ("kCVImageBufferTransferFunction_ITU_R_709_2")]
		ItuR709_2,

		/// <summary>The SMPTE 240M-1995 transfer function.</summary>
		[Field ("kCVImageBufferTransferFunction_SMPTE_240M_1995")]
		Smpte240M1995,

		/// <summary>The transfer function is a gamma curve, whose value is specified by the <see cref="CoreVideo.CVImageBuffer.GammaLevelKey" /> attachment.</summary>
		[Field ("kCVImageBufferTransferFunction_UseGamma")]
		UseGamma,

		/// <summary>The ITU-R BT.2020 transfer function. This is equivalent to <see cref="CoreVideo.CVImageBufferTransferFunction.ItuR709_2" />, which is preferred.</summary>
		[Field ("kCVImageBufferTransferFunction_ITU_R_2020")]
		ItuR2020,

		/// <summary>The SMPTE ST 428-1 transfer function.</summary>
		[Field ("kCVImageBufferTransferFunction_SMPTE_ST_428_1")]
		SmpteST428_1,

		/// <summary>The IEC 61966-2-1 sRGB or sYCC transfer function.</summary>
		[Field ("kCVImageBufferTransferFunction_sRGB")]
		SRgb,

		/// <summary>The SMPTE ST 2084 perceptual quantizer (PQ) transfer function.</summary>
		[Field ("kCVImageBufferTransferFunction_SMPTE_ST_2084_PQ")]
		SmpteST2084PQ,

		/// <summary>The ITU-R BT.2100 hybrid log-gamma (HLG) transfer function.</summary>
		[Field ("kCVImageBufferTransferFunction_ITU_R_2100_HLG")]
		ItuR2100Hlg,

		/// <summary>A linear transfer function.</summary>
		[Field ("kCVImageBufferTransferFunction_Linear")]
		Linear,
	}

	/// <summary>Enumerates the color primaries that can be specified for an image buffer.</summary>
	/// <remarks>Use <see cref="CoreVideo.CVImageBuffer.GetCodePoint(CoreVideo.CVImageBufferColorPrimaries)" /> and <see cref="CoreVideo.CVImageBuffer.GetColorPrimariesOption(System.Int32)" /> to convert between these values and their standard integer code points.</remarks>
	enum CVImageBufferColorPrimaries {

		/// <summary>The color primaries are unknown. This corresponds to code point 2.</summary>
		[Field (null)]
		Unknown = 2, // 2 (the code point for "unknown")

		/// <summary>The DCI-P3 color primaries, with the DCI white point.</summary>
		[Field ("kCVImageBufferColorPrimaries_DCI_P3")]
		DciP3,

		/// <summary>The ITU-R BT.2020 color primaries.</summary>
		[Field ("kCVImageBufferColorPrimaries_ITU_R_2020")]
		ItuR2020,

		/// <summary>The P3 color primaries, with the D65 white point.</summary>
		[Field ("kCVImageBufferColorPrimaries_P3_D65")]
		P3D65,

		/// <summary>The ITU-R BT.709-2 color primaries.</summary>
		[Field ("kCVImageBufferColorPrimaries_ITU_R_709_2")]
		ItuR709_2,

		/// <summary>The EBU Tech. 3213 color primaries.</summary>
		[Field ("kCVImageBufferColorPrimaries_EBU_3213")]
		Ebu3213,

		/// <summary>The SMPTE C color primaries.</summary>
		[Field ("kCVImageBufferColorPrimaries_SMPTE_C")]
		SmpteC,

		/// <summary>The P22 phosphor color primaries.</summary>
		[Field ("kCVImageBufferColorPrimaries_P22")]
		P22,
	}

	/// <summary>Enumerates the matrices used to convert between YCbCr and RGB that can be specified for an image buffer.</summary>
	/// <remarks>Use <see cref="CoreVideo.CVImageBuffer.GetCodePoint(CoreVideo.CVImageBufferYCbCrMatrix)" /> and <see cref="CoreVideo.CVImageBuffer.GetYCbCrMatrixOption(System.Int32)" /> to convert between these values and their standard integer code points. Some values don't have their own code point, so converting a value to a code point and back doesn't always return the original value.</remarks>
	enum CVImageBufferYCbCrMatrix {

		/// <summary>The YCbCr matrix is unknown. This corresponds to code point 2.</summary>
		[Field (null)]
		Unknown = 2, // 2 (the code point for "unknown")

		/// <summary>The ITU-R BT.709-2 YCbCr matrix.</summary>
		[Field ("kCVImageBufferYCbCrMatrix_ITU_R_709_2")]
		ItuR709_2,

		/// <summary>The ITU-R BT.601-4 YCbCr matrix.</summary>
		[Field ("kCVImageBufferYCbCrMatrix_ITU_R_601_4")]
		ItuR601_4,

		/// <summary>The SMPTE 240M-1995 YCbCr matrix.</summary>
		[Field ("kCVImageBufferYCbCrMatrix_SMPTE_240M_1995")]
		Smpte240M1995,

		/// <summary>The DCI-P3 YCbCr matrix. This value is no longer supported.</summary>
		[Deprecated (PlatformName.iOS, 14, 0, message: "This API is no longer supported.")]
		[Deprecated (PlatformName.TvOS, 14, 0, message: "This API is no longer supported.")]
		[Deprecated (PlatformName.MacOSX, 11, 0, message: "This API is no longer supported.")]
		[Field ("kCVImageBufferYCbCrMatrix_DCI_P3")]
		[Deprecated (PlatformName.MacCatalyst, 14, 0, message: "This API is no longer supported.")]
		DciP3,

		/// <summary>The P3 D65 YCbCr matrix. This value is no longer supported.</summary>
		[Deprecated (PlatformName.iOS, 14, 0, message: "This API is no longer supported.")]
		[Deprecated (PlatformName.TvOS, 14, 0, message: "This API is no longer supported.")]
		[Deprecated (PlatformName.MacOSX, 11, 0, message: "This API is no longer supported.")]
		[Field ("kCVImageBufferYCbCrMatrix_P3_D65")]
		[Deprecated (PlatformName.MacCatalyst, 14, 0, message: "This API is no longer supported.")]
		P3D65,

		/// <summary>The ITU-R BT.2020 YCbCr matrix.</summary>
		[Field ("kCVImageBufferYCbCrMatrix_ITU_R_2020")]
		ItuR2020,
	}

	/// <summary>A <see cref="CoreVideo.CVImageBuffer" /> that holds pixels.</summary>
	[Partial]
	interface CVPixelBuffer {

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVPixelBufferPixelFormatTypeKey")]
		NSString PixelFormatTypeKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVPixelBufferMemoryAllocatorKey")]
		NSString MemoryAllocatorKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVPixelBufferWidthKey")]
		NSString WidthKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVPixelBufferHeightKey")]
		NSString HeightKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVPixelBufferExtendedPixelsLeftKey")]
		NSString ExtendedPixelsLeftKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVPixelBufferExtendedPixelsTopKey")]
		NSString ExtendedPixelsTopKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVPixelBufferExtendedPixelsRightKey")]
		NSString ExtendedPixelsRightKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVPixelBufferExtendedPixelsBottomKey")]
		NSString ExtendedPixelsBottomKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVPixelBufferBytesPerRowAlignmentKey")]
		NSString BytesPerRowAlignmentKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVPixelBufferCGBitmapContextCompatibilityKey")]
		NSString CGBitmapContextCompatibilityKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVPixelBufferCGImageCompatibilityKey")]
		NSString CGImageCompatibilityKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVPixelBufferOpenGLCompatibilityKey")]
		NSString OpenGLCompatibilityKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVPixelBufferIOSurfacePropertiesKey")]
		NSString IOSurfacePropertiesKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVPixelBufferPlaneAlignmentKey")]
		NSString PlaneAlignmentKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[NoMac]
		[NoMacCatalyst]
		[Field ("kCVPixelBufferOpenGLESCompatibilityKey")]
		NSString OpenGLESCompatibilityKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[NoMac]
		[NoMacCatalyst]
		[Field ("kCVPixelBufferOpenGLESTextureCacheCompatibilityKey")]
		NSString OpenGLESTextureCacheCompatibilityKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVPixelBufferMetalCompatibilityKey")]
		NSString MetalCompatibilityKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[NoiOS, NoTV, NoMacCatalyst]
		[Field ("kCVPixelBufferOpenGLTextureCacheCompatibilityKey")]
		NSString OpenGLTextureCacheCompatibilityKey { get; }

		[NoTV, iOS (14, 0)]
		[Field ("kCVPixelBufferProResRAWKey_BlackLevel")]
		NSString ProResRawKey_BlackLevel { get; }

		[NoTV, iOS (14, 0)]
		[Field ("kCVPixelBufferProResRAWKey_ColorMatrix")]
		NSString ProResRawKey_ColorMatrix { get; }

		[NoTV, iOS (14, 0)]
		[Field ("kCVPixelBufferProResRAWKey_GainFactor")]
		NSString ProResRawKey_GainFactor { get; }

		[NoTV, iOS (14, 0)]
		[Field ("kCVPixelBufferProResRAWKey_RecommendedCrop")]
		NSString ProResRawKey_RecommendedCrop { get; }

		[NoTV, iOS (14, 0)]
		[Field ("kCVPixelBufferProResRAWKey_SenselSitingOffsets")]
		NSString ProResRawKey_SenselSitingOffsets { get; }

		[NoTV, iOS (14, 0)]
		[Field ("kCVPixelBufferProResRAWKey_WhiteBalanceBlueFactor")]
		NSString ProResRawKey_WhiteBalanceBlueFactor { get; }

		[NoTV, iOS (14, 0)]
		[Field ("kCVPixelBufferProResRAWKey_WhiteBalanceCCT")]
		NSString ProResRawKey_WhiteBalanceCct { get; }

		[NoTV, iOS (14, 0)]
		[Field ("kCVPixelBufferProResRAWKey_WhiteBalanceRedFactor")]
		NSString ProResRawKey_WhiteBalanceRedFactor { get; }

		[NoTV, iOS (14, 0)]
		[Field ("kCVPixelBufferProResRAWKey_WhiteLevel")]
		NSString ProResRawKey_WhiteLevel { get; }

		[NoTV, iOS (14, 0)]
		[Field ("kCVPixelBufferVersatileBayerKey_BayerPattern")]
		NSString VersatileBayerKey_BayerPattern { get; }

		[NoTV, iOS (15, 0)]
		[Field ("kCVPixelBufferProResRAWKey_MetadataExtension")]
		NSString MetadataExtension { get; }

		[TV (15, 0), iOS (15, 0)]
		[Field ("kCVPixelBufferIOSurfacePurgeableKey")]
		NSString IOSurfacePurgeableKey { get; }
	}

	/// <summary>A reusable set of <see cref="CoreVideo.CVPixelBuffer" />s.</summary>
	[Partial]
	interface CVPixelBufferPool {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVPixelBufferPoolMinimumBufferCountKey")]
		NSString MinimumBufferCountKey { get; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("kCVPixelBufferPoolMaximumBufferAgeKey")]
		NSString MaximumBufferAgeKey { get; }
	}

	/// <summary>Cache to manage CVMetalTexture objects.</summary>
	[Partial]
	interface CVMetalTextureCache {
		[Internal]
		[Field ("kCVMetalTextureCacheMaximumTextureAgeKey")]
		IntPtr MaxTextureAge { get; }

		[Field ("kCVMetalTextureStorageMode")]
		NSString StorageMode { get; }
	}

	// CVOpenGLESTextureCache is bound (manually) in OpenTK[-1.0].dll.
	// [Partial]
	// interface CVOpenGLESTextureCache {
	// 	[Internal]
	// 	[Field ("kCVOpenGLESTextureCacheMaximumTextureAgeKey")]
	// 	IntPtr MaxTextureAge { get; }
	// }

	[Static, Internal]
	interface CVMetalTextureAttributesKeys {

		[Field ("kCVMetalTextureUsage")]
		NSString UsageKey { get; }
	}

	[StrongDictionary ("CVMetalTextureAttributesKeys")]
	interface CVMetalTextureAttributes {
		// Create stub DictionaryContainer class
	}

	/// <summary>Enumerates the arrangements of color-filtered sensor elements (sensels) in a versatile Bayer pixel buffer.</summary>
	[NoTV, NoMac, iOS (14, 0)]
	public enum CVVersatileBayerPattern : uint {
		/// <summary>The top-left sensel is red-filtered, followed by green on its row, and green and blue on the next row.</summary>
		Rggb = 0,
		/// <summary>The top-left sensel is green-filtered, followed by red on its row, and blue and green on the next row.</summary>
		Grbg = 1,
		/// <summary>The top-left sensel is green-filtered, followed by blue on its row, and red and green on the next row.</summary>
		Gbrg = 2,
		/// <summary>The top-left sensel is blue-filtered, followed by green on its row, and green and red on the next row.</summary>
		Bggr = 3,
	}

	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[Static, Internal]
	interface CVMetalBufferCacheAttributeKeys {
		[Field ("kCVMetalBufferCacheMaximumBufferAgeKey")]
		NSString MaximumBufferAgeKey { get; }
	}

	[StrongDictionary ("CVMetalBufferCacheAttributeKeys")]
	interface CVMetalBufferCacheAttributes {
		/// <summary>Gets or sets the maximum age, in seconds, of unused buffers in the Metal buffer cache.</summary>
		double MaximumBufferAge { get; set; }
	}

	[Partial]
	interface CVPixelFormatKeys {
		[Field ("kCVPixelFormatName")]
		NSString Name { get; }

		[Field ("kCVPixelFormatConstant")]
		NSString Constant { get; }

		[Field ("kCVPixelFormatCodecType")]
		NSString CodecType { get; }

		[Field ("kCVPixelFormatFourCC")]
		NSString FourCC { get; }

		[Field ("kCVPixelFormatContainsAlpha")]
		NSString ContainsAlpha { get; }

		[Field ("kCVPixelFormatContainsYCbCr")]
		NSString ContainsYCbCr { get; }

		[Field ("kCVPixelFormatContainsRGB")]
		NSString ContainsRgb { get; }

		[Field ("kCVPixelFormatContainsGrayscale")]
		NSString ContainsGrayscale { get; }

		[iOS (16, 0), TV (16, 0)]
		[Field ("kCVPixelFormatContainsSenselArray")]
		NSString ContainsSenselArray { get; }

		[Field ("kCVPixelFormatComponentRange")]
		NSString ComponentRange { get; }

		[Field ("kCVPixelFormatPlanes")]
		NSString Planes { get; }

		[Field ("kCVPixelFormatBlockWidth")]
		NSString BlockWidth { get; }

		[Field ("kCVPixelFormatBlockHeight")]
		NSString BlockHeight { get; }

		[Field ("kCVPixelFormatBitsPerBlock")]
		NSString BitsPerBlock { get; }

		[Field ("kCVPixelFormatBlockHorizontalAlignment")]
		NSString BlockHorizontalAlignment { get; }

		[Field ("kCVPixelFormatBlockVerticalAlignment")]
		NSString BlockVerticalAlignment { get; }

		[Field ("kCVPixelFormatBlackBlock")]
		NSString BlackBlock { get; }

		[Field ("kCVPixelFormatHorizontalSubsampling")]
		NSString HorizontalSubsampling { get; }

		[Field ("kCVPixelFormatVerticalSubsampling")]
		NSString VerticalSubsampling { get; }

		[Field ("kCVPixelFormatOpenGLFormat")]
		NSString OpenGLFormat { get; }

		[Field ("kCVPixelFormatOpenGLType")]
		NSString OpenGLType { get; }

		[Field ("kCVPixelFormatOpenGLInternalFormat")]
		NSString OpenGLInternalFormat { get; }

		[Field ("kCVPixelFormatCGBitmapInfo")]
		NSString CGBitmapInfo { get; }

		[Field ("kCVPixelFormatQDCompatibility")]
		NSString QDCompatibility { get; }

		[Field ("kCVPixelFormatCGBitmapContextCompatibility")]
		NSString CGBitmapContextCompatibility { get; }

		[Field ("kCVPixelFormatCGImageCompatibility")]
		NSString CGImageCompatibility { get; }

		[Field ("kCVPixelFormatOpenGLCompatibility")]
		NSString OpenGLCompatibility { get; }

		[NoMacCatalyst, NoMac]
		[Field ("kCVPixelFormatOpenGLESCompatibility")]
		NSString OpenGlesCompatibility { get; }

		[Field ("kCVPixelFormatFillExtendedPixelsCallback")]
		NSString FillExtendedPixelsCallback { get; }

		[iOS (18, 0), Mac (15, 0), MacCatalyst (18, 0), TV (18, 0)]
		[Field ("kCVPixelFormatBitsPerComponent")]
		NSString BitsPerComponent { get; }
	}

#if !XAMCORE_5_0
	[Partial]
	interface CVPixelFormatComponentRangeKeys {
		[Field ("kCVPixelFormatComponentRange_VideoRange")]
		NSString VideoRange { get; }

		[Field ("kCVPixelFormatComponentRange_FullRange")]
		NSString FullRange { get; }

		[Field ("kCVPixelFormatComponentRange_WideRange")]
		NSString WideRange { get; }
	}


	[StrongDictionary ("CVPixelFormatComponentRangeKeys", Suffix = "")]
	interface CVPixelFormatComponentRange {
		// there's no documentation about the type, so binding as NSObject
		NSObject VideoRange { get; set; }

		// there's no documentation about the type, so binding as NSObject
		NSObject FullRange { get; set; }

		// there's no documentation about the type, so binding as NSObject
		NSObject WideRange { get; set; }
	}
#endif // !XAMCORE_5_0

	/// <summary>Enumerates the ranges of values that the components of a pixel format can use.</summary>
#if XAMCORE_5_0
	enum CVPixelFormatComponentRange {
#else
	enum CVPixelFormatComponentRangeValues {
#endif
		/// <summary>The components use the video range, which leaves headroom and footroom around the nominal values.</summary>
		[Field ("kCVPixelFormatComponentRange_VideoRange")]
		VideoRange,

		/// <summary>The components use the full range of their bit depth.</summary>
		[Field ("kCVPixelFormatComponentRange_FullRange")]
		FullRange,

		/// <summary>The components use the wide range, which extends beyond the nominal values.</summary>
		[Field ("kCVPixelFormatComponentRange_WideRange")]
		WideRange,
	}


	[StrongDictionary ("CVPixelFormatKeys", Suffix = "")]
	interface CVPixelFormatDescription {
		string Name { get; set; }

		CVPixelFormatType Constant { get; set; }

		// Documentation says 'CFString', but it also says 'CFString' about another property which clearly isn't, so I don't trust the documentation.
		// Headers don't say, and tests don't show anything useful, there are no hits on Google for the underlying field, so leaving this typed as 'NSObject'.
		NSObject CodecType { get; set; }

		int FourCC { get; set; }

		bool ContainsAlpha { get; set; }

#if XAMCORE_5_0
		bool ContainsYCbCr { get; set; }
#else
		[Export ("ContainsYCbCr")]
		bool FormatContainsYCbCr { get; set; }
#endif

#if XAMCORE_5_0
		bool ContainsRgb { get; set; }
#else
		[Export ("ContainsRgb")]
		bool FormatContainsRgb { get; set; }
#endif

		bool ContainsGrayscale { get; set; }

		[iOS (16, 0), TV (16, 0)]
#if XAMCORE_5_0
		bool ContainsSenselArray { get; set; }
#else
		[Export ("ContainsSenselArray")]
		bool FormatContainsSenselArray { get; set; }
#endif

#if XAMCORE_6_0
		CVPixelFormatComponentRange ComponentRange { get; set; }
#elif XAMCORE_5_0
		CVPixelFormatComponentRange ComponentRange { get; set; }
		[Export ("ComponentRange")]
		[Obsolete ("Use 'ComponentRange' instead.")]
		CVPixelFormatComponentRange ComponentRangeValue { get; set; }
#else
		[Export ("ComponentRange")]
		CVPixelFormatComponentRangeValues ComponentRangeValue { get; set; }
#endif

		// This can be an array of dictionaries, or a single dictionary when there's only one plane, so we have to type as 'NSObject'.
		NSObject Planes { get; set; }

		int BlockWidth { get; set; }

		int BlockHeight { get; set; }

		int BitsPerBlock { get; set; }

		int BlockHorizontalAlignment { get; set; }

		int BlockVerticalAlignment { get; set; }

		NSData BlackBlock { get; set; }

		int HorizontalSubsampling { get; set; }

		int VerticalSubsampling { get; set; }

		int OpenGLFormat { get; set; }

		int OpenGLType { get; set; }

		int OpenGLInternalFormat { get; set; }

		CGBitmapFlags CGBitmapInfo { get; set; }

		bool QDCompatibility { get; set; }

		bool CGBitmapContextCompatibility { get; set; }

		bool CGImageCompatibility { get; set; }

		bool OpenGLCompatibility { get; set; }

		[NoMacCatalyst, NoMac]
		bool OpenGlesCompatibility { get; set; }

		NSData FillExtendedPixelsCallback { get; set; }

		[iOS (18, 0), Mac (15, 0), MacCatalyst (18, 0), TV (18, 0)]
		int BitsPerComponent { get; set; }
	}

	[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
	[Static]
	interface CVImageBufferDisplayMaskRectangleKeys {
		[Field ("kCVImageBufferDisplayMaskRectangle_ReferenceRasterWidthKey")]
		NSString ReferenceRasterWidthKey { get; }

		[Field ("kCVImageBufferDisplayMaskRectangle_ReferenceRasterHeightKey")]
		NSString ReferenceRasterHeightKey { get; }

		[Field ("kCVImageBufferDisplayMaskRectangle_RectangleLeftKey")]
		NSString RectangleLeftKey { get; }

		[Field ("kCVImageBufferDisplayMaskRectangle_RectangleWidthKey")]
		NSString RectangleWidthKey { get; }

		[Field ("kCVImageBufferDisplayMaskRectangle_RectangleTopKey")]
		NSString RectangleTopKey { get; }

		[Field ("kCVImageBufferDisplayMaskRectangle_RectangleHeightKey")]
		NSString RectangleHeightKey { get; }

		[Field ("kCVImageBufferDisplayMaskRectangle_LeftEdgePointsKey")]
		NSString LeftEdgePointsKey { get; }

		[Field ("kCVImageBufferDisplayMaskRectangle_RightEdgePointsKey")]
		NSString RightEdgePointsKey { get; }
	}

	[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
	[StrongDictionary ("CVImageBufferDisplayMaskRectangleKeys")]
	interface CVImageBufferDisplayMaskRectangle {
		/// <summary>Gets or sets the width, in pixels, of the reference raster containing the display mask.</summary>
		ushort ReferenceRasterWidth { get; set; }
		/// <summary>Gets or sets the height, in pixels, of the reference raster containing the display mask.</summary>
		ushort ReferenceRasterHeight { get; set; }
		/// <summary>Gets or sets the rectangle's horizontal pixel offset from the left edge of the reference raster.</summary>
		ushort RectangleLeft { get; set; }
		/// <summary>Gets or sets the width, in pixels, of the display mask rectangle.</summary>
		ushort RectangleWidth { get; set; }
		/// <summary>Gets or sets the rectangle's vertical pixel offset from the top edge of the reference raster.</summary>
		ushort RectangleTop { get; set; }
		/// <summary>Gets or sets the height, in pixels, of the display mask rectangle.</summary>
		ushort RectangleHeight { get; set; }
		/// <summary>Gets or sets the alternating X and Y offsets defining inset points along the rectangle's left edge.</summary>
		ushort [] LeftEdgePoints { get; set; }
		/// <summary>Gets or sets the alternating X and Y offsets defining inset points along the rectangle's right edge.</summary>
		ushort [] RightEdgePoints { get; set; }
	}
}
