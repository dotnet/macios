// Let's hope that by .NET 10 we've ironed out all the bugs in the API.
// This can of course be adjusted as needed (until we've released as stable).
#if NET10_0_OR_GREATER
#define STABLE_CRYPTOTOKENKIT
#endif

using System.Diagnostics.CodeAnalysis;

using Security;

namespace CryptoTokenKit {
	/// <summary>Enumerates the errors that can occur when using a cryptographic token.</summary>
#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[Native]
	[ErrorDomain ("TKErrorDomain")]
	[MacCatalyst (13, 1)]
	public enum TKErrorCode : long {
		/// <summary>The operation isn't implemented.</summary>
		NotImplemented = -1,
		/// <summary>Communication with the token failed.</summary>
		CommunicationError = -2,
		/// <summary>The data is corrupted.</summary>
		CorruptedData = -3,
		/// <summary>The user canceled the operation.</summary>
		CanceledByUser = -4,
		/// <summary>Authentication failed.</summary>
		AuthenticationFailed = -5,
		/// <summary>The object wasn't found.</summary>
		ObjectNotFound = -6,
		/// <summary>The token wasn't found.</summary>
		TokenNotFound = -7,
		/// <summary>A parameter is invalid.</summary>
		BadParameter = -8,
		/// <summary>The operation needs authentication.</summary>
		AuthenticationNeeded = -9,
		/// <summary>The device key is no longer valid.</summary>
		InvalidatedDeviceKey = -10,
	}

	/// <summary>Enumerates the states of a smart card slot.</summary>
#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[Native]
	public enum TKSmartCardSlotState : long {
		/// <summary>The slot is no longer available.</summary>
		Missing = 0,
		/// <summary>The slot has no card.</summary>
		Empty = 1,
		/// <summary>The slot has a card, and it's being probed.</summary>
		Probing = 2,
		/// <summary>The slot has a card that doesn't respond.</summary>
		MuteCard = 3,
		/// <summary>The slot has a valid card.</summary>
		ValidCard = 4,
	}

	/// <summary>Enumerates the characters allowed in a smart card PIN.</summary>
#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[Native ("TKSmartCardPINCharset")]
	public enum TKSmartCardPinCharset : long {
		/// <summary>Digits only.</summary>
		Numeric = 0,
		/// <summary>Letters and digits.</summary>
		Alphanumeric = 1,
		/// <summary>Uppercase letters and digits.</summary>
		UpperAlphanumeric = 2,
	}

	/// <summary>Enumerates how a smart card PIN is encoded.</summary>
#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[Native ("TKSmartCardPINEncoding")]
	public enum TKSmartCardPinEncoding : long {
		/// <summary>The PIN is encoded as binary.</summary>
		Binary = 0,
		/// <summary>The PIN is encoded as ASCII characters.</summary>
		Ascii = 1,
		/// <summary>The PIN is encoded as binary-coded decimal (BCD).</summary>
		Bcd = 2,
	}

	/// <summary>Enumerates how a smart card PIN is justified within its field.</summary>
#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[Native ("TKSmartCardPINJustification")]
	public enum TKSmartCardPinJustification : long {
		/// <summary>The PIN is aligned to the left.</summary>
		Left = 0,
		/// <summary>The PIN is aligned to the right.</summary>
		Right = 1,
	}

	/// <summary>Enumerates the ways entering a smart card PIN can complete.</summary>
#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[Flags]
	[MacCatalyst (13, 1)]
	[Native ("TKSmartCardPINCompletion")]
	public enum TKSmartCardPinCompletion : ulong {
		/// <summary>The PIN is complete when it reaches the maximum length.</summary>
		MaxLength = (1uL << 0),
		/// <summary>The PIN is complete when the user presses a key to confirm it.</summary>
		Key = (1uL << 1),
		/// <summary>The PIN is complete when the entry times out.</summary>
		Timeout = (1uL << 2),
	}

