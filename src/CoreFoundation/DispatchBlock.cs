//
// DispatchBlock.cs: Support for creating dispatch blocks.
//
// Authors:
//   Miguel de Icaza (miguel@gnome.org)
//
// Copyright 2019 Microsoft Corp.
//
//

#nullable enable

using System.Threading;

namespace CoreFoundation {
#if !COREBUILD
	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("ios")]
	[SupportedOSPlatform ("macos")]
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("tvos")]
	public sealed class DispatchBlock : NativeObject, ICreatableNativeObject<DispatchBlock> {
		static DispatchBlock ICreatableNativeObject<DispatchBlock>.Create (NativeHandle handle, bool owns) => new DispatchBlock (handle, owns);

		internal DispatchBlock (NativeHandle handle, bool owns)
			: base (handle, owns)
		{
		}

		/// <param name="action">To be added.</param>
		///         <param name="flags">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public DispatchBlock (Action action, DispatchBlockFlags flags = DispatchBlockFlags.None)
			: base (create (action, flags), true)
		{
		}

		/// <param name="action">To be added.</param>
		///         <param name="flags">To be added.</param>
		///         <param name="qosClass">To be added.</param>
		///         <param name="relative_priority">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public DispatchBlock (Action action, DispatchBlockFlags flags, DispatchQualityOfService qosClass, int relative_priority)
			: base (create (flags, qosClass, relative_priority, action), true)
		{
		}

		/// <param name="dispatchBlock">To be added.</param>
		///         <param name="flags">To be added.</param>
		///         <param name="qosClass">To be added.</param>
		///         <param name="relative_priority">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public DispatchBlock (DispatchBlock dispatchBlock, DispatchBlockFlags flags, DispatchQualityOfService qosClass, int relative_priority)
			: base (dispatch_block_create_with_qos_class ((nuint) (ulong) flags, qosClass, relative_priority, dispatchBlock.GetNonNullHandle (nameof (dispatchBlock))), true)
		{
			GC.KeepAlive (dispatchBlock);
		}

		/// <param name="action">To be added.</param>
		///         <param name="flags">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static DispatchBlock Create (Action action, DispatchBlockFlags flags = DispatchBlockFlags.None)
		{
			if (action is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (action));
			return new DispatchBlock (action, flags);
		}

		/// <param name="action">To be added.</param>
		///         <param name="flags">To be added.</param>
		///         <param name="qosClass">To be added.</param>
		///         <param name="relative_priority">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static DispatchBlock Create (Action action, DispatchBlockFlags flags, DispatchQualityOfService qosClass, int relative_priority)
		{
			if (action is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (action));
			return new DispatchBlock (action, flags, qosClass, relative_priority);
		}

		/// <param name="block">To be added.</param>
		///         <param name="flags">To be added.</param>
		///         <param name="qosClass">To be added.</param>
		///         <param name="relative_priority">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static DispatchBlock Create (DispatchBlock block, DispatchBlockFlags flags, DispatchQualityOfService qosClass, int relative_priority)
		{
			if (block is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (block));
			return block.Create (flags, qosClass, relative_priority);
		}

		/// <param name="flags">To be added.</param>
		///         <param name="qosClass">To be added.</param>
		///         <param name="relative_priority">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public DispatchBlock Create (DispatchBlockFlags flags, DispatchQualityOfService qosClass, int relative_priority)
		{
			return new DispatchBlock (dispatch_block_create_with_qos_class ((nuint) (ulong) flags, qosClass, relative_priority, GetCheckedHandle ()), true);
		}

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		protected internal override void Retain ()
		{
			// Retaining a block (using _Block_copy) can move it, if it's originally
			// a stack-allocated block (it will become a heap-allocated block), and
			// in that case we end up with a different handle (so we're not)
			InitializeHandle (BlockLiteral._Block_copy (GetCheckedHandle ()));
		}

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		protected internal override void Release ()
		{
			BlockLiteral._Block_release (GetCheckedHandle ());
		}

		[DllImport (Constants.libcLibrary)]
		unsafe extern static IntPtr dispatch_block_create (/*DispatchBlockFlags*/ nuint flags, BlockLiteral* block);

		// Returns a retained heap-allocated block
		[BindingImpl (BindingImplOptions.Optimizable)]
		static IntPtr create (Action action, DispatchBlockFlags flags)
		{
			if (action is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (action));

			unsafe {
				using var block = BlockStaticDispatchClass.CreateBlock (action);
				return dispatch_block_create ((nuint) (ulong) flags, &block);
			}
		}

		[DllImport (Constants.libcLibrary)]
		unsafe extern static IntPtr dispatch_block_create_with_qos_class (/*DispatchBlockFlags*/ nuint flags, DispatchQualityOfService qosClass, int relative_priority, BlockLiteral* dispatchBlock);

		[DllImport (Constants.libcLibrary)]
		extern static IntPtr dispatch_block_create_with_qos_class (/*DispatchBlockFlags*/ nuint flags, DispatchQualityOfService qosClass, int relative_priority, IntPtr dispatchBlock);

		// Returns a retained heap-allocated block
		[BindingImpl (BindingImplOptions.Optimizable)]
		static IntPtr create (DispatchBlockFlags flags, DispatchQualityOfService qosClass, int relative_priority, Action action)
		{
			if (action is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (action));

			unsafe {
				using var block = BlockStaticDispatchClass.CreateBlock (action);
				return dispatch_block_create_with_qos_class ((nuint) (ulong) flags, qosClass, relative_priority, &block);
			}
		}

		[DllImport (Constants.libcLibrary)]
		extern static void dispatch_block_cancel (IntPtr block);

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public void Cancel ()
		{
			dispatch_block_cancel (GetCheckedHandle ());
		}

		[DllImport (Constants.libcLibrary)]
		extern static void dispatch_block_notify (IntPtr block, IntPtr queue, IntPtr notification);

		/// <param name="queue">To be added.</param>
		///         <param name="notification">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public void Notify (DispatchQueue queue, Action notification)
		{
			if (notification is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (notification));
			using (var block = new DispatchBlock (notification))
				Notify (queue, block);
		}

		/// <param name="queue">To be added.</param>
		///         <param name="notification">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public void Notify (DispatchQueue queue, DispatchBlock notification)
		{
			if (queue is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (queue));
			if (notification is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (notification));
			dispatch_block_notify (GetCheckedHandle (), queue.GetCheckedHandle (), notification.GetCheckedHandle ());
			GC.KeepAlive (queue);
			GC.KeepAlive (notification);
		}

		[DllImport (Constants.libcLibrary)]
		extern static nint dispatch_block_testcancel (IntPtr block);

		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public nint TestCancel ()
		{
			return dispatch_block_testcancel (GetCheckedHandle ());
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public bool Cancelled {
			get { return TestCancel () != 0; }
		}

		[DllImport (Constants.libcLibrary)]
		extern static nint dispatch_block_wait (IntPtr block, DispatchTime time);

		/// <param name="time">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public nint Wait (DispatchTime time)
		{
			return dispatch_block_wait (GetCheckedHandle (), time);
		}

		/// <param name="timeout">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public nint Wait (TimeSpan timeout)
		{
			return Wait (new DispatchTime (DispatchTime.Now, timeout));
		}

		[UnmanagedFunctionPointer (CallingConvention.Cdecl)]
		delegate void DispatchBlockCallback (IntPtr block);

		public static explicit operator Action? (DispatchBlock block)
		{
			if (block is null)
				return null;

			unsafe {
				var handle = (BlockLiteral*) (IntPtr) block.GetCheckedHandle ();
				var del = handle->GetDelegateForBlock<DispatchBlockCallback> ();
				var result = new Action (() => del ((IntPtr) block.GetCheckedHandle ()));
				GC.KeepAlive (block);
				return result;
			}
		}

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public void Invoke ()
		{
			((Action) this!) ();
		}
	}

	/// <summary>Flags that control how a <see cref="DispatchBlock" /> is created and executed.</summary>
	[Flags]
	[Native]
	public enum DispatchBlockFlags : ulong {
		/// <summary>No flags.</summary>
		None,
		/// <summary>The block acts as a barrier when submitted to a concurrent queue created by the app. It has no effect when the block is invoked directly.</summary>
		Barrier = 1,
		/// <summary>The block runs without the execution context attributes (such as the activity and the properties of the current IPC request) of the code that submits it. For the QoS class, this behaves like <see cref="NoQosClass" />.</summary>
		Detached = 2,
		/// <summary>The block is assigned the execution context attributes, including the QoS class, that are current when the block is created, instead of when it's submitted. A QoS class specified when creating the block takes precedence.</summary>
		AssignCurrent = 4,
		/// <summary>The block isn't assigned a QoS class. When invoked directly, it runs with the QoS class of the calling thread. Ignored when a QoS class is specified when creating the block.</summary>
		NoQosClass = 8,
		/// <summary>The block prefers the QoS class of the queue it's submitted to over its own QoS class. This is the default when the block is submitted to a queue asynchronously.</summary>
		InheritQosClass = 16,
		/// <summary>The block prefers its own QoS class over the QoS class of the queue it's submitted to, as long as that doesn't lower the QoS class. This is the default when the block is run synchronously or invoked directly.</summary>
		EnforceQosClass = 32,
	}
#endif // !COREBUILD
}
