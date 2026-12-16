//
// main.m: Basic startup code for Mono on the iPhone
// 
// Authors:
//   Geoff Norton
//   Rolf Bjarne Kvinge <rolf@xamarin.com>
//
// Copyright 2009 Novell, Inc.
// Copyright 2011-2012 Xamarin Inc. 
//

#include <TargetConditionals.h>
#if !TARGET_OS_OSX
#include <UIKit/UIKit.h>
#endif
#include <sys/time.h>
#include <zlib.h>
#include <dlfcn.h>
#include <objc/message.h>
#include <sys/mman.h>
#include <pthread.h>
#include <objc/runtime.h>

#include "xamarin/xamarin.h"
#include "xamarin/dotnet_host.h"
#include "monotouch-debug.h"

#include "shared.h"
#include "product.h"
#include "runtime-internal.h"
#include "delegates.h"

static char original_working_directory_path [MAXPATHLEN];

const char *
xamarin_get_original_working_directory_path ()
{
	return original_working_directory_path;
}

static uint64_t xamarin_launch_startDate = 0;
static uint64_t xamarin_launch_date = 0;
static int xamarin_launch_time_enabled = -1;

void xamarin_launch_time_print (const char *msg)
{
	if (xamarin_launch_time_enabled == -1) {
		char *env = xamarin_copy_environment_variable ("DEBUG_LAUNCH_TIME");
		xamarin_launch_time_enabled = (env != NULL && env[0] == '1') ? 1 : 0;
		free (env);
	}

	if (!xamarin_launch_time_enabled)
		return;

	uint64_t unow;
	struct timeval now;

	gettimeofday (&now, NULL);
	unow = (uint64_t) now.tv_sec * 1000000ULL + (uint64_t) now.tv_usec;

	if (xamarin_launch_startDate == 0) {
		xamarin_launch_startDate = unow;
		xamarin_launch_date = xamarin_launch_startDate;
	}

	PRINT ("%s: %llu us Total: %llu us", msg, unow - xamarin_launch_date, unow - xamarin_launch_startDate);

	xamarin_launch_date = unow;
}

/*
 * This class will listen for memory warnings and when received, force
 * a full garbage collection.
 */

@interface XamarinGCSupport : NSObject {
}
- (id) init;
@end

@implementation XamarinGCSupport
- (id) init
{
	if (self = [super init]) {
#if !TARGET_OS_OSX
		[[NSNotificationCenter defaultCenter] addObserver:self selector:@selector(memoryWarning:) name:UIApplicationDidReceiveMemoryWarningNotification object:nil];
#endif
	}

	return self;
}

- (void) memoryWarning: (NSNotification *) sender
{
	GCHandle exception_gchandle = INVALID_GCHANDLE;
	xamarin_gc_collect (&exception_gchandle);
	xamarin_process_managed_exception_gchandle (exception_gchandle);
}

@end

/*
 * The main method
 */

