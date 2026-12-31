using CoreAnimation;
using CoreGraphics;
using Metal;
using ModelIO;

#if MONOMAC
using AppKit;
using XView = AppKit.NSView;
#else
using XView = UIKit.UIView;
#endif

namespace MetalKit {

#if !MONOMAC
	// stubs to ease compilation using [NoiOS], [NoTV]
	interface NSDisplayGamut { }
#endif

	/// <summary>Static class that contains MetalKit constants related to MetalKit Model errors.</summary>
	[Static]
	interface MTKModel {

		/// <summary>Gets the error domain where mesh initialization errors are reported.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("MTKModelErrorDomain")]
		NSString ErrorDomain { get; }

		/// <summary>Gets the key that is used to retrieve error information from the <see cref="Foundation.NSError.UserInfo" /> property of a MetalKit initialization error.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("MTKModelErrorKey")]
		NSString ErrorKey { get; }
	}

	/// <summary>A <see cref="XView" /> that is Metal-aware.</summary>
	///     
	///     <related type="externalDocumentation" href="https://developer.apple.com/library/ios/documentation/MetalKit/Reference/MTKView_ClassReference/index.html">Apple documentation for <c>MTKView</c></related>
	[BaseType (typeof (XView))]
	interface MTKView : NSCoding, CALayerDelegate {
		[Export ("initWithFrame:device:")]
		[DesignatedInitializer]
		NativeHandle Constructor (CGRect frameRect, [NullAllowed] IMTLDevice device);

		/// <summary>An instance of the MetalKit.IMTKViewDelegate model class which acts as the class delegate.</summary>
		///         <value>The instance of the MetalKit.IMTKViewDelegate model class</value>
		///         <remarks>
		///           <para>The delegate instance assigned to this object will be used to handle events or provide data on demand to this class.</para>
		///           <para>When setting the Delegate or WeakDelegate values events will be delivered to the specified instance instead of being delivered to the C#-style events</para>
		///           <para>This is the strongly typed version of the object, developers should use the WeakDelegate property instead if they want to merely assign a class derived from NSObject that has been decorated with [Export] attributes.</para>
		///         </remarks>
		[Wrap ("WeakDelegate")]
		[NullAllowed]
		IMTKViewDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		[NullAllowed, Export ("device", ArgumentSemantic.Retain)]
		IMTLDevice Device { get; set; }

		[NullAllowed, Export ("currentDrawable")]
		ICAMetalDrawable CurrentDrawable { get; }

		[Export ("framebufferOnly")]
		bool FramebufferOnly { get; set; }

		[Export ("presentsWithTransaction")]
		bool PresentsWithTransaction { get; set; }

		[Export ("colorPixelFormat", ArgumentSemantic.Assign)]
		MTLPixelFormat ColorPixelFormat { get; set; }

		[Export ("depthStencilPixelFormat", ArgumentSemantic.Assign)]
		MTLPixelFormat DepthStencilPixelFormat { get; set; }

		[Export ("sampleCount", ArgumentSemantic.Assign)]
		nuint SampleCount { get; set; }

		[Export ("clearColor", ArgumentSemantic.Assign)]
		MTLClearColor ClearColor { get; set; }

		[Export ("clearDepth")]
		double ClearDepth { get; set; }

		[Export ("clearStencil")]
		uint ClearStencil { get; set; }

		[NullAllowed, Export ("depthStencilTexture")]
		IMTLTexture DepthStencilTexture { get; }

		[NullAllowed, Export ("multisampleColorTexture")]
		IMTLTexture MultisampleColorTexture { get; }

		[Export ("releaseDrawables")]
		void ReleaseDrawables ();

		[NullAllowed, Export ("currentRenderPassDescriptor")]
		MTLRenderPassDescriptor CurrentRenderPassDescriptor { get; }

		[Export ("preferredFramesPerSecond", ArgumentSemantic.Assign)]
		nint PreferredFramesPerSecond { get; set; }

		[Export ("enableSetNeedsDisplay")]
		bool EnableSetNeedsDisplay { get; set; }

		[Export ("autoResizeDrawable")]
		bool AutoResizeDrawable { get; set; }

		[Export ("drawableSize", ArgumentSemantic.Assign)]
		CGSize DrawableSize { get; set; }

		/// <summary>Gets or sets a Boolean value that controls whether the draw loop is paused.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Export ("paused")]
		bool Paused { [Bind ("isPaused")] get; set; }

		[Export ("draw")]
		void Draw ();

		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		[NullAllowed, Export ("colorspace", ArgumentSemantic.Assign)]
		CGColorSpace ColorSpace { get; set; }

		[NullAllowed, Export ("preferredDevice")]
		IMTLDevice PreferredDevice { get; }

		[Export ("preferredDrawableSize")]
		CGSize PreferredDrawableSize { get; }

		[Export ("depthStencilAttachmentTextureUsage", ArgumentSemantic.Assign)]
		MTLTextureUsage DepthStencilAttachmentTextureUsage { get; set; }

		[Export ("multisampleColorAttachmentTextureUsage", ArgumentSemantic.Assign)]
		MTLTextureUsage MultisampleColorAttachmentTextureUsage { get; set; }

