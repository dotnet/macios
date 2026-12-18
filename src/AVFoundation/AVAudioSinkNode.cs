using System.ComponentModel;

using AudioToolbox;

namespace AVFoundation {
	/// <summary>Receives audio data from an <see cref="AVAudioSinkNode" />.</summary>
	/// <param name="timestamp">The time of the first frame in <paramref name="inputData" />.</param>
	/// <param name="frameCount">The number of audio frames in <paramref name="inputData" />.</param>
	/// <param name="inputData">The buffers containing the input audio. Use these buffers only during the callback. Assigning a different value to this parameter does not replace the input buffers.</param>
	/// <returns>An OSStatus code: zero for success, or an error code.</returns>
	/// <remarks>Treat the timestamp and input audio as read-only. When rendering in realtime, the callback must not block.</remarks>
#if XAMCORE_5_0
	public delegate int AVAudioSinkNodeReceiverHandler (in AudioTimeStamp timestamp, uint frameCount, AudioBuffers inputData);
#else
	public delegate int AVAudioSinkNodeReceiverHandler (AudioTimeStamp timestamp, uint frameCount, ref AudioBuffers inputData);
	/// <summary>Receives audio data from an <see cref="AVAudioSinkNode" />.</summary>
	/// <param name="timestamp">The time of the first frame in <paramref name="inputData" />.</param>
	/// <param name="frameCount">The number of audio frames in <paramref name="inputData" />.</param>
	/// <param name="inputData">The buffers containing the input audio. Use these buffers only during the callback.</param>
	/// <returns>An OSStatus code: zero for success, or an error code.</returns>
	/// <remarks>Treat the timestamp and input audio as read-only. When rendering in realtime, the callback must not block.</remarks>
	public delegate int AVAudioSinkNodeReceiverHandler2 (AudioTimeStamp timestamp, uint frameCount, AudioBuffers inputData);
#endif // XAMCORE_5_0

	public partial class AVAudioSinkNode {
		/// <summary>Creates an <see cref="AVAudioSinkNode" /> with a realtime-safe receiver block to receive audio data from the input.</summary>
		/// <param name="receiverHandler">The realtime-safe callback that receives audio data from the input. It is called on the realtime thread, so it must be handled in a thread-safe manner and must not make any blocking calls.</param>
		/// <returns>A new <see cref="AVAudioSinkNode" />.</returns>
		/// <remarks>This is the preferred way to create an <see cref="AVAudioSinkNode" />.</remarks>
		[SupportedOSPlatform ("ios27.0")]
		[SupportedOSPlatform ("tvos27.0")]
		[SupportedOSPlatform ("macos27.0")]
		[SupportedOSPlatform ("maccatalyst27.0")]
#if XAMCORE_5_0
		public static AVAudioSinkNode CreateRealtimeSafe (AVAudioSinkNodeReceiverHandler receiverHandler)
#else
		public static AVAudioSinkNode CreateRealtimeSafe (AVAudioSinkNodeReceiverHandler2 receiverHandler)
#endif
			=> new AVAudioSinkNode (GetHandler (receiverHandler), realtimeSafe: true);

		AVAudioSinkNode (AVAudioSinkNodeReceiverHandlerRaw receiverHandler, bool realtimeSafe)
			: base (NSObjectFlag.Empty)
		{
			InitializeHandle (_InitWithRealtimeSafeReceiverBlock (receiverHandler), "initWithRealtimeSafeReceiverBlock:");
		}

#if !XAMCORE_5_0
		[EditorBrowsable (EditorBrowsableState.Never)]
		[Obsolete ("Use the overload that takes a delegate that does not take a 'ref AudioBuffers' instead. Assigning a value to the 'inputData' parameter in the callback has no effect.")]
#endif // !XAMCORE_5_0
		public AVAudioSinkNode (AVAudioSinkNodeReceiverHandler receiverHandler)
			: this (GetHandler (receiverHandler))
		{
		}

#if !XAMCORE_5_0
		public AVAudioSinkNode (AVAudioSinkNodeReceiverHandler2 receiverHandler)
			: this (GetHandler (receiverHandler))
		{
		}
#endif // !XAMCORE_5_0

		static AVAudioSinkNodeReceiverHandlerRaw GetHandler (AVAudioSinkNodeReceiverHandler receiverHandler)
		{
			AVAudioSinkNodeReceiverHandlerRaw rv = (timestamp, frameCount, inputData) => {
				unsafe {
					var abuffers = new AudioBuffers (inputData);
#if XAMCORE_5_0
					return receiverHandler (in *(AudioTimeStamp*) timestamp, frameCount, abuffers);
#else
					var ts = *(AudioTimeStamp*) timestamp;
					return receiverHandler (ts, frameCount, ref abuffers);
#endif // XAMCORE_5_0
				}
			};
			return rv;
		}

#if !XAMCORE_5_0
		static AVAudioSinkNodeReceiverHandlerRaw GetHandler (AVAudioSinkNodeReceiverHandler2 receiverHandler)
		{
			AVAudioSinkNodeReceiverHandlerRaw rv = (timestamp, frameCount, inputData) => {
				unsafe {
					var ts = *(AudioTimeStamp*) timestamp;
					var abuffers = new AudioBuffers (inputData);
					return receiverHandler (ts, frameCount, abuffers);
				}
			};
			return rv;
		}
#endif // !XAMCORE_5_0
	}
}
