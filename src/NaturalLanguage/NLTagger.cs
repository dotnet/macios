#nullable enable

using System.Collections.Generic;
using System.ComponentModel;

namespace NaturalLanguage {

	public partial class NLTagger {

#if !XAMCORE_5_0
		/// <summary>This overload is obsolete and cannot be used to get a token range.</summary>
		/// <param name="characterIndex">The character index in the string being tagged.</param>
		/// <param name="unit">This parameter has the wrong type. Use the overload that takes an <see cref="NLTokenUnit" />.</param>
		/// <exception cref="NotSupportedException">This overload always throws.</exception>
		/// <seealso cref="GetTokenRange(nuint, NLTokenUnit)" />
		[Obsolete ("Use the overload that takes an 'NLTokenUnit' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		public virtual NSRange GetTokenRange (nuint characterIndex, NSString unit)
		{
			throw new NotSupportedException ("Use the overload that takes an 'NLTokenUnit' instead.");
		}
#endif

		/// <summary>Returns the most likely tags for the token that contains the specified character index, along with their probabilities.</summary>
		/// <param name="characterIndex">The index of a character in <see cref="String" />.</param>
		/// <param name="unit">The token unit.</param>
		/// <param name="scheme">The tag scheme to use.</param>
		/// <param name="maximumCount">The maximum number of tags to return.</param>
		/// <returns>A dictionary of probabilities, keyed by tag.</returns>
		/// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="scheme" /> isn't a valid tag scheme.</exception>
		/// <remarks>Each tag is converted to an <see cref="NLLanguage" /> value. Tags that don't match a known <see cref="NLLanguage" /> value all become <see cref="NLLanguage.Unevaluated" />, so only one of their probabilities is kept. This method is useful with the <see cref="NLTagScheme.Language" /> tag scheme. Use <see cref="GetNativeTagHypotheses(System.UIntPtr,NaturalLanguage.NLTokenUnit,Foundation.NSString,System.UIntPtr)" /> to get the original tags.</remarks>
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
		/// <remarks>Each tag is converted to an <see cref="NLLanguage" /> value. Tags that don't match a known <see cref="NLLanguage" /> value all become <see cref="NLLanguage.Unevaluated" />, so only one of their probabilities is kept. This method is useful with the <see cref="NLTagScheme.Language" /> tag scheme. Use <see cref="GetNativeTagHypotheses(System.UIntPtr,NaturalLanguage.NLTokenUnit,Foundation.NSString,System.UIntPtr,out Foundation.NSRange)" /> to get the original tags.</remarks>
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
