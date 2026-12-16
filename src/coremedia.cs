//
// coremedia.cs: Definitions for CoreMedia
//
// Copyright 2014 Xamarin Inc. All rights reserved.
//

using CoreFoundation;
using CoreGraphics;

namespace CoreMedia {
	[Static]
	interface CMFormatDescriptionCleanApertureKeys {
		[Field ("kCMFormatDescriptionKey_CleanApertureWidth")]
		NSString Width { get; }

		[Field ("kCMFormatDescriptionKey_CleanApertureHeight")]
		NSString Height { get; }

		[Field ("kCMFormatDescriptionKey_CleanApertureHorizontalOffset")]
		NSString HorizontalOffset { get; }

		[Field ("kCMFormatDescriptionKey_CleanApertureVerticalOffset")]
		NSString VerticalOffset { get; }

		[Field ("kCMFormatDescriptionKey_CleanApertureWidthRational")]
		NSString WidthRational { get; }

		[Field ("kCMFormatDescriptionKey_CleanApertureHeightRational")]
		NSString HeightRational { get; }

		[Field ("kCMFormatDescriptionKey_CleanApertureHorizontalOffsetRational")]
		NSString HorizontalOffsetRational { get; }

		[Field ("kCMFormatDescriptionKey_CleanApertureVerticalOffsetRational")]
		NSString VerticalOffsetRational { get; }
	}

	[StrongDictionary ("CMFormatDescriptionCleanApertureKeys", Suffix = "")]
	interface CMFormatDescriptionCleanAperture {
		/// <summary>Gets or sets the clean aperture width, in encoded pixels.</summary>
		[NullAllowed]
		float Width { get; set; }

		/// <summary>Gets or sets the clean aperture height, in encoded pixels.</summary>
		[NullAllowed]
		float Height { get; set; }

		/// <summary>Gets or sets the horizontal offset of the clean aperture center from the encoded image center, in pixels.</summary>
		[NullAllowed]
		float HorizontalOffset { get; set; }

		/// <summary>Gets or sets the vertical offset of the clean aperture center from the encoded image center, in pixels.</summary>
		[NullAllowed]
		float VerticalOffset { get; set; }

		/// <summary>Gets or sets the clean aperture width as a rational number.</summary>
		/// <remarks>Array of two numbers: numerator and denominator. Also set <see cref="Width" /> because not all modules read the rational value.</remarks>
		[NullAllowed]
		NSNumber [] WidthRational { get; set; }

		/// <summary>Gets or sets the clean aperture height as a rational number.</summary>
		/// <remarks>Array of two numbers: numerator and denominator. Also set <see cref="Height" /> because not all modules read the rational value.</remarks>
		[NullAllowed]
		NSNumber [] HeightRational { get; set; }

		/// <summary>Gets or sets the clean aperture's horizontal center offset as a rational number.</summary>
		/// <remarks>Array of two numbers: numerator and denominator. Also set <see cref="HorizontalOffset" /> because not all modules read the rational value.</remarks>
		[NullAllowed]
		NSNumber [] HorizontalOffsetRational { get; set; }

		/// <summary>Gets or sets the clean aperture's vertical center offset as a rational number.</summary>
		/// <remarks>Array of two numbers: numerator and denominator. Also set <see cref="VerticalOffset" /> because not all modules read the rational value.</remarks>
		[NullAllowed]
		NSNumber [] VerticalOffsetRational { get; set; }
	}

	/// <summary>Enumerates how the fields of interlaced video are stored and ordered.</summary>
	enum CMFormatDescriptionFieldDetail {
		/// <summary>The top field comes first in time.</summary>
		[Field ("kCMFormatDescriptionFieldDetail_TemporalTopFirst")]
		TemporalTopFirst,

		/// <summary>The bottom field comes first in time.</summary>
		[Field ("kCMFormatDescriptionFieldDetail_TemporalBottomFirst")]
		TemporalBottomFirst,

		/// <summary>Both fields are stored in a single frame, and the first line is earlier in time.</summary>
		[Field ("kCMFormatDescriptionFieldDetail_SpatialFirstLineEarly")]
		SpatialFirstLineEarly,

		/// <summary>Both fields are stored in a single frame, and the first line is later in time.</summary>
		[Field ("kCMFormatDescriptionFieldDetail_SpatialFirstLineLate")]
		SpatialFirstLineLate,
	}

	[Static]
	interface CMFormatDescriptionPixelAspectRatioKeys {
		[Field ("kCMFormatDescriptionKey_PixelAspectRatioHorizontalSpacing")]
		NSString HorizontalSpacing { get; }

		[Field ("kCMFormatDescriptionKey_PixelAspectRatioVerticalSpacing")]
		NSString VerticalSpacing { get; }
	}

	[StrongDictionary ("CMFormatDescriptionPixelAspectRatioKeys", Suffix = "")]
	interface CMFormatDescriptionPixelAspectRatio {
		[NullAllowed]
		nint HorizontalSpacing { get; set; }

		[NullAllowed]
		nint VerticalSpacing { get; set; }
	}

	/// <summary>Enumerates the color primaries of video.</summary>
	enum CMFormatDescriptionColorPrimaries {
		/// <summary>ITU-R BT.709-2 (HD video) primaries.</summary>
		[Field ("kCMFormatDescriptionColorPrimaries_ITU_R_709_2")]
		ITU_R_709_2,

		/// <summary>EBU Tech. 3213-E primaries.</summary>
		[Field ("kCMFormatDescriptionColorPrimaries_EBU_3213")]
		EBU_3213,

		/// <summary>SMPTE C primaries.</summary>
		[Field ("kCMFormatDescriptionColorPrimaries_SMPTE_C")]
		SMPTE_C,

		/// <summary>DCI P3 primaries.</summary>
		[Field ("kCMFormatDescriptionColorPrimaries_DCI_P3")]
		DCI_P3,

		/// <summary>P3 primaries with a D65 white point.</summary>
		[Field ("kCMFormatDescriptionColorPrimaries_P3_D65")]
		P3_D65,

		/// <summary>ITU-R BT.2020 primaries.</summary>
		[Field ("kCMFormatDescriptionColorPrimaries_ITU_R_2020")]
		ITU_R_2020,

		/// <summary>P22 phosphor primaries.</summary>
		[Field ("kCMFormatDescriptionColorPrimaries_P22")]
		P22,
	}

	/// <summary>Enumerates the transfer functions of video.</summary>
	enum CMFormatDescriptionTransferFunction {
		/// <summary>The ITU-R BT.709-2 transfer function.</summary>
		[Field ("kCMFormatDescriptionTransferFunction_ITU_R_709_2")]
		ITU_R_709_2,

		/// <summary>The SMPTE 240M-1995 transfer function.</summary>
		[Field ("kCMFormatDescriptionTransferFunction_SMPTE_240M_1995")]
		SMPTE_240M_1995,

		/// <summary>Use the gamma value specified separately.</summary>
		[Field ("kCMFormatDescriptionTransferFunction_UseGamma")]
		UseGamma,

		/// <summary>The ITU-R BT.2020 transfer function.</summary>
		[Field ("kCMFormatDescriptionTransferFunction_ITU_R_2020")]
		ITU_R_2020,

		/// <summary>The SMPTE ST 428-1 transfer function.</summary>
		[Field ("kCMFormatDescriptionTransferFunction_SMPTE_ST_428_1")]
		SMPTE_ST_428_1,

		/// <summary>The SMPTE ST 2084 (Perceptual Quantizer, PQ) transfer function.</summary>
		[Field ("kCMFormatDescriptionTransferFunction_SMPTE_ST_2084_PQ")]
		SMPTE_ST_2084_PQ,

		/// <summary>The ITU-R BT.2100 Hybrid Log-Gamma (HLG) transfer function.</summary>
		[Field ("kCMFormatDescriptionTransferFunction_ITU_R_2100_HLG")]
		ITU_R_2100_HLG,

		/// <summary>A linear transfer function.</summary>
		[Field ("kCMFormatDescriptionTransferFunction_Linear")]
		Linear,

		/// <summary>The sRGB transfer function.</summary>
		[Field ("kCMFormatDescriptionTransferFunction_sRGB")]
		SRGB,
	}

	/// <summary>Enumerates the YCbCr matrices used to convert between YCbCr and RGB.</summary>
	enum CMFormatDescriptionYCbCrMatrix {
		/// <summary>The ITU-R BT.709-2 matrix.</summary>
		[Field ("kCMFormatDescriptionYCbCrMatrix_ITU_R_709_2")]
		ITU_R_709_2,

		/// <summary>The ITU-R BT.601-4 matrix.</summary>
		[Field ("kCMFormatDescriptionYCbCrMatrix_ITU_R_601_4")]
		ITU_R_601_4,

		/// <summary>The SMPTE 240M-1995 matrix.</summary>
		[Field ("kCMFormatDescriptionYCbCrMatrix_SMPTE_240M_1995")]
		SMPTE_240M_1995,

		/// <summary>The ITU-R BT.2020 matrix.</summary>
		[Field ("kCMFormatDescriptionYCbCrMatrix_ITU_R_2020")]
		ITU_R_2020,
	}

	/// <summary>Enumerates the locations of chroma samples relative to luma samples.</summary>
	enum CMFormatDescriptionChromaLocation {
		/// <summary>Chroma samples are horizontally co-sited with the left luma samples, and vertically centered between luma rows.</summary>
		[Field ("kCMFormatDescriptionChromaLocation_Left")]
		Left,

		/// <summary>Chroma samples are centered between the luma samples.</summary>
		[Field ("kCMFormatDescriptionChromaLocation_Center")]
		Center,

		/// <summary>Chroma samples are co-sited with the top left luma sample.</summary>
		[Field ("kCMFormatDescriptionChromaLocation_TopLeft")]
		TopLeft,

		/// <summary>Chroma samples are horizontally centered, and vertically co-sited with the top luma samples.</summary>
		[Field ("kCMFormatDescriptionChromaLocation_Top")]
		Top,

		/// <summary>Chroma samples are co-sited with the bottom left luma sample.</summary>
		[Field ("kCMFormatDescriptionChromaLocation_BottomLeft")]
		BottomLeft,

