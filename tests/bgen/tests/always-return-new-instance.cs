// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using Foundation;
using ObjCRuntime;

namespace NewInstances {
	[BaseType (typeof (NSObject))]
	interface Font {
#if INVALID_RETURN_TYPE
		[Static]
		[Export ("invalid")]
		[return: AlwaysReturnNewInstance]
		string Invalid ();
#elif VOID_RETURN_TYPE
		[Static]
		[Export ("invalid")]
		[return: AlwaysReturnNewInstance]
		void Invalid ();
#elif ABSTRACT_RETURN_TYPE
		[Static]
		[Export ("invalid")]
		[return: AlwaysReturnNewInstance]
		AbstractFont Invalid ();
#elif DICTIONARY_RETURN_TYPE
		[Static]
		[Export ("invalid")]
		[return: AlwaysReturnNewInstance]
		FontOptions Invalid ();
#elif BINDAS_RETURN_TYPE
		[Static]
		[Export ("invalid")]
		[return: AlwaysReturnNewInstance, BindAs (typeof (int))]
		NSNumber Invalid ();
#elif FIELD_PROPERTY
		[Field ("InvalidFont", "__Internal")]
		[AlwaysReturnNewInstance]
		NSString Invalid { get; }
#elif WRAP_PROPERTY
		[Wrap ("PrinterFont")]
		[AlwaysReturnNewInstance]
		Font Invalid { get; }
#elif WRAP_GETTER
		Font Invalid { [Wrap ("PrinterFont")] [return: AlwaysReturnNewInstance] get; }
#elif WRAP_METHOD
		[Wrap ("PrinterFont")]
		[return: AlwaysReturnNewInstance]
		Font Invalid ();
#endif

		[Static]
		[Export ("font")]
		[return: AlwaysReturnNewInstance]
		Font Create ();

		[Export ("resizedFont:")]
		[return: AlwaysReturnNewInstance, NullAllowed]
		Font Resize (float size);

		[Export ("printerFont")]
		[AlwaysReturnNewInstance]
		Font PrinterFont { get; }

		[Export ("newFont")]
		[return: AlwaysReturnNewInstance, Release]
		Font CreateOwned ();

		[Export ("newPrinterFont")]
		[AlwaysReturnNewInstance]
		Font OwnedPrinterFont { [return: Release] get; }
	}

#if ABSTRACT_RETURN_TYPE
	[Abstract]
	[BaseType (typeof (NSObject))]
	interface AbstractFont {
	}
#endif

#if DICTIONARY_RETURN_TYPE
	[StrongDictionary ("FontOptionKeys")]
	interface FontOptions {
	}

	[Static]
	interface FontOptionKeys {
	}
#endif
}
