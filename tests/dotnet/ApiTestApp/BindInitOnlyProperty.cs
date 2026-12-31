// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#if BIND_INIT_ONLY_PROPERTY
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

using Microsoft.Extensions.Configuration;

namespace MySimpleApp {
	class InitOnlyOptions {
		public string? Value { get; init; }
	}

	static class BindInitOnlyProperty {
		[UnconditionalSuppressMessage ("Trimming", "IL2026", Justification = "The app's own assembly isn't trimmed, so the property will be there.")]
		public static void Run ()
		{
			var values = new Dictionary<string, string?> { { "Value", "bound" } };
			var configuration = new ConfigurationBuilder ().AddInMemoryCollection (values).Build ();
			var options = new InitOnlyOptions ();
			configuration.Bind (options);
			if (options.Value != "bound")
				throw new Exception ($"The init-only property wasn't bound, its value is: '{options.Value}'");
		}
	}
}
#endif
