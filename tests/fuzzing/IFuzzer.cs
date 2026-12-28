// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;

namespace Xamarin.Fuzzing;

// A coverage-guided fuzz target. OneFuzz calls FuzzTarget directly (it doesn't run Program.Main),
// so FuzzTarget must not depend on anything Main does.
public interface IFuzzer {
	// The name used on the command line, for the seed directory, and in OneFuzz target names.
	static abstract string Name { get; }

	static abstract void FuzzTarget (ReadOnlySpan<byte> bytes);
}

sealed record FuzzerDescriptor (string Name, Type Type, Action<ReadOnlySpan<byte>> Target) {
	public static FuzzerDescriptor Create<T> () where T : IFuzzer
	{
		return new FuzzerDescriptor (T.Name, typeof (T), T.FuzzTarget);
	}
}
