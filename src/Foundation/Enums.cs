
namespace Foundation {

#if !XAMCORE_5_0
	// Utility enum, ObjC uses NSString
	/// <summary>An enumeration of known document types. Used with the <see cref="Foundation.NSAttributedStringDocumentAttributes.DocumentType" /> property.</summary>
	public enum NSDocumentType {
		/// <summary>The document type is unknown.</summary>
		Unknown = -1,
		/// <summary>Plain text.</summary>
		PlainText,
		/// <summary>Rich Text Format (RTF).</summary>
		RTF,
		/// <summary>Rich Text Format with attachments (RTFD).</summary>
		RTFD,
		/// <summary>HTML.</summary>
		HTML,
		/// <summary>The classic Mac OS SimpleText format.</summary>
		[NoiOS, NoTV, NoMacCatalyst]
		MacSimpleText,
		/// <summary>Microsoft Word document format (<c>.doc</c>).</summary>
		[NoiOS, NoTV, NoMacCatalyst]
		DocFormat,
		/// <summary>Microsoft Word XML format (WordML).</summary>
		[NoiOS, NoTV, NoMacCatalyst]
		WordML,
		/// <summary>Office Open XML format (<c>.docx</c>).</summary>
		[NoiOS, NoTV, NoMacCatalyst]
		OfficeOpenXml,
		/// <summary>Web archive format.</summary>
		[NoiOS, NoTV, NoMacCatalyst]
		WebArchive,
		/// <summary>OpenDocument text format (<c>.odt</c>).</summary>
		[NoiOS, NoTV, NoMacCatalyst]
		OpenDocument,
	}
#endif // !XAMCORE_5_0

	// Utility enum, ObjC uses NSString
	/// <summary>An enumeration that specifies how a document is being viewed. Used with the <see cref="Foundation.NSAttributedStringDocumentAttributes.ViewMode" /> property.</summary>
	public enum NSDocumentViewMode {
		/// <summary>Displays the document in normal view mode.</summary>
		Normal,
		/// <summary>Displays the document in page layout mode.</summary>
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
		/// <summary>The mode used while waiting for a reply on an <c>NSConnection</c>.</summary>
		[Field ("NSConnectionReplyMode")]
		ConnectionReply = 2,

		/// <summary>The mode used while running a modal panel.</summary>
		[Field ("NSModalPanelRunLoopMode", "AppKit")]
		ModalPanel,

		/// <summary>The mode used while tracking events modally, such as during a mouse drag.</summary>
		[Field ("NSEventTrackingRunLoopMode", "AppKit")]
		EventTracking,
#else
		// iOS-specific Enums start in 100 to avoid conflicting with future extensions to MonoMac
		/// <summary>The NSRunLoop mode used when tracking controls. Use this to receive timers and events during UI tracking.</summary>
		[Field ("UITrackingRunLoopMode", "UIKit")]
		UITracking = 100,
#endif
		// If it is not part of these enumerations
		/// <summary>A run loop mode that is not represented by another value of this enumeration.</summary>
		[Field (null)]
		Other = 1000,
	}

	/// <summary>Enumerates download status values.</summary>
	public enum NSItemDownloadingStatus {
		/// <summary>The downloading status is unknown.</summary>
		[Field (null)]
		Unknown = -1,

		/// <summary>The local copy of the item is the most recent version.</summary>
		[Field ("NSMetadataUbiquitousItemDownloadingStatusCurrent")]
		Current,

		/// <summary>A local copy of the item exists, but it may not be the most recent version.</summary>
		[Field ("NSMetadataUbiquitousItemDownloadingStatusDownloaded")]
		Downloaded,

		/// <summary>The item has not been downloaded.</summary>
		[Field ("NSMetadataUbiquitousItemDownloadingStatusNotDownloaded")]
		NotDownloaded,
	}

	/// <summary>Specifies transliteration and character conversion operations for Foundation strings.</summary>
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

		/// <summary>Converts characters such as accented letters into hexadecimal XML character references. Printable ASCII, including XML markup characters, is unchanged.</summary>
		[Field ("NSStringTransformToXMLHex")]
		ToXmlHex,

		/// <summary>Converts characters such as accented letters into escape sequences containing their Unicode names. Printable ASCII is unchanged.</summary>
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

	/// <summary>Enumerates token classifications returned by <see cref="NSLinguisticTagger" />.</summary>
	public enum NSLinguisticTag {
		/// <summary>A token classified as a word.</summary>
		[Field ("NSLinguisticTagWord")]
		Word,

		/// <summary>A token made up of punctuation.</summary>
		[Field ("NSLinguisticTagPunctuation")]
		Punctuation,

		/// <summary>A token made up of whitespace.</summary>
		[Field ("NSLinguisticTagWhitespace")]
		Whitespace,

		/// <summary>A token that is not classified as a word, punctuation, or whitespace.</summary>
		[Field ("NSLinguisticTagOther")]
		Other,

		/// <summary>A word that names a person, place, thing, or idea.</summary>
		[Field ("NSLinguisticTagNoun")]
		Noun,

		/// <summary>A word that expresses an action, occurrence, or state.</summary>
		[Field ("NSLinguisticTagVerb")]
		Verb,

		/// <summary>A word that describes or modifies a noun.</summary>
		[Field ("NSLinguisticTagAdjective")]
		Adjective,

