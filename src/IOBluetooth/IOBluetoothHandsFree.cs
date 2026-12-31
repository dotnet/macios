// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System;

using Foundation;
using ObjCRuntime;

namespace IOBluetooth {

	public partial class IOBluetoothHandsFree {
		/// <summary>Gets the value of a standard indicator.</summary>
		/// <param name="indicator">The indicator to get the value of.</param>
		/// <returns>The value of the indicator.</returns>
		public int GetIndicator (IOBluetoothHandsFreeIndicator indicator)
		{
			var name = indicator.GetConstant ();
			if (name is null)
				throw new ArgumentOutOfRangeException (nameof (indicator));
			return _GetIndicator (name);
		}

		/// <summary>Gets the value of an indicator.</summary>
		/// <param name="indicatorName">The name of the indicator to get the value of.</param>
		/// <returns>The value of the indicator.</returns>
		public int GetIndicator (string indicatorName)
		{
			ArgumentNullException.ThrowIfNull (indicatorName);
			using var name = new NSString (indicatorName);
			return _GetIndicator (name);
		}

		/// <summary>Sets the value of a standard indicator.</summary>
		/// <param name="indicator">The indicator to set the value of.</param>
		/// <param name="value">The new value, which must be within the minimum and maximum values allowed for the indicator.</param>
		public void SetIndicator (IOBluetoothHandsFreeIndicator indicator, int value)
		{
			var name = indicator.GetConstant ();
			if (name is null)
				throw new ArgumentOutOfRangeException (nameof (indicator));
			_SetIndicator (name, value);
		}

		/// <summary>Sets the value of an indicator.</summary>
		/// <param name="indicatorName">The name of the indicator to set the value of.</param>
		/// <param name="value">The new value, which must be within the minimum and maximum values allowed for the indicator.</param>
		public void SetIndicator (string indicatorName, int value)
		{
			ArgumentNullException.ThrowIfNull (indicatorName);
			using var name = new NSString (indicatorName);
			_SetIndicator (name, value);
		}
	}
}
