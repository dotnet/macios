// 
// AudioType.cs:
//
// Authors:
//    Miguel de Icaza (miguel@novell.com)
//    AKIHIRO Uehara (u-akihiro@reinforce-lab.com)
//    Marek Safar (marek.safar@gmail.com)
//     
// Copyright 2009, 2010 Novell, Inc
// Copyright 2010, Reinforce Lab.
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

#nullable enable

using System.Text;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Diagnostics;
using CoreFoundation;

namespace AudioToolbox {
	/// <summary>Audio format identifiers used by <see cref="AudioToolbox.AudioStreamBasicDescription" />.</summary>
	public enum AudioFormatType : uint { // UInt32 in AudioStreamBasicDescription -- CoreAudio.framework CoreAudioTypes.h
		/// <summary>Uncompressed linear pulse-code modulation (PCM). Each packet contains one frame.</summary>
		LinearPCM = 0x6c70636d,
		/// <summary>AC-3  codec.</summary>
		AC3 = 0x61632d33,
#if !XAMCORE_5_0
		/// <summary>CAC-3 codec.</summary>
		[Obsolete ("Use 'AC3_60958' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		CAC3 = 0x63616333,
#endif
		/// <summary>The AC-3 codec, packaged to be compliant with an IEC 60958-compliant digital audio interface.</summary>
		AC3_60958 = 0x63616333, // 'cac3'
		/// <summary>Apple's IMA 4:1 ADPCM codec.</summary>
		AppleIMA4 = 0x696d6134,
		/// <summary>MPEG-4 AAC codec.</summary>
		MPEG4AAC = 0x61616320,
		/// <summary>MPEG-4 CELP codec.</summary>
		MPEG4CELP = 0x63656c70,
		/// <summary>MPEG-4 HVXC codec.</summary>
		MPEG4HVXC = 0x68767863,
		/// <summary>MPEG-4 TwinVQ codec.</summary>
		MPEG4TwinVQ = 0x74777671,
		/// <summary>MACE 3:1 codec.</summary>
		MACE3 = 0x4d414333,
		/// <summary>MACE 6:1 codec.</summary>
		MACE6 = 0x4d414336,
		/// <summary>μ-Law codec.</summary>
		ULaw = 0x756c6177,
		/// <summary>A-law 2:1 compression scheme.</summary>
		ALaw = 0x616c6177,
		/// <summary>QDesign audio.</summary>
		QDesign = 0x51444d43,
		/// <summary>QDesign2 audio.</summary>
		QDesign2 = 0x51444d32,
		/// <summary>QUALCOMM PureVoice data.</summary>
		QUALCOMM = 0x51636c70,
		/// <summary>MPEG-1/2, layer 1 codec.</summary>
		MPEGLayer1 = 0x2e6d7031,
		/// <summary>MPEG-1/2, layer 2 codec.</summary>
		MPEGLayer2 = 0x2e6d7032,
		/// <summary>MPEG-1/2, layer 3 codec.</summary>
		MPEGLayer3 = 0x2e6d7033,
		/// <summary>IOAudioTimeStamp data.</summary>
		TimeCode = 0x74696d65,
		/// <summary>MIDI stream.</summary>
		MIDIStream = 0x6d696469,
		/// <summary>32-bit floating point data on a side chain.</summary>
		ParameterValueStream = 0x61707673,
		/// <summary>Apple Lossless format.</summary>
		AppleLossless = 0x616c6163,
		/// <summary>MPEG-4 high efficiency AAC codec.</summary>
		MPEG4AAC_HE = 0x61616368,
		/// <summary>MPEG-4 AAC low delay codec.</summary>
		MPEG4AAC_LD = 0x6161636c,
		/// <summary>MPEG-4 AAC enhanced low delay audio.</summary>
		MPEG4AAC_ELD = 0x61616365, // 'aace'
		/// <summary>MPEG-4 AAC enhanced low delay codec with spectral band replication.</summary>
		MPEG4AAC_ELD_SBR = 0x61616366, // 'aacf',
		/// <summary>MPEG-4 AAC enhanced low delay codec, version 2.</summary>
		MPEG4AAC_ELD_V2 = 0x61616367, // 'aacg',    
		/// <summary>MPEG-4 high efficiency AAC codec, version 2.</summary>
		MPEG4AAC_HE_V2 = 0x61616370,
		/// <summary>MPEG-4 spatial codec.</summary>
		MPEG4AAC_Spatial = 0x61616373,
		/// <summary>MPEG-D Unified Speech and Audio Coding (USAC).</summary>
		MpegD_Usac = 0x75736163, // 'usac' (Unified Speech and Audio Coding)
		/// <summary>Adaptive multi-rate codec.</summary>
		AMR = 0x73616d72, // 'samr'
		/// <summary>Wide-band adaptive multi-rate (AMR-WB) codec.</summary>
		AMRWideBand = 0x73617762, // 'sawb'
		/// <summary>Audible audiobook codec.</summary>
		Audible = 0x41554442,
		/// <summary>Internet low bitrate codec for speech.</summary>
		iLBC = 0x696c6263,
		/// <summary>DVI/Intel IMA ADPCM codec.</summary>
		DVIIntelIMA = 0x6d730011,
		/// <summary>Microsoft GSM 6.10 codec.</summary>
		MicrosoftGSM = 0x6d730031,
		/// <summary>AES3-2003 codec.</summary>
		AES3 = 0x61657333, // 'aes3'
#if !XAMCORE_5_0
		/// <summary>Enhanced AES-3.</summary>
		[Obsolete ("Use 'EnhancedAC3' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		EnhancedAES3 = 0x65632d33, // 'ec-3'
#endif
		/// <summary>Enhanced AC-3.</summary>
		EnhancedAC3 = 0x65632d33, // 'ec-3'
		/// <summary>Free Lossless Audio Codec (FLAC).</summary>
		Flac = 0x666c6163, // 'flac'
		/// <summary>MPEG-4 audio carried in Low Overhead Audio Transport Multiplex (LATM) frames with a Low Overhead Audio Stream (LOAS) sync layer.</summary>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
		[SupportedOSPlatform ("maccatalyst")]
		LatmInLoas = 0x6c6f6173, // 'loas'
		/// <summary>Opus, a lossy codec for speech and other audio.</summary>
		Opus = 0x6f707573, // 'opus'
		/// <summary>Apple Positional Audio Codec.</summary>
		[SupportedOSPlatform ("ios18.0")]
		[SupportedOSPlatform ("macos15.0")]
		[SupportedOSPlatform ("tvos18.0")]
		[SupportedOSPlatform ("maccatalyst18.0")]
		Apac = 0x61706163, // 'apac'

		// any new entries here might need new entries in the CMMediaSubType enum as well
	}

	/// <summary>Format-specific flags for an <see cref="AudioStreamBasicDescription" />.</summary>
	/// <remarks>The meaning of the flag bits depends on the format. For example, the integer and floating-point flags describe PCM samples, while the Apple Lossless values describe the source bit depth.</remarks>
	[Flags]
	public enum AudioFormatFlags : uint // UInt32 in AudioStreamBasicDescription
	{
		/// <summary>If this flag is set, the data is encoded using floating point values instead of integers.</summary>
		IsFloat = (1 << 0),     // 0x1
		/// <summary>If this flag is set, the data is encoded in big endian format otherwise it is in little endian.</summary>
		IsBigEndian = (1 << 1),     // 0x2
		/// <summary>If the data encoded using integers (the IsFloat flag is cleared) this determines whether they are signed or unsigned.</summary>
		IsSignedInteger = (1 << 2),     // 0x4
		/// <summary>Set if the sample bits occupy the entire available bits for the channel, clear if they are high- or low-aligned within the channel.</summary>
		IsPacked = (1 << 3),     // 0x8
		/// <summary>If set, sample bits are on the high bits.</summary>
		IsAlignedHigh = (1 << 4),     // 0x10
		/// <summary>Each channel is stored separately rather than interleaved with the other channels.</summary>
		IsNonInterleaved = (1 << 5),     // 0x20
		/// <summary>If set, the audio data is non-mixable.</summary>
		IsNonMixable = (1 << 6),     // 0x40
		/// <summary>Use this value to indicate that no flags are set.   Use instead of the value zero, as that represents that no flag state is set.</summary>
		FlagsAreAllClear = unchecked((uint) (1 << 31)),

		/// <summary>Linear PCM samples are floating-point values.</summary>
		LinearPCMIsFloat = (1 << 0),     // 0x1
		/// <summary>Linear PCM samples are stored in big-endian byte order.</summary>
		LinearPCMIsBigEndian = (1 << 1),     // 0x2
		/// <summary>Linear PCM integer samples are signed. This flag does not apply to floating-point samples.</summary>
		LinearPCMIsSignedInteger = (1 << 2),     // 0x4
		/// <summary>Linear PCM sample bits fill their storage without padding.</summary>
		LinearPCMIsPacked = (1 << 3),     // 0x8
		/// <summary>Linear PCM audio format: if set, sample bits are on the high bits.</summary>
		LinearPCMIsAlignedHigh = (1 << 4),     // 0x10
		/// <summary>Samples for each linear PCM channel are grouped together rather than interleaved across channels.</summary>
		LinearPCMIsNonInterleaved = (1 << 5),     // 0x20
		/// <summary>The linear PCM stream is nonmixable.</summary>
		LinearPCMIsNonMixable = (1 << 6),     // 0x40

		/// <summary>The bit shift for the fractional-bit count in fixed-point linear PCM samples.</summary>
		LinearPCMSampleFractionShift = 7,
		/// <summary>The mask for the fractional-bit count in fixed-point linear PCM samples. Shift the masked value right by <see cref="LinearPCMSampleFractionShift" /> to read the count.</summary>
		LinearPCMSampleFractionMask = 0x3F << (int) LinearPCMSampleFractionShift,
		/// <summary>Linear PCM audio format: all flags are set to zero.   Use this instead of zero, which means that no flags are configured.</summary>
		LinearPCMFlagsAreAllClear = FlagsAreAllClear,

		/// <summary>Apple Lossless data, native endian, signed integers, 16 bits.</summary>
		AppleLossless16BitSourceData = 1,
		/// <summary>Apple Lossless data, native endian, signed integers, 20 bits (24 bit aligned).</summary>
		AppleLossless20BitSourceData = 2,
		/// <summary>Apple Lossless data, native endian, signed integers, 24 bits.</summary>
		AppleLossless24BitSourceData = 3,
		/// <summary>Apple Lossless data, native endian, signed integers, 32 bits.</summary>
		AppleLossless32BitSourceData = 4,

		/// <summary>Linear PCM samples in a Core Audio Format (CAF) file are floating-point values.</summary>
		CafIsFloat = (1 << 0),
		/// <summary>Linear PCM samples in a Core Audio Format (CAF) file are stored in little-endian byte order.</summary>
		CafIsLittleEndian = (1 << 1),
	}

	[StructLayout (LayoutKind.Sequential)]
	unsafe struct AudioFormatInfo {
		public AudioStreamBasicDescription AudioStreamBasicDescription;
		public byte* MagicCookieWeak;
		public int MagicCookieSize;
	}

	/// <include file="../../docs/api/AudioToolbox/AudioStreamBasicDescription.xml" path="/Documentation/Docs[@DocId='T:AudioToolbox.AudioStreamBasicDescription']/*" />
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	[DebuggerDisplay ("{FormatName}")]
	[StructLayout (LayoutKind.Sequential)]
	public struct AudioStreamBasicDescription {
		/// <summary>The sample rate for the audio data.</summary>
		///         <remarks>
		/// 	  For uncompressed formats, the number of audio samples per channel, per second.   
		///         </remarks>
		public double SampleRate;
		/// <summary>Audio format type.</summary>
		///         <remarks>
		///         </remarks>
		public AudioFormatType Format;
		/// <summary>Audio format specific flags.</summary>
		///         <remarks>
		///         </remarks>
		public AudioFormatFlags FormatFlags;
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public int BytesPerPacket; // uint
		/// <summary>Number of frames per audio packet.</summary>
		///         <remarks>
		///         </remarks>
		public int FramesPerPacket; // uint
		/// <summary>Number of bytes in an audio frame;   Use Zero for compressed formats.</summary>
		///         <remarks>
		/// 	  This value must take into account whether the data is interleaved.   If so, the size must include the whole size for the frame, including interleaved data.
		/// 	</remarks>
		public int BytesPerFrame; // uint
		/// <summary>Number of audio channels.</summary>
		///         <remarks>
		///         </remarks>
		public int ChannelsPerFrame; // uint
		/// <summary>Number of bits for an audio sample, per channel;   Use zero for compressed formats.</summary>
		///         <remarks>
		///         </remarks>
		public int BitsPerChannel; // uint
		/// <summary>Unused, must be zero.</summary>
		///         <remarks>
		///         </remarks>
		public int Reserved; // uint

#if !COREBUILD
		/// <summary>Flag used to indicate that the audio stream can use any rate (can be assigned to the SampleRate field)</summary>
		///         <remarks>
		///         </remarks>
		public const double AudioStreamAnyRate = 0;

		const int AudioUnitSampleFractionBits = 24;
		const AudioFormatFlags AudioFormatFlagIsBigEndian = 0;

		/// <summary>Developers should not use this deprecated field. Canonical is no longer encouraged, since fixed-point no longer provides a performance advantage over floating point. 'AudioFormatFlagsNativeFloatPacked' is preferred instead.</summary>
		///         <remarks>To be added.</remarks>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
		[ObsoletedOSPlatform ("macos10.10", "Canonical is no longer encouraged, since fixed-point no longer provides a performance advantage over floating point. 'AudioFormatFlagsNativeFloatPacked' is preferred instead.")]
		[ObsoletedOSPlatform ("ios8.0", "Canonical is no longer encouraged, since fixed-point no longer provides a performance advantage over floating point. 'AudioFormatFlagsNativeFloatPacked' is preferred instead.")]
		[ObsoletedOSPlatform ("tvos9.0", "Canonical is no longer encouraged, since fixed-point no longer provides a performance advantage over floating point. 'AudioFormatFlagsNativeFloatPacked' is preferred instead.")]
		[ObsoletedOSPlatform ("maccatalyst13.1", "Canonical is no longer encouraged, since fixed-point no longer provides a performance advantage over floating point. 'AudioFormatFlagsNativeFloatPacked' is preferred instead.")]
		public static readonly AudioFormatFlags AudioFormatFlagsAudioUnitCanonical = AudioFormatFlags.IsSignedInteger | (BitConverter.IsLittleEndian ? 0 : AudioFormatFlags.IsBigEndian) |
			AudioFormatFlags.IsPacked | AudioFormatFlags.IsNonInterleaved | (AudioFormatFlags) (AudioUnitSampleFractionBits << (int) AudioFormatFlags.LinearPCMSampleFractionShift);


		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public static readonly AudioFormatFlags AudioFormatFlagsNativeFloat = AudioFormatFlags.IsFloat | AudioFormatFlags.IsPacked | (BitConverter.IsLittleEndian ? 0 : AudioFormatFlags.IsBigEndian);

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public static readonly AudioFormatFlags AudioFormatFlagsAudioUnitNativeFloat = AudioFormatFlags.IsFloat | AudioFormatFlags.IsPacked | (BitConverter.IsLittleEndian ? 0 : AudioFormatFlags.IsBigEndian) | AudioFormatFlags.IsNonInterleaved;

		/// <param name="formatType">Format type for the AudioStreamBasicDescription.</param>
		///         <summary>Initializes the AudioStreamBasicDescription with the specified format type.</summary>
		///         <remarks>
		///         </remarks>
		public AudioStreamBasicDescription (AudioFormatType formatType)
			: this ()
		{
			Format = formatType;
		}

		/// <param name="sampleRate">Sample rate.</param>
		///         <param name="channelsPerFrame">Channels per frame.</param>
		///         <param name="bitsPerChannel">Bits per channel.</param>
		///         <param name="bigEndian">Format data..</param>
		///         <summary>Convenience function to create an AudioStreamBasicDescription for LinearPCM data..</summary>
		///         <returns>
		///         </returns>
		///         <remarks>
		///         </remarks>
		public static AudioStreamBasicDescription CreateLinearPCM (double sampleRate = 44100, uint channelsPerFrame = 2, uint bitsPerChannel = 16, bool bigEndian = false)
		{
			var desc = new AudioStreamBasicDescription (AudioFormatType.LinearPCM);
			desc.SampleRate = sampleRate;
			desc.ChannelsPerFrame = (int) channelsPerFrame;
			desc.BitsPerChannel = (int) bitsPerChannel;
			desc.BytesPerPacket = desc.BytesPerFrame = (int) channelsPerFrame * sizeof (Int16);
			desc.FramesPerPacket = 1;
			desc.FormatFlags = AudioFormatFlags.IsSignedInteger | AudioFormatFlags.IsPacked;
			if (bigEndian)
				desc.FormatFlags |= AudioFormatFlags.IsBigEndian;

			return desc;
		}

		/// <param name="format">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public unsafe static AudioChannelLayoutTag []? GetAvailableEncodeChannelLayoutTags (AudioStreamBasicDescription format)
		{
			var type_size = sizeof (AudioStreamBasicDescription);
			uint size;
			if (AudioFormatPropertyNative.AudioFormatGetPropertyInfo (AudioFormatProperty.AvailableEncodeChannelLayoutTags, type_size, &format, &size) != 0)
				return null;

			var data = new AudioChannelLayoutTag [size / sizeof (AudioChannelLayoutTag)];
			fixed (AudioChannelLayoutTag* ptr = data) {
				var res = AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.AvailableEncodeChannelLayoutTags, type_size, &format, &size, (int*) ptr);
				if (res != 0)
					return null;

				return data;
			}
		}

		/// <param name="format">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public unsafe static int []? GetAvailableEncodeNumberChannels (AudioStreamBasicDescription format)
		{
			uint size;
			if (AudioFormatPropertyNative.AudioFormatGetPropertyInfo (AudioFormatProperty.AvailableEncodeNumberChannels, sizeof (AudioStreamBasicDescription), &format, &size) != 0)
				return null;

			var data = new int [size / sizeof (int)];
			fixed (int* ptr = data) {
				var res = AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.AvailableEncodeNumberChannels, sizeof (AudioStreamBasicDescription), &format, &size, ptr);
				if (res != 0)
					return null;

				return data;
			}
		}

		/// <param name="magicCookie">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public unsafe AudioFormat []? GetOutputFormatList (byte []? magicCookie = null)
		{
			var afi = new AudioFormatInfo ();
			afi.AudioStreamBasicDescription = this;

			var type_size = sizeof (AudioFormat);
			uint size;
			if (AudioFormatPropertyNative.AudioFormatGetPropertyInfo (AudioFormatProperty.OutputFormatList, type_size, &afi, &size) != 0)
				return null;

			Debug.Assert (sizeof (AudioFormat) == type_size);

			var data = new AudioFormat [size / type_size];
			fixed (AudioFormat* ptr = data) {
				var res = AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.OutputFormatList, type_size, &afi, &size, ptr);
				if (res != 0)
					return null;

				Array.Resize (ref data, (int) size / type_size);
				return data;
			}
		}

		/// <param name="magicCookie">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public unsafe AudioFormat []? GetFormatList (byte [] magicCookie)
		{
			if (magicCookie is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (magicCookie));

			var afi = new AudioFormatInfo ();
			afi.AudioStreamBasicDescription = this;

			fixed (byte* b = magicCookie) {
				afi.MagicCookieWeak = b;
				afi.MagicCookieSize = magicCookie.Length;

				var type_size = sizeof (AudioFormat);
				uint size;
				if (AudioFormatPropertyNative.AudioFormatGetPropertyInfo (AudioFormatProperty.FormatList, type_size, &afi, &size) != 0)
					return null;

				Debug.Assert (sizeof (AudioFormat) == type_size);

				var data = new AudioFormat [size / type_size];
				fixed (AudioFormat* ptr = data) {
					var res = AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.FormatList, type_size, &afi, &size, ptr);
					if (res != 0)
						return null;

					Array.Resize (ref data, (int) size / type_size);
					return data;
				}
			}
		}

