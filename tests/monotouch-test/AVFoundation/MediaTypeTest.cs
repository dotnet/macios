// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using AVFoundation;

namespace MonoTouchFixtures.AVFoundation {

	[TestFixture]
	[Preserve (AllMembers = true)]
	public class MediaTypeTest {

		[Test]
		public void CaptureDiscoveryPreservesMediaTypeConstant ()
		{
			TestRuntime.AssertXcodeVersion (15, 0);

			var constant = AVMediaTypes.Audio.GetConstant () ?? throw new AssertionException ("Could not get the audio media type constant.");
			var handle = constant.Handle;

			using var session = AVCaptureDeviceDiscoverySession.Create ([AVCaptureDeviceType.Microphone], AVMediaTypes.Audio, AVCaptureDevicePosition.Unspecified);

			Assert.That (constant.Handle, Is.EqualTo (handle), "Shared audio media type constant handle");
		}
	}
}
