// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

//
// Unit tests for VNRequest.GetResults<T>
//

using System.Linq;

using CoreGraphics;
using Vision;

namespace MonoTouchFixtures.Vision {

	[TestFixture]
	[Preserve (AllMembers = true)]
	public class VNRequestGetResultsTest {

		[Test]
		public void GetResults_BeforePerform_ReturnsNull ()
		{
			TestRuntime.AssertXcodeVersion (11, 0);

			using var request = new VNDetectFaceRectanglesRequest ((request, error) => { });
			var results = request.GetResults<VNFaceObservation> ();
			Assert.That (results, Is.Null, "GetResults/before-perform");
		}

		[Test]
		public void GetResults_AfterPerform ()
		{
			TestRuntime.AssertXcodeVersion (11, 0);

			using var request = new VNDetectRectanglesRequest ((request, error) => { });
			// Create a simple 100x100 white image
			var colorSpace = CGColorSpace.CreateDeviceRGB ();
			using var context = new CGBitmapContext (null, 100, 100, 8, 400, colorSpace, CGImageAlphaInfo.PremultipliedLast);
			context.SetFillColor (new CGColor (1, 1, 1));
			context.FillRect (new CGRect (0, 0, 100, 100));
			using var image = context.ToImage ()!;

			using var handler = new VNImageRequestHandler (image, new NSDictionary ());
			handler.Perform (new VNRequest [] { request }, out var error);

			// Results may be empty but should not be null after performing
			var results = request.GetResults<VNRectangleObservation> ();
			Assert.That (results, Is.Not.Null, "GetResults/after-perform");
		}

		[Test]
		public void AttentionBasedSaliencyResults ()
		{
			TestRuntime.AssertXcodeVersion (13, 0);

			using var request = new VNGenerateAttentionBasedSaliencyImageRequest (null);

			using var colorSpace = CGColorSpace.CreateDeviceRGB ();
			using var context = new CGBitmapContext (null, 100, 100, 8, 400, colorSpace, CGImageAlphaInfo.PremultipliedLast);
			context.SetFillColor (1, 1, 1, 1);
			context.FillRect (new CGRect (0, 0, 100, 100));
			context.SetFillColor (0, 0, 0, 1);
			context.FillRect (new CGRect (20, 30, 40, 20));
			using var image = context.ToImage () ?? throw new InvalidOperationException ("Could not create the test image.");
			using var options = new NSDictionary ();
			using var handler = new VNImageRequestHandler (image, options);
			Assert.That (handler.Perform ([request], out var error), Is.True, $"Perform failed: {error}");

#if XAMCORE_5_0
			using var observation = request.Results?.FirstOrDefault ();
#else
			using var initial = request.SaliencyResults?.FirstOrDefault ();
			Assert.That (initial, Is.Not.Null, "Initial saliency observation");
#pragma warning disable CS0618
			using var legacy = request.Results?.FirstOrDefault ();
#pragma warning restore CS0618
			Assert.That (legacy?.Handle, Is.EqualTo (initial?.Handle), "Legacy getter returns the same native observation");
			using var observation = request.SaliencyResults?.FirstOrDefault ();
#endif
			Assert.That (observation, Is.Not.Null, "Saliency observation");
			using var pixelBuffer = observation?.PixelBuffer;
			Assert.That (pixelBuffer, Is.Not.Null, "Saliency map");
		}

		[Test]
		public void ForegroundInstanceMaskRevisions ()
		{
			TestRuntime.AssertXcodeVersion (15, 0);

			using var request = new VNGenerateForegroundInstanceMaskRequest (null);
			var revision = VNGenerateForegroundInstanceMaskRequest.DefaultRevision;
			var supported = VNGenerateForegroundInstanceMaskRequest.SupportedRevisions;
			Assert.That (request.Revision, Is.EqualTo (revision), "Initial revision");
			Assert.That (supported, Does.Contain (revision), "Default revision");
			Assert.That (supported, Does.Contain (VNGenerateForegroundInstanceMaskRequest.CurrentRevision), "Current revision");
			request.Revision = VNGenerateForegroundInstanceMaskRequestRevision.One;
			Assert.That (request.Revision, Is.EqualTo (VNGenerateForegroundInstanceMaskRequestRevision.One), "Set revision");
		}
	}
}
