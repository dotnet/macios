// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

import NativeHostLibrary

// DotNetHost.initialize must be called on the main thread (it's @MainActor), and top-level code isn't main actor-isolated.
MainActor.assumeIsolated {
	do {
		try DotNetHost.initialize ()
	} catch {
		print ("failed: \(error)")
	}
}
print ("initialized: \(DotNetHost.isInitialized)")
print ("add: \(nativehost_add (1, 2))")
switch nativehost_get_color (1) {
case .red:
	print ("color: red")
case .green:
	print ("color: green")
@unknown default:
	print ("color: unknown")
}
let greeter = NHGreeter ()
print ("greet: \(greeter.greet ("Swift"))")
print ("greetOrNull: \(greeter.greetOrNull (nil) ?? "nil")")
