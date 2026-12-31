// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System;

using Foundation;
using ObjCRuntime;

namespace IOBluetooth {

	public partial class IOBluetoothDevice {
		/// <summary>Gets the address of the device.</summary>
		public unsafe BluetoothDeviceAddress Address {
			get {
				var ptr = _GetAddress ();
				return ptr == IntPtr.Zero ? default : *(BluetoothDeviceAddress*) ptr;
			}
		}

		/// <summary>Registers a callback that is called whenever any device is connected.</summary>
		/// <param name="callback">The callback to call with the notification and the connected device.</param>
		/// <returns>The notification, which can be used to unregister the callback, or <see langword="null" /> if the callback couldn't be registered.</returns>
		public static IOBluetoothUserNotification? RegisterForConnectNotifications (Action<IOBluetoothUserNotification, IOBluetoothDevice> callback)
		{
			ArgumentNullException.ThrowIfNull (callback);
			return IOBluetoothNotificationCallback.Register ((notification, obj) => callback (notification, (IOBluetoothDevice) obj),
				target => RegisterForConnectNotifications (target, IOBluetoothNotificationCallback.Selector));
		}

		/// <summary>Registers a callback that is called when the connection to this device is closed.</summary>
		/// <param name="callback">The callback to call with the notification and the disconnected device.</param>
		/// <returns>The notification, which can be used to unregister the callback, or <see langword="null" /> if the callback couldn't be registered.</returns>
		public IOBluetoothUserNotification? RegisterForDisconnectNotification (Action<IOBluetoothUserNotification, IOBluetoothDevice> callback)
		{
			ArgumentNullException.ThrowIfNull (callback);
			return IOBluetoothNotificationCallback.Register ((notification, obj) => callback (notification, (IOBluetoothDevice) obj),
				target => RegisterForDisconnectNotification (target, IOBluetoothNotificationCallback.Selector));
		}

		/// <summary>Sends an L2CAP echo request to the device.</summary>
		/// <param name="data">The data to send.</param>
		/// <returns>An IOReturn status code (0 for success).</returns>
		public unsafe int SendL2capEchoRequest (byte [] data)
		{
			ArgumentNullException.ThrowIfNull (data);
			if (data.Length > ushort.MaxValue)
				throw new ArgumentOutOfRangeException (nameof (data), "The data is too long.");

			fixed (byte* ptr = data)
				return _SendL2capEchoRequest ((IntPtr) ptr, (ushort) data.Length);
		}

		// The channels returned in the 'out' parameters are already retained by the
		// native code, so ownership must be transferred to the managed wrappers.

		/// <summary>Opens an L2CAP channel to the device and waits for it to open.</summary>
		/// <param name="newChannel">The new channel, if successful.</param>
		/// <param name="psm">The PSM of the channel to open.</param>
		/// <param name="channelDelegate">The delegate for the new channel.</param>
		/// <returns>An IOReturn status code (0 for success).</returns>
		public int OpenL2capChannelSync (out IOBluetoothL2capChannel? newChannel, ushort psm, NSObject? channelDelegate)
		{
			var rv = _OpenL2capChannelSync (out var handle, psm, channelDelegate);
			newChannel = Runtime.GetNSObject<IOBluetoothL2capChannel> (handle, true);
			return rv;
		}

		/// <summary>Opens an L2CAP channel to the device without waiting for it to open.</summary>
		/// <param name="newChannel">The new channel, if successful.</param>
		/// <param name="psm">The PSM of the channel to open.</param>
		/// <param name="channelDelegate">The delegate for the new channel.</param>
		/// <returns>An IOReturn status code (0 for success).</returns>
		public int OpenL2capChannelAsync (out IOBluetoothL2capChannel? newChannel, ushort psm, NSObject? channelDelegate)
		{
			var rv = _OpenL2capChannelAsync (out var handle, psm, channelDelegate);
			newChannel = Runtime.GetNSObject<IOBluetoothL2capChannel> (handle, true);
			return rv;
		}

		/// <summary>Opens an L2CAP channel to the device with the specified configuration and waits for it to open.</summary>
		/// <param name="newChannel">The new channel, if successful.</param>
		/// <param name="psm">The PSM of the channel to open.</param>
		/// <param name="channelConfiguration">The configuration of the channel.</param>
		/// <param name="channelDelegate">The delegate for the new channel.</param>
		/// <returns>An IOReturn status code (0 for success).</returns>
		public int OpenL2capChannelSync (out IOBluetoothL2capChannel? newChannel, ushort psm, NSDictionary? channelConfiguration, NSObject? channelDelegate)
		{
			var rv = _OpenL2capChannelSyncWithConfiguration (out var handle, psm, channelConfiguration, channelDelegate);
			newChannel = Runtime.GetNSObject<IOBluetoothL2capChannel> (handle, true);
			return rv;
		}

		/// <summary>Opens an L2CAP channel to the device with the specified configuration without waiting for it to open.</summary>
		/// <param name="newChannel">The new channel, if successful.</param>
		/// <param name="psm">The PSM of the channel to open.</param>
		/// <param name="channelConfiguration">The configuration of the channel.</param>
		/// <param name="channelDelegate">The delegate for the new channel.</param>
		/// <returns>An IOReturn status code (0 for success).</returns>
		public int OpenL2capChannelAsync (out IOBluetoothL2capChannel? newChannel, ushort psm, NSDictionary? channelConfiguration, NSObject? channelDelegate)
		{
			var rv = _OpenL2capChannelAsyncWithConfiguration (out var handle, psm, channelConfiguration, channelDelegate);
			newChannel = Runtime.GetNSObject<IOBluetoothL2capChannel> (handle, true);
			return rv;
		}

		/// <summary>Opens an RFCOMM channel to the device and waits for it to open.</summary>
		/// <param name="rfcommChannel">The new channel, if successful.</param>
		/// <param name="channelId">The RFCOMM channel ID to open.</param>
		/// <param name="channelDelegate">The delegate for the new channel.</param>
		/// <returns>An IOReturn status code (0 for success).</returns>
		public int OpenRfcommChannelSync (out IOBluetoothRfcommChannel? rfcommChannel, byte channelId, NSObject? channelDelegate)
		{
			var rv = _OpenRfcommChannelSync (out var handle, channelId, channelDelegate);
			rfcommChannel = Runtime.GetNSObject<IOBluetoothRfcommChannel> (handle, true);
			return rv;
		}

		/// <summary>Opens an RFCOMM channel to the device without waiting for it to open.</summary>
		/// <param name="rfcommChannel">The new channel, if successful.</param>
		/// <param name="channelId">The RFCOMM channel ID to open.</param>
		/// <param name="channelDelegate">The delegate for the new channel.</param>
		/// <returns>An IOReturn status code (0 for success).</returns>
		public int OpenRfcommChannelAsync (out IOBluetoothRfcommChannel? rfcommChannel, byte channelId, NSObject? channelDelegate)
		{
			var rv = _OpenRfcommChannelAsync (out var handle, channelId, channelDelegate);
			rfcommChannel = Runtime.GetNSObject<IOBluetoothRfcommChannel> (handle, true);
			return rv;
		}
	}
}
