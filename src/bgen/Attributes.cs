using System.ComponentModel;
using System.Reflection;
using System.Text;

#nullable enable

//
// All the attributes in this file are compiled into two binaries:
// * Xamarin.*.Attributes.dll: this assembly references the platform assemblies (mscorlib, etc), and is used when compiling the API definition.
// * bgen-ikvm.exe: when compiled into the generator itself, the attributes are used as mock objects to load the corresponding attributes from Xamarin.*.Attributes.dll.
//

//
// ForcedTypeAttribute
//
// The ForcedTypeAttribute is used to enforce the creation of a managed type even
// if the returned unmanaged object does not match the type described in the binding definition.
//
// This is useful when the type described in a header does not match the returned type
// of the native method for example take the following Objective-C definition from NSURLSession:
//
//	- (NSURLSessionDownloadTask *)downloadTaskWithRequest:(NSURLRequest *)request
//
// It clearly states that it will return an NSURLSessionDownloadTask instance, but yet
// it returns a NSURLSessionTask, which is a superclass and thus not convertible to 
// NSURLSessionDownloadTask. Since we are in a type-safe context an InvalidCastException will happen.
//
// In order to comply with the header description and avoid the InvalidCastException, 
// the ForcedTypeAttribute is used.
//
//	[BaseType (typeof (NSObject), Name="NSURLSession")]
//	interface NSUrlSession {
//		[Export ("downloadTaskWithRequest:")]
//		[return: ForcedType]
//		NSUrlSessionDownloadTask CreateDownloadTask (NSUrlRequest request);
//	}
//
// The `ForcedTypeAttribute` also accepts a boolean value named `Owns` that is `false`
// by default `[ForcedType (owns: true)]`. The owns parameter could be used to follow
// the Ownership Policy[1] for Core Foundation objects.
//
// [1]: https://developer.apple.com/library/content/documentation/CoreFoundation/Conceptual/CFMemoryMgmt/Concepts/Ownership.html
//

[AttributeUsage (AttributeTargets.ReturnValue | AttributeTargets.Parameter | AttributeTargets.Property, AllowMultiple = false)]
public class ForcedTypeAttribute : Attribute {
	public ForcedTypeAttribute (bool owns = false)
	{
		Owns = owns;
	}
	public bool Owns;
}

/// <summary>Identifies a parameter that passes a pointer to a single blittable struct.</summary>
/// <remarks>
///   <para>Apply this attribute to a raw struct pointer or a <c>ref</c> or <c>out</c> struct parameter. It does not change the existing pointer or by-reference marshalling.</para>
///   <para>The struct must have sequential or explicit layout and contain only blittable fields. Parameters declared with <c>in</c> are not supported.</para>
/// </remarks>
[AttributeUsage (AttributeTargets.Parameter)]
public sealed class PointerAsStructAttribute : Attribute {
	/// <summary>Initializes an attribute that identifies a pointer to a single struct.</summary>
	public PointerAsStructAttribute ()
	{
	}
}

/// <summary>Marshals a one-dimensional array of blittable structs as a native buffer instead of an Objective-C array.</summary>
/// <remarks>
///   <para>Specify exactly one of <see cref="LengthFromParameter" />, <see cref="LengthFromMember" />, or <see cref="Length" /> to determine the number of elements the native method may access.</para>
///   <para>The generated wrapper pins the array for the synchronous call and checks that the specified length is nonnegative and does not exceed the array length. A prefix of the array is permitted. Native writes are visible in the managed array, and native code must not retain the pointer after returning.</para>
///   <para>Empty arrays are passed as null pointers. An array marked with <see cref="NullAllowedAttribute" /> may be null only when the specified length is zero.</para>
///   <para>This attribute supports outgoing methods and constructors, not protocols, models, synthetic types, callbacks, appearance methods, property accessors, asynchronous methods, or overridable methods. The element type must be a non-generic struct with sequential or explicit layout and blittable fields.</para>
/// </remarks>
[AttributeUsage (AttributeTargets.Parameter)]
public sealed class PointerAsArrayAttribute : Attribute {
	int length = -1;

	/// <summary>Initializes an attribute that marshals a struct array as a native buffer.</summary>
	public PointerAsArrayAttribute ()
	{
	}

	/// <summary>Gets or sets the name of the parameter that supplies the native buffer length.</summary>
	/// <value>The name of an integral parameter passed by value, or <see langword="null" /> when another length source is used.</value>
	public string? LengthFromParameter { get; set; }
	/// <summary>Gets or sets the name of the member that supplies the native buffer length.</summary>
	/// <value>The name of a readable integral property or field, or <see langword="null" /> when another length source is used.</value>
	/// <remarks>
	///   <para>The member is evaluated once per call. Static methods, constructors, and methods with an Objective-C initializer selector require a static member. A property's getter must be available wherever the binding method is available. Fields declared in the API definition must be constants. Member-derived lengths are not supported on categories.</para>
	/// </remarks>
	public string? LengthFromMember { get; set; }
	/// <summary>Gets or sets a constant native buffer length.</summary>
	/// <value>A nonnegative number of elements to pass, or the default value of <c>-1</c> when no constant length has been set.</value>
	/// <remarks>Explicitly setting a negative value is invalid. Use a named length source instead of setting this property when the length is not constant.</remarks>
	public int Length {
		get => length;
		set {
			length = value;
			HasLength = true;
		}
	}
	internal bool HasLength { get; private set; }
}

// Bypass the managed object cache for independently disposable return values.
[AttributeUsage (AttributeTargets.ReturnValue | AttributeTargets.Property)]
public class AlwaysReturnNewInstanceAttribute : Attribute {
}

#if !XAMCORE_5_0
// Used to flag a type as needing to be turned into a protocol on output for Unified
// For example:
//   [Protocolize, Wrap ("WeakDelegate")]
//   MyDelegate Delegate { get; set; }
//
// becomes:
//   IMyDelegate Delegate { get; set; }
//
// on the Unified API.
//
// Valid on return values and parameters
//
//
[Obsolete ("This attribute no longer has any effect; do not use")]
public class ProtocolizeAttribute : Attribute {
	public ProtocolizeAttribute ()
	{
		Version = 2;
	}

	public ProtocolizeAttribute (int version)
	{
		Version = version;
	}

	public int Version { get; set; }
}
#endif

// Used to mark if a type is not a wrapper type.
public class SyntheticAttribute : Attribute {
	public SyntheticAttribute () { }
}

public class NeedsAuditAttribute : Attribute {
	public NeedsAuditAttribute (string reason)
	{
		Reason = reason;
	}

	public string Reason { get; set; }
}

public class MarshalNativeExceptionsAttribute : Attribute {
}

public class RetainAttribute : Attribute {
	public RetainAttribute ()
	{
	}

	public RetainAttribute (string wrap)
	{
		WrapName = wrap;
	}
	public string? WrapName { get; set; }
}

