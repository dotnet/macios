//
// AudioComponentDescription.cs: AudioComponentDescription wrapper class
//
// Author:
//   AKIHIRO Uehara (u-akihiro@reinforce-lab.com)
//   Miguel de Icaza (miguel@gnome.org)
//
// Copyright 2010 Reinforce Lab.
// Copyright 2010 Novell, Inc
// Copyright 2011, 2012 Xamarin Inc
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

using System.Collections.Generic;
using System.ComponentModel;
using AudioToolbox;

namespace AudioUnit {
	/// <summary>An enumeration whose values represent different types of audio components.</summary>
	public enum AudioComponentType : uint { // OSType in AudioComponentDescription
		/// <summary>An output audio unit. Some of Apple's subtypes for this type are listed in <see cref="AudioTypeOutput" />.</summary>
		Output = 0x61756f75, //'auou',
		/// <summary>A music device (instrument) audio unit, which turns MIDI input into audio output. Some of Apple's subtypes for this type are listed in <see cref="AudioTypeMusicDevice" />.</summary>
		MusicDevice = 0x61756d75, // 'aumu'
		/// <summary>An effect audio unit that also processes MIDI control messages.</summary>
		MusicEffect = 0x61756d66, // 'aumf'
		/// <summary>A format converter audio unit. See <see cref="AudioTypeConverter" /> for its subtypes. MultiSplitter is a <see cref="AudioTypeMixer.MultiSplitter">mixer</see>.</summary>
		FormatConverter = 0x61756663, // 'aufc'
		/// <summary>An effect audio unit, such as a delay or a reverb. Some of Apple's subtypes for this type are listed in <see cref="AudioTypeEffect" />.</summary>
		Effect = 0x61756678, // 'aufx'
		/// <summary>A mixer audio unit, which mixes multiple inputs into one or more outputs. Some of Apple's subtypes for this type are listed in <see cref="AudioTypeMixer" />.</summary>
		Mixer = 0x61756d78, // 'aumx'
		/// <summary>A panner audio unit, which pans a single input to a single output. Some of Apple's subtypes for this type are listed in <see cref="AudioTypePanner" />.</summary>
		Panner = 0x6175706e, // 'aupn'
		/// <summary>An offline effect audio unit, which processes data from a file, or provides processing that can't run in real time, such as normalization.</summary>
		OfflineEffect = 0x61756f6c, // 'auol'
		/// <summary>A generator audio unit, which produces audio output without audio input. Some of Apple's subtypes for this type are listed in <see cref="AudioTypeGenerator" />.</summary>
		Generator = 0x6175676e, // 'augn'
		/// <summary>A MIDI processor audio unit, which processes MIDI input and produces MIDI output, but doesn't produce audio.</summary>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
		MIDIProcessor = 0x61756d69, // 'aumi'
		/// <summary>An offline audio unit that produces synthesized speech.</summary>
		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		SpeechSynthesize = 0x61757370, // ausp

#if !MONOMAC
		/// <summary>An inter-app audio effect, published by an app with <c>AudioOutputUnitPublish</c>.</summary>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("tvos")]
		RemoteEffect = 0x61757278, // 'aurx',
		/// <summary>An inter-app audio generator, published by an app with <c>AudioOutputUnitPublish</c>.</summary>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("tvos")]
		RemoteGenerator = 0x61757267, // 'aurg',
		/// <summary>An inter-app audio instrument, published by an app with <c>AudioOutputUnitPublish</c>.</summary>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("tvos")]
		RemoteInstrument = 0x61757269, // 'auri',
#if !XAMCORE_5_0
		/// <summary>The legacy value for a remote music effect. It does not match the native component type.</summary>
		[Obsolete ("This value is incorrect. Use 'RemoteMusicEffect2' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("tvos")]
		RemoteMusicEffect = 0x6174726d, // 'atrm'
#endif
		/// <summary>An inter-app audio music effect, published by an app with <c>AudioOutputUnitPublish</c>.</summary>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("tvos")]
#if XAMCORE_5_0
		RemoteMusicEffect = 0x6175726d, // 'aurm'
#else
		RemoteMusicEffect2 = 0x6175726d, // 'aurm'
#endif
#endif
	}

	/// <summary>Enumerates the subtypes of output audio units.</summary>
	public enum AudioTypeOutput { // OSType in AudioComponentDescription
		/// <summary>A generic output audio unit, which provides the start and stop API and converts between linear PCM formats.</summary>
		Generic = 0x67656e72, // 'genr'
#if MONOMAC
		/// <summary>An output audio unit that interfaces with any audio device (also known as AUHAL). Bus 0 is used to send output to the device, and bus 1 to receive input from the device.</summary>
		HAL = 0x6168616c, // 'ahal'
		/// <summary>An output audio unit that tracks the default output device selected by the user.</summary>
		Default = 0x64656620, // 'def'
		/// <summary>An output audio unit that tracks the output device the user selected for system sounds, such as alerts.</summary>
		System = 0x73797320, // 'sys'
#endif
		/// <summary>An output audio unit that interfaces with the audio system (also known as Remote I/O). Bus 0 is used to send output, and bus 1 to receive input.</summary>
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("tvos")]
		Remote = 0x72696f63, // 'rioc'
		/// <summary>An input and output audio unit that processes voice: it removes the audio played by the device from the incoming audio. Bus 0 is used for output, and bus 1 for input.</summary>
		VoiceProcessingIO = 0x7670696f, // 'vpio'
	}

