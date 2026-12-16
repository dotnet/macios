
#nullable enable

namespace CoreMedia {
	/// <summary>Enumerates the keys of the attachments of a sample buffer.</summary>
	// keys names got changed at some point, but they all refer to a CMSampleBuffer (there is not CMSample obj)
	[MacCatalyst (13, 1)]
	enum CMSampleBufferAttachmentKey {
		/// <summary>Whether the sample isn't a sync sample.</summary>
		[Field ("kCMSampleAttachmentKey_NotSync")]
		NotSync,
		/// <summary>Whether the sample is a partial sync sample.</summary>
		[Field ("kCMSampleAttachmentKey_PartialSync")]
		PartialSync,
		/// <summary>Whether the sample has redundant coding.</summary>
		[Field ("kCMSampleAttachmentKey_HasRedundantCoding")]
		HasRedundantCoding,
		/// <summary>Whether other samples depend on this sample.</summary>
		[Field ("kCMSampleAttachmentKey_IsDependedOnByOthers")]
		IsDependedOnByOthers,
		/// <summary>Whether this sample depends on other samples.</summary>
		[Field ("kCMSampleAttachmentKey_DependsOnOthers")]
		DependsOnOthers,
		/// <summary>Whether samples after this one in decode order can have earlier display times.</summary>
		[Field ("kCMSampleAttachmentKey_EarlierDisplayTimesAllowed")]
		EarlierDisplayTimesAllowed,
		/// <summary>Whether the sample should be displayed immediately.</summary>
		[Field ("kCMSampleAttachmentKey_DisplayImmediately")]
		DisplayImmediately,
		/// <summary>Whether the sample should not be displayed.</summary>
		[Field ("kCMSampleAttachmentKey_DoNotDisplay")]
		DoNotDisplay,
		/// <summary>The HEVC temporal level information of the sample.</summary>
		[MacCatalyst (13, 1)]
		[Field ("kCMSampleAttachmentKey_HEVCTemporalLevelInfo")]
		HevcTemporalLevelInfo,
		/// <summary>Whether the sample is an HEVC temporal sub-layer access sample.</summary>
		[MacCatalyst (13, 1)]
		[Field ("kCMSampleAttachmentKey_HEVCTemporalSubLayerAccess")]
		HevcTemporalSubLayerAccess,
		/// <summary>Whether the sample is an HEVC stepwise temporal sub-layer access sample.</summary>
		[MacCatalyst (13, 1)]
		[Field ("kCMSampleAttachmentKey_HEVCStepwiseTemporalSubLayerAccess")]
		HevcStepwiseTemporalSubLayerAccess,
		/// <summary>The NAL unit type of an HEVC sync sample.</summary>
		[MacCatalyst (13, 1)]
		[Field ("kCMSampleAttachmentKey_HEVCSyncSampleNALUnitType")]
		HevcSyncSampleNalUnitType,
		/// <summary>Whether the decoder should be reset before decoding the buffer.</summary>
		[Field ("kCMSampleBufferAttachmentKey_ResetDecoderBeforeDecoding")]
		ResetDecoderBeforeDecoding,
		/// <summary>Whether the decoder should be drained after decoding the buffer.</summary>
		[Field ("kCMSampleBufferAttachmentKey_DrainAfterDecoding")]
		DrainAfterDecoding,
		/// <summary>The <c>userInfo</c> dictionary for the notification that is posted when the buffer is consumed. Setting this attachment requests that notification.</summary>
		[Field ("kCMSampleBufferAttachmentKey_PostNotificationWhenConsumed")]
		PostNotificationWhenConsumed,
		/// <summary>Whether output should resume after this buffer.</summary>
		[Field ("kCMSampleBufferAttachmentKey_ResumeOutput")]
		ResumeOutput,
		/// <summary>The identifier of a transition the buffer belongs to.</summary>
		[Field ("kCMSampleBufferAttachmentKey_TransitionID")]
		TransitionId,
		/// <summary>The duration to trim from the start of the buffer.</summary>
		[Field ("kCMSampleBufferAttachmentKey_TrimDurationAtStart")]
		TrimDurationAtStart,
		/// <summary>The duration to trim from the end of the buffer.</summary>
		[Field ("kCMSampleBufferAttachmentKey_TrimDurationAtEnd")]
		TrimDurationAtEnd,
		/// <summary>The speed multiplier to apply to the buffer.</summary>
		[Field ("kCMSampleBufferAttachmentKey_SpeedMultiplier")]
		SpeedMultiplier,
		/// <summary>Whether the buffer should be played in reverse.</summary>
		[Field ("kCMSampleBufferAttachmentKey_Reverse")]
		Reverse,
		/// <summary>Whether discontinuities should be filled with silence.</summary>
		[Field ("kCMSampleBufferAttachmentKey_FillDiscontinuitiesWithSilence")]
		FillDiscontinuitiesWithSilence,
		/// <summary>Whether the buffer represents an empty media edit.</summary>
		[Field ("kCMSampleBufferAttachmentKey_EmptyMedia")]
		EmptyMedia,
		/// <summary>Whether the buffer marks the end of the sample sequence, with no further samples expected. Used together with <see cref="EmptyMedia" />.</summary>
		[Field ("kCMSampleBufferAttachmentKey_PermanentEmptyMedia")]
		PermanentEmptyMedia,
		/// <summary>Whether the empty media should be displayed immediately.</summary>
		[Field ("kCMSampleBufferAttachmentKey_DisplayEmptyMediaImmediately")]
		DisplayEmptyMediaImmediately,
		/// <summary>Whether this buffer ends the duration of the previous sample.</summary>
		[Field ("kCMSampleBufferAttachmentKey_EndsPreviousSampleDuration")]
		EndsPreviousSampleDuration,
		/// <summary>The URL of the file that holds the sample data.</summary>
		[Field ("kCMSampleBufferAttachmentKey_SampleReferenceURL")]
		SampleReferenceUrl,
		/// <summary>The byte offset of the sample data in the referenced file.</summary>
		[Field ("kCMSampleBufferAttachmentKey_SampleReferenceByteOffset")]
		SampleReferenceByteOffset,
		/// <summary>The gradual decoder refresh information of the sample.</summary>
		[Field ("kCMSampleBufferAttachmentKey_GradualDecoderRefresh")]
		GradualDecoderRefresh,
		/// <summary>The reason a frame was dropped.</summary>
		[MacCatalyst (13, 1)]
		[Field ("kCMSampleBufferAttachmentKey_DroppedFrameReason")]
		DroppedFrameReason,
		/// <summary>Information about lens stabilization of a still image.</summary>
		[MacCatalyst (13, 1)]
		[Field ("kCMSampleBufferAttachmentKey_StillImageLensStabilizationInfo")]
		StillImageLensStabilizationInfo,
		/// <summary>The camera intrinsic matrix of the sample.</summary>
		[MacCatalyst (13, 1)]
		[Field ("kCMSampleBufferAttachmentKey_CameraIntrinsicMatrix")]
		CameraIntrinsicMatrix,
		/// <summary>Additional information about why a frame was dropped.</summary>
		[MacCatalyst (13, 1)]
		[Field ("kCMSampleBufferAttachmentKey_DroppedFrameReasonInfo")]
		DroppedFrameReasonInfo,
		/// <summary>Whether the encoder should encode the sample as a key frame.</summary>
		[MacCatalyst (13, 1)]
		[Field ("kCMSampleBufferAttachmentKey_ForceKeyFrame")]
		ForceKeyFrame,
		/// <summary>The HDR10+ per-frame metadata of the sample.</summary>
		[TV (16, 0), iOS (16, 0)]
		[MacCatalyst (16, 0)]
		// Declared available at iOS/tvOS 16.0 but only added to the simulator runtimes in a later release.
		[SupportedSimulator ("ios16.1")]
		[SupportedSimulator ("tvos16.1")]
		[Field ("kCMSampleAttachmentKey_HDR10PlusPerFrameData")]
		Hdr10PlusPerFrameData,

		/// <summary>Identifies the SMPTE ST 2094-50 per-frame metadata attachment.</summary>
		[TV (27, 3), Mac (27, 3), iOS (27, 3), MacCatalyst (27, 3)]
		[Field ("kCMSampleAttachmentKey_SMPTE_ST_2094_50Data")]
		SmpteSt209450Data,
	}
}
