// 
// CTFontNameKey.cs: CTFont name specifier constants
//
// Authors: Mono Team
//          Rolf Bjarne Kvinge <rolf@xamarin.com>
//     
// Copyright 2009 Novell, Inc
// Copyright 2014 Xamarin Inc (http://www.xamarin.com)
//
// Permission is hereby granted, free of charge, to any person obtaining
// a copy of this software and associated documentation files (the
// "Software"), to deal in the Software without restriction, including
// without limitation the rights to use, copy, modify, merge, publish,
// distribute, sublicense, and/or sell copies of the Software, and to
// permit persons to whom the Software is furnished to do so, subject to
// the following conditions:
// 
// The above copyright notice and this permission notice shall be
// included in all copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
// EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
// MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND
// NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE
// LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION
// OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION
// WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
//

#nullable enable

namespace CoreText {

	// Utility enum for constant strings in ObjC
	/// <summary>Identifies which name or descriptive string to read with <see cref="CTFont.GetName(CTFontNameKey)" />.</summary>
	public enum CTFontNameKey {
		/// <summary>The copyright notice.</summary>
		Copyright,
		/// <summary>The font family name.</summary>
		Family,
		/// <summary>The subfamily name, such as Bold or Italic.</summary>
		SubFamily,
		/// <summary>The font's style name.</summary>
		Style,
		/// <summary>The font's unique-name string. Different fonts may share this name.</summary>
		Unique,
		/// <summary>The full font name, including style where applicable.</summary>
		Full,
		/// <summary>The font's version string.</summary>
		Version,
		/// <summary>The PostScript name.</summary>
		PostScript,
		/// <summary>The trademark notice.</summary>
		Trademark,
		/// <summary>The manufacturer's name.</summary>
		Manufacturer,
		/// <summary>The type designer's name.</summary>
		Designer,
		/// <summary>The font's descriptive text.</summary>
		Description,
		/// <summary>The font vendor's website URL.</summary>
		VendorUrl,
		/// <summary>The type designer's website URL.</summary>
		DesignerUrl,
		/// <summary>The license description.</summary>
		License,
		/// <summary>The URL with licensing information.</summary>
		LicenseUrl,
		/// <summary>Sample text supplied by the font to demonstrate its appearance.</summary>
		SampleText,
		/// <summary>The PostScript name for a CID-keyed font.</summary>
		PostscriptCid,
	}

	static partial class CTFontNameKeyId {
		public static NSString? ToId (CTFontNameKey key)
		{
			switch (key) {
			case CTFontNameKey.Copyright: return Copyright;
			case CTFontNameKey.Family: return Family;
			case CTFontNameKey.SubFamily: return SubFamily;
			case CTFontNameKey.Style: return Style;
			case CTFontNameKey.Unique: return Unique;
			case CTFontNameKey.Full: return Full;
			case CTFontNameKey.Version: return Version;
			case CTFontNameKey.PostScript: return PostScript;
			case CTFontNameKey.Trademark: return Trademark;
			case CTFontNameKey.Manufacturer: return Manufacturer;
			case CTFontNameKey.Designer: return Designer;
			case CTFontNameKey.Description: return Description;
			case CTFontNameKey.VendorUrl: return VendorUrl;
			case CTFontNameKey.DesignerUrl: return DesignerUrl;
			case CTFontNameKey.License: return License;
			case CTFontNameKey.LicenseUrl: return LicenseUrl;
			case CTFontNameKey.SampleText: return SampleText;
			case CTFontNameKey.PostscriptCid: return PostscriptCid;
			}
			throw new NotSupportedException ("Invalid CTFontNameKey value: " + key);
		}

		public static CTFontNameKey ToFontNameKey (NSString key)
		{
			if (key is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (key));

			if (key == Copyright) return CTFontNameKey.Copyright;
			if (key == Family) return CTFontNameKey.Family;
			if (key == SubFamily) return CTFontNameKey.SubFamily;
			if (key == Style) return CTFontNameKey.Style;
			if (key == Unique) return CTFontNameKey.Unique;
			if (key == Full) return CTFontNameKey.Full;
			if (key == Version) return CTFontNameKey.Version;
			if (key == PostScript) return CTFontNameKey.PostScript;
			if (key == Trademark) return CTFontNameKey.Trademark;
			if (key == Manufacturer) return CTFontNameKey.Manufacturer;
			if (key == Designer) return CTFontNameKey.Designer;
			if (key == Description) return CTFontNameKey.Description;
			if (key == VendorUrl) return CTFontNameKey.VendorUrl;
			if (key == DesignerUrl) return CTFontNameKey.DesignerUrl;
			if (key == License) return CTFontNameKey.License;
			if (key == LicenseUrl) return CTFontNameKey.LicenseUrl;
			if (key == SampleText) return CTFontNameKey.SampleText;
			if (key == PostscriptCid) return CTFontNameKey.PostscriptCid;
			throw new NotSupportedException ("Invalid CTFontNameKeyId value: " + key);
		}
	}
}