[AttributeUsage (AttributeTargets.ReturnValue, AllowMultiple = false)]
public class ReleaseAttribute : Attribute {
}

[AttributeUsage (AttributeTargets.All, AllowMultiple = true)]
public class PostGetAttribute : Attribute {
	public PostGetAttribute (string name)
	{
		MethodName = name;
	}

	public string MethodName { get; set; }
}

public class BaseTypeAttribute : Attribute {
	public BaseTypeAttribute (Type t)
	{
		BaseType = t;
	}
	public Type BaseType { get; set; }
	public string? Name { get; set; }
	public Type []? Events { get; set; }
	public string []? Delegates { get; set; }
	public bool Singleton { get; set; }

	// If set, the code will keep a reference in the EnsureXXX method for
	// delegates and will clear the reference to the object in the method
	// referenced by KeepUntilRef.   Currently uses an ArrayList, so this
	// is not really designed as a workaround for systems that create
	// too many objects, but two cases in particular that users keep
	// trampling on: UIAlertView and UIActionSheet
	public string? KeepRefUntil { get; set; }

	public bool IsStubClass { get; set; }
}

/// <summary>Generates enumerable support for an Objective-C type that implements NSFastEnumeration.</summary>
/// <remarks>
///   <para>Apply this attribute to a class or protocol binding definition to generate typed and non-generic enumeration.</para>
///   <para>The native type must already implement NSFastEnumeration; this attribute does not add native protocol support.</para>
/// </remarks>
[AttributeUsage (AttributeTargets.Interface)]
public class NSFastEnumerationAttribute : Attribute {
	/// <summary>Uses <c>Foundation.NSObject</c> as the element type.</summary>
	public NSFastEnumerationAttribute ()
	{
	}

	/// <summary>Uses the specified native object or protocol type as the element type.</summary>
	/// <param name="elementType">The managed type of each enumerated object.</param>
	public NSFastEnumerationAttribute (Type elementType)
	{
		ElementType = elementType;
	}

	/// <summary>Uses a generic parameter of the binding as the element type.</summary>
	/// <param name="genericParameterName">The name of the generic element type parameter.</param>
	public NSFastEnumerationAttribute (string genericParameterName)
	{
		GenericParameterName = genericParameterName;
	}

	/// <summary>Gets the managed element type, or <see langword="null"/> when not specified.</summary>
	/// <value>The explicitly specified element type. When neither an element type nor a generic parameter name is specified, enumeration uses <c>Foundation.NSObject</c>.</value>
	public Type? ElementType { get; }

	/// <summary>Gets the generic element parameter name, or <see langword="null"/> when not specified.</summary>
	/// <value>The name of the binding's generic type parameter used for enumerated elements.</value>
	public string? GenericParameterName { get; }
}

//
// Used for methods that invoke other targets, not this.Handle
//
public class BindAttribute : Attribute {
	public BindAttribute (string sel)
	{
		Selector = sel;
	}
	public string Selector { get; set; }

	// By default [Bind] makes non-virtual methods
	public bool Virtual { get; set; }
}

public class WrapAttribute : Attribute {
	public WrapAttribute (string methodname, bool isVirtual = false)
	{
		MethodName = methodname;
		IsVirtual = isVirtual;
	}

	public string MethodName { get; set; }
	public bool IsVirtual { get; set; }
}

//
// This attribute is a convenience shorthand for settings the
// [EditorBrowsable (EditorBrowsableState.Advanced)] flags
//
public class AdvancedAttribute : Attribute {
	public AdvancedAttribute () { }
}

// When applied instructs the generator to call Release on the returned objects
// this happens when factory methods in Objective-C return objects with refcount=1
public class FactoryAttribute : Attribute {
	public FactoryAttribute () { }
}

// When applied, it instructs the generator to not use NSStrings for marshalling.
public class PlainStringAttribute : Attribute {
	public PlainStringAttribute () { }
}

public class AutoreleaseAttribute : Attribute {
	public AutoreleaseAttribute () { }
}

// When applied, the generator generates a check for the Handle being valid on the main object, to
// ensure that the user did not Dispose() the object.
//
// This is typically used in scenarios where the user might be tempted to dispose
// the object in a callback:
//
//     foo.FinishedDownloading += delegate { foo.Dispose (); }
//
// This would invalidate "foo" and force the code to return to a destroyed/freed
// object
public class CheckDisposedAttribute : Attribute {
	public CheckDisposedAttribute () { }
}

//
// When applied, instructs the generator to use this object as the
// target, instead of the implicit Handle Can only be used in methods
// that are [Bind] instead of [Export].
// Not supported for Unified API; use [Category] support instead for
// Objective-C categories (which will create extension methods).
//
public class TargetAttribute : Attribute {
	public TargetAttribute () { }
}

public class ProxyAttribute : Attribute {
	public ProxyAttribute () { }
}

// When applied to a member, generates the member as static
public class StaticAttribute : Attribute {
	public StaticAttribute () { }
}

[AttributeUsage (AttributeTargets.Method | AttributeTargets.Property)]
public class PropagateToSubclassesAttribute : Attribute {
}

// When applied to a type generate a partial class even if the type does not subclass NSObject
// useful for Core* types that declare Fields
public class PartialAttribute : Attribute {
	public PartialAttribute () { }
}

// flags the backing field for the property to with .NET's [ThreadStatic] property
public class IsThreadStaticAttribute : Attribute {
	public IsThreadStaticAttribute () { }
}

// When applied to a member, generates the member as static
// and passes IntPtr.Zero or null if the parameter is null
public class NullAllowedAttribute : Attribute {
	public NullAllowedAttribute () { }
}

// When applied to a method or property, flags the resulting generated code as internal
public class InternalAttribute : Attribute {
	public InternalAttribute () { }
}

#if !XAMCORE_5_0
// This is a conditional "Internal" method, that flags methods as internal only when
// compiling with Unified, otherwise, this is ignored.
//
// In addition, UnifiedInternal members automatically get an underscore after their name
// so [UnifiedInternal] void Foo(); becomes "Foo_()"
[Obsolete ("This attribute no longer has any effect; do no use")]
public class UnifiedInternalAttribute : Attribute {
	public UnifiedInternalAttribute () { }
}
#endif

// When applied to a method or property, flags the resulting generated code as internal
public sealed class ProtectedAttribute : Attribute {
}

// When this attribute is applied to the interface definition it will
// flag the default constructor as private.  This means that you can
// still instantiate object of this class internally from your
// extension file, but it just wont be accessible to users of your
// class.
public class PrivateDefaultCtorAttribute : DefaultCtorVisibilityAttribute {
	public PrivateDefaultCtorAttribute () : base (Visibility.Private) { }
}

public enum Visibility {
	Public,
	Protected,
	Internal,
	ProtectedInternal,
	Private,
	Disabled
}

