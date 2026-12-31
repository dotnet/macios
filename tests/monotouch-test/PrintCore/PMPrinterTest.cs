// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

#if __MACOS__

using PrintCore;

namespace MonoTouchFixtures.PrintCore {
	[TestFixture]
	[Preserve (AllMembers = true)]
	public class PMPrinterTest {
		[Test]
		public void TryGetPrinterState_ConfiguredPrinter ()
		{
			var status = PMServer.CreatePrinterList (out var printers);
			Assert.That (status, Is.EqualTo (PMStatusCode.Ok), "List printers");
			if (printers is not { Length: > 0 }) {
				Assert.Ignore ("No printers are configured.");
				return;
			}

			try {
				var printer = printers [0];
				Assert.That (printer.TryGetPrinterState (out var state), Is.EqualTo (PMStatusCode.Ok), "Status");
				Assert.That (state, Is.AnyOf (PMPrinterState.Idle, PMPrinterState.Processing, PMPrinterState.Stopped), "State");
				Assert.That (printer.PrinterState, Is.AnyOf (PMPrinterState.Idle, PMPrinterState.Processing, PMPrinterState.Stopped), "Legacy property");
			} finally {
				foreach (var printer in printers)
					printer.Dispose ();
			}
		}

		[Test]
		public void TryGetPrinterState_InvalidPrinter ()
		{
			using var printer = new PMPrinter ();
			// A null native handle makes PrintCore return InvalidPrinter without needing a configured printer.
			printer.Dispose ();

			Assert.That (printer.TryGetPrinterState (out var state), Is.EqualTo (PMStatusCode.InvalidPrinter), "Status");
			Assert.That (state, Is.EqualTo (default (PMPrinterState)), "State");
			Assert.That (printer.PrinterState, Is.EqualTo (unchecked ((PMPrinterState) PMStatusCode.InvalidPrinter)), "Legacy property");
		}
	}
}
#endif
