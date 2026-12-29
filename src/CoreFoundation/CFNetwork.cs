// Copyright 2015 Xamarin Inc. All rights reserved.

#nullable enable

namespace CoreFoundation {

	// note: Make sure names are identical/consistent with NSUrlError.*
	// they share the same values but there's more entries in CFNetworkErrors
	/// <summary>Enumerates the error codes that CFNetwork reports.</summary>
	public enum CFNetworkErrors {
		/// <summary>The host couldn't be found.</summary>
		HostNotFound = 1,
		/// <summary>An unknown error occurred while resolving the host.</summary>
		HostUnknown = 2,

		/// <summary>The SOCKS server doesn't support the client's SOCKS version.</summary>
		SocksUnknownClientVersion = 100,
		/// <summary>The SOCKS server requested an unsupported SOCKS version.</summary>
		SocksUnsupportedServerVersion = 101,
		/// <summary>The SOCKS4 server rejected the request, or the request failed.</summary>
		Socks4RequestFailed = 110,
		/// <summary>The SOCKS4 server rejected the request because it couldn't connect to identd on the client.</summary>
		Socks4IdentdFailed = 111,
		/// <summary>The SOCKS4 server rejected the request because the client program and identd reported different user IDs.</summary>
		Socks4IdConflict = 112,
		/// <summary>The SOCKS4 server returned an unknown status code.</summary>
		Socks4UnknownStatusCode = 113,
		/// <summary>The stream is in a state that doesn't allow the SOCKS5 operation.</summary>
		Socks5BadState = 120,
		/// <summary>The SOCKS5 server returned an address type that isn't supported.</summary>
		Socks5BadResponseAddr = 121,
		/// <summary>The SOCKS5 server rejected the credentials.</summary>
		Socks5BadCredentials = 122,
		/// <summary>The SOCKS5 server requested an unsupported negotiation method.</summary>
		Socks5UnsupportedNegotiationMethod = 123,
		/// <summary>The SOCKS5 server didn't accept any of the client's negotiation methods.</summary>
		Socks5NoAcceptableMethod = 124,

		/// <summary>The FTP server returned an unexpected status code.</summary>
		FtpUnexpectedStatusCode = 200,

		/// <summary>The HTTP authentication type isn't supported.</summary>
		HttpAuthenticationTypeUnsupported = 300,
		/// <summary>The HTTP credentials are invalid.</summary>
		HttpBadCredentials = 301,
		/// <summary>The HTTP connection was lost.</summary>
		HttpConnectionLost = 302,
		/// <summary>The HTTP response couldn't be parsed.</summary>
		HttpParseFailure = 303,
		/// <summary>A redirection loop was detected.</summary>
		HttpRedirectionLoopDetected = 304,
		/// <summary>The requested URL couldn't be retrieved.</summary>
		HttpBadURL = 305,
		/// <summary>The connection to the HTTP proxy failed.</summary>
		HttpProxyConnectionFailure = 306,
		/// <summary>The proxy credentials are invalid.</summary>
		HttpBadProxyCredentials = 307,
		/// <summary>An error occurred in the proxy auto-configuration (PAC) file.</summary>
		PacFileError = 308,
		/// <summary>The credentials provided by the proxy auto-configuration (PAC) file were rejected.</summary>
		PacFileAuth = 309,
		/// <summary>The connection to the HTTPS proxy failed.</summary>
		HttpsProxyConnectionFailure = 310,
		/// <summary>The HTTPS proxy returned an unexpected response to a CONNECT request.</summary>
		HttpsProxyFailureUnexpectedResponseToConnectMethod = 311,

		// same names as NSUrlError - begin
		/// <summary>The background session is already in use by another process.</summary>
		BackgroundSessionInUseByAnotherProcess = -996,
		/// <summary>The app was disconnected from the background session.</summary>
		BackgroundSessionWasDisconnected = -997,
		// same names as NSUrlError - end

		/// <summary>An unknown error occurred.</summary>
		Unknown = -998,

