#nullable enable

using CoreFoundation;

namespace NaturalLanguage {
	/// <summary>A strongly typed dictionary that maps string keys to arrays of strings.</summary>
	/// <remarks>This type is used to create an <see cref="NLGazetteer" />, where each key is a label and each value is the list of terms that get that label.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("tvos")]
	// nicer replacement for `NSDictionary<NSString, NSArray<NSString>>`
	public class NLStrongDictionary : DictionaryContainer {

#if !COREBUILD
		/// <summary>Creates a new, empty <see cref="NLStrongDictionary" />.</summary>
		public NLStrongDictionary ()
		{
		}

		/// <summary>Creates a new <see cref="NLStrongDictionary" /> that wraps the specified dictionary.</summary>
		/// <param name="dictionary">The dictionary to wrap. Its keys must be strings, and its values must be arrays of strings. To change entries, pass an <see cref="NSMutableDictionary" />.</param>
		public NLStrongDictionary (NSDictionary dictionary) : base (dictionary)
		{
		}

		/// <summary>Gets or sets the array of strings for the specified key.</summary>
		/// <param name="key">The key whose value to get or set.</param>
		/// <value>The array of strings for <paramref name="key" />, or <see langword="null" /> if the dictionary has no value for <paramref name="key" />. Set the value to <see langword="null" /> to remove <paramref name="key" /> from the dictionary.</value>
		/// <exception cref="ArgumentNullException">Thrown when <paramref name="key" /> is <see langword="null" />.</exception>
		public string? []? this [NSString key] {
			get {
				if (key is null)
					ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (key));

				var value = Dictionary.LowlevelObjectForKey (key);
				return CFArray.StringArrayFromHandle (value);
			}

			set {
				SetArrayValue (key, value!);
			}
		}

		/// <summary>Gets or sets the array of strings for the specified key.</summary>
		/// <param name="key">The key whose value to get or set.</param>
		/// <value>The array of strings for <paramref name="key" />, or <see langword="null" /> if the dictionary has no value for <paramref name="key" />. Set the value to <see langword="null" /> to remove <paramref name="key" /> from the dictionary.</value>
		/// <exception cref="ArgumentNullException">Thrown when <paramref name="key" /> is <see langword="null" />.</exception>
		public string? []? this [string key] {
			get {
				return this [(NSString) key];
			}
			set {
				SetArrayValue ((NSString) key, value!);
			}
		}
#endif
	}
}