		[iOS (16, 0), TV (16, 0)]
		[Export ("depthStencilStorageMode", ArgumentSemantic.Assign)]
		MTLStorageMode DepthStencilStorageMode { get; set; }

		// Header says this property is not available in the simulator.
		[Mac (26, 0), iOS (26, 0), TV (26, 0), MacCatalyst (26, 0)]
		[Export ("currentMTL4RenderPassDescriptor"), NullAllowed]
		MTL4RenderPassDescriptor CurrentMtl4RenderPassDescriptor { get; }

		[Mac (26, 4), iOS (26, 4), TV (26, 4), MacCatalyst (26, 4)]
		[Export ("residencySet")]
		IMTLResidencySet ResidencySet { get; }
	}

	interface IMTKViewDelegate { }

	/// <summary>Delegate object for <see cref="MetalKit.MTKView" /> objects. Provides methods called when the view is drawn and laid out.</summary>
	///     
	///     <related type="externalDocumentation" href="https://developer.apple.com/library/ios/documentation/MetalKit/Reference/MTKViewDelegate_ProtocolReference/index.html">Apple documentation for <c>MTKViewDelegate</c></related>
	[Protocol, Model]
	[BaseType (typeof (NSObject))]
	interface MTKViewDelegate {
		/// <param name="view">To be added.</param>
		/// <param name="size">To be added.</param>
		/// <summary>Method to redraw the view when its layout is changed.</summary>
		/// <remarks>To be added.</remarks>
		[Abstract]
		[Export ("mtkView:drawableSizeWillChange:")]
		void DrawableSizeWillChange (MTKView view, CGSize size);

		/// <param name="view">To be added.</param>
		/// <summary>Method to draw the contents of the view.</summary>
		/// <remarks>To be added.</remarks>
		[Abstract]
		[Export ("drawInMTKView:")]
		void Draw (MTKView view);
	}

	/// <summary>Key and domain strings for working with texture loading errors.</summary>
	[Static]
	interface MTKTextureLoaderError {

		/// <summary>Gets the error domain where texture initialization errors are reported.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("MTKTextureLoaderErrorDomain")]
		NSString Domain { get; }

		/// <summary>Gets the key that is used to retrieve error information from the <see cref="Foundation.NSError.UserInfo" /> property of a texture initialization error.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		[Field ("MTKTextureLoaderErrorKey")]
		NSString Key { get; }
	}

	[Static, Internal]
	interface MTKTextureLoaderKeys {

		[Field ("MTKTextureLoaderOptionAllocateMipmaps")]
		NSString AllocateMipmapsKey { get; }

		[Field ("MTKTextureLoaderOptionGenerateMipmaps")]
		NSString GenerateMipmapsKey { get; }

		[Field ("MTKTextureLoaderOptionSRGB")]
		NSString SrgbKey { get; }

		[Field ("MTKTextureLoaderOptionTextureUsage")]
		NSString TextureUsageKey { get; }

		[Field ("MTKTextureLoaderOptionTextureCPUCacheMode")]
		NSString TextureCpuCacheModeKey { get; }

		[Field ("MTKTextureLoaderOptionTextureStorageMode")]
		NSString TextureStorageModeKey { get; }

		[Field ("MTKTextureLoaderOptionCubeLayout")]
		NSString CubeLayoutKey { get; }

		[Field ("MTKTextureLoaderOptionOrigin")]
		NSString OriginKey { get; }

		[iOS (17, 0), TV (17, 0)]
		[Field ("MTKTextureLoaderOptionLoadAsArray")]
		NSString LoadAsArrayKey { get; }

	}

	/// <summary>Specifies how the input image arranges the faces of a cube texture.</summary>
	enum MTKTextureLoaderCubeLayout {
		/// <summary>Reads six square faces stacked in one image, in +X, -X, +Y, -Y, +Z, -Z order from top to bottom.</summary>
		[Field ("MTKTextureLoaderCubeLayoutVertical")]
		Vertical,
	}

	/// <summary>Controls whether the texture loader flips the source image vertically.</summary>
	enum MTKTextureLoaderOrigin {
		/// <summary>Targets a top-left origin, flipping vertically if the source metadata specifies a bottom-left origin.</summary>
		[Field ("MTKTextureLoaderOriginTopLeft")]
		TopLeft,
		/// <summary>Targets a bottom-left origin, flipping vertically if the source metadata specifies a top-left origin.</summary>
		[Field ("MTKTextureLoaderOriginBottomLeft")]
		BottomLeft,
		/// <summary>Always flips the texture vertically, regardless of the source origin.</summary>
		[Field ("MTKTextureLoaderOriginFlippedVertically")]
		FlippedVertically,
	}

	/// <summary>Contains a dictionary of texture loading options and exposes them as discoverably named properties.</summary>
	[StrongDictionary ("MTKTextureLoaderKeys")]
	interface MTKTextureLoaderOptions {
		/// <summary>Gets a Boolean value that tells whether to allocate mipmap memory when loading the texture.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		bool AllocateMipmaps { get; set; }

