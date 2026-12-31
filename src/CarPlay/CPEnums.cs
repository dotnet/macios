//
// CPEnums.cs
//
// Authors:
//	Whitney Schmidt <whschm@microsoft.com>
//
// Copyright (c) Microsoft Corporation.
// Licensed under MIT License.
//

#nullable enable

namespace CarPlay {

	/// <summary>Enumerates how a message list item identifies the conversation.</summary>
	[NoTV, NoMac, iOS (14, 0)]
	public enum CPMessageListItemType {
		/// <summary>The conversation is identified by an identifier, such as a phone number.</summary>
		Identifier,
		/// <summary>The conversation is identified by the full name of the contact.</summary>
		FullName,
	}

	/// <summary>Enumerates the shapes of the elements in a condensed list image row item.</summary>
	[NoTV, NoMac, iOS (26, 0), MacCatalyst (26, 0)]
	[Native]
	public enum CPListImageRowItemCondensedElementShape : long {
		/// <summary>A rounded rectangle.</summary>
		RoundedRect = 0,
		/// <summary>A circle.</summary>
		Circle = 1,
	}

	/// <summary>Enumerates the shapes of the elements in an image grid list row item.</summary>
	[NoTV, NoMac, iOS (26, 0), MacCatalyst (26, 0)]
	[Native]
	public enum CPListImageRowItemImageGridElementShape : long {
		/// <summary>A rounded rectangle.</summary>
		RoundedRect = 0,
		/// <summary>A circle.</summary>
		Circle = 1,
	}

	/// <summary>Enumerates the reasons a route was recalculated.</summary>
	[NoTV, NoMac, iOS (26, 4), MacCatalyst (26, 4)]
	[Native]
	public enum CPRerouteReason : long {
		/// <summary>The reason is unknown.</summary>
		Unknown = 0,
		/// <summary>The driver missed a turn.</summary>
		MissedTurn,
		/// <summary>The route was recalculated because the navigation app went offline or came back online.</summary>
		Offline,
		/// <summary>A different route was chosen.</summary>
		AlternateRoute,
		/// <summary>A waypoint of the route was changed.</summary>
		WaypointModified,
		/// <summary>The route was changed because something required it, such as a road closure.</summary>
		Mandated,
	}

	/// <summary>Enumerates where the current route comes from.</summary>
	[NoTV, NoMac, iOS (26, 4), MacCatalyst (26, 4)]
	[Native]
	public enum CPRouteSource : ulong {
		/// <summary>There's no active route.</summary>
		Inactive = 0,
		/// <summary>The route is on the iOS device and hasn't been changed.</summary>
		IOSUnchanged = 1,
		/// <summary>The route on the iOS device was modified.</summary>
		IOSRouteModified = 2,
		/// <summary>The destinations of the route on the iOS device were modified.</summary>
		IOSRouteDestinationsModified = 3,
		/// <summary>Only the destinations are known from the iOS device.</summary>
		IOSDestinationsOnly = 4,
		/// <summary>The route comes from the vehicle.</summary>
		Vehicle = 5,
	}

	/// <summary>Enumerates how an overlay is aligned over an image.</summary>
	[NoTV, NoMac, iOS (26, 4), MacCatalyst (26, 4)]
	[Native]
	public enum CPImageOverlayAlignment : long {
		/// <summary>Aligned to the leading edge.</summary>
		Leading,
		/// <summary>Aligned to the center.</summary>
		Center,
		/// <summary>Aligned to the trailing edge.</summary>
		Trailing,
	}

	/// <summary>Enumerates how the playback of a list item is presented.</summary>
	[NoTV, NoMac, iOS (26, 4), MacCatalyst (26, 4)]
	[Native]
	public enum CPPlaybackPresentation : long {
		/// <summary>No playback presentation.</summary>
		None = 0,
		/// <summary>The playback is presented as audio.</summary>
		Audio,
		/// <summary>The playback is presented as video.</summary>
		Video,
	}

	/// <summary>Enumerates the playback actions that can be offered for a list item.</summary>
	[NoTV, NoMac, iOS (26, 4), MacCatalyst (26, 4)]
	[Native]
	public enum CPPlaybackAction : long {
		/// <summary>No action.</summary>
		None = 0,
		/// <summary>Start playback.</summary>
		Play,
		/// <summary>Pause playback.</summary>
		Pause,
		/// <summary>Play again from the beginning.</summary>
		Replay,
	}

	/// <summary>Enumerates the connector types of an electric vehicle charging station.</summary>
	[NoTV, NoMac, NoMacCatalyst, iOS (27, 0)]
	[Native]
	public enum CPChargingStationConnectionConnector : long {
		/// <summary>A Combined Charging System (CCS) Type 1 connector.</summary>
		Ccs1,
		/// <summary>A Combined Charging System (CCS) Type 2 connector.</summary>
		Ccs2,
		/// <summary>An SAE J1772 connector.</summary>
		J1772,
		/// <summary>A CHAdeMO connector.</summary>
		ChaDeMo,
		/// <summary>A Mennekes (IEC 62196 Type 2) connector.</summary>
		Mennekes,
		/// <summary>A GB/T DC (fast charging) connector.</summary>
		Gbtdc,
		/// <summary>A GB/T AC connector.</summary>
		Gbtac,
		/// <summary>A North American Charging Standard (NACS) DC connector.</summary>
		NacsDC,
		/// <summary>A North American Charging Standard (NACS) AC connector.</summary>
		NacsAC,
	}
}
