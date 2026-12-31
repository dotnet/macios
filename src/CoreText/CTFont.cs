// 
// CTFont.cs: Implements the managed CTFont
//
// Authors: Mono Team
//          Marek Safar (marek.safar@gmail.com)
//          Rolf Bjarne Kvinge <rolf@xamarin.com>
//     
// Copyright 2010 Novell, Inc
// Copyright 2011 - 2014 Xamarin Inc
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

using System.Collections.Generic;
using System.Runtime.CompilerServices;

using CoreFoundation;
using CoreGraphics;

using CGGlyph = System.UInt16;

namespace CoreText {

	/// <summary>Options used when creating new instances of the <see cref="CoreText.CTFont" /> class.</summary>
	[Flags]
	[Native]
	// defined as CFOptionFlags (unsigned long [long] = nuint) - /System/Library/Frameworks/CoreText.framework/Headers/CTFont.h
	public enum CTFontOptions : ulong {
		/// <summary>Use the default options.</summary>
		Default = 0,
		/// <summary>Prevent automatic font activation. This option is only available on macOS.</summary>
		PreventAutoActivation = 1 << 0,
		/// <summary>Prevent automatic font download.</summary>
		[SupportedOSPlatform ("tvos16.0")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("ios16.0")]
		[SupportedOSPlatform ("maccatalyst")]
		PreventAutoDownload = 1 << 1,
		/// <summary>Prefer Apple system fonts when matching fonts.</summary>
		PreferSystemFont = 1 << 2,
	}

	// defined as uint32_t - /System/Library/Frameworks/CoreText.framework/Headers/CTFont.h
	/// <summary>An enumeration whose values specify the intended use of a font. Used with <see cref="CTFont.CTFont(CTFontUIFontType, nfloat, System.String)" />.</summary>
	public enum CTFontUIFontType : uint {
		/// <summary>No user interface font type.</summary>
		None = unchecked((uint) (-1)),
		/// <summary>The default font for user documents.</summary>
		User = 0,
		/// <summary>The default fixed-pitch font for user documents.</summary>
		UserFixedPitch = 1,
		/// <summary>The system font.</summary>
		System = 2,
		/// <summary>The emphasized (bold) system font.</summary>
		EmphasizedSystem = 3,
		/// <summary>The small system font.</summary>
		SmallSystem = 4,
		/// <summary>The small emphasized (bold) system font.</summary>
		SmallEmphasizedSystem = 5,
		/// <summary>The mini system font.</summary>
		MiniSystem = 6,
		/// <summary>The mini emphasized (bold) system font.</summary>
		MiniEmphasizedSystem = 7,
		/// <summary>The font for views, such as lists and tables.</summary>
		Views = 8,
		/// <summary>The default font for applications.</summary>
		Application = 9,
		/// <summary>The font for labels.</summary>
		Label = 10,
		/// <summary>The font for menu titles.</summary>
		MenuTitle = 11,
		/// <summary>The font for menu items.</summary>
		MenuItem = 12,
		/// <summary>The font for menu item marks, such as check marks.</summary>
		MenuItemMark = 13,
		/// <summary>The font for menu item command key equivalents.</summary>
		MenuItemCmdKey = 14,
		/// <summary>The font for window titles.</summary>
		WindowTitle = 15,
		/// <summary>The font for push buttons.</summary>
		PushButton = 16,
		/// <summary>The font for utility window titles.</summary>
		UtilityWindowTitle = 17,
		/// <summary>The font for alert headers.</summary>
		AlertHeader = 18,
		/// <summary>The font for system details.</summary>
		SystemDetail = 19,
		/// <summary>The emphasized (bold) font for system details.</summary>
		EmphasizedSystemDetail = 20,
		/// <summary>The font for toolbars.</summary>
		Toolbar = 21,
		/// <summary>The font for small toolbars.</summary>
		SmallToolbar = 22,
		/// <summary>The font for messages.</summary>
		Message = 23,
		/// <summary>The font for palettes.</summary>
		Palette = 24,
		/// <summary>The font for tooltips.</summary>
		ToolTip = 25,
		/// <summary>The font for the content of controls.</summary>
		ControlContent = 26,
	}

	// defined as uint32_t - /System/Library/Frameworks/CoreText.framework/Headers/CTFont.h
	/// <summary>An enumeration whose values represent tags for accessing font-table data.</summary>
	public enum CTFontTable : uint {
		/// <summary>The baseline data table (<c>BASE</c>).</summary>
		BaselineBASE = 0x42415345,  // 'BASE'
		/// <summary>The color bitmap data table (<c>CBDT</c>).</summary>
		ColorBitmapData = 0x43424454,  // 'CBDT'
		/// <summary>The color bitmap location data table (<c>CBLC</c>).</summary>
		ColorBitmapLocationData = 0x43424c43,  // 'CBLC'
		/// <summary>The Compact Font Format 1.0 table (<c>CFF </c>).</summary>
		PostscriptFontProgram = 0x43464620,  // 'CFF '
		/// <summary>The Compact Font Format 2.0 table (<c>CFF2</c>).</summary>
		CompactFontFormat2 = 0x43464632,  // 'CFF2'
		/// <summary>The color table (<c>COLR</c>).</summary>
		ColorTable = 0x434f4c52,  // 'COLR'
		/// <summary>The color palette table (<c>CPAL</c>).</summary>
		ColorPaletteTable = 0x4350414c,  // 'CPAL'
		/// <summary>The digital signature table (<c>DSIG</c>).</summary>
		DigitalSignature = 0x44534947,  // 'DSIG'
		/// <summary>The embedded bitmap data table (<c>EBDT</c>).</summary>
		EmbeddedBitmap = 0x45424454,  // 'EBDT'
		/// <summary>The embedded bitmap location data table (<c>EBLC</c>).</summary>
		EmbeddedBitmapLocation = 0x45424c43,  // 'EBLC'
		/// <summary>The embedded bitmap scaling data table (<c>EBSC</c>).</summary>
		EmbeddedBitmapScaling = 0x45425343,  // 'EBSC'
		/// <summary>The glyph definition data table (<c>GDEF</c>).</summary>
		GlyphDefinition = 0x47444546,  // 'GDEF'
		/// <summary>The glyph positioning data table (<c>GPOS</c>).</summary>
		GlyphPositioning = 0x47504f53,  // 'GPOS'
		/// <summary>The glyph substitution data table (<c>GSUB</c>).</summary>
		GlyphSubstitution = 0x47535542,  // 'GSUB'
		/// <summary>The horizontal metrics variations table (<c>HVAR</c>).</summary>
		HorizontalMetricsVariations = 0x48564152,  // 'HVAR'
		/// <summary>The justification data table (<c>JSTF</c>).</summary>
		JustificationJSTF = 0x4a535446,  // 'JSTF'
		/// <summary>The linear threshold data table (<c>LTSH</c>).</summary>
		LinearThreshold = 0x4c545348,  // 'LTSH'
		/// <summary>The math layout data table (<c>MATH</c>).</summary>
		MathLayoutData = 0x4d415448,  // 'MATH'
		/// <summary>The merge table (<c>MERG</c>).</summary>
		Merge = 0x4d455247,  // 'MERG'
		/// <summary>The metrics variations table (<c>MVAR</c>).</summary>
		MetricsVariations = 0x4d564152,  // 'MVAR'
		/// <summary>The OS/2 and Windows-specific metrics table (<c>OS/2</c>).</summary>
		WindowsSpecificMetrics = 0x4f532f32,  // 'OS2 '
		/// <summary>The PCL 5 data table (<c>PCLT</c>).</summary>
		Pcl5Data = 0x50434c54,  // 'PCLT'
		/// <summary>The vertical device metrics table (<c>VDMX</c>).</summary>
		VerticalDeviceMetrics = 0x56444d58,  // 'VDMX'
		/// <summary>The style attributes table (<c>STAT</c>).</summary>
		StyleAttributes = 0x53544154,  // 'STAT'
		/// <summary>The Scalable Vector Graphics table (<c>SVG </c>).</summary>
		ScalableVectorGraphics = 0x53564720,  // 'SVG '
		/// <summary>The vertical origin table (<c>VORG</c>).</summary>
		VerticalOrigin = 0x564f5247,  // 'VORG'
		/// <summary>The vertical metrics variations table (<c>VVAR</c>).</summary>
		VerticalMetricsVariations = 0x56564152,  // 'VVAR'
		/// <summary>The glyph reference table (<c>Zapf</c>).</summary>
		GlyphReference = 0x5a617066,  // 'Zapf'
		/// <summary>The accent attachment table (<c>acnt</c>).</summary>
		AccentAttachment = 0x61636e74,  // 'Acnt'
		/// <summary>The anchor points table (<c>ankr</c>).</summary>
		AnchorPoints = 0x616e6b72,  // 'ankr'
		/// <summary>The axis variations table (<c>avar</c>).</summary>
		AxisVariation = 0x61766172,  // 'Avar'
		/// <summary>The bitmap data table (<c>bdat</c>).</summary>
		BitmapData = 0x62646174,  // 'Bdat'
		/// <summary>The bitmap font header table (<c>bhed</c>).</summary>
		BitmapFontHeader = 0x62686564,  // 'Bhed'
		/// <summary>The bitmap location table (<c>bloc</c>).</summary>
		BitmapLocation = 0x626c6f63,  // 'Bloc'
		/// <summary>The baseline table (<c>bsln</c>).</summary>
		BaselineBsln = 0x62736c6e,  // 'Bsln'
		/// <summary>The character to glyph mapping table (<c>cmap</c>).</summary>
		CharacterToGlyphMapping = 0x636d6170,  // 'Cmap'
		/// <summary>The control value table variations table (<c>cvar</c>).</summary>
		ControlValueTableVariation = 0x63766172,  // 'Cvar'
		/// <summary>The control value table (<c>cvt </c>).</summary>
		ControlValueTable = 0x63767420,  // 'Cvt '
		/// <summary>The font descriptor table (<c>fdsc</c>).</summary>
		FontDescriptor = 0x66647363,  // 'Fdsc'
		/// <summary>The layout feature table (<c>feat</c>).</summary>
		LayoutFeature = 0x66656174,  // 'Feat'
		/// <summary>The font metrics table (<c>fmtx</c>).</summary>
		FontMetrics = 0x666d7478,  // 'Fmtx'
		/// <summary>The <c>FOND</c> and <c>NFNT</c> data table (<c>fond</c>).</summary>
		FondAndNfntData = 0x666f6e64,  // 'fond'
		/// <summary>The font program table (<c>fpgm</c>).</summary>
		FontProgram = 0x6670676d,  // 'Fpgm'
		/// <summary>The font variations table (<c>fvar</c>).</summary>
		FontVariation = 0x66766172,  // 'Fvar'
		/// <summary>The grid-fitting and scan-conversion table (<c>gasp</c>).</summary>
		GridFitting = 0x67617370,  // 'Gasp'
		/// <summary>The glyph data table (<c>glyf</c>).</summary>
		GlyphData = 0x676c7966,  // 'Glyf'
		/// <summary>The glyph variations table (<c>gvar</c>).</summary>
		GlyphVariation = 0x67766172,  // 'Gvar'
		/// <summary>The horizontal device metrics table (<c>hdmx</c>).</summary>
		HorizontalDeviceMetrics = 0x68646d78,  // 'Hdmx'
		/// <summary>The font header table (<c>head</c>).</summary>
		FontHeader = 0x68656164,  // 'Head'
		/// <summary>The horizontal header table (<c>hhea</c>).</summary>
		HorizontalHeader = 0x68686561,  // 'Hhea'
		/// <summary>The horizontal metrics table (<c>hmtx</c>).</summary>
		HorizontalMetrics = 0x686d7478,  // 'Hmtx'
		/// <summary>The horizontal style table (<c>hsty</c>).</summary>
		HorizontalStyle = 0x68737479,  // 'Hsty'
		/// <summary>The justification table (<c>just</c>).</summary>
		JustificationJust = 0x6a757374,  // 'Just'
		/// <summary>The kerning table (<c>kern</c>).</summary>
		Kerning = 0x6b65726e,  // 'Kern'
		/// <summary>The extended kerning table (<c>kerx</c>).</summary>
		ExtendedKerning = 0x6b657278,  // 'Kerx'
		/// <summary>The ligature caret table (<c>lcar</c>).</summary>
		LigatureCaret = 0x6c636172,  // 'Lcar'
		/// <summary>The index to location table (<c>loca</c>).</summary>
		IndexToLocation = 0x6c6f6361,  // 'Loca'
		/// <summary>The language tags table (<c>ltag</c>).</summary>
		LanguageTags = 0x6c746167,  // 'ltag'
		/// <summary>The maximum profile table (<c>maxp</c>).</summary>
		MaximumProfile = 0x6d617870,  // 'Maxp'
		/// <summary>The metadata table (<c>meta</c>).</summary>
		Metadata = 0x6d657461,  // 'meta'
		/// <summary>The glyph metamorphosis table (<c>mort</c>).</summary>
		Morph = 0x6d6f7274,  // 'Mort'
		/// <summary>The extended glyph metamorphosis table (<c>morx</c>).</summary>
		ExtendedMorph = 0x6d6f7278,  // 'Morx'
		/// <summary>The naming table (<c>name</c>).</summary>
		Name = 0x6e616d65,  // 'Name'
		/// <summary>The optical bounds table (<c>opbd</c>).</summary>
		OpticalBounds = 0x6f706264,  // 'Opbd'
		/// <summary>The PostScript information table (<c>post</c>).</summary>
		PostScriptInformation = 0x706f7374,  // 'Post'
		/// <summary>The control value table program (<c>prep</c>).</summary>
		ControlValueTableProgram = 0x70726570,  // 'Prep'
		/// <summary>The glyph properties table (<c>prop</c>).</summary>
		Properties = 0x70726f70,  // 'Prop'
		/// <summary>The bitmap data table (<c>sbit</c>).</summary>
		SBitmapData = 0x73626974,  // 'sbit'
		/// <summary>The standard bitmap graphics table (<c>sbix</c>).</summary>
		SExtendedBitmapData = 0x73626978,  // 'sbix'
		/// <summary>The tracking table (<c>trak</c>).</summary>
		Tracking = 0x7472616b,  // 'Trak'
		/// <summary>The vertical header table (<c>vhea</c>).</summary>
		VerticalHeader = 0x76686561,  // 'Vhea'
		/// <summary>The vertical metrics table (<c>vmtx</c>).</summary>
		VerticalMetrics = 0x766d7478,  // 'Vmtx'
		/// <summary>The cross-reference table (<c>xref</c>).</summary>
		CrossReference = 0x78726566,  // 'xref'
	}

