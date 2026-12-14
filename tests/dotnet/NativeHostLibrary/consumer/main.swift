// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

import NativeHostLibrary

do {
	try DotNetHost.initialize ()
} catch {
	print ("failed: \(error)")
}
print ("initialized: \(DotNetHost.isInitialized)")
print ("add: \(nativehost_add (1, 2))")
let greeter = NHGreeter ()!
print ("greet: \(greeter.greet ("Swift")!)")
