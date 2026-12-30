#nullable enable

using System.Collections.Generic;

namespace NaturalLanguage {

	public partial class NLModel {
		/// <summary>Returns the most likely labels for the specified string, along with their probabilities.</summary>
		/// <param name="string">The string for which to get predictions.</param>
		/// <param name="maximumCount">The maximum number of labels to return.</param>
		/// <returns>A dictionary of probabilities, keyed by label.</returns>
		/// <exception cref="NotSupportedException">Thrown when a predicted label isn't a language identifier.</exception>
		/// <remarks>Each label is converted to an <see cref="NLLanguage" /> value, so this method only works with models whose labels are language identifiers. Use <see cref="GetNativePredictedLabelHypotheses(System.String,System.UIntPtr)" /> for other models.</remarks>
		[SupportedOSPlatform ("tvos")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		public Dictionary<NLLanguage, double> GetPredictedLabelHypotheses (string @string, nuint maximumCount)
		{
			using (var hypo = GetNativePredictedLabelHypotheses (@string, maximumCount))
				return NLLanguageExtensions.Convert (hypo);
		}

		/// <summary>Returns the most likely labels for each of the specified tokens, along with their probabilities.</summary>
		/// <param name="tokens">The tokens for which to get predictions.</param>
		/// <param name="maximumCount">The maximum number of labels to return for each token.</param>
		/// <returns>An array with one dictionary of probabilities, keyed by label, for each token in <paramref name="tokens" />.</returns>
		/// <exception cref="NotSupportedException">Thrown when a predicted label isn't a language identifier.</exception>
		/// <remarks>Each label is converted to an <see cref="NLLanguage" /> value, so this method only works with models whose labels are language identifiers. Use <see cref="GetNativePredictedLabelHypotheses(System.String[],System.UIntPtr)" /> for other models.</remarks>
		[SupportedOSPlatform ("tvos")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		public Dictionary<NLLanguage, double> [] GetPredictedLabelHypotheses (string [] tokens, nuint maximumCount)
		{
			var hypos = GetNativePredictedLabelHypotheses (tokens, maximumCount);
			var result = new Dictionary<NLLanguage, double> [hypos.Length];
			for (int i = 0; i < result.Length; i++)
				result [i] = NLLanguageExtensions.Convert (hypos [i]);
			return result;
		}
	}
}
