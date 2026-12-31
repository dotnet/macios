// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

using ObjCRuntime;

namespace IOBluetooth {

	/// <summary>A Bluetooth device address.</summary>
	[SupportedOSPlatform ("macos")]
	[UnsupportedOSPlatform ("maccatalyst")]
	[NativeName ("BluetoothDeviceAddress")]
	[StructLayout (LayoutKind.Sequential)]
	public unsafe struct BluetoothDeviceAddress {
		fixed byte data [6];

		/// <summary>Creates a device address from the specified six bytes.</summary>
		/// <param name="data">The six bytes of the address.</param>
		/// <exception cref="ArgumentNullException">If <paramref name="data" /> is <see langword="null" />.</exception>
		/// <exception cref="ArgumentOutOfRangeException">If <paramref name="data" /> doesn't contain exactly six bytes.</exception>
		public BluetoothDeviceAddress (byte [] data)
		{
			ArgumentNullException.ThrowIfNull (data);
			if (data.Length != 6)
				throw new ArgumentOutOfRangeException (nameof (data), "The address must be six bytes long.");
			for (var i = 0; i < 6; i++)
				this.data [i] = data [i];
		}

		/// <summary>Returns the bytes of the address.</summary>
		/// <returns>A new array with the six bytes of the address.</returns>
		public byte [] ToByteArray ()
		{
			var rv = new byte [6];
			for (var i = 0; i < 6; i++)
				rv [i] = data [i];
			return rv;
		}
	}

	/// <summary>A Bluetooth PIN code.</summary>
	[SupportedOSPlatform ("macos")]
	[UnsupportedOSPlatform ("maccatalyst")]
	[NativeName ("BluetoothPINCode")]
	[StructLayout (LayoutKind.Sequential)]
	public unsafe struct BluetoothPinCode {
		fixed byte data [16];

		/// <summary>Creates a PIN code from the specified bytes.</summary>
		/// <param name="data">The bytes of the PIN code (at most 16 bytes).</param>
		/// <exception cref="ArgumentNullException">If <paramref name="data" /> is <see langword="null" />.</exception>
		/// <exception cref="ArgumentOutOfRangeException">If <paramref name="data" /> contains more than 16 bytes.</exception>
		public BluetoothPinCode (byte [] data)
		{
			ArgumentNullException.ThrowIfNull (data);
			if (data.Length > 16)
				throw new ArgumentOutOfRangeException (nameof (data), "The PIN code can't be longer than 16 bytes.");
			for (var i = 0; i < data.Length; i++)
				this.data [i] = data [i];
		}

		/// <summary>Returns the 16 bytes of the PIN code.</summary>
		/// <returns>A new array with the 16 bytes of the PIN code. Unused bytes are zero.</returns>
		public byte [] ToByteArray ()
		{
			var rv = new byte [16];
			for (var i = 0; i < 16; i++)
				rv [i] = data [i];
			return rv;
		}
	}

	/// <summary>The RSSI value for a connection.</summary>
	[SupportedOSPlatform ("macos")]
	[UnsupportedOSPlatform ("maccatalyst")]
	[NativeName ("BluetoothHCIRSSIInfo")]
	[StructLayout (LayoutKind.Sequential)]
	public struct BluetoothHciRssiInfo {
		ushort handle;
		sbyte rssiValue;

		/// <summary>Creates a new <see cref="BluetoothHciRssiInfo" /> value.</summary>
		/// <param name="handle">The connection handle.</param>
		/// <param name="rssiValue">The RSSI value, in the range -127 to +20.</param>
		public BluetoothHciRssiInfo (ushort handle, sbyte rssiValue)
		{
			this.handle = handle;
			this.rssiValue = rssiValue;
		}

		/// <summary>The connection handle.</summary>
		public ushort Handle {
			get => handle;
			set => handle = value;
		}

		/// <summary>The RSSI value, in the range -127 to +20.</summary>
		public sbyte RssiValue {
			get => rssiValue;
			set => rssiValue = value;
		}
	}

	/// <summary>The link quality for a connection.</summary>
	[SupportedOSPlatform ("macos")]
	[UnsupportedOSPlatform ("maccatalyst")]
	[NativeName ("BluetoothHCILinkQualityInfo")]
	[StructLayout (LayoutKind.Sequential)]
	public struct BluetoothHciLinkQualityInfo {
		ushort handle;
		byte qualityValue;

		/// <summary>Creates a new <see cref="BluetoothHciLinkQualityInfo" /> value.</summary>
		/// <param name="handle">The connection handle.</param>
		/// <param name="qualityValue">The link quality value.</param>
		public BluetoothHciLinkQualityInfo (ushort handle, byte qualityValue)
		{
			this.handle = handle;
			this.qualityValue = qualityValue;
		}

		/// <summary>The connection handle.</summary>
		public ushort Handle {
			get => handle;
			set => handle = value;
		}

		/// <summary>The link quality value.</summary>
		public byte QualityValue {
			get => qualityValue;
			set => qualityValue = value;
		}
	}
}
