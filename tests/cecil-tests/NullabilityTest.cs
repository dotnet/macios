// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.Linq;

using NUnit.Framework;

using Mono.Cecil;

#nullable enable

namespace Cecil.Tests {

	[TestFixture]
	public class NullabilityTest {
		const byte NotNull = 1;
		const byte Nullable = 2;

		// https://github.com/dotnet/macios/issues/27670
		[TestCaseSource (typeof (Helper), nameof (Helper.NetPlatformAssemblyDefinitions))]
		public void UIFontFactoryReturnNullability (AssemblyInfo info)
		{
			var type = info.Assembly.MainModule.GetType ("UIKit", "UIFont");
			if (type is null)
				Assert.Ignore ("UIFont doesn't exist on this platform.");

			var expected = new Dictionary<string, byte> {
				{ "SystemFontOfSize", NotNull },
				{ "BoldSystemFontOfSize", NotNull },
				{ "ItalicSystemFontOfSize", NotNull },
				{ "MonospacedDigitSystemFontOfSize", NotNull },
				{ "GetMonospacedSystemFont", NotNull },
				{ "FromName", Nullable },
			};

			var methods = type.Methods.Where (m => m.IsPublic && m.IsStatic && expected.ContainsKey (m.Name)).ToArray ();
			Assert.That (methods.Select (m => m.Name).Distinct (), Is.EquivalentTo (expected.Keys), "Methods");

			var failures = methods
				.Where (m => GetReturnNullability (m) != expected [m.Name])
				.Select (m => $"{m.FullName}: expected {expected [m.Name]}, got {GetReturnNullability (m)}");
			Assert.That (failures, Is.Empty);
		}

		// Decode the compiler's nullable metadata: https://github.com/dotnet/roslyn/blob/main/docs/features/nullable-metadata.md
		static byte GetReturnNullability (MethodDefinition method)
		{
			var nullable = method.MethodReturnType.CustomAttributes.FirstOrDefault (ca => ca.AttributeType.FullName == "System.Runtime.CompilerServices.NullableAttribute");
			if (nullable is not null) {
				var value = nullable.ConstructorArguments [0].Value;
				if (value is CustomAttributeArgument [] array)
					return (byte) array [0].Value;
				return (byte) value;
			}

			ICustomAttributeProvider? provider = method;
			while (provider is not null) {
				var context = provider.CustomAttributes.FirstOrDefault (ca => ca.AttributeType.FullName == "System.Runtime.CompilerServices.NullableContextAttribute");
				if (context is not null)
					return (byte) context.ConstructorArguments [0].Value;
				provider = provider is MethodDefinition md ? md.DeclaringType : ((TypeDefinition) provider).DeclaringType;
			}
			return 0;
		}
	}
}