int
xamarin_main (int argc, char *argv[], enum XamarinLaunchMode launch_mode)
{
#ifdef DEBUG
	monotouch_start_launch_timer ();
#endif

	// + 1 for the initial "monotouch" +1 for the final NULL = +2.
	// This is not an exact number (it will most likely be lower, since there
	// are other arguments besides --app-arg), but it's a guaranteed and bound
	// upper limit.
	if (argc < 0 || (size_t) argc > SIZE_MAX / sizeof (char *) - 2)
		xamarin_assertion_message ("Invalid command-line argument count: %i.", argc);
	const char **managed_argv = (const char **) calloc ((size_t) argc + 2, sizeof (char *));
	if (managed_argv == NULL)
		xamarin_assertion_message ("Could not allocate managed command-line arguments.");
	int managed_argc = 0;

	xamarin_launch_mode = launch_mode;

#if !(TARGET_OS_OSX || TARGET_OS_MACCATALYST)
	managed_argv [managed_argc++] = "monotouch";
#endif

	XAMARIN_LAUNCH_TIME_PRINT ("Main entered");

	xamarin_setup ();
	XAMARIN_LAUNCH_TIME_PRINT ("MonoTouch setup time");

	MonoAssembly *assembly;
	GCHandle exception_gchandle = NULL;

	// Get the original working directory, and store it somewhere.
	if (getcwd (original_working_directory_path, sizeof (original_working_directory_path)) == NULL)
		original_working_directory_path [0] = '\0';

	// For legacy Xamarin.Mac, we used to chdir to $appdir/Contents/Resources (I'm not sure where this comes from, earliest commit I could find was this: https://github.com/xamarin/maccore/commit/20045dd7f85cb038cea673a9281bb6131711069c)
	// For mobile platforms, we chdir to $appdir
	// In .NET, we always chdir to $appdir, so that we're consistent
	const char *c_bundle_path = xamarin_get_app_bundle_path ();
	chdir (c_bundle_path);

	setenv ("DYLD_BIND_AT_LAUNCH", "1", 1);

	xamarin_bridge_setup ();

	XAMARIN_LAUNCH_TIME_PRINT ("Spin-up time");

	{
		/*
		 * Command line arguments for mobile targets (iOS / tvOS / macOS / Mac Catalyst):
		 * -monodevelop-port=<port>
		 *         The port MonoDevelop is listening on (or we should listen on).
		 *         Overrides whatever any configuration file says.
		 * -debug: 
		 *         Enables debugging (it is enabled by default, but maybe one day in the future
		 *         we can disable it by default so that when the user clicks on the app on the
		 *         device while *not* debugging he doesn't have to wait 2 extra seconds for it
		 *         to start up).
		 * -connection-mode=[wifi|usb|none]:
		 *         Select how to connect (or not) to MonoDevelop. No need to rebuild the
		 *         app anymore when switching between wifi and usb debugging since this
		 *         option overrides whatever the configuration files says. Setting 'none'
		 *         when not debugging or profiling saves 2s on startup (since the app
		 *         won't try to connect to MonoDevelop). If not set the current default is
		 *         to check the configuration files (some time in the future this will be
		 *         changed, so that it defaults to 'none'. This way there will be no 
		 *         2s delay on startup when running it manually by clicking on the icon).
		 * -app-arg=<argument>:
		 *         <argument> will be passed to the app as a command line argument. Can be
		 *         specified multiple times.
		 * -setenv=<key>=<value>
		 *         Set the environment variable <key> to the value <value>
		 *
		 * For desktop targets (macOS / Mac Catalyst) we pass all the command
		 * line arguments directly to the managed Main method.
		 *
		 */
		int i = 0;
		for (i = 0; i < argc; i++) {
#if TARGET_OS_OSX || TARGET_OS_MACCATALYST
			managed_argv [managed_argc++] = argv [i];
#else
			char *arg = argv [i];
			char *name;
			char *value;
			
			if (arg [0] == '-') {
				arg++;
				if (arg [0] == '-')
					arg++;
			} else if (arg [0] == '/') {
				arg++;
			} else {
				continue;
			}
			
			value = arg;
			name = NULL;
			
			while (*++value) {
				if (*value == '=' || *value == ':') {
					name = strndup (arg, (size_t) (value - arg));
					value++;
					break;
				}
			}
			
			if (name == NULL)
				name = strdup (arg);
			
			if (*value == 0)
				value = NULL;

#ifdef DEBUG
			if (!strcmp (name, "monodevelop-port")) {
				if (!value && argc > i + 1)
					value = argv [++i];
				if (value) {
					monotouch_set_monodevelop_port ((int) strtol (value, NULL, 10));
				} else {
					PRINT ("MonoTouch: --%s requires an argument.", name);
				}
			} else if (!strcmp (name, "connection-mode")) {
				if (!value && argc > i + 1)
					value = argv [++i];
				if (value) {
					monotouch_set_connection_mode (value);
				} else {
					PRINT ("MonoTouch: --%s requires an argument.", name);
				}
			} 
#endif /* DEBUG */

			if (!strcmp (name, "app-arg")) {
				if (!value && argc > i + 1)
					value = argv [++i];
				if (value) {
					managed_argv [managed_argc++] = value;
				} else {
					PRINT ("MonoTouch: --%s requires an argument.", name);
				}
			} else if (!strcmp (name, "setenv")) {
				if (!value && argc > i + 1)
					value = argv [++i];
				if (value) {
					char *k = strdup (value);
					char *v = strchr (k, '=');
					if (v) {
						*v = 0;
						v++;
						LOG ("MonoTouch: Setting %s=%s", k, v);
						// arguments comes from mtouch (and developer), i.e. a trusted source
						setenv (k, v, 1);
					}
					free (k);
				} else {
					PRINT ("MonoTouch: --%s requires an argument.", name);
				}
			}
			
			free (name);
#endif // TARGET_OS_OSX || TARGET_OS_MACCATALYST
		}
	}

#ifdef DEBUG
	xamarin_capture_debugging_settings ();
	xamarin_initialize_cocoa_threads (monotouch_configure_debugging);
#else
	xamarin_initialize_cocoa_threads (NULL);
#endif

	xamarin_vm_initialize ();
	xamarin_bridge_initialize ();

	xamarin_initialize ();
	XAMARIN_LAUNCH_TIME_PRINT ("\tmonotouch init time");

#if !defined (NATIVEAOT)
	if (xamarin_executable_name) {
		assembly = xamarin_open_and_register (xamarin_executable_name, &exception_gchandle);
		xamarin_process_fatal_exception_gchandle (exception_gchandle, "An exception occurred while opening the main executable");
	} else {
		const char *last_slash = strrchr (argv [0], '/');
		const char *basename = last_slash ? last_slash + 1 : argv [0];
		char *aname = xamarin_strdup_printf ("%s.exe", basename);

		assembly = xamarin_open_and_register (aname, &exception_gchandle);
		xamarin_free (aname);
		xamarin_process_fatal_exception_gchandle (exception_gchandle, "An exception occurred while opening an assembly");
	}

	if (xamarin_supports_dynamic_registration) {
		MonoReflectionAssembly *rassembly = mono_assembly_get_object (mono_domain_get (), assembly);
		xamarin_register_entry_assembly (rassembly, &exception_gchandle);
		xamarin_mono_object_release (&rassembly);
		xamarin_process_fatal_exception_gchandle (exception_gchandle, "An exception occurred while opening the entry assembly");
	}
#else
	assembly = NULL;
	(void)exception_gchandle;
#endif // !defined (NATIVEAOT)

	XAMARIN_LAUNCH_TIME_PRINT ("\tAssembly register time");

	[[[XamarinGCSupport alloc] init] autorelease];

	XAMARIN_LAUNCH_TIME_PRINT ("\tGC defer time");

	XAMARIN_LAUNCH_TIME_PRINT ("Total initialization time");

	int rv = 0;
	switch (launch_mode) {
	case XamarinLaunchModeExtension:
		rv = xamarin_extension_main (argc, argv);
		break;
	case XamarinLaunchModeApp:
		rv = mono_jit_exec (mono_domain_get (), assembly, managed_argc, managed_argv);
		break;
	default:
		xamarin_assertion_message ("Invalid launch mode: %i.", launch_mode);
		break;
	}

	xamarin_mono_object_release (&assembly);
	
	xamarin_release_static_dictionaries ();

	xamarin_bridge_shutdown ();

	free (managed_argv);
	return rv;
}

