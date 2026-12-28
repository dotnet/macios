//
// Copyright 2011, Kenneth J. Pouncey
//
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

namespace ScriptingBridge {
	// AE.framework/Headers/AEDataModel.h:typedef SInt32 AESendMode;
	/// <summary>Options that control how Apple events are sent, used by <see cref="SBApplication.SendMode" />.</summary>
	[Flags]
	public enum AESendMode : int {
		/// <summary>The sender doesn't want a reply.</summary>
		NoReply = 0x00000001,
		/// <summary>The sender wants a reply, but won't wait for it; the reply is put in the sender's event queue.</summary>
		QueueReply = 0x00000002,
		/// <summary>The sender wants a reply and waits for it.</summary>
		WaitReply = 0x00000003,
		/// <summary>Deprecated and not supported on macOS.</summary>
		DontReconnect = 0x00000080,
		/// <summary>Deprecated and not supported on macOS.</summary>
		WantReceipt = 0x00000200,
		/// <summary>The receiving app must not interact with the user.</summary>
		NeverInteract = 0x00000010,
		/// <summary>The receiving app may interact with the user, if necessary.</summary>
		CanInteract = 0x00000020,
		/// <summary>The receiving app should always interact with the user where appropriate.</summary>
		AlwaysInteract = 0x00000030,
		/// <summary>Let the receiving app come to the front when it needs to interact with the user. Only applies to events sent to apps on the same computer, when both apps allow interaction, the sender is the active app and the sender waits for the reply.</summary>
		CanSwitchLayer = 0x00000040,
		/// <summary>Don't record the event. Used when an app sends an event to itself.</summary>
		DontRecord = 0x00001000,
		/// <summary>Send the event for recording only, without executing it. Used when an app sends an event to itself.</summary>
		DontExecute = 0x00002000,
		/// <summary>Allow processing of Apple events that aren't replies while waiting for a synchronous reply.</summary>
		ProcessNonReplyEvents = 0x00008000,
	}

	// LaunchServices.framework/Headers/LSOpen.h:typedef OptionBits LSLaunchFlags;
	// DirectoryService.framework/Headers/DirServicesTypes.h:typedef UInt32 OptionBits;
	/// <summary>Options that control how an app is launched, used by <see cref="SBApplication.LaunchFlags" />.</summary>
	[Flags]
	public enum LSLaunchFlags : uint {
		/// <summary>Launch in the default way: open the items asynchronously.</summary>
		LaunchDefaults = 0x00000001,
		/// <summary>Print the items instead of opening them.</summary>
		LaunchAndPrint = 0x00000002,
		/// <summary>Reserved.</summary>
		LaunchReserved2 = 0x00000004,
		/// <summary>Reserved.</summary>
		LaunchReserved3 = 0x00000008,
		/// <summary>Reserved.</summary>
		LaunchReserved4 = 0x00000010,
		/// <summary>Reserved.</summary>
		LaunchReserved5 = 0x00000020,
		/// <summary>Show launch and open failures to the user.</summary>
		LaunchAndDisplayErrors = 0x00000040,
		/// <summary>This option is deprecated and does nothing.</summary>
		LaunchInhibitBGOnly = 0x00000080,
		/// <summary>Don't add the app or documents to the recent items menus.</summary>
		LaunchDontAddToRecents = 0x00000100,
		/// <summary>Don't bring the launched app to the foreground.</summary>
		LaunchDontSwitch = 0x00000200,
		/// <summary>This option is deprecated and does nothing.</summary>
		LaunchNoParams = 0x00000800,
		/// <summary>Launch asynchronously: return as soon as the app starts launching.</summary>
		LaunchAsync = 0x00010000,
		/// <summary>This option is deprecated and does nothing, because the Classic environment is no longer supported.</summary>
		LaunchStartClassic = 0x00020000,
		/// <summary>This option is deprecated and always makes the launch fail, because the Classic environment is no longer supported.</summary>
		LaunchInClassic = 0x00040000,
		/// <summary>Launch a new instance of the app, even if it's already running.</summary>
		LaunchNewInstance = 0x00080000,
		/// <summary>Ask the app to hide itself as soon as it checks in with the system.</summary>
		LaunchAndHide = 0x00100000,
		/// <summary>Hide all other apps when the launched app checks in with the system.</summary>
		LaunchAndHideOthers = 0x00200000,
		/// <summary>This option is deprecated and does nothing.</summary>
		LaunchHasUntrustedContents = 0x00400000,
	}

}
