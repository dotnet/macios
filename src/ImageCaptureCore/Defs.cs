//
// Copyright 2018 Microsoft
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

//
// Defs.cs: Enumerations and definitions for ImageCaptureCore
//

namespace ImageCaptureCore {

	/// <summary>Enumerates the EXIF orientation values of an image.</summary>
	[Native]
	public enum ICExifOrientationType : ulong {
		/// <summary>The image is upright, with its 0th row at the top and its 0th column on the left.</summary>
		Orientation1 = 1,
		/// <summary>The image is mirrored horizontally.</summary>
		Orientation2 = 2,
		/// <summary>The image is rotated by 180 degrees.</summary>
		Orientation3 = 3,
		/// <summary>The image is mirrored vertically.</summary>
		Orientation4 = 4,
		/// <summary>The image is mirrored horizontally and rotated by 270 degrees clockwise.</summary>
		Orientation5 = 5,
		/// <summary>The image is rotated by 90 degrees clockwise.</summary>
		Orientation6 = 6,
		/// <summary>The image is mirrored horizontally and rotated by 90 degrees clockwise.</summary>
		Orientation7 = 7,
		/// <summary>The image is rotated by 270 degrees clockwise.</summary>
		Orientation8 = 8,
	}

#if XAMCORE_5_0
	[Native]
	public enum ICReturnCodeOffset : long {
#else
	public enum ICReturnCodeOffset {
#endif
		Thumbnail = -21000,
		Metadata = -21050,
		Download = -21100,
		Delete = -21150,
		ExFat = -21200,
		Ptp = -21250,
		System = -21300,
		/// <summary>The device error code offset.</summary>
		Device = -21350,
		/// <summary>The device connection error code offset.</summary>
		DeviceConnection = -21400,
		/// <summary>The object error code offset.</summary>
		Object = -21450,
	}

	[Native]
	public enum ICReturnCode : long {
		Success = 0,
		InvalidParam = -9922,
		CommunicationTimedOut = -9923,
		ScanOperationCanceled = -9924,
		ScannerInUseByLocalUser = -9925,
		ScannerInUseByRemoteUser = -9926,
		DeviceFailedToOpenSession = -9927,
		DeviceFailedToCloseSession = -9928,
		ScannerFailedToSelectFunctionalUnit = -9929,
		ScannerFailedToCompleteOverviewScan = -9930,
		ScannerFailedToCompleteScan = -9931,
		ReceivedUnsolicitedScannerStatusInfo = -9932,
		ReceivedUnsolicitedScannerErrorInfo = -9933,
		DownloadFailed = -9934,
		UploadFailed = -9935,
		FailedToCompletePassThroughCommand = -9936,
		DownloadCanceled = -9937,
		FailedToEnableTethering = -9938,
		FailedToDisableTethering = -9939,
		FailedToCompleteSendMessageRequest = -9940,
		DeleteFilesFailed = -9941,
		DeleteFilesCanceled = -9942,
		DeviceIsPasscodeLocked = -9943,
		DeviceFailedToTakePicture = -9944,
		DeviceSoftwareNotInstalled = -9945,
		DeviceSoftwareIsBeingInstalled = -9946,
		DeviceSoftwareInstallationCompleted = -9947,
		DeviceSoftwareInstallationCanceled = -9948,
		DeviceSoftwareInstallationFailed = -9949,
		DeviceSoftwareNotAvailable = -9950,
		DeviceCouldNotPair = -9951,
		DeviceCouldNotUnpair = -9952,
		DeviceNeedsCredentials = -9953,
		DeviceIsBusyEnumerating = -9954,
		DeviceCommandGeneralFailure = -9955,
		DeviceFailedToCompleteTransfer = -9956,
		DeviceFailedToSendData = -9957,
		SessionNotOpened = -9958,
		ThumbnailNotAvailable = ICReturnCodeOffset.Thumbnail,
		ThumbnailAlreadyFetching = ICReturnCodeOffset.Thumbnail - 1,
		ThumbnailCanceled = ICReturnCodeOffset.Thumbnail - 2,
		ThumbnailInvalid = ICReturnCodeOffset.Thumbnail - 3,
		ErrorDeviceEjected = ICReturnCodeOffset.System,
		MetadataNotAvailable = ICReturnCodeOffset.Metadata,
		MetadataAlreadyFetching = ICReturnCodeOffset.Metadata - 1,
		MetadataCanceled = ICReturnCodeOffset.Metadata - 2,
		MetadataInvalid = ICReturnCodeOffset.Metadata - 3,
		MultiErrorDictionary = -30000,
	}