	/// <summary>Enumerates which PINs the user must enter to confirm a PIN change.</summary>
#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[Flags]
	[MacCatalyst (13, 1)]
	[Native ("TKSmartCardPINConfirmation")]
	public enum TKSmartCardPinConfirmation : ulong {
		/// <summary>No confirmation.</summary>
		None = 0x0,
		/// <summary>The user must confirm the new PIN.</summary>
		New = (1uL << 0),
		/// <summary>The user must enter the current PIN.</summary>
		Current = (1uL << 1),
	}

	/// <summary>Enumerates the communication protocols of a smart card.</summary>
#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[Flags]
	[MacCatalyst (13, 1)]
	[Native]
	public enum TKSmartCardProtocol : ulong {
		/// <summary>No protocol.</summary>
		None = 0x0,
		/// <summary>The T=0 protocol.</summary>
		T0 = (1uL << 0),
		/// <summary>The T=1 protocol.</summary>
		T1 = (1uL << 1),
		/// <summary>The T=15 protocol.</summary>
		T15 = (1uL << 15),
		/// <summary>Any protocol.</summary>
		Any = (1uL << 16) - 0x1,
	}

	/// <summary>Enumerates the operations of a token.</summary>
#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[Native]
	public enum TKTokenOperation : long {
		/// <summary>No operation.</summary>
		None = 0,
		/// <summary>Reading data.</summary>
		ReadData = 1,
		/// <summary>Signing data.</summary>
		SignData = 2,
		/// <summary>Decrypting data.</summary>
		DecryptData = 3,
		/// <summary>Performing a key exchange.</summary>
		PerformKeyExchange = 4,
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[Protocol]
	interface TKSmartCardTokenDriverDelegate : TKTokenDriverDelegate {
		[Abstract]
		[Export ("tokenDriver:createTokenForSmartCard:AID:error:")]
		[return: NullAllowed]
		TKSmartCardToken CreateToken (TKSmartCardTokenDriver driver, TKSmartCard smartCard, [NullAllowed] NSData aid, [NullAllowed] out NSError error);
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	interface ITKSmartCardTokenDriverDelegate { }

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[Protocol]
	interface TKSmartCardUserInteractionDelegate {
		[Export ("characterEnteredInUserInteraction:")]
		void CharacterEntered (TKSmartCardUserInteraction interaction);

		[Export ("correctionKeyPressedInUserInteraction:")]
		void CorrectionKeyPressed (TKSmartCardUserInteraction interaction);

		[Export ("validationKeyPressedInUserInteraction:")]
		void ValidationKeyPressed (TKSmartCardUserInteraction interaction);

		[Export ("invalidCharacterEnteredInUserInteraction:")]
		void InvalidCharacterEntered (TKSmartCardUserInteraction interaction);

		[Export ("oldPINRequestedInUserInteraction:")]
		void OldPinRequested (TKSmartCardUserInteraction interaction);

		[Export ("newPINRequestedInUserInteraction:")]
		void NewPinRequested (TKSmartCardUserInteraction interaction);

		[Export ("newPINConfirmationRequestedInUserInteraction:")]
		void NewPinConfirmationRequested (TKSmartCardUserInteraction interaction);
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	interface ITKSmartCardUserInteractionDelegate { }

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[Protocol, Model]
	[BaseType (typeof (NSObject))]
	interface TKTokenDelegate {
		[Abstract]
		[Export ("token:createSessionWithError:")]
		[return: NullAllowed]
		TKTokenSession CreateSession (TKToken token, [NullAllowed] out NSError error);

		[Export ("token:terminateSession:")]
		void TerminateSession (TKToken token, TKTokenSession session);
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	interface ITKTokenDelegate { }

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[Protocol, Model]
	[BaseType (typeof (NSObject))]
	interface TKTokenDriverDelegate {
		[TV (14, 0), iOS (14, 0)]
		[Export ("tokenDriver:tokenForConfiguration:error:")]
		[return: NullAllowed]
		TKToken GetToken (TKTokenDriver driver, TKTokenConfiguration configuration, [NullAllowed] out NSError error);

