//
// This file contains a generic version of NSArray
//
// Authors:
//		Alex Soto	(alex.soto@xamarin.com)
//
// Copyright 2015, Xamarin Inc.
//

#nullable enable

using System.Collections.Generic;
using System.Collections;

namespace Foundation {
	/// <summary>Compares two objects when calculating an ordered collection difference.</summary>
	/// <typeparam name="TValue">The type of objects to compare.</typeparam>
	/// <param name="first">The first object to compare.</param>
	/// <param name="second">The second object to compare.</param>
	/// <returns><see langword="true" /> if the objects are equivalent; otherwise, <see langword="false" />.</returns>
	public delegate bool NSOrderedCollectionDifferenceEquivalenceTest<TValue> (TValue? first, TValue? second);
	/// <typeparam name="TKey">To be added.</typeparam>
	///     <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	[Register (SkipRegistration = true)]
	public sealed partial class NSArray<TKey> : NSArray, IEnumerable<TKey>
		where TKey : class, INativeObject {

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public NSArray ()
		{
		}

		/// <param name="coder">The unarchiver object.</param>
		///         <summary>A constructor that initializes the object from the data stored in the unarchiver object.</summary>
		///         <remarks>
		///           <para>This constructor is provided to allow the class to be initialized from an unarchiver (for example, during NIB deserialization).   This is part of the <see cref="Foundation.NSCoding" />  protocol.</para>
		///           <para>If developers want to create a subclass of this object and continue to support deserialization from an archive, they should implement a constructor with an identical signature: taking a single parameter of type <see cref="Foundation.NSCoder" /> and decorate it with the [Export("initWithCoder:"] attribute declaration.</para>
		///           <para>The state of this object can also be serialized by using the companion method, EncodeTo.</para>
		///         </remarks>
		public NSArray (NSCoder coder) : base (coder)
		{
		}

		internal NSArray (NativeHandle handle) : base (handle)
		{
		}

		/// <param name="items">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		static public NSArray<TKey> FromNSObjects (params TKey [] items)
		{
			if (items is null)
				throw new ArgumentNullException (nameof (items));

			return FromNSObjects (items.Length, items);
		}

		/// <param name="count">To be added.</param>
		///         <param name="items">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		static public NSArray<TKey> FromNSObjects (int count, params TKey [] items)
		{
			if (items is null)
				throw new ArgumentNullException (nameof (items));

			if (count > items.Length)
				throw new ArgumentException ("count is larger than the number of items", "count");

			IntPtr buf = Marshal.AllocHGlobal ((IntPtr) (count * IntPtr.Size));
			for (nint i = 0; i < count; i++) {
				var item = items [i];
				// The analyzer cannot deal with arrays, we manually keep alive the whole array below
#pragma warning disable RBI0014
				IntPtr h = item is null ? NSNull.NullHandle : item.Handle;
				Marshal.WriteIntPtr (buf, (int) (i * IntPtr.Size), h);
#pragma warning restore RBI0014
			}
			IntPtr ret = NSArray.FromObjects (buf, count);
			var arr = Runtime.GetNSObject<NSArray<TKey>> (ret)!;
			Marshal.FreeHGlobal (buf);
			GC.KeepAlive (items);
			return arr;
		}

		#region IEnumerable<TKey>
		/// <summary>Returns an enumerator that iterates through the array.</summary>
		/// <returns>An enumerator that can be used to iterate through the array.</returns>
		public new IEnumerator<TKey> GetEnumerator ()
		{
			return new NSFastEnumerator<TKey> (this);
		}
		#endregion

		#region IEnumerable implementation
		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		IEnumerator IEnumerable.GetEnumerator ()
		{
			return new NSFastEnumerator<TKey> (this);
		}
		#endregion

		/// <summary>Gets the element at the specified index.</summary>
		/// <param name="idx">The zero-based index of the element to retrieve.</param>
		/// <value>The element at <paramref name="idx" />, or <see langword="null" /> if the element cannot be converted to <typeparamref name="TKey" />.</value>
		public TKey? this [nint idx] {
			get {
				return GetItem<TKey> ((nuint) idx);
			}
		}

		/// <summary>Converts this <see cref="NSArray{TKey}" /> to a strongly-typed C# array, where <see cref="NSNull" /> elements are converted to <see langword="null" />.</summary>
		/// <returns>A C# array of <typeparamref name="TKey" /> elements. Elements that are <see cref="NSNull" /> in the source array are represented as <see langword="null" />.</returns>
		public new TKey? [] ToArray ()
		{
			return base.ToArray<TKey> ();
		}

		/// <summary>Calculates the changes needed to transform another array into this array.</summary>
		/// <param name="other">The original array.</param>
		/// <param name="options">Options that control the calculation.</param>
		/// <returns>The changes from <paramref name="other" /> to this array.</returns>
		/// <exception cref="ArgumentNullException"><paramref name="other" /> is <see langword="null" />.</exception>
		public NSOrderedCollectionDifference<TKey>? GetDifference (TKey [] other, NSOrderedCollectionDifferenceCalculationOptions options)
		{
			ArgumentNullException.ThrowIfNull (other);
			using var array = NSArray.FromNSObjects (other);
			return Runtime.GetNSObject<NSOrderedCollectionDifference<TKey>> (_GetDifference (array, options));
		}

		/// <summary>Calculates the changes needed to transform another array into this array.</summary>
		/// <param name="other">The original array.</param>
		/// <returns>The changes from <paramref name="other" /> to this array.</returns>
		/// <exception cref="ArgumentNullException"><paramref name="other" /> is <see langword="null" />.</exception>
		public NSOrderedCollectionDifference<TKey>? GetDifference (TKey [] other)
		{
			ArgumentNullException.ThrowIfNull (other);
			using var array = NSArray.FromNSObjects (other);
			return Runtime.GetNSObject<NSOrderedCollectionDifference<TKey>> (_GetDifference (array));
		}

		/// <summary>Creates an array by applying the specified changes to this array.</summary>
		/// <param name="difference">The changes to apply.</param>
		/// <returns>The resulting array, or <see langword="null" /> if the changes cannot be applied.</returns>
		public new TKey? []? GetArrayByApplyingDifference (NSOrderedCollectionDifference difference)
			=> NSArray.ArrayFromHandle<TKey> (_GetArrayByApplyingDifference (difference));

		/// <summary>Calculates the changes from another array to this array using a custom comparison.</summary>
		/// <param name="other">The original array.</param>
		/// <param name="options">Options that control the calculation.</param>
		/// <param name="equivalenceTest">Determines whether two objects are equivalent.</param>
		/// <returns>The changes from <paramref name="other" /> to this array.</returns>
		/// <exception cref="ArgumentNullException"><paramref name="equivalenceTest" /> is <see langword="null" />.</exception>
		public NSOrderedCollectionDifference<TKey>? GetDifferenceFromArray (NSArray<TKey> other, NSOrderedCollectionDifferenceCalculationOptions options, NSOrderedCollectionDifferenceEquivalenceTest<TKey> equivalenceTest)
		{
			if (equivalenceTest is null)
				throw new ArgumentNullException (nameof (equivalenceTest));

			unsafe {
				using var block = NSOrderedCollectionDifference.CreateEquivalenceTestBlock ((first, second) => equivalenceTest (NSOrderedCollectionChange<TKey>.GetObject (first), NSOrderedCollectionChange<TKey>.GetObject (second)));
				return Runtime.GetNSObject<NSOrderedCollectionDifference<TKey>> (_GetDifferenceFromArray (other, options, &block));
			}
		}
	}
}
