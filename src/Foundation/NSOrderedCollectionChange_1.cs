using System.Collections.Generic;
using System.Collections;

#nullable enable

namespace Foundation {
	/// <summary>An insertion or removal of a typed object in an ordered collection.</summary>
	/// <typeparam name="TKey">The type of the changed object.</typeparam>
	[SupportedOSPlatform ("ios"), SupportedOSPlatform ("tvos"), SupportedOSPlatform ("macos"), SupportedOSPlatform ("maccatalyst")]
	[Register (SkipRegistration = true)]
	public sealed partial class NSOrderedCollectionChange<TKey> : NSOrderedCollectionChange
		where TKey : class, INativeObject {

		/// <summary>Creates an insertion or removal change.</summary>
		/// <param name="anObject">The changed object, or <see langword="null" /> if it is omitted.</param>
		/// <param name="type">Whether the change inserts or removes the object.</param>
		/// <param name="index">The index in the final collection for an insertion, or in the original collection for a removal.</param>
		/// <returns>The new change.</returns>
		public static NSOrderedCollectionChange<TKey> ChangeWithObject (TKey? anObject, NSCollectionChangeType type, nuint index)
		{
			var change = new NSOrderedCollectionChange<TKey> (NSOrderedCollectionChange._ChangeWithObject (anObject.GetHandle (), type, index));
			GC.KeepAlive (anObject);
			return change;
		}

		/// <summary>Creates an insertion or removal change with an associated move index.</summary>
		/// <param name="anObject">The changed object, or <see langword="null" /> if it is omitted.</param>
		/// <param name="type">Whether the change inserts or removes the object.</param>
		/// <param name="index">The index in the final collection for an insertion, or in the original collection for a removal.</param>
		/// <param name="associatedIndex">The corresponding index in the other collection for a move, or <see cref="NSRange.NotFound" /> if there is none.</param>
		/// <returns>The new change.</returns>
		public static NSOrderedCollectionChange<TKey> ChangeWithObject (TKey? anObject, NSCollectionChangeType type, nuint index, nuint associatedIndex)
		{
			var change = new NSOrderedCollectionChange<TKey> (NSOrderedCollectionChange._ChangeWithObject (anObject.GetHandle (), type, index, associatedIndex));
			GC.KeepAlive (anObject);
			return change;
		}

		internal NSOrderedCollectionChange (NativeHandle handle) : base (handle) { }

		/// <summary>Creates an insertion or removal change.</summary>
		/// <param name="anObject">The changed object, or <see langword="null" /> if it is omitted.</param>
		/// <param name="type">Whether the change inserts or removes the object.</param>
		/// <param name="index">The index in the final collection for an insertion, or in the original collection for a removal.</param>
		public NSOrderedCollectionChange (TKey? anObject, NSCollectionChangeType type, nuint index)
			: base (anObject.GetHandle (), type, index)
		{
			GC.KeepAlive (anObject);
		}

		/// <summary>Creates an insertion or removal change with an associated move index.</summary>
		/// <param name="anObject">The changed object, or <see langword="null" /> if it is omitted.</param>
		/// <param name="type">Whether the change inserts or removes the object.</param>
		/// <param name="index">The index in the final collection for an insertion, or in the original collection for a removal.</param>
		/// <param name="associatedIndex">The corresponding index in the other collection for a move, or <see cref="NSRange.NotFound" /> if there is none.</param>
		[DesignatedInitializer]
		public NSOrderedCollectionChange (TKey? anObject, NSCollectionChangeType type, nuint index, nuint associatedIndex)
			: base (anObject.GetHandle (), type, index, associatedIndex)
		{
			GC.KeepAlive (anObject);
		}

		/// <summary>Gets the inserted or removed object, or <see langword="null" /> if it is omitted.</summary>
		public new TKey? Object => Runtime.GetINativeObject<TKey> (_Object, false);
	}
}
