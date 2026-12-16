
namespace Foundation {

#if !XAMCORE_5_0
	// Utility enum, ObjC uses NSString
	/// <summary>An enumeration of known document types. Used with the <see cref="Foundation.NSAttributedStringDocumentAttributes.DocumentType" /> property.</summary>
	public enum NSDocumentType {
		/// <summary>To be added.</summary>
		Unknown = -1,
		/// <summary>To be added.</summary>
		PlainText,
		/// <summary>To be added.</summary>
		RTF,
		/// <summary>To be added.</summary>
		RTFD,
		/// <summary>To be added.</summary>
		HTML,
		/// <summary>To be added.</summary>
		[NoiOS, NoTV, NoMacCatalyst]
		MacSimpleText,
		/// <summary>To be added.</summary>
		[NoiOS, NoTV, NoMacCatalyst]
		DocFormat,
		/// <summary>To be added.</summary>
		[NoiOS, NoTV, NoMacCatalyst]
		WordML,
		/// <summary>To be added.</summary>
		[NoiOS, NoTV, NoMacCatalyst]
		OfficeOpenXml,
		/// <summary>To be added.</summary>
		[NoiOS, NoTV, NoMacCatalyst]
		WebArchive,
		/// <summary>To be added.</summary>
		[NoiOS, NoTV, NoMacCatalyst]
		OpenDocument,
	}
#endif // !XAMCORE_5_0

	// Utility enum, ObjC uses NSString
	/// <summary>An enumeration that specifies how a document is being viewed. Used with the <see cref="Foundation.NSAttributedStringDocumentAttributes.ViewMode" /> property.</summary>
	public enum NSDocumentViewMode {
		/// <summary>To be added.</summary>
		Normal,
		/// <summary>To be added.</summary>
		PageLayout,

	}

	/// <summary>Run loop modes for <see cref="Foundation.NSRunLoop" />.</summary>
	public enum NSRunLoopMode {

		/// <summary>The default mode to handle input sources.   The most common run loop mode.</summary>
		[DefaultEnumValue]
		[Field ("NSDefaultRunLoopMode")]
		Default,

		/// <summary>Run loop mode constant used to run handlers in any of the declared “common” modes.</summary>
		[Field ("NSRunLoopCommonModes")]
		Common,

#if MONOMAC
		/// <summary>To be added.</summary>
		[Field ("NSConnectionReplyMode")]
		ConnectionReply = 2,

		/// <summary>To be added.</summary>
		[Field ("NSModalPanelRunLoopMode", "AppKit")]
		ModalPanel,

		/// <summary>To be added.</summary>
		[Field ("NSEventTrackingRunLoopMode", "AppKit")]
		EventTracking,
#else
		// iOS-specific Enums start in 100 to avoid conflicting with future extensions to MonoMac
		/// <summary>The NSRunLoop mode used when tracking controls. Use this to receive timers and events during UI tracking.</summary>
		[Field ("UITrackingRunLoopMode", "UIKit")]
		UITracking = 100,
#endif
		// If it is not part of these enumerations
		/// <summary>To be added.</summary>
		[Field (null)]
		Other = 1000,
	}

	/// <summary>Enumerates download status values.</summary>
	[MacCatalyst (13, 1)]
	public enum NSItemDownloadingStatus {
		/// <summary>To be added.</summary>
		[Field (null)]
		Unknown = -1,

		/// <summary>To be added.</summary>
		[Field ("NSMetadataUbiquitousItemDownloadingStatusCurrent")]
		Current,

		/// <summary>To be added.</summary>
		[Field ("NSMetadataUbiquitousItemDownloadingStatusDownloaded")]
		Downloaded,

		/// <summary>To be added.</summary>
		[Field ("NSMetadataUbiquitousItemDownloadingStatusNotDownloaded")]
		NotDownloaded,
	}

	/// <summary>Specifies transliteration and character conversion operations for Foundation strings.</summary>
	[MacCatalyst (13, 1)]
	public enum NSStringTransform {
		/// <summary>Transliterates Latin-script text into Japanese katakana.</summary>
		[Field ("NSStringTransformLatinToKatakana")]
		LatinToKatakana,

		/// <summary>Transliterates Latin-script text into Japanese hiragana.</summary>
		[Field ("NSStringTransformLatinToHiragana")]
		LatinToHiragana,

		/// <summary>Transliterates Latin-script text into Korean Hangul.</summary>
		[Field ("NSStringTransformLatinToHangul")]
		LatinToHangul,

		/// <summary>Transliterates Latin-script text into Arabic script.</summary>
		[Field ("NSStringTransformLatinToArabic")]
		LatinToArabic,

