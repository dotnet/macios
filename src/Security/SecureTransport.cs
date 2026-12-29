// Copyright 2014 Xamarin Inc. All rights reserved.

namespace Security {

	// Security.framework/Headers/SecureTransport.h
	// untyped enum
	/// <summary>Enumerates the SSL, TLS and DTLS protocol versions.</summary>
	[Deprecated (PlatformName.MacOSX, 10, 15, message: "Use 'TlsProtocolVersion' instead.")]
	[Deprecated (PlatformName.iOS, 13, 0, message: "Use 'TlsProtocolVersion' instead.")]
	[Deprecated (PlatformName.TvOS, 13, 0, message: "Use 'TlsProtocolVersion' instead.")]
	[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'TlsProtocolVersion' instead.")]
	public enum SslProtocol {
		/// <summary>The protocol version is unknown or not set.</summary>
		Unknown = 0,
		/// <summary>SSL version 3.0.</summary>
		Ssl_3_0 = 2,
		/// <summary>TLS version 1.0.</summary>
		Tls_1_0 = 4,
		/// <summary>TLS version 1.1.</summary>
		Tls_1_1 = 7,
		/// <summary>TLS version 1.2.</summary>
		Tls_1_2 = 8,
		/// <summary>DTLS version 1.0.</summary>
		Dtls_1_0 = 9,
		/// <summary>TLS version 1.3.</summary>
		Tls_1_3 = 10,
		/// <summary>DTLS version 1.2.</summary>
		Dtls_1_2 = 11,

		/* Obsolete on iOS */
		/// <summary>SSL version 2.0.</summary>
		Ssl_2_0 = 1,
		/// <summary>SSL version 3.0 only.</summary>
		Ssl_3_0_only = 3,
		/// <summary>TLS version 1.0 only.</summary>
		Tls_1_0_only = 5,
		/// <summary>All supported protocol versions.</summary>
		All = 6,
	}

	/// <summary>Enumerates the versions of the TLS and DTLS protocols.</summary>
	// CF_ENUM(uint16_t, tls_protocol_version_t)
	[NativeName ("tls_protocol_version_t")]
	public enum TlsProtocolVersion : ushort {
		/// <summary>TLS version 1.0.</summary>
		Tls10 = 769,
		/// <summary>TLS version 1.1.</summary>
		Tls11 = 770,
		/// <summary>TLS version 1.2.</summary>
		Tls12 = 771,
		/// <summary>TLS version 1.3.</summary>
		Tls13 = 772,
		/// <summary>DTLS version 1.0.</summary>
		Dtls10 = 65279,
		/// <summary>DTLS version 1.2.</summary>
		Dtls12 = 65277,
	}

	/// <summary>Enumerates the TLS cipher suites.</summary>
	// CF_ENUM(uint16_t, tls_ciphersuite_t)
	[NativeName ("tls_ciphersuite_t")]
	public enum TlsCipherSuite : ushort {
		/// <summary>The TLS_RSA_WITH_3DES_EDE_CBC_SHA cipher suite: RSA key exchange, 3DES in CBC mode, and SHA-1. This cipher suite is deprecated.</summary>
		[Deprecated (PlatformName.MacOSX, 15, 0)]
		[Deprecated (PlatformName.iOS, 18, 0)]
		[Deprecated (PlatformName.TvOS, 18, 0)]
		[Deprecated (PlatformName.MacCatalyst, 18, 0)]
		RsaWith3desEdeCbcSha = 10,
		/// <summary>The TLS_RSA_WITH_AES_128_CBC_SHA cipher suite: RSA key exchange, AES-128 in CBC mode, and SHA-1.</summary>
		RsaWithAes128CbcSha = 47,
		/// <summary>The TLS_RSA_WITH_AES_256_CBC_SHA cipher suite: RSA key exchange, AES-256 in CBC mode, and SHA-1.</summary>
		RsaWithAes256CbcSha = 53,
		/// <summary>The TLS_RSA_WITH_AES_128_GCM_SHA256 cipher suite: RSA key exchange, AES-128 in GCM mode, and SHA-256.</summary>
		RsaWithAes128GcmSha256 = 156,
		/// <summary>The TLS_RSA_WITH_AES_256_GCM_SHA384 cipher suite: RSA key exchange, AES-256 in GCM mode, and SHA-384.</summary>
		RsaWithAes256GcmSha384 = 157,
		/// <summary>The TLS_RSA_WITH_AES_128_CBC_SHA256 cipher suite: RSA key exchange, AES-128 in CBC mode, and SHA-256.</summary>
		RsaWithAes128CbcSha256 = 60,
		/// <summary>The TLS_RSA_WITH_AES_256_CBC_SHA256 cipher suite: RSA key exchange, AES-256 in CBC mode, and SHA-256.</summary>
		RsaWithAes256CbcSha256 = 61,
		/// <summary>The TLS_ECDHE_ECDSA_WITH_3DES_EDE_CBC_SHA cipher suite: ECDHE key exchange with ECDSA authentication, 3DES in CBC mode, and SHA-1. This cipher suite is deprecated.</summary>
		[Deprecated (PlatformName.MacOSX, 15, 0)]
		[Deprecated (PlatformName.iOS, 18, 0)]
		[Deprecated (PlatformName.TvOS, 18, 0)]
		[Deprecated (PlatformName.MacCatalyst, 18, 0)]
		EcdheEcdsaWith3desEdeCbcSha = 49160,
		/// <summary>The TLS_ECDHE_ECDSA_WITH_AES_128_CBC_SHA cipher suite: ECDHE key exchange with ECDSA authentication, AES-128 in CBC mode, and SHA-1.</summary>
		EcdheEcdsaWithAes128CbcSha = 49161,
		/// <summary>The TLS_ECDHE_ECDSA_WITH_AES_256_CBC_SHA cipher suite: ECDHE key exchange with ECDSA authentication, AES-256 in CBC mode, and SHA-1.</summary>
		EcdheEcdsaWithAes256CbcSha = 49162,
		/// <summary>The TLS_ECDHE_RSA_WITH_3DES_EDE_CBC_SHA cipher suite: ECDHE key exchange with RSA authentication, 3DES in CBC mode, and SHA-1. This cipher suite is deprecated.</summary>
		[Deprecated (PlatformName.MacOSX, 15, 0)]
		[Deprecated (PlatformName.iOS, 18, 0)]
		[Deprecated (PlatformName.TvOS, 18, 0)]
		[Deprecated (PlatformName.MacCatalyst, 18, 0)]
		EcdheRsaWith3desEdeCbcSha = 49170,
		/// <summary>The TLS_ECDHE_RSA_WITH_AES_128_CBC_SHA cipher suite: ECDHE key exchange with RSA authentication, AES-128 in CBC mode, and SHA-1.</summary>
		EcdheRsaWithAes128CbcSha = 49171,
		/// <summary>The TLS_ECDHE_RSA_WITH_AES_256_CBC_SHA cipher suite: ECDHE key exchange with RSA authentication, AES-256 in CBC mode, and SHA-1.</summary>
		EcdheRsaWithAes256CbcSha = 49172,
		/// <summary>The TLS_ECDHE_ECDSA_WITH_AES_128_CBC_SHA256 cipher suite: ECDHE key exchange with ECDSA authentication, AES-128 in CBC mode, and SHA-256.</summary>
		EcdheEcdsaWithAes128CbcSha256 = 49187,
		/// <summary>The TLS_ECDHE_ECDSA_WITH_AES_256_CBC_SHA384 cipher suite: ECDHE key exchange with ECDSA authentication, AES-256 in CBC mode, and SHA-384.</summary>
		EcdheEcdsaWithAes256CbcSha384 = 49188,
		/// <summary>The TLS_ECDHE_RSA_WITH_AES_128_CBC_SHA256 cipher suite: ECDHE key exchange with RSA authentication, AES-128 in CBC mode, and SHA-256.</summary>
		EcdheRsaWithAes128CbcSha256 = 49191,
		/// <summary>The TLS_ECDHE_RSA_WITH_AES_256_CBC_SHA384 cipher suite: ECDHE key exchange with RSA authentication, AES-256 in CBC mode, and SHA-384.</summary>
		EcdheRsaWithAes256CbcSha384 = 49192,
		/// <summary>The TLS_ECDHE_ECDSA_WITH_AES_128_GCM_SHA256 cipher suite: ECDHE key exchange with ECDSA authentication, AES-128 in GCM mode, and SHA-256.</summary>
		EcdheEcdsaWithAes128GcmSha256 = 49195,
		/// <summary>The TLS_ECDHE_ECDSA_WITH_AES_256_GCM_SHA384 cipher suite: ECDHE key exchange with ECDSA authentication, AES-256 in GCM mode, and SHA-384.</summary>
		EcdheEcdsaWithAes256GcmSha384 = 49196,
		/// <summary>The TLS_ECDHE_RSA_WITH_AES_128_GCM_SHA256 cipher suite: ECDHE key exchange with RSA authentication, AES-128 in GCM mode, and SHA-256.</summary>
		EcdheRsaWithAes128GcmSha256 = 49199,
		/// <summary>The TLS_ECDHE_RSA_WITH_AES_256_GCM_SHA384 cipher suite: ECDHE key exchange with RSA authentication, AES-256 in GCM mode, and SHA-384.</summary>
		EcdheRsaWithAes256GcmSha384 = 49200,
		/// <summary>The TLS_ECDHE_RSA_WITH_CHACHA20_POLY1305_SHA256 cipher suite: ECDHE key exchange with RSA authentication, ChaCha20-Poly1305, and SHA-256.</summary>
		EcdheRsaWithChacha20Poly1305Sha256 = 52392,
		/// <summary>The TLS_ECDHE_ECDSA_WITH_CHACHA20_POLY1305_SHA256 cipher suite: ECDHE key exchange with ECDSA authentication, ChaCha20-Poly1305, and SHA-256.</summary>
		EcdheEcdsaWithChacha20Poly1305Sha256 = 52393,
		/// <summary>The TLS_AES_128_GCM_SHA256 cipher suite: TLS 1.3 cipher suite using AES-128 in GCM mode and SHA-256.</summary>
		Aes128GcmSha256 = 4865,
		/// <summary>The TLS_AES_256_GCM_SHA384 cipher suite: TLS 1.3 cipher suite using AES-256 in GCM mode and SHA-384.</summary>
		Aes256GcmSha384 = 4866,
		/// <summary>The TLS_CHACHA20_POLY1305_SHA256 cipher suite: TLS 1.3 cipher suite using ChaCha20-Poly1305 and SHA-256.</summary>
		Chacha20Poly1305Sha256 = 4867,
	}

	/// <summary>Enumerates the predefined groups of TLS cipher suites.</summary>
	// CF_ENUM(uint16_t, tls_ciphersuite_group_t)
	[NativeName ("tls_ciphersuite_group_t")]
	public enum TlsCipherSuiteGroup : ushort {
		/// <summary>The default group of cipher suites.</summary>
		Default,
		/// <summary>A group of cipher suites that favors compatibility with more servers.</summary>
		Compatibility,
		/// <summary>The group of cipher suites that use Diffie-Hellman ephemeral (DHE) key exchange.</summary>
		Legacy,
		/// <summary>The group of cipher suites that App Transport Security allows.</summary>
		Ats,
		/// <summary>The group of cipher suites without perfect forward secrecy (PFS), for App Transport Security exceptions that don't require PFS.</summary>
		AtsCompatibility,
		/// <summary>The ciphersuite group that conforms to the App Transport Security Forward Compatibility Profile version 2.1.</summary>
		[iOS (26, 5), TV (26, 5), Mac (26, 5), MacCatalyst (26, 5)]
		AtsFcpV21,
	}

	// subset of OSStatus (int)
	/// <summary>Enumerates SSL connection status.</summary>
	public enum SslStatus {
		/// <summary>The connection succeeded.</summary>
		Success = 0,        // errSecSuccess in SecBase.h
		/// <summary>A general SSL protocol error.</summary>
		Protocol = -9800,
		/// <summary>Cipher suite negotiation failed.</summary>
		Negotiation = -9801,
		/// <summary>Fatal alert.</summary>
		FatalAlert = -9802,
		/// <summary>The SSLHandshake method must be called again.</summary>
		WouldBlock = -9803,
		/// <summary>The session could not be found.</summary>
		SessionNotFound = -9804,
		/// <summary>The connection was closed gracefully.</summary>
		ClosedGraceful = -9805,
		/// <summary>The connection was closed due to an error.</summary>
		ClosedAbort = -9806,
		/// <summary>The peer's certificate chain is not valid.</summary>
		XCertChainInvalid = -9807,
		/// <summary>Bad certificate format.</summary>
		BadCert = -9808,
		/// <summary>Undefined SSL cryptographic error.</summary>
		Crypto = -9809,
		/// <summary>Internal error.</summary>
		Internal = -9810,
		/// <summary>Module attach error.</summary>
		ModuleAttach = -9811,
		/// <summary>The root certificate is unknown.</summary>
		UnknownRootCert = -9812,
		/// <summary>The certificate chain does not have a root certificate.</summary>
		NoRootCert = -9813,
		/// <summary>The SSL certificate chain has expired.</summary>
		CertExpired = -9814,
		/// <summary>The SSL certificate chain has a certificate that is not yet valid.</summary>
		CertNotYetValid = -9815,
		/// <summary>The server closed the session without notification.</summary>
		ClosedNotNotified = -9816,
		/// <summary>The supplied buffer was too small.</summary>
		BufferOverflow = -9817,
		/// <summary>Bad SSL cipher suite.</summary>
		BadCipherSuite = -9818,
		/// <summary>An unexpected message was received.</summary>
		PeerUnexpectedMsg = -9819,
		/// <summary>Bad Message Authentication Code encountered.</summary>
		PeerBadRecordMac = -9820,
		/// <summary>Decryption failed.</summary>
		PeerDecryptionFail = -9821,
		/// <summary>A record overflow was encountered.</summary>
		PeerRecordOverflow = -9822,
		/// <summary>Decompression failure.</summary>
		PeerDecompressFail = -9823,
		/// <summary>The handshake with the peer failed.</summary>
		PeerHandshakeFail = -9824,
		/// <summary>A bad certificate was encountered.</summary>
		PeerBadCert = -9825,
		/// <summary>An unsupported certificate was encountered.</summary>
		PeerUnsupportedCert = -9826,
		/// <summary>A certificate was revoked.</summary>
		PeerCertRevoked = -9827,
		/// <summary>A certificate has expired.</summary>
		PeerCertExpired = -9828,
		/// <summary>A certificate is unknown.</summary>
		PeerCertUnknown = -9829,
		/// <summary>A bad parameter was detected.</summary>
		IllegalParam = -9830,
		/// <summary>An unknown certificate authority was encountered.</summary>
		PeerUnknownCA = -9831,
		/// <summary>Access was denied.</summary>
		PeerAccessDenied = -9832,
		/// <summary>Decoding error.</summary>
		PeerDecodeError = -9833,
		/// <summary>Decryption error.</summary>
		PeerDecryptError = -9834,
		/// <summary>An export restriction occurred.</summary>
		PeerExportRestriction = -9835,
		/// <summary>Bad protocol version.</summary>
		PeerProtocolVersion = -9836,
		/// <summary>There is insufficient security for the requested operation.</summary>
		PeerInsufficientSecurity = -9837,
		/// <summary>There was an internal error at the peer.</summary>
		PeerInternalError = -9838,
		/// <summary>The user canceled the operation.</summary>
		PeerUserCancelled = -9839,
		/// <summary>Renegotiation is not allowed.</summary>
		PeerNoRenegotiation = -9840,
		/// <summary>Server certificate was valid or, if verification disabled, was ignored.</summary>
		PeerAuthCompleted = -9841, // non fatal
		/// <summary>The server has requested a client certificate.</summary>
		PeerClientCertRequested = -9842, // non fatal
		/// <summary>The host name connected to is not in the certificate.</summary>
		HostNameMismatch = -9843,
		/// <summary>The peer dropped the connection prior to responding.</summary>
		ConnectionRefused = -9844,
		/// <summary>Decryption failed.</summary>
		DecryptionFail = -9845,
		/// <summary>Bad Message Authentication Code (MAC).</summary>
		BadRecordMac = -9846,
		/// <summary>A record overflow was encountered.</summary>
		RecordOverflow = -9847,
		/// <summary>Configuration error.</summary>
		BadConfiguration = -9848,
		/// <summary>An unexpected record was encountered.</summary>
		UnexpectedRecord = -9849,
		/// <summary>The Diffie-Hellman ephemeral key was weak.</summary>
		SSLWeakPeerEphemeralDHKey = -9850,
		/// <summary>A client hello was received.</summary>
		SSLClientHelloReceived = -9851, // non falta
		/// <summary>The socket reset.</summary>
		SSLTransportReset = -9852,
		/// <summary>The SSL network timed out.</summary>
		SSLNetworkTimeout = -9853,
		/// <summary>SSL configuration failed.</summary>
		SSLConfigurationFailed = -9854,
		/// <summary>The SSL extension is not supported.</summary>
		SSLUnsupportedExtension = -9855,
		/// <summary>An unexpected message was received.</summary>
		SSLUnexpectedMessage = -9856,
		/// <summary>Decompression failed.</summary>
		SSLDecompressFail = -9857,
		/// <summary>The SSL handshake could not negotiate a secure connection.</summary>
		SSLHandshakeFail = -9858,
		/// <summary>Certificate decoding failed.</summary>
		SSLDecodeError = -9859,
		/// <summary>The current SSL request is at a lower version than that of a prior attempt, of which the client is capable.</summary>
		SSLInappropriateFallback = -9860,
		/// <summary>A required extension was missing.</summary>
		SSLMissingExtension = -9861,
		/// <summary>The OCSP response was bad.</summary>
		SSLBadCertificateStatusResponse = -9862,
		/// <summary>An SSL certificate is required.</summary>
		SSLCertificateRequired = -9863,
		/// <summary>An unknown shared key (PSK) or remote password (SRP) identity was encountered.</summary>
		SSLUnknownPskIdentity = -9864,
		/// <summary>An unrecognized name was encountered.</summary>
		SSLUnrecognizedName = -9865,

		// xcode 11
		/// <summary>The connection violates App Transport Security (ATS) requirements.</summary>
		SslAtsViolation = -9880,
		/// <summary>The minimum protocol version doesn't comply with App Transport Security (ATS) requirements.</summary>
		SslAtsMinimumVersionViolation = -9881,
		/// <summary>The selected cipher suite doesn't comply with App Transport Security (ATS) requirements.</summary>
		SslAtsCiphersuiteViolation = -9882,
		/// <summary>The peer's key size doesn't comply with App Transport Security (ATS) requirements.</summary>
		SslAtsMinimumKeySizeViolation = -9883,
		/// <summary>The hash algorithm of the peer's leaf certificate doesn't comply with App Transport Security (ATS) requirements.</summary>
		SslAtsLeafCertificateHashAlgorithmViolation = -9884,
		/// <summary>The hash algorithm of a peer certificate doesn't comply with App Transport Security (ATS) requirements.</summary>
		SslAtsCertificateHashAlgorithmViolation = -9885,
		/// <summary>The peer's certificate isn't issued by a trusted certificate authority, as App Transport Security (ATS) requires.</summary>
		SslAtsCertificateTrustViolation = -9886,
		// xcode 12
		/// <summary>The peer rejected the early application data.</summary>
		SslEarlyDataRejected = -9890,
	}

	// Security.framework/Headers/SecureTransport.h
	// untyped enum
	/// <summary>Enumerates SSL session behavior options.</summary>
	[Deprecated (PlatformName.MacOSX, 10, 15, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.iOS, 13, 0, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.TvOS, 13, 0, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1, message: Constants.UseNetworkInstead)]
	public enum SslSessionOption {
		/// <summary>The handshake returns <see cref="SslStatus.PeerAuthCompleted" /> when server authentication completes. This disables certificate verification, so the app can verify the server itself before continuing.</summary>
		BreakOnServerAuth,
		/// <summary>The handshake returns <see cref="SslStatus.PeerClientCertRequested" /> when the server requests a client certificate.</summary>
		BreakOnCertRequested,
		/// <summary>Like <see cref="BreakOnServerAuth" />, but for a server: the handshake returns when the client has presented its certificates, so the app can verify them.</summary>
		BreakOnClientAuth,

		/// <summary>Enables TLS False Start. False Start is only used if an adequate cipher suite is negotiated.</summary>
		FalseStart,

		/// <summary>Enables 1/n-1 record splitting to mitigate the BEAST attack. Splitting is only done for TLS 1.0 connections that use a block cipher.</summary>
		SendOneByteRecord,

		/// <summary>Allows the server identity to change on renegotiation. This is disallowed by default to prevent the Triple Handshake attack.</summary>
		AllowServerIdentityChange = 5,

		/// <summary>Enables fallback countermeasures. Use this option when retrying a connection with a lower protocol version after failing to connect.</summary>
		Fallback = 6,

		/// <summary>The handshake returns when a client hello is received, so the app can check the Server Name Indication (SNI).</summary>
		BreakOnClientHello = 7,

		/// <summary>Allows renegotiation. This is disabled by default.</summary>
		AllowRenegotiation = 8,

		/// <summary>Enables session tickets. This is disabled by default.</summary>
		EnableSessionTickets = 9,
	}

	// Security.framework/Headers/SecureTransport.h
	// untyped enum
	/// <summary>Enumerates values that control whether a server requests client authentication.</summary>
	[Deprecated (PlatformName.MacOSX, 10, 15, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.iOS, 13, 0, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.TvOS, 13, 0, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1, message: Constants.UseNetworkInstead)]
	public enum SslAuthenticate {
		/// <summary>Client authentication is skipped. This is the default.</summary>
		Never,
		/// <summary>Client authentication is required.</summary>
		Always,
		/// <summary>Client authentication is attempted, but it's not an error if the client doesn't have a certificate.</summary>
		Try,
	}

	// Security.framework/Headers/SecureTransport.h
	// untyped enum
	/// <summary>Enumerates values that indicate whether a server side or client side <see cref="Security.SslContext" /> should be created.</summary>
	[Deprecated (PlatformName.MacOSX, 10, 15, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.iOS, 13, 0, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.TvOS, 13, 0, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1, message: Constants.UseNetworkInstead)]
	public enum SslProtocolSide {
		/// <summary>The context is the server side of the connection.</summary>
		Server,
		/// <summary>The context is the client side of the connection.</summary>
		Client,
	}

	// Security.framework/Headers/SecureTransport.h
	// untyped enum
	/// <summary>Enumerates types of SSL connections.</summary>
	[Deprecated (PlatformName.MacOSX, 10, 15, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.iOS, 13, 0, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.TvOS, 13, 0, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1, message: Constants.UseNetworkInstead)]
	public enum SslConnectionType {
		/// <summary>A stream-based connection that uses TLS, such as over TCP.</summary>
		Stream,
		/// <summary>A datagram-based connection that uses DTLS, such as over UDP.</summary>
		Datagram,
	}

	// Security.framework/Headers/SecureTransport.h
	// untyped enum
	/// <summary>Enumerates stages in the SSL session life cycle.</summary>
	[Deprecated (PlatformName.MacOSX, 10, 15, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.iOS, 13, 0, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.TvOS, 13, 0, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1, message: Constants.UseNetworkInstead)]
	public enum SslSessionState {
		/// <summary>The session state could not be retrieved.</summary>
		Invalid = -1,
		/// <summary>No I/O has been performed yet.</summary>
		Idle,
		/// <summary>The handshake is in progress.</summary>
		Handshake,
		/// <summary>The handshake is complete, and the connection is ready for normal I/O.</summary>
		Connected,
		/// <summary>The connection was closed normally.</summary>
		Closed,
		/// <summary>The connection was aborted.</summary>
		Aborted,
	}

	// Security.framework/Headers/SecureTransport.h
	// untyped enum
	/// <summary>Enumerates the session strength policies for an <see cref="SslContext" />.</summary>
	/// <remarks>Apple removed the native API that used these values, so they have no effect.</remarks>
	[Deprecated (PlatformName.MacOSX, 10, 15, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.iOS, 13, 0, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.TvOS, 13, 0, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1, message: Constants.UseNetworkInstead)]
	public enum SslSessionStrengthPolicy {
		/// <summary>The default session strength policy.</summary>
		Default,
		/// <summary>The policy required by version 1 of App Transport Security (ATS).</summary>
		ATSv1,
		/// <summary>The policy required by version 1 of App Transport Security (ATS), without requiring perfect forward secrecy (PFS).</summary>
		ATSv1NoPFS,
	}

	// Security.framework/Headers/SecureTransport.h
	// untyped enum
	/// <summary>Enumerates stages in an SSL client certificate exchange.</summary>
	[Deprecated (PlatformName.MacOSX, 10, 15, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.iOS, 13, 0, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.TvOS, 13, 0, message: Constants.UseNetworkInstead)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1, message: Constants.UseNetworkInstead)]
	public enum SslClientCertificateState {
		/// <summary>The server hasn't asked for a client certificate, and the client hasn't sent one.</summary>
		None,
		/// <summary>The server asked for a client certificate, but the client didn't send one.</summary>
		Requested,
		/// <summary>On the server, the client sent a certificate that was validated successfully. On the client, the server asked for a certificate and the client sent it.</summary>
		Sent,
		/// <summary>The client sent a certificate, but it failed validation. This value is only used on the server.</summary>
		Rejected,
	}