	/// <summary>Enumerates the types of devices.</summary>
	[Native]
	public enum ICDeviceType : ulong {
		/// <summary>A camera.</summary>
		Camera = 1,
		/// <summary>A scanner.</summary>
		Scanner = 2,
	}

	/// <summary>Enumerates where a device is located relative to this computer.</summary>
	[Native]
	public enum ICDeviceLocationType : ulong {
		/// <summary>The device is directly connected to this computer.</summary>
		Local = 256,
		/// <summary>The device is shared by another computer.</summary>
		Shared = 512,
		/// <summary>The device was found over Bonjour.</summary>
		Bonjour = 1024,
		/// <summary>The device is connected over Bluetooth.</summary>
		Bluetooth = 2048,
	}

	// Combination of ICDeviceTypeMask and ICDeviceLocationTypeMask
	/// <summary>Enumerates the kinds of devices a device browser looks for.</summary>
	[Native]
	[Flags]
	public enum ICBrowsedDeviceType : ulong {
		/// <summary>No devices.</summary>
		None = 0,
		/// <summary>Cameras.</summary>
		Camera = 1,
		/// <summary>Scanners.</summary>
		Scanner = 2,
		/// <summary>Devices that are directly connected to this computer.</summary>
		Local = 256,
		/// <summary>Devices that are shared by another computer.</summary>
		Shared = 512,
		/// <summary>Devices found over Bonjour.</summary>
		Bonjour = 1024,
		/// <summary>Devices connected over Bluetooth.</summary>
		Bluetooth = 2048,
		/// <summary>Devices that aren't directly connected to this computer (shared, Bonjour and Bluetooth devices).</summary>
		Remote = 65024,
	}

	[Native]
	public enum ICScannerFunctionalUnitType : ulong {
		Flatbed = 0,
		PositiveTransparency = 1,
		NegativeTransparency = 2,
		DocumentFeeder = 3,
	}

	[Native]
	public enum ICScannerMeasurementUnit : ulong {
		Inches = 0,
		Centimeters = 1,
		Picas = 2,
		Points = 3,
		Twips = 4,
		Pixels = 5,
	}

	[Native]
	public enum ICScannerBitDepth : ulong {
		Bits1 = 1,
		Bits8 = 8,
		Bits16 = 16,
	}

	[Native]
	public enum ICScannerColorDataFormatType : ulong {
		Chunky = 0,
		Planar = 1,
	}

	[Native]
	public enum ICScannerPixelDataType : ulong {
		BW = 0,
		Gray = 1,
		Rgb = 2,
		Palette = 3,
		Cmy = 4,
		Cmyk = 5,
		Yuv = 6,
		Yuvk = 7,
		Ciexyz = 8,
	}

