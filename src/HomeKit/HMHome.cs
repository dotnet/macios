#nullable enable

using System.Collections.Generic;
using System.Threading.Tasks;

namespace HomeKit {

	public partial class HMHome {
		/// <summary>Returns services that accessories in the home provide that are of type <paramref name="serviceTypes" />.</summary>
		/// <param name="serviceTypes">The service type to filter by.</param>
		/// <returns>An array of services matching the specified types, or <see langword="null" /> if none are found.</returns>
		/// <remarks>Use <see cref="GetServices(Foundation.NSString[])" /> to pass multiple service identifiers directly.</remarks>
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
