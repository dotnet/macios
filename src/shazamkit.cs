using CoreGraphics;
using AVFoundation;

namespace ShazamKit {

	/// <summary>Enumerates the errors reported by ShazamKit.</summary>
	[Native]
	[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
	[ErrorDomain ("SHErrorDomain")]
	public enum SHErrorCode : long {
		/// <summary>The audio format is invalid.</summary>
		InvalidAudioFormat = 100,
		/// <summary>The audio has a discontinuity.</summary>
		AudioDiscontinuity = 101,
		/// <summary>The signature is invalid.</summary>
		SignatureInvalid = 200,
		/// <summary>The duration of the signature is invalid.</summary>
		SignatureDurationInvalid = 201,
		/// <summary>The attempt to find a match failed.</summary>
		MatchAttemptFailed = 202,
		/// <summary>The custom catalog is invalid.</summary>
		CustomCatalogInvalid = 300,
		/// <summary>The URL of the custom catalog is invalid.</summary>
		CustomCatalogInvalidURL = 301,
		/// <summary>Syncing with the media library failed.</summary>
		MediaLibrarySyncFailed = 400,
		/// <summary>An internal error occurred.</summary>
		InternalError = 500,
		/// <summary>Fetching the media item failed.</summary>
		MediaItemFetchFailed = 600,
	}

	/// <summary>Enumerates the properties of a media item.</summary>
	[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
	[Static]
	enum SHMediaItemProperty {
		/// <summary>The Shazam ID.</summary>
		[Field ("SHMediaItemShazamID")]
		ShazamId,
		/// <summary>The title.</summary>
		[Field ("SHMediaItemTitle")]
		Title,
		/// <summary>The subtitle.</summary>
		[Field ("SHMediaItemSubtitle")]
		Subtitle,
		/// <summary>The artist.</summary>
		[Field ("SHMediaItemArtist")]
		Artist,
		/// <summary>The URL of the web page for the item.</summary>
		[Field ("SHMediaItemWebURL")]
		WebUrl,
		/// <summary>The Apple Music ID.</summary>
		[Field ("SHMediaItemAppleMusicID")]
		AppleMusicId,
		/// <summary>The Apple Music URL.</summary>
		[Field ("SHMediaItemAppleMusicURL")]
		AppleMusicUrl,
		/// <summary>The URL of the artwork.</summary>
		[Field ("SHMediaItemArtworkURL")]
		ArtworkUrl,
		/// <summary>The URL of the video.</summary>
		[Field ("SHMediaItemVideoURL")]
		VideoUrl,
		/// <summary>Whether the item has explicit content.</summary>
		[Field ("SHMediaItemExplicitContent")]
		ExplicitContent,
		/// <summary>The genres.</summary>
		[Field ("SHMediaItemGenres")]
		Genres,
		/// <summary>The International Standard Recording Code (ISRC).</summary>
		[Field ("SHMediaItemISRC")]
		Isrc,
		/// <summary>The offset of the match in the reference signature.</summary>
		[Field ("SHMediaItemMatchOffset")]
		MatchOffset,
		/// <summary>The frequency skew of the match.</summary>
		[Field ("SHMediaItemFrequencySkew")]
		FrequencySkew,
		/// <summary>The time ranges of the reference signature that the item's metadata applies to.</summary>
		[TV (16, 0), iOS (16, 0), MacCatalyst (16, 0)]
		[Field ("SHMediaItemTimeRanges")]
		TimeRanges,
		/// <summary>The frequency skew ranges of the reference signature that the item's metadata applies to.</summary>
		[TV (16, 0), iOS (16, 0), MacCatalyst (16, 0)]
		[Field ("SHMediaItemFrequencySkewRanges")]
		FrequencySkewRanges,
		/// <summary>The creation date.</summary>
		[TV (17, 0), iOS (17, 0), MacCatalyst (17, 0)]
		[Field ("SHMediaItemCreationDate")]
		CreationDate,
		/// <summary>The confidence of the match.</summary>
		[TV (18, 4), Mac (15, 4), iOS (18, 4), MacCatalyst (18, 4)]
		[Field ("SHMediaItemConfidence")]
		Confidence,
	}

	[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface SHCatalog {
		/// <summary>Gets the minimum query signature duration.</summary>
		/// <value>The minimum query signature duration, in seconds.</value>
		[Export ("minimumQuerySignatureDuration")]
		double MinimumQuerySignatureDuration { get; }

		/// <summary>Gets the maximum query signature duration.</summary>
		/// <value>The maximum query signature duration, in seconds.</value>
		[Export ("maximumQuerySignatureDuration")]
		double MaximumQuerySignatureDuration { get; }
	}

	[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (SHCatalog))]
	interface SHCustomCatalog {
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Export ("initWithDataRepresentation:error:")]
		NativeHandle Constructor (NSData data, out NSError error);

		[Export ("addReferenceSignature:representingMediaItems:error:")]
		bool Add (SHSignature signature, SHMediaItem [] mediaItems, [NullAllowed] out NSError error);

		[Export ("addCustomCatalogFromURL:error:")]
		bool Add (NSUrl url, [NullAllowed] out NSError error);

		[Deprecated (PlatformName.MacOSX, 14, 0, message: "Use 'DataRepresentation' instead.")]
		[Deprecated (PlatformName.iOS, 17, 0, message: "Use 'DataRepresentation' instead.")]
		[Deprecated (PlatformName.TvOS, 17, 0, message: "Use 'DataRepresentation' instead.")]
		[Deprecated (PlatformName.MacCatalyst, 17, 0, message: "Use 'DataRepresentation' instead.")]
		[Export ("writeToURL:error:")]
		bool Write (NSUrl url, [NullAllowed] out NSError error);

		[Static]
		[Export ("new")]
		[return: Release]
		SHCustomCatalog Create ();

		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Export ("dataRepresentation", ArgumentSemantic.Strong)]
		NSData DataRepresentation { get; }
	}

