// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using Foundation;

namespace Propagation {
	[BaseType (typeof (NSObject))]
	interface Base {
		[PropagateToSubclasses]
		[Static]
		[Export ("isSupported")]
		bool IsSupported { get; }

		[PropagateToSubclasses]
		[Static]
		[Export ("value")]
		int Value { get; set; }

		[PropagateToSubclasses]
		[Static]
		[Wrap ("Value")]
		int WrappedValue { get; }

		[PropagateToSubclasses]
		[Static]
		[Export ("supportsValue:")]
		bool SupportsValue (int value);

		[PropagateToSubclasses]
		[Static]
		[Export ("supportsString:")]
		bool SupportsValue (string value);

		[PropagateToSubclasses]
		[Static]
		[iOS (26, 0)]
		[Mac (26, 0)]
		[TV (26, 0)]
		[MacCatalyst (26, 0)]
		[Export ("newValue")]
		int NewValue { get; }

		[PropagateToSubclasses]
		[Static]
		[NoTV]
		[Export ("notOnTV")]
		bool NotOnTV { get; }

		[Static]
		[Export ("notPropagated")]
		bool NotPropagated { get; }

		[Static]
		[Export ("notPropagatedMethod")]
		bool NotPropagatedMethod ();
	}

	[BaseType (typeof (Base))]
	interface Derived {
	}

	[BaseType (typeof (Derived))]
	interface Grandchild {
	}

	[BaseType (typeof (Base))]
	interface Redeclared {
		[New]
		[Static]
		[iOS (26, 0), NoTV, Mac (26, 0), MacCatalyst (26, 0)]
		[Export ("specializedSupport")]
		long IsSupported { get; }

		[New]
		[Static]
		[iOS (26, 0), NoTV, Mac (26, 0), MacCatalyst (26, 0)]
		[Export ("supportsSpecializedValue:")]
		bool SupportsValue (int value);
	}

	[BaseType (typeof (Redeclared))]
	interface RedeclaredChild {
	}

	[Model]
	[BaseType (typeof (NSObject))]
	interface ModelBase {
		[PropagateToSubclasses]
		[Static]
		[Export ("value")]
		int Value { get; }

		[PropagateToSubclasses]
		[Static]
		[Wrap ("Value")]
		int WrappedValue { get; }
	}

	[BaseType (typeof (ModelBase))]
	interface ModelChild {
	}

	[Protocol]
	[Model]
	[BaseType (typeof (RootStaticProtocol))]
	interface StaticProtocol {
		[New]
		[Static]
		[Export ("derivedProtocolValue")]
		int ProtocolValue { get; }

		[New]
		[Static]
		[Export ("supportsDerivedProtocolValue:")]
		bool SupportsProtocolValue (int value);
	}

	[Protocol]
	[Model]
	[BaseType (typeof (NSObject))]
	interface RootStaticProtocol {
		[PropagateToSubclasses]
		[Static]
		[Export ("protocolValue")]
		int ProtocolValue { get; set; }

		[PropagateToSubclasses]
		[Static]
		[Export ("supportsProtocolValue:")]
		bool SupportsProtocolValue (int value);

		[PropagateToSubclasses]
		[Static]
		[Export ("supportsProtocolString:")]
		bool SupportsProtocolValue (string value);
	}

	[BaseType (typeof (NSObject))]
	interface ProtocolBase : StaticProtocol {
	}

	[BaseType (typeof (ProtocolBase))]
	interface ProtocolChild {
	}

	[BaseType (typeof (ProtocolChild))]
	interface ProtocolGrandchild {
	}

	[BaseType (typeof (ProtocolBase))]
	interface ProtocolRedeclared {
		[New]
		[Static]
		[Export ("specializedProtocolValue")]
		long ProtocolValue { get; }

		[New]
		[Static]
		[Export ("supportsSpecializedProtocolValue:")]
		bool SupportsProtocolValue (int value);
	}

	[BaseType (typeof (ProtocolRedeclared))]
	interface ProtocolRedeclaredChild {
	}

	[Protocol]
	[Model]
	[BaseType (typeof (RootValueProtocol))]
	interface ValueProtocol {
	}

	[Protocol]
	[Model]
	[BaseType (typeof (NSObject))]
	interface RootValueProtocol {
		[PropagateToSubclasses]
		[NoTV]
		[Static]
		[Export ("protocolValue")]
		int Value { get; }

		[PropagateToSubclasses]
		[NoTV]
		[Static]
		[Export ("protocolSupportsValue:")]
		bool SupportsValue (int value);
	}

	[Protocol]
	interface WritableValueProtocol {
		[NoTV]
		[Static]
		[Export ("protocolValue")]
		int Value { get; set; }

		[NoTV]
		[Static]
		[Export ("protocolSupport")]
		bool IsSupported { get; set; }
	}

	[BaseType (typeof (Base))]
	interface ProtocolOverride : ValueProtocol, WritableValueProtocol {
	}

	[BaseType (typeof (ProtocolOverride))]
	interface ProtocolOverrideChild {
	}
}