		/// <summary>Gets a value that tells whether mipmaps will be created for the new texture.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		bool GenerateMipmaps { get; set; }

		/// <summary>Gets a Boolean value that tells whether the texture should be loaded from the sRGB color space.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		bool Srgb { get; set; }

		[iOS (17, 0), TV (17, 0)]
		bool LoadAsArray { get; set; }
	}

	/// <summary>Completion handler for textures loaded with <see cref="MetalKit.MTKTextureLoader" />.</summary>
	delegate void MTKTextureLoaderCallback ([NullAllowed] IMTLTexture texture, [NullAllowed] NSError error);

	delegate void MTKTextureLoaderArrayCallback (IMTLTexture [] textures, [NullAllowed] NSError error);

	/// <summary>Creates <see cref="Metal.IMTLTexture" /> objects from common image formats.</summary>
	///     
	///     <related type="externalDocumentation" href="https://developer.apple.com/library/ios/documentation/MetalKit/Reference/MTKTextureLoader_ClassReference/index.html">Apple documentation for <c>MTKTextureLoader</c></related>
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface MTKTextureLoader {
		[Export ("device")]
		IMTLDevice Device { get; }

		[Export ("initWithDevice:")]
		NativeHandle Constructor (IMTLDevice device);

		[Export ("newTextureWithContentsOfURL:options:completionHandler:"), Internal]
		void FromUrl (NSUrl url, [NullAllowed] NSDictionary options, MTKTextureLoaderCallback completionHandler);

		/// <param name="url">The location of the image data to load.</param>
		///         <param name="options">Options for loading the texture data.</param>
		///         <param name="completionHandler">A handler to run after the texture is loaded.</param>
		///         <summary>Creates a new Metal texture from the resource at the specified <paramref name="url" />.</summary>
		///         <remarks>To be added.</remarks>
		[Wrap ("FromUrl (url, options.GetDictionary (), completionHandler)")]
		[Async (XmlDocs = """
			<param name="url">The location of the image data to load.</param>
			<param name="options">Options for loading the texture data.</param>
			<summary>Creates a new Metal texture from the resource at the specified <paramref name="url" />, returning a task that provides the resulting texture.</summary>
			<returns>To be added.</returns>
			<remarks>To be added.</remarks>
			""")]
		void FromUrl (NSUrl url, [NullAllowed] MTKTextureLoaderOptions options, MTKTextureLoaderCallback completionHandler);

		[Export ("newTextureWithData:options:completionHandler:"), Internal]
		void FromData (NSData data, [NullAllowed] NSDictionary options, MTKTextureLoaderCallback completionHandler);

		/// <param name="data">The texture data.</param>
		///         <param name="options">Options for loading the texture data.</param>
		///         <param name="completionHandler">A handler to run after the texture is loaded.</param>
		///         <summary>Creates and returns a Metal texture from the specified image data and options, and runs a completion handler when it completes.</summary>
		///         <remarks>To be added.</remarks>
		[Wrap ("FromData (data, options.GetDictionary (), completionHandler)")]
		[Async (XmlDocs = """
			<param name="data">The texture data.</param>
			<param name="options">Options for loading the texture data.</param>
			<summary>Creates a Metal texture from the specified image data and options, returning a task that provides the resulting image.</summary>
			<returns>To be added.</returns>
			<remarks>To be added.</remarks>
			""")]
		void FromData (NSData data, [NullAllowed] MTKTextureLoaderOptions options, MTKTextureLoaderCallback completionHandler);

		[Export ("newTextureWithCGImage:options:completionHandler:"), Internal]
		void FromCGImage (CGImage cgImage, [NullAllowed] NSDictionary options, MTKTextureLoaderCallback completionHandler);

		/// <param name="cgImage">A Core Graphics image.</param>
		///         <param name="options">Options for loading the texture data.</param>
		///         <param name="completionHandler">A handler to run after the texture is loaded.</param>
		///         <summary>Creates and returns a Metal texture from the specified Core Graphics image and options, and runs a completion handler when it completes.</summary>
		///         <remarks>To be added.</remarks>
		[Wrap ("FromCGImage (cgImage, options.GetDictionary (), completionHandler)")]
		[Async (XmlDocs = """
			<param name="cgImage">A Core Graphics image.</param>
			<param name="options">Options for loading the texture data.</param>
			<summary>Asynchronously creates a Metal texture from the specified Core Graphics image and options, and returns a task that provides the resulting image.</summary>
			<returns>To be added.</returns>
			<remarks>To be added.</remarks>
			""")]
		void FromCGImage (CGImage cgImage, [NullAllowed] MTKTextureLoaderOptions options, MTKTextureLoaderCallback completionHandler);

		/// <summary>Loads a Metal texture from an image file.</summary>
		/// <param name="url">The location of the image file.</param>
		/// <param name="options">Texture loading options, or <see langword="null" /> to use the defaults.</param>
		/// <param name="error">On failure, contains the error; otherwise, <see langword="null" />.</param>
		/// <returns>The loaded texture, or <see langword="null" /> if loading fails.</returns>
		[Export ("newTextureWithContentsOfURL:options:error:"), Internal]
		[return: Release]
		[return: NullAllowed]
		IMTLTexture FromUrl (NSUrl url, [NullAllowed] NSDictionary options, out NSError error);

		/// <summary>Loads a Metal texture from an image file.</summary>
		/// <param name="url">The location of the image file.</param>
		/// <param name="options">Texture loading options, or <see langword="null" /> to use the defaults.</param>
		/// <param name="error">On failure, contains the error; otherwise, <see langword="null" />.</param>
		/// <returns>The loaded texture, or <see langword="null" /> if loading fails.</returns>
		[Wrap ("FromUrl (url, options.GetDictionary (), out error)")]
		[return: NullAllowed]
		IMTLTexture FromUrl (NSUrl url, [NullAllowed] MTKTextureLoaderOptions options, out NSError error);

		[Export ("newTexturesWithContentsOfURLs:options:completionHandler:")]
		[Async (XmlDocs = """
			<param name="urls">The locations of the image data to load.</param>
			<param name="options">Options for loading the texture data.
			          This parameter can be .</param>
			<summary>Creates an array of new Metal textures from the resources at the specified <paramref name="urls" />.</summary>
			<returns>
			          <para>A task that represents the asynchronous FromUrls operation.   The value of the TResult parameter is a <see cref="MetalKit.MTKTextureLoaderArrayCallback" />.</para>
			        </returns>
			<remarks>To be added.</remarks>
			""")]
		void FromUrls (NSUrl [] urls, [NullAllowed] NSDictionary options, MTKTextureLoaderArrayCallback completionHandler);

		/// <param name="urls">The locations of the image data to load.</param>
		///         <param name="options">Options for loading the texture data.</param>
		///         <param name="completionHandler">A handler to run after the texture is loaded.</param>
		///         <summary>Creates an array of new Metal textures from the resources at the specified <paramref name="urls" />.</summary>
		///         <remarks>To be added.</remarks>
		[Wrap ("FromUrls (urls, options.GetDictionary (), completionHandler)")]
		[Async (XmlDocs = """
			<param name="urls">The locations of the image data to load.</param>
			<param name="options">Options for loading the texture data.</param>
			<summary>Creates an array of new Metal textures from the resource sat the specified <paramref name="urls" />, returning a task that provides the resulting texture array.</summary>
			<returns>To be added.</returns>
			<remarks>To be added.</remarks>
			""")]
		void FromUrls (NSUrl [] urls, [NullAllowed] MTKTextureLoaderOptions options, MTKTextureLoaderArrayCallback completionHandler);

		/// <summary>Loads Metal textures from image files.</summary>
		/// <param name="urls">The locations of the image files.</param>
		/// <param name="options">Options applied to every texture, or <see langword="null" /> to use the defaults.</param>
		/// <param name="error">An error for one failed load, or <see langword="null" /> if all textures load successfully.</param>
		/// <returns>The loaded textures in the same order as <paramref name="urls" />, with <see langword="null" /> for each texture that could not be loaded.</returns>
		[Export ("newTexturesWithContentsOfURLs:options:error:")]
		[return: Release]
		IMTLTexture [] FromUrls (NSUrl [] urls, [NullAllowed] NSDictionary options, out NSError error);

		/// <summary>Loads Metal textures from image files.</summary>
		/// <param name="urls">The locations of the image files.</param>
		/// <param name="options">Options applied to every texture, or <see langword="null" /> to use the defaults.</param>
		/// <param name="error">An error for one failed load, or <see langword="null" /> if all textures load successfully.</param>
		/// <returns>The loaded textures in the same order as <paramref name="urls" />, with <see langword="null" /> for each texture that could not be loaded.</returns>
		[Wrap ("FromUrls (urls, options.GetDictionary (), out error)")]
		IMTLTexture [] FromUrls (NSUrl [] urls, [NullAllowed] MTKTextureLoaderOptions options, out NSError error);

		/// <summary>Creates a Metal texture from image data.</summary>
		/// <param name="data">The image data to load.</param>
		/// <param name="options">Texture loading options, or <see langword="null" /> to use the defaults.</param>
		/// <param name="error">On failure, contains the error; otherwise, <see langword="null" />.</param>
		/// <returns>The loaded texture, or <see langword="null" /> if loading fails.</returns>
		[Export ("newTextureWithData:options:error:"), Internal]
		[return: Release]
		[return: NullAllowed]
		IMTLTexture FromData (NSData data, [NullAllowed] NSDictionary options, out NSError error);

		/// <summary>Creates a Metal texture from image data.</summary>
		/// <param name="data">The image data to load.</param>
		/// <param name="options">Texture loading options, or <see langword="null" /> to use the defaults.</param>
		/// <param name="error">On failure, contains the error; otherwise, <see langword="null" />.</param>
		/// <returns>The loaded texture, or <see langword="null" /> if loading fails.</returns>
		[Wrap ("FromData (data, options.GetDictionary (), out error)")]
		[return: NullAllowed]
		IMTLTexture FromData (NSData data, [NullAllowed] MTKTextureLoaderOptions options, out NSError error);

		/// <summary>Creates a Metal texture from a Core Graphics image.</summary>
		/// <param name="cgImage">The image to load.</param>
		/// <param name="options">Texture loading options, or <see langword="null" /> to use the defaults.</param>
		/// <param name="error">On failure, contains the error; otherwise, <see langword="null" />.</param>
		/// <returns>The loaded texture, or <see langword="null" /> if loading fails.</returns>
		[Export ("newTextureWithCGImage:options:error:"), Internal]
		[return: Release]
		[return: NullAllowed]
		IMTLTexture FromCGImage (CGImage cgImage, [NullAllowed] NSDictionary options, out NSError error);

		/// <summary>Creates a Metal texture from a Core Graphics image.</summary>
		/// <param name="cgImage">The image to load.</param>
		/// <param name="options">Texture loading options, or <see langword="null" /> to use the defaults.</param>
		/// <param name="error">On failure, contains the error; otherwise, <see langword="null" />.</param>
		/// <returns>The loaded texture, or <see langword="null" /> if loading fails.</returns>
		[Wrap ("FromCGImage (cgImage, options.GetDictionary (), out error)")]
		[return: NullAllowed]
		IMTLTexture FromCGImage (CGImage cgImage, [NullAllowed] MTKTextureLoaderOptions options, out NSError error);

		/// <param name="name">To be added.</param>
		/// <param name="scaleFactor">To be added.</param>
		/// <param name="bundle">
		///           <para>To be added.</para>
		///           <para tool="nullallowed">This parameter can be <see langword="null" />.</para>
		///         </param>
		/// <param name="options">
		///           <para>To be added.</para>
		///           <para tool="nullallowed">This parameter can be <see langword="null" />.</para>
		///         </param>
		/// <param name="completionHandler">To be added.</param>
		/// <summary>To be added.</summary>
		/// <remarks>To be added.</remarks>
		[Export ("newTextureWithName:scaleFactor:bundle:options:completionHandler:")]
		[Async (XmlDocs = """
			<param name="name">To be added.</param>
			<param name="scaleFactor">To be added.</param>
			<param name="bundle">To be added.</param>
			<param name="options">To be added.</param>
			<summary>To be added.</summary>
			<returns>
			          <para>A task that represents the asynchronous FromName operation.   The value of the TResult parameter is a <see cref="nfloat" />.</para>
			        </returns>
			<remarks>To be added.</remarks>
			""")]
		void FromName (string name, nfloat scaleFactor, [NullAllowed] NSBundle bundle, [NullAllowed] NSDictionary options, MTKTextureLoaderCallback completionHandler);

		/// <param name="name">To be added.</param>
		/// <param name="scaleFactor">To be added.</param>
		/// <param name="bundle">To be added.</param>
		/// <param name="options">To be added.</param>
		/// <param name="completionHandler">To be added.</param>
		/// <summary>To be added.</summary>
		/// <remarks>To be added.</remarks>
		[Wrap ("FromName (name, scaleFactor, bundle, options.GetDictionary (), completionHandler)")]
		[Async (XmlDocs = """
			<param name="name">The asset catalog name of the image.</param>
			<param name="scaleFactor">The scale factor to use.</param>
			<param name="bundle">The bundle that contains the image data.</param>
			<param name="options">Options for loading the texture data.</param>
			<summary>Creates a new Metal texture with the specified name and options, returning a task that provides the resulting image.</summary>
			<returns>To be added.</returns>
			<remarks>To be added.</remarks>
			""")]
		void FromName (string name, nfloat scaleFactor, [NullAllowed] NSBundle bundle, [NullAllowed] MTKTextureLoaderOptions options, MTKTextureLoaderCallback completionHandler);

		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		[Export ("newTextureWithName:scaleFactor:displayGamut:bundle:options:completionHandler:")]
		[Async (XmlDocs = """
			<param name="name">To be added.</param>
			<param name="scaleFactor">To be added.</param>
			<param name="displayGamut">To be added.</param>
			<param name="bundle">To be added.</param>
			<param name="options">To be added.</param>
			<summary>To be added.</summary>
			<returns>To be added.</returns>
			<remarks>To be added.</remarks>
			""")]
		void FromName (string name, nfloat scaleFactor, NSDisplayGamut displayGamut, [NullAllowed] NSBundle bundle, [NullAllowed] NSDictionary options, MTKTextureLoaderCallback completionHandler);

		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		[Wrap ("FromName (name, scaleFactor, displayGamut, bundle, options.GetDictionary (), completionHandler)")]
		[Async (XmlDocs = """
			<param name="name">To be added.</param>
			<param name="scaleFactor">To be added.</param>
			<param name="displayGamut">To be added.</param>
			<param name="bundle">To be added.</param>
			<param name="options">To be added.</param>
			<summary>To be added.</summary>
			<returns>To be added.</returns>
			<remarks>To be added.</remarks>
			""")]
		void FromName (string name, nfloat scaleFactor, NSDisplayGamut displayGamut, [NullAllowed] NSBundle bundle, [NullAllowed] MTKTextureLoaderOptions options, MTKTextureLoaderCallback completionHandler);

		/// <param name="names">To be added.</param>
		/// <param name="scaleFactor">To be added.</param>
		/// <param name="bundle">
		///           <para>To be added.</para>
		///           <para tool="nullallowed">This parameter can be <see langword="null" />.</para>
		///         </param>
		/// <param name="options">
		///           <para>To be added.</para>
		///           <para tool="nullallowed">This parameter can be <see langword="null" />.</para>
		///         </param>
		/// <param name="completionHandler">To be added.</param>
		/// <summary>To be added.</summary>
		/// <remarks>To be added.</remarks>
		[Export ("newTexturesWithNames:scaleFactor:bundle:options:completionHandler:")]
		[Async (XmlDocs = """
			<param name="names">To be added.</param>
			<param name="scaleFactor">To be added.</param>
			<param name="bundle">To be added.</param>
			<param name="options">To be added.</param>
			<summary>To be added.</summary>
			<returns>
			          <para>A task that represents the asynchronous FromNames operation.   The value of the TResult parameter is a <see cref="nfloat" />.</para>
			        </returns>
			<remarks>To be added.</remarks>
			""")]
		void FromNames (string [] names, nfloat scaleFactor, [NullAllowed] NSBundle bundle, [NullAllowed] NSDictionary options, MTKTextureLoaderArrayCallback completionHandler);

		/// <param name="names">To be added.</param>
		/// <param name="scaleFactor">To be added.</param>
		/// <param name="bundle">To be added.</param>
		/// <param name="options">To be added.</param>
		/// <param name="completionHandler">To be added.</param>
		/// <summary>To be added.</summary>
		/// <remarks>To be added.</remarks>
		[Wrap ("FromNames (names, scaleFactor, bundle, options.GetDictionary (), completionHandler)")]
		[Async (XmlDocs = """
			<param name="names">An array of asset catalog names for images to load.</param>
			<param name="scaleFactor">The scale factor to use.</param>
			<param name="bundle">The bundle that contains the image data.</param>
			<param name="options">Options for loading the texture data.</param>
			<summary>Creates an array of new Metal texture with the specified  and options, returning a task that provides the resulting array.</summary>
			<returns>To be added.</returns>
			<remarks>To be added.</remarks>
			""")]
		void FromNames (string [] names, nfloat scaleFactor, [NullAllowed] NSBundle bundle, [NullAllowed] MTKTextureLoaderOptions options, MTKTextureLoaderArrayCallback completionHandler);

		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		[Async (XmlDocs = """
			<param name="names">To be added.</param>
			<param name="scaleFactor">To be added.</param>
			<param name="displayGamut">To be added.</param>
			<param name="bundle">To be added.</param>
			<param name="options">To be added.</param>
			<summary>To be added.</summary>
			<returns>To be added.</returns>
			<remarks>To be added.</remarks>
			""")]
		[Export ("newTexturesWithNames:scaleFactor:displayGamut:bundle:options:completionHandler:")]
		void FromNames (string [] names, nfloat scaleFactor, NSDisplayGamut displayGamut, [NullAllowed] NSBundle bundle, [NullAllowed] NSDictionary options, MTKTextureLoaderArrayCallback completionHandler);

		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		[Wrap ("FromNames (names, scaleFactor, displayGamut, bundle, options.GetDictionary (), completionHandler)")]
		[Async (XmlDocs = """
			<param name="names">To be added.</param>
			<param name="scaleFactor">To be added.</param>
			<param name="displayGamut">To be added.</param>
			<param name="bundle">To be added.</param>
			<param name="options">To be added.</param>
			<summary>To be added.</summary>
			<returns>To be added.</returns>
			<remarks>To be added.</remarks>
			""")]
		void FromNames (string [] names, nfloat scaleFactor, NSDisplayGamut displayGamut, [NullAllowed] NSBundle bundle, [NullAllowed] MTKTextureLoaderOptions options, MTKTextureLoaderArrayCallback completionHandler);

		[Export ("newTextureWithMDLTexture:options:completionHandler:")]
		[Async (XmlDocs = """
			<param name="texture">The texture to load.</param>
			<param name="options">Options for loading the texture data.
			          This parameter can be .</param>
			<summary>Creates a new Metal texture from the specified <paramref name="texture" />.</summary>
			<returns>
			          <para>A task that represents the asynchronous FromTexture operation.   The value of the TResult parameter is a <see cref="MetalKit.MTKTextureLoaderCallback" />.</para>
			        </returns>
			<remarks>
			          <para copied="true">The FromTextureAsync method is suitable to be used with C# async by returning control to the caller with a Task representing the operation.</para>
			          <para copied="true">To be added.</para>
			        </remarks>
			""")]
		void FromTexture (MDLTexture texture, [NullAllowed] NSDictionary options, MTKTextureLoaderCallback completionHandler);

		/// <param name="texture">The texture to load.</param>
		///         <param name="options">Options for loading the texture data.</param>
		///         <param name="completionHandler">A handler to run after the texture is loaded.</param>
		///         <summary>Creates a new Metal texture from the specified <paramref name="texture" />.</summary>
		///         <remarks>To be added.</remarks>
		[Wrap ("FromTexture (texture, options.GetDictionary (), completionHandler)")]
		[Async (XmlDocs = """
			<param name="texture">The texture to load.</param>
			<param name="options">Options for loading the texture data.</param>
			<summary>Creates a new Metal texture from the specified <paramref name="options" />, returning a task that provides the resulting texture.</summary>
			<returns>To be added.</returns>
			<remarks>To be added.</remarks>
			""")]
		void FromTexture (MDLTexture texture, [NullAllowed] MTKTextureLoaderOptions options, MTKTextureLoaderCallback completionHandler);

		/// <summary>Creates a Metal texture from a Model I/O texture.</summary>
		/// <param name="texture">The texture to load.</param>
		/// <param name="options">Texture loading options, or <see langword="null" /> to use the defaults.</param>
		/// <param name="error">On failure, contains the error; otherwise, <see langword="null" />.</param>
		/// <returns>The loaded texture, or <see langword="null" /> if loading fails.</returns>
		[Export ("newTextureWithMDLTexture:options:error:")]
		[return: Release]
		[return: NullAllowed]
		IMTLTexture FromTexture (MDLTexture texture, [NullAllowed] NSDictionary options, out NSError error);

		/// <summary>Creates a Metal texture from a Model I/O texture.</summary>
		/// <param name="texture">The texture to load.</param>
		/// <param name="options">Texture loading options, or <see langword="null" /> to use the defaults.</param>
		/// <param name="error">On failure, contains the error; otherwise, <see langword="null" />.</param>
		/// <returns>The loaded texture, or <see langword="null" /> if loading fails.</returns>
		[Wrap ("FromTexture (texture, options.GetDictionary (), out error)")]
		[return: NullAllowed]
		IMTLTexture FromTexture (MDLTexture texture, [NullAllowed] MTKTextureLoaderOptions options, out NSError error);

		/// <summary>Loads a Metal texture from a named texture or image asset.</summary>
		/// <param name="name">The name of the asset in the asset catalog.</param>
		/// <param name="scaleFactor">The scale factor of the asset variant to load.</param>
		/// <param name="bundle">The bundle containing the asset, or <see langword="null" /> to use the main bundle.</param>
		/// <param name="options">Texture loading options, or <see langword="null" /> to use the defaults.</param>
		/// <param name="error">On failure, contains the error; otherwise, <see langword="null" />.</param>
		/// <returns>The loaded texture, or <see langword="null" /> if loading fails.</returns>
		[Export ("newTextureWithName:scaleFactor:bundle:options:error:")]
		[return: Release]
		[return: NullAllowed]
		IMTLTexture FromName (string name, nfloat scaleFactor, [NullAllowed] NSBundle bundle, [NullAllowed] NSDictionary options, out NSError error);

		/// <summary>Loads a Metal texture from a named texture or image asset.</summary>
		/// <param name="name">The name of the asset in the asset catalog.</param>
		/// <param name="scaleFactor">The scale factor of the asset variant to load.</param>
		/// <param name="bundle">The bundle containing the asset, or <see langword="null" /> to use the main bundle.</param>
		/// <param name="options">Texture loading options, or <see langword="null" /> to use the defaults.</param>
		/// <param name="error">On failure, contains the error; otherwise, <see langword="null" />.</param>
		/// <returns>The loaded texture, or <see langword="null" /> if loading fails.</returns>
		[Wrap ("FromName (name, scaleFactor, bundle, options.GetDictionary (), out error)")]
		[return: NullAllowed]
		IMTLTexture FromName (string name, nfloat scaleFactor, [NullAllowed] NSBundle bundle, [NullAllowed] MTKTextureLoaderOptions options, out NSError error);

		/// <summary>Loads a Metal texture from a named asset for a display gamut.</summary>
		/// <param name="name">The name of the texture or image asset in the asset catalog.</param>
		/// <param name="scaleFactor">The scale factor of the asset variant to load.</param>
		/// <param name="displayGamut">The display gamut of the asset variant to load.</param>
		/// <param name="bundle">The bundle containing the asset, or <see langword="null" /> to use the main bundle.</param>
		/// <param name="options">Texture loading options, or <see langword="null" /> to use the defaults.</param>
		/// <param name="error">On failure, contains the error; otherwise, <see langword="null" />.</param>
		/// <returns>The loaded texture, or <see langword="null" /> if loading fails.</returns>
		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		[Export ("newTextureWithName:scaleFactor:displayGamut:bundle:options:error:")]
		[return: Release]
		[return: NullAllowed]
		IMTLTexture FromName (string name, nfloat scaleFactor, NSDisplayGamut displayGamut, [NullAllowed] NSBundle bundle, [NullAllowed] NSDictionary options, [NullAllowed] out NSError error);

		/// <summary>Loads a Metal texture from a named asset for a display gamut.</summary>
		/// <param name="name">The name of the texture or image asset in the asset catalog.</param>
		/// <param name="scaleFactor">The scale factor of the asset variant to load.</param>
		/// <param name="displayGamut">The display gamut of the asset variant to load.</param>
		/// <param name="bundle">The bundle containing the asset, or <see langword="null" /> to use the main bundle.</param>
		/// <param name="options">Texture loading options, or <see langword="null" /> to use the defaults.</param>
		/// <param name="error">On failure, contains the error; otherwise, <see langword="null" />.</param>
		/// <returns>The loaded texture, or <see langword="null" /> if loading fails.</returns>
		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		[Wrap ("FromName (name, scaleFactor, displayGamut, bundle, options.GetDictionary (), out error)")]
		[return: NullAllowed]
		IMTLTexture FromName (string name, nfloat scaleFactor, NSDisplayGamut displayGamut, [NullAllowed] NSBundle bundle, [NullAllowed] MTKTextureLoaderOptions options, [NullAllowed] out NSError error);
	}