	[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface SHMatch : NSSecureCoding {
		[Export ("mediaItems", ArgumentSemantic.Strong)]
		SHMatchedMediaItem [] MediaItems { get; }

		[Export ("querySignature", ArgumentSemantic.Strong)]
		SHSignature QuerySignature { get; }
	}

	[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (SHMediaItem))]
	[DisableDefaultCtor]
	interface SHMatchedMediaItem : NSSecureCoding {
		[Export ("frequencySkew")]
		float FrequencySkew { get; }

		/// <summary>Gets the match offset.</summary>
		/// <value>The match offset, in seconds.</value>
		[Export ("matchOffset")]
		double MatchOffset { get; }

		/// <summary>Gets the predicted current match offset.</summary>
		/// <value>The predicted current match offset, in seconds.</value>
		[Export ("predictedCurrentMatchOffset")]
		double PredictedCurrentMatchOffset { get; }

		[TV (18, 4), Mac (15, 4), iOS (18, 4), MacCatalyst (18, 4)]
		[Export ("confidence")]
		float Confidence { get; }
	}

	[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface SHMediaItem : NSSecureCoding, NSCopying {
		[NullAllowed]
		[Export ("shazamID")]
		string ShazamId { get; }

		[NullAllowed]
		[Export ("title")]
		string Title { get; }

		[NullAllowed]
		[Export ("subtitle")]
		string Subtitle { get; }

		[NullAllowed]
		[Export ("artist")]
		string Artist { get; }

		[Export ("genres", ArgumentSemantic.Strong)]
		string [] Genres { get; }

		[NullAllowed]
		[Export ("appleMusicID")]
		string AppleMusicId { get; }

		[NullAllowed]
		[Export ("appleMusicURL", ArgumentSemantic.Strong)]
		NSUrl AppleMusicUrl { get; }

		[NullAllowed]
		[Export ("webURL", ArgumentSemantic.Strong)]
		NSUrl WebUrl { get; }

		[NullAllowed]
		[Export ("artworkURL", ArgumentSemantic.Strong)]
		NSUrl ArtworkUrl { get; }

		[NullAllowed]
		[Export ("videoURL", ArgumentSemantic.Strong)]
		NSUrl VideoUrl { get; }

		[Export ("explicitContent")]
		bool ExplicitContent { get; }

		[NullAllowed]
		[Export ("isrc")]
		string Isrc { get; }

		[Static]
		[Export ("mediaItemWithProperties:")]
		SHMediaItem Create (NSDictionary<NSString, NSObject> properties);

		[Async]
		[Static]
		[Export ("fetchMediaItemWithShazamID:completionHandler:")]
		void FetchMediaItem (string shazamId, Action<SHMediaItem, NSError> completionHandler);

		[Export ("valueForProperty:")]
		NSObject GetValue (string property);

		[Export ("objectForKeyedSubscript:")]
		NSObject GetObject (string key);

		[TV (16, 0), iOS (16, 0), MacCatalyst (16, 0)]
		[Export ("timeRanges", ArgumentSemantic.Strong)]
		SHRange [] TimeRanges { get; }

		[TV (16, 0), iOS (16, 0), MacCatalyst (16, 0)]
		[Export ("frequencySkewRanges", ArgumentSemantic.Strong)]
		SHRange [] FrequencySkewRanges { get; }

		[TV (17, 0), iOS (17, 0), MacCatalyst (17, 0)]
		[NullAllowed, Export ("creationDate", ArgumentSemantic.Strong)]
		NSDate CreationDate { get; }
	}

	[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
	[Deprecated (PlatformName.MacOSX, 14, 0, message: "Use SHLibrary instead.")]
	[Deprecated (PlatformName.iOS, 17, 0, message: "Use SHLibrary instead.")]
	[Deprecated (PlatformName.TvOS, 17, 0, message: "Use SHLibrary instead.")]
	[Deprecated (PlatformName.MacCatalyst, 17, 0, message: "Use SHLibrary instead.")]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface SHMediaLibrary {
		[Static]
		[Export ("defaultLibrary", ArgumentSemantic.Strong)]
		SHMediaLibrary DefaultLibrary { get; }

		[Async]
		[Export ("addMediaItems:completionHandler:")]
		void Add (SHMediaItem [] mediaItems, Action<NSError> completionHandler);
	}

	[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject))]
	interface SHSession {
		[Export ("catalog", ArgumentSemantic.Strong)]
		SHCatalog Catalog { get; }

