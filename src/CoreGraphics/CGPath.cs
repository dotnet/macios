// 
// CGPath.cs: Implements the managed CGPath
//
// Authors: Mono Team
//     
// Copyright 2009 Novell, Inc
// Copyright 2011-2014 Xamarin Inc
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

#nullable enable

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

using CoreFoundation;

namespace CoreGraphics {

	// untyped enum -> CGPath.h
	/// <summary>The type of an element in a CGPath.</summary>
	///     <remarks>This is used by the callback function invoked by the CGPath.Apply method.</remarks>
	public enum CGPathElementType {
		/// <summary>This is a MoveTo operation, one point parameter.</summary>
		MoveToPoint,
		/// <summary>This is a LineTo operation, one point parameter.</summary>
		AddLineToPoint,
		/// <summary>This is an AddQuadCurveTo operation, two point parameters.</summary>
		AddQuadCurveToPoint,
		/// <summary>This is an AddCurveTo operation, three point parameters.</summary>
		AddCurveToPoint,
		/// <summary>This is a close subpath operation.</summary>
		CloseSubpath,
	}

	/// <summary>An individual element on a CGPath.</summary>
	///     <remarks>
	///       <para>
	/// Depending on the value of Type, you will use the values in Point1, Point2 and Point3.
	/// </para>
	///       <para>
	///         <list type="table">
	///           <listheader>
	///             <term>CGPathElementType</term>
	///             <description>Description</description>
	///           </listheader>
	///           <item>
	///             <term>CloseSubpath</term>
	///             <description>The end of a subpath.</description>
	///           </item>
	///           <item>
	///             <term>MoveToPoint, AddLineToPoint</term>
	///             <description>Use the Point1 value.</description>
	///           </item>
	///           <item>
	///             <term>AddQuadCurveToPoint</term>
	///             <description>Use the Point1 and Point2 values.</description>
	///           </item>
	///           <item>
	///             <term>AddCurveToPoint</term>
	///             <description>Use the Point1, Point2 and Point3 values.</description>
	///           </item>
	///         </list>
	///       </para>
	///     </remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	// CGPath.h
	public struct CGPathElement {
		/// <summary>Determines the type of path element.</summary>
		///         <remarks>Depending on the value, the values of Point1, Point2 and Point3 will be valid.</remarks>
		public CGPathElementType Type;

		/// <param name="t">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CGPathElement (int t)
		{
			Type = (CGPathElementType) t;
			Point1 = Point2 = Point3 = CGPoint.Empty;
		}

		// Set for MoveToPoint, AddLineToPoint, AddQuadCurveToPoint, AddCurveToPoint
		/// <summary>First point.</summary>
		///         <remarks>Used by MoveToPoint, AddLineToPoint, AddQuadCurveToPoint, AddCurveToPoint.</remarks>
		public CGPoint Point1;

		// Set for AddQuadCurveToPoint, AddCurveToPoint
		/// <summary>Second point.</summary>
		///         <remarks>AddQuadCurveToPoint, AddCurveToPoint.</remarks>
		public CGPoint Point2;

		// Set for AddCurveToPoint
		/// <summary>Third point.</summary>
		///         <remarks>Used by AddCurveToPoint.</remarks>
		public CGPoint Point3;
	}

	/// <summary>A drawing path is made up of lines, arcs, beziers that can be used to paint.</summary>
	///     <remarks>To be added.</remarks>
	///     <related type="sample" href="https://github.com/xamarin/ios-samples/tree/master/WeatherMap/">WeatherMap</related>
	///     <related type="sample" href="https://github.com/xamarin/ios-samples/tree/master/CoreAnimation/">Example_CoreAnimation</related>
	///     <related type="sample" href="https://github.com/xamarin/ios-samples/tree/master/Drawing/">Example_Drawing</related>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CGPath : NativeObject {
#if !COREBUILD
		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static /* CGMutablePathRef */ IntPtr CGPathCreateMutable ();

