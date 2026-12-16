// Copyright 2009, Novell, Inc.
// Copyright 2010, Novell, Inc.
// Copyright 2011, 2012, 2014 Xamarin Inc.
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
//
using System.ComponentModel;

namespace AVFoundation {

	/// <summary>Specifies a quality setting for audio encoding or sample rate conversion.</summary>
	[Native]
	// NSInteger - AVAudioSettings.h
	public enum AVAudioQuality : long {
		/// <summary>Minimum quality.</summary>
		Min = 0,
		/// <summary>Low quality encoding.</summary>
		Low = 0x20,
		/// <summary>Medium quality.</summary>
		Medium = 0x40,
		/// <summary>High quality encoding.</summary>
		High = 0x60,
		/// <summary>Maximum quality.</summary>
		Max = 0x7F,
	}

	/// <summary>Status flag of the export operation.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	// NSInteger - AVAssetExportSession.h
	public enum AVAssetExportSessionStatus : long {
		/// <summary>The export hasn't started, or its status is unknown.</summary>
		Unknown,
		/// <summary>The session is waiting to export more data.</summary>
		Waiting,
		/// <summary>Asset export in progress.</summary>
		Exporting,
		/// <summary>The export operation was completed.</summary>
		Completed,
		/// <summary>Asset export failed.</summary>
		Failed,
		/// <summary>The operation was cancelled.</summary>
		Cancelled,
	}

	/// <summary>An enumeration whose values specify the <see cref="AVFoundation.AVAssetReader" />'s status.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	// NSInteger - AVAssetReader.h
	public enum AVAssetReaderStatus : long {
		/// <summary>Indicates that reading has not yet begun.</summary>
		Unknown = 0,
		/// <summary>More sample buffers are ready for output.</summary>
		Reading,
		/// <summary>Reading completed successfully.</summary>
		Completed,
		/// <summary>Reading failed.</summary>
		Failed,
		/// <summary>Reading was cancelled.</summary>
		Cancelled,
	}

	/// <summary>An enumeration whose values represent the status of an <see cref="AVFoundation.AVAssetWriter" /> object.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	// NSInteger - AVAssetWriter.h
	public enum AVAssetWriterStatus : long {
		/// <summary>The state of the <see cref="AVFoundation.AVAssetWriter" /> cannot be determined.</summary>
		Unknown = 0,
		/// <summary>Assets are currently being written.</summary>
		Writing,
		/// <summary>The asset writing completed successfully.</summary>
		Completed,
		/// <summary>The asset writing failed while writing.</summary>
		Failed,
		/// <summary>The asset writing has been cancelled.</summary>
		Cancelled,
	}

	/// <summary>Video capture orientation.</summary>
	[Introduced (PlatformName.MacCatalyst, 14, 0)]
	[NoTV]
	[Native]
	// NSInteger - AVCaptureSession.h
	public enum AVCaptureVideoOrientation : long {
		/// <summary>Portrait orientation.</summary>
		Portrait = 1,
		/// <summary>Portrait, upside down.</summary>
		PortraitUpsideDown,
		/// <summary>Landscape, turned right.</summary>
		LandscapeRight,
		/// <summary>Landscape, turned left.</summary>
		LandscapeLeft,
	}

	/// <summary>Flash mode.</summary>
	[Introduced (PlatformName.MacCatalyst, 14, 0)]
	[TV (17, 0)]
	[Native]
	// NSInteger - AVCaptureDevice.h
	public enum AVCaptureFlashMode : long {
		/// <summary>Never use the flash.</summary>
		Off,
		/// <summary>Always use the flash.</summary>
		On,
		/// <summary>Automatic.</summary>
		Auto,
	}

	/// <summary>The capture device torch mode.</summary>
	[Introduced (PlatformName.MacCatalyst, 14, 0)]
	[TV (17, 0)]
	[Native]
	// NSInteger - AVCaptureDevice.h
	public enum AVCaptureTorchMode : long {
		/// <summary>Never uses the torch.</summary>
		Off,
		/// <summary>Always uses the torch.</summary>
		On,
		/// <summary>Uses the torch based on the available light measured.</summary>
		Auto,
	}

	/// <summary>Specifies how the capture device adjusts focus.</summary>
	[Introduced (PlatformName.MacCatalyst, 14, 0)]
	[TV (17, 0)]
	[Native]
	// NSInteger - AVCaptureDevice.h
	public enum AVCaptureFocusMode : long {
		/// <summary>Focus that will not change automatically.</summary>
		Locked,
		/// <summary>Normal autofocus.</summary>
		AutoFocus,
		/// <summary>Autofocus that attempts to track the subject.</summary>
		ContinuousAutoFocus,
	}

	/// <summary>An enumeration whose values specify the position of a <see cref="AVFoundation.AVCaptureDevice" />.</summary>
	[Introduced (PlatformName.MacCatalyst, 14, 0)]
	[TV (17, 0)]
	[Native]
	// NSInteger - AVCaptureDevice.h
	public enum AVCaptureDevicePosition : long {
		/// <summary>The capturing hardware's location is unknown.</summary>
		Unspecified = 0,
		/// <summary>The capturing hardware is on the back of the device.</summary>
		Back = 1,
		/// <summary>The capturing hardware is on the front of the device.</summary>
		Front = 2,
	}

	/// <summary>An enumeration whose values specify options for varying exposure modes during capture.</summary>
	/// <remarks>
	///       <para />
	///     </remarks>
	[Introduced (PlatformName.MacCatalyst, 14, 0)]
	[TV (17, 0)]
	[Native]
	// NSInteger - AVCaptureDevice.h
	public enum AVCaptureExposureMode : long {
		/// <summary>Exposure setting is locked.</summary>
		Locked,
		/// <summary>The camera performs auto expose.</summary>
		AutoExpose,
		/// <summary>Performs auto-expose and adjusts the setting continously. </summary>
		ContinuousAutoExposure,
		/// <summary>Exposure is limited by the <see cref="AVFoundation.AVCaptureDevice.ISO" /> and <see cref="AVFoundation.AVCaptureDevice.ExposureDuration" /> properties.</summary>
		[MacCatalyst (14, 0)]
		Custom,
	}

	/// <summary>Capture white balance mode.</summary>
	[Introduced (PlatformName.MacCatalyst, 14, 0)]
	[TV (17, 0)]
	[Native]
	// NSInteger - AVCaptureDevice.h
	public enum AVCaptureWhiteBalanceMode : long {
		/// <summary>Auto white balance has been locked.</summary>
		Locked,
		/// <summary>Automatic white balance, set it once.</summary>
		AutoWhiteBalance,
		/// <summary>Contimuously evaluate and set the white balance.</summary>
		ContinuousAutoWhiteBalance,
	}

