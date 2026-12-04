// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using FSKit;

#pragma warning disable APL0002

namespace FSKitExtensionProject;

// The FSKitTestCase MSBuild property selects which file system classes are compiled. By default there's a single, valid file system class.

#if !NO_FILE_SYSTEM && !ABSTRACT_BASE && !MISSING_OPERATIONS
public class FileSystem : FileSystemBase {
}
#endif

#if MULTIPLE_FILE_SYSTEMS
public class SecondFileSystem : FileSystemBase {
}
#endif

#if ABSTRACT_BASE
public abstract class AbstractFileSystem : FileSystemBase {
}

public class ConcreteFileSystem : AbstractFileSystem {
}
#endif

#if MISSING_OPERATIONS
public class FileSystemWithoutOperations : FSUnaryFileSystem {
}
#endif

#if !NO_FILE_SYSTEM
public abstract class FileSystemBase : FSUnaryFileSystem, IFSUnaryFileSystemOperations {
	public void ProbeResource (FSResource resource, FSUnaryFileSystemOperationsProbeResourceResult replyHandler)
	{
		replyHandler (null, null);
	}

	public void LoadResource (FSResource resource, FSTaskOptions options, FSUnaryFileSystemOperationsLoadResourceResult replyHandler)
	{
		replyHandler (null, null);
	}

	public void UnloadResource (FSResource resource, FSTaskOptions options, FSUnaryFileSystemOperationsUnloadResourceResult reply)
	{
		reply (null);
	}
}
#endif
