using CoreGraphics;
using UIKit;

namespace CoreLocationUI {

	/// <summary>Enumerates the icons that a <see cref="CLLocationButton" /> can show.</summary>
	[NoTV, NoMac, iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum CLLocationButtonIcon : long {
		/// <summary>The button shows no icon.</summary>
		None = 0,
		/// <summary>The button shows a filled location arrow.</summary>
		ArrowFilled,
		/// <summary>The button shows an outlined location arrow.</summary>
		ArrowOutline,
	}

	/// <summary>Enumerates the titles that a <see cref="CLLocationButton" /> can show.</summary>
	[NoTV, NoMac, iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum CLLocationButtonLabel : long {
		/// <summary>The button shows no title.</summary>
		None = 0,
		/// <summary>The button shows the title "Current Location".</summary>
		CurrentLocation,
		/// <summary>The button shows the title "Send Current Location".</summary>
		SendCurrentLocation,
		/// <summary>The button shows the title "Send My Current Location".</summary>
		SendMyCurrentLocation,
		/// <summary>The button shows the title "Share Current Location".</summary>
		ShareCurrentLocation,
		/// <summary>The button shows the title "Share My Current Location".</summary>
		ShareMyCurrentLocation,
	}

	[NoTV, NoMac, iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (UIControl))]
	interface CLLocationButton : NSSecureCoding {

		[Export ("initWithFrame:")]
		[DesignatedInitializer]
		NativeHandle Constructor (CGRect frame);

		[Export ("icon", ArgumentSemantic.Assign)]
		CLLocationButtonIcon Icon { get; set; }

		[Export ("label", ArgumentSemantic.Assign)]
		CLLocationButtonLabel Label { get; set; }

		[Export ("fontSize")]
		nfloat FontSize { get; set; }

		[Export ("cornerRadius")]
		nfloat CornerRadius { get; set; }
	}
}
