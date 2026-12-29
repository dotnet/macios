//
// NSAppleEventDescriptor.cs
//
// Copyright 2015 Xamarin Inc

#if MONOMAC

using AppKit;

namespace Foundation {
	/// <summary>Specifies the kind of empty Apple event descriptor to create.</summary>
	public enum NSAppleEventDescriptorType {
		/// <summary>An empty record descriptor.</summary>
		Record,
		/// <summary>An empty list descriptor.</summary>
		List,
	}

	public partial class NSAppleEventDescriptor {
		/// <param name="type">To be added.</param>
		///         <summary>To be added.</summary>
		///         <remarks>To be added.</remarks>
		public NSAppleEventDescriptor (NSAppleEventDescriptorType type)
		{
			switch (type) {
			case NSAppleEventDescriptorType.List:
				InitializeHandle (_InitListDescriptor (), "listDescriptor");
				break;
			case NSAppleEventDescriptorType.Record:
				InitializeHandle (_InitRecordDescriptor (), "recordDescriptor");
				break;
			default:
				throw new ArgumentOutOfRangeException ("type");
			}
		}
	}
}

#endif // MONOMAC
