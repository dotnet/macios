//
// Unit tests for CTFont
//
// Authors:
//	Sebastien Pouliot <sebastien@xamarin.com>
//
// Copyright 2015 Xamarin Inc. All rights reserved.
//

using System.Linq;

using CoreGraphics;
using CoreText;
#if MONOMAC
using AppKit;
#else
using UIKit;
#endif

namespace MonoTouchFixtures.CoreText {

	[TestFixture]
	[Preserve (AllMembers = true)]
	public class FontTest {

		[Test]
		public void CTFontCreateWithNameAndOptions ()
		{
			TestRuntime.AssertXcodeVersion (5, 0);

			using (var font = new CTFont ("HoeflerText-Regular", 10, default)) {
				Assert.That (font.Handle, Is.Not.EqualTo (IntPtr.Zero), "Handle");
				Assert.That (font.Matrix, Is.EqualTo (CGAffineTransform.MakeIdentity ()), "Default options");
				if (TestRuntime.CheckXcodeVersion (11, 0))
					Assert.That (font.HasTable (CTFontTable.ScalableVectorGraphics), Is.EqualTo (false), "HasTable");
			}
		}

		[Test]
		public void CTFontCreateWithFontDescriptorAndOptions ()
		{
			TestRuntime.AssertXcodeVersion (5, 0);

			CTFontDescriptorAttributes fda = new CTFontDescriptorAttributes () {
				FamilyName = "Courier",
				StyleName = "Bold",
				Size = 16.0f
			};
			using (var fd = new CTFontDescriptor (fda))
			using (var font = new CTFont (fd, 10, default)) {
				Assert.That (font.Handle, Is.Not.EqualTo (IntPtr.Zero), "Handle");
				Assert.That (font.Matrix, Is.EqualTo (CGAffineTransform.MakeIdentity ()), "Default options");
			}
		}

		[TestCase (false)]
		[TestCase (true)]
		public void CTFontCreateWithNameAndMatrix (bool withOptions)
		{
			var matrix = CGAffineTransform.MakeScale (2, 3);
			using var font = withOptions
				? new CTFont ("HoeflerText-Regular", 10, CGAffineTransform.MakeScale (2, 3), CTFontOptions.Default)
				: new CTFont ("HoeflerText-Regular", 10, CGAffineTransform.MakeScale (2, 3));
			using var refFont = withOptions
#if XAMCORE_5_0
				? new CTFont ("HoeflerText-Regular", 10, in matrix, CTFontOptions.Default)
				: new CTFont ("HoeflerText-Regular", 10, in matrix);
#else
				? new CTFont ("HoeflerText-Regular", 10, ref matrix, CTFontOptions.Default)
				: new CTFont ("HoeflerText-Regular", 10, ref matrix);
#endif
			Assert.That (font.Handle, Is.Not.EqualTo (IntPtr.Zero), "Handle");
			Assert.That (font.Matrix, Is.EqualTo (matrix), "Matrix");
			Assert.That (font.Matrix, Is.EqualTo (refFont.Matrix), "Ref Matrix");
			Assert.That (font.Size, Is.EqualTo (refFont.Size), "Size");
			Assert.That (font.PostScriptName, Is.EqualTo (refFont.PostScriptName), "PostScriptName");
			Assert.That (matrix, Is.EqualTo (CGAffineTransform.MakeScale (2, 3)), "Unchanged input");
		}

		[TestCase (false)]
		[TestCase (true)]
		public void CTFontCreateWithFontDescriptorAndMatrix (bool withOptions)
		{
			var matrix = CGAffineTransform.MakeScale (2, 3);
			using var descriptor = new CTFontDescriptor ("HoeflerText-Regular", 16);
			using var font = withOptions
				? new CTFont (descriptor, 10, CTFontOptions.Default, CGAffineTransform.MakeScale (2, 3))
				: new CTFont (descriptor, 10, CGAffineTransform.MakeScale (2, 3));
			using var refFont = withOptions
#if XAMCORE_5_0
				? new CTFont (descriptor, 10, CTFontOptions.Default, in matrix)
				: new CTFont (descriptor, 10, in matrix);
#else
				? new CTFont (descriptor, 10, CTFontOptions.Default, ref matrix)
				: new CTFont (descriptor, 10, ref matrix);
#endif
			Assert.That (font.Handle, Is.Not.EqualTo (IntPtr.Zero), "Handle");
			Assert.That (font.Matrix, Is.EqualTo (matrix), "Matrix");
			Assert.That (font.Matrix, Is.EqualTo (refFont.Matrix), "Ref Matrix");
			Assert.That (font.Size, Is.EqualTo (refFont.Size), "Size");
			Assert.That (font.PostScriptName, Is.EqualTo (refFont.PostScriptName), "PostScriptName");
			Assert.That (matrix, Is.EqualTo (CGAffineTransform.MakeScale (2, 3)), "Unchanged input");
			Assert.Throws<ArgumentNullException> (() => {
				using var invalidFont = withOptions
					? new CTFont ((CTFontDescriptor) null, 10, CTFontOptions.Default, matrix)
					: new CTFont ((CTFontDescriptor) null, 10, matrix);
			}, "Null descriptor");
		}

