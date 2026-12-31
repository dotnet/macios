#if HAS_MEDIATOOLBOX
//
// MTAudioProcessingTap.cs: Type wrapper for MTAudioProcessingTap
//
// Authors:
//   Marek Safar (marek.safar@gmail.com)
//
// Copyright 2012-2014, Xamarin Inc.
//
// The class can be either constructed from a string (from user code)
// or from a handle (from iphone-sharp.dll internal calls).  This
// delays the creation of the actual managed string until actually
// required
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

using System.Runtime.CompilerServices;
using System.Collections.Generic;
using CoreFoundation;
using AudioToolbox;
using CoreMedia;

namespace MediaToolbox {
	/// <summary>Holds the state for an audio processing tap.</summary>
	///     <remarks>To be added.</remarks>
	public class MTAudioProcessingTap : NativeObject {
#if !COREBUILD
		delegate void Action_IntPtr (IntPtr arg);

		// MTAudioProcessingTapCallbacks
		[StructLayout (LayoutKind.Sequential, Pack = 1)]
		unsafe struct Callbacks {
#pragma warning disable 169
			/* int */
			int version; // kMTAudioProcessingTapCallbacksVersion_0 == 0
			public /* void* */ IntPtr clientInfo;
			public /* MTAudioProcessingTapInitCallback */ delegate* unmanaged<IntPtr, IntPtr, void**, void> init;
			public /* MTAudioProcessingTapFinalizeCallback */ delegate* unmanaged<IntPtr, void> finalize;
			public /* MTAudioProcessingTapPrepareCallback */ delegate* unmanaged<IntPtr, IntPtr, AudioStreamBasicDescription*, void> prepare;
			public /* MTAudioProcessingTapUnprepareCallback */ delegate* unmanaged<IntPtr, void> unprepare;
			public /* MTAudioProcessingTapProcessCallback */ delegate* unmanaged<IntPtr, IntPtr, MTAudioProcessingTapFlags, IntPtr, IntPtr*, MTAudioProcessingTapFlags*, void> process;
#pragma warning restore 169
		}

		// MTAudioProcessingTapInitCallback
		unsafe delegate void MTAudioProcessingTapInitCallbackProxy (/* MTAudioProcessingTapRef */ IntPtr tap, /* void* */ IntPtr clientInfo, /* void** */ out void* tapStorageOut);

		delegate void MTAudioProcessingTapProcessCallbackProxy (/* MTAudioProcessingTapRef */ IntPtr tap,
			IntPtr numberFrames, MTAudioProcessingTapFlags flags, /* AudioBufferList* */ IntPtr bufferListInOut,
			out IntPtr numberFramesOut, out MTAudioProcessingTapFlags flagsOut);

		delegate void MTAudioProcessingTapPrepareCallbackProxy (/* MTAudioProcessingTapRef */ IntPtr tap, IntPtr maxFrames, ref AudioStreamBasicDescription processingFormat);

		static readonly Dictionary<IntPtr, MTAudioProcessingTap> handles = new Dictionary<IntPtr, MTAudioProcessingTap> (Runtime.IntPtrEqualityComparer);

		MTAudioProcessingTapCallbacks callbacks;

		internal static MTAudioProcessingTap? FromHandle (IntPtr handle, bool owns)
		{
			lock (handles) {
				if (handles.TryGetValue (handle, out var ret))
					return ret;
				return null;
			}
		}

		[DllImport (Constants.MediaToolboxLibrary)]
		unsafe extern static /* OSStatus */ MTAudioProcessingTapError MTAudioProcessingTapCreate (
			/* CFAllocatorRef*/ IntPtr allocator,
			/* const MTAudioProcessingTapCallbacks* */ Callbacks* callbacks,
			MTAudioProcessingTapCreationFlags flags,
			/* MTAudioProcessingTapRef* */ IntPtr* tapOut);

		[SupportedOSPlatform ("ios27.0")]
		[SupportedOSPlatform ("tvos27.0")]
		[SupportedOSPlatform ("macos27.0")]
		[SupportedOSPlatform ("maccatalyst27.0")]
		[DllImport (Constants.MediaToolboxLibrary)]
		unsafe extern static /* OSStatus */ MTAudioProcessingTapError MTAudioProcessingTapCreateWithPreferredFormat (
			/* CFAllocatorRef*/ IntPtr allocator,
			/* const MTAudioProcessingTapCallbacks* */ Callbacks* callbacks,
			MTAudioProcessingTapCreationFlags flags,
			/* CMAudioFormatDescriptionRef */ IntPtr preferredFormat,
			/* MTAudioProcessingTapRef* */ IntPtr* tapOut);

