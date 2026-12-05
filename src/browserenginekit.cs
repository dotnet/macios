
using AVFoundation;
using CoreAnimation;
using CoreGraphics;
using CoreVideo;
using UniformTypeIdentifiers;
#if MONOMAC
using AppKit;
#else
using UIKit;
#endif

#if MONOMAC
using BEDirectionalTextRange = Foundation.NSObject;
using IUIContextMenuInteractionDelegate = Foundation.NSObject;
using IUIDragSession = Foundation.NSObject;
using IUIEditMenuInteractionAnimating = Foundation.NSObject;
using UIColor = Foundation.NSObject;
using UIContextMenuConfiguration = Foundation.NSObject;
using UIContextMenuInteraction = Foundation.NSObject;
using UIDragInteraction = Foundation.NSObject;
using UIDragInteractionDelegate = Foundation.NSObject;
using UIDragItem = Foundation.NSObject;
using UIEditMenuArrowDirection = Foundation.NSObject;
using UIGestureRecognizerState = Foundation.NSObject;
using UIKey = Foundation.NSObject;
using UIScrollView = Foundation.NSObject;
using UIScrollViewDelegate = Foundation.NSObject;
using UITextGranularity = Foundation.NSObject;
using UITextLayoutDirection = Foundation.NSObject;
using UITextPlaceholder = Foundation.NSObject;
using UITextPosition = Foundation.NSObject;
using UITextRange = Foundation.NSObject;
using UITextSelectionDisplayInteraction = Foundation.NSObject;
using UITextSelectionRect = Foundation.NSObject;
using UITextStorageDirection = Foundation.NSObject;
using UIView = Foundation.NSObject;
#endif

#if MONOMAC || TVOS
using BEWebContentFilterEvaluateUrlWithMainFrameResult = Foundation.NSObject;
#endif

#if MONOMAC
using IUIInteraction = Foundation.NSObject;
using UIInteraction = Foundation.NSObjectProtocol;
using UIKeyInput = Foundation.NSObjectProtocol;
using UIResponderStandardEditActions = Foundation.NSObjectProtocol;
using UITextInputTraits = Foundation.NSObjectProtocol;
#endif

using OS_xpc_object = Foundation.NSObject;

namespace BrowserEngineKit {
	[NoTV, NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BELayerHierarchyHandle : NSSecureCoding {
		[Static]
		[Export ("handleWithXPCRepresentation:error:")]
		[return: NullAllowed]
		BELayerHierarchyHandle Create ([NullAllowed] OS_xpc_object xpcRepresentation, [NullAllowed] out NSError error);

		[Export ("createXPCRepresentation")]
		OS_xpc_object CreateXpcRepresentation ();

		[MacCatalyst (26, 0), NoTV, NoMac, iOS (26, 0)]
		[Static]
		[Export ("handleWithPort:data:error:")]
		[return: NullAllowed]
		BELayerHierarchyHandle Create (uint port, NSData data, [NullAllowed] out NSError error);

		[MacCatalyst (26, 0), NoTV, NoMac, iOS (26, 0)]
		[Export ("encodeWithBlock:")]
		void Encode (BELayerHierarchyHandleEncodeCallback callback);
	}

	delegate void BELayerHierarchyHandleEncodeCallback (uint copiedPort, NSData data);

	[NoTV, NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BELayerHierarchy {
		[Static]
		[Export ("layerHierarchyWithError:")]
		[return: NullAllowed]
		BELayerHierarchy Create ([NullAllowed] out NSError error);

		[Export ("handle", ArgumentSemantic.Strong)]
		BELayerHierarchyHandle LayerHierarchyHandle { get; }

		[Export ("layer", ArgumentSemantic.Strong), NullAllowed]
		CALayer Layer { get; set; }

		[Export ("invalidate")]
		void Invalidate ();
	}

	[NoTV, NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (UIView))]
	interface BELayerHierarchyHostingView {
		[Export ("handle", ArgumentSemantic.Strong), NullAllowed]
		BELayerHierarchyHandle LayerHierarchyHandle { get; set; }
	}

	[NoTV, NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BELayerHierarchyHostingTransactionCoordinator : NSSecureCoding {
		[Static]
		[Export ("coordinatorWithError:")]
		[return: NullAllowed]
		BELayerHierarchyHostingTransactionCoordinator Create ([NullAllowed] out NSError error);

		[Static]
		[Export ("coordinatorWithXPCRepresentation:error:")]
		[return: NullAllowed]
		BELayerHierarchyHostingTransactionCoordinator Create ([NullAllowed] OS_xpc_object xpcRepresentation, [NullAllowed] out NSError error);

		// -(xpc_object_t _Nonnull)createXPCRepresentation __attribute__((swift_name("createXPCRepresentation()")));
		[Export ("createXPCRepresentation")]
		OS_xpc_object CreateXpcRepresentation ();

		[Export ("addLayerHierarchy:")]
		void Add (BELayerHierarchy layerHierarchy);

		[Export ("addLayerHierarchyHostingView:")]
		void Add (BELayerHierarchyHostingView hostingView);

		[Export ("commit")]
		void Commit ();

		[MacCatalyst (26, 0), NoTV, NoMac, iOS (26, 0)]
		[Static]
		[Export ("coordinatorWithPort:data:error:")]
		[return: NullAllowed]
		BELayerHierarchyHostingTransactionCoordinator Create (uint port, NSData data, [NullAllowed] out NSError error);

		[MacCatalyst (26, 0), NoTV, NoMac, iOS (26, 0)]
		[Export ("encodeWithBlock:")]
		void Encode (BELayerHierarchyHostingTransactionCoordinatorEncodeCallback handler);
	}

	delegate void BELayerHierarchyHostingTransactionCoordinatorEncodeCallback (uint copiedPort, NSData data);

	[NoTV, NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (UIContextMenuConfiguration))]
	[DisableDefaultCtor]
	interface BEContextMenuConfiguration {
		[DesignatedInitializer]
		[Export ("init")]
		NativeHandle Constructor ();

		[Export ("fulfillUsingConfiguration:")]
		bool Fulfill ([NullAllowed] UIContextMenuConfiguration configuration);
	}

	delegate bool BEDragInteractionDelegateGetDragItemsCallback (UIDragItem [] items);

	[NoTV, NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (UIDragInteractionDelegate))]
	[Protocol (BackwardsCompatibleCodeGeneration = false), Model]
	interface BEDragInteractionDelegate {
		[Export ("dragInteraction:prepareDragSession:completion:")]
		void PrepareDragSession (BEDragInteraction dragInteraction, IUIDragSession session, Func<bool> completion);

		[Export ("dragInteraction:itemsForAddingToSession:forTouchAtPoint:completion:")]
		void GetDragItems (BEDragInteraction dragInteraction, IUIDragSession session, CGPoint point, BEDragInteractionDelegateGetDragItemsCallback completion);
	}

	interface IBEDragInteractionDelegate { }