// When this attribute is applied to the interface definition it will
// flag the default ctor with the corresponding visibility (or disabled
// altogether if Visibility.Disabled is used).
public class DefaultCtorVisibilityAttribute : Attribute {
	public DefaultCtorVisibilityAttribute (Visibility visibility)
	{
		this.Visibility = visibility;
	}

	public Visibility Visibility { get; set; }
}

// When this attribute is applied to the interface definition it will
// prevent the generator from producing the default constructor.
public class DisableDefaultCtorAttribute : DefaultCtorVisibilityAttribute {
	public DisableDefaultCtorAttribute () : base (Visibility.Disabled) { }
}

//
// If this attribute is applied to a property, we do not generate a
// backing field.   See bugzilla #3359 and Assistly 7032 for some
// background information
//
public class TransientAttribute : Attribute {
	public TransientAttribute () { }
}

// Used for mandatory methods that must be implemented in a [Model].
[AttributeUsage (AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Interface, AllowMultiple = true)]
public class AbstractAttribute : Attribute {
	public AbstractAttribute () { }
#if !XAMCORE_5_0
	// We don't generate extension methods for required members by default,
	// but we might have to in order to keep backwards compatibility for
	// members that switched from optional to required (because we used to
	// generate the extension method because the member was optional).
	public bool GenerateExtensionMethod { get; set; }
#endif
}

// Used for mandatory methods that must be implemented in a [Model].
public class OverrideAttribute : Attribute {
	public OverrideAttribute () { }
}

// Makes the result use the `new' attribtue
public class NewAttribute : Attribute {
	public NewAttribute () { }
}

// Makes the result sealed
public class SealedAttribute : Attribute {
	public SealedAttribute () { }
}

// Flags the object as being thread safe
public class ThreadSafeAttribute : Attribute {
	public ThreadSafeAttribute (bool safe = true)
	{
		Safe = safe;
	}

	public bool Safe { get; private set; }
}

// Marks a struct parameter/return value as requiring a certain alignment.
public class AlignAttribute : Attribute {
	public int Align { get; set; }
	public AlignAttribute (int align)
	{
		Align = align;
	}
	public int Bits {
		get {
			int bits = 0;
			int tmp = Align;
			while (tmp > 1) {
				bits++;
				tmp /= 2;
			}
			return bits;
		}
	}
}

//
// Indicates that this array should be turned into a params
//
[AttributeUsage (AttributeTargets.Parameter, AllowMultiple = false)]
public class ParamsAttribute : Attribute {
}

//
// When applied, flags the [Flags] as a notification and generates the
// code to strongly type the notification.
//
// This attribute can be applied multiple types, once of each kind of event
// arguments that you would want to consume.
//
// The type has information about the strong type notification, while the
// NotificationCenter if not null, indicates how to get the notification center.
//
// If you do not specify it, it will use NSNotificationCenter.DefaultCenter,
// you would typically use this to specify the code needed to get to it.
//
[AttributeUsage (AttributeTargets.Property, AllowMultiple = true)]
public class NotificationAttribute : Attribute {
	public NotificationAttribute (Type t) { Type = t; }
	public NotificationAttribute (Type t, string notificationCenter) { Type = t; NotificationCenter = notificationCenter; }
	public NotificationAttribute (string notificationCenter) { NotificationCenter = notificationCenter; }
	public NotificationAttribute () { }

	public Type? Type { get; set; }
	public string? NotificationCenter { get; set; }
}

//
// Applied to attributes in the notification EventArgs
// to generate code that merely probes for the existence of
// the key, instead of extracting a value out of the
// userInfo dictionary
//
[AttributeUsage (AttributeTargets.Property, AllowMultiple = true)]
public class ProbePresenceAttribute : Attribute {
	public ProbePresenceAttribute () { }
}

public class EventArgsAttribute : Attribute {
	public EventArgsAttribute (string s)
	{
		ArgName = s;
	}
	public EventArgsAttribute (string s, bool skip)
	{
		ArgName = s;
		SkipGeneration = skip;
	}
	public EventArgsAttribute (string s, bool skip, bool fullname)
	{
		ArgName = s;
		SkipGeneration = skip;
		FullName = fullname;
	}

	public string ArgName { get; set; }
	public bool SkipGeneration { get; set; }
	public bool FullName { get; set; }
	public string? XmlDocs { get; set; }
}

//
// Used to specify the delegate type that will be created when
// the generator creates the delegate properties on the host
// class that holds events
//
// example:
// interface SomeDelegate {
//     [Export ("foo"), DelegateName ("GetBoolean"), DefaultValue (false)]
//     bool Confirm (Some source);
//
public class DelegateNameAttribute : Attribute {
	public DelegateNameAttribute (string s)
	{
		Name = s;
	}

	public string Name { get; set; }
}

//
// Used to specify the delegate property name that will be created when
// the generator creates the delegate property on the host
// class that holds events.
//
// This is really useful when you have two overload methods that makes
// sense to keep them named as is but you want to expose them in the host class
// with a better given name.
//
// example:
// interface SomeDelegate {
//     [Export ("foo"), DelegateApiName ("Confirmation"), DelegateName ("Func<bool>"), DefaultValue (false)]
//     bool Confirm (Some source);
// }
//
// Generates property in the host class:
//	Func<bool> Confirmation { get; set; }
//
//
public class DelegateApiNameAttribute : Attribute {
	public DelegateApiNameAttribute (string apiName)
	{
		Name = apiName;
	}

	public string Name { get; set; }
}

public class EventNameAttribute : Attribute {
	public EventNameAttribute (string s)
	{
		EvtName = s;
	}
	public string EvtName { get; set; }
}

public class DefaultValueAttribute : Attribute {
	public DefaultValueAttribute (object? o)
	{
		Default = o;
	}
	public object? Default { get; set; }
}

public class DefaultValueFromArgumentAttribute : Attribute {
	public DefaultValueFromArgumentAttribute (string s)
	{
		Argument = s;
	}
	public string Argument { get; set; }
}

public class NoDefaultValueAttribute : Attribute {
}

// Attribute used to mark those methods that will be ignored when
// generating C# events, there are several situations in which using
// this attribute makes sense:
// 1. when there are overloaded methods. This means that we can mark
//    the default overload to be used in the events.
// 2. whe some of the methods should not be exposed as events.
public class IgnoredInDelegateAttribute : Attribute {
}

#if !XAMCORE_5_0
// This attribute is obsolete and has no effect. Zero-copy string marshaling is no longer supported.
[Obsolete ("Zero-copy string marshaling is no longer supported. This attribute has no effect.")]
[AttributeUsage (AttributeTargets.Property | AttributeTargets.Parameter, AllowMultiple = true)]
public class DisableZeroCopyAttribute : Attribute {
	public DisableZeroCopyAttribute () { }
}
#endif

