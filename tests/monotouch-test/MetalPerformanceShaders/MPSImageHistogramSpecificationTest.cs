// Copyright 2017 Microsoft Inc. All rights reserved.

using System.Numerics;
using Metal;
using MetalPerformanceShaders;

namespace MonoTouchFixtures.MetalPerformanceShaders {

	[TestFixture]
	[Preserve (AllMembers = true)]
	public class MPSImageHistogramSpecificationTest {
		IMTLDevice device;

		[OneTimeSetUp]
		public void Metal ()
		{
#if !MONOMAC && !__MACCATALYST__
			TestRuntime.AssertXcodeVersion (7, 0);

			if (Runtime.Arch == Arch.SIMULATOR)
				Assert.Inconclusive ("Metal Performance Shaders is not supported in the simulator");
#else
			TestRuntime.AssertXcodeVersion (9, 0);
			TestRuntime.AssertNotVirtualMachine ();
#endif

			device = MTLDevice.SystemDefault;
			// some older hardware won't have a default
			if (device is null || !MPSKernel.Supports (device))
				Assert.Inconclusive ("Metal is not supported");
		}

		[TestCase (false)]
		[TestCase (true)]
		public void Constructors (bool histogramForAlpha)
		{
			var info = new MPSImageHistogramInfo {
				NumberOfHistogramEntries = 256,
				HistogramForAlpha = histogramForAlpha,
				MinPixelValue = new Vector4 (0.1f, 0.2f, 0.3f, 0.4f),
				MaxPixelValue = new Vector4 (0.6f, 0.7f, 0.8f, 0.9f),
			};
			using (var obj = new MPSImageHistogramSpecification (MTLDevice.SystemDefault, ref info)) {
				var rv = obj.HistogramInfo;
				Asserts.AreEqual (info, rv, "HistogramForAlpha");
			}
		}
	}
}
