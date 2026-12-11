// 
// CVEnums.cs
//
// Authors: Mono Team
//     
// Copyright 2011 Novell, Inc
// Copyright 2011-2014 Xamarin Inc
//
// Permission is hereby granted, free of charge, to any person obtaining
// a copy of this software and associated documentation files (the
// "Software"), to deal in the Software without restriction, including
// without limitation the rights to use, copy, modify, merge, publish,
// distribute, sublicense, and/or sell copies of the Software, and to
// permit persons to whom the Software is furnished to do so, subject to
// the following conditions:
// 
// The above copyright notice and this permission notice shall be
// included in all copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
// EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
// MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND
// NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE
// LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION
// OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION
// WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
//
using CoreFoundation;

#nullable enable

namespace CoreVideo {

	// uint32_t -> CVBuffer.h
	/// <summary>An enumeration whose values specify whether a buffer attachment should or should not propagate.</summary>
	[MacCatalyst (13, 1)]
	public enum CVAttachmentMode : uint {
		/// <summary>The attachment is not copied when attachments are propagated to another buffer.</summary>
		ShouldNotPropagate = 0,
		/// <summary>The attachment is copied when attachments are propagated to another buffer, for example with <see cref="CoreVideo.CVBuffer.PropagateAttachments(CoreVideo.CVBuffer)" />.</summary>
		ShouldPropagate = 1,
	}

	/// <summary>Flags that specify how the base address of a <see cref="CoreVideo.CVPixelBuffer" /> is locked and unlocked.</summary>
	/// <remarks>Pass the same flags to <see cref="CoreVideo.CVPixelBuffer.Lock(CoreVideo.CVPixelBufferLock)" /> and <see cref="CoreVideo.CVPixelBuffer.Unlock(CoreVideo.CVPixelBufferLock)" />; using different flags for the lock and the unlock results in undefined behavior.</remarks>
	[Flags]
	[MacCatalyst (13, 1)]
	[NativeName ("CVPixelBufferLockFlags")]
	public enum CVPixelBufferLock : ulong {
		/// <summary>The pixel data might be modified while the buffer is locked.</summary>
		None = 0x00000000,
		/// <summary>The pixel data will not be modified while the buffer is locked, which avoids invalidating any existing caches of the buffer contents.</summary>
		ReadOnly = 0x00000001,
	}

	// int32_t -> CVReturn.h
	/// <summary>Possible status codes for CoreVideo functions.</summary>
	[MacCatalyst (13, 1)]
	public enum CVReturn : int {
		/// <summary>The function completed successfully.</summary>
		Success = 0,
		/// <summary>Marks the beginning of the range of Core Video status codes.</summary>
		First = -6660,
		/// <summary>An unspecified error occurred.</summary>
		Error = First,
		/// <summary>At least one argument is invalid, either because it is out of range or because it has the wrong type.</summary>
		InvalidArgument = -6661,
		/// <summary>A buffer or buffer pool could not be allocated, most likely because of a lack of resources.</summary>
		AllocationFailed = -6662,
		/// <summary>The operation is not supported.</summary>
		Unsupported = -6663,
		/// <summary>A display link cannot be created for the specified display.</summary>
		InvalidDisplay = -6670,
		/// <summary>The display link has already been started and is running.</summary>
		DisplayLinkAlreadyRunning = -6671,
		/// <summary>The display link is not running.</summary>
		DisplayLinkNotRunning = -6672,
		/// <summary>The display link's output callback has not been set.</summary>
		DisplayLinkCallbacksNotSet = -6673,
		/// <summary>The requested pixel format is not supported for this buffer type.</summary>
		InvalidPixelFormat = -6680,
		/// <summary>The requested size, most likely too large, is not supported for this buffer type.</summary>
		InvalidSize = -6681,
		/// <summary>A buffer cannot be created with the specified attributes.</summary>
		InvalidPixelBufferAttributes = -6682,
		/// <summary>The buffer cannot be used with OpenGL because OpenGL does not support its size, pixel format, or attributes.</summary>
		PixelBufferNotOpenGLCompatible = -6683,
		/// <summary>The buffer cannot be used with Metal because Metal does not support its size, pixel format, or attributes.</summary>
		PixelBufferNotMetalCompatible = -6684,
		/// <summary>The allocation failed because it would have exceeded the pool's allocation threshold.</summary>
		WouldExceedAllocationThreshold = -6689,
		/// <summary>The allocation for the buffer pool failed, most likely because of a lack of resources or out-of-range parameters.</summary>
		PoolAllocationFailed = -6690,
		/// <summary>A buffer pool cannot be created with the specified attributes.</summary>
		InvalidPoolAttributes = -6691,
		/// <summary>A scan of the buffer pool did not complete because of a concurrent operation; the scan can be retried.</summary>
		Retry = -6692,
		/// <summary>Marks the end of the range of Core Video status codes.</summary>
		Last = -6699,
	}


