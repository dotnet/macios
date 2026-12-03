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

	/// <summary>Enumerates the identifiers of the parameters of a haptic or audio event.</summary>
	[TV (14, 0)]
	[MacCatalyst (13, 1)]
	public enum CHHapticEventParameterId {
		/// <summary>The intensity of a haptic event.</summary>
		[Field ("CHHapticEventParameterIDHapticIntensity")]
		HapticIntensity,

		/// <summary>The sharpness of a haptic event.</summary>
		[Field ("CHHapticEventParameterIDHapticSharpness")]
		HapticSharpness,

		/// <summary>The attack time of an event.</summary>
		[Field ("CHHapticEventParameterIDAttackTime")]
		AttackTime,

		/// <summary>The decay time of an event.</summary>
		[Field ("CHHapticEventParameterIDDecayTime")]
		DecayTime,

		/// <summary>The release time of an event.</summary>
		[Field ("CHHapticEventParameterIDReleaseTime")]
		ReleaseTime,

		/// <summary>Whether the event is sustained.</summary>
		[Field ("CHHapticEventParameterIDSustained")]
		Sustained,

		/// <summary>The volume of an audio event.</summary>
		[Field ("CHHapticEventParameterIDAudioVolume")]
		AudioVolume,

		/// <summary>The pitch of an audio event.</summary>
		[Field ("CHHapticEventParameterIDAudioPitch")]
		AudioPitch,

		/// <summary>The pan of an audio event.</summary>
		[Field ("CHHapticEventParameterIDAudioPan")]
		AudioPan,

		/// <summary>The brightness of an audio event.</summary>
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

		/// <summary>Adds an offset to the sharpness of haptic events.</summary>
		[Field ("CHHapticDynamicParameterIDHapticSharpnessControl")]
		HapticSharpnessControl,

		/// <summary>Adds an offset to the attack time of haptic events.</summary>
		[Field ("CHHapticDynamicParameterIDHapticAttackTimeControl")]
		HapticAttackTimeControl,

		/// <summary>Adds an offset to the decay time of haptic events.</summary>
		[Field ("CHHapticDynamicParameterIDHapticDecayTimeControl")]
		HapticDecayTimeControl,

		/// <summary>Adds an offset to the release time of haptic events.</summary>
		[Field ("CHHapticDynamicParameterIDHapticReleaseTimeControl")]
		HapticReleaseTimeControl,

		/// <summary>Scales the volume of audio events.</summary>
		[Field ("CHHapticDynamicParameterIDAudioVolumeControl")]
		AudioVolumeControl,

		/// <summary>Changes the pan of audio events.</summary>
		[Field ("CHHapticDynamicParameterIDAudioPanControl")]
		AudioPanControl,

		/// <summary>Adds an offset to the brightness of audio events.</summary>
		[Field ("CHHapticDynamicParameterIDAudioBrightnessControl")]
		AudioBrightnessControl,

		/// <summary>Changes the pitch of audio events.</summary>
		[Field ("CHHapticDynamicParameterIDAudioPitchControl")]
		AudioPitchControl,

		/// <summary>Adds an offset to the attack time of audio events.</summary>
		[Field ("CHHapticDynamicParameterIDAudioAttackTimeControl")]
		AudioAttackTimeControl,

		/// <summary>Adds an offset to the decay time of audio events.</summary>
		[Field ("CHHapticDynamicParameterIDAudioDecayTimeControl")]
		AudioDecayTimeControl,

		/// <summary>Adds an offset to the release time of audio events.</summary>
		[Field ("CHHapticDynamicParameterIDAudioReleaseTimeControl")]
		AudioReleaseTimeControl,
	}

	/// <summary>Enumerates the types of haptic and audio events.</summary>
	[TV (14, 0)]
	[MacCatalyst (13, 1)]
	public enum CHHapticEventType {
		/// <summary>A short haptic event, such as a tap.</summary>
		[Field ("CHHapticEventTypeHapticTransient")]
		HapticTransient,

		/// <summary>A haptic event that lasts for a period of time.</summary>
		[Field ("CHHapticEventTypeHapticContinuous")]
		HapticContinuous,

		/// <summary>An audio event. It can be short or sustained, depending on the sustained parameter.</summary>
		[Field ("CHHapticEventTypeAudioContinuous")]
		AudioContinuous,

		/// <summary>An audio event that plays a custom audio resource.</summary>
		[Field ("CHHapticEventTypeAudioCustom")]
		AudioCustom,
	}

	/// <summary>Enumerates the errors reported by Core Haptics.</summary>
	[TV (14, 0)]
	[MacCatalyst (13, 1)]
	[Native]
	public enum CHHapticErrorCode : long {
		/// <summary>The engine isn't running.</summary>
		EngineNotRunning = -4805,
		/// <summary>The operation isn't permitted.</summary>
		OperationNotPermitted = -4806,
		/// <summary>The engine timed out while starting.</summary>
		EngineStartTimeout = -4808,
		/// <summary>The operation isn't supported.</summary>
		NotSupported = -4809,
		/// <summary>The haptic server failed to initialize.</summary>
		ServerInitFailed = -4810,
		/// <summary>The haptic server was interrupted.</summary>
		ServerInterrupted = -4811,
		/// <summary>The pattern player is invalid.</summary>
		InvalidPatternPlayer = -4812,
		/// <summary>The pattern data is invalid.</summary>
		InvalidPatternData = -4813,
		/// <summary>The pattern dictionary is invalid.</summary>
		InvalidPatternDictionary = -4814,
		/// <summary>The audio session is invalid.</summary>
		InvalidAudioSession = -4815,
		/// <summary>An engine parameter is invalid.</summary>
		InvalidEngineParameter = -4816,
		/// <summary>A parameter type is invalid.</summary>
		InvalidParameterType = -4820,
		/// <summary>An event type is invalid.</summary>
		InvalidEventType = -4821,
		/// <summary>An event time is invalid.</summary>
		InvalidEventTime = -4822,
		/// <summary>An event duration is invalid.</summary>
		InvalidEventDuration = -4823,
		/// <summary>An audio resource is invalid.</summary>
		InvalidAudioResource = -4824,
		/// <summary>A resource isn't available.</summary>
		ResourceNotAvailable = -4825,
		/// <summary>An event entry is invalid.</summary>
		BadEventEntry = -4830,
		/// <summary>A parameter entry is invalid.</summary>
		BadParameterEntry = -4831,
		/// <summary>A time value is invalid.</summary>
		InvalidTime = -4840,
		/// <summary>The file wasn't found.</summary>
		FileNotFound = -4851,
		/// <summary>There isn't enough power.</summary>
		InsufficientPower = -4897,
		/// <summary>An unknown error occurred.</summary>
		UnknownError = -4898,
		/// <summary>A memory error occurred.</summary>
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