		/// <param name="format">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static AudioFormatError GetFormatInfo (ref AudioStreamBasicDescription format)
		{
			unsafe {
				var size = sizeof (AudioStreamBasicDescription);
				fixed (AudioStreamBasicDescription* formatPtr = &format)
					return AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.FormatInfo, 0, IntPtr.Zero, &size, formatPtr);
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public unsafe string? FormatName {
			get {
				IntPtr ptr;
				var size = sizeof (IntPtr);

				fixed (AudioStreamBasicDescription* self = &this) {
					if (AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.FormatName, sizeof (AudioStreamBasicDescription), self, &size, &ptr) != 0)
						return null;
				}

				return new CFString (ptr, true);
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public unsafe bool IsEncrypted {
			get {
				uint data;
				var size = sizeof (uint);

				fixed (AudioStreamBasicDescription* self = &this) {
					if (AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.FormatIsEncrypted, sizeof (AudioStreamBasicDescription), self, &size, &data) != 0)
						return false;
				}

				return data != 0;
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public unsafe bool IsExternallyFramed {
			get {
				uint data;
				var size = sizeof (uint);

				fixed (AudioStreamBasicDescription* self = &this) {
					if (AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.FormatIsExternallyFramed, sizeof (AudioStreamBasicDescription), self, &size, &data) != 0)
						return false;
				}

				return data != 0;
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public unsafe bool IsVariableBitrate {
			get {
				uint data;
				var size = sizeof (uint);

				fixed (AudioStreamBasicDescription* self = &this) {
					if (AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.FormatIsVBR, sizeof (AudioStreamBasicDescription), self, &size, &data) != 0)
						return false;
				}

				return data != 0;
			}
		}

		/// <summary>Whether this format is able to combining independently decodable packets with dependent packets.</summary>
		public unsafe bool EmploysDependentPackets {
			get {
				uint data;
				var size = sizeof (uint);

				fixed (AudioStreamBasicDescription* self = &this) {
					if (AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.FormatEmploysDependentPackets, sizeof (AudioStreamBasicDescription), self, &size, &data) != 0)
						return false;
				}

				return data != 0;
			}
		}

		/// <summary>Renders a debugging-friendly description of the contents of the AudioStreamBasicDescription.</summary>
		///         <returns>
		///         </returns>
		///         <remarks>
		///         </remarks>
		public override string ToString ()
		{
			return String.Format ("[SampleRate={0} FormatID={1} FormatFlags={2} BytesPerPacket={3} FramesPerPacket={4} BytesPerFrame={5} ChannelsPerFrame={6} BitsPerChannel={7}]",
						  SampleRate, Format, FormatFlags, BytesPerPacket, FramesPerPacket, BytesPerFrame, ChannelsPerFrame, BitsPerChannel);
		}
#endif // !COREBUILD
	}

	/// <summary>Describes audio packets that do not have a standard size and packets that are interleaved with non-audio data.</summary>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	[StructLayout (LayoutKind.Sequential)]
	public struct AudioStreamPacketDescription {
		/// <summary>The zero-based byte index from the beginning of the buffer to the beginning of the packet.</summary>
		public long StartOffset;
		/// <summary>The number of frames in the packet, or <c>0</c> if the packets are of a constant size.</summary>
		public int VariableFramesInPacket;
		/// <summary>The size of the packet, in bytes.</summary>
		public int DataByteSize;

		/// <summary>Provides a string representation of the packet description.</summary>
		public override string ToString ()
		{
			return String.Format ("StartOffset={0} VariableFramesInPacket={1} DataByteSize={2}", StartOffset, VariableFramesInPacket, DataByteSize);
		}
	}

	/// <summary>A structure that describes dependencies between audio packets.</summary>
	[SupportedOSPlatform ("ios26.0")]
	[SupportedOSPlatform ("maccatalyst26.0")]
	[SupportedOSPlatform ("macos26.0")]
	[SupportedOSPlatform ("tvos26.0")]
	public struct AudioStreamPacketDependencyDescription {
		uint isIndependentlyDecodable;
		uint preRollCount;
		uint flags;
		uint reserved;

		/// <summary>Specifies whether an audio packet is independency decodable, or if more audio packets are required to reset the decoder.</summary>
		public bool IsIndependentlyDecodable {
			get => isIndependentlyDecodable != 0;
			set => isIndependentlyDecodable = value ? (uint) 1 : (uint) 0;
		}

		/// <summary>Specifies how many additional audio packets are required to reset the decoder for audio packets that aren't independenly decodable.</summary>
		/// <remarks>Ignored for independenly decodable audio packets.</remarks>
		public uint PreRollCount {
			get => preRollCount;
			set => preRollCount = value;
		}

		/// <summary>Currently unused.</summary>
		public uint Flags {
			get => flags;
			set => flags = value;
		}

		/// <summary>Currently unused.</summary>
		public uint Reserved {
			get => reserved;
			set => reserved = value;
		}

		/// <summary>Provides a string representation of the packet dependency description.</summary>
		public override string ToString ()
		{
			return $"AudioStreamPacketDependencyDescription[IsIndependentlyDecodable={IsIndependentlyDecodable};PreRollCount={PreRollCount};Flags={Flags}]";
		}
	}

	/// <summary>Flags for the <see cref="AudioToolbox.AudioChannelDescription.Flags" /> property.</summary>
	/// <remarks>Specify either rectangular or spherical coordinates, not both.</remarks>
	[Flags]
	public enum AudioChannelFlags : uint { // UInt32 in AudioPanningInfo -- AudioFormat.h
		/// <summary>No coordinate flags are set.</summary>
		AllOff = 0,
		/// <summary>The coordinates specify left to right, back to front, and down to up.</summary>
		RectangularCoordinates = 1 << 0,
		/// <summary>The coordinates specify azimuth, elevation, and distance.</summary>
		SphericalCoordinates = 1 << 1,
		/// <summary>The coordinates use meters rather than units relative to the unit cube or unit sphere.</summary>
		Meters = 1 << 2,
	}

	/// <summary>Identifies the speaker position or purpose of an audio channel.</summary>
	public enum AudioChannelLabel : int { // UInt32 AudioChannelLabel
		/// <summary>An unknown or unspecified channel.</summary>
		Unknown = -1,
		/// <summary>A channel with no intended use or destination.</summary>
		Unused = 0,
		/// <summary>A channel whose position comes from <see cref="AudioChannelDescription.Coords" /> instead of a predefined speaker location.</summary>
		UseCoordinates = 100,

		/// <summary>The front left channel.</summary>
		Left = 1,
		/// <summary>The front right channel.</summary>
		Right = 2,
		/// <summary>The front center channel.</summary>
		Center = 3,
		/// <summary>The screen low-frequency effects (LFE) channel.</summary>
		LFEScreen = 4,
		/// <summary>The left surround channel.</summary>
		LeftSurround = 5,
		/// <summary>The right surround channel.</summary>
		RightSurround = 6,
		/// <summary>The left center channel.</summary>
		LeftCenter = 7,
		/// <summary>The right center channel.</summary>
		RightCenter = 8,
		/// <summary>The center surround channel.</summary>
		CenterSurround = 9,
		/// <summary>The direct left surround channel.</summary>
		LeftSurroundDirect = 10,
		/// <summary>The direct right surround channel.</summary>
		RightSurroundDirect = 11,
		/// <summary>The top center surround channel.</summary>
		TopCenterSurround = 12,
		/// <summary>The front left height channel.</summary>
		VerticalHeightLeft = 13,
		/// <summary>The front center height channel.</summary>
		VerticalHeightCenter = 14,
		/// <summary>The front right height channel.</summary>
		VerticalHeightRight = 15,
		/// <summary>The top back left channel.</summary>
		TopBackLeft = 16,
		/// <summary>The top back center channel.</summary>
		TopBackCenter = 17,
		/// <summary>The top back right channel.</summary>
		TopBackRight = 18,
		/// <summary>The rear left surround channel.</summary>
		RearSurroundLeft = 33,
		/// <summary>The rear right surround channel.</summary>
		RearSurroundRight = 34,
		/// <summary>The left wide channel.</summary>
		LeftWide = 35,
		/// <summary>The right wide channel.</summary>
		RightWide = 36,
		/// <summary>The second low-frequency effects (LFE) channel.</summary>
		LFE2 = 37,
		/// <summary>The left channel of a stereo mix that matrix-encodes four channels.</summary>
		LeftTotal = 38,
		/// <summary>The right channel of a stereo mix that matrix-encodes four channels.</summary>
		RightTotal = 39,
		/// <summary>An alternate mix for listeners who are deaf or hard of hearing.</summary>
		HearingImpaired = 40,
		/// <summary>The narration channel.</summary>
		Narration = 41,
		/// <summary>A single monophonic channel.</summary>
		Mono = 42,
		/// <summary>An alternate mix that emphasizes dialogue.</summary>
		DialogCentricMix = 43,
		/// <summary>The direct center surround channel.</summary>
		CenterSurroundDirect = 44,
		/// <summary>A channel that carries haptic data.</summary>
		Haptic = 45,

		/// <summary>The top front left channel.</summary>
		LeftTopFront = VerticalHeightLeft,
		/// <summary>The top front center channel.</summary>
		CenterTopFront = VerticalHeightCenter,
		/// <summary>The top front right channel.</summary>
		RightTopFront = VerticalHeightRight,
		/// <summary>The top middle left channel.</summary>
		LeftTopMiddle = 49,
		/// <summary>The top middle center channel.</summary>
		CenterTopMiddle = TopCenterSurround,

		/// <summary>The top middle right channel.</summary>
		RightTopMiddle = 51,
		/// <summary>The top rear left channel.</summary>
		LeftTopRear = 52,
		/// <summary>The top rear center channel.</summary>
		CenterTopRear = 53,
		/// <summary>The top rear right channel.</summary>
		RightTopRear = 54,

		// first order ambisonic channels
		/// <summary>The omnidirectional component of first-order Ambisonics in B-format.</summary>
		Ambisonic_W = 200,
		/// <summary>The front-back component of first-order Ambisonics in B-format.</summary>
		Ambisonic_X = 201,
		/// <summary>The left-right component of first-order Ambisonics in B-format.</summary>
		Ambisonic_Y = 202,
		/// <summary>The up-down component of first-order Ambisonics in B-format.</summary>
		Ambisonic_Z = 203,

		// Mid/Side Recording
		/// <summary>The mid component of a mid-side recording.</summary>
		MS_Mid = 204,
		/// <summary>The side component of a mid-side recording.</summary>
		MS_Side = 205,

		// X-Y Recording
		/// <summary>The X microphone channel of an XY recording.</summary>
		XY_X = 206,
		/// <summary>The Y microphone channel of an XY recording.</summary>
		XY_Y = 207,

		// Binaural Recording
		/// <summary>The left ear channel of a binaural recording.</summary>
		BinauralLeft = 208,
		/// <summary>The right ear channel of a binaural recording.</summary>
		BinauralRight = 209,

		// other
		/// <summary>The left headphone channel.</summary>
		HeadphonesLeft = 301,
		/// <summary>The right headphone channel.</summary>
		HeadphonesRight = 302,
		/// <summary>The click track, which carries timing cues.</summary>
		ClickTrack = 304,
		/// <summary>An alternate language channel.</summary>
		ForeignLanguage = 305,

		// generic discrete channel
		/// <summary>A discrete channel without a channel number or speaker position.</summary>
		Discrete = 400,

		// numbered discrete channel
		/// <summary>Discrete channel 0, with no predefined speaker position.</summary>
		Discrete_0 = (1 << 16) | 0,
		/// <summary>Discrete channel 1, with no predefined speaker position.</summary>
		Discrete_1 = (1 << 16) | 1,
		/// <summary>Discrete channel 2, with no predefined speaker position.</summary>
		Discrete_2 = (1 << 16) | 2,
		/// <summary>Discrete channel 3, with no predefined speaker position.</summary>
		Discrete_3 = (1 << 16) | 3,
		/// <summary>Discrete channel 4, with no predefined speaker position.</summary>
		Discrete_4 = (1 << 16) | 4,
		/// <summary>Discrete channel 5, with no predefined speaker position.</summary>
		Discrete_5 = (1 << 16) | 5,
		/// <summary>Discrete channel 6, with no predefined speaker position.</summary>
		Discrete_6 = (1 << 16) | 6,
		/// <summary>Discrete channel 7, with no predefined speaker position.</summary>
		Discrete_7 = (1 << 16) | 7,
		/// <summary>Discrete channel 8, with no predefined speaker position.</summary>
		Discrete_8 = (1 << 16) | 8,
		/// <summary>Discrete channel 9, with no predefined speaker position.</summary>
		Discrete_9 = (1 << 16) | 9,
		/// <summary>Discrete channel 10, with no predefined speaker position.</summary>
		Discrete_10 = (1 << 16) | 10,
		/// <summary>Discrete channel 11, with no predefined speaker position.</summary>
		Discrete_11 = (1 << 16) | 11,
		/// <summary>Discrete channel 12, with no predefined speaker position.</summary>
		Discrete_12 = (1 << 16) | 12,
		/// <summary>Discrete channel 13, with no predefined speaker position.</summary>
		Discrete_13 = (1 << 16) | 13,
		/// <summary>Discrete channel 14, with no predefined speaker position.</summary>
		Discrete_14 = (1 << 16) | 14,
		/// <summary>Discrete channel 15, with no predefined speaker position.</summary>
		Discrete_15 = (1 << 16) | 15,
		/// <summary>Discrete channel 65535, with no predefined speaker position.</summary>
		Discrete_65535 = (1 << 16) | 65535,

		// HOA ACN channels

		// generic
		/// <summary>An unnumbered higher-order Ambisonics channel in Ambisonic Channel Number (ACN) order.</summary>
		HoaAcn = 500,

		// numbered
		/// <summary>SN3D-normalized higher-order Ambisonics channel with Ambisonic Channel Number 0.</summary>
		HoaAcn0 = (2 << 16) | 0,
		/// <summary>SN3D-normalized higher-order Ambisonics channel with Ambisonic Channel Number 1.</summary>
		HoaAcn1 = (2 << 16) | 1,
		/// <summary>SN3D-normalized higher-order Ambisonics channel with Ambisonic Channel Number 2.</summary>
		HoaAcn2 = (2 << 16) | 2,
		/// <summary>SN3D-normalized higher-order Ambisonics channel with Ambisonic Channel Number 3.</summary>
		HoaAcn3 = (2 << 16) | 3,
		/// <summary>SN3D-normalized higher-order Ambisonics channel with Ambisonic Channel Number 4.</summary>
		HoaAcn4 = (2 << 16) | 4,
		/// <summary>SN3D-normalized higher-order Ambisonics channel with Ambisonic Channel Number 5.</summary>
		HoaAcn5 = (2 << 16) | 5,
		/// <summary>SN3D-normalized higher-order Ambisonics channel with Ambisonic Channel Number 6.</summary>
		HoaAcn6 = (2 << 16) | 6,
		/// <summary>SN3D-normalized higher-order Ambisonics channel with Ambisonic Channel Number 7.</summary>
		HoaAcn7 = (2 << 16) | 7,
		/// <summary>SN3D-normalized higher-order Ambisonics channel with Ambisonic Channel Number 8.</summary>
		HoaAcn8 = (2 << 16) | 8,
		/// <summary>SN3D-normalized higher-order Ambisonics channel with Ambisonic Channel Number 9.</summary>
		HoaAcn9 = (2 << 16) | 9,
		/// <summary>SN3D-normalized higher-order Ambisonics channel with Ambisonic Channel Number 10.</summary>
		HoaAcn10 = (2 << 16) | 10,
		/// <summary>SN3D-normalized higher-order Ambisonics channel with Ambisonic Channel Number 11.</summary>
		HoaAcn11 = (2 << 16) | 11,
		/// <summary>SN3D-normalized higher-order Ambisonics channel with Ambisonic Channel Number 12.</summary>
		HoaAcn12 = (2 << 16) | 12,
		/// <summary>SN3D-normalized higher-order Ambisonics channel with Ambisonic Channel Number 13.</summary>
		HoaAcn13 = (2 << 16) | 13,
		/// <summary>SN3D-normalized higher-order Ambisonics channel with Ambisonic Channel Number 14.</summary>
		HoaAcn14 = (2 << 16) | 14,
		/// <summary>SN3D-normalized higher-order Ambisonics channel with Ambisonic Channel Number 15.</summary>
		HoaAcn15 = (2 << 16) | 15,
		/// <summary>SN3D-normalized higher-order Ambisonics channel with Ambisonic Channel Number 65024.</summary>
		HoaAcn65024 = (2 << 16) | 65024,
		/// <summary>The base label for SN3D-normalized higher-order Ambisonics. Combine it with the channel index using bitwise OR.</summary>
		HoaSn3d = HoaAcn0,
		/// <summary>The base label for N3D-normalized higher-order Ambisonics. Combine it with the channel index using bitwise OR.</summary>
		HoaN3d = (3 << 16),
	}

#if !COREBUILD
	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public static class AudioChannelLabelExtensions {
		/// <param name="value">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static bool IsReserved (this AudioChannelLabel value)
		{
			return (uint) value >= 0xF0000000 && (uint) value <= 0xFFFFFFFE;
		}
	}
#endif

	/// <summary>Identifies the channels present in <see cref="AudioChannelLayout.ChannelUsage" />.</summary>
	[Flags]
	[NativeName ("AudioChannelBitmap")]
	public enum AudioChannelBit : uint // UInt32 mChannelBitmap in AudioChannelLayout
	{
		/// <summary>The front left channel is present.</summary>
		Left = 1 << 0,
		/// <summary>The front right channel is present.</summary>
		Right = 1 << 1,
		/// <summary>The front center channel is present.</summary>
		Center = 1 << 2,
		/// <summary>The screen low-frequency effects (LFE) channel is present.</summary>
		LFEScreen = 1 << 3,
		/// <summary>The left surround channel is present.</summary>
		LeftSurround = 1 << 4,
		/// <summary>The right surround channel is present.</summary>
		RightSurround = 1 << 5,
		/// <summary>The left center channel is present.</summary>
		LeftCenter = 1 << 6,
		/// <summary>The right center channel is present.</summary>
		RightCenter = 1 << 7,
		/// <summary>The center surround channel is present.</summary>
		CenterSurround = 1 << 8,
		/// <summary>The direct left surround channel is present.</summary>
		LeftSurroundDirect = 1 << 9,
		/// <summary>The direct right surround channel is present.</summary>
		RightSurroundDirect = 1 << 10,
		/// <summary>The top center surround channel is present.</summary>
		TopCenterSurround = 1 << 11,
		/// <summary>The front left height channel is present.</summary>
		VerticalHeightLeft = 1 << 12,
		/// <summary>The front center height channel is present.</summary>
		VerticalHeightCenter = 1 << 13,
		/// <summary>The front right height channel is present.</summary>
		VerticalHeightRight = 1 << 14,
		/// <summary>The top back left channel is present.</summary>
		TopBackLeft = 1 << 15,
		/// <summary>The top back center channel is present.</summary>
		TopBackCenter = 1 << 16,
		/// <summary>The top back right channel is present.</summary>
		TopBackRight = 1 << 17,

		/// <summary>The top front left channel is present.</summary>
		LeftTopFront = VerticalHeightLeft,
		/// <summary>The top front center channel is present.</summary>
		CenterTopFront = VerticalHeightCenter,
		/// <summary>The top front right channel is present.</summary>
		RightTopFront = VerticalHeightRight,
		/// <summary>The top middle left channel is present.</summary>
		LeftTopMiddle = 1 << 21,
		/// <summary>The top middle center channel is present.</summary>
		CenterTopMiddle = TopCenterSurround,

		/// <summary>The top middle right channel is present.</summary>
		RightTopMiddle = 1 << 23,
		/// <summary>The top rear left channel is present.</summary>
		LeftTopRear = 1 << 24,
		/// <summary>The top rear center channel is present.</summary>
		CenterTopRear = 1 << 25,
		/// <summary>The top rear right channel is present.</summary>
		RightTopRear = 1 << 26,
	}

	/// <summary>Describes an Audio Channel.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	[StructLayout (LayoutKind.Sequential)]
	public struct AudioChannelDescription {
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public AudioChannelLabel Label;
		/// <summary>Determines how the coordinates should be interpreted.</summary>
		///         <remarks>To be added.</remarks>
		public AudioChannelFlags Flags;
		float Coord0;
		float Coord1;
		float Coord2;
#if !COREBUILD

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public float [] Coords {
			get {
				return new float [3] { Coord0, Coord1, Coord2 };
			}
			set {
				if (value.Length != 3)
					throw new ArgumentException ("Must contain three floats");
				Coord0 = value [0];
				Coord1 = value [1];
				Coord2 = value [2];
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public unsafe string? Name {
			get {
				IntPtr sptr;
				int size = sizeof (IntPtr);
				int ptr_size = sizeof (AudioChannelDescription);
				var ptr = ToPointer ();

				var res = AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.ChannelName, ptr_size, ptr, &size, &sptr);
				Marshal.FreeHGlobal (ptr);
				if (res != 0)
					return null;

				return new CFString (sptr, true);
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public unsafe string? ShortName {
			get {
				IntPtr sptr;
				int size = sizeof (IntPtr);
				int ptr_size = sizeof (AudioChannelDescription);
				var ptr = ToPointer ();

				var res = AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.ChannelShortName, ptr_size, ptr, &size, &sptr);
				Marshal.FreeHGlobal (ptr);
				if (res != 0)
					return null;

				return new CFString (sptr, true);
			}
		}

		internal unsafe IntPtr ToPointer ()
		{
			var ptr = (AudioChannelDescription*) Marshal.AllocHGlobal (sizeof (AudioChannelLabel) + sizeof (AudioChannelFlags) + 3 * sizeof (float));
			*ptr = this;
			return (IntPtr) ptr;
		}

		/// <summary>User visible representation.</summary>
		///         <returns />
		///         <remarks>To be added.</remarks>
		public override string ToString ()
		{
			return String.Format ("[id={0} {1} - {2},{3},{4}", Label, Flags, Coords [0], Coords [1], Coords [2]);
		}
#endif // !COREBUILD
	}

	// CoreAudioTypes.framework/Headers/CoreAudioBaseTypes.h
	/// <summary>Defines the channel mapping and order for an <see cref="AudioChannelLayout" />.</summary>
	public enum AudioChannelLayoutTag : uint { // UInt32 AudioChannelLayoutTag
		/// <summary>Use the individual descriptions in <see cref="AudioChannelLayout.Channels" /> to define the layout.</summary>
		UseChannelDescriptions = (0 << 16) | 0,
		/// <summary>Use <see cref="AudioChannelLayout.ChannelUsage" /> to define which channels are present.</summary>
		UseChannelBitmap = (1 << 16) | 0,

		/// <summary>One mono channel.</summary>
		Mono = (100 << 16) | 1,
		/// <summary>Two stereo channels: front left, then front right.</summary>
		Stereo = (101 << 16) | 2,
		/// <summary>Stereo intended for headphones, with the left channel followed by the right channel.</summary>
		StereoHeadphones = (102 << 16) | 2,
		/// <summary>Matrix-encoded surround in two channels: left total, then right total.</summary>
		MatrixStereo = (103 << 16) | 2,
		/// <summary>A mid-side recording, with the mid channel followed by the side channel.</summary>
		MidSide = (104 << 16) | 2,
		/// <summary>A coincident stereo microphone pair, with the X channel followed by the Y channel.</summary>
		XY = (105 << 16) | 2,
		/// <summary>A binaural recording, with the left ear channel followed by the right ear channel.</summary>
		Binaural = (106 << 16) | 2,
		/// <summary>First-order Ambisonics in B-format, in W, X, Y, Z order.</summary>
		Ambisonic_B_Format = (107 << 16) | 4,

		/// <summary>Four speakers spaced 90 degrees apart, ordered front left, front right, left surround, right surround.</summary>
		Quadraphonic = (108 << 16) | 4,
		/// <summary>Five speakers spaced 72 degrees apart, ordered front left, front right, left surround, right surround, front center.</summary>
		Pentagonal = (109 << 16) | 5,
		/// <summary>Six speakers spaced 60 degrees apart, ordered front left, front right, left surround, right surround, front center, center surround.</summary>
		Hexagonal = (110 << 16) | 6,
		/// <summary>Eight speakers spaced 45 degrees apart, ordered front left, front right, left surround, right surround, front center, center surround, left wide, right wide.</summary>
		Octagonal = (111 << 16) | 8,
		/// <summary>Eight channels at the corners of a cube, ordered front left, front right, rear left, rear right, top front left, top front right, top rear left, top rear right.</summary>
		Cube = (112 << 16) | 8,


		/// <summary>MPEG 1.0 layout with the same channel order as <see cref="Mono" />.</summary>
		MPEG_1_0 = Mono,
		/// <summary>MPEG 2.0 layout with the same channel order as <see cref="Stereo" />.</summary>
		MPEG_2_0 = Stereo,
		/// <summary>MPEG 3.0 layout, ordered front left, front right, front center.</summary>
		MPEG_3_0_A = (113 << 16) | 3,
		/// <summary>MPEG 3.0 layout, ordered front center, front left, front right.</summary>
		MPEG_3_0_B = (114 << 16) | 3,
		/// <summary>MPEG 4.0 layout, ordered front left, front right, front center, center surround.</summary>
		MPEG_4_0_A = (115 << 16) | 4,
		/// <summary>MPEG 4.0 layout, ordered front center, front left, front right, center surround.</summary>
		MPEG_4_0_B = (116 << 16) | 4,
		/// <summary>MPEG 5.0 layout, ordered front left, front right, front center, left surround, right surround.</summary>
		MPEG_5_0_A = (117 << 16) | 5,
		/// <summary>MPEG 5.0 layout, ordered front left, front right, left surround, right surround, front center.</summary>
		MPEG_5_0_B = (118 << 16) | 5,
		/// <summary>MPEG 5.0 layout, ordered front left, front center, front right, left surround, right surround.</summary>
		MPEG_5_0_C = (119 << 16) | 5,
		/// <summary>MPEG 5.0 layout, ordered front center, front left, front right, left surround, right surround.</summary>
		MPEG_5_0_D = (120 << 16) | 5,
		/// <summary>MPEG 5.1 layout, ordered front left, front right, front center, LFE, left surround, right surround.</summary>
		MPEG_5_1_A = (121 << 16) | 6,
		/// <summary>MPEG 5.1 layout, ordered front left, front right, left surround, right surround, front center, LFE.</summary>
		MPEG_5_1_B = (122 << 16) | 6,
		/// <summary>MPEG 5.1 layout, ordered front left, front center, front right, left surround, right surround, LFE.</summary>
		MPEG_5_1_C = (123 << 16) | 6,
		/// <summary>MPEG 5.1 layout, ordered front center, front left, front right, left surround, right surround, LFE.</summary>
		MPEG_5_1_D = (124 << 16) | 6,
		/// <summary>MPEG 6.1 layout, ordered front left, front right, front center, LFE, left surround, right surround, center surround.</summary>
		MPEG_6_1_A = (125 << 16) | 7,
		/// <summary>MPEG 7.1 layout, ordered front left, front right, front center, LFE, left surround, right surround, left center, right center.</summary>
		MPEG_7_1_A = (126 << 16) | 8,
		/// <summary>MPEG 7.1 layout, ordered front center, left center, right center, front left, front right, left surround, right surround, LFE.</summary>
		MPEG_7_1_B = (127 << 16) | 8,
		/// <summary>MPEG 7.1 layout, ordered front left, front right, front center, LFE, left surround, right surround, rear left surround, rear right surround.</summary>
		MPEG_7_1_C = (128 << 16) | 8,
		/// <summary>Default Emagic 7.1 layout, ordered front left, front right, left surround, right surround, front center, LFE, left center, right center.</summary>
		Emagic_Default_7_1 = (129 << 16) | 8,
		/// <summary>SMPTE digital television layout, ordered front left, front right, front center, LFE, left surround, right surround, left total, right total.</summary>
		SMPTE_DTV = (130 << 16) | 8,

		/// <summary>ITU layout with the same channel order as <see cref="Mono" />.</summary>
		ITU_1_0 = Mono,
		/// <summary>ITU layout with the same channel order as <see cref="Stereo" />.</summary>
		ITU_2_0 = Stereo,

		/// <summary>ITU layout, ordered front left, front right, center surround.</summary>
		ITU_2_1 = (131 << 16) | 3,
		/// <summary>ITU layout, ordered front left, front right, left surround, right surround.</summary>
		ITU_2_2 = (132 << 16) | 4,
		/// <summary>ITU layout with the same channel order as <see cref="MPEG_3_0_A" />.</summary>
		ITU_3_0 = MPEG_3_0_A,
		/// <summary>ITU layout with the same channel order as <see cref="MPEG_4_0_A" />.</summary>
		ITU_3_1 = MPEG_4_0_A,

		/// <summary>ITU layout with the same channel order as <see cref="MPEG_5_0_A" />.</summary>
		ITU_3_2 = MPEG_5_0_A,
		/// <summary>ITU layout with the same channel order as <see cref="MPEG_5_1_A" />.</summary>
		ITU_3_2_1 = MPEG_5_1_A,
		/// <summary>ITU layout with the same channel order as <see cref="MPEG_7_1_C" />.</summary>
		ITU_3_4_1 = MPEG_7_1_C,


		/// <summary>DVD layout with the same channel order as <see cref="Mono" />.</summary>
		DVD_0 = Mono,
		/// <summary>DVD layout with the same channel order as <see cref="Stereo" />.</summary>
		DVD_1 = Stereo,
		/// <summary>DVD layout with the same channel order as <see cref="ITU_2_1" />.</summary>
		DVD_2 = ITU_2_1,
		/// <summary>DVD layout with the same channel order as <see cref="ITU_2_2" />.</summary>
		DVD_3 = ITU_2_2,
		/// <summary>DVD layout, ordered front left, front right, LFE.</summary>
		DVD_4 = (133 << 16) | 3,
		/// <summary>DVD layout, ordered front left, front right, LFE, center surround.</summary>
		DVD_5 = (134 << 16) | 4,
		/// <summary>DVD layout, ordered front left, front right, LFE, left surround, right surround.</summary>
		DVD_6 = (135 << 16) | 5,
		/// <summary>DVD layout with the same channel order as <see cref="MPEG_3_0_A" />.</summary>
		DVD_7 = MPEG_3_0_A,
		/// <summary>DVD layout with the same channel order as <see cref="MPEG_4_0_A" />.</summary>
		DVD_8 = MPEG_4_0_A,
		/// <summary>DVD layout with the same channel order as <see cref="MPEG_5_0_A" />.</summary>
		DVD_9 = MPEG_5_0_A,
		/// <summary>DVD layout, ordered front left, front right, front center, LFE.</summary>
		DVD_10 = (136 << 16) | 4,
		/// <summary>DVD layout, ordered front left, front right, front center, LFE, center surround.</summary>
		DVD_11 = (137 << 16) | 5,
		/// <summary>DVD layout with the same channel order as <see cref="MPEG_5_1_A" />.</summary>
		DVD_12 = MPEG_5_1_A,

		/// <summary>DVD layout with the same channel order as <see cref="DVD_8" />.</summary>
		DVD_13 = DVD_8,
		/// <summary>DVD layout with the same channel order as <see cref="DVD_9" />.</summary>
		DVD_14 = DVD_9,
		/// <summary>DVD layout with the same channel order as <see cref="DVD_10" />.</summary>
		DVD_15 = DVD_10,
		/// <summary>DVD layout with the same channel order as <see cref="DVD_11" />.</summary>
		DVD_16 = DVD_11,
		/// <summary>DVD layout with the same channel order as <see cref="DVD_12" />.</summary>
		DVD_17 = DVD_12,
		/// <summary>DVD layout, ordered front left, front right, left surround, right surround, LFE.</summary>
		DVD_18 = (138 << 16) | 5,
		/// <summary>DVD layout with the same channel order as <see cref="MPEG_5_0_B" />.</summary>
		DVD_19 = MPEG_5_0_B,
		/// <summary>DVD layout with the same channel order as <see cref="MPEG_5_1_B" />.</summary>
		DVD_20 = MPEG_5_1_B,

		/// <summary>Audio Unit layout with the same channel order as <see cref="Quadraphonic" />.</summary>
		AudioUnit_4 = Quadraphonic,
		/// <summary>Audio Unit layout with the same channel order as <see cref="Pentagonal" />.</summary>
		AudioUnit_5 = Pentagonal,
		/// <summary>Audio Unit layout with the same channel order as <see cref="Hexagonal" />.</summary>
		AudioUnit_6 = Hexagonal,
		/// <summary>Audio Unit layout with the same channel order as <see cref="Octagonal" />.</summary>
		AudioUnit_8 = Octagonal,

		/// <summary>Audio Unit 5.0 layout with the same channel order as <see cref="MPEG_5_0_B" />.</summary>
		AudioUnit_5_0 = MPEG_5_0_B,
		/// <summary>Audio Unit 6.0 layout, ordered front left, front right, left surround, right surround, front center, center surround.</summary>
		AudioUnit_6_0 = (139 << 16) | 6,
		/// <summary>Audio Unit 7.0 layout, ordered front left, front right, left surround, right surround, front center, rear left surround, rear right surround.</summary>
		AudioUnit_7_0 = (140 << 16) | 7,
		/// <summary>Audio Unit 7.0 layout, ordered front left, front right, left surround, right surround, front center, left center, right center.</summary>
		AudioUnit_7_0_Front = (148 << 16) | 7,
		/// <summary>Audio Unit 5.1 layout with the same channel order as <see cref="MPEG_5_1_A" />.</summary>
		AudioUnit_5_1 = MPEG_5_1_A,
		/// <summary>Audio Unit 6.1 layout with the same channel order as <see cref="MPEG_6_1_A" />.</summary>
		AudioUnit_6_1 = MPEG_6_1_A,
		/// <summary>Audio Unit 7.1 layout with the same channel order as <see cref="MPEG_7_1_C" />.</summary>
		AudioUnit_7_1 = MPEG_7_1_C,
		/// <summary>Audio Unit 7.1 layout with the same channel order as <see cref="MPEG_7_1_A" />.</summary>
		AudioUnit_7_1_Front = MPEG_7_1_A,

		/// <summary>AAC 3.0 layout with the same channel order as <see cref="MPEG_3_0_B" />.</summary>
		AAC_3_0 = MPEG_3_0_B,
		/// <summary>AAC layout with the same channel order as <see cref="Quadraphonic" />.</summary>
		AAC_Quadraphonic = Quadraphonic,
		/// <summary>AAC 4.0 layout with the same channel order as <see cref="MPEG_4_0_B" />.</summary>
		AAC_4_0 = MPEG_4_0_B,
		/// <summary>AAC 5.0 layout with the same channel order as <see cref="MPEG_5_0_D" />.</summary>
		AAC_5_0 = MPEG_5_0_D,
		/// <summary>AAC 5.1 layout with the same channel order as <see cref="MPEG_5_1_D" />.</summary>
		AAC_5_1 = MPEG_5_1_D,
		/// <summary>AAC 6.0 layout, ordered front center, front left, front right, left surround, right surround, center surround.</summary>
		AAC_6_0 = (141 << 16) | 6,
		/// <summary>AAC 6.1 layout, ordered front center, front left, front right, left surround, right surround, center surround, LFE.</summary>
		AAC_6_1 = (142 << 16) | 7,
		/// <summary>AAC 7.0 layout, ordered front center, front left, front right, left surround, right surround, rear left surround, rear right surround.</summary>
		AAC_7_0 = (143 << 16) | 7,
		/// <summary>AAC 7.1 layout with the same channel order as <see cref="MPEG_7_1_B" />.</summary>
		AAC_7_1 = MPEG_7_1_B,
		/// <summary>AAC 7.1 layout, ordered front center, front left, front right, left surround, right surround, rear left surround, rear right surround, LFE.</summary>
		AAC_7_1_B = (183 << 16) | 8,
		/// <summary>AAC 7.1 layout, ordered front center, front left, front right, left surround, right surround, LFE, front left height, front right height.</summary>
		AAC_7_1_C = (184 << 16) | 8,
		/// <summary>AAC layout, ordered front center, front left, front right, left surround, right surround, rear left surround, rear right surround, center surround.</summary>
		AAC_Octagonal = (144 << 16) | 8,

		/// <summary>Standard TMH 10.2 layout, ordered front left, front right, front center, front center height, direct left surround, direct right surround, left surround, right surround, front left height, front right height, left wide, right wide, direct center surround, center surround, first LFE, second LFE.</summary>
		TMH_10_2_std = (145 << 16) | 16,
		/// <summary>The <see cref="TMH_10_2_std" /> layout followed by left center, right center, hearing-impaired, narration, and haptic channels.</summary>
		TMH_10_2_full = (146 << 16) | 21,

		/// <summary>AC-3 1.0.1 layout, ordered front center, LFE.</summary>
		AC3_1_0_1 = (149 << 16) | 2,
		/// <summary>AC-3 3.0 layout, ordered front left, front center, front right.</summary>
		AC3_3_0 = (150 << 16) | 3,
		/// <summary>AC-3 3.1 layout, ordered front left, front center, front right, center surround.</summary>
		AC3_3_1 = (151 << 16) | 4,
		/// <summary>AC-3 3.0.1 layout, ordered front left, front center, front right, LFE.</summary>
		AC3_3_0_1 = (152 << 16) | 4,
		/// <summary>AC-3 2.1.1 layout, ordered front left, front right, center surround, LFE.</summary>
		AC3_2_1_1 = (153 << 16) | 4,
		/// <summary>AC-3 3.1.1 layout, ordered front left, front center, front right, center surround, LFE.</summary>
		AC3_3_1_1 = (154 << 16) | 5,

		/// <summary>Enhanced AC-3 6.0 layout, ordered front left, front center, front right, left surround, right surround, center surround.</summary>
		EAC_6_0_A = (155 << 16) | 6,
		/// <summary>Enhanced AC-3 7.0 layout, ordered front left, front center, front right, left surround, right surround, rear left surround, rear right surround.</summary>
		EAC_7_0_A = (156 << 16) | 7,

		/// <summary>Enhanced AC-3 6.1 layout, ordered front left, front center, front right, left surround, right surround, LFE, center surround.</summary>
		EAC3_6_1_A = (157 << 16) | 7,
		/// <summary>Enhanced AC-3 6.1 layout, ordered front left, front center, front right, left surround, right surround, LFE, top surround.</summary>
		EAC3_6_1_B = (158 << 16) | 7,
		/// <summary>Enhanced AC-3 6.1 layout, ordered front left, front center, front right, left surround, right surround, LFE, front center height.</summary>
		EAC3_6_1_C = (159 << 16) | 7,
		/// <summary>Enhanced AC-3 7.1 layout, ordered front left, front center, front right, left surround, right surround, LFE, rear left surround, rear right surround.</summary>
		EAC3_7_1_A = (160 << 16) | 8,
		/// <summary>Enhanced AC-3 7.1 layout, ordered front left, front center, front right, left surround, right surround, LFE, left center, right center.</summary>
		EAC3_7_1_B = (161 << 16) | 8,
		/// <summary>Enhanced AC-3 7.1 layout, ordered front left, front center, front right, left surround, right surround, LFE, direct left surround, direct right surround.</summary>
		EAC3_7_1_C = (162 << 16) | 8,
		/// <summary>Enhanced AC-3 7.1 layout, ordered front left, front center, front right, left surround, right surround, LFE, left wide, right wide.</summary>
		EAC3_7_1_D = (163 << 16) | 8,
		/// <summary>Enhanced AC-3 7.1 layout, ordered front left, front center, front right, left surround, right surround, LFE, front left height, front right height.</summary>
		EAC3_7_1_E = (164 << 16) | 8,

		/// <summary>Enhanced AC-3 7.1 layout, ordered front left, front center, front right, left surround, right surround, LFE, center surround, top surround.</summary>
		EAC3_7_1_F = (165 << 16) | 8,
		/// <summary>Enhanced AC-3 7.1 layout, ordered front left, front center, front right, left surround, right surround, LFE, center surround, front center height.</summary>
		EAC3_7_1_G = (166 << 16) | 8,
		/// <summary>Enhanced AC-3 7.1 layout, ordered front left, front center, front right, left surround, right surround, LFE, top surround, front center height.</summary>
		EAC3_7_1_H = (167 << 16) | 8,

		/// <summary>DTS 3.1 layout, ordered front center, front left, front right, LFE.</summary>
		DTS_3_1 = (168 << 16) | 4,
		/// <summary>DTS 4.1 layout, ordered front center, front left, front right, center surround, LFE.</summary>
		DTS_4_1 = (169 << 16) | 5,
		/// <summary>DTS 6.0 layout, ordered left center, right center, front left, front right, left surround, right surround.</summary>
		DTS_6_0_A = (170 << 16) | 6,
		/// <summary>DTS 6.0 layout, ordered front center, front left, front right, rear left surround, rear right surround, top surround.</summary>
		DTS_6_0_B = (171 << 16) | 6,
		/// <summary>DTS 6.0 layout, ordered front center, center surround, front left, front right, rear left surround, rear right surround.</summary>
		DTS_6_0_C = (172 << 16) | 6,
		/// <summary>DTS 6.1 layout, ordered left center, right center, front left, front right, left surround, right surround, LFE.</summary>
		DTS_6_1_A = (173 << 16) | 7,
		/// <summary>DTS 6.1 layout, ordered front center, front left, front right, rear left surround, rear right surround, top surround, LFE.</summary>
		DTS_6_1_B = (174 << 16) | 7,
		/// <summary>DTS 6.1 layout, ordered front center, center surround, front left, front right, rear left surround, rear right surround, LFE.</summary>
		DTS_6_1_C = (175 << 16) | 7,
		/// <summary>DTS 7.0 layout, ordered left center, front center, right center, front left, front right, left surround, right surround.</summary>
		DTS_7_0 = (176 << 16) | 7,
		/// <summary>DTS 7.1 layout, ordered left center, front center, right center, front left, front right, left surround, right surround, LFE.</summary>
		DTS_7_1 = (177 << 16) | 8,
		/// <summary>DTS 8.0 layout, ordered left center, right center, front left, front right, left surround, right surround, rear left surround, rear right surround.</summary>
		DTS_8_0_A = (178 << 16) | 8,
		/// <summary>DTS 8.0 layout, ordered left center, front center, right center, front left, front right, left surround, center surround, right surround.</summary>
		DTS_8_0_B = (179 << 16) | 8,
		/// <summary>DTS 8.1 layout, ordered left center, right center, front left, front right, left surround, right surround, rear left surround, rear right surround, LFE.</summary>
		DTS_8_1_A = (180 << 16) | 9,
		/// <summary>DTS 8.1 layout, ordered left center, front center, right center, front left, front right, left surround, center surround, right surround, LFE.</summary>
		DTS_8_1_B = (181 << 16) | 9,
		/// <summary>DTS 6.1 layout, ordered front center, front left, front right, left surround, right surround, LFE, center surround.</summary>
		DTS_6_1_D = (182 << 16) | 7,

		/// <summary>WAVE 2.1 layout with the same channel order as <see cref="DVD_4" />.</summary>
		Wave_2_1 = DVD_4,
		/// <summary>WAVE 3.0 layout with the same channel order as <see cref="MPEG_3_0_A" />.</summary>
		Wave_3_0 = MPEG_3_0_A,
		/// <summary>WAVE 4.0 layout with the same channel order as <see cref="ITU_2_2" />.</summary>
		Wave_4_0_A = ITU_2_2,
		/// <summary>WAVE 4.0 layout, ordered front left, front right, rear left surround, rear right surround.</summary>
		Wave_4_0_B = (185 << 16) | 4,
		/// <summary>WAVE 5.0 layout with the same channel order as <see cref="MPEG_5_0_A" />.</summary>
		Wave_5_0_A = MPEG_5_0_A,
		/// <summary>WAVE 5.0 layout, ordered front left, front right, front center, rear left surround, rear right surround.</summary>
		Wave_5_0_B = (186 << 16) | 5,
		/// <summary>WAVE 5.1 layout with the same channel order as <see cref="MPEG_5_1_A" />.</summary>
		Wave_5_1_A = MPEG_5_1_A,
		/// <summary>WAVE 5.1 layout, ordered front left, front right, front center, LFE, rear left surround, rear right surround.</summary>
		Wave_5_1_B = (187 << 16) | 6,
		/// <summary>WAVE 6.1 layout, ordered front left, front right, front center, LFE, center surround, left surround, right surround.</summary>
		Wave_6_1 = (188 << 16) | 7,
		/// <summary>WAVE 7.1 layout, ordered front left, front right, front center, LFE, rear left surround, rear right surround, left surround, right surround.</summary>
		Wave_7_1 = (189 << 16) | 8,

		/// <summary>Higher-order Ambisonics in Ambisonic Channel Number (ACN) order with SN3D normalization. Combine the tag with the channel count using bitwise OR.</summary>
		HOA_ACN_SN3D = (190U << 16),
		/// <summary>Higher-order Ambisonics in Ambisonic Channel Number (ACN) order with N3D normalization. Combine the tag with the channel count using bitwise OR.</summary>
		HOA_ACN_N3D = (191U << 16),

		/// <summary>Dolby Atmos 7.1.4 layout, ordered front left, front right, front center, LFE, left surround, right surround, rear left surround, rear right surround, front left height, front right height, top rear left, top rear right.</summary>
		Atmos_7_1_4 = (192 << 16) | 12,
		/// <summary>Dolby Atmos 9.1.6 layout, ordered front left, front right, front center, LFE, left surround, right surround, rear left surround, rear right surround, left wide, right wide, front left height, front right height, top middle left, top middle right, top rear left, top rear right.</summary>
		Atmos_9_1_6 = (193 << 16) | 16,
		/// <summary>Dolby Atmos 5.1.2 layout, ordered front left, front right, front center, LFE, left surround, right surround, top middle left, top middle right.</summary>
		Atmos_5_1_2 = (194 << 16) | 8,
		/// <summary>Dolby Atmos 5.1.4 layout, ordered front left, front right, front center, LFE, left surround, right surround, front left height, front right height, top rear left, top rear right.</summary>
		Atmos_5_1_4 = (195U << 16) | 10,
		/// <summary>Dolby Atmos 7.1.2 layout, ordered front left, front right, front center, LFE, left surround, right surround, rear left surround, rear right surround, top middle left, top middle right.</summary>
		Atmos_7_1_2 = (196U << 16) | 10,

		/// <summary>Logic layout with the same channel order as <see cref="Mono" />.</summary>
		Logic_Mono = Mono,
		/// <summary>Logic layout with the same channel order as <see cref="Stereo" />.</summary>
		Logic_Stereo = Stereo,
		/// <summary>Logic layout with the same channel order as <see cref="Quadraphonic" />.</summary>
		Logic_Quadraphonic = Quadraphonic,
		/// <summary>Logic 4.0 layout with the same channel order as <see cref="MPEG_4_0_A" />.</summary>
		Logic_4_0_A = MPEG_4_0_A,
		/// <summary>Logic 4.0 layout with the same channel order as <see cref="MPEG_4_0_B" />.</summary>
		Logic_4_0_B = MPEG_4_0_B,
		/// <summary>Logic 4.0 layout, ordered front left, front right, center surround, front center.</summary>
		Logic_4_0_C = (197U << 16) | 4,
		/// <summary>Logic 5.0 layout with the same channel order as <see cref="MPEG_5_0_A" />.</summary>
		Logic_5_0_A = MPEG_5_0_A,
		/// <summary>Logic 5.0 layout with the same channel order as <see cref="MPEG_5_0_B" />.</summary>
		Logic_5_0_B = MPEG_5_0_B,
		/// <summary>Logic 5.0 layout with the same channel order as <see cref="MPEG_5_0_C" />.</summary>
		Logic_5_0_C = MPEG_5_0_C,
		/// <summary>Logic 5.0 layout with the same channel order as <see cref="MPEG_5_0_D" />.</summary>
		Logic_5_0_D = MPEG_5_0_D,
		/// <summary>Logic 5.1 layout with the same channel order as <see cref="MPEG_5_1_A" />.</summary>
		Logic_5_1_A = MPEG_5_1_A,
		/// <summary>Logic 5.1 layout with the same channel order as <see cref="MPEG_5_1_B" />.</summary>
		Logic_5_1_B = MPEG_5_1_B,
		/// <summary>Logic 5.1 layout with the same channel order as <see cref="MPEG_5_1_C" />.</summary>
		Logic_5_1_C = MPEG_5_1_C,
		/// <summary>Logic 5.1 layout with the same channel order as <see cref="MPEG_5_1_D" />.</summary>
		Logic_5_1_D = MPEG_5_1_D,
		/// <summary>Logic 6.0 layout with the same channel order as <see cref="AAC_6_0" />.</summary>
		Logic_6_0_A = AAC_6_0,
		/// <summary>Logic 6.0 layout, ordered front left, front right, left surround, right surround, center surround, front center.</summary>
		Logic_6_0_B = (198U << 16) | 6,
		/// <summary>Logic 6.0 layout with the same channel order as <see cref="AudioUnit_6_0" />.</summary>
		Logic_6_0_C = AudioUnit_6_0,
		/// <summary>Logic 6.1 layout with the same channel order as <see cref="AAC_6_1" />.</summary>
		Logic_6_1_A = AAC_6_1,
		/// <summary>Logic 6.1 layout, ordered front left, front right, left surround, right surround, center surround, front center, LFE.</summary>
		Logic_6_1_B = (199U << 16) | 7,
		/// <summary>Logic 6.1 layout with the same channel order as <see cref="MPEG_6_1_A" />.</summary>
		Logic_6_1_C = MPEG_6_1_A,
		/// <summary>Logic 6.1 layout, ordered front left, front center, front right, left surround, center surround, right surround, LFE.</summary>
		Logic_6_1_D = (200U << 16) | 7,
		/// <summary>Logic 7.1 layout with the same channel order as <see cref="AudioUnit_7_1" />.</summary>
		Logic_7_1_A = AudioUnit_7_1,
		/// <summary>Logic 7.1 layout, ordered front left, front right, left surround, right surround, rear left surround, rear right surround, front center, LFE.</summary>
		Logic_7_1_B = (201U << 16) | 8,
		/// <summary>Logic 7.1 layout with the same channel order as <see cref="MPEG_7_1_C" />.</summary>
		Logic_7_1_C = MPEG_7_1_C,
		/// <summary>Logic 7.1 layout with the same channel order as <see cref="MPEG_7_1_A" />.</summary>
		Logic_7_1_SDDS_A = MPEG_7_1_A,
		/// <summary>Logic 7.1 layout with the same channel order as <see cref="MPEG_7_1_B" />.</summary>
		Logic_7_1_SDDS_B = MPEG_7_1_B,
		/// <summary>Logic 7.1 layout with the same channel order as <see cref="Emagic_Default_7_1" />.</summary>
		Logic_7_1_SDDS_C = Emagic_Default_7_1,
		/// <summary>Logic Dolby Atmos 5.1.2 layout with the same channel order as <see cref="Atmos_5_1_2" />.</summary>
		Logic_Atmos_5_1_2 = Atmos_5_1_2,
		/// <summary>Logic Dolby Atmos 5.1.4 layout with the same channel order as <see cref="Atmos_5_1_4" />.</summary>
		Logic_Atmos_5_1_4 = Atmos_5_1_4,
		/// <summary>Logic Dolby Atmos 7.1.2 layout with the same channel order as <see cref="Atmos_7_1_2" />.</summary>
		Logic_Atmos_7_1_2 = Atmos_7_1_2,
		/// <summary>Logic Dolby Atmos 7.1.4 layout with the same channel order as <see cref="Atmos_7_1_4" />.</summary>
		Logic_Atmos_7_1_4_A = Atmos_7_1_4,
		/// <summary>Logic Dolby Atmos 7.1.4 layout, ordered front left, front right, rear left surround, rear right surround, left surround, right surround, front center, LFE, front left height, front right height, top rear left, top rear right.</summary>
		Logic_Atmos_7_1_4_B = (202U << 16) | 12,
		/// <summary>Logic Dolby Atmos 7.1.6 layout, ordered front left, front right, rear left surround, rear right surround, left surround, right surround, front center, LFE, front left height, front right height, top middle left, top middle right, top rear left, top rear right.</summary>
		Logic_Atmos_7_1_6 = (203U << 16) | 14,

		/// <summary>Discrete channels in numerical order, with no predefined speaker positions. Combine the tag with the channel count using bitwise OR.</summary>
		DiscreteInOrder = (147 << 16) | 0,                       // needs to be ORed with the actual number of channels  


		/// <summary>Ogg 3.0 layout with the same channel order as <see cref="AC3_3_0" />.</summary>
		[SupportedOSPlatform ("ios17.0")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos17.0")]
		[SupportedOSPlatform ("maccatalyst")]
		Ogg_3_0 = AC3_3_0,
		/// <summary>Ogg 4.0 layout with the same channel order as <see cref="Wave_4_0_B" />.</summary>
		[SupportedOSPlatform ("ios17.0")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos17.0")]
		[SupportedOSPlatform ("maccatalyst")]
		Ogg_4_0 = Wave_4_0_B,
		/// <summary>Ogg 5.0 layout, ordered front left, front center, front right, rear left surround, rear right surround.</summary>
		[SupportedOSPlatform ("ios17.0")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos17.0")]
		[SupportedOSPlatform ("maccatalyst")]
		Ogg_5_0 = (212U << 16) | 5,
		/// <summary>Ogg 5.1 layout, ordered front left, front center, front right, rear left surround, rear right surround, LFE.</summary>
		[SupportedOSPlatform ("ios17.0")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos17.0")]
		[SupportedOSPlatform ("maccatalyst")]
		Ogg_5_1 = (213U << 16) | 6,
		/// <summary>Ogg 6.1 layout, ordered front left, front center, front right, left surround, right surround, center surround, LFE.</summary>
		[SupportedOSPlatform ("ios17.0")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos17.0")]
		[SupportedOSPlatform ("maccatalyst")]
		Ogg_6_1 = (214U << 16) | 7,
		/// <summary>Ogg 7.1 layout, ordered front left, front center, front right, left surround, right surround, rear left surround, rear right surround, LFE.</summary>
		[SupportedOSPlatform ("ios17.0")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos17.0")]
		[SupportedOSPlatform ("maccatalyst")]
		Ogg_7_1 = (215U << 16) | 8,

		/// <summary>MPEG 5.0 layout, ordered front left, front right, rear left surround, rear right surround, front center.</summary>
		[SupportedOSPlatform ("ios18.0")]
		[SupportedOSPlatform ("maccatalyst18.0")]
		[SupportedOSPlatform ("macos15.0")]
		[SupportedOSPlatform ("tvos18.0")]
		MPEG_5_0_E = (216U << 16) | 5,

		/// <summary>MPEG 5.1 layout, ordered front left, front right, rear left surround, rear right surround, front center, LFE.</summary>
		[SupportedOSPlatform ("ios18.0")]
		[SupportedOSPlatform ("maccatalyst18.0")]
		[SupportedOSPlatform ("macos15.0")]
		[SupportedOSPlatform ("tvos18.0")]
		MPEG_5_1_E = (217U << 16) | 6,

		/// <summary>MPEG 6.1 layout, ordered front left, front right, left surround, right surround, front center, center surround, LFE.</summary>
		[SupportedOSPlatform ("ios18.0")]
		[SupportedOSPlatform ("maccatalyst18.0")]
		[SupportedOSPlatform ("macos15.0")]
		[SupportedOSPlatform ("tvos18.0")]
		MPEG_6_1_B = (218U << 16) | 7,

		/// <summary>MPEG 7.1 layout, ordered front left, front right, rear left surround, rear right surround, left surround, right surround, front center, LFE.</summary>
		[SupportedOSPlatform ("ios18.0")]
		[SupportedOSPlatform ("maccatalyst18.0")]
		[SupportedOSPlatform ("macos15.0")]
		[SupportedOSPlatform ("tvos18.0")]
		MPEG_7_1_D = (219U << 16) | 8,

		/// <summary>An unknown layout. Combine the tag with the channel count using bitwise OR.</summary>
		Unknown = 0xFFFF0000,                          // needs to be ORed with the actual number of channels
	}

#if !COREBUILD
	/// <summary>An extension class that provides a <see cref="AudioToolbox.AudioChannelLayoutTagExtensions.ToAudioChannel(AudioToolbox.AudioChannelLayoutTag)" /> extension method to the <see cref="AudioToolbox.AudioChannelLayoutTag" /> class.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public static class AudioChannelLayoutTagExtensions {
		/// <param name="layoutTag">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static AudioChannelBit? ToAudioChannel (this AudioChannelLayoutTag layoutTag)
		{
			int value;
			int size = sizeof (uint);
			int layout = (int) layoutTag;

			unsafe {
				if (AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.BitmapForLayoutTag, sizeof (AudioChannelLayoutTag), &layout, &size, &value) != 0)
					return null;
			}

			return (AudioChannelBit) value;
		}

		/// <param name="inLayoutTag">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static uint GetNumberOfChannels (this AudioChannelLayoutTag inLayoutTag)
		{
			return (uint) inLayoutTag & 0x0000FFFF;
		}

		/// <param name="value">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static bool IsReserved (this AudioChannelLayoutTag value)
		{
			return (uint) value >= 0xF0000000 && (uint) value <= 0xFFFFFFFE;
		}
	}
#endif // !COREBUILD

	/// <summary>Specifies the file or hardware audio channel layout.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	[DebuggerDisplay ("{Name}")]
	public class AudioChannelLayout {
#if !COREBUILD
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public AudioChannelLayout ()
		{
		}

		internal unsafe AudioChannelLayout (IntPtr h)
		{
			AudioTag = (AudioChannelLayoutTag) Marshal.ReadInt32 (h, 0);
			ChannelUsage = (AudioChannelBit) Marshal.ReadInt32 (h, 4);
			Channels = new AudioChannelDescription [Marshal.ReadInt32 (h, 8)];
			int p = 12;
			int size = sizeof (AudioChannelDescription);
			for (int i = 0; i < Channels.Length; i++) {
				Channels [i] = *(AudioChannelDescription*) (unchecked(((byte*) h) + p));
				p += size;
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Advice ("Use the strongly typed 'AudioTag' instead.")]
		public int Tag {
			get {
				return (int) AudioTag;
			}
			set {
				AudioTag = (AudioChannelLayoutTag) value;
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Advice ("Use 'ChannelUsage' instead.")]
		public int Bitmap {
			get {
				return (int) ChannelUsage;
			}
			set {
				ChannelUsage = (AudioChannelBit) value;
			}
		}

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public AudioChannelLayoutTag AudioTag;
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public AudioChannelBit ChannelUsage;
		/// <summary>The description of the various channels.</summary>
		///         <remarks>To be added.</remarks>
		public AudioChannelDescription []? Channels;

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public unsafe string? Name {
			get {
				IntPtr sptr;
				int size = sizeof (IntPtr);
				int ptr_size;
				var ptr = ToBlock (out ptr_size);

				var res = AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.ChannelLayoutName, ptr_size, ptr, &size, &sptr);
				Marshal.FreeHGlobal (ptr);
				if (res != 0)
					return null;

				return new CFString (sptr, true);
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public unsafe string? SimpleName {
			get {
				IntPtr sptr;
				int size = sizeof (IntPtr);
				int ptr_size;
				var ptr = ToBlock (out ptr_size);

				var res = AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.ChannelLayoutSimpleName, ptr_size, ptr, &size, &sptr);
				Marshal.FreeHGlobal (ptr);
				if (res != 0)
					return null;

				return new CFString (sptr, true);
			}
		}

		/// <param name="channelBitmap">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static AudioChannelLayout? FromAudioChannelBitmap (AudioChannelBit channelBitmap)
		{
			return GetChannelLayout (AudioFormatProperty.ChannelLayoutForBitmap, (int) channelBitmap);
		}

		/// <param name="channelLayoutTag">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static AudioChannelLayout? FromAudioChannelLayoutTag (AudioChannelLayoutTag channelLayoutTag)
		{
			return GetChannelLayout (AudioFormatProperty.ChannelLayoutForTag, (int) channelLayoutTag);
		}

		static AudioChannelLayout? GetChannelLayout (AudioFormatProperty property, int value)
		{
			int size;
			unsafe {
				AudioFormatPropertyNative.AudioFormatGetPropertyInfo (property, sizeof (AudioFormatProperty), &value, &size);
			}

			AudioChannelLayout? layout;
			IntPtr ptr = Marshal.AllocHGlobal (size);
			AudioFormatError rv;
			unsafe {
				rv = AudioFormatPropertyNative.AudioFormatGetProperty (property, sizeof (AudioFormatProperty), &value, &size, ptr);
			}

			if (rv == 0)
				layout = new AudioChannelLayout (ptr);
			else
				layout = null;

			Marshal.FreeHGlobal (ptr);
			return layout;
		}

		internal static AudioChannelLayout? FromHandle (IntPtr handle)
		{
			if (handle == IntPtr.Zero)
				return null;

			return new AudioChannelLayout (handle);
		}

		/// <summary>Renders a human-readable version of the object.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public override string ToString ()
		{
			return String.Format ("AudioChannelLayout: Tag={0} Bitmap={1} Channels={2}", AudioTag, ChannelUsage, Channels!.Length);
		}

		// The returned block must be released with FreeHGlobal
		internal unsafe IntPtr ToBlock (out int size)
		{
			if (Channels is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (Channels));

			var desc_size = sizeof (AudioChannelDescription);

			size = 12 + Channels.Length * desc_size;
			IntPtr buffer = Marshal.AllocHGlobal (size);
			Marshal.WriteInt32 (buffer, (int) AudioTag);
			Marshal.WriteInt32 (buffer, 4, (int) ChannelUsage);
			Marshal.WriteInt32 (buffer, 8, Channels.Length);

			AudioChannelDescription* dest = (AudioChannelDescription*) ((byte*) buffer + 12);
			foreach (var desc in Channels) {
				*dest = desc;
				dest++;
			}

			return buffer;
		}

		/// <param name="layout">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static AudioFormatError Validate (AudioChannelLayout layout)
		{
			if (layout is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (layout));

			int ptr_size;
			var ptr = layout.ToBlock (out ptr_size);

			var res = AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.ValidateChannelLayout, ptr_size, ptr, IntPtr.Zero, IntPtr.Zero);
			Marshal.FreeHGlobal (ptr);
			return res;
		}

		/// <param name="inputLayout">To be added.</param>
		///         <param name="outputLayout">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public unsafe static int []? GetChannelMap (AudioChannelLayout inputLayout, AudioChannelLayout outputLayout)
		{
			if (inputLayout is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (inputLayout));
			if (outputLayout is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (outputLayout));

			var channels_count = GetNumberOfChannels (outputLayout);
			if (channels_count is null)
				throw new ArgumentException ("outputLayout");

			int ptr_size;
			var input_ptr = inputLayout.ToBlock (out ptr_size);
			var output_ptr = outputLayout.ToBlock (out ptr_size);
			var array = new IntPtr [] { input_ptr, output_ptr };
			ptr_size = sizeof (IntPtr) * array.Length;

			int [] value;
			AudioFormatError res;

			fixed (IntPtr* ptr = array) {
				value = new int [channels_count.Value];
				var size = sizeof (int) * value.Length;
				fixed (int* value_ptr = value) {
					res = AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.ChannelMap, ptr_size, ptr, &size, value_ptr);
				}
			}

			Marshal.FreeHGlobal (input_ptr);
			Marshal.FreeHGlobal (output_ptr);

			return res == 0 ? value : null;
		}

		/// <param name="inputLayout">To be added.</param>
		///         <param name="outputLayout">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public unsafe static float [,]? GetMatrixMixMap (AudioChannelLayout inputLayout, AudioChannelLayout outputLayout)
		{
			if (inputLayout is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (inputLayout));
			if (outputLayout is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (outputLayout));

			var channels_count_output = GetNumberOfChannels (outputLayout);
			if (channels_count_output is null)
				throw new ArgumentException ("outputLayout");

			var channels_count_input = GetNumberOfChannels (inputLayout);
			if (channels_count_input is null)
				throw new ArgumentException ("inputLayout");

			int ptr_size;
			var input_ptr = inputLayout.ToBlock (out ptr_size);
			var output_ptr = outputLayout.ToBlock (out ptr_size);
			var array = new IntPtr [] { input_ptr, output_ptr };
			ptr_size = sizeof (IntPtr) * array.Length;

			float [,] value;
			AudioFormatError res;

			fixed (IntPtr* ptr = array) {
				value = new float [channels_count_input.Value, channels_count_output.Value];
				var size = sizeof (float) * channels_count_input.Value * channels_count_output.Value;
				fixed (float* value_ptr = &value [0, 0]) {
					res = AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.MatrixMixMap, ptr_size, ptr, &size, value_ptr);
				}
			}

			Marshal.FreeHGlobal (input_ptr);
			Marshal.FreeHGlobal (output_ptr);

			return res == 0 ? value : null;
		}

		/// <param name="layout">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static int? GetNumberOfChannels (AudioChannelLayout layout)
		{
			if (layout is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (layout));

			int ptr_size;
			var ptr = layout.ToBlock (out ptr_size);
			int size = sizeof (int);
			int value;
			AudioFormatError res;
			unsafe {
				res = AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.NumberOfChannelsForLayout, ptr_size, ptr, &size, &value);
			}
			Marshal.FreeHGlobal (ptr);
			return res != 0 ? null : (int?) value;
		}

		/// <param name="layout">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static AudioChannelLayoutTag? GetTagForChannelLayout (AudioChannelLayout layout)
		{
			if (layout is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (layout));

			int ptr_size;
			var ptr = layout.ToBlock (out ptr_size);
			int size = sizeof (AudioChannelLayoutTag);
			int value;

			AudioFormatError res;
			unsafe {
				res = AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.TagForChannelLayout, ptr_size, ptr, &size, &value);
			}
			Marshal.FreeHGlobal (ptr);
			return res != 0 ? null : (AudioChannelLayoutTag?) value;
		}

		/// <param name="count">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public unsafe static AudioChannelLayoutTag []? GetTagsForNumberOfChannels (int count)
		{
			const int type_size = sizeof (uint);
			int size;
			if (AudioFormatPropertyNative.AudioFormatGetPropertyInfo (AudioFormatProperty.TagsForNumberOfChannels, type_size, &count, &size) != 0)
				return null;

			var data = new AudioChannelLayoutTag [size / type_size];
			fixed (AudioChannelLayoutTag* ptr = data) {
				var res = AudioFormatPropertyNative.AudioFormatGetProperty (AudioFormatProperty.TagsForNumberOfChannels, type_size, &count, &size, (int*) ptr);
				if (res != 0)
					return null;

				return data;
			}
		}

		/// <summary>Encodes the AudioChannelLayout as an in-memory NSData structure.</summary>
		///         <returns>
		///         </returns>
		///         <remarks>
		///         </remarks>
		public NSData AsData ()
		{
			int size;

			var p = ToBlock (out size);
			var result = NSData.FromBytes (p, (uint) size);
			Marshal.FreeHGlobal (p);
			return result;
		}
#endif // !COREBUILD
	}

	/// <summary>Flags that describe the state of a <see cref="SmpteTime" /> value.</summary>
	[Flags]
	public enum SmpteTimeFlags : uint { // UInt32
		/// <summary>The time state is unknown.</summary>
		Unknown = 0,
		/// <summary>The full time is valid.</summary>
		TimeValid = 1 << 0,
		/// <summary>Time is running.</summary>
		TimeRunning = 1 << 1,
	}

	/// <summary>Identifiers for MPEG-4 audio object types.</summary>
	public enum MPEG4ObjectID { // long
		/// <summary>AAC Main.</summary>
		AacMain = 1,
		/// <summary>Low Complexity AAC (AAC-LC).</summary>
		AacLc = 2,
		/// <summary>AAC Scalable Sample Rate (SSR).</summary>
		AacSsr = 3,
		/// <summary>AAC Long Term Prediction (LTP).</summary>
		AacLtp = 4,
		/// <summary>Spectral Band Replication (SBR), as used in High Efficiency AAC.</summary>
		AacSbr = 5,
		/// <summary>AAC Scalable.</summary>
		AacScalable = 6,
		/// <summary>Transform-domain Weighted Interleave Vector Quantization (TwinVQ).</summary>
		TwinVq = 7,
		/// <summary>Code-Excited Linear Prediction (CELP) speech coding.</summary>
		Celp = 8,
		/// <summary>Harmonic Vector Excitation Coding (HVXC) for speech.</summary>
		Hvxc = 9,
	}

	/// <summary>SMPTE-based time representation. SMPTE times are used to synchronize a point in the audio stream with some external event.</summary>
	///     <remarks>SMPTE stands for "Society of Motion Picture and Television Engineers"</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	[StructLayout (LayoutKind.Sequential)]
	public struct SmpteTime { // CoreAudio.framework - CoreAudioTypes.h
		/// <summary>A subframe offset to add to the time.</summary>
		///         <remarks>To be added.</remarks>
		public short Subframes;
		/// <summary>The number of subframes in a video frame.</summary>
		///         <remarks>To be added.</remarks>
		public short SubframeDivisor;
		/// <summary>The total number, of 8 required, received messages in the SMPTE time code.</summary>
		///         <remarks>To be added.</remarks>
		public uint Counter;
		/// <summary>The SMPTE time code type.</summary>
		///         <remarks>To be added.</remarks>
		public uint Type;
		/// <summary>Whether the time code is complete or is running.</summary>
		///         <remarks>To be added.</remarks>
		public uint Flags;
		/// <summary>The hours part of the code.</summary>
		///         <remarks>To be added.</remarks>
		public short Hours;
		/// <summary>The minutes part of the code.</summary>
		///         <remarks>To be added.</remarks>
		public short Minutes;
		/// <summary>The seconds part of the code.</summary>
		///         <remarks>To be added.</remarks>
		public short Seconds;
		/// <summary>The frames part of the code.</summary>
		///         <remarks>To be added.</remarks>
		public short Frames;

		/// <summary>Gets a value that tells whether the time code is complete or is running.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public SmpteTimeFlags FlagsStrong {
			get {
				return (SmpteTimeFlags) Flags;
			}
			set {
				Flags = (uint) value;
			}
		}
		/// <summary>Gets or sets the SMPTE time code type</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public SmpteTimeType TypeStrong {
			get {
				return (SmpteTimeType) Type;
			}
			set {
				Type = (uint) value;
			}
		}

		/// <summary>Returns a string representation of the time code.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public override string ToString ()
		{
			return String.Format ("[Subframes={0},Divisor={1},Counter={2},Type={3},Flags={4},Hours={5},Minutes={6},Seconds={7},Frames={8}]",
						  Subframes, SubframeDivisor, Counter, Type, Flags, Hours, Minutes, Seconds, Frames);
		}
	}

	/// <summary>Frame rates and numbering conventions for <see cref="SmpteTime" /> timecode.</summary>
	public enum SmpteTimeType : uint // UInt32 in AudioFileRegionList
	{
		/// <summary>24 frames per second.</summary>
		Type24 = 0,
		/// <summary>25 frames per second.</summary>
		Type25 = 1,
		/// <summary>30-frame drop-frame timecode.</summary>
		Type30Drop = 2,
		/// <summary>30 frames per second with non-drop-frame numbering.</summary>
		Type30 = 3,
		/// <summary>29.97 frames per second with non-drop-frame numbering.</summary>
		Type2997 = 4,
		/// <summary>29.97 frames per second with drop-frame numbering.</summary>
		Type2997Drop = 5,
		/// <summary>60 frames per second with non-drop-frame numbering.</summary>
		Type60 = 6,
		/// <summary>59.94 frames per second with non-drop-frame numbering.</summary>
		Type5994 = 7,
		/// <summary>60-frame drop-frame timecode.</summary>
		Type60Drop = 8,
		/// <summary>59.94 frames per second with drop-frame numbering.</summary>
		Type5994Drop = 9,
		/// <summary>50 frames per second.</summary>
		Type50 = 10,
		/// <summary>Approximately 23.98 frames per second (24,000 divided by 1,001).</summary>
		Type2398 = 11,
	}

	/// <summary>Represents an audio time stamp in various formats.  </summary>
	///     <remarks>The Flags property specifies which fields are valid.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	[StructLayout (LayoutKind.Sequential)]
	public struct AudioTimeStamp {

		/// <summary>Represents the valid elements in an AudioTimeStamp structure.</summary>
		///     <remarks>The values on this enumeration are used to signal which fields of the AudioTimeStamp are valid.</remarks>
		[Flags]
		public enum AtsFlags : uint { // UInt32 in AudioTimeStamp
			/// <summary>No time stamp fields are valid.</summary>
			NothingValid = 0,
			/// <summary>The SampleTime is valid.</summary>
			SampleTimeValid = (1 << 0),
			/// <summary>The HostTime field is valid.</summary>
			HostTimeValid = (1 << 1),
			/// <summary>The RateScalar is valid.</summary>
			RateScalarValid = (1 << 2),
			/// <summary>The WorldClockTime is valid.</summary>
			WordClockTimeValid = (1 << 3),
			/// <summary>The SmpteTime is valid.</summary>
			SmpteTimeValid = (1 << 4),
			/// <summary>The SampleHostTime is valid.</summary>
			SampleHostTimeValid = SampleTimeValid | HostTimeValid,
		}

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public double SampleTime;
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public ulong HostTime;
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public double RateScalar;
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public ulong WordClockTime;
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public SmpteTime SMPTETime;
		/// <summary>Flags used to interpret the data in this AudioTimeStamp.</summary>
		///         <remarks>To be added.</remarks>
		public AtsFlags Flags;
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public uint Reserved;

		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public override string ToString ()
		{
			var sb = new StringBuilder ("{");
			if ((Flags & AtsFlags.SampleTimeValid) != 0)
				sb.Append ("SampleTime=" + SampleTime.ToString ());

			if ((Flags & AtsFlags.HostTimeValid) != 0) {
				if (sb.Length > 0)
					sb.Append (',');
				sb.Append ("HostTime=" + HostTime.ToString ());
			}

			if ((Flags & AtsFlags.RateScalarValid) != 0) {
				if (sb.Length > 0)
					sb.Append (',');

				sb.Append ("RateScalar=" + RateScalar.ToString ());
			}

			if ((Flags & AtsFlags.WordClockTimeValid) != 0) {
				if (sb.Length > 0)
					sb.Append (',');
				sb.Append ("WordClock=" + HostTime.ToString () + ",");
			}

			if ((Flags & AtsFlags.SmpteTimeValid) != 0) {
				if (sb.Length > 0)
					sb.Append (',');
				sb.Append ("SmpteTime=" + SMPTETime.ToString ());
			}
			sb.Append ("}");

			return sb.ToString ();
		}
	}

	/// <summary>Represents a collection of audio samples.</summary>
	///     <remarks>
	///       <para> The samples stored on the audio buffer can either contain
	/// 	monophonic samples, in which case the NumberOfChannels
	/// 	property will be set to one.  If the samples stored are
	/// 	stereo, then the NumberOfChannels will be set to two, and the
	/// 	samples are interleaved in the buffer. </para>
	///     </remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	[StructLayout (LayoutKind.Sequential)]
	public struct AudioBuffer {
		/// <summary>The number of channels in the audio buffer.   One for monophonic, non-interleaved data or two for stereo, interleaved data.</summary>
		///         <remarks>
		///         </remarks>
		public int NumberChannels;
		/// <summary>The size of the buffer pointed to by <see cref="AudioToolbox.AudioBuffer.Data" />.</summary>
		///         <remarks>
		///         </remarks>
		public int DataByteSize;
		/// <summary>Pointer to the raw audio data.</summary>
		///         <remarks>The size of this buffer is described by the <see cref="AudioToolbox.AudioBuffer.DataByteSize" /> property.</remarks>
		public IntPtr Data;

		/// <summary>Debugging method that display information about the AudioBuffer.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public override string ToString ()
		{
			return string.Format ("[channels={0},dataByteSize={1},ptrData=0x{2:x}]", NumberChannels, DataByteSize, Data);
		}
	}

	/// <summary>This struct represents the native <see href="https://developer.apple.com/documentation/coreaudiotypes/audiobufferlist">AudioBufferList</see> struct.</summary>
	/// <remarks>
	///   <para>
	///     Typically it's better to use the <see cref="AudioBuffers" /> class to wrap a pointer to a native AudioBufferList,
	///     but some audio code needs to minimize memory allocations due to being executed in a realtime thread. In that case,
	///     using this struct is better, because it's possible to use it without incurring any memory allocations.
	///   </para>
	///
	///   <para>
	///     Note that this struct should never be created in C#, the only valid way to use it is to cast a pointer (<see cref="IntPtr" />)
	///     to a pointer of this struct:
	///   </para>
	///
	///   <example>
	///     <code lang="csharp lang-csharp"><![CDATA[
	/// public unsafe static void Callback (IntPtr audioBufferListPtr) {
	///     AudioBufferList* audioBufferList = (AudioBufferList* ) audioBufferListPtr;
	///     foreach (ref readonly var buffer in audioBufferList->AsReadOnlySpan ()) {
	///         // Use the buffer for something
	///     }
	/// }
	///   ]]></code>
	///   </example>
	/// </remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	[StructLayout (LayoutKind.Sequential)]
	public unsafe readonly ref struct AudioBufferList {
		readonly uint mNumberOfBuffers;

		/// <summary>Returns the number of audio buffers in this list.</summary>
		public uint Count { get => mNumberOfBuffers; }

		/// <summary>Returns a writable span over the audio buffer descriptors in this list.</summary>
		/// <returns>A span over the list's audio buffer descriptors.</returns>
		/// <exception cref="OverflowException">The buffer count exceeds <see cref="int.MaxValue" />.</exception>
		/// <remarks>
		///   The span does not own or pin the underlying memory. Only call this method on the original list in
		///   unmanaged memory, not a copy of its header, and keep that memory valid for the entire use of the span.
		///   The span covers the descriptors, not the audio data referenced by their <see cref="AudioBuffer.Data" /> fields.
		/// </remarks>
		public Span<AudioBuffer> AsSpan ()
		{
			var count = checked((int) Count);
			return count == 0 ? Span<AudioBuffer>.Empty : new Span<AudioBuffer> (GetBufferPointer (0), count);
		}

		/// <summary>Returns a read-only span over the audio buffer descriptors in this list.</summary>
		/// <returns>A read-only span over the list's audio buffer descriptors.</returns>
		/// <exception cref="OverflowException">The buffer count exceeds <see cref="int.MaxValue" />.</exception>
		/// <remarks>
		///   The span does not own or pin the underlying memory. Only call this method on the original list in
		///   unmanaged memory, not a copy of its header, and keep that memory valid for the entire use of the span.
		///   Read-only access applies to the descriptors, not the audio data referenced by their <see cref="AudioBuffer.Data" /> fields.
		/// </remarks>
		public ReadOnlySpan<AudioBuffer> AsReadOnlySpan () => AsSpan ();

#if !XAMCORE_5_0
		/// <summary>Returns a pointer to the <see cref="AudioBuffer" /> at the specified index. Use <see cref="AsSpan" /> or <see cref="AsReadOnlySpan" /> instead.</summary>
		/// <param name="index">The index of the <see cref="AudioBuffer" /> to retrieve.</param>
		/// <returns>A pointer to the <see cref="AudioBuffer" /> at the specified index.</returns>
		[Obsolete ("Use 'AsSpan' or 'AsReadOnlySpan' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		public AudioBuffer* GetBuffer (int index) => GetBufferPointer (index);
#endif

		AudioBuffer* GetBufferPointer (int index)
		{
			if (index < 0 || index >= Count)
				throw new ArgumentOutOfRangeException (nameof (index));

			//
			// Decodes
			//
			// struct AudioBufferList
			// {
			//    UInt32      mNumberBuffers;
			//    AudioBuffer mBuffers[1]; // this is a variable length array of mNumberBuffers elements
			// }
			//
			fixed (uint* bufferPtr = &mNumberOfBuffers) {
				byte* baddress = (byte*) bufferPtr;

				var ptr = baddress + IntPtr.Size + index * sizeof (AudioBuffer);
#pragma warning disable RBI0043 // This type must point to an unmanaged AudioBufferList, as documented above.
				return (AudioBuffer*) ptr;
#pragma warning restore RBI0043
			}
		}
	}

	// CoreAudioClock.h (inside AudioToolbox)
	// It was a confusion between CA (CoreAudio) and CA (CoreAnimation)
	/// <summary>Struct defining bar beat time, for use with <see cref="AudioToolbox.MusicSequence" /> methods such as <see cref="AudioToolbox.MusicSequence.BarBeatTimeToBeats(AudioToolbox.CABarBeatTime,out System.Double)" />.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	[StructLayout (LayoutKind.Sequential)]
	public struct CABarBeatTime {
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public /* SInt32 */ int Bar;
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public /* UInt16 */ ushort Beat;
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public /* UInt16 */ ushort Subbeat;
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public /* UInt16 */ ushort SubbeatDivisor;
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public /* UInt16 */ ushort Reserved;
	}
}
