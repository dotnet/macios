//
// NearbyInteraction enums
//
// Authors:
//	Whitney Schmidt  <whschm@microsoft.com>
//
// Copyright 2020 Microsoft Inc.
//

using System.ComponentModel;

namespace NearbyInteraction {

	/// <summary>Enumerates the errors reported by Nearby Interaction.</summary>
#if XAMCORE_5_0
	[NoTV, NoMac, iOS (14, 0)]
#else
	[NoTV, iOS (14, 0)]
#endif
	[MacCatalyst (14, 0)]
#if !__MACOS__
	[ErrorDomain ("NIErrorDomain")]
#endif
	[Native]
#if __MACOS__ && !XAMCORE_5_0
	[Obsolete (Constants.ApiUnavailableOnThisPlatform)]
	[EditorBrowsable (EditorBrowsableState.Never)]
#endif
	public enum NIErrorCode : long {
		/// <summary>The platform isn't supported.</summary>
		UnsupportedPlatform = -5889,
		/// <summary>The configuration is invalid.</summary>
		InvalidConfiguration = -5888,
		/// <summary>The session failed.</summary>
		SessionFailed = -5887,
		/// <summary>The session timed out because a resource was in use for too long.</summary>
		ResourceUsageTimeout = -5886,
		/// <summary>The limit for the number of active sessions was exceeded.</summary>
		ActiveSessionsLimitExceeded = -5885,
		/// <summary>The user didn't allow the use of Nearby Interaction.</summary>
		UserDidNotAllow = -5884,
		/// <summary>The accessory peer device isn't available.</summary>
		AccessoryPeerDeviceUnavailable = -5882,
		/// <summary>The ARKit configuration is invalid.</summary>
		InvalidARConfiguration = -5883,
		/// <summary>The peer device isn't compatible.</summary>
		IncompatiblePeerDevice = -5881,
		/// <summary>The limit for the number of active extended distance sessions was exceeded.</summary>
		ActiveExtendedDistanceSessionsLimitExceeded = -5880,
	}

	/// <summary>Enumerates the reasons why a nearby object was removed.</summary>
	[NoTV, iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum NINearbyObjectRemovalReason : long {
		/// <summary>The object timed out.</summary>
		Timeout,
		/// <summary>The peer ended the session.</summary>
		PeerEnded,
	}

	/// <summary>Enumerates whether the nearby interaction algorithm has converged.</summary>
	[iOS (16, 0), NoTV, MacCatalyst (16, 0)]
	[Native]
	public enum NIAlgorithmConvergenceStatus : long {
		/// <summary>The convergence status is unknown.</summary>
		Unknown,
		/// <summary>The algorithm hasn't converged.</summary>
		NotConverged,
		/// <summary>The algorithm has converged.</summary>
		Converged,
	}

	/// <summary>Enumerates the estimates of the vertical direction of a nearby object relative to the device.</summary>
	[iOS (16, 0), NoTV, MacCatalyst (16, 0)]
	[Native]
	public enum NINearbyObjectVerticalDirectionEstimate : long {
		/// <summary>The vertical direction is unknown.</summary>
		Unknown = 0,
		/// <summary>The object is at about the same height.</summary>
		Same = 1,
		/// <summary>The object is above.</summary>
		Above = 2,
		/// <summary>The object is below.</summary>
		Below = 3,
		/// <summary>The object is either above or below.</summary>
		AboveOrBelow = 4,
	}

	/// <summary>Enumerates the motion states of a nearby object.</summary>
	[NoTV, NoMac, iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum NIMotionActivityState : long {
		/// <summary>The state is unknown.</summary>
		Unknown = 0,
		/// <summary>The object is stationary.</summary>
		Stationary = 1,
		/// <summary>The object is moving.</summary>
		Moving = 2,
	}
}
