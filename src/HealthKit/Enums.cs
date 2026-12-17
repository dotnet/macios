using CoreFoundation;

namespace HealthKit {
	// NSInteger -> HKDefines.h
	/// <summary>Enumerates the frequences for background delivery of data (see <see cref="HealthKit.HKHealthStore.EnableBackgroundDelivery(HealthKit.HKObjectType,HealthKit.HKUpdateFrequency,System.Action{System.Boolean,Foundation.NSError})" />).</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKUpdateFrequency : long {
		/// <summary>Updates as they become available.</summary>
		Immediate = 1,
		/// <summary>Hourly updates.</summary>
		Hourly,
		/// <summary>Daily updates.</summary>
		Daily,
		/// <summary>Weekly updates.</summary>
		Weekly,
	}

	// NSInteger -> HKDefines.h
	/// <summary>Enumerates the permission of the app to read or write health data.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKAuthorizationStatus : long {
		/// <summary>The permission has not yet been determined.</summary>
		NotDetermined = 0,
		/// <summary>Sharing is not allowed.</summary>
		SharingDenied,
		/// <summary>Sharing is allowed.</summary>
		SharingAuthorized,
	}

	// NSInteger -> HKDefines.h
	/// <summary>Enumerates the biological sexes.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKBiologicalSex : long {
		/// <summary>The user has not recorded their sex in the gender binary.</summary>
		NotSet = 0,
		/// <summary>The female sex.</summary>
		Female,
		/// <summary>The male sex.</summary>
		Male,
		/// <summary>The user is not categorized as either male or female.</summary>
		[MacCatalyst (13, 1)]
		Other,
	}

	/// <summary>Specifies which sex-specific reference ranges to use for clinical measurements.</summary>
	[NoTV, iOS (27, 3), MacCatalyst (27, 3), Mac (27, 3)]
	[Native]
	public enum HKReferenceSex : long {
		/// <summary>No reference sex has been provided.</summary>
		NotSet = 0,
		/// <summary>Use reference ranges for female subjects.</summary>
		Female = 1,
		/// <summary>Use reference ranges for male subjects.</summary>
		Male = 2,
	}

	// NSInteger -> HKDefines.h
	/// <summary>Enumerates known blood types.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKBloodType : long {
		/// <summary>The user's blood type is not recorded.</summary>
		NotSet = 0,
		/// <summary>The A+ blood type.</summary>
		APositive,
		/// <summary>The A- blood type.</summary>
		ANegative,
		/// <summary>The B+ blood type.</summary>
		BPositive,
		/// <summary>The B- blood type.</summary>
		BNegative,
		/// <summary>The AB+ blood type</summary>
		ABPositive,
		/// <summary>The AB- blood type.</summary>
		ABNegative,
		/// <summary>The O+ blood type.</summary>
		OPositive,
		/// <summary>The O- blood type.</summary>
		ONegative,
	}

	// NSInteger -> HKMetadata.h
	/// <summary>Enumerates the positions at which a thermometer takes its reading.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKBodyTemperatureSensorLocation : long {
		/// <summary>The temperature reading location is unspecified.</summary>
		Other = 0,
		/// <summary>The temperature reading is taken at the user's armpit.</summary>
		Armpit,
		/// <summary>The temperature reading is taken somewhere on the user's body.</summary>
		Body,
		/// <summary>The temperature reading is taken at the user's ear.</summary>
		Ear,
		/// <summary>The temperature reading is taken at the user's finger.</summary>
		Finger,
		/// <summary>The temperature reading is taken in the user's gastrointestinal system.</summary>
		GastroIntestinal,
		/// <summary>The temperature reading is taken in the user's mouth.</summary>
		Mouth,
		/// <summary>The temperature reading is taken at the user's rectum.</summary>
		Rectum,
		/// <summary>The temperature reading is taken at the user's toe.</summary>
		Toe,
		/// <summary>The temperature reading is taken at the user's eardrum.</summary>
		EarDrum,
		/// <summary>The temperature reading is taken at the user's temporal artery.</summary>
		TemporalArtery,
		/// <summary>The temperature reading is taken at the user's forehead.</summary>
		Forehead,
	}

	// NSInteger -> HKMetadata.h
	/// <summary>Enumerates the locations at which a heart rate monitor is attached.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKHeartRateSensorLocation : long {
		/// <summary>The monitor is attached elsewhere on the user's body.</summary>
		Other = 0,
		/// <summary>The monitor is attached to the user's chest.</summary>
		Chest,
		/// <summary>The monitor is attached to the user's wrist.</summary>
		Wrist,
		/// <summary>The monitor is attached to the user's finger.</summary>
		Finger,
		/// <summary>The monitor is attached to the user's hand.</summary>
		Hand,
		/// <summary>The monitor is attached to the user's earlobe.</summary>
		EarLobe,
		/// <summary>The monitor is attached to the user's foot.</summary>
		Foot,
	}

	// NSInteger -> HKObjectType.h
	/// <summary>Enumerates how the samples of an <see cref="HealthKit.HKQuantityType" /> can be aggregated over time, for instance by summing a cumulative measure such as "active energy burned", or by averaging a discrete value such as "blood alcohol content".</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKQuantityAggregationStyle : long {
		/// <summary>The samples can be summed over a time interval.</summary>
		Cumulative = 0,
		/// <summary>The samples can be averaged over a time interval using the arithmetic mean.</summary>
		[MacCatalyst (13, 1)]
		DiscreteArithmetic,
		/// <summary>The samples can be averaged over a time interval using the arithmetic mean. Use <see cref="DiscreteArithmetic" /> instead.</summary>
		[Deprecated (PlatformName.iOS, 13, 0, message: "Use 'HKQuantityAggregationStyle.DiscreteArithmetic'.")]
		[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'HKQuantityAggregationStyle.DiscreteArithmetic'.")]
		Discrete = DiscreteArithmetic,
		/// <summary>The samples can be averaged over a time interval using a temporally weighted integration function.</summary>
		[MacCatalyst (13, 1)]
		DiscreteTemporallyWeighted,
		/// <summary>The samples can be combined over a time interval by computing the equivalent continuous sound level, as defined in IEC 61672-1.</summary>
		[MacCatalyst (13, 1)]
		DiscreteEquivalentContinuousLevel,
	}

	// NSInteger -> HKObjectType.h
	/// <summary>Enumerates the sleep states of the user: whether they're in bed, awake, or asleep, and in which sleep stage.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKCategoryValueSleepAnalysis : long {
		/// <summary>The user is in bed.</summary>
		InBed,
		/// <summary>The user is asleep, and the sleep stage isn't specified.</summary>
		Asleep,
		/// <summary>The user is awake.</summary>
		[MacCatalyst (13, 1)]
		Awake,
		/// <summary>The user is in core sleep, which corresponds to stages 1 and 2 of the AASM scoring model.</summary>
		[MacCatalyst (16, 0), iOS (16, 0), NoTV]
		AsleepCore = 3,
		/// <summary>The user is in deep sleep, which corresponds to stage 3 of the AASM scoring model.</summary>
		[MacCatalyst (16, 0), iOS (16, 0), NoTV]
		AsleepDeep = 4,
		/// <summary>The user is in REM sleep, which corresponds to the REM stage of the AASM scoring model.</summary>
		[MacCatalyst (16, 0), iOS (16, 0), NoTV]
		AsleepREM = 5,
	}

	// NSUInteger -> HKQuery.h
	/// <summary>Enumerates options available for use with the <see cref="HealthKit.HKQuery.GetPredicateForSamples(Foundation.NSDate,Foundation.NSDate,HealthKit.HKQueryOptions)" /> method.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	[Flags]
	public enum HKQueryOptions : ulong {
		/// <summary>The sample must be entirely within the date range, inclusively.</summary>
		None = 0,
		/// <summary>The sample must start at or after the specified start date.</summary>
		StrictStartDate = 1 << 0,
		/// <summary>The sample must end at or before the specified end time.</summary>
		StrictEndDate = 1 << 1,
	}

	// NSUInteger -> HKStatistics.h
	/// <summary>Enumerates options applicable to <see cref="HealthKit.HKStatisticsQuery" /> and <see cref="HealthKit.HKStatisticsCollectionQuery" /> objects.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	[Flags]
	public enum HKStatisticsOptions : ulong {
		/// <summary>Do nothing with the data.</summary>
		None = 0,
		/// <summary>Calculate each statistic by source.</summary>
		SeparateBySource = 1 << 0,
		/// <summary>Calculate the average of all the matching data.</summary>
		DiscreteAverage = 1 << 1,
		/// <summary>Find the minimum value in the matching data.</summary>
		DiscreteMin = 1 << 2,
		/// <summary>Find the maximum value in the matching data.</summary>
		DiscreteMax = 1 << 3,
		/// <summary>Calculate a sum of all the matching data.</summary>
		CumulativeSum = 1 << 4,
		/// <summary>Find the most recent value in the matching data.</summary>
		[MacCatalyst (13, 1)]
		MostRecent = 1 << 5,
		/// <summary>Calculate the total duration covered by the matching samples.</summary>
		[MacCatalyst (13, 1)]
		Duration = 1 << 6,
	}

	// NSInteger -> HKUnit.h
	/// <summary>Enumerates metric prefixes, e.g., Centi-, Deca-, Deci-. Used with factory methods of <see cref="HealthKit.HKUnit" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKMetricPrefix : long {
		/// <summary>No prefix.</summary>
		None = 0,
		/// <summary>The "pico-" prefix.</summary>
		Pico,
		/// <summary>The "nano-" prefix.</summary>
		Nano,
		/// <summary>The "micro-" prefix.</summary>
		Micro,
		/// <summary>The "milli-" prefix.</summary>
		Milli,
		/// <summary>The "centi-" prefix.</summary>
		Centi,
		/// <summary>The "deci-" prefix.</summary>
		Deci,
		/// <summary>The "deca-" prefix.</summary>
		Deca,
		/// <summary>The "hecto-" prefix.</summary>
		Hecto,
		/// <summary>The "kilo-" prefix.</summary>
		Kilo,
		/// <summary>The "mega-" prefix.</summary>
		Mega,
		/// <summary>The "giga-" prefix.</summary>
		Giga,
		/// <summary>The "tera-" prefix.</summary>
		Tera,
		/// <summary>The "femto-" prefix.</summary>
		[MacCatalyst (13, 1)]
		Femto,
	}

	/// <summary>Enumerates various activities that are considered workouts.</summary>
	[Native]
	[MacCatalyst (13, 1)]
	public enum HKWorkoutActivityType : ulong {
		/// <summary>American football.</summary>
		AmericanFootball = 1,
		/// <summary>Archery.</summary>
		Archery,
		/// <summary>Australian football.</summary>
		AustralianFootball,
		/// <summary>Badminton.</summary>
		Badminton,
		/// <summary>Baseball.</summary>
		Baseball,
		/// <summary>Basketball.</summary>
		Basketball,
		/// <summary>Bowling.</summary>
		Bowling,
		/// <summary>Boxing.</summary>
		Boxing,
		/// <summary>Climbing.</summary>
		Climbing,
		/// <summary>Cricket.</summary>
		Cricket,
		/// <summary>Cross training.</summary>
		CrossTraining,
		/// <summary>Curling.</summary>
		Curling,
		/// <summary>Cycling.</summary>
		Cycling,
		/// <summary>Dance.</summary>
		[Deprecated (PlatformName.iOS, 14, 0, message: "Use 'HKWorkoutActivityType.SocialDance' or 'HKWorkoutActivityType.CardioDance'.")]
		[Deprecated (PlatformName.MacCatalyst, 14, 0, message: "Use 'HKWorkoutActivityType.SocialDance' or 'HKWorkoutActivityType.CardioDance'.")]
		// Apple hasn't deprecated Dance or DanceInspiredTraining on macOS.
		Dance,
		/// <summary>Dance-inspired training. Use <see cref="SocialDance" />, <see cref="CardioDance" />, <see cref="Barre" />, or <see cref="Pilates" /> instead.</summary>
		[Deprecated (PlatformName.iOS, 10, 0, message: "Use 'HKWorkoutActivityType.SocialDance', 'HKWorkoutActivityType.CardioDance', 'HKWorkoutActivityType.Barre', or 'HKWorkoutActivityType.Pilates'.")]
		[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'HKWorkoutActivityType.SocialDance', 'HKWorkoutActivityType.CardioDance', 'HKWorkoutActivityType.Barre', or 'HKWorkoutActivityType.Pilates'.")]
		DanceInspiredTraining,
		/// <summary>Elliptical machine training.</summary>
		Elliptical,
		/// <summary>Equestrian sports.</summary>
		EquestrianSports,
		/// <summary>Fencing.</summary>
		Fencing,
		/// <summary>Fishing.</summary>
		Fishing,
		/// <summary>Functional strength training.</summary>
		FunctionalStrengthTraining,
		/// <summary>Golf.</summary>
		Golf,
		/// <summary>Gymnastics.</summary>
		Gymnastics,
		/// <summary>Handball.</summary>
		Handball,
		/// <summary>Hiking.</summary>
		Hiking,
		/// <summary>Hockey.</summary>
		Hockey,
		/// <summary>Hunting.</summary>
		Hunting,
		/// <summary>Lacrosse.</summary>
		Lacrosse,
		/// <summary>Martial arts.</summary>
		MartialArts,
		/// <summary>Mind and body training.</summary>
		MindAndBody,
		/// <summary>Mixed metabolic cardio training.</summary>
		[Deprecated (PlatformName.iOS, 11, 0, message: "Use 'MixedCardio' or 'HighIntensityIntervalTraining' instead.")]
		[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'MixedCardio' or 'HighIntensityIntervalTraining' instead.")]
		MixedMetabolicCardioTraining,
		/// <summary>Paddle sports.</summary>
		PaddleSports,
		/// <summary>Play.</summary>
		Play,
		/// <summary>Preparation and recovery.</summary>
		PreparationAndRecovery,
		/// <summary>Racquetball.</summary>
		Racquetball,
		/// <summary>Rowing.</summary>
		Rowing,
		/// <summary>Rugby.</summary>
		Rugby,
		/// <summary>Running.</summary>
		Running,
		/// <summary>Sailing.</summary>
		Sailing,
		/// <summary>Skating sports.</summary>
		SkatingSports,
		/// <summary>Snow sports.</summary>
		SnowSports,
		/// <summary>Soccer.</summary>
		Soccer,
		/// <summary>Softball.</summary>
		Softball,
		/// <summary>Squash.</summary>
		Squash,
		/// <summary>Stair climbing.</summary>
		StairClimbing,
		/// <summary>Surfing sports.</summary>
		SurfingSports,
		/// <summary>Swimming.</summary>
		Swimming,
		/// <summary>Table tennis.</summary>
		TableTennis,
		/// <summary>Tennis.</summary>
		Tennis,
		/// <summary>Track and field.</summary>
		TrackAndField,
		/// <summary>Traditional strength training.</summary>
		TraditionalStrengthTraining,
		/// <summary>Volleyball.</summary>
		Volleyball,
		/// <summary>Walking.</summary>
		Walking,
		/// <summary>Water fitness.</summary>
		WaterFitness,
		/// <summary>Water polo.</summary>
		WaterPolo,
		/// <summary>Water sports.</summary>
		WaterSports,
		/// <summary>Wrestling.</summary>
		Wrestling,
		/// <summary>Yoga.</summary>
		Yoga,
		/// <summary>Barre workouts.</summary>
		[MacCatalyst (13, 1)]
		Barre,
		/// <summary>Core training.</summary>
		[MacCatalyst (13, 1)]
		CoreTraining,
		/// <summary>Cross-country skiing.</summary>
		[MacCatalyst (13, 1)]
		CrossCountrySkiing,
		/// <summary>Downhill skiing.</summary>
		[MacCatalyst (13, 1)]
		DownhillSkiing,
		/// <summary>Flexibility training, such as stretching.</summary>
		[MacCatalyst (13, 1)]
		Flexibility,
		/// <summary>High-intensity interval training (HIIT).</summary>
		[MacCatalyst (13, 1)]
		HighIntensityIntervalTraining,
		/// <summary>Jumping rope.</summary>
		[MacCatalyst (13, 1)]
		JumpRope,
		/// <summary>Kickboxing.</summary>
		[MacCatalyst (13, 1)]
		Kickboxing,
		/// <summary>Pilates.</summary>
		[MacCatalyst (13, 1)]
		Pilates,
		/// <summary>Snowboarding.</summary>
		[MacCatalyst (13, 1)]
		Snowboarding,
		/// <summary>Running, walking, or doing drills on stairs.</summary>
		[MacCatalyst (13, 1)]
		Stairs,
		/// <summary>Training with a step bench.</summary>
		[MacCatalyst (13, 1)]
		StepTraining,
		/// <summary>Pushing a wheelchair at walking pace.</summary>
		[MacCatalyst (13, 1)]
		WheelchairWalkPace,
		/// <summary>Pushing a wheelchair at running pace.</summary>
		[MacCatalyst (13, 1)]
		WheelchairRunPace,
		/// <summary>Tai chi.</summary>
		[MacCatalyst (13, 1)]
		TaiChi,
		/// <summary>Mixed cardio training.</summary>
		[MacCatalyst (13, 1)]
		MixedCardio,
		/// <summary>Hand cycling.</summary>
		[MacCatalyst (13, 1)]
		HandCycling,
		/// <summary>Disc sports, such as Ultimate and disc golf.</summary>
		[MacCatalyst (13, 1)]
		DiscSports,
		/// <summary>Fitness gaming.</summary>
		[MacCatalyst (13, 1)]
		FitnessGaming,
		/// <summary>Cardio dance.</summary>
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		CardioDance = 77,
		/// <summary>Dances done in social settings, such as swing, salsa, and folk dances.</summary>
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		SocialDance = 78,
		/// <summary>Pickleball.</summary>
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		Pickleball = 79,
		/// <summary>Low-intensity stretching and mobility exercises following a more vigorous workout.</summary>
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		Cooldown = 80,
		/// <summary>A multisport workout that combines swimming, cycling, and running, such as a triathlon.</summary>
		[MacCatalyst (16, 0), iOS (16, 0), NoTV]
		SwimBikeRun = 82,
		/// <summary>The transition between the activities of a multisport workout.</summary>
		[MacCatalyst (16, 0), iOS (16, 0), NoTV]
		Transition = 83,
		/// <summary>Underwater diving.</summary>
		[MacCatalyst (17, 0), iOS (17, 0), NoTV]
		UnderwaterDiving,
		/// <summary>Another kind of workout.</summary>
		[MacCatalyst (13, 1)]
		Other = 3000,
	}

	/// <summary>Enumerates the types of events that can occur during a workout.</summary>
	[Native]
	[MacCatalyst (13, 1)]
	public enum HKWorkoutEventType : long {
		/// <summary>The activity was paused.</summary>
		Pause = 1,
		/// <summary>The activity was resumed.</summary>
		Resume,
		/// <summary>A lap of equal distance to the other laps in the workout, such as a lap around a track or across a pool.</summary>
		[MacCatalyst (13, 1)]
		Lap,
		/// <summary>A point of interest during the workout.</summary>
		[MacCatalyst (13, 1)]
		Marker,
		/// <summary>The workout was paused automatically because the user stopped moving.</summary>
		[MacCatalyst (13, 1)]
		MotionPaused,
		/// <summary>The workout was resumed automatically because the user started moving again.</summary>
		[MacCatalyst (13, 1)]
		MotionResumed,
		/// <summary>A segment of the workout, such as a mile or an interval.</summary>
		[MacCatalyst (13, 1)]
		Segment,
		/// <summary>The user requested to pause or resume the workout session.</summary>
		[MacCatalyst (13, 1)]
		PauseOrResumeRequest,
	}

	/// <summary>Contains a single value that indicates that a category value is not applicable to the category.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKCategoryValue : long {
		/// <summary>A category value is not applicable to the category.</summary>
		NotApplicable = 0,
	}

	/// <summary>Enumerates the user's cervical mucus quality.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKCategoryValueCervicalMucusQuality : long {
		/// <summary>Either not recorded or permissions not given.</summary>
		NotApplicable = 0,
		/// <summary>Little or no mucus.</summary>
		Dry = 1,
		/// <summary>Sticky mucus.</summary>
		Sticky,
		/// <summary>Creamy mucus.</summary>
		Creamy,
		/// <summary>Watery mucus.</summary>
		Watery,
		/// <summary>Mucus the color and consistency of egg whites.</summary>
		EggWhite,
	}

	/// <summary>Enumerates menopausal states recorded in a HealthKit category sample.</summary>
	[MacCatalyst (27, 0), Mac (27, 0), iOS (27, 0)]
	[Native]
	public enum HKCategoryValueMenopausalState : long {
		/// <summary>The user is in menopause.</summary>
		Menopause = 1,
		/// <summary>The user is in perimenopause.</summary>
		Perimenopause = 2,
		/// <summary>The user is not in menopause or perimenopause.</summary>
		None = 3,
	}

	/// <summary>Enumerates the amount of menstrual flow.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	[Deprecated (PlatformName.iOS, 18, 0, message: "Use 'HKCategoryValueVaginalBleeding' instead.")]
	[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "Use 'HKCategoryValueVaginalBleeding' instead.")]
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use 'HKCategoryValueVaginalBleeding' instead.")]
	[Deprecated (PlatformName.MacOSX, 15, 0, message: "Use 'HKCategoryValueVaginalBleeding' instead.")]
	public enum HKCategoryValueMenstrualFlow : long {
		/// <summary>Categorization is not applicable.</summary>
		NotApplicable = 0,
		/// <summary>The level is unspecified.</summary>
		Unspecified = 1,
		/// <summary>Light flow.</summary>
		Light,
		/// <summary>Medium flow.</summary>
		Medium,
		/// <summary>Heavy flow.</summary>
		Heavy,
		/// <summary>No flow.</summary>
		[MacCatalyst (13, 1)]
		None,
	}

	/// <summary>Enumerates the amounts of vaginal bleeding.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	public enum HKCategoryValueVaginalBleeding : long {
		/// <summary>The amount wasn't specified.</summary>
		Unspecified = 1,
		/// <summary>Light bleeding.</summary>
		Light = 2,
		/// <summary>Medium bleeding.</summary>
		Medium = 3,
		/// <summary>Heavy bleeding.</summary>
		Heavy = 4,
		/// <summary>No bleeding.</summary>
		None = 5,
	}

	/// <summary>Enumerates the results of a home ovulation test, which uses surges in hormone levels to indicate fertility.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKCategoryValueOvulationTestResult : long {
		/// <summary>The test is not applicable.</summary>
		NotApplicable = 0,
		/// <summary>The test was negative.</summary>
		Negative = 1,
		/// <summary>The test detected a surge in luteinizing hormone (LH).</summary>
		[MacCatalyst (13, 1)]
		LuteinizingHormoneSurge = 2,
		/// <summary>The test was positive. Use <see cref="LuteinizingHormoneSurge" /> instead.</summary>
		[Deprecated (PlatformName.iOS, 13, 0, message: "Use 'HKCategoryValueOvulationTestResult.LuteinizingHormoneSurge' instead.")]
		[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'HKCategoryValueOvulationTestResult.LuteinizingHormoneSurge' instead.")]
		Positive = LuteinizingHormoneSurge,
		/// <summary>The test was indeterminate.</summary>
		Indeterminate = 3,
		/// <summary>The test detected a surge in estrogen.</summary>
		[MacCatalyst (13, 1)]
		EstrogenSurge = 4,
	}

	/// <summary>Enumerates whether the user stood or not during an hour.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKCategoryValueAppleStandHour : long {
		/// <summary>The user did stand for at least a few minutes.</summary>
		Stood = 0,
		/// <summary>The user did not stand.</summary>
		Idle,
	}

	/// <summary>Enumerates the types of audio exposure events.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKCategoryValueAudioExposureEvent : long {
		/// <summary>The user was in a loud environment.</summary>
		LoudEnvironment = 1,
	}

	/// <summary>Enumerates skin types using the Fitzpatrick scale.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKFitzpatrickSkinType : long {
		/// <summary>Either the user's skin type has not been set or permissions have not been granted.</summary>
		NotSet = 0,
		/// <summary>Pale white skin that never tans and burns easily.</summary>
		I,
		/// <summary>White skin that tans minimally and burns easily.</summary>
		II,
		/// <summary>White to light-brown skin that tans uniformly and burns moderately.</summary>
		III,
		/// <summary>Beige-olive, lightly-tanned skin that tans uniformly and burns moderately.</summary>
		IV,
		/// <summary>Brown skin that tans profusely and rarely burns.</summary>
		V,
		/// <summary>Dark brown to black skin that tans profusely and never burns.</summary>
		VI,
	}

	/// <summary>Enumerates constants that describe wheelchair use.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKWheelchairUse : long {
		/// <summary>Indicates that a wheelchair use value was not set.</summary>
		NotSet = 0,
		/// <summary>Indicates that a wheelchair was not used.</summary>
		No,
		/// <summary>Indicates that a wheelchair was used.</summary>
		Yes,
	}

	/// <summary>Enumerates weather types.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKWeatherCondition : long {
		/// <summary>The weather has not been indicated.</summary>
		None = 0,
		/// <summary>Indicates that the weather is clear.</summary>
		Clear,
		/// <summary>Indicates that the weather is fair.</summary>
		Fair,
		/// <summary>Indicates that the weather is partly cloudy.</summary>
		PartlyCloudy,
		/// <summary>Indicates that the weather is mostly cloudy.</summary>
		MostlyCloudy,
		/// <summary>Indicates that the weather is cloudy.</summary>
		Cloudy,
		/// <summary>Indicates that the weather is foggy.</summary>
		Foggy,
		/// <summary>Indicates haze.</summary>
		Haze,
		/// <summary>Indicates that it is windy outside.</summary>
		Windy,
		/// <summary>Indicates that the weather is blustery.</summary>
		Blustery,
		/// <summary>Indicates smoky weather.</summary>
		Smoky,
		/// <summary>Indicates that the weather is dusty.</summary>
		Dust,
		/// <summary>Indicates falling snow.</summary>
		Snow,
		/// <summary>Indicates hail.</summary>
		Hail,
		/// <summary>Indicates sleet.</summary>
		Sleet,
		/// <summary>Indicates freezing drizzle.</summary>
		FreezingDrizzle,
		/// <summary>Indicates freezing rain.</summary>
		FreezingRain,
		/// <summary>Indicates mixed rain and hail.</summary>
		MixedRainAndHail,
		/// <summary>Indicates mixed rain and snow.</summary>
		MixedRainAndSnow,
		/// <summary>Indicates mixed rain and sleet.</summary>
		MixedRainAndSleet,
		/// <summary>Indicates mixed sleet and snow.</summary>
		MixedSnowAndSleet,
		/// <summary>Indicates that the weather is drizzly.</summary>
		Drizzle,
		/// <summary>Indicates scattered showers.</summary>
		ScatteredShowers,
		/// <summary>Indicates showers.</summary>
		Showers,
		/// <summary>Indicates thunderstorms.</summary>
		Thunderstorms,
		/// <summary>Indicates a tropical storm.</summary>
		TropicalStorm,
		/// <summary>Indicates that there is a hurricane.</summary>
		Hurricane,
		/// <summary>Indicates one or more tornadoes.</summary>
		Tornado,
	}

	/// <summary>Enumerates the types of locations where a swimming workout can take place.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKWorkoutSwimmingLocationType : long {
		/// <summary>The location type is unknown.</summary>
		Unknown = 0,
		/// <summary>The workout took place in a pool.</summary>
		Pool,
		/// <summary>The workout took place in open water.</summary>
		OpenWater,
	}

	/// <summary>Enumerates the swimming stroke styles.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKSwimmingStrokeStyle : long {
		/// <summary>The stroke style is unknown.</summary>
		Unknown = 0,
		/// <summary>A mix of stroke styles.</summary>
		Mixed,
		/// <summary>Freestyle.</summary>
		Freestyle,
		/// <summary>Backstroke.</summary>
		Backstroke,
		/// <summary>Breaststroke.</summary>
		Breaststroke,
		/// <summary>Butterfly.</summary>
		Butterfly,
		/// <summary>Swimming with a kickboard.</summary>
		[MacCatalyst (16, 0), iOS (16, 0), NoTV]
		Kickboard = 6,
	}

	/// <summary>Enumerates the reasons for why insulin was provided.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKInsulinDeliveryReason : long {
		/// <summary>Indicates that a dose was given to maintain a base level of blood chemistry.</summary>
		Basal = 1,
		/// <summary>Indicates that a dose was given in response to an event, such as a meal, that affected blood chemistry.</summary>
		Bolus,
	}

	/// <summary>Enumerates values that tell whether a blood glucose level was taken before or after a meal.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKBloodGlucoseMealTime : long {
		/// <summary>Indicates a measurement taken before a meal.</summary>
		Preprandial = 1,
		/// <summary>Indicates a measurement taken after a meal.</summary>
		Postprandial,
	}

	/// <summary>Enumerates the tests used to establish a VO2 max value.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKVO2MaxTestType : long {
		/// <summary>The user exercised to their physical limit, and their actual VO2 max was measured.</summary>
		MaxExercise = 1,
		/// <summary>The VO2 max value was estimated from a submaximal exercise test, done below the user's physical limit.</summary>
		PredictionSubMaxExercise,
		/// <summary>The VO2 max value was estimated without exercise, using an equation based on user metrics.</summary>
		PredictionNonExercise,
		/// <summary>The VO2 max value was estimated from a step test.</summary>
		[iOS (26, 0), TV (26, 0), MacCatalyst (26, 0), Mac (26, 0)]
		PredictionStepTest,
	}

	/// <summary>Enumerates Fast Healthcare Interoperability Resources (FHIR) types.</summary>
	[MacCatalyst (13, 1)]
	public enum HKFhirResourceType {
		/// <summary>Indicates allergy or intolerance information.</summary>
		[Field ("HKFHIRResourceTypeAllergyIntolerance")]
		AllergyIntolerance,
		/// <summary>Indicates medical condition information.</summary>
		[Field ("HKFHIRResourceTypeCondition")]
		Condition,
		/// <summary>Indicates immunization information.</summary>
		[Field ("HKFHIRResourceTypeImmunization")]
		Immunization,
		/// <summary>Indicates information about dispensed or delivered medications.</summary>
		[Field ("HKFHIRResourceTypeMedicationDispense")]
		MedicationDispense,
		/// <summary>Indicates information about ordered medications.</summary>
		[Field ("HKFHIRResourceTypeMedicationOrder")]
		MedicationOrder,
		/// <summary>Indicates information about patient statements of medication taken.</summary>
		[Field ("HKFHIRResourceTypeMedicationStatement")]
		MedicationStatement,
		/// <summary>Indicates information about a medical observation.</summary>
		[Field ("HKFHIRResourceTypeObservation")]
		Observation,
		/// <summary>Indicates information about a procedure performed.</summary>
		[Field ("HKFHIRResourceTypeProcedure")]
		Procedure,
		/// <summary>Indicates information about requested or ordered medications.</summary>
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[Field ("HKFHIRResourceTypeMedicationRequest")]
		MedicationRequest,
		/// <summary>Indicates information about insurance coverage.</summary>
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[Field ("HKFHIRResourceTypeCoverage")]
		Coverage,
		/// <summary>Indicates a diagnostic report, such as the results and interpretation of diagnostic tests.</summary>
		[iOS (16, 4), MacCatalyst (16, 4)]
		[Field ("HKFHIRResourceTypeDiagnosticReport")]
		DiagnosticReport,
		/// <summary>Indicates a reference to a document, such as a clinical note.</summary>
		[iOS (16, 4), MacCatalyst (16, 4)]
		[Field ("HKFHIRResourceTypeDocumentReference")]
		DocumentReference,
	}

	/// <summary>Enumerates clinical record type identifiers.</summary>
	[MacCatalyst (13, 1)]
	public enum HKClinicalTypeIdentifier {

		/// <summary>Indicates an allergy record.</summary>
		[Field ("HKClinicalTypeIdentifierAllergyRecord")]
		AllergyRecord,
		/// <summary>Indicates a record for a medical condition.</summary>
		[Field ("HKClinicalTypeIdentifierConditionRecord")]
		ConditionRecord,
		/// <summary>Indicates an immunization record.</summary>
		[Field ("HKClinicalTypeIdentifierImmunizationRecord")]
		ImmunizationRecord,
		/// <summary>Indicates a lab result record.</summary>
		[Field ("HKClinicalTypeIdentifierLabResultRecord")]
		LabResultRecord,
		/// <summary>Indicates a record of medication.</summary>
		[Field ("HKClinicalTypeIdentifierMedicationRecord")]
		MedicationRecord,
		/// <summary>Indicates a record of a procedure.</summary>
		[Field ("HKClinicalTypeIdentifierProcedureRecord")]
		ProcedureRecord,
		/// <summary>Indicates a record of a vital sign.</summary>
		[Field ("HKClinicalTypeIdentifierVitalSignRecord")]
		VitalSignRecord,
		/// <summary>Indicates a record of the user's insurance coverage.</summary>
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[Field ("HKClinicalTypeIdentifierCoverageRecord")]
		CoverageRecord,
		/// <summary>Indicates a clinical note record.</summary>
		[iOS (16, 4)]
		[MacCatalyst (16, 4)]
		[Field ("HKClinicalTypeIdentifierClinicalNoteRecord")]
		ClinicalNoteRecord,
	}

	/// <summary>Enumerates values that tell when an app should request user permission for access.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKAuthorizationRequestStatus : long {
		/// <summary>Indicates that it is unknown whether the app should request user permission.</summary>
		Unknown = 0,
		/// <summary>Indicates that the app should request user permission.</summary>
		ShouldRequest,
		/// <summary>Indicates that the app does not need to request user permission.</summary>
		Unnecessary,
	}

	/// <summary>Enumerates the values for appetite changes.</summary>
	[iOS (13, 6)]
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKCategoryValueAppetiteChanges : long {
		/// <summary>No change was specified.</summary>
		Unspecified = 0,
		/// <summary>The appetite didn't change.</summary>
		NoChange,
		/// <summary>The appetite decreased.</summary>
		Decreased,
		/// <summary>The appetite increased.</summary>
		Increased,
	}

	/// <summary>Enumerates the versions of the algorithm used to classify an electrocardiogram.</summary>
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum HKAppleEcgAlgorithmVersion : long {
		/// <summary>Version 1 of the algorithm.</summary>
		Version1 = 1,
		/// <summary>Version 2 of the algorithm.</summary>
		Version2 = 2,
	}

	/// <summary>Enumerates the types of environmental audio exposure events.</summary>
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum HKCategoryValueEnvironmentalAudioExposureEvent : long {
		/// <summary>The momentary audio exposure limit was exceeded.</summary>
		MomentaryLimit = 1,
	}

	/// <summary>Enumerates whether a symptom or condition is present.</summary>
	[iOS (13, 6)]
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKCategoryValuePresence : long {
		/// <summary>It's present.</summary>
		Present = 0,
		/// <summary>It's not present.</summary>
		NotPresent,
	}

	/// <summary>Enumerates the severity of a symptom.</summary>
	[iOS (13, 6)]
	[MacCatalyst (13, 1)]
	[Native]
	public enum HKCategoryValueSeverity : long {
		/// <summary>The severity wasn't specified.</summary>
		Unspecified = 0,
		/// <summary>The symptom isn't present.</summary>
		NotPresent,
		/// <summary>The symptom is mild.</summary>
		Mild,
		/// <summary>The symptom is moderate.</summary>
		Moderate,
		/// <summary>The symptom is severe.</summary>
		Severe,
	}

	/// <summary>Enumerates the sides of the body where a device was placed.</summary>
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum HKDevicePlacementSide : long {
		/// <summary>The side is unknown.</summary>
		Unknown = 0,
		/// <summary>The left side.</summary>
		Left,
		/// <summary>The right side.</summary>
		Right,
		/// <summary>The center.</summary>
		Central,
	}

	/// <summary>Enumerates the classifications of an electrocardiogram.</summary>
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum HKElectrocardiogramClassification : long {
		/// <summary>No classification was set.</summary>
		NotSet = 0,
		/// <summary>A sinus rhythm.</summary>
		SinusRhythm,
		/// <summary>Atrial fibrillation.</summary>
		AtrialFibrillation,
		/// <summary>Inconclusive because of a low heart rate.</summary>
		InconclusiveLowHeartRate,
		/// <summary>Inconclusive because of a high heart rate.</summary>
		InconclusiveHighHeartRate,
		/// <summary>Inconclusive because of a poor reading.</summary>
		InconclusivePoorReading,
		/// <summary>Inconclusive for another reason.</summary>
		InconclusiveOther,
		/// <summary>The classification wasn't recognized.</summary>
		Unrecognized = 100,
	}

	/// <summary>Enumerates the leads of an electrocardiogram.</summary>
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum HKElectrocardiogramLead : long {
		/// <summary>The lead recorded by an Apple Watch, which is similar to lead I.</summary>
		AppleWatchSimilarToLeadI = 1,
	}

	/// <summary>Enumerates whether the user reported symptoms during an electrocardiogram.</summary>
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum HKElectrocardiogramSymptomsStatus : long {
		/// <summary>The symptom status wasn't set.</summary>
		NotSet = 0,
		/// <summary>The user reported no symptoms.</summary>
		None = 1,
		/// <summary>The user reported symptoms.</summary>
		Present = 2,
	}

	/// <summary>Enumerates the releases of the FHIR (Fast Healthcare Interoperability Resources) standard.</summary>
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	public enum HKFhirRelease {
		/// <summary>The DSTU2 release.</summary>
		[Field ("HKFHIRReleaseDSTU2")]
		Dstu2,
		/// <summary>The R4 release.</summary>
		[Field ("HKFHIRReleaseR4")]
		R4,
		/// <summary>The release is unknown.</summary>
		[Field ("HKFHIRReleaseUnknown")]
		Unknown,
	}

	/// <summary>Enumerates the types of tests used to measure heart rate recovery.</summary>
	[MacCatalyst (16, 0), iOS (16, 0), NoTV]
	[Native]
	public enum HKHeartRateRecoveryTestType : long {
		/// <summary>A maximum-effort exercise.</summary>
		MaxExercise = 1,
		/// <summary>A prediction based on a sub-maximal exercise.</summary>
		PredictionSubMaxExercise,
		/// <summary>A prediction that doesn't involve exercise.</summary>
		PredictionNonExercise,
		/// <summary>Identifies a step-test protocol used to predict heart rate recovery.</summary>
		[iOS (27, 2), Mac (27, 2), MacCatalyst (27, 2)]
		StepTest = 4,
	}

	/// <summary>Enumerates the directions of the base of a prism in a vision prescription.</summary>
	[MacCatalyst (16, 0), iOS (16, 0), NoTV]
	[Native]
	public enum HKPrismBase : long {
		/// <summary>No prism base.</summary>
		None = 0,
		/// <summary>The base points up.</summary>
		Up,
		/// <summary>The base points down.</summary>
		Down,
		/// <summary>The base points in, toward the nose.</summary>
		In,
		/// <summary>The base points out, away from the nose.</summary>
		Out,
	}

	/// <summary>Enumerates the motion contexts of the user.</summary>
	[MacCatalyst (16, 0), iOS (16, 0), NoTV]
	[Native]
	public enum HKUserMotionContext : long {
		/// <summary>No motion context was set.</summary>
		NotSet = 0,
		/// <summary>The user is stationary.</summary>
		Stationary,
		/// <summary>The user is active.</summary>
		Active,
	}

	/// <summary>Enumerates the eyes a vision prescription applies to.</summary>
	[MacCatalyst (16, 0), iOS (16, 0), NoTV]
	[Native]
	public enum HKVisionEye : long {
		/// <summary>The left eye.</summary>
		Left = 1,
		/// <summary>The right eye.</summary>
		Right,
	}

	/// <summary>Enumerates the types of vision prescriptions.</summary>
	[MacCatalyst (16, 0), iOS (16, 0), NoTV]
	[Native]
	public enum HKVisionPrescriptionType : ulong {
		/// <summary>A prescription for glasses.</summary>
		Glasses = 1,
		/// <summary>A prescription for contact lenses.</summary>
		Contacts,
	}

	/// <summary>Enumerates the types of tests used to determine cycling functional threshold power.</summary>
	[MacCatalyst (17, 0), iOS (17, 0)]
	[Native]
	public enum HKCyclingFunctionalThresholdPowerTestType : long {
		/// <summary>A maximum-effort exercise lasting 60 minutes.</summary>
		MaxExercise60Minute = 1,
		/// <summary>A maximum-effort exercise lasting 20 minutes.</summary>
		MaxExercise20Minute,
		/// <summary>A ramp test.</summary>
		RampTest,
		/// <summary>The value was predicted from an exercise.</summary>
		PredictionExercise,
	}

	/// <summary>Enumerates how physical effort was estimated.</summary>
	[MacCatalyst (17, 0), iOS (17, 0)]
	[Native]
	public enum HKPhysicalEffortEstimationType : long {
		/// <summary>The effort was estimated from an external standard, such as a stationary bike.</summary>
		ActivityLookup = 1,
		/// <summary>The effort was estimated from device sensor data.</summary>
		DeviceSensed,
	}

	/// <summary>Enumerates the salinity of the water in which a workout took place.</summary>
	[MacCatalyst (17, 0), iOS (17, 0)]
	[Native]
	public enum HKWaterSalinity : long {
		/// <summary>Fresh water.</summary>
		FreshWater = 1,
		/// <summary>Salt water.</summary>
		SaltWater,
	}

	/// <summary>Enumerates the types of workout sessions.</summary>
	[iOS (17, 0)]
	[Native]
	public enum HKWorkoutSessionType : long {
		/// <summary>The primary session, which runs on the device that started it.</summary>
		Primary = 0,
		/// <summary>A mirrored session, which reflects a primary session running on another device.</summary>
		Mirrored,
	}
}
