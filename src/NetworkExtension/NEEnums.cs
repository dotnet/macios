
namespace NetworkExtension {

	/// <summary>Enumeration of error conditions relating to the VPN configuration.</summary>
	[MacCatalyst (13, 1)]
	[ErrorDomain ("NEVPNErrorDomain")]
	[Native]
	public enum NEVpnError : long {
		/// <summary>The VPN configuration was not valid.</summary>
		ConfigurationInvalid = 1,
		/// <summary>The VPN configuration was not enabled.</summary>
		ConfigurationDisabled = 2,
		/// <summary>The VPN connection failed.</summary>
		ConnectionFailed = 3,
		/// <summary>The VPN configuration was updated by another process after it was loaded.</summary>
		ConfigurationStale = 4,
		/// <summary>The VPN configuration could either not be read from or written to.</summary>
		ConfigurationReadWriteFailed = 5,
		/// <summary>The VPN configuration was not recognized.</summary>
		ConfigurationUnknown = 6,
	}

	/// <summary>Enumerates the state of a VPN connection.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum NEVpnStatus : long {
		/// <summary>The VPN configuration is invalid or disabled.</summary>
		Invalid = 0,
		/// <summary>The VPN is disconnected.</summary>
		Disconnected = 1,
		/// <summary>The VPN is in the process of attempting to connect.</summary>
		Connecting = 2,
		/// <summary>The VPN is connected.</summary>
		Connected = 3,
		/// <summary>The VPN is in the process of reconnecting.</summary>
		Reasserting = 4,
		/// <summary>The VPN is in the process of attempting to disconnect.</summary>
		Disconnecting = 5,
	}

	/// <summary>Enumerates supported techniques for authenticating Internet Key Exchange.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum NEVpnIkeAuthenticationMethod : long {
		/// <summary>In IKEv2, supports extended authentication if <see cref="NetworkExtension.NEVpnProtocolIpSec.UseExtendedAuthentication" /> is <see langword="true" />.</summary>
		None = 0,
		/// <summary>A certificate and private key.</summary>
		Certificate = 1,
		/// <summary>A shared secret is used for authentication.</summary>
		SharedSecret = 2,
	}

	/// <summary>Enumerates the algorithms that can be used for <see cref="NetworkExtension.NEVpnIke2SecurityAssociationParameters.EncryptionAlgorithm" />.</summary>
	[MacCatalyst (13, 1)]
	[Native ("NEVPNIKEv2EncryptionAlgorithm")]
	public enum NEVpnIke2EncryptionAlgorithm : long {
		/// <summary>Data Encryption Standard (DES).</summary>
		[NoTV]
		[Deprecated (PlatformName.iOS, 26, 0, "Not supported anymore.")]
		[Deprecated (PlatformName.MacOSX, 26, 0, "Not supported anymore.")]
		[Deprecated (PlatformName.MacCatalyst, 26, 0, "Not supported anymore.")]
		DES = 1,
		/// <summary>Triple Data Encryption Algorithm (3DES).</summary>
		[NoTV]
		[Deprecated (PlatformName.iOS, 26, 0, "Not supported anymore.")]
		[Deprecated (PlatformName.MacOSX, 26, 0, "Not supported anymore.")]
		[Deprecated (PlatformName.MacCatalyst, 26, 0, "Not supported anymore.")]
		TripleDES = 2,
		/// <summary>Advanced Encryption Standard with a 128-bit key (AES-128).</summary>
		AES128 = 3,
		/// <summary>Advanced Encryption Standard with a 256-bit key (AES-256).</summary>
		AES256 = 4,
		/// <summary>AES-128 in Galois/Counter Mode (AES-128-GCM).</summary>
		[MacCatalyst (13, 1)]
		AES128GCM = 5,
		/// <summary>AES-256 in Galois/Counter Mode (AES-256-GCM).</summary>
		[MacCatalyst (13, 1)]
		AES256GCM = 6,
		/// <summary>ChaCha20 with Poly1305 authentication (ChaCha20-Poly1305).</summary>
		[MacCatalyst (13, 1)]
		ChaCha20Poly1305 = 7,
	}

	/// <summary>Enumerates the valid integrity algorithms for <see cref="NetworkExtension.NEVpnIke2SecurityAssociationParameters.IntegrityAlgorithm" />.</summary>
	[MacCatalyst (13, 1)]
	[Native ("NEVPNIKEv2IntegrityAlgorithm")]
	public enum NEVpnIke2IntegrityAlgorithm : long {
		/// <summary>Indicates the SHA-1 96-bit algorithm.</summary>
		[NoTV]
		[Deprecated (PlatformName.iOS, 26, 0, "Not supported anymore.")]
		[Deprecated (PlatformName.MacOSX, 26, 0, "Not supported anymore.")]
		[Deprecated (PlatformName.MacCatalyst, 26, 0, "Not supported anymore.")]
		SHA96 = 1,
		/// <summary>Indicates the SHA-1 160-bit algorithm.</summary>
		[NoTV]
		[Deprecated (PlatformName.iOS, 26, 0, "Not supported anymore.")]
		[Deprecated (PlatformName.MacOSX, 26, 0, "Not supported anymore.")]
		[Deprecated (PlatformName.MacCatalyst, 26, 0, "Not supported anymore.")]
		SHA160 = 2,
		/// <summary>Indicates the SHA-2 256-bit algorithm.</summary>
		SHA256 = 3,
		/// <summary>Indicates the SHA-2 384-bit algorithm.</summary>
		SHA384 = 4,
		/// <summary>Indicates the SHA-2 512-bit algorithm.</summary>
		SHA512 = 5,
	}

	/// <summary>Enumerates the frequencies with which the connection attempts to detect dead peers.</summary>
	[MacCatalyst (13, 1)]
	[Native ("NEVPNIKEv2DeadPeerDetectionRate")]
	public enum NEVpnIke2DeadPeerDetectionRate : long {
		/// <summary>Don't run dead peer detection.</summary>
		None = 0,
		/// <summary>Run dead peer detection every 30 minutes. If the peer doesn't respond, retry 5 times at 1-second intervals before considering the peer dead.</summary>
		Low = 1,
		/// <summary>Run dead peer detection every 10 minutes. If the peer doesn't respond, retry 5 times at 1-second intervals before considering the peer dead.</summary>
		Medium = 2,
		/// <summary>Run dead peer detection every minute. If the peer doesn't respond, retry 5 times at 1-second intervals before considering the peer dead.</summary>
		High = 3,
	}

	/// <summary>Enumeration of Diffie Hellman groups, which determine encryption strength.</summary>
	[MacCatalyst (13, 1)]
	[Native ("NEVPNIKEv2DiffieHellmanGroup")]
	public enum NEVpnIke2DiffieHellman : long {
		/// <summary>Group 0, which isn't a valid Diffie-Hellman group.</summary>
		Invalid = 0,
		/// <summary>Group 0, which isn't a valid Diffie-Hellman group. This is the same as <see cref="Invalid" />.</summary>
		Group0 = Invalid,
		/// <summary>Diffie-Hellman group 1 (768-bit MODP).</summary>
		[NoTV]
		[Deprecated (PlatformName.iOS, 26, 0, "Groups less than 14 are not supported anymore.")]
		[Deprecated (PlatformName.MacOSX, 26, 0, "Groups less than 14 are not supported anymore.")]
		[Deprecated (PlatformName.MacCatalyst, 26, 0, "Groups less than 14 are not supported anymore.")]
		Group1 = 1,
		/// <summary>Diffie-Hellman group 2 (1024-bit MODP).</summary>
		[NoTV]
		[Deprecated (PlatformName.iOS, 26, 0, "Groups less than 14 are not supported anymore.")]
		[Deprecated (PlatformName.MacOSX, 26, 0, "Groups less than 14 are not supported anymore.")]
		[Deprecated (PlatformName.MacCatalyst, 26, 0, "Groups less than 14 are not supported anymore.")]
		Group2 = 2,
		/// <summary>Diffie-Hellman group 5 (1536-bit MODP).</summary>
		[NoTV]
		[Deprecated (PlatformName.iOS, 26, 0, "Groups less than 14 are not supported anymore.")]
		[Deprecated (PlatformName.MacOSX, 26, 0, "Groups less than 14 are not supported anymore.")]
		[Deprecated (PlatformName.MacCatalyst, 26, 0, "Groups less than 14 are not supported anymore.")]
		Group5 = 5,
		/// <summary>Diffie-Hellman group 14 (2048-bit MODP).</summary>
		Group14 = 14,
		/// <summary>Diffie-Hellman group 15 (3072-bit MODP).</summary>
		Group15 = 15,
		/// <summary>Diffie-Hellman group 16 (4096-bit MODP).</summary>
		Group16 = 16,
		/// <summary>Diffie-Hellman group 17 (6144-bit MODP).</summary>
		Group17 = 17,
		/// <summary>Diffie-Hellman group 18 (8192-bit MODP).</summary>
		Group18 = 18,
		/// <summary>Diffie-Hellman group 19 (256-bit random ECP).</summary>
		Group19 = 19,
		/// <summary>Diffie-Hellman group 20 (384-bit random ECP).</summary>
		Group20 = 20,
		/// <summary>Diffie-Hellman group 21 (521-bit random ECP).</summary>
		Group21 = 21,
		/// <summary>Diffie-Hellman group 31 (Curve25519).</summary>
		[MacCatalyst (13, 1)]
		Group31 = 31,
		/// <summary>Diffie-Hellman group 32 (Curve448).</summary>
		[TV (17, 0), iOS (17, 0), MacCatalyst (17, 0)]
		Group32 = 32,
	}

	/// <summary>Enumerates the <see cref="NetworkExtension.NEOnDemandRule.Action" /> values of a <see cref="NetworkExtension.NEOnDemandRule" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum NEOnDemandRuleAction : long {
		/// <summary>Start the VPN connection.</summary>
		Connect = 1,
		/// <summary>Don't start the VPN connection, and disconnect it if it's connected.</summary>
		Disconnect = 2,
		/// <summary>Start the VPN connection after evaluating the destination host against the rule's connection rules.</summary>
		EvaluateConnection = 3,
		/// <summary>Don't start the VPN connection, and leave it in its current state.</summary>
		Ignore = 4,
	}

	/// <summary>Enumerates the valid network interface types.</summary>
	[MacCatalyst (13, 1)]
	[TV (17, 0)]
	[Native]
	public enum NEOnDemandRuleInterfaceType : long {
		/// <summary>Indicates that any interface type should be matched.</summary>
		Any = 0,
		/// <summary>Indicates that ethernet interfaces should be matched.</summary>
		[NoiOS, NoMacCatalyst]
		Ethernet = 1,
		/// <summary>Indicates that Wi-Fi interfaces should be matched.</summary>
		WiFi = 2,
		/// <summary>Indicates that cellular interfaces should be matched.</summary>
		[NoTV, NoMac]
		Cellular = 3,
	}

	/// <summary>Enumerates behavior if the matching host name cannot be resolved.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum NEEvaluateConnectionRuleAction : long {
		/// <summary>Attempts to start the VPN connection if the host name cannot be resolved.</summary>
		ConnectIfNeeded = 1,
		/// <summary>Does not attempt to start the VPN connection.</summary>
		NeverConnect = 2,
	}

	/// <summary>Enumerates the cryptographic algorithm associated with the certificate.</summary>
	[MacCatalyst (13, 1)]
	[Native ("NEVPNIKEv2CertificateType")] // NSInteger
	public enum NEVpnIke2CertificateType : long {
		/// <summary>RSA.</summary>
		RSA = 1,
		/// <summary>ECDSA with the P-256 curve.</summary>
		ECDSA256 = 2,
		/// <summary>ECDSA with the P-384 curve.</summary>
		ECDSA384 = 3,
		/// <summary>ECDSA with the P-521 curve.</summary>
		ECDSA521 = 4,
		/// <summary>EdDSA with the Curve25519 Edwards curve (Ed25519).</summary>
		[NoTV]
		[MacCatalyst (13, 1)]
		Ed25519 = 5,
		/// <summary>RSA-PSS.</summary>
		[TV (17, 0), iOS (17, 0), MacCatalyst (17, 0)]
		Rsapss = 6,
	}

	// in Xcode7 SDK but marked as 8.0
	/// <summary>Enumerates errors associated with <see cref="NetworkExtension.NEFilterManager" />.</summary>
	[NoTV]
	[MacCatalyst (13, 1)]
	[ErrorDomain ("NEFilterErrorDomain")]
	[Native]
	public enum NEFilterManagerError : long {
		/// <summary>No error occurred.</summary>
		None = 0,
		/// <summary>The configuration is invalid.</summary>
		Invalid = 1,
		/// <summary>The configuration is disabled.</summary>
		Disabled = 2,
		/// <summary>Another app or process modified the configuration since it was last loaded.</summary>
		Stale = 3,
		/// <summary>The configuration could not be removed.</summary>
		CannotBeRemoved = 4,
		/// <summary>The app doesn't have permission to perform the operation.</summary>
		ConfigurationPermissionDenied = 5,
		/// <summary>An internal configuration error occurred.</summary>
		ConfigurationInternalError = 6,
	}

	/// <summary>Enumerates network tunnel errors.</summary>
	[MacCatalyst (13, 1)]
	[ErrorDomain ("NETunnelProviderErrorDomain")]
	[Native]
	public enum NETunnelProviderError : long {
		/// <summary>No error occurred.</summary>
		None = 0,
		/// <summary>The tunnel network settings are invalid.</summary>
		Invalid = 1,
		/// <summary>The request to set or clear the tunnel network settings was canceled.</summary>
		Canceled = 2,
		/// <summary>The request to set or clear the tunnel network settings failed.</summary>
		Failed = 3,
	}

	/// <summary>Enumerates <see cref="NetworkExtension.NEAppProxyFlow" /> error codes.</summary>
	[MacCatalyst (13, 1)]
	[ErrorDomain ("NEAppProxyErrorDomain")]
	[Native]
	public enum NEAppProxyFlowError : long {
		/// <summary>No error occurred.</summary>
		None = 0,
		/// <summary>The flow isn't fully open.</summary>
		NotConnected = 1,
		/// <summary>The remote peer reset the flow.</summary>
		PeerReset = 2,
		/// <summary>The remote peer can't be reached.</summary>
		HostUnreachable = 3,
		/// <summary>An invalid argument was passed to a <see cref="NetworkExtension.NEAppProxyFlow" /> method.</summary>
		InvalidArgument = 4,
		/// <summary>The flow was aborted.</summary>
		Aborted = 5,
		/// <summary>The flow was refused.</summary>
		Refused = 6,
		/// <summary>The flow timed out.</summary>
		TimedOut = 7,
		/// <summary>An internal error occurred.</summary>
		Internal = 8,
		// iOS 9.3
		/// <summary>The datagram was too large.</summary>
		DatagramTooLarge = 9,
		/// <summary>A read operation was already pending.</summary>
		ReadAlreadyPending = 10,
	}

	/// <summary>Enumerates reasons that a provider extension has stopped.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum NEProviderStopReason : long {
		/// <summary>An unspecified failure occurred, or no failure occurred.</summary>
		None = 0,
		/// <summary>The user stopped the provider.</summary>
		UserInitiated = 1,
		/// <summary>The provider failed.</summary>
		ProviderFailed = 2,
		/// <summary>The network was unavailable.</summary>
		NoNetworkAvailable = 3,
		/// <summary>The network connectivity changed and the provider could not recover.</summary>
		UnrecoverableNetworkChange = 4,
		/// <summary>The provider was not enabled.</summary>
		ProviderDisabled = 5,
		/// <summary>An authentication operation was canceled.</summary>
		AuthenticationCanceled = 6,
		/// <summary>The network configuration failed.</summary>
		ConfigurationFailed = 7,
		/// <summary>The session timed out.</summary>
		IdleTimeout = 8,
		/// <summary>The network configuration was disabled.</summary>
		ConfigurationDisabled = 9,
		/// <summary>The network configuration was removed.</summary>
		ConfigurationRemoved = 10,
		/// <summary>The configuration was superseded by another.</summary>
		Superseded = 11,
		/// <summary>The user logged off.</summary>
		UserLogout = 12,
		/// <summary>The user changed.</summary>
		UserSwitch = 13,
		/// <summary>The network connection failed.</summary>
		ConnectionFailed = 14,
		/// <summary>The device went to sleep, and the configuration disconnects on sleep.</summary>
		[MacCatalyst (13, 1)]
		Sleep = 15,
		/// <summary>The provider is being updated.</summary>
		[MacCatalyst (13, 1)]
		AppUpdate = 16,
		/// <summary>An internal error occurred in the NetworkExtension framework.</summary>
		[iOS (18, 1), MacCatalyst (18, 1), TV (18, 1), Mac (15, 1)]
		InternalError = 17,
	}

	/// <summary>Enumerates status information about network connection paths.</summary>
	[Deprecated (PlatformName.iOS, 18, 0, message: "Use 'Network.NWPathStatus' instead.")]
	[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "Use 'Network.NWPathStatus' instead.")]
	[Deprecated (PlatformName.MacOSX, 15, 0, message: "Use 'Network.NWPathStatus' instead.")]
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use 'Network.NWPathStatus' instead.")]
	[MacCatalyst (13, 1)]
	[Native]
	public enum NWPathStatus : long {
		/// <summary>Indicates that the path is not valid.</summary>
		Invalid = 0,
		/// <summary>Indicates that the path is ready for use.</summary>
		Satisfied = 1,
		/// <summary>The path cannot be used.</summary>
		Unsatisfied = 2,
		/// <summary>Indicates that the path is able to be used if, for example, a VPN becomes available or cellular data is enabled.</summary>
		Satisfiable = 3,
	}

	/// <summary>Enumerates states that can be encountered while establishing a TCP connection.</summary>
	[Deprecated (PlatformName.iOS, 18, 0, message: "Use 'Network.NWConnectionState' instead.")]
	[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "Use 'Network.NWConnectionState' instead.")]
	[Deprecated (PlatformName.MacOSX, 15, 0, message: "Use 'Network.NWConnectionState' instead.")]
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use 'Network.NWConnectionState' instead.")]
	[MacCatalyst (13, 1)]
	[Native]
	public enum NWTcpConnectionState : long {
		/// <summary>Indicates that the connection is invalid.</summary>
		Invalid = 0,
		/// <summary>Indicates that a connection is being established.</summary>
		Connecting = 1,
		/// <summary>Indicates that better connection conditions are being waited for.</summary>
		Waiting = 2,
		/// <summary>Indicates that the connection is working.</summary>
		Connected = 3,
		/// <summary>Indicates that the connection was active, but was disconnected and that the developer should cancel the connection.</summary>
		Disconnected = 4,
		/// <summary>Indicates that the connection was canceled by the client.</summary>
		Cancelled = 5,
	}

	/// <summary>Enumerates states that can be encountered while establishing a UDP connection.</summary>
	[Deprecated (PlatformName.iOS, 18, 0, message: "Use 'Network.NWConnectionState' instead.")]
	[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "Use 'Network.NWConnectionState' instead.")]
	[Deprecated (PlatformName.MacOSX, 15, 0, message: "Use 'Network.NWConnectionState' instead.")]
	[Deprecated (PlatformName.TvOS, 18, 0, message: "Use 'Network.NWConnectionState' instead.")]
	[MacCatalyst (13, 1)]
	[Native]
	public enum NWUdpSessionState : long {
		/// <summary>Indicates that the session is invalid or hasn't been initialized.</summary>
		Invalid = 0,
		/// <summary>Indicates that the session is waiting for better connection conditions.</summary>
		Waiting = 1,
		/// <summary>Indicates that the session is attempting to resolve a remote endpoint.</summary>
		Preparing = 2,
		/// <summary>Indicate that data may be written and read.</summary>
		Ready = 3,
		/// <summary>Indicates that none of the endpoints can be resolved.</summary>
		Failed = 4,
		/// <summary>Indicates that the session was cancelled.</summary>
		Cancelled = 5,
	}

	/// <summary>Enumerates tunnel routing methods.</summary>
	[NoTV]
	[MacCatalyst (13, 1)]
	[Native]
	public enum NETunnelProviderRoutingMethod : long {
		/// <summary>Indicates that network traffic should be routed according to the destination IP version.</summary>
		DestinationIP = 1,
		/// <summary>Indicates that network traffic should be routed according to the source application IP version.</summary>
		SourceApplication = 2,
		/// <summary>Route network traffic to the tunnel or proxy based on the <see cref="NetworkExtension.NENetworkRule" /> objects that the provider specifies.</summary>
		[NoiOS]
		[NoMacCatalyst]
		NetworkRule = 3,
	}

