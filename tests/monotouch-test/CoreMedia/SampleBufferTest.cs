//
// Unit tests for CMSampleBuffer
//
// Authors:
//	Marek Safar (marek.safar@gmail.com)
//
// Copyright 2012 Xamarin Inc. All rights reserved.
//
#if !__TVOS__
using EventKit;
#endif
using CoreVideo;
using CoreMedia;
using Xamarin.Utils;

namespace MonoTouchFixtures.CoreMedia {

	[TestFixture]
	[Preserve (AllMembers = true)]
	public class SampleBufferTest {
#if !MONOMAC
		[TestCase (LensStabilizationStatus.None)]
		[TestCase (LensStabilizationStatus.Active)]
		[TestCase (LensStabilizationStatus.OutOfRange)]
		[TestCase (LensStabilizationStatus.Unavailable)]
		[TestCase (LensStabilizationStatus.Off)]
		public void LensStabilizationStatusRoundTrip (LensStabilizationStatus status)
		{
			var settings = new CMSampleBufferAttachmentSettings ();
			settings.StillImageLensStabilizationStatus = LensStabilizationStatus.Active;
			settings.StillImageLensStabilizationStatus = status;
			Assert.That (settings.StillImageLensStabilizationStatus, Is.EqualTo (status), "Status");
			Assert.That (settings.Dictionary.Count, Is.EqualTo (status == LensStabilizationStatus.None ? (nuint) 0 : (nuint) 1), "Key count");
		}

		[Test]
		public void InvalidLensStabilizationStatus ()
		{
			var settings = new CMSampleBufferAttachmentSettings ();
			Assert.Throws<ArgumentOutOfRangeException> (() => settings.StillImageLensStabilizationStatus = (LensStabilizationStatus) int.MaxValue);
			Assert.That (settings.Dictionary.Count, Is.EqualTo ((nuint) 0), "Unchanged dictionary");
		}
#endif

		[Test]
		public void CreateForImageBuffer ([Values] bool useReadonly)
		{
			using var pixelBuffer = new CVPixelBuffer (20, 10, CVPixelFormatType.CV24RGB);

			CMFormatDescriptionError fde;
			using var desc = CMVideoFormatDescription.CreateForImageBuffer (pixelBuffer, out fde);
			Assert.That (fde, Is.EqualTo (CMFormatDescriptionError.None), "Format");

			var sampleTiming = new CMSampleTimingInfo {
				Duration = new CMTime (1, 30),
				PresentationTimeStamp = new CMTime (90, 30),
				DecodeTimeStamp = new CMTime (89, 30),
			};
			var expected = sampleTiming;

			CMSampleBufferError sbe;
			using var sb = useReadonly
				? CMSampleBuffer.CreateForImageBuffer (pixelBuffer, true, desc, in sampleTiming, out sbe)
				: CMSampleBuffer.CreateForImageBuffer (pixelBuffer, true, desc, sampleTiming, out sbe);
			Assert.That (sb, Is.Not.Null, "#1");
			Assert.That (sbe, Is.EqualTo (CMSampleBufferError.None), "#2");
			Assert.That (sb.Duration, Is.EqualTo (expected.Duration), "Duration");
			Assert.That (sb.PresentationTimeStamp, Is.EqualTo (expected.PresentationTimeStamp), "PresentationTimeStamp");
			Assert.That (sb.DecodeTimeStamp, Is.EqualTo (expected.DecodeTimeStamp), "DecodeTimeStamp");
			Assert.That (sampleTiming, Is.EqualTo (expected), "Input");
		}

		[Test]
		public void CreateReadyWithPacketDescriptions ()
		{
			TestRuntime.AssertSystemVersion (ApplePlatform.iOS, 8, 0, throwIfOtherPlatform: false);
			TestRuntime.AssertSystemVersion (ApplePlatform.MacOSX, 10, 10, throwIfOtherPlatform: false);

			CMBlockBufferError bbe;
			using (var bb = CMBlockBuffer.CreateEmpty (0, CMBlockBufferFlags.AlwaysCopyData, out bbe)) {
				CMFormatDescriptionError fde;
				using (var fd = CMFormatDescription.Create (CMMediaType.ClosedCaption, (uint) CMClosedCaptionFormatType.CEA608, out fde)) {
					CMSampleBufferError sbe;
					using (var sb = CMSampleBuffer.CreateReadyWithPacketDescriptions (bb, fd, 1, CMTime.Indefinite, null, out sbe)) {
						Assert.That (sb, Is.Null, "CMSampleBuffer");
						// the `null` does not match format description (but I lack a better test, at least it's callable)
						Assert.That (sbe, Is.EqualTo (CMSampleBufferError.RequiredParameterMissing), "CMSampleBufferError");
					}
				}
			}
		}

