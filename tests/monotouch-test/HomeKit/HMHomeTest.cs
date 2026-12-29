// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

#if HAS_HOMEKIT
using HomeKit;

namespace MonoTouchFixtures.HomeKit {
	[TestFixture]
	[Preserve (AllMembers = true)]
	public class HMHomeTest {
		class TestHome : HMHome {
			public TestHome () : base (IntPtr.Zero)
			{
			}

			public NSString []? RequestedServiceTypes { get; private set; }

			public override HMService []? GetServices (NSString [] serviceTypes)
			{
				RequestedServiceTypes = serviceTypes;
				return null;
			}
		}

		[Test]
		public void GetServicesWithThermostatOnly ()
		{
			using var home = new TestHome ();
			var thermostat = HMServiceType.Thermostat.GetConstant ();
			Assert.That (thermostat, Is.Not.Null, "Thermostat identifier");

			home.GetServices (HMServiceType.Thermostat);

			Assert.That (home.RequestedServiceTypes, Is.EqualTo (new [] { thermostat }));
		}

		[Test]
		public void GetServicesWithMultipleTypes ()
		{
			using var home = new TestHome ();
			var thermostat = HMServiceType.Thermostat.GetConstant ();
			var lightBulb = HMServiceType.LightBulb.GetConstant ();
			Assert.That (thermostat, Is.Not.Null, "Thermostat identifier");
			Assert.That (lightBulb, Is.Not.Null, "Light bulb identifier");

			home.GetServices (HMServiceType.Thermostat, HMServiceType.None, HMServiceType.LightBulb);

			Assert.That (home.RequestedServiceTypes, Is.EqualTo (new [] { thermostat, lightBulb }));
		}
	}
}
#endif // HAS_HOMEKIT
