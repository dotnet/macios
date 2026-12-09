// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

#if !XAMCORE_5_0
using System.ComponentModel;

namespace Vision {
	public partial class VNGenerateAttentionBasedSaliencyImageRequest {
		[Obsolete ("Use 'SaliencyResults' instead. This property has the wrong result type.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		public virtual VNRecognizedTextObservation []? Results {
			[Export ("results", ArgumentSemantic.Copy)]
			get {
				// The legacy type is wrong. Keep it out of the runtime's wrapper cache
				// so both SaliencyResults and GetResults<T> can return the correct type.
				var results = NSArray.ArrayFromHandleDropNullElements (_Results, static handle => new VNRecognizedTextObservation (handle, register: false));
				GC.KeepAlive (this);
				return results;
			}
		}

		/// <summary>Gets the observations that identify the parts of the image most likely to attract attention.</summary>
		/// <value>The saliency observations, or <see langword="null" /> if the request failed.</value>
		/// <remarks>Read this property after the request has been processed.</remarks>
		public VNSaliencyImageObservation []? SaliencyResults => GetResults<VNSaliencyImageObservation> ();
	}

	public partial class VNRecognizedTextObservation {
		internal VNRecognizedTextObservation (NativeHandle handle, bool register) : base (handle, register)
		{
		}
	}

	public partial class VNRectangleObservation {
		internal VNRectangleObservation (NativeHandle handle, bool register) : base (handle, register)
		{
		}
	}

	public partial class VNDetectedObjectObservation {
		internal VNDetectedObjectObservation (NativeHandle handle, bool register) : base (handle, register)
		{
		}
	}

	public partial class VNObservation {
		internal VNObservation (NativeHandle handle, bool register) : base (handle, alloced: false, register: register)
		{
		}
	}
}
#endif
