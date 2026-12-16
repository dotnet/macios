
namespace WebKit {

	/// <summary>Enumerates the types of CSS rules in the legacy WebKit DOM API.</summary>
	[NoiOS, NoTV, NoMacCatalyst]
	[Deprecated (PlatformName.MacOSX, 10, 14, message: "No longer supported.")]
	public enum DomCssRuleType : ushort {
		/// <summary>The rule type is unknown.</summary>
		Unknown = 0,
		/// <summary>A style rule.</summary>
		Style = 1,
		/// <summary>An <c>@charset</c> rule.</summary>
		Charset = 2,
		/// <summary>An <c>@import</c> rule.</summary>
		Import = 3,
		/// <summary>An <c>@media</c> rule.</summary>
		Media = 4,
		/// <summary>An <c>@font-face</c> rule.</summary>
		FontFace = 5,
		/// <summary>An <c>@page</c> rule.</summary>
		Page = 6,
#if XAMCORE_5_0
		/// <summary>An <c>@keyframes</c> rule.</summary>
		Keyframes = 7,
		/// <summary>A single keyframe rule inside an <c>@keyframes</c> rule.</summary>
		Keyframe = 8,
#else
		/// <summary>An <c>@keyframes</c> rule. Older versions of WebKit used this value for CSS variables rules.</summary>
		Variables = 7,
		/// <summary>A single keyframe rule inside an <c>@keyframes</c> rule. Older versions of WebKit used this value for <c>@-webkit-keyframes</c> rules.</summary>
		WebKitKeyFrames = 8,
		/// <summary>Not used by current versions of WebKit. Older versions used this value for single keyframe rules.</summary>
		WebKitKeyFrame = 9,
#endif
		/// <summary>An <c>@namespace</c> rule.</summary>
		NamespaceRule = 10,
#if XAMCORE_5_0
		/// <summary>An <c>@supports</c> rule.</summary>
		Supports = 12,
		/// <summary>A <c>@-webkit-region</c> rule.</summary>
		WebKitRegion = 16,
#endif
	}

	/// <summary>Enumerates the kinds of CSS values in the legacy WebKit DOM API.</summary>
	[NoiOS, NoTV, NoMacCatalyst]
	[Deprecated (PlatformName.MacOSX, 10, 14, message: "No longer supported.")]
	public enum DomCssValueType : ushort {
		/// <summary>The value is the <c>inherit</c> keyword.</summary>
		Inherit = 0,
		/// <summary>The value is a primitive value, such as a length, a color or a string.</summary>
		PrimitiveValue = 1,
		/// <summary>The value is a list of CSS values.</summary>
		ValueList = 2,
		/// <summary>The value is a custom value.</summary>
		Custom = 3,
	}

	/// <summary>Enumerates flags that describe the position of another node relative to a node, as returned by <c>DomNode.CompareDocumentPosition</c>.</summary>
	[NoiOS, NoTV, NoMacCatalyst]
	[Deprecated (PlatformName.MacOSX, 10, 14, message: "No longer supported.")]
	[Flags]
	public enum DomDocumentPosition : ushort {
		/// <summary>The two nodes aren't in the same document or tree.</summary>
		Disconnected = 0x01,
		/// <summary>The other node comes before this node.</summary>
		Preceeding = 0x02,
		/// <summary>The other node comes after this node.</summary>
		Following = 0x04,
		/// <summary>The other node contains this node.</summary>
		Contains = 0x08,
		/// <summary>The other node is contained by this node.</summary>
		ContainedBy = 0x10,
		/// <summary>The order of the two nodes is implementation-specific.</summary>
		ImplementationSpecific = 0x20,
	}

