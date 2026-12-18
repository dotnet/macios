//
// MusicPlayer.cs: Bindings to the AudioToolbox's MusicPlayers APIs
//
// Authors:
//   Miguel de Icaza
//
// Copyright 2012-2014 Xamarin Inc.
//
//

#nullable enable

using System.Runtime.CompilerServices;

namespace AudioToolbox {

	// untyped enum (used as an OSStatus in the API) -> MusicPlayer.h
	/// <summary>An enumeration whose values describe the status of a <see cref="AudioToolbox.MusicPlayer" />.</summary>
	public enum MusicPlayerStatus {
		/// <summary>The operation succeeded.</summary>
		Success = 0,
		/// <summary>The operation does not support the sequence's time base.</summary>
		InvalidSequenceType = -10846,
		/// <summary>The track index is out of range.</summary>
		TrackIndexError = -10859,
		/// <summary>The requested track was not found in the sequence.</summary>
		TrackNotFound = -10858,
		/// <summary>The event iterator has reached the end of the track.</summary>
		EndOfTrack = -10857,
		/// <summary>The event iterator has reached the start of the track.</summary>
		StartOfTrack = -10856,
		/// <summary>The specified playback destination is invalid for the track.</summary>
		IllegalTrackDestination = -10855,
		/// <summary>No music sequence is assigned to the player.</summary>
		NoSequence = -10854,
		/// <summary>The event type is invalid for the operation.</summary>
		InvalidEventType = -10853,
		/// <summary>The player's current state does not allow the operation.</summary>
		InvalidPlayerState = -10852,
		/// <summary>The operation cannot be performed in the current context.</summary>
		CannotDoInCurrentContext = -10863,
		/// <summary>No playback destination is assigned to the track.</summary>
		NoTrackDestination = -66720,
	}

	// typedef UInt32 -> MusicPlayer.h
	/// <summary>An enumeration whose values describe various music event types.</summary>
	public enum MusicEventType : uint {
		/// <summary>No event.</summary>
		Null,
		/// <summary>A non-MIDI note with a variable number of arguments.</summary>
		ExtendedNote = 1,
		/// <summary>A tempo change expressed in beats per minute.</summary>
		ExtendedTempo = 3,
		/// <summary>An event containing application-defined data.</summary>
		User = 4,
		/// <summary>A Standard MIDI File meta-event.</summary>
		Meta = 5,
		/// <summary>A MIDI note-on event with a duration that determines when the note ends.</summary>
		MidiNoteMessage = 6,
		/// <summary>A MIDI channel message other than note-on or note-off.</summary>
		MidiChannelMessage = 7,
		/// <summary>Raw MIDI system-exclusive data.</summary>
		MidiRawData = 8,
		/// <summary>An event specifying a value for an audio unit parameter.</summary>
		Parameter = 9,
		/// <summary>An event containing an audio unit's user preset dictionary.</summary>
		AUPreset = 10,
	}

	// typedef UInt32 -> MusicPlayer.h
	/// <summary>An enumeration that specifies the <c>loadFlags</c> values in the <see cref="AudioToolbox.MusicSequence.LoadData(Foundation.NSData,AudioToolbox.MusicSequenceFileTypeID,AudioToolbox.MusicSequenceLoadFlags)" /> and <see cref="AudioToolbox.MusicSequence.LoadFile(Foundation.NSUrl,AudioToolbox.MusicSequenceFileTypeID,AudioToolbox.MusicSequenceLoadFlags)" /> methods.</summary>
	[Flags]
	public enum MusicSequenceLoadFlags {
		/// <summary>Indicates that the input tracks will be preserved in the output.</summary>
		PreserveTracks = 0,
		/// <summary>Indicates that the output will contain a tempo track, a track for each SMF MIDI channel, and a track for SysEx or MetaEvents.</summary>
		ChannelsToTracks = 1 << 0,
	}

