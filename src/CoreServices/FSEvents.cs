//
// FSEvents.cs: binding for CoreService's FSEvents API
//
// Authors:
//   Aaron Bockover (abock@xamarin.com)
//
// Copyright 2013 Xamarin Inc

#nullable enable

#if MONOMAC

using System.Collections.Generic;

using CoreFoundation;

namespace CoreServices {
	// FSEvents.h: typedef UInt32                          FSEventStreamCreateFlags;
	/// <summary>Specifies options for creating an <see cref="FSEventStream" />.</summary>
	[Flags]
	public enum FSEventStreamCreateFlags : uint {
		/// <summary>No options.</summary>
		None = 0x00000000,
		/*UseCFTypes = 0x00000001,*/
		/// <summary>If no events happened during the latency period, deliver the next event immediately instead of waiting for the latency period to expire.</summary>
		NoDefer = 0x00000002,
		/// <summary>Also watch the directories along the path to each watched path, and send a <see cref="FSEventStreamEventFlags.RootChanged" /> event if any of them change.</summary>
		WatchRoot = 0x00000004,
		/// <summary>Don't send events triggered by the current process. This doesn't apply to historical events or to <see cref="FSEventStreamEventFlags.RootChanged" /> events.</summary>
		IgnoreSelf = 0x00000008,
		/// <summary>Send events for individual files, instead of only for directories.</summary>
		FileEvents = 0x00000010,
		/// <summary>Mark events triggered by the current process with the <see cref="FSEventStreamEventFlags.OwnEvent" /> flag. This doesn't apply to historical events.</summary>
		[SupportedOSPlatform ("macos")]
		MarkSelf = 0x00000020,
		/// <summary>Include extended data, such as the file ID, with each event.</summary>
		[SupportedOSPlatform ("macos")]
		UseExtendedData = 0x00000040,
		/// <summary>When sending historical events, send every event in the first chunk of history that contains the starting event ID, so that no events are skipped.</summary>
		[SupportedOSPlatform ("macos")]
		FullHistory = 0x00000080,
		/// <summary>Ask the system to include the document ID with each event. This requires <see cref="UseExtendedData" />. The document ID isn't currently available in <see cref="FSEvent" />.</summary>
		WithDocId = 0x00000100,
		/// <summary>Return the file system events archive information for the device. This only applies to streams created for a specific device.</summary>
		[SupportedOSPlatform ("macos26.0")]
		DeviceState = 0x00000200,
	}