// Apply this attribute to methods that need a custom binding method.
//
// This is usually required for methods that take SIMD types
// (vector_floatX, vector_intX, etc).
//
// Workflow:
// * Add the attribute to the method or property accessor in question:
//   [MarshalDirective (NativePrefix = "xamarin_simd__", Library = "__Internal")]
// * Rebuild the class libraries, and build the dontlink tests for device.
// * You'll most likely get a list of unresolved externals, each mentioning
//   a different objc_msgSend* signature (if not, you're done).
// * Add the signature to runtime/bindings-generator.cs:GetFunctionData,
//   and rebuild runtime/.
//   * It is not necessary to add overloads for the super and stret 
//     variations of objc_msgSend, those are created automatically.
// * Rebuild dontlink for device again, making sure the new signature is
//   detected.
// * Make sure to build all variants of dontlink (classic, 32bit, 64bit),
//   since the set of signatures may differ.
//
// This is only for internal use (for now at least).
//
[AttributeUsage (AttributeTargets.Method)]
public class MarshalDirectiveAttribute : Attribute {
	public string? NativePrefix { get; set; }
	public string? NativeSuffix { get; set; }
	public string? Library { get; set; }
}

#if !XAMCORE_5_0
// This attribute is obsolete and has no effect. Zero-copy string marshaling is no longer supported.
[Obsolete ("Zero-copy string marshaling is no longer supported. This attribute has no effect.")]
[AttributeUsage (AttributeTargets.Assembly | AttributeTargets.Method | AttributeTargets.Interface, AllowMultiple = true)]
public class ZeroCopyStringsAttribute : Attribute {
}
#endif

[AttributeUsage (AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = true)]
public class SnippetAttribute : Attribute {
	public SnippetAttribute (string s)
	{
		Code = s;
	}
	public string Code { get; set; }

	public bool Optimizable { get; set; }
}

//
// PreSnippet code is inserted after the parameters have been validated/marshalled
// Adding this attribute will, by default, make the method non-optimizable by the SDK tools
// 
public class PreSnippetAttribute : SnippetAttribute {
	public PreSnippetAttribute (string s) : base (s) { }
}

//
// PrologueSnippet code is inserted before any code is generated
// Adding this attribute will, by default, make the method non-optimizable by the SDK tools
// 
public class PrologueSnippetAttribute : SnippetAttribute {
	public PrologueSnippetAttribute (string s) : base (s) { }
}

//
// PostSnippet code is inserted before returning, before paramters are disposed/released
// Adding this attribute will, by default, make the method non-optimizable by the SDK tools
// 
public class PostSnippetAttribute : SnippetAttribute {
	public PostSnippetAttribute (string s) : base (s) { }
}

/// <summary>Inserts code at the start of every generated instance constructor, after the base constructor returns.</summary>
[AttributeUsage (AttributeTargets.Interface, AllowMultiple = true)]
public class ConstructorSnippetAttribute : SnippetAttribute {
	/// <summary>Creates a constructor snippet.</summary>
	/// <param name="code">The code to insert. It must tolerate constructor chaining on the same instance.</param>
	public ConstructorSnippetAttribute (string code) : base (code) { }
}

//
// Code to run from a generated Dispose method, before any generated code is executed
// Adding this attribute will, by default, make the method non-optimizable by the SDK tools
//
[AttributeUsage (AttributeTargets.Interface, AllowMultiple = true)]
public class DisposeAttribute : SnippetAttribute {
	public DisposeAttribute (string s) : base (s) { }
}

//
// This attribute is used to flag properties that should be exposed on the strongly typed
// nested Appearance class.   It is usually a superset of what Apple has labeled with
// UI_APPEARANCE_SELECTOR because they do support more selectors than those flagged in
// the UIAppearance proxies, so we must label all the options.   This will be a list that
// is organically grown as we find them
//
[AttributeUsage (AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = false)]
public class AppearanceAttribute : Attribute {
	public AppearanceAttribute () { }
}

//
// Apply this attribute to a class to add methods that in Objective-C
// are added as categories
//
// Use the BaseType attribute to reference which class this is extending
//
// Like this:
//   [Category]
//   [BaseType (typeof (UIView))]
//   interface UIViewExtensions {
//     [Export ("method_in_the_objective_c_category")]
//     void ThisWillBecome_a_c_sharp_extension_method_in_class_UIViewExtensions ();
// }
[AttributeUsage (AttributeTargets.Interface, AllowMultiple = false)]
public class CategoryAttribute : Attribute {
	public CategoryAttribute () { }
}

#if !XAMCORE_5_0 // we already have this attribute in the platform assembly, no need for it here too
//
// Apply this attribute when an `init*` selector is decorated with NS_DESIGNATED_INITIALIZER
//
[AttributeUsage (AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = false)]
public class DesignatedInitializerAttribute : Attribute {
	public DesignatedInitializerAttribute ()
	{
	}
}
#endif // !XAMCORE_5_0

/// <summary>Apply this attribute to a binding constructor (or a binding init method) to
/// generate a static factory method (instead of a public constructor) from a failable
/// Objective-C initializer.</summary>
/// <remarks>
///   <para>When this attribute is applied to a binding constructor, the generator will:</para>
///   <list type="number">
///     <item><description>Emit the constructor as <c>internal</c> (hiding it from the public API).</description></item>
///     <item><description>Emit a <c>public static</c> factory method (named <see cref="MethodName" />) with the same parameters as the constructor.</description></item>
///   </list>
///   <para>The attribute can also be applied to a binding init method that is not a
///   <c>Constructor</c> (a method that returns <see cref="ObjCRuntime.NativeHandle" /> and is exported to an
///   <c>init</c> selector). This is useful when a native class has two failable initializers with
///   the same managed signature, which can't both be bound as constructors (C# doesn't allow two
///   constructors with identical parameter types). In that case the generator emits an internal
///   backing helper (prefixed with an underscore) and a <c>public static</c> factory method named after
///   the binding method. When applied to a named init method, the <see cref="MethodName" /> property
///   must not be set (the binding method's own name is used instead); doing so is an error.</para>
///   <para>If the initializer's return value is nullable (annotated with <c>[return: NullAllowed]</c>), the factory method returns a nullable value and returns <see langword="null" /> when the native initializer fails (returns nil). Otherwise the factory method returns a non-nullable value.</para>
///   <para>The selector must be an Objective-C <c>init</c> selector: either <c>init</c> or a selector that starts with <c>init</c> followed by an uppercase letter (e.g. <c>initWithName:</c>).</para>
///   <example>
///   <code language="csharp"><![CDATA[
///   // As a constructor (default factory name "Create"):
///   [Export ("initWithUUID:qualifierData:")]
///   [FactoryMethod ("Create")]
///   [return: NullAllowed]
///   NativeHandle Constructor (NSUuid uuid, NSData qualifierData);
///
///   // As named methods, for two initializers with the same managed signature:
///   [Export ("initWithFoo:")]
///   [FactoryMethod]
///   [return: NullAllowed]
///   NativeHandle CreateWithFoo (nint foo);
///
///   [Export ("initWithBar:")]
///   [FactoryMethod]
///   [return: NullAllowed]
///   NativeHandle CreateWithBar (nint bar);
///   ]]></code>
///   </example>
/// </remarks>
[AttributeUsage (AttributeTargets.Method, AllowMultiple = false)]
public class FactoryMethodAttribute : Attribute {
	/// <summary>The name of the generated factory method. When not specified, it defaults to
	/// <c>Create</c> for a constructor, or to the name of the binding method for a named init method.</summary>
	public string? MethodName { get; set; }

