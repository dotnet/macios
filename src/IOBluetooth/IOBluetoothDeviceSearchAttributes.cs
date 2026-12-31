// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;

using Foundation;
using ObjCRuntime;

namespace IOBluetooth {

	/// <summary>Describes a device that a device search should match.</summary>
	[SupportedOSPlatform ("macos")]
	[UnsupportedOSPlatform ("maccatalyst")]
	public class IOBluetoothDeviceSearchDeviceAttributes {
		/// <summary>Creates a new <see cref="IOBluetoothDeviceSearchDeviceAttributes" /> instance.</summary>
		public IOBluetoothDeviceSearchDeviceAttributes ()
		{
		}
		/// <summary>The address of the device.</summary>
		public BluetoothDeviceAddress Address { get; set; }

		/// <summary>The name of the device.</summary>
		public string? Name { get; set; }

		/// <summary>The service class of the device.</summary>
		public uint ServiceClassMajor { get; set; }

		/// <summary>The major device class of the device.</summary>
		public uint DeviceClassMajor { get; set; }

		/// <summary>The minor device class of the device.</summary>
		public uint DeviceClassMinor { get; set; }
	}

	/// <summary>The attributes that control how a device search (inquiry) is performed.</summary>
	[SupportedOSPlatform ("macos")]
	[UnsupportedOSPlatform ("maccatalyst")]
	public class IOBluetoothDeviceSearchAttributes {
		/// <summary>Creates a new <see cref="IOBluetoothDeviceSearchAttributes" /> instance.</summary>
		public IOBluetoothDeviceSearchAttributes ()
		{
		}
		/// <summary>The options for the search.</summary>
		public IOBluetoothDeviceSearchOptions Options { get; set; }

		/// <summary>The maximum number of results, or zero for no limit.</summary>
		public uint MaxResults { get; set; }

		/// <summary>Only devices matching any of these attributes are returned. If empty, all devices are returned.</summary>
		public IOBluetoothDeviceSearchDeviceAttributes [] DeviceAttributes { get; set; } = [];
	}

	// The native IOBluetoothDeviceSearchDeviceAttributes struct.
	[StructLayout (LayoutKind.Sequential)]
	unsafe struct NativeDeviceSearchDeviceAttributes {
		public fixed byte Address [6];
		public fixed byte Name [248];
		public uint ServiceClassMajor;
		public uint DeviceClassMajor;
		public uint DeviceClassMinor;
	}

	// The native IOBluetoothDeviceSearchAttributes struct.
	[StructLayout (LayoutKind.Sequential)]
	unsafe struct NativeDeviceSearchAttributes {
		public uint Options;
		public uint MaxResults;
		public uint DeviceAttributeCount;
		public NativeDeviceSearchDeviceAttributes* AttributeList;
	}

	// Converts between IOBluetoothDeviceSearchAttributes and the native IOBluetoothDeviceSearchAttributes struct.
	static unsafe class IOBluetoothSearchAttributesMarshaler {
		const int NameLength = 248;

		// The struct and the device attributes are stored in a single block of memory, which the caller must keep alive.
		public static NSMutableData ToNative (IOBluetoothDeviceSearchAttributes attributes)
		{
			var deviceAttributes = attributes.DeviceAttributes ?? [];
			var data = NSMutableData.FromLength ((nint) (sizeof (NativeDeviceSearchAttributes) + deviceAttributes.Length * sizeof (NativeDeviceSearchDeviceAttributes)));
			var native = (NativeDeviceSearchAttributes*) data.MutableBytes;
			var list = (NativeDeviceSearchDeviceAttributes*) (native + 1);

			native->Options = (uint) attributes.Options;
			native->MaxResults = attributes.MaxResults;
			native->DeviceAttributeCount = (uint) deviceAttributes.Length;
			native->AttributeList = deviceAttributes.Length == 0 ? null : list;

			for (var i = 0; i < deviceAttributes.Length; i++) {
				var source = deviceAttributes [i];
				source.Address.ToByteArray ().CopyTo (new Span<byte> (list [i].Address, 6));
				list [i].ServiceClassMajor = source.ServiceClassMajor;
				list [i].DeviceClassMajor = source.DeviceClassMajor;
				list [i].DeviceClassMinor = source.DeviceClassMinor;
				if (source.Name is not null) {
					// The name is a NUL-terminated UTF-8 string.
					if (Encoding.UTF8.GetByteCount (source.Name) >= NameLength)
						throw new ArgumentOutOfRangeException (nameof (attributes), "The device name is too long.");
					Encoding.UTF8.GetBytes (source.Name, new Span<byte> (list [i].Name, NameLength - 1));
				}
			}

			return data;
		}

		public static IOBluetoothDeviceSearchAttributes? FromNative (IntPtr pointer)
		{
			if (pointer == IntPtr.Zero)
				return null;

			var native = (NativeDeviceSearchAttributes*) pointer;
			var deviceAttributes = new IOBluetoothDeviceSearchDeviceAttributes [native->DeviceAttributeCount];
			for (var i = 0; i < deviceAttributes.Length; i++) {
				var source = native->AttributeList + i;
				var name = new ReadOnlySpan<byte> (source->Name, NameLength);
				var length = name.IndexOf ((byte) 0);
				deviceAttributes [i] = new IOBluetoothDeviceSearchDeviceAttributes {
					Address = new BluetoothDeviceAddress (new ReadOnlySpan<byte> (source->Address, 6).ToArray ()),
					Name = length == 0 ? null : Encoding.UTF8.GetString (length < 0 ? name : name.Slice (0, length)),
					ServiceClassMajor = source->ServiceClassMajor,
					DeviceClassMajor = source->DeviceClassMajor,
					DeviceClassMinor = source->DeviceClassMinor,
				};
			}

			return new IOBluetoothDeviceSearchAttributes {
				Options = (IOBluetoothDeviceSearchOptions) native->Options,
				MaxResults = native->MaxResults,
				DeviceAttributes = deviceAttributes,
			};
		}
	}
}
