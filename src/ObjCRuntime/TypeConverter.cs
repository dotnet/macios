// Copyright 2011, 2012 Xamarin Inc
using System.Text;
using System.Reflection;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

#nullable enable

namespace ObjCRuntime {

	/// <summary>Converts Objective-C type encodings to managed types and vice versa.</summary>
	/// <remarks>
	/// <para>This class provides a way to convert Objective-C encoded type strings to .NET types and vice versa.</para>
	/// <para>The full details about type encodings are available <see href="https://developer.apple.com/library/archive/documentation/Cocoa/Conceptual/ObjCRuntimeGuide/Articles/ocrtTypeEncodings.html">here</see>.</para>
	/// </remarks>
	public static class TypeConverter {
#if !COREBUILD
		/*
		 * Converts Obj-C type encodings to managed types
		 * This list is not exhaustive.  If you come across a missing type see:
		 *
		 * http://developer.apple.com/documentation/DeveloperTools/gcc-4.0.1/gcc/Type-encoding.html
		 */
		/// <summary>Converts the specified Objective-C type encoding into the corresponding managed <see cref="Type"/>.</summary>
		/// <param name="type">The Objective-C type encoding.</param>
		/// <returns>The managed <see cref="Type"/>.</returns>
		/// <remarks>
		/// <para>For example, <c>TypeConverter.ToManaged ("@")</c> returns <c>typeof (IntPtr)</c>.</para>
		/// </remarks>
		[BindingImpl (BindingImplOptions.Optimizable)] // To inline the Runtime.DynamicRegistrationSupported code if possible.
		[RequiresUnreferencedCode ("Converting struct encodings requires types that may have been removed by the trimmer.")]
		public static Type ToManaged (string type)
		{
			type = ThrowHelper.ThrowIfNull (type);
			if (type.Length == 0)
				ThrowHelper.ThrowArgumentException (nameof (type), "The type encoding must not be empty.");

			if (!Runtime.DynamicRegistrationSupported) // The call to Runtime.GetAssemblies further below requires the dynamic registrar.
				throw ErrorHelper.CreateError (8026, "TypeConverter.ToManaged is not supported when the dynamic registrar has been linked away.");

			switch (type [0]) {
			case '@':
				return typeof (IntPtr);
			case '#':
				return typeof (IntPtr);
			case ':':
				return typeof (IntPtr);
			case 'c':
				return typeof (char);
			case 'C':
				return typeof (char);
			case 's':
				return typeof (short);
			case 'S':
				return typeof (ushort);
			case 'i':
			case 'l':
				return typeof (int);
			case 'I':
			case 'L':
				return typeof (uint);
			case 'q':
				return typeof (long);
			case 'Q':
				return typeof (ulong);
			case 'f':
				return typeof (float);
			case 'd':
				return typeof (double);
			case 'b':
				return typeof (char); // XXX: bitfield?
			case 'B':
				return typeof (bool);
			case 'v':
				return typeof (void);
			case '?':
				return typeof (IntPtr); // XXX: undef?
			case '^':
				return typeof (IntPtr);
			case '*':
				return typeof (string);
			case '%':
				return typeof (IntPtr); // XXX: Atom?
			case '[':
				throw new NotImplementedException ("arrays");
			case '(':
				throw new NotImplementedException ("unions");
			case '{': {
				string struct_name = type.Substring (1, type.IndexOf ('=') - 1);
				var assemblies = Runtime.GetAssemblies ();

				// TODO: caching? valuetype specific list of structs to walk?  speed me up
				foreach (Assembly a in assemblies)
					foreach (Type t in a.GetTypes ())
						if (t.IsValueType && !t.IsEnum && t.Name == struct_name)
							return t;

				throw new NotImplementedException ("struct marshalling: " + struct_name + " " + type);
			}
			case '!':
				throw new NotImplementedException ("vectors");
			case 'r':
				throw new NotImplementedException ("consts");
			}

			throw new Exception ("Teach me how to parse: " + type);
		}

		/*
		 * Converts managed types to Obj-C type encodings
		 * This list is not exhaustive.  If you come across a missing type see:
		 *
		 * http://developer.apple.com/documentation/DeveloperTools/gcc-4.0.1/gcc/Type-encoding.html
		 */
		/// <summary>Converts a managed <see cref="Type"/> into the corresponding Objective-C type encoding.</summary>
		/// <param name="type">The managed <see cref="Type"/>.</param>
		/// <returns>The Objective-C type encoding.</returns>
		/// <remarks>
		/// <para>For example, <c>TypeConverter.ToNative (typeof (int))</c> returns <c>"i"</c>.</para>
		/// </remarks>
		[RequiresUnreferencedCode ("Converting struct types requires fields that may have been removed by the trimmer.")]
		public static string ToNative (Type type)
		{
			type = ThrowHelper.ThrowIfNull (type);

			if (type.IsGenericParameter)
				throw new ArgumentException ("Unable to convert generic types");

			if (type.IsByRef) {
				var elementType = ThrowHelper.ThrowIfNull (type.GetElementType ());
				return "^" + ToNative (elementType);
			}
			if (type == typeof (IntPtr)) return "^v";
			if (type == typeof (byte)) return "C";
			if (type == typeof (sbyte)) return "c";
			if (type == typeof (char)) return "c";
			//			if (type == typeof (uchar)) return "C";
			if (type == typeof (short)) return "s";
			if (type == typeof (ushort)) return "S";
			if (type == typeof (int)) return "i";
			if (type == typeof (uint)) return "I";
			if (type == typeof (long)) return "q";
			if (type == typeof (ulong)) return "Q";
			if (type == typeof (float)) return "f";
			if (type == typeof (double)) return "d";
			if (type == typeof (bool)) return "c"; // map managed 'bool' to ObjC BOOL = unsigned char
			if (type == typeof (void)) return "v";
			if (type == typeof (string)) return "@"; // We handle NSString as MonoString automagicaly
			if (type == typeof (Selector)) return ":";
			if (type == typeof (Class)) return "#";
			if (type == typeof (nfloat)) return "d";
			if (type == typeof (nint)) return "q";
			if (type == typeof (nuint)) return "Q";
			if (typeof (INativeObject).IsAssignableFrom (type)) return "@";
			if (type.IsValueType && !type.IsEnum) {
				// TODO: We should cache the results of this in a temporary hash that we destroy when we're done initializing/registrations
				StringBuilder sb = new StringBuilder ();

				sb.AppendFormat ("{{{0}=", type.Name);
				foreach (FieldInfo field in type.GetFields (BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
					sb.Append (ToNative (field.FieldType));
				sb.Append ("}");

				return sb.ToString ();
			}
			if (type.IsValueType && type.IsEnum) return ToNative (Enum.GetUnderlyingType (type));
			if (type.IsArray) return "@"; // All arrays are NSArray's
			if (type.IsSubclassOf (typeof (System.Delegate))) return "^v"; // Assume that every delegate is a block
			throw new NotImplementedException ("Don't know how to marshal: " + type.ToString ());
		}
#endif // !COREBUILD
	}
}
