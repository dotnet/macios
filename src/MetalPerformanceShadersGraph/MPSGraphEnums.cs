
using Metal;

namespace MetalPerformanceShadersGraph {
	/// <summary>Enumerates the options for executing a graph.</summary>
	[Flags]
	public enum MPSGraphOptions : ulong {
		/// <summary>No options.</summary>
		None = 0,
		/// <summary>Synchronizes the results to the CPU at the end of the execution, if running on a discrete GPU.</summary>
		SynchronizeResults = 1,
		/// <summary>Enables verbose output.</summary>
		Verbose = 2,
		/// <summary>The default options, which are the same as <see cref="MPSGraphOptions.SynchronizeResults" />.</summary>
		Default = SynchronizeResults,
	}

	/// <summary>Enumerates the layouts of tensor data, named after the order of the dimensions (N is the batch, C the channels, H the height, W the width, D the depth, O the output channels and I the input channels).</summary>
	[Native]
	public enum MPSGraphTensorNamedDataLayout : ulong {
		/// <summary>Batch, channels, height, width.</summary>
		Nchw = 0,
		/// <summary>Batch, height, width, channels.</summary>
		Nhwc = 1,
		/// <summary>Output channels, input channels, height, width.</summary>
		Oihw = 2,
		/// <summary>Height, width, input channels, output channels.</summary>
		Hwio = 3,
		/// <summary>Channels, height, width.</summary>
		Chw = 4,
		/// <summary>Height, width, channels.</summary>
		Hwc = 5,
		/// <summary>Height, width.</summary>
		Hw = 6,
		/// <summary>Batch, channels, depth, height, width.</summary>
		[iOS (16, 3), TV (16, 3), MacCatalyst (16, 3)]
		Ncdhw = 7,
		/// <summary>Batch, depth, height, width, channels.</summary>
		[iOS (16, 3), TV (16, 3), MacCatalyst (16, 3)]
		Ndhwc = 8,
		/// <summary>Output channels, input channels, depth, height, width.</summary>
		[iOS (16, 3), TV (16, 3), MacCatalyst (16, 3)]
		Oidhw = 9,
		/// <summary>Depth, height, width, input channels, output channels.</summary>
		[iOS (16, 3), TV (16, 3), MacCatalyst (16, 3)]
		Dhwio = 10,
	}

	/// <summary>Enumerates how the padding of a convolution or pooling operation is determined.</summary>
	[Native]
	public enum MPSGraphPaddingStyle : ulong {
		/// <summary>The padding values are given explicitly.</summary>
		Explicit = 0,
		/// <summary>No padding is added.</summary>
		Valid = 1,
		/// <summary>Padding is added so the output size is the input size divided by the stride, rounded up.</summary>
		Same = 2,
		/// <summary>The padding values are given explicitly, with an offset.</summary>
		ExplicitOffset = 3,
		/// <summary>Like <see cref="MPSGraphPaddingStyle.Same" />, but any extra padding is added at the beginning (the ONNX SAME_LOWER behavior).</summary>
		[iOS (16, 0), TV (16, 0), MacCatalyst (16, 0)]
		OnnxSameLower = 4,
	}

	/// <summary>Enumerates how a tensor is padded.</summary>
	[Native]
	public enum MPSGraphPaddingMode : long {
		/// <summary>Pads with a constant value.</summary>
		Constant = 0,
		/// <summary>Pads with the values reflected around the edge, without repeating the edge values.</summary>
		Reflect = 1,
		/// <summary>Pads with the values mirrored around the edge, including the edge values.</summary>
		Symmetric = 2,
		/// <summary>Pads by repeating the edge values.</summary>
		ClampToEdge = 3,
		/// <summary>Pads with zeros.</summary>
		Zero = 4,
		/// <summary>Pads by repeating the tensor periodically.</summary>
		Periodic = 5,
		/// <summary>Pads by repeating the tensor periodically, with the sign of the values flipped.</summary>
		AntiPeriodic = 6,
	}

