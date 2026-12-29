// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Runtime.InteropServices;
using FactoryWrappers;
using Foundation;
using ObjCRuntime;

public sealed class InheritedWrapper : FactoryBase<InheritedWrapper> { }

public class FactoryReceiver : NSObject {
	public IntPtr ExpectedHandle { get; set; }
	public bool Valid { get; private set; }

	[Export ("accept:inherited:ref:inheritedRef:out:inheritedOut:")]
	public void Accept (DirectWrapper? value, InheritedWrapper? inherited, ref DirectWrapper? refValue, ref InheritedWrapper? inheritedRef, out DirectWrapper? outValue, out InheritedWrapper? inheritedOut)
	{
		Valid = (value?.Handle ?? NativeHandle.Zero) == ExpectedHandle
			&& (inherited?.Handle ?? NativeHandle.Zero) == ExpectedHandle
			&& (refValue?.Handle ?? NativeHandle.Zero) == ExpectedHandle
			&& (inheritedRef?.Handle ?? NativeHandle.Zero) == ExpectedHandle
			&& (value is null || !value.Owns)
			&& (inherited is null || !inherited.Owns)
			&& (refValue is null || !refValue.Owns)
			&& (inheritedRef is null || !inheritedRef.Owns);
		refValue = Runtime.GetCreatableNativeObject<DirectWrapper> ((IntPtr) 0x5678, false);
		inheritedRef = Runtime.GetCreatableNativeObject<InheritedWrapper> ((IntPtr) 0x5678, false);
		outValue = value;
		inheritedOut = inherited;
	}
}

class Program {
	[DllImport ("/usr/lib/libobjc.dylib", EntryPoint = "objc_msgSend")]
	static extern void Send (IntPtr receiver, IntPtr selector, IntPtr value, IntPtr inherited, ref IntPtr refValue, ref IntPtr inheritedRef, out IntPtr outValue, out IntPtr inheritedOut);

	static void Main ()
	{
		var handle = (IntPtr) 0x1234;
		foreach (var owns in new [] { false, true }) {
			var direct = Runtime.GetINativeObject<DirectWrapper> (handle, owns);
			if (direct is null || direct.Handle != handle || direct.Owns != owns)
				throw new InvalidOperationException ("The private cross-assembly factory was not called correctly.");
			var inherited = Runtime.GetINativeObject<InheritedWrapper> (handle, owns);
			if (inherited is null || inherited.Handle != handle || inherited.Owns != owns)
				throw new InvalidOperationException ("The inherited cross-assembly factory was not called correctly.");
			var closed = Runtime.GetINativeObject<ClosedSelfWrapper<int>> (handle, owns);
			if (closed is null || closed.Handle != handle || closed.Owns != owns)
				throw new InvalidOperationException ("The closed-self factory was not called correctly.");
		}
		if (Runtime.GetCreatableNativeObject<DirectWrapper> (IntPtr.Zero, false) is not null)
			throw new InvalidOperationException ("A zero handle must return null.");
		if (Runtime.GetINativeObject<ClosedSelfWrapper<int>> (IntPtr.Zero, false) is not null)
			throw new InvalidOperationException ("A zero handle must not call the closed-self factory.");
		using var receiver = new FactoryReceiver ();
		var selector = Selector.GetHandle ("accept:inherited:ref:inheritedRef:out:inheritedOut:");
		foreach (var input in new [] { handle, IntPtr.Zero }) {
			receiver.ExpectedHandle = input;
			var refValue = input;
			var inheritedRef = input;
			Send (receiver.Handle, selector, input, input, ref refValue, ref inheritedRef, out var outValue, out var inheritedOut);
			if (!receiver.Valid || refValue != (IntPtr) 0x5678 || inheritedRef != (IntPtr) 0x5678 || outValue != input || inheritedOut != input)
				throw new InvalidOperationException ("Exported scalar/ref/out parameters did not use the requested factories.");
		}
		Console.WriteLine (Environment.GetEnvironmentVariable ("MAGIC_WORD"));
	}
}