	// FSEvents.h: typedef UInt32                          FSEventStreamEventFlags;
	/// <summary>Specifies the kind of change that an <see cref="FSEvent" /> describes. These flags are only hints about what happened at the event path.</summary>
	[Flags]
	public enum FSEventStreamEventFlags : uint {
		/// <summary>Something changed in the directory at the event path.</summary>
		None = 0x00000000,
		/// <summary>The directory at the event path and all its subdirectories must be rescanned, because events were combined.</summary>
		MustScanSubDirs = 0x00000001,
		/// <summary>Events were dropped in the client process, so the monitored directories must be rescanned.</summary>
		UserDropped = 0x00000002,
		/// <summary>Events were dropped in the kernel, so the monitored directories must be rescanned.</summary>
		KernelDropped = 0x00000004,
		/// <summary>The 64-bit event ID counter wrapped around, so previously returned event IDs are no longer valid starting points.</summary>
		EventIdsWrapped = 0x00000008,
		/// <summary>Marks the end of the historical events. The event path should be ignored.</summary>
		HistoryDone = 0x00000010,
		/// <summary>One of the directories along the path to a watched path changed. This flag is only set if the stream was created with <see cref="FSEventStreamCreateFlags.WatchRoot" />.</summary>
		RootChanged = 0x00000020,
		/// <summary>A volume was mounted underneath one of the watched paths.</summary>
		Mount = 0x00000040,
		/// <summary>A volume was unmounted from underneath one of the watched paths.</summary>
		Unmount = 0x00000080,
		/// <summary>A file system object was created at the event path. This flag is only set if the stream was created with <see cref="FSEventStreamCreateFlags.FileEvents" />.</summary>
		ItemCreated = 0x00000100,
		/// <summary>A file system object was removed at the event path. This flag is only set if the stream was created with <see cref="FSEventStreamCreateFlags.FileEvents" />.</summary>
		ItemRemoved = 0x00000200,
		/// <summary>The metadata of the file system object at the event path was modified. This flag is only set if the stream was created with <see cref="FSEventStreamCreateFlags.FileEvents" />.</summary>
		ItemInodeMetaMod = 0x00000400,
		/// <summary>A file system object was renamed at the event path. This flag is only set if the stream was created with <see cref="FSEventStreamCreateFlags.FileEvents" />.</summary>
		ItemRenamed = 0x00000800,
		/// <summary>The data of the file system object at the event path was modified. This flag is only set if the stream was created with <see cref="FSEventStreamCreateFlags.FileEvents" />.</summary>
		ItemModified = 0x00001000,
		/// <summary>The Finder information of the file system object at the event path was modified. This flag is only set if the stream was created with <see cref="FSEventStreamCreateFlags.FileEvents" />.</summary>
		ItemFinderInfoMod = 0x00002000,
		/// <summary>The owner of the file system object at the event path changed. This flag is only set if the stream was created with <see cref="FSEventStreamCreateFlags.FileEvents" />.</summary>
		ItemChangeOwner = 0x00004000,
		/// <summary>The extended attributes of the file system object at the event path were modified. This flag is only set if the stream was created with <see cref="FSEventStreamCreateFlags.FileEvents" />.</summary>
		ItemXattrMod = 0x00008000,
		/// <summary>The file system object at the event path is a regular file. This flag is only set if the stream was created with <see cref="FSEventStreamCreateFlags.FileEvents" />.</summary>
		ItemIsFile = 0x00010000,
		/// <summary>The file system object at the event path is a directory. This flag is only set if the stream was created with <see cref="FSEventStreamCreateFlags.FileEvents" />.</summary>
		ItemIsDir = 0x00020000,
		/// <summary>The file system object at the event path is a symbolic link. This flag is only set if the stream was created with <see cref="FSEventStreamCreateFlags.FileEvents" />.</summary>
		ItemIsSymlink = 0x00040000,
		/// <summary>The event was triggered by the current process. This flag is only set if the stream was created with <see cref="FSEventStreamCreateFlags.MarkSelf" />.</summary>
		OwnEvent = 0x00080000,
		/// <summary>The file system object at the event path is a hard link. This flag is only set if the stream was created with <see cref="FSEventStreamCreateFlags.FileEvents" />.</summary>
		ItemIsHardlink = 0x00100000,
		/// <summary>The file system object at the event path was the last hard link. This flag is only set if the stream was created with <see cref="FSEventStreamCreateFlags.FileEvents" />.</summary>
		ItemIsLastHardlink = 0x00200000,
		/// <summary>The file system object at the event path is a clone or was cloned. This flag is only set if the stream was created with <see cref="FSEventStreamCreateFlags.FileEvents" />.</summary>
		[SupportedOSPlatform ("macos")]
		ItemCloned = 0x00400000,
	}

	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("macos")]
	public struct FSEvent {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public ulong Id { get; internal set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public string? Path { get; internal set; }
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public FSEventStreamEventFlags Flags { get; internal set; }
		public ulong FileId { get; internal set; }

		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public override string ToString ()
		{
			return String.Format ("[FSEvent: Id={0}, Path={1}, Flags={2}, FileId={3}]", Id, Path, Flags, FileId);
		}

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public const ulong SinceNowId = UInt64.MaxValue;

		[DllImport (Constants.CoreServicesLibrary)]
		static extern IntPtr FSEventsCopyUUIDForDevice (ulong device);

		/// <param name="device">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static Guid GetUuidForDevice (ulong device)
		{
			if (device <= 0) {
				return Guid.Empty;
			}

			var uuidRef = FSEventsCopyUUIDForDevice (device);
			if (uuidRef == IntPtr.Zero) {
				return Guid.Empty;
			}

			return Marshal.PtrToStructure<Guid> (uuidRef)!;
		}

		[DllImport (Constants.CoreServicesLibrary)]
		static extern ulong FSEventsGetCurrentEventId ();

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public static ulong CurrentEventId {
			get { return FSEventsGetCurrentEventId (); }
		}

		[DllImport (Constants.CoreServicesLibrary)]
		static extern ulong FSEventsGetLastEventIdForDeviceBeforeTime (
			ulong device, double timeInSecondsSinceEpoch);

		/// <param name="device">To be added.</param>
		///         <param name="timeInSecondsSinceEpoch">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static ulong GetLastEventIdForDeviceBeforeTime (ulong device, double timeInSecondsSinceEpoch)
		{
			return FSEventsGetLastEventIdForDeviceBeforeTime (device, timeInSecondsSinceEpoch);
		}

		[DllImport (Constants.CoreServicesLibrary)]
		static extern byte FSEventsPurgeEventsForDeviceUpToEventId (ulong device, ulong eventId);

		/// <param name="device">To be added.</param>
		///         <param name="eventId">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static bool PurgeEventsForDeviceUpToEventId (ulong device, ulong eventId)
		{
			return FSEventsPurgeEventsForDeviceUpToEventId (device, eventId) != 0;
		}
	}

	struct FSEventStreamContext {
		nint version; /* CFIndex: only valid value is zero */
		internal IntPtr Info; /* void * __nullable */
		IntPtr Retain; /* CFAllocatorRetainCallBack __nullable */
		internal unsafe delegate* unmanaged<IntPtr, void> Release; /* CFAllocatorReleaseCallBack __nullable */
		IntPtr CopyDescription; /* CFAllocatorCopyDescriptionCallBack __nullable */
	}

	/// <param name="sender">To be added.</param>
	///     <param name="args">To be added.</param>
	///     <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	public delegate void FSEventStreamEventsHandler (object sender, FSEventStreamEventsArgs args);

	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("macos")]
	public sealed class FSEventStreamEventsArgs : EventArgs {
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public FSEvent [] Events { get; private set; }

		internal FSEventStreamEventsArgs (FSEvent [] events)
		{
			Events = events;
		}
	}

	/// <summary>
	/// Creation options for <see cref="FSEventStream"/>.
	/// </summary>
	[SupportedOSPlatform ("macos")]
	public sealed class FSEventStreamCreateOptions {
		/// <summary>
		/// The allocator to use to allocate memory for the stream. If <c>null</c>, the default
		/// allocator will be used.
		/// </summary>
		public CFAllocator? Allocator { get; set; }

		/// <summary>
		/// A <c>dev_t</c> corresponding to the device which you want to receive notifications from.
		/// The <c>dev_t</c> is the same as the <c>st_dev</c> field from a <c>stat</c> structure of a
		/// file on that device or the <c>f_fsid[0]</c> field of a <c>statfs</c> structure.
		/// </summary>
		public ulong? DeviceToWatch { get; set; }

		/// <summary>
		/// A list of directory paths, signifying the root of a filesystem hierarchy to be watched
		/// for modifications. If <see cref="DeviceToWatch"/> is set, the list of paths should be
		/// relative to the root of the device. For example, if a volume "MyData" is mounted at
		/// "/Volumes/MyData" and you want to watch "/Volumes/MyData/Pictures/July", specify a path
		/// string of "Pictures/July". To watch the root of a volume pass a path of "" (the empty string).
		/// </summary>
		public IReadOnlyList<string>? PathsToWatch { get; set; }

		// NB. to be set only by the FSEventStream .ctors
		internal NSArray? NSPathsToWatch { get; set; }

		/// <summary>
		/// The service will supply events that have happened after the given event ID. To ask for
		/// events "since now," set to <c>null</c> or <see cref="FSEvent.SinceNowId"/>. Often, clients
		/// will supply the highest-numbered event ID they have received in a callback, which they can
		/// obtain via <see cref="FSEventStream.LatestEventId"/>. Do not set to zero, unless you want to
		/// receive events for every directory modified since "the beginning of time" -- an unlikely scenario.
		/// </summary>
		public ulong? SinceWhenId { get; set; }

		/// <summary>
		/// The amount of time the service should wait after hearing about an event from the kernel
		/// before passing it along to the client via its callback. Specifying a larger value may result
		/// in more effective temporal coalescing, resulting in fewer callbacks.
		/// </summary>
		public TimeSpan Latency { get; set; }

		/// <summary>
		/// Flags that modify the behavior of the stream being created.
		/// See <see cref="FSEventStreamCreateFlags"/>.
		/// </summary>
		public FSEventStreamCreateFlags Flags { get; set; }

		public FSEventStreamCreateOptions ()
		{
		}

		public FSEventStreamCreateOptions (FSEventStreamCreateFlags flags, TimeSpan latency,
			params string [] pathsToWatch)
		{
			Flags = flags;
			Latency = latency;
			PathsToWatch = pathsToWatch;
		}

		public FSEventStreamCreateOptions (FSEventStreamCreateFlags flags, TimeSpan latency,
			ulong deviceToWatch, params string [] pathsToWatchRelativeToDevice)
		{
			Flags = flags;
			Latency = latency;
			DeviceToWatch = deviceToWatch;
			PathsToWatch = pathsToWatchRelativeToDevice;
		}

		public FSEventStream CreateStream () => new (this);
	}

	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("macos")]
	public class FSEventStream : NativeObject {
		[DllImport (Constants.CoreServicesLibrary)]
		static extern void FSEventStreamRetain (IntPtr handle);

		[DllImport (Constants.CoreServicesLibrary)]
		static extern void FSEventStreamRelease (IntPtr handle);

		protected internal override void Retain ()
		{
			FSEventStreamRetain (GetCheckedHandle ());
		}

		protected internal override void Release ()
		{
			FSEventStreamRelease (GetCheckedHandle ());
		}

		delegate void FSEventStreamCallback (IntPtr handle, IntPtr userData, nint numEvents,
 			IntPtr eventPaths, IntPtr eventFlags, IntPtr eventIds);

		[DllImport (Constants.CoreServicesLibrary)]
		unsafe static extern IntPtr FSEventStreamCreate (IntPtr allocator,
			delegate* unmanaged<IntPtr, IntPtr, nint, IntPtr, IntPtr, IntPtr, void> callback,
			FSEventStreamContext* context, IntPtr pathsToWatch,
			ulong sinceWhen, double latency, FSEventStreamCreateFlags flags);

		[DllImport (Constants.CoreServicesLibrary)]
		unsafe static extern IntPtr FSEventStreamCreateRelativeToDevice (IntPtr allocator,
			delegate* unmanaged<IntPtr, IntPtr, nint, IntPtr, IntPtr, IntPtr, void> callback,
			FSEventStreamContext* context, ulong deviceToWatch, IntPtr pathsToWatchRelativeToDevice,
			ulong sinceWhen, double latency, FSEventStreamCreateFlags flags);

		public FSEventStream (FSEventStreamCreateOptions options)
		{
			if (options is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (options));

			NSArray pathsToWatch;

			if (options.NSPathsToWatch is not null) {
				pathsToWatch = options.NSPathsToWatch;
			} else if (options.PathsToWatch is null || options.PathsToWatch.Count == 0) {
				throw new ArgumentException (
					$"must specify at least one path to watch on " +
					$"{nameof (FSEventStreamCreateOptions)}.{nameof (FSEventStreamCreateOptions.PathsToWatch)}",
					nameof (options));
			} else {
				pathsToWatch = NSArray.FromStrings (options.PathsToWatch);
			}

			var gch = GCHandle.Alloc (this);

			var context = default (FSEventStreamContext);
			context.Info = GCHandle.ToIntPtr (gch);
			unsafe {
				context.Release = &FreeGCHandle;
			}

			var allocatorObject = options.Allocator;
			var allocator = allocatorObject.GetHandle ();
			var sinceWhenId = options.SinceWhenId ?? FSEvent.SinceNowId;
			var latency = options.Latency.TotalSeconds;
			var flags = options.Flags |= (FSEventStreamCreateFlags) 0x1 /* UseCFTypes */;

			IntPtr handle;
			unsafe {
				if (options.DeviceToWatch.HasValue) {
					handle = FSEventStreamCreateRelativeToDevice (
						allocator,
						&EventsCallback,
						&context,
						options.DeviceToWatch.Value,
						pathsToWatch.Handle, sinceWhenId, latency, flags);
					GC.KeepAlive (allocatorObject);
					GC.KeepAlive (pathsToWatch);
				} else {
					handle = FSEventStreamCreate (
						allocator,
						&EventsCallback,
						&context,
						pathsToWatch.Handle, sinceWhenId, latency, flags);
					GC.KeepAlive (allocatorObject);
					GC.KeepAlive (pathsToWatch);
				}
			}

			InitializeHandle (handle);
		}

		/// <param name="allocator">To be added.</param>
		///         <param name="pathsToWatch">To be added.</param>
		///         <param name="sinceWhenId">To be added.</param>
		///         <param name="latency">To be added.</param>
		///         <param name="flags">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public FSEventStream (CFAllocator? allocator, NSArray pathsToWatch,
			ulong sinceWhenId, TimeSpan latency, FSEventStreamCreateFlags flags)
			: this (new () {
				Allocator = allocator,
				NSPathsToWatch = pathsToWatch ?? throw new ArgumentNullException (nameof (pathsToWatch)),
				SinceWhenId = sinceWhenId,
				Latency = latency,
				Flags = flags,
			})
		{
		}

		/// <param name="pathsToWatch">To be added.</param>
		///         <param name="latency">To be added.</param>
		///         <param name="flags">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public FSEventStream (string [] pathsToWatch, TimeSpan latency, FSEventStreamCreateFlags flags)
			: this (new () {
				PathsToWatch = pathsToWatch ?? throw new ArgumentNullException (nameof (pathsToWatch)),
				Latency = latency,
				Flags = flags,
			})
		{
		}

		[UnmanagedCallersOnly]
		static void FreeGCHandle (IntPtr gchandle)
		{
			GCHandle.FromIntPtr (gchandle).Free ();
		}

		static readonly nint CFStringTypeID = CFString.GetTypeID ();
		static readonly nint CFDictionaryTypeID = CFDictionary.GetTypeID ();

		// These constants are defined in FSEvents.h but do not end up exported in any binaries,
		// so we cannot use Dlfcn.GetStringConstant against CoreServices. -abock, 2022-03-04
		static readonly NSString kFSEventStreamEventExtendedDataPathKey = new ("path");
		static readonly NSString kFSEventStreamEventExtendedFileIDKey = new ("fileID");
		static readonly NSString kFSEventStreamEventExtendedDocIDKey = new ("docID");

		[UnmanagedCallersOnly]
		static void EventsCallback (IntPtr handle, IntPtr userData, nint numEvents,
			IntPtr eventPaths, IntPtr eventFlags, IntPtr eventIds)
		{
			if (numEvents == 0) {
				return;
			}

			var events = new FSEvent [numEvents];

			for (int i = 0; i < events.Length; i++) {
				string? path = null;
				long fileId = 0;

				var eventDataHandle = CFArray.CFArrayGetValueAtIndex (eventPaths, i);
				var eventDataType = CFType.GetTypeID (eventDataHandle);

				if (eventDataType == CFStringTypeID) {
					path = CFString.FromHandle (eventDataHandle);
				} else if (eventDataType == CFDictionaryTypeID) {
					path = CFString.FromHandle (CFDictionary.GetValue (
						eventDataHandle,
						kFSEventStreamEventExtendedDataPathKey));

					var fileIdHandle = CFDictionary.GetValue (
						eventDataHandle,
						kFSEventStreamEventExtendedFileIDKey);
					if (fileIdHandle != IntPtr.Zero) {
						unsafe {
							CFDictionary.CFNumberGetValue (fileIdHandle, 4 /*kCFNumberSInt64Type*/, &fileId);
						}
					}
				}

				events [i] = new FSEvent {
					Id = (ulong) Marshal.ReadInt64 (eventIds, i * 8),
					Path = path,
					Flags = (FSEventStreamEventFlags) (uint) Marshal.ReadInt32 (eventFlags, i * 4),
					FileId = (ulong) fileId,
				};
			}

			var instance = GCHandle.FromIntPtr (userData).Target as FSEventStream;
			instance?.OnEvents (events);
		}

		/// <summary>Raised when the file system events stream reports one or more changes to the watched paths.</summary>
		/// <remarks>The event argument provides the batch of <see cref="CoreServices.FSEvent" /> instances that describe the changes. Events are only delivered while the stream is scheduled on a run loop or dispatch queue and has been started.</remarks>
		public event FSEventStreamEventsHandler? Events;

		/// <param name="events">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		protected virtual void OnEvents (FSEvent [] events)
		{
			var handler = Events;
			if (handler is not null) {
				handler (this, new FSEventStreamEventsArgs (events));
			}
		}

		[DllImport (Constants.CoreServicesLibrary)]
		static extern IntPtr FSEventStreamCopyDescription (IntPtr handle);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public string? Description {
			get {
				if (Handle == IntPtr.Zero) {
					return null;
				}

				return CFString.FromHandle (FSEventStreamCopyDescription (Handle), true);
			}
		}

		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public override string? ToString ()
		{
			return Description;
		}

		[DllImport (Constants.CoreServicesLibrary)]
		static extern void FSEventStreamShow (IntPtr handle);

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public void Show ()
		{
			FSEventStreamShow (GetCheckedHandle ());
		}

		[DllImport (Constants.CoreServicesLibrary)]
		static extern byte FSEventStreamStart (IntPtr handle);

		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public bool Start ()
		{
			return FSEventStreamStart (GetCheckedHandle ()) != 0;
		}

		[DllImport (Constants.CoreServicesLibrary)]
		static extern void FSEventStreamStop (IntPtr handle);

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public void Stop ()
		{
			FSEventStreamStop (GetCheckedHandle ());
		}

		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos13.0", "Use 'SetDispatchQueue' instead.")]
		[DllImport (Constants.CoreServicesLibrary)]
		static extern void FSEventStreamScheduleWithRunLoop (IntPtr handle,
			IntPtr runLoop, IntPtr runLoopMode);

		/// <summary>Schedules the event stream on the specified run loop in the specified mode.</summary>
		/// <param name="runLoop">The run loop to schedule the event stream on.</param>
		/// <param name="runLoopMode">The run loop mode.</param>
		/// <remarks>
		///   <para>This method is obsolete. Use <see cref="SetDispatchQueue(CoreFoundation.DispatchQueue)" /> instead.</para>
		/// </remarks>
		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos13.0", "Use 'SetDispatchQueue' instead.")]
		public void ScheduleWithRunLoop (CFRunLoop runLoop, NSString runLoopMode)
		{
			FSEventStreamScheduleWithRunLoop (GetCheckedHandle (), runLoop.Handle, runLoopMode.Handle);
			GC.KeepAlive (runLoop);
			GC.KeepAlive (runLoopMode);
		}

		/// <summary>Schedules the event stream on the specified run loop in the default mode.</summary>
		/// <param name="runLoop">The run loop to schedule the event stream on.</param>
		/// <remarks>
		///   <para>This method is obsolete. Use <see cref="SetDispatchQueue(CoreFoundation.DispatchQueue)" /> instead.</para>
		/// </remarks>
		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos13.0", "Use 'SetDispatchQueue' instead.")]
		public void ScheduleWithRunLoop (CFRunLoop runLoop)
		{
			ScheduleWithRunLoop (runLoop, CFRunLoop.ModeDefault);
		}

		/// <summary>Schedules the event stream on the specified run loop in the specified mode.</summary>
		/// <param name="runLoop">The run loop to schedule the event stream on.</param>
		/// <param name="runLoopMode">The run loop mode.</param>
		/// <remarks>
		///   <para>This method is obsolete. Use <see cref="SetDispatchQueue(CoreFoundation.DispatchQueue)" /> instead.</para>
		/// </remarks>
		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos13.0", "Use 'SetDispatchQueue' instead.")]
		public void ScheduleWithRunLoop (NSRunLoop runLoop, NSString runLoopMode)
		{
			ScheduleWithRunLoop (runLoop.GetCFRunLoop (), runLoopMode);
		}

		/// <summary>Schedules the event stream on the specified run loop in the default mode.</summary>
		/// <param name="runLoop">The run loop to schedule the event stream on.</param>
		/// <remarks>
		///   <para>This method is obsolete. Use <see cref="SetDispatchQueue(CoreFoundation.DispatchQueue)" /> instead.</para>
		/// </remarks>
		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos13.0", "Use 'SetDispatchQueue' instead.")]
		public void ScheduleWithRunLoop (NSRunLoop runLoop)
		{
			ScheduleWithRunLoop (runLoop.GetCFRunLoop (), CFRunLoop.ModeDefault);
		}

		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos13.0", "Use 'SetDispatchQueue' instead.")]
		[DllImport (Constants.CoreServicesLibrary)]
		static extern void FSEventStreamUnscheduleFromRunLoop (IntPtr handle,
			IntPtr runLoop, IntPtr runLoopMode);

		/// <summary>Removes the event stream from the specified run loop in the specified mode.</summary>
		/// <param name="runLoop">The run loop to remove the event stream from.</param>
		/// <param name="runLoopMode">The run loop mode.</param>
		/// <remarks>
		///   <para>This method is obsolete. Use <see cref="SetDispatchQueue(CoreFoundation.DispatchQueue)" /> instead.</para>
		/// </remarks>
		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos13.0", "Use 'SetDispatchQueue' instead.")]
		public void UnscheduleFromRunLoop (CFRunLoop runLoop, NSString runLoopMode)
		{
			FSEventStreamUnscheduleFromRunLoop (GetCheckedHandle (), runLoop.Handle, runLoopMode.Handle);
			GC.KeepAlive (runLoop);
			GC.KeepAlive (runLoopMode);
		}

		/// <summary>Removes the event stream from the specified run loop in the default mode.</summary>
		/// <param name="runLoop">The run loop to remove the event stream from.</param>
		/// <remarks>
		///   <para>This method is obsolete. Use <see cref="SetDispatchQueue(CoreFoundation.DispatchQueue)" /> instead.</para>
		/// </remarks>
		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos13.0", "Use 'SetDispatchQueue' instead.")]
		public void UnscheduleFromRunLoop (CFRunLoop runLoop)
		{
			UnscheduleFromRunLoop (runLoop, CFRunLoop.ModeDefault);
		}

		/// <summary>Removes the event stream from the specified run loop in the specified mode.</summary>
		/// <param name="runLoop">The run loop to remove the event stream from.</param>
		/// <param name="runLoopMode">The run loop mode.</param>
		/// <remarks>
		///   <para>This method is obsolete. Use <see cref="SetDispatchQueue(CoreFoundation.DispatchQueue)" /> instead.</para>
		/// </remarks>
		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos13.0", "Use 'SetDispatchQueue' instead.")]
		public void UnscheduleFromRunLoop (NSRunLoop runLoop, NSString runLoopMode)
		{
			UnscheduleFromRunLoop (runLoop.GetCFRunLoop (), runLoopMode);
		}

		/// <summary>Removes the event stream from the specified run loop in the default mode.</summary>
		/// <param name="runLoop">The run loop to remove the event stream from.</param>
		/// <remarks>
		///   <para>This method is obsolete. Use <see cref="SetDispatchQueue(CoreFoundation.DispatchQueue)" /> instead.</para>
		/// </remarks>
		[SupportedOSPlatform ("macos")]
		[ObsoletedOSPlatform ("macos13.0", "Use 'SetDispatchQueue' instead.")]
		public void UnscheduleFromRunLoop (NSRunLoop runLoop)
		{
			UnscheduleFromRunLoop (runLoop.GetCFRunLoop (), CFRunLoop.ModeDefault);
		}

		[DllImport (Constants.CoreServicesLibrary)]
		static extern void FSEventStreamSetDispatchQueue (IntPtr handle, IntPtr dispatchQueue);

		public void SetDispatchQueue (DispatchQueue? dispatchQueue)
		{
			FSEventStreamSetDispatchQueue (GetCheckedHandle (), dispatchQueue.GetHandle ());
			GC.KeepAlive (dispatchQueue);
		}

		[DllImport (Constants.CoreServicesLibrary)]
		static extern ulong FSEventStreamGetDeviceBeingWatched (IntPtr handle);

		public ulong DeviceBeingWatched => FSEventStreamGetDeviceBeingWatched (GetCheckedHandle ());

		[DllImport (Constants.CoreServicesLibrary)]
		static extern IntPtr FSEventStreamCopyPathsBeingWatched (IntPtr handle);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public string? []? PathsBeingWatched {
			get {
				var cfarray = FSEventStreamCopyPathsBeingWatched (GetCheckedHandle ());
				if (cfarray == IntPtr.Zero)
					return Array.Empty<string> ();
				return CFArray.StringArrayFromHandle (cfarray, true);
			}
		}

		[DllImport (Constants.CoreServicesLibrary)]
		static extern uint FSEventStreamFlushAsync (IntPtr handle);

		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public uint FlushAsync ()
		{
			return FSEventStreamFlushAsync (GetCheckedHandle ());
		}

		[DllImport (Constants.CoreServicesLibrary)]
		static extern void FSEventStreamFlushSync (IntPtr handle);

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public void FlushSync ()
		{
			FSEventStreamFlushSync (GetCheckedHandle ());
		}

		[DllImport (Constants.CoreServicesLibrary)]
		static extern void FSEventStreamInvalidate (IntPtr handle);

		/// <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public void Invalidate ()
		{
			FSEventStreamInvalidate (GetCheckedHandle ());
		}

		[DllImport (Constants.CoreServicesLibrary)]
		static extern ulong FSEventStreamGetLatestEventId (IntPtr handle);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public ulong LatestEventId {
			get {
				return FSEventStreamGetLatestEventId (GetCheckedHandle ());
			}
		}
	}
}

#endif // MONOMAC
