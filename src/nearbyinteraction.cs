//
// NearbyInteraction bindings
//
// Authors:
//	Whitney Schmidt  <whschm@microsoft.com>
//
// Copyright 2020 Microsoft Inc.
//

using System.Numerics;

using CoreFoundation;
using CoreGraphics;

#if __MACCATALYST__ || !IOS
using ARSession = Foundation.NSObject;
#else
using ARKit;
#endif

using MatrixFloat4x4 = global::CoreGraphics.NMatrix4;

namespace NearbyInteraction {

	[NoTV, NoMac, iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface NIConfiguration : NSCopying, NSSecureCoding { }

	[NoTV, NoMac, iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface NIDiscoveryToken : NSCopying, NSSecureCoding {
		[NoTV, NoMac, iOS (17, 0), MacCatalyst (17, 0)]
		[Export ("deviceCapabilities", ArgumentSemantic.Copy)]
		INIDeviceCapability DeviceCapabilities { get; }
	}

	[NoTV, NoMac, iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NIConfiguration))]
	[DisableDefaultCtor]
	interface NINearbyPeerConfiguration {
		[Export ("peerDiscoveryToken", ArgumentSemantic.Copy)]
		NIDiscoveryToken PeerDiscoveryToken { get; }

		[Export ("initWithPeerToken:")]
		NativeHandle Constructor (NIDiscoveryToken peerToken);

		[iOS (16, 0), MacCatalyst (16, 0), NoTV, NoMac]
		[Export ("cameraAssistanceEnabled")]
		bool CameraAssistanceEnabled { [Bind ("isCameraAssistanceEnabled")] get; set; }

		[NoTV, NoMac, iOS (17, 0), MacCatalyst (17, 0)]
		[Export ("extendedDistanceMeasurementEnabled")]
		bool ExtendedDistanceMeasurementEnabled { [Bind ("isExtendedDistanceMeasurementEnabled")] get; set; }
	}

