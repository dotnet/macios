#if !COREBUILD

#nullable enable

namespace Metal {
	public partial class MTLRenderPassDescriptor {
		/// <summary>Sets the programmable sample positions with data from <paramref name="positions" />.</summary>
		/// <param name="positions">The positions to set.</param>
		public unsafe void SetSamplePositions (MTLSamplePosition [] positions)
		{
			fixed (void* handle = positions)
				SetSamplePositions ((IntPtr) handle, (nuint) (positions?.Length ?? 0));
		}

		/// <summary>Fills <paramref name="positions" /> with programmable sample positions.</summary>
		/// <param name="positions">An array to fill with sample positions, or <see langword="null" /> to only get the number of custom sample positions.</param>
		/// <returns>The number of custom sample positions that were previously set.</returns>
		/// <remarks>The array is only modified if it's large enough to hold all the custom sample positions.</remarks>
		public unsafe nuint GetSamplePositions (MTLSamplePosition [] positions)
		{
			fixed (void* handle = positions) {
				nuint count = GetSamplePositions ((IntPtr) handle, (nuint) (positions?.Length ?? 0));
				return count;
			}
		}
	}
}
#endif
