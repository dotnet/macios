// Copyright 2018-2019 Microsoft, Corp.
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

using System.ComponentModel;
using CoreML;

namespace NaturalLanguage {

	/// <summary>Determines the most likely language in which a text is written.</summary>
	[DisableDefaultCtor] // designated
	[BaseType (typeof (NSObject))]
	interface NLLanguageRecognizer {

		/// <summary>Creates a new <see cref="NaturalLanguage.NLLanguageRecognizer" /> with default values.</summary>
		[DesignatedInitializer]
		[Export ("init")]
		NativeHandle Constructor ();

		[Static]
		[Internal]
		[Export ("dominantLanguageForString:")]
		[return: NullAllowed]
		NSString _GetDominantLanguage (IntPtr @string);

		/// <summary>Evaluates <paramref name="string" /> to determine the language it was most likely to have been written in.</summary>
		/// <param name="string">The text to process.</param>
		/// <remarks>Call this method once for each piece of text to analyze. Call <see cref="Reset" /> before analyzing unrelated text.</remarks>
		[Export ("processString:")]
		void Process (string @string);

		/// <summary>Resets the recognizer, discarding recognition results and any text supplied to <see cref="NaturalLanguage.NLLanguageRecognizer.Process(System.String)" />.</summary>
		[Export ("reset")]
		void Reset ();

		[Internal]
		[NullAllowed, Export ("dominantLanguage")]
		NSString _DominantLanguage { get; }

		/// <summary>Gets the language in which the text that was analyzed with <see cref="NaturalLanguage.NLLanguageRecognizer.Process(System.String)" /> was most likely written.</summary>
		/// <value>The language in which the text was most likely written, or <see cref="NLLanguage.Unevaluated" /> if no language was identified.</value>
		[Wrap ("NLLanguageExtensions.GetValue (_DominantLanguage)")]
		NLLanguage DominantLanguage { get; }

		// left in case the user does not want to get a c# dict
		/// <summary>Returns a dictionary of probabilities, keyed by language, that describes the most likely languages in which the text that was analyzed with <see cref="NaturalLanguage.NLLanguageRecognizer.Process(System.String)" /> was written.</summary>
		/// <param name="maxHypotheses">The maximum number of hypotheses to return.</param>
		/// <returns>A dictionary of probabilities, keyed by language identifier.</returns>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Export ("languageHypothesesWithMaximum:")]
		NSDictionary<NSString, NSNumber> GetNativeLanguageHypotheses (nuint maxHypotheses);

		// left in case the user does not want to get a c# dict
		/// <summary>Gets or sets the prior probabilities of the languages, keyed by language identifier.</summary>
		/// <value>A dictionary of prior probabilities, keyed by language identifier.</value>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Export ("languageHints", ArgumentSemantic.Copy)]
		NSDictionary<NSString, NSNumber> NativeLanguageHints { get; set; }

		[Internal]
		[Export ("languageConstraints", ArgumentSemantic.Copy)]
		NSString [] _LanguageConstraints { get; set; }

		/// <summary>Gets or sets the array of languages from which the recognizer must choose.</summary>
		/// <value>The array of languages from which the recognizer must choose.</value>
		NLLanguage [] LanguageConstraints {
			[Wrap ("Array.ConvertAll (_LanguageConstraints, e => NLLanguageExtensions.GetValue (e))")]
			get;
			[Wrap ("_LanguageConstraints = Array.ConvertAll (value, e => NLLanguageExtensions.GetConstant (e)!)")]
			set;
		}
	}

	/// <summary>Contains a configuration for a <see cref="NaturalLanguage.NLModel" />.</summary>
	[BaseType (typeof (NSObject))]
	interface NLModelConfiguration : NSCopying, NSSecureCoding {
		/// <summary>Gets the model type.</summary>
		///         <value>A value that tells whether the model tags at the token level, or at a higher level.</value>
		///         <remarks>To be added.</remarks>
		[Export ("type")]
		NLModelType Type { get; }

		[Internal]
		[NullAllowed, Export ("language")]
		NSString _Language { get; }

		/// <summary>Gets the language that the model supports.</summary>
		///         <value>The language that the model supports..</value>
		///         <remarks>To be added.</remarks>
		NLLanguage Language { [Wrap ("(_Language is not null)? NLLanguageExtensions.GetValue (_Language) : NLLanguage.Undetermined")] get; }

		/// <summary>Gets the framework version on which the model was trained.</summary>
		///         <value>The framework version on which the model was trained.</value>
		///         <remarks>To be added.</remarks>
		[Export ("revision")]
		nuint Revision { get; }

		/// <param name="type">The model type for which to inquire about the versions of support.</param>
		///         <summary>Gets the revisions of natural language support that work with models of the specified type.</summary>
		///         <returns>The revisions of natural language support that work with models of the specified type.</returns>
		///         <remarks>To be added.</remarks>
		[Static]
		[Export ("supportedRevisionsForType:")]
		NSIndexSet GetSupportedRevisions (NLModelType type);

		/// <param name="type">The model type for which to inquire about the version of support.</param>
		///         <summary>Gets the revision of the current natural language support for models of the specified type.</summary>
		///         <returns>The revision of the current natural language support for models of the specified type.</returns>
		///         <remarks>To be added.</remarks>
		[Static]
		[Export ("currentRevisionForType:")]
		nuint GetCurrentRevision (NLModelType type);
	}

	/// <summary>Imports custom classification and tagging models into the application.</summary>
	[DisableDefaultCtor]
	[BaseType (typeof (NSObject))]
	interface NLModel {
		/// <summary>Creates a new <see cref="NLModel" /> from the compiled custom model at the specified URL.</summary>
		/// <param name="url">The location of the compiled custom text classification or word tagging model.</param>
		/// <param name="error">If the model could not be loaded, an object that describes the problem; otherwise, <see langword="null" />.</param>
		/// <returns>The new model, or <see langword="null" /> if the model could not be loaded.</returns>
		[Static]
		[Export ("modelWithContentsOfURL:error:")]
		[return: NullAllowed]
		NLModel Create (NSUrl url, [NullAllowed] out NSError error);

		/// <summary>Creates a new <see cref="NLModel" /> from the specified Core ML model.</summary>
		/// <param name="mlModel">The Core ML text classification or word tagging model to import.</param>
		/// <param name="error">If the model could not be created, an object that describes the problem; otherwise, <see langword="null" />.</param>
		/// <returns>The new model, or <see langword="null" /> if the model could not be created.</returns>
		[Static]
		[Export ("modelWithMLModel:error:")]
		[return: NullAllowed]
		NLModel Create (MLModel mlModel, [NullAllowed] out NSError error);

		/// <summary>Gets the configuration information, such as which language the model supports, or the current version of the model.</summary>
		/// <value>The configuration information, such as which language the model supports, or the current version of the model.</value>
		[Export ("configuration", ArgumentSemantic.Copy)]
		NLModelConfiguration Configuration { get; }

		/// <summary>Returns the label that the model predicts for the specified string.</summary>
		/// <param name="string">The string for which to get a prediction.</param>
		/// <returns>The predicted label, or <see langword="null" /> if the model can't predict a label.</returns>
		[Export ("predictedLabelForString:")]
		[return: NullAllowed]
		string GetPredictedLabel (string @string);

