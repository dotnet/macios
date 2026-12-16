//
// Defs.cs: Enumerations and core types
//
// Authors:
//   Miguel de Icaza (miguel@xamarin.com)
//   Aaron Bockover (abock@xamarin.com)
//
// Copyright 2012-2014, 2016 Xamarin, Inc.
//

#nullable enable

namespace SceneKit {

	/// <summary>Identifies errors reported by SceneKit.</summary>
	[MacCatalyst (13, 1)]
	[Native] // untyped enum (SceneKitTypes.h) but described as the value of `code` for `NSError` which is an NSInteger
	[ErrorDomain ("SCNErrorDomain")]
	public enum SCNErrorCode : long {
		/// <summary>A shader program failed to compile.</summary>
		ProgramCompilationError = 1,
	}

	/// <summary>Enumeration of 2D geometry primitives.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNGeometryPrimitiveType : long {
		/// <summary>Each set of three vertices forms a separate triangle.</summary>
		Triangles,
		/// <summary>Each vertex after the first two forms a triangle with the two vertices before it.</summary>
		TriangleStrip,
		/// <summary>Each pair of vertices forms a separate line segment.</summary>
		Line,
		/// <summary>Each vertex is a separate point.</summary>
		Point,
		/// <summary>Each set of vertices forms a polygon. The number of vertices in each polygon is specified in the element data.</summary>
		[MacCatalyst (13, 1)]
		Polygon,
	}

	/// <summary>Enumerates techniques for calculating transparency.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNTransparencyMode : long {
		/// <summary>Uses the alpha channel of colors. Alpha of 1.0 is opaque.</summary>
		AOne,
		/// <summary>Uses the luminance of colors. A luminance of 0.0 is opaque.</summary>
		RgbZero,
		/// <summary>Ensures that one layer of transparency is drawn correctly.</summary>
		[MacCatalyst (13, 1)]
		SingleLayer = 2,
		/// <summary>Ensures that two layers of transparency are ordered and drawn correctly. Use this for transparent convex objects, such as cubes and spheres, when you want to see both their front and back faces.</summary>
		[MacCatalyst (13, 1)]
		DualLayer = 3,
		/// <summary>The default mode, which is the same as <see cref="AOne" />.</summary>
		[MacCatalyst (13, 1)]
		Default = AOne,
	}

	/// <summary>Enumeration determining which faces of a surface <see cref="SceneKit.SCNMaterial" /> are rendered.</summary>
	///     <remarks>
	///       <para>See <see cref="SceneKit.SCNMaterial.CullMode" />.</para>
	///     </remarks>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNCullMode : long {
		/// <summary>Back-facing surfaces aren't rendered.</summary>
		Back,
		/// <summary>Front-facing surfaces aren't rendered.</summary>
		Front,
	}

	/// <summary>Enumeration of texture filtering modes.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNFilterMode : long {
		/// <summary>No filtering is done.</summary>
		None,
		/// <summary>Use the color of the nearest texel.</summary>
		Nearest,
		/// <summary>Use a linear interpolation of the nearest texels.</summary>
		Linear,
	}

	/// <summary>Enumerates texture-wrapping techniques.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNWrapMode : long {
		/// <summary>Clamps texture coordinates to the range [0,1].</summary>
		Clamp = 1,
		/// <summary>Uses the fractional part of the texture coordinate, so effectively 0.0 to less than 1.0.</summary>
		Repeat,
		// added in iOS 8, removed in 8.3 (mistake?) but added back in 9.0 betas
		/// <summary>Uses texture colors in the range [0,1] and the material's border color otherwise.</summary>
		ClampToBorder,
		/// <summary>Texture coordinates outside the range [0,1] are treated as if the range reverses before repeating.</summary>
		Mirror,
	}

	/// <summary>Enumerates the states of an SCNSceneSource.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNSceneSourceStatus : long {
		/// <summary>An error occurred during loading.</summary>
		Error = -1,
		/// <summary>Deserializing and parsing has begun.</summary>
		Parsing = 4,
		/// <summary>The source's format is being validated.</summary>
		Validating = 8,
		/// <summary>Scene graph objects are being created.</summary>
		Processing = 12,
		/// <summary>Successfully completed.</summary>
		Complete = 16,
	}

	/// <summary>Enumerates the ways a <see cref="SceneKit.SCNShape" /> can be chamfered; on its front, back, or both sides.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNChamferMode : long {
		/// <summary>Chamfer both the front and the back of the shape.</summary>
		Both,
		/// <summary>Chamfer only the front of the shape.</summary>
		Front,
		/// <summary>Chamfer only the back of the shape.</summary>
		Back,
	}

	/// <summary>Enumeration of valid interpolation formulae for <see cref="SceneKit.SCNMorpher.CalculationMode" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNMorpherCalculationMode : long {
		/// <summary>The weights are normalized: the result is <c>(1 - w0 - w1 - ...) * BaseMesh + w0 * Target0 + w1 * Target1 + ...</c>.</summary>
		Normalized,
		/// <summary>The weights are added to the base mesh: the result is <c>BaseMesh + w0 * Target0 + w1 * Target1 + ...</c>.</summary>
		Additive,
	}

	/// <summary>Enumerates rate curves for use with <see cref="SceneKit.SCNAction" /> objects.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNActionTimingMode : long {
		/// <summary>The action runs at a constant speed.</summary>
		Linear,
		/// <summary>The action starts slowly and then speeds up.</summary>
		EaseIn,
		/// <summary>The action starts quickly and then slows down.</summary>
		EaseOut,
		/// <summary>The action starts slowly, speeds up in the middle, and then slows down at the end.</summary>
		EaseInEaseOut,
	}

	/// <summary>Enumeration controlling when shadows are calculated.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNShadowMode : long {
		/// <summary>Shadows are calculated during lighting computations.</summary>
		Forward,
		/// <summary>Shadows are calculated during post-processing.</summary>
		Deferred,
		/// <summary>The light doesn't illuminate the scene, it only casts shadows. In this mode, gobos act as shadow projectors.</summary>
		Modulated,
	}

	/// <summary>An enumeration specifying whether the <see cref="SceneKit.SCNPhysicsBody" /> is dynamic, kinematic, or static. Used with <see cref="SceneKit.SCNPhysicsBody.CreateBody(SceneKit.SCNPhysicsBodyType,SceneKit.SCNPhysicsShape)" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNPhysicsBodyType : long {
		/// <summary>The body isn't affected by forces or collisions, and can't move.</summary>
		Static,
		/// <summary>The body is moved by the physics simulation, and is affected by forces and collisions.</summary>
		Dynamic,
		/// <summary>The body isn't affected by forces or collisions, but it can be moved by changing its node's transform, and it can move other bodies.</summary>
		Kinematic,
	}

	/// <summary>Enumerates values specifying whether an <see cref="SceneKit.SCNPhysicsField" /> affects objects inside or outside its border.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNPhysicsFieldScope : long {
		/// <summary>The field affects objects inside its extent.</summary>
		InsideExtent,
		/// <summary>The field affects objects outside its extent.</summary>
		OutsideExtent,
	}

	/// <summary>Enumeration specifying the order in which particles emitted by a <see cref="SCNParticleSystem" /> are rendered.</summary>
	/// <remarks>
	///   <para>Along with <see cref="SCNParticleSystem.BlendMode" />, <see cref="SCNParticleSystem.SortingMode" /> affects the appearance of overlapping particles.</para>
	/// </remarks>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNParticleSortingMode : long {
		/// <summary>Particles aren't sorted.</summary>
		None,
		/// <summary>Particles are sorted by depth, and the farthest particles are rendered first.</summary>
		ProjectedDepth,
		/// <summary>Particles are sorted by distance from the point of view.</summary>
		Distance,
		/// <summary>Particles are sorted by age, oldest first.</summary>
		OldestFirst,
		/// <summary>Particles are sorted by age, youngest first.</summary>
		YoungestFirst,
	}

	/// <summary>Enumeration of the ways in which overlapping particles emitted by a <see cref="SceneKit.SCNParticleSystem" /> will be rendered.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNParticleBlendMode : long {
		/// <summary>The particle colors are added to the colors behind them.</summary>
		Additive,
		/// <summary>The particle colors are subtracted from the colors behind them.</summary>
		Subtract,
		/// <summary>The particle colors are multiplied by the colors behind them.</summary>
		Multiply,
		/// <summary>The particle colors are blended with the colors behind them using a screen blend.</summary>
		Screen,
		/// <summary>The particle colors are blended with the colors behind them using the particles' alpha values.</summary>
		Alpha,
		/// <summary>The particle colors replace the colors behind them, ignoring alpha.</summary>
		Replace,
	}

	/// <summary>Enumerates the alignment of particles emitted by a <see cref="SceneKit.SCNParticleSystem" />. Used with <see cref="SceneKit.SCNParticleSystem.OrientationMode" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNParticleOrientationMode : long {
		/// <summary>Particles are aligned with the screen.</summary>
		BillboardScreenAligned,
		/// <summary>Particles are perpendicular to the vector from the point of view to the particle.</summary>
		BillboardViewAligned,
		/// <summary>Particles can rotate freely on all axes.</summary>
		Free,
		/// <summary>Particles are fixed on the Y axis.</summary>
		BillboardYAligned,
	}

	/// <summary>Enumeration of the initial location of particles emitted by a <see cref="SceneKit.SCNParticleSystem" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNParticleBirthLocation : long {
		/// <summary>Particles are emitted on the surface of the emitter shape.</summary>
		Surface,
		/// <summary>Particles are emitted inside the volume of the emitter shape.</summary>
		Volume,
		/// <summary>Particles are emitted on the vertices of the emitter shape.</summary>
		Vertex,
	}

	/// <summary>Enumerates the initial direction of particles emitted by a <see cref="SceneKit.SCNParticleSystem" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNParticleBirthDirection : long {
		/// <summary>Particles are emitted in the emitter's emitting direction.</summary>
		Constant,
		/// <summary>Particles are emitted in the direction of the emitter shape's surface normal.</summary>
		SurfaceNormal,
		/// <summary>Particles are emitted in random directions.</summary>
		Random,
	}

	/// <summary>Enumeration of playing modes for <see cref="SceneKit.SCNParticleSystem" />'s whose particles are rendered as a sequence of images.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNParticleImageSequenceAnimationMode : long {
		/// <summary>The animation loops.</summary>
		Repeat,
		/// <summary>The animation stops when it reaches either end.</summary>
		Clamp,
		/// <summary>The animation reverses direction when it reaches either end.</summary>
		AutoReverse,
	}

	/// <summary>Enumerates how a particle property is animated (over the lifetime of the particle, as the particle travels over a distance, or based on another property). Used with <see cref="SceneKit.SCNParticlePropertyController.InputMode" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNParticleInputMode : long {
		/// <summary>The input is how long the particle has existed.</summary>
		OverLife,
		/// <summary>The input is the distance from the input origin node.</summary>
		OverDistance,
		/// <summary>The input is the current value of another particle property.</summary>
		OverOtherProperty,
	}

	/// <summary>Enumerates moments when the modifier specified in <see cref="SceneKit.SCNParticleSystem.AddModifier(Foundation.NSString[],SceneKit.SCNParticleModifierStage,SceneKit.SCNParticleModifierHandler)" /> should be applied.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNParticleModifierStage : long {
		/// <summary>The modifier runs before the particle system updates particle positions and velocities.</summary>
		PreDynamics,
		/// <summary>The modifier runs after the particle system updates particle positions and velocities.</summary>
		PostDynamics,
		/// <summary>The modifier runs before the particle system checks for collisions.</summary>
		PreCollision,
		/// <summary>The modifier runs after the particle system checks for collisions.</summary>
		PostCollision,
	}

	/// <summary>Enumeration of lifecycle events for particles emitted by a <see cref="SceneKit.SCNParticleSystem" />. Used with <see cref="SceneKit.SCNParticleSystem.HandleEvent(SceneKit.SCNParticleEvent,Foundation.NSString[],SceneKit.SCNParticleEventHandler)" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNParticleEvent : long {
		/// <summary>
		/// 	    This event is raised when a new particle is created.
		/// 	  </summary>
		Birth,
		/// <summary>
		/// 	    This event is raised when a new particle will be destroyed.
		/// 	  </summary>
		Death,
		/// <summary>
		/// 	    This event is raised when two particles collide with the scene geometry.
		/// 	  </summary>
		Collision,
	}

	// Utility enum
	/// <summary>Enumerates semantics for geometry data.</summary>
	public enum SCNGeometrySourceSemantics {
		/// <summary>Vertex positions.</summary>
		Vertex,
		/// <summary>Surface normals.</summary>
		Normal,
		/// <summary>Vertex colors.</summary>
		Color,
		/// <summary>Texture coordinates.</summary>
		Texcoord,
		/// <summary>Vertex crease values, used for subdivision surfaces.</summary>
		VertexCrease,
		/// <summary>Edge crease values, used for subdivision surfaces.</summary>
		EdgeCrease,
		/// <summary>Bone weights, used for skeletal animation.</summary>
		BoneWeights,
		/// <summary>Bone indices, used for skeletal animation.</summary>
		BoneIndices,
	}

	// Utility enum
	/// <summary>Enumerates animation import policies.</summary>
	public enum SCNAnimationImportPolicy {
		/// <summary>The policy is unknown or not set.</summary>
		Unknown,
		/// <summary>Add the animations to the scene and play them once.</summary>
		Play,
		/// <summary>Add the animations to the scene and play them repeatedly.</summary>
		PlayRepeatedly,
		/// <summary>Keep the animations only in the scene source, and don't add them to the scene.</summary>
		DoNotPlay,
		/// <summary>Add the animations to the scene and play them using the scene time of the view or renderer.</summary>
		PlayUsingSceneTimeBase,
	}

	// Utility enum
	/// <summary>Enumerates values that control which physics search results are returned.</summary>
	public enum SCNPhysicsSearchMode {
		/// <summary>The search mode is unknown or not set.</summary>
		Unknown = -1,
		/// <summary>Return the first matching result.</summary>
		Any,
		/// <summary>Return the closest matching result.</summary>
		Closest,
		/// <summary>Return all results that match the search criteria.</summary>
		All,
	}

	/// <summary>Enumerates values that control antialiasing behavior.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNAntialiasingMode : ulong {
		/// <summary>Do not antialias.</summary>
		None,
		/// <summary>Use two samples for each pixel.</summary>
		Multisampling2X,
		/// <summary>Use four samples for each pixel..</summary>
		Multisampling4X,