		/// <summary>Transliterates Latin-script text into Hebrew script.</summary>
		[Field ("NSStringTransformLatinToHebrew")]
		LatinToHebrew,

		/// <summary>Transliterates Latin-script text into Thai script.</summary>
		[Field ("NSStringTransformLatinToThai")]
		LatinToThai,

		/// <summary>Transliterates Latin-script text into Cyrillic script.</summary>
		[Field ("NSStringTransformLatinToCyrillic")]
		LatinToCyrillic,

		/// <summary>Transliterates Latin-script text into Greek script.</summary>
		[Field ("NSStringTransformLatinToGreek")]
		LatinToGreek,

		/// <summary>Transliterates text from supported scripts into Latin script.</summary>
		[Field ("NSStringTransformToLatin")]
		ToLatin,

		/// <summary>Romanizes Chinese characters using Mandarin Pinyin.</summary>
		[Field ("NSStringTransformMandarinToLatin")]
		MandarinToLatin,

		/// <summary>Converts Japanese hiragana to the corresponding katakana.</summary>
		[Field ("NSStringTransformHiraganaToKatakana")]
		HiraganaToKatakana,

		/// <summary>Converts fullwidth characters to their halfwidth equivalents where available.</summary>
		[Field ("NSStringTransformFullwidthToHalfwidth")]
		FullwidthToHalfwidth,

		/// <summary>Converts characters into hexadecimal XML character references.</summary>
		[Field ("NSStringTransformToXMLHex")]
		ToXmlHex,

		/// <summary>Converts characters into escape sequences containing their Unicode names.</summary>
		[Field ("NSStringTransformToUnicodeName")]
		ToUnicodeName,

		/// <summary>Removes nonspacing combining marks, including marks from decomposed characters.</summary>
		[Field ("NSStringTransformStripCombiningMarks")]
		StripCombiningMarks,

		/// <summary>Removes diacritics from characters.</summary>
		[Field ("NSStringTransformStripDiacritics")]
		StripDiacritics,
	}

	/// <summary>Specifies whether a URL session uses Multipath TCP and when it uses additional network paths.</summary>
	[NoTV, NoMac]
	[MacCatalyst (13, 1)]
	[Native]
	public enum NSUrlSessionMultipathServiceType : long {
		/// <summary>Uses a single network flow. This is the default.</summary>
		None = 0,
		/// <summary>Uses a secondary path when the primary path no longer performs adequately. Requires the Multipath entitlement.</summary>
		Handover = 1,
		/// <summary>Brings up a secondary path sooner than <see cref="Handover" /> when conditions such as latency or packet loss worsen. Requires the Multipath entitlement.</summary>
		Interactive = 2,
		/// <summary>Uses multiple paths at once to increase bandwidth. This mode is for experiments on devices configured for development.</summary>
		Aggregate = 3,
	}

	/// <summary>Enumerates classes of tags that are returned from a text classifier.</summary>
	public enum NSLinguisticTagScheme {
		/// <summary>Indicates that tokens will be tagged with information about whether they are words, whitespace, or punctuation.</summary>
		[Field ("NSLinguisticTagSchemeTokenType")]
		Token,

		/// <summary>Indicates that tokens will be returned for whether they are part of speech or whitespace, or their punctuation type if they are punctuation.</summary>
		[Field ("NSLinguisticTagSchemeLexicalClass")]
		LexicalClass,

		/// <summary>Indicates that tokens will be tagged as names of which they are a part.</summary>
		[Field ("NSLinguisticTagSchemeNameType")]
		Name,

		/// <summary>Indicates that tokens will be tagged those tags indicated by <see cref="Foundation.NSLinguisticTagScheme.LexicalClass" /> and <see cref="Foundation.NSLinguisticTagScheme.Name" />.</summary>
		[Field ("NSLinguisticTagSchemeNameTypeOrLexicalClass")]
		NameOrLexicalClass,

		/// <summary>Indicates that tokens will be tagged with their stem, if known.</summary>
		[Field ("NSLinguisticTagSchemeLemma")]
		Lemma,

		/// <summary>Indicates that tokens will be tagged with their language, if known.</summary>
		[Field ("NSLinguisticTagSchemeLanguage")]
		Language,

		/// <summary>Indicates that tokens will be tagged with the script in which they were written.</summary>
		[Field ("NSLinguisticTagSchemeScript")]
		Script,
	}

	/// <summary>Contains read-only static properties corresponding to the parts of speech recognized by a <see cref="Foundation.NSLinguisticTagger" />.</summary>
	/// <summary>Enumerates tag values for linguistic units.</summary>
	public enum NSLinguisticTag {
		[Field ("NSLinguisticTagWord")]
		Word,

		[Field ("NSLinguisticTagPunctuation")]
		Punctuation,