	/// <summary>Create a new <see cref="FactoryMethodAttribute" />. The factory method name defaults to
	/// <c>Create</c> for a constructor, or to the name of the binding method for a named init method.</summary>
	public FactoryMethodAttribute ()
	{
	}

	/// <summary>Create a new <see cref="FactoryMethodAttribute" /> whose factory method has the specified name.</summary>
	/// <param name="methodName">The name of the generated factory method.</param>
	public FactoryMethodAttribute (string methodName)
	{
		MethodName = methodName;
	}
}

//
// Apple this attribute to ObjC types where the default `init` selector 
// is decorated with `NS_DESIGNATED_INITIALIZER`
//
// The generator will produce a `[DesignatedInitializer]` when generating the
// default constructor when `[DesignatedDefaultCtor]` is present on the type
//
[AttributeUsage (AttributeTargets.Interface, AllowMultiple = false)]
public class DesignatedDefaultCtorAttribute : Attribute {
	public DesignatedDefaultCtorAttribute ()
	{
	}
}

//
// Apply this attribute to a method that you want an async version of a callback method.
//
// Use the ResultType or ResultTypeName attribute to describe any composite value to be by the Task object.
// Use MethodName to customize the name of the generated method
//
// Note that this only supports the case where the callback is the last parameter of the method.
//
// Like this:
//[Export ("saveAccount:withCompletionHandler:")] [Async]
//void SaveAccount (ACAccount account, ACAccountStoreSaveCompletionHandler completionHandler);
// }
[AttributeUsage (AttributeTargets.Method, AllowMultiple = false)]
public class AsyncAttribute : Attribute {

	//This will automagically generate the async method.
	//This works with 4 kinds of callbacks: (), (NSError), (result), (result, NSError)
	public AsyncAttribute () { }

	//This works with 2 kinds of callbacks: (...) and (..., NSError).
	//Parameters are passed in order to a constructor in resultType
	public AsyncAttribute (Type resultType)
	{
		ResultType = resultType;
	}

	//This works with 2 kinds of callbacks: (...) and (..., NSError).
	//Parameters are passed in order to a result type that is automatically created if size > 1
	//The generated method is named after the @methodName
	public AsyncAttribute (string methodName)
	{
		MethodName = methodName;
	}

	public Type? ResultType { get; set; }
	public string? MethodName { get; set; }
	public string? ResultTypeName { get; set; }
	public string? PostNonResultSnippet { get; set; }
	public string? XmlDocs { get; set; }
	public string? XmlDocsWithOutParameter { get; set; }
}

//
// When this attribute is applied to an interface, it directs the generator to
// create a strongly typed DictionaryContainer for the specified fields.
//
// The constructor argument is the name of the type that contains the keys to lookup
//
// If an export attribute is present, if the value contains a dot,
// then the the value of the export is used to lookup the keyname.  If
// there is no dot present, then this prefixes the value with the
// typeWithKeys value.  If it is not, then the value is inferred as
// being the result of typeWithKeys.\(propertyName\)Key
//
// For example:
//
//  [StrongDictionary ("foo")] interface X { [Export ("bar")] string Bar;
//  This looks up in foo.bar
//
//  [StrongDictionary ("foo")] interface X { [Export ("bar.baz")] string Bar;
//  This looks up in bar.baz
//
//  [StrongDictionary ("foo")] interface X { string Bar; }
//  This looks up in foo.BarKey
//
// The parameterless ctor can be applied to individual property members of
// a DictionaryContainer to instruct the generator that the property is another
// DictionaryContainer and generate the necessary code to handle it.
//
// For Example
//  [StrongDictionary ("FooOptionsKeys")]
//  interface FooOptions {
//
//      [StrongDictionary]
//	    BarOptions BarDictionary { get; set; }
//  }
//
[AttributeUsage (AttributeTargets.Interface | AttributeTargets.Property, AllowMultiple = false)]
public class StrongDictionaryAttribute : Attribute {
	public StrongDictionaryAttribute ()
	{
	}
	public StrongDictionaryAttribute (string typeWithKeys)
	{
		TypeWithKeys = typeWithKeys;
		Suffix = "Key";
	}
	public string? TypeWithKeys;
	public string? Suffix;
}

//
// When this attribtue is applied to a property, currently it merely adds
// a DebuggerBrowsable(Never) to the property, to prevent a family of crashes
//
[AttributeUsage (AttributeTargets.Property, AllowMultiple = false)]
public class OptionalImplementationAttribute : Attribute {
	public OptionalImplementationAttribute () { }
}

//
// Use this attribute if some definitions are required at definition-compile
// time but when you need the final binding assembly to include your own
// custom implementation
//
[AttributeUsage (AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = false)]
public class ManualAttribute : Attribute {
	public ManualAttribute () { }
}

[AttributeUsage (AttributeTargets.Interface)]
public class CoreImageFilterAttribute : Attribute {

	public CoreImageFilterAttribute ()
	{
		// default is public - will be skipped for abstract types
		DefaultCtorVisibility = MethodAttributes.Public;

		IntPtrCtorVisibility = MethodAttributes.PrivateScope;

		// not needed by default, automatically `protected` if the type is abstract
		StringCtorVisibility = MethodAttributes.PrivateScope;
	}

	public MethodAttributes DefaultCtorVisibility { get; set; }

	public MethodAttributes IntPtrCtorVisibility { get; set; }

	public MethodAttributes StringCtorVisibility { get; set; }
}

[AttributeUsage (AttributeTargets.Property)]
public class CoreImageFilterPropertyAttribute : Attribute {

	public CoreImageFilterPropertyAttribute (string name)
	{
		Name = name;
	}

	public string Name { get; private set; }
}

// If the enum is used to represent error code then this attribute can be used to
// generate an extension type that will return the associated error domain based
// on the field name (given as a parameter)
[AttributeUsage (AttributeTargets.Enum)]
public class ErrorDomainAttribute : Attribute {

	public ErrorDomainAttribute (string domain)
	{
		ErrorDomain = domain;
	}

	public ErrorDomainAttribute (string domain, string libraryName)
	{
		ErrorDomain = domain;
		LibraryName = libraryName;
	}

