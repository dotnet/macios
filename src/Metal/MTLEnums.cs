//
// API for the Metal framework
//
// Authors:
//   Miguel de Icaza
//
// Copyrigh 2014, Xamarin Inc.
//
using System.ComponentModel;
using CoreFoundation;
using ModelIO;

#nullable enable

namespace Metal {

	/// <summary>Specifies the multiplier applied to the source or destination before blending.</summary>
	[Native]
	public enum MTLBlendFactor : ulong {
		/// <summary>Uses a multiplier of zero.</summary>
		Zero = 0,
		/// <summary>Uses a multiplier of one.</summary>
		One = 1,
		/// <summary>Uses the source color, component by component.</summary>
		SourceColor = 2,
		/// <summary>Uses one minus each component of the source color.</summary>
		OneMinusSourceColor = 3,
		/// <summary>Uses the source alpha for every component.</summary>
		SourceAlpha = 4,
		/// <summary>Uses one minus the source alpha for every component.</summary>
		OneMinusSourceAlpha = 5,
		/// <summary>Uses the destination color, component by component.</summary>
		DestinationColor = 6,
		/// <summary>Uses one minus each component of the destination color.</summary>
		OneMinusDestinationColor = 7,
		/// <summary>Uses the destination alpha for every component.</summary>
		DestinationAlpha = 8,
		/// <summary>Uses one minus the destination alpha for every component.</summary>
		OneMinusDestinationAlpha = 9,
		/// <summary>Uses the smaller of the source alpha and one minus the destination alpha for RGB, and one for alpha.</summary>
		SourceAlphaSaturated = 10,
		/// <summary>Uses the constant blend color, component by component.</summary>
		BlendColor = 11,
		/// <summary>Uses one minus each component of the constant blend color.</summary>
		OneMinusBlendColor = 12,
		/// <summary>Uses the alpha of the constant blend color for every component.</summary>
		BlendAlpha = 13,
		/// <summary>Uses one minus the alpha of the constant blend color for every component.</summary>
		OneMinusBlendAlpha = 14,
		/// <summary>Uses the second source color, component by component, in dual-source blending.</summary>
		[MacCatalyst (13, 1)]
		Source1Color = 15,
		/// <summary>Uses one minus each component of the second source color in dual-source blending.</summary>
		[MacCatalyst (13, 1)]
		OneMinusSource1Color = 16,
		/// <summary>Uses the second source alpha for every component in dual-source blending.</summary>
		[MacCatalyst (13, 1)]
		Source1Alpha = 17,
		/// <summary>Uses one minus the second source alpha for every component in dual-source blending.</summary>
		[MacCatalyst (13, 1)]
		OneMinusSource1Alpha = 18,
		/// <summary>Defers the blend factor to pipeline specialization. Until then, it acts as <see cref="One" /> for source factors and <see cref="Zero" /> for destination factors.</summary>
		[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
		Unspecialized = 19,
	}

	/// <summary>How the source and destination values are combined.</summary>
	[Native]
	public enum MTLBlendOperation : ulong {
		/// <summary>Adds the scaled source and destination values.</summary>
		Add = 0,
		/// <summary>Subtracts the scaled destination value from the scaled source value.</summary>
		Subtract = 1,
		/// <summary>Subtracts the scaled source value from the scaled destination value.</summary>
		ReverseSubtract = 2,
		/// <summary>Selects the smaller of the source and destination values without applying blend factors.</summary>
		Min = 3,
		/// <summary>Selects the larger of the source and destination values without applying blend factors.</summary>
		Max = 4,
		/// <summary>Defers the blend operation to pipeline specialization. Until then, it acts as <see cref="Add" />.</summary>
		[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
		Unspecialized = 5,
	}

	/// <summary>Permits or restricts writing to specific color channels.</summary>
	[Native]
	[Flags]
	public enum MTLColorWriteMask : ulong {
		/// <summary>Disables writes to all color channels.</summary>
		None = 0,
		/// <summary>Enables writes to the red channel.</summary>
		Red = 0x1 << 3,
		/// <summary>Enables writes to the green channel.</summary>
		Green = 0x1 << 2,
		/// <summary>Enables writes to the blue channel.</summary>
		Blue = 0x1 << 1,
		/// <summary>Enables writes to the alpha channel.</summary>
		Alpha = 0x1 << 0,
		/// <summary>Enables writes to all color channels.</summary>
		All = 0xf,
		/// <summary>Defers the write mask to pipeline specialization. Until then, it acts as <see cref="All" />.</summary>
		[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
		Unspecialized = 0x10,
	}

	/// <summary>Reports the current stage of a command buffer, from creation through completion or failure.</summary>
	[Native]
	public enum MTLCommandBufferStatus : ulong {
		/// <summary>The command buffer has not been placed in a command queue.</summary>
		NotEnqueued,
		/// <summary>The command buffer is in a command queue but has not been committed.</summary>
		Enqueued,
		/// <summary>The command buffer has been committed but is not yet scheduled to run.</summary>
		Committed,
		/// <summary>The command buffer's dependencies have been resolved and it is scheduled to run.</summary>
		Scheduled,
		/// <summary>The command buffer finished executing successfully.</summary>
		Completed,
		/// <summary>The command buffer stopped executing because of an error.</summary>
		Error,
	}

	/// <summary>Enumeration of error codes describing why a command buffer has failed.</summary>
	[Native]
	[ErrorDomain ("MTLCommandBufferErrorDomain")]
	public enum MTLCommandBufferError : ulong {
		/// <summary>No error occurred.</summary>
		None = 0,
		/// <summary>An internal Metal error occurred.</summary>
		Internal = 1,
		/// <summary>The GPU stopped executing the command buffer because it took too long.</summary>
		Timeout = 2,
		/// <summary>The command buffer caused a GPU page fault that could not be resolved.</summary>
		PageFault = 3,
		/// <summary>Access to the GPU was revoked because the client caused too many timeouts or hangs.</summary>
		Blacklisted = 4,
		/// <summary>The process is not allowed to use the device.</summary>
		NotPermitted = 7,
		/// <summary>There was not enough memory to run the command buffer.</summary>
		OutOfMemory = 8,
		/// <summary>The command buffer referenced an invalid resource, such as one that was released too early.</summary>
		InvalidResource = 9,
		/// <summary>The render pass exceeded an internal limit for memoryless attachments.</summary>
		Memoryless = 10,
		/// <summary>Indicates that the device was removed.</summary>
		DeviceRemoved = 11,
		/// <summary>Execution stopped because a GPU function exceeded the available call stack.</summary>
		StackOverflow = 12,
	}

	/// <summary>An action performed at the start of a rendering pass.</summary>
	[Native]
	public enum MTLLoadAction : ulong {
		/// <summary>Does not load or clear the attachment. Its initial contents are undefined.</summary>
		DontCare,
		/// <summary>Loads the existing contents of the attachment.</summary>
		Load,
		/// <summary>Initializes the attachment to its configured clear value.</summary>
		Clear,
	}

	/// <summary>The action to be performed at the end of a rendering pass.</summary>
	[Native]
	public enum MTLStoreAction : ulong {
		/// <summary>Does not preserve the attachment contents after the render pass.</summary>
		DontCare,
		/// <summary>Preserves the attachment contents.</summary>
		Store,
		/// <summary>Resolves the multisample attachment into its resolve texture without preserving the multisample contents.</summary>
		MultisampleResolve,
		/// <summary>Preserves the multisample attachment and resolves it into its resolve texture.</summary>
		[MacCatalyst (13, 1)]
		StoreAndMultisampleResolve,
		/// <summary>Defers the decision to the render command encoder. Set the actual action before ending encoding.</summary>
		[MacCatalyst (13, 1)]
		Unknown,
		/// <summary>Indicates that data will be stored in a way that does not consider the sample position.</summary>
		[MacCatalyst (13, 1)]
		CustomSampleDepthStore,
	}

	/// <summary>The dimensionality of each texture and how multiple images are arranged.</summary>
	[Native]
	public enum MTLTextureType : ulong {
		/// <summary>A one-dimensional texture.</summary>
		k1D = 0,
		/// <summary>An array of one-dimensional textures.</summary>
		k1DArray = 1,
		/// <summary>A two-dimensional texture.</summary>
		k2D = 2,
		/// <summary>An array of two-dimensional textures.</summary>
		k2DArray = 3,
		/// <summary>A two-dimensional texture with multiple samples per texel.</summary>
		k2DMultisample = 4,
		/// <summary>A cube texture with six faces.</summary>
		kCube = 5,
		/// <summary>An array of cube textures.</summary>
		[MacCatalyst (13, 1)]
		kCubeArray = 6,
		/// <summary>A three-dimensional texture.</summary>
		k3D = 7,
		/// <summary>An array of two-dimensional multisample textures.</summary>
		[MacCatalyst (13, 1)]
		k2DMultisampleArray = 8,
		/// <summary>A linear array of texels that a shader accesses using an integer index.</summary>
		[MacCatalyst (13, 1)]
		kTextureBuffer = 9,
	}

	/// <summary>Options for calculating the pixel value returned within a mipmap level.</summary>
	[Native]
	public enum MTLSamplerMinMagFilter : ulong {
		/// <summary>Reads the texel nearest to the sample location within the selected mip level.</summary>
		Nearest,
		/// <summary>Interpolates between neighboring texels within the selected mip level.</summary>
		Linear,
	}

	/// <summary>Options for calculating the pixel value returned with multiple mipmap levels.</summary>
	[Native]
	public enum MTLSamplerMipFilter : ulong {
		/// <summary>Samples only mip level zero.</summary>
		NotMipmapped,
		/// <summary>Samples the mip level nearest to the requested level of detail.</summary>
		Nearest,
		/// <summary>Samples the two mip levels around the requested level of detail and interpolates their results.</summary>
		Linear,
	}

	/// <summary>The wrapping mode. Used when a fetch falls outside the bounds of a texture.</summary>
	[Native]
	public enum MTLSamplerAddressMode : ulong {
		/// <summary>Uses the nearest edge texel for coordinates outside the texture.</summary>
		ClampToEdge = 0,
		/// <summary>Mirrors negative coordinates into the texture range, then clamps to the nearest edge.</summary>
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		MirrorClampToEdge = 1,
		/// <summary>Wraps coordinates so the texture repeats without mirroring.</summary>
		Repeat = 2,
		/// <summary>Repeats the texture, reversing the sampling direction on alternate repetitions.</summary>
		MirrorRepeat = 3,
		/// <summary>Returns transparent black outside a texture with alpha, or opaque black if it has no alpha channel.</summary>
		ClampToZero = 4,

		/// <summary>Uses the sampler's configured border color outside the texture.</summary>
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		ClampToBorderColor = 5,
	}

	/// <summary>Enumerates vertex data formats (type and number).</summary>
	[Native]
	public enum MTLVertexFormat : ulong {
		/// <summary>Indicates that no vertex attribute format is specified.</summary>
		Invalid = 0,

		/// <summary>Two unsigned 8-bit integers.</summary>
		UChar2 = 1,
		/// <summary>Three unsigned 8-bit integers.</summary>
		UChar3 = 2,
		/// <summary>Four unsigned 8-bit integers.</summary>
		UChar4 = 3,

		/// <summary>Two signed 8-bit integers.</summary>
		Char2 = 4,
		/// <summary>Three signed 8-bit integers.</summary>
		Char3 = 5,
		/// <summary>Four signed 8-bit integers.</summary>
		Char4 = 6,

		/// <summary>Two unsigned 8-bit integers, mapped to 0 to 1.</summary>
		UChar2Normalized = 7,
		/// <summary>Three unsigned 8-bit integers, mapped to 0 to 1.</summary>
		UChar3Normalized = 8,
		/// <summary>Four unsigned 8-bit integers, mapped to 0 to 1.</summary>
		UChar4Normalized = 9,

		/// <summary>Two signed 8-bit integers, mapped to -1 to 1.</summary>
		Char2Normalized = 10,
		/// <summary>Three signed 8-bit integers, mapped to -1 to 1.</summary>
		Char3Normalized = 11,
		/// <summary>Four signed 8-bit integers, mapped to -1 to 1.</summary>
		Char4Normalized = 12,

		/// <summary>Two unsigned 16-bit integers.</summary>
		UShort2 = 13,
		/// <summary>Three unsigned 16-bit integers.</summary>
		UShort3 = 14,
		/// <summary>Four unsigned 16-bit integers.</summary>
		UShort4 = 15,

		/// <summary>Two signed 16-bit integers.</summary>
		Short2 = 16,
		/// <summary>Three signed 16-bit integers.</summary>
		Short3 = 17,
		/// <summary>Four signed 16-bit integers.</summary>
		Short4 = 18,

		/// <summary>Two unsigned 16-bit integers, mapped to 0 to 1.</summary>
		UShort2Normalized = 19,
		/// <summary>Three unsigned 16-bit integers, mapped to 0 to 1.</summary>
		UShort3Normalized = 20,
		/// <summary>Four unsigned 16-bit integers, mapped to 0 to 1.</summary>
		UShort4Normalized = 21,

		/// <summary>Two signed 16-bit integers, mapped to -1 to 1.</summary>
		Short2Normalized = 22,
		/// <summary>Three signed 16-bit integers, mapped to -1 to 1.</summary>
		Short3Normalized = 23,
		/// <summary>Four signed 16-bit integers, mapped to -1 to 1.</summary>
		Short4Normalized = 24,

		/// <summary>Two half-precision floating-point values.</summary>
		Half2 = 25,
		/// <summary>Three half-precision floating-point values.</summary>
		Half3 = 26,
		/// <summary>Four half-precision floating-point values.</summary>
		Half4 = 27,

		/// <summary>One single-precision floating-point value.</summary>
		Float = 28,
		/// <summary>Two single-precision floating-point values.</summary>
		Float2 = 29,
		/// <summary>Three single-precision floating-point values.</summary>
		Float3 = 30,
		/// <summary>Four single-precision floating-point values.</summary>
		Float4 = 31,
		/// <summary>One signed 32-bit integer.</summary>
		Int = 32,
		/// <summary>Two signed 32-bit integers.</summary>
		Int2 = 33,
		/// <summary>Three signed 32-bit integers.</summary>
		Int3 = 34,
		/// <summary>Four signed 32-bit integers.</summary>
		Int4 = 35,

		/// <summary>One unsigned 32-bit integer.</summary>
		UInt = 36,
		/// <summary>Two unsigned 32-bit integers.</summary>
		UInt2 = 37,
		/// <summary>Three unsigned 32-bit integers.</summary>
		UInt3 = 38,
		/// <summary>Four unsigned 32-bit integers.</summary>
		UInt4 = 39,

		/// <summary>Four packed signed normalized integers: three 10-bit components and one 2-bit component.</summary>
		Int1010102Normalized = 40,
		/// <summary>Four packed unsigned normalized integers: three 10-bit components and one 2-bit component.</summary>
		UInt1010102Normalized = 41,

		/// <summary>Four unsigned normalized 8-bit components in BGRA order.</summary>
		[MacCatalyst (13, 1)]
		UChar4NormalizedBgra = 42,
		/// <summary>Indicates a single unsigned 8-bit character.</summary>
		[MacCatalyst (13, 1)]
		UChar = 45,
		/// <summary>Indicates a single signed 8-bit character.</summary>
		[MacCatalyst (13, 1)]
		Char = 46,
		/// <summary>One unsigned normalized 8-bit integer.</summary>
		[MacCatalyst (13, 1)]
		UCharNormalized = 47,

		/// <summary>Indicates a single normalized signed 8-bit character.</summary>
		[MacCatalyst (13, 1)]
		CharNormalized = 48,
		/// <summary>One unsigned 16-bit integer.</summary>
		[MacCatalyst (13, 1)]
		UShort = 49,
		/// <summary>Indicates a single signed 16-bit two's complement value.</summary>
		[MacCatalyst (13, 1)]
		Short = 50,
		/// <summary>One unsigned normalized 16-bit integer.</summary>
		[MacCatalyst (13, 1)]
		UShortNormalized = 51,
		/// <summary>One signed normalized 16-bit integer.</summary>
		[MacCatalyst (13, 1)]
		ShortNormalized = 52,

		/// <summary>Indicates a single half-precision floating point value.</summary>
		[MacCatalyst (13, 1)]
		Half = 53,

		/// <summary>A packed unsigned floating-point RGB value with 11 bits each for red and green and 10 bits for blue.</summary>
		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		FloatRG11B10 = 54,
		/// <summary>A packed unsigned floating-point RGB value with three 9-bit mantissas and a shared 5-bit exponent.</summary>
		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		FloatRgb9E5 = 55,
	}

