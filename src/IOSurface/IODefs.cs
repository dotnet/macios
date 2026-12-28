//
// IOSurface
//
// Authors: 
//    Miguel de Icaza (miguel@xamarin.com)
//
// Copyright 2017 Microsoft
//

#nullable enable

namespace IOSurface {

	/// <summary>Options for locking and unlocking an <see cref="IOSurface" />.</summary>
	public enum IOSurfaceLockOptions : uint {
		/// <summary>The data won't be modified while the lock is held, so existing caches of the contents don't need to be invalidated. Pass this option both when locking and when unlocking.</summary>
		ReadOnly = 1,
		/// <summary>Fail the lock instead of doing a potentially expensive synchronization, such as reading the contents back from the GPU into system memory.</summary>
		AvoidSync = 2,
	}

	/// <summary>The purgeability states of an <see cref="IOSurface" />, which determine whether the system can discard its contents to free memory.</summary>
	public enum IOSurfacePurgeabilityState : uint {
		/// <summary>The surface is non-volatile: the system won't discard its contents.</summary>
		NonVolatile = 0,
		/// <summary>The surface is volatile: the system may discard its contents.</summary>
		Volatile = 1,
		/// <summary>The contents of the surface are discarded immediately. When returned as the previous state, it means the contents were discarded.</summary>
		Empty = 2,
		/// <summary>Don't change the state; only return the current state.</summary>
		KeepCurrent = 3,
	}

	// To be used with kIOSurfaceCacheMode or IOSurfacePropertyKeyCacheMode
	/// <summary>CPU cache modes for the memory of an <see cref="IOSurface" />.</summary>
	public enum IOSurfaceMemoryMap {
		/// <summary>The default cache mode.</summary>
		DefaultCache = 0,
		/// <summary>Caching is disabled.</summary>
		InhibitCache = 1 << 8,
		/// <summary>Write-through caching: writes go to both the cache and memory.</summary>
		WriteThruCache = 2 << 8,
		/// <summary>Copy-back (write-back) caching: writes go to the cache and are copied to memory later.</summary>
		CopybackCache = 3 << 8,
		/// <summary>Write-combined memory, optimized for data that the CPU writes but never reads.</summary>
		WriteCombineCache = 4 << 8,
		/// <summary>Copy-back caching for the inner cache levels only.</summary>
		CopybackInnerCache = 5 << 8,
	};


}