	/// <summary>Enumerates the subtypes of music device (instrument) audio units.</summary>
	public enum AudioTypeMusicDevice { // OSType in AudioComponentDescription
#if MONOMAC
		/// <summary>A multitimbral synthesizer that can use DLS or SoundFont sample banks.</summary>
		DlsSynth = 0x646c7320, // 'dls '
#endif
		/// <summary>A monotimbral sampler synthesizer that supports full interactive editing of its state.</summary>
		Sampler = 0x73616d70, // 'samp'

		/// <summary>A multitimbral, General MIDI compatible sampler synthesizer that can load instruments from DLS or SoundFont sample banks.</summary>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
		MidiSynth = 0x6d73796e, // 'msyn'
	}

	/// <summary>Enumerates the subtypes of format converter audio units.</summary>
	public enum AudioTypeConverter { // OSType in AudioComponentDescription
		/// <summary>Indicates a converter that does linear PCM conversions.</summary>
		AU = 0x636f6e76, // 'conv'
		/// <summary>Indicates an audio unit that controls speed.</summary>
		Varispeed = 0x76617269, // 'vari'
		/// <summary>Indicates a cross-thread audio unit with a delay that is controlled by its buffer size.</summary>
		DeferredRenderer = 0x64656672, // 'defr'
		/// <summary>Indicates an audio unit that splits its input to two outputs.</summary>
		Splitter = 0x73706c74, // 'splt'
		/// <summary>Indicates an audio unit that merges two inputs.</summary>
		Merger = 0x6d657267, // 'merg'
		/// <summary>Indicates an audio unit that provides good quality time stretching and pitch shifting, using less CPU than the time-pitch audio unit.</summary>
		NewTimePitch = 0x6e757470, // 'nutp'
		/// <summary>Indicates an audio unit that provides time-domain time stretching.</summary>
		AUiPodTimeOther = 0x6970746f, // 'ipto
		/// <summary>Indicates an audio unit that handles round trip AAC data.</summary>
		RoundTripAAC = 0x72616163, // 'raac'
#if !XAMCORE_5_0
		/// <summary>A legacy alias for <see cref="AudioTypeMixer.MultiSplitter" />.</summary>
		[Obsolete ("Use 'AudioTypeMixer.MultiSplitter' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		MultiSplitter = (int) AudioTypeMixer.MultiSplitter,
#endif
#if MONOMAC
		/// <summary>An audio unit that provides high-quality time stretching and pitch shifting.</summary>
		TimePitch = 0x746d7074, // 'tmpt'
#else
		/// <summary>Indicates an audio unit that provides simple and limited control over playback rate and time.</summary>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("tvos")]
		[UnsupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("tvos13.0", "Use 'AudioTypeConverter.NewTimePitch' instead.")]
		[ObsoletedOSPlatform ("ios13.0", "Use 'AudioTypeConverter.NewTimePitch' instead.")]
		[ObsoletedOSPlatform ("maccatalyst13.1", "Use 'AudioTypeConverter.NewTimePitch' instead.")]
		AUiPodTime = 0x6970746d, // 'iptm'
#endif
	}

	/// <summary>Enumerates the subtypes of effect audio units.</summary>
	public enum AudioTypeEffect { // OSType in AudioComponentDescription
		/// <summary>A peak limiter.</summary>
		PeakLimiter = 0x6c6d7472, // 'lmtr'
		/// <summary>A dynamics compressor and expander.</summary>
		DynamicsProcessor = 0x64636d70, // 'dcmp'
		/// <summary>A filter that passes frequencies below a cutoff frequency.</summary>
		LowPassFilter = 0x6c706173, // 'lpas'
		/// <summary>A filter that passes frequencies above a cutoff frequency.</summary>
		HighPassFilter = 0x68706173, // 'hpas'
		/// <summary>A filter that can be used to implement a treble control.</summary>
		HighShelfFilter = 0x68736866, // 'hshf'
		/// <summary>A filter that can be used to implement a bass control.</summary>
		LowShelfFilter = 0x6c736866, // 'lshf'
		/// <summary>A filter that removes the DC offset from the audio. This audio unit isn't available anymore.</summary>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
		[ObsoletedOSPlatform ("ios7.0")]
		[ObsoletedOSPlatform ("maccatalyst13.1")]
		[ObsoletedOSPlatform ("tvos9.0")]
		[ObsoletedOSPlatform ("macos10.9")]
		DCFilter = 0x6463666c, // 'dcfl'
		/// <summary>A parametric equalizer.</summary>
		ParametricEQ = 0x706d6571, // 'pmeq'
		/// <summary>A delay effect.</summary>
		Delay = 0x64656c79, // 'dely'

		/// <summary>An audio unit that delays its input by a specified number of samples.</summary>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
		SampleDelay = 0x73646c79, // 'sdly'
		/// <summary>A distortion effect.</summary>
		Distortion = 0x64697374, // 'dist'
		/// <summary>A filter that passes frequencies between a low and a high cutoff frequency.</summary>
		BandPassFilter = 0x62706173, // 'bpas'
#if MONOMAC
		/// <summary>A graphic equalizer with 10 or 31 bands.</summary>
		GraphicEQ = 0x67726571, // 'greq'
		/// <summary>A compressor and expander with 4 bands.</summary>
		MultiBandCompressor = 0x6d636d70, // 'mcmp'
		/// <summary>A reverb that can simulate different spaces.</summary>
		MatrixReverb = 0x6d726576, // 'mrev'
#if !XAMCORE_5_0
		/// <summary>The legacy pitch subtype value. Use <see cref="PitchShift" /> for the Apple pitch effect.</summary>
		[Obsolete ("Use 'PitchShift' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		Pitch = 0x70697463, // 'pitc'
#endif
		/// <summary>An audio unit that changes the pitch.</summary>
		PitchShift = 0x746d7074, // 'tmpt'
		/// <summary>A filter that combines five filters (low, three mids and high).</summary>
		AUFilter = 0x66696c74, // 'filt'
		/// <summary>An audio unit that sends audio over the network, or to another app, to a <see cref="AudioTypeGenerator.NetReceive" /> audio unit.</summary>
		NetSend = 0x6e736e64, // 'nsnd'
		/// <summary>An audio unit that plays a short tone in gaps between speech, like the tones a walkie-talkie makes.</summary>
		RogerBeep = 0x726f6772, // 'rogr'
#else
		/// <summary>A simple graphic equalizer with common presets.</summary>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("tvos")]
		[UnsupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("tvos13.0", "Use 'AudioTypeEffect.GraphicEQ' instead.")]
		[ObsoletedOSPlatform ("ios13.0", "Use 'AudioTypeEffect.GraphicEQ' instead.")]
		[UnsupportedOSPlatform ("maccatalyst")]
		AUiPodEQ = 0x69706571, // 'ipeq'
#endif
		/// <summary>A lightweight reverb that can simulate different spaces.</summary>
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("tvos")]
		[UnsupportedOSPlatform ("maccatalyst")]
		Reverb2 = 0x72766232, // 'rvb2'
		/// <summary>A graphic equalizer with a configurable number of bands, and a configurable filter type per band.</summary>
		NBandEq = 0x6e626571, // 'nbeq'
	}

	/// <summary>Enumerates the subtypes of mixer audio units.</summary>
	public enum AudioTypeMixer { // OSType in AudioComponentDescription
		/// <summary>A mixer with any number of input buses, each with any number of channels, and one output bus with any number of channels.</summary>
		MultiChannel = 0x6d636d78, // 'mcmx'
		/// <summary>A mixer with any number of input and output buses, each with any number of channels. The mix is controlled as a matrix of input, cross-point, output and global volumes.</summary>
		Matrix = 0x6d786d78, // 'mxmx'
		/// <summary>A mixer that pans mono inputs in 3D space, and passes stereo inputs directly through to the output. It has a single output bus with 2, 4, 5, 6, 7 or 8 channels, and a built-in reverb.</summary>
		Spacial = 0x3364656d, // Same as Embedded3D
		/// <summary>Indicates a mixer that sends its input to any number of output buses.</summary>
		MultiSplitter = 0x6d73706c, // 'mspl'
#if MONOMAC
		/// <summary>A mixer with mono or stereo inputs and a single stereo output.</summary>
		Stereo = 0x736d7872, // 'smxr'
		/// <summary>A mixer that pans mono inputs in 3D space. Use <see cref="Spacial" /> instead.</summary>
		[UnsupportedOSPlatform ("ios")]
		[UnsupportedOSPlatform ("maccatalyst")]
		[UnsupportedOSPlatform ("tvos")]
		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos10.10", "Use 'Spacial' instead.")]
		ThreeD = 0x33646d78, // '3dmx'
#else
		/// <summary>A mixer that pans mono inputs in 3D space to a stereo output. Use <see cref="Spacial" /> instead.</summary>
		[SupportedOSPlatform ("ios")]
		[UnsupportedOSPlatform ("maccatalyst")]
		[UnsupportedOSPlatform ("tvos")]
		[UnsupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("ios8.0", "Use 'Spacial' instead.")]
		Embedded3D = 0x3364656d, // '3dem'
#endif
	}

	/// <summary>Enumerates the subtypes of panner audio units. These audio units are only available on macOS.</summary>
	public enum AudioTypePanner { // OSType in AudioComponentDescription
#if MONOMAC
		/// <summary>A panner that uses a spherical head model to pan to a stereo output.</summary>
		SphericalHead = 0x73706872, // 'sphr'
		/// <summary>A panner that pans between the two closest adjacent channels in 3D space to a surround output.</summary>
		Vector = 0x76626173, // 'vbas'
		/// <summary>A panner that uses a sound field to pan to a surround output.</summary>
		SoundField = 0x616d6269, // 'ambi'
		/// <summary>A panner that uses a generic head-related transfer function (HRTF) model to pan to a stereo output.</summary>
		rHRTF = 0x68727466, // 'hrtf'
#endif
	}

	/// <summary>Enumerates the subtypes of generator audio units.</summary>
	public enum AudioTypeGenerator { // OSType in AudioComponentDescription
#if MONOMAC
		/// <summary>A generator that receives the audio sent by a <see cref="AudioTypeEffect.NetSend" /> audio unit.</summary>
		NetReceive = 0x6e726376, // 'nrcv'
#endif
		/// <summary>A generator that plays slices of audio scheduled at specific times.</summary>
		ScheduledSoundPlayer = 0x7373706c, // 'sspl'
		/// <summary>A generator that plays an audio file.</summary>
		AudioFilePlayer = 0x6166706c, // 'afpl'
	}

	/// <summary>Enumerates audio component manufacturers.</summary>
	public enum AudioComponentManufacturerType : uint // OSType in AudioComponentDescription
	{
		/// <summary>Audio components provided by Apple.</summary>
		Apple = 0x6170706c, // little endian 0x6c707061 //'appl'
	}

	/// <summary>Enumerates the flags of an audio component, as used in <see cref="AudioComponentDescription.ComponentFlags" />.</summary>
	[Flags]
	[NativeName ("AudioComponentFlags")]
	public enum AudioComponentFlag // UInt32 in AudioComponentDescription
	{
		/// <summary>The component is only found when searching for it specifically, with a non-zero type, subtype and manufacturer. This can be useful when registering a component privately.</summary>
		Unsearchable = 1,
		/// <summary>The component is safe to open in a sandboxed process.</summary>
		SandboxSafe = 2,
		/// <summary>The component implements a version 3 audio unit. The system sets this flag automatically.</summary>
		IsV3AudioUnit = 4,
		/// <summary>The component must be instantiated asynchronously, for example a version 3 audio unit with a view. The system sets this flag automatically.</summary>
		RequiresAsyncInstantiation = 8,
		/// <summary>The component can be loaded into the current process. The system sets this flag automatically.</summary>
		CanLoadInProcess = 0x10,
	}

	/// <include file="../../docs/api/AudioUnit/AudioComponentDescription.xml" path="/Documentation/Docs[@DocId='T:AudioUnit.AudioComponentDescription']/*" />
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	[StructLayout (LayoutKind.Sequential)]
	public struct AudioComponentDescription {
		/// <summary>Describes the component type, some of the component types have subtypes, in those cases, you should also set the <see cref="AudioComponentDescription.ComponentSubType" /> property.</summary>
		///         <remarks>
		///           <para />
		///         </remarks>
		public AudioComponentType ComponentType;

#if !COREBUILD
		/// <include file="../../docs/api/AudioUnit/AudioComponentDescription.xml" path="/Documentation/Docs[@DocId='F:AudioUnit.AudioComponentDescription.ComponentSubType']/*" />
		public AudioUnitSubType ComponentSubType;
#else
		public int ComponentSubType;
#endif

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public AudioComponentManufacturerType ComponentManufacturer;

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public AudioComponentFlag ComponentFlags;
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public int ComponentFlagsMask;

		internal AudioComponentDescription (AudioComponentType type, int subType)
		{
			ComponentType = type;
#if !COREBUILD
			ComponentSubType = (AudioUnitSubType) subType;
#else
			ComponentSubType = subType;
#endif
			ComponentManufacturer = AudioComponentManufacturerType.Apple;
			ComponentFlags = (AudioComponentFlag) 0;
			ComponentFlagsMask = 0;
		}

		/// <param name="type">To be added.</param>
		///         <param name="subType">To be added.</param>
		///         <summary>Initializes an <see cref="AudioComponentDescription" /> with the given type and given subtype.   This method is here for cases where you might want to create a component description that is not covered by the built-in enumerations for component subtypes.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static AudioComponentDescription CreateGeneric (AudioComponentType type, int subType)
		{
			return new AudioComponentDescription (type, subType);
		}

		/// <param name="outputType">To be added.</param>
		///         <summary>Creates an output component description.</summary>
		///         <returns>An initialized AudioComponentDescription with the <see cref="AudioComponentDescription.ComponentType" /> set to <see cref="AudioComponentType.Output" /> and the specified output type.</returns>
		///         <remarks>To be added.</remarks>
		public static AudioComponentDescription CreateOutput (AudioTypeOutput outputType)
		{
			return new AudioComponentDescription (AudioComponentType.Output, (int) outputType);
		}

		/// <param name="musicDevice">To be added.</param>
		///         <summary>Creates a music effect component description.</summary>
		///         <returns>An initialized AudioComponentDescription with the <see cref="AudioComponentDescription.ComponentType" /> set to <see cref="AudioComponentType.MusicDevice" /> and the specified device.</returns>
		///         <remarks>To be added.</remarks>
		public static AudioComponentDescription CreateMusicDevice (AudioTypeMusicDevice musicDevice)
		{
			return new AudioComponentDescription (AudioComponentType.MusicDevice, (int) musicDevice);
		}

		/// <summary>Creates a component description for the specified converter subtype.</summary>
		/// <param name="converter">The subtype of the audio component.</param>
		/// <returns>A format converter description, or a mixer description for the legacy MultiSplitter converter subtype.</returns>
		/// <remarks>Use <see cref="CreateMixer" /> with <see cref="AudioTypeMixer.MultiSplitter" /> to create a MultiSplitter description.</remarks>
		public static AudioComponentDescription CreateConverter (AudioTypeConverter converter)
		{
#if !XAMCORE_5_0
			if (converter == (AudioTypeConverter) AudioTypeMixer.MultiSplitter)
				return CreateMixer (AudioTypeMixer.MultiSplitter);
#endif

			return new AudioComponentDescription (AudioComponentType.FormatConverter, (int) converter);
		}

		/// <param name="effect">To be added.</param>
		///         <summary>Creates an audio effect component description.</summary>
		///         <returns>An initialized AudioComponentDescription with the <see cref="AudioComponentDescription.ComponentType" /> set to <see cref="AudioComponentType.Effect" /> and the specified effect.</returns>
		///         <remarks>To be added.</remarks>
		public static AudioComponentDescription CreateEffect (AudioTypeEffect effect)
		{
			return new AudioComponentDescription (AudioComponentType.Effect, (int) effect);
		}

		/// <param name="mixer">To be added.</param>
		///         <summary>Creates an audio mixer component description.</summary>
		///         <returns>An initialized AudioComponentDescription with the <see cref="AudioComponentDescription.ComponentType" /> set to <see cref="AudioComponentType.Mixer" /> and the specified mixer.</returns>
		///         <remarks>To be added.</remarks>
		public static AudioComponentDescription CreateMixer (AudioTypeMixer mixer)
		{
			return new AudioComponentDescription (AudioComponentType.Mixer, (int) mixer);
		}

		/// <param name="panner">To be added.</param>
		///         <summary>Creates a panner component description.</summary>
		///         <returns>An initialized AudioComponentDescription with the <see cref="AudioComponentDescription.ComponentType" /> set to <see cref="AudioComponentType.Panner" /> and the specified panner.</returns>
		///         <remarks>To be added.</remarks>
		public static AudioComponentDescription CreatePanner (AudioTypePanner panner)
		{
			return new AudioComponentDescription (AudioComponentType.Panner, (int) panner);
		}

		/// <param name="generator">To be added.</param>
		///         <summary>Creates an audio generator component description.</summary>
		///         <returns>An initialized AudioComponentDescription with the <see cref="AudioComponentDescription.ComponentType" /> set to <see cref="AudioComponentType.Generator" /> and the specified generator.</returns>
		///         <remarks>To be added.</remarks>
		public static AudioComponentDescription CreateGenerator (AudioTypeGenerator generator)
		{
			return new AudioComponentDescription (AudioComponentType.Generator, (int) generator);
		}

		/// <summary>Returns a debugging message showing the component type and subtype for this description.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public override string ToString ()
		{
			const string fmt = "[componentType={0}, subType={1}]";

			switch (ComponentType) {
			case AudioComponentType.Output:
				return String.Format (fmt, ComponentType, (AudioTypeOutput) ComponentSubType);
			case AudioComponentType.MusicDevice:
				return String.Format (fmt, ComponentType, (AudioTypeMusicDevice) ComponentSubType);
			case AudioComponentType.FormatConverter:
				return String.Format (fmt, ComponentType, (AudioTypeConverter) ComponentSubType);
			case AudioComponentType.Effect:
				return String.Format (fmt, ComponentType, (AudioTypeEffect) ComponentSubType);
			case AudioComponentType.Mixer:
				return String.Format (fmt, ComponentType, (AudioTypeMixer) ComponentSubType);
			case AudioComponentType.Panner:
				return String.Format (fmt, ComponentType, (AudioTypePanner) ComponentSubType);
			case AudioComponentType.Generator:
				return String.Format (fmt, ComponentType, (AudioTypeGenerator) ComponentSubType);
			default:
				return String.Format (fmt, ComponentType, ComponentSubType);
			}
		}
	}
}
