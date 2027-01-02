/*
 * CGEventSource.cs: bindings to the ApplicationServices framework's CoreGraphics CGEventSource API
 * 
 * Copyright 2013, 2014 Xamarin Inc
 * All Rights Reserved
 * 
 * Authors:
 *    Miguel de Icaza
 */

#nullable enable

#if MONOMAC || __MACCATALYST__

using CoreFoundation;
using System.ComponentModel;

namespace CoreGraphics {
	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	[SupportedOSPlatform ("maccatalyst")]
	[SupportedOSPlatform ("macos")]
	public sealed class CGEventSource : NativeObject {
		[Preserve (Conditional = true)]
		internal CGEventSource (NativeHandle handle, bool owns)
			: base (handle, owns)
		{
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static IntPtr CGEventSourceCreate (CGEventSourceStateID stateID);

		/// <param name="stateID">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public CGEventSource (CGEventSourceStateID stateID)
			: base (CGEventSourceCreate (stateID), true)
		{
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static int /* CGEventSourceKeyboardType = uint32_t */ CGEventSourceGetKeyboardType (IntPtr handle);

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static void CGEventSourceSetKeyboardType (IntPtr handle, int /* CGEventSourceKeyboardType = uint32_t */ keyboardType);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public int KeyboardType {
			get {
				return CGEventSourceGetKeyboardType (Handle);
			}
			set {
				CGEventSourceSetKeyboardType (Handle, value);
			}
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static CGEventSourceStateID CGEventSourceGetSourceStateID (IntPtr handle);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public CGEventSourceStateID StateID {
			get {
				return CGEventSourceGetSourceStateID (Handle);
			}
		}


		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static double CGEventSourceGetPixelsPerLine (IntPtr handle);

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static void CGEventSourceSetPixelsPerLine (IntPtr handle, double value);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public double PixelsPerLine {
			get {
				return CGEventSourceGetPixelsPerLine (Handle);
			}
			set {
				CGEventSourceSetPixelsPerLine (Handle, value);
			}
		}

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static byte CGEventSourceButtonState (CGEventSourceStateID stateID, CGMouseButton button);

		/// <param name="stateID">To be added.</param>
		///         <param name="button">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static bool GetButtonState (CGEventSourceStateID stateID, CGMouseButton button)
			=> CGEventSourceButtonState (stateID, button) != 0;

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static byte CGEventSourceKeyState (CGEventSourceStateID stateID, ushort keycode);

		/// <param name="stateID">To be added.</param>
		///         <param name="keycode">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public static bool GetKeyState (CGEventSourceStateID stateID, ushort keycode)
			=> CGEventSourceKeyState (stateID, keycode) != 0;

		/// <summary>Gets the current event flags for an event source state table.</summary>
		/// <param name="stateID">The event source state table to query.</param>
		/// <returns>The modifier and event flags in the specified state table.</returns>
		[DllImport (Constants.CoreGraphicsLibrary, EntryPoint = "CGEventSourceFlagsState")]
		public extern static CGEventFlags GetFlagsState (CGEventSourceStateID stateID);

		/// <summary>Gets the elapsed time since the last event of the specified type was recorded in an event source state table.</summary>
		/// <param name="stateID">The event source state table to query.</param>
		/// <param name="eventType">The type of event to query.</param>
		/// <returns>The number of seconds since the last event of the specified type.</returns>
		[DllImport (Constants.CoreGraphicsLibrary, EntryPoint = "CGEventSourceSecondsSinceLastEventType")]
		public extern static double GetSecondsSinceLastEventType (CGEventSourceStateID stateID, CGEventType eventType);

		/// <summary>Gets the number of events of the specified type recorded in an event source state table.</summary>
		/// <param name="stateID">The event source state table to query.</param>
		/// <param name="eventType">The type of event to count.</param>
		/// <returns>The number of events of the specified type recorded since the Window Server started.</returns>
		/// <remarks>Key autorepeat events are not counted.</remarks>
		[DllImport (Constants.CoreGraphicsLibrary, EntryPoint = "CGEventSourceCounterForEventType")]
		public extern static uint /* uint32_t */ GetCounterForEventType (CGEventSourceStateID stateID, CGEventType eventType);

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static void CGEventSourceSetUserData (IntPtr handle, long data);

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static long CGEventSourceGetUserData (IntPtr handle);

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public long UserData {
			get {
				return CGEventSourceGetUserData (Handle);
			}
			set {
				CGEventSourceSetUserData (Handle, value);
			}
		}


		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static void CGEventSourceSetLocalEventsFilterDuringSuppressionState (IntPtr handle, CGEventFilterMask filter, CGEventSuppressionState state);

		/// <param name="filter">To be added.</param>
		///         <param name="state">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public void SetLocalEventsFilterDuringSuppressionState (CGEventFilterMask filter, CGEventSuppressionState state)
		{
			CGEventSourceSetLocalEventsFilterDuringSuppressionState (Handle, filter, state);
		}

#if !XAMCORE_5_0
		[Obsolete ("Use 'SetLocalEventsFilterDuringSuppressionState' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		public void SetLocalEventsFilterDuringSupressionState (CGEventFilterMask filter, CGEventSuppressionState state) => SetLocalEventsFilterDuringSuppressionState (filter, state);
#endif

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static CGEventFilterMask CGEventSourceGetLocalEventsFilterDuringSuppressionState (IntPtr handle, CGEventSuppressionState state);

		/// <param name="state">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public CGEventFilterMask GetLocalEventsFilterDuringSuppressionState (CGEventSuppressionState state)
		{
			return CGEventSourceGetLocalEventsFilterDuringSuppressionState (Handle, state);
		}

#if !XAMCORE_5_0
		[Obsolete ("Use 'GetLocalEventsFilterDuringSuppressionState' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		public CGEventFilterMask GetLocalEventsFilterDuringSupressionState (CGEventSuppressionState state) => GetLocalEventsFilterDuringSuppressionState (state);
#endif

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static void CGEventSourceSetLocalEventsSuppressionInterval (IntPtr handle, double seconds);

		[DllImport (Constants.CoreGraphicsLibrary)]
		extern static double CGEventSourceGetLocalEventsSuppressionInterval (IntPtr handle);

		/// <summary>Gets or sets the interval during which local events are suppressed after posting an event.</summary>
		/// <value>The suppression interval, in seconds.</value>
		public double LocalEventsSuppressionInterval {
			get {
				return CGEventSourceGetLocalEventsSuppressionInterval (Handle);
			}
			set {
				CGEventSourceSetLocalEventsSuppressionInterval (Handle, value);
			}
		}

#if !XAMCORE_5_0
		/// <summary>Gets or sets the interval during which local events are suppressed after posting an event.</summary>
		/// <value>The suppression interval, in seconds.</value>
		[Obsolete ("Use 'LocalEventsSuppressionInterval' instead.")]
		[EditorBrowsable (EditorBrowsableState.Never)]
		public double LocalEventsSupressionInterval {
			get => LocalEventsSuppressionInterval;
			set => LocalEventsSuppressionInterval = value;
		}
#endif

	}
}

#endif // MONOMAC