		/// <summary>Returns the labels that the model predicts for the specified tokens.</summary>
		/// <param name="tokens">The tokens for which to get predictions.</param>
		/// <returns>An array with one predicted label for each token in <paramref name="tokens" />.</returns>
		[Export ("predictedLabelsForTokens:")]
		string [] GetPredictedLabels (string [] tokens);

		/// <summary>Returns the most likely labels for the specified string, along with their probabilities.</summary>
		/// <param name="string">The string for which to get predictions.</param>
		/// <param name="maximumCount">The maximum number of labels to return.</param>
		/// <returns>A dictionary of probabilities, keyed by label.</returns>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[TV (14, 0), iOS (14, 0)]
		[Export ("predictedLabelHypothesesForString:maximumCount:")]
		// `Native` added (like existing API) because we provide a better API with manual bindings (to avoid NSNumber)
		NSDictionary<NSString, NSNumber> GetNativePredictedLabelHypotheses (string @string, nuint maximumCount);

		/// <summary>Returns the most likely labels for each of the specified tokens, along with their probabilities.</summary>
		/// <param name="tokens">The tokens for which to get predictions.</param>
		/// <param name="maximumCount">The maximum number of labels to return for each token.</param>
		/// <returns>An array with one dictionary of probabilities, keyed by label, for each token in <paramref name="tokens" />.</returns>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[TV (14, 0), iOS (14, 0)]
		[Export ("predictedLabelHypothesesForTokens:maximumCount:")]
		// `Native` added (like existing API) because we provide a better API with manual bindings (to avoid NSNumber)
		NSDictionary<NSString, NSNumber> [] GetNativePredictedLabelHypotheses (string [] tokens, nuint maximumCount);
	}

	/// <param name="tokenRange">The range of tokens to which to apply the delegate.</param>
	///     <param name="flags">Tokenizer hints.</param>
	///     <param name="stop">
	///       <see langword="false" /> to stop enumerating.</param>
	///     <summary>Delegate to apply to tokens as they are enumerated by <see cref="NaturalLanguage.NLTokenizer.EnumerateTokens(Foundation.NSRange,NaturalLanguage.NLTokenizerEnumerateContinuationHandler)" />.</summary>
	delegate void NLTokenizerEnumerateContinuationHandler (NSRange tokenRange, NLTokenizerAttributes flags, out bool stop);

	/// <summary>Breaks a text up into semantic units.</summary>
	[DisableDefaultCtor]
	[BaseType (typeof (NSObject))]
	interface NLTokenizer {
		/// <param name="unit">The unit into which the tokenizer will separate text.</param>
		/// <summary>Creates a new tokenizer that breaks text up into the specified semantic <paramref name="unit" />s.</summary>
		/// <remarks>To be added.</remarks>
		[Export ("initWithUnit:")]
		[DesignatedInitializer]
		NativeHandle Constructor (NLTokenUnit unit);

		/// <summary>Gets the semantic unit of the tokens that this tokenizer returns.</summary>
		///         <value>The semantic unit of the tokens that this tokenizer returns.</value>
		///         <remarks>To be added.</remarks>
		[Export ("unit")]
		NLTokenUnit Unit { get; }

		/// <summary>Gets or sets the string to process.</summary>
		///         <value>The string to process.</value>
		///         <remarks>To be added.</remarks>
		[NullAllowed, Export ("string", ArgumentSemantic.Retain)]
		string String { get; set; }

		[Internal]
		[Export ("setLanguage:")]
		void _SetLanguage (NSString language);

		/// <param name="language">The language value to set.</param>
		///         <summary>Sets the language that the tokenizer will use when processing the string.</summary>
		///         <remarks>To be added.</remarks>
		[Wrap ("_SetLanguage (language.GetConstant ()!)")]
		void SetLanguage (NLLanguage language);

		/// <param name="characterIndex">The index of a character that is covered by a token.</param>
		/// <summary>Gets the range of the token that covers the specified character index.</summary>
		/// <returns>The range of the token that covers the specified character index.</returns>
		/// <remarks>To be added.</remarks>
		[Export ("tokenRangeAtIndex:")]
		NSRange GetTokenRange (nuint characterIndex);

		/// <param name="range">The range for which to return all tokens.</param>
		///         <summary>Tokenizes the specified range of text.</summary>
		///         <returns>Tokens for the specified range.</returns>
		///         <remarks>To be added.</remarks>
		[Export ("tokensForRange:")]
		NSValue [] GetTokens (NSRange range);

		/// <param name="range">The lexical range over which to get tokens.</param>
		///         <param name="handler">A handler to run on each token.</param>
		///         <summary>Enumerates tokens for the specified range in the text.</summary>
		///         <remarks>To be added.</remarks>
		[Export ("enumerateTokensInRange:usingBlock:")]
		void EnumerateTokens (NSRange range, NLTokenizerEnumerateContinuationHandler handler);

		[TV (14, 0), iOS (14, 0)]
		[Export ("tokenRangeForRange:")]
		NSRange GetTokenRange (NSRange range);
	}

	/// <param name="tag">The tag on which to operate.</param>
	///     <param name="tokenRange">The token range to process.</param>
	///     <param name="stop">
	///       <see langword="false" /> to stop enumerating.</param>
	///     <summary>Delegate to apply to tokens as they are enumerated by <see cref="NaturalLanguage.NLTagger.EnumerateTags(Foundation.NSRange,NaturalLanguage.NLTokenUnit,NaturalLanguage.NLTagScheme,NaturalLanguage.NLTaggerOptions,NaturalLanguage.NLTaggerEnumerateTagsContinuationHandler)" />.</summary>
	delegate void NLTaggerEnumerateTagsContinuationHandler (NSString tag, NSRange tokenRange, out bool stop);

	/// <summary>Analyzes text and produces an enumerable list of tags drawn from a specified set of tag schemas.</summary>
	[DisableDefaultCtor]
	[BaseType (typeof (NSObject))]
	interface NLTagger {
		/// <summary>Creates a tagger that classifies tokens according to the specified tag schemes.</summary>
		/// <param name="tagSchemes">The tag schemes that the tagger supports.</param>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Export ("initWithTagSchemes:")]
		[DesignatedInitializer]
		NativeHandle Constructor ([Params] NSString [] tagSchemes);

		/// <summary>Creates a tagger that classifies tokens according to the specified tag schemes.</summary>
		/// <param name="tagSchemes">The tag schemes that the tagger supports.</param>
		[Wrap ("this (Array.ConvertAll (tagSchemes, e => e.GetConstant ()!))")]
		NativeHandle Constructor ([Params] NLTagScheme [] tagSchemes);

		[Internal]
		[Export ("tagSchemes", ArgumentSemantic.Copy)]
		NSString [] _TagSchemes { get; }

		/// <summary>Gets the tagging schemes that are supported by this tagger.</summary>
		///         <value>The tagging schemes that are supported by this tagger.</value>
		[Wrap ("Array.ConvertAll (_TagSchemes, e => NLTagSchemeExtensions.GetValue (e))")]
		NLTagScheme [] TagSchemes { get; }

