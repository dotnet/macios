/* -*- Mode: C; tab-width: 8; indent-tabs-mode: t; c-basic-offset: 8 -*- */
/*
*  Authors: Rolf Bjarne Kvinge
*
*  Copyright (C) 2021 Microsoft Corp.
*
*/

#if defined (CORECLR_RUNTIME)

#include <inttypes.h>
#include <pthread.h>

#include "product.h"
#include "runtime-internal.h"
#include "slinked-list.h"
#include "xamarin/xamarin.h"
#include "xamarin/coreclr-bridge.h"
#include "monotouch-debug.h"

#include "coreclrhost.h"

unsigned int coreclr_domainId = 0;
void *coreclr_handle = NULL;
pthread_mutex_t monoobject_lock = PTHREAD_MUTEX_INITIALIZER;
SList *release_at_exit = NULL; // A list of MonoObject*s to be released at process exit

#if defined (TRACK_MONOOBJECTS)

// To enable tracking of MonoObject* instances, uncomment the TRACK_MONOOBJECTS define in:
// * runtime/runtime-internal.h
// * src/ObjCRuntime/Runtime.CoreCLR.cs
// Both defines must be uncommented for tracking to work. Once enabled, you can opt-in to
// capturing the stack trace of when the MonoObject* was created, by setting the
// MONOOBJECT_TRACKING_WITH_STACKTRACES environment variable.

#include <execinfo.h>

static int _Atomic monoobject_created = 0;
static int _Atomic monoobject_destroyed = 0;
static CFMutableDictionaryRef monoobject_dict = NULL;

struct monoobject_tracked_entry {
	char *managed;
	void *addresses [128];
	int frames;
	char *native;
};

static char *
get_stacktrace (void **addresses, int frames)
{
	// get the symbols for the addresses
	char** strs = backtrace_symbols (addresses, frames);
	if (strs == NULL && frames > 0)
		return strdup ("Could not resolve stack trace symbols.");

	const int max_symbol_length = 512; // this is just to have a maximum value, so that we can use strnlen instead of strlen

	// compute the total length of all the symbols, adding 1 for every line (for the newline)
	size_t length = 1;
	int i;
	for (i = 0; i < frames; i++) {
		size_t symbol_length = strnlen (strs [i], max_symbol_length);
		if (length > SIZE_MAX - symbol_length - 1) {
			frames = i;
			break;
		}
		length += symbol_length + 1;
	}

	// format the symbols as one long string with newlines
	char *rv = (char *) calloc (1, length);
	if (rv == NULL) {
		free (strs);
		return strdup ("Could not allocate the stack trace.");
	}
	char *buffer = rv;
	for (i = 0; i < frames; i++) {
		size_t slen = strnlen (strs [i], max_symbol_length);
		memcpy (buffer, strs [i], slen);
		buffer [slen] = '\n';
		buffer += slen + 1;
	}
	free (strs);

	return rv;
}

void
xamarin_bridge_log_monoobject (MonoObject *mobj, const char *stacktrace)
{
	// add stack traces if we have them / they've been been requested
	if (monoobject_dict != NULL) {
		// create a new entry
		struct monoobject_tracked_entry *value = (struct monoobject_tracked_entry *) calloc (1, sizeof (struct monoobject_tracked_entry));

		value->managed = stacktrace ? xamarin_strdup_printf ("%s", stacktrace) : NULL;
		value->frames = backtrace ((void **) &value->addresses, sizeof (value->addresses) / sizeof (&value->addresses [0]));

		// insert into our dictionary of monoobjects
		pthread_mutex_lock (&monoobject_lock);
		CFDictionarySetValue (monoobject_dict, mobj, value);
		pthread_mutex_unlock (&monoobject_lock);
	}

	atomic_fetch_add (&monoobject_created, 1);
}

void
xamarin_bridge_dump_monoobjects ()
{
	if (monoobject_dict != NULL) {
		// dump the monoobject's that haven't been freed (max 10 entries).
		pthread_mutex_lock (&monoobject_lock);

		// get the keys and values
		unsigned int length = (unsigned int) CFDictionaryGetCount (monoobject_dict);
		MonoObject** keys = (MonoObject **) calloc (1, sizeof (void*) * length);
		char** values = (char **) calloc (1, sizeof (char*) * length);
		CFDictionaryGetKeysAndValues (monoobject_dict, (const void **) keys, (const void **) values);

		// is there anything left in the dictionary? if so, show that
		unsigned int items_to_show = length > 10 ? 10 : length;
		if (items_to_show > 0) {
			xamarin_write_formatted (STDERR_FILENO, "⚠️ There were %i MonoObjects created, %i MonoObjects freed, so %i were not freed.\n", (int) monoobject_created, (int) monoobject_destroyed, (int) (monoobject_created - monoobject_destroyed));
			xamarin_write_formatted (STDERR_FILENO, "Showing the first %i (of %i) MonoObjects:\n", items_to_show, length);
			for (unsigned int i = 0; i < items_to_show; i++) {
				MonoObject *obj = keys [i];
				struct monoobject_tracked_entry *value = (struct monoobject_tracked_entry *) values [i];
				char *fullname = xamarin_get_object_type_fullname (obj->gchandle);
				xamarin_write_formatted (STDERR_FILENO, "Object %i/%i %p RC: %i Type: %s\n", i + 1, (int) length, obj, (int) obj->reference_count, fullname);
				xamarin_free (fullname);
				if (value->managed && *value->managed)
					xamarin_write_formatted (STDERR_FILENO, "\tManaged stack trace:\n%s\n", value->managed);
				if (value->native == NULL && value->frames > 0)
					value->native = get_stacktrace (value->addresses, value->frames);
				if (value->native && *value->native)
					xamarin_write_formatted (STDERR_FILENO, "\tNative stack trace:\n%s\n", value->native);
			}
			xamarin_write_formatted (STDERR_FILENO, "⚠️ There were %i MonoObjects created, %i MonoObjects freed, so %i were not freed.\n", (int) monoobject_created, (int) monoobject_destroyed, (int) (monoobject_created - monoobject_destroyed));
		} else {
			xamarin_write_formatted (STDERR_FILENO, "✅ There were %i MonoObjects created, %i MonoObjects freed, so no leaked MonoObjects.\n", (int) monoobject_created, (int) monoobject_destroyed);
		}
		pthread_mutex_unlock (&monoobject_lock);

		free (keys);
		free (values);
	} else {
		xamarin_write_formatted (STDERR_FILENO, "There were %i MonoObjects created, %i MonoObjects freed, so %i were not freed.\n", (int) monoobject_created, (int) monoobject_destroyed, (int) (monoobject_created - monoobject_destroyed));
	}
}

