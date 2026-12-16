// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System.IO;
using System.Runtime.InteropServices;

using Foundation;
using ObjCRuntime;

namespace NativeHostLibrary;

/// <summary>A color.</summary>
public enum Color : int {
	Red = 1,
	Green = 2,
}

[StructLayout (LayoutKind.Explicit)]
public struct ExplicitStruct {
	[FieldOffset (0)]
	public int Value;
}

[Flags]
public enum Options : uint {
	None = 0,
	First = 1,
	Second = 2,
}

public struct Point {
	public double X;
	public double Y;
}

// Outer contains Inner, which points to Outer. If Inner is declared first, C can't declare Outer before Inner is complete.
public struct Outer {
	public Inner Value;
}

public unsafe struct Inner {
	public Outer* Parent;
}

// A struct that points to itself.
public unsafe struct Node {
	public Node* Next;
	public int Value;
}

public static class Exports {
	/// <summary>Adds two numbers.</summary>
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

	[UnmanagedCallersOnly (EntryPoint = "nativehost_sum")]
	public static unsafe int Sum ([In] byte* values, int count, Options options)
	{
		var sum = 0;
		for (var i = 0; i < count; i++)
			sum += values [i];
		return sum;
	}

	[UnmanagedCallersOnly (EntryPoint = "nativehost_list_length")]
	public static unsafe int ListLength (Node* node)
	{
		var length = 0;
		for (; node is not null; node = node->Next)
			length++;
		return length;
	}

	// Inner can't be declared in C (see above), so this function is exported, but it's not in the header.
	[UnmanagedCallersOnly (EntryPoint = "nativehost_inner")]
	public static unsafe int InnerValue (Inner* inner)
	{
		return inner is null ? 0 : 1;
	}

	// Not public, so this shouldn't be exported.
	[UnmanagedCallersOnly (EntryPoint = "nativehost_internal")]
	internal static int Internal ()
	{
		return 42;
	}
}

/// <summary>Greets people.</summary>
[Register ("NHGreeter")]
public class Greeter : NSObject {
	/// <summary>Returns a greeting.</summary>
	[Export ("greet:")]
	public string Greet (string name)
	{
		return $"Hello, {name}!";
	}

	[Export ("count")]
	public nint Count { get; set; }

	[Export ("greetOrNull:")]
	public string? GreetOrNull (string? name)
	{
		return name is null ? null : Greet (name);
	}

	[Export ("names")]
	public string [] Names { get; set; } = [];

	[Export ("location")]
	public CoreLocation.CLLocation? Location { get; set; }
}
