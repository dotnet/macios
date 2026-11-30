//
// SafetyKit enumerations
//
// Author:
//   Israel Soto (issoto@microsoft.com)
//   Rolf Bjarne Kvinge (rolf@xamarin.com)
//
// Copyright 2022, 2024 Microsoft Corporation.
//

#nullable enable

namespace SafetyKit {

	/// <summary>Enumerates the states of the user's authorization for the app to use SafetyKit.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), NoTV]
	[Native]
	public enum SAAuthorizationStatus : long {
		/// <summary>The user has not been asked yet.</summary>
		NotDetermined = 0,
		/// <summary>The user denied access.</summary>
		Denied,
		/// <summary>The user authorized access.</summary>
		Authorized,
	}

	/// <summary>Enumerates the emergency responses to a crash detection event.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), NoTV]
	[Native]
	public enum SACrashDetectionEventResponse : long {
		/// <summary>An Emergency SOS response to the crash event was attempted.</summary>
		Attempted,
		/// <summary>Emergency SOS responses to crash events are disabled.</summary>
		Disabled,
	}

	[iOS (16, 0), MacCatalyst (16, 0), NoTV]
	[Native]
	public enum SAEmergencyResponseManagerVoiceCallStatus : long {
		Dialing,
		Active,
		Disconnected,
		Failed,
	}

	[iOS (16, 0), MacCatalyst (16, 0), NoTV]
	[ErrorDomain ("SAErrorDomain")]
	[Native]
	public enum SAErrorCode : long {
		NotAuthorized = 1,
		NotAllowed,
		InvalidArgument,
		OperationFailed,
	}
}
