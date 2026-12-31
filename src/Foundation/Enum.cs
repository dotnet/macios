//
// Enums.cs: enumeration definitions for Foundation
//
// Copyright 2009-2010, Novell, Inc.
// Copyright 2011, 2012 Xamarin Inc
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

namespace Foundation {

	/// <summary>Encodings supported by NSString.Encode.</summary>
	/// <remarks>The encodings supported by NSData and NSString.</remarks>
	[Native]
	public enum NSStringEncoding : ulong {
		/// <summary>ASCII encoding contains, 7-bit of information stored in 8 bits.</summary>
		ASCIIStringEncoding = 1,
		/// <summary>The 8-bit NeXTSTEP encoding, an ASCII superset with additional characters.</summary>
		NEXTSTEP = 2,
		/// <summary>The 8-bit EUC encoding for Japanese text.</summary>
		JapaneseEUC = 3,
		/// <summary>8-bit based variable-length character encoding for Unicode. </summary>
		UTF8 = 4,
		/// <summary>8-bit ISO/IEC 8859-1, also knows as Latin1 encoding.</summary>
		ISOLatin1 = 5,
		/// <summary>The 8-bit Adobe Symbol encoding, which maps characters to symbols such as Greek letters and mathematical operators.</summary>
		Symbol = 6,
		/// <summary>A 7-bit ASCII encoding that represents non-ASCII characters with backslash escape sequences, so no information is lost.</summary>
		NonLossyASCII = 7,
		/// <summary>The 8-bit Shift JIS encoding for Japanese text.</summary>
		ShiftJIS = 8,
		/// <summary>8-bit ISO/IEC 8859-2, also knows as Latin2 encoding.</summary>
		ISOLatin2 = 9,
		/// <summary>The UTF-16 encoding. When decoding, a byte order mark determines the byte order; without one, big-endian byte order is assumed.</summary>
		Unicode = 10,
		/// <summary>The Windows code page 1251 encoding for Cyrillic text.</summary>
		WindowsCP1251 = 11,
		/// <summary>The Windows code page 1252 encoding for Western European text (WinLatin1).</summary>
		WindowsCP1252 = 12,
		/// <summary>The Windows code page 1253 encoding for Greek text.</summary>
		WindowsCP1253 = 13,
		/// <summary>The Windows code page 1254 encoding for Turkish text.</summary>
		WindowsCP1254 = 14,
		/// <summary>The Windows code page 1250 encoding for Central European text (WinLatin2).</summary>
		WindowsCP1250 = 15,
		/// <summary>The ISO 2022 encoding for Japanese text, commonly used in email.</summary>
		ISO2022JP = 21,
		/// <summary>The classic Mac OS Roman encoding.</summary>
		MacOSRoman = 30,
		/// <summary>16 bit-based variable length encoding, blocks are interpreted as big endian.</summary>
		UTF16BigEndian = 0x90000100,
		/// <summary>16 bit-based variable length encoding, blocks are interpreted as litle endian. </summary>
		UTF16LittleEndian = 0x94000100,
		/// <summary>32-bit unicode encoding.</summary>
		UTF32 = 0x8c000100,
		/// <summary>32 bit encoding, blocks are interpreted as big endian.</summary>
		UTF32BigEndian = 0x98000100,
		/// <summary>32 bit encoding, blocks are interpreted as little endian.</summary>
		UTF32LittleEndian = 0x9c000100,
	};

	/// <summary>An enumeration of options available to NSString search and comparison methods.</summary>
	[Native]
	public enum NSStringCompareOptions : ulong {
		/// <summary>Ignores differences in case.</summary>
		CaseInsensitiveSearch = 1,
		/// <summary>Compares strings character by character, without treating composed character sequences as equivalent.</summary>
		LiteralSearch = 2,
		/// <summary>Searches from the end of the string instead of the start.</summary>
		BackwardsSearch = 4,
		/// <summary>Matches only at the start of the string, or at the end when combined with <see cref="BackwardsSearch" />.</summary>
		AnchoredSearch = 8,
		/// <summary>Compares numbers in strings by their numeric value, so "Foo2.txt" sorts before "Foo25.txt". This option applies only to comparisons, not to searches.</summary>
		NumericSearch = 64,
		/// <summary>Ignores diacritic marks, so "ö" matches "o".</summary>
		DiacriticInsensitiveSearch = 128,
		/// <summary>Ignores differences between full-width and half-width forms of the same character.</summary>
		WidthInsensitiveSearch = 256,
		/// <summary>Forces an ordered result when strings are equivalent but not identical, for example when they differ only in case, so the ordering is reproducible.</summary>
		ForcedOrderingSearch = 512,
		/// <summary>Treats the search string as an ICU-compatible regular expression. The only other options that can be combined with this one are <see cref="CaseInsensitiveSearch" /> and <see cref="AnchoredSearch" />.</summary>
		RegularExpressionSearch = 1024,
	}

	/// <summary>Determines how credentials are persisted.</summary>
	[Native]
	public enum NSUrlCredentialPersistence : ulong {
		/// <summary>Not persisted.</summary>
		None,
		/// <summary>Persisted for the session.</summary>
		ForSession,
		/// <summary>Permanently.</summary>
		Permanent,
		/// <summary>Stores the credential permanently and synchronizes it to the user's other devices through iCloud.</summary>
		Synchronizable,
	}

	/// <summary>Specifies a processor architecture supported by a bundle's executable.</summary>
	public enum NSBundleExecutableArchitecture {
		/// <summary>32-bit Intel (x86).</summary>
		I386 = 0x00000007,
		/// <summary>32-bit PowerPC.</summary>
		PPC = 0x00000012,
		/// <summary>64-bit Intel (x86-64).</summary>
		X86_64 = 0x01000007,
		/// <summary>64-bit PowerPC.</summary>
		PPC64 = 0x01000012,
		/// <summary>64-bit ARM, as used by Apple silicon.</summary>
		ARM64 = 0x0100000c,
	}

	/// <summary>Comparison result in the Foundation Framework.</summary>
	[Native]
	public enum NSComparisonResult : long {
		/// <summary>The left operand is smaller than the right operand.</summary>
		Ascending = -1,
		/// <summary>The two operands are equal.</summary>
		Same,
		/// <summary>The left operand is larger than the right operand.</summary>
		Descending,
	}

	/// <summary>NSUrlRequest caching policy.</summary>
	[Native]
	public enum NSUrlRequestCachePolicy : ulong {
		/// <summary>Uses the caching logic defined by the protocol implementation. This is the default policy.</summary>
		UseProtocolCachePolicy = 0,
		/// <summary>Loads the data from the original source, ignoring any locally cached data.</summary>
		ReloadIgnoringLocalCacheData = 1,
		/// <summary>Ignores locally cached data and asks proxies and other intermediaries to ignore their caches, as far as the protocol allows.</summary>
		ReloadIgnoringLocalAndRemoteCacheData = 4, // Unimplemented
		/// <summary>An older name for <see cref="ReloadIgnoringLocalCacheData" />.</summary>
		ReloadIgnoringCacheData = ReloadIgnoringLocalCacheData,

		/// <summary>Uses cached data regardless of its age or expiration date, and loads from the original source only if there is no cached data.</summary>
		ReturnCacheDataElseLoad = 2,
		/// <summary>Uses cached data regardless of its age or expiration date, and fails if there is no cached data instead of loading from the original source.</summary>
		ReturnCacheDataDoNotLoad = 3,

		/// <summary>Uses cached data only if the original source confirms that it is still valid, and loads the data otherwise.</summary>
		ReloadRevalidatingCacheData = 5, // Unimplemented
	}

	/// <summary>An enumeration of values representing valid caching strategies for use with NSUrls.</summary>
	[Native]
	public enum NSUrlCacheStoragePolicy : ulong {
		/// <summary>The response may be stored in the URL cache, both in memory and on disk.</summary>
		Allowed,
		/// <summary>The response may be stored in the URL cache, but only in memory.</summary>
		AllowedInMemoryOnly,
		/// <summary>The response must not be stored in the URL cache.</summary>
		NotAllowed,
	}

	/// <summary>The current status of an NSStream.</summary>
	[Native]
	public enum NSStreamStatus : ulong {
		/// <summary>The stream is not yet open.</summary>
		NotOpen = 0,
		/// <summary>The stream is in the opening state.</summary>
		Opening = 1,
		/// <summary>The stream has been opened.</summary>
		Open = 2,
		/// <summary>The stream is reading.</summary>
		Reading = 3,
		/// <summary>The stream is writing.</summary>
		Writing = 4,
		/// <summary>At the end.</summary>
		AtEnd = 5,
		/// <summary>The stream is closed.</summary>
		Closed = 6,
		/// <summary>Error</summary>
		Error = 7,
	}

	/// <summary>Specifies the format of a serialized property list.</summary>
	[Native]
	public enum NSPropertyListFormat : ulong {
		/// <summary>Store in the old OpenStep format.</summary>
		OpenStep = 1,
		/// <summary>Store in XML format.</summary>
		Xml = 100,
		/// <summary>Store in the binary file format.</summary>
		Binary = 200,
	}

	/// <summary>An enumeration of values specifying mutability options for property lists.</summary>
	[Native]
	public enum NSPropertyListMutabilityOptions : ulong {
		/// <summary>Returns immutable containers and values.</summary>
		Immutable = 0,
		/// <summary>Returns mutable arrays and dictionaries, but immutable leaf values.</summary>
		MutableContainers = 1,
		/// <summary>Returns mutable arrays and dictionaries, as well as mutable leaf values such as strings and data.</summary>
		MutableContainersAndLeaves = 2,
	}

	// Should mirror NSPropertyListMutabilityOptions
	/// <summary>Specifies options for writing a property list with <see cref="NSPropertyListSerialization" />. Property list writing does not currently use any options.</summary>
	[Native]
	public enum NSPropertyListWriteOptions : ulong {
		/// <summary>No options. This is the value to use, since property list writing does not currently use any options.</summary>
		Immutable = 0,
		/// <summary>Not used when writing property lists.</summary>
		MutableContainers = 1,
		/// <summary>Not used when writing property lists.</summary>
		MutableContainersAndLeaves = 2,
	}

	/// <summary>Specifies the mutability of the objects created when reading a property list with <see cref="NSPropertyListSerialization" />.</summary>
	[Native]
	public enum NSPropertyListReadOptions : ulong {
		/// <summary>Returns immutable containers and values.</summary>
		Immutable = 0,
		/// <summary>Returns mutable arrays and dictionaries, but immutable leaf values.</summary>
		MutableContainers = 1,
		/// <summary>Returns mutable arrays and dictionaries, as well as mutable leaf values such as strings and data.</summary>
		MutableContainersAndLeaves = 2,
	}

	/// <summary>A flagging enumeration whose values specify options in calls to <see cref="Foundation.NSMachPort.FromMachPort(System.UInt32,Foundation.NSMachPortRights)" />.</summary>
	[NativeName ("NSMachPortOptions")]
	[Native]
	[Flags]
	public enum NSMachPortRights : ulong {
		/// <summary>Does not deallocate any Mach port rights when the port is invalidated.</summary>
		None = 0,
		/// <summary>Deallocates the send right when the port is invalidated.</summary>
		SendRight = (1 << 0),
		/// <summary>Deallocates the receive right when the port is invalidated.</summary>
		ReceiveRight = (1 << 1),
	}

	/// <summary>Enumerates errors that can occur when publishing, resolving, or browsing for network services.</summary>
	[NativeName ("NSNetServicesError")]
	[Native]
	public enum NSNetServicesStatus : long {
		/// <summary>An unknown error occurred while publishing or resolving a service.</summary>
		UnknownError = -72000,
		/// <summary>A service with the same domain, type, and name is already published.</summary>
		CollisionError = -72001,
		/// <summary>The service could not be found when resolving it.</summary>
		NotFoundError = -72002,
		/// <summary>A publication, resolution, or search request conflicts with work already in progress or with a service that is already published.</summary>
		ActivityInProgress = -72003,
		/// <summary>A required argument was missing when initializing the service.</summary>
		BadArgumentError = -72004,
		/// <summary>The service or service browser operation was canceled.</summary>
		CancelledError = -72005,
		/// <summary>An invalid argument was supplied when initializing a service or starting a search.</summary>
		InvalidError = -72006,
		/// <summary>The service could not be resolved before the timeout expired.</summary>
		TimeoutError = -72007,
		/// <summary>The app is missing configuration required for local network access in its <c>Info.plist</c>.</summary>
		MissingRequiredConfigurationError = -72008,
	}

	/// <summary>NSNetService options.</summary>
	[Flags]
	[Native]
	public enum NSNetServiceOptions : ulong {
		/// <summary>Does not automatically rename the service if its name conflicts with another service on the network; publishing fails instead.</summary>
		NoAutoRename = 1 << 0,
		/// <summary>Creates a TCP listener on the published port and accepts incoming connections for the service.</summary>
		ListenForConnections = 1 << 1,
	}

	/// <summary>An enumeration of values that specify different date-format styles.</summary>
	[Native]
	public enum NSDateFormatterStyle : ulong {
		/// <summary>Does not include the date or time component.</summary>
		None,
		/// <summary>A short style, typically numeric only, such as "11/23/37" or "3:30 PM" in US English.</summary>
		Short,
		/// <summary>A medium style, typically with abbreviated text, such as "Nov 23, 1937" or "3:30:32 PM" in US English.</summary>
		Medium,
		/// <summary>A long style, typically with full text, such as "November 23, 1937" or "3:30:32 PM PST" in US English.</summary>
		Long,
		/// <summary>A full style with all details, such as "Tuesday, November 23, 1937" or "3:30:42 PM Pacific Standard Time" in US English.</summary>
		Full,
	}