		/// <summary>Gets or sets the string to tag.</summary>
		/// <value>The string to tag, or <see langword="null" /> if no string has been set.</value>
		/// <remarks>Setting a new string resets any language or orthography that was set with <see cref="SetLanguage(NLLanguage,NSRange)" /> or <see cref="SetOrthography(NSOrthography,NSRange)" />.</remarks>
		[NullAllowed, Export ("string", ArgumentSemantic.Retain)]
		string String { get; set; }

		/// <param name="unit">The unit for which to get the available tag schemes.</param>
		///         <param name="language">The language that constrains the tags available for the <paramref name="unit" />.</param>
		///         <summary>Returns the available tag schemes for <paramref name="unit" /> and <paramref name="language" />.</summary>
		///         <returns>The available tag schemes for <paramref name="unit" /> and <paramref name="language" />.</returns>
		[Static]
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Export ("availableTagSchemesForUnit:language:")]
		NSString [] GetAvailableTagSchemes (NLTokenUnit unit, NSString language);

		/// <param name="unit">The unit for which to get the available tag schemes.</param>
		///         <param name="language">The language that constrains the tags available for the <paramref name="unit" />.</param>
		///         <summary>Returns the available tag schemes for <paramref name="unit" /> and <paramref name="language" />.</summary>
		///         <returns>The available tag schemes for <paramref name="unit" /> and <paramref name="language" />.</returns>
		[Static]
		[Wrap ("Array.ConvertAll (GetAvailableTagSchemes (unit, language.GetConstant()!), e => NLTagSchemeExtensions.GetValue (e))")]
		NLTagScheme [] GetAvailableTagSchemes (NLTokenUnit unit, NLLanguage language);

		/// <param name="characterIndex">A character index for the desired range.</param>
		/// <param name="unit">The unit, which covers the <paramref name="characterIndex" />, whose range to get.</param>
		/// <summary>Returns the lexical range of the <paramref name="unit" /> that contains the specified <paramref name="characterIndex" />.</summary>
		/// <returns>The lexical range of the <paramref name="unit" /> that contains the specified <paramref name="characterIndex" />.</returns>
		/// <remarks>This method doesn't work as expected, because the <paramref name="unit" /> parameter has the wrong type. Use <see cref="GetTokenRange(NSRange,NLTokenUnit)" /> with an empty range instead.</remarks>
		[Export ("tokenRangeAtIndex:unit:")]
		NSRange GetTokenRange (nuint characterIndex, NSString unit);

		[Internal]
		[NullAllowed, Export ("dominantLanguage")]
		NSString _DominantLanguage { get; }

		/// <summary>Gets the dominant language for the tagged text.</summary>
		/// <value>The dominant language for the tagged text, or <see cref="NLLanguage.Unevaluated" /> if no language was identified.</value>
		[Wrap ("NLLanguageExtensions.GetValue (_DominantLanguage)")]
		NLLanguage DominantLanguage { get; }

		/// <summary>Finds the tokens of the specified unit that intersect a range of <see cref="String" />, and calls a handler with the tag and range of each token.</summary>
		/// <param name="range">The range of <see cref="String" /> to tag. It must not extend beyond the end of the string.</param>
		/// <param name="unit">The token unit.</param>
		/// <param name="scheme">The tag scheme to use.</param>
		/// <param name="options">Options that control which tokens are tagged.</param>
		/// <param name="handler">The callback to call for each token. The tag is <see langword="null" /> if the token has no tag in <paramref name="scheme" />.</param>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Export ("enumerateTagsInRange:unit:scheme:options:usingBlock:")]
		void EnumerateTags (NSRange range, NLTokenUnit unit, NSString scheme, NLTaggerOptions options, NLTaggerEnumerateTagsContinuationHandler handler);

		/// <summary>Finds the tokens of the specified unit that intersect a range of <see cref="String" />, and calls a handler with the tag and range of each token.</summary>
		/// <param name="range">The range of <see cref="String" /> to tag. It must not extend beyond the end of the string.</param>
		/// <param name="unit">The token unit.</param>
		/// <param name="scheme">The tag scheme to use.</param>
		/// <param name="options">Options that control which tokens are tagged.</param>
		/// <param name="handler">The callback to call for each token. The tag is <see langword="null" /> if the token has no tag in <paramref name="scheme" />.</param>
		[Wrap ("EnumerateTags (range, unit, scheme.GetConstant ()!, options, handler)")]
		void EnumerateTags (NSRange range, NLTokenUnit unit, NLTagScheme scheme, NLTaggerOptions options, NLTaggerEnumerateTagsContinuationHandler handler);

		/// <summary>Returns the tag for the token that contains the specified character index.</summary>
		/// <param name="characterIndex">The index of a character in <see cref="String" />.</param>
		/// <param name="unit">The token unit.</param>
		/// <param name="scheme">The tag scheme to use.</param>
		/// <param name="tokenRange">When this method returns, the range of the token that contains <paramref name="characterIndex" />.</param>
		/// <returns>The tag for the token, or <see langword="null" /> if the token doesn't have a tag.</returns>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Export ("tagAtIndex:unit:scheme:tokenRange:")]
		[return: NullAllowed]
		NSString GetTag (nuint characterIndex, NLTokenUnit unit, NSString scheme, out NSRange tokenRange);

		/// <summary>Returns the tag for the token that contains the specified character index.</summary>
		/// <param name="characterIndex">The index of a character in <see cref="String" />.</param>
		/// <param name="unit">The token unit.</param>
		/// <param name="scheme">The tag scheme to use.</param>
		/// <param name="tokenRange">When this method returns, the range of the token that contains <paramref name="characterIndex" />.</param>
		/// <returns>The tag for the token, or <see langword="null" /> if the token doesn't have a tag.</returns>
		[return: NullAllowed]
		[Wrap ("GetTag (characterIndex, unit, scheme.GetConstant ()!, out tokenRange)")]
		NSString GetTag (nuint characterIndex, NLTokenUnit unit, NLTagScheme scheme, out NSRange tokenRange);

		/// <summary>Returns the tags for the tokens of the specified unit that intersect a range of <see cref="String" />.</summary>
		/// <param name="range">The range of <see cref="String" /> to tag. It must not extend beyond the end of the string.</param>
		/// <param name="unit">The token unit.</param>
		/// <param name="scheme">The tag scheme to use.</param>
		/// <param name="options">Options that control which tokens are tagged.</param>
		/// <param name="tokenRanges">When this method returns, the ranges of the tokens, in the same order as the returned tags.</param>
		/// <returns>The tags for the tokens.</returns>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Export ("tagsInRange:unit:scheme:options:tokenRanges:")]
		NSString [] GetTags (NSRange range, NLTokenUnit unit, NSString scheme, NLTaggerOptions options, [NullAllowed] out NSValue [] tokenRanges);