	// uint64_t -> CVBase.h
	/// <summary>A flagging enumeration. Currently only contains a <c>None</c> value of 0.</summary>
	[MacCatalyst (13, 1)]
	public enum CVOptionFlags : long {
		/// <summary>No options are specified.</summary>
		None = 0,
	}

	/// <summary>An enumeration that can flag whether a <see cref="CoreVideo.CVTime" /> is unknown.</summary>
	[Flags]
	[MacCatalyst (13, 1)]
	public enum CVTimeFlags : int {
		/// <summary>The time value is indefinite.</summary>
		IsIndefinite = 1 << 0,
	}

	/// <summary>An enumeration whose values can flag validity of a timestamp or field in a <see cref="CoreVideo.CVTimeStamp" />.</summary>
	[Flags]
	[MacCatalyst (13, 1)]
	public enum CVTimeStampFlags : ulong {
		/// <summary>The <see cref="CoreVideo.CVTimeStamp.VideoTime" /> field is valid.</summary>
		VideoTimeValid = (1 << 0),
		/// <summary>The <see cref="CoreVideo.CVTimeStamp.HostTime" /> field is valid.</summary>
		HostTimeValid = (1 << 1),
		/// <summary>The <see cref="CoreVideo.CVTimeStamp.SMPTETime" /> field is valid.</summary>
		SMPTETimeValid = (1 << 2),
		/// <summary>The <see cref="CoreVideo.CVTimeStamp.VideoRefreshPeriod" /> field is valid.</summary>
		VideoRefreshPeriodValid = (1 << 3),
		/// <summary>The <see cref="CoreVideo.CVTimeStamp.RateScalar" /> field is valid.</summary>
		RateScalarValid = (1 << 4),
		/// <summary>The timestamp refers to the top field of an interlaced frame.</summary>
		TopField = (1 << 16),
		/// <summary>The timestamp refers to the bottom field of an interlaced frame.</summary>
		BottomField = (1 << 17),
		/// <summary>A combination of <see cref="VideoTimeValid" /> and <see cref="HostTimeValid" />: both the video time and the host time are valid.</summary>
		VideoHostTimeValid = (VideoTimeValid | HostTimeValid),
		/// <summary>A combination of <see cref="TopField" /> and <see cref="BottomField" />, used to detect interlaced output. The output is interlaced if either flag is set, so test it with <c>(flags &amp; CVTimeStampFlags.IsInterlaced) != 0</c> instead of <c>HasFlag</c>.</summary>
		IsInterlaced = (TopField | BottomField),
	}

	/// <summary>An enumeration whose values specify the SMPTE time state.</summary>
	[Flags]
	[MacCatalyst (13, 1)]
	public enum CVSMPTETimeFlags : uint {
		/// <summary>The full time is valid.</summary>
		Valid = (1 << 0),
		/// <summary>Time is running.</summary>
		Running = (1 << 1),
	}

	/// <summary>An enumeration whose values specify SMPTE timecode types.</summary>
	[MacCatalyst (13, 1)]
	public enum CVSMPTETimeType : uint {
		/// <summary>24 frames per second.</summary>
		Type24 = 0,
		/// <summary>25 frames per second.</summary>
		Type25 = 1,
		/// <summary>30 frames per second, drop frame.</summary>
		Type30Drop = 2,
		/// <summary>30 frames per second.</summary>
		Type30 = 3,
		/// <summary>29.97 frames per second.</summary>
		Type2997 = 4,
		/// <summary>29.97 frames per second, drop frame.</summary>
		Type2997Drop = 5,
		/// <summary>60 frames per second.</summary>
		Type60 = 6,
		/// <summary>59.94 frames per second.</summary>
		Type5994 = 7,
	}

	// CVOptionFlags (uint64_t) -> CVPixelBufferPool.h
	/// <summary>Defines an option for <see cref="CoreVideo.CVPixelBufferPool.Flush(CoreVideo.CVPixelBufferPoolFlushFlags)" />.</summary>
	[MacCatalyst (13, 1)]
	public enum CVPixelBufferPoolFlushFlags : ulong {
		/// <summary>Releases all unused buffers from the pool.</summary>
		FlushExcessBuffers = 1,
	}

	/// <summary>Enumerates how the alpha channel of an image buffer relates to its color channels.</summary>
	[MacCatalyst (13, 1)]
	public enum CVImageBufferAlphaChannelMode {
		/// <summary>The color channels are not multiplied by the alpha channel.</summary>
		[Field ("kCVImageBufferAlphaChannelMode_StraightAlpha")]
		Straight,
		/// <summary>The color channels are already multiplied by the alpha channel.</summary>
		[Field ("kCVImageBufferAlphaChannelMode_PremultipliedAlpha")]
		Premultiplied,
	}
}
