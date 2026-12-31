// 
// CVPixelFormatType.cs
//
// Authors: Mono Team
//     
// Copyright 2011 Novell, Inc
// Copyright 2011-2014, 2016 Xamarin Inc
// Copyright 2020 Microsoft Corporation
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

using CoreFoundation;

#nullable enable

namespace CoreVideo {
	/// <summary>An enumeration of known pixel formats.</summary>
	/// <remarks>Most values are four-character codes (FourCC); a few older formats use small numeric values instead.</remarks>
	public enum CVPixelFormatType : uint {
		/// <summary>1-bit indexed.</summary>
		CV1Monochrome = 0x00000001,
		/// <summary>2-bit indexed.</summary>
		CV2Indexed = 0x00000002,
		/// <summary>4-bit indexed.</summary>
		CV4Indexed = 0x00000004,
		/// <summary>8-bit indexed.</summary>
		CV8Indexed = 0x00000008,
		/// <summary>1-bit indexed grayscale, where white is zero.</summary>
		CV1IndexedGray_WhiteIsZero = 0x00000021,
		/// <summary>2-bit indexed grayscale, where white is zero.</summary>
		CV2IndexedGray_WhiteIsZero = 0x00000022,
		/// <summary>4-bit indexed grayscale, where white is zero.</summary>
		CV4IndexedGray_WhiteIsZero = 0x00000024,
		/// <summary>8-bit indexed grayscale, where white is zero.</summary>
		CV8IndexedGray_WhiteIsZero = 0x00000028,
		/// <summary>16-bit big-endian RGB 555.</summary>
		CV16BE555 = 0x00000010,
		/// <summary>16-bit little-endian RGB 555.</summary>
		CV16LE555 = ('L' << 24) + ('5' << 16) + ('5' << 8) + '5', // 'L555'
		/// <summary>16-bit little-endian RGB 5551.</summary>
		CV16LE5551 = ('5' << 24) + ('5' << 16) + ('5' << 8) + '1', // '5551'
		/// <summary>16-bit big-endian RGB 565.</summary>
		CV16BE565 = ('B' << 24) + ('5' << 16) + ('6' << 8) + '5', // 'B565'
		/// <summary>16-bit little-endian RGB 565.</summary>
		CV16LE565 = ('L' << 24) + ('5' << 16) + ('6' << 8) + '5', // 'L565'
		/// <summary>24-bit RGB.</summary>
		CV24RGB = 0x00000018,
		/// <summary>24-bit BGR.</summary>
		CV24BGR = ('2' << 24) + ('4' << 16) + ('B' << 8) + 'G', // '24BG'
		/// <summary>32-bit ARGB.</summary>
		CV32ARGB = 0x00000020,
		/// <summary>32-bit BGRA.</summary>
		CV32BGRA = ('B' << 24) + ('G' << 16) + ('R' << 8) + 'A', // 'BGRA'
		/// <summary>32-bit ABGR.</summary>
		CV32ABGR = ('A' << 24) + ('B' << 16) + ('G' << 8) + 'R', // 'ABGR'
		/// <summary>32-bit RGBA.</summary>
		CV32RGBA = ('R' << 24) + ('G' << 16) + ('B' << 8) + 'A', // 'RGBA'
		/// <summary>64-bit ARGB, with 16-bit big-endian samples.</summary>
		CV64ARGB = ('b' << 24) + ('6' << 16) + ('4' << 8) + 'a', // 'b64a'
		/// <summary>64-bit RGBA, with 16-bit little-endian full-range (0-65535) samples.</summary>
		CV64RgbaLE = ('l' << 24) + ('6' << 16) + ('4' << 8) + 'r', // 'l64r'
		/// <summary>48-bit RGB, with 16-bit big-endian samples.</summary>
		CV48RGB = ('b' << 24) + ('4' << 16) + ('8' << 8) + 'r', // 'b48r'
		/// <summary>32-bit alpha and grayscale, with 16-bit big-endian samples, where black is zero.</summary>
		CV32AlphaGray = ('b' << 24) + ('3' << 16) + ('2' << 8) + 'a', // 'b32a'
		/// <summary>16-bit grayscale, with 16-bit big-endian samples, where black is zero.</summary>
		CV16Gray = ('b' << 24) + ('1' << 16) + ('6' << 8) + 'g', // 'b16g'
		/// <summary>30-bit RGB, with 10-bit big-endian samples and 2 unused padding bits at the least significant end.</summary>
		CV30RGB = ('R' << 24) + ('1' << 16) + ('0' << 8) + 'k', // 'R10k'
		/// <summary>30-bit RGB, with 10-bit big-endian samples and 2 unused padding bits at the most significant end, video range (64-940).</summary>
		CV30RGB_r210 = ('r' << 24) + ('2' << 16) + ('1' << 8) + '0', // 'r210'
		/// <summary>Component Y'CbCr 8-bit 4:2:2, ordered Cb Y'0 Cr Y'1.</summary>
		CV422YpCbCr8 = ('2' << 24) + ('v' << 16) + ('u' << 8) + 'y', // '2vuy'
		/// <summary>Component Y'CbCrA 8-bit 4:4:4:4, ordered Cb Y' Cr A.</summary>
		CV4444YpCbCrA8 = ('v' << 24) + ('4' << 16) + ('0' << 8) + '8', // 'v408'
		/// <summary>Component Y'CbCrA 8-bit 4:4:4:4 rendering format, ordered A Y' Cb Cr, with full-range alpha and zero-biased YUV.</summary>
		CV4444YpCbCrA8R = ('r' << 24) + ('4' << 16) + ('0' << 8) + '8', // 'r408'
		/// <summary>Component Y'CbCrA 8-bit 4:4:4:4, ordered A Y' Cb Cr, with full-range alpha and video-range Y'CbCr.</summary>
		CV4444AYpCbCr8 = ('y' << 24) + ('4' << 16) + ('0' << 8) + '8', // 'y408'
		/// <summary>Component Y'CbCrA 16-bit 4:4:4:4, ordered A Y' Cb Cr, with full-range alpha, video-range Y'CbCr, and 16-bit little-endian samples.</summary>
		CV4444AYpCbCr16 = ('y' << 24) + ('4' << 16) + ('1' << 8) + '6', // 'y416'
		/// <summary>Component AY'CbCr 4:4:4:4, with single-precision floating-point samples.</summary>
		CV4444AYpCbCrFloat = ('r' << 24) + ('4' << 16) + ('f' << 8) + 'l', // 'r4fl'
		/// <summary>Component Y'CbCr 8-bit 4:4:4, ordered Cr Y' Cb, with video-range Y'CbCr.</summary>
		CV444YpCbCr8 = ('v' << 24) + ('3' << 16) + ('0' << 8) + '8', // 'v308'
		/// <summary>Component Y'CbCr 4:2:2, with 10-, 12-, 14- or 16-bit samples.</summary>
		CV422YpCbCr16 = ('v' << 24) + ('2' << 16) + ('1' << 8) + '6', // 'v216'
		/// <summary>Component Y'CbCr 10-bit 4:2:2.</summary>
		CV422YpCbCr10 = ('v' << 24) + ('2' << 16) + ('1' << 8) + '0', // 'v210'
		/// <summary>Component Y'CbCr 10-bit 4:4:4.</summary>
		CV444YpCbCr10 = ('v' << 24) + ('4' << 16) + ('1' << 8) + '0', // 'v410'
		/// <summary>Planar component Y'CbCr 8-bit 4:2:0. If the buffer has a plane descriptor, <see cref="CVPixelBuffer.BaseAddress" /> points to a big-endian <see cref="CVPlanarPixelBufferInfo_YCbCrPlanar" /> structure. Use <see cref="CVPixelBuffer.GetBaseAddress(nint)" /> to get the pixel data of each plane.</summary>
		CV420YpCbCr8Planar = ('y' << 24) + ('4' << 16) + ('2' << 8) + '0', // 'y420'
		/// <summary>Planar component Y'CbCr 8-bit 4:2:0, full range. If the buffer has a plane descriptor, <see cref="CVPixelBuffer.BaseAddress" /> points to a big-endian <see cref="CVPlanarPixelBufferInfo_YCbCrPlanar" /> structure. Use <see cref="CVPixelBuffer.GetBaseAddress(nint)" /> to get the pixel data of each plane.</summary>
		CV420YpCbCr8PlanarFullRange = ('f' << 24) + ('4' << 16) + ('2' << 8) + '0', // 'f420'
		/// <summary>Two planes: the first has video-range component Y'CbCr 8-bit 4:2:2, ordered Cb Y'0 Cr Y'1, and the second has 8-bit alpha (0-255).</summary>
		CV422YpCbCr_4A_8BiPlanar = ('a' << 24) + ('2' << 16) + ('v' << 8) + 'y', // 'a2vy'
		/// <summary>Bi-planar component Y'CbCr 8-bit 4:2:0, video range (luma 16-235, chroma 16-240). If the buffer has a plane descriptor, <see cref="CVPixelBuffer.BaseAddress" /> points to a big-endian <see cref="CVPlanarPixelBufferInfo_YCbCrBiPlanar" /> structure. Use <see cref="CVPixelBuffer.GetBaseAddress(nint)" /> to get the pixel data of each plane.</summary>
		CV420YpCbCr8BiPlanarVideoRange = ('4' << 24) + ('2' << 16) + ('0' << 8) + 'v', // '420v'
		/// <summary>Bi-planar component Y'CbCr 8-bit 4:2:0, full range (luma 0-255, chroma 1-255). If the buffer has a plane descriptor, <see cref="CVPixelBuffer.BaseAddress" /> points to a big-endian <see cref="CVPlanarPixelBufferInfo_YCbCrBiPlanar" /> structure. Use <see cref="CVPixelBuffer.GetBaseAddress(nint)" /> to get the pixel data of each plane.</summary>
		CV420YpCbCr8BiPlanarFullRange = ('4' << 24) + ('2' << 16) + ('0' << 8) + 'f', // '420f'
		/// <summary>Bi-planar component Y'CbCr 8-bit 4:2:2, video range (luma 16-235, chroma 16-240). If the buffer has a plane descriptor, <see cref="CVPixelBuffer.BaseAddress" /> points to a big-endian <see cref="CVPlanarPixelBufferInfo_YCbCrBiPlanar" /> structure. Use <see cref="CVPixelBuffer.GetBaseAddress(nint)" /> to get the pixel data of each plane.</summary>
		CV422YpCbCr8BiPlanarVideoRange = ('4' << 24) + ('2' << 16) + ('2' << 8) + 'v', // '422v'
		/// <summary>Bi-planar component Y'CbCr 8-bit 4:2:2, full range (luma 0-255, chroma 1-255). If the buffer has a plane descriptor, <see cref="CVPixelBuffer.BaseAddress" /> points to a big-endian <see cref="CVPlanarPixelBufferInfo_YCbCrBiPlanar" /> structure. Use <see cref="CVPixelBuffer.GetBaseAddress(nint)" /> to get the pixel data of each plane.</summary>
		CV422YpCbCr8BiPlanarFullRange = ('4' << 24) + ('2' << 16) + ('2' << 8) + 'f', // '422f'
		/// <summary>Bi-planar component Y'CbCr 8-bit 4:4:4, video range (luma 16-235, chroma 16-240). If the buffer has a plane descriptor, <see cref="CVPixelBuffer.BaseAddress" /> points to a big-endian <see cref="CVPlanarPixelBufferInfo_YCbCrBiPlanar" /> structure. Use <see cref="CVPixelBuffer.GetBaseAddress(nint)" /> to get the pixel data of each plane.</summary>
		CV444YpCbCr8BiPlanarVideoRange = ('4' << 24) + ('4' << 16) + ('4' << 8) + 'v', // '444v'
		/// <summary>Bi-planar component Y'CbCr 8-bit 4:4:4, full range (luma 0-255, chroma 1-255). If the buffer has a plane descriptor, <see cref="CVPixelBuffer.BaseAddress" /> points to a big-endian <see cref="CVPlanarPixelBufferInfo_YCbCrBiPlanar" /> structure. Use <see cref="CVPixelBuffer.GetBaseAddress(nint)" /> to get the pixel data of each plane.</summary>
		CV444YpCbCr8BiPlanarFullRange = ('4' << 24) + ('4' << 16) + ('4' << 8) + 'f', // '444f'
		/// <summary>Component Y'CbCr 8-bit 4:2:2, ordered Y'0 Cb Y'1 Cr.</summary>
		CV422YpCbCr8_yuvs = ('y' << 24) + ('u' << 16) + ('v' << 8) + 's', // 'yuvs'
		/// <summary>Component Y'CbCr 8-bit 4:2:2, full range, ordered Y'0 Cb Y'1 Cr.</summary>
		CV422YpCbCr8FullRange = ('y' << 24) + ('u' << 16) + ('v' << 8) + 'f', // 'yuvf'
		/// <summary>8-bit single component, where black is zero.</summary>
		OneComponent8 = ('L' << 24) + ('0' << 16) + ('0' << 8) + '8', // 'L008'
		/// <summary>Two components, 8 bits each, where black is zero.</summary>
		TwoComponent8 = ('2' << 24) + ('C' << 16) + ('0' << 8) + '8', // '2C08'
		/// <summary>Little-endian RGB 10-10-10, where the 2 most significant bits are ignored, wide gamut (384-895).</summary>
		CV30RgbLePackedWideGamut = ('w' << 24) + ('3' << 16) + ('0' << 8) + 'r', // 'w30r'
		/// <summary>Little-endian ARGB 2-10-10-10, full range.</summary>
		Argb2101010LEPacked = ('l' << 24) + ('1' << 16) + ('0' << 8) + 'r', // 'l10r'
		/// <summary>Little-endian ARGB 10-10-10-10, with each 10-bit sample in the most significant bits of 16 bits, wide gamut (384-895, including alpha).</summary>
		CV40ARGBLEWideGamut = ('w' << 24) + ('4' << 16) + ('0' << 8) + 'a', // 'w40a'
		/// <summary>Little-endian ARGB 10-10-10-10, with each 10-bit sample in the most significant bits of 16 bits, wide gamut (384-895, including alpha), with premultiplied alpha.</summary>
		CV40ARGBLEWideGamutPremultiplied = ('w' << 24) + ('4' << 16) + ('0' << 8) + 'm', // 'w40m'
		/// <summary>10-bit little-endian single component, stored in the 10 most significant bits of 16 bits, where black is zero.</summary>
		OneComponent10 = ('L' << 24) + ('0' << 16) + ('1' << 8) + '0', // 'L010'
		/// <summary>12-bit little-endian single component, stored in the 12 most significant bits of 16 bits, where black is zero.</summary>
		OneComponent12 = ('L' << 24) + ('0' << 16) + ('1' << 8) + '2', // 'L012'
		/// <summary>16-bit little-endian single component, where black is zero.</summary>
		OneComponent16 = ('L' << 24) + ('0' << 16) + ('1' << 8) + '6', // 'L016'
		/// <summary>Two components, each a 16-bit little-endian value, where black is zero.</summary>
		TwoComponent16 = ('2' << 24) + ('C' << 16) + ('1' << 8) + '6', // '2C16'
		/// <summary>One component, a 16-bit little-endian IEEE half-precision float.</summary>
		OneComponent16Half = ('L' << 24) + ('0' << 16) + ('0' << 8) + 'h', // 'L00h'
		/// <summary>One component, a 32-bit little-endian IEEE float.</summary>
		OneComponent32Float = ('L' << 24) + ('0' << 16) + ('0' << 8) + 'f', // 'L00f'
		/// <summary>Two components, each a 16-bit little-endian IEEE half-precision float.</summary>
		TwoComponent16Half = ('2' << 24) + ('C' << 16) + ('0' << 8) + 'h', // '2C0h'
		/// <summary>Two components, each a 32-bit little-endian IEEE float.</summary>
		TwoComponent32Float = ('2' << 24) + ('C' << 16) + ('0' << 8) + 'f', // '2C0f'
		/// <summary>64-bit RGBA IEEE half-precision float, with 16-bit little-endian samples.</summary>
		CV64RGBAHalf = ('R' << 24) + ('G' << 16) + ('h' << 8) + 'A', // 'RGhA'
		/// <summary>128-bit RGBA IEEE float, with 32-bit little-endian samples.</summary>
		CV128RGBAFloat = ('R' << 24) + ('G' << 16) + ('f' << 8) + 'A', // 'RGfA'
		/// <summary>14-bit little-endian Bayer samples packed in 16 bits, with rows ordered G R G R... alternating with B G B G...</summary>
		CV14BayerGrbg = ('g' << 24) + ('r' << 16) + ('b' << 8) + '4', // 'grb4'
		/// <summary>14-bit little-endian Bayer samples packed in 16 bits, with rows ordered R G R G... alternating with G B G B...</summary>
		CV14BayerRggb = ('r' << 24) + ('g' << 16) + ('g' << 8) + '4', // 'rgg4'
		/// <summary>14-bit little-endian Bayer samples packed in 16 bits, with rows ordered B G B G... alternating with G R G R...</summary>
		CV14BayerBggr = ('b' << 24) + ('g' << 16) + ('g' << 8) + '4', // 'bgg4'
		/// <summary>14-bit little-endian Bayer samples packed in 16 bits, with rows ordered G B G B... alternating with R G R G...</summary>
		CV14BayerGbrg = ('g' << 24) + ('b' << 16) + ('r' << 8) + '4', // 'gbr4'
		/// <summary>IEEE 754-2008 binary16 (half float) disparity, the normalized shift when comparing two images, in 1/meters.</summary>
		DisparityFloat16 = ('h' << 24) + ('d' << 16) + ('i' << 8) + 's', // 'hdis'
		/// <summary>IEEE 754-2008 binary32 (float) disparity, the normalized shift when comparing two images, in 1/meters.</summary>
		DisparityFloat32 = ('f' << 24) + ('d' << 16) + ('i' << 8) + 's', // 'fdis'
		/// <summary>IEEE 754-2008 binary16 (half float) depth, the distance to an object, in meters.</summary>
		DepthFloat16 = ('h' << 24) + ('d' << 16) + ('e' << 8) + 'p', // 'hdep'
		/// <summary>IEEE 754-2008 binary32 (float) depth, the distance to an object, in meters.</summary>
		DepthFloat32 = ('f' << 24) + ('d' << 16) + ('e' << 8) + 'p', // 'fdep'
		/// <summary>Bi-planar Y'CbCr 10-bit 4:2:0, with each 10-bit sample in the most significant bits of 16 bits, video range (luma 64-940, chroma 64-960).</summary>
		CV420YpCbCr10BiPlanarVideoRange = ('x' << 24) + ('4' << 16) + ('2' << 8) + '0', // 'x420'
		/// <summary>Bi-planar Y'CbCr 10-bit 4:2:2, with each 10-bit sample in the most significant bits of 16 bits, video range (luma 64-940, chroma 64-960).</summary>
		CV422YpCbCr10BiPlanarVideoRange = ('x' << 24) + ('4' << 16) + ('2' << 8) + '2', // 'x422'
		/// <summary>Bi-planar Y'CbCr 10-bit 4:4:4, with each 10-bit sample in the most significant bits of 16 bits, video range (luma 64-940, chroma 64-960).</summary>
		CV444YpCbCr10BiPlanarVideoRange = ('x' << 24) + ('4' << 16) + ('4' << 8) + '4', // 'x444'
		/// <summary>Bi-planar Y'CbCr 10-bit 4:2:0, with each 10-bit sample in the most significant bits of 16 bits, full range (luma 0-1023).</summary>
		CV420YpCbCr10BiPlanarFullRange = ('x' << 24) + ('f' << 16) + ('2' << 8) + '0', // 'xf20'
		/// <summary>Bi-planar Y'CbCr 10-bit 4:2:2, with each 10-bit sample in the most significant bits of 16 bits, full range (luma 0-1023).</summary>
		CV422YpCbCr10BiPlanarFullRange = ('x' << 24) + ('f' << 16) + ('2' << 8) + '2', // 'xf22'
		/// <summary>Bi-planar Y'CbCr 10-bit 4:4:4, with each 10-bit sample in the most significant bits of 16 bits, full range (luma 0-1023).</summary>
		CV444YpCbCr10BiPlanarFullRange = ('x' << 24) + ('f' << 16) + ('4' << 8) + '4', // 'xf44'
		/// <summary>Three planes: the first two are the same as in <see cref="CV420YpCbCr8BiPlanarVideoRange" />, and the third has full-range 8-bit alpha. The base address does not point to a <see cref="CVPlanarPixelBufferInfo" /> structure.</summary>
		CV420YpCbCr8VideoRange_8A_TriPlanar = ('v' << 24) + ('0' << 16) + ('a' << 8) + '8', // 'v0a8'
		/// <summary>Single-plane Bayer 16-bit little-endian sensor element (sensel) samples from full-size decoding of ProRes RAW images. Buffer attachments describe the Bayer pattern and other raw conversion information.</summary>
		CV16VersatileBayer = ('b' << 24) + ('p' << 16) + ('1' << 8) + '6', // 'bp16'
		/// <summary>Bayer 12-bit little-endian samples, packed as 12 bits per component in 96 bits. Buffer attachments describe the Bayer pattern and other raw conversion information.</summary>
		CV96VersatileBayerPacked12 = ('b' << 24) + ('t' << 16) + ('p' << 8) + '2', // 'btp2'
		/// <summary>Single-plane 64-bit RGBA, with 16-bit little-endian samples, from downscaled decoding of ProRes RAW images. The components are sensel values that might not be co-sited and require raw conversion; buffer attachments describe the raw conversion information.</summary>
		CV64Rgba_DownscaledProResRaw = ('b' << 24) + ('p' << 16) + ('6' << 8) + '4', // 'bp64'
		/// <summary>Bi-planar Y'CbCr 16-bit 4:2:2, video range (luma 4096-60160, chroma 4096-61440).</summary>
		CV422YpCbCr16BiPlanarVideoRange = ('s' << 24) + ('v' << 16) + ('2' << 8) + '2', // 'sv22'
		/// <summary>Bi-planar Y'CbCr 16-bit 4:4:4, video range (luma 4096-60160, chroma 4096-61440).</summary>
		CV444YpCbCr16BiPlanarVideoRange = ('s' << 24) + ('v' << 16) + ('4' << 8) + '4', // 'sv44'
		/// <summary>Three planes with video-range Y'CbCr 16-bit 4:4:4 and 16-bit full-range alpha (luma 4096-60160, chroma 4096-61440, alpha 0-65535). The base address does not point to a <see cref="CVPlanarPixelBufferInfo" /> structure.</summary>
		CV444YpCbCr16VideoRange_16A_TriPlanar = ('s' << 24) + ('4' << 16) + ('a' << 8) + 's', // 's4as'
		/// <summary>Two planes: the first has little-endian wide-gamut RGB X-10-10-10, where the 2 most significant bits are zero, and the second has full-range 8-bit alpha.</summary>
		CV30RGBLE_8A_BiPlanar = ('b' << 24) + ('3' << 16) + ('a' << 8) + '8', // 'b3a8'

