// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

using CoreFoundation;
using Foundation;
using ObjCRuntime;

namespace IOBluetoothUI {

	/// <summary>Utility functions for the IOBluetoothUI framework.</summary>
	[SupportedOSPlatform ("macos")]
	[UnsupportedOSPlatform ("maccatalyst")]
	public static class IOBluetoothUIUtilities {
		[DllImport (Constants.IOBluetoothUILibrary)]
		static extern int IOBluetoothValidateHardwareWithDescription (NativeHandle cancelButtonTitle, NativeHandle descriptionText);

		/// <summary>Shows an alert if no Bluetooth hardware is available.</summary>
		/// <param name="cancelButtonTitle">The title of the cancel button of the alert.</param>
		/// <param name="descriptionText">The text to show in the alert.</param>
		/// <returns>An IOReturn status code (0 if Bluetooth hardware is available).</returns>
		public static int ValidateHardware (string? cancelButtonTitle, string? descriptionText)
		{
			var cancelButtonTitleHandle = CFString.CreateNative (cancelButtonTitle);
			var descriptionTextHandle = CFString.CreateNative (descriptionText);
			try {
				return IOBluetoothValidateHardwareWithDescription (cancelButtonTitleHandle, descriptionTextHandle);
			} finally {
				CFString.ReleaseNative (cancelButtonTitleHandle);
				CFString.ReleaseNative (descriptionTextHandle);
			}
		}
	}
}
