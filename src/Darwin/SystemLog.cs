//
// SystemLog.cs: Bindings to the asl(3) API from Apple
//
// Authors:
//  Miguel de Icaza (miguel@xamarin.com)
//
// Copyright 2012, Xamarin Inc.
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

#nullable enable

#if MONOMAC

using System.Collections.Generic;
using System.ComponentModel;

namespace Darwin {

	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	public class SystemLog : DisposableObject {
		static SystemLog? _default;

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public static SystemLog Default {
			get {
				if (_default is null)
					_default = new SystemLog ();
				return _default!;
			}
		}

		/// <summary>Options for opening an Apple System Log client.</summary>
		[Flags]
		public enum Option {
			/// <summary>Opens the client without any options.</summary>
			None = 0x0,
#if XAMCORE_5_0
			/// <summary>Also writes log messages to standard error.</summary>
			LogToStderr = 0x1,
			/// <summary>Also writes log messages to standard error.</summary>
			Stderr = LogToStderr,
			/// <summary>A legacy option that no longer has any effect.</summary>
			NoDelay = 0x2,
			/// <summary>Prevents remote changes to the client's log filter.</summary>
			NoRemote = 0x4,
#else
			/// <summary>Opens the client without any options. Use <see cref="LogToStderr" /> to also write to standard error.</summary>
			[Obsolete ("Use 'LogToStderr' instead.")]
			[EditorBrowsable (EditorBrowsableState.Never)]
			Stderr = None,
			/// <summary>A legacy option that no longer has any effect.</summary>
			NoDelay = 1,
			/// <summary>Prevents remote changes to the client's log filter.</summary>
			NoRemote = 2,
			/// <summary>Also writes log messages to standard error.</summary>
			LogToStderr = 0x8,
#endif
		}

		/// <inheritdoc />
		protected override void Dispose (bool disposing)
		{
			if (Handle != IntPtr.Zero && Owns)
				asl_close (Handle);
			base.Dispose (disposing);
		}

		[DllImport (Constants.SystemLibrary)]
		extern static void asl_close (IntPtr handle);

		[DllImport (Constants.SystemLibrary)]
		extern static IntPtr asl_open (IntPtr ident, IntPtr facility, uint options);

		static IntPtr asl_open (string ident, string facility, Option options)
		{
			if (ident is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (ident));
			if (facility is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (facility));
			using var identStr = new TransientString (ident);
			using var facilityStr = new TransientString (facility);
#if XAMCORE_5_0
			var nativeOptions = (uint) options;
#else
			// Translate the managed flags and pass through any other bits.
			var nativeOptions = unchecked ((uint) (options & ~(Option.LogToStderr | Option.NoDelay | Option.NoRemote)));
			if ((options & Option.LogToStderr) != 0)
				nativeOptions |= 0x1;
			if ((options & Option.NoDelay) != 0)
				nativeOptions |= 0x2;
			if ((options & Option.NoRemote) != 0)
				nativeOptions |= 0x4;
#endif
			return asl_open (identStr, facilityStr, nativeOptions);
		}

		SystemLog ()
			: base (IntPtr.Zero, false, false)
		{
		}

		[Preserve (Conditional = true)]
		SystemLog (NativeHandle handle, bool owns)
			: base (handle, owns)
		{
		}

		/// <summary>Opens an Apple System Log client.</summary>
		/// <param name="ident">The sender name.</param>
		/// <param name="facility">The log facility name.</param>
		/// <param name="options">The client options. The default is <see cref="Option.None" />.</param>
		/// <exception cref="ArgumentNullException"><paramref name="ident" /> or <paramref name="facility" /> is <see langword="null" />.</exception>
		public SystemLog (string ident, string facility, Option options = Option.None)
			: base (asl_open (ident, facility, options), true)
		{
		}

		[DllImport (Constants.SystemLibrary)]
		extern static IntPtr asl_open_from_file (int /* int */ fd, IntPtr ident, IntPtr facility);

		static IntPtr asl_open_from_file (int /* int */ fd, string ident, string facility)
		{
			if (ident is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (ident));
			if (facility is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (facility));
			using var identStr = new TransientString (ident);
			using var facilityStr = new TransientString (facility);
			return asl_open_from_file (fd, identStr, facilityStr);
		}

		/// <param name="fileDescriptor">To be added.</param>
		///         <param name="ident">To be added.</param>
		///         <param name="facility">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public SystemLog (int fileDescriptor, string ident, string facility)
			: base (asl_open_from_file (fileDescriptor, ident, facility), true)
		{
		}

		[DllImport (Constants.SystemLibrary)]
		extern static int asl_add_log_file (IntPtr handle, int /* int */ fd);

		[DllImport (Constants.SystemLibrary)]
		extern static int asl_remove_log_file (IntPtr handle, int /* int */ fd);

		/// <summary>Adds a file descriptor as an additional destination for log messages.</summary>
		/// <param name="descriptor">An open file descriptor to write log messages to.</param>
		/// <remarks>This method does not report native errors. Use <see cref="RemoveLogFile" /> to stop writing to the descriptor.</remarks>
		public void AddLogFile (int descriptor)
		{
			asl_add_log_file (Handle, descriptor);
		}

		/// <summary>Stops writing log messages to an additional file descriptor.</summary>
		/// <param name="descriptor">A file descriptor previously passed to <see cref="AddLogFile" />.</param>
		/// <remarks>This method does not close the descriptor or report native errors.</remarks>
		public void RemoveLogFile (int descriptor)
		{
			asl_remove_log_file (Handle, descriptor);
		}

		int LogText (Message? message, string text)
		{
			// asl_send accepts literal text without the variadic asl_log ABI or printf formatting.
			using var copy = Message.Create (Message.Kind.Message);
			if (copy is null)
				return -1;
			if (message is not null) {
				for (var i = 0; ; i++) {
					var key = message [i];
					if (key is null)
						break;
					var status = copy.SetValue (key, message [key]);
					if (status != 0)
						return status;
				}
				GC.KeepAlive (message);
			}
			var result = copy.SetValue ("Message", text);
			if (result != 0)
				return result;
			return Log (copy);
		}

		/// <summary>Logs formatted text with a message's attributes.</summary>
		/// <param name="msg">The message whose attributes to copy, or <see langword="null" /> to log without copying attributes.</param>
		/// <param name="text">A composite format string with placeholders such as <c>{0}</c>, or <see langword="null" /> to log an empty string.</param>
		/// <param name="args">The values to insert into <paramref name="text" />.</param>
		/// <returns>Zero on success, or a nonzero value if allocating, preparing, or sending the message fails.</returns>
		/// <exception cref="ArgumentNullException"><paramref name="args" /> is <see langword="null" /> and <paramref name="text" /> is not <see langword="null" />.</exception>
		/// <exception cref="FormatException"><paramref name="text" /> contains an invalid format item or refers to an argument that is not present in <paramref name="args" />.</exception>
		/// <remarks>
		///   <para>If <paramref name="msg" /> is not <see langword="null" />, its severity and other attributes are copied without changing it. The formatted text is used as the logged message text.</para>
		///   <para>Percent signs in the formatted text are logged literally, not interpreted as <c>printf</c>-style format specifiers.</para>
		/// </remarks>
		public int Log (Message msg, string text, params object [] args)
		{
			var txt = text is null ? "" : String.Format (text, args);
			return LogText (msg, txt);
		}

		/// <summary>Logs text without applying string formatting.</summary>
		/// <param name="text">The text to log. Percent signs and braces are logged literally.</param>
		/// <returns>Zero on success, or a nonzero value if allocating, preparing, or sending the message fails.</returns>
		/// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
		public int Log (string text)
		{
			if (text is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (text));

			return LogText (null, text);
		}

		[DllImport (Constants.SystemLibrary)]
		extern static int asl_send (IntPtr handle, IntPtr msgHandle);

		/// <param name="msg">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public int Log (Message msg)
		{
			if (msg is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (msg));

			int result = asl_send (Handle, msg.Handle);
			GC.KeepAlive (msg);
			return result;
		}

		[DllImport (Constants.SystemLibrary)]
		extern static int asl_set_filter (IntPtr handle, int /* int */ f);

		/// <param name="level">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public int SetFilter (int level)
		{
			return asl_set_filter (Handle, level);
		}

		[DllImport (Constants.SystemLibrary)]
		extern static IntPtr asl_search (IntPtr handle, IntPtr msg);

		[DllImport (Constants.SystemLibrary)]
		extern static IntPtr aslresponse_next (IntPtr handle);

		[DllImport (Constants.SystemLibrary)]
		extern static void aslresponse_free (IntPtr handle);

		/// <param name="msg">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public IEnumerable<Message> Search (Message msg)
		{
			if (msg is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (msg));
			// The native asl_search call is done here (and not in the iterator method below) to
			// keep 'msg' alive across the native call. If it were done in the iterator, the C#
			// compiler would hoist 'this' and 'msg' into fields of the generated state machine, and
			// the GC.KeepAlive call wouldn't reliably keep 'msg' alive across the native call.
			var search = asl_search (Handle, msg.Handle);
			GC.KeepAlive (msg);
			return EnumerateSearchResults (search);
		}

		static IEnumerable<Message> EnumerateSearchResults (IntPtr search)
		{
			IntPtr mh;

			while ((mh = aslresponse_next (search)) != IntPtr.Zero)
				yield return new Message (mh, true);

			aslresponse_free (search);
		}
	}

	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	public class Message : DisposableObject {
		/// <summary>Specifies whether to create an Apple System Log entry or a search query.</summary>
		public enum Kind {
			/// <summary>An entry containing fields to log.</summary>
			Message,
			/// <summary>A message containing conditions for a log search.</summary>
			Query,
		}

		/// <summary>Operations and modifiers for Apple System Log query conditions. Use one operation per condition with any applicable modifiers.</summary>
		[Flags]
		public enum Op {
			/// <summary>Compare strings without regard to case.</summary>
			CaseFold = 0x10,
			/// <summary>Compare the beginning of the logged value against the query value.</summary>
			Prefix = 0x20,
			/// <summary>Compare the end of the logged value against the query value.</summary>
			Suffix = 0x40,
			/// <summary>Look for the query value anywhere in the logged value.</summary>
			Substring = 0x60,
			/// <summary>Compare values as numbers rather than strings.</summary>
			Numeric = 0x80,
			/// <summary>Match the logged value against an extended regular expression. The only applicable modifier is <see cref="CaseFold" />.</summary>
			Regex = 0x100,
			/// <summary>Match if the logged value equals the query value.</summary>
			Equal = 1,
			/// <summary>Match if the logged value is greater than the query value.</summary>
			Greater = 2,
			/// <summary>Match if the logged value is greater than or equal to the query value.</summary>
			GreaterEqual = 3,
			/// <summary>Match if the logged value is less than the query value.</summary>
			Less = 4,
			/// <summary>Match if the logged value is less than or equal to the query value.</summary>
			LessEqual = 5,
			/// <summary>Match if the logged value differs from the query value.</summary>
			NotEqual = 6,
			/// <summary>Match if the key exists, regardless of its value.</summary>
			True = 7,
		}

		[Preserve (Conditional = true)]
		internal Message (NativeHandle handle, bool owns)
			: base (handle, owns)
		{
		}

		/// <param name="kind">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public Message (Kind kind)
			: base (asl_new (kind), true)
		{
		}

		internal static Message? Create (Kind kind)
		{
			var handle = asl_new (kind);
			if (handle == IntPtr.Zero)
				return null;
			return new Message (handle, true);
		}

		[DllImport (Constants.SystemLibrary)]
		extern static void asl_free (IntPtr handle);

		/// <inheritdoc />
		protected override void Dispose (bool disposing)
		{
			if (Handle != IntPtr.Zero && Owns)
				asl_free (Handle);
			base.Dispose (disposing);
		}

		[DllImport (Constants.SystemLibrary)]
		extern static IntPtr asl_new (Kind kind);

		[DllImport (Constants.SystemLibrary)]
		extern static IntPtr asl_get (IntPtr handle, IntPtr key);

		[DllImport (Constants.SystemLibrary)]
		extern static int asl_set (IntPtr handle, IntPtr key, IntPtr value);

		internal int SetValue (string key, string value)
		{
			using var keyStr = new TransientString (key);
			using var valueStr = new TransientString (value);
			var result = asl_set (Handle, keyStr, valueStr);
			GC.KeepAlive (this);
			return result;
		}

		/// <summary>Gets or sets the value of a message attribute.</summary>
		/// <value>The attribute value, or <see langword="null" /> if the attribute is absent or has no value.</value>
		/// <param name="key">The attribute name.</param>
		/// <exception cref="ArgumentNullException"><paramref name="key" /> is <see langword="null" />.</exception>
		/// <remarks>Setting a value does not report native errors. Setting <see langword="null" /> keeps the attribute but clears its value.</remarks>
		public string this [string key] {
			get {
				if (key is null)
					ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (key));
				using var keyStr = new TransientString (key);
				return Marshal.PtrToStringAuto (asl_get (Handle, keyStr))!;
			}
			set {
				if (key is null)
					ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (key));
				SetValue (key, value);
			}
		}

		[DllImport (Constants.SystemLibrary)]
		extern static int asl_unset (IntPtr handle, IntPtr key);

		/// <param name="key">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public void Remove (string key)
		{
			if (key is null)
				ObjCRuntime.ThrowHelper.ThrowArgumentNullException (nameof (key));
			using var keyStr = new TransientString (key);
			asl_unset (Handle, keyStr);
		}

		[DllImport (Constants.SystemLibrary)]
		extern static IntPtr asl_key (IntPtr handle, int /* uint32_t */ key);

		public string this [int key] {
			get {
				return Marshal.PtrToStringAuto (asl_key (Handle, key))!;
			}
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public string Time {
			get { return this ["Time"]; }
			set { this ["Time"] = value; }
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public string Host {
			get { return this ["Host"]; }
			set { this ["Host"] = value; }
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public string Sender {
			get { return this ["Sender"]; }
			set { this ["Sender"] = value; }
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public string Facility {
			get { return this ["Facility"]; }
			set { this ["Facility"] = value; }
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public string PID {
			get { return this ["PID"]; }
			set { this ["PID"] = value; }
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public string UID {
			get { return this ["UID"]; }
			set { this ["UID"] = value; }
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public string GID {
			get { return this ["GID"]; }
			set { this ["GID"] = value; }
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public string Level {
			get { return this ["Level"]; }
			set { this ["Level"] = value; }
		}

		/// <summary>To be added.</summary>
		///         <value>To be added.</value>
		///         <remarks>To be added.</remarks>
		public string Msg {
			get { return this ["Message"]; }
			set { this ["Message"] = value; }
		}

		[DllImport (Constants.SystemLibrary)]
		extern static int asl_set_query (IntPtr handle, IntPtr key, IntPtr value, int /* uint32_t */ op);

		/// <param name="key">To be added.</param>
		///         <param name="op">To be added.</param>
		///         <param name="value">To be added.</param>
		///         <summary>To be added.</summary>
		///         <returns>To be added.</returns>
		///         <remarks>To be added.</remarks>
		public bool SetQuery (string key, Op op, string value)
		{
			using var keyStr = new TransientString (key);
			using var valueStr = new TransientString (value);
			return asl_set_query (Handle, keyStr, valueStr, (int) op) == 0;
		}
	}
}

#endif
