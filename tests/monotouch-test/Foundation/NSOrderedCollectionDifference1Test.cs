using System.Collections;
using CoreGraphics;

namespace MonoTouchFixtures.Foundation {
	[TestFixture]
	[Preserve (AllMembers = true)]
	public class NSOrderedCollectionDifference1Test {

		[Test]
		public void InsertionsAndRemovalsTest ()
		{
			using var data = new NSString ("Foo");
			using var change = NSOrderedCollectionChange<NSString>.ChangeWithObject (data, NSCollectionChangeType.Insert, 0);
			var changes = new NSOrderedCollectionChange<NSString> [] { change };
			using var diff = new NSOrderedCollectionDifference<NSString> (changes);
			Assert.That (diff.Insertions.Length, Is.EqualTo (1), "Insertions");
			Assert.That (diff.Insertions [0].Object, Is.EqualTo (data), "Inserted object");
			Assert.That (diff.Removals, Is.Empty, "Removals");
		}

		[Test]
		public void CachedNonGenericChanges ()
		{
			using var inserted = new NSString ("Inserted");
			using var removed = new NSString ("Removed");
			using var indexes = new NSIndexSet (0);
			using var difference = new NSOrderedCollectionDifference<NSString> (indexes, new [] { inserted }, indexes, new [] { removed });
			var baseInsertions = ((NSOrderedCollectionDifference) difference).Insertions;
			var baseRemovals = ((NSOrderedCollectionDifference) difference).Removals;
			Assert.That (baseInsertions [0], Is.TypeOf<NSOrderedCollectionChange> (), "Base insertion wrapper");
			Assert.That (baseRemovals [0], Is.TypeOf<NSOrderedCollectionChange> (), "Base removal wrapper");
			var insertions = difference.Insertions;
			var removals = difference.Removals;
			Assert.That (insertions.Length, Is.EqualTo (1), "Insertion count");
			Assert.That (removals.Length, Is.EqualTo (1), "Removal count");
			Assert.That (insertions [0].Object, Is.EqualTo (inserted), "Inserted object");
			Assert.That (removals [0].Object, Is.EqualTo (removed), "Removed object");
			GC.KeepAlive (baseInsertions);
			GC.KeepAlive (baseRemovals);
		}

		[Test]
		public void TransformNativeObjects ()
		{
			using var original = new CGColor (1, 0, 0);
			using var replacement = new CGColor (0, 1, 0);
			using var change = new NSOrderedCollectionChange<CGColor> (original, NSCollectionChangeType.Insert, 0);
			using var diff = new NSOrderedCollectionDifference<CGColor> (new [] { change });
			var calls = 0;
			using var transformed = diff.GetDifference (item => {
				calls++;
				Assert.That (item.Object?.Handle, Is.EqualTo (original.Handle), "Callback object");
				return new NSOrderedCollectionChange<CGColor> (replacement, item.ChangeType, item.Index, item.AssociatedIndex);
			});
			Assert.That (calls, Is.EqualTo (1), "Callback count");
			Assert.That (transformed?.Insertions [0].Object?.Handle, Is.EqualTo (replacement.Handle), "Transformed object");
			using var inverse = transformed?.GetInverseDifference ();
			Assert.That (inverse?.Removals [0].Object?.Handle, Is.EqualTo (replacement.Handle), "Inverse object");
		}

		[Test]
		public void ArrayAndOrderedSetDifferences ()
		{
			using var first = new NSString ("First");
			using var second = new NSString ("Second");
			using var originalArray = NSArray<NSString>.FromNSObjects (first);
			using var changedArray = NSArray<NSString>.FromNSObjects (first, second);
			var arrayCalls = 0;
			using var arrayDiff = changedArray.GetDifferenceFromArray (originalArray, 0, (a, b) => {
				arrayCalls++;
				return a?.ToString () == b?.ToString ();
			});
			Assert.That (arrayCalls, Is.GreaterThan (0), "Array callback count");
			Assert.That (arrayDiff?.Insertions [0].Object, Is.EqualTo (second), "Array insertion");
			Assert.That (originalArray.GetArrayByApplyingDifference (arrayDiff), Is.EqualTo (new [] { first, second }), "Applied array");
			using var originalSet = new NSOrderedSet<NSString> (first);
			using var changedSet = new NSOrderedSet<NSString> (first, second);
			var setCalls = 0;
			using var setDiff = changedSet.GetDifference (originalSet, 0, (a, b) => {
				setCalls++;
				return a?.ToString () == b?.ToString ();
			});
			Assert.That (setCalls, Is.GreaterThan (0), "Set callback count");
			Assert.That (setDiff?.Insertions [0].Object, Is.EqualTo (second), "Set insertion");
			using var appliedSet = originalSet.GetOrderedSet (setDiff);
			Assert.That (appliedSet?.Count, Is.EqualTo ((nint) 2), "Applied set count");
			Assert.That (appliedSet? [1], Is.EqualTo (second), "Applied set object");
		}