		/// <summary>Chroma samples are horizontally centered, and vertically co-sited with the bottom luma samples.</summary>
		[Field ("kCMFormatDescriptionChromaLocation_Bottom")]
		Bottom,

		/// <summary>Chroma samples are located as in DV 4:2:0 video.</summary>
		[Field ("kCMFormatDescriptionChromaLocation_DV420")]
		DV420,
	}

	/// <summary>Provides vendor identifiers for media format descriptions.</summary>
	[MacCatalyst (13, 1)]
	[Static]
	interface CMFormatDescriptionVendor {
		[Field ("kCMFormatDescriptionVendor_Apple")]
		NSString Apple { get; }
	}

	/// <summary>Provides keys for color components in text format description dictionaries.</summary>
	[MacCatalyst (13, 1)]
	[Static]
	interface CMTextFormatDescriptionColor {
		[Field ("kCMTextFormatDescriptionColor_Red")]
		NSString Red { get; }

		[Field ("kCMTextFormatDescriptionColor_Green")]
		NSString Green { get; }

		[Field ("kCMTextFormatDescriptionColor_Blue")]
		NSString Blue { get; }

		[Field ("kCMTextFormatDescriptionColor_Alpha")]
		NSString Alpha { get; }
	}

	/// <summary>Provides keys for the edges of a text format description's default text box.</summary>
	[MacCatalyst (13, 1)]
	[Static]
	interface CMTextFormatDescriptionRect {
		[Field ("kCMTextFormatDescriptionRect_Top")]
		NSString Top { get; }

		[Field ("kCMTextFormatDescriptionRect_Left")]
		NSString Left { get; }

		[Field ("kCMTextFormatDescriptionRect_Bottom")]
		NSString Bottom { get; }

		[Field ("kCMTextFormatDescriptionRect_Right")]
		NSString Right { get; }
	}

	/// <summary>Provides keys for default text styles in text format descriptions.</summary>
	[MacCatalyst (13, 1)]
	[Static]
	interface CMTextFormatDescriptionStyle {
		[Field ("kCMTextFormatDescriptionStyle_StartChar")]
		NSString StartChar { get; }

		[Field ("kCMTextFormatDescriptionStyle_Font")]
		NSString Font { get; }

		[Field ("kCMTextFormatDescriptionStyle_FontFace")]
		NSString FontFace { get; }

		[Field ("kCMTextFormatDescriptionStyle_ForegroundColor")]
		NSString ForegroundColor { get; }

		[Field ("kCMTextFormatDescriptionStyle_FontSize")]
		NSString FontSize { get; }

		[Field ("kCMTextFormatDescriptionStyle_EndChar")]
		NSString EndChar { get; }

		[Field ("kCMTextFormatDescriptionStyle_Height")]
		NSString Height { get; }

		[Field ("kCMTextFormatDescriptionStyle_Ascent")]
		NSString Ascent { get; }
	}

	/// <summary>Provides extension keys for QuickTime and 3GPP text format descriptions.</summary>
	[MacCatalyst (13, 1)]
	[Static]
	interface CMTextFormatDescriptionExtension {
		[Field ("kCMTextFormatDescriptionExtension_DisplayFlags")]
		NSString DisplayFlags { get; }

		[Field ("kCMTextFormatDescriptionExtension_BackgroundColor")]
		NSString BackgroundColor { get; }

		[Field ("kCMTextFormatDescriptionExtension_DefaultTextBox")]
		NSString DefaultTextBox { get; }

		[Field ("kCMTextFormatDescriptionExtension_DefaultStyle")]
		NSString DefaultStyle { get; }

		[Field ("kCMTextFormatDescriptionExtension_HorizontalJustification")]
		NSString HorizontalJustification { get; }

		[Field ("kCMTextFormatDescriptionExtension_VerticalJustification")]
		NSString VerticalJustification { get; }

		[Field ("kCMTextFormatDescriptionExtension_FontTable")]
		NSString FontTable { get; }

		[Field ("kCMTextFormatDescriptionExtension_TextJustification")]
		NSString TextJustification { get; }

		[Field ("kCMTextFormatDescriptionExtension_DefaultFontName")]
		NSString DefaultFontName { get; }
	}

	/// <summary>Provides extension keys for time-code format descriptions.</summary>
	[MacCatalyst (13, 1)]
	[Static]
	interface CMTimeCodeFormatDescriptionExtension {
		[Field ("kCMTimeCodeFormatDescriptionExtension_SourceReferenceName")]
		NSString SourceReferenceName { get; }
	}

	/// <summary>Provides keys for a time-code format description's source reference name dictionary.</summary>
	[MacCatalyst (13, 1)]
	[Static]
	interface CMTimeCodeFormatDescriptionKeys {
		[Field ("kCMTimeCodeFormatDescriptionKey_Value")]
		NSString Value { get; }

		[Field ("kCMTimeCodeFormatDescriptionKey_LangCode")]
		NSString LangCode { get; }
	}

	/// <summary>Specifies the serialization format for image descriptions.</summary>
	[MacCatalyst (13, 1)]
	enum CMImageDescriptionFlavor {
		/// <summary>The QuickTime Movie image description format.</summary>
		[Field ("kCMImageDescriptionFlavor_QuickTimeMovie")]
		QuickTimeMovie,

		/// <summary>The ISO family sample description format used in MP4 files.</summary>
		[Field ("kCMImageDescriptionFlavor_ISOFamily")]
		IsoFamily,

		/// <summary>The ISO family sample description format with additional rules for 3GPP files.</summary>
		[Field ("kCMImageDescriptionFlavor_3GPFamily")]
		ThreeGPFamily,

		/// <summary>The ISO family sample description format with Apple extensions for M4A, M4B, and M4V files.</summary>
		[iOS (16, 0), TV (16, 0), MacCatalyst (16, 0)]
		[Field ("kCMImageDescriptionFlavor_ISOFamilyWithAppleExtensions")]
		IsoFamilyWithAppleExtensions,
	}

	/// <summary>Specifies the serialization format for sound descriptions.</summary>
	[MacCatalyst (13, 1)]
	enum CMSoundDescriptionFlavor {
		/// <summary>The most backward-compatible QuickTime Movie sound description format, using version 1 where possible.</summary>
		[Field ("kCMSoundDescriptionFlavor_QuickTimeMovie")]
		QuickTimeMovie,

		/// <summary>The QuickTime Movie version 2 sound description format, without the legacy constant-bit-rate layout.</summary>
		[Field ("kCMSoundDescriptionFlavor_QuickTimeMovieV2")]
		QuickTimeMovieV2,

		/// <summary>The ISO family sample description format used in MP4 and M4A files.</summary>
		[Field ("kCMSoundDescriptionFlavor_ISOFamily")]
		IsoFamily,

		/// <summary>The ISO family sample description format with additional rules for 3GPP files.</summary>
		[Field ("kCMSoundDescriptionFlavor_3GPFamily")]
		ThreeGPFamily,
	}

