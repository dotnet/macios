using CoreFoundation;

namespace OSLog {

	/// <summary>Enumerates the severity levels of a log entry.</summary>
	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	enum OSLogEntryLogLevel : long {
		/// <summary>The level isn't defined.</summary>
		Undefined,
		/// <summary>A debugging message.</summary>
		Debug,
		/// <summary>An informational message.</summary>
		Info,
		/// <summary>A message about a normal but significant condition.</summary>
		Notice,
		/// <summary>An error message.</summary>
		Error,
		/// <summary>A message about a fault in the system or app.</summary>
		Fault,
	}

	/// <summary>Enumerates the types of signpost log entries.</summary>
	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	enum OSLogEntrySignpostType : long {
		/// <summary>The type isn't defined.</summary>
		Undefined,
		/// <summary>The start of an interval.</summary>
		IntervalBegin,
		/// <summary>The end of an interval.</summary>
		IntervalEnd,
		/// <summary>A single event.</summary>
		Event,
	}

	/// <summary>Enumerates how long the system tries to keep a log entry in the log store.</summary>
	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	enum OSLogEntryStoreCategory : long {
		/// <summary>The category isn't defined.</summary>
		Undefined,
		/// <summary>The entry is metadata.</summary>
		Metadata,
		/// <summary>The system keeps the entry for a short time.</summary>
		ShortTerm,
		/// <summary>The system keeps the entry for a long time, with the duration chosen automatically.</summary>
		LongTermAuto,
		/// <summary>The system tries to keep the entry for about 1 day.</summary>
		LongTerm1,
		/// <summary>The system tries to keep the entry for about 3 days.</summary>
		LongTerm3,
		/// <summary>The system tries to keep the entry for about 7 days.</summary>
		LongTerm7,
		/// <summary>The system tries to keep the entry for about 14 days.</summary>
		LongTerm14,
		/// <summary>The system tries to keep the entry for about 30 days.</summary>
		LongTerm30,
	}