#if !MONOMAC
	/// <summary>Enumerates commands that can be made to a Hotspot Helper to facilitate registering for Wi-Fi access.</summary>
	[NoTV]
	[NoMac]
	[MacCatalyst (13, 1)]
	[Native]
	public enum NEHotspotHelperCommandType : long {
		/// <summary>No command.</summary>
		None = 0,
		/// <summary>Command to filter scan list.</summary>
		FilterScanList = 1,
		/// <summary>Command to evaluate the network.</summary>
		Evaluate = 2,
		/// <summary>Command to authenticate on the network.</summary>
		Authenticate = 3,
		/// <summary>Command to present a user interface.</summary>
		PresentUI = 4,
		/// <summary>Command to maintain the network connection.</summary>
		Maintain = 5,
		/// <summary>Command to log off.</summary>
		Logoff = 6,
	}

	/// <summary>Enumerates values that describe how likely a Hotspot Helper will be able to handle a network.</summary>
	[NoTV]
	[NoMac]
	[MacCatalyst (13, 1)]
	[Native]
	public enum NEHotspotHelperConfidence : long {
		/// <summary>Indicates the inability to cope.</summary>
		None = 0,
		/// <summary>Indicates low confidence.</summary>
		Low = 1,
		/// <summary>Indicates high confidence.</summary>
		High = 2,
	}

	/// <summary>Enumerates Hotspot Helper command response results.</summary>
	[NoTV]
	[NoMac]
	[MacCatalyst (13, 1)]
	[Native]
	public enum NEHotspotHelperResult : long {
		/// <summary>The command succeeded.</summary>
		Success = 0,
		/// <summary>The command failed.</summary>
		Failure = 1,
		/// <summary>In response to an "authenticate" command, user interaction is needed.</summary>
		UIRequired = 2,
		/// <summary>The command was not recognized.</summary>
		CommandNotRecognized = 3,
		/// <summary>In response to a "maintain" command, the network requires reauthentication.</summary>
		AuthenticationRequired = 4,
		/// <summary>The network is not supported.</summary>
		UnsupportedNetwork = 5,
		/// <summary>In response to an "authenticate" or "presentUI" command, a temporary failure resulted.</summary>
		TemporaryFailure = 6,
	}
