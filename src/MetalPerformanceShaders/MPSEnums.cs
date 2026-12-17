
using Metal;

namespace MetalPerformanceShaders {

	/// <summary>Enumerates ORable kernel options that improve performance in certain cases.</summary>
	[Introduced (PlatformName.MacCatalyst, 13, 0)]
	[Native] // NSUInteger
	[Flags] // NS_OPTIONS
	public enum MPSKernelOptions : ulong {
		/// <summary>Validate the kernel and use standard-precision types in calculations. Default.</summary>
		None = 0,
		/// <summary>Skip the argument checks that Metal Performance Shaders functions normally do. This saves a little CPU time, but invalid arguments can then cause undefined behavior.</summary>
		SkipApiValidation = 1 << 0,
		/// <summary>Allow the use of reduced-precision types in calculations.</summary>
		AllowReducedPrecision = 1 << 1,
		/// <summary>Process the data as a single tile, instead of letting the kernel split the work into multiple internal tiles. Use this option if you use your own tiling scheme.</summary>
		[MacCatalyst (13, 1)]
		DisableInternalTiling = 1 << 2,
		/// <summary>Make the encode methods push and pop debug groups on the command encoder. The debug group name is the kernel's <see cref="P:MetalPerformanceShaders.MPSKernel.Label" />, or the class name if there's no label.</summary>
		[MacCatalyst (13, 1)]
		InsertDebugGroups = 1 << 3,
		/// <summary>Write debug commentary and tuning advice to the standard error output. This option is on by default when the <c>MPS_LOG_INFO</c> environment variable is set.</summary>
		[MacCatalyst (13, 1)]
		Verbose = 1 << 4,
	}

	/// <summary>Enumerates shader behavior at the edges of regions and images.</summary>
	[Introduced (PlatformName.MacCatalyst, 13, 0)]
	[Native] // NSUInteger
	public enum MPSImageEdgeMode : ulong {
		/// <summary>Pixels outside the source image are set to zero. (The alpha channel is set to 0.0 for pixels with an alpha channel, and to 1.0 for those without.)</summary>
		Zero,
		/// <summary>Pixels outside the source image are clamped to the values of the nearest edge pixel.</summary>
		Clamp = 1,
		/// <summary>Pixels outside the source image are mirrored around the center of the nearest edge pixel, so the edge pixel isn't repeated. Only <see cref="T:MetalPerformanceShaders.MPSNNPad" /> supports this mode; other filters have undefined behavior.</summary>
		[MacCatalyst (13, 1)]
		Mirror,
		/// <summary>Pixels outside the source image are mirrored around the outer border of the nearest edge pixel, so the edge pixel is repeated. Only <see cref="T:MetalPerformanceShaders.MPSNNPad" /> supports this mode; other filters have undefined behavior.</summary>
		[MacCatalyst (13, 1)]
		MirrorWithEdge,
		/// <summary>Pixels outside the source image are set to a constant value defined by the filter. Only <see cref="T:MetalPerformanceShaders.MPSNNPad" /> supports this mode; other filters have undefined behavior.</summary>
		[MacCatalyst (13, 1)]
		Constant,
	}