		[Test]
		public void NativeObjectEquivalence ()
		{
			using var first = new CGColor (1, 0, 0);
			using var second = new CGColor (0, 1, 0);
			using var original = NSArray<CGColor>.FromNSObjects (first);
			using var changed = NSArray<CGColor>.FromNSObjects (first, second);
			var calls = 0;
			using var difference = changed.GetDifferenceFromArray (original, 0, (a, b) => {
				calls++;
				return a?.Handle == b?.Handle;
			});
			Assert.That (calls, Is.GreaterThan (0), "Callback count");
			Assert.That (difference?.Insertions [0].Object?.Handle, Is.EqualTo (second.Handle), "Inserted object");
		}

		[TestCase (false)]
		[TestCase (true)]
		public void NullElements (bool useOrderedSet)
		{
			using var first = new NSString ("First");
			var nsNull = NSNull.Null;
			CheckNullElements<NSString> (first, null, useOrderedSet);
			CheckNullElements<NSObject> (first, nsNull, useOrderedSet);
		}

		static void CheckNullElements<TKey> (TKey first, TKey expectedNull, bool useOrderedSet) where TKey : class, INativeObject
		{
			var nullCalls = 0;
			NSOrderedCollectionDifferenceEquivalenceTest<TKey> compare = (a, b) => {
				if (Equals (a, expectedNull) && Equals (b, first) || Equals (a, first) && Equals (b, expectedNull))
					nullCalls++;
				return Equals (a, b);
			};
			using var originalArray = NSArray<TKey>.FromNSObjects (first);
			using var changedArray = NSArray<TKey>.FromNSObjects (new TKey [] { null });
			using var originalSet = new NSOrderedSet<TKey> (first);
			using var changedSet = new NSOrderedSet<TKey> (new TKey [] { null });
			using var difference = useOrderedSet
				? changedSet.GetDifference (originalSet, 0, compare)
				: changedArray.GetDifferenceFromArray (originalArray, 0, compare);
			Assert.That (nullCalls, Is.GreaterThan (0), "Null callback count");
			Assert.That (difference.Insertions.Length, Is.EqualTo (1), "Insertion count");
			Assert.That (difference.Insertions [0].Object, Is.EqualTo (expectedNull), "Inserted null object");
			Assert.That (difference.Removals [0].Object, Is.EqualTo (first), "Removed object");
		}

		[Test]
		public void CompatibleNSNullObject ()
		{
			using var inserts = new NSIndexSet (0);
			using var removes = new NSIndexSet ();
			using var difference = new NSOrderedCollectionDifference<NSNull> (inserts, new [] { NSNull.Null }, removes, null);
			Assert.That (difference.Insertions [0].Object, Is.SameAs (NSNull.Null), "Compatible null object");
		}

		[Test]
		public void ApplyDifferences ()
		{
			using var first = new NSString ("First");
			using var second = new NSString ("Second");
			using var array = new NSMutableArray<NSString> (first);
			using var changed = NSArray<NSString>.FromNSObjects (first, second);
			using var difference = changed.GetDifference (new [] { first });
			array.ApplyDifference (difference);
			Assert.That (array.ToArray (), Is.EqualTo (new [] { first, second }), "Mutable array");
			using var set = new NSMutableOrderedSet<NSString> (first);
			set.ApplyDifference (difference);
			Assert.That (set.Count, Is.EqualTo ((nint) 2), "Mutable set count");
			Assert.That (set [1], Is.EqualTo (second), "Mutable set object");
		}

		[Test]
		public void NullArrayArguments ()
		{
			using var array = new NSArray<NSString> ();
			Assert.Throws<ArgumentNullException> (() => array.GetDifference ((NSString []) null), "Null array");
			Assert.Throws<ArgumentNullException> (() => array.GetDifference ((NSString []) null, 0), "Null array with options");
		}

		[Test]
		public void OmittedObjects ()
		{
			using var insertIndexes = new NSIndexSet (0);
			using var removeIndexes = new NSIndexSet ();
			using var difference = new NSOrderedCollectionDifference<NSString> (insertIndexes, null, removeIndexes, null);
			Assert.That (difference.Insertions.Length, Is.EqualTo (1), "Insertion count");
			Assert.That (difference.Insertions [0].Object, Is.Null, "Omitted insertion");
			using var withChanges = new NSOrderedCollectionDifference<NSString> (insertIndexes, null, removeIndexes, null, []);
			Assert.That (withChanges.Insertions.Length, Is.EqualTo (1), "Additional changes insertion count");
			Assert.That (withChanges.Insertions [0].Object, Is.Null, "Additional changes omitted insertion");
		}
	}
}
