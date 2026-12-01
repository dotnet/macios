// 
// CFArray.cs: P/Invokes for CFArray
//
// Authors:
//    Mono Team
//    Rolf Bjarne Kvinge (rolf@xamarin.com)
//
//     
// Copyright 2010 Novell, Inc
// Copyright 2012-2014 Xamarin Inc. All rights reserved.
//
// Permission is hereby granted, free of charge, to any person obtaining
// a copy of this software and associated documentation files (the
// "Software"), to deal in the Software without restriction, including
// without limitation the rights to use, copy, modify, merge, publish,
// distribute, sublicense, and/or sell copies of the Software, and to
// permit persons to whom the Software is furnished to do so, subject to
// the following conditions:
// 
// The above copyright notice and this permission notice shall be
// included in all copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
// EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
// MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND
// NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE
// LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION
// OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION
// WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
//

using System.Collections.Generic;

using CFIndex = System.IntPtr;
using CFArrayRef = System.IntPtr;
using CFAllocatorRef = System.IntPtr;

#nullable enable

namespace CoreFoundation {

	// interesting bits: https://github.com/opensource-apple/CF/blob/master/CFArray.c
	public partial class CFArray : NativeObject {

		// this cache the handle instead of issuing a native call
		internal static NativeHandle CFNullHandle = _CFNullHandle;

		[Preserve (Conditional = true)]
		internal CFArray (NativeHandle handle, bool owns)
			: base (handle, owns)
		{
		}

		[DllImport (Constants.CoreFoundationLibrary, EntryPoint = "CFArrayGetTypeID")]
		internal extern static /* CFTypeID */ nint GetTypeID ();

		static IntPtr kCFTypeArrayCallbacks_ptr = _CFTypeArrayCallbacks;

		internal static CFArray FromIntPtrs (params NativeHandle [] values)
		{
			ArgumentNullException.ThrowIfNull (values);
			return new CFArray (Create (values), true);
		}

		internal static CFArray FromNativeObjects (params INativeObject [] values)
		{
			return new CFArray (CreateNonNullNativeObjects (values), true);
		}

		internal static CFArray? FromNullableNativeObjects (params INativeObject []? values)
		{
			if (values is null)
				return null;
			return new CFArray (CreateNonNullNativeObjects (values), true);
		}

		static NativeHandle CreateNonNullNativeObjects (INativeObject [] values)
		{
			ArgumentNullException.ThrowIfNull (values);
			for (var i = 0; i < values.Length; i++) {
				if (values [i] is null)
					throw new ArgumentNullException (nameof (values), $"Element [{i}] is null");
			}
			return Create (values);
		}

		public nint Count {
			get { return GetCount (GetCheckedHandle ()); }
		}

		[DllImport (Constants.CoreFoundationLibrary)]
		extern static /* CFArrayRef */ IntPtr CFArrayCreate (/* CFAllocatorRef */ IntPtr allocator, /* void** */ IntPtr values, nint numValues, /* CFArrayCallBacks* */ IntPtr callBacks);

		[DllImport (Constants.CoreFoundationLibrary)]
		internal extern static /* void* */ IntPtr CFArrayGetValueAtIndex (/* CFArrayRef */ IntPtr theArray, /* CFIndex */ nint idx);

		public NativeHandle GetValue (nint index)
		{
			return CFArrayGetValueAtIndex (GetCheckedHandle (), index);
		}

		internal static unsafe NativeHandle Create (params NativeHandle []? values)
		{
			if (values is null)
				return NativeHandle.Zero;
			fixed (NativeHandle* pv = values) {
				return CFArrayCreate (IntPtr.Zero,
						(IntPtr) pv,
						values.Length,
						kCFTypeArrayCallbacks_ptr);
			}
		}