#if MONOMAC || __MACCATALYST__
		/// <summary>Use eight samples for each pixel.</summary>
		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		Multisampling8X,
		/// <summary>Use sixteen samples for each pixel.</summary>
		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		Multisampling16X,
#endif
	}

	/// <summary>Defaults for the collision properties of a <see cref="SceneKit.SCNPhysicsBody" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNPhysicsCollisionCategory : ulong {
		/// <summary>A category that does not collide.</summary>
		None = 0,
		/// <summary>The category for kinematic and dynamic bodies.</summary>
		Default = 1 << 0,
		/// <summary>The category for static bodies.</summary>
		Static = 1 << 1,
		/// <summary>A category that indicates that the physics body collides with all bodies that have a nonzero bitmask.</summary>
		All = UInt64.MaxValue,
	}

	/// <summary>Enumeration of axes' locks available to nodes constrained by <see cref="SceneKit.SCNBillboardConstraint" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNBillboardAxis : ulong {
		/// <summary>Allow the billboard to rotate about the X axis.</summary>
		X = 1 << 0,
		/// <summary>Allow the billboard to rotate about the Y axis.</summary>
		Y = 1 << 1,
		/// <summary>Allow the billboard to rotate about the Z axis.</summary>
		Z = 1 << 2,
		/// <summary>Align the billboard with the view.</summary>
		All = (X | Y | Z),
	}

	/// <summary>Enumerates possible loading policies for <see cref="SceneKit.SCNReferenceNode" /> objects.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNReferenceLoadingPolicy : long {
		/// <summary>The scene is loaded as soon as the <see cref="SceneKit.SCNReferenceNode.ReferenceUrl" /> is initialized.</summary>
		Immediate = 0,
		/// <summary>The scene is loaded only when the <see cref="SceneKit.SCNReferenceNode" /> is first about to be displayed.</summary>
		OnDemand = 1,
	}

	/// <summary>Enumeration of the ways SceneKit can blend colors from a material with colors that already exist in the render target.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNBlendMode : long {
		/// <summary>Indicates that colors will be blended by multiplying the source and destination values by their corresponding alpha values</summary>
		Alpha = 0,
		/// <summary>Indicates that colors will be blended by adding their values.</summary>
		Add = 1,
		/// <summary>Indicates that colors will be blended by subtracting the source from the destination.</summary>
		Subtract = 2,
		/// <summary>Indicates that colors will be blended by multiplying their corresponding components.</summary>
		Multiply = 3,
		/// <summary>Indicates that colors will be blended by multiplying their corresponding inverses.</summary>
		Screen = 4,
		/// <summary>Indicates that colors will be blended by replacing the destination with the source and ignoring the alpha channel.</summary>
		Replace = 5,
		/// <summary>Indicates that colors will be blended by using the maximum of the source and destination values, ignoring the alpha channel.</summary>
		[MacCatalyst (13, 1)]
		Max = 6,
	}

	/// <summary>Enumerates debug overlay options.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	[Flags]
	public enum SCNDebugOptions : ulong {
		/// <summary>Indicates that no debugging overlays will be displayed.</summary>
		None = 0,
		/// <summary>Indicates that physics shapes will be shown.</summary>
		ShowPhysicsShapes = 1 << 0,
		/// <summary>Indicates that bounding boxes will be shown for nodes that have content.</summary>
		ShowBoundingBoxes = 1 << 1,
		/// <summary>Indicates that each Scene Kit light location will be shown.</summary>
		ShowLightInfluences = 1 << 2,
		/// <summary>Indicates that the regions that each Scene Kit light affects will be shown.</summary>
		ShowLightExtents = 1 << 3,
		/// <summary>Indicates that physics fields will be shown.</summary>
		ShowPhysicsFields = 1 << 4,
		/// <summary>Indicates that scene geometry will be rendered as wireframes.</summary>
		ShowWireframe = 1 << 5,
		/// <summary>Indicates that objects will be rendered as wireframes.</summary>
		[MacCatalyst (13, 1)]
		RenderAsWireframe = 1 << 6,
		/// <summary>Indicates that skinning bones will be shown.</summary>
		[MacCatalyst (13, 1)]
		ShowSkeletons = 1 << 7,
		/// <summary>Indicates that subdivision creases will be shown.</summary>
		[MacCatalyst (13, 1)]
		ShowCreases = 1 << 8,
		/// <summary>Indicates that slider constraints will be shown.</summary>
		[MacCatalyst (13, 1)]
		ShowConstraints = 1 << 9,
		/// <summary>Indicates that cameras will be shown.</summary>
		[MacCatalyst (13, 1)]
		ShowCameras = 1 << 10,
	}

	/// <summary>Enumerates values that signify the Metal or OpenGLES2 APIs.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNRenderingApi : ulong {
		/// <summary>Indicates that the Metal framework is used for rendering.</summary>
		Metal,
