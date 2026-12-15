//
// Copyright 2011, Novell, Inc.
// Copyright 2011, Regan Sarwas
//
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
//

//
// Enums.cs: Enums for ImageKit
//

#nullable enable

namespace ImageKit {

	/// <summary>Enumerates the ways an <see cref="ImageKit.IKCameraDeviceView" /> can display the camera contents.</summary>
	[Native]
	public enum IKCameraDeviceViewDisplayMode : long {
		/// <summary>No display mode.</summary>
		None = -1,
		/// <summary>The contents are shown in a table.</summary>
		Table = 0,
		/// <summary>The contents are shown as icons.</summary>
		Icon = 1,
	};

	/// <summary>Enumerates the ways an <see cref="ImageKit.IKCameraDeviceView" /> can transfer images from the camera.</summary>
	[Native]
	public enum IKCameraDeviceViewTransferMode : long {
		/// <summary>Images are downloaded to files.</summary>
		File = 0,
		/// <summary>Images are downloaded into memory.</summary>
		Memory = 1,
	};

	/// <summary>Enumerates the ways an <see cref="ImageKit.IKDeviceBrowserView" /> can display devices.</summary>
	[Native]
	public enum IKDeviceBrowserViewDisplayMode : long {
		/// <summary>Devices are shown in a table.</summary>
		Table = 0,
		/// <summary>Devices are shown in an outline.</summary>
		Outline = 1,
		/// <summary>Devices are shown as icons.</summary>
		Icon = 2,
	};

	// Untyped enum in ObjC
	/// <summary>Enumerates the states of the image in an <see cref="ImageKit.IKImageBrowserCell" />.</summary>
	public enum IKImageBrowserCellState : int {
		/// <summary>The cell doesn't have a thumbnail yet.</summary>
		NoImage = 0,
		/// <summary>The cell's thumbnail is invalid.</summary>
		Invalid = 1,
		/// <summary>The cell's thumbnail is ready to be displayed.</summary>
		Ready = 2,
	};

	/// <summary>Enumerates the appearance styles of the cells in an <see cref="ImageKit.IKImageBrowserView" />.</summary>
	[Flags]
	[Native]
	public enum IKCellsStyle : ulong {
		/// <summary>The cells have no special style.</summary>
		None = 0,
		/// <summary>The cells have a shadow.</summary>
		Shadowed = 1 << 0,
		/// <summary>The cells have an outline.</summary>
		Outlined = 1 << 1,
		/// <summary>The cells show a title.</summary>
		Titled = 1 << 2,
		/// <summary>The cells show a subtitle.</summary>
		Subtitled = 1 << 3,
	};

	//used as a value for the IKImageBrowserGroupStyleKey in the NSDictionary that defines a group in IKImageBrowserView
	/// <summary>Enumerates the styles of a group in an <see cref="ImageKit.IKImageBrowserView" />.</summary>
	[Native]
	public enum IKGroupStyle : long {
		/// <summary>The group is shown with a bezel.</summary>
		Bezel = 0,
		/// <summary>The group is shown with a disclosure triangle, so it can be collapsed and expanded.</summary>
		Disclosure = 1,
	};

	// Untyped enum in ObjC
	/// <summary>Enumerates where a drop happens in an <see cref="ImageKit.IKImageBrowserView" />.</summary>
	public enum IKImageBrowserDropOperation : int {
		/// <summary>The drop is on the item at the drop index, or on the whole view if the drop index is -1.</summary>
		On = 0,
		/// <summary>The drop is before the item at the drop index, or after the last item if the drop index is the number of items.</summary>
		Before = 1,
	};

	/// <summary>Enumerates the ways an <see cref="ImageKit.IKScannerDeviceView" /> can transfer scanned images.</summary>
	[Native]
	public enum IKScannerDeviceViewTransferMode : long {
		/// <summary>Scanned images are saved to files.</summary>
		File = 0,
		/// <summary>Scanned images are kept in memory.</summary>
		Memory = 1,
	};

	/// <summary>Enumerates the ways an <see cref="ImageKit.IKScannerDeviceView" /> can display the scanner controls.</summary>
	[Native]
	public enum IKScannerDeviceViewDisplayMode : long {
		/// <summary>No display mode.</summary>
		None = -1,
		/// <summary>A simple set of scanner controls is shown.</summary>
		Simple = 0,
		/// <summary>An advanced set of scanner controls is shown.</summary>
		Advanced = 1,
	};

	/// <summary>Enumerates the window styles of an <see cref="ImageKit.IKFilterBrowserPanel" />.</summary>
	[Flags]
	public enum IKFilterBrowserPanelStyleMask : uint {
		/// <summary>The panel uses the normal window style.</summary>
		Normal = 0,
		/// <summary>The panel uses the textured window style.</summary>
		Textured = 1 << 8,
		// Other NSWindow Style Mask bit settings do not apply to this panel
	}
}