	/// <summary>Enumerates the options for enumerating log entries.</summary>
	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Flags]
	[Native]
	enum OSLogEnumeratorOptions : ulong {
		/// <summary>Enumerates the entries in reverse order.</summary>
		Reverse = 0x1,
	}

	/// <summary>Enumerates the categories of the argument of a log message component.</summary>
	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	enum OSLogMessageComponentArgumentCategory : long {
		/// <summary>The category isn't defined.</summary>
		Undefined,
		/// <summary>Binary data.</summary>
		Data,
		/// <summary>A double-precision floating-point number.</summary>
		Double,
		/// <summary>A signed 64-bit integer.</summary>
		Int64,
		/// <summary>A string.</summary>
		String,
		/// <summary>An unsigned 64-bit integer.</summary>
		UInt64,
	}

	/// <summary>Enumerates the scopes of a log store.</summary>
	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Native]
	enum OSLogStoreScope : long {
		/// <summary>The log entries of the whole system.</summary>
#if XAMCORE_5_0
		[NoTV, NoiOS, NoMacCatalyst]
#endif
#if !MONOMAC
		[Obsolete ("Not available on the current platform.")]
#endif
		System = 0,
		/// <summary>The log entries of the current process.</summary>
		CurrentProcessIdentifier = 1,
	}


	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Protocol]
	interface OSLogEntryFromProcess {

		[Abstract]
		[Export ("activityIdentifier")]
		ulong ActivityIdentifier { get; }

		[Abstract]
		[Export ("process")]
		string Process { get; }

		[Abstract]
		[Export ("processIdentifier")]
		int ProcessIdentifier { get; }

		[Abstract]
		[Export ("sender")]
		string Sender { get; }

		[Abstract]
		[Export ("threadIdentifier")]
		ulong ThreadIdentifier { get; }
	}

	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[Protocol]
	interface OSLogEntryWithPayload {

		[Abstract]
		[Export ("category")]
		string Category { get; }

		[Abstract]
		[Export ("components")]
		OSLogMessageComponent [] Components { get; }

		[Abstract]
		[Export ("formatString")]
		string FormatString { get; }

		[Abstract]
		[Export ("subsystem")]
		string Subsystem { get; }
	}

	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface OSLogEntry {

		[Export ("composedMessage")]
		string ComposedMessage { get; }

		[Export ("date")]
		NSDate Date { get; }

		[Export ("storeCategory")]
		OSLogEntryStoreCategory StoreCategory { get; }
	}

	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (OSLogEntry))]
	[DisableDefaultCtor]
	interface OSLogEntryActivity : OSLogEntryFromProcess {

		[Export ("parentActivityIdentifier")]
		ulong ParentActivityIdentifier { get; }
	}

	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (OSLogEntry))]
	[DisableDefaultCtor]
	interface OSLogEntryBoundary {
	}

	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (OSLogEntry))]
	[DisableDefaultCtor]
	interface OSLogEntryLog : OSLogEntryFromProcess, OSLogEntryWithPayload {

		[Export ("level")]
		OSLogEntryLogLevel Level { get; }
	}

	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (OSLogEntry))]
	[DisableDefaultCtor]
	interface OSLogEntrySignpost : OSLogEntryFromProcess, OSLogEntryWithPayload {

		[Export ("signpostIdentifier")]
		ulong SignpostIdentifier { get; }

		[Export ("signpostName")]
		string SignpostName { get; }

		[Export ("signpostType")]
		OSLogEntrySignpostType SignpostType { get; }
	}

	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSEnumerator))]
	[DisableDefaultCtor]
	interface OSLogEnumerator {
	}

	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface OSLogMessageComponent : NSSecureCoding {

		[Export ("formatSubstring")]
		string FormatSubstring { get; }

		[Export ("placeholder")]
		string Placeholder { get; }

		[Export ("argumentCategory")]
		OSLogMessageComponentArgumentCategory ArgumentCategory { get; }

		[NullAllowed, Export ("argumentDataValue")]
		NSData ArgumentDataValue { get; }

		[Export ("argumentDoubleValue")]
		double ArgumentDoubleValue { get; }

		[Export ("argumentInt64Value")]
		long ArgumentInt64Value { get; }

		[NullAllowed, Export ("argumentNumberValue")]
		NSNumber ArgumentNumberValue { get; }

		[NullAllowed, Export ("argumentStringValue")]
		string ArgumentStringValue { get; }

		[Export ("argumentUInt64Value")]
		ulong ArgumentUInt64Value { get; }
	}

	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface OSLogPosition {
	}

	[TV (15, 0), iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor] // init was added only on macos 12
	interface OSLogStore {

		[Deprecated (PlatformName.MacOSX, 12, 0, "Use one of the factory methods instead.")]
		[Deprecated (PlatformName.MacCatalyst, 12, 0, "Use one of the factory methods instead.")]
		[NoTV, NoiOS, MacCatalyst (15, 0)]
		[Export ("init")]
		NativeHandle Constructor ();

		[NoTV, NoiOS, MacCatalyst (15, 0)]
		[Static]
		[Export ("localStoreAndReturnError:")]
		[return: NullAllowed]
		OSLogStore CreateLocalStore ([NullAllowed] out NSError error);

		[Static]
		[Export ("storeWithURL:error:")]
		[return: NullAllowed]
		OSLogStore CreateStore (NSUrl url, [NullAllowed] out NSError error);

		[MacCatalyst (13, 1)]
		[Static]
		[Export ("storeWithScope:error:")]
		[return: NullAllowed]
		OSLogStore CreateStore (OSLogStoreScope scope, [NullAllowed] out NSError error);

		[Export ("entriesEnumeratorWithOptions:position:predicate:error:")]
		[return: NullAllowed]
		OSLogEnumerator GetEntriesEnumerator (OSLogEnumeratorOptions options, [NullAllowed] OSLogPosition position, [NullAllowed] NSPredicate predicate, [NullAllowed] out NSError error);

		[Export ("entriesEnumeratorAndReturnError:")]
		[return: NullAllowed]
		OSLogEnumerator GetEntriesEnumerator ([NullAllowed] out NSError error);

		[Export ("positionWithDate:")]
		OSLogPosition GetPosition (NSDate date);

		/// <summary>Gets the position with time interval since end.</summary>
		/// <param name="seconds">The duration, in seconds.</param>
		[Export ("positionWithTimeIntervalSinceEnd:")]
		OSLogPosition GetPositionWithTimeIntervalSinceEnd (double seconds);

		/// <summary>Gets the position with time interval since latest boot.</summary>
		/// <param name="seconds">The duration, in seconds.</param>
		[Export ("positionWithTimeIntervalSinceLatestBoot:")]
		OSLogPosition GetPositionWithTimeIntervalSinceLatestBoot (double seconds);
	}
}
