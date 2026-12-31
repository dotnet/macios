// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System;

using Foundation;
using ObjCRuntime;

namespace IOBluetooth {

	public partial class IOBluetoothRfcommChannel {
		/// <summary>Synchronously writes data to the channel.</summary>
		/// <param name="data">The data to write.</param>
		/// <returns>An IOReturn status code (0 for success).</returns>
		public unsafe int WriteSync (byte [] data)
		{
			ArgumentNullException.ThrowIfNull (data);
			if (data.Length > ushort.MaxValue)
				throw new ArgumentOutOfRangeException (nameof (data), "The data is too long.");
			if (data.Length == 0)
				return 0;

			fixed (byte* ptr = data)
				return _WriteSync ((IntPtr) ptr, (ushort) data.Length);
		}

		/// <summary>Asynchronously writes data to the channel.</summary>
		/// <param name="data">The data to write. The data is copied before this method returns.</param>
		/// <param name="refcon">A value that is passed to the delegate when the write is complete.</param>
		/// <returns>An IOReturn status code (0 for success).</returns>
		public unsafe int WriteAsync (byte [] data, IntPtr refcon)
		{
			ArgumentNullException.ThrowIfNull (data);
			if (data.Length > ushort.MaxValue)
				throw new ArgumentOutOfRangeException (nameof (data), "The data is too long.");
			if (data.Length == 0)
				return 0;

			fixed (byte* ptr = data)
				return _WriteAsync ((IntPtr) ptr, (ushort) data.Length, refcon);
		}

		/// <summary>Registers a callback that is called whenever a channel is opened.</summary>
		/// <param name="callback">The callback to call with the notification and the opened channel.</param>
		/// <returns>The notification, which can be used to unregister the callback, or <see langword="null" /> if the callback couldn't be registered.</returns>
		public static IOBluetoothUserNotification? RegisterForChannelOpenNotifications (Action<IOBluetoothUserNotification, IOBluetoothRfcommChannel> callback)
		{
			ArgumentNullException.ThrowIfNull (callback);
			return IOBluetoothNotificationCallback.Register ((notification, obj) => callback (notification, (IOBluetoothRfcommChannel) obj),
				target => RegisterForChannelOpenNotifications (target, IOBluetoothNotificationCallback.Selector));
		}

		/// <summary>Registers a callback that is called whenever a channel with the specified channel ID is opened.</summary>
		/// <param name="callback">The callback to call with the notification and the opened channel.</param>
		/// <param name="channelId">The RFCOMM channel ID of the channels to get notifications for.</param>
		/// <param name="direction">The direction of the channels to get notifications for.</param>
		/// <returns>The notification, which can be used to unregister the callback, or <see langword="null" /> if the callback couldn't be registered.</returns>
		public static IOBluetoothUserNotification? RegisterForChannelOpenNotifications (Action<IOBluetoothUserNotification, IOBluetoothRfcommChannel> callback, byte channelId, IOBluetoothUserNotificationChannelDirection direction)
		{
			ArgumentNullException.ThrowIfNull (callback);
			return IOBluetoothNotificationCallback.Register ((notification, obj) => callback (notification, (IOBluetoothRfcommChannel) obj),
				target => RegisterForChannelOpenNotifications (target, IOBluetoothNotificationCallback.Selector, channelId, direction));
		}

		/// <summary>Registers a callback that is called when this channel is closed.</summary>
		/// <param name="callback">The callback to call with the notification and the closed channel.</param>
		/// <returns>The notification, which can be used to unregister the callback, or <see langword="null" /> if the callback couldn't be registered.</returns>
		public IOBluetoothUserNotification? RegisterForChannelCloseNotification (Action<IOBluetoothUserNotification, IOBluetoothRfcommChannel> callback)
		{
			ArgumentNullException.ThrowIfNull (callback);
			return IOBluetoothNotificationCallback.Register ((notification, obj) => callback (notification, (IOBluetoothRfcommChannel) obj),
				target => RegisterForChannelCloseNotification (target, IOBluetoothNotificationCallback.Selector));
		}
	}
}
