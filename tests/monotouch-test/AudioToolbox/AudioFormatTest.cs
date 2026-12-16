//
// Unit tests for AudioFormat
//
// Authors:
//	Marek Safar (marek.safar@gmail.com)
//
// Copyright 2012 Xamarin Inc. All rights reserved.
//

using AudioToolbox;

namespace MonoTouchFixtures.AudioToolbox {

	[TestFixture]
	[Preserve (AllMembers = true)]
	public class AudioFormatTest {
		[TestCase (0)]
		[TestCase (1)]
		public void GetFirstPlayableFormatTooShort (int length)
		{
			var exception = Assert.Throws<ArgumentOutOfRangeException> (() => AudioFormat.GetFirstPlayableFormat (new AudioFormat [length]));
			Assert.That (exception.ParamName, Is.EqualTo ("formatList"), "ParamName");
		}

		[Test]
		public void GetFirstPlayableFormat ()
		{
			var asbd = new AudioStreamBasicDescription (AudioFormatType.MPEG4AAC);
			AudioStreamBasicDescription.GetFormatInfo (ref asbd);

			var ofl = asbd.GetOutputFormatList ();

			Assert.That (AudioFormat.GetFirstPlayableFormat (ofl), Is.Not.Null);
		}
	}
}