	// Populated in NSError.Code, an NSInteger
	// anonymous enum - AVError.h
	/// <summary>Error codes reported by AVFoundation.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVError : long {
		/// <summary>Indicates that an unknown error occurred.</summary>
		Unknown = -11800,
		/// <summary>Indicates that system memory became full.</summary>
		OutOfMemory = -11801,
		/// <summary>Indicates that no data was received because the session was not running.</summary>
		SessionNotRunning = -11803,
		/// <summary>Indicates that the device was in use by another session.</summary>
		DeviceAlreadyUsedByAnotherSession = -11804,
		/// <summary>Indicates that no data was sent to the recording session.</summary>
		NoDataCaptured = -11805,
		/// <summary>Indicates that the recording session configuration was changed.</summary>
		SessionConfigurationChanged = -11806,
		/// <summary>Indicates that non-volatile storage was full.</summary>
		DiskFull = -11807,
		/// <summary>Indicates that the device was not connected.</summary>
		DeviceWasDisconnected = -11808,
		/// <summary>Indicates that the recording source media changed.</summary>
		MediaChanged = -11809,
		/// <summary>Indicates that the maximum allowable recording duration was reached.</summary>
		MaximumDurationReached = -11810,
		/// <summary>Indicates that the maximum allowable output file size was reached.</summary>
		MaximumFileSizeReached = -11811,
		/// <summary>Indicates that the source data was interrupted.</summary>
		MediaDiscontinuity = -11812,
		/// <summary>Indicates that the maximum number of samples was reached for the output file.</summary>
		MaximumNumberOfSamplesForFileFormatReached = -11813,
		/// <summary>Indicates that the device was not connected.</summary>
		DeviceNotConnected = -11814,
		/// <summary>Indicates that the device was in use by another application.</summary>
		DeviceInUseByAnotherApplication = -11815,
		/// <summary>Indicates that the device is locked for an update or for other configuration.</summary>
		DeviceLockedForConfigurationByAnotherProcess = -11817,
		/// <summary>The recording session was interrupted.</summary>
		SessionWasInterrupted = -11818,
		/// <summary>Indicates that media services were reset.</summary>
		MediaServicesWereReset = -11819,
		/// <summary>Indicates that data export failed.</summary>
		ExportFailed = -11820,
		/// <summary>Indicates that the media data could not be decoded.</summary>
		DecodeFailed = -11821,
		/// <summary>Indicates that the source media was not valid.</summary>
		InvalidSourceMedia = -11822,
		/// <summary>Indicates that data could not be written because the output file already exists.</summary>
		FileAlreadyExists = -11823,
		/// <summary>Indicates that the source media contained gaps and could not be loaded.</summary>
		CompositionTrackSegmentsNotContiguous = -11824,
		/// <summary>Indicates that the source media's play duration on the device was not valid.</summary>
		InvalidCompositionTrackSegmentDuration = -11825,
		/// <summary>Indicates that the source media could not be opened because a track start time was not valid.</summary>
		InvalidCompositionTrackSegmentSourceStartTime = -11826,
		/// <summary>Indicates that the source media had no duration set.</summary>
		InvalidCompositionTrackSegmentSourceDuration = -11827,
		/// <summary>The media format wasn't recognized.</summary>
		FormatNotRecognized = -11828,
		/// <summary>Indicates that the file could not be parsed.</summary>
		FileFailedToParse = -11829,
#if !XAMCORE_5_0
		/// <summary>This value corresponds to <see cref="FileFailedToParse" />. Use <see cref="FileFailedToParse" /> for file parsing errors or <see cref="FailedToParse2" /> for data parsing errors.</summary>
		[Obsolete ("This value corresponds to 'FileFailedToParse'. Use 'FileFailedToParse' for file parsing errors or 'FailedToParse2' for data parsing errors.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		FailedToParse = -11829, // Should have been FileFailedToParse
#endif
		/// <summary>Indicates that the maximum number of still images was reached for the output file.</summary>
		MaximumStillImageCaptureRequestsExceeded = -11830,
		/// <summary>Indicates that the app is not authorized to play the content.</summary>
		ContentIsProtected = -11831,
		/// <summary>Indicates that playback failed because no image was present at a specified time.</summary>
		NoImageAtTime = -11832,
		/// <summary>Indicates that a decoder for the media data could not be found.</summary>
		DecoderNotFound = -11833,
		/// <summary>Indicates that a required data encoder was missing.</summary>
		EncoderNotFound = -11834,
		/// <summary>Indicates that the user is not authorized to play the content.</summary>
		ContentIsNotAuthorized = -11835,
		/// <summary>The application is not authorized.</summary>
		ApplicationIsNotAuthorized = -11836,
		/// <summary>Indicates that the device is not available while the app is backgrounded.</summary>
		DeviceIsNotAvailableInBackground = -11837,
		/// <summary>Indicates that an operation that was not supported on a specific asset or asset type was attempted.</summary>
		OperationNotSupportedForAsset = -11838,
		/// <summary>Indicates that the decoder for the media data was unavailable.</summary>
		DecoderTemporarilyUnavailable = -11839,
		/// <summary>Indicates that a required data encoder was unavailable.</summary>
		EncoderTemporarilyUnavailable = -11840,
		/// <summary>Indicates that a video composition operation was not valid.</summary>
		InvalidVideoComposition = -11841,
		/// <summary>Indicates that an attempt was made to follow a reference for which authorization was lacking.</summary>
		ReferenceForbiddenByReferencePolicy = -11842,
		/// <summary>The output URL has an invalid filename extension.</summary>
		InvalidOutputURLPathExtension = -11843,
		/// <summary>Indicates that the screen could not be captured.</summary>
		ScreenCaptureFailed = -11844,
		/// <summary>Indicates that the display was disabled.</summary>
		DisplayWasDisabled = -11845,
		/// <summary>Indicates that a torch level was unavailable, possibly due to overheating.</summary>
		TorchLevelUnavailable = -11846,
		/// <summary>Indicates that an operation was interrupted.</summary>
		OperationInterrupted = -11847,
		/// <summary>Indicates that the media format is not supported by the device.</summary>
		IncompatibleAsset = -11848,
		/// <summary>Indicates that the media data could not be loaded due to missing required data.</summary>
		FailedToLoadMediaData = -11849,
		/// <summary>Indicates that the media server is not correctly configured.</summary>
		ServerIncorrectlyConfigured = -11850,
		/// <summary>Indicates that the application was not authorized on the device.</summary>
		ApplicationIsNotAuthorizedToUseDevice = -11852,

		/// <summary>Indicates that the data could not be parsed.</summary>
#if XAMCORE_5_0
		FailedToParse = -11853,
#else
		FailedToParse2 = -11853,
#endif
		/// <summary>Indicates that the file type does not support sample references.</summary>
		FileTypeDoesNotSupportSampleReferences = -11854,
		/// <summary>Indicates that the media data was corrupted.</summary>
		UndecodableMediaData = -11855,

		/// <summary>Indicates that playback failed because the controller lacked necessary internet access.</summary>
		AirPlayControllerRequiresInternet = -11856,
		/// <summary>Indicates that playback failed because the receiver lacked necessary internet access.</summary>
		AirPlayReceiverRequiresInternet = -11857,

		/// <summary>Indicates that a video compositor failed.</summary>
		VideoCompositorFailed = -11858,

		/// <summary>Indicates that an attempt was made to start a recording while another was in progress.</summary>
		RecordingAlreadyInProgress = -11859,
		/// <summary>A request for a content key couldn't be created.</summary>
		CreateContentKeyRequestFailed = -11860,
		/// <summary>Indicates that the output settings were not supported.</summary>
		UnsupportedOutputSettings = -11861,
		/// <summary>Indicates that a disallowed operation was attempted.</summary>
		OperationNotAllowed = -11862,
		/// <summary>The requested content is unavailable.</summary>
		ContentIsUnavailable = -11863,
		/// <summary>The media format isn't supported.</summary>
		FormatUnsupported = -11864,
		/// <summary>The depth data is malformed.</summary>
		MalformedDepth = -11865,
		/// <summary>The content wasn't updated.</summary>
		ContentNotUpdated = -11866,
		/// <summary>Previously playable content can no longer be played.</summary>
		NoLongerPlayable = -11867,
		/// <summary>No alternate media can be used for playback on the external display.</summary>
		NoCompatibleAlternatesForExternalDisplay = -11868,
		/// <summary>The operation requires a source track, but none was available.</summary>
		NoSourceTrack = -11869,
		/// <summary>The asset doesn't support playback on an external device.</summary>
		ExternalPlaybackNotSupportedForAsset = -11870,
		/// <summary>The selected preset doesn't support the operation.</summary>
		OperationNotSupportedForPreset = -11871,
		/// <summary>The capture session configuration exceeds the available hardware resources.</summary>
		SessionHardwareCostOverage = -11872,
		/// <summary>The operation isn't supported by the capture device's active format.</summary>
		UnsupportedDeviceActiveFormat = -11873,
		/// <summary>The operation couldn't proceed because of an invalid configuration.</summary>
		IncorrectlyConfigured = -11875,
		/// <summary>A media segment began with a sample that can't be decoded independently.</summary>
		SegmentStartedWithNonSyncSample = -11876,
		/// <summary>The operation requires Rosetta, but Rosetta isn't installed.</summary>
		RosettaNotInstalled = -11877,
		/// <summary>The operation was canceled.</summary>
		OperationCancelled = -11878,
		/// <summary>The content key request was canceled.</summary>
		RequestCancelled = -11879,

		/// <summary>The sample cursor is invalid for the operation.</summary>
		InvalidSampleCursor = -11880,
		/// <summary>The sample data couldn't be loaded.</summary>
		FailedToLoadSampleData = -11881,
		/// <summary>The AirPlay receiver is temporarily unavailable.</summary>
		AirPlayReceiverTemporarilyUnavailable = -11882,
		/// <summary>The media couldn't be encoded.</summary>
		EncodeFailed = -11883,
		/// <summary>The request for a sandbox extension was denied.</summary>
		SandboxExtensionDenied = -11884,
		/// <summary>The video couldn't be tone mapped.</summary>
		ToneMappingFailed = -11885,
		/// <summary>The media extension is disabled.</summary>
		MediaExtensionDisabled = -11886,
		/// <summary>Media extensions conflict with each other.</summary>
		MediaExtensionConflict = -11887,
		/// <summary>The playback destination doesn't support device identifier randomization for the content key request.</summary>
		ContentKeyRequestPlaybackDestinationDoesNotSupportDeviceIdentifierRandomization = -11888,
		/// <summary>The content key is invalid.</summary>
		ContentKeyInvalid = -11889,
		/// <summary>No Smart Framing options are enabled.</summary>
		NoSmartFramingsEnabled = -11890,
		/// <summary>The operation requires a locked white balance, but automatic white balance isn't locked.</summary>
		AutoWhiteBalanceNotLocked = -11891,
		/// <summary>The capture device timed out while trying to follow the external sync device.</summary>
		FollowExternalSyncDeviceTimedOut = -11892,
		/// <summary>The capture device couldn't follow the external sync device.</summary>
		FollowExternalSyncFailed = -11894,
		/// <summary>The external sync device's frequency is higher than specified.</summary>
		ExternalSyncDeviceFrequencyHigherThanSpecified = -11895,
		/// <summary>The external sync device's frequency is lower than specified.</summary>
		ExternalSyncDeviceFrequencyLowerThanSpecified = -11896,
		/// <summary>Indicates that there is insufficient storage space to replenish Pro Video Storage.</summary>
		NotEnoughSpaceForProVideoStorageReplenishment = -11897,
	}

	/// <summary>An enumeration whose values specify the behavior of the player when it finishes playing.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	// NSInteger - AVPlayer.h
	public enum AVPlayerActionAtItemEnd : long {
		/// <summary>Indicates the player should advance to the next item, if it exists.</summary>
		Advance,
		/// <summary>The player should pause.</summary>
		Pause,
		/// <summary>The player should do nothing.</summary>
		None,
	}

	/// <summary>An enumeration whose values specify the status of a <see cref="AVFoundation.AVPlayerItem" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	// NSInteger - AVPlayerItem.h
	public enum AVPlayerItemStatus : long {
		/// <summary>The status of the item is not known.</summary>
		Unknown,
		/// <summary>The item is ready to play.</summary>
		ReadyToPlay,
		/// <summary>The item could not be played.</summary>
		Failed,
	}

	/// <summary>An enumeration whose values specify the load status of a given property.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	// NSInteger - AVAsynchronousKeyValueLoading.h
	public enum AVKeyValueStatus : long {
		/// <summary>The load attempt's state is unknown.</summary>
		Unknown,
		/// <summary>The load attempt is ongoing.</summary>
		Loading,
		/// <summary>The load attempt succeeded.</summary>
		Loaded,
		/// <summary>The load attempt failed.</summary>
		Failed,
		/// <summary>The load attempt was cancelled.</summary>
		Cancelled,
	}

	/// <summary>An enumeration whose values indicate the status of an <see cref="AVFoundation.AVPlayer" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	// NSInteger - AVPlayer.h
	public enum AVPlayerStatus : long {
		/// <summary>The status of the player is unknown, generally because media has not been loaded.</summary>
		Unknown,
		/// <summary>The player is ready to play the <see cref="AVFoundation.AVPlayerItem" />.</summary>
		ReadyToPlay,
		/// <summary>The player can no longer play the <see cref="AVFoundation.AVPlayerItem" />.</summary>
		Failed,
	}

	/// <summary>An enumeration whose values define restrictions relating to a <see cref="AVFoundation.AVAsset" />.</summary>
	[MacCatalyst (13, 1)]
	[Flags]
	[Native]
	// NSUInteger - AVAsset.h
	public enum AVAssetReferenceRestrictions : ulong {
		/// <summary>There are no restrictions on references to media data.</summary>
		ForbidNone = 0,
		/// <summary>Remote assets cannot require a local media resource (e.g., an HTTP URL cannot require a client-side file).</summary>
		ForbidRemoteReferenceToLocal = (1 << 0),
		/// <summary>Local asset references to remote media are not allowed.</summary>
		ForbidLocalReferenceToRemote = (1 << 1),
		/// <summary>Remote asset references to a different site are not allowed.</summary>
		ForbidCrossSiteReference = (1 << 2),
		/// <summary>Local asset references to local media outside the container are not allowed.</summary>
		ForbidLocalReferenceToLocal = (1 << 3),
		/// <summary>Only references to media data stored within the asset's container are allowed.</summary>
		ForbidAll = 0xFFFF,
	}

	/// <summary>An enumeration whose values indicate the result of image generation.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	// NSInteger - AVAssetImageGenerator.h
	public enum AVAssetImageGeneratorResult : long {
		/// <summary>Image generation succeeded.</summary>
		Succeeded,
		/// <summary>Image generation failed.</summary>
		Failed,
		/// <summary>Image generation was cancelled.</summary>
		Cancelled,
	}

	/// <summary>Indicates whether the capture device's tape transport is threaded through the playback head.</summary>
	[NoiOS]
	[Unavailable (PlatformName.MacCatalyst)]
	[NoTV]
	[Native]
	// NSInteger - AVCaptureDevice.h
	public enum AVCaptureDeviceTransportControlsPlaybackMode : long {
		/// <summary>The tape transport isn't threaded through the playback head.</summary>
		NotPlaying,
		/// <summary>The tape transport is threaded through the playback head.</summary>
		Playing,
	}

	/// <summary>An enumeration whose values specify how interlaced fields should be dealt with.</summary>
	///     
	///     <!-- TODO: This should be used with AVCaptureConnection.VideoFieldMode property, but that doesn't appear to exist  -->
	[NoiOS]
	[Unavailable (PlatformName.MacCatalyst)]
	[NoTV]
	[Native]
	// NSInteger - AVCaptureSession.h
	public enum AVVideoFieldMode : long {
		/// <summary>Both top and bottom interlaced video fields should be passed through.</summary>
		Both,
		/// <summary>Only the top interlaced video field should be passed through.</summary>
		TopOnly,
		/// <summary>Only the bottom interlaced video field should be passed through.</summary>
		BottomOnly,
		/// <summary>The top and bottom fields should be de-interlaced.</summary>
		Deinterlace,
	}

	/// <summary>Options reported when an audio session interruption ends.</summary>
	// Not deprecated in headers on macOS
	[Deprecated (PlatformName.iOS, 27, 0, message: "Use 'AVAudioSession.ResumptionRecommendationNotification' instead.")]
	[Deprecated (PlatformName.TvOS, 27, 0, message: "Use 'AVAudioSession.ResumptionRecommendationNotification' instead.")]
	[Deprecated (PlatformName.MacCatalyst, 27, 0, message: "Use 'AVAudioSession.ResumptionRecommendationNotification' instead.")]
	[MacCatalyst (13, 1)]
	[Flags]
	[Native]
	// NSUInteger - AVAudioSession.h
	public enum AVAudioSessionInterruptionOptions : ulong {
		/// <summary>The interruption ended, and the system recommends resuming playback.</summary>
		ShouldResume = 1,
	}

	/// <summary>An enumeration whose values define whether, after an audio session deactivates, previously interrupted audio sessions should or should not re-activate.</summary>
	[MacCatalyst (13, 1)]
	[Flags]
	[Native]
	// NSUInteger - AVAudioSession.h
	public enum AVAudioSessionSetActiveOptions : ulong {
		/// <summary>Notifies other audio sessions that they can resume when this session deactivates.</summary>
		NotifyOthersOnDeactivation = 1,
	}

	/// <summary>Selects whether to override the audio session's current route.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	// NSUInteger - AVAudioSession.h
	public enum AVAudioSessionPortOverride : ulong {
		/// <summary>Clears any port override so the session uses its normal route.</summary>
		None = 0,
		/// <summary>Routes audio output to the built-in speaker instead of the receiver.</summary>
		[NoTV]
		[NoMac] // Removed in Xcode 12 GM
		[MacCatalyst (13, 1)]
		Speaker = 0x73706b72, // 'spkr'
	}

	/// <summary>An enumeration whose values specify why an audio route changed.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	// NSUInteger - AVAudioSession.h
	public enum AVAudioSessionRouteChangeReason : ulong {
		/// <summary>No reason for the route change is known.</summary>
		Unknown,
		/// <summary>A new audio device became available.</summary>
		NewDeviceAvailable,
		/// <summary>A device on the previous audio route became unavailable.</summary>
		OldDeviceUnavailable,
		/// <summary>The audio session's category changed.</summary>
		CategoryChange,
		/// <summary>A port override changed the audio route.</summary>
		Override,
		/// <summary>The device woke from sleep.</summary>
		WakeFromSleep = 6,
		/// <summary>No audio route is suitable for the current audio session category.</summary>
		NoSuitableRouteForCategory = 7,
		/// <summary>The input and output ports stayed the same, but their configuration changed.</summary>
		RouteConfigurationChange = 8,
	}

	/// <summary>Options that modify the behavior of an audio session category.</summary>
	[Flags]
	[Native]
	// NSUInteger - AVAudioSession.h
	public enum AVAudioSessionCategoryOptions : ulong {
		/// <summary>Indicates that this session's output should mix in with output from other sessions.</summary>
		MixWithOthers = 1,
		/// <summary>Indicates that output volume from other audio sessions will be reduced when this one is playing.</summary>
		DuckOthers = 2,
		/// <summary>Indicates that Bluetooth is allowed.</summary>
		[NoMac] // Removed in Xcode 12 GM
		[NoTV]
		[MacCatalyst (13, 1)]
		AllowBluetooth = 4,
		/// <summary>Uses the built-in speaker rather than the receiver when choosing the default built-in output.</summary>
		[NoMac] // Removed in Xcode 12 GM
		[NoTV]
		[MacCatalyst (13, 1)]
		DefaultToSpeaker = 8,

		/// <summary>Indicates that the output is typically spoken word output that should pause output from other sessions.</summary>
		[NoMac] // Removed in Xcode 12 GM
		[MacCatalyst (13, 1)]
		InterruptSpokenAudioAndMixWithOthers = 17,
		/// <summary>Indicates that Bluetooth A2DP is allowed.</summary>
		[NoMac] // Removed in Xcode 12 GM
		[MacCatalyst (13, 1)]
		AllowBluetoothA2DP = 32,
		/// <summary>Indicates that AirPlay is allowed.</summary>
		[NoMac] // Removed in Xcode 12 GM
		[MacCatalyst (13, 1)]
		AllowAirPlay = 64,
		/// <summary>Keeps the audio session from being interrupted when a built-in microphone is muted in hardware.</summary>
		[NoMac]
		[NoTV]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		OverrideMutedMicrophoneInterruption = 128,
		/// <summary>Enables full-bandwidth audio in both directions on supported Bluetooth devices when the session category supports input and output.</summary>
		[iOS (26, 0), NoTV, NoMacCatalyst, NoMac]
		BluetoothHighQualityRecording = 1uL << 19,
		/// <summary>Prefers far-field microphone input when available. Requires Bluetooth Hands-Free Profile (HFP) input to be allowed.</summary>
		[iOS (26, 2), NoTV, MacCatalyst (26, 2), NoMac]
		FarFieldInput = 1uL << 18,
	}

	/// <summary>An enumeration whose values specify the beginning and ending of an audio interruption.</summary>
	// Not deprecated in headers on macOS
	[Deprecated (PlatformName.iOS, 27, 0, message: "Use 'AVAudioSession.DidBecomeInactiveNotification' and 'AVAudioSession.ResumptionRecommendationNotification' instead.")]
	[Deprecated (PlatformName.TvOS, 27, 0, message: "Use 'AVAudioSession.DidBecomeInactiveNotification' and 'AVAudioSession.ResumptionRecommendationNotification' instead.")]
	[Deprecated (PlatformName.MacCatalyst, 27, 0, message: "Use 'AVAudioSession.DidBecomeInactiveNotification' and 'AVAudioSession.ResumptionRecommendationNotification' instead.")]
	[MacCatalyst (13, 1)]
	[Native]
	// NSUInteger - AVAudioSession.h
	public enum AVAudioSessionInterruptionType : ulong {
		/// <summary>An audio session interruption ended.</summary>
		Ended,
		/// <summary>An audio session interruption began.</summary>
		Began,
	}

	/// <summary>An enumeration whose values specify various errors relating to <see cref="AVFoundation.AVAudioSession" />s.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	// NSInteger - AVAudioSession.h
	// typedef CF_ENUM(NSInteger, AVAudioSessionErrorCode) -> CoreAudioTypes.framework/Headers/AudioSessionTypes.h
	public enum AVAudioSessionErrorCode : long {
		/// <summary>Indicates that no error occurred. Success.</summary>
		None = 0,
		/// <summary>Indicates that Media Services has failed.</summary>
		MediaServicesFailed = 0x6D737276, // 'msrv'
		/// <summary>Indicates that an attempt was made to inactivate a busy session.</summary>
		IsBusy = 0x21616374, // '!act'
		/// <summary>Indicates that an operation that is incompatible with the current category was attempted.</summary>
		IncompatibleCategory = 0x21636174, // 'cat'
		/// <summary>Indicates that a session with nonmixable audio tried to activate while the app was in the background.</summary>
		CannotInterruptOthers = 0x21696e74, // 'int'
		/// <summary>Indicates that a required entitlement was not present.</summary>
		MissingEntitlement = 0x656e743f, // 'ent?'
		/// <summary>Indicates that Siri was recording when the operation was attempted.</summary>
		SiriIsRecording = 0x73697269, // 'siri'
		/// <summary>Indicates that audio playback was attempted when playback was not allowed.</summary>
		CannotStartPlaying = 0x21706c61, // '!pla'
		/// <summary>Indicates that audio recording was attempted and failed.</summary>
		CannotStartRecording = 0x21726563, // '!rec'
		/// <summary>Indicates that the app tried to set a parameter to a disallowed value.</summary>
		BadParam = -50,
		/// <summary>Indicates that another app with higher priority preempted the operation.</summary>
		InsufficientPriority = 0x21707269, // '!pri'
		/// <summary>Indicates that a required resource, such as an audio input, is not available on the device.</summary>
		ResourceNotAvailable = 0x21726573, // '!res'
		/// <summary>Indicates that an unspecified error occurred.</summary>
		Unspecified = 0x77686174, // 'what'
		/// <summary>The operation failed because the audio session no longer exists.</summary>
		ExpiredSession = 0x21736573, // '!ses'
		/// <summary>The operation failed because the audio session isn't active.</summary>
		SessionNotActive = 0x696e6163, // 'inac'
	}

	/// <summary>An enumeration whose values specify hints to autofocus. Used with <see cref="AVCaptureDevice.AutoFocusRangeRestriction" />.</summary>
	[Introduced (PlatformName.MacCatalyst, 14, 0)]
	[TV (17, 0)]
	[Native]
	// NSInteger - AVCaptureDevice.h
	public enum AVCaptureAutoFocusRangeRestriction : long {
		/// <summary>Autofocus should try to focus on objects at any distance.</summary>
		None = 0,
		/// <summary>Autofocus should try to focus on closer objects.</summary>
		Near = 1,
		/// <summary>Autofocus should try to focus on distant objects.</summary>
		Far = 2,
	}

	// Convenience enum for native strings (defined in AVAudioSettings.h)
	/// <summary>Specifies how the audio encoder regulates its bit rate.</summary>
	public enum AVAudioBitRateStrategy : int {
		/// <summary>Targets a constant bit rate.</summary>
		Constant,
		/// <summary>Allows the bit rate to vary while targeting a specified long-term average.</summary>
		LongTermAverage,
		/// <summary>Allows the bit rate to vary with the signal while constraining it around a target.</summary>
		VariableConstrained,
		/// <summary>Allows the bit rate to vary with the signal to achieve a target quality instead of a target bit rate.</summary>
		Variable,
	}

	// Convenience enum for native strings (defined in AVAudioSettings.h)
	/// <summary>Selects the algorithm used to convert audio between sample rates.</summary>
	public enum AVSampleRateConverterAlgorithm : int {
		/// <summary>Uses the standard sample rate conversion algorithm.</summary>
		Normal,
		/// <summary>Uses the higher-quality sample rate conversion algorithm intended for mastering.</summary>
		Mastering,
	}

	/// <summary>An enumeration whose values specify whether a <see cref="AVFoundation.AVCaptureDevice" /> has been authorized by the user for use. Used with <see cref="AVFoundation.AVCaptureDevice.GetAuthorizationStatus(Foundation.NSString)" />.</summary>
	[Introduced (PlatformName.MacCatalyst, 14, 0)]
	[TV (17, 0)]
	[Native]
	// NSInteger - AVCaptureDevice.h
	public enum AVAuthorizationStatus : long {
		/// <summary>The user has not interacted with the permissions dialog.</summary>
		NotDetermined,
		/// <summary>The user is denied access and may not change permission.</summary>
		Restricted,
		/// <summary>The user has denied access.</summary>
		Denied,
		/// <summary>The user has granted access.</summary>
		Authorized,
	}

	/// <summary>An enumeration whose values specify whether the <see cref="AVFoundation.AVSpeechSynthesizer" /> should pause or stop immediately or complete an entire word.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	// NSInteger - AVSpeechSynthesis.h
	public enum AVSpeechBoundary : long {
		/// <summary>The speech should stop or pause immediately.</summary>
		Immediate,
		/// <summary>The speech should stop or pause after the current word.</summary>
		Word,
	}

	/// <summary>Enumerates formats for audio data (see <see cref="AVFoundation.AVAudioFormat.CommonFormat" />).</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVAudioCommonFormat : ulong {
		/// <summary>An audio format outside the listed PCM formats.</summary>
		Other = 0,
		/// <summary>Linear PCM with 32-bit floating-point samples.</summary>
		PCMFloat32 = 1,
		/// <summary>Linear PCM with 64-bit floating-point samples.</summary>
		PCMFloat64 = 2,
		/// <summary>Linear PCM with signed 16-bit integer samples.</summary>
		PCMInt16 = 3,
		/// <summary>Linear PCM with signed 32-bit integer samples.</summary>
		PCMInt32 = 4,
	}

