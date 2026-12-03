using System;

using Foundation;
using ObjCRuntime;

namespace NS {
	delegate void SimpleCallback (NSObject obj, nint value);
	delegate NSObject ReturningCallback (int value);
	delegate void InnerCallback (string str);
	delegate void NestedCallback ([BlockCallback] InnerCallback callback);
	unsafe delegate byte* PointerCallback (sbyte* a, int* b);

	enum MySmartEnum {
		[Field ("MySmartEnumValueA", "__Internal")]
		A,
		[Field ("MySmartEnumValueB", "__Internal")]
		B,
	}

	[BaseType (typeof (NSObject))]
	interface Widget : INSCoding {
		[Export ("doSomething:completion:")]
		void DoSomething (NSObject value, SimpleCallback completion);

		[Async]
		[Export ("loadWithCompletion:")]
		void Load (Action<NSString> completion);

		[Export ("nested:")]
		void Nested (NestedCallback callback);

		[Export ("returningCallback")]
		ReturningCallback GetReturningCallback ();

		[Export ("callback", ArgumentSemantic.Copy)]
		[NullAllowed]
		SimpleCallback Callback { get; set; }

		[Export ("pointerCallback")]
		[NullAllowed]
		PointerCallback PointerCallback { get; set; }

		[Export ("pointer:")]
		unsafe void Pointer (int* value);

		[Export ("outValue:")]
		void OutValue (out nint value);

		[Export ("refValue:")]
		void RefValue (ref NSObject value);

		[Export ("smartEnum")]
		MySmartEnum SmartEnum { get; set; }

		[Static]
		[Export ("create:")]
		Widget Create (string name);

		[Export ("initWithName:")]
		NativeHandle Constructor (string name);

		[Field ("WidgetNotification", "__Internal")]
		[Notification]
		NSString Notification { get; }

		[Wrap ("DoSomething (value, null!)")]
		void DoSomethingWrapped (NSObject value);

		[Export ("weakDelegate", ArgumentSemantic.Weak)]
		[NullAllowed]
		NSObject WeakDelegate { get; set; }

		[Wrap ("WeakDelegate")]
		[NullAllowed]
		IWidgetDelegate Delegate { get; set; }
	}

	interface IWidgetDelegate { }

	[Protocol, Model]
	[BaseType (typeof (NSObject))]
	interface WidgetDelegate {
		[Export ("widget:didFinish:")]
		void DidFinish (Widget widget, SimpleCallback callback);

		[Abstract]
		[Export ("widgetRequired:")]
		void Required (Widget widget);
	}

	[Category]
	[BaseType (typeof (NSString))]
	interface NSString_Widget {
		[Export ("widgetCallback:")]
		void WidgetCallback (SimpleCallback callback);
	}

	[Static]
	interface Constants {
		[Field ("SomeConstant", "__Internal")]
		NSString SomeConstant { get; }

		[Field ("SomeInt", "__Internal")]
		int SomeInt { get; }
	}
}
