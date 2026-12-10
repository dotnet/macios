//
// Enums.cs
//
// Authors:
//   Chris Hamons (chris.hamons@xamarin.com)
//   Whitney Schmidt (whschm@microsoft.com)
//
// Copyright 2019, 2020 Microsoft Corporation

namespace GameController {
	/// <summary>Enumerates the versions of the extended gamepad snapshot data format.</summary>
	[Deprecated (PlatformName.MacOSX, 10, 15, message: "Use 'GCController.GetMicroGamepadController()' instead.")]
	[Deprecated (PlatformName.iOS, 13, 0, message: "Use 'GCController.GetMicroGamepadController()' instead.")]
	[Deprecated (PlatformName.TvOS, 13, 0, message: "Use 'GCController.GetMicroGamepadController()' instead.")]
	[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'GCController.GetMicroGamepadController()' instead.")]
	[Native]
	public enum GCExtendedGamepadSnapshotDataVersion : long {
		/// <summary>Indicates version 1.</summary>
		Version1 = 0x0100,
		/// <summary>Indicates version 2.</summary>
		Version2 = 0x0101,
	}

	/// <summary>Enumerates the versions of the micro gamepad snapshot data format.</summary>
	[Native]
	public enum GCMicroGamepadSnapshotDataVersion : long {
		/// <summary>Indicates version 1.</summary>
		Version1 = 0x0100,
	}

	/// <summary>Enumerates the states of a touch.</summary>
	[TV (14, 0), iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum GCTouchState : long {
		/// <summary>Nothing is touching the surface.</summary>
		Up,
		/// <summary>The touch is touching the surface.</summary>
		Down,
		/// <summary>The touch is moving on the surface.</summary>
		Moving,
	}

	/// <summary>Enumerates the battery states of a game controller.</summary>
	[TV (14, 0), iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum GCDeviceBatteryState : long {
		/// <summary>The battery state is unknown.</summary>
		Unknown = -1,
		/// <summary>The battery is discharging.</summary>
		Discharging,
		/// <summary>The battery is charging.</summary>
		Charging,
		/// <summary>The battery is fully charged.</summary>
		Full,
	}

	/// <summary>Enumerates how system gestures are handled for an input.</summary>
	[TV (14, 0), iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum GCSystemGestureState : long {
		/// <summary>System gesture recognizers run before the input is sent to the app. This is the default.</summary>
		Enabled = 0,
		/// <summary>The app receives the input at the same time as the system gesture recognizers process it.</summary>
		AlwaysReceive,
		/// <summary>System gesture recognizers don't run. The app receives the input directly.</summary>
		Disabled,
	}

	/// <summary>Enumerates player controller indices.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum GCControllerPlayerIndex : long {
		/// <summary>The index that represents the condition where the player index is not set. (<c>-1</c>)</summary>
		Unset = -1,
		/// <summary>The index for the first player. (<c>0</c>)</summary>
		Index1 = 0,
		/// <summary>The index for the second player. (<c>1</c>)</summary>
		Index2,
		/// <summary>The index for the third player. (<c>2</c>)</summary>
		Index3,
		/// <summary>The index for the fourth player. (<c>3</c>)</summary>
		Index4,
	}

	/// <summary>Enumerates whether an input element changed since the previous state.</summary>
	[iOS (16, 0), TV (16, 0), MacCatalyst (16, 0)]
	[Native]
	public enum GCDevicePhysicalInputElementChange : long {
		/// <summary>It isn't known whether the element changed.</summary>
		UnknownChange = -1,
		/// <summary>The element didn't change.</summary>
		NoChange = 0,
		/// <summary>The element changed.</summary>
		Changed = 1,
	}
}
