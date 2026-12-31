// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Threading;

using Foundation;
using ObjCRuntime;

#if TEST_EVENT_DELEGATE_OPT_OUT || TEST_EVENT_DELEGATE_SWITCH
#if __MACOS__
using Application = AppKit.NSApplication;
#else
using Application = UIKit.UIApplication;
#endif
#endif

namespace EnsureUIThreadApp {
	class GenericObject<T> : NSObject where T : NSObject {
		protected GenericObject (NativeHandle handle)
			: base (handle)
		{
		}
	}

	public class Program {
		static int Main (string [] args)
		{
#if TEST_EVENT_DELEGATE_SWITCH
			if (Application.CheckForEventAndDelegateMismatches)
				throw new InvalidOperationException ("Mismatch checks were not disabled by the runtime configuration.");
			Console.WriteLine (Environment.GetEnvironmentVariable ("MAGIC_WORD"));
			return 0;
#elif TEST_EVENT_DELEGATE_OPT_OUT
			if (!Application.CheckForEventAndDelegateMismatches)
				throw new InvalidOperationException ("Mismatch checks were not enabled during runtime startup.");
			if (!Application.CheckForIllegalCrossThreadCalls)
				throw new InvalidOperationException ("Cross-thread checks were not enabled during runtime startup.");
			if (SynchronizationContext.Current is null)
				throw new InvalidOperationException ("The runtime did not install a synchronization context.");
			Application.CheckForEventAndDelegateMismatches = false;
			Application.CheckForIllegalCrossThreadCalls = false;
			SynchronizationContext.SetSynchronizationContext (OptOutDelegate.Context);
#if __MACOS__
			using var appDelegate = new OptOutDelegate ();
			Application.SharedApplication.Delegate = appDelegate;
			Application.Main (args);
#else
			Application.Main (args, null, typeof (OptOutDelegate));
#endif
			throw new InvalidOperationException ("The application exited without checking the runtime opt-out.");
#else
			// Reference [NS|UI]Application.EnsureUIThread so the linker keeps the method (this makes it
			// possible to inspect the method body in the linked platform assembly). The call is guarded
			// so that it never actually executes (which could otherwise throw when not on the UI thread) -
			// the linker only needs to see the call instruction to keep the method reachable.
			if (args.Length > 1_000_000) {
				// Event registration and delegate assignment keep both generated mismatch-check paths reachable,
				// so EnsureUIThreadChecksTest can verify they are retained or stubbed by the feature switch.
#if __MACOS__
				AppKit.NSApplication.EnsureUIThread ();
				using var field = new AppKit.NSComboBox ();
				field.SelectionChanged += (sender, e) => { };
				field.Delegate = new AppKit.NSComboBoxDelegate ();
#else
				UIKit.UIApplication.EnsureUIThread ();
				using var field = new UIKit.UIScrollView ();
				field.Scrolled += (sender, e) => { };
				field.Delegate = new UIKit.UIScrollViewDelegate ();
#endif
				Runtime.GetNSObjectChecked<GenericObject<NSString>> (IntPtr.Zero);
				Runtime.GetINativeObject<GenericObject<NSString>> (IntPtr.Zero, false);
			}

			Console.WriteLine (Environment.GetEnvironmentVariable ("MAGIC_WORD"));

			return args.Length;
#endif
		}
	}

#if TEST_EVENT_DELEGATE_OPT_OUT
	[Register ("OptOutDelegate")]
#if __MACOS__
	class OptOutDelegate : AppKit.NSApplicationDelegate {
#else
	class OptOutDelegate : UIKit.UIApplicationDelegate {
#endif
		internal static readonly SynchronizationContext Context = new ();

#if __MACOS__
		public override void DidFinishLaunching (NSNotification notification)
#else
		public override bool FinishedLaunching (UIKit.UIApplication application, NSDictionary? launchOptions)
#endif
		{
			if (Application.CheckForEventAndDelegateMismatches)
				throw new InvalidOperationException ("Application.Main re-enabled mismatch checks after a runtime opt-out.");
			if (Application.CheckForIllegalCrossThreadCalls)
				throw new InvalidOperationException ("Application.Main re-enabled cross-thread checks after a runtime opt-out.");
			if (SynchronizationContext.Current != Context)
				throw new InvalidOperationException ("Application.Main replaced the app's synchronization context.");
			Console.WriteLine (Environment.GetEnvironmentVariable ("MAGIC_WORD"));
			Environment.Exit (0);
#if !__MACOS__
			return true;
#endif
		}
	}
#endif
}
