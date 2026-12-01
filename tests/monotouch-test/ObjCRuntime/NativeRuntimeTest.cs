using System.Text;

namespace MonoTouchFixtures.ObjCRuntime {

	[TestFixture]
	[Preserve (AllMembers = true)]
	public class NativeRuntimeTest {
		// bool xamarin_collapse_struct_name (const char *type, char struct_name[], int max_char, GCHandle *exception_gchandle)
		[DllImport ("__Internal")]
		unsafe static extern byte xamarin_collapse_struct_name (string type, StringBuilder struct_name, int max_char, ref IntPtr exception_gchandle);

		[Test]
		public void XamarinCollapseStructName ()
		{
			AssertCollapsed ("{MKCoordinateRegion={CLLocationCoordinate2D=dd}{MKCoordinateSpan=dd}}", "dddd", "1");
			AssertCollapsed ("{CGRect=dddd}", "dddd", "2");
			AssertCollapsed ("^q", "^", "3");
			AssertCollapsed ("@?", "@", "4");
			AssertCollapsed ("^{CGRect={CGPoint=dd}{CGSize=dd}}", "^", "5");
		}

		void AssertCollapsed (string input, string expected, string message)
		{
			var sb = new StringBuilder (255);
			var exception_gchandle = IntPtr.Zero;
			var rv = xamarin_collapse_struct_name (input, sb, sb.Length - 1, ref exception_gchandle);
			Assert.That (rv, Is.Not.EqualTo (0), $"rv/{message}");
			Assert.That (exception_gchandle, Is.EqualTo (IntPtr.Zero), $"exc/{message}");
			Assert.That (sb.ToString (), Is.EqualTo (expected), $"actual/{message}");
		}

		[DllImport ("__Internal")]
		static extern NativeHandle x_create_matrix_output_test ();

		[DllImport ("__Internal")]
		unsafe static extern byte xamarin_simd__bool_objc_msgSend_out_NMatrix4_NativeHandle_ref_NativeHandle (NativeHandle receiver, IntPtr selector, CoreGraphics.NMatrix4* output, NativeHandle joint, out NativeHandle error);

		[DllImport ("__Internal")]
		unsafe static extern byte xamarin_simd__bool_objc_msgSendSuper_out_NMatrix4_NativeHandle_ref_NativeHandle (ref Messaging.objc_super receiver, IntPtr selector, CoreGraphics.NMatrix4* output, NativeHandle joint, out NativeHandle error);

		[TestCase (false, false)]
		[TestCase (false, true)]
		[TestCase (true, false)]
		[TestCase (true, true)]
		public unsafe void MatrixOutputAlignment (bool useSuper, bool success)
		{
			using var receiver = Runtime.GetNSObject<NSObject> (x_create_matrix_output_test (), true);
			using var joint = new NSObject ();
			var selector = Selector.GetHandle ("getMatrix:joint:error:");
			var super = new Messaging.objc_super {
				Handle = receiver.Handle,
				SuperHandle = Class.GetHandle ("MatrixOutputTest"),
			};

			var size = sizeof (CoreGraphics.NMatrix4) + 32;
			byte* storage = stackalloc byte [size];
			for (var index = 0; index < size; index++)
				storage [index] = 0x5a;

			// Match scalar-float alignment while deliberately violating native SIMD alignment.
			var output = (CoreGraphics.NMatrix4*) ((((nuint) storage + 15) & ~(nuint) 15) + 4);
			Assert.That ((nuint) output % 16, Is.EqualTo ((nuint) 4), "Caller output alignment");

			var jointHandle = success ? joint.Handle : NativeHandle.Zero;
			NativeHandle errorHandle;
			var result = useSuper
				? xamarin_simd__bool_objc_msgSendSuper_out_NMatrix4_NativeHandle_ref_NativeHandle (ref super, selector, output, jointHandle, out errorHandle)
				: xamarin_simd__bool_objc_msgSend_out_NMatrix4_NativeHandle_ref_NativeHandle (receiver.Handle, selector, output, jointHandle, out errorHandle);
			GC.KeepAlive (receiver);
			GC.KeepAlive (joint);

			Assert.That (result, Is.EqualTo (success ? (byte) 1 : (byte) 0), "Boolean result");
			using var error = Runtime.GetNSObject<NSError> (errorHandle);
			if (success) {
				Assert.That (error, Is.Null, "Success error");
			} else {
				Assert.That (error, Is.Not.Null, "Failure error");
				Assert.That (error.Domain, Is.EqualTo ("MatrixOutputTest"), "Failure domain");
				Assert.That (error.Code, Is.EqualTo ((nint) 42), "Failure code");
			}

			for (var index = 0; index < 16; index++)
				Assert.That (((float*) output) [index], Is.EqualTo (success ? index + 1f : 0f), $"Matrix field {index}");
			for (var index = 0; index < size; index++)
				if (storage + index < (byte*) output || storage + index >= (byte*) output + sizeof (CoreGraphics.NMatrix4))
					Assert.That (storage [index], Is.EqualTo ((byte) 0x5a), $"Canary {index}");
		}

