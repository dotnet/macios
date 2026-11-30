//
// NSTextField.cs: Support for the NSTextField class
//

#if !__MACCATALYST__

#nullable enable

namespace AppKit {

	public partial class NSTextField {
		/// <summary>Gets or sets the text field cell associated with this control.</summary>
		/// <value>The <see cref="NSTextFieldCell" /> used by this control.</value>
		/// <remarks>
		///   <para>This property is obsolete. Use the properties and methods on <see cref="NSTextField" /> directly instead.</para>
		/// </remarks>
		[SupportedOSPlatform ("macos")]
		[UnsupportedOSPlatform ("maccatalyst")]
		[ObsoletedOSPlatform ("macos10.10")]
		public new NSTextFieldCell Cell {
			get { return (NSTextFieldCell) base.Cell; }
			set { base.Cell = value; }
		}
	}
}
#endif // !__MACCATALYST__
