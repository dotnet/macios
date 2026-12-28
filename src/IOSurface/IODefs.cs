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

	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	public enum IOSurfacePurgeabilityState : uint {
		/// <summary>To be added.</summary>
		NonVolatile = 0,
		/// <summary>To be added.</summary>
		Volatile = 1,
		/// <summary>To be added.</summary>
		Empty = 2,
		/// <summary>To be added.</summary>
		KeepCurrent = 3,
	}

	// To be used with kIOSurfaceCacheMode or IOSurfacePropertyKeyCacheMode
	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	public enum IOSurfaceMemoryMap {
		/// <summary>To be added.</summary>
		DefaultCache = 0,
		/// <summary>To be added.</summary>
		InhibitCache = 1 << 8,
		/// <summary>To be added.</summary>
		WriteThruCache = 2 << 8,
		/// <summary>To be added.</summary>
		CopybackCache = 3 << 8,
		/// <summary>To be added.</summary>
		WriteCombineCache = 4 << 8,
		/// <summary>To be added.</summary>
		CopybackInnerCache = 5 << 8,
	};


}