		/* Lossless pixel formats */

		/// <summary>Lossless-compressed form of <see cref="CV32BGRA" />.</summary>
		Lossless_32BGRA = ('&' << 24) + ('B' << 16) + ('G' << 8) + 'A', // '&BGA'

		/// <summary>Lossless-compressed form of <see cref="CV64RGBAHalf" />. The base address does not point to a <see cref="CVPlanarPixelBufferInfo" /> structure.</summary>
		Lossless_64RGBAHalf = ('&' << 24) + ('R' << 16) + ('h' << 8) + 'A', // '&RhA'

		/// <summary>Lossless-compressed form of <see cref="CV420YpCbCr8BiPlanarVideoRange" />. The base address does not point to a <see cref="CVPlanarPixelBufferInfo" /> structure.</summary>
		Lossless_420YpCbCr8BiPlanarVideoRange = ('&' << 24) + ('8' << 16) + ('v' << 8) + '0', // '&8v0'

		/// <summary>Lossless-compressed form of <see cref="CV420YpCbCr8BiPlanarFullRange" />. The base address does not point to a <see cref="CVPlanarPixelBufferInfo" /> structure.</summary>
		Lossless_420YpCbCr8BiPlanarFullRange = ('&' << 24) + ('8' << 16) + ('f' << 8) + '0', // '&8f0'

