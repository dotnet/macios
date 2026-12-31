// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

#if !__TVOS__

using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
using CoreGraphics;
#if __MACOS__
using AppKit;
#endif
using WebKit;

namespace MonoTouchFixtures.ObjCRuntime {
	[TestFixture]
	[Preserve (AllMembers = true)]
	public class EnumConversionTest {
#if __MACOS__
		[DllImport (Constants.ObjectiveCLibrary, EntryPoint = "objc_msgSend")]
		static extern nuint GetNativeValue (IntPtr handle, IntPtr selector);

		[DllImport (Constants.ObjectiveCLibrary, EntryPoint = "objc_msgSend")]
		static extern void SetNativeValue (IntPtr handle, IntPtr selector, nuint value);

		[DllImport (Constants.ObjectiveCLibrary, EntryPoint = "objc_msgSend")]
		static extern nuint ExchangeNativeValues (IntPtr handle, IntPtr selector, ref nuint value, out nuint output);

		[DllImport (Constants.ObjectiveCLibrary, EntryPoint = "objc_msgSend")]
		static extern nuint ExchangeOptionalNativeValues (IntPtr handle, IntPtr selector, IntPtr value, IntPtr output);

		[DllImport (Constants.ObjectiveCLibrary, EntryPoint = "objc_msgSend")]
		static extern nuint ExchangeCategoryValues (IntPtr handle, IntPtr selector, out nuint output, ref nuint value);

		[DllImport (Constants.ObjectiveCLibrary, EntryPoint = "objc_msgSend")]
		static extern nint InvokeSignedNativeValue (IntPtr handle, IntPtr selector, nint value);

		[Test]
		public void DynamicallyConnectedCallbacks ()
		{
			if (!Runtime.DynamicRegistrationSupported)
				Assert.Ignore ("This test requires support for dynamic registration.");

			using var callbacks = new EnumCallbacks ();
			var exchange = new EnumExchange (callbacks.Exchange);
			var exchangeSelector = new Selector ("dynamicEnumExchange:output:");
			Runtime.ConnectMethod (exchange.Method, exchangeSelector);
			callbacks.ReturnValue = NSImageInterpolation.High;
			nuint value = 4;
			var result = ExchangeNativeValues (callbacks.Handle, exchangeSelector.Handle, ref value, out var output);
			Assert.That (callbacks.ReceivedValue, Is.EqualTo (NSImageInterpolation.Medium), "Dynamic ref input");
			Assert.That (value, Is.EqualTo ((nuint) 3), "Dynamic ref writeback");
			Assert.That (output, Is.EqualTo ((nuint) 3), "Dynamic out writeback");
			Assert.That (result, Is.EqualTo ((nuint) 3), "Dynamic enum return");

			var integer = new Func<long, long> (callbacks.Increment);
			var integerSelector = new Selector ("dynamicInteger:");
			Runtime.ConnectMethod (integer.Method, integerSelector);
			Assert.That (InvokeSignedNativeValue (callbacks.Handle, integerSelector.Handle, 41), Is.EqualTo ((nint) 42), "Dynamic integer");
		}

		delegate NSImageInterpolation EnumExchange (ref NSImageInterpolation value, out NSImageInterpolation output);

#if !XAMCORE_5_0
		[TestCase (NSImageInterpolation.Default, 0)]
		[TestCase (NSImageInterpolation.None, 1)]
		[TestCase (NSImageInterpolation.Low, 2)]
		[TestCase (NSImageInterpolation.Medium, 4)]
		[TestCase (NSImageInterpolation.High, 3)]
		[TestCase ((NSImageInterpolation) 42, 42)]
		public void ImageInterpolation (NSImageInterpolation managed, int native)
		{
			Assert.That (NSImageInterpolationExtensions.ToNative (managed), Is.EqualTo ((nuint) native), "ToNative");
			Assert.That (NSImageInterpolationExtensions.ToManaged ((nuint) native), Is.EqualTo (managed), "ToManaged");
		}
#endif

