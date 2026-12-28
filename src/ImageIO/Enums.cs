//
// Enums.cs
//
// Authors:
//	Sebastien Pouliot  <sebastien@xamarin.com>
//
// Copyright 2013-2016, Xamarin Inc.
// Copyright 2020, Microsoft Corp.
//

namespace ImageIO {

	// untyped enum -> CGImageMetadata.h
	// note: not used in any API
	/// <summary>Enumeration of errors relating to metadata manipulation.</summary>
	[ErrorDomain ("kCFErrorDomainCGImageMetadata")]
	public enum CGImageMetadataErrors {
		/// <summary>An unknown error occurred.</summary>
		Unknown = 0,
		/// <summary>The metadata format isn't supported.</summary>
		UnsupportedFormat = 1,
		/// <summary>An argument is invalid.</summary>
		BadArgument = 2,
		/// <summary>The metadata values conflict with each other.</summary>
		ConflictingArguments = 3,
		/// <summary>The namespace is already registered with a different prefix.</summary>
		PrefixConflict = 4,
	}

	// untyped enum -> CGImageMetadata.h
	/// <summary>Enumerates the type-forms of image metadata.</summary>
	public enum CGImageMetadataType {
		/// <summary>The type is invalid.</summary>
		Invalid = -1,
		/// <summary>The type is determined by the type of the tag's value: strings become <see cref="CGImageMetadataType.String" />, arrays become <see cref="CGImageMetadataType.ArrayOrdered" />, and dictionaries become <see cref="CGImageMetadataType.Structure" />. Only used when creating a tag.</summary>
		Default = 0,
		/// <summary>A string value. Numbers and Boolean values are converted to strings.</summary>
		String = 1,
		/// <summary>An array where the order doesn't matter, serialized in XMP as <c>rdf:Bag</c>.</summary>
		ArrayUnordered = 2,
		/// <summary>An array where the order is preserved, serialized in XMP as <c>rdf:Seq</c>.</summary>
		ArrayOrdered = 3,
		/// <summary>An ordered array where all the elements are alternatives for the same value, serialized in XMP as <c>rdf:Alt</c>.</summary>
		AlternateArray = 4,
		/// <summary>An alternate array where all the elements are localized versions of the same string, distinguished by their <c>xml:lang</c> qualifiers.</summary>
		AlternateText = 5,
		/// <summary>A collection of keys and values. Unlike array elements, the fields of a structure can belong to different namespaces.</summary>
		Structure = 6,
	}

	/// <summary>Enumerates orientation values.</summary>
	public enum CGImagePropertyOrientation {
		/// <summary>The default orientation: the first row is at the top and the first column is on the left.</summary>
		Up = 1,
		/// <summary>Flipped horizontally: the first row is at the top and the first column is on the right.</summary>
		UpMirrored,
		/// <summary>Rotated by 180 degrees: the first row is at the bottom and the first column is on the right.</summary>
		Down,
		/// <summary>Flipped vertically: the first row is at the bottom and the first column is on the left.</summary>
		DownMirrored,
		/// <summary>The first row is on the left and the first column is at the top.</summary>
		LeftMirrored,
		/// <summary>Rotated by 90 degrees clockwise: the first row is on the right and the first column is at the top.</summary>
		Right,
		/// <summary>The first row is on the right and the first column is at the bottom.</summary>
		RightMirrored,
		/// <summary>Rotated by 90 degrees counterclockwise: the first row is on the left and the first column is at the bottom.</summary>
		Left,
	}

	// untyped enum / #defines
	// used with kCGImagePropertyPNGCompressionFilter
	/// <summary>Enumerates the style of a PNG compression filter.</summary>
	[Flags]
	public enum CGImagePropertyPngFilters {
		/// <summary>No filters are selected.</summary>
		No = 0,
		/// <summary>The 'None' filter: the bytes of each row are stored unchanged.</summary>
		None = 0x08,
		/// <summary>The 'Sub' filter: each byte is stored as the difference from the byte to its left (one pixel back, or one byte back for images with less than one byte per pixel).</summary>
		Sub = 0x10,
		/// <summary>The 'Up' filter: each byte is stored as the difference from the byte above it (at the same position in the previous row).</summary>
		Up = 0x20,
		/// <summary>The 'Average' filter: each byte is stored as the difference from the average of the byte to its left (as for 'Sub') and the byte above it.</summary>
		Average = 0x40,
		/// <summary>The 'Paeth' filter: each byte is stored as the difference from the byte to its left (as for 'Sub'), above it or to its upper left, whichever is closest to <c>left + above - upper left</c>.</summary>
		Paeth = 0x80,
	}

	/// <summary>Enumerates the status codes of an image animation.</summary>
	public enum CGImageAnimationStatus {
		/// <summary>The operation succeeded.</summary>
		Ok = 0,
		/// <summary>A parameter is invalid.</summary>
		ParameterError = -22140,
		/// <summary>The input image is corrupt.</summary>
		CorruptInputImage = -22141,
		/// <summary>The image format isn't supported.</summary>
		UnsupportedFormat = -22142,
		/// <summary>The input image is incomplete.</summary>
		IncompleteInputImage = -22143,
		/// <summary>Memory couldn't be allocated.</summary>
		AllocationFailure = -22144,
	}

	// Yes, no [Native] here
	/// <summary>Enumerates the compression methods of a TGA image.</summary>
	[iOS (14, 1), TV (14, 2)]
	public enum CGImagePropertyTgaCompression : uint {
		/// <summary>The image isn't compressed.</summary>
		None = 0,
		/// <summary>The image is compressed using run-length encoding (RLE).</summary>
		Rle,
	}
}