	/// <summary>Enumerates the MPEG-2 video profiles, such as HDV and XDCAM.</summary>
	enum CMMPEG2VideoProfile : int {
		/// <summary>HDV 720p at 30 frames per second.</summary>
		HDV_720p30 = 0x68647631, // 'hdv1'
		/// <summary>HDV 1080i at 60 fields per second.</summary>
		HDV_1080i60 = 0x68647632, // 'hdv2'
		/// <summary>HDV 1080i at 50 fields per second.</summary>
		HDV_1080i50 = 0x68647633, // 'hdv3'
		/// <summary>HDV 720p at 24 frames per second.</summary>
		HDV_720p24 = 0x68647634, // 'hdv4'
		/// <summary>HDV 720p at 25 frames per second.</summary>
		HDV_720p25 = 0x68647635, // 'hdv5'
		/// <summary>HDV 1080p at 24 frames per second.</summary>
		HDV_1080p24 = 0x68647636, // 'hdv6'
		/// <summary>HDV 1080p at 25 frames per second.</summary>
		HDV_1080p25 = 0x68647637, // 'hdv7'
		/// <summary>HDV 1080p at 30 frames per second.</summary>
		HDV_1080p30 = 0x68647638, // 'hdv8'
		/// <summary>HDV 720p at 60 frames per second.</summary>
		HDV_720p60 = 0x68647639, // 'hdv9'
		/// <summary>HDV 720p at 50 frames per second.</summary>
		HDV_720p50 = 0x68647661, // 'hdva'
		/// <summary>XDCAM HD 1080i at 60 fields per second, with a variable bit rate of 35 Mbps.</summary>
		XDCAM_HD_1080i60_VBR35 = 0x78647632, // 'xdv2'
		/// <summary>XDCAM HD 1080i at 50 fields per second, with a variable bit rate of 35 Mbps.</summary>
		XDCAM_HD_1080i50_VBR35 = 0x78647633, // 'xdv3'
		/// <summary>XDCAM HD 1080p at 24 frames per second, with a variable bit rate of 35 Mbps.</summary>
		XDCAM_HD_1080p24_VBR35 = 0x78647636, // 'xdv6'
		/// <summary>XDCAM HD 1080p at 25 frames per second, with a variable bit rate of 35 Mbps.</summary>
		XDCAM_HD_1080p25_VBR35 = 0x78647637, // 'xdv7'
		/// <summary>XDCAM HD 1080p at 30 frames per second, with a variable bit rate of 35 Mbps.</summary>
		XDCAM_HD_1080p30_VBR35 = 0x78647638, // 'xdv8'
		/// <summary>XDCAM EX 720p at 24 frames per second, with a variable bit rate of 35 Mbps.</summary>
		XDCAM_EX_720p24_VBR35 = 0x78647634, // 'xdv4'
		/// <summary>XDCAM EX 720p at 25 frames per second, with a variable bit rate of 35 Mbps.</summary>
		XDCAM_EX_720p25_VBR35 = 0x78647635, // 'xdv5'
		/// <summary>XDCAM EX 720p at 30 frames per second, with a variable bit rate of 35 Mbps.</summary>
		XDCAM_EX_720p30_VBR35 = 0x78647631, // 'xdv1'
		/// <summary>XDCAM EX 720p at 50 frames per second, with a variable bit rate of 35 Mbps.</summary>
		XDCAM_EX_720p50_VBR35 = 0x78647661, // 'xdva'
		/// <summary>XDCAM EX 720p at 60 frames per second, with a variable bit rate of 35 Mbps.</summary>
		XDCAM_EX_720p60_VBR35 = 0x78647639, // 'xdv9'
		/// <summary>XDCAM EX 1080i at 60 fields per second, with a variable bit rate of 35 Mbps.</summary>
		XDCAM_EX_1080i60_VBR35 = 0x78647662, // 'xdvb'
		/// <summary>XDCAM EX 1080i at 50 fields per second, with a variable bit rate of 35 Mbps.</summary>
		XDCAM_EX_1080i50_VBR35 = 0x78647663, // 'xdvc'
		/// <summary>XDCAM EX 1080p at 24 frames per second, with a variable bit rate of 35 Mbps.</summary>
		XDCAM_EX_1080p24_VBR35 = 0x78647664, // 'xdvd'
		/// <summary>XDCAM EX 1080p at 25 frames per second, with a variable bit rate of 35 Mbps.</summary>
		XDCAM_EX_1080p25_VBR35 = 0x78647665, // 'xdve'
		/// <summary>XDCAM EX 1080p at 30 frames per second, with a variable bit rate of 35 Mbps.</summary>
		XDCAM_EX_1080p30_VBR35 = 0x78647666, // 'xdvf'
		/// <summary>XDCAM HD422 720p at 50 frames per second, with a constant bit rate of 50 Mbps.</summary>
		XDCAM_HD422_720p50_CBR50 = 0x78643561, // 'xd5a'
		/// <summary>XDCAM HD422 720p at 60 frames per second, with a constant bit rate of 50 Mbps.</summary>
		XDCAM_HD422_720p60_CBR50 = 0x78643539, // 'xd59'
		/// <summary>XDCAM HD422 1080i at 60 fields per second, with a constant bit rate of 50 Mbps.</summary>
		XDCAM_HD422_1080i60_CBR50 = 0x78643562, // 'xd5b'
		/// <summary>XDCAM HD422 1080i at 50 fields per second, with a constant bit rate of 50 Mbps.</summary>
		XDCAM_HD422_1080i50_CBR50 = 0x78643563, // 'xd5c'
		/// <summary>XDCAM HD422 1080p at 24 frames per second, with a constant bit rate of 50 Mbps.</summary>
		XDCAM_HD422_1080p24_CBR50 = 0x78643564, // 'xd5d'
		/// <summary>XDCAM HD422 1080p at 25 frames per second, with a constant bit rate of 50 Mbps.</summary>
		XDCAM_HD422_1080p25_CBR50 = 0x78643565, // 'xd5e'
		/// <summary>XDCAM HD422 1080p at 30 frames per second, with a constant bit rate of 50 Mbps.</summary>
		XDCAM_HD422_1080p30_CBR50 = 0x78643566, // 'xd5f'
		/// <summary>XDCAM HD at 540p.</summary>
		XDCAM_HD_540p = 0x78646864, // 'xdhd'
		/// <summary>XDCAM HD422 at 540p.</summary>
		XDCAM_HD422_540p = 0x78646832, // 'xdh2'
		/// <summary>XDCAM HD422 720p at 24 frames per second, with a constant bit rate of 50 Mbps.</summary>
		XDCAM_HD422_720p24_CBR50 = 0x78643534, // 'xd54'
		/// <summary>XDCAM HD422 720p at 25 frames per second, with a constant bit rate of 50 Mbps.</summary>
		XDCAM_HD422_720p25_CBR50 = 0x78643535, // 'xd55'
		/// <summary>XDCAM HD422 720p at 30 frames per second, with a constant bit rate of 50 Mbps.</summary>
		XDCAM_HD422_720p30_CBR50 = 0x78643531, // 'xd51'
		/// <summary>The XF codec profile.</summary>
		XF = 0x78667a31, // 'xfz1'
	}

	/// <summary>Enumerates how the alpha channel is stored in a video format description.</summary>
	enum CMFormatDescriptionAlphaChannelMode {
		/// <summary>The color values aren't premultiplied by the alpha value.</summary>
		[Field ("kCMFormatDescriptionAlphaChannelMode_StraightAlpha")]
		StraightAlpha,

		/// <summary>The color values are premultiplied by the alpha value.</summary>
		[Field ("kCMFormatDescriptionAlphaChannelMode_PremultipliedAlpha")]
		PremultipliedAlpha,
	}

	/// <summary>Enumerates the log transfer functions of video.</summary>
	[iOS (17, 2), TV (17, 2), Mac (14, 2), MacCatalyst (17, 2)]
	enum CMFormatDescriptionLogTransferFunction {
		/// <summary>The Apple Log transfer function.</summary>
		[Field ("kCMFormatDescriptionLogTransferFunction_AppleLog")]
		AppleLog,

		/// <summary>The Apple Log 2 transfer function.</summary>
		[MacCatalyst (27, 0), TV (27, 0), Mac (27, 0), iOS (27, 0)]
		[Field ("kCMFormatDescriptionLogTransferFunction_AppleLog2")]
		AppleLog2,
	}

