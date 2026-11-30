//
// CoreHaptics C# bindings
//
// Authors:
//	Manuel de la Pena Saenz <mandel@microsoft.com>
//
// Copyright 2019 Microsoft Corporation All rights reserved.
//

#nullable enable

namespace CoreHaptics {

	[TV (14, 0)]
	[MacCatalyst (13, 1)]
	public enum CHHapticEventParameterId {
		[Field ("CHHapticEventParameterIDHapticIntensity")]
		HapticIntensity,

		[Field ("CHHapticEventParameterIDHapticSharpness")]
		HapticSharpness,

		[Field ("CHHapticEventParameterIDAttackTime")]
		AttackTime,

		[Field ("CHHapticEventParameterIDDecayTime")]
		DecayTime,

		[Field ("CHHapticEventParameterIDReleaseTime")]
		ReleaseTime,

		[Field ("CHHapticEventParameterIDSustained")]
		Sustained,

		[Field ("CHHapticEventParameterIDAudioVolume")]
		AudioVolume,

		[Field ("CHHapticEventParameterIDAudioPitch")]
		AudioPitch,

		[Field ("CHHapticEventParameterIDAudioPan")]
		AudioPan,

		[Field ("CHHapticEventParameterIDAudioBrightness")]
		AudioBrightness,
	}

	/// <summary>Enumerates the identifiers of parameters that can change while a haptic pattern plays.</summary>
	[TV (14, 0)]
	[MacCatalyst (13, 1)]
	public enum CHHapticDynamicParameterId {
		/// <summary>Scales the intensity of haptic events.</summary>
		[Field ("CHHapticDynamicParameterIDHapticIntensityControl")]
		HapticIntensityControl,

		/// <summary>Scales the sharpness of haptic events.</summary>
		[Field ("CHHapticDynamicParameterIDHapticSharpnessControl")]
		HapticSharpnessControl,

		/// <summary>Scales the attack time of haptic events.</summary>
		[Field ("CHHapticDynamicParameterIDHapticAttackTimeControl")]
		HapticAttackTimeControl,

		/// <summary>Scales the decay time of haptic events.</summary>
		[Field ("CHHapticDynamicParameterIDHapticDecayTimeControl")]
		HapticDecayTimeControl,

		/// <summary>Scales the release time of haptic events.</summary>
		[Field ("CHHapticDynamicParameterIDHapticReleaseTimeControl")]
		HapticReleaseTimeControl,

		/// <summary>Scales the volume of audio events.</summary>
		[Field ("CHHapticDynamicParameterIDAudioVolumeControl")]
		AudioVolumeControl,

		/// <summary>Changes the pan of audio events.</summary>
		[Field ("CHHapticDynamicParameterIDAudioPanControl")]
		AudioPanControl,

		/// <summary>Scales the brightness of audio events.</summary>
		[Field ("CHHapticDynamicParameterIDAudioBrightnessControl")]
		AudioBrightnessControl,

		/// <summary>Changes the pitch of audio events.</summary>
		[Field ("CHHapticDynamicParameterIDAudioPitchControl")]
		AudioPitchControl,

		/// <summary>Scales the attack time of audio events.</summary>
		[Field ("CHHapticDynamicParameterIDAudioAttackTimeControl")]
		AudioAttackTimeControl,

		/// <summary>Scales the decay time of audio events.</summary>
		[Field ("CHHapticDynamicParameterIDAudioDecayTimeControl")]
		AudioDecayTimeControl,

		/// <summary>Scales the release time of audio events.</summary>
		[Field ("CHHapticDynamicParameterIDAudioReleaseTimeControl")]
		AudioReleaseTimeControl,
	}

	[TV (14, 0)]
	[MacCatalyst (13, 1)]
	public enum CHHapticEventType {
		[Field ("CHHapticEventTypeHapticTransient")]
		HapticTransient,

		[Field ("CHHapticEventTypeHapticContinuous")]
		HapticContinuous,

		[Field ("CHHapticEventTypeAudioContinuous")]
		AudioContinuous,

		[Field ("CHHapticEventTypeAudioCustom")]
		AudioCustom,
	}

	[TV (14, 0)]
	[MacCatalyst (13, 1)]
	[Native]
	public enum CHHapticErrorCode : long {
		EngineNotRunning = -4805,
		OperationNotPermitted = -4806,
		EngineStartTimeout = -4808,
		NotSupported = -4809,
		ServerInitFailed = -4810,
		ServerInterrupted = -4811,
		InvalidPatternPlayer = -4812,
		InvalidPatternData = -4813,
		InvalidPatternDictionary = -4814,
		InvalidAudioSession = -4815,
		InvalidEngineParameter = -4816,
		InvalidParameterType = -4820,
		InvalidEventType = -4821,
		InvalidEventTime = -4822,
		InvalidEventDuration = -4823,
		InvalidAudioResource = -4824,
		ResourceNotAvailable = -4825,
		BadEventEntry = -4830,
		BadParameterEntry = -4831,
		InvalidTime = -4840,
		FileNotFound = -4851,
		InsufficientPower = -4897,
		UnknownError = -4898,
		MemoryError = -4899,
	}

	/// <summary>Enumerates what the engine should do when it finishes playing.</summary>
	[TV (14, 0)]
	[MacCatalyst (13, 1)]
	[Native]
	public enum CHHapticEngineFinishedAction : long {
		/// <summary>Stop the engine.</summary>
		StopEngine = 1,
		/// <summary>Leave the engine running.</summary>
		LeaveEngineRunning = 2,
	}

	/// <summary>Enumerates the reasons why a haptic engine stopped.</summary>
	[TV (14, 0)]
	[MacCatalyst (13, 1)]
	[Native]
	public enum CHHapticEngineStoppedReason : long {
		/// <summary>The audio session was interrupted.</summary>
		AudioSessionInterrupt = 1,
		/// <summary>The app was suspended.</summary>
		ApplicationSuspended = 2,
		/// <summary>The engine was idle for too long.</summary>
		IdleTimeout = 3,
		/// <summary>The engine stopped because it finished playing, as requested.</summary>
		NotifyWhenFinished = 4,
		/// <summary>The engine was destroyed.</summary>
		[iOS (14, 0)]
		[NoMac]
		[MacCatalyst (14, 0)]
		EngineDestroyed = 5,
		/// <summary>The game controller disconnected.</summary>
		[iOS (14, 0)]
		[NoMac]
		[MacCatalyst (14, 0)]
		GameControllerDisconnect = 6,
		/// <summary>A system error occurred.</summary>
		SystemError = -1,
	}
}