static void
monoobject_dict_free_value (CFAllocatorRef allocator, const void *value)
{
	struct monoobject_tracked_entry* v = (struct monoobject_tracked_entry *) value;
	xamarin_free (v->managed);
	if (v->native)
		free (v->native);
	free (v);
}

#endif // defined (TRACK_MONOOBJECTS)

/*
 * Toggle-ref support for CoreCLR is a bit different than for MonoVM. It goes like this:
 *
 * 1) We have to opt-in for the required GC support by calling
 *    ObjectiveCMarshal.Initialize (in managed code) at startup. This happens
 *    in Runtime.InitializeCoreCLRBridge (in Runtime.CoreCLR.cs).
 *
 * 2) Types that can be toggled, must have the [ObjectiveCTrackedType]
 *    attribute (on any subclass). We put this attribute on NSObject.
 *    User-type peers that own the GCHandle ivar of their native object are toggled
 *    implicitly (NSObjectFlagsImplicitToggleRef). Other peers are toggled explicitly
 *    when needed (NSObjectFlagsRegisteredToggleRef, see NSObject.MarkDirty).
 *
 * 3) We have to call ObjectiveCMarshal.CreateReferenceTrackingHandle when an
 *    object is toggled. This callback returns a GCHandle for the managed
 *    object, and a pointer to native memory (size: 2 pointers) where we can
 *    store whatever we want. We store the native Handle, and the Flags
 *    property. Unfortunately this means duplicating information, and we have
 *    to make sure they're in sync. It didn't see a sane way around this
 *    though, because we need the Handle and the Flags somewhere accessible
 *    from native code during the GC (so we can't store them in managed
 *    memory), while at the same time we don't want to create an additional
 *    native block of memory for every NSObject, nor use some complex logic to
 *    support either a managed or a native storage. With the current solution
 *    we're only using additional native memory for toggled objects.
 *    Additionally, updates have to flow:
 *
 *    a) From managed to native for Handle and Flags, so we update the native
 *       memory (if it's there) when the Handle or Flags properties are set.
 *    b) From native to managed for a single flag value
 *       (NSObjectFlagsInFinalizerQueue), which we fetch in managed code in
 *       the Flags getter.
 *
 *    Note: we call ObjectiveCMarshal.CreateReferenceTrackingHandle for all
 *    NSObjects, not only toggled ones, because we need point 5) below to
 *    happen for all NSObjects, not just toggled ones.
 *
 * 4) The CoreCLR GC will invoke a callback we installed when calling
 *    ObjectiveCMarshal.Initialize to check if that toggled managed object can
 *    be collected or not. This callback is executed during the GC, which
 *    means it's very limited what we can do safely: but we can read and write
 *    to the memory given to us when the managed object was toggled, which is
 *    why we store the Handle and the Flags property - that's what we need to
 *    know to determine whether the managed object can be collected or not.
 *
 * 5) When the managed object is finalized, the GC will invoke another
 *    callback (xamarin_coreclr_reference_tracking_tracked_object_entered_finalization)
 *    to let us know, and we'll set the corresponding flag in the flags
 *
 * 6) Finally, the GCHandle we got in step 3) is freed when the managed peer
 *    is freed and removed from our object map.
 *
 * Caveat: we don't support the server GC (because it uses multiple threads,
 * and thus may call xamarin_coreclr_reference_tracking_begin_end_callback
 * from multiple threads for the same garbage collection, which we don't
 * support right now - but it may be possible to implement by using a
 * different lock in xamarin_gc_event).
 *
 * Ref: https://github.com/dotnet/runtime/issues/44659
 * Ref: https://github.com/dotnet/designs/blob/1bb5844c165195e2f633cb1dbe042c4b92aefc4d/accepted/2021/objectivec-interop.md
 */

void
xamarin_bridge_setup ()
{
}

void
xamarin_bridge_initialize ()
{
#if defined (TRACK_MONOOBJECTS)
	// Only capture the stack trace if requested explicitly, it has a very significant perf hit (monotouch-test is 3x slower).
	char *with_stacktraces = xamarin_copy_environment_variable ("MONOOBJECT_TRACKING_WITH_STACKTRACES");
	if (with_stacktraces && *with_stacktraces) {
		// Create a dictionary to store the stack traces
		CFDictionaryValueCallBacks value_callbacks = { 0 };
		value_callbacks.release = monoobject_dict_free_value;
		monoobject_dict = CFDictionaryCreateMutable (kCFAllocatorDefault, 0, NULL, &value_callbacks);

		xamarin_write_formatted (STDERR_FILENO, "Stack traces enabled for MonoObject tracking.\n");
	}
	free (with_stacktraces);
#endif // defined (TRACK_MONOOBJECTS)
}

void
xamarin_bridge_shutdown ()
{
	SList *list;

	// Free our list of MonoObject*s to free at process exist.
	// No need to keep the lock locked while we traverse the list, the only thing we need to protect
	// are reads and writes to the 'release_at_exit' variable, so let's do just that.
	pthread_mutex_lock (&monoobject_lock);
	list = release_at_exit;
	release_at_exit = NULL;
	pthread_mutex_unlock (&monoobject_lock);

	while (list) {
		xamarin_mono_object_release ((MonoObject **) &list->data);
		list = list->next;
	}
	s_list_free (list);

#if defined (TRACK_MONOOBJECTS)
	xamarin_bridge_dump_monoobjects ();
#endif
}

static bool reference_tracking_end = false;