	/// <summary>Enumerates the types of nodes in the legacy WebKit DOM API.</summary>
	[NoiOS, NoTV, NoMacCatalyst]
	[Deprecated (PlatformName.MacOSX, 10, 14, message: "No longer supported.")]
	public enum DomNodeType : ushort {
		/// <summary>An element node.</summary>
		Element = 1,
		/// <summary>An attribute node.</summary>
		Attribute = 2,
		/// <summary>A text node.</summary>
		Text = 3,
		/// <summary>A CDATA section node.</summary>
		CData = 4,
		/// <summary>An entity reference node.</summary>
		EntityReference = 5,
		/// <summary>An entity node.</summary>
		Entity = 6,
		/// <summary>A processing instruction node.</summary>
		ProcessingInstruction = 7,
		/// <summary>A comment node.</summary>
		Comment = 8,
		/// <summary>A document node.</summary>
		Document = 9,
		/// <summary>A document type (DOCTYPE) node.</summary>
		DocumentType = 10,
		/// <summary>A document fragment node.</summary>
		DocumentFragment = 11,
		/// <summary>A notation node.</summary>
		Notation = 12,
	}

	/// <summary>Enumerates which boundary points to compare in <c>DomRange.CompareBoundaryPoints</c>.</summary>
	[NoiOS, NoTV, NoMacCatalyst]
	[Deprecated (PlatformName.MacOSX, 10, 14, message: "No longer supported.")]
	public enum DomRangeCompareHow : ushort {
		/// <summary>Compare the start of the source range with the start of this range.</summary>
		StartToStart = 0,
		/// <summary>Compare the start of the source range with the end of this range.</summary>
		StartToEnd = 1,
		/// <summary>Compare the end of the source range with the end of this range.</summary>
		EndToEnd = 2,
		/// <summary>Compare the end of the source range with the start of this range.</summary>
		EndToStart = 3,
	}

	/// <summary>Enumerates the caching strategies a legacy <c>WebView</c> can use.</summary>
	[NoiOS, NoTV, NoMacCatalyst]
	[Native]
	public enum WebCacheModel : ulong {
		/// <summary>Suits a web view that shows a single document with no navigation UI. This setting uses the least memory.</summary>
		DocumentViewer,
		/// <summary>Suits a web view that shows a series of documents with UI to move between them, such as a reference browser.</summary>
		DocumentBrowser,
		/// <summary>Suits a web view in an app that acts as the user's primary web browser. This setting caches the most resources and pages.</summary>
		PrimaryWebBrowser,
	}

	/// <summary>Enumerates the phases of DOM event dispatch.</summary>
	[NoiOS, NoTV, NoMacCatalyst]
	[Deprecated (PlatformName.MacOSX, 10, 14, message: "No longer supported.")]
	public enum DomEventPhase : ushort {
		/// <summary>The event is going down through the ancestors of the target, before it reaches the target.</summary>
		Capturing = 1,
		/// <summary>The event has reached its target.</summary>
		AtTarget,
		/// <summary>The event is going back up through the ancestors of the target.</summary>
		Bubbling,
	}

	/// <summary>Enumerates the actions the source of a drag in a legacy <c>WebView</c> can perform.</summary>
	[NoiOS, NoTV, NoMacCatalyst]
	[Deprecated (PlatformName.MacOSX, 10, 14, message: "No longer supported.")]
	[Flags]
	public enum WebDragSourceAction : ulong {
		/// <summary>No action.</summary>
		None = 0,
		/// <summary>Allows DHTML (such as JavaScript) to start a drag.</summary>
		DHTML = 1,
		/// <summary>Allows an image to be dragged.</summary>
		Image = 2,
		/// <summary>Allows a link to be dragged.</summary>
		Link = 4,
		/// <summary>Allows the selection to be dragged.</summary>
		Selection = 8,
#if XAMCORE_5_0
		/// <summary>Allows any of the other actions.</summary>
		/// <remarks>This mask sets the low 32 bits, matching the native API.</remarks>
		Any = uint.MaxValue,
#else
		/// <summary>Allows any of the other actions.</summary>
		Any = UInt64.MaxValue,
#endif
	}

