// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

namespace Microsoft.Build.Framework {
	// A minimal version of MSBuild's AbsolutePath type, which isn't available in the MSBuild version we compile against.
	// It has the same full name, so that the MSBuild task analyzer knows that values of this type are absolute paths.
	internal readonly struct AbsolutePath {
		public string Value { get; }

		public AbsolutePath (string path)
		{
			Value = path;
		}

		public static implicit operator string (AbsolutePath path) => path.Value;

		public override string ToString () => Value;
	}
}