		/// <summary>Lossless-compressed form of <see cref="CV420YpCbCr10BiPlanarVideoRange" />. The base address does not point to a <see cref="CVPlanarPixelBufferInfo" /> structure. The format is compressed-packed with no padding bits between pixels.</summary>
		Lossless_420YpCbCr10PackedBiPlanarVideoRange = ('&' << 24) + ('x' << 16) + ('v' << 8) + '0', // '&xv0'

		/// <summary>Lossless-compressed form of <see cref="CV422YpCbCr10BiPlanarVideoRange" />. The base address does not point to a <see cref="CVPlanarPixelBufferInfo" /> structure. The format is compressed-packed with no padding bits between pixels.</summary>
		Lossless_422YpCbCr10PackedBiPlanarVideoRange = ('&' << 24) + ('x' << 16) + ('v' << 8) + '2', // '&xv2'

		/// <summary>Lossless-compressed form of <see cref="CV420YpCbCr10BiPlanarFullRange" />. The base address does not point to a <see cref="CVPlanarPixelBufferInfo" /> structure. The format is compressed-packed with no padding bits between pixels.</summary>
		Lossless_420YpCbCr10PackedBiPlanarFullRange = ('&' << 24) + ('x' << 16) + ('f' << 8) + '0', // '&xf0'

