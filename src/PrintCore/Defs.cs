//
// Defs.cs: PrintCore definitions
//
// Authors:
//   Miguel de Icaza (miguel@gnome.org)
//
// Copyright 2016 Microsoft Inc
//

#nullable enable

using System.ComponentModel;
using System.Threading;
using System.IO;

using PMObject = System.IntPtr;

namespace PrintCore {

	/// <summary>Status codes returned by PrintCore operations.</summary>
	public enum PMStatusCode {
		/// <summary>The operation succeeded.</summary>
		Ok = 0,
		/// <summary>The printing operation failed without a more specific error.</summary>
		GeneralError = -30870,
		/// <summary>The PrintCore call was made outside its valid scope.</summary>
		OutOfScope = -30871,
		/// <summary>A required parameter was missing or invalid.</summary>
		InvalidParameter = -50,
		/// <summary>No default printer is selected.</summary>
		NoDefaultPrinter = -30872,
		/// <summary>PrintCore does not support the requested operation.</summary>
		NotImplemented = -30873,
		/// <summary>The requested entry does not exist.</summary>
		NoSuchEntry = -30874,
		/// <summary>The print settings reference is invalid.</summary>
		InvalidPrintSettings = -30875,
		/// <summary>The page format reference is invalid.</summary>
		InvalidPageFormat = -30876,
		/// <summary>An input value falls outside the supported range.</summary>
		ValueOutOfRange = -30877,
		/// <summary>A requested lock was ignored.</summary>
		LockIgnored = -30878,

		/// <summary>The print session reference is invalid.</summary>
		InvalidPrintSession = -30879,
		/// <summary>The printer reference is invalid.</summary>
		InvalidPrinter = -30880,
		/// <summary>The object is already in use.</summary>
		ObjectInUse = -30881,
		/// <summary>The print preset is invalid.</summary>
		InvalidPreset = -30899,

		/// <summary>PrintCore could not allocate memory.</summary>
		AllocationFailure = -108,
		/// <summary>An internal printing error occurred. This has the same value as <see cref="GeneralError" />.</summary>
		InternalError = -30870,

		/// <summary>An array index is invalid.</summary>
		InvalidIndex = -30882,
		/// <summary>PrintCore could not convert a string.</summary>
		StringConversionFailure = -30883,
		/// <summary>PrintCore could not parse the XML data.</summary>
		XMLParseError = -30884,

		/// <summary>The print job template is invalid.</summary>
		InvalidJobTemplate = -30885,
		/// <summary>The printer information ticket is invalid.</summary>
		InvalidPrinterInfo = -30886,
		/// <summary>The connection type is invalid.</summary>
		InvalidConnection = -30887,
		/// <summary>A key in a ticket, template, or dictionary is invalid.</summary>
		InvalidKey = -30888,
		/// <summary>A value in a ticket, template, or dictionary is invalid.</summary>
		InvalidValue = -30889,
		/// <summary>The memory allocator is invalid.</summary>
		InvalidAllocator = -30890,
		/// <summary>The print job ticket is invalid.</summary>
		InvalidTicket = -30891,
		/// <summary>An item in a ticket, template, or dictionary is invalid.</summary>
		InvalidItem = -30892,
		/// <summary>An item in a ticket, template, or dictionary has an invalid type.</summary>
		InvalidType = -30893,
		/// <summary>A remote server or client returned an invalid reply.</summary>
		InvalidReply = -30894,
		/// <summary>A queued file has an invalid type.</summary>
		InvalidFileType = -30895,
		/// <summary>The object is invalid or an internal error occurred.</summary>
		InvalidObject = -30896,
		/// <summary>The paper reference is invalid.</summary>
		InvalidPaper = -30897,
		/// <summary>The dictionary that describes the printer calibration target is invalid.</summary>
		InvalidCalibrationTarget = -30898,

