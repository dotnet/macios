// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Runtime.InteropServices;

using Foundation;

namespace NativeHostLibrary;

public enum Color : int {
	Red = 1,
	Green = 2,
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
