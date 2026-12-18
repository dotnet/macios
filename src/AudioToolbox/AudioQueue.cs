// 
// AudioQueue.cs:
//
// Authors:
//    Miguel de Icaza (miguel@xamarin.com)
//    Marek Safar (marek.safar@gmail.com)
//     
// Copyright 2009 Novell, Inc
// Copyright 2011-2013 Xamarin Inc.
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

using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using CoreFoundation;

using AudioQueueParameterValue = System.Single;
using AudioQueueRef = System.IntPtr;
using AudioQueueTimelineRef = System.IntPtr;

namespace AudioToolbox {

	/// <summary>An enumeration whose values specify the status of an audio queue.</summary>
	public enum AudioQueueStatus { // Implictly cast to OSType 
		/// <summary>The operation succeeded.</summary>
		Ok = 0,
		/// <summary>The buffer does not belong to this queue.</summary>
		InvalidBuffer = -66687,
		/// <summary>The buffer contains no audio data.</summary>
		BufferEmpty = -66686,
		/// <summary>The operation cannot proceed because the queue is being disposed of asynchronously.</summary>
		DisposalPending = -66685,
		/// <summary>The property identifier is invalid.</summary>
		InvalidProperty = -66684,
		/// <summary>The size of the property data is invalid.</summary>
		InvalidPropertySize = -66683,
		/// <summary>The parameter identifier is invalid.</summary>
		InvalidParameter = -66682,
		/// <summary>The queue could not start.</summary>
		CannotStart = -66681,
		/// <summary>The queue's audio device is missing or incorrectly configured.</summary>
		InvalidDevice = -66680,
		/// <summary>The buffer cannot be freed while it is enqueued.</summary>
		BufferInQueue = -66679,
		/// <summary>The queue is running when the operation requires it to be stopped, or vice versa.</summary>
		InvalidRunState = -66678,
		/// <summary>An input-only operation was attempted on an output queue, or vice versa.</summary>
		InvalidQueueType = -66677,
		/// <summary>The caller does not have permission to perform the operation.</summary>
		Permissions = -66676,
		/// <summary>The property value is invalid.</summary>
		InvalidPropertyValue = -66675,
		/// <summary>The queue's converter could not process the requested number of frames during priming.</summary>
		PrimeTimedOut = -66674,
		/// <summary>The required codec was not found.</summary>
		CodecNotFound = -66673,
		/// <summary>Access to the required codec is not permitted.</summary>
		InvalidCodecAccess = -66672,
		/// <summary>The audio server exited, invalidating the queue.</summary>
		QueueInvalidated = -66671,
		/// <summary>The queue already has a processing tap. Only one tap is allowed per queue.</summary>
		TooManyTaps = -66670,
		/// <summary>Source audio was requested outside the processing tap callback.</summary>
		InvalidTapContext = -66669,
		/// <summary>Recorded audio was lost because no buffer was enqueued to receive it.</summary>
		RecordUnderrun = -66668,
		/// <summary>Queue time was requested from a processing tap that is not on an output queue.</summary>
		InvalidTapType = -66667,
		/// <summary>A buffer was enqueued while the queue was being reset, stopped, or disposed of.</summary>
		EnqueueDuringReset = -66632,
		/// <summary>The queue is in offline mode when the operation requires it to be online, or vice versa.</summary>
		InvalidOfflineMode = -66626,
		/// <summary>An input buffer was enqueued again before the queue returned it.</summary>
		BufferEnqueuedTwice = -66666,
		/// <summary>The queue could not start because reconfiguration was in progress. Retry after a short delay.</summary>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("tvos")]
		CannotStartYet = -66665,

		// There is countless of not well documented error codes returned
		/// <summary>The audio queue has stopped.</summary>
		QueueStopped = 0x73746f70,  // 'stop'
		/// <summary>The audio data format is not supported.</summary>
		DataFormatError = 0x666d743f,   // 'fmt?'
		/// <summary>The property is not supported.</summary>
		UnsupportedProperty = 0x70726F70,  // 'prop'

		// From kAudio_
		/// <summary>An argument to the operation is invalid.</summary>
		GeneralParamError = -50,
	}

	/// <summary>An exception thrown by the AudioQueue class if there is a problem with the configuration parameters.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class AudioQueueException : Exception {
		static string Lookup (int k)
		{
			var status = (AudioQueueStatus) k;
			switch (status) {
			case AudioQueueStatus.InvalidBuffer:
				return "The specified audio queue buffer does not belong to this audio queue";

			case AudioQueueStatus.BufferEmpty:
				return "The audio buffer is empty (AudioDataByteSize is zero)";

			case AudioQueueStatus.DisposalPending:
				return "This audio queue is being asynchronously disposed";

			case AudioQueueStatus.InvalidProperty:
				return "Invalid property specified";

			case AudioQueueStatus.InvalidPropertySize:
				return "Invalid property size";

			case AudioQueueStatus.InvalidParameter:
				return "The specified parameter is invalid";

			case AudioQueueStatus.CannotStart:
				return "The queue has encountered a problem and can not start";

			case AudioQueueStatus.InvalidDevice:
				return "The specified hardware device can not be located";

			case AudioQueueStatus.BufferInQueue:
				return "The specified buffer can not be disposed while it is on an active queue";

			case AudioQueueStatus.InvalidRunState:
				return "The operation can not be performed in the current queue state (running or stopped)";

			case AudioQueueStatus.InvalidQueueType:
				return "Invalid queue type (input operation attempted on output or output operation on input";

			case AudioQueueStatus.Permissions:
				return "No permissions to access that function";

			case AudioQueueStatus.InvalidPropertyValue:
				return "The property value is invalid";

			case AudioQueueStatus.PrimeTimedOut:
				return "Timeout during Prime operation";

			case AudioQueueStatus.CodecNotFound:
				return "The requested codec was not found";

			case AudioQueueStatus.InvalidCodecAccess:
				return "The codec could not be accessed";

			case AudioQueueStatus.QueueInvalidated:
				return "The audio server has terminated, the queue has been invalidated";

			case AudioQueueStatus.RecordUnderrun:
				return "Recording lost data because enqueued buffer was not available";

			case AudioQueueStatus.EnqueueDuringReset:
				return "You tried to enqueue a buffer during a Reset, Stop or Dispose methods";

			case AudioQueueStatus.InvalidOfflineMode:
				return "Offline mode is either required or not required for the operation";

			case AudioQueueStatus.GeneralParamError:
				return "Error in user parameter list";

			default:
				return String.Format ("Error code: {0}", status.ToString ());
			}
		}

		internal AudioQueueException (AudioQueueStatus k) : base (Lookup ((int) k))
		{
			ErrorCode = k;
		}

		internal AudioQueueException (int k) : base (Lookup (k))
		{
			ErrorCode = (AudioQueueStatus) k;
		}

		/// <summary>The underlying AudioToolbox error code.</summary>
		///         <value>
		///         </value>
		///         <remarks>
		///         </remarks>
		public AudioQueueStatus ErrorCode { get; private set; }
	}

	/// <summary>An enumeration whose values specify properties of audio queues.</summary>
	public enum AudioQueueProperty : uint // UInt32 AudioQueuePropertyID
	{
		/// <summary>Whether the queue is running.</summary>
		IsRunning = 0x6171726e,
		/// <summary>The sample rate of the queue's audio device, in hertz.</summary>
		DeviceSampleRate = 0x61717372,          // 'aqsr'
		/// <summary>The number of channels on the queue's audio device.</summary>
		DeviceNumberChannels = 0x61716463,
		/// <summary>The unique identifier of the queue's audio device.</summary>
		CurrentDevice = 0x61716364,
		/// <summary>The format-specific configuration data required by some codecs.</summary>
		MagicCookie = 0x61716d63,
		/// <summary>The maximum size of an output packet, in bytes.</summary>
		MaximumOutputPacketSize = 0x786f7073,   // 'xops'
		/// <summary>The description of the queue's audio stream format.</summary>
		StreamDescription = 0x61716674,         // 'aqft'
		/// <summary>The layout and ordering of the queue's audio channels.</summary>
		ChannelLayout = 0x6171636c,             // 'aqcl'
		/// <summary>Whether audio level metering is enabled.</summary>
		EnableLevelMetering = 0x61716d65,
		/// <summary>The current audio levels for each channel, on a scale from 0 to 1.</summary>
		CurrentLevelMeter = 0x61716d76,
		/// <summary>The current audio levels for each channel, in decibels.</summary>
		CurrentLevelMeterDB = 0x61716d64,
		/// <summary>The size of the output queue's decode buffer, in frames.</summary>
		DecodeBufferSizeFrames = 0x64636266,
		/// <summary>The most recent error from the queue's encoder or decoder, if any.</summary>
		ConverterError = 0x71637665,            // 'qcve'
		/// <summary>Whether a time and pitch processor is in the queue's signal chain. Set this only while the queue is stopped.</summary>
		EnableTimePitch = 0x715f7470,   // 'q_tp'
		/// <summary>The algorithm used by the queue's time and pitch processor. Change it only while the queue is stopped.</summary>
		TimePitchAlgorithm = 0x71747061,    // 'qtpa'
		/// <summary>Whether the time and pitch processor is bypassed.</summary>
		TimePitchBypass = 0x71747062,   // 'qtpb'
#if !MONOMAC
		/// <summary>How the queue chooses between hardware and software codecs.</summary>
		HardwareCodecPolicy = 0x61716370,   // 'aqcp'
		/// <summary>The device channel assignment for each channel in the queue's format.</summary>
		ChannelAssignments = 0x61716361,    // 'aqca'
#endif
	}

	/// <summary>An enumeration whose values specify the Time Pitch algorithm. Used with <see cref="AudioToolbox.AudioQueueProperty.TimePitchAlgorithm" />.</summary>
	public enum AudioQueueTimePitchAlgorithm : uint {
		/// <summary>Use the highest-quality algorithm, suitable for music. This is the most computationally expensive option and the default on macOS.</summary>
		Spectral = 0x73706563,                  // spec
		/// <summary>Use a less computationally expensive algorithm suitable for voice.</summary>
		TimeDomain = 0x7469646f,                // tido
#if !MONOMAC
		/// <summary>Use a low-cost, zero-latency algorithm suitable for brief fast-forward or rewind effects or low-quality voice. This is the default on iOS.</summary>
		LowQualityZeroLatency = 0x6c717a6c,     // lqzl
#endif
		/// <summary>Use a high-quality algorithm that changes pitch along with playback speed.</summary>
		Varispeed = 0x76737064,                 // vspd
	}

#if !(XAMCORE_5_0 && __MACOS__)
	/// <summary>Specifies how an audio queue chooses between hardware and software codecs.</summary>
	/// <remarks>This policy is legacy. Audio queues no longer support hardware codecs.</remarks>
#if XAMCORE_5_0
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("tvos")]
	[SupportedOSPlatform ("maccatalyst")]
	[UnsupportedOSPlatform ("macos")]
#endif // XAMCORE_5_0
	public enum AudioQueueHardwareCodecPolicy { // A AudioQueuePropertyID (UInt32)
		/// <summary>When both implementations are available, use hardware if the audio session permits it, or software otherwise. When only one is available, use it.</summary>
		Default = 0,
		/// <summary>Use a software codec only.</summary>
		UseSoftwareOnly = 1,
		/// <summary>Use a hardware codec only, if available and permitted by the audio session.</summary>
		UseHardwareOnly = 2,
		/// <summary>Use software if available; otherwise use hardware if available and permitted by the audio session.</summary>
		PreferSoftware = 3,
		/// <summary>Use hardware if available and permitted by the audio session; otherwise use software if available.</summary>
		PreferHardware = 4,
	}