		/// <summary>No default print item is available.</summary>
		NoDefaultItem = -9500,
		/// <summary>An unused legacy status for missing default settings.</summary>
		NoDefaultSettings = -9501,
		/// <summary>The printing dialog extension context is invalid.</summary>
		InvalidPdeContext = -9530,
		/// <summary>The printing dialog extension signals that the print dialog should keep the current panel.</summary>
		DontSwitchPdeError = -9531,
		/// <summary>The printing dialog extension could not find the Finder process.</summary>
		UnableToFindProcess = -9532,
		/// <summary>The printer supports a feature that is not installed.</summary>
		FeatureNotInstalled = -9533,

		/// <summary>The printer browser module reference is invalid.</summary>
		InvalidPbmRef = -9540,
		/// <summary>No printers are selected, or the printer browser could not retrieve the selection.</summary>
		NoSelectedPrinters = -9541,
		/// <summary>The printer browser could not retrieve the lookup specification.</summary>
		InvalidLookupSpec = -9542,
		/// <summary>The printer browser could not process a synchronization request.</summary>
		SyncRequestFailed = -9543,
		/// <summary>The printer browser could not update the Edit menu.</summary>
		EditRequestFailed = -9544,
		/// <summary>The printer browser received a UI request when no UI was present.</summary>
		PrBrowserNoUI = -9545,

		/// <summary>The requested ticket type is not present in the ticket.</summary>
		TicketTypeNotFound = -9580,
		/// <summary>The ticket could not be updated for the current printing API.</summary>
		UpdateTicketFailed = -9581,
		/// <summary>At least one key in the ticket is invalid.</summary>
		ValidateTicketFailed = -9582,
		/// <summary>The parent ticket does not contain the requested subordinate ticket.</summary>
		SubTicketNotFound = -9583,
		/// <summary>The requested subordinate ticket could not be added.</summary>
		InvalidSubTicket = -9584,
		/// <summary>The subordinate ticket could not be deleted.</summary>
		DeleteSubTicketFailed = -9585,
		/// <summary>The item could not be updated because it is locked.</summary>
		ItemIsLocked = -9586,
		/// <summary>The ticket cannot be changed because it is locked.</summary>
		TicketIsLocked = -9587,
		/// <summary>The template cannot be changed because it is locked.</summary>
		TemplateIsLocked = -9588,
		/// <summary>The key to update does not exist in the ticket.</summary>
		KeyNotFound = -9589,
		/// <summary>The ticket already contains the key to be added.</summary>
		KeyNotUnique = -9590,
		/// <summary>PrintCore could not determine the Core Foundation type for the supplied value.</summary>
		UnknownDataType = -9591,

		/// <summary>The printing client could not create a message.</summary>
		CreateMessageFailed = -9620,
		/// <summary>Communication with the print server failed.</summary>
		ServerCommunicationFailed = -9621,
		/// <summary>A required message key or value is missing.</summary>
		KeyOrValueNotFound = -9623,
		/// <summary>The printing client could not connect to a message port or send a message to a remote client.</summary>
		MessagingError = -9624,

		/// <summary>The print server could not be found.</summary>
		ServerNotFound = -9630,
		/// <summary>The print server is already running.</summary>
		ServerAlreadyRunning = -9631,
		/// <summary>The print server is suspended.</summary>
		ServerSuspended = -9632,
		/// <summary>Access to the requested server attribute is restricted.</summary>
		ServerAttributeRestricted = -9633,
		/// <summary>The print queue manager could not complete a file or directory operation.</summary>
		FileOrDirOperationFailed = -9634,
		/// <summary>The specified user or group could not be found.</summary>
		UserOrGroupNotFound = -9635,
		/// <summary>The print queue operation failed because of a permissions problem.</summary>
		PermissionError = -9636,
		/// <summary>The print queue manager did not recognize the message.</summary>
		UnknownMessage = -9637,
		/// <summary>The requested print queue could not be found.</summary>
		QueueNotFound = -9638,
		/// <summary>The print queue to be created already exists.</summary>
		QueueAlreadyExists = -9639,
		/// <summary>The print queue manager could not enqueue the job.</summary>
		QueueJobFailed = -9640,
		/// <summary>The requested print job could not be found.</summary>
		JobNotFound = -9641,
		/// <summary>The print job is busy.</summary>
		JobBusy = -9642,
		/// <summary>The print job was canceled.</summary>
		JobCanceled = -9643,
		/// <summary>The requested print document could not be found.</summary>
		DocumentNotFound = -9644,