	/// <summary>Specifies the compatibility behavior of an <see cref="NSDateFormatter" />.</summary>
	[Native]
	public enum NSDateFormatterBehavior : ulong {
		/// <summary>Uses the default date formatter behavior.</summary>
		Default = 0,
		/// <summary>Uses the legacy date formatter behavior from Mac OS X 10.0.</summary>
		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		Mode_10_0 = 1000,
		/// <summary>Uses the Unicode date formatting behavior introduced in Mac OS X 10.4.</summary>
		Mode_10_4 = 1040,
	}

	/// <summary>An enumeration whose values specify valid strategies for accepting <see cref="Foundation.NSHttpCookie" />s.</summary>
	[Native]
	public enum NSHttpCookieAcceptPolicy : ulong {
		/// <summary>Accepts all cookies.</summary>
		Always,
		/// <summary>Rejects all cookies.</summary>
		Never,
		/// <summary>Accepts cookies only from the main document's domain.</summary>
		OnlyFromMainDocumentDomain,
	}

	/// <summary>Specifies the date components to use in calendar calculations.</summary>
	[Flags]
	[Native]
	public enum NSCalendarUnit : ulong {
		/// <summary>The era in the calendar, such as CE in the Gregorian calendar.</summary>
		Era = 2,
		/// <summary>The calendar year, which may differ from the year used for week numbering.</summary>
		Year = 4,
		/// <summary>The month within the year.</summary>
		Month = 8,
		/// <summary>The day within the month.</summary>
		Day = 16,
		/// <summary>The hour within the day.</summary>
		Hour = 32,
		/// <summary>The minute within the hour.</summary>
		Minute = 64,
		/// <summary>The second within the minute.</summary>
		Second = 128,
		/// <summary>The legacy week component. Use <see cref="WeekOfMonth" /> or <see cref="WeekOfYear" /> instead.</summary>
		[Deprecated (PlatformName.MacOSX, 10, 10)]
		[Deprecated (PlatformName.iOS, 8, 0)]
		[Deprecated (PlatformName.TvOS, 9, 0)]
		[Deprecated (PlatformName.MacCatalyst, 13, 1)]
		Week = 256,
		/// <summary>The day of the week.</summary>
		Weekday = 512,
		/// <summary>The occurrence of a weekday within its month, such as the second Tuesday.</summary>
		WeekdayOrdinal = 1024,
		/// <summary>The quarter within the year.</summary>
		Quarter = 2048,

		/// <summary>The week number within the month.</summary>
		WeekOfMonth = (1 << 12),
		/// <summary>The week number within the week-numbering year.</summary>
		WeekOfYear = (1 << 13),
		/// <summary>The year used for week numbering. It can differ from the calendar year near the start or end of the year.</summary>
		YearForWeakOfYear = (1 << 14),

		/// <summary>The nanosecond component of the time.</summary>
		Nanosecond = (1 << 15),
		/// <summary>The day number within the year, starting at 1.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		DayOfYear = (1 << 16),

		/// <summary>The calendar associated with the date components.</summary>
		Calendar = (1 << 20),
		/// <summary>The time zone associated with the date components.</summary>
		TimeZone = (1 << 21),

		/// <summary>Whether the month is a leap month in calendars that insert an extra month.</summary>
		[TV (26, 0), Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0)]
		IsLeapMonth = (1 << 30),

