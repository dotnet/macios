#nullable enable

using System.Collections.Generic;
using System.ComponentModel;

namespace NaturalLanguage {

	public partial class NLModel {
		[SupportedOSPlatform ("tvos")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[Obsolete ("Use 'GetPredictedLabelProbabilities' to preserve the original labels.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		public Dictionary<NLLanguage, double> GetPredictedLabelHypotheses (string @string, nuint maximumCount)
		{
			using (var hypo = GetNativePredictedLabelHypotheses (@string, maximumCount))
				return NLLanguageExtensions.Convert (hypo);
		}

		[SupportedOSPlatform ("tvos")]
		[SupportedOSPlatform ("macos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[Obsolete ("Use 'GetPredictedLabelProbabilities' to preserve the original labels.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		public Dictionary<NLLanguage, double> [] GetPredictedLabelHypotheses (string [] tokens, nuint maximumCount)
		{
			var hypos = GetNativePredictedLabelHypotheses (tokens, maximumCount);
			var result = new Dictionary<NLLanguage, double> [hypos.Length];
			for (int i = 0; i < result.Length; i++)
				result [i] = NLLanguageExtensions.Convert (hypos [i]);
			return result;
		}

		/// <summary>Predicts labels and their probabilities for the specified text.</summary>
		/// <param name="string">The text to classify.</param>
		/// <param name="maximumCount">The maximum number of labels to return.</param>
		/// <returns>A dictionary keyed by the model's original labels.</returns>
		[SupportedOSPlatform ("tvos14.0")]
		[SupportedOSPlatform ("macos11.0")]
		[SupportedOSPlatform ("ios14.0")]
		[SupportedOSPlatform ("maccatalyst14.0")]
		public Dictionary<string, double> GetPredictedLabelProbabilities (string @string, nuint maximumCount)
		{
			using var hypotheses = GetNativePredictedLabelHypotheses (@string, maximumCount);
			return hypotheses.ToDictionary (static (key, value) => (key.ToString (), value.DoubleValue));
		}

		/// <summary>Predicts labels and their probabilities for the specified tokens.</summary>
		/// <param name="tokens">The tokens to classify.</param>
		/// <param name="maximumCount">The maximum number of labels to return per token.</param>
		/// <returns>An array of dictionaries keyed by the model's original labels, in token order.</returns>
		[SupportedOSPlatform ("tvos14.0")]
		[SupportedOSPlatform ("macos11.0")]
		[SupportedOSPlatform ("ios14.0")]
		[SupportedOSPlatform ("maccatalyst14.0")]
		public Dictionary<string, double> [] GetPredictedLabelProbabilities (string [] tokens, nuint maximumCount)
		{
			var hypotheses = GetNativePredictedLabelHypotheses (tokens, maximumCount);
			var result = new Dictionary<string, double> [hypotheses.Length];
			for (int i = 0; i < result.Length; i++) {
				using var hypothesis = hypotheses [i];
				result [i] = hypothesis.ToDictionary (static (key, value) => (key.ToString (), value.DoubleValue));
			}
			return result;
		}
	}
}
