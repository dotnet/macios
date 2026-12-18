using System;
using Foundation;
using ObjCRuntime;

namespace ProtocolExtensionsAvailability {
	[TV (17, 0)]
	[Deprecated (PlatformName.iOS, 18, 0)]
	[Deprecated (PlatformName.MacCatalyst, 18, 0)]
	[Deprecated (PlatformName.MacOSX, 15, 0)]
	[Deprecated (PlatformName.TvOS, 18, 0)]
	[Protocol]
	[BaseType (typeof (NSObject))]
	interface MyProtocol {
		[Export ("optionalMethod")]
		void OptionalMethod ();
	}
}