/*
 * Native code can turn a weak reference into a strong one (objc_loadWeakRetained -> -retainWeakReference)
 * on any thread at any time, including while the GC is running. If that happens after the GC asked us
 * whether an object is referenced (and we said no), but before the GC decides to finalize the object,
 * native code ends up with an object whose managed peer is finalized (https://github.com/dotnet/macios/issues/27374).
 *
 * To fix this, every weak load lands on one side of a single decision point (the
 * HaveReferencesChanged callback, which the GC calls once after the last IsReferenced call):
 *
 * - Before it: -retainWeakReference succeeds and sets 'WeakReferenceGateChanged', and
 *   the GC keeps all tracked objects alive for this collection (unless we told the GC that
 *   all tracked objects are referenced, in which case they're all alive anyway). The GC does the
 *   same if a -retainWeakReference call is still in progress (it may not have retained the object
 *   yet, so -retainCount might not show it).
 * - After it: -retainWeakReference waits until the GC is done (the 'end' callback), and then fails if
 *   the object's managed peer was queued for finalization.
 *
 * Waiting in -retainWeakReference (which runs with an Objective-C side table lock held) is safe at
 * that point, because the GC won't call IsReferenced (which calls -retainCount, which takes side table
 * locks) again during the current collection.
 */
enum {
	WeakReferenceGateClosed = 1,
	WeakReferenceGateChanged = 2,
	// The remaining bits count the -retainWeakReference calls in progress.
	WeakReferenceGateInProgressUnit = 4,
};
static uint32_t weak_reference_gate_state;
static pthread_mutex_t weak_reference_gate_lock = PTHREAD_MUTEX_INITIALIZER;
static pthread_cond_t weak_reference_gate_condition = PTHREAD_COND_INITIALIZER;
// Whether xamarin_coreclr_reference_tracking_is_referenced_callback returned 0 for any object in the current GC.
// Only accessed from the GC thread.
static bool reference_tracking_found_unreferenced;

// This callback will be called once before the GC starts calling xamarin_coreclr_reference_tracking_is_referenced_callback,
// and once the GC is done. We keep track of which case we're in in the 'reference_tracking_end' variable, and raise the
// corresponding GC event. It will only be called once for each GC, both the begin and the end on the same thread.
void
xamarin_coreclr_reference_tracking_begin_end_callback ()
{
	LOG_CORECLR (stderr, "%s () reference_tracking_end: %i\n", __func__, reference_tracking_end);
	if (reference_tracking_end) {
		pthread_mutex_lock (&weak_reference_gate_lock);
		__atomic_and_fetch (&weak_reference_gate_state, ~(uint32_t) WeakReferenceGateClosed, __ATOMIC_SEQ_CST);
		pthread_cond_broadcast (&weak_reference_gate_condition);
		pthread_mutex_unlock (&weak_reference_gate_lock);

		xamarin_gc_event (MONO_GC_EVENT_POST_START_WORLD);
	} else {
		xamarin_gc_event (MONO_GC_EVENT_PRE_STOP_WORLD);

		reference_tracking_found_unreferenced = false;
		__atomic_and_fetch (&weak_reference_gate_state, ~(uint32_t) WeakReferenceGateChanged, __ATOMIC_SEQ_CST);
	}
	reference_tracking_end = !reference_tracking_end;
}

// This callback is called once per GC, after the last call to xamarin_coreclr_reference_tracking_is_referenced_callback.
// Returns 1 if any weak reference was turned into a strong one since the GC started, in which case the GC keeps all
// tracked objects alive for this collection. If we said every tracked object we were asked about is referenced, they're
// all alive anyway (the GC only asks about objects it hasn't found to be alive in other ways), so return 0 to avoid
// making the GC scan all tracked objects again.
int
xamarin_coreclr_reference_tracking_have_references_changed_callback ()
{
	uint32_t state = __atomic_fetch_or (&weak_reference_gate_state, (uint32_t) WeakReferenceGateClosed, __ATOMIC_SEQ_CST);
	bool changed = (state & WeakReferenceGateChanged) == WeakReferenceGateChanged || state >= WeakReferenceGateInProgressUnit;
	int rv = changed && reference_tracking_found_unreferenced ? 1 : 0;
	LOG_CORECLR (stderr, "%s () changed: %i found_unreferenced: %i => %i\n", __func__, changed, reference_tracking_found_unreferenced, rv);
	return rv;
}

// This is called by -retainWeakReference before it checks whether the managed peer is queued for finalization,
// and must be followed by a call to xamarin_coreclr_reference_tracking_synchronize_with_gc_end once the object
// has been retained (or not).
// It can't call managed code, nor take any lock the GC might hold while calling xamarin_coreclr_reference_tracking_is_referenced_callback.
void
xamarin_coreclr_reference_tracking_synchronize_with_gc ()
{
	uint32_t state = __atomic_load_n (&weak_reference_gate_state, __ATOMIC_SEQ_CST);
	while (true) {
		if ((state & WeakReferenceGateClosed) == 0) {
			// On failure, 'state' is updated with the current value, and we try again.
			if (__atomic_compare_exchange_n (&weak_reference_gate_state, &state, (state | WeakReferenceGateChanged) + WeakReferenceGateInProgressUnit, false, __ATOMIC_SEQ_CST, __ATOMIC_SEQ_CST))
				return;
			continue;
		}

		// The GC has made its decisions, but it hasn't told us which objects it'll finalize yet, so wait until it's done.
		// pthread_cond_wait is a cancellation point, and if this thread were cancelled while waiting, it would
		// never release the gate lock (nor the Objective-C runtime's lock), so disable cancellation while waiting.
		int cancel_state;
		pthread_setcancelstate (PTHREAD_CANCEL_DISABLE, &cancel_state);
		pthread_mutex_lock (&weak_reference_gate_lock);
		while ((__atomic_load_n (&weak_reference_gate_state, __ATOMIC_SEQ_CST) & WeakReferenceGateClosed) == WeakReferenceGateClosed)
			pthread_cond_wait (&weak_reference_gate_condition, &weak_reference_gate_lock);
		pthread_mutex_unlock (&weak_reference_gate_lock);
		pthread_setcancelstate (cancel_state, NULL);
		state = __atomic_load_n (&weak_reference_gate_state, __ATOMIC_SEQ_CST);
	}
}

void
xamarin_coreclr_reference_tracking_synchronize_with_gc_end ()
{
	// A GC may have started (and cleared 'WeakReferenceGateChanged') while this call was in progress, so set it again.
	// This must happen in the same atomic operation as decrementing the count, so that the GC sees at least one of them.
	uint32_t state = __atomic_load_n (&weak_reference_gate_state, __ATOMIC_SEQ_CST);
	// On failure, 'state' is updated with the current value, and we try again.
	while (!__atomic_compare_exchange_n (&weak_reference_gate_state, &state, (state - WeakReferenceGateInProgressUnit) | WeakReferenceGateChanged, false, __ATOMIC_SEQ_CST, __ATOMIC_SEQ_CST))
		;
}

