// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

using ObjCRuntime;

namespace IOBluetooth {

	/// <summary>A Bluetooth device address.</summary>
	[SupportedOSPlatform ("macos")]
	[UnsupportedOSPlatform ("maccatalyst")]
	[NativeName ("BluetoothDeviceAddress")]
	[StructLayout (LayoutKind.Sequential)]
	public struct BluetoothDeviceAddress {
		[InlineArray (6)]
		struct Bytes {
			byte element;
		}

		Bytes data;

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

		/// <summary>Determines whether this address is equal to another address.</summary>
		/// <param name="other">The address to compare with.</param>
		/// <returns><see langword="true" /> if both addresses contain the same bytes, <see langword="false" /> otherwise.</returns>
		public bool Equals (BluetoothDeviceAddress other)
		{
			ReadOnlySpan<byte> a = data;
			ReadOnlySpan<byte> b = other.data;
			return a.SequenceEqual (b);
		}

		/// <inheritdoc />
		public override bool Equals (object? obj) => obj is BluetoothDeviceAddress other && Equals (other);

		/// <inheritdoc />
		public override int GetHashCode ()
		{
			var hash = new HashCode ();
			hash.AddBytes (data);
			return hash.ToHashCode ();
		}

		/// <summary>Determines whether two addresses are equal.</summary>
		/// <param name="left">The first address.</param>
		/// <param name="right">The second address.</param>
		/// <returns><see langword="true" /> if both addresses contain the same bytes, <see langword="false" /> otherwise.</returns>
		public static bool operator == (BluetoothDeviceAddress left, BluetoothDeviceAddress right) => left.Equals (right);

		/// <summary>Determines whether two addresses are different.</summary>
		/// <param name="left">The first address.</param>
		/// <param name="right">The second address.</param>
		/// <returns><see langword="true" /> if the addresses contain different bytes, <see langword="false" /> otherwise.</returns>
		public static bool operator != (BluetoothDeviceAddress left, BluetoothDeviceAddress right) => !left.Equals (right);
	}

	/// <summary>A Bluetooth PIN code.</summary>
	[SupportedOSPlatform ("macos")]
	[UnsupportedOSPlatform ("maccatalyst")]
	[NativeName ("BluetoothPINCode")]
	[StructLayout (LayoutKind.Sequential)]
	public struct BluetoothPinCode {
		[InlineArray (16)]
		struct Bytes {
			byte element;
		}

		Bytes data;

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

		/// <summary>Determines whether this PIN code is equal to another PIN code.</summary>
		/// <param name="other">The PIN code to compare with.</param>
		/// <returns><see langword="true" /> if both PIN codes contain the same bytes, <see langword="false" /> otherwise.</returns>
		public bool Equals (BluetoothPinCode other)
		{
			ReadOnlySpan<byte> a = data;
			ReadOnlySpan<byte> b = other.data;
			return a.SequenceEqual (b);
		}

		/// <inheritdoc />
		public override bool Equals (object? obj) => obj is BluetoothPinCode other && Equals (other);

		/// <inheritdoc />
		public override int GetHashCode ()
		{
			var hash = new HashCode ();
			hash.AddBytes (data);
			return hash.ToHashCode ();
		}

		/// <summary>Determines whether two PIN codes are equal.</summary>
		/// <param name="left">The first PIN code.</param>
		/// <param name="right">The second PIN code.</param>
		/// <returns><see langword="true" /> if both PIN codes contain the same bytes, <see langword="false" /> otherwise.</returns>
		public static bool operator == (BluetoothPinCode left, BluetoothPinCode right) => left.Equals (right);

		/// <summary>Determines whether two PIN codes are different.</summary>
		/// <param name="left">The first PIN code.</param>
		/// <param name="right">The second PIN code.</param>
		/// <returns><see langword="true" /> if the PIN codes contain different bytes, <see langword="false" /> otherwise.</returns>
		public static bool operator != (BluetoothPinCode left, BluetoothPinCode right) => !left.Equals (right);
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