	/// <summary>Enumerates the reduction operations.</summary>
	[Native]
	public enum MPSGraphReductionMode : ulong {
		/// <summary>The minimum value.</summary>
		Min = 0,
		/// <summary>The maximum value.</summary>
		Max = 1,
		/// <summary>The sum of the values.</summary>
		Sum = 2,
		/// <summary>The product of the values.</summary>
		Product = 3,
		/// <summary>The index of the minimum value.</summary>
		ArgumentMin = 4,
		/// <summary>The index of the maximum value.</summary>
		ArgumentMax = 5,
	}

	/// <summary>Enumerates the interpolation modes used when resizing a tensor.</summary>
	[Native]
	public enum MPSGraphResizeMode : ulong {
		/// <summary>Nearest-neighbor interpolation.</summary>
		Nearest = 0,
		/// <summary>Bilinear interpolation.</summary>
		Bilinear = 1,
	}

	/// <summary>Enumerates how scattered values are combined with the existing values.</summary>
	[Native]
	public enum MPSGraphScatterMode : long {
		/// <summary>Adds the values.</summary>
		Add = 0,
		/// <summary>Subtracts the values.</summary>
		Sub = 1,
		/// <summary>Multiplies the values.</summary>
		Mul = 2,
		/// <summary>Divides the values.</summary>
		Div = 3,
		/// <summary>Keeps the minimum of the values.</summary>
		Min = 4,
		/// <summary>Keeps the maximum of the values.</summary>
		Max = 5,
		/// <summary>Replaces the existing values.</summary>
		Set = 6,
	}

	/// <summary>Enumerates the types of devices a graph can run on.</summary>
	public enum MPSGraphDeviceType : uint {
		/// <summary>A Metal device.</summary>
		Metal = 0,
	}

	/// <summary>Enumerates how the values of a loss are reduced to a result.</summary>
	public enum MPSGraphLossReductionType : ulong {
		/// <summary>The loss isn't reduced; it's returned for each element.</summary>
		Axis = 0,
		/// <summary>The losses are added together.</summary>
		Sum = 1,
		/// <summary>The mean of the losses is returned.</summary>
		Mean = 2,
	}

	// For COO, indexTensor0 is x index and indexTensor1 is y index
	// For CSC, indexTensor0 and indexTensor1 correspond to rowIndex and colStarts respectively.
	// For CSR, indexTensor0 and indexTensor1 correspond to colIndex and rowStarts respectively.
	/// <summary>Enumerates the storage formats of sparse tensors.</summary>
	public enum MPSGraphSparseStorageType : ulong {
		/// <summary>Coordinate (COO) format.</summary>
		Coo = 0,
		/// <summary>Compressed sparse column (CSC) format.</summary>
		Csc = 1,
		/// <summary>Compressed sparse row (CSR) format.</summary>
		Csr = 2,
	}

	/// <summary>Enumerates the distributions of random numbers.</summary>
	public enum MPSGraphRandomDistribution : ulong {
		/// <summary>A uniform distribution.</summary>
		Uniform = 0,
		/// <summary>A normal distribution.</summary>
		Normal = 1,
		/// <summary>A normal distribution truncated to a range.</summary>
		TruncatedNormal = 2,
	}

	/// <summary>Enumerates the methods for sampling a normal distribution.</summary>
	public enum MPSGraphRandomNormalSamplingMethod : ulong {
		/// <summary>Samples using the inverse of the cumulative distribution function.</summary>
		InvCdf = 0,
		/// <summary>Samples using the Box-Muller transform.</summary>
		BoxMuller = 1,
	}

	/// <summary>Enumerates the optimization levels of a graph.</summary>
	[TV (15, 4), iOS (15, 4), MacCatalyst (15, 4)]
	public enum MPSGraphOptimization : ulong {
		/// <summary>The graph performs core optimizations only.</summary>
		Level0 = 0,
		/// <summary>The graph performs additional optimizations, such as placing operations on different hardware blocks like the Neural Engine, CPU and GPU.</summary>
		Level1 = 1L,
	}

	/// <summary>Enumerates the optimization profiles of a graph.</summary>
	[TV (15, 4), iOS (15, 4), MacCatalyst (15, 4)]
	public enum MPSGraphOptimizationProfile : ulong {
		/// <summary>Optimizes for performance.</summary>
		Performance = 0,
		/// <summary>Optimizes for power efficiency.</summary>
		PowerEfficiency = 1L,
	}
}