// This callback is called by the GC to check whether a given managed object
// can be collected or not. The single 'ptr' argument is the native memory
// returned by the managed call to
// ObjectiveCMarshal.CreateReferenceTrackingHandle, and this memory can be
// accessed while the GC is running. In here we store the native Handle for
// the managed object, and any flags, both of which we need to know in this
// method to determine whether the corresponding managed object can be
// collected or not.
int
xamarin_coreclr_reference_tracking_is_referenced_callback (void* ptr)
{
	// This is a callback called by the GC, so there's not much we can do here safely.
	// Most importantly we can't call managed code, nor access managed memory.
	// But we can access the native memory given to us when the object was toggled
	// (and which is passed as the 'ptr' argument), so let's get the data we need from there.
	int rv = 0;
	struct NSObjectData *data = (struct NSObjectData *) ptr;
	enum NSObjectFlags flags = (enum NSObjectFlags) data->flags;
	bool isToggleRef = (flags & (NSObjectFlagsRegisteredToggleRef | NSObjectFlagsImplicitToggleRef)) != 0;
	id handle = data->handle;
	MonoToggleRefStatus res = (MonoToggleRefStatus) 0;

	if ((__atomic_load_n (&weak_reference_gate_state, __ATOMIC_SEQ_CST) & WeakReferenceGateClosed) == WeakReferenceGateClosed) {
		// The GC has already made its decisions, so this is a diagnostic call (for instance a heap walk
		// for a profiler). -retainWeakReference may be waiting for the GC while holding a lock -retainCount
		// needs, so don't call -retainCount (that could deadlock). The answer doesn't matter anymore anyway.
		LOG_CORECLR (stderr, "%s (%p -> handle: %p flags: 0x%x) => 1 (the GC has made its decisions)\n", __func__, ptr, handle, (unsigned) flags);
		return 1;
	}

	if (isToggleRef && handle != NULL) {
		res = xamarin_gc_toggleref_callback (flags, handle, NULL, NULL);

		switch (res) {
		case MONO_TOGGLE_REF_DROP:
			// There's no equivalent to DROP in CoreCLR, so just treat it as weak.
		case MONO_TOGGLE_REF_WEAK:
			rv = 0;
			break;
		case MONO_TOGGLE_REF_STRONG:
			rv = 1;
			break;
		default:
			LOG_CORECLR (stderr, "%s (%p -> handle: %p flags: %i): INVALID toggle ref value: %i\n", __func__, ptr, handle, flags, res);
			break;
		}
	} else {
		// A non-toggle ref or an object without a handle is effectively a weak gchandle.
		rv = 0;
	}

	if (rv == 0)
		reference_tracking_found_unreferenced = true;

	LOG_CORECLR (stderr, "%s (%p -> handle: %p flags: 0x%x) => %i (res: %i) isToggleRef: %i\n", __func__, ptr, handle, (unsigned) flags, rv, res, isToggleRef);

	return rv;
}

// This callback is called when an object is queued for finalization. The
// single 'ptr' argument is the native memory returned by the managed call to
// ObjectiveCMarshal.CreateReferenceTrackingHandle, and this memory can be
// accessed while the GC is running (which it is when this method is called).
// In here we set the NSObjectFlagsInFinalizerQueue flag, which managed code
// (the NSObject.flags property) will fetch.
void
xamarin_coreclr_reference_tracking_tracked_object_entered_finalization (void* ptr)
{
	struct NSObjectData *data = (struct NSObjectData *) ptr;
	__atomic_fetch_or ((uint32_t *) &data->flags, (uint32_t) NSObjectFlagsInFinalizerQueue, __ATOMIC_SEQ_CST);
	LOG_CORECLR (stderr, "%s (%p) flags: %i\n", __func__, ptr, (int) data->flags);
}

void
xamarin_coreclr_unhandled_exception_handler (void *context)
{
	// 'context' is the GCHandle returned by the managed Runtime.UnhandledExceptionPropagationHandler function.
	GCHandle exception_gchandle = (GCHandle) context;

	LOG_CORECLR (stderr, "%s (%p)\n", __func__, context);

	// xamarin_process_managed_exception_gchandle will free the GCHandle
	xamarin_process_managed_exception_gchandle (exception_gchandle);

	// The call to xamarin_process_managed_exception_gchandle should either abort or throw an Objective-C exception,
	// and in neither case should we end up here, so just assert.
	xamarin_assertion_message ("Failed to process unhandled managed exception.");
}

void
xamarin_enable_new_refcount ()
{
	// Nothing to do here.
}

/**
 * The runtimeconfig.json 'configProperties' are baked into the app as C arrays at build time
 * (see the generated main and Xamarin.Shared.Sdk.targets), and made available here through the
 * xamarin_runtime_config_property_* globals. This is simpler than the mobile-runtimeconfig binary
 * format used by MonoVM: no separate file to ship, mmap and decode at startup.
 */

// Input: the property keys + values passed to xamarin_bridge_vm_initialize
// Output: newly allocated arrays of property keys + values that include those passed to xamarin_bridge_vm_initialize together with those baked into the app from the runtimeconfig.json file
// Caller must free the allocated arrays + their elements
void
xamarin_bridge_compute_properties (int inputCount, const char **inputKeys, const char **inputValues, int* outputCount, const char ***outputKeys, const char ***outputValues)
{
	int runtimeConfigCount = xamarin_runtime_config_property_count;

	// Allocate the output arrays
	*outputCount = inputCount + runtimeConfigCount;
	*outputKeys = (const char **) calloc ((size_t) *outputCount, sizeof (char *));
	*outputValues = (const char **) calloc ((size_t) *outputCount, sizeof (char *));

	// Copy the runtimeconfig properties baked into the app
	for (int i = 0; i < runtimeConfigCount; i++) {
		(*outputKeys) [i] = strdup (xamarin_runtime_config_property_keys [i]);
		(*outputValues) [i] = strdup (xamarin_runtime_config_property_values [i]);
	}

	// Copy the input properties
	for (int i = 0; i < inputCount; i++) {
		if (inputKeys [i] != NULL && inputValues [i] != NULL) {
			(*outputKeys) [i + runtimeConfigCount] = strdup (inputKeys [i]);
			(*outputValues) [i + runtimeConfigCount] = strdup (inputValues [i]);
		} else {
			NSString *key = inputKeys [i] == NULL ? @"(null)" : [NSString stringWithUTF8String: inputKeys [i]];
			NSString *value = inputValues [i] == NULL ? @"(null)" : [NSString stringWithUTF8String: inputValues [i]];
			NSLog (@PRODUCT ": No name/value specified for runtime property %@=%@", key, value);
		}
	}
}

