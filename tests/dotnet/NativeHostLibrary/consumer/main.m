// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#import <Foundation/Foundation.h>
#import <NativeHostLibrary/NativeHostLibrary.h>

static int32_t twice (int32_t v) { return v * 2; }

int main ()
{
	@autoreleasepool {
		printf ("initialized before: %i\n", dotnet_host_is_initialized ());
		DotNetHostStatus rv = dotnet_host_initialize_default ();
		printf ("init: %i initialized: %i error: %s\n", rv, dotnet_host_is_initialized (), dotnet_host_get_last_error ());
		printf ("add: %i\n", nativehost_add (40, 2));
		NativeHostLibrary_Point a = { 1, 2 }, b = { 3, 6 };
		NativeHostLibrary_Point m = nativehost_midpoint (a, b);
		printf ("midpoint: %g %g\n", m.X, m.Y);
		printf ("color: %i\n", nativehost_get_color (1) == NativeHostLibrary_Color_Red);
		const uint8_t values [] = { 1, 2, 3 };
		printf ("sum: %i\n", nativehost_sum (values, 3, NativeHostLibrary_Options_First | NativeHostLibrary_Options_Second));
		printf ("callback: %i\n", nativehost_invoke_callback (twice, 21));
		NHGreeter *g = [[NHGreeter alloc] init];
		printf ("greet: %s\n", [[g greet: @"Xcode"] UTF8String]);
		g.count = 7;
		printf ("count: %li\n", (long) g.count);
		char *res = (char *) nativehost_get_resource ();
		printf ("resource: %s\n", res);
		dotnet_host_free (res);
		printf ("second init: %i\n", dotnet_host_initialize_default ());
	}
	return 0;
}