		/// <summary>A word that modifies a verb, adjective, or another adverb.</summary>
		[Field ("NSLinguisticTagAdverb")]
		Adverb,

		/// <summary>A word used in place of a noun or noun phrase.</summary>
		[Field ("NSLinguisticTagPronoun")]
		Pronoun,

		/// <summary>A word that specifies a noun's reference or quantity, such as an article.</summary>
		[Field ("NSLinguisticTagDeterminer")]
		Determiner,

		/// <summary>A grammatical particle, such as the infinitive marker "to" in English.</summary>
		[Field ("NSLinguisticTagParticle")]
		Particle,

		/// <summary>A word that expresses a relation, such as location or direction, to another part of a sentence.</summary>
		[Field ("NSLinguisticTagPreposition")]
		Preposition,

		/// <summary>A token that represents a number.</summary>
		[Field ("NSLinguisticTagNumber")]
		Number,

		/// <summary>A word that connects words, phrases, or clauses.</summary>
		[Field ("NSLinguisticTagConjunction")]
		Conjunction,

		/// <summary>A standalone expression such as "oh" or "wow".</summary>
		[Field ("NSLinguisticTagInterjection")]
		Interjection,

		/// <summary>A word that groups a noun by category, often when counting.</summary>
		[Field ("NSLinguisticTagClassifier")]
		Classifier,

		/// <summary>An expression whose meaning is not apparent from its individual words.</summary>
		[Field ("NSLinguisticTagIdiom")]
		Idiom,

		/// <summary>A word that does not fit another lexical category.</summary>
		[Field ("NSLinguisticTagOtherWord")]
		OtherWord,

		/// <summary>Punctuation that ends a sentence, such as a period or question mark.</summary>
		[Field ("NSLinguisticTagSentenceTerminator")]
		Terminator,

		/// <summary>A quotation mark that starts quoted text.</summary>
		[Field ("NSLinguisticTagOpenQuote")]
		OpenQuote,

		/// <summary>A quotation mark that ends quoted text.</summary>
		[Field ("NSLinguisticTagCloseQuote")]
		CloseQuote,

		/// <summary>Punctuation that starts a parenthetical expression.</summary>
		[Field ("NSLinguisticTagOpenParenthesis")]
		OpenParenthesis,

		/// <summary>Punctuation that ends a parenthetical expression.</summary>
		[Field ("NSLinguisticTagCloseParenthesis")]
		CloseParenthesis,

		/// <summary>Punctuation that joins parts of a word, such as a hyphen in a compound.</summary>
		[Field ("NSLinguisticTagWordJoiner")]
		WordJoiner,

		/// <summary>A dash used as punctuation, rather than to join parts of a word.</summary>
		[Field ("NSLinguisticTagDash")]
		Dash,

		/// <summary>Punctuation that does not fit another punctuation category. On macOS, this has the same native string as <see cref="Punctuation" /> and is read back as <see cref="Punctuation" />.</summary>
		[Field ("NSLinguisticTagOtherPunctuation")]
		OtherPunctuation,

		/// <summary>Whitespace that separates paragraphs.</summary>
		[Field ("NSLinguisticTagParagraphBreak")]
		ParagraphBreak,

		/// <summary>Whitespace that does not mark a paragraph break. On macOS, this has the same native string as <see cref="Whitespace" /> and is read back as <see cref="Whitespace" />.</summary>
		[Field ("NSLinguisticTagOtherWhitespace")]
		OtherWhitespace,

		/// <summary>A token identified as part of a person's name.</summary>
		[Field ("NSLinguisticTagPersonalName")]
		PersonalName,

		/// <summary>A token identified as part of an organization's name.</summary>
		[Field ("NSLinguisticTagOrganizationName")]
		OrganizationName,

		/// <summary>A token identified as part of a place name.</summary>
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
	[TV (15, 0), iOS (15, 0)]
	[Flags]
	[Native]
	public enum NSAttributedStringFormattingOptions : ulong {
		/// <summary>Inserts the attributes of the arguments without merging them with the attributes of the format string.</summary>
		InsertArgumentAttributesWithoutMerging = 1uL << 0,
		/// <summary>Adds the replacement index attribute to the text that replaces each format specifier.</summary>
		ApplyReplacementIndexAttribute = 1uL << 1,
	}

	/// <summary>Enumerates how much Markdown syntax is interpreted when creating an attributed string.</summary>
	[TV (15, 0), iOS (15, 0)]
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
	[TV (15, 0), iOS (15, 0)]
	[Native]
	public enum NSAttributedStringMarkdownParsingFailurePolicy : long {
		/// <summary>Parsing fails with an error.</summary>
		Error = 0,
		/// <summary>Returns the part of the string that was parsed, if possible.</summary>
		PartiallyParsedIfPossible = 1,
	}

	/// <summary>Enumerates grammatical genders.</summary>
	[TV (15, 0), iOS (15, 0)]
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
	[TV (15, 0), iOS (15, 0)]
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
	[TV (15, 0), iOS (15, 0)]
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
	[TV (15, 0), iOS (15, 0)]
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
	[TV (15, 0), iOS (15, 0)]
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
	[TV (15, 0), iOS (15, 0)]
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
	[TV (15, 0), iOS (15, 0)]
	[Native]
	public enum NSURLRequestAttribution : ulong {
		/// <summary>The request was made by the developer's code.</summary>
		Developer = 0,
		/// <summary>The request was made on behalf of a user action.</summary>
		User = 1,
	}
}
