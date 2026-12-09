// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

#if !XAMCORE_5_0
using System.ComponentModel;
using System.Runtime.Versioning;

namespace Vision {
	public partial class VNGenerateAttentionBasedSaliencyImageRequest {
		[Obsolete ("Use 'SaliencyResults' instead. This property has the wrong result type.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		[SupportedOSPlatform ("ios15.0")]
		[SupportedOSPlatform ("tvos15.0")]
		[SupportedOSPlatform ("maccatalyst15.0")]
		[SupportedOSPlatform ("macos")]
		public virtual VNRecognizedTextObservation []? Results {
			[Export ("results", ArgumentSemantic.Copy)]
			get => GetSaliencyResults<VNRecognizedTextObservation> ();
		}

		/// <summary>Gets the observations that identify the parts of the image most likely to attract attention.</summary>
		/// <value>The saliency observations, or <see langword="null" /> if the request failed.</value>
		/// <remarks>Read this property after the request has been processed.</remarks>
		[SupportedOSPlatform ("ios15.0")]
		[SupportedOSPlatform ("tvos15.0")]
		[SupportedOSPlatform ("maccatalyst15.0")]
		[SupportedOSPlatform ("macos")]
		public VNSaliencyImageObservation []? SaliencyResults => GetSaliencyResults<VNSaliencyImageObservation> ();

		T []? GetSaliencyResults<T> () where T : VNObservation
		{
			// Both getters read the same native objects. A wrapper cached by either getter
			// must not prevent the other getter from returning its declared managed type.
			var results = NSArray.ArrayFromHandleDropNullElements<T> (_Results, static handle =>
				Runtime.GetINativeObject<T> (handle, forced_type: true, owns: false)
				?? throw new InvalidOperationException ("Vision returned a null observation."));
			GC.KeepAlive (this);
			return results;
		}
	}
}
#endif