	/// <summary>Enumerates values that indicate if and what kind of color premultiplication will be applied to color values.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPSAlphaType : ulong {
		/// <summary>Indicates that the image will not be premultiplied, and the alpha channel will not be guaranteed to be 1.</summary>
		NonPremultiplied = 0,
		/// <summary>Indicates that the alpha channel will be clamped to 1, even if it is not encoded in the source data.</summary>
		AlphaIsOne = 1,
		/// <summary>Indicates that the image will be premultiplied, and the alpha channel will not be guaranteed to be 1.</summary>
		Premultiplied = 2,
	}

	/// <summary>Enumerates the data types used by Metal Performance Shaders, such as floating point, integer, normalized and Boolean types.</summary>
	[Introduced (PlatformName.MacCatalyst, 13, 0)]
	public enum MPSDataType : uint { // uint32_t
		/// <summary>Indicates an invalid data type.</summary>
		Invalid = 0,

		/// <summary>Indicates floating point format data of any width.</summary>
		FloatBit = 0x10000000,
		/// <summary>Indicates 16-bit floating point (half-precision) format data.</summary>
		Float16 = FloatBit | 16,
		/// <summary>Indicates 32-bit floating point format data.</summary>
		Float32 = FloatBit | 32,
		/// <summary>Indicates a 4-bit floating-point format with a 2-bit exponent and a 1-bit mantissa.</summary>
		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		Float4E2M1 = FloatBit | 0x210000 | 4,
		/// <summary>Indicates an 8-bit floating-point format with a 4-bit exponent and a 3-bit mantissa.</summary>
		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		Float8E4M3 = FloatBit | 0x430000 | 8,
		/// <summary>Indicates an 8-bit floating-point format with a 5-bit exponent and a 2-bit mantissa.</summary>
		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		Float8E5M2 = FloatBit | 0x520000 | 8,
		/// <summary>Indicates an 8-bit floating-point format with an 8-bit exponent and no mantissa bits.</summary>
		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		Float8E8M0 = FloatBit | 0x800000 | 8,

		/// <summary>Indicates complex number data. This bit is combined with the floating point bit.</summary>
		[iOS (16, 2), MacCatalyst (16, 2), TV (16, 2)]
		ComplexBit = 0x01000000,
		/// <summary>Indicates complex numbers made of two 32-bit floating point values.</summary>
		[iOS (16, 2), MacCatalyst (16, 2), TV (16, 2)]
		ComplexFloat32 = FloatBit | ComplexBit | 64,
		/// <summary>Indicates complex numbers made of two 16-bit floating point values.</summary>
		[iOS (16, 2), MacCatalyst (16, 2), TV (16, 2)]
		ComplexFloat16 = FloatBit | ComplexBit | 32,
		/// <summary>Indicates complex numbers made of two 16-bit brain floating point (bfloat16) values.</summary>
		[iOS (26, 4), MacCatalyst (26, 4), TV (26, 4)]
		ComplexBFloat16 = AlternateEncodingBit | FloatBit | ComplexBit | 32,

		/// <summary>Indicates signed integer data.</summary>
		SignedBit = 0x20000000,
		/// <summary>Indicates signed 2-bit integer data.</summary>
		[TV (18, 4), Mac (15, 4), iOS (18, 4), MacCatalyst (18, 4)]
		Int2 = SignedBit | 2,
		/// <summary>Indicates signed 4-bit integer data.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		Int4 = SignedBit | 4,
		/// <summary>Indicates signed 8-bit integer data.</summary>
		Int8 = SignedBit | 8,
		/// <summary>Indicates signed 16-bit integer data.</summary>
		Int16 = SignedBit | 16,
		/// <summary>Indicates signed 32-bit integer data.</summary>
		Int32 = SignedBit | 32,
		/// <summary>Indicates signed 64-bit integer data.</summary>
		[iOS (14, 1)]
		[TV (14, 2)]
		[MacCatalyst (14, 1)]
		Int64 = SignedBit | 64,

		/// <summary>Indicates unsigned 2-bit integer data (not normalized).</summary>
		[TV (18, 4), Mac (15, 4), iOS (18, 4), MacCatalyst (18, 4)]
		UInt2 = 2,
		/// <summary>Indicates unsigned 4-bit integer data (not normalized).</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		UInt4 = 4,
		/// <summary>Indicates unsigned 8-bit integer data (not normalized).</summary>
		UInt8 = 8,
		/// <summary>Indicates unsigned 16-bit integer data (not normalized).</summary>
		UInt16 = 16,
		/// <summary>Indicates unsigned 32-bit integer data (not normalized).</summary>
		UInt32 = 32,
		/// <summary>Indicates unsigned 64-bit integer data (not normalized).</summary>
		[iOS (14, 1)]
		[TV (14, 2)]
		[MacCatalyst (14, 1)]
		UInt64 = 64,

		/// <summary>Indicates an alternate encoding of another data type, such as <see cref="F:MetalPerformanceShaders.MPSDataType.Bool" /> or <see cref="F:MetalPerformanceShaders.MPSDataType.BFloat16" />.</summary>
		[iOS (15, 0), MacCatalyst (15, 0), TV (15, 0)]
		AlternateEncodingBit = 0x80000000,
		/// <summary>Indicates Boolean data, stored in 8 bits.</summary>
		[iOS (15, 0), MacCatalyst (15, 0), TV (15, 0)]
		Bool = AlternateEncodingBit | 8,
		/// <summary>Indicates 16-bit brain floating point (bfloat16) data, with 1 sign bit, 8 exponent bits and 7 mantissa bits.</summary>
		[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
		BFloat16 = AlternateEncodingBit | Float16,

		/// <summary>Indicates normalized data: the stored value is divided by the maximum value of its type, so unsigned values are in the range [0, 1.0] and signed values are in the range [-1.0, 1.0] (the smallest signed value is treated as -1.0).</summary>
		[MacCatalyst (13, 1)]
		NormalizedBit = 0x40000000,
		/// <summary>Indicates an unsigned 1-bit normalized value.</summary>
		[MacCatalyst (13, 1)]
		Unorm1 = NormalizedBit | 1,
		/// <summary>Indicates an unsigned 8-bit normalized value.</summary>
		[MacCatalyst (13, 1)]
		Unorm8 = NormalizedBit | 8,
	}

	/// <summary>Enumerates whether a view of a data object should alias the original or be a copy, and what kind of memory it should use. Values can be combined.</summary>
	[Flags]
	[Native]
	[Introduced (PlatformName.MacCatalyst, 13, 0)]
	public enum MPSAliasingStrategy : ulong {
		/// <summary>The view aliases the original if possible, otherwise it's a copy.</summary>
		Default = 0x0,
		/// <summary>Doesn't matter whether the view aliases the original. This is the same as <see cref="F:MetalPerformanceShaders.MPSAliasingStrategy.Default" />.</summary>
		DontCare = Default,
		/// <summary>The view must alias the original. If it can't, no view is created.</summary>
		ShallAlias = 1uL << 0,
		/// <summary>The view must be a copy of the original.</summary>
		ShallNotAlias = 1uL << 1,
		/// <summary>Both <see cref="F:MetalPerformanceShaders.MPSAliasingStrategy.ShallAlias" /> and <see cref="F:MetalPerformanceShaders.MPSAliasingStrategy.ShallNotAlias" />. This combination is reserved.</summary>
		AliasingReserved = ShallAlias | ShallNotAlias,
		/// <summary>If the view isn't an alias, prefer temporary memory for it.</summary>
		PreferTemporaryMemory = 1uL << 2,
		/// <summary>If the view isn't an alias, prefer non-temporary memory for it.</summary>
		PreferNonTemporaryMemory = 1uL << 3,
	}

	/// <summary>Enumerates image channel descriptions.</summary>
	[Introduced (PlatformName.MacCatalyst, 13, 0)]
	[Native]
	public enum MPSImageFeatureChannelFormat : ulong {
		/// <summary>Indicates no format. Depending on the context, this means an invalid format, or any format (Metal Performance Shaders picks one).</summary>
		Invalid = 0,
		/// <summary>Indicates an unsigned 8-bit integer that encodes values in [0,1.0].</summary>
		Unorm8 = 1,
		/// <summary>Indicates an unsigned 16-bit integer that encodes values in [0,1.0].</summary>
		Unorm16 = 2,
		/// <summary>Indicates a half-precision floating point format.</summary>
		Float16 = 3,
		/// <summary>Indicates a single-precision floating point format.</summary>
		Float32 = 4,
		/// <summary>Reserved for future use.</summary>
		[MacCatalyst (13, 1)]
		Reserved0 = 5,

		//Count, // must always be last, and because of this it will cause breaking changes.
	}

	/// <summary>Enumerates the statuses a matrix decomposition can return.</summary>
	[Introduced (PlatformName.MacCatalyst, 13, 0)]
	public enum MPSMatrixDecompositionStatus {
		/// <summary>The decomposition succeeded.</summary>
		Success = 0,
		/// <summary>The decomposition couldn't be completed.</summary>
		Failure = -1,
		/// <summary>The resulting decomposition can't be used to solve a system of equations.</summary>
		Singular = -2,
		/// <summary>A pivot value that isn't positive was calculated, so the matrix isn't positive definite.</summary>
		NonPositiveDefinite = -3,
	}

	/// <summary>Enumerates the distributions of random matrix values.</summary>
	[Introduced (PlatformName.MacCatalyst, 13, 0)]
	[Flags]
	[Native]
	public enum MPSMatrixRandomDistribution : ulong {
		/// <summary>The default distribution.</summary>
		Default = 0x1,
		/// <summary>A uniform distribution.</summary>
		Uniform = 0x2,
		/// <summary>A normal distribution.</summary>
		[iOS (14, 0), TV (14, 0)]
		[Introduced (PlatformName.MacCatalyst, 14, 0)]
		Normal = Default | Uniform,
	}

	/// <summary>Enumerates the propagation direction in a layer in a recurrent neural net.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPSRnnSequenceDirection : ulong {
		/// <summary>The input sequence is processed from the first element to the last.</summary>
		Forward = 0,
		/// <summary>The input sequence is processed from the last element to the first.</summary>
		Backward,
	}

	/// <summary>Enumerates how input matrices or images should be combined in a recurrent neural net.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPSRnnBidirectionalCombineMode : ulong {
		/// <summary>The two sequences are kept separate.</summary>
		None = 0,
		/// <summary>The two sequences are added together into a single output.</summary>
		Add,
		/// <summary>The two sequences are concatenated along the feature channels into a single output.</summary>
		Concatenate,
	}

	/// <summary>Enumerates the available activation functions of a neuron.</summary>
	[MacCatalyst (13, 1)]
	public enum MPSCnnNeuronType {
		/// <summary>No activation: <c>f(x) = x</c>.</summary>
		None = 0,
		/// <summary>A rectified linear unit: <c>f(x) = x &gt;= 0 ? x : a * x</c>.</summary>
		ReLU,
		/// <summary>A linear function: <c>f(x) = a * x + b</c>.</summary>
		Linear,
		/// <summary>A sigmoid function: <c>f(x) = 1 / (1 + e^-x)</c>.</summary>
		Sigmoid,
		/// <summary>A hard sigmoid function: <c>f(x) = clamp((x * a) + b, 0, 1)</c>.</summary>
		HardSigmoid,
		/// <summary>A hyperbolic tangent function: <c>f(x) = a * tanh(b * x)</c>.</summary>
		TanH,
		/// <summary>An absolute value function: <c>f(x) = fabs(x)</c>.</summary>
		Absolute,
		/// <summary>A softplus function: <c>f(x) = a * log(1 + e^(b * x))</c>.</summary>
		SoftPlus,
		/// <summary>A softsign function: <c>f(x) = x / (1 + abs(x))</c>.</summary>
		SoftSign,
		/// <summary>An exponential linear unit: <c>f(x) = x &gt;= 0 ? x : a * (exp(x) - 1)</c>.</summary>
		Elu,
		/// <summary>A parametric rectified linear unit: the same as <see cref="F:MetalPerformanceShaders.MPSCnnNeuronType.ReLU" />, except that <c>a</c> is specified per feature channel.</summary>
		PReLU,
		/// <summary>A clamped rectified linear unit: <c>f(x) = min((x &gt;= 0 ? x : a * x), b)</c>.</summary>
		ReLun,
		/// <summary>A power function: <c>f(x) = (a * x + b) ^ c</c>.</summary>
		[MacCatalyst (13, 1)]
		Power,
		/// <summary>An exponential function: <c>f(x) = c ^ (a * x + b)</c>. If <c>c</c> is -1, the base is <c>e</c> instead.</summary>
		[MacCatalyst (13, 1)]
		Exponential,
		/// <summary>A logarithm function with base <c>c</c>: <c>f(x) = log_c(a * x + b)</c>. If <c>c</c> is -1, the base is <c>e</c> instead.</summary>
		[MacCatalyst (13, 1)]
		Logarithm,
		/// <summary>A Gaussian error linear unit: <c>f(x) = (1.0 + erf(x * sqrt(0.5))) * 0.5 * x</c>.</summary>
		[MacCatalyst (13, 1)]
		GeLU,
	}

	/// <summary>Flagging enumeration for options available to binary convolution kernels.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	[Flags]
	public enum MPSCnnBinaryConvolutionFlags : ulong {
		/// <summary>Use the default binary convolution options.</summary>
		None = 0,
		/// <summary>Scale the binary convolution result with the beta image, as described in <see cref="T:MetalPerformanceShaders.MPSCnnBinaryConvolution" />.</summary>
		UseBetaScaling = 1 << 0,
	}

	/// <summary>Enumerates the operation used in a binary convolution.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPSCnnBinaryConvolutionType : ulong {
		/// <summary>A normal convolution, except that the weights are binary values.</summary>
		BinaryWeights = 0,
		/// <summary>Binarize the input image, and use the XNOR operation to perform the convolution.</summary>
		Xnor,
		/// <summary>Binarize the input image, and use the AND operation to perform the convolution.</summary>
		And,
	}

	/// <summary>Options for how a neural network graph will pad results.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPSNNPaddingMethod : ulong {
		/// <summary>Extra padding pixels are distributed as evenly as possible to all sides.</summary>
		AlignCentered = 0,
		/// <summary>Extra padding pixels are added to the top and left sides.</summary>
		AlignTopLeft = 1,
		/// <summary>Extra padding pixels are added to the bottom and right sides.</summary>
		AlignBottomRight = 2,
		/// <summary>Reserved. Where the extra padding pixels go isn't defined. This value is also the mask for the alignment bits.</summary>
		AlignReserved = 3,
		/// <summary>If the padding can't be split evenly, the leftover padding is added to the top and left sides.</summary>
		AddRemainderToTopLeft = 0 << 2,
		/// <summary>If the padding can't be split evenly, the leftover padding is added to the top and right sides.</summary>
		AddRemainderToTopRight = 1 << 2,
		/// <summary>If the padding can't be split evenly, the leftover padding is added to the bottom and left sides.</summary>
		AddRemainderToBottomLeft = 2 << 2,
		/// <summary>If the padding can't be split evenly, the leftover padding is added to the bottom and right sides. This value is also the mask for the remainder bits.</summary>
		AddRemainderToBottomRight = 3 << 2,
		/// <summary>The result is the largest image for which all the source pixels that are read are inside the source image. This produces the smallest result image.</summary>
		SizeValidOnly = 0,
		/// <summary>The result is the same size as the source image (before strides are applied).</summary>
		SizeSame = 1 << 4,
		/// <summary>The result is the largest image for which any of the source pixels that are read is inside the source image.</summary>
		SizeFull = 2 << 4,
		/// <summary>Reserved.</summary>
		SizeReserved = 3 << 4,
		/// <summary>Indicates that a <see cref="F:MetalPerformanceShaders.MPSNNPaddingMethod.Custom" /> padding policy only changes the image descriptor (and not the image dimensions or the kernel properties), so the graph can still fuse the nodes that produce and consume the image.</summary>
		CustomWhitelistForNodeFusion = (1 << 13),
		/// <summary>Calculate the padding and the offset with the padding policy's <c>GetDestinationImageDescriptor</c> method.</summary>
		Custom = (1 << 14),
		/// <summary>The mask for the size bits.</summary>
		SizeMask = 2032,
		/// <summary>Exclude the area beyond the padding from the filter area when calculating normalization factors, to emulate how Caffe does average pooling. Only pooling filters support this option.</summary>
		ExcludeEdges = (1 << 15),
	}

	/// <summary>Enumerates the orders in which image data is laid out in a buffer.</summary>
	[Introduced (PlatformName.MacCatalyst, 13, 0)]
	[Native]
	public enum MPSDataLayout : ulong {
		/// <summary>The data is ordered as [image][height][width][feature channels].</summary>
		HeightPerWidthPerFeatureChannels = 0,
		/// <summary>The data is ordered as [image][feature channels][height][width].</summary>
		FeatureChannelsPerHeightPerWidth = 1,
	}

	/// <summary>Enumerates the types of Metal resources an <see cref="T:MetalPerformanceShaders.MPSState" /> can hold.</summary>
	[Introduced (PlatformName.MacCatalyst, 13, 0)]
	[Native]
	public enum MPSStateResourceType : ulong {
		/// <summary>No resource.</summary>
		None = 0,
		/// <summary>A Metal buffer.</summary>
		Buffer = 1,
		/// <summary>A Metal texture.</summary>
		Texture = 2,
	}

	/// <summary>Enumerates the kinds of intersections a ray intersector searches for.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPSIntersectionType : ulong {
		/// <summary>Find the intersection closest to the ray's origin. This can be slower than <see cref="F:MetalPerformanceShaders.MPSIntersectionType.Any" />, but works well for primary visibility rays.</summary>
		Nearest = 0,
		/// <summary>Find any intersection along the ray. This can be faster than <see cref="F:MetalPerformanceShaders.MPSIntersectionType.Nearest" />, and works well for shadow and occlusion rays.</summary>
		Any = 1,
	}

	/// <summary>Enumerates the types of ray and triangle intersection tests.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPSTriangleIntersectionTestType : ulong {
		/// <summary>The default test.</summary>
		Default = 0,
		/// <summary>A watertight test, which avoids gaps along shared triangle edges (shared vertices can still have gaps). This test can be slower than <see cref="F:MetalPerformanceShaders.MPSTriangleIntersectionTestType.Default" />.</summary>
		Watertight = 1,
	}

	/// <summary>Enumerates the types of ray and bounding box intersection tests.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPSBoundingBoxIntersectionTestType : ulong {
		/// <summary>The default test, which is the same as <see cref="F:MetalPerformanceShaders.MPSBoundingBoxIntersectionTestType.AxisAligned" />.</summary>
		Default = 0,
		/// <summary>A test that handles axis-aligned rays correctly, but can be slower.</summary>
		AxisAligned = 1,
		/// <summary>A faster test that can miss intersections for axis-aligned rays. This value is deprecated.</summary>
		[MacCatalyst (13, 1)]
		Fast = 2,
	}

	/// <summary>Enumerates the ray mask options of a ray intersector. Values can be combined.</summary>
	[MacCatalyst (13, 1)]
	[Flags]
	[Native]
	public enum MPSRayMaskOptions : ulong {
		/// <summary>Disable primitive and instance masks.</summary>
		None = 0,
		/// <summary>Enable primitive masks.</summary>
		Primitive = 1,
		/// <summary>Enable instance masks.</summary>
		Instance = 2,
	}

	/// <summary>Enumerates the data layouts of a ray.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPSRayDataType : ulong {
		/// <summary>The origin and the direction.</summary>
		OriginDirection = 0,
		/// <summary>The origin, the minimum distance, the direction and the maximum distance.</summary>
		OriginMinDistanceDirectionMaxDistance = 1,
		/// <summary>The origin, the mask, the direction and the maximum distance.</summary>
		OriginMaskDirectionMaxDistance = 2,
		/// <summary>The origin and the direction, stored as packed values.</summary>
		[MacCatalyst (13, 1)]
		PackedOriginDirection = 3,
	}

	/// <summary>Enumerates the data an intersection test returns for each intersection.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPSIntersectionDataType : ulong {
		/// <summary>The distance to the intersection.</summary>
		Distance = 0,
		/// <summary>The distance and the index of the primitive.</summary>
		PrimitiveIndex = 1,
		/// <summary>The distance, the primitive index and the barycentric coordinates.</summary>
		PrimitiveIndexCoordinates = 2,
		/// <summary>The distance, the primitive index and the instance index.</summary>
		PrimitiveIndexInstanceIndex = 3,
		/// <summary>The distance, the primitive index, the instance index and the barycentric coordinates.</summary>
		PrimitiveIndexInstanceIndexCoordinates = 4,

		/// <summary>The distance, the primitive index and the buffer index.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
		PrimitiveIndexBufferIndex = 5,

		/// <summary>The distance, the primitive index, the buffer index and the barycentric coordinates.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
		PrimitiveIndexBufferIndexCoordinates = 6,

		/// <summary>The distance, the primitive index, the buffer index and the instance index.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
		PrimitiveIndexBufferIndexInstanceIndex = 7,

		/// <summary>The distance, the primitive index, the buffer index, the instance index and the barycentric coordinates.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
		PrimitiveIndexBufferIndexInstanceIndexCoordinates = 8,
	}

	/// <summary>Enumerates the types of instance transformations in an instance acceleration structure.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPSTransformType : ulong {
		/// <summary>Each instance transformation is a 4x4 column-major matrix of 32-bit floating point values.</summary>
		Float4x4 = 0,
		/// <summary>All instances use the identity transformation (no transformation). Use this to combine multiple polygon acceleration structures without the cost of transforming instances.</summary>
		Identity = 1,
	}

	/// <summary>Enumerates the usage options of an acceleration structure. Values can be combined.</summary>
	[MacCatalyst (13, 1)]
	[Flags]
	[Native]
	public enum MPSAccelerationStructureUsage : ulong {
		/// <summary>No usage options.</summary>
		None = 0,
		/// <summary>The acceleration structure can be refit when the geometry changes.</summary>
		Refit = 1,
		/// <summary>The acceleration structure is expected to be rebuilt frequently.</summary>
		FrequentRebuild = 2,
		/// <summary>Prefer building the acceleration structure on the GPU.</summary>
		[MacCatalyst (13, 1)]
		PreferGpuBuild = 4,
		/// <summary>Prefer building the acceleration structure on the CPU.</summary>
		[MacCatalyst (13, 1)]
		PreferCpuBuild = 8,
	}

	/// <summary>Enumerates the build states of an acceleration structure.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPSAccelerationStructureStatus : ulong {
		/// <summary>The acceleration structure hasn't been built yet.</summary>
		Unbuilt = 0,
		/// <summary>The acceleration structure has finished building.</summary>
		Built = 1,
	}

	/// <summary>Enumerates the quantization schemes for convolution weights. The same scheme is used to convert the weights back to 16-bit floating point values.</summary>
	[MacCatalyst (13, 1)]
	public enum MPSCnnWeightsQuantizationType : uint {
		/// <summary>No quantization: the weights are 16-bit or 32-bit floating point values.</summary>
		None = 0,
		/// <summary>Linear quantization: the range of the weights is divided into 2^b bins, where b is the bit depth of the quantized weights.</summary>
		Linear = 1,
		/// <summary>A lookup table with 2^b entries maps each b-bit quantized weight to a floating point value.</summary>
		LookupTable = 2,
	}

	/// <summary>Enumerates the gradients a convolution gradient kernel computes. Values can be combined.</summary>
	[Flags]
	[Native]
	[MacCatalyst (13, 1)]
	public enum MPSCnnConvolutionGradientOption : ulong {
		/// <summary>Compute the gradient with respect to the input data.</summary>
		GradientWithData = 0x1,
		/// <summary>Compute the gradient with respect to the weights and biases.</summary>
		GradientWithWeightsAndBias = 0x2,
		/// <summary>Compute both gradients.</summary>
		All = GradientWithData | GradientWithWeightsAndBias,
	}

	/// <summary>Specifies the comparison an <see cref="T:MetalPerformanceShaders.MPSNNCompare" /> kernel performs. Use one value at a time.</summary>
	// The native header uses NS_OPTIONS, but these are mutually exclusive comparisons.
	[Native]
	[MacCatalyst (13, 1)]
	public enum MPSNNComparisonType : ulong {
		/// <summary>Tests whether the values are equal. Two values are equal if the absolute value of their difference is less than or equal to the kernel's threshold.</summary>
		Equal,
		/// <summary>Tests whether the values aren't equal.</summary>
		NotEqual,
		/// <summary>Tests whether the value in the primary source is less than the value in the secondary source.</summary>
		Less,
		/// <summary>Tests whether the value in the primary source is less than or equal to the value in the secondary source.</summary>
		LessOrEqual,
		/// <summary>Tests whether the value in the primary source is greater than the value in the secondary source.</summary>
		Greater,
		/// <summary>Tests whether the value in the primary source is greater than or equal to the value in the secondary source.</summary>
		GreaterOrEqual,
	}

	/// <summary>Enumerates the loss functions supported by the loss filters.</summary>
	[Introduced (PlatformName.MacCatalyst, 13, 0)]
	public enum MPSCnnLossType : uint {
		/// <summary>The mean absolute error.</summary>
		MeanAbsoluteError = 0,
		/// <summary>The mean squared error.</summary>
		MeanSquaredError,
		/// <summary>The softmax cross entropy.</summary>
		SoftMaxCrossEntropy,
		/// <summary>The sigmoid cross entropy.</summary>
		SigmoidCrossEntropy,
		/// <summary>The categorical cross entropy.</summary>
		CategoricalCrossEntropy,
		/// <summary>The hinge loss.</summary>
		Hinge,
		/// <summary>The Huber loss.</summary>
		Huber,
		/// <summary>The cosine distance.</summary>
		CosineDistance,
		/// <summary>The log loss.</summary>
		Log,
		/// <summary>The Kullback-Leibler divergence.</summary>
		KullbackLeiblerDivergence,
		//Count, // must always be last, and because of this it will cause breaking changes.
	}

	/// <summary>Enumerates how loss filters reduce the loss values to the final result.</summary>
	[Introduced (PlatformName.MacCatalyst, 13, 0)]
	public enum MPSCnnReductionType {
		/// <summary>No reduction.</summary>
		None = 0,
		/// <summary>The sum of the values.</summary>
		Sum,
		/// <summary>The mean of the values.</summary>
		Mean,
		/// <summary>The sum of the values, divided by the number of non-zero weights.</summary>
		SumByNonZeroWeights,
		//Count, // must always be last, and because of this it will cause breaking changes.
	}

	/// <summary>Enumerates the precisions of the accumulator used by convolution kernels.</summary>
	[Flags]
	[Native]
	[MacCatalyst (13, 1)]
	public enum MPSNNConvolutionAccumulatorPrecisionOption : ulong {
		/// <summary>Use a half-precision (16-bit) floating point accumulator.</summary>
		Half = 0x0,
		/// <summary>Use a single-precision (32-bit) floating point accumulator. Use this option if the rounding errors of a half-precision accumulator affect the accuracy of the network too much.</summary>
		Float = 1uL << 0,
	}

	/// <summary>Enumerates how batch normalization gets its statistics (mean and variance).</summary>
	[Flags]
	[Native]
	[MacCatalyst (13, 1)]
	public enum MPSCnnBatchNormalizationFlags : ulong {
		/// <summary>The default settings.</summary>
		Default = 0x0,
		/// <summary>Calculate the statistics if another node consumes the gradient node (when training); otherwise use the values from the data source. This is the default.</summary>
		CalculateStatisticsAutomatic = Default,
		/// <summary>Always calculate the statistics.</summary>
		CalculateStatisticsAlways = 0x1,
		/// <summary>Never calculate the statistics; use the predefined values from the data source instead.</summary>
		CalculateStatisticsNever = 0x2,
		/// <summary>The mask for the statistics calculation bits.</summary>
		CalculateStatisticsMask = 0x3,
	}

	/// <summary>Enumerates the regularization functions an optimizer can apply to keep the weights from getting too big.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MPSNNRegularizationType : ulong {
		/// <summary>No regularization.</summary>
		None = 0,
		/// <summary>L1 regularization, which penalizes the absolute values of the weights.</summary>
		L1 = 1,
		/// <summary>L2 regularization, which penalizes the squared values of the weights.</summary>
		L2 = 2,
	}

	/// <summary>Enumerates when and where trainable graph nodes update their parameters, such as convolution weights.</summary>
	[MacCatalyst (13, 1)]
	[Flags]
	[Native]
	public enum MPSNNTrainingStyle : ulong {
		/// <summary>Don't train the node, for example for transfer learning.</summary>
		None = 0x0,
		/// <summary>The weight update pass is called in a command buffer completion handler, with a <see langword="null" /> command buffer.</summary>
		Cpu = 0x1,
		/// <summary>The weight update pass is called right after the gradient pass is encoded, with a non-<see langword="null" /> command buffer.</summary>
		Gpu = 0x2,
	}

	/// <summary>Enumerates the weight matrices of a trainable recurrent neural network layer, used to copy them into or out of the layer.</summary>
	[Native]
	[MacCatalyst (13, 1)]
	public enum MPSRnnMatrixId : ulong {
		/// <summary>The input weights of a single-gate RNN layer.</summary>
		SingleGateInputWeights = 0,
		/// <summary>The recurrent weights of a single-gate RNN layer.</summary>
		SingleGateRecurrentWeights,
		/// <summary>The bias terms of a single-gate RNN layer.</summary>
		SingleGateBiasTerms,
		/// <summary>The input weights of the input gate of an LSTM layer.</summary>
		LstmInputGateInputWeights,
		/// <summary>The recurrent weights of the input gate of an LSTM layer.</summary>
		LstmInputGateRecurrentWeights,
		/// <summary>The memory (peephole) weights of the input gate of an LSTM layer.</summary>
		LstmInputGateMemoryWeights,
		/// <summary>The bias terms of the input gate of an LSTM layer.</summary>
		LstmInputGateBiasTerms,
		/// <summary>The input weights of the forget gate of an LSTM layer.</summary>
		LstmForgetGateInputWeights,
		/// <summary>The recurrent weights of the forget gate of an LSTM layer.</summary>
		LstmForgetGateRecurrentWeights,
		/// <summary>The memory (peephole) weights of the forget gate of an LSTM layer.</summary>
		LstmForgetGateMemoryWeights,
		/// <summary>The bias terms of the forget gate of an LSTM layer.</summary>
		LstmForgetGateBiasTerms,
		/// <summary>The input weights of the memory (cell) gate of an LSTM layer.</summary>
		LstmMemoryGateInputWeights,
		/// <summary>The recurrent weights of the memory (cell) gate of an LSTM layer.</summary>
		LstmMemoryGateRecurrentWeights,
		/// <summary>The memory (peephole) weights of the memory (cell) gate of an LSTM layer.</summary>
		LstmMemoryGateMemoryWeights,
		/// <summary>The bias terms of the memory (cell) gate of an LSTM layer.</summary>
		LstmMemoryGateBiasTerms,
		/// <summary>The input weights of the output gate of an LSTM layer.</summary>
		LstmOutputGateInputWeights,
		/// <summary>The recurrent weights of the output gate of an LSTM layer.</summary>
		LstmOutputGateRecurrentWeights,
		/// <summary>The memory (peephole) weights of the output gate of an LSTM layer.</summary>
		LstmOutputGateMemoryWeights,
		/// <summary>The bias terms of the output gate of an LSTM layer.</summary>
		LstmOutputGateBiasTerms,
		/// <summary>The input weights of the input gate of a GRU layer.</summary>
		GruInputGateInputWeights,
		/// <summary>The recurrent weights of the input gate of a GRU layer.</summary>
		GruInputGateRecurrentWeights,
		/// <summary>The bias terms of the input gate of a GRU layer.</summary>
		GruInputGateBiasTerms,
		/// <summary>The input weights of the recurrent gate of a GRU layer.</summary>
		GruRecurrentGateInputWeights,
		/// <summary>The recurrent weights of the recurrent gate of a GRU layer.</summary>
		GruRecurrentGateRecurrentWeights,
		/// <summary>The bias terms of the recurrent gate of a GRU layer.</summary>
		GruRecurrentGateBiasTerms,
		/// <summary>The input weights of the output gate of a GRU layer.</summary>
		GruOutputGateInputWeights,
		/// <summary>The recurrent weights of the output gate of a GRU layer.</summary>
		GruOutputGateRecurrentWeights,
		/// <summary>The weights from the input gate to the output gate of a GRU layer, which can be used to implement a minimal gated unit.</summary>
		GruOutputGateInputGateWeights,
		/// <summary>The bias terms of the output gate of a GRU layer.</summary>
		GruOutputGateBiasTerms,
		//Count, // must always be last, and because of this it will cause breaking changes.
	}

	/// <summary>Enumerates the indices used by custom kernels for buffers and textures.</summary>
	[Introduced (PlatformName.MacCatalyst, 13, 0)]
	public enum MPSCustomKernelIndex : uint {
		/// <summary>The index of the destination.</summary>
		DestIndex = 0,
		/// <summary>The index of the first source.</summary>
		Src0Index = 0,
		/// <summary>The index of the second source.</summary>
		Src1Index = 1,
		/// <summary>The index of the third source.</summary>
		Src2Index = 2,
		/// <summary>The index of the fourth source.</summary>
		Src3Index = 3,
		/// <summary>The index of the fifth source.</summary>
		Src4Index = 4,
		/// <summary>The index of the user data.</summary>
		UserDataIndex = 30,
	}

	/// <summary>Enumerates the texture types and related masks used by image kernels.</summary>
	[Introduced (PlatformName.MacCatalyst, 13, 0)]
	public enum MPSImageType : uint {
		/// <summary>A 2D texture.</summary>
		Type2d = 0,
		/// <summary>A 2D texture array.</summary>
		Type2dArray = 1,
		/// <summary>A batch of 2D textures.</summary>
		Array2d = 2,
		/// <summary>A batch of 2D texture arrays.</summary>
		Array2dArray = 3,

		/// <summary>The mask for the array bit.</summary>
		ArrayMask = 1,
		/// <summary>The mask for the batch bit.</summary>
		BatchMask = 2,
		/// <summary>The mask for the texture type bits.</summary>
		TypeMask = 3,
		/// <summary>The texture has no alpha channel.</summary>
		NoAlpha = 4,
		/// <summary>The mask for the texel format bits.</summary>
		TexelFormatMask = 56,
		/// <summary>The shift of the texel format bits.</summary>
		TexelFormatShift = 3,
		/// <summary>The standard texel format.</summary>
		TexelFormatStandard = 0u << (int) TexelFormatShift,
		/// <summary>The 8-bit unsigned normalized texel format.</summary>
		TexelFormatUnorm8 = 1u << (int) TexelFormatShift,
		/// <summary>The 16-bit floating point texel format.</summary>
		TexelFormatFloat16 = 2u << (int) TexelFormatShift,
		/// <summary>The 16-bit brain floating point (bfloat16) texel format.</summary>
		TexelFormatBFloat16 = 3u << (int) TexelFormatShift,
		/// <summary>The number of bits used to describe one texture type.</summary>
		BitCount = 6,
		/// <summary>The mask for one texture type, including its flags.</summary>
		Mask = (1u << (int) BitCount) - 1,
		/// <summary>A 2D texture without an alpha channel.</summary>
		Type2dNoAlpha = Type2d | NoAlpha,
		/// <summary>A 2D texture array without an alpha channel.</summary>
		Type2dArrayNoAlpha = Type2dArray | NoAlpha,
		/// <summary>A batch of 2D textures without an alpha channel.</summary>
		Array2dNoAlpha = Type2d | BatchMask | NoAlpha,
		/// <summary>A batch of 2D texture arrays without an alpha channel.</summary>
		Array2dArrayNoAlpha = Type2dArray | BatchMask | NoAlpha,

		/// <summary>The texture type of the destination.</summary>
		DestTextureType = (MPSConstants.FunctionConstantIndex >> (int) (0 * BitCount)) & Mask,
		/// <summary>The texture type of the first source.</summary>
		Src0TextureType = (MPSConstants.FunctionConstantIndex >> (int) (0 * BitCount)) & Mask,
		/// <summary>The texture type of the second source.</summary>
		Src1TextureType = (MPSConstants.FunctionConstantIndex >> (int) (1 * BitCount)) & Mask,
		/// <summary>The texture type of the third source.</summary>
		Src2TextureType = (MPSConstants.FunctionConstantIndex >> (int) (2 * BitCount)) & Mask,
		/// <summary>The texture type of the fourth source.</summary>
		Src3TextureType = (MPSConstants.FunctionConstantIndex >> (int) (3 * BitCount)) & Mask,
		/// <summary>The texture type of the fifth source.</summary>
		Src4TextureType = (MPSConstants.FunctionConstantIndex >> (int) (4 * BitCount)) & Mask,
	}

	/// <summary>Enumerates the options for choosing a Metal device. Values can be combined.</summary>
	[Flags]
	[Native]
	[Introduced (PlatformName.MacCatalyst, 13, 0)]
	public enum MPSDeviceOptions : ulong {
		/// <summary>The default device options.</summary>
		Default = 0x0,
		/// <summary>Prefer a low-power device.</summary>
		LowPower = 0x1,
		/// <summary>Skip removable devices.</summary>
		SkipRemovable = 0x2,
	}

	/// <summary>Specifies options for building a color conversion function.</summary>
	[iOS (27, 0), TV (27, 0), Mac (27, 0), MacCatalyst (27, 0)]
	[Flags]
	public enum MPSFColorConversionOptions : ulong {
		/// <summary>Uses no additional options.</summary>
		None = 0,
		/// <summary>Uses the default intermediate precision.</summary>
		PrecisionDefault = None,
		/// <summary>Uses signed normalized 8-bit intermediate precision.</summary>
		PrecisionSnorm8 = 7,
		/// <summary>Uses unsigned normalized 8-bit intermediate precision.</summary>
		PrecisionUnorm8 = 8,
		/// <summary>Uses signed normalized 16-bit intermediate precision.</summary>
		PrecisionSnorm16 = 15,
		/// <summary>Uses unsigned normalized 16-bit intermediate precision.</summary>
		PrecisionUnorm16 = 16,
		/// <summary>Uses 16-bit floating-point intermediate precision.</summary>
		PrecisionFloat16 = 11,
		/// <summary>Uses 32-bit floating-point intermediate precision.</summary>
		PrecisionFloat32 = 24,
		/// <summary>The mask for the intermediate precision bits.</summary>
		PrecisionMask = 0x3f,
		/// <summary>Replicates grayscale output across the RGB color channels.</summary>
		ReturnGrayscaleAsRgb = 0x100,
		/// <summary>Enables verbose logging while building the conversion.</summary>
		VerboseLogging = 0x200,
	}
}
