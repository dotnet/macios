
using Metal;
using System.ComponentModel;

namespace MLCompute {

	// compilation helper for async custom types
	interface MLCExecutionResult { }

	/// <summary>Enumerates the activation functions of a neural network layer.</summary>
	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	enum MLCActivationType {
		/// <summary>No activation.</summary>
		None = 0,
		/// <summary>Rectified linear unit (ReLU).</summary>
		ReLU = 1,
		/// <summary>Linear activation.</summary>
		Linear = 2,
		/// <summary>Sigmoid activation.</summary>
		Sigmoid = 3,
		/// <summary>Hard sigmoid activation, a piecewise linear approximation of the sigmoid.</summary>
		HardSigmoid = 4,
		/// <summary>Hyperbolic tangent activation.</summary>
		Tanh = 5,
		/// <summary>Absolute value activation.</summary>
		Absolute = 6,
		/// <summary>SoftPlus activation, a smooth approximation of ReLU.</summary>
		SoftPlus = 7,
		/// <summary>SoftSign activation.</summary>
		SoftSign = 8,
		/// <summary>Exponential linear unit (ELU).</summary>
		Elu = 9,
		/// <summary>ReLU with an upper bound of n.</summary>
		ReLun = 10,
		/// <summary>Logarithm of the sigmoid.</summary>
		LogSigmoid = 11,
		/// <summary>Scaled exponential linear unit (SELU).</summary>
		Selu = 12,
		/// <summary>Continuously differentiable exponential linear unit (CELU).</summary>
		Celu = 13,
		/// <summary>Hard shrink activation.</summary>
		HardShrink = 14,
		/// <summary>Soft shrink activation.</summary>
		SoftShrink = 15,
		/// <summary>Tanh shrink activation.</summary>
		TanhShrink = 16,
		/// <summary>Threshold activation.</summary>
		Threshold = 17,
		/// <summary>Gaussian error linear unit (GELU).</summary>
		Gelu = 18,
		/// <summary>Hard swish activation.</summary>
		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		HardSwish = 19,
		/// <summary>Clamps the values to a range.</summary>
		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		Clamp = 20,
		// Count, // must be last, not available in swift
	}

	/// <summary>Enumerates the arithmetic operations of a layer.</summary>
	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	enum MLCArithmeticOperation {
		/// <summary>Addition.</summary>
		Add = 0,
		/// <summary>Subtraction.</summary>
		Subtract = 1,
		/// <summary>Multiplication.</summary>
		Multiply = 2,
		/// <summary>Division.</summary>
		Divide = 3,
		/// <summary>Rounds down to the nearest integer.</summary>
		Floor = 4,
		/// <summary>Rounds to the nearest integer.</summary>
		Round = 5,
		/// <summary>Rounds up to the nearest integer.</summary>
		Ceil = 6,
		/// <summary>Square root.</summary>
		Sqrt = 7,
		/// <summary>Reciprocal of the square root.</summary>
		Rsqrt = 8,
		/// <summary>Sine.</summary>
		Sin = 9,
		/// <summary>Cosine.</summary>
		Cos = 10,
		/// <summary>Tangent.</summary>
		Tan = 11,
		/// <summary>Inverse sine.</summary>
		Asin = 12,
		/// <summary>Inverse cosine.</summary>
		Acos = 13,
		/// <summary>Inverse tangent.</summary>
		Atan = 14,
		/// <summary>Hyperbolic sine.</summary>
		Sinh = 15,
		/// <summary>Hyperbolic cosine.</summary>
		Cosh = 16,
		/// <summary>Hyperbolic tangent.</summary>
		Tanh = 17,
		/// <summary>Inverse hyperbolic sine.</summary>
		Asinh = 18,
		/// <summary>Inverse hyperbolic cosine.</summary>
		Acosh = 19,
		/// <summary>Inverse hyperbolic tangent.</summary>
		Atanh = 20,
		/// <summary>Raises a value to a power.</summary>
		Pow = 21,
		/// <summary>Exponential (e raised to a power).</summary>
		Exp = 22,
		/// <summary>Base-2 exponential.</summary>
		Exp2 = 23,
		/// <summary>Natural logarithm.</summary>
		Log = 24,
		/// <summary>Base-2 logarithm.</summary>
		Log2 = 25,
		/// <summary>Multiplication that returns zero instead of NaN when the second operand is zero.</summary>
		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		MultiplyNoNaN = 26,
		/// <summary>Division that returns zero instead of NaN when the divisor is zero.</summary>
		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		DivideNoNaN = 27,
		/// <summary>The smaller of two values.</summary>
		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		Min = 28,
		/// <summary>The larger of two values.</summary>
		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		Max = 29,
		// Count, // must be last, not available in swift
	}

	/// <summary>Enumerates the types of convolution.</summary>
	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	enum MLCConvolutionType {
		/// <summary>A standard convolution.</summary>
		Standard = 0,
		/// <summary>A transposed convolution.</summary>
		Transposed = 1,
		/// <summary>A depthwise convolution.</summary>
		Depthwise = 2,
	}