		[TestCase (NSImageInterpolation.Medium, 4)]
		[TestCase (NSImageInterpolation.High, 3)]
		public void ImageInterpolationProperty (NSImageInterpolation managed, int native)
		{
			using var bitmap = new NSBitmapImageRep (IntPtr.Zero, 10, 10, 8, 4, true, false, NSColorSpace.DeviceRGB, 0, 0);
			using var context = NSGraphicsContext.FromBitmap (bitmap);
			context.ImageInterpolation = managed;
			Assert.That (GetNativeValue (context.Handle, Selector.GetHandle ("imageInterpolation")), Is.EqualTo ((nuint) native), "Native getter");
			SetNativeValue (context.Handle, Selector.GetHandle ("setImageInterpolation:"), (nuint) native);
			Assert.That (context.ImageInterpolation, Is.EqualTo (managed), "Managed getter");
		}

		[TestCase (NSImageInterpolation.Medium, 4)]
		[TestCase (NSImageInterpolation.High, 3)]
		[TestCase ((NSImageInterpolation) 42, 42)]
		public void ImageInterpolationOverride (NSImageInterpolation managed, int native)
		{
			using var context = new InterpolationContext ();
			SetNativeValue (context.Handle, Selector.GetHandle ("setImageInterpolation:"), (nuint) native);
			Assert.That (context.LastSetValue, Is.EqualTo (managed), "Override setter argument");
			context.ReturnValue = managed;
			Assert.That (GetNativeValue (context.Handle, Selector.GetHandle ("imageInterpolation")), Is.EqualTo ((nuint) native), "Override getter return value");
		}

		[Preserve (AllMembers = true)]
		class InterpolationContext : NSGraphicsContext {
			public NSImageInterpolation LastSetValue { get; private set; }
			public NSImageInterpolation ReturnValue { get; set; }
			public override NSImageInterpolation ImageInterpolation {
				get => ReturnValue;
				set => LastSetValue = value;
			}
		}

		[TestCase (NSTextAlignment.Center, 1)]
		[TestCase (NSTextAlignment.Right, 2)]
		public void TextAlignmentOverride (NSTextAlignment managed, int arm64Native)
		{
			var native = (nuint) arm64Native;
#if !XAMCORE_5_0
			if (!Runtime.IsARM64CallingConvention)
				native = (nuint) (ulong) managed;
#endif
			using var field = new AlignmentField ();
			SetNativeValue (field.Handle, Selector.GetHandle ("setAlignment:"), native);
			Assert.That (field.LastSetValue, Is.EqualTo (managed), "Override setter argument");
			Assert.That (field.Alignment, Is.EqualTo (managed), "Forwarded base setter");
			Assert.That (GetNativeValue (field.Handle, Selector.GetHandle ("alignment")), Is.EqualTo (native), "Override getter forwarding to base");
		}

		[Preserve (AllMembers = true)]
		class AlignmentField : NSTextField {
			public NSTextAlignment LastSetValue { get; private set; }

			public override NSTextAlignment Alignment {
				get => base.Alignment;
				set {
					LastSetValue = value;
					base.Alignment = value;
				}
			}
		}

		[TestCase (NSImageInterpolation.Medium, 4, NSImageInterpolation.High, 3)]
		[TestCase (NSImageInterpolation.High, 3, NSImageInterpolation.Medium, 4)]
		[TestCase ((NSImageInterpolation) 42, 42, (NSImageInterpolation) 42, 42)]
		public void NativeEnumRefOut (NSImageInterpolation managed, int native, NSImageInterpolation managedOutput, int nativeOutput)
		{
			using var callbacks = new EnumCallbacks ();
			callbacks.ReturnValue = managedOutput;
			var value = (nuint) native;
			var result = ExchangeNativeValues (callbacks.Handle, Selector.GetHandle ("exchange:output:"), ref value, out var output);
			Assert.That (callbacks.ReceivedValue, Is.EqualTo (managed), "Ref argument");
			Assert.That (value, Is.EqualTo ((nuint) nativeOutput), "Ref writeback");
			Assert.That (output, Is.EqualTo ((nuint) nativeOutput), "Out writeback");
			Assert.That (result, Is.EqualTo ((nuint) nativeOutput), "Return value");
		}