#endif // !(XAMCORE_5_0 && __MACOS__)

	/// <summary>An enumeration whose values specify various parameters of an audio queue.</summary>
	public enum AudioQueueParameter : uint // UInt32 AudioQueueParameterID
	{
		/// <summary>The linear volume gain, from 0 (silent) to 1 (unchanged).</summary>
		Volume = 1,
		/// <summary>The playback rate, from 0.5 to 2.0, where 1.0 is normal speed. Requires the time and pitch processor.</summary>
		PlayRate = 2,
		/// <summary>The pitch shift, from -2400 to 2400 cents. Requires the spectral time and pitch algorithm.</summary>
		Pitch = 3,
		/// <summary>The time in seconds over which subsequent volume changes take effect.</summary>
		VolumeRampTime = 4,
		/// <summary>The mono pan position or stereo balance, from -1 (left) to 1 (right), with 0 centered. Has no effect on sources with more than two channels.</summary>
		Pan = 13,
	}

	/// <summary>An enumeration whose values specify properties of an audio queue device (number of channels and sample rate).</summary>
	public enum AudioQueueDeviceProperty { // UInt32 AudioQueueParameterID
		/// <summary>The sample rate of the audio device, in hertz.</summary>
		SampleRate = 0x61717372,
		/// <summary>The number of channels on the audio device.</summary>
		NumberChannels = 0x61716463,
	}

	/// <summary>Flags used when an AudioQueue tap is created, and used by the tap processor callback.</summary>
	///     <remarks>
	///       <para>
	/// 	The PostEffects, PreEffects, Siphon values are used both when
	/// 	creating a audio queue tap (using <see cref="AudioToolbox.AudioQueue.CreateProcessingTap(AudioToolbox.AudioQueueProcessingTapDelegate,AudioToolbox.AudioQueueProcessingTapFlags,out AudioToolbox.AudioQueueStatus)" />)
	/// 	and are provided to the tap callback (of type <see cref="AudioToolbox.AudioQueueProcessingTapDelegate" />).
	///
	///       </para>
	///       <para>
	/// 	The StartOfStream and EndOfStream are returned by <see cref="AudioToolbox.AudioQueueProcessingTap" />'s
	/// 	GetSourceAudio method.
	///
	///       </para>
	///     </remarks>
	[Flags]
	public enum AudioQueueProcessingTapFlags : uint // UInt32 in AudioQueueProcessingTapNew
	{
		/// <summary>The tap is executed before any effects have run.</summary>
		PreEffects = (1 << 0),
		/// <summary>The tap is executed after any effects have run.</summary>
		PostEffects = (1 << 1),
		/// <summary>The tap is a siphon tap, it can only examine the AudioBuffers provided to the callback, but should not modify its contents.</summary>
		Siphon = (1 << 2),

		/// <summary>Indicates the start of audio and is returned by GetSourceAudio.  As a flag passed to a tap processor, this indicates a discontinuity in the audio.   Either because it is starting, or because there is a playback gap.  For the tap processor this means  that the data being requested should correspond to the first frame in the audio source.   This should reset any internal state in the tap processor that might have been saved from previous invocations to the tap handler.</summary>
		StartOfStream = (1 << 8),
		/// <summary>Indicates the end of the audio stream, it happens when the queue is being stopped asynchronosuly and is returned by a call to GetSourceAudio.  You must propagate this value to the caller.</summary>
		EndOfStream = (1 << 9),
	}

	/// <summary>Represents an audio queue buffer.</summary>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	[StructLayout (LayoutKind.Sequential)]
	public struct AudioQueueBuffer {
		/// <summary>The size, in bytes, of the audio data for this buffer (<see cref="AudioData" />).</summary>
		public uint AudioDataBytesCapacity;

		/// <summary>Pointer to the audio data.</summary>
		public IntPtr AudioData;

		/// <summary>The number of valid bytes in the audio data (<see cref="AudioData" />).</summary>
		public uint AudioDataByteSize;

		/// <summary>A custom value, not used by the system.</summary>
		public IntPtr UserData;

		/// <summary>The capacity, in number of elements, of the array of packet descriptions.</summary>
		public uint PacketDescriptionCapacity;

		/// <summary>A C-style array of packet descriptions.</summary>
		public IntPtr IntPtrPacketDescriptions;

		/// <summary>The number of valid elements in the array of packet descriptions.</summary>
		public int PacketDescriptionCount;

		/// <summary>An array of valid packet descriptions.</summary>
		public AudioStreamPacketDescription []? PacketDescriptions {
			get {
				return AudioFile.PacketDescriptionFrom (PacketDescriptionCount, IntPtrPacketDescriptions);
			}
			set {
				if (value is null)
					ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (value));

				if (value.Length > PacketDescriptionCapacity)
					throw new ArgumentOutOfRangeException ("Too many elements for this audio queue buffer.", nameof (value));

				unsafe {
					fixed (AudioStreamPacketDescription* aspd = value)
						NativeMemory.Copy ((void*) aspd, (void*) IntPtrPacketDescriptions, (nuint) (sizeof (AudioStreamPacketDescription) * value.Length));
					PacketDescriptionCount = value.Length;
				}
			}
		}

		/// <summary>Copies the specified buffer's <see cref="AudioData" /> buffer.</summary>
		/// <param name="source">Pointer to the data to copy.</param>
		/// <param name="size">Number of bytes to copy.</param>
		public unsafe void CopyToAudioData (IntPtr source, int size)
		{
			CopyToAudioData (new ReadOnlySpan<byte> ((void*) source, size));
		}

		/// <summary>Copies the specified buffer's <see cref="AudioData" /> buffer.</summary>
		/// <param name="source">The data to copy.</param>
		public void CopyToAudioData (ReadOnlySpan<byte> source)
		{
			source.CopyTo (AsSpan ());
			AudioDataByteSize = (uint) source.Length;
		}

		/// <summary>Creates a new span over the valid audio data for this buffer (<see cref="AudioData" />, <see cref="AudioDataByteSize" />).</summary>
		public unsafe Span<byte> AsSpanOfValidData ()
		{
			return new Span<byte> ((void*) AudioData, (int) AudioDataByteSize);
		}

		/// <summary>Creates a new span over the entire audio data buffer (<see cref="AudioData" />, <see cref="AudioDataBytesCapacity" />).</summary>
		public unsafe Span<byte> AsSpan ()
		{
			return new Span<byte> ((void*) AudioData, (int) AudioDataBytesCapacity);
		}
	}

	/// <summary>A class that encapsulates values used as <c>parameterEvents</c> in calls to the <see cref="AudioToolbox.InputAudioQueue.EnqueueBuffer(AudioToolbox.AudioQueueBuffer*)" /> method. </summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	[StructLayout (LayoutKind.Explicit)]
	public struct AudioQueueParameterEvent {
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		[FieldOffset (0)]
		[Advice ("Use Parameter.")]
		public uint ID;

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		[FieldOffset (0)]
		public AudioQueueParameter Parameter;

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		[FieldOffset (4)]
		public float Value;

		/// <param name="parameter">To be added.</param>
		///         <param name="value">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public AudioQueueParameterEvent (AudioQueueParameter parameter, float value)
		{
			this.ID = (uint) parameter;
			this.Parameter = parameter;
			this.Value = value;
		}
	}

	/// <summary>Represents the level meter information on an audio channel.</summary>
	///     <remarks>
	///     </remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	[StructLayout (LayoutKind.Sequential)]
	public struct AudioQueueLevelMeterState {
		/// <summary>The audio channel average root mean square power.</summary>
		///         <remarks>
		///         </remarks>
		public float AveragePower;
		/// <summary>The audio channel peak root mean square power.</summary>
		///         <remarks>
		///         </remarks>
		public float PeakPower;
	}

#if !(XAMCORE_5_0 && __MACOS__)
#if !__MACOS__
	/// <summary>Channel assignments used as a parameter to the <see cref="AudioToolbox.AudioQueue.SetChannelAssignments(AudioToolbox.AudioQueueChannelAssignment[])" /> method.</summary>
#endif
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
#if XAMCORE_5_0
	[UnsupportedOSPlatform ("macos")]
#else
	[SupportedOSPlatform ("macos")]
#endif
	[SupportedOSPlatform ("tvos")]
	[StructLayout (LayoutKind.Sequential)]
	public struct AudioQueueChannelAssignment {
		IntPtr deviceUID; // CFString
		uint channelNumber;

		/// <param name="deviceUID">To be added.</param>
		///         <param name="channelNumber">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public AudioQueueChannelAssignment (CFString deviceUID, uint channelNumber)
		{
			this.deviceUID = deviceUID.Handle;
			this.channelNumber = channelNumber;
			GC.KeepAlive (deviceUID);
		}
	}