	/// <summary>Enumerates the data types of tensors.</summary>
	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	enum MLCDataType {
		/// <summary>The data type is invalid.</summary>
		Invalid = 0,
		/// <summary>A 32-bit floating-point number.</summary>
		Float32 = 1,
		/// <summary>A 16-bit floating-point number.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
		Float16 = 3,
		/// <summary>A Boolean value.</summary>
		Boolean = 4,
		/// <summary>A signed 64-bit integer.</summary>
		Int64 = 5,
		/// <summary>A signed 32-bit integer.</summary>
		Int32 = 7,
#if !XAMCORE_5_0
		/// <summary>Deprecated alias of <see cref="Int32"/>. Use <see cref="Int32"/> instead.</summary>
		[Obsolete ("Use 'Int32' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		Inot32 = Int32,
#endif
		/// <summary>A signed 8-bit integer.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
		Int8 = 8,
		/// <summary>An unsigned 8-bit integer.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
		UInt8 = 9,
		// Count, // must be last, not available in swift
	}

	/// <summary>Enumerates the types of device a computation can run on.</summary>
	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	enum MLCDeviceType /* int32_t */ {
		/// <summary>The CPU.</summary>
		Cpu = 0,
		/// <summary>The GPU.</summary>
		Gpu = 1,
		/// <summary>Any available device.</summary>
		Any = 2,
		/// <summary>The Apple Neural Engine.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
		Ane = 3, // Apple neural engine
				 // Count, // must be last, not available in swift
	}

	/// <summary>Enumerates the options for executing a graph.</summary>
	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[Flags]
	enum MLCExecutionOptions : ulong {
		/// <summary>No options.</summary>
		None = 0x0,
		/// <summary>Don't write the input data to the device before execution.</summary>
		SkipWritingInputDataToDevice = 0x1,
		/// <summary>Execute synchronously.</summary>
		Synchronous = 0x2,
		/// <summary>Measure the execution time of the graph.</summary>
		Profiling = 0x4,
		/// <summary>Execute the forward pass for inference only.</summary>
		ForwardForInference = 0x8,
		/// <summary>Measure the execution time of each layer.</summary>
		[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
		PerLayerProfiling = 0x10,
	}

	/// <summary>Enumerates the options for compiling a graph.</summary>
	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[Flags]
	enum MLCGraphCompilationOptions : ulong {
		/// <summary>No options.</summary>
		None = 0x0,
		/// <summary>Keep the intermediate results of layers that have debugging enabled (the per-layer IsDebuggingEnabled property), for debugging.</summary>
		DebugLayers = 0x1,
		/// <summary>Don't fuse layers.</summary>
		DisableLayerFusion = 0x2,
		/// <summary>Link the graph to other graphs.</summary>
		LinkGraphs = 0x4,
		/// <summary>Compute the gradients of all tensors.</summary>
		ComputeAllGradients = 0x8,
	}

	/// <summary>Enumerates the types of loss function.</summary>
	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	enum MLCLossType {
		/// <summary>Mean absolute error.</summary>
		MeanAbsoluteError = 0,
		/// <summary>Mean squared error.</summary>
		MeanSquaredError = 1,
		/// <summary>Softmax cross entropy.</summary>
		SoftmaxCrossEntropy = 2,
		/// <summary>Sigmoid cross entropy.</summary>
		SigmoidCrossEntropy = 3,
		/// <summary>Categorical cross entropy.</summary>
		CategoricalCrossEntropy = 4,
		/// <summary>Hinge loss.</summary>
		Hinge = 5,
		/// <summary>Huber loss.</summary>
		Huber = 6,
		/// <summary>Cosine distance.</summary>
		CosineDistance = 7,
		/// <summary>Log loss.</summary>
		Log = 8,
		// Count, // must be last, not available in swift
	}

	/// <summary>Enumerates what an LSTM layer returns.</summary>
	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	enum MLCLstmResultMode : ulong /* uint64_t */ {
		/// <summary>Only the output.</summary>
		Output = 0,
		/// <summary>The output and the states.</summary>
		OutputAndStates = 1,
	}

	/// <summary>Enumerates the padding policies of a layer.</summary>
	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	enum MLCPaddingPolicy {
		/// <summary>Pad so the output has the same size as the input when the stride is one. With a larger stride, the output size is the input size divided by the stride, rounded up.</summary>
		Same = 0,
		/// <summary>Don't pad.</summary>
		Valid = 1,
		/// <summary>Use the specified padding size.</summary>
		UsePaddingSize = 2,
	}

	/// <summary>Enumerates the types of padding.</summary>
	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	enum MLCPaddingType {
		/// <summary>Pad with zeros.</summary>
		Zero = 0,
		/// <summary>Pad by reflecting the values at the edge, without repeating the edge value.</summary>
		Reflect = 1,
		/// <summary>Pad by reflecting the values at the edge, including the edge value.</summary>
		Symmetric = 2,
		/// <summary>Pad with a constant value.</summary>
		Constant = 3,
	}

	/// <summary>Enumerates the types of pooling.</summary>
	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	enum MLCPoolingType {
		/// <summary>Max pooling.</summary>
		Max = 1,
		/// <summary>Average pooling.</summary>
		Average = 2,
		/// <summary>L2-norm pooling.</summary>
		L2Norm = 3,
		// Count, // must be last, not available in swift
	}

	/// <summary>Enumerates the types of random initializers.</summary>
	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	enum MLCRandomInitializerType {
		/// <summary>The initializer type is invalid.</summary>
		Invalid = 0,
		/// <summary>Values from a uniform distribution.</summary>
		Uniform = 1,
		/// <summary>Values from a Glorot (Xavier) uniform distribution.</summary>
		GlorotUniform = 2,
		/// <summary>Values from a Xavier distribution.</summary>
		Xavier = 3,
		// Count, // must be last, not available in swift
	}

	/// <summary>Enumerates the types of reduction.</summary>
	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	enum MLCReductionType {
		/// <summary>No reduction.</summary>
		None = 0,
		/// <summary>The sum of the values.</summary>
		Sum = 1,
		/// <summary>The mean of the values.</summary>
		Mean = 2,
		/// <summary>The maximum of the values.</summary>
		Max = 3,
		/// <summary>The minimum of the values.</summary>
		Min = 4,
		/// <summary>The index of the maximum value.</summary>
		ArgMax = 5,
		/// <summary>The index of the minimum value.</summary>
		ArgMin = 6,
		/// <summary>The L1 norm of the values.</summary>
		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		L1Norm = 7,
		/// <summary>True if any of the values is true.</summary>
		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		Any = 8,
		/// <summary>True if all of the values are true.</summary>
		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		All = 9,
		// Count, // must be last, not available in swift
	}

	/// <summary>Enumerates the types of regularization.</summary>
	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	enum MLCRegularizationType {
		/// <summary>No regularization.</summary>
		None = 0,
		/// <summary>L1 regularization.</summary>
		L1 = 1,
		/// <summary>L2 regularization.</summary>
		L2 = 2,
	}

	/// <summary>Enumerates the sampling modes used when resizing.</summary>
	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	enum MLCSampleMode {
		/// <summary>Nearest-neighbor sampling.</summary>
		Nearest = 0,
		/// <summary>Linear sampling.</summary>
		Linear = 1,
	}

	/// <summary>Enumerates the softmax operations.</summary>
	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	enum MLCSoftmaxOperation {
		/// <summary>The softmax function.</summary>
		Softmax = 0,
		/// <summary>The logarithm of the softmax function.</summary>
		LogSoftmax = 1,
	}

	/// <summary>Enumerates the methods of clipping gradients.</summary>
	[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
	public enum MLCGradientClippingType {
		/// <summary>Clip each gradient value to a range.</summary>
		Value = 0,
		/// <summary>Clip the gradients of a tensor based on its norm.</summary>
		Norm = 1,
		/// <summary>Clip the gradients of all tensors based on their combined norm.</summary>
		GlobalNorm = 2,
	}


	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCActivationDescriptor : NSCopying {

		[Export ("activationType")]
		MLCActivationType ActivationType { get; }

		[Export ("a")]
		float A { get; }

		[Export ("b")]
		float B { get; }

		[Export ("c")]
		float C { get; }

		[Static]
		[Export ("descriptorWithType:")]
		[return: NullAllowed]
		MLCActivationDescriptor Create (MLCActivationType activationType);

		[Static]
		[Export ("descriptorWithType:a:")]
		[return: NullAllowed]
		MLCActivationDescriptor Create (MLCActivationType activationType, float a);

		[Static]
		[Export ("descriptorWithType:a:b:")]
		[return: NullAllowed]
		MLCActivationDescriptor Create (MLCActivationType activationType, float a, float b);

		[Static]
		[Export ("descriptorWithType:a:b:c:")]
		[return: NullAllowed]
		MLCActivationDescriptor Create (MLCActivationType activationType, float a, float b, float c);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCLayer {

		[Export ("layerID")]
		nuint LayerId { get; }

		[Export ("label")]
		string Label { get; set; }

		[Export ("isDebuggingEnabled")]
		bool IsDebuggingEnabled { get; set; }

		[Static]
		[Export ("supportsDataType:onDevice:")]
		bool SupportsDataType (MLCDataType dataType, MLCDeviceType device);

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("deviceType")]
		MLCDeviceType DeviceType { get; }
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCActivationLayer {

		[Export ("descriptor", ArgumentSemantic.Copy)]
		MLCActivationDescriptor Descriptor { get; }

		[Static]
		[Export ("layerWithDescriptor:")]
		MLCActivationLayer Create (MLCActivationDescriptor descriptor);

		[Static]
		[Export ("reluLayer")]
		MLCActivationLayer ReluLayer { get; }

		[Static]
		[Export ("relu6Layer")]
		MLCActivationLayer Relu6Layer { get; }

		[Static]
		[Export ("leakyReLULayer")]
		MLCActivationLayer LeakyReLULayer { get; }

		[Static]
		[Export ("leakyReLULayerWithNegativeSlope:")]
		MLCActivationLayer CreateLeakyReLULayer (float negativeSlope);

		[Static]
		[Export ("linearLayerWithScale:bias:")]
		MLCActivationLayer CreateLinearLayer (float scale, float bias);

		[Static]
		[Export ("sigmoidLayer")]
		MLCActivationLayer SigmoidLayer { get; }

		[Static]
		[Export ("hardSigmoidLayer")]
		MLCActivationLayer HardSigmoidLayer { get; }

		[Static]
		[Export ("tanhLayer")]
		MLCActivationLayer TanhLayer { get; }

		[Static]
		[Export ("absoluteLayer")]
		MLCActivationLayer AbsoluteLayer { get; }

		[Static]
		[Export ("softPlusLayer")]
		MLCActivationLayer SoftPlusLayer { get; }

		[Static]
		[Export ("softPlusLayerWithBeta:")]
		MLCActivationLayer CreateSoftPlusLayer (float beta);

		[Static]
		[Export ("softSignLayer")]
		MLCActivationLayer SoftSignLayer { get; }

		[Static]
		[Export ("eluLayer")]
		MLCActivationLayer EluLayer { get; }

		[Static]
		[Export ("eluLayerWithA:")]
		MLCActivationLayer CreateEluLayer (float a);

		[Static]
		[Export ("relunLayerWithA:b:")]
		MLCActivationLayer CreateRelunLayer (float a, float b);

		[Static]
		[Export ("logSigmoidLayer")]
		MLCActivationLayer LogSigmoidLayer { get; }

		[Static]
		[Export ("seluLayer")]
		MLCActivationLayer SeluLayer { get; }

		[Static]
		[Export ("celuLayer")]
		MLCActivationLayer CeluLayer { get; }

		[Static]
		[Export ("celuLayerWithA:")]
		MLCActivationLayer CreateCeluLayer (float a);

		[Static]
		[Export ("hardShrinkLayer")]
		MLCActivationLayer HardShrinkLayer { get; }

		[Static]
		[Export ("hardShrinkLayerWithA:")]
		MLCActivationLayer CreateHardShrinkLayer (float a);

		[Static]
		[Export ("softShrinkLayer")]
		MLCActivationLayer SoftShrinkLayer { get; }

		[Static]
		[Export ("softShrinkLayerWithA:")]
		MLCActivationLayer CreateSoftShrinkLayer (float a);

		[Static]
		[Export ("tanhShrinkLayer")]
		MLCActivationLayer TanhShrinkLayer { get; }

		[Static]
		[Export ("thresholdLayerWithThreshold:replacement:")]
		MLCActivationLayer CreateThresholdLayer (float threshold, float replacement);

		[Static]
		[Export ("geluLayer")]
		MLCActivationLayer GeluLayer { get; }

		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		[Static]
		[Export ("hardSwishLayer")]
		MLCActivationLayer CreateHardSwishLayer ();

		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		[Static]
		[Export ("clampLayerWithMinValue:maxValue:")]
		MLCActivationLayer CreateClampLayer (float minValue, float maxValue);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCOptimizer : NSCopying {

		[Export ("learningRate")]
		float LearningRate { get; set; }

		[Export ("gradientRescale")]
		float GradientRescale { get; }

		[Export ("appliesGradientClipping")]
		bool AppliesGradientClipping { get; set; }

		[Export ("gradientClipMax")]
		float GradientClipMax { get; }

		[Export ("gradientClipMin")]
		float GradientClipMin { get; }

		[Export ("regularizationScale")]
		float RegularizationScale { get; }

		[Export ("regularizationType")]
		MLCRegularizationType RegularizationType { get; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("gradientClippingType")]
		MLCGradientClippingType GradientClippingType { get; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("maximumClippingNorm")]
		float MaximumClippingNorm { get; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("customGlobalNorm")]
		float CustomGlobalNorm { get; }
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCOptimizerDescriptor : NSCopying {

		[Export ("learningRate")]
		float LearningRate { get; }

		[Export ("gradientRescale")]
		float GradientRescale { get; }

		[Export ("appliesGradientClipping")]
		bool AppliesGradientClipping { get; }

		[Export ("gradientClipMax")]
		float GradientClipMax { get; }

		[Export ("gradientClipMin")]
		float GradientClipMin { get; }

		[Export ("regularizationScale")]
		float RegularizationScale { get; }

		[Export ("regularizationType")]
		MLCRegularizationType RegularizationType { get; }

		[Static]
		[Export ("descriptorWithLearningRate:gradientRescale:regularizationType:regularizationScale:")]
		MLCOptimizerDescriptor Create (float learningRate, float gradientRescale, MLCRegularizationType regularizationType, float regularizationScale);

		[Static]
		[Export ("descriptorWithLearningRate:gradientRescale:appliesGradientClipping:gradientClipMax:gradientClipMin:regularizationType:regularizationScale:")]
		MLCOptimizerDescriptor Create (float learningRate, float gradientRescale, bool appliesGradientClipping, float gradientClipMax, float gradientClipMin, MLCRegularizationType regularizationType, float regularizationScale);

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Static]
		[Export ("descriptorWithLearningRate:gradientRescale:appliesGradientClipping:gradientClippingType:gradientClipMax:gradientClipMin:maximumClippingNorm:customGlobalNorm:regularizationType:regularizationScale:")]
		MLCOptimizerDescriptor Create (float learningRate, float gradientRescale, bool appliesGradientClipping, MLCGradientClippingType gradientClippingType, float gradientClipMax, float gradientClipMin, float maximumClippingNorm, float customGlobalNorm, MLCRegularizationType regularizationType, float regularizationScale);

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("gradientClippingType")]
		MLCGradientClippingType GradientClippingType { get; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("maximumClippingNorm")]
		float MaximumClippingNorm { get; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("customGlobalNorm")]
		float CustomGlobalNorm { get; }
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCOptimizer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCAdamOptimizer : NSCopying {

		[Export ("beta1")]
		float Beta1 { get; }

		[Export ("beta2")]
		float Beta2 { get; }

		[Export ("epsilon")]
		float Epsilon { get; }

		[Export ("timeStep")]
		nuint TimeStep { get; }

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("usesAMSGrad")]
		bool UsesAmsGrad { get; }

		[Static]
		[Export ("optimizerWithDescriptor:")]
		MLCAdamOptimizer Create (MLCOptimizerDescriptor optimizerDescriptor);

		[Static]
		[Export ("optimizerWithDescriptor:beta1:beta2:epsilon:timeStep:")]
		MLCAdamOptimizer Create (MLCOptimizerDescriptor optimizerDescriptor, float beta1, float beta2, float epsilon, nuint timeStep);

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Static]
		[Export ("optimizerWithDescriptor:beta1:beta2:epsilon:usesAMSGrad:timeStep:")]
		MLCAdamOptimizer Create (MLCOptimizerDescriptor optimizerDescriptor, float beta1, float beta2, float epsilon, bool usesAmsGrad, nuint timeStep);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCDevice : NSCopying {

		[Export ("type")]
		MLCDeviceType Type { get; }

		[Export ("gpuDevices")]
		IMTLDevice [] GpuDevices { get; }

		[Static]
		[Export ("cpuDevice")]
		MLCDevice GetCpu ();

		[Static]
		[Export ("gpuDevice")]
		[return: NullAllowed]
		MLCDevice GetGpu ();

		[Static]
		[Export ("deviceWithType:")]
		[return: NullAllowed]
		MLCDevice GetDevice (MLCDeviceType type);

		[Static]
		[Export ("deviceWithGPUDevices:")]
		[return: NullAllowed]
		MLCDevice GetDevice (IMTLDevice [] gpus);

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Static]
		[Export ("aneDevice")]
		[return: NullAllowed]
		MLCDevice GetAneDevice ();

		[iOS (14, 2)]
		[TV (14, 2)]
		[MacCatalyst (14, 2)]
		[Static]
		[Export ("deviceWithType:selectsMultipleComputeDevices:")]
		[return: NullAllowed]
		MLCDevice GetDevice (MLCDeviceType type, bool selectsMultipleComputeDevices);

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("actualDeviceType")]
		MLCDeviceType ActualDeviceType { get; }
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCTensor : NSCopying {

		[Export ("tensorID")]
		nuint TensorId { get; }

		[Export ("descriptor", ArgumentSemantic.Copy)]
		MLCTensorDescriptor Descriptor { get; }

		[NullAllowed, Export ("data", ArgumentSemantic.Retain)]
		NSData Data { get; }

		[Export ("label")]
		string Label { get; set; }

		[NullAllowed, Export ("device", ArgumentSemantic.Retain)]
		MLCDevice Device { get; }

		[Export ("optimizerData", ArgumentSemantic.Copy)]
		MLCTensorData [] OptimizerData {
			get;
		}

		[Export ("optimizerDeviceData", ArgumentSemantic.Copy)]
		MLCTensorOptimizerDeviceData [] OptimizerDeviceData { get; }

		[Static]
		[Export ("tensorWithDescriptor:")]
		MLCTensor Create (MLCTensorDescriptor tensorDescriptor);

		[Static]
		[Export ("tensorWithDescriptor:randomInitializerType:")]
		MLCTensor Create (MLCTensorDescriptor tensorDescriptor, MLCRandomInitializerType randomInitializerType);

		[Static]
		[Export ("tensorWithDescriptor:data:")]
		MLCTensor Create (MLCTensorDescriptor tensorDescriptor, MLCTensorData data);

		[Static]
		[Export ("tensorWithShape:")]
		MLCTensor Create ([BindAs (typeof (nint []))] NSNumber [] shape);

		[Static]
		[Export ("tensorWithShape:randomInitializerType:")]
		MLCTensor Create ([BindAs (typeof (nint []))] NSNumber [] shape, MLCRandomInitializerType randomInitializerType);

		[Static]
		[Export ("tensorWithShape:dataType:")]
		MLCTensor Create ([BindAs (typeof (nint []))] NSNumber [] shape, MLCDataType dataType);

		[Static]
		[Export ("tensorWithShape:data:dataType:")]
		MLCTensor Create ([BindAs (typeof (nint []))] NSNumber [] shape, MLCTensorData data, MLCDataType dataType);

		[Static]
		[Export ("tensorWithWidth:height:featureChannelCount:batchSize:")]
		MLCTensor Create (nuint width, nuint height, nuint featureChannelCount, nuint batchSize);

		[Static]
		[Export ("tensorWithWidth:height:featureChannelCount:batchSize:fillWithData:dataType:")]
		MLCTensor Create (nuint width, nuint height, nuint featureChannelCount, nuint batchSize, float fillWithData, MLCDataType dataType);

		[Static]
		[Export ("tensorWithWidth:height:featureChannelCount:batchSize:randomInitializerType:")]
		MLCTensor Create (nuint width, nuint height, nuint featureChannelCount, nuint batchSize, MLCRandomInitializerType randomInitializerType);

		[Static]
		[Export ("tensorWithWidth:height:featureChannelCount:batchSize:data:")]
		MLCTensor Create (nuint width, nuint height, nuint featureChannelCount, nuint batchSize, MLCTensorData data);

		[Static]
		[Export ("tensorWithWidth:height:featureChannelCount:batchSize:data:dataType:")]
		MLCTensor Create (nuint width, nuint height, nuint featureChannelCount, nuint batchSize, MLCTensorData data, MLCDataType dataType);

		[Static]
		[Export ("tensorWithSequenceLength:featureChannelCount:batchSize:")]
		MLCTensor Create (nuint sequenceLength, nuint featureChannelCount, nuint batchSize);

		[Static]
		[Export ("tensorWithSequenceLength:featureChannelCount:batchSize:randomInitializerType:")]
		MLCTensor Create (nuint sequenceLength, nuint featureChannelCount, nuint batchSize, MLCRandomInitializerType randomInitializerType);

		[Static]
		[Export ("tensorWithSequenceLength:featureChannelCount:batchSize:data:")]
		MLCTensor Create (nuint sequenceLength, nuint featureChannelCount, nuint batchSize, [NullAllowed] MLCTensorData data);

		[Static]
		[Export ("tensorWithSequenceLengths:sortedSequences:featureChannelCount:batchSize:randomInitializerType:")]
		[return: NullAllowed]
		MLCTensor Create ([BindAs (typeof (nint []))] NSNumber [] sequenceLengths, bool sortedSequences, nuint featureChannelCount, nuint batchSize, MLCRandomInitializerType randomInitializerType);

		[Static]
		[Export ("tensorWithShape:fillWithData:dataType:")]
		MLCTensor Create ([BindAs (typeof (nint []))] NSNumber [] shape, NSNumber fillData, MLCDataType dataType);

		[Static]
		[Export ("tensorWithDescriptor:fillWithData:")]
		MLCTensor Create (MLCTensorDescriptor tensorDescriptor, NSNumber fillData);

		[Static]
		[Export ("tensorWithSequenceLengths:sortedSequences:featureChannelCount:batchSize:data:")]
		[return: NullAllowed]
		MLCTensor Create ([BindAs (typeof (nint []))] NSNumber [] sequenceLengths, bool sortedSequences, nuint featureChannelCount, nuint batchSize, [NullAllowed] MLCTensorData data);

		[Export ("hasValidNumerics")]
		bool HasValidNumerics { get; }

		[Export ("synchronizeData")]
		bool SynchronizeData ();

		[Export ("synchronizeOptimizerData")]
		bool SynchronizeOptimizerData ();

		[Export ("copyDataFromDeviceMemoryToBytes:length:synchronizeWithDevice:")]
		bool CopyDataFromDeviceMemory (IntPtr bytes, nuint length, bool synchronizeWithDevice);

		[Export ("bindAndWriteData:toDevice:")]
		bool BindAndWrite (MLCTensorData data, MLCDevice device);

		[Export ("bindOptimizerData:deviceData:")]
		bool BindOptimizer (MLCTensorData [] data, [NullAllowed] MLCTensorOptimizerDeviceData [] deviceData);

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("tensorByQuantizingToType:scale:bias:")]
		[return: NullAllowed]
		MLCTensor CreateByQuantizing (MLCDataType type, float scale, nint bias);

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("tensorByDequantizingToType:scale:bias:")]
		[return: NullAllowed]
		MLCTensor CreateByDequantizing (MLCDataType type, MLCTensor scale, MLCTensor bias);

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("tensorByQuantizingToType:scale:bias:axis:")]
		[return: NullAllowed]
		MLCTensor CreateByQuantizing (MLCDataType type, MLCTensor scale, MLCTensor bias, nint axis);

		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("tensorByDequantizingToType:scale:bias:axis:")]
		[return: NullAllowed]
		MLCTensor CreateByDequantizing (MLCDataType type, MLCTensor scale, MLCTensor bias, nint axis);

		[Static]
		[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("tensorWithShape:randomInitializerType:dataType:")]
		MLCTensor Create ([BindAs (typeof (nint []))] NSNumber [] shape, MLCRandomInitializerType randomInitializerType, MLCDataType dataType);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCTensorData {

		[Export ("bytes")]
		IntPtr Bytes { get; }

		[Export ("length")]
		nuint Length { get; }

		[Static]
		[Export ("dataWithBytesNoCopy:length:")]
		MLCTensorData CreateFromBytesNoCopy (IntPtr bytes, nuint length);

		[Static]
		[Export ("dataWithImmutableBytesNoCopy:length:")]
		MLCTensorData CreateFromImmutableBytesNoCopy (IntPtr bytes, nuint length);

		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		[Static]
		[Export ("dataWithBytesNoCopy:length:deallocator:")]
		MLCTensorData CreateFromBytesNoCopy (IntPtr bytes, nuint length, Action<IntPtr, nuint> deallocator);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCTensorDescriptor : NSCopying {

		[Export ("dataType")]
		MLCDataType DataType { get; }

		[Export ("dimensionCount")]
		nuint DimensionCount { get; }

		[Export ("shape", ArgumentSemantic.Copy)]
		[BindAs (typeof (nint []))] // swift `[Int]`
		NSNumber [] Shape { get; }

		[Export ("stride", ArgumentSemantic.Copy)]
		[BindAs (typeof (nint []))] // swift `[Int]`
		NSNumber [] Stride { get; }

		[Export ("tensorAllocationSizeInBytes")]
		nuint TensorAllocationSizeInBytes { get; }

		[NullAllowed]
		[Export ("sequenceLengths", ArgumentSemantic.Copy)]
		[BindAs (typeof (nint []))] // swift `[Int]?`
		NSNumber [] SequenceLengths { get; }

		[Export ("sortedSequences")]
		bool SortedSequences { get; }

		[NullAllowed]
		[Export ("batchSizePerSequenceStep", ArgumentSemantic.Copy)]
		[BindAs (typeof (nint []))] // swift `[Int]?`
		NSNumber [] BatchSizePerSequenceStep { get; }

		[Static]
		[Export ("maxTensorDimensions")]
		nuint MaxTensorDimensions { get; }

		[Static]
		[Export ("descriptorWithShape:dataType:")]
		[return: NullAllowed]
		MLCTensorDescriptor Create ([BindAs (typeof (nint []))] NSNumber [] shape, MLCDataType dataType);

		[Static]
		[Export ("descriptorWithShape:sequenceLengths:sortedSequences:dataType:")]
		[return: NullAllowed]
		MLCTensorDescriptor Create ([BindAs (typeof (nint []))] NSNumber [] shape, [BindAs (typeof (nint []))] NSNumber [] sequenceLengths, bool sortedSequences, MLCDataType dataType);

		[Static]
		[Export ("descriptorWithWidth:height:featureChannelCount:batchSize:")]
		[return: NullAllowed]
		MLCTensorDescriptor Create (nuint width, nuint height, nuint featureChannels, nuint batchSize);

		[Static]
		[Export ("descriptorWithWidth:height:featureChannelCount:batchSize:dataType:")]
		[return: NullAllowed]
		MLCTensorDescriptor Create (nuint width, nuint height, nuint featureChannelCount, nuint batchSize, MLCDataType dataType);

		[Static]
		[Export ("convolutionWeightsDescriptorWithWidth:height:inputFeatureChannelCount:outputFeatureChannelCount:dataType:")]
		[return: NullAllowed]
		MLCTensorDescriptor CreateConvolutionWeights (nuint width, nuint height, nuint inputFeatureChannelCount, nuint outputFeatureChannelCount, MLCDataType dataType);

		[Static]
		[Export ("convolutionWeightsDescriptorWithInputFeatureChannelCount:outputFeatureChannelCount:dataType:")]
		[return: NullAllowed]
		MLCTensorDescriptor CreateConvolutionWeights (nuint inputFeatureChannelCount, nuint outputFeatureChannelCount, MLCDataType dataType);

		[Static]
		[Export ("convolutionBiasesDescriptorWithFeatureChannelCount:dataType:")]
		[return: NullAllowed]
		MLCTensorDescriptor CreateConvolutionBiases (nuint featureChannelCount, MLCDataType dataType);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCTensorParameter {

		[Export ("tensor", ArgumentSemantic.Retain)]
		MLCTensor Tensor { get; }

		[Export ("isUpdatable")]
		bool IsUpdatable { get; set; }

		[Static]
		[Export ("parameterWithTensor:")]
		MLCTensorParameter Create (MLCTensor tensor);

		[Static]
		[Export ("parameterWithTensor:optimizerData:")]
		MLCTensorParameter Create (MLCTensor tensor, [NullAllowed] MLCTensorData [] optimizerData);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCArithmeticLayer {

		[Export ("operation")]
		MLCArithmeticOperation Operation { get; }

		[Static]
		[Export ("layerWithOperation:")]
		MLCArithmeticLayer Create (MLCArithmeticOperation operation);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCBatchNormalizationLayer {

		[Export ("featureChannelCount")]
		nuint FeatureChannelCount { get; }

		[Export ("mean", ArgumentSemantic.Retain)]
		MLCTensor Mean { get; }

		[Export ("variance", ArgumentSemantic.Retain)]
		MLCTensor Variance { get; }

		[NullAllowed, Export ("beta", ArgumentSemantic.Retain)]
		MLCTensor Beta { get; }

		[NullAllowed, Export ("gamma", ArgumentSemantic.Retain)]
		MLCTensor Gamma { get; }

		[NullAllowed, Export ("betaParameter", ArgumentSemantic.Retain)]
		MLCTensorParameter BetaParameter { get; }

		[NullAllowed, Export ("gammaParameter", ArgumentSemantic.Retain)]
		MLCTensorParameter GammaParameter { get; }

		[Export ("varianceEpsilon")]
		float VarianceEpsilon { get; }

		[Export ("momentum")]
		float Momentum { get; }

		[Static]
		[Export ("layerWithFeatureChannelCount:mean:variance:beta:gamma:varianceEpsilon:")]
		[return: NullAllowed]
		MLCBatchNormalizationLayer Create (nuint featureChannelCount, MLCTensor mean, MLCTensor variance, [NullAllowed] MLCTensor beta, [NullAllowed] MLCTensor gamma, float varianceEpsilon);

		[Static]
		[Export ("layerWithFeatureChannelCount:mean:variance:beta:gamma:varianceEpsilon:momentum:")]
		[return: NullAllowed]
		MLCBatchNormalizationLayer Create (nuint featureChannelCount, MLCTensor mean, MLCTensor variance, [NullAllowed] MLCTensor beta, [NullAllowed] MLCTensor gamma, float varianceEpsilon, float momentum);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCConcatenationLayer {

		[Export ("dimension")]
		nuint Dimension { get; }

		[Static]
		[Export ("layer")]
		MLCConcatenationLayer Create ();

		[Static]
		[Export ("layerWithDimension:")]
		MLCConcatenationLayer Create (nuint dimension);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCConvolutionDescriptor : NSCopying {

		[Export ("convolutionType")]
		MLCConvolutionType ConvolutionType { get; }

		[Export ("kernelWidth")]
		nuint KernelWidth { get; }

		[Export ("kernelHeight")]
		nuint KernelHeight { get; }

		[Export ("inputFeatureChannelCount")]
		nuint InputFeatureChannelCount { get; }

		[Export ("outputFeatureChannelCount")]
		nuint OutputFeatureChannelCount { get; }

		[Export ("strideInX")]
		nuint StrideInX { get; }

		[Export ("strideInY")]
		nuint StrideInY { get; }

		[Export ("dilationRateInX")]
		nuint DilationRateInX { get; }

		[Export ("dilationRateInY")]
		nuint DilationRateInY { get; }

		[Export ("groupCount")]
		nuint GroupCount { get; }

		[Export ("paddingPolicy")]
		MLCPaddingPolicy PaddingPolicy { get; }

		[Export ("paddingSizeInX")]
		nuint PaddingSizeInX { get; }

		[Export ("paddingSizeInY")]
		nuint PaddingSizeInY { get; }

		[Export ("isConvolutionTranspose")]
		bool IsConvolutionTranspose { get; }

		[Export ("usesDepthwiseConvolution")]
		bool UsesDepthwiseConvolution { get; }

		[Static]
		[Export ("descriptorWithType:kernelSizes:inputFeatureChannelCount:outputFeatureChannelCount:groupCount:strides:dilationRates:paddingPolicy:paddingSizes:")]
		MLCConvolutionDescriptor Create (MLCConvolutionType convolutionType, [BindAs (typeof (nuint []))] NSNumber [] kernelSizes, nuint inputFeatureChannelCount, nuint outputFeatureChannelCount, nuint groupCount, [BindAs (typeof (nuint []))] NSNumber [] strides, [BindAs (typeof (nuint []))] NSNumber [] dilationRates, MLCPaddingPolicy paddingPolicy, [BindAs (typeof (nuint []))][NullAllowed] NSNumber [] paddingSizes);

		[Static]
		[Export ("descriptorWithKernelWidth:kernelHeight:inputFeatureChannelCount:outputFeatureChannelCount:")]
		MLCConvolutionDescriptor Create (nuint kernelWidth, nuint kernelHeight, nuint inputFeatureChannelCount, nuint outputFeatureChannelCount);

		[Static]
		[Export ("descriptorWithKernelSizes:inputFeatureChannelCount:outputFeatureChannelCount:strides:paddingPolicy:paddingSizes:")]
		MLCConvolutionDescriptor Create ([BindAs (typeof (nuint []))] NSNumber [] kernelSizes, nuint inputFeatureChannelCount, nuint outputFeatureChannelCount, [BindAs (typeof (nuint []))] NSNumber [] strides, MLCPaddingPolicy paddingPolicy, [BindAs (typeof (nuint []))][NullAllowed] NSNumber [] paddingSizes);

		[Static]
		[Export ("descriptorWithKernelSizes:inputFeatureChannelCount:outputFeatureChannelCount:groupCount:strides:dilationRates:paddingPolicy:paddingSizes:")]
		MLCConvolutionDescriptor Create ([BindAs (typeof (nuint []))] NSNumber [] kernelSizes, nuint inputFeatureChannelCount, nuint outputFeatureChannelCount, nuint groupCount, [BindAs (typeof (nuint []))] NSNumber [] strides, [BindAs (typeof (nuint []))] NSNumber [] dilationRates, MLCPaddingPolicy paddingPolicy, [BindAs (typeof (nuint []))][NullAllowed] NSNumber [] paddingSizes);

		[Static]
		[Export ("convolutionTransposeDescriptorWithKernelWidth:kernelHeight:inputFeatureChannelCount:outputFeatureChannelCount:")]
		MLCConvolutionDescriptor CreateConvolutionTranspose (nuint kernelWidth, nuint kernelHeight, nuint inputFeatureChannelCount, nuint outputFeatureChannelCount);

		[Static]
		[Export ("convolutionTransposeDescriptorWithKernelSizes:inputFeatureChannelCount:outputFeatureChannelCount:strides:paddingPolicy:paddingSizes:")]
		MLCConvolutionDescriptor CreateConvolutionTranspose ([BindAs (typeof (nuint []))] NSNumber [] kernelSizes, nuint inputFeatureChannelCount, nuint outputFeatureChannelCount, [BindAs (typeof (nuint []))] NSNumber [] strides, MLCPaddingPolicy paddingPolicy, [BindAs (typeof (nuint []))][NullAllowed] NSNumber [] paddingSizes);

		[Static]
		[Export ("convolutionTransposeDescriptorWithKernelSizes:inputFeatureChannelCount:outputFeatureChannelCount:groupCount:strides:dilationRates:paddingPolicy:paddingSizes:")]
		MLCConvolutionDescriptor CreateConvolutionTranspose ([BindAs (typeof (nuint []))] NSNumber [] kernelSizes, nuint inputFeatureChannelCount, nuint outputFeatureChannelCount, nuint groupCount, [BindAs (typeof (nuint []))] NSNumber [] strides, [BindAs (typeof (nuint []))] NSNumber [] dilationRates, MLCPaddingPolicy paddingPolicy, [BindAs (typeof (nuint []))][NullAllowed] NSNumber [] paddingSizes);

		[Static]
		[Export ("depthwiseConvolutionDescriptorWithKernelWidth:kernelHeight:inputFeatureChannelCount:channelMultiplier:")]
		MLCConvolutionDescriptor CreateDepthwiseConvolution (nuint kernelWidth, nuint kernelHeight, nuint inputFeatureChannelCount, nuint channelMultiplier);

		[Static]
		[Export ("depthwiseConvolutionDescriptorWithKernelSizes:inputFeatureChannelCount:channelMultiplier:strides:paddingPolicy:paddingSizes:")]
		MLCConvolutionDescriptor CreateDepthwiseConvolution ([BindAs (typeof (nuint []))] NSNumber [] kernelSizes, nuint inputFeatureChannelCount, nuint channelMultiplier, [BindAs (typeof (nuint []))] NSNumber [] strides, MLCPaddingPolicy paddingPolicy, [BindAs (typeof (nuint []))][NullAllowed] NSNumber [] paddingSizes);

		[Static]
		[Export ("depthwiseConvolutionDescriptorWithKernelSizes:inputFeatureChannelCount:channelMultiplier:strides:dilationRates:paddingPolicy:paddingSizes:")]
		MLCConvolutionDescriptor CreateDepthwiseConvolution ([BindAs (typeof (nuint []))] NSNumber [] kernelSizes, nuint inputFeatureChannelCount, nuint channelMultiplier, [BindAs (typeof (nuint []))] NSNumber [] strides, [BindAs (typeof (nuint []))] NSNumber [] dilationRates, MLCPaddingPolicy paddingPolicy, [BindAs (typeof (nuint []))][NullAllowed] NSNumber [] paddingSizes);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCConvolutionLayer {

		[Export ("descriptor", ArgumentSemantic.Copy)]
		MLCConvolutionDescriptor Descriptor { get; }

		[Export ("weights", ArgumentSemantic.Retain)]
		MLCTensor Weights { get; }

		[NullAllowed, Export ("biases", ArgumentSemantic.Retain)]
		MLCTensor Biases { get; }

		[Export ("weightsParameter", ArgumentSemantic.Retain)]
		MLCTensorParameter WeightsParameter { get; }

		[NullAllowed, Export ("biasesParameter", ArgumentSemantic.Retain)]
		MLCTensorParameter BiasesParameter { get; }

		[Static]
		[Export ("layerWithWeights:biases:descriptor:")]
		[return: NullAllowed]
		MLCConvolutionLayer Create (MLCTensor weights, [NullAllowed] MLCTensor biases, MLCConvolutionDescriptor descriptor);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCDropoutLayer {

		[Export ("rate")]
		float Rate { get; }

		[Export ("seed")]
		nuint Seed { get; }

		[Static]
		[Export ("layerWithRate:seed:")]
		MLCDropoutLayer Create (float rate, nuint seed);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCEmbeddingDescriptor : NSCopying {

		[Export ("embeddingCount")]
		[BindAs (typeof (nint))] // swift `Int`
		NSNumber EmbeddingCount { get; }

		[Export ("embeddingDimension")]
		[BindAs (typeof (nint))] // swift `Int`
		NSNumber EmbeddingDimension { get; }

		[NullAllowed]
		[Export ("paddingIndex")]
		[BindAs (typeof (nint?))] // swift `Int?`
		NSNumber PaddingIndex { get; }

		[NullAllowed]
		[Export ("maximumNorm")]
		[BindAs (typeof (float?))] // swift `Float?`
		NSNumber MaximumNorm { get; }

		[NullAllowed]
		[Export ("pNorm")]
		[BindAs (typeof (float?))] // swift `Float?`
		NSNumber PNorm { get; }

		[Export ("scalesGradientByFrequency")]
		bool ScalesGradientByFrequency { get; }

		[Static]
		[Export ("descriptorWithEmbeddingCount:embeddingDimension:")]
		[return: NullAllowed]
		MLCEmbeddingDescriptor Create ([BindAs (typeof (nint))] NSNumber embeddingCount, [BindAs (typeof (nint))] NSNumber embeddingDimension);

		[Static]
		[Export ("descriptorWithEmbeddingCount:embeddingDimension:paddingIndex:maximumNorm:pNorm:scalesGradientByFrequency:")]
		[return: NullAllowed]
		MLCEmbeddingDescriptor Create ([BindAs (typeof (nint))] NSNumber embeddingCount, [BindAs (typeof (nint))] NSNumber embeddingDimension, [BindAs (typeof (nint?))] NSNumber paddingIndex, [BindAs (typeof (float?))] NSNumber maximumNorm, [BindAs (typeof (float?))] NSNumber pNorm, bool scalesGradientByFrequency);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCEmbeddingLayer {

		[Export ("descriptor", ArgumentSemantic.Copy)]
		MLCEmbeddingDescriptor Descriptor { get; }

		[Export ("weights", ArgumentSemantic.Retain)]
		MLCTensor Weights { get; }

		[Export ("weightsParameter", ArgumentSemantic.Retain)]
		MLCTensorParameter WeightsParameter { get; }

		[Static]
		[Export ("layerWithDescriptor:weights:")]
		MLCEmbeddingLayer Create (MLCEmbeddingDescriptor descriptor, MLCTensor weights);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCFullyConnectedLayer {

		[Export ("descriptor", ArgumentSemantic.Copy)]
		MLCConvolutionDescriptor Descriptor { get; }

		[Export ("weights", ArgumentSemantic.Retain)]
		MLCTensor Weights { get; }

		[NullAllowed, Export ("biases", ArgumentSemantic.Retain)]
		MLCTensor Biases { get; }

		[Export ("weightsParameter", ArgumentSemantic.Retain)]
		MLCTensorParameter WeightsParameter { get; }

		[NullAllowed, Export ("biasesParameter", ArgumentSemantic.Retain)]
		MLCTensorParameter BiasesParameter { get; }

		[Static]
		[Export ("layerWithWeights:biases:descriptor:")]
		[return: NullAllowed]
		MLCFullyConnectedLayer Create (MLCTensor weights, [NullAllowed] MLCTensor biases, MLCConvolutionDescriptor descriptor);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCGramMatrixLayer {

		[Export ("scale")]
		float Scale { get; }

		[Static]
		[Export ("layerWithScale:")]
		MLCGramMatrixLayer Create (float scale);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCGroupNormalizationLayer {

		[Export ("featureChannelCount")]
		nuint FeatureChannelCount { get; }

		[Export ("groupCount")]
		nuint GroupCount { get; }

		[NullAllowed, Export ("beta", ArgumentSemantic.Retain)]
		MLCTensor Beta { get; }

		[NullAllowed, Export ("gamma", ArgumentSemantic.Retain)]
		MLCTensor Gamma { get; }

		[NullAllowed, Export ("betaParameter", ArgumentSemantic.Retain)]
		MLCTensorParameter BetaParameter { get; }

		[NullAllowed, Export ("gammaParameter", ArgumentSemantic.Retain)]
		MLCTensorParameter GammaParameter { get; }

		[Export ("varianceEpsilon")]
		float VarianceEpsilon { get; }

		[Static]
		[Export ("layerWithFeatureChannelCount:groupCount:beta:gamma:varianceEpsilon:")]
		[return: NullAllowed]
		MLCGroupNormalizationLayer Create (nuint featureChannelCount, nuint groupCount, [NullAllowed] MLCTensor beta, [NullAllowed] MLCTensor gamma, float varianceEpsilon);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCInstanceNormalizationLayer {

		[Export ("featureChannelCount")]
		nuint FeatureChannelCount { get; }

		[NullAllowed, Export ("beta", ArgumentSemantic.Retain)]
		MLCTensor Beta { get; }

		[NullAllowed, Export ("gamma", ArgumentSemantic.Retain)]
		MLCTensor Gamma { get; }

		[NullAllowed, Export ("betaParameter", ArgumentSemantic.Retain)]
		MLCTensorParameter BetaParameter { get; }

		[NullAllowed, Export ("gammaParameter", ArgumentSemantic.Retain)]
		MLCTensorParameter GammaParameter { get; }

		[Export ("varianceEpsilon")]
		float VarianceEpsilon { get; }

		[Export ("momentum")]
		float Momentum { get; }

		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		[NullAllowed, Export ("mean", ArgumentSemantic.Retain)]
		MLCTensor Mean { get; }

		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		[NullAllowed, Export ("variance", ArgumentSemantic.Retain)]
		MLCTensor Variance { get; }

		[Static]
		[Export ("layerWithFeatureChannelCount:beta:gamma:varianceEpsilon:")]
		[return: NullAllowed]
		MLCInstanceNormalizationLayer Create (nuint featureChannelCount, [NullAllowed] MLCTensor beta, [NullAllowed] MLCTensor gamma, float varianceEpsilon);

		[Static]
		[Export ("layerWithFeatureChannelCount:beta:gamma:varianceEpsilon:momentum:")]
		[return: NullAllowed]
		MLCInstanceNormalizationLayer Create (nuint featureChannelCount, [NullAllowed] MLCTensor beta, [NullAllowed] MLCTensor gamma, float varianceEpsilon, float momentum);

		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		[Static]
		[Export ("layerWithFeatureChannelCount:mean:variance:beta:gamma:varianceEpsilon:momentum:")]
		[return: NullAllowed]
		MLCInstanceNormalizationLayer Create (nuint featureChannelCount, MLCTensor mean, MLCTensor variance, [NullAllowed] MLCTensor beta, [NullAllowed] MLCTensor gamma, float varianceEpsilon, float momentum);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCLayerNormalizationLayer {

		[Export ("normalizedShape", ArgumentSemantic.Copy)]
		[BindAs (typeof (nint []))] // swift `[Int]`
		NSNumber [] NormalizedShape { get; }

		[NullAllowed, Export ("beta", ArgumentSemantic.Retain)]
		MLCTensor Beta { get; }

		[NullAllowed, Export ("gamma", ArgumentSemantic.Retain)]
		MLCTensor Gamma { get; }

		[NullAllowed, Export ("betaParameter", ArgumentSemantic.Retain)]
		MLCTensorParameter BetaParameter { get; }

		[NullAllowed, Export ("gammaParameter", ArgumentSemantic.Retain)]
		MLCTensorParameter GammaParameter { get; }

		[Export ("varianceEpsilon")]
		float VarianceEpsilon { get; }

		[Static]
		[Export ("layerWithNormalizedShape:beta:gamma:varianceEpsilon:")]
		[return: NullAllowed]
		MLCLayerNormalizationLayer Create ([BindAs (typeof (nint []))] NSNumber [] normalizedShape, [NullAllowed] MLCTensor beta, [NullAllowed] MLCTensor gamma, float varianceEpsilon);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCLossDescriptor : NSCopying {

		[Export ("lossType")]
		MLCLossType LossType { get; }

		[Export ("reductionType")]
		MLCReductionType ReductionType { get; }

		[Export ("weight")]
		float Weight { get; }

		[Export ("labelSmoothing")]
		float LabelSmoothing { get; }

		[Export ("classCount")]
		nuint ClassCount { get; }

		[Export ("epsilon")]
		float Epsilon { get; }

		[Export ("delta")]
		float Delta { get; }

		[Static]
		[Export ("descriptorWithType:reductionType:")]
		MLCLossDescriptor Create (MLCLossType lossType, MLCReductionType reductionType);

		[Static]
		[Export ("descriptorWithType:reductionType:weight:")]
		MLCLossDescriptor Create (MLCLossType lossType, MLCReductionType reductionType, float weight);

		[Static]
		[Export ("descriptorWithType:reductionType:weight:labelSmoothing:classCount:")]
		MLCLossDescriptor Create (MLCLossType lossType, MLCReductionType reductionType, float weight, float labelSmoothing, nuint classCount);

		[Static]
		[Export ("descriptorWithType:reductionType:weight:labelSmoothing:classCount:epsilon:delta:")]
		MLCLossDescriptor Create (MLCLossType lossType, MLCReductionType reductionType, float weight, float labelSmoothing, nuint classCount, float epsilon, float delta);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCLossLayer {

		[Export ("descriptor", ArgumentSemantic.Copy)]
		MLCLossDescriptor Descriptor { get; }

		[NullAllowed, Export ("weights", ArgumentSemantic.Retain)]
		MLCTensor Weights { get; }

		[Static]
		[Export ("layerWithDescriptor:")]
		MLCLossLayer Create (MLCLossDescriptor lossDescriptor);

		[Static]
		[Export ("layerWithDescriptor:weights:")]
		MLCLossLayer Create (MLCLossDescriptor lossDescriptor, MLCTensor weights);

		[Static]
		[Export ("softmaxCrossEntropyLossWithReductionType:labelSmoothing:classCount:weight:")]
		MLCLossLayer CreateSoftmaxCrossEntropyLoss (MLCReductionType reductionType, float labelSmoothing, nuint classCount, float weight);

		[Static]
		[Export ("softmaxCrossEntropyLossWithReductionType:labelSmoothing:classCount:weights:")]
		MLCLossLayer CreateSoftmaxCrossEntropyLoss (MLCReductionType reductionType, float labelSmoothing, nuint classCount, [NullAllowed] MLCTensor weights);

		[Static]
		[Export ("categoricalCrossEntropyLossWithReductionType:labelSmoothing:classCount:weight:")]
		MLCLossLayer CreateCategoricalCrossEntropyLoss (MLCReductionType reductionType, float labelSmoothing, nuint classCount, float weight);

		[Static]
		[Export ("categoricalCrossEntropyLossWithReductionType:labelSmoothing:classCount:weights:")]
		MLCLossLayer CreateCategoricalCrossEntropyLoss (MLCReductionType reductionType, float labelSmoothing, nuint classCount, [NullAllowed] MLCTensor weights);

		[Static]
		[Export ("sigmoidCrossEntropyLossWithReductionType:labelSmoothing:weight:")]
		MLCLossLayer CreateSigmoidCrossEntropyLoss (MLCReductionType reductionType, float labelSmoothing, float weight);

		[Static]
		[Export ("sigmoidCrossEntropyLossWithReductionType:labelSmoothing:weights:")]
		MLCLossLayer CreateSigmoidCrossEntropyLoss (MLCReductionType reductionType, float labelSmoothing, [NullAllowed] MLCTensor weights);

		[Static]
		[Export ("logLossWithReductionType:epsilon:weight:")]
		MLCLossLayer CreateLogLoss (MLCReductionType reductionType, float epsilon, float weight);

		[Static]
		[Export ("logLossWithReductionType:epsilon:weights:")]
		MLCLossLayer CreateLogLoss (MLCReductionType reductionType, float epsilon, [NullAllowed] MLCTensor weights);

		[Static]
		[Export ("huberLossWithReductionType:delta:weight:")]
		MLCLossLayer CreateHuberLoss (MLCReductionType reductionType, float delta, float weight);

		[Static]
		[Export ("huberLossWithReductionType:delta:weights:")]
		MLCLossLayer CreateHuberLoss (MLCReductionType reductionType, float delta, [NullAllowed] MLCTensor weights);

		[Static]
		[Export ("meanAbsoluteErrorLossWithReductionType:weight:")]
		MLCLossLayer CreateMeanAbsoluteErrorLoss (MLCReductionType reductionType, float weight);

		[Static]
		[Export ("meanAbsoluteErrorLossWithReductionType:weights:")]
		MLCLossLayer CreateMeanAbsoluteErrorLoss (MLCReductionType reductionType, [NullAllowed] MLCTensor weights);

		[Static]
		[Export ("meanSquaredErrorLossWithReductionType:weight:")]
		MLCLossLayer CreateMeanSquaredErrorLoss (MLCReductionType reductionType, float weight);

		[Static]
		[Export ("meanSquaredErrorLossWithReductionType:weights:")]
		MLCLossLayer CreateMeanSquaredErrorLoss (MLCReductionType reductionType, [NullAllowed] MLCTensor weights);

		[Static]
		[Export ("hingeLossWithReductionType:weight:")]
		MLCLossLayer CreateHingeLoss (MLCReductionType reductionType, float weight);

		[Static]
		[Export ("hingeLossWithReductionType:weights:")]
		MLCLossLayer CreateHingeLoss (MLCReductionType reductionType, [NullAllowed] MLCTensor weights);

		[Static]
		[Export ("cosineDistanceLossWithReductionType:weight:")]
		MLCLossLayer CreateCosineDistanceLoss (MLCReductionType reductionType, float weight);

		[Static]
		[Export ("cosineDistanceLossWithReductionType:weights:")]
		MLCLossLayer CreateCosineDistanceLoss (MLCReductionType reductionType, [NullAllowed] MLCTensor weights);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject), Name = "MLCLSTMDescriptor")]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCLstmDescriptor : NSCopying {

		[Export ("inputSize")]
		nuint InputSize { get; }

		[Export ("hiddenSize")]
		nuint HiddenSize { get; }

		[Export ("layerCount")]
		nuint LayerCount { get; }

		[Export ("usesBiases")]
		bool UsesBiases { get; }

		[Export ("batchFirst")]
		bool BatchFirst { get; }

		[Export ("isBidirectional")]
		bool IsBidirectional { get; }

		[Export ("returnsSequences")]
		bool ReturnsSequences { get; }

		[Export ("dropout")]
		float Dropout { get; }

		[Export ("resultMode")]
		MLCLstmResultMode ResultMode { get; }

		[Static]
		[Export ("descriptorWithInputSize:hiddenSize:layerCount:")]
		MLCLstmDescriptor Create (nuint inputSize, nuint hiddenSize, nuint layerCount);

		[Static]
		[Export ("descriptorWithInputSize:hiddenSize:layerCount:usesBiases:isBidirectional:dropout:")]
		MLCLstmDescriptor Create (nuint inputSize, nuint hiddenSize, nuint layerCount, bool usesBiases, bool isBidirectional, float dropout);

		[Static]
		[Export ("descriptorWithInputSize:hiddenSize:layerCount:usesBiases:batchFirst:isBidirectional:dropout:")]
		MLCLstmDescriptor Create (nuint inputSize, nuint hiddenSize, nuint layerCount, bool usesBiases, bool batchFirst, bool isBidirectional, float dropout);

		[Static]
		[Export ("descriptorWithInputSize:hiddenSize:layerCount:usesBiases:batchFirst:isBidirectional:returnsSequences:dropout:")]
		MLCLstmDescriptor Create (nuint inputSize, nuint hiddenSize, nuint layerCount, bool usesBiases, bool batchFirst, bool isBidirectional, bool returnsSequences, float dropout);

		[Static]
		[Export ("descriptorWithInputSize:hiddenSize:layerCount:usesBiases:batchFirst:isBidirectional:returnsSequences:dropout:resultMode:")]
		MLCLstmDescriptor Create (nuint inputSize, nuint hiddenSize, nuint layerCount, bool usesBiases, bool batchFirst, bool isBidirectional, bool returnsSequences, float dropout, MLCLstmResultMode resultMode);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer), Name = "MLCLSTMLayer")]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCLstmLayer {

		[Export ("descriptor", ArgumentSemantic.Copy)]
		MLCLstmDescriptor Descriptor { get; }

		[Export ("gateActivations", ArgumentSemantic.Copy)]
		MLCActivationDescriptor [] GateActivations { get; }

		[Export ("outputResultActivation", ArgumentSemantic.Copy)]
		MLCActivationDescriptor OutputResultActivation { get; }

		[Export ("inputWeights", ArgumentSemantic.Retain)]
		MLCTensor [] InputWeights { get; }

		[Export ("hiddenWeights", ArgumentSemantic.Retain)]
		MLCTensor [] HiddenWeights { get; }

		[NullAllowed, Export ("peepholeWeights", ArgumentSemantic.Retain)]
		MLCTensor [] PeepholeWeights { get; }

		[NullAllowed, Export ("biases", ArgumentSemantic.Retain)]
		MLCTensor [] Biases { get; }

		[Export ("inputWeightsParameters", ArgumentSemantic.Retain)]
		MLCTensorParameter [] InputWeightsParameters { get; }

		[Export ("hiddenWeightsParameters", ArgumentSemantic.Retain)]
		MLCTensorParameter [] HiddenWeightsParameters { get; }

		[NullAllowed, Export ("peepholeWeightsParameters", ArgumentSemantic.Retain)]
		MLCTensorParameter [] PeepholeWeightsParameters { get; }

		[NullAllowed, Export ("biasesParameters", ArgumentSemantic.Retain)]
		MLCTensorParameter [] BiasesParameters { get; }

		[Static]
		[Export ("layerWithDescriptor:inputWeights:hiddenWeights:biases:")]
		[return: NullAllowed]
		MLCLstmLayer Create (MLCLstmDescriptor descriptor, MLCTensor [] inputWeights, MLCTensor [] hiddenWeights, [NullAllowed] MLCTensor [] biases);

		[Static]
		[Export ("layerWithDescriptor:inputWeights:hiddenWeights:peepholeWeights:biases:")]
		[return: NullAllowed]
		MLCLstmLayer Create (MLCLstmDescriptor descriptor, MLCTensor [] inputWeights, MLCTensor [] hiddenWeights, [NullAllowed] MLCTensor [] peepholeWeights, [NullAllowed] MLCTensor [] biases);

		[Static]
		[Export ("layerWithDescriptor:inputWeights:hiddenWeights:peepholeWeights:biases:gateActivations:outputResultActivation:")]
		[return: NullAllowed]
		MLCLstmLayer Create (MLCLstmDescriptor descriptor, MLCTensor [] inputWeights, MLCTensor [] hiddenWeights, [NullAllowed] MLCTensor [] peepholeWeights, [NullAllowed] MLCTensor [] biases, MLCActivationDescriptor [] gateActivations, MLCActivationDescriptor outputResultActivation);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCMatMulDescriptor : NSCopying {

		[Export ("alpha")]
		float Alpha { get; }

		[Export ("transposesX")]
		bool TransposesX { get; }

		[Export ("transposesY")]
		bool TransposesY { get; }

		[Static]
		[Export ("descriptorWithAlpha:transposesX:transposesY:")]
		[return: NullAllowed]
		MLCMatMulDescriptor Create (float alpha, bool transposesX, bool transposesY);

		[Static]
		[Export ("descriptor")]
		MLCMatMulDescriptor Create ();
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCMatMulLayer {

		[Export ("descriptor", ArgumentSemantic.Copy)]
		MLCMatMulDescriptor Descriptor { get; }

		[Static]
		[Export ("layerWithDescriptor:")]
		[return: NullAllowed]
		MLCMatMulLayer Create (MLCMatMulDescriptor descriptor);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCMultiheadAttentionDescriptor : NSCopying {

		[Export ("modelDimension")]
		nuint ModelDimension { get; }

		[Export ("keyDimension")]
		nuint KeyDimension { get; }

		[Export ("valueDimension")]
		nuint ValueDimension { get; }

		[Export ("headCount")]
		nuint HeadCount { get; }

		[Export ("dropout")]
		float Dropout { get; }

		[Export ("hasBiases")]
		bool HasBiases { get; }

		[Export ("hasAttentionBiases")]
		bool HasAttentionBiases { get; }

		[Export ("addsZeroAttention")]
		bool AddsZeroAttention { get; }

		[Static]
		[Export ("descriptorWithModelDimension:keyDimension:valueDimension:headCount:dropout:hasBiases:hasAttentionBiases:addsZeroAttention:")]
		[return: NullAllowed]
		MLCMultiheadAttentionDescriptor Create (nuint modelDimension, nuint keyDimension, nuint valueDimension, nuint headCount, float dropout, bool hasBiases, bool hasAttentionBiases, bool addsZeroAttention);

		[Static]
		[Export ("descriptorWithModelDimension:headCount:")]
		MLCMultiheadAttentionDescriptor Create (nuint modelDimension, nuint headCount);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCMultiheadAttentionLayer {

		[Export ("descriptor", ArgumentSemantic.Copy)]
		MLCMultiheadAttentionDescriptor Descriptor { get; }

		[Export ("weights", ArgumentSemantic.Retain)]
		MLCTensor [] Weights { get; }

		[NullAllowed, Export ("biases", ArgumentSemantic.Retain)]
		MLCTensor [] Biases { get; }

		[NullAllowed, Export ("attentionBiases", ArgumentSemantic.Retain)]
		MLCTensor [] AttentionBiases { get; }

		[Export ("weightsParameters", ArgumentSemantic.Retain)]
		MLCTensorParameter [] WeightsParameters { get; }

		[NullAllowed, Export ("biasesParameters", ArgumentSemantic.Retain)]
		MLCTensorParameter [] BiasesParameters { get; }

		[Static]
		[Export ("layerWithDescriptor:weights:biases:attentionBiases:")]
		[return: NullAllowed]
		MLCMultiheadAttentionLayer Create (MLCMultiheadAttentionDescriptor descriptor, MLCTensor [] weights, [NullAllowed] MLCTensor [] biases, [NullAllowed] MLCTensor [] attentionBiases);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCPaddingLayer : NSCopying {

		[Export ("paddingType")]
		MLCPaddingType PaddingType { get; }

		[Export ("paddingLeft")]
		nuint PaddingLeft { get; }

		[Export ("paddingRight")]
		nuint PaddingRight { get; }

		[Export ("paddingTop")]
		nuint PaddingTop { get; }

		[Export ("paddingBottom")]
		nuint PaddingBottom { get; }

		[Export ("constantValue")]
		float ConstantValue { get; }

		[Static]
		[Export ("layerWithReflectionPadding:")]
		MLCPaddingLayer CreateReflectionPadding ([BindAs (typeof (nuint []))] NSNumber [] padding);

		[Static]
		[Export ("layerWithSymmetricPadding:")]
		MLCPaddingLayer CreateSymmetricPadding ([BindAs (typeof (nuint []))] NSNumber [] padding);

		[Static]
		[Export ("layerWithZeroPadding:")]
		MLCPaddingLayer CreateZeroPadding ([BindAs (typeof (nuint []))] NSNumber [] padding);

		[Static]
		[Export ("layerWithConstantPadding:constantValue:")]
		MLCPaddingLayer CreateConstantPadding ([BindAs (typeof (nuint []))] NSNumber [] padding, float constantValue);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCPoolingDescriptor : NSCopying {

		[Export ("poolingType")]
		MLCPoolingType PoolingType { get; }

		[Export ("kernelWidth")]
		nuint KernelWidth { get; }

		[Export ("kernelHeight")]
		nuint KernelHeight { get; }

		[Export ("strideInX")]
		nuint StrideInX { get; }

		[Export ("strideInY")]
		nuint StrideInY { get; }

		[Export ("dilationRateInX")]
		nuint DilationRateInX { get; }

		[Export ("dilationRateInY")]
		nuint DilationRateInY { get; }

		[Export ("paddingPolicy")]
		MLCPaddingPolicy PaddingPolicy { get; }

		[Export ("paddingSizeInX")]
		nuint PaddingSizeInX { get; }

		[Export ("paddingSizeInY")]
		nuint PaddingSizeInY { get; }

		[Export ("countIncludesPadding")]
		bool CountIncludesPadding { get; }

		[Static]
		[Export ("poolingDescriptorWithType:kernelSize:stride:")]
		MLCPoolingDescriptor Create (MLCPoolingType poolingType, nuint kernelSize, nuint stride);

		[Static]
		[Export ("maxPoolingDescriptorWithKernelSizes:strides:paddingPolicy:paddingSizes:")]
		MLCPoolingDescriptor CreateMaxPooling ([BindAs (typeof (nuint []))] NSNumber [] kernelSizes, [BindAs (typeof (nuint []))] NSNumber [] strides, MLCPaddingPolicy paddingPolicy, [BindAs (typeof (nuint []))][NullAllowed] NSNumber [] paddingSizes);

		[Static]
		[Export ("maxPoolingDescriptorWithKernelSizes:strides:dilationRates:paddingPolicy:paddingSizes:")]
		MLCPoolingDescriptor CreateMaxPooling ([BindAs (typeof (nuint []))] NSNumber [] kernelSizes, [BindAs (typeof (nuint []))] NSNumber [] strides, [BindAs (typeof (nuint []))] NSNumber [] dilationRates, MLCPaddingPolicy paddingPolicy, [BindAs (typeof (nuint []))][NullAllowed] NSNumber [] paddingSizes);

		[Static]
		[Export ("averagePoolingDescriptorWithKernelSizes:strides:paddingPolicy:paddingSizes:countIncludesPadding:")]
		MLCPoolingDescriptor CreateAveragePooling ([BindAs (typeof (nuint []))] NSNumber [] kernelSizes, [BindAs (typeof (nuint []))] NSNumber [] strides, MLCPaddingPolicy paddingPolicy, [BindAs (typeof (nuint []))][NullAllowed] NSNumber [] paddingSizes, bool countIncludesPadding);

		[Static]
		[Export ("averagePoolingDescriptorWithKernelSizes:strides:dilationRates:paddingPolicy:paddingSizes:countIncludesPadding:")]
		MLCPoolingDescriptor CreateAveragePooling ([BindAs (typeof (nuint []))] NSNumber [] kernelSizes, [BindAs (typeof (nuint []))] NSNumber [] strides, [BindAs (typeof (nuint []))] NSNumber [] dilationRates, MLCPaddingPolicy paddingPolicy, [BindAs (typeof (nuint []))][NullAllowed] NSNumber [] paddingSizes, bool countIncludesPadding);

		[Static]
		[Export ("l2NormPoolingDescriptorWithKernelSizes:strides:paddingPolicy:paddingSizes:")]
		MLCPoolingDescriptor CreateL2NormPooling ([BindAs (typeof (nuint []))] NSNumber [] kernelSizes, [BindAs (typeof (nuint []))] NSNumber [] strides, MLCPaddingPolicy paddingPolicy, [BindAs (typeof (nuint []))][NullAllowed] NSNumber [] paddingSizes);

		[Static]
		[Export ("l2NormPoolingDescriptorWithKernelSizes:strides:dilationRates:paddingPolicy:paddingSizes:")]
		MLCPoolingDescriptor CreateL2NormPooling ([BindAs (typeof (nuint []))] NSNumber [] kernelSizes, [BindAs (typeof (nuint []))] NSNumber [] strides, [BindAs (typeof (nuint []))] NSNumber [] dilationRates, MLCPaddingPolicy paddingPolicy, [BindAs (typeof (nuint []))][NullAllowed] NSNumber [] paddingSizes);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCPoolingLayer {

		[Export ("descriptor", ArgumentSemantic.Copy)]
		MLCPoolingDescriptor Descriptor { get; }

		[Static]
		[Export ("layerWithDescriptor:")]
		MLCPoolingLayer Create (MLCPoolingDescriptor descriptor);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCReductionLayer {

		[Export ("reductionType")]
		MLCReductionType ReductionType { get; }

		[Export ("dimension")]
		nuint Dimension { get; }

		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		[Export ("dimensions")]
		[BindAs (typeof (nuint []))]
		NSNumber [] Dimensions { get; }

		[Static]
		[Export ("layerWithReductionType:dimension:")]
		[return: NullAllowed]
		MLCReductionLayer Create (MLCReductionType reductionType, nuint dimension);

		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		[Static]
		[Export ("layerWithReductionType:dimensions:")]
		[return: NullAllowed]
		MLCReductionLayer Create (MLCReductionType reductionType, [BindAs (typeof (nuint []))] NSNumber [] dimensions);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCReshapeLayer {

		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		[Export ("shape", ArgumentSemantic.Copy)]
		[BindAs (typeof (nint []))]
		NSNumber [] Shape { get; }

		[Static]
		[Export ("layerWithShape:")]
		[return: NullAllowed]
		// swift uses `[Int]`
		MLCReshapeLayer Create ([BindAs (typeof (nint []))] NSNumber [] shape);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCOptimizer), Name = "MLCRMSPropOptimizer")]
	interface MLCRmsPropOptimizer : NSCopying {

		[Export ("momentumScale")]
		float MomentumScale { get; }

		[Export ("alpha")]
		float Alpha { get; }

		[Export ("epsilon")]
		float Epsilon { get; }

		[Export ("isCentered")]
		bool IsCentered { get; }

		[Static]
		[Export ("optimizerWithDescriptor:")]
		MLCRmsPropOptimizer Create (MLCOptimizerDescriptor optimizerDescriptor);

		[Static]
		[Export ("optimizerWithDescriptor:momentumScale:alpha:epsilon:isCentered:")]
		MLCRmsPropOptimizer Create (MLCOptimizerDescriptor optimizerDescriptor, float momentumScale, float alpha, float epsilon, bool isCentered);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCOptimizer), Name = "MLCSGDOptimizer")]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCSgdOptimizer : NSCopying {

		[Export ("momentumScale")]
		float MomentumScale { get; }

		[Export ("usesNesterovMomentum")]
		bool UsesNesterovMomentum { get; }

		[Static]
		[Export ("optimizerWithDescriptor:")]
		MLCSgdOptimizer Create (MLCOptimizerDescriptor optimizerDescriptor);

		[Static]
		[Export ("optimizerWithDescriptor:momentumScale:usesNesterovMomentum:")]
		MLCSgdOptimizer Create (MLCOptimizerDescriptor optimizerDescriptor, float momentumScale, bool usesNesterovMomentum);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCSliceLayer {

		[Export ("start", ArgumentSemantic.Copy)]
		[BindAs (typeof (nint []))] // swift `[Int]`
		NSNumber [] Start { get; }

		[Export ("end", ArgumentSemantic.Copy)]
		[BindAs (typeof (nint []))] // swift `[Int]`
		NSNumber [] End { get; }

		[NullAllowed]
		[Export ("stride", ArgumentSemantic.Copy)]
		[BindAs (typeof (nint []))] // swift `[Int]?`
		NSNumber [] Stride { get; }

		[Static]
		[Export ("sliceLayerWithStart:end:stride:")]
		[return: NullAllowed]
		MLCSliceLayer Create ([BindAs (typeof (nint []))] NSNumber [] start, [BindAs (typeof (nint []))] NSNumber [] end, [BindAs (typeof (nint []))][NullAllowed] NSNumber [] stride);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCSoftmaxLayer {

		[Export ("operation")]
		MLCSoftmaxOperation Operation { get; }

		[Export ("dimension")]
		nuint Dimension { get; }

		[Static]
		[Export ("layerWithOperation:")]
		MLCSoftmaxLayer Create (MLCSoftmaxOperation operation);

		[Static]
		[Export ("layerWithOperation:dimension:")]
		MLCSoftmaxLayer Create (MLCSoftmaxOperation operation, nuint dimension);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCSplitLayer {

		[Export ("dimension")]
		nuint Dimension { get; }

		[Export ("splitCount")]
		nuint SplitCount { get; }

		[NullAllowed]
		[Export ("splitSectionLengths", ArgumentSemantic.Copy)]
		[BindAs (typeof (nint []))] // swift `[Int]`
		NSNumber [] SplitSectionLengths { get; }

		[Static]
		[Export ("layerWithSplitCount:dimension:")]
		MLCSplitLayer Create (nuint splitCount, nuint dimension);

		[Static]
		[Export ("layerWithSplitSectionLengths:dimension:")]
		MLCSplitLayer Create ([BindAs (typeof (nint []))] NSNumber [] splitSectionLengths, nuint dimension);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCTransposeLayer {

		[Export ("dimensions", ArgumentSemantic.Copy)]
		[BindAs (typeof (nint []))] // swift `[Int]`
		NSNumber [] Dimensions { get; }

		[Static]
		[Export ("layerWithDimensions:")]
		[return: NullAllowed]
		MLCTransposeLayer Create ([BindAs (typeof (nint []))] NSNumber [] dimensions);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCUpsampleLayer {

		[Export ("shape", ArgumentSemantic.Copy)]
		[BindAs (typeof (nint []))] // swift `[Int]`
		NSNumber [] Shape { get; }

		[Export ("sampleMode")]
		MLCSampleMode SampleMode { get; }

		[Export ("alignsCorners")]
		bool AlignsCorners { get; }

		[Static]
		[Export ("layerWithShape:")]
		[return: NullAllowed]
		MLCUpsampleLayer Create ([BindAs (typeof (nint []))] NSNumber [] shape);

		[Static]
		[Export ("layerWithShape:sampleMode:alignsCorners:")]
		[return: NullAllowed]
		MLCUpsampleLayer Create ([BindAs (typeof (nint []))] NSNumber [] shape, MLCSampleMode sampleMode, bool alignsCorners);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject), Name = "MLCYOLOLossDescriptor")]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCYoloLossDescriptor : NSCopying {

		[Export ("anchorBoxCount")]
		nuint AnchorBoxCount { get; }

		[Export ("anchorBoxes", ArgumentSemantic.Copy)]
		NSData AnchorBoxes { get; }

		[Export ("shouldRescore")]
		bool ShouldRescore { get; set; }

		[Export ("scaleSpatialPositionLoss")]
		float ScaleSpatialPositionLoss { get; set; }

		[Export ("scaleSpatialSizeLoss")]
		float ScaleSpatialSizeLoss { get; set; }

		[Export ("scaleNoObjectConfidenceLoss")]
		float ScaleNoObjectConfidenceLoss { get; set; }

		[Export ("scaleObjectConfidenceLoss")]
		float ScaleObjectConfidenceLoss { get; set; }

		[Export ("scaleClassLoss")]
		float ScaleClassLoss { get; set; }

		[Export ("minimumIOUForObjectPresence")]
		float MinimumIouForObjectPresence { get; set; }

		[Export ("maximumIOUForObjectAbsence")]
		float MaximumIouForObjectAbsence { get; set; }

		[Static]
		[Export ("descriptorWithAnchorBoxes:anchorBoxCount:")]
		MLCYoloLossDescriptor Create (NSData anchorBoxes, nuint anchorBoxCount);
	}

	[iOS (14, 0)]
	[TV (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCLossLayer), Name = "MLCYOLOLossLayer")]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[DisableDefaultCtor]
	interface MLCYoloLossLayer {

		[Export ("yoloLossDescriptor", ArgumentSemantic.Copy)]
		MLCYoloLossDescriptor YoloLossDescriptor { get; }

		[Static]
		[Export ("layerWithDescriptor:")]
		MLCYoloLossLayer Create (MLCYoloLossDescriptor lossDescriptor);
	}

	/// <summary>Receives the results and execution time of a graph operation.</summary>
	/// <param name="resultTensor">The result tensor.</param>
	/// <param name="error">The error, if the operation failed.</param>
	/// <param name="executionTime">The execution time, in seconds.</param>
	delegate void MLCGraphCompletionHandler ([NullAllowed] MLCTensor resultTensor, [NullAllowed] NSError error, /* NSTimeInterval */ double executionTime);

	[TV (14, 0), iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCTensorOptimizerDeviceData : NSCopying {
	}

	[TV (14, 0), iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCGraph {

		[NullAllowed, Export ("device", ArgumentSemantic.Retain)]
		MLCDevice Device { get; }

		[Export ("layers")]
		MLCLayer [] Layers { get; }

		[Static]
		[Export ("graph")]
		MLCGraph Create ();

		[Export ("summarizedDOTDescription")]
		string SummarizedDotDescription { get; }

		[Export ("nodeWithLayer:source:")]
		[return: NullAllowed]
		MLCTensor CreateNode (MLCLayer layer, MLCTensor source);

		[Export ("nodeWithLayer:sources:")]
		[return: NullAllowed]
		MLCTensor CreateNode (MLCLayer layer, MLCTensor [] sources);

		[Export ("nodeWithLayer:sources:disableUpdate:")]
		[return: NullAllowed]
		MLCTensor CreateNode (MLCLayer layer, MLCTensor [] sources, bool disableUpdate);

		[Export ("nodeWithLayer:sources:lossLabels:")]
		[return: NullAllowed]
		MLCTensor CreateNode (MLCLayer layer, MLCTensor [] sources, MLCTensor [] lossLabels);

		[Export ("splitWithSource:splitCount:dimension:")]
		[return: NullAllowed]
		MLCTensor [] Split (MLCTensor source, nuint splitCount, nuint dimension);

		[Export ("splitWithSource:splitSectionLengths:dimension:")]
		[return: NullAllowed]
		MLCTensor [] Split (MLCTensor source, [BindAs (typeof (nuint []))] NSNumber [] splitSectionLengths, nuint dimension);

		[Export ("concatenateWithSources:dimension:")]
		[return: NullAllowed]
		MLCTensor Concatenate (MLCTensor [] sources, nuint dimension);

		[Export ("reshapeWithShape:source:")]
		[return: NullAllowed]
		// swift `[Int]`
		MLCTensor Reshape ([BindAs (typeof (nint []))] NSNumber [] shape, MLCTensor source);

		[Export ("transposeWithDimensions:source:")]
		[return: NullAllowed]
		// swift `[Int]`
		MLCTensor Transpose ([BindAs (typeof (nint []))] NSNumber [] dimensions, MLCTensor source);

		[Export ("bindAndWriteData:forInputs:toDevice:batchSize:synchronous:")]
		bool BindAndWrite (NSDictionary<NSString, MLCTensorData> inputsData, NSDictionary<NSString, MLCTensor> inputTensors, MLCDevice device, nuint batchSize, bool synchronous);

		[Export ("bindAndWriteData:forInputs:toDevice:synchronous:")]
		bool BindAndWrite (NSDictionary<NSString, MLCTensorData> inputsData, NSDictionary<NSString, MLCTensor> inputTensors, MLCDevice device, bool synchronous);

		[Export ("sourceTensorsForLayer:")]
		MLCTensor [] GetSourceTensors (MLCLayer layer);

		[Export ("resultTensorsForLayer:")]
		MLCTensor [] GetResultTensors (MLCLayer layer);

		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		[Export ("gatherWithDimension:source:indices:")]
		[return: NullAllowed]
		MLCTensor Gather (nuint dimension, MLCTensor source, MLCTensor indices);

		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		[Export ("scatterWithDimension:source:indices:copyFrom:reductionType:")]
		[return: NullAllowed]
		MLCTensor Scatter (nuint dimension, MLCTensor source, MLCTensor indices, MLCTensor copyFrom, MLCReductionType reductionType);

		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		[Export ("selectWithSources:condition:")]
		[return: NullAllowed]
		MLCTensor Select (MLCTensor [] sources, MLCTensor condition);
	}

	[TV (14, 0), iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCGraph))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCTrainingGraph {

		[NullAllowed, Export ("optimizer", ArgumentSemantic.Retain)]
		MLCOptimizer Optimizer { get; }

		[Export ("deviceMemorySize")]
		nuint DeviceMemorySize { get; }

		[Static]
		[Export ("graphWithGraphObjects:lossLayer:optimizer:")]
		MLCTrainingGraph Create (MLCGraph [] graphObjects, [NullAllowed] MLCLayer lossLayer, [NullAllowed] MLCOptimizer optimizer);

		[Export ("addInputs:lossLabels:")]
		bool AddInputs (NSDictionary<NSString, MLCTensor> inputs, [NullAllowed] NSDictionary<NSString, MLCTensor> lossLabels);

		[Export ("addInputs:lossLabels:lossLabelWeights:")]
		bool AddInputs (NSDictionary<NSString, MLCTensor> inputs, [NullAllowed] NSDictionary<NSString, MLCTensor> lossLabels, [NullAllowed] NSDictionary<NSString, MLCTensor> lossLabelWeights);

		[Export ("addOutputs:")]
		bool AddOutputs (NSDictionary<NSString, MLCTensor> outputs);

		[Export ("stopGradientForTensors:")]
		bool StopGradient (MLCTensor [] tensors);

		[Export ("compileWithOptions:device:")]
		bool Compile (MLCGraphCompilationOptions options, MLCDevice device);

		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		[Export ("compileWithOptions:device:inputTensors:inputTensorsData:")]
		bool Compile (MLCGraphCompilationOptions options, MLCDevice device, [NullAllowed] NSDictionary<NSString, MLCTensor> inputTensors, [NullAllowed] NSDictionary<NSString, MLCTensorData> inputTensorsData);

		[Export ("compileOptimizer:")]
		bool Compile (MLCOptimizer optimizer);

		[Export ("linkWithGraphs:")]
		bool Link (MLCTrainingGraph [] graphs);

		[Export ("sourceGradientTensorsForLayer:")]
		MLCTensor [] GetSourceGradientTensors (MLCLayer layer);

		[Export ("resultGradientTensorsForLayer:")]
		MLCTensor [] GetResultGradientTensors (MLCLayer layer);

		[Export ("gradientDataForParameter:layer:")]
		[return: NullAllowed]
		NSData GetGradientData (MLCTensor parameter, MLCLayer layer);

		[Export ("allocateUserGradientForTensor:")]
		[return: NullAllowed]
		MLCTensor AllocateUserGradient (MLCTensor tensor);

		[Async (ResultTypeName = "MLCGraphCompletionResult")]
		[Export ("executeWithInputsData:lossLabelsData:lossLabelWeightsData:batchSize:options:completionHandler:")]
		bool Execute (NSDictionary<NSString, MLCTensorData> inputsData, [NullAllowed] NSDictionary<NSString, MLCTensorData> lossLabelsData, [NullAllowed] NSDictionary<NSString, MLCTensorData> lossLabelWeightsData, nuint batchSize, MLCExecutionOptions options, [NullAllowed] MLCGraphCompletionHandler completionHandler);

		[Async (ResultTypeName = "MLCGraphCompletionResult")]
		[Export ("executeWithInputsData:lossLabelsData:lossLabelWeightsData:outputsData:batchSize:options:completionHandler:")]
		bool Execute (NSDictionary<NSString, MLCTensorData> inputsData, [NullAllowed] NSDictionary<NSString, MLCTensorData> lossLabelsData, [NullAllowed] NSDictionary<NSString, MLCTensorData> lossLabelWeightsData, [NullAllowed] NSDictionary<NSString, MLCTensorData> outputsData, nuint batchSize, MLCExecutionOptions options, [NullAllowed] MLCGraphCompletionHandler completionHandler);

		[Async (ResultTypeName = "MLCGraphCompletionResult")]
		[Export ("executeForwardWithBatchSize:options:completionHandler:")]
		bool ExecuteForward (nuint batchSize, MLCExecutionOptions options, [NullAllowed] MLCGraphCompletionHandler completionHandler);

		[Async (ResultTypeName = "MLCGraphCompletionResult")]
		[Export ("executeForwardWithBatchSize:options:outputsData:completionHandler:")]
		bool ExecuteForward (nuint batchSize, MLCExecutionOptions options, [NullAllowed] NSDictionary<NSString, MLCTensorData> outputsData, [NullAllowed] MLCGraphCompletionHandler completionHandler);

		[Async (ResultTypeName = "MLCGraphCompletionResult")]
		[Export ("executeGradientWithBatchSize:options:completionHandler:")]
		bool ExecuteGradient (nuint batchSize, MLCExecutionOptions options, [NullAllowed] MLCGraphCompletionHandler completionHandler);

		[Async (ResultTypeName = "MLCGraphCompletionResult")]
		[Export ("executeGradientWithBatchSize:options:outputsData:completionHandler:")]
		bool ExecuteGradient (nuint batchSize, MLCExecutionOptions options, [NullAllowed] NSDictionary<NSString, MLCTensorData> outputsData, [NullAllowed] MLCGraphCompletionHandler completionHandler);

		[Async (ResultTypeName = "MLCGraphCompletionResult")]
		[Export ("executeOptimizerUpdateWithOptions:completionHandler:")]
		bool ExecuteOptimizerUpdate (MLCExecutionOptions options, [NullAllowed] MLCGraphCompletionHandler completionHandler);

		[Export ("synchronizeUpdates")]
		void SynchronizeUpdates ();

		[Export ("setTrainingTensorParameters:")]
		bool SetTrainingTensorParameters (MLCTensorParameter [] parameters);

		[Export ("gradientTensorForInput:")]
		[return: NullAllowed]
		MLCTensor GetGradientTensor (MLCTensor input);

		[iOS (14, 2)]
		[TV (14, 2)]
		[MacCatalyst (14, 2)]
		[Export ("bindOptimizerData:deviceData:withTensor:")]
		bool BindOptimizer (MLCTensorData [] data, [NullAllowed] MLCTensorOptimizerDeviceData [] deviceData, MLCTensor tensor);
	}

	[TV (14, 0), iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (MLCGraph))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCInferenceGraph {

		[Export ("deviceMemorySize")]
		nuint DeviceMemorySize { get; }

		[Static]
		[Export ("graphWithGraphObjects:")]
		MLCInferenceGraph Create (MLCGraph [] graphObjects);

		[Export ("addInputs:")]
		bool AddInputs (NSDictionary<NSString, MLCTensor> inputs);

		[Export ("addInputs:lossLabels:lossLabelWeights:")]
		bool AddInputs (NSDictionary<NSString, MLCTensor> inputs, [NullAllowed] NSDictionary<NSString, MLCTensor> lossLabels, [NullAllowed] NSDictionary<NSString, MLCTensor> lossLabelWeights);

		[Export ("addOutputs:")]
		bool AddOutputs (NSDictionary<NSString, MLCTensor> outputs);

		[Export ("compileWithOptions:device:")]
		bool Compile (MLCGraphCompilationOptions options, MLCDevice device);

		[TV (14, 5)]
		[iOS (14, 5)]
		[MacCatalyst (14, 5)]
		[Export ("compileWithOptions:device:inputTensors:inputTensorsData:")]
		bool Compile (MLCGraphCompilationOptions options, MLCDevice device, [NullAllowed] NSDictionary<NSString, MLCTensor> inputTensors, [NullAllowed] NSDictionary<NSString, MLCTensorData> inputTensorsData);

		[Export ("linkWithGraphs:")]
		bool Link (MLCInferenceGraph [] graphs);

		[Async (ResultTypeName = "MLCGraphCompletionResult")]
		[Export ("executeWithInputsData:batchSize:options:completionHandler:")]
		bool Execute (NSDictionary<NSString, MLCTensorData> inputsData, nuint batchSize, MLCExecutionOptions options, [NullAllowed] MLCGraphCompletionHandler completionHandler);

		[Async (ResultTypeName = "MLCGraphCompletionResult")]
		[Export ("executeWithInputsData:outputsData:batchSize:options:completionHandler:")]
		bool Execute (NSDictionary<NSString, MLCTensorData> inputsData, [NullAllowed] NSDictionary<NSString, MLCTensorData> outputsData, nuint batchSize, MLCExecutionOptions options, [NullAllowed] MLCGraphCompletionHandler completionHandler);

		[Async (ResultTypeName = "MLCGraphCompletionResult")]
		[Export ("executeWithInputsData:lossLabelsData:lossLabelWeightsData:batchSize:options:completionHandler:")]
		bool Execute (NSDictionary<NSString, MLCTensorData> inputsData, [NullAllowed] NSDictionary<NSString, MLCTensorData> lossLabelsData, [NullAllowed] NSDictionary<NSString, MLCTensorData> lossLabelWeightsData, nuint batchSize, MLCExecutionOptions options, [NullAllowed] MLCGraphCompletionHandler completionHandler);

		[Async (ResultTypeName = "MLCGraphCompletionResult")]
		[Export ("executeWithInputsData:lossLabelsData:lossLabelWeightsData:outputsData:batchSize:options:completionHandler:")]
		bool Execute (NSDictionary<NSString, MLCTensorData> inputsData, [NullAllowed] NSDictionary<NSString, MLCTensorData> lossLabelsData, [NullAllowed] NSDictionary<NSString, MLCTensorData> lossLabelWeightsData, [NullAllowed] NSDictionary<NSString, MLCTensorData> outputsData, nuint batchSize, MLCExecutionOptions options, [NullAllowed] MLCGraphCompletionHandler completionHandler);
	}

	/// <summary>Enumerates the comparison and logical operations of a layer.</summary>
	[TV (14, 5)]
	[iOS (14, 5)]
	[MacCatalyst (14, 5)]
	enum MLCComparisonOperation {
		/// <summary>Equal to.</summary>
		Equal = 0,
		/// <summary>Not equal to.</summary>
		NotEqual = 1,
		/// <summary>Less than.</summary>
		Less = 2,
		/// <summary>Greater than.</summary>
		Greater = 3,
		/// <summary>Less than or equal to.</summary>
		LessOrEqual = 4,
		/// <summary>Greater than or equal to.</summary>
		GreaterOrEqual = 5,
		/// <summary>Logical AND.</summary>
		LogicalAnd = 6,
		/// <summary>Logical OR.</summary>
		LogicalOr = 7,
		/// <summary>Logical NOT.</summary>
		LogicalNot = 8,
		/// <summary>Logical NAND.</summary>
		LogicalNand = 9,
		/// <summary>Logical NOR.</summary>
		LogicalNor = 10,
		/// <summary>Logical XOR.</summary>
		LogicalXor = 11,
	}

	[TV (14, 5)]
	[iOS (14, 5)]
	[MacCatalyst (14, 5)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCComparisonLayer {

		[Export ("operation")]
		MLCComparisonOperation Operation { get; }

		[Static]
		[Export ("layerWithOperation:")]
		MLCComparisonLayer Create (MLCComparisonOperation operation);
	}

	[TV (14, 5)]
	[iOS (14, 5)]
	[MacCatalyst (14, 5)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCGatherLayer {

		[Export ("dimension")]
		nuint Dimension { get; }

		[Static]
		[Export ("layerWithDimension:")]
		MLCGatherLayer Create (nuint dimension);
	}

	[TV (14, 5)]
	[iOS (14, 5)]
	[MacCatalyst (14, 5)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCScatterLayer {

		[Export ("dimension")]
		nuint Dimension { get; }

		[Export ("reductionType")]
		MLCReductionType ReductionType { get; }

		[Static]
		[Export ("layerWithDimension:reductionType:")]
		[return: NullAllowed]
		MLCScatterLayer Create (nuint dimension, MLCReductionType reductionType);
	}

	[TV (14, 5)]
	[iOS (14, 5)]
	[MacCatalyst (14, 5)]
	[BaseType (typeof (MLCLayer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCSelectionLayer {

		[Static]
		[Export ("layer")]
		MLCSelectionLayer Create ();
	}

	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCPlatform {

		[Static]
		[Export ("setRNGSeedTo:")]
		void SetRngSeed ([BindAs (typeof (nuint))] NSNumber seed);

#if XAMCORE_5_0
		[return: BindAs (typeof (nuint?)), NullAllowed]
#else
		[return: BindAs (typeof (nuint)), NullAllowed]
#endif
		[Static]
		[Export ("getRNGseed")]
		NSNumber GetRngSeed ();
	}

	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (MLCOptimizer))]
	[DisableDefaultCtor]
	[Deprecated (PlatformName.MacOSX, 14, 3, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.iOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.TvOS, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 4, message: "Use the Metal Performance Shaders Graph or the Accelerate framework (BNNS) instead.")]
	interface MLCAdamWOptimizer : NSCopying {
		[Export ("beta1")]
		float Beta1 { get; }

		[Export ("beta2")]
		float Beta2 { get; }

		[Export ("epsilon")]
		float Epsilon { get; }

		[Export ("usesAMSGrad")]
		bool UsesAmsGrad { get; }

		[Export ("timeStep")]
		nuint TimeStep { get; }

		[Static]
		[Export ("optimizerWithDescriptor:")]
		MLCAdamWOptimizer GetOptimizer (MLCOptimizerDescriptor optimizerDescriptor);

		[Static]
		[Export ("optimizerWithDescriptor:beta1:beta2:epsilon:usesAMSGrad:timeStep:")]
		MLCAdamWOptimizer GetOptimizer (MLCOptimizerDescriptor optimizerDescriptor, float beta1, float beta2, float epsilon, bool usesAmsGrad, nuint timeStep);
	}

}