		/// <summary>A required printer module symbol is missing.</summary>
		PMSymbolNotFound = -9660,
		/// <summary>A required I/O module symbol is missing.</summary>
		IOMSymbolNotFound = -9661,
		/// <summary>A required converter module symbol is missing.</summary>
		CvmSymbolNotFound = -9662,
		/// <summary>The printer module context is invalid.</summary>
		InvalidPMContext = -9663,
		/// <summary>The I/O module context is invalid.</summary>
		InvalidIOMContext = -9664,
		/// <summary>The converter module context is invalid.</summary>
		InvalidCvmContext = -9665,
		/// <summary>The printer module returned an invalid job ID.</summary>
		InvalidJobID = -9666,
		/// <summary>The target printer or connection did not return a job ID.</summary>
		NoPrinterJobID = -9667,
		/// <summary>The print job stream could not be opened.</summary>
		JobStreamOpenFailed = -9668,
		/// <summary>The print job stream could not be read.</summary>
		JobStreamReadFailed = -9669,
		/// <summary>The read reached the end of the print job stream.</summary>
		JobStreamEndError = -9670,
		/// <summary>The print job manager is aborting.</summary>
		JobManagerAborted = -9671,
		/// <summary>The print job manager could not parse the XML for the printer module tickets.</summary>
		JobGetTicketBadFormatError = -9672,
		/// <summary>An error occurred while reading ticket data from the print job manager's standard output.</summary>
		JobGetTicketReadError = -9673,

