
namespace AdServices {

	/// <summary>Enumerates the errors of attribution token requests.</summary>
	[iOS (14, 3)]
	[MacCatalyst (14, 3)]
	[NoTV]
	[Native]
	[ErrorDomain ("AAAttributionErrorDomain")]
	enum AAAttributionErrorCode : long {
		/// <summary>A network error occurred.</summary>
		NetworkError = 1,
		/// <summary>An internal error occurred.</summary>
		InternalError = 2,
		/// <summary>The platform isn't supported.</summary>
		PlatformNotSupported = 3,
	}

	[iOS (14, 3)]
	[MacCatalyst (14, 3)]
	[NoTV]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface AAAttribution {

		[Static]
		[Export ("attributionTokenWithError:")]
		[return: NullAllowed]
		string GetAttributionToken ([NullAllowed] out NSError error);
	}
}