	public string ErrorDomain { get; set; }
	public string? LibraryName { get; set; }
}

[AttributeUsage (AttributeTargets.Field)]
public class DefaultEnumValueAttribute : Attribute {

	public DefaultEnumValueAttribute ()
	{
	}
}

/// <summary>This attribute is used to specify the type of the backing field for strongly typed enums.</summary>
[AttributeUsage (AttributeTargets.Enum)]
public class BackingFieldTypeAttribute : Attribute {

	public BackingFieldTypeAttribute (Type type)
	{
		BackingFieldType = type;
	}

	public Type BackingFieldType { get; set; }
#if !XAMCORE_5_0
	[EditorBrowsable (EditorBrowsableState.Never)]
	public string? GetConstantMethodName { get; set; }
#endif
}

//
// This prevents the generator from generating the managed proxy to
// the method being called, this is done when we are interested in
// the side effects of the binding of the method, rather than the
// method itself -- for security for example, we generate the
// proxy code for invoking blocks and callbacks to blocks
// see security.cs for an example
[AttributeUsage (AttributeTargets.Method)]
public class NoMethodAttribute : Attribute {
}

/// <summary>This enum is used to specify the type of availability information in an <see cref="AvailabilityBaseAttribute" />.</summary>
public enum AvailabilityKind {
	/// <summary>The <see cref="AvailabilityBaseAttribute" /> specifies when an API was introduced.</summary>
	Introduced,
	/// <summary>The <see cref="AvailabilityBaseAttribute" /> specifies when an API was deprecated.</summary>
	Deprecated,
	/// <summary>The <see cref="AvailabilityBaseAttribute" /> specifies when an API was obsoleted.</summary>
	Obsoleted,
	/// <summary>The <see cref="AvailabilityBaseAttribute" /> specifies when an API became unavailable.</summary>
	Unavailable,
}

/// <summary>Describes the availability of a member or type.</summary>
/// <remarks>
///   <para>This attribute is used to annotate when a type or member of a type was introduced, deprecated, obsolete or is unavailable. This is done on a per-platform basis (one attribute per platform, which can be either iOS, tvOS, watchOS or macOS).</para>
///   <para>The information is only accurate for active versions of the operating systems, the information is removed as soon as operating systems are deprecated or no longer supported by Apple.</para>
///   <para>It is the managed equivalent of Clang's availability __attribute__, which is the underlying mechanism that Apple uses to perform these annotations.</para>
/// </remarks>
[AttributeUsage (
	AttributeTargets.Assembly |
	AttributeTargets.Class |
	AttributeTargets.Constructor |
	AttributeTargets.Delegate |
	AttributeTargets.Enum |
	AttributeTargets.Event |
	AttributeTargets.Field |
	AttributeTargets.Interface |
	AttributeTargets.Method |
	AttributeTargets.Property |
	AttributeTargets.Struct,
	AllowMultiple = true
)]
public abstract class AvailabilityBaseAttribute : Attribute {
	/// <summary>The type of availability information this attribute contains.</summary>
	/// <value>The type of availability information this attribute contains.</value>
	/// <remarks>
	///     <para>The type of availability information specifies whether the version in the attribute applies to when the API was introduced, deprecated, obsoleted or became unavailable.</para>
	/// </remarks>
	public AvailabilityKind AvailabilityKind { get; private set; }

	/// <summary>The platform this availability attribute applies to.</summary>
	/// <value>The platform this availability attribute applies to.</value>
	public PlatformName Platform { get; private set; }

	/// <summary>The version when the API was introduced, deprecated, obsoleted or became unavailable.</summary>
	/// <value>The version when the API was introduced, deprecated, obsoleted or became unavailable.</value>
	public Version? Version { get; private set; }

	/// <summary>Additional information related to the availability information.</summary>
	/// <value>Additional information related to the availability information.</value>
	/// <remarks>
	///     <para>This is typically used to recommend other API when something is deprecated or obsoleted.</para>
	/// </remarks>
	public string? Message { get; private set; }

	internal AvailabilityBaseAttribute ()
	{
	}

	internal AvailabilityBaseAttribute (
		AvailabilityKind availabilityKind,
		PlatformName platform,
		Version? version,
		string? message)
	{
		AvailabilityKind = availabilityKind;
		Platform = platform;
		Version = version;
		Message = message;
	}

	void GenerateUnsupported (StringBuilder builder)
	{
		builder.Append ("[UnsupportedOSPlatform (\"");
		GeneratePlatformNameAndVersion (builder);
		builder.Append ("\"");
		if (!String.IsNullOrEmpty (Message))
			builder.Append (", \"").Append (Message).Append ('"');

		builder.AppendLine (")]");
	}

	void GenerateDeprecated (StringBuilder builder)
	{
		builder.Append ("[ObsoletedOSPlatform (\"");
		GeneratePlatformNameAndVersion (builder);
		builder.Append ("\"");
		if (!String.IsNullOrEmpty (Message))
			builder.Append (", \"").Append (Message).Append ('"');
		builder.AppendLine (")]");
	}

	void GenerateSupported (StringBuilder builder)
	{
		builder.Append ("[SupportedOSPlatform (\"");
		GeneratePlatformNameAndVersion (builder, skipMinVersion: true);
		builder.AppendLine ("\")]");
	}

	void GeneratePlatformNameAndVersion (StringBuilder builder, bool skipMinVersion = false)
	{
		switch (Platform) {
		case PlatformName.iOS:
			builder.Append ("ios");
			break;
		case PlatformName.TvOS:
			builder.Append ("tvos");
			break;
		case PlatformName.WatchOS:
			builder.Append ("watchos");
			break;
		case PlatformName.MacOSX:
			builder.Append ("macos"); // no 'x'
			break;
		case PlatformName.MacCatalyst:
			builder.Append ("maccatalyst");
			break;
		default:
			throw new NotSupportedException ($"Unknown platform: {Platform}");
		}

		if (Version is null)
			return;

#if BGENERATOR
		// If the version is less than or equal to the min version for the platform in question,
		// the version is redundant, so just skip it.
		if (skipMinVersion && Version <= Xamarin.SdkVersions.GetMinVersion (Platform.AsApplePlatform ()))
			return;
#endif

		builder.Append (Version.ToString (Version.Build >= 0 ? 3 : 2));
	}

	/// <summary>Returns a human readable version of the availability attribute.</summary>
	/// <returns>A human readable version of the availability attribute.</returns>
	public override string ToString ()
	{
		var builder = new StringBuilder ();
		switch (AvailabilityKind) {
		case AvailabilityKind.Introduced:
			GenerateSupported (builder);
			break;
		case AvailabilityKind.Deprecated:
			GenerateDeprecated (builder);
			break;
		case AvailabilityKind.Obsoleted:
			GenerateUnsupported (builder);
			break;
		case AvailabilityKind.Unavailable:
			GenerateUnsupported (builder);
			break;
		}
		return builder.ToString ();
	}
}

