// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

// Let's hope that by .NET 11 we've ironed out all the bugs in the API.
// This can of course be adjusted as needed (until we've released as stable).
#if NET11_0_OR_GREATER
#define STABLE_FSKIT
#endif

using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

using CoreFoundation;
using Darwin;

using FSDirectoryCookie = System.UInt64;
using FSDirectoryVerifier = System.UInt64;
using FSOperationId = System.UIntPtr; // typedef NSUInteger FSOperationID

namespace FSKit {
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	delegate void FetchInstalledExtensionsCallback ([NullAllowed] FSModuleIdentity [] identities, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSClientMountSingleVolumeCompletionHandler ([NullAllowed] NSUrl mountPath, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface FSClient {
		[Static]
		[Export ("sharedInstance")]
		FSClient SharedInstance { get; }

		[Async]
		[Export ("fetchInstalledExtensionsWithCompletionHandler:")]
		void FetchInstalledExtensions (FetchInstalledExtensionsCallback results);

		[Mac (27, 0)]
		[Async]
		[Export ("mountSingleVolumeForResource:bundleID:options:completionHandler:")]
		void MountSingleVolume (FSResource resource, string bundleId, string [] options, FSClientMountSingleVolumeCompletionHandler completionHandler);

		[Mac (27, 0)]
		[Export ("openFileSystemExtensionsSettings")]
		bool OpenFileSystemExtensionsSettings ();
	}

	/// <summary>Enumerates the states of a container.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Native]
	public enum FSContainerState : long {
		/// <summary>The container isn't ready.</summary>
		NotReady = 0,
		/// <summary>The container can't become ready because of an error that can potentially be fixed, such as an incorrect password.</summary>
		Blocked,
		/// <summary>The container is ready, but not active.</summary>
		Ready,
		/// <summary>The container is active, and one or more of its volumes are active.</summary>
		Active,
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (FSEntityIdentifier))]
	interface FSContainerIdentifier {
		// Inherited from FSEntityIdentifier, but C# constructors aren't inherited.
		/// <summary>Creates a new container identifier with the specified UUID.</summary>
		/// <param name="uuid">The UUID for the container identifier.</param>
		[Export ("initWithUUID:")]
		NativeHandle Constructor (NSUuid uuid);

		/// <summary>Creates a new container identifier with the specified UUID and qualifier.</summary>
		/// <param name="uuid">The UUID for the container identifier.</param>
		/// <param name="qualifier">A value that distinguishes entities sharing the same UUID.</param>
		[Export ("initWithUUID:qualifier:")]
		NativeHandle Constructor (NSUuid uuid, ulong qualifier);

		[Export ("volumeIdentifier")]
		FSVolumeIdentifier VolumeIdentifier { get; }
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	interface FSEntityIdentifier : INSCopying, INSSecureCoding {
		[Export ("initWithUUID:")]
		NativeHandle Constructor (NSUuid uuid);

		[Export ("initWithUUID:qualifier:")]
		NativeHandle Constructor (NSUuid uuid, ulong qualifier);

		[Deprecated (PlatformName.MacOSX, 27, 0, message: "Use 'Create' instead.")]
		[Export ("initWithUUID:data:")]
		NativeHandle Constructor (NSUuid uuid, NSData qualifier);

		[Mac (27, 0)]
		[Internal]
		[Export ("initWithUUID:qualifierData:")]
		NativeHandle _InitWithUuidQualifierData (NSUuid uuid, NSData qualifierData);

		[Export ("uuid", ArgumentSemantic.Retain)]
		NSUuid Uuid { get; set; }

		[NullAllowed, Export ("qualifier", ArgumentSemantic.Retain)]
		NSData Qualifier { get; set; }
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface FSFileName : INSSecureCoding, INSCopying {
		[Export ("data")]
		NSData Data { get; }

		[NullAllowed, Export ("string")]
		string String { get; }

		// The C# binding for this ends up being the same as the the initWithCString: selector, which we've already bound.
		// [Export ("initWithCString:")]
		// [DesignatedInitializer]
		// [Internal]
		// NativeHandle Constructor (IntPtr name);

		[Export ("initWithBytes:length:")]
		[Internal]
		NativeHandle _InitWithBytes (IntPtr bytes, nuint length);

		[Export ("initWithData:")]
		NativeHandle Constructor (NSData name);

		[Export ("initWithString:")]
		NativeHandle Constructor (string name);

		// The C# binding for this ends up being the same as the the nameWithString: selector, which we've already bound.
		// [Static]
		// [Export ("nameWithCString:")]
		// [Internal]
		// FSFileName _Create (IntPtr name);

		[Static]
		[Export ("nameWithBytes:length:")]
		[Internal]
		FSFileName _Create (IntPtr bytes, nuint length);

		[Static]
		[Export ("nameWithData:")]
		FSFileName Create (NSData name);

		[Static]
		[Export ("nameWithString:")]
		FSFileName Create (string name);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSFileSystemBaseWipeResourceCompletionHandler ([NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSFileSystemBase {
		[Abstract]
		[Export ("containerStatus", ArgumentSemantic.Copy)]
		FSContainerStatus ContainerStatus { get; set; }

		[Abstract]
		[Export ("wipeResource:completionHandler:")]
		void WipeResource (FSBlockDeviceResource resource, FSFileSystemBaseWipeResourceCompletionHandler completionHandler);
	}

	/// <summary>Enumerates the attributes of a file system item.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Native]
	public enum FSItemAttribute : long {
		/// <summary>The type of the item.</summary>
		Type = 1L << 0,
		/// <summary>The mode (permissions) of the item.</summary>
		Mode = 1L << 1,
		/// <summary>The number of links to the item.</summary>
		LinkCount = 1L << 2,
		/// <summary>The user ID of the item's owner.</summary>
		Uid = 1L << 3,
		/// <summary>The group ID of the item's group.</summary>
		Gid = 1L << 4,
		/// <summary>The flags of the item.</summary>
		Flags = 1L << 5,
		/// <summary>The size of the item.</summary>
		Size = 1L << 6,
		/// <summary>The size allocated for the item on disk.</summary>
		AllocSize = 1L << 7,
		/// <summary>The file ID of the item.</summary>
		FileId = 1L << 8,
		/// <summary>The ID of the item's parent.</summary>
		ParentId = 1L << 9,
		/// <summary>The time the item was last accessed.</summary>
		AccessTime = 1L << 10,
		/// <summary>The time the item was last modified.</summary>
		ModifyTime = 1L << 11,
		/// <summary>The time the item's attributes were last changed.</summary>
		ChangeTime = 1L << 12,
		/// <summary>The time the item was created.</summary>
		BirthTime = 1L << 13,
		/// <summary>The time the item was last backed up.</summary>
		BackupTime = 1L << 14,
		/// <summary>The time the item was added to its directory.</summary>
		AddedTime = 1L << 15,
		/// <summary>Whether the item supports only a limited set of extended attributes.</summary>
		SupportsLimitedXAttrs = 1L << 16,
		/// <summary>Whether kernel-offloaded I/O is turned off for the item.</summary>
		InhibitKernelOffloadedIo = 1L << 17,
	}

	/// <summary>Enumerates the types of file system items.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Native]
	public enum FSItemType : long {
		/// <summary>The type of the item isn't known.</summary>
		Unknown = 0,
		/// <summary>A regular file.</summary>
		File,
		/// <summary>A directory.</summary>
		Directory,
		/// <summary>A symbolic link.</summary>
		Symlink,
		/// <summary>A first-in-first-out (FIFO) named pipe.</summary>
		Fifo,
		/// <summary>A character device.</summary>
		CharDevice,
		/// <summary>A block device.</summary>
		BlockDevice,
		/// <summary>A socket.</summary>
		Socket,
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	interface FSItemAttributes : INSSecureCoding {
		[Export ("invalidateAllProperties")]
		void InvalidateAllProperties ();

		[Export ("uid")]
		uint Uid { get; set; }

		[Export ("gid")]
		uint Gid { get; set; }

		[Export ("mode")]
		uint Mode { get; set; }

		[Export ("type", ArgumentSemantic.Assign)]
		FSItemType Type { get; set; }

		[Export ("linkCount")]
		uint LinkCount { get; set; }

		[Export ("flags")]
		uint Flags { get; set; }

		[Export ("size")]
		ulong Size { get; set; }

		[Export ("allocSize")]
		ulong AllocSize { get; set; }

		[Export ("fileID")]
		FSItemId FileId { get; set; }

		[Export ("parentID")]
		FSItemId ParentId { get; set; }

		[Export ("supportsLimitedXAttrs")]
		bool SupportsLimitedXAttrs { get; set; }

		[Export ("inhibitKernelOffloadedIO")]
		bool InhibitKernelOffloadedIo { get; set; }

		[Export ("modifyTime")]
		TimeSpec ModifyTime { get; set; }

		[Export ("addedTime")]
		TimeSpec AddedTime { get; set; }

		[Export ("changeTime")]
		TimeSpec ChangeTime { get; set; }

		[Export ("accessTime")]
		TimeSpec AccessTime { get; set; }

		[Export ("birthTime")]
		TimeSpec BirthTime { get; set; }

		[Export ("backupTime")]
		TimeSpec BackupTime { get; set; }

		[Export ("isValid:")]
		bool IsValid (FSItemAttribute attribute);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (FSItemAttributes))]
	interface FSItemSetAttributesRequest {
		[Export ("consumedAttributes")]
		FSItemAttribute ConsumedAttributes { get; set; }

		[Export ("wasAttributeConsumed:")]
		bool WasAttributeConsumed (FSItemAttribute attribute);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	interface FSItemGetAttributesRequest : INSSecureCoding {
		[Export ("wantedAttributes")]
		FSItemAttribute WantedAttributes { get; set; }

		[Export ("isAttributeWanted:")]
		bool IsAttributeWanted (FSItemAttribute attribute);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	interface FSItem {
		[Mac (27, 0)]
		[Export ("tryReclaimWithBlock:")]
		bool TryReclaim (Action reclaimBlock);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Partial]
	interface FSConstants {
		[Field ("FSKitVersionNumber")]
		double FSKitVersionNumber { get; }

		[Field ("FSKitVersionString")]
		[Internal]
		IntPtr _FSKitVersionString { get; }

		[Static]
		string FSKitVersionString {
			[Wrap ("Marshal.PtrToStringUTF8 (_FSKitVersionString)!")]
			get;
		}

		[Field ("FSDirectoryCookieInitial")]
		nuint FSDirectoryCookieInitial { get; }

		[Field ("FSDirectoryVerifierInitial")]
		nuint FSDirectoryVerifierInitial { get; }

		[Field ("FSOperationIDUnspecified")]
		FSOperationId FSOperationIdUnspecified { get; }
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSMessageConnectionDidCompleteHandler ([NullAllowed] NSError deliveryError);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	interface FSModuleIdentity {
		[Export ("bundleIdentifier")]
		string BundleIdentifier { get; }

		[Export ("url")]
		NSUrl Url { get; }

		[Export ("enabled")]
		bool Enabled { [Bind ("isEnabled")] get; }
	}

	/// <summary>Enumerates the results of probing a resource.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Native]
	public enum FSMatchResult : long {
		/// <summary>The probe doesn't recognize the resource.</summary>
		NotRecognized = 0,
		/// <summary>The probe recognizes the resource but can't use it.</summary>
		Recognized,
		/// <summary>The probe recognizes the resource and can use it, but only in a limited way.</summary>
		UsableButLimited,
		/// <summary>The probe recognizes the resource and can use it.</summary>
		Usable,
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	interface FSResource : INSSecureCoding {
		[Export ("isRevoked")]
		bool IsRevoked { get; }

		[Export ("makeProxy")]
		FSResource MakeProxy ();

		[Export ("revoke")]
		void Revoke ();
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSBlockDeviceResourceReadReplyHandler (nuint actuallyRead, [NullAllowed] NSError error);
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSBlockDeviceResourceWriteReplyHandler (nuint actuallyWritten, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (FSResource))]
	[DisableDefaultCtor]
	interface FSBlockDeviceResource {
		[Static]
		[Export ("proxyResourceForBSDName:")]
		[return: NullAllowed]
		FSBlockDeviceResource CreateProxyResource (string bsdName);

		[Static]
		[Export ("proxyResourceForBSDName:isWritable:")]
		[return: NullAllowed]
		FSBlockDeviceResource CreateProxyResource (string bsdName, bool isWritable);

		[Export ("BSDName", ArgumentSemantic.Copy)]
		string BsdName { get; }

		[Export ("writable")]
		bool Writable { [Bind ("isWritable")] get; }

		[Export ("blockSize")]
		ulong BlockSize { get; }

		[Export ("blockCount")]
		ulong BlockCount { get; }

		[Export ("physicalBlockSize")]
		ulong PhysicalBlockSize { get; }

		[Async]
		[Export ("readInto:startingAt:length:completionHandler:")]
		void Read (IntPtr buffer, long offset, nuint length, FSBlockDeviceResourceReadReplyHandler completionHandler);

		[Export ("readInto:startingAt:length:error:")]
		nuint Read (IntPtr buffer, long offset, nuint length, [NullAllowed] out NSError error);

		[Async]
		[Export ("writeFrom:startingAt:length:completionHandler:")]
		void Write (IntPtr buffer, long offset, nuint length, FSBlockDeviceResourceWriteReplyHandler completionHandler);

		[Export ("writeFrom:startingAt:length:error:")]
		nuint Write (IntPtr buffer, long offset, nuint length, [NullAllowed] out NSError error);

		[Export ("metadataReadInto:startingAt:length:error:")]
		bool MetadataRead (IntPtr buffer, long offset, nuint length, [NullAllowed] out NSError error);

		[Export ("metadataWriteFrom:startingAt:length:error:")]
		bool MetadataWrite (IntPtr buffer, long offset, nuint length, [NullAllowed] out NSError error);

		[Export ("delayedMetadataWriteFrom:startingAt:length:error:")]
		bool DelayedMetadataWrite (IntPtr buffer, long offset, nuint length, [NullAllowed] out NSError error);

		[Export ("metadataFlushWithError:")]
		bool MetadataFlush ([NullAllowed] out NSError error);

		[Export ("asynchronousMetadataFlushWithError:")]
		bool AsynchronousMetadataFlush ([NullAllowed] out NSError error);

		[Export ("metadataClear:withDelayedWrites:error:")]
		bool MetadataClear (FSMetadataRange [] rangesToClear, bool withDelayedWrites, [NullAllowed] out NSError error);

		[Export ("metadataPurge:error:")]
		bool MetadataPurge (FSMetadataRange [] rangesToPurge, [NullAllowed] out NSError error);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSManageableResourceMaintenanceOperationsHandler ([NullAllowed] NSProgress progress, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSManageableResourceMaintenanceOperations {
		[Abstract]
		[Export ("startCheckWithTask:options:error:")]
		NSProgress StartCheckWithTask (FSTask task, FSTaskOptions options, [NullAllowed] out NSError error);

		[Abstract]
		[Export ("startFormatWithTask:options:error:")]
		[return: NullAllowed]
		NSProgress StartFormat (FSTask task, FSTaskOptions options, [NullAllowed] out NSError error);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[DisableDefaultCtor]
	[BaseType (typeof (NSObject))]
	interface FSProbeResult : NSSecureCoding {
		[Export ("result")]
		FSMatchResult Result { get; }

		[Export ("name", ArgumentSemantic.Copy), NullAllowed]
		string Name { get; }

		[Export ("containerID"), NullAllowed]
		FSContainerIdentifier ContainerId { get; }

		[Static]
		[Export ("notRecognizedProbeResult")]
		FSProbeResult NotRecognizedProbeResult { get; }

		[Static]
		[Export ("recognizedProbeResultWithName:containerID:")]
		FSProbeResult CreateRecognizedProbeResult (string name, FSContainerIdentifier containerId);

		[Static]
		[Export ("usableButLimitedProbeResult")]
		FSProbeResult UsableButLimitedProbeResult { get; }

		[Static]
		[Export ("usableButLimitedProbeResultWithName:containerID:")]
		FSProbeResult CreateUsableButLimitedProbeResult (string name, FSContainerIdentifier containerId);

		[Static]
		[Export ("usableProbeResultWithName:containerID:")]
		FSProbeResult CreateUsableProbeResult (string name, FSContainerIdentifier containerId);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	interface FSUnaryFileSystem : FSFileSystemBase {
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSUnaryFileSystemOperationsLoadResourceResult ([NullAllowed] FSVolume volume, [NullAllowed] NSError error);
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSUnaryFileSystemOperationsProbeResourceResult ([NullAllowed] FSProbeResult volume, [NullAllowed] NSError error);
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSUnaryFileSystemOperationsUnloadResourceResult ([NullAllowed] NSError error);


#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSUnaryFileSystemOperations {
		[Abstract]
		[Export ("probeResource:replyHandler:")]
		void ProbeResource (FSResource resource, FSUnaryFileSystemOperationsProbeResourceResult replyHandler);

		[Abstract]
		[Export ("loadResource:options:replyHandler:")]
		void LoadResource (FSResource resource, FSTaskOptions options, FSUnaryFileSystemOperationsLoadResourceResult replyHandler);

		[Abstract]
		[Export ("unloadResource:options:replyHandler:")]
		void UnloadResource (FSResource resource, FSTaskOptions options, FSUnaryFileSystemOperationsUnloadResourceResult reply);

		[Export ("didFinishLoading")]
		void DidFinishLoading ();

	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (FSEntityIdentifier))]
	interface FSVolumeIdentifier {
		// Inherited from FSEntityIdentifier, but C# constructors aren't inherited.
		/// <summary>Creates a new volume identifier with the specified UUID.</summary>
		/// <param name="uuid">The UUID for the volume identifier.</param>
		[Export ("initWithUUID:")]
		NativeHandle Constructor (NSUuid uuid);

		/// <summary>Creates a new volume identifier with the specified UUID and qualifier.</summary>
		/// <param name="uuid">The UUID for the volume identifier.</param>
		/// <param name="qualifier">A value that distinguishes entities sharing the same UUID.</param>
		[Export ("initWithUUID:qualifier:")]
		NativeHandle Constructor (NSUuid uuid, ulong qualifier);
	}

	/// <summary>Enumerates the options for deactivating a volume or container.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Native]
	public enum FSDeactivateOptions : long {
		/// <summary>Force the deactivation.</summary>
		Force = 1 << 0,
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	interface FSVolumeSupportedCapabilities : INSSecureCoding {
		[Export ("supportsPersistentObjectIDs")]
		bool SupportsPersistentObjectIds { get; set; }

		[Export ("supportsSymbolicLinks")]
		bool SupportsSymbolicLinks { get; set; }

		[Export ("supportsHardLinks")]
		bool SupportsHardLinks { get; set; }

		[Export ("supportsJournal")]
		bool SupportsJournal { get; set; }

		[Export ("supportsActiveJournal")]
		bool SupportsActiveJournal { get; set; }

		[Export ("doesNotSupportRootTimes")]
		bool DoesNotSupportRootTimes { get; set; }

		[Export ("supportsSparseFiles")]
		bool SupportsSparseFiles { get; set; }

		[Export ("supportsZeroRuns")]
		bool SupportsZeroRuns { get; set; }

		[Export ("supportsFastStatFS")]
		bool SupportsFastStatFS { get; set; }

		[Export ("supports2TBFiles")]
		bool Supports2TBFiles { get; set; }

		[Export ("supportsOpenDenyModes")]
		bool SupportsOpenDenyModes { get; set; }

		[Export ("supportsHiddenFiles")]
		bool SupportsHiddenFiles { get; set; }

		[Export ("doesNotSupportVolumeSizes")]
		bool DoesNotSupportVolumeSizes { get; set; }

		[Export ("supports64BitObjectIDs")]
		bool Supports64BitObjectIds { get; set; }

		[Export ("supportsDocumentID")]
		bool SupportsDocumentId { get; set; }

		[Export ("doesNotSupportImmutableFiles")]
		bool DoesNotSupportImmutableFiles { get; set; }

		[Export ("doesNotSupportSettingFilePermissions")]
		bool DoesNotSupportSettingFilePermissions { get; set; }

		[Export ("supportsSharedSpace")]
		bool SupportsSharedSpace { get; set; }

		[Export ("supportsVolumeGroups")]
		bool SupportsVolumeGroups { get; set; }

		[Export ("caseFormat", ArgumentSemantic.Assign)]
		FSVolumeCaseFormat CaseFormat { get; set; }
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface FSVolume {
		[Export ("volumeID", ArgumentSemantic.Strong)]
		FSVolumeIdentifier VolumeId { get; }

		[Export ("name", ArgumentSemantic.Copy)]
		FSFileName Name { get; set; }

		[DesignatedInitializer]
		[Export ("initWithVolumeID:volumeName:")]
		NativeHandle Constructor (FSVolumeIdentifier volumeId, FSFileName volumeName);

		[Mac (27, 0)]
		[Export ("setCacheStateForItem:cacheMode:coherencyType:coherencyAction:")]
		[return: NullAllowed]
		NSError SetCacheState (FSItem item, FSDataCacheMode cacheMode, FSKernelCacheCoherencyType coherencyType, FSKernelCacheCoherencyAction action);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumePathConfOperations {
		[Abstract]
		[Export ("maximumLinkCount")]
		nint MaximumLinkCount { get; }

		[Abstract]
		[Export ("maximumNameLength")]
		nint MaximumNameLength { get; }

		[Abstract]
		[Export ("restrictsOwnershipChanges")]
		bool RestrictsOwnershipChanges { get; }

		[Abstract]
		[Export ("truncatesLongNames")]
		bool TruncatesLongNames { get; }

		[Export ("maximumXattrSize")]
		nint MaximumXattrSize { get; }

		[Export ("maximumXattrSizeInBits")]
		nint MaximumXattrSizeInBits { get; }

		[Export ("maximumFileSize")]
		ulong MaximumFileSize { get; }

		[Export ("maximumFileSizeInBits")]
		nint MaximumFileSizeInBits { get; }
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	interface IFSVolumePathConfOperations { }

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface FSStatFSResult : INSSecureCoding {
		[Export ("blockSize")]
		nint BlockSize { get; set; }

		[Export ("ioSize")]
		nint IoSize { get; set; }

		[Export ("totalBlocks")]
		ulong TotalBlocks { get; set; }

		[Export ("availableBlocks")]
		ulong AvailableBlocks { get; set; }

		[Export ("freeBlocks")]
		ulong FreeBlocks { get; set; }

		[Export ("usedBlocks")]
		ulong UsedBlocks { get; set; }

		[Export ("totalBytes")]
		ulong TotalBytes { get; set; }

		[Export ("availableBytes")]
		ulong AvailableBytes { get; set; }

		[Export ("freeBytes")]
		ulong FreeBytes { get; set; }

		[Export ("usedBytes")]
		ulong UsedBytes { get; set; }

		[Export ("totalFiles")]
		ulong TotalFiles { get; set; }

		[Export ("freeFiles")]
		ulong FreeFiles { get; set; }

		[Export ("fileSystemSubType")]
		nint FileSystemSubType { get; set; }

		[Export ("fileSystemTypeName", ArgumentSemantic.Copy)]
		string FileSystemTypeName { get; }

		[Export ("initWithFileSystemTypeName:")]
		NativeHandle Constructor (string fileSystemTypeName);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeOperationsMountHandler ([NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeOperationsSynchronizeHandler ([NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeOperationsAttributesHandler ([NullAllowed] FSItemAttributes attributes, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeOperationsLookupItemHandler ([NullAllowed] FSItem item, [NullAllowed] FSFileName itemName, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeOperationsReclaimHandler ([NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeOperationsReadSymbolicLinkHandler ([NullAllowed] FSFileName attributes, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeOperationsCreateItemHandler ([NullAllowed] FSItem newItem, [NullAllowed] FSFileName newItemName, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeOperationsCreateLinkHandler ([NullAllowed] FSFileName newItemName, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeOperationsRemoveItemHandler ([NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeOperationsRenameItemHandler ([NullAllowed] FSFileName newName, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeOperationsEnumerateDirectoryHandler (FSDirectoryVerifier currentVerifier, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeOperationsActivateHandler ([NullAllowed] FSItem rootItem, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeOperationsDeactivateHandler ([NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumeCommonOperations {
		[Abstract]
		[Export ("supportedVolumeCapabilities")]
		FSVolumeSupportedCapabilities SupportedVolumeCapabilities { get; }

		[Abstract]
		[Export ("volumeStatistics")]
		FSStatFSResult VolumeStatistics { get; }

		[Mac (26, 0)]
		[Export ("enableOpenUnlinkEmulation")]
		bool EnableOpenUnlinkEmulation { get; }

		/// <summary>Gets the mount options that the file system requests from FSKit.</summary>
		/// <remarks>FSKit reads this value after the volume replies to the <see cref="M:FSKit.IFSVolumeCommonOperations.Mount(FSKit.FSTaskOptions,FSKit.FSVolumeOperationsMountHandler)" /> call. Changing the returned value during the runtime of the volume has no effect.</remarks>
		[Mac (26, 4)]
		[Export ("requestedMountOptions", ArgumentSemantic.Assign)]
		FSMountOptions RequestedMountOptions { get; }

		[Abstract]
		[Export ("mountWithOptions:replyHandler:")]
		void Mount (FSTaskOptions options, FSVolumeOperationsMountHandler reply);

		[Abstract]
		[Export ("unmountWithReplyHandler:")]
		void Unmount (Action reply);

		[Abstract]
		[Export ("synchronizeWithFlags:replyHandler:")]
		void Synchronize (FSSyncFlags flags, FSVolumeOperationsSynchronizeHandler reply);

		[Abstract]
		[Export ("reclaimItem:replyHandler:")]
		void Reclaim (FSItem item, FSVolumeOperationsReclaimHandler reply);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumeOperations : FSVolumeCommonOperations, FSVolumePathConfOperations {
		[Abstract]
		[Export ("getAttributes:ofItem:replyHandler:")]
		void GetAttributes (FSItemGetAttributesRequest desiredAttributes, FSItem item, FSVolumeOperationsAttributesHandler reply);

		[Abstract]
		[Export ("setAttributes:onItem:replyHandler:")]
		void SetAttributes (FSItemSetAttributesRequest newAttributes, FSItem item, FSVolumeOperationsAttributesHandler reply);

		[Abstract]
		[Export ("lookupItemNamed:inDirectory:replyHandler:")]
		void LookupItem (FSFileName name, FSItem directory, FSVolumeOperationsLookupItemHandler reply);

		[Abstract]
		[Export ("readSymbolicLink:replyHandler:")]
		void ReadSymbolicLink (FSItem item, FSVolumeOperationsReadSymbolicLinkHandler reply);

		[Abstract]
		[Export ("createItemNamed:type:inDirectory:attributes:replyHandler:")]
		void CreateItem (FSFileName name, FSItemType type, FSItem directory, FSItemSetAttributesRequest newAttributes, FSVolumeOperationsCreateItemHandler reply);

		[Abstract]
		[Export ("createSymbolicLinkNamed:inDirectory:attributes:linkContents:replyHandler:")]
		void CreateSymbolicLink (FSFileName name, FSItem directory, FSItemSetAttributesRequest newAttributes, FSFileName contents, FSVolumeOperationsCreateItemHandler reply);

		[Abstract]
		[Export ("createLinkToItem:named:inDirectory:replyHandler:")]
		void CreateLink (FSItem item, FSFileName name, FSItem directory, FSVolumeOperationsCreateLinkHandler reply);

		[Abstract]
		[Export ("removeItem:named:fromDirectory:replyHandler:")]
		void RemoveItem (FSItem item, FSFileName name, FSItem directory, FSVolumeOperationsRemoveItemHandler reply);

		[Abstract]
		[Export ("renameItem:inDirectory:named:toNewName:inDirectory:overItem:replyHandler:")]
		void RenameItem (FSItem item, FSItem sourceDirectory, FSFileName sourceName, FSFileName destinationName, FSItem destinationDirectory, [NullAllowed] FSItem overItem, FSVolumeOperationsRenameItemHandler reply);

		[Abstract]
		[Export ("enumerateDirectory:startingAtCookie:verifier:providingAttributes:usingPacker:replyHandler:")]
		void EnumerateDirectory (FSItem directory, FSDirectoryCookie startingAt, FSDirectoryVerifier verifier, [NullAllowed] FSItemGetAttributesRequest attributes, FSDirectoryEntryPacker packer, FSVolumeOperationsEnumerateDirectoryHandler reply);

		[Abstract]
		[Export ("activateWithOptions:replyHandler:")]
		void Activate (FSTaskOptions options, FSVolumeOperationsActivateHandler reply);

		[Abstract]
		[Export ("deactivateWithOptions:replyHandler:")]
		void Deactivate (FSDeactivateOptions options, FSVolumeOperationsDeactivateHandler reply);
	}

	/// <summary>Enumerates how an extended attribute is set.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Native]
	enum FSSetXattrPolicy : ulong {
		/// <summary>Sets the value, whether or not the extended attribute already exists.</summary>
		AlwaysSet = 0,
		/// <summary>Sets the value, but fails if the extended attribute already exists.</summary>
		MustCreate = 1,
		/// <summary>Sets the value, but fails if the extended attribute doesn't already exist.</summary>
		MustReplace = 2,
		/// <summary>Deletes the value, and fails if the extended attribute doesn't exist.</summary>
		Delete = 3,
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeXattrOperationsGetHandler ([NullAllowed] NSData value, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeXattrOperationsSetHandler ([NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeXattrOperationsListHandler ([NullAllowed] FSFileName [] value, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumeXattrOperations {
		[Export ("xattrOperationsInhibited")]
		bool XattrOperationsInhibited { get; set; }

		[return: NullAllowed] // header says to return null instead of empty array
		[Export ("supportedXattrNamesForItem:")]
		FSFileName [] GetSupportedXattrNames (FSItem item);

		[Abstract]
		[Export ("getXattrNamed:ofItem:replyHandler:")]
		void GetXattr (FSFileName name, FSItem item, FSVolumeXattrOperationsGetHandler reply);

		[Abstract]
		[Export ("setXattrNamed:toData:onItem:policy:replyHandler:")]
		void SetXattr (FSFileName name, [NullAllowed] NSData value, FSItem item, FSSetXattrPolicy policy, FSVolumeXattrOperationsSetHandler reply);

		[Abstract]
		[Export ("listXattrsOfItem:replyHandler:")]
		void ListXattrs (FSItem item, FSVolumeXattrOperationsListHandler reply);
	}

	/// <summary>Enumerates the modes in which an item can be open.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Native]
	[Flags]
	enum FSVolumeOpenModes : ulong {
		/// <summary>Open for reading.</summary>
		Read = 0x1,/* FREAD */
		/// <summary>Open for writing.</summary>
		Write = 0x2,
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeOpenCloseOperationsHandler ([NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumeOpenCloseOperations {
		[Export ("openCloseInhibited")]
		bool IsOpenCloseInhibited { [Bind ("isOpenCloseInhibited")] get; set; }

		[Abstract]
		[Export ("openItem:withModes:replyHandler:")]
		void OpenItem (FSItem item, FSVolumeOpenModes mode, FSVolumeOpenCloseOperationsHandler reply);

		[Abstract]
		[Export ("closeItem:keepingModes:replyHandler:")]
		void CloseItem (FSItem item, FSVolumeOpenModes mode, FSVolumeOpenCloseOperationsHandler reply);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeReadWriteOperationsReadHandler (nuint actuallyRead, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeReadWriteOperationsWriteHandler (nuint actuallyWritten, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumeReadWriteOperations {
		[Abstract]
		[Export ("readFromFile:offset:length:intoBuffer:replyHandler:")]
		void Read (FSItem item, long offset, nuint length, FSMutableFileDataBuffer buffer, FSVolumeReadWriteOperationsReadHandler reply);

		[Abstract]
		[Export ("writeContents:toFile:atOffset:replyHandler:")]
		void Write (NSData contents, FSItem item, long offset, FSVolumeReadWriteOperationsWriteHandler reply);
	}

	/// <summary>Enumerates the access rights a file system can allow or deny.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Flags]
	[Native]
	enum FSAccessMask : ulong {
		/// <summary>Reading data is allowed.</summary>
		ReadData = (1 << 1),
		/// <summary>Listing the contents of a directory is allowed. This is an alias for <see cref="FSAccessMask.ReadData" />.</summary>
		ListDirectory = ReadData,
		/// <summary>Writing data is allowed.</summary>
		WriteData = (1 << 2),
		/// <summary>Adding a file to a directory is allowed. This is an alias for <see cref="FSAccessMask.WriteData" />.</summary>
		AddFile = WriteData,
		/// <summary>Executing a file is allowed.</summary>
		Execute = (1 << 3),
		/// <summary>Searching a directory is allowed. This is an alias for <see cref="FSAccessMask.Execute" />.</summary>
		Search = Execute,
		/// <summary>Deleting an item is allowed.</summary>
		Delete = (1 << 4),
		/// <summary>Appending data to a file is allowed.</summary>
		AppendData = (1 << 5),
		/// <summary>Adding a subdirectory is allowed. This is an alias for <see cref="FSAccessMask.AppendData" />.</summary>
		AddSubdirectory = AppendData,
		/// <summary>Deleting an item from a directory is allowed.</summary>
		DeleteChild = (1 << 6),
		/// <summary>Reading the attributes of an item is allowed.</summary>
		ReadAttributes = (1 << 7),
		/// <summary>Writing the attributes of an item is allowed.</summary>
		WriteAttributes = (1 << 8),
		/// <summary>Reading the extended attributes of an item is allowed.</summary>
		ReadXattr = (1 << 9),
		/// <summary>Writing the extended attributes of an item is allowed.</summary>
		WriteXattr = (1 << 10),
		/// <summary>Reading the security information of an item is allowed.</summary>
		ReadSecurity = (1 << 11),
		/// <summary>Writing the security information of an item is allowed.</summary>
		WriteSecurity = (1 << 12),
		/// <summary>Taking ownership of an item is allowed.</summary>
		TakeOwnership = (1 << 13),
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeAccessCheckOperationsCheckAccessHandler (bool shouldAllowAccess, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumeAccessCheckOperations {
		[Export ("accessCheckInhibited")]
		bool IsAccessCheckInhibited { [Bind ("isAccessCheckInhibited")] get; set; }

		[Abstract]
		[Export ("checkAccessToItem:requestedAccess:replyHandler:")]
		void RequestedAccess (FSItem theItem, FSAccessMask access, FSVolumeAccessCheckOperationsCheckAccessHandler reply);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeRenameOperationsSetVolumeNameHandler ([NullAllowed] FSFileName newName, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumeRenameOperations {
		[Export ("volumeRenameInhibited")]
		bool IsVolumeRenameInhibited { [Bind ("isVolumeRenameInhibited")] get; set; }

		[Abstract]
		[Export ("setVolumeName:replyHandler:")]
		void SetVolumeName (FSFileName name, FSVolumeRenameOperationsSetVolumeNameHandler reply);
	}

	/// <summary>Enumerates the flags that describe how a file's blocks are mapped for I/O.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Flags]
	[Native]
	public enum FSBlockmapFlags : ulong {
		/// <summary>The blocks are mapped for reading.</summary>
		Read = 0x100,
		/// <summary>The blocks are mapped for writing.</summary>
		Write = 0x200,
	}

	/// <summary>Enumerates the types of extents that map a range of a file to space on disk.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Native]
	public enum FSExtentType : long {
		/// <summary>The extent contains valid data.</summary>
		Data = 0,
		/// <summary>The extent contains uninitialized data, which reads as zeros.</summary>
		ZeroFill = 1,
		/// <summary>The extent is read-only.</summary>
		[Mac (27, 0)]
		ReadOnly = 2,
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface FSExtentPacker {
		[Export ("packExtentWithResource:type:logicalOffset:physicalOffset:length:")]
		bool PackExtent (FSBlockDeviceResource resource, FSExtentType type, long logicalOffset, long physicalOffset, nuint length);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeKernelOffloadedIoOperationsHandler ([NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeKernelOffloadedIoOperationsCreateFileHandler ([NullAllowed] FSItem newItem, [NullAllowed] FSFileName newItemName, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeKernelOffloadedIoOperationsLookupItemHandler ([NullAllowed] FSItem newItem, [NullAllowed] FSFileName newItemName, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeKernelOffloadedIoOperationsPreallocateSpaceHandler (nuint bytesAllocated, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Protocol (Name = "FSVolumeKernelOffloadedIOOperations", BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumeKernelOffloadedIoOperations {
		[Abstract]
		[Export ("blockmapFile:offset:length:flags:operationID:packer:replyHandler:")]
		void BlockmapFile (FSItem item, long offset, nuint lengthIo, FSBlockmapFlags flags, FSOperationId operationId, FSExtentPacker packer, FSVolumeKernelOffloadedIoOperationsHandler reply);

		[Abstract]
		[Export ("completeIOForFile:offset:length:status:flags:operationID:replyHandler:")]
		void CompleteIo (FSItem item, long offset, nuint length, NSError status, FSCompleteIoFlags flags, FSOperationId operationId, FSVolumeKernelOffloadedIoOperationsHandler reply);

		[Abstract]
		[Export ("createFileNamed:inDirectory:attributes:packer:replyHandler:")]
		void CreateFile (FSFileName name, FSItem directory, FSItemSetAttributesRequest newAttributes, FSExtentPacker packer, FSVolumeKernelOffloadedIoOperationsCreateFileHandler reply);

		[Abstract]
		[Export ("lookupItemNamed:inDirectory:packer:replyHandler:")]
		void LookupItem (FSFileName name, FSItem directory, FSExtentPacker packer, FSVolumeKernelOffloadedIoOperationsLookupItemHandler reply);

		[Export ("preallocateSpaceForFile:atOffset:length:flags:packer:replyHandler:")]
		void PreallocateSpace (FSItem file, long offset, nuint length, FSPreallocateFlags flags, FSExtentPacker packer, FSVolumeKernelOffloadedIoOperationsPreallocateSpaceHandler reply);
	}

	/// <summary>Enumerates the options for preallocating space for a file.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Flags]
	[Native]
	enum FSPreallocateFlags : ulong {
		/// <summary>Allocates contiguous space.</summary>
		Contiguous = 0x2,
		/// <summary>Allocates all the requested space, or no space at all.</summary>
		All = 0x4,
		/// <summary>Allocates space that isn't freed when the file is closed.</summary>
		Persist = 0x8,
		/// <summary>Allocates space from the end of the file.</summary>
		FromEof = 0x10,
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumePreallocateOperationsHandler (nuint bytesAllocated, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumePreallocateOperations {
		[Export ("preallocateInhibited")]
		bool IsPreallocateInhibited { [Bind ("isPreallocateInhibited")] get; set; }

		[Abstract]
		[Export ("preallocateSpaceForItem:atOffset:length:flags:replyHandler:")]
		void PreallocateSpace (FSItem item, long offset, nuint length, FSPreallocateFlags flags, FSVolumePreallocateOperationsHandler reply);
	}

	/// <summary>Enumerates the flags that describe an I/O operation that is being completed.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Flags]
	[Native]
	[NativeName ("FSCompleteIOFlags")]
	public enum FSCompleteIoFlags : ulong {
		/// <summary>The operation is a read.</summary>
		Read = FSBlockmapFlags.Read,
		/// <summary>The operation is a write.</summary>
		Write = FSBlockmapFlags.Write,
		/// <summary>The operation is asynchronous.</summary>
		Async = 0x400,
	}

	/// <summary>Enumerates the error codes reported by FSKit.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[ErrorDomain ("FSKitErrorDomain")]
	[Mac (15, 4)]
	[Native]
	public enum FSErrorCode : long {
		/// <summary>The file system module failed to load.</summary>
		ModuleLoadFailed = 4500,
		/// <summary>FSKit didn't recognize the resource, and probing didn't find a match.</summary>
		ResourceUnrecognized = 4501,
		/// <summary>The resource is damaged, and needs repairing or a repair failed.</summary>
		ResourceDamaged = 4502,
		/// <summary>FSKit recognizes the resource, but it can't be used, for example because it uses features the module doesn't support.</summary>
		ResourceUnusable = 4503,
		/// <summary>An operation is in progress.</summary>
		StatusOperationInProgress = 4504,
		/// <summary>An operation is paused.</summary>
		StatusOperationPaused = 4505,
		/// <summary>While enumerating a directory, the given cookie didn't resolve to a valid directory entry.</summary>
		InvalidDirectoryCookie = 4506,
	}

	/// <summary>Enumerates when FSKit tells a volume to deactivate items.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Flags]
	[Native]
	public enum FSItemDeactivationOptions : ulong {
		/// <summary>FSKit never asks the volume to deactivate items.</summary>
		Never = 0x0,
		/// <summary>FSKit always asks the volume to deactivate items.</summary>
		Always = ulong.MaxValue,
		/// <summary>FSKit asks the volume to deactivate items that were removed while still open, when they're last closed.</summary>
		ForRemovedItems = (1uL << 0),
		/// <summary>FSKit asks the volume to deactivate items that have preallocated space.</summary>
		ForPreallocatedItems = (1uL << 1)
	}

	/// <summary>Enumerates the special item identifiers.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	public enum FSItemId : ulong {
		/// <summary>The identifier of an invalid item.</summary>
		Invalid = 0,
		/// <summary>The identifier of the item that is the parent of the root directory.</summary>
		ParentOfRoot = 1,
		/// <summary>The identifier of the root directory.</summary>
		RootDirectory = 2,
	}

	/// <summary>Enumerates the options for synchronizing a volume.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Native]
	public enum FSSyncFlags : long {
		/// <summary>Waits until the data and all modified metadata are written.</summary>
		Wait = 1,
		/// <summary>Starts the I/O but doesn't wait for it to finish.</summary>
		NoWait = 2,
		/// <summary>Waits until the data is written, but not necessarily the metadata.</summary>
		DWait = 4,
	}

	/// <summary>Mount options to be requested from FSKit using the <see cref="IFSVolumeCommonOperations.RequestedMountOptions" /> property.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (26, 4)]
	[Flags]
	[Native]
	public enum FSMountOptions : ulong {
		/// <summary>An option to request a read-only mount.</summary>
		ReadOnly = 1uL << 0,
	}

	/// <summary>Enumerates how a volume treats the case of file names.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Native]
	public enum FSVolumeCaseFormat : long {
		/// <summary>The volume is case sensitive.</summary>
		Sensitive = 0,
		/// <summary>The volume isn't case sensitive.</summary>
		Insensitive = 1,
		/// <summary>The volume isn't case sensitive, but it preserves the case of file and directory names.</summary>
		InsensitiveCasePreserving = 2,
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	delegate void FSVolumeItemDeactivationDeactivateItemHandler ([NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumeItemDeactivation {
		[Abstract]
		[Export ("itemDeactivationPolicy")]
		FSItemDeactivationOptions ItemDeactivationPolicy { get; }

		[Abstract]
		[Export ("deactivateItem:replyHandler:")]
		void DeactivateItem (FSItem item, FSVolumeItemDeactivationDeactivateItemHandler reply);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface FSContainerStatus : NSCopying {
		[Export ("state")]
		FSContainerState State { get; }

		[NullAllowed, Export ("status", ArgumentSemantic.Copy)]
		NSError Status { get; }

		[Static]
		[Export ("active")]
		FSContainerStatus Active { get; }

		[Static]
		[Export ("activeWithStatus:")]
		FSContainerStatus CreateActive (NSError errorStatus);

		[Static]
		[Export ("blockedWithStatus:")]
		FSContainerStatus CreateBlocked (NSError errorStatus);

		[Static]
		[Export ("notReadyWithStatus:")]
		FSContainerStatus CreateNotReady (NSError errorStatus);

		[Static]
		[Export ("ready")]
		FSContainerStatus Ready { get; }

		[Static]
		[Export ("readyWithStatus:")]
		FSContainerStatus CreateReady (NSError errorStatus);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface FSDirectoryEntryPacker {
		[Export ("packEntryWithName:itemType:itemID:nextCookie:attributes:")]
		bool PackEntry (FSFileName name, FSItemType itemType, FSItemId itemId, FSDirectoryCookie nextCookie, [NullAllowed] FSItemAttributes attributes);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface FSMetadataRange {
		[Export ("startOffset")]
		long StartOffset { get; }

		[Export ("segmentLength")]
		ulong SegmentLength { get; }

		[Export ("segmentCount")]
		ulong SegmentCount { get; }

		[Export ("initWithOffset:segmentLength:segmentCount:")]
		NativeHandle Constructor (long startOffset, ulong segmentLength, ulong segmentCount);

		[Static]
		[Export ("rangeWithOffset:segmentLength:segmentCount:")]
		FSMetadataRange Create (long startOffset, ulong segmentLength, ulong segmentCount);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface FSMutableFileDataBuffer {
		[Export ("length")]
		nuint Length { get; }

		[Export ("mutableBytes")]
		IntPtr MutableBytes { get; }
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	interface FSTask {
		[Export ("logMessage:")]
		void LogMessage (string str);

		[Export ("didCompleteWithError:")]
		void DidComplete ([NullAllowed] NSError error);

		[Mac (26, 0)]
		[NullAllowed, Export ("cancellationHandler", ArgumentSemantic.Copy)]
		FSTaskCancellationCallback CancellationHandler { get; set; }
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[return: NullAllowed]
	delegate NSError FSTaskCancellationCallback ();

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (15, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface FSTaskOptions {
		[Export ("taskOptions", ArgumentSemantic.Copy)]
		string [] TaskOptions { get; }

		[Export ("urlForOption:")]
		[return: NullAllowed]
		NSUrl GetUrl (string option);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (26, 0)]
	[BaseType (typeof (FSResource), Name = "FSGenericURLResource")]
	[DisableDefaultCtor]
	interface FSGenericUrlResource {
		[Export ("url", ArgumentSemantic.Copy)]
		NSUrl Url { get; }

		[Export ("initWithURL:")]
		NativeHandle Constructor (NSUrl url);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (26, 0)]
	[BaseType (typeof (FSResource), Name = "FSPathURLResource")]
	[DisableDefaultCtor]
	interface FSPathUrlResource {
		[Export ("url", ArgumentSemantic.Copy)]
		NSUrl Url { get; }

		[Export ("initWithURL:writable:")]
		NativeHandle Constructor (NSUrl url, bool writable);

		[Export ("writable")]
		bool Writable { [Bind ("isWritable")] get; }
	}

	/// <summary>Enumerates the error codes related to the data cache.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[ErrorDomain ("FSKitErrorDomain")]
	[Mac (27, 0)]
	[Native]
	public enum FSDataCacheErrorCode : long {
		/// <summary>The requested cache mode isn't valid for the coherency type.</summary>
		InvalidCacheModeCoherency = 4510,
		/// <summary>The transition between the cache modes isn't valid.</summary>
		InvalidCacheTransition = 4511,
		/// <summary>Flushing the cache failed.</summary>
		CacheFlushFailed = 4512,
		/// <summary>Invalidating the cache failed.</summary>
		CacheInvalidationFailed = 4513,
		/// <summary>The cache operation conflicts with another operation.</summary>
		CacheOperationConflict = 4514,
	}

	/// <summary>Enumerates the data cache modes of a file.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[Native]
	public enum FSDataCacheMode : long {
		/// <summary>Data isn't cached.</summary>
		None = 0,
		/// <summary>Reads use the cache.</summary>
		ReadWithCache,
		/// <summary>Both reads and writes use the cache.</summary>
		ReadWriteWithCache,
	}

	/// <summary>Enumerates the kinds of cache coherency the kernel uses for a file.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[Native]
	public enum FSKernelCacheCoherencyType : long {
		/// <summary>The kernel doesn't cache the data.</summary>
		NoCache = 0,
		/// <summary>The kernel caches data that is read.</summary>
		ReadCache,
		/// <summary>The kernel caches data, and writes changes to the file system immediately.</summary>
		WriteThrough,
		/// <summary>The kernel caches data, and writes changes to the file system later.</summary>
		WriteBack,
	}

	/// <summary>Enumerates the actions that keep the kernel's cache coherent with the file system.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[Native]
	public enum FSKernelCacheCoherencyAction : long {
		/// <summary>Writes the cached data to the file system.</summary>
		Push = 0,
		/// <summary>Writes the cached data to the file system, and then discards it from the cache.</summary>
		PushInvalidate,
		/// <summary>Discards the cached data.</summary>
		Invalidate,
		/// <summary>Changes the coherency mode while keeping the existing cache valid; the cache isn't pushed or invalidated.</summary>
		Update,
		/// <summary>Revokes all access to the item, invalidates all of its caches, and triggers the reclamation of its vnode.</summary>
		Revoke,
	}

	/// <summary>Enumerates the kinds of regions a seek operation can look for in a file.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[Native]
	public enum FSSeekRegion : ulong {
		/// <summary>A hole, which is a range that isn't allocated.</summary>
		Hole = 1,
		/// <summary>A range that contains data.</summary>
		Data = 2,
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (NSObject))]
	[DesignatedDefaultCtor]
	interface FSFreeSpace {
		[Export ("populateWithBytes:")]
		void PopulateWithBytes (ulong freeSpaceBytes);

		[Static]
		[Export ("noUpdate")]
		FSFreeSpace NoUpdate { get; }
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface FSContext {
		[Export ("realUserID")]
		nint RealUserId { get; }

		[Export ("effectiveUserID")]
		nint EffectiveUserId { get; }

		[Export ("realGroupID")]
		nint RealGroupId { get; }

		[Export ("effectiveGroupID")]
		nint EffectiveGroupId { get; }
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (NSObject))]
	interface FSVolumeHandlerResult {
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSActivateResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithRootItem:")]
		NativeHandle Constructor (FSItem rootItem);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSLookupItemResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithFoundItem:itemName:itemAttributes:")]
		NativeHandle Constructor (FSItem foundItem, FSFileName itemName, FSItemAttributes itemAttributes);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSCreateItemResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithNewItem:newItemName:newItemAttributes:directoryAttributes:freeSpace:")]
		NativeHandle Constructor (FSItem newItem, FSFileName newItemName, FSItemAttributes newItemAttributes, FSItemAttributes directoryAttributes, [NullAllowed] FSFreeSpace freeSpace);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSCreateItemResult))]
	[DisableDefaultCtor]
	interface FSCreateSymlinkResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithNewItem:newItemName:newItemAttributes:directoryAttributes:freeSpace:")]
		NativeHandle Constructor (FSItem newItem, FSFileName newItemName, FSItemAttributes newItemAttributes, FSItemAttributes directoryAttributes, [NullAllowed] FSFreeSpace freeSpace);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSCreateLinkResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithLinkName:linkAttributes:directoryAttributes:freeSpace:")]
		NativeHandle Constructor (FSFileName linkName, FSItemAttributes linkAttributes, FSItemAttributes directoryAttributes, [NullAllowed] FSFreeSpace freeSpace);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSRenameItemResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithNewName:renamedItemAttributes:sourceDirectoryAttributes:destinationDirectoryAttributes:overItemAttributes:freeSpace:")]
		NativeHandle Constructor (FSFileName newName, FSItemAttributes renamedItemAttributes, FSItemAttributes sourceDirectoryAttributes, FSItemAttributes destinationDirectoryAttributes, [NullAllowed] FSItemAttributes overItemAttributes, [NullAllowed] FSFreeSpace freeSpace);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSRemoveItemResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithItemAttributes:directoryAttributes:freeSpace:")]
		NativeHandle Constructor (FSItemAttributes itemAttributes, FSItemAttributes directoryAttributes, [NullAllowed] FSFreeSpace freeSpace);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSGetAttributesResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithAttributes:")]
		NativeHandle Constructor (FSItemAttributes attributes);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSSetAttributesResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithAttributes:freeSpace:")]
		NativeHandle Constructor (FSItemAttributes attributes, [NullAllowed] FSFreeSpace freeSpace);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSEnumerateDirectoryResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithVerifier:")]
		NativeHandle Constructor (FSDirectoryVerifier currentVerifier);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSReadSymlinkResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithContents:symlinkAttributes:")]
		NativeHandle Constructor (FSFileName contents, FSItemAttributes attributes);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSGetXattrResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithXattrValue:")]
		NativeHandle Constructor (NSData value);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSSetXattrResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithFreeSpace:")]
		NativeHandle Constructor ([NullAllowed] FSFreeSpace freeSpace);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSListXattrsResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithXattrNames:")]
		NativeHandle Constructor (FSFileName [] xattrNames);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSReadFileResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithBytesRead:itemAttributes:")]
		NativeHandle Constructor (nuint bytesRead, FSItemAttributes attributes);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSWriteFileResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithBytesWritten:itemAttributes:freeSpace:")]
		NativeHandle Constructor (nuint bytesWritten, FSItemAttributes attributes, [NullAllowed] FSFreeSpace freeSpace);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSCheckAccessResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithAccessAllowed:")]
		NativeHandle Constructor (bool accessAllowed);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSVolumeRenameResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithNewName:")]
		NativeHandle Constructor (FSFileName newName);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSPreallocateResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithBytesAllocated:itemAttributes:freeSpace:")]
		NativeHandle Constructor (nuint bytesAllocated, FSItemAttributes attributes, [NullAllowed] FSFreeSpace freeSpace);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSDeactivateItemResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithFreeSpace:")]
		NativeHandle Constructor ([NullAllowed] FSFreeSpace freeSpace);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSSeekRegionResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithReturnedOffset:")]
		NativeHandle Constructor (long returnedOffset);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSBlockmapResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithFreeSpace:")]
		NativeHandle Constructor ([NullAllowed] FSFreeSpace freeSpace);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult), Name = "FSCompleteIOResult")]
	[DisableDefaultCtor]
	interface FSCompleteIoResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithAttributes:")]
		NativeHandle Constructor (FSItemAttributes attributes);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSCreateItemResult), Name = "FSCreateFileKOIOResult")]
	[DisableDefaultCtor]
	interface FSCreateFileKoioResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithNewItem:newItemName:newItemAttributes:directoryAttributes:freeSpace:")]
		NativeHandle Constructor (FSItem newItem, FSFileName newItemName, FSItemAttributes newItemAttributes, FSItemAttributes directoryAttributes, [NullAllowed] FSFreeSpace freeSpace);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSLookupItemResult), Name = "FSLookupItemKOIOResult")]
	[DisableDefaultCtor]
	interface FSLookupItemKoioResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithFoundItem:itemName:itemAttributes:")]
		NativeHandle Constructor (FSItem foundItem, FSFileName itemName, FSItemAttributes itemAttributes);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSPreallocateResult), Name = "FSPreallocateKOIOResult")]
	[DisableDefaultCtor]
	interface FSPreallocateKoioResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithBytesAllocated:itemAttributes:freeSpace:")]
		NativeHandle Constructor (nuint bytesAllocated, FSItemAttributes attributes, [NullAllowed] FSFreeSpace freeSpace);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSOpenItemResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithGrantedCoherency:")]
		NativeHandle Constructor (FSKernelCacheCoherencyType grantedCoherency);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[BaseType (typeof (FSVolumeHandlerResult))]
	[DisableDefaultCtor]
	interface FSUpgradeItemResult {
		[New]
		[Static]
		[Export ("requestedAttributes", ArgumentSemantic.Strong)]
		FSItemGetAttributesRequest RequestedAttributes { get; }

		[DesignatedInitializer]
		[Export ("initWithGrantedCoherency:")]
		NativeHandle Constructor (FSKernelCacheCoherencyType grantedCoherency);
	}

	/// <summary>Flags that control the atomic behavior of a file system rename operation.</summary>
#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 3)]
	[Flags]
	[Native]
	public enum FSRenameFlags : ulong {
		/// <summary>Performs a plain rename.</summary>
		None = 0,
		/// <summary>Atomically exchanges the source and destination items, both of which must exist.</summary>
		Swap = 0x2,
		/// <summary>Fails if an item already exists at the destination.</summary>
		Exclusive = 0x4,
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeHandlerActivateHandler ([NullAllowed] FSActivateResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeHandlerDeactivateHandler ([NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeHandlerLookupItemHandler ([NullAllowed] FSLookupItemResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeHandlerCreateItemHandler ([NullAllowed] FSCreateItemResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeHandlerCreateSymlinkHandler ([NullAllowed] FSCreateSymlinkResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeHandlerCreateLinkHandler ([NullAllowed] FSCreateLinkResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeHandlerRenameItemHandler ([NullAllowed] FSRenameItemResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeHandlerRemoveItemHandler ([NullAllowed] FSRemoveItemResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeHandlerGetAttributesHandler ([NullAllowed] FSGetAttributesResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeHandlerSetAttributesHandler ([NullAllowed] FSSetAttributesResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeHandlerEnumerateDirectoryHandler ([NullAllowed] FSEnumerateDirectoryResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeHandlerReadSymbolicLinkHandler ([NullAllowed] FSReadSymlinkResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumeHandler : FSVolumeCommonOperations, FSVolumePathConfOperations {
		[Abstract]
		[Export ("supportedVolumeCapabilities")]
		new FSVolumeSupportedCapabilities SupportedVolumeCapabilities { get; }

		[Abstract]
		[Export ("volumeStatistics")]
		new FSStatFSResult VolumeStatistics { get; }

		[Abstract]
		[Export ("activateVolumeWithOptions:replyHandler:")]
		void Activate (FSTaskOptions options, FSVolumeHandlerActivateHandler reply);

		[Abstract]
		[Export ("deactivateVolumeWithOptions:replyHandler:")]
		void Deactivate (FSDeactivateOptions options, FSVolumeHandlerDeactivateHandler reply);

		[Abstract]
		[Export ("mountWithOptions:replyHandler:")]
		new void Mount (FSTaskOptions options, FSVolumeOperationsMountHandler reply);

		[Abstract]
		[Export ("unmountWithReplyHandler:")]
		new void Unmount (Action reply);

		[Abstract]
		[Export ("synchronizeWithFlags:replyHandler:")]
		new void Synchronize (FSSyncFlags flags, FSVolumeOperationsSynchronizeHandler reply);

		[Abstract]
		[Export ("lookupItemNamed:inDirectory:context:replyHandler:")]
		void LookupItem (FSFileName name, FSItem directory, FSContext context, FSVolumeHandlerLookupItemHandler reply);

		[Abstract]
		[Export ("reclaimItem:replyHandler:")]
		new void Reclaim (FSItem item, FSVolumeOperationsReclaimHandler reply);

		[Abstract]
		[Export ("createItemNamed:type:inDirectory:attributes:context:replyHandler:")]
		void CreateItem (FSFileName name, FSItemType type, FSItem directory, FSItemSetAttributesRequest newAttributes, FSContext context, FSVolumeHandlerCreateItemHandler reply);

		[Abstract]
		[Export ("createSymbolicLinkNamed:inDirectory:attributes:linkContents:context:replyHandler:")]
		void CreateSymbolicLink (FSFileName name, FSItem directory, FSItemSetAttributesRequest newAttributes, FSFileName contents, FSContext context, FSVolumeHandlerCreateSymlinkHandler reply);

		[Abstract]
		[Export ("createLinkToItem:named:inDirectory:context:replyHandler:")]
		void CreateLink (FSItem item, FSFileName name, FSItem directory, FSContext context, FSVolumeHandlerCreateLinkHandler reply);

		[Abstract]
		[Export ("renameItem:inDirectory:named:toNewName:inDirectory:overItem:context:replyHandler:")]
		void RenameItem (FSItem item, FSItem sourceDirectory, FSFileName sourceName, FSFileName destinationName, FSItem destinationDirectory, [NullAllowed] FSItem overItem, FSContext context, FSVolumeHandlerRenameItemHandler reply);

		/// <summary>Gets the rename flags that this volume supports.</summary>
		/// <remarks>Implement this property together with the flag-aware rename method. FSKit rejects unsupported flags and assumes no flags are supported if this property is not implemented. FSKit reads this value after the file system replies to the load-resource request; subsequent changes have no effect.</remarks>
		[Mac (27, 3)]
		[Export ("supportedRenameFlags")]
		FSRenameFlags SupportedRenameFlags { get; }

		/// <summary>Renames an item while atomically honoring the requested flags.</summary>
		/// <param name="item">The item to rename.</param>
		/// <param name="sourceDirectory">The directory that currently contains the item.</param>
		/// <param name="sourceName">The item's current name.</param>
		/// <param name="destinationName">The item's new name.</param>
		/// <param name="destinationDirectory">The directory that will contain the renamed item.</param>
		/// <param name="overItem">The existing destination item, or <see langword="null" /> if none exists.</param>
		/// <param name="flags">The requested rename flags, restricted to those supported by the volume.</param>
		/// <param name="context">The context for the operation.</param>
		/// <param name="reply">The callback that receives the rename result or an error.</param>
		/// <remarks>When implemented, this method handles every rename, including plain renames with <see cref="FSRenameFlags.None" />.</remarks>
		[Mac (27, 3)]
		[Export ("renameItem:inDirectory:named:toNewName:inDirectory:overItem:flags:context:replyHandler:")]
		void RenameItem (FSItem item, FSItem sourceDirectory, FSFileName sourceName, FSFileName destinationName, FSItem destinationDirectory, [NullAllowed] FSItem overItem, FSRenameFlags flags, FSContext context, FSVolumeHandlerRenameItemHandler reply);

		[Abstract]
		[Export ("removeItem:named:fromDirectory:context:replyHandler:")]
		void RemoveItem (FSItem item, FSFileName name, FSItem directory, FSContext context, FSVolumeHandlerRemoveItemHandler reply);

		[Abstract]
		[Export ("getAttributes:ofItem:context:replyHandler:")]
		void GetAttributes (FSItemGetAttributesRequest desiredAttributes, FSItem item, FSContext context, FSVolumeHandlerGetAttributesHandler reply);

		[Abstract]
		[Export ("setAttributes:onItem:context:replyHandler:")]
		void SetAttributes (FSItemSetAttributesRequest newAttributes, FSItem item, FSContext context, FSVolumeHandlerSetAttributesHandler reply);

		[Abstract]
		[Export ("enumerateDirectory:startingAtCookie:verifier:providingAttributes:usingPacker:context:replyHandler:")]
		void EnumerateDirectory (FSItem directory, FSDirectoryCookie startingAt, FSDirectoryVerifier verifier, [NullAllowed] FSItemGetAttributesRequest attributes, FSDirectoryEntryPacker packer, FSContext context, FSVolumeHandlerEnumerateDirectoryHandler reply);

		[Abstract]
		[Export ("readSymbolicLink:context:replyHandler:")]
		void ReadSymbolicLink (FSItem item, FSContext context, FSVolumeHandlerReadSymbolicLinkHandler reply);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeXattrHandlerGetHandler ([NullAllowed] FSGetXattrResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeXattrHandlerSetHandler ([NullAllowed] FSSetXattrResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeXattrHandlerListHandler ([NullAllowed] FSListXattrsResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumeXattrHandler {
		[Export ("xattrOperationsInhibited")]
		bool XattrOperationsInhibited { get; }

		[return: NullAllowed]
		[Export ("supportedXattrNamesForItem:")]
		FSFileName [] GetSupportedXattrNames (FSItem item);

		[Abstract]
		[Export ("getXattrNamed:ofItem:context:replyHandler:")]
		void GetXattr (FSFileName name, FSItem item, FSContext context, FSVolumeXattrHandlerGetHandler reply);

		[Abstract]
		[Export ("setXattrNamed:toData:onItem:policy:context:replyHandler:")]
		void SetXattr (FSFileName name, [NullAllowed] NSData value, FSItem item, FSSetXattrPolicy policy, FSContext context, FSVolumeXattrHandlerSetHandler reply);

		[Abstract]
		[Export ("listXattrsOfItem:context:replyHandler:")]
		void ListXattrs (FSItem item, FSContext context, FSVolumeXattrHandlerListHandler reply);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeOpenCloseHandlerReplyHandler ([NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumeOpenCloseHandler {
		[Export ("openCloseInhibited")]
		bool IsOpenCloseInhibited { [Bind ("isOpenCloseInhibited")] get; }

		[Abstract]
		[Export ("openItem:withModes:context:replyHandler:")]
		void OpenItem (FSItem item, FSVolumeOpenModes mode, FSContext context, FSVolumeOpenCloseHandlerReplyHandler reply);

		[Abstract]
		[Export ("closeItem:keepingModes:context:replyHandler:")]
		void CloseItem (FSItem item, FSVolumeOpenModes mode, FSContext context, FSVolumeOpenCloseHandlerReplyHandler reply);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeReadWriteHandlerReadHandler ([NullAllowed] FSReadFileResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeReadWriteHandlerWriteHandler ([NullAllowed] FSWriteFileResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumeReadWriteHandler {
		[Abstract]
		[Export ("readFromFile:offset:length:intoBuffer:replyHandler:")]
		void Read (FSItem item, long offset, nuint length, FSMutableFileDataBuffer buffer, FSVolumeReadWriteHandlerReadHandler reply);

		[Abstract]
		[Export ("writeContents:toFile:atOffset:replyHandler:")]
		void Write (NSData contents, FSItem item, long offset, FSVolumeReadWriteHandlerWriteHandler reply);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeAccessCheckHandlerCheckAccessHandler ([NullAllowed] FSCheckAccessResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumeAccessCheckHandler {
		[Export ("accessCheckInhibited")]
		bool IsAccessCheckInhibited { [Bind ("isAccessCheckInhibited")] get; }

		[Abstract]
		[Export ("checkAccessToItem:requestedAccess:context:replyHandler:")]
		void RequestedAccess (FSItem item, FSAccessMask access, FSContext context, FSVolumeAccessCheckHandlerCheckAccessHandler reply);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeRenameHandlerSetVolumeNameHandler ([NullAllowed] FSVolumeRenameResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumeRenameHandler {
		[Export ("volumeRenameInhibited")]
		bool IsVolumeRenameInhibited { [Bind ("isVolumeRenameInhibited")] get; }

		[Abstract]
		[Export ("setVolumeName:context:replyHandler:")]
		void SetVolumeName (FSFileName name, FSContext context, FSVolumeRenameHandlerSetVolumeNameHandler reply);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumePreallocateHandlerPreallocateSpaceHandler ([NullAllowed] FSPreallocateResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumePreallocateHandler {
		[Export ("preallocateInhibited")]
		bool IsPreallocateInhibited { [Bind ("isPreallocateInhibited")] get; }

		[Abstract]
		[Export ("preallocateSpaceForItem:atOffset:length:flags:context:replyHandler:")]
		void PreallocateSpace (FSItem item, long offset, nuint length, FSPreallocateFlags flags, FSContext context, FSVolumePreallocateHandlerPreallocateSpaceHandler reply);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeItemDeactivationHandlerDeactivateItemHandler ([NullAllowed] FSDeactivateItemResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumeItemDeactivationHandler {
		[Abstract]
		[Export ("itemDeactivationPolicy")]
		FSItemDeactivationOptions ItemDeactivationPolicy { get; }

		[Abstract]
		[Export ("deactivateItem:context:replyHandler:")]
		void DeactivateItem (FSItem item, FSContext context, FSVolumeItemDeactivationHandlerDeactivateItemHandler reply);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeSeekRegionHandlerSeekHandler ([NullAllowed] FSSeekRegionResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumeSeekRegionHandler {
		[Export ("seekRegionInhibited")]
		bool IsSeekRegionInhibited { [Bind ("isSeekRegionInhibited")] get; }

		[Abstract]
		[Export ("seekWithinItem:fromOffset:region:context:replyHandler:")]
		void Seek (FSItem item, long offset, FSSeekRegion region, FSContext context, FSVolumeSeekRegionHandlerSeekHandler reply);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeDataCacheHandlerOpenItemHandler ([NullAllowed] FSOpenItemResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeDataCacheHandlerUpgradeItemHandler ([NullAllowed] FSUpgradeItemResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumeDataCacheHandler {
		[Export ("dataCacheInhibited")]
		bool IsDataCacheInhibited { [Bind ("isDataCacheInhibited")] get; }

		[Abstract]
		[Export ("openItem:modes:cacheMode:context:replyHandler:")]
		void OpenItem (FSItem item, FSVolumeOpenModes modes, FSDataCacheMode cacheMode, FSContext context, FSVolumeDataCacheHandlerOpenItemHandler reply);

		[Abstract]
		[Export ("closeItem:context:replyHandler:")]
		void CloseItem (FSItem item, FSContext context, Action reply);

		[Abstract]
		[Export ("upgradeItem:cacheMode:context:replyHandler:")]
		void UpgradeItem (FSItem item, FSDataCacheMode cacheMode, FSContext context, FSVolumeDataCacheHandlerUpgradeItemHandler reply);
	}

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeKernelOffloadedIoHandlerBlockmapFileHandler ([NullAllowed] FSBlockmapResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeKernelOffloadedIoHandlerCompleteIoHandler ([NullAllowed] FSCompleteIoResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeKernelOffloadedIoHandlerCreateFileHandler ([NullAllowed] FSCreateFileKoioResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeKernelOffloadedIoHandlerLookupItemHandler ([NullAllowed] FSLookupItemKoioResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	delegate void FSVolumeKernelOffloadedIoHandlerPreallocateSpaceHandler ([NullAllowed] FSPreallocateKoioResult result, [NullAllowed] NSError error);

#if !STABLE_FSKIT
	[Experimental ("APL0002")]
#endif
	[Mac (27, 0)]
	[Protocol (Name = "FSVolumeKernelOffloadedIOHandler", BackwardsCompatibleCodeGeneration = false)]
	interface FSVolumeKernelOffloadedIoHandler {
		[Abstract]
		[Export ("blockmapFile:offset:length:flags:operationID:packer:replyHandler:")]
		void BlockmapFile (FSItem item, long offset, nuint length, FSBlockmapFlags flags, FSOperationId operationId, FSExtentPacker packer, FSVolumeKernelOffloadedIoHandlerBlockmapFileHandler reply);

		// The header marks 'status' non-null, but its documentation says it is null when no error occurred.
		[Abstract]
		[Export ("completeIOForFile:offset:length:status:flags:operationID:replyHandler:")]
		void CompleteIo (FSItem item, long offset, nuint length, [NullAllowed] NSError status, FSCompleteIoFlags flags, FSOperationId operationId, FSVolumeKernelOffloadedIoHandlerCompleteIoHandler reply);

		[Abstract]
		[Export ("createFileNamed:inDirectory:attributes:packer:context:replyHandler:")]
		void CreateFile (FSFileName name, FSItem directory, FSItemSetAttributesRequest newAttributes, FSExtentPacker packer, FSContext context, FSVolumeKernelOffloadedIoHandlerCreateFileHandler reply);

		[Abstract]
		[Export ("lookupItemNamed:inDirectory:packer:context:replyHandler:")]
		void LookupItem (FSFileName name, FSItem directory, FSExtentPacker packer, FSContext context, FSVolumeKernelOffloadedIoHandlerLookupItemHandler reply);

		[Export ("preallocateSpaceForFile:atOffset:length:flags:packer:context:replyHandler:")]
		void PreallocateSpace (FSItem file, long offset, nuint length, FSPreallocateFlags flags, FSExtentPacker packer, FSContext context, FSVolumeKernelOffloadedIoHandlerPreallocateSpaceHandler reply);
	}
}
