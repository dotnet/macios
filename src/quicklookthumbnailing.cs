// Copyright 2019 Microsoft Corporation

using CoreGraphics;
using UniformTypeIdentifiers;

#if MONOMAC
using AppKit;
using UIImage = Foundation.NSObject;
#else
using UIKit;
using NSImage = Foundation.NSObject;
#endif

namespace QuickLookThumbnailing {

	/// <summary>Enumerates the errors that can occur when generating thumbnails.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	[ErrorDomain ("QLThumbnailErrorDomain")]
	enum QLThumbnailError : long {
		/// <summary>The thumbnail could not be generated.</summary>
		GenerationFailed,
		/// <summary>The thumbnail could not be saved to the requested URL.</summary>
		SavingToUrlFailed,
		/// <summary>No cached thumbnail is available.</summary>
		NoCachedThumbnail,
		/// <summary>No thumbnail is available in the cloud.</summary>
		NoCloudThumbnail,
		/// <summary>The thumbnail request is invalid.</summary>
		RequestInvalid,
		/// <summary>The thumbnail request was cancelled.</summary>
		RequestCancelled,
	}

	/// <summary>Enumerates the kinds of thumbnail representation that a request can ask for.</summary>
	[MacCatalyst (13, 1)]
	[Flags]
	[Native]
	enum QLThumbnailGenerationRequestRepresentationTypes : ulong {
		/// <summary>No representation is requested.</summary>
		None = 0,
		/// <summary>Request an icon that represents the file type. Its size may not match the requested size.</summary>
		Icon = 1,
		/// <summary>Request a thumbnail that may come from a cache or from a quick, low quality generation. Its size may not match the requested size.</summary>
		LowQualityThumbnail = 1 << 1,
		/// <summary>Request a thumbnail that satisfies the parameters of the request.</summary>
		Thumbnail = 1 << 2,
		/// <summary>Request all representation types.</summary>
		All = UInt64.MaxValue,
	}

	/// <summary>Enumerates the kinds of thumbnail representation.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum QLThumbnailRepresentationType : long {
		/// <summary>An icon for the file type, provided by the system. It may not satisfy the parameters of the request.</summary>
		Icon = 0,
		/// <summary>A thumbnail from a cache or from a low quality generation. It may not satisfy the parameters of the request.</summary>
		LowQualityThumbnail = 1,
		/// <summary>The final thumbnail, which satisfies the parameters of the request.</summary>
		Thumbnail = 2,
	}

	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface QLThumbnailGenerator {

		[Static]
		[Export ("sharedGenerator")]
		QLThumbnailGenerator SharedGenerator { get; }

		[Async]
		[Export ("generateBestRepresentationForRequest:completionHandler:")]
		void GenerateBestRepresentation (QLThumbnailGenerationRequest request, Action<QLThumbnailRepresentation, NSError> completionHandler);

		[Async (ResultTypeName = "QLThumbnailGeneratorResult")]
		[Export ("generateRepresentationsForRequest:updateHandler:")]
		void GenerateRepresentations (QLThumbnailGenerationRequest request, [NullAllowed] Action<QLThumbnailRepresentation, QLThumbnailRepresentationType, NSError> updateHandler);

		[Export ("cancelRequest:")]
		void CancelRequest (QLThumbnailGenerationRequest request);

		[Deprecated (PlatformName.iOS, 18, 0, message: "Use 'SaveBestRepresentationAsContent' instead.")]
		[Deprecated (PlatformName.MacCatalyst, 18, 0, message: "Use 'SaveBestRepresentationAsContent' instead.")]
		[Deprecated (PlatformName.MacOSX, 15, 0, message: "Use 'SaveBestRepresentationAsContent' instead.")]
		[Async]
		[Export ("saveBestRepresentationForRequest:toFileAtURL:withContentType:completionHandler:")]
		void SaveBestRepresentation (QLThumbnailGenerationRequest request, NSUrl fileUrl, string contentType, Action<NSError> completionHandler);

		[iOS (18, 0), MacCatalyst (18, 0), Mac (15, 0)]
		[Async]
		[Export ("saveBestRepresentationForRequest:toFileAtURL:asContentType:completionHandler:")]
		void SaveBestRepresentationAsContent (QLThumbnailGenerationRequest request, NSUrl fileUrl, string contentType, Action<NSError> completionHandler);
	}

	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface QLThumbnailGenerationRequest : NSCopying, NSSecureCoding {

		[Export ("initWithFileAtURL:size:scale:representationTypes:")]
		NativeHandle Constructor (NSUrl url, CGSize size, nfloat scale, QLThumbnailGenerationRequestRepresentationTypes representationTypes);

		[Export ("minimumDimension")]
		nfloat MinimumDimension { get; set; }

		[Export ("iconMode")]
		bool IconMode { get; set; }

		[Export ("size")]
		CGSize Size { get; }

		[Export ("scale")]
		nfloat Scale { get; }

		[Export ("representationTypes")]
		QLThumbnailGenerationRequestRepresentationTypes RepresentationTypes { get; }

		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		[System.Diagnostics.CodeAnalysis.AllowNull, Export ("contentType", ArgumentSemantic.Copy)]
		UTType ContentType { get; set; }
	}

	[MacCatalyst (13, 0)]
	[BaseType (typeof (NSObject))]
	interface QLThumbnailRepresentation {

		[Export ("type")]
		QLThumbnailRepresentationType Type { get; }

		[Export ("CGImage")]
		CGImage CGImage { get; }

		[NoMac]
		[MacCatalyst (13, 1)]
		[Export ("UIImage", ArgumentSemantic.Strong)]
		UIImage UIImage { get; }

		[NoiOS]
		[NoMacCatalyst]
		[Export ("NSImage", ArgumentSemantic.Strong)]
		NSImage NSImage { get; }

		[iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("contentRect")]
		CGRect ContentRect { get; }
	}
}

namespace QuickLookThumbnailing {
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject))]
	interface QLThumbnailProvider {
		[Export ("provideThumbnailForFileRequest:completionHandler:")]
		void ProvideThumbnail (QLFileThumbnailRequest request, Action<QLThumbnailReply, NSError> handler);
	}

	[ThreadSafe] // Members get called inside 'QLThumbnailProvider.ProvideThumbnail' which runs on a background thread.
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface QLThumbnailReply {

		[iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("extensionBadge")]
		string ExtensionBadge { get; set; }

		[Static]
		[Export ("replyWithContextSize:drawingBlock:")]
		QLThumbnailReply CreateReply (CGSize contextSize, Func<CGContext, bool> drawingBlock);

		[Static]
		[Export ("replyWithContextSize:currentContextDrawingBlock:")]
		QLThumbnailReply CreateReply (CGSize contextSize, Func<bool> drawingBlock);

		[Static]
		[Export ("replyWithImageFileURL:")]
		QLThumbnailReply CreateReply (NSUrl fileUrl);
	}

	[ThreadSafe]
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject))]
	interface QLFileThumbnailRequest {
		[Export ("maximumSize")]
		CGSize MaximumSize { get; }

		[Export ("minimumSize")]
		CGSize MinimumSize { get; }

		[Export ("scale")]
		nfloat Scale { get; }

		[Export ("fileURL", ArgumentSemantic.Copy)]
		NSUrl FileUrl { get; }
	}
}
