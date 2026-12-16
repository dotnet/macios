// 
// Authors: Mono Team
//          Rolf Bjarne Kvinge <rolf@xamarin.com>
//     
// Copyright 2010 Novell, Inc
// Copyright 2011 - 2014, 2016 Xamarin Inc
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

using System.ComponentModel;

namespace CoreText {

	/// <summary>An enumeration whose values specify errors relating to operations on <see cref="CoreText.CTFontManager" />.</summary>
	[Native]
	[ErrorDomain ("kCTFontManagerErrorDomain")]
	// defined as CFIndex (signed long [long] = nint) - /System/Library/Frameworks/CoreText.framework/Headers/CTFontManagerError.h
	public enum CTFontManagerError : long {
		/// <summary>No error.</summary>
		None = 0,
		/// <summary>The font file was not found.</summary>
		FileNotFound = 101,
#if !XAMCORE_5_0
		/// <summary>An obsolete, misspelled alias for <see cref="FileNotFound" />.</summary>
		[Obsolete ("Use 'FileNotFound' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		FileNotFount = FileNotFound,
#endif
		/// <summary>The file can't be accessed because of insufficient permissions.</summary>
		InsufficientPermissions = 102,
		/// <summary>The file isn't in a recognized or supported font file format.</summary>
		UnrecognizedFormat = 103,
		/// <summary>The file contains invalid font data that could cause system problems.</summary>
		InvalidFontData = 104,
		/// <summary>The file is already registered in the specified scope.</summary>
		AlreadyRegistered = 105,
		/// <summary>The operation failed because of a system limitation.</summary>
		ExceededResourceLimit = 106,
		/// <summary>The font asset couldn't be found.</summary>
		AssetNotFound = 107,
		/// <summary>The file isn't registered in the specified scope.</summary>
		NotRegistered = 201,
		/// <summary>The font file is in use and can't be unregistered.</summary>
		InUse = 202,
		/// <summary>The file is required by the system and can't be unregistered.</summary>
		SystemRequired = 203,
		/// <summary>The file couldn't be processed because of an unexpected font provider error.</summary>
		RegistrationFailed = 301,
		/// <summary>The file couldn't be processed because the provider doesn't have a required entitlement.</summary>
		MissingEntitlement = 302,
		/// <summary>The font descriptor doesn't have enough information to specify a font file.</summary>
		InsufficientInfo = 303,
		/// <summary>The user cancelled the operation.</summary>
		CancelledByUser = 304,
		/// <summary>The file couldn't be registered because a font with the same name is already registered.</summary>
		DuplicatedName = 305,
		/// <summary>The file isn't in an allowed location. It must be either in the app bundle or an on-demand resource.</summary>
		InvalidFilePath = 306,
		/// <summary>The specified scope isn't supported.</summary>
		UnsupportedScope = 307,
	}
}