		/// <summary>Creates a native array from managed native objects.</summary>
		/// <param name="values">The objects to include. Null elements are represented by <see cref="NSNull" />.</param>
		/// <returns>An owned native array handle, or <see cref="NativeHandle.Zero" /> if <paramref name="values" /> is null. The caller must release a nonzero handle.</returns>
		public static unsafe NativeHandle Create (params INativeObject? []? values)
		{
			if (values is null)
				return NativeHandle.Zero;
			int c = values.Length;
			var _values = c <= 256 ? stackalloc IntPtr [c] : new IntPtr [c];
			for (int i = 0; i < c; ++i)
				_values [i] = values [i]?.Handle ?? CFNullHandle;
			IntPtr rv;
			fixed (IntPtr* pv = _values)
				rv = CFArrayCreate (IntPtr.Zero, (IntPtr) pv, c, kCFTypeArrayCallbacks_ptr);
			GC.KeepAlive (values);
			return rv;
		}

		/// <summary>Creates a native array containing one native array for each row of a jagged array.</summary>
		/// <param name="items">The rows of native objects. Rows and their elements must not be null.</param>
		/// <returns>An owned native array handle, or <see cref="NativeHandle.Zero" /> if <paramref name="items" /> is null. The caller must release a nonzero handle.</returns>
		/// <exception cref="ArgumentNullException">A row or an element is null.</exception>
		public static NativeHandle Create (params INativeObject [] []? items)
		{
			if (items is null)
				return NativeHandle.Zero;
			var rows = new NativeHandle [items.Length];
			try {
				for (var i = 0; i < items.Length; i++) {
					var row = items [i];
					if (row is null)
						throw new ArgumentNullException (nameof (items), $"Element [{i}] is null");
					for (var j = 0; j < row.Length; j++) {
						if (row [j] is null)
							throw new ArgumentNullException (nameof (items), $"Element [{i}][{j}] is null");
					}
					rows [i] = Create (row);
				}
				return Create (rows);
			} finally {
				foreach (var row in rows)
					CFObject.SafeRelease (row);
			}
		}

		/// <summary>Creates a nested native array from a two-dimensional array of native objects.</summary>
		/// <param name="items">The native objects, indexed by column and then row. Elements must not be null.</param>
		/// <returns>An owned native array handle, or <see cref="NativeHandle.Zero" /> if <paramref name="items" /> is null. The caller must release a nonzero handle.</returns>
		/// <exception cref="ArgumentNullException">An element is null.</exception>
		public static NativeHandle Create (INativeObject [,]? items)
		{
			if (items is null)
				return NativeHandle.Zero;
			var width = items.GetLength (0);
			var height = items.GetLength (1);
			var rows = new INativeObject [height] [];
			for (var y = 0; y < height; y++) {
				var row = new INativeObject [width];
				for (var x = 0; x < width; x++)
					row [x] = items [x, y];
				rows [y] = row;
			}
			return Create (rows);
		}

		/// <summary>Create a <see cref="CFArray" /> from an array of strings.</summary>
		/// <param name="values">The array of strings.</param>
		/// <returns>An unmanaged handle to the new <see cref="CFArray" />, or <see cref="NativeHandle.Zero" /> if <paramref name="values" /> is null.</returns>
		/// <remarks>
		///   <para>If any string in <paramref name="values" /> is null, a <see cref="NSNull" /> entry will be created for that element.</para>
		///   <para>The caller must release the returned handle.</para>
		/// </remarks>
		public static unsafe NativeHandle Create (params string? []? values)
		{
			return Create ((IReadOnlyList<string?>?) values);
		}

		/// <summary>Create a <see cref="CFArray" /> from a list of strings.</summary>
		/// <param name="values">The list of strings.</param>
		/// <returns>An unmanaged handle to the new <see cref="CFArray" />, or <see cref="NativeHandle.Zero" /> if <paramref name="values" /> is null.</returns>
		/// <remarks>
		///   <para>If any string in <paramref name="values" /> is null, a <see cref="NSNull" /> entry will be created for that element.</para>
		///   <para>The caller must release the returned handle.</para>
		/// </remarks>
		public static unsafe NativeHandle Create (IReadOnlyList<string?>? values)
		{
			if (values is null)
				return NativeHandle.Zero;
			var c = values.Count;
			var _values = c <= 256 ? stackalloc IntPtr [c] : new IntPtr [c];
			for (var i = 0; i < c; ++i)
				_values [i] = values [i] is null ? CFNullHandle : CFString.CreateNative (values [i]);
			fixed (IntPtr* pv = _values)
				return CFArrayCreate (IntPtr.Zero, (IntPtr) pv, c, kCFTypeArrayCallbacks_ptr);
		}

