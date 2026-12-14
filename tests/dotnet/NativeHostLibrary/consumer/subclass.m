// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#import <NativeHostLibrary/NativeHostLibrary.h>

// This must fail to compile: classes exposed from a native host can't be subclassed.
@interface Subclass : NHGreeter
@end

@implementation Subclass
@end