		[Export ("tokenDriver:terminateToken:")]
		void TerminateToken (TKTokenDriver driver, TKToken token);
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	interface ITKTokenDriverDelegate { }

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[Protocol, Model]
	[BaseType (typeof (NSObject))]
	interface TKTokenSessionDelegate {
		[Export ("tokenSession:beginAuthForOperation:constraint:error:")]
		[return: NullAllowed]
		TKTokenAuthOperation BeginAuthentication (TKTokenSession session, TKTokenOperation operation, NSObject constraint, [NullAllowed] out NSError error);

		[Export ("tokenSession:supportsOperation:usingKey:algorithm:")]
		bool SupportsOperation (TKTokenSession session, TKTokenOperation operation, NSObject keyObjectId, TKTokenKeyAlgorithm algorithm);

		[Export ("tokenSession:signData:usingKey:algorithm:error:")]
		[return: NullAllowed]
		NSData SignData (TKTokenSession session, NSData dataToSign, NSObject keyObjectId, TKTokenKeyAlgorithm algorithm, [NullAllowed] out NSError error);

		[Export ("tokenSession:decryptData:usingKey:algorithm:error:")]
		[return: NullAllowed]
		NSData DecryptData (TKTokenSession session, NSData ciphertext, NSObject keyObjectId, TKTokenKeyAlgorithm algorithm, [NullAllowed] out NSError error);

		[Export ("tokenSession:performKeyExchangeWithPublicKey:usingKey:algorithm:parameters:error:")]
		[return: NullAllowed]
		NSData PerformKeyExchange (TKTokenSession session, NSData otherPartyPublicKeyData, NSObject objectId, TKTokenKeyAlgorithm algorithm, TKTokenKeyExchangeParameters parameters, [NullAllowed] out NSError error);
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	interface ITKTokenSessionDelegate { }

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (TKTlvRecord), Name = "TKBERTLVRecord")]
	interface TKBerTlvRecord {
		[Static]
		[Export ("dataForTag:")]
		NSData GetData (ulong tag);

		[Export ("initWithTag:value:")]
		NativeHandle Constructor (ulong tag, NSData value);

		[Export ("initWithTag:records:")]
		NativeHandle Constructor (ulong tag, TKTlvRecord [] records);
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (TKTlvRecord), Name = "TKCompactTLVRecord")]
	interface TKCompactTlvRecord {
		[Export ("initWithTag:value:")]
		NativeHandle Constructor (byte tag, NSData value);
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (TKTlvRecord), Name = "TKSimpleTLVRecord")]
	interface TKSimpleTlvRecord {
		[Export ("initWithTag:value:")]
		NativeHandle Constructor (byte tag, NSData value);
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	delegate void TKSmartCardSendCallback ([NullAllowed] NSData replyData, ushort sq, [NullAllowed] NSError error);

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	delegate bool TKSmartCardExecuteCallback ([NullAllowed] out NSError error);

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject))]
	interface TKSmartCard {
		[Export ("slot")]
		TKSmartCardSlot Slot { get; }

		[Export ("valid")]
		bool Valid { get; }

		[Export ("allowedProtocols", ArgumentSemantic.Assign)]
		TKSmartCardProtocol AllowedProtocols { get; set; }

		[Export ("currentProtocol")]
		TKSmartCardProtocol CurrentProtocol { get; }

		[Export ("sensitive")]
		bool Sensitive { get; set; }

		[NullAllowed, Export ("context", ArgumentSemantic.Assign)]
		NSObject Context { get; set; }

		[Export ("beginSessionWithReply:")]
		[Async]
		void BeginSession (Action<bool, NSError> reply);

		[Export ("transmitRequest:reply:")]
		[Async]
		void TransmitRequest (NSData request, Action<NSData, NSError> reply);

		[Export ("endSession")]
		void EndSession ();

		[Export ("userInteractionForSecurePINVerificationWithPINFormat:APDU:PINByteOffset:")]
		[return: NullAllowed]
		TKSmartCardUserInteractionForSecurePinVerification CreateUserInteractionForSecurePinVerification (TKSmartCardPinFormat pinFormat, NSData apdu, nint pinByteOffset);

		[Export ("userInteractionForSecurePINChangeWithPINFormat:APDU:currentPINByteOffset:newPINByteOffset:")]
		[return: NullAllowed]
		TKSmartCardUserInteractionForSecurePinChange CreateUserInteractionForSecurePinChange (TKSmartCardPinFormat pinFormat, NSData apdu, nint currentPinByteOffset, nint newPinByteOffset);