		/// <summary>The converter plug-in could not be found.</summary>
		PluginNotFound = -9701,
		/// <summary>The converter plug-in could not be registered.</summary>
		PluginRegistrationFailed = -9702,
#if !XAMCORE_5_0
		/// <summary>An alias for <see cref="PluginRegistrationFailed" />.</summary>
		[Obsolete ("Use 'PluginRegistrationFailed' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		PluginRegisterationFailed = PluginRegistrationFailed,
#endif
		/// <summary>The converter could not find the requested font.</summary>
		FontNotFound = -9703,
		/// <summary>The font name exceeds the length the converter accepts.</summary>
		FontNameTooLong = -9704,
		/// <summary>Core Graphics returned an error during conversion.</summary>
		GeneralCGError = -9705,
		/// <summary>The converter is in an invalid state.</summary>
		InvalidState = -9706,
		/// <summary>An unexpected imaging error occurred during conversion.</summary>
		UnexpectedImagingError = -9707,

		/// <summary>The printer address is invalid.</summary>
		InvalidPrinterAddress = -9780,
		/// <summary>The printer I/O module could not open the file or connection.</summary>
		OpenFailed = -9781,
		/// <summary>The printer I/O module could not read from the file or connection.</summary>
		ReadFailed = -9782,
		/// <summary>The printer I/O module could not write to the file or connection.</summary>
		WriteFailed = -9783,
		/// <summary>The printer I/O module could not get the connection status.</summary>
		StatusFailed = -9784,
		/// <summary>The printer I/O module could not close the file or connection.</summary>
		CloseFailed = -9785,
		/// <summary>The printer I/O module does not support the connection type.</summary>
		UnsupportedConnection = -9786,
		/// <summary>The I/O attribute is unavailable for this connection type.</summary>
		IOAttrNotAvailable = -9787,
		/// <summary>The read returned zero bytes without an underlying I/O error.</summary>
		ReadGotZeroData = -9788,
	}

	/// <summary>The current state of a printer.</summary>
	public enum PMPrinterState : System.UInt16 {
		/// <summary>The printer is ready and is not processing a job.</summary>
		Idle = 3,
		/// <summary>The printer is processing a job.</summary>
		Processing = 4,
		/// <summary>The printer is stopped and is not processing jobs.</summary>
		Stopped = 5,
	}

	/// <summary>Specifies which sides of a sheet to print on and whether to rotate the image.</summary>
	public enum PMDuplexMode : System.UInt32 {
		/// <summary>Print on one side of each sheet without rotating the image.</summary>
		None = 1,
		/// <summary>Print on both sides, with pages oriented for turning along the sheet's long edge in portrait orientation.</summary>
		NoTumble = 2,
		/// <summary>Print on both sides, with pages oriented for turning along the sheet's short edge in portrait orientation.</summary>
		Tumble = 3,
		/// <summary>Print on one side of each sheet and rotate the image as when tumbling.</summary>
		SimplexTumble = 4,
	}

	/// <summary>The orientation of a printed page.</summary>
	public enum PMOrientation : System.UInt16 {
		/// <summary>A vertical page in its standard orientation.</summary>
		Portrait = 1,
		/// <summary>A horizontal page in its standard orientation.</summary>
		Landscape = 2,
		/// <summary>A vertical page rotated 180 degrees from portrait. Printer drivers may fall back to standard portrait.</summary>
		ReversePortrait = 3,
		/// <summary>A horizontal page rotated 180 degrees from landscape. Printer drivers may fall back to standard landscape.</summary>
		ReverseLandscape = 4,
	}

	/// <summary>Specifies the type of page-to-paper mapping to use when printing.</summary>
	[SupportedOSPlatform ("macos")]
	public enum PMPageToPaperMappingType {
		/// <summary>No page-to-paper mapping is applied.</summary>
		None = 1,
		/// <summary>The page is scaled to fit the paper size.</summary>
		ScaleToFit = 2,
	}

	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("macos")]
	[StructLayout (LayoutKind.Sequential)]
	public struct PMResolution {

		double hRes;
		double vRes;
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public double HorizontalResolution => hRes;
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public double VerticalResolution => vRes;

		/// <param name="horizontal">To be added.</param>
		///         <param name="vertical">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public PMResolution (double horizontal, double vertical)
		{
			hRes = horizontal;
			vRes = vertical;
		}
		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public override string ToString ()
		{
			return $"[HorizontalResolution={hRes},VerticalResolution={vRes}]";
		}
	}

	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("macos")]
	[StructLayout (LayoutKind.Sequential)]
	public struct PMRect {
		internal double top;
		internal double left;
		internal double bottom;
		internal double right;

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public double Top => top;
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public double Left => left;
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public double Bottom => bottom;
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public double Right => right;

		/// <param name="top">To be added.</param>
		///         <param name="bottom">To be added.</param>
		///         <param name="left">To be added.</param>
		///         <param name="right">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public PMRect (double top, double bottom, double left, double right)
		{
			this.top = top;
			this.bottom = bottom;
			this.left = left;
			this.right = right;
		}

		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public override string ToString ()
		{
			return $"[Top={top},Bottom={bottom},Left={left},Right={right}]";
		}
	}

	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("macos")]
	[StructLayout (LayoutKind.Sequential)]
	public struct PMPaperMargins {
		PMRect Rect;

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public double Top => Rect.top;
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public double Left => Rect.left;
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public double Bottom => Rect.bottom;
		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public double Right => Rect.right;

		/// <param name="top">To be added.</param>
		///         <param name="bottom">To be added.</param>
		///         <param name="left">To be added.</param>
		///         <param name="right">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public PMPaperMargins (double top, double bottom, double left, double right)
		{
			Rect = new PMRect (top, bottom, left, right);
		}

		/// <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public override string ToString ()
		{
			return Rect.ToString ();
		}
	}
}
