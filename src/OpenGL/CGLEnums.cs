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

	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("macos")]
	[ObsoletedOSPlatform ("macos10.14", "Use 'Metal' Framework instead.")]
	[NativeName ("_CGLPixelFormatAttribute")]
	public enum CGLPixelFormatAttribute : uint {
		/// <summary>To be added.</summary>
		AllRenderers = 1,
		/// <summary>To be added.</summary>
		DoubleBuffer = 5,
		/// <summary>To be added.</summary>
		Stereo = 6,
		/// <summary>To be added.</summary>
		AuxBuffers = 7,
		/// <summary>To be added.</summary>
		ColorSize = 8,
		/// <summary>To be added.</summary>
		AlphaSize = 11,
		/// <summary>To be added.</summary>
		DepthSize = 12,
		/// <summary>To be added.</summary>
		StencilSize = 13,
		/// <summary>To be added.</summary>
		AccumSize = 14,
		/// <summary>To be added.</summary>
		MinimumPolicy = 51,
		/// <summary>To be added.</summary>
		MaximumPolicy = 52,
		/// <summary>To be added.</summary>
		OffScreen = 53,
		/// <summary>To be added.</summary>
		FullScreen = 54,
		/// <summary>To be added.</summary>
		SampleBuffers = 55,
		/// <summary>To be added.</summary>
		Samples = 56,
		/// <summary>To be added.</summary>
		AuxDepthStencil = 57,
		/// <summary>To be added.</summary>
		ColorFloat = 58,
		/// <summary>To be added.</summary>
		Multisample = 59,
		/// <summary>To be added.</summary>
		Supersample = 60,
		/// <summary>To be added.</summary>
		SampleAlpha = 61,
		/// <summary>To be added.</summary>
		RendererID = 70,
		/// <summary>To be added.</summary>
		SingleRenderer = 71,
		/// <summary>To be added.</summary>
		NoRecovery = 72,
		/// <summary>To be added.</summary>
		Accelerated = 73,
		/// <summary>To be added.</summary>
		ClosestPolicy = 74,
		/// <summary>To be added.</summary>
		Robust = 75,
		/// <summary>To be added.</summary>
		BackingStore = 76,
		/// <summary>To be added.</summary>
		MPSafe = 78,
		/// <summary>To be added.</summary>
		Window = 80,
		/// <summary>To be added.</summary>
		MultiScreen = 81,
		/// <summary>To be added.</summary>
		Compliant = 83,
		/// <summary>To be added.</summary>
		ScreenMask = 84,
		/// <summary>To be added.</summary>
		PixelBuffer = 90,
		/// <summary>To be added.</summary>
		RemotePixelBuffer = 91,
		/// <summary>To be added.</summary>
		AllowOfflineRenderers = 96,
		/// <summary>To be added.</summary>
		AcceleratedCompute = 97,
		/// <summary>To be added.</summary>
		VirtualScreenCount = 128,
	}

}