	/// <summary>Enumerates valid 3D audio-rendering algorithms.</summary>
	[Native]
	public enum AVAudio3DMixingRenderingAlgorithm : long {
		/// <summary>Pans the mixer bus into a stereo field.</summary>
		EqualPowerPanning = 0,
		/// <summary>An algorithm best used for headphones; lower quality but lower processor-intensity than <see cref="AVFoundation.AVAudio3DMixingRenderingAlgorithm.HRTF" />.</summary>
		SphericalHead = 1,
		/// <summary>A processor-intensive Head-Related Transfer Function algorithm best used for emulating 3D space with headphones. (See also <see cref="AVFoundation.AVAudio3DMixingRenderingAlgorithm.SphericalHead" />)</summary>
		HRTF = 2,
		/// <summary>Renders on all output channels, but weights towards an origin. Best used for ambient sounds. </summary>
		SoundField = 3,
		/// <summary>No localization is performed on the input data.</summary>
		StereoPassThrough = 5,
		/// <summary>Uses a higher-quality head-related transfer function (HRTF) with improved frequency response and sound localization.</summary>
		[MacCatalyst (13, 1)]
		HrtfHQ = 6,
		/// <summary>Chooses the highest-quality rendering algorithm available for the current playback hardware.</summary>
		[MacCatalyst (13, 1)]
		Auto = 7,
	}

#if XAMCORE_5_0
	[NoTV, NoMac]
#endif
	/// <summary>Enumerates valid permissions for <see cref="AVFoundation.AVAudioSession" />.</summary>
	[Deprecated (PlatformName.iOS, 17, 0, message: "Use 'AVAudioApplicationRecordPermission' instead.")]
	[Deprecated (PlatformName.TvOS, 17, 0, message: "Use 'AVAudioApplicationRecordPermission' instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 0, message: "Use 'AVAudioApplicationRecordPermission' instead.")]
	[Deprecated (PlatformName.MacOSX, 14, 0, message: "Use 'AVAudioApplicationRecordPermission' instead.")]
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVAudioSessionRecordPermission : ulong {
		/// <summary>The user has neither nor denied permission, generally because they have not yet interacted with the permissions dialog.</summary>
		Undetermined = 1970168948 /*'undt'*/,
		/// <summary>The user denied permission.</summary>
		Denied = 1684369017 /*'deny'*/,
		/// <summary>The user granted permission.</summary>
		Granted = 1735552628 /*'grnt'*/,
	}

	/// <summary>Enumerates the valid values for <see cref="AVFoundation.AVAudioSessionSecondaryAudioHintEventArgs.Hint" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVAudioSessionSilenceSecondaryAudioHintType : ulong {
		/// <summary>Another app's primary audio has started.</summary>
		Begin = 1,
		/// <summary>Another app's primary audio has ended.</summary>
		End = 0,
	}

	/// <summary>Flagging enumeration whose values are valid options in calls to <see cref="AVFoundation.AVAudioPlayerNode.ScheduleBufferAsync(AVFoundation.AVAudioPcmBuffer,AVFoundation.AVAudioTime,AVFoundation.AVAudioPlayerNodeBufferOptions,AVFoundation.AVAudioPlayerNodeCompletionCallbackType)" /></summary>
	[Flags]
	[Native]
	public enum AVAudioPlayerNodeBufferOptions : ulong {
		/// <summary>The buffer should loop indefinitely.</summary>
		Loops = 0x01,
		/// <summary>The buffer should interrupt any other buffer that is already playing.</summary>
		Interrupts = 0x02,
		/// <summary>The buffer should interrupt any other buffer at its loop point.</summary>
		InterruptsAtLoop = 0x04,
	}

	/// <summary>Filter types. Used with the <see cref="AVFoundation.AVAudioUnitEQFilterParameters.FilterType" /> property.</summary>
	[Native]
	public enum AVAudioUnitEQFilterType : long {
		/// <summary>Parametric filter based on Butterworth analog prototype. Must have <c>frequency</c> for center, <c>bandwidth</c>, and <c>gain</c></summary>
		Parametric = 0,
		/// <summary>Passes frequencies below the cutoff and attenuates frequencies above it.</summary>
		LowPass = 1,
		/// <summary>Passes frequencies above the cutoff and attenuates frequencies below it.</summary>
		HighPass = 2,
		/// <summary>Low pass filter with resonance. Must have <c>frequency</c> (-3dB cutoff) and <c>bandwidth</c>.</summary>
		ResonantLowPass = 3,
		/// <summary>High pass filter with resonance. Must have <c>frequency</c> (-3dB cutoff) and <c>bandwidth</c>.</summary>
		ResonantHighPass = 4,
		/// <summary>Band pass filter. Must specify <c>frequency</c> and <c>bandwidth</c>.</summary>
		BandPass = 5,
		/// <summary>Band stop / notch filter. Must specify <c>frequency</c> and <c>bandwidth</c>.</summary>
		BandStop = 6,
		/// <summary>Boosts or cuts frequencies below the shelf frequency.</summary>
		LowShelf = 7,
		/// <summary>Boosts or cuts frequencies above the shelf frequency.</summary>
		HighShelf = 8,
		/// <summary>Low shelf filter with resonance. Must have <c>frequency</c>, <c>bandwidth</c>, and <c>gain</c>.</summary>
		ResonantLowShelf = 9,
		/// <summary>High shelf filter with resonance. Must have <c>frequency</c>, <c>bandwidth</c>, and <c>gain</c>.</summary>
		ResonantHighShelf = 10,
	}

	/// <summary>Enumerates constants describing the reverb presets.</summary>
	[Native]
	public enum AVAudioUnitReverbPreset : long {
		/// <summary>Simulates the reverberation of a small room.</summary>
		SmallRoom = 0,
		/// <summary>Simulates the reverberation of a medium-sized room.</summary>
		MediumRoom = 1,
		/// <summary>Simulates the reverberation of a large room.</summary>
		LargeRoom = 2,
		/// <summary>Simulates the reverberation of a medium-sized hall.</summary>
		MediumHall = 3,
		/// <summary>Simulates the reverberation of a large hall.</summary>
		LargeHall = 4,
		/// <summary>Simulates the reverberation of a vibrating metal plate.</summary>
		Plate = 5,
		/// <summary>Simulates the reverberation of a medium-sized echo chamber.</summary>
		MediumChamber = 6,
		/// <summary>Simulates the reverberation of a large echo chamber.</summary>
		LargeChamber = 7,
		/// <summary>Simulates the reverberation of a cathedral.</summary>
		Cathedral = 8,
		/// <summary>An alternate large-room reverb preset.</summary>
		LargeRoom2 = 9,
		/// <summary>The second medium-hall reverb preset.</summary>
		MediumHall2 = 10,
		/// <summary>The third medium-hall reverb preset.</summary>
		MediumHall3 = 11,
		/// <summary>An alternate large-hall reverb preset.</summary>
		LargeHall2 = 12,
		/// <summary>A reverb preset that simulates a general outdoor environment.</summary>
		[iOS (27, 0), TV (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
		OutdoorGeneral = 24,
	}

	/// <summary>Enumerates valid values that can be passed to <see cref="AVFoundation.AVAudioUnitDistortion.LoadFactoryPreset(AVFoundation.AVAudioUnitDistortionPreset)" />.</summary>
	[Native]
	public enum AVAudioUnitDistortionPreset : long {
		/// <summary>Applies the Bit Brush digital distortion preset for drums.</summary>
		DrumsBitBrush = 0,
		/// <summary>Applies the Buffer Beats preset for rhythmic distortion on drums.</summary>
		DrumsBufferBeats = 1,
		/// <summary>Gives drums a low-fidelity sound.</summary>
		DrumsLoFi = 2,
		/// <summary>Makes audio sound as if it's coming from a damaged speaker.</summary>
		MultiBrokenSpeaker = 3,
		/// <summary>Applies the Cellphone Concert distortion preset to general audio.</summary>
		MultiCellphoneConcert = 4,
		/// <summary>Applies the first general-purpose decimation preset for digital distortion.</summary>
		MultiDecimated1 = 5,
		/// <summary>Applies the second general-purpose decimation preset for digital distortion.</summary>
		MultiDecimated2 = 6,
		/// <summary>Applies the third general-purpose decimation preset for digital distortion.</summary>
		MultiDecimated3 = 7,
		/// <summary>Applies the fourth general-purpose decimation preset for digital distortion.</summary>
		MultiDecimated4 = 8,
		/// <summary>Applies the Distorted Funk preset to general audio.</summary>
		MultiDistortedFunk = 9,
		/// <summary>Applies the Distorted Cubed preset to general audio.</summary>
		MultiDistortedCubed = 10,
		/// <summary>Applies the Distorted Squared preset to general audio.</summary>
		MultiDistortedSquared = 11,
		/// <summary>Applies the first general-purpose echo and distortion preset.</summary>
		MultiEcho1 = 12,
		/// <summary>Applies the second general-purpose echo and distortion preset.</summary>
		MultiEcho2 = 13,
		/// <summary>Applies the first tight-echo preset to general audio.</summary>
		MultiEchoTight1 = 14,
		/// <summary>Applies the second tight-echo preset to general audio.</summary>
		MultiEchoTight2 = 15,
		/// <summary>Applies the Everything Is Broken distortion preset to general audio.</summary>
		MultiEverythingIsBroken = 16,
		/// <summary>Applies the Alien Chatter preset to transform speech.</summary>
		SpeechAlienChatter = 17,
		/// <summary>Applies the Cosmic Interference distortion preset to speech.</summary>
		SpeechCosmicInterference = 18,
		/// <summary>Applies the Golden Pi distortion preset to speech.</summary>
		SpeechGoldenPi = 19,
		/// <summary>Applies the Radio Tower distortion preset to speech.</summary>
		SpeechRadioTower = 20,
		/// <summary>Applies the Waves distortion preset to speech.</summary>
		SpeechWaves = 21,
	}

	/// <include file="../../docs/api/AVFoundation/AVAudioEnvironmentDistanceAttenuationModel.xml" path="/Documentation/Docs[@DocId='T:AVFoundation.AVAudioEnvironmentDistanceAttenuationModel']/*" />
	[Native]
	public enum AVAudioEnvironmentDistanceAttenuationModel : long {
		/// <summary>Gain = (Distance / ReferenceDistance)^(-RolloffFactor)</summary>
		Exponential = 1,
		/// <summary>Gain = ReferenceDistance / (ReferenceDistance + RolloffFactor * (Distance - ReferenceDistance))</summary>
		Inverse = 2,
		/// <summary>Gain = (1 - RolloffFactor * (Distance - ReferenceDistance) / (MaximumDistance - ReferenceDistance))</summary>
		Linear = 3,
	}

	/// <summary>Indicates the state of a renderer that displays or plays queued sample buffers.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVQueuedSampleBufferRenderingStatus : long {
		/// <summary>No sample buffers have been enqueued yet.</summary>
		Unknown,
		/// <summary>At least one sample buffer is queued for rendering.</summary>
		Rendering,
		/// <summary>The player failed during or preparing for rendering.</summary>
		Failed,
	}

	/// <summary>Enumerates types of video stabilization supported by the device's format.</summary>
	[Introduced (PlatformName.MacCatalyst, 14, 0)]
	[TV (17, 0)]
	[Native]
	public enum AVCaptureVideoStabilizationMode : long {
		/// <summary>No video stabilization should be applied.</summary>
		Off,
		/// <summary>The default video stabilization algorithm should be used.</summary>
		Standard = 1,
		/// <summary>The "cinematic stabilization" algorithm should be used.</summary>
		Cinematic = 2,
		/// <summary>Stabilizes video more than <see cref="Cinematic" />, at the cost of greater latency and memory use.</summary>
		[MacCatalyst (14, 0)]
		CinematicExtended = 3,
		/// <summary>Uses a low-latency, low-power algorithm for connections with a preview layer or preview-sized video output.</summary>
		[iOS (17, 0), MacCatalyst (17, 0), TV (17, 0), NoMac]
		PreviewOptimized = 4,
		/// <summary>Improves stability over <see cref="CinematicExtended" /> with a narrower field of view and no noticeable increase in latency.</summary>
		[iOS (18, 0), MacCatalyst (18, 0), TV (18, 0), NoMac]
		CinematicExtendedEnhanced = 5,
		/// <summary>Stabilizes video without adding capture latency, at the cost of a narrower field of view.</summary>
		[iOS (26, 0), NoMacCatalyst, NoTV, NoMac]
		LowLatency = 6,
		/// <summary>The device determines the stabilization mode.</summary>
		Auto = -1,
	}

	/// <summary>Enumerates constants relating to the device's autofocus system.</summary>
	[Introduced (PlatformName.MacCatalyst, 14, 0)]
	[TV (17, 0)]
	[Native]
	public enum AVCaptureAutoFocusSystem : long {
		/// <summary>Autofocus is not available.</summary>
		None,
		/// <summary>Autofocus by way of contrast detection, which requires a focus scan.</summary>
		ContrastDetection,
		/// <summary>Autofocus by way of phase detection, which often can be done without a focus scan.</summary>
		PhaseDetection,
	}

	/// <summary>Enumerates ways that a capture session can be interrupted.</summary>
	[Introduced (PlatformName.MacCatalyst, 14, 0)]
	[TV (17, 0)]
	[Native]
	[NoMac]
	public enum AVCaptureSessionInterruptionReason : long {
		/// <summary>Indicates that the app was sent to the background while capturing.</summary>
		VideoDeviceNotAvailableInBackground = 1,
		/// <summary>Indicates that another client began using the audio capture device.</summary>
		AudioDeviceInUseByAnotherClient = 2,
		/// <summary>Indicates that another client began using the video capture device.</summary>
		VideoDeviceInUseByAnotherClient = 3,
		/// <summary>Indicates that the app was displayed in Slide Over, Split View, or PIP mode, which would result in resource contention and degraded capture quality.</summary>
		VideoDeviceNotAvailableWithMultipleForegroundApps = 4,
		/// <summary>System pressure, such as excessive temperature, made the video device unavailable.</summary>
		[MacCatalyst (14, 0)]
		VideoDeviceNotAvailableDueToSystemPressure = 5,
		/// <summary>Sensitive content mitigation interrupted the capture session.</summary>
		[MacCatalyst (26, 0), TV (26, 0), NoMac, iOS (26, 0)]
		SensitiveContentMitigationActivated = 6,
	}

	/// <summary>Enumerates the quality of speech synthesis.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVSpeechSynthesisVoiceQuality : long {
		/// <summary>Uses the default-quality version of the voice.</summary>
		Default = 1,
		/// <summary>Uses the enhanced-quality version of the voice.</summary>
		Enhanced = 2,
		/// <summary>Uses the premium-quality version of the voice.</summary>
		[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
		Premium = 3,
	}

	/// <summary>Determines which extra input frames the audio converter uses for priming.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVAudioConverterPrimeMethod : long {
		/// <summary>Uses both leading and trailing input frames.</summary>
		Pre = 0,
		/// <summary>Uses trailing input frames and treats the leading frames as silence.</summary>
		Normal = 1,
		/// <summary>Uses no extra input frames and treats both leading and trailing frames as silence.</summary>
		None = 2,
	}

	/// <summary>Indicates whether the converter's input block can supply more audio.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVAudioConverterInputStatus : long {
		/// <summary>The input block supplied audio data.</summary>
		HaveData = 0,
		/// <summary>No input is available now, but the input block may supply more later.</summary>
		NoDataNow = 1,
		/// <summary>The input stream ended and won't supply more audio.</summary>
		EndOfStream = 2,
	}

