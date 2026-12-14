// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using CoreVideo;
using NUnit.Framework;

namespace MonoTouchFixtures.CoreVideo;

[TestFixture]
[Preserve (AllMembers = true)]
public class CVTimeTest {
	[Test]
	public void ZeroTime ()
	{
		var zero = CVTime.ZeroTime;
		Assert.Multiple (() => {
			Assert.That (zero.TimeValue, Is.EqualTo (0), "TimeValue");
			Assert.That (zero.TimeScale, Is.GreaterThanOrEqualTo (0), "TimeScale");
			Assert.That (zero.TimeFlags, Is.EqualTo ((CVTimeFlags) 0), "TimeFlags");
			Assert.That (zero.Flags, Is.EqualTo (0), "Flags");
		});
	}

	[Test]
	public void IndefiniteTime ()
	{
		var indefinite = CVTime.IndefiniteTime;
		Assert.Multiple (() => {
			Assert.That (indefinite.TimeFlags, Is.EqualTo (CVTimeFlags.IsIndefinite), "TimeFlags");
			Assert.That (indefinite.Flags, Is.EqualTo ((int) CVTimeFlags.IsIndefinite), "Flags");
		});
	}

	[Test]
	public void PropertiesAndEquality ()
	{
		var t1 = new CVTime {
			TimeValue = 1200,
			TimeScale = 600,
			TimeFlags = (CVTimeFlags) 0,
		};
		var t2 = new CVTime {
			TimeValue = 1200,
			TimeScale = 600,
			Flags = 0,
		};
		var t3 = new CVTime {
			TimeValue = 2400,
			TimeScale = 600,
			Flags = (int) CVTimeFlags.IsIndefinite,
		};

		Assert.Multiple (() => {
			Assert.That (t1.Equals ((object) t2), Is.True, "Equals object true");
			Assert.That (t1.Equals ((object) t3), Is.False, "Equals object false");
			Assert.That (t1.Equals (null), Is.False, "Equals null");
			Assert.That (t1.GetHashCode (), Is.EqualTo (t2.GetHashCode ()), "GetHashCode");
			Assert.That (t3.TimeFlags, Is.EqualTo (CVTimeFlags.IsIndefinite), "TimeFlags from Flags");
		});
	}
}