	/// <summary>Enumerates the actions the destination of a drag in a legacy <c>WebView</c> can perform.</summary>
	[NoiOS, NoTV, NoMacCatalyst]
	[Deprecated (PlatformName.MacOSX, 10, 14, message: "No longer supported.")]
	[Flags]
	public enum WebDragDestinationAction : ulong {
		/// <summary>No action.</summary>
		None = 0,
		/// <summary>Allows DHTML (such as JavaScript) to handle the drag.</summary>
		DHTML = 1,
#if XAMCORE_5_0
		/// <summary>Allows the drag to edit an editable document.</summary>
		Edit = 2,
		/// <summary>Allows the drag to load a new page.</summary>
		Load = 4,
		/// <summary>Allows any of the other actions.</summary>
		/// <remarks>This mask sets the low 32 bits, matching the native API.</remarks>
		Any = uint.MaxValue,
#else
		/// <summary>Allows editable documents to be edited by the drag. Despite its name, this value matches <c>WebDragDestinationActionEdit</c> in the native API.</summary>
		Image = 2,
		/// <summary>Allows the drag to load a new page. Despite its name, this value matches <c>WebDragDestinationActionLoad</c> in the native API.</summary>
		Link = 4,
		/// <summary>This value isn't defined in the native API, and isn't supported.</summary>
		[Obsolete ("This API is not available on this platform.")]
		Selection = 8,
		/// <summary>Allows any of the other actions.</summary>
		Any = UInt64.MaxValue,
#endif
	}

	/// <summary>Enumerates the types of actions that can cause navigation in a legacy <c>WebView</c>.</summary>
	[NoiOS, NoTV, NoMacCatalyst]
	[Native]
	public enum WebNavigationType : long {
		/// <summary>A link was clicked.</summary>
		LinkClicked,
		/// <summary>A form was submitted.</summary>
		FormSubmitted,
		/// <summary>The user went back or forward.</summary>
		BackForward,
		/// <summary>The user reloaded the page.</summary>
		Reload,
		/// <summary>A form was submitted again, because the user went back, went forward or reloaded the page.</summary>
		FormResubmitted,
		/// <summary>Navigation is taking place for some other reason.</summary>
		Other,
	}

	// Used as an 'unsigned int' parameter 
	/// <summary>Enumerates the locations of keys on the keyboard, for keyboard events in the legacy WebKit DOM API.</summary>
	[NoiOS, NoTV, NoMacCatalyst]
	[Deprecated (PlatformName.MacOSX, 10, 14, message: "No longer supported.")]
	public enum DomKeyLocation : uint {
		/// <summary>The key isn't on a specific side of the keyboard, and isn't on the numeric keypad.</summary>
		Standard = 0,
		/// <summary>The key is on the left side of the keyboard, such as the left Shift key.</summary>
		Left = 1,
		/// <summary>The key is on the right side of the keyboard, such as the right Shift key.</summary>
		Right = 2,
		/// <summary>The key is on the numeric keypad.</summary>
		NumberPad = 3,
	}

	// Used as an 'int' parameter 
#if XAMCORE_5_0
	/// <summary>Enumerates the units of the scroll amount in a wheel event in the legacy WebKit DOM API.</summary>
#else
	/// <summary>Enumerates the units of the scroll amount in a wheel event in the legacy WebKit DOM API.</summary>
	/// <remarks><c>DomWheelEvent.WheelDelta</c> returns a scroll amount, not one of these units, even though its type is <see cref="DomDelta" />. Cast it to <see langword="int" /> to get the scroll amount.</remarks>
#endif
	[NoiOS, NoTV, NoMacCatalyst]
	[Deprecated (PlatformName.MacOSX, 10, 14, message: "No longer supported.")]
	public enum DomDelta : int {
		/// <summary>The scroll amount is in pixels.</summary>
		Pixel = 0,
		/// <summary>The scroll amount is in lines.</summary>
		Line = 1,
		/// <summary>The scroll amount is in pages.</summary>
		Page = 2,
	}
}
