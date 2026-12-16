// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

import NativeHostLibrary

// This must fail to compile: classes exposed from a native host can't be subclassed.
class Subclass : NHGreeter {}
