#if !__MACCATALYST__
using CoreFoundation;
using CoreGraphics;

#nullable enable

namespace AppKit {
	/// <summary>Enumerates how the offset of a collection layout anchor is interpreted.</summary>
	[SupportedOSPlatform ("macos")]
	public enum NSCollectionLayoutAnchorOffsetType {
		/// <summary>The offset is measured in points.</summary>
		Absolute,
		/// <summary>The offset is a fraction of the size of the anchored item.</summary>
		Fractional,
	}

	public partial class NSCollectionLayoutAnchor {
		public static NSCollectionLayoutAnchor Create (NSDirectionalRectEdge edges, NSCollectionLayoutAnchorOffsetType offsetType, CGPoint offset) =>
			offsetType switch {
				NSCollectionLayoutAnchorOffsetType.Absolute => CreateFromAbsoluteOffset (edges, offset),
				NSCollectionLayoutAnchorOffsetType.Fractional => CreateFromFractionalOffset (edges, offset),
				_ => throw new ArgumentException (message: "Invalid enum value", paramName: nameof (offsetType)),
			};
	}
}
#endif // !__MACCATALYST__