	/// <summary>Reports the result of an audio conversion request.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVAudioConverterOutputStatus : long {
		/// <summary>The converter filled the requested output buffer.</summary>
		HaveData = 0,
		/// <summary>The input block couldn't supply enough data to fill the output buffer. The buffer may still contain converted audio.</summary>
		InputRanDry = 1,
		/// <summary>The converter reached the end of the stream and returned no output.</summary>
		EndOfStream = 2,
		/// <summary>An error prevented conversion.</summary>
		Error = 3,
	}

	/// <summary>Controls how a sequencer maps MIDI events into tracks when loading a MIDI file.</summary>
	[MacCatalyst (13, 1)]
	[Flags]
	[Native]
	public enum AVMusicSequenceLoadOptions : ulong {
		/// <summary>Keeps the MIDI file's track layout.</summary>
		PreserveTracks = 0,
		/// <summary>Groups MIDI channel events into tracks by channel rather than by their original track.</summary>
		ChannelsToTracks = (1 << 0),
	}

	/// <summary>Controls how a movie header is written to its destination.</summary>
	[NoTV]
	[MacCatalyst (13, 1)]
	[Flags]
	[Native]
	public enum AVMovieWritingOptions : ulong {
		/// <summary>Writes a new movie header, replacing any existing header but preserving the rest of the file.</summary>
		AddMovieHeaderToDestination = 0,
		/// <summary>Discards the existing contents and writes a reference movie without embedded media data.</summary>
		TruncateDestinationToMovieHeaderOnly = (1 << 0),
	}

	/// <summary>Reports the result of a request to authorize access to protected content.</summary>
	[NoiOS]
	[NoTV]
	[NoMacCatalyst]
	[Native]
	public enum AVContentAuthorizationStatus : long {
		/// <summary>No content authorization request has completed yet.</summary>
		Unknown,
		/// <summary>The authorization request finished. This doesn't indicate whether authorization was granted.</summary>
		Completed,
		/// <summary>The user canceled the authorization request.</summary>
		Cancelled,
		/// <summary>The authorization request didn't finish in time.</summary>
		TimedOut,
		/// <summary>The authorization request couldn't proceed because another asset was being authorized.</summary>
		Busy,
		/// <summary>No authorization method was available.</summary>
		NotAvailable,
		/// <summary>The authorization request failed and can't be retried successfully under the same conditions.</summary>
		NotPossible,
	}

	/// <summary>Controls which direction a sample buffer request reads from its starting sample.</summary>
	[iOS (15, 0)]
	[TV (15, 0)]
	[MacCatalyst (15, 0)]
	[Native]
	public enum AVSampleBufferRequestDirection : long {
		/// <summary>Loads samples in forward order starting at the request's start cursor.</summary>
		Forward = 1,
		/// <summary>Loads only the sample at the request's start cursor, ignoring the limit cursor and sample count settings.</summary>
		None = 0,
		/// <summary>Loads samples in reverse order starting at the request's start cursor.</summary>
		Reverse = -1,
	}

	/// <summary>Enumerates how a sample buffer request is processed.</summary>
	[iOS (15, 0)]
	[TV (15, 0)]
	[MacCatalyst (15, 0)]
	[Native]
	public enum AVSampleBufferRequestMode : long {
		/// <summary>The request is processed immediately.</summary>
		Immediate,
		/// <summary>The request is needed by the time the generator's timebase reaches the sample's presentation time. The generator tries to deliver the data in time, and holds off loading it until it's needed.</summary>
		Scheduled,
		/// <summary>The request is processed when the system has capacity for it.</summary>
		[MacCatalyst (13, 1)]
		Opportunistic = 2,
	}

	/// <summary>Enumerates video capture color spaces.</summary>
	[Introduced (PlatformName.MacCatalyst, 14, 0)]
	[TV (17, 0)]
	[Native]
	public enum AVCaptureColorSpace : long {
		/// <summary>Indicates an RGB color space.</summary>
		Srgb = 0,
		/// <summary>Indicates the DCI-P3 color space with a CIE D65 white point.</summary>
		P3D65 = 1,
		/// <summary>Uses the BT.2020 wide color gamut, a D65 white point, and the Hybrid Log-Gamma transfer function.</summary>
		[Introduced (PlatformName.MacCatalyst, 14, 1)]
		[iOS (14, 1)]
		[NoMac]
		HlgBT2020 = 2,
		/// <summary>Uses BT.2020 primaries and the Apple Log transfer function.</summary>
		[NoMac, NoiOS, NoMacCatalyst]
		AppleLog = 3,
		/// <summary>Uses Apple Gamut primaries and the Apple Log 2 transfer function.</summary>
		[NoMac, iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
		AppleLog2 = 4,
	}

	/// <summary>Enumerates loop count limits.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVMusicTrackLoopCount : long {
		/// <summary>Loops the music track indefinitely.</summary>
		Forever = -1,
	}

	/// <summary>Indicates whether a player is paused, playing, or waiting to play.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVPlayerTimeControlStatus : long {
		/// <summary>Indicates that the player is paused.</summary>
		Paused,
		/// <summary>Indicates that the player is waiting to play at a specified rate.</summary>
		WaitingToPlayAtSpecifiedRate,
		/// <summary>Indicates that the player is playing.</summary>
		Playing,
	}

	/// <summary>Controls whether an audio session presents input and output in the same real-time I/O callback.</summary>
	[NoTV]
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVAudioSessionIOType : long {
		/// <summary>Lets the system choose how to present input and output.</summary>
		NotSpecified = 0,
		/// <summary>Requests that input and output be presented in the same real-time I/O callback.</summary>
		Aggregated = 1,
	}

	/// <summary>Enumerates the states of an <see cref="AVFoundation.AVPlayerLooper" /> object.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVPlayerLooperStatus : long {
		/// <summary>The status of the looper is not currently available.</summary>
		Unknown,
		/// <summary>The looper is ready to play.</summary>
		Ready,
		/// <summary>Looping failed (see <see cref="AVFoundation.AVPlayerLooper.Error" />).</summary>
		Failed,
		/// <summary>Looping has been cancelled.</summary>
		Cancelled,
	}

	/// <summary>Enumerates the actions that can be taken on a content proposal.</summary>
	[NoiOS]
	[NoMac]
	[NoMacCatalyst]
	[Native]
	public enum AVContentProposalAction : long {
		/// <summary>Accept the proposal.</summary>
		Accept,
		/// <summary>Reject the proposal.</summary>
		Reject,
		/// <summary>Defer the decision until later.</summary>
		Defer,
	}

	/// <summary>Enumerates the behaviors of the skip controls of a player view controller.</summary>
	[NoiOS]
	[NoMac]
	[NoMacCatalyst]
	[Native]
	public enum AVPlayerViewControllerSkippingBehavior : long {
		/// <summary>The default skipping behavior.</summary>
		Default = 0,
		/// <summary>Skipping moves to the next or previous item in the playlist, depending on the skip direction.</summary>
		SkipItem,
	}

	/// <summary>Indicates the state of a request for a content key.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVContentKeyRequestStatus : long {
		/// <summary>The request was just created and is waiting for a response.</summary>
		Requesting,
		/// <summary>A response was received and the key is in use. This doesn't establish that the key is valid.</summary>
		Received,
		/// <summary>The key request was renewed. This doesn't establish that the key is valid.</summary>
		Renewed,
		/// <summary>The key request was retried.</summary>
		Retried,
		/// <summary>The key request was canceled.</summary>
		Cancelled,
		/// <summary>The key request failed.</summary>
		Failed,
	}

	/// <summary>Specifies why a content key request may be retried.</summary>
	[MacCatalyst (13, 1)]
	public enum AVContentKeyRequestRetryReason {
		/// <summary>The content key request timed out.</summary>
		[Field ("AVContentKeyRequestRetryReasonTimedOut")]
		TimedOut,
		/// <summary>The response contained a key whose lease already expired.</summary>
		[Field ("AVContentKeyRequestRetryReasonReceivedResponseWithExpiredLease")]
		ReceivedResponseWithExpiredLease,
		/// <summary>The response contained a key that is no longer current.</summary>
		[Field ("AVContentKeyRequestRetryReasonReceivedObsoleteContentKey")]
		ReceivedObsoleteContentKey,
	}

	/// <summary>Enumerates delivery methods for content keys.</summary>
	[MacCatalyst (13, 1)]
	public enum AVContentKeySystem {
		/// <summary>Uses FairPlay Streaming to obtain content keys.</summary>
		[Field ("AVContentKeySystemFairPlayStreaming")]
		FairPlayStreaming = 0,

		/// <summary>Uses a clear content key rather than a FairPlay Streaming key.</summary>
		[MacCatalyst (13, 1)]
		[Field ("AVContentKeySystemClearKey")]
		ClearKey = 1,

		/// <summary>Uses the same key system as <see cref="ClearKey" />.</summary>
		[MacCatalyst (13, 1)]
		[Obsolete ("Use 'AVContentKeySystem.SystemClearKey' instead.")]
		AVContentKeySystemClearKey = ClearKey,

		/// <summary>Uses a token to authorize playback for the associated content key recipients.</summary>
		[MacCatalyst (13, 1)]
		[Field ("AVContentKeySystemAuthorizationToken")]
		AuthorizationToken = 2,
	}

	// Convience enum for native string values 
	/// <summary>Enumerates presets for asset export sessions.</summary>
	[MacCatalyst (13, 1)]
	public enum AVAssetExportSessionPreset {
		/// <summary>Indicates a low quality QuickTime file.</summary>
		[MacCatalyst (13, 1)]
		[Field ("AVAssetExportPresetLowQuality")]
		LowQuality = 0, // AVAssetExportPresetLowQuality

		/// <summary>Indicates a medium quality QuickTime file.</summary>
		[MacCatalyst (13, 1)]
		[Field ("AVAssetExportPresetMediumQuality")]
		MediumQuality = 1, // AVAssetExportPresetMediumQuality

		/// <summary>Indicates the highest quality QuickTime file.</summary>
		[MacCatalyst (13, 1)]
		[Field ("AVAssetExportPresetHighestQuality")]
		HighestQuality = 2, // AVAssetExportPresetHighestQuality

		/// <summary>Indicates 640x480 output.</summary>
		[Field ("AVAssetExportPreset640x480")]
		Preset640x480 = 3, // AVAssetExportPreset640x480

		/// <summary>Indicates 960x540 output.</summary>
		[Field ("AVAssetExportPreset960x540")]
		Preset960x540 = 4, // AVAssetExportPreset960x540

		/// <summary>Indicates 1280x720 output.</summary>
		[Field ("AVAssetExportPreset1280x720")]
		Preset1280x720 = 5, // AVAssetExportPreset1280x720

		/// <summary>Indicates 1920x1080 output.</summary>
		[Field ("AVAssetExportPreset1920x1080")]
		Preset1920x1080 = 6, // AVAssetExportPreset1920x1080

		/// <summary>Indicates 3840x2160 output.</summary>
		[MacCatalyst (13, 1)]
		[Field ("AVAssetExportPreset3840x2160")]
		Preset3840x2160 = 7, // AVAssetExportPreset3840x2160

		/// <summary>Indicates an audio-only m4a file with gapless playback data.</summary>
		[Field ("AVAssetExportPresetAppleM4A")]
		AppleM4A = 8, // AVAssetExportPresetAppleM4A

		/// <summary>Indicates a pass-through export, where possible.</summary>
		[Field ("AVAssetExportPresetPassthrough")]
		Passthrough = 9, // AVAssetExportPresetPassthrough

#if !XAMCORE_5_0
		/// <summary>Refers to the 1920 × 1080 HEVC output settings preset, not the export session preset.</summary>
		[MacCatalyst (13, 1)]
		[Obsolete ("Use 'AVOutputSettingsPreset.PresetHevc1920x1080' instead if you're looking for the 'AVOutputSettingsPresetHEVC1920x1080' constant, or 'Hevc1920x1080' if you're looking for the 'AVAssetExportPresetHEVC1920x1080 constant.")]
		[Field ("AVOutputSettingsPresetHEVC1920x1080")]
		PresetHevc1920x1080 = 11,

		/// <summary>Refers to the 3840 × 2160 HEVC output settings preset, not the export session preset.</summary>
		[MacCatalyst (13, 1)]
		[Obsolete ("Use 'AVOutputSettingsPreset.PresetHevc3840x2160' instead if you're looking for the 'AVOutputSettingsPresetHEVC3840x2160' constant, or 'Hevc3840x2160' if you're looking for the 'AVAssetExportPresetHEVC3840x2160' constant.")]
		[Field ("AVOutputSettingsPresetHEVC3840x2160")]
		PresetHevc3840x2160 = 12,
#endif // !XAMCORE_5_0

		/// <summary>Exports the highest-quality HEVC video and AAC audio at a size appropriate for the device.</summary>
		[MacCatalyst (13, 1)]
		[Field ("AVAssetExportPresetHEVCHighestQuality")]
		HevcHighestQuality,

		/// <summary>Exports 3840 × 2160 HEVC video with AAC audio.</summary>
		[MacCatalyst (13, 1)]
		[Field ("AVAssetExportPresetHEVC3840x2160")]
		Hevc3840x2160,

		/// <summary>Exports 1920 × 1080 HEVC video with AAC audio.</summary>
		[MacCatalyst (13, 1)]
		[Field ("AVAssetExportPresetHEVC1920x1080")]
		Hevc1920x1080,

		/// <summary>Exports Apple ProRes 4444 video with linear PCM audio.</summary>
		[NoTV, MacCatalyst (15, 0), iOS (15, 0)]
		[Field ("AVAssetExportPresetAppleProRes4444LPCM")]
		AppleProRes4444Lpcm,

		/// <summary>Exports 1920 × 1080 HEVC video with an alpha channel and AAC audio.</summary>
		[MacCatalyst (13, 1)]
		[Field ("AVAssetExportPresetHEVC1920x1080WithAlpha")]
		Hevc1920x1080WithAlpha,

		/// <summary>Exports 3840 × 2160 HEVC video with an alpha channel and AAC audio.</summary>
		[MacCatalyst (13, 1)]
		[Field ("AVAssetExportPresetHEVC3840x2160WithAlpha")]
		Hevc3840x2160WithAlpha,

		/// <summary>Exports 7680 × 4320 HEVC video with AAC audio.</summary>
		[NoTV, iOS (26, 0)]
		[MacCatalyst (26, 0)]
		[Field ("AVAssetExportPresetHEVC7680x4320")]
		Hevc7680x4320,

		/// <summary>Exports the highest-quality HEVC video with an alpha channel, plus AAC audio, at a size appropriate for the device.</summary>
		[MacCatalyst (13, 1)]
		[Field ("AVAssetExportPresetHEVCHighestQualityWithAlpha")]
		HevcHighestQualityWithAlpha,

		/// <summary>Exports multiview HEVC video at 960 × 960.</summary>
		[NoTV, iOS (17, 0), MacCatalyst (17, 0)]
		[Field ("AVAssetExportPresetMVHEVC960x960")]
		MvHevc960x960,

		/// <summary>Exports multiview HEVC video at 1440 × 1440.</summary>
		[NoTV, iOS (17, 0), MacCatalyst (17, 0)]
		[Field ("AVAssetExportPresetMVHEVC1440x1440")]
		MvHevc1440x1440,

		/// <summary>Exports 4320 × 2160 HEVC video with AAC audio.</summary>
		[MacCatalyst (26, 0), NoTV, Mac (26, 0), iOS (26, 0)]
		[Field ("AVAssetExportPresetHEVC4320x2160")]
		Hevc4320x2160,

		/// <summary>Exports multiview HEVC video at 4320 × 4320.</summary>
		[MacCatalyst (26, 0), NoTV, Mac (26, 0), iOS (26, 0)]
		[Field ("AVAssetExportPresetMVHEVC4320x4320")]
		MvHevc4320x4320,

		/// <summary>Exports multiview HEVC video at 7680 × 7680.</summary>
		[MacCatalyst (26, 0), NoTV, Mac (26, 0), iOS (26, 0)]
		[Field ("AVAssetExportPresetMVHEVC7680x7680")]
		MvHevc7680x7680,

	}

	/// <summary>Enumerates the presets for output settings.</summary>
	[MacCatalyst (13, 1)]
	public enum AVOutputSettingsPreset {
		/// <summary>Video with a size of 640x480.</summary>
		[Field ("AVOutputSettingsPreset640x480")]
		Preset640x480 = 0,

		/// <summary>Video with a size of 960x540.</summary>
		[Field ("AVOutputSettingsPreset960x540")]
		Preset960x540 = 1,

		/// <summary>Video with a size of 1280x720.</summary>
		[Field ("AVOutputSettingsPreset1280x720")]
		Preset1280x720 = 2,

		/// <summary>Video with a size of 1920x1080.</summary>
		[Field ("AVOutputSettingsPreset1920x1080")]
		Preset1920x1080 = 3,

		/// <summary>Video with a size of 3840x2160.</summary>
		[MacCatalyst (13, 1)]
		[Field ("AVOutputSettingsPreset3840x2160")]
		Preset3840x2160 = 4,

		/// <summary>HEVC video with a size of 1920x1080.</summary>
		[MacCatalyst (13, 1)]
		[Field ("AVOutputSettingsPresetHEVC1920x1080")]
		PresetHevc1920x1080 = 11, // we added the wrong value in the export enum, we use the same so that they can be swap

		/// <summary>HEVC video with a size of 3840x2160.</summary>
		[MacCatalyst (13, 1)]
		[Field ("AVOutputSettingsPresetHEVC3840x2160")]
		PresetHevc3840x2160 = 12, // we added the wrong value in the export enum, we use the same so that they can be swap

		/// <summary>HEVC video with an alpha channel and a size of 1920x1080.</summary>
		[MacCatalyst (13, 1)]
		[Field ("AVOutputSettingsPresetHEVC1920x1080WithAlpha")]
		PresetHevc1920x1080WithAlpha = 13,

		/// <summary>HEVC video with an alpha channel and a size of 3840x2160.</summary>
		[MacCatalyst (13, 1)]
		[Field ("AVOutputSettingsPresetHEVC3840x2160WithAlpha")]
		PresetHevc3840x2160WithAlpha = 14,

		/// <summary>HEVC video with a size of 7680x4320.</summary>
		[NoTV]
		[iOS (26, 0)]
		[MacCatalyst (26, 0)]
		[Field ("AVOutputSettingsPresetHEVC7680x4320")]
		PresetHevc7680x4320 = 15,

		/// <summary>MV-HEVC (multiview) video with a size of 960x960 for each view.</summary>
		[TV (17, 0), MacCatalyst (17, 0), iOS (17, 0)]
		[Field ("AVOutputSettingsPresetMVHEVC960x960")]
		PresetMvHevc960x960 = 16,

		/// <summary>MV-HEVC (multiview) video with a size of 1440x1440 for each view.</summary>
		[TV (17, 0), MacCatalyst (17, 0), iOS (17, 0)]
		[Field ("AVOutputSettingsPresetMVHEVC1440x1440")]
		PresetMvHevc1440x1440 = 17,

		/// <summary>HEVC video with a size of 4320x2160.</summary>
		[MacCatalyst (26, 0), NoTV, Mac (26, 0), iOS (26, 0)]
		[Field ("AVOutputSettingsPresetHEVC4320x2160")]
		Hevc4320x2160 = 18,

		/// <summary>MV-HEVC (multiview) video with a size of 4320x4320 for each view.</summary>
		[MacCatalyst (26, 0), NoTV, Mac (26, 0), iOS (26, 0)]
		[Field ("AVOutputSettingsPresetMVHEVC4320x4320")]
		MvHevc4320x4320 = 19,

		/// <summary>MV-HEVC (multiview) video with a size of 7680x7680 for each view.</summary>
		[MacCatalyst (26, 0), NoTV, Mac (26, 0), iOS (26, 0)]
		[Field ("AVOutputSettingsPresetMVHEVC7680x7680")]
		MvHevc7680x7680 = 20,
	}

	/// <summary>Enumerates depth data accuracy types.</summary>
	[Introduced (PlatformName.MacCatalyst, 14, 0)]
	[Native]
	public enum AVDepthDataAccuracy : long {
		/// <summary>Indicates that the depth data indicate relative depths from depth to depth.</summary>
		Relative = 0,
		/// <summary>Indicates that the depth data indicate distances in the real world.</summary>
		Absolute = 1,
	}

	/// <summary>Enumerates whether manual rendering is done offline or under real-time constraints.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVAudioEngineManualRenderingMode : long {
		/// <summary>Renders audio without real-time constraints, typically to write it to a file.</summary>
		Offline = 0,
		/// <summary>Renders audio on demand under real-time constraints.</summary>
		Realtime = 1,
	}

	/// <summary>Enumerates status of manual rendering.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVAudioEngineManualRenderingStatus : long {
		/// <summary>An error prevented the engine from rendering.</summary>
		Error = -1,
		/// <summary>The engine rendered the requested number of audio frames.</summary>
		Success = 0,
		/// <summary>The input node didn't supply enough audio. The output buffer may still contain audio from other sources.</summary>
		InsufficientDataFromInputNode = 1,
		/// <summary>The engine couldn't render at this time, usually because it was reconfiguring. Try again later.</summary>
		CannotDoInCurrentContext = 2,
	}

	/// <summary>Enumerates the route sharing policies of an audio session.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVAudioSessionRouteSharingPolicy : ulong {
		/// <summary>Follow the standard rules for audio routing.</summary>
		Default = 0,