	// typedef UInt32 -> MusicPlayer.h
	/// <summary>An enumeration that specifies the type of a music sequence file.</summary>
	public enum MusicSequenceFileTypeID : uint {
		/// <summary>Indicates that the type is not specified.</summary>
		Any = 0,
		/// <summary>Indicates a MIDI file.</summary>
		Midi = 0x6d696469, // 'midi'
		/// <summary>Indicates an iMelody file.</summary>
		iMelody = 0x696d656c, // 'imel'
	}

	// typedef UInt32 -> MusicPlayer.h
	/// <summary>Can be used to specify that an existing file should be erased when creating a new file. Used with the <see cref="AudioToolbox.MusicSequence.CreateFile(Foundation.NSUrl,AudioToolbox.MusicSequenceFileTypeID,AudioToolbox.MusicSequenceFileFlags,System.UInt16)" /> method.</summary>
	[Flags]
	public enum MusicSequenceFileFlags {
		/// <summary>Indicates that the existing file should not be erased.</summary>
		Default = 0,
		/// <summary>Indicates that the existing file should be erased.</summary>
		EraseFile = 1,
	}


	/// <summary>An object that plays a <see cref="AudioToolbox.MusicSequence" />.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	// MusicPlayer.h
	public class MusicPlayer : DisposableObject, ICreatableNativeObject<MusicPlayer> {
		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static /* OSStatus */ MusicPlayerStatus NewMusicPlayer (/* MusicPlayer* */ IntPtr* outPlayer);

		[DllImport (Constants.AudioToolboxLibrary)]
		extern static /* OSStatus */ MusicPlayerStatus DisposeMusicPlayer (/* MusicPlayer */ IntPtr inPlayer);

		static MusicPlayer ICreatableNativeObject<MusicPlayer>.Create (NativeHandle handle, bool owns) => new MusicPlayer (handle, owns);

		MusicPlayer (NativeHandle handle, bool owns)
			: base (handle, owns)
		{
		}

		/// <inheritdoc />
		protected override void Dispose (bool disposing)
		{
			currentSequence = null;
			if (Owns && Handle != IntPtr.Zero)
				DisposeMusicPlayer (Handle);
			base.Dispose (disposing);
		}

		unsafe static IntPtr Create ()
		{
			IntPtr handle;
			var result = NewMusicPlayer (&handle);
			if (result == MusicPlayerStatus.Success)
				return handle;
			throw new Exception ("Unable to create MusicPlayer: " + result);
		}

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public MusicPlayer ()
			: base (Create (), true)
		{
		}

		/// <param name="OSstatus">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		static public MusicPlayer? Create (out MusicPlayerStatus OSstatus)
		{
			IntPtr handle;
			unsafe {
				OSstatus = NewMusicPlayer (&handle);
			}
			if (OSstatus == 0)
				return new MusicPlayer (handle, true);
			return null;
		}

		MusicSequence? currentSequence;
#if !COREBUILD
		// note: MusicTimeStamp -> Float64

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static /* OSStatus */ MusicPlayerStatus MusicPlayerGetTime (/* MusicPlayer */ IntPtr inPlayer, /* MusicTimeStamp* */ double* outTime);

		[DllImport (Constants.AudioToolboxLibrary)]
		extern static /* OSStatus */ MusicPlayerStatus MusicPlayerSetTime (/* MusicPlayer */ IntPtr inPlayer, /* MusicTimeStamp* */ double inTime);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public double Time {
			get {
				double time;
				unsafe {
					MusicPlayerGetTime (Handle, &time);
				}
				return time;
			}
			set {
				MusicPlayerSetTime (Handle, value);
			}
		}

		public MusicPlayerStatus GetTime (out double time)
		{
			time = 0;
			unsafe {
				fixed (double* timePtr = &time)
					return MusicPlayerGetTime (Handle, timePtr);
			}
		}