		/// <summary>Creates an empty <see cref="CoreGraphics.CGPath" />.</summary>
		///         <remarks>To be added.</remarks>
		public CGPath ()
			: base (CGPathCreateMutable (), true)
		{
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static /* CGMutablePathRef */ IntPtr CGPathCreateMutableCopyByTransformingPath (/* CGPathRef */ IntPtr path, /* const CGAffineTransform* */ CGAffineTransform* transform);

		/// <summary>Creates a mutable copy of a path with a transformation applied to its points.</summary>
		/// <param name="reference">The path to copy.</param>
		/// <param name="transform">The transformation to apply to the copied points.</param>
		/// <exception cref="ArgumentNullException"><paramref name="reference" /> is <see langword="null" />.</exception>
		public unsafe CGPath (CGPath reference, CGAffineTransform transform)
			: this (reference, in transform)
		{
		}

		/// <summary>Creates a mutable copy of a path with a transformation applied to its points.</summary>
		/// <param name="reference">The path to copy.</param>
		/// <param name="transform">The transformation to apply to the copied points.</param>
		/// <exception cref="ArgumentNullException"><paramref name="reference" /> is <see langword="null" />.</exception>
		public unsafe CGPath (CGPath reference, in CGAffineTransform transform)
			: base (CreateMutableCopy (reference, in transform), true)
		{
			GC.KeepAlive (reference);
		}

		static unsafe IntPtr CreateMutableCopy (CGPath reference, in CGAffineTransform transform)
		{
			IntPtr result;
			fixed (CGAffineTransform* transformPtr = &transform)
				result = CGPathCreateMutableCopyByTransformingPath (reference.GetNonNullHandle (nameof (reference)), transformPtr);
			GC.KeepAlive (reference);
			return result;
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static /* CGMutablePathRef */ IntPtr CGPathCreateMutableCopy (/* CGPathRef */ IntPtr path);

		/// <param name="basePath">To be added.</param>
		///         <summary>Creates an new <see cref="CoreGraphics.CGPath" /> from the provided <paramref name="basePath" />.</summary>
		///         <remarks>To be added.</remarks>
		public CGPath (CGPath basePath)
			: base (CGPathCreateMutableCopy (basePath.GetNonNullHandle (nameof (basePath))), true)
		{
			GC.KeepAlive (basePath);
		}

		[Preserve (Conditional = true)]
		internal CGPath (NativeHandle handle, bool owns)
			: base (handle, owns)
		{
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static void CGPathRelease (/* CGPathRef */ IntPtr path);

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static /* CGPathRef */ IntPtr CGPathRetain (/* CGPathRef */ IntPtr path);

		protected internal override void Retain ()
		{
			CGPathRetain (GetCheckedHandle ());
		}

		protected internal override void Release ()
		{
			CGPathRelease (GetCheckedHandle ());
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static byte CGPathEqualToPath (/* CGPathRef */ IntPtr path1, /* CGPathRef */ IntPtr path2);

		public static bool operator == (CGPath? path1, CGPath? path2)
		{
			if (path1 is null)
				return path2 is null;
			return path1.Equals (path2);
		}

		public static bool operator != (CGPath? path1, CGPath? path2)
		{
			if (path1 is null)
				return path2 is not null;
			return !path1.Equals (path2);
		}

		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public override int GetHashCode ()
		{
			// looks weird but it's valid
			// using the Handle property would not be since there's a special function for equality
			// see Remarks in https://docs.microsoft.com/en-us/dotnet/api/system.object.gethashcode?view=net-6.0
			return 0;
		}

		/// <param name="o">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public override bool Equals (object? o)
		{
			var other = o as CGPath;
			if (other is null)
				return false;

			bool result = CGPathEqualToPath (this.Handle, other.Handle) != 0;
			GC.KeepAlive (other);
			return result;
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static void CGPathMoveToPoint (/* CGMutablePathRef */ IntPtr path, CGAffineTransform* m, /* CGFloat */ nfloat x, /* CGFloat */ nfloat y);

		public unsafe void MoveToPoint (nfloat x, nfloat y)
		{
			CGPathMoveToPoint (Handle, null, x, y);
		}

		/// <param name="point">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public unsafe void MoveToPoint (CGPoint point)
		{
			CGPathMoveToPoint (Handle, null, point.X, point.Y);
		}

		/// <summary>Begins a new subpath at the transformed point.</summary>
		/// <param name="transform">The transformation to apply to the point.</param>
		/// <param name="x">The x-coordinate of the point before transformation.</param>
		/// <param name="y">The y-coordinate of the point before transformation.</param>
		public unsafe void MoveToPoint (CGAffineTransform transform, nfloat x, nfloat y)
		{
			MoveToPoint (in transform, x, y);
		}

		/// <summary>Begins a new subpath at the transformed point.</summary>
		/// <param name="transform">The transformation to apply to the point.</param>
		/// <param name="x">The x-coordinate of the point before transformation.</param>
		/// <param name="y">The y-coordinate of the point before transformation.</param>
		public unsafe void MoveToPoint (in CGAffineTransform transform, nfloat x, nfloat y)
		{
			fixed (CGAffineTransform* transformPtr = &transform)
				CGPathMoveToPoint (Handle, transformPtr, x, y);
		}

		/// <summary>Begins a new subpath at the transformed point.</summary>
		/// <param name="transform">The transformation to apply to the point.</param>
		/// <param name="point">The point before transformation.</param>
		public unsafe void MoveToPoint (CGAffineTransform transform, CGPoint point)
		{
			MoveToPoint (in transform, point);
		}

		/// <summary>Begins a new subpath at the transformed point.</summary>
		/// <param name="transform">The transformation to apply to the point.</param>
		/// <param name="point">The point before transformation.</param>
		public unsafe void MoveToPoint (in CGAffineTransform transform, CGPoint point)
		{
			fixed (CGAffineTransform* transformPtr = &transform)
				CGPathMoveToPoint (Handle, transformPtr, point.X, point.Y);
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static void CGPathAddLineToPoint (/* CGMutablePathRef */ IntPtr path, CGAffineTransform* m, /* CGFloat */ nfloat x, /* CGFloat */ nfloat y);

		public unsafe void AddLineToPoint (nfloat x, nfloat y)
		{
			CGPathAddLineToPoint (Handle, null, x, y);
		}

		/// <param name="point">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public unsafe void AddLineToPoint (CGPoint point)
		{
			CGPathAddLineToPoint (Handle, null, point.X, point.Y);
		}

		/// <summary>Adds a line from the current point to the transformed endpoint.</summary>
		/// <param name="transform">The transformation to apply to the endpoint.</param>
		/// <param name="x">The x-coordinate of the endpoint before transformation.</param>
		/// <param name="y">The y-coordinate of the endpoint before transformation.</param>
		public unsafe void AddLineToPoint (CGAffineTransform transform, nfloat x, nfloat y)
		{
			AddLineToPoint (in transform, x, y);
		}

		/// <summary>Adds a line from the current point to the transformed endpoint.</summary>
		/// <param name="transform">The transformation to apply to the endpoint.</param>
		/// <param name="x">The x-coordinate of the endpoint before transformation.</param>
		/// <param name="y">The y-coordinate of the endpoint before transformation.</param>
		public unsafe void AddLineToPoint (in CGAffineTransform transform, nfloat x, nfloat y)
		{
			fixed (CGAffineTransform* transformPtr = &transform)
				CGPathAddLineToPoint (Handle, transformPtr, x, y);
		}

		/// <summary>Adds a line from the current point to the transformed endpoint.</summary>
		/// <param name="transform">The transformation to apply to the endpoint.</param>
		/// <param name="point">The endpoint before transformation.</param>
		public unsafe void AddLineToPoint (CGAffineTransform transform, CGPoint point)
		{
			AddLineToPoint (in transform, point);
		}

		/// <summary>Adds a line from the current point to the transformed endpoint.</summary>
		/// <param name="transform">The transformation to apply to the endpoint.</param>
		/// <param name="point">The endpoint before transformation.</param>
		public unsafe void AddLineToPoint (in CGAffineTransform transform, CGPoint point)
		{
			fixed (CGAffineTransform* transformPtr = &transform)
				CGPathAddLineToPoint (Handle, transformPtr, point.X, point.Y);
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static void CGPathAddQuadCurveToPoint (/* CGMutablePathRef */ IntPtr path, CGAffineTransform* m, /* CGFloat */ nfloat cpx, /* CGFloat */ nfloat cpy, /* CGFloat */ nfloat x, /* CGFloat */ nfloat y);

		public unsafe void AddQuadCurveToPoint (nfloat cpx, nfloat cpy, nfloat x, nfloat y)
		{
			CGPathAddQuadCurveToPoint (Handle, null, cpx, cpy, x, y);
		}

		/// <summary>Adds a quadratic Bézier curve from the current point using a transformed control point and endpoint.</summary>
		/// <param name="transform">The transformation to apply to the control point and endpoint.</param>
		/// <param name="cpx">The x-coordinate of the control point before transformation.</param>
		/// <param name="cpy">The y-coordinate of the control point before transformation.</param>
		/// <param name="x">The x-coordinate of the endpoint before transformation.</param>
		/// <param name="y">The y-coordinate of the endpoint before transformation.</param>
		public unsafe void AddQuadCurveToPoint (CGAffineTransform transform, nfloat cpx, nfloat cpy, nfloat x, nfloat y)
		{
			AddQuadCurveToPoint (in transform, cpx, cpy, x, y);
		}

		/// <summary>Adds a quadratic Bézier curve from the current point using a transformed control point and endpoint.</summary>
		/// <param name="transform">The transformation to apply to the control point and endpoint.</param>
		/// <param name="cpx">The x-coordinate of the control point before transformation.</param>
		/// <param name="cpy">The y-coordinate of the control point before transformation.</param>
		/// <param name="x">The x-coordinate of the endpoint before transformation.</param>
		/// <param name="y">The y-coordinate of the endpoint before transformation.</param>
		public unsafe void AddQuadCurveToPoint (in CGAffineTransform transform, nfloat cpx, nfloat cpy, nfloat x, nfloat y)
		{
			fixed (CGAffineTransform* transformPtr = &transform)
				CGPathAddQuadCurveToPoint (Handle, transformPtr, cpx, cpy, x, y);
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static void CGPathAddCurveToPoint (/* CGMutablePathRef */ IntPtr path, CGAffineTransform* m, /* CGFloat */ nfloat cp1x, /* CGFloat */ nfloat cp1y, /* CGFloat */ nfloat cp2x, /* CGFloat */ nfloat cp2y, /* CGFloat */ nfloat x, /* CGFloat */ nfloat y);

		/// <summary>Adds a cubic Bézier curve from the current point using transformed control points and endpoint.</summary>
		/// <param name="transform">The transformation to apply to the control points and endpoint.</param>
		/// <param name="cp1x">The x-coordinate of the first control point before transformation.</param>
		/// <param name="cp1y">The y-coordinate of the first control point before transformation.</param>
		/// <param name="cp2x">The x-coordinate of the second control point before transformation.</param>
		/// <param name="cp2y">The y-coordinate of the second control point before transformation.</param>
		/// <param name="x">The x-coordinate of the endpoint before transformation.</param>
		/// <param name="y">The y-coordinate of the endpoint before transformation.</param>
		public unsafe void AddCurveToPoint (CGAffineTransform transform, nfloat cp1x, nfloat cp1y, nfloat cp2x, nfloat cp2y, nfloat x, nfloat y)
		{
			AddCurveToPoint (in transform, cp1x, cp1y, cp2x, cp2y, x, y);
		}

		/// <summary>Adds a cubic Bézier curve from the current point using transformed control points and endpoint.</summary>
		/// <param name="transform">The transformation to apply to the control points and endpoint.</param>
		/// <param name="cp1x">The x-coordinate of the first control point before transformation.</param>
		/// <param name="cp1y">The y-coordinate of the first control point before transformation.</param>
		/// <param name="cp2x">The x-coordinate of the second control point before transformation.</param>
		/// <param name="cp2y">The y-coordinate of the second control point before transformation.</param>
		/// <param name="x">The x-coordinate of the endpoint before transformation.</param>
		/// <param name="y">The y-coordinate of the endpoint before transformation.</param>
		public unsafe void AddCurveToPoint (in CGAffineTransform transform, nfloat cp1x, nfloat cp1y, nfloat cp2x, nfloat cp2y, nfloat x, nfloat y)
		{
			fixed (CGAffineTransform* transformPtr = &transform)
				CGPathAddCurveToPoint (Handle, transformPtr, cp1x, cp1y, cp2x, cp2y, x, y);
		}

		/// <summary>Adds a cubic Bézier curve from the current point using transformed control points and endpoint.</summary>
		/// <param name="transform">The transformation to apply to the control points and endpoint.</param>
		/// <param name="cp1">The first control point before transformation.</param>
		/// <param name="cp2">The second control point before transformation.</param>
		/// <param name="point">The endpoint before transformation.</param>
		public unsafe void AddCurveToPoint (CGAffineTransform transform, CGPoint cp1, CGPoint cp2, CGPoint point)
		{
			AddCurveToPoint (in transform, cp1, cp2, point);
		}

		/// <summary>Adds a cubic Bézier curve from the current point using transformed control points and endpoint.</summary>
		/// <param name="transform">The transformation to apply to the control points and endpoint.</param>
		/// <param name="cp1">The first control point before transformation.</param>
		/// <param name="cp2">The second control point before transformation.</param>
		/// <param name="point">The endpoint before transformation.</param>
		public unsafe void AddCurveToPoint (in CGAffineTransform transform, CGPoint cp1, CGPoint cp2, CGPoint point)
		{
			fixed (CGAffineTransform* transformPtr = &transform)
				CGPathAddCurveToPoint (Handle, transformPtr, cp1.X, cp1.Y, cp2.X, cp2.Y, point.X, point.Y);
		}

		public unsafe void AddCurveToPoint (nfloat cp1x, nfloat cp1y, nfloat cp2x, nfloat cp2y, nfloat x, nfloat y)
		{
			CGPathAddCurveToPoint (Handle, null, cp1x, cp1y, cp2x, cp2y, x, y);
		}

		/// <param name="cp1">To be added.</param>
		///         <param name="cp2">To be added.</param>
		///         <param name="point">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public unsafe void AddCurveToPoint (CGPoint cp1, CGPoint cp2, CGPoint point)
		{
			CGPathAddCurveToPoint (Handle, null, cp1.X, cp1.Y, cp2.X, cp2.Y, point.X, point.Y);
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static void CGPathCloseSubpath (/* CGMutablePathRef */ IntPtr path);

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public void CloseSubpath ()
		{
			CGPathCloseSubpath (Handle);
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static void CGPathAddRect (/* CGMutablePathRef */ IntPtr path, CGAffineTransform* m, CGRect rect);

		/// <summary>Adds a closed rectangular subpath with a transformation applied to its corners.</summary>
		/// <param name="transform">The transformation to apply to the rectangle.</param>
		/// <param name="rect">The rectangle before transformation.</param>
		public unsafe void AddRect (CGAffineTransform transform, CGRect rect)
		{
			AddRect (in transform, rect);
		}

		/// <summary>Adds a closed rectangular subpath with a transformation applied to its corners.</summary>
		/// <param name="transform">The transformation to apply to the rectangle.</param>
		/// <param name="rect">The rectangle before transformation.</param>
		public unsafe void AddRect (in CGAffineTransform transform, CGRect rect)
		{
			fixed (CGAffineTransform* transformPtr = &transform)
				CGPathAddRect (Handle, transformPtr, rect);
		}

		/// <param name="rect">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public unsafe void AddRect (CGRect rect)
		{
			CGPathAddRect (Handle, null, rect);
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static void CGPathAddRects (/* CGMutablePathRef */ IntPtr path, CGAffineTransform* m, CGRect [] rects, /* size_t */ nint count);

		/// <summary>Adds each rectangle in an array as a transformed, closed subpath.</summary>
		/// <param name="m">The transformation to apply to the rectangles.</param>
		/// <param name="rects">The rectangles before transformation.</param>
		/// <exception cref="ArgumentNullException"><paramref name="rects" /> is <see langword="null" />.</exception>
		public unsafe void AddRects (CGAffineTransform m, CGRect [] rects)
		{
			AddRects (in m, rects);
		}

		/// <summary>Adds each rectangle in an array as a transformed, closed subpath.</summary>
		/// <param name="m">The transformation to apply to the rectangles.</param>
		/// <param name="rects">The rectangles before transformation.</param>
		/// <exception cref="ArgumentNullException"><paramref name="rects" /> is <see langword="null" />.</exception>
		public unsafe void AddRects (in CGAffineTransform m, CGRect [] rects)
		{
			if (rects is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (rects));
			fixed (CGAffineTransform* transformPtr = &m)
				CGPathAddRects (Handle, transformPtr, rects, rects.Length);
		}

		/// <summary>Adds the specified number of rectangles as transformed, closed subpaths.</summary>
		/// <param name="m">The transformation to apply to the rectangles.</param>
		/// <param name="rects">The rectangles before transformation.</param>
		/// <param name="count">The number of rectangles to use from the start of <paramref name="rects" />. Must be between zero and the array length.</param>
		/// <exception cref="ArgumentNullException"><paramref name="rects" /> is <see langword="null" />.</exception>
		/// <exception cref="ArgumentException"><paramref name="count" /> exceeds the length of <paramref name="rects" />.</exception>
		public unsafe void AddRects (CGAffineTransform m, CGRect [] rects, int count)
		{
			AddRects (in m, rects, count);
		}

		/// <summary>Adds the specified number of rectangles as transformed, closed subpaths.</summary>
		/// <param name="m">The transformation to apply to the rectangles.</param>
		/// <param name="rects">The rectangles before transformation.</param>
		/// <param name="count">The number of rectangles to use from the start of <paramref name="rects" />. Must be between zero and the array length.</param>
		/// <exception cref="ArgumentNullException"><paramref name="rects" /> is <see langword="null" />.</exception>
		/// <exception cref="ArgumentException"><paramref name="count" /> exceeds the length of <paramref name="rects" />.</exception>
		public unsafe void AddRects (in CGAffineTransform m, CGRect [] rects, int count)
		{
			if (rects is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (rects));
			if (count > rects.Length)
				throw new ArgumentException (nameof (count));
			fixed (CGAffineTransform* transformPtr = &m)
				CGPathAddRects (Handle, transformPtr, rects, count);
		}

		/// <param name="rects">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public unsafe void AddRects (CGRect [] rects)
		{
			if (rects is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (rects));
			CGPathAddRects (Handle, null, rects, rects.Length);
		}

		/// <param name="rects">To be added.</param>
		///         <param name="count">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public unsafe void AddRects (CGRect [] rects, int count)
		{
			if (rects is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (rects));
			if (count > rects.Length)
				throw new ArgumentException (nameof (count));
			CGPathAddRects (Handle, null, rects, count);
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static void CGPathAddLines (/* CGMutablePathRef */ IntPtr path, CGAffineTransform* m, CGPoint [] points, /* size_t */ nint count);

		/// <summary>Begins a new subpath at the first transformed point and connects the remaining transformed points with lines.</summary>
		/// <param name="m">The transformation to apply to the points.</param>
		/// <param name="points">The points before transformation.</param>
		/// <exception cref="ArgumentNullException"><paramref name="points" /> is <see langword="null" />.</exception>
		public unsafe void AddLines (CGAffineTransform m, CGPoint [] points)
		{
			AddLines (in m, points);
		}

		/// <summary>Begins a new subpath at the first transformed point and connects the remaining transformed points with lines.</summary>
		/// <param name="m">The transformation to apply to the points.</param>
		/// <param name="points">The points before transformation.</param>
		/// <exception cref="ArgumentNullException"><paramref name="points" /> is <see langword="null" />.</exception>
		public unsafe void AddLines (in CGAffineTransform m, CGPoint [] points)
		{
			if (points is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (points));
			fixed (CGAffineTransform* transformPtr = &m)
				CGPathAddLines (Handle, transformPtr, points, points.Length);
		}

		/// <summary>Begins a new subpath and connects the specified number of transformed points with lines.</summary>
		/// <param name="m">The transformation to apply to the points.</param>
		/// <param name="points">The points before transformation. The first point starts the subpath.</param>
		/// <param name="count">The number of points to use from the start of <paramref name="points" />. Must be between zero and the array length.</param>
		/// <exception cref="ArgumentNullException"><paramref name="points" /> is <see langword="null" />.</exception>
		/// <exception cref="ArgumentException"><paramref name="count" /> exceeds the length of <paramref name="points" />.</exception>
		public unsafe void AddLines (CGAffineTransform m, CGPoint [] points, int count)
		{
			AddLines (in m, points, count);
		}

		/// <summary>Begins a new subpath and connects the specified number of transformed points with lines.</summary>
		/// <param name="m">The transformation to apply to the points.</param>
		/// <param name="points">The points before transformation. The first point starts the subpath.</param>
		/// <param name="count">The number of points to use from the start of <paramref name="points" />. Must be between zero and the array length.</param>
		/// <exception cref="ArgumentNullException"><paramref name="points" /> is <see langword="null" />.</exception>
		/// <exception cref="ArgumentException"><paramref name="count" /> exceeds the length of <paramref name="points" />.</exception>
		public unsafe void AddLines (in CGAffineTransform m, CGPoint [] points, int count)
		{
			if (points is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (points));
			if (count > points.Length)
				throw new ArgumentException (nameof (count));
			fixed (CGAffineTransform* transformPtr = &m)
				CGPathAddLines (Handle, transformPtr, points, count);
		}

		/// <param name="points">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public unsafe void AddLines (CGPoint [] points)
		{
			if (points is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (points));
			CGPathAddLines (Handle, null, points, points.Length);
		}

		/// <param name="points">To be added.</param>
		///         <param name="count">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public unsafe void AddLines (CGPoint [] points, int count)
		{
			if (points is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (points));
			if (count > points.Length)
				throw new ArgumentException (nameof (count));
			CGPathAddLines (Handle, null, points, count);
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static void CGPathAddEllipseInRect (/* CGMutablePathRef */ IntPtr path, CGAffineTransform* m, CGRect rect);

		/// <summary>Adds a transformed ellipse as a closed subpath.</summary>
		/// <param name="m">The transformation to apply to the ellipse.</param>
		/// <param name="rect">The bounding rectangle of the ellipse before transformation.</param>
		public unsafe void AddEllipseInRect (CGAffineTransform m, CGRect rect)
		{
			AddEllipseInRect (in m, rect);
		}

		/// <summary>Adds a transformed ellipse as a closed subpath.</summary>
		/// <param name="m">The transformation to apply to the ellipse.</param>
		/// <param name="rect">The bounding rectangle of the ellipse before transformation.</param>
		public unsafe void AddEllipseInRect (in CGAffineTransform m, CGRect rect)
		{
			fixed (CGAffineTransform* transformPtr = &m)
				CGPathAddEllipseInRect (Handle, transformPtr, rect);
		}

		/// <param name="rect">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public unsafe void AddEllipseInRect (CGRect rect)
		{
			CGPathAddEllipseInRect (Handle, null, rect);
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static void CGPathAddArc (/* CGMutablePathRef */ IntPtr path, CGAffineTransform* m, /* CGFloat */ nfloat x, /* CGFloat */ nfloat y, /* CGFloat */ nfloat radius, /* CGFloat */ nfloat startAngle, /* CGFloat */ nfloat endAngle, byte clockwise);

		/// <summary>Adds a transformed circular arc, connecting it to the current point with a line if needed.</summary>
		/// <param name="m">The transformation to apply to the arc.</param>
		/// <param name="x">The x-coordinate of the center before transformation.</param>
		/// <param name="y">The y-coordinate of the center before transformation.</param>
		/// <param name="radius">The radius before transformation.</param>
		/// <param name="startAngle">The starting angle, in radians from the positive x-axis.</param>
		/// <param name="endAngle">The ending angle, in radians from the positive x-axis.</param>
		/// <param name="clockwise"><see langword="true" /> to traverse the arc clockwise in a coordinate system where the y-axis points up; otherwise, <see langword="false" />.</param>
		public unsafe void AddArc (CGAffineTransform m, nfloat x, nfloat y, nfloat radius, nfloat startAngle, nfloat endAngle, bool clockwise)
		{
			AddArc (in m, x, y, radius, startAngle, endAngle, clockwise);
		}

		/// <summary>Adds a transformed circular arc, connecting it to the current point with a line if needed.</summary>
		/// <param name="m">The transformation to apply to the arc.</param>
		/// <param name="x">The x-coordinate of the center before transformation.</param>
		/// <param name="y">The y-coordinate of the center before transformation.</param>
		/// <param name="radius">The radius before transformation.</param>
		/// <param name="startAngle">The starting angle, in radians from the positive x-axis.</param>
		/// <param name="endAngle">The ending angle, in radians from the positive x-axis.</param>
		/// <param name="clockwise"><see langword="true" /> to traverse the arc clockwise in a coordinate system where the y-axis points up; otherwise, <see langword="false" />.</param>
		public unsafe void AddArc (in CGAffineTransform m, nfloat x, nfloat y, nfloat radius, nfloat startAngle, nfloat endAngle, bool clockwise)
		{
			fixed (CGAffineTransform* transformPtr = &m)
				CGPathAddArc (Handle, transformPtr, x, y, radius, startAngle, endAngle, clockwise.AsByte ());
		}

		public unsafe void AddArc (nfloat x, nfloat y, nfloat radius, nfloat startAngle, nfloat endAngle, bool clockwise)
		{
			CGPathAddArc (Handle, null, x, y, radius, startAngle, endAngle, clockwise.AsByte ());
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static void CGPathAddArcToPoint (/* CGMutablePathRef */ IntPtr path, CGAffineTransform* m, /* CGFloat */ nfloat x1, /* CGFloat */ nfloat y1, /* CGFloat */ nfloat x2, /* CGFloat */ nfloat y2, /* CGFloat */ nfloat radius);

		/// <summary>Adds a transformed circular arc tangent to the lines from the current point through two supplied points.</summary>
		/// <param name="m">The transformation to apply to the constructed arc and its connecting line.</param>
		/// <param name="x1">The x-coordinate of the intersection of the tangent lines before transformation.</param>
		/// <param name="y1">The y-coordinate of the intersection of the tangent lines before transformation.</param>
		/// <param name="x2">The x-coordinate of a point on the second tangent line before transformation.</param>
		/// <param name="y2">The y-coordinate of a point on the second tangent line before transformation.</param>
		/// <param name="radius">The radius of the arc before transformation.</param>
		/// <remarks>A line connects the current point to the start of the arc if needed.</remarks>
		public unsafe void AddArcToPoint (CGAffineTransform m, nfloat x1, nfloat y1, nfloat x2, nfloat y2, nfloat radius)
		{
			AddArcToPoint (in m, x1, y1, x2, y2, radius);
		}

		/// <summary>Adds a transformed circular arc tangent to the lines from the current point through two supplied points.</summary>
		/// <param name="m">The transformation to apply to the constructed arc and its connecting line.</param>
		/// <param name="x1">The x-coordinate of the intersection of the tangent lines before transformation.</param>
		/// <param name="y1">The y-coordinate of the intersection of the tangent lines before transformation.</param>
		/// <param name="x2">The x-coordinate of a point on the second tangent line before transformation.</param>
		/// <param name="y2">The y-coordinate of a point on the second tangent line before transformation.</param>
		/// <param name="radius">The radius of the arc before transformation.</param>
		/// <remarks>A line connects the current point to the start of the arc if needed.</remarks>
		public unsafe void AddArcToPoint (in CGAffineTransform m, nfloat x1, nfloat y1, nfloat x2, nfloat y2, nfloat radius)
		{
			fixed (CGAffineTransform* transformPtr = &m)
				CGPathAddArcToPoint (Handle, transformPtr, x1, y1, x2, y2, radius);
		}

		public unsafe void AddArcToPoint (nfloat x1, nfloat y1, nfloat x2, nfloat y2, nfloat radius)
		{
			CGPathAddArcToPoint (Handle, null, x1, y1, x2, y2, radius);
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static void CGPathAddRelativeArc (/* CGMutablePathRef */ IntPtr path, CGAffineTransform* m, /* CGFloat */ nfloat x, /* CGFloat */ nfloat y, /* CGFloat */ nfloat radius, /* CGFloat */ nfloat startAngle, /* CGFloat */ nfloat delta);

		/// <summary>Adds a transformed circular arc with the specified angular sweep, connecting it to the current point if needed.</summary>
		/// <param name="m">The transformation to apply to the arc.</param>
		/// <param name="x">The x-coordinate of the center before transformation.</param>
		/// <param name="y">The y-coordinate of the center before transformation.</param>
		/// <param name="radius">The radius before transformation.</param>
		/// <param name="startAngle">The starting angle, in radians from the positive x-axis.</param>
		/// <param name="delta">The angular sweep, in radians. Positive values sweep counterclockwise and negative values sweep clockwise when the y-axis points up.</param>
		public unsafe void AddRelativeArc (CGAffineTransform m, nfloat x, nfloat y, nfloat radius, nfloat startAngle, nfloat delta)
		{
			AddRelativeArc (in m, x, y, radius, startAngle, delta);
		}

		/// <summary>Adds a transformed circular arc with the specified angular sweep, connecting it to the current point if needed.</summary>
		/// <param name="m">The transformation to apply to the arc.</param>
		/// <param name="x">The x-coordinate of the center before transformation.</param>
		/// <param name="y">The y-coordinate of the center before transformation.</param>
		/// <param name="radius">The radius before transformation.</param>
		/// <param name="startAngle">The starting angle, in radians from the positive x-axis.</param>
		/// <param name="delta">The angular sweep, in radians. Positive values sweep counterclockwise and negative values sweep clockwise when the y-axis points up.</param>
		public unsafe void AddRelativeArc (in CGAffineTransform m, nfloat x, nfloat y, nfloat radius, nfloat startAngle, nfloat delta)
		{
			fixed (CGAffineTransform* transformPtr = &m)
				CGPathAddRelativeArc (Handle, transformPtr, x, y, radius, startAngle, delta);
		}

		public unsafe void AddRelativeArc (nfloat x, nfloat y, nfloat radius, nfloat startAngle, nfloat delta)
		{
			CGPathAddRelativeArc (Handle, null, x, y, radius, startAngle, delta);
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static void CGPathAddPath (/* CGMutablePathRef */ IntPtr path1, CGAffineTransform* m, /* CGMutablePathRef */ IntPtr path2);

		/// <summary>Appends a transformed copy of another path's elements to this path.</summary>
		/// <param name="t">The transformation to apply to the appended elements.</param>
		/// <param name="path2">The path whose elements are appended. It is not changed.</param>
		/// <exception cref="ArgumentNullException"><paramref name="path2" /> is <see langword="null" />.</exception>
		public unsafe void AddPath (CGAffineTransform t, CGPath path2)
		{
			AddPath (in t, path2);
		}

		/// <summary>Appends a transformed copy of another path's elements to this path.</summary>
		/// <param name="t">The transformation to apply to the appended elements.</param>
		/// <param name="path2">The path whose elements are appended. It is not changed.</param>
		/// <exception cref="ArgumentNullException"><paramref name="path2" /> is <see langword="null" />.</exception>
		public unsafe void AddPath (in CGAffineTransform t, CGPath path2)
		{
			if (path2 is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (path2));
			fixed (CGAffineTransform* transformPtr = &t) {
				CGPathAddPath (Handle, transformPtr, path2.Handle);
				GC.KeepAlive (path2);
			}
		}

		/// <param name="path2">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public unsafe void AddPath (CGPath path2)
		{
			if (path2 is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (path2));
			CGPathAddPath (Handle, null, path2.Handle);
			GC.KeepAlive (path2);
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static byte CGPathIsEmpty (/* CGPathRef */ IntPtr path);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public bool IsEmpty {
			get {
				return CGPathIsEmpty (Handle) != 0;
			}
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static byte CGPathIsRect (/* CGPathRef */ IntPtr path, CGRect* rect);

		/// <param name="rect">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public bool IsRect (out CGRect rect)
		{
			unsafe {
				rect = default;
				fixed (CGRect* rectPtr = &rect) {
					return CGPathIsRect (Handle, rectPtr) != 0;
				}
			}
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static CGPoint CGPathGetCurrentPoint (/* CGPathRef */ IntPtr path);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public CGPoint CurrentPoint {
			get {
				return CGPathGetCurrentPoint (Handle);
			}
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static CGRect CGPathGetBoundingBox (/* CGPathRef */IntPtr path);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public CGRect BoundingBox {
			get {
				return CGPathGetBoundingBox (Handle);
			}
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static CGRect CGPathGetPathBoundingBox (/* CGPathRef */ IntPtr path);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public CGRect PathBoundingBox {
			get {
				return CGPathGetPathBoundingBox (Handle);
			}
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static byte CGPathContainsPoint (IntPtr path, CGAffineTransform* m, CGPoint point, byte eoFill);

		/// <summary>Determines whether the filled region of this path contains a transformed point.</summary>
		/// <param name="m">The transformation to apply to <paramref name="point" /> before testing containment.</param>
		/// <param name="point">The point to test before transformation.</param>
		/// <param name="eoFill"><see langword="true" /> to use the even-odd fill rule; <see langword="false" /> to use the nonzero winding-number rule.</param>
		/// <returns><see langword="true" /> if the filled region contains the transformed point; otherwise, <see langword="false" />.</returns>
		public unsafe bool ContainsPoint (CGAffineTransform m, CGPoint point, bool eoFill)
		{
			return ContainsPoint (in m, point, eoFill);
		}

		/// <summary>Determines whether the filled region of this path contains a transformed point.</summary>
		/// <param name="m">The transformation to apply to <paramref name="point" /> before testing containment.</param>
		/// <param name="point">The point to test before transformation.</param>
		/// <param name="eoFill"><see langword="true" /> to use the even-odd fill rule; <see langword="false" /> to use the nonzero winding-number rule.</param>
		/// <returns><see langword="true" /> if the filled region contains the transformed point; otherwise, <see langword="false" />.</returns>
		public unsafe bool ContainsPoint (in CGAffineTransform m, CGPoint point, bool eoFill)
		{
			fixed (CGAffineTransform* transformPtr = &m)
				return CGPathContainsPoint (Handle, transformPtr, point, eoFill.AsByte ()) != 0;
		}

		/// <param name="point">To be added.</param>
		///         <param name="eoFill">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public unsafe bool ContainsPoint (CGPoint point, bool eoFill)
		{
			return CGPathContainsPoint (Handle, null, point, eoFill.AsByte ()) != 0;
		}

		/// <param name="element">
		/// The element to process.
		///   	   </param>
		///     <summary>A function that can make changes to a CGPathElement.</summary>
		///     <remarks>This is the function signature that is called back from CGPath.Apply for each element in a path. </remarks>
		public delegate void ApplierFunction (CGPathElement element);

		delegate void CGPathApplierFunction (/* void* */ IntPtr info, /* const CGPathElement* */ IntPtr element);
		[UnmanagedCallersOnly]
		static void ApplierCallback (IntPtr info, IntPtr element_ptr)
		{
			GCHandle gch = GCHandle.FromIntPtr (info);
			// note: CGPathElementType is an untyped enum, always 32bits
			CGPathElement element = new CGPathElement (Marshal.ReadInt32 (element_ptr, 0));
			var func = gch.Target as ApplierFunction;
			if (func is null)
				return;

			IntPtr ptr = Marshal.ReadIntPtr (element_ptr, IntPtr.Size);
			int ptsize = Marshal.SizeOf<CGPoint> ();

			switch (element.Type) {
			case CGPathElementType.CloseSubpath:
				break;

			case CGPathElementType.MoveToPoint:
			case CGPathElementType.AddLineToPoint:
				element.Point1 = Marshal.PtrToStructure<CGPoint> (ptr)!;
				break;

			case CGPathElementType.AddQuadCurveToPoint:
				element.Point1 = Marshal.PtrToStructure<CGPoint> (ptr)!;
				element.Point2 = Marshal.PtrToStructure<CGPoint> (((IntPtr) (((long) ptr) + ptsize)))!;
				break;

			case CGPathElementType.AddCurveToPoint:
				element.Point1 = Marshal.PtrToStructure<CGPoint> (ptr)!;
				element.Point2 = Marshal.PtrToStructure<CGPoint> (((IntPtr) (((long) ptr) + ptsize)))!;
				element.Point3 = Marshal.PtrToStructure<CGPoint> (((IntPtr) (((long) ptr) + (2 * ptsize))))!;
				break;
			}

			func (element);
		}


		[DllImport (Constants.CoreGraphicsLibrary)]
		extern unsafe static void CGPathApply (/* CGPathRef */ IntPtr path, /* void* */ IntPtr info, delegate* unmanaged<IntPtr, IntPtr, void> function);

		/// <param name="func">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public void Apply (ApplierFunction func)
		{
			GCHandle gch = GCHandle.Alloc (func);
			unsafe {
				CGPathApply (Handle, GCHandle.ToIntPtr (gch), &ApplierCallback);
				GC.KeepAlive (this);
			}
			gch.Free ();
		}

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		[DllImport (Constants.CoreGraphicsLibrary)]
		static extern IntPtr CGPathCreateCopyByNormalizing (IntPtr path, byte evenOddFillRule);

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		public CGPath? CreateByNormalizing (bool evenOddFillRule)
		{
			return Runtime.GetINativeObject<CGPath> (CGPathCreateCopyByNormalizing (Handle, evenOddFillRule.AsByte ()), owns: true);
		}

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		[DllImport (Constants.CoreGraphicsLibrary)]
		static extern IntPtr CGPathCreateCopyByUnioningPath (IntPtr path, IntPtr maskPath, byte evenOddFillRule);

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		public CGPath? CreateByUnioningPath (CGPath? maskPath, bool evenOddFillRule)
		{
			CGPath? result = Runtime.GetINativeObject<CGPath> (CGPathCreateCopyByUnioningPath (Handle, maskPath.GetHandle (), evenOddFillRule.AsByte ()), owns: true);
			GC.KeepAlive (maskPath);
			return result;
		}

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		[DllImport (Constants.CoreGraphicsLibrary)]
		static extern IntPtr CGPathCreateCopyByIntersectingPath (IntPtr path, IntPtr maskPath, byte evenOddFillRule);

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		public CGPath? CreateByIntersectingPath (CGPath? maskPath, bool evenOddFillRule)
		{
			CGPath? result = Runtime.GetINativeObject<CGPath> (CGPathCreateCopyByIntersectingPath (Handle, maskPath.GetHandle (), evenOddFillRule.AsByte ()), owns: true);
			GC.KeepAlive (maskPath);
			return result;
		}

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		[DllImport (Constants.CoreGraphicsLibrary)]
		static extern IntPtr CGPathCreateCopyBySubtractingPath (IntPtr path, IntPtr maskPath, byte evenOddFillRule);

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		public CGPath? CreateBySubtractingPath (CGPath? maskPath, bool evenOddFillRule)
		{
			CGPath? result = Runtime.GetINativeObject<CGPath> (CGPathCreateCopyBySubtractingPath (Handle, maskPath.GetHandle (), evenOddFillRule.AsByte ()), owns: true);
			GC.KeepAlive (maskPath);
			return result;
		}

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		[DllImport (Constants.CoreGraphicsLibrary)]
		static extern IntPtr CGPathCreateCopyBySymmetricDifferenceOfPath (IntPtr path, IntPtr maskPath, byte evenOddFillRule);

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		public CGPath? CreateBySymmetricDifferenceOfPath (CGPath? maskPath, bool evenOddFillRule)
		{
			CGPath? result = Runtime.GetINativeObject<CGPath> (CGPathCreateCopyBySymmetricDifferenceOfPath (Handle, maskPath.GetHandle (), evenOddFillRule.AsByte ()), owns: true);
			GC.KeepAlive (maskPath);
			return result;
		}

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		[DllImport (Constants.CoreGraphicsLibrary)]
		static extern IntPtr CGPathCreateCopyOfLineBySubtractingPath (IntPtr path, IntPtr maskPath, byte evenOddFillRule);

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		public CGPath? CreateLineBySubtractingPath (CGPath? maskPath, bool evenOddFillRule)
		{
			CGPath? result = Runtime.GetINativeObject<CGPath> (CGPathCreateCopyOfLineBySubtractingPath (Handle, maskPath.GetHandle (), evenOddFillRule.AsByte ()), owns: true);
			GC.KeepAlive (maskPath);
			return result;
		}

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		[DllImport (Constants.CoreGraphicsLibrary)]
		static extern IntPtr CGPathCreateCopyOfLineByIntersectingPath (IntPtr path, IntPtr maskPath, byte evenOddFillRule);

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		public CGPath? CreateLineByIntersectingPath (CGPath? maskPath, bool evenOddFillRule)
		{
			CGPath? result = Runtime.GetINativeObject<CGPath> (CGPathCreateCopyOfLineByIntersectingPath (Handle, maskPath.GetHandle (), evenOddFillRule.AsByte ()), owns: true);
			GC.KeepAlive (maskPath);
			return result;
		}

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		[DllImport (Constants.CoreGraphicsLibrary)]
		static extern unsafe /* CFArrayRef __nullable */ IntPtr CGPathCreateSeparateComponents (IntPtr path, byte evenOddFillRule);

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		public CGPath [] GetSeparateComponents (bool evenOddFillRule)
		{
			var cfArrayRef = CGPathCreateSeparateComponents (Handle, evenOddFillRule.AsByte ());
			return NSArray.NonNullArrayFromHandleDropNullElements<CGPath> (cfArrayRef);
		}

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		[DllImport (Constants.CoreGraphicsLibrary)]
		static extern IntPtr CGPathCreateCopyByFlattening (IntPtr path, nfloat flatteningThreshold);

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		public CGPath? CreateByFlattening (nfloat flatteningThreshold)
		{
			return Runtime.GetINativeObject<CGPath> (CGPathCreateCopyByFlattening (Handle, flatteningThreshold), owns: true);
		}

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		[DllImport (Constants.CoreGraphicsLibrary)]
		static extern byte CGPathIntersectsPath (IntPtr path1, IntPtr path2, byte evenOddFillRule);

		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos16.0")]
		public bool DoesIntersect (CGPath? maskPath, bool evenOddFillRule)
		{
			bool result = CGPathIntersectsPath (Handle, maskPath.GetHandle (), evenOddFillRule.AsByte ()) != 0;
			GC.KeepAlive (maskPath);
			return result;
		}

		static CGPath MakeMutable (IntPtr source, bool owns)
		{
			var mutable = CGPathCreateMutableCopy (source);
			if (owns)
				CGPathRelease (source);
			return new CGPath (mutable, owns: true);
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern unsafe static IntPtr CGPathCreateCopyByDashingPath (
			/* CGPathRef */ IntPtr path,
			/* const CGAffineTransform * */ CGAffineTransform* transform,
			/* CGFloat */ nfloat phase,
			/* CGFloat */ nfloat* lengths,
			/* size_t */ nint count);

		/// <summary>Creates a transformed, dashed copy of this path with a dash phase of zero.</summary>
		/// <param name="transform">The transformation to apply to the constructed dash segments.</param>
		/// <param name="lengths">Alternating dash and gap lengths in user-space units, or <see langword="null" /> or an empty array for a solid path.</param>
		/// <returns>A new mutable path containing the transformed dash segments.</returns>
		public CGPath CopyByDashingPath (CGAffineTransform transform, nfloat [] lengths)
		{
			return CopyByDashingPath (in transform, lengths);
		}

		/// <summary>Creates a transformed, dashed copy of this path with a dash phase of zero.</summary>
		/// <param name="transform">The transformation to apply to the constructed dash segments.</param>
		/// <param name="lengths">Alternating dash and gap lengths in user-space units, or <see langword="null" /> or an empty array for a solid path.</param>
		/// <returns>A new mutable path containing the transformed dash segments.</returns>
		public CGPath CopyByDashingPath (in CGAffineTransform transform, nfloat [] lengths)
		{
			return CopyByDashingPath (in transform, lengths, 0);
		}

		/// <summary>Creates a transformed, dashed copy of this path with the specified dash phase.</summary>
		/// <param name="transform">The transformation to apply to the constructed dash segments.</param>
		/// <param name="lengths">Alternating dash and gap lengths in user-space units, or <see langword="null" /> or an empty array for a solid path.</param>
		/// <param name="phase">The offset into the dash pattern at which drawing begins, in user-space units.</param>
		/// <returns>A new mutable path containing the transformed dash segments.</returns>
		public unsafe CGPath CopyByDashingPath (CGAffineTransform transform, nfloat [] lengths, nfloat phase)
		{
			return CopyByDashingPath (in transform, lengths, phase);
		}

		/// <summary>Creates a transformed, dashed copy of this path with the specified dash phase.</summary>
		/// <param name="transform">The transformation to apply to the constructed dash segments.</param>
		/// <param name="lengths">Alternating dash and gap lengths in user-space units, or <see langword="null" /> or an empty array for a solid path.</param>
		/// <param name="phase">The offset into the dash pattern at which drawing begins, in user-space units.</param>
		/// <returns>A new mutable path containing the transformed dash segments.</returns>
		public unsafe CGPath CopyByDashingPath (in CGAffineTransform transform, nfloat [] lengths, nfloat phase)
		{
			fixed (CGAffineTransform* transformPtr = &transform)
			fixed (nfloat* lengthsPtr = lengths) {
				return MakeMutable (CGPathCreateCopyByDashingPath (Handle, transformPtr, phase, lengthsPtr, lengths is null ? 0 : lengths.Length), true);
			}
		}

		public CGPath CopyByDashingPath (nfloat [] lengths)
		{
			return CopyByDashingPath (lengths, 0);
		}

		public unsafe CGPath CopyByDashingPath (nfloat [] lengths, nfloat phase)
		{
			fixed (nfloat* lengthsPtr = lengths) {
				var path = CGPathCreateCopyByDashingPath (Handle, null, phase, lengthsPtr, lengths is null ? 0 : lengths.Length);
				return MakeMutable (path, true);
			}
		}

		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public unsafe CGPath Copy ()
		{
			return MakeMutable (Handle, false);
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static IntPtr CGPathCreateCopyByStrokingPath (/* CGPathRef */ IntPtr path, CGAffineTransform* transform, nfloat lineWidth, CGLineCap lineCap, CGLineJoin lineJoin, /* CGFloat */ nfloat miterLimit);

		/// <summary>Creates a transformed path outlining the region painted by stroking this path.</summary>
		/// <param name="transform">The transformation to apply to the constructed stroke outline.</param>
		/// <param name="lineWidth">The stroke width, in user-space units.</param>
		/// <param name="lineCap">The style used at the ends of open subpaths.</param>
		/// <param name="lineJoin">The style used where line segments meet.</param>
		/// <param name="miterLimit">The maximum ratio of miter length to line width when using miter joins.</param>
		/// <returns>A new mutable path whose filled region matches the transformed stroke outline.</returns>
		public unsafe CGPath CopyByStrokingPath (CGAffineTransform transform, nfloat lineWidth, CGLineCap lineCap, CGLineJoin lineJoin, nfloat miterLimit)
		{
			return CopyByStrokingPath (in transform, lineWidth, lineCap, lineJoin, miterLimit);
		}

		/// <summary>Creates a transformed path outlining the region painted by stroking this path.</summary>
		/// <param name="transform">The transformation to apply to the constructed stroke outline.</param>
		/// <param name="lineWidth">The stroke width, in user-space units.</param>
		/// <param name="lineCap">The style used at the ends of open subpaths.</param>
		/// <param name="lineJoin">The style used where line segments meet.</param>
		/// <param name="miterLimit">The maximum ratio of miter length to line width when using miter joins.</param>
		/// <returns>A new mutable path whose filled region matches the transformed stroke outline.</returns>
		public unsafe CGPath CopyByStrokingPath (in CGAffineTransform transform, nfloat lineWidth, CGLineCap lineCap, CGLineJoin lineJoin, nfloat miterLimit)
		{
			fixed (CGAffineTransform* transformPtr = &transform)
				return MakeMutable (CGPathCreateCopyByStrokingPath (Handle, transformPtr, lineWidth, lineCap, lineJoin, miterLimit), true);
		}

		public unsafe CGPath CopyByStrokingPath (nfloat lineWidth, CGLineCap lineCap, CGLineJoin lineJoin, nfloat miterLimit)
		{
			return MakeMutable (CGPathCreateCopyByStrokingPath (Handle, null, lineWidth, lineCap, lineJoin, miterLimit), true);
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static IntPtr CGPathCreateCopyByTransformingPath (/* CGPathRef */ IntPtr path, CGAffineTransform* transform);

		/// <summary>Creates a mutable copy of this path with a transformation applied to its points.</summary>
		/// <param name="transform">The transformation to apply to the copied points.</param>
		/// <returns>A new transformed path. This path is not changed.</returns>
		public CGPath CopyByTransformingPath (CGAffineTransform transform)
		{
			return CopyByTransformingPath (in transform);
		}

		/// <summary>Creates a mutable copy of this path with a transformation applied to its points.</summary>
		/// <param name="transform">The transformation to apply to the copied points.</param>
		/// <returns>A new transformed path. This path is not changed.</returns>
		public CGPath CopyByTransformingPath (in CGAffineTransform transform)
		{
			unsafe {
				fixed (CGAffineTransform* transformPtr = &transform)
					return MakeMutable (CGPathCreateCopyByTransformingPath (Handle, transformPtr), true);
			}
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static IntPtr CGPathCreateWithEllipseInRect (CGRect boundingRect, CGAffineTransform* transform);

		/// <summary>Creates a path containing a transformed ellipse.</summary>
		/// <param name="boundingRect">The bounding rectangle of the ellipse before transformation.</param>
		/// <param name="transform">The transformation to apply to the ellipse.</param>
		/// <returns>A new mutable path containing the ellipse as a closed subpath.</returns>
		static public unsafe CGPath EllipseFromRect (CGRect boundingRect, CGAffineTransform transform)
		{
			return EllipseFromRect (boundingRect, in transform);
		}

		/// <summary>Creates a path containing a transformed ellipse.</summary>
		/// <param name="boundingRect">The bounding rectangle of the ellipse before transformation.</param>
		/// <param name="transform">The transformation to apply to the ellipse.</param>
		/// <returns>A new mutable path containing the ellipse as a closed subpath.</returns>
		static public unsafe CGPath EllipseFromRect (CGRect boundingRect, in CGAffineTransform transform)
		{
			fixed (CGAffineTransform* transformPtr = &transform)
				return MakeMutable (CGPathCreateWithEllipseInRect (boundingRect, transformPtr), true);
		}

		/// <param name="boundingRect">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		static public unsafe CGPath EllipseFromRect (CGRect boundingRect)
		{
			return MakeMutable (CGPathCreateWithEllipseInRect (boundingRect, null), true);
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static IntPtr CGPathCreateWithRect (CGRect boundingRect, CGAffineTransform* transform);

		/// <summary>Creates a path containing a transformed rectangle.</summary>
		/// <param name="rectangle">The rectangle before transformation.</param>
		/// <param name="transform">The transformation to apply to the rectangle's corners.</param>
		/// <returns>A new mutable path containing the rectangle as a closed subpath.</returns>
		static public unsafe CGPath FromRect (CGRect rectangle, CGAffineTransform transform)
		{
			return FromRect (rectangle, in transform);
		}

		/// <summary>Creates a path containing a transformed rectangle.</summary>
		/// <param name="rectangle">The rectangle before transformation.</param>
		/// <param name="transform">The transformation to apply to the rectangle's corners.</param>
		/// <returns>A new mutable path containing the rectangle as a closed subpath.</returns>
		static public unsafe CGPath FromRect (CGRect rectangle, in CGAffineTransform transform)
		{
			fixed (CGAffineTransform* transformPtr = &transform)
				return MakeMutable (CGPathCreateWithRect (rectangle, transformPtr), true);
		}

		/// <param name="rectangle">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		static public unsafe CGPath FromRect (CGRect rectangle)
		{
			return MakeMutable (CGPathCreateWithRect (rectangle, null), true);
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static /* CGPathRef */ IntPtr CGPathCreateWithRoundedRect (CGRect rect, /* CGFloat */ nfloat cornerWidth, /* CGFloat */ nfloat cornerHeight, CGAffineTransform* transform);

		static unsafe CGPath _FromRoundedRect (CGRect rectangle, nfloat cornerWidth, nfloat cornerHeight, CGAffineTransform* transform)
		{
			if ((cornerWidth < 0) || (2 * cornerWidth > rectangle.Width))
				throw new ArgumentException (nameof (cornerWidth));
			if ((cornerHeight < 0) || (2 * cornerHeight > rectangle.Height))
				throw new ArgumentException (nameof (cornerHeight));
			return MakeMutable (CGPathCreateWithRoundedRect (rectangle, cornerWidth, cornerHeight, transform), true);
		}

		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("tvos")]
		static unsafe public CGPath FromRoundedRect (CGRect rectangle, nfloat cornerWidth, nfloat cornerHeight)
		{
			return _FromRoundedRect (rectangle, cornerWidth, cornerHeight, null);
		}

		/// <summary>Creates a path containing a transformed rounded rectangle.</summary>
		/// <param name="rectangle">The rectangle before transformation.</param>
		/// <param name="cornerWidth">The horizontal corner radius before transformation, between zero and half the rectangle's width.</param>
		/// <param name="cornerHeight">The vertical corner radius before transformation, between zero and half the rectangle's height.</param>
		/// <param name="transform">The transformation to apply to the rounded rectangle.</param>
		/// <returns>A new mutable path containing the rounded rectangle as a closed subpath.</returns>
		/// <exception cref="ArgumentException">A corner radius is negative or exceeds half the corresponding rectangle dimension.</exception>
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("tvos")]
		static public unsafe CGPath FromRoundedRect (CGRect rectangle, nfloat cornerWidth, nfloat cornerHeight, CGAffineTransform transform)
		{
			return FromRoundedRect (rectangle, cornerWidth, cornerHeight, in transform);
		}

		/// <summary>Creates a path containing a transformed rounded rectangle.</summary>
		/// <param name="rectangle">The rectangle before transformation.</param>
		/// <param name="cornerWidth">The horizontal corner radius before transformation, between zero and half the rectangle's width.</param>
		/// <param name="cornerHeight">The vertical corner radius before transformation, between zero and half the rectangle's height.</param>
		/// <param name="transform">The transformation to apply to the rounded rectangle.</param>
		/// <returns>A new mutable path containing the rounded rectangle as a closed subpath.</returns>
		/// <exception cref="ArgumentException">A corner radius is negative or exceeds half the corresponding rectangle dimension.</exception>
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("tvos")]
		static public unsafe CGPath FromRoundedRect (CGRect rectangle, nfloat cornerWidth, nfloat cornerHeight, in CGAffineTransform transform)
		{
			fixed (CGAffineTransform* transformPtr = &transform)
				return _FromRoundedRect (rectangle, cornerWidth, cornerHeight, transformPtr);
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		unsafe extern static void CGPathAddRoundedRect (/* CGMutablePathRef */ IntPtr path, CGAffineTransform* transform, CGRect rect, /* CGFloat */ nfloat cornerWidth, /* CGFloat */ nfloat cornerHeight);

		/// <summary>Adds a transformed rounded rectangle as a closed subpath.</summary>
		/// <param name="transform">The transformation to apply to the rounded rectangle.</param>
		/// <param name="rect">The rectangle before transformation.</param>
		/// <param name="cornerWidth">The horizontal corner radius before transformation.</param>
		/// <param name="cornerHeight">The vertical corner radius before transformation.</param>
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("tvos")]
		public unsafe void AddRoundedRect (CGAffineTransform transform, CGRect rect, nfloat cornerWidth, nfloat cornerHeight)
		{
			AddRoundedRect (in transform, rect, cornerWidth, cornerHeight);
		}

		/// <summary>Adds a transformed rounded rectangle as a closed subpath.</summary>
		/// <param name="transform">The transformation to apply to the rounded rectangle.</param>
		/// <param name="rect">The rectangle before transformation.</param>
		/// <param name="cornerWidth">The horizontal corner radius before transformation.</param>
		/// <param name="cornerHeight">The vertical corner radius before transformation.</param>
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("tvos")]
		public unsafe void AddRoundedRect (in CGAffineTransform transform, CGRect rect, nfloat cornerWidth, nfloat cornerHeight)
		{
			fixed (CGAffineTransform* transformPtr = &transform)
				CGPathAddRoundedRect (Handle, transformPtr, rect, cornerWidth, cornerHeight);
		}

		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("tvos")]
		public unsafe void AddRoundedRect (CGRect rect, nfloat cornerWidth, nfloat cornerHeight)
		{
			CGPathAddRoundedRect (Handle, null, rect, cornerWidth, cornerHeight);
		}
#endif // !COREBUILD
	}
}