	/// <summary>An enumeration whose values can be used as flags for options relating to font tables.</summary>
	[Flags]
	// defined as uint32_t - /System/Library/Frameworks/CoreText.framework/Headers/CTFont.h
	public enum CTFontTableOptions : uint {
		/// <summary>No options.</summary>
		None = 0,
		/// <summary>Exclude synthetic font table data. This option is no longer supported.</summary>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("maccatalyst")]
		[ObsoletedOSPlatform ("ios6.0")]
		[ObsoletedOSPlatform ("maccatalyst13.1")]
		[ObsoletedOSPlatform ("macos10.8")]
		[UnsupportedOSPlatform ("tvos")]
		ExcludeSynthetic = (1 << 0),
	}

	// anonymous and typeless native enum - /System/Library/Frameworks/CoreText.framework/Headers/SFNTLayoutTypes.h
	/// <summary>An enumeration whose values specify various types of font features.</summary>
	/// <seealso cref="CoreText.CTFontFeatures.FeatureGroup" />
	/// <seealso cref="CoreText.CTFontFeatureSettings.FeatureGroup" />
	public enum FontFeatureGroup {
		/// <summary>Turns all typographic features on or off.</summary>
		AllTypographicFeatures = 0,
		/// <summary>Ligature features, which combine multiple characters into a single glyph.</summary>
		Ligatures = 1,
		/// <summary>Cursive connection features, which control how glyphs connect in cursive scripts.</summary>
		CursiveConnection = 2,
		/// <summary>Letter case features. Use <see cref="LowerCase" /> or <see cref="UpperCase" /> instead.</summary>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
		[ObsoletedOSPlatform ("macos10.7")]
		[ObsoletedOSPlatform ("ios6.0")]
		[ObsoletedOSPlatform ("tvos")]
		[ObsoletedOSPlatform ("maccatalyst")]
		LetterCase = 3,
		/// <summary>Vertical substitution features, which substitute glyphs for vertical text.</summary>
		VerticalSubstitution = 4,
		/// <summary>Linguistic rearrangement features, which reorder glyphs for scripts that require it.</summary>
		LinguisticRearrangement = 5,
		/// <summary>Number spacing features, such as monospaced or proportional numbers.</summary>
		NumberSpacing = 6,
		/// <summary>Smart swash features, which substitute decorative swash glyphs in certain positions.</summary>
		SmartSwash = 8,
		/// <summary>Diacritics features, which control how diacritical marks are displayed.</summary>
		Diacritics = 9,
		/// <summary>Vertical position features, such as superscripts and subscripts.</summary>
		VerticalPosition = 10,
		/// <summary>Fraction features, which control how fractions are formed.</summary>
		Fractions = 11,
		/// <summary>Overlapping characters features, which prevent glyphs from overlapping.</summary>
		OverlappingCharacters = 13,
		/// <summary>Typographic extras features, such as smart quotes and dashes.</summary>
		TypographicExtras = 14,
		/// <summary>Mathematical extras features, such as mathematical symbols and Greek letters.</summary>
		MathematicalExtras = 15,
		/// <summary>Ornament set features, which select sets of decorative glyphs.</summary>
		OrnamentSets = 16,
		/// <summary>Character alternatives features, which select alternative glyphs for characters.</summary>
		CharacterAlternatives = 17,
		/// <summary>Design complexity features, which select glyphs with a different level of design complexity.</summary>
		DesignComplexity = 18,
		/// <summary>Style option features, such as display, engraved or titling styles.</summary>
		StyleOptions = 19,
		/// <summary>Character shape features, such as traditional or simplified forms for Chinese characters.</summary>
		CharacterShape = 20,
		/// <summary>Number case features, such as old-style or lining numbers.</summary>
		NumberCase = 21,
		/// <summary>Text spacing features, such as proportional, monospaced, half-width or third-width text.</summary>
		TextSpacing = 22,
		/// <summary>Transliteration features, which convert glyphs between writing systems, such as from hiragana to katakana.</summary>
		Transliteration = 23,
		/// <summary>Annotation features, such as circled or boxed glyphs.</summary>
		Annotation = 24,
		/// <summary>Kana spacing features, which control the width of kana glyphs.</summary>
		KanaSpacing = 25,
		/// <summary>Ideographic spacing features, which control the width of ideographic glyphs.</summary>
		IdeographicSpacing = 26,
		/// <summary>Unicode decomposition features, which control how decomposed Unicode characters are displayed.</summary>
		UnicodeDecomposition = 27,
		/// <summary>Ruby kana features, which select glyphs designed for ruby annotations.</summary>
		RubyKana = 28,
		/// <summary>CJK symbol alternatives features, which select alternative glyphs for CJK symbols.</summary>
		CJKSymbolAlternatives = 29,
		/// <summary>Ideographic alternatives features, which select alternative glyphs for ideographs.</summary>
		IdeographicAlternatives = 30,
		/// <summary>CJK vertical Roman placement features, which control how Roman glyphs are placed in vertical CJK text.</summary>
		CJKVerticalRomanPlacement = 31,
		/// <summary>Italic CJK Roman features, which select italic glyphs for Roman text in CJK fonts.</summary>
		ItalicCJKRoman = 32,
		/// <summary>Case-sensitive layout features, which adjust glyphs and spacing for uppercase text.</summary>
		CaseSensitiveLayout = 33,
		/// <summary>Alternate kana features, which select alternative glyphs for kana.</summary>
		AlternateKana = 34,
		/// <summary>Stylistic alternatives features, which select stylistic sets of alternative glyphs.</summary>
		StylisticAlternatives = 35,
		/// <summary>Contextual alternates features, which select alternative glyphs based on the surrounding characters.</summary>
		ContextualAlternates = 36,
		/// <summary>Lowercase features, such as small capitals for lowercase letters.</summary>
		LowerCase = 37,
		/// <summary>Uppercase features, such as small capitals for uppercase letters.</summary>
		UpperCase = 38,
		/// <summary>CJK Roman spacing features, which control the width of Roman glyphs in CJK fonts.</summary>
		CJKRomanSpacing = 103,
	}

