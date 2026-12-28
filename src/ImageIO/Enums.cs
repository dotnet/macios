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
		/// <summary>The image format doesn't support the requested metadata operation.</summary>
		UnsupportedFormat = 1,
		/// <summary>An argument is invalid.</summary>
		BadArgument = 2,
		/// <summary>Two or more arguments conflict with each other.</summary>
		ConflictingArguments = 3,
		/// <summary>A namespace prefix is already registered for a different namespace.</summary>
		PrefixConflict = 4,
	}

	// untyped enum -> CGImageMetadata.h
	/// <summary>Enumerates the type-forms of image metadata.</summary>
	public enum CGImageMetadataType {
		/// <summary>To be added.</summary>
		Invalid = -1,
		/// <summary>To be added.</summary>
		Default = 0,
		/// <summary>To be added.</summary>
		String = 1,
		/// <summary>To be added.</summary>
		ArrayUnordered = 2,
		/// <summary>To be added.</summary>
		ArrayOrdered = 3,
		/// <summary>To be added.</summary>
		AlternateArray = 4,
		/// <summary>To be added.</summary>
		AlternateText = 5,
		/// <summary>To be added.</summary>
		Structure = 6,
	}

	/// <summary>Enumerates orientation values.</summary>
	public enum CGImagePropertyOrientation {
		/// <summary>To be added.</summary>
		Up = 1,
		/// <summary>To be added.</summary>
		UpMirrored,
		/// <summary>To be added.</summary>
		Down,
		/// <summary>To be added.</summary>
		DownMirrored,
		/// <summary>To be added.</summary>
		LeftMirrored,
		/// <summary>To be added.</summary>
		Right,
		/// <summary>To be added.</summary>
		RightMirrored,
		/// <summary>To be added.</summary>
		Left,
	}

	// untyped enum / #defines
	// used with kCGImagePropertyPNGCompressionFilter
	/// <summary>Enumerates the style of a PNG compression filter.</summary>
	[Flags]
	public enum CGImagePropertyPngFilters {
		/// <summary>To be added.</summary>
		No = 0,
		/// <summary>To be added.</summary>
		None = 0x08,
		/// <summary>To be added.</summary>
		Sub = 0x10,
		/// <summary>To be added.</summary>
		Up = 0x20,
		/// <summary>To be added.</summary>
		Average = 0x40,
		/// <summary>To be added.</summary>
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
