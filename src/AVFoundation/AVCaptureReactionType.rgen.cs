#pragma warning disable APL0003

using CoreFoundation;
using ObjCBindings;

#nullable enable

namespace AVFoundation {

	/// <summary>Enumerates the reaction effects that can be added to a video capture.</summary>
	[BindingType<SmartEnum>]
	[SupportedOSPlatform ("ios17.0")]
	[SupportedOSPlatform ("tvos17.0")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	public enum AVCaptureReactionType {
		/// <summary>A thumbs-up reaction.</summary>
		[Field<EnumValue> ("AVCaptureReactionTypeThumbsUp")]
		ThumbsUp,

		/// <summary>A thumbs-down reaction.</summary>
		[Field<EnumValue> ("AVCaptureReactionTypeThumbsDown")]
		ThumbsDown,

		/// <summary>A balloons reaction.</summary>
		[Field<EnumValue> ("AVCaptureReactionTypeBalloons")]
		Balloons,

		/// <summary>A heart reaction.</summary>
		[Field<EnumValue> ("AVCaptureReactionTypeHeart")]
		Heart,

		/// <summary>A fireworks reaction.</summary>
		[Field<EnumValue> ("AVCaptureReactionTypeFireworks")]
		Fireworks,

		/// <summary>A rain reaction.</summary>
		[Field<EnumValue> ("AVCaptureReactionTypeRain")]
		Rain,

		/// <summary>A confetti reaction.</summary>
		[Field<EnumValue> ("AVCaptureReactionTypeConfetti")]
		Confetti,

		/// <summary>A lasers reaction.</summary>
		[Field<EnumValue> ("AVCaptureReactionTypeLasers")]
		Lasers,
	}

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
#pragma warning restore APL0003