/*
 * The native host (a framework built with BuildAppleNativeHost)
 *
 * In this mode the app (or another framework) owns 'main', and calls dotnet_host_initialize to start .NET.
 */

enum DotNetHostState {
	DotNetHostStateNotStarted,
	DotNetHostStateInitializing,
	DotNetHostStateDone,
};

static enum DotNetHostState dotnet_host_state = DotNetHostStateNotStarted;
static DotNetHostStatus dotnet_host_status = DotNetHostStatusSuccess;
static char *dotnet_host_last_error = NULL;
// Keep a reference to the XamarinGCSupport instance, otherwise the host's autorelease pool would free it
// (and then memory warnings would no longer trigger a GC).
static XamarinGCSupport *dotnet_host_gc_support = NULL;

// The state is only modified on the main thread, but dotnet_host_is_initialized can be called on any thread.
// Set the state after the status, so that other threads see the status that goes with the state.
static void
dotnet_host_set_state (enum DotNetHostState state)
{
	__atomic_store_n (&dotnet_host_state, state, __ATOMIC_RELEASE);
}

static DotNetHostStatus dotnet_host_set_error (DotNetHostStatus status, const char *format, ...) __attribute__ ((format (printf, 2, 3)));

static DotNetHostStatus
dotnet_host_set_error (DotNetHostStatus status, const char *format, ...)
{
	va_list args;
	char *message = NULL;

	va_start (args, format);
	if (vasprintf (&message, format, args) == -1)
		message = NULL;
	va_end (args);

	free (dotnet_host_last_error);
	dotnet_host_last_error = message;

	if (message != NULL)
		NSLog (@PRODUCT ": %@", [NSString stringWithUTF8String: message]);

	return status;
}

