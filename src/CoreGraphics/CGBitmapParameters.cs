// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using CoreFoundation;

namespace CoreGraphics {
	/// <summary>This struct contains values used when creating an adaptive bitmap context.</summary>
	[SupportedOSPlatform ("ios26.0")]
	[SupportedOSPlatform ("maccatalyst26.0")]
	[SupportedOSPlatform ("macos26.0")]
	[SupportedOSPlatform ("tvos26.0")]
	[StructLayout (LayoutKind.Sequential)]
	public struct CGBitmapParameters {
		nuint width;
		nuint height;
		nuint bytesPerPixel;
		nuint alignedBytesPerRow; /* Rounded up to an appropriate value for bitmap data */
		CGComponent component;
		CGBitmapLayout layout;
		CGImagePixelFormatInfo format;
		IntPtr /* CGColorSpaceRef */ colorSpace;
		byte /* bool */ hasPremultipliedAlpha;
		nint /* CFByteOrder */ byteOrder;
		float edrTargetHeadroom;

		/// <summary>The width of the new <see cref="CGBitmapContext" />.</summary>
		/// <value>The bitmap width, in pixels.</value>
		public nuint Width {
			readonly get => width;
			set => width = value;
		}

		/// <summary>The height of the new <see cref="CGBitmapContext" />.</summary>
		/// <value>The bitmap height, in pixels.</value>
		public nuint Height {
			readonly get => height;
			set => height = value;
		}

		/// <summary>The number of bytes per pixel for the new <see cref="CGBitmapContext" />.</summary>
		/// <value>The number of bytes used to store one pixel.</value>
		public nuint BytesPerPixel {
			readonly get => bytesPerPixel;
			set => bytesPerPixel = value;
		}

		/// <summary>The number of aligned bytes per row for the new <see cref="CGBitmapContext" />.</summary>
		/// <value>The row stride in bytes, including any padding required for alignment.</value>
		public nuint AlignedBytesPerRow {
			readonly get => alignedBytesPerRow;
			set => alignedBytesPerRow = value;
		}

		/// <summary>The <see cref="CGComponent" /> value for the new <see cref="CGBitmapContext" />.</summary>
		/// <value>The storage type of each pixel component.</value>
		public CGComponent Component {
			readonly get => component;
			set => component = value;
		}

		/// <summary>The <see cref="CGBitmapLayout" /> value for the new <see cref="CGBitmapContext" />.</summary>
		/// <value>The arrangement of components in each pixel.</value>
		public CGBitmapLayout Layout {
			readonly get => layout;
			set => layout = value;
		}

		/// <summary>The pixel format for the new <see cref="CGBitmapContext" />.</summary>
		/// <value>The pixel format information for the bitmap.</value>
		public CGImagePixelFormatInfo Format {
			readonly get => format;
			set => format = value;
		}

		/// <summary>The handle for the colorspace of the new <see cref="CGBitmapContext" />.</summary>
		/// <value>The native color space handle, or <see cref="IntPtr.Zero" /> if no color space is set.</value>
		/// <remarks>The handle is not retained. The caller must keep the color space alive while this structure is used.</remarks>
		public IntPtr ColorSpaceHandle {
			readonly get => colorSpace;
			set => colorSpace = value;
		}

		/// <summary>The <see cref="CGColorSpace" /> for the new <see cref="CGBitmapContext" />.</summary>
		/// <value>The bitmap color space, or <see langword="null" /> if no color space handle is set.</value>
		/// <exception cref="ArgumentNullException">The value being assigned is <see langword="null" />.</exception>
		/// <remarks>The caller must keep the assigned color space alive while this structure is used. This structure does not retain it for its lifetime.</remarks>
		public CGColorSpace? ColorSpace {
			readonly get => Runtime.GetINativeObject<CGColorSpace> (colorSpace, false);
			set {
				ArgumentNullException.ThrowIfNull (value);
				// this is unsafe: the calling code must keep the managed CGColorSpace instance around somehow.
				// we call Runtime.RetainAndAutoreleaseNativeObject for two reasons:
				// * it's somewhat safer when the object can be autoreleased (although this typically isn't the case for CGColorSpace objects).
				// * it silences a warning about getting the handle without keeping the object itself alive.
				colorSpace = Runtime.RetainAndAutoreleaseNativeObject (value);
			}
		}

		/// <summary>Whether the new <see cref="CGBitmapContext" /> has premultiplied alpha values.</summary>
		/// <value><see langword="true" /> if the color components are multiplied by alpha; otherwise, <see langword="false" />.</value>
		public bool HasPremultipliedAlpha {
			readonly get => hasPremultipliedAlpha != 0;
			set => hasPremultipliedAlpha = value.AsByte ();
		}

		/// <summary>The byte order for the new <see cref="CGBitmapContext" />.</summary>
		/// <value>The byte order used for pixel components.</value>
		public CFByteOrder ByteOrder {
			readonly get => (CFByteOrder) byteOrder;
			set => byteOrder = (nint) (long) value;
		}

		/// <summary>The EDR target headroom for the new <see cref="CGBitmapContext" />.</summary>
		/// <value>The target extended dynamic range headroom relative to standard dynamic range white.</value>
		public float EdrTargetHeadroom {
			readonly get => edrTargetHeadroom;
			set => edrTargetHeadroom = value;
		}

		/// <summary>Returns a string representation of this <see cref="CGBitmapParameters" />.</summary>
		public override string ToString ()
		{
			return $"CGBitmapParameters[Width={Width};Height={Height};BytesPerPixel={BytesPerPixel};AlignedBytesPerRow={AlignedBytesPerRow};Component={Component};Layout={Layout};Format={Format};ColorSpaceHandle={ColorSpaceHandle};ColorSpace={ColorSpace};HasPremultipliedAlpha={HasPremultipliedAlpha};ByteOrder={ByteOrder};EdrTargetHeadroom={EdrTargetHeadroom}]";
		}
	}
}
