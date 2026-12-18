// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Xamarin.Linker;

namespace AssemblyPreparerTests;

public class LinkerConfigurationTests {
	[TestCase ("MonoVM")]
	[TestCase ("0")]
	[TestCase ("999")]
	public void InvalidRuntime (string runtime)
	{
		var exception = Assert.Throws<InvalidOperationException> (() => new LinkerConfiguration (
			new TestLogger { Platform = ApplePlatform.iOS },
			new List<string> { $"XamarinRuntime={runtime}" },
			"config.txt") { AssemblyInfos = [] });
		Assert.That (exception?.Message, Is.EqualTo ($"Invalid XamarinRuntime '{runtime}' in config.txt"));
	}
}