		[TestCase (false, false)]
		[TestCase (false, true)]
		[TestCase (true, false)]
		[TestCase (true, true)]
		public unsafe void OptionalNativeEnumRefOut (bool omitValue, bool omitOutput)
		{
			var registrar = global::XamarinTests.ObjCRuntime.Registrar.CurrentRegistrar;
			if (registrar == global::XamarinTests.ObjCRuntime.Registrars.Dynamic ||
				(registrar == global::XamarinTests.ObjCRuntime.Registrars.Static && !RuntimeInformation.FrameworkDescription.StartsWith ("Mono")))
				Assert.Ignore ("Null byrefs require direct managed callbacks or the Mono classic-static registrar.");

			using var callbacks = new EnumCallbacks ();
			nuint value = 4;
			nuint output = 42;
			var result = ExchangeOptionalNativeValues (callbacks.Handle, Selector.GetHandle ("optionalExchange:output:"),
				omitValue ? IntPtr.Zero : (IntPtr) (&value), omitOutput ? IntPtr.Zero : (IntPtr) (&output));
			Assert.That (callbacks.OmittedValue, Is.EqualTo (omitValue), "Null ref argument");
			Assert.That (callbacks.OmittedOutput, Is.EqualTo (omitOutput), "Null out argument");
			if (!omitValue)
				Assert.That (callbacks.ReceivedValue, Is.EqualTo (NSImageInterpolation.Medium), "Ref input");
			Assert.That (value, Is.EqualTo ((nuint) (omitValue ? 4 : 3)), "Ref writeback");
			Assert.That (output, Is.EqualTo ((nuint) (omitOutput ? 42 : 2)), "Out writeback");
			Assert.That (result, Is.EqualTo ((nuint) 3), "Return value");
		}

		[TestCase (4, 3)]
		[TestCase (3, 2)]
		[TestCase (42, 42)]
		public void NativeEnumCategoryRefOut (int native, int nativeOutput)
		{
			using var str = new NSString ("Enum category");
			var value = (nuint) native;
			var result = ExchangeCategoryValues (str.Handle, Selector.GetHandle ("enumConversionOutput:value:"), out var output, ref value);
			Assert.That (result, Is.EqualTo ((nuint) native), "Category ref input");
			Assert.That (value, Is.EqualTo ((nuint) nativeOutput), "Category ref writeback");
			Assert.That (output, Is.EqualTo ((nuint) nativeOutput), "Category out writeback");
		}

		[TestCase (NSImageResizingMode.Stretch, 1)]
		[TestCase (NSImageResizingMode.Tile, 0)]
		[TestCase ((NSImageResizingMode) (-1), -1)]
		public void SignedNativeEnumCallback (NSImageResizingMode managed, int arm64Native)
		{
			var native = (nint) arm64Native;
#if !XAMCORE_5_0
			if (!Runtime.IsARM64CallingConvention)
				native = (nint) (long) managed;
#endif
			using var callbacks = new EnumCallbacks ();
			callbacks.ResizingMode = managed;
			var result = InvokeSignedNativeValue (callbacks.Handle, Selector.GetHandle ("resize:"), native);
			Assert.That (callbacks.ReceivedResizingMode, Is.EqualTo (managed), "Signed argument");
			Assert.That (result, Is.EqualTo (native), "Signed return value");
		}

