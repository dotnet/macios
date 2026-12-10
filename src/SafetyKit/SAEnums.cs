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

	/// <summary>Enumerates the states of a voice call that was requested from the emergency response manager.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), NoTV]
	[Native]
	public enum SAEmergencyResponseManagerVoiceCallStatus : long {
		/// <summary>The system is dialing the call.</summary>
		Dialing,
		/// <summary>The call is connected and active.</summary>
		Active,
		/// <summary>The call was disconnected after it was active.</summary>
		Disconnected,
		/// <summary>The call failed to connect.</summary>
		Failed,
	}

	/// <summary>Enumerates the errors that SafetyKit can report.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), NoTV]
	[ErrorDomain ("SAErrorDomain")]
	[Native]
	public enum SAErrorCode : long {
		/// <summary>The app is not authorized to perform the requested operation.</summary>
		NotAuthorized = 1,
		/// <summary>The API is restricted on this device at the current time.</summary>
		NotAllowed,
		/// <summary>An invalid argument was passed to the API.</summary>
		InvalidArgument,
		/// <summary>The requested operation failed. Retrying may succeed.</summary>
		OperationFailed,
	}
}
