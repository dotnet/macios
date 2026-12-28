#nullable enable

using System.Collections.Generic;
using Foundation;

namespace HomeKit {

	public partial class HMHome {
		/// <summary>Returns services in the home that match the specified type.</summary>
		/// <param name="serviceTypes">The service type to match. When <see cref="HMServiceType" /> uses distinct flags, you can combine them.</param>
		/// <returns>An array of services matching the specified types, or <see langword="null" /> if none are found.</returns>
		/// <remarks>Use <see cref="GetServices(HMServiceType[])" /> to pass multiple types as separate values.</remarks>
		public HMService []? GetServices (HMServiceType serviceTypes)
		{
#if XAMCORE_5_0
			return GetServices (serviceTypes.ToArray ());
#else
			var serviceType = serviceTypes.GetConstant ();
			return GetServices (serviceType is null ? [] : [serviceType]);
#endif
		}

		/// <summary>Returns services in the home that match any of the specified types.</summary>
		/// <param name="serviceTypes">The service types to match. Pass each type separately, or combine types in an element when <see cref="HMServiceType" /> uses distinct flags.</param>
		/// <returns>An array of services matching the specified types, or <see langword="null" /> if none are found.</returns>
		/// <exception cref="ArgumentNullException"><paramref name="serviceTypes" /> is <see langword="null" />.</exception>
		public HMService []? GetServices (params HMServiceType [] serviceTypes)
		{
			ArgumentNullException.ThrowIfNull (serviceTypes);

			var identifiers = new List<NSString> (serviceTypes.Length);
			foreach (var serviceType in serviceTypes) {
#if XAMCORE_5_0
				identifiers.AddRange (serviceType.ToArray ());
#else
				var identifier = serviceType.GetConstant ();
				if (identifier is not null)
					identifiers.Add (identifier);
#endif
			}
			return GetServices (identifiers.ToArray ());
		}
	}
}