		/// <summary>Returns the tags for the tokens of the specified unit that intersect a range of <see cref="String" />.</summary>
		/// <param name="range">The range of <see cref="String" /> to tag. It must not extend beyond the end of the string.</param>
		/// <param name="unit">The token unit.</param>
		/// <param name="scheme">The tag scheme to use.</param>
		/// <param name="options">Options that control which tokens are tagged.</param>
		/// <param name="tokenRanges">When this method returns, the ranges of the tokens, in the same order as the returned tags.</param>
		/// <returns>The tags for the tokens.</returns>
		[Wrap ("GetTags (range, unit, scheme.GetConstant ()!, options, out tokenRanges)")]
		NSString [] GetTags (NSRange range, NLTokenUnit unit, NLTagScheme scheme, NLTaggerOptions options, [NullAllowed] out NSValue [] tokenRanges);

		/// <param name="language">The new language value.</param>
		///         <param name="range">The range to which to apply the change.</param>
		///         <summary>Sets the language for the specified range.</summary>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Export ("setLanguage:range:")]
		void SetLanguage (NSString language, NSRange range);

		/// <param name="language">The new language value.</param>
		///         <param name="range">The range to which to apply the change.</param>
		///         <summary>Sets the language for the specified range.</summary>
		[Wrap ("SetLanguage (language.GetConstant ()!, range)")]
		void SetLanguage (NLLanguage language, NSRange range);

		/// <param name="orthography">The orthography to set for the range.</param>
		///         <param name="range">The range for which to assign an orthography.</param>
		///         <summary>Assigns an orthography to a range.</summary>
		[Export ("setOrthography:range:")]
		void SetOrthography (NSOrthography orthography, NSRange range);

		/// <param name="models">The models to assign to the tag schemes.</param>
		///         <param name="tagScheme">The tag scheme for which to assign the models.</param>
		///         <summary>Assigns models to a tag scheme.</summary>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Export ("setModels:forTagScheme:")]
		void SetModels (NLModel [] models, NSString tagScheme);

		/// <param name="models">The models to assign to the tag schemes.</param>
		///         <param name="tagScheme">The tag scheme for which to assign the models.</param>
		///         <summary>Assigns models to a tag scheme.</summary>
		[Wrap ("SetModels (models, tagScheme.GetConstant ()!)")]
		void SetModels (NLModel [] models, NLTagScheme tagScheme);

		/// <param name="tagScheme">The tag scheme for which to get corresponding models.</param>
		///         <summary>Returns the models that generate tags from the specified scheme.</summary>
		///         <returns>The models that generate tags from the specified scheme.</returns>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Export ("modelsForTagScheme:")]
		NLModel [] GetModels (NSString tagScheme);

		/// <param name="tagScheme">The tag scheme for which to get corresponding models.</param>
		///         <summary>Returns the models that generate tags from the specified scheme.</summary>
		///         <returns>The models that generate tags from the specified scheme.</returns>
		[Wrap ("GetModels (tagScheme.GetConstant ()!)")]
		NLModel [] GetModels (NLTagScheme tagScheme);

		/// <summary>Sets the gazetteers to use for the specified tag scheme.</summary>
		/// <param name="gazetteers">The gazetteers to use. Their tags override the tags from the model for the terms they contain. If there's more than one gazetteer, the tagger chooses a gazetteer based on the language of the text.</param>
		/// <param name="tagScheme">The tag scheme.</param>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Export ("setGazetteers:forTagScheme:")]
		void SetGazetteers (NLGazetteer [] gazetteers, NSString tagScheme);

		/// <summary>Sets the gazetteers to use for the specified tag scheme.</summary>
		/// <param name="gazetteers">The gazetteers to use. Their tags override the tags from the model for the terms they contain. If there's more than one gazetteer, the tagger chooses a gazetteer based on the language of the text.</param>
		/// <param name="tagScheme">The tag scheme.</param>
		[Wrap ("SetGazetteers (gazetteers, tagScheme.GetConstant ()!)")]
		void SetGazetteers (NLGazetteer [] gazetteers, NLTagScheme tagScheme);

		/// <summary>Returns the gazetteers for the specified tag scheme.</summary>
		/// <param name="tagScheme">The tag scheme whose gazetteers to get.</param>
		/// <returns>The gazetteers for <paramref name="tagScheme" />.</returns>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Export ("gazetteersForTagScheme:")]
		NLGazetteer [] GetGazetteers (NSString tagScheme);

		/// <summary>Returns the gazetteers for the specified tag scheme.</summary>
		/// <param name="tagScheme">The tag scheme whose gazetteers to get.</param>
		/// <returns>The gazetteers for <paramref name="tagScheme" />.</returns>
		[Wrap ("GetGazetteers (tagScheme.GetConstant ()!)")]
		NLGazetteer [] GetGazetteers (NLTagScheme tagScheme);

		/// <summary>Requests that the assets for the specified language and tag scheme are loaded onto the device.</summary>
		/// <param name="language">The language whose assets to request.</param>
		/// <param name="tagScheme">The tag scheme whose assets to request.</param>
		/// <param name="completionHandler">The callback to call, on an arbitrary thread, with the result of the request and any error that occurred.</param>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Static]
		[Async (XmlDocs = """
			<summary>Asynchronously requests that the assets for the specified language and tag scheme are loaded onto the device.</summary>
			<param name="language">The language whose assets to request.</param>
			<param name="tagScheme">The tag scheme whose assets to request.</param>
			<returns>A task that represents the asynchronous operation. Its result tells whether the assets are available. If the native callback reports an error, the task fails with an <see cref="NSErrorException" />.</returns>
			""")]
		[Export ("requestAssetsForLanguage:tagScheme:completionHandler:")]
		void RequestAssets (NSString language, NSString tagScheme, Action<NLTaggerAssetsResult, NSError> completionHandler);

		/// <summary>Requests that the assets for the specified language and tag scheme are loaded onto the device.</summary>
		/// <param name="language">The language whose assets to request.</param>
		/// <param name="tagScheme">The tag scheme whose assets to request.</param>
		/// <param name="completionHandler">The callback to call, on an arbitrary thread, with the result of the request and any error that occurred.</param>
		[Static]
		[Async (XmlDocs = """
			<summary>Asynchronously requests that the assets for the specified language and tag scheme are loaded onto the device.</summary>
			<param name="language">The language whose assets to request.</param>
			<param name="tagScheme">The tag scheme whose assets to request.</param>
			<returns>A task that represents the asynchronous operation. Its result tells whether the assets are available. If the native callback reports an error, the task fails with an <see cref="NSErrorException" />.</returns>
			""")]
		[Wrap ("RequestAssets (language.GetConstant ()!, tagScheme.GetConstant ()!, completionHandler)")]
		void RequestAssets (NLLanguage language, NLTagScheme tagScheme, Action<NLTaggerAssetsResult, NSError> completionHandler);

		/// <summary>Returns the most likely tags for the token that contains the specified character index, along with their probabilities.</summary>
		/// <param name="characterIndex">The index of a character in <see cref="String" />.</param>
		/// <param name="unit">The token unit.</param>
		/// <param name="scheme">The tag scheme to use.</param>
		/// <param name="maximumCount">The maximum number of tags to return.</param>
		/// <param name="tokenRange">When this method returns, the range of the token that contains <paramref name="characterIndex" />.</param>
		/// <returns>A dictionary of probabilities, keyed by tag.</returns>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[TV (14, 0), iOS (14, 0)]
		[Export ("tagHypothesesAtIndex:unit:scheme:maximumCount:tokenRange:")]
		// `Native` added (like existing API) because we provide a better API with manual bindings (to avoid NSNumber)
		NSDictionary<NSString, NSNumber> GetNativeTagHypotheses (nuint characterIndex, NLTokenUnit unit, NSString scheme, nuint maximumCount, out NSRange tokenRange);