		[Preserve (AllMembers = true)]
		class EnumCallbacks : NSObject {
			public NSImageInterpolation ReceivedValue { get; private set; }
			public NSImageInterpolation ReturnValue { get; set; }
			public NSImageResizingMode ReceivedResizingMode { get; private set; }
			public NSImageResizingMode ResizingMode { get; set; }
			public bool OmittedValue { get; private set; }
			public bool OmittedOutput { get; private set; }

			public long Increment (long value)
			{
				return value + 1;
			}

			[Export ("exchange:output:")]
			public NSImageInterpolation Exchange (ref NSImageInterpolation value, out NSImageInterpolation output)
			{
				ReceivedValue = value;
				value = ReturnValue;
				output = ReturnValue;
				return ReturnValue;
			}

			[Export ("optionalExchange:output:")]
			public NSImageInterpolation OptionalExchange (ref NSImageInterpolation value, out NSImageInterpolation output)
			{
				Unsafe.SkipInit (out output);
				OmittedValue = Unsafe.IsNullRef (ref value);
				OmittedOutput = Unsafe.IsNullRef (ref output);
				if (!OmittedValue) {
					ReceivedValue = value;
					value = NSImageInterpolation.High;
				}
				if (!OmittedOutput)
					output = NSImageInterpolation.Low;
				return NSImageInterpolation.High;
			}

			[Export ("resize:")]
			public NSImageResizingMode Resize (NSImageResizingMode value)
			{
				ReceivedResizingMode = value;
				return ResizingMode;
			}
		}

		[TestCase (NSImageResizingMode.Stretch, 1)]
		[TestCase (NSImageResizingMode.Tile, 0)]
		public void ImageResizingMode (NSImageResizingMode managed, int arm64Native)
		{
			var native = (nint) arm64Native;
#if !XAMCORE_5_0
			if (!Runtime.IsARM64CallingConvention)
				native = (nint) (long) managed;
			Assert.That (NSImageResizingModeExtensions.ToNative (managed), Is.EqualTo (native), "ToNative");
			Assert.That (NSImageResizingModeExtensions.ToManaged (native), Is.EqualTo (managed), "ToManaged");
#endif
			using var image = new NSImage ();
			image.ResizingMode = managed;
			Assert.That (GetNativeValue (image.Handle, Selector.GetHandle ("resizingMode")), Is.EqualTo ((nuint) native), "Native getter");
			Assert.That (image.ResizingMode, Is.EqualTo (managed), "Managed getter");
		}

		[TestCase (NSTextAlignment.Left, 0)]
		[TestCase (NSTextAlignment.Center, 1)]
		[TestCase (NSTextAlignment.Right, 2)]
		[TestCase (NSTextAlignment.Justified, 3)]
		[TestCase (NSTextAlignment.Natural, 4)]
		public void TextAlignment (NSTextAlignment managed, int arm64Native)
		{
			var native = (nuint) arm64Native;
#if !XAMCORE_5_0
			if (!Runtime.IsARM64CallingConvention)
				native = (nuint) (ulong) managed;
			Assert.That (NSTextAlignmentExtensions.ToNative (managed), Is.EqualTo (native), "ToNative");
			Assert.That (NSTextAlignmentExtensions.ToManaged (native), Is.EqualTo (managed), "ToManaged");
#endif
			using var field = new NSTextField ();
			field.Alignment = managed;
			Assert.That (GetNativeValue (field.Handle, Selector.GetHandle ("alignment")), Is.EqualTo (native), "Native getter");
			Assert.That (field.Alignment, Is.EqualTo (managed), "Managed getter");
		}

