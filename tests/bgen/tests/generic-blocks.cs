// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using Foundation;
using ObjCRuntime;

namespace NS {
	delegate void RecursiveBlock ([BlockCallback] RecursiveBlock next);
	delegate void FirstBlock ([BlockCallback] SecondBlock next);
	delegate void SecondBlock ([BlockCallback] FirstBlock next);
	delegate void RecursiveGenericBlock<T> (T value, [BlockCallback] RecursiveGenericBlock<T> next) where T : NSObject;
	delegate T GenericBlock<T> () where T : NSObject;
	delegate T GenericTransform<T> (T value) where T : NSObject;
	delegate T ConstrainedGenericTransform<T> (T value) where T : NSObject, INSCopying;
	delegate void GenericStopBlock<T> (T value, ref bool stop, out bool result) where T : NSObject;
	delegate void GenericPredicateBlock<T> ([BlockCallback] Func<T, bool> predicate) where T : NSObject;
	delegate T1 GenericPairBlock<T1, T2> (T1 first, T2 second) where T1 : NSObject where T2 : NSObject;
	delegate T1 GenericNestedBlock<T1, T2> (T1 first, T2 second, [BlockCallback] GenericTransform<T1> callback) where T1 : NSObject where T2 : NSObject;

	[BaseType (typeof (NSObject))]
	interface OneGenericType<T> where T : NSObject {
	}

	[BaseType (typeof (NSObject))]
	interface TwoGenericTypes<T1, T2> where T1 : NSObject where T2 : NSObject {
	}

	[BaseType (typeof (NSObject))]
	interface GenericBlocks<T> where T : NSObject {
		[Export ("stopCallback", ArgumentSemantic.Copy)]
		GenericStopBlock<T> StopCallback { get; set; }

		[Export ("predicateCallback", ArgumentSemantic.Copy)]
		GenericPredicateBlock<T> PredicateCallback { get; set; }

		[Export ("recursiveCallback")]
		RecursiveGenericBlock<T> RecursiveCallback { get; set; }

		[NullAllowed, Export ("predicate", ArgumentSemantic.Copy)]
		Func<T, bool> Predicate { get; set; }

		[NullAllowed, Export ("action", ArgumentSemantic.Copy)]
		Action<T> Action { get; set; }

		[NullAllowed, Export ("transform", ArgumentSemantic.Copy)]
		Func<T, OneGenericType<T>, OneGenericType<T>> Transform { get; set; }

		[NullAllowed, Export ("factory", ArgumentSemantic.Copy)]
		GenericBlock<T> Factory { get; set; }

		[NullAllowed, Export ("customTransform", ArgumentSemantic.Copy)]
		GenericTransform<T> CustomTransform { get; set; }

		[Export ("setCallback:")]
		void SetCallback (Action<T> callback);

		[return: NullAllowed]
		[Export ("getCallback")]
		GenericTransform<T> GetCallback ();

		[return: NullAllowed]
		[Export ("getPairCallback")]
		Func<T, T, T> GetPairCallback ();
	}

	[BaseType (typeof (NSObject))]
	interface GenericPairBlocks<T1, T2> where T1 : NSObject where T2 : NSObject {
		[NullAllowed, Export ("secondAction", ArgumentSemantic.Copy)]
		Action<T2> SecondAction { get; set; }

		[NullAllowed, Export ("reversed", ArgumentSemantic.Copy)]
		Func<T2, T1> Reversed { get; set; }

		[NullAllowed, Export ("nestedAction", ArgumentSemantic.Copy)]
		Action<TwoGenericTypes<T1, T2>> NestedAction { get; set; }

		[NullAllowed, Export ("transform", ArgumentSemantic.Copy)]
		Func<T1, bool, T2> Transform { get; set; }

		[NullAllowed, Export ("action", ArgumentSemantic.Copy)]
		Action<T1, T2> Action { get; set; }

		[NullAllowed, Export ("genericTransform", ArgumentSemantic.Copy)]
		Func<T1, T2, TwoGenericTypes<T1, T2>, TwoGenericTypes<T1, T2>> GenericTransform { get; set; }

		[NullAllowed, Export ("customTransform", ArgumentSemantic.Copy)]
		GenericPairBlock<T1, T2> CustomTransform { get; set; }

		[NullAllowed, Export ("nested", ArgumentSemantic.Copy)]
		GenericNestedBlock<T1, T2> Nested { get; set; }
	}

	[BaseType (typeof (NSObject))]
	interface ConstrainedGenericBlocks<T> where T : NSObject, INSCopying {
		[Export ("transform", ArgumentSemantic.Copy)]
		ConstrainedGenericTransform<T> Transform { get; set; }
	}

	[BaseType (typeof (NSObject))]
	interface DependentGenericBlocks<T, U> where T : NSObject, IEquatable<U> where U : NSObject {
		[Export ("callback", ArgumentSemantic.Copy)]
		Action<T> Callback { get; set; }
	}

	[BaseType (typeof (NSObject))]
	interface ClosedBlocks {
		[Export ("recursiveCallback")]
		RecursiveBlock RecursiveCallback { get; set; }

		[Export ("mutualCallback")]
		FirstBlock MutualCallback { get; set; }

		[NullAllowed, Export ("transform", ArgumentSemantic.Copy)]
		GenericTransform<NSString> Transform { get; set; }

		[NullAllowed, Export ("nested", ArgumentSemantic.Copy)]
		GenericNestedBlock<NSString, NSNumber> Nested { get; set; }
	}
}
