// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;
using Microsoft.Win32.SafeHandles;

using Xamarin.Localization.MSBuild;
using Xamarin.Messaging.Build.Client;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	public class GetOwnedFiles : XamarinTask, ITaskCallback {
		public ITaskItem []? Files { get; set; }

		[Required]
		public ITaskItem [] Directories { get; set; } = [];

		[Output]
		public ITaskItem []? OwnedFiles { get; set; }

		public override bool Execute ()
		{
			if (ShouldExecuteRemotely ())
				return ExecuteRemotely ();

			return FilterFiles ();
		}

		protected bool FilterFiles ()
		{
			var ownedFiles = new List<ITaskItem> ();
			var directories = Directories.Select (directory => Path.GetFullPath (GetFullPath (directory.ItemSpec))).ToArray ();
			var inspectedPaths = new Dictionary<string, bool> (Path.DirectorySeparatorChar == '\\' ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
			foreach (var file in Files ?? []) {
				var path = Path.GetFullPath (GetFullPath (file.ItemSpec));
				if (directories.Any (directory => IsOwnedPath (Log, directory, path, allowSymlink: true, inspectedPaths: inspectedPaths))) {
					ownedFiles.Add (file);
				} else {
					Log.LogMessage (MessageImportance.Low, MSBStrings.SkippingUnownedFile, path);
				}
			}
			OwnedFiles = ownedFiles.ToArray ();
			return !Log.HasLoggedErrors;
		}

		internal static bool IsOwnedPath (TaskLoggingHelper log, string directory, string path, bool allowSymlink = false, Dictionary<string, bool>? inspectedPaths = null)
		{
			var root = Path.GetFullPath (directory).TrimEnd (Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
			path = Path.GetFullPath (path).TrimEnd (Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			var comparison = Path.DirectorySeparatorChar == '\\' ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
			if (!path.StartsWith (root, comparison))
				return false;

			// Trust the project directory's ancestors, but inspect the output root itself
			// and every component below their nearest common ancestor.
			var current = root.TrimEnd (Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			if (current.Length == 0)
				current = Path.GetPathRoot (root);
			var projectDirectory = Path.GetFullPath (GetFullPath (".")).TrimEnd (Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			while (!string.Equals (current, projectDirectory, comparison) && !projectDirectory.StartsWith (current.TrimEnd (Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar, comparison)) {
				var parent = Path.GetDirectoryName (current);
				if (string.IsNullOrEmpty (parent))
					break;
				current = parent;
			}
			if (string.Equals (current.TrimEnd (Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar, root, comparison) && !CanInspectPath (log, current, inspectedPaths))
				return false;

			var prefix = current.TrimEnd (Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
			foreach (var component in path.Substring (prefix.Length).Split (Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)) {
				current = Path.Combine (current, component);
				if (allowSymlink && string.Equals (current, path, comparison))
					return true;
				if (!CanInspectPath (log, current, inspectedPaths))
					return false;
			}
			return true;
		}

		static bool CanInspectPath (TaskLoggingHelper log, string path, Dictionary<string, bool>? inspectedPaths)
		{
			if (inspectedPaths is not null && inspectedPaths.TryGetValue (path, out var safe))
				return safe;

			try {
				safe = !IsRedirectingLink (path, File.GetAttributes (path));
			} catch (FileNotFoundException) {
				return true;
			} catch (DirectoryNotFoundException) {
				return true;
			} catch (Exception ex) when (ex is UnauthorizedAccessException || ex is IOException || ex is Win32Exception) {
				log.LogMessage (MessageImportance.Low, MSBStrings.CleanupPathInspectionFailed, path, ex.Message);
				safe = false;
			}
			if (inspectedPaths is not null)
				inspectedPaths [path] = safe;
			return safe;
		}

		internal static bool IsRedirectingLink (string path, FileAttributes attributes)
		{
			if ((attributes & FileAttributes.ReparsePoint) == 0)
				return false;
			if (Path.DirectorySeparatorChar != '\\')
				return true;

			// Cloud placeholders are reparse points too. Only name-surrogate tags redirect paths.
			const uint shareReadWriteDelete = 7;
			const uint openExisting = 3;
			const uint openReparsePointWithBackupSemantics = 0x02200000;
			const int fileAttributeTagInfo = 9;
			const uint nameSurrogate = 0x20000000;
			using var handle = CreateFileW (path, 0, shareReadWriteDelete, IntPtr.Zero, openExisting, openReparsePointWithBackupSemantics, IntPtr.Zero);
			if (handle.IsInvalid || !GetFileInformationByHandleEx (handle, fileAttributeTagInfo, out var info, (uint) Marshal.SizeOf<FileAttributeTagInfo> ()))
				throw new Win32Exception (Marshal.GetLastWin32Error ());
			return (info.ReparseTag & nameSurrogate) != 0;
		}

		[StructLayout (LayoutKind.Sequential)]
		struct FileAttributeTagInfo {
			public uint FileAttributes;
			public uint ReparseTag;
		}

		[DllImport ("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		static extern SafeFileHandle CreateFileW (string path, uint access, uint share, IntPtr security, uint creation, uint flags, IntPtr template);

		[DllImport ("kernel32.dll", SetLastError = true)]
		[return: MarshalAs (UnmanagedType.Bool)]
		static extern bool GetFileInformationByHandleEx (SafeFileHandle handle, int informationClass, out FileAttributeTagInfo information, uint size);

		public bool ShouldCopyToBuildServer (ITaskItem item) => false;
		public bool ShouldCreateOutputFile (ITaskItem item) => false;
		public IEnumerable<ITaskItem> GetAdditionalItemsToBeCopied () => Enumerable.Empty<ITaskItem> ();
	}
}
