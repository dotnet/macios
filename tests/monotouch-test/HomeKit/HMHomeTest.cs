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
	}
}
#endif // HAS_HOMEKIT
