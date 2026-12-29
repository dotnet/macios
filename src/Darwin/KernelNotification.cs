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
#if !XAMCORE_5_0
		/// <summary>A legacy binding value for virtual memory events. Its numeric value does not match the current SDK's <c>EVFILT_VM</c> constant.</summary>
		[Obsolete ("Use 'VirtualMemory' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		VM = -11,
#endif
		/// <summary>The virtual memory event filter (<c>EVFILT_VM</c>).</summary>
		VirtualMemory = -12,
	}

	/// <summary>Filter-specific flags for kernel queue events. Some values have different meanings depending on the event filter.</summary>
	[Flags]
	public enum FilterFlags : uint {
		/// <summary>Use <c>poll</c> readiness rules for the read filter. Set this in the event's general flags, not its filter flags.</summary>
		ReadPoll = EventFlags.Flag0,
		/// <summary>Request read notifications for out-of-band data, or indicate that such data is present on return. This bit belongs in the event's general flags.</summary>
		ReadOutOfBand = EventFlags.Flag1,
		/// <summary>Use the event data field to specify how many bytes must be available before the read filter reports readiness.</summary>
		ReadLowWaterMark = 0x00000001,

		/// <summary>Use the event data field to specify the minimum available space for a write notification.</summary>
		WriteLowWaterMark = ReadLowWaterMark,

		/// <summary>Trigger the registered user event so that the queue reports it.</summary>
		NoteTrigger = 0x01000000,
		/// <summary>Leave the stored user-event flag bits unchanged.</summary>
		NoteFFNop = 0x00000000,
		/// <summary>Keep only the stored user-event flag bits that are also set in the supplied value.</summary>
		NoteFFAnd = 0x40000000,
		/// <summary>Set the supplied user-event flag bits without clearing existing ones.</summary>
		NoteFFOr = 0x80000000,
		/// <summary>Replace the stored user-event flag bits with the supplied bits.</summary>
		NoteFFCopy = 0xc0000000,
		/// <summary>A mask for the bits that select how to update the stored user-event flags.</summary>
		NoteFFCtrlMask = 0xc0000000,
		/// <summary>A mask for the user-event flag bits stored by the filter.</summary>
		NoteFFlagsMask = 0x00ffffff,

		/// <summary>The file or directory was removed.</summary>
		VNodeDelete = 0x00000001,
		/// <summary>The contents of the file or directory changed.</summary>
		VNodeWrite = 0x00000002,
		/// <summary>The file or directory increased in size.</summary>
		VNodeExtend = 0x00000004,
		/// <summary>The file or directory attributes changed.</summary>
		VNodeAttrib = 0x00000008,
		/// <summary>The file or directory link count changed.</summary>
		VNodeLink = 0x00000010,
		/// <summary>The file or directory was renamed.</summary>
		VNodeRename = 0x00000020,
		/// <summary>Access through the file descriptor was revoked.</summary>
		VNodeRevoke = 0x00000040,
		/// <summary>Request no specific vnode event when testing read-filter activation.</summary>
		VNodeNone = 0x00000080,

		/// <summary>The monitored process exited.</summary>
		ProcExit = 0x80000000,
		/// <summary>The monitored process created a child process by forking.</summary>
		ProcFork = 0x40000000,
		/// <summary>The monitored process replaced its program image with an <c>exec</c> call.</summary>
		ProcExec = 0x20000000,
		/// <summary>Legacy notification that the exited process was reaped.</summary>
		ProcReap = 0x10000000,
		/// <summary>A signal was delivered to the monitored process.</summary>
		ProcSignal = 0x08000000,
		/// <summary>Include the exit status when the caller is permitted to obtain it.</summary>
		ProcExitStatus = 0x04000000,
		/// <summary>Requests details about why a process exited (<c>NOTE_EXIT_DETAIL</c>).</summary>
		ProcExitDetail = 0x02000000,
#if !XAMCORE_5_0
		/// <summary>A legacy resource-limit flag whose value now corresponds to <c>NOTE_EXIT_DETAIL</c>, which requests the reason a process exited.</summary>
		[Obsolete ("Use 'ProcExitDetail' instead. This flag does not report resource limit events.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		ProcResourceEnd = ProcExitDetail,
#endif

		// iOS only
		/// <summary>Legacy iOS notification that the monitored app became active.</summary>
		ProcAppActive = 0x00800000,
#if !XAMCORE_5_0
		/// <summary>An alias for <see cref="ProcAppActive" />.</summary>
		[Obsolete ("Use 'ProcAppActive' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		ProcAppactive = ProcAppActive,
#endif
		/// <summary>Legacy iOS notification that the monitored app entered the background.</summary>
		ProcAppBackground = 0x00400000,
		/// <summary>Legacy iOS notification that the monitored app became active without a user interface.</summary>
		ProcAppNonUI = 0x00200000,
		/// <summary>Legacy iOS notification that the monitored app became inactive.</summary>
		ProcAppInactive = 0x00100000,
		/// <summary>A mask for all legacy iOS app-state notifications.</summary>
		ProcAppAllStates = 0x00f00000,

		// Masks
		/// <summary>A mask for signal or exit-status data in a process notification.</summary>
		ProcPDataMask = 0x000fffff,
		/// <summary>A mask for the control bits in a process notification.</summary>
		ProcControlMask = 0xfff00000,

		/// <summary>Ask the virtual memory filter for a notification when the system is under memory pressure.</summary>
		VMPressure = 0x80000000,
		/// <summary>Indicates that the process will exit under memory pressure, possibly after cleaning up.</summary>
		VMPressureTerminate = 0x40000000,
		/// <summary>Indicates that the process will exit immediately under memory pressure.</summary>
		VMPressureSuddenTerminate = 0x20000000,
		/// <summary>The virtual memory filter reported an error.</summary>
		VMError = 0x10000000,

		/// <summary>Interpret the timer's data value in seconds instead of milliseconds.</summary>
		TimerSeconds = 0x00000001,
		/// <summary>Interpret the timer's data value in microseconds instead of milliseconds.</summary>
		TimerMicroSeconds = 0x00000002,
		/// <summary>Interpret the timer's data value in nanoseconds instead of milliseconds.</summary>
		TimerNanoSeconds = 0x00000004,
		/// <summary>Treat the timer's data value as an absolute deadline rather than an interval, and fire once.</summary>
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
				throw new ArgumentOutOfRangeException (nameof (changeList), "changeList must contain at least one element");

			if (eventList.Length < 1)
				throw new ArgumentOutOfRangeException (nameof (eventList), "eventList must contain at least one element");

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
				throw new ArgumentOutOfRangeException (nameof (changeList), "changeList must contain at least one element");

			if (eventList.Length < 1)
				throw new ArgumentOutOfRangeException (nameof (eventList), "eventList must contain at least one element");

			if (changeList.Length < nChanges)
				throw new ArgumentOutOfRangeException (nameof (nChanges), "nChanges is larger than the number of elements in changeList");

			if (eventList.Length < nEvents)
				throw new ArgumentOutOfRangeException (nameof (nEvents), "nEvents is larger than the number of elements in eventList");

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
