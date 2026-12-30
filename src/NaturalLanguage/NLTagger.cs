#nullable enable

using System.Collections.Generic;

namespace NaturalLanguage {

	public partial class NLTagger {

		/// <summary>Returns the most likely tags for the token that contains the specified character index, along with their probabilities.</summary>
		/// <param name="characterIndex">The index of a character in <see cref="String" />.</param>
		/// <param name="unit">The token unit.</param>
		/// <param name="scheme">The tag scheme to use.</param>
		/// <param name="maximumCount">The maximum number of tags to return.</param>
		/// <returns>A dictionary of probabilities, keyed by tag.</returns>
		/// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="scheme" /> isn't a valid tag scheme.</exception>
		/// <exception cref="NotSupportedException">Thrown when a tag isn't a language identifier.</exception>
		/// <remarks>Each tag is converted to an <see cref="NLLanguage" /> value, so this method only works with tag schemes whose tags are language identifiers, such as <see cref="NLTagScheme.Language" />. Use <see cref="GetNativeTagHypotheses(System.UIntPtr,NaturalLanguage.NLTokenUnit,Foundation.NSString,System.UIntPtr)" /> for other tag schemes.</remarks>
		[SupportedOSPlatform ("tvos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		public Dictionary<NLLanguage, double> GetTagHypotheses (nuint characterIndex, NLTokenUnit unit, NLTagScheme scheme, nuint maximumCount)
		{
			var constant = scheme.GetConstant ();
			if (constant is null)
				throw new ArgumentOutOfRangeException (nameof (scheme));
			using (var hypo = GetNativeTagHypotheses (characterIndex, unit, constant, maximumCount))
				return NLLanguageExtensions.Convert (hypo);
		}

		/// <summary>Returns the most likely tags for the token that contains the specified character index, along with their probabilities.</summary>
		/// <param name="characterIndex">The index of a character in <see cref="String" />.</param>
		/// <param name="unit">The token unit.</param>
		/// <param name="scheme">The tag scheme to use.</param>
		/// <param name="maximumCount">The maximum number of tags to return.</param>
		/// <param name="tokenRange">When this method returns, the range of the token that contains <paramref name="characterIndex" />.</param>
		/// <returns>A dictionary of probabilities, keyed by tag.</returns>
		/// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="scheme" /> isn't a valid tag scheme.</exception>
		/// <exception cref="NotSupportedException">Thrown when a tag isn't a language identifier.</exception>
		/// <remarks>Each tag is converted to an <see cref="NLLanguage" /> value, so this method only works with tag schemes whose tags are language identifiers, such as <see cref="NLTagScheme.Language" />. Use <see cref="GetNativeTagHypotheses(System.UIntPtr,NaturalLanguage.NLTokenUnit,Foundation.NSString,System.UIntPtr,out Foundation.NSRange)" /> for other tag schemes.</remarks>
		[SupportedOSPlatform ("tvos")]
		[SupportedOSPlatform ("ios")]
		[SupportedOSPlatform ("maccatalyst")]
		[SupportedOSPlatform ("macos")]
		public Dictionary<NLLanguage, double> GetTagHypotheses (nuint characterIndex, NLTokenUnit unit, NLTagScheme scheme, nuint maximumCount, out NSRange tokenRange)
		{
			var constant = scheme.GetConstant ();
			if (constant is null)
				throw new ArgumentOutOfRangeException (nameof (scheme));
			using (var hypo = GetNativeTagHypotheses (characterIndex, unit, constant, maximumCount, out tokenRange))
				return NLLanguageExtensions.Convert (hypo);
		}
	}
}
