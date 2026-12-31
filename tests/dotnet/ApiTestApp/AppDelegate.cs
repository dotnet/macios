using System;
using System.Runtime.InteropServices;
using System.Net.Http;

using Foundation;

namespace MySimpleApp {
	public class Program {
		static int Main (string [] args)
		{
			GC.KeepAlive (typeof (NSObject)); // prevent linking away the platform assembly

#if USE_UNCAUGHT_OBJECTIVEC_EXCEPTION_EVENT
			ObjCRuntime.UncaughtObjectiveCExceptionHandler handler = (sender, eventArgs) => GC.KeepAlive (eventArgs.Exception);
			ObjCRuntime.Runtime.UncaughtObjectiveCException += handler;
			ObjCRuntime.Runtime.UncaughtObjectiveCException -= handler;
#endif

#if NATIVE_ONLY_CONSTRUCTOR
			NativeOnlyConstructor.Run ();
#endif
#if BIND_INIT_ONLY_PROPERTY
			BindInitOnlyProperty.Run ();
#endif

#if USE_SWIFT_REVIEW
#if __MACOS__
			GC.KeepAlive ((Action<AppKit.NSViewController>) StoreKit.AppStore.RequestReview);
#else
			GC.KeepAlive ((Action<UIKit.UIWindowScene>) StoreKit.AppStore.RequestReview);
#endif
#endif
#if USE_SWIFT_WIDGETKIT
			WidgetKit.WidgetCenter.ReloadTimelines ("com.xamarin.apitestapp.widget");
			WidgetKit.WidgetCenter.ReloadAllTimelines ();
#endif

			Console.WriteLine (Environment.GetEnvironmentVariable ("MAGIC_WORD"));
#if HttpClientHandlerFeatureTrimmedAway
			var client = new System.Net.Http.HttpClient ();
			client.GetStringAsync ("https://microsoft.com");
#elif KEEP_LARIGHT
			if (OperatingSystem.IsIOSVersionAtLeast (17))
				GC.KeepAlive (typeof (LocalAuthentication.LARight));
#elif KEEP_LAPERSISTEDRIGHT
			if (OperatingSystem.IsIOSVersionAtLeast (17))
				GC.KeepAlive (typeof (LocalAuthentication.LAPersistedRight));
#elif KEEP_LACONTEXT
			using (var context = new LocalAuthentication.LAContext ())
				Console.WriteLine (context.BiometryType);
#endif
#if USE_DLFCN_SETOBJECT
			if (args.Length > 1000) {
				var foundation = ObjCRuntime.Dlfcn.dlopen ("/System/Library/Frameworks/Foundation.framework/Foundation", 0);
				ObjCRuntime.Dlfcn.SetObject (foundation, "NSLocalizedDescriptionKey", null);
			}
#endif

			return args.Length;
		}
	}
}
