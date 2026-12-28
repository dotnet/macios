//
// SystemLog.cs: Bindings to the kqueue(3) API from Apple
//
// Authors:
//  Miguel de Icaza (miguel@xamarin.com)
//
// Copyright 2012, Xamarin Inc.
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

#nullable enable

#if MONOMAC

using CoreFoundation;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.ComponentModel;

namespace Darwin {
	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	[StructLayout (LayoutKind.Sequential)]
	public struct KernelEvent {
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public IntPtr /* uintptr_tr */ Ident;
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public EventFilter /* int16_t */ Filter;
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public EventFlags /* uint16_t */ Flags;
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public FilterFlags /* uint32_t */ FilterFlags;
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public IntPtr /* uintptr_t */ Data;
		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public IntPtr /* void */ UserData;
	}

	/// <summary>Actions, delivery options, and status flags for kernel queue events.</summary>
	[Flags]
	public enum EventFlags : ushort {
		/// <summary>Register an event and enable it unless it is explicitly disabled.</summary>
		Add = 0x0001,
		/// <summary>Remove the event registration from the queue.</summary>
		Delete = 0x0002,
		/// <summary>Allow the queue to report the event.</summary>
		Enable = 0x0004,
		/// <summary>Keep the registration but stop reporting the event.</summary>
		Disable = 0x0008,
		/// <summary>Report the event once, then remove its registration.</summary>
		OneShot = 0x0010,
		/// <summary>Reset the event state after reporting it.</summary>
		Clear = 0x0020,
		/// <summary>Return a receipt for the change without draining pending events. The receipt has <see cref="Error" /> set, with zero in its data field on success.</summary>
		Receipt = 0x0040,
		/// <summary>Disable the event after reporting it, without removing the registration.</summary>
		Dispatch = 0x0080,

		/// <summary>The first filter-specific bit in the event flags, used for poll behavior by the read filter.</summary>
		Flag0 = 0x1000,
		/// <summary>The second filter-specific bit in the event flags, used for out-of-band data by the read filter.</summary>
		Flag1 = 0x2000,
		/// <summary>A mask for the event flag bits reserved by the system.</summary>
		SystemFlags = unchecked(0xf000),

		// Return values.
		/// <summary>The event source reported an end-of-file condition.</summary>
		EOF = 0x8000,
		/// <summary>The event data field contains a native error code, or zero for a successful receipt.</summary>
		Error = 0x4000,
	}

	/// <summary>Selects the condition that a kernel queue event monitors.</summary>
	public enum EventFilter : short {
		/// <summary>Report when a descriptor is ready for reading.</summary>
		Read = -1,
		/// <summary>Report when a descriptor is ready for writing.</summary>
		Write = -2,
		/// <summary>Report completion of an asynchronous I/O request registered through the request itself.</summary>
		Aio = -3,
		/// <summary>Report changes to the file or directory associated with a descriptor.</summary>
		Vnode = -4,
		/// <summary>Report events for a process identified by its process ID.</summary>
		Proc = -5,
		/// <summary>Report delivery of a specified signal to the calling process.</summary>
		Signal = -6,
		/// <summary>Report expiration of a timer.</summary>
		Timer = -7,
		/// <summary>Report when a Mach port or port set has a message waiting.</summary>
		MachPort = -8,
		/// <summary>Report filesystem events, rather than changes to a particular file or directory.</summary>
		FS = -9,
		/// <summary>Report an event explicitly triggered by the application.</summary>
		User = -10,
		/// <summary>A legacy binding value for virtual memory events. Its numeric value does not match the current SDK's <c>EVFILT_VM</c> constant.</summary>
		VM = -11,
	}

	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	[Flags]
	public enum FilterFlags : uint {
		/// <summary>To be added.</summary>
		ReadPoll = EventFlags.Flag0,
		/// <summary>To be added.</summary>
		ReadOutOfBand = EventFlags.Flag1,
		/// <summary>To be added.</summary>
		ReadLowWaterMark = 0x00000001,

		/// <summary>To be added.</summary>
		WriteLowWaterMark = ReadLowWaterMark,

		/// <summary>To be added.</summary>
		NoteTrigger = 0x01000000,
		/// <summary>To be added.</summary>
		NoteFFNop = 0x00000000,
		/// <summary>To be added.</summary>
		NoteFFAnd = 0x40000000,
		/// <summary>To be added.</summary>
		NoteFFOr = 0x80000000,
		/// <summary>To be added.</summary>
		NoteFFCopy = 0xc0000000,
		/// <summary>To be added.</summary>
		NoteFFCtrlMask = 0xc0000000,
		/// <summary>To be added.</summary>
		NoteFFlagsMask = 0x00ffffff,

		/// <summary>To be added.</summary>
		VNodeDelete = 0x00000001,
		/// <summary>To be added.</summary>
		VNodeWrite = 0x00000002,
		/// <summary>To be added.</summary>
		VNodeExtend = 0x00000004,
		/// <summary>To be added.</summary>
		VNodeAttrib = 0x00000008,
		/// <summary>To be added.</summary>
		VNodeLink = 0x00000010,
		/// <summary>To be added.</summary>
		VNodeRename = 0x00000020,
		/// <summary>To be added.</summary>
		VNodeRevoke = 0x00000040,
		/// <summary>To be added.</summary>
		VNodeNone = 0x00000080,