/// <summary>Attribute indicating when an API was first introduced on a specific platform.</summary>
public class IntroducedAttribute : AvailabilityBaseAttribute {
	/// <summary>Initializes a new availability attribute specifying that the API exists on the specified platform.</summary>
	/// <param name="platform">The platform this availability attribute applies to.</param>
	/// <param name="message">Additional information related to the availability information.</param>
	public IntroducedAttribute (PlatformName platform, string? message = null)
		: base (AvailabilityKind.Introduced, platform, null, message)
	{
	}

	/// <summary>Initializes a new availability attribute specifying when the API was introduced on the specified platform.</summary>
	/// <param name="platform">The platform this availability attribute applies to.</param>
	/// <param name="majorVersion">The major version.</param>
	/// <param name="minorVersion">The minor version.</param>
	/// <param name="message">Additional information related to the availability information.</param>
	public IntroducedAttribute (PlatformName platform, int majorVersion, int minorVersion, string? message = null)
		: base (AvailabilityKind.Introduced, platform, new Version (majorVersion, minorVersion), message)
	{
	}

	/// <summary>Initializes a new availability attribute specifying when the API was introduced on the specified platform.</summary>
	/// <param name="platform">The platform this availability attribute applies to.</param>
	/// <param name="majorVersion">The major version.</param>
	/// <param name="minorVersion">The minor version.</param>
	/// <param name="subminorVersion">The subminor version.</param>
	/// <param name="message">Additional information related to the availability information.</param>
	public IntroducedAttribute (PlatformName platform, int majorVersion, int minorVersion, int subminorVersion, string? message = null)
		: base (AvailabilityKind.Introduced, platform, new Version (majorVersion, minorVersion, subminorVersion), message)
	{
	}
}

/// <summary>Attribute indicating when an API was deprecated on a specific platform.</summary>
public sealed class DeprecatedAttribute : AvailabilityBaseAttribute {
	/// <summary>Initializes a new availability attribute specifying that an API is deprecated on the specified platform.</summary>
	/// <param name="platform">The platform this availability attribute applies to.</param>
	/// <param name="message">Additional information related to the availability information.</param>
	public DeprecatedAttribute (PlatformName platform, string? message = null)
		: base (AvailabilityKind.Deprecated, platform, null, message)
	{
	}

	/// <summary>Initializes a new availability attribute specifying when the API was deprecated on the specified platform.</summary>
	/// <param name="platform">The platform this availability attribute applies to.</param>
	/// <param name="majorVersion">The major version.</param>
	/// <param name="minorVersion">The minor version.</param>
	/// <param name="message">Additional information related to the availability information.</param>
	public DeprecatedAttribute (PlatformName platform, int majorVersion, int minorVersion, string? message = null)
		: base (AvailabilityKind.Deprecated, platform, new Version (majorVersion, minorVersion), message)
	{
	}

	/// <summary>Initializes a new availability attribute specifying when the API was deprecated on the specified platform.</summary>
	/// <param name="platform">The platform this availability attribute applies to.</param>
	/// <param name="majorVersion">The major version.</param>
	/// <param name="minorVersion">The minor version.</param>
	/// <param name="subminorVersion">The subminor version.</param>
	/// <param name="message">Additional information related to the availability information.</param>
	public DeprecatedAttribute (PlatformName platform, int majorVersion, int minorVersion, int subminorVersion, string? message = null)
		: base (AvailabilityKind.Deprecated, platform, new Version (majorVersion, minorVersion, subminorVersion), message)
	{
	}
}

/// <summary>Attribute indicating when an API was obsoleted on a specific platform.</summary>
public sealed class ObsoletedAttribute : AvailabilityBaseAttribute {
	/// <summary>Initializes a new availability attribute specifying that an API is obsolete on the specified platform.</summary>
	/// <param name="platform">The platform this availability attribute applies to.</param>
	/// <param name="message">Additional information related to the availability information.</param>
	public ObsoletedAttribute (PlatformName platform, string? message = null)
		: base (AvailabilityKind.Obsoleted, platform, null, message)
	{
	}

	/// <summary>Initializes a new availability attribute specifying when the API was obsoleted on the specified platform.</summary>
	/// <param name="platform">The platform this availability attribute applies to.</param>
	/// <param name="majorVersion">The major version.</param>
	/// <param name="minorVersion">The minor version.</param>
	/// <param name="message">Additional information related to the availability information.</param>
	public ObsoletedAttribute (PlatformName platform, int majorVersion, int minorVersion, string? message = null)
		: base (AvailabilityKind.Obsoleted, platform, new Version (majorVersion, minorVersion), message)
	{
	}

	/// <summary>Initializes a new availability attribute specifying when the API was obsoleted on the specified platform.</summary>
	/// <param name="platform">The platform this availability attribute applies to.</param>
	/// <param name="majorVersion">The major version.</param>
	/// <param name="minorVersion">The minor version.</param>
	/// <param name="subminorVersion">The subminor version.</param>
	/// <param name="message">Additional information related to the availability information.</param>
	public ObsoletedAttribute (PlatformName platform, int majorVersion, int minorVersion, int subminorVersion, string? message = null)
		: base (AvailabilityKind.Obsoleted, platform, new Version (majorVersion, minorVersion, subminorVersion), message)
	{
	}
}

/// <summary>Attribute indicating when an API was removed from a specific platform.</summary>
public class UnavailableAttribute : AvailabilityBaseAttribute {
	/// <summary>Initializes a new availability attribute specifying that an API no longer exists on the specified platform.</summary>
	/// <param name="platform">The platform this availability attribute applies to.</param>
	/// <param name="message">Additional information related to the availability information.</param>
	public UnavailableAttribute (PlatformName platform, string? message = null)
		: base (AvailabilityKind.Unavailable, platform, null, message)
	{
	}
}

/// <summary>Attribute indicating when an API was first introduced in tvOS.</summary>
[AttributeUsage (AttributeTargets.All, AllowMultiple = false)]
public sealed class TVAttribute : IntroducedAttribute {
	/// <summary>Initializes a new availability attribute for tvOS with the specified architecture, major and minor versions.</summary>
	/// <param name="major">The major version number.</param>
	/// <param name="minor">The minor version number.</param>
	public TVAttribute (byte major, byte minor)
		: base (PlatformName.TvOS, (int) major, (int) minor)
	{
	}

	/// <summary>Initializes a new availability attribute for tvOS with the specified architecture, major, minor and subminor versions.</summary>
	/// <param name="major">The major version number.</param>
	/// <param name="minor">The minor version number.</param>
	/// <param name="subminor">The subminor version number.</param>
	public TVAttribute (byte major, byte minor, byte subminor)
		: base (PlatformName.TvOS, (int) major, (int) minor, subminor)
	{
	}
}

