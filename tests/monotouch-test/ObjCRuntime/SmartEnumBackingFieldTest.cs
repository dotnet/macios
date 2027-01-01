// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

using Bindings.Test;

namespace MonoTouchFixtures.ObjCRuntime;

[TestFixture]
[Preserve (AllMembers = true)]
public class SmartEnumBackingFieldTest {
	[OneTimeSetUp]
	public void InitializeBindings ()
	{
		// Initialize the library handle and extension types without reading the constants under test.
		_ = Globals.GlobalString;
		RuntimeHelpers.RunClassConstructor (typeof (SmartEnumNFloatExtensions).TypeHandle);
		RuntimeHelpers.RunClassConstructor (typeof (SmartEnumStructExtensions).TypeHandle);
		RuntimeHelpers.RunClassConstructor (typeof (SmartEnumStringExtensions).TypeHandle);
	}

	[Test]
	public void NFloatFirstAccess ()
	{
		var values = ReadConcurrently (() => SmartEnumNFloat.Value.GetConstant () ?? throw new AssertionException ("GetConstant returned null."));
		foreach (var value in values) {
			Assert.That (value, Is.EqualTo ((nfloat) (-13.25)), "GetConstant");
			Assert.That (SmartEnumNFloatExtensions.GetValue (value), Is.EqualTo (SmartEnumNFloat.Value), "GetValue");
		}
	}

	[Test]
	public void StructFirstAccess ()
	{
		var values = ReadConcurrently (() => SmartEnumStruct.Value.GetConstant () ?? throw new AssertionException ("GetConstant returned null."));
		foreach (var value in values) {
			Assert.That (value, Is.EqualTo (new SmartEnumPair (1234567890123, -9876543210123)), "GetConstant");
			Assert.That (SmartEnumStructExtensions.GetValue (value), Is.EqualTo (SmartEnumStruct.Value), "GetValue");
		}
	}

	[Test]
	public void StringFirstAccess ()
	{
		var values = ReadConcurrently (() => SmartEnumString.Value.GetConstant () ?? throw new AssertionException ("GetConstant returned null."));
		foreach (var value in values) {
			Assert.That (value.ToString (), Is.EqualTo ("smart enum string"), "GetConstant");
			Assert.That (SmartEnumStringExtensions.GetValue (value), Is.EqualTo (SmartEnumString.Value), "GetValue");
		}
	}

	static T [] ReadConcurrently<T> (Func<T> read)
	{
		var readers = new Task<T> [4];
		using var start = new Barrier (readers.Length);
		for (var i = 0; i < readers.Length; i++) {
			readers [i] = Task.Factory.StartNew (() => {
				using var pool = new NSAutoreleasePool ();
				if (!start.SignalAndWait (TimeSpan.FromSeconds (30)))
					throw new TimeoutException ("The smart enum readers did not reach the start barrier.");
				return read ();
			}, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
		}
		return Task.WhenAll (readers).GetAwaiter ().GetResult ();
	}
}
