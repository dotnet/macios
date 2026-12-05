// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#if NATIVE_ONLY_CONSTRUCTOR
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

using Foundation;
using ObjCRuntime;

namespace MySimpleApp {
	[Register ("NativeOnlyConstructor")]
	public class NativeOnly : NSObject {
		public static NativeOnly? InitializedInstance;
		public int Value;

		[Export ("initWithValue:")]
		[MethodImpl (MethodImplOptions.NoInlining)]
		public NativeOnly (int value)
		{
			InitializedInstance = this;
			Value = value;
		}

		private NativeOnly (string unused)
		{
			UnusedConstructorDependency.Run ();
		}

		public NativeOnly (double unused)
		{
			UnusedConstructorDependency.Run ();
		}
	}

	static class UnusedConstructorDependency {
		[MethodImpl (MethodImplOptions.NoInlining)]
		public static void Run () => throw new Exception ("Unused constructor");
	}

	static class NativeOnlyConstructor {
		[DllImport ("/usr/lib/libobjc.dylib", EntryPoint = "objc_msgSend")]
		static extern IntPtr Send (IntPtr receiver, IntPtr selector);

		[DllImport ("/usr/lib/libobjc.dylib", EntryPoint = "objc_msgSend")]
		static extern IntPtr Send (IntPtr receiver, IntPtr selector, int value);

		[DllImport ("/usr/lib/libobjc.dylib", EntryPoint = "objc_msgSend")]
		static extern void Release (IntPtr receiver, IntPtr selector);

		public static void Run ()
		{
			var handle = Send (Class.GetHandle (typeof (NativeOnly)), Selector.GetHandle ("alloc"));
			handle = Send (handle, Selector.GetHandle ("initWithValue:"), 42);
			using var obj = Runtime.GetNSObject<NativeOnly> (handle);
			Release (handle, Selector.GetHandle ("release"));
			try {
				if (obj is null || obj.Value != 42 || !ReferenceEquals (obj, NativeOnly.InitializedInstance))
					throw new Exception ("Native construction did not initialize the expected wrapper.");
				if (obj.RetainCount != 1)
					throw new Exception ($"Unexpected retain count: {obj.RetainCount}");
			} finally {
				NativeOnly.InitializedInstance = null;
			}
		}
	}
}
#endif
