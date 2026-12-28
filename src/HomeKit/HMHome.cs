#nullable enable

using System.Collections.Generic;
using System.Threading.Tasks;

namespace HomeKit {

	public partial class HMHome {
		/// <summary>Returns services that accessories in the home provide that are of type <paramref name="serviceTypes" />.</summary>
		/// <param name="serviceTypes">The service types to filter by.</param>
		/// <returns>An array of services matching the specified types, or <see langword="null" /> if none are found.</returns>
#if !XAMCORE_5_0
		/// <remarks>Pass a single <see cref="HMServiceType" /> value. To query multiple service types, use <see cref="GetServices(Foundation.NSString[])" />.</remarks>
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
	}
}
