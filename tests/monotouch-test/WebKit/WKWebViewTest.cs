// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#if HAS_WEBKIT

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

using CoreGraphics;
using WebKit;

namespace MonoTouchFixtures.WebKit {
	[TestFixture]
	[Preserve (AllMembers = true)]
	public class WKWebViewTest {
		const string switchName = "WebKit.WKWebView.EnableMemoryPressure";
		const int expectedPressure = 32 * 1024 * 1024;
		bool previousSwitch;

		[UnsafeAccessor (UnsafeAccessorKind.Field, Name = "memoryPressure")]
		static extern ref int GetMemoryPressure (WKWebView view);

		[DllImport (Constants.ObjectiveCLibrary, EntryPoint = "objc_msgSend")]
		static extern IntPtr SendIntPtr (IntPtr receiver, IntPtr selector);

		[DllImport (Constants.ObjectiveCLibrary, EntryPoint = "objc_msgSend")]
		static extern IntPtr InitializeWebView (IntPtr receiver, IntPtr selector, CGRect frame, IntPtr configuration);

		[DllImport (Constants.ObjectiveCLibrary, EntryPoint = "objc_msgSend")]
		static extern IntPtr ReinitializeWebView (IntPtr receiver, IntPtr selector, IntPtr configuration);

		[DllImport (Constants.ObjectiveCLibrary, EntryPoint = "objc_msgSend")]
		static extern void SendVoid (IntPtr receiver, IntPtr selector);

		[SetUp]
		public void SetUp ()
		{
			previousSwitch = !AppContext.TryGetSwitch (switchName, out var enabled) || enabled;
		}

		[TearDown]
		public void TearDown ()
		{
			AppContext.SetSwitch (switchName, previousSwitch);
		}

		[TestCase (true)]
		[TestCase (false)]
		public void ManagedConstruction (bool enabled)
		{
			AppContext.SetSwitch (switchName, enabled);
			using var configuration = new WKWebViewConfiguration ();
			using var view = new WKWebView (CGRect.Empty, configuration);
			Assert.That (GetMemoryPressure (view), Is.EqualTo (enabled ? expectedPressure : 0), "Initial pressure");

			AppContext.SetSwitch (switchName, !enabled);
			view.Dispose ();
			Assert.That (GetMemoryPressure (view), Is.Zero, "Disposal after switch change");
			view.Dispose ();
			Assert.That (GetMemoryPressure (view), Is.Zero, "Repeated disposal");
		}

		[TestCase (true)]
		[TestCase (false)]
		public void NativeConstruction (bool enabled)
		{
			AppContext.SetSwitch (switchName, enabled);
			using var configuration = new WKWebViewConfiguration ();
			var allocated = SendIntPtr (Class.GetHandle ("WKWebView"), Selector.GetHandle ("alloc"));
			var handle = InitializeWebView (allocated, Selector.GetHandle ("initWithFrame:configuration:"), CGRect.Empty, configuration.Handle);
			Assert.That (handle, Is.Not.EqualTo (IntPtr.Zero), "Native initialization");
			try {
				using var view = Runtime.GetNSObject<WKWebView> (handle);
				Assert.That (GetMemoryPressure (view), Is.EqualTo (enabled ? expectedPressure : 0), "Native-created peer");
				Assert.That (Runtime.GetNSObject<WKWebView> (handle), Is.SameAs (view), "Reusing peer");
				Assert.That (GetMemoryPressure (view), Is.EqualTo (enabled ? expectedPressure : 0), "No duplicate pressure");
			} finally {
				SendVoid (handle, Selector.GetHandle ("release"));
			}
		}

		[TestCase (true)]
		[TestCase (false)]
		public void ConstructorReentry (bool enabled)
		{
			AppContext.SetSwitch (switchName, enabled);
			using var configuration = new WKWebViewConfiguration ();
			using var view = new TestWebView (configuration, enabled);
			Assert.That (view.ConstructorReentered, Is.True, "Exported constructor reused peer");
			Assert.That (Runtime.GetNSObject<WKWebView> (view.Handle), Is.SameAs (view), "Registered peer");
			Assert.That (GetMemoryPressure (view), Is.EqualTo (enabled ? expectedPressure : 0), "Original accounting and switch decision");
		}

		[Test]
		public void DeferredRelease ()
		{
			AppContext.SetSwitch (switchName, true);
			using var configuration = new WKWebViewConfiguration ();
			using var view = new TestWebView (configuration);
			Assert.That (GetMemoryPressure (view), Is.EqualTo (expectedPressure), "Before finalizer path");
			view.QueueRelease ();
			Assert.That (GetMemoryPressure (view), Is.Zero, "Pressure removed before deferred native release");
			view.Dispose ();
			Assert.That (GetMemoryPressure (view), Is.Zero, "No duplicate removal");
		}

		[MethodImpl (MethodImplOptions.NoInlining)]
		static void CreateCollectibleView (Action<int> onFinalized)
		{
			using var pool = new NSAutoreleasePool ();
			using var configuration = new WKWebViewConfiguration ();
			var view = new TestWebView (configuration) { OnFinalized = onFinalized };
			Assert.That (GetMemoryPressure (view), Is.EqualTo (expectedPressure), "Before collection");
		}

		[Test]
		public void Finalization ()
		{
			AppContext.SetSwitch (switchName, true);
			var pressure = -1;
			CreateCollectibleView (value => Volatile.Write (ref pressure, value));
			Assert.That (TestRuntime.RunAsync (TimeSpan.FromSeconds (10), () => {
				GC.Collect ();
				GC.WaitForPendingFinalizers ();
				return Volatile.Read (ref pressure) != -1;
			}), Is.True, "Finalization ran");
			Assert.That (pressure, Is.Zero, "Pressure after base.Dispose (false)");
		}

		[Register ("MemoryPressureTestWebView")]
		[Preserve (AllMembers = true)]
		class TestWebView : WKWebView {
			public bool ConstructorReentered;
			public Action<int> OnFinalized;

			[Export ("initForMemoryPressureTest:")]
			public TestWebView (WKWebViewConfiguration configuration) : base (CGRect.Empty, configuration)
			{
				ConstructorReentered = true;
			}

			public TestWebView (WKWebViewConfiguration configuration, bool enabled) : base (NSObjectFlag.Empty)
			{
				AppContext.SetSwitch (switchName, !enabled);
				InitializeHandle (ReinitializeWebView (Handle, Selector.GetHandle ("initForMemoryPressureTest:"), configuration.Handle));
				GC.KeepAlive (configuration);
			}

			public TestWebView (NativeHandle handle) : base (handle)
			{
			}

			protected override void Dispose (bool disposing)
			{
				base.Dispose (disposing);
				if (!disposing)
					OnFinalized?.Invoke (GetMemoryPressure (this));
			}

			public void QueueRelease ()
			{
				Dispose (false);
			}
		}
	}
}

#endif