	[NoTV, NoMac, iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	partial interface NINearbyObject : NSCopying, NSSecureCoding {
		[Export ("discoveryToken", ArgumentSemantic.Copy)]
		NIDiscoveryToken DiscoveryToken { get; }

		[Export ("distance")]
		float Distance { get; }

		[Export ("direction")]
		Vector3 Direction {
			[MarshalDirective (NativePrefix = "xamarin_simd__", Library = "__Internal")]
			get;
		}

		[Field ("NINearbyObjectDistanceNotAvailable")]
		float DistanceNotAvailable { get; }

		[NoTV, NoMac, iOS (16, 0), MacCatalyst (16, 0)]
		[Field ("NINearbyObjectAngleNotAvailable")]
		float AngleNotAvailable { get; }

		[NoTV, NoMac, iOS (16, 0), MacCatalyst (16, 0)]
		[Export ("verticalDirectionEstimate")]
		NINearbyObjectVerticalDirectionEstimate VerticalDirectionEstimate { get; }

		[NoTV, NoMac, iOS (16, 0), MacCatalyst (16, 0)]
		[Export ("horizontalAngle")]
		float HorizontalAngle { get; }
	}

	[NoTV, NoMac, iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[BaseType (typeof (NSObject))]
	interface NISession {
		[Static]
		[Export ("supported")]
		bool IsSupported { [Bind ("isSupported")] get; }

		[Wrap ("WeakDelegate")]
		[NullAllowed]
		INISessionDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		[NullAllowed, Export ("delegateQueue", ArgumentSemantic.Strong)]
		DispatchQueue DelegateQueue { get; set; }

		[NullAllowed, Export ("discoveryToken", ArgumentSemantic.Copy)]
		NIDiscoveryToken DiscoveryToken { get; }

		[NullAllowed, Export ("configuration", ArgumentSemantic.Copy)]
		NIConfiguration Configuration { get; }

		[Export ("runWithConfiguration:")]
		void Run (NIConfiguration configuration);

		[Export ("pause")]
		void Pause ();

		[Export ("invalidate")]
		void Invalidate ();

		[NoMacCatalyst] // We don't have ARKit bindings for Mac Catalyst (because ARKit doesn't work on Mac Catalyst), so we can't bind this method.
		[NoTV, NoMac, iOS (16, 0)]
		[Export ("setARSession:")]
		void SetARSession (ARSession session);

		[NoTV, NoMac, iOS (27, 0), MacCatalyst (27, 0)]
		[Export ("updateMotionState:forObjectWithToken:")]
		void UpdateMotionState (NIMotionActivityState motionState, NIDiscoveryToken token);

		[NoTV, NoMac, iOS (16, 0), MacCatalyst (16, 0)]
		[Export ("worldTransformForObject:")]
		[MarshalDirective (NativePrefix = "xamarin_simd__", Library = "__Internal")]
		MatrixFloat4x4 GetWorldTransform (NINearbyObject @object);

		[NoTV, NoMac, iOS (16, 0), MacCatalyst (16, 0)]
		[Static]
		[Export ("deviceCapabilities")]
		INIDeviceCapability DeviceCapabilities { get; }
	}

	interface INISessionDelegate { }

	[NoTV, NoMac, iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Protocol, Model]
	[BaseType (typeof (NSObject))]
	interface NISessionDelegate {
		[Export ("session:didUpdateNearbyObjects:")]
		void DidSessionUpdateNearbyObjects (NISession session, NINearbyObject [] nearbyObjects);

		[Export ("session:didRemoveNearbyObjects:withReason:")]
		void DidSessionRemoveNearbyObjects (NISession session, NINearbyObject [] nearbyObjects, NINearbyObjectRemovalReason reason);

		[Export ("sessionWasSuspended:")]
		void SessionWasSuspended (NISession session);

		[Export ("sessionSuspensionEnded:")]
		void SessionSuspensionEnded (NISession session);

		[Export ("session:didInvalidateWithError:")]
		void DidSessionInvalidate (NISession session, NSError error);

		[NoTV, NoMac, iOS (15, 0), MacCatalyst (15, 0)]
		[Export ("session:didGenerateShareableConfigurationData:forObject:")]
		void DidGenerateShareableConfigurationData (NISession session, NSData shareableConfigurationData, NINearbyObject @object);

		[NoTV, NoMac, iOS (16, 0), MacCatalyst (16, 0)]
		[Export ("session:didUpdateAlgorithmConvergence:forObject:")]
		void DidUpdateAlgorithmConvergence (NISession session, NIAlgorithmConvergence convergence, [NullAllowed] NINearbyObject @object);

		[NoTV, NoMac, iOS (16, 0), MacCatalyst (16, 0)]
		[Export ("sessionDidStartRunning:")]
		void DidSessionStartRunning (NISession session);

		[NoTV, NoMacCatalyst, NoMac, iOS (26, 0)]
		[Export ("session:didUpdateDLTDOAMeasurements:")]
		void DidUpdateDlTdoaMeasurements (NISession session, NIDlTdoaMeasurement [] measurements);
	}

	[NoTV, NoMac, iOS (15, 0), MacCatalyst (15, 0)]
	[BaseType (typeof (NIConfiguration))]
	[DisableDefaultCtor]
	interface NINearbyAccessoryConfiguration {
		[Export ("accessoryDiscoveryToken", ArgumentSemantic.Copy)]
		NIDiscoveryToken AccessoryDiscoveryToken { get; }

		[Export ("initWithData:error:")]
		NativeHandle Constructor (NSData data, [NullAllowed] out NSError error);

		[iOS (16, 0), NoMac, NoTV, MacCatalyst (16, 0)]
		[Export ("initWithAccessoryData:bluetoothPeerIdentifier:error:")]
		NativeHandle Constructor (NSData accessoryData, NSUuid identifier, [NullAllowed] out NSError error);

		[iOS (16, 0), NoMac, NoTV, MacCatalyst (16, 0)]
		[Export ("cameraAssistanceEnabled")]
		bool CameraAssistanceEnabled { [Bind ("isCameraAssistanceEnabled")] get; set; }

		[NoTV, NoMac, iOS (27, 0), MacCatalyst (27, 0)]
		[Export ("initWithBluetoothChannelSoundingIdentifier:previousBluetoothIdentifier:")]
		NativeHandle Constructor (NSUuid bluetoothIdentifier, [NullAllowed] NSUuid previousBluetoothIdentifier);
	}

	/// <summary>Enumerates the reasons why the algorithm hasn't converged.</summary>
	[iOS (16, 0), NoMac, NoTV, MacCatalyst (16, 0)]
	public enum NIAlgorithmConvergenceStatusReason {
		/// <summary>The device needs to be moved more horizontally.</summary>
		[Field ("NIAlgorithmConvergenceStatusReasonInsufficientHorizontalSweep")]
		InsufficientHorizontalSweep,

		/// <summary>The device needs to be moved more vertically.</summary>
		[Field ("NIAlgorithmConvergenceStatusReasonInsufficientVerticalSweep")]
		InsufficientVerticalSweep,

		/// <summary>The device needs to be moved more.</summary>
		[Field ("NIAlgorithmConvergenceStatusReasonInsufficientMovement")]
		InsufficientMovement,

		/// <summary>There isn't enough light.</summary>
		[Field ("NIAlgorithmConvergenceStatusReasonInsufficientLighting")]
		InsufficientLighting,
	}

	interface INIDeviceCapability { }

	[NoTV, NoMac, iOS (16, 0), MacCatalyst (16, 0)]
	[Protocol]
	interface NIDeviceCapability {
		[Abstract]
		[Export ("supportsPreciseDistanceMeasurement")]
		bool SupportsPreciseDistanceMeasurement { get; }

		[Abstract]
		[Export ("supportsDirectionMeasurement")]
		bool SupportsDirectionMeasurement { get; }

		[Abstract]
		[Export ("supportsCameraAssistance")]
		bool SupportsCameraAssistance { get; }

		[NoTV, NoMac, iOS (17, 0), MacCatalyst (17, 0)]
		[Abstract (GenerateExtensionMethod = true)]
		[Export ("supportsExtendedDistanceMeasurement")]
		bool SupportsExtendedDistanceMeasurement { get; }

		[NoTV, NoMacCatalyst, NoMac, iOS (26, 0)]
		[Abstract]
		[Export ("supportsDLTDOAMeasurement")]
		bool SupportsDlTdoaMeasurement { get; }

		[NoTV, NoMac, iOS (27, 0), MacCatalyst (27, 0)]
		[Abstract (GenerateExtensionMethod = true)]
		[Export ("supportsBluetoothChannelSounding")]
		bool SupportsBluetoothChannelSounding { get; }
	}

	[NoTV, NoMac, iOS (16, 0), MacCatalyst (16, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface NIAlgorithmConvergence : NSCopying, NSSecureCoding {
		[Export ("status")]
		NIAlgorithmConvergenceStatus Status { get; }

		[Export ("reasons")]
		string [] Reasons { get; }
	}

	[NoTV, NoMacCatalyst, NoMac, iOS (26, 0)]
	[BaseType (typeof (NIConfiguration), Name = "NIDLTDOAConfiguration")]
	[DisableDefaultCtor]
	// DLTDOA = Down Link Time Difference of Arrival(DL-TDoA)
	interface NIDlTdoaConfiguration {
		[Export ("networkIdentifier")]
		nint NetworkIdentifier { get; set; }

		[NoTV, NoMacCatalyst, NoMac, iOS (27, 0)]
		[Export ("discoveryMethod", ArgumentSemantic.Assign)]
		NIDlTdoaDiscoveryMethod DiscoveryMethod { get; set; }

		[Export ("initWithNetworkIdentifier:")]
		NativeHandle Constructor (nint networkIdentifier);

		[NoTV, NoMacCatalyst, NoMac, iOS (27, 0)]
		[Export ("initWithNetworkIdentifier:discoveryMethod:")]
		NativeHandle Constructor (nint networkIdentifier, NIDlTdoaDiscoveryMethod discoveryMethod);
	}

	/// <summary>Enumerates how DL-TDOA (downlink time difference of arrival) anchors are discovered.</summary>
	[NoTV, NoMacCatalyst, NoMac, iOS (27, 0)]
	[Native]
	[NativeName ("NIDLTDOADiscoveryMethod")]
	// DLTDOA = Down Link Time Difference of Arrival(DL-TDoA)
	public enum NIDlTdoaDiscoveryMethod : long {
		/// <summary>Discovery over Wi-Fi.</summary>
		WiFi = 0,
		/// <summary>Discovery over Bluetooth Low Energy.</summary>
		BluetoothLowEnergy = 1,
	}

	/// <summary>Enumerates the coordinate systems of a DL-TDOA (downlink time difference of arrival) anchor.</summary>
	[NoTV, NoMacCatalyst, NoMac, iOS (26, 0)]
	[Native]
	[NativeName ("NIDLTDOACoordinatesType")]
	// DLTDOA = Down Link Time Difference of Arrival(DL-TDoA)
	public enum NIDlTdoaCoordinatesType : long {
		/// <summary>Geodetic coordinates (latitude, longitude and altitude).</summary>
		Geodetic = 0,
		/// <summary>Coordinates relative to a reference point.</summary>
		Relative = 1,
	}

	/// <summary>Enumerates the types of DL-TDOA (downlink time difference of arrival) measurements.</summary>
	[NoTV, NoMacCatalyst, NoMac, iOS (26, 0)]
	[Native]
	[NativeName ("NIDLTDOAMeasurementType")]
	// DLTDOA = Down Link Time Difference of Arrival(DL-TDoA)
	public enum NIDlTdoaMeasurementType : long {
		/// <summary>A poll measurement.</summary>
		Poll = 0,
		/// <summary>A response measurement.</summary>
		Response = 1,
		/// <summary>A final measurement.</summary>
		Final = 2,
	}

	[NoTV, NoMacCatalyst, NoMac, iOS (27, 0)]
	[BaseType (typeof (NSObject), Name = "NIDLTDOAMeasurementFloorElevation")]
	[DisableDefaultCtor]
	// DLTDOA = Down Link Time Difference of Arrival(DL-TDoA)
	interface NIDlTdoaMeasurementFloorElevation : NSCopying {
		[Export ("floorNumber")]
		nint FloorNumber { get; }

		[Export ("height")]
		double Height { get; }
	}

	[NoTV, NoMacCatalyst, NoMac, iOS (26, 0)]
	[BaseType (typeof (NSObject), Name = "NIDLTDOAMeasurement")]
	[DisableDefaultCtor]
	// DLTDOA = Down Link Time Difference of Arrival(DL-TDoA)
	interface NIDlTdoaMeasurement : NSCopying, NSSecureCoding {
		[Export ("address")]
		nuint Address { get; }

		[NoTV, NoMacCatalyst, NoMac, iOS (27, 0)]
		[Export ("clusterInitiatorAddress")]
		nuint ClusterInitiatorAddress { get; }

		[Export ("measurementType", ArgumentSemantic.Assign)]
		NIDlTdoaMeasurementType MeasurementType { get; }

		[Export ("transmitTime")]
		double TransmitTime { get; }

		[NoTV, NoMacCatalyst, NoMac, iOS (27, 0)]
		[Export ("rawTransmitTime")]
		ulong RawTransmitTime { get; }

		[Export ("receiveTime")]
		double ReceiveTime { get; }

		[NoTV, NoMacCatalyst, NoMac, iOS (27, 0)]
		[Export ("rawReceiveTime")]
		ulong RawReceiveTime { get; }

		[Export ("signalStrength")]
		double SignalStrength { get; }

		[Export ("carrierFrequencyOffset")]
		double CarrierFrequencyOffset { get; }

		[NoTV, NoMacCatalyst, NoMac, iOS (27, 0)]
		[NullAllowed]
		[BindAs (typeof (double?))]
		[Export ("responderClockFrequencyOffset", ArgumentSemantic.Strong)]
		NSNumber ResponderClockFrequencyOffset { get; }

		[Export ("coordinatesType", ArgumentSemantic.Assign)]
		NIDlTdoaCoordinatesType CoordinatesType { get; }

		[Export ("coordinates", ArgumentSemantic.Assign)]
		NVector3d Coordinates {
			[MarshalDirective (NativePrefix = "xamarin_simd__", Library = "__Internal")]
			get;
		}

		[NoTV, NoMacCatalyst, NoMac, iOS (27, 0)]
		[NullAllowed]
		[Export ("floorElevation", ArgumentSemantic.Copy)]
		NIDlTdoaMeasurementFloorElevation FloorElevation { get; }
	}

}
