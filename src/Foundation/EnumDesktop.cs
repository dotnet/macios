//
// Copyright 2010, Novell, Inc.
// Copyright 2012 Xamarin Inc.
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

// FIXME: EnumDesktop.cs should be merged into Enums.cs

using System.ComponentModel;

namespace Foundation {
	[NoiOS, NoTV, NoMacCatalyst]
	[Internal]
	internal enum NSAttributedStringDataType {
		RTF,
		RTFD,
		HTML,
	}

	// NSTask.h:typedef NS_ENUM(NSInteger, NSTaskTerminationReason)
	/// <summary>Indicates why an <see cref="NSTask" /> process ended.</summary>
	[Native]
	[NoiOS, NoTV, NoMacCatalyst]
	public enum NSTaskTerminationReason : long {
		/// <summary>The process exited and returned an exit status.</summary>
		Exit = 1,
		/// <summary>An uncaught signal terminated the process.</summary>
		UncaughtSignal = 2,
	}

	// The following constants where taken from MonoDevelop Carbon.cs MacInterop file
	/// <summary>Identifies the specific Apple event within its event class.</summary>
	[NoiOS, NoTV]
	public enum AEEventID : uint {
		/// <summary>Notifies an app that it was launched with no document or URL to open and no document to print.</summary>
		OpenApplication = 1868656752, // 'oapp'
		/// <summary>Asks an already-running app to reopen, for example when the user selects its Dock icon.</summary>
		ReopenApplication = 1918988400, //'rapp'
		/// <summary>Asks the app to open a list of documents.</summary>
		OpenDocuments = 1868853091, // 'odoc'
#if !XAMCORE_5_0
		/// <summary>The legacy print-documents value. Use <see cref="PrintDocumentsEvent" /> to match native events.</summary>
		[Obsolete ("This value is incorrect. Use 'PrintDocumentsEvent' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		PrintDocuments = 188563030,
#endif
		/// <summary>Identifies the request to print a list of documents.</summary>
#if XAMCORE_5_0
		PrintDocuments = 1885630307, // 'pdoc'
#else
		PrintDocumentsEvent = 1885630307, // 'pdoc'
#endif
		/// <summary>Delivers dragged content such as text or an image to the app.</summary>
		OpenContents = 1868787566, // 'ocon'
		/// <summary>Asks the app to quit.</summary>
		QuitApplication = 1903520116, // 'quit'
		/// <summary>Asks the app to show its preferences.</summary>
		ShowPreferences = 1886545254, // 'pref'
		/// <summary>Notifies the launching app that the app it launched has exited.</summary>
		ApplicationDied = 1868720500, // 'obit'
		/// <summary>Asks the app to open a URL.</summary>
		GetUrl = 1196773964, // 'GURL'
	}

	/// <summary>Identifies a class of Carbon events or Apple events.</summary>
	[NoiOS, NoTV]
	public enum AEEventClass : uint {
		/// <summary>Mouse input events, such as button presses or pointer movement.</summary>
		Mouse = 1836021107, // 'mous'
		/// <summary>Keyboard input events, such as key presses and releases.</summary>
		Keyboard = 1801812322, // 'keyb'
		/// <summary>Events from a text input method, such as text composition.</summary>
		TextInput = 1952807028, // 'text'
		/// <summary>App-level events, such as activation.</summary>
		Application = 1634758764, // 'appl'
		/// <summary>The Carbon event class for incoming Apple events, whether local or remote.</summary>
		RemoteAppleEvent = 1701867619,  //'eppc' //remote apple event?
		/// <summary>Menu events, such as opening a menu.</summary>
		Menu = 1835363957, // 'menu'
		/// <summary>Window events, such as a window closing or changing size.</summary>
		Window = 2003398244, // 'wind'
		/// <summary>Events involving controls, such as a change to a control's value.</summary>
		Control = 1668183148, // 'cntl'
		/// <summary>Events that ask a handler to process or update a command.</summary>
		Command = 1668113523, // 'cmds'
		/// <summary>Input events from a graphics tablet.</summary>
		Tablet = 1952607348, // 'tblt'
		/// <summary>Events involving storage volumes, such as mounting a volume.</summary>
		Volume = 1987013664, // 'vol '
		/// <summary>Events involving changes in the system appearance.</summary>
		Appearance = 1634758765, // 'appm'
		/// <summary>Events involving the system Services menu and its requests.</summary>
		Service = 1936028278, // 'serv'
		/// <summary>Events involving a toolbar, such as adding an item.</summary>
		Toolbar = 1952604530, // 'tbar'
		/// <summary>Events targeting an individual toolbar item.</summary>
		ToolbarItem = 1952606580, // 'tbit'
		/// <summary>Events used to query or interact with accessible UI elements.</summary>
		Accessibility = 1633903461, // 'acce'
		/// <summary>Events in the life cycle of a Carbon HIObject, such as initialization.</summary>
		HIObject = 1751740258, // 'hiob'
		/// <summary>The general Apple event class.</summary>
		AppleEvent = 1634039412, // 'aevt'
		/// <summary>Internet-related Apple events, such as a request to open a URL.</summary>
		Internet = 1196773964, // 'GURL'
	}

	/// <summary>Four-character codes identifying Apple event parameters and attributes.</summary>
	[NoiOS, NoTV]
	[MacCatalyst (13, 1)]
	public enum AEKeyword : uint {
		/// <summary>The direct object parameter ('----').</summary>
		DirectObject = 0x2D2D2D2D,
		/// <summary>The error number parameter ('errn').</summary>
		ErrorNumber = 0x6572726E,
		/// <summary>The error message parameter ('errs').</summary>
		ErrorString = 0x65727273,
		/// <summary>The process serial number parameter ('psn ').</summary>
		ProcessSerialNumber = 0x70736E20,
		/// <summary>The pre-dispatch handler keyword ('phac').</summary>
		PreDispatch = 0x70686163,
		/// <summary>The handler selection keyword ('selh').</summary>
		SelectProc = 0x73656C68,
		/// <summary>The number of Apple event recorders ('recr').</summary>
		RecorderCount = 0x72656372,
		/// <summary>The Apple Event Manager version ('vers').</summary>
		Version = 0x76657273,
		/// <summary>The transaction identifier attribute ('tran').</summary>
		TransactionIdAttribute = 0x7472616E,
		/// <summary>The reply return identifier attribute ('rtid').</summary>
		ReturnIdAttribute = 0x72746964,
		/// <summary>The event class attribute ('evcl').</summary>
		EventClassAttribute = 0x6576636C,
		/// <summary>The event identifier attribute ('evid').</summary>
		EventIdAttribute = 0x65766964,
		/// <summary>The target address attribute ('addr').</summary>
		AddressAttribute = 0x61646472,
		/// <summary>The list of optional parameter keywords ('optk').</summary>
		OptionalKeywordAttribute = 0x6F70746B,
		/// <summary>The reply timeout attribute ('timo').</summary>
		TimeoutAttribute = 0x74696D6F,
		/// <summary>The permitted user interaction level attribute ('inte').</summary>
		InteractLevelAttribute = 0x696E7465,
		/// <summary>The event source attribute ('esrc').</summary>
		EventSourceAttribute = 0x65737263,
		/// <summary>The first unread parameter keyword attribute ('miss').</summary>
		MissedKeywordAttribute = 0x6D697373,
		/// <summary>The original sender address attribute ('from').</summary>
		OriginalAddressAttribute = 0x66726F6D,
		/// <summary>The event acceptance timeout attribute ('actm').</summary>
		AcceptTimeoutAttribute = 0x6163746D,
		/// <summary>The attribute indicating whether a reply was requested ('repq').</summary>
		ReplyRequestedAttribute = 0x72657071,
		/// <summary>The sender's effective user identifier attribute ('seid').</summary>
		SenderEuidAttribute = 0x73656964,
		/// <summary>The sender's effective group identifier attribute ('sgid').</summary>
		SenderEgidAttribute = 0x73676964,
		/// <summary>The sender's user identifier attribute ('uids').</summary>
		SenderUidAttribute = 0x75696473,
		/// <summary>The sender's group identifier attribute ('gids').</summary>
		SenderGidAttribute = 0x67696473,
		/// <summary>The sender's process identifier attribute ('spid').</summary>
		SenderPidAttribute = 0x73706964,
		/// <summary>The sender's audit token attribute ('tokn').</summary>
		SenderAuditTokenAttribute = 0x746F6B6E,
		/// <summary>The sender's AppleScript entitlements attribute ('entl').</summary>
		SenderAppleScriptEntitlementsAttribute = 0x656E746C,
		/// <summary>The sender's application identifier entitlement attribute ('aiea').</summary>
		SenderApplicationIdentifierEntitlementAttribute = 0x61696561,
		/// <summary>The attribute indicating whether the sender is sandboxed ('sssb').</summary>
		SenderApplicationSandboxed = 0x73737362,
		/// <summary>The actual sender's audit token ('acat').</summary>
		ActualSenderAuditToken = 0x61636174,
		/// <summary>The list of attribute keywords present in an event ('attr').</summary>
		AppleEventAttributesAttribute = 0x61747472,
	}

	// Added from NSUserNotification.h
	/// <summary>Indicates how the user activated an <see cref="NSUserNotification" />.</summary>
	[NoiOS, NoTV, NoMacCatalyst]
	[Native]
	[Advice ("'NSUserNotification' usages should be replaced with 'UserNotifications' framework.")]
	public enum NSUserNotificationActivationType : long {
		/// <summary>The user has not activated the notification.</summary>
		None = 0,
		/// <summary>The user clicked the notification body.</summary>
		ContentsClicked = 1,
		/// <summary>The user clicked the notification's action button.</summary>
		ActionButtonClicked = 2,
		/// <summary>The user submitted a text reply to the notification.</summary>
		Replied = 3,
		/// <summary>The user selected one of the notification's additional actions.</summary>
		AdditionalActionClicked = 4,
	}

	/// <summary>Controls how an Apple event is sent and how the target app may interact with the user.</summary>
	/// <remarks>Choose at most one reply mode and one user interaction mode. Combining modes from the same group can select a different mode.</remarks>
	[NoiOS, NoTV, NoMacCatalyst]
	[Native]
	[Flags]
	public enum NSAppleEventSendOptions : ulong {
		/// <summary>Sends the event without requesting a reply.</summary>
		NoReply = 0x00000001, // kAENoReply,
		/// <summary>Requests that the reply be delivered asynchronously as an event.</summary>
		QueueReply = 0x00000002, // kAEQueueReply,
		/// <summary>Waits for a reply before returning.</summary>
		WaitForReply = 0x00000003, // kAEWaitReply,
		/// <summary>Does not allow the target app to interact with the user in response to the event.</summary>
		NeverInteract = 0x00000010, // kAENeverInteract,
		/// <summary>Allows the target app to interact with the user if needed.</summary>
		CanInteract = 0x00000020, // kAECanInteract,
		/// <summary>Directs the target app to interact with the user whenever appropriate.</summary>
		AlwaysInteract = 0x00000030, // kAEAlwaysInteract,
		/// <summary>Allows the target app to come to the foreground for user interaction.</summary>
		CanSwitchLayer = 0x00000040, // kAECanSwitchLayer,
		/// <summary>Prevents the event from being recorded.</summary>
		DontRecord = 0x00001000, // kAEDontRecord,
		/// <summary>Allows the event to be recorded without executing it.</summary>
		DontExecute = 0x00002000, // kAEDontExecute,
		/// <summary>Prevents automatic addition of sandbox or other annotations to the event.</summary>
		DontAnnotate = 0x00010000, // kAEDoNotAutomaticallyAddAnnotationsToEvent,
		/// <summary>Waits for a reply and permits user interaction.</summary>
		DefaultOptions = WaitForReply | CanInteract,
	}
}