		[Test]
		public void CreateReady ()
		{
			TestRuntime.AssertSystemVersion (ApplePlatform.iOS, 8, 0, throwIfOtherPlatform: false);
			TestRuntime.AssertSystemVersion (ApplePlatform.MacOSX, 10, 10, throwIfOtherPlatform: false);

			CMBlockBufferError bbe;
			using (var bb = CMBlockBuffer.CreateEmpty (0, CMBlockBufferFlags.AlwaysCopyData, out bbe)) {
				CMSampleBufferError sbe;
				using (var sb = CMSampleBuffer.CreateReady (bb, null, 0, null, null, out sbe)) {
					Assert.That (sb.Handle, Is.Not.EqualTo (IntPtr.Zero), "CMSampleBuffer");
					Assert.That (sbe, Is.EqualTo (CMSampleBufferError.None), "CMSampleBufferError");
				}
			}
		}

		[Test]
		public void CreateReadyWithImageBuffer ()
		{
			TestRuntime.AssertSystemVersion (ApplePlatform.iOS, 8, 0, throwIfOtherPlatform: false);
			TestRuntime.AssertSystemVersion (ApplePlatform.MacOSX, 10, 10, throwIfOtherPlatform: false);

			CMFormatDescriptionError fde;
			using (var pixelBuffer = new CVPixelBuffer (20, 10, CVPixelFormatType.CV24RGB))
			using (var desc = CMVideoFormatDescription.CreateForImageBuffer (pixelBuffer, out fde)) {
				CMSampleBufferError sbe;
				var sti = new CMSampleTimingInfo {
					Duration = new CMTime (1, 30),
					PresentationTimeStamp = new CMTime (90, 30),
					DecodeTimeStamp = new CMTime (89, 30),
				};
				var expected = sti;
#if XAMCORE_5_0
				using (var sb = CMSampleBuffer.CreateReadyWithImageBuffer (pixelBuffer, desc, in sti, out sbe)) {
#else
				using (var sb = CMSampleBuffer.CreateReadyWithImageBuffer (pixelBuffer, desc, ref sti, out sbe)) {
#endif
					Assert.That (sb.Handle, Is.Not.EqualTo (IntPtr.Zero), "CMSampleBuffer");
					Assert.That (sbe, Is.EqualTo (CMSampleBufferError.None), "CMSampleBufferError");
					Assert.That (sb.Duration, Is.EqualTo (expected.Duration), "Duration");
					Assert.That (sb.PresentationTimeStamp, Is.EqualTo (expected.PresentationTimeStamp), "PresentationTimeStamp");
					Assert.That (sb.DecodeTimeStamp, Is.EqualTo (expected.DecodeTimeStamp), "DecodeTimeStamp");
					Assert.That (sti, Is.EqualTo (expected), "Input");
				}
			}
		}

		[Test]
		public void SetInvalidateCallback_Replace ()
		{
			using (var pixelBuffer = new CVPixelBuffer (20, 10, CVPixelFormatType.CV24RGB)) {
				CMFormatDescriptionError fde;
				using (var desc = CMVideoFormatDescription.CreateForImageBuffer (pixelBuffer, out fde)) {
					var sampleTiming = new CMSampleTimingInfo ();
					CMSampleBufferError sbe;
					using (var sb = CMSampleBuffer.CreateForImageBuffer (pixelBuffer, true, desc, sampleTiming, out sbe)) {
						int i = 0;
						var result = sb.SetInvalidateCallback (delegate (CMSampleBuffer buffer)
						{
							i++;
						});

						// we cannot replace the (native) callback without getting an error (so we should not replace
						// the managed one either, that would be confusing and make it hard to port code)
						result = sb.SetInvalidateCallback (delegate (CMSampleBuffer buffer)
						{
							i--;
							Assert.That (sb, Is.SameAs (buffer), "same");
						});
						Assert.That (result, Is.EqualTo (CMSampleBufferError.RequiredParameterMissing), "RequiredParameterMissing");

						sb.Invalidate ();
						Assert.That (i, Is.EqualTo (1), "1");
					}
				}
			}
		}

		[Test]
		public void SetInvalidateCallback ()
		{
			using (var pixelBuffer = new CVPixelBuffer (20, 10, CVPixelFormatType.CV24RGB)) {
				CMFormatDescriptionError fde;
				using (var desc = CMVideoFormatDescription.CreateForImageBuffer (pixelBuffer, out fde)) {
					var sampleTiming = new CMSampleTimingInfo ();
					CMSampleBufferError sbe;
					using (var sb = CMSampleBuffer.CreateForImageBuffer (pixelBuffer, true, desc, sampleTiming, out sbe)) {
						int i = 0;
						var result = sb.SetInvalidateCallback (delegate (CMSampleBuffer buffer)
						{
							i++;
							Assert.That (sb, Is.SameAs (buffer), "same");
						});
						Assert.That (result, Is.EqualTo (CMSampleBufferError.None), "SetInvalidateCallback/None");

						result = (CMSampleBufferError) sb.Invalidate ();
						Assert.That (result, Is.EqualTo (CMSampleBufferError.None), "Invalidate/None");
						Assert.That (i, Is.EqualTo (1), "1");

						// a second call to Invalidate returns Invalidated
						result = (CMSampleBufferError) sb.Invalidate ();
						Assert.That (result, Is.EqualTo (CMSampleBufferError.Invalidated), "Invalidated");
					}
				}
			}
		}

		[Test]
		public void SetInvalidateCallback_Null ()
		{
			using (var pixelBuffer = new CVPixelBuffer (20, 10, CVPixelFormatType.CV24RGB)) {
				CMFormatDescriptionError fde;
				using (var desc = CMVideoFormatDescription.CreateForImageBuffer (pixelBuffer, out fde)) {
					var sampleTiming = new CMSampleTimingInfo ();
					CMSampleBufferError sbe;
					using (var sb = CMSampleBuffer.CreateForImageBuffer (pixelBuffer, true, desc, sampleTiming, out sbe)) {
						// ignore `null`, i.e. no crash
						Assert.That (sb.SetInvalidateCallback (null), Is.EqualTo (CMSampleBufferError.None), "null");

						int i = 0;
						var result = sb.SetInvalidateCallback (delegate (CMSampleBuffer buffer)
						{
							i++;
							Assert.That (sb, Is.SameAs (buffer), "same");
						});
						Assert.That (result, Is.EqualTo (CMSampleBufferError.None), "SetInvalidateCallback/None");

						// we can reset (nullify) the callback
						Assert.That (sb.SetInvalidateCallback (null), Is.EqualTo (CMSampleBufferError.None), "null-2");

						result = (CMSampleBufferError) sb.Invalidate ();
						Assert.That (result, Is.EqualTo (CMSampleBufferError.None), "Invalidate/None");
						Assert.That (i, Is.EqualTo (0), "0");
					}
				}
			}
		}

		[Test]
		public void CallForEachSample ()
		{
			using (var pixelBuffer = new CVPixelBuffer (20, 10, CVPixelFormatType.CV24RGB)) {
				CMFormatDescriptionError fde;
				using (var desc = CMVideoFormatDescription.CreateForImageBuffer (pixelBuffer, out fde)) {
					var sampleTiming = new CMSampleTimingInfo ();
					CMSampleBufferError sbe;
					using (var sb = CMSampleBuffer.CreateForImageBuffer (pixelBuffer, true, desc, sampleTiming, out sbe)) {
						int i = 0;
						var result = sb.CallForEachSample (delegate (CMSampleBuffer buffer, int index)
						{
							i++;
							Assert.That (sb, Is.SameAs (buffer), "same-1");
							return CMSampleBufferError.CannotSubdivide;
						});
						Assert.That (result, Is.EqualTo (CMSampleBufferError.CannotSubdivide), "custom error");
						Assert.That (i, Is.EqualTo (1), "1");

						Assert.Throws<ArgumentNullException> (delegate
						{
							sb.CallForEachSample (null);
						}, "null");
					}
				}
			}
		}
	}
}
