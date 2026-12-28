//
// GLKit/Defs.cs: basic definitions for GLKit
//
// Authors:
//   Miguel de Icaza
//
// Copyright 2011-2014 Xamarin, Inc.
//
// Permission is hereby granted, free of charge, to any person obtaining
// a copy of this software and associated documentation files (the
// "Software"), to deal in the Software without restriction, including
// without limitation the rights to use, copy, modify, merge, publish,
// distribute, sublicense, and/or sell copies of the Software, and to
// permit persons to whom the Software is furnished to do so, subject to
// the following conditions:
// 
// The above copyright notice and this permission notice shall be
// included in all copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
// EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
// MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND
// NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE
// LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION
// OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION
// WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
//

using ModelIO;

#nullable enable

namespace GLKit {

	// GLint (32 bits on 64 bit hardware) -> GLKEffects.h
	/// <summary>Vertex attribute indices used to provide geometry and texture data to GLKit effects.</summary>
	public enum GLKVertexAttrib {
		/// <summary>The vertex's position.</summary>
		Position,
		/// <summary>The surface normal at the vertex, used in lighting calculations.</summary>
		Normal,
		/// <summary>The color supplied for the vertex.</summary>
		Color,
		/// <summary>The first set of texture coordinates for the vertex.</summary>
		TexCoord0,
		/// <summary>The second set of texture coordinates for the vertex.</summary>
		TexCoord1,
	}

	// GLint (32 bits on 64 bit hardware) -> GLKEffectPropertyLight.h
	/// <summary>Specifies how often a GLKit effect calculates lighting.</summary>
	public enum GLKLightingType {
		/// <summary>Calculate lighting at each vertex and interpolate the results between vertices.</summary>
		PerVertex,
		/// <summary>Calculate lighting per fragment using interpolated vertex data.</summary>
		PerPixel,
	}

	// GLint (32 bits on 64 bit hardware) -> GLKEffectPropertyTexture.h
	/// <summary>Specifies how a GLKit effect combines a sampled texture with its incoming color.</summary>
	public enum GLKTextureEnvMode {
		/// <summary>Use the texture color in place of the incoming color.</summary>
		Replace,
		/// <summary>Multiply the incoming color by the texture color.</summary>
		Modulate,
		/// <summary>Blend the texture color over the incoming color using the texture alpha.</summary>
		Decal,
	}

	// GLenum (32 bits on 64 bit hardware) -> GLKEffectPropertyTexture.h
	/// <summary>Texture targets supported by GLKit effects.</summary>
	public enum GLKTextureTarget {
		/// <summary>A two-dimensional texture.</summary>
		Texture2D = 0x0DE1,    // GL_TEXTURE_2D
		/// <summary>A cube map texture with six faces.</summary>
		CubeMap = 0x8513, // GL_TEXTURE_CUBE_MAP
		/// <summary>The number of supported texture targets. This is not a texture target.</summary>
		TargetCt = 2,
	}

	// GLint (32 bits on 64 bit hardware) -> GLKEffectPropertyFog.h
	/// <summary>An enumeration whose values specify different types of fog effect.</summary>
	///     <remarks>In all cases, the fog calculation is clamped to the range 0..1.</remarks>
	public enum GLKFogMode {
		/// <summary>The fog is calculated using Math.Exp(-density * distance).</summary>
		Exp = 0,
		/// <summary>The fog is calculated using Math.Exp(-(density * distance) ^2).</summary>
		Exp2,
		/// <summary>The fog is calculated using (end - distance) / (end - start).</summary>
		Linear,
	}

	// GLint (32 bits on 64 bit hardware) -> GLKView.h
	/// <summary>Color buffer formats for a GLKit view's drawable.</summary>
	public enum GLKViewDrawableColorFormat {
		/// <summary>Eight bits each for red, green, blue, and alpha.</summary>
		RGBA8888 = 0,
		/// <summary>Five bits for red, six for green, and five for blue, with no alpha channel.</summary>
		RGB565,
		/// <summary>Eight bits each for red, green, blue, and alpha, with the color channels encoded as sRGB.</summary>
		SRGBA8888,
	}

	// GLint (32 bits on 64 bit hardware) -> GLKView.h
	/// <summary>Depth buffer formats for a GLKit view's drawable.</summary>
	public enum GLKViewDrawableDepthFormat {
		/// <summary>Do not allocate a depth buffer.</summary>
		None,
		/// <summary>Allocate a depth buffer with 16 bits of precision.</summary>
		Format16,
		/// <summary>Allocate a depth buffer with 24 bits of precision.</summary>
		Format24,
	}

	// GLint (32 bits on 64 bit hardware) -> GLKView.h
	/// <summary>Stencil buffer formats for a GLKit view's drawable.</summary>
	public enum GLKViewDrawableStencilFormat {
		/// <summary>Do not allocate a stencil buffer.</summary>
		FormatNone,
		/// <summary>Allocate an 8-bit stencil buffer.</summary>
		Format8,
	}

	// GLint (32 bits on 64 bit hardware) -> GLKView.h
	/// <summary>Multisampling options for a GLKit view's drawable.</summary>
	public enum GLKViewDrawableMultisample {
		/// <summary>Render without multisample antialiasing.</summary>
		None,
		/// <summary>Render with four samples per pixel for antialiasing.</summary>
		Sample4x,
	}

