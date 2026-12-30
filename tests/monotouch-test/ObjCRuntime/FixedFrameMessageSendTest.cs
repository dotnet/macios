// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Runtime.InteropServices;

using CoreFoundation;

namespace MonoTouchFixtures.ObjCRuntime {

	// These message sends are rewritten to use the shared fixed-frame trampoline when the test assembly is trimmed
	// on arm64 (see OptimizeObjCMsgSendStep). Most native methods return a string with all their arguments, so
	// any argument the trampoline copies to the wrong stack location shows up as a mismatch.
	[TestFixture]
	[Preserve (AllMembers = true)]
	public class FixedFrameMessageSendTest {
		[StructLayout (LayoutKind.Sequential)]
		struct Tiny {
			public byte A, B, C;
		}

		[StructLayout (LayoutKind.Sequential)]
		struct Hfa {
			public float A, B, C;
		}

		[StructLayout (LayoutKind.Sequential)]
		struct Large {
			public long A, B, C;
		}

		[StructLayout (LayoutKind.Sequential)]
		struct Super {
			public IntPtr Receiver;
			public IntPtr Class;
		}

		const string LIBOBJC = "/usr/lib/libobjc.dylib";

		[DllImport (LIBOBJC, EntryPoint = "objc_msgSend")]
		static extern IntPtr Send (IntPtr receiver, IntPtr selector);

		[DllImport (LIBOBJC, EntryPoint = "objc_msgSend")]
		static extern IntPtr SendTiny (IntPtr receiver, IntPtr selector, long a0, long a1, long a2, long a3, long a4, long a5, Tiny tiny, byte b, short s, int i, byte c);

		[DllImport (LIBOBJC, EntryPoint = "objc_msgSendSuper")]
		static extern unsafe IntPtr SendSuperTiny (Super* super, IntPtr selector, long a0, long a1, long a2, long a3, long a4, long a5, Tiny tiny, byte b, short s, int i, byte c);

		[DllImport (LIBOBJC, EntryPoint = "objc_msgSend")]
		static extern IntPtr SendFloats (IntPtr receiver, IntPtr selector, double d0, double d1, double d2, double d3, double d4, double d5, double d6, double d7, long a0, long a1, long a2, long a3, long a4, long a5, Hfa hfa, float f, long l0, long l1, long l2, long l3, long l4, long l5, long l6, long l7, long l8, long l9, double d);

		[DllImport (LIBOBJC, EntryPoint = "objc_msgSendSuper")]
		static extern unsafe IntPtr SendSuperFloats (Super* super, IntPtr selector, double d0, double d1, double d2, double d3, double d4, double d5, double d6, double d7, long a0, long a1, long a2, long a3, long a4, long a5, Hfa hfa, float f, long l0, long l1, long l2, long l3, long l4, long l5, long l6, long l7, long l8, long l9, double d);

		[DllImport (LIBOBJC, EntryPoint = "objc_msgSend")]
		static extern Large SendLarge (IntPtr receiver, IntPtr selector, long a0, long a1, long a2, long a3, long a4, long a5, long a6, long a7);

		[DllImport (LIBOBJC, EntryPoint = "objc_msgSendSuper")]
		static extern unsafe Large SendSuperLarge (Super* super, IntPtr selector, long a0, long a1, long a2, long a3, long a4, long a5, long a6, long a7);

		const string TinyExpected = "1 2 3 4 5 6 11 22 33 44 -555 666666 77";
		const string FloatsExpected = "1.5 2.5 3.5 4.5 5.5 6.5 7.5 8.5 1 2 3 4 5 6 10.25 20.5 30.75 40.125 11 12 13 14 15 16 17 18 19 20 99.5";

		static IntPtr Create (IntPtr cls)
		{
			return Send (Send (cls, Selector.GetHandle ("alloc")), Selector.GetHandle ("init"));
		}

		// Calls the action with an instance of the base class (for direct sends), and an objc_super struct for an instance
		// of the derived class (for super sends). The derived class overrides the methods, so only a super send reaches the
		// base implementation.
		static void Run (Action<IntPtr, Super> action)
		{
			var baseClass = Class.GetHandle ("FixedFrameMessageSendBase");
			var instance = Create (baseClass);
			var derived = Create (Class.GetHandle ("FixedFrameMessageSendDerived"));
			try {
				action (instance, new Super { Receiver = derived, Class = baseClass });
			} finally {
				Send (instance, Selector.GetHandle ("release"));
				Send (derived, Selector.GetHandle ("release"));
			}
		}

		[Test]
		public unsafe void SmallAggregateAfterExhaustedRegisters ()
		{
			var selector = Selector.GetHandle ("tinyAfterRegisters:a1:a2:a3:a4:a5:tiny:b:s:i:c:");
			var tiny = new Tiny { A = 11, B = 22, C = 33 };
			Run ((instance, super) => {
				var direct = SendTiny (instance, selector, 1, 2, 3, 4, 5, 6, tiny, 44, -555, 666666, 77);
				Assert.That (CFString.FromHandle (direct), Is.EqualTo (TinyExpected), "objc_msgSend");
				var viaSuper = SendSuperTiny (&super, selector, 1, 2, 3, 4, 5, 6, tiny, 44, -555, 666666, 77);
				Assert.That (CFString.FromHandle (viaSuper), Is.EqualTo (TinyExpected), "objc_msgSendSuper");
			});
		}

		[Test]
		public unsafe void FloatingPointAndHfaArgumentsInLargeFrame ()
		{
			var selector = Selector.GetHandle ("floatsAndLargeFrame:d1:d2:d3:d4:d5:d6:d7:a0:a1:a2:a3:a4:a5:hfa:f:l0:l1:l2:l3:l4:l5:l6:l7:l8:l9:d:");
			var hfa = new Hfa { A = 10.25f, B = 20.5f, C = 30.75f };
			Run ((instance, super) => {
				var direct = SendFloats (instance, selector, 1.5, 2.5, 3.5, 4.5, 5.5, 6.5, 7.5, 8.5, 1, 2, 3, 4, 5, 6, hfa, 40.125f, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 99.5);
				Assert.That (CFString.FromHandle (direct), Is.EqualTo (FloatsExpected), "objc_msgSend");
				var viaSuper = SendSuperFloats (&super, selector, 1.5, 2.5, 3.5, 4.5, 5.5, 6.5, 7.5, 8.5, 1, 2, 3, 4, 5, 6, hfa, 40.125f, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 99.5);
				Assert.That (CFString.FromHandle (viaSuper), Is.EqualTo (FloatsExpected), "objc_msgSendSuper");
			});
		}

		[Test]
		public unsafe void IndirectStructReturn ()
		{
			// x64 returns this struct with objc_msgSend_stret, and the optimization only applies to arm64.
			if (!TestRuntime.IsARM64)
				Assert.Ignore ("This test only runs on arm64.");

			var selector = Selector.GetHandle ("largeReturn:a1:a2:a3:a4:a5:a6:a7:");
			Run ((instance, super) => {
				var direct = SendLarge (instance, selector, 1, 2, 3, 4, 5, 6, 7, 8);
				Assert.That ((direct.A, direct.B, direct.C), Is.EqualTo ((10L, 11L, 7008L)), "objc_msgSend");
				var viaSuper = SendSuperLarge (&super, selector, 1, 2, 3, 4, 5, 6, 7, 8);
				Assert.That ((viaSuper.A, viaSuper.B, viaSuper.C), Is.EqualTo ((10L, 11L, 7008L)), "objc_msgSendSuper");
			});
		}
	}
}
