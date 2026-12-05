using System.Threading;

using Bindings.Test;
using CoreGraphics;

namespace Xamarin.Tests {
	[TestFixture]
	[Preserve (AllMembers = true)]
	public class RuntimeTest {
		[TestCase (false)]
		[TestCase (true)]
		public void StructArrayBounds (bool nullable)
		{
			using var obj = new StructArrayTest ();
			var points = new [] { new CGPoint (1, 2), new CGPoint (3, 4) };
			Action<CGPoint [], nint> record = nullable ? obj.RecordNullablePoints : obj.RecordPoints;

			Assert.Throws<ArgumentOutOfRangeException> (() => record (points, -1), "negative count");
			Assert.That (obj.CallCount, Is.EqualTo ((nint) 0), "negative count did not reach native code");
			Assert.Throws<ArgumentOutOfRangeException> (() => record (points, points.Length + 1), "oversized count");
			Assert.That (obj.CallCount, Is.EqualTo ((nint) 0), "oversized count did not reach native code");
			Assert.Throws<ArgumentOutOfRangeException> (() => record (points, nint.MaxValue), "maximum count");
			Assert.That (obj.CallCount, Is.EqualTo ((nint) 0), "maximum count did not reach native code");

			record (points, 1);
			Assert.That (obj.CallCount, Is.EqualTo ((nint) 1), "prefix reached native code");
			Assert.That (obj.LastCount, Is.EqualTo ((nint) 1), "prefix length");
			Assert.That (obj.LastBufferWasNull, Is.False, "prefix buffer");

			record (points, points.Length);
			Assert.That (obj.CallCount, Is.EqualTo ((nint) 2), "full array reached native code");
			Assert.That (obj.LastCount, Is.EqualTo ((nint) points.Length), "full array length");
		}

		[Test]
		public void StructArrayNullAndEmpty ()
		{
			using var obj = new StructArrayTest ();
#pragma warning disable CS8625
			Assert.Throws<ArgumentNullException> (() => obj.RecordPoints (null, 0), "required null buffer");
#pragma warning restore CS8625
			Assert.Throws<ArgumentOutOfRangeException> (() => obj.RecordNullablePoints (null, 1), "null buffer with nonzero count");
			Assert.Throws<ArgumentOutOfRangeException> (() => obj.RecordNullablePoints (null, -1), "null buffer with negative count");
			Assert.That (obj.CallCount, Is.EqualTo ((nint) 0), "invalid buffers did not reach native code");

			obj.RecordNullablePoints (null, 0);
			Assert.That (obj.CallCount, Is.EqualTo ((nint) 1), "null buffer reached native code");
			Assert.That (obj.LastCount, Is.EqualTo ((nint) 0), "null count");
			Assert.That (obj.LastBufferWasNull, Is.True, "null buffer");

			obj.RecordPoints ([], 0);
			Assert.That (obj.CallCount, Is.EqualTo ((nint) 2), "empty buffer reached native code");
			Assert.That (obj.LastCount, Is.EqualTo ((nint) 0), "empty count");
			Assert.That (obj.LastBufferWasNull, Is.True, "empty buffer");
		}

		[Test]
		public void GlobalStringTest ()
		{
			Assert.That ((string) Globals.GlobalString, Is.EqualTo ("There's nothing cruvus here!"), "Global string");
		}

		[Test]
		public void WrapperTypeLookupTest ()
		{
			using (var assigner = new MyProtocolAssigner ()) {
				assigner.SetProtocol ();
			}
		}

		class MyProtocolAssigner : ProtocolAssigner {
			public bool Called;
			public override void CompletedSetProtocol (IProtocolAssignerProtocol value)
			{
				Called = true;
			}
		}

		public void EvilDeallocatorTest ()
		{
			// Create a few toggle-ref objects
			for (var i = 0; i < 10; i++) {
				var ed = new EvilDeallocator ();
				ed.MarkMeDirty ();
			}
			// Now create an object that will call a managed callback in its destructor
			using (var evil = new EvilDeallocator ()) {
				evil.EvilCallback += (int obj) => {
					// Running the GC will cause the GC to check the toggle-ref status
					// of the objects we created above.
					var t = new Thread (() => {
						GC.Collect ();
					});
					t.Start ();
					t.Join (); // If the test fails, this will deadlock.
				};
			}
		}