	/// <summary>Enumerates the document sizes a scanner can scan.</summary>
	[Native]
	public enum ICScannerDocumentType : ulong {
		/// <summary>The size of the scanner's platen. Not valid for scanners without a platen.</summary>
		Default = 0,
		/// <summary>A4, 210 mm x 297 mm.</summary>
		A4 = 1,
		/// <summary>B5 (JIS B5), 182 mm x 257 mm.</summary>
		B5 = 2,
		/// <summary>US Letter, 215.9 mm x 279.4 mm.</summary>
		USLetter = 3,
		/// <summary>US Legal, 215.9 mm x 355.6 mm.</summary>
		USLegal = 4,
		/// <summary>A5, 148 mm x 210 mm.</summary>
		A5 = 5,
		/// <summary>B4 (ISO B4), 250 mm x 353 mm.</summary>
		IsoB4 = 6,
		/// <summary>B6 (ISO B6), 125 mm x 176 mm.</summary>
		IsoB6 = 7,
		/// <summary>US Ledger, 279.4 mm x 431.8 mm.</summary>
		USLedger = 9,
		/// <summary>US Executive, 184.15 mm x 266.7 mm.</summary>
		USExecutive = 10,
		/// <summary>A3, 297 mm x 420 mm.</summary>
		A3 = 11,
		/// <summary>B3/ISO B3, 353 mm x 500 mm.</summary>
		IsoB3 = 12,
		/// <summary>A6, 105 mm x 148 mm.</summary>
		A6 = 13,
		/// <summary>C4, 229 mm x 324 mm.</summary>
		C4 = 14,
		/// <summary>C5, 162 mm x 229 mm.</summary>
		C5 = 15,
		/// <summary>C6, 114 mm x 162 mm.</summary>
		C6 = 16,
		/// <summary>4A0, 1682 mm x 2378 mm.</summary>
		Type4A0 = 17,
		/// <summary>2A0, 1189 mm x 1682 mm.</summary>
		Type2A0 = 18,
		/// <summary>A0, 841 mm x 1189 mm.</summary>
		A0 = 19,
		/// <summary>A1, 594 mm x 841 mm.</summary>
		A1 = 20,
		/// <summary>A2, 420 mm x 594 mm.</summary>
		A2 = 21,
		/// <summary>A7, 74 mm x 105 mm.</summary>
		A7 = 22,
		/// <summary>A8, 52 mm x 74 mm.</summary>
		A8 = 23,
		/// <summary>A9, 37 mm x 52 mm.</summary>
		A9 = 24,
		/// <summary>A10, 26 mm x 37 mm.</summary>
		A10 = 25,
		/// <summary>ISO B0, 1000 mm x 1414 mm.</summary>
		IsoB0 = 26,
		/// <summary>ISO B1, 707 mm x 1000 mm.</summary>
		IsoB1 = 27,
		/// <summary>ISO B2, 500 mm x 707 mm.</summary>
		IsoB2 = 28,
		/// <summary>ISO B5, 176 mm x 250 mm.</summary>
		IsoB5 = 29,
		/// <summary>ISO B7, 88 mm x 125 mm.</summary>
		IsoB7 = 30,
		/// <summary>ISO B8, 62 mm x 88 mm.</summary>
		IsoB8 = 31,
		/// <summary>ISO B9, 44 mm x 62 mm.</summary>
		IsoB9 = 32,
		/// <summary>ISO B10, 31 mm x 44 mm.</summary>
		IsoB10 = 33,
		/// <summary>JIS B0, 1030 mm x 1456 mm.</summary>
		JisB0 = 34,
		/// <summary>JIS B1, 728 mm x 1030 mm.</summary>
		JisB1 = 35,
		/// <summary>JIS B2, 515 mm x 728 mm.</summary>
		JisB2 = 36,
		/// <summary>JIS B3, 364 mm x 515 mm.</summary>
		JisB3 = 37,
		/// <summary>JIS B4, 257 mm x 364 mm.</summary>
		JisB4 = 38,
		/// <summary>JIS B6, 128 mm x 182 mm.</summary>
		JisB6 = 39,
		/// <summary>JIS B7, 91 mm x 128 mm.</summary>
		JisB7 = 40,
		/// <summary>JIS B8, 64 mm x 91 mm.</summary>
		JisB8 = 41,
		/// <summary>JIS B9, 45 mm x 64 mm.</summary>
		JisB9 = 42,
		/// <summary>JIS B10, 32 mm x 45 mm.</summary>
		JisB10 = 43,
		/// <summary>C0, 917 mm x 1297 mm.</summary>
		C0 = 44,
		/// <summary>C1, 648 mm x 917 mm.</summary>
		C1 = 45,
		/// <summary>C2, 458 mm x 648 mm.</summary>
		C2 = 46,
		/// <summary>C3, 324 mm x 458 mm.</summary>
		C3 = 47,
		/// <summary>C7, 81 mm x 114 mm.</summary>
		C7 = 48,
		/// <summary>C8, 57 mm x 81 mm.</summary>
		C8 = 49,
		/// <summary>C9, 40 mm x 57 mm.</summary>
		C9 = 50,
		/// <summary>C10, 28 mm x 40 mm.</summary>
		C10 = 51,
		/// <summary>US Statement, 139.7 mm x 215.9 mm.</summary>
		USStatement = 52,
		/// <summary>Business Card, 90 mm x 55 mm.</summary>
		BusinessCard = 53,
		/// <summary>Japanese E, 82.55 mm x 120.65 mm.</summary>
		E = 60,
		/// <summary>3R, 88.9 mm x 127 mm.</summary>
		Type3R = 61,
		/// <summary>4R, 101.6 mm x 152.4 mm.</summary>
		Type4R = 62,
		/// <summary>5R, 127 mm x 177.8 mm.</summary>
		Type5R = 63,
		/// <summary>6R, 152.4 mm x 203.2 mm.</summary>
		Type6R = 64,
		/// <summary>8R, 203.2 mm x 254 mm.</summary>
		Type8R = 65,
		/// <summary>S8R, 203.2 mm x 304.8 mm.</summary>
		S8R = 66,
		/// <summary>10R, 254 mm x 304.8 mm.</summary>
		Type10R = 67,
		/// <summary>S10R, 254 mm x 381 mm.</summary>
		S10R = 68,
		/// <summary>11R, 279.4 mm x 355.6 mm.</summary>
		Type11R = 69,
		/// <summary>12R, 304.8 mm x 381 mm.</summary>
		Type12R = 70,
		/// <summary>S12R, 304.8 mm x 457.2 mm.</summary>
		S12R = 71,
		/// <summary>Instamatic 110, 13 mm x 17 mm.</summary>
		Instamatic110 = 72,
		/// <summary>APS High Definition, 30.2 mm x 16.7 mm.</summary>
		ApsH = 73,
		/// <summary>APS Classic, 25.1 mm x 16.7 mm.</summary>
		ApsC = 74,
		/// <summary>APS Panoramic, 30.2 mm x 9.5 mm.</summary>
		ApsP = 75,
		/// <summary>Standard 35 mm, 36 mm x 24 mm.</summary>
		Standard35 = 76,
		/// <summary>Medium Format, 60 mm x 60 mm.</summary>
		Mf = 77,
		/// <summary>Large Format, 100 mm x 120 mm.</summary>
		Lf = 78,
	}

	[Flags]
	public enum ICScannerFunctionalUnitState : uint {
		Ready = (1u << 0),
		ScanInProgress = (1u << 1),
		OverviewScanInProgress = (1u << 2),
	}

	[Native]
	public enum ICScannerFeatureType : ulong {
		Enumeration = 0,
		Range = 1,
		Boolean = 2,
		Template = 3,
	}

	[Native]
	public enum ICScannerTransferMode : ulong {
		FileBased = 0,
		MemoryBased = 1,
	}

	enum ICTransportType {
		[Field ("ICTransportTypeUSB")]
		Usb,
		[Field ("ICTransportTypeFireWire")]
		FireWire,
		[Field ("ICTransportTypeBluetooth")]
		Bluetooth,
		[Field ("ICTransportTypeTCPIP")]
		TcpIp,
		[Field ("ICTransportTypeMassStorage")]
		MassStorage,
		/// <summary>Represents a proximity transport type for devices.</summary>
		[Mac (14, 0)]
		[Field ("ICTransportTypeProximity")]
		Proximity,
	}
}