#if !defined (NATIVEAOT)
bool
xamarin_bridge_vm_initialize (int propertyCount, const char **propertyKeys, const char **propertyValues)
{
	int rv;

#if defined (DEBUG) && !TARGET_OS_SIMULATOR && !TARGET_OS_MACCATALYST && !TARGET_OS_OSX
	// If mlaunch is going to set up port forwarding (and change environment variables such
	// as the hot reload websocket endpoint), wait for that to complete before we initialize
	// CoreCLR - otherwise CoreCLR (and the startup hooks) may read/cache the old values.
	monotouch_wait_for_port_forwarding ();
#endif

	int combinedPropertyCount = 0;
	const char **combinedPropertyKeys = NULL;
	const char **combinedPropertyValues = NULL;

	xamarin_bridge_compute_properties (propertyCount, propertyKeys, propertyValues, &combinedPropertyCount, &combinedPropertyKeys, &combinedPropertyValues);

	const char *executablePath = [[[[NSBundle mainBundle] executableURL] path] UTF8String];
	rv = coreclr_initialize (
		executablePath,
		xamarin_executable_name,
		combinedPropertyCount,
		combinedPropertyKeys,
		combinedPropertyValues,
		&coreclr_handle,
		&coreclr_domainId
		);

	for (int i = 0; i < combinedPropertyCount; i++) {
		free ((void *) combinedPropertyKeys [i]);
		free ((void *) combinedPropertyValues [i]);
	}
	free ((void *) combinedPropertyKeys);
	free ((void *) combinedPropertyValues);

	LOG_CORECLR (stderr, "xamarin_vm_initialize (%i, %p, %p): rv: %i domainId: %i handle: %p\n", combinedPropertyCount, combinedPropertyKeys, combinedPropertyValues, rv, coreclr_domainId, coreclr_handle);

	if (rv != 0) {
		LOG (PRODUCT ": The call to 'coreclr_initialize' failed: %i (%p)\n", rv, (void *) (intptr_t) rv);
	}

	return rv == 0;
}
#endif // !defined (NATIVEAOT)

void
xamarin_install_nsautoreleasepool_hooks ()
{
	// No need to do anything here for CoreCLR.
}

void
mono_runtime_set_pending_exception (MonoException *exc, mono_bool overwrite)
{
	LOG_CORECLR (stderr, "%s (%p, %i)\n", __func__, exc, overwrite);
	xamarin_bridge_set_pending_exception (exc);
}

void
xamarin_handle_bridge_exception (GCHandle gchandle, const char *method)
{
	if (gchandle == INVALID_GCHANDLE)
		return;

	if (method == NULL)
		method = "<unknown method>";

	xamarin_write_formatted (STDERR_FILENO, "%s threw an exception: %p => %s\n", method, gchandle, [xamarin_print_all_exceptions (gchandle) UTF8String]);
	xamarin_assertion_message ("%s threw an exception: %p = %s", method, gchandle, [xamarin_print_all_exceptions (gchandle) UTF8String]);
}

#if !defined (NATIVEAOT)
typedef void (*xamarin_runtime_initialize_decl)(struct InitializationOptions* options, GCHandle* exception_gchandle);
void
xamarin_bridge_call_runtime_initialize (struct InitializationOptions* options, GCHandle* exception_gchandle)
{
	void *del = NULL;
	int rv = coreclr_create_delegate (coreclr_handle, coreclr_domainId, PRODUCT ", Version=0.0.0.0", "ObjCRuntime.Runtime", "SafeInitialize", &del);
	if (rv != 0)
		xamarin_assertion_message ("xamarin_bridge_call_runtime_initialize: failed to create delegate: %i\n", rv);

	xamarin_runtime_initialize_decl runtime_initialize = (xamarin_runtime_initialize_decl) del;
	runtime_initialize (options, exception_gchandle);
}
#endif // !defined (NATIVEAOT)

void
xamarin_bridge_register_product_assembly (GCHandle* exception_gchandle)
{
#if !defined (NATIVEAOT)
	MonoAssembly *assembly;
	assembly = xamarin_open_and_register (PRODUCT_DUAL_ASSEMBLY, exception_gchandle);
	xamarin_mono_object_release (&assembly);
#endif // !defined (NATIVEAOT)
}

MonoMethod *
xamarin_bridge_get_mono_method (MonoReflectionMethod *method)
{
	// MonoMethod and MonoReflectionMethod are identical in CoreCLR (both are actually MonoObjects).
	// However, we're returning a retained object, so we need to retain here.
	xamarin_mono_object_retain (method);
	LOG_CORECLR (stderr, "%s (%p): rv: %p\n", __func__, method, method);
	return method;
}

MonoType *
xamarin_get_nsnumber_type ()
{
	// xamarin_bridge_lookup_class returns a MonoClass*, and this method returns a MonoType*,
	// but they're interchangeable for CoreCLR (they're all just MonoObject*s), so this is fine.
	MonoClass *rv = xamarin_bridge_lookup_class (XamarinLookupTypes_Foundation_NSNumber);
	LOG_CORECLR (stderr, "%s () => %p\n", __func__, rv);
	return rv;
}

MonoType *
xamarin_get_nsvalue_type ()
{
	// xamarin_bridge_lookup_class returns a MonoClass*, and this method returns a MonoType*,
	// but they're interchangeable for CoreCLR (they're all just MonoObject*s), so this is fine.
	MonoClass *rv = xamarin_bridge_lookup_class (XamarinLookupTypes_Foundation_NSValue);
	LOG_CORECLR (stderr, "%s () => %p\n", __func__, rv);
	return rv;
}