#endif // !(XAMCORE_5_0 && __MACOS__)

	delegate void AudioQueuePropertyListener (IntPtr userData, IntPtr AQ, AudioQueueProperty id);

	/// <summary>Provides data for the <see cref="AudioToolbox.OutputAudioQueue.BufferCompleted" /> event.</summary>
	///     <remarks>
	///     </remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class BufferCompletedEventArgs : EventArgs {
		/// <param name="audioQueueBuffer">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public BufferCompletedEventArgs (IntPtr audioQueueBuffer)
		{
			IntPtrBuffer = audioQueueBuffer;
		}

		/// <param name="audioQueueBuffer">To be added.</param>
		///         <summary>Initializes a new instance of the BufferCompletedEventArgs class.</summary>
		///         <remarks>
		///         </remarks>
		public unsafe BufferCompletedEventArgs (AudioQueueBuffer* audioQueueBuffer)
		{
			IntPtrBuffer = (IntPtr) audioQueueBuffer;
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public IntPtr IntPtrBuffer { get; private set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public unsafe AudioQueueBuffer* UnsafeBuffer {
			get { return (AudioQueueBuffer*) IntPtrBuffer; }
			set { IntPtrBuffer = (IntPtr) value; }
		}
	}

	/// <summary>Provides data for the <see cref="AudioToolbox.InputAudioQueue.InputCompleted" /> event.</summary>
	///     <remarks>
	///     </remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class InputCompletedEventArgs : EventArgs {
		/// <param name="audioQueueBuffer">To be added.</param>
		///         <param name="timeStamp">To be added.</param>
		///         <param name="pdec">To be added.</param>
		///         <summary>Initializes a new instance of the InputCompletedEventArgs class.</summary>
		///         <remarks>
		///         </remarks>
		public unsafe InputCompletedEventArgs (IntPtr audioQueueBuffer, AudioTimeStamp timeStamp, AudioStreamPacketDescription []? pdec)
		{
			IntPtrBuffer = audioQueueBuffer;
			TimeStamp = timeStamp;
			PacketDescriptions = pdec;
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public IntPtr IntPtrBuffer { get; private set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public unsafe AudioQueueBuffer* UnsafeBuffer {
			get { return (AudioQueueBuffer*) IntPtrBuffer; }
			set { IntPtrBuffer = (IntPtr) value; }
		}
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public unsafe AudioQueueBuffer Buffer {
			get { return *(AudioQueueBuffer*) IntPtrBuffer; }
		}
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public AudioTimeStamp TimeStamp { get; private set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public AudioStreamPacketDescription []? PacketDescriptions { get; private set; }
	}

	/// <include file="../../docs/api/AudioToolbox/AudioQueue.xml" path="/Documentation/Docs[@DocId='T:AudioToolbox.AudioQueue']/*" />
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public abstract class AudioQueue : IDisposable {
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		internal protected IntPtr handle;
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		internal protected GCHandle gch;

		/// <summary>Handle (pointer) to the unmanaged object representation.</summary>
		///         <value>A pointer</value>
		///         <remarks>This IntPtr is a handle to the underlying unmanaged representation for this object.</remarks>
		public IntPtr Handle { get { return handle; } }

		internal AudioQueue ()
		{
		}

		~AudioQueue ()
		{
			Dispose (false, true);
		}

		/// <summary>Releases the resources used by the AudioQueue object.</summary>
		///         <remarks>
		///           <para>The Dispose method releases the resources used by the AudioQueue class.</para>
		///           <para>Calling the Dispose method when the application is finished using the AudioQueue ensures that all external resources used by this managed object are released as soon as possible.  Once developers have invoked the Dispose method, the object is no longer useful and developers should no longer make any calls to it.  For more information on releasing resources see ``Cleaning up Unmananaged Resources'' at https://msdn.microsoft.com/en-us/library/498928w2.aspx</para>
		///         </remarks>
		public void Dispose ()
		{
			Dispose (true, true);
			GC.SuppressFinalize (this);
		}

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public void QueueDispose ()
		{
			Dispose (true, false);
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		extern static OSStatus AudioQueueDispose (IntPtr AQ, byte immediate);

		/// <include file="../../docs/api/AudioToolbox/AudioQueue.xml" path="/Documentation/Docs[@DocId='M:AudioToolbox.AudioQueue.Dispose(System.Boolean)']/*" />
		protected virtual void Dispose (bool disposing)
		{
			Dispose (disposing, true);
		}

		void Dispose (bool disposing, bool immediate)
		{
			if (handle != IntPtr.Zero) {
				if (disposing) {
					if (listeners is not null) {
						foreach (AudioQueueProperty prop in listeners.Keys) {
							unsafe {
								AudioQueueRemovePropertyListener (handle, prop, &property_changed, GCHandle.ToIntPtr (gch));
							}
						}
					}
				}

				AudioQueueDispose (handle, immediate ? (byte) 1 : (byte) 0);
				handle = IntPtr.Zero;
			}

			if (gch.IsAllocated)
				gch.Free ();
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static AudioQueueStatus AudioQueueStart (IntPtr AQ, AudioTimeStamp* startTime);

		[DllImport (Constants.AudioToolboxLibrary)]
		extern static AudioQueueStatus AudioQueueStart (IntPtr AQ, IntPtr startTime);

		/// <summary>Starts the audio queue at the specified time.</summary>
		/// <param name="startTime">The requested start time, with its flags indicating which time values are valid.</param>
		/// <returns><see cref="AudioQueueStatus.Ok" /> on success, or an error code.</returns>
		public AudioQueueStatus Start (AudioTimeStamp startTime)
		{
			return Start (in startTime);
		}

		/// <summary>Starts the audio queue at the specified time.</summary>
		/// <param name="startTime">The requested start time, with its flags indicating which time values are valid.</param>
		/// <returns><see cref="AudioQueueStatus.Ok" /> on success, or an error code.</returns>
		public AudioQueueStatus Start (in AudioTimeStamp startTime)
		{
			unsafe {
				fixed (AudioTimeStamp* startTimePtr = &startTime)
					return AudioQueueStart (handle, startTimePtr);
			}
		}

		/// <summary>Starts the audio queue.</summary>
		///         <returns>AudioQueueStatus.Ok on success, otherwise the error.</returns>
		///         <remarks>To be added.</remarks>
		public AudioQueueStatus Start ()
		{
			return AudioQueueStart (handle, IntPtr.Zero);
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static AudioQueueStatus AudioQueuePrime (IntPtr AQ, int toPrepare, int* prepared);
		/// <param name="toPrepare">Number of frames to process.  If you pass zero, this will process all the frames.</param>
		///         <param name="prepared">Returns the number of frames actually processed</param>
		///         <summary>Used to prepare the audio buffers to play back and ensure that there is data ready to be played by the audio hardware.</summary>
		///         <returns>AudioQueueStatus.Ok on success, otherwise the error.</returns>
		///         <remarks>
		///         </remarks>
		public AudioQueueStatus Prime (int toPrepare, out int prepared)
		{
			prepared = 0;
			unsafe {
				fixed (int* preparedPtr = &prepared)
					return AudioQueuePrime (handle, toPrepare, preparedPtr);
			}
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		extern static AudioQueueStatus AudioQueueFlush (IntPtr aq);
		/// <summary>To be added.</summary>
		///         <returns>AudioQueueStatus.Ok on success, otherwise the error.</returns>
		///         <remarks>To be added.</remarks>
		public AudioQueueStatus Flush ()
		{
			return AudioQueueFlush (handle);
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static AudioQueueStatus AudioQueueStop (IntPtr aq, byte immediate);
		/// <param name="immediate">If true, by the time the function returns, audio would have stopped playing.   Otherwise the pending buffers are flushed and audio continues to play or be recorded until then.</param>
		///         <summary>Stops the AudioQueue.</summary>
		///         <returns>AudioQueueStatus.Ok on success, otherwise the error.</returns>
		///         <remarks>To be added.</remarks>
		public AudioQueueStatus Stop (bool immediate)
		{
			return AudioQueueStop (handle, immediate ? (byte) 1 : (byte) 0);
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		extern static AudioQueueStatus AudioQueuePause (IntPtr aq);
		/// <summary>To be added.</summary>
		///         <returns>AudioQueueStatus.Ok on success, otherwise the error.</returns>
		///         <remarks>To be added.</remarks>
		public AudioQueueStatus Pause ()
		{
			return AudioQueuePause (handle);
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		extern static AudioQueueStatus AudioQueueReset (IntPtr aq);
		/// <summary>To be added.</summary>
		///         <returns>AudioQueueStatus.Ok on success, otherwise the error.</returns>
		///         <remarks>To be added.</remarks>
		public AudioQueueStatus Reset ()
		{
			return AudioQueueReset (handle);
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static AudioQueueStatus AudioQueueAllocateBuffer (AudioQueueRef AQ, int bufferSize, IntPtr* audioQueueBuffer);

#if !XAMCORE_5_0
		/// <summary>Allocates an audio buffer associated with this <see cref="AudioQueue" />, used for fixed bit rate buffers.</summary>
		/// <param name="bufferSize">The audio buffer size to allocate (in bytes).</param>
		/// <param name="audioQueueBuffer">The allocated buffer on return. Cast this to a pointer to a <see cref="AudioQueueBuffer" /> to use it.</param>
		/// <returns><see cref="AudioQueueStatus.Ok" /> on success and the <paramref name="audioQueueBuffer" /> pointing to the buffer, otherwise the error code.</returns>
		/// <remarks>
		///   <para>Use the <see cref="AllocateBuffer(int,int,out AudioQueueBuffer*)" /> to allocate buffers that will be used with variable bit rate encodings.</para>
		///   <para>Use <see cref="FreeBuffer(System.IntPtr)" /> to dispose the buffer.</para>
		/// </remarks>
		[Obsolete ("Call 'AllocateBuffer(int, out AudioQueueBuffer*)' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		public AudioQueueStatus AllocateBuffer (int bufferSize, out IntPtr audioQueueBuffer)
		{
			audioQueueBuffer = default (IntPtr);
			unsafe {
				fixed (IntPtr* audioQueueBufferPtr = &audioQueueBuffer) {
					return AudioQueueAllocateBuffer (handle, bufferSize, audioQueueBufferPtr);
				}
			}
		}
#endif

		/// <summary>Allocates an audio buffer associated with this <see cref="AudioQueue" />, used for fixed bit rate buffers.</summary>
		/// <param name="bufferSize">The audio buffer size to allocate (in bytes).</param>
		/// <param name="audioQueueBuffer">Returns the allocated buffer as an unsafe <see cref="AudioQueueBuffer" /> pointer.</param>
		/// <returns><see cref="AudioQueueStatus.Ok" /> on success and the <paramref name="audioQueueBuffer" /> pointing to the buffer, otherwise the error code.</returns>
		/// <remarks>
		///   <para>Use the <see cref="AllocateBuffer(int,int,out AudioQueueBuffer*)" /> to allocate buffers that will be used with variable bit rate encodings.</para>
		///   <para>Use <see cref="FreeBuffer(AudioQueueBuffer*)" /> to dispose the buffer.</para>
		/// </remarks>
		public unsafe AudioQueueStatus AllocateBuffer (int bufferSize, out AudioQueueBuffer* audioQueueBuffer)
		{
			IntPtr buf;
			AudioQueueStatus result;
			result = AudioQueueAllocateBuffer (handle, bufferSize, &buf);
			audioQueueBuffer = (AudioQueueBuffer*) buf;
			return result;
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static AudioQueueStatus AudioQueueAllocateBufferWithPacketDescriptions (IntPtr AQ, int bufferSize, int nPackets, IntPtr* audioQueueBuffer);

#if !XAMCORE_5_0
		/// <summary>Allocates an audio queue object for variable-bit-rate buffers.</summary>
		/// <param name="bufferSize">Size of the audio data in the allocated buffer, in bytes.</param>
		/// <param name="nPackets">The number of elements in the packet descriptions array in the returned buffer.</param>
		/// <param name="audioQueueBuffer">The allocated buffer on return. Cast this to a pointer to a <see cref="AudioQueueBuffer" /> to use it.</param>
		/// <returns><see cref="AudioQueueStatus.Ok" /> on success and the <paramref name="audioQueueBuffer" /> pointing to the buffer, otherwise the error code.</returns>
		/// <remarks>
		///   <para>Use the <see cref="AllocateBuffer(int,out AudioQueueBuffer*)" /> to allocate buffers that will be used with fixed bit rate encodings.</para>
		///   <para>Use <see cref="FreeBuffer(System.IntPtr)" /> to free the buffer (if not it will be freed when this audio queue is disposed).</para>
		/// </remarks>
		[Obsolete ("Call 'AllocateBuffer(int, int, out AudioQueueBuffer*)' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		public AudioQueueStatus AllocateBufferWithPacketDescriptors (int bufferSize, int nPackets, out IntPtr audioQueueBuffer)
		{
			audioQueueBuffer = default (IntPtr);
			unsafe {
				fixed (IntPtr* audioQueueBufferPtr = &audioQueueBuffer) {
					return AudioQueueAllocateBufferWithPacketDescriptions (handle, bufferSize, nPackets, audioQueueBufferPtr);
				}
			}
		}
#endif

		/// <summary>Allocates an audio queue object for variable-bit-rate buffers.</summary>
		/// <param name="bufferSize">Size of the audio data in the allocated buffer, in bytes.</param>
		/// <param name="numberOfPacketDescriptions">The number of elements in the packet descriptions array in the returned buffer.</param>
		/// <param name="audioQueueBuffer">The allocated buffer on return.</param>
		/// <returns><see cref="AudioQueueStatus.Ok" /> on success and the <paramref name="audioQueueBuffer" /> pointing to the buffer, otherwise the error code.</returns>
		/// <remarks>
		///   <para>Use the <see cref="AllocateBuffer(int,out AudioQueueBuffer*)" /> to allocate buffers that will be used with fixed bit rate encodings.</para>
		///   <para>Use <see cref="FreeBuffer(AudioQueueBuffer*)" /> to free the buffer (if not it will be freed when this audio queue is disposed).</para>
		/// </remarks>
		public unsafe AudioQueueStatus AllocateBuffer (int bufferSize, int numberOfPacketDescriptions, out AudioQueueBuffer* audioQueueBuffer)
		{
			fixed (AudioQueueBuffer** audioQueueBufferPtr = &audioQueueBuffer)
				return AudioQueueAllocateBufferWithPacketDescriptions (GetCheckedHandle (), bufferSize, numberOfPacketDescriptions, (IntPtr*) audioQueueBufferPtr);
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		extern static AudioQueueStatus AudioQueueFreeBuffer (IntPtr AQ, IntPtr audioQueueBuffer);

		/// <summary>Releases an AudioQueue buffer.</summary>
		/// <param name="audioQueueBuffer">AudioQueue buffer previously allocated with AllocateBuffer.</param>
		public unsafe void FreeBuffer (IntPtr audioQueueBuffer)
		{
			FreeBuffer ((AudioQueueBuffer*) audioQueueBuffer);
		}

		/// <summary>Releases an AudioQueue buffer.</summary>
		/// <param name="audioQueueBuffer">AudioQueue buffer previously allocated with AllocateBuffer.</param>
		public unsafe AudioQueueStatus FreeBuffer (AudioQueueBuffer* audioQueueBuffer)
		{
			if (audioQueueBuffer is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (audioQueueBuffer));
			return AudioQueueFreeBuffer (GetCheckedHandle (), (IntPtr) audioQueueBuffer);
		}

		IntPtr GetCheckedHandle ()
		{
			var h = handle;
			if (h == NativeHandle.Zero)
				ObjCRuntime.ThrowHelper.ThrowObjectDisposedException (this);
			return h;
		}

		public static void FillAudioData (IntPtr audioQueueBuffer, int offset, IntPtr source, int sourceOffset, nint size)
		{
			IntPtr target = Marshal.ReadIntPtr (audioQueueBuffer, IntPtr.Size);
			unsafe {
				Buffer.MemoryCopy ((void*) (source + sourceOffset), (void*) (target + offset), size, size);
			}
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		internal extern unsafe static AudioQueueStatus AudioQueueEnqueueBuffer (IntPtr AQ, AudioQueueBuffer* audioQueueBuffer, int nPackets, AudioStreamPacketDescription* desc);

		/// <param name="audioQueueBuffer">The audio queue buffer to add to the buffer queue.</param>
		///         <param name="bytes">The number of bytes from the queue buffer to add to the buffer queue. The audioQueueBuffer parameter will be updated with this value.</param>
		///         <param name="desc">An array of packet descriptors for the packets that will be added to the queue.</param>
		///         <summary>Adds a buffer to the buffer queue of an audio queue.</summary>
		///         <returns>AudioQueueStatus.Ok on success, otherwise the error.</returns>
		///         <remarks>
		///         </remarks>
		public AudioQueueStatus EnqueueBuffer (IntPtr audioQueueBuffer, int bytes, AudioStreamPacketDescription [] desc)
		{
			if (audioQueueBuffer == IntPtr.Zero)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (audioQueueBuffer));

			unsafe {
				AudioQueueBuffer* buffer = (AudioQueueBuffer*) audioQueueBuffer;
				buffer->AudioDataByteSize = (uint) bytes;
				return EnqueueBuffer (buffer, desc);
			}
		}

		/// <param name="audioQueueBuffer">The audio queue buffer to add to the buffer queue.</param>
		///         <param name="desc">An array of packet descriptors for the packets that will be added to the queue.</param>
		///         <summary>Adds a buffer to the buffer queue of an audio queue.</summary>
		///         <returns>AudioQueueStatus.Ok on success, otherwise the error.</returns>
		///         <remarks>
		///         </remarks>
		public unsafe AudioQueueStatus EnqueueBuffer (AudioQueueBuffer* audioQueueBuffer, AudioStreamPacketDescription [] desc)
		{
			if (audioQueueBuffer is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (audioQueueBuffer));

			fixed (AudioStreamPacketDescription* descPtr = desc) {
				return AudioQueueEnqueueBuffer (handle, audioQueueBuffer, desc?.Length ?? 0, descPtr);
			}
		}

		/// <param name="audioQueueBuffer">To be added.</param>
		///         <param name="desc">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public unsafe AudioQueueStatus EnqueueBuffer (IntPtr audioQueueBuffer, AudioStreamPacketDescription [] desc)
		{
			if (audioQueueBuffer == IntPtr.Zero)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (audioQueueBuffer));

			fixed (AudioStreamPacketDescription* descPtr = desc) {
				return AudioQueueEnqueueBuffer (handle, (AudioQueueBuffer*) audioQueueBuffer, desc?.Length ?? 0, descPtr);
			}
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		extern unsafe static AudioQueueStatus AudioQueueEnqueueBufferWithParameters (
			IntPtr AQ,
			AudioQueueBuffer* audioQueueBuffer,
			int nPackets,
			AudioStreamPacketDescription* desc,
			int trimFramesAtStart,
			int trimFramesAtEnd,
			int nParam,
			AudioQueueParameterEvent* parameterEvents,
			AudioTimeStamp* startTime,
			AudioTimeStamp* actualStartTime);

		/// <summary>Adds a buffer to a playback queue with the specified start time, trimming, and parameter events.</summary>
		/// <param name="audioQueueBuffer">A pointer to the audio queue buffer to enqueue.</param>
		/// <param name="bytes">The number of audio bytes to enqueue. This value is assigned to the buffer's <see cref="AudioQueueBuffer.AudioDataByteSize" /> field.</param>
		/// <param name="desc">Packet descriptions for the audio data, or <see langword="null" /> when packet descriptions are not required.</param>
		/// <param name="trimFramesAtStart">The number of frames to skip at the start of the buffer. Ignored when an explicit start time is used.</param>
		/// <param name="trimFramesAtEnd">The number of frames to skip at the end of the buffer.</param>
		/// <param name="parameterEvents">Parameter changes to apply when the buffer plays, or <see langword="null" /> for none.</param>
		/// <param name="startTime">The requested playback start time, with its flags indicating which time values are valid.</param>
		/// <param name="actualStartTime">On successful return, the scheduled playback start time.</param>
		/// <returns><see cref="AudioQueueStatus.Ok" /> on success, or an error code.</returns>
		/// <exception cref="ArgumentNullException"><paramref name="audioQueueBuffer" /> is <see cref="IntPtr.Zero" />.</exception>
#if XAMCORE_5_0
		public AudioQueueStatus EnqueueBuffer (IntPtr audioQueueBuffer, int bytes, AudioStreamPacketDescription [] desc,
								   int trimFramesAtStart, int trimFramesAtEnd, AudioQueueParameterEvent [] parameterEvents,
								   in AudioTimeStamp startTime, out AudioTimeStamp actualStartTime)
#else
		public AudioQueueStatus EnqueueBuffer (IntPtr audioQueueBuffer, int bytes, AudioStreamPacketDescription [] desc,
								   int trimFramesAtStart, int trimFramesAtEnd, AudioQueueParameterEvent [] parameterEvents,
								   ref AudioTimeStamp startTime, out AudioTimeStamp actualStartTime)
#endif
		{
			if (audioQueueBuffer == IntPtr.Zero)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (audioQueueBuffer));

			AudioTimeStamp nativeActualStartTime = default;

			unsafe {
				AudioQueueBuffer* buffer = (AudioQueueBuffer*) audioQueueBuffer;
				buffer->AudioDataByteSize = (uint) bytes;

				fixed (AudioStreamPacketDescription* descPtr = desc)
				fixed (AudioQueueParameterEvent* parameterEventsPtr = parameterEvents) {
					fixed (AudioTimeStamp* startTimePtr = &startTime) {
						var status = AudioQueueEnqueueBufferWithParameters (
							handle, buffer, desc?.Length ?? 0, descPtr,
							trimFramesAtStart, trimFramesAtEnd, parameterEvents?.Length ?? 0,
							parameterEventsPtr,
							startTimePtr,
							&nativeActualStartTime);
						actualStartTime = nativeActualStartTime;
						return status;
					}
				}
			}
		}
		/// <param name="audioQueueBuffer">The audio queue buffer to add to the buffer queue.</param>
		///         <param name="bytes">The number of bytes from the queue buffer to add to the buffer queue. The audioQueueBuffer parameter will be updated with this value.</param>
		///         <param name="desc">An array of packet descriptors for the packets that will be added to the queue.</param>
		///         <param name="trimFramesAtStart">The number of frames to skip at the start of the buffer. </param>
		///         <param name="trimFramesAtEnd">The number of frames to skip at the end of the buffer.</param>
		///         <param name="parameterEvents">An array of parameter events for the buffer.</param>
		///         <param name="actualStartTime">The time when the buffer will start playing.</param>
		///         <summary>Adds a buffer that should play as soon as possible to the buffer queue of a playback audio queue.</summary>
		///         <returns>AudioQueueStatus.Ok on success, otherwise the error.</returns>
		///         <remarks>
		///         </remarks>
		public AudioQueueStatus EnqueueBuffer (IntPtr audioQueueBuffer, int bytes, AudioStreamPacketDescription [] desc,
							   int trimFramesAtStart, int trimFramesAtEnd, AudioQueueParameterEvent [] parameterEvents,
							   out AudioTimeStamp actualStartTime)
		{
			if (audioQueueBuffer == IntPtr.Zero)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (audioQueueBuffer));

			actualStartTime = default (AudioTimeStamp);

			unsafe {
				AudioQueueBuffer* buffer = (AudioQueueBuffer*) audioQueueBuffer;
				buffer->AudioDataByteSize = (uint) bytes;

				fixed (AudioStreamPacketDescription* descPtr = desc)
				fixed (AudioQueueParameterEvent* parameterEventsPtr = parameterEvents) {
					fixed (AudioTimeStamp* actualStartTimePtr = &actualStartTime) {
						return AudioQueueEnqueueBufferWithParameters (
							handle, buffer, desc?.Length ?? 0, descPtr,
							trimFramesAtStart, trimFramesAtEnd, parameterEvents?.Length ?? 0,
							parameterEventsPtr,
							null,
							actualStartTimePtr);
					}
				}
			}
		}

		/// <summary>Adds a buffer to a playback queue with the specified start time, trimming, and parameter events.</summary>
		/// <param name="audioQueueBuffer">A pointer to the audio queue buffer to enqueue.</param>
		/// <param name="bytes">Unused by this overload. Set the buffer's <see cref="AudioQueueBuffer.AudioDataByteSize" /> field to the number of audio bytes to enqueue before calling this method.</param>
		/// <param name="desc">Packet descriptions for the audio data, or <see langword="null" /> when packet descriptions are not required.</param>
		/// <param name="trimFramesAtStart">The number of frames to skip at the start of the buffer. Ignored when an explicit start time is used.</param>
		/// <param name="trimFramesAtEnd">The number of frames to skip at the end of the buffer.</param>
		/// <param name="parameterEvents">Parameter changes to apply when the buffer plays, or <see langword="null" /> for none.</param>
		/// <param name="startTime">The requested playback start time, with its flags indicating which time values are valid.</param>
		/// <param name="actualStartTime">On successful return, the scheduled playback start time.</param>
		/// <returns><see cref="AudioQueueStatus.Ok" /> on success, or an error code.</returns>
		/// <exception cref="ArgumentNullException"><paramref name="audioQueueBuffer" /> is <see langword="null" />.</exception>
#if XAMCORE_5_0
		public unsafe AudioQueueStatus EnqueueBuffer (AudioQueueBuffer* audioQueueBuffer, int bytes, AudioStreamPacketDescription [] desc,
								   int trimFramesAtStart, int trimFramesAtEnd, AudioQueueParameterEvent [] parameterEvents,
								   in AudioTimeStamp startTime, out AudioTimeStamp actualStartTime)
#else
		public unsafe AudioQueueStatus EnqueueBuffer (AudioQueueBuffer* audioQueueBuffer, int bytes, AudioStreamPacketDescription [] desc,
								   int trimFramesAtStart, int trimFramesAtEnd, AudioQueueParameterEvent [] parameterEvents,
								   ref AudioTimeStamp startTime, out AudioTimeStamp actualStartTime)
#endif
		{
			if (audioQueueBuffer is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (audioQueueBuffer));

			AudioTimeStamp nativeActualStartTime = default;
			fixed (AudioStreamPacketDescription* descPtr = desc)
			fixed (AudioQueueParameterEvent* parameterEventsPtr = parameterEvents) {
				fixed (AudioTimeStamp* startTimePtr = &startTime) {
					var status = AudioQueueEnqueueBufferWithParameters (
						handle, audioQueueBuffer, desc?.Length ?? 0, descPtr,
						trimFramesAtStart, trimFramesAtEnd, parameterEvents?.Length ?? 0,
						parameterEventsPtr,
						startTimePtr,
						&nativeActualStartTime);
					actualStartTime = nativeActualStartTime;
					return status;
				}
			}
		}

		/// <param name="audioQueueBuffer">The audio queue buffer to add to the buffer queue.</param>
		///         <param name="bytes">The number of bytes from the queue buffer to add to the buffer queue. The audioQueueBuffer parameter will be updated with this value.</param>
		///         <param name="desc">An array of packet descriptors for the packets that will be added to the queue.</param>
		///         <param name="trimFramesAtStart">The number of frames to skip at the start of the buffer. </param>
		///         <param name="trimFramesAtEnd">The number of frames to skip at the end of the buffer.</param>
		///         <param name="parameterEvents">An array of parameter events for the buffer.</param>
		///         <param name="actualStartTime">The time when the buffer will start playing.</param>
		///         <summary>Adds a buffer that should play as soon as possible to the buffer queue of a playback audio queue.</summary>
		///         <returns>AudioQueueStatus.Ok on success, otherwise the error.</returns>
		///         <remarks>
		///         </remarks>
		public unsafe AudioQueueStatus EnqueueBuffer (AudioQueueBuffer* audioQueueBuffer, int bytes, AudioStreamPacketDescription [] desc,
							   int trimFramesAtStart, int trimFramesAtEnd, AudioQueueParameterEvent [] parameterEvents,
							   out AudioTimeStamp actualStartTime)
		{
			if (audioQueueBuffer is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (audioQueueBuffer));

			fixed (AudioStreamPacketDescription* descPtr = desc)
			fixed (AudioQueueParameterEvent* parameterEventsPtr = parameterEvents) {
				actualStartTime = default;
				fixed (AudioTimeStamp* actualStartTimePtr = &actualStartTime) {
					return AudioQueueEnqueueBufferWithParameters (
						handle, audioQueueBuffer, desc?.Length ?? 0, descPtr,
						trimFramesAtStart, trimFramesAtEnd, parameterEvents?.Length ?? 0,
						parameterEventsPtr,
						null,
						actualStartTimePtr);
				}
			}
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static AudioQueueStatus AudioQueueCreateTimeline (IntPtr AQ, IntPtr* timeline);

		/// <summary>Creates a timeline object that can be used to track discontinuities in the audio queue's audio.</summary>
		///         <returns>
		///         </returns>
		///         <remarks>
		///         </remarks>
		public AudioQueueTimeline? CreateTimeline ()
		{
			IntPtr thandle;

			unsafe {
				if (AudioQueueCreateTimeline (handle, &thandle) == AudioQueueStatus.Ok)
					return new AudioQueueTimeline (handle, thandle);
			}
			return null;
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static AudioQueueStatus AudioQueueGetCurrentTime (IntPtr AQ, IntPtr timelineHandle, AudioTimeStamp* time, byte* discontinuty);

		/// <param name="timeline">Timeline object to track discontinuities, or null if you do not need it.</param>
		///         <param name="time">The time</param>
		///         <param name="timelineDiscontinuty">On return, if true, it means that there was an audio discontinuity.</param>
		///         <summary>Returns the current time for the audio queue.</summary>
		///         <returns>AudioQueueStatus.Ok on success, otherwise the error.</returns>
		///         <remarks>
		///         </remarks>
		public AudioQueueStatus GetCurrentTime (AudioQueueTimeline? timeline, ref AudioTimeStamp time, ref bool timelineDiscontinuty)
		{
			IntPtr arg;
			if (timeline is null)
				arg = IntPtr.Zero;
			else {
				arg = timeline.timelineHandle;
				if (arg == IntPtr.Zero)
					throw new ObjectDisposedException ("timeline");
			}

			byte timelineDiscontinuityPtr;
			AudioQueueStatus rv;
			unsafe {
				fixed (AudioTimeStamp* timePtr = &time) {
					rv = AudioQueueGetCurrentTime (handle, arg, timePtr, &timelineDiscontinuityPtr);
				}
			}
			timelineDiscontinuty = timelineDiscontinuityPtr != 0;
			return rv;
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static AudioQueueStatus AudioQueueDeviceGetCurrentTime (IntPtr AQ, AudioTimeStamp* time);

		/// <summary>Returns the current time for the hardware device.</summary>
		///         <value>
		///         </value>
		///         <remarks>
		///         </remarks>
		public AudioTimeStamp CurrentTime {
			get {
				AudioTimeStamp stamp = new AudioTimeStamp ();

				unsafe {
					if (AudioQueueDeviceGetCurrentTime (handle, &stamp) != AudioQueueStatus.Ok) {
						// Set no values as valid
						stamp.Flags = 0;
					}
				}

				return stamp;
			}
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static AudioQueueStatus AudioQueueDeviceGetNearestStartTime (IntPtr AQ, AudioTimeStamp* data, int flags);

		/// <param name="requestedStartTime">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public AudioTimeStamp GetNearestStartTime (AudioTimeStamp requestedStartTime)
		{
			unsafe {
				var k = AudioQueueDeviceGetNearestStartTime (handle, &requestedStartTime, 0);
				if (k != 0)
					throw new AudioQueueException (k);
			}

			return requestedStartTime;
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static AudioQueueStatus AudioQueueDeviceTranslateTime (IntPtr AQ, AudioTimeStamp* inTime, AudioTimeStamp* translatedTime);

		/// <summary>Translates a timestamp between the audio queue's sample-time and host-time representations.</summary>
		/// <param name="timeToTranslate">The timestamp to translate, with its flags indicating which time values are valid.</param>
		/// <returns>A timestamp containing the available sample-time and host-time translations.</returns>
		/// <exception cref="AudioQueueException">The audio queue could not translate the timestamp.</exception>
		public AudioTimeStamp TranslateTime (AudioTimeStamp timeToTranslate)
		{
			return TranslateTime (in timeToTranslate);
		}

		/// <summary>Translates a timestamp between the audio queue's sample-time and host-time representations.</summary>
		/// <param name="timeToTranslate">The timestamp to translate, with its flags indicating which time values are valid.</param>
		/// <returns>A timestamp containing the available sample-time and host-time translations.</returns>
		/// <exception cref="AudioQueueException">The audio queue could not translate the timestamp.</exception>
		public AudioTimeStamp TranslateTime (in AudioTimeStamp timeToTranslate)
		{
			var ret = new AudioTimeStamp {
				Flags = AudioTimeStamp.AtsFlags.SampleTimeValid | AudioTimeStamp.AtsFlags.HostTimeValid,
			};

			unsafe {
				AudioQueueStatus status;
				fixed (AudioTimeStamp* timePtr = &timeToTranslate)
					status = AudioQueueDeviceTranslateTime (handle, timePtr, &ret);
				if (status != AudioQueueStatus.Ok)
					throw new AudioQueueException (status);
			}
			return ret;
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static OSStatus AudioQueueGetParameter (IntPtr AQ, AudioQueueParameter parameterId, float* result);

		[DllImport (Constants.AudioToolboxLibrary)]
		extern static OSStatus AudioQueueSetParameter (IntPtr AQ, AudioQueueParameter parameterId, float value);

		/// <summary>The volume</summary>
		///         <value>Value between 0.0 and 1.0.</value>
		///         <remarks>
		///         </remarks>
		public float Volume {
			get {
				float r;
				unsafe {
					var res = AudioQueueGetParameter (handle, AudioQueueParameter.Volume, &r);
					if (res != 0)
						throw new AudioQueueException (res);
				}

				return r;
			}

			set {
				var res = AudioQueueSetParameter (handle, AudioQueueParameter.Volume, value);
				if (res != 0)
					throw new AudioQueueException (res);
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public float VolumeRampTime {
			get {
				float r;
				unsafe {
					var res = AudioQueueGetParameter (handle, AudioQueueParameter.VolumeRampTime, &r);
					if (res != 0)
						throw new AudioQueueException (res);
				}

				return r;
			}

			set {
				var res = AudioQueueSetParameter (handle, AudioQueueParameter.VolumeRampTime, value);
				if (res != 0)
					throw new AudioQueueException (res);
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public float Pan {
			get {
				float r;
				unsafe {
					var res = AudioQueueGetParameter (handle, AudioQueueParameter.Pan, &r);
					if (res != 0)
						throw new AudioQueueException (res);
				}

				return r;
			}

			set {
				var res = AudioQueueSetParameter (handle, AudioQueueParameter.Pan, value);
				if (res != 0)
					throw new AudioQueueException (res);
			}
		}

		Hashtable? listeners;

		[UnmanagedCallersOnly]
		static void property_changed (IntPtr userData, IntPtr AQ, AudioQueueProperty id)
		{
			GCHandle gch = GCHandle.FromIntPtr (userData);
			var aq = gch.Target as AudioQueue;
			lock (aq!.listeners!) {
				ArrayList a = (ArrayList) aq.listeners [id]!;
				if (a is null)
					return;
				foreach (AudioQueuePropertyChanged cback in a) {
					cback (id);
				}
			}
		}

		/// <param name="property">To be added.</param>
		///     <summary>The delegate to be used with the <see cref="AudioToolbox.AudioQueue.AddListener(AudioToolbox.AudioQueueProperty,AudioToolbox.AudioQueue.AudioQueuePropertyChanged)" /> and <see cref="AudioToolbox.AudioQueue.RemoveListener(AudioToolbox.AudioQueueProperty,AudioToolbox.AudioQueue.AudioQueuePropertyChanged)" /> methods.</summary>
		///     <remarks>To be added.</remarks>
		public delegate void AudioQueuePropertyChanged (AudioQueueProperty property);

		/// <param name="property">ID of the property to listen to.</param>
		///         <param name="callback">The method to invoke when the specified AudioQueue property changes.</param>
		///         <summary>Use this method to track changes to the audio queue properties.</summary>
		///         <returns>Status code.</returns>
		///         <remarks>
		///         </remarks>
		public AudioQueueStatus AddListener (AudioQueueProperty property, AudioQueuePropertyChanged callback)
		{
			if (callback is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (callback));
			if (listeners is null)
				listeners = new Hashtable ();

			AudioQueueStatus res = AudioQueueStatus.Ok;
			lock (listeners) {
				var a = (ArrayList) listeners [property]!;
				if (a is null) {
					unsafe {
						res = AudioQueueAddPropertyListener (handle, property, &property_changed, GCHandle.ToIntPtr (gch));
					}
					if (res != AudioQueueStatus.Ok)
						return res;

					listeners [property] = a = new ArrayList ();
				}
				a.Add (callback);
			}

			return res;
		}

		/// <param name="property">To be added.</param>
		///         <param name="callback">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public void RemoveListener (AudioQueueProperty property, AudioQueuePropertyChanged callback)
		{
			if (callback is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (callback));
			if (listeners is null)
				return;
			lock (listeners) {
				var a = (ArrayList) listeners [property]!;
				if (a is null)
					return;
				a.Remove (callback);
				if (a.Count == 0) {
					unsafe {
						AudioQueueRemovePropertyListener (handle, property, &property_changed, GCHandle.ToIntPtr (gch));
					}
				}
			}
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		extern unsafe static AudioQueueStatus AudioQueueAddPropertyListener (IntPtr AQ, AudioQueueProperty id, delegate* unmanaged<IntPtr, IntPtr, AudioQueueProperty, void> proc, IntPtr data);

		[DllImport (Constants.AudioToolboxLibrary)]
		extern unsafe static OSStatus AudioQueueRemovePropertyListener (IntPtr AQ, AudioQueueProperty id, delegate* unmanaged<IntPtr, IntPtr, AudioQueueProperty, void> proc, IntPtr data);

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static AudioQueueStatus AudioQueueGetProperty (IntPtr AQ, uint id, IntPtr outdata, int* dataSize);

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static AudioQueueStatus AudioQueueGetPropertySize (IntPtr AQ, uint id, int* size);

		unsafe static AudioQueueStatus AudioQueueGetPropertySize (IntPtr AQ, uint id, out int size)
		{
			size = 0;
			fixed (int* sizePtr = &size) {
				return AudioQueueGetPropertySize (AQ, id, sizePtr);
			}
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		extern static AudioQueueStatus AudioQueueSetProperty (
			IntPtr AQ, AudioQueueProperty id, IntPtr data, int size);

		// Should be private
		/// <param name="property">Property ID to retrieve.</param>
		///         <param name="dataSize">Expected size of the property.</param>
		///         <param name="outdata">Pointers to the data.</param>
		///         <summary>Low-level API to fetch AudioQueue properties. </summary>
		///         <returns>
		///         </returns>
		///         <remarks>
		/// 	  MonoTouch provides a high-level interface to the AudioQueue
		/// 	  properties.  This API is here in case a new property is
		/// 	  added and you have not updated your code to the latest
		/// 	  version of MonoTouch.
		/// 	</remarks>
		public bool GetProperty (AudioQueueProperty property, ref int dataSize, IntPtr outdata)
		{
			if (outdata == IntPtr.Zero)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (outdata));
			unsafe {
				fixed (int* dataSizePtr = &dataSize) {
					return AudioQueueGetProperty (handle, (uint) property, outdata, dataSizePtr) == 0;
				}
			}
		}

		// Should be private
		/// <param name="property">To be added.</param>
		///         <param name="dataSize">To be added.</param>
		///         <param name="propertyData">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public bool SetProperty (AudioQueueProperty property, int dataSize, IntPtr propertyData)
		{
			if (propertyData == IntPtr.Zero)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (propertyData));
			return AudioQueueSetProperty (handle, property, propertyData, dataSize) == 0;
		}

		// Should be private
		/// <param name="property">Property ID to retrieve.</param>
		///         <param name="size">Expected size of the property.</param>
		///         <summary>Low-level API to fetch AudioQueue properties. </summary>
		///         <returns>
		///         </returns>
		///         <remarks>
		/// 	  MonoTouch provides a high-level interface to the AudioQueue
		/// 	  properties.  This API is here in case a new property is
		/// 	  added and you have not updated your code to the latest
		/// 	  version of MonoTouch.
		/// 	</remarks>
		public IntPtr GetProperty (AudioQueueProperty property, out int size)
		{
			var r = AudioQueueGetPropertySize (handle, (uint) property, out size);
			if (r != 0)
				throw new AudioQueueException (r);

			var buffer = Marshal.AllocHGlobal (size);
			if (buffer == IntPtr.Zero)
				return IntPtr.Zero;

			unsafe {
				fixed (int* sizePtr = &size) {
					r = AudioQueueGetProperty (handle, (uint) property, buffer, sizePtr);
				}
			}
			if (r == 0)
				return buffer;
			Marshal.FreeHGlobal (buffer);
			return IntPtr.Zero;
		}

		// Should be private
		/// <typeparam name="T">To be added.</typeparam>
		///         <param name="property">Property ID to retrieve.</param>
		///         <summary>Low-level API to fetch AudioQueue properties. </summary>
		///         <returns>
		///         </returns>
		///         <remarks>
		///           <para>
		/// 	    This version returns the value of the property based on the provided generic type.
		/// 	  </para>
		///           <para>
		/// 	    MonoTouch provides a high-level interface to the AudioQueue
		/// 	    properties.  This API is here in case a new property is
		/// 	    added and you have not updated your code to the latest
		/// 	    version of MonoTouch.
		/// 	  </para>
		///         </remarks>
		public unsafe T GetProperty<[DynamicallyAccessedMembers (DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.NonPublicConstructors)] T> (AudioQueueProperty property) where T : struct
		{
			int size;

			var r = AudioQueueGetPropertySize (handle, (uint) property, out size);
			if (r != 0)
				throw new AudioQueueException (r);

			var buffer = Marshal.AllocHGlobal (size);
			if (buffer == IntPtr.Zero)
				return default (T);
			try {
				r = AudioQueueGetProperty (handle, (uint) property, buffer, &size);
				if (r == 0) {
					T result = Marshal.PtrToStructure<T> (buffer)!;
					return result;
				}

				throw new AudioQueueException (r);
			} finally {
				Marshal.FreeHGlobal (buffer);
			}
		}

		unsafe T GetProperty<[DynamicallyAccessedMembers (DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.NonPublicConstructors)] T> (AudioConverterPropertyID property) where T : struct
		{
			int size;

			var r = AudioQueueGetPropertySize (handle, (uint) property, out size);
			if (r != 0)
				throw new AudioQueueException (r);

			var buffer = Marshal.AllocHGlobal (size);
			if (buffer == IntPtr.Zero)
				return default (T);
			try {
				r = AudioQueueGetProperty (handle, (uint) property, buffer, &size);
				if (r == 0) {
					T result = Marshal.PtrToStructure<T> (buffer)!;
					return result;
				}

				throw new AudioQueueException (r);
			} finally {
				Marshal.FreeHGlobal (buffer);
			}
		}

		int GetInt (AudioQueueProperty property)
		{
			unsafe {
				int val = 0;
				int size = 4;
				var k = AudioQueueGetProperty (handle, (uint) property, (IntPtr) (&val), &size);
				if (k == 0)
					return val;
				throw new AudioQueueException (k);
			}
		}

		int SetInt (AudioQueueProperty property, int val)
		{
			unsafe {
				int size = 4;
				var k = AudioQueueSetProperty (handle, property, (IntPtr) (&val), size);
				if (k == 0)
					return val;
				throw new AudioQueueException (k);
			}
		}

		double GetDouble (AudioQueueProperty property)
		{
			unsafe {
				double val = 0;
				int size = 8;
				var k = AudioQueueGetProperty (handle, (uint) property, (IntPtr) (&val), &size);
				if (k == 0)
					return val;
				throw new AudioQueueException (k);

			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public bool IsRunning {
			get {
				return GetInt (AudioQueueProperty.IsRunning) != 0;
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public double SampleRate {
			get {
				return GetDouble (AudioQueueProperty.DeviceSampleRate);
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public int DeviceChannels {
			get {
				return GetInt (AudioQueueProperty.DeviceNumberChannels);
			}
		}

		/// <summary>Unique identifier for the device associated with this Audio Queue.</summary>
		///         <value>
		///         </value>
		///         <remarks>
		///         </remarks>
		public string? CurrentDevice {
			get {
				return CFString.FromHandle ((IntPtr) GetInt (AudioQueueProperty.CurrentDevice));
			}

			set {
				// TODO
				throw new NotImplementedException ();
			}
		}

#pragma warning disable 612

		/// <summary>Audio metadata required by certain formats.</summary>
		///         <value>Opaque byte array with a codec-specific token.</value>
		///         <remarks>
		///
		/// 	  Certain file format produce a MagicCookie that
		/// 	  contains audio metadata.  When playing back or recording, you need to copy
		/// 	  this magic cookie from the AudioQueue to the <see cref="AudioToolbox.AudioFileStream" /> by copying this property to the 
		/// 	  <see cref="AudioToolbox.AudioFileStream.MagicCookie" />
		/// 	  property.   
		/// 	</remarks>
		public byte [] MagicCookie {
			get {
				int size;
				var h = GetProperty (AudioQueueProperty.MagicCookie, out size);
				if (h == IntPtr.Zero)
					return Array.Empty<byte> ();

				byte [] cookie = new byte [size];
				Marshal.Copy (h, cookie, 0, size);
				Marshal.FreeHGlobal (h);

				return cookie;
			}

			set {
				if (value is null)
					ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (value));

				if (value.Length == 0)
					return;

				unsafe {
					fixed (byte* bp = value) {
						SetProperty (AudioQueueProperty.MagicCookie, value.Length, (IntPtr) bp);
					}
				}
			}
		}

		/// <summary>The audio queue channel layout.</summary>
		///         <value>To be added.</value>
		///         <remarks>
		///           <para>
		/// 	    The ChannelLayout must match the number of channels in the
		/// 	    audio format. 
		/// 	  </para>
		///           <para>
		/// 	    This property is used to configure the channel layout in
		/// 	    complex scenarios like 5.1 surround sound.
		/// 	  </para>
		///         </remarks>
		public AudioChannelLayout? ChannelLayout {
			get {
				int size;
				var h = GetProperty (AudioQueueProperty.ChannelLayout, out size);
				if (h == IntPtr.Zero)
					return null;

				var layout = AudioChannelLayout.FromHandle (h);
				Marshal.FreeHGlobal (h);

				return layout;
			}

			set {
				if (value is null)
					ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (value)); // TODO: enable ?

				int size;
				var h = value.ToBlock (out size);
				SetProperty (AudioQueueProperty.ChannelLayout, size, h);
				Marshal.FreeHGlobal (h);
			}
		}

		/// <summary>Enables level metering on the audio queue.</summary>
		///         <value>
		///         </value>
		///         <remarks>
		///           <para>
		/// 	    Enable level metering in your audio queue if you want to read the level meters with the <see cref="AudioToolbox.AudioQueue.CurrentLevelMeter" /> or <see cref="AudioToolbox.AudioQueue.CurrentLevelMeterDB" /> properties.n
		/// 	  </para>
		///         </remarks>
		public bool EnableLevelMetering {
			get {
				return GetInt (AudioQueueProperty.EnableLevelMetering) != 0;
			}
			set {
				SetInt (AudioQueueProperty.EnableLevelMetering, value ? 1 : 0);
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public int MaximumOutputPacketSize {
			get {
				return GetInt (AudioQueueProperty.MaximumOutputPacketSize);
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public int DecodeBufferSizeFrames {
			get {
				return GetInt (AudioQueueProperty.DecodeBufferSizeFrames);
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public AudioStreamBasicDescription AudioStreamDescription {
			get {
#if !MONOMAC
				return GetProperty<AudioStreamBasicDescription> (AudioQueueProperty.StreamDescription);
#else
				return GetProperty<AudioStreamBasicDescription> (AudioConverterPropertyID.CurrentInputStreamDescription);
#endif
			}
		}

		/// <include file="../../docs/api/AudioToolbox/AudioQueue.xml" path="/Documentation/Docs[@DocId='P:AudioToolbox.AudioQueue.CurrentLevelMeter']/*" />
		public AudioQueueLevelMeterState [] CurrentLevelMeter {
			get {
				unsafe {
					int size = DeviceChannels * sizeof (AudioQueueLevelMeterState);
					int n;
					var buffer = GetProperty (AudioQueueProperty.CurrentLevelMeter, out n);
					if (buffer == IntPtr.Zero)
						return new AudioQueueLevelMeterState [0];
					var ret = new AudioQueueLevelMeterState [n];
					AudioQueueLevelMeterState* ptr = (AudioQueueLevelMeterState*) buffer;
					for (int i = 0; i < n; i++)
						ret [i] = ptr [i];
					return ret;
				}
			}
		}

		/// <include file="../../docs/api/AudioToolbox/AudioQueue.xml" path="/Documentation/Docs[@DocId='P:AudioToolbox.AudioQueue.CurrentLevelMeterDB']/*" />
		public AudioQueueLevelMeterState [] CurrentLevelMeterDB {
			get {
				unsafe {
					int size = DeviceChannels * sizeof (AudioQueueLevelMeterState);
					int n;
					var buffer = GetProperty (AudioQueueProperty.CurrentLevelMeterDB, out n);
					if (buffer == IntPtr.Zero)
						return new AudioQueueLevelMeterState [0];
					var ret = new AudioQueueLevelMeterState [n];
					AudioQueueLevelMeterState* ptr = (AudioQueueLevelMeterState*) buffer;
					for (int i = 0; i < n; i++)
						ret [i] = ptr [i];
					return ret;
				}
			}
		}

#pragma warning restore 612

		/// <summary>Contains the most recent error generated in the audio queue's encoding or decoding process.</summary>
		///         <value>
		///         </value>
		///         <remarks>
		///         </remarks>
		public uint ConverterError {
			get {
				return (uint) GetInt (AudioQueueProperty.ConverterError);
			}
		}

#if !MONOMAC
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public AudioQueueHardwareCodecPolicy HardwareCodecPolicy {
			get {
				return (AudioQueueHardwareCodecPolicy) GetInt (AudioQueueProperty.HardwareCodecPolicy);
			}
			set {
				SetInt (AudioQueueProperty.HardwareCodecPolicy, (int) value);
			}
		}

		/// <param name="channelAssignments">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public AudioQueueStatus SetChannelAssignments (params AudioQueueChannelAssignment [] channelAssignments)
		{
			if (channelAssignments is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (channelAssignments));

			int length;
			var ptr = MarshalArray (ref channelAssignments, out length);
			try {
				return AudioQueueSetProperty (handle, AudioQueueProperty.ChannelAssignments, ptr, length);
			} finally {
				Marshal.FreeHGlobal (ptr);
			}
		}

		unsafe static IntPtr MarshalArray (ref AudioQueueChannelAssignment [] array, out int totalSize)
		{
			int elementSize = sizeof (AudioQueueChannelAssignment);
			totalSize = elementSize * array.Length;
			var array_ptr = (AudioQueueChannelAssignment*) Marshal.AllocHGlobal (totalSize);

			for (int i = 0; i < array.Length; i++)
				array_ptr [i] = array [i];

			return (IntPtr) array_ptr;
		}
#endif

		[DllImport (Constants.AudioToolboxLibrary)]
		extern unsafe static AudioQueueStatus AudioQueueProcessingTapNew (IntPtr inAQ, delegate* unmanaged<IntPtr, IntPtr, uint, AudioTimeStamp*, AudioQueueProcessingTapFlags*, uint*, IntPtr, void> inCallback,
			IntPtr inClientData, AudioQueueProcessingTapFlags inFlags, uint* outMaxFrames,
			AudioStreamBasicDescription* outProcessingFormat, IntPtr* outAQTap);

		/// <include file="../../docs/api/AudioToolbox/AudioQueue.xml" path="/Documentation/Docs[@DocId='M:AudioToolbox.AudioQueue.CreateProcessingTap(AudioToolbox.AudioQueueProcessingTapDelegate,AudioToolbox.AudioQueueProcessingTapFlags,AudioToolbox.AudioQueueStatus@)']/*" />
		public AudioQueueProcessingTap? CreateProcessingTap (AudioQueueProcessingTapDelegate processingCallback, AudioQueueProcessingTapFlags flags,
																out AudioQueueStatus status)
		{
			var aqpt = new AudioQueueProcessingTap (processingCallback);
			uint maxFrames;
			AudioStreamBasicDescription processingFormat;
			IntPtr tapHandle;

			unsafe {
				status = AudioQueueProcessingTapNew (handle, &AudioQueueProcessingTap.TapCallback, GCHandle.ToIntPtr (aqpt.Handle), flags, &maxFrames,
						 &processingFormat, &tapHandle);
			}

			if (status != AudioQueueStatus.Ok) {
				aqpt.Dispose ();
				return null;
			}

			aqpt.TapHandle = tapHandle;
			aqpt.MaxFrames = maxFrames;
			aqpt.ProcessingFormat = processingFormat;
			return aqpt;
		}
	}

	/// <include file="../../docs/api/AudioToolbox/AudioQueueProcessingTapDelegate.xml" path="/Documentation/Docs[@DocId='T:AudioToolbox.AudioQueueProcessingTapDelegate']/*" />
	public delegate uint AudioQueueProcessingTapDelegate (AudioQueueProcessingTap audioQueueTap, uint numberOfFrames,
														  ref AudioTimeStamp timeStamp, ref AudioQueueProcessingTapFlags flags,
														  AudioBuffers data);

	/// <summary>Holds the state for an AudioQueue processing tap.</summary>
	///     <remarks>
	///       <para>
	/// 	Instances of this class are returned by the <see cref="AudioToolbox.AudioQueue.CreateProcessingTap(AudioToolbox.AudioQueueProcessingTapDelegate,AudioToolbox.AudioQueueProcessingTapFlags,out AudioToolbox.AudioQueueStatus)" />
	/// 	from AudioQueue and hold the state to the audio processing tap that was created as well as containing information like MaxFrames and the ProcessingFormat.
	///       </para>
	///       <para>
	/// 	You can terminate the processing tap by calling the Dispose
	/// 	method or by releasing the AudioQueue that created it.
	///       </para>
	///       <example>
	///         <code lang="c#">
	///         </code>
	///       </example>
	///     </remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class AudioQueueProcessingTap : IDisposable {
		AudioQueueProcessingTapDelegate? callback;
		readonly GCHandle gc_handle;

		internal AudioQueueProcessingTap (AudioQueueProcessingTapDelegate callback)
		{
			this.callback = callback;
			gc_handle = GCHandle.Alloc (this);
		}

		~AudioQueueProcessingTap ()
		{
			Dispose (false);
		}

		internal GCHandle Handle {
			get {
				return gc_handle;
			}
		}

		internal IntPtr TapHandle { get; set; }
		/// <summary>Maximum number of sample frames per tap.</summary>
		///         <value>
		///         </value>
		///         <remarks>Apple lists this as being "50 msec of audio, 2048 samples at 44.1Khz".</remarks>
		public uint MaxFrames { get; internal set; }
		/// <summary>The format of the data that will be provided to the tap render function.</summary>
		///         <value>
		///         </value>
		///         <remarks>
		///         </remarks>
		public AudioStreamBasicDescription ProcessingFormat { get; internal set; }

		/// <summary>Releases the resources used by the AudioQueueProcessingTap object.</summary>
		///         <remarks>
		///           <para>The Dispose method releases the resources used by the AudioQueueProcessingTap class.</para>
		///           <para>Calling the Dispose method when the application is finished using the AudioQueueProcessingTap ensures that all external resources used by this managed object are released as soon as possible.  Once developers have invoked the Dispose method, the object is no longer useful and developers should no longer make any calls to it.  For more information on releasing resources see ``Cleaning up Unmananaged Resources'' at https://msdn.microsoft.com/en-us/library/498928w2.aspx</para>
		///         </remarks>
		public void Dispose ()
		{
			Dispose (true);
			GC.SuppressFinalize (this);
		}

		/// <include file="../../docs/api/AudioToolbox/AudioQueueProcessingTap.xml" path="/Documentation/Docs[@DocId='M:AudioToolbox.AudioQueueProcessingTap.Dispose(System.Boolean)']/*" />
		protected virtual void Dispose (bool disposing)
		{
			if (disposing) {
				callback = null;
			}

			if (gc_handle.IsAllocated) {
				gc_handle.Free ();
				AudioQueueProcessingTapDispose (TapHandle);
			}
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		extern static OSStatus AudioQueueProcessingTapDispose (IntPtr inAQTap);

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static AudioQueueStatus AudioQueueProcessingTapGetSourceAudio (IntPtr inAQTap, uint inNumberFrames, AudioTimeStamp* ioTimeStamp,
																	   AudioQueueProcessingTapFlags* outFlags, uint* outNumberFrames,
																	   IntPtr ioData);

		/// <include file="../../docs/api/AudioToolbox/AudioQueueProcessingTap.xml" path="/Documentation/Docs[@DocId='M:AudioToolbox.AudioQueueProcessingTap.GetSourceAudio(System.UInt32,AudioToolbox.AudioTimeStamp@,AudioToolbox.AudioQueueProcessingTapFlags@,System.UInt32@,AudioToolbox.AudioBuffers)']/*" />
		public AudioQueueStatus GetSourceAudio (uint numberOfFrames, ref AudioTimeStamp timeStamp,
													out AudioQueueProcessingTapFlags flags, out uint parentNumberOfFrames, AudioBuffers data)
		{
			if (data is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (data));

			parentNumberOfFrames = 0;
			flags = default (AudioQueueProcessingTapFlags);
			unsafe {
				fixed (AudioTimeStamp* timeStampPtr = &timeStamp) {
					fixed (AudioQueueProcessingTapFlags* flagsPtr = &flags) {
						fixed (uint* parentNumberOfFramesPtr = &parentNumberOfFrames) {
							return AudioQueueProcessingTapGetSourceAudio (TapHandle, numberOfFrames,
																		 timeStampPtr,
																		 flagsPtr,
																		 parentNumberOfFramesPtr,
																		 (IntPtr) data);
						}
					}
				}
			}
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static AudioQueueStatus AudioQueueProcessingTapGetQueueTime (IntPtr inAQTap, double* outQueueSampleTime, uint* outQueueFrameCount);

		/// <param name="sampleTime">Returns the sample time for the output queue.</param>
		///         <param name="frameCount">Frame count for the audio being processed by the tap..</param>
		///         <summary>Get the current Queue Time.</summary>
		///         <returns>
		///         </returns>
		///         <remarks>
		///           <para>
		/// 	    This method should only be called from the AudioProcessingTap callback.
		/// 	  </para>
		///         </remarks>
		public AudioQueueStatus GetQueueTime (out double sampleTime, out uint frameCount)
		{
			sampleTime = 0;
			frameCount = 0;
			unsafe {
				fixed (double* sampleTimePtr = &sampleTime) {
					fixed (uint* frameCountPtr = &frameCount) {
						return AudioQueueProcessingTapGetQueueTime (TapHandle, sampleTimePtr, frameCountPtr);
					}
				}
			}
		}

		[UnmanagedCallersOnly]
		internal unsafe static void TapCallback (IntPtr clientData, IntPtr tap,
			uint numberFrames, AudioTimeStamp* timeStamp,
			AudioQueueProcessingTapFlags* flags, uint* outNumberFrames,
			IntPtr data)
		{
			GCHandle gch = GCHandle.FromIntPtr (clientData);
			var aqpt = (AudioQueueProcessingTap) gch.Target!;

			using (var buffers = new AudioBuffers (data)) {
				var localTimeStamp = *timeStamp;
				var localFlags = *flags;
				*outNumberFrames = aqpt.callback! (aqpt, numberFrames, ref localTimeStamp, ref localFlags, buffers);
				*timeStamp = localTimeStamp;
				*flags = localFlags;
			}
		}
	}

	/// <summary>The output AudioQueue.</summary>
	///     <remarks>
	///       <para>Use this class to playback audio.</para>
	///       <para>
	/// You will usually create an OutputAudioQueue instance and allocate a number of buffers that you will use to fill in with data.   Once a buffer is filled, the buffer is enqueued and when the OutputAudioQueue has finished playing it back, the OutputCompleted event will be raised.
	/// </para>
	///       <para>
	/// See the StreamingAudio sample program in monotouch-samples for an example program.
	/// </para>
	///     </remarks>
	///     <related type="sample" href="https://github.com/xamarin/ios-samples/tree/master/StreamingAudio/">StreamingAudio</related>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class OutputAudioQueue : AudioQueue {
		[DllImport (Constants.AudioToolboxLibrary)]
		extern unsafe static OSStatus AudioQueueNewOutput (AudioStreamBasicDescription* format, delegate* unmanaged<IntPtr, IntPtr, IntPtr, void> callback,
			IntPtr userData, IntPtr cfrunLoop_callbackRunloop, IntPtr cfstr_runMode,
			uint flags, IntPtr* audioQueue);

		[UnmanagedCallersOnly]
		static void output_callback (IntPtr userData, IntPtr AQ, IntPtr audioQueueBuffer)
		{
			GCHandle gch = GCHandle.FromIntPtr (userData);
			var aq = gch.Target as OutputAudioQueue;
			aq!.OnBufferCompleted (audioQueueBuffer);
		}

		/// <summary>Raised when the output audio queue has finished playing a buffer, making it available to be refilled with more audio data and re-enqueued.</summary>
		/// <remarks>The completed buffer is provided in the event arguments. Handlers typically fill the buffer with the next chunk of audio and enqueue it again with one of the <c>EnqueueBuffer</c> methods to keep playback going.</remarks>
		public event EventHandler<BufferCompletedEventArgs>? BufferCompleted;

		/// <param name="audioQueueBuffer">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		protected virtual void OnBufferCompleted (IntPtr audioQueueBuffer)
		{
			var h = BufferCompleted;
			if (h is not null)
				h (this, new BufferCompletedEventArgs (audioQueueBuffer));
		}

		/// <summary>Creates a playback audio queue that delivers buffer notifications on an internal thread.</summary>
		/// <param name="desc">The format of the audio data to play.</param>
		/// <exception cref="AudioQueueException">The native audio queue could not be created.</exception>
		public OutputAudioQueue (AudioStreamBasicDescription desc) : this (in desc)
		{
		}

		/// <summary>Creates a playback audio queue that delivers buffer notifications on an internal thread.</summary>
		/// <param name="desc">The format of the audio data to play.</param>
		/// <exception cref="AudioQueueException">The native audio queue could not be created.</exception>
		public OutputAudioQueue (in AudioStreamBasicDescription desc) : this (in desc, null, (CFString) null!)
		{
		}

		/// <summary>Creates a playback audio queue with the specified run loop for buffer notifications.</summary>
		/// <param name="desc">The format of the audio data to play.</param>
		/// <param name="runLoop">The run loop on which <see cref="BufferCompleted" /> is raised, or <see langword="null" /> to use an internal thread.</param>
		/// <param name="runMode">The run loop mode, or <see langword="null" /> to use the common modes.</param>
		/// <exception cref="AudioQueueException">The native audio queue could not be created.</exception>
		public OutputAudioQueue (AudioStreamBasicDescription desc, CFRunLoop runLoop, string runMode)
			: this (in desc, runLoop, runMode)
		{
		}

		/// <summary>Creates a playback audio queue with the specified run loop for buffer notifications.</summary>
		/// <param name="desc">The format of the audio data to play.</param>
		/// <param name="runLoop">The run loop on which <see cref="BufferCompleted" /> is raised, or <see langword="null" /> to use an internal thread.</param>
		/// <param name="runMode">The run loop mode, or <see langword="null" /> to use the common modes.</param>
		/// <exception cref="AudioQueueException">The native audio queue could not be created.</exception>
		public OutputAudioQueue (in AudioStreamBasicDescription desc, CFRunLoop runLoop, string runMode)
			: this (in desc, runLoop, runMode is null ? null : new CFString (runMode))
		{
		}

		/// <summary>Creates a playback audio queue with the specified run loop for buffer notifications.</summary>
		/// <param name="desc">The format of the audio data to play.</param>
		/// <param name="runLoop">The run loop on which <see cref="BufferCompleted" /> is raised, or <see langword="null" /> to use an internal thread.</param>
		/// <param name="runMode">The run loop mode, or <see langword="null" /> to use the common modes.</param>
		/// <exception cref="AudioQueueException">The native audio queue could not be created.</exception>
		public OutputAudioQueue (AudioStreamBasicDescription desc, CFRunLoop? runLoop, CFString? runMode)
			: this (in desc, runLoop, runMode)
		{
		}

		/// <summary>Creates a playback audio queue with the specified run loop for buffer notifications.</summary>
		/// <param name="desc">The format of the audio data to play.</param>
		/// <param name="runLoop">The run loop on which <see cref="BufferCompleted" /> is raised, or <see langword="null" /> to use an internal thread.</param>
		/// <param name="runMode">The run loop mode, or <see langword="null" /> to use the common modes.</param>
		/// <exception cref="AudioQueueException">The native audio queue could not be created.</exception>
		public OutputAudioQueue (in AudioStreamBasicDescription desc, CFRunLoop? runLoop, CFString? runMode)
		{
			IntPtr h;
			GCHandle gch = GCHandle.Alloc (this);

			OSStatus code = 0;
			unsafe {
				fixed (AudioStreamBasicDescription* descPtr = &desc) {
					code = AudioQueueNewOutput (descPtr,
						&output_callback,
						GCHandle.ToIntPtr (gch),
						runLoop.GetHandle (),
						runMode.GetHandle (), 0, &h);
					GC.KeepAlive (runLoop);
					GC.KeepAlive (runMode);
				}
			}

			if (code != 0) {
				gch.Free ();
				throw new AudioQueueException (code);
			}

			this.gch = gch;
			handle = h;
		}

		[DllImport (Constants.AudioToolboxLibrary, EntryPoint = "AudioQueueSetOfflineRenderFormat")]
		extern static AudioQueueStatus AudioQueueSetOfflineRenderFormat2 (IntPtr aq, IntPtr format, IntPtr layout);

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static AudioQueueStatus AudioQueueSetOfflineRenderFormat (IntPtr aq, AudioStreamBasicDescription* format, IntPtr layout);

		/// <summary>Enables offline rendering with the specified audio format and optional channel layout.</summary>
		/// <param name="desc">The audio format to use for offline rendering.</param>
		/// <param name="layout">The channel layout to use, or <see langword="null" /> for the default layout.</param>
		/// <returns><see cref="AudioQueueStatus.Ok" /> on success, or an error code.</returns>
		public AudioQueueStatus SetOfflineRenderFormat (AudioStreamBasicDescription desc, AudioChannelLayout layout)
		{
			return SetOfflineRenderFormat (in desc, layout);
		}

		/// <summary>Enables offline rendering with the specified audio format and optional channel layout.</summary>
		/// <param name="desc">The audio format to use for offline rendering.</param>
		/// <param name="layout">The channel layout to use, or <see langword="null" /> for the default layout.</param>
		/// <returns><see cref="AudioQueueStatus.Ok" /> on success, or an error code.</returns>
		public AudioQueueStatus SetOfflineRenderFormat (in AudioStreamBasicDescription desc, AudioChannelLayout layout)
		{
			int size;
			var h = layout is null ? IntPtr.Zero : layout.ToBlock (out size);
			try {
				unsafe {
					fixed (AudioStreamBasicDescription* descPtr = &desc)
						return AudioQueueSetOfflineRenderFormat (handle, descPtr, h);
				}
			} finally {
				Marshal.FreeHGlobal (h);
			}
		}

		/// <summary>Disables the offline renderer.</summary>
		///         <returns>AudioQueueStatus.Ok on success, otherwise the error. </returns>
		///         <remarks>
		///         </remarks>
		public AudioQueueStatus DisableOfflineRender ()
		{
			return AudioQueueSetOfflineRenderFormat2 (handle, IntPtr.Zero, IntPtr.Zero);
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		extern unsafe static AudioQueueStatus AudioQueueOfflineRender (IntPtr aq, AudioTimeStamp* stamp, AudioQueueBuffer* buffer, int frames);

		/// <param name="timeStamp">The timestamp of the first frame to render.</param>
		///         <param name="audioQueueBuffer">The audio queue buffer to render to.</param>
		///         <param name="frameCount">The number of frames to render.</param>
		///         <summary>Writes audio data to an audio buffer, instead of to a device.</summary>
		///         <returns>AudioQueueStatus.Ok on success, otherwise the error. </returns>
		///         <remarks>
		///         </remarks>
		public unsafe AudioQueueStatus RenderOffline (double timeStamp, AudioQueueBuffer* audioQueueBuffer, int frameCount)
		{
			if (audioQueueBuffer is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (audioQueueBuffer));

			var stamp = new AudioTimeStamp () {
				SampleTime = timeStamp,
				Flags = AudioTimeStamp.AtsFlags.SampleTimeValid,
			};
			return AudioQueueOfflineRender (handle, &stamp, audioQueueBuffer, frameCount);
		}
	}

	/// <summary>An Input Audio Queue, used for audio capturing and recording.</summary>
	///     <remarks>
	///
	///       To receive input completed notifications, you can either hook up
	///       to the C# event InputCompleted or you can subclass and override the 
	///       OnInputCompleted method.   They serve the same purpose.
	///
	///     </remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class InputAudioQueue : AudioQueue {
		[UnmanagedCallersOnly]
		unsafe static void input_callback (IntPtr userData, IntPtr AQ, IntPtr audioQueueBuffer,
						AudioTimeStamp* startTime, int descriptors, IntPtr inPacketDesc)
		{
			GCHandle gch = GCHandle.FromIntPtr (userData);
			var aq = gch.Target as InputAudioQueue;

			aq!.OnInputCompleted (audioQueueBuffer, *startTime, AudioFile.PacketDescriptionFrom (descriptors, inPacketDesc));
		}

		/// <summary>Raised when the input audio queue has captured audio into a buffer, making the recorded samples available for processing.</summary>
		/// <remarks>The filled buffer, capture time stamp, and packet descriptions are provided in the event arguments. Handlers typically consume the recorded audio and re-enqueue the buffer to continue recording.</remarks>
		public event EventHandler<InputCompletedEventArgs>? InputCompleted;
		/// <param name="audioQueueBuffer">.</param>
		///         <param name="timeStamp">To be added.</param>
		///         <param name="packetDescriptions">To be added.</param>
		///         <summary>Method invoked .</summary>
		///         <remarks>
		///           <para>
		/// 	    This method is invoked when the audio system has
		/// 	    completely filled one of the buffers with audio data.  You
		/// 	    would override this method to process the data, to either
		/// 	    save the raw bytes to disk, encode them using the <see cref="AudioToolbox.AudioFile" /> or do some
		/// 	    real-time processing with the audio packets.  
		/// 	  </para>
		///           <para>
		/// 	    If you override this method, you do not necessarily
		/// 	    need to call base.OnInputComplete (audioQueueBuffer,
		/// 	    timeStamp, packetDescriptions) unless you are interested in
		/// 	    raising the C# events to potential consumers of your class.
		/// 	  </para>
		///         </remarks>
		protected virtual void OnInputCompleted (IntPtr audioQueueBuffer, AudioTimeStamp timeStamp, AudioStreamPacketDescription []? packetDescriptions)
		{
			var h = InputCompleted;
			if (h is not null)
				h (this, new InputCompletedEventArgs (audioQueueBuffer, timeStamp, packetDescriptions));
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		extern unsafe static OSStatus AudioQueueNewInput (
			AudioStreamBasicDescription* format,
			delegate* unmanaged<IntPtr, IntPtr, IntPtr, AudioTimeStamp*, int, IntPtr, void> callback,
			IntPtr inUserData,
			IntPtr cfrunLoop_inCallbackRunLoop,
			IntPtr cfstringref_inCallbackRunLoopMode,
			UInt32 inFlags,
			IntPtr* audioQueue);

		/// <summary>Creates a recording audio queue that delivers buffer notifications on an internal thread.</summary>
		/// <param name="desc">The format of the recorded audio data.</param>
		/// <exception cref="AudioQueueException">The native audio queue could not be created.</exception>
		public InputAudioQueue (AudioStreamBasicDescription desc)
		 : this (in desc)
		{
		}

		/// <summary>Creates a recording audio queue that delivers buffer notifications on an internal thread.</summary>
		/// <param name="desc">The format of the recorded audio data.</param>
		/// <exception cref="AudioQueueException">The native audio queue could not be created.</exception>
		public InputAudioQueue (in AudioStreamBasicDescription desc)
		 : this (in desc, null, null)
		{
		}

		/// <summary>Creates a recording audio queue with the specified run loop for buffer notifications.</summary>
		/// <param name="desc">The format of the recorded audio data.</param>
		/// <param name="runLoop">The run loop on which <see cref="InputCompleted" /> is raised, or <see langword="null" /> to use an internal thread.</param>
		/// <param name="runMode">The run loop mode, or <see langword="null" /> to use the common modes.</param>
		/// <exception cref="AudioQueueException">The native audio queue could not be created.</exception>
		public InputAudioQueue (AudioStreamBasicDescription desc, CFRunLoop? runLoop, string? runMode)
			: this (in desc, runLoop, runMode)
		{
		}

		/// <summary>Creates a recording audio queue with the specified run loop for buffer notifications.</summary>
		/// <param name="desc">The format of the recorded audio data.</param>
		/// <param name="runLoop">The run loop on which <see cref="InputCompleted" /> is raised, or <see langword="null" /> to use an internal thread.</param>
		/// <param name="runMode">The run loop mode, or <see langword="null" /> to use the common modes.</param>
		/// <exception cref="AudioQueueException">The native audio queue could not be created.</exception>
		public InputAudioQueue (in AudioStreamBasicDescription desc, CFRunLoop? runLoop, string? runMode)
		{
			IntPtr h;
			GCHandle mygch = GCHandle.Alloc (this);
			CFString? s = runMode is null ? null : new CFString (runMode);

			OSStatus code = 0;
			unsafe {
				fixed (AudioStreamBasicDescription* descPtr = &desc) {
					code = AudioQueueNewInput (descPtr, &input_callback, GCHandle.ToIntPtr (mygch),
						runLoop.GetHandle (), s.GetHandle (),
						0, &h);
					GC.KeepAlive (runLoop);
					GC.KeepAlive (s);
				}
			}
			if (s is not null)
				s.Dispose ();

			if (code == 0) {
				handle = h;
				gch = mygch;
				return;
			}
			mygch.Free ();
			throw new AudioQueueException (code);
		}

		/// <param name="buffer">The buffer to add.</param>
		///         <summary>Adds the specified buffer to the queue.</summary>
		///         <returns>Status code</returns>
		///         <remarks>This is equivalent to calling EnqueueBuffer with an empty AudioStreamPacketDescription (for example, for constant bit rates, or while recording).</remarks>
		public unsafe AudioQueueStatus EnqueueBuffer (AudioQueueBuffer* buffer)
		{
			return AudioQueueEnqueueBuffer (handle, buffer, 0, null);
		}
	}

	/// <summary>Objects used to track audio queue timelines</summary>
	///     <remarks>
	///       <para>
	/// 	This object is used to track discontinuities in the Audio Queue's audio.   
	///       </para>
	///       <para>
	/// 	You create these objects by calling <see cref="AudioToolbox.AudioQueue.CreateTimeline" />
	/// 	method and use them to probe audio discontinuities by calling
	/// 	the <see cref="AudioToolbox.AudioQueue.GetCurrentTime(AudioToolbox.AudioQueueTimeline,ref AudioToolbox.AudioTimeStamp,ref System.Boolean)" />
	/// 	method.
	///       </para>
	///     </remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class AudioQueueTimeline : IDisposable {
		/// <summary>Handle to the underlying C timeline object.</summary>
		///         <remarks>
		///         </remarks>
		internal protected IntPtr timelineHandle;
		/// <summary>The handle to the underlying C queue.</summary>
		///         <remarks>
		///         </remarks>
		internal protected IntPtr queueHandle;

		internal AudioQueueTimeline (IntPtr queueHandle, IntPtr timelineHandle)
		{
			this.queueHandle = queueHandle;
			this.timelineHandle = timelineHandle;
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		extern static AudioQueueStatus AudioQueueDisposeTimeline (IntPtr AQ, IntPtr timeline);

		/// <summary>Releases the resources used by the AudioQueueTimeline object.</summary>
		///         <remarks>
		///           <para>The Dispose method releases the resources used by the AudioQueueTimeline class.</para>
		///           <para>Calling the Dispose method when the application is finished using the AudioQueueTimeline ensures that all external resources used by this managed object are released as soon as possible.  Once developers have invoked the Dispose method, the object is no longer useful and developers should no longer make any calls to it.  For more information on releasing resources see ``Cleaning up Unmananaged Resources'' at https://msdn.microsoft.com/en-us/library/498928w2.aspx</para>
		///         </remarks>
		public void Dispose ()
		{
			Dispose (true);
		}

		/// <include file="../../docs/api/AudioToolbox/AudioQueueTimeline.xml" path="/Documentation/Docs[@DocId='M:AudioToolbox.AudioQueueTimeline.Dispose(System.Boolean)']/*" />
		protected virtual void Dispose (bool disposing)
		{
			if (timelineHandle != IntPtr.Zero) {
				AudioQueueDisposeTimeline (queueHandle, timelineHandle);
				timelineHandle = IntPtr.Zero;
			}
			GC.SuppressFinalize (this);
		}

		~AudioQueueTimeline ()
		{
			Dispose (false);
		}
	}
}
