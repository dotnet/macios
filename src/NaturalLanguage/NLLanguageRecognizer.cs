// Copyright 2018, Microsoft, Corp.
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
using CoreFoundation;

namespace NaturalLanguage {

	public partial class NLLanguageRecognizer {

		/// <summary>Returns the language in which the specified text was most likely written.</summary>
		/// <param name="string">The text to recognize.</param>
		/// <returns>The language in which the text was most likely written, or <see cref="NLLanguage.Unevaluated" /> if no language was identified.</returns>
		/// <remarks>Use this method to identify the language of a single piece of text without creating an <see cref="NLLanguageRecognizer" />.</remarks>
		public static NLLanguage GetDominantLanguage (string @string)
		{
			var nsstring = CFString.CreateNative (@string);
			try {
				using (var nslang = _GetDominantLanguage (nsstring))
					return NLLanguageExtensions.GetValue (nslang);
			} finally {
				NSString.ReleaseNative (nsstring);
			}
		}

		/// <summary>Returns the most likely languages for the text that was analyzed with <see cref="Process(System.String)" />, along with their probabilities.</summary>
		/// <param name="maxHypotheses">The maximum number of language hypotheses to return.</param>
		/// <returns>A dictionary of probabilities, keyed by language.</returns>
		public Dictionary<NLLanguage, double> GetLanguageHypotheses (nuint maxHypotheses)
		{
			using (var hypo = GetNativeLanguageHypotheses (maxHypotheses)) {
				return NLLanguageExtensions.Convert (hypo);
			}
		}

		/// <summary>Gets or sets the prior probabilities of the languages, as hints for the recognizer.</summary>
		/// <value>A dictionary of prior probabilities, keyed by language.</value>
		/// <remarks>Languages that don't have a language identifier, such as <see cref="NLLanguage.Unevaluated" />, are ignored when setting this property.</remarks>
		public Dictionary<NLLanguage, double> LanguageHints {
			get {
				return NLLanguageExtensions.Convert (NativeLanguageHints);
			}
			set {
				var i = 0;
				var skipCount = 0;
				var nsKeys = new NSString [value.Keys.Count];
				var nsValues = new NSNumber [value.Keys.Count];
				foreach (var item in value) {
					var constant = NLLanguageExtensions.GetConstant (item.Key);
					if (constant is null) {
						skipCount++;
						continue;
					}
					nsKeys [i] = constant;
					nsValues [i] = new NSNumber (item.Value);
					i++;
				}
				NativeLanguageHints = NSDictionary<NSString, NSNumber>.FromObjectsAndKeys (nsValues, nsKeys, nsKeys.Length - skipCount);
			}
		}
	}
}
