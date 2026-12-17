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
		/// <summary>The image is flipped horizontally.</summary>
		Orientation2 = 2,
		/// <summary>The image is rotated by 180 degrees.</summary>
		Orientation3 = 3,
		/// <summary>The image is flipped vertically.</summary>
		Orientation4 = 4,
		/// <summary>The image is rotated by 90 degrees counterclockwise and flipped vertically.</summary>
		Orientation5 = 5,
		/// <summary>The image is rotated by 90 degrees counterclockwise.</summary>
		Orientation6 = 6,
		/// <summary>The image is rotated by 90 degrees clockwise and flipped vertically.</summary>
		Orientation7 = 7,
		/// <summary>The image is rotated by 90 degrees clockwise.</summary>
		Orientation8 = 8,
	}

	/// <summary>Enumerates the base values for groups of Image Capture error codes.</summary>
#if XAMCORE_5_0
	[Native]
	public enum ICReturnCodeOffset : long {
#else
	public enum ICReturnCodeOffset {
#endif
		/// <summary>The base value of the thumbnail error codes.</summary>
		Thumbnail = -21000,
		/// <summary>The base value of the metadata error codes.</summary>
		Metadata = -21050,
		/// <summary>The base value of the download error codes.</summary>
		Download = -21100,
		/// <summary>The base value of the delete error codes.</summary>
		Delete = -21150,
		/// <summary>The base value of the ExFAT error codes.</summary>
		ExFat = -21200,
		/// <summary>The base value of the Picture Transfer Protocol (PTP) error codes.</summary>
		Ptp = -21250,
		/// <summary>The base value of the system error codes.</summary>
		System = -21300,
		/// <summary>The device error code offset.</summary>
		Device = -21350,
		/// <summary>The device connection error code offset.</summary>
		DeviceConnection = -21400,
		/// <summary>The object error code offset.</summary>
		Object = -21450,
	}

	/// <summary>Enumerates the result codes returned by Image Capture operations.</summary>
	[Native]
	public enum ICReturnCode : long {
		/// <summary>The operation succeeded.</summary>
		Success = 0,
		/// <summary>A parameter was invalid.</summary>
		InvalidParam = -9922,
		/// <summary>Communication with the device timed out.</summary>
		CommunicationTimedOut = -9923,
		/// <summary>The scan was canceled.</summary>
		ScanOperationCanceled = -9924,
		/// <summary>The scanner is in use by a local user.</summary>
		ScannerInUseByLocalUser = -9925,
		/// <summary>The scanner is in use by a remote user.</summary>
		ScannerInUseByRemoteUser = -9926,
		/// <summary>The device couldn't open a session.</summary>
		DeviceFailedToOpenSession = -9927,
		/// <summary>The device couldn't close the session.</summary>
		DeviceFailedToCloseSession = -9928,
		/// <summary>The scanner couldn't select the functional unit.</summary>
		ScannerFailedToSelectFunctionalUnit = -9929,
		/// <summary>The scanner couldn't complete the overview scan.</summary>
		ScannerFailedToCompleteOverviewScan = -9930,
		/// <summary>The scanner couldn't complete the scan.</summary>
		ScannerFailedToCompleteScan = -9931,
		/// <summary>The scanner sent unrequested status information.</summary>
		ReceivedUnsolicitedScannerStatusInfo = -9932,
		/// <summary>The scanner sent unrequested error information.</summary>
		ReceivedUnsolicitedScannerErrorInfo = -9933,
		/// <summary>The download failed.</summary>
		DownloadFailed = -9934,
		/// <summary>The upload failed.</summary>
		UploadFailed = -9935,
		/// <summary>The pass-through command couldn't be completed.</summary>
		FailedToCompletePassThroughCommand = -9936,
		/// <summary>The download was canceled.</summary>
		DownloadCanceled = -9937,
		/// <summary>Tethered capture couldn't be enabled.</summary>
		FailedToEnableTethering = -9938,
		/// <summary>Tethered capture couldn't be disabled.</summary>
		FailedToDisableTethering = -9939,
		/// <summary>The request to send a message to the device couldn't be completed.</summary>
		FailedToCompleteSendMessageRequest = -9940,
		/// <summary>Deleting the files failed.</summary>
		DeleteFilesFailed = -9941,
		/// <summary>Deleting the files was canceled.</summary>
		DeleteFilesCanceled = -9942,
		/// <summary>The device is locked with a passcode.</summary>
		DeviceIsPasscodeLocked = -9943,
		/// <summary>The device couldn't take a picture.</summary>
		DeviceFailedToTakePicture = -9944,
		/// <summary>The software required by the device isn't installed.</summary>
		DeviceSoftwareNotInstalled = -9945,
		/// <summary>The software required by the device is being installed.</summary>
		DeviceSoftwareIsBeingInstalled = -9946,
		/// <summary>Installing the software required by the device completed.</summary>
		DeviceSoftwareInstallationCompleted = -9947,
		/// <summary>Installing the software required by the device was canceled.</summary>
		DeviceSoftwareInstallationCanceled = -9948,
		/// <summary>Installing the software required by the device failed.</summary>
		DeviceSoftwareInstallationFailed = -9949,
		/// <summary>The software required by the device isn't available.</summary>
		DeviceSoftwareNotAvailable = -9950,
		/// <summary>The device couldn't be paired.</summary>
		DeviceCouldNotPair = -9951,
		/// <summary>The device couldn't be unpaired.</summary>
		DeviceCouldNotUnpair = -9952,
		/// <summary>The device needs credentials.</summary>
		DeviceNeedsCredentials = -9953,
		/// <summary>The device is busy enumerating its contents.</summary>
		DeviceIsBusyEnumerating = -9954,
		/// <summary>A command sent to the device failed.</summary>
		DeviceCommandGeneralFailure = -9955,
		/// <summary>The device couldn't complete the transfer.</summary>
		DeviceFailedToCompleteTransfer = -9956,
		/// <summary>The device couldn't send data.</summary>
		DeviceFailedToSendData = -9957,
		/// <summary>The device has no open session.</summary>
		SessionNotOpened = -9958,
		/// <summary>The thumbnail isn't available.</summary>
		ThumbnailNotAvailable = ICReturnCodeOffset.Thumbnail,
		/// <summary>The thumbnail is already being fetched.</summary>
		ThumbnailAlreadyFetching = ICReturnCodeOffset.Thumbnail - 1,
		/// <summary>Fetching the thumbnail was canceled.</summary>
		ThumbnailCanceled = ICReturnCodeOffset.Thumbnail - 2,
		/// <summary>The thumbnail is invalid.</summary>
		ThumbnailInvalid = ICReturnCodeOffset.Thumbnail - 3,
		/// <summary>The device was ejected.</summary>
		ErrorDeviceEjected = ICReturnCodeOffset.System,
		/// <summary>The metadata isn't available.</summary>
		MetadataNotAvailable = ICReturnCodeOffset.Metadata,
		/// <summary>The metadata is already being fetched.</summary>
		MetadataAlreadyFetching = ICReturnCodeOffset.Metadata - 1,
		/// <summary>Fetching the metadata was canceled.</summary>
		MetadataCanceled = ICReturnCodeOffset.Metadata - 2,
		/// <summary>The metadata is invalid.</summary>
		MetadataInvalid = ICReturnCodeOffset.Metadata - 3,
		/// <summary>The ExFAT volume is invalid and cannot be enumerated.</summary>
		ExFatVolumeInvalid = 21200,
		/// <summary>Several errors occurred; the details are in an error dictionary.</summary>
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

	/// <summary>Enumerates the types of functional units a scanner can have.</summary>
	[Native]
	public enum ICScannerFunctionalUnitType : ulong {
		/// <summary>A flatbed.</summary>
		Flatbed = 0,
		/// <summary>A unit for scanning positive transparencies.</summary>
		PositiveTransparency = 1,
		/// <summary>A unit for scanning negative transparencies.</summary>
		NegativeTransparency = 2,
		/// <summary>A document feeder.</summary>
		DocumentFeeder = 3,
	}

	/// <summary>Enumerates the units of measurement a scanner uses.</summary>
	[Native]
	public enum ICScannerMeasurementUnit : ulong {
		/// <summary>Inches.</summary>
		Inches = 0,
		/// <summary>Centimeters.</summary>
		Centimeters = 1,
		/// <summary>Picas.</summary>
		Picas = 2,
		/// <summary>Points.</summary>
		Points = 3,
		/// <summary>Twips (a twentieth of a point).</summary>
		Twips = 4,
		/// <summary>Pixels.</summary>
		Pixels = 5,
	}

	/// <summary>Enumerates the number of bits used for each channel of a scanned pixel.</summary>
	[Native]
	public enum ICScannerBitDepth : ulong {
		/// <summary>1 bit per channel.</summary>
		Bits1 = 1,
		/// <summary>8 bits per channel.</summary>
		Bits8 = 8,
		/// <summary>16 bits per channel.</summary>
		Bits16 = 16,
	}

	/// <summary>Enumerates how the channels of multi-channel scan data are transferred.</summary>
	[Native]
	public enum ICScannerColorDataFormatType : ulong {
		/// <summary>The data from all channels is interleaved.</summary>
		Chunky = 0,
		/// <summary>Each channel is transferred one after the other.</summary>
		Planar = 1,
	}

	/// <summary>Enumerates the pixel data types of a scan.</summary>
	[Native]
	public enum ICScannerPixelDataType : ulong {
		/// <summary>Black and white.</summary>
		BW = 0,
		/// <summary>Grayscale.</summary>
		Gray = 1,
		/// <summary>Red, green and blue.</summary>
		Rgb = 2,
		/// <summary>Palette-based color.</summary>
		Palette = 3,
		/// <summary>Cyan, magenta and yellow.</summary>
		Cmy = 4,
		/// <summary>Cyan, magenta, yellow and black.</summary>
		Cmyk = 5,
		/// <summary>YUV color.</summary>
		Yuv = 6,
		/// <summary>YUV color with a black channel.</summary>
		Yuvk = 7,
		/// <summary>CIE XYZ color.</summary>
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

	/// <summary>Enumerates the states of a scanner functional unit.</summary>
	[Flags]
	public enum ICScannerFunctionalUnitState : uint {
		/// <summary>The functional unit is ready.</summary>
		Ready = (1u << 0),
		/// <summary>A scan is in progress.</summary>
		ScanInProgress = (1u << 1),
		/// <summary>An overview scan is in progress.</summary>
		OverviewScanInProgress = (1u << 2),
	}

	/// <summary>Enumerates the types of scanner features.</summary>
	[Native]
	public enum ICScannerFeatureType : ulong {
		/// <summary>A feature with a fixed list of values to choose from.</summary>
		Enumeration = 0,
		/// <summary>A feature with a numeric range of values.</summary>
		Range = 1,
		/// <summary>A feature that's either on or off.</summary>
		Boolean = 2,
		/// <summary>A feature that defines scan areas by a template.</summary>
		Template = 3,
	}

	/// <summary>Enumerates how scanned data is transferred.</summary>
	[Native]
	public enum ICScannerTransferMode : ulong {
		/// <summary>The scanned data is saved to a file.</summary>
		FileBased = 0,
		/// <summary>The scanned data is delivered in memory.</summary>
		MemoryBased = 1,
	}

	/// <summary>Enumerates the transports a device can use to connect to the computer.</summary>
	enum ICTransportType {
		/// <summary>USB.</summary>
		[Field ("ICTransportTypeUSB")]
		Usb,
		/// <summary>FireWire.</summary>
		[Field ("ICTransportTypeFireWire")]
		FireWire,
		/// <summary>Bluetooth.</summary>
		[Field ("ICTransportTypeBluetooth")]
		Bluetooth,
		/// <summary>TCP/IP.</summary>
		[Field ("ICTransportTypeTCPIP")]
		TcpIp,
		/// <summary>Mass storage.</summary>
		[Field ("ICTransportTypeMassStorage")]
		MassStorage,
		/// <summary>Represents a proximity transport type for devices.</summary>
		[Mac (14, 0)]
		[Field ("ICTransportTypeProximity")]
		Proximity,
	}
}
