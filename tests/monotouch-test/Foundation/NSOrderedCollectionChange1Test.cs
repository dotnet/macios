using CoreGraphics;

namespace MonoTouchFixtures.Foundation {
	[TestFixture]
	[Preserve (AllMembers = true)]
	public class NSOrderedCollectionChange1Test {

		[Test]
		public void ChangeWithObjectTest ()
		{
			TestRuntime.AssertXcodeVersion (13, 0);

			using var str = new NSString ("Test");
			using var change = NSOrderedCollectionChange<NSString>.ChangeWithObject (str, NSCollectionChangeType.Insert, 0);
			Assert.That (change.Object, Is.EqualTo (str), "Content");
			Assert.That (change.Index, Is.EqualTo ((nuint) 0), "Index");
		}

		[Test]
		public void ChangeWithObjectWithAssociatedIndexTest ()
		{
			TestRuntime.AssertXcodeVersion (13, 0);

			using var str = new NSString ("Test");
			using var change = NSOrderedCollectionChange<NSString>.ChangeWithObject (str, NSCollectionChangeType.Insert, 0, 1);
			Assert.That (change.Object, Is.EqualTo (str), "Content");
			Assert.That (change.Index, Is.EqualTo ((nuint) 0), "Index");
			Assert.That (change.AssociatedIndex, Is.EqualTo ((nuint) 1));
		}

		[Test]
		public void NullObject ()
		{
			using var change = new NSOrderedCollectionChange<NSString> (null, NSCollectionChangeType.Insert, 0);
			using var associatedChange = new NSOrderedCollectionChange<NSString> (null, NSCollectionChangeType.Remove, 1, 0);
			Assert.That (change.Object, Is.Null, "Constructor");
			Assert.That (associatedChange.Object, Is.Null, "Associated constructor");
		}

		[TestCase (false)]
		[TestCase (true)]
		public void NativeObject (bool useFactory)
		{
			CGColor returned;
			using (var pool = new NSAutoreleasePool ()) {
				using var color = new CGColor (1, 0, 0);
				using var change = useFactory
					? NSOrderedCollectionChange<CGColor>.ChangeWithObject (color, NSCollectionChangeType.Insert, 0)
					: new NSOrderedCollectionChange<CGColor> (color, NSCollectionChangeType.Insert, 0);
				returned = change.Object;
				Assert.That (returned, Is.Not.Null, "Object");
				Assert.That (returned.Handle, Is.EqualTo (color.Handle), "Handle");
			}
			using (returned) {
				Assert.That (returned.Components, Is.EqualTo (new nfloat [] { 1, 0, 0, 1 }), "Components after releasing original owners");
			}
		}
	}
}