		/// <summary>Create a <see cref="CFArray" /> from an array of strings.</summary>
		/// <param name="items">The array of strings.</param>
		/// <returns>A new <see cref="CFArray" /> containing the strings.</returns>
		/// <remarks>If any string in <paramref name="items" /> is null, a <see cref="NSNull" /> entry will be created for that element.</remarks>
		public static CFArray FromStrings (params string? [] items)
		{
			ArgumentNullException.ThrowIfNull (items);
			return new CFArray (Create (items), true);
		}

		[DllImport (Constants.CoreFoundationLibrary, EntryPoint = "CFArrayGetCount")]
		internal extern static /* CFIndex */ nint GetCount (/* CFArrayRef */ IntPtr theArray);

		[DllImport (Constants.CoreFoundationLibrary)]
		extern static CFArrayRef CFArrayCreateCopy (CFAllocatorRef allocator, CFArrayRef theArray);

		internal CFArray Clone () => new CFArray (CFArrayCreateCopy (IntPtr.Zero, GetCheckedHandle ()), true);

		[DllImport (Constants.CoreFoundationLibrary)]
		internal extern static void CFArrayGetValues (/* CFArrayRef */ IntPtr theArray, CFRange range, /* const void ** */ IntPtr values);

		// identical signature to NSArray API
		static unsafe public string? []? StringArrayFromHandle (NativeHandle handle)
		{
			return ArrayFromHandleFunc (handle, CFString.FromHandle);
		}

		static unsafe public string? []? StringArrayFromHandle (NativeHandle handle, bool releaseHandle)
		{
			var rv = StringArrayFromHandle (handle);
			if (releaseHandle && handle != NativeHandle.Zero)
				CFObject.CFRelease (handle);
			return rv;
		}

		// identical signature to NSArray API
		static public T? []? ArrayFromHandle<T> (NativeHandle handle) where T : class, INativeObject
		{
			var rv = ArrayFromHandleFunc<T> (handle, DefaultConvert<T>);
			return rv;
		}

		static public T? []? ArrayFromHandle<T> (NativeHandle handle, bool releaseHandle) where T : class, INativeObject
		{
			var rv = ArrayFromHandle<T> (handle);
			if (releaseHandle && handle != NativeHandle.Zero)
				CFObject.CFRelease (handle);
			return rv;
		}

		static T DefaultConvert<T> (NativeHandle handle) where T : class, INativeObject
		{
			if (handle != CFNullHandle)
				return Runtime.GetINativeObject<T> (handle, forced_type: false, owns: false)!;
			return null!;
		}

		// identical signature to NSArray API
		static public T []? ArrayFromHandleFunc<T> (NativeHandle handle, Func<NativeHandle, T> createObject)
		{
			if (handle == NativeHandle.Zero)
				return null;

			var c = (int) GetCount (handle);
			if (c == 0)
				return Array.Empty<T> ();

			var buffer = c <= 256 ? stackalloc IntPtr [c] : new IntPtr [c];
			unsafe {
				fixed (void* ptr = buffer)
					CFArrayGetValues (handle, new CFRange (0, c), (IntPtr) ptr);
			}

			var ret = new T [c];
			for (var i = 0; i < c; i++) {
				ret [i] = createObject (buffer [i]);
			}
			return ret;
		}

		static public T []? ArrayFromHandleFunc<T> (NativeHandle handle, Func<NativeHandle, T> createObject, bool releaseHandle)
		{
			var rv = ArrayFromHandleFunc<T> (handle, createObject);
			if (releaseHandle && handle != IntPtr.Zero)
				CFObject.CFRelease (handle);
			return rv;
		}
	}
}
