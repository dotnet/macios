using System.Numerics;

using AudioToolbox;
using AVFoundation;
using CoreFoundation;
using ModelIO;

using Vector2d = global::CoreGraphics.NVector2d;
using NMatrix4 = global::CoreGraphics.NMatrix4;

namespace Phase {

	/// <summary>Enumerates how the engine is updated.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum PhaseUpdateMode : long {
		/// <summary>The engine is updated automatically.</summary>
		Automatic = 0,
		/// <summary>The app updates the engine explicitly.</summary>
		Manual = 1,
	}

	/// <summary>Enumerates the rendering states of a sound event or an engine.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum PhaseRenderingState : long {
		/// <summary>Rendering is stopped.</summary>
		Stopped = 0,
		/// <summary>Rendering is started.</summary>
		Started = 1,
		/// <summary>Rendering is paused.</summary>
		Paused = 2,
	}

	/// <summary>Enumerates the spatialization modes.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum PhaseSpatializationMode : long {
		/// <summary>Choose the mode automatically.</summary>
		Automatic = 0,
		/// <summary>Always use binaural rendering.</summary>
		AlwaysUseBinaural = 1,
		/// <summary>Always use channel-based rendering.</summary>
		AlwaysUseChannelBased = 2,
	}

	/// <summary>Enumerates the reverb presets.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum PhaseReverbPreset : long {
		/// <summary>No reverb.</summary>
		None = 1917742958,
		/// <summary>A small room.</summary>
		SmallRoom = 1918063213,
		/// <summary>A medium room.</summary>
		MediumRoom = 1917669997,
		/// <summary>A large room.</summary>
		LargeRoom = 1917604401,
		/// <summary>An alternate large room.</summary>
		LargeRoom2 = 1917604402,
		/// <summary>A medium chamber.</summary>
		MediumChamber = 1917666152,
		/// <summary>A large chamber.</summary>
		LargeChamber = 1917600616,
		/// <summary>A medium hall.</summary>
		MediumHall = 1917667377,
		/// <summary>A second medium hall.</summary>
		MediumHall2 = 1917667378,
		/// <summary>A third medium hall.</summary>
		MediumHall3 = 1917667379,
		/// <summary>A large hall.</summary>
		LargeHall = 1917601841,
		/// <summary>An alternate large hall.</summary>
		LargeHall2 = 1917601842,
		/// <summary>A cathedral.</summary>
		Cathedral = 1917023336,
	}

	/// <summary>Enumerates the general errors of the engine.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	[ErrorDomain ("PHASEErrorDomain")]
	public enum PhaseError : long {
		/// <summary>Initialization failed.</summary>
		InitializeFailed = 1346913633,
		/// <summary>The object is invalid.</summary>
		InvalidObject = 1346913634,
	}

	/// <summary>Enumerates the errors of sound events.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	[ErrorDomain ("PHASESoundEventErrorDomain")]
	public enum PhaseSoundEventError : long {
		/// <summary>The sound event wasn't found.</summary>
		NotFound = 1346925665,
		/// <summary>The sound event data is invalid.</summary>
		BadData = 1346925666,
		/// <summary>The sound event instance is invalid.</summary>
		InvalidInstance = 1346925667,
		/// <summary>The API was used incorrectly.</summary>
		ApiMisuse = 1346925668,
		/// <summary>The system isn't initialized.</summary>
		SystemNotInitialized = 1346925669,
		/// <summary>There's not enough memory.</summary>
		OutOfMemory = 1346925670,
	}

	/// <summary>Enumerates the errors of asset operations.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	[ErrorDomain ("PHASEAssetErrorDomain")]
	public enum PhaseAssetError : long {
		/// <summary>The asset failed to load.</summary>
		FailedToLoad = 1346920801,
		/// <summary>The engine instance is invalid.</summary>
		InvalidEngineInstance = 1346920802,
		/// <summary>A parameter is invalid.</summary>
		BadParameters = 1346920803,
		/// <summary>The asset already exists.</summary>
		AlreadyExists = 1346920804,
		/// <summary>A general error occurred.</summary>
		GeneralError = 1346920805,
		/// <summary>Memory allocation failed.</summary>
		MemoryAllocation = 1346920806,
	}

	/// <summary>Enumerates the reasons the prepare handler of a sound event is called.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum PhaseSoundEventPrepareHandlerReason : long {
		/// <summary>An error occurred.</summary>
		Error = 0,
		/// <summary>The sound event is prepared.</summary>
		Prepared = 1,
		/// <summary>The sound event was terminated.</summary>
		Terminated = 2,
	}

	/// <summary>Enumerates the reasons the start handler of a sound event is called.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum PhaseSoundEventStartHandlerReason : long {
		/// <summary>An error occurred.</summary>
		Error = 0,
		/// <summary>The sound event finished playing.</summary>
		FinishedPlaying = 1,
		/// <summary>The sound event was terminated.</summary>
		Terminated = 2,
	}

	/// <summary>Enumerates the reasons the seek handler of a sound event is called.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum PhaseSoundEventSeekHandlerReason : long {
		/// <summary>An error occurred.</summary>
		Error = 0,
		/// <summary>Another seek is already in progress.</summary>
		ErrorSeekAlreadyInProgress = 1,
		/// <summary>The seek succeeded.</summary>
		SeekSuccessful = 2,
	}

	/// <summary>Enumerates the prepare states of a sound event.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum PhaseSoundEventPrepareState : long {
		/// <summary>Preparation hasn't started.</summary>
		NotStarted = 0,
		/// <summary>Preparation is in progress.</summary>
		InProgress = 1,
		/// <summary>The sound event is prepared.</summary>
		Prepared = 2,
	}

	/// <summary>Enumerates the types of asset.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum PhaseAssetType : long {
		/// <summary>The asset is loaded into memory.</summary>
		Resident = 0,
		/// <summary>The asset is streamed from disk.</summary>
		Streamed = 1,
	}

	/// <summary>Enumerates the types of curves used for values that change over time.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum PhaseCurveType : long {
		/// <summary>A linear curve.</summary>
		Linear = 1668435054,
		/// <summary>A squared curve.</summary>
		Squared = 1668436849,
		/// <summary>An inverse squared curve.</summary>
		InverseSquared = 1668434257,
		/// <summary>A cubed curve.</summary>
		Cubed = 1668432757,
		/// <summary>An inverse cubed curve.</summary>
		InverseCubed = 1668434243,
		/// <summary>A sine curve.</summary>
		Sine = 1668436846,
		/// <summary>An inverse sine curve.</summary>
		InverseSine = 1668434259,
		/// <summary>A sigmoid curve.</summary>
		Sigmoid = 1668436839,
		/// <summary>An inverse sigmoid curve.</summary>
		InverseSigmoid = 1668434247,
		/// <summary>Holds the start value for the whole duration.</summary>
		[iOS (16, 0), MacCatalyst (16, 0)]
		HoldStartValue = 1668434003,
		/// <summary>Jumps to the end value immediately.</summary>
		[iOS (16, 0), MacCatalyst (16, 0)]
		JumpToEndValue = 1668434501,
	}

	/// <summary>Enumerates how a sound is culled when it can't be played.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum PhaseCullOption : long {
		/// <summary>The sound is terminated.</summary>
		Terminate = 0,
		/// <summary>The sound sleeps, and wakes up at its beginning.</summary>
		SleepWakeAtZero = 1,
		/// <summary>The sound sleeps, and wakes up at a random offset.</summary>
		SleepWakeAtRandomOffset = 2,
		/// <summary>The sound sleeps, and wakes up at the offset it would have reached in real time.</summary>
		SleepWakeAtRealtimeOffset = 3,
		/// <summary>The sound isn't culled.</summary>
		DoNotCull = 4,
	}

	/// <summary>Enumerates the playback modes of a sound.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum PhasePlaybackMode : long {
		/// <summary>The sound plays once.</summary>
		OneShot = 0,
		/// <summary>The sound plays in a loop.</summary>
		Looping = 1,
	}

	/// <summary>Enumerates the normalization modes of a sound.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum PhaseNormalizationMode : long {
		/// <summary>No normalization.</summary>
		None = 0,
		/// <summary>The sound is normalized dynamically.</summary>
		Dynamic = 1,
	}

	/// <summary>Enumerates the calibration modes of a generator.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum PhaseCalibrationMode : long {
		/// <summary>No calibration.</summary>
		None = 0,
		/// <summary>Calibrate to a sound pressure level (SPL) relative to a reference level.</summary>
		RelativeSpl = 1,
		/// <summary>Calibrate to an absolute sound pressure level (SPL).</summary>
		AbsoluteSpl = 2,
	}

	/// <summary>Enumerates the options of a buffer scheduled on a push stream.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Flags]
	[Native]
	public enum PhasePushStreamBufferOptions : ulong {
		/// <summary>The default behavior.</summary>
		Default = 1uL << 0,
		/// <summary>The buffer loops.</summary>
		Loops = 1uL << 1,
		/// <summary>The buffer interrupts the buffer that is currently playing.</summary>
		Interrupts = 1uL << 2,
		/// <summary>The buffer interrupts the current buffer at the next loop point.</summary>
		InterruptsAtLoop = 1uL << 3,
	}

	/// <summary>Enumerates when the completion callback of a push stream buffer is called.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum PhasePushStreamCompletionCallbackCondition : long {
		/// <summary>When the data has been rendered.</summary>
		DataRendered = 0,
	}

	/// <summary>Enumerates the medium presets used to model how sound travels.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum PhaseMediumPreset : long {
		/// <summary>Air.</summary>
		PresetAir = 1835286898,
	}

	/// <summary>Enumerates the material presets used to model how sound reflects off a surface.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum PhaseMaterialPreset : long {
		/// <summary>Cardboard.</summary>
		Cardboard = 1833136740,
		/// <summary>Glass.</summary>
		Glass = 1833397363,
		/// <summary>Brickwork.</summary>
		Brickwork = 1833071211,
		/// <summary>Concrete.</summary>
		Concrete = 1833132914,
		/// <summary>Drywall.</summary>
		Drywall = 1833202295,
		/// <summary>Wood.</summary>
		Wood = 1834448228,
	}

	/// <summary>Enumerates the categories of the spatial pipeline.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	public enum PhaseSpatialCategory {
		/// <summary>Sound that travels directly from the source to the listener.</summary>
		[Field ("PHASESpatialCategoryDirectPathTransmission")]
		DirectPathTransmission,
		/// <summary>Sound that reflects off nearby surfaces and reaches the listener shortly after the direct sound.</summary>
		[Field ("PHASESpatialCategoryEarlyReflections")]
		EarlyReflections,
		/// <summary>The reverberation that follows the early reflections.</summary>
		[Field ("PHASESpatialCategoryLateReverb")]
		LateReverb,
	}

	/// <summary>Enumerates the parts of the spatial pipeline.</summary>
	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Flags]
	[Native]
	public enum PhaseSpatialPipelineFlags : ulong {
		/// <summary>The direct path transmission.</summary>
		DirectPathTransmission = 1uL << 0,
		/// <summary>The early reflections.</summary>
		EarlyReflections = 1uL << 1,
		/// <summary>The late reverb.</summary>
		LateReverb = 1uL << 2,
	}

	/// <summary>Enumerates which aspects of head tracking are applied automatically.</summary>
	[Flags]
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	[NativeName ("PHASEAutomaticHeadTrackingFlags")]
	public enum PhaseAutomaticHeadTrackingFlags : ulong {
		/// <summary>No automatic head tracking.</summary>
		None = 0,
		/// <summary>Track the orientation of the head.</summary>
		Orientation = 1UL << 0,
		/// <summary>Track the position of the head.</summary>
		Position = 1uL << 1
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASENumericPair")]
#if TVOS
	[DisableDefaultCtor]
#endif
	interface PhaseNumericPair {
		[Export ("initWithFirstValue:secondValue:")]
		NativeHandle Constructor (double first, double second);

		[Export ("first")]
		double First { get; set; }

		[Export ("second")]
		double Second { get; set; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEEnvelopeSegment")]
#if TVOS
	[DisableDefaultCtor]
#endif
	interface PhaseEnvelopeSegment {
		[Export ("initWithEndPoint:curveType:")]
		[MarshalDirective (NativePrefix = "xamarin_simd__", Library = "__Internal")]
		NativeHandle Constructor (Vector2d endPoint, PhaseCurveType curveType);

		[Export ("endPoint", ArgumentSemantic.Assign)]
		Vector2d EndPoint {
			[MarshalDirective (NativePrefix = "xamarin_simd__", Library = "__Internal")]
			get;
			[MarshalDirective (NativePrefix = "xamarin_simd__", Library = "__Internal")]
			set;
		}

		[Export ("curveType", ArgumentSemantic.Assign)]
		PhaseCurveType CurveType { get; set; }
	}


	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEEnvelope")]
	[DisableDefaultCtor]
	interface PhaseEnvelope {
		[Export ("initWithStartPoint:segments:")]
		[DesignatedInitializer]
		[MarshalDirective (NativePrefix = "xamarin_simd__", Library = "__Internal")]
		NativeHandle Constructor (Vector2d startPoint, PhaseEnvelopeSegment [] segments);

		[Export ("evaluateForValue:")]
		double Evaluate (double x);

		[Export ("startPoint")]
		Vector2d StartPoint {
			[MarshalDirective (NativePrefix = "xamarin_simd__", Library = "__Internal")]
			get;
		}

		[Export ("segments", ArgumentSemantic.Copy)]
		PhaseEnvelopeSegment [] Segments { get; }

		[Export ("domain", ArgumentSemantic.Strong)]
		PhaseNumericPair Domain { get; }

		[Export ("range", ArgumentSemantic.Strong)]
		PhaseNumericPair Range { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEDefinition")]
	[DisableDefaultCtor]
	interface PhaseDefinition {
		[Export ("identifier")]
		string Identifier { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseDefinition), Name = "PHASEMetaParameterDefinition")]
	[DisableDefaultCtor]
	interface PhaseMetaParameterDefinition {
		[Export ("value", ArgumentSemantic.Strong)]
		NSObject Value { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseMetaParameterDefinition), Name = "PHASENumberMetaParameterDefinition")]
	[DisableDefaultCtor]
	interface PhaseNumberMetaParameterDefinition {
		[Export ("initWithValue:identifier:")]
		NativeHandle Constructor (double value, string identifier);

		[Export ("initWithValue:")]
		NativeHandle Constructor (double value);

		[Export ("initWithValue:minimum:maximum:identifier:")]
		NativeHandle Constructor (double value, double minimum, double maximum, string identifier);

		[Export ("initWithValue:minimum:maximum:")]
		[DesignatedInitializer]
		NativeHandle Constructor (double value, double minimum, double maximum);

		[Export ("minimum")]
		double Minimum { get; }

		[Export ("maximum")]
		double Maximum { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseMetaParameterDefinition), Name = "PHASEStringMetaParameterDefinition")]
	[DisableDefaultCtor]
	interface PhaseStringMetaParameterDefinition {
		[Export ("initWithValue:identifier:")]
		NativeHandle Constructor (string value, string identifier);

		[Export ("initWithValue:")]
		[DesignatedInitializer]
		NativeHandle Constructor (string value);
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseNumberMetaParameterDefinition), Name = "PHASEMappedMetaParameterDefinition")]
	[DisableDefaultCtor]
	interface PhaseMappedMetaParameterDefinition {
		[Export ("initWithValue:identifier:")]
		NativeHandle Constructor (double value, string identifier);

		[Export ("initWithValue:minimum:maximum:")]
		[DesignatedInitializer]
		NativeHandle Constructor (double value, double minimum, double maximum);

		[Export ("initWithInputMetaParameterDefinition:envelope:identifier:")]
		NativeHandle Constructor (PhaseNumberMetaParameterDefinition inputMetaParameterDefinition, PhaseEnvelope envelope, string identifier);

		[Export ("initWithInputMetaParameterDefinition:envelope:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PhaseNumberMetaParameterDefinition inputMetaParameterDefinition, PhaseEnvelope envelope);

		[Export ("envelope", ArgumentSemantic.Strong)]
		PhaseEnvelope Envelope { get; }

		[Export ("inputMetaParameterDefinition", ArgumentSemantic.Strong)]
		PhaseNumberMetaParameterDefinition InputMetaParameterDefinition { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEMetaParameter")]
	[DisableDefaultCtor]
	interface PhaseMetaParameter {
		[Export ("identifier", ArgumentSemantic.Strong)]
		string Identifier { get; }

		[Export ("value", ArgumentSemantic.Strong)]
		NSObject Value { get; set; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseMetaParameter), Name = "PHASEStringMetaParameter")]
	[DisableDefaultCtor]
	interface PhaseStringMetaParameter { }

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseMetaParameter), Name = "PHASENumberMetaParameter")]
	[DisableDefaultCtor]
	interface PhaseNumberMetaParameter {
		[Export ("minimum")]
		double Minimum { get; }

		[Export ("maximum")]
		double Maximum { get; }

		/// <summary>Changes the parameter to the specified value over a duration.</summary>
		/// <param name="value">The value.</param>
		/// <param name="duration">The duration, in the engine's configured time units. These are seconds when <see cref="PhaseEngine.UnitsPerSecond" /> is 1 (the default).</param>
		[Export ("fadeToValue:duration:")]
		void Fade (double value, double duration);
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseDefinition), Name = "PHASEMixerDefinition")]
	[DisableDefaultCtor]
	interface PhaseMixerDefinition {
		[Export ("gain")]
		double Gain { get; set; }

		[NullAllowed, Export ("gainMetaParameterDefinition", ArgumentSemantic.Strong)]
		PhaseNumberMetaParameterDefinition GainMetaParameterDefinition { get; set; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseMixerDefinition), Name = "PHASESpatialMixerDefinition")]
	[DisableDefaultCtor]
	interface PhaseSpatialMixerDefinition {
		[Export ("initWithSpatialPipeline:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PhaseSpatialPipeline spatialPipeline);

		[Export ("initWithSpatialPipeline:identifier:")]
		NativeHandle Constructor (PhaseSpatialPipeline spatialPipeline, string identifier);

		[Export ("spatialPipeline", ArgumentSemantic.Strong)]
		PhaseSpatialPipeline SpatialPipeline { get; }

		[NullAllowed, Export ("distanceModelParameters", ArgumentSemantic.Strong)]
		PhaseDistanceModelParameters DistanceModelParameters { get; set; }

		[NullAllowed, Export ("listenerDirectivityModelParameters", ArgumentSemantic.Strong)]
		PhaseDirectivityModelParameters ListenerDirectivityModelParameters { get; set; }

		[NullAllowed, Export ("sourceDirectivityModelParameters", ArgumentSemantic.Strong)]
		PhaseDirectivityModelParameters SourceDirectivityModelParameters { get; set; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseMixerDefinition), Name = "PHASEAmbientMixerDefinition")]
	[DisableDefaultCtor]
	interface PhaseAmbientMixerDefinition {
		[Export ("initWithChannelLayout:orientation:identifier:")]
		[MarshalDirective (NativePrefix = "xamarin_simd__", Library = "__Internal")]
		NativeHandle Constructor (AVAudioChannelLayout layout, Quaternion orientation, NSString identifier);

		[Export ("initWithChannelLayout:orientation:")]
		[DesignatedInitializer]
		[MarshalDirective (NativePrefix = "xamarin_simd__", Library = "__Internal")]
		NativeHandle Constructor (AVAudioChannelLayout layout, Quaternion orientation);

		[Export ("orientation")]
		Quaternion Orientation {
			[MarshalDirective (NativePrefix = "xamarin_simd__", Library = "__Internal")]
			get;
		}

		[Export ("inputChannelLayout", ArgumentSemantic.Strong)]
		AVAudioChannelLayout InputChannelLayout { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseMixerDefinition), Name = "PHASEChannelMixerDefinition")]
	[DisableDefaultCtor]
	interface PhaseChannelMixerDefinition {
		[Export ("initWithChannelLayout:identifier:")]
		NativeHandle Constructor (AVAudioChannelLayout layout, string identifier);

		[Export ("initWithChannelLayout:")]
		[DesignatedInitializer]
		NativeHandle Constructor (AVAudioChannelLayout layout);

		[Export ("inputChannelLayout", ArgumentSemantic.Strong)]
		AVAudioChannelLayout InputChannelLayout { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEMixer")]
	[DisableDefaultCtor]
	interface PhaseMixer {
		[Export ("identifier", ArgumentSemantic.Strong)]
		string Identifier { get; }

		[Export ("gain")]
		double Gain { get; }

		[NullAllowed, Export ("gainMetaParameter", ArgumentSemantic.Strong)]
		PhaseMetaParameter GainMetaParameter { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEMixerParameters")]
#if TVOS
	[DisableDefaultCtor]
#endif
	interface PhaseMixerParameters {
		[Export ("addSpatialMixerParametersWithIdentifier:source:listener:")]
		void AddSpatialMixerParameters (string identifier, PhaseSource source, PhaseListener listener);

		[Export ("addAmbientMixerParametersWithIdentifier:listener:")]
		void AddAmbientMixerParameters (string identifier, PhaseListener listener);
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEGroup")]
	[DisableDefaultCtor]
	interface PhaseGroup {
		[Export ("initWithIdentifier:")]
		[DesignatedInitializer]
		NativeHandle Constructor (string identifier);

		[Export ("registerWithEngine:")]
		void Register (PhaseEngine engine);

		[Export ("unregisterFromEngine")]
		void Unregister ();

		[Export ("fadeGain:duration:curveType:")]
		void FadeGain (double gain, double duration, PhaseCurveType curveType);

		[Export ("fadeRate:duration:curveType:")]
		void FadeRate (double rate, double duration, PhaseCurveType curveType);

		[Export ("mute")]
		void Mute ();

		[Export ("unmute")]
		void Unmute ();

		[Export ("solo")]
		void Solo ();

		[Export ("unsolo")]
		void Unsolo ();

		[Export ("identifier")]
		string Identifier { get; }

		[Export ("gain")]
		double Gain { get; set; }

		[Export ("rate")]
		double Rate { get; set; }

		[Export ("muted")]
		bool Muted { [Bind ("isMuted")] get; }

		[Export ("soloed")]
		bool Soloed { [Bind ("isSoloed")] get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseDefinition), Name = "PHASESoundEventNodeDefinition")]
	[DisableDefaultCtor]
	interface PhaseSoundEventNodeDefinition {
		[Export ("children", ArgumentSemantic.Copy)]
		PhaseSoundEventNodeDefinition [] Children { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseSoundEventNodeDefinition), Name = "PHASEGeneratorNodeDefinition")]
	[DisableDefaultCtor]
	interface PhaseGeneratorNodeDefinition {
		[Export ("setCalibrationMode:level:")]
		void SetCalibrationMode (PhaseCalibrationMode calibrationMode, double level);

		[Export ("calibrationMode")]
		PhaseCalibrationMode CalibrationMode { get; }

		[Export ("level")]
		double Level { get; }

		[Export ("rate")]
		double Rate { get; set; }

		[NullAllowed, Export ("group", ArgumentSemantic.Weak)]
		PhaseGroup Group { get; set; }

		[NullAllowed, Export ("gainMetaParameterDefinition", ArgumentSemantic.Strong)]
		PhaseNumberMetaParameterDefinition GainMetaParameterDefinition { get; set; }

		[NullAllowed, Export ("rateMetaParameterDefinition", ArgumentSemantic.Strong)]
		PhaseNumberMetaParameterDefinition RateMetaParameterDefinition { get; set; }

		[Export ("mixerDefinition", ArgumentSemantic.Strong)]
		PhaseMixerDefinition MixerDefinition { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseGeneratorNodeDefinition), Name = "PHASESamplerNodeDefinition")]
	[DisableDefaultCtor]
	interface PhaseSamplerNodeDefinition {
		[Export ("initWithSoundAssetIdentifier:mixerDefinition:identifier:")]
		NativeHandle Constructor (string soundAssetIdentifier, PhaseMixerDefinition mixerDefinition, string identifier);

		[Export ("initWithSoundAssetIdentifier:mixerDefinition:")]
		[DesignatedInitializer]
		NativeHandle Constructor (string soundAssetIdentifier, PhaseMixerDefinition mixerDefinition);

		[Export ("assetIdentifier", ArgumentSemantic.Strong)]
		string AssetIdentifier { get; }

		[Export ("cullOption", ArgumentSemantic.Assign)]
		PhaseCullOption CullOption { get; set; }

		[Export ("playbackMode", ArgumentSemantic.Assign)]
		PhasePlaybackMode PlaybackMode { get; set; }
	}

	[NoTV, iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseSoundEventNodeDefinition), Name = "PHASEContainerNodeDefinition")]
	interface PhaseContainerNodeDefinition {
		[Static]
		[Export ("new")]
		[return: Release]
		PhaseContainerNodeDefinition Create ();

		[Export ("initWithIdentifier:")]
		NativeHandle Constructor (string identifier);

		[Export ("addSubtree:")]
		void Add (PhaseSoundEventNodeDefinition subtree);
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseSoundEventNodeDefinition), Name = "PHASEBlendNodeDefinition")]
	[DisableDefaultCtor]
	interface PhaseBlendNodeDefinition {
		[Export ("initWithBlendMetaParameterDefinition:identifier:")]
		NativeHandle Constructor (PhaseNumberMetaParameterDefinition blendMetaParameterDefinition, string identifier);

		[Export ("initWithBlendMetaParameterDefinition:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PhaseNumberMetaParameterDefinition blendMetaParameterDefinition);

		[Export ("initDistanceBlendWithSpatialMixerDefinition:identifier:")]
		NativeHandle Constructor (PhaseSpatialMixerDefinition spatialMixerDefinition, string identifier);

		[Export ("initDistanceBlendWithSpatialMixerDefinition:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PhaseSpatialMixerDefinition spatialMixerDefinition);

		[NullAllowed, Export ("blendParameterDefinition", ArgumentSemantic.Strong)]
		PhaseNumberMetaParameterDefinition BlendParameterDefinition { get; }

		[NullAllowed, Export ("spatialMixerDefinitionForDistance", ArgumentSemantic.Strong)]
		PhaseSpatialMixerDefinition SpatialMixerDefinitionForDistance { get; }

		[Export ("addRangeForInputValuesBelow:fullGainAtValue:fadeCurveType:subtree:")]
		void AddRangeForInputValuesBelow (double value, double fullGainAtValue, PhaseCurveType fadeCurveType, PhaseSoundEventNodeDefinition subtree);

		[Export ("addRangeForInputValuesBetween:highValue:fullGainAtLowValue:fullGainAtHighValue:lowFadeCurveType:highFadeCurveType:subtree:")]
		void AddRangeForInputValuesBetween (double lowValue, double highValue, double fullGainAtLowValue, double fullGainAtHighValue, PhaseCurveType lowFadeCurveType, PhaseCurveType highFadeCurveType, PhaseSoundEventNodeDefinition subtree);

		[Export ("addRangeForInputValuesAbove:fullGainAtValue:fadeCurveType:subtree:")]
		void AddRangeForInputValuesAbove (double value, double fullGainAtValue, PhaseCurveType fadeCurveType, PhaseSoundEventNodeDefinition subtree);

		[Export ("addRangeWithEnvelope:subtree:")]
		void AddRange (PhaseEnvelope envelope, PhaseSoundEventNodeDefinition subtree);
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseSoundEventNodeDefinition), Name = "PHASESwitchNodeDefinition")]
	[DisableDefaultCtor]
	interface PhaseSwitchNodeDefinition {
		[Export ("initWithSwitchMetaParameterDefinition:identifier:")]
		NativeHandle Constructor (PhaseStringMetaParameterDefinition switchMetaParameterDefinition, string identifier);

		[Export ("initWithSwitchMetaParameterDefinition:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PhaseStringMetaParameterDefinition switchMetaParameterDefinition);

		[Export ("addSubtree:switchValue:")]
		void AddSubtree (PhaseSoundEventNodeDefinition subtree, string switchValue);

		[Export ("switchMetaParameterDefinition", ArgumentSemantic.Strong)]
		PhaseStringMetaParameterDefinition SwitchMetaParameterDefinition { get; }
	}

	[NoTV, iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseSoundEventNodeDefinition), Name = "PHASERandomNodeDefinition")]
	[DisableDefaultCtor]
	interface PhaseRandomNodeDefinition {
		[DesignatedInitializer]
		[Export ("init")]
		NativeHandle Constructor ();

		[Export ("initWithIdentifier:")]
		NativeHandle Constructor (string identifier);

		[Export ("addSubtree:weight:")]
		void AddSubtree (PhaseSoundEventNodeDefinition subtree, NSNumber weight);

		[Export ("uniqueSelectionQueueLength")]
		nint UniqueSelectionQueueLength { get; set; }
	}

	[TV (18, 0), iOS (18, 0), Mac (15, 0), MacCatalyst (18, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEStreamNode")]
	[DisableDefaultCtor]
	interface PhaseStreamNode {
		[Export ("gainMetaParameter", ArgumentSemantic.Strong), NullAllowed]
		PhaseNumberMetaParameter GainMetaParameter { get; }

		[Export ("rateMetaParameter", ArgumentSemantic.Strong), NullAllowed]
		PhaseNumberMetaParameter RateMetaParameter { get; }

		[Export ("mixer", ArgumentSemantic.Strong)]
		PhaseMixer Mixer { get; }

		[Export ("format", ArgumentSemantic.Strong)]
		AVAudioFormat Format { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseGeneratorNodeDefinition), Name = "PHASEPushStreamNodeDefinition")]
	[DisableDefaultCtor]
	interface PhasePushStreamNodeDefinition {
		[Export ("initWithMixerDefinition:format:identifier:")]
		NativeHandle Constructor (PhaseMixerDefinition mixerDefinition, AVAudioFormat format, string identifier);

		[Export ("initWithMixerDefinition:format:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PhaseMixerDefinition mixerDefinition, AVAudioFormat format);

		[Export ("format", ArgumentSemantic.Strong)]
		AVAudioFormat Format { get; }

		[Export ("normalize")]
		bool Normalize { get; set; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseStreamNode), Name = "PHASEPushStreamNode")]
	[DisableDefaultCtor]
	interface PhasePushStreamNode {
		[Export ("gainMetaParameter", ArgumentSemantic.Strong), NullAllowed]
		PhaseNumberMetaParameter GainMetaParameter { get; }

		[Export ("rateMetaParameter", ArgumentSemantic.Strong), NullAllowed]
		PhaseNumberMetaParameter RateMetaParameter { get; }

		[Export ("mixer", ArgumentSemantic.Strong)]
		PhaseMixer Mixer { get; }

		[Export ("format", ArgumentSemantic.Strong)]
		AVAudioFormat Format { get; }

		[Export ("scheduleBuffer:")]
		void ScheduleBuffer (AVAudioPcmBuffer buffer);

		[Async]
		[Export ("scheduleBuffer:completionCallbackType:completionHandler:")]
		void ScheduleBuffer (AVAudioPcmBuffer buffer, PhasePushStreamCompletionCallbackCondition completionCallbackCondition, Action<PhasePushStreamCompletionCallbackCondition> completionHandler);

		[Export ("scheduleBuffer:atTime:options:")]
		void ScheduleBuffer (AVAudioPcmBuffer buffer, [NullAllowed] AVAudioTime when, PhasePushStreamBufferOptions options);

		[Async]
		[Export ("scheduleBuffer:atTime:options:completionCallbackType:completionHandler:")]
		void ScheduleBuffer (AVAudioPcmBuffer buffer, [NullAllowed] AVAudioTime when, PhasePushStreamBufferOptions options, PhasePushStreamCompletionCallbackCondition completionCallbackCondition, Action<PhasePushStreamCompletionCallbackCondition> completionHandler);
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEAsset")]
	[DisableDefaultCtor]
	interface PhaseAsset {
		[Export ("identifier")]
		string Identifier { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseAsset), Name = "PHASEGlobalMetaParameterAsset")]
	[DisableDefaultCtor]
	interface PhaseGlobalMetaParameterAsset { }

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseAsset), Name = "PHASESoundAsset")]
	[DisableDefaultCtor]
	interface PhaseSoundAsset {
		[NullAllowed, Export ("url")]
		NSUrl Url { get; }

		[NullAllowed, Export ("data")]
		NSData Data { get; }

		[Export ("type")]
		PhaseAssetType Type { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseAsset), Name = "PHASESoundEventNodeAsset")]
	[DisableDefaultCtor]
	interface PhaseSoundEventNodeAsset { }

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEAssetRegistry")]
	[DisableDefaultCtor]
	interface PhaseAssetRegistry {
		[Export ("registerGlobalMetaParameter:error:")]
		[return: NullAllowed]
		PhaseGlobalMetaParameterAsset RegisterGlobalMetaParameter (PhaseMetaParameterDefinition metaParameterDefinition, [NullAllowed] out NSError error);

		[Export ("registerSoundEventAssetWithRootNode:identifier:error:")]
		[return: NullAllowed]
		PhaseSoundEventNodeAsset RegisterSoundEventAsset (PhaseSoundEventNodeDefinition rootNode, [NullAllowed] string identifier, [NullAllowed] out NSError error);

		[Async]
		[Export ("unregisterAssetWithIdentifier:completion:")]
		void UnregisterAsset (string identifier, [NullAllowed] Action<bool> handler);

		[Export ("registerSoundAssetAtURL:identifier:assetType:channelLayout:normalizationMode:error:")]
		[return: NullAllowed]
		PhaseSoundAsset RegisterSoundAsset (NSUrl url, [NullAllowed] string identifier, PhaseAssetType assetType, [NullAllowed] AVAudioChannelLayout channelLayout, PhaseNormalizationMode normalizationMode, [NullAllowed] out NSError error);

		[Export ("registerSoundAssetWithData:identifier:format:normalizationMode:error:")]
		[return: NullAllowed]
		PhaseSoundAsset RegisterSoundAsset (NSData data, [NullAllowed] string identifier, AVAudioFormat format, PhaseNormalizationMode normalizationMode, [NullAllowed] out NSError error);

		[Export ("assetForIdentifier:")]
		[return: NullAllowed]
		PhaseAsset GetAsset (string identifier);

		[Export ("globalMetaParameters", ArgumentSemantic.Copy)]
		NSDictionary<NSString, PhaseMetaParameter> GlobalMetaParameters { get; }
	}

	[NoTV, iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASECardioidDirectivityModelSubbandParameters")]
	interface PhaseCardioidDirectivityModelSubbandParameters {
		[Export ("frequency")]
		double Frequency { get; set; }

		[Export ("pattern")]
		double Pattern { get; set; }

		[Export ("sharpness")]
		double Sharpness { get; set; }
	}

	[NoTV, iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEConeDirectivityModelSubbandParameters")]
	interface PhaseConeDirectivityModelSubbandParameters {
		[Export ("setInnerAngle:outerAngle:")]
		void SetInnerAngle (double innerAngle, double outerAngle);

		[Export ("frequency")]
		double Frequency { get; set; }

		[Export ("innerAngle")]
		double InnerAngle { get; }

		[Export ("outerAngle")]
		double OuterAngle { get; }

		[Export ("outerGain")]
		double OuterGain { get; set; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEDirectivityModelParameters")]
	[DisableDefaultCtor]
	interface PhaseDirectivityModelParameters { }

	[NoTV, iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseDirectivityModelParameters), Name = "PHASECardioidDirectivityModelParameters")]
	[DisableDefaultCtor]
	interface PhaseCardioidDirectivityModelParameters {
		[Export ("initWithSubbandParameters:")]
		NativeHandle Constructor (PhaseCardioidDirectivityModelSubbandParameters [] subbandParameters);

		[Export ("subbandParameters", ArgumentSemantic.Strong)]
		PhaseCardioidDirectivityModelSubbandParameters [] SubbandParameters { get; }
	}

	[NoTV, iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseDirectivityModelParameters), Name = "PHASEConeDirectivityModelParameters")]
	[DisableDefaultCtor] // doesn't have init itself, and the base class has it marked as unavailable
	interface PhaseConeDirectivityModelParameters {
		[Export ("initWithSubbandParameters:")]
		NativeHandle Constructor (PhaseConeDirectivityModelSubbandParameters [] subbandParameters);

		[Export ("subbandParameters", ArgumentSemantic.Strong)]
		PhaseConeDirectivityModelSubbandParameters [] SubbandParameters { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEDistanceModelFadeOutParameters")]
	[DisableDefaultCtor]
	interface PhaseDistanceModelFadeOutParameters {
		[Export ("initWithCullDistance:")]
		[DesignatedInitializer]
		NativeHandle Constructor (double cullDistance);

		[Export ("cullDistance")]
		double CullDistance { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEDistanceModelParameters")]
	[DisableDefaultCtor]
	interface PhaseDistanceModelParameters {
		[NullAllowed, Export ("fadeOutParameters", ArgumentSemantic.Strong)]
		PhaseDistanceModelFadeOutParameters FadeOutParameters { get; set; }
	}

	[NoTV, iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseDistanceModelParameters), Name = "PHASEGeometricSpreadingDistanceModelParameters")]
	interface PhaseGeometricSpreadingDistanceModelParameters {
		[Export ("rolloffFactor")]
		double RolloffFactor { get; set; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseDistanceModelParameters), Name = "PHASEEnvelopeDistanceModelParameters")]
	[DisableDefaultCtor]
	interface PhaseEnvelopeDistanceModelParameters {
		[Export ("initWithEnvelope:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PhaseEnvelope envelope);

		[Export ("envelope", ArgumentSemantic.Strong)]
		PhaseEnvelope Envelope { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEDucker")]
	[DisableDefaultCtor]
	interface PhaseDucker {
		[Export ("initWithEngine:sourceGroups:targetGroups:gain:attackTime:releaseTime:attackCurve:releaseCurve:")]
		NativeHandle Constructor (PhaseEngine engine, NSSet<PhaseGroup> sourceGroups, NSSet<PhaseGroup> targetGroups, double gain, double attackTime, double releaseTime, PhaseCurveType attackCurve, PhaseCurveType releaseCurve);

		[Export ("activate")]
		void Activate ();

		[Export ("deactivate")]
		void Deactivate ();

		[Export ("isActive")]
		bool IsActive { get; }

		[Export ("sourceGroups", ArgumentSemantic.Copy)]
		NSSet<PhaseGroup> SourceGroups { get; }

		[Export ("targetGroups", ArgumentSemantic.Copy)]
		NSSet<PhaseGroup> TargetGroups { get; }

		[Export ("gain")]
		double Gain { get; }

		[Export ("attackTime")]
		double AttackTime { get; }

		[Export ("releaseTime")]
		double ReleaseTime { get; }

		[Export ("attackCurve")]
		PhaseCurveType AttackCurve { get; }

		[Export ("releaseCurve")]
		PhaseCurveType ReleaseCurve { get; }

		[Export ("identifier")]
		string Identifier { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEGroupPresetSetting")]
	[DisableDefaultCtor]
	interface PhaseGroupPresetSetting {
		[Export ("initWithGain:rate:gainCurveType:rateCurveType:")]
		NativeHandle Constructor (double gain, double rate, PhaseCurveType gainCurveType, PhaseCurveType rateCurveType);

		[Export ("gain")]
		double Gain { get; }

		[Export ("rate")]
		double Rate { get; }

		[Export ("gainCurveType")]
		PhaseCurveType GainCurveType { get; }

		[Export ("rateCurveType")]
		PhaseCurveType RateCurveType { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEGroupPreset")]
	[DisableDefaultCtor]
	interface PhaseGroupPreset {
		[Export ("initWithEngine:settings:timeToTarget:timeToReset:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PhaseEngine engine, NSDictionary<NSString, PhaseGroupPresetSetting> settings, double timeToTarget, double timeToReset);

		[Export ("settings")]
		NSDictionary<NSString, PhaseGroupPresetSetting> Settings { get; }

		[Export ("timeToTarget")]
		double TimeToTarget { get; }

		[Export ("timeToReset")]
		double TimeToReset { get; }

		[Export ("activate")]
		void Activate ();

		[Export ("activateWithTimeToTargetOverride:")]
		void Activate (double timeToTargetOverride);

		[Export ("deactivate")]
		void Deactivate ();

		[Export ("deactivateWithTimeToResetOverride:")]
		void Deactivate (double timeToResetOverride);
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEMedium")]
	[DisableDefaultCtor]
	interface PhaseMedium {
		[Export ("initWithEngine:preset:")]
		NativeHandle Constructor (PhaseEngine engine, PhaseMediumPreset preset);
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEObject")]
	[DisableDefaultCtor]
	interface PhaseObject : NSCopying {
		[Export ("initWithEngine:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PhaseEngine engine);

		[Export ("addChild:error:")]
		bool AddChild (PhaseObject child, [NullAllowed] out NSError error);

		[Export ("removeChild:")]
		void RemoveChild (PhaseObject child);

		[Export ("removeChildren")]
		void RemoveChildren ();

		[NullAllowed, Export ("parent", ArgumentSemantic.Weak)]
		PhaseObject Parent { get; }

		[Export ("children", ArgumentSemantic.Copy)]
		PhaseObject [] Children { get; }

		[Static]
		[Export ("right")]
		Vector3 Right {
			[MarshalDirective (NativePrefix = "xamarin_simd__", Library = "__Internal")]
			get;
		}

		[Static]
		[Export ("up")]
		Vector3 Up {
			[MarshalDirective (NativePrefix = "xamarin_simd__", Library = "__Internal")]
			get;
		}

		[Static]
		[Export ("forward")]
		Vector3 Forward {
			[MarshalDirective (NativePrefix = "xamarin_simd__", Library = "__Internal")]
			get;
		}

		[Export ("transform", ArgumentSemantic.Assign)]
		NMatrix4 Transform {
			[MarshalDirective (NativePrefix = "xamarin_simd__", Library = "__Internal")]
			get;
			[MarshalDirective (NativePrefix = "xamarin_simd__", Library = "__Internal")]
			set;
		}

		[Export ("worldTransform", ArgumentSemantic.Assign)]
		NMatrix4 WorldTransform {
			[MarshalDirective (NativePrefix = "xamarin_simd__", Library = "__Internal")]
			get;
			[MarshalDirective (NativePrefix = "xamarin_simd__", Library = "__Internal")]
			set;
		}
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASESoundEvent")]
	[DisableDefaultCtor]
	interface PhaseSoundEvent {
		[Export ("initWithEngine:assetIdentifier:mixerParameters:error:")]
		NativeHandle Constructor (PhaseEngine engine, string assetIdentifier, PhaseMixerParameters mixerParameters, [NullAllowed] out NSError error);

		[Export ("initWithEngine:assetIdentifier:error:")]
		NativeHandle Constructor (PhaseEngine engine, string assetIdentifier, [NullAllowed] out NSError error);

		[Async]
		[Export ("prepareWithCompletion:")]
		void Prepare ([NullAllowed] Action<PhaseSoundEventPrepareHandlerReason> completionBlock);

		[Export ("prepareAndReturnError:")]
		bool Prepare ([NullAllowed] out NSError error);

		[Async]
		[Export ("startWithCompletion:")]
		bool Start ([NullAllowed] Action<PhaseSoundEventStartHandlerReason> completionBlock);

#if !XAMCORE_5_0
		[Obsolete ("Use the other 'Start' overload instead, this doesn't exist.")]
		[Export ("startAndReturnError:")]
		bool Start ([NullAllowed] out NSError error);
#endif // !XAMCORE_5_0

		[Async]
		[Export ("seekToTime:completion:")]
		bool Seek (double time, [NullAllowed] Action<PhaseSoundEventSeekHandlerReason> completionHandler);

		[Export ("pause")]
		void Pause ();

		[Export ("resume")]
		void Resume ();

		[Export ("stopAndInvalidate")]
		void StopAndInvalidate ();

		[Export ("renderingState")]
		PhaseRenderingState RenderingState { get; }

		[Export ("prepareState")]
		PhaseSoundEventPrepareState PrepareState { get; }

		[Export ("metaParameters", ArgumentSemantic.Copy)]
		NSDictionary<NSString, PhaseMetaParameter> MetaParameters { get; }

		[Export ("mixers", ArgumentSemantic.Copy)]
		NSDictionary<NSString, PhaseMixer> Mixers { get; }

		[Export ("pushStreamNodes", ArgumentSemantic.Copy)]
		NSDictionary<NSString, PhasePushStreamNode> PushStreamNodes { get; }

		[Export ("indefinite")]
		bool Indefinite { [Bind ("isIndefinite")] get; }

		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Export ("pullStreamNodes", ArgumentSemantic.Copy)]
		NSDictionary<NSString, PhasePullStreamNode> PullStreamNodes { get; }

		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Export ("startAtTime:completion:")]
		void Start ([NullAllowed] AVAudioTime when, [NullAllowed] Action<PhaseSoundEventStartHandlerReason> handler);

		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Export ("seekToTime:resumeAtEngineTime:completion:")]
		void Seek (double time, AVAudioTime engineTime, [NullAllowed] Action<PhaseSoundEventSeekHandlerReason> handler);

		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Export ("resumeAtTime:")]
		void Resume ([NullAllowed] AVAudioTime time);
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEEngine")]
	[DisableDefaultCtor]
	interface PhaseEngine {
		[Export ("initWithUpdateMode:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PhaseUpdateMode updateMode);

		[Export ("startAndReturnError:")]
		bool Start ([NullAllowed] out NSError error);

		[Export ("pause")]
		void Pause ();

		[Export ("stop")]
		void Stop ();

		[Export ("update")]
		void Update ();

		[Export ("outputSpatializationMode", ArgumentSemantic.Assign)]
		PhaseSpatializationMode OutputSpatializationMode { get; set; }

		[Export ("renderingState")]
		PhaseRenderingState RenderingState { get; }

		[Export ("rootObject", ArgumentSemantic.Strong)]
		PhaseObject RootObject { get; }

		[Export ("defaultMedium", ArgumentSemantic.Strong)]
		PhaseMedium DefaultMedium { get; set; }

		[Export ("defaultReverbPreset", ArgumentSemantic.Assign)]
		PhaseReverbPreset DefaultReverbPreset { get; set; }

		[Export ("unitsPerSecond")]
		double UnitsPerSecond { get; set; }

		[Export ("unitsPerMeter")]
		double UnitsPerMeter { get; set; }

		[Export ("assetRegistry", ArgumentSemantic.Strong)]
		PhaseAssetRegistry AssetRegistry { get; }

		[Export ("soundEvents", ArgumentSemantic.Copy)]
		PhaseSoundEvent [] SoundEvents { get; }

		[Export ("groups", ArgumentSemantic.Copy)]
		NSDictionary<NSString, PhaseGroup> Groups { get; }

		[Export ("duckers", ArgumentSemantic.Copy)]
		PhaseDucker [] Duckers { get; }

		[NullAllowed, Export ("activeGroupPreset", ArgumentSemantic.Strong)]
		PhaseGroupPreset ActiveGroupPreset { get; }

		[TV (26, 0), MacCatalyst (26, 0), Mac (26, 0), iOS (26, 0)]
		[Export ("lastRenderTime")]
		[NullAllowed]
		AVAudioTime LastRenderTime { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseObject), Name = "PHASEListener")]
	[DisableDefaultCtor]
	interface PhaseListener {
		[Export ("initWithEngine:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PhaseEngine engine);

		[Export ("gain")]
		double Gain { get; set; }

		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Export ("automaticHeadTrackingFlags", ArgumentSemantic.Assign)]
		PhaseAutomaticHeadTrackingFlags AutomaticHeadTrackingFlags { get; set; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEMaterial")]
	[DisableDefaultCtor]
	interface PhaseMaterial {
		[Export ("initWithEngine:preset:")]
		NativeHandle Constructor (PhaseEngine engine, PhaseMaterialPreset preset);
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEShapeElement")]
	[DisableDefaultCtor]
	interface PhaseShapeElement {
		[NullAllowed, Export ("material", ArgumentSemantic.Strong)]
		PhaseMaterial Material { get; set; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASEShape")]
	[DisableDefaultCtor]
	interface PhaseShape : NSCopying {
		[Export ("initWithEngine:mesh:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PhaseEngine engine, MDLMesh mesh);

		[Export ("initWithEngine:mesh:materials:")]
		NativeHandle Constructor (PhaseEngine engine, MDLMesh mesh, PhaseMaterial [] materials);

		[Export ("elements", ArgumentSemantic.Copy)]
		PhaseShapeElement [] Elements { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseObject), Name = "PHASEOccluder")]
	[DisableDefaultCtor]
	interface PhaseOccluder {
		[Export ("initWithEngine:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PhaseEngine engine);

		[Export ("initWithEngine:shapes:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PhaseEngine engine, PhaseShape [] shapes);

		[Export ("shapes", ArgumentSemantic.Copy)]
		PhaseShape [] Shapes { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (PhaseObject), Name = "PHASESource")]
	[DisableDefaultCtor]
	interface PhaseSource {
		[Export ("initWithEngine:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PhaseEngine engine);

		[Export ("initWithEngine:shapes:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PhaseEngine engine, PhaseShape [] shapes);

		[Export ("gain")]
		double Gain { get; set; }

		[Export ("shapes", ArgumentSemantic.Copy)]
		PhaseShape [] Shapes { get; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASESpatialPipelineEntry")]
#if TVOS
	[DisableDefaultCtor]
#endif
	interface PhaseSpatialPipelineEntry {
		[Export ("sendLevel")]
		double SendLevel { get; set; }

		[NullAllowed, Export ("sendLevelMetaParameterDefinition", ArgumentSemantic.Strong)]
		PhaseNumberMetaParameterDefinition SendLevelMetaParameterDefinition { get; set; }
	}

	[TV (17, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject), Name = "PHASESpatialPipeline")]
	[DisableDefaultCtor]
	interface PhaseSpatialPipeline {
		[Export ("initWithFlags:")]
		[DesignatedInitializer]
		NativeHandle Constructor (PhaseSpatialPipelineFlags flags);

		// @property (readonly, nonatomic) PHASESpatialPipelineFlags flags;
		[Export ("flags")]
		PhaseSpatialPipelineFlags Flags { get; }

		[Export ("entries", ArgumentSemantic.Copy)]
		NSDictionary<NSString, PhaseSpatialPipelineEntry> Entries { get; }
	}

	/// <summary>This is a delegate to provide audio data to a <see cref="PhasePullStreamNode" />.</summary>
	/// <param name="isSilence">It's possible to hint to the receiver of the buffer that the returned audio samples are silence. Note that since this is  just a hint, the returned audio samples should also be silence.</param>
	/// <param name="timeStamp">The HAL time when the sample is to be rendered.</param>
	/// <param name="frameCount">The number of sample frames requested.</param>
	/// <param name="outputData">
	///    <para>The list of audio buffers where to store the returned audio samples.</para>
	///    <para>
	///        The caller will provide the list of audio buffers, but the callback may replace the
	///        <see cref="AudioBuffer.Data" /> pointer (and update the <see cref="AudioBuffer.DataByteSize" /> value)
	///        with a pointer to a memory location that the callback owns, and which will be valid until
	///        the next render cycle.
	///    </para>
	/// </param>
	/// <returns>0 in case of success, otherwise an OSStatus error code. The audio data will be assumed to be invalid in case of an error.</returns>
	public unsafe delegate /* OSStatus */ int PhasePullStreamRenderBlock (
		/* BOOL * */ byte* isSilence,
		/* const AudioTimeStamp * */ AudioTimeStamp* timeStamp,
		/* AVAudioFrameCount */ uint frameCount,
		/* AudioBufferList * */ AudioBufferList* outputData);

	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[BaseType (typeof (PhaseGeneratorNodeDefinition), Name = "PHASEPullStreamNodeDefinition")]
	[DisableDefaultCtor]
	interface PhasePullStreamNodeDefinition {
		[Export ("initWithMixerDefinition:format:identifier:")]
		NativeHandle Constructor (PhaseMixerDefinition mixerDefinition, AVAudioFormat format, string identifier);

		[DesignatedInitializer]
		[Export ("initWithMixerDefinition:format:")]
		NativeHandle Constructor (PhaseMixerDefinition mixerDefinition, AVAudioFormat format);

		[Export ("format", ArgumentSemantic.Strong)]
		AVAudioFormat Format { get; }

		[Export ("normalize")]
		bool Normalize { get; set; }
	}

	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[BaseType (typeof (PhaseStreamNode), Name = "PHASEPullStreamNode")]
	[DisableDefaultCtor]
	interface PhasePullStreamNode {
		// Apple's header says:
		//     "Your implementation must be performant and not perform any realtime unsafe operations such as lock mutexes or allocate memory."
		// So not offering a strongly typed delegate type, because that would involve memory allocations, just offer the rawest version.
		[Export ("renderBlock", ArgumentSemantic.Strong)]
		PhasePullStreamRenderBlock RenderBlock { get; set; }
	}
}
