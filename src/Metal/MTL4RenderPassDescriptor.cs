using System;

using Foundation;
using Metal;
using ObjCRuntime;

#nullable enable

namespace Metal {
	public partial class MTL4RenderPassDescriptor {
		/// <summary>Gets or sets the custom sample positions.</summary>
		/// <value>The custom sample positions, or <see langword="null" /> if no custom sample positions are set.</value>
		/// <remarks>
		///   The getter supports a maximum of 128 sample positions. If there are more sample positions,
		///   use <see cref="GetSamplePositions(MTLSamplePosition[])" /> with a pre-allocated array instead.
		/// </remarks>
		public MTLSamplePosition []? SamplePositions {
			get {
				var array = new MTLSamplePosition [128];
				nuint count;
				unsafe {
					fixed (MTLSamplePosition* ptr = array) {
						count = GetSamplePositions ((IntPtr) ptr, (nuint) array.Length);
					}
				}
				if (count == 0)
					return null;

				Array.Resize (ref array, (int) count);
				return array;
			}
			set {
				unsafe {
					fixed (MTLSamplePosition* valuePtr = value) {
						SetSamplePositions ((IntPtr) valuePtr, (nuint) (value?.Length ?? 0));
					}
				}
			}
		}

		/// <summary>Copies the custom sample positions that were previously set into the specified array.</summary>
		/// <param name="positions">A pre-allocated array that receives the sample positions, or <see langword="null" /> to only get the number of custom sample positions.</param>
		/// <returns>The number of custom sample positions that were previously set.</returns>
		/// <remarks>The array is only modified if it's large enough to hold all the custom sample positions.</remarks>
		public nuint GetSamplePositions (MTLSamplePosition []? positions)
		{
			unsafe {
				fixed (MTLSamplePosition* ptr = positions) {
					return GetSamplePositions ((IntPtr) ptr, (nuint) (positions?.Length ?? 0));
				}
			}
		}
	}
}
