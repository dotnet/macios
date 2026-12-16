// Copyright 2012-2014 Xamarin Inc. All rights reserved.

namespace PassKit {
	// NSInteger -> PKPass.h
	/// <summary>An enumeration whose values specify errors relating to the passes and passbook functionality.</summary>
	[MacCatalyst (13, 1)]
	[ErrorDomain ("PKPassKitErrorDomain")]
	[Native]
	public enum PKPassKitErrorCode : long {
		/// <summary>An unknown error.</summary>
		Unknown = -1,
		/// <summary>No error.</summary>
		None = 0,
		/// <summary>Invalid data.</summary>
		InvalidData = 1,
		/// <summary>The pass version is not supported on this device.</summary>
		UnsupportedVersion,
		/// <summary>Indicates a mismatch in the signature, such as pass type identifier in the certificate versus the pass.</summary>
		InvalidSignature,
		/// <summary>The app does not have the required entitlements.</summary>
		NotEntitled,
	}

	// NSInteger -> PKPassLibrary.h
	/// <summary>An enumeration whose values define possible results when passes are added.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PKPassLibraryAddPassesStatus : long {
		/// <summary>Passes were successfully added.</summary>
		DidAddPasses,
		/// <summary>The app should display the approval UI to the user.</summary>
		ShouldReviewPasses,
		/// <summary>The user cancelled the addition of passes.</summary>
		DidCancelAddPasses,
	}

	/// <summary>Enumeration of pass types (whether a pass is a barcode or presents a payment card).</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PKPassType : ulong {
		/// <summary>The pass is a barcode.</summary>
		Barcode,
		/// <summary>A pass that's stored in the device's secure element, such as a payment or transit card.</summary>
		SecureElement,
		/// <summary>A payment card. This value is an alias for <see cref="F:PassKit.PKPassType.SecureElement" />.</summary>
		[NoMac]
		[Deprecated (PlatformName.iOS, 13, 4, message: "Use 'SecureElement' instead.")]
		[MacCatalyst (13, 1)]
		[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'SecureElement' instead.")]
		Payment = SecureElement,
		/// <summary>Any type of pass. Use this value to match passes of all types.</summary>
		Any = ulong.MaxValue,
	}

	/// <summary>Enumeration of results of authorization requests.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PKPaymentAuthorizationStatus : long {
		/// <summary>The authorization succeeded.</summary>
		Success,
		/// <summary>Authorization failed.</summary>
		Failure,

		/// <summary>Developers should not use this deprecated field. Developers should use 'Failure' and 'PKPaymentRequest.CreatePaymentBillingAddressInvalidError'.</summary>
		[NoMac]
		[Deprecated (PlatformName.iOS, 11, 0, message: "Use 'Failure' and 'PKPaymentRequest.CreatePaymentBillingAddressInvalidError'.")]
		[MacCatalyst (13, 1)]
		[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'Failure' and 'PKPaymentRequest.CreatePaymentBillingAddressInvalidError'.")]
		InvalidBillingPostalAddress,

		/// <summary>Unusable shipping address.</summary>
		[NoMac]
		[Deprecated (PlatformName.iOS, 11, 0, message: "Use 'Failure' and 'PKPaymentRequest.CreatePaymentShippingAddressInvalidError'.")]
		[MacCatalyst (13, 1)]
		[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'Failure' and 'PKPaymentRequest.CreatePaymentShippingAddressInvalidError'.")]
		InvalidShippingPostalAddress,

		/// <summary>Unusable shipping contact.</summary>
		[NoMac]
		[Deprecated (PlatformName.iOS, 11, 0, message: "Use 'Failure' and 'PKPaymentRequest.CreatePaymentContactInvalidError'.")]
		[MacCatalyst (13, 1)]
		[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'Failure' and 'PKPaymentRequest.CreatePaymentContactInvalidError'.")]
		InvalidShippingContact,

		/// <summary>Indicates that a PIN is required for the action.</summary>
		[MacCatalyst (13, 1)]
		PinRequired,
		/// <summary>Indicates that an invalid PIN was entered.</summary>
		[MacCatalyst (13, 1)]
		PinIncorrect,
		/// <summary>Indicates that too many incorrect PINs were entered and the user is locked out for PIN transactions.</summary>
		[MacCatalyst (13, 1)]
		PinLockout,
	}

	/// <summary>Enumeration of valid states of a <see cref="PassKit.PKPaymentPass" /> payment card.</summary>
	[NoMac]
	[Deprecated (PlatformName.iOS, 13, 4, message: "Use 'PKSecureElementPassActivationState' instead.")]
	[MacCatalyst (13, 1)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'PKSecureElementPassActivationState' instead.")]
	[Native]
	public enum PKPaymentPassActivationState : ulong {
		/// <summary>Ready to use for payment.</summary>
		Activated,
		/// <summary>Inactive. Requires user intervention to enable.</summary>
		RequiresActivation,
		/// <summary>Not ready to use, but activation is in progress.</summary>
		Activating,
		/// <summary>Inactive and cannot be reactivated.</summary>
		Suspended,
		/// <summary>The user has proactively disabled the asssociated account.</summary>
		Deactivated,
	}

	/// <summary>Enumerates the activation states of a secure element pass.</summary>
	[iOS (13, 4)]
	[MacCatalyst (13, 1)]
	[Native]
	public enum PKSecureElementPassActivationState : long {
		/// <summary>The pass is activated.</summary>
		Activated,
		/// <summary>The pass requires activation.</summary>
		RequiresActivation,
		/// <summary>The pass is being activated.</summary>
		Activating,
		/// <summary>The pass is suspended.</summary>
		Suspended,
		/// <summary>The pass is deactivated.</summary>
		Deactivated,
	}

	/// <summary>Payment processing capabilities of a merchant.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PKMerchantCapability : ulong {
		/// <summary>The 3D Secure payment protocol.</summary>
		ThreeDS = 1 << 0,
		/// <summary>Supports the EMV (EuroCard, MasterCard, Visa) payment protocol.</summary>
		EMV = 1 << 1,
		/// <summary>Supports credit cards.</summary>
		Credit = 1 << 2,
		/// <summary>Supports debit cards.</summary>
		Debit = 1 << 3,
		/// <summary>Supports Instant Funds Out, which lets recipients receive funds in minutes rather than days.</summary>
		[iOS (17, 0), NoTV, MacCatalyst (17, 0)]
		InstantFundsOut = 1 << 7,
	}

	/// <summary>Holds address information for billing or shipping purposes.</summary>
	[NoMac]
	[Deprecated (PlatformName.iOS, 11, 0, message: "Use 'PKContactField' instead.")]
	[MacCatalyst (13, 1)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'PKContactField' instead.")]
	[Native]
	[Flags]
	public enum PKAddressField : ulong {
		/// <summary>None of the fields.</summary>
		None = 0,
		/// <summary>The buyer's address.</summary>
		PostalAddress = 1 << 0,
		/// <summary>The buyer's phone number.</summary>
		Phone = 1 << 1,
		/// <summary>The buyer's email.</summary>
		Email = 1 << 2,
		/// <summary>The buyer's full name.</summary>
		[MacCatalyst (13, 1)]
		Name = 1 << 3,
		/// <summary>All the fields.</summary>
		All = PostalAddress | Phone | Email | Name,
	}

	/// <summary>Enumerates available styles for <see cref="PassKit.PKPaymentButton" /> objects.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PKPaymentButtonStyle : long {
		/// <summary>White background with black lettering.</summary>
		White,
		/// <summary>White background with black outline and black lettering.</summary>
		WhiteOutline,
		/// <summary>Black background with white lettering.</summary>
		Black,
		/// <summary>Automatically switches between the white and black styles depending on the current user interface style (light or dark mode).</summary>
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		Automatic = 3,
	}

	/// <summary>Enumerates the types of <see cref="PassKit.PKPaymentButton" /> objects.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PKPaymentButtonType : long {
		/// <summary>A button with the Apple Pay logo.</summary>
		Plain,
		/// <summary>A button reading "Buy with" and the Apple Pay logo.</summary>
		Buy,
		/// <summary>A button that prompts the user to set a card up for payment with Apple Pay.</summary>
		[MacCatalyst (13, 1)]
		SetUp,
		/// <summary>A button that reads "Pay with," accompanied by the Apple Pay logo.</summary>
		[MacCatalyst (13, 1)]
		InStore,
		/// <summary>A button that reads "Donate with" and the Apple Pay logo.</summary>
		[MacCatalyst (13, 1)]
		Donate,
		/// <summary>A button that reads "Check out with" and the Apple Pay logo.</summary>
		[MacCatalyst (13, 1)]
		Checkout,
		/// <summary>A button that reads "Book with" and the Apple Pay logo.</summary>
		[MacCatalyst (13, 1)]
		Book,
		/// <summary>A button that reads "Subscribe with" and the Apple Pay logo.</summary>
		[MacCatalyst (13, 1)]
		Subscribe,
		/// <summary>A button that reads "Reload with" and the Apple Pay logo.</summary>
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		Reload = 8,
		/// <summary>A button that reads "Add Money with" and the Apple Pay logo.</summary>
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		AddMoney = 9,
		/// <summary>A button that reads "Top Up with" and the Apple Pay logo.</summary>
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		TopUp = 10,
		/// <summary>A button that reads "Order with" and the Apple Pay logo.</summary>
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		Order = 11,
		/// <summary>A button that reads "Rent with" and the Apple Pay logo.</summary>
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		Rent = 12,
		/// <summary>A button that reads "Support with" and the Apple Pay logo.</summary>
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		Support = 13,
		/// <summary>A button that reads "Contribute with" and the Apple Pay logo.</summary>
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		Contribute = 14,
		/// <summary>A button that reads "Tip with" and the Apple Pay logo.</summary>
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		Tip = 15,
		/// <summary>A button that reads "Continue with" and the Apple Pay logo.</summary>
		[iOS (15, 0)]
		[MacCatalyst (15, 0)]
		Continue = 16,
	}

	/// <summary>Enumerates shipping methods.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PKShippingType : ulong {
		/// <summary>The product will be delivered by a third-party service (Default).</summary>
		Shipping,
		/// <summary>The purchase will be delivered by the seller.</summary>
		Delivery,
		/// <summary>The product will be picked up at the seller's place of business.</summary>
		StorePickup,
		/// <summary>The product will be picked up by the delivery service.</summary>
		ServicePickup,
	}

	/// <summary>Enumerates error codes relating to PassKit operations.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PKAddPaymentPassError : long {
		/// <summary>The operation is not supported on this device.</summary>
		Unsupported,
		/// <summary>The operation was cancelled by the user.</summary>
		UserCancelled,
		/// <summary>The system cancelled the operation.</summary>
		SystemCancelled,
	}

	/// <summary>Enumerates results that are used in calls to <see cref="PassKit.PKPassLibrary.RequestAutomaticPassPresentationSuppression(System.Action{PassKit.PKAutomaticPassPresentationSuppressionResult})" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PKAutomaticPassPresentationSuppressionResult : ulong {
		/// <summary>Suppression is not supported on this device.</summary>
		NotSupported = 0,
		/// <summary>System is already presenting a pass and cannot be suppressed.</summary>
		AlreadyPresenting,
		/// <summary>The user denied the ability to suppress presentation.</summary>
		Denied,
		/// <summary>The suppression was cancelled.</summary>
		Cancelled,
		/// <summary>The suppression of pass presentation succeeded.</summary>
		Success,
	}

	/// <summary>Enumerates the types of cards available to Apple Pay.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PKPaymentMethodType : ulong {
		/// <summary>The type of card is unknown.</summary>
		Unknown = 0,
		/// <summary>A debit card.</summary>
		Debit,
		/// <summary>A credit card.</summary>
		Credit,
		/// <summary>A prepaid card.</summary>
		Prepaid,
		/// <summary>A store card.</summary>
		Store,
		/// <summary>An electronic money (e-money) card, such as a stored-value transit or payment card.</summary>
		EMoney,
	}

	/// <summary>Enumerates whether a payment associated with a <see cref="PassKit.PKShippingMethod" /> is pending or final.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PKPaymentSummaryItemType : ulong {
		/// <summary>The payment is final.</summary>
		Final,
		/// <summary>The payment is pending.</summary>
		Pending,
	}

	/// <summary>Enumerates Pass Button styles.</summary>
	[NoMac] // under `#if TARGET_OS_IOS`
	[MacCatalyst (13, 1)]
	[Native]
	public enum PKAddPassButtonStyle : long {
		/// <summary>A black "Add Pass" button.</summary>
		Black = 0,
		/// <summary>An outlined "Add Pass" button.</summary>
		Outline,
	}

	/// <summary>Enumerates error conditions for payment operations.</summary>
	[MacCatalyst (13, 1)]
	[ErrorDomain ("PKPaymentErrorDomain")]
	[Native]
	public enum PKPaymentErrorCode : long {
		/// <summary>Indicates that an unknown error occurred.</summary>
		Unknown = -1,
		/// <summary>Indicates that the shipping contact was not valid.</summary>
		ShippingContactInvalid = 1,
		/// <summary>Indicates that the billing contact was not valid.</summary>
		BillingContactInvalid,
		/// <summary>Indicates that the shipping address was not serviceable.</summary>
		ShippingAddressUnserviceable,
		/// <summary>Indicates that the coupon code entered by the user is not valid.</summary>
		CouponCodeInvalid,
		/// <summary>Indicates that the coupon code entered by the user has expired.</summary>
		CouponCodeExpired,
	}

	/// <summary>Enumerates the styles of pass that can be added with a <see cref="PassKit.PKAddPaymentPassRequestConfiguration" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum PKAddPaymentPassStyle : ulong {
		/// <summary>A payment pass style.</summary>
		Payment,
		/// <summary>An access pass style.</summary>
		Access,
	}

	/// <summary>Enumerates the errors that can occur when adding a secure element pass.</summary>
	[iOS (13, 4)]
	[MacCatalyst (13, 1)]
	[ErrorDomain ("PKAddSecureElementPassErrorDomain")]
	[Native]
	public enum PKAddSecureElementPassErrorCode : long {
		/// <summary>A generic error occurred.</summary>
		GenericError = 0,
#if !XAMCORE_5_0
		/// <summary>An unknown error occurred. This value is an alias for <see cref="F:PassKit.PKAddSecureElementPassErrorCode.GenericError" />.</summary>
		[Deprecated (PlatformName.iOS, 18, 0, message: "Use 'GenericError' instead.")]
		[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "Use 'GenericError' instead.")]
		[Deprecated (PlatformName.TvOS, 18, 0, message: "Use 'GenericError' instead.")]
		[Deprecated (PlatformName.MacOSX, 15, 0, message: "Use 'GenericError' instead.")]
		UnknownError = GenericError,
