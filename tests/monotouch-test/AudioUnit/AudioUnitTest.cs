//
// Unit tests for AudioUnit
//

using AudioUnit;
using AudioToolbox;

namespace MonoTouchFixtures.AudioUnit {
	[TestFixture]
	[Preserve (AllMembers = true)]
	public class AudioUnitTest {
		[Test]
		public void ClassInfoDictionaryRoundTrip ()
		{
			var info = new ClassInfoDictionary {
				Manufacturer = AudioComponentManufacturerType.Apple,
				Name = "Test",
				Type = AudioComponentType.Output,
			};
			Assert.That (info.Manufacturer, Is.EqualTo (AudioComponentManufacturerType.Apple), "Manufacturer");
			Assert.That (info.Name, Is.EqualTo ("Test"), "Name");
			Assert.That (info.Type, Is.EqualTo (AudioComponentType.Output), "Type");

			info.Manufacturer = null;
			info.Name = null;
			info.Type = null;
			Assert.That (info.Manufacturer, Is.Null, "Cleared manufacturer");
			Assert.That (info.Name, Is.Null, "Cleared name");
			Assert.That (info.Type, Is.Null, "Cleared type");
			Assert.That (info.Dictionary.Count, Is.EqualTo ((nuint) 0), "Removed keys");
		}

		[Test]
		public void DisposeMethodTest ()
		{
			// Test case from bxc #5410

			// Create instance of AudioUnit object
			AudioComponentDescription cd = new AudioComponentDescription () {
				ComponentType = AudioComponentType.Output,
#if MONOMAC
				ComponentSubType = AudioUnitSubType.GenericOutput,
#else
				ComponentSubType = (AudioUnitSubType) AudioTypeOutput.Remote,
#endif
				ComponentManufacturer = AudioComponentManufacturerType.Apple
			};
			AudioComponent component = AudioComponent.FindComponent (ref cd);
			var audioUnit = component.CreateAudioUnit ();

			audioUnit.Dispose ();
		}

		[Test]
		public void GetElementCount ()
		{
			var graph = new AUGraph ();
			var mixerNode = graph.AddNode (AudioComponentDescription.CreateMixer (AudioTypeMixer.MultiChannel));
			graph.Open ();
			var mixer = graph.GetNodeInfo (mixerNode);
			Assert.That (mixer.GetElementCount (AudioUnitScopeType.Global), Is.EqualTo (1));
		}

		[Test]
		public void CopyIconTest ()
		{
			TestRuntime.AssertXcodeVersion (12, TestRuntime.MinorXcode12APIMismatch);
			AudioComponentDescription cd = new AudioComponentDescription () {
				ComponentType = AudioComponentType.Output,
#if MONOMAC
				ComponentSubType = AudioUnitSubType.VoiceProcessingIO,
#else
				ComponentSubType = (AudioUnitSubType) AudioTypeOutput.Remote,
#endif
				ComponentManufacturer = AudioComponentManufacturerType.Apple
			};
			AudioComponent component = AudioComponent.FindComponent (ref cd);
			Assert.DoesNotThrow (() => {
				var icon = component.CopyIcon (); // ensuring that the manual binding does not throw, we do not care about the result
			});
		}

		[Test]
		public void GetOSWorkgroup ()
		{
			TestRuntime.AssertXcodeVersion (12, 0);
			// The iOS/tvOS simulators don't provide a workgroup for I/O units.
			TestRuntime.AssertNotSimulator ();
			var cd = new AudioComponentDescription () {
				ComponentType = AudioComponentType.Output,
#if MONOMAC
				ComponentSubType = AudioUnitSubType.DefaultOutput,
#else
				ComponentSubType = (AudioUnitSubType) AudioTypeOutput.Remote,
#endif
				ComponentManufacturer = AudioComponentManufacturerType.Apple,
			};
			using var au = new AUAudioUnit (cd, out var error);
			Assert.That (error, Is.Null, "error");
			Assert.That (au, Is.Not.Null, "au");

			var wg = AUAudioUnit_AUAudioInputOutputUnit.GetOSWorkgroup (au);
			Assert.That (wg, Is.Not.Null, "workgroup");
			Assert.That (wg.IsCancelled, Is.False, "IsCancelled");
			wg.Dispose ();

			// disposing the wrapper must not invalidate the unit's own workgroup
			var wg2 = AUAudioUnit_AUAudioInputOutputUnit.GetOSWorkgroup (au);
			Assert.That (wg2, Is.Not.Null, "workgroup 2");
			Assert.That (wg2.IsCancelled, Is.False, "IsCancelled 2");
			wg2.Dispose ();
		}

		[Test]
		public unsafe void TestSizeOf ()
		{
			Assert.That (Marshal.SizeOf<AudioFormat> (), Is.EqualTo (sizeof (AudioFormat)));
			Assert.That (Marshal.SizeOf<AudioValueRange> (), Is.EqualTo (sizeof (AudioValueRange)));
			Assert.That (Marshal.SizeOf<AudioClassDescription> (), Is.EqualTo (sizeof (AudioClassDescription)));
		}
	}
}