		[Test]
		public void MainThreadDeallocationTest ()
		{
#if OPTIMIZEALL
			if (!TestRuntime.IsLinkAll)
				Assert.Ignore ("This test must be processed by the linker if all optimizations are turned on.");
#endif

			ObjCBlockTester.CallAssertMainThreadBlockRelease ((callback) => {
				callback (42);
			});

			using (var main_thread_tester = new MainThreadTest ()) {
				main_thread_tester.CallAssertMainThreadBlockReleaseCallback ();
			}
		}

		[Test]
		public void MainThreadDeallocationTestQOS ()
		{
#if OPTIMIZEALL
			if (!TestRuntime.IsLinkAll)
				Assert.Ignore ("This test must be processed by the linker if all optimizations are turned on.");
#endif

			ObjCBlockTester.CallAssertMainThreadBlockReleaseQOS ((callback) => {
				callback (42);
			});

			using (var main_thread_tester = new MainThreadTest ()) {
				main_thread_tester.CallAssertMainThreadBlockReleaseCallbackQOS ();
			}
		}

		class MainThreadTest : ObjCBlockTester {
			public override void AssertMainThreadBlockReleaseCallback (InnerBlock completionHandler)
			{
				completionHandler (42);
			}
		}

		[Test]
		public void SwiftTest ()
		{
			TestRuntime.AssertXcodeVersion (13, 0);
			using var obj = new SwiftTestClass ();
			Assert.That (obj.SayHello (), Is.EqualTo ("Hello from Swift"), "Hello");
		}

		[Test]
		public void SwiftTypeEncodings ()
		{
			TestRuntime.AssertXcodeVersion (13, 0);

			using var obj = new SwiftTestClass ();

			Assert.That (obj.DoSomething ("42"), Is.EqualTo ("42"), "DoSomething");

			string? asyncResult = null;
			obj.DoSomethingAsync ("dolphins", (v) => asyncResult = v);
			var done = TestRuntime.RunAsync (TimeSpan.FromSeconds (5), () => asyncResult is not null);
			Assert.That (asyncResult, Is.EqualTo ("dolphins"), "DoSomethingAsync");
			Assert.That (done, Is.True, "Done");

			obj.DoSomethingComplexAsync ("fish", IntPtr.Zero, (v) => asyncResult = v);
			done = TestRuntime.RunAsync (TimeSpan.FromSeconds (5), () => asyncResult is not null);
			Assert.That (asyncResult, Is.EqualTo ("fish"), "DoSomethingComplexAsync");
			Assert.That (done, Is.True, "Done 2");
		}

		[Test]
		public void SwiftTestClass2 ()
		{
			TestRuntime.AssertXcodeVersion (13, 0);
			using var obj = new SwiftTestClass2 ();
			Assert.That (obj.SayHello2 (), Is.EqualTo ("Hello from Swift 2"), "Hello");
		}

		[Test]
		public void VeryGeneric ()
		{
			Assert.Multiple (() => {
				using var obj = VeryGenericFactory.GetConsumer ();

				using var first = obj.First;
				Assert.That (first, Is.Not.Null, "first");
				Assert.That ((int) first.Count, Is.EqualTo (1), "first Count");
				var firstObject = first.GetElement ((NSString) "whatever");
				Assert.That (firstObject, Is.Not.Null, "first element 1");
				Assert.That ((int) firstObject.Number, Is.EqualTo (42), "first element 1 - number");
				Assert.That (firstObject.When.SecondsSince1970, Is.EqualTo (-62135769600d), "first element 1 - when");

				using var second = obj.Second;
				Assert.That (second, Is.Not.Null, "second");
				Assert.That ((int) second.Count, Is.EqualTo (1), "second Count");
				var secondObject = second.GetElement ((NSString) "whatever");
				Assert.That (secondObject, Is.Not.Null, "second element 1");
				Assert.That (secondObject.Animal, Is.EqualTo ("Sand cat"), "second element 1 - animal");
				Assert.That (secondObject.When.SecondsSince1970, Is.EqualTo (64092211200d), "second element 1 - when");
			});
		}
	}
}
