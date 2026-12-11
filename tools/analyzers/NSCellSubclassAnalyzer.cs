// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Linq;
using System.Resources;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Microsoft.Macios.Analyzers {
	[DiagnosticAnalyzer (LanguageNames.CSharp)]
	public sealed class NSCellSubclassAnalyzer : DiagnosticAnalyzer {
		public const string ConstructorDiagnosticId = "APL1001";
		public const string CopyDiagnosticId = "APL1002";

		static readonly ResourceManager resources = new ResourceManager ("Microsoft.Macios.Analyzers.Resources", typeof (NSCellSubclassAnalyzer).Assembly);
		static readonly DiagnosticDescriptor constructorRule = CreateRule (ConstructorDiagnosticId, "NSCellConstructor");
		static readonly DiagnosticDescriptor copyRule = CreateRule (CopyDiagnosticId, "NSCellCopy");

		static DiagnosticDescriptor CreateRule (string id, string resourcePrefix)
		{
			return new DiagnosticDescriptor (
				id,
				new LocalizableResourceString (resourcePrefix + "Title", resources, typeof (NSCellSubclassAnalyzer)),
				new LocalizableResourceString (resourcePrefix + "Message", resources, typeof (NSCellSubclassAnalyzer)),
				"Usage",
				DiagnosticSeverity.Warning,
				isEnabledByDefault: true,
				description: new LocalizableResourceString (resourcePrefix + "Description", resources, typeof (NSCellSubclassAnalyzer)),
				helpLinkUri: "https://github.com/dotnet/macios/blob/main/docs/diagnostics/" + id + ".md");
		}

		public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create (constructorRule, copyRule);

		public override void Initialize (AnalysisContext context)
		{
			context.ConfigureGeneratedCodeAnalysis (GeneratedCodeAnalysisFlags.None);
			context.EnableConcurrentExecution ();
			context.RegisterCompilationStartAction (startContext => {
				var cell = startContext.Compilation.GetTypeByMetadataName ("AppKit.NSCell");
				var nativeHandle = startContext.Compilation.GetTypeByMetadataName ("ObjCRuntime.NativeHandle");
				var model = startContext.Compilation.GetTypeByMetadataName ("Foundation.ModelAttribute");
				var register = startContext.Compilation.GetTypeByMetadataName ("Foundation.RegisterAttribute");
				var export = startContext.Compilation.GetTypeByMetadataName ("Foundation.ExportAttribute");
				if (cell is null || nativeHandle is null || model is null || register is null || export is null)
					return;

				var analyzedTypes = new ConcurrentDictionary<INamedTypeSymbol, byte> (SymbolEqualityComparer.Default);
				startContext.RegisterSyntaxNodeAction (nodeContext => {
					var declaration = (ClassDeclarationSyntax) nodeContext.Node;
					var type = nodeContext.SemanticModel.GetDeclaredSymbol (declaration, nodeContext.CancellationToken);
					if (type is null || type.IsAbstract || IsModel (type, model) || IsWrapper (type, register))
						return;

					var baseType = type.BaseType;
					while (baseType is not null && !SymbolEqualityComparer.Default.Equals (baseType.OriginalDefinition, cell))
						baseType = baseType.BaseType;
					// Roslyn skips generated declarations before invoking this action.
					if (baseType is null || !analyzedTypes.TryAdd (type, 0))
						return;

					var location = declaration.Identifier.GetLocation ();
					if (!type.InstanceConstructors.Any (ctor => ctor.Parameters.Length == 1 &&
						ctor.Parameters [0].RefKind == RefKind.None &&
						SymbolEqualityComparer.Default.Equals (ctor.Parameters [0].Type, nativeHandle)))
						nodeContext.ReportDiagnostic (Diagnostic.Create (constructorRule, location, type.Name));

					for (var current = type; current is not null && !SymbolEqualityComparer.Default.Equals (current, cell) && !IsWrapper (current, register); current = current.BaseType) {
						if (!IsModel (current, model) && current.GetMembers ().OfType<IMethodSymbol> ().Any (method => IsManagedCopy (method, export)))
							return;
					}
					nodeContext.ReportDiagnostic (Diagnostic.Create (copyRule, location, type.Name));
				}, SyntaxKind.ClassDeclaration);
			});
		}

		static bool IsModel (INamedTypeSymbol type, INamedTypeSymbol model)
		{
			return type.GetAttributes ().Any (attribute => SymbolEqualityComparer.Default.Equals (attribute.AttributeClass, model));
		}

		static bool IsWrapper (INamedTypeSymbol type, INamedTypeSymbol register)
		{
			return type.GetAttributes ().Any (attribute =>
				SymbolEqualityComparer.Default.Equals (attribute.AttributeClass, register) &&
				((attribute.ConstructorArguments.Length > 1 && attribute.ConstructorArguments [1].Value is true) ||
				 attribute.NamedArguments.Any (argument => argument.Key == "IsWrapper" && argument.Value.Value is true)));
		}

		static bool IsManagedCopy (IMethodSymbol method, INamedTypeSymbol export)
		{
			if (method.IsStatic || method.IsAbstract)
				return false;

			for (var current = method; current is not null; current = current.OverriddenMethod) {
				if (HasCopyExport (current, export))
					return true;
			}

			foreach (var protocol in method.ContainingType.AllInterfaces) {
				foreach (var member in protocol.GetMembers ().OfType<IMethodSymbol> ()) {
					if (HasCopyExport (member, export) &&
						SymbolEqualityComparer.Default.Equals (method.ContainingType.FindImplementationForInterfaceMember (member), method))
						return true;
				}
			}
			return false;
		}

		static bool HasCopyExport (IMethodSymbol method, INamedTypeSymbol export)
		{
			foreach (var attribute in method.GetAttributes ()) {
				if (attribute.ConstructorArguments.Length == 0 || attribute.ConstructorArguments [0].Value is not "copyWithZone:")
					continue;
				for (var type = attribute.AttributeClass; type is not null; type = type.BaseType) {
					if (SymbolEqualityComparer.Default.Equals (type, export))
						return true;
				}
			}
			return false;
		}
	}
}