		// This is from the APDULevelTransmit category
		[Export ("cla")]
		byte Cla { get; set; }

		[Export ("useExtendedLength")]
		bool UseExtendedLength { get; set; }

		[Export ("useCommandChaining")]
		bool UseCommandChaining { get; set; }

		[Export ("sendIns:p1:p2:data:le:reply:")]
		void Send (byte ins, byte p1, byte p2, [NullAllowed] NSData requestData, [NullAllowed] NSNumber le, TKSmartCardSendCallback reply);

		[Export ("inSessionWithError:executeBlock:")]
		bool ExecuteBlock ([NullAllowed] out NSError error, TKSmartCardExecuteCallback block);

		[Export ("sendIns:p1:p2:data:le:sw:error:")]
		[return: NullAllowed]
		NSData Send (byte ins, byte p1, byte p2, [NullAllowed] NSData requestData, [NullAllowed] NSNumber le, out ushort sw, [NullAllowed] out NSError error);
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject), Name = "TKSmartCardATR")]
	[DisableDefaultCtor]
	interface TKSmartCardAtr {
		[Export ("initWithBytes:")]
		NativeHandle Constructor (NSData bytes);

		[Export ("initWithSource:")]
		NativeHandle Constructor (Func<int> source);

		[Export ("bytes")]
		NSData Bytes { get; }

		[Export ("protocols")]
		[BindAs (typeof (TKSmartCardProtocol []))]
		NSNumber [] Protocols { get; }

		// -(TKSmartCardATRInterfaceGroup * _Nullable)interfaceGroupAtIndex:(NSInteger)index;
		[Export ("interfaceGroupAtIndex:")]
		[return: NullAllowed]
		TKSmartCardAtrInterfaceGroup GetInterfaceGroup (nint index);

		[Export ("interfaceGroupForProtocol:")]
		[return: NullAllowed]
		TKSmartCardAtrInterfaceGroup GetInterfaceGroup (TKSmartCardProtocol protocol);

		[Export ("historicalBytes")]
		NSData HistoricalBytes { get; }

		[Export ("historicalRecords")]
		[NullAllowed]
		TKCompactTlvRecord [] HistoricalRecords { get; }
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject), Name = "TKSmartCardATRInterfaceGroup")]
	interface TKSmartCardAtrInterfaceGroup {
		[NullAllowed, Export ("TA")]
		NSNumber TA { get; }

		// not clear from the documentation if we can BindAs this to something or not
		[NullAllowed, Export ("TB")]
		NSNumber TB { get; }

		// not clear from the documentation if we can BindAs this to something or not
		[NullAllowed, Export ("TC")]
		NSNumber TC { get; }

		// not clear from the documentation if we can BindAs this to something or not
		[NullAllowed, Export ("protocol")]
		NSNumber Protocol { get; }
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TKTokenSession {
		[Export ("initWithToken:")]
		[DesignatedInitializer]
		NativeHandle Constructor (TKToken token);

		[Export ("token")]
		TKToken Token { get; }

		[Wrap ("WeakDelegate")]
		[NullAllowed]
		ITKTokenSessionDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject), Name = "TKSmartCardPINFormat")]
	interface TKSmartCardPinFormat {
		[Export ("charset", ArgumentSemantic.Assign)]
		TKSmartCardPinCharset Charset { get; set; }

		[Export ("encoding", ArgumentSemantic.Assign)]
		TKSmartCardPinEncoding Encoding { get; set; }

		[Export ("minPINLength")]
		nint MinPinLength { get; set; }

		[Export ("maxPINLength")]
		nint MaxPinLength { get; set; }

		[Export ("PINBlockByteLength")]
		nint PinBlockByteLength { get; set; }

		[Export ("PINJustification", ArgumentSemantic.Assign)]
		TKSmartCardPinJustification PinJustification { get; set; }

		[Export ("PINBitOffset")]
		nint PinBitOffset { get; set; }

		[Export ("PINLengthBitOffset")]
		nint PinLengthBitOffset { get; set; }

		[Export ("PINLengthBitSize")]
		nint PinLengthBitSize { get; set; }
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject))]
	interface TKSmartCardSlot {
		[Export ("state")]
		TKSmartCardSlotState State { get; }

		[NullAllowed, Export ("ATR")]
		TKSmartCardAtr Atr { get; }

		[Export ("name")]
		string Name { get; }

		[Export ("maxInputLength")]
		nint MaxInputLength { get; }

		[Export ("maxOutputLength")]
		nint MaxOutputLength { get; }

		[return: NullAllowed]
		[Export ("makeSmartCard")]
		TKSmartCard MakeSmartCard ();
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	delegate void TKGetSlotCallback ([NullAllowed] TKSmartCardSlot slot);

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	delegate void TKCreateNfcSlotCallback ([NullAllowed] TKSmartCardSlotNFCSession session, [NullAllowed] NSError error);

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TKSmartCardSlotManager {
		[Static]
		[NullAllowed, Export ("defaultManager")]
		TKSmartCardSlotManager DefaultManager { get; }

		[Export ("slotNames")]
		string [] SlotNames { get; }

		[Export ("getSlotWithName:reply:")]
		[Async]
		void GetSlot (string name, TKGetSlotCallback reply);

		[Export ("slotNamed:")]
		[return: NullAllowed]
		TKSmartCardSlot GetSlot (string name);

		[iOS (26, 0), MacCatalyst (26, 0), NoMac, NoTV]
		[Export ("isNFCSupported")]
		bool IsNfcSupported { get; }

		[iOS (26, 0), NoMac, NoMacCatalyst, NoTV]
		[Async (XmlDocs = """
			<param name="message">The message to display in the system-presented NFC UI.</param>
			<summary>Creates an NFC smart card slot asynchronously, displaying a message in the system-presented NFC UI.</summary>
			<returns>
			          <para class="improve-task-t-return-type-description">A task that represents the asynchronous CreateNfcSlot operation.  The value of the TResult parameter is of type System.Action&lt;CryptoTokenKit.TKSmartCardSlotNFCSession,Foundation.NSError&gt;.</para>
			        </returns>
			""")]
		[Export ("createNFCSlotWithMessage:completion:")]
		void CreateNfcSlot ([NullAllowed] string message, TKCreateNfcSlotCallback completion);
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (TKToken))]
	interface TKSmartCardToken {
		[Export ("initWithSmartCard:AID:instanceID:tokenDriver:")]
		[DesignatedInitializer]
		NativeHandle Constructor (TKSmartCard smartCard, [NullAllowed] NSData aid, string instanceId, TKSmartCardTokenDriver tokenDriver);

		[NullAllowed, Export ("AID")]
		NSData Aid { get; }
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (TKTokenDriver))]
	interface TKSmartCardTokenDriver {
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (TKTokenSession))]
	interface TKSmartCardTokenSession {
		// Re-implemented from base class.
		[Export ("initWithToken:")]
		[DesignatedInitializer]
		NativeHandle Constructor (TKToken token);

		[Deprecated (PlatformName.iOS, 26, 0, "Use 'GetSmartCard' instead.")]
		[Deprecated (PlatformName.MacOSX, 26, 0, "Use 'GetSmartCard' instead.")]
		[Deprecated (PlatformName.TvOS, 26, 0, "Use 'GetSmartCard' instead.")]
		[Deprecated (PlatformName.MacCatalyst, 26, 0, "Use 'GetSmartCard' instead.")]
		[Export ("smartCard")]
		TKSmartCard SmartCard { get; }

		[iOS (26, 0), Mac (26, 0), TV (26, 0), MacCatalyst (26, 0)]
		[Export ("getSmartCardWithError:")]
		[return: NullAllowed]
		TKSmartCard GetSmartCard ([NullAllowed] out NSError error);
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[iOS (26, 0), MacCatalyst (26, 0), NoMac, NoTV]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TKSmartCardSlotNFCSession {
		[NullAllowed, Export ("slotName")]
		string SlotName { get; }

		[Export ("updateWithMessage:error:")]
		bool Update (string message, [NullAllowed] out NSError error);

		[Export ("endSession")]
		void EndSession ();
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[iOS (26, 0), MacCatalyst (26, 0), NoMac, NoTV]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TKSmartCardTokenRegistrationManager {
		[Static]
		[Export ("defaultManager")]
		TKSmartCardTokenRegistrationManager DefaultManager { get; }

		[Export ("registeredSmartCardTokens")]
		string [] RegisteredSmartCardTokens { get; }

		[Export ("registerSmartCardWithTokenID:promptMessage:error:")]
		bool RegisterSmartCard (string tokenId, string promptMessage, [NullAllowed] out NSError error);

		[Export ("unregisterSmartCardWithTokenID:error:")]
		bool UnregisterSmartCard (string tokenId, [NullAllowed] out NSError error);
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject))]
	interface TKSmartCardUserInteraction {
		[Wrap ("WeakDelegate")]
		[NullAllowed]
		ITKSmartCardUserInteractionDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		/// <summary>Gets or sets the initial timeout.</summary>
		/// <value>The initial timeout, in seconds.</value>
		[Export ("initialTimeout")]
		double InitialTimeout { get; set; }

		/// <summary>Gets or sets the interaction timeout.</summary>
		/// <value>The interaction timeout, in seconds.</value>
		[Export ("interactionTimeout")]
		double InteractionTimeout { get; set; }

		[Export ("runWithReply:")]
		[Async]
		void Run (Action<bool, NSError> reply);

		[Export ("cancel")]
		bool Cancel ();
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (TKSmartCardUserInteraction), Name = "TKSmartCardUserInteractionForPINOperation")]
	interface TKSmartCardUserInteractionForPinOperation {
		[Export ("PINCompletion", ArgumentSemantic.Assign)]
		TKSmartCardPinCompletion PinCompletion { get; set; }

		// not clear from the documentation if we can BindAs this to something or not
		[NullAllowed, Export ("PINMessageIndices", ArgumentSemantic.Assign)]
		NSNumber [] PinMessageIndices { get; set; }

		[NullAllowed, Export ("locale", ArgumentSemantic.Assign)]
		NSLocale Locale { get; set; }

		[Export ("resultSW")]
		ushort ResultSW { get; set; }

		[NullAllowed, Export ("resultData", ArgumentSemantic.Assign)]
		NSData ResultData { get; set; }
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (TKSmartCardUserInteractionForPinOperation), Name = "TKSmartCardUserInteractionForSecurePINChange")]
	interface TKSmartCardUserInteractionForSecurePinChange {
		[Export ("PINConfirmation", ArgumentSemantic.Assign)]
		TKSmartCardPinConfirmation PinConfirmation { get; set; }
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (TKSmartCardUserInteractionForPinOperation), Name = "TKSmartCardUserInteractionForSecurePINVerification")]
	interface TKSmartCardUserInteractionForSecurePinVerification {
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject), Name = "TKTLVRecord")]
	[DisableDefaultCtor]
	interface TKTlvRecord {
		[Export ("tag")]
		ulong Tag { get; }

		[Export ("value")]
		NSData Value { get; }

		[Export ("data")]
		NSData Data { get; }

		[Static]
		[Export ("recordFromData:")]
		[return: NullAllowed]
		TKTlvRecord CreateRecord (NSData data);

		[Static]
		[Export ("sequenceOfRecordsFromData:")]
		[return: NullAllowed]
		TKTlvRecord [] CreateSequenceOfRecords (NSData data);
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TKToken {
		[Export ("initWithTokenDriver:instanceID:")]
		[DesignatedInitializer]
		NativeHandle Constructor (TKTokenDriver tokenDriver, string instanceId);

		[Export ("tokenDriver")]
		TKTokenDriver TokenDriver { get; }

		[Wrap ("WeakDelegate")]
		[NullAllowed]
		ITKTokenDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		[iOS (14, 0), MacCatalyst (14, 0), TV (14, 0)]
		[Export ("configuration")]
		TKTokenConfiguration Configuration { get; }

		[NullAllowed, Export ("keychainContents")]
		TKTokenKeychainContents KeychainContents { get; }
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject))]
	interface TKTokenAuthOperation : NSSecureCoding {
		[Export ("finishWithError:")]
		bool Finish ([NullAllowed] out NSError error);
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[iOS (14, 0), MacCatalyst (14, 0), TV (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TKTokenConfiguration {
		[Export ("instanceID")]
		string InstanceId { get; }

		[NullAllowed, Export ("configurationData", ArgumentSemantic.Copy)]
		NSData ConfigurationData { get; set; }

		[Export ("keychainItems", ArgumentSemantic.Copy)]
		TKTokenKeychainItem [] KeychainItems { get; set; }

		[Export ("keyForObjectID:error:")]
		[return: NullAllowed]
		TKTokenKeychainKey GetKey (NSObject objectId, [NullAllowed] out NSError error);

		[Export ("certificateForObjectID:error:")]
		[return: NullAllowed]
		TKTokenKeychainCertificate GetCertificate (NSObject objectId, [NullAllowed] out NSError error);
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject))]
	interface TKTokenDriver {
		[Wrap ("WeakDelegate")]
		[NullAllowed]
		ITKTokenDriverDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[iOS (14, 0), MacCatalyst (14, 0), TV (14, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TKTokenDriverConfiguration {
		[Static]
		[Export ("driverConfigurations")]
		NSDictionary<NSString, TKTokenDriverConfiguration> DriverConfigurations { get; }

		[Export ("classID")]
		string ClassId { get; }

		[Export ("tokenConfigurations", ArgumentSemantic.Copy)]
		NSDictionary<NSString, TKTokenConfiguration> TokenConfigurations { get; }

		[Export ("addTokenConfigurationForTokenInstanceID:")]
		TKTokenConfiguration AddTokenConfiguration (string instanceId);

		[Export ("removeTokenConfigurationForTokenInstanceID:")]
		void RemoveTokenConfiguration (string instanceId);
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TKTokenKeyAlgorithm {
		[Export ("isAlgorithm:")]
		bool IsAlgorithm ([BindAs (typeof (SecKeyAlgorithm))] NSString algorithm);

		[Export ("supportsAlgorithm:")]
		bool SupportsAlgorithm ([BindAs (typeof (SecKeyAlgorithm))] NSString algorithm);
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (TKTokenKeychainItem))]
	interface TKTokenKeychainCertificate {
		[Export ("initWithCertificate:objectID:")]
		[DesignatedInitializer]
		NativeHandle Constructor ([BindAs (typeof (SecKeyAlgorithm))] NSString certificateRef, NSObject objectId);

		[Export ("data", ArgumentSemantic.Copy)]
		NSData Data { get; }
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TKTokenKeychainContents {
		[Export ("fillWithItems:")]
		void Fill (TKTokenKeychainItem [] items);

		[Export ("items", ArgumentSemantic.Copy)]
		TKTokenKeychainItem [] Items { get; }

		[Export ("keyForObjectID:error:")]
		[return: NullAllowed]
		TKTokenKeychainKey GetKey (NSObject objectId, [NullAllowed] out NSError error);

		[Export ("certificateForObjectID:error:")]
		[return: NullAllowed]
		TKTokenKeychainCertificate GetCertificate (NSObject objectId, [NullAllowed] out NSError error);
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TKTokenKeychainItem {
		[Export ("initWithObjectID:")]
		[DesignatedInitializer]
		NativeHandle Constructor (NSObject objectId);

		[Export ("objectID", ArgumentSemantic.Copy)]
		NSObject ObjectId { get; }

		[NullAllowed, Export ("label")]
		string Label { get; set; }

		[NullAllowed, Export ("constraints", ArgumentSemantic.Copy)]
		NSDictionary<NSNumber, NSObject> Constraints { get; set; }
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (TKTokenKeychainItem))]
	interface TKTokenKeychainKey {
		[Export ("initWithCertificate:objectID:")]
		[DesignatedInitializer]
		NativeHandle Constructor (IntPtr certificate, NSObject objectId);

		[Export ("keyType")]
		string KeyType { get; set; }

		[NullAllowed, Export ("applicationTag", ArgumentSemantic.Copy)]
		NSData ApplicationTag { get; set; }

		[Export ("keySizeInBits")]
		nint KeySizeInBits { get; set; }

		[NullAllowed, Export ("publicKeyData", ArgumentSemantic.Copy)]
		NSData PublicKeyData { get; set; }

		[NullAllowed, Export ("publicKeyHash", ArgumentSemantic.Copy)]
		NSData PublicKeyHash { get; set; }

		[Export ("canDecrypt")]
		bool CanDecrypt { get; set; }

		[Export ("canSign")]
		bool CanSign { get; set; }

		[Export ("canPerformKeyExchange")]
		bool CanPerformKeyExchange { get; set; }

		[Export ("suitableForLogin")]
		bool SuitableForLogin { [Bind ("isSuitableForLogin")] get; set; }
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject))]
	interface TKTokenKeyExchangeParameters {
		[Export ("requestedSize")]
		nint RequestedSize { get; }

		[NullAllowed, Export ("sharedInfo", ArgumentSemantic.Copy)]
		NSData SharedInfo { get; }
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (TKTokenAuthOperation))]
	interface TKTokenPasswordAuthOperation {
		[NullAllowed, Export ("password")]
		string Password { get; set; }
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (TKTokenAuthOperation), Name = "TKTokenSmartCardPINAuthOperation")]
	interface TKTokenSmartCardPinAuthOperation {
		[Export ("PINFormat", ArgumentSemantic.Assign)]
		TKSmartCardPinFormat PinFormat { get; set; }

		[NullAllowed, Export ("APDUTemplate", ArgumentSemantic.Copy)]
		NSData ApduTemplate { get; set; }

		[Export ("PINByteOffset")]
		nint PinByteOffset { get; set; }

		[NullAllowed, Export ("smartCard", ArgumentSemantic.Assign)]
		TKSmartCard SmartCard { get; set; }

		[NullAllowed, Export ("PIN")]
		string Pin { get; set; }
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[MacCatalyst (13, 1)]
	[BaseType (typeof (NSObject))]
	interface TKTokenWatcher {
		[Export ("tokenIDs")]
		string [] TokenIds { get; }

		// -(instancetype _Nonnull)initWithInsertionHandler:(void (^ _Nonnull)(NSString * _Nonnull))insertionHandler __attribute__((availability(macos, introduced=10.12, deprecated=10.13))) __attribute__((availability(ios, introduced=10.0, deprecated=11.0)));
		[Deprecated (PlatformName.MacOSX, 10, 13, "Use the default constructor followed by a call to the 'SetInsertionHandler' method.")]
		[Deprecated (PlatformName.iOS, 11, 0, "Use the default constructor followed by a call to the 'SetInsertionHandler' method.")]
		[Deprecated (PlatformName.TvOS, 11, 0, "Use the default constructor followed by a call to the 'SetInsertionHandler' method.")]
		[Deprecated (PlatformName.MacCatalyst, 13, 1, "Use the default constructor followed by a call to the 'SetInsertionHandler' method.")]
		[Export ("initWithInsertionHandler:")]
		NativeHandle Constructor (Action<NSString> insertionHandler);

		[MacCatalyst (13, 1)]
		[Export ("setInsertionHandler:")]
		void SetInsertionHandler (Action<NSString> insertionHandler);

		[Export ("addRemovalHandler:forTokenID:")]
		void AddRemovalHandler (Action<NSString> removalHandler, string tokenId);

		[iOS (15, 0), MacCatalyst (15, 0), TV (15, 0)]
		[Export ("tokenInfoForTokenID:")]
		[return: NullAllowed]
		TKTokenWatcherTokenInfo GetTokenInfo (string tokenId);
	}

#if !STABLE_CRYPTOTOKENKIT
	[Experimental ("APL0001")]
#endif
	[iOS (15, 0), MacCatalyst (15, 0), TV (15, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface TKTokenWatcherTokenInfo {
		[Export ("tokenID")]
		string TokenId { get; }

		[NullAllowed, Export ("slotName")]
		string SlotName { get; }

		[NullAllowed, Export ("driverName")]
		string DriverName { get; }
	}

}
