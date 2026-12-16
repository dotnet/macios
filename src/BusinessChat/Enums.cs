
#nullable enable

namespace BusinessChat {

	/// <summary>Enumerates the visual styles of a <see cref="BusinessChat.BCChatButton" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum BCChatButtonStyle : long {
		/// <summary>A light-themed chat button.</summary>
		Light = 0,
		/// <summary>A dark-themed chat button.</summary>
		Dark,
	}

	/// <summary>Enumerates the custom parameters that can be passed when opening a Business Chat transcript.</summary>
	[Deprecated (PlatformName.MacOSX, 13, 1)]
	[Deprecated (PlatformName.iOS, 16, 2)]
	[MacCatalyst (13, 1)]
	[Deprecated (PlatformName.MacCatalyst, 16, 2)]
	public enum BCParameterName {

		/// <summary>Identifies the product, service, account, or other context the customer was looking at when they started the chat.</summary>
		[Field ("BCParameterNameIntent")]
		Intent,

		/// <summary>Helps the business route the message to the right group of support agents.</summary>
		[Field ("BCParameterNameGroup")]
		Group,

		/// <summary>A predefined message that the customer can send to start the chat.</summary>
		[Field ("BCParameterNameBody")]
		Body,
	}
}