		/// <summary>Lossless-compressed form of <see cref="CV30RGBLE_8A_BiPlanar" />. The base address does not point to a <see cref="CVPlanarPixelBufferInfo" /> structure.</summary>
		Lossless_30RGBLE_8A_BiPlanar = ('&' << 24) + ('b' << 16) + ('3' << 8) + '8', // '&b38'
		/// <summary>Lossless-compressed form of <see cref="CV30RgbLePackedWideGamut" />. The base address does not point to a <see cref="CVPlanarPixelBufferInfo" /> structure.</summary>
		Lossless_30RGBLEPackedWideGamut = ('&' << 24) + ('w' << 16) + ('3' << 8) + 'r', // '&w3r'

		/* Lossy pixel formats */

		/// <summary>Lossy-compressed form of <see cref="CV32BGRA" />. The base address does not point to a <see cref="CVPlanarPixelBufferInfo" /> structure.</summary>
		Lossy_32BGRA = ('-' << 24) + ('B' << 16) + ('G' << 8) + 'A', // '-BGA'

		/// <summary>Lossy-compressed form of <see cref="CV420YpCbCr8BiPlanarVideoRange" />. The base address does not point to a <see cref="CVPlanarPixelBufferInfo" /> structure.</summary>
		Lossy_420YpCbCr8BiPlanarVideoRange = ('-' << 24) + ('8' << 16) + ('v' << 8) + '0', // '-8v0'

