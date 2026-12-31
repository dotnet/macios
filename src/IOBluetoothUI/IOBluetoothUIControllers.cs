// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System;
using System.Collections.Generic;

using AppKit;
using Foundation;
using IOBluetooth;
using ObjCRuntime;

namespace IOBluetoothUI {

	// Receives the 'did end' callback of a sheet, and forwards it to a managed callback.
	[Register ("__XamarinIOBluetoothSheetCallback")]
	sealed class IOBluetoothSheetCallback : NSObject {
		public static readonly Selector Selector = new Selector ("xamarinSheetDidEnd:returnCode:contextInfo:");

		// The native code doesn't necessarily keep the target alive, so keep it alive until the sheet has ended.
		static readonly HashSet<IOBluetoothSheetCallback> callbacks = new ();

		readonly Action<NSObject, int> callback;

		IOBluetoothSheetCallback (Action<NSObject, int> callback)
		{
			IsDirectBinding = false;
			this.callback = callback;
		}

		// 'begin' must pass the target and the selector to the native method, and return the IOReturn status code.
		public static int Begin (Action<NSObject, int> callback, Func<IOBluetoothSheetCallback, int> begin)
		{
			var target = new IOBluetoothSheetCallback (callback);
			lock (callbacks)
				callbacks.Add (target);
			var rv = begin (target);
			if (rv != 0) {
				lock (callbacks)
					callbacks.Remove (target);
			}
			return rv;
		}

		[Export ("xamarinSheetDidEnd:returnCode:contextInfo:")]
		[Preserve (Conditional = true)]
		void SheetDidEnd (NSObject controller, int returnCode, IntPtr contextInfo)
		{
			lock (callbacks)
				callbacks.Remove (this);
			callback (controller, returnCode);
		}
	}

	public partial class IOBluetoothDeviceSelectorController {
		NSMutableData? searchAttributesStorage;

		/// <summary>The attributes that control the inquiry behavior of the panel.</summary>
		/// <remarks>Only devices that match the attributes are shown to the user.</remarks>
		public IOBluetoothDeviceSearchAttributes? SearchAttributes {
			get => IOBluetoothSearchAttributesMarshaler.FromNative (_GetSearchAttributes ());
			set {
				var storage = IOBluetoothSearchAttributesMarshaler.ToNative (value ?? new IOBluetoothDeviceSearchAttributes ());
				_SetSearchAttributes (storage.Bytes);
				searchAttributesStorage = storage;
			}
		}

		/// <summary>Runs the device selector panel as a sheet on the specified window.</summary>
		/// <param name="sheetWindow">The window to attach the panel to.</param>
		/// <param name="didEnd">The callback to call when the sheet has ended, with the controller and the result of the sheet.</param>
		/// <returns>An IOReturn status code (0 if the sheet was started).</returns>
		public int BeginSheetModal (NSWindow sheetWindow, Action<IOBluetoothDeviceSelectorController, int> didEnd)
		{
			ArgumentNullException.ThrowIfNull (sheetWindow);
			ArgumentNullException.ThrowIfNull (didEnd);
			return IOBluetoothSheetCallback.Begin ((controller, returnCode) => didEnd ((IOBluetoothDeviceSelectorController) controller, returnCode),
				target => BeginSheetModal (sheetWindow, target, IOBluetoothSheetCallback.Selector, IntPtr.Zero));
		}
	}

	public partial class IOBluetoothPairingController {
		NSMutableData? searchAttributesStorage;

		/// <summary>The attributes that control the inquiry behavior of the panel.</summary>
		/// <remarks>Only devices that match the attributes are shown to the user.</remarks>
		public IOBluetoothDeviceSearchAttributes? SearchAttributes {
			get => IOBluetoothSearchAttributesMarshaler.FromNative (_GetSearchAttributes ());
			set {
				var storage = IOBluetoothSearchAttributesMarshaler.ToNative (value ?? new IOBluetoothDeviceSearchAttributes ());
				_SetSearchAttributes (storage.Bytes);
				searchAttributesStorage = storage;
			}
		}
	}

	public partial class IOBluetoothServiceBrowserController {
		NSMutableData? searchAttributesStorage;

		/// <summary>The attributes that control the inquiry behavior of the panel.</summary>
		/// <remarks>Only devices that match the attributes are shown to the user.</remarks>
		public IOBluetoothDeviceSearchAttributes? SearchAttributes {
			get => IOBluetoothSearchAttributesMarshaler.FromNative (_GetSearchAttributes ());
			set {
				var storage = IOBluetoothSearchAttributesMarshaler.ToNative (value ?? new IOBluetoothDeviceSearchAttributes ());
				_SetSearchAttributes (storage.Bytes);
				searchAttributesStorage = storage;
			}
		}

		/// <summary>Runs the service browser panel as a sheet on the specified window.</summary>
		/// <param name="sheetWindow">The window to attach the panel to.</param>
		/// <param name="didEnd">The callback to call when the sheet has ended, with the controller and the result of the sheet.</param>
		/// <returns>An IOReturn status code (0 if the sheet was started).</returns>
		public int BeginSheetModal (NSWindow sheetWindow, Action<IOBluetoothServiceBrowserController, int> didEnd)
		{
			ArgumentNullException.ThrowIfNull (sheetWindow);
			ArgumentNullException.ThrowIfNull (didEnd);
			return IOBluetoothSheetCallback.Begin ((controller, returnCode) => didEnd ((IOBluetoothServiceBrowserController) controller, returnCode),
				target => BeginSheetModal (sheetWindow, target, IOBluetoothSheetCallback.Selector, IntPtr.Zero));
		}
	}

	public partial class IOBluetoothObjectPushUIController {
		/// <summary>Runs the object push panel as a sheet on the specified window.</summary>
		/// <param name="sheetWindow">The window to attach the panel to.</param>
		/// <param name="didEnd">The callback to call when the sheet has ended, with the controller and the result of the sheet.</param>
		/// <returns>An IOReturn status code (0 if the sheet was started).</returns>
		public int BeginSheetModal (NSWindow sheetWindow, Action<IOBluetoothObjectPushUIController, int> didEnd)
		{
			ArgumentNullException.ThrowIfNull (sheetWindow);
			ArgumentNullException.ThrowIfNull (didEnd);
			return IOBluetoothSheetCallback.Begin ((controller, returnCode) => didEnd ((IOBluetoothObjectPushUIController) controller, returnCode),
				target => BeginSheetModal (sheetWindow, target, IOBluetoothSheetCallback.Selector, IntPtr.Zero));
		}
	}
}
