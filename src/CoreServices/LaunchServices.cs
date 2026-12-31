//
// LaunchServices.cs
//
// Author:
//   Aaron Bockover <abock@xamarin.com>
//
// Copyright 2015 Xamarin Inc. All rights reserved.
//
// NOTE: intentionally passing IntPtr.Zero to all
// 'out NSError' APIs since errors return NULL anyway,
// and the NSError objects are specified to be a
// constant error object (from the docs).
// 
// In other words, A NULL return value implies
// ApplicationNotFoundso we just drop the
// 'out NSError' parameter to make the API nicer.
//
// NOTE: only bound APIs not deprecated in 10.11
//
// NOTE: KEEP IN SYNC WITH TESTS!

#nullable enable

#if MONOMAC

using CoreFoundation;

namespace CoreServices {
	/// <summary>Specifies the roles an app can claim for a document type or URL scheme.</summary>
	[Flags]
	public enum LSRoles/*Mask*/ : uint /* always 32-bit uint */
	{
		/// <summary>The app makes no claim about supporting the type or scheme.</summary>
		None = 1,
		/// <summary>The app can view items of the type.</summary>
		Viewer = 2,
		/// <summary>The app can edit items of the type or scheme.</summary>
		Editor = 4,
		/// <summary>The app can run items of the type.</summary>
		Shell = 8,
		/// <summary>Any role. Use this value when the role doesn't matter.</summary>
		All = 0xffffffff,
	}

	/// <summary>Specifies options for checking whether an app can accept an item, for example in a drag and drop operation.</summary>
	[Flags]
	public enum LSAcceptanceFlags : uint /* always 32-bit uint */
	{
		/// <summary>The default behavior.</summary>
		Default = 1,
		/// <summary>Show a login user interface if needed.</summary>
		AllowLoginUI = 2,
	}

