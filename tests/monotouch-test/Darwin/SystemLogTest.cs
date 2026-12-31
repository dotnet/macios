// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#if __MACOS__
using System.IO;
using System.Runtime.InteropServices;

using Darwin;

namespace MonoTouchFixtures.Darwin {
	[TestFixture]
	[Preserve (AllMembers = true)]
	public class SystemLogTest {
		[DllImport (Constants.libcLibrary)]
		static extern int dup (int descriptor);

		[DllImport (Constants.libcLibrary)]
		static extern IntPtr asl_open_path ([MarshalAs (UnmanagedType.LPUTF8Str)] string path, uint options);

		[DllImport (Constants.libcLibrary)]
		static extern IntPtr asl_next (IntPtr handle);

		[DllImport (Constants.libcLibrary)]
		static extern IntPtr asl_get (IntPtr handle, [MarshalAs (UnmanagedType.LPUTF8Str)] string key);

		[DllImport (Constants.libcLibrary)]
		static extern void asl_free (IntPtr handle);

		[DllImport (Constants.libcLibrary)]
		static extern void asl_close (IntPtr handle);

		static string [] Capture (Action<SystemLog> write)
		{
			var path = Path.GetTempFileName ();
			try {
				using (var stream = File.Open (path, FileMode.Create, FileAccess.ReadWrite)) {
					var descriptor = checked ((int) stream.SafeFileHandle.DangerousGetHandle ());
					// The file-backed ASL client closes its descriptor when disposed.
					var clientDescriptor = dup (descriptor);
					Assert.That (clientDescriptor, Is.GreaterThanOrEqualTo (0), "Duplicate descriptor");
					using (var log = new SystemLog (clientDescriptor, "SystemLogTest", "user")) {
						log.AddLogFile (descriptor);
						log.RemoveLogFile (descriptor);
						write (log);
					}
					stream.Flush (true);
				}

				var reader = asl_open_path (path, 0);
				Assert.That (reader, Is.Not.EqualTo (IntPtr.Zero), "Open log file");
				try {
					var message = asl_next (reader);
					Assert.That (message, Is.Not.EqualTo (IntPtr.Zero), "Read logged message");
					try {
						return new [] {
							Marshal.PtrToStringUTF8 (asl_get (message, "Message")),
							Marshal.PtrToStringUTF8 (asl_get (message, "Level")),
							Marshal.PtrToStringUTF8 (asl_get (message, "Custom")),
						};
					} finally {
						asl_free (message);
					}
				} finally {
					asl_close (reader);
				}
			} finally {
				File.Delete (path);
			}
		}

		[TestCase ("100% %s %n {0} caf\u00e9", "100% %s %n {0} caf\u00e9")]
		[TestCase ("", null)]
		public void LogText (string text, string expected)
		{
			var values = Capture (log => Assert.That (log.Log (text), Is.Zero, "Send text"));
			Assert.That (values [0], Is.EqualTo (expected), "Literal text");
		}

		[TestCase ("{0}: 100% %s %n caf\u00e9", "value: 100% %s %n caf\u00e9")]
		[TestCase (null, null)]
		public void LogFormattedTextPreservesMessage (string format, string expected)
		{
			using var message = new Message (Message.Kind.Message);
			message.Msg = "original";
			message ["Level"] = "3";
			message ["Custom"] = "retained metadata";
			var values = Capture (log => Assert.That (log.Log (message, format, "value"), Is.Zero, "Send formatted text"));
			Assert.That (values [0], Is.EqualTo (expected), "Formatted text");
			Assert.That (values [1], Is.EqualTo ("3"), "Severity");
			Assert.That (values [2], Is.EqualTo ("retained metadata"), "Metadata");
			Assert.That (message.Msg, Is.EqualTo ("original"), "Original text");
			Assert.That (message ["Level"], Is.EqualTo ("3"), "Original severity");
			Assert.That (message ["Custom"], Is.EqualTo ("retained metadata"), "Original metadata");
			Assert.That (message.Time, Is.Null, "Original timestamp");
		}

		[Test]
		public void MessageAttribute ()
		{
			using var message = new Message (Message.Kind.Message);
			Assert.That (message ["Custom"], Is.Null, "Absent attribute");
			message ["Custom"] = "100% caf\u00e9";
			Assert.That (message ["Custom"], Is.EqualTo ("100% caf\u00e9"), "Attribute value");
			message ["Custom"] = null;
			Assert.That (message ["Custom"], Is.Null, "Cleared value");
			Assert.That (message [0], Is.EqualTo ("Custom"), "Attribute retained");
		}
	}
}
#endif // __MACOS__