#if !XAMCORE_5_0
[Obsolete ("Do not use, watchOS is not supported in .NET")]
[AttributeUsage (AttributeTargets.All, AllowMultiple = false)]
public sealed class WatchAttribute : IntroducedAttribute {
	public WatchAttribute (byte major, byte minor)
		: base (PlatformName.WatchOS, (int) major, (int) minor)
	{
	}

	public WatchAttribute (byte major, byte minor, byte subminor)
		: base (PlatformName.WatchOS, (int) major, (int) minor, subminor)
	{
	}
}
#endif // XAMCORE_5_0

[AttributeUsage (AttributeTargets.All, AllowMultiple = false)]
public sealed class MacCatalystAttribute : IntroducedAttribute {
	public MacCatalystAttribute (byte major, byte minor)
		: base (PlatformName.MacCatalyst, (int) major, (int) minor)
	{
	}

	public MacCatalystAttribute (byte major, byte minor, byte subminor)
		: base (PlatformName.MacCatalyst, (int) major, (int) minor, subminor)
	{
	}
}

[AttributeUsage (AttributeTargets.All, AllowMultiple = false)]
public sealed class MacAttribute : IntroducedAttribute {
	public MacAttribute (byte major, byte minor)
		: base (PlatformName.MacOSX, (int) major, (int) minor)
	{
	}

	public MacAttribute (byte major, byte minor, byte subminor)
		: base (PlatformName.MacOSX, (int) major, (int) minor, subminor)
	{
	}
}

[AttributeUsage (AttributeTargets.All, AllowMultiple = false)]
public sealed class iOSAttribute : IntroducedAttribute {
	public iOSAttribute (byte major, byte minor)
		: base (PlatformName.iOS, (int) major, (int) minor)
	{
	}

	public iOSAttribute (byte major, byte minor, byte subminor)
		: base (PlatformName.iOS, (int) major, (int) minor, subminor)
	{
	}
}

[AttributeUsage (AttributeTargets.All, AllowMultiple = false)]
public sealed class NoMacAttribute : UnavailableAttribute {
	public NoMacAttribute ()
		: base (PlatformName.MacOSX)
	{
	}
}

/// <summary>Attribute indicating that an API is not available on iOS.</summary>
[AttributeUsage (AttributeTargets.All, AllowMultiple = false)]
public sealed class NoiOSAttribute : UnavailableAttribute {
	/// <summary>Initializes a new availability attribute specifying that the API is not available on iOS.</summary>
	public NoiOSAttribute ()
		: base (PlatformName.iOS)
	{
	}
}

#if !XAMCORE_5_0
[Obsolete ("Do not use, watchOS is not supported in .NET")]
[AttributeUsage (AttributeTargets.All, AllowMultiple = false)]
public sealed class NoWatchAttribute : UnavailableAttribute {
	public NoWatchAttribute ()
		: base (PlatformName.WatchOS)
	{
	}
}
#endif // XAMCORE_5_0

/// <summary>Attribute indicating that an API is not available on tvOS.</summary>
[AttributeUsage (AttributeTargets.All, AllowMultiple = false)]
public sealed class NoTVAttribute : UnavailableAttribute {
	/// <summary>Initializes a new availability attribute specifying that the API is not available on tvOS.</summary>
	public NoTVAttribute ()
		: base (PlatformName.TvOS)
	{
	}
}

/// <summary>Attribute indicating that an API is not available on macOS.</summary>
[AttributeUsage (AttributeTargets.All, AllowMultiple = false)]
public sealed class NoMacCatalystAttribute : UnavailableAttribute {
	/// <summary>Initializes a new availability attribute specifying that the API is not available on macOS.</summary>
	public NoMacCatalystAttribute ()
		: base (PlatformName.MacCatalyst)
	{
	}
}

enum Platform : ulong {
	None = 0x0,
	// Processed in generator-attribute-manager.cs
	//            0xT000000000MMmmss
	iOS_Version = 0x0000000000ffffff,
	iOS_2_0 = 0x0000000000020000,
	iOS_2_2 = 0x0000000000020200,
	iOS_3_0 = 0x0000000000030000,
	iOS_3_1 = 0x0000000000030100,
	iOS_3_2 = 0x0000000000030200,
	iOS_4_0 = 0x0000000000040000,
	iOS_4_1 = 0x0000000000040100,
	iOS_4_2 = 0x0000000000040200,
	iOS_4_3 = 0x0000000000040300,
	iOS_5_0 = 0x0000000000050000,
	iOS_5_1 = 0x0000000000050100,
	iOS_6_0 = 0x0000000000060000,
	iOS_6_1 = 0x0000000000060100,
	iOS_7_0 = 0x0000000000070000,
	iOS_7_1 = 0x0000000000070100,
	iOS_8_0 = 0x0000000000080000,
	iOS_8_1 = 0x0000000000080100,
	iOS_8_2 = 0x0000000000080200,
	iOS_8_3 = 0x0000000000080300,
	iOS_8_4 = 0x0000000000080400,
	iOS_9_0 = 0x0000000000090000,
	iOS_9_1 = 0x0000000000090100,
	iOS_9_2 = 0x0000000000090200,
	iOS_9_3 = 0x0000000000090300,
	iOS_10_0 = 0x00000000000a0000,
	iOS_11_0 = 0x00000000000b0000,

	//            0xT000000000MMmmss
	Mac_Version = 0x1000000000ffffff,
	Mac_10_0 = 0x1000000000000000,
	Mac_10_1 = 0x1000000000010000,
	Mac_10_2 = 0x1000000000020000,
	Mac_10_3 = 0x1000000000030000,
	Mac_10_4 = 0x1000000000040000,
	Mac_10_5 = 0x1000000000050000,
	Mac_10_6 = 0x1000000000060000,
	Mac_10_7 = 0x1000000000070000,
	Mac_10_8 = 0x1000000000080000,
	Mac_10_9 = 0x1000000000090000,
	Mac_10_10 = 0x10000000000a0000,
	Mac_10_10_3 = 0x10000000000a0300,
	Mac_10_11 = 0x10000000000b0000,
	Mac_10_11_3 = 0x10000000000b0300,
	Mac_10_12 = 0x10000000000c0000,
	Mac_10_13 = 0x10000000000d0000,
	Mac_10_14 = 0x10000000000e0000,

	//              0xT000000000MMmmss
	Watch_Version = 0x2000000000ffffff,
	Watch_1_0 = 0x2000000000010000,
	Watch_2_0 = 0x2000000000020000,
	Watch_3_0 = 0x2000000000030000,
	Watch_4_0 = 0x2000000000040000,

	//             0xT000000000MMmmss
	TV_Version = 0x3000000000ffffff,
	TV_9_0 = 0x3000000000090000,
	TV_10_0 = 0x30000000000a0000,
	TV_11_0 = 0x30000000000b0000,
}