		[Field ("NSLinguisticTagWhitespace")]
		Whitespace,

		[Field ("NSLinguisticTagOther")]
		Other,

		[Field ("NSLinguisticTagNoun")]
		Noun,

		[Field ("NSLinguisticTagVerb")]
		Verb,

		[Field ("NSLinguisticTagAdjective")]
		Adjective,

		[Field ("NSLinguisticTagAdverb")]
		Adverb,

		[Field ("NSLinguisticTagPronoun")]
		Pronoun,

		[Field ("NSLinguisticTagDeterminer")]
		Determiner,

		[Field ("NSLinguisticTagParticle")]
		Particle,

		[Field ("NSLinguisticTagPreposition")]
		Preposition,

		[Field ("NSLinguisticTagNumber")]
		Number,

		[Field ("NSLinguisticTagConjunction")]
		Conjunction,

		[Field ("NSLinguisticTagInterjection")]
		Interjection,

		[Field ("NSLinguisticTagClassifier")]
		Classifier,

		[Field ("NSLinguisticTagIdiom")]
		Idiom,

		[Field ("NSLinguisticTagOtherWord")]
		OtherWord,

		[Field ("NSLinguisticTagSentenceTerminator")]
		Terminator,

		[Field ("NSLinguisticTagOpenQuote")]
		OpenQuote,

		[Field ("NSLinguisticTagCloseQuote")]
		CloseQuote,

		[Field ("NSLinguisticTagOpenParenthesis")]
		OpenParenthesis,

		[Field ("NSLinguisticTagCloseParenthesis")]
		CloseParenthesis,

		[Field ("NSLinguisticTagWordJoiner")]
		WordJoiner,

		[Field ("NSLinguisticTagDash")]
		Dash,

		[Field ("NSLinguisticTagOtherPunctuation")]
		OtherPunctuation,

		[Field ("NSLinguisticTagParagraphBreak")]
		ParagraphBreak,

		[Field ("NSLinguisticTagOtherWhitespace")]
		OtherWhitespace,

		[Field ("NSLinguisticTagPersonalName")]
		PersonalName,

		[Field ("NSLinguisticTagOrganizationName")]
		OrganizationName,

		[Field ("NSLinguisticTagPlaceName")]
		PlaceName,
	}

	/// <summary>Enumerates the options for enumerating the substrings of a string.</summary>
	[Flags]
	[Native]
	public enum NSStringEnumerationOptions : ulong {
		/// <summary>Enumerates by line.</summary>
		ByLines = 0x0,
		/// <summary>Enumerates by paragraph.</summary>
		ByParagraphs = 0x1,
		/// <summary>Enumerates by composed character sequence.</summary>
		ByComposedCharacterSequences = 0x2,
		/// <summary>Enumerates by word.</summary>
		ByWords = 0x3,
		/// <summary>Enumerates by sentence.</summary>
		BySentences = 0x4,
		/// <summary>Enumerates by the positions where the caret can be placed.</summary>
		ByCaretPositions = 0x5,
		/// <summary>Enumerates by the clusters of characters that are deleted together.</summary>
		ByDeletionClusters = 0x6,
		/// <summary>Enumerates in reverse order.</summary>
		Reverse = 1uL << 8,
		/// <summary>Doesn't provide the substring to the enumeration block, only its range.</summary>
		SubstringNotRequired = 1uL << 9,
		/// <summary>Uses the current locale when determining the substring boundaries.</summary>
		Localized = 1uL << 10,
	}

