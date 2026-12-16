// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;

using Foundation;
using ObjCRuntime;

namespace AsyncDuplicateCompletion {
	[BaseType (typeof (NSObject))]
	interface AsyncMethods {
		[Async]
		[Export ("complete:")]
		void Complete (Action<NSError> completion);

		[Async]
		[Export ("getObject:")]
		void GetObject (Action<NSObject> completion);

		[Async]
		[Export ("getStatus:")]
		void GetStatus (Action<bool, NSError> completion);

		[Async (ResultTypeName = "MultipleResults")]
		[Export ("getMultiple:")]
		void GetMultiple (Action<NSObject, int> completion);
	}
}
