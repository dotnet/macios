//
// Author: Kenneth J. Pouncey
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

#nullable enable

namespace OpenGL {
	/// <summary>Status codes returned by macOS Core OpenGL operations.</summary>
	[SupportedOSPlatform ("macos")]
	[ObsoletedOSPlatform ("macos10.14", "Use 'Metal' Framework instead.")]
	[NativeName ("_CGLError")]
	public enum CGLErrorCode : uint {
		/// <summary>The operation succeeded.</summary>
		NoError = 0,        /* no error */
		/// <summary>A pixel format attribute is invalid.</summary>
		BadAttribute = 10000,   /* invalid pixel format attribute  */
		/// <summary>A renderer property is invalid.</summary>
		BadProperty = 10001,    /* invalid renderer property       */
		/// <summary>The pixel format is invalid.</summary>
		BadPixelFormat = 10002, /* invalid pixel format            */
		/// <summary>The renderer information object is invalid.</summary>
		BadRendererInfo = 10003,    /* invalid renderer info           */
		/// <summary>The OpenGL context is invalid.</summary>
		BadContext = 10004, /* invalid context                 */
		/// <summary>The drawing surface is invalid.</summary>
		BadDrawable = 10005,    /* invalid drawable                */
		/// <summary>The graphics device is invalid.</summary>
		BadDisplay = 10006, /* invalid graphics device         */
		/// <summary>The OpenGL context is in an invalid state.</summary>
		BadState = 10007,   /* invalid context state           */
		/// <summary>A numeric argument is invalid.</summary>
		BadValue = 10008,   /* invalid numerical value         */
		/// <summary>The context supplied for sharing OpenGL objects is invalid.</summary>
		BadMatch = 10009,   /* invalid share context           */
		/// <summary>An argument is not a valid enumeration value for this operation.</summary>
		BadEnumeration = 10010, /* invalid enumerant               */
		/// <summary>The offscreen drawing surface is invalid.</summary>
		BadOffScreen = 10011,   /* invalid offscreen drawable      */
		/// <summary>The fullscreen drawing surface is invalid.</summary>
		BadFullScreen = 10012,  /* invalid offscreen drawable      */
		/// <summary>The window is invalid.</summary>
		BadWindow = 10013,  /* invalid window                  */
		/// <summary>An argument contains an invalid pointer.</summary>
		BadAddress = 10014, /* invalid pointer                 */
		/// <summary>The code module is invalid.</summary>
		BadCodeModule = 10015,  /* invalid code module             */
		/// <summary>The requested memory allocation failed.</summary>
		BadAlloc = 10016,   /* invalid memory allocation       */
		/// <summary>The Core Graphics connection is invalid.</summary>
		BadConnection = 10017,  /* invalid CoreGraphics connection */

	}

	/// <summary>Attributes used to choose or describe a macOS Core OpenGL pixel format.</summary>
	[SupportedOSPlatform ("macos")]
	[ObsoletedOSPlatform ("macos10.14", "Use 'Metal' Framework instead.")]
	[NativeName ("_CGLPixelFormatAttribute")]
	public enum CGLPixelFormatAttribute : uint {
		/// <summary>Consider all available renderers when choosing a pixel format.</summary>
		AllRenderers = 1,
		/// <summary>Request separate front and back color buffers.</summary>
		DoubleBuffer = 5,
		/// <summary>Request separate left and right buffers for stereo rendering.</summary>
		Stereo = 6,
		/// <summary>Specify the number of auxiliary color buffers.</summary>
		AuxBuffers = 7,
		/// <summary>Specify the color buffer size in bits.</summary>
		ColorSize = 8,
		/// <summary>Specify the number of bits in the alpha component.</summary>
		AlphaSize = 11,
		/// <summary>Specify the depth buffer size in bits.</summary>
		DepthSize = 12,
		/// <summary>Specify the stencil buffer size in bits.</summary>
		StencilSize = 13,
		/// <summary>Specify the accumulation buffer size in bits.</summary>
		AccumSize = 14,
		/// <summary>Choose buffers at least as large as requested.</summary>
		MinimumPolicy = 51,
		/// <summary>Choose the largest buffers of the requested types.</summary>
		MaximumPolicy = 52,
		/// <summary>Request a format that supports offscreen drawing.</summary>
		OffScreen = 53,
		/// <summary>Request a format that supports fullscreen drawing.</summary>
		FullScreen = 54,
		/// <summary>Specify the number of multisample buffers.</summary>
		SampleBuffers = 55,
		/// <summary>Specify the number of samples per multisample buffer.</summary>
		Samples = 56,
		/// <summary>Give each auxiliary color buffer its own depth and stencil buffers.</summary>
		AuxDepthStencil = 57,
		/// <summary>Request color buffers with floating-point components.</summary>
		ColorFloat = 58,
		/// <summary>Request multisample antialiasing.</summary>
		Multisample = 59,
		/// <summary>Request supersample antialiasing.</summary>
		Supersample = 60,
		/// <summary>Request alpha filtering in the sample buffer.</summary>
		SampleAlpha = 61,
		/// <summary>Specify the renderer by its ID.</summary>
		RendererID = 70,
		/// <summary>Restrict the pixel format to a single renderer.</summary>
		SingleRenderer = 71,
		/// <summary>Disable renderer failure recovery, such as fallback to a software renderer.</summary>
		NoRecovery = 72,
		/// <summary>Require a hardware-accelerated renderer.</summary>
		Accelerated = 73,
		/// <summary>Choose the color buffer size closest to the requested size.</summary>
		ClosestPolicy = 74,
		/// <summary>Request a renderer that supports robust rendering, a legacy CGL capability.</summary>
		Robust = 75,
		/// <summary>Preserve the contents of the back buffer after swapping buffers.</summary>
		BackingStore = 76,
		/// <summary>Request a renderer that supports the legacy multiprocessor-safe capability.</summary>
		MPSafe = 78,
		/// <summary>Request a format that supports drawing to a window.</summary>
		Window = 80,
		/// <summary>Request a renderer that supports drawing across multiple screens.</summary>
		MultiScreen = 81,
		/// <summary>Restrict selection to renderers that comply with the OpenGL specification.</summary>
		Compliant = 83,
		/// <summary>Supply a display mask to limit which displays the pixel format supports.</summary>
		ScreenMask = 84,
		/// <summary>Request support for rendering to an OpenGL pixel buffer.</summary>
		PixelBuffer = 90,
		/// <summary>Request support for a pixel buffer on a different renderer.</summary>
		RemotePixelBuffer = 91,
		/// <summary>Include renderers that are not currently driving a display.</summary>
		AllowOfflineRenderers = 96,
		/// <summary>Require a hardware-accelerated compute device.</summary>
		AcceleratedCompute = 97,
		/// <summary>Query the number of virtual screens in the pixel format.</summary>
		VirtualScreenCount = 128,
	}

}