#endif
		/// <summary>The user canceled the operation.</summary>
		UserCanceledError,
		/// <summary>Adding the pass is unavailable.</summary>
		UnavailableError,
		/// <summary>The configuration is invalid.</summary>
		InvalidConfigurationError,
		/// <summary>The device isn't supported.</summary>
		DeviceNotSupportedError,
		/// <summary>The device isn't ready.</summary>
		DeviceNotReadyError,
		/// <summary>The OS version isn't supported.</summary>
		OSVersionNotSupportedError,
	}

	/// <summary>Enumerates the labels of an identity button.</summary>
	[NoTV, NoMac, iOS (16, 0), MacCatalyst (16, 0)]
	[Native]
	public enum PKIdentityButtonLabel : long {
		/// <summary>The label "Verify Identity".</summary>
		VerifyIdentity = 0,
		/// <summary>The label "Verify".</summary>
		Verify,
		/// <summary>The label "Verify Age".</summary>
		VerifyAge,
		/// <summary>The label "Continue".</summary>
		Continue,
	}

	/// <summary>Enumerates the styles of an identity button.</summary>
	[NoTV, NoMac, iOS (16, 0), MacCatalyst (16, 0)]
	[Native]
	public enum PKIdentityButtonStyle : long {
		/// <summary>A black button.</summary>
		Black = 0,
		/// <summary>A button with an outline.</summary>
		Outline,
	}

	/// <summary>Enumerates the errors that can occur when requesting identity information.</summary>
	[NoTV, NoMac, iOS (16, 0), MacCatalyst (16, 0)]
	[Native]
	[ErrorDomain ("PKIdentityErrorDomain")]
	public enum PKIdentityError : long {
		/// <summary>An unknown error occurred.</summary>
		Unknown = 0,
		/// <summary>The request isn't supported.</summary>
		NotSupported = 1,
		/// <summary>The user canceled the request.</summary>
		Cancelled = 2,
		/// <summary>The network isn't available.</summary>
		NetworkUnavailable = 3,
		/// <summary>The request didn't ask for any elements.</summary>
		NoElementsRequested = 4,
		/// <summary>Another request is already in progress.</summary>
		RequestAlreadyInProgress = 5,
		/// <summary>The nonce is invalid.</summary>
		InvalidNonce = 6,
		/// <summary>A requested element is invalid.</summary>
		InvalidElement = 7,
		/// <summary>The region isn't supported.</summary>
		RegionNotSupported = 8,
	}

	/// <summary>Enumerates the errors that can occur when sharing a secure element pass.</summary>
	[iOS (16, 0), NoTV, MacCatalyst (16, 0)]
	[Native]
	[ErrorDomain ("PKShareSecureElementPassErrorDomain")]
	public enum PKShareSecureElementPassErrorCode : long {
		/// <summary>An unknown error occurred.</summary>
		UnknownError,
		/// <summary>An error occurred while setting up the share.</summary>
		SetupError,
	}

	/// <summary>Enumerates the results of sharing a secure element pass.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), NoTV, NoMac]
	[Native]
	public enum PKShareSecureElementPassResult : long {
		/// <summary>The user canceled sharing.</summary>
		Canceled,
		/// <summary>The pass was shared.</summary>
		Shared,
		/// <summary>Sharing failed.</summary>
		Failed,
	}

	/// <summary>Enumerates the errors that can occur with a vehicle connection.</summary>
	[iOS (16, 0), NoTV, MacCatalyst (16, 0)]
	[Native]
	public enum PKVehicleConnectionErrorCode : long {
		/// <summary>An unknown error occurred.</summary>
		Unknown = 0,
		/// <summary>The session couldn't be started.</summary>
		SessionUnableToStart,
		/// <summary>The session isn't active.</summary>
		SessionNotActive,
	}

	/// <summary>Enumerates the connection states of a vehicle connection session.</summary>
	[iOS (16, 0), NoTV, MacCatalyst (16, 0)]
	[Native]
	public enum PKVehicleConnectionSessionConnectionState : long {
		/// <summary>The session is disconnected.</summary>
		Disconnected = 0,
		/// <summary>The session is connected.</summary>
		Connected,
		/// <summary>The session is connecting.</summary>
		Connecting,
		/// <summary>The session failed to connect.</summary>
		FailedToConnect,
	}

	/// <summary>Enumerates whether Apple Pay Later is available.</summary>
	[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
	[Native]
	public enum PKApplePayLaterAvailability : long {
		/// <summary>Apple Pay Later is available.</summary>
		Available,
		/// <summary>Apple Pay Later is unavailable because an item isn't eligible.</summary>
		UnavailableItemIneligible,
		/// <summary>Apple Pay Later is unavailable because the transaction is recurring.</summary>
		UnavailableRecurringTransaction,
	}

	/// <summary>Enumerates the errors that can occur during a disbursement.</summary>
	[NoTV, Mac (15, 0), iOS (17, 0), MacCatalyst (17, 0)]
	[Native]
	[ErrorDomain ("PKDisbursementErrorDomain")]
	public enum PKDisbursementErrorCode : long {
		/// <summary>An unknown error occurred.</summary>
		UnknownError = -1,
		/// <summary>The card isn't supported.</summary>
		UnsupportedCardError = 1,
		/// <summary>The recipient's contact information is invalid.</summary>
		RecipientContactInvalidError,
	}

	/// <summary>Enumerates the actions of a Pay Later view.</summary>
	[NoTV, NoMac, iOS (17, 0), NoMacCatalyst]
	[Native]
	public enum PKPayLaterAction : long {
		/// <summary>Show information about Apple Pay Later.</summary>
		LearnMore = 0,
		/// <summary>Show the Apple Pay Later calculator.</summary>
		Calculator,
	}

	/// <summary>Enumerates the display styles of a Pay Later view.</summary>
	[NoTV, NoMac, iOS (17, 0), NoMacCatalyst]
	[Native]
	public enum PKPayLaterDisplayStyle : long {
		/// <summary>The standard style.</summary>
		Standard = 0,
		/// <summary>A badge style.</summary>
		Badge,
		/// <summary>A style for the checkout page.</summary>
		Checkout,
		/// <summary>A style that's shown beneath a product's price.</summary>
		Price,
	}

	[Static]
	[Internal]
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	interface PKMerchantCategoryCodeValues {
		[Field ("PKMerchantCategoryCodeNone")]
		short None { get; }
	}

	/// <summary>Enumerates the types of identity documents that can be added to the wallet.</summary>
	[iOS (26, 0), Mac (26, 0), MacCatalyst (26, 0), NoTV]
	[Native]
	public enum PKAddIdentityDocumentType : long {
		/// <summary>An ID card.</summary>
		IdCard,
		/// <summary>A mobile driver's license.</summary>
		Mdl,
		/// <summary>A photo ID.</summary>
		PhotoId,
	}

	/// <summary>Enumerates the authorization states of the pass library.</summary>
	[iOS (26, 0), Mac (26, 0), MacCatalyst (26, 0), NoTV]
	[Native]
	public enum PKPassLibraryAuthorizationStatus : long {
		/// <summary>The user hasn't yet decided whether to allow access.</summary>
		NotDetermined = -1,
		/// <summary>The user denied access.</summary>
		Denied = 0,
		/// <summary>The user granted access.</summary>
		Authorized = 1,
		/// <summary>Access is restricted, and the user can't change it.</summary>
		Restricted = 2,
	}

	/// <summary>Enumerates the capabilities of the pass library.</summary>
	[iOS (26, 0), Mac (26, 0), MacCatalyst (26, 0), NoTV]
	[Native]
	public enum PKPassLibraryCapability : long {
		/// <summary>The capability to add passes in the background.</summary>
		BackgroundAddPasses,
	}
}
