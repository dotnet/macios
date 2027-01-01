// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

#if HAS_COREMIDI && !__TVOS__
using System;
using System.Diagnostics;

using CoreMidi;
using Foundation;

using NUnit.Framework;

namespace MonoTouchFixtures.CoreMidi {
	[TestFixture]
	[Preserve (AllMembers = true)]
	public class MidiDeviceTest {
		[Test]
		public void ExternalDevice ()
		{
			MidiTestHelpers.RequireServer ();
			using var device = Midi.CreateExternalDevice ("MonoTouchTestMidiTestDevice", "MonoTouchTestMidiTestManufacturer", "MonoTouchTestMidiTestModel", out var status);
			MidiTestHelpers.AssertStatusOkOrInconclusive (status, "Status");
			Assert.That (device, Is.Not.Null, "Device");
			if (device is not null) {
				var addEntityStatus = device.Add ("MonoTouchTestMidiTestEntity", false, 1, 1, out var entity);
				Assert.That (addEntityStatus, Is.EqualTo (0), "Add Entity Status");
				Assert.That (entity, Is.Not.Null, "Entity");
				var rv = MidiSetup.AddExternalDevice (device);
				Assert.That (rv, Is.EqualTo (MidiError.Ok), "Add Status");
				rv = MidiSetup.RemoveExternalDevice (device);
				Assert.That (rv, Is.EqualTo (MidiError.Ok), "Remove Status");
			}
		}
	}
}
#endif