		static Callbacks CreateCallbacks (MTAudioProcessingTapCallbacks callbacks, MTAudioProcessingTapCreationFlags flags)
		{
			if (callbacks is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (callbacks));

			const MTAudioProcessingTapCreationFlags all_flags = MTAudioProcessingTapCreationFlags.PreEffects | MTAudioProcessingTapCreationFlags.PostEffects;
			if ((flags & all_flags) == all_flags)
				throw new ArgumentException ("Only one effect type can be set");

			var c = new Callbacks ();
			unsafe {
				if (callbacks.Initialize is not null)
					c.init = &InitializeProxy;
				if (callbacks.Finalize is not null)
					c.finalize = &FinalizeProxy;
				if (callbacks.Prepare is not null)
					c.prepare = &PrepareProxy;
				if (callbacks.Unprepare is not null)
					c.unprepare = &UnprepareProxy;
				c.process = &ProcessProxy;
			}
			return c;
		}

		void CompleteInitialization (MTAudioProcessingTapError result, IntPtr handle)
		{
			if (result != 0)
				throw new ArgumentException (result.ToString ());

			InitializeHandle (handle);

			lock (handles)
				handles [handle] = this;
		}

		/// <param name="callbacks">To be added.</param>
		///         <param name="flags">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public MTAudioProcessingTap (MTAudioProcessingTapCallbacks callbacks, MTAudioProcessingTapCreationFlags flags)
		{
			var c = CreateCallbacks (callbacks, flags);
			this.callbacks = callbacks;

			// a GCHandle is needed because we do not have an handle before calling MTAudioProcessingTapCreate
			// and that will call the InitializeProxy. So using this (short-lived) GCHandle allow us to find back the
			// original managed instance
			var gch = GCHandle.Alloc (this);
			c.clientInfo = (IntPtr) gch;

			IntPtr handle;
			MTAudioProcessingTapError res;
			try {
				unsafe {
					res = MTAudioProcessingTapCreate (IntPtr.Zero, &c, flags, &handle);
				}
			} finally {
				// we won't need the GCHandle after the Create call
				gch.Free ();
			}

			CompleteInitialization (res, handle);
		}

		/// <summary>Creates an audio processing tap with a preferred linear PCM audio format.</summary>
		/// <param name="callbacks">The callbacks the processing tap invokes.</param>
		/// <param name="flags">Whether the tap processes audio before or after other effects.</param>
		/// <param name="preferredFormat">The preferred linear PCM format, or <see langword="null" /> to let the system choose the format. Formats with more than two channels must include a channel layout.</param>
		/// <remarks>The actual processing format can differ in numeric type, interleaving, and sample size. Use the format supplied to the prepare callback when configuring any required conversions.</remarks>
		[SupportedOSPlatform ("ios27.0")]
		[SupportedOSPlatform ("tvos27.0")]
		[SupportedOSPlatform ("macos27.0")]
		[SupportedOSPlatform ("maccatalyst27.0")]
		public MTAudioProcessingTap (MTAudioProcessingTapCallbacks callbacks, MTAudioProcessingTapCreationFlags flags, CMAudioFormatDescription? preferredFormat)
		{
			var c = CreateCallbacks (callbacks, flags);
			this.callbacks = callbacks;

			var gch = GCHandle.Alloc (this);
			c.clientInfo = (IntPtr) gch;

			IntPtr handle;
			MTAudioProcessingTapError res;
			try {
				unsafe {
					res = MTAudioProcessingTapCreateWithPreferredFormat (IntPtr.Zero, &c, flags, preferredFormat.GetHandle (), &handle);
					GC.KeepAlive (preferredFormat);
				}
			} finally {
				gch.Free ();
			}

			CompleteInitialization (res, handle);
		}

		/// <inheritdoc />
		protected override void Dispose (bool disposing)
		{
			if (Handle != IntPtr.Zero) {
				lock (handles)
					handles.Remove (Handle);
			}
			base.Dispose (disposing);
		}

		[DllImport (Constants.MediaToolboxLibrary)]
		unsafe extern static void* MTAudioProcessingTapGetStorage (/* MTAudioProcessingTapRef */ IntPtr tap);

		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public unsafe void* GetStorage ()
		{
			return MTAudioProcessingTapGetStorage (Handle);
		}

		[DllImport (Constants.MediaToolboxLibrary)]
		unsafe extern static /* OSStatus */ MTAudioProcessingTapError MTAudioProcessingTapGetSourceAudio (
			/* MTAudioProcessingTapRef */ IntPtr tap, IntPtr numberFrames,
			/* AudioBufferList* */ IntPtr bufferListInOut,
			MTAudioProcessingTapFlags* flagsOut, CMTimeRange* timeRangeOut, IntPtr* numberFramesOut);