		[Test]
		public void MatrixInputs ()
		{
			using var font = new CTFont ("HoeflerText-Regular", 10);
			using var descriptor = new CTFontDescriptor ("HoeflerText-Regular", 10);
			var matrix = CGAffineTransform.MakeScale (2, 3);
			var expected = matrix;
			ushort [] glyphs = new ushort [1];
			Assert.That (font.GetGlyphsForCharacters (['A'], glyphs), Is.True, "Glyph");
#if XAMCORE_5_0
			using var withAttributes = font.WithAttributes (10, descriptor, in matrix);
			using var withTraits = font.WithSymbolicTraits (10, 0, 0, in matrix);
			using var withFamily = font.WithFamily (10, font.FamilyName, in matrix);
			using var path = font.GetPathForGlyph (glyphs [0], in matrix);
#else
			using var withAttributes = font.WithAttributes (10, descriptor, ref matrix);
			using var withTraits = font.WithSymbolicTraits (10, 0, 0, ref matrix);
			using var withFamily = font.WithFamily (10, font.FamilyName, ref matrix);
			using var path = font.GetPathForGlyph (glyphs [0], ref matrix);
#endif
			Assert.That (withAttributes, Is.Not.Null, "Attributes");
			Assert.That (withTraits, Is.Not.Null, "Traits");
			Assert.That (withFamily, Is.Not.Null, "Family");
			Assert.That (path, Is.Not.Null, "Path");
			Assert.That (withAttributes.Matrix, Is.EqualTo (expected), "Attributes matrix");
			Assert.That (withTraits.Matrix, Is.EqualTo (expected), "Traits matrix");
			Assert.That (withFamily.Matrix, Is.EqualTo (expected), "Family matrix");
			Assert.That (matrix, Is.EqualTo (expected), "Unchanged matrix");
		}

		[Test]
		public void GetCascadeList ()
		{
			TestRuntime.AssertXcodeVersion (5, 0);

			using (var font = new CTFont ("HoeflerText-Regular", 10, CTFontOptions.Default)) {
				Assert.That (font.GetDefaultCascadeList (null), Is.Not.Null, "null");
			}
		}

		[Test]
		public void GetLocalizedName ()
		{
			TestRuntime.AssertXcodeVersion (5, 0);

			using (var font = new CTFont ("HoeflerText-Regular", 10, CTFontOptions.Default)) {
				Assert.That (font.GetLocalizedName (CTFontNameKey.Copyright), Is.Not.Null, "1");

				// We need to check if we are using english as our main language since this is the known case
				// that the following code works. It fails with spanish for example but it is a false positive
				// because the localized name for this font Full option does not have a spanish representation
				var language = NSLocale.PreferredLanguages [0];
				if (language == "en") {
					string str;
					Assert.That (font.GetLocalizedName (CTFontNameKey.Full, out str), Is.Not.Null, "2");
					Assert.That (str, Is.Not.Null, "out str");
				}
			}
		}

		[Test]
		public void GetGlyphsForCharacters_35048 ()
		{
			using (var font = CreateAppleColorEmojiFont ())
			using (var ctfont = font.ToCTFont ((nfloat) 10.0)) {
				ushort [] gid = new ushort [2];
				Assert.That (ctfont.GetGlyphsForCharacters ("\ud83d\ude00".ToCharArray (), gid), Is.True, "GetGlyphsForCharacters");
				Assert.That (gid [0], Is.Not.EqualTo (0), "0");
				Assert.That (gid [1], Is.EqualTo (0), "1");
			}
		}

		[Test]
		public void CTFontCreateForString ()
		{
			TestRuntime.AssertXcodeVersion (5, 0);

			using (var f1 = new CTFont ("HoeflerText-Regular", 10, CTFontOptions.Default))
			using (var f2 = f1.ForString ("xamarin", new NSRange (0, 3))) {
				Assert.That (f2.Handle, Is.Not.EqualTo (IntPtr.Zero), "Handle");
			}
		}

