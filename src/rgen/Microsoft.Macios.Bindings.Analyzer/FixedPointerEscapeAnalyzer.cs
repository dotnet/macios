// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;
using static Microsoft.Macios.Generator.RgenDiagnostics;

namespace Microsoft.Macios.Bindings.Analyzer;

/// <summary>Detects fixed pointers returned directly or through local aliases.</summary>
[DiagnosticAnalyzer (LanguageNames.CSharp)]
public class FixedPointerEscapeAnalyzer : DiagnosticAnalyzer {
	public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create (RBI0043);

	public override void Initialize (AnalysisContext context)
	{
		context.ConfigureGeneratedCodeAnalysis (GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
		context.EnableConcurrentExecution ();
		context.RegisterOperationBlockAction (AnalyzeBlock);
	}

	static void AnalyzeBlock (OperationBlockAnalysisContext context)
	{
		foreach (var block in context.OperationBlocks) {
			if (!block.Syntax.DescendantNodesAndSelf ().OfType<FixedStatementSyntax> ().Any ())
				continue;
			var graph = block switch {
				IBlockOperation { Parent: IMethodBodyOperation method } => ControlFlowGraph.Create (method, context.CancellationToken),
				IBlockOperation { Parent: IConstructorBodyOperation constructor } => ControlFlowGraph.Create (constructor, context.CancellationToken),
				IBlockOperation { Parent: null } body => ControlFlowGraph.Create (body, context.CancellationToken),
				IFieldInitializerOperation field => ControlFlowGraph.Create (field, context.CancellationToken),
				IPropertyInitializerOperation property => ControlFlowGraph.Create (property, context.CancellationToken),
				IParameterInitializerOperation parameter => ControlFlowGraph.Create (parameter, context.CancellationToken),
				_ => null,
			};
			if (graph is not null)
				AnalyzeGraph (graph, context);
		}
	}

	sealed class State {
		public readonly HashSet<ISymbol> Locals = new (SymbolEqualityComparer.Default);
		public readonly HashSet<CaptureId> Captures = new ();

		public void UnionWith (State other)
		{
			Locals.UnionWith (other.Locals);
			Captures.UnionWith (other.Captures);
		}

		public bool Equals (State other) => Locals.SetEquals (other.Locals) && Captures.SetEquals (other.Captures);

		public void Assign (IOperation target, bool pinned)
		{
			if (target is ILocalReferenceOperation local) {
				if (pinned)
					Locals.Add (local.Local);
				else
					Locals.Remove (local.Local);
			}
		}
	}

	static void AnalyzeGraph (ControlFlowGraph graph, OperationBlockAnalysisContext context)
	{
		var flow = ComputeFlow (graph, graph.Root, new State (), context.CancellationToken);

		foreach (var block in graph.Blocks) {
			var state = flow.Inputs [block.Ordinal];
			var pinned = ProcessBlock (block, state);
			if (pinned && block.FallThroughSuccessor?.Semantics == ControlFlowBranchSemantics.Return && block.BranchValue is { } value)
				context.ReportDiagnostic (Diagnostic.Create (RBI0043, value.Syntax.GetLocation ()));

			var operations = block.BranchValue is null ? block.Operations : block.Operations.Add (block.BranchValue);
			foreach (var operation in operations.SelectMany (o => o.DescendantsAndSelf ()).OfType<IFlowAnonymousFunctionOperation> ())
				AnalyzeGraph (graph.GetAnonymousFunctionControlFlowGraph (operation, context.CancellationToken), context);
		}
		foreach (var localFunction in graph.LocalFunctions)
			AnalyzeGraph (graph.GetLocalFunctionControlFlowGraph (localFunction, context.CancellationToken), context);
	}

	sealed class Flow {
		public readonly State [] Inputs;
		public readonly State [] Outputs;
		public readonly State [] Exceptions;

		public Flow (int count)
		{
			Inputs = Enumerable.Range (0, count).Select (_ => new State ()).ToArray ();
			Outputs = Enumerable.Range (0, count).Select (_ => new State ()).ToArray ();
			Exceptions = Enumerable.Range (0, count).Select (_ => new State ()).ToArray ();
		}
	}

	static Flow ComputeFlow (ControlFlowGraph graph, ControlFlowRegion scope, State entry, CancellationToken cancellationToken)
	{
		var flow = new Flow (graph.Blocks.Length);
		bool changed;
		do {
			changed = false;
			for (var i = scope.FirstBlockOrdinal; i <= scope.LastBlockOrdinal; i++) {
				cancellationToken.ThrowIfCancellationRequested ();
				var block = graph.Blocks [i];
				var state = GetInput (graph, block, flow, scope, entry, cancellationToken);
				flow.Inputs [i] = Copy (state);
				var exceptions = new State ();
				foreach (var operation in block.Operations) {
					if (CanThrow (operation))
						exceptions.UnionWith (state);
					Evaluate (operation, state);
				}
				if (block.BranchValue is { } value) {
					if (CanThrow (value))
						exceptions.UnionWith (state);
					Evaluate (value, state);
				}
				if (block.FallThroughSuccessor?.Semantics is ControlFlowBranchSemantics.Throw or ControlFlowBranchSemantics.Rethrow)
					exceptions.UnionWith (state);
				if (!state.Equals (flow.Outputs [i]) || !exceptions.Equals (flow.Exceptions [i])) {
					flow.Outputs [i] = state;
					flow.Exceptions [i] = exceptions;
					changed = true;
				}
			}
		} while (changed);
		return flow;
	}

	static State Copy (State state)
	{
		var copy = new State ();
		copy.UnionWith (state);
		return copy;
	}

	static bool Contains (ControlFlowRegion region, int ordinal)
		=> ordinal >= region.FirstBlockOrdinal && ordinal <= region.LastBlockOrdinal;

	static State GetInput (ControlFlowGraph graph, BasicBlock block, Flow flow, ControlFlowRegion scope, State entry, CancellationToken cancellationToken)
	{
		var state = new State ();
		if (block.Ordinal == scope.FirstBlockOrdinal)
			state.UnionWith (entry);
		foreach (var predecessor in block.Predecessors) {
			if (!Contains (scope, predecessor.Source.Ordinal))
				continue;
			var incoming = Copy (flow.Outputs [predecessor.Source.Ordinal]);
			foreach (var finalizer in predecessor.FinallyRegions)
				incoming = RunFinally (graph, finalizer, incoming, cancellationToken);
			state.UnionWith (incoming);
		}

		// Exception handlers and finally blocks have no ordinary predecessor edges.
		for (var region = block.EnclosingRegion; region is not null && region != scope && region.FirstBlockOrdinal == block.Ordinal; region = region.EnclosingRegion) {
			if (region.Kind is not (ControlFlowRegionKind.Catch or ControlFlowRegionKind.FilterAndHandler or ControlFlowRegionKind.Finally))
				continue;
			var parent = region.EnclosingRegion;
			if (parent is null || parent.Kind is not (ControlFlowRegionKind.TryAndCatch or ControlFlowRegionKind.TryAndFinally))
				continue;
			var protectedRegion = parent.NestedRegions.First (r => r.Kind == ControlFlowRegionKind.Try);
			for (var i = protectedRegion.FirstBlockOrdinal; i <= protectedRegion.LastBlockOrdinal; i++) {
				var incoming = Copy (flow.Exceptions [i]);
				for (var exited = graph.Blocks [i].EnclosingRegion; exited is not null && exited != protectedRegion; exited = exited.EnclosingRegion) {
					if (exited.Kind == ControlFlowRegionKind.Try && exited.EnclosingRegion is { Kind: ControlFlowRegionKind.TryAndFinally } tryFinally)
						incoming = RunFinally (graph, tryFinally.NestedRegions.Last (), incoming, cancellationToken);
				}
				state.UnionWith (incoming);
			}
			if (region.Kind == ControlFlowRegionKind.Finally) {
				for (var i = protectedRegion.FirstBlockOrdinal; i <= protectedRegion.LastBlockOrdinal; i++) {
					foreach (var branch in new [] { graph.Blocks [i].FallThroughSuccessor, graph.Blocks [i].ConditionalSuccessor }) {
						if (branch is null || !branch.FinallyRegions.Contains (region))
							continue;
						var incoming = Copy (flow.Outputs [i]);
						foreach (var finalizer in branch.FinallyRegions) {
							if (finalizer == region)
								break;
							incoming = RunFinally (graph, finalizer, incoming, cancellationToken);
						}
						state.UnionWith (incoming);
					}
				}
			}
		}
		return state;
	}

	static State RunFinally (ControlFlowGraph graph, ControlFlowRegion region, State input, CancellationToken cancellationToken)
	{
		var flow = ComputeFlow (graph, region, input, cancellationToken);
		var output = new State ();
		for (var i = region.FirstBlockOrdinal; i <= region.LastBlockOrdinal; i++) {
			var block = graph.Blocks [i];
			if (block.FallThroughSuccessor?.Semantics == ControlFlowBranchSemantics.StructuredExceptionHandling
				&& block.EnclosingRegion == region)
				output.UnionWith (flow.Outputs [i]);
		}
		return output;
	}

	static bool CanThrow (IOperation operation)
		=> operation.DescendantsAndSelf ().Any (o => o is IInvocationOperation or IObjectCreationOperation
			or IArrayCreationOperation or IArrayElementReferenceOperation or IPropertyReferenceOperation or IThrowOperation
			or IAwaitOperation or IFieldReferenceOperation { Instance: not null }
			or IConversionOperation { IsChecked: true } or IConversionOperation { OperatorMethod: not null }
			or IBinaryOperation { IsChecked: true } or IBinaryOperation { OperatorMethod: not null }
			or IBinaryOperation { OperatorKind: BinaryOperatorKind.Divide or BinaryOperatorKind.Remainder });

	static bool ProcessBlock (BasicBlock block, State state)
	{
		foreach (var operation in block.Operations)
			Evaluate (operation, state);
		return block.BranchValue is { } value && Evaluate (value, state);
	}

	static bool Evaluate (IOperation operation, State state)
	{
		switch (operation) {
		case ILocalReferenceOperation local:
			return local.Local.IsFixed || state.Locals.Contains (local.Local);
		case IFlowCaptureReferenceOperation capture:
			return state.Captures.Contains (capture.Id);
		case IFlowCaptureOperation capture:
			var captured = Evaluate (capture.Value, state);
			if (captured)
				state.Captures.Add (capture.Id);
			else
				state.Captures.Remove (capture.Id);
			return captured;
		case ISimpleAssignmentOperation assignment:
			var assigned = Evaluate (assignment.Value, state);
			state.Assign (assignment.Target, assigned);
			return assigned;
		case ICompoundAssignmentOperation assignment:
			var compound = Evaluate (assignment.Target, state) | Evaluate (assignment.Value, state);
			state.Assign (assignment.Target, compound);
			return compound;
		case IIncrementOrDecrementOperation increment:
			return Evaluate (increment.Target, state);
		case IConversionOperation conversion:
			return Evaluate (conversion.Operand, state);
		case IBinaryOperation binary:
			var left = Evaluate (binary.LeftOperand, state);
			var right = Evaluate (binary.RightOperand, state);
			return (left || right) && (binary.OperatorKind is BinaryOperatorKind.Add or BinaryOperatorKind.Subtract)
				&& !(binary.OperatorKind == BinaryOperatorKind.Subtract && binary.Type is not IPointerTypeSymbol
					&& IsConvertedPointer (binary.LeftOperand) && IsConvertedPointer (binary.RightOperand));
		case IAddressOfOperation address:
			// Dereferencing copies a value, but taking its address retains the pointer's origin.
			return IsPinnedAddress (address.Reference, state);
		case IObjectCreationOperation creation when IsNativeInteger (creation.Type):
			return creation.Arguments.Any (a => Evaluate (a.Value, state));
		case IInvocationOperation invocation when invocation.Instance is { } receiver && IsNativeInteger (receiver.Type)
			&& invocation.TargetMethod.Name is "ToPointer" or "ToInt32" or "ToInt64" or "ToUInt32" or "ToUInt64":
			return Evaluate (receiver, state);
		case IInvocationOperation invocation when IsNativeInteger (invocation.TargetMethod.ContainingType)
			&& invocation.TargetMethod.IsStatic && invocation.TargetMethod.Name is "Add" or "Subtract":
			return invocation.Arguments.Any (a => Evaluate (a.Value, state));
		default:
			foreach (var child in operation.ChildOperations)
				Evaluate (child, state);
			return false;
		}
	}

	static bool IsConvertedPointer (IOperation operation)
	{
		while (operation is IConversionOperation conversion)
			operation = conversion.Operand;
		return operation.Type is IPointerTypeSymbol;
	}

	static bool IsPinnedAddress (IOperation operation, State state)
	{
		if (operation is IFieldReferenceOperation field && field.Instance is { } instance)
			return IsPinnedAddress (instance, state);
		if (operation is IArrayElementReferenceOperation array)
			return Evaluate (array.ArrayReference, state);
		// Roslyn represents pointer indirection and pointer indexing with OperationKind.None.
		if (operation.Kind == OperationKind.None)
			return operation.ChildOperations.Any (child => Evaluate (child, state));
		return Evaluate (operation, state);
	}

	static bool IsNativeInteger (ITypeSymbol? type)
		=> type?.SpecialType is SpecialType.System_IntPtr or SpecialType.System_UIntPtr;
}