		[TestCase (NSTickMarkPosition.Below, 0)]
		[TestCase (NSTickMarkPosition.Above, 1)]
		[TestCase (NSTickMarkPosition.Left, 1)]
		[TestCase (NSTickMarkPosition.Right, 0)]
		[TestCase (NSTickMarkPosition.Leading, 1)]
		[TestCase (NSTickMarkPosition.Trailing, 0)]
		public void TickMarkPosition (NSTickMarkPosition managed, int native)
		{
#if !XAMCORE_5_0
			Assert.That (NSTickMarkPositionExtensions.ToNative (managed), Is.EqualTo ((nuint) native), "ToNative");
			Assert.That (NSTickMarkPositionExtensions.ToManaged ((nuint) native), Is.EqualTo ((NSTickMarkPosition) native), "Canonical ToManaged");
#endif
			using var slider = new NSSlider ();
			slider.TickMarkPosition = managed;
			Assert.That (GetNativeValue (slider.Handle, Selector.GetHandle ("tickMarkPosition")), Is.EqualTo ((nuint) native), "Native getter");
			Assert.That (slider.TickMarkPosition, Is.EqualTo ((NSTickMarkPosition) native), "Canonical managed getter");
		}
#endif

#if !XAMCORE_5_0
		[TestCase (WKMediaPlaybackState.None, 0)]
		[TestCase (WKMediaPlaybackState.Playing, 1)]
		[TestCase (WKMediaPlaybackState.Paused, 2)]
		[TestCase (WKMediaPlaybackState.Suspended, 3)]
		[TestCase ((WKMediaPlaybackState) 42, 42)]
		public void MediaPlaybackState (WKMediaPlaybackState managed, int native)
		{
			TestRuntime.AssertXcodeVersion (12, 5);
			Assert.That (WKMediaPlaybackStateExtensions.ToNative (managed), Is.EqualTo ((nuint) native), "ToNative");
			Assert.That (WKMediaPlaybackStateExtensions.ToManaged ((nuint) native), Is.EqualTo (managed), "ToManaged");
		}
#endif

		[TestCase (1, WKMediaPlaybackState.Playing)]
		[TestCase (2, WKMediaPlaybackState.Paused)]
		[TestCase (3, WKMediaPlaybackState.Suspended)]
		public void MediaPlaybackStateCompletion (int native, WKMediaPlaybackState expected)
		{
			TestRuntime.AssertXcodeVersion (13, 0);
			using var configuration = new WKWebViewConfiguration ();
			using var view = new MediaPlaybackStateWebView (configuration);
			view.NativeState = (nuint) native;
			WKMediaPlaybackState? actual = null;
			view.RequestState (state => actual = state);
			Assert.That (actual, Is.EqualTo (expected), "Completion handler state");
		}

		[Preserve (AllMembers = true)]
		class MediaPlaybackStateWebView : WKWebView {
			public nuint NativeState { get; set; }

			public MediaPlaybackStateWebView (WKWebViewConfiguration configuration)
				: base (CGRect.Empty, configuration)
			{
			}

			public void RequestState (Action<WKMediaPlaybackState> completion)
			{
				// Dispatch through the generated binding to our raw native completion-block implementation.
				IsDirectBinding = true;
				try {
					base.RequestMediaPlaybackState (completion);
				} finally {
					IsDirectBinding = false;
				}
			}

			[UnmanagedFunctionPointer (CallingConvention.Cdecl)]
			delegate void NativeCompletion (IntPtr block, nuint state);

			[Export ("requestMediaPlaybackStateWithCompletionHandler:")]
			public unsafe void RequestNativeState (IntPtr completion)
			{
				var block = (BlockLiteral*) completion;
				block->GetDelegateForBlock<NativeCompletion> () (completion, NativeState);
			}
		}
	}

#if __MACOS__
	[global::ObjCRuntime.Category (typeof (NSString))]
	[Preserve (AllMembers = true)]
	static class EnumConversionCategory {
		[Export ("enumConversionOutput:value:")]
		public static NSImageInterpolation Exchange (this NSString str, out NSImageInterpolation output, ref NSImageInterpolation value)
		{
			var input = value;
			switch (value) {
			case NSImageInterpolation.Medium:
				value = NSImageInterpolation.High;
				break;
			case NSImageInterpolation.High:
				value = NSImageInterpolation.Low;
				break;
			}
			output = value;
			return input;
		}
	}
#endif
}

#endif
