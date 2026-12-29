using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;

using Foundation;
using ObjCRuntime;

#nullable enable

public static class GeneratorExtensions {

	public static StreamWriter Write (this StreamWriter sw, char c, int count)
	{
		for (int i = 0; i < count; i++)
			sw.Write (c);
		return sw;
	}

	public static void LoadWithoutNetworkAccess (this XmlDocument doc, string filename)
	{
		using (var fs = new FileStream (filename, FileMode.Open, FileAccess.Read)) {
			var settings = new XmlReaderSettings () {
				XmlResolver = null,
				DtdProcessing = DtdProcessing.Ignore,
			};
			using (var reader = XmlReader.Create (fs, settings)) {
				doc.Load (reader);
			}
		}
	}
}

public static class ReflectionExtensions {
	public static bool TryCanRead (this PropertyInfo property, [NotNullWhen (true)] out MethodInfo? getMethod)
	{
		getMethod = null;
		if (!property.CanRead)
			return false;

		getMethod = property.GetGetMethod ()!;
		return true;
	}

	public static bool TryCanWrite (this PropertyInfo property, [NotNullWhen (true)] out MethodInfo? setMethod)
	{
		setMethod = null;
		if (!property.CanWrite)
			return false;

		setMethod = property.GetSetMethod ()!;
		return true;
	}

	public static bool TryIsByRef (this Type type, [NotNullWhen (true)] out Type? elementType)
	{
		elementType = null;
		if (!type.IsByRef)
			return false;
		elementType = type.GetElementType ()!;
		return true;
	}

	public static bool TryIsPointer (this Type type, [NotNullWhen (true)] out Type? elementType)
	{
		elementType = null;
		if (!type.IsPointer)
			return false;
		elementType = type.GetElementType ()!;
		return true;
	}

	public static bool TryIsArray (this Type type, [NotNullWhen (true)] out Type? elementType)
	{
		elementType = null;
		if (!type.IsArray)
			return false;
		elementType = type.GetElementType ()!;
		return true;
	}

	public static BaseTypeAttribute? GetBaseTypeAttribute (Type type, Generator generator)
	{
		return generator.AttributeManager.GetCustomAttribute<BaseTypeAttribute> (type);
	}

	public static BaseTypeAttribute GetOneBaseTypeAttribute (Type type, Generator generator)
	{
		return generator.AttributeManager.GetOneCustomAttribute<BaseTypeAttribute> (type);
	}

	public static Type GetBaseType (Type type, Generator generator)
	{
		var bta = GetBaseTypeAttribute (type, generator);
		var baseType = bta is not null ? bta.BaseType : generator.TypeCache.System_Object;

		return baseType;
	}

	public static List<PropertyInfo> GatherProperties (this Type type, Generator generator)
	{
		return type.GatherProperties (BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static, generator);
	}

	//
	// Returns true if the specified method info or property info is not
	// available in the current platform (because it has the attribute
	// [Unavailable (ThisPlatform) or because the shorthand versions
	// of [NoiOS] or [NoMac] are applied.
	//
	// This needs to merge, because we might have multiple attributes in
	// use, for example, the availability (iOS (7,0)) and the fact that this
	// is not available on Mac (NoMac).
	//
	public static bool IsUnavailable (this ICustomAttributeProvider? provider, Generator generator)
	{
		var attributes = generator.AttributeManager.GetCustomAttributes<AvailabilityBaseAttribute> (provider);
		var platform = generator.CurrentPlatform;
		return IsUnavailable (attributes, platform);
	}

	public static bool IsUnavailable (this IEnumerable<AvailabilityBaseAttribute> attributes, PlatformName platform)
	{
		return attributes.Any (attr => attr.AvailabilityKind == AvailabilityKind.Unavailable && attr.Platform == platform);
	}

	public static AvailabilityBaseAttribute? GetAvailability (this ICustomAttributeProvider attrProvider, AvailabilityKind availabilityKind, Generator generator)
	{
		return generator.AttributeManager.GetCustomAttributes<AvailabilityBaseAttribute> (attrProvider)
			.FirstOrDefault (attr =>
				attr.AvailabilityKind == availabilityKind &&
					attr.Platform == generator.CurrentPlatform
			);
	}

	public static IEnumerable<Type> GetAvailableInterfaces (this Type type, Generator generator)
	{
		return type.GetInterfaces ().Where (p => !p.IsUnavailable (generator));
	}

	public static IEnumerable<PropertyInfo> GetAvailableProperties (this Type type, BindingFlags flags, Generator generator)
	{
		return type.GetProperties (flags).Where (p => !p.IsUnavailable (generator));
	}

	public static IEnumerable<MethodInfo> GetAvailableMethods (this Type type, BindingFlags flags, Generator generator)
	{
		return type.GetMethods (flags).Where (m => !m.IsUnavailable (generator));
	}

	// Keep original declarations so redeclarations don't hide propagation attributes.
	static IEnumerable<Type> GetAvailableProtocolHierarchy (this Type type, Generator generator)
	{
		for (var current = type; current != generator.TypeCache.System_Object; current = GetBaseType (current, generator)) {
			if (current.IsUnavailable (generator))
				continue;
			yield return current;
			foreach (var protocol in current.GetAvailableInterfaces (generator).SelectMany (p => p.GetAvailableProtocolHierarchy (generator)))
				yield return protocol;
		}
	}