		[DllImport ("__Internal")]
		static extern int x_get_nsobject_data_with_association_lock (IntPtr handle, out IntPtr data);

		[DllImport ("__Internal")]
		static extern IntPtr xamarin_get_nsobject_data_trampoline (IntPtr handle, IntPtr selector);

		[DllImport ("__Internal")]
		static extern IntPtr xamarin_get_gchandle_with_flags (IntPtr handle, out uint flags);

		[DllImport ("__Internal")]
		static extern byte xamarin_set_gchandle_trampoline (IntPtr handle, IntPtr selector, IntPtr gchandle, uint flags, IntPtr data);

		[Test]
		public void NSObjectDataWithoutAssociationLock ()
		{
			if (!Runtime.DynamicRegistrationSupported || global::XamarinTests.ObjCRuntime.Registrar.IsStaticRegistrar)
				Assert.Ignore ("This test requires the dynamic registrar.");

			using var obj = new DynamicNSObjectData ();
			var expected = xamarin_get_nsobject_data_trampoline (obj.Handle, IntPtr.Zero);
			Assert.That (expected, Is.Not.EqualTo (IntPtr.Zero), "Initial data");

			var result = x_get_nsobject_data_with_association_lock (obj.Handle, out var actual);
			Assert.That (result, Is.EqualTo (0), "Data lookup must complete while another thread holds the association lock (1: lock not acquired, 2: lookup timed out)");
			Assert.That (actual, Is.EqualTo (expected), "Data");
		}

		[Test]
		public void NSObjectDataGCHandleUpdates ()
		{
			if (!Runtime.DynamicRegistrationSupported || global::XamarinTests.ObjCRuntime.Registrar.IsStaticRegistrar)
				Assert.Ignore ("This test requires the dynamic registrar.");

			var obj = new DynamicNSObjectData ();
			var handle = obj.Handle;
			var expected = xamarin_get_nsobject_data_trampoline (handle, IntPtr.Zero);
			Assert.That (expected, Is.Not.EqualTo (IntPtr.Zero), "Initial data");
			var gchandle = xamarin_get_gchandle_with_flags (handle, out var flags);
			Assert.That (gchandle, Is.Not.EqualTo (IntPtr.Zero), "GCHandle");

			try {
				Assert.That (xamarin_set_gchandle_trampoline (handle, IntPtr.Zero, gchandle, flags, IntPtr.Zero), Is.Not.EqualTo (0), "Update GCHandle");
				Assert.That (xamarin_get_nsobject_data_trampoline (handle, IntPtr.Zero), Is.EqualTo (expected), "Null data must preserve existing data");

				Assert.That (xamarin_set_gchandle_trampoline (handle, IntPtr.Zero, IntPtr.Zero, 0, IntPtr.Zero), Is.Not.EqualTo (0), "Clear GCHandle");
				Assert.That (xamarin_get_gchandle_with_flags (handle, out var clearedFlags), Is.EqualTo (IntPtr.Zero), "Cleared GCHandle");
				Assert.That (clearedFlags, Is.EqualTo (0), "Cleared flags");
				Assert.That (xamarin_get_nsobject_data_trampoline (handle, IntPtr.Zero), Is.EqualTo (expected), "Clearing a GCHandle must preserve data");
			} finally {
				xamarin_set_gchandle_trampoline (handle, IntPtr.Zero, gchandle, flags, expected);
				obj.Dispose ();
			}

			Assert.That (xamarin_get_nsobject_data_trampoline (handle, IntPtr.Zero), Is.EqualTo (IntPtr.Zero), "Data must be removed before the native pointer can be reused");
		}

		[Register ("NativeRuntimeTest_NSObjectData")]
		class DynamicNSObjectData : NSObject {
		}
	}
}