	/// <summary>Enumerates the predefined groups of SSL cipher suites.</summary>
	[Deprecated (PlatformName.MacOSX, 10, 15, message: "Use 'TlsCipherSuiteGroup' instead.")]
	[Deprecated (PlatformName.iOS, 13, 0, message: "Use 'TlsCipherSuiteGroup' instead.")]
	[Deprecated (PlatformName.TvOS, 13, 0, message: "Use 'TlsCipherSuiteGroup' instead.")]
	[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'TlsCipherSuiteGroup' instead.")]
	// typedef CF_ENUM(int, SSLCiphersuiteGroup)
	public enum SslCipherSuiteGroup {
		/// <summary>The default group of cipher suites.</summary>
		Default,
		/// <summary>A group of cipher suites that favors compatibility with more servers.</summary>
		Compatibility,
		/// <summary>The group of cipher suites that use Diffie-Hellman ephemeral (DHE) key exchange.</summary>
		Legacy,
		/// <summary>The group of cipher suites that App Transport Security allows.</summary>
		Ats,
		/// <summary>The group of cipher suites without perfect forward secrecy (PFS), for App Transport Security exceptions that don't require PFS.</summary>
		AtsCompatibility,
		/// <summary>The ciphersuite group that conforms to the App Transport Security Forward Compatibility Profile version 2.1.</summary>
		[iOS (26, 5), TV (26, 5), Mac (26, 5), MacCatalyst (26, 5)]
		AtsFcpV21,
	}
}