	/// <summary>Enumerates the hero eye of stereoscopic video, the eye whose view is used for monoscopic display.</summary>
	[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
	enum CMFormatDescriptionHeroEye {
		/// <summary>The left eye.</summary>
		[Field ("kCMFormatDescriptionHeroEye_Left")]
		Left,

		/// <summary>The right eye.</summary>
		[Field ("kCMFormatDescriptionHeroEye_Right")]
		Right,
	}

	/// <summary>Provides keys for Core Media metadata format descriptions.</summary>
	[Static]
	interface CMMetadataFormatDescriptionKeys {
		[Field ("kCMMetadataFormatDescriptionKey_Namespace")]
		NSString Namespace { get; }

		[Field ("kCMMetadataFormatDescriptionKey_Value")]
		NSString Value { get; }

		[Field ("kCMMetadataFormatDescriptionKey_LocalID")]
		NSString LocalId { get; }

		[Field ("kCMMetadataFormatDescriptionKey_DataType")]
		NSString DataType { get; }

		[Field ("kCMMetadataFormatDescriptionKey_DataTypeNamespace")]
		NSString DataTypeNamespace { get; }

		[Field ("kCMMetadataFormatDescriptionKey_ConformingDataTypes")]
		NSString ConformingDataTypes { get; }

		[Field ("kCMMetadataFormatDescriptionKey_LanguageTag")]
		NSString LanguageTag { get; }

		[Field ("kCMMetadataFormatDescriptionKey_StructuralDependency")]
		NSString StructuralDependency { get; }

		[Field ("kCMMetadataFormatDescriptionKey_SetupData")]
		NSString SetupData { get; }

		/// <summary>Gets the key for a human-readable description of the metadata.</summary>
		[iOS (27, 0), TV (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
		[Field ("kCMMetadataFormatDescriptionKey_HumanReadableString")]
		NSString HumanReadableString { get; }
	}

	/// <summary>Provides keys for Core Media metadata format description specifications.</summary>
	[iOS (27, 0), TV (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
	[Static]
	interface CMMetadataFormatDescriptionMetadataSpecificationKeys {
		/// <summary>Gets the key for a human-readable description of the metadata specification.</summary>
		[Field ("kCMMetadataFormatDescriptionMetadataSpecificationKey_HumanReadableString")]
		NSString HumanReadableString { get; }
	}

	[StrongDictionary ("CMMetadataFormatDescriptionKeys", Suffix = "")]
	interface CMMetadataFormatDescription {
		/// <summary>Gets or sets the namespace identifier for the metadata key.</summary>
		uint Namespace { get; set; }

		/// <summary>Gets or sets the metadata key itself, as binary data.</summary>
		NSData Value { get; set; }

		/// <summary>Gets or sets the local identifier for the metadata key.</summary>
		uint LocalId { get; set; }

		/// <summary>Gets or sets the metadata data type identifier as binary data.</summary>
		NSData DataType { get; set; }

		/// <summary>Gets or sets the namespace identifier for the metadata data type.</summary>
		int DataTypeNamespace { get; set; }

		/* Not sure what this is supposed to be, headers say "CFArray(CFDictionary) of DataType and DataTypeNamespace", which is not really clear, so binding as NSObject for now */
		/// <summary>Gets or sets the object describing the data types to which the metadata conforms.</summary>
		/// <value>An array of dictionaries containing data type identifiers and their namespaces.</value>
		NSObject ConformingDataTypes { get; set; }

		/// <summary>Gets or sets the language tag for the metadata.</summary>
		string LanguageTag { get; set; }

		/// <summary>Gets or sets the dictionary describing the metadata's structural dependencies.</summary>
		NSDictionary StructuralDependency { get; set; }

		/// <summary>Gets or sets the setup data for interpreting the metadata.</summary>
		NSData SetupData { get; set; }

		/// <summary>Gets or sets the human-readable description of the metadata.</summary>
		[iOS (27, 0), TV (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
		string HumanReadableString { get; set; }
	}

	[Static]
	interface CMFormatDescriptionExtensionKeys {
		[Field ("kCMFormatDescriptionExtension_OriginalCompressionSettings")]
		NSString OriginalCompressionSettings { get; }

		[Field ("kCMFormatDescriptionExtension_SampleDescriptionExtensionAtoms")]
		NSString SampleDescriptionExtensionAtoms { get; }

		[Field ("kCMFormatDescriptionExtension_VerbatimSampleDescription")]
		NSString VerbatimSampleDescription { get; }

		[Field ("kCMFormatDescriptionExtension_VerbatimISOSampleEntry")]
		NSString VerbatimISOSampleEntry { get; }

		[Field ("kCMFormatDescriptionExtension_FormatName")]
		NSString FormatName { get; }

		[Field ("kCMFormatDescriptionExtension_Depth")]
		NSString Depth { get; }

		[Field ("kCMFormatDescriptionExtension_CleanAperture")]
		NSString CleanAperture { get; }

		[Field ("kCMFormatDescriptionExtension_FieldCount")]
		NSString FieldCount { get; }

		[Field ("kCMFormatDescriptionExtension_FieldDetail")]
		NSString FieldDetail { get; }

		[Field ("kCMFormatDescriptionExtension_PixelAspectRatio")]
		NSString PixelAspectRatio { get; }

		[Field ("kCMFormatDescriptionExtension_ColorPrimaries")]
		NSString ColorPrimaries { get; }

		[Field ("kCMFormatDescriptionExtension_TransferFunction")]
		NSString TransferFunction { get; }

		[Field ("kCMFormatDescriptionExtension_GammaLevel")]
		NSString GammaLevel { get; }

		[Field ("kCMFormatDescriptionExtension_YCbCrMatrix")]
		NSString YCbCrMatrix { get; }

		[Field ("kCMFormatDescriptionExtension_FullRangeVideo")]
		NSString FullRangeVideo { get; }

		[Field ("kCMFormatDescriptionExtension_ICCProfile")]
		NSString ICCProfile { get; }

		[Field ("kCMFormatDescriptionExtension_BytesPerRow")]
		NSString BytesPerRow { get; }

		[Field ("kCMFormatDescriptionExtension_ChromaLocationTopField")]
		NSString ChromaLocationTopField { get; }

		[Field ("kCMFormatDescriptionExtension_ChromaLocationBottomField")]
		NSString ChromaLocationBottomField { get; }

		[Field ("kCMFormatDescriptionConformsToMPEG2VideoProfile")]
		NSString ConformsToMPEG2VideoProfile { get; }

		[iOS (14, 0), TV (14, 0)]
		[Field ("kCMFormatDescriptionExtension_ProtectedContentOriginalFormat")]
		NSString ProtectedContentOriginalFormat { get; }

		[Field ("kCMFormatDescriptionExtension_TemporalQuality")]
		NSString TemporalQuality { get; }

		[Field ("kCMFormatDescriptionExtension_SpatialQuality")]
		NSString SpatialQuality { get; }

		[Field ("kCMFormatDescriptionExtension_VerbatimImageDescription")]
		NSString VerbatimImageDescription { get; }

		[Field ("kCMFormatDescriptionExtension_Version")]
		NSString Version { get; }

		[Field ("kCMFormatDescriptionExtension_RevisionLevel")]
		NSString RevisionLevel { get; }

		[Field ("kCMFormatDescriptionExtension_Vendor")]
		NSString Vendor { get; }

		[Field ("kCMFormatDescriptionExtension_MasteringDisplayColorVolume")]
		NSString MasteringDisplayColorVolume { get; }

		[Field ("kCMFormatDescriptionExtension_ContentLightLevelInfo")]
		NSString ContentLightLevelInfo { get; }

		[Field ("kCMFormatDescriptionExtensionKey_MetadataKeyTable")]
		NSString MetadataKeyTable { get; }

		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		[Field ("kCMFormatDescriptionExtension_ContentColorVolume")]
		NSString ContentColorVolume { get; }

		[Field ("kCMFormatDescriptionExtension_AlternativeTransferCharacteristics")]
		NSString AlternativeTransferCharacteristics { get; }

		[Field ("kCMFormatDescriptionExtension_AuxiliaryTypeInfo")]
		NSString AuxiliaryTypeInfo { get; }

		[Field ("kCMFormatDescriptionExtension_AlphaChannelMode")]
		NSString AlphaChannelMode { get; }

		[Field ("kCMFormatDescriptionExtension_ContainsAlphaChannel")]
		NSString ContainsAlphaChannel { get; }

		[iOS (15, 0), TV (15, 0)]
		[Field ("kCMFormatDescriptionExtension_BitsPerComponent")]
		NSString BitsPerComponent { get; }

		[iOS (15, 0), TV (15, 0)]
		[Field ("kCMFormatDescriptionExtension_HorizontalFieldOfView")]
		NSString HorizontalFieldOfView { get; }

		[iOS (15, 0), TV (15, 0)]
		[Field ("kCMFormatDescriptionExtension_AmbientViewingEnvironment")]
		NSString AmbientViewingEnvironment { get; }

		[iOS (17, 2), TV (17, 2), Mac (14, 2), MacCatalyst (17, 2)]
		[Field ("kCMFormatDescriptionExtension_LogTransferFunction")]
		NSString LogTransferFunction { get; }

		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		[Field ("kCMFormatDescriptionExtension_HeroEye")]
		NSString HeroEye { get; }

		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		[Field ("kCMFormatDescriptionExtension_StereoCameraBaseline")]
		NSString StereoCameraBaseline { get; }

		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		[Field ("kCMFormatDescriptionExtension_HorizontalDisparityAdjustment")]
		NSString HorizontalDisparityAdjustment { get; }

		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		[Field ("kCMFormatDescriptionExtension_HasLeftStereoEyeView")]
		NSString HasLeftStereoEyeView { get; }

		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		[Field ("kCMFormatDescriptionExtension_HasRightStereoEyeView")]
		NSString HasRightStereoEyeView { get; }

		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		[Field ("kCMFormatDescriptionExtension_HasAdditionalViews")]
		NSString HasAdditionalViews { get; }

		[iOS (18, 0), TV (18, 0), Mac (15, 0), MacCatalyst (18, 0)]
		[Field ("kCMFormatDescriptionExtension_ProjectionKind")]
		NSString ProjectionKind { get; }

		[iOS (18, 0), TV (18, 0), Mac (15, 0), MacCatalyst (18, 0)]
		[Field ("kCMFormatDescriptionExtension_ViewPackingKind")]
		NSString ViewPackingKind { get; }

		[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kCMFormatDescriptionExtension_CameraCalibrationDataLensCollection")]
		NSString CameraCalibrationDataLensCollection { get; }
	}

	[StrongDictionary ("CMFormatDescriptionExtensionKeys", Suffix = "")]
	interface CMFormatDescriptionExtensions {
		NSDictionary<NSString, NSObject> OriginalCompressionSettings { get; set; }

		NSDictionary<NSString, NSObject> SampleDescriptionExtensionAtoms { get; set; }

		NSData VerbatimSampleDescription { get; set; }

		NSData VerbatimISOSampleEntry { get; set; }

		string FormatName { get; set; }

		/// <seealso>http://developer.apple.com/qa/qa2001/qa1183.html </seealso>
		int Depth { get; set; }

		CMFormatDescriptionCleanAperture CleanAperture { get; set; }

		int FieldCount { get; set; }

		CMFormatDescriptionFieldDetail FieldDetail { get; set; }

		CMFormatDescriptionPixelAspectRatio PixelAspectRatio { get; set; }

		CMFormatDescriptionColorPrimaries ColorPrimaries { get; set; }

		CMFormatDescriptionTransferFunction TransferFunction { get; set; }

		nint GammaLevel { get; set; }

		CMFormatDescriptionYCbCrMatrix YCbCrMatrix { get; set; }

		bool FullRangeVideo { get; set; }

		NSData ICCProfile { get; set; }

		int BytesPerRow { get; set; }

		CMFormatDescriptionChromaLocation ChromaLocationTopField { get; set; }

		CMFormatDescriptionChromaLocation ChromaLocationBottomField { get; set; }

		CMMPEG2VideoProfile ConformsToMPEG2VideoProfile { get; set; }

		[iOS (14, 0), TV (14, 0)]
		int ProtectedContentOriginalFormat { get; set; }

		NSNumber TemporalQuality { get; set; }

		NSNumber SpatialQuality { get; set; }

		string VerbatimImageDescription { get; set; }

		int Version { get; set; }

		int RevisionLevel { get; set; }

		NSString Vendor { get; set; }

		NSData MasteringDisplayColorVolume { get; set; }

		NSData ContentLightLevelInfo { get; set; }

		/// <summary>Gets or sets the metadata key table in the format description extensions.</summary>
		CMMetadataFormatDescription MetadataKeyTable { get; set; }

		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		NSData ContentColorVolume { get; set; }

		// not strongly typed to CMFormatDescriptionTransferFunction_ because other values are allowed as well
		NSString AlternativeTransferCharacteristics { get; set; }

		string AuxiliaryTypeInfo { get; set; }

		CMFormatDescriptionAlphaChannelMode AlphaChannelMode { get; set; }

		bool ContainsAlphaChannel { get; set; }

		[iOS (15, 0), TV (15, 0)]
		int BitsPerComponent { get; set; }

		[iOS (15, 0), TV (15, 0)]
		nint HorizontalFieldOfView { get; set; }

		[iOS (15, 0), TV (15, 0)]
		NSData AmbientViewingEnvironment { get; set; }

		[iOS (17, 2), TV (17, 2), Mac (14, 2), MacCatalyst (17, 2)]
		// not strongly typed to CMFormatDescriptionLogTransferFunction because other values are allowed as well
		NSString LogTransferFunction { get; set; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		CMFormatDescriptionHeroEye HeroEye { get; set; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		uint StereoCameraBaseline { get; set; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		int HorizontalDisparityAdjustment { get; set; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		bool HasLeftStereoEyeView { get; set; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		bool HasRightStereoEyeView { get; set; }

		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		bool HasAdditionalViews { get; set; }

		[iOS (18, 0), NoTV, Mac (15, 0), MacCatalyst (18, 0)]
		CMFormatDescriptionProjectionKind ProjectionKind { get; set; }

		[iOS (18, 0), NoTV, Mac (15, 0), MacCatalyst (18, 0)]
		CMFormatDescriptionViewPackingKind ViewPackingKind { get; set; }

		/// <summary>Gets or sets the camera calibration data for the lenses used to capture the video.</summary>
		[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
		CMCompressionPropertyCameraCalibration [] CameraCalibrationDataLensCollection { get; set; }
	}


	/// <summary>Enumerates the lens algorithms used in camera calibration data.</summary>
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	enum CMFormatDescriptionCameraCalibrationLensAlgorithmKind {
		/// <summary>A parametric lens model.</summary>
		[Field ("kCMFormatDescriptionCameraCalibrationLensAlgorithmKind_ParametricLens")]
		ParametricLens,
	}

	/// <summary>Enumerates the lens domains used in camera calibration data.</summary>
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	enum CMFormatDescriptionCameraCalibrationLensDomain {
		/// <summary>The color domain.</summary>
		[Field ("kCMFormatDescriptionCameraCalibrationLensDomain_Color")]
		Color,
	}

	/// <summary>Enumerates the roles of a lens in camera calibration data.</summary>
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	enum CMFormatDescriptionCameraCalibrationLensRole {
		/// <summary>The lens is the only lens of a single-lens camera.</summary>
		[Field ("kCMFormatDescriptionCameraCalibrationLensRole_Mono")]
		Mono,

		/// <summary>The lens is the left lens of a stereo camera.</summary>
		[Field ("kCMFormatDescriptionCameraCalibrationLensRole_Left")]
		Left,

		/// <summary>The lens is the right lens of a stereo camera.</summary>
		[Field ("kCMFormatDescriptionCameraCalibrationLensRole_Right")]
		Right,
	}

	/// <summary>Enumerates the origins of the extrinsic parameters in camera calibration data.</summary>
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	enum CMFormatDescriptionCameraCalibrationExtrinsicOriginSource {
		/// <summary>The origin is the baseline of a stereo camera system.</summary>
		[Field ("kCMFormatDescriptionCameraCalibrationExtrinsicOriginSource_StereoCameraSystemBaseline")]
		StereoCameraSystemBaseline,
	}

	// There's an almost identical mirror of this class in VideoToolbox (as VTCompressionPropertyCameraCalibrationKey),
	// which should probably be updated if this class is updated.
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[Static]
	interface CMCompressionPropertyCameraCalibrationKey {
		[Field ("kCMFormatDescriptionCameraCalibration_LensAlgorithmKind")]
		NSString LensAlgorithmKind { get; } // CMFormatDescriptionCameraCalibrationLensAlgorithmKind

		[Field ("kCMFormatDescriptionCameraCalibration_LensDomain")]
		NSString LensDomain { get; } // CMFormatDescriptionCameraCalibrationLensDomain

		[Field ("kCMFormatDescriptionCameraCalibration_LensIdentifier")]
		NSString LensIdentifier { get; } // int

		[Field ("kCMFormatDescriptionCameraCalibration_LensRole")]
		NSString LensRole { get; } // CMFormatDescriptionCameraCalibrationLensRole

		[Field ("kCMFormatDescriptionCameraCalibration_LensDistortions")]
		NSString LensDistortions { get; } // float[]

		[Field ("kCMFormatDescriptionCameraCalibration_LensFrameAdjustmentsPolynomialX")]
		NSString LensFrameAdjustmentsPolynomialX { get; } // float[]

		[Field ("kCMFormatDescriptionCameraCalibration_LensFrameAdjustmentsPolynomialY")]
		NSString LensFrameAdjustmentsPolynomialY { get; } // float[]

		[Field ("kCMFormatDescriptionCameraCalibration_RadialAngleLimit")]
		NSString RadialAngleLimit { get; } // float

		[Field ("kCMFormatDescriptionCameraCalibration_IntrinsicMatrix")]
		NSString IntrinsicMatrix { get; }

		[Field ("kCMFormatDescriptionCameraCalibration_IntrinsicMatrixProjectionOffset")]
		NSString IntrinsicMatrixProjectionOffset { get; } // float

		[Field ("kCMFormatDescriptionCameraCalibration_IntrinsicMatrixReferenceDimensions")]
		NSString IntrinsicMatrixReferenceDimensions { get; } // "CGSize dictionary" = ??

		[Field ("kCMFormatDescriptionCameraCalibration_ExtrinsicOriginSource")]
		NSString ExtrinsicOriginSource { get; } // CMFormatDescriptionCameraCalibrationExtrinsicOriginSource

		[Field ("kCMFormatDescriptionCameraCalibration_ExtrinsicOrientationQuaternion")]
		NSString ExtrinsicOrientationQuaternion { get; } // float[]

		[Field ("kCMFormatDescriptionExtension_ConvertedFromExternalSphericalTags")]
		NSString ConvertedFromExternalSphericalTags { get; } // not in VTCompressionPropertyCameraCalibrationKey

		// There's an almost identical mirror of this class in VideoToolbox (as VTCompressionPropertyCameraCalibrationKey)
		// which should probably be updated if this class is updated.
	}

	// There's an almost identical mirror of this class in VideoToolbox (as VTCompressionPropertyCameraCalibration),
	// which should probably be updated if this class is updated.
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[StrongDictionary ("CMCompressionPropertyCameraCalibrationKey", Suffix = "")]
	interface CMCompressionPropertyCameraCalibration {
		CMFormatDescriptionCameraCalibrationLensAlgorithmKind LensAlgorithmKind { get; set; }
		CMFormatDescriptionCameraCalibrationLensDomain LensDomain { get; set; }
		int LensIdentifier { get; set; }
		CMFormatDescriptionCameraCalibrationLensRole LensRole { get; set; }
		float [] LensDistortions { get; set; } // CFArray[CFNumber(float)]
		float RadialAngleLimit { get; set; }
		float [] LensFrameAdjustmentsPolynomialX { get; set; } // CFArray[CFNumber(float)]
		float [] LensFrameAdjustmentsPolynomialY { get; set; } // CFArray[CFNumber(float)]
		NMatrix3 IntrinsicMatrix { get; set; }
		float IntrinsicMatrixProjectionOffset { get; set; }
		CGSizeDictionary IntrinsicMatrixReferenceDimensions { get; set; }
		CMFormatDescriptionCameraCalibrationExtrinsicOriginSource ExtrinsicOriginSource { get; set; }
		float [] ExtrinsicOrientationQuaternion { get; set; } // CFArray[CFNumber(float)]
		bool ConvertedFromExternalSphericalTags { get; set; } // not in VTCompressionPropertyCameraCalibration

		// There's an almost identical mirror of this class in VideoToolbox (as VTCompressionPropertyCameraCalibration),
		// which should probably be updated if this class is updated.
	}

	/// <summary>Class that manages the repetitive allocation and deallocation of large blocks of memory.</summary>
	///     
	///     <!-- TODO: No Apple documentation on this as of 2013-05-01 -->
	[MacCatalyst (13, 1)]
	[Partial]
	interface CMMemoryPool {

		[Internal]
		[Field ("kCMMemoryPoolOption_AgeOutPeriod")]
		IntPtr AgeOutPeriodSelector { get; }
	}

	[Partial]
	interface CMClock {
		/// <summary>Identifies the notification posted when a display enters or leaves genlock mode.</summary>
		/// <remarks>
		///   This notification is posted through the native CoreMedia <c>CMNotificationCenter</c>, not <see cref="NSNotificationCenter" />.
		///   Its payload contains a boolean value under <see cref="AnyDisplayIsSynchronizedToLockedGenlockSignalKey" />.
		/// </remarks>
		[NoiOS, NoTV, Mac (27, 0), MacCatalyst (27, 0)]
		[Field ("kCMGenlockClockNotification_DisplayGenlockModeChanged")]
		NSString DisplayGenlockModeChangedNotification { get; }

		/// <summary>Identifies the boolean payload value indicating whether any display is synchronized to a locked genlock signal.</summary>
		[NoiOS, NoTV, Mac (27, 0), MacCatalyst (27, 0)]
		[Field ("kCMGenlockClockNotificationPayload_AnyDisplayIsSynchronizedToLockedGenlockSignal")]
		NSString AnyDisplayIsSynchronizedToLockedGenlockSignalKey { get; }
	}

	/// <summary>Enumerates the projections of video.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	public enum CMFormatDescriptionProjectionKind {
		/// <summary>Standard rectilinear (flat) projection.</summary>
		[Field ("kCMFormatDescriptionProjectionKind_Rectilinear")]
		Rectilinear,

		/// <summary>Equirectangular projection, covering 360 degrees.</summary>
		[Field ("kCMFormatDescriptionProjectionKind_Equirectangular")]
		Equirectangular,

		/// <summary>Half equirectangular projection, covering 180 degrees.</summary>
		[Field ("kCMFormatDescriptionProjectionKind_HalfEquirectangular")]
		HalfEquirectangular,

		/// <summary>A parametric immersive projection.</summary>
		[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kCMFormatDescriptionProjectionKind_ParametricImmersive")]
		ParametricImmersive,

		/// <summary>The Apple Immersive Video projection.</summary>
		[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kCMFormatDescriptionProjectionKind_AppleImmersiveVideo")]
		AppleImmersiveVideo,
	}

	/// <summary>Enumerates how the views of stereoscopic video are packed into a single frame.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	public enum CMFormatDescriptionViewPackingKind {
		/// <summary>The views are packed side by side.</summary>
		[Field ("kCMFormatDescriptionViewPackingKind_SideBySide")]
		SideBySide,

		/// <summary>The views are packed one over the other.</summary>
		[Field ("kCMFormatDescriptionViewPackingKind_OverUnder")]
		OverUnder,
	}

	[Static]
	[Internal]
	[MacCatalyst (13, 1)]
	interface CMTextMarkupAttributesKeys {
		[Internal]
		[Field ("kCMTextMarkupAttribute_ForegroundColorARGB")]
		NSString ForegroundColorARGB { get; }

		[Internal]
		[Field ("kCMTextMarkupAttribute_BackgroundColorARGB")]
		NSString BackgroundColorARGB { get; }

		[Internal]
		[Field ("kCMTextMarkupAttribute_BoldStyle")]
		NSString BoldStyle { get; }

		[Internal]
		[Field ("kCMTextMarkupAttribute_ItalicStyle")]
		NSString ItalicStyle { get; }

		[Internal]
		[Field ("kCMTextMarkupAttribute_UnderlineStyle")]
		NSString UnderlineStyle { get; }

		[Internal]
		[Field ("kCMTextMarkupAttribute_FontFamilyName")]
		NSString FontFamilyName { get; }

		[Internal]
		[Field ("kCMTextMarkupAttribute_RelativeFontSize")]
		NSString RelativeFontSize { get; }

		[Internal]
		[Field ("kCMTextMarkupAttribute_BaseFontSizePercentageRelativeToVideoHeight")]
		NSString BaseFontSizePercentageRelativeToVideoHeight { get; }
	}

	[Static]
	[Internal]
	[MacCatalyst (13, 1)]
	interface CMSampleAttachmentKey {
		[Field ("kCMSampleAttachmentKey_NotSync")]
		NSString NotSync { get; }

		[Field ("kCMSampleAttachmentKey_PartialSync")]
		NSString PartialSync { get; }

		[Field ("kCMSampleAttachmentKey_HasRedundantCoding")]
		NSString HasRedundantCoding { get; }

		[Field ("kCMSampleAttachmentKey_IsDependedOnByOthers")]
		NSString IsDependedOnByOthers { get; }

		[Field ("kCMSampleAttachmentKey_DependsOnOthers")]
		NSString DependsOnOthers { get; }

		[Field ("kCMSampleAttachmentKey_EarlierDisplayTimesAllowed")]
		NSString EarlierDisplayTimesAllowed { get; }

		[Field ("kCMSampleAttachmentKey_DisplayImmediately")]
		NSString DisplayImmediately { get; }

		[Field ("kCMSampleAttachmentKey_DoNotDisplay")]
		NSString DoNotDisplay { get; }

		[Field ("kCMSampleBufferAttachmentKey_ResetDecoderBeforeDecoding")]
		NSString ResetDecoderBeforeDecoding { get; }

		[Field ("kCMSampleBufferAttachmentKey_DrainAfterDecoding")]
		NSString DrainAfterDecoding { get; }

		[Field ("kCMSampleBufferAttachmentKey_PostNotificationWhenConsumed")]
		NSString PostNotificationWhenConsumedKey { get; }

		[Field ("kCMSampleBufferAttachmentKey_ResumeOutput")]
		NSString ResumeOutputKey { get; }

		[Field ("kCMSampleBufferAttachmentKey_TransitionID")]
		NSString TransitionIdKey { get; }

		[Field ("kCMSampleBufferAttachmentKey_TrimDurationAtStart")]
		NSString TrimDurationAtStartKey { get; }

		[Field ("kCMSampleBufferAttachmentKey_TrimDurationAtEnd")]
		NSString TrimDurationAtEndKey { get; }

		[Field ("kCMSampleBufferAttachmentKey_SpeedMultiplier")]
		NSString SpeedMultiplierKey { get; }

		[Field ("kCMSampleBufferAttachmentKey_Reverse")]
		NSString Reverse { get; }

		[Field ("kCMSampleBufferAttachmentKey_FillDiscontinuitiesWithSilence")]
		NSString FillDiscontinuitiesWithSilence { get; }

		[Field ("kCMSampleBufferAttachmentKey_EmptyMedia")]
		NSString EmptyMedia { get; }

		[Field ("kCMSampleBufferAttachmentKey_PermanentEmptyMedia")]
		NSString PermanentEmptyMedia { get; }

		[Field ("kCMSampleBufferAttachmentKey_DisplayEmptyMediaImmediately")]
		NSString DisplayEmptyMediaImmediately { get; }

		[Field ("kCMSampleBufferAttachmentKey_EndsPreviousSampleDuration")]
		NSString EndsPreviousSampleDuration { get; }

		[Field ("kCMSampleBufferAttachmentKey_SampleReferenceURL")]
		NSString SampleReferenceUrlKey { get; }

		[Field ("kCMSampleBufferAttachmentKey_SampleReferenceByteOffset")]
		NSString SampleReferenceByteOffsetKey { get; }

		[Field ("kCMSampleBufferAttachmentKey_GradualDecoderRefresh")]
		NSString GradualDecoderRefreshKey { get; }

		[NoMac]
		[MacCatalyst (13, 1)]
		[Field ("kCMSampleBufferAttachmentKey_DroppedFrameReason")]
		NSString DroppedFrameReason { get; }

		[NoMac]
		[MacCatalyst (13, 1)]
		[Field ("kCMSampleBufferAttachmentKey_StillImageLensStabilizationInfo")]
		NSString StillImageLensStabilizationInfo { get; }

		[NoMac]
		[MacCatalyst (13, 1)]
		[Field ("kCMSampleBufferLensStabilizationInfo_Active")]
		NSString BufferLensStabilizationInfo_Active { get; }

		[NoMac]
		[MacCatalyst (13, 1)]
		[Field ("kCMSampleBufferLensStabilizationInfo_OutOfRange")]
		NSString BufferLensStabilizationInfo_OutOfRange { get; }

		[NoMac]
		[MacCatalyst (13, 1)]
		[Field ("kCMSampleBufferLensStabilizationInfo_Unavailable")]
		NSString BufferLensStabilizationInfo_Unavailable { get; }

		[NoMac]
		[MacCatalyst (13, 1)]
		[Field ("kCMSampleBufferLensStabilizationInfo_Off")]
		NSString BufferLensStabilizationInfo_Off { get; }

		[MacCatalyst (13, 1)]
		[Field ("kCMSampleAttachmentKey_HEVCTemporalLevelInfo")]
		NSString HevcTemporalLevelInfoKey { get; }

		[MacCatalyst (13, 1)]
		[Field ("kCMSampleAttachmentKey_HEVCTemporalSubLayerAccess")]
		NSString HevcTemporalSubLayerAccessKey { get; }

		[MacCatalyst (13, 1)]
		[Field ("kCMSampleAttachmentKey_HEVCStepwiseTemporalSubLayerAccess")]
		NSString HevcStepwiseTemporalSubLayerAccessKey { get; }

		[MacCatalyst (13, 1)]
		[Field ("kCMSampleAttachmentKey_HEVCSyncSampleNALUnitType")]
		NSString HevcSyncSampleNalUnitTypeKey { get; }

		[MacCatalyst (13, 1)]
		[Field ("kCMSampleBufferAttachmentKey_CameraIntrinsicMatrix")]
		NSString CameraIntrinsicMatrixKey { get; }

		[MacCatalyst (13, 1)]
		[Field ("kCMSampleAttachmentKey_AudioIndependentSampleDecoderRefreshCount")]
		NSString AudioIndependentSampleDecoderRefreshCountKey { get; }

		[MacCatalyst (13, 1)]
		[Field ("kCMSampleBufferAttachmentKey_ForceKeyFrame")]
		NSString ForceKeyFrameKey { get; }

		[TV (16, 0), iOS (16, 0)]
		[MacCatalyst (16, 0)]
		// Declared available at iOS/tvOS 16.0 but only added to the simulator runtimes in a later release.
		[SupportedSimulator ("ios16.1")]
		[SupportedSimulator ("tvos16.1")]
		[Field ("kCMSampleAttachmentKey_HDR10PlusPerFrameData")]
		NSString Hdr10PlusPerFrameDataKey { get; }

		[TV (27, 3), Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[Field ("kCMSampleAttachmentKey_SMPTE_ST_2094_50Data")]
		NSString SmpteSt209450DataKey { get; }

		[NoTV, NoiOS, NoMacCatalyst, Mac (15, 0)]
		[Field ("kCMSampleAttachmentKey_PostDecodeProcessingMetadata")]
		NSString PostDecodeProcessingMetadataKey { get; }
	}

	/// <summary>The keys for <see cref="CoreMedia.CMSampleBuffer" /> attachments.</summary>
	[MacCatalyst (13, 1)]
	[StrongDictionary ("CMSampleAttachmentKey")]
	interface CMSampleBufferAttachmentSettings {

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		NSDictionary PostNotificationWhenConsumed { get; set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		bool ResumeOutput { get; set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		int TransitionId { get; set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		NSDictionary TrimDurationAtStart { get; set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		NSDictionary TrimDurationAtEnd { get; set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		float SpeedMultiplier { get; set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		NSUrl SampleReferenceUrl { get; set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		int SampleReferenceByteOffset { get; set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		NSNumber GradualDecoderRefresh { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		[StrongDictionary]
		CMHevcTemporalLevelInfoSettings HevcTemporalLevelInfo { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		bool HevcTemporalSubLayerAccess { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		bool HevcStepwiseTemporalSubLayerAccess { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		int HevcSyncSampleNalUnitType { get; set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[MacCatalyst (13, 1)]
		NSData CameraIntrinsicMatrix { get; set; }

		[MacCatalyst (13, 1)]
		nint AudioIndependentSampleDecoderRefreshCount { get; set; }

		[MacCatalyst (13, 1)]
		bool ForceKeyFrame { get; set; }

		[TV (16, 0), iOS (16, 0)]
		[MacCatalyst (16, 0)]
		NSData Hdr10PlusPerFrameData { get; set; } // it is a CFData, but that is a toll-free bridged

		/// <summary>Gets or sets the SMPTE ST 2094-50 per-frame metadata.</summary>
		[TV (27, 3), Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		NSData SmpteSt209450Data { get; set; }

		[NoTV, NoiOS, NoMacCatalyst, Mac (15, 0)]
		NSDictionary PostDecodeProcessingMetadata { get; set; } // it is a CFDictionary, but that is a toll-free bridged
	}

	[Internal]
	[MacCatalyst (13, 1)]
	[Static]
	interface CMHevcTemporalLevelInfoKeys {

		[Field ("kCMHEVCTemporalLevelInfoKey_TemporalLevel")]
		NSString TemporalLevelKey { get; }

		[Field ("kCMHEVCTemporalLevelInfoKey_ProfileSpace")]
		NSString ProfileSpaceKey { get; }

		[Field ("kCMHEVCTemporalLevelInfoKey_TierFlag")]
		NSString TierFlagKey { get; }

		[Field ("kCMHEVCTemporalLevelInfoKey_ProfileIndex")]
		NSString ProfileIndexKey { get; }

		[Field ("kCMHEVCTemporalLevelInfoKey_ProfileCompatibilityFlags")]
		NSString ProfileCompatibilityFlagsKey { get; }

		[Field ("kCMHEVCTemporalLevelInfoKey_ConstraintIndicatorFlags")]
		NSString ConstraintIndicatorFlagsKey { get; }

		[Field ("kCMHEVCTemporalLevelInfoKey_LevelIndex")]
		NSString LevelIndexKey { get; }
	}

	[MacCatalyst (13, 1)]
	[StrongDictionary ("CMHevcTemporalLevelInfoKeys")]
	interface CMHevcTemporalLevelInfoSettings {

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		int TemporalLevel { get; set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		int ProfileSpace { get; set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		int TierFlag { get; set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		int ProfileIndex { get; set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		NSData ProfileCompatibilityFlags { get; set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		NSData ConstraintIndicatorFlags { get; set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		int LevelIndex { get; set; }
	}

	[Static]
	[Internal]
	interface CMTimeFields {
		[Field ("kCMTimeValueKey")]
		[NullAllowed]
		NSString ValueKey { get; }

		[Field ("kCMTimeScaleKey")]
		[NullAllowed]
		NSString ScaleKey { get; }

		[Field ("kCMTimeEpochKey")]
		[NullAllowed]
		NSString EpochKey { get; }

		[Field ("kCMTimeFlagsKey")]
		[NullAllowed]
		NSString FlagsKey { get; }
	}

	[Static]
	[Internal]
	interface CMTimeRangeFields {
		[Field ("kCMTimeRangeZero")]
		CMTimeRange Zero { get; }

		[Field ("kCMTimeRangeInvalid")]
		CMTimeRange InvalidRange { get; }

		[Field ("kCMTimeMappingInvalid")]
		CMTimeRange InvalidMapping { get; }

		[Field ("kCMTimeMappingSourceKey")]
		[NullAllowed]
		NSString TimeMappingSourceKey { get; }

		[Field ("kCMTimeMappingTargetKey")]
		[NullAllowed]
		NSString TimeMappingTargetKey { get; }
	}

	/// <summary>Enumerates the views of stereoscopic video.</summary>
	[Flags]
	[TV (17, 0), iOS (17, 0), MacCatalyst (17, 0)]
	public enum CMStereoViewComponents : ulong {
		/// <summary>No views.</summary>
		None = 0x0,
		/// <summary>The left eye view.</summary>
		LeftEye = 1uL << 0,
		/// <summary>The right eye view.</summary>
		RightEye = 1uL << 1,
	}

	/// <summary>Enumerates the options for interpreting the views of stereoscopic video.</summary>
	[Flags]
	[TV (17, 0), iOS (17, 0), MacCatalyst (17, 0)]
	public enum CMStereoViewInterpretationOptions : ulong {
		/// <summary>The default interpretation.</summary>
		Default = 0,
		/// <summary>The order of the views is reversed (the right eye comes first).</summary>
		StereoOrderReversed = 1uL << 0,
		/// <summary>The video contains additional views.</summary>
		AdditionalViews = 1uL << 1,
	}

	/// <summary>Enumerates the errors of tag collection operations.</summary>
	[MacCatalyst (17, 0), TV (17, 0), iOS (17, 0)]
	public enum CMTagCollectionError {
		/// <summary>The operation succeeded.</summary>
		Success = 0,
		/// <summary>A parameter is invalid.</summary>
		ParamErr = -15740,
		/// <summary>Memory allocation failed.</summary>
		AllocationFailed = -15741,
		/// <summary>An internal error occurred.</summary>
		InternalError = -15742,
		/// <summary>The tag is invalid.</summary>
		InvalidTag = -15743,
		/// <summary>The tag collection dictionary is invalid.</summary>
		InvalidTagCollectionDictionary = -15744,
		/// <summary>The tag collection data is invalid.</summary>
		InvalidTagCollectionData = -15745,
		/// <summary>The tag wasn't found.</summary>
		TagNotFound = -15746,
		/// <summary>The version of the tag collection data is invalid.</summary>
		InvalidTagCollectionDataVersion = -15747,
		/// <summary>The buffer is too small.</summary>
		ExhaustedBufferSize = -15748,
		/// <summary>The operation isn't implemented yet.</summary>
		NotYetImplemented = -15749,
	}

	/// <summary>Enumerates the errors of tagged buffer group operations.</summary>
	[TV (17, 0), iOS (17, 0), MacCatalyst (17, 0)]
	public enum CMTaggedBufferGroupError {
		/// <summary>The operation succeeded.</summary>
		Success = 0,
		/// <summary>A parameter is invalid.</summary>
		ParamErr = -15780,
		/// <summary>Memory allocation failed.</summary>
		AllocationFailed = -15781,
		/// <summary>An internal error occurred.</summary>
		InternalError = -15782,
	}

	/// <summary>Enumerates the errors of tag operations.</summary>
	[MacCatalyst (17, 0), TV (17, 0), iOS (17, 0)]
	public enum CMTagError {
		/// <summary>The operation succeeded.</summary>
		Success = 0,
		/// <summary>A parameter is invalid.</summary>
		ParamErr = -15730,
		/// <summary>Memory allocation failed.</summary>
		AllocationFailed = -15731,
	}

	/// <summary>Enumerates the categories of a tag.</summary>
	[MacCatalyst (17, 0), TV (17, 0), iOS (17, 0)]
	public enum CMTagCategory : uint {
		/// <summary>The category isn't defined.</summary>
		Undefined = 0,
		/// <summary>The media type.</summary>
		MediaType = ('m' << 24) + ('d' << 16) + ('i' << 8) + 'a', // 'mdia'
		/// <summary>The media subtype.</summary>
		MediaSubType = ('m' << 24) + ('s' << 16) + ('u' << 8) + 'b', // 'msub'
		/// <summary>The track identifier.</summary>
		TrackId = ('t' << 24) + ('r' << 16) + ('a' << 8) + 'k', // 'trak'
		/// <summary>The video channel identifier.</summary>
		ChannelId = ('v' << 24) + ('c' << 16) + ('h' << 8) + 'n', // 'vchn'
		/// <summary>The video layer identifier.</summary>
		VideoLayerId = ('v' << 24) + ('l' << 16) + ('a' << 8) + 'y', // 'vlay'
		/// <summary>The pixel format.</summary>
		PixelFormat = ('p' << 24) + ('i' << 16) + ('x' << 8) + 'f', // 'pixf'
		/// <summary>The packing type of stereoscopic video.</summary>
		PackingType = ('p' << 24) + ('a' << 16) + ('c' << 8) + 'k', // 'pack'
		/// <summary>The projection type of video.</summary>
		ProjectionType = ('p' << 24) + ('r' << 16) + ('o' << 8) + 'j', // 'proj'
		/// <summary>The stereo view (which eyes the video is for).</summary>
		StereoView = ('e' << 24) + ('y' << 16) + ('e' << 8) + 's', // 'eyes'
		/// <summary>The interpretation of the stereo views.</summary>
		StereoViewInterpretation = ('e' << 24) + ('y' << 16) + ('i' << 8) + 'p', // 'eyip'
	}

	/// <summary>Enumerates the data types of a tag value.</summary>
	[MacCatalyst (17, 0), TV (17, 0), iOS (17, 0)]
	public enum CMTagDataType : uint {
		/// <summary>The data type is invalid.</summary>
		Invalid = 0,
		/// <summary>A signed 64-bit integer.</summary>
		SInt64 = 2,
		/// <summary>A 64-bit floating-point number.</summary>
		Float64 = 3,
		/// <summary>A four-character code.</summary>
		OSType = 5,
		/// <summary>A set of flags.</summary>
		Flags = 7,
	}

	[Internal]
	[Partial]
	interface CMTagCollectionConstants {
		[MacCatalyst (17, 0), TV (17, 0), iOS (17, 0)]
		[Field ("kCMTagCollectionTagsArrayKey")]
		NSString ArrayKey { get; }
	}

	[Internal]
	[Partial]
	[MacCatalyst (17, 0), TV (17, 0), iOS (17, 0)]
	interface CMTagConstants {
		[Field ("kCMTagInvalid")]
		CMTag Invalid { get; }

		[Field ("kCMTagMediaTypeVideo")]
		CMTag MediaTypeVideo { get; }

		[Field ("kCMTagMediaSubTypeMebx")]
		CMTag MediaSubTypeMebx { get; }

		[Field ("kCMTagMediaTypeAudio")]
		CMTag MediaTypeAudio { get; }

		[Field ("kCMTagMediaTypeMetadata")]
		CMTag MediaTypeMetadata { get; }

		[Field ("kCMTagStereoLeftEye")]
		CMTag StereoLeftEye { get; }

		[Field ("kCMTagStereoRightEye")]
		CMTag StereoRightEye { get; }

		[Field ("kCMTagStereoLeftAndRightEye")]
		CMTag StereoLeftAndRightEye { get; }

		[Field ("kCMTagStereoNone")]
		CMTag StereoNone { get; }

		[Field ("kCMTagStereoInterpretationOrderReversed")]
		CMTag StereoInterpretationOrderReversed { get; }

		[Field ("kCMTagProjectionTypeRectangular")]
		CMTag ProjectionTypeRectangular { get; }

		[Field ("kCMTagProjectionTypeEquirectangular")]
		CMTag ProjectionTypeEquirectangular { get; }

		[iOS (18, 0), TV (18, 0), MacCatalyst (18, 0), Mac (15, 0)]
		[Field ("kCMTagProjectionTypeHalfEquirectangular")]
		CMTag ProjectionTypeHalfEquirectangular { get; }

		[Field ("kCMTagProjectionTypeFisheye")]
		CMTag ProjectionTypeFisheye { get; }

		[Field ("kCMTagPackingTypeNone")]
		CMTag PackingTypeNone { get; }

		[Field ("kCMTagPackingTypeSideBySide")]
		CMTag PackingTypeSideBySide { get; }

		[Field ("kCMTagPackingTypeOverUnder")]
		CMTag PackingTypeOverUnder { get; }

		[Field ("kCMTagValueKey")]
		NSString ValueKey { get; }

		[Field ("kCMTagCategoryKey")]
		NSString CategoryKey { get; }

		[Field ("kCMTagDataTypeKey")]
		NSString DataTypeKey { get; }

		[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kCMTagProjectionTypeParametricImmersive")]
		CMTag ProjectionTypeParametricImmersive { get; }
	}

	/// <summary>Enumerates the projections of video.</summary>
	[MacCatalyst (17, 0), TV (17, 0), iOS (17, 0)]
	public enum CMProjectionType : ulong {
		/// <summary>Standard rectangular (flat) projection.</summary>
		Rectangular = ('r' << 24) + ('e' << 16) + ('c' << 8) + 't', // 'rect',
		/// <summary>Equirectangular projection, covering 360 degrees.</summary>
		Equirectangular = ('e' << 24) + ('q' << 16) + ('u' << 8) + 'i', // 'equi',
		/// <summary>Half equirectangular projection, covering 180 degrees.</summary>
		HalfEquirectangular = ('h' << 24) + ('e' << 16) + ('q' << 8) + 'u', // 'hequ',
		/// <summary>Fisheye projection.</summary>
		Fisheye = ('f' << 24) + ('i' << 16) + ('s' << 8) + 'h', // 'fish',
		/// <summary>A parametric immersive projection.</summary>
		ParametricImmersive = ('p' << 24) + ('r' << 16) + ('i' << 8) + 'm',// 'prim'
	}

	/// <summary>Enumerates how the views of stereoscopic video are packed into a frame.</summary>
	[MacCatalyst (17, 0), TV (17, 0), iOS (17, 0)]
	public enum CMPackingType : ulong {
		/// <summary>The views aren't packed.</summary>
		None = ('n' << 24) + ('o' << 16) + ('n' << 8) + 'e', // 'none',
		/// <summary>The views are packed side by side.</summary>
		SideBySide = ('s' << 24) + ('i' << 16) + ('d' << 8) + 'e', // 'side',
		/// <summary>The views are packed one over the other.</summary>
		OverUnder = ('o' << 24) + ('v' << 16) + ('e' << 8) + 'r', // 'over',
	}

	/// <summary>Enumerates the format types of tagged buffer groups.</summary>
	[MacCatalyst (17, 0), TV (17, 0), iOS (17, 0)]
	public enum CMTaggedBufferGroupFormatType {
		/// <summary>A tagged buffer group.</summary>
		TaggedBufferGroup = ('t' << 24) + ('b' << 16) + ('g' << 8) + 'r', // 'tbgr',
	}

	/// <summary>Enumerates the identifiers of well-known metadata items.</summary>
	enum CMMetadataIdentifier {
		/// <summary>The location, as an ISO 6709 string.</summary>
		[Field ("kCMMetadataIdentifier_QuickTimeMetadataLocation_ISO6709")]
		QuickTimeMetadataLocation_ISO6709,

		/// <summary>The direction the camera is facing.</summary>
		[Field ("kCMMetadataIdentifier_QuickTimeMetadataDirection_Facing")]
		QuickTimeMetadataDirection_Facing,

		/// <summary>The preferred affine transform to apply to the video.</summary>
		[Field ("kCMMetadataIdentifier_QuickTimeMetadataPreferredAffineTransform")]
		QuickTimeMetadataPreferredAffineTransform,

		/// <summary>The orientation of the video.</summary>
		[Field ("kCMMetadataIdentifier_QuickTimeMetadataVideoOrientation")]
		QuickTimeMetadataVideoOrientation,

		/// <summary>The transform of the still image of a Live Photo.</summary>
		[Field ("kCMMetadataIdentifier_QuickTimeMetadataLivePhotoStillImageTransform")]
		QuickTimeMetadataLivePhotoStillImageTransform,

		/// <summary>The reference dimensions of the still image transform of a Live Photo.</summary>
		[TV (13, 2), iOS (13, 2)]
		[Field ("kCMMetadataIdentifier_QuickTimeMetadataLivePhotoStillImageTransformReferenceDimensions")]
		QuickTimeMetadataLivePhotoStillImageTransformReferenceDimensions,

		/// <summary>The identifier of a segment.</summary>
		[MacCatalyst (18, 0), TV (18, 0), Mac (15, 0), iOS (18, 0)]
		[Field ("kCMMetadataIdentifier_QuickTimeMetadataSegmentIdentifier")]
		QuickTimeMetadataSegmentIdentifier,

		/// <summary>The illuminance of the scene.</summary>
		[MacCatalyst (18, 0), TV (18, 0), Mac (15, 0), iOS (18, 0)]
		[Field ("kCMMetadataIdentifier_QuickTimeMetadataSceneIlluminance")]
		QuickTimeMetadataSceneIlluminance,

		/// <summary>The spatial audio mix.</summary>
		[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kCMMetadataIdentifier_QuickTimeMetadataSpatialAudioMix")]
		QuickTimeMetadataSpatialAudioMix,

		/// <summary>The display mask rectangle of monoscopic video.</summary>
		[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kCMMetadataIdentifier_QuickTimeMetadataDisplayMaskRectangleMono")]
		QuickTimeMetadataDisplayMaskRectangleMono,

		/// <summary>The display mask rectangle of the left eye of stereoscopic video.</summary>
		[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kCMMetadataIdentifier_QuickTimeMetadataDisplayMaskRectangleStereoLeft")]
		QuickTimeMetadataDisplayMaskRectangleStereoLeft,

		/// <summary>The display mask rectangle of the right eye of stereoscopic video.</summary>
		[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kCMMetadataIdentifier_QuickTimeMetadataDisplayMaskRectangleStereoRight")]
		QuickTimeMetadataDisplayMaskRectangleStereoRight,

		/// <summary>The presentation metadata of immersive media.</summary>
		[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kCMMetadataIdentifier_QuickTimeMetadataPresentationImmersiveMedia")]
		QuickTimeMetadataPresentationImmersiveMedia,

		/// <summary>ITU-T T.35 metadata for SMPTE ST 2094-50.</summary>
		[MacCatalyst (27, 0), TV (27, 0), Mac (27, 0), iOS (27, 0)]
		[Field ("kCMMetadataIdentifier_ITUT_T35MetadataSMPTE2094_50")]
		ITUT_T35MetadataSMPTE2094_50,
	}

	/// <summary>Enumerates the base data types of metadata values.</summary>
	enum CMMetadataBaseDataType {
		/// <summary>Raw binary data.</summary>
		[Field ("kCMMetadataBaseDataType_RawData")]
		RawData,

		/// <summary>A UTF-8 encoded string.</summary>
		[Field ("kCMMetadataBaseDataType_UTF8")]
		Utf8,

		/// <summary>A UTF-16 encoded string.</summary>
		[Field ("kCMMetadataBaseDataType_UTF16")]
		Utf16,

		/// <summary>A GIF image.</summary>
		[Field ("kCMMetadataBaseDataType_GIF")]
		Gif,

		/// <summary>A JPEG image.</summary>
		[Field ("kCMMetadataBaseDataType_JPEG")]
		Jpeg,

		/// <summary>A PNG image.</summary>
		[Field ("kCMMetadataBaseDataType_PNG")]
		Png,

		/// <summary>A BMP image.</summary>
		[Field ("kCMMetadataBaseDataType_BMP")]
		Bmp,

		/// <summary>A 32-bit floating-point number.</summary>
		[Field ("kCMMetadataBaseDataType_Float32")]
		Float32,

		/// <summary>A 64-bit floating-point number.</summary>
		[Field ("kCMMetadataBaseDataType_Float64")]
		Float64,

		/// <summary>A signed 8-bit integer.</summary>
		[Field ("kCMMetadataBaseDataType_SInt8")]
		SInt8,

		/// <summary>A signed 16-bit integer.</summary>
		[Field ("kCMMetadataBaseDataType_SInt16")]
		SInt16,

		/// <summary>A signed 32-bit integer.</summary>
		[Field ("kCMMetadataBaseDataType_SInt32")]
		SInt32,

		/// <summary>A signed 64-bit integer.</summary>
		[Field ("kCMMetadataBaseDataType_SInt64")]
		SInt64,

		/// <summary>An unsigned 8-bit integer.</summary>
		[Field ("kCMMetadataBaseDataType_UInt8")]
		UInt8,

		/// <summary>An unsigned 16-bit integer.</summary>
		[Field ("kCMMetadataBaseDataType_UInt16")]
		UInt16,

		/// <summary>An unsigned 32-bit integer.</summary>
		[Field ("kCMMetadataBaseDataType_UInt32")]
		UInt32,

		/// <summary>An unsigned 64-bit integer.</summary>
		[Field ("kCMMetadataBaseDataType_UInt64")]
		UInt64,

		/// <summary>A point made of two 32-bit floating-point numbers.</summary>
		[Field ("kCMMetadataBaseDataType_PointF32")]
		PointF32,

		/// <summary>A size made of two 32-bit floating-point numbers.</summary>
		[Field ("kCMMetadataBaseDataType_DimensionsF32")]
		DimensionsF32,

		/// <summary>A rectangle made of 32-bit floating-point numbers.</summary>
		[Field ("kCMMetadataBaseDataType_RectF32")]
		RectF32,

		/// <summary>An affine transform made of 64-bit floating-point numbers.</summary>
		[Field ("kCMMetadataBaseDataType_AffineTransformF64")]
		AffineTransformF64,

		/// <summary>A polygon made of points with 32-bit floating-point coordinates.</summary>
		[Field ("kCMMetadataBaseDataType_PolygonF32")]
		PolygonF32,

		/// <summary>A polyline made of points with 32-bit floating-point coordinates.</summary>
		[Field ("kCMMetadataBaseDataType_PolylineF32")]
		PolylineF32,

		/// <summary>A JSON string.</summary>
		[Field ("kCMMetadataBaseDataType_JSON")]
		Json,

		/// <summary>A perspective transform made of 64-bit floating-point numbers.</summary>
		[Field ("kCMMetadataBaseDataType_PerspectiveTransformF64")]
		PerspectiveTransformF64,

		/// <summary>A rectangle in raster coordinates.</summary>
		[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kCMMetadataBaseDataType_RasterRectangleValue")]
		RasterRectangleValue,

		/// <summary>An extended rectangle in raster coordinates.</summary>
		[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("kCMMetadataBaseDataType_ExtendedRasterRectangleValue")]
		ExtendedRasterRectangleValue,

		/// <summary>A string encoded as Mac OS Roman.</summary>
		[MacCatalyst (27, 0), TV (27, 0), Mac (27, 0), iOS (27, 0)]
		[Field ("kCMMetadataBaseDataType_MacRoman")]
		MacRoman,

		/// <summary>A string encoded as ISO Latin 1.</summary>
		[MacCatalyst (27, 0), TV (27, 0), Mac (27, 0), iOS (27, 0)]
		[Field ("kCMMetadataBaseDataType_ISOLatin1")]
		IsoLatin1,
	}
}
