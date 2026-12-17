/* -*- Mode: C; tab-width: 8; indent-tabs-mode: t; c-basic-offset: 8 -*- */
/*
 * runtime-internal.h: This header is not shipped with Xamarin.iOS/Mac.
 *
 *  Authors: Rolf Bjarne Kvinge
 *
 *  Copyright (C) 2014 Xamarin Inc. (www.xamarin.com)
 *
 */

#ifndef __RUNTIME_INTERNAL_H__
#define __RUNTIME_INTERNAL_H__

#include "xamarin/xamarin.h"
#include "native-support.h"

#define PRINT(...) do { xamarin_c_printf (__VA_ARGS__); } while (0);
#define LOG(...) do { if (xamarin_log_level > 0) xamarin_c_printf (__VA_ARGS__); } while (0);
#define PRINT_OBJC(...) do { xamarin_objc_printf (__VA_ARGS__); } while (0);
#define LOG_OBJC(...) do { if (xamarin_log_level > 0) xamarin_objc_printf (__VA_ARGS__); } while (0);

void xamarin_launch_time_print (const char *msg);
#define XAMARIN_LAUNCH_TIME_PRINT(msg) \
	xamarin_launch_time_print (msg);

// Uncomment the TRACK_MONOOBJECTS define to show a summary at process exit of
// the MonoObjects that were created, and if any were not freed. If there are
// leaked MonoObjects, a list of them will be printed.
// This has an equivalent variable in src/ObjCRuntime/Runtime.CoreCLR.cs,
// which must be set for tracking to work.
//#define TRACK_MONOOBJECTS

#ifdef __cplusplus
extern "C" {
#endif

char *xamarin_copy_environment_variable (const char *name);
bool xamarin_copy_path (NSString *candidate, char *path, size_t capacity);

void *xamarin_marshal_return_value (SEL sel, MonoType *mtype, const char *type, MonoObject *retval, bool retain, MonoMethod *method, MethodDescription *desc, GCHandle *exception_gchandle);

void xamarin_dyn_objc_msgSend ();
void xamarin_dyn_objc_msgSendSuper ();
bool xamarin_is_managed_pending_exception (void);
void xamarin_process_nsexception_with_managed_pending (NSException *ns_exception, bool throwManagedAsDefault, GCHandle *output_exception);
void xamarin_dyn_objc_msgSend_stret ();
void xamarin_dyn_objc_msgSendSuper_stret ();

static inline size_t align_size (size_t target, uint64_t alignment)
{
	target = (target + (alignment - 1)) & ~(alignment - 1);
	return target;
}

static inline unsigned long align_ulong (unsigned long target, unsigned long alignment)
{
	target = (target + (alignment - 1)) & ~(alignment - 1);
	return target;
}

static inline int32_t align_int32 (int32_t target, int32_t alignment)
{
	target = (target + (alignment - 1)) & ~(alignment - 1);
	return target;
}

static inline void* align_ptr (void* target, uint64_t alignment)
{
	uint64_t ptr = (uint64_t) target;
	ptr = (ptr + (alignment - 1)) & ~(alignment - 1);
	return (void *) ptr;
}


#ifdef __cplusplus
}
#endif
/*
 * XamarinGCHandle
 *
 * This is an ObjC type that ties the lifetime of a GCHandle to the lifetime of itself.
 * It stores a GCHandle, and frees the GCHandle in dealloc.
 */
@interface XamarinGCHandle : NSObject {
@public
	GCHandle handle;
}
+(XamarinGCHandle *) createWithHandle: (GCHandle) handle;
-(void) dealloc;
-(GCHandle) getHandle;
@end

#endif /* __RUNTIME_INTERNAL_H__ */
