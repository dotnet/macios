// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#if MONOMAC

using IOBluetooth;

namespace MonoTouchFixtures.IOBluetooth {

	[TestFixture]
	[Preserve (AllMembers = true)]
	public class IOBluetoothUtilitiesTest {
		static readonly byte [] knownBytes = [0x00, 0x11, 0x22, 0x33, 0xaa, 0xff];

		// These structs use an InlineArray, so they're not covered by the generated struct size tests in introspection.
		[Test]
		public void StructSizes ()
		{
			Assert.That (global::System.Runtime.CompilerServices.Unsafe.SizeOf<BluetoothDeviceAddress> (), Is.EqualTo (6), "BluetoothDeviceAddress");
			Assert.That (global::System.Runtime.CompilerServices.Unsafe.SizeOf<BluetoothPinCode> (), Is.EqualTo (16), "BluetoothPinCode");
		}

		[Test]
		public void DeviceAddress_RoundTrip ()
		{
			var address = new BluetoothDeviceAddress (knownBytes);
			Assert.That (address.ToByteArray (), Is.EqualTo (knownBytes), "ToByteArray");
		}

		[TestCase (null)]
		[TestCase (new byte [] { 1, 2, 3 })]
		[TestCase (new byte [] { 1, 2, 3, 4, 5, 6, 7 })]
		public void DeviceAddress_InvalidArray (byte []? data)
		{
			Assert.That (() => new BluetoothDeviceAddress (data!), Throws.InstanceOf<ArgumentException> (), "Exception");
		}

		[TestCase ("00-11-22-33-aa-ff")]
		[TestCase ("00:11:22:33:aa:ff")]
		public void TryParseDeviceAddress (string value)
		{
			Assert.That (IOBluetoothUtilities.TryParseDeviceAddress (value, out var address), Is.True, "Parse");
			Assert.That (address.ToByteArray (), Is.EqualTo (knownBytes), "Bytes");
		}

		[Test]
		public void TryParseDeviceAddress_Malformed ()
		{
			Assert.That (IOBluetoothUtilities.TryParseDeviceAddress ("not an address", out _), Is.False, "Malformed");
		}

		[Test]
		public void TryParseDeviceAddress_Null ()
		{
			Assert.Throws<ArgumentNullException> (() => IOBluetoothUtilities.TryParseDeviceAddress (null!, out _), "Null");
		}

		[Test]
		public void Format_RoundTrip ()
		{
			var address = new BluetoothDeviceAddress (knownBytes);
			var dashes = IOBluetoothUtilities.ToDashSeparatedString (address);
			var colons = IOBluetoothUtilities.ToColonSeparatedString (address);
			Assert.That (dashes, Is.EqualTo ("00-11-22-33-aa-ff").IgnoreCase, "Dashes");
			Assert.That (colons, Is.EqualTo ("00:11:22:33:aa:ff").IgnoreCase, "Colons");

			Assert.That (IOBluetoothUtilities.TryParseDeviceAddress (dashes!, out var fromDashes), Is.True, "Parse dashes");
			Assert.That (fromDashes.ToByteArray (), Is.EqualTo (knownBytes), "Dashes bytes");
			Assert.That (IOBluetoothUtilities.TryParseDeviceAddress (colons!, out var fromColons), Is.True, "Parse colons");
			Assert.That (fromColons.ToByteArray (), Is.EqualTo (knownBytes), "Colons bytes");
		}

		// The argument checks run before any native call, so a wrapper without a native object is enough.
		class L2CapChannel : IOBluetoothL2capChannel {
			public L2CapChannel () : base (NativeHandle.Zero) { }
		}

		class RfcommChannel : IOBluetoothRfcommChannel {
			public RfcommChannel () : base (NativeHandle.Zero) { }
		}

		[Test]
		public void L2CapChannel_WriteSync_InvalidBuffer ()
		{
			var channel = new L2CapChannel ();
			Assert.Throws<ArgumentNullException> (() => channel.WriteSync (null!), "Null");
			Assert.Throws<ArgumentOutOfRangeException> (() => channel.WriteSync (new byte [ushort.MaxValue + 1]), "Oversized");
			Assert.That (channel.WriteSync (new byte [0]), Is.EqualTo (0), "Empty");
		}

		[Test]
		public void RfcommChannel_WriteSync_InvalidBuffer ()
		{
			var channel = new RfcommChannel ();
			Assert.Throws<ArgumentNullException> (() => channel.WriteSync (null!), "Null");
			Assert.Throws<ArgumentOutOfRangeException> (() => channel.WriteSync (new byte [ushort.MaxValue + 1]), "Oversized");
			Assert.That (channel.WriteSync (new byte [0]), Is.EqualTo (0), "Empty");
		}
	}
}

#endif // MONOMAC
