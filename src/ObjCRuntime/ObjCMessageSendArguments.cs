// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Runtime.InteropServices;

#nullable enable

namespace ObjCRuntime {

	// The build rewrites eligible objc_msgSend and objc_msgSendSuper P/Invokes to pass a pointer to this
	// struct as the first argument to the xamarin_fixed_objc_msgSend trampoline, instead of the receiver.
	// The first two fields have the same layout as objc_super, so for super sends the trampoline passes
	// the pointer on unchanged. A zero class handle means a direct send to the receiver.
	// The build makes this type public if it's used from another assembly, otherwise it's trimmed away.
	[StructLayout (LayoutKind.Sequential)]
	readonly ref struct ObjCMessageSendArguments {
		readonly IntPtr receiver;
		readonly IntPtr classHandle;
		readonly nint frameLength;

		public ObjCMessageSendArguments (IntPtr receiver, nint frameLength)
		{
			this.receiver = receiver;
			this.frameLength = frameLength;
		}

		public unsafe ObjCMessageSendArguments (ObjCSuper* super, nint frameLength)
		{
			var handles = (IntPtr*) super;
			receiver = handles [0];
			classHandle = handles [1];
			this.frameLength = frameLength;
		}
	}
}