#endif

	/// <summary>Enumerates the errors reported by an app push manager.</summary>
	[NoTV, NoMac, iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	[ErrorDomain ("NEAppPushErrorDomain")]
	public enum NEAppPushManagerError : long {
		/// <summary>The configuration is invalid.</summary>
		ConfigurationInvalid = 1,
		/// <summary>The configuration needs to be loaded.</summary>
		ConfigurationNotLoaded = 2,
		/// <summary>An internal error occurred.</summary>
		InternalError = 3,
		/// <summary>The session isn't active.</summary>
		InactiveSession = 4,
	}

	/// <summary>Enumerates the protocols used to send DNS queries.</summary>
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native ("NEDNSProtocol")]
	public enum NEDnsProtocol : long {
		/// <summary>Unencrypted DNS.</summary>
		Cleartext = 1,
		/// <summary>DNS over TLS.</summary>
		Tls = 2,
		/// <summary>DNS over HTTPS.</summary>
		Https = 3,
	}

	/// <summary>Enumerates the errors reported by a DNS settings manager.</summary>
	[NoTV, iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native ("NEDNSSettingsManagerError")]
	[ErrorDomain ("NEDNSSettingsErrorDomain")]
	public enum NEDnsSettingsManagerError : long {
		/// <summary>The DNS settings manager is invalid.</summary>
		Invalid = 1,
		/// <summary>The DNS settings manager isn't enabled.</summary>
		Disabled = 2,
		/// <summary>The DNS settings manager needs to be loaded.</summary>
		Stale = 3,
		/// <summary>The DNS settings manager can't be removed.</summary>
		CannotBeRemoved = 4,
	}

	/// <summary>Enumerates the errors reported by a relay manager.</summary>
	[TV (17, 0), iOS (17, 0), MacCatalyst (17, 0)]
	[Native]
	public enum NERelayManagerError : long {
		/// <summary>The relay manager is invalid.</summary>
		Invalid = 1,
		/// <summary>The relay manager isn't enabled.</summary>
		Disabled = 2,
		/// <summary>The relay manager needs to be loaded.</summary>
		Stale = 3,
		/// <summary>The relay manager can't be removed.</summary>
		CannotBeRemoved = 4,
	}

}