		public MusicPlayerStatus SetTime (double time)
		{
			return MusicPlayerSetTime (Handle, time);
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		extern static /* OSStatus */ MusicPlayerStatus MusicPlayerPreroll (/* MusicPlayer */ IntPtr inPlayer);

		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public MusicPlayerStatus Preroll ()
		{
			return MusicPlayerPreroll (Handle);
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		extern static /* OSStatus */ MusicPlayerStatus MusicPlayerStart (/* MusicPlayer */ IntPtr inPlayer);

		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public MusicPlayerStatus Start ()
		{
			return MusicPlayerStart (Handle);
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		extern static /* OSStatus */ MusicPlayerStatus MusicPlayerStop (/* MusicPlayer */ IntPtr inPlayer);

		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public MusicPlayerStatus Stop ()
		{
			return MusicPlayerStop (Handle);
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static /* OSStatus */ MusicPlayerStatus MusicPlayerIsPlaying (/* MusicPlayer */ IntPtr inPlayer, /* Boolean* */ byte* outIsPlaying);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public bool IsPlaying {
			get {
				byte res;
				unsafe {
					MusicPlayerIsPlaying (Handle, &res);
				}
				return res != 0;
			}
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		extern static /* OSStatus */ MusicPlayerStatus MusicPlayerSetPlayRateScalar (/* MusicPlayer */ IntPtr inPlayer, /* Float64 */ double inScaleRate);

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static /* OSStatus */ MusicPlayerStatus MusicPlayerGetPlayRateScalar (/* MusicPlayer */ IntPtr inPlayer, /* Float64* */ double* outScaleRate);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public double PlayRateScalar {
			get {
				double rate;
				unsafe {
					MusicPlayerGetPlayRateScalar (Handle, &rate);
				}
				return rate;
			}
			set {
				MusicPlayerSetPlayRateScalar (Handle, value);
			}
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static /* OSStatus */ MusicPlayerStatus MusicPlayerGetHostTimeForBeats (/* MusicPlayer */ IntPtr inPlayer, /* MusicTimeStamp */ double inBeats, /* UInt64* */ long* outHostTime);

		/// <param name="beats">To be added.</param>
		///         <param name="hostTime">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public MusicPlayerStatus GetHostTimeForBeats (double beats, out long hostTime)
		{
			hostTime = 0;
			unsafe {
				fixed (long* hostTimePtr = &hostTime) {
					return MusicPlayerGetHostTimeForBeats (Handle, beats, hostTimePtr);
				}
			}
		}

		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static /* OSStatus */ MusicPlayerStatus MusicPlayerGetBeatsForHostTime (/* MusicPlayer */ IntPtr inPlayer, /* UInt64 */ long inHostTime, /* MusicTimeStamp* */ double* outBeats);

		/// <param name="hostTime">To be added.</param>
		///         <param name="beats">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public MusicPlayerStatus GetBeatsForHostTime (long hostTime, out double beats)
		{
			beats = 0;
			unsafe {
				fixed (double* beatsPtr = &beats) {
					return MusicPlayerGetBeatsForHostTime (Handle, hostTime, beatsPtr);
				}
			}
		}


		[DllImport (Constants.AudioToolboxLibrary)]
		unsafe extern static /* OSStatus */ MusicPlayerStatus MusicPlayerGetSequence (/* MusicPlayer */ IntPtr inPlayer, /* MusicSequence* */ IntPtr* outSequence);

		[DllImport (Constants.AudioToolboxLibrary)]
		extern static /* OSStatus */ MusicPlayerStatus MusicPlayerSetSequence (/* MusicPlayer */ IntPtr inPlayer, IntPtr inSequence);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public MusicSequence? MusicSequence {
			get {
				IntPtr seqHandle;
				unsafe {
					if (MusicPlayerGetSequence (Handle, &seqHandle) == MusicPlayerStatus.Success)
						return MusicSequence.Lookup (seqHandle);
				}

				return null;
			}
			set {
				currentSequence = value;
				MusicPlayerSetSequence (Handle, value.GetHandle ());
				GC.KeepAlive (value);
			}
		}
#endif
	}
}
