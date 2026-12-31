#nullable enable

using CoreFoundation;

namespace NaturalLanguage {

	public partial class NLEmbedding {

		/// <summary>Gets the vector for the specified string.</summary>
		/// <param name="string">The string whose vector to get.</param>
		/// <param name="vector">When this method returns, the vector for <paramref name="string" />, or <see langword="null" /> if this method returns <see langword="false" />.</param>
		/// <returns><see langword="true" /> if the vector was found; otherwise, <see langword="false" />, for example because this is a word embedding and <paramref name="string" /> isn't in its vocabulary.</returns>
		unsafe public bool TryGetVector (string @string, out float []? vector)
		{
			var result = false;
			vector = new float [Dimension];
			fixed (float* ptr = vector) {
				result = GetVector ((IntPtr) ptr, @string);
			}
			if (!result)
				vector = null; // to be consistent with GetVector API
			return result;
		}
	}
}