		[Test]
		public void CTFontCreateForStringWithLanguage ()
		{
			TestRuntime.AssertXcodeVersion (11, 0);

			using (var f1 = new CTFont ("HoeflerText-Regular", 10, CTFontOptions.Default)) {
				using (var f2 = f1.ForString ("xamarin", new NSRange (0, 3), null))
					Assert.That (f2.Handle, Is.Not.EqualTo (IntPtr.Zero), "f2");
				using (var f3 = f1.ForString ("xamarin", new NSRange (0, 3), "FR"))
					Assert.That (f3.Handle, Is.Not.EqualTo (IntPtr.Zero), "f3");
			}
		}

		static CGFont CreateAppleColorEmojiFont ()
		{
			var font = CGFont.CreateWithFontName ("AppleColorEmoji");
			if (font is null)
				Assert.Ignore ("Unable to create the 'AppleColorEmoji' font.");
			return font;
		}

		[Test]
		public void CTFontCopyNameForGlyph ()
		{
			TestRuntime.AssertXcodeVersion (12, 0);

			using (var ctfont = new CTFont ("HoeflerText-Regular", 10, CTFontOptions.Default))
				Assert.That (ctfont.GetGlyphName ((ushort) 65), Is.EqualTo ("asciicircum"), "1");

			using (var font = CreateAppleColorEmojiFont ())
			using (var ctfont = font.ToCTFont ((nfloat) 10.0))
				Assert.That (ctfont.GetGlyphName ('\ud83d'), Is.Null, "2");
		}

		[Test]
		public void DrawImage ()
		{
			TestRuntime.AssertXcodeVersion (16, 0);

			using var font = new CTFont ("HoeflerText-Regular", 10, CTFontOptions.Default);
			using var provider = new AdaptiveImageProvider ();
			using var space = CGColorSpace.CreateDeviceRGB ();
			using var context = new CGBitmapContext (null, 10, 10, 8, 40, space, CGBitmapFlags.PremultipliedLast);
			font.DrawImage (provider, CGPoint.Empty, context);
			Assert.That (provider.Count, Is.EqualTo (1), "#Count");
		}

		[Test]
		public void GetTypographicBoundsForAdaptiveImageProvider ()
		{
			TestRuntime.AssertXcodeVersion (16, 0);

			using var font = new CTFont ("HoeflerText-Regular", 10, CTFontOptions.Default);
			using var provider = new AdaptiveImageProvider ();
			var bounds = font.GetTypographicBoundsForAdaptiveImageProvider (provider);
			var candidates = new object [] {
				new CGRect (0, -3.90625, 13, 16.40625),
				new CGRect (0, -3.90625, 35, 16.40625)
			};
			Assert.That (bounds, Is.AnyOf (candidates).Using<CGRect> ((x, y) => x == y), "Bounds");
			Assert.That (provider.Count, Is.EqualTo (0), "#Count");
		}

		[Test]
		public void GetAttribute ()
		{
			using (var font = new CTFont ("HoeflerText-Regular", 10, CTFontOptions.Default)) {
				using (var name = font.GetAttribute (CTFontDescriptorAttributeKey.Name)) {
					Assert.That (name, Is.Not.Null, "Name");
				}
			}
		}

		class AdaptiveImageProvider : NSObject, ICTAdaptiveImageProviding {
			public int Count;
			public CGImage? GetImage (CGSize proposedSize, nfloat scaleFactor, out CGPoint imageOffset, out CGSize imageSize)
			{
				imageOffset = default (CGPoint);
				imageSize = default (CGSize);
				Count++;
				return null;
			}
		}

		[Test]
		public void GetVariationAxes ()
		{
			using (var font = new CTFont ("HoeflerText-Regular", 10)) {
				var axes = font.GetVariationAxes ();
				Assert.That (axes, Is.Not.Null, "axes");
				// HoeflerText-Regular has no variation axes, so we expect an empty array
				Assert.That (axes.Length, Is.EqualTo (0), "Length");
			}
		}

		[Test]
		public void UIFontType_SystemFont ()
		{
			TestRuntime.AssertXcodeVersion (26, 4);
			using var font = new CTFont (CTFontUIFontType.System, 12, "en");
			Assert.That (font.UIFontType, Is.EqualTo (CTFontUIFontType.System), "System");
		}

		[Test]
		public void UIFontType_RegularFont ()
		{
			TestRuntime.AssertXcodeVersion (26, 4);
			using var font = new CTFont ("HoeflerText-Regular", 10);
			Assert.That (font.UIFontType, Is.EqualTo (CTFontUIFontType.None), "None");
		}
	}
}
