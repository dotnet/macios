// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

namespace AssemblyPreparerTests;

public class RegistrarTests : BaseClass {
	[TestCase ("System.DayOfWeek", "System.DayOfWeek")]
	[TestCase ("int", "System.Int32")]
	[TestCase ("object", "System.Object")]
	[TestCase ("Wrapper<int>", "System.Int32")]
	public void NonNativeGenericArgument (string argumentType, string invalidType)
	{
		var code = $$"""
		using Foundation;

		class Wrapper<T> : NSObject {
		}

		class MyClass : NSObject {
			[Export ("value")]
			public Wrapper<{{argumentType}}> Value => null;
		}
		""";

		using var preparer = CreatePreparer (ApplePlatform.MacOSX, true, p => p.Registrar = RegistrarMode.ManagedStatic, code, out _);
		preparer.Prepare (out _);

		var logger = (TestLogger) preparer.Configuration.Logger;
		var exception = logger.Errors.Single (v => v.Code == 4138);
		var innerException = exception.InnerException as ProductException;
		Assert.That (innerException?.Code, Is.EqualTo (4167), "Generic argument error");
		Assert.That (innerException?.Message, Does.Contain ($"doesn't implement INativeObject ({invalidType})"), "Invalid generic argument");
	}

	[Test]
	public void SupportedGenericSignatures ()
	{
		var code = """
		using Foundation;

		class Wrapper<T> : NSObject {
		}

		class EnumWrapper : Wrapper<System.DayOfWeek> {
		}

		class MyClass : NSObject {
			[Export ("nativeObject")]
			public Wrapper<NSObject> NativeObject => null;

			[Export ("protocol")]
			public Wrapper<INSFileManagerDelegate> Protocol => null;

			[Export ("specialized")]
			public EnumWrapper Specialized => null;
		}
		""";

		using var preparer = CreatePreparer (ApplePlatform.MacOSX, true, p => p.Registrar = RegistrarMode.ManagedStatic, code, out _);
		AssertPrepare (preparer);
		var logger = (TestLogger) preparer.Configuration.Logger;
		Assert.That (logger.Errors, Is.Empty, "Registrar errors");
	}

	[Test]
	public void ModelClassAsGenericArgument ()
	{
		var code = @"
		using Foundation;
		using ObjCRuntime;

		class MyClass : NSObject {
			[Export (""sessionOptions"")]
			public NSDictionary<NSString, NSFileManagerDelegate> GetSessionOptions ()
			{
				throw new System.NotImplementedException ();
			}
		}
		";

		using var preparer = CreatePreparer (ApplePlatform.iOS, false, p => p.Registrar = RegistrarMode.ManagedStatic, code, out _);
		preparer.Prepare (out _);

		var logger = (TestLogger) preparer.Configuration.Logger;
		var exception = logger.Errors.Single (v => v.Code == 4192);
		Assert.That (exception.Message, Is.EqualTo ("The registrar cannot use the model class 'Foundation.NSFileManagerDelegate' as a generic type argument in the generic type 'Foundation.NSDictionary`2<Foundation.NSString,Foundation.NSFileManagerDelegate>'. Use the protocol interface instead of the model class."));
	}

	[Test]
	public void ProtocolInterfaceAsGenericArgument ()
	{
		var code = @"
		using Foundation;
		using ObjCRuntime;

		class MyClass : NSObject {
			[Export (""sessionOptions"")]
			public NSDictionary<NSString, INSFileManagerDelegate> GetSessionOptions ()
			{
				throw new System.NotImplementedException ();
			}
		}
		";

		AssertPrepare (ApplePlatform.iOS, false, RegistrarMode.ManagedStatic, code, out _);
	}
}
