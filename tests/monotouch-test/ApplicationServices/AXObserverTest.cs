// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

#if __MACOS__
using System.Runtime.CompilerServices;
using ApplicationServices;

namespace MonoTouchFixtures.ApplicationServices {
	[TestFixture]
	[Preserve (AllMembers = true)]
	public class AXObserverTest {
		[UnsafeAccessor (UnsafeAccessorKind.StaticMethod, Name = "GetNotificationCallback")]
		static extern unsafe delegate* unmanaged<IntPtr, IntPtr, IntPtr, IntPtr, void> GetNotificationCallback (AXObserver? observer);

		[UnsafeAccessor (UnsafeAccessorKind.StaticMethod, Name = "GetNotificationWithInfoCallback")]
		static extern unsafe delegate* unmanaged<IntPtr, IntPtr, IntPtr, IntPtr, IntPtr, void> GetNotificationWithInfoCallback (AXObserver? observer);

		[TestCase (false)]
		[TestCase (true)]
		public unsafe void CallbackTrampoline (bool withInfo)
		{
			using var element = AXUIElement.CreateApplication (Environment.ProcessId);
			using var notification = new CFString ("AXValueChanged");
			using var key = new NSString ("CallbackTest");
			using var value = new NSString ("Notification information");
			using var info = NSDictionary.FromObjectAndKey (value, key);
			var refcon = (IntPtr) 0x1234;
			var elementRetainCount = TestRuntime.CFGetRetainCount (element.Handle);
			var infoRetainCount = TestRuntime.CFGetRetainCount (info.Handle);
			var callbackCount = 0;
			AXObserver? receivedObserver = null;
			AXUIElement? receivedElement = null;
			NSDictionary? receivedInfo = null;
			string? receivedNotification = null;
			string? receivedValue = null;
			IntPtr receivedRefcon = IntPtr.Zero;
			NativeHandle receivedElementHandle = NativeHandle.Zero;
			NativeHandle receivedInfoHandle = NativeHandle.Zero;
			nint callbackElementRetainCount = 0;
			nint callbackInfoRetainCount = 0;

			void Receive (AXObserver observer, AXUIElement source, string name, IntPtr context)
			{
				callbackCount++;
				receivedObserver = observer;
				receivedElement = source;
				receivedElementHandle = source.Handle;
				receivedNotification = name;
				receivedRefcon = context;
				callbackElementRetainCount = TestRuntime.CFGetRetainCount (source.Handle);
			}

			AXObserver? observer;
			var error = withInfo
				? AXObserver.CreateWithInfoCallback (Environment.ProcessId, (o, e, n, i, r) => {
					Receive (o, e, n, r);
					receivedInfo = i;
					receivedInfoHandle = i.Handle;
					receivedValue = i [key]?.ToString ();
					callbackInfoRetainCount = TestRuntime.CFGetRetainCount (i.Handle);
				}, out observer)
				: AXObserver.Create (Environment.ProcessId, Receive, out observer);
			using (observer) {
				Assert.That (error, Is.EqualTo (AXError.Success), "Create result");
				Assert.That (observer, Is.Not.Null, "Observer");
				if (observer is null)
					return;
				var handle = observer.Handle;

				// Invoke the same unmanaged entry point registered with AXObserverCreate,
				// without depending on TCC permission or a notification from another process.
				void Deliver ()
				{
					if (withInfo)
						GetNotificationWithInfoCallback (null) (handle, element.Handle, notification.Handle, info.Handle, refcon);
					else
						GetNotificationCallback (null) (handle, element.Handle, notification.Handle, refcon);
				}

				Deliver ();
				Assert.That (callbackCount, Is.EqualTo (1), "Callback count");
				Assert.That (receivedObserver, Is.SameAs (observer), "Observer identity");
				Assert.That (receivedElementHandle, Is.EqualTo (element.Handle), "Element handle");
				Assert.That (receivedNotification, Is.EqualTo ("AXValueChanged"), "Notification");
				Assert.That (receivedRefcon, Is.EqualTo (refcon), "Refcon");
				Assert.That (callbackElementRetainCount, Is.EqualTo (elementRetainCount + 1), "Element retained during callback");
				Assert.That (receivedElement, Is.Not.Null, "Borrowed element");
				if (receivedElement is not null) {
					Assert.That (receivedElement.Handle, Is.EqualTo (NativeHandle.Zero), "Borrowed element disposed");
					Assert.Throws<ObjectDisposedException> (() => receivedElement.GetPid (out var pid), "Borrowed element access");
				}
				Assert.That (TestRuntime.CFGetRetainCount (element.Handle), Is.EqualTo (elementRetainCount), "Element retain balanced");
				Assert.That (element.GetPid (out var pid), Is.EqualTo (AXError.Success), "Original element valid");
				Assert.That (pid, Is.EqualTo (Environment.ProcessId), "Original element PID");
				if (withInfo) {
					Assert.That (receivedInfoHandle, Is.EqualTo (info.Handle), "Info handle");
					Assert.That (receivedValue, Is.EqualTo ("Notification information"), "Info contents");
					Assert.That (callbackInfoRetainCount, Is.EqualTo (infoRetainCount + 1), "Info retained during callback");
					Assert.That (receivedInfo, Is.Not.Null, "Borrowed info");
					if (receivedInfo is not null)
						Assert.That (receivedInfo.Handle, Is.EqualTo (NativeHandle.Zero), "Borrowed info disposed");
				}
				Assert.That (TestRuntime.CFGetRetainCount (info.Handle), Is.EqualTo (infoRetainCount), "Info retain balanced");
				Assert.That (info [key]?.ToString (), Is.EqualTo ("Notification information"), "Original info valid");

				observer.Dispose ();
				Deliver ();
				Assert.That (callbackCount, Is.EqualTo (1), "Disposed observer not called");
				GC.KeepAlive (notification);
			}
		}

