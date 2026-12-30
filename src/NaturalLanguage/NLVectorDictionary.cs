#nullable enable

using CoreFoundation;

namespace NaturalLanguage {
	/// <summary>A strongly typed dictionary that maps strings to vectors of floating-point values.</summary>
	/// <remarks>This type is used to create a custom word embedding with <see cref="NLEmbedding.Write(NLVectorDictionary,NLLanguage?,nuint,NSUrl,out NSError)" />, where each key is a word and each value is the vector for that word.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	// nicer replacement for `NSDictionary<NSString, NSArray<NSNumber>>`
	public class NLVectorDictionary : DictionaryContainer {

#if !COREBUILD
		/// <summary>Creates a new, empty <see cref="NLVectorDictionary" />.</summary>
		public NLVectorDictionary ()
		{
		}

		/// <summary>Creates a new <see cref="NLVectorDictionary" /> that wraps the specified dictionary.</summary>
		/// <param name="dictionary">The dictionary to wrap. Its keys must be strings, and its values must be arrays of numbers. To change entries, pass an <see cref="NSMutableDictionary" />.</param>
		public NLVectorDictionary (NSDictionary dictionary) : base (dictionary)
		{
		}

		/// <summary>Gets or sets the vector for the specified key.</summary>
		/// <param name="key">The key whose vector to get or set.</param>
		/// <value>The vector for <paramref name="key" />, or <see langword="null" /> if the dictionary has no value for <paramref name="key" />. Set the value to <see langword="null" /> to remove <paramref name="key" /> from the dictionary.</value>
		/// <exception cref="ArgumentNullException">Thrown when <paramref name="key" /> is <see langword="null" />.</exception>
		public float []? this [NSString key] {
			get {
				if (key is null)
					ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (key));

				var a = Dictionary.LowlevelObjectForKey (key);
				return NSArray.ArrayFromHandleDropNullElements<float> (a, input => {
					return new NSNumber (input).FloatValue;
				});
			}
			set {
				if (key is null)
					ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (key));

				if (value is null)
					RemoveValue (key);
				else
					Dictionary [key] = NSArray.From (value);
			}
		}

		/// <summary>Gets or sets the vector for the specified key.</summary>
		/// <param name="key">The key whose vector to get or set.</param>
		/// <value>The vector for <paramref name="key" />, or <see langword="null" /> if the dictionary has no value for <paramref name="key" />. Set the value to <see langword="null" /> to remove <paramref name="key" /> from the dictionary.</value>
		/// <exception cref="ArgumentNullException">Thrown when <paramref name="key" /> is <see langword="null" />.</exception>
		public float []? this [string key] {
			get {
				return this [(NSString) key];
			}
			set {
				this [(NSString) key] = value;
			}
		}
#endif
	}
}