		public MTAudioProcessingTapError GetSourceAudio (nint frames, AudioBuffers bufferList, out MTAudioProcessingTapFlags flags, out CMTimeRange timeRange, out nint framesProvided)
		{
			if (bufferList is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (bufferList));

			IntPtr result;
			MTAudioProcessingTapError r;
			flags = default;
			timeRange = default;
			unsafe {
				fixed (MTAudioProcessingTapFlags* flagsPtr = &flags) {
					fixed (CMTimeRange* timeRangePtr = &timeRange) {
						r = MTAudioProcessingTapGetSourceAudio (Handle,
								(IntPtr) frames,
								(IntPtr) bufferList,
								flagsPtr,
								timeRangePtr,
								&result);
					}
				}
			}
			framesProvided = (nint) result;
			return r;
		}


		//
		// Proxy callbacks
		//
		[UnmanagedCallersOnly]
		unsafe static void InitializeProxy (IntPtr tap, IntPtr /*void**/ clientInfo, void** tapStorage)
		{
			void* tempTapStorage = null;
			*tapStorage = tempTapStorage;
			// at this stage the handle is not yet known (or part of the `handles` dictionary
			// so we track back the managed MTAudioProcessingTap instance from the GCHandle
			var apt = (MTAudioProcessingTap?) GCHandle.FromIntPtr (clientInfo).Target;
			if (apt?.callbacks.Initialize is not null) {
				apt?.callbacks.Initialize (apt, out tempTapStorage);
				*tapStorage = tempTapStorage;
			}
		}

		[UnmanagedCallersOnly]
		static unsafe void ProcessProxy (IntPtr tap, IntPtr numberFrames, MTAudioProcessingTapFlags flags,
			IntPtr bufferList, IntPtr* numberFramesOut, MTAudioProcessingTapFlags* flagsOut)
		{
			// from here we do not have access to `clientInfo` so it's not possible to use the GCHandle to get the
			// MTAudioProcessingTap managed instance. Instead we get it from a static Dictionary
			nint numberOut;
			MTAudioProcessingTap apt;
			lock (handles)
				apt = handles [tap];
			*flagsOut = default (MTAudioProcessingTapFlags);
			*numberFramesOut = IntPtr.Zero;
			if (apt.callbacks.Processing is not null) {
				apt.callbacks.Processing (apt, (nint) numberFrames, flags, new AudioBuffers (bufferList), out numberOut, out System.Runtime.CompilerServices.Unsafe.AsRef<MTAudioProcessingTapFlags> (flagsOut));
				*numberFramesOut = (IntPtr) numberOut;
			}
		}

		[UnmanagedCallersOnly]
		static void FinalizeProxy (IntPtr tap)
		{
			MTAudioProcessingTap apt;
			lock (handles)
				apt = handles [tap];
			if (apt.callbacks.Finalize is not null)
				apt.callbacks.Finalize (apt);
		}
		[UnmanagedCallersOnly]
		static unsafe void PrepareProxy (IntPtr tap, IntPtr maxFrames, AudioStreamBasicDescription* processingFormat)
		{
			MTAudioProcessingTap apt;
			lock (handles)
				apt = handles [tap];
			if (apt.callbacks.Prepare is not null)
#if XAMCORE_5_0
				apt.callbacks.Prepare (apt, (nint) maxFrames, in System.Runtime.CompilerServices.Unsafe.AsRef<AudioStreamBasicDescription> (processingFormat));
#else
				apt.callbacks.Prepare (apt, (nint) maxFrames, ref System.Runtime.CompilerServices.Unsafe.AsRef<AudioStreamBasicDescription> (processingFormat));
#endif
		}

		[UnmanagedCallersOnly]
		static void UnprepareProxy (IntPtr tap)
		{
			MTAudioProcessingTap apt;
			lock (handles)
				apt = handles [tap];
			if (apt.callbacks.Unprepare is not null)
				apt.callbacks.Unprepare (apt);
		}
#endif // !COREBUILD
	}

	// uint32_t -> MTAudioProcessingTap.h
	/// <summary>An enumeration that specifies the flags to be used with calls to the <see cref="MediaToolbox.MTAudioProcessingTap.MTAudioProcessingTap(MediaToolbox.MTAudioProcessingTapCallbacks,MediaToolbox.MTAudioProcessingTapCreationFlags)" /> constructor.</summary>
	/// <remarks>Either <see cref="PreEffects" /> or <see cref="PostEffects" /> must be set, but not both.</remarks>
	[Flags]
	public enum MTAudioProcessingTapCreationFlags : uint {
		/// <summary>The processing tap is inserted before any effects.</summary>
		PreEffects = (1 << 0),
		/// <summary>The processing tap is inserted after any effects.</summary>
		PostEffects = (1 << 1),
	}

