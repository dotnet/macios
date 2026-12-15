//
// This file contains a generic version of NSOrderedCollectionDifference
//
#nullable enable
using System.Collections.Generic;
using System.Collections;

namespace Foundation {
	/// <summary>Transforms an individual typed change in an ordered collection difference.</summary>
	/// <typeparam name="TKey">The type of the changed object.</typeparam>
	/// <param name="collectionChange">The change to transform.</param>
	/// <returns>The transformed change, which must not be <see langword="null" />.</returns>
	public delegate NSOrderedCollectionChange<TKey> NSOrderedCollectionDifferenceGetDifferenceHandler<TKey> (NSOrderedCollectionChange<TKey> collectionChange)
		where TKey : class, INativeObject;

	/// <summary>A collection of typed insertion and removal changes between two ordered collections.</summary>
	/// <typeparam name="TKey">The type of the changed objects.</typeparam>
	[SupportedOSPlatform ("ios"), SupportedOSPlatform ("tvos"), SupportedOSPlatform ("macos"), SupportedOSPlatform ("maccatalyst")]
	[Register (SkipRegistration = true)]
	public sealed partial class NSOrderedCollectionDifference<TKey> : NSOrderedCollectionDifference
		where TKey : class, INativeObject {

		internal NSOrderedCollectionDifference (NativeHandle handle)
			: base (handle) { }

		/// <summary>Creates a difference from insertion and removal changes.</summary>
		/// <param name="changes">The changes in the difference.</param>
		public NSOrderedCollectionDifference (NSOrderedCollectionChange<TKey> [] changes)
			: base (changes) { }

		/// <summary>Creates a difference from insertion indexes, removal indexes, and additional changes.</summary>
		/// <param name="inserts">Insertion indexes in the final collection.</param>
		/// <param name="insertedObjects">Inserted objects in index order, or <see langword="null" /> to omit them.</param>
		/// <param name="removes">Removal indexes in the original collection.</param>
		/// <param name="removedObjects">Removed objects in index order, or <see langword="null" /> to omit them.</param>
		/// <param name="changes">Additional insertion and removal changes.</param>
		[DesignatedInitializer]
		public NSOrderedCollectionDifference (NSIndexSet inserts, TKey []? insertedObjects, NSIndexSet removes, TKey []? removedObjects, NSOrderedCollectionChange<TKey> [] changes)
			: base (NSObjectFlag.Empty)
		{
			using var insertedArray = insertedObjects is null ? null : NSArray.FromNSObjects (insertedObjects);
			using var removedArray = removedObjects is null ? null : NSArray.FromNSObjects (removedObjects);
			InitializeHandle (_Init (inserts, insertedArray, removes, removedArray, changes), "initWithInsertIndexes:insertedObjects:removeIndexes:removedObjects:additionalChanges:");
		}

		/// <summary>Creates a difference from insertion and removal indexes.</summary>
		/// <param name="inserts">Insertion indexes in the final collection.</param>
		/// <param name="insertedObjects">Inserted objects in index order, or <see langword="null" /> to omit them.</param>
		/// <param name="removes">Removal indexes in the original collection.</param>
		/// <param name="removedObjects">Removed objects in index order, or <see langword="null" /> to omit them.</param>
		public NSOrderedCollectionDifference (NSIndexSet inserts, TKey []? insertedObjects, NSIndexSet removes, TKey []? removedObjects)
			: base (NSObjectFlag.Empty)
		{
			using var insertedArray = insertedObjects is null ? null : NSArray.FromNSObjects (insertedObjects);
			using var removedArray = removedObjects is null ? null : NSArray.FromNSObjects (removedObjects);
			InitializeHandle (_Init (inserts, insertedArray, removes, removedArray), "initWithInsertIndexes:insertedObjects:removeIndexes:removedObjects:");
		}

		/// <summary>Gets the insertion changes, ordered by increasing index in the final collection.</summary>
		public new NSOrderedCollectionChange<TKey> [] Insertions => NSArray.NonNullArrayFromHandleDropNullElements (_Insertions, handle => Runtime.GetNSObject<NSOrderedCollectionChange<TKey>> (handle) ?? throw new InvalidOperationException ("The native change is null."));

		/// <summary>Gets the removal changes, ordered by increasing index in the original collection.</summary>
		public new NSOrderedCollectionChange<TKey> [] Removals => NSArray.NonNullArrayFromHandleDropNullElements (_Removals, handle => Runtime.GetNSObject<NSOrderedCollectionChange<TKey>> (handle) ?? throw new InvalidOperationException ("The native change is null."));

		/// <summary>Creates a difference by transforming each change in this difference.</summary>
		/// <param name="callback">Transforms each change and returns a non-null change.</param>
		/// <returns>The transformed difference.</returns>
		/// <exception cref="ArgumentNullException"><paramref name="callback" /> is <see langword="null" />.</exception>
		public NSOrderedCollectionDifference<TKey>? GetDifference (NSOrderedCollectionDifferenceGetDifferenceHandler<TKey> callback)
		{
			if (callback is null)
				throw new ArgumentNullException (nameof (callback));

			unsafe {
				using var block = CreateTransformBlock (change => callback (Runtime.GetNSObject<NSOrderedCollectionChange<TKey>> (change) ?? throw new InvalidOperationException ("The native change is null.")));
				return Runtime.GetNSObject<NSOrderedCollectionDifference<TKey>> (_GetDifference (&block));
			}
		}

		/// <summary>Creates a difference that reverses these changes.</summary>
		/// <returns>A difference with insertions and removals exchanged.</returns>
		public new NSOrderedCollectionDifference<TKey>? GetInverseDifference ()
			=> Runtime.GetNSObject<NSOrderedCollectionDifference<TKey>> (_InverseDifference ());

	}
}