		// same names as NSUrlError - begin
		/// <summary>The request was canceled.</summary>
		Cancelled = -999,
		/// <summary>The URL is malformed.</summary>
		BadURL = -1000,
		/// <summary>The request timed out.</summary>
		TimedOut = -1001,
		/// <summary>The URL scheme isn't supported.</summary>
		UnsupportedURL = -1002,
		/// <summary>The host name couldn't be resolved.</summary>
		CannotFindHost = -1003,
		/// <summary>The connection to the host failed.</summary>
		CannotConnectToHost = -1004,
		/// <summary>The network connection was lost while the request was in progress.</summary>
		NetworkConnectionLost = -1005,
		/// <summary>The DNS lookup failed.</summary>
		DNSLookupFailed = -1006,
		/// <summary>The request was redirected too many times.</summary>
		HTTPTooManyRedirects = -1007,
		/// <summary>The requested resource isn't available.</summary>
		ResourceUnavailable = -1008,
		/// <summary>There's no internet connection.</summary>
		NotConnectedToInternet = -1009,
		/// <summary>The server returned a redirect response without a redirect location.</summary>
		RedirectToNonExistentLocation = -1010,
		/// <summary>The server returned an invalid response.</summary>
		BadServerResponse = -1011,
		/// <summary>The user canceled the authentication.</summary>
		UserCancelledAuthentication = -1012,
		/// <summary>Authentication is required to access the resource.</summary>
		UserAuthenticationRequired = -1013,
		/// <summary>The server returned a resource with no data.</summary>
		ZeroByteResource = -1014,
		/// <summary>The response data has a known content encoding, but couldn't be decoded.</summary>
		CannotDecodeRawData = -1015,
		/// <summary>The response data has an unknown content encoding and couldn't be decoded.</summary>
		CannotDecodeContentData = -1016,
		/// <summary>The response couldn't be parsed.</summary>
		CannotParseResponse = -1017,
		/// <summary>The connection failed because international roaming is turned off.</summary>
		InternationalRoamingOff = -1018,
		/// <summary>The connection failed because a phone call is active on a network that doesn't support simultaneous voice and data.</summary>
		CallIsActive = -1019,
		/// <summary>The connection failed because cellular data isn't allowed on the device.</summary>
		DataNotAllowed = -1020,
		/// <summary>The request needed a body stream, but none was provided.</summary>
		RequestBodyStreamExhausted = -1021,
		/// <summary>App Transport Security blocked the request because it doesn't use a secure connection.</summary>
		AppTransportSecurityRequiresSecureConnection = -1022,

		/// <summary>The file doesn't exist.</summary>
		FileDoesNotExist = -1100,
		/// <summary>The file is a directory.</summary>
		FileIsDirectory = -1101,
		/// <summary>There's no permission to read the file.</summary>
		NoPermissionsToReadFile = -1102,
		/// <summary>The resource is larger than the maximum allowed size.</summary>
		DataLengthExceedsMaximum = -1103,
		/// <summary>The file is outside the area the app can access.</summary>
		FileOutsideSafeArea = -1104,

		/// <summary>The secure connection failed.</summary>
		SecureConnectionFailed = -1200,
		/// <summary>The server certificate has an invalid date, for example because it has expired or isn't valid yet.</summary>
		ServerCertificateHasBadDate = -1201,
		/// <summary>The server certificate is signed by an untrusted root certificate.</summary>
		ServerCertificateUntrusted = -1202,
		/// <summary>The server certificate isn't signed by any known root certificate.</summary>
		ServerCertificateHasUnknownRoot = -1203,
		/// <summary>The server certificate isn't valid yet.</summary>
		ServerCertificateNotYetValid = -1204,
		/// <summary>The server rejected the client certificate.</summary>
		ClientCertificateRejected = -1205,
		/// <summary>The server requires a client certificate.</summary>
		ClientCertificateRequired = -1206,

		/// <summary>The resource must be loaded from the network, but the request didn't allow it.</summary>
		CannotLoadFromNetwork = -2000,

		/// <summary>The download file couldn't be created.</summary>
		CannotCreateFile = -3000,
		/// <summary>The download file couldn't be opened.</summary>
		CannotOpenFile = -3001,
		/// <summary>The download file couldn't be closed.</summary>
		CannotCloseFile = -3002,
		/// <summary>The download file couldn't be written to.</summary>
		CannotWriteToFile = -3003,
		/// <summary>The download file couldn't be removed.</summary>
		CannotRemoveFile = -3004,
		/// <summary>The download file couldn't be moved.</summary>
		CannotMoveFile = -3005,
		/// <summary>Decoding the downloaded data failed in the middle of the stream.</summary>
		DownloadDecodingFailedMidStream = -3006,
		/// <summary>Decoding the downloaded data failed to complete.</summary>
		DownloadDecodingFailedToComplete = -3007,
		// same names as NSUrlError - end

		/// <summary>The cookie file couldn't be parsed.</summary>
		CannotParseCookieFile = -4000,

		/// <summary>An unknown net service error occurred.</summary>
		NetServiceUnknown = -72000,
		/// <summary>The net service name is already in use.</summary>
		NetServiceCollision = -72001,
		/// <summary>The net service couldn't be found when it was resolved. CFNetServices doesn't use this error.</summary>
		NetServiceNotFound = -72002,
		/// <summary>The net service operation is already in progress.</summary>
		NetServiceInProgress = -72003,
		/// <summary>A required argument is missing or invalid. CFNetServices doesn't use this error.</summary>
		NetServiceBadArgument = -72004,
		/// <summary>The net service operation was canceled.</summary>
		NetServiceCancel = -72005,
		/// <summary>Invalid data was passed to a net service function, or the net service browser or monitor has already been invalidated.</summary>
		NetServiceInvalid = -72006,
		/// <summary>The net service operation timed out.</summary>
		NetServiceTimeout = -72007,
		/// <summary>The app is missing a required configuration, such as the Bonjour service types in its Info.plist.</summary>
		NetServiceMissingRequiredConfiguration = -72008,
		/// <summary>An error occurred in DNS service discovery.</summary>
		NetServiceDnsServiceFailure = -73000,
	}
}