	/// <summary>Specifies how a texture stores color, depth, or stencil data.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLPixelFormat : ulong {
		/// <summary>Indicates an invalid pixel format.</summary>
		Invalid = 0,
		/// <summary>Indicates the unsigned, normalized integer format.</summary>
		A8Unorm = 1,
		/// <summary>Indicates a single 8-bit normalized integer format.</summary>
		R8Unorm = 10,
		/// <summary>Indicates a single 8-bit unnormalized signed integer format with sRGB-Linear conversion.</summary>
		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		R8Unorm_sRGB = 11,
		/// <summary>Indicates a single 8-bit normalized integer format.</summary>
		R8Snorm = 12,
		/// <summary>Indicates a single 8-bit unsigned integer format.</summary>
		R8Uint = 13,
		/// <summary>Indicates a single 8-bit signed integer format.</summary>
		R8Sint = 14,
		/// <summary>Indicates a single 16-bit normalized integer format.</summary>
		R16Unorm = 20,
		/// <summary>Indicates a single 16-bit normalized integer format.</summary>
		R16Snorm = 22,
		/// <summary>Indicates a single 16-bit unsigned integer format.</summary>
		R16Uint = 23,
		/// <summary>Indicates a single 16-bit signed integer format.</summary>
		R16Sint = 24,
		/// <summary>Indicates a single 16-bit floating point format.</summary>
		R16Float = 25,
		/// <summary>Indicates a 2-channel unnormalized signed integer format with 8 bits per channel.</summary>
		RG8Unorm = 30,
		/// <summary>Indicates a 2-channel unnormalized signed integer format with 8 bits per channel and sRGB-Linear conversion.</summary>
		[MacCatalyst (13, 1)]
		RG8Unorm_sRGB = 31,
		/// <summary>Indicates a 2-channel normalized signed integer format with 8 bits per channel.</summary>
		RG8Snorm = 32,
		/// <summary>Indicates a 2-channel unsigned integer format with 8 bits per channel.</summary>
		RG8Uint = 33,
		/// <summary>Indicates a 2-channel signed integer format with 8 bits per channel.</summary>
		RG8Sint = 34,
		/// <summary>Indicates a 5-bit B, 6-bit G, and 5-bit R unsigned, normalized integer format.</summary>
		[MacCatalyst (13, 1)]
		B5G6R5Unorm = 40,
		/// <summary>Indicates the unsigned, normalized integer format.</summary>
		[MacCatalyst (13, 1)]
		A1BGR5Unorm = 41,
		/// <summary>Indicates the unsigned, normalized integer format.</summary>
		[MacCatalyst (13, 1)]
		ABGR4Unorm = 42,
		/// <summary>Indicates a 5-bit B, 6-bit G, 5-bit R, and 1-bit Alpha unnormalized signed integer format.</summary>
		[MacCatalyst (13, 1)]
		BGR5A1Unorm = 43,
		/// <summary>A three-channel, 8-bit-per-channel normalized unsigned integer RGB format for texture buffers without shader-write usage.</summary>
		[Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0), TV (27, 0)]
		RGB8Unorm = 45,
		/// <summary>A three-channel, 8-bit-per-channel normalized signed integer RGB format for texture buffers without shader-write usage.</summary>
		[Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0), TV (27, 0)]
		RGB8Snorm = 46,
		/// <summary>A three-channel, 8-bit-per-channel unsigned integer RGB format for texture buffers without shader-write usage.</summary>
		[Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0), TV (27, 0)]
		RGB8Uint = 47,
		/// <summary>A three-channel, 8-bit-per-channel signed integer RGB format for texture buffers without shader-write usage.</summary>
		[Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0), TV (27, 0)]
		RGB8Sint = 48,
		/// <summary>Indicates a single 32-bit unsigned integer format.</summary>
		R32Uint = 53,
		/// <summary>Indicates a single 32-bit signed integer format.</summary>
		R32Sint = 54,
		/// <summary>Indicates a single 32-bit floating point format.</summary>
		R32Float = 55,
		/// <summary>Indicates a 2-channel unnormalized signed integer format with 16 bits per channel.</summary>
		RG16Unorm = 60,
		/// <summary>Indicates a 2-channel normalized integer format with 16 bits per channel.</summary>
		RG16Snorm = 62,
		/// <summary>Indicates a 2-channel unsigned integer format with 16 bits per channel.</summary>
		RG16Uint = 63,
		/// <summary>Indicates a 2-channel signed integer format with 16 bits per channel.</summary>
		RG16Sint = 64,
		/// <summary>Indicates a 2-channel floating point format with 16 bits per channel.</summary>
		RG16Float = 65,
		/// <summary>Indicates a format with 4 8-bit normalized unsigned integer channels.</summary>
		RGBA8Unorm = 70,
		/// <summary>Indicates a format with 4 8-bit normalized unsigned integer channels, with sRGB-Linear conversion.</summary>
		RGBA8Unorm_sRGB = 71,
		/// <summary>Indicates a format with 4 8-bit normalized signed integer channels.</summary>
		RGBA8Snorm = 72,
		/// <summary>Indicates a format with 4 8-bit unsigned integer channels.</summary>
		RGBA8Uint = 73,
		/// <summary>Indicates a format with 4 8-bit signed integer channels.</summary>
		RGBA8Sint = 74,
		/// <summary>Indicates an 8-bit BGRA unnormalized signed integer format.</summary>
		BGRA8Unorm = 80,
		/// <summary>Indicates an 8-bit BGRA unnormalized signed integer format with sRGB-Linear conversion</summary>
		BGRA8Unorm_sRGB = 81,
		/// <summary>Indicates a format with 10-bit normalized unsigned integer RGB values plus 2 alpha bits.</summary>
		RGB10A2Unorm = 90,
		/// <summary>Indicates a format with 10-bit unsigned integer RGB values plus 2 alpha bits.</summary>
		RGB10A2Uint = 91,
		/// <summary>Indicates an 11-bit RG plus 10-bit B value floating-point format.</summary>
		RG11B10Float = 92,
		/// <summary>Indicates a format with 9 bits per RGB channel plus a 5-bit shared exponent.</summary>
		RGB9E5Float = 93,
		/// <summary>Indicates a 10-bit B, 10-bit G, 10-bit R, and 2-bit Alpha normalized unsigned integer format.</summary>
		[MacCatalyst (13, 1)]
		BGR10A2Unorm = 94,
		/// <summary>A three-channel, 16-bit-per-channel normalized unsigned integer RGB format for texture buffers without shader-write usage.</summary>
		[Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0), TV (27, 0)]
		RGB16Unorm = 95,
		/// <summary>A three-channel, 16-bit-per-channel normalized signed integer RGB format for texture buffers without shader-write usage.</summary>
		[Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0), TV (27, 0)]
		RGB16Snorm = 96,
		/// <summary>A three-channel, 16-bit-per-channel unsigned integer RGB format for texture buffers without shader-write usage.</summary>
		[Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0), TV (27, 0)]
		RGB16Uint = 97,
		/// <summary>A three-channel, 16-bit-per-channel signed integer RGB format for texture buffers without shader-write usage.</summary>
		[Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0), TV (27, 0)]
		RGB16Sint = 98,
		/// <summary>A three-channel, 16-bit-per-channel floating-point RGB format for texture buffers without shader-write usage.</summary>
		[Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0), TV (27, 0)]
		RGB16Float = 99,
		/// <summary>Indicates a 2-channel unsigned integer format with 32 bits per channel.</summary>
		RG32Uint = 103,
		/// <summary>Indicates a 2-channel signed integer format with 32 bits per channel.</summary>
		RG32Sint = 104,
		/// <summary>Indicates a 2-channel floating point format with 32 bits per channel.</summary>
		RG32Float = 105,
		/// <summary>Indicates a format with 4 16-bit normalized unsigned integer channels.</summary>
		RGBA16Unorm = 110,
		/// <summary>Indicates a format with 4 16-bit normalized signed integer channels.</summary>
		RGBA16Snorm = 112,
		/// <summary>Indicates a format with 4 16-bit unsigned integer channels.</summary>
		RGBA16Uint = 113,
		/// <summary>Indicates a format with 4 16-bit signed integer channels.</summary>
		RGBA16Sint = 114,
		/// <summary>Indicates a format with 4 16-bit floating point channels.</summary>
		RGBA16Float = 115,
		/// <summary>A three-channel, 32-bit-per-channel unsigned integer RGB format for texture buffers without shader-write usage.</summary>
		[Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0), TV (27, 0)]
		RGB32Uint = 120,
		/// <summary>A three-channel, 32-bit-per-channel signed integer RGB format for texture buffers without shader-write usage.</summary>
		[Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0), TV (27, 0)]
		RGB32Sint = 121,
		/// <summary>A three-channel, 32-bit-per-channel floating-point RGB format for texture buffers without shader-write usage.</summary>
		[Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0), TV (27, 0)]
		RGB32Float = 122,
		/// <summary>Indicates a format with 4 32-bit unsigned integer channels.</summary>
		RGBA32Uint = 123,
		/// <summary>Indicates a format with 4 32-bit signed integer channels.</summary>
		RGBA32Sint = 124,
		/// <summary>Indicates a format with 4 32-bit floating point channels.</summary>
		RGBA32Float = 125,
		/// <summary>BC1-compressed RGB with optional one-bit alpha.</summary>
		[NoTV]
		[NoiOS]
		[NoMacCatalyst]
		BC1RGBA = 130,
		/// <summary>BC1-compressed sRGB with optional one-bit alpha.</summary>
		[NoTV]
		[NoiOS]
		[NoMacCatalyst]
		BC1_RGBA_sRGB = 131,
		/// <summary>BC2-compressed RGB with explicit 4-bit alpha.</summary>
		[NoTV]
		[NoiOS]
		[NoMacCatalyst]
		BC2RGBA = 132,
		/// <summary>BC2-compressed sRGB with explicit 4-bit alpha.</summary>
		[NoTV]
		[NoiOS]
		[NoMacCatalyst]
		BC2_RGBA_sRGB = 133,
		/// <summary>BC3-compressed RGB with interpolated alpha.</summary>
		[NoTV]
		[NoiOS]
		[NoMacCatalyst]
		BC3RGBA = 134,
		/// <summary>BC3-compressed sRGB with interpolated alpha.</summary>
		[NoTV]
		[NoiOS]
		[NoMacCatalyst]
		BC3_RGBA_sRGB = 135,
		/// <summary>BC4-compressed red data with unsigned normalized values.</summary>
		[NoTV]
		[NoiOS]
		[NoMacCatalyst]
		BC4_RUnorm = 140,
		/// <summary>BC4-compressed red data with signed normalized values.</summary>
		[NoTV]
		[NoiOS]
		[NoMacCatalyst]
		BC4_RSnorm = 141,
		/// <summary>BC5-compressed red and green data with unsigned normalized values.</summary>
		[NoTV]
		[NoiOS]
		[NoMacCatalyst]
		BC5_RGUnorm = 142,
		/// <summary>BC5-compressed red and green data with signed normalized values.</summary>
		[NoTV]
		[NoiOS]
		[NoMacCatalyst]
		BC5_RGSnorm = 143,
		/// <summary>BC6H-compressed RGB with signed floating-point values.</summary>
		[NoTV]
		[NoiOS]
		[NoMacCatalyst]
		BC6H_RGBFloat = 150,
		/// <summary>BC6H-compressed RGB with unsigned floating-point values.</summary>
		[NoTV]
		[NoiOS]
		[NoMacCatalyst]
		BC6H_RGBUFloat = 151,
		/// <summary>BC7-compressed RGBA with unsigned normalized values.</summary>
		[NoTV]
		[NoiOS]
		[NoMacCatalyst]
		BC7_RGBAUnorm = 152,
		/// <summary>BC7-compressed sRGB with unsigned normalized alpha.</summary>
		[NoTV]
		[NoiOS]
		[NoMacCatalyst]
		BC7_RGBAUnorm_sRGB = 153,

		/// <summary>Indicatea a 2bpp PVRTC RGB format.</summary>
		[Deprecated (PlatformName.iOS, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.MacOSX, 15, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.TvOS, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		PVRTC_RGB_2BPP = 160,

		/// <summary>Indicatea a 2bpp PVRTC RGB format with sRGB-Linear conversion.</summary>
		[Deprecated (PlatformName.iOS, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.MacOSX, 15, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.TvOS, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		PVRTC_RGB_2BPP_sRGB = 161,

		/// <summary>Indicatea a 4bpp PVRTC RGB format.</summary>
		[Deprecated (PlatformName.iOS, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.MacOSX, 15, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.TvOS, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		PVRTC_RGB_4BPP = 162,

		/// <summary>Indicatea a 4bpp PVRTC RGB format with sRGB-Linear conversion.</summary>
		[Deprecated (PlatformName.iOS, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.MacOSX, 15, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.TvOS, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		PVRTC_RGB_4BPP_sRGB = 163,

		/// <summary>Indicatea a 2bpp PVRTC RGBA format.</summary>
		[Deprecated (PlatformName.iOS, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.MacOSX, 15, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.TvOS, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		PVRTC_RGBA_2BPP = 164,

		/// <summary>Indicatea a 2bpp PVRTC RGBA format with sRGB-Linear conversion.</summary>
		[Deprecated (PlatformName.iOS, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.MacOSX, 15, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.TvOS, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		PVRTC_RGBA_2BPP_sRGB = 165,

		/// <summary>Indicatea a 4bpp PVRTC RGBA format.</summary>
		[Deprecated (PlatformName.iOS, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.MacOSX, 15, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.TvOS, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		PVRTC_RGBA_4BPP = 166,

		/// <summary>Indicatea a 4bpp PVRTC RGBA format with sRGB-Linear conversion.</summary>
		[Deprecated (PlatformName.iOS, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.MacOSX, 15, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		[Deprecated (PlatformName.TvOS, 18, 0, message: "Use ASTC/ETC2/BC formats instead.")]
		PVRTC_RGBA_4BPP_sRGB = 167,

		/// <summary>Indicates a single-channel EAC, unnormalized signed integer format.</summary>
		EAC_R11Unorm = 170,
		/// <summary>Indicates a single-channel EAC, normalized signed integer format.</summary>
		EAC_R11Snorm = 172,
		/// <summary>Indicates a two-channel EAC, unnormalized signed integer format.</summary>
		EAC_RG11Unorm = 174,
		/// <summary>Indicates a two-channel EAC, normalized signed integer format.</summary>
		EAC_RG11Snorm = 176,
		/// <summary>Indicates an 8-bit RGB EAC format.</summary>
		EAC_RGBA8 = 178,
		/// <summary>Indicates an 8-bit RGBa EAC format with sRGB-Linear conversion.</summary>
		EAC_RGBA8_sRGB = 179,
		/// <summary>Indicates an ETC2 format.</summary>
		ETC2_RGB8 = 180,
		/// <summary>Indicates an ETC2 format with sRGB-Linear conversion.</summary>
		ETC2_RGB8_sRGB = 181,
		/// <summary>Indicates an ETC2 format with 8-bit RGB channels and a single-bit Alpha channel.</summary>
		ETC2_RGB8A1 = 182,
		/// <summary>Indicates an ETC2 format with 8-bit RGB channels and a single-bit Alpha channel, with sRGB-Linear conversion.</summary>
		ETC2_RGB8A1_sRGB = 183,


		/// <summary>Indicates the 4x4 ASTC format, with sRGB-Linear conversion.</summary>
		ASTC_4x4_sRGB = 186,
		/// <summary>Indicates the 5x4 ASTC format, with sRGB-Linear conversion.</summary>
		ASTC_5x4_sRGB = 187,
		/// <summary>Indicates the 5x5 ASTC format, with sRGB-Linear conversion.</summary>
		ASTC_5x5_sRGB = 188,
		/// <summary>Indicates the 6x5 ASTC format, with sRGB-Linear conversion.</summary>
		ASTC_6x5_sRGB = 189,
		/// <summary>Indicates the 6x6 ASTC format, with sRGB-Linear conversion.</summary>
		ASTC_6x6_sRGB = 190,
		/// <summary>Indicates the 8x5 ASTC format, with sRGB-Linear conversion.</summary>
		ASTC_8x5_sRGB = 192,
		/// <summary>Indicates the 8x6 ASTC format, with sRGB-Linear conversion.</summary>
		ASTC_8x6_sRGB = 193,
		/// <summary>Indicates the 8x8 ASTC format, with sRGB-Linear conversion.</summary>
		ASTC_8x8_sRGB = 194,
		/// <summary>Indicates the 10x5 ASTC format, with sRGB-Linear conversion.</summary>
		ASTC_10x5_sRGB = 195,
		/// <summary>Indicates the 10x6 ASTC format, with sRGB-Linear conversion.</summary>
		ASTC_10x6_sRGB = 196,
		/// <summary>Indicates the 10x8 ASTC format, with sRGB-Linear conversion.</summary>
		ASTC_10x8_sRGB = 197,
		/// <summary>Indicates the 10x10 ASTC format, with sRGB-Linear conversion.</summary>
		ASTC_10x10_sRGB = 198,
		/// <summary>Indicates the 12x10 ASTC format, with sRGB-Linear conversion.</summary>
		ASTC_12x10_sRGB = 199,
		/// <summary>Indicates the 12x12 ASTC format, with sRGB-Linear conversion.</summary>
		ASTC_12x12_sRGB = 200,

		/// <summary>Indicates the 4x4 ASTC, low dynamic range format.</summary>
		ASTC_4x4_LDR = 204,
		/// <summary>Indicates the 5x4 ASTC, low dynamic range format.</summary>
		ASTC_5x4_LDR = 205,
		/// <summary>Indicates the 5x5 ASTC, low dynamic range format.</summary>
		ASTC_5x5_LDR = 206,
		/// <summary>Indicates the 6x5 ASTC, low dynamic range format.</summary>
		ASTC_6x5_LDR = 207,
		/// <summary>Indicates the 6x6 ASTC, low dynamic range format.</summary>
		ASTC_6x6_LDR = 208,
		/// <summary>Indicates the 8x5 ASTC, low dynamic range format.</summary>
		ASTC_8x5_LDR = 210,
		/// <summary>Indicates the 8x6 ASTC, low dynamic range format.</summary>
		ASTC_8x6_LDR = 211,
		/// <summary>Indicates the 8x8 ASTC, low dynamic range format.</summary>
		ASTC_8x8_LDR = 212,
		/// <summary>Indicates the 10x5 ASTC, low dynamic range format.</summary>
		ASTC_10x5_LDR = 213,
		/// <summary>Indicates the 10x6 ASTC, low dynamic range format.</summary>
		ASTC_10x6_LDR = 214,
		/// <summary>Indicates the 10x8 ASTC, low dynamic range format.</summary>
		ASTC_10x8_LDR = 215,
		/// <summary>Indicates the 10x10 ASTC, low dynamic range format.</summary>
		ASTC_10x10_LDR = 216,
		/// <summary>Indicates the 12x10 ASTC, low dynamic range format.</summary>
		ASTC_12x10_LDR = 217,
		/// <summary>Indicates the 12x12 ASTC, low dynamic range format.</summary>
		ASTC_12x12_LDR = 218,

		/// <summary>ASTC-compressed high-dynamic-range RGBA in 4x4-texel blocks.</summary>
		[TV (16, 0)]
		[MacCatalyst (13, 1)]
		ASTC_4x4_HDR = 222,
		/// <summary>ASTC-compressed high-dynamic-range RGBA in 5x4-texel blocks.</summary>
		[TV (16, 0)]
		[MacCatalyst (13, 1)]
		ASTC_5x4_HDR = 223,
		/// <summary>ASTC-compressed high-dynamic-range RGBA in 5x5-texel blocks.</summary>
		[TV (16, 0)]
		[MacCatalyst (13, 1)]
		ASTC_5x5_HDR = 224,
		/// <summary>ASTC-compressed high-dynamic-range RGBA in 6x5-texel blocks.</summary>
		[TV (16, 0)]
		[MacCatalyst (13, 1)]
		ASTC_6x5_HDR = 225,
		/// <summary>ASTC-compressed high-dynamic-range RGBA in 6x6-texel blocks.</summary>
		[TV (16, 0)]
		[MacCatalyst (13, 1)]
		ASTC_6x6_HDR = 226,
		/// <summary>ASTC-compressed high-dynamic-range RGBA in 8x5-texel blocks.</summary>
		[TV (16, 0)]
		[MacCatalyst (13, 1)]
		ASTC_8x5_HDR = 228,
		/// <summary>ASTC-compressed high-dynamic-range RGBA in 8x6-texel blocks.</summary>
		[TV (16, 0)]
		[MacCatalyst (13, 1)]
		ASTC_8x6_HDR = 229,
		/// <summary>ASTC-compressed high-dynamic-range RGBA in 8x8-texel blocks.</summary>
		[TV (16, 0)]
		[MacCatalyst (13, 1)]
		ASTC_8x8_HDR = 230,
		/// <summary>ASTC-compressed high-dynamic-range RGBA in 10x5-texel blocks.</summary>
		[TV (16, 0)]
		[MacCatalyst (13, 1)]
		ASTC_10x5_HDR = 231,
		/// <summary>ASTC-compressed high-dynamic-range RGBA in 10x6-texel blocks.</summary>
		[TV (16, 0)]
		[MacCatalyst (13, 1)]
		ASTC_10x6_HDR = 232,
		/// <summary>ASTC-compressed high-dynamic-range RGBA in 10x8-texel blocks.</summary>
		[TV (16, 0)]
		[MacCatalyst (13, 1)]
		ASTC_10x8_HDR = 233,
		/// <summary>ASTC-compressed high-dynamic-range RGBA in 10x10-texel blocks.</summary>
		[TV (16, 0)]
		[MacCatalyst (13, 1)]
		ASTC_10x10_HDR = 234,
		/// <summary>ASTC-compressed high-dynamic-range RGBA in 12x10-texel blocks.</summary>
		[TV (16, 0)]
		[MacCatalyst (13, 1)]
		ASTC_12x10_HDR = 235,
		/// <summary>ASTC-compressed high-dynamic-range RGBA in 12x12-texel blocks.</summary>
		[TV (16, 0)]
		[MacCatalyst (13, 1)]
		ASTC_12x12_HDR = 236,

		/// <summary>Indicates a red-green horizontally subsampled format.</summary>
		GBGR422 = 240,
		/// <summary>Indicates a red-green horizontally subsampled format.</summary>
		BGRG422 = 241,

		/// <summary>A 16-bit unsigned normalized depth value.</summary>
		Depth16Unorm = 250,

		/// <summary>A 32-bit floating-point depth value.</summary>
		Depth32Float = 252,
		/// <summary>Indicates a single-channel 8-bit stencil format.</summary>
		Stencil8 = 253,

		/// <summary>A 24-bit unsigned normalized depth value and an 8-bit unsigned stencil value.</summary>
		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		Depth24Unorm_Stencil8 = 255,

		/// <summary>A 32-bit floating-point depth value and an 8-bit unsigned stencil value.</summary>
		[MacCatalyst (13, 1)]
		Depth32Float_Stencil8 = 260,

		/// <summary>Views the stencil component of <see cref="Depth32Float_Stencil8" /> without exposing the depth component.</summary>
		[MacCatalyst (13, 1)]
		X32_Stencil8 = 261,

		/// <summary>Views the stencil component of <see cref="Depth24Unorm_Stencil8" /> without exposing the depth component.</summary>
		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		X24_Stencil8 = 262,

		/// <summary>Extended-range, linear BGRA with 10 bits of precision per component.</summary>
		[MacCatalyst (13, 1)]
		BGRA10_XR = 552,
		/// <summary>Extended-range BGRA with 10 bits of precision per component and the sRGB transfer function for color.</summary>
		[MacCatalyst (13, 1)]
		BGRA10_XR_sRGB = 553,
		/// <summary>Extended-range, linear BGR with 10 bits per color component and no alpha channel.</summary>
		[MacCatalyst (13, 1)]
		BGR10_XR = 554,
		/// <summary>Extended-range BGR with 10 bits per color component, the sRGB transfer function, and no alpha channel.</summary>
		[MacCatalyst (13, 1)]
		BGR10_XR_sRGB = 555,
		/// <summary>Defers the attachment's pixel format to render pipeline specialization.</summary>
		[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
		Unspecialized = 263,
	}

	/// <summary>The type of a Metal function.</summary>
	[Native]
	public enum MTLFunctionType : ulong {
		/// <summary>A vertex shader that prepares per-vertex output for rasterization.</summary>
		Vertex = 1,
		/// <summary>A fragment shader that produces per-fragment output during rendering.</summary>
		Fragment = 2,
		/// <summary>A compute kernel that runs across a grid of threads.</summary>
		Kernel = 3,
		/// <summary>A function that shaders can call through a visible function table.</summary>
		[iOS (14, 0)]
		[TV (14, 0)]
		[MacCatalyst (14, 0)]
		Visible = 5,
		/// <summary>A ray-tracing function that tests or filters intersections during traversal.</summary>
		[iOS (14, 0)]
		[TV (16, 0)]
		[MacCatalyst (14, 0)]
		Intersection = 6,
		/// <summary>A mesh shader that generates geometry for rasterization.</summary>
		[iOS (16, 0), TV (16, 0), MacCatalyst (16, 0)]
		Mesh = 7,
		/// <summary>An object shader that launches mesh shader threadgroups and can pass data to them.</summary>
		[iOS (16, 0), TV (16, 0), MacCatalyst (16, 0)]
		Object = 8,
	}

	/// <summary>Enumerates errors possible in the creation of an MTLLibrary or MTLFunction object.</summary>
	[Native]
	[ErrorDomain ("MTLLibraryErrorDomain")]
	public enum MTLLibraryError : ulong {
		/// <summary>The device does not support the requested library operation.</summary>
		Unsupported = 1,
		/// <summary>An internal Metal error occurred while handling the library.</summary>
		Internal,
		/// <summary>The shader source could not be compiled.</summary>
		CompileFailure,
		/// <summary>The shader compiler reported a warning.</summary>
		CompileWarning,
		/// <summary>The library does not contain the requested function.</summary>
		FunctionNotFound,
		/// <summary>Metal could not find the library file.</summary>
		FileNotFound,
	}

	/// <summary>Specifies the comparison used by a depth test, stencil test, or sampler.</summary>
	[Native]
	public enum MTLCompareFunction : ulong {
		/// <summary>The comparison always fails.</summary>
		Never = 0,
		/// <summary>The comparison passes if the first value is less than the second.</summary>
		Less = 1,
		/// <summary>The comparison passes if the two values are equal.</summary>
		Equal = 2,
		/// <summary>The comparison passes if the first value is less than or equal to the second.</summary>
		LessEqual = 3,
		/// <summary>The comparison passes if the first value is greater than the second.</summary>
		Greater = 4,
		/// <summary>The comparison passes if the two values differ.</summary>
		NotEqual = 5,
		/// <summary>The comparison passes if the first value is greater than or equal to the second.</summary>
		GreaterEqual = 6,
		/// <summary>The comparison always passes.</summary>
		Always = 7,
	}


	/// <summary>What to do if a stencil value passes or fails a comparison test.</summary>
	[Native]
	public enum MTLStencilOperation : ulong {
		/// <summary>Leaves the stencil value unchanged.</summary>
		Keep = 0,
		/// <summary>Sets the stencil value to zero.</summary>
		Zero = 1,
		/// <summary>Sets the stencil value to the stencil reference value.</summary>
		Replace = 2,
		/// <summary>Adds one to the stencil value, stopping at the maximum representable value.</summary>
		IncrementClamp = 3,
		/// <summary>Subtracts one from the stencil value, stopping at zero.</summary>
		DecrementClamp = 4,
		/// <summary>Inverts every bit of the stencil value.</summary>
		Invert = 5,
		/// <summary>Adds one to the stencil value, wrapping from the maximum value to zero.</summary>
		IncrementWrap = 6,
		/// <summary>Subtracts one from the stencil value, wrapping from zero to the maximum value.</summary>
		DecrementWrap = 7,
	}

	/// <summary>Enumerates the primitive geometry used for drawing commands.</summary>
	[Native]
	public enum MTLPrimitiveType : ulong {
		/// <summary>Treats each vertex as a separate point.</summary>
		Point = 0,
		/// <summary>Treats each pair of vertices as a separate line segment.</summary>
		Line = 1,
		/// <summary>Connects each vertex after the first to the previous vertex.</summary>
		LineStrip = 2,
		/// <summary>Treats each group of three vertices as a separate triangle.</summary>
		Triangle = 3,
		/// <summary>Forms a triangle from each vertex after the first two and its two predecessors.</summary>
		TriangleStrip = 4,
	}

	/// <summary>The index type for an index buffer.</summary>
	[Native]
	public enum MTLIndexType : ulong {
		/// <summary>Each index is an unsigned 16-bit integer.</summary>
		UInt16,
		/// <summary>Each index is an unsigned 32-bit integer.</summary>
		UInt32,
	}

	/// <summary>Enumerates values that control how and whether to monitor samples that pass depth and stencil tests.</summary>
	[Native]
	public enum MTLVisibilityResultMode : ulong {
		/// <summary>Indicates that monitoring is turned off.</summary>
		Disabled = 0,
		/// <summary>Indicates that only whether the samples pass the depth and stencil tests should be tracked.</summary>
		Boolean = 1,
		/// <summary>Indicates that the samples that pass should be monitored.</summary>
		Counting = 2,
	}

	/// <summary>Enumerates modes for culling and which types of primitives are culled.</summary>
	[Native]
	public enum MTLCullMode : ulong {
		/// <summary>Draws both front-facing and back-facing primitives.</summary>
		None = 0,
		/// <summary>Discards front-facing primitives.</summary>
		Front = 1,
		/// <summary>Discards back-facing primitives.</summary>
		Back = 2,
	}

	/// <summary>Vertex winding rule for front-facing primitives.</summary>
	[Native]
	public enum MTLWinding : ulong {
		/// <summary>Treats clockwise vertex order as front-facing.</summary>
		Clockwise = 0,
		/// <summary>Treats counterclockwise vertex order as front-facing.</summary>
		CounterClockwise = 1,
	}

	/// <summary>How to rasterize triangle and triangle-strip primitives.</summary>
	[Native]
	public enum MTLTriangleFillMode : ulong {
		/// <summary>Rasterizes the interior of each triangle.</summary>
		Fill,
		/// <summary>Rasterizes only the edges of each triangle.</summary>
		Lines,
	}

	/// <summary>The purgeable state of the resource.</summary>
	[Native]
	public enum MTLPurgeableState : ulong {
		/// <summary>Queries the resource's current purgeable state without changing it.</summary>
		KeepCurrent = 1,
		/// <summary>Prevents Metal from discarding the resource contents.</summary>
		NonVolatile = 2,
		/// <summary>Allows Metal to discard the resource contents to free memory.</summary>
		Volatile = 3,
		/// <summary>Marks the resource contents as discarded.</summary>
		Empty = 4,
	}

	/// <summary>Enumerates what cache mode is used for CPU mapping of a resource.</summary>
	[Native]
	public enum MTLCpuCacheMode : ulong {
		/// <summary>Uses the default CPU caching behavior for resources that the CPU reads or writes.</summary>
		DefaultCache,
		/// <summary>Uses a write-combined CPU cache. Prefer this mode for resources the CPU writes but does not read.</summary>
		WriteCombined,
	}

	/// <summary>Enumerates the ways in which a <see cref="Metal.IMTLTexture" /> may be used.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	[Flags]
	public enum MTLTextureUsage : ulong {
		/// <summary>A value that indicates that it is not known what the texture usage option is.</summary>
		Unknown = 0x0000,
		/// <summary>A value that indicates that the texture will be read by shaders at any stage in rendering.</summary>
		ShaderRead = 0x0001,
		/// <summary>Indicates that shaders can write to the texture.</summary>
		ShaderWrite = 0x0002,
		/// <summary>A value that indicates that the texture will be used as a color, depth, or stencil render target in a rendering pass.</summary>
		RenderTarget = 0x0004,
		/// <summary>Allows creating texture views that reinterpret the pixel data in a different format.</summary>
		PixelFormatView = 0x0010,

		/// <summary>Indicates that shaders can perform atomic operations on the texture.</summary>
		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		ShaderAtomic = 0x20,
	}

	/// <summary>Holds options used by buffer and texture objects.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	[Flags]
	public enum MTLResourceOptions : ulong {
		/// <summary>Indicates the default CPU cache mode.</summary>
		CpuCacheModeDefault = MTLCpuCacheMode.DefaultCache << 0,
		/// <summary>Indicates a write-combined CPU cache mode, which is best for resources that the CPU will write but never read.</summary>
		CpuCacheModeWriteCombined = MTLCpuCacheMode.WriteCombined << 0,

		/// <summary>Indicates that the resource is stored in a location where both the GPU and CPU can access it.</summary>
		[MacCatalyst (13, 1)]
		StorageModeShared = MTLStorageMode.Shared << 4,
		/// <summary>Uses managed storage, which requires explicit synchronization of CPU and GPU changes.</summary>
		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		StorageModeManaged = MTLStorageMode.Managed << 4,
		/// <summary>Stores the resource where only the GPU can access it.</summary>
		[MacCatalyst (13, 1)]
		StorageModePrivate = MTLStorageMode.Private << 4,

		/// <summary>Indicates that the resource is a temporary render target and is stored only on the tile.</summary>
		[NoMac]
		[MacCatalyst (13, 1)]
		StorageModeMemoryless = MTLStorageMode.Memoryless << 4,

		/// <summary>Indicates that the developer must track command encoder dependencies with fences.</summary>
		[MacCatalyst (13, 1)]
		HazardTrackingModeUntracked = 1 << 8,

		/// <summary>Lets Metal automatically track command encoder dependencies for the resource where automatic hazard tracking is supported.</summary>
		[MacCatalyst (13, 1)]
		HazardTrackingModeTracked = 1 << 9,
	}

	// MTLVertexDescriptor.h
	/// <summary>The frequency at which the vertex shader function should fetch attribute data.</summary>
	[Native]
	public enum MTLVertexStepFunction : ulong {
		/// <summary>Uses the same attribute data for every vertex and instance.</summary>
		Constant,
		/// <summary>Advances the attribute data for each vertex.</summary>
		PerVertex,
		/// <summary>Advances the attribute data after the configured number of instances.</summary>
		PerInstance,
		/// <summary>Advances the attribute data for each tessellation patch.</summary>
		[MacCatalyst (13, 1)]
		PerPatch = 3,
		/// <summary>Advances the attribute data for each control point of a tessellation patch.</summary>
		[MacCatalyst (13, 1)]
		PerPatchControlPoint = 4,
	}

	/// <summary>Identifies a type used in Metal shader code or shader reflection.</summary>
	[Native]
	public enum MTLDataType : ulong {

		/// <summary>Indicates an unrecognized or invalid type.</summary>
		None = 0,

		/// <summary>Indicates a struct.</summary>
		Struct = 1,
		/// <summary>Indicates an array.</summary>
		Array = 2,

		/// <summary>Indicates a 32-bit floating point value.</summary>
		Float = 3,
		/// <summary>Indicates a vector of two 32-bit floating point values.</summary>
		Float2 = 4,
		/// <summary>Indicates a vector of three 32-bit floating point values.</summary>
		Float3 = 5,
		/// <summary>Indicates a vector of four 32-bit floating point values.</summary>
		Float4 = 6,

		/// <summary>Indicates a 2x2 matrix of 32-bit floating point values.</summary>
		Float2x2 = 7,
		/// <summary>Indicates a 2x3 matrix of 32-bit floating point values.</summary>
		Float2x3 = 8,
		/// <summary>Indicates a 2x4 matrix of 32-bit floating point values.</summary>
		Float2x4 = 9,

		/// <summary>Indicates a 3x2 matrix of 32-bit floating point values.</summary>
		Float3x2 = 10,
		/// <summary>Indicates a 3x3 matrix of 32-bit floating point values.</summary>
		Float3x3 = 11,
		/// <summary>Indicates a 3x4 matrix of 32-bit floating point values.</summary>
		Float3x4 = 12,

		/// <summary>Indicates a 4x2 matrix of 32-bit floating point values.</summary>
		Float4x2 = 13,
		/// <summary>Indicates a 4x3 matrix of 32-bit floating point values.</summary>
		Float4x3 = 14,
		/// <summary>Indicates a 4x4 matrix of 32-bit floating point values.</summary>
		Float4x4 = 15,

		/// <summary>Indicates a 16-bit floating point value.</summary>
		Half = 16,
		/// <summary>Indicates a vector of two 16-bit floating point values.</summary>
		Half2 = 17,
		/// <summary>Indicates a vector of three 16-bit floating point values.</summary>
		Half3 = 18,
		/// <summary>Indicates a vector of four 16-bit floating point values.</summary>
		Half4 = 19,

		/// <summary>Indicates a 2x2 matrix of 16-bit floating point values.</summary>
		Half2x2 = 20,
		/// <summary>Indicates a 2x3 matrix of 16-bit floating point values.</summary>
		Half2x3 = 21,
		/// <summary>Indicates a 2x4 matrix of 16-bit floating point values.</summary>
		Half2x4 = 22,

		/// <summary>Indicates a 3x2 matrix of 16-bit floating point values.</summary>
		Half3x2 = 23,
		/// <summary>Indicates a 3x3 matrix of 16-bit floating point values.</summary>
		Half3x3 = 24,
		/// <summary>Indicates a 3x4 matrix of 16-bit floating point values.</summary>
		Half3x4 = 25,

		/// <summary>Indicates a 4x2 matrix of 16-bit floating point values.</summary>
		Half4x2 = 26,
		/// <summary>Indicates a 4x3 matrix of 16-bit floating point values.</summary>
		Half4x3 = 27,
		/// <summary>Indicates a 4x4 matrix of 16-bit floating point values.</summary>
		Half4x4 = 28,

		/// <summary>Indicates a signed 32-bit integer.</summary>
		Int = 29,
		/// <summary>Indicates a vector of two 32-bit signed integers.</summary>
		Int2 = 30,
		/// <summary>Indicates a vector of three signed 32-bit integers.</summary>
		Int3 = 31,
		/// <summary>Indicates a vector of four signed 32-bit integers.</summary>
		Int4 = 32,

		/// <summary>Indicates an unsigned 32-bit integer.</summary>
		UInt = 33,
		/// <summary>Indicates a value that contains two unsigned 32-bit integer components.</summary>
		UInt2 = 34,
		/// <summary>Indicates a value that contains three unsigned 32-bit integer components.</summary>
		UInt3 = 35,
		/// <summary>Indicates a value that contains four unsigned 32-bit integer components.</summary>
		UInt4 = 36,

		/// <summary>Indicates a signed 16-bit integer.</summary>
		Short = 37,
		/// <summary>Indicates a value that contains two signed 16-bit integer components.</summary>
		Short2 = 38,
		/// <summary>Indicates a value that contains three signed 16-bit integer components.</summary>
		Short3 = 39,
		/// <summary>Indicates a value that contains four signed 16-bit integer components.</summary>
		Short4 = 40,

		/// <summary>Indicates an unsigned 16-bit integer.</summary>
		UShort = 41,
		/// <summary>Indicates a value that contains two unsigned 16-bit integer components.</summary>
		UShort2 = 42,
		/// <summary>Indicates a value that contains three unsigned 16-bit integer components.</summary>
		UShort3 = 43,
		/// <summary>Indicates a value that contains four unsigned 16-bit integer components.</summary>
		UShort4 = 44,

		/// <summary>Indicates a signed 8-bit character.</summary>
		Char = 45,
		/// <summary>Indicates a vector of two signed 8-bit characters.</summary>
		Char2 = 46,
		/// <summary>Indicates a vector of three signed 8-bit characters.</summary>
		Char3 = 47,
		/// <summary>Indicates a vector of four signed 8-bit characters.</summary>
		Char4 = 48,

		/// <summary>Indicates an unsigned 8-bit character.</summary>
		UChar = 49,
		/// <summary>Indicates a value that contains two unsigned 8-bit integer components.</summary>
		UChar2 = 50,
		/// <summary>Indicates a value that contains three unsigned 8-bit integer components.</summary>
		UChar3 = 51,
		/// <summary>Indicates a value that contains four unsigned 8-bit integer components.</summary>
		UChar4 = 52,

		/// <summary>Indicates a Boolean value.</summary>
		Bool = 53,
		/// <summary>Indicates vector of two Boolean values.</summary>
		Bool2 = 54,
		/// <summary>Indicates vector of three Boolean values.</summary>
		Bool3 = 55,
		/// <summary>Indicates vector of four Boolean values</summary>
		Bool4 = 56,
		/// <summary>Indicates a texture.</summary>
		[MacCatalyst (13, 1)]

		Texture = 58,
		/// <summary>Indicates a sampler.</summary>
		[MacCatalyst (13, 1)]
		Sampler = 59,
		/// <summary>Indicates a pointer.</summary>
		[MacCatalyst (13, 1)]
		Pointer = 60,
		/// <summary>Indicates an unsigned 8-bit normalized integer.</summary>
		[MacCatalyst (13, 1)]

		[NoMac, TV (14, 5)] R8Unorm = 62,
		/// <summary>Indicates a signed 8-bit normalized integer.</summary>
		[MacCatalyst (13, 1)]
		[NoMac, TV (14, 5)] R8Snorm = 63,
		/// <summary>Indicates an unsigned 16-bit normalized integer.</summary>
		[MacCatalyst (13, 1)]
		[NoMac, TV (14, 5)] R16Unorm = 64,
		/// <summary>Indicates a signed 16-bit normalized integer.</summary>
		[MacCatalyst (13, 1)]
		[NoMac, TV (14, 5)] R16Snorm = 65,
		/// <summary>Indicates a value that contains two unsigned 8-bit normalized integer components.</summary>
		[MacCatalyst (13, 1)]
		[NoMac, TV (14, 5)] Rg8Unorm = 66,
		/// <summary>Indicates a value that contains two signed 8-bit normalized integer components.</summary>
		[MacCatalyst (13, 1)]
		[NoMac, TV (14, 5)] Rg8Snorm = 67,
		/// <summary>Indicates a value that contains two unsigned 16-bit normalized integer components.</summary>
		[MacCatalyst (13, 1)]
		[NoMac, TV (14, 5)] Rg16Unorm = 68,
		/// <summary>Indicates a value that contains two signed 16-bit normalized integer components.</summary>
		[MacCatalyst (13, 1)]
		[NoMac, TV (14, 5)] Rg16Snorm = 69,
		/// <summary>Indicates a value that contains four unsigned 8-bit normalized integer components.</summary>
		[MacCatalyst (13, 1)]
		[NoMac, TV (14, 5)] Rgba8Unorm = 70,
		/// <summary>Indicates normalized unsigned 8-bit RGBA values, convertible to sRGB.</summary>
		[MacCatalyst (13, 1)]
		[NoMac, TV (14, 5)] Rgba8Unorm_sRgb = 71,
		/// <summary>Indicates a value that contains four signed 8-bit normalized integer components.</summary>
		[MacCatalyst (13, 1)]
		[NoMac, TV (14, 5)] Rgba8Snorm = 72,
		/// <summary>Indicates a value that contains four unsigned 16-bit normalized integer components.</summary>
		[MacCatalyst (13, 1)]
		[NoMac, TV (14, 5)] Rgba16Unorm = 73,
		/// <summary>Indicates a value that contains four signed 16-bit normalized integer components.</summary>
		[MacCatalyst (13, 1)]
		[NoMac, TV (14, 5)] Rgba16Snorm = 74,
		/// <summary>Indicates a packed RGBA normalized integer value with 10 bits each for RGB and 2 bits for A.</summary>
		[MacCatalyst (13, 1)]
		[NoMac, TV (14, 5)] Rgb10A2Unorm = 75,
		/// <summary>Indicates a 32-bit packed floating point RGB value with 11 bits for R and G and 10 bits for B.</summary>
		[MacCatalyst (13, 1)]
		[NoMac, TV (14, 5)] Rg11B10Float = 76,
		/// <summary>Indicates a packed RGBE normalized floating point value with 9 bits each for R, G, and B, with a 5-bit exponent.</summary>
		[MacCatalyst (13, 1)]
		[NoMac, TV (14, 5)] Rgb9E5Float = 77,
		/// <summary>Indicates a render pipeline state.</summary>
		[MacCatalyst (13, 1)]

		RenderPipeline = 78,
		/// <summary>Indicates a compute pipeline state.</summary>
		[MacCatalyst (13, 1)]
		ComputePipeline = 79,
		/// <summary>Indicates an indirect command buffer.</summary>
		[MacCatalyst (13, 1)]
		IndirectCommandBuffer = 80,

		/// <summary>Indicates a signed 64-bit integer.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)] Long = 81,
		/// <summary>Indicates a vector of two signed 64-bit integers.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)] Long2 = 82,
		/// <summary>Indicates a vector of three signed 64-bit integers.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)] Long3 = 83,
		/// <summary>Indicates a vector of four signed 64-bit integers.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)] Long4 = 84,
		/// <summary>Indicates an unsigned 64-bit integer.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)] ULong = 85,
		/// <summary>Indicates a vector of two unsigned 64-bit integers.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)] ULong2 = 86,
		/// <summary>Indicates a vector of three unsigned 64-bit integers.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)] ULong3 = 87,
		/// <summary>Indicates a vector of four unsigned 64-bit integers.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)] ULong4 = 88,
		/// <summary>Indicates a table of shader-callable functions.</summary>
		[MacCatalyst (14, 0)]

		[iOS (14, 0), TV (16, 0)]
		VisibleFunctionTable = 115,
		/// <summary>Indicates a table of ray-tracing intersection functions.</summary>
		[MacCatalyst (14, 0)]
		[iOS (14, 0), TV (16, 0)]
		IntersectionFunctionTable = 116,
		/// <summary>Indicates a ray-tracing acceleration structure built from geometry.</summary>
		[MacCatalyst (14, 0)]
		[iOS (14, 0), TV (16, 0)]
		PrimitiveAccelerationStructure = 117,
		/// <summary>Indicates a ray-tracing acceleration structure built from instances.</summary>
		[MacCatalyst (14, 0)]
		[iOS (14, 0), TV (16, 0)]
		InstanceAccelerationStructure = 118,

		/// <summary>Indicates a bfloat16 value.</summary>
		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		BFloat = 121,
		/// <summary>Indicates a vector of two bfloat16 values.</summary>
		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		BFloat2 = 122,
		/// <summary>Indicates a vector of three bfloat16 values.</summary>
		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		BFloat3 = 123,
		/// <summary>Indicates a vector of four bfloat16 values.</summary>
		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		BFloat4 = 124,
		/// <summary>Indicates a depth and stencil state object.</summary>
		[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
		DepthStencilState = 139,
		/// <summary>Indicates a tensor resource.</summary>
		[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
		Tensor = 140,
	}

	/// <summary>The resource type of an argument of a function.</summary>
	[Native]
	public enum MTLArgumentType : ulong {
		/// <summary>The argument binds a buffer.</summary>
		Buffer = 0,
		/// <summary>The argument allocates memory shared by threads in a threadgroup.</summary>
		ThreadgroupMemory = 1,
		/// <summary>The argument binds a texture.</summary>
		Texture = 2,
		/// <summary>The argument binds a sampler state.</summary>
		Sampler = 3,
		/// <summary>The argument uses imageblock data associated with the render pass attachments.</summary>
		[MacCatalyst (13, 1)]

		[NoMac, TV (14, 5)] ImageblockData = 16,
		/// <summary>The argument uses an explicitly declared imageblock shared by threads in a tile.</summary>
		[MacCatalyst (13, 1)]
		[NoMac, TV (14, 5)] Imageblock = 17,

		/// <summary>The argument binds a table of shader-callable functions.</summary>
		[iOS (14, 0)]
		[TV (16, 0)]
		[MacCatalyst (14, 0)]
		VisibleFunctionTable = 24,
		/// <summary>The argument binds a ray-tracing acceleration structure built from geometry.</summary>
		[iOS (14, 0)]
		[TV (16, 0)]
		[MacCatalyst (14, 0)]
		PrimitiveAccelerationStructure = 25,
		/// <summary>The argument binds a ray-tracing acceleration structure built from instances.</summary>
		[iOS (14, 0)]
		[TV (16, 0)]
		[MacCatalyst (14, 0)]
		InstanceAccelerationStructure = 26,
		/// <summary>The argument binds a table of ray-tracing intersection functions.</summary>
		[iOS (14, 0)]
		[TV (16, 0)]
		[MacCatalyst (14, 0)]
		IntersectionFunctionTable = 27,
	}

#if !XAMCORE_5_0
	/// <summary>Function access restrictions of argument data in the shader code.</summary>
	[Deprecated (PlatformName.MacOSX, 14, 0)]
	[Deprecated (PlatformName.iOS, 17, 0)]
	[Deprecated (PlatformName.TvOS, 17, 0)]
	[Deprecated (PlatformName.MacCatalyst, 17, 0)]
	[Native]
	public enum MTLArgumentAccess : ulong {
		/// <summary>The shader can read from the argument but cannot write to it.</summary>
		ReadOnly,
		/// <summary>The shader can read from and write to the argument.</summary>
		ReadWrite,
		/// <summary>The shader can write to the argument but cannot read from it.</summary>
		WriteOnly,
	}
#endif

	/// <summary>Controls pipeline reflection and whether pipeline creation can proceed on a binary archive miss.</summary>
	[Native]
	[Flags]
	public enum MTLPipelineOption : ulong {
		/// <summary>Uses the default pipeline creation behavior without requesting reflection.</summary>
		None,
#if !XAMCORE_5_0
		/// <summary>Requests reflection for shader arguments. Use <see cref="BindingInfo" /> instead.</summary>
		[Deprecated (PlatformName.iOS, 18, 0, message: "Use 'BindingInfo' instead.")]
		[Deprecated (PlatformName.TvOS, 18, 0, message: "Use 'BindingInfo' instead.")]
		[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "Use 'BindingInfo' instead.")]
		[Deprecated (PlatformName.MacOSX, 15, 0, message: "Use 'BindingInfo' instead.")]
		ArgumentInfo = 1 << 0,
#endif
		/// <summary>Requests reflection for shader resource bindings.</summary>
		BindingInfo = 1 << 0,
		/// <summary>Includes the layout and types of buffer data in pipeline reflection.</summary>
		BufferTypeInfo,
		/// <summary>Fails pipeline creation if Metal cannot find a required function in the binary archives instead of compiling it.</summary>
		[iOS (14, 0)]
		[TV (14, 0)]
		[MacCatalyst (14, 0)]
		FailOnBinaryArchiveMiss = 4,
	}

	/// <summary>Enumerates the hardware feature sets that are available on a device.</summary>
	[Native]
	public enum MTLFeatureSet : ulong {
		/// <summary>The iOS GPU Family 1 v1 feature set.</summary>
#if XAMCORE_5_0
		[NoMacCatalyst]
#elif __MACCATALYST__
		[Obsolete ("Not available on the current platform.")]
#endif
		[NoTV, NoMac]
		iOS_GPUFamily1_v1 = 0,
		/// <summary>The iOS GPU Family 1 v2 feature set.</summary>
#if XAMCORE_5_0
		[NoMacCatalyst]
#elif __MACCATALYST__
		[Obsolete ("Not available on the current platform.")]
#endif
		[NoTV, NoMac]
		iOS_GPUFamily1_v2 = 2,
		/// <summary>The iOS GPU Family 2 v1 feature set.</summary>
#if XAMCORE_5_0
		[NoMacCatalyst]
#elif __MACCATALYST__
		[Obsolete ("Not available on the current platform.")]
#endif
		[NoTV, NoMac]
		iOS_GPUFamily2_v1 = 1,
		/// <summary>The iOS GPU Family 2 v2 feature set.</summary>
#if XAMCORE_5_0
		[NoMacCatalyst]
#elif __MACCATALYST__
		[Obsolete ("Not available on the current platform.")]
#endif
		[NoTV, NoMac]
		iOS_GPUFamily2_v2 = 3,
		/// <summary>The iOS GPU Family 3 v1 feature set.</summary>
#if XAMCORE_5_0
		[NoMacCatalyst]
#elif __MACCATALYST__
		[Obsolete ("Not available on the current platform.")]
#endif
		[NoTV, NoMac]
		iOS_GPUFamily3_v1 = 4,
		/// <summary>The iOS GPU Family 1 v3 feature set.</summary>
		[NoTV, NoMac, NoMacCatalyst]
		iOS_GPUFamily1_v3 = 5,
		/// <summary>The iOS GPU Family 2 v3 feature set.</summary>
		[NoTV, NoMac, NoMacCatalyst]
		iOS_GPUFamily2_v3 = 6,
		/// <summary>The iOS GPU Family 3 v2 feature set.</summary>
		[NoTV, NoMac, NoMacCatalyst]
		iOS_GPUFamily3_v2 = 7,
		/// <summary>The iOS GPU Family 1 v4 feature set.</summary>
		[NoTV, NoMac, NoMacCatalyst]
		iOS_GPUFamily1_v4 = 8,
		/// <summary>The iOS GPU Family 2 v4 feature set.</summary>
		[NoTV, NoMac, NoMacCatalyst]
		iOS_GPUFamily2_v4 = 9,
		/// <summary>The iOS GPU Family 3 v3 feature set.</summary>
		[NoTV, NoMac, NoMacCatalyst]
		iOS_GPUFamily3_v3 = 10,
		/// <summary>The iOS GPU Family 4 v1 feature set.</summary>
		[NoTV, NoMac, NoMacCatalyst]
		iOS_GPUFamily4_v1 = 11,

		/// <summary>The iOS GPU Family 1 v5 feature set.</summary>
		[NoTV, NoMac, NoMacCatalyst]
		iOS_GPUFamily1_v5 = 12,
		/// <summary>The iOS GPU Family 2 v5 feature set.</summary>
		[NoTV, NoMac, NoMacCatalyst]
		iOS_GPUFamily2_v5 = 13,
		/// <summary>The iOS GPU Family 3 v4 feature set.</summary>
		[NoTV, NoMac, NoMacCatalyst]
		iOS_GPUFamily3_v4 = 14,
		/// <summary>The iOS GPU Family 4 v2 feature set.</summary>
		[NoTV, NoMac, NoMacCatalyst]
		iOS_GPUFamily4_v2 = 15,
		/// <summary>The iOS GPU Family 5 v1 feature set.</summary>
		[NoTV, NoMac, NoMacCatalyst]
		iOS_GPUFamily5_v1 = 16,

		/// <summary>The macOS GPU Family 1 v1 feature set.</summary>
		[NoiOS, NoTV, NoMacCatalyst]
		macOS_GPUFamily1_v1 = 10000,

		/// <summary>The macOS GPU Family 1 v2 feature set.</summary>
		[NoiOS, NoTV]
		[NoMacCatalyst]
		macOS_GPUFamily1_v2 = 10001,

		/// <summary>The macOS read-write texture, tier 2 feature set.</summary>
		[NoiOS, NoTV]
		[NoMacCatalyst]
		macOS_ReadWriteTextureTier2 = 10002,

		/// <summary>The macOS GPU Family 1 v3 feature set.</summary>
		[NoiOS, NoTV]
		[NoMacCatalyst]
		macOS_GPUFamily1_v3 = 10003,

		/// <summary>The macOS GPU Family 1 v4 feature set.</summary>
		[NoiOS, NoTV]
		[NoMacCatalyst]
		macOS_GPUFamily1_v4 = 10004,

		/// <summary>The macOS GPU Family 2 v1 feature set.</summary>
		[NoiOS, NoTV]
		[NoMacCatalyst]
		macOS_GPUFamily2_v1 = 10005,

		/// <summary>The tvOS GPU Family 1 v1 feature set.</summary>
#if XAMCORE_5_0
		[NoMacCatalyst]
#elif __MACCATALYST__
		[Obsolete ("Not available on the current platform.")]
#endif
		[NoiOS, NoMac]
		tvOS_GPUFamily1_v1 = 30000,

		/// <summary>The tvOS GPU Family 1 v2 feature set.</summary>
		[NoiOS, NoMac]
		[NoMacCatalyst]
		tvOS_GPUFamily1_v2 = 30001,

		/// <summary>The tvOS GPU Family 1 v3 feature set.</summary>
		[NoiOS, NoMac]
		[NoMacCatalyst]
		tvOS_GPUFamily1_v3 = 30002,

		/// <summary>The tvOS GPU Family 2 v1 feature set.</summary>
		[NoiOS, NoMac]
		[NoMacCatalyst]
		tvOS_GPUFamily2_v1 = 30003,

		/// <summary>The tvOS GPU Family 1 v4 feature set.</summary>
		[NoiOS, NoMac]
		[NoMacCatalyst]
		tvOS_GPUFamily1_v4 = 30004,
		/// <summary>The tvOS GPU Family 2 v2 feature set.</summary>
		[NoiOS, NoMac]
		[NoMacCatalyst]
		tvOS_GPUFamily2_v2 = 30005,
	}

	/// <summary>Enumerates Metal shader programming language versions.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLLanguageVersion : ulong {
		/// <summary>Indicates version 1.0.</summary>
		[NoMac]
		[NoMacCatalyst]
		v1_0 = (1 << 16),
		/// <summary>Indicates version 1.1.</summary>
		v1_1 = (1 << 16) + 1,
		/// <summary>Indicates version 1.2.</summary>
		[MacCatalyst (13, 1)]
		v1_2 = (1 << 16) + 2,
		/// <summary>Indicates version 2.0.</summary>
		[MacCatalyst (13, 1)]
		v2_0 = (2 << 16),
		/// <summary>Indicates Metal Shading Language version 2.1.</summary>
		[MacCatalyst (13, 1)]
		v2_1 = (2 << 16) + 1,
		/// <summary>Indicates Metal Shading Language version 2.2.</summary>
		[MacCatalyst (13, 1)]
		v2_2 = (2 << 16) + 2,
		/// <summary>Indicates Metal Shading Language version 2.3.</summary>
		[iOS (14, 0), TV (14, 0)]
		[MacCatalyst (14, 0)]
		v2_3 = (2 << 16) + 3,
		/// <summary>Indicates Metal Shading Language version 2.4.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
		v2_4 = (2uL << 16) + 4,
		/// <summary>Indicates Metal Shading Language version 3.0.</summary>
		[iOS (16, 0), TV (16, 0), MacCatalyst (16, 0)]
		v3_0 = (3uL << 16) + 0,
		/// <summary>Indicates Metal Shading Language version 3.1.</summary>
		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		v3_1 = (3uL << 16) + 1,
		/// <summary>Indicates Metal Shading Language version 3.2.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		v3_2 = (3ul << 16) + 2,
		/// <summary>Indicates Metal Shading Language version 4.0.</summary>
		[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
		v4_0 = (4uL << 16) + 0,
		/// <summary>Indicates Metal Shading Language version 4.1.</summary>
		[Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0), TV (27, 0)]
		v4_1 = (4uL << 16) + 1,
	}

	/// <summary>Enumerates values that indicate whether to clip or clamp depth values.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLDepthClipMode : ulong {
		/// <summary>Clips primitives against the near and far depth planes.</summary>
		Clip = 0,
		/// <summary>Clamps fragment depth values instead of clipping primitives against the near and far depth planes.</summary>
		Clamp = 1,
	}

	/// <summary>Enumerates blitting options.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	[Flags]
	public enum MTLBlitOption : ulong {
		/// <summary>Indicates that no blit option was specified.</summary>
		None = 0,
		/// <summary>Indicates that the depth attachment part of a depth/stencil resource will be blitted.</summary>
		DepthFromDepthStencil = 1 << 0,
		/// <summary>Indicates that the stencil attachment part of a depth/stencil resource will be blitted.</summary>
		StencilFromDepthStencil = 1 << 1,
		/// <summary>Indicates that compressed row-major, linearly arranged PVRTC texture data will be blitted.</summary>
		[NoMac]
		[MacCatalyst (13, 1)]
		RowLinearPvrtc = 1 << 2,
	}

	/// <summary>Specifies where resource data is stored and how the CPU and GPU can access it.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLStorageMode : ulong {
		/// <summary>Indicates that both the CPU and GPU can access the location of the resource.</summary>
		Shared = 0,
		/// <summary>Requires explicit synchronization between the CPU and GPU versions of the resource.</summary>
		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		Managed = 1,
		/// <summary>Indicates that only the GPU can access the location of the resource.</summary>
		Private = 2,
		/// <summary>Indicates the memory mode for an unbacked temporary render target.</summary>
		[NoMac]
		[MacCatalyst (13, 1)]
		Memoryless = 3,
	}

	/// <summary>Enumerates MSAA dept resolve filter operations.</summary>
	[Native]
	public enum MTLMultisampleDepthResolveFilter : ulong {
		/// <summary>Indicates that no filter is applied. Default.</summary>
		Sample0,
		/// <summary>Indicates that a minimum filter is applied, selecting the minimum depth sample for each pixel.</summary>
		Min,
		/// <summary>Indicates that a maximum filter is applied, selecting the largest depth sample for each pixel.</summary>
		Max,
	}

	/// <summary>Specifies the color returned for out-of-range coordinates in clamp-to-border-color address mode.</summary>
	[TV (16, 0)]
	[iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum MTLSamplerBorderColor : ulong {
		/// <summary>Returns black with an alpha of zero.</summary>
		TransparentBlack = 0,
		/// <summary>Returns black with an alpha of one.</summary>
		OpaqueBlack = 1,
		/// <summary>Returns white with an alpha of one.</summary>
		OpaqueWhite = 2,
	}

	/// <summary>Specifies the primitive topology class for a render pipeline.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLPrimitiveTopologyClass : ulong {
		/// <summary>Does not specify a topology class.</summary>
		Unspecified = 0,
		/// <summary>Specifies point primitives.</summary>
		Point = 1,
		/// <summary>Specifies line primitives, including line strips.</summary>
		Line = 2,
		/// <summary>Specifies triangle primitives, including triangle strips.</summary>
		Triangle = 3,
	}

	/// <summary>Controls how the tessellator rounds tessellation factors when dividing a patch.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLTessellationPartitionMode : ulong {
		/// <summary>Rounds the factor up to a power of two.</summary>
		Pow2 = 0,
		/// <summary>Rounds the factor up to an integer.</summary>
		Integer = 1,
		/// <summary>Uses an odd number of segments and adjusts the outer segment lengths to account for the fractional factor.</summary>
		FractionalOdd = 2,
		/// <summary>Uses an even number of segments and adjusts the outer segment lengths to account for the fractional factor.</summary>
		FractionalEven = 3,
	}

	/// <summary>Specifies the numeric representation of values in a tessellation factor buffer.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLTessellationFactorFormat : ulong {
		/// <summary>Stores each factor as a 16-bit half-precision floating-point value.</summary>
		Half = 0,
	}

	/// <summary>Specifies how the tessellator indexes control points.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLTessellationControlPointIndexType : ulong {
		/// <summary>Uses control points in order without an index buffer.</summary>
		None = 0,
		/// <summary>Uses unsigned 16-bit control point indices.</summary>
		UInt16 = 1,
		/// <summary>Uses unsigned 32-bit control point indices.</summary>
		UInt32 = 2,
	}

	/// <summary>Specifies how tessellation factors are shared across patches and instances.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLTessellationFactorStepFunction : ulong {
		/// <summary>Uses one set of tessellation factors for all patches and instances.</summary>
		Constant = 0,
		/// <summary>Uses a separate set of factors for each patch, shared across instances.</summary>
		PerPatch = 1,
		/// <summary>Uses a separate set of factors for each instance, shared across patches within that instance.</summary>
		PerInstance = 2,
		/// <summary>Uses a separate set of factors for each patch in each instance.</summary>
		PerPatchAndPerInstance = 3,
	}

	/// <summary>Identifies the type of input patch used by a post-tessellation vertex function.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLPatchType : ulong {
		/// <summary>The function does not take tessellation patches.</summary>
		None = 0,
		/// <summary>The function takes triangular patches.</summary>
		Triangle = 1,
		/// <summary>The function takes quadrilateral patches.</summary>
		Quad = 2,
	}

	/// <summary>Enumerates formats for function attributes.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLAttributeFormat : ulong {
		/// <summary>Indicates an invalid format.</summary>
		Invalid = 0,
		/// <summary>Indicates two unsigned 8-bit characters.</summary>
		UChar2 = 1,
		/// <summary>Indicates three unsigned 8-bit characters.</summary>
		UChar3 = 2,
		/// <summary>Indicates four unsigned 8-bit characters..</summary>
		UChar4 = 3,
		/// <summary>Indicates two signed 8-bit characters.</summary>
		Char2 = 4,
		/// <summary>Indicates three signed 8-bit characters.</summary>
		Char3 = 5,
		/// <summary>Indicates four signed 8-bit characters.</summary>
		Char4 = 6,
		/// <summary>Indicates two normalized unsigned 8-bit characters.</summary>
		UChar2Normalized = 7,
		/// <summary>Indicates three normalized unsigned 8-bit characters.</summary>
		UChar3Normalized = 8,
		/// <summary>Indicates four normalized unsigned 8-bit characters.</summary>
		UChar4Normalized = 9,
		/// <summary>Indicates two normalized signed 8-bit characters.</summary>
		Char2Normalized = 10,
		/// <summary>Indicates three normalized signed 8-bit characters.</summary>
		Char3Normalized = 11,
		/// <summary>Indicates four normalized signed 8-bit characters.</summary>
		Char4Normalized = 12,
		/// <summary>Indicates two unsigned 16-bit two's complement values.</summary>
		UShort2 = 13,
		/// <summary>Indicates three unsigned 16-bit two's complement values.</summary>
		UShort3 = 14,
		/// <summary>Indicates four unsigned 16-bit two's complement values.</summary>
		UShort4 = 15,
		/// <summary>Indicates two signed 16-bit two's complement value.</summary>
		Short2 = 16,
		/// <summary>Indicates three signed 16-bit two's complement values.</summary>
		Short3 = 17,
		/// <summary>Indicates four signed 16-bit two's complement values.</summary>
		Short4 = 18,
		/// <summary>Indicates two normalized unsigned 16-bit two's complement values.</summary>
		UShort2Normalized = 19,
		/// <summary>Indicates three normalized unsigned 16-bit two's complement values.</summary>
		UShort3Normalized = 20,
		/// <summary>Indicates four normalized unsigned 16-bit two's complement values.</summary>
		UShort4Normalized = 21,
		/// <summary>Indicates two normalized signed 16-bit two's complement values.</summary>
		Short2Normalized = 22,
		/// <summary>Indicates three normalized signed 16-bit two's complement values.</summary>
		Short3Normalized = 23,
		/// <summary>Indicates four normalized signed 16-bit two's complement values.</summary>
		Short4Normalized = 24,
		/// <summary>Indicates two half-precision floating point values.</summary>
		Half2 = 25,
		/// <summary>Indicates three half-precision floating point values.</summary>
		Half3 = 26,
		/// <summary>Indicates four half-precision floating point values.</summary>
		Half4 = 27,
		/// <summary>Indicates one single-precision floating point value.</summary>
		Float = 28,
		/// <summary>Indicates two single-precision floating point values.</summary>
		Float2 = 29,
		/// <summary>Indicates three single-precision floating point values.</summary>
		Float3 = 30,
		/// <summary>Indicates four single-precision floating point values.</summary>
		Float4 = 31,
		/// <summary>Indicates a single signed 32-bit two's complement value.</summary>
		Int = 32,
		/// <summary>Indicates two signed 32-bit two's complement values.</summary>
		Int2 = 33,
		/// <summary>Indicates three signed 32-bit two's complement values.</summary>
		Int3 = 34,
		/// <summary>Indicates four signed 32-bit two's complement values.</summary>
		Int4 = 35,
		/// <summary>Indicates a single unsigned 32-bit two's complement value.</summary>
		UInt = 36,
		/// <summary>Indicates two unsigned 32-bit two's complement values.</summary>
		UInt2 = 37,
		/// <summary>Indicates three unsigned 32-bit two's complement values.</summary>
		UInt3 = 38,
		/// <summary>Indicates four unsigned 32-bit two's complement values.</summary>
		UInt4 = 39,
		/// <summary>Indicates a 10-10-10-2 scheme of packed normalized signed integers.</summary>
		Int1010102Normalized = 40,
		/// <summary>Four packed unsigned normalized integers: three 10-bit components and one 2-bit component.</summary>
		UInt1010102Normalized = 41,
		/// <summary>Four unsigned normalized 8-bit components in BGRA order.</summary>
		[MacCatalyst (13, 1)]
		UChar4Normalized_Bgra = 42,
		/// <summary>Indicates a single unsigned 8-bit character.</summary>
		[MacCatalyst (13, 1)]
		UChar = 45,
		/// <summary>Indicates a single signed 8-bit character.</summary>
		[MacCatalyst (13, 1)]
		Char = 46,
		/// <summary>One unsigned normalized 8-bit integer.</summary>
		[MacCatalyst (13, 1)]
		UCharNormalized = 47,
		/// <summary>Indicates a single normalized signed 8-bit character.</summary>
		[MacCatalyst (13, 1)]
		CharNormalized = 48,
		/// <summary>One unsigned 16-bit integer.</summary>
		[MacCatalyst (13, 1)]
		UShort = 49,
		/// <summary>Indicates a single signed 16-bit two's complement value.</summary>
		[MacCatalyst (13, 1)]
		Short = 50,
		/// <summary>One unsigned normalized 16-bit integer.</summary>
		[MacCatalyst (13, 1)]
		UShortNormalized = 51,
		/// <summary>Indicates a single normalized signed 16-bit two's complement value.</summary>
		[MacCatalyst (13, 1)]
		ShortNormalized = 52,
		/// <summary>Indicates a single half-precision floating point value.</summary>
		[MacCatalyst (13, 1)]
		Half = 53,
		/// <summary>A packed unsigned floating-point RGB value with 11 bits each for red and green and 10 bits for blue.</summary>
		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		FloatRG11B10 = 54,
		/// <summary>A packed unsigned floating-point RGB value with three 9-bit mantissas and a shared 5-bit exponent.</summary>
		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		FloatRGB9E5 = 55,
	}

	/// <summary>Specifies when a shader fetches new attribute data from a buffer.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLStepFunction : ulong {
		/// <summary>Uses the same attribute data throughout the draw or dispatch.</summary>
		Constant = 0,
		/// <summary>Advances the attribute data for each vertex.</summary>
		PerVertex = 1,
		/// <summary>Advances the attribute data after the configured number of instances.</summary>
		PerInstance = 2,
		/// <summary>Advances the attribute data for each tessellation patch.</summary>
		PerPatch = 3,
		/// <summary>Advances the attribute data for each control point of a tessellation patch.</summary>
		PerPatchControlPoint = 4,
		/// <summary>Selects attribute data using the thread's x coordinate in the grid.</summary>
		ThreadPositionInGridX = 5,
		/// <summary>Selects attribute data using the thread's y coordinate in the grid.</summary>
		ThreadPositionInGridY = 6,
		/// <summary>Uses the thread's x coordinate in the grid to look up an index that selects the attribute data.</summary>
		ThreadPositionInGridXIndexed = 7,
		/// <summary>Uses the thread's y coordinate in the grid to look up an index that selects the attribute data.</summary>
		ThreadPositionInGridYIndexed = 8,
	}

	/// <summary>Enumerates the stages of a render pass.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLRenderStages : ulong {
		/// <summary>The vertex stage.</summary>
		Vertex = (1 << 0),
		/// <summary>The fragment stage.</summary>
		Fragment = (1 << 1),
		/// <summary>The tile stage.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
		Tile = (1uL << 2),

		/// <summary>The object stage of a mesh shader pipeline.</summary>
		[iOS (16, 0), TV (16, 0), MacCatalyst (16, 0)]
		Object = (1uL << 3),
		/// <summary>The mesh stage of a mesh shader pipeline.</summary>
		[iOS (16, 0), TV (16, 0), MacCatalyst (16, 0)]
		Mesh = (1uL << 4),
	}

	/// <summary>Enumerates resource usage patterns.</summary>
	[MacCatalyst (13, 1)]
	[Native, Flags]
	public enum MTLResourceUsage : ulong {
		/// <summary>Indicates reading operations.</summary>
		Read = 1 << 0,
		/// <summary>Indicate writing operations.</summary>
		Write = 1 << 1,
		/// <summary>Indicates sampling operations.</summary>
		Sample = 1 << 2,
	}

	/// <summary>Enumerates buffer mutability descriptions.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLMutability : ulong {
		/// <summary>Indicates the default mutability of the buffer, by tupe.</summary>
		Default = 0,
		/// <summary>Indicates a mutable buffer.</summary>
		Mutable = 1,
		/// <summary>Indicates an immutable buffer.</summary>
		Immutable = 2,
	}

	/// <summary>Identifies which sets of texture formats a device supports for simultaneous shader reads and writes.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLReadWriteTextureTier : ulong {
		/// <summary>The device does not support textures declared with read-write access in shaders.</summary>
		None = 0,
		/// <summary>The device supports read-write access for the tier 1 set of pixel formats.</summary>
		One = 1,
		/// <summary>The device supports read-write access for a larger set of pixel formats than tier 1.</summary>
		Two = 2,
	}

	/// <summary>Enumerates argument buffer tiers.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLArgumentBuffersTier : ulong {
		/// <summary>Indicates tier one.</summary>
		One = 0,
		/// <summary>Indicates tier two.</summary>
		Two = 1,
	}

	/// <summary>Enumerates store action options.</summary>
	[MacCatalyst (13, 1)]
	[Native, Flags]
	public enum MTLStoreActionOptions : ulong {
		/// <summary>Indicates no store action modification.</summary>
		None = 0,
		/// <summary>Indicates that data will be stored in a way that does not consider the sample position.</summary>
		CustomSamplePositions = 1 << 0,
	}

	/// <summary>Controls whether compute dispatches in a command encoder can overlap.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLDispatchType : ulong {
		/// <summary>Runs compute dispatches in the order they are encoded, without overlap.</summary>
		Serial,
		/// <summary>Allows compute dispatches to overlap. Use barriers to order dispatches with dependencies.</summary>
		Concurrent,
	}

	/// <summary>Specifies which resource accesses a memory barrier orders.</summary>
	[Flags]
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLBarrierScope : ulong {
		/// <summary>Includes accesses to buffers.</summary>
		Buffers = 1 << 0,
		/// <summary>Includes accesses to textures.</summary>
		Textures = 1 << 1,
		/// <summary>Includes accesses to render targets.</summary>
		[NoiOS, NoTV]
		[NoMacCatalyst]
		RenderTargets = 1 << 2,
	}

	/// <summary>Enumerates the types of commands that an indirect command buffer can contain.</summary>
	[Flags]
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLIndirectCommandType : ulong {
		/// <summary>Draw commands.</summary>
		Draw = 1 << 0,
		/// <summary>Indexed draw commands.</summary>
		DrawIndexed = 1 << 1,
		/// <summary>Tessellated patch draw commands.</summary>
		[TV (14, 5)]
		[MacCatalyst (13, 1)]
		DrawPatches = 1 << 2,
		/// <summary>Indexed tessellated patch draw commands.</summary>
		[TV (14, 5)]
		[MacCatalyst (13, 1)]
		DrawIndexedPatches = 1 << 3,
		/// <summary>Concurrent compute dispatch commands, specified using threadgroups.</summary>
		[MacCatalyst (13, 1)]
		ConcurrentDispatch = 1 << 5,
		/// <summary>Concurrent compute dispatch commands, specified using threads.</summary>
		[MacCatalyst (13, 1)]
		ConcurrentDispatchThreads = 1 << 6,
		/// <summary>Mesh draw commands, specified using threadgroups.</summary>
		[NoMac, iOS (17, 0), TV (18, 1), MacCatalyst (17, 0)]
		DrawMeshThreadgroups = (1uL << 7),
		/// <summary>Mesh draw commands, specified using threads.</summary>
		[NoMac, iOS (17, 0), TV (18, 1), MacCatalyst (17, 0)]
		DrawMeshThreads = (1uL << 8),
	}

	/// <summary>Specifies which stencil sample to keep when resolving a multisample attachment.</summary>
	[TV (14, 5)]
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLMultisampleStencilResolveFilter : ulong {
		/// <summary>Uses stencil sample zero. This is the default.</summary>
		Sample0 = 0,
		/// <summary>Uses the stencil sample at the index selected by the depth resolve filter, even if depth itself is not resolved.</summary>
		DepthResolvedSample = 1,
	}


	/// <summary>Enumerates how a sparse texture region is aligned to tile boundaries.</summary>
	[Flags, TV (17, 0)]
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLSparseTextureRegionAlignmentMode : ulong {
		/// <summary>The region is expanded to the nearest tile boundaries.</summary>
		Outward = 0x0,
		/// <summary>The region is shrunk to the nearest tile boundaries.</summary>
		Inward = 0x1,
	}

	/// <summary>Enumerates whether a sparse texture region is mapped or unmapped.</summary>
	[Flags, TV (17, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum MTLSparseTextureMappingMode : ulong {
		/// <summary>Maps the region to memory.</summary>
		Map = 0x0,
		/// <summary>Unmaps the region from memory.</summary>
		Unmap = 0x1,
	}

	/// <summary>Enumerates how Metal tracks hazards for a resource.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLHazardTrackingMode : ulong {
		/// <summary>Uses the default hazard tracking mode of the resource type.</summary>
		Default = 0,
		/// <summary>Metal doesn't track hazards; the app is responsible for synchronization.</summary>
		Untracked = 1,
		/// <summary>Metal tracks hazards and synchronizes access to the resource.</summary>
		Tracked = 2,
	}

	/// <summary>Enumerates the errors that can occur when starting a GPU capture.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	[ErrorDomain ("MTLCaptureErrorDomain")]
	public enum MTLCaptureError : long {
		/// <summary>The requested capture destination isn't supported.</summary>
		NotSupported = 1,
		/// <summary>A capture is already in progress.</summary>
		AlreadyCapturing,
		/// <summary>The capture descriptor is invalid.</summary>
		InvalidDescriptor,
	}

	/// <summary>Enumerates the families of GPUs that Metal supports.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLGpuFamily : long {
		/// <summary>The Apple1 GPU family.</summary>
		Apple1 = 1001,
		/// <summary>The Apple2 GPU family.</summary>
		Apple2 = 1002,
		/// <summary>The Apple3 GPU family.</summary>
		Apple3 = 1003,
		/// <summary>The Apple4 GPU family.</summary>
		Apple4 = 1004,
		/// <summary>The Apple5 GPU family.</summary>
		Apple5 = 1005,
		/// <summary>The Apple6 GPU family.</summary>
		[NoTV, iOS (14, 0)]
		[MacCatalyst (14, 0)]
		Apple6 = 1006,
		/// <summary>The Apple7 GPU family.</summary>
		[NoTV, iOS (14, 0)]
		[MacCatalyst (14, 0)]
		Apple7 = 1007,
		/// <summary>The Apple8 GPU family.</summary>
		Apple8 = 1008,
		/// <summary>The Apple9 GPU family.</summary>
		[NoTV]
		Apple9 = 1009,
		/// <summary>The Apple10 GPU family.</summary>
		[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
		Apple10 = 1010,
		/// <summary>The Apple11 GPU family.</summary>
		Apple11 = 1011,
		/// <summary>The Mac1 GPU family. Deprecated; use <see cref="MTLGpuFamily.Mac2" /> instead.</summary>
		Mac1 = 2001,
		/// <summary>The Mac2 GPU family.</summary>
		Mac2 = 2002,
		/// <summary>The Common1 GPU family, with the base set of features shared by all Metal GPUs.</summary>
		Common1 = 3001,
		/// <summary>The Common2 GPU family, which adds features to <see cref="MTLGpuFamily.Common1" />.</summary>
		Common2 = 3002,
		/// <summary>The Common3 GPU family, which adds features to <see cref="MTLGpuFamily.Common2" />.</summary>
		Common3 = 3003,
		/// <summary>The iOSMac1 GPU family, for Mac Catalyst apps. Deprecated; use <see cref="MTLGpuFamily.Mac2" /> instead.</summary>
		iOSMac1 = 4001,
		/// <summary>The iOSMac2 GPU family, for Mac Catalyst apps. Deprecated; use <see cref="MTLGpuFamily.Mac2" /> instead.</summary>
		iOSMac2 = 4002,

		/// <summary>The Metal 3 GPU family.</summary>
		[iOS (16, 0), TV (16, 0), MacCatalyst (16, 0)]
		Metal3 = 5001,
		/// <summary>The Metal 4 GPU family.</summary>
		[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
		Metal4 = 5002,
	}

	/// <summary>Enumerates how a heap allocates resources.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLHeapType : long {
		/// <summary>Metal chooses the placement of resources in the heap.</summary>
		Automatic = 0,
		/// <summary>The app chooses where resources are placed in the heap.</summary>
		Placement = 1,
		/// <summary>The heap is for sparse textures and buffers.</summary>
		[TV (16, 0)]
		[MacCatalyst (13, 1)]
		Sparse = 2,
	}

	/// <summary>Enumerates where a GPU capture is stored.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MTLCaptureDestination : long {
		/// <summary>The capture is sent to Xcode's developer tools.</summary>
		DeveloperTools = 1,
		/// <summary>The capture is saved to a GPU trace document file.</summary>
		GpuTraceDocument,
	}

	/// <summary>Enumerates where a Metal device is physically located.</summary>
	[NoiOS, NoTV]
	[NoMacCatalyst]
	[Native]
	public enum MTLDeviceLocation : ulong {
		/// <summary>The device is built into the computer.</summary>
		BuiltIn = 0,
		/// <summary>The device is in an expansion slot.</summary>
		Slot = 1,
		/// <summary>The device is connected externally.</summary>
		External = 2,
		/// <summary>The location of the device isn't specified.</summary>
		Unspecified = ulong.MaxValue,
	}

	/// <summary>Enumerates the errors that can occur when creating a counter sample buffer.</summary>
	[iOS (14, 0), TV (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	[ErrorDomain ("MTLCounterErrorDomain")]
	public enum MTLCounterSampleBufferError : long {
		/// <summary>There isn't enough memory to create the buffer.</summary>
		OutOfMemory,
		/// <summary>The buffer descriptor is invalid.</summary>
		Invalid = 1,
		/// <summary>An internal error occurred.</summary>
		Internal = 2,
	}

	/// <summary>Enumerates the names of the counters and counter sets that are commonly available on Metal devices.</summary>
	[iOS (14, 0), TV (14, 0)]
	[MacCatalyst (14, 0)]
	public enum MTLCommonCounter {
		/// <summary>The GPU timestamp.</summary>
		[Field ("MTLCommonCounterTimestamp")]
		Timestamp,

		/// <summary>The number of patches processed by the tessellator.</summary>
		[Field ("MTLCommonCounterTessellationInputPatches")]
		TessellationInputPatches,

		/// <summary>The number of times the vertex function is invoked.</summary>
		[Field ("MTLCommonCounterVertexInvocations")]
		VertexInvocations,

		/// <summary>The number of times the post-tessellation vertex function is invoked.</summary>
		[Field ("MTLCommonCounterPostTessellationVertexInvocations")]
		PostTessellationVertexInvocations,

		/// <summary>The number of primitives sent to the clipper.</summary>
		[Field ("MTLCommonCounterClipperInvocations")]
		ClipperInvocations,

		/// <summary>The number of primitives the clipper outputs.</summary>
		[Field ("MTLCommonCounterClipperPrimitivesOut")]
		ClipperPrimitivesOut,

		/// <summary>The number of times the fragment function is invoked.</summary>
		[Field ("MTLCommonCounterFragmentInvocations")]
		FragmentInvocations,

		/// <summary>The number of fragments that pass the depth and stencil tests.</summary>
		[Field ("MTLCommonCounterFragmentsPassed")]
		FragmentsPassed,

		/// <summary>The number of times the compute kernel is invoked.</summary>
		[Field ("MTLCommonCounterComputeKernelInvocations")]
		ComputeKernelInvocations,

		/// <summary>The total number of GPU cycles.</summary>
		[Field ("MTLCommonCounterTotalCycles")]
		TotalCycles,

		/// <summary>The number of GPU cycles spent in vertex shading.</summary>
		[Field ("MTLCommonCounterVertexCycles")]
		VertexCycles,

		/// <summary>The number of GPU cycles spent in tessellation.</summary>
		[Field ("MTLCommonCounterTessellationCycles")]
		TessellationCycles,

		/// <summary>The number of GPU cycles spent in post-tessellation vertex shading.</summary>
		[Field ("MTLCommonCounterPostTessellationVertexCycles")]
		PostTessellationVertexCycles,

		/// <summary>The number of GPU cycles spent in fragment shading.</summary>
		[Field ("MTLCommonCounterFragmentCycles")]
		FragmentCycles,

		/// <summary>The number of GPU cycles spent writing to render targets.</summary>
		[Field ("MTLCommonCounterRenderTargetWriteCycles")]
		RenderTargetWriteCycles,

		/// <summary>The counter set that contains timestamp counters.</summary>
		[Field ("MTLCommonCounterSetTimestamp")]
		SetTimestamp,

		/// <summary>The counter set that contains stage utilization counters.</summary>
		[Field ("MTLCommonCounterSetStageUtilization")]
		SetStageUtilization,

		/// <summary>The counter set that contains statistic counters.</summary>
		[Field ("MTLCommonCounterSetStatistic")]
		SetStatistic,
	}

	/// <summary>Enumerates the options for an instance in an acceleration structure.</summary>
	[Flags, iOS (14, 0), TV (14, 0)]
	[MacCatalyst (14, 0)]
	public enum MTLAccelerationStructureInstanceOptions : uint {
		/// <summary>No options.</summary>
		None = 0x0,
		/// <summary>Disables triangle culling for this instance.</summary>
		DisableTriangleCulling = (1u << 0),
		/// <summary>Triangles with a counter-clockwise winding are front-facing.</summary>
		TriangleFrontFacingWindingCounterClockwise = (1u << 1),
		/// <summary>Treats all geometry in this instance as opaque.</summary>
		Opaque = (1u << 2),
		/// <summary>Treats all geometry in this instance as non-opaque.</summary>
		NonOpaque = (1u << 3),
	}

	/// <summary>Enumerates how an acceleration structure will be used, so Metal can optimize it.</summary>
	[iOS (14, 0), TV (16, 0)]
	[MacCatalyst (14, 0)]
	[Flags]
	[Native]
	public enum MTLAccelerationStructureUsage : ulong {
		/// <summary>No specific usage. This is the default.</summary>
		None = 0x0,
		/// <summary>The structure can be refit after it's built.</summary>
		Refit = (1uL << 0),
		/// <summary>Prefers a faster build over faster ray intersection.</summary>
		PreferFastBuild = (1uL << 1),
		/// <summary>Allows larger limits on the number of geometries and instances.</summary>
		[iOS (15, 0), MacCatalyst (15, 0), TV (16, 0)]
		ExtendedLimits = (1uL << 2),
		/// <summary>Prefers faster ray intersection over a faster build.</summary>
		[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
		PreferFastIntersection = (1uL << 4),
		/// <summary>Prefers a smaller memory footprint, possibly at the cost of build or intersection performance.</summary>
		[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
		MinimizeMemory = (1uL << 5),
	}

	/// <summary>Enumerates the errors that can occur when using a binary archive.</summary>
	[iOS (14, 0), TV (14, 0)]
	[MacCatalyst (14, 0)]
	[ErrorDomain ("MTLBinaryArchiveDomain")]
	[Native]
	public enum MTLBinaryArchiveError : ulong {
		/// <summary>No error occurred.</summary>
		None = 0,
		/// <summary>The archive file is invalid.</summary>
		InvalidFile = 1,
		/// <summary>The archive contains an unexpected element.</summary>
		UnexpectedElement = 2,
		/// <summary>Compiling a function for the archive failed.</summary>
		CompilationFailure = 3,
		/// <summary>An internal error occurred.</summary>
		InternalError = 4,
	}

	/// <summary>Enumerates the options for reporting errors from a command buffer.</summary>
	[iOS (14, 0), TV (14, 0)]
	[MacCatalyst (14, 0)]
	[Flags]
	[Native]
	public enum MTLCommandBufferErrorOption : ulong {
		/// <summary>No options.</summary>
		None = 0x0,
		/// <summary>Records the execution status of each command encoder, so error information is available for them.</summary>
		EncoderExecutionStatus = 1uL << 0,
	}

	/// <summary>Enumerates the execution state of a command encoder after an error.</summary>
	[iOS (14, 0), TV (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum MTLCommandEncoderErrorState : long {
		/// <summary>The state of the encoder is unknown.</summary>
		Unknown = 0,
		/// <summary>The encoder finished running.</summary>
		Completed = 1,
		/// <summary>The encoder was running when the error happened, but it wasn't the cause.</summary>
		Affected = 2,
		/// <summary>The encoder hadn't started running.</summary>
		Pending = 3,
		/// <summary>The encoder caused the error.</summary>
		Faulted = 4,
	}

	/// <summary>Enumerates the points in a command encoder where counters can be sampled.</summary>
	[iOS (14, 0), TV (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum MTLCounterSamplingPoint : ulong {
		/// <summary>Counters can be sampled at the start and end of a pass stage.</summary>
		StageBoundary,
		/// <summary>Counters can be sampled around draw commands.</summary>
		DrawBoundary,
		/// <summary>Counters can be sampled around compute dispatch commands.</summary>
		DispatchBoundary,
		/// <summary>Counters can be sampled around tile shader dispatch commands.</summary>
		TileDispatchBoundary,
		/// <summary>Counters can be sampled around blit commands.</summary>
		BlitBoundary,
	}

	/// <summary>Enumerates the errors that can occur when using a Metal dynamic library.</summary>
	[iOS (14, 0), TV (14, 0)]
	[MacCatalyst (14, 0)]
	[ErrorDomain ("MTLDynamicLibraryDomain")]
	[Native]
	public enum MTLDynamicLibraryError : ulong {
		/// <summary>No error occurred.</summary>
		None = 0,
		/// <summary>The library file is invalid.</summary>
		InvalidFile = 1,
		/// <summary>Compiling the library failed.</summary>
		CompilationFailure = 2,
		/// <summary>The library's install name couldn't be resolved.</summary>
		UnresolvedInstallName = 3,
		/// <summary>A library that this library depends on couldn't be loaded.</summary>
		DependencyLoadFailure = 4,
		/// <summary>The operation isn't supported.</summary>
		Unsupported = 5,
	}

	/// <summary>Enumerates the types of messages that a Metal function can log.</summary>
	[iOS (14, 0), TV (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum MTLFunctionLogType : ulong {
		/// <summary>A message produced by shader validation.</summary>
		Validation = 0,
	}

	/// <summary>Enumerates the options for compiling a Metal function.</summary>
	[Flags, iOS (14, 0), TV (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum MTLFunctionOptions : ulong {
		/// <summary>No options.</summary>
		None = 0x0,
		/// <summary>Compiles the function to a binary.</summary>
		[TV (16, 0)]
		[MacCatalyst (14, 0)]
		CompileToBinary = 1uL << 0,
		/// <summary>Stores the function in a Metal pipelines script. Deprecated; use <see cref="MTLFunctionOptions.StoreFunctionInMetalPipelinesScript" /> instead.</summary>
		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "Use 'StoreFunctionInMetalPipelinesScript' instead.")]
		[Deprecated (PlatformName.iOS, 18, 0, message: "Use 'StoreFunctionInMetalPipelinesScript' instead.")]
		[Deprecated (PlatformName.TvOS, 18, 0, message: "Use 'StoreFunctionInMetalPipelinesScript' instead.")]
		[Deprecated (PlatformName.MacOSX, 15, 0, message: "Use 'StoreFunctionInMetalPipelinesScript' instead.")]
		StoreFunctionInMetalScript = 1uL << 1,
		/// <summary>Stores the function in a Metal pipelines script.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		StoreFunctionInMetalPipelinesScript = 1 << 1,
		/// <summary>Compilation fails if the function isn't found in the binary archive.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		FailOnBinaryArchiveMiss = 1 << 2,
		/// <summary>Compiles the function so it doesn't depend on a specific pipeline state.</summary>
		[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
		PipelineIndependent = 1uL << 3,
	}

	/// <summary>Enumerates the capabilities that an intersection function uses, which determine its signature.</summary>
	[Flags, iOS (14, 0), TV (16, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum MTLIntersectionFunctionSignature : ulong {
		/// <summary>No capabilities.</summary>
		None = 0x0,
		/// <summary>The function uses instance data.</summary>
		Instancing = (1uL << 0),
		/// <summary>The function uses triangle barycentric coordinates and front-facing information.</summary>
		TriangleData = (1uL << 1),
		/// <summary>The function uses world-space origin and direction.</summary>
		WorldSpaceData = (1uL << 2),
		/// <summary>The function supports motion in instances.</summary>
		[iOS (15, 0), MacCatalyst (15, 0)]
		InstanceMotion = (1uL << 3),
		/// <summary>The function supports motion in primitives.</summary>
		[iOS (15, 0), MacCatalyst (15, 0)]
		PrimitiveMotion = (1uL << 4),
		/// <summary>The function uses the extended limits for geometries and instances.</summary>
		[iOS (15, 0), MacCatalyst (15, 0)]
		ExtendedLimits = (1uL << 5),
		/// <summary>The function uses the maximum number of acceleration structure levels.</summary>
		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		MaxLevels = (1uL << 6),
		/// <summary>The function uses curve data.</summary>
		[iOS (17, 0), TV (17, 0), MacCatalyst (17, 0)]
		CurveData = (1uL << 7),
		/// <summary>The function uses an intersection function buffer.</summary>
		[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
		IntersectionFunctionBuffer = (1uL << 8),
		/// <summary>The function uses user data.</summary>
		[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
		UserData = (1uL << 9),
	}

	/// <summary>Enumerates the types of Metal libraries.</summary>
	[iOS (14, 0), TV (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum MTLLibraryType : long {
		/// <summary>A library that can be loaded and used directly.</summary>
		Executable = 0,
		/// <summary>A library that can be linked to by other libraries.</summary>
		Dynamic = 1,
	}

	/// <summary>Enumerates the values a texture channel can be mapped to when reading a texture.</summary>
	[MacCatalyst (13, 1)]
	public enum MTLTextureSwizzle : byte {
		/// <summary>The channel reads as 0.</summary>
		Zero = 0,
		/// <summary>The channel reads as 1.</summary>
		One = 1,
		/// <summary>The channel reads the red component.</summary>
		Red = 2,
		/// <summary>The channel reads the green component.</summary>
		Green = 3,
		/// <summary>The channel reads the blue component.</summary>
		Blue = 4,
		/// <summary>The channel reads the alpha component.</summary>
		Alpha = 5,
	}

	/// <summary>Enumerates what happens to a motion path outside its time range.</summary>
	[iOS (15, 0), MacCatalyst (15, 0), TV (17, 0)]
	public enum MTLMotionBorderMode : uint {
		/// <summary>The motion is clamped to the first or last keyframe.</summary>
		Clamp = 0,
		/// <summary>The instance vanishes outside the time range.</summary>
		Vanish = 1,
	}

	/// <summary>Enumerates the layouts of instance descriptors in an instance acceleration structure.</summary>
	[iOS (15, 0), MacCatalyst (15, 0), TV (16, 0)]
	[Native]
	public enum MTLAccelerationStructureInstanceDescriptorType : ulong {
		/// <summary>The default instance descriptor layout.</summary>
		Default = 0,
		/// <summary>The descriptor includes a user-provided ID for each instance.</summary>
		UserID = 1,
		/// <summary>The descriptor supports motion (animated) instances.</summary>
		Motion = 2,
		/// <summary>The descriptor refers to its acceleration structure indirectly, using a resource ID.</summary>
		[iOS (17, 0), MacCatalyst (17, 0), TV (17, 0)]
		Indirect = 3,
		/// <summary>The descriptor supports motion and refers to its acceleration structure indirectly.</summary>
		[iOS (17, 0), MacCatalyst (17, 0), TV (17, 0)]
		IndirectMotion = 4,
	}

	/// <summary>Enumerates the types of texture compression.</summary>
	[iOS (15, 0), MacCatalyst (15, 0), TV (17, 0)]
	[Native]
	public enum MTLTextureCompressionType : long {
		/// <summary>Lossless compression, which preserves the texture's contents.</summary>
		Lossless = 0,
		/// <summary>Lossy compression, which might change the texture's contents to save memory.</summary>
		Lossy = 1,
	}

	/// <summary>Enumerates the data that can be updated when refitting an acceleration structure.</summary>
	[Flags, iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
	[Native]
	public enum MTLAccelerationStructureRefitOptions : ulong {
		/// <summary>Refits the structure using updated vertex data.</summary>
		VertexData = (1uL << 0),
		/// <summary>Refits the structure using updated per-primitive data.</summary>
		PerPrimitiveData = (1uL << 1),
	}

	/// <summary>Enumerates the types of resources that can be bound to a shader.</summary>
	[iOS (14, 0), MacCatalyst (14, 0), TV (14, 0)]
	[Native]
	public enum MTLBindingType : long {
		/// <summary>A buffer.</summary>
		Buffer = 0,
		/// <summary>Threadgroup memory.</summary>
		ThreadgroupMemory = 1,
		/// <summary>A texture.</summary>
		Texture = 2,
		/// <summary>A sampler state.</summary>
		Sampler = 3,
		/// <summary>Imageblock data.</summary>
		ImageblockData = 16,
		/// <summary>An imageblock.</summary>
		Imageblock = 17,
		/// <summary>A visible function table.</summary>
		VisibleFunctionTable = 24,
		/// <summary>A primitive acceleration structure.</summary>
		PrimitiveAccelerationStructure = 25,
		/// <summary>An instance acceleration structure.</summary>
		InstanceAccelerationStructure = 26,
		/// <summary>An intersection function table.</summary>
		IntersectionFunctionTable = 27,
		/// <summary>An object payload, used between the object and mesh stages of a mesh shader pipeline.</summary>
		ObjectPayload = 34,
		/// <summary>A tensor.</summary>
		[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
		Tensor = 37,
	}

	/// <summary>Enumerates how an I/O command queue runs its command buffers.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
	[Native]
	public enum MTLIOCommandQueueType : long {
		/// <summary>Command buffers can run at the same time.</summary>
		Concurrent = 0,
		/// <summary>Command buffers run one after another.</summary>
		Serial = 1,
	}

	/// <summary>Enumerates the compression methods supported for I/O file handles.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
	[Native]
	public enum MTLIOCompressionMethod : long {
		/// <summary>Zlib compression.</summary>
		Zlib = 0,
		/// <summary>LZFSE compression.</summary>
		Lzfse = 1,
		/// <summary>LZ4 compression.</summary>
		Lz4 = 2,
		/// <summary>LZMA compression.</summary>
		Lzma = 3,
		/// <summary>LZBitmap compression.</summary>
		LzBitmap = 4,
	}

	/// <summary>Enumerates the status of a compression operation.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
	[Native]
	public enum MTLIOCompressionStatus : long {
		/// <summary>The compression finished successfully.</summary>
		Complete = 0,
		/// <summary>The compression failed.</summary>
		Error = 1,
	}

	/// <summary>Enumerates the errors that can occur with Metal I/O.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
	[Native]
	[ErrorDomain ("MTLIOErrorDomain")]
	[UnsupportedSimulator ("ios")]
	[UnsupportedSimulator ("tvos")]
	public enum MTLIOError : long {
		/// <summary>The URL is invalid.</summary>
		UrlInvalid = 1,
		/// <summary>An internal error occurred.</summary>
		Internal = 2,
	}

	/// <summary>Enumerates the priorities of an I/O command queue.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
	[Native]
	public enum MTLIOPriority : long {
		/// <summary>High priority.</summary>
		High = 0,
		/// <summary>Normal priority.</summary>
		Normal = 1,
		/// <summary>Low priority.</summary>
		Low = 2,
	}

	/// <summary>Enumerates the status of an I/O command buffer.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
	[Native]
	public enum MTLIOStatus : long {
		/// <summary>The commands haven't finished yet.</summary>
		Pending = 0,
		/// <summary>The commands were cancelled.</summary>
		Cancelled = 1,
		/// <summary>The commands failed with an error.</summary>
		Error = 2,
		/// <summary>The commands finished successfully.</summary>
		Complete = 3,
	}

	/// <summary>Enumerates the optimization levels for compiling a Metal library.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
	[Native]
	public enum MTLLibraryOptimizationLevel : long {
		/// <summary>Optimizes for performance.</summary>
		Default = 0,
		/// <summary>Optimizes for a smaller code size.</summary>
		Size = 1,
	}

	/// <summary>Enumerates the page sizes of sparse resources.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
	[Native]
	public enum MTLSparsePageSize : long {
		/// <summary>Pages are 16 KB.</summary>
		Size16 = 101,
		/// <summary>Pages are 64 KB.</summary>
		Size64 = 102,
		/// <summary>Pages are 256 KB.</summary>
		Size256 = 103,
	}

	/// <summary>Enumerates how a shader accesses a bound resource.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
	[Native]
	public enum MTLBindingAccess : long {
		/// <summary>The shader can only read the resource.</summary>
		ReadOnly = 0,
		/// <summary>The shader can read and write the resource.</summary>
		ReadWrite = 1,
		/// <summary>The shader can only write the resource.</summary>
		WriteOnly = 2,
	}

	/// <summary>Enumerates the cross-section types of a curve.</summary>
	[iOS (17, 0), MacCatalyst (17, 0), TV (17, 0)]
	[Native]
	public enum MTLCurveType : long {
		/// <summary>The curve has a round cross-section.</summary>
		Round = 0,
		/// <summary>The curve has a flat cross-section that faces the ray.</summary>
		Flat = 1,
	}

	/// <summary>Enumerates the basis functions used to define curves in ray tracing.</summary>
	[iOS (17, 0), MacCatalyst (17, 0), TV (17, 0)]
	[Native]
	public enum MTLCurveBasis : long {
		/// <summary>A B-spline curve.</summary>
		BSpline = 0,
		/// <summary>A Catmull-Rom spline curve.</summary>
		CatmullRom = 1,
		/// <summary>A linear curve.</summary>
		Linear = 2,
		/// <summary>A Bezier curve.</summary>
		Bezier = 3,
	}

	/// <summary>Enumerates the shapes at the ends of a curve.</summary>
	[iOS (17, 0), MacCatalyst (17, 0), TV (17, 0)]
	[Native]
	public enum MTLCurveEndCaps : long {
		/// <summary>The curve ends have no caps.</summary>
		None = 0,
		/// <summary>The curve ends have flat disk caps.</summary>
		Disk = 1,
		/// <summary>The curve ends have spherical caps.</summary>
		Sphere = 2,
	}

	/// <summary>Enumerates the visibility of symbols in a compiled Metal library.</summary>
	[iOS (16, 4), MacCatalyst (16, 4), TV (16, 4)]
	[Native]
	public enum MTLCompileSymbolVisibility : long {
		/// <summary>Symbols have the default visibility.</summary>
		Default = 0,
		/// <summary>Symbols are hidden, so they aren't exported from the library.</summary>
		Hidden = 1,
	}

	/// <summary>Enumerates whether alpha-to-coverage is enabled for a render pipeline.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	public enum MTL4AlphaToCoverageState : long {
		/// <summary>Alpha-to-coverage is disabled.</summary>
		Disabled = 0,
		/// <summary>Alpha-to-coverage is enabled.</summary>
		Enabled = 1,
	}

	/// <summary>Enumerates whether alpha-to-one is enabled for a render pipeline.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	public enum MTL4AlphaToOneState : long {
		/// <summary>Alpha-to-one is disabled.</summary>
		Disabled = 0,
		/// <summary>Alpha-to-one is enabled.</summary>
		Enabled = 1,
	}

	/// <summary>Enumerates the options for creating binary functions.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	public enum MTL4BinaryFunctionOptions : ulong {
		/// <summary>No options. This is the default.</summary>
		None = 0x0,
		/// <summary>Compiles the function so its function handles return the same resource ID in all pipeline states. The function must be linked to the pipeline that uses it.</summary>
		PipelineIndependent = 1uL << 1,
	}

	/// <summary>Enumerates whether blending is enabled for a color attachment.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	public enum MTL4BlendState : long {
		/// <summary>Blending is disabled.</summary>
		Disabled = 0,
		/// <summary>Blending is enabled.</summary>
		Enabled = 1,
		/// <summary>The blend state isn't fixed when the pipeline is created, so it can be specialized later.</summary>
		Unspecialized = 2,
	}

	/// <summary>Enumerates the errors a Metal 4 command queue can report.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	[ErrorDomain ("MTL4CommandQueueErrorDomain")]
	[UnsupportedSimulator ("ios")]
	[UnsupportedSimulator ("tvos")]
	public enum MTL4CommandQueueError : long {
		/// <summary>No error occurred.</summary>
		None = 0,
		/// <summary>The operation took too long and timed out.</summary>
		Timeout = 1,
		/// <summary>The process isn't permitted to use the GPU for this operation.</summary>
		NotPermitted = 2,
		/// <summary>The GPU ran out of memory.</summary>
		OutOfMemory = 3,
		/// <summary>The GPU was removed while the command was running.</summary>
		DeviceRemoved = 4,
		/// <summary>The process's access to the GPU was revoked.</summary>
		AccessRevoked = 5,
		/// <summary>An internal error occurred.</summary>
		Internal = 6,
	}

	/// <summary>Enumerates the status of a Metal 4 compiler task.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	public enum MTL4CompilerTaskStatus : long {
		/// <summary>The task has no status; it hasn't been created or has been cancelled.</summary>
		None = 0,
		/// <summary>The task is scheduled but hasn't started compiling.</summary>
		Scheduled = 1,
		/// <summary>The task is compiling.</summary>
		Compiling = 2,
		/// <summary>The task has finished.</summary>
		Finished = 3,
	}

	/// <summary>Enumerates the types of counter heaps.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	public enum MTL4CounterHeapType : long {
		/// <summary>The heap type is invalid.</summary>
		Invalid,
		/// <summary>The heap stores GPU timestamps.</summary>
		Timestamp,
	}

	/// <summary>Enumerates whether a pipeline supports indirect command buffers.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	public enum MTL4IndirectCommandBufferSupportState : long {
		/// <summary>The pipeline doesn't support indirect command buffers.</summary>
		Disabled = 0,
		/// <summary>The pipeline supports indirect command buffers.</summary>
		Enabled = 1,
	}

	/// <summary>Enumerates how logical color attachments are mapped to physical color attachments.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	public enum MTL4LogicalToPhysicalColorAttachmentMappingState : long {
		/// <summary>Each logical color attachment maps to the physical color attachment with the same index.</summary>
		Identity = 0,
		/// <summary>The mapping is inherited from the render pass.</summary>
		Inherited = 1,
	}

	/// <summary>Enumerates what a pipeline data set serializer captures.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Flags]
	[Native]
	public enum MTL4PipelineDataSetSerializerConfiguration : ulong {
		/// <summary>Captures pipeline descriptors, so they can be serialized as a pipelines script. This is the default.</summary>
		Descriptors = (1 << 0),
		/// <summary>Captures compiled pipeline binary functions, so they can be serialized as an archive.</summary>
		Binaries = (1 << 1),
	}

	/// <summary>Enumerates the options for a Metal 4 render command encoder.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	public enum MTL4RenderEncoderOptions : ulong {
		/// <summary>No options.</summary>
		None = 0x0,
		/// <summary>The render pass is suspended at the end of this encoder, so it can be resumed later.</summary>
		Suspending = (1uL << 0),
		/// <summary>The render pass resumes a previously suspended render pass.</summary>
		Resuming = (1uL << 1),
	}

	/// <summary>Enumerates the kinds of shader reflection information to create.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	public enum MTL4ShaderReflection : ulong {
		/// <summary>No reflection information.</summary>
		None = 0x0,
		/// <summary>Creates information about the shader's resource bindings.</summary>
		BindingInfo = 1uL << 0,
		/// <summary>Creates information about the types of the buffers the shader uses.</summary>
		BufferTypeInfo = 1uL << 1,
	}

	/// <summary>Enumerates the accuracy of GPU timestamps.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	public enum MTL4TimestampGranularity : long {
		/// <summary>Timestamps are less precise, but cheaper to collect.</summary>
		Relaxed = 0,
		/// <summary>Timestamps are as precise as possible, which might cost more performance.</summary>
		Precise = 1,
	}

	/// <summary>Enumerates the visibility of memory operations to other GPU work.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	[Flags]
	public enum MTL4VisibilityOptions : ulong {
		/// <summary>Memory operations aren't made visible outside the command.</summary>
		None = 0,
		/// <summary>Memory operations are made visible to the whole device.</summary>
		Device = 1 << 0,
		/// <summary>Memory operations are made visible to resources that alias the same memory.</summary>
		ResourceAlias = 1 << 1,
	}

	/// <summary>Enumerates the levels of sparse buffer support.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	public enum MTLBufferSparseTier : long {
		/// <summary>Sparse buffers aren't supported.</summary>
		None = 0,
		/// <summary>Sparse buffers are supported at tier 1.</summary>
		MTLBufferSparseTier1 = 1,
	}

	/// <summary>Enumerates the stages of GPU work.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	public enum MTLStages : ulong {
		/// <summary>The vertex stage.</summary>
		Vertex = 1uL << 0,
		/// <summary>The fragment stage.</summary>
		Fragment = 1uL << 1,
		/// <summary>The tile stage.</summary>
		Tile = 1uL << 2,
		/// <summary>The object stage of a mesh shader pipeline.</summary>
		Object = 1uL << 3,
		/// <summary>The mesh stage of a mesh shader pipeline.</summary>
		Mesh = 1uL << 4,
		/// <summary>The stage that updates resource state.</summary>
		ResourceState = 1uL << 26,
		/// <summary>The compute dispatch stage.</summary>
		Dispatch = 1uL << 27,
		/// <summary>The blit stage.</summary>
		Blit = 1uL << 28,
		/// <summary>The acceleration structure build stage.</summary>
		AccelerationStructure = 1uL << 29,
		/// <summary>The machine learning stage.</summary>
		MachineLearning = 1uL << 30,
		/// <summary>All stages.</summary>
		All = 0x7fffffffffffffffL,
	}

	/// <summary>Enumerates the data types of the elements in a tensor.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	public enum MTLTensorDataType : long {
		/// <summary>No data type.</summary>
		None = (long) MTLDataType.None,
		/// <summary>32-bit floating point.</summary>
		Float32 = (long) MTLDataType.Float,
		/// <summary>16-bit floating point.</summary>
		Float16 = (long) MTLDataType.Half,
		/// <summary>16-bit brain floating point.</summary>
		BFloat16 = (long) MTLDataType.BFloat,
		/// <summary>Signed 8-bit integer.</summary>
		Int8 = (long) MTLDataType.Char,
		/// <summary>Unsigned 8-bit integer.</summary>
		UInt8 = (long) MTLDataType.UChar,
		/// <summary>Signed 16-bit integer.</summary>
		Int16 = (long) MTLDataType.Short,
		/// <summary>Unsigned 16-bit integer.</summary>
		UInt16 = (long) MTLDataType.UShort,
		/// <summary>Signed 32-bit integer.</summary>
		Int32 = (long) MTLDataType.Int,
		/// <summary>Unsigned 32-bit integer.</summary>
		UInt32 = (long) MTLDataType.UInt,
		/// <summary>Signed 4-bit integer.</summary>
		[iOS (26, 4), TV (26, 4), Mac (26, 4), MacCatalyst (26, 4)]
		Int4 = 143,
		/// <summary>Unsigned 4-bit integer.</summary>
		[iOS (26, 4), TV (26, 4), Mac (26, 4), MacCatalyst (26, 4)]
		UInt4 = 144,
		/// <summary>Unsigned 8-bit floating point with 8 exponent bits and no mantissa bits.</summary>
		[iOS (27, 0), TV (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
		MetalFloat8UE8M0 = 145,
		/// <summary>Unsigned 2-bit integer.</summary>
		[iOS (27, 0), TV (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
		UInt2 = 149,
		/// <summary>Signed 2-bit integer.</summary>
		[iOS (27, 0), TV (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
		Int2 = 150,
		/// <summary>8-bit floating point with 5 exponent bits and 2 mantissa bits.</summary>
		[iOS (27, 0), TV (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
		MetalFloat8E5M2 = 141,
		/// <summary>8-bit floating point with 4 exponent bits and 3 mantissa bits.</summary>
		[iOS (27, 0), TV (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
		MetalFloat8E4M3 = 142,
		/// <summary>4-bit floating point with 2 exponent bits and 1 mantissa bit.</summary>
		[iOS (27, 0), TV (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
		MetalFloat4E2M1 = 148,
	}

	/// <summary>Enumerates the errors that can occur when using a Metal device.</summary>
	[iOS (26, 4), TV (26, 4), Mac (26, 4), MacCatalyst (26, 4)]
	[Native]
	[ErrorDomain ("MTLDeviceErrorDomain")]
	public enum MTLDeviceError : long {
		/// <summary>No error occurred.</summary>
		None = 0,
		/// <summary>The operation isn't supported on this device.</summary>
		NotSupported = 1,
	}

	/// <summary>Enumerates the errors that can occur when creating a tensor.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	[ErrorDomain ("MTLTensorDomain")]
	[UnsupportedSimulator ("ios")]
	[UnsupportedSimulator ("tvos")]
	public enum MTLTensorError : long {
		/// <summary>No error occurred.</summary>
		None = 0,
		/// <summary>An internal error occurred.</summary>
		InternalError = 1,
		/// <summary>The tensor descriptor is invalid.</summary>
		InvalidDescriptor = 2,
	}

	/// <summary>Enumerates how a tensor is used.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	[Flags]
	public enum MTLTensorUsage : ulong {
		/// <summary>The tensor is used in compute commands.</summary>
		Compute = 1L << 0,
		/// <summary>The tensor is used in render commands.</summary>
		Render = 1L << 1,
		/// <summary>The tensor is used in machine learning commands.</summary>
		MachineLearning = 1L << 2,
	}

	/// <summary>Enumerates the planes of a tensor.</summary>
	[Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0), TV (27, 0)]
	[Native]
	public enum MTLTensorPlaneType : long {
		/// <summary>The plane that contains the tensor's data.</summary>
		Data = 0,
		/// <summary>The plane that contains the scale values for the tensor's data.</summary>
		Scales = 1,
	}

	/// <summary>Enumerates the levels of sparse texture support.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	public enum MTLTextureSparseTier : long {
		/// <summary>Sparse textures aren't supported.</summary>
		None = 0,
		/// <summary>Sparse textures are supported at tier 1.</summary>
		Tier1 = 1,
		/// <summary>Sparse textures are supported at tier 2.</summary>
		Tier2 = 2,
	}

	/// <summary>Enumerates how a visibility test result is stored in the visibility result buffer.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	public enum MTLVisibilityResultType : long {
		/// <summary>The result is reset, so it overwrites the previous value in the buffer.</summary>
		Reset = 0,
		/// <summary>The result is added to the previous value in the buffer.</summary>
		Accumulate = 1,
	}

	/// <summary>Enumerates how a sampler combines the texels it reads.</summary>
	[Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0), TV (26, 0)]
	[Native]
	public enum MTLSamplerReductionMode : ulong {
		/// <summary>Returns the weighted average of the texels.</summary>
		WeightedAverage = 0,
		/// <summary>Returns the minimum of the texels.</summary>
		Minimum = 1,
		/// <summary>Returns the maximum of the texels.</summary>
		Maximum = 2,
	}

	/// <summary>Specifies how a compute pipeline relieves contention.</summary>
	[Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0), TV (27, 0)]
	[Native]
	public enum MTLContentionRelief : long {
		/// <summary>Lets Metal select the contention-relief behavior.</summary>
		Automatic = 0,
		/// <summary>Disables contention relief.</summary>
		None = 1,
	}

	/// <summary>Specifies the forward-progress behavior of a compute pipeline.</summary>
	[Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0), TV (27, 0)]
	[Native]
	public enum MTLForwardProgressUsage : long {
		/// <summary>Lets Metal select the forward-progress behavior.</summary>
		Automatic = 0,
		/// <summary>Uses weak forward progress.</summary>
		Weak = 1,
		/// <summary>Uses SIMD-group parallel forward progress.</summary>
		SimdGroupParallel = 2,
	}
}
