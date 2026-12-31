// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using CoreFoundation;

#nullable enable

namespace AVFoundation {

	public static class AVCaptureReactionType_Extensions {
		[DllImport (Constants.AVFoundationLibrary)]
		[SupportedOSPlatform ("ios17.0")]
		[SupportedOSPlatform ("tvos17.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		static extern IntPtr AVCaptureReactionSystemImageNameForType (IntPtr reactionType);

		/// <summary>Get the name of the system image that is the recommended iconography for the specified reaction type.</summary>
		/// <param name="reactionType">The reaction type whose system image should be returned.</param>
		/// <returns>The name of the system image that is the recommended iconography for the specified reaction type.</returns>
		[SupportedOSPlatform ("ios17.0")]
		[SupportedOSPlatform ("tvos17.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		public static string GetSystemImage (this AVCaptureReactionType reactionType)
		{
			var constant = reactionType.GetConstant ();
			var image = AVCaptureReactionSystemImageNameForType (constant.GetHandle ());
			GC.KeepAlive (constant);
			return CFString.FromHandle (image, false)!;
		}
	}
}