	[NoTV, NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (UIDragInteraction))]
	interface BEDragInteraction {
		[Wrap ("WeakDelegate")]
		[NullAllowed]
		IBEDragInteractionDelegate Delegate { get; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; }

		[Export ("initWithDelegate:")]
		[DesignatedInitializer]
		NativeHandle Constructor (IBEDragInteractionDelegate @delegate);
	}

	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (UIScrollViewDelegate))]
	[Protocol (BackwardsCompatibleCodeGeneration = false), Model]
	interface BEScrollViewDelegate {
		[Export ("scrollView:handleScrollUpdate:completion:")]
		void HandleScrollUpdate (BEScrollView scrollView, BEScrollViewScrollUpdate scrollUpdate, Action<bool> completion);

		[Export ("parentScrollViewForScrollView:")]
		[return: NullAllowed]
		BEScrollView GetParentScrollView (BEScrollView scrollView);
	}

	interface IBEScrollViewDelegate { }

	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (UIScrollView))]
	interface BEScrollView {
		[Wrap ("WeakDelegate")]
		[NullAllowed]
		IBEScrollViewDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }
	}

	/// <summary>Enumerates the phases of a scroll update.</summary>
	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[Native]
	public enum BEScrollViewScrollUpdatePhase : long {
		/// <summary>The scrolling began.</summary>
		Began,
		/// <summary>The scrolling changed.</summary>
		Changed,
		/// <summary>The scrolling ended.</summary>
		Ended,
		/// <summary>The scrolling was cancelled.</summary>
		Cancelled,
	}

	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BEScrollViewScrollUpdate {
		/// <summary>Gets the timestamp.</summary>
		/// <value>The timestamp, in seconds.</value>
		[Export ("timestamp")]
		double Timestamp { get; }

		[Export ("phase")]
		BEScrollViewScrollUpdatePhase Phase { get; }

		[Export ("locationInView:")]
		CGPoint GetLocation ([NullAllowed] UIView view);

		[Export ("translationInView:")]
		CGPoint GetTranslation ([NullAllowed] UIView view);
	}

	delegate void BEWebContentProcessCreateCallback ([NullAllowed] BEWebContentProcess proces, [NullAllowed] NSError error);

	[NoTV, Mac (14, 3), iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BEWebContentProcess : BEExtensionProcess {
		[Static]
		[Export ("webContentProcessWithInterruptionHandler:completion:")]
		[Async]
		void Create (Action interruptionHandler, BEWebContentProcessCreateCallback completion);

		[Static]
		[Export ("webContentProcessWithBundleID:interruptionHandler:completion:")]
		[Async]
		void Create (string bundleId, Action interruptionHandler, BEWebContentProcessCreateCallback completion);

		[Export ("invalidate")]
		new void Invalidate ();

		[Export ("makeLibXPCConnectionError:")]
		[return: NullAllowed]
		new OS_xpc_object MakeLibXpcConnection ([NullAllowed] out NSError error);

		[NoMac]
		[Export ("createVisibilityPropagationInteraction")]
		IUIInteraction CreateVisibilityPropagationInteraction ();

		// Inlined from the Capability (BEWebContentProcess) category
		[Export ("grantCapability:error:")]
		[return: NullAllowed]
		IBEProcessCapabilityGrant GrantCapability (BEProcessCapability capability, [NullAllowed] out NSError error);

		// Inlined from the CapabilityInvalidationHandler (BEWebContentProcess) category
		[NoTV, NoMac, iOS (17, 6), MacCatalyst (17, 6)]
		[Export ("grantCapability:error:invalidationHandler:")]
		[return: NullAllowed]
		IBEProcessCapabilityGrant GrantCapability (BEProcessCapability capability, [NullAllowed] out NSError error, Action invalidationHandler);
	}

	delegate void BENetworkingProcessCreateCallback ([NullAllowed] BENetworkingProcess proces, [NullAllowed] NSError error);

	[NoTV, Mac (14, 3), iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BENetworkingProcess : BEExtensionProcess {
		[Static]
		[Export ("networkProcessWithInterruptionHandler:completion:")]
		[Async]
		void Create (Action interruptionHandler, BENetworkingProcessCreateCallback completion);

		[iOS (18, 2), Mac (15, 2), MacCatalyst (18, 2)]
		[Static]
		[Export ("networkProcessWithBundleID:interruptionHandler:completion:")]
		void Create (string bundleId, Action interruptionHandler, BENetworkingProcessCreateCallback completion);

		[Export ("invalidate")]
		new void Invalidate ();

		[Export ("makeLibXPCConnectionError:")]
		[return: NullAllowed]
		new OS_xpc_object MakeLibXpcConnection ([NullAllowed] out NSError error);


		// Inlined from the Capability (BENetworkingProcess) category
		[Export ("grantCapability:error:")]
		[return: NullAllowed]
		IBEProcessCapabilityGrant GrantCapability (BEProcessCapability capability, [NullAllowed] out NSError error);

		// Inlined from the CapabilityInvalidationHandler (BENetworkingProcess) category
		[NoMac, NoTV, iOS (17, 6), MacCatalyst (17, 6)]
		[Export ("grantCapability:error:invalidationHandler:")]
		[return: NullAllowed]
		IBEProcessCapabilityGrant GrantCapability (BEProcessCapability capability, [NullAllowed] out NSError error, Action invalidationHandler);
	}

	delegate void BERenderingProcessCreateCallback ([NullAllowed] BERenderingProcess proces, [NullAllowed] NSError error);

	[NoTV, Mac (14, 3), iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BERenderingProcess : BEExtensionProcess {
		[Static]
		[Export ("renderingProcessWithInterruptionHandler:completion:")]
		[Async]
		void Create (Action interruptionHandler, BERenderingProcessCreateCallback completion);

		[Static]
		[Export ("renderingProcessWithBundleID:interruptionHandler:completion:")]
		[Async]
		void Create (string bundleId, Action interruptionHandler, BERenderingProcessCreateCallback completion);

		[Export ("invalidate")]
		new void Invalidate ();

		[Export ("makeLibXPCConnectionError:")]
		[return: NullAllowed]
		new OS_xpc_object MakeLibXpcConnection ([NullAllowed] out NSError error);

		[NoMac]
		[Export ("createVisibilityPropagationInteraction")]
		IUIInteraction CreateVisibilityPropagationInteraction ();

		// Inlined from the Capability (BERenderingProcess) category
		[Export ("grantCapability:error:")]
		[return: NullAllowed]
		IBEProcessCapabilityGrant GrantCapability (BEProcessCapability capability, [NullAllowed] out NSError error);

		// Inlined from the CapabilityInvalidationHandler (BERenderingProcess) category
		[NoTV, NoMac, iOS (17, 6), MacCatalyst (17, 6)]
		[Export ("grantCapability:error:invalidationHandler:")]
		[return: NullAllowed]
		IBEProcessCapabilityGrant GrantCapability (BEProcessCapability capability, [NullAllowed] out NSError error, Action invalidationHandler);
	}

	// Headers say this is available on macOS 14.3, but the BETextInput type isn't, so just remove this type from macOS as well.
	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (NSObject))]
	[Protocol (BackwardsCompatibleCodeGeneration = false), Model]
	interface BETextInputDelegate {
		[Abstract]
		[Export ("shouldDeferEventHandlingToSystemForTextInput:context:")]
		bool ShouldDeferEventHandlingToSystem (IBETextInput textInput, BEKeyEntryContext keyEventContext);

		[Abstract]
		[Export ("textInput:setCandidateSuggestions:")]
		void SetCandidateSuggestions (IBETextInput textInput, [NullAllowed] BETextSuggestion [] suggestions);

		[Abstract]
		[Export ("selectionWillChangeForTextInput:")]
		void SelectionWillChange (IBETextInput textInput);

		[Abstract]
		[Export ("selectionDidChangeForTextInput:")]
		void SelectionDidChange (IBETextInput textInput);

		[Abstract]
		[Export ("textInput:deferReplaceTextActionToSystem:")]
		void DeferReplaceTextActionToSystem (IBETextInput textInput, NSObject sender);

		[Abstract]
		[Export ("invalidateTextEntryContextForTextInput:")]
		void InvalidateTextEntryContext (IBETextInput textInput);
	}

	interface IBETextInputDelegate { }

	/// <summary>Enumerates the states of a key press.</summary>
	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[Native]
	public enum BEKeyPressState : long {
		/// <summary>The key is pressed down.</summary>
		Down = 1,
		/// <summary>The key is released.</summary>
		Up = 2,
	}

	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BEKeyEntry {
		[Export ("key")]
		UIKey Key { get; }

		[Export ("state")]
		BEKeyPressState State { get; }

		[Export ("keyRepeating")]
		bool KeyRepeating { [Bind ("isKeyRepeating")] get; }

		/// <summary>Gets the timestamp.</summary>
		/// <value>The timestamp, in seconds.</value>
		[Export ("timestamp")]
		double Timestamp { get; }
	}

	/// <summary>Enumerates the types of text interaction gestures.</summary>
	[TV (17, 4), Mac (14, 4), iOS (17, 4), MacCatalyst (17, 4)]
	[Native]
	public enum BEGestureType : long {
		/// <summary>A loupe gesture.</summary>
		Loupe = 0,
		/// <summary>A tap with one finger.</summary>
		OneFingerTap = 1,
		/// <summary>A double tap followed by a hold.</summary>
		DoubleTapAndHold = 2,
		/// <summary>A double tap.</summary>
		DoubleTap = 3,
		/// <summary>A double tap with one finger.</summary>
		OneFingerDoubleTap = 8,
		/// <summary>A triple tap with one finger.</summary>
		OneFingerTripleTap = 9,
		/// <summary>A tap with two fingers.</summary>
		TwoFingerSingleTap = 10,
		/// <summary>A gesture with two fingers that selects a range of text.</summary>
		TwoFingerRangedSelectGesture = 11,
		/// <summary>A drag of the boundary of a phrase.</summary>
		IMPhraseBoundaryDrag = 14,
		/// <summary>A force touch.</summary>
		ForceTouch = 15,
	}

	/// <summary>Enumerates the phases of a touch that changes a selection.</summary>
	[TV (17, 4), Mac (14, 4), iOS (17, 4), MacCatalyst (17, 4)]
	[Native]
	public enum BESelectionTouchPhase : long {
		/// <summary>The touch started.</summary>
		Started,
		/// <summary>The touch moved.</summary>
		Moved,
		/// <summary>The touch ended.</summary>
		Ended,
		/// <summary>The touch ended while moving forward.</summary>
		EndedMovingForward,
		/// <summary>The touch ended while moving backward.</summary>
		EndedMovingBackward,
		/// <summary>The touch ended without moving.</summary>
		EndedNotMoving,
	}

	/// <summary>Enumerates the flags that describe a text selection change.</summary>
	[Flags]
	[TV (17, 4), Mac (14, 4), iOS (17, 4), MacCatalyst (17, 4)]
	[Native]
	public enum BESelectionFlags : ulong {
		/// <summary>No flags.</summary>
		None = 0x0,
		/// <summary>The selected word is near the tap.</summary>
		WordIsNearTap = 1uL << 0,
		/// <summary>The selection's start and end were flipped.</summary>
		SelectionFlipped = 1uL << 1,
		/// <summary>The boundary of the phrase changed.</summary>
		PhraseBoundaryChanged = 1uL << 2,
	}

	[TV (17, 4), Mac (14, 4), iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BETextAlternatives {
		[Export ("primaryString")]
		string PrimaryString { get; }

		[Export ("alternativeStrings")]
		string [] AlternativeStrings { get; }
	}

	/// <summary>Enumerates the options for replacing text.</summary>
	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[Flags]
	[Native]
	public enum BETextReplacementOptions : ulong {
		/// <summary>No options.</summary>
		None = 0x0,
		/// <summary>Underlines the replacement text.</summary>
		AddUnderline = 1uL << 0,
	}

	/// <summary>Enumerates the modifier keys that can be held during a key press.</summary>
	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[Flags]
	[Native]
	public enum BEKeyModifierFlags : long {
		/// <summary>No modifier keys.</summary>
		None,
		/// <summary>The Shift key.</summary>
		Shift,
		/// <summary>The Caps Lock key.</summary>
		CapsLock,
	}

	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface BEResponderEditActions : UIResponderStandardEditActions {
		[Export ("share:")]
		void Share ([NullAllowed] NSObject sender);

		[Export ("addShortcut:")]
		void AddShortcut ([NullAllowed] NSObject sender);

		[Export ("lookup:")]
		void Lookup ([NullAllowed] NSObject sender);

		[Export ("findSelected:")]
		void FindSelected ([NullAllowed] NSObject sender);

		[Export ("promptForReplace:")]
		void PromptForReplace ([NullAllowed] NSObject sender);

		[Export ("replace:")]
		void Replace ([NullAllowed] NSObject sender);

		[Export ("translate:")]
		void Translate ([NullAllowed] NSObject sender);

		[Export ("transliterateChinese:")]
		void TransliterateChinese ([NullAllowed] NSObject sender);
	}

	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface BETextSelectionDirectionNavigation {
		[Abstract]
		[Export ("moveInLayoutDirection:")]
		void MoveInLayoutDirection (UITextLayoutDirection direction);

		[Abstract]
		[Export ("extendInLayoutDirection:")]
		void ExtendInLayoutDirection (UITextLayoutDirection direction);

		[Abstract]
		[Export ("moveInStorageDirection:byGranularity:")]
		void MoveInStorageDirection (UITextStorageDirection direction, UITextGranularity granularity);

		[Abstract]
		[Export ("extendInStorageDirection:byGranularity:")]
		void ExtendInStorageDirection (UITextStorageDirection direction, UITextGranularity granularity);
	}

	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface BEExtendedTextInputTraits : UITextInputTraits {
		[Export ("singleLineDocument")]
		bool SingleLineDocument { [Bind ("isSingleLineDocument")] get; }

		[Export ("typingAdaptationEnabled")]
		bool TypingAdaptationEnabled { [Bind ("isTypingAdaptationEnabled")] get; }

		[NullAllowed, Export ("insertionPointColor")]
		UIColor InsertionPointColor { get; }

		[NullAllowed, Export ("selectionHandleColor")]
		UIColor SelectionHandleColor { get; }

		[NullAllowed, Export ("selectionHighlightColor")]
		UIColor SelectionHighlightColor { get; }
	}

	interface IBEExtendedTextInputTraits { }

	delegate void BETextInputHandleKeyEntryCallback (BEKeyEntry entry, bool handled);
	delegate void BETextInputReplaceTextCallback (UITextSelectionRect [] rects);
	delegate void BETextInputRequestTextContextForAutocorrectionCallback (BETextDocumentContext context);
	delegate void BETextInputRequestTextRectsCallback (UITextSelectionRect [] rects);

	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface BETextInput : UIKeyInput, BETextSelectionDirectionNavigation, BEResponderEditActions {
		[Wrap ("WeakAsyncInputDelegate"), Abstract]
		[NullAllowed]
		IBETextInputDelegate AsyncInputDelegate { get; set; }

		[Abstract]
		[NullAllowed, Export ("asyncInputDelegate", ArgumentSemantic.Weak)]
		NSObject WeakAsyncInputDelegate { get; set; }

		[Abstract]
		[Export ("canPerformAction:withSender:")]
		bool CanPerformAction (Selector action, [NullAllowed] NSObject sender);

		[Abstract]
		[Export ("editable")]
		bool Editable { [Bind ("isEditable")] get; }

		[Abstract]
		[Export ("handleKeyEntry:withCompletionHandler:")]
		void HandleKeyEntry (BEKeyEntry entry, BETextInputHandleKeyEntryCallback completionHandler);

		[Abstract]
		[Export ("shiftKeyStateChangedFromState:toState:")]
		void ShiftKeyStateChanged (BEKeyModifierFlags oldState, BEKeyModifierFlags newState);

		[Abstract]
		[Export ("textInRange:")]
		[return: NullAllowed]
		string GetText (UITextRange range);

		[Abstract]
		[Export ("offsetFromPosition:toPosition:")]
		nint GetOffset (UITextPosition from, UITextPosition toPosition);

		[Abstract]
		[Export ("setBaseWritingDirection:forRange:")]
		void SetBaseWritingDirection (NSWritingDirection writingDirection, UITextRange range);

		[Abstract]
		[Export ("deleteInDirection:toGranularity:")]
		void Delete (UITextStorageDirection direction, UITextGranularity granularity);

		[Abstract]
		[Export ("transposeCharactersAroundSelection")]
		void TransposeCharactersAroundSelection ();

		[Abstract]
		[Export ("replaceText:withText:options:completionHandler:")]
		void ReplaceText (string originalText, string replacementText, BETextReplacementOptions options, BETextInputReplaceTextCallback completionHandler);

		[Abstract]
		[Export ("requestTextContextForAutocorrectionWithCompletionHandler:")]
		void RequestTextContextForAutocorrection (BETextInputRequestTextContextForAutocorrectionCallback completionHandler);

		[Abstract]
		[Export ("requestTextRectsForString:withCompletionHandler:")]
		void RequestTextRects (string input, BETextInputRequestTextRectsCallback completionHandler);

		[Abstract]
		[Export ("automaticallyPresentEditMenu")]
		bool AutomaticallyPresentEditMenu { get; }

		[NoTV]
		[Abstract]
		[Export ("requestPreferredArrowDirectionForEditMenuWithCompletionHandler:")]
		void RequestPreferredArrowDirectionForEditMenuWithCompletionHandler (Action<UIEditMenuArrowDirection> completionHandler);

		[NoTV]
		[Abstract]
		[Export ("systemWillPresentEditMenuWithAnimator:")]
		void SystemWillPresentEditMenu (IUIEditMenuInteractionAnimating animator);

		[NoTV]
		[Abstract]
		[Export ("systemWillDismissEditMenuWithAnimator:")]
		void SystemWillDismissEditMenu (IUIEditMenuInteractionAnimating animator);

		[Abstract]
		[NullAllowed, Export ("extendedTextInputTraits")]
		IBEExtendedTextInputTraits ExtendedTextInputTraits { get; }

		[Abstract]
		[Export ("textStylingAtPosition:inDirection:")]
		[return: NullAllowed]
		NSDictionary<NSString, NSObject> GetTextStyling (UITextPosition position, UITextStorageDirection direction);

		[Abstract]
		[Export ("replaceAllowed")]
		bool ReplaceAllowed { [Bind ("isReplaceAllowed")] get; }

		[Abstract]
		[Export ("replaceSelectedText:withText:")]
		void ReplaceSelectedText (string text, string replacementText);

		[Abstract]
		[Export ("updateCurrentSelectionTo:fromGesture:inState:")]
		void UpdateCurrentSelection (CGPoint point, BEGestureType gestureType, UIGestureRecognizerState state);

		[Abstract]
		[Export ("setSelectionFromPoint:toPoint:gesture:state:")]
		void SetSelection (CGPoint from, CGPoint to, BEGestureType gesture, UIGestureRecognizerState state);

		[Abstract]
		[Export ("adjustSelectionBoundaryToPoint:touchPhase:baseIsStart:flags:")]
		void AdjustSelectionBoundary (CGPoint point, BESelectionTouchPhase touch, bool boundaryIsStart, BESelectionFlags flags);

		[Abstract]
		[Export ("textInteractionGesture:shouldBeginAtPoint:")]
		bool ShouldTextInteractionGestureBeginAtPoint (BEGestureType gestureType, CGPoint point);

		[Abstract]
		[NullAllowed, Export ("selectedText")]
		string SelectedText { get; }

		[Abstract]
		[NullAllowed, Export ("selectedTextRange", ArgumentSemantic.Copy)]
		UITextRange SelectedTextRange { get; set; }

		[Abstract]
		[Export ("selectionAtDocumentStart")]
		bool SelectionAtDocumentStart { [Bind ("isSelectionAtDocumentStart")] get; }

		[Abstract]
		[Export ("caretRectForPosition:")]
		CGRect GetCaretRect (UITextPosition position);

		[Abstract]
		[Export ("selectionRectsForRange:")]
		UITextSelectionRect [] GetSelectionRects (UITextRange range);

		[Abstract]
		[Export ("selectWordForReplacement")]
		void SelectWordForReplacement ();

		[Abstract]
		[Export ("updateSelectionWithExtentPoint:boundary:completionHandler:")]
		void UpdateSelection (CGPoint extentPoint, UITextGranularity granularity, Action<bool> completionHandler);

		[Abstract]
		[Export ("selectTextInGranularity:atPoint:completionHandler:")]
		void SelectText (UITextGranularity granularity, CGPoint point, Action completionHandler);

		[Abstract]
		[Export ("selectPositionAtPoint:completionHandler:")]
		void SelectPosition (CGPoint point, Action completionHandler);

		[Abstract]
		[Export ("selectPositionAtPoint:withContextRequest:completionHandler:")]
		void SelectPosition (CGPoint point, BETextDocumentRequest request, Action<BETextDocumentContext> completionHandler);

		[Abstract]
		[Export ("adjustSelectionByRange:completionHandler:")]
		void AdjustSelection (BEDirectionalTextRange range, Action completionHandler);

		[Abstract]
		[Export ("moveByOffset:")]
		void Move (nint offset);

		[Abstract]
		[Export ("moveSelectionAtBoundary:inStorageDirection:completionHandler:")]
		void MoveSelectionAtBoundary (UITextGranularity granularity, UITextStorageDirection direction, Action completionHandler);

		[Abstract]
		[Export ("selectTextForEditMenuWithLocationInView:completionHandler:")]
		void SelectTextForEditMenu (CGPoint locationInView, Action<bool, NSString, NSRange> completionHandler);

		[Abstract]
		[NullAllowed, Export ("markedText")]
		string MarkedText { get; }

		[Abstract]
		[NullAllowed, Export ("attributedMarkedText")]
		NSAttributedString AttributedMarkedText { get; }

		[Abstract]
		[NullAllowed, Export ("markedTextRange")]
		UITextRange MarkedTextRange { get; }

		[Abstract]
		[Export ("hasMarkedText")]
		bool HasMarkedText { get; }

		[Abstract]
		[Export ("setMarkedText:selectedRange:")]
		void SetMarkedText ([NullAllowed] string markedText, NSRange selectedRange);

		[Abstract]
		[Export ("setAttributedMarkedText:selectedRange:")]
		void SetAttributedMarkedText ([NullAllowed] NSAttributedString markedText, NSRange selectedRange);

		[Abstract]
		[Export ("unmarkText")]
		void UnmarkText ();

		[Abstract]
		[Export ("isPointNearMarkedText:")]
		bool IsPointNearMarkedText (CGPoint point);

		[Abstract]
		[Export ("requestDocumentContext:completionHandler:")]
		void RequestDocumentContext (BETextDocumentRequest request, Action<BETextDocumentContext> completionHandler);

		[Abstract]
		[Export ("willInsertFinalDictationResult")]
		void WillInsertFinalDictationResult ();

		[Abstract]
		[Export ("replaceDictatedText:withText:")]
		void ReplaceDictatedText (string oldText, string newText);

		[Abstract]
		[Export ("didInsertFinalDictationResult")]
		void DidInsertFinalDictationResult ();

		[Abstract]
		[return: NullAllowed]
		[Export ("alternativesForSelectedText")]
		BETextAlternatives [] GetAlternativesForSelectedText ();

		[Abstract]
		[Export ("addTextAlternatives:")]
		void AddTextAlternatives (BETextAlternatives alternatives);

		[Abstract]
		[Export ("insertTextAlternatives:")]
		void InsertTextAlternatives (BETextAlternatives alternatives);

		[iOS (18, 0), MacCatalyst (18, 0), TV (18, 0)]
		[Export ("removeTextAlternatives")]
		void RemoveTextAlternatives ();

		[Abstract]
		[Export ("insertTextPlaceholderWithSize:completionHandler:")]
		void InsertTextPlaceholder (CGSize size, Action<UITextPlaceholder> completionHandler);

		[Abstract]
		[Export ("removeTextPlaceholder:willInsertText:completionHandler:")]
		void RemoveTextPlaceholder (UITextPlaceholder placeholder, bool willInsertText, Action completionHandler);

		[Abstract]
		[Export ("insertTextSuggestion:")]
		void InsertTextSuggestion (BETextSuggestion textSuggestion);

		[Abstract]
		[Export ("textInputView")]
		UIView TextInputView { get; }

		[Abstract]
		[Export ("textFirstRect")]
		CGRect TextFirstRect { get; }

		[Abstract]
		[Export ("textLastRect")]
		CGRect TextLastRect { get; }

		[Abstract]
		[Export ("unobscuredContentRect")]
		CGRect UnobscuredContentRect { get; }

		[Abstract]
		[Export ("unscaledView")]
		UIView UnscaledView { get; }

		[Abstract]
		[Export ("selectionClipRect")]
		CGRect SelectionClipRect { get; }

		[Abstract]
		[Export ("autoscrollToPoint:")]
		void Autoscroll (CGPoint point);

		[Abstract]
		[Export ("cancelAutoscroll")]
		void CancelAutoscroll ();

		[iOS (18, 0), MacCatalyst (18, 0), TV (18, 0)]
		[Export ("keyboardWillDismiss")]
		void KeyboardWillDismiss ();

		[iOS (26, 0), TV (26, 0), NoMacCatalyst]
		[Export ("selectionContainerViewBelowText")]
		UIView SelectionContainerViewBelowText { get; }

		[iOS (26, 0), TV (26, 0), NoMacCatalyst]
		[Export ("selectionContainerViewAboveText")]
		UIView SelectionContainerViewAboveText { get; }
	}

	interface IBETextInput { }

	[TV (17, 4), Mac (14, 4), iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BETextSuggestion {
		[Export ("initWithInputText:")]
		NativeHandle Constructor (string inputText);

		[Export ("inputText")]
		string InputText { get; }
	}

	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (BETextSuggestion))]
	[DisableDefaultCtor]
	interface BEAutoFillTextSuggestion {
		[Export ("contents", ArgumentSemantic.Copy)]
		NSDictionary<NSString, NSString> Contents { get; }
	}

	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (NSObject))]
	interface BETextInteraction : UIInteraction {
		[Wrap ("WeakDelegate")]
		[NullAllowed]
		IBETextInteractionDelegate Delegate { get; set; }

		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		[Export ("addShortcutForText:fromRect:")]
		void AddShortcut (string text, CGRect presentationRect);

		[Export ("shareText:fromRect:")]
		void Share (string text, CGRect presentationRect);

		[Export ("showDictionaryForTextInContext:definingTextInRange:fromRect:")]
		void ShowDictionary (string textWithContext, NSRange range, CGRect presentationRect);

		[Export ("translateText:fromRect:")]
		void Translate (string text, CGRect presentationRect);

		[Export ("showReplacementsForText:")]
		void ShowReplacements (string text);

		[Export ("transliterateChineseForText:")]
		void TransliterateChinese (string text);
		[Export ("presentEditMenuForSelection")]
		void PresentEditMenuForSelection ();

		[Export ("dismissEditMenuForSelection")]
		void DismissEditMenuForSelection ();

		[Export ("editabilityChanged")]
		void EditabilityChanged ();

		[Export ("refreshKeyboardUI")]
		void RefreshKeyboardUI ();

		[Export ("selectionChangedWithGestureAtPoint:gesture:state:flags:")]
		void SelectionChangedWithGesture (CGPoint point, BEGestureType gestureType, UIGestureRecognizerState gestureState, BESelectionFlags flags);

		[Export ("selectionBoundaryAdjustedToPoint:touchPhase:flags:")]
		void SelectionBoundaryAdjusted (CGPoint point, BESelectionTouchPhase touch, BESelectionFlags flags);

		[Export ("textSelectionDisplayInteraction")]
		UITextSelectionDisplayInteraction TextSelectionDisplayInteraction { get; }

		[NoTV]
		[Wrap ("WeakContextMenuInteractionDelegate")]
		[NullAllowed]
		IUIContextMenuInteractionDelegate ContextMenuInteractionDelegate { get; set; }

		[NoTV]
		[NullAllowed, Export ("contextMenuInteractionDelegate", ArgumentSemantic.Weak)]
		NSObject WeakContextMenuInteractionDelegate { get; set; }

		[NoTV]
		[Export ("contextMenuInteraction")]
		UIContextMenuInteraction ContextMenuInteraction { get; }
	}

	// Headers say this is available on macOS 14.3, but the BETextInteraction type isn't, so just remove this type from macOS as well.
	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (NSObject))]
	[Protocol (BackwardsCompatibleCodeGeneration = false), Model]
	interface BETextInteractionDelegate {
		[Abstract]
		[Export ("systemWillChangeSelectionForInteraction:")]
		void SystemWillChangeSelection (BETextInteraction textInteraction);

		[Abstract]
		[Export ("systemDidChangeSelectionForInteraction:")]
		void SystemDidChangeSelection (BETextInteraction textInteraction);
	}

	interface IBETextInteractionDelegate { }

	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BEKeyEntryContext {
		[Export ("keyEntry", ArgumentSemantic.Strong)]
		BEKeyEntry KeyEntry { get; }

		[Export ("documentEditable")]
		bool DocumentEditable { [Bind ("isDocumentEditable")] get; set; }

		[Export ("shouldInsertCharacter")]
		bool ShouldInsertCharacter { get; set; }

		[Export ("shouldEvaluateForInputSystemHandling")]
		bool ShouldEvaluateForInputSystemHandling { get; set; }

		[Export ("initWithKeyEntry:")]
		[DesignatedInitializer]
		NativeHandle Constructor (BEKeyEntry keyEntry);
	}

	/// <summary>Enumerates the information to include in a text document request.</summary>
	[Flags]
	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[Native]
	public enum BETextDocumentRequestOptions : long {
		/// <summary>No information.</summary>
		None = 0x0,
		/// <summary>The text.</summary>
		Text = 1L << 0,
		/// <summary>The text with its attributes.</summary>
		AttributedText = 1L << 1,
		/// <summary>The rectangles of the text.</summary>
		TextRects = 1L << 2,
		/// <summary>The rectangles of the marked text.</summary>
		MarkedTextRects = 1L << 5,
		/// <summary>The ranges of text that were autocorrected.</summary>
		AutocorrectedRanges = 1L << 7,
	}

	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BETextDocumentRequest {
		[Export ("options", ArgumentSemantic.Assign)]
		BETextDocumentRequestOptions Options { get; set; }

		[Export ("surroundingGranularity", ArgumentSemantic.Assign)]
		UITextGranularity SurroundingGranularity { get; set; }

		[Export ("granularityCount")]
		nint GranularityCount { get; set; }
	}

	[TV (17, 4), NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BETextDocumentContext {
		[Export ("initWithSelectedText:contextBefore:contextAfter:markedText:selectedRangeInMarkedText:")]
		NativeHandle Constructor ([NullAllowed] string selectedText, [NullAllowed] string contextBefore, [NullAllowed] string contextAfter, [NullAllowed] string markedText, NSRange selectedRangeInMarkedText);

		[Export ("initWithAttributedSelectedText:contextBefore:contextAfter:markedText:selectedRangeInMarkedText:")]
		NativeHandle Constructor ([NullAllowed] NSAttributedString selectedText, [NullAllowed] NSAttributedString contextBefore, [NullAllowed] NSAttributedString contextAfter, [NullAllowed] NSAttributedString markedText, NSRange selectedRangeInMarkedText);

		[Export ("addTextRect:forCharacterRange:")]
		void AddTextRect (CGRect rect, NSRange range);

		[Export ("autocorrectedRanges", ArgumentSemantic.Copy)]
		NSValue [] AutocorrectedRanges { get; set; }
	}

	[NoTV, Mac (14, 3), iOS (17, 4), MacCatalyst (17, 4)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface BEProcessCapabilityGrant {
		[Abstract]
		[Export ("invalidate")]
		bool Invalidate ();

		[Abstract]
		[Export ("valid")]
		bool Valid { [Bind ("isValid")] get; }
	}

	interface IBEProcessCapabilityGrant { }

	[NoTV, NoMac, iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BEMediaEnvironment {
		[Export ("initWithWebPageURL:")]
		[DesignatedInitializer]
		NativeHandle Constructor (NSUrl url);

		[Export ("initWithXPCRepresentation:error:")]
		NativeHandle Constructor (OS_xpc_object xpcRepresentation, [NullAllowed] out NSError error);

		[Export ("createXPCRepresentation")]
		OS_xpc_object CreateXpcRepresentation ();

		[Deprecated (PlatformName.iOS, 27, 0, message: "Use 'BEProcessCapability.Activate' instead.")]
		[Deprecated (PlatformName.MacCatalyst, 27, 0, message: "Use 'BEProcessCapability.Activate' instead.")]
		[Export ("activateWithError:")]
		bool Activate ([NullAllowed] out NSError error);

		[Deprecated (PlatformName.iOS, 27, 0, message: "Use 'BEProcessCapability.Suspend' instead.")]
		[Deprecated (PlatformName.MacCatalyst, 27, 0, message: "Use 'BEProcessCapability.Suspend' instead.")]
		[Export ("suspendWithError:")]
		bool Suspend ([NullAllowed] out NSError error);

		[Export ("makeCaptureSessionWithError:")]
		[return: NullAllowed]
		AVCaptureSession MakeCaptureSession ([NullAllowed] out NSError error);
	}

	[NoTV, Mac (14, 3), iOS (17, 4), MacCatalyst (17, 4)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BEProcessCapability {
		[NoMac]
		[Static]
		[Export ("mediaPlaybackAndCaptureWithEnvironment:")]
		BEProcessCapability CreateMediaPlaybackAndCaptureProcess (BEMediaEnvironment environment);

		[NoMac, iOS (27, 0), MacCatalyst (27, 0)]
		[Static]
		[Export ("screenCaptureWithEnvironment:")]
		BEProcessCapability CreateScreenCaptureProcess (BEMediaEnvironment environment);

		[Static]
		[Export ("background")]
		BEProcessCapability CreateBackground ();

		[Static]
		[Export ("foreground")]
		BEProcessCapability CreateForeground ();

		[Static]
		[Export ("suspended")]
		BEProcessCapability CreateSuspended ();

		[Export ("requestWithError:")]
		IBEProcessCapabilityGrant Request ([NullAllowed] out NSError error);

		[NoMac, iOS (27, 0), MacCatalyst (27, 0)]
		[Export ("activateWithError:")]
		bool Activate ([NullAllowed] out NSError error);

		[NoMac, iOS (27, 0), MacCatalyst (27, 0)]
		[Export ("suspendWithError:")]
		bool Suspend ([NullAllowed] out NSError error);
	}

	[TV (17, 5), Mac (14, 5), iOS (17, 5), MacCatalyst (17, 5)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BEWebAppManifest {
		[Export ("initWithJSONData:manifestURL:")]
		[DesignatedInitializer]
		NativeHandle Constructor (NSData jsonData, NSUrl manifestUrl);

		[Export ("jsonData", ArgumentSemantic.Copy)]
		NSData JsonData { get; }

		[Export ("manifestURL", ArgumentSemantic.Copy)]
		NSUrl ManifestUrl { get; }
	}

	/// <summary>Enumerates the pressed states of an accessibility element, such as a toggle button.</summary>
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	public enum BEAccessibilityPressedState : long {
		/// <summary>The element has no pressed state.</summary>
		Undefined = 0,
		/// <summary>The element isn't pressed.</summary>
		False,
		/// <summary>The element is pressed.</summary>
		True,
		/// <summary>The element is partially pressed.</summary>
		Mixed,
	}

	/// <summary>Enumerates the types of accessibility containers in web content.</summary>
	[Flags]
	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[Native]
	public enum BEAccessibilityContainerType : ulong {
		/// <summary>Not a container.</summary>
		None = 0x0,
		/// <summary>A landmark region.</summary>
		Landmark = 1uL << 0,
		/// <summary>A table.</summary>
		Table = 1uL << 1,
		/// <summary>A list.</summary>
		List = 1uL << 2,
		/// <summary>A group of form controls.</summary>
		Fieldset = 1uL << 3,
		/// <summary>A dialog.</summary>
		Dialog = 1uL << 4,
		/// <summary>A tree.</summary>
		Tree = 1uL << 5,
		/// <summary>A frame.</summary>
		Frame = 1uL << 6,
		/// <summary>An article.</summary>
		Article = 1uL << 7,
		/// <summary>A group of semantically related content.</summary>
		SemanticGroup = 1uL << 8,
		/// <summary>A scrollable area.</summary>
		ScrollArea = 1uL << 9,
		/// <summary>An alert.</summary>
		Alert = 1uL << 10,
		/// <summary>A list of terms and their descriptions.</summary>
		DescriptionList = 1uL << 11,
	}

	/// <summary>Enumerates the orientations of an accessibility element.</summary>
	[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
	[Native]
	public enum BEAccessibilityOrientation : long {
		/// <summary>The orientation is unknown.</summary>
		Unknown = 0,
		/// <summary>The element is oriented vertically.</summary>
		Vertical,
		/// <summary>The element is oriented horizontally.</summary>
		Horizontal,
	}

	[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
	[Category]
	[BaseType (typeof (NSObject))]
	interface NSObject_BEAccessibility {
		[Export ("browserAccessibilityCurrentStatus")]
		[return: NullAllowed]
		string GetBrowserAccessibilityCurrentStatus ();

		[Export ("setBrowserAccessibilityCurrentStatus:")]
		void SetBrowserAccessibilityCurrentStatus ([NullAllowed] string value);

		[Export ("browserAccessibilitySortDirection")]
		[return: NullAllowed]
		string GetBrowserAccessibilitySortDirection ();

		[Export ("setBrowserAccessibilitySortDirection:")]
		void SetBrowserAccessibilitySortDirection ([NullAllowed] string value);

		[return: NullAllowed]
		[Export ("browserAccessibilityRoleDescription")]
		string GetBrowserAccessibilityRoleDescription ();

		[Export ("setBrowserAccessibilityRoleDescription:")]
		void SetBrowserAccessibilityRoleDescription ([NullAllowed] string value);

		[Export ("browserAccessibilityIsRequired")]
		bool GetBrowserAccessibilityIsRequired ();

		[Export ("setBrowserAccessibilityIsRequired:")]
		void SetBrowserAccessibilityIsRequired (bool value);

		[Export ("browserAccessibilityPressedState")]
		BEAccessibilityPressedState GetBrowserAccessibilityPressedState ();

		[Export ("setBrowserAccessibilityPressedState:")]
		void SetBrowserAccessibilityPressedState (BEAccessibilityPressedState value);

		[Export ("browserAccessibilityHasDOMFocus")]
		bool GetBrowserAccessibilityHasDomFocus ();

		[Export ("setBrowserAccessibilityHasDOMFocus:")]
		void SetBrowserAccessibilityHasDomFocus (bool value);

		[Export ("browserAccessibilityContainerType")]
		BEAccessibilityContainerType GetBrowserAccessibilityContainerType ();

		[Export ("setBrowserAccessibilityContainerType:")]
		void SetBrowserAccessibilityContainerType (BEAccessibilityContainerType value);

		[Export ("browserAccessibilitySelectedTextRange")]
		NSRange GetBrowserAccessibilitySelectedTextRange ();

		[Export ("browserAccessibilitySetSelectedTextRange:")]
		void SetBrowserAccessibilitySelectedTextRange (NSRange range);

		[Export ("browserAccessibilityValueInRange:")]
		string GetBrowserAccessibilityValue (NSRange range);

		[Export ("browserAccessibilityAttributedValueInRange:")]
		NSAttributedString GetBrowserAccessibilityAttributedValue (NSRange range);

		[Export ("browserAccessibilityInsertTextAtCursor:")]
		void BrowserAccessibilityInsertTextAtCursor (string text);

		[Export ("browserAccessibilityDeleteTextAtCursor:")]
		void BrowserAccessibilityDeleteTextAtCursor (nint numberOfCharacters);

		[iOS (18, 2), TV (18, 2), MacCatalyst (18, 2), Mac (15, 2)]
		[Export ("accessibilityLineEndPositionFromCurrentSelection")]
		nint GetAccessibilityLineEndPositionFromCurrentSelection ();

		[iOS (18, 2), TV (18, 2), MacCatalyst (18, 2), Mac (15, 2)]
		[Export ("accessibilityLineStartPositionFromCurrentSelection")]
		nint GetAccessibilityLineStartPositionFromCurrentSelection ();

		[iOS (18, 2), TV (18, 2), MacCatalyst (18, 2), Mac (15, 2)]
		[Export ("accessibilityLineRangeForPosition:")]
		NSRange GetAccessibilityLineRangeForPosition (nint position);

		// C# does not support extension properties, so bind these category properties as methods.
		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Export ("browserAccessibilityKeyboardShortcuts")]
		[return: NullAllowed]
		string GetBrowserAccessibilityKeyboardShortcuts ();

		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Export ("setBrowserAccessibilityKeyboardShortcuts:")]
		void SetBrowserAccessibilityKeyboardShortcuts ([NullAllowed] string value);

		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Export ("browserAccessibilityDetailsElements")]
		NSObject [] GetBrowserAccessibilityDetailsElements ();

		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Export ("setBrowserAccessibilityDetailsElements:")]
		void SetBrowserAccessibilityDetailsElements (NSObject [] value);

		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Export ("browserAccessibilityOrientation")]
		BEAccessibilityOrientation GetBrowserAccessibilityOrientation ();

		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Export ("setBrowserAccessibilityOrientation:")]
		void SetBrowserAccessibilityOrientation (BEAccessibilityOrientation value);

		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Export ("browserAccessibilityImageDataSize")]
		[return: NullAllowed]
		NSValue GetBrowserAccessibilityImageDataSize ();

		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Export ("browserAccessibilityImageData:")]
		[return: NullAllowed, Release]
		CVPixelBuffer GetBrowserAccessibilityImageData (NSDictionary attributes);
	}

	/// <summary>Enumerates the accessibility traits a browser engine can add to an element.</summary>
	[BackingFieldType (typeof (ulong))]
	[iOS (18, 0), TV (18, 0), MacCatalyst (18, 0), NoMac]
	public enum BEAccessibilityTrait : long {
		/// <summary>The element is a menu item.</summary>
		[Field ("BEAccessibilityTraitMenuItem")]
		MenuItem,

		/// <summary>The element is a button that shows a pop-up menu.</summary>
		[Field ("BEAccessibilityTraitPopUpButton")]
		PopUpButton,

		/// <summary>The element is a radio button.</summary>
		[Field ("BEAccessibilityTraitRadioButton")]
		RadioButton,

		/// <summary>The element is read-only.</summary>
		[Field ("BEAccessibilityTraitReadOnly")]
		ReadOnly,

		/// <summary>The element is a link that was already visited.</summary>
		[Field ("BEAccessibilityTraitVisited")]
		Visited,
	}

	/// <summary>Enumerates the accessibility notifications a browser engine can post.</summary>
	[BackingFieldType (typeof (uint))]
	[iOS (18, 0), TV (18, 0), MacCatalyst (18, 0), NoMac]
	public enum BEAccessibilityNotification : long {
		/// <summary>The selection changed.</summary>
		[Field ("BEAccessibilitySelectionChangedNotification")]
		SelectionChanged,

		/// <summary>The value of an element changed.</summary>
		[Field ("BEAccessibilityValueChangedNotification")]
		Changed,
	}

	[iOS (18, 2), TV (18, 2), Mac (15, 2), MacCatalyst (18, 2)]
	[BaseType (typeof (NSObject))]
	interface BEAccessibilityTextMarker : NSCopying, NSSecureCoding {
	}

	[iOS (18, 2), TV (18, 2), Mac (15, 2), MacCatalyst (18, 2)]
	[BaseType (typeof (NSObject))]
	interface BEAccessibilityTextMarkerRange : NSCopying, NSSecureCoding {
		[Export ("startMarker", ArgumentSemantic.Strong)]
		BEAccessibilityTextMarker StartMarker { get; set; }

		[Export ("endMarker", ArgumentSemantic.Strong)]
		BEAccessibilityTextMarker EndMarker { get; set; }
	}

	[iOS (18, 2), TV (18, 2), Mac (15, 2), MacCatalyst (18, 2)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface BEAccessibilityTextMarkerSupport {
		[Abstract]
		[Export ("accessibilityBoundsForTextMarkerRange:")]
		CGRect GetAccessibilityBounds (BEAccessibilityTextMarkerRange range);

		[Abstract]
		[Export ("accessibilityContentForTextMarkerRange:")]
		[return: NullAllowed]
		string GetAccessibilityContent (BEAccessibilityTextMarkerRange range);

		[Abstract]
		[return: NullAllowed]
		[Export ("accessibilityTextMarkerRangeForCurrentSelection")]
		BEAccessibilityTextMarkerRange GetAccessibilityTextMarkerRangeForCurrentSelection ();

		[Abstract]
		[Export ("accessibilityTextMarkerRange")]
		BEAccessibilityTextMarkerRange GetAccessibilityTextMarkerRange ();

		[Abstract]
		[Export ("accessibilityNextTextMarker:")]
		[return: NullAllowed]
		BEAccessibilityTextMarker GetAccessibilityNextTextMarker (BEAccessibilityTextMarker marker);

		[Abstract]
		[Export ("accessibilityPreviousTextMarker:")]
		[return: NullAllowed]
		BEAccessibilityTextMarker GetAccessibilityPreviousTextMarker (BEAccessibilityTextMarker marker);

		[Abstract]
		[Export ("accessibilityLineEndMarkerForMarker:")]
		[return: NullAllowed]
		BEAccessibilityTextMarker GetAccessibilityLineEndMarker (BEAccessibilityTextMarker marker);

		[Abstract]
		[Export ("accessibilityLineStartMarkerForMarker:")]
		[return: NullAllowed]
		BEAccessibilityTextMarker GetAccessibilityLineStartMarker (BEAccessibilityTextMarker marker);

		[Abstract]
		[Export ("accessibilityMarkerForPoint:")]
		[return: NullAllowed]
		BEAccessibilityTextMarker GetAccessibilityMarker (CGPoint point);

		[Abstract]
		[Export ("accessibilityTextMarkerForPosition:")]
		[return: NullAllowed]
		BEAccessibilityTextMarker GetAccessibilityTextMarker (nint position);

		[Abstract]
		[Export ("accessibilityTextMarkerRangeForRange:")]
		[return: NullAllowed]
		BEAccessibilityTextMarkerRange GetAccessibilityTextMarker (NSRange range);

		[Abstract]
		[Export ("accessibilityRangeForTextMarkerRange:")]
		NSRange GetAccessibilityRange (BEAccessibilityTextMarkerRange range);
	}

	[NoTV, NoMac, iOS (18, 2), MacCatalyst (18, 2)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BEDownloadMonitorLocation {
		[Export ("url")]
		NSUrl Url { get; }

		[Export ("bookmarkData")]
		NSData BookmarkData { get; }
	}

	delegate void BEDownloadMonitorUseDownloadsFolderCallback ([NullAllowed] BEDownloadMonitorLocation finalLocation);
	delegate void BEDownloadMonitorBeginMonitoringCallback ([NullAllowed] BEDownloadMonitorLocation placeholderLocation, [NullAllowed] NSError error);
	delegate void BEDownloadMonitorResumeMonitoringCallback ([NullAllowed] NSError error);

	[NoTV, NoMac, iOS (18, 2), MacCatalyst (18, 2)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BEDownloadMonitor {
		[Export ("initWithSourceURL:destinationURL:observedProgress:liveActivityAccessToken:")]
		NativeHandle Constructor (NSUrl sourceUrl, NSUrl destinationUrl, NSProgress observedProgress, NSData liveActivityAccessToken);

		[Export ("useDownloadsFolderWithPlaceholderType:finalFileCreatedHandler:")]
		void UseDownloadsFolder ([NullAllowed] UTType placehodlerType, BEDownloadMonitorUseDownloadsFolderCallback finalFileCreatedHandler);

		[Async]
		[Export ("beginMonitoring:")]
		void BeginMonitoring (BEDownloadMonitorBeginMonitoringCallback completion);

		[Async]
		[Export ("resumeMonitoring:completionHandler:")]
		void ResumeMonitoring (NSUrl url, BEDownloadMonitorResumeMonitoringCallback completionHandler);

		[Export ("identifier")]
		NSUuid Identifier { get; }

		[Export ("sourceURL")]
		NSUrl SourceUrl { get; }

		[Export ("destinationURL")]
		NSUrl DestinationUrl { get; }

		[Static]
		[return: NullAllowed]
		[Export ("createAccessToken")]
		NSData CreateAccessToken ();
	}

	[MacCatalyst (26, 0), NoTV, Mac (26, 0), iOS (26, 0)]
	[Protocol (BackwardsCompatibleCodeGeneration = false)]
	interface BEExtensionProcess {
		[Abstract]
		[Export ("invalidate")]
		void Invalidate ();

		[Abstract]
		[Export ("makeLibXPCConnectionError:")]
		[return: NullAllowed]
		OS_xpc_object MakeLibXpcConnection ([NullAllowed] out NSError error);
	}

	[iOS (26, 0), MacCatalyst (26, 0), NoTV, NoMac]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BEAccessibilityRemoteHostElement {
		[Export ("initWithIdentifier:remotePid:")]
		NativeHandle Constructor (string identifier, int remotePid);

		[NullAllowed, Export ("accessibilityContainer", ArgumentSemantic.Weak)]
		NSObject AccessibilityContainer { get; set; }
	}

	[iOS (26, 0), MacCatalyst (26, 0), NoTV, NoMac]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface BEAccessibilityRemoteElement {
		[Export ("initWithIdentifier:hostPid:")]
		NativeHandle Constructor (string identifier, int hostPid);
	}

	/// <summary>Enumerates the decisions of a web content filter about whether content is permitted.</summary>
	[NoTV, NoMac, iOS (27, 0), MacCatalyst (27, 0)]
	[Native]
	public enum BEWebContentFilterPermissionDecision : long {
		/// <summary>The decision couldn't be made because of an error.</summary>
		Error,
		/// <summary>The content is allowed.</summary>
		Allowed,
		/// <summary>The content is denied.</summary>
		Denied,
		/// <summary>The decision is still pending.</summary>
		Pending,
	}

	[NoTV, NoMac, iOS (26, 2), MacCatalyst (26, 2)]
	delegate void BEWebContentFilterEvaluateUrlCallback (bool allowed, [NullAllowed] NSData data);

	[NoTV, NoMac, iOS (27, 0), MacCatalyst (27, 0)]
	delegate void BEWebContentFilterEvaluateUrlWithMainFrameCallback (bool shouldBlock, [NullAllowed] NSData blockPageRepresentation);

	[NoTV, NoMac, iOS (26, 2), MacCatalyst (26, 2)]
	delegate void BEWebContentFilterAllowUrlCallback (bool allowed, [NullAllowed] NSError error);

	[NoTV, NoMac, iOS (27, 0), MacCatalyst (27, 0)]
	delegate void BEWebContentFilterRequestPermissionCallback (BEWebContentFilterPermissionDecision decision, [NullAllowed] NSError error);

	[NoTV, NoMac, iOS (26, 2), MacCatalyst (26, 2)]
	[BaseType (typeof (NSObject))]
	interface BEWebContentFilter {

		[Static]
		[Export ("shouldEvaluateURLs")]
		bool ShouldEvaluateUrls { get; }

		[Async (ResultTypeName = "BEWebContentFilterEvaluateUrlCandidates")]
		[Export ("evaluateURL:completionHandler:")]
		void EvaluateUrl (NSUrl url, BEWebContentFilterEvaluateUrlCallback completionHandler);

		[NoTV, NoMac, iOS (27, 0), MacCatalyst (27, 0)]
		[Async (ResultType = typeof (BEWebContentFilterEvaluateUrlWithMainFrameResult))]
		[Export ("evaluateURL:mainFrameURL:isMainFrame:completionHandler:")]
		void EvaluateUrl (NSUrl url, NSUrl mainFrameUrl, bool isMainFrame, BEWebContentFilterEvaluateUrlWithMainFrameCallback completionHandler);

		[Async]
		[Export ("allowURL:completionHandler:")]
		void AllowUrl (NSUrl url, BEWebContentFilterAllowUrlCallback completionHandler);

		[NoTV, NoMac, iOS (27, 0), MacCatalyst (27, 0)]
		[Async]
		[Export ("requestPermissionForURL:referrerURL:presentingView:completionHandler:")]
		void RequestPermission (NSUrl url, [NullAllowed] NSUrl referrerUrl, [NullAllowed] UIView presentingView, BEWebContentFilterRequestPermissionCallback completionHandler);
	}
}
