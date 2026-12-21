using System;
using Foundation;
using ObjCRuntime;

namespace ProtocolExtensionsAvailability {
	[Deprecated (PlatformName.iOS, 18, 0)]
	[Deprecated (PlatformName.MacCatalyst, 18, 0)]
	[Deprecated (PlatformName.MacOSX, 15, 0)]
	[Deprecated (PlatformName.TvOS, 18, 0)]
	[Protocol]
	interface DeprecatedProtocol {
		[Export ("optionalMethod")]
		void OptionalMethod ();
	}

	[TV (17, 0)]
	[Protocol]
	interface IntroducedProtocol {
		[Export ("optionalMethod")]
		void OptionalMethod ();
	}

	[Protocol]
	interface PlainProtocol {
		[Export ("optionalMethod")]
		void OptionalMethod ();
	}
}