		/// <summary>To be added.</summary>
		ProcExit = 0x80000000,
		/// <summary>To be added.</summary>
		ProcFork = 0x40000000,
		/// <summary>To be added.</summary>
		ProcExec = 0x20000000,
		/// <summary>To be added.</summary>
		ProcReap = 0x10000000,
		/// <summary>To be added.</summary>
		ProcSignal = 0x08000000,
		/// <summary>To be added.</summary>
		ProcExitStatus = 0x04000000,
		/// <summary>To be added.</summary>
		ProcResourceEnd = 0x02000000,

		// iOS only
		/// <summary>To be added.</summary>
		ProcAppActive = 0x00800000,
#if !XAMCORE_5_0
		[Obsolete ("Use 'ProcAppActive' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		ProcAppactive = ProcAppActive,
#endif
		/// <summary>To be added.</summary>
		ProcAppBackground = 0x00400000,
		/// <summary>To be added.</summary>
		ProcAppNonUI = 0x00200000,
		/// <summary>To be added.</summary>
		ProcAppInactive = 0x00100000,
		/// <summary>To be added.</summary>
		ProcAppAllStates = 0x00f00000,

		// Masks
		/// <summary>To be added.</summary>
		ProcPDataMask = 0x000fffff,
		/// <summary>To be added.</summary>
		ProcControlMask = 0xfff00000,

		/// <summary>To be added.</summary>
		VMPressure = 0x80000000,
		/// <summary>To be added.</summary>
		VMPressureTerminate = 0x40000000,
		/// <summary>To be added.</summary>
		VMPressureSuddenTerminate = 0x20000000,
		/// <summary>To be added.</summary>
		VMError = 0x10000000,

		/// <summary>To be added.</summary>
		TimerSeconds = 0x00000001,
		/// <summary>To be added.</summary>
		TimerMicroSeconds = 0x00000002,
		/// <summary>To be added.</summary>
		TimerNanoSeconds = 0x00000004,
		/// <summary>To be added.</summary>
		TimerAbsolute = 0x00000008,
	}

	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	public class KernelQueue : IDisposable, INativeObject {
		int handle;

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public NativeHandle Handle { get { return (NativeHandle) (IntPtr) handle; } }

		[DllImport (Constants.SystemLibrary)]
		extern static int /* int */ kqueue ();

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public KernelQueue ()
		{
			handle = kqueue ();
		}

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public void Dispose ()
		{
			Dispose (true);
			GC.SuppressFinalize (this);
		}

		~KernelQueue ()
		{
			Dispose (false);
		}

		/// <param name="disposing">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		protected virtual void Dispose (bool disposing)
		{
			if (handle != -1) {
				DispatchSource.VnodeMonitor.close (handle);
				handle = -1;
			}
		}

		[DllImport (Constants.SystemLibrary)]
		unsafe extern static int /* int */ kevent (int kq, KernelEvent* changeList, int /* int */ nChanges, KernelEvent* eventList, int /* int */ nEvents, TimeSpec* timeout);

		/// <param name="changeList">To be added.</param>
		///         <param name="eventList">To be added.</param>
		///         <param name="timeout">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public int KEvent (KernelEvent [] changeList, KernelEvent [] eventList, TimeSpan? timeout = null)
		{
			if (changeList is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (changeList));

			if (eventList is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (eventList));

			if (changeList.Length < 1)
				throw new ArgumentOutOfRangeException ("eventList must contain at least one element", nameof (eventList));

			if (eventList.Length < 1)
				throw new ArgumentOutOfRangeException ("changeList must contain at least one element", nameof (changeList));

			return KEvent (changeList, changeList.Length, eventList, eventList.Length, ToTimespec (timeout));
		}

		/// <param name="changeList">To be added.</param>
		///         <param name="nChanges">To be added.</param>
		///         <param name="eventList">To be added.</param>
		///         <param name="nEvents">To be added.</param>
		///         <param name="timeout">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public unsafe int KEvent (KernelEvent [] changeList, int nChanges, KernelEvent [] eventList, int nEvents, TimeSpec? timeout = null)
		{
			if (changeList is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (changeList));

			if (eventList is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (eventList));

			if (changeList.Length < 1)
				throw new ArgumentOutOfRangeException ("eventList must contain at least one element", nameof (eventList));

			if (eventList.Length < 1)
				throw new ArgumentOutOfRangeException ("changeList must contain at least one element", nameof (changeList));

			if (changeList.Length < nChanges)
				throw new ArgumentOutOfRangeException ("nChanges is larger than the number of elements in changeList", nameof (nChanges));

			if (eventList.Length < nEvents)
				throw new ArgumentOutOfRangeException ("nEvents is larger than the number of elements in eventList", nameof (nEvents));

			unsafe {
				fixed (KernelEvent* cp = changeList)
				fixed (KernelEvent* ep = eventList) {
					if (timeout is null) {
						return kevent (handle, cp, nChanges, ep, nEvents, null);
					} else {
						TimeSpec ts = timeout.Value;
						return kevent (handle, cp, nChanges, ep, nEvents, &ts);
					}
				}
			}
		}

		static TimeSpec? ToTimespec (TimeSpan? ts)
		{
			if (ts is null)
				return null;

			var rv = new TimeSpec ();
			rv.Seconds = (nint) ts.Value.TotalSeconds;
			rv.NanoSeconds = (nint) (ts.Value.Milliseconds * 1000000L);
			return rv;
		}

		/// <param name="changeList">To be added.</param>
		///         <param name="eventList">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public int KEvent (KernelEvent [] changeList, KernelEvent [] eventList)
		{
			unsafe {
				fixed (KernelEvent* cp = changeList)
				fixed (KernelEvent* ep = eventList)
					return kevent (handle, cp, changeList?.Length ?? 0, ep, eventList?.Length ?? 0, null);
			}
		}
	}
}

#endif