void
xamarin_mono_object_retain (MonoObject *mobj)
{
	atomic_fetch_add (&mobj->reference_count, 1);
}

void
xamarin_mono_object_release (MonoObject **mobj_ref)
{
	MonoObject *mobj = *mobj_ref;

	if (mobj == NULL)
		return;

	int rc = atomic_fetch_sub (&mobj->reference_count, 1) - 1;
	if (rc == 0) {
		if (mobj->gchandle != INVALID_GCHANDLE) {
			xamarin_gchandle_free (mobj->gchandle);
			mobj->gchandle = INVALID_GCHANDLE;
		}

		xamarin_free (mobj->struct_value); // allocated using Marshal.AllocHGlobal.

		xamarin_free (mobj); // allocated using Marshal.AllocHGlobal.

#if defined (TRACK_MONOOBJECTS)
		if (monoobject_dict != NULL) {
			pthread_mutex_lock (&monoobject_lock);
			CFDictionaryRemoveValue (monoobject_dict, mobj);
			pthread_mutex_unlock (&monoobject_lock);
		}
		atomic_fetch_add (&monoobject_destroyed, 1);
#endif
	}

	*mobj_ref = NULL;
}

void
xamarin_mono_object_release_at_process_exit (MonoObject *mobj)
{
	pthread_mutex_lock (&monoobject_lock);
	release_at_exit = s_list_prepend (release_at_exit, mobj);
	pthread_mutex_unlock (&monoobject_lock);
}

/* Implementation of the Mono Embedding API */

// returns a retained MonoAssembly *
MonoAssembly *
mono_assembly_open (const char * filename, MonoImageOpenStatus * status)
{
	MonoAssembly *rv = xamarin_find_assembly (filename);

	LOG_CORECLR (stderr, "mono_assembly_open (%s, %p) => MonoObject=%p GCHandle=%p\n", filename, status, rv, rv->gchandle);

	if (status != NULL)
		*status = rv == NULL ? MONO_IMAGE_ERROR_ERRNO : MONO_IMAGE_OK;

	return rv;
}

const char *
mono_class_get_namespace (MonoClass * klass)
{
	char *rv = xamarin_bridge_class_get_namespace (klass);

	LOG_CORECLR (stderr, "%s (%p) => %s\n", __func__, klass, rv);

	return rv;
}

const char *
mono_class_get_name (MonoClass * klass)
{
	char *rv = xamarin_bridge_class_get_name (klass);

	LOG_CORECLR (stderr, "%s (%p) => %s\n", __func__, klass, rv);

	return rv;
}

char *
mono_method_full_name (MonoMethod *method, mono_bool signature)
{
	char *rv = xamarin_bridge_get_method_full_name (method);

	LOG_CORECLR (stderr, "%s (%p, %i) => %s\n", __func__, method, signature, rv);

	return rv;
}

MonoDomain *
mono_domain_get (void)
{
	// This is not needed for CoreCLR.
	return NULL;
}

MonoType *
mono_class_get_type (MonoClass *klass)
{
	// MonoClass and MonoType are identical in CoreCLR (both are actually MonoObjects).
	// However, we're returning a retained object, so we need to retain here.
	MonoType *rv = klass;

	xamarin_mono_object_retain (rv);

	LOG_CORECLR (stderr, "%s (%p) => %p\n", __func__, klass, rv);

	return rv;
}

// returns a retained MonoReflectionAssembly *
MonoReflectionAssembly *
mono_assembly_get_object (MonoDomain * domain, MonoAssembly * assembly)
{
	// MonoAssembly and MonoReflectionAssembly are identical in CoreCLR (both are actually MonoObjects).
	// However, we're returning a retained object, so we need to retain here.
	xamarin_mono_object_retain (assembly);
	LOG_CORECLR (stderr, "mono_assembly_get_object (%p, %p): rv: %p\n", domain, assembly, assembly);
	return assembly;
}

MonoReflectionMethod *
mono_method_get_object (MonoDomain *domain, MonoMethod *method, MonoClass *refclass)
{
	// MonoMethod and MonoReflectionMethod are identical in CoreCLR (both are actually MonoObjects).
	// However, we're returning a retained object, so we need to retain here.
	MonoReflectionMethod *rv = method;

	xamarin_mono_object_retain (rv);

	LOG_CORECLR (stderr, "%s (%p, %p, %p) => %p\n", __func__, domain, method, refclass, rv);

	return rv;
}

MonoType *
mono_reflection_type_get_type (MonoReflectionType *reftype)
{
	// MonoType and MonoReflectionType are identical in CoreCLR (both are actually MonoObjects).
	// However, we're returning a retained object, so we need to retain here.
	MonoType *rv = reftype;
	xamarin_mono_object_retain (rv);
	LOG_CORECLR (stderr, "%s (%p) => %p\n", __func__, reftype, rv);
	return rv;
}

#if !defined (NATIVEAOT)
int
mono_jit_exec (MonoDomain * domain, MonoAssembly * assembly, int argc, const char** argv)
{
	unsigned int exitCode = 0;

	char *assemblyPath = xamarin_bridge_get_assembly_location (assembly->gchandle);

	if (argc > 0) {
		// The first argument is to the native executable, which we don't want to pass on to native code.
		argc--;
		argv = &argv [1];
	}

	LOG_CORECLR (stderr, "mono_jit_exec (%p, %p, %i, %p) => EXECUTING %s\n", domain, assembly, argc, argv, assemblyPath);
	for (int i = 0; i < argc; i++) {
		LOG_CORECLR (stderr, "    Argument #%i: %s\n", i + 1, argv [i]);
	}

	int rv = coreclr_execute_assembly (coreclr_handle, coreclr_domainId, argc, argv, assemblyPath, &exitCode);

	LOG_CORECLR (stderr, "mono_jit_exec (%p, %p, %i, %p) => EXECUTING %s rv: %i exitCode: %i\n", domain, assembly, argc, argv, assemblyPath, rv, exitCode);

	xamarin_free (assemblyPath);

	if (rv != 0)
		xamarin_assertion_message ("mono_jit_exec failed: %i\n", rv);

	return (int) exitCode;
}
#endif // !defined (NATIVEAOT)

