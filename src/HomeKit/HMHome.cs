#nullable enable

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Foundation;

namespace HomeKit {

	public partial class HMHome {
#if XAMCORE_5_0
		/// <summary>Returns services in the home that match any of the specified types.</summary>
		/// <param name="serviceTypes">One or more service types combined with bitwise OR.</param>
		/// <returns>The matching services, or <see langword="null" /> if none are found.</returns>
#else
		/// <summary>Returns services in the home that match the specified type.</summary>
		/// <param name="serviceTypes">A single service type. Do not combine values with bitwise OR.</param>
		/// <returns>The matching services, or <see langword="null" /> if none are found.</returns>
		/// <remarks>Use <see cref="GetServices(HMServiceType[])" /> to query multiple types.</remarks>
#endif
		public HMService []? GetServices (HMServiceType serviceTypes)
		{
#if XAMCORE_5_0
			return GetServices (serviceTypes.ToArray ());
#else
			var serviceType = serviceTypes.GetConstant ();
			return GetServices (serviceType is null ? [] : [serviceType]);
#endif
		}

#if XAMCORE_5_0
		/// <summary>Returns services in the home that match any of the specified types.</summary>
		/// <param name="serviceTypes">The service types to match. Each argument can contain multiple types combined with bitwise OR.</param>
		/// <returns>The matching services, or <see langword="null" /> if none are found.</returns>
		/// <exception cref="ArgumentNullException"><paramref name="serviceTypes" /> is <see langword="null" />.</exception>
#else
		/// <summary>Returns services in the home that match any of the specified types.</summary>
		/// <param name="serviceTypes">The service types to match. Pass each type separately; do not combine values with bitwise OR.</param>
		/// <returns>The matching services, or <see langword="null" /> if none are found.</returns>
		/// <exception cref="ArgumentNullException"><paramref name="serviceTypes" /> is <see langword="null" />.</exception>
#endif
		[OverloadResolutionPriority (-1)]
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
