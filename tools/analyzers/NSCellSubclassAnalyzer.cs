// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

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
				var protocol = startContext.Compilation.GetTypeByMetadataName ("Foundation.ProtocolAttribute");
				if (cell is null || nativeHandle is null || model is null || register is null || export is null || protocol is null)
					return;

				var treeOrder = startContext.Compilation.SyntaxTrees.Select ((tree, index) => (tree, index)).ToDictionary (v => v.tree, v => v.index);
				startContext.RegisterSymbolStartAction (symbolContext => {
					var type = (INamedTypeSymbol) symbolContext.Symbol;
					if (type.TypeKind != TypeKind.Class || type.IsAbstract || IsModel (type, model) || IsWrapper (type, register))
						return;

					var baseType = type.BaseType;
					while (baseType is not null && !SymbolEqualityComparer.Default.Equals (baseType.OriginalDefinition, cell))
						baseType = baseType.BaseType;
					if (baseType is null)
						return;

					ClassDeclarationSyntax? firstDeclaration = null;
					var gate = new object ();
					symbolContext.RegisterSyntaxNodeAction (nodeContext => {
						var declaration = (ClassDeclarationSyntax) nodeContext.Node;
						if (!SymbolEqualityComparer.Default.Equals (nodeContext.SemanticModel.GetDeclaredSymbol (declaration, nodeContext.CancellationToken), type))
							return;
						// Roslyn filters generated declarations; choose compilation order, not callback order.
						lock (gate) {
							if (firstDeclaration is null ||
								treeOrder [declaration.SyntaxTree] < treeOrder [firstDeclaration.SyntaxTree] ||
								(declaration.SyntaxTree == firstDeclaration.SyntaxTree && declaration.SpanStart < firstDeclaration.SpanStart))
								firstDeclaration = declaration;
						}
					}, SyntaxKind.ClassDeclaration);

					symbolContext.RegisterSymbolEndAction (endContext => {
						if (firstDeclaration is null)
							return;

						var location = firstDeclaration.Identifier.GetLocation ();
						if (!type.InstanceConstructors.Any (ctor => ctor.Parameters.Length == 1 &&
							ctor.Parameters [0].RefKind == RefKind.None &&
							SymbolEqualityComparer.Default.Equals (ctor.Parameters [0].Type, nativeHandle)))
							endContext.ReportDiagnostic (Diagnostic.Create (constructorRule, location, type.Name));

						for (var current = type; current is not null && !SymbolEqualityComparer.Default.Equals (current, cell) && !IsWrapper (current, register); current = current.BaseType) {
							if (!IsModel (current, model) && current.GetMembers ().OfType<IMethodSymbol> ().Any (method => IsManagedCopy (method, export, protocol)))
								return;
						}
						endContext.ReportDiagnostic (Diagnostic.Create (copyRule, location, type.Name));
					});
				}, SymbolKind.NamedType);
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

		static bool IsManagedCopy (IMethodSymbol method, INamedTypeSymbol export, INamedTypeSymbol protocolAttribute)
		{
			if (method.IsStatic || method.IsAbstract)
				return false;

			var root = method;
			while (root.OverriddenMethod is not null)
				root = root.OverriddenMethod;
			var rootExport = GetExportAttribute (root, export);
			if (rootExport is not null)
				return IsCopyExport (rootExport);

			foreach (var protocol in method.ContainingType.AllInterfaces) {
				if (!protocol.GetAttributes ().Any (attribute => SymbolEqualityComparer.Default.Equals (attribute.AttributeClass, protocolAttribute)))
					continue;
				foreach (var member in protocol.GetMembers ().OfType<IMethodSymbol> ()) {
					if (IsCopyExport (GetExportAttribute (member, export)) &&
						(SymbolEqualityComparer.Default.Equals (method.ContainingType.FindImplementationForInterfaceMember (member), method) ||
						 MatchesProtocolMethod (method, member)))
						return true;
				}
			}
			return false;
		}

		static bool MatchesProtocolMethod (IMethodSymbol method, IMethodSymbol member)
		{
			if ((!method.IsVirtual && !method.IsOverride) || method.Name != member.Name ||
				method.Arity != member.Arity || method.Parameters.Length != member.Parameters.Length ||
				!SymbolEqualityComparer.Default.Equals (method.ReturnType, member.ReturnType))
				return false;

			for (var i = 0; i < method.Parameters.Length; i++) {
				if (method.Parameters [i].RefKind != member.Parameters [i].RefKind ||
					!SymbolEqualityComparer.Default.Equals (method.Parameters [i].Type, member.Parameters [i].Type))
					return false;
			}
			return true;
		}

		static bool IsCopyExport (AttributeData? attribute)
		{
			return attribute is not null && attribute.ConstructorArguments.Length > 0 &&
				attribute.ConstructorArguments [0].Value is "copyWithZone:";
		}

		static AttributeData? GetExportAttribute (IMethodSymbol method, INamedTypeSymbol export)
		{
			foreach (var attribute in method.GetAttributes ()) {
				for (var type = attribute.AttributeClass; type is not null; type = type.BaseType) {
					if (SymbolEqualityComparer.Default.Equals (type, export))
						return attribute;
				}
			}
			return null;
		}
	}
}