	/// <summary>Enumerates the options for creating an attributed string from a format string.</summary>
	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Flags]
	[Native]
	public enum NSAttributedStringFormattingOptions : ulong {
		/// <summary>Inserts the attributes of the arguments without merging them with the attributes of the format string.</summary>
		InsertArgumentAttributesWithoutMerging = 1uL << 0,
		/// <summary>Adds the replacement index attribute to the text that replaces each format specifier.</summary>
		ApplyReplacementIndexAttribute = 1uL << 1,
	}

	/// <summary>Enumerates how much Markdown syntax is interpreted when creating an attributed string.</summary>
	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum NSAttributedStringMarkdownInterpretedSyntax : long {
		/// <summary>Interprets all Markdown syntax, including block-level elements.</summary>
		Full = 0,
		/// <summary>Interprets only inline Markdown syntax, and collapses whitespace.</summary>
		InlineOnly = 1,
		/// <summary>Interprets only inline Markdown syntax, and preserves whitespace.</summary>
		InlineOnlyPreservingWhitespace = 2,
	}

	/// <summary>Enumerates what happens when Markdown can't be parsed.</summary>
	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum NSAttributedStringMarkdownParsingFailurePolicy : long {
		/// <summary>Parsing fails with an error.</summary>
		Error = 0,
		/// <summary>Returns the part of the string that was parsed, if possible.</summary>
		PartiallyParsedIfPossible = 1,
	}

	/// <summary>Enumerates grammatical genders.</summary>
	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum NSGrammaticalGender : long {
		/// <summary>The gender isn't set.</summary>
		NotSet = 0,
		/// <summary>Feminine.</summary>
		Feminine,
		/// <summary>Masculine.</summary>
		Masculine,
		/// <summary>Neuter.</summary>
		Neuter,
	}

	/// <summary>Enumerates grammatical numbers.</summary>
	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum NSGrammaticalNumber : long {
		/// <summary>The number isn't set.</summary>
		NotSet = 0,
		/// <summary>Singular.</summary>
		Singular,
		/// <summary>The form used for zero.</summary>
		Zero,
		/// <summary>Plural.</summary>
		Plural,
		/// <summary>The plural form used for two.</summary>
		PluralTwo,
		/// <summary>The plural form used for a few.</summary>
		PluralFew,
		/// <summary>The plural form used for many.</summary>
		PluralMany,
	}

	/// <summary>Enumerates grammatical parts of speech.</summary>
	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum NSGrammaticalPartOfSpeech : long {
		/// <summary>The part of speech isn't set.</summary>
		NotSet = 0,
		/// <summary>A determiner.</summary>
		Determiner,
		/// <summary>A pronoun.</summary>
		Pronoun,
		/// <summary>A letter.</summary>
		Letter,
		/// <summary>An adverb.</summary>
		Adverb,
		/// <summary>A particle.</summary>
		Particle,
		/// <summary>An adjective.</summary>
		Adjective,
		/// <summary>An adposition.</summary>
		Adposition,
		/// <summary>A verb.</summary>
		Verb,
		/// <summary>A noun.</summary>
		Noun,
		/// <summary>A conjunction.</summary>
		Conjunction,
		/// <summary>A numeral.</summary>
		Numeral,
		/// <summary>An interjection.</summary>
		Interjection,
		/// <summary>A preposition.</summary>
		Preposition,
		/// <summary>An abbreviation.</summary>
		Abbreviation,
	}

	/// <summary>Enumerates the presentation intents of inline text in an attributed string.</summary>
	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum NSInlinePresentationIntent : ulong {
		/// <summary>Emphasized text, usually shown in italics.</summary>
		Emphasized = 1uL << 0,
		/// <summary>Strongly emphasized text, usually shown in bold.</summary>
		StronglyEmphasized = 1uL << 1,
		/// <summary>Code text.</summary>
		Code = 1uL << 2,
		/// <summary>Text with a strikethrough.</summary>
		Strikethrough = 1uL << 5,
		/// <summary>A soft line break.</summary>
		SoftBreak = 1uL << 6,
		/// <summary>A hard line break.</summary>
		LineBreak = 1uL << 7,
		/// <summary>Inline HTML.</summary>
		InlineHTML = 1uL << 8,
		/// <summary>A block of HTML.</summary>
		BlockHTML = 1uL << 9,
	}

	/// <summary>Enumerates the kinds of block-level presentation intents in an attributed string.</summary>
	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum NSPresentationIntentKind : long {
		/// <summary>A paragraph.</summary>
		Paragraph,
		/// <summary>A header.</summary>
		Header,
		/// <summary>An ordered list.</summary>
		OrderedList,
		/// <summary>An unordered list.</summary>
		UnorderedList,
		/// <summary>An item in a list.</summary>
		ListItem,
		/// <summary>A block of code.</summary>
		CodeBlock,
		/// <summary>A block quote.</summary>
		BlockQuote,
		/// <summary>A thematic break, such as a horizontal rule.</summary>
		ThematicBreak,
		/// <summary>A table.</summary>
		Table,
		/// <summary>The header row of a table.</summary>
		TableHeaderRow,
		/// <summary>A row of a table.</summary>
		TableRow,
		/// <summary>A cell of a table.</summary>
		TableCell,
	}

	/// <summary>Enumerates the alignment of the content of a table column.</summary>
	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum NSPresentationIntentTableColumnAlignment : long {
		/// <summary>Content is aligned to the left.</summary>
		Left,
		/// <summary>Content is centered.</summary>
		Center,
		/// <summary>Content is aligned to the right.</summary>
		Right,
	}

	/// <summary>Enumerates who a URL request is attributed to.</summary>
	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	public enum NSURLRequestAttribution : ulong {
		/// <summary>The request was made by the developer's code.</summary>
		Developer = 0,
		/// <summary>The request was made on behalf of a user action.</summary>
		User = 1,
	}
}
