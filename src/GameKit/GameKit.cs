//
// GameKit.cs: This file describes the API that the generator will produce for GameKit
//
// Authors:
//   Miguel de Icaza
//   Marek Safar (marek.safar@gmail.com)
//
// Copyright 2009, Novell, Inc.
// Copyright 2012-2014 Xamarin Inc. All rights reserved
//

using CoreFoundation;

#nullable enable

namespace GameKit {

	// NSUInteger -> GKPeerPickerController.h
	/// <summary>An enumeration whose values specify the types of peer-to-peer connections the peer picker can offer.</summary>
	[NoMac]
	[NoTV]
	[Deprecated (PlatformName.iOS, 7, 0)]
	[MacCatalyst (13, 1)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1)]
	[Native]
	public enum GKPeerPickerConnectionType : ulong {
		/// <summary>An online (internet) connection.</summary>
		Online = 1 << 0,
		/// <summary>A nearby (Bluetooth) connection.</summary>
		Nearby = 1 << 1,
	}

	// untyped enum -> GKPublicConstants.h
	/// <summary>Errors returned by the GKVoiceChatService.</summary>
	[NoMac]
	[Deprecated (PlatformName.iOS, 7, 0)]
	[Deprecated (PlatformName.TvOS, 9, 0)]
	[MacCatalyst (13, 1)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1)]
	[ErrorDomain ("GKVoiceChatServiceErrorDomain")]
	public enum GKVoiceChatServiceError {
		/// <summary>An internal error occurred.</summary>
		Internal = 32000,
		/// <summary>Remote packets stopped.</summary>
		NoRemotePackets = 32001,
		/// <summary>The client was unable to connect to the service.</summary>
		UnableToConnect = 32002,
		/// <summary>The remote participant ended the voice chat.</summary>
		RemoteParticipantHangup = 32003,
		/// <summary>The call ID was not valid.</summary>
		InvalidCallID = 32004,
		/// <summary>The service cannot access audio hardware.</summary>
		AudioUnavailable = 32005,
		/// <summary>The client was not initialized.</summary>
		UninitializedClient = 32006,
		/// <summary>The client is missing a required method.</summary>
		ClientMissingRequiredMethods = 32007,
		/// <summary>The remote participant was already in a voice chat.</summary>
		RemoteParticipantBusy = 32008,
		/// <summary>The remote participant cancelled the call before it started.</summary>
		RemoteParticipantCancelled = 32009,
		/// <summary>An invalid response was received from the remote participant.</summary>
		RemoteParticipantResponseInvalid = 32010,
		/// <summary>The remote participant did not accept the invitation.</summary>
		RemoteParticipantDeclinedInvite = 32011,
		/// <summary>The specified method was not valid when it was called.</summary>
		MethodCurrentlyInvalid = 32012,
		/// <summary>The network could not be accessed.</summary>
		NetworkConfiguration = 32013,
		/// <summary>The remote client version was not supported.</summary>
		UnsupportedRemoteVersion = 32014,
		/// <summary>The client is out of memory.</summary>
		OutOfMemory = 32015,
		/// <summary>A parameter was not valid.</summary>
		InvalidParameter = 32016,
	}

	// untyped enum -> GKPublicConstants.h
	/// <summary>An enumeration that allows data transmission to trade off speed for reliability.</summary>
	/// <seealso cref="GameKit.GKMatchSendDataMode" />
	[Deprecated (PlatformName.iOS, 7, 0)]
	[Deprecated (PlatformName.TvOS, 9, 0)]
	[Deprecated (PlatformName.MacOSX, 10, 10)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1)]
	public enum GKSendDataMode {
		/// <summary>Slower, but rebroadcast until received. Reliable data is guaranteed to arrive in order of transmission.</summary>
		Reliable,
		/// <summary>Fast, but not guaranteed to arrive and may arrive out of order.</summary>
		Unreliable,
	}

	// untyped enum -> GKPublicConstants.h
	/// <summary>The session mode.</summary>
	[Deprecated (PlatformName.iOS, 7, 0)]
	[Deprecated (PlatformName.TvOS, 9, 0)]
	[Deprecated (PlatformName.MacOSX, 10, 10)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1)]
	public enum GKSessionMode {
		/// <summary>Acting as a server.</summary>
		Server,
		/// <summary>Acting as a client.</summary>
		Client,
		/// <summary>Acting as a peer.</summary>
		Peer,
	}

	// untyped enum -> GKPublicConstants.h
	/// <summary>An enumeration whose values specify the state of a peer-to-peer connection.</summary>
	/// <seealso cref="GameKit.GKSession.PeersWithConnectionState(GameKit.GKPeerConnectionState)" />
	/// <seealso cref="GameKit.GKSessionDelegate.PeerChangedState(GameKit.GKSession,System.String,GameKit.GKPeerConnectionState)" />
	[Deprecated (PlatformName.iOS, 7, 0)]
	[Deprecated (PlatformName.TvOS, 9, 0)]
	[Deprecated (PlatformName.MacOSX, 10, 10)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1)]
	public enum GKPeerConnectionState {
		/// <summary>The peer isn't connected to the session, but is available to connect to.</summary>
		Available,
		/// <summary>The peer is no longer available.</summary>
		Unavailable,
		/// <summary>The peer is connected to the session.</summary>
		Connected,
		/// <summary>The peer disconnected from the session.</summary>
		Disconnected,
		/// <summary>The peer is waiting for the connection request to be accepted or denied.</summary>
		Connecting,
		/// <summary>The peer is connected to the session through a relay.</summary>
		ConnectedRelay = 5,
	}

	// NSInteger -> GKLeaderboard.h
	/// <summary>An enumeration whose values specify the amount of time to which a player's best score is restricted.</summary>
	[Native]
	public enum GKLeaderboardTimeScope : long {
		/// <summary>Only scores from the past 24 hours.</summary>
		Today,
		/// <summary>Only scores from the past week.</summary>
		Week,
		/// <summary>All scores.</summary>
		AllTime,
	}

	// NSInteger -> GKLeaderboard.h
	/// <summary>An enumeration whose values specify whether a <see cref="GameKit.GKLeaderboard" /> should display global results or only for friends.</summary>
	[Native]
	public enum GKLeaderboardPlayerScope : long {
		/// <summary>Scores from all players.</summary>
		Global,
		/// <summary>Only scores from the local player's friends.</summary>
		FriendsOnly,
	}

	// NSInteger -> GKError.h
	/// <summary>An enumeration whose values specify Game Kit errors.</summary>
	[Native ("GKErrorCode")]
	[ErrorDomain ("GKErrorDomain")]
	public enum GKError : long {
		/// <summary>No error occurred.</summary>
		None = 0,
		/// <summary>An unknown error occurred.</summary>
		Unknown = 1,
		/// <summary>The user cancelled the operation.</summary>
		Cancelled,
		/// <summary>There was an error in communicating with the game server.</summary>
		CommunicationsFailure,
		/// <summary>The user denied an operation.</summary>
		UserDenied,
		/// <summary>The user name or password was invalid.</summary>
		InvalidCredentials,
		/// <summary>The player is not authenticated.</summary>
		NotAuthenticated,
		/// <summary>The player is authenticating.</summary>
		AuthenticationInProgress,
		/// <summary>The in-game representation of a player was invalid.</summary>
		InvalidPlayer,
		/// <summary>The score is not set.</summary>
		ScoreNotSet,
		/// <summary>The requested item or service is blocked.</summary>
		ParentalControlsBlocked,
		/// <summary>The player's status message is longer than allowed.</summary>
		PlayerStatusExceedsMaximumLength,
		/// <summary>The player's status message is not valid.</summary>
		PlayerStatusInvalid,
		/// <summary>The match request is logically impossible.</summary>
		MatchRequestInvalid = 13,
		/// <summary>The player is not old enough to access the item or service.</summary>
		Underage,
		/// <summary>The game center did not recognize the app or game. This can be caused by an invalid bundle identifier.</summary>
		GameUnrecognized,
		/// <summary>The Game Center is not supported by the device.</summary>
		NotSupported,
		/// <summary>A parameter was incorrect or miscategorized.</summary>
		InvalidParameter,
		/// <summary>There was a connection from an unexpected player.</summary>
		UnexpectedConnection,
		/// <summary>The challenge was invalid.</summary>
		ChallengeInvalid = 19,
		/// <summary>The match data was too large.</summary>
		TurnBasedMatchDataTooLarge,
		/// <summary>The maximum number of sessions was reached before the operation was requested.</summary>
		TurnBasedTooManySessions,
		/// <summary>The in-game representation of a player in a turn-based game was invalid.</summary>
		TurnBasedInvalidParticipant,
		/// <summary>An attempt was made to play out of turn.</summary>
		TurnBasedInvalidTurn,
		/// <summary>The session for a turn-based game was in an invalid state.</summary>
		TurnBasedInvalidState,
		/// <summary>The receiver is not currently receiving invitations.</summary>
		InvitationsDisabled = 25, // iOS 7.0
		/// <summary>The player's photo could not be retrieved.</summary>
		PlayerPhotoFailure = 26,  // iOS 8.0
		/// <summary>The iCloud container was unavailable.</summary>
		UbiquityContainerUnavailable = 27, // iOS 8.0
		/// <summary>The match is not connected.</summary>
		MatchNotConnected = 28,
		/// <summary>The session request was not valid.</summary>
		GameSessionRequestInvalid = 29,
		/// <summary>The operation is restricted to automatch only.</summary>
		RestrictedToAutomatch = 30,
		/// <summary>The API isn't available.</summary>
		ApiNotAvailable = 31,
		/// <summary>The operation isn't authorized.</summary>
		NotAuthorized = 32,
		/// <summary>The connection timed out.</summary>
		ConnectionTimeout = 33,
		/// <summary>The API is obsolete.</summary>
		ApiObsolete = 34,
		/// <summary>iCloud is unavailable.</summary>
		ICloudUnavailable = 35,
		/// <summary>Game Center is unavailable because the device is in Lockdown Mode.</summary>
		LockdownMode = 36,
		/// <summary>The operation isn't available because the app is unlisted.</summary>
		AppUnlisted = 37,
		/// <summary>The operation isn't available in debug mode.</summary>
		DebugMode = 38,
		/// <summary>The app's <c>Info.plist</c> doesn't have the <c>NSGKFriendListUsageDescription</c> key, which is required to access the friends list.</summary>
		FriendListDescriptionMissing = 100,
		/// <summary>Access to the friends list is restricted, for example by parental controls.</summary>
		FriendListRestricted = 101,
		/// <summary>The player denied access to the friends list.</summary>
		FriendListDenied = 102,
		/// <summary>Friend requests aren't available.</summary>
		FriendRequestNotAvailable = 103,
	}

	/// <summary>An enumeration whose values specify whether a player is connected to a <see cref="GameKit.GKGameSession" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum GKConnectionState : long {
		/// <summary>The player isn't connected.</summary>
		NotConnected,
		/// <summary>The player is connected.</summary>
		Connected,
	}

	/// <summary>An enumeration whose values specify how data is sent to the players of a <see cref="GameKit.GKGameSession" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum GKTransportType : long {
		/// <summary>The data is sent quickly, but may not arrive, or may arrive out of order.</summary>
		Unreliable,
		/// <summary>The data is sent until it's received, and it's guaranteed to arrive in the order it was sent.</summary>
		Reliable,
	}

	/// <summary>An enumeration whose values specify errors relating to <see cref="GameKit.GKGameSession" />.</summary>
	[Deprecated (PlatformName.MacOSX, 10, 14)]
	[Deprecated (PlatformName.TvOS, 12, 0)]
	[Deprecated (PlatformName.iOS, 12, 0)]
	[Native]
	[Deprecated (PlatformName.MacCatalyst, 13, 1)]
	[ErrorDomain ("GKGameSessionErrorDomain")]
	public enum GKGameSessionErrorCode : long {
		/// <summary>An unknown error occurred.</summary>
		Unknown = 1,
		/// <summary>The player isn't authenticated.</summary>
		NotAuthenticated = 2,
		/// <summary>The session was changed by another player at the same time.</summary>
		SessionConflict = 3,
		/// <summary>The session isn't shared.</summary>
		SessionNotShared = 4,
		/// <summary>The user cancelled the connection.</summary>
		ConnectionCancelledByUser = 5,
		/// <summary>The connection failed.</summary>
		ConnectionFailed = 6,
		/// <summary>The session already has the maximum number of connected players.</summary>
		SessionHasMaxConnectedPlayers = 7,
		/// <summary>The data couldn't be sent because the player isn't connected.</summary>
		SendDataNotConnected = 8,
		/// <summary>The data couldn't be sent because there are no recipients.</summary>
		SendDataNoRecipients = 9,
		/// <summary>The data couldn't be sent because the recipients aren't reachable.</summary>
		SendDataNotReachable = 10,
		/// <summary>The data couldn't be sent because the send rate limit was reached.</summary>
		SendRateLimitReached = 11,
		/// <summary>The iCloud container is invalid.</summary>
		BadContainer = 12,
		/// <summary>The iCloud storage quota was exceeded.</summary>
		CloudQuotaExceeded = 13,
		/// <summary>A network error occurred.</summary>
		NetworkFailure = 14,
		/// <summary>iCloud Drive is disabled.</summary>
		CloudDriveDisabled = 15,
		/// <summary>The session is invalid.</summary>
		InvalidSession = 16,
	}

	// NSInteger -> GKMatch.h
	/// <summary>An enumeration that allows data transmission to trade off speed for reliability.</summary>
	/// <seealso cref="GameKit.GKSendDataMode" />
	[Deprecated (PlatformName.iOS, 7, 0)]
	[Deprecated (PlatformName.TvOS, 9, 0)]
	[Deprecated (PlatformName.MacOSX, 10, 10)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1)]
	[Native]
	public enum GKMatchSendDataMode : long {
		/// <summary>Slower, but rebroadcast until received. Reliable data is guaranteed to arrive in order of transmission.</summary>
		///         <altmember cref="GameKit.GKSendDataMode" />
		Reliable,
		/// <summary>Fast, but not guaranteed to arrive and may arrive out of order.</summary>
		Unreliable,
	}

	// NSInteger -> GKMatch.h
	/// <summary>An enumeration whose values specify the connection state of a <see cref="GameKit.GKPlayer" />.</summary>
	[Native]
	public enum GKPlayerConnectionState : long {
		/// <summary>The connection state is unknown.</summary>
		Unknown,
		/// <summary>The player is connected to the match.</summary>
		Connected,
		/// <summary>The player disconnected from the match.</summary>
		Disconnected,
	}

	// NSInteger -> GKVoiceChat.h
	/// <summary>An enumeration whose values specify the state of a <see cref="GameKit.GKVoiceChat" /> channel. (See <see cref="GameKit.GKPlayerStateUpdateHandler" />.)</summary>
	[Deprecated (PlatformName.iOS, 18, 0, message: "No longer supported.")]
	[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "No longer supported.")]
	[Deprecated (PlatformName.TvOS, 18, 0, message: "No longer supported.")]
	[Deprecated (PlatformName.MacOSX, 15, 0, message: "No longer supported.")]
	[Native]
	public enum GKVoiceChatPlayerState : long {
		/// <summary>The player connected to the voice chat.</summary>
		Connected,
		/// <summary>The player disconnected from the voice chat.</summary>
		Disconnected,
		/// <summary>The player started speaking.</summary>
		Speaking,
		/// <summary>The player stopped speaking.</summary>
		Silent,
		/// <summary>The player is connecting to the voice chat.</summary>
		Connecting,
	}

	// NSInteger -> GKPlayer.h
	/// <summary>An enumeration whose values specify the size of a photo being loaded by <see cref="GameKit.GKPlayer.LoadPhoto(GameKit.GKPhotoSize,GameKit.GKPlayerPhotoLoaded)" />.</summary>
	[Native]
	public enum GKPhotoSize : long {
		/// <summary>A small photo, suitable for a thumbnail.</summary>
		Small,
		/// <summary>A normal-sized photo.</summary>
		Normal,
	}

	// NSInteger -> GKTurnBasedMatch.h
	/// <summary>An enumeration whose values specify the status of a turn-based match. (See <see cref="GameKit.GKTurnBasedMatch.Status" />.)</summary>
	[Native]
	public enum GKTurnBasedMatchStatus : long {
		/// <summary>The status is unknown.</summary>
		Unknown,
		/// <summary>The match is in progress.</summary>
		Open,
		/// <summary>The match has ended.</summary>
		Ended,
		/// <summary>The match is still looking for players.</summary>
		Matching,
	}

	// NSInteger -> GKTurnBasedMatch.h
	/// <summary>An enumeration whose values specify the status of turn-based participants. (See <see cref="GameKit.GKTurnBasedParticipant.Status" />.)</summary>
	[Native]
	public enum GKTurnBasedParticipantStatus : long {
		/// <summary>The status is unknown.</summary>
		Unknown,
		/// <summary>The participant was invited, but hasn't responded yet.</summary>
		Invited,
		/// <summary>The participant declined the invitation.</summary>
		Declined,
		/// <summary>The participant is waiting to be matched.</summary>
		Matching,
		/// <summary>The participant is active in the match.</summary>
		Active,
		/// <summary>The participant is done with the match.</summary>
		Done,
	}

	// NSInteger -> GKTurnBasedMatch.h
	/// <summary>An enumeration whose values specify valid outcomes of turn-based matches.</summary>
	[Native]
	public enum GKTurnBasedMatchOutcome : long {
		/// <summary>The participant isn't done with the match yet.</summary>
		None,
		/// <summary>The participant quit.</summary>
		Quit,
		/// <summary>The participant won.</summary>
		Won,
		/// <summary>The participant lost.</summary>
		Lost,
		/// <summary>The participant tied.</summary>
		Tied,
		/// <summary>The match ended because the time ran out.</summary>
		TimeExpired,
		/// <summary>The participant finished first.</summary>
		First,
		/// <summary>The participant finished second.</summary>
		Second,
		/// <summary>The participant finished third.</summary>
		Third,
		/// <summary>The participant finished fourth.</summary>
		Fourth,
		/// <summary>A mask for the range of values the app can use for custom outcomes.</summary>
		CustomRange = 0xff0000,
	}

	// NSInteger -> GKChallenge.h
	/// <summary>An enumeration whose values specify the states of a <see cref="GameKit.GKChallenge" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum GKChallengeState : long {
		/// <summary>The challenge is invalid.</summary>
		Invalid = 0,
		/// <summary>The challenge was issued, but it hasn't been completed or declined yet.</summary>
		Pending,
		/// <summary>The receiving player completed the challenge.</summary>
		Completed,
		/// <summary>The receiving player declined the challenge.</summary>
		Declined,
	}

	// NSInteger -> GKGameCenterViewController.h
	/// <summary>An enumeration whose values specify the current <see cref="GameKit.GKGameCenterViewController.ViewState" /> of a <see cref="GameKit.GKGameCenterViewController" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum GKGameCenterViewControllerState : long {
		/// <summary>Show the default content.</summary>
		Default = -1,
		/// <summary>Show the leaderboards.</summary>
		Leaderboards,
		/// <summary>Show the achievements.</summary>
		Achievements,
		/// <summary>Show the challenges.</summary>
		Challenges,
		/// <summary>Show the local player's profile.</summary>
		[iOS (14, 0)]
		[TV (14, 0)]
		[MacCatalyst (14, 0)]
		LocalPlayerProfile = 3,
		/// <summary>Show the Game Center dashboard.</summary>
		[iOS (14, 0)]
		[TV (14, 0)]
		[MacCatalyst (14, 0)]
		Dashboard = 4,
		/// <summary>Show the local player's friends list.</summary>
		[iOS (15, 0)]
		[MacCatalyst (15, 0)]
		[TV (15, 0)]
		LocalPlayerFriendsList = 5,
	}

	// NSInteger -> GKMatchmaker.h
	/// <summary>An enumeration whose values specify the possible responses of a remote player to a <see cref="GameKit.GKInvite" />.</summary>
	[Native]
	[Deprecated (PlatformName.iOS, 18, 4, message: "Use 'GKInviteRecipientResponse' instead.")]
	[Deprecated (PlatformName.MacOSX, 15, 4, message: "Use 'GKInviteRecipientResponse' instead.")]
	[Deprecated (PlatformName.TvOS, 18, 4, message: "Use 'GKInviteRecipientResponse' instead.")]
	[Deprecated (PlatformName.MacCatalyst, 18, 4, message: "Use 'GKInviteRecipientResponse' instead.")]
	public enum GKInviteeResponse : long {
		/// <summary>The player accepted the invitation.</summary>
		Accepted = 0,
		/// <summary>The player declined the invitation.</summary>
		Declined = 1,
		/// <summary>The invitation failed.</summary>
		Failed = 2,
		/// <summary>The player's version of the game isn't compatible with the host's version.</summary>
		Incompatible = 3,
		/// <summary>The player couldn't be reached.</summary>
		UnableToConnect = 4,
		/// <summary>The player didn't respond to the invitation.</summary>
		NoAnswer = 5,
	}

	// NSUInteger -> GKMatchmaker.h
	/// <summary>An enumeration whose values specify the form of a match.</summary>
	[Native]
	public enum GKMatchType : ulong {
		/// <summary>A real-time match where the players connect directly to each other.</summary>
		PeerToPeer,
		/// <summary>A real-time match where the players connect to the game's own server.</summary>
		Hosted,
		/// <summary>A turn-based match.</summary>
		TurnBased,
	}

	// uint8_t -> GKTurnBasedMatch.h
	/// <summary>Enumerates the status of an exchange in a turn-based match.</summary>
	public enum GKTurnBasedExchangeStatus : sbyte {
		/// <summary>The status is unknown.</summary>
		Unknown,
		/// <summary>The exchange is in progress.</summary>
		Active,
		/// <summary>All the recipients responded to the exchange, or the exchange timed out.</summary>
		Complete,
		/// <summary>The exchange was resolved and its data was saved to the match.</summary>
		Resolved,
		/// <summary>The exchange was canceled.</summary>
		Canceled,
	}

	/// <summary>Enumerates responses to game play invitations.</summary>
	/// <remarks>To be added.</remarks>
	[Native]
	public enum GKInviteRecipientResponse : long {
		/// <summary>The recipient accepted.</summary>
		Accepted = 0,
		/// <summary>The recipient declined.</summary>
		Declined = 1,
		/// <summary>The request failed.</summary>
		Failed = 2,
		/// <summary>The versions of the game that are owned by the host and recipient are incompatible.</summary>
		Incompatible = 3,
		/// <summary>To be added.</summary>
		UnableToConnect = 4,
		/// <summary>The recipient did not answer.</summary>
		NoAnswer = 5,
	}

	/// <summary>Enumerates the locations of the Game Center access point on the screen.</summary>
	[TV (14, 0)]
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum GKAccessPointLocation : long {
		/// <summary>The top leading corner.</summary>
		TopLeading,
		/// <summary>The top trailing corner.</summary>
		TopTrailing,
		/// <summary>The bottom leading corner.</summary>
		BottomLeading,
		/// <summary>The bottom trailing corner.</summary>
		BottomTrailing,
	}

	/// <summary>Enumerates the types of a leaderboard.</summary>
	[TV (14, 0)]
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum GKLeaderboardType : long {
		/// <summary>A leaderboard that doesn't reset.</summary>
		Classic,
		/// <summary>A leaderboard that resets on a regular schedule.</summary>
		Recurring,
	}

	/// <summary>Enumerates the modes used to find players for a match.</summary>
	[TV (14, 0)]
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum GKMatchmakingMode : long {
		/// <summary>Finds players using all available methods.</summary>
		Default = 0,
		/// <summary>Finds nearby players only.</summary>
		NearbyOnly = 1,
		/// <summary>Finds players using automatch only.</summary>
		AutomatchOnly = 2,
		/// <summary>Finds players using invitations only.</summary>
		[TV (15, 0)]
		[iOS (15, 0)]
		[MacCatalyst (15, 0)]
		InviteOnly = 3,
	}

	/// <summary>Enumerates the status of the authorization to access the friends of the local player.</summary>
	[TV (14, 5)]
	[iOS (14, 5)]
	[MacCatalyst (14, 5)]
	[Native]
	public enum GKFriendsAuthorizationStatus : long {
		/// <summary>The user hasn't been asked yet.</summary>
		NotDetermined = 0,
		/// <summary>Access is restricted, for example by parental controls.</summary>
		Restricted,
		/// <summary>The user denied access.</summary>
		Denied,
		/// <summary>The user authorized access.</summary>
		Authorized,
	}
}