MonoGHashTable *
mono_g_hash_table_new_type (GHashFunc hash_func, GEqualFunc key_equal_func, MonoGHashGCType type)
{
	MonoGHashTable *rv = xamarin_bridge_mono_hash_table_create (hash_func, key_equal_func, type);

	LOG_CORECLR (stderr, "%s (%p, %p, %u) => %p\n", __func__, hash_func, key_equal_func, type, rv);

	return rv;
}

gpointer
mono_g_hash_table_lookup (MonoGHashTable *hash, gconstpointer key)
{
	MonoObject *rv = xamarin_bridge_mono_hash_table_lookup (hash, key);
	LOG_CORECLR (stderr, "%s (%p, %p) => %p\n", __func__, hash, key, rv);
	return rv;
}

void
mono_g_hash_table_insert (MonoGHashTable *hash, gpointer k, gpointer v)
{
	MonoObject *obj = (MonoObject *) v;
	LOG_CORECLR (stderr, "%s (%p, %p, %p)\n", __func__, hash, k, v);
	xamarin_bridge_mono_hash_table_insert (hash, k, obj);
}

MonoClass *
mono_method_get_class (MonoMethod * method)
{
	MonoClass *rv = xamarin_bridge_get_method_declaring_type (method);
	LOG_CORECLR (stderr, "%s (%p) => %p\n", __func__, method, rv);
	return rv;
}

MonoClass *
mono_object_get_class (MonoObject * obj)
{
	MonoClass *rv = xamarin_bridge_object_get_type (obj);
	LOG_CORECLR (stderr, "%s (%p) => %p\n", __func__, obj, rv);
	return rv;
}

MonoObject *
mono_object_isinst (MonoObject * obj, MonoClass * klass)
{
	bool rv = xamarin_bridge_isinstance (obj, klass);
	LOG_CORECLR (stderr, "%s (%p, %p) => %i\n", __func__, obj, klass, rv);
	return rv ? obj : NULL;
}

MonoObject *
mono_value_box (MonoDomain *domain, MonoClass *klass, void *val)
{
	MonoObject *rv = xamarin_bridge_box (klass, val);
	LOG_CORECLR (stderr, "%s (%p, %p, %p) => %p\n", __func__, domain, klass, val, rv);
	return rv;
}

void *
mono_object_unbox (MonoObject *obj)
{
	void *rv = obj->struct_value;

	if (rv == NULL)
		xamarin_assertion_message ("%s (%p) => no struct value?\n", __func__, obj);

	LOG_CORECLR (stderr, "%s (%p) => %p\n", __func__, obj, rv);

	return rv;
}

// Return value: NULL, or a retained MonoObject* that must be freed with xamarin_mono_object_release.
// Returns NULL in case of exception.
MonoObject *
mono_runtime_invoke (MonoMethod * method, void * obj, void ** params, MonoObject ** exc)
{
	MonoObject *rv = NULL;
	GCHandle exception_gchandle = INVALID_GCHANDLE;

	LOG_CORECLR (stderr, "%s (%p, %p, %p, %p)\n", __func__, method, obj, params, exc);

	rv = xamarin_bridge_runtime_invoke_method (method, (MonoObject *) obj, params, &exception_gchandle);

	if (exc == NULL) {
		xamarin_handle_bridge_exception (exception_gchandle, __func__);
	} else {
		*exc = xamarin_gchandle_unwrap (exception_gchandle);
	}

	return rv;
}

MonoException *
xamarin_create_system_exception (const char *message)
{
	MonoException *rv = xamarin_bridge_create_exception (XamarinExceptionTypes_System_Exception, message);
	LOG_CORECLR (stderr, "%s (%p) => %p\n", __func__, message, rv);
	return rv;
}

MonoException *
xamarin_create_system_invalid_cast_exception (const char *message)
{
	MonoException *rv = xamarin_bridge_create_exception (XamarinExceptionTypes_System_InvalidCastException, message);
	LOG_CORECLR (stderr, "%s (%p) => %p\n", __func__, message, rv);
	return rv;
}

MonoException *
xamarin_create_system_entry_point_not_found_exception (const char *entrypoint)
{
	MonoException *rv = xamarin_bridge_create_exception (XamarinExceptionTypes_System_EntryPointNotFoundException, entrypoint);
	LOG_CORECLR (stderr, "%s (%p) => %p\n", __func__, entrypoint, rv);
	return rv;
}

MonoException *
mono_get_exception_out_of_memory ()
{
	MonoException *rv = xamarin_bridge_create_exception (XamarinExceptionTypes_System_OutOfMemoryException, NULL);
	LOG_CORECLR (stderr, "%s () => %p\n", __func__, rv);
	return rv;
}

MonoMethodSignature *
mono_method_signature (MonoMethod* method)
{
	MonoMethodSignature *rv = xamarin_bridge_method_get_signature (method);

	LOG_CORECLR (stderr, "%s (%p) => %p\n", __func__, method, rv);

	return rv;
}

MonoType *
mono_signature_get_params (MonoMethodSignature* sig, void ** iter)
{
	int* p = (int *) iter;
	if (*p >= sig->parameter_count) {
		LOG_CORECLR (stderr, "%s (%p, %p => %i) => DONE\n", __func__, sig, iter, *p);
		return NULL;
	}

	MonoObject *rv = sig->parameters [*p];
	xamarin_mono_object_retain (rv);

	LOG_CORECLR (stderr, "%s (%p, %p => %i) => %p NEXT\n", __func__, sig, iter, *p, rv->gchandle);

	*p = *p + 1;

	return rv;
}

MonoType *
mono_signature_get_return_type (MonoMethodSignature* sig)
{
	MonoType *rv = sig->return_type;
	xamarin_mono_object_retain (rv);

	LOG_CORECLR (stderr, "%s (%p) => %p\n", __func__, sig, rv);

	return rv;
}

MonoReflectionType *
mono_type_get_object (MonoDomain *domain, MonoType *type)
{
	MonoReflectionType *rv = type;

	xamarin_mono_object_retain (rv);

	LOG_CORECLR (stderr, "%s (%p, %p) => %p\n", __func__, domain, type, rv);

	return rv;
}

void
xamarin_bridge_free_mono_signature (MonoMethodSignature **psig)
{
	MonoMethodSignature *sig = *psig;

	if (sig == NULL)
		return;

	xamarin_mono_object_release (&sig->method);
	for (int i = 0; i < sig->parameter_count; i++) {
		xamarin_mono_object_release (&sig->parameters [i]);
	}
	xamarin_mono_object_release (&sig->return_type);

	mono_free (sig);

	*psig = NULL;
}