		[Wrap ("WeakDelegate")]
		[NullAllowed]
		ISHSessionDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		[Export ("initWithCatalog:")]
		NativeHandle Constructor (SHCatalog catalog);

		[Export ("matchStreamingBuffer:atTime:")]
		void Match (AVAudioPcmBuffer buffer, [NullAllowed] AVAudioTime time);

		[Export ("matchSignature:")]
		void Match (SHSignature signature);
	}

	[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface SHSignature : NSSecureCoding, NSCopying {
		[Export ("initWithDataRepresentation:error:")]
		[DesignatedInitializer]
		NativeHandle Constructor (NSData dataRepresentation, [NullAllowed] out NSError error);

		/// <summary>Gets the duration.</summary>
		/// <value>The duration, in seconds.</value>
		[Export ("duration")]
		double Duration { get; }

		[Export ("dataRepresentation", ArgumentSemantic.Strong)]
		NSData DataRepresentation { get; }

		[Static]
		[Export ("signatureWithDataRepresentation:error:")]
		[return: NullAllowed]
		SHSignature GetSignature (NSData dataRepresentation, [NullAllowed] out NSError error);
	}

	[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NSObject))]
	interface SHSignatureGenerator {
		[Export ("appendBuffer:atTime:error:")]
		bool Append (AVAudioPcmBuffer buffer, [NullAllowed] AVAudioTime time, [NullAllowed] out NSError error);

		[Export ("signature")]
		SHSignature Signature { get; }

		[Static, Async]
		[TV (16, 0), iOS (16, 0), MacCatalyst (16, 0)]
		[Export ("generateSignatureFromAsset:completionHandler:")]
		void GenerateSignature (AVAsset asset, Action<SHSignature, NSError> completionHandler);
	}

	interface ISHSessionDelegate { }

	[iOS (15, 0), TV (15, 0), MacCatalyst (15, 0)]
	[Protocol, Model]
	[BaseType (typeof (NSObject))]
	interface SHSessionDelegate {
		[Export ("session:didFindMatch:")]
		void DidFindMatch (SHSession session, SHMatch match);

		[Export ("session:didNotFindMatchForSignature:error:")]
		void DidNotFindMatch (SHSession session, SHSignature signature, [NullAllowed] NSError error);
	}

	[TV (16, 0), iOS (16, 0), MacCatalyst (16, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface SHRange : NSSecureCoding, NSCopying {
		[Export ("initWithLowerBound:upperBound:")]
		[DesignatedInitializer]
		NativeHandle Constructor (double lowerBound, double upperBound);

		[Export ("lowerBound")]
		double LowerBound { get; }

		[Export ("upperBound")]
		double UpperBound { get; }

		[Static]
		[Export ("rangeWithLowerBound:upperBound:")]
		SHRange CreateRange (double lowerBound, double upperBound);
	}
}
