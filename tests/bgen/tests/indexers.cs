// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using Foundation;

#nullable enable

namespace IndexerTests {
	[BaseType (typeof (NSObject))]
	interface WrappedIndexers {
		[Export ("valueAtIndex:")]
		int GetValue (int index);

		[Export ("setValue:atIndex:")]
		void SetValue (int value, int index);

		/// <summary>Gets or sets the value at the specified index.</summary>
		/// <param name="index">The index of the value.</param>
		[Abstract]
		int this [int index] {
			[Wrap ("GetValue (index)")]
			get;
			[Wrap ("SetValue (value, index)")]
			set;
		}

		[Export ("objectForKey:")]
		[return: NullAllowed]
		NSObject GetObject ([NullAllowed] string key);

		[Export ("setObject:forKey:")]
		void SetObject ([NullAllowed] NSObject value, [NullAllowed] string key);

		[NullAllowed]
		NSObject this [[NullAllowed] string @event] {
			[Wrap ("GetObject (@event)")]
			get;
			[Wrap ("SetObject (value, @event)")]
			set;
		}

		[Export ("cellAtRow:column:")]
		string GetCell (int row, int column);

		string this [int row, int column] {
			[Wrap ("GetCell (row, column)")]
			get;
		}

		int this [params string? [] indices] {
			[Wrap ("indices.Length")]
			get;
			[Wrap ("SetValue (value, indices.Length)")]
			set;
		}

		int this [double index] {
			[Wrap ("SetValue (value, (int) index)")]
			set;
		}

		int this [char index] {
			[Wrap ("GetValue (index)")]
			get;
			[NotImplemented ("Read-only indexer")]
			set;
		}

		int this [float index] {
			[NotImplemented]
			set;
		}

		[NullAllowed]
		NSObject this [string key, int index] {
			[Wrap ("SetObject (value, key)")]
			set;
		}

		NSObject this [[NullAllowed] string key, long index] {
			[Wrap ("SetObject (value, key)")]
			set;
		}

		string? [] this [short index] {
			[Wrap ("new string? [] { null }")]
			get;
			[NotImplemented]
			set;
		}
	}

	[BaseType (typeof (WrappedIndexers))]
	interface DerivedIndexers {
		[New]
		int this [int index] {
			[Wrap ("GetValue (index)")]
			get;
		}

		string this [nuint index] {
			[Wrap ("GetCell ((int) index, 0)")]
			get;
		}
	}

	[BaseType (typeof (NSObject))]
	interface NullableContextIndexers {
		int this [string? key] {
			[Wrap ("key?.Length ?? 0")]
			get;
			[NotImplemented]
			set;
		}

		int this [string? []? keys] {
			[Wrap ("keys?.Length ?? 0")]
			get;
			[NotImplemented]
			set;
		}

		int this [string? key, string requiredKey] {
			[Wrap ("requiredKey.Length")]
			get;
		}
	}

	[Protocol]
	interface IndexedProtocol {
		[Export ("protocolValueAtIndex:")]
		int GetProtocolValue (int index);

		int this [int index] {
			[Wrap ("GetProtocolValue (index)")]
			get;
		}

		int this [nuint index] {
			[Wrap ("GetProtocolValue ((int) index)")]
			get;
		}

		int this [float index] {
			[NotImplemented]
			set;
		}
	}

	[Protocol]
	interface OverlappingIndexedProtocol {
		int this [nuint index] {
			[Wrap ("(int) index")]
			get;
		}

		int this [short index] {
			[Wrap ("index")]
			get;
		}
	}

	[BaseType (typeof (NSObject))]
	interface ProtocolIndexers : IndexedProtocol, OverlappingIndexedProtocol {
		[Export ("classValueAtIndex:")]
		int GetClassValue (int index);

		int this [int index] {
			[Wrap ("GetClassValue (index)")]
			get;
		}

		int this [char index] {
			[Wrap ("index")]
			get;
		}
	}

	[Model]
	[BaseType (typeof (NSObject))]
	interface IndexerModel {
		[Export ("value")]
		int Value { get; set; }
	}

	[BaseType (typeof (IndexerModel))]
	interface ModelIndexers {
		int this [int index] {
			[Wrap ("Value")]
			get;
		}
	}
}