// Check if another image in the process already contains our Objective-C classes (which means that another
// .NET runtime is (or will be) loaded in the process).
static bool
dotnet_host_find_conflicting_image (const char **conflicting_image)
{
	Dl_info info;
	if (dladdr ((const void *) &dotnet_host_initialize, &info) == 0 || info.dli_fname == NULL)
		return false;

	unsigned int image_count = 0;
	const char **images = objc_copyImageNames (&image_count);
	bool found = false;
	for (unsigned int i = 0; i < image_count && !found; i++) {
		if (!strcmp (images [i], info.dli_fname))
			continue;
		unsigned int class_count = 0;
		const char **classes = objc_copyClassNamesForImage (images [i], &class_count);
		for (unsigned int c = 0; c < class_count; c++) {
			if (!strcmp (classes [c], "XamarinGCSupport")) {
				*conflicting_image = images [i];
				found = true;
				break;
			}
		}
		free (classes);
	}
	free (images);
	return found;
}

DotNetHostStatus
dotnet_host_initialize (uint32_t abi_version, const char *payload_path)
{
	// Don't touch any state when called on another thread: the state (including the last error) is only modified on the main thread.
	if (!pthread_main_np ()) {
		NSLog (@PRODUCT ": dotnet_host_initialize must be called on the main thread.");
		return DotNetHostStatusNotMainThread;
	}

	switch (dotnet_host_state) {
	case DotNetHostStateDone:
		return dotnet_host_status;
	case DotNetHostStateInitializing:
		return dotnet_host_set_error (DotNetHostStatusAlreadyInitializing, "dotnet_host_initialize was called while .NET was already being started.");
	case DotNetHostStateNotStarted:
		break;
	}

	if (abi_version != DOTNET_HOST_ABI_VERSION)
		return dotnet_host_set_error (DotNetHostStatusAbiMismatch, "The ABI version %u is not supported (the supported ABI version is %u).", abi_version, DOTNET_HOST_ABI_VERSION);

	if (payload_path != NULL)
		return dotnet_host_set_error (DotNetHostStatusPayloadNotFound, "The payload path must be NULL, because the payload is always inside the framework (the payload path was '%s').", payload_path);

	const char *conflicting_image = NULL;
	if (dotnet_host_find_conflicting_image (&conflicting_image)) {
		dotnet_host_status = dotnet_host_set_error (DotNetHostStatusRuntimeConflict, "Can't start .NET, because another .NET runtime is already loaded in the process (in '%s').", conflicting_image);
		dotnet_host_set_state (DotNetHostStateDone);
		return dotnet_host_status;
	}

	dotnet_host_set_state (DotNetHostStateInitializing);

	XAMARIN_LAUNCH_TIME_PRINT ("dotnet_host_initialize entered");

	xamarin_launch_mode = XamarinLaunchModeHost;

	// xamarin_initialize installs an uncaught Objective-C exception handler, restore the app's handler if starting .NET fails.
	NSUncaughtExceptionHandler *app_exception_handler = NSGetUncaughtExceptionHandler ();

	xamarin_setup ();
	xamarin_bridge_setup ();
	xamarin_initialize_cocoa_threads (NULL);
	xamarin_vm_initialize ();
	xamarin_bridge_initialize ();
	xamarin_initialize ();
	if (xamarin_host_initialization_error != NULL) {
		NSSetUncaughtExceptionHandler (app_exception_handler);
		dotnet_host_status = dotnet_host_set_error (DotNetHostStatusInitializationFailed, "Failed to start .NET: %s", xamarin_host_initialization_error);
		dotnet_host_set_state (DotNetHostStateDone);
		return dotnet_host_status;
	}

	dotnet_host_gc_support = [[XamarinGCSupport alloc] init];

	XAMARIN_LAUNCH_TIME_PRINT ("Total initialization time");

	dotnet_host_status = DotNetHostStatusSuccess;
	dotnet_host_set_state (DotNetHostStateDone);

	return dotnet_host_status;
}

bool
dotnet_host_is_initialized (void)
{
	return __atomic_load_n (&dotnet_host_state, __ATOMIC_ACQUIRE) == DotNetHostStateDone && dotnet_host_status == DotNetHostStatusSuccess;
}

const char *
dotnet_host_get_last_error (void)
{
	return dotnet_host_last_error;
}

void
dotnet_host_free (void *ptr)
{
	free (ptr);
}
