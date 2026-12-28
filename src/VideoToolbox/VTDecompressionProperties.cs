// 
// VTDecompressionProperties.cs: Strongly Typed dictionary for VTDecompressionPropertyKey 
//
// Authors: Alex Soto (alex.soto@xamarin.com)
//     
// Copyright 2015 Xamarin Inc.
//

#nullable enable

using System.Collections.Generic;

using CoreFoundation;
using CoreMedia;
using CoreVideo;

namespace VideoToolbox {
	public partial class VTDecompressionProperties {
		/// <summary>Gets or sets the pixel buffer pool stored in the decompression properties dictionary.</summary>
		/// <value>The pixel buffer pool, or <see langword="null" /> if not set. Setting <see langword="null" /> removes the entry.</value>
		/// <remarks>Changing this dictionary entry does not replace a decompression session's pixel buffer pool.</remarks>
		public CVPixelBufferPool? PixelBufferPool {
			get {
				return TryGetNativeValue (VTDecompressionPropertyKey.PixelBufferPool, out var handle) ? Runtime.GetCreatableNativeObject<CVPixelBufferPool> (handle, false) : null;
			}
			set {
				SetNativeValue (VTDecompressionPropertyKey.PixelBufferPool, value);
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public VTFieldMode FieldMode {
			get {
				var key = GetNSStringValue (VTDecompressionPropertyKey.FieldMode);

				if (key is null)
					return VTFieldMode.Unset;
				if (key == VTDecompressionPropertyKey.FieldMode_BothFields)
					return VTFieldMode.BothFields;
				if (key == VTDecompressionPropertyKey.FieldMode_TopFieldOnly)
					return VTFieldMode.TopFieldOnly;
				if (key == VTDecompressionPropertyKey.FieldMode_BottomFieldOnly)
					return VTFieldMode.BottomFieldOnly;
				if (key == VTDecompressionPropertyKey.FieldMode_SingleField)
					return VTFieldMode.SingleField;
				if (key == VTDecompressionPropertyKey.FieldMode_DeinterlaceFields)
					return VTFieldMode.DeinterlaceFields;
				return VTFieldMode.Unset;
			}
			set {
				switch (value) {
				case VTFieldMode.BothFields:
					SetStringValue (VTDecompressionPropertyKey.FieldMode, VTDecompressionPropertyKey.FieldMode_BothFields);
					break;
				case VTFieldMode.TopFieldOnly:
					SetStringValue (VTDecompressionPropertyKey.FieldMode, VTDecompressionPropertyKey.FieldMode_TopFieldOnly);
					break;
				case VTFieldMode.BottomFieldOnly:
					SetStringValue (VTDecompressionPropertyKey.FieldMode, VTDecompressionPropertyKey.FieldMode_BottomFieldOnly);
					break;
				case VTFieldMode.SingleField:
					SetStringValue (VTDecompressionPropertyKey.FieldMode, VTDecompressionPropertyKey.FieldMode_SingleField);
					break;
				case VTFieldMode.DeinterlaceFields:
					SetStringValue (VTDecompressionPropertyKey.FieldMode, VTDecompressionPropertyKey.FieldMode_DeinterlaceFields);
					break;
				default:
					SetStringValue (VTDecompressionPropertyKey.FieldMode, null);
					break;
				}
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public VTDeinterlaceMode DeinterlaceMode {
			get {
				var key = GetNSStringValue (VTDecompressionPropertyKey.DeinterlaceMode);

				if (key is null)
					return VTDeinterlaceMode.Unset;
				if (key == VTDecompressionPropertyKey.DeinterlaceMode_VerticalFilter)
					return VTDeinterlaceMode.VerticalFilter;
				if (key == VTDecompressionPropertyKey.DeinterlaceMode_Temporal)
					return VTDeinterlaceMode.Temporal;
				return VTDeinterlaceMode.Unset;
			}
			set {
				switch (value) {
				case VTDeinterlaceMode.VerticalFilter:
					SetStringValue (VTDecompressionPropertyKey.DeinterlaceMode, VTDecompressionPropertyKey.DeinterlaceMode_VerticalFilter);
					break;
				case VTDeinterlaceMode.Temporal:
					SetStringValue (VTDecompressionPropertyKey.DeinterlaceMode, VTDecompressionPropertyKey.DeinterlaceMode_Temporal);
					break;
				default:
					SetStringValue (VTDecompressionPropertyKey.DeinterlaceMode, null);
					break;
				}
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public VTOnlyTheseFrames OnlyTheseFrames {
			get {
				var key = GetNSStringValue (VTDecompressionPropertyKey.OnlyTheseFrames);

				if (key is null)
					return VTOnlyTheseFrames.Unset;
				if (key == VTDecompressionPropertyKey.OnlyTheseFrames_AllFrames)
					return VTOnlyTheseFrames.AllFrames;
				if (key == VTDecompressionPropertyKey.OnlyTheseFrames_NonDroppableFrames)
					return VTOnlyTheseFrames.NonDroppableFrames;
				if (key == VTDecompressionPropertyKey.OnlyTheseFrames_IFrames)
					return VTOnlyTheseFrames.IFrames;
				if (key == VTDecompressionPropertyKey.OnlyTheseFrames_KeyFrames)
					return VTOnlyTheseFrames.KeyFrames;
				return VTOnlyTheseFrames.Unset;
			}
			set {
				switch (value) {
				case VTOnlyTheseFrames.AllFrames:
					SetStringValue (VTDecompressionPropertyKey.OnlyTheseFrames, VTDecompressionPropertyKey.OnlyTheseFrames_AllFrames);
					break;
				case VTOnlyTheseFrames.NonDroppableFrames:
					SetStringValue (VTDecompressionPropertyKey.OnlyTheseFrames, VTDecompressionPropertyKey.OnlyTheseFrames_NonDroppableFrames);
					break;
				case VTOnlyTheseFrames.IFrames:
					SetStringValue (VTDecompressionPropertyKey.OnlyTheseFrames, VTDecompressionPropertyKey.OnlyTheseFrames_IFrames);
					break;
				case VTOnlyTheseFrames.KeyFrames:
					SetStringValue (VTDecompressionPropertyKey.OnlyTheseFrames, VTDecompressionPropertyKey.OnlyTheseFrames_KeyFrames);
					break;
				default:
					SetStringValue (VTDecompressionPropertyKey.OnlyTheseFrames, null);
					break;
				}
			}
		}
	}
}
