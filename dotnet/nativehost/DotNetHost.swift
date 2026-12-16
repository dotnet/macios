// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

// The Swift API to start .NET in a native host framework (built with BuildAppleNativeHost).
// This file is part of the .NET for iOS, tvOS, macOS and Mac Catalyst SDKs, and it's compiled into every native host framework.

/// The error thrown when .NET can't be started.
public struct DotNetHostError: Error, CustomStringConvertible {
	/// The status code returned by 'dotnet_host_initialize'.
	public let status: DotNetHostStatus
	/// A description of the failure.
	public let message: String

	public var description: String {
		return message
	}
}

/// Starts and inspects .NET in this framework.
public enum DotNetHost {
	/// Starts .NET. Must be called on the main thread, before using anything else from the framework.
	///
	/// Calling it again after .NET started does nothing. If starting .NET failed, calling it again throws the same error.
	@MainActor
	public static func initialize () throws {
		let status = __dotnet_host_initialize (UInt32 (DOTNET_HOST_ABI_VERSION), nil)
		if status != .success {
			throw DotNetHostError (status: status, message: lastError ?? "Failed to start .NET (status: \(status.rawValue)).")
		}
	}

	/// True if .NET was started successfully.
	public static var isInitialized: Bool {
		return __dotnet_host_is_initialized ()
	}

	/// A description of the last failure, if any.
	@MainActor
	public static var lastError: String? {
		guard let error = __dotnet_host_get_last_error () else {
			return nil
		}
		return String (cString: error)
	}
}