	/// <summary>Result codes returned by Launch Services functions.</summary>
	public enum LSResult {
		/// <summary>The operation succeeded.</summary>
		Success = 0,
		/// <summary>An internet location file is malformed.</summary>
		[SupportedOSPlatform ("macos")]
		MalformedLocErr = -10400,
		/// <summary>The app can't run because it's in a Trash folder.</summary>
		AppInTrash = -10660,
		/// <summary>No compatible executable was found.</summary>
		ExecutableIncorrectFormat = -10661,
		/// <summary>An item attribute with the specified name couldn't be found.</summary>
		AttributeNotFound = -10662,
		/// <summary>The attribute can't be set.</summary>
		AttributeNotSettable = -10663,
		/// <summary>The app isn't compatible with the current version of the operating system.</summary>
		IncompatibleApplicationVersion = -10664,
		/// <summary>The app is a PowerPC app, which is no longer supported.</summary>
		NoRosettaEnvironment = -10665,
		/// <summary>An unexpected internal error occurred.</summary>
		Unknown = -10810,
		/// <summary>The item must be an app, but it isn't.</summary>
		NotAnApplication = -10811,
		/// <summary>Not used in macOS 10.2 and later.</summary>
		NotInitialized = -10812,
		/// <summary>The requested data isn't available, for example there is no kind string.</summary>
		DataUnavailable = -10813,
		/// <summary>No app was found, for example because no app claims the file.</summary>
		ApplicationNotFound = -10814,
		/// <summary>The type of the item is unknown.</summary>
		UnknownType = -10815,
		/// <summary>Not used in macOS 10.3 and later.</summary>
		DataTooOld = -10816,
		/// <summary>Not used in macOS 10.4 and later.</summary>
		Data = -10817,
		/// <summary>The app is already being launched.</summary>
		LaunchInProgress = -10818,
		/// <summary>Not used in macOS 10.3 and later.</summary>
		NotRegistered = -10819,
		/// <summary>The app doesn't support the type of one or more documents, or the scheme of one or more URLs.</summary>
		AppDoesNotClaimType = -10820,
		/// <summary>Not used in macOS 10.2 and later.</summary>
		AppDoesNotSupportSchemeWarning = -10821,
		/// <summary>The Launch Services server process isn't available.</summary>
		ServerCommunication = -10822,
		/// <summary>The extension visibility of the item can't be changed.</summary>
		CannotSetInfo = -10823,
		/// <summary>The item doesn't contain any registration information.</summary>
		NoRegistrationInfo = -10824,
		/// <summary>The app can't run on the current version of the operating system.</summary>
		IncompatibleSystemVersion = -10825,
		/// <summary>The user doesn't have permission to launch the app.</summary>
		NoLaunchPermission = -10826,
		/// <summary>The executable is missing.</summary>
		NoExecutable = -10827,
		/// <summary>The Classic environment is required but isn't available.</summary>
		NoClassicEnvironment = -10828,
		/// <summary>The app can't run in two different sessions at the same time.</summary>
		MultipleSessionsNotSupported = -10829,
	}

	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("macos")]
	public static class LaunchServices {
		#region Locating an Application

		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos14.0")]
		[DllImport (Constants.CoreServicesLibrary)]
		static extern IntPtr LSCopyDefaultApplicationURLForURL (IntPtr inUrl, LSRoles inRole, /*out*/ IntPtr outError);

		/// <param name="url">To be added.</param>
		///         <param name="roles">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos14.0")]
		public static NSUrl? GetDefaultApplicationUrlForUrl (NSUrl url, LSRoles roles = LSRoles.All)
		{
			if (url is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (url));

			var result = Runtime.GetNSObject<NSUrl> (
				LSCopyDefaultApplicationURLForURL (url.Handle, roles, IntPtr.Zero)
			);
			GC.KeepAlive (url);
			return result;
		}

		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos14.0")]
		[DllImport (Constants.CoreServicesLibrary)]
		static extern IntPtr LSCopyDefaultApplicationURLForContentType (IntPtr inContentType, LSRoles inRole, /*out*/ IntPtr outError);

		/// <param name="contentType">To be added.</param>
		///         <param name="roles">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos14.0")]
		public static NSUrl? GetDefaultApplicationUrlForContentType (string contentType, LSRoles roles = LSRoles.All)
		{
			if (contentType is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (contentType));

			var contentTypeHandle = CFString.CreateNative (contentType);
			try {
				return Runtime.GetNSObject<NSUrl> (
					LSCopyDefaultApplicationURLForContentType (contentTypeHandle, roles, IntPtr.Zero)
				);
			} finally {
				CFString.ReleaseNative (contentTypeHandle);
			}
		}

		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos14.0")]
		[DllImport (Constants.CoreServicesLibrary)]
		static extern IntPtr LSCopyApplicationURLsForURL (IntPtr inUrl, LSRoles inRole);

		/// <param name="url">To be added.</param>
		///         <param name="roles">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos14.0")]
		public static NSUrl [] GetApplicationUrlsForUrl (NSUrl url, LSRoles roles = LSRoles.All)
		{
			if (url is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (url));

			var result = NSArray.NonNullArrayFromHandleDropNullElements<NSUrl> (
				LSCopyApplicationURLsForURL (url.Handle, roles),
				releaseHandle: true
			);
			GC.KeepAlive (url);
			return result;
		}

		[DllImport (Constants.CoreServicesLibrary)]
		unsafe static extern LSResult LSCanURLAcceptURL (IntPtr inItemUrl, IntPtr inTargetUrl,
			LSRoles inRole, LSAcceptanceFlags inFlags, byte* outAcceptsItem);

		// NOTE: intentionally inverting the status results (return bool, with an out
		// LSResult vs return LSResult with an out bool) to make the API nicer to use
		/// <param name="itemUrl">To be added.</param>
		///         <param name="targetUrl">To be added.</param>
		///         <param name="roles">To be added.</param>
		///         <param name="acceptanceFlags">To be added.</param>
		///         <param name="result">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static bool CanUrlAcceptUrl (NSUrl itemUrl, NSUrl targetUrl,
			LSRoles roles, LSAcceptanceFlags acceptanceFlags, out LSResult result)
		{
			if (itemUrl is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (itemUrl));
			if (targetUrl is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (targetUrl));

			byte acceptsItem;
			unsafe {
				result = LSCanURLAcceptURL (itemUrl.Handle, targetUrl.Handle, roles, acceptanceFlags, &acceptsItem);
				GC.KeepAlive (itemUrl);
				GC.KeepAlive (targetUrl);
			}
			return acceptsItem != 0;
		}

		/// <param name="itemUrl">To be added.</param>
		///         <param name="targetUrl">To be added.</param>
		///         <param name="roles">To be added.</param>
		///         <param name="acceptanceFlags">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static bool CanUrlAcceptUrl (NSUrl itemUrl, NSUrl targetUrl,
			LSRoles roles = LSRoles.All, LSAcceptanceFlags acceptanceFlags = LSAcceptanceFlags.Default)
		{
			LSResult result;
			return CanUrlAcceptUrl (itemUrl, targetUrl, roles, acceptanceFlags, out result);
		}

		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos14.0")]
		[DllImport (Constants.CoreServicesLibrary)]
		static extern IntPtr LSCopyApplicationURLsForBundleIdentifier (IntPtr inBundleIdentifier, /*out*/ IntPtr outError);

		/// <param name="bundleIdentifier">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos14.0")]
		public static NSUrl [] GetApplicationUrlsForBundleIdentifier (string bundleIdentifier)
		{
			if (bundleIdentifier is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (bundleIdentifier));

			var bundleIdentifierHandle = CFString.CreateNative (bundleIdentifier);
			try {
				return NSArray.NonNullArrayFromHandleDropNullElements<NSUrl> (
					LSCopyApplicationURLsForBundleIdentifier (bundleIdentifierHandle, IntPtr.Zero),
					releaseHandle: true
				);
			} finally {
				CFString.ReleaseNative (bundleIdentifierHandle);
			}
		}

		#endregion

		#region Opening Items

		[DllImport (Constants.CoreServicesLibrary)]
		unsafe static extern LSResult LSOpenCFURLRef (IntPtr inUrl, void** outLaunchedUrl);

		/// <param name="url">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public unsafe static LSResult Open (NSUrl url)
		{
			if (url is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (url));

			LSResult result = LSOpenCFURLRef (url.Handle, (void**) 0);
			GC.KeepAlive (url);
			return result;
		}

		/// <param name="url">To be added.</param>
		///         <param name="launchedUrl">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public unsafe static LSResult Open (NSUrl url, out NSUrl? launchedUrl)
		{
			if (url is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (url));

			void* launchedUrlHandle;
			var result = LSOpenCFURLRef (url.Handle, &launchedUrlHandle);
			GC.KeepAlive (url);
			launchedUrl = Runtime.GetNSObject<NSUrl> (new IntPtr (launchedUrlHandle));
			return result;
		}

		#endregion

		#region Registering an Application

		[DllImport (Constants.CoreServicesLibrary)]
		static extern LSResult LSRegisterURL (IntPtr inUrl, byte inUpdate);

		/// <param name="url">To be added.</param>
		///         <param name="update">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static LSResult Register (NSUrl url, bool update)
		{
			if (url is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (url));

			LSResult result = LSRegisterURL (url.Handle, (byte) (update ? 1 : 0));
			GC.KeepAlive (url);
			return result;
		}

		#endregion

		#region Working with Role Handlers

		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos14.0")]
		[DllImport (Constants.CoreServicesLibrary)]
		static extern IntPtr LSCopyAllRoleHandlersForContentType (IntPtr inContentType, LSRoles inRole);

		/// <param name="contentType">To be added.</param>
		///         <param name="roles">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos14.0")]
		public static string? []? GetAllRoleHandlersForContentType (string contentType, LSRoles roles = LSRoles.All)
		{
			if (contentType is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (contentType));

			var contentTypeHandle = CFString.CreateNative (contentType);
			try {
				return CFArray.StringArrayFromHandle (
					LSCopyAllRoleHandlersForContentType (contentTypeHandle, roles)
				);
			} finally {
				CFString.ReleaseNative (contentTypeHandle);
			}
		}

		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos14.0")]
		[DllImport (Constants.CoreServicesLibrary)]
		static extern IntPtr LSCopyDefaultRoleHandlerForContentType (IntPtr inContentType, LSRoles inRole);

		/// <param name="contentType">To be added.</param>
		///         <param name="roles">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos14.0")]
		public static string? GetDefaultRoleHandlerForContentType (string contentType, LSRoles roles = LSRoles.All)
		{
			if (contentType is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (contentType));

			var contentTypeHandle = CFString.CreateNative (contentType);
			try {
				return Runtime.GetNSObject<NSString> (
					LSCopyDefaultRoleHandlerForContentType (contentTypeHandle, roles)
				);
			} finally {
				CFString.ReleaseNative (contentTypeHandle);
			}
		}

		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos14.0")]
		[DllImport (Constants.CoreServicesLibrary)]
		static extern LSResult LSSetDefaultRoleHandlerForContentType (IntPtr inContentType,
			LSRoles inRole, IntPtr inHandlerBundleID);

		/// <param name="contentType">To be added.</param>
		///         <param name="handlerBundleId">To be added.</param>
		///         <param name="roles">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos14.0")]
		// NOTE: intentionally swapped handlerBundleId and roles parameters for a nicer API
		public static LSResult SetDefaultRoleHandlerForContentType (string contentType, string handlerBundleId,
			LSRoles roles = LSRoles.All)
		{
			if (contentType is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (contentType));
			if (handlerBundleId is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (handlerBundleId));

			var contentTypeHandle = CFString.CreateNative (contentType);
			var handlerBundleIdHandle = CFString.CreateNative (handlerBundleId);
			try {
				return LSSetDefaultRoleHandlerForContentType (
					contentTypeHandle,
					roles,
					handlerBundleIdHandle
				);
			} finally {
				CFString.ReleaseNative (contentTypeHandle);
				CFString.ReleaseNative (handlerBundleIdHandle);
			}
		}

		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos10.15")]
		[DllImport (Constants.CoreServicesLibrary)]
		static extern IntPtr LSCopyAllHandlersForURLScheme (IntPtr inUrlScheme);

		/// <param name="urlScheme">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos10.15", "Use 'GetApplicationUrlsForUrl' instead.")]
		public static string? []? GetAllHandlersForUrlScheme (string urlScheme)
		{
			if (urlScheme is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (urlScheme));

			var urlSchemeHandle = CFString.CreateNative (urlScheme);
			try {
				return CFArray.StringArrayFromHandle (
					LSCopyAllHandlersForURLScheme (urlSchemeHandle)
				);
			} finally {
				CFString.ReleaseNative (urlSchemeHandle);
			}
		}

		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos10.15")]
		[DllImport (Constants.CoreServicesLibrary)]
		static extern IntPtr LSCopyDefaultHandlerForURLScheme (IntPtr inUrlScheme);

		/// <param name="urlScheme">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos10.15", "Use 'GetDefaultApplicationUrlForUrl' instead.")]
		public static string? GetDefaultHandlerForUrlScheme (string urlScheme)
		{
			if (urlScheme is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (urlScheme));

			var urlSchemeHandle = CFString.CreateNative (urlScheme);
			try {
				return Runtime.GetNSObject<NSString> (
					LSCopyDefaultHandlerForURLScheme (urlSchemeHandle)
				);
			} finally {
				CFString.ReleaseNative (urlSchemeHandle);
			}
		}

		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos14.0")]
		[DllImport (Constants.CoreServicesLibrary)]
		static extern LSResult LSSetDefaultHandlerForURLScheme (IntPtr inUrlScheme, IntPtr inHandlerBundleId);

		/// <param name="urlScheme">To be added.</param>
		///         <param name="handlerBundleId">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos14.0")]
		public static LSResult SetDefaultHandlerForUrlScheme (string urlScheme, string handlerBundleId)
		{
			if (urlScheme is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (urlScheme));
			if (handlerBundleId is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (handlerBundleId));

			var urlSchemeHandle = CFString.CreateNative (urlScheme);
			var handlerBundleIdHandle = CFString.CreateNative (handlerBundleId);
			try {
				return LSSetDefaultHandlerForURLScheme (
					urlSchemeHandle,
					handlerBundleIdHandle
				);
			} finally {
				CFString.ReleaseNative (urlSchemeHandle);
				CFString.ReleaseNative (handlerBundleIdHandle);
			}
		}

		#endregion
	}
}

#endif // MONOMAC
