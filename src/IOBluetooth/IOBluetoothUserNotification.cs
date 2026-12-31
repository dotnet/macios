// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System;
using System.Collections.Generic;

using Foundation;
using ObjCRuntime;

namespace IOBluetooth {

	public partial class IOBluetoothUserNotification {
		/// <summary>Unregisters the notification, so that it won't be delivered anymore.</summary>
		public void Unregister ()
		{
			_Unregister ();
			IOBluetoothNotificationCallback.Remove (this);
		}
	}

	// Receives the notification callbacks that the native code sends to a target / selector pair, and forwards them to a managed callback.
	[Register ("__XamarinIOBluetoothNotificationCallback")]
	sealed class IOBluetoothNotificationCallback : NSObject {
		public static readonly Selector Selector = new Selector ("xamarinNotification:object:");

		// The native code doesn't necessarily keep the target alive, so keep it alive until the notification is unregistered.
		static readonly Dictionary<IntPtr, IOBluetoothNotificationCallback> callbacks = new ();

		readonly Action<IOBluetoothUserNotification, NSObject> callback;

		IOBluetoothNotificationCallback (Action<IOBluetoothUserNotification, NSObject> callback)
		{
			IsDirectBinding = false;
			this.callback = callback;
		}

		// 'register' must pass the target and the selector to the native registration method.
		public static IOBluetoothUserNotification? Register (Action<IOBluetoothUserNotification, NSObject> callback, Func<IOBluetoothNotificationCallback, IOBluetoothUserNotification?> register)
		{
			var target = new IOBluetoothNotificationCallback (callback);
			var notification = register (target);
			if (notification is null)
				return null;
			var handle = notification.GetHandle ();
			lock (callbacks)
				callbacks [handle] = target;
			GC.KeepAlive (notification);
			return notification;
		}

		public static void Remove (IOBluetoothUserNotification notification)
		{
			var handle = notification.GetHandle ();
			lock (callbacks)
				callbacks.Remove (handle);
			GC.KeepAlive (notification);
		}

		[Export ("xamarinNotification:object:")]
		[Preserve (Conditional = true)]
		void Invoke (IOBluetoothUserNotification notification, NSObject obj) => callback (notification, obj);
	}
}