		[TestCase (false)]
		[TestCase (true)]
		public void Create (bool withInfo)
		{
			AXObserver? observer;
			var error = withInfo
				? AXObserver.CreateWithInfoCallback (Environment.ProcessId, (o, e, n, i, r) => Assert.Fail ("Unexpected notification"), out observer)
				: AXObserver.Create (Environment.ProcessId, (o, e, n, r) => Assert.Fail ("Unexpected notification"), out observer);
			using (observer) {
				Assert.That (error, Is.EqualTo (AXError.Success), "Create result");
				Assert.That (observer, Is.Not.Null, "Observer");
				Assert.That ((nuint) CFType.GetTypeID (observer.Handle), Is.EqualTo (AXObserver.GetTypeID ()), "Type ID");
				using var source = observer.GetRunLoopSource ();
				Assert.That (source.Handle, Is.Not.EqualTo (NativeHandle.Zero), "Source");
				CFRunLoop.Current.AddSource (source, CFRunLoop.ModeDefault);
				CFRunLoop.Current.RemoveSource (source, CFRunLoop.ModeDefault);
			}
		}

		[Test]
		public void InvalidArguments ()
		{
			Assert.Throws<ArgumentNullException> (() => AXObserver.Create (Environment.ProcessId, null, out var observer), "Null callback");
			Assert.Throws<ArgumentNullException> (() => AXObserver.CreateWithInfoCallback (Environment.ProcessId, null, out var observer), "Null info callback");
			Assert.That (AXObserver.Create (Environment.ProcessId, (o, e, n, r) => { }, out var result), Is.EqualTo (AXError.Success), "Create");
			using var observer = result;
			using var element = AXUIElement.CreateSystemWide ();
			Assert.Throws<ArgumentNullException> (() => observer.AddNotification (null, "AXValueChanged"), "Null element");
			Assert.Throws<ArgumentNullException> (() => observer.AddNotification (element, null), "Null notification");
			Assert.Throws<ArgumentNullException> (() => observer.RemoveNotification (null, "AXValueChanged"), "Remove null element");
			Assert.Throws<ArgumentNullException> (() => observer.RemoveNotification (element, null), "Remove null notification");
		}

		[Test]
		public void SystemWideNotificationsAreRejected ()
		{
			Assert.That (AXObserver.Create (Environment.ProcessId, (o, e, n, r) => { }, out var result), Is.EqualTo (AXError.Success), "Create");
			using var observer = result;
			using var element = AXUIElement.CreateSystemWide ();
			Assert.That (observer.AddNotification (element, "AXValueChanged"), Is.AnyOf (AXError.NotificationUnsupported, AXError.InvalidUIElement), "Add");
			Assert.That (observer.RemoveNotification (element, "AXValueChanged"), Is.AnyOf (AXError.NotificationUnsupported, AXError.InvalidUIElement), "Remove");
		}

		[Test]
		public void Disposed ()
		{
			Assert.That (AXObserver.Create (Environment.ProcessId, (o, e, n, r) => { }, out var observer), Is.EqualTo (AXError.Success), "Create");
			observer.Dispose ();
			observer.Dispose ();
			Assert.Throws<ObjectDisposedException> (() => observer.GetRunLoopSource (), "Source");
			using var element = AXUIElement.CreateSystemWide ();
			Assert.Throws<ObjectDisposedException> (() => observer.AddNotification (element, "AXValueChanged"), "Add");
			Assert.Throws<ObjectDisposedException> (() => observer.RemoveNotification (element, "AXValueChanged"), "Remove");
		}

		[MethodImpl (MethodImplOptions.NoInlining)]
		static WeakReference CreateUnrootedObserver ()
		{
			Assert.That (AXObserver.Create (Environment.ProcessId, (o, e, n, r) => { }, out var observer), Is.EqualTo (AXError.Success), "Create");
			return new WeakReference (observer);
		}

		[Test]
		public void DoesNotRootObserver ()
		{
			var reference = CreateUnrootedObserver ();
			GC.Collect ();
			GC.WaitForPendingFinalizers ();
			GC.Collect ();
			Assert.That (reference.IsAlive, Is.False, "Observer is collectible");
		}
	}
}
#endif
