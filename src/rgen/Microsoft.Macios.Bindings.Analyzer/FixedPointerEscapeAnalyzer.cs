// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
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
		public readonly Dictionary<ISymbol, HashSet<ISymbol>> References = new (SymbolEqualityComparer.Default);

		public void UnionWith (State other)
		{
			Locals.UnionWith (other.Locals);
			Captures.UnionWith (other.Captures);
			foreach (var reference in other.References) {
				if (!References.TryGetValue (reference.Key, out var targets)) {
					targets = new HashSet<ISymbol> (SymbolEqualityComparer.Default);
					References.Add (reference.Key, targets);
				}
				targets.UnionWith (reference.Value);
			}
		}

		public bool Equals (State other) => Locals.SetEquals (other.Locals) && Captures.SetEquals (other.Captures)
			&& References.Count == other.References.Count
			&& References.All (reference => other.References.TryGetValue (reference.Key, out var targets) && targets.SetEquals (reference.Value));

		public static ISymbol? GetSymbol (IOperation target)
			=> target switch {
				ILocalReferenceOperation local => local.Local,
				IParameterReferenceOperation parameter => parameter.Parameter,
				_ => null,
			};

		public IEnumerable<ISymbol> Storage (ISymbol symbol)
			=> References.TryGetValue (symbol, out var targets) ? targets : new [] { symbol };

		public void Bind (IOperation target, IOperation value)
		{
			if (GetSymbol (target) is { } symbol && GetSymbol (value) is { } source)
				References [symbol] = new HashSet<ISymbol> (Storage (source), SymbolEqualityComparer.Default);
		}

		public void Assign (IOperation target, bool pinned)
		{
			var symbol = GetSymbol (target);
			if (symbol is not null) {
				var targets = Storage (symbol).ToArray ();
				foreach (var storage in targets) {
					if (pinned)
						Locals.Add (storage);
					else if (targets.Length == 1)
						Locals.Remove (storage);
				}
			}
		}
	}

	static void AnalyzeGraph (ControlFlowGraph graph, OperationBlockAnalysisContext context, State? entry = null)
	{
		var active = new HashSet<IMethodSymbol> (SymbolEqualityComparer.Default);
		void ApplyWrites (IOperation operation, State state, State? exceptions)
			=> ApplyLocalWrites (graph, operation, state, exceptions, active, context.CancellationToken);
		var flow = ComputeFlow (graph, graph.Root, entry ?? new State (), context.CancellationToken, ApplyWrites);
		var nested = new Dictionary<IMethodSymbol, State> (SymbolEqualityComparer.Default);
		var anonymous = new Dictionary<IMethodSymbol, ControlFlowGraph> (SymbolEqualityComparer.Default);
		var escaped = new HashSet<IMethodSymbol> (SymbolEqualityComparer.Default);
		var delegateLocals = new Dictionary<ILocalSymbol, HashSet<IMethodSymbol>> (SymbolEqualityComparer.Default);

		void AddEntry (IMethodSymbol method, State state)
		{
			if (!nested.TryGetValue (method, out var captured)) {
				captured = new State ();
				nested.Add (method, captured);
			}
			captured.Locals.UnionWith (state.Locals);
		}

		void AddDelegateEntry (IMethodSymbol method, IOperation operation, State state)
		{
			var parent = operation.Parent;
			while (parent is IConversionOperation or IDelegateCreationOperation)
				parent = parent.Parent;
			AddEntry (method, parent is ISimpleAssignmentOperation { Target: ILocalReferenceOperation } ? new State () : state);
			if (parent is ISimpleAssignmentOperation { Target: ILocalReferenceOperation local }) {
				if (!delegateLocals.TryGetValue (local.Local, out var methods)) {
					methods = new HashSet<IMethodSymbol> (SymbolEqualityComparer.Default);
					delegateLocals.Add (local.Local, methods);
				}
				methods.Add (method);
			} else {
				escaped.Add (method);
			}
		}

		void VisitDelegates (IOperation operation, Action<IMethodSymbol> visit)
		{
			foreach (var local in operation.DescendantsAndSelf ().OfType<ILocalReferenceOperation> ()) {
				if (delegateLocals.TryGetValue (local.Local, out var methods)) {
					foreach (var method in methods)
						visit (method);
				}
			}
		}

		void Observe (IOperation operation, State state, State? exceptions)
		{
			switch (operation) {
			case IFlowAnonymousFunctionOperation function:
				anonymous [function.Symbol] = graph.GetAnonymousFunctionControlFlowGraph (function, context.CancellationToken);
				AddDelegateEntry (function.Symbol, function, state);
				break;
			case IInvocationOperation invocation when invocation.TargetMethod.MethodKind == MethodKind.LocalFunction:
				AddEntry (invocation.TargetMethod.OriginalDefinition, state);
				break;
			case IMethodReferenceOperation reference when reference.Method.MethodKind == MethodKind.LocalFunction:
				AddDelegateEntry (reference.Method.OriginalDefinition, reference, state);
				break;
			case ISimpleAssignmentOperation { Target: ILocalReferenceOperation target, Value: ILocalReferenceOperation source }
				when delegateLocals.TryGetValue (source.Local, out var methods):
				if (!delegateLocals.TryGetValue (target.Local, out var aliases)) {
					aliases = new HashSet<IMethodSymbol> (SymbolEqualityComparer.Default);
					delegateLocals.Add (target.Local, aliases);
				}
				aliases.UnionWith (methods);
				break;
			case ISimpleAssignmentOperation { Target: not ILocalReferenceOperation } assignment:
				VisitDelegates (assignment.Value, method => {
					escaped.Add (method);
					AddEntry (method, state);
				});
				break;
			}
			if (operation is IInvocationOperation { TargetMethod.MethodKind: MethodKind.DelegateInvoke, Instance: { } instance })
				VisitDelegates (instance, method => AddEntry (method, state));
			if (operation is IInvocationOperation called) {
				foreach (var argument in called.Arguments) {
					VisitDelegates (argument.Value, method => {
						escaped.Add (method);
						AddEntry (method, state);
					});
				}
			}
			ApplyWrites (operation, state, exceptions);
		}

		foreach (var block in graph.Blocks) {
			var state = Copy (flow.Inputs [block.Ordinal]);
			foreach (var operation in block.Operations)
				Evaluate (operation, state, observe: Observe);
			var pinned = block.BranchValue is { } branchValue && Evaluate (branchValue, state, observe: Observe);
			if (pinned && block.FallThroughSuccessor?.Semantics == ControlFlowBranchSemantics.Return && block.BranchValue is { } value)
				context.ReportDiagnostic (Diagnostic.Create (RBI0043, value.Syntax.GetLocation ()));
			if (block.FallThroughSuccessor?.Semantics == ControlFlowBranchSemantics.Return && block.BranchValue is { } returned)
				VisitDelegates (returned, method => escaped.Add (method));
		}
		foreach (var function in anonymous) {
			var captured = nested [function.Key];
			// Escaping delegates may observe writes made after their creation.
			if (escaped.Contains (function.Key))
				captured.Locals.UnionWith (flow.Inputs [graph.Blocks.Length - 1].Locals);
			AnalyzeGraph (function.Value, context, captured);
		}
		foreach (var localFunction in graph.LocalFunctions) {
			nested.TryGetValue (localFunction, out var captured);
			if (captured is not null && escaped.Contains (localFunction))
				captured.Locals.UnionWith (flow.Inputs [graph.Blocks.Length - 1].Locals);
			AnalyzeGraph (graph.GetLocalFunctionControlFlowGraph (localFunction, context.CancellationToken), context, captured);
		}
	}

	static void ApplyLocalWrites (ControlFlowGraph graph, IOperation operation, State state, State? exceptions, HashSet<IMethodSymbol> active, CancellationToken cancellationToken)
	{
		if (operation is not IInvocationOperation { TargetMethod.MethodKind: MethodKind.LocalFunction } invocation)
			return;
		var method = invocation.TargetMethod.OriginalDefinition;
		if (!active.Add (method))
			return;
		try {
			for (var owner = graph; owner is not null; owner = owner.Parent) {
				if (!owner.LocalFunctions.Contains (method, SymbolEqualityComparer.Default))
					continue;
				var nested = owner.GetLocalFunctionControlFlowGraph (method, cancellationToken);
				var input = Copy (state);
				input.Captures.Clear ();
				var flow = ComputeFlow (nested, nested.Root, input, cancellationToken,
					(child, current, thrown) => ApplyLocalWrites (nested, child, current, thrown, active, cancellationToken));
				if (exceptions is not null) {
					foreach (var thrown in flow.Exceptions)
						exceptions.Locals.UnionWith (thrown.Locals.Where (symbol => !SymbolEqualityComparer.Default.Equals (symbol.ContainingSymbol, method)));
				}
				var output = flow.Inputs [nested.Blocks.Length - 1];
				foreach (var symbol in input.Locals.Concat (output.Locals).Distinct (SymbolEqualityComparer.Default)) {
					if (SymbolEqualityComparer.Default.Equals (symbol.ContainingSymbol, method))
						continue;
					if (output.Locals.Contains (symbol))
						state.Locals.Add (symbol);
					else
						state.Locals.Remove (symbol);
				}
				break;
			}
		} finally {
			active.Remove (method);
		}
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

	static Flow ComputeFlow (ControlFlowGraph graph, ControlFlowRegion scope, State entry, CancellationToken cancellationToken, Action<IOperation, State, State?>? observe = null)
	{
		var flow = new Flow (graph.Blocks.Length);
		bool changed;
		do {
			changed = false;
			for (var i = scope.FirstBlockOrdinal; i <= scope.LastBlockOrdinal; i++) {
				cancellationToken.ThrowIfCancellationRequested ();
				var block = graph.Blocks [i];
				var state = GetInput (graph, block, flow, scope, entry, cancellationToken, observe);
				flow.Inputs [i] = Copy (state);
				var exceptions = new State ();
				foreach (var operation in block.Operations)
					Evaluate (operation, state, exceptions, observe);
				if (block.BranchValue is { } value)
					Evaluate (value, state, exceptions, observe);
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

	static State GetInput (ControlFlowGraph graph, BasicBlock block, Flow flow, ControlFlowRegion scope, State entry, CancellationToken cancellationToken, Action<IOperation, State, State?>? observe)
	{
		var state = new State ();
		if (block.Ordinal == scope.FirstBlockOrdinal)
			state.UnionWith (entry);
		foreach (var predecessor in block.Predecessors) {
			if (!Contains (scope, predecessor.Source.Ordinal))
				continue;
			var incoming = Copy (flow.Outputs [predecessor.Source.Ordinal]);
			foreach (var finalizer in predecessor.FinallyRegions)
				incoming = RunFinally (graph, finalizer, incoming, cancellationToken, observe);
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
						incoming = RunFinally (graph, tryFinally.NestedRegions.Last (), incoming, cancellationToken, observe);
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
							incoming = RunFinally (graph, finalizer, incoming, cancellationToken, observe);
						}
						state.UnionWith (incoming);
					}
				}
			}
		}
		return state;
	}

	static State RunFinally (ControlFlowGraph graph, ControlFlowRegion region, State input, CancellationToken cancellationToken, Action<IOperation, State, State?>? observe)
	{
		var flow = ComputeFlow (graph, region, input, cancellationToken, observe);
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
		=> operation is IInvocationOperation or IObjectCreationOperation
			or IArrayCreationOperation or IArrayElementReferenceOperation or IPropertyReferenceOperation or IThrowOperation
			or IAwaitOperation or IFieldReferenceOperation { Instance: not null }
			or IConversionOperation { IsChecked: true } or IConversionOperation { OperatorMethod: not null }
			or IUnaryOperation { IsChecked: true } or IUnaryOperation { OperatorMethod: not null }
			or IIncrementOrDecrementOperation { IsChecked: true } or IIncrementOrDecrementOperation { OperatorMethod: not null }
			or ICompoundAssignmentOperation { IsChecked: true } or ICompoundAssignmentOperation { OperatorMethod: not null }
			or IBinaryOperation { IsChecked: true } or IBinaryOperation { OperatorMethod: not null }
			or IBinaryOperation { OperatorKind: BinaryOperatorKind.Divide or BinaryOperatorKind.Remainder };

	static bool Evaluate (IOperation operation, State state, State? exceptions = null, Action<IOperation, State, State?>? observe = null)
	{
		var pinned = EvaluateCore (operation, state, exceptions, observe);
		if (exceptions is not null && CanThrow (operation))
			exceptions.UnionWith (state);
		observe?.Invoke (operation, state, exceptions);
		return pinned;
	}

	static bool EvaluateCore (IOperation operation, State state, State? exceptions, Action<IOperation, State, State?>? observe)
	{
		switch (operation) {
		case ILocalReferenceOperation local:
			return local.Local.IsFixed || state.Storage (local.Local).Any (state.Locals.Contains);
		case IParameterReferenceOperation parameter:
			return state.Storage (parameter.Parameter).Any (state.Locals.Contains);
		case IFlowCaptureReferenceOperation capture:
			return state.Captures.Contains (capture.Id);
		case IFlowCaptureOperation capture:
			var captured = Evaluate (capture.Value, state, exceptions, observe);
			if (captured)
				state.Captures.Add (capture.Id);
			else
				state.Captures.Remove (capture.Id);
			return captured;
		case ISimpleAssignmentOperation assignment:
			Evaluate (assignment.Target, state, exceptions, observe);
			var assigned = Evaluate (assignment.Value, state, exceptions, observe);
			if (assignment.IsRef)
				state.Bind (assignment.Target, assignment.Value);
			else
				state.Assign (assignment.Target, assigned);
			return assigned;
		case IDeconstructionAssignmentOperation assignment:
			var assignments = new List<(IOperation Target, bool Pinned)> ();
			ReadElements (assignment.Target, assignment.Value);
			foreach (var element in assignments)
				state.Assign (element.Target, element.Pinned);
			return assignments.Any (element => element.Pinned);

			void ReadElements (IOperation target, IOperation value)
			{
				var elements = value;
				while (elements is IConversionOperation conversion)
					elements = conversion.Operand;
				if (target is ITupleOperation targets && elements is ITupleOperation values) {
					for (var i = 0; i < targets.Elements.Length; i++)
						ReadElements (targets.Elements [i], values.Elements [i]);
				} else {
					assignments.Add ((target, Evaluate (value, state, exceptions, observe)));
				}
			}
		case ICompoundAssignmentOperation assignment:
			var compound = Evaluate (assignment.Target, state, exceptions, observe) | Evaluate (assignment.Value, state, exceptions, observe);
			state.Assign (assignment.Target, compound);
			return compound;
		case IIncrementOrDecrementOperation increment:
			return Evaluate (increment.Target, state, exceptions, observe);
		case IConversionOperation conversion:
			return Evaluate (conversion.Operand, state, exceptions, observe);
		case IUnaryOperation unary:
			return Evaluate (unary.Operand, state, exceptions, observe)
				&& unary.OperatorKind is UnaryOperatorKind.BitwiseNegation or UnaryOperatorKind.Plus or UnaryOperatorKind.Minus;
		case IBinaryOperation binary:
			var left = Evaluate (binary.LeftOperand, state, exceptions, observe);
			var right = Evaluate (binary.RightOperand, state, exceptions, observe);
			return (left || right) && (binary.OperatorKind is BinaryOperatorKind.Add or BinaryOperatorKind.Subtract
				or BinaryOperatorKind.And or BinaryOperatorKind.Or or BinaryOperatorKind.ExclusiveOr
				or BinaryOperatorKind.LeftShift or BinaryOperatorKind.RightShift or BinaryOperatorKind.UnsignedRightShift)
				&& !(binary.OperatorKind == BinaryOperatorKind.Subtract && binary.Type is not IPointerTypeSymbol
					&& IsConvertedPointer (binary.LeftOperand) && IsConvertedPointer (binary.RightOperand));
		case IAddressOfOperation address:
			// Dereferencing copies a value, but taking its address retains the pointer's origin.
			return IsPinnedAddress (address.Reference, state, exceptions, observe);
		case IObjectCreationOperation creation when IsNativeInteger (creation.Type):
			var created = false;
			foreach (var argument in creation.Arguments)
				created |= Evaluate (argument.Value, state, exceptions, observe);
			return created;
		case IInvocationOperation invocation when invocation.Instance is { } receiver && IsNativeInteger (receiver.Type)
			&& invocation.TargetMethod.Name is "ToPointer" or "ToInt32" or "ToInt64" or "ToUInt32" or "ToUInt64":
			var converted = Evaluate (receiver, state, exceptions, observe);
			foreach (var argument in invocation.Arguments)
				Evaluate (argument.Value, state, exceptions, observe);
			return converted;
		case IInvocationOperation invocation when IsNativeInteger (invocation.TargetMethod.ContainingType)
			&& invocation.TargetMethod.IsStatic && invocation.TargetMethod.Name is "Add" or "Subtract":
			var adjusted = false;
			foreach (var argument in invocation.Arguments)
				adjusted |= Evaluate (argument.Value, state, exceptions, observe);
			return adjusted;
		default:
			foreach (var child in operation.ChildOperations)
				Evaluate (child, state, exceptions, observe);
			return false;
		}
	}

	static bool IsConvertedPointer (IOperation operation)
	{
		while (operation is IConversionOperation conversion)
			operation = conversion.Operand;
		return operation is ILocalReferenceOperation { Local.IsFixed: true }
			|| operation is IBinaryOperation { Type: IPointerTypeSymbol } binary
			&& (IsConvertedPointer (binary.LeftOperand) || IsConvertedPointer (binary.RightOperand));
	}

	static bool IsPinnedAddress (IOperation operation, State state, State? exceptions, Action<IOperation, State, State?>? observe)
	{
		if (operation is IFieldReferenceOperation field && field.Instance is { } instance)
			return IsPinnedAddress (instance, state, exceptions, observe);
		if (operation is IArrayElementReferenceOperation array)
			return Evaluate (array.ArrayReference, state, exceptions, observe);
		// Roslyn represents pointer indirection and pointer indexing with OperationKind.None.
		if (operation.Kind == OperationKind.None) {
			var pinned = false;
			foreach (var child in operation.ChildOperations)
				pinned |= Evaluate (child, state, exceptions, observe);
			return pinned;
		}
		return Evaluate (operation, state, exceptions, observe);
	}

	static bool IsNativeInteger (ITypeSymbol? type)
		=> type?.SpecialType is SpecialType.System_IntPtr or SpecialType.System_UIntPtr;
}