		/// <summary>Whether the calendar date is a repeated day.</summary>
		[TV (26, 0), Mac (26, 0), iOS (26, 0), MacCatalyst (26, 0)]
		IsRepeatedDay = (1UL << 31),
	}

	/// <summary>Flags that determine how NSData loads files.</summary>
	/// <remarks>
	///       <para>
	/// 	By default NSData will loads the contents of the file in memory
	/// 	by allocating a block of memory and then reading the contents of
	/// 	the file into it.
	///       </para>
	///       <para>
	/// 	The Mapped and MappedAlways parameter instruct NSData to use
	/// 	the kernel's interface to map the file into the process
	/// 	address space.  This has a few advantages: instead of
	/// 	allocating read/write memory for the process, that becomes
	/// 	real memory usage, the mapped versions map the file into
	/// 	memory which means that the data is loaded on demand instead
	/// 	of being loaded upfront.  This also allows the kernel to
	/// 	discard the data loaded from memory when the system is running
	/// 	low on memory. 
	///       </para>
	///     </remarks>
	[Flags]
	[Native]
	public enum NSDataReadingOptions : ulong {
		/// <summary>Use the kernel's virtual memory map to load the file, if possible. If sucessful, this replaces read/write memory that can be very expensive with discardable memory that is backed by a file.</summary>
		Mapped = 1 << 0,
		/// <summary>Notify the kernel that it should not try to cache the contents of this file in its buffer cache.</summary>
		Uncached = 1 << 1,
		/// <summary>Force NSData to try to use the kernel's mapping support to load the file.   If sucessful, this replaces read/write memory that can be very expensive with discardable memory that is backed by a file.</summary>
		MappedAlways = 1 << 3,
	}

	/// <summary>Specifies how an <see cref="NSData" /> object writes data to a file, including the file's protection level.</summary>
	/// <remarks>Specify at most one file protection level. <see cref="FileProtectionMask" /> extracts the level; it is not a level you can set.</remarks>
	[Flags]
	[Native]
	public enum NSDataWritingOptions : ulong {
		/// <summary>Writes to an auxiliary file and replaces the destination only after the write succeeds.</summary>
		Atomic = 1,

		/// <summary>Fails if the destination file already exists. Do not combine this option with <see cref="Atomic" />.</summary>
		WithoutOverwriting = 2,
		/// <summary>Writes the file without a data protection class that restricts access.</summary>
		FileProtectionNone = 0x10000000,
		/// <summary>Protects the file so it can be accessed only while the device is unlocked.</summary>
		FileProtectionComplete = 0x20000000,
		/// <summary>A bit mask for extracting the file protection setting from the writing options.</summary>
		FileProtectionMask = 0xf0000000,
		/// <summary>A file that is already open stays accessible after the device locks. An existing file that is closed cannot be reopened until the device unlocks.</summary>
		FileProtectionCompleteUnlessOpen = 0x30000000,
		/// <summary>Protects the file until the first unlock after startup. It remains accessible when the device locks again.</summary>
		FileProtectionCompleteUntilFirstUserAuthentication = 0x40000000,
		/// <summary>Protects the file so it can be accessed only while the user is active on the device.</summary>
		[iOS (17, 0), NoMac, TV (17, 0)]
		FileProtectionCompleteWhenUserInactive = 0x50000000,
	}

	/// <param name="obj">To be added.</param>
	/// <param name="stop">To be added.</param>
	/// <summary>A delegate that specifies the enumerator used by <see cref="Foundation.NSSet.Enumerate(Foundation.NSSetEnumerator)" />.</summary>
	/// <remarks>To be added.</remarks>
	public delegate void NSSetEnumerator (NSObject obj, ref bool stop);

	/// <summary>An enumeration of values that specify the priority of an operation, relative to others, in a <see cref="Foundation.NSOperationQueue" />.</summary>
	[Native]
	public enum NSOperationQueuePriority : long {
		/// <summary>The lowest priority.</summary>
		VeryLow = -8,
		/// <summary>A priority lower than <see cref="Normal" />.</summary>
		Low = -4,
		/// <summary>The default priority.</summary>
		Normal = 0,
		/// <summary>A priority higher than <see cref="Normal" />.</summary>
		High = 4,
		/// <summary>The highest priority.</summary>
		VeryHigh = 8,
	}

	/// <summary>An enumeration of ways in which <see cref="Foundation.NSNotification" />s can be coalesced.</summary>
	[Flags]
	[Native]
	public enum NSNotificationCoalescing : ulong {
		/// <summary>Does not coalesce notifications.</summary>
		NoCoalescing = 0,
		/// <summary>Coalesces notifications with the same name.</summary>
		CoalescingOnName = 1,
		/// <summary>Coalesces notifications with the same sender object.</summary>
		CoalescingOnSender = 2,
	}

	/// <summary>An enumeration of values that specify when a notification should be posted.</summary>
	[Native]
	public enum NSPostingStyle : ulong {
		/// <summary>Posts the notification when the run loop is idle.</summary>
		PostWhenIdle = 1,
		/// <summary>Posts the notification at the end of the current run loop iteration, if the run loop is in one of the requested modes.</summary>
		PostASAP = 2,
		/// <summary>Posts the notification immediately, after coalescing.</summary>
		Now = 3,
	}

	/// <summary>Flags controling the search in NSData's Find method.</summary>
	[Flags]
	[Native]
	public enum NSDataSearchOptions : ulong {
		/// <summary>Starts search from the end, instead of the start.</summary>
		SearchBackwards = 1,
		/// <summary>Limits the search to the start (or end if SearchBackwards is specified)</summary>
		SearchAnchored = 2,
	}

	/// <summary>An enumeration of valid types for a <see cref="Foundation.NSExpression" />.</summary>
	[Native]
	public enum NSExpressionType : ulong {
		/// <summary>An expression that always returns the same value.</summary>
		ConstantValue = 0,
		/// <summary>An expression that returns the object being evaluated.</summary>
		EvaluatedObject,
		/// <summary>An expression that returns the value of a variable from the bindings dictionary.</summary>
		Variable,
		/// <summary>An expression that returns the value at a key path of the evaluated object.</summary>
		KeyPath,
		/// <summary>An expression that returns the result of calling a function.</summary>
		Function,
		/// <summary>An expression that returns the union of two collections.</summary>
		UnionSet,
		/// <summary>An expression that returns the intersection of two collections.</summary>
		IntersectSet,
		/// <summary>An expression that returns the elements of one collection that are not in another collection.</summary>
		MinusSet,
		/// <summary>An expression that returns the elements of a collection that match a predicate.</summary>
		Subquery = 13,
		/// <summary>An expression that returns the values of a collection of expressions.</summary>
		NSAggregate,
		/// <summary>An expression that matches any key, used in Spotlight queries.</summary>
		AnyKey = 15,
		/// <summary>An expression that returns the result of calling a block.</summary>
		Block = 19,
		/// <summary>An expression that returns the value of one of two expressions, depending on whether a predicate is true.</summary>
		Conditional = 20,
	}

	/// <summary>Enumerates error codes in the <c>NSCocoaErrorDomain</c> error domain.</summary>
	public enum NSCocoaError : int {
		/// <summary>The default value, numerically equal to <see cref="FileErrorMinimum" />. Cocoa does not define a success code in this error domain.</summary>
		None,

		/// <summary>The requested file does not exist.</summary>
		FileNoSuchFile = 4,
		/// <summary>An error occurred while locking a file.</summary>
		FileLocking = 255,
		/// <summary>An unknown error prevented the file from being read.</summary>
		FileReadUnknown = 256,
		/// <summary>The caller does not have permission to read the file.</summary>
		FileReadNoPermission = 257,
		/// <summary>The file name is invalid for reading.</summary>
		FileReadInvalidFileName = 258,
		/// <summary>The file could not be read because it is corrupt.</summary>
		FileReadCorruptFile = 259,
		/// <summary>The file to read does not exist.</summary>
		FileReadNoSuchFile = 260,
		/// <summary>The specified string encoding cannot decode the file contents.</summary>
		FileReadInapplicableStringEncoding = 261,
		/// <summary>The URL scheme is not supported for reading.</summary>
		FileReadUnsupportedScheme = 262,
		/// <summary>The file is too large to read.</summary>
		FileReadTooLarge = 263,
		/// <summary>The string encoding of the file could not be determined.</summary>
		FileReadUnknownStringEncoding = 264,
		/// <summary>An unknown error prevented the file from being written.</summary>
		FileWriteUnknown = 512,
		/// <summary>The caller does not have permission to write the file.</summary>
		FileWriteNoPermission = 513,
		/// <summary>The file name is invalid for writing.</summary>
		FileWriteInvalidFileName = 514,
		/// <summary>A file already exists at the destination and cannot be overwritten by this operation.</summary>
		FileWriteFileExists = 516,
		/// <summary>The specified string encoding cannot represent the text to write.</summary>
		FileWriteInapplicableStringEncoding = 517,
		/// <summary>The URL scheme is not supported for writing.</summary>
		FileWriteUnsupportedScheme = 518,
		/// <summary>There is not enough space to write the file.</summary>
		FileWriteOutOfSpace = 640,
		/// <summary>The destination volume is read-only.</summary>
		FileWriteVolumeReadOnly = 642,

#if MONOMAC
		/// <summary>An unknown error prevented the volume from being unmounted.</summary>
		FileManagerUnmountUnknownError = 768,
		/// <summary>The volume could not be unmounted because it is in use.</summary>
		FileManagerUnmountBusyError = 769,
#endif

		/// <summary>A value failed key-value validation.</summary>
		KeyValueValidation = 1024,
		/// <summary>A value could not be formatted or parsed.</summary>
		Formatting = 2048,
		/// <summary>The user canceled the operation.</summary>
		UserCancelled = 3072,
		/// <summary>The requested feature is not supported.</summary>
		FeatureUnsupported = 3328,
		/// <summary>The current process cannot load an executable of this type.</summary>
		ExecutableNotLoadable = 3584,
		/// <summary>The executable does not contain a compatible processor architecture.</summary>
		ExecutableArchitectureMismatch = 3585,
		/// <summary>The executable requires a different runtime.</summary>
		ExecutableRuntimeMismatch = 3586,
		/// <summary>The executable could not be loaded for another reason, such as a problem with a library it depends on.</summary>
		ExecutableLoad = 3587,
		/// <summary>An error occurred while linking the executable.</summary>
		ExecutableLink = 3588,
		/// <summary>The lower bound of the file error code range.</summary>
		FileErrorMinimum = 0,
		/// <summary>The upper bound of the file error code range.</summary>
		FileErrorMaximum = 1023,
		/// <summary>The lower bound of the validation error code range.</summary>
		ValidationErrorMinimum = 1024,
		/// <summary>The upper bound of the validation error code range.</summary>
		ValidationErrorMaximum = 2047,
		/// <summary>The lower bound of the executable error code range.</summary>
		ExecutableErrorMinimum = 3584,
		/// <summary>The upper bound of the executable error code range.</summary>
		ExecutableErrorMaximum = 3839,
		/// <summary>The lower bound of the formatting error code range.</summary>
		FormattingErrorMinimum = 2048,
		/// <summary>The upper bound of the formatting error code range.</summary>
		FormattingErrorMaximum = 2559,

		/// <summary>The property list could not be read because it is corrupt.</summary>
		PropertyListReadCorrupt = 3840,
		/// <summary>The property list uses an unrecognized format version.</summary>
		PropertyListReadUnknownVersion = 3841,
		/// <summary>An error occurred while reading a property list from a stream.</summary>
		PropertyListReadStream = 3842,
		/// <summary>An error occurred while writing a property list to a stream.</summary>
		PropertyListWriteStream = 3851,
		/// <summary>The object cannot be written as a property list in the requested format.</summary>
		PropertyListWriteInvalid = 3852,
		/// <summary>The lower bound of the property list error code range.</summary>
		PropertyListErrorMinimum = 3840,
		/// <summary>The upper bound of the property list error code range.</summary>
		PropertyListErrorMaximum = 4095,

		/// <summary>The XPC connection was interrupted, for example because the remote process exited.</summary>
		XpcConnectionInterrupted = 4097,
		/// <summary>The XPC connection is invalid and cannot be used again.</summary>
		XpcConnectionInvalid = 4099,
		/// <summary>The XPC reply could not be delivered because it was invalid.</summary>
		XpcConnectionReplyInvalid = 4101,
		/// <summary>The peer did not satisfy the XPC connection's code signing requirement.</summary>
		XpcConnectionCodeSigningRequirementFailure = 4102,
		/// <summary>The lower bound of the XPC connection error code range.</summary>
		XpcConnectionErrorMinimum = 4096,
		/// <summary>The upper bound of the XPC connection error code range.</summary>
		XpcConnectionErrorMaximum = 4224,

		/// <summary>The file has not been uploaded to iCloud by another device yet.</summary>
		UbiquitousFileUnavailable = 4353,
		/// <summary>The iCloud file could not be uploaded because the storage quota was exceeded.</summary>
		UbiquitousFileNotUploadedDueToQuota = 4354,
		/// <summary>The iCloud server is unavailable.</summary>
		UbiquitousFileUbiquityServerNotAvailable = 4355,
		/// <summary>The lower bound of the iCloud file error code range.</summary>
		UbiquitousFileErrorMinimum = 4352,
		/// <summary>The upper bound of the iCloud file error code range.</summary>
		UbiquitousFileErrorMaximum = 4607,

		/// <summary>Handoff could not continue the user activity.</summary>
		UserActivityHandoffFailedError = 4608,
		/// <summary>A connection could not be established to continue the user activity.</summary>
		UserActivityConnectionUnavailableError = 4609,
		/// <summary>The remote app did not respond in time to continue the user activity.</summary>
		UserActivityRemoteApplicationTimedOutError = 4610,
		/// <summary>The user activity's user-info dictionary is too large for Handoff.</summary>
		UserActivityHandoffUserInfoTooLargeError = 4611,

		/// <summary>The lower bound of the user activity error code range.</summary>
		UserActivityErrorMinimum = 4608,
		/// <summary>The upper bound of the user activity error code range.</summary>
		UserActivityErrorMaximum = 4863,

		/// <summary>The encoded data is corrupt and cannot be decoded.</summary>
		CoderReadCorruptError = 4864,
		/// <summary>An expected value is missing from the encoded data.</summary>
		CoderValueNotFoundError = 4865,
		/// <summary>The value cannot be encoded in the requested format.</summary>
		CoderInvalidValueError = 4866,
		/// <summary>The lower bound of the coder error code range.</summary>
		CoderErrorMinimum = 4864,
		/// <summary>The upper bound of the coder error code range.</summary>
		CoderErrorMaximum = 4991,

		/// <summary>The lower bound of the bundle error code range.</summary>
		BundleErrorMinimum = 4992,
		/// <summary>The upper bound of the bundle error code range.</summary>
		BundleErrorMaximum = 5119,

		/// <summary>There is not enough storage for the requested on-demand resources.</summary>
		BundleOnDemandResourceOutOfSpaceError = 4992,
		/// <summary>The request exceeds the size limit for on-demand resources in use.</summary>
		BundleOnDemandResourceExceededMaximumSizeError = 4993,
		/// <summary>The request contains a tag that the app does not define.</summary>
		BundleOnDemandResourceInvalidTagError = 4994,

		/// <summary>A network error prevented the cloud sharing operation from completing.</summary>
		CloudSharingNetworkFailureError = 5120,
		/// <summary>The cloud sharing operation exceeded a quota.</summary>
		CloudSharingQuotaExceededError = 5121,
		/// <summary>The share would have too many participants.</summary>
		CloudSharingTooManyParticipantsError = 5122,
		/// <summary>A conflict prevented the cloud sharing operation from completing.</summary>
		CloudSharingConflictError = 5123,
		/// <summary>The caller does not have permission to perform the cloud sharing operation.</summary>
		CloudSharingNoPermissionError = 5124,
		/// <summary>The cloud sharing operation failed for another reason.</summary>
		CloudSharingOtherError = 5375,
		/// <summary>The lower bound of the cloud sharing error code range.</summary>
		CloudSharingErrorMinimum = 5120,
		/// <summary>The upper bound of the cloud sharing error code range.</summary>
		CloudSharingErrorMaximum = 5375,

		/// <summary>The data could not be compressed.</summary>
		CompressionFailedError = 5376,
		/// <summary>The data could not be decompressed.</summary>
		DecompressionFailedError = 5377,
		/// <summary>The lower bound of the compression error code range.</summary>
		CompressionErrorMinimum = 5376,
		/// <summary>The upper bound of the compression error code range.</summary>
		CompressionErrorMaximum = 5503,
	}

	// note: Make sure names are identical/consistent with CFNetworkErrors.*
	// they share the same values but there's more entries in CFNetworkErrors
	// so anything new probably already exists over there
	/// <summary>An enumeration of errors associated with creating or loading a <see cref="Foundation.NSUrl" />.</summary>
	public enum NSUrlError : int {
		/// <summary>An unknown error occurred.</summary>
		Unknown = -1,

		/// <summary>A background session in an app extension requires a shared container, but none is configured.</summary>
		BackgroundSessionRequiresSharedContainer = -995,
		/// <summary>The background session is already in use by another process, such as the containing app.</summary>
		BackgroundSessionInUseByAnotherProcess = -996,
		/// <summary>The app was suspended or exited while the background session was in use.</summary>
		BackgroundSessionWasDisconnected = -997,

		/// <summary>The request was canceled.</summary>
		Cancelled = -999,
		/// <summary>The URL is malformed.</summary>
		BadURL = -1000,
		/// <summary>The request timed out.</summary>
		TimedOut = -1001,
		/// <summary>The URL scheme is not supported.</summary>
		UnsupportedURL = -1002,
		/// <summary>The host name could not be resolved.</summary>
		CannotFindHost = -1003,
		/// <summary>The connection to the host failed.</summary>
		CannotConnectToHost = -1004,
		/// <summary>The network connection was lost while the request was in progress.</summary>
		NetworkConnectionLost = -1005,
		/// <summary>The DNS lookup failed.</summary>
		DNSLookupFailed = -1006,
		/// <summary>The request was redirected too many times.</summary>
		HTTPTooManyRedirects = -1007,
		/// <summary>The requested resource could not be retrieved.</summary>
		ResourceUnavailable = -1008,
		/// <summary>The device is not connected to the internet.</summary>
		NotConnectedToInternet = -1009,
		/// <summary>A redirect response did not include a redirect location.</summary>
		RedirectToNonExistentLocation = -1010,
		/// <summary>The server returned an invalid response.</summary>
		BadServerResponse = -1011,
		/// <summary>The user canceled a required authentication.</summary>
		UserCancelledAuthentication = -1012,
		/// <summary>Authentication is required to access the resource.</summary>
		UserAuthenticationRequired = -1013,
		/// <summary>The server reported a nonzero content length but closed the connection without sending any data.</summary>
		ZeroByteResource = -1014,
		/// <summary>The response data could not be decoded with its known content encoding.</summary>
		CannotDecodeRawData = -1015,
		/// <summary>The response data uses an unknown content encoding.</summary>
		CannotDecodeContentData = -1016,
		/// <summary>The response could not be parsed.</summary>
		CannotParseResponse = -1017,
		/// <summary>The request requires a cellular data connection while roaming, but international roaming is turned off.</summary>
		InternationalRoamingOff = -1018,
		/// <summary>The connection failed because a phone call is active on a network that does not support simultaneous voice and data.</summary>
		CallIsActive = -1019,
		/// <summary>The cellular network does not allow a data connection.</summary>
		DataNotAllowed = -1020,
		/// <summary>The request body stream was exhausted and a new one is needed to resend the request.</summary>
		RequestBodyStreamExhausted = -1021,
		/// <summary>App Transport Security blocked the load because the connection isn't secure, for example a cleartext HTTP load. Configure exceptions in the app's <c>Info.plist</c> if needed.</summary>
		AppTransportSecurityRequiresSecureConnection = -1022,

		/// <summary>The file does not exist.</summary>
		FileDoesNotExist = -1100,
		/// <summary>The request expected a file, but the URL refers to a directory.</summary>
		FileIsDirectory = -1101,
		/// <summary>The caller does not have permission to read the file.</summary>
		NoPermissionsToReadFile = -1102,
		/// <summary>The resource is larger than the maximum allowed size.</summary>
		DataLengthExceedsMaximum = -1103,
		/// <summary>An internal file operation failed because the file is outside the area the URL loading system can access.</summary>
		FileOutsideSafeArea = -1104,

		/// <summary>A secure connection could not be established.</summary>
		SecureConnectionFailed = -1200,
		/// <summary>The server certificate has expired or is not yet valid.</summary>
		ServerCertificateHasBadDate = -1201,
		/// <summary>The server certificate is signed by an untrusted certificate authority.</summary>
		ServerCertificateUntrusted = -1202,
		/// <summary>The server certificate is not signed by any known root certificate authority.</summary>
		ServerCertificateHasUnknownRoot = -1203,
		/// <summary>The server certificate is not yet valid.</summary>
		ServerCertificateNotYetValid = -1204,
		/// <summary>The server rejected the client certificate.</summary>
		ClientCertificateRejected = -1205,
		/// <summary>The server requires a client certificate.</summary>
		ClientCertificateRequired = -1206,

		/// <summary>The request was limited to cached data, but the data is not in the cache.</summary>
		CannotLoadFromNetwork = -2000,

		// Download and file I/O errors
		/// <summary>The download file could not be created.</summary>
		CannotCreateFile = -3000,
		/// <summary>The download file could not be opened.</summary>
		CannotOpenFile = -3001,
		/// <summary>The download file could not be closed.</summary>
		CannotCloseFile = -3002,
		/// <summary>The download file could not be written.</summary>
		CannotWriteToFile = -3003,
		/// <summary>The download file could not be removed.</summary>
		CannotRemoveFile = -3004,
		/// <summary>The download file could not be moved.</summary>
		CannotMoveFile = -3005,
		/// <summary>Decoding the downloaded data failed while the download was in progress.</summary>
		DownloadDecodingFailedMidStream = -3006,
		/// <summary>Decoding the downloaded data failed at the end of the download.</summary>
		DownloadDecodingFailedToComplete = -3007,
	}

	/// <summary>An enumeration of values specifying options to be used with the <see cref="Foundation.NSObject.AddObserver(Foundation.NSObject,System.String,Foundation.NSKeyValueObservingOptions,System.IntPtr)" /> method.</summary>
	[Flags]
	[Native]
	public enum NSKeyValueObservingOptions : ulong {
		/// <summary>Requests change notifications without any additional options.</summary>
		None = 0,
		/// <summary>Includes the new value in change notifications.</summary>
		New = 1,
		/// <summary>Includes the old value in change notifications.</summary>
		Old = 2,
		/// <summary>Includes both the old and new values in change notifications.</summary>
		OldNew = 3,
		/// <summary>Sends an initial notification when the observer is registered.</summary>
		Initial = 4,
		/// <summary>Sends a notification before a change, in addition to the notification sent afterward.</summary>
		Prior = 8,
	}

	/// <summary>An enumeration indicating the type of change occurring in the <see cref="Foundation.NSObject.WillChangeValue(System.String)" /> and <see cref="Foundation.NSObject.DidChangeValue(System.String)" /> methods.</summary>
	[Native]
	public enum NSKeyValueChange : ulong {
		/// <summary>The change is reported for setting a value in a property.</summary>
		Setting = 1,
		/// <summary>The change being reported is an insertion into a collection.</summary>
		Insertion,
		/// <summary>The change being reported is a removal from a collection.</summary>
		Removal,
		/// <summary>The change being reported is a set of changes in a collection.</summary>
		Replacement,
	}

	/// <summary>Specifies how a set-valued property changes, for key-value observing.</summary>
	[Native]
	public enum NSKeyValueSetMutationKind : ulong {
		/// <summary>Objects from another set are added to the set.</summary>
		UnionSet = 1,
		/// <summary>Objects in another set are removed from the set.</summary>
		MinusSet,
		/// <summary>Objects that are not in another set are removed from the set.</summary>
		IntersectSet,
		/// <summary>The set is replaced with another set.</summary>
		SetSet,
	}

	/// <summary>Specifies options for block-based enumeration of collections.</summary>
	[Flags]
	[Native]
	public enum NSEnumerationOptions : ulong {
		/// <summary>Requests concurrent enumeration. The order of invocation is not defined, and the block must be safe to call concurrently.</summary>
		SortConcurrent = 1,
		/// <summary>Enumerates the elements in reverse order.</summary>
		Reverse = 2,
	}

	/// <summary>An enumeration of values that may be sent to <see cref="Foundation.NSStreamDelegate.HandleEvent(Foundation.NSStream,Foundation.NSStreamEvent)" />.</summary>
	[Flags]
	[Native]
	public enum NSStreamEvent : ulong {
		/// <summary>No event occurred.</summary>
		None = 0,
		/// <summary>The stream finished opening.</summary>
		OpenCompleted = 1 << 0,
		/// <summary>The stream has bytes that can be read.</summary>
		HasBytesAvailable = 1 << 1,
		/// <summary>The stream can accept bytes for writing.</summary>
		HasSpaceAvailable = 1 << 2,
		/// <summary>An error occurred on the stream.</summary>
		ErrorOccurred = 1 << 3,
		/// <summary>The end of the stream was reached.</summary>
		EndEncountered = 1 << 4,
	}

	/// <summary>An enumeration whose values specify how a <see cref="Foundation.NSComparisonPredicate" /> should apply to an n-to-many relationship.</summary>
	[Native]
	public enum NSComparisonPredicateModifier : ulong {
		/// <summary>Compares the left expression directly with the right expression.</summary>
		Direct,
		/// <summary>The comparison must be true for all elements of the left collection.</summary>
		All,
		/// <summary>The comparison must be true for at least one element of the left collection.</summary>
		Any,
	}

	/// <summary>An enumeration of values that specify comparison types for use with <see cref="Foundation.NSComparisonPredicate" />.</summary>
	[Native]
	public enum NSPredicateOperatorType : ulong {
		/// <summary>Tests whether the left value is less than the right value.</summary>
		LessThan,
		/// <summary>Tests whether the left value is less than or equal to the right value.</summary>
		LessThanOrEqualTo,
		/// <summary>Tests whether the left value is greater than the right value.</summary>
		GreaterThan,
		/// <summary>Tests whether the left value is greater than or equal to the right value.</summary>
		GreaterThanOrEqualTo,
		/// <summary>Tests whether the left value is equal to the right value.</summary>
		EqualTo,
		/// <summary>Tests whether the left value is not equal to the right value.</summary>
		NotEqualTo,
		/// <summary>Tests whether the left string matches the ICU regular expression on the right.</summary>
		Matches,
		/// <summary>Tests whether the left string matches the right string, where <c>?</c> matches one character and <c>*</c> matches zero or more characters.</summary>
		Like,
		/// <summary>Tests whether the left string begins with the right string.</summary>
		BeginsWith,
		/// <summary>Tests whether the left string ends with the right string.</summary>
		EndsWith,
		/// <summary>Tests whether the left value is in the right collection, or whether the left string is a substring of the right string.</summary>
		In,
		/// <summary>Compares the values with a custom Objective-C selector.</summary>
		CustomSelector,
		/// <summary>Tests whether the left collection contains the right value, or whether the left string contains the right string.</summary>
		Contains = 99,
		/// <summary>Tests whether the left value is between the two values in the right collection, inclusive.</summary>
		Between,
	}

	/// <summary>An enumeration whose values specify the type of string comparison to be used in a <see cref="Foundation.NSComparisonPredicate" />.</summary>
	[Flags]
	[Native]
	public enum NSComparisonPredicateOptions : ulong {
		/// <summary>Uses no special string comparison options.</summary>
		None = 0x00,
		/// <summary>Ignores differences in case.</summary>
		CaseInsensitive = 1 << 0,
		/// <summary>Ignores diacritic marks.</summary>
		DiacriticInsensitive = 1 << 1,
		/// <summary>Indicates that the strings are already normalized for case and diacritics, which allows a faster comparison. This option overrides <see cref="CaseInsensitive" /> and <see cref="DiacriticInsensitive" />.</summary>
		Normalized = 1 << 2,
	}

	/// <summary>An enumeration whose values specify the Boolean logical operator to be applied to a <see cref="Foundation.NSCompoundPredicate" />.</summary>
	[Native]
	public enum NSCompoundPredicateType : ulong {
		/// <summary>Negates its single subpredicate.</summary>
		Not,
		/// <summary>Is true only if all of its subpredicates are true.</summary>
		And,
		/// <summary>Is true if at least one of its subpredicates is true.</summary>
		Or,
	}

	/// <summary>An enumeration of options for use when enumerating mounted volumes.</summary>
	[Flags]
	[Native]
	public enum NSVolumeEnumerationOptions : ulong {
		/// <summary>Uses no special options.</summary>
		None = 0,
		// skip                  = 1 << 0,
		/// <summary>Omits hidden volumes.</summary>
		SkipHiddenVolumes = 1 << 1,
		/// <summary>Returns file reference URLs instead of path-based URLs.</summary>
		ProduceFileReferenceUrls = 1 << 2,
	}

	/// <summary>An enumeration of options for use with <see cref="Foundation.NSDirectoryEnumerator" />.</summary>
	[Flags]
	[Native]
	public enum NSDirectoryEnumerationOptions : ulong {
		/// <summary>Enumerates entries with no filtering, no post-order directory visits, and no relative URLs.</summary>
		None = 0,
		/// <summary>Returns subdirectories without descending into them.</summary>
		SkipsSubdirectoryDescendants = 1 << 0,
		/// <summary>Returns file packages without descending into their contents.</summary>
		SkipsPackageDescendants = 1 << 1,
		/// <summary>Omits hidden entries.</summary>
		SkipsHiddenFiles = 1 << 2,
		/// <summary>Returns each directory again after enumerating its contents.</summary>
		IncludesDirectoriesPostOrder = 1 << 3,
		/// <summary>Returns file URLs relative to the directory being enumerated.</summary>
		ProducesRelativePathUrls = 1 << 4,
	}

	/// <summary>An enumeration of options for use with <see cref="Foundation.NSFileManager.Replace(Foundation.NSUrl,Foundation.NSUrl,System.String,Foundation.NSFileManagerItemReplacementOptions,out Foundation.NSUrl,out Foundation.NSError)" />.</summary>
	[Flags]
	[Native]
	public enum NSFileManagerItemReplacementOptions : ulong {
		/// <summary>Uses no special options.</summary>
		None = 0,
		/// <summary>Uses only the metadata of the new item, instead of merging in the metadata of the original item.</summary>
		UsingNewMetadataOnly = 1 << 0,
		/// <summary>Keeps the backup item after the original item has been replaced.</summary>
		WithoutDeletingBackupItem = 1 << 1,
	}

	/// <summary>An enumeration of special directories for use with <see cref="Foundation.NSFileManager.GetUrls" />.</summary>
	/// <remarks>Some of these constants when used can return more than one value (for example AllApplicationsDirectory).</remarks>
	[Native]
	public enum NSSearchPathDirectory : ulong {
		/// <summary>Applications directory (/Applications).</summary>
		ApplicationDirectory = 1,
		/// <summary>Demo applications directory</summary>
		DemoApplicationDirectory,
		/// <summary>Deprecated, used to be /Developer/Applications.</summary>
		DeveloperApplicationDirectory,
		/// <summary>Directory for admin applications (Application/Utilities)</summary>
		AdminApplicationDirectory,
		/// <summary>Library directory contains documentation, configuration files and support files (Library)</summary>
		LibraryDirectory,
		/// <summary>Deprecated, used to be /Developer</summary>
		DeveloperDirectory,
		/// <summary>User directory (for all users, not the currently logged in user, /Users, /Network/Users for example)</summary>
		UserDirectory,
		/// <summary>Documentation directory</summary>
		DocumentationDirectory,
		/// <summary>Document directory (this is where an application can store its documents)</summary>
		DocumentDirectory,
		/// <summary>Directory for CoreServices (System/Library/CoreServices)</summary>
		CoreServiceDirectory,
		/// <summary>User autosave directory (Library/Autosave Information)</summary>
		AutosavedInformationDirectory = 11,
		/// <summary>The user’s desktop directory.</summary>
		DesktopDirectory = 12,
		/// <summary>Cache directory (Library/Caches)</summary>
		CachesDirectory = 13,
		/// <summary>Application support directory (Library/Application Support)</summary>
		ApplicationSupportDirectory = 14,
		/// <summary>Downloads directory (only available when the domain specified includes the User value)</summary>
		DownloadsDirectory = 15,
		/// <summary>Input methods directory (Library/Input Methods)</summary>
		InputMethodsDirectory = 16,
		/// <summary>User’s movies directory (~/Movies)</summary>
		MoviesDirectory = 17,
		/// <summary>User’s music directory (~/Music)</summary>
		MusicDirectory = 18,
		/// <summary>User’s picture directory (~/Pictures)</summary>
		PicturesDirectory = 19,
		/// <summary>Printer descriptions directory, the directory that contains Postcript Printer Description files (Library/Printers/PPDS)</summary>
		PrinterDescriptionDirectory = 20,
		/// <summary>Shared public directory, when enabled (~/Public)</summary>
		SharedPublicDirectory = 21,
		/// <summary>Preference Panes directory, the directory that contains the *.prefPane bundles, (Library/PreferencePanes)</summary>
		PreferencePanesDirectory = 22,
		/// <summary>User scripts directory (Library/Application Scripts/app)</summary>
		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		ApplicationScriptsDirectory = 23,
		/// <summary>Item replacement directory, used for implementing safe-save features.</summary>
		ItemReplacementDirectory = 99,
		/// <summary>Combined directories where applications can appear.</summary>
		AllApplicationsDirectory = 100,
		/// <summary>Combined directories where resources can be appear.</summary>
		AllLibrariesDirectory = 101,
		/// <summary>Trash directory</summary>
		[NoTV]
		TrashDirectory = 102,
	}

	/// <summary>An enumeration of values specifying search path domain constants for use with <see cref="Foundation.NSSearchPathDirectory" />.</summary>
	/// <remarks>The domain is used to specify the kind of directory you want to get from the <see cref="Foundation.NSFileManager.GetUrls(Foundation.NSSearchPathDirectory,Foundation.NSSearchPathDomain)" /> method.</remarks>
	[Flags]
	[NativeName ("NSSearchPathDomainMask")]
	[Native]
	public enum NSSearchPathDomain : ulong {
		/// <summary>Do not return anything.</summary>
		None = 0,
		/// <summary>Return user directories.</summary>
		User = 1 << 0,
		/// <summary>Return local directories.</summary>
		Local = 1 << 1,
		/// <summary>Return network directories.</summary>
		Network = 1 << 2,
		/// <summary>Return the system directories.</summary>
		System = 1 << 3,
		/// <summary>Return items for all domains.</summary>
		All = 0x0ffff,
	}

	/// <summary>An enumeration of values that specify rounding behaviors for <see cref="Foundation.NSDecimal" />s.</summary>
	[Native]
	public enum NSRoundingMode : ulong {
		/// <summary>Rounds to the closest value. Halfway values are rounded away from zero.</summary>
		Plain,
		/// <summary>Rounds toward negative infinity, so 1.2 becomes 1 and -1.2 becomes -2.</summary>
		Down,
		/// <summary>Rounds toward positive infinity, so 1.2 becomes 2 and -1.2 becomes -1.</summary>
		Up,
		/// <summary>Rounds to the closest value. Halfway values are rounded so that the last digit is even.</summary>
		Bankers,
	}

	/// <summary>An enumeration whose values indicate a specific calculation error (e.g., underflow, division by zero, loss of precision).</summary>
	[Native]
	public enum NSCalculationError : ulong {
		/// <summary>No error occurred.</summary>
		None,
		/// <summary>The result could not be represented with full precision.</summary>
		PrecisionLoss,
		/// <summary>The result is too small to be represented.</summary>
		Underflow,
		/// <summary>The result is too large to be represented.</summary>
		Overflow,
		/// <summary>The calculation attempted to divide by zero.</summary>
		DivideByZero,
	}

	/// <summary>An enumeration of options for use when drawing strings.</summary>
	[Flags]
	[Native]
	public enum NSStringDrawingOptions : ulong {
		/// <summary>Uses the line fragment origin rather than the baseline origin. Set this option to lay out multiple lines.</summary>
		UsesLineFragmentOrigin = (1 << 0),
		/// <summary>Includes font leading when calculating line heights.</summary>
		UsesFontLeading = (1 << 1),
		/// <summary>Disables substitution of screen fonts. This option is deprecated.</summary>
		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		[Deprecated (PlatformName.MacOSX, 10, 11)]
		DisableScreenFontSubstitution = (1 << 2),
		/// <summary>Measures the drawn bounds of glyphs rather than their typographic bounds.</summary>
		UsesDeviceMetrics = (1 << 3),
		/// <summary>Indicates that the string will be drawn only once. This option is deprecated.</summary>
		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		[Deprecated (PlatformName.MacOSX, 10, 11)]
		OneShot = (1 << 4),
		/// <summary>Adds an ellipsis to the last visible line if the text does not fit. Requires <see cref="UsesLineFragmentOrigin" />.</summary>
		TruncatesLastVisibleLine = (1 << 5),

		/// <summary>Resolves natural text alignment from the base writing direction instead of the user's preferred language.</summary>
		[iOS (26, 0), TV (26, 0), MacCatalyst (26, 0), Mac (26, 0)]
		OptionsResolvesNaturalAlignmentWithBaseWritingDirection = (1L << 9),
	}

	/// <summary>Specifies how an <see cref="NSNumberFormatter" /> represents numbers.</summary>
	[Native]
	public enum NSNumberFormatterStyle : ulong {
		/// <summary>Formats numbers without a specialized style.</summary>
		None = 0,
		/// <summary>Formats numbers with locale-specific decimal and grouping separators, such as <c>1,234.5</c> in US English.</summary>
		Decimal = 1,
		/// <summary>Formats a monetary amount with the currency symbol, such as <c>$42.00</c> in US English.</summary>
		Currency = 2,
		/// <summary>Formats a number as a percentage, such as <c>25%</c> for <c>0.25</c> in US English.</summary>
		Percent = 3,
		/// <summary>Formats a number in scientific notation, such as <c>1.2E3</c> in US English.</summary>
		Scientific = 4,
		/// <summary>Spells out the number in the formatter's locale, such as "forty-two" in English.</summary>
		SpellOut = 5,
		/// <summary>Formats an ordinal number, such as <c>42nd</c> in English.</summary>
		OrdinalStyle = 6,
		/// <summary>Formats a monetary amount with its ISO 4217 currency code instead of a currency symbol.</summary>
		CurrencyIsoCodeStyle = 8,
		/// <summary>Formats a monetary amount with a localized currency name, using the appropriate plural form, such as "42.00 US dollars" in US English.</summary>
		CurrencyPluralStyle = 9,
		/// <summary>Formats a monetary amount using local accounting conventions, such as parentheses for negative amounts in US English.</summary>
		CurrencyAccountingStyle = 10,
	}

	/// <summary>Specifies the compatibility behavior of an <see cref="NSNumberFormatter" />.</summary>
	[Native]
	public enum NSNumberFormatterBehavior : ulong {
		/// <summary>Uses the default number formatter behavior.</summary>
		Default = 0,
		/// <summary>Uses the legacy number formatter behavior from Mac OS X 10.0.</summary>
		[NoiOS]
		[NoTV]
		[NoMacCatalyst]
		Version_10_0 = 1000,
		/// <summary>Uses the ICU-based number formatter behavior introduced in Mac OS X 10.4.</summary>
		Version_10_4 = 1040,
	}

	/// <summary>An enumeration whose values indicates where padding should be applied to numbers.</summary>
	[Native]
	public enum NSNumberFormatterPadPosition : ulong {
		/// <summary>Adds the padding before the prefix.</summary>
		BeforePrefix,
		/// <summary>Adds the padding after the prefix.</summary>
		AfterPrefix,
		/// <summary>Adds the padding before the suffix.</summary>
		BeforeSuffix,
		/// <summary>Adds the padding after the suffix.</summary>
		AfterSuffix,
	}

	/// <summary>An enumeration of rounding modes that can be applied to numbers.</summary>
	[Native]
	public enum NSNumberFormatterRoundingMode : ulong {
		/// <summary>Rounds toward positive infinity.</summary>
		Ceiling,
		/// <summary>Rounds toward negative infinity.</summary>
		Floor,
		/// <summary>Rounds toward zero.</summary>
		Down,
		/// <summary>Rounds away from zero.</summary>
		Up,
		/// <summary>Rounds to the closest value. Halfway values are rounded toward the even neighbor.</summary>
		HalfEven,
		/// <summary>Rounds to the closest value. Halfway values are rounded toward zero.</summary>
		HalfDown,
		/// <summary>Rounds to the closest value. Halfway values are rounded away from zero.</summary>
		HalfUp,
	}

	/// <summary>Allows the application developer to specify that the old version of the file should be removed from the version store.</summary>
	[Flags]
	[Native]
	public enum NSFileVersionReplacingOptions : ulong {
		/// <summary>Moves the replacement file instead of copying it.</summary>
		ByMoving = 1 << 0,
	}

	/// <summary>Allows the application developer to specify that a new file version should be created by moving the source file.</summary>
	[Flags]
	[Native]
	public enum NSFileVersionAddingOptions : ulong {
		/// <summary>Moves the source file instead of copying it.</summary>
		ByMoving = 1 << 0,
	}

	/// <summary>An enumeration of options relating to reading the contents or attributes of a file or directory.</summary>
	[Flags]
	[Native]
	public enum NSFileCoordinatorReadingOptions : ulong {
		/// <summary>Reads the item without first asking file presenters to save their unsaved changes.</summary>
		WithoutChanges = 1,
		/// <summary>Resolves the item if it is a symbolic link.</summary>
		ResolvesSymbolicLink = 1 << 1,
		/// <summary>Reads only metadata that is immediately available, such as the name, modification date, and tags, without waiting for the contents to download.</summary>
		ImmediatelyAvailableMetadataOnly = 1 << 2,
		/// <summary>Creates a temporary copy of the item for uploading, compressing directories into a zip archive. The copy is removed when the accessor returns, so open or move it before then.</summary>
		ForUploading = 1 << 3,
	}

	/// <summary>Specifies the kind of change an <see cref="NSFileCoordinator" /> coordinates. Use at most one option; using none means updating the item normally.</summary>
	[Flags]
	[Native]
	public enum NSFileCoordinatorWritingOptions : ulong {
		/// <summary>Coordinates deletion of the item and gives file presenters a chance to prepare for the deletion.</summary>
		ForDeleting = 1,
		/// <summary>Coordinates a move or rename, including access to items inside a directory being moved.</summary>
		ForMoving = 2,
		/// <summary>Asks affected file presenters to save their pending changes before the write proceeds.</summary>
		ForMerging = 4,
		/// <summary>Coordinates replacing an item with a different item, rather than updating the existing item's contents.</summary>
		ForReplacing = 8,
		/// <summary>Coordinates a change to metadata that does not depend on the file contents, such as tags. For iCloud items, changes to contents or related metadata may not be preserved.</summary>
		ContentIndependentMetadataOnly = 16,
	}

	/// <summary>An enumeration of options for use with <see cref="Foundation.NSLinguisticTagger" />.</summary>
	[Flags]
	[Native]
	public enum NSLinguisticTaggerOptions : ulong {
		/// <summary>Omits words.</summary>
		OmitWords = 1,
		/// <summary>Omits punctuation.</summary>
		OmitPunctuation = 2,
		/// <summary>Omits whitespace.</summary>
		OmitWhitespace = 4,
		/// <summary>Omits tokens that are not words, punctuation, or whitespace, such as symbols.</summary>
		OmitOther = 8,
		/// <summary>Treats a multiword name, such as "San Francisco", as a single token.</summary>
		JoinNames = 16,
	}

	/// <summary>Specifies why values in the iCloud key-value store changed.</summary>
	[Native]
	public enum NSUbiquitousKeyValueStoreChangeReason : long {
		/// <summary>A value changed in iCloud, for example because another device changed it.</summary>
		ServerChange,
		/// <summary>The initial download from iCloud replaced values that were set locally before the first sync.</summary>
		InitialSyncChange,
		/// <summary>The app's key-value storage exceeded its quota.</summary>
		QuotaViolationChange,
		/// <summary>The user changed the iCloud account.</summary>
		AccountChange,
	}

	/// <summary>Specifies how <see cref="NSJsonSerialization" /> converts JSON into Foundation objects.</summary>
	[Flags]
	[Native]
	public enum NSJsonReadingOptions : ulong {
		/// <summary>Returns mutable arrays and dictionaries.</summary>
		MutableContainers = 1,
		/// <summary>Returns string values as mutable strings.</summary>
		MutableLeaves = 2,
		/// <summary>Allows a top-level value other than an array or dictionary.</summary>
		FragmentsAllowed = 4,
		/// <summary>Accepts the JSON5 syntax extensions in addition to standard JSON.</summary>
		[iOS (15, 0), TV (15, 0)]
		Json5Allowed = 8,
		/// <summary>Allows the braces to be omitted around a top-level dictionary.</summary>
		[iOS (15, 0), TV (15, 0)]
		TopLevelDictionaryAssumed = 16,
	}

	/// <summary>Specifies how <see cref="NSJsonSerialization" /> writes Foundation objects as JSON.</summary>
	[Flags]
	[Native]
	public enum NSJsonWritingOptions : ulong {
		/// <summary>Adds whitespace and indentation to make the output easier to read.</summary>
		PrettyPrinted = 1,
		/// <summary>Sorts dictionary keys before writing them.</summary>
		SortedKeys = (1 << 1),
		/// <summary>Allows a top-level value other than an array or dictionary.</summary>
		FragmentsAllowed = (1 << 2),
		/// <summary>Writes forward slashes without a preceding backslash.</summary>
		WithoutEscapingSlashes = (1 << 3),
	}

	/// <summary>An enumeration of values that specify the direction of text for a language.</summary>
	[Native]
	public enum NSLocaleLanguageDirection : ulong {
		/// <summary>The direction is unknown.</summary>
		Unknown,
		/// <summary>Text runs from left to right.</summary>
		LeftToRight,
		/// <summary>Text runs from right to left.</summary>
		RightToLeft,
		/// <summary>Text runs from top to bottom.</summary>
		TopToBottom,
		/// <summary>Text runs from bottom to top.</summary>
		BottomToTop,
	}

	/// <summary>Specifies how to round the edges and size of a rectangle to integral values.</summary>
	[Flags]
	public enum NSAlignmentOptions : long {
		/// <summary>Rounds the minimum X coordinate inward, toward the center of the rectangle.</summary>
		MinXInward = 1 << 0,
		/// <summary>Rounds the minimum Y coordinate inward, toward the center of the rectangle.</summary>
		MinYInward = 1 << 1,
		/// <summary>Rounds the maximum X coordinate inward, toward the center of the rectangle.</summary>
		MaxXInward = 1 << 2,
		/// <summary>Rounds the maximum Y coordinate inward, toward the center of the rectangle.</summary>
		MaxYInward = 1 << 3,
		/// <summary>Rounds the width down.</summary>
		WidthInward = 1 << 4,
		/// <summary>Rounds the height down.</summary>
		HeightInward = 1 << 5,

		/// <summary>Rounds the minimum X coordinate outward, away from the center of the rectangle.</summary>
		MinXOutward = 1 << 8,
		/// <summary>Rounds the minimum Y coordinate outward, away from the center of the rectangle.</summary>
		MinYOutward = 1 << 9,
		/// <summary>Rounds the maximum X coordinate outward, away from the center of the rectangle.</summary>
		MaxXOutward = 1 << 10,
		/// <summary>Rounds the maximum Y coordinate outward, away from the center of the rectangle.</summary>
		MaxYOutward = 1 << 11,
		/// <summary>Rounds the width up.</summary>
		WidthOutward = 1 << 12,
		/// <summary>Rounds the height up.</summary>
		HeightOutward = 1 << 13,

		/// <summary>Rounds the minimum X coordinate to the nearest integral value.</summary>
		MinXNearest = 1 << 16,
		/// <summary>Rounds the minimum Y coordinate to the nearest integral value.</summary>
		MinYNearest = 1 << 17,
		/// <summary>Rounds the maximum X coordinate to the nearest integral value.</summary>
		MaxXNearest = 1 << 18,
		/// <summary>Rounds the maximum Y coordinate to the nearest integral value.</summary>
		MaxYNearest = 1 << 19,
		/// <summary>Rounds the width to the nearest integral value.</summary>
		WidthNearest = 1 << 20,
		/// <summary>Rounds the height to the nearest integral value.</summary>
		HeightNearest = 1 << 21,

		/// <summary>Indicates that the rectangle is in a flipped coordinate system, so halfway values are rounded in a visually consistent way.</summary>
		RectFlipped = unchecked((long) (1UL << 63)),

		/// <summary>Rounds all four edges inward.</summary>
		AllEdgesInward = MinXInward | MaxXInward | MinYInward | MaxYInward,
		/// <summary>Rounds all four edges outward.</summary>
		AllEdgesOutward = MinXOutward | MaxXOutward | MinYOutward | MaxYOutward,
		/// <summary>Rounds all four edges to the nearest integral value.</summary>
		AllEdgesNearest = MinXNearest | MaxXNearest | MinYNearest | MaxYNearest,
	}

	/// <summary>An enumeration of options to be used when reading a file-system node.</summary>
	[Flags]
	[Native]
	public enum NSFileWrapperReadingOptions : ulong {
		/// <summary>Reads the contents of files immediately, including the files in child directories. Some file packages may still be read lazily.</summary>
		Immediate = 1 << 0,
		/// <summary>Reads file contents without memory-mapping the files.</summary>
		WithoutMapping = 1 << 1,
	}

	/// <summary>An enumeration of options to be used when writing a file-system node.</summary>
	[Flags]
	[Native]
	public enum NSFileWrapperWritingOptions : ulong {
		/// <summary>Writes to an auxiliary location first, and replaces the destination only after the write succeeds.</summary>
		Atomic = 1 << 0,
		/// <summary>Updates the file names of child file wrappers to match the names used when writing.</summary>
		WithNameUpdating = 1 << 1,
	}

	/// <summary>An enumeration whose values specify the options to be used in the <see cref="Foundation.NSAttributedString.EnumerateAttribute(Foundation.NSString,Foundation.NSRange,Foundation.NSAttributedStringEnumeration,Foundation.NSAttributedStringCallback)" /> and <see cref="Foundation.NSAttributedString.EnumerateAttributes(Foundation.NSRange,Foundation.NSAttributedStringEnumeration,Foundation.NSAttributedRangeCallback)" /> methods.</summary>
	[Flags]
	[Native ("NSAttributedStringEnumerationOptions")]
	public enum NSAttributedStringEnumeration : ulong {
		/// <summary>Uses no special options.</summary>
		None = 0,
		/// <summary>Enumerates the ranges in reverse order.</summary>
		Reverse = 1 << 1,
		/// <summary>Does not merge adjacent ranges with the same attribute values, which can make enumeration faster.</summary>
		LongestEffectiveRangeNotRequired = 1 << 20,
	}

	// macOS has defined this in AppKit as well, but starting with .NET we're going
	// to use this one only.
	/// <summary>An enumeration of valid styles for underlines or strikethroughs.</summary>
	[Native]
	public enum NSUnderlineStyle : long {
		/// <summary>Draws no underline or strikethrough.</summary>
		None = 0x00,
		/// <summary>Draws a single line.</summary>
		Single = 0x01,
		/// <summary>Draws a single thick line.</summary>
		Thick = 0x02,
		/// <summary>Draws a double line.</summary>
		Double = 0x09,
		/// <summary>Draws a solid line. Combine a pattern with a line style.</summary>
		PatternSolid = 0x0000,
		/// <summary>Draws a dotted line. Combine a pattern with a line style.</summary>
		PatternDot = 0x0100,
		/// <summary>Draws a dashed line. Combine a pattern with a line style.</summary>
		PatternDash = 0x0200,
		/// <summary>Draws a line of alternating dashes and dots. Combine a pattern with a line style.</summary>
		PatternDashDot = 0x0300,
		/// <summary>Draws a line of alternating dashes and pairs of dots. Combine a pattern with a line style.</summary>
		PatternDashDotDot = 0x0400,
		/// <summary>Draws the line only under words, not under whitespace.</summary>
		ByWord = 0x8000,
	}

	// There's an AppKit.NSWritingDirection, which is deprecated.
	// There's also an UIKit.UITextWritingDirection, which is deprecated too.
	// This is the enum we should be using.
	// See https://github.com/dotnet/macios/issues/6573
	/// <summary>An enumeration of valid writing directions.</summary>
	[Native]
	public enum NSWritingDirection : long {
		/// <summary>Determines the direction with the Unicode bidirectional algorithm.</summary>
		Natural = -1,
		/// <summary>Text is written from left to right.</summary>
		LeftToRight = 0,
		/// <summary>Text is written from right to left.</summary>
		RightToLeft = 1,
	}

	/// <summary>An enumeration whose values specify the units to be displayed by a <see cref="Foundation.NSByteCountFormatter" />.</summary>
	[Flags]
	[Native]
	public enum NSByteCountFormatterUnits : ulong {
		/// <summary>Lets the formatter choose the units.</summary>
		UseDefault = 0,
		/// <summary>Allows bytes.</summary>
		UseBytes = 1 << 0,
		/// <summary>Allows kilobytes.</summary>
		UseKB = 1 << 1,
		/// <summary>Allows megabytes.</summary>
		UseMB = 1 << 2,
		/// <summary>Allows gigabytes.</summary>
		UseGB = 1 << 3,
		/// <summary>Allows terabytes.</summary>
		UseTB = 1 << 4,
		/// <summary>Allows petabytes.</summary>
		UsePB = 1 << 5,
		/// <summary>Allows exabytes.</summary>
		UseEB = 1 << 6,
		/// <summary>Allows zettabytes.</summary>
		UseZB = 1 << 7,
		/// <summary>Allows yottabytes or larger units.</summary>
		UseYBOrHigher = 0x0FF << 8,
		/// <summary>Allows all units.</summary>
		UseAll = 0x0FFFF,
	}

	/// <summary>An enumeration whose values specify how byte units are calculated (e.g., if "KB" indicates 1000 or 1024 bytes).</summary>
	[Native]
	public enum NSByteCountFormatterCountStyle : long {
		/// <summary>Uses the platform's convention for file sizes. The exact behavior can change over time; currently this is the same as <see cref="Decimal" />.</summary>
		File,
		/// <summary>Uses the platform's convention for memory sizes. The exact behavior can change over time; currently this is the same as <see cref="Binary" />.</summary>
		Memory,
		/// <summary>Uses 1000 bytes per kilobyte.</summary>
		Decimal,
		/// <summary>Uses 1024 bytes per kilobyte.</summary>
		Binary,
	}

	/// <summary>Specifies how to create bookmark data for an <see cref="NSUrl" />.</summary>
	[Flags]
	[Native]
	public enum NSUrlBookmarkCreationOptions : ulong {
		/// <summary>This option is no longer supported and has no effect on bookmark resolution.</summary>
		[Deprecated (PlatformName.MacOSX, 10, 9, message: "Not supported.")]
		[Deprecated (PlatformName.iOS, 7, 0, message: "Not supported.")]
		[Deprecated (PlatformName.TvOS, 9, 0, message: "Not supported.")]
		[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Not supported.")]
		PreferFileIDResolution = 1 << 8,
		/// <summary>Stores less information to produce a potentially smaller bookmark, at the cost of fewer ways to resolve it.</summary>
		MinimalBookmark = 1 << 9,
		/// <summary>Includes the data needed to save the bookmark to a bookmark file.</summary>
		SuitableForBookmarkFile = 1 << 10,
		/// <summary>Creates a security-scoped bookmark so the sandboxed app can later regain access to the resource.</summary>
		[NoiOS, NoTV]
		WithSecurityScope = 1 << 11,
		/// <summary>Limits access through a security-scoped bookmark to reading the resource. Use with <see cref="WithSecurityScope" />.</summary>
		[NoiOS, NoTV]
		SecurityScopeAllowOnlyReadAccess = 1 << 12,
		/// <summary>Omits the implicit security scope, so a process resolving the bookmark cannot gain security-scoped access through the returned URL. This option does not apply to explicitly security-scoped bookmarks.</summary>
		[iOS (15, 0), TV (15, 0)]
		CreationWithoutImplicitSecurityScope = 1 << 29,
	}

	/// <summary>Specifies how to resolve bookmark data to an <see cref="NSUrl" />.</summary>
	[Flags]
	[Native]
	public enum NSUrlBookmarkResolutionOptions : ulong {
		/// <summary>Resolves the bookmark without interacting with the user.</summary>
		WithoutUI = 1 << 8,
		/// <summary>Resolves the bookmark without mounting a volume.</summary>
		WithoutMounting = 1 << 9,
		/// <summary>Uses the stored security scope to resolve the bookmark. The app still has to start accessing the resource before using it.</summary>
		[NoiOS, NoTV]
		WithSecurityScope = 1 << 10,
		/// <summary>Does not automatically start access to a resource with an implicit security scope. Start access on the returned URL when needed. This option does not apply to explicitly security-scoped bookmarks.</summary>
		[iOS (15, 0), TV (15, 0)]
		WithoutImplicitStartAccessing = 1 << 15,
	}

	/// <summary>An enumeration that defines the valid ligature types of an <see cref="Foundation.NSAttributedString" />.</summary>
	[Native]
	public enum NSLigatureType : long {
		/// <summary>Uses no ligatures.</summary>
		None,
		/// <summary>Uses the default ligatures.</summary>
		Default,
		/// <summary>Uses all available ligatures. This value is not supported on iOS.</summary>
		All,
	}

	/// <summary>A flagging enumeration whose values specify options in calls to <see cref="NSCalendar.Components" /> and <see cref="Foundation.NSCalendar.DateByAddingComponents(Foundation.NSDateComponents,Foundation.NSDate,Foundation.NSCalendarOptions)" />.</summary>
	[Flags]
	[Native]
	public enum NSCalendarOptions : ulong {
		/// <summary>Uses no special options.</summary>
		None = 0,
		/// <summary>Wraps a component around when it overflows during addition, without changing larger components.</summary>
		WrapCalendarComponents = 1 << 0,

		/// <summary>Searches as far as necessary for an exact match, within implementation-defined limits.</summary>
		MatchStrictly = 1 << 1,
		/// <summary>Searches backward in time for the previous match.</summary>
		SearchBackwards = 1 << 2,

		/// <summary>If no exact match exists, returns the previous existing value of the missing unit while keeping the smaller units. For example, if 2:37 AM does not exist, returns 1:37 AM.</summary>
		MatchPreviousTimePreservingSmallerUnits = 1 << 8,
		/// <summary>If no exact match exists, returns the next existing value of the missing unit while keeping the smaller units. For example, if 2:37 AM does not exist, returns 3:37 AM.</summary>
		MatchNextTimePreservingSmallerUnits = 1 << 9,
		/// <summary>If no exact match exists, returns the next existing time. For example, if 2:37 AM does not exist, returns 3:00 AM.</summary>
		MatchNextTime = 1 << 10,

		/// <summary>If more than one time matches, returns the first one. This is the default.</summary>
		MatchFirst = 1 << 12,
		/// <summary>If more than one time matches, returns the last one.</summary>
		MatchLast = 1 << 13,
	}

	/// <summary>Network service types for <see cref="Foundation.NSUrlRequest" />.</summary>
	[Native]
	public enum NSUrlRequestNetworkServiceType : ulong {
		/// <summary>Traffic with no special service requirements.</summary>
		Default,
		/// <summary>Voice over IP control traffic.</summary>
		[Deprecated (PlatformName.MacOSX, 10, 15, message: "Use 'PushKit' framework instead.")]
		[Deprecated (PlatformName.iOS, 13, 0, message: "Use 'PushKit' framework instead.")]
		[Deprecated (PlatformName.TvOS, 13, 0, message: "Use 'PushKit' framework instead.")]
		[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'PushKit' framework instead.")]
		VoIP,
		/// <summary>Video traffic.</summary>
		Video,
		/// <summary>Background traffic.</summary>
		Background,
		/// <summary>Voice traffic.</summary>
		Voice,
		/// <summary>Data traffic that needs a quick response, such as a request triggered by user input.</summary>
		ResponsiveData = 6,
		/// <summary>Streaming audio or video traffic.</summary>
		AVStreaming = 8,
		/// <summary>Time-sensitive audio or video traffic, such as an interactive media stream.</summary>
		ResponsiveAV = 9,
		/// <summary>Traffic used to set up or manage voice or video calls.</summary>
		CallSignaling = 11,
	}

	/// <summary>A flagging enumeration that specifies sorting options in calls to <see cref="NSMutableOrderedSet.Sort" />.</summary>
	[Flags]
	[Native]
	public enum NSSortOptions : ulong {
		/// <summary>Requests a concurrent sort. The comparison must be safe to call concurrently.</summary>
		Concurrent = 1 << 0,
		/// <summary>Performs a stable sort, which keeps the original order of elements that compare as equal.</summary>
		Stable = 1 << 4,
	}

	/// <summary>A flagging enumeration that can be used with the <see cref="Foundation.NSData(Foundation.NSData,Foundation.NSDataBase64DecodingOptions)" /> constructor.</summary>
	[Flags]
	[Native]
	public enum NSDataBase64DecodingOptions : ulong {
		/// <summary>Uses no special options.</summary>
		None = 0,
		/// <summary>Skips characters that are not valid Base64 characters, such as line breaks.</summary>
		IgnoreUnknownCharacters = 1,
	}

	/// <summary>A flagging enumeration that can be used to specify options for <see cref="Foundation.NSData.GetBase64EncodedData(Foundation.NSDataBase64EncodingOptions)" /> and <see cref="Foundation.NSData.GetBase64EncodedString(Foundation.NSDataBase64EncodingOptions)" />.</summary>
	[Flags]
	[Native]
	public enum NSDataBase64EncodingOptions : ulong {
		/// <summary>Does not insert line breaks.</summary>
		None = 0,
		/// <summary>Inserts a line break every 64 characters.</summary>
		SixtyFourCharacterLineLength = 1,
		/// <summary>Inserts a line break every 76 characters.</summary>
		SeventySixCharacterLineLength = 1 << 1,
		/// <summary>Ends lines with a carriage return. If no line ending is specified, lines end with a carriage return and a line feed.</summary>
		EndLineWithCarriageReturn = 1 << 4,
		/// <summary>Ends lines with a line feed. If no line ending is specified, lines end with a carriage return and a line feed.</summary>
		EndLineWithLineFeed = 1 << 5,
	}

	/// <summary>Specifies how a delegate responds to an authentication challenge.</summary>
	/// <remarks>
	///       <para>Instances of this type are passed as an argument to the completion handler callback in <see cref="Foundation.NSUrlSessionDelegate.DidReceiveChallenge(Foundation.NSUrlSession,Foundation.NSUrlAuthenticationChallenge,System.Action{Foundation.NSUrlSessionAuthChallengeDisposition,Foundation.NSUrlCredential})" /> and its overrides.</para>
	///     </remarks>
	[Native]
	public enum NSUrlSessionAuthChallengeDisposition : long {
		/// <summary>Uses the supplied credential, which may be <see langword="null" />.</summary>
		UseCredential = 0,
		/// <summary>Handles the challenge as if the delegate did not implement the method. The supplied credential is ignored.</summary>
		PerformDefaultHandling = 1,
		/// <summary>Cancels the entire request. The supplied credential is ignored.</summary>
		CancelAuthenticationChallenge = 2,
		/// <summary>Rejects this challenge, and calls the delegate again with the next authentication protection space. The supplied credential is ignored.</summary>
		RejectProtectionSpace = 3,
	}

	/// <summary>An enumeration whose values specify the state of a <see cref="NSUrlSessionTask" />.</summary>
	[Native]
	public enum NSUrlSessionTaskState : long {
		/// <summary>The task is running.</summary>
		Running = 0,
		/// <summary>The task is suspended.</summary>
		Suspended = 1,
		/// <summary>Cancellation was requested. The delegate may or may not have been told that the task completed.</summary>
		Canceling = 2,
		/// <summary>The task has completed.</summary>
		Completed = 3,
	}

	/// <summary>Specifies how a data task continues after it receives a response.</summary>
	/// <remarks>A value of this type is passed to the completion handler of the <see cref="Foundation.NSUrlSessionDataDelegate.DidReceiveResponse(Foundation.NSUrlSession,Foundation.NSUrlSessionDataTask,Foundation.NSUrlResponse,System.Action{Foundation.NSUrlSessionResponseDisposition})" /> method.</remarks>
	[Native]
	public enum NSUrlSessionResponseDisposition : long {
		/// <summary>Cancels the load, like canceling the task.</summary>
		Cancel = 0,
		/// <summary>Continues the load as a data task.</summary>
		Allow = 1,
		/// <summary>Converts the task into a download task.</summary>
		BecomeDownload = 2,
		/// <summary>Converts the task into a stream task.</summary>
		BecomeStream = 3,
	}

	/// <summary>An enumeration whose values specify why a data transfer was cancelled.</summary>
	[Native]
	public enum NSUrlErrorCancelledReason : long {
		/// <summary>The user force-quit the app.</summary>
		UserForceQuitApplication,
		/// <summary>The user turned off background updates for the app.</summary>
		BackgroundUpdatesDisabled,
		/// <summary>The system no longer has enough resources to run the background task.</summary>
		InsufficientSystemResources,
	}

	/// <summary>Specifies options for activities reported to <see cref="NSProcessInfo" />.</summary>
	[Flags]
	public enum NSActivityOptions : ulong {
		/// <summary>Prevents idle display sleep while the activity is in progress.</summary>
		IdleDisplaySleepDisabled = 1UL << 40,
		/// <summary>Prevents idle system sleep while the activity is in progress.</summary>
		IdleSystemSleepDisabled = 1UL << 20,
		/// <summary>Prevents sudden termination of the app during the activity.</summary>
		SuddenTerminationDisabled = 1UL << 14,
		/// <summary>Prevents automatic termination of the app during the activity.</summary>
		AutomaticTerminationDisabled = 1UL << 15,
		/// <summary>Emits signposts at the beginning and end of the activity to track animation work.</summary>
		[TV (16, 0), Mac (13, 0), iOS (16, 0), MacCatalyst (16, 0)]
		AnimationTrackingEnabled = 1uL << 45,
		/// <summary>Emits signposts at the beginning and end of the activity to track general work.</summary>
		[TV (16, 0), Mac (13, 0), iOS (16, 0), MacCatalyst (16, 0)]
		TrackingEnabled = 1uL << 46,
		/// <summary>Combines <see cref="UserInitiated" /> and <see cref="LatencyCritical" /> for time-sensitive user-initiated work.</summary>
		[TV (16, 0), Mac (13, 0), iOS (16, 0), MacCatalyst (16, 0)]
		UserInteractive = (UserInitiated | LatencyCritical),
		/// <summary>Indicates work that directly responds to a user request. Prevents idle system sleep, sudden termination, and automatic termination during the activity.</summary>
		UserInitiated = 0x00FFFFFFUL | IdleSystemSleepDisabled,
		/// <summary>Indicates that the app started the work without a direct user request.</summary>
		Background = 0x000000ffUL,
		/// <summary>Requests the highest available timer and I/O precision for the activity.</summary>
		LatencyCritical = 0xFF00000000UL,
		/// <summary>Uses the <see cref="UserInitiated" /> options without preventing idle system sleep.</summary>
		InitiatedAllowingIdleSystemSleep = UserInitiated & ~IdleSystemSleepDisabled,
	}

	/// <summary>Specifies styles for time-zone names.</summary>
	[Native]
	public enum NSTimeZoneNameStyle : long {
		/// <summary>The standard name, such as "Central Standard Time".</summary>
		Standard,
		/// <summary>The abbreviated standard name, such as "CST".</summary>
		ShortStandard,
		/// <summary>The daylight saving time name, such as "Central Daylight Time".</summary>
		DaylightSaving,
		/// <summary>The abbreviated daylight saving time name, such as "CDT".</summary>
		ShortDaylightSaving,
		/// <summary>The generic name, such as "Central Time".</summary>
		Generic,
		/// <summary>The abbreviated generic name, such as "CT".</summary>
		ShortGeneric,
	}

	/// <summary>Enumerates errors relating to <see cref="Foundation.NSItemProvider" /> methods.</summary>
	[Native]
	public enum NSItemProviderErrorCode : long {
		/// <summary>An unknown error occurred.</summary>
		Unknown = -1,
		/// <summary>No error occurred.</summary>
		None = 0,
		/// <summary>The item could not be loaded.</summary>
		ItemUnavailable = -1000,
		/// <summary>The item was loaded, but it is not of the expected class.</summary>
		UnexpectedValueClass = -1100,
		/// <summary>The item could not be converted to the requested class.</summary>
		UnavailableCoercion = -1200,
	}

	/// <summary>Enumerates <see cref="Foundation.NSDateComponentsFormatter" /> output styles.</summary>
	[Native]
	public enum NSDateComponentsFormatterUnitsStyle : long {
		/// <summary>Uses a positional format, such as "1:10". It may fall back to abbreviated units in some cases, such as "3d".</summary>
		Positional = 0,
		/// <summary>Uses abbreviated units, such as "1h 10m".</summary>
		Abbreviated,
		/// <summary>Uses short unit names, such as "1 hr, 10 min".</summary>
		Short,
		/// <summary>Uses full unit names, such as "1 hour, 10 minutes".</summary>
		Full,
		/// <summary>Spells out the quantities and units, such as "One hour, ten minutes".</summary>
		SpellOut,
		/// <summary>Uses brief unit names, which are shorter than <see cref="Short" />, such as "1hr 10min".</summary>
		Brief,
	}

	/// <summary>Enumerates how zero values should be dealt with by a <see cref="Foundation.NSDateComponentsFormatter" />.</summary>
	[Flags]
	[Native]
	public enum NSDateComponentsFormatterZeroFormattingBehavior : ulong {
		/// <summary>Does not drop or pad any zero values.</summary>
		None = (0),
		/// <summary>Uses the default behavior: for positional units, drops leading zeros and pads other zeros; for all other styles, drops all zero units. A duration that is entirely zero still shows a zero value.</summary>
		Default = (1 << 0),
		/// <summary>Drops leading zero units, so "0h 10m" becomes "10m".</summary>
		DropLeading = (1 << 1),
		/// <summary>Drops zero units in the middle, so "1h 0m 10s" becomes "1h 10s".</summary>
		DropMiddle = (1 << 2),
		/// <summary>Drops trailing zero units, so "1h 0m" becomes "1h".</summary>
		DropTrailing = (1 << 3),
		/// <summary>Drops all zero units. A duration that is entirely zero still shows a zero value.</summary>
		DropAll = (DropLeading | DropMiddle | DropTrailing),
		/// <summary>Pads components with leading zeros as appropriate for the units style, so "1:0:10" becomes "01:00:10".</summary>
		Pad = (1 << 16),
	}

	/// <summary>Specifies the capitalization context for a formatted string.</summary>
	[Native]
	public enum NSFormattingContext : long {
		/// <summary>The capitalization context is unknown.</summary>
		Unknown = 0,
		/// <summary>Determines the capitalization automatically from where the formatted string is inserted into a larger string.</summary>
		Dynamic = 1,
		/// <summary>Uses capitalization for stand-alone use, such as an isolated name on a calendar page.</summary>
		Standalone = 2,
		/// <summary>Uses capitalization for a list or menu item.</summary>
		ListItem = 3,
		/// <summary>Uses capitalization for the beginning of a sentence.</summary>
		BeginningOfSentence = 4,
		/// <summary>Uses capitalization for the middle of a sentence.</summary>
		MiddleOfSentence = 5,
	}

	/// <summary>Enumerates the output styles of a <see cref="Foundation.NSDateIntervalFormatter" />.</summary>
	[Native]
	public enum NSDateIntervalFormatterStyle : ulong {
		/// <summary>Does not include the date or time component.</summary>
		None = 0,
		/// <summary>A short style, typically numeric only, such as "11/23/37" or "3:30 PM" in US English.</summary>
		Short = 1,
		/// <summary>A medium style, typically with abbreviated text, such as "Nov 23, 1937" or "3:30:32 PM" in US English.</summary>
		Medium = 2,
		/// <summary>A long style, typically with full text, such as "November 23, 1937" or "3:30:32 PM PST" in US English.</summary>
		Long = 3,
		/// <summary>A full style with all details, such as "Tuesday, November 23, 1937" or "3:30:42 PM Pacific Standard Time" in US English.</summary>
		Full = 4,
	}

	/// <summary>The unit to be used by a <see cref="Foundation.NSEnergyFormatter" />.</summary>
	[Native]
	public enum NSEnergyFormatterUnit : long {
		/// <summary>Joules.</summary>
		Joule = 11,
		/// <summary>Kilojoules.</summary>
		Kilojoule = 14,
		/// <summary>Calories, also called small calories.</summary>
		Calorie = (7 << 8) + 1,
		/// <summary>Kilocalories, also called large calories or food calories.</summary>
		Kilocalorie = (7 << 8) + 2,
	}

	/// <summary>Enumerates the style (desired length) of an <see cref="Foundation.NSLengthFormatter" />, <see cref="Foundation.NSEnergyFormatter" />, or <see cref="Foundation.NSMassFormatter" />.</summary>
	[Native]
	public enum NSFormattingUnitStyle : long {
		/// <summary>Uses abbreviated units without a space, such as "5kg".</summary>
		Short = 1,
		/// <summary>Uses abbreviated units, such as "5 kg".</summary>
		Medium,
		/// <summary>Uses full unit names, such as "5 kilograms".</summary>
		Long,
	}

	/// <summary>Enumerates mass units (lb, kg, stone).</summary>
	[Native]
	public enum NSMassFormatterUnit : long {
		/// <summary>Grams.</summary>
		Gram = 11,
		/// <summary>Kilograms.</summary>
		Kilogram = 14,
		/// <summary>Ounces.</summary>
		Ounce = (6 << 8) + 1,
		/// <summary>Pounds.</summary>
		Pound = (6 << 8) + 2,
		/// <summary>Stones.</summary>
		Stone = (6 << 8) + 3,
	}

	/// <summary>Enumerates units of length (foot, meter, etc.) for use with <see cref="Foundation.NSLengthFormatter" />.</summary>
	[Native]
	public enum NSLengthFormatterUnit : long {
		/// <summary>Millimeters.</summary>
		Millimeter = 8,
		/// <summary>Centimeters.</summary>
		Centimeter = 9,
		/// <summary>Meters.</summary>
		Meter = 11,
		/// <summary>Kilometers.</summary>
		Kilometer = 14,
		/// <summary>Inches.</summary>
		Inch = (5 << 8) + 1,
		/// <summary>Feet.</summary>
		Foot = (5 << 8) + 2,
		/// <summary>Yards.</summary>
		Yard = (5 << 8) + 3,
		/// <summary>Miles.</summary>
		Mile = (5 << 8) + 4,
	}

	/// <summary>Enumerates QoS values for use with <see cref="Foundation.NSOperation" /> objects and <see cref="Foundation.NSOperationQueue" /> objects.</summary>
	[Native]
	public enum NSQualityOfService : long {
		/// <summary>Work that directly involves updating the user interface, such as handling events or drawing.</summary>
		UserInteractive = 33,
		/// <summary>Work that the user started and is waiting for.</summary>
		UserInitiated = 25,
		/// <summary>Work that the user is not actively waiting for, such as a long download.</summary>
		Utility = 17,
		/// <summary>Work that is not visible to the user, such as indexing or backups.</summary>
		Background = 9,
		/// <summary>Lets the system infer the quality of service from other sources. When nothing else applies, the level is between <see cref="UserInitiated" /> and <see cref="Utility" />.</summary>
		Default = -1,
	}

	/// <summary>Describes the system's thermal state as reported by <see cref="NSProcessInfo" />.</summary>
	[Native]
	public enum NSProcessInfoThermalState : long {
		/// <summary>Thermal pressure is within normal limits. This value is also reported when the thermal state is unknown or unsupported.</summary>
		Nominal,
		/// <summary>Fans may become audible on systems that have them. Defer work the user does not need to see.</summary>
		Fair,
		/// <summary>Thermal pressure is high. Reduce work that consumes significant power.</summary>
		Serious,
		/// <summary>Thermal pressure is severe. Reduce work to the minimum needed.</summary>
		Critical,
	}

	/// <summary>Defines constants defining the relationship between a directory and an item.</summary>
	[Native]
	public enum NSUrlRelationship : long {
		/// <summary>The directory contains the item, directly or in a subdirectory.</summary>
		Contains,
		/// <summary>The directory and the item are the same.</summary>
		Same,
		/// <summary>The directory does not contain the item, and they are not the same.</summary>
		Other,
	}

	// NSTextCheckingResult.h:typedef NS_OPTIONS(uint64_t, NSTextCheckingType)
	/// <summary>Specifies the kinds of text checking to perform, such as spell checking or data detection.</summary>
	[Flags]
	public enum NSTextCheckingType : ulong {
		/// <summary>Detects the language and script of the text.</summary>
		Orthography = 1 << 0,
		/// <summary>Checks spelling.</summary>
		Spelling = 1 << 1,
		/// <summary>Checks grammar.</summary>
		Grammar = 1 << 2,
		/// <summary>Detects dates.</summary>
		Date = 1 << 3,
		/// <summary>Detects postal addresses.</summary>
		Address = 1 << 4,
		/// <summary>Detects links, such as URLs and email addresses.</summary>
		Link = 1 << 5,
		/// <summary>Finds straight quotation marks to replace with typographic quotation marks.</summary>
		Quote = 1 << 6,
		/// <summary>Finds hyphens to replace with dashes.</summary>
		Dash = 1 << 7,
		/// <summary>Finds text to replace according to replacement rules, such as replacing "(c)" with "©".</summary>
		Replacement = 1 << 8,
		/// <summary>Finds misspelled words and suggests corrections.</summary>
		Correction = 1 << 9,
		/// <summary>Finds matches of a regular expression.</summary>
		RegularExpression = 1 << 10,
		/// <summary>Detects phone numbers.</summary>
		PhoneNumber = 1 << 11,
		/// <summary>Detects transit information, such as flight numbers.</summary>
		TransitInformation = 1 << 12,
	}

	// NSTextCheckingResult.h:typedef uint64_t NSTextCheckingTypes;
	/// <summary>Specifies combinations of text checking types.</summary>
	public enum NSTextCheckingTypes : ulong {
		/// <summary>All the checking types defined by the system, which use the lower 32 bits.</summary>
		AllSystemTypes = 0xffffffff,
		/// <summary>All the custom checking types, which use the upper 32 bits. Apps can use these bits for their own purposes.</summary>
		AllCustomTypes = 0xffffffff00000000,
		/// <summary>All system and custom checking types.</summary>
		AllTypes = 0xffffffffffffffff,
	}

	/// <summary>Defines options for use with <see cref="Foundation.NSRegularExpression" /> objects.</summary>
	[Native]
	[Flags]
	public enum NSRegularExpressionOptions : ulong {
		/// <summary>Matches letters without regard to case.</summary>
		CaseInsensitive = 1 << 0,
		/// <summary>Ignores unescaped whitespace and permits <c>#</c> comments in the pattern.</summary>
		AllowCommentsAndWhitespace = 1 << 1,
		/// <summary>Treats the entire pattern as literal text rather than regular expression syntax.</summary>
		IgnoreMetacharacters = 1 << 2,
		/// <summary>Allows <c>.</c> to match line separators as well as other characters.</summary>
		DotMatchesLineSeparators = 1 << 3,
		/// <summary>Allows <c>^</c> and <c>$</c> to match the start and end of individual lines, not just the input.</summary>
		AnchorsMatchLines = 1 << 4,
		/// <summary>Recognizes only the line feed character as a line separator.</summary>
		UseUnixLineSeparators = 1 << 5,
		/// <summary>Uses Unicode word boundary rules for <c>\b</c>.</summary>
		UseUnicodeWordBoundaries = 1 << 6,
	}

	/// <summary>Enumerates options for use with <see cref="Foundation.NSRegularExpression" /> regular expression objects.</summary>
	[Native]
	[Flags]
	public enum NSMatchingOptions : ulong {
		/// <summary>Calls the block periodically during long-running match operations.</summary>
		ReportProgress = 1 << 0,
		/// <summary>Calls the block once after matching has completed.</summary>
		ReportCompletion = 1 << 1,
		/// <summary>Matches only at the start of the search range.</summary>
		Anchored = 1 << 2,
		/// <summary>Allows matching to look beyond the bounds of the search range, for example for lookahead and lookbehind.</summary>
		WithTransparentBounds = 1 << 3,
		/// <summary>Prevents <c>^</c> and <c>$</c> from automatically matching the start and end of the search range.</summary>
		WithoutAnchoringBounds = 1 << 4,
	}

	/// <summary>Enumerates flags for use with the <see cref="Foundation.NSMatchEnumerator" /> delegate.</summary>
	[Native]
	[Flags]
	public enum NSMatchingFlags : ulong {
		/// <summary>The block was called to report progress during a long-running match operation.</summary>
		Progress = 1 << 0,
		/// <summary>The block was called after matching has completed.</summary>
		Completed = 1 << 1,
		/// <summary>The match operation reached the end of the search range.</summary>
		HitEnd = 1 << 2,
		/// <summary>The current match depended on the location of the end of the search range.</summary>
		RequiredEnd = 1 << 3,
		/// <summary>Matching failed because of an internal error.</summary>
		InternalError = 1 << 4,
	}

	/// <summary>Contains a constant that, if specified, indicates that the phonetic representation of a name should be formatted, rather than the name object's own components.</summary>
	[Native]
	[Flags]
	public enum NSPersonNameComponentsFormatterOptions : ulong {
		/// <summary>Value that indicates that the phonetic representation of a name should be formatted, rather than the name object's own components.</summary>
		Phonetic = (1 << 1),
	}

	/// <summary>Enumerates values that control the way that names are displayed.</summary>
	[Native]
	public enum NSPersonNameComponentsFormatterStyle : long {
		/// <summary>Display a medium-length representation of the name. Equivalent to <c>Medium</c>.</summary>
		Default = 0,
		/// <summary>Display a shortened form of the name by abbreviating or omitting various, user-specified, components.</summary>
		Short,
		/// <summary>Display a medium-length representation of the name. Equivalent to <c>Default</c>.</summary>
		Medium,
		/// <summary>Use all available name components, except for the nickname, to display the name.</summary>
		Long,
		/// <summary>Display the most abbreviated form of the name.</summary>
		Abbreviated,
	}

	/// <summary>Enumerates the manner in which a <see cref="Foundation.NSCoder" /> fails. (See <see cref="Foundation.NSCoder.DecodingFailurePolicy" />)</summary>
	[Native]
	public enum NSDecodingFailurePolicy : long {
		/// <summary>Raises an exception when decoding fails.</summary>
		RaiseException,
		/// <summary>Stores the failure in <see cref="NSCoder.Error" /> and stops further decoding, returning <see langword="null" /> or zero values instead.</summary>
		SetErrorAndReturn,
	}

	/// <summary>A flagging enumeration of formatting options for use with <see cref="Foundation.NSIso8601DateFormatter" />.</summary>
	/// <remarks>
	///       <para>It is often easier to code a format by removing flags from <see cref="Foundation.NSIso8601DateFormatOptions.InternetDateTime" /> such as:</para>
	///       <example>
	///         <code lang="csharp lang-csharp"><![CDATA[
	/// fmt.FormatOptions = fmt.FormatOptions & ~NSIso8601DateFormatOptions.Day
	/// var s = fmt.StringFor(d); //"2016-08T23:15:36Z"          
	///           ]]></code>
	///       </example>
	///     </remarks>
	[Native]
	[Flags]
	public enum NSIso8601DateFormatOptions : ulong {
		/// <summary>Includes the year in the string.</summary>
		Year = 1 << 0,
		/// <summary>Includes the month in the string.</summary>
		Month = 1 << 1,
		/// <summary>Includes the week of the year in the string (e.g., "W33").</summary>
		WeekOfYear = 1 << 2,
		/// <summary>Includes the day in the string.</summary>
		Day = 1 << 4,
		/// <summary>Includes the time in the string.</summary>
		Time = 1 << 5,
		/// <summary>Includes the timezone in the string.</summary>
		TimeZone = 1 << 6,
		/// <summary>Puts a space between the date and the time.</summary>
		SpaceBetweenDateAndTime = 1 << 7,
		/// <summary>Separates date components with a dash.</summary>
		DashSeparatorInDate = 1 << 8,
		/// <summary>Puts a colon between time components</summary>
		ColonSeparatorInTime = 1 << 9,
		/// <summary>Puts a colon in the time zone offset, such as <c>+08:00</c>.</summary>
		ColonSeparatorInTimeZone = 1 << 10,
		/// <summary>Includes fractional seconds in the time.</summary>
		FractionalSeconds = 1 << 11,
		/// <summary>Includes the date in the string.</summary>
		FullDate = Year | Month | Day | DashSeparatorInDate,
		/// <summary>Includes the time in the string.</summary>
		FullTime = Time | ColonSeparatorInTime | TimeZone | ColonSeparatorInTimeZone,
		/// <summary>The standard ISO-8601 format (<c>yyyy-MM-ddTHH:mm:ssZ</c>).</summary>
		InternetDateTime = FullDate | FullTime,
	}

	/// <summary>Enumerates the way a network resource might be loaded.</summary>
	[Native]
	public enum NSUrlSessionTaskMetricsResourceFetchType : long {
		/// <summary>The manner of the resource loading is not known.</summary>
		Unknown,
		/// <summary>The resource was retrieved via a network connection.</summary>
		NetworkLoad,
		/// <summary>The resource was pushed from a server.</summary>
		[Deprecated (PlatformName.iOS, 18, 4, message: "Not supported in iOS 17+.")] // message mentions one OS version and the actual deprecation OS version don't match, but that's what the headers do.
		[Deprecated (PlatformName.TvOS, 18, 4, message: "Not supported in tvOS 17+.")] // message mentions one OS version and the actual deprecation OS version don't match, but that's what the headers do.
		[Deprecated (PlatformName.MacCatalyst, 18, 4, message: "Not supported in Mac Catalyst 17+.")] // message mentions one OS version and the actual deprecation OS version don't match, but that's what the headers do.
		[Deprecated (PlatformName.MacOSX, 15, 4, message: "Not supported in macOS 14+.")] // message mentions one OS version and the actual deprecation OS version don't match, but that's what the headers do.
		ServerPush,
		/// <summary>The resource was retrieved from a local cache.</summary>
		LocalCache,
	}

	/// <summary>Specifies how an <see cref="NSMeasurementFormatter" /> chooses and displays units.</summary>
	[Native]
	[Flags]
	public enum NSMeasurementFormatterUnitOptions : ulong {
		/// <summary>Keeps the supplied unit instead of converting to the locale's preferred unit.</summary>
		ProvidedUnit = (1 << 0),
		/// <summary>Chooses a unit appropriate to the magnitude in the locale's preferred measurement system. Combine with <see cref="ProvidedUnit" /> to scale within the supplied unit's measurement system.</summary>
		NaturalScale = (1 << 1),
		/// <summary>Displays the degree sign but omits the temperature unit letter, such as C or F.</summary>
		TemperatureWithoutUnit = (1 << 2),
	}


	/// <summary>Specifies which processes can access a representation registered with an <see cref="NSItemProvider" />.</summary>
	[Native]
	public enum NSItemProviderRepresentationVisibility : long {
		/// <summary>Any process can access the representation.</summary>
		All = 0,
		/// <summary>Only processes from the same developer team can access the representation.</summary>
		[NoMac]
		Team = 1,
		/// <summary>Only processes in the same app group can access the representation.</summary>
		[NoiOS, NoTV]
		[NoMacCatalyst]
		Group = 2,
		/// <summary>Only the process that registered the representation can access it.</summary>
		OwnProcess = 3,
	}

	/// <summary>Specifies how an item provider supplies a file.</summary>
	[Native]
	public enum NSItemProviderFileOptions : long {
		/// <summary>Opens the file in place instead of copying it.</summary>
		OpenInPlace = 1,
	}

	/// <summary>Enumerate the linguistic units recognized by the <see cref="Foundation.NSLinguisticTagger" /> class.</summary>
	[Native]
	public enum NSLinguisticTaggerUnit : long {
		/// <summary>Tags individual words.</summary>
		Word,
		/// <summary>Tags sentences.</summary>
		Sentence,
		/// <summary>Tags paragraphs.</summary>
		Paragraph,
		/// <summary>Tags the whole document.</summary>
		Document,
	}

	/// <summary>Specifies how a URL session task delegate responds when a delayed request is about to start.</summary>
	[Native]
	public enum NSUrlSessionDelayedRequestDisposition : long {
		/// <summary>Starts the task with its original request and ignores any replacement request.</summary>
		ContinueLoading = 0,
		/// <summary>Starts the task with the supplied non-null request. Cellular, expensive, and constrained network access settings still come from the original request.</summary>
		UseNewRequest = 1,
		/// <summary>Cancels the task and ignores any replacement request.</summary>
		Cancel = 2,
	}

	/// <summary>Enumerates the options for an XPC connection.</summary>
	[Native]
	public enum NSXpcConnectionOptions : ulong {
		/// <summary>The connection is to a privileged helper tool.</summary>
		Privileged = (1 << 12),
	}

	/// <summary>Enumerates the data protection levels of a file.</summary>
	public enum NSFileProtectionType {
		/// <summary>The file is only accessible while the device is unlocked.</summary>
		[Field ("NSFileProtectionComplete")]
		Complete,
		/// <summary>The file can be accessed after the device locks, if it was opened while the device was unlocked.</summary>
		[Field ("NSFileProtectionCompleteUnlessOpen")]
		CompleteUnlessOpen,
		/// <summary>The file isn't accessible until the user has unlocked the device for the first time after it started.</summary>
		[Field ("NSFileProtectionCompleteUntilFirstUserAuthentication")]
		CompleteUntilFirstUserAuthentication,
		/// <summary>The file has no special protection.</summary>
		[Field ("NSFileProtectionNone")]
		None,
		/// <summary>The file is only accessible while the user is active on the device.</summary>
		[TV (17, 0), NoMac, iOS (17, 0)]
		[Field ("NSFileProtectionCompleteWhenUserInactive")]
		CompleteWhenUserInactive,
	}
}