void
mono_free (void *ptr)
{
	free (ptr);
}

mono_bool
mono_thread_detach_if_exiting ()
{
	// Nothing to do here for CoreCLR.
	return true;
}

MonoClass *
mono_class_from_mono_type (MonoType *type)
{
	MonoClass *rv = xamarin_bridge_type_to_class (type);
	LOG_CORECLR (stderr, "%s (%p) => %p\n", __func__, type, rv);
	return rv;
}

MonoClass *
mono_get_string_class ()
{
	MonoClass *rv = xamarin_bridge_lookup_class (XamarinLookupTypes_System_String);
	LOG_CORECLR (stderr, "%s () => %p.\n", __func__, rv);
	return rv;
}

mono_bool
mono_class_is_enum (MonoClass *klass)
{
	bool rv = xamarin_bridge_is_enum (klass);

	LOG_CORECLR (stderr, "%s (%p) => %i\n", __func__, klass, rv);

	return rv;
}

MonoType *
mono_class_enum_basetype (MonoClass *klass)
{
	MonoType *rv = xamarin_bridge_get_enum_basetype (klass);

	LOG_CORECLR (stderr, "%s (%p) => %p\n", __func__, klass, rv);

	return rv;
}

mono_bool
mono_type_is_byref (MonoType *type)
{
	bool rv = xamarin_bridge_is_byref (type);

	LOG_CORECLR (stderr, "%s (%p) => %i\n", __func__, type, rv);

	return rv;
}

mono_bool
mono_class_is_delegate (MonoClass *klass)
{
	bool rv = xamarin_bridge_is_delegate (klass);
	LOG_CORECLR (stderr, "%s (%p) => %i\n", __func__, klass, rv);
	return rv;
}

mono_bool
mono_class_is_valuetype (MonoClass * klass)
{
	bool rv = xamarin_bridge_is_valuetype (klass);

	LOG_CORECLR (stderr, "%s (%p) => %i\n", __func__, klass, rv);

	return rv;
}

int32_t
mono_class_value_size (MonoClass *klass, uint32_t *align)
{
	int32_t rv = xamarin_bridge_sizeof (klass);

	LOG_CORECLR (stderr, "%s (%p, %p) => %i\n", __func__, klass, align, rv);

	return rv;
}

gboolean
mono_class_is_nullable (MonoClass * klass)
{
	bool rv = xamarin_bridge_is_nullable (klass);

	LOG_CORECLR (stderr, "%s (%p) => %i\n", __func__, klass, rv);

	return rv;
}

MonoClass *
mono_class_get_element_class (MonoClass *klass)
{
	MonoClass *rv = xamarin_bridge_get_element_class (klass);
	LOG_CORECLR (stderr, "%s (%p) => %p\n", __func__, klass, rv);
	return rv;
}

MonoClass *
mono_class_get_nullable_param (MonoClass * klass)
{
	MonoClass *rv = xamarin_bridge_get_nullable_element_type (klass);
	LOG_CORECLR (stderr, "%s (%p) => %p\n", __func__, klass, rv);
	return rv;
}

bool
xamarin_is_class_nsobject (MonoClass *cls)
{
	return xamarin_bridge_is_class_of_type (cls, XamarinLookupTypes_Foundation_NSObject);
}

bool
xamarin_is_class_inativeobject (MonoClass *cls)
{
	return xamarin_bridge_is_class_of_type (cls, XamarinLookupTypes_ObjCRuntime_INativeObject);
}

bool
xamarin_is_class_nativehandle (MonoClass *cls)
{
	return xamarin_bridge_is_class_of_type (cls, XamarinLookupTypes_ObjCRuntime_NativeHandle);
}

bool
xamarin_is_class_array (MonoClass *cls)
{
	return xamarin_bridge_is_class_of_type (cls, XamarinLookupTypes_System_Array);
}

bool
xamarin_is_class_nsnumber (MonoClass *cls)
{
	return xamarin_bridge_is_class_of_type (cls, XamarinLookupTypes_Foundation_NSNumber);
}

bool
xamarin_is_class_nsvalue (MonoClass *cls)
{
	return xamarin_bridge_is_class_of_type (cls, XamarinLookupTypes_Foundation_NSValue);
}

bool
xamarin_is_class_nsstring (MonoClass *cls)
{
	return xamarin_bridge_is_class_of_type (cls, XamarinLookupTypes_Foundation_NSString);
}

bool
xamarin_is_class_intptr (MonoClass *cls)
{
	return xamarin_bridge_is_class_of_type (cls, XamarinLookupTypes_System_IntPtr);
}

bool
xamarin_is_class_string (MonoClass *cls)
{
	return xamarin_bridge_is_class_of_type (cls, XamarinLookupTypes_System_String);
}

MonoArray *
mono_array_new (MonoDomain *domain, MonoClass *eclass, uintptr_t n)
{
	MonoArray *rv = xamarin_bridge_create_array (eclass, n);
	LOG_CORECLR (stderr, "%s (%p, %p, %" PRIdPTR ") => %p\n", __func__, domain, eclass, n, rv);
	return rv;
}

uintptr_t
mono_array_length (MonoArray *array)
{
	uintptr_t rv = (uintptr_t) xamarin_bridge_get_array_length (array);
	LOG_CORECLR (stderr, "%s (%p) => %llu\n", __func__, array, (uint64_t) rv);
	return rv;
}

char *
mono_string_to_utf8 (MonoString *string_obj)
{
	char *rv = xamarin_bridge_string_to_utf8 (string_obj);

	LOG_CORECLR (stderr, "%s (%p) => %s\n", __func__, string_obj, rv);

	return rv;
}

MonoString *
mono_string_new (MonoDomain *domain, const char *text)
{
	MonoString *rv = xamarin_bridge_new_string (text);

	LOG_CORECLR (stderr, "%s (%p, %s) => %p\n", __func__, domain, text, rv);

	return rv;
}

void
xamarin_bridge_raise_unhandled_exception_event (GCHandle exception_gchandle)
{
	xamarin_bridge_raise_appdomain_unhandled_exception_event (exception_gchandle);
}

#endif // CORECLR_RUNTIME