		/// <summary>Lossy-compressed form of <see cref="CV420YpCbCr8BiPlanarFullRange" />. The base address does not point to a <see cref="CVPlanarPixelBufferInfo" /> structure.</summary>
		Lossy_420YpCbCr8BiPlanarFullRange = ('-' << 24) + ('8' << 16) + ('f' << 8) + '0', // '-8f0'

		/// <summary>Lossy-compressed form of <see cref="CV420YpCbCr10BiPlanarVideoRange" />. The base address does not point to a <see cref="CVPlanarPixelBufferInfo" /> structure. The format is compressed-packed with no padding bits between pixels.</summary>
		Lossy_420YpCbCr10PackedBiPlanarVideoRange = ('-' << 24) + ('x' << 16) + ('v' << 8) + '0', // '-xv0'

		/// <summary>Lossy-compressed form of <see cref="CV422YpCbCr10BiPlanarVideoRange" />. The base address does not point to a <see cref="CVPlanarPixelBufferInfo" /> structure. The format is compressed-packed with no padding bits between pixels.</summary>
		Lossy_422YpCbCr10PackedBiPlanarVideoRange = ('-' << 24) + ('x' << 16) + ('v' << 8) + '2', // '-xv2'
	}

#if !COREBUILD
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public static class CVPixelFormatTypeExtensions {

		[SupportedOSPlatform ("tvos")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[DllImport (Constants.CoreVideoLibrary)]
		static extern byte CVIsCompressedPixelFormatAvailable (uint pixelFormatType);

		[SupportedOSPlatform ("tvos")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		public static bool IsCompressedPixelFormatAvailable (this CVPixelFormatType type)
			=> CVIsCompressedPixelFormatAvailable ((uint) type) != 0;

		[SupportedOSPlatform ("tvos26.0")]
		[SupportedOSPlatform ("macos26.0")]
		[SupportedOSPlatform ("ios26.0")]
		[SupportedOSPlatform ("maccatalyst26.0")]
		[DllImport (Constants.CoreVideoLibrary)]
		static extern IntPtr /* CFStringRef CV_NONNULL CF_RETURNS_RETAINED */ CVPixelFormatTypeCopyFourCharCodeString (CVPixelFormatType /* uint */ pixelFormatType);

		/// <summary>Get the pixel format type's FourCC code as a string.</summary>
		/// <param name="type">The pixel format type to convert to a string.</param>
		/// <summary>The pixel format type's FourCC code as a string.</summary>
		[SupportedOSPlatform ("tvos26.0")]
		[SupportedOSPlatform ("macos26.0")]
		[SupportedOSPlatform ("ios26.0")]
		[SupportedOSPlatform ("maccatalyst26.0")]
		public static string? ToFourCharCodeString (this CVPixelFormatType type)
		{
			var rv = CVPixelFormatTypeCopyFourCharCodeString (type);
			return CFString.FromHandle (rv, releaseHandle: true);
		}
	}
#endif
}