#if !XAMCORE_5_0
		/// <summary>Deprecated. Use <see cref="LongFormAudio"/> instead.</summary>
		[Deprecated (PlatformName.iOS, 13, 0, message: "Use 'LongFormAudio' instead.")]
		[Deprecated (PlatformName.TvOS, 13, 0, message: "Use 'LongFormAudio' instead.")]
		[Deprecated (PlatformName.MacOSX, 10, 15, message: "Use 'LongFormAudio' instead.")]
		[Deprecated (PlatformName.MacCatalyst, 13, 11, message: "Use 'LongFormAudio' instead.")]
		LongForm = 1,
#endif
		/// <summary>Route to the same output as other long-form audio apps, such as music and podcasts.</summary>
		LongFormAudio = 1,
		/// <summary>Route independently of other apps. Apps shouldn't set this value; the system sets it, for example when a route picker directs video to a wireless route.</summary>
		Independent = 2,
		/// <summary>Route to the same output as other long-form video apps.</summary>
		[NoTV]
		[NoMac]
		[MacCatalyst (14, 0)]
		LongFormVideo = 3,
	}

	/// <summary>Specifies when an audio player node calls the completion handler for scheduled audio.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVAudioPlayerNodeCompletionCallbackType : long {
		/// <summary>Calls the handler after the player consumes the scheduled audio.</summary>
		Consumed = 0,
		/// <summary>Calls the handler after the player renders the scheduled audio, before accounting for downstream latency.</summary>
		Rendered = 1,
		/// <summary>Calls the handler after the audio plays, including downstream processing and device latency. Applies only when the engine renders to or from an audio device.</summary>
		PlayedBack = 2,
	}

	/// <summary>Error codes for manual rendering errors.</summary>
	[MacCatalyst (13, 1)]
	public enum AVAudioEngineManualRenderingError {
		/// <summary>The engine isn't in the manual rendering mode required by the operation.</summary>
		InvalidMode = -80800,
		/// <summary>The engine is already initialized, so its manual rendering mode can't be changed.</summary>
		Initialized = -80801,
		/// <summary>The engine must be running before it can render.</summary>
		NotRunning = -80802,
	}

	/// <summary>Enumerates states for physical image stabilization hardware.</summary>
	[Introduced (PlatformName.MacCatalyst, 14, 0)]
	[TV (17, 0)]
	[Native]
	public enum AVCaptureLensStabilizationStatus : long {
		/// <summary>Indicates that stabilization hardware is not present.</summary>
		Unsupported = 0,
		/// <summary>Indicates that the stabilization hardware is off.</summary>
		Off = 1,
		/// <summary>Indicates that the stabilization hardware is active.</summary>
		Active = 2,
		/// <summary>Indicates that the stabilization hardware reached or exceeded the range that it can stabilize.</summary>
		OutOfRange = 3,
		/// <summary>Indicates that stabilization hardware is present but unavailable.</summary>
		Unavailable = 4,
	}

	/// <summary>Enumerates reasons for dropped capture data.</summary>
	[Introduced (PlatformName.MacCatalyst, 14, 0)]
	[TV (17, 0)]
	[Native]
	public enum AVCaptureOutputDataDroppedReason : long {
		/// <summary>Indicates that no data was dropped.</summary>
		None = 0,
		/// <summary>The output was configured to discard late data, and the app was still processing earlier data when new data was ready.</summary>
		LateData = 1,
		/// <summary>Indicates that buffer memory is full.</summary>
		OutOfBuffers = 2,
		/// <summary>A discontinuity in the capture stream caused data to be lost.</summary>
		Discontinuity = 3,
	}

	/// <summary>Specifies which part of the encoded image to show and whether to apply its pixel aspect ratio.</summary>
	[MacCatalyst (13, 1)]
	public enum AVVideoApertureMode {
		/// <summary>Applies the pixel aspect ratio and crops the image to the clean aperture.</summary>
		[Field ("AVVideoApertureModeCleanAperture")]
		CleanAperture = 0,

		/// <summary>Applies the pixel aspect ratio without cropping to the clean aperture.</summary>
		[Field ("AVVideoApertureModeProductionAperture")]
		ProductionAperture = 1,

		/// <summary>Displays the encoded pixels without correction for pixel aspect ratio or clean aperture.</summary>
		[Field ("AVVideoApertureModeEncodedPixels")]
		EncodedPixels = 2,
	}
	/// <summary>Specifies how readily the system can remove a downloaded asset when it needs storage.</summary>
	[NoTV]
	[MacCatalyst (13, 1)]
	public enum AVAssetDownloadedAssetEvictionPriority {
		/// <summary>Allows the system to evict the asset before assets marked as important.</summary>
		[Field ("AVAssetDownloadedAssetEvictionPriorityDefault")]
		Default = 0,

		/// <summary>Keeps the asset until assets with default priority have been evicted.</summary>
		[Field ("AVAssetDownloadedAssetEvictionPriorityImportant")]
		Important = 1,
	}

	/// <summary>Enumerates where an asset writer input places its media data in the output file.</summary>
	[MacCatalyst (13, 1)]
	public enum AVAssetWriterInputMediaDataLocation {
		/// <summary>The media data is interleaved with the main media data.</summary>
		[Field ("AVAssetWriterInputMediaDataLocationInterleavedWithMainMediaData")]
		InterleavedWithMainMediaData = 0,

		/// <summary>The media data is written before the main media data and isn't interleaved.</summary>
		[Field ("AVAssetWriterInputMediaDataLocationBeforeMainMediaDataNotInterleaved")]
		BeforeMainMediaDataNotInterleaved = 1,

		/// <summary>The media data is sparsely interleaved with the main media data.</summary>
		[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("AVAssetWriterInputMediaDataLocationSparselyInterleavedWithMainMediaData")]
		SparselyInterleavedWithMainMediaData = 2,
	}

	/// <summary>Enumerates the reasons why an export session could not be resumed.</summary>
	[iOS (27, 0), TV (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
	public enum AVAssetExportSessionResumptionFailureReason {
		/// <summary>The export preset doesn't support resuming on this platform.</summary>
		[Field ("AVAssetExportSessionResumptionFailureReasonUnsupportedForPresetOnPlatform")]
		UnsupportedForPresetOnPlatform,

		/// <summary>The temporary directory used by the previous export session no longer exists.</summary>
		[Field ("AVAssetExportSessionResumptionFailureReasonTemporaryDirectoryDoesNotExist")]
		TemporaryDirectoryDoesNotExist,

		/// <summary>The settings of the new export session don't match those of the previous session.</summary>
		[Field ("AVAssetExportSessionResumptionFailureReasonIncompatibleSessionSettings")]
		IncompatibleSessionSettings,

		/// <summary>The contents of the temporary directory aren't compatible with the new export session.</summary>
		[Field ("AVAssetExportSessionResumptionFailureReasonIncompatibleTemporaryDirectoryContents")]
		IncompatibleTemporaryDirectoryContents,
	}

	/// <summary>Enumerates the reasons an external storage device isn't recommended for capture.</summary>
	[iOS (27, 0), TV (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
	public enum AVExternalStorageDeviceReasonNotRecommendedForCaptureUse {
		/// <summary>The device is encrypted.</summary>
		[Field ("AVExternalStorageDeviceReasonNotRecommendedForCaptureUseEncrypted")]
		Encrypted,

		/// <summary>The device uses an unsupported file system.</summary>
		[Field ("AVExternalStorageDeviceReasonNotRecommendedForCaptureUseUnsupportedFileSystem")]
		UnsupportedFileSystem,

		/// <summary>The device has a slow writing speed.</summary>
		[Field ("AVExternalStorageDeviceReasonNotRecommendedForCaptureUseSlowWritingSpeed")]
		SlowWritingSpeed,

		/// <summary>The writing speed of the device isn't known.</summary>
		[Field ("AVExternalStorageDeviceReasonNotRecommendedForCaptureUseUnknownWritingSpeed")]
		UnknownWritingSpeed,
	}

	/// <summary>Enumerates the reasons professional video storage is busy.</summary>
	[iOS (27, 0), TV (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
	public enum AVProVideoStorageBusyReason {
		/// <summary>The storage is adjusting its capacity.</summary>
		[Field ("AVProVideoStorageBusyReasonAdjustingCapacity")]
		AdjustingCapacity,

		/// <summary>The storage is replenishing.</summary>
		[Field ("AVProVideoStorageBusyReasonReplenishing")]
		Replenishing,

		/// <summary>The storage is being used for capturing.</summary>
		[Field ("AVProVideoStorageBusyReasonCapturing")]
		Capturing,
	}

	/// <summary>Identifies scene signals that can influence automatic exposure.</summary>
	[NoMac, iOS (27, 0), TV (27, 0), MacCatalyst (27, 0)]
	[Flags]
	public enum AVCaptureDeviceExposureSignal {
		/// <summary>Subject motion that may require reducing motion blur.</summary>
		[Field ("AVCaptureDeviceExposureSignalSubjectMotion")]
		SubjectMotion = 1,

		/// <summary>Multiple faces that may require greater depth of field.</summary>
		[Field ("AVCaptureDeviceExposureSignalGroupPhoto")]
		GroupPhoto = 2,

		/// <summary>A document scene that may benefit from greater sharpness.</summary>
		[Field ("AVCaptureDeviceExposureSignalDocument")]
		Document = 4,

		/// <summary>Diffraction artifacts that may benefit from an aperture adjustment.</summary>
		[Field ("AVCaptureDeviceExposureSignalStarburst")]
		Starburst = 8,

		/// <summary>Artificial-light flicker that may require coordinating aperture and exposure duration.</summary>
		[Field ("AVCaptureDeviceExposureSignalFlicker")]
		Flicker = 16,
	}

	/// <summary>Constants for known video codecs.</summary>
	[MacCatalyst (15, 0)]
	public enum AVVideoCodecType {
		/// <summary>The H.264 video codec.</summary>
		[Field ("AVVideoCodecTypeH264")]
		H264 = 0,

		/// <summary>JPEG compression for individual video frames.</summary>
		[Field ("AVVideoCodecTypeJPEG")]
		Jpeg = 1,

		/// <summary>The standard Apple ProRes 422 codec for 4:2:2 video.</summary>
		[Field ("AVVideoCodecTypeAppleProRes422")]
		AppleProRes422 = 3,

		/// <summary>The Apple ProRes codec for 4:4:4 video with optional alpha.</summary>
		[Field ("AVVideoCodecTypeAppleProRes4444")]
		AppleProRes4444 = 4,

		/// <summary>The High Efficiency Video Coding (HEVC, or H.265) codec.</summary>
		[Field ("AVVideoCodecTypeHEVC")]
		Hevc = 5,

		/// <summary>The higher-bit-rate variant of Apple ProRes 422.</summary>
		[MacCatalyst (15, 0)]
		[Field ("AVVideoCodecTypeAppleProRes422HQ")]
		AppleProRes422HQ = 6,

		/// <summary>The lower-bit-rate variant of Apple ProRes 422.</summary>
		[MacCatalyst (15, 0)]
		[Field ("AVVideoCodecTypeAppleProRes422LT")]
		AppleProRes422LT = 7,

		/// <summary>The low-bit-rate Apple ProRes 422 variant intended for offline editing.</summary>
		[MacCatalyst (15, 0)]
		[Field ("AVVideoCodecTypeAppleProRes422Proxy")]
		AppleProRes422Proxy = 8,

		/// <summary>The HEVC codec with support for an alpha channel.</summary>
		[MacCatalyst (15, 0)]
		[Field ("AVVideoCodecTypeHEVCWithAlpha")]
		HevcWithAlpha = 9,

		/// <summary>The higher-bit-rate variant of Apple ProRes 4444.</summary>
		[TV (18, 0), MacCatalyst (18, 0), Mac (15, 0), iOS (18, 0)]
		[Field ("AVVideoCodecTypeAppleProRes4444XQ")]
		AppleProRes4444XQ = 10,

		/// <summary>The JPEG XL image codec.</summary>
		[TV (18, 0), MacCatalyst (18, 0), Mac (15, 0), iOS (18, 0)]
		[Field ("AVVideoCodecTypeJPEGXL")]
		JpegXl = 11,

		/// <summary>The Apple ProRes RAW codec for camera sensor data.</summary>
		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("AVVideoCodecTypeAppleProResRAW")]
		AppleProResRaw = 12,

		/// <summary>The higher-bit-rate variant of Apple ProRes RAW.</summary>
		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Field ("AVVideoCodecTypeAppleProResRAWHQ")]
		AppleProResRawHQ = 13,
	}

	/// <summary>Indicates the overall quality of the captured depth data.</summary>
	[Introduced (PlatformName.MacCatalyst, 14, 0)]
	[Native]
	public enum AVDepthDataQuality : long {
		/// <summary>The depth map contains too many invalid values to be considered high quality.</summary>
		Low = 0,
		/// <summary>The values in the depth map are of high overall quality.</summary>
		High = 1,
	}

	/// <summary>Enumerates the factors that contribute to system pressure on a capture device.</summary>
	[Introduced (PlatformName.MacCatalyst, 14, 0)]
	[TV (17, 0)]
	[NoMac]
	[Flags]
	[Native]
	public enum AVCaptureSystemPressureFactors : ulong {
		/// <summary>No factors.</summary>
		None = 0,
		/// <summary>The system temperature is elevated.</summary>
		SystemTemperature = (1 << 0),
		/// <summary>The peak power demand exceeds what the battery can currently supply (for example, with an aged battery), so capture may be throttled to prevent a shutdown.</summary>
		PeakPower = (1 << 1),
		/// <summary>The depth module temperature is elevated.</summary>
		DepthModuleTemperature = (1 << 2),
		/// <summary>The camera temperature is elevated.</summary>
		[iOS (17, 0), MacCatalyst (17, 0)]
		CameraTemperature = (1uL << 3),
		/// <summary>Indicates that the system is 30 seconds away from unexpected power off.</summary>
		[iOS (27, 0), TV (27, 0), MacCatalyst (27, 0)]
		SystemStress = (1uL << 4),
	}

	/// <summary>Indicates which high dynamic range video formats a player may be able to play.</summary>
	[NoMac]
	[MacCatalyst (13, 1)]
	[Native]
	[Flags]
	[Deprecated (PlatformName.MacCatalyst, 26, 0, "Use 'AVPlayer.EligibleForHdrpPlayback' instead.")]
	[Deprecated (PlatformName.iOS, 26, 0, "Use 'AVPlayer.EligibleForHdrpPlayback' instead.")]
	[Deprecated (PlatformName.TvOS, 26, 0, "Use 'AVPlayer.EligibleForHdrpPlayback' instead.")]
	public enum AVPlayerHdrMode : long {
		/// <summary>Hybrid Log-Gamma (HLG) video.</summary>
		Hlg = 0x1,
		/// <summary>HDR10 video.</summary>
		Hdr10 = 0x2,
		/// <summary>Dolby Vision video.</summary>
		DolbyVision = 0x4,
	}

	/// <summary>Specifies options for activating an audio session.</summary>
	[MacCatalyst (13, 1)]
	[Flags]
	[Native]
	public enum AVAudioSessionActivationOptions : ulong {
		/// <summary>No activation options are specified.</summary>
		None = 0x0,
	}

	/// <summary>Options for deactivating an audio session.</summary>
	[iOS (27, 0), TV (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
	[Flags]
	[Native]
	public enum AVAudioSessionDeactivationOptions : ulong {
		/// <summary>No options.</summary>
		None = 0,
		/// <summary>Notifies other apps that were interrupted that the interruption has ended and they may resume playback.</summary>
		[NoMac]
		NotifyOthersOnDeactivation = 1uL << 0,
	}

	/// <summary>Indicates whether the app or the system deactivated the audio session.</summary>
	[NoMac]
	[iOS (27, 0), TV (27, 0), MacCatalyst (27, 0)]
	[Native]
	public enum AVAudioSessionDeactivationSource : long {
		/// <summary>The app requested deactivation.</summary>
		App = 1,
		/// <summary>The system deactivated the session.</summary>
		System = 2,
	}

	/// <summary>Indicates whether the system recommends resuming an interrupted audio session.</summary>
	[NoMac]
	[iOS (27, 0), TV (27, 0), MacCatalyst (27, 0)]
	[Native]
	public enum AVAudioSessionResumptionRecommendation : long {
		/// <summary>The system recommends not resuming.</summary>
		ShouldNotResume = 0,
		/// <summary>The system recommends resuming.</summary>
		ShouldResume = 1,
	}

	/// <summary>Provides a special track ID for applying audio mix input parameters to the entire mix.</summary>
	[iOS (27, 0), TV (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
	public enum AVAudioMixInputParametersTrackID : int {
		/// <summary>Indicates that the input parameters should be applied to the mix of all audio tracks rather than to a single specific audio track.</summary>
		TrackMix = 0,
	}

	/// <summary>Indicates what kind of audio prompts are appropriate alongside other system audio.</summary>
	[Native]
	public enum AVAudioSessionPromptStyle : ulong {
		/// <summary>Don't play prompts because another session is using the microphone.</summary>
		None = 0x6e6f6e65, // 1852796517 - 'none'
		/// <summary>Use brief, preferably nonverbal prompts to minimize disruption to other audio.</summary>
		Short = 0x73687274, // 1936224884 - 'shrt'
		/// <summary>Play prompts normally.</summary>
		Normal = 0x6e726d6c, //1852992876 - 'nrml'
	}

	/// <summary>Enumerates the genders of a synthesized voice.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVSpeechSynthesisVoiceGender : long {
		/// <summary>The gender isn't specified.</summary>
		Unspecified,
		/// <summary>A male voice.</summary>
		Male,
		/// <summary>A female voice.</summary>
		Female,
	}
	/// <summary>Enumerates the trade-offs between photo quality and capture speed.</summary>
	[Introduced (PlatformName.MacCatalyst, 14, 0)]
	[TV (17, 0)]
	[Native]
	public enum AVCapturePhotoQualityPrioritization : long {
		/// <summary>Prioritize capture speed over quality.</summary>
		Speed = 1,
		/// <summary>Balance speed and quality.</summary>
		Balanced = 2,
		/// <summary>Prioritize quality over capture speed.</summary>
		Quality = 3,
	}

	/// <summary>Enumerates the output types an audio environment can render for.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVAudioEnvironmentOutputType : long {
		/// <summary>Choose the output type automatically based on the current audio route.</summary>
		Auto = 0,
		/// <summary>Render for headphones.</summary>
		Headphones = 1,
		/// <summary>Render for the device's built-in speakers.</summary>
		BuiltInSpeakers = 2,
		/// <summary>Render for external speakers.</summary>
		ExternalSpeakers = 3,
	}

	/// <summary>Enumerates how a 3D mixer renders an audio source.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVAudio3DMixingSourceMode : long {
		/// <summary>Spatialize the source if it's mono, otherwise leave it as is.</summary>
		SpatializeIfMono = 0,
		/// <summary>Don't spatialize the source; mix it as is.</summary>
		Bypass = 1,
		/// <summary>Treat the source as a single point in space.</summary>
		PointSource = 2,
		/// <summary>Treat the source as an ambient bed that's fixed relative to the listener's environment.</summary>
		AmbienceBed = 3,
	}

	/// <summary>Enumerates how a point source is rendered when it's inside the listener's head.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum AVAudio3DMixingPointSourceInHeadMode : long {
		/// <summary>The source is rendered as a single mono signal.</summary>
		Mono = 0,
		/// <summary>The source bypasses spatialization and is rendered as is.</summary>
		Bypass = 1,
	}

	/// <summary>Enumerates the types of segment data produced by an asset writer.</summary>
	[TV (14, 0)]
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum AVAssetSegmentType : long {
		/// <summary>The segment is an initialization segment.</summary>
		Initialization = 1,
		/// <summary>The segment is a separable segment (a media segment).</summary>
		Separable = 2,
	}

	/// <summary>Enumerates the audio formats that can be spatialized.</summary>
	[TV (14, 0)]
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Flags]
	[Native]
	public enum AVAudioSpatializationFormats : ulong {
		/// <summary>No formats.</summary>
		None = 0,
		/// <summary>Mono and stereo formats.</summary>
		MonoAndStereo = 3,
		/// <summary>Multichannel formats.</summary>
		Multichannel = 4,
		/// <summary>Mono, stereo, and multichannel formats.</summary>
		MonoStereoAndMultichannel = 7,
	}

	/// <summary>Enumerates the device orientations used to orient stereo audio.</summary>
	[TV (14, 0)]
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum AVAudioStereoOrientation : long {
		/// <summary>No orientation.</summary>
		None = 0,
		/// <summary>The device is in portrait orientation.</summary>
		Portrait = 1,
		/// <summary>The device is in portrait orientation, upside down.</summary>
		PortraitUpsideDown = 2,
		/// <summary>The device is in landscape orientation, with the charging connector on the right.</summary>
		LandscapeRight = 3,
		/// <summary>The device is in landscape orientation, with the charging connector on the left.</summary>
		LandscapeLeft = 4,
	}

	/// <summary>Enumerates the profiles of a file type.</summary>
	[TV (14, 0)]
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	public enum AVFileTypeProfile {
		/// <summary>No profile.</summary>
		[Field (null)]
		None = 0,
		/// <summary>The MPEG-4 profile for Apple HTTP Live Streaming (HLS).</summary>
		[Field ("AVFileTypeProfileMPEG4AppleHLS")]
		Mpeg4AppleHls,
		/// <summary>The MPEG-4 profile compliant with CMAF.</summary>
		[Field ("AVFileTypeProfileMPEG4CMAFCompliant")]
		Mpeg4CmafCompliant,
	}

	/// <summary>Enumerates the audio categories used when arbitrating audio routes.</summary>
	[TV (15, 0)]
	[iOS (15, 0)]
	[MacCatalyst (15, 0)]
	[Native]
	public enum AVAudioRoutingArbitrationCategory : long {
		/// <summary>The app is playing audio.</summary>
		Playback = 0,
		/// <summary>The app is playing and recording audio.</summary>
		PlayAndRecord = 1,
		/// <summary>The app is playing and recording voice audio, such as a phone call.</summary>
		PlayAndRecordVoice = 2,
	}

	/// <summary>Enumerates the types of data in a content key response.</summary>
	[MacCatalyst (13, 1)]
	public enum AVContentKeyResponseDataType {
		/// <summary>The response contains FairPlay Streaming key response data.</summary>
		FairPlayStreamingKeyResponseData,
		/// <summary>The response contains authorization token data.</summary>
		[MacCatalyst (13, 1)]
		AuthorizationTokenData,
	}

	/// <summary>Enumerates the options for a rate change in a delegating playback coordinator.</summary>
	[TV (15, 0)]
	[iOS (15, 0)]
	[MacCatalyst (15, 0)]
	[Flags]
	[Native]
	public enum AVDelegatingPlaybackCoordinatorRateChangeOptions : ulong {
		/// <summary>No options.</summary>
		None = 0,
		/// <summary>Start playback immediately.</summary>
		PlayImmediately = (1uL << 0),
	}

	/// <summary>Enumerates the options for a seek in a delegating playback coordinator.</summary>
	[TV (15, 0)]
	[iOS (15, 0)]
	[MacCatalyst (15, 0)]
	[Flags]
	[Native]
	public enum AVDelegatingPlaybackCoordinatorSeekOptions : ulong {
		/// <summary>No options.</summary>
		None = 0,
		/// <summary>Resume playback immediately after the seek.</summary>
		ResumeImmediately = (1uL << 0),
	}

	/// <summary>Enumerates the microphone modes.</summary>
	[TV (17, 0)]
	[iOS (15, 0)]
	[MacCatalyst (15, 0)]
	[Native]
	public enum AVCaptureMicrophoneMode : long {
		/// <summary>Standard microphone processing.</summary>
		Standard = 0,
		/// <summary>Capture a wider range of sound, including ambient sound.</summary>
		WideSpectrum = 1,
		/// <summary>Isolate the user's voice from background noise.</summary>
		VoiceIsolation = 2,
	}

	/// <summary>Enumerates the system user interfaces for controlling capture.</summary>
	[TV (17, 0)]
	[iOS (15, 0)]
	[MacCatalyst (15, 0)]
	[Native]
	public enum AVCaptureSystemUserInterface : long {
		/// <summary>The system user interface for video effects.</summary>
		VideoEffects = 1,
		/// <summary>The system user interface for microphone modes.</summary>
		MicrophoneModes = 2,
	}

	/// <summary>Enumerates how a player behaves with audiovisual content when the app moves to the background.</summary>
	[TV (15, 0)]
	[iOS (15, 0)]
	[MacCatalyst (15, 0)]
	[Native]
	public enum AVPlayerAudiovisualBackgroundPlaybackPolicy : long {
		/// <summary>The system decides whether playback continues.</summary>
		Automatic = 1,
		/// <summary>Playback pauses.</summary>
		Pauses = 2,
		/// <summary>Playback continues if possible.</summary>
		ContinuesIfPossible = 3,
	}

	/// <summary>Enumerates the reasons coordinated playback was suspended.</summary>
	[TV (15, 0)]
	[iOS (15, 0)]
	[MacCatalyst (15, 0)]
	public enum AVCoordinatedPlaybackSuspensionReason {

		/// <summary>The audio session was interrupted.</summary>
		[Field ("AVCoordinatedPlaybackSuspensionReasonAudioSessionInterrupted")]
		AudioSessionInterrupted,

		/// <summary>The player is recovering from a stall.</summary>
		[Field ("AVCoordinatedPlaybackSuspensionReasonStallRecovery")]
		StallRecovery,

		/// <summary>The player is playing an interstitial.</summary>
		[Field ("AVCoordinatedPlaybackSuspensionReasonPlayingInterstitial")]
		PlayingInterstitial,

		/// <summary>Coordinated playback isn't possible.</summary>
		[Field ("AVCoordinatedPlaybackSuspensionReasonCoordinatedPlaybackNotPossible")]
		CoordinatedPlaybackNotPossible,

		/// <summary>The user must take an action before playback can continue.</summary>
		[Field ("AVCoordinatedPlaybackSuspensionReasonUserActionRequired")]
		UserActionRequired,

		/// <summary>The user is changing the current playback time.</summary>
		[Field ("AVCoordinatedPlaybackSuspensionReasonUserIsChangingCurrentTime")]
		UserIsChangingCurrentTime,
	}

	/// <summary>Enumerates the animations that can be applied to a caption.</summary>
	[iOS (18, 0), MacCatalyst (18, 0)]
	[NoTV]
	[Native]
	public enum AVCaptionAnimation : long {
		/// <summary>No animation.</summary>
		None = 0,
		/// <summary>The caption's characters are revealed one at a time.</summary>
		CharacterReveal = 1,
	}

	/// <summary>Enumerates the font weights of a caption.</summary>
	[iOS (18, 0), MacCatalyst (18, 0)]
	[NoTV]
	[Native]
	public enum AVCaptionFontWeight : long {
		/// <summary>The font weight isn't known.</summary>
		Unknown = 0,
		/// <summary>Normal weight.</summary>
		Normal = 1,
		/// <summary>Bold weight.</summary>
		Bold = 2,
	}

	/// <summary>Enumerates the font styles of a caption.</summary>
	[iOS (18, 0), MacCatalyst (18, 0)]
	[NoTV]
	[Native]
	public enum AVCaptionFontStyle : long {
		/// <summary>The font style isn't known.</summary>
		Unknown = 0,
		/// <summary>Normal (upright) text.</summary>
		Normal = 1,
		/// <summary>Italic text.</summary>
		Italic = 2,
	}

	/// <summary>Enumerates the text decorations that can be applied to a caption.</summary>
	[iOS (18, 0), MacCatalyst (18, 0)]
	[NoTV]
	[Flags]
	[Native]
	public enum AVCaptionDecoration : ulong {
		/// <summary>No decoration.</summary>
		None = 0x0,
		/// <summary>The text is underlined.</summary>
		Underline = 1uL << 0,
		/// <summary>The text has a line through it.</summary>
		LineThrough = 1uL << 1,
		/// <summary>The text has a line above it.</summary>
		Overline = 1uL << 2,
	}

	/// <summary>Enumerates how characters in a caption are combined into a single horizontal run in vertical text.</summary>
	[iOS (18, 0), MacCatalyst (18, 0)]
	[NoTV]
	[Native]
	public enum AVCaptionTextCombine : long {
		/// <summary>Combine all characters.</summary>
		All = -1,
		/// <summary>Don't combine any characters.</summary>
		None = 0,
		/// <summary>Combine runs of one digit.</summary>
		OneDigit = 1,
		/// <summary>Combine runs of up to two digits.</summary>
		TwoDigits = 2,
		/// <summary>Combine runs of up to three digits.</summary>
		ThreeDigits = 3,
		/// <summary>Combine runs of up to four digits.</summary>
		FourDigits = 4,
	}

	/// <summary>Enumerates how caption text is aligned.</summary>
	[iOS (18, 0), MacCatalyst (18, 0)]
	[NoTV]
	[Native]
	public enum AVCaptionTextAlignment : long {
		/// <summary>Align to the start of the line.</summary>
		Start = 0,
		/// <summary>Align to the end of the line.</summary>
		End = 1,
		/// <summary>Center the text.</summary>
		Center = 2,
		/// <summary>Align to the left.</summary>
		Left = 3,
		/// <summary>Align to the right.</summary>
		Right = 4,
	}

	/// <summary>Enumerates the writing modes of a caption region.</summary>
	[iOS (18, 0), MacCatalyst (18, 0)]
	[NoTV]
	[Native]
	public enum AVCaptionRegionWritingMode : long {
		/// <summary>Text flows from left to right, and lines flow from top to bottom.</summary>
		LeftToRightAndTopToBottom = 0,
		/// <summary>Text flows from top to bottom, and lines flow from right to left.</summary>
		TopToBottomAndRightToLeft = 2,
	}

	/// <summary>Enumerates the scroll modes of a caption region.</summary>
	[iOS (18, 0), MacCatalyst (18, 0)]
	[NoTV]
	[Native]
	public enum AVCaptionRegionScroll : long {
		/// <summary>The region doesn't scroll.</summary>
		None = 0,
		/// <summary>New lines scroll up from the bottom of the region.</summary>
		RollUp = 1,
	}

	/// <summary>Enumerates how text is aligned within a caption region, along the block direction.</summary>
	[iOS (18, 0), MacCatalyst (18, 0)]
	[NoTV]
	[Native]
	public enum AVCaptionRegionDisplayAlignment : long {
		/// <summary>Align the text to the start of the region.</summary>
		Before = 0,
		/// <summary>Center the text in the region.</summary>
		Center = 1,
		/// <summary>Align the text to the end of the region.</summary>
		After = 2,
	}

	/// <summary>Enumerates where ruby text is placed relative to its base text.</summary>
	[iOS (18, 0), MacCatalyst (18, 0)]
	[NoTV]
	[Native]
	public enum AVCaptionRubyPosition : long {
		/// <summary>Before the base text.</summary>
		Before = 0,
		/// <summary>After the base text.</summary>
		After = 1,
	}

	/// <summary>Enumerates how ruby text is aligned relative to its base text.</summary>
	[iOS (18, 0), MacCatalyst (18, 0)]
	[NoTV]
	[Native]
	public enum AVCaptionRubyAlignment : long {
		/// <summary>Align to the start of the base text.</summary>
		Start = 0,
		/// <summary>Center over the base text.</summary>
		Center = 1,
		/// <summary>Distribute the characters evenly, with space between them.</summary>
		DistributeSpaceBetween = 2,
		/// <summary>Distribute the characters evenly, with space around them.</summary>
		DistributeSpaceAround = 3,
	}

	/// <summary>Enumerates the states of a caption conversion validator.</summary>
	[iOS (18, 0), MacCatalyst (18, 0)]
	[NoTV]
	[Native]
	public enum AVCaptionConversionValidatorStatus : long {
		/// <summary>The validation hasn't started.</summary>
		Unknown = 0,
		/// <summary>The validation is in progress.</summary>
		Validating = 1,
		/// <summary>The validation has completed.</summary>
		Completed = 2,
		/// <summary>The validation was stopped.</summary>
		Stopped = 3,
	}

	/// <summary>Enumerates how a virtual capture device switches its primary constituent device.</summary>
	[TV (17, 0)]
	[MacCatalyst (15, 0)]
	[iOS (15, 0)]
	[Native]
	public enum AVCapturePrimaryConstituentDeviceSwitchingBehavior : long {
		/// <summary>Switching isn't supported.</summary>
		Unsupported = 0,
		/// <summary>The device switches automatically.</summary>
		Auto = 1,
		/// <summary>The device only switches under specific conditions.</summary>
		Restricted = 2,
		/// <summary>The device doesn't switch.</summary>
		Locked = 3,
	}

	/// <summary>Enumerates the conditions under which a virtual device is allowed to switch its primary constituent device when switching is restricted.</summary>
	[TV (17, 0)]
	[MacCatalyst (15, 0)]
	[iOS (15, 0)]
	[Flags]
	[Native]
	public enum AVCapturePrimaryConstituentDeviceRestrictedSwitchingBehaviorConditions : ulong {
		/// <summary>Disallow fallback switching. Switching needed to satisfy the requested zoom factor is still allowed.</summary>
		None = 0x0,
		/// <summary>Allow switching when the video zoom changes.</summary>
		VideoZoomChanged = 1uL << 0,
		/// <summary>Allow switching when the focus mode changes.</summary>
		FocusModeChanged = 1uL << 1,
		/// <summary>Allow switching when the exposure mode changes.</summary>
		ExposureModeChanged = 1uL << 2,
	}

	/// <summary>Enumerates the audio rendering modes of an audio session.</summary>
	[TV (17, 2), Mac (14, 2), iOS (17, 2), MacCatalyst (17, 2)]
	[Native]
	public enum AVAudioSessionRenderingMode : long {
		/// <summary>The default mode when no asset is loaded or playing.</summary>
		NotApplicable = 0,
		/// <summary>Mono or stereo audio.</summary>
		MonoStereo = 1,
		/// <summary>Surround audio.</summary>
		Surround = 2,
		/// <summary>Fallback mode when the content is a Dolby variant but the hardware can't play it.</summary>
		SpatialAudio = 3,
		/// <summary>Dolby Audio.</summary>
		DolbyAudio = 4,
		/// <summary>Dolby Atmos.</summary>
		DolbyAtmos = 5,
	}

	/// <summary>Enumerates the MIDI control change message types.</summary>
	[TV (16, 0), iOS (16, 0), MacCatalyst (16, 0)]
	[Native]
	[NativeName ("AVMIDIControlChangeMessageType")]
	public enum AVMidiControlChangeMessageType : long {
		/// <summary>Selects a bank of sounds.</summary>
		BankSelect = 0,
		/// <summary>The modulation wheel.</summary>
		ModWheel = 1,
		/// <summary>The breath controller.</summary>
		Breath = 2,
		/// <summary>The foot controller.</summary>
		Foot = 4,
		/// <summary>The time it takes to glide between notes.</summary>
		PortamentoTime = 5,
		/// <summary>The data entry value, used with registered parameter numbers (RPN).</summary>
		DataEntry = 6,
		/// <summary>The channel volume.</summary>
		Volume = 7,
		/// <summary>The stereo balance.</summary>
		Balance = 8,
		/// <summary>The stereo pan position.</summary>
		Pan = 10,
		/// <summary>The expression controller, a secondary volume control.</summary>
		Expression = 11,
		/// <summary>The sustain pedal.</summary>
		Sustain = 64,
		/// <summary>Turns portamento (gliding between notes) on or off.</summary>
		Portamento = 65,
		/// <summary>The sostenuto pedal.</summary>
		Sostenuto = 66,
		/// <summary>The soft pedal.</summary>
		Soft = 67,
		/// <summary>The legato pedal.</summary>
		LegatoPedal = 68,
		/// <summary>The second hold pedal.</summary>
		Hold2Pedal = 69,
		/// <summary>The sound filter resonance.</summary>
		FilterResonance = 71,
		/// <summary>The sound release time.</summary>
		ReleaseTime = 72,
		/// <summary>The sound attack time.</summary>
		AttackTime = 73,
		/// <summary>The sound brightness.</summary>
		Brightness = 74,
		/// <summary>The sound decay time.</summary>
		DecayTime = 75,
		/// <summary>The vibrato rate.</summary>
		VibratoRate = 76,
		/// <summary>The vibrato depth.</summary>
		VibratoDepth = 77,
		/// <summary>The vibrato delay.</summary>
		VibratoDelay = 78,
		/// <summary>The reverb send level.</summary>
		ReverbLevel = 91,
		/// <summary>The chorus send level.</summary>
		ChorusLevel = 93,
		/// <summary>The least significant byte of the registered parameter number (RPN).</summary>
		RpnLsb = 100,
		/// <summary>The most significant byte of the registered parameter number (RPN).</summary>
		RpnMsb = 101,
		/// <summary>Silences all sounds on the channel immediately.</summary>
		AllSoundOff = 120,
		/// <summary>Resets all controllers to their default values.</summary>
		ResetAllControllers = 121,
		/// <summary>Turns off all notes that are currently on.</summary>
		AllNotesOff = 123,
		/// <summary>Turns omni mode off.</summary>
		OmniModeOff = 124,
		/// <summary>Turns omni mode on.</summary>
		OmniModeOn = 125,
		/// <summary>Turns mono mode on.</summary>
		MonoModeOn = 126,
		/// <summary>Turns mono mode off (polyphonic mode).</summary>
		MonoModeOff = 127,
	}

	/// <summary>Enumerates the MIDI meta event types.</summary>
	[TV (16, 0), iOS (16, 0), MacCatalyst (16, 0)]
	[Native]
	[NativeName ("AVMIDIMetaEventType")]
	public enum AVMidiMetaEventType : long {
		/// <summary>A sequence number.</summary>
		SequenceNumber = 0,
		/// <summary>Text of any kind.</summary>
		Text = 1,
		/// <summary>A copyright notice.</summary>
		Copyright = 2,
		/// <summary>The name of the sequence or track.</summary>
		TrackName = 3,
		/// <summary>The name of an instrument.</summary>
		Instrument = 4,
		/// <summary>A lyric.</summary>
		Lyric = 5,
		/// <summary>A marker.</summary>
		Marker = 6,
		/// <summary>A cue point.</summary>
		CuePoint = 7,
		/// <summary>A MIDI channel prefix.</summary>
		MidiChannel = 32,
		/// <summary>A MIDI port.</summary>
		MidiPort = 33,
		/// <summary>The end of a track.</summary>
		EndOfTrack = 47,
		/// <summary>A tempo change.</summary>
		Tempo = 81,
		/// <summary>An SMPTE time offset.</summary>
		SmpteOffset = 84,
		/// <summary>A time signature.</summary>
		TimeSignature = 88,
		/// <summary>A key signature.</summary>
		KeySignature = 89,
		/// <summary>A sequencer-specific (proprietary) event.</summary>
		ProprietaryEvent = 127,
	}

	/// <summary>Enumerates the speech activity events detected by voice processing.</summary>
	[TV (17, 0), iOS (17, 0), MacCatalyst (17, 0)]
	[Native]
	public enum AVAudioVoiceProcessingSpeechActivityEvent : long {
		/// <summary>Speech has started.</summary>
		Started = 0,
		/// <summary>Speech has ended.</summary>
		Ended = 1,
	}

	/// <summary>Enumerates the authorization statuses for using a Personal Voice.</summary>
	[TV (17, 0), iOS (17, 0), MacCatalyst (17, 0)]
	[Native]
	public enum AVSpeechSynthesisPersonalVoiceAuthorizationStatus : ulong {
		/// <summary>The user hasn't been asked yet.</summary>
		NotDetermined,
		/// <summary>The user denied access.</summary>
		Denied,
		/// <summary>Personal Voice isn't supported on this device.</summary>
		Unsupported,
		/// <summary>The user granted access.</summary>
		Authorized,
	}

	/// <summary>Enumerates the traits of a synthesized voice.</summary>
	[TV (17, 0), iOS (17, 0), MacCatalyst (17, 0)]
	[Native]
	public enum AVSpeechSynthesisVoiceTraits : ulong {
		/// <summary>No traits.</summary>
		None = 0x0,
		/// <summary>The voice is a novelty voice.</summary>
		IsNoveltyVoice = 1uL << 0,
		/// <summary>The voice is a Personal Voice.</summary>
		IsPersonalVoice = 1uL << 1,
	}
	/// <summary>Enumerates how alternate audio tracks are handled when exporting with an <see cref="AVAssetExportSession" />.</summary>
	[TV (16, 0), iOS (16, 0), MacCatalyst (16, 0)]
	[Native, Flags]
	public enum AVAssetTrackGroupOutputHandling : ulong {
		/// <summary>No special handling; the default behavior applies.</summary>
		None = 0x0,
		/// <summary>Preserve all alternate tracks in a group, instead of only the one selected for playback.</summary>
		PreserveAlternateTracks = (1uL << 0),
		/// <summary>The default handling. Same as <see cref="None"/>.</summary>
		DefaultPolicy = None,
	}

	/// <summary>Enumerates the types of marker produced during speech synthesis.</summary>
	[TV (16, 0), iOS (16, 0), MacCatalyst (16, 0)]
	[Native]
	public enum AVSpeechSynthesisMarkerMark : long {
		/// <summary>A marker for a phoneme.</summary>
		Phoneme,
		/// <summary>A marker for a word.</summary>
		Word,
		/// <summary>A marker for a sentence.</summary>
		Sentence,
		/// <summary>A marker for a paragraph.</summary>
		Paragraph,
		/// <summary>A marker for a bookmark.</summary>
		Bookmark,
	}

	/// <summary>Enumerates how much other audio is reduced while voice processing is active.</summary>
	[NoTV, iOS (17, 0), MacCatalyst (17, 0)]
	[Native]
	public enum AVAudioVoiceProcessingOtherAudioDuckingLevel : long {
		/// <summary>Use the system's default ducking level.</summary>
		Default = 0,
		/// <summary>Apply the minimum amount of ducking.</summary>
		Min = 10,
		/// <summary>Apply a moderate amount of ducking.</summary>
		Mid = 20,
		/// <summary>Apply the maximum amount of ducking.</summary>
		Max = 30,
	}

	/// <summary>Enumerates whether a photo output is ready to capture a photo.</summary>
	[TV (17, 0), MacCatalyst (17, 0), iOS (17, 0)]
	[Native]
	public enum AVCapturePhotoOutputCaptureReadiness : long {
		/// <summary>The capture session isn't running.</summary>
		SessionNotRunning = 0,
		/// <summary>The output is ready to capture a photo.</summary>
		Ready = 1,
		/// <summary>The output isn't ready, but will be shortly.</summary>
		NotReadyMomentarily = 2,
		/// <summary>The output isn't ready because it's waiting for a capture to finish.</summary>
		NotReadyWaitingForCapture = 3,
		/// <summary>The output isn't ready because it's waiting for photo processing to finish.</summary>
		NotReadyWaitingForProcessing = 4,
	}

	/// <summary>Enumerates where a looped item is placed relative to the existing items in the queue.</summary>
	[TV (17, 0), iOS (17, 0), MacCatalyst (17, 0)]
	[Native]
	public enum AVPlayerLooperItemOrdering : long {
		/// <summary>Before the existing items.</summary>
		PrecedeExistingItems = 0,
		/// <summary>After the existing items.</summary>
		FollowExistingItems = 1,
	}

	/// <summary>Enumerates the content protection status of an external display.</summary>
	[TV (17, 4), Mac (14, 4), iOS (17, 4), MacCatalyst (17, 4)]
	[Native]
	public enum AVExternalContentProtectionStatus : long {
		/// <summary>The status is still being determined.</summary>
		Pending = 0,
		/// <summary>The protection is sufficient to play the content.</summary>
		Sufficient = 1,
		/// <summary>The protection isn't sufficient to play the content.</summary>
		Insufficient = 2,
	}

	/// <summary>Enumerates the statuses of an asset list response for an interstitial event.</summary>
	[TV (16, 4), iOS (16, 4), MacCatalyst (16, 4)]
	[Native]
	public enum AVPlayerInterstitialEventAssetListResponseStatus : long {
		/// <summary>The asset list is available.</summary>
		Available = 0,
		/// <summary>The asset list was cleared.</summary>
		Cleared = 1,
		/// <summary>The asset list isn't available.</summary>
		Unavailable = 2,
	}

	/// <summary>Enumerates the kinds of special playback configurations an asset can require.</summary>
	[TV (16, 0), iOS (16, 0), MacCatalyst (16, 0)]
	enum AVAssetPlaybackConfigurationOption {
		/// <summary>The asset contains stereoscopic video.</summary>
		[Field ("AVAssetPlaybackConfigurationOptionStereoVideo")]
		StereoVideo,

		/// <summary>The asset contains stereoscopic video with multiple views.</summary>
		[Field ("AVAssetPlaybackConfigurationOptionStereoMultiviewVideo")]
		StereoMultiviewVideo,

		/// <summary>The asset contains spatial video.</summary>
		[MacCatalyst (18, 0), TV (18, 0), Mac (15, 0), iOS (18, 0)]
		[Field ("AVAssetPlaybackConfigurationOptionSpatialVideo")]
		SpatialVideo,

		/// <summary>The asset contains video with a non-rectilinear projection.</summary>
		[MacCatalyst (26, 0), NoTV, Mac (26, 0), iOS (26, 0)]
		[Field ("AVAssetPlaybackConfigurationOptionNonRectilinearProjection")]
		NonRectilinearProjection,

		/// <summary>The asset contains Apple Immersive Video.</summary>
		[NoMacCatalyst, NoTV, Mac (26, 0), NoiOS]
		[Field ("AVAssetPlaybackConfigurationOptionAppleImmersiveVideo")]
		AppleImmersiveVideo,
	}

	/// <summary>Enumerates the cues of an interstitial event.</summary>
	[TV (16, 0), iOS (16, 0), MacCatalyst (16, 0)]
	enum AVPlayerInterstitialEventCue {
		/// <summary>No cue.</summary>
		[Field ("AVPlayerInterstitialEventNoCue")]
		NoCue,

		/// <summary>The interstitial event plays before primary playback starts.</summary>
		[Field ("AVPlayerInterstitialEventJoinCue")]
		JoinCue,

		/// <summary>The interstitial event plays after primary playback ends without an error.</summary>
		[Field ("AVPlayerInterstitialEventLeaveCue")]
		LeaveCue,
	}

	/// <summary>Enumerates how an interstitial event occupies the integrated timeline.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	public enum AVPlayerInterstitialEventTimelineOccupancy : long {
		/// <summary>The event occupies a single point on the integrated timeline.</summary>
		SinglePoint = 0,
		/// <summary>The event fills a range of the integrated timeline.</summary>
		Fill = 1,
	}

	/// <summary>Enumerates the presets of a tag collection video output.</summary>
	// Yes, this type is in AVFoundation, not CoreMedia
	[TV (17, 2), Mac (14, 2), iOS (17, 2), MacCatalyst (17, 2)]
	public enum CMTagCollectionVideoOutputPreset : uint {
		/// <summary>Monoscopic (single view) video.</summary>
		Monoscopic,
		/// <summary>Stereoscopic (two view) video.</summary>
		Stereoscopic,
	}

	/// <summary>Enumerates the priority of network resources used by a player.</summary>
	[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
	[Native]
	public enum AVPlayerNetworkResourcePriority : long {
		/// <summary>The default priority.</summary>
		Default = 0,
		/// <summary>Low priority.</summary>
		Low = 1,
		/// <summary>High priority.</summary>
		High = 2,
	}

	/// <summary>Enumerates the states of a skippable interstitial event.</summary>
	[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
	[Native]
	public enum AVPlayerInterstitialEventSkippableEventState : long {
		/// <summary>The event can't be skipped.</summary>
		NotSkippable = 0,
		/// <summary>The event isn't eligible to be skipped yet, but will become eligible eventually.</summary>
		NotYetEligible = 1,
		/// <summary>The event can be skipped now.</summary>
		Eligible = 2,
		/// <summary>The event could be skipped before, but not anymore.</summary>
		NoLongerEligible = 3,
	}

	/// <summary>Enumerates the content sources of spatial audio, used to tell the system how audio was captured or authored.</summary>
	[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
	[Native]
	public enum AVAudioContentSource : long {
		/// <summary>The content source isn't specified.</summary>
		Unspecified = -1,
		/// <summary>Reserved for future use.</summary>
		Reserved = 0,
		/// <summary>Traditional (non-spatial) content captured with Apple devices.</summary>
		AppleCaptureTraditional = 1,
		/// <summary>Spatial content captured with Apple devices.</summary>
		AppleCaptureSpatial = 2,
		/// <summary>Enhanced spatial content captured with Apple devices.</summary>
		AppleCaptureSpatialEnhanced = 3,
		/// <summary>Traditional (non-spatial) music content from Apple Music.</summary>
		AppleMusicTraditional = 4,
		/// <summary>Spatial music content from Apple Music.</summary>
		AppleMusicSpatial = 5,
		/// <summary>Traditional (non-spatial) audio/video content from Apple, mixed offline.</summary>
		AppleAVTraditionalOffline = 6,
		/// <summary>Spatial audio/video content from Apple, mixed offline.</summary>
		AppleAVSpatialOffline = 7,
		/// <summary>Traditional (non-spatial) live audio/video content from Apple.</summary>
		AppleAVTraditionalLive = 8,
		/// <summary>Spatial live audio/video content from Apple.</summary>
		AppleAVSpatialLive = 9,
		/// <summary>Apple content that is passed through without additional processing.</summary>
		ApplePassthrough = 10,
		/// <summary>Traditional (non-spatial) content captured by an app.</summary>
		CaptureTraditional = 33,
		/// <summary>Spatial content captured by an app.</summary>
		CaptureSpatial = 34,
		/// <summary>Enhanced spatial content captured by an app.</summary>
		CaptureSpatial_Enhanced = 35,
		/// <summary>Traditional (non-spatial) music content.</summary>
		MusicTraditional = 36,
		/// <summary>Spatial music content.</summary>
		MusicSpatial = 37,
		/// <summary>Traditional (non-spatial) audio/video content, mixed offline.</summary>
		AVTraditionalOffline = 38,
		/// <summary>Spatial audio/video content, mixed offline.</summary>
		AVSpatialOffline = 39,
		/// <summary>Traditional (non-spatial) live audio/video content.</summary>
		AVTraditionalLive = 40,
		/// <summary>Spatial live audio/video content.</summary>
		AVSpatialLive = 41,
		/// <summary>Content that is passed through without additional processing.</summary>
		Passthrough = 42,
		/// <summary>Podcast or audiobook audio in a traditional channel-based format.</summary>
		[MacCatalyst (27, 3), TV (27, 3), Mac (27, 3), iOS (27, 3)]
		PodcastAudiobookTraditional = 43,
		/// <summary>Spatial podcast or audiobook audio.</summary>
		[MacCatalyst (27, 3), TV (27, 3), Mac (27, 3), iOS (27, 3)]
		PodcastAudiobookSpatial = 44,
		/// <summary>An alarm sound in a traditional channel-based format.</summary>
		[MacCatalyst (27, 3), TV (27, 3), Mac (27, 3), iOS (27, 3)]
		AlarmTraditional = 45,
		/// <summary>A spatial alarm sound.</summary>
		[MacCatalyst (27, 3), TV (27, 3), Mac (27, 3), iOS (27, 3)]
		AlarmSpatial = 46,
		/// <summary>A ringtone in a traditional channel-based format.</summary>
		[MacCatalyst (27, 3), TV (27, 3), Mac (27, 3), iOS (27, 3)]
		RingtoneTraditional = 47,
		/// <summary>A spatial ringtone.</summary>
		[MacCatalyst (27, 3), TV (27, 3), Mac (27, 3), iOS (27, 3)]
		RingtoneSpatial = 48,
		/// <summary>A spoken system response in a traditional channel-based format.</summary>
		[MacCatalyst (27, 3), TV (27, 3), Mac (27, 3), iOS (27, 3)]
		SpokenResponseTraditional = 49,
		/// <summary>A spatial spoken system response.</summary>
		[MacCatalyst (27, 3), TV (27, 3), Mac (27, 3), iOS (27, 3)]
		SpokenResponseSpatial = 50,
		/// <summary>A user-interface feedback sound in a traditional channel-based format.</summary>
		[MacCatalyst (27, 3), TV (27, 3), Mac (27, 3), iOS (27, 3)]
		FeedbackSoundTraditional = 51,
		/// <summary>A spatial user-interface feedback sound.</summary>
		[MacCatalyst (27, 3), TV (27, 3), Mac (27, 3), iOS (27, 3)]
		FeedbackSoundSpatial = 52,
		/// <summary>Another system sound in a traditional channel-based format.</summary>
		[MacCatalyst (27, 3), TV (27, 3), Mac (27, 3), iOS (27, 3)]
		OtherSystemSoundTraditional = 53,
		/// <summary>Another spatial system sound.</summary>
		[MacCatalyst (27, 3), TV (27, 3), Mac (27, 3), iOS (27, 3)]
		OtherSystemSoundSpatial = 54,
	}

	/// <summary>Enumerates the dynamic range control configurations for audio.</summary>
	[MacCatalyst (26, 0), TV (26, 0), Mac (26, 0), iOS (26, 0)]
	[Native]
	public enum AVAudioDynamicRangeControlConfiguration : long {
		/// <summary>No dynamic range control.</summary>
		None = 0,
		/// <summary>Dynamic range control tuned for music.</summary>
		Music = 1,
		/// <summary>Dynamic range control tuned for speech.</summary>
		Speech = 2,
		/// <summary>Dynamic range control tuned for movies.</summary>
		Movie = 3,
		/// <summary>Dynamic range control tuned for captured audio.</summary>
		Capture = 4,
	}

	/// <summary>Enumerates the aspect ratios supported for capture.</summary>
	[NoTV, NoMacCatalyst, NoMac, iOS (26, 0)]
	public enum AVCaptureAspectRatio {
		/// <summary>A 1:1 (square) aspect ratio.</summary>
		[Field ("AVCaptureAspectRatio1x1")]
		OneByOne1x1,

		/// <summary>A 16:9 aspect ratio.</summary>
		[Field ("AVCaptureAspectRatio16x9")]
		SixteenByNine16x9,

		/// <summary>A 9:16 aspect ratio.</summary>
		[Field ("AVCaptureAspectRatio9x16")]
		NineBySixteen9x16,

		/// <summary>A 4:3 aspect ratio.</summary>
		[Field ("AVCaptureAspectRatio4x3")]
		FourByThree4x3,

		/// <summary>A 3:4 aspect ratio.</summary>
		[Field ("AVCaptureAspectRatio3x4")]
		ThreeByFour3x4,
	}

	/// <summary>Enumerates the preset white balance temperature and tint values.</summary>
	[TV (26, 0), NoMac, MacCatalyst (26, 0), iOS (26, 0)]
	[BackingFieldType (typeof (AVCaptureWhiteBalanceTemperatureAndTintValues))]
	public enum AVCaptureWhiteBalanceTemperatureAndTintValue {
		/// <summary>Values for tungsten lighting.</summary>
		[Field ("AVCaptureWhiteBalanceTemperatureAndTintValuesTungsten")]
		Tungsten,

		/// <summary>Values for fluorescent lighting.</summary>
		[Field ("AVCaptureWhiteBalanceTemperatureAndTintValuesFluorescent")]
		Fluorescent,

		/// <summary>Values for daylight.</summary>
		[Field ("AVCaptureWhiteBalanceTemperatureAndTintValuesDaylight")]
		Daylight,

		/// <summary>Values for cloudy conditions.</summary>
		[Field ("AVCaptureWhiteBalanceTemperatureAndTintValuesCloudy")]
		Cloudy,

		/// <summary>Values for shade.</summary>
		[Field ("AVCaptureWhiteBalanceTemperatureAndTintValuesShadow")]
		Shadow,
	}

	/// <summary>Enumerates the states of an external sync device.</summary>
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[Native]
	public enum AVExternalSyncDeviceStatus : long {
		/// <summary>The device isn't available.</summary>
		Unavailable = 0,
		/// <summary>The device is ready.</summary>
		Ready = 1,
		/// <summary>The device is calibrating.</summary>
		Calibrating = 2,
		/// <summary>The device is synchronized to the external signal.</summary>
		ActiveSync = 3,
		/// <summary>The device is free-running without synchronization to the external signal.</summary>
		FreeRunSync = 4,
	}

	/// <summary>Enumerates the types of timecode sources.</summary>
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[Native]
	public enum AVCaptureTimecodeSourceType : long {
		/// <summary>The timecode is derived from a frame count.</summary>
		FrameCount = 0,
		/// <summary>The timecode is derived from the real-time clock.</summary>
		RealTimeClock = 1,
		/// <summary>The timecode comes from an external source.</summary>
		External = 2,
	}

	/// <summary>Enumerates the synchronization states of a timecode generator.</summary>
	[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
	[Native]
	public enum AVCaptureTimecodeGeneratorSynchronizationStatus : long {
		/// <summary>The status isn't known.</summary>
		Unknown = 0,
		/// <summary>A timecode source was selected.</summary>
		SourceSelected = 1,
		/// <summary>The generator is synchronizing with its source.</summary>
		Synchronizing = 2,
		/// <summary>The generator is synchronized with its source.</summary>
		Synchronized = 3,
		/// <summary>Synchronization timed out.</summary>
		TimedOut = 4,
		/// <summary>The timecode source isn't available.</summary>
		SourceUnavailable = 5,
		/// <summary>The timecode source isn't supported.</summary>
		SourceUnsupported = 6,
		/// <summary>Synchronization isn't required.</summary>
		NotRequired = 7,
	}

	/// <summary>Enumerates the playback modes reported in metric events.</summary>
	[iOS (27, 0), TV (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
	[Native]
	public enum AVMetricPlaybackMode : long {
		/// <summary>The content plays locally.</summary>
		Local = 0,
		/// <summary>The content plays on another device using AirPlay.</summary>
		AirPlayVideo = 1,
	}

	/// <summary>Enumerates what a broadcast video output sends in place of a dropped frame.</summary>
	[iOS (27, 0), TV (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
	[Native]
	public enum AVCaptureBroadcastVideoOutputDroppedFrameReplacementPolicy : long {
		/// <summary>Repeat the previous frame.</summary>
		RepeatPreviousFrame = 0,
		/// <summary>Send a black frame.</summary>
		BlackFrame = 1,
	}
}