#if !MONOMAC
		/// <summary>Indicates that the OpenGL ES 2.0 API is used for rendering.</summary>
		[Unavailable (PlatformName.MacCatalyst)]
		[NoMac]
		OpenGLES2,
#else
		/// <summary>Indicates that the legacy OpenGL API is used for rendering.</summary>
		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		OpenGLLegacy,
		/// <summary>Indicates that the OpenGL 3.2 Core Profile API is used for rendering.</summary>
		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		OpenGLCore32,
		/// <summary>Indicates that the OpenGL 4.1 Core Profile API is used for rendering.</summary>
		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		OpenGLCore41,
#endif
	}

	/// <summary>Enumerates values that control whether handlers are invoked per frame, per node per frame, or per node per frame per shaded renderable.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNBufferFrequency : long {
		/// <summary>Indicates that handlers are invoked per frame.</summary>
		Frame = 0,
		/// <summary>ndicates that handlers are invoked per node.</summary>
		Node = 1,
		/// <summary>ndicates that handlers are invoked per frame, node, material, and geometry for the shader.</summary>
		Shadable = 2,
	}

	/// <summary>Enumerates values that tell SceneKit whether nodes are expected to move over time.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNMovabilityHint : long {
		/// <summary>Indicates that the node is not expected to move over time.</summary>
		Fixed,
		/// <summary>Indicates that the node is expected to move over time.</summary>
		Movable,
	}

	/// <summary>Specifies which color channels are written to or sampled.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	[Flags]
	public enum SCNColorMask : long {
		/// <summary>No color channels.</summary>
		None = 0,
		/// <summary>The red channel.</summary>
		Red = 1 << 3,
		/// <summary>The green channel.</summary>
		Green = 1 << 2,
		/// <summary>The blue channel.</summary>
		Blue = 1 << 1,
		/// <summary>The alpha channel.</summary>
		Alpha = 1 << 0,
		/// <summary>All color channels.</summary>
		All = 15,
	}

	/// <summary>Specifies how a camera controller responds to user interaction.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNInteractionMode : long {
		/// <summary>Moves the camera relative to the up vector, like flying.</summary>
		Fly,
		/// <summary>Rotates the camera around the target, using an absolute orientation calculated from accumulated angles. Uses the up vector.</summary>
		OrbitTurntable,
		/// <summary>Rotates the camera around the target by mapping 2D screen coordinates to spherical coordinates. Doesn't use the up vector.</summary>
		OrbitAngleMapping,
		/// <summary>Rotates the camera around the target like an arcball centered in the view. Doesn't use the up vector.</summary>
		OrbitCenteredArcball,
		/// <summary>Rotates the camera around the target by mapping 2D screen coordinates to a half sphere. Doesn't use the up vector.</summary>
		OrbitArcball,
		/// <summary>Moves the camera along its X and Y axes.</summary>
		Pan,
		/// <summary>Moves the camera along its X and Z axes.</summary>
		Truck,
	}

	/// <summary>Specifies how the primitives of a material are rasterized.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNFillMode : ulong {
		/// <summary>Fill the primitives.</summary>
		Fill = 0,
		/// <summary>Draw only the edges of the primitives, as lines.</summary>
		Lines = 1,
	}

	/// <summary>Specifies how a geometry tessellator smooths the tessellated surface.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNTessellationSmoothingMode : long {
		/// <summary>No smoothing is done.</summary>
		None = 0,
		/// <summary>Smooth the surface using point-normal (PN) triangles.</summary>
		PNTriangles,
		/// <summary>Smooth the surface using Phong tessellation.</summary>
		Phong,
	}
	/// <summary>Specifies which results a hit test returns.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNHitTestSearchMode : long {
		/// <summary>Return only the closest object found.</summary>
		Closest = 0,
		/// <summary>Return all objects found, sorted from nearest to farthest.</summary>
		All = 1,
		/// <summary>Return the first object found, which might not be the nearest one.</summary>
		Any = 2,
	}

	/// <summary>Specifies which axis a camera's field of view applies to.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNCameraProjectionDirection : long {
		/// <summary>The field of view is measured along the vertical axis.</summary>
		Vertical = 0,
		/// <summary>The field of view is measured along the horizontal axis.</summary>
		Horizontal = 1,
	}

	/// <summary>Enumerates the focusable states of a <see cref="SceneKit.SCNNode" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNNodeFocusBehavior : long {
		/// <summary>The node isn't focusable, and doesn't affect other nodes that can be focused.</summary>
		None = 0,
		/// <summary>The node isn't focusable, but it prevents focusable nodes that it visually hides from being focusable.</summary>
		Occluding,
		/// <summary>The node is focusable, and prevents focusable nodes that it visually hides from being focusable.</summary>
		Focusable,
	}

	/// <summary>Enumerates the kinds of light probes.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNLightProbeType : long {
		/// <summary>The probe bakes and stores spherical harmonics. This is the default.</summary>
		Irradiance = 0,
		/// <summary>The probe captures radiance (reflections) in its extents, either by capturing the scene or from a cube texture the app provides.</summary>
		Radiance = 1,
	}

	/// <summary>Enumerates how often a light probe updates.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNLightProbeUpdateType : long {
		/// <summary>SceneKit never updates the probe automatically. For example, the probe was baked in the Xcode scene editor, or it uses a provided environment.</summary>
		Never = 0,
		/// <summary>SceneKit updates the probe automatically every frame.</summary>
		Realtime = 1,
	}

	/// <summary>Enumerates the shapes of an area light.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum SCNLightAreaType : long {
		/// <summary>The light is a rectangle. This is the default.</summary>
		Rectangle = 1,
		/// <summary>The light is a polygon.</summary>
		Polygon = 4,
	}

	/// <summary>Enumeration of categories for <see cref="SceneKit.SCNPhysicsShape" />s.</summary>
	[MacCatalyst (13, 1)]
	public enum SCNPhysicsShapeType {
		/// <summary>The shape is a convex hull around the geometry.</summary>
		ConvexHull,
		/// <summary>The shape is a box that encloses the geometry.</summary>
		BoundingBox,
		/// <summary>The shape is a concave polyhedron that matches the geometry. Only static bodies can use this shape type.</summary>
		ConcavePolyhedron,
	}
}
