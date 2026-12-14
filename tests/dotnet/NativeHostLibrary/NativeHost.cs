// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.IO;
using System.Runtime.InteropServices;

using Foundation;
using ObjCRuntime;

namespace NativeHostLibrary;

public enum Color : int {
	Red = 1,
	Green = 2,
}

[StructLayout (LayoutKind.Explicit)]
public struct ExplicitStruct {
	[FieldOffset (0)]
	public int Value;
}

public struct Point {
	public double X;
	public double Y;
}

public static class Exports {
	[UnmanagedCallersOnly (EntryPoint = "nativehost_add")]
	public static int Add (int a, int b)
	{
		return a + b;
	}

	[UnmanagedCallersOnly (EntryPoint = "nativehost_midpoint")]
	public static Point Midpoint (Point a, Point b)
	{
		return new Point { X = (a.X + b.X) / 2, Y = (a.Y + b.Y) / 2 };
	}

	[UnmanagedCallersOnly (EntryPoint = "nativehost_get_color")]
	public static Color GetColor (int value)
	{
		return value == 1 ? Color.Red : Color.Green;
	}

	[UnmanagedCallersOnly (EntryPoint = "nativehost_invoke_callback")]
	public static unsafe int InvokeCallback (delegate* unmanaged<int, int> callback, int value)
	{
		return callback (value);
	}

	[UnmanagedCallersOnly (EntryPoint = "nativehost_get_handle")]
	public static IntPtr GetHandle ()
	{
		return new Greeter ().Handle;
	}

	// Returns the contents of a resource in the framework, as a UTF-8 string that must be freed with dotnet_host_free.
	[UnmanagedCallersOnly (EntryPoint = "nativehost_get_resource")]
	public static IntPtr GetResource ()
	{
		var bundle = NSBundle.FromClass (new Class (typeof (Greeter)));
		var path = bundle.PathForResource ("NativeHostResource", "txt");
		return Marshal.StringToCoTaskMemUTF8 (File.ReadAllText (path!));
	}

	// The explicit layout can't be represented in C, so this function is exported, but it's not in the header.
	[UnmanagedCallersOnly (EntryPoint = "nativehost_explicit_struct")]
	public static int ExplicitStructValue (ExplicitStruct value)
	{
		return value.Value;
	}

	// Not public, so this shouldn't be exported.
	[UnmanagedCallersOnly (EntryPoint = "nativehost_internal")]
	internal static int Internal ()
	{
		return 42;
	}
}

[Register ("NHGreeter")]
public class Greeter : NSObject {
	[Export ("greet:")]
	public string Greet (string name)
	{
		return $"Hello, {name}!";
	}

	[Export ("count")]
	public nint Count { get; set; }
}