	/// <summary>Encapsulates the features of a <see cref="CoreText.CTFont" />.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatures {

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatures ()
			: this (new NSMutableDictionary ())
		{
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatures (NSDictionary dictionary)
		{
			if (dictionary is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (dictionary));
			Dictionary = dictionary;
		}

		/// <summary>The NSDictionary that reflects the current values in the strongly typed CTFontFeatures.</summary>
		///         <value>
		///         </value>
		///         <remarks>
		///         </remarks>
		public NSDictionary Dictionary { get; private set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public string? Name {
			get { return Adapter.GetStringValue (Dictionary, CTFontFeatureKey.Name); }
			set { Adapter.SetValue (Dictionary, CTFontFeatureKey.Name, value); }
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public FontFeatureGroup FeatureGroup {
			get {
				var number = (NSNumber?) Dictionary [CTFontFeatureKey.Identifier];
				if (number is null)
					return default;
				return (FontFeatureGroup) (int) number;
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public bool Exclusive {
			get {
				return CFDictionary.GetBooleanValue (Dictionary,
						CTFontFeatureKey.Exclusive);
			}
			set {
				CFMutableDictionary.SetValue (Dictionary,
						CTFontFeatureKey.Exclusive,
						value);
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public IEnumerable<CTFontFeatureSelectors>? Selectors {
			get {
				return Adapter.GetNativeArray (Dictionary, CTFontFeatureKey.Selectors,
						d => CTFontFeatureSelectors.Create (FeatureGroup, Runtime.GetNSObject<NSDictionary> (d)!));
			}
			set {
				List<CTFontFeatureSelectors> v;
				if (value is null || (v = new List<CTFontFeatureSelectors> (value)).Count == 0) {
					Adapter.SetValue (Dictionary, CTFontFeatureKey.Selectors, (NSObject?) null);
					return;
				}
				Adapter.SetValue (Dictionary, CTFontFeatureKey.Selectors,
						NSArray.FromNSObjects ((IList<NSObject>) v.ConvertAll (e => (NSObject) e.Dictionary)));
			}
		}
	}

	/// <summary>Encapsulates a font feature-dictionary. </summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureSelectors {

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureSelectors ()
			: this (new NSMutableDictionary ())
		{
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureSelectors (NSDictionary dictionary)
		{
			if (dictionary is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (dictionary));
			Dictionary = dictionary;
		}

		internal static CTFontFeatureSelectors Create (FontFeatureGroup featureGroup, NSDictionary dictionary)
		{
			switch (featureGroup) {
			case FontFeatureGroup.AllTypographicFeatures:
				return new CTFontFeatureAllTypographicFeatures (dictionary);
			case FontFeatureGroup.Ligatures:
				return new CTFontFeatureLigatures (dictionary);
			case FontFeatureGroup.CursiveConnection:
				return new CTFontFeatureCursiveConnection (dictionary);
#pragma warning disable 618
#pragma warning disable CA1422 // This call site is reachable on: 'ios' 12.2 and later, 'maccatalyst' 12.2 and later, 'macOS/OSX' 12.0 and later, 'tvos' 12.2 and later. 'CTFontFeatureLetterCase' is obsoleted on: 'ios' 6.0 and later, 'maccatalyst' 6.0 and later, 'macOS/OSX' 10.7 and later.
			case FontFeatureGroup.LetterCase:
				return new CTFontFeatureLetterCase (dictionary);
#pragma warning restore CA1422
#pragma warning restore 618
			case FontFeatureGroup.VerticalSubstitution:
				return new CTFontFeatureVerticalSubstitutionConnection (dictionary);
			case FontFeatureGroup.LinguisticRearrangement:
				return new CTFontFeatureLinguisticRearrangementConnection (dictionary);
			case FontFeatureGroup.NumberSpacing:
				return new CTFontFeatureNumberSpacing (dictionary);
			case FontFeatureGroup.SmartSwash:
				return new CTFontFeatureSmartSwash (dictionary);
			case FontFeatureGroup.Diacritics:
				return new CTFontFeatureDiacritics (dictionary);
			case FontFeatureGroup.VerticalPosition:
				return new CTFontFeatureVerticalPosition (dictionary);
			case FontFeatureGroup.Fractions:
				return new CTFontFeatureFractions (dictionary);
			case FontFeatureGroup.OverlappingCharacters:
				return new CTFontFeatureOverlappingCharacters (dictionary);
			case FontFeatureGroup.TypographicExtras:
				return new CTFontFeatureTypographicExtras (dictionary);
			case FontFeatureGroup.MathematicalExtras:
				return new CTFontFeatureMathematicalExtras (dictionary);
			case FontFeatureGroup.OrnamentSets:
				return new CTFontFeatureOrnamentSets (dictionary);
			case FontFeatureGroup.CharacterAlternatives:
				return new CTFontFeatureCharacterAlternatives (dictionary);
			case FontFeatureGroup.DesignComplexity:
				return new CTFontFeatureDesignComplexity (dictionary);
			case FontFeatureGroup.StyleOptions:
				return new CTFontFeatureStyleOptions (dictionary);
			case FontFeatureGroup.CharacterShape:
				return new CTFontFeatureCharacterShape (dictionary);
			case FontFeatureGroup.NumberCase:
				return new CTFontFeatureNumberCase (dictionary);
			case FontFeatureGroup.TextSpacing:
				return new CTFontFeatureTextSpacing (dictionary);
			case FontFeatureGroup.Transliteration:
				return new CTFontFeatureTransliteration (dictionary);
			case FontFeatureGroup.Annotation:
				return new CTFontFeatureAnnotation (dictionary);
			case FontFeatureGroup.KanaSpacing:
				return new CTFontFeatureKanaSpacing (dictionary);
			case FontFeatureGroup.IdeographicSpacing:
				return new CTFontFeatureIdeographicSpacing (dictionary);
			case FontFeatureGroup.UnicodeDecomposition:
				return new CTFontFeatureUnicodeDecomposition (dictionary);
			case FontFeatureGroup.RubyKana:
				return new CTFontFeatureRubyKana (dictionary);
			case FontFeatureGroup.CJKSymbolAlternatives:
				return new CTFontFeatureCJKSymbolAlternatives (dictionary);
			case FontFeatureGroup.IdeographicAlternatives:
				return new CTFontFeatureIdeographicAlternatives (dictionary);
			case FontFeatureGroup.CJKVerticalRomanPlacement:
				return new CTFontFeatureCJKVerticalRomanPlacement (dictionary);
			case FontFeatureGroup.ItalicCJKRoman:
				return new CTFontFeatureItalicCJKRoman (dictionary);
			case FontFeatureGroup.CaseSensitiveLayout:
				return new CTFontFeatureCaseSensitiveLayout (dictionary);
			case FontFeatureGroup.AlternateKana:
				return new CTFontFeatureAlternateKana (dictionary);
			case FontFeatureGroup.StylisticAlternatives:
				return new CTFontFeatureStylisticAlternatives (dictionary);
			case FontFeatureGroup.ContextualAlternates:
				return new CTFontFeatureContextualAlternates (dictionary);
			case FontFeatureGroup.LowerCase:
				return new CTFontFeatureLowerCase (dictionary);
			case FontFeatureGroup.UpperCase:
				return new CTFontFeatureUpperCase (dictionary);
			case FontFeatureGroup.CJKRomanSpacing:
				return new CTFontFeatureCJKRomanSpacing (dictionary);
			default:
				return new CTFontFeatureSelectors (dictionary);
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public NSDictionary Dictionary { get; private set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		protected int FeatureWeak {
			get {
				var number = (NSNumber?) Dictionary [CTFontFeatureSelectorKey.Identifier];
				if (number is null)
					return default;
				return (int) number;
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public string? Name {
			get { return Adapter.GetStringValue (Dictionary, CTFontFeatureSelectorKey.Name); }
			set { Adapter.SetValue (Dictionary, CTFontFeatureSelectorKey.Name, value); }
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public bool Default {
			get {
				return CFDictionary.GetBooleanValue (Dictionary,
						CTFontFeatureSelectorKey.Default);
			}
			set {
				CFMutableDictionary.SetValue (Dictionary,
						CTFontFeatureSelectorKey.Default,
						value);
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public bool Setting {
			get {
				return CFDictionary.GetBooleanValue (Dictionary,
						CTFontFeatureSelectorKey.Setting);
			}
			set {
				CFMutableDictionary.SetValue (Dictionary,
						CTFontFeatureSelectorKey.Setting,
						value);
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that represents all type features.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureAllTypographicFeatures : CTFontFeatureSelectors {
		/// <summary>Controls whether the font's other typographic feature settings take effect.</summary>
		public enum Selector {
			/// <summary>Allows the font's other typographic feature settings to take effect.</summary>
			AllTypeFeaturesOn = 0,
			/// <summary>Suppresses the font's other typographic features regardless of their settings.</summary>
			AllTypeFeaturesOff = 1,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureAllTypographicFeatures (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe whether ligature features are on or off.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureLigatures : CTFontFeatureSelectors {
		/// <summary>Controls which kinds of ligature glyphs the font can substitute for character sequences.</summary>
		public enum Selector {
			/// <summary>Enables ligatures required by the script.</summary>
			RequiredLigaturesOn = 0,
			/// <summary>Disables ligatures required by the script.</summary>
			RequiredLigaturesOff = 1,
			/// <summary>Enables ligatures normally used in the script, such as the fi ligature in Latin text.</summary>
			CommonLigaturesOn = 2,
			/// <summary>Disables ligatures normally used in the script, such as the fi ligature in Latin text.</summary>
			CommonLigaturesOff = 3,
			/// <summary>Enables discretionary ligatures for less common letter combinations.</summary>
			RareLigaturesOn = 4,
			/// <summary>Disables discretionary ligatures for less common letter combinations.</summary>
			RareLigaturesOff = 5,
			/// <summary>Enables substitution of logo glyphs for character sequences.</summary>
			LogosOn = 6,
			/// <summary>Disables substitution of logo glyphs for character sequences.</summary>
			LogosOff = 7,
			/// <summary>Enables substitution of picture glyphs for words or syllables.</summary>
			RebusPicturesOn = 8,
			/// <summary>Disables substitution of picture glyphs for words or syllables.</summary>
			RebusPicturesOff = 9,
			/// <summary>Enables ligatures for diphthongs, such as the joined forms of A and E.</summary>
			DiphthongLigaturesOn = 10,
			/// <summary>Disables ligatures for diphthongs, such as the joined forms of A and E.</summary>
			DiphthongLigaturesOff = 11,
			/// <summary>Enables ligatures that arrange their components in a square the size of a single character.</summary>
			SquaredLigaturesOn = 12,
			/// <summary>Disables ligatures that arrange their components in a square the size of a single character.</summary>
			SquaredLigaturesOff = 13,
			/// <summary>Enables abbreviated forms of squared ligatures.</summary>
			AbbrevSquaredLigaturesOn = 14,
			/// <summary>Disables abbreviated forms of squared ligatures.</summary>
			AbbrevSquaredLigaturesOff = 15,
			/// <summary>Enables substitution of graphic symbols, such as emoji, for character sequences.</summary>
			SymbolLigaturesOn = 16,
			/// <summary>Disables substitution of graphic symbols, such as emoji, for character sequences.</summary>
			SymbolLigaturesOff = 17,
			/// <summary>Enables ligatures that depend on the surrounding text.</summary>
			ContextualLigaturesOn = 18,
			/// <summary>Disables ligatures that depend on the surrounding text.</summary>
			ContextualLigaturesOff = 19,
			/// <summary>Enables ligatures used in historical typography.</summary>
			HistoricalLigaturesOn = 20,
			/// <summary>Disables ligatures used in historical typography.</summary>
			HistoricalLigaturesOff = 21,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureLigatures (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to capitalization options such as initial capitalization.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	[ObsoletedOSPlatform ("macos10.7")]
	[ObsoletedOSPlatform ("ios6.0")]
	[ObsoletedOSPlatform ("tvos")]
	[ObsoletedOSPlatform ("maccatalyst")]
	public class CTFontFeatureLetterCase : CTFontFeatureSelectors {
		/// <summary>Selects letter-case glyphs without changing the underlying text.</summary>
		public enum Selector {
			/// <summary>Keeps each letter in its original case.</summary>
			UpperAndLowerCase = 0,
			/// <summary>Displays letters as capitals regardless of their original case.</summary>
			AllCaps = 1,
			/// <summary>Displays letters in lowercase regardless of their original case.</summary>
			AllLowerCase = 2,
			/// <summary>Displays lowercase letters as small capitals.</summary>
			SmallCaps = 3,
			/// <summary>Displays the first letter of each word as a capital and the rest in lowercase.</summary>
			InitialCaps = 4,
			/// <summary>Displays the first letter of each word as a capital and the rest as small capitals.</summary>
			InitialCapsAndSmallCaps = 5,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureLetterCase (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to the connection of cursive letters.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureCursiveConnection : CTFontFeatureSelectors {
		/// <summary>Selects how neighboring letters join in cursive scripts.</summary>
		public enum Selector {
			/// <summary>Uses glyphs that do not join their neighbors.</summary>
			Unconnected = 0,
			/// <summary>Uses predesigned joining forms without choosing them based on neighboring letters.</summary>
			PartiallyConnected = 1,
			/// <summary>Chooses joining forms based on the surrounding letters.</summary>
			Cursive = 2,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureCursiveConnection (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to vertical substitution.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureVerticalSubstitutionConnection : CTFontFeatureSelectors {
		/// <summary>Controls glyph substitutions for vertically laid out text.</summary>
		public enum Selector {
			/// <summary>Enables substitution of glyph forms designed for vertical text.</summary>
			SubstituteVerticalFormsOn = 0,
			/// <summary>Disables substitution of glyph forms designed for vertical text.</summary>
			SubstituteVerticalFormsOff = 1,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureVerticalSubstitutionConnection (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe whether linguistic rearrangement is on or off.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureLinguisticRearrangementConnection : CTFontFeatureSelectors {
		/// <summary>Controls glyph reordering required by a script, independently of bidirectional text ordering.</summary>
		public enum Selector {
			/// <summary>Enables script-specific glyph reordering, such as repositioning vowel signs in South Asian scripts.</summary>
			LinguisticRearrangementOn = 0,
			/// <summary>Disables script-specific glyph reordering, such as repositioning vowel signs in South Asian scripts.</summary>
			LinguisticRearrangementOff = 1,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureLinguisticRearrangementConnection (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to spacing of numbers.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureNumberSpacing : CTFontFeatureSelectors {
		/// <summary>Selects how much horizontal space digit glyphs occupy.</summary>
		public enum Selector {
			/// <summary>Gives each digit the same width so columns of numbers can line up.</summary>
			MonospacedNumbers = 0,
			/// <summary>Lets digit widths vary with their glyph shapes.</summary>
			ProportionalNumbers = 1,
			/// <summary>Uses narrow digit forms designed for third-width spacing.</summary>
			ThirdWidthNumbers = 2,
			/// <summary>Uses narrow digit forms designed for quarter-width spacing.</summary>
			QuarterWidthNumbers = 3,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureNumberSpacing (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to smart swashes.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureSmartSwash : CTFontFeatureSelectors {
		/// <summary>Controls decorative glyph variants based on their position in a word or line.</summary>
		public enum Selector {
			/// <summary>Enables decorative forms at the start of words.</summary>
			WordInitialSwashesOn = 0,
			/// <summary>Disables decorative forms at the start of words.</summary>
			WordInitialSwashesOff = 1,
			/// <summary>Enables decorative forms at the end of words.</summary>
			WordFinalSwashesOn = 2,
			/// <summary>Disables decorative forms at the end of words.</summary>
			WordFinalSwashesOff = 3,
			/// <summary>Requests decorative forms at the start of lines. Core Text does not support this selector.</summary>
			LineInitialSwashesOn = 4,
			/// <summary>Requests that decorative forms at the start of lines be disabled. Core Text does not support this selector.</summary>
			LineInitialSwashesOff = 5,
			/// <summary>Requests decorative forms at the end of lines. Core Text does not support this selector.</summary>
			LineFinalSwashesOn = 6,
			/// <summary>Requests that decorative forms at the end of lines be disabled. Core Text does not support this selector.</summary>
			LineFinalSwashesOff = 7,
			/// <summary>Enables decorative forms at the start or in the middle of words.</summary>
			NonFinalSwashesOn = 8,
			/// <summary>Disables decorative forms at the start or in the middle of words.</summary>
			NonFinalSwashesOff = 9,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureSmartSwash (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to the visibility and composition of diacritical marks.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureDiacritics : CTFontFeatureSelectors {
		/// <summary>Selects how diacritic marks are displayed relative to their base glyphs.</summary>
		public enum Selector {
			/// <summary>Displays diacritics in their usual positions on the base glyphs.</summary>
			ShowDiacritics = 0,
			/// <summary>Omits diacritics from the display without changing the text.</summary>
			HideDiacritics = 1,
			/// <summary>Displays diacritics inline as separate glyphs instead of attaching them to their bases.</summary>
			DecomposeDiacritics = 2,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureDiacritics (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to vertical positioning.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureVerticalPosition : CTFontFeatureSelectors {
		/// <summary>Selects normal, raised, or lowered glyph forms relative to the baseline.</summary>
		public enum Selector {
			/// <summary>Uses the normal glyph forms without vertical displacement.</summary>
			NormalPosition = 0,
			/// <summary>Uses the font's raised glyph forms where available.</summary>
			Superiors = 1,
			/// <summary>Uses the font's lowered glyph forms where available.</summary>
			Inferiors = 2,
			/// <summary>Uses raised glyph forms for letters in ordinal expressions where appropriate.</summary>
			Ordinals = 3,
			/// <summary>Uses lowered glyph forms designed for technical notation, such as subscripts in chemical formulas.</summary>
			ScientificInferiors = 4,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureVerticalPosition (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to how fractions should be displayed.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureFractions : CTFontFeatureSelectors {
		/// <summary>Selects whether and how the font displays fraction glyphs.</summary>
		public enum Selector {
			/// <summary>Leaves fraction sequences as ordinary text.</summary>
			NoFractions = 0,
			/// <summary>Uses built-in fraction glyphs with the numerator above the denominator.</summary>
			VerticalFractions = 1,
			/// <summary>Builds diagonal fractions from raised and lowered glyphs or dedicated numerator and denominator forms.</summary>
			DiagonalFractions = 2,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureFractions (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that allow or disallow characters to overlap.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureOverlappingCharacters : CTFontFeatureSelectors {
		/// <summary>Controls whether the font prevents neighboring glyphs from overlapping.</summary>
		public enum Selector {
			/// <summary>Enables the font's overlap prevention.</summary>
			PreventOverlapOn = 0,
			/// <summary>Disables the font's overlap prevention.</summary>
			PreventOverlapOff = 1,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureOverlappingCharacters (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to typographic extras such as interrobangs, conversion of dashes to em- or en-dashes, etc..</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureTypographicExtras : CTFontFeatureSelectors {
		/// <summary>Controls optional glyph substitutions for punctuation and digits.</summary>
		public enum Selector {
			/// <summary>Displays two adjacent hyphens as an em dash.</summary>
			HyphensToEmDashOn = 0,
			/// <summary>Disables the substitution of an em dash for two adjacent hyphens.</summary>
			HyphensToEmDashOff = 1,
			/// <summary>Displays a hyphen between digits or between spaces as an en dash.</summary>
			HyphenToEnDashOn = 2,
			/// <summary>Disables the contextual substitution of an en dash for a hyphen.</summary>
			HyphenToEnDashOff = 3,
			/// <summary>Requests the unslashed zero glyph when the font provides one.</summary>
			SlashedZeroOn = 4,
			/// <summary>Stops requesting an unslashed zero, allowing the font to use its default zero glyph.</summary>
			SlashedZeroOff = 5,
			/// <summary>Displays adjacent question and exclamation marks as a single interrobang glyph.</summary>
			FormInterrobangOn = 6,
			/// <summary>Disables the substitution of an interrobang for adjacent question and exclamation marks.</summary>
			FormInterrobangOff = 7,
			/// <summary>Displays straight quotation marks as opening or closing curly quotes according to context.</summary>
			SmartQuotesOn = 8,
			/// <summary>Disables the contextual substitution of curly quotes for straight quotes.</summary>
			SmartQuotesOff = 9,
			/// <summary>Displays three consecutive periods as a single ellipsis glyph.</summary>
			PeriodsToEllipsisOn = 10,
			/// <summary>Disables the substitution of an ellipsis for three consecutive periods.</summary>
			PeriodsToEllipsisOff = 11,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureTypographicExtras (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to mathematical formulae.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureMathematicalExtras : CTFontFeatureSelectors {
		/// <summary>Controls optional glyph substitutions for mathematical notation.</summary>
		public enum Selector {
			/// <summary>Enables substitution of a minus sign for a hyphen between digits or between spaces.</summary>
			HyphenToMinusOn = 0,
			/// <summary>Disables substitution of a minus sign for a hyphen between digits or between spaces.</summary>
			HyphenToMinusOff = 1,
			/// <summary>Enables substitution of a multiplication sign for an asterisk surrounded by spaces.</summary>
			AsteriskToMultiplyOn = 2,
			/// <summary>Disables substitution of a multiplication sign for an asterisk surrounded by spaces.</summary>
			AsteriskToMultiplyOff = 3,
			/// <summary>Enables substitution of a division sign for a slash surrounded by spaces.</summary>
			SlashToDivideOn = 4,
			/// <summary>Disables substitution of a division sign for a slash surrounded by spaces.</summary>
			SlashToDivideOff = 5,
			/// <summary>Enables substitution of single inequality glyphs for less-than or greater-than signs followed by an equals sign.</summary>
			InequalityLigaturesOn = 6,
			/// <summary>Disables substitution of single inequality glyphs for less-than or greater-than signs followed by an equals sign.</summary>
			InequalityLigaturesOff = 7,
			/// <summary>Enables use of raised digits immediately after a caret.</summary>
			ExponentsOn = 8,
			/// <summary>Disables use of raised digits immediately after a caret.</summary>
			ExponentsOff = 9,
			/// <summary>Enables Greek glyph forms designed for mathematical rather than ordinary Greek text.</summary>
			MathematicalGreekOn = 10,
			/// <summary>Disables Greek glyph forms designed for mathematical rather than ordinary Greek text.</summary>
			MathematicalGreekOff = 11,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureMathematicalExtras (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to case-sensitive spacing or layout.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureOrnamentSets : CTFontFeatureSelectors {
		/// <summary>Selects a category of decorative or specialized glyphs from the font.</summary>
		public enum Selector {
			/// <summary>Leaves ornament sets unselected.</summary>
			NoOrnaments = 0,
			/// <summary>Selects miscellaneous decorative symbols such as arrows, stars, or pointing hands.</summary>
			Dingbats = 1,
			/// <summary>Selects a related set of nonalphabetic symbols, such as those used for music or maps.</summary>
			PiCharacters = 2,
			/// <summary>Selects floral or leaf-shaped ornaments.</summary>
			Fleurons = 3,
			/// <summary>Selects glyphs designed to repeat or interlock as borders.</summary>
			DecorativeBorders = 4,
			/// <summary>Selects internationally recognized icons.</summary>
			InternationalSymbols = 5,
			/// <summary>Selects specialized glyphs for mathematical or logical notation.</summary>
			MathSymbols = 6,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureOrnamentSets (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe a feature allowing character alternatives.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureCharacterAlternatives : CTFontFeatureSelectors {
		/// <summary>Identifies the standard setting for a feature whose other glyph alternatives are font-specific.</summary>
		public enum Selector {
			/// <summary>Uses the standard glyph mapping instead of a font-specific character alternate.</summary>
			NoAlternates = 0,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureCharacterAlternatives (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to design-level complexity.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureDesignComplexity : CTFontFeatureSelectors {
		/// <summary>Selects one of the font's levels of glyph design complexity.</summary>
		public enum Selector {
			/// <summary>Uses the standard glyph designs.</summary>
			DesignLevel1 = 0,
			/// <summary>Uses the glyph designs that the font assigns to complexity level 2.</summary>
			DesignLevel2 = 1,
			/// <summary>Uses the glyph designs that the font assigns to complexity level 3.</summary>
			DesignLevel3 = 2,
			/// <summary>Uses the glyph designs that the font assigns to complexity level 4.</summary>
			DesignLevel4 = 3,
			/// <summary>Uses the glyph designs that the font assigns to complexity level 5.</summary>
			DesignLevel5 = 4,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureDesignComplexity (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to font features such as illuminated capitals and engraved text.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureStyleOptions : CTFontFeatureSelectors {
		/// <summary>Selects specialty text or capital-letter designs supplied by the font.</summary>
		public enum Selector {
			/// <summary>Uses the ordinary glyph designs without a specialty style.</summary>
			NoStyleOptions = 0,
			/// <summary>Uses glyphs designed for large display sizes.</summary>
			DisplayText = 1,
			/// <summary>Uses glyphs with contrasting strokes that resemble engraving.</summary>
			EngravedText = 2,
			/// <summary>Uses capitals with decoration in the space around the letterform.</summary>
			IlluminatedCaps = 3,
			/// <summary>Uses alternate capitals designed for titles.</summary>
			TitlingCaps = 4,
			/// <summary>Uses taller forms for capitals that have them.</summary>
			TallCaps = 5,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureStyleOptions (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to character shapes such as Hojo Kanji forms, JIS 78 Forms, etc..</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureCharacterShape : CTFontFeatureSelectors {
		/// <summary>Selects alternate ideograph shapes for regional or historical conventions.</summary>
		public enum Selector {
			/// <summary>Uses traditional forms for ideographs with variants.</summary>
			TraditionalCharacters = 0,
			/// <summary>Uses simplified forms for ideographs with variants.</summary>
			SimplifiedCharacters = 1,
			/// <summary>Uses Japanese glyph shapes from JIS C 6226-1978.</summary>
			JIS1978Characters = 2,
			/// <summary>Uses Japanese glyph shapes from JIS X 0208-1983.</summary>
			JIS1983Characters = 3,
			/// <summary>Uses Japanese glyph shapes from JIS X 0208-1990.</summary>
			JIS1990Characters = 4,
			/// <summary>Uses the font's alternate set 1 of traditional ideograph forms.</summary>
			TraditionalAltOne = 5,
			/// <summary>Uses the font's alternate set 2 of traditional ideograph forms.</summary>
			TraditionalAltTwo = 6,
			/// <summary>Uses the font's alternate set 3 of traditional ideograph forms.</summary>
			TraditionalAltThree = 7,
			/// <summary>Uses the font's alternate set 4 of traditional ideograph forms.</summary>
			TraditionalAltFour = 8,
			/// <summary>Uses the font's alternate set 5 of traditional ideograph forms.</summary>
			TraditionalAltFive = 9,
			/// <summary>Uses expert ideograph forms, such as those in the Fujitsu FMR character set.</summary>
			ExpertCharacters = 10,
			/// <summary>Uses Japanese glyph shapes from JIS X 0213:2004.</summary>
			JIS2004Characters = 11,
			/// <summary>Uses the JIS X 0212-1990 glyph shapes where they differ from the encoded forms.</summary>
			HojoCharacters = 12,
			/// <summary>Uses glyph shapes specified by Japan's National Language Council in 2000.</summary>
			NLCCharacters = 13,
			/// <summary>Uses traditional glyph forms intended for personal names.</summary>
			TraditionalNamesCharacters = 14,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureCharacterShape (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to the display of capital numbers.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureNumberCase : CTFontFeatureSelectors {
		/// <summary>Selects old-style or lining forms for digits.</summary>
		public enum Selector {
			/// <summary>Uses old-style digits, some of which extend below the baseline.</summary>
			LowerCaseNumbers = 0,
			/// <summary>Uses lining digits, which do not extend below the baseline.</summary>
			UpperCaseNumbers = 1,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureNumberCase (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to text spacing.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureTextSpacing : CTFontFeatureSelectors {
		/// <summary>Selects proportional or fixed-width forms for text glyphs.</summary>
		public enum Selector {
			/// <summary>Uses glyphs with widths that vary by character.</summary>
			ProportionalText = 0,
			/// <summary>Uses glyphs with a uniform advance width.</summary>
			MonospacedText = 1,
			/// <summary>Uses the font's half-width forms.</summary>
			HalfWidthText = 2,
			/// <summary>Uses the font's third-width forms.</summary>
			ThirdWidthText = 3,
			/// <summary>Uses the font's quarter-width forms.</summary>
			QuarterWidthText = 4,
			/// <summary>Uses the font's alternate set of proportional forms.</summary>
			AltProportionalText = 5,
			/// <summary>Uses the font's alternate set of half-width forms.</summary>
			AltHalfWidthText = 6,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureTextSpacing (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to transliteration.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureTransliteration : CTFontFeatureSelectors {
		/// <summary>Selects a different script or reading for display without changing the underlying text.</summary>
		public enum Selector {
			/// <summary>Displays glyphs in the original script.</summary>
			NoTransliteration = 0,
			/// <summary>Displays Hanja using their Hangul readings.</summary>
			HanjaToHangul = 1,
			/// <summary>Displays Hiragana using corresponding Katakana forms.</summary>
			HiraganaToKatakana = 2,
			/// <summary>Displays Katakana using corresponding Hiragana forms.</summary>
			KatakanaToHiragana = 3,
			/// <summary>Displays Hiragana or Katakana using Roman letters.</summary>
			KanaToRomanization = 4,
			/// <summary>Displays romanized Japanese using Hiragana forms.</summary>
			RomanizationToHiragana = 5,
			/// <summary>Displays romanized Japanese using Katakana forms.</summary>
			RomanizationToKatakana = 6,
			/// <summary>Displays the second Hangul reading of Hanja with multiple readings.</summary>
			HanjaToHangulAltOne = 7,
			/// <summary>Displays the third Hangul reading of Hanja with multiple readings.</summary>
			HanjaToHangulAltTwo = 8,
			/// <summary>Displays the fourth Hangul reading of Hanja with multiple readings.</summary>
			HanjaToHangulAltThree = 9,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureTransliteration (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe feature annotations.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureAnnotation : CTFontFeatureSelectors {
		/// <summary>Selects enclosed, numbered, or other annotated glyph forms supplied by the font.</summary>
		public enum Selector {
			/// <summary>Uses glyphs without annotation.</summary>
			NoAnnotation = 0,
			/// <summary>Uses glyphs enclosed in a rectangular box.</summary>
			BoxAnnotation = 1,
			/// <summary>Uses glyphs enclosed in a box with rounded corners.</summary>
			RoundedBoxAnnotation = 2,
			/// <summary>Uses glyphs enclosed in a circle.</summary>
			CircleAnnotation = 3,
			/// <summary>Uses circled glyphs with the foreground and background reversed.</summary>
			InvertedCircleAnnotation = 4,
			/// <summary>Uses glyphs enclosed in parentheses.</summary>
			ParenthesisAnnotation = 5,
			/// <summary>Uses glyphs with a trailing period.</summary>
			PeriodAnnotation = 6,
			/// <summary>Uses Roman numeral forms.</summary>
			RomanNumeralAnnotation = 7,
			/// <summary>Uses glyphs enclosed in a diamond.</summary>
			DiamondAnnotation = 8,
			/// <summary>Uses boxed glyphs with the foreground and background reversed.</summary>
			InvertedBoxAnnotation = 9,
			/// <summary>Uses rounded-box glyphs with the foreground and background reversed.</summary>
			InvertedRoundedBoxAnnotation = 10,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureAnnotation (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to Kana spacing.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureKanaSpacing : CTFontFeatureSelectors {
		/// <summary>Selects full-width or proportional forms for Japanese kana.</summary>
		public enum Selector {
			/// <summary>Uses kana forms that occupy a full ideographic character cell.</summary>
			FullWidthKana = 0,
			/// <summary>Uses kana forms whose advance widths vary by glyph.</summary>
			ProportionalKana = 1,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureKanaSpacing (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to ideographic spacing.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureIdeographicSpacing : CTFontFeatureSelectors {
		/// <summary>Selects the advance widths of ideographic glyphs.</summary>
		public enum Selector {
			/// <summary>Uses ideograph forms that occupy a full character cell.</summary>
			FullWidthIdeographs = 0,
			/// <summary>Uses ideograph forms whose advance widths vary by glyph.</summary>
			ProportionalIdeographs = 1,
			/// <summary>Uses forms that occupy half of an ideographic character cell.</summary>
			HalfWidthIdeographs = 2,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureIdeographicSpacing (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to how Unicode is decomposed.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureUnicodeDecomposition : CTFontFeatureSelectors {
		/// <summary>Controls composition and legacy transcoding when choosing glyphs for Unicode text.</summary>
		public enum Selector {
			/// <summary>Enables display of canonically decomposed sequences as composed glyphs.</summary>
			CanonicalCompositionOn = 0,
			/// <summary>Disables display of canonically decomposed sequences as composed glyphs.</summary>
			CanonicalCompositionOff = 1,
			/// <summary>Enables display of sequences from compatibility decomposition as composed glyphs.</summary>
			CompatibilityCompositionOn = 2,
			/// <summary>Disables display of sequences from compatibility decomposition as composed glyphs.</summary>
			CompatibilityCompositionOff = 3,
			/// <summary>Enables use of private-use controls for round-tripping legacy Macintosh text encodings.</summary>
			TranscodingCompositionOn = 4,
			/// <summary>Disables use of private-use controls for round-tripping legacy Macintosh text encodings.</summary>
			TranscodingCompositionOff = 5,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureUnicodeDecomposition (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to applications of rubies to Kana.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureRubyKana : CTFontFeatureSelectors {
		/// <summary>Controls use of kana glyphs designed for small pronunciation annotations (ruby text).</summary>
		public enum Selector {
			/// <summary>Uses ordinary kana forms rather than ruby forms (legacy selector).</summary>
			[SupportedOSPlatform ("ios")]
			[SupportedOSPlatform ("macos")]
			[UnsupportedOSPlatform ("tvos")]
			[UnsupportedOSPlatform ("maccatalyst")]
			[ObsoletedOSPlatform ("macos10.8")]
			[ObsoletedOSPlatform ("ios5.1")]
			NoRubyKana = 0,
			/// <summary>Uses kana forms designed for ruby text (legacy selector).</summary>
			[SupportedOSPlatform ("ios")]
			[SupportedOSPlatform ("macos")]
			[UnsupportedOSPlatform ("tvos")]
			[UnsupportedOSPlatform ("maccatalyst")]
			[ObsoletedOSPlatform ("macos10.8")]
			[ObsoletedOSPlatform ("ios5.1")]
			RubyKana = 1,
			/// <summary>Enables kana glyph forms designed for ruby text.</summary>
			RubyKanaOn = 2,
			/// <summary>Disables ruby glyph forms for kana.</summary>
			RubyKanaOff = 3,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureRubyKana (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to Chines, Japanese, and Korean typography.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureCJKSymbolAlternatives : CTFontFeatureSelectors {
		/// <summary>Selects alternate glyph sets for Chinese, Japanese, and Korean symbols.</summary>
		public enum Selector {
			/// <summary>Uses the standard glyphs for CJK symbols.</summary>
			NoCJKSymbolAlternatives = 0,
			/// <summary>Uses the font's alternate glyph set 1 for CJK symbols.</summary>
			CJKSymbolAltOne = 1,
			/// <summary>Uses the font's alternate glyph set 2 for CJK symbols.</summary>
			CJKSymbolAltTwo = 2,
			/// <summary>Uses the font's alternate glyph set 3 for CJK symbols.</summary>
			CJKSymbolAltThree = 3,
			/// <summary>Uses the font's alternate glyph set 4 for CJK symbols.</summary>
			CJKSymbolAltFour = 4,
			/// <summary>Uses the font's alternate glyph set 5 for CJK symbols.</summary>
			CJKSymbolAltFive = 5,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureCJKSymbolAlternatives (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to ideographic alternatives.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureIdeographicAlternatives : CTFontFeatureSelectors {
		/// <summary>Selects alternate glyph sets for ideographs.</summary>
		public enum Selector {
			/// <summary>Uses the standard glyphs for ideographs.</summary>
			NoIdeographicAlternatives = 0,
			/// <summary>Uses the font's alternate glyph set 1 for ideographs.</summary>
			IdeographicAltOne = 1,
			/// <summary>Uses the font's alternate glyph set 2 for ideographs.</summary>
			IdeographicAltTwo = 2,
			/// <summary>Uses the font's alternate glyph set 3 for ideographs.</summary>
			IdeographicAltThree = 3,
			/// <summary>Uses the font's alternate glyph set 4 for ideographs.</summary>
			IdeographicAltFour = 4,
			/// <summary>Uses the font's alternate glyph set 5 for ideographs.</summary>
			IdeographicAltFive = 5,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureIdeographicAlternatives (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to Chines, Japanese, and Korean typography.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureCJKVerticalRomanPlacement : CTFontFeatureSelectors {
		/// <summary>Selects the alignment of Roman glyphs in a vertical CJK run.</summary>
		public enum Selector {
			/// <summary>Aligns the vertical centers of Roman glyphs with the centers of ideographs.</summary>
			CJKVerticalRomanCentered = 0,
			/// <summary>Places Roman glyphs on the standard Roman baseline.</summary>
			CJKVerticalRomanHBaseline = 1,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureCJKVerticalRomanPlacement (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to Chines, Japanese, and Korean italicized text.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureItalicCJKRoman : CTFontFeatureSelectors {
		/// <summary>Controls use of italic Roman glyphs in CJK text.</summary>
		public enum Selector {
			/// <summary>Uses nonitalic Roman glyphs (legacy selector).</summary>
			[SupportedOSPlatform ("ios")]
			[SupportedOSPlatform ("macos")]
			[UnsupportedOSPlatform ("tvos")]
			[UnsupportedOSPlatform ("maccatalyst")]
			[ObsoletedOSPlatform ("macos10.8")]
			[ObsoletedOSPlatform ("ios5.1")]
			NoCJKItalicRoman = 0,
			/// <summary>Uses italic Roman glyphs where available (legacy selector).</summary>
			[SupportedOSPlatform ("ios")]
			[SupportedOSPlatform ("macos")]
			[UnsupportedOSPlatform ("tvos")]
			[UnsupportedOSPlatform ("maccatalyst")]
			[ObsoletedOSPlatform ("macos10.8")]
			[ObsoletedOSPlatform ("ios5.1")]
			CJKItalicRoman = 1,
			/// <summary>Enables italic forms for Roman glyphs in CJK text.</summary>
			CJKItalicRomanOn = 2,
			/// <summary>Disables italic forms for Roman glyphs in CJK text.</summary>
			CJKItalicRomanOff = 3,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureItalicCJKRoman (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to case-sensitive spacing or layout.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureCaseSensitiveLayout : CTFontFeatureSelectors {
		/// <summary>Controls glyph forms and spacing designed for use with capital letters.</summary>
		public enum Selector {
			/// <summary>Enables alternate glyph forms positioned to match capital letters, such as raised punctuation.</summary>
			CaseSensitiveLayoutOn = 0,
			/// <summary>Disables alternate glyph forms positioned to match capital letters, such as raised punctuation.</summary>
			CaseSensitiveLayoutOff = 1,
			/// <summary>Enables alternate spacing designed for capital-letter text.</summary>
			CaseSensitiveSpacingOn = 2,
			/// <summary>Disables alternate spacing designed for capital-letter text.</summary>
			CaseSensitiveSpacingOff = 3,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureCaseSensitiveLayout (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> for alternate kana.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureAlternateKana : CTFontFeatureSelectors {
		/// <summary>Controls alternate kana glyphs separately for horizontal and vertical layout.</summary>
		public enum Selector {
			/// <summary>Enables alternate Hiragana and Katakana glyphs in horizontal text.</summary>
			AlternateHorizKanaOn = 0,
			/// <summary>Disables alternate Hiragana and Katakana glyphs in horizontal text.</summary>
			AlternateHorizKanaOff = 1,
			/// <summary>Enables alternate Hiragana and Katakana glyphs in vertical text.</summary>
			AlternateVertKanaOn = 2,
			/// <summary>Disables alternate Hiragana and Katakana glyphs in vertical text.</summary>
			AlternateVertKanaOff = 3,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureAlternateKana (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to alternative styles.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureStylisticAlternatives : CTFontFeatureSelectors {
		/// <summary>Controls numbered, font-specific sets of stylistic glyph alternatives.</summary>
		public enum Selector {
			/// <summary>Uses the font's standard glyph mapping rather than a stylistic set.</summary>
			NoStylisticAlternates = 0,
			/// <summary>Enables the font's stylistic alternate set 1.</summary>
			StylisticAltOneOn = 2,
			/// <summary>Disables the font's stylistic alternate set 1.</summary>
			StylisticAltOneOff = 3,
			/// <summary>Enables the font's stylistic alternate set 2.</summary>
			StylisticAltTwoOn = 4,
			/// <summary>Disables the font's stylistic alternate set 2.</summary>
			StylisticAltTwoOff = 5,
			/// <summary>Enables the font's stylistic alternate set 3.</summary>
			StylisticAltThreeOn = 6,
			/// <summary>Disables the font's stylistic alternate set 3.</summary>
			StylisticAltThreeOff = 7,
			/// <summary>Enables the font's stylistic alternate set 4.</summary>
			StylisticAltFourOn = 8,
			/// <summary>Disables the font's stylistic alternate set 4.</summary>
			StylisticAltFourOff = 9,
			/// <summary>Enables the font's stylistic alternate set 5.</summary>
			StylisticAltFiveOn = 10,
			/// <summary>Disables the font's stylistic alternate set 5.</summary>
			StylisticAltFiveOff = 11,
			/// <summary>Enables the font's stylistic alternate set 6.</summary>
			StylisticAltSixOn = 12,
			/// <summary>Disables the font's stylistic alternate set 6.</summary>
			StylisticAltSixOff = 13,
			/// <summary>Enables the font's stylistic alternate set 7.</summary>
			StylisticAltSevenOn = 14,
			/// <summary>Disables the font's stylistic alternate set 7.</summary>
			StylisticAltSevenOff = 15,
			/// <summary>Enables the font's stylistic alternate set 8.</summary>
			StylisticAltEightOn = 16,
			/// <summary>Disables the font's stylistic alternate set 8.</summary>
			StylisticAltEightOff = 17,
			/// <summary>Enables the font's stylistic alternate set 9.</summary>
			StylisticAltNineOn = 18,
			/// <summary>Disables the font's stylistic alternate set 9.</summary>
			StylisticAltNineOff = 19,
			/// <summary>Enables the font's stylistic alternate set 10.</summary>
			StylisticAltTenOn = 20,
			/// <summary>Disables the font's stylistic alternate set 10.</summary>
			StylisticAltTenOff = 21,
			/// <summary>Enables the font's stylistic alternate set 11.</summary>
			StylisticAltElevenOn = 22,
			/// <summary>Disables the font's stylistic alternate set 11.</summary>
			StylisticAltElevenOff = 23,
			/// <summary>Enables the font's stylistic alternate set 12.</summary>
			StylisticAltTwelveOn = 24,
			/// <summary>Disables the font's stylistic alternate set 12.</summary>
			StylisticAltTwelveOff = 25,
			/// <summary>Enables the font's stylistic alternate set 13.</summary>
			StylisticAltThirteenOn = 26,
			/// <summary>Disables the font's stylistic alternate set 13.</summary>
			StylisticAltThirteenOff = 27,
			/// <summary>Enables the font's stylistic alternate set 14.</summary>
			StylisticAltFourteenOn = 28,
			/// <summary>Disables the font's stylistic alternate set 14.</summary>
			StylisticAltFourteenOff = 29,
			/// <summary>Enables the font's stylistic alternate set 15.</summary>
			StylisticAltFifteenOn = 30,
			/// <summary>Disables the font's stylistic alternate set 15.</summary>
			StylisticAltFifteenOff = 31,
			/// <summary>Enables the font's stylistic alternate set 16.</summary>
			StylisticAltSixteenOn = 32,
			/// <summary>Disables the font's stylistic alternate set 16.</summary>
			StylisticAltSixteenOff = 33,
			/// <summary>Enables the font's stylistic alternate set 17.</summary>
			StylisticAltSeventeenOn = 34,
			/// <summary>Disables the font's stylistic alternate set 17.</summary>
			StylisticAltSeventeenOff = 35,
			/// <summary>Enables the font's stylistic alternate set 18.</summary>
			StylisticAltEighteenOn = 36,
			/// <summary>Disables the font's stylistic alternate set 18.</summary>
			StylisticAltEighteenOff = 37,
			/// <summary>Enables the font's stylistic alternate set 19.</summary>
			StylisticAltNineteenOn = 38,
			/// <summary>Disables the font's stylistic alternate set 19.</summary>
			StylisticAltNineteenOff = 39,
			/// <summary>Enables the font's stylistic alternate set 20.</summary>
			StylisticAltTwentyOn = 40,
			/// <summary>Disables the font's stylistic alternate set 20.</summary>
			StylisticAltTwentyOff = 41,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureStylisticAlternatives (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to swash alternatives.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureContextualAlternates : CTFontFeatureSelectors {
		/// <summary>Controls alternate glyphs and decorative swashes selected according to surrounding text.</summary>
		public enum Selector {
			/// <summary>Enables context-dependent substitution of alternate glyphs.</summary>
			ContextualAlternatesOn = 0,
			/// <summary>Disables context-dependent substitution of alternate glyphs.</summary>
			ContextualAlternatesOff = 1,
			/// <summary>Enables decorative swash variants chosen based on surrounding text.</summary>
			SwashAlternatesOn = 2,
			/// <summary>Disables decorative swash variants chosen based on surrounding text.</summary>
			SwashAlternatesOff = 3,
			/// <summary>Enables alternate glyphs and swashes that the font chooses based on surrounding text.</summary>
			ContextualSwashAlternatesOn = 4,
			/// <summary>Disables alternate glyphs and swashes that the font chooses based on surrounding text.</summary>
			ContextualSwashAlternatesOff = 5,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureContextualAlternates (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to how lower-case letters are rendered.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureLowerCase : CTFontFeatureSelectors {
		/// <summary>Selects the glyph style used to display lowercase letters.</summary>
		public enum Selector {
			/// <summary>Uses ordinary lowercase glyphs.</summary>
			DefaultLowerCase = 0,
			/// <summary>Displays lowercase letters using the font's small capitals.</summary>
			LowerCaseSmallCaps = 1,
			/// <summary>Displays lowercase letters using petite capitals, which are smaller than small capitals.</summary>
			LowerCasePetiteCaps = 2,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureLowerCase (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to how upper-case letters should be displayed.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureUpperCase : CTFontFeatureSelectors {
		/// <summary>Selects the glyph style used to display uppercase letters.</summary>
		public enum Selector {
			/// <summary>Uses ordinary uppercase glyphs.</summary>
			DefaultUpperCase = 0,
			/// <summary>Displays uppercase letters using the font's small capitals.</summary>
			UpperCaseSmallCaps = 1,
			/// <summary>Displays uppercase letters using petite capitals, which are smaller than small capitals.</summary>
			UpperCasePetiteCaps = 2,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureUpperCase (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>A <see cref="CoreText.CTFontFeatureSelectors" /> that describe features related to Chines, Japanese, and Korean typography.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureCJKRomanSpacing : CTFontFeatureSelectors {
		/// <summary>Selects the advance width of Roman glyphs in CJK text.</summary>
		public enum Selector {
			/// <summary>Uses Roman forms that occupy half of an ideographic character cell.</summary>
			HalfWidthCJKRoman = 0,
			/// <summary>Uses Roman forms whose advance widths vary by glyph.</summary>
			ProportionalCJKRoman = 1,
			/// <summary>Uses the font's default Roman forms without requesting a particular width.</summary>
			DefaultCJKRoman = 2,
			/// <summary>Uses Roman forms that occupy a full ideographic character cell.</summary>
			FullWidthCJKRoman = 3,
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureCJKRomanSpacing (NSDictionary dictionary)
			: base (dictionary)
		{
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public Selector Feature {
			get {
				return (Selector) FeatureWeak;
			}
		}
	}

	/// <summary>The feature settings of a <see cref="CoreText.CTFont" /> or <see cref="CoreText.CTFontDescriptorAttributes" />.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontFeatureSettings {

		internal CTFontFeatureSettings (NSDictionary dictionary)
		{
			if (dictionary is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (dictionary));
			Dictionary = dictionary;
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public NSDictionary Dictionary { get; private set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public FontFeatureGroup FeatureGroup {
			get {
				var number = (NSNumber?) Dictionary [CTFontFeatureKey.Identifier];
				if (number is null)
					return default;
				return (FontFeatureGroup) (int) number;
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public int FeatureWeak {
			get {
				var number = (NSNumber?) Dictionary [CTFontFeatureSelectorKey.Identifier];
				if (number is null)
					return default;
				return (int) number;
			}
		}
	}

	/// <summary>Encapsulates a font-variation-axis dictionary.</summary>
	///     <remarks>To be added.</remarks>
	///     <altmember cref="CoreText.CTFontVariationAxisKey" />
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontVariationAxes {

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontVariationAxes ()
			: this (new NSMutableDictionary ())
		{
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontVariationAxes (NSDictionary dictionary)
		{
			if (dictionary is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (dictionary));
			Dictionary = dictionary;
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public NSDictionary Dictionary { get; private set; }

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public NSNumber? Identifier {
			get { return (NSNumber?) Dictionary [CTFontVariationAxisKey.Identifier]; }
			set { Adapter.SetValue (Dictionary, CTFontVariationAxisKey.Identifier, value); }
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public NSNumber? MinimumValue {
			get { return (NSNumber?) Dictionary [CTFontVariationAxisKey.MinimumValue]; }
			set { Adapter.SetValue (Dictionary, CTFontVariationAxisKey.MinimumValue, value); }
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public NSNumber? MaximumValue {
			get { return (NSNumber?) Dictionary [CTFontVariationAxisKey.MaximumValue]; }
			set { Adapter.SetValue (Dictionary, CTFontVariationAxisKey.MaximumValue, value); }
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public NSNumber? DefaultValue {
			get { return (NSNumber?) Dictionary [CTFontVariationAxisKey.DefaultValue]; }
			set { Adapter.SetValue (Dictionary, CTFontVariationAxisKey.DefaultValue, value); }
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public string? Name {
			get { return Adapter.GetStringValue (Dictionary, CTFontVariationAxisKey.Name); }
			set { Adapter.SetValue (Dictionary, CTFontVariationAxisKey.Name, value); }
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
		[SupportedOSPlatform ("maccatalyst")]
		public bool? Hidden {
			get { return Adapter.GetBoolValue (Dictionary, CTFontVariationAxisKey.Hidden); }
			set { Adapter.SetValue (Dictionary, CTFontVariationAxisKey.Hidden, value); }
		}
	}

	/// <summary>Encapsulates a font-variation dictionary.</summary>
	///     <remarks>To be added.</remarks>
	///     <altmember cref="CoreText.CTFont.GetVariation" />
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	public class CTFontVariation {

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontVariation ()
			: this (new NSMutableDictionary ())
		{
		}

		/// <param name="dictionary">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CTFontVariation (NSDictionary dictionary)
		{
			if (dictionary is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (dictionary));
			Dictionary = dictionary;
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public NSDictionary Dictionary { get; private set; }
	}

	/// <summary>Represents a CoreText Font.</summary>
	///     <remarks>
	///       <para>
	/// 	CoreText does not synthesize font styles (italic and bold).
	/// 	This means that if you pick a font that has neither a Bolded
	/// 	or Italicized versions available, CoreText will not create a
	/// 	dynamic font that is merely a slanted version of the font for
	/// 	italic, or a boldened version from the original font.  In
	/// 	those cases, if you want to synthesize the font, you could
	/// 	apply a Matrix transformation to slant the font (it will still
	/// 	be wrong, but will look slanted).  For bolding, you could
	/// 	stroke the font twice, or manually extend the glyph path.
	///
	///       </para>
	///     </remarks>
	///     <related type="sample" href="https://github.com/xamarin/ios-samples/tree/master/SimpleTextInput/">SimpleTextInput</related>
	public partial class CTFont : NativeObject {
		[Preserve (Conditional = true)]
		internal CTFont (NativeHandle handle, bool owns)
			: base (handle, owns, true)
		{
		}

		#region Font Creation
		static IntPtr Create (string name, nfloat size)
		{
			var n = CFString.CreateNative (name);
			try {
				IntPtr handle;
				unsafe {
					handle = CTFontCreateWithName (n, size, null);
				}
				if (handle == IntPtr.Zero)
					throw ConstructorError.Unknown (typeof (CTFont));
				return handle;
			} finally {
				CFString.ReleaseNative (n);
			}
		}

		public CTFont (string name, nfloat size)
			: base (Create (name, size), true)
		{
		}

		[DllImport (Constants.CoreTextLibrary)]
		unsafe static extern IntPtr CTFontCreateWithName (IntPtr name, nfloat size, CGAffineTransform* matrix);

		static IntPtr Create (string name, nfloat size, in CGAffineTransform matrix)
		{
			var n = CFString.CreateNative (name);
			try {
				IntPtr handle;
				unsafe {
					fixed (CGAffineTransform* matrixPtr = &matrix)
						handle = CTFontCreateWithName (n, size, matrixPtr);
				}
				if (handle == IntPtr.Zero)
					throw ConstructorError.Unknown (typeof (CTFont));
				return handle;
			} finally {
				CFString.ReleaseNative (n);
			}
		}

		/// <summary>Creates a font with the specified name, size, and transformation matrix.</summary>
		/// <param name="name">The font name, preferably its PostScript name.</param>
		/// <param name="size">The font size in points, or zero to use the default size of 12 points.</param>
		/// <param name="matrix">The transformation matrix to apply to the font. This value is not modified.</param>
#if XAMCORE_5_0
		[OverloadResolutionPriority (-1)]
		public CTFont (string name, nfloat size, in CGAffineTransform matrix)
#else
		public CTFont (string name, nfloat size, ref CGAffineTransform matrix)
#endif
			: base (Create (name, size, in matrix), true)
		{
		}

		/// <summary>Creates a font with the specified name, size, and transformation matrix.</summary>
		/// <param name="name">The font name, preferably its PostScript name.</param>
		/// <param name="size">The font size in points, or zero to use the default size of 12 points.</param>
		/// <param name="matrix">The transformation matrix to apply to the font.</param>
		[OverloadResolutionPriority (-1)]
		public CTFont (string name, nfloat size, CGAffineTransform matrix)
			: base (Create (name, size, in matrix), true)
		{
		}

		static IntPtr Create (CTFontDescriptor descriptor, nfloat size)
		{
			if (descriptor is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (descriptor));
			IntPtr handle;
			unsafe {
				handle = CTFontCreateWithFontDescriptor (descriptor.Handle, size, null);
				GC.KeepAlive (descriptor);
			}
			if (handle == IntPtr.Zero)
				throw ConstructorError.Unknown (typeof (CTFont));
			return handle;
		}

		public CTFont (CTFontDescriptor descriptor, nfloat size)
			: base (Create (descriptor, size), true)
		{
		}

		[DllImport (Constants.CoreTextLibrary)]
		unsafe static extern IntPtr CTFontCreateWithFontDescriptor (IntPtr descriptor, nfloat size, CGAffineTransform* matrix);

		static IntPtr Create (CTFontDescriptor descriptor, nfloat size, in CGAffineTransform matrix)
		{
			if (descriptor is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (descriptor));
			IntPtr handle;
			unsafe {
				fixed (CGAffineTransform* matrixPtr = &matrix) {
					handle = CTFontCreateWithFontDescriptor (descriptor.Handle, size, matrixPtr);
					GC.KeepAlive (descriptor);
				}
			}
			if (handle == IntPtr.Zero)
				throw ConstructorError.Unknown (typeof (CTFont));
			return handle;
		}

		/// <summary>Creates a font from a descriptor with the specified size and transformation matrix.</summary>
		/// <param name="descriptor">The descriptor that specifies the font's attributes.</param>
		/// <param name="size">The font size in points. Zero uses the descriptor's size, or 12 points if the descriptor does not specify a size.</param>
		/// <param name="matrix">The transformation matrix to apply to the font. This value is not modified.</param>
#if XAMCORE_5_0
		[OverloadResolutionPriority (-1)]
		public CTFont (CTFontDescriptor descriptor, nfloat size, in CGAffineTransform matrix)
#else
		public CTFont (CTFontDescriptor descriptor, nfloat size, ref CGAffineTransform matrix)
#endif
			: base (Create (descriptor, size, in matrix), true)
		{
		}

		/// <summary>Creates a font from a descriptor with the specified size and transformation matrix.</summary>
		/// <param name="descriptor">The descriptor that specifies the font's attributes.</param>
		/// <param name="size">The font size in points. Zero uses the descriptor's size, or 12 points if the descriptor does not specify a size.</param>
		/// <param name="matrix">The transformation matrix to apply to the font.</param>
		[OverloadResolutionPriority (-1)]
		public CTFont (CTFontDescriptor descriptor, nfloat size, CGAffineTransform matrix)
			: base (Create (descriptor, size, in matrix), true)
		{
		}

		static IntPtr Create (string name, nfloat size, CTFontOptions options)
		{
			if (name is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (name));
			var n = CFString.CreateNative (name);
			try {
				IntPtr handle;
				unsafe {
					handle = CTFontCreateWithNameAndOptions (n, size, null, (nuint) (ulong) options);
				}
				if (handle == IntPtr.Zero)
					throw ConstructorError.Unknown (typeof (CTFont));
				return handle;
			} finally {
				CFString.ReleaseNative (n);
			}
		}

		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
		public CTFont (string name, nfloat size, CTFontOptions options)
			: base (Create (name, size, options), true)
		{
		}

		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
		[DllImport (Constants.CoreTextLibrary)]
		unsafe static extern IntPtr CTFontCreateWithNameAndOptions (IntPtr name, nfloat size, CGAffineTransform* matrix, nuint options);

		static IntPtr Create (string name, nfloat size, in CGAffineTransform matrix, CTFontOptions options)
		{
			if (name is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (name));
			var n = CFString.CreateNative (name);
			try {
				IntPtr handle;
				unsafe {
					fixed (CGAffineTransform* matrixPtr = &matrix) {
						handle = CTFontCreateWithNameAndOptions (n, size, matrixPtr, (nuint) (ulong) options);
					}
				}
				if (handle == IntPtr.Zero)
					throw ConstructorError.Unknown (typeof (CTFont));
				return handle;
			} finally {
				CFString.ReleaseNative (n);
			}
		}

		/// <summary>Creates a font with the specified name, size, transformation matrix, and options.</summary>
		/// <param name="name">The font name, preferably its PostScript name.</param>
		/// <param name="size">The font size in points, or zero to use the default size of 12 points.</param>
		/// <param name="matrix">The transformation matrix to apply to the font. This value is not modified.</param>
		/// <param name="options">The font creation options.</param>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
#if XAMCORE_5_0
		public CTFont (string name, nfloat size, in CGAffineTransform matrix, CTFontOptions options)
#else
		public CTFont (string name, nfloat size, ref CGAffineTransform matrix, CTFontOptions options)
#endif
			: base (Create (name, size, in matrix, options), true)
		{
		}

		/// <summary>Creates a font with the specified name, size, transformation matrix, and options.</summary>
		/// <param name="name">The font name, preferably its PostScript name.</param>
		/// <param name="size">The font size in points, or zero to use the default size of 12 points.</param>
		/// <param name="matrix">The transformation matrix to apply to the font.</param>
		/// <param name="options">The font creation options.</param>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
		public CTFont (string name, nfloat size, CGAffineTransform matrix, CTFontOptions options)
			: base (Create (name, size, in matrix, options), true)
		{
		}

		static IntPtr Create (CTFontDescriptor descriptor, nfloat size, CTFontOptions options)
		{
			if (descriptor is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (descriptor));
			IntPtr handle;
			unsafe {
				handle = CTFontCreateWithFontDescriptorAndOptions (descriptor.Handle, size, null, (nuint) (ulong) options);
				GC.KeepAlive (descriptor);
			}
			if (handle == IntPtr.Zero)
				throw ConstructorError.Unknown (typeof (CTFont));
			return handle;
		}

		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
		public CTFont (CTFontDescriptor descriptor, nfloat size, CTFontOptions options)
			: base (Create (descriptor, size, options), true)
		{
		}

		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
		[DllImport (Constants.CoreTextLibrary)]
		unsafe static extern IntPtr CTFontCreateWithFontDescriptorAndOptions (IntPtr descriptor, nfloat size, CGAffineTransform* matrix, nuint options);

		static IntPtr Create (CTFontDescriptor descriptor, nfloat size, CTFontOptions options, in CGAffineTransform matrix)
		{
			if (descriptor is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (descriptor));
			IntPtr handle;
			unsafe {
				fixed (CGAffineTransform* matrixPtr = &matrix) {
					handle = CTFontCreateWithFontDescriptorAndOptions (descriptor.Handle, size, matrixPtr, (nuint) (ulong) options);
					GC.KeepAlive (descriptor);
				}
			}
			if (handle == IntPtr.Zero)
				throw ConstructorError.Unknown (typeof (CTFont));
			return handle;
		}

		/// <summary>Creates a font from a descriptor with the specified size, options, and transformation matrix.</summary>
		/// <param name="descriptor">The descriptor that specifies the font's attributes.</param>
		/// <param name="size">The font size in points. Zero uses the descriptor's size, or 12 points if the descriptor does not specify a size.</param>
		/// <param name="options">The font creation options.</param>
		/// <param name="matrix">The transformation matrix to apply to the font. This value is not modified.</param>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
#if XAMCORE_5_0
		public CTFont (CTFontDescriptor descriptor, nfloat size, CTFontOptions options, in CGAffineTransform matrix)
#else
		public CTFont (CTFontDescriptor descriptor, nfloat size, CTFontOptions options, ref CGAffineTransform matrix)
#endif
			: base (Create (descriptor, size, options, in matrix), true)
		{
		}

		/// <summary>Creates a font from a descriptor with the specified size, options, and transformation matrix.</summary>
		/// <param name="descriptor">The descriptor that specifies the font's attributes.</param>
		/// <param name="size">The font size in points. Zero uses the descriptor's size, or 12 points if the descriptor does not specify a size.</param>
		/// <param name="options">The font creation options.</param>
		/// <param name="matrix">The transformation matrix to apply to the font.</param>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
		public CTFont (CTFontDescriptor descriptor, nfloat size, CTFontOptions options, CGAffineTransform matrix)
			: base (Create (descriptor, size, options, in matrix), true)
		{
		}

		[DllImport (Constants.CoreTextLibrary)]
		unsafe static extern /* CTFontRef __nonnull */ IntPtr CTFontCreateWithGraphicsFont (
			/* CGFontRef __nonnull */ IntPtr cgfontRef, nfloat size,
			/* const CGAffineTransform * __nullable */ CGAffineTransform* affine,
			/* CTFontDescriptorRef __nullable */ IntPtr attrs);

		static IntPtr Create (CGFont font, nfloat size, CGAffineTransform transform, CTFontDescriptor descriptor)
		{
			if (font is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (font));
			IntPtr handle;
			unsafe {
				handle = CTFontCreateWithGraphicsFont (font.Handle, size, &transform, descriptor.GetHandle ());
				GC.KeepAlive (font);
				GC.KeepAlive (descriptor);
			}
			if (handle == IntPtr.Zero)
				throw ConstructorError.Unknown (typeof (CTFont));
			return handle;
		}

		public CTFont (CGFont font, nfloat size, CGAffineTransform transform, CTFontDescriptor descriptor)
			: base (Create (font, size, transform, descriptor), true)
		{
		}

		static IntPtr Create (CGFont font, nfloat size, CTFontDescriptor descriptor)
		{
			if (font is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (font));
			IntPtr handle;
			unsafe {
				handle = CTFontCreateWithGraphicsFont (font.Handle, size, null, descriptor.GetHandle ());
				GC.KeepAlive (font);
				GC.KeepAlive (descriptor);
			}
			if (handle == IntPtr.Zero)
				throw ConstructorError.Unknown (typeof (CTFont));
			return handle;
		}

		public CTFont (CGFont font, nfloat size, CTFontDescriptor descriptor)
			: base (Create (font, size, descriptor), true)
		{
		}

		static IntPtr Create (CGFont font, nfloat size, CGAffineTransform transform)
		{
			if (font is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (font));
			IntPtr handle;
			unsafe {
				handle = CTFontCreateWithGraphicsFont (font.Handle, size, &transform, IntPtr.Zero);
				GC.KeepAlive (font);
			}
			if (handle == IntPtr.Zero)
				throw ConstructorError.Unknown (typeof (CTFont));
			return handle;
		}

		public CTFont (CGFont font, nfloat size, CGAffineTransform transform)
			: base (Create (font, size, transform), true)
		{
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern IntPtr CTFontCreateUIFontForLanguage (CTFontUIFontType uiType, nfloat size, IntPtr language);

		static IntPtr Create (CTFontUIFontType uiType, nfloat size, string language)
		{
			var n = CFString.CreateNative (language);
			try {
				var handle = CTFontCreateUIFontForLanguage (uiType, size, n);
				if (handle == IntPtr.Zero)
					throw ConstructorError.Unknown (typeof (CTFont));
				return handle;
			} finally {
				CFString.ReleaseNative (n);
			}
		}

		public CTFont (CTFontUIFontType uiType, nfloat size, string language)
			: base (Create (uiType, size, language), true)
		{
		}

		public CTFont? WithAttributes (nfloat size, CTFontDescriptor attributes)
		{
			if (attributes is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (attributes));
			unsafe {
				CTFont? result = CreateFont (CTFontCreateCopyWithAttributes (Handle, size, null, attributes.Handle));
				GC.KeepAlive (attributes);
				return result;
			}
		}

		static CTFont? CreateFont (IntPtr h)
		{
			if (h == IntPtr.Zero)
				return null;
			return new CTFont (h, true);
		}

		[DllImport (Constants.CoreTextLibrary)]
		unsafe static extern IntPtr CTFontCreateCopyWithAttributes (IntPtr font, nfloat size, CGAffineTransform* matrix, IntPtr attributes);
		/// <summary>Creates a copy of the font with the specified size, attributes, and transformation matrix.</summary>
		/// <param name="size">The font size in points, or zero to keep the current size.</param>
		/// <param name="attributes">The attributes to apply, or <see langword="null" /> to keep the current attributes.</param>
		/// <param name="matrix">The transformation matrix for the copy. This value is not modified.</param>
		/// <returns>The new font, or <see langword="null" /> if it could not be created.</returns>
#if XAMCORE_5_0
		public CTFont? WithAttributes (nfloat size, CTFontDescriptor attributes, in CGAffineTransform matrix)
#else
		public CTFont? WithAttributes (nfloat size, CTFontDescriptor attributes, ref CGAffineTransform matrix)
#endif
		{
			unsafe {
				fixed (CGAffineTransform* matrixPtr = &matrix) {
					CTFont? result = CreateFont (CTFontCreateCopyWithAttributes (Handle, size, matrixPtr, attributes.GetHandle ()));
					GC.KeepAlive (attributes);
					return result;
				}
			}
		}

		public CTFont? WithSymbolicTraits (nfloat size, CTFontSymbolicTraits symTraitValue, CTFontSymbolicTraits symTraitMask)
		{
			unsafe {
				return CreateFont (CTFontCreateCopyWithSymbolicTraits (Handle, size, null, symTraitValue, symTraitMask));
			}
		}

		[DllImport (Constants.CoreTextLibrary)]
		unsafe static extern IntPtr CTFontCreateCopyWithSymbolicTraits (IntPtr font, nfloat size, CGAffineTransform* matrix, CTFontSymbolicTraits symTraitValue, CTFontSymbolicTraits symTraitMask);
		/// <summary>Creates a copy of the font with the specified size, symbolic traits, and transformation matrix.</summary>
		/// <param name="size">The font size in points, or zero to keep the current size.</param>
		/// <param name="symTraitValue">The desired values of the traits selected by <paramref name="symTraitMask" />.</param>
		/// <param name="symTraitMask">The traits to change.</param>
		/// <param name="matrix">The transformation matrix for the copy. This value is not modified.</param>
		/// <returns>A matching font, or <see langword="null" /> if no matching font is available.</returns>
#if XAMCORE_5_0
		public CTFont? WithSymbolicTraits (nfloat size, CTFontSymbolicTraits symTraitValue, CTFontSymbolicTraits symTraitMask, in CGAffineTransform matrix)
#else
		public CTFont? WithSymbolicTraits (nfloat size, CTFontSymbolicTraits symTraitValue, CTFontSymbolicTraits symTraitMask, ref CGAffineTransform matrix)
#endif
		{
			unsafe {
				fixed (CGAffineTransform* matrixPtr = &matrix) {
					return CreateFont (CTFontCreateCopyWithSymbolicTraits (Handle, size, matrixPtr, symTraitValue, symTraitMask));
				}
			}
		}

		public CTFont? WithFamily (nfloat size, string family)
		{
			if (family is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (family));
			var n = CFString.CreateNative (family);
			try {
				unsafe {
					return CreateFont (CTFontCreateCopyWithFamily (Handle, size, null, n));
				}
			} finally {
				CFString.ReleaseNative (n);
			}
		}

		[DllImport (Constants.CoreTextLibrary)]
		unsafe static extern IntPtr CTFontCreateCopyWithFamily (IntPtr font, nfloat size, CGAffineTransform* matrix, IntPtr family);
		/// <summary>Creates a copy of the font in the specified family, with the specified size and transformation matrix.</summary>
		/// <param name="size">The font size in points, or zero to keep the current size.</param>
		/// <param name="family">The desired font family name.</param>
		/// <param name="matrix">The transformation matrix for the copy. This value is not modified.</param>
		/// <returns>A matching font, or <see langword="null" /> if no matching font is available.</returns>
#if XAMCORE_5_0
		public CTFont? WithFamily (nfloat size, string family, in CGAffineTransform matrix)
#else
		public CTFont? WithFamily (nfloat size, string family, ref CGAffineTransform matrix)
#endif
		{
			if (family is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (family));
			var n = CFString.CreateNative (family);
			try {
				unsafe {
					fixed (CGAffineTransform* matrixPtr = &matrix) {
						return CreateFont (CTFontCreateCopyWithFamily (Handle, size, matrixPtr, n));
					}
				}
			} finally {
				CFString.ReleaseNative (n);
			}
		}

		#endregion

		#region Font Cascading

		[DllImport (Constants.CoreTextLibrary)]
		static extern /* CTFontRef __nonnull */ IntPtr CTFontCreateForString (
			/* CTFontRef __nonnull */ IntPtr currentFont,
			/* CFStringRef __nonnull */ IntPtr @string,
			NSRange range);

		/// <param name="value">To be added.</param>
		///         <param name="range">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public CTFont? ForString (string value, NSRange range)
		{
			if (value is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (value));
			var n = CFString.CreateNative (value);
			try {
				return CreateFont (CTFontCreateForString (Handle, n, range));
			} finally {
				CFString.ReleaseNative (n);
			}
		}

		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
		[SupportedOSPlatform ("maccatalyst")]
		[DllImport (Constants.CoreTextLibrary)]
		static extern /* CTFontRef */ IntPtr CTFontCreateForStringWithLanguage (
			/* CTFontRef */ IntPtr currentFont,
			/* CFStringRef */ IntPtr @string,
			NSRange range,
			/* CFStringRef _Nullable */ IntPtr language);

		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
		[SupportedOSPlatform ("maccatalyst")]
		public CTFont? ForString (string value, NSRange range, string? language)
		{
			if (value is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (value));

			var v = CFString.CreateNative (value);
			var l = CFString.CreateNative (language);
			try {
				return CreateFont (CTFontCreateForStringWithLanguage (Handle, v, range, l));
			} finally {
				CFString.ReleaseNative (l);
				CFString.ReleaseNative (v);
			}
		}

		#endregion

		#region Font Accessors

		[DllImport (Constants.CoreTextLibrary)]
		static extern /* CTFontDescriptorRef __nonnull */ IntPtr CTFontCopyFontDescriptor (
			/* CTFontRef __nonnull */ IntPtr font);

		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public CTFontDescriptor GetFontDescriptor ()
		{
			var h = CTFontCopyFontDescriptor (Handle);
			return new CTFontDescriptor (h, true);
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern /* CFTypeRef __nullable */ IntPtr CTFontCopyAttribute (/* CTFontRef __nonnull */ IntPtr font,
			/* CFStringRef __nonnull */ IntPtr attribute);

		/// <param name="attribute">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public NSObject? GetAttribute (NSString attribute)
		{
			if (attribute is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (attribute));
			var result = Runtime.GetNSObject (CTFontCopyAttribute (Handle, attribute.Handle), true);
			GC.KeepAlive (attribute);
			return result;
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern nfloat CTFontGetSize (IntPtr font);
		/// <summary>The font size.</summary>
		///         <value>
		///         </value>
		///         <remarks>This is the size that was used when the font was constructed.</remarks>
		public nfloat Size {
			get { return CTFontGetSize (Handle); }
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern CGAffineTransform CTFontGetMatrix (/* CTFontRef __nonnull */ IntPtr font);

		/// <summary>The transformation matrix used when this font was created.</summary>
		///         <value>
		///         </value>
		///         <remarks>
		///         </remarks>
		public CGAffineTransform Matrix {
			get { return CTFontGetMatrix (Handle); }
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern CTFontSymbolicTraits CTFontGetSymbolicTraits (IntPtr font);
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public CTFontSymbolicTraits SymbolicTraits {
			get { return CTFontGetSymbolicTraits (Handle); }
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern CTFontUIFontType CTFontGetUIFontType (IntPtr font);

		/// <summary>Gets the UI font type of the font.</summary>
		/// <value>The UI font type, or <see cref="CTFontUIFontType.None" /> if the font is not a UI font.</value>
		[SupportedOSPlatform ("ios26.4")]
		[SupportedOSPlatform ("maccatalyst26.4")]
		[SupportedOSPlatform ("macos26.4")]
		[SupportedOSPlatform ("tvos26.4")]
		public CTFontUIFontType UIFontType {
			get { return CTFontGetUIFontType (GetCheckedHandle ()); }
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern IntPtr CTFontCopyTraits (IntPtr font);
		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public CTFontTraits? GetTraits ()
		{
			var d = Runtime.GetNSObject<NSDictionary> (CTFontCopyTraits (Handle), true);
			if (d is null)
				return null;
			return new CTFontTraits (d);
		}

		#endregion

		#region Font Names
		[DllImport (Constants.CoreTextLibrary)]
		static extern IntPtr CTFontCopyPostScriptName (IntPtr font);
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public string? PostScriptName {
			get { return CFString.FromHandle (CTFontCopyPostScriptName (Handle), releaseHandle: true); }
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern /* CFStringRef __nonnull */ IntPtr CTFontCopyFamilyName (
			/* CTFontRef __nonnull */ IntPtr font);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public string? FamilyName {
			get { return CFString.FromHandle (CTFontCopyFamilyName (Handle), releaseHandle: true); }
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern /* CFStringRef __nonnull */ IntPtr CTFontCopyFullName (
			/* CTFontRef __nonnull */ IntPtr font);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public string? FullName {
			get { return CFString.FromHandle (CTFontCopyFullName (Handle), releaseHandle: true); }
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern /* CFStringRef __nonnull */ IntPtr CTFontCopyDisplayName (
			/* CTFontRef __nonnull */ IntPtr font);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public string? DisplayName {
			get { return CFString.FromHandle (CTFontCopyDisplayName (Handle), releaseHandle: true); }
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern IntPtr CTFontCopyName (IntPtr font, IntPtr nameKey);
		/// <param name="nameKey">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public string? GetName (CTFontNameKey nameKey)
		{
			var id = CTFontNameKeyId.ToId (nameKey);
			string? name = CFString.FromHandle (CTFontCopyName (Handle, id.GetHandle ()), releaseHandle: true);
			GC.KeepAlive (id);
			return name;
		}

		[DllImport (Constants.CoreTextLibrary)]
		unsafe static extern IntPtr CTFontCopyLocalizedName (IntPtr font, IntPtr nameKey, IntPtr* actualLanguage);

		/// <param name="nameKey">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public string? GetLocalizedName (CTFontNameKey nameKey)
		{
			return GetLocalizedName (nameKey, out _);
		}

		/// <param name="nameKey">To be added.</param>
		///         <param name="actualLanguage">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public string? GetLocalizedName (CTFontNameKey nameKey, out string? actualLanguage)
		{
			IntPtr actual;
			string? ret;
			unsafe {
				var id = CTFontNameKeyId.ToId (nameKey);
				ret = CFString.FromHandle (CTFontCopyLocalizedName (Handle, id.GetHandle (), &actual), releaseHandle: true);
				GC.KeepAlive (id);
			}
			actualLanguage = CFString.FromHandle (actual, releaseHandle: true);
			return ret;
		}
		#endregion

		#region Font Encoding
		[DllImport (Constants.CoreTextLibrary)]
		static extern /* CFCharacterSetRef __nonnull */ IntPtr CTFontCopyCharacterSet (
			/* CTFontRef __nonnull */ IntPtr font);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public NSCharacterSet? CharacterSet {
			get {
				return Runtime.GetNSObject<NSCharacterSet> (CTFontCopyCharacterSet (Handle), true);
			}
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern uint CTFontGetStringEncoding (IntPtr font);
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public uint StringEncoding {
			get { return CTFontGetStringEncoding (Handle); }
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern IntPtr CTFontCopySupportedLanguages (IntPtr font);
		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public string? [] GetSupportedLanguages ()
		{
			var cfArrayRef = CTFontCopySupportedLanguages (Handle);
			if (cfArrayRef == IntPtr.Zero)
				return Array.Empty<string> ();
			return CFArray.StringArrayFromHandle (cfArrayRef, true)!;
		}

		[DllImport (Constants.CoreTextLibrary, CharSet = CharSet.Unicode)]
		unsafe static extern byte CTFontGetGlyphsForCharacters (IntPtr font, ushort* characters, CGGlyph* glyphs, nint count);

		public bool GetGlyphsForCharacters (char [] characters, CGGlyph [] glyphs, nint count)
		{
			AssertCount (count);
			AssertLength ("characters", characters, count);
			AssertLength ("glyphs", characters, count);

			unsafe {
				fixed (char* charactersPtr = characters) {
					fixed (CGGlyph* glyphsPtr = glyphs) {
						return CTFontGetGlyphsForCharacters (Handle, (ushort*) charactersPtr, glyphsPtr, count) != 0;
					}
				}
			}
		}

		/// <param name="characters">To be added.</param>
		///         <param name="glyphs">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public bool GetGlyphsForCharacters (char [] characters, CGGlyph [] glyphs)
		{
			return GetGlyphsForCharacters (characters, glyphs, Math.Min (characters.Length, glyphs.Length));
		}

		[SupportedOSPlatform ("tvos")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[DllImport (Constants.CoreTextLibrary)]
		static extern unsafe /* CFStringRef _Nullable */ IntPtr CTFontCopyNameForGlyph (/* CTFontRef */ IntPtr font, CGGlyph glyph);

		[SupportedOSPlatform ("tvos")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		public string? GetGlyphName (CGGlyph glyph)
		{
			return CFString.FromHandle (CTFontCopyNameForGlyph (Handle, glyph), releaseHandle: true);
		}

		static void AssertCount (nint count)
		{
			if (count < 0)
				throw new ArgumentOutOfRangeException (nameof (count), "cannot be negative");
		}

		static void AssertLength<T> (string name, T []? array, nint count)
		{
			AssertLength (name, array, count, false);
		}

		static void AssertLength<T> (string name, T []? array, nint count, bool canBeNull)
		{
			if (canBeNull && array is null)
				return;
			if (array is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (name));
			if (array.Length < count)
				throw new ArgumentException (string.Format ("{0}.Length cannot be < count", name), name);
		}
		#endregion

		#region Font Metrics
		[DllImport (Constants.CoreTextLibrary)]
		static extern nfloat CTFontGetAscent (/* CTFontRef __nonnull */ IntPtr font);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public nfloat AscentMetric {
			get { return CTFontGetAscent (Handle); }
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern nfloat CTFontGetDescent (/* CTFontRef __nonnull */ IntPtr font);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public nfloat DescentMetric {
			get { return CTFontGetDescent (Handle); }
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern nfloat CTFontGetLeading (/* CTFontRef __nonnull */ IntPtr font);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public nfloat LeadingMetric {
			get { return CTFontGetLeading (Handle); }
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern uint CTFontGetUnitsPerEm (IntPtr font);
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public uint UnitsPerEmMetric {
			get { return CTFontGetUnitsPerEm (Handle); }
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern /* CFIndex */ nint CTFontGetGlyphCount (/* CTFontRef __nonnull */ IntPtr font);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public nint GlyphCount {
			get { return CTFontGetGlyphCount (Handle); }
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern CGRect CTFontGetBoundingBox (/* CTFontRef __nonnull */ IntPtr font);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public CGRect BoundingBox {
			get { return CTFontGetBoundingBox (Handle); }
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern nfloat CTFontGetUnderlinePosition (IntPtr font);
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public nfloat UnderlinePosition {
			get { return CTFontGetUnderlinePosition (Handle); }
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern nfloat CTFontGetUnderlineThickness (IntPtr font);
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public nfloat UnderlineThickness {
			get { return CTFontGetUnderlineThickness (Handle); }
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern nfloat CTFontGetSlantAngle (IntPtr font);
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public nfloat SlantAngle {
			get { return CTFontGetSlantAngle (Handle); }
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern nfloat CTFontGetCapHeight (/* CTFontRef __nonnull */ IntPtr font);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public nfloat CapHeightMetric {
			get { return CTFontGetCapHeight (Handle); }
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern nfloat CTFontGetXHeight (IntPtr font);
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public nfloat XHeightMetric {
			get { return CTFontGetXHeight (Handle); }
		}
		#endregion

		#region Font Glyphs
		[DllImport (Constants.CoreTextLibrary)]
		static extern CGGlyph CTFontGetGlyphWithName (/* CTFontRef __nonnull */ IntPtr font,
			/* CFStringRef __nonnull */ IntPtr glyphName);

		/// <param name="glyphName">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public CGGlyph GetGlyphWithName (string glyphName)
		{
			if (glyphName is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (glyphName));
			var nameHandle = CFString.CreateNative (glyphName);
			try {
				return CTFontGetGlyphWithName (Handle, nameHandle);
			} finally {
				CFString.ReleaseNative (nameHandle);
			}
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern CGRect CTFontGetBoundingRectsForGlyphs (IntPtr font, CTFontOrientation orientation, [In] CGGlyph [] glyphs, [Out] CGRect []? boundingRects, nint count);
		public CGRect GetBoundingRects (CTFontOrientation orientation, CGGlyph [] glyphs, CGRect []? boundingRects, nint count)
		{
			AssertCount (count);
			AssertLength ("glyphs", glyphs, count);
			AssertLength ("boundingRects", boundingRects, count, true);

			return CTFontGetBoundingRectsForGlyphs (Handle, orientation, glyphs, boundingRects, count);
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern CGRect CTFontGetOpticalBoundsForGlyphs (IntPtr font, [In] CGGlyph [] glyphs, [Out] CGRect [] boundingRects, nint count, nuint options);

		public CGRect GetOpticalBounds (CGGlyph [] glyphs, CGRect [] boundingRects, nint count, CTFontOptions options = 0)
		{
			AssertCount (count);
			AssertLength ("glyphs", glyphs, count);
			AssertLength ("boundingRects", boundingRects, count, true);

			return CTFontGetOpticalBoundsForGlyphs (Handle, glyphs, boundingRects, count, (nuint) (ulong) options);
		}

		/// <param name="orientation">To be added.</param>
		///         <param name="glyphs">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public CGRect GetBoundingRects (CTFontOrientation orientation, CGGlyph [] glyphs)
		{
			if (glyphs is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (glyphs));
			return GetBoundingRects (orientation, glyphs, null, glyphs.Length);
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern double CTFontGetAdvancesForGlyphs (IntPtr font, CTFontOrientation orientation, [In] CGGlyph [] glyphs, [Out] CGSize []? advances, nint count);
		public double GetAdvancesForGlyphs (CTFontOrientation orientation, CGGlyph [] glyphs, CGSize []? advances, nint count)
		{
			AssertCount (count);
			AssertLength ("glyphs", glyphs, count);
			AssertLength ("advances", advances, count, true);

			return CTFontGetAdvancesForGlyphs (Handle, orientation, glyphs, advances, count);
		}

		/// <param name="orientation">To be added.</param>
		///         <param name="glyphs">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public double GetAdvancesForGlyphs (CTFontOrientation orientation, CGGlyph [] glyphs)
		{
			if (glyphs is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (glyphs));
			return GetAdvancesForGlyphs (orientation, glyphs, null, glyphs.Length);
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern void CTFontGetVerticalTranslationsForGlyphs (IntPtr font, [In] CGGlyph [] glyphs, [Out] CGSize [] translations, nint count);
		public void GetVerticalTranslationsForGlyphs (CGGlyph [] glyphs, CGSize [] translations, nint count)
		{
			AssertCount (count);
			AssertLength ("glyphs", glyphs, count);
			AssertLength ("translations", translations, count);

			CTFontGetVerticalTranslationsForGlyphs (Handle, glyphs, translations, count);
		}

		/// <param name="glyph">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public CGPath? GetPathForGlyph (CGGlyph glyph)
		{
			IntPtr h;
			unsafe {
				h = CTFontCreatePathForGlyph (Handle, glyph, null);
			}
			if (h == IntPtr.Zero)
				return null;
			return new CGPath (h, true);
		}

		[DllImport (Constants.CoreTextLibrary)]
		unsafe static extern IntPtr CTFontCreatePathForGlyph (IntPtr font, CGGlyph glyph, CGAffineTransform* transform);
		/// <summary>Creates the outline path for a glyph, applying the specified transform.</summary>
		/// <param name="glyph">The glyph whose outline to retrieve.</param>
		/// <param name="transform">The transform to apply to the glyph path. This value is not modified.</param>
		/// <returns>The transformed glyph outline, or <see langword="null" /> if the glyph does not exist or has no outline.</returns>
#if XAMCORE_5_0
		public CGPath? GetPathForGlyph (CGGlyph glyph, in CGAffineTransform transform)
#else
		public CGPath? GetPathForGlyph (CGGlyph glyph, ref CGAffineTransform transform)
#endif
		{
			IntPtr h;
			unsafe {
				fixed (CGAffineTransform* transformPtr = &transform) {
					h = CTFontCreatePathForGlyph (Handle, glyph, transformPtr);
				}
			}
			if (h == IntPtr.Zero)
				return null;
			return new CGPath (h, true);
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern void CTFontDrawGlyphs (/* CTFontRef __nonnull */ IntPtr font,
			[In] CGGlyph [] glyphs, [In] CGPoint [] positions, nint count,
			/* CGContextRef __nonnull */ IntPtr context);

		/// <param name="context">To be added.</param>
		///         <param name="glyphs">To be added.</param>
		///         <param name="positions">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public void DrawGlyphs (CGContext context, CGGlyph [] glyphs, CGPoint [] positions)
		{
			if (context is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (context));
			if (glyphs is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (glyphs));
			if (positions is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (positions));
			int gl = glyphs.Length;
			if (gl != positions.Length)
				throw new ArgumentException ("array sizes fo context and glyphs differ");
			CTFontDrawGlyphs (Handle, glyphs, positions, gl, context.Handle);
			GC.KeepAlive (context);
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern unsafe nint CTFontGetLigatureCaretPositions (IntPtr handle, CGGlyph glyph, [Out] nfloat* positions, nint max);

		public nint GetLigatureCaretPositions (CGGlyph glyph, nfloat [] positions)
		{
			if (positions is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (positions));
			unsafe {
				fixed (nfloat* positionsPtr = positions) {
					return CTFontGetLigatureCaretPositions (Handle, glyph, positionsPtr, positions.Length);
				}
			}
		}
		#endregion

		#region Font Variations
		[DllImport (Constants.CoreTextLibrary)]
		static extern IntPtr CTFontCopyVariationAxes (IntPtr font);
		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public CTFontVariationAxes [] GetVariationAxes ()
		{
			var cfArrayRef = CTFontCopyVariationAxes (Handle);
			return NSArray.NonNullDictionaryArrayFromHandleDropNullElements (cfArrayRef, d => new CTFontVariationAxes (d), true);
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern IntPtr CTFontCopyVariation (IntPtr font);
		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public CTFontVariation? GetVariation ()
		{
			var cfDictionaryRef = CTFontCopyVariation (Handle);
			if (cfDictionaryRef == IntPtr.Zero)
				return null;
			return new CTFontVariation (Runtime.GetNSObject<NSDictionary> (cfDictionaryRef)!);
		}
		#endregion

		#region Font Features
		[DllImport (Constants.CoreTextLibrary)]
		static extern /* CFArrayRef __nullable */ IntPtr CTFontCopyFeatures (
			/* CTFontRef __nonnull */ IntPtr font);

		// Always returns only default features
		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public CTFontFeatures [] GetFeatures ()
		{
			var cfArrayRef = CTFontCopyFeatures (Handle);
			return NSArray.NonNullDictionaryArrayFromHandleDropNullElements (cfArrayRef,
					d => new CTFontFeatures (d), true);
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern /* CFArrayRef __nullable */ IntPtr CTFontCopyFeatureSettings (
			/* CTFontRef __nonnull */ IntPtr font);

		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public CTFontFeatureSettings [] GetFeatureSettings ()
		{
			var cfArrayRef = CTFontCopyFeatureSettings (Handle);
			return NSArray.NonNullDictionaryArrayFromHandleDropNullElements (cfArrayRef,
					d => new CTFontFeatureSettings (d), true);
		}
		#endregion

		#region Font Conversion
		[DllImport (Constants.CoreTextLibrary)]
		static extern IntPtr CTFontCopyGraphicsFont (IntPtr font, IntPtr attributes);
		/// <param name="attributes">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public CGFont? ToCGFont (CTFontDescriptor? attributes)
		{
			var h = CTFontCopyGraphicsFont (Handle, attributes.GetHandle ());
			GC.KeepAlive (attributes);
			if (h == IntPtr.Zero)
				return null;
			return new CGFont (h, true);
		}

		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public CGFont? ToCGFont ()
		{
			return ToCGFont (null);
		}
		#endregion

		#region Font Tables
		[DllImport (Constants.CoreTextLibrary)]
		static extern /* CFArrayRef __nullable */ IntPtr CTFontCopyAvailableTables (
			/* CTFontRef __nonnull */ IntPtr font, CTFontTableOptions options);

		/// <param name="options">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public CTFontTable [] GetAvailableTables (CTFontTableOptions options)
		{
			var cfArrayRef = CTFontCopyAvailableTables (Handle, options);
			return NSArray.NonNullArrayFromHandle (cfArrayRef, v => {
				return (CTFontTable) (uint) (IntPtr) v;
			}, true);
		}

		[DllImport (Constants.CoreTextLibrary)]
		static extern IntPtr CTFontCopyTable (IntPtr font, CTFontTable table, CTFontTableOptions options);
		/// <param name="table">To be added.</param>
		///         <param name="options">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public NSData? GetFontTableData (CTFontTable table, CTFontTableOptions options)
		{
			var cfDataRef = CTFontCopyTable (Handle, table, options);
			return Runtime.GetNSObject<NSData> (cfDataRef, true);
		}
		#endregion

		#region
		[DllImport (Constants.CoreTextLibrary)]
		extern static /* CFArrayRef __nullable */ IntPtr CTFontCopyDefaultCascadeListForLanguages (
			/* CTFontRef __nonnull */ IntPtr font, /* CFArrayRef __nullable */ IntPtr languagePrefList);

		/// <param name="languages">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public CTFontDescriptor? []? GetDefaultCascadeList (string []? languages)
		{
			using (var arr = NSArray.FromNullableStrings (languages)) {
				var h = CTFontCopyDefaultCascadeListForLanguages (Handle, arr.GetHandle ());
				return CFArray.ArrayFromHandleFunc<CTFontDescriptor> (h,
					(handle) => new CTFontDescriptor (handle, false), true);
			}
		}

		#endregion

		[SupportedOSPlatform ("ios18.0")]
		[SupportedOSPlatform ("maccatalyst18.0")]
		[SupportedOSPlatform ("macos15.0")]
		[SupportedOSPlatform ("tvos18.0")]
		[DllImport (Constants.CoreTextLibrary)]
		extern static /* CGRect */ CGRect CTFontGetTypographicBoundsForAdaptiveImageProvider (
			/* CTFontRef */ IntPtr font,
			/* id<CTAdaptiveImageProviding> __Nullable */ IntPtr provider);

		/// <summary>Computes metrics that clients performing their own typesetting of an adaptive image glyph need.</summary>
		/// <returns>The typographic bounds in points expressed as a rectangle, where the rectangle's Width property corresponds to the advance width, the rectangle's Bottom property corresponds to the ascent (above the baseline), and Top property corresponds to the descent (below the baseline).</returns>
		/// <param name="provider">The adaptive image provider used during the computation. If null, then default results will be returned, on the assumption that an image is not yet available.</param>
		[SupportedOSPlatform ("ios18.0")]
		[SupportedOSPlatform ("maccatalyst18.0")]
		[SupportedOSPlatform ("macos15.0")]
		[SupportedOSPlatform ("tvos18.0")]
		public CGRect GetTypographicBoundsForAdaptiveImageProvider (ICTAdaptiveImageProviding? provider)
		{
			CGRect result = CTFontGetTypographicBoundsForAdaptiveImageProvider (Handle, provider.GetHandle ());
			GC.KeepAlive (provider);
			return result;
		}

		[SupportedOSPlatform ("ios18.0")]
		[SupportedOSPlatform ("maccatalyst18.0")]
		[SupportedOSPlatform ("macos15.0")]
		[SupportedOSPlatform ("tvos18.0")]
		[DllImport (Constants.CoreTextLibrary)]
		extern static void CTFontDrawImageFromAdaptiveImageProviderAtPoint (
			/* CTFontRef */ IntPtr font,
			/* id<CTAdaptiveImageProviding> __Nullable */ IntPtr provider,
			/* CGPoint */ CGPoint point,
			/* CGContexRef */ IntPtr context);

		/// <summary>Draws the image for an adaptive image glyph at the given point.</summary>
		/// <param name="provider">The adaptive image provider used during the rendering.</param>
		/// <param name="point">The adaptive image glyph is rendered relative to this point.</param>
		/// <param name="context">The <see cref="CoreGraphics.CGBitmapContext" /> where the adaptive image glyph is drawn.</param>
		[SupportedOSPlatform ("ios18.0")]
		[SupportedOSPlatform ("maccatalyst18.0")]
		[SupportedOSPlatform ("macos15.0")]
		[SupportedOSPlatform ("tvos18.0")]
		public void DrawImage (ICTAdaptiveImageProviding provider, CGPoint point, CGContext context)
		{
			CTFontDrawImageFromAdaptiveImageProviderAtPoint (Handle, provider.GetNonNullHandle (nameof (provider)), point, context.GetNonNullHandle (nameof (context)));
			GC.KeepAlive (provider);
			GC.KeepAlive (context);
		}

		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
		[DllImport (Constants.CoreTextLibrary)]
		extern static byte CTFontHasTable (
			/* CTFontRef */ IntPtr font,
			/* CTFontTableTag */ CTFontTable tag);

		/// <summary>Checks whether a table is present in a font.</summary>
		/// <param name="tag">The table identifier to check for.</param>
		/// <returns>Whether the table is present in the font or not.</returns>
		/// <remarks>The check behaves as if <see cref="CTFontTableOptions.None" /> was specified.</remarks>
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("tvos")]
		public bool HasTable (CTFontTable tag)
		{
			return CTFontHasTable (GetCheckedHandle (), tag) != 0;
		}


		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public override string? ToString ()
		{
			return FullName;
		}

		/// <summary>Type identifier for the CoreText.CTFont type.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>
		///           <para>The returned token is the CoreFoundation type identifier (CFType) that has been assigned to this class.</para>
		///           <para>This can be used to determine type identity between different CoreFoundation objects.</para>
		///           <para>You can retrieve the type of a CoreFoundation object by invoking the <see cref="CoreFoundation.CFType.GetTypeID(System.IntPtr)" /> on the native handle of the object</para>
		///           <example>
		///             <code lang="csharp lang-csharp"><![CDATA[bool isCTFont = (CFType.GetTypeID (foo.Handle) == CTFont.GetTypeID ());]]></code>
		///           </example>
		///         </remarks>
		[DllImport (Constants.CoreTextLibrary, EntryPoint = "CTFontGetTypeID")]
		public extern static nint GetTypeID ();
	}
}