	// GLint (32 bits on 64 bit hardware) -> GLKTextureLoader.h
	/// <summary>Describes how a loaded texture stores alpha.</summary>
	public enum GLKTextureInfoAlphaState {
		/// <summary>The texture has no alpha channel.</summary>
		None,
		/// <summary>The texture stores color components independently of alpha.</summary>
		NonPremultiplied,
		/// <summary>The texture stores color components already multiplied by alpha.</summary>
		Premultiplied,
	}

	// GLint (32 bits on 64 bit hardware) -> GLKTextureLoader.h
	/// <summary>Describes the position of the origin in a loaded texture.</summary>
	public enum GLKTextureInfoOrigin {
		/// <summary>The texture's origin is not known.</summary>
		Unknown = 0,
		/// <summary>The origin is at the top-left corner of the texture.</summary>
		TopLeft,
		/// <summary>The origin is at the bottom-left corner of the texture.</summary>
		BottomLeft,
	}

	// GLuint (we'll keep `int` for compatibility) -> GLKTextureLoader.h
	/// <summary>Error codes reported by the GLKit texture loader.</summary>
	public enum GLKTextureLoaderError {
		/// <summary>The texture loader could not locate the specified file or URL.</summary>
		FileOrURLNotFound = 0,
		/// <summary>The supplied data object is not valid input for the texture loader.</summary>
		InvalidNSData = 1,
		/// <summary>The supplied Core Graphics image is not valid input for the texture loader.</summary>
		InvalidCGImage = 2,
		/// <summary>The texture loader could not determine how to interpret the supplied path.</summary>
		UnknownPathType = 3,
		/// <summary>The texture loader did not recognize the file format.</summary>
		UnknownFileType = 4,
		/// <summary>The texture loader does not support the PVR texture atlas.</summary>
		PVRAtlasUnsupported = 5,
		/// <summary>The file list for a cube map does not contain one file for each of its six faces.</summary>
		CubeMapInvalidNumFiles = 6,
		/// <summary>Uploading the compressed texture to OpenGL failed.</summary>
		CompressedTextureUpload = 7,
		/// <summary>Uploading the uncompressed texture to OpenGL failed.</summary>
		UncompressedTextureUpload = 8,
		/// <summary>The dimensions supplied for the cube map are unsupported.</summary>
		UnsupportedCubeMapDimensions = 9,
		/// <summary>The texture loader does not support the source image's bit depth.</summary>
		UnsupportedBitDepth = 10,
		/// <summary>The texture loader does not support the format used in the PVR file.</summary>
		UnsupportedPVRFormat = 11,
		/// <summary>The texture loader could not prepare the source data for upload.</summary>
		DataPreprocessingFailure = 12,
		/// <summary>Mipmaps are not supported for this texture.</summary>
		MipmapUnsupported = 13,
		/// <summary>The texture loader does not support the image orientation.</summary>
		UnsupportedOrientation = 14,
		/// <summary>The texture loader could not change the image orientation.</summary>
		ReorientationFailure = 15,
		/// <summary>The texture loader could not multiply the image's color components by alpha.</summary>
		AlphaPremultiplicationFailure = 16,
		/// <summary>The OpenGL ES rendering context is invalid.</summary>
		InvalidEAGLContext = 17,
		/// <summary>The texture format is incompatible with sRGB loading.</summary>
		IncompatibleFormatSRGB = 18,
		/// <summary>The requested OpenGL texture target is unsupported.</summary>
		UnsupportedTextureTarget = 19,
	}

	// glVertexAttribPointer structure values, again, problems with definitions being in different namespaces
	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("macos")]
	[UnsupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("tvos")]
	[ObsoletedOSPlatform ("tvos12.0", "Use 'Metal' instead.")]
	[ObsoletedOSPlatform ("macos10.14", "Use 'Metal' instead.")]
	[ObsoletedOSPlatform ("ios12.0", "Use 'Metal' instead.")]
	[StructLayout (LayoutKind.Sequential)]
	public struct GLKVertexAttributeParameters {
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public uint Type;
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public uint Size;
#if XAMCORE_5_0
		byte normalized;
		public bool Normalized {
			get => normalized != 0;
			set => normalized = value.AsByte ();
		}
#else
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		[MarshalAs (UnmanagedType.I1)]
		public bool Normalized;
#endif

#if !COREBUILD
		[DllImport (Constants.GLKitLibrary, EntryPoint = "GLKVertexAttributeParametersFromModelIO")]
#if XAMCORE_5_0
		extern static GLKVertexAttributeParameters FromVertexFormat_ (nuint vertexFormat);
#else
		extern static GLKVertexAttributeParametersInternal FromVertexFormat_ (nuint vertexFormat);
#endif

		/// <param name="vertexFormat">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static GLKVertexAttributeParameters FromVertexFormat (MDLVertexFormat vertexFormat)
		{
#if XAMCORE_5_0
			return FromVertexFormat_ ((nuint) (ulong) vertexFormat);
#else
			var tmp = FromVertexFormat_ ((nuint) (ulong) vertexFormat);
			var rv = new GLKVertexAttributeParameters ();
			rv.Type = tmp.Type;
			rv.Size = tmp.Size;
			rv.Normalized = tmp.Normalized != 0;
			return rv;
#endif
		}
#endif
	}

#if !XAMCORE_5_0
	[StructLayout (LayoutKind.Sequential)]
	struct GLKVertexAttributeParametersInternal {
		public uint Type;
		public uint Size;
		public byte Normalized;
	}
#endif // !XAMCORE_5_0
}
