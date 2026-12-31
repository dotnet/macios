#nullable enable

using System.Collections.Generic;
using System.ComponentModel;

namespace NaturalLanguage {

	public partial class NLTagger {

		[SupportedOSPlatform ("tvos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[Obsolete ("Use 'GetTagProbabilities' to preserve the original tags.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		public Dictionary<NLLanguage, double> GetTagHypotheses (nuint characterIndex, NLTokenUnit unit, NLTagScheme scheme, nuint maximumCount)
		{
			var constant = scheme.GetConstant ();
			if (constant is null)
				throw new ArgumentOutOfRangeException (nameof (scheme));
			using (var hypo = GetNativeTagHypotheses (characterIndex, unit, constant, maximumCount))
				return NLLanguageExtensions.Convert (hypo);
		}

		[SupportedOSPlatform ("tvos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		[Obsolete ("Use 'GetTagProbabilities' to preserve the original tags.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		public Dictionary<NLLanguage, double> GetTagHypotheses (nuint characterIndex, NLTokenUnit unit, NLTagScheme scheme, nuint maximumCount, out NSRange tokenRange)
		{
			var constant = scheme.GetConstant ();
			if (constant is null)
				throw new ArgumentOutOfRangeException (nameof (scheme));
			using (var hypo = GetNativeTagHypotheses (characterIndex, unit, constant, maximumCount, out tokenRange))
				return NLLanguageExtensions.Convert (hypo);
		}

		/// <summary>Gets possible tags and their probabilities for the token at the specified character index.</summary>
		/// <param name="characterIndex">A character index within the token.</param>
		/// <param name="unit">The unit that defines the size of the token.</param>
		/// <param name="scheme">The tagging scheme to use.</param>
		/// <param name="maximumCount">The maximum number of tags to return.</param>
		/// <returns>A dictionary keyed by the original tags from the scheme.</returns>
		/// <exception cref="ArgumentOutOfRangeException"><paramref name="scheme" /> is not a valid tagging scheme.</exception>
		[SupportedOSPlatform ("tvos14.0")]
		[SupportedOSPlatform ("ios14.0")]
		[SupportedOSPlatform ("maccatalyst14.0")]
		[SupportedOSPlatform ("macos11.0")]
		public Dictionary<string, double> GetTagProbabilities (nuint characterIndex, NLTokenUnit unit, NLTagScheme scheme, nuint maximumCount)
		{
			var constant = scheme.GetConstant ();
			if (constant is null)
				throw new ArgumentOutOfRangeException (nameof (scheme));
			using var hypotheses = GetNativeTagHypotheses (characterIndex, unit, constant, maximumCount);
			return hypotheses.ToDictionary (static (key, value) => (key.ToString (), value.DoubleValue));
		}

		/// <summary>Gets possible tags and their probabilities for the token at the specified character index.</summary>
		/// <param name="characterIndex">A character index within the token.</param>
		/// <param name="unit">The unit that defines the size of the token.</param>
		/// <param name="scheme">The tagging scheme to use.</param>
		/// <param name="maximumCount">The maximum number of tags to return.</param>
		/// <param name="tokenRange">The character range of the token at <paramref name="characterIndex" />.</param>
		/// <returns>A dictionary keyed by the original tags from the scheme.</returns>
		/// <exception cref="ArgumentOutOfRangeException"><paramref name="scheme" /> is not a valid tagging scheme.</exception>
		[SupportedOSPlatform ("tvos14.0")]
		[SupportedOSPlatform ("ios14.0")]
		[SupportedOSPlatform ("maccatalyst14.0")]
		[SupportedOSPlatform ("macos11.0")]
		public Dictionary<string, double> GetTagProbabilities (nuint characterIndex, NLTokenUnit unit, NLTagScheme scheme, nuint maximumCount, out NSRange tokenRange)
		{
			var constant = scheme.GetConstant ();
			if (constant is null)
				throw new ArgumentOutOfRangeException (nameof (scheme));
			using var hypotheses = GetNativeTagHypotheses (characterIndex, unit, constant, maximumCount, out tokenRange);
			return hypotheses.ToDictionary (static (key, value) => (key.ToString (), value.DoubleValue));
		}
	}
}
