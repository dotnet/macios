// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

//
// dotnet_host.h: the API to start .NET in a native host framework (built with BuildAppleNativeHost).
// In Swift, use 'DotNetHost.initialize ()' (which throws a 'DotNetHostError' if .NET can't be started) instead.
//
// This file is part of the .NET for iOS, tvOS, macOS and Mac Catalyst SDKs. Do not edit.
//

#ifndef __DOTNET_HOST_H__
#define __DOTNET_HOST_H__

#include <stdint.h>
#include <stdbool.h>

#if __has_include(<CoreFoundation/CFAvailability.h>)
#include <CoreFoundation/CFAvailability.h>
#endif

// In Swift, these functions are only available through the 'DotNetHost' type.
#define DOTNET_HOST_REFINED_FOR_SWIFT __attribute__((swift_private))

#ifdef __cplusplus
extern "C" {
#endif

#define DOTNET_HOST_ABI_VERSION 1

#if defined (CF_ENUM)
typedef CF_ENUM (int32_t, DotNetHostStatus) {
#else
typedef int32_t DotNetHostStatus;
enum {
#endif
	/// .NET was started successfully (or was already started).
	DotNetHostStatusSuccess = 0,
	/// dotnet_host_initialize was called while .NET was already being started.
	DotNetHostStatusAlreadyInitializing = 1,
	/// dotnet_host_initialize wasn't called on the main thread.
	DotNetHostStatusNotMainThread = 2,
	/// Another .NET runtime is already loaded in the process.
	DotNetHostStatusRuntimeConflict = 3,
	/// The ABI version passed to dotnet_host_initialize isn't supported by this framework.
	DotNetHostStatusAbiMismatch = 4,
	/// The payload location passed to dotnet_host_initialize isn't valid.
	DotNetHostStatusPayloadNotFound = 5,
	/// .NET failed to start.
	DotNetHostStatusInitializationFailed = 6,
};

/// Starts .NET. Must be called on the main thread, once, before calling any other exported function or
/// using any Objective-C class from the framework.
///
/// Calling it again after .NET started returns DotNetHostStatusSuccess and does nothing.
/// If starting .NET failed, calling it again returns the same error: a failed start can't be retried.
///
/// abi_version: pass DOTNET_HOST_ABI_VERSION.
/// payload_path: must be NULL (the payload is always inside the framework).
DotNetHostStatus dotnet_host_initialize (uint32_t abi_version, const char * _Nullable payload_path) DOTNET_HOST_REFINED_FOR_SWIFT;

/// Returns true if .NET was started successfully.
bool dotnet_host_is_initialized (void) DOTNET_HOST_REFINED_FOR_SWIFT;

/// Returns a description of the last failure, or NULL if there wasn't any failure.
/// The returned string is owned by the framework, don't free it. Call it on the main thread, after dotnet_host_initialize.
/// A call to dotnet_host_initialize on another thread doesn't change it.
const char * _Nullable dotnet_host_get_last_error (void) DOTNET_HOST_REFINED_FOR_SWIFT;

/// Frees memory allocated by managed code with 'Marshal.AllocCoTaskMem', 'Marshal.StringToCoTaskMemUTF8' or 'NativeMemory.Alloc'
/// (for instance a UTF-8 string returned from an exported function).
void dotnet_host_free (void * _Nullable ptr);

/// Starts .NET with the default arguments. Same as dotnet_host_initialize (DOTNET_HOST_ABI_VERSION, NULL).
static inline DotNetHostStatus dotnet_host_initialize_default (void) DOTNET_HOST_REFINED_FOR_SWIFT;
static inline DotNetHostStatus dotnet_host_initialize_default (void)
{
	return dotnet_host_initialize (DOTNET_HOST_ABI_VERSION, NULL);
}

#ifdef __cplusplus
} /* extern "C" */
#endif

#endif /* __DOTNET_HOST_H__ */