	public static List<PropertyInfo> GatherProperties (this Type type, BindingFlags flags, Generator generator)
	{
		var properties = new List<PropertyInfo> (type.GetAvailableProperties (flags, generator));

		var propertyNames = new HashSet<string> (properties.Select (p => p.Name));
		propertyNames.UnionWith (type.GetAvailableInterfaces (generator).SelectMany (p => p.GatherProperties (flags, generator)).Where (p => !p.IsUnavailable (generator)).Select (p => p.Name));
		var declarations = new Dictionary<string, PropertyInfo> ();
		foreach (var property in properties)
			declarations.TryAdd (property.Name, property);
		// Collect ancestor members to propagate to this class.
		for (var parent = GetBaseType (type, generator); parent != generator.TypeCache.System_Object; parent = GetBaseType (parent, generator)) {
			if (parent.IsUnavailable (generator))
				continue;
			foreach (var property in parent.GetAvailableProperties (flags, generator).Concat (parent.GetAvailableInterfaces (generator).SelectMany (p => p.GetAvailableProtocolHierarchy (generator)).SelectMany (p => p.GetAvailableProperties (flags, generator)).OrderByDescending (p => p.CanRead && p.CanWrite))) {
				if (!declarations.TryGetValue (property.Name, out var nearest)) {
					nearest = property;
					declarations.Add (property.Name, property);
				}
				if (generator.AttributeManager.HasAttribute<PropagateToSubclassesAttribute> (property) && propertyNames.Add (property.Name))
					properties.Add (nearest);
			}
		}

		if (generator.IsPublicMode)
			return properties;

		Type parentType = GetBaseType (type, generator);
		if (parentType != generator.TypeCache.NSObject) {
			if (generator.AttributeManager.HasAttribute<ModelAttribute> (parentType)) {
				foreach (PropertyInfo pinfo in parentType.GetProperties (flags)) {
					bool toadd = true;
					var modelea = generator.GetExportAttribute (pinfo, out _);

					if (modelea is null)
						continue;

					foreach (PropertyInfo exists in properties) {
						var origea = generator.GetExportAttribute (exists, out _);
						if (origea is not null && origea.Selector == modelea.Selector) {
							toadd = false;
							break;
						}
					}

					if (toadd && !(generator.AttributeManager.HasAttribute<PropagateToSubclassesAttribute> (pinfo) && properties.Any (p => p.Name == pinfo.Name)))
						properties.Add (pinfo);
				}
			}
		}

		return properties;
	}

	public static List<MethodInfo> GatherMethods (this Type type, Generator generator)
	{
		return type.GatherMethods (BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static, generator);
	}

	public static bool IsInternal (this MemberInfo mi, Generator generator)
	{
		return generator.AttributeManager.HasAttribute<InternalAttribute> (mi);
	}

	public static bool IsInternal (this PropertyInfo pi, Generator generator)
	{
		return generator.AttributeManager.HasAttribute<InternalAttribute> (pi);
	}

	public static bool IsInternal (this Type type, Generator generator)
	{
		return generator.AttributeManager.HasAttribute<InternalAttribute> (type);
	}

	public static List<MethodInfo> GatherMethods (this Type type, BindingFlags flags, Generator generator)
	{
		var methods = new List<MethodInfo> (type.GetAvailableMethods (flags, generator));
		var protocolMethods = type.GetAvailableInterfaces (generator).SelectMany (p => p.GatherMethods (flags, generator)).Where (m => !m.IsUnavailable (generator)).ToArray ();
		var declarations = new List<MethodInfo> ();

		// Collect ancestor members to propagate to this class.
		for (var parent = GetBaseType (type, generator); parent != generator.TypeCache.System_Object; parent = GetBaseType (parent, generator)) {
			if (parent.IsUnavailable (generator))
				continue;
			declarations.AddRange (parent.GetAvailableMethods (flags, generator).Concat (parent.GetAvailableInterfaces (generator).SelectMany (p => p.GetAvailableProtocolHierarchy (generator)).SelectMany (p => p.GetAvailableMethods (flags, generator))).Where (m => !m.IsSpecialName));
		}
		foreach (var method in declarations) {
			if (!generator.AttributeManager.HasAttribute<PropagateToSubclassesAttribute> (method))
				continue;
			if (protocolMethods.Any (m => m.Name == method.Name && m.GetParameters ().Select (p => p.ParameterType).SequenceEqual (method.GetParameters ().Select (p => p.ParameterType))))
				continue;
			var nearest = methods.Concat (declarations).First (m => m.Name == method.Name && m.GetParameters ().Select (p => p.ParameterType).SequenceEqual (method.GetParameters ().Select (p => p.ParameterType)));
			if (!methods.Contains (nearest))
				methods.Add (nearest);
		}

		if (generator.IsPublicMode)
			return methods;

		Type parentType = GetBaseType (type, generator);

		if (parentType != generator.TypeCache.NSObject) {
			if (generator.AttributeManager.HasAttribute<ModelAttribute> (parentType))
				foreach (MethodInfo minfo in parentType.GetMethods ())
					if (generator.AttributeManager.HasAttribute<ExportAttribute> (minfo) && !methods.Contains (minfo) &&
						!(generator.AttributeManager.HasAttribute<PropagateToSubclassesAttribute> (minfo) && methods.Any (m => m.Name == minfo.Name && m.GetParameters ().Select (p => p.ParameterType).SequenceEqual (minfo.GetParameters ().Select (p => p.ParameterType)))))
						methods.Add (minfo);
		}

		return methods;
	}
}