	// uint32_t -> MTAudioProcessingTap.h
	/// <summary>An enumeration that specifies flags to be used with the <see cref="MediaToolbox.MTAudioProcessingTap.GetSourceAudio(System.IntPtr,AudioToolbox.AudioBuffers,out MediaToolbox.MTAudioProcessingTapFlags,out CoreMedia.CMTimeRange,out System.IntPtr)" /> method, and the <see cref="MediaToolbox.MTAudioProcessingTapProcessDelegate" /> constructor.</summary>
	[Flags]
	public enum MTAudioProcessingTapFlags : uint {
		/// <summary>The source audio is the beginning of a continuous stream, for example after playback starts or resumes.</summary>
		StartOfStream = (1 << 8),
		/// <summary>The source audio is past the end of the stream. A processing tap should propagate this flag from its process callback once its processing reaches this point.</summary>
		EndOfStream = (1 << 9),
	}

	// used as OSStatus (4 bytes)
	// Not documented error codes
	/// <summary>An enumeration whose values indicate whether there was an argument error when calling the <see cref="MediaToolbox.MTAudioProcessingTap.GetSourceAudio(System.IntPtr,AudioToolbox.AudioBuffers,out MediaToolbox.MTAudioProcessingTapFlags,out CoreMedia.CMTimeRange,out System.IntPtr)" /> method.</summary>
	public enum MTAudioProcessingTapError {
		/// <summary>No error occurred.</summary>
		None = 0,
		/// <summary>An argument was invalid.</summary>
		InvalidArgument = -12780,
	}

	/// <summary>Holds the set of callbacks passed to the <see cref="MediaToolbox.MTAudioProcessingTap.MTAudioProcessingTap(MediaToolbox.MTAudioProcessingTapCallbacks,MediaToolbox.MTAudioProcessingTapCreationFlags)" /> constructor.</summary>
	///     <remarks>To be added.</remarks>
	public class MTAudioProcessingTapCallbacks {
		/// <param name="process">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public MTAudioProcessingTapCallbacks (MTAudioProcessingTapProcessDelegate process)
		{
			if (process is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (process));

			Processing = process;
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public MTAudioProcessingTapInitCallback? Initialize { get; set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Action<MTAudioProcessingTap>? Finalize { get; set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public MTAudioProcessingTapPrepareCallback? Prepare { get; set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Action<MTAudioProcessingTap>? Unprepare { get; set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public MTAudioProcessingTapProcessDelegate? Processing { get; private set; }
	}

	/// <param name="tap">To be added.</param>
	///     <param name="tapStorage">To be added.</param>
	///     <summary>The delegate to be used as <see cref="MediaToolbox.MTAudioProcessingTapCallbacks" />'s <see cref="MediaToolbox.MTAudioProcessingTapCallbacks.Initialize" /> property.</summary>
	///     <remarks>To be added.</remarks>
	public unsafe delegate void MTAudioProcessingTapInitCallback (MTAudioProcessingTap tap, out void* tapStorage);
	/// <summary>Prepares an audio processing tap for processing audio in the supplied format.</summary>
	/// <param name="tap">The tap being prepared.</param>
	/// <param name="maxFrames">The maximum number of audio frames passed to a single processing callback.</param>
	/// <param name="processingFormat">The format of the audio the tap will process. Treat this value as read-only.</param>
	/// <remarks>Assign this delegate to <see cref="MTAudioProcessingTapCallbacks.Prepare" /> to allocate resources before processing begins. Release those resources in <see cref="MTAudioProcessingTapCallbacks.Unprepare" />.</remarks>
#if XAMCORE_5_0
	public delegate void MTAudioProcessingTapPrepareCallback (MTAudioProcessingTap tap, nint maxFrames, in AudioStreamBasicDescription processingFormat);
#else
	public delegate void MTAudioProcessingTapPrepareCallback (MTAudioProcessingTap tap, nint maxFrames, ref AudioStreamBasicDescription processingFormat);
#endif

	/// <param name="tap">To be added.</param>
	///     <param name="numberFrames">To be added.</param>
	///     <param name="flags">To be added.</param>
	///     <param name="bufferList">To be added.</param>
	///     <param name="numberFramesOut">To be added.</param>
	///     <param name="flagsOut">To be added.</param>
	///     <summary>The delegate to be used as <see cref="MediaToolbox.MTAudioProcessingTapCallbacks" />'s <see cref="MediaToolbox.MTAudioProcessingTapCallbacks.Processing" /> property.</summary>
	///     <remarks>To be added.</remarks>
	public delegate void MTAudioProcessingTapProcessDelegate (MTAudioProcessingTap tap, nint numberFrames, MTAudioProcessingTapFlags flags,
								  AudioBuffers bufferList, out nint numberFramesOut, out MTAudioProcessingTapFlags flagsOut);

#if COREBUILD
	public class AudioBufferList { }
#endif
}
#endif // HAS_MEDIATOOLBOX