	/// <summary>An <see cref="ModelIO.IMDLMeshBufferAllocator" /> that allocates a <see cref="MetalKit.MTKMeshBuffer" /> suitable for use with <see cref="ModelIO.MDLAsset" /> objects.</summary>
	///     
	///     <related type="externalDocumentation" href="https://developer.apple.com/library/ios/documentation/MetalKit/Reference/MTKMeshBufferAllocator_ClassReference/index.html">Apple documentation for <c>MTKMeshBufferAllocator</c></related>
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor] // init is NS_UNAVAILABLE
	interface MTKMeshBufferAllocator : MDLMeshBufferAllocator {
		[Export ("initWithDevice:")]
		NativeHandle Constructor (IMTLDevice device);

		[Export ("device")]
		IMTLDevice Device { get; }
	}

	/// <summary>A Metal buffer for holding vertex and index data for ModelIO meshes and submeshes.</summary>
	///     
	///     <related type="externalDocumentation" href="https://developer.apple.com/library/ios/documentation/MetalKit/Reference/MTKMeshBuffer_ClassReference/index.html">Apple documentation for <c>MTKMeshBuffer</c></related>
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface MTKMeshBuffer : MDLMeshBuffer, MDLNamed {
		[Export ("buffer")]
		IMTLBuffer Buffer { get; }

		[Export ("offset")]
		nuint Offset { get; }
	}

	/// <summary>A segment of mesh data that can be rendered in a single draw call. Submesh vertex data is held in the parent <see cref="MetalKit.MTKMesh" />.</summary>
	///     
	///     <related type="externalDocumentation" href="https://developer.apple.com/library/ios/documentation/MetalKit/Reference/MTKSubmesh_ClassReference/index.html">Apple documentation for <c>MTKSubmesh</c></related>
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface MTKSubmesh {
		[Export ("primitiveType")]
		MTLPrimitiveType PrimitiveType { get; }

		[Export ("indexType")]
		MTLIndexType IndexType { get; }

		[Export ("indexBuffer")]
		MTKMeshBuffer IndexBuffer { get; }

		[Export ("indexCount")]
		nuint IndexCount { get; }

		[NullAllowed, Export ("mesh", ArgumentSemantic.Weak)]
		MTKMesh Mesh { get; }

		[Export ("name")]
		string Name { get; set; }
	}

	/// <summary>Holds vertex data for rendering with Metal.</summary>
	///     
	///     <related type="externalDocumentation" href="https://developer.apple.com/library/ios/documentation/MetalKit/Reference/MTKMesh_ClassReference/index.html">Apple documentation for <c>MTKMesh</c></related>
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor] // init NS_UNAVAILABLE
	interface MTKMesh {
		[Export ("initWithMesh:device:error:")]
		NativeHandle Constructor (MDLMesh mesh, IMTLDevice device, out NSError error);

		// generator does not like `out []` -> https://trello.com/c/sZYNalbB/524-generator-support-out
		/// <summary>Creates Metal meshes from the meshes in a Model I/O asset.</summary>
		/// <param name="asset">The asset containing the source meshes.</param>
		/// <param name="device">The Metal device used to allocate the mesh buffers.</param>
		/// <param name="sourceMeshes">On success, contains the Model I/O meshes corresponding to the returned Metal meshes.</param>
		/// <param name="error">On failure, contains the error; otherwise, <see langword="null" />.</param>
		/// <returns>The Metal meshes, or <see langword="null" /> if conversion fails.</returns>
		[Internal] // there's another, manual, public API exposed
		[Static]
		[Export ("newMeshesFromAsset:device:sourceMeshes:error:")]
		[return: Release]
		[return: NullAllowed]
		MTKMesh [] FromAsset (MDLAsset asset, IMTLDevice device, out NSArray sourceMeshes, out NSError error);

		[Export ("vertexBuffers")]
		MTKMeshBuffer [] VertexBuffers { get; }

		[Export ("vertexDescriptor")]
		MDLVertexDescriptor VertexDescriptor { get; }

		[Export ("submeshes")]
		MTKSubmesh [] Submeshes { get; }

		[Export ("vertexCount")]
		nuint VertexCount { get; }

		[Export ("name")]
		string Name { get; set; }
	}
}
