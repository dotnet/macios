
using System.ComponentModel;

namespace HomeKit {

	/// <summary>Error codes returned by HomeKit operations.</summary>
	[Native ("HMErrorCode")]
	public enum HMError : long {
		/// <summary>An unexpected error occurred.</summary>
		UnexpectedError = -1,
		/// <summary>The container already has the object and another cannot be added.</summary>
		AlreadyExists = 1,
		/// <summary>The object was not found in the container.</summary>
		NotFound = 2,
		/// <summary>A parameter was invalid.</summary>
		InvalidParameter = 3,
		/// <summary>The accessory could not be reached.</summary>
		AccessoryNotReachable = 4,
		/// <summary>The characteristic cannot be written to.</summary>
		ReadOnlyCharacteristic = 5,
		/// <summary>The characteristic cannot be read.</summary>
		WriteOnlyCharacteristic = 6,
		/// <summary>The notification could not be enabled because it is not supported.</summary>
		NotificationNotSupported = 7,
		/// <summary>The operation timed out.</summary>
		OperationTimedOut = 8,
		/// <summary>The accessory was turned off.</summary>
		AccessoryPoweredOff = 9,
		/// <summary>Access to a resource was denied.</summary>
		AccessDenied = 10,
		/// <summary>The object could not be associated because it was already associated with another home.</summary>
		ObjectAssociatedToAnotherHome = 11,
		/// <summary>The operation could not be performed because the object was not associated with any home.</summary>
		ObjectNotAssociatedToAnyHome = 12,
		/// <summary>The object could not be associated because it was already associated with the home.</summary>
		ObjectAlreadyAssociatedToHome = 13,
		/// <summary>The accessory was busy.</summary>
		AccessoryIsBusy = 14,
		/// <summary>Another operation was in progress.</summary>
		OperationInProgress = 15,
		/// <summary>The accessory was out of resources.</summary>
		AccessoryOutOfResources = 16,
		/// <summary>The user lacked the privilege to perform the operation.</summary>
		InsufficientPrivileges = 17,
		/// <summary>The accessory could not be paired.</summary>
		AccessoryPairingFailed = 18,
		/// <summary>An invalid data format was specified.</summary>
		InvalidDataFormatSpecified = 19,
		/// <summary>A parameter that must not be <see langword="null" /> was supplied as <see langword="null" />.</summary>
		NilParameter = 20,
		/// <summary>The supplied parameter was not configured.</summary>
		UnconfiguredParameter = 21,
		/// <summary>An invalid abstract base class was used.</summary>
		InvalidClass = 22,
		/// <summary>The operation was canceled.</summary>
		OperationCancelled = 23,
		/// <summary>The room that specifies the entire home could not be added to a zone within the home.</summary>
		RoomForHomeCannotBeInZone = 24,
		/// <summary>An operation tried to execute an empty action set.</summary>
		NoActionsInActionSet = 25,
		/// <summary>An operation tried to activate a trigger that had no action sets.</summary>
		NoRegisteredActionSets = 26,
		/// <summary>A required parameter was missing.</summary>
		MissingParameter = 27,
		/// <summary>The date the action was to be fired was in the past.</summary>
		FireDateInPast = 28,
		/// <summary>An attempt was made to update the room for the entire home.</summary>
		RoomForHomeCannotBeUpdated = 29,
		/// <summary>The action was already in another action set and could not be added.</summary>
		ActionInAnotherActionSet = 30,
		/// <summary>The object could not be associated because another existing object has a similar name.</summary>
		ObjectWithSimilarNameExistsInHome = 31,
		/// <summary>A home with a similar name already exists.</summary>
		HomeWithSimilarNameExists = 32,
		/// <summary>An attempt was made to rename an object, but the new name was too similar to an existing object.</summary>
		RenameWithSimilarName = 33,
		/// <summary>The accessory could not be removed because it is bridged.</summary>
		CannotRemoveNonBridgeAccessory = 34,
		/// <summary>The supplied name contains prohibited characters.</summary>
		NameContainsProhibitedCharacters = 35,
		/// <summary>The supplied name started with invalid characters.</summary>
		NameDoesNotStartWithValidCharacters = 36,
		/// <summary>The supplied user ID was not an email address.</summary>
		UserIDNotEmailAddress = 37,
		/// <summary>A user declined to add the user.</summary>
		UserDeclinedAddingUser = 38,
		/// <summary>The user declined to remove a user.</summary>
		UserDeclinedRemovingUser = 39,
		/// <summary>A user declined an invitation from the user.</summary>
		UserDeclinedInvite = 40,
		/// <summary>An unspecified user management error occurred.</summary>
		UserManagementFailed = 41,
		/// <summary>The recurrence length was too small.</summary>
		RecurrenceTooSmall = 42,
		/// <summary>Data of an incorrect type were provided.</summary>
		InvalidValueType = 43,
		/// <summary>A value did not meet its required minimum.</summary>
		ValueLowerThanMinimum = 44,
		/// <summary>A value exceeded its allowed maximum.</summary>
		ValueHigherThanMaximum = 45,
		/// <summary>The maximum string length was exceeded.</summary>
		StringLongerThanMaximum = 46,
		/// <summary>Home access was not authorized.</summary>
		HomeAccessNotAuthorized = 47,
		/// <summary>The operation is not supported.</summary>
		OperationNotSupported = 48,
		/// <summary>The maximum number of objects have already been created or stored.</summary>
		MaximumObjectLimitReached = 49,
		/// <summary>The accessory's response was invalid.</summary>
		AccessorySentInvalidResponse = 50,
		/// <summary>The minimum string length was not met.</summary>
		StringShorterThanMinimum = 51,
		/// <summary>An unspecified error occurred.</summary>
		GenericError = 52,
		/// <summary>There was a security failure.</summary>
		SecurityFailure = 53,
		/// <summary>There was a communication error.</summary>
		CommunicationFailure = 54,
		/// <summary>The message could not be authenticated.</summary>
		MessageAuthenticationFailed = 55,
		/// <summary>The message size was invalid.</summary>
		InvalidMessageSize = 56,
		/// <summary>A failure occurred while attempting to discover an accessory.</summary>
		AccessoryDiscoveryFailed = 57,
		/// <summary>An error occurred while processing the client's request.</summary>
		ClientRequestError = 58,
		/// <summary>The accessory response indicated an error.</summary>
		AccessoryResponseError = 59,
		/// <summary>The supplied name ended with invalid characters.</summary>
		NameDoesNotEndWithValidCharacters = 60,
		/// <summary>The accessory was blocked.</summary>
		AccessoryIsBlocked = 61,
		/// <summary>The associated service type was invalid.</summary>
		InvalidAssociatedServiceType = 62,
		/// <summary>The action set failed to execute.</summary>
		ActionSetExecutionFailed = 63,
		/// <summary>The action set partially succeeded.</summary>
		ActionSetExecutionPartialSuccess = 64,
		/// <summary>The action set was already in progress.</summary>
		ActionSetExecutionInProgress = 65,
		/// <summary>The accessory was out of compliance.</summary>
		AccessoryOutOfCompliance = 66,
		/// <summary>Data resetting failed.</summary>
		DataResetFailure = 67,
		/// <summary>The notification could not be enabled because it already was enabled.</summary>
		NotificationAlreadyEnabled = 68,
		/// <summary>The recurrence was required to be within the specified boundaries, and it was not.</summary>
		RecurrenceMustBeOnSpecifiedBoundaries = 69,
		/// <summary>The date was required to be within specified boundaries, and it was not.</summary>
		DateMustBeOnSpecifiedBoundaries = 70,
		/// <summary>The trigger could not be activated because it takes place too far into the future.</summary>
		CannotActivateTriggerTooFarInFuture = 71,
		/// <summary>The recurrence length was too large.</summary>
		RecurrenceTooLarge = 72,
		/// <summary>The read or write partially succeeded.</summary>
		ReadWritePartialSuccess = 73,
		/// <summary>The read or write failed.</summary>
		ReadWriteFailure = 74,
		/// <summary>The user or application is not signed in to iCloud.</summary>
		NotSignedIntoICloud = 75,
#if !XAMCORE_5_0
		/// <summary>An alias for <see cref="NotSignedIntoICloud" />.</summary>
		[Obsolete ("Use 'NotSignedIntoICloud' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		NotSignedIntoiCloud = NotSignedIntoICloud,
#endif
		/// <summary>Keychain synchronization was not enabled.</summary>
		KeychainSyncNotEnabled = 76,
		/// <summary>Data was synchronizing.</summary>
		CloudDataSyncInProgress = 77,
		/// <summary>The network was unavailable.</summary>
		NetworkUnavailable = 78,
		/// <summary>The accessory could not be added.</summary>
		AddAccessoryFailed = 79,
		/// <summary>An entitlement was missing.</summary>
		MissingEntitlement = 80,
		/// <summary>An accessory, accessed via a bridge, cannot be unblocked.</summary>
		CannotUnblockNonBridgeAccessory = 81,
		/// <summary>The device is locked.</summary>
		DeviceLocked = 82,
		/// <summary>The user attempted to remove a non-deletable <see cref="HomeKit.HMActionSet" />.</summary>
		CannotRemoveBuiltinActionSet = 83,
		/// <summary>The user has not made their home's location available.</summary>
		LocationForHomeDisabled = 84,
		/// <summary>The user has not explicitly allowed location services.</summary>
		NotAuthorizedForLocationServices = 85,
		// iOS 9.3
		/// <summary>The error should be diagnosed using the user manual.</summary>
		ReferToUserManual = 86,
		// iOS 10.0
		/// <summary>Authorization is required.</summary>
		InvalidOrMissingAuthorizationData = 87,
		/// <summary>The accessory, expected to be reachable via a bridge, is not reachable.</summary>
		BridgedAccessoryNotReachable = 88,
		/// <summary>The user has not explicitly allowed access to the device microphone.</summary>
		NotAuthorizedForMicrophoneAccess = 89,
		// iOS 10.2
		/// <summary>The network was not compatible.</summary>
		IncompatibleNetwork = 90,
		// iOS 11
		/// <summary>No home hub was available.</summary>
		NoHomeHub = 91,
		/// <summary>The hub was not compatible.</summary>
		IncompatibleHomeHub = 92, // HMErrorCodeNoCompatibleHomeHub introduced and deprecated on iOS 11. HMErrorCodeIncompatibleHomeHub = HMErrorCodeNoCompatibleHomeHub.
		/// <summary>The accessory could not be added because it was not compatible with HomeKit.</summary>
		IncompatibleAccessory = 93,
		/// <summary>An object with a similar name already exists.</summary>
		ObjectWithSimilarNameExists = 95,
		/// <summary>The accessory's ownership could not be established.</summary>
		OwnershipFailure = 96,
		/// <summary>The home already has the maximum number of accessories of this type.</summary>
		MaximumAccessoriesOfTypeInHome = 97,
		/// <summary>HomeKit could not generate Wi-Fi credentials.</summary>
		WiFiCredentialGenerationFailed = 98,
		// iOS 14
		/// <summary>The operation does not support enterprise networks.</summary>
		EnterpriseNetworkNotSupported = 99,
		/// <summary>The operation timed out while waiting for the accessory.</summary>
		TimedOutWaitingForAccessory = 100,
		/// <summary>Communication with the accessory failed.</summary>
		AccessoryCommunicationFailure = 101,
		/// <summary>The accessory could not join the network.</summary>
		FailedToJoinNetwork = 102,
		// iOS 15
		/// <summary>The accessory is suspended.</summary>
		AccessoryIsSuspended = 103,
		// iOS 17.4
		/// <summary>Part of the communication failed.</summary>
		PartialCommunicationFailure = 104,
		// iOS 18.4
		/// <summary>The home must be upgraded before the operation can proceed.</summary>
		HomeUpgradeRequired = 105,
#if !XAMCORE_5_0
		// iOS 26.1 - Apple removed this enum value from native headers in Xcode 26.4
		/// <summary>The operation exceeded a quota.</summary>
		QuotaExceeded = 106,
#endif
	}


	// conveniance enum (ObjC uses NSString)
	/// <summary>Enumerates known types of <see cref="HomeKit.HMCharacteristic" />.</summary>
	public enum HMCharacteristicType {
		/// <summary>No type is specified.</summary>
		None,

		/// <summary>A Boolean value that indicates the accessory's power state.</summary>
		[Field ("HMCharacteristicTypePowerState")]
		PowerState,

		/// <summary>A float that indicates the hue of a color in degrees.</summary>
		[Field ("HMCharacteristicTypeHue")]
		Hue,

		/// <summary>A float that indicates the saturation of a color.</summary>
		[Field ("HMCharacteristicTypeSaturation")]
		Saturation,

		/// <summary>An integer brightness percentage.</summary>
		[Field ("HMCharacteristicTypeBrightness")]
		Brightness,

		/// <summary>A <see cref="HomeKit.HMCharacteristicValueTemperatureUnit" /> value that indicates the units in which the accessory reports temperature.</summary>
		[Field ("HMCharacteristicTypeTemperatureUnits")]
		TemperatureUnits,

		/// <summary>A float that indicates the current temperature in degrees Celsius.</summary>
		[Field ("HMCharacteristicTypeCurrentTemperature")]
		CurrentTemperature,

		/// <summary>A float that indicates the desired temperature in degrees Celsius.</summary>
		[Field ("HMCharacteristicTypeTargetTemperature")]
		TargetTemperature,

		/// <summary>A <see cref="HomeKit.HMCharacteristicValueHeatingCooling" /> value that indicates the heating or cooling state.</summary>
		[Field ("HMCharacteristicTypeCurrentHeatingCooling")]
		CurrentHeatingCooling,

		/// <summary>A <see cref="HomeKit.HMCharacteristicValueHeatingCooling" /> that represents the desired heating or cooling state.</summary>
		[Field ("HMCharacteristicTypeTargetHeatingCooling")]
		TargetHeatingCooling,

		/// <summary>A float that indicates the Celsius temperature above which cooling begins.</summary>
		[Field ("HMCharacteristicTypeCoolingThreshold")]
		CoolingThreshold,

		/// <summary>A float that indicates the Celsius temperature below which heating begins.</summary>
		[Field ("HMCharacteristicTypeHeatingThreshold")]
		HeatingThreshold,

		/// <summary>A float that indicates the current relative humidity percentage.</summary>
		[Field ("HMCharacteristicTypeCurrentRelativeHumidity")]
		CurrentRelativeHumidity,

		/// <summary>A float that indicates the desired percentage of relative humidity.</summary>
		[Field ("HMCharacteristicTypeTargetRelativeHumidity")]
		TargetRelativeHumidity,

		/// <summary>A <see cref="HomeKit.HMCharacteristicValueDoorState" /> value that indicates the door state.</summary>
		[Field ("HMCharacteristicTypeCurrentDoorState")]
		CurrentDoorState,

		/// <summary>A <see cref="HomeKit.HMCharacteristicValueDoorState" /> that represents the desired door state.</summary>
		[Field ("HMCharacteristicTypeTargetDoorState")]
		TargetDoorState,

		/// <summary>A Boolean that indicates whether the accessory has detected an obstruction.</summary>
		[Field ("HMCharacteristicTypeObstructionDetected")]
		ObstructionDetected,

		/// <summary>A string that contains the name of the accessory.</summary>
		[Field ("HMCharacteristicTypeName")]
		Name,

		/// <summary>A string that specifies the accessory manufacturer.</summary>
		[Deprecated (PlatformName.TvOS, 11, 0, message: "Use 'HMAccessory.Manufacturer' instead.")]
		[Deprecated (PlatformName.iOS, 11, 0, message: "Use 'HMAccessory.Manufacturer' instead.")]
		[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'HMAccessory.Manufacturer' instead.")]
		[Field ("HMCharacteristicTypeManufacturer")]
		Manufacturer,

		/// <summary>A string that specifies the model of the accessory.</summary>
		[Deprecated (PlatformName.TvOS, 11, 0, message: "Use 'HMAccessory.Model' instead.")]
		[Deprecated (PlatformName.iOS, 11, 0, message: "Use 'HMAccessory.Model' instead.")]
		[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'HMAccessory.Model' instead.")]
		[Field ("HMCharacteristicTypeModel")]
		Model,

		/// <summary>A string that contains a serial number for an accessory.</summary>
		[Deprecated (PlatformName.TvOS, 11, 0, message: "No longer supported.")]
		[Deprecated (PlatformName.iOS, 11, 0, message: "No longer supported.")]
		[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "No longer supported.")]
		[Field ("HMCharacteristicTypeSerialNumber")]
		SerialNumber,

		/// <summary>A write-only Boolean that is used to identify the device.</summary>
		[Field ("HMCharacteristicTypeIdentify")]
		Identify,

		/// <summary>A <see cref="HomeKit.HMCharacteristicValueRotationDirection" /> value that indicates the accessory's rotatoin.</summary>
		[Field ("HMCharacteristicTypeRotationDirection")]
		RotationDirection,

		/// <summary>A float that indicates the accessory's rotation speed.</summary>
		[Field ("HMCharacteristicTypeRotationSpeed")]
		RotationSpeed,

		/// <summary>A Boolean value that indicates whether an outlet is in use.</summary>
		[Field ("HMCharacteristicTypeOutletInUse")]
		OutletInUse,

		/// <summary>A string that contains the version of the accessory.</summary>
		[Field ("HMCharacteristicTypeVersion")]
		Version,

		/// <summary>TLV8 data, in an NSData object, that contains the log data for the accessory.</summary>
		[Field ("HMCharacteristicTypeLogs")]
		Logs,

		/// <summary>A Boolean that indicates whether a device provides audio feedback.</summary>
		[Field ("HMCharacteristicTypeAudioFeedback")]
		AudioFeedback,

		/// <summary>A Boolean that indicates whether admin access is required.</summary>
		[Field ("HMCharacteristicTypeAdminOnlyAccess")]
		AdminOnlyAccess,

		/// <summary>A Boolean that indicates whether the accessory has detected movement.</summary>
		[Field ("HMCharacteristicTypeMotionDetected")]
		MotionDetected,

		/// <summary>A <see cref="HomeKit.HMCharacteristicValueLockMechanismState" /> value that indicates the lock mechanism state.</summary>
		[Field ("HMCharacteristicTypeCurrentLockMechanismState")]
		CurrentLockMechanismState,

		/// <summary>A <see cref="HomeKit.HMCharacteristicValueLockMechanismState" /> that represents the desired lock mechanism state.</summary>
		[Field ("HMCharacteristicTypeTargetLockMechanismState")]
		TargetLockMechanismState,

		/// <summary>A <see cref="HomeKit.HMCharacteristicValueLockMechanism" /> value that specifies the last known action taken on the lock.</summary>
		[Field ("HMCharacteristicTypeLockMechanismLastKnownAction")]
		LockMechanismLastKnownAction,

		/// <summary>TLV8 data, in an NSData object, that specifies a control point for lock management.</summary>
		[Field ("HMCharacteristicTypeLockManagementControlPoint")]
		LockManagementControlPoint,

		/// <summary>An unsigned 32-bit integer that describes the time in seconds after which an autolockable device will lock.</summary>
		[Field ("HMCharacteristicTypeLockManagementAutoSecureTimeout")]
		LockManagementAutoSecureTimeout,

		/// <summary>A measure of air quality. </summary>
		[Field ("HMCharacteristicTypeAirParticulateDensity")]
		AirParticulateDensity,

		/// <summary>The size of the particles measured for air quality purposes. The value is an element in the <see cref="HomeKit.HMCharacteristicValueAirParticulate" /> enum.</summary>
		[Field ("HMCharacteristicTypeAirParticulateSize")]
		AirParticulateSize,

		/// <summary>Measure of air quality. The value is an element in the <see cref="HomeKit.HMCharacteristicValueAirQuality" /> enum.</summary>
		[Field ("HMCharacteristicTypeAirQuality")]
		AirQuality,

		/// <summary>A power level. The result is a <see langword="byte" /> representing the percentage of charge in the range [0..100]</summary>
		[Field ("HMCharacteristicTypeBatteryLevel")]
		BatteryLevel,

		/// <summary>Indicates the presence of CO2. The result is a <see langword="byte" /> where 0 indicates normal CO2 levels.</summary>
		[Field ("HMCharacteristicTypeCarbonDioxideDetected")]
		CarbonDioxideDetected,

		/// <summary>The measured level of CO2. The result is a <see langword="float" /> indicating CO2 parts-per-million.</summary>
		[Field ("HMCharacteristicTypeCarbonDioxideLevel")]
		CarbonDioxideLevel,

		/// <summary>The highest recorded CO2 level. The resultis a <see langword="float" /> indicating CO2 parts-per-million.</summary>
		[Field ("HMCharacteristicTypeCarbonDioxidePeakLevel")]
		CarbonDioxidePeakLevel,

		/// <summary>Indicates the presence of CO. The result is a <see langword="byte" /> where 0 indicates normal CO levels.</summary>
		[Field ("HMCharacteristicTypeCarbonMonoxideDetected")]
		CarbonMonoxideDetected,

		/// <summary>The measured level of CO. The result is a <see langword="float" /> indicating CO parts-per-million.</summary>
		[Field ("HMCharacteristicTypeCarbonMonoxideLevel")]
		CarbonMonoxideLevel,

		/// <summary>The highest measured level of CO. The result is a <see langword="float" /> indicating CO parts-per-million.</summary>
		[Field ("HMCharacteristicTypeCarbonMonoxidePeakLevel")]
		CarbonMonoxidePeakLevel,

		/// <summary>A value in <see cref="HomeKit.HMCharacteristicValueChargingState" />.</summary>
		[Field ("HMCharacteristicTypeChargingState")]
		ChargingState,

		/// <summary>A value in <see cref="HomeKit.HMCharacteristicValueContactState" />.</summary>
		[Field ("HMCharacteristicTypeContactState")]
		ContactState,

		/// <summary>The security system state. Will be a value in <see cref="HomeKit.HMCharacteristicValueCurrentSecuritySystemState" />.</summary>
		[Field ("HMCharacteristicTypeCurrentSecuritySystemState")]
		CurrentSecuritySystemState,

		/// <summary>A float measuring the tilt from horizontal in degrees.</summary>
		[Field ("HMCharacteristicTypeCurrentHorizontalTilt")]
		CurrentHorizontalTilt,

		/// <summary>The luminance, in lux.</summary>
		[Field ("HMCharacteristicTypeCurrentLightLevel")]
		CurrentLightLevel,

		/// <summary>A <see langword="byte" /> between 0 and 100, representing the percent a door or window is open.</summary>
		[Field ("HMCharacteristicTypeCurrentPosition")]
		CurrentPosition,

		/// <summary>The current tilt, in degrees.</summary>
		[Field ("HMCharacteristicTypeCurrentVerticalTilt")]
		CurrentVerticalTilt,

		/// <summary>Developers should not use this deprecated field. Developers should use 'HMAccessory.FirmwareVersion' instead.</summary>
		[Deprecated (PlatformName.TvOS, 11, 0, message: "Use 'HMAccessory.FirmwareVersion' instead.")]
		[Deprecated (PlatformName.iOS, 11, 0, message: "Use 'HMAccessory.FirmwareVersion' instead.")]
		[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'HMAccessory.FirmwareVersion' instead.")]
		[Field ("HMCharacteristicTypeFirmwareVersion")]
		FirmwareVersion,

		/// <summary>The accessory's hardware version string.</summary>
		[Field ("HMCharacteristicTypeHardwareVersion")]
		HardwareVersion,

		/// <summary>A Boolean value that tells the accessory to hold its current position.</summary>
		[Field ("HMCharacteristicTypeHoldPosition")]
		HoldPosition,

		/// <summary>The type of button press, represented by <see cref="HMCharacteristicValueInputEvent" />.</summary>
		[Field ("HMCharacteristicTypeInputEvent")]
		InputEvent,

		/// <summary>A <see langword="byte" /> whose value will be either 0 (no leak detected) or 1 (leak detected).</summary>
		[Field ("HMCharacteristicTypeLeakDetected")]
		LeakDetected,

		/// <summary>A <see langword="byte" /> whose value will either be 0 (no occupancy detected) or 1 (occupancy detected).</summary>
		[Field ("HMCharacteristicTypeOccupancyDetected")]
		OccupancyDetected,

		/// <summary>The programmable switch's output state for display purposes.</summary>
		[Field ("HMCharacteristicTypeOutputState")]
		OutputState,

		/// <summary>The result will be an element in the <see cref="HomeKit.HMCharacteristicValuePositionState" /> enum.</summary>
		[Field ("HMCharacteristicTypePositionState")]
		PositionState,

		/// <summary>A <see langword="byte" /> that will either be 0 (no smoke detected) or 1 (smoke detected).</summary>
		[Field ("HMCharacteristicTypeSmokeDetected")]
		SmokeDetected,

		/// <summary>Returns the accessory's software version in a <see langword="string" />.</summary>
		[Field ("HMCharacteristicTypeSoftwareVersion")]
		SoftwareVersion,

		/// <summary>A Boolean indicating whether a service is active.</summary>
		[Field ("HMCharacteristicTypeStatusActive")]
		StatusActive,

		/// <summary>A <see langword="byte" /> whose value will either be 0 (no fault) or 1 (the system is in a fault state).</summary>
		[Field ("HMCharacteristicTypeStatusFault")]
		StatusFault,

		/// <summary>A <see langword="byte" /> whose value will either be 0 (not jammed) or 1 (jammed).</summary>
		[Field ("HMCharacteristicTypeStatusJammed")]
		StatusJammed,

		/// <summary>A <see langword="byte" /> whose value will either be 0 (battery level is not low) or 1 (battery is low).</summary>
		[Field ("HMCharacteristicTypeStatusLowBattery")]
		StatusLowBattery,

		/// <summary>A <see langword="byte" /> whose value will either be 0 (no tampering detected) or 1 (tampering detected).</summary>
		[Field ("HMCharacteristicTypeStatusTampered")]
		StatusTampered,

		/// <summary>The requested security mode, represented by <see cref="HMCharacteristicValueTargetSecuritySystemState" />.</summary>
		[Field ("HMCharacteristicTypeTargetSecuritySystemState")]
		TargetSecuritySystemState,

		/// <summary>The desired horizontal tilt, in arc degrees.</summary>
		[Field ("HMCharacteristicTypeTargetHorizontalTilt")]
		TargetHorizontalTilt,

		/// <summary>The requested position, expressed as a percentage of the accessory's range of motion.</summary>
		[Field ("HMCharacteristicTypeTargetPosition")]
		TargetPosition,

		/// <summary>The desired vertical tilt, in arc degrees.</summary>
		[Field ("HMCharacteristicTypeTargetVerticalTilt")]
		TargetVerticalTilt,

		/// <summary>The camera's streaming status as TLV8-encoded data.</summary>
		[Field ("HMCharacteristicTypeStreamingStatus")]
		StreamingStatus,

		/// <summary>The camera stream's endpoint setup data, encoded as TLV8.</summary>
		[Field ("HMCharacteristicTypeSetupStreamEndpoint")]
		SetupStreamEndpoint,

		/// <summary>The camera's supported video streaming configurations as TLV8-encoded data.</summary>
		[Field ("HMCharacteristicTypeSupportedVideoStreamConfiguration")]
		SupportedVideoStreamConfiguration,

		/// <summary>The camera's supported audio streaming configurations as TLV8-encoded data.</summary>
		[Field ("HMCharacteristicTypeSupportedAudioStreamConfiguration")]
		SupportedAudioStreamConfiguration,

		/// <summary>The camera's supported RTP configurations as TLV8-encoded data.</summary>
		[Field ("HMCharacteristicTypeSupportedRTPConfiguration")]
		SupportedRtpConfiguration,

		/// <summary>The selected camera streaming configuration as TLV8-encoded data.</summary>
		[Field ("HMCharacteristicTypeSelectedStreamConfiguration")]
		SelectedStreamConfiguration,

		/// <summary>The audio volume as a percentage.</summary>
		[Field ("HMCharacteristicTypeVolume")]
		Volume,

		/// <summary>A Boolean value that indicates whether audio is muted.</summary>
		[Field ("HMCharacteristicTypeMute")]
		Mute,

		/// <summary>A Boolean value that indicates whether night vision is enabled.</summary>
		[Field ("HMCharacteristicTypeNightVision")]
		NightVision,

		/// <summary>The camera's optical zoom factor.</summary>
		[Field ("HMCharacteristicTypeOpticalZoom")]
		OpticalZoom,

		/// <summary>The camera's digital zoom factor.</summary>
		[Field ("HMCharacteristicTypeDigitalZoom")]
		DigitalZoom,

		/// <summary>The camera image's rotation angle: 0, 90, 180, or 270 degrees.</summary>
		[Field ("HMCharacteristicTypeImageRotation")]
		ImageRotation,

		/// <summary>A Boolean value that indicates whether the camera image is mirrored.</summary>
		[Field ("HMCharacteristicTypeImageMirroring")]
		ImageMirroring,

		/// <summary>A Boolean that tells whether a service is active.</summary>
		[Field ("HMCharacteristicTypeActive")]
		Active,

		/// <summary>The air purifier's current operating state, represented by <see cref="HMCharacteristicValueCurrentAirPurifierState" />.</summary>
		[Field ("HMCharacteristicTypeCurrentAirPurifierState")]
		CurrentAirPurifierState,

		/// <summary>The requested air purifier mode, represented by <see cref="HMCharacteristicValueTargetAirPurifierState" />.</summary>
		[Field ("HMCharacteristicTypeTargetAirPurifierState")]
		TargetAirPurifierState,

		/// <summary>The fan's current operating state, represented by <see cref="HMCharacteristicValueCurrentFanState" />.</summary>
		[Field ("HMCharacteristicTypeCurrentFanState")]
		CurrentFanState,

		/// <summary>The heater or cooler's current operating state, represented by <see cref="HMCharacteristicValueCurrentHeaterCoolerState" />.</summary>
		[Field ("HMCharacteristicTypeCurrentHeaterCoolerState")]
		CurrentHeaterCoolerState,

		/// <summary>The humidifier or dehumidifier's current operating state, represented by <see cref="HMCharacteristicValueCurrentHumidifierDehumidifierState" />.</summary>
		[Field ("HMCharacteristicTypeCurrentHumidifierDehumidifierState")]
		CurrentHumidifierDehumidifierState,

		/// <summary>The slats' current motion state, represented by <see cref="HMCharacteristicValueCurrentSlatState" />.</summary>
		[Field ("HMCharacteristicTypeCurrentSlatState")]
		CurrentSlatState,

		/// <summary>The water level as a percentage.</summary>
		[Field ("HMCharacteristicTypeWaterLevel")]
		WaterLevel,

		/// <summary>Whether the filter needs replacing, represented by <see cref="HMCharacteristicValueFilterChange" />.</summary>
		[Field ("HMCharacteristicTypeFilterChangeIndication")]
		FilterChangeIndication,

		/// <summary>The percentage of filter life remaining.</summary>
		[Field ("HMCharacteristicTypeFilterLifeLevel")]
		FilterLifeLevel,

		/// <summary>A write-only characteristic that resets the filter change indication when set to <see langword="true" />.</summary>
		[Field ("HMCharacteristicTypeFilterResetChangeIndication")]
		FilterResetChangeIndication,

		/// <summary>Whether the accessory's physical controls are locked, represented by <see cref="HMCharacteristicValueLockPhysicalControlsState" />.</summary>
		[Field ("HMCharacteristicTypeLockPhysicalControls")]
		LockPhysicalControls,

		/// <summary>Whether automatic swinging is enabled, represented by <see cref="HMCharacteristicValueSwingMode" />.</summary>
		[Field ("HMCharacteristicTypeSwingMode")]
		SwingMode,

		/// <summary>The requested heating or cooling mode, represented by <see cref="HMCharacteristicValueTargetHeaterCoolerState" />.</summary>
		[Field ("HMCharacteristicTypeTargetHeaterCoolerState")]
		TargetHeaterCoolerState,

		/// <summary>The requested humidity control mode, represented by <see cref="HMCharacteristicValueTargetHumidifierDehumidifierState" />.</summary>
		[Field ("HMCharacteristicTypeTargetHumidifierDehumidifierState")]
		TargetHumidifierDehumidifierState,

		/// <summary>The requested fan mode, represented by <see cref="HMCharacteristicValueTargetFanState" />.</summary>
		[Field ("HMCharacteristicTypeTargetFanState")]
		TargetFanState,

		/// <summary>The orientation of the slats, represented by <see cref="HMCharacteristicValueSlatType" />.</summary>
		[Field ("HMCharacteristicTypeSlatType")]
		SlatType,

		/// <summary>The current tilt, in degrees.</summary>
		[Field ("HMCharacteristicTypeCurrentTilt")]
		CurrentTilt,

		/// <summary>The requested tilt angle in degrees.</summary>
		[Field ("HMCharacteristicTypeTargetTilt")]
		TargetTilt,

		/// <summary>The concentration of ozone in the air, in micrograms per cubic meter.</summary>
		[Field ("HMCharacteristicTypeOzoneDensity")]
		OzoneDensity,

		/// <summary>The concentration of nitrogen dioxide in the air, in micrograms per cubic meter.</summary>
		[Field ("HMCharacteristicTypeNitrogenDioxideDensity")]
		NitrogenDioxideDensity,

		/// <summary>The concentration of sulfur dioxide in the air, in micrograms per cubic meter.</summary>
		[Field ("HMCharacteristicTypeSulphurDioxideDensity")]
		SulphurDioxideDensity,

		/// <summary>The concentration of airborne particles up to 2.5 micrometers in diameter, in micrograms per cubic meter.</summary>
		[Field ("HMCharacteristicTypePM2_5Density")]
		PM2_5Density,

		/// <summary>The concentration of airborne particles up to 10 micrometers in diameter, in micrograms per cubic meter.</summary>
		[Field ("HMCharacteristicTypePM10Density")]
		PM10Density,

		/// <summary>The concentration of volatile organic compounds in the air, in micrograms per cubic meter.</summary>
		[Field ("HMCharacteristicTypeVolatileOrganicCompoundDensity")]
		VolatileOrganicCompoundDensity,

		/// <summary>The threshold relative humidity at which the dehumidifier starts.</summary>
		[Field ("HMCharacteristicTypeDehumidifierThreshold")]
		DehumidifierThreshold,

		/// <summary>The relative humidity threshold when the humidifier starts.</summary>
		[Field ("HMCharacteristicTypeHumidifierThreshold")]
		HumidifierThreshold,

		/// <summary>The type of security alarm, represented by <see cref="HMCharacteristicValueSecuritySystemAlarmType" />.</summary>
		[Field ("HMCharacteristicTypeSecuritySystemAlarmType")]
		SecuritySystemAlarmType,

		/// <summary>The label style used for services of the same type on an accessory, represented by <see cref="HMCharacteristicValueLabelNamespace" />.</summary>
		[Field ("HMCharacteristicTypeLabelNamespace")]
		LabelNamespace,

		/// <summary>The one-based index used to label a service when an accessory has multiple services of the same type.</summary>
		[Field ("HMCharacteristicTypeLabelIndex")]
		LabelIndex,

		/// <summary>The color temperature of a light.</summary>
		[Field ("HMCharacteristicTypeColorTemperature")]
		ColorTemperature,

		/// <summary>Whether a schedule is set or manually overridden, represented by <see cref="HMCharacteristicValueProgramMode" />.</summary>
		[Field ("HMCharacteristicTypeProgramMode")]
		ProgramMode,

		/// <summary>Whether the accessory or service is currently in use, represented by <see cref="HMCharacteristicValueUsageState" />.</summary>
		[Field ("HMCharacteristicTypeInUse")]
		InUse,

		/// <summary>The requested running time in seconds.</summary>
		[Field ("HMCharacteristicTypeSetDuration")]
		SetDuration,

		/// <summary>The remaining running time in seconds.</summary>
		[Field ("HMCharacteristicTypeRemainingDuration")]
		RemainingDuration,

		/// <summary>The valve's purpose, represented by <see cref="HMCharacteristicValueValveType" />.</summary>
		[Field ("HMCharacteristicTypeValveType")]
		ValveType,

		/// <summary>Whether the service is configured, represented by <see cref="HMCharacteristicValueConfigurationState" />.</summary>
		[Field ("HMCharacteristicTypeIsConfigured")]
		IsConfigured,

		/// <summary>The kind of television input source, represented by <see cref="HMCharacteristicValueInputSourceType" />.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMCharacteristicTypeInputSourceType")]
		InputSourceType,

		/// <summary>The kind of device associated with a television input, represented by <see cref="HMCharacteristicValueInputDeviceType" />.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMCharacteristicTypeInputDeviceType")]
		InputDeviceType,

		/// <summary>Whether closed captions are enabled, represented by <see cref="HMCharacteristicValueClosedCaptions" />.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMCharacteristicTypeClosedCaptions")]
		ClosedCaptions,

		/// <summary>Whether to show the television's power mode selection, represented by <see cref="HMCharacteristicValuePowerModeSelection" />.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMCharacteristicTypePowerModeSelection")]
		PowerModeSelection,

		/// <summary>The television's current playback state, represented by <see cref="HMCharacteristicValueCurrentMediaState" />.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMCharacteristicTypeCurrentMediaState")]
		CurrentMediaState,

		/// <summary>A television remote-control command, represented by <see cref="HMCharacteristicValueRemoteKey" />.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMCharacteristicTypeRemoteKey")]
		RemoteKey,

		/// <summary>The television's picture preset, represented by <see cref="HMCharacteristicValuePictureMode" />.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMCharacteristicTypePictureMode")]
		PictureMode,

		/// <summary>The name configured for the service, such as a television input name.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMCharacteristicTypeConfiguredName")]
		ConfiguredName,

		/// <summary>The unsigned 32-bit identifier assigned to an input source.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMCharacteristicTypeIdentifier")]
		Identifier,

		/// <summary>The unsigned 32-bit identifier of the currently selected input source.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMCharacteristicTypeActiveIdentifier")]
		ActiveIdentifier,

		/// <summary>Whether to show or hide a television input source, represented by <see cref="HMCharacteristicValueTargetVisibilityState" />.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMCharacteristicTypeTargetVisibilityState")]
		TargetVisibilityState,

		/// <summary>The current visibility of a television input source, represented by <see cref="HMCharacteristicValueCurrentVisibilityState" />.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMCharacteristicTypeCurrentVisibilityState")]
		CurrentVisibilityState,

		/// <summary>Whether the router has deployed its HomeKit configuration, represented by <see cref="HMCharacteristicValueRouterStatus" />.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMCharacteristicTypeRouterStatus")]
		RouterStatus,

		/// <summary>The status of the router's wide-area network connections as TLV8-encoded data.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMCharacteristicTypeWANStatusList")]
		WanStatusList,

		/// <summary>The connection state of a Wi-Fi satellite, represented by <see cref="HMCharacteristicValueWiFiSatelliteStatus" />.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMCharacteristicTypeWiFiSatelliteStatus")]
		WiFiSatelliteStatus,

		/// <summary>The kind of volume control the accessory supports, represented by <see cref="HMCharacteristicValueVolumeControlType" />.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMCharacteristicTypeVolumeControlType")]
		VolumeControlType,

		/// <summary>A request to raise or lower the volume, represented by <see cref="HMCharacteristicValueVolumeSelector" />.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMCharacteristicTypeVolumeSelector")]
		VolumeSelector,

		/// <summary>The requested playback state, represented by <see cref="HMCharacteristicValueTargetMediaState" />.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMCharacteristicTypeTargetMediaState")]
		TargetMediaState,
	}

	// conveniance enum (ObjC uses NSString)
	/// <summary>Enumerates units of measure that might be associated with a <see cref="HomeKit.HMCharacteristic" />.</summary>
	public enum HMCharacteristicMetadataUnits {
		/// <summary>Indicates no unit, or a dimensionless unit.</summary>
		None,
		/// <summary>Indicates a unit that measures temperature in degrees Celsius.</summary>
		Celsius,
		/// <summary>Indicates a unit that measures temperature in degrees Fahrenheit.</summary>
		Fahrenheit,
		/// <summary>Indicates a unit that measures percentage.</summary>
		Percentage,
		/// <summary>Indicates a unit that measures degrees of arc.</summary>
		ArcDegree,
		/// <summary>The SI unit of time.</summary>
		Seconds,
		/// <summary>The SI unit of luminance.</summary>
		Lux,
		/// <summary>A unit often used for measuring concentrations in liquids or gas.</summary>
		PartsPerMillion,
		/// <summary>A unit often used for measuring air quality.</summary>
		MicrogramsPerCubicMeter,
	}

	// conveniance enum (ObjC uses NSString)
	/// <summary>Enumerates known types of <see cref="HomeKit.HMService" />.</summary>
	[Flags]
#if XAMCORE_5_0
	public enum HMServiceType : ulong {
#else
	public enum HMServiceType {
#endif
		/// <summary>Indicates the absence of a service.</summary>
		None,

		/// <summary>The service represents a light bulb.</summary>
		[Field ("HMServiceTypeLightbulb")]
#if XAMCORE_5_0
		LightBulb = 1UL << 0,
#else
		LightBulb,
#endif

		/// <summary>The service represents a switch.</summary>
		[Field ("HMServiceTypeSwitch")]
#if XAMCORE_5_0
		Switch = 1UL << 1,
#else
		Switch,
#endif

		/// <summary>The service represents a thermostat.</summary>
		[Field ("HMServiceTypeThermostat")]
#if XAMCORE_5_0
		Thermostat = 1UL << 2,
#else
		Thermostat,
#endif

		/// <summary>The service represents a garage door opener.</summary>
		[Field ("HMServiceTypeGarageDoorOpener")]
#if XAMCORE_5_0
		GarageDoorOpener = 1UL << 3,
#else
		GarageDoorOpener,
#endif

		/// <summary>Indicates accessory information.</summary>
		[Field ("HMServiceTypeAccessoryInformation")]
#if XAMCORE_5_0
		AccessoryInformation = 1UL << 4,
#else
		AccessoryInformation,
#endif

		/// <summary>The service represents a fan.</summary>
		[Field ("HMServiceTypeFan")]
#if XAMCORE_5_0
		Fan = 1UL << 5,
#else
		Fan,
#endif

		/// <summary>The service represents an outlet.</summary>
		[Field ("HMServiceTypeOutlet")]
#if XAMCORE_5_0
		Outlet = 1UL << 6,
#else
		Outlet,
#endif

		/// <summary>The service represents a lock mechanism.</summary>
		[Field ("HMServiceTypeLockMechanism")]
#if XAMCORE_5_0
		LockMechanism = 1UL << 7,
#else
		LockMechanism,
#endif

		/// <summary>The service manages locks.</summary>
		[Field ("HMServiceTypeLockManagement")]
#if XAMCORE_5_0
		LockManagement = 1UL << 8,
#else
		LockManagement,
#endif

		/// <summary>A sensor that monitors air quality.</summary>
		[Field ("HMServiceTypeAirQualitySensor")]
#if XAMCORE_5_0
		AirQualitySensor = 1UL << 9,
#else
		AirQualitySensor,
#endif

		/// <summary>An energy storage device.</summary>
		[Field ("HMServiceTypeBattery")]
#if XAMCORE_5_0
		Battery = 1UL << 10,
#else
		Battery,
#endif

		/// <summary>A sensor that detects CO2.</summary>
		[Field ("HMServiceTypeCarbonDioxideSensor")]
#if XAMCORE_5_0
		CarbonDioxideSensor = 1UL << 11,
#else
		CarbonDioxideSensor,
#endif

		/// <summary>A sensor that detects CO.</summary>
		[Field ("HMServiceTypeCarbonMonoxideSensor")]
#if XAMCORE_5_0
		CarbonMonoxideSensor = 1UL << 12,
#else
		CarbonMonoxideSensor,
#endif

		/// <summary>A sensor that detects physical contact.</summary>
		[Field ("HMServiceTypeContactSensor")]
#if XAMCORE_5_0
		ContactSensor = 1UL << 13,
#else
		ContactSensor,
#endif

		/// <summary>A door.</summary>
		[Field ("HMServiceTypeDoor")]
#if XAMCORE_5_0
		Door = 1UL << 14,
#else
		Door,
#endif

		/// <summary>A sensor that monitors the water content of the air.</summary>
		[Field ("HMServiceTypeHumiditySensor")]
#if XAMCORE_5_0
		HumiditySensor = 1UL << 15,
#else
		HumiditySensor,
#endif

		/// <summary>A sensor for detecting seepage.</summary>
		[Field ("HMServiceTypeLeakSensor")]
#if XAMCORE_5_0
		LeakSensor = 1UL << 16,
#else
		LeakSensor,
#endif

		/// <summary>A sensor that monitors luminance.</summary>
		[Field ("HMServiceTypeLightSensor")]
#if XAMCORE_5_0
		LightSensor = 1UL << 17,
#else
		LightSensor,
#endif

		/// <summary>A device that senses movement.</summary>
		[Field ("HMServiceTypeMotionSensor")]
#if XAMCORE_5_0
		MotionSensor = 1UL << 18,
#else
		MotionSensor,
#endif

		/// <summary>A device that detects occupancy using an unspecified technology.</summary>
		[Field ("HMServiceTypeOccupancySensor")]
#if XAMCORE_5_0
		OccupancySensor = 1UL << 19,
#else
		OccupancySensor,
#endif

		/// <summary>A system that can be armed and will trigger alerts.</summary>
		[Field ("HMServiceTypeSecuritySystem")]
#if XAMCORE_5_0
		SecuritySystem = 1UL << 20,
#else
		SecuritySystem,
#endif

		/// <summary>A switch that maintains internal state and rules.</summary>
		[Field ("HMServiceTypeStatefulProgrammableSwitch")]
#if XAMCORE_5_0
		StatefulProgrammableSwitch = 1UL << 21,
#else
		StatefulProgrammableSwitch,
#endif

		/// <summary>A switch that does not maintain internal state.</summary>
		[Field ("HMServiceTypeStatelessProgrammableSwitch")]
#if XAMCORE_5_0
		StatelessProgrammableSwitch = 1UL << 22,
#else
		StatelessProgrammableSwitch,
#endif

		/// <summary>A detector used to monitor smoke or fire.</summary>
		[Field ("HMServiceTypeSmokeSensor")]
#if XAMCORE_5_0
		SmokeSensor = 1UL << 23,
#else
		SmokeSensor,
#endif

		/// <summary>A thermometer.</summary>
		[Field ("HMServiceTypeTemperatureSensor")]
#if XAMCORE_5_0
		TemperatureSensor = 1UL << 24,
#else
		TemperatureSensor,
#endif

		/// <summary>A pane of glass.</summary>
		[Field ("HMServiceTypeWindow")]
#if XAMCORE_5_0
		Window = 1UL << 25,
#else
		Window,
#endif

		/// <summary>Drapes or shades.</summary>
		[Field ("HMServiceTypeWindowCovering")]
#if XAMCORE_5_0
		WindowCovering = 1UL << 26,
#else
		WindowCovering,
#endif

		/// <summary>A camera management interface.</summary>
		[Field ("HMServiceTypeCameraRTPStreamManagement")]
#if XAMCORE_5_0
		CameraRtpStreamManagement = 1UL << 27,
#else
		CameraRtpStreamManagement,
#endif

		/// <summary>A video camera.</summary>
		[Field ("HMServiceTypeCameraControl")]
#if XAMCORE_5_0
		CameraControl = 1UL << 28,
#else
		CameraControl,
#endif

		/// <summary>An audio sensor.</summary>
		[Field ("HMServiceTypeMicrophone")]
#if XAMCORE_5_0
		Microphone = 1UL << 29,
#else
		Microphone,
#endif

		/// <summary>A speaker.</summary>
		[Field ("HMServiceTypeSpeaker")]
#if XAMCORE_5_0
		Speaker = 1UL << 30,
#else
		Speaker,
#endif

		/// <summary>A doorbell.</summary>
		[Field ("HMServiceTypeDoorbell")]
#if XAMCORE_5_0
		Doorbell = 1UL << 31,
#else
		Doorbell,
#endif

		/// <summary>Controls an air purifier and reports its operating state.</summary>
		[Field ("HMServiceTypeAirPurifier")]
#if XAMCORE_5_0
		AirPurifier = 1UL << 32,
#else
		AirPurifier,
#endif

		/// <summary>Controls a fan that circulates or exhausts air.</summary>
		[Field ("HMServiceTypeVentilationFan")]
#if XAMCORE_5_0
		VentilationFan = 1UL << 33,
#else
		VentilationFan,
#endif

		/// <summary>Reports filter life and whether the filter needs replacing.</summary>
		[Field ("HMServiceTypeFilterMaintenance")]
#if XAMCORE_5_0
		FilterMaintenance = 1UL << 34,
#else
		FilterMaintenance,
#endif

		/// <summary>Controls heating and cooling and reports the current operating state.</summary>
		[Field ("HMServiceTypeHeaterCooler")]
#if XAMCORE_5_0
		HeaterCooler = 1UL << 35,
#else
		HeaterCooler,
#endif

		/// <summary>Controls humidification and dehumidification and reports the current operating state.</summary>
		[Field ("HMServiceTypeHumidifierDehumidifier")]
#if XAMCORE_5_0
		HumidifierDehumidifier = 1UL << 36,
#else
		HumidifierDehumidifier,
#endif

		/// <summary>Controls adjustable slats and reports their state.</summary>
		[Field ("HMServiceTypeSlats")]
#if XAMCORE_5_0
		Slats = 1UL << 37,
#else
		Slats,
#endif

		/// <summary>Defines how to label multiple services of the same type on one accessory.</summary>
		[Field ("HMServiceTypeLabel")]
#if XAMCORE_5_0
		Label = 1UL << 38,
#else
		Label,
#endif

		/// <summary>Controls watering and reports the irrigation system's status.</summary>
		[Field ("HMServiceTypeIrrigationSystem")]
#if XAMCORE_5_0
		IrrigationSystem = 1UL << 39,
#else
		IrrigationSystem,
#endif

		/// <summary>Controls a valve and reports whether it is in use.</summary>
		[Field ("HMServiceTypeValve")]
#if XAMCORE_5_0
		Valve = 1UL << 40,
#else
		Valve,
#endif

		/// <summary>Controls water delivery from a faucet.</summary>
		[Field ("HMServiceTypeFaucet")]
#if XAMCORE_5_0
		Faucet = 1UL << 41,
#else
		Faucet,
#endif

		/// <summary>Controls a television's playback, picture settings, and input selection.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMServiceTypeTelevision")]
#if XAMCORE_5_0
		Television = 1UL << 42,
#else
		Television,
#endif

		/// <summary>Describes a selectable television input and its visibility.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMServiceTypeInputSource")]
#if XAMCORE_5_0
		InputSource = 1UL << 43,
#else
		InputSource,
#endif

		/// <summary>Represents a Wi-Fi router and reports its HomeKit configuration status.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMServiceTypeWiFiRouter")]
#if XAMCORE_5_0
		WiFiRouter = 1UL << 44,
#else
		WiFiRouter,
#endif

		/// <summary>Represents a Wi-Fi satellite and reports its connection status.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMServiceTypeWiFiSatellite")]
#if XAMCORE_5_0
		WiFiSatellite = 1UL << 45,
#else
		WiFiSatellite,
#endif
	}

	// conveniance enum (ObjC uses NSString)
	/// <summary>Enumerates the data types that can represent characteristics.</summary>
	public enum HMCharacteristicMetadataFormat {
		/// <summary>The data format is either unspecified or unknown.</summary>
		None,
		/// <summary>The data are represented by Boolean values.</summary>
		Bool,
		/// <summary>The data are represented by int values.</summary>
		Int,
		/// <summary>The data are represented by float values.</summary>
		Float,
		/// <summary>The data are represented by string values.</summary>
		String,
		/// <summary>The data are represented by arrays.</summary>
		Array,
		/// <summary>The data are represented by dictionary values.</summary>
		Dictionary,
		/// <summary>The data are represented by UInt8 values.</summary>
		UInt8,
		/// <summary>The data are represented by UInt16 values.</summary>
		UInt16,
		/// <summary>The data are represented by UInt32 values.</summary>
		UInt32,
		/// <summary>The data are represented by UInt64 values.</summary>
		UInt64,
		/// <summary>The data are represented by binary blobs.</summary>
		Data,
		/// <summary>The data are represented by Tlv8 values, which are packed 8-bit type and length values, followed by the number of bytes that are specified in the packed length field.</summary>
		Tlv8,
	}

	/// <summary>Enumerates the states that a door can be in.</summary>
	[Native]
	public enum HMCharacteristicValueDoorState : long {
		/// <summary>The door is open.</summary>
		Open = 0,
		/// <summary>The door is closed.</summary>
		Closed,
		/// <summary>The door is moving from closed to open.</summary>
		Opening,
		/// <summary>The door is moving from opened to closed.</summary>
		Closing,
		/// <summary>The door is stopped somewhere between opened and closed.</summary>
		Stopped,
	}

	/// <summary>Enumerates the states that an indoor climate control unit can be in.</summary>
	[Native]
	public enum HMCharacteristicValueHeatingCooling : long {
		/// <summary>The unit is off.</summary>
		Off = 0,
		/// <summary>The unit will heat.</summary>
		Heat,
		/// <summary>The unit will cool.</summary>
		Cool,
		/// <summary>The unit will heat or cool as necessary.</summary>
		Auto,
	}

	/// <summary>Enumerates rotation directions.</summary>
	[Native]
	public enum HMCharacteristicValueRotationDirection : long {
		/// <summary>The object is rotating in a clockwise direction within its coordinate system.</summary>
		Clockwise = 0,
		/// <summary>The object is rotating in a counterclockwise direction within its coordinate system.</summary>
		CounterClockwise,
	}

	/// <summary>Enumerates two common temperature measurement systems.</summary>
	[Native]
	public enum HMCharacteristicValueTemperatureUnit : long {
		/// <summary>Celsius.</summary>
		Celsius = 0,
		/// <summary>Fahrenheit.</summary>
		Fahrenheit,
	}

	/// <summary>Enumerates the states that a lock can be in.</summary>
	[Native]
	public enum HMCharacteristicValueLockMechanismState : long {
		/// <summary>The lock is unlocked.</summary>
		Unsecured = 0,
		/// <summary>The lock is locked.</summary>
		Secured,
		/// <summary>The lock is jammed.</summary>
		Jammed,
		/// <summary>The lock's state is unknown.</summary>
		Unknown,
	}

	/// <summary>Enumerates values that describe the last known action that was taken on a lock.</summary>
	[Native ("HMCharacteristicValueLockMechanismLastKnownAction")]
	// in iOS 8.3 this was renamed HMCharacteristicValueLockMechanismLastKnownAction but that would be a breaking change for us
	public enum HMCharacteristicValueLockMechanism : long {
		/// <summary>According to the most recent recorded activity, the lock was locked by physical manipulation from the inside.</summary>
		LastKnownActionSecuredUsingPhysicalMovementInterior = 0,
		/// <summary>According to the most recent recorded activity, the lock was unlocked by physical manipulation from the inside.</summary>
		LastKnownActionUnsecuredUsingPhysicalMovementInterior,
		/// <summary>According to the most recent recorded activity, the lock was locked by physical manipulation from the outside.</summary>
		LastKnownActionSecuredUsingPhysicalMovementExterior,
		/// <summary>According to the most recent recorded activity, the lock was unlocked by physical manipulation from the outside.</summary>
		LastKnownActionUnsecuredUsingPhysicalMovementExterior,
		/// <summary>According to the most recent recorded activity, the lock was locked with a keypad.</summary>
		LastKnownActionSecuredWithKeypad,
		/// <summary>According to the most recent recorded activity, the lock was unlocked with a keypad.</summary>
		LastKnownActionUnsecuredWithKeypad,
		/// <summary>According to the most recent recorded activity, the lock was locked remotely.</summary>
		LastKnownActionSecuredRemotely,
		/// <summary>According to the most recent recorded activity, the lock was unlocked remotely.</summary>
		LastKnownActionUnsecuredRemotely,
		/// <summary>According to the most recent recorded activity, the lock was locked when a timeout expired.</summary>
		LastKnownActionSecuredWithAutomaticSecureTimeout,
		/// <summary>The lock was physically locked.</summary>
		LastKnownActionSecuredUsingPhysicalMovement,
		/// <summary>The lock was physically unlocked.</summary>
		LastKnownActionUnsecuredUsingPhysicalMovement,
	}

	/// <summary>Enumerates the particulate sizes supported by HomeKit.</summary>
	[Native ("HMCharacteristicValueAirParticulateSize")]
	public enum HMCharacteristicValueAirParticulate : long {
		/// <summary>Particles of size 2.5 micrometers (2.5 μm).</summary>
		Size2_5 = 0,
		/// <summary>Particles of size 10 micrometers (10 μm).</summary>
		Size10,
	}

	/// <summary>Enumerates the states of a security system.</summary>
	[Native]
	public enum HMCharacteristicValueCurrentSecuritySystemState : long {
		/// <summary>The system is alarmed appropriately for a user who is home and active.</summary>
		StayArm = 0,
		/// <summary>The system is armed and no one is home.</summary>
		AwayArm,
		/// <summary>The system is armed appropriately for when a user is asleep at home.</summary>
		NightArm,
		/// <summary>The system is disarmed.</summary>
		Disarmed,
		/// <summary>The system has been triggered.</summary>
		Triggered,
	}

	/// <summary>Enumerates the states of an object that opens and closes.</summary>
	[Native]
	public enum HMCharacteristicValuePositionState : long {
		/// <summary>The mechanism is in the act of closing.</summary>
		Closing = 0,
		/// <summary>The mechanism is in the act of opening.</summary>
		Opening,
		/// <summary>The mechanism has ceased motion.</summary>
		Stopped,
	}

	/// <summary>Enumerates the status of a security system.</summary>
	[Native]
	public enum HMCharacteristicValueTargetSecuritySystemState : long {
		/// <summary>The system is alarmed in the manner appropriate to the users being home and awake.</summary>
		StayArm = 0,
		/// <summary>The system is armed appropriately for no one being home.</summary>
		AwayArm,
		/// <summary>The system is armed in the manner appropriate to the users sleeping.</summary>
		NightArm,
		/// <summary>The system is disarmed.</summary>
		Disarm,
	}

	/// <summary>Enumerates the valid battery status values.</summary>
	[Native]
	public enum HMCharacteristicValueBatteryStatus : long {
		/// <summary>The charge level is higher than <see cref="HomeKit.HMCharacteristicValueBatteryStatus.Low" />.</summary>
		Normal = 0,
		/// <summary>The charge level is low.</summary>
		Low,
	}

	/// <summary>Enumerates the state of a jammed device.</summary>
	[Native]
	public enum HMCharacteristicValueJammedStatus : long {
		/// <summary>The device is not jammed.</summary>
		None = 0,
		/// <summary>The device is jammed.</summary>
		Jammed,
	}

	/// <summary>Enumerates the states of a device that detected tampering.</summary>
	[Native]
	public enum HMCharacteristicValueTamperedStatus : long {
		/// <summary>Tampering was not detected.</summary>
		None = 0,
		/// <summary>Tampering has been detected.</summary>
		Tampered,
	}

	/// <summary>Enumerates the values of a device that detects leaks.</summary>
	[Native]
	public enum HMCharacteristicValueLeakStatus : long {
		/// <summary>A leak is not detected.</summary>
		None = 0,
		/// <summary>A leak is detected.</summary>
		Detected,
	}

	/// <summary>Enumerates the state of a smoke detector.</summary>
	[Native]
	public enum HMCharacteristicValueSmokeDetectionStatus : long {
		/// <summary>Smoke is not detected.</summary>
		None = 0,
		/// <summary>Smoke is detected.</summary>
		Detected,
	}

	/// <summary>Enumerates the state of battery charging.</summary>
	[Native]
	public enum HMCharacteristicValueChargingState : long {
		/// <summary>The battery is not charging.</summary>
		None = 0,
		/// <summary>The battery is charging.</summary>
		InProgress,
		/// <summary>The accessory's battery cannot be recharged.</summary>
		NotChargeable,
	}

	/// <summary>Enumerates whether contact is detected.</summary>
	[Native]
	public enum HMCharacteristicValueContactState : long {
		/// <summary>Contact is detected.</summary>
		Detected = 0,
		/// <summary>Contact is not detected.</summary>
		None,
	}

	/// <summary>Enumerates fault states.</summary>
	[Native]
	public enum HMCharacteristicValueStatusFault : long {
		/// <summary>There is no fault.</summary>
		NoFault = 0,
		/// <summary>A generic fault state.</summary>
		GeneralFault,
	}

	/// <summary>Enumerates detection values.</summary>
	[Native]
	public enum HMCharacteristicValueCarbonMonoxideDetectionStatus : long {
		/// <summary>Carbon monoxide was not detected.</summary>
		NotDetected = 0,
		/// <summary>Carbon monoxide was detected.</summary>
		Detected,
	}

	/// <summary>Enumerates detection values.</summary>
	[Native]
	public enum HMCharacteristicValueCarbonDioxideDetectionStatus : long {
		/// <summary>Carbon dioxide was not detected.</summary>
		NotDetected = 0,
		/// <summary>Carbon dioxide was detected.</summary>
		Detected,
	}

	/// <summary>Enumerates values for occupancy.</summary>
	[Native]
	public enum HMCharacteristicValueOccupancyStatus : long {
		/// <summary>The area is not occupied.</summary>
		NotOccupied = 0,
		/// <summary>The area is occupied.</summary>
		Occupied,
	}

	/// <summary>Enumerates the security system alarm type.</summary>
	[Native]
	public enum HMCharacteristicValueSecuritySystemAlarmType : long {
		/// <summary>Alarm conditions have been cleared.</summary>
		NoAlarm = 0,
		/// <summary>The alarm type is not known.</summary>
		Unknown,
	}

	// conveniance enum (ObjC uses NSString)
	/// <summary>Enumerates the different kinds of <see cref="HomeKit.HMActionSet" />.</summary>
	public enum HMActionSetType {
		/// <summary>The <see cref="HomeKit.HMActionSet" /> is not associated with a known kind.</summary>
		Unknown = -1,
		/// <summary>The <see cref="HomeKit.HMActionSet" /> relates to the user waking.</summary>
		WakeUp,
		/// <summary>The <see cref="HomeKit.HMActionSet" /> relates to the user indicating they are going to sleep.</summary>
		Sleep,
		/// <summary>The <see cref="HomeKit.HMActionSet" /> relates to the user leaving the home location.</summary>
		HomeDeparture,
		/// <summary>The <see cref="HomeKit.HMActionSet" /> relates to the user arriving at the home location.</summary>
		HomeArrival,
		/// <summary>The <see cref="HomeKit.HMActionSet" /> was manually created by the user.</summary>
		UserDefined,
		/// <summary>The <see cref="HomeKit.HMActionSet" /> relates to a user-defined trigger.</summary>
		TriggerOwned,
	}

	/// <summary>Enumerates the kind of accessories supported by HomeKit.</summary>
	// conveniance enum (ObjC uses NSString)
	public enum HMAccessoryCategoryType {
		/// <summary>An accessory that does not fit into any of the enumerated <see cref="HomeKit.HMAccessoryCategoryType" /> categories.</summary>
		[Field ("HMAccessoryCategoryTypeOther")]
		Other = 0,

		/// <summary>An accessory that monitors, and may have internal rules for controlling, security sensors and cameras.</summary>
		[Field ("HMAccessoryCategoryTypeSecuritySystem")]
		SecuritySystem,

		/// <summary>Connects multiple accessories.</summary>
		[Field ("HMAccessoryCategoryTypeBridge")]
		Bridge,

		/// <summary>Represents a physical door that may be opened or closed.</summary>
		[Field ("HMAccessoryCategoryTypeDoor")]
		Door,

		/// <summary>An accessory that can lock or unlock a door.</summary>
		[Field ("HMAccessoryCategoryTypeDoorLock")]
		DoorLock,

		/// <summary>A motorized air-mover.</summary>
		[Field ("HMAccessoryCategoryTypeFan")]
		Fan,

		/// <summary>An accessory that controls a garage door.</summary>
		[Field ("HMAccessoryCategoryTypeGarageDoorOpener")]
		GarageDoorOpener,

#if !TVOS
		/// <summary>An accessory capable of opening and closing a door.</summary>
		[Obsolete ("Use 'GarageDoorOpener' instead.")]
		[NoTV]
		DoorOpener = GarageDoorOpener,
#endif

		/// <summary>Represents a physical lightbulb.</summary>
		[Field ("HMAccessoryCategoryTypeLightbulb")]
		Lightbulb,

		/// <summary>An electrical power outlet.</summary>
		[Field ("HMAccessoryCategoryTypeOutlet")]
		Outlet,

		/// <summary>A switch accessory that may maintain a locally-stored set of rules. (See also <see cref="HomeKit.HMAccessoryCategoryType.Switch" />.)</summary>
		[Field ("HMAccessoryCategoryTypeProgrammableSwitch")]
		ProgrammableSwitch,

		/// <summary>Represents a physical sensor.</summary>
		[Field ("HMAccessoryCategoryTypeSensor")]
		Sensor,

		/// <summary>A switch. (See also <see cref="HomeKit.HMAccessoryCategoryType.ProgrammableSwitch" />.)</summary>
		[Field ("HMAccessoryCategoryTypeSwitch")]
		Switch,

		/// <summary>An accessory that controls heating and cooling systems.</summary>
		[Field ("HMAccessoryCategoryTypeThermostat")]
		Thermostat,

		/// <summary>Represents a physical window.</summary>
		[Field ("HMAccessoryCategoryTypeWindow")]
		Window,

		/// <summary>Represents shades or drapes.</summary>
		[Field ("HMAccessoryCategoryTypeWindowCovering")]
		WindowCovering,

		/// <summary>An accessory that extends network communication.</summary>
		[Field ("HMAccessoryCategoryTypeRangeExtender")]
		RangeExtender,

		/// <summary>A video camera that can stream its data over IP networks.</summary>
		[Field ("HMAccessoryCategoryTypeIPCamera")]
		IPCamera,

		/// <summary>Represents a video doorbell.</summary>
		[Field ("HMAccessoryCategoryTypeVideoDoorbell")]
		VideoDoorbell,

		/// <summary>An accessory that removes contaminants from the air.</summary>
		[Field ("HMAccessoryCategoryTypeAirPurifier")]
		AirPurifier,

		/// <summary>An accessory that warms the air.</summary>
		[Field ("HMAccessoryCategoryTypeAirHeater")]
		AirHeater,

		/// <summary>An accessory that cools the air.</summary>
		[Field ("HMAccessoryCategoryTypeAirConditioner")]
		AirConditioner,

		/// <summary>An accessory that adds moisture to the air.</summary>
		[Field ("HMAccessoryCategoryTypeAirHumidifier")]
		AirHumidifier,

		/// <summary>An accessory that removes moisture from the air.</summary>
		[Field ("HMAccessoryCategoryTypeAirDehumidifier")]
		AirDehumidifier,

		/// <summary>An accessory that sprays water for irrigation.</summary>
		[Field ("HMAccessoryCategoryTypeSprinkler")]
		Sprinkler,

		/// <summary>An accessory that dispenses water from a tap.</summary>
		[Field ("HMAccessoryCategoryTypeFaucet")]
		Faucet,

		/// <summary>An accessory that controls water delivery from a shower head.</summary>
		[Field ("HMAccessoryCategoryTypeShowerHead")]
		ShowerHead,

		/// <summary>A television that can be controlled through HomeKit.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMAccessoryCategoryTypeTelevision")]
		Television,

		/// <summary>A set-top box that provides television programming or other media.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMAccessoryCategoryTypeTelevisionSetTopBox")]
		TelevisionSetTopBox,

		/// <summary>A plug-in device that streams media to a television.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMAccessoryCategoryTypeTelevisionStreamingStick")]
		TelevisionStreamingStick,

		/// <summary>An accessory that routes network traffic and provides Wi-Fi access.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMAccessoryCategoryTypeWiFiRouter")]
		WiFiRouter,

		/// <summary>An accessory that plays audio.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMAccessoryCategoryTypeSpeaker")]
		Speaker,

		/// <summary>An accessory that receives audio from one or more sources.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMAccessoryCategoryTypeAudioReceiver")]
		AudioReceiver,

		/// <summary>An Apple AirPort networking accessory.</summary>
		[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("HMAccessoryCategoryTypeAirPort")]
		AirPort,
	}

	/// <summary>Enumerates events such as sunrise and sunset.</summary>
	public enum HMSignificantEvent {

		/// <summary>The sunrise event.</summary>
		[Field ("HMSignificantEventSunrise")]
		Sunrise,

		/// <summary>The sunset event.</summary>
		[Field ("HMSignificantEventSunset")]
		Sunset,
	}

	/// <summary>Enumerates the authorization status of an app to access home data.</summary>
	[NoMac]
	[Flags]
	[Native]
	public enum HMHomeManagerAuthorizationStatus : ulong {
		/// <summary>The user has decided whether the app can access home data.</summary>
		Determined = 1 << 0,
		/// <summary>The system currently restricts access to home data.</summary>
		Restricted = 1 << 1,
		/// <summary>The app is authorized to access home data.</summary>
		Authorized = 1 << 2,
	}

	/// <summary>Enumerates air quality values.</summary>
	[Native]
	public enum HMCharacteristicValueAirQuality : long {
		/// <summary>An indeterminate quality.</summary>
		Unknown = 0,
		/// <summary>The best air quality.</summary>
		Excellent,
		/// <summary>Better than <see cref="HomeKit.HMCharacteristicValueAirQuality.Fair" />, but poorer than <see cref="HomeKit.HMCharacteristicValueAirQuality.Excellent" />.</summary>
		Good,
		/// <summary>The middle value of air quality.</summary>
		Fair,
		/// <summary>Better than <see cref="HomeKit.HMCharacteristicValueAirQuality.Poor" />, but poorer than <see cref="HomeKit.HMCharacteristicValueAirQuality.Fair" />.</summary>
		Inferior,
		/// <summary>The worst air quality.</summary>
		Poor,
	}

	/// <summary>Enumerates the states of an <see cref="HomeKit.HMCameraStream" />.</summary>
	[Native]
	public enum HMCameraStreamState : ulong {
		/// <summary>The camera is attempting to start streaming.</summary>
		Starting = 1,
		/// <summary>The camera is streaming video.</summary>
		Streaming = 2,
		/// <summary>The camera is shutting down the video stream.</summary>
		Stopping = 3,
		/// <summary>The camera is not streaming video.</summary>
		NotStreaming = 4,
	}

	/// <summary>Settings for camera's with audio devices. Used with <see cref="HomeKit.HMCameraStream.AudioStreamSetting" />.</summary>
	[Native]
	public enum HMCameraAudioStreamSetting : ulong {
		/// <summary>The <see cref="HomeKit.HMCameraAudioStreamSetting" /> describing whether the audio capabilities are muted.</summary>
		Muted = 1,
		/// <summary>The <see cref="HomeKit.HMCameraAudioStreamSetting" /> describing whether camera microphone one-way audio is enabled.</summary>
		IncomingAudioAllowed = 2,
		/// <summary>The <see cref="HomeKit.HMCameraAudioStreamSetting" /> describing whether two-way audio is enabled.</summary>
		BidirectionalAudioAllowed = 3,
	}

	/// <summary>Indicates whether an accessory's physical controls are locked.</summary>
	[Native]
	public enum HMCharacteristicValueLockPhysicalControlsState : long {
		/// <summary>The physical controls are unlocked.</summary>
		NotLocked = 0,
		/// <summary>The physical controls are locked.</summary>
		Locked,
	}

	/// <summary>Describes the air purifier's current operating state.</summary>
	[Native]
	public enum HMCharacteristicValueCurrentAirPurifierState : long {
		/// <summary>The air purifier is off.</summary>
		Inactive = 0,
		/// <summary>The air purifier is on but is not purifying the air.</summary>
		Idle,
		/// <summary>The air purifier is purifying the air.</summary>
		Active,
	}

	/// <summary>Specifies how the air purifier is controlled.</summary>
	[Native]
	public enum HMCharacteristicValueTargetAirPurifierState : long {
		/// <summary>The user controls the air purifier's operation.</summary>
		Manual = 0,
		/// <summary>The air purifier adjusts its operation automatically.</summary>
		Automatic,
	}

	/// <summary>Describes the current motion state of adjustable slats.</summary>
	[Native]
	public enum HMCharacteristicValueCurrentSlatState : long {
		/// <summary>The slats are not moving.</summary>
		Stationary = 0,
		/// <summary>The slats cannot move because they are jammed.</summary>
		Jammed,
		/// <summary>The slats are moving back and forth.</summary>
		Oscillating,
	}

	/// <summary>Identifies the orientation of adjustable slats.</summary>
	[Native]
	public enum HMCharacteristicValueSlatType : long {
		/// <summary>The slats are mounted horizontally.</summary>
		Horizontal = 0,
		/// <summary>The slats are mounted vertically.</summary>
		Vertical,
	}

	/// <summary>Indicates whether a filter needs replacing.</summary>
	[Native]
	public enum HMCharacteristicValueFilterChange : long {
		/// <summary>The filter does not need replacing.</summary>
		NotNeeded = 0,
		/// <summary>The filter needs replacing.</summary>
		Needed,
	}

	/// <summary>Describes the fan's current operating state.</summary>
	[Native]
	public enum HMCharacteristicValueCurrentFanState : long {
		/// <summary>The fan is off.</summary>
		Inactive = 0,
		/// <summary>The fan is on but is not running.</summary>
		Idle,
		/// <summary>The fan is running.</summary>
		Active,
	}

	/// <summary>Specifies how the fan is controlled.</summary>
	[Native]
	public enum HMCharacteristicValueTargetFanState : long {
		/// <summary>The user controls the fan's operation.</summary>
		Manual = 0,
		/// <summary>The fan adjusts its operation automatically.</summary>
		Automatic,
	}

	/// <summary>Describes the current operating state of a heater or cooler.</summary>
	[Native]
	public enum HMCharacteristicValueCurrentHeaterCoolerState : long {
		/// <summary>The heater or cooler is off.</summary>
		Inactive = 0,
		/// <summary>The accessory is on but is neither heating nor cooling.</summary>
		Idle,
		/// <summary>The accessory is heating.</summary>
		Heating,
		/// <summary>The accessory is cooling.</summary>
		Cooling,
	}

	/// <summary>Specifies the requested operating mode of a heater or cooler.</summary>
	[Native]
	public enum HMCharacteristicValueTargetHeaterCoolerState : long {
		/// <summary>The accessory chooses whether to heat or cool.</summary>
		Automatic = 0,
		/// <summary>The accessory operates in heating mode.</summary>
		Heat,
		/// <summary>The accessory operates in cooling mode.</summary>
		Cool,
	}

	/// <summary>Describes the current operating state of a humidifier or dehumidifier.</summary>
	[Native]
	public enum HMCharacteristicValueCurrentHumidifierDehumidifierState : long {
		/// <summary>The humidifier or dehumidifier is off.</summary>
		Inactive = 0,
		/// <summary>The accessory is on but is neither humidifying nor dehumidifying.</summary>
		Idle,
		/// <summary>The accessory is adding moisture to the air.</summary>
		Humidifying,
		/// <summary>The accessory is removing moisture from the air.</summary>
		Dehumidifying,
	}

	/// <summary>Specifies the requested operating mode of a humidifier or dehumidifier.</summary>
	[Native]
	public enum HMCharacteristicValueTargetHumidifierDehumidifierState : long {
		/// <summary>The accessory chooses whether to humidify or dehumidify.</summary>
		Automatic = 0,
		/// <summary>The accessory operates in humidifying mode.</summary>
		Humidify,
		/// <summary>The accessory operates in dehumidifying mode.</summary>
		Dehumidify,
	}

	/// <summary>Indicates whether an accessory's automatic swing is enabled.</summary>
	[Native]
	public enum HMCharacteristicValueSwingMode : long {
		/// <summary>Automatic swinging is disabled.</summary>
		Disabled = 0,
		/// <summary>Automatic swinging is enabled.</summary>
		Enabled,
	}

	/// <summary>Indicates whether a HomeKit accessory service is active.</summary>
	[Native]
	public enum HMCharacteristicValueActivationState : long {
		/// <summary>The service is inactive.</summary>
		Inactive = 0,
		/// <summary>The service is active.</summary>
		Active,
	}

	/// <summary>Identifies the kind of button press reported by an accessory.</summary>
	[Native]
	public enum HMCharacteristicValueInputEvent : long {
		/// <summary>The button was pressed once.</summary>
		SinglePress = 0,
		/// <summary>The button was pressed twice in quick succession.</summary>
		DoublePress,
		/// <summary>The button was pressed and held.</summary>
		LongPress,
	}

	/// <summary>Specifies the label style for services of the same type on an accessory.</summary>
	[Native]
	public enum HMCharacteristicValueLabelNamespace : long {
		/// <summary>Service labels use a series of dots, such as one dot for the first service and two dots for the second.</summary>
		Dot = 0,
		/// <summary>Service labels use Arabic numerals, such as 1, 2, and 3.</summary>
		Numeral,
	}

	/// <summary>Describes whether an event trigger is active and, if not, why.</summary>
	[Native]
	public enum HMEventTriggerActivationState : ulong {
		/// <summary>The trigger is inactive because it is disabled.</summary>
		Disabled = 0,
		/// <summary>The trigger is inactive because the home has no hub.</summary>
		DisabledNoHomeHub = 1,
		/// <summary>The trigger is inactive because the home has no compatible hub.</summary>
		DisabledNoCompatibleHomeHub = 2,
		/// <summary>The trigger is inactive because the user has not authorized location services.</summary>
		DisabledNoLocationServicesAuthorization = 3,
		/// <summary>The trigger is active.</summary>
		Enabled = 4,
	}

	/// <summary>Describes the status of the home's hub connection.</summary>
	[Native]
	public enum HMHomeHubState : ulong {
		/// <summary>No home hub is present.</summary>
		NotAvailable = 0,
		/// <summary>A home hub is connected.</summary>
		Connected,
		/// <summary>No home hub is connected.</summary>
		Disconnected,
	}

	/// <summary>Enumerates the type of change in presence that the <see cref="HomeKit.HMPresenceEvent" /> represents.</summary>
	[Native]
	public enum HMPresenceEventType : ulong {
		/// <summary>An event occurs each time a monitored user arrives home. This value cannot be used in a predicate.</summary>
		EveryEntry = 1,
		/// <summary>An event occurs each time a monitored user leaves home. This value cannot be used in a predicate.</summary>
		EveryExit = 2,
		/// <summary>An event occurs when a monitored user arrives and none of the monitored users were home.</summary>
		FirstEntry = 3,
		/// <summary>An event occurs when the last monitored user leaves home.</summary>
		LastExit = 4,
		/// <summary>An alias for <see cref="FirstEntry" /> used in a predicate to check whether a monitored user is home.</summary>
		AtHome = FirstEntry,
		/// <summary>An alias for <see cref="LastExit" /> used in a predicate to check whether no monitored users are home.</summary>
		NotAtHome = LastExit,
	}

	/// <summary>Enumerates the types of users whose presence or absence is associated with a <see cref="HomeKit.HMPresenceEvent" />.</summary>
	[Native]
	public enum HMPresenceEventUserType : ulong {
		/// <summary>Monitors only the current user's presence.</summary>
		CurrentUser = 1,
		/// <summary>Monitors the presence of all users of the home.</summary>
		HomeUsers = 2,
		/// <summary>Monitors the presence of a selected set of users of the home.</summary>
		CustomUsers = 3,
	}

	/// <summary>Describes whether an accessory has a schedule and whether the schedule is overridden.</summary>
	[Native]
	public enum HMCharacteristicValueProgramMode : long {
		/// <summary>No program is scheduled.</summary>
		NotScheduled = 0,
		/// <summary>A program is scheduled and has not been overridden.</summary>
		Scheduled,
		/// <summary>Manual operation is overriding the schedule.</summary>
		ScheduleOverriddenToManual,
	}

	/// <summary>Indicates whether a service is currently in use.</summary>
	[Native]
	public enum HMCharacteristicValueUsageState : long {
		/// <summary>The service is not in use.</summary>
		NotInUse = 0,
		/// <summary>The service is in use.</summary>
		InUse,
	}

	/// <summary>Enumerates the known types of valve.</summary>
	[Native]
	public enum HMCharacteristicValueValveType : long {
		/// <summary>A valve with no more specific purpose.</summary>
		GenericValve = 0,
		/// <summary>A valve that controls water for irrigation.</summary>
		Irrigation,
		/// <summary>A valve that controls water flow to a shower head.</summary>
		ShowerHead,
		/// <summary>A valve that controls water flow to a faucet.</summary>
		WaterFaucet,
	}

	/// <summary>Indicates whether a service is configured.</summary>
	[Native]
	public enum HMCharacteristicValueConfigurationState : long {
		/// <summary>The service is not configured.</summary>
		NotConfigured = 0,
		/// <summary>The service is configured.</summary>
		Configured,
	}

	/// <summary>Indicates the requested state of a door.</summary>
	[NoMac]
	[Native]
	public enum HMCharacteristicValueTargetDoorState : long {
		/// <summary>The door should be open.</summary>
		Open = 0,
		/// <summary>The door should be closed.</summary>
		Closed = 1,
	}

	/// <summary>Indicates the current heating or cooling state.</summary>
	[NoMac]
	[Native]
	public enum HMCharacteristicValueCurrentHeatingCooling : long {
		/// <summary>Neither heating nor cooling is active.</summary>
		Off = 0,
		/// <summary>Heating is active.</summary>
		Heat = 1,
		/// <summary>Cooling is active.</summary>
		Cool = 2,
	}

	/// <summary>Indicates the requested state of a lock mechanism.</summary>
	[NoMac]
	[Native]
	public enum HMCharacteristicValueTargetLockMechanismState : long {
		/// <summary>The lock mechanism should be unsecured.</summary>
		Unsecured = 0,
		/// <summary>The lock mechanism should be secured.</summary>
		Secured = 1,
	}

	/// <summary>Identifies the category of a television input source.</summary>
	[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	public enum HMCharacteristicValueInputSourceType : long {
		/// <summary>An input source of another type.</summary>
		Other = 0,
		/// <summary>The television's home screen.</summary>
		HomeScreen = 1,
		/// <summary>A television tuner input.</summary>
		Tuner = 2,
		/// <summary>An HDMI input.</summary>
		Hdmi = 3,
		/// <summary>A composite-video input.</summary>
		CompositeVideo = 4,
		/// <summary>An S-Video input.</summary>
		SVideo = 5,
		/// <summary>A component-video input.</summary>
		ComponentVideo = 6,
		/// <summary>A DVI input.</summary>
		Dvi = 7,
		/// <summary>An AirPlay input.</summary>
		AirPlay = 8,
		/// <summary>A USB input.</summary>
		Usb = 9,
		/// <summary>An application input.</summary>
		Application = 10,
	}

	/// <summary>Identifies the category of a television input device.</summary>
	[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	public enum HMCharacteristicValueInputDeviceType : long {
		/// <summary>An input device of another type.</summary>
		Other = 0,
		/// <summary>A television.</summary>
		TV = 1,
		/// <summary>A recording device.</summary>
		Recording = 2,
		/// <summary>A tuner.</summary>
		Tuner = 3,
		/// <summary>A playback device.</summary>
		Playback = 4,
		/// <summary>An audio system.</summary>
		AudioSystem = 5,
		/// <summary>No input device.</summary>
		None = 6,
	}

	/// <summary>Indicates whether closed captions are enabled.</summary>
	[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	public enum HMCharacteristicValueClosedCaptions : long {
		/// <summary>Closed captions are disabled.</summary>
		Disabled = 0,
		/// <summary>Closed captions are enabled.</summary>
		Enabled = 1,
	}

	/// <summary>Indicates whether the power mode selection is shown.</summary>
	[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	public enum HMCharacteristicValuePowerModeSelection : long {
		/// <summary>Show the power mode selection.</summary>
		Show = 0,
		/// <summary>Hide the power mode selection.</summary>
		Hide = 1,
	}

	/// <summary>Describes the current playback state of a television.</summary>
	[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	public enum HMCharacteristicValueCurrentMediaState : long {
		/// <summary>Media is playing.</summary>
		Playing = 0,
		/// <summary>Media playback is paused.</summary>
		Paused = 1,
		/// <summary>Media playback is stopped.</summary>
		Stopped = 2,
		/// <summary>The media state is unknown.</summary>
		Unknown = 3,
		/// <summary>Media is loading.</summary>
		Loading = 4,
		/// <summary>Media playback is interrupted.</summary>
		Interrupted = 5,
	}

	/// <summary>Identifies a remote-control command for a television.</summary>
	[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	public enum HMCharacteristicValueRemoteKey : long {
		/// <summary>Rewind playback.</summary>
		Rewind = 0,
		/// <summary>Fast-forward playback.</summary>
		FastForward = 1,
		/// <summary>Skip to the next track.</summary>
		NextTrack = 2,
		/// <summary>Skip to the previous track.</summary>
		PreviousTrack = 3,
		/// <summary>Move the selection up.</summary>
		ArrowUp = 4,
		/// <summary>Move the selection down.</summary>
		ArrowDown = 5,
		/// <summary>Move the selection left.</summary>
		ArrowLeft = 6,
		/// <summary>Move the selection right.</summary>
		ArrowRight = 7,
		/// <summary>Select the current item.</summary>
		Select = 8,
		/// <summary>Navigate back.</summary>
		Back = 9,
		/// <summary>Exit the current view.</summary>
		Exit = 10,
		/// <summary>Toggle between playing and pausing.</summary>
		PlayPause = 11,
		/// <summary>Start or resume playback.</summary>
		Play = 12,
		/// <summary>Pause playback.</summary>
		Pause = 13,
		/// <summary>Open the menu.</summary>
		Menu = 14,
		/// <summary>Show information about the current item.</summary>
		Info = 15,
		/// <summary>Navigate to the home screen.</summary>
		Home = 16,
	}

	/// <summary>Identifies a picture mode preset for a television.</summary>
	[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	public enum HMCharacteristicValuePictureMode : long {
		/// <summary>The standard picture mode.</summary>
		Standard = 0,
		/// <summary>The movie picture mode.</summary>
		Movie = 1,
		/// <summary>The sports picture mode.</summary>
		Sport = 2,
		/// <summary>The game picture mode.</summary>
		Game = 3,
		/// <summary>The photo picture mode.</summary>
		Photo = 4,
		/// <summary>The vivid picture mode.</summary>
		Vivid = 5,
		/// <summary>The dark picture mode.</summary>
		Dark = 6,
		/// <summary>The bright picture mode.</summary>
		Bright = 7,
		/// <summary>The computer picture mode.</summary>
		Computer = 8,
		/// <summary>The night picture mode.</summary>
		Night = 9,
		/// <summary>The calibrated picture mode.</summary>
		Calibrated = 10,
		/// <summary>The first custom picture mode.</summary>
		Custom1 = 11,
		/// <summary>The second custom picture mode.</summary>
		Custom2 = 12,
		/// <summary>The third custom picture mode.</summary>
		Custom3 = 13,
	}

	/// <summary>Indicates whether a television input source should be shown.</summary>
	[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	public enum HMCharacteristicValueTargetVisibilityState : long {
		/// <summary>Show the input source.</summary>
		Show = 0,
		/// <summary>Hide the input source.</summary>
		Hide = 1,
	}

	/// <summary>Describes the current visibility state of a television input source.</summary>
	[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	public enum HMCharacteristicValueCurrentVisibilityState : long {
		/// <summary>The input source is shown.</summary>
		Shown = 0,
		/// <summary>The input source is hidden.</summary>
		Hidden = 1,
		/// <summary>The input source is shown when its device is connected.</summary>
		Connected = 2,
		/// <summary>The input source is always shown and cannot be hidden by changing its target visibility state.</summary>
		AlwaysShown = 3,
	}

	/// <summary>Indicates whether the router has deployed its HomeKit configuration.</summary>
	[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	public enum HMCharacteristicValueRouterStatus : long {
		/// <summary>The router has deployed its HomeKit configuration.</summary>
		Ready = 0,
		/// <summary>The router has not deployed its HomeKit configuration.</summary>
		NotReady = 1,
	}

	/// <summary>Describes the connection state of a Wi-Fi satellite.</summary>
	[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	public enum HMCharacteristicValueWiFiSatelliteStatus : long {
		/// <summary>The satellite connection state is unknown.</summary>
		Unknown = 0,
		/// <summary>The satellite is connected.</summary>
		Connected = 1,
		/// <summary>The satellite is not connected.</summary>
		NotConnected = 2,
	}

	/// <summary>Specifies how a television's volume control operates.</summary>
	[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	public enum HMCharacteristicValueVolumeControlType : long {
		/// <summary>No volume control is available.</summary>
		None = 0,
		/// <summary>Volume changes are relative, without a current volume value.</summary>
		Relative,
		/// <summary>Volume changes are relative and a current volume value is available.</summary>
		RelativeWithCurrent,
		/// <summary>The volume is set to an absolute value.</summary>
		Absolute,
	}

	/// <summary>Identifies the direction of a relative volume change.</summary>
	[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	public enum HMCharacteristicValueVolumeSelector : long {
		/// <summary>Increase the volume.</summary>
		VolumeIncrement = 0,
		/// <summary>Decrease the volume.</summary>
		VolumeDecrement,
	}

	/// <summary>Identifies the requested media playback state of a television.</summary>
	[TV (18, 0), NoMac, iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	public enum HMCharacteristicValueTargetMediaState : long {
		/// <summary>Start or resume media playback.</summary>
		Play = 0,
		/// <summary>Pause media playback.</summary>
		Pause = 1,
		/// <summary>Stop media playback.</summary>
		Stop = 2,
	}
}
