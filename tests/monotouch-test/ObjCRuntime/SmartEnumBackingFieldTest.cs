// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

using Bindings.Test;

namespace MonoTouchFixtures.ObjCRuntime;

[TestFixture]
[Preserve (AllMembers = true)]
public class SmartEnumBackingFieldTest {
	[Test]
	public async Task NFloatFirstAccess ()
	{
		var values = await ReadConcurrently (() => SmartEnumNFloat.Value.GetConstant () ?? throw new AssertionException ("GetConstant returned null."));
		foreach (var value in values) {
			Assert.That (value, Is.EqualTo ((nfloat) (-13.25)), "GetConstant");
			Assert.That (SmartEnumNFloatExtensions.GetValue (value), Is.EqualTo (SmartEnumNFloat.Value), "GetValue");
		}
	}

	[Test]
	public async Task StructFirstAccess ()
	{
		var values = await ReadConcurrently (() => SmartEnumStruct.Value.GetConstant () ?? throw new AssertionException ("GetConstant returned null."));
		foreach (var value in values) {
			Assert.That (value, Is.EqualTo (new SmartEnumPair (1234567890123, -9876543210123)), "GetConstant");
			Assert.That (SmartEnumStructExtensions.GetValue (value), Is.EqualTo (SmartEnumStruct.Value), "GetValue");
		}
	}

	[Test]
	public async Task StringFirstAccess ()
	{
		var values = await ReadConcurrently (() => SmartEnumString.Value.GetConstant () ?? throw new AssertionException ("GetConstant returned null."));
		foreach (var value in values) {
			Assert.That (value.ToString (), Is.EqualTo ("smart enum string"), "GetConstant");
			Assert.That (SmartEnumStringExtensions.GetValue (value), Is.EqualTo (SmartEnumString.Value), "GetValue");
		}
	}

	static async Task<T []> ReadConcurrently<T> (Func<T> read)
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
		return await Task.WhenAll (readers);
	}
}
