#if IOS

#nullable enable

namespace CoreBluetooth {
	public partial class CBManager {

		/// <summary>Gets the app's authorization to use Bluetooth.</summary>
		/// <value>The app's authorization to use Bluetooth.</value>
		[SupportedOSPlatform ("ios")]
		[UnsupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("maccatalyst")]
		[UnsupportedOSPlatform ("tvos")]
		public static CBManagerAuthorization Authorization {
			get {
				return _SAuthorization;
			}
		}
	}
}
#endif