		[TV (14, 0), iOS (14, 0)]
		[Internal]
		[Sealed]
		[Export ("tagHypothesesAtIndex:unit:scheme:maximumCount:tokenRange:")]
		NSDictionary<NSString, NSNumber> GetTagHypotheses (nuint characterIndex, NLTokenUnit unit, NSString scheme, nuint maximumCount, IntPtr tokenRange);

		/// <summary>Returns the most likely tags for the token that contains the specified character index, along with their probabilities.</summary>
		/// <param name="characterIndex">The index of a character in <see cref="String" />.</param>
		/// <param name="unit">The token unit.</param>
		/// <param name="scheme">The tag scheme to use.</param>
		/// <param name="maximumCount">The maximum number of tags to return.</param>
		/// <returns>A dictionary of probabilities, keyed by tag.</returns>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[TV (14, 0), iOS (14, 0)]
		[Wrap ("GetTagHypotheses (characterIndex, unit, scheme, maximumCount, IntPtr.Zero)")]
		// `Native` added (like existing API) because we provide a better API with manual bindings (to avoid NSNumber)
		NSDictionary<NSString, NSNumber> GetNativeTagHypotheses (nuint characterIndex, NLTokenUnit unit, NSString scheme, nuint maximumCount);

		/// <summary>Returns the smallest range that covers all the tokens of the specified unit that intersect the specified range.</summary>
		/// <param name="range">The range of <see cref="String" />.</param>
		/// <param name="unit">The token unit.</param>
		/// <returns>The smallest range that covers all the tokens that intersect <paramref name="range" />. If <paramref name="range" /> is empty, the range of the token at its location.</returns>
		[TV (14, 0), iOS (14, 0)]
		[Export ("tokenRangeForRange:unit:")]
		NSRange GetTokenRange (NSRange range, NLTokenUnit unit);
	}

	/// <summary>Enumerates token types.</summary>
	[Static] // only used to compare with NSString not as input/output
	interface NLTag {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagWord")]
		NSString Word { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagPunctuation")]
		NSString Punctuation { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagWhitespace")]
		NSString Whitespace { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagOther")]
		NSString Other { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagNoun")]
		NSString Noun { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagVerb")]
		NSString Verb { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagAdjective")]
		NSString Adjective { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagAdverb")]
		NSString Adverb { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagPronoun")]
		NSString Pronoun { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagDeterminer")]
		NSString Determiner { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagParticle")]
		NSString Particle { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagPreposition")]
		NSString Preposition { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagNumber")]
		NSString Number { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagConjunction")]
		NSString Conjunction { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagInterjection")]
		NSString Interjection { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagClassifier")]
		NSString Classifier { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagIdiom")]
		NSString Idiom { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagOtherWord")]
		NSString OtherWord { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagSentenceTerminator")]
		NSString SentenceTerminator { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagOpenQuote")]
		NSString OpenQuote { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagCloseQuote")]
		NSString CloseQuote { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagOpenParenthesis")]
		NSString OpenParenthesis { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagCloseParenthesis")]
		NSString CloseParenthesis { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagWordJoiner")]
		NSString WordJoiner { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagDash")]
		NSString Dash { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagOtherPunctuation")]
		NSString OtherPunctuation { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagParagraphBreak")]
		NSString ParagraphBreak { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagOtherWhitespace")]
		NSString OtherWhitespace { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagPersonalName")]
		NSString PersonalName { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagPlaceName")]
		NSString PlaceName { get; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("NLTagOrganizationName")]
		NSString OrganizationName { get; }
	}

	/// <summary>Enumerates the types of distance between two embedding vectors.</summary>
	[Native]
	enum NLDistanceType : long {
		/// <summary>The cosine distance.</summary>
		Cosine,
	}

	/// <summary>Enumerates the results of a request for the assets of a tagger.</summary>
	[Native]
	enum NLTaggerAssetsResult : long {
		/// <summary>The assets are available.</summary>
		Available,
		/// <summary>The assets aren't available.</summary>
		NotAvailable,
		/// <summary>An error occurred.</summary>
		Error,
	}

	delegate void NLEnumerateNeighborsHandler (string neighbor, /* NLDistance */ double distance, ref bool stop);

	/// <summary>Maps strings to vectors, so that similar strings can be found by their distance from each other in the vector space.</summary>
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface NLEmbedding {

		/// <summary>Returns the built-in word embedding for the specified language, using its current revision.</summary>
		/// <param name="language">The language of the embedding.</param>
		/// <returns>The word embedding, or <see langword="null" /> if no word embedding is available for the specified language.</returns>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Static]
		[Export ("wordEmbeddingForLanguage:")]
		[return: NullAllowed]
		NLEmbedding GetWordEmbedding (NSString language);

		/// <summary>Returns the built-in word embedding for the specified language, using its current revision.</summary>
		/// <param name="language">The language of the embedding.</param>
		/// <returns>The word embedding, or <see langword="null" /> if no word embedding is available for the specified language.</returns>
		[Static]
		[Wrap ("GetWordEmbedding (language.GetConstant ()!)")]
		[return: NullAllowed]
		NLEmbedding GetWordEmbedding (NLLanguage language);

		/// <summary>Returns the specified revision of the built-in word embedding for the specified language.</summary>
		/// <param name="language">The language of the embedding.</param>
		/// <param name="revision">The revision of the embedding.</param>
		/// <returns>The word embedding, or <see langword="null" /> if the specified revision isn't available for the specified language.</returns>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Static]
		[Export ("wordEmbeddingForLanguage:revision:")]
		[return: NullAllowed]
		NLEmbedding GetWordEmbedding (NSString language, nuint revision);

		/// <summary>Returns the specified revision of the built-in word embedding for the specified language.</summary>
		/// <param name="language">The language of the embedding.</param>
		/// <param name="revision">The revision of the embedding.</param>
		/// <returns>The word embedding, or <see langword="null" /> if the specified revision isn't available for the specified language.</returns>
		[Static]
		[Wrap ("GetWordEmbedding (language.GetConstant ()!, revision)")]
		[return: NullAllowed]
		NLEmbedding GetWordEmbedding (NLLanguage language, nuint revision);

		/// <summary>Loads a custom word embedding from the specified file.</summary>
		/// <param name="url">The location of the <c>.mlmodel</c> file that contains the word embedding.</param>
		/// <param name="error">If the embedding could not be loaded, an object that describes the problem; otherwise, <see langword="null" />.</param>
		/// <returns>The word embedding, or <see langword="null" /> if the embedding could not be loaded.</returns>
		[Static]
		[Export ("embeddingWithContentsOfURL:error:")]
		[return: NullAllowed]
		NLEmbedding GetEmbedding (NSUrl url, [NullAllowed] out NSError error);

		/// <summary>Checks whether the vocabulary of the embedding contains the specified string.</summary>
		/// <param name="string">The string to look for.</param>
		/// <returns><see langword="true" /> if the vocabulary contains <paramref name="string" />; otherwise, <see langword="false" />.</returns>
		[Export ("containsString:")]
		bool Contains (string @string);

		/// <summary>Returns the distance between two strings in the vector space of the embedding.</summary>
		/// <param name="firstString">The first string. For a word embedding, it must be in the vocabulary; use <see cref="Contains(System.String)" /> to check. A sentence embedding accepts any sentence.</param>
		/// <param name="secondString">The second string. For a word embedding, it must be in the vocabulary. A sentence embedding accepts any sentence.</param>
		/// <param name="distanceType">The method to use to measure the distance.</param>
		/// <returns>The distance between <paramref name="firstString" /> and <paramref name="secondString" />. A cosine distance is in the range from 0 to 2.</returns>
		[Export ("distanceBetweenString:andString:distanceType:")]
		double GetDistance (string firstString, string secondString, NLDistanceType distanceType);

		/// <summary>Finds the nearest neighbors of the specified string, and calls a handler for each of them.</summary>
		/// <param name="string">The string whose neighbors to find.</param>
		/// <param name="maxCount">The maximum number of neighbors to find.</param>
		/// <param name="distanceType">The method to use to measure the distance.</param>
		/// <param name="handler">The callback to call for each neighbor, in order of increasing distance. Set its <c>stop</c> argument to <see langword="true" /> to stop the enumeration.</param>
		/// <remarks>Only word embeddings support nearest-neighbor search; sentence embeddings don't.</remarks>
		[Export ("enumerateNeighborsForString:maximumCount:distanceType:usingBlock:")]
		void EnumerateNeighbors (string @string, nuint maxCount, NLDistanceType distanceType, NLEnumerateNeighborsHandler handler);

		/// <summary>Finds the nearest neighbors of the specified string within a maximum distance, and calls a handler for each of them.</summary>
		/// <param name="string">The string whose neighbors to find.</param>
		/// <param name="maxCount">The maximum number of neighbors to find.</param>
		/// <param name="maxDistance">The maximum distance from <paramref name="string" /> for a neighbor to be included.</param>
		/// <param name="distanceType">The method to use to measure the distance.</param>
		/// <param name="handler">The callback to call for each neighbor, in order of increasing distance. Set its <c>stop</c> argument to <see langword="true" /> to stop the enumeration.</param>
		/// <remarks>Only word embeddings support nearest-neighbor search; sentence embeddings don't.</remarks>
		[Export ("enumerateNeighborsForString:maximumCount:maximumDistance:distanceType:usingBlock:")]
		void EnumerateNeighbors (string @string, nuint maxCount, double maxDistance, NLDistanceType distanceType, NLEnumerateNeighborsHandler handler);

		/// <summary>Returns the nearest neighbors of the specified string.</summary>
		/// <param name="string">The string whose neighbors to find.</param>
		/// <param name="maxCount">The maximum number of neighbors to find.</param>
		/// <param name="distanceType">The method to use to measure the distance.</param>
		/// <returns>The neighbors, in order of increasing distance, or <see langword="null" /> if <paramref name="string" /> isn't in the vocabulary.</returns>
		/// <remarks>Only word embeddings support nearest-neighbor search; sentence embeddings don't.</remarks>
		[Export ("neighborsForString:maximumCount:distanceType:")]
		[return: NullAllowed]
		string [] GetNeighbors (string @string, nuint maxCount, NLDistanceType distanceType);

		/// <summary>Returns the nearest neighbors of the specified string within a maximum distance.</summary>
		/// <param name="string">The string whose neighbors to find.</param>
		/// <param name="maxCount">The maximum number of neighbors to find.</param>
		/// <param name="maxDistance">The maximum distance from <paramref name="string" /> for a neighbor to be included.</param>
		/// <param name="distanceType">The method to use to measure the distance.</param>
		/// <returns>The neighbors, in order of increasing distance, or <see langword="null" /> if <paramref name="string" /> isn't in the vocabulary.</returns>
		/// <remarks>Only word embeddings support nearest-neighbor search; sentence embeddings don't.</remarks>
		[Export ("neighborsForString:maximumCount:maximumDistance:distanceType:")]
		[return: NullAllowed]
		string [] GetNeighbors (string @string, nuint maxCount, double maxDistance, NLDistanceType distanceType);

		/// <summary>Returns the vector for the specified string.</summary>
		/// <param name="string">The string whose vector to get.</param>
		/// <returns>The vector for <paramref name="string" />, or <see langword="null" /> if no vector is available, for example because this is a word embedding and <paramref name="string" /> isn't in its vocabulary. A sentence embedding accepts any sentence.</returns>
		[Export ("vectorForString:")]
		[return: NullAllowed]
		[return: BindAs (typeof (float []))]
		// doc says "array of double" but other API uses float ?!?
		NSNumber [] GetVector (string @string);

		[Internal] // can't bind float[] without NSArray but it will be better bound using .net pattern `bool TryGetVector (string, out float[] vector)`
		[Export ("getVector:forString:")]
		bool GetVector (IntPtr /* float[] */ vector, string @string);

		/// <summary>Finds the nearest neighbors of the specified vector, and calls a handler for each of them.</summary>
		/// <param name="vector">The vector whose neighbors to find.</param>
		/// <param name="maxCount">The maximum number of neighbors to find.</param>
		/// <param name="distanceType">The method to use to measure the distance.</param>
		/// <param name="handler">The callback to call for each neighbor, in order of increasing distance. Set its <c>stop</c> argument to <see langword="true" /> to stop the enumeration.</param>
		/// <remarks>Only word embeddings support nearest-neighbor search; sentence embeddings don't.</remarks>
		[Export ("enumerateNeighborsForVector:maximumCount:distanceType:usingBlock:")]
		void EnumerateNeighbors ([BindAs (typeof (float []))] NSNumber [] vector, nuint maxCount, NLDistanceType distanceType, NLEnumerateNeighborsHandler handler);

		/// <summary>Finds the nearest neighbors of the specified vector within a maximum distance, and calls a handler for each of them.</summary>
		/// <param name="vector">The vector whose neighbors to find.</param>
		/// <param name="maxCount">The maximum number of neighbors to find.</param>
		/// <param name="maxDistance">The maximum distance from <paramref name="vector" /> for a neighbor to be included.</param>
		/// <param name="distanceType">The method to use to measure the distance.</param>
		/// <param name="handler">The callback to call for each neighbor, in order of increasing distance. Set its <c>stop</c> argument to <see langword="true" /> to stop the enumeration.</param>
		/// <remarks>Only word embeddings support nearest-neighbor search; sentence embeddings don't.</remarks>
		[Export ("enumerateNeighborsForVector:maximumCount:maximumDistance:distanceType:usingBlock:")]
		void EnumerateNeighbors ([BindAs (typeof (float []))] NSNumber [] vector, nuint maxCount, double maxDistance, NLDistanceType distanceType, NLEnumerateNeighborsHandler handler);

		/// <summary>Returns the nearest neighbors of the specified vector.</summary>
		/// <param name="vector">The vector whose neighbors to find.</param>
		/// <param name="maxCount">The maximum number of neighbors to find.</param>
		/// <param name="distanceType">The method to use to measure the distance.</param>
		/// <returns>The neighbors, in order of increasing distance.</returns>
		/// <remarks>Only word embeddings support nearest-neighbor search; sentence embeddings don't.</remarks>
		[Export ("neighborsForVector:maximumCount:distanceType:")]
		string [] GetNeighbors ([BindAs (typeof (float []))] NSNumber [] vector, nuint maxCount, NLDistanceType distanceType);

		/// <summary>Returns the nearest neighbors of the specified vector within a maximum distance.</summary>
		/// <param name="vector">The vector whose neighbors to find.</param>
		/// <param name="maxCount">The maximum number of neighbors to find.</param>
		/// <param name="maxDistance">The maximum distance from <paramref name="vector" /> for a neighbor to be included.</param>
		/// <param name="distanceType">The method to use to measure the distance.</param>
		/// <returns>The neighbors, in order of increasing distance.</returns>
		/// <remarks>Only word embeddings support nearest-neighbor search; sentence embeddings don't.</remarks>
		[Export ("neighborsForVector:maximumCount:maximumDistance:distanceType:")]
		string [] GetNeighbors ([BindAs (typeof (float []))] NSNumber [] vector, nuint maxCount, double maxDistance, NLDistanceType distanceType);

		/// <summary>Gets the number of dimensions of the vectors in the embedding.</summary>
		/// <value>The number of dimensions of the vectors in the embedding.</value>
		[Export ("dimension")]
		nuint Dimension { get; }

		/// <summary>Gets the number of words in the vocabulary of the embedding.</summary>
		/// <value>The number of words in the vocabulary of the embedding.</value>
		[Export ("vocabularySize")]
		nuint VocabularySize { get; }

		/// <summary>Gets the language of the embedding.</summary>
		/// <value>The language of the embedding, or <see langword="null" /> if the embedding doesn't have a language.</value>
		[NullAllowed, Export ("language")]
		[BindAs (typeof (NLLanguage?))]
		NSString Language { get; }

		/// <summary>Gets the revision of the embedding.</summary>
		/// <value>The revision of the embedding.</value>
		[Export ("revision")]
		nuint Revision { get; }

		/// <summary>Returns the revisions of the built-in word embedding that are supported for the specified language.</summary>
		/// <param name="language">The language of the embedding.</param>
		/// <returns>The supported revisions.</returns>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Static]
		[Export ("supportedRevisionsForLanguage:")]
		NSIndexSet GetSupportedRevisions (NSString language);

		/// <summary>Returns the revisions of the built-in word embedding that are supported for the specified language.</summary>
		/// <param name="language">The language of the embedding.</param>
		/// <returns>The supported revisions.</returns>
		[Static]
		[Wrap ("GetSupportedRevisions (language.GetConstant ()!)")]
		NSIndexSet GetSupportedRevisions (NLLanguage language);

		/// <summary>Returns the current revision of the built-in word embedding for the specified language.</summary>
		/// <param name="language">The language of the embedding.</param>
		/// <returns>The current revision.</returns>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Static]
		[Export ("currentRevisionForLanguage:")]
		nuint GetCurrentRevision (NSString language);

		/// <summary>Returns the current revision of the built-in word embedding for the specified language.</summary>
		/// <param name="language">The language of the embedding.</param>
		/// <returns>The current revision.</returns>
		[Static]
		[Wrap ("GetCurrentRevision (language.GetConstant ()!)")]
		nuint GetCurrentRevision (NLLanguage language);

		/// <summary>Creates a custom word embedding from the specified words and vectors, and writes it to a file.</summary>
		/// <param name="dictionary">A dictionary that maps each word to its vector.</param>
		/// <param name="language">The language of the embedding, or <see langword="null" /> if it doesn't have a language.</param>
		/// <param name="revision">The revision of the embedding.</param>
		/// <param name="url">The location of the file to write.</param>
		/// <param name="error">If the embedding could not be written, an object that describes the problem; otherwise, <see langword="null" />.</param>
		/// <returns><see langword="true" /> if the embedding was written successfully; otherwise, <see langword="false" />.</returns>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Static]
		[Export ("writeEmbeddingForDictionary:language:revision:toURL:error:")]
		bool Write (NSDictionary dictionary, [NullAllowed] NSString language, nuint revision, NSUrl url, [NullAllowed] out NSError error);

		/// <summary>Creates a custom word embedding from the specified words and vectors, and writes it to a file.</summary>
		/// <param name="dictionary">A dictionary that maps each word to its vector.</param>
		/// <param name="language">The language of the embedding, or <see langword="null" /> if it doesn't have a language.</param>
		/// <param name="revision">The revision of the embedding.</param>
		/// <param name="url">The location of the file to write.</param>
		/// <param name="error">If the embedding could not be written, an object that describes the problem; otherwise, <see langword="null" />.</param>
		/// <returns><see langword="true" /> if the embedding was written successfully; otherwise, <see langword="false" />.</returns>
		[Static]
		[Wrap ("Write (dictionary.GetDictionary ()!, language.HasValue ? language.Value.GetConstant () : null, revision, url, out error)")]
		bool Write (NLVectorDictionary dictionary, NLLanguage? language, nuint revision, NSUrl url, [NullAllowed] out NSError error);

		/// <summary>Returns the current revision of the built-in sentence embedding for the specified language.</summary>
		/// <param name="language">The language of the embedding.</param>
		/// <returns>The current revision.</returns>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[TV (14, 0), iOS (14, 0)]
		[Static]
		[Export ("currentSentenceEmbeddingRevisionForLanguage:")]
		nuint GetCurrentSentenceEmbeddingRevision (NSString language);

		/// <summary>Returns the current revision of the built-in sentence embedding for the specified language.</summary>
		/// <param name="language">The language of the embedding.</param>
		/// <returns>The current revision.</returns>
		[TV (14, 0), iOS (14, 0)]
		[Static]
		[Wrap ("GetCurrentSentenceEmbeddingRevision (language.GetConstant ()!)")]
		nuint GetCurrentSentenceEmbeddingRevision (NLLanguage language);

		/// <summary>Returns the built-in sentence embedding for the specified language, using its current revision.</summary>
		/// <param name="language">The language of the embedding.</param>
		/// <returns>The sentence embedding, or <see langword="null" /> if no sentence embedding is available for the specified language.</returns>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[TV (14, 0), iOS (14, 0)]
		[Static]
		[Export ("sentenceEmbeddingForLanguage:")]
		[return: NullAllowed]
		NLEmbedding GetSentenceEmbedding (NSString language);

		/// <summary>Returns the built-in sentence embedding for the specified language, using its current revision.</summary>
		/// <param name="language">The language of the embedding.</param>
		/// <returns>The sentence embedding, or <see langword="null" /> if no sentence embedding is available for the specified language.</returns>
		[TV (14, 0), iOS (14, 0)]
		[Static]
		[Wrap ("GetSentenceEmbedding (language.GetConstant ()!)")]
		[return: NullAllowed]
		NLEmbedding GetSentenceEmbedding (NLLanguage language);

		/// <summary>Returns the specified revision of the built-in sentence embedding for the specified language.</summary>
		/// <param name="language">The language of the embedding.</param>
		/// <param name="revision">The revision of the embedding.</param>
		/// <returns>The sentence embedding, or <see langword="null" /> if the specified revision isn't available for the specified language.</returns>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[TV (14, 0), iOS (14, 0)]
		[Static]
		[Export ("sentenceEmbeddingForLanguage:revision:")]
		[return: NullAllowed]
		NLEmbedding GetSentenceEmbedding (NSString language, nuint revision);

		/// <summary>Returns the specified revision of the built-in sentence embedding for the specified language.</summary>
		/// <param name="language">The language of the embedding.</param>
		/// <param name="revision">The revision of the embedding.</param>
		/// <returns>The sentence embedding, or <see langword="null" /> if the specified revision isn't available for the specified language.</returns>
		[TV (14, 0), iOS (14, 0)]
		[Static]
		[Wrap ("GetSentenceEmbedding (language.GetConstant ()!, revision)")]
		[return: NullAllowed]
		NLEmbedding GetSentenceEmbedding (NLLanguage language, nuint revision);

		/// <summary>Returns the revisions of the built-in sentence embedding that are supported for the specified language.</summary>
		/// <param name="language">The language of the embedding.</param>
		/// <returns>The supported revisions.</returns>
		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[TV (14, 0), iOS (14, 0)]
		[Static]
		[Export ("supportedSentenceEmbeddingRevisionsForLanguage:")]
		NSIndexSet GetSupportedSentenceEmbeddingRevisions (NSString language);

		/// <summary>Returns the revisions of the built-in sentence embedding that are supported for the specified language.</summary>
		/// <param name="language">The language of the embedding.</param>
		/// <returns>The supported revisions.</returns>
		[TV (14, 0), iOS (14, 0)]
		[Static]
		[Wrap ("GetSupportedSentenceEmbeddingRevisions (language.GetConstant ()!)")]
		NSIndexSet GetSupportedSentenceEmbeddingRevisions (NLLanguage language);
	}

	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface NLGazetteer {

		[Static]
		[Export ("gazetteerWithContentsOfURL:error:")]
		[return: NullAllowed]
		NLGazetteer Create (NSUrl url, [NullAllowed] out NSError error);

		[Export ("initWithContentsOfURL:error:")]
		[DesignatedInitializer]
		NativeHandle Constructor (NSUrl url, [NullAllowed] out NSError error);

		[Export ("initWithData:error:")]
		[DesignatedInitializer]
		NativeHandle Constructor (NSData data, [NullAllowed] out NSError error);

		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Export ("initWithDictionary:language:error:")]
		[DesignatedInitializer]
		NativeHandle Constructor (NSDictionary dictionary, [NullAllowed] NSString language, [NullAllowed] out NSError error);

		// sadly `language?.GetConstant ()` does not cut it :(
		// error CS1929: 'NLLanguage?' does not contain a definition for 'GetConstant' and the best extension method overload 'NLLanguageExtensions.GetConstant(NLLanguage)' requires a receiver of type 'NLLanguage'
		[Wrap ("this (dictionary.GetDictionary ()!, language.HasValue ? language.Value.GetConstant () : null, out error)")]
		NativeHandle Constructor (NLStrongDictionary dictionary, NLLanguage? language, [NullAllowed] out NSError error);

		[Export ("labelForString:")]
		[return: NullAllowed]
		string GetLabel (string @string);

		[NullAllowed, Export ("language")]
		[BindAs (typeof (NLLanguage?))]
		NSString Language { get; }

		[Export ("data", ArgumentSemantic.Copy)]
		NSData Data { get; }

		[EditorBrowsable (EditorBrowsableState.Advanced)]
		[Static]
		[Export ("writeGazetteerForDictionary:language:toURL:error:")]
		bool Write (NSDictionary dictionary, [NullAllowed] NSString language, NSUrl url, [NullAllowed] out NSError error);

		[Static]
		[Wrap ("Write (dictionary.GetDictionary ()!, language.HasValue ? language.Value.GetConstant () : null, url, out error)")]
		bool Write (NLStrongDictionary dictionary, NLLanguage? language, NSUrl url, [NullAllowed] out NSError error);
	}

	[TV (17, 0), iOS (17, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface NLContextualEmbedding {
		[Static]
		[Export ("contextualEmbeddingWithModelIdentifier:")]
		[return: NullAllowed]
		NLContextualEmbedding CreateWithModelIdentifier (string modelIdentifier);

		[Static]
		[Export ("contextualEmbeddingsForValues:")]
		NLContextualEmbedding [] Create (NSDictionary<NSString, NSObject> values);

		[Static]
		[Export ("contextualEmbeddingWithLanguage:")]
		[return: NullAllowed]
		NLContextualEmbedding CreateWithLanguage (string language);

		[Static]
		[Export ("contextualEmbeddingWithScript:")]
		[return: NullAllowed]
		NLContextualEmbedding CreateWithScript (string script);

		[Export ("modelIdentifier")]
		string ModelIdentifier { get; }

		[Export ("languages", ArgumentSemantic.Copy)]
		string [] Languages { get; }

		[Export ("scripts", ArgumentSemantic.Copy)]
		string [] Scripts { get; }

		[Export ("revision")]
		nuint Revision { get; }

		[Export ("dimension")]
		nuint Dimension { get; }

		[Export ("maximumSequenceLength")]
		nuint MaximumSequenceLength { get; }

		[Export ("loadWithError:")]
		bool Load ([NullAllowed] out NSError error);

		[Export ("unload")]
		void Unload ();

		[Export ("embeddingResultForString:language:error:")]
		[return: NullAllowed]
		NLContextualEmbeddingResult GetEmbeddingResult (string @string, [NullAllowed] string language, [NullAllowed] out NSError error);

		[Export ("hasAvailableAssets")]
		bool HasAvailableAssets { get; }

		[Export ("requestEmbeddingAssetsWithCompletionHandler:")]
		[Async]
		void RequestAssets (Action<NLContextualEmbeddingAssetsResult, NSError> completionHandler);
	}

	delegate void TokenVectorEnumeratorHandler (NSArray<NSNumber> tokenVector, NSRange tokenRange, out bool stop);

	[TV (17, 0), iOS (17, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface NLContextualEmbeddingResult {
		[Export ("string")]
		string String { get; }

		[Export ("language")]
		string Language { get; }

		[Export ("sequenceLength")]
		nuint SequenceLength { get; }

		[Export ("enumerateTokenVectorsInRange:usingBlock:")]
		void EnumerateTokenVectors (NSRange range, TokenVectorEnumeratorHandler enumerationHandler);

		[return: BindAs (typeof (nuint []))]
		[Export ("tokenVectorAtIndex:tokenRange:")]
		[return: NullAllowed]
		NSNumber [] GetVector (nuint characterIndex, ref NSRange tokenRange);
	}
}
