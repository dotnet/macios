// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

#if HAS_SENSORKIT

using SensorKit;

namespace MonoTouchFixtures.SensorKit {
	[TestFixture]
	[Preserve (AllMembers = true)]
	public class SensorReaderTest {
		[SetUp]
		public void SetUp ()
		{
			TestRuntime.AssertXcodeVersion (12, 0);
		}

		[TestCase (null)]
		public void NullSensors (SRSensor [] sensors)
		{
			Assert.Throws<ArgumentNullException> (() => SRSensorReader.RequestAuthorization (sensors, _ => { }), "Callback");
			Assert.Throws<ArgumentNullException> (() => SRSensorReader.RequestAuthorizationAsync (sensors), "Async");
		}

		[TestCase (null)]
		public void NullCompletion (Action<NSError?> completion)
		{
			Assert.Throws<ArgumentNullException> (() => SRSensorReader.RequestAuthorization (new SRSensor [] { SRSensor.MessagesUsageReport }, completion), "Completion");
		}

		[TestCase (SRSensor.Invalid)]
		[TestCase ((SRSensor) int.MaxValue)]
		public void InvalidSensor (SRSensor sensor)
		{
			var callbackException = Assert.Throws<ArgumentOutOfRangeException> (() => SRSensorReader.RequestAuthorization ([sensor], _ => { }), "Callback");
			Assert.That (callbackException?.ActualValue, Is.EqualTo (sensor), "Callback rejected sensor");
			Assert.That (callbackException?.ParamName, Is.EqualTo ("sensors"), "Callback parameter");
			Assert.That (callbackException?.Message, Does.Contain ("native constant"), "Callback reason");

			var asyncException = Assert.Throws<ArgumentOutOfRangeException> (() => SRSensorReader.RequestAuthorizationAsync (sensor), "Async");
			Assert.That (asyncException?.ActualValue, Is.EqualTo (sensor), "Async rejected sensor");
			Assert.That (asyncException?.ParamName, Is.EqualTo ("sensors"), "Async parameter");
			Assert.That (asyncException?.Message, Does.Contain ("native constant"), "Async reason");
		}
	}
}

#endif // HAS_SENSORKIT
