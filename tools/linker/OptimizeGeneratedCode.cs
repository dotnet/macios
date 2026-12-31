// Copyright 2012-2013, 2016 Xamarin Inc. All rights reserved.

using System;
using System.Collections.Generic;
using System.Linq;

using ObjCRuntime;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Linker;
using Mono.Linker.Steps;
using Mono.Tuner;
using MonoTouch.Tuner;

using Xamarin.Bundler;

#nullable enable

namespace Xamarin.Linker {
	public class OptimizeGeneratedCode {
		public static bool IsActiveFor (AssemblyDefinition assembly, Profile profile, AnnotationStore annotations)
		{
			// Unless an assembly is or references our platform assembly, then it won't have anything we need to register
			if (!profile.IsOrReferencesProductAssembly (assembly))
				return false;

			// We only care about assemblies that are being linked.
			if (annotations.GetAction (assembly) != AssemblyAction.Link)
				return false;

			return true;
		}

		// [GeneratedCode] is not enough - e.g. it's used for anonymous delegates even if the 
		// code itself is not tool/compiler generated
		static protected bool IsExport (ICustomAttributeProvider provider)
		{
			return provider.HasCustomAttribute (Namespaces.Foundation, "ExportAttribute");
		}

		// less risky to nop-ify if branches are pointing to this instruction
		static protected void Nop (Instruction ins)
		{
			// Leave 'leave' instructions in place, they might be required for the resulting IL to be correct/verifiable.
			switch (ins.OpCode.Code) {
			case Code.Leave:
			case Code.Leave_S:
				return;
			}
			ins.OpCode = OpCodes.Nop;
			ins.Operand = null;
		}

		internal static bool ValidateInstruction (OptimizeGeneratedCodeData data, MethodDefinition caller, Instruction ins, string operation, Code expected)
		{
			return ValidateInstruction (data.App, caller, ins, operation, expected);
		}

		internal static bool ValidateInstruction (IToolLog log, MethodDefinition caller, Instruction ins, string operation, Code expected)
		{
			if (ins.OpCode.Code != expected) {
				log.Log (1, "Could not {0} in {1} at offset {2}, expected {3} got {4}", operation, caller, ins.Offset, expected, ins);
				return false;
			}

			return true;
		}

		internal static bool ValidateInstruction (IToolLog log, MethodDefinition caller, Instruction ins, string operation, params Code [] expected)
		{
			foreach (var code in expected) {
				if (ins.OpCode.Code == code)
					return true;
			}

			log.Log (1, "Could not {0} in {1} at offset {2}, expected any of [{3}] got {4}", operation, caller, ins.Offset, string.Join (", ", expected), ins);
			return false;
		}

		static int? GetConstantValue (OptimizeGeneratedCodeData data, Instruction? ins)
		{
			if (ins is null)
				return null;

			switch (ins.OpCode.Code) {
			case Code.Ldc_I4_0:
				return 0;
			case Code.Ldc_I4_1:
				return 1;
			case Code.Ldc_I4_2:
				return 2;
			case Code.Ldc_I4_3:
				return 3;
			case Code.Ldc_I4_4:
				return 4;
			case Code.Ldc_I4_5:
				return 5;
			case Code.Ldc_I4_6:
				return 6;
			case Code.Ldc_I4_7:
				return 7;
			case Code.Ldc_I4_8:
				return 8;
			case Code.Ldc_I4:
			case Code.Ldc_I4_S:
				if (ins.Operand is int)
					return (int) ins.Operand;
				if (ins.Operand is sbyte)
					return (sbyte) ins.Operand;
				return null;
#if DEBUG
			case Code.Isinst: // We might be able to calculate a constant value here in the future
			case Code.Ldloc:
			case Code.Ldloca:
			case Code.Ldloc_0:
			case Code.Ldloc_1:
			case Code.Ldloc_2:
			case Code.Ldloc_3:
			case Code.Ldloc_S:
			case Code.Ldloca_S:
			case Code.Ldarg:
			case Code.Ldarg_0:
			case Code.Ldarg_1:
			case Code.Ldarg_2:
			case Code.Ldarg_3:
			case Code.Ldarg_S:
			case Code.Ldarga:
			case Code.Call:
			case Code.Calli:
			case Code.Callvirt:
			case Code.Box:
			case Code.Ldsfld:
			case Code.Dup: // You might think we could get the constant of the previous instruction, but this instruction might be the target of a branch, in which case the question becomes: which instruction was the previous instruction? And that's not a question easily answered without a much more thorough analysis of the code.
			case Code.Ldlen:
			case Code.Ldind_U1:
			case Code.Ldind_U2:
			case Code.Ldind_U4:
			case Code.Ldind_Ref:
			case Code.Conv_I:
			case Code.Conv_I1:
			case Code.Conv_I2:
			case Code.Conv_I4:
			case Code.Conv_I8:
			case Code.Conv_U:
			case Code.Sizeof:
			case Code.Ldfld:
			case Code.Ldflda:
			case Code.Mul:
			case Code.And:
				return null; // just to not hit the CWL below
#endif
			default:
#if DEBUG
				data.App.Log (9, "Unknown conditional instruction: {0}", ins);
#endif
				return null;
			}
		}

		static bool MarkInstructions (OptimizeGeneratedCodeData data, MethodDefinition method, Mono.Collections.Generic.Collection<Instruction> instructions, bool [] reachable, int start, int end)
		{
			if (reachable [start])
				return true; // We've already marked this section of code

			for (int i = start; i < end; i++) {
				reachable [i] = true;

				var ins = instructions [i];
				switch (ins.OpCode.FlowControl) {
				case FlowControl.Branch:
					// Unconditional branch, we continue marking from the instruction that we branch to.
					var br_target = (Instruction) ins.Operand;
					return MarkInstructions (data, method, instructions, reachable, instructions.IndexOf (br_target), instructions.Count);
				case FlowControl.Cond_Branch:
					// Conditional instruction, we need to check if we can calculate a constant value for the condition
					var cond_target = ins.Operand as Instruction;
					bool? branch = null; // did we get a constant value for the condition, and if so, did we branch or not?
					var cond_instruction_count = 0; // The number of instructions that compose the condition

					if (ins.OpCode.Code == Code.Switch) {
						// Treat all branches of the switch statement as reachable.
						// FIXME: calculate the potential constant branch (currently there are no optimizable methods where the switch condition is constant, so this is not needed for now)
						var targets = ins.Operand as Instruction [];
						if (targets is null) {
							data.App.Log (4, "Can't optimize {0} because of unknown target of branch instruction {1} {2}", method, ins, ins.Operand);
							return false;
						}
						foreach (var target in targets) {
							// not constant, continue marking both this code sequence and the branched sequence
							if (!MarkInstructions (data, method, instructions, reachable, instructions.IndexOf (target), end))
								return false;
						}
						return MarkInstructions (data, method, instructions, reachable, instructions.IndexOf (ins.Next), end);
					}

					if (cond_target is null) {
						data.App.Log (4, "Can't optimize {0} because of unknown target of branch instruction {1} {2}", method, ins, ins.Operand);
						return false;
					}

					switch (ins.OpCode.Code) {
					case Code.Brtrue:
					case Code.Brtrue_S: {
						var v = GetConstantValue (data, ins.Previous);
						if (v.HasValue)
							branch = v.Value != 0;
						cond_instruction_count = 2;
						break;
					}
					case Code.Brfalse:
					case Code.Brfalse_S: {
						var v = GetConstantValue (data, ins.Previous);
						if (v.HasValue)
							branch = v.Value == 0;
						cond_instruction_count = 2;
						break;
					}
					case Code.Beq:
					case Code.Beq_S: {
						var x1 = GetConstantValue (data, ins.Previous?.Previous);
						var x2 = GetConstantValue (data, ins.Previous);
						if (x1.HasValue && x2.HasValue)
							branch = x1.Value == x2.Value;
						cond_instruction_count = 3;
						break;
					}
					case Code.Bne_Un:
					case Code.Bne_Un_S: {
						var x1 = GetConstantValue (data, ins.Previous?.Previous);
						var x2 = GetConstantValue (data, ins.Previous);
						if (x1.HasValue && x2.HasValue)
							branch = x1.Value != x2.Value;
						cond_instruction_count = 3;
						break;
					}
					case Code.Ble:
					case Code.Ble_S:
					case Code.Ble_Un:
					case Code.Ble_Un_S: {
						var x1 = GetConstantValue (data, ins.Previous?.Previous);
						var x2 = GetConstantValue (data, ins.Previous);
						if (x1.HasValue && x2.HasValue)
							branch = x1.Value <= x2.Value;
						cond_instruction_count = 3;
						break;
					}
					case Code.Blt:
					case Code.Blt_S:
					case Code.Blt_Un:
					case Code.Blt_Un_S: {
						var x1 = GetConstantValue (data, ins.Previous?.Previous);
						var x2 = GetConstantValue (data, ins.Previous);
						if (x1.HasValue && x2.HasValue)
							branch = x1.Value < x2.Value;
						cond_instruction_count = 3;
						break;
					}
					case Code.Bge:
					case Code.Bge_S:
					case Code.Bge_Un:
					case Code.Bge_Un_S: {
						var x1 = GetConstantValue (data, ins.Previous?.Previous);
						var x2 = GetConstantValue (data, ins.Previous);
						if (x1.HasValue && x2.HasValue)
							branch = x1.Value >= x2.Value;
						cond_instruction_count = 3;
						break;
					}
					case Code.Bgt:
					case Code.Bgt_S:
					case Code.Bgt_Un:
					case Code.Bgt_Un_S: {
						var x1 = GetConstantValue (data, ins.Previous?.Previous);
						var x2 = GetConstantValue (data, ins.Previous);
						if (x1.HasValue && x2.HasValue)
							branch = x1.Value > x2.Value;
						cond_instruction_count = 3;
						break;
					}
					default:
						data.App.Log ("Can't optimize {0} because of unknown branch instruction: {1}", method, ins);
						break;
					}

					if (branch.HasValue) {
						// Make sure nothing else in the method branches into the middle of our supposedly constant condition,
						// bypassing our constant calculation. Note that it's not a bad to branch to the _first_ instruction in
						// the sequence (thus the +2 here), just into the middle of it.
						if (AnyBranchTo (data, instructions, instructions [i - cond_instruction_count + 2], ins))
							branch = null;
					}

					if (!branch.HasValue) {
						// not constant, continue marking both this code sequence and the branched sequence
						if (!MarkInstructions (data, method, instructions, reachable, instructions.IndexOf (cond_target), end))
							return false;
					} else {
						// we can remove the branch (and the code that loads the condition), so we mark those instructions as dead.
						for (int a = 0; a < cond_instruction_count; a++)
							reachable [i - a] = false;

						// Now continue marking according to whether we branched or not
						if (branch.Value) {
							// branch always taken
							return MarkInstructions (data, method, instructions, reachable, instructions.IndexOf (cond_target), end);
						} else {
							// branch never taken
							// continue looping
						}
					}
					break;
				case FlowControl.Call:
				case FlowControl.Next:
					// Nothing special, continue marking
					break;
				case FlowControl.Return:
				case FlowControl.Throw:
					// Control flow returns here, so stop marking
					return true;
				case FlowControl.Break:
				case FlowControl.Meta:
				case FlowControl.Phi:
				default:
					data.App.Log (4, "Can't optimize {0} because of unknown flow control for: {1}", method, ins);
					return false;
				}
			}

			return true;
		}

		// Check if there are any branches in the instructions that branch to anywhere between 'first' and 'last' instructions (both inclusive).
		static bool AnyBranchTo (OptimizeGeneratedCodeData data, Mono.Collections.Generic.Collection<Instruction> instructions, Instruction first, Instruction last)
		{
			if (first.Offset > last.Offset) {
				data.App.Log ($"Broken assumption: {first} is after {last}");
				return true; // This is the safe thing to do, since it will prevent inlining
			}

			for (int i = 0; i < instructions.Count; i++) {
				var ins = instructions [i];
				switch (ins.OpCode.FlowControl) {
				case FlowControl.Branch:
				case FlowControl.Cond_Branch:
					var target = ins.Operand as Instruction;
					if (target is not null && target.Offset >= first.Offset && target.Offset <= last.Offset)
						return true;
					break;
				}
			}

			return false;
		}

		static bool EliminateDeadCode (OptimizeGeneratedCodeData data, MethodDefinition caller)
		{
			var modified = false;
			if (data.Optimizations.DeadCodeElimination != true)
				return modified;

			var instructions = caller.Body.Instructions;
			var reachable = new bool [instructions.Count];

			// We walk the instructions in the method, starting with the first instruction,
			// marking all reachable instructions. Any non-reachable instructions at the end
			// can be removed.

			if (!MarkInstructions (data, caller, instructions, reachable, 0, instructions.Count))
				return modified;

			// Handle exception handlers specially, they do not follow normal code flow.
			bool []? reachableExceptionHandlers = null;
			if (caller.Body.HasExceptionHandlers) {
				reachableExceptionHandlers = new bool [caller.Body.ExceptionHandlers.Count];
				for (var e = 0; e < reachableExceptionHandlers.Length; e++) {
					var eh = caller.Body.ExceptionHandlers [e];

					// First check if the protected region is reachable
					var startI = instructions.IndexOf (eh.TryStart);
					var endI = instructions.IndexOf (eh.TryEnd);
					for (int i = startI; i < endI; i++) {
						if (reachable [i]) {
							reachableExceptionHandlers [e] = true;
							break;
						}
					}
					// The protected code isn't reachable, none of the handlers will be executed
					if (!reachableExceptionHandlers [e])
						continue;

					switch (eh.HandlerType) {
					case ExceptionHandlerType.Catch:
						// We don't need catch handlers the reachable instructions are all nops
						var allNops = true;
						for (int i = startI; i < endI; i++) {
							if (instructions [i].OpCode.Code != Code.Nop) {
								allNops = false;
								break;
							}
						}
						if (!allNops) {
							if (!MarkInstructions (data, caller, instructions, reachable, instructions.IndexOf (eh.HandlerStart), instructions.IndexOf (eh.HandlerEnd)))
								return modified;
						}
						break;
					case ExceptionHandlerType.Finally:
						// finally clauses are always executed, even if the protected region is empty
						if (!MarkInstructions (data, caller, instructions, reachable, instructions.IndexOf (eh.HandlerStart), instructions.IndexOf (eh.HandlerEnd)))
							return modified;
						break;
					case ExceptionHandlerType.Fault:
					case ExceptionHandlerType.Filter:
						// FIXME: and until fixed, exit gracefully without doing anything
						data.App.Log (4, "Unhandled exception handler: {0}, skipping dead code elimination for {1}", eh.HandlerType, caller);
						return modified;
					}
				}
			}

			if (Array.IndexOf (reachable, false) == -1)
				return modified; // entire method is reachable

			// Kill branch instructions when there are only dead instructions between the branch instruction and the target of the branch
			for (int i = 0; i < instructions.Count; i++) {
				if (!reachable [i])
					continue;

				var ins = instructions [i];
				if (ins.OpCode.Code != Code.Br && ins.OpCode.Code != Code.Br_S)
					continue;
				var target = ins.Operand as Instruction;
				if (target is null)
					continue;
				if (target.Offset < ins.Offset)
					continue; // backwards branch, keep those

				var start = i + 1;
				var end = instructions.IndexOf (target);
				var any_reachable = false;
				for (int k = start; k < end; k++) {
					if (reachable [k]) {
						any_reachable = true;
						break;
					}
				}
				if (any_reachable)
					continue;

				// The branch instruction just branches over unreachable instructions, so it can be considered unreachable too.
				reachable [i] = false;
			}

			// Check if there are unreachable instructions at the end.
			var last_reachable = Array.LastIndexOf (reachable, true);
			if (last_reachable < reachable.Length - 1) {
				// There are unreachable instructions at the end.
				// We must verify that there are no branches into these instructions.
				// In theory there shouldn't be any (if there are branches into these instructions,
				// they're reachable), but let's still verify just in case.
				var last_reachable_offset = instructions [last_reachable].Offset;
				for (int i = 0; i < last_reachable; i++) {
					if (!reachable [i])
						continue; // Unreachable instructions don't branch anywhere, because they'll be removed.
					var ins = instructions [i];
					switch (ins.OpCode.FlowControl) {
					case FlowControl.Break:
					case FlowControl.Cond_Branch:
						var target = (Instruction) ins.Operand;
						if (target.Offset > last_reachable_offset) {
							data.App.Log (4, "Can't optimize {0} because of branching beyond last instruction alive: {1}", caller, ins);
							return modified;
						}
						break;
					}
				}
			}
#if false
			Console.WriteLine ($"{caller.FullName}:");
			for (int i = 0; i < reachable.Length; i++) {
				Console.WriteLine ($"{(reachable [i] ? "   " : "-  ")} {instructions [i]}");
				if (!reachable [i])
					Nop (instructions [i]);
			}
			Console.WriteLine ();
#endif

			// Exterminate, exterminate, exterminate
			for (int i = 0; i < reachable.Length; i++) {
				if (!reachable [i]) {
					Nop (instructions [i]);
					modified = true;
				}
			}

			// Remove exception handlers
			if (reachableExceptionHandlers is not null) {
				for (int i = reachableExceptionHandlers.Length - 1; i >= 0; i--) {
					if (reachableExceptionHandlers [i])
						continue;
					caller.Body.ExceptionHandlers.RemoveAt (i);
					modified = true;
				}
			}

			// Remove unreachable instructions (nops) at the end, because the last instruction can only be ret/throw/backwards branch.
			for (int i = last_reachable + 1; i < reachable.Length; i++) {
				instructions.RemoveAt (last_reachable + 1);
				modified = true;
			}

			return modified;
		}

		static bool GetIsExtensionType (TypeDefinition type)
		{
			// if 'type' inherits from NSObject inside an assembly that has [GeneratedCode]
			// or for static types used for optional members (using extensions methods), they can be optimized too
			return type.IsSealed && type.IsAbstract && type.Name.EndsWith ("_Extensions", StringComparison.Ordinal);
		}

		public static bool OptimizeMethod (OptimizeGeneratedCodeData data, MethodDefinition method)
		{
			var modified = false;

			if (!method.HasBody)
				return modified;

			if (method.IsBindingImplOptimizableCode (data.LinkContext)) {
				// We optimize all methods that have the [BindingImpl (BindingImplAttributes.Optimizable)] attribute.
			} else if (method.IsGeneratedCode (data.LinkContext) && (
				GetIsExtensionType (method.DeclaringType)
				|| IsExport (method))) {
				// We optimize methods that have the [GeneratedCodeAttribute] and is either an extension type or an exported method
			} else {
				// but it would be too risky to apply on user-generated code
				return modified;
			}

			if (ProcessProtocolInterfaceStaticConstructor (data, method))
				return true;

			var instructions = method.Body.Instructions;
			for (int i = 0; i < instructions.Count; i++) {
				var ins = instructions [i];
				switch (ins.OpCode.Code) {
				case Code.Newobj:
				case Code.Call:
					modified |= ProcessCalls (data, method, ins, out var instructionsAddedOrRemoved);
					i += instructionsAddedOrRemoved;
					break;
				}
			}

			modified |= EliminateDeadCode (data, method);
			return modified;
		}

		// Returns the number of instructions added (or removed) in the 'instructionsAddedOrRemoved' parameter.
		// Returns true if any modifications were done.
		static bool ProcessCalls (OptimizeGeneratedCodeData data, MethodDefinition caller, Instruction ins, out int instructionsAddedOrRemoved)
		{
			var modified = false;
			instructionsAddedOrRemoved = 0;
			var mr = ins.Operand as MethodReference;
			switch (mr?.Name) {
			case "get_IsDirectBinding":
				modified |= ProcessIsDirectBinding (data, caller, ins);
				break;
			case "SetupBlock":
			case "SetupBlockUnsafe":
				modified |= ProcessSetupBlock (data, caller, ins, out instructionsAddedOrRemoved);
				break;
			case ".ctor":
				if (mr.DeclaringType.Is (Namespaces.ObjCRuntime, "ObjCSuper")) {
					modified |= ProcessObjCSuperConstructor (data, caller, ins);
					break;
				}
				if (!mr.DeclaringType.Is (Namespaces.ObjCRuntime, "BlockLiteral"))
					break;
				return ProcessBlockLiteralConstructor (data, caller, ins, out instructionsAddedOrRemoved);
			}

			return modified;
		}

		static bool IsLoadLocalAddress (Instruction ins, VariableDefinition? variable = null)
		{
			if (ins.OpCode.Code != Code.Ldloca && ins.OpCode.Code != Code.Ldloca_S)
				return false;
			return variable is null || ins.Operand == variable;
		}

		static bool IsVariableReference (Instruction ins, VariableDefinition variable)
		{
			return ins.OpCode.Code switch {
				Code.Ldloc_0 or Code.Stloc_0 => variable.Index == 0,
				Code.Ldloc_1 or Code.Stloc_1 => variable.Index == 1,
				Code.Ldloc_2 or Code.Stloc_2 => variable.Index == 2,
				Code.Ldloc_3 or Code.Stloc_3 => variable.Index == 3,
				_ => ins.Operand == variable,
			};
		}

		static MethodDefinition? GetObjCMsgSendSuperPInvoke (Instruction ins)
		{
			if (ins.OpCode.Code != Code.Call || ins.Operand is not MethodReference mr)
				return null;
			if (!mr.Name.Contains ("objc_msgSendSuper", StringComparison.Ordinal))
				return null;
			var md = mr.Resolve ();
			if (md is null || !md.IsPInvokeImpl || md.PInvokeInfo?.Module?.Name != "/usr/lib/libobjc.dylib")
				return null;
			if (md.PInvokeInfo.EntryPoint != "objc_msgSendSuper" && md.PInvokeInfo.EntryPoint != "objc_msgSendSuper_stret")
				return null;
			return md;
		}

		// Gets the number of values a (non-branching) instruction pops from and pushes onto the stack.
		// Returns false for instructions that generated code doesn't use for message send arguments.
		static bool TryGetStackChange (Instruction ins, out int popped, out int pushed)
		{
			var method = ins.OpCode.Code is Code.Call or Code.Callvirt ? ins.Operand as MethodReference : null;
			popped = ins.OpCode.StackBehaviourPop switch {
				StackBehaviour.Pop0 => 0,
				StackBehaviour.Pop1 or StackBehaviour.Popi or StackBehaviour.Popref => 1,
				StackBehaviour.Pop1_pop1 or StackBehaviour.Popi_pop1 or StackBehaviour.Popi_popi or StackBehaviour.Popref_pop1 or StackBehaviour.Popref_popi => 2,
				StackBehaviour.Varpop when method is not null => method.Parameters.Count + (method.HasThis ? 1 : 0),
				_ => -1,
			};
			pushed = ins.OpCode.StackBehaviourPush switch {
				StackBehaviour.Push0 => 0,
				StackBehaviour.Push1_push1 => 2,
				StackBehaviour.Varpush when method is not null => method.ReturnType.Is ("System", "Void") ? 0 : 1,
				StackBehaviour.Varpush => -1,
				_ => 1,
			};
			return popped >= 0 && pushed >= 0;
		}

		// Generated bindings use a single message send when they don't know whether the object is a direct
		// binding or not (because a super call is needed for subclasses):
		//
		//     var __objc_super__ = new ObjCSuper (this, IsDirectBinding);
		//     ret = Messaging.X_objc_msgSendSuper_Y (&__objc_super__, selector, args...);
		//
		// If IsDirectBinding has been inlined to 'true' (in ProcessIsDirectBinding), change this into
		// a normal message send, which is what the runtime would do anyway:
		//
		//     ret = Messaging.X_objc_msgSend_Y (this.Handle, selector, args...);
		//
		// This is the IL (after ProcessIsDirectBinding), and what it's changed into:
		//
		//     ldloca V                                     => nop
		//     ldarg.0                                      => nop
		//     nop       // was 'ldarg.0'                   => nop
		//     ldc.i4.1  // was 'call get_IsDirectBinding'  => nop
		//     call ObjCSuper::.ctor (NSObject, bool)       => nop
		//     ...
		//     ldloca V                                     => ldarg.0
		//     conv.u                                       => call NSObject::get_Handle ()
		//                                                     call NativeHandle::op_Implicit (NativeHandle)
		//     <selector and arguments>
		//     call X_objc_msgSendSuper_Y                   => call X_objc_msgSend_Y
		//
		// The C# compiler may also create the struct first, and then copy it into the variable:
		//
		//     ldarg.0                                      => nop
		//     nop       // was 'ldarg.0'                   => nop
		//     ldc.i4.1  // was 'call get_IsDirectBinding'  => nop
		//     newobj ObjCSuper::.ctor (NSObject, bool)     => nop
		//     stloc V                                      => nop
		//
		// The new code is 1 byte smaller than what the C# compiler emitted (before IsDirectBinding was inlined), or the same size
		// for 'stloc.0' to 'stloc.3', and nothing may branch into the middle of it (the code after the second 'ldloca V' grows),
		// so short branches across it stay in range.
		static bool ProcessObjCSuperConstructor (OptimizeGeneratedCodeData data, MethodDefinition caller, Instruction ins)
		{
			if (data.Optimizations.InlineIsDirectBinding != true)
				return false;

			if (!caller.HasThis)
				return false;

			var ctor = (MethodReference) ins.Operand;
			if (ctor.Parameters.Count != 2 || !ctor.Parameters [1].ParameterType.Is ("System", "Boolean"))
				return false;

			// Check that IsDirectBinding was inlined to 'true', and that the struct is created for 'this'.
			var isDirectBinding = ins.Previous;
			var inlinedThis = isDirectBinding?.Previous;
			var objArgument = inlinedThis?.Previous;
			if (isDirectBinding?.OpCode.Code != Code.Ldc_I4_1 || inlinedThis?.OpCode.Code != Code.Nop || objArgument is null || objArgument.OpCode.Code != Code.Ldarg_0)
				return false;

			// Find the first and the last instruction that creates the struct, and the variable for the struct.
			Instruction? first;
			Instruction? last;
			VariableDefinition? variable;
			if (ins.OpCode.Code == Code.Newobj) {
				first = objArgument;
				last = ins.Next;
				variable = last?.OpCode.Code switch {
					Code.Stloc_0 => caller.Body.Variables [0],
					Code.Stloc_1 => caller.Body.Variables [1],
					Code.Stloc_2 => caller.Body.Variables [2],
					Code.Stloc_3 => caller.Body.Variables [3],
					Code.Stloc or Code.Stloc_S => (VariableDefinition) last.Operand,
					_ => null,
				};
			} else {
				first = objArgument.Previous;
				last = ins;
				variable = first is not null && IsLoadLocalAddress (first) ? (VariableDefinition) first.Operand : null;
			}
			if (first is null || last is null || variable is null)
				return false;

			// The struct won't be initialized anymore, so it can't be used anywhere else.
			if (caller.Body.Instructions.Count (v => IsVariableReference (v, variable)) != 2)
				return false;

			// Find where the address of the struct is loaded ('ldloca V; conv.u'). Only allow argument and local loads in between:
			// the handle of the object is read when the struct is created, so nothing may change it before the handle is read again.
			var use = last.Next;
			while (use is not null && !IsLoadLocalAddress (use, variable)) {
				if (use.OpCode.Code is not (Code.Nop or Code.Ldarg_0 or Code.Ldarg_1 or Code.Ldarg_2 or Code.Ldarg_3 or Code.Ldarg_S or Code.Ldarg or Code.Ldloc_0 or Code.Ldloc_1 or Code.Ldloc_2 or Code.Ldloc_3 or Code.Ldloc_S or Code.Ldloc))
					return false;
				use = use.Next;
			}
			var convU = use?.Next;
			if (use is null || convU?.OpCode.Code != Code.Conv_U)
				return false;

			// Find the call to objc_msgSendSuper, and check that the address of the struct is only used as its first
			// argument: the instructions in between must only push the other arguments.
			MethodDefinition? superMethod = null;
			var stackDepth = 0; // the number of values on the stack on top of the address of the struct
			var msgSend = convU.Next;
			for (; msgSend is not null; msgSend = msgSend.Next) {
				superMethod = GetObjCMsgSendSuperPInvoke (msgSend);
				if (superMethod is not null)
					break;
				if (msgSend.OpCode.FlowControl is not (FlowControl.Next or FlowControl.Call) || !TryGetStackChange (msgSend, out var popped, out var pushed) || popped > stackDepth)
					return false;
				stackDepth += pushed - popped;
			}
			if (msgSend is null || superMethod is null || stackDepth != superMethod.Parameters.Count - 1)
				return false;

			// Don't change anything if there are branches into the middle of the code that's changed (see the comment above).
			var changedInstructions = new HashSet<Instruction> ();
			for (var i = first.Next; i is not null && i != msgSend.Next; i = i.Next)
				changedInstructions.Add (i);
			if (caller.Body.Instructions.Any (v => v.Operand is Instruction target ? changedInstructions.Contains (target) : v.Operand is Instruction [] targets && targets.Any (changedInstructions.Contains)))
				return false;

			// Find the corresponding P/Invoke to objc_msgSend.
			if (!data.DirectMessageSendDefinitions.TryGetValue (superMethod, out var directMethod)) {
				var directName = superMethod.Name.Replace ("objc_msgSendSuper", "objc_msgSend");
				var directEntryPoint = superMethod.PInvokeInfo.EntryPoint.Replace ("objc_msgSendSuper", "objc_msgSend");
				directMethod = superMethod.DeclaringType.Methods.FirstOrDefault (v =>
					v.Name == directName &&
					v.IsPInvokeImpl &&
					v.PInvokeInfo.EntryPoint == directEntryPoint &&
					v.PInvokeInfo.Module.Name == superMethod.PInvokeInfo.Module.Name &&
					(v.Attributes & MethodAttributes.MemberAccessMask) == (superMethod.Attributes & MethodAttributes.MemberAccessMask) &&
					v.ReturnType.FullName == superMethod.ReturnType.FullName &&
					v.Parameters.Count == superMethod.Parameters.Count &&
					v.Parameters [0].ParameterType.Is ("System", "IntPtr") &&
					v.Parameters.Skip (1).Select (p => p.ParameterType.FullName).SequenceEqual (superMethod.Parameters.Skip (1).Select (p => p.ParameterType.FullName)));
				data.DirectMessageSendDefinitions [superMethod] = directMethod;
			}
			if (directMethod is null)
				return false;

			data.NSObjectGetHandleDefinition ??= ctor.Parameters [0].ParameterType.Resolve ()?.Methods.FirstOrDefault (v => v.Name == "get_Handle" && v.HasThis && !v.HasParameters);
			data.NativeHandleToIntPtrDefinition ??= data.NSObjectGetHandleDefinition?.ReturnType.Resolve ()?.Methods.FirstOrDefault (v =>
				v.Name == "op_Implicit" &&
				v.ReturnType.Is ("System", "IntPtr") &&
				v.Parameters.Count == 1 &&
				v.Parameters [0].ParameterType.Is (Namespaces.ObjCRuntime, "NativeHandle"));
			var getHandle = data.NSObjectGetHandleDefinition;
			var toIntPtr = data.NativeHandleToIntPtrDefinition;
			if (getHandle is null || toIntPtr is null)
				return false;

			for (var i = first; i is not null && i != last.Next; i = i.Next)
				Nop (i);
			use.OpCode = OpCodes.Ldarg_0;
			use.Operand = null;
			convU.OpCode = OpCodes.Call;
			convU.Operand = caller.Module.ImportReference (getHandle);
			caller.Body.GetILProcessor ().InsertAfter (convU, Instruction.Create (OpCodes.Call, caller.Module.ImportReference (toIntPtr)));
			msgSend.Operand = caller.Module.ImportReference (directMethod);
			return true;
		}

		static bool? IsDirectBindingConstant (OptimizeGeneratedCodeData data, TypeDefinition type)
		{
			return type.IsNSObject (data.LinkContext) ? type.GetIsDirectBindingConstant (data.LinkContext) : null;
		}

		static bool ProcessIsDirectBinding (OptimizeGeneratedCodeData data, MethodDefinition caller, Instruction ins)
		{
			const string operation = "inline IsDirectBinding";

			if (data.Optimizations.InlineIsDirectBinding != true)
				return false;

			bool? isdirectbinding_constant = IsDirectBindingConstant (data, caller.DeclaringType);

			// If we don't know the constant isdirectbinding value, then we can't inline anything
			if (!isdirectbinding_constant.HasValue)
				return false;

			// Verify we're checking the right get_IsDirectBinding call
			var mr = ins.Operand as MethodReference;
			if (mr is null || !mr.DeclaringType.Is (Namespaces.Foundation, "NSObject"))
				return false;

			// Verify a few assumptions before doing anything
			if (!ValidateInstruction (data.App, caller, ins.Previous, operation, Code.Ldarg_0))
				return false;

			if (!ValidateInstruction (data.App, caller, ins, operation, Code.Call))
				return false;

			// Clearing the branch succeeded, so clear the condition too
			// ldarg.0
			Nop (ins.Previous);
			// call System.Boolean Foundation.NSObject::get_IsDirectBinding()
			ins.OpCode = isdirectbinding_constant.Value ? OpCodes.Ldc_I4_1 : OpCodes.Ldc_I4_0;
			ins.Operand = null;
			return true;
		}

		static bool ProcessSetupBlock (OptimizeGeneratedCodeData data, MethodDefinition caller, Instruction ins, out int instructionsAddedOrRemoved)
		{
			instructionsAddedOrRemoved = 0;
			if (data.Optimizations.OptimizeBlockLiteralSetupBlock != true)
				return false;

			// This will optimize calls to SetupBlock and SetupBlockUnsafe by calculating the signature for the block
			// (which both SetupBlock and SetupBlockUnsafe do), and then rewrite the code to call SetupBlockImpl instead
			// (which takes the block signature as an argument instead of calculating it). This is required to
			// remove the dynamic registrar, because calculating the block signature is done in the dynamic registrar.
			//
			// This code is a mirror of the code in BlockLiteral.SetupBlock (to calculate the block signature).
			var mr = ins.Operand as MethodReference;
			if (mr is null || !mr.DeclaringType.Is (Namespaces.ObjCRuntime, "BlockLiteral"))
				return false;

			if (caller.DeclaringType.Is ("ObjCRuntime", "BlockLiteral")) {
				switch (caller.Name) {
				case "GetBlockForDelegate":
				case "CreateBlockForDelegate":
					// These methods contain a non-optimizable call to SetupBlock, and this way we don't show any warnings to users about things they can't do anything about.
					return false;
				}
			}

			string? signature = null;
			try {
				// We need to figure out the type of the first argument to the call to SetupBlock[Impl].
				// 
				// Example sequence:
				//
				// ldsfld ObjCRuntime.Trampolines/DJSContextExceptionHandler ObjCRuntime.Trampolines/SDJSContextExceptionHandler::Handler
				// ldarg.1
				// call System.Void ObjCRuntime.BlockLiteral::SetupBlockUnsafe(System.Delegate, System.Delegate)
				// 

				// Locating the instruction that loads the first argument can be complicated, so we simplify by making a few assumptions:
				// 1. The instruction immediately before the call instruction (which would load the last argument) is a Push1/Pop0 instruction. 
				//    This avoids running into trouble when the instruction does something else (it could be a any other instruction, which would throw off the next calculations)
				// 2. We have a approved list of instructions we know how to calculate the type for, and which we use on the second to last instruction before the call instruction

				// First verify the Push1/Pop0 behavior in point 1.
				var prev = ins.Previous;
				while (prev.OpCode.Code == Code.Nop)
					prev = prev.Previous; // Skip any nops.
				if (prev.OpCode.StackBehaviourPush != StackBehaviour.Push1) {
					//todo: localize mmp error 2106
					ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2106, caller, ins, Errors.MM2106, caller, ins.Offset, mr.Name, prev));
					return false;
				} else if (prev.OpCode.StackBehaviourPop != StackBehaviour.Pop0) {
					ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2106, caller, ins, Errors.MM2106, caller, ins.Offset, mr.Name, prev));
					return false;
				}

				var loadTrampolineInstruction = prev.Previous;
				while (loadTrampolineInstruction.OpCode.Code == Code.Nop)
					loadTrampolineInstruction = loadTrampolineInstruction.Previous; // Skip any nops.

				// Then find the type of the previous instruction (the first argument to SetupBlock[Unsafe])
				var trampolineDelegateType = GetPushedType (caller, loadTrampolineInstruction);
				if (trampolineDelegateType is null) {
					ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2106, caller, ins, Errors.MM2106_A, caller, ins.Offset, mr.Name, loadTrampolineInstruction));
					return false;
				}

				if (trampolineDelegateType.Is ("System", "Delegate") || trampolineDelegateType.Is ("System", "MulticastDelegate")) {
					ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2106, caller, ins, Errors.MM2106_B, caller, trampolineDelegateType.FullName, mr.Name));
					return false;
				}

				if (!data.LinkContext.App.StaticRegistrar.TryComputeBlockSignature (caller, trampolineDelegateType, out var exception, out signature)) {
					ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2106, exception, caller, ins, Errors.MM2106_D, caller, ins.Offset, exception.Message));
					return false;

				}
			} catch (Exception e) {
				ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2106, e, caller, ins, Errors.MM2106_D, caller, ins.Offset, e.Message));
				return false;
			}

			// We got the information we need: rewrite the IL.
			var instructions = caller.Body.Instructions;
			var index = instructions.IndexOf (ins);
			// Inject the extra arguments
			instructions.Insert (index, Instruction.Create (OpCodes.Ldstr, signature));
			instructions.Insert (index, Instruction.Create (mr.Name == "SetupBlockUnsafe" ? OpCodes.Ldc_I4_0 : OpCodes.Ldc_I4_1));
			// Change the call to call SetupBlockImpl instead
			ins.Operand = GetBlockSetupImpl (data, caller, ins);

			//data.App.Log (4, "Optimized call to BlockLiteral.SetupBlock in {0} at offset {1} with delegate type {2} and signature {3}", caller, ins.Offset, delegateType.FullName, signature);
			instructionsAddedOrRemoved = 2;
			return true;
		}

		internal static bool IsBlockLiteralCtor_Type_String (MethodDefinition md)
		{
			if (!md.HasParameters)
				return false;

			if (md.Parameters.Count != 4)
				return false;

			if (!(md.Parameters [0].ParameterType is PointerType pt) || !pt.ElementType.Is ("System", "Void"))
				return false;

			if (!md.Parameters [1].ParameterType.Is ("System", "Object"))
				return false;

			if (!md.Parameters [2].ParameterType.Is ("System", "Type"))
				return false;

			if (!md.Parameters [3].ParameterType.Is ("System", "String"))
				return false;

			return true;
		}

		static bool ProcessBlockLiteralConstructor (OptimizeGeneratedCodeData data, MethodDefinition caller, Instruction ins, out int instructionsAddedOrRemoved)
		{
			instructionsAddedOrRemoved = 0;

			if (data.Optimizations.OptimizeBlockLiteralSetupBlock != true)
				return false;

			// This will optimize calls to this BlockLiteral constructor:
			//     (void* ptr, object context, Type trampolineType, string trampolineMethod)
			// by calculating the signature for the block using the last two arguments,
			// and then rewrite the code to call this constructor overload instead:
			//     (void* ptr, object context, string signature)
			// This is required to  remove the dynamic registrar, because calculating the block signature
			// is done in the dynamic registrar.
			//
			// This code is a mirror of the code in BlockLiteral.SetupBlock (to calculate the block signature).
			var mr = ins.Operand as MethodReference;
			if (mr is null || !mr.DeclaringType.Is (Namespaces.ObjCRuntime, "BlockLiteral"))
				return false;

			var md = mr.Resolve ();
			if (md is null || !IsBlockLiteralCtor_Type_String (md))
				return false;

			string? signature = null;
			Instruction? sequenceStart;
			try {
				// We need to figure out the last argument to the call to the ctor
				// 
				// Example sequence:
				//
				// ldarg.0
				// ldarg.1
				// ldtoken ...
				// call System.Type System.Type::GetTypeFromHandle(System.RuntimeTypeHandle)
				// ldstr ...
				// newobj BlockLiteral (void*, System.Object, System.Type, System.String)
				// 

				// Verify 'ldstr ...'
				var loadString = GetPreviousSkippingNops (ins);
				if (loadString.OpCode != OpCodes.Ldstr) {
					ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2106, caller, ins, Errors.MM2106 /* Could not optimize the call to BlockLiteral.{2} in {0} at offset {1} because the previous instruction was unexpected ({3}) */, caller, ins.Offset, mr.Name, loadString));
					return false;
				}

				// Verify 'call System.Type System.Type::GetTypeFromHandle(System.RuntimeTypeHandle)' 
				var callGetTypeFromHandle = GetPreviousSkippingNops (loadString);
				if (callGetTypeFromHandle.OpCode != OpCodes.Call || !(callGetTypeFromHandle.Operand is MethodReference methodOperand) || methodOperand.Name != "GetTypeFromHandle" || !methodOperand.DeclaringType.Is ("System", "Type")) {
					ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2106, caller, ins, Errors.MM2106 /* Could not optimize the call to BlockLiteral.{2} in {0} at offset {1} because the previous instruction was unexpected ({3}) */, caller, ins.Offset, mr.Name, callGetTypeFromHandle));
					return false;
				}

				// Verify 'ldtoken ...'
				var loadType = GetPreviousSkippingNops (callGetTypeFromHandle);
				if (loadType.OpCode != OpCodes.Ldtoken) {
					ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2106, caller, ins, Errors.MM2106 /* Could not optimize the call to BlockLiteral.{2} in {0} at offset {1} because the previous instruction was unexpected ({3}) */, caller, ins.Offset, mr.Name, loadType));
					return false;
				}

				// Then find the type of the previous instruction
				var trampolineContainerTypeReference = loadType.Operand as TypeReference;
				if (trampolineContainerTypeReference is null) {
					ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2106, caller, ins, Errors.MM2106 /* Could not optimize the call to BlockLiteral.{2} in {0} at offset {1} because the previous instruction was unexpected ({3}) */, caller, ins.Offset, mr.Name, loadType.Operand));
					return false;
				}

				var trampolineContainerType = trampolineContainerTypeReference.Resolve ();
				if (trampolineContainerType is null) {
					ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2106, caller, ins, Errors.MM2106 /* Could not optimize the call to BlockLiteral.{2} in {0} at offset {1} because the previous instruction was unexpected ({3}) */, caller, ins.Offset, mr.Name, trampolineContainerTypeReference));
					return false;
				}

				// Find the trampoline method
				var trampolineMethodName = (string) loadString.Operand;
				var trampolineMethods = trampolineContainerType.Methods.Where (v => v.Name == trampolineMethodName).ToArray ();
				if (!trampolineMethods.Any ()) {
					ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2106, caller, ins, Errors.MX2106_E1 /* Could not optimize the call to BlockLiteral.{2} in {0} at offset {1} because no method named '{3}' was found in the type '{4}'. */, caller, ins.Offset, mr.Name, trampolineMethodName, trampolineContainerType.FullName));
					return false;
				} else if (trampolineMethods.Count () > 1) {
					ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2106, caller, ins, Errors.MX2106_E2 /* Could not optimize the call to BlockLiteral.{2} in {0} at offset {1} because more than one method named '{3}' was found in the type '{4}'. */, caller, ins.Offset, mr.Name, trampolineMethodName, trampolineContainerType.FullName));
					return false;
				}
				var trampolineMethod = trampolineMethods [0];
				if (!trampolineMethod.HasParameters || trampolineMethod.Parameters.Count < 1) {
					ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2106, caller, ins, Errors.MX2106_F /* Could not optimize the call to BlockLiteral.{2} in {0} at offset {1} because the method '{3}' must have at least one parameter. */, caller, ins.Offset, mr.Name, trampolineContainerType.FullName + "::" + trampolineMethodName));
					return false;
				}

				// Check that the method's first parameter is either IntPtr, void* or BlockLiteral*
				var firstParameterType = trampolineMethod.Parameters [0].ParameterType;
				if (firstParameterType.Is ("System", "IntPtr")) {
					// ok
				} else if (firstParameterType is PointerType ptrType) {
					var ptrTargetType = ptrType.ElementType;
					if (!(ptrTargetType.Is ("System", "Void") || ptrTargetType.Is ("ObjCRuntime", "BlockLiteral"))) {
						ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2106, caller, ins, Errors.MX2106_G /* Could not optimize the call to BlockLiteral.{2} in {0} at offset {1} because the first parameter in the method '{3}' isn't 'System.IntPtr', 'void*' or 'ObjCRuntime.BlockLiteral*' (it's '{4}') */, caller, ins.Offset, mr.Name, trampolineContainerType.FullName + "::" + trampolineMethodName, firstParameterType.FullName));
						return false;
					}
					// ok
				} else {
					ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2106, caller, ins, Errors.MX2106_G /* Could not optimize the call to BlockLiteral.{2} in {0} at offset {1} because the first parameter in the method '{3}' isn't 'System.IntPtr', 'void*' or 'ObjCRuntime.BlockLiteral*' (it's '{4}') */, caller, ins.Offset, mr.Name, trampolineContainerType.FullName + "::" + trampolineMethodName, firstParameterType.FullName));
					return false;
				}

				// Check that the method has [UnmanagedCallersOnly]
				if (!trampolineMethod.HasCustomAttributes || !trampolineMethod.CustomAttributes.Any (v => v.AttributeType.Is ("System.Runtime.InteropServices", "UnmanagedCallersOnlyAttribute"))) {
					ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2106, caller, ins, Errors.MX2106_H /* Could not optimize the call to BlockLiteral.{2} in {0} at offset {1} because the method '{3}' does not have an [UnmanagedCallersOnly] attribute. */, caller, ins.Offset, mr.Name, trampolineContainerType.FullName + "::" + trampolineMethodName));
					return false;
				}

				var userDelegateType = data.LinkContext.App.StaticRegistrar.GetUserDelegateType (trampolineMethod);
				MethodReference? userMethod = null;
				var blockSignature = true;
				if (userDelegateType is not null) {
					userMethod = data.LinkContext.App.StaticRegistrar.GetDelegateInvoke (userDelegateType);
				} else {
					userMethod = trampolineMethod;
				}

				if (userMethod is null) {
					ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2106, caller, ins, Errors.MM2106_D, caller, ins.Offset, "Could not find delegate invoke method"));
					return false;
				}

				// Calculate the block signature.
				var parameters = new TypeReference [userMethod.Parameters.Count];
				for (int p = 0; p < parameters.Length; p++)
					parameters [p] = userMethod.Parameters [p].ParameterType;
				signature = data.LinkContext.App.StaticRegistrar.ComputeSignature (userMethod.DeclaringType, false, userMethod.ReturnType, parameters, userMethod.Resolve (), isBlockSignature: blockSignature);

				sequenceStart = loadType;
			} catch (Exception e) {
				ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2106, e, caller, ins, Errors.MM2106_D, caller, ins.Offset, e.Message));
				return false;
			}

			// We got the information we need: rewrite the IL.
			var instructions = caller.Body.Instructions;
			var index = instructions.IndexOf (sequenceStart);
			int instructionDiff = 0;
			while (instructions [index] != ins) {
				instructions.RemoveAt (index);
				instructionDiff--;
			}
			// Inject the extra arguments
			instructions.Insert (index, Instruction.Create (OpCodes.Ldstr, signature));
			instructionDiff++;
			// Change the call to call the ctor with the string signature parameter instead
			ins.Operand = GetBlockLiteralConstructor (data, caller, ins);

			data.App.Log (4, "Optimized call to BlockLiteral..ctor in {0} at offset {1} with signature {2}", caller, ins.Offset, signature);
			instructionsAddedOrRemoved = instructionDiff;
			return true;
		}

		static Instruction GetPreviousSkippingNops (Instruction ins)
		{
			do {
				ins = ins.Previous;
			} while (ins.OpCode == OpCodes.Nop);
			return ins;
		}

		static Instruction? SkipNops (Instruction? ins)
		{
			if (ins is null)
				return null;

			while (ins.OpCode == OpCodes.Nop) {
				if (ins.Next is null)
					return null;
				ins = ins.Next;
			}
			return ins;
		}

		// Returns the type of the value pushed on the stack by the given instruction.
		// Returns null for unknown instructions, or for instructions that don't push anything on the stack.
		static TypeReference? GetPushedType (MethodDefinition method, Instruction ins)
		{
			var index = 0;
			switch (ins.OpCode.Code) {
			case Code.Ldloc_0:
			case Code.Ldarg_0:
				index = 0;
				break;
			case Code.Ldloc_1:
			case Code.Ldarg_1:
				index = 1;
				break;
			case Code.Ldloc_2:
			case Code.Ldarg_2:
				index = 2;
				break;
			case Code.Ldloc_3:
			case Code.Ldarg_3:
				index = 3;
				break;
			case Code.Ldloc:
			case Code.Ldloc_S:
				return ((VariableDefinition) ins.Operand).VariableType;
			case Code.Ldarg:
			case Code.Ldarg_S:
				return ((ParameterDefinition) ins.Operand).ParameterType;
			case Code.Ldfld:
			case Code.Ldsfld:
				return ((FieldReference) ins.Operand).FieldType;
			case Code.Call:
			case Code.Calli:
			case Code.Callvirt:
				return ((MethodReference) ins.Operand).ReturnType;
			default:
				return null;
			}

			switch (ins.OpCode.Code) {
			case Code.Ldloc:
			case Code.Ldloc_0:
			case Code.Ldloc_1:
			case Code.Ldloc_2:
			case Code.Ldloc_3:
				return method.Body.Variables [index].VariableType;
			case Code.Ldarg:
			case Code.Ldarg_0:
			case Code.Ldarg_1:
			case Code.Ldarg_2:
			case Code.Ldarg_3:
				if (method.IsStatic) {
					return method.Parameters [index].ParameterType;
				} else if (index == 0) {
					return method.DeclaringType;
				} else {
					return method.Parameters [index - 1].ParameterType;
				}
			default:
				return null;
			}
		}

		static MethodReference GetBlockSetupImpl (OptimizeGeneratedCodeData data, MethodDefinition caller, Instruction ins)
		{
			if (data.SetupBlockImplDefinition is null) {
				var type = data.LinkContext.GetProductAssembly ().MainModule.GetType (Namespaces.ObjCRuntime, "BlockLiteral");
				foreach (var method in type.Methods) {
					if (method.Name != "SetupBlockImpl")
						continue;
					data.SetupBlockImplDefinition = method;
					data.SetupBlockImplDefinition.IsPublic = true; // Make sure the method is callable from the optimized code.
					break;
				}
				if (data.SetupBlockImplDefinition is null)
					throw ErrorHelper.CreateError (data.LinkContext.App, 99, caller, ins, Errors.MX0099, $"could not find the method {Namespaces.ObjCRuntime}.BlockLiteral.SetupBlockImpl");
			}
			return caller.Module.ImportReference (data.SetupBlockImplDefinition);
		}

		static MethodReference GetBlockLiteralConstructor (OptimizeGeneratedCodeData data, MethodDefinition caller, Instruction ins)
		{
			if (data.BlockCtorDefinition is null) {
				var type = data.LinkContext.GetProductAssembly ().MainModule.GetType (Namespaces.ObjCRuntime, "BlockLiteral");
				foreach (var method in type.Methods) {
					if (!method.IsConstructor)
						continue;
					if (method.IsStatic)
						continue;
					if (!method.HasParameters || method.Parameters.Count != 3)
						continue;
					if (!(method.Parameters [0].ParameterType is PointerType pt) || !pt.ElementType.Is ("System", "Void"))
						continue;
					if (!method.Parameters [1].ParameterType.Is ("System", "Object"))
						continue;
					if (!method.Parameters [2].ParameterType.Is ("System", "String"))
						continue;
					data.BlockCtorDefinition = method;
					break;
				}
				if (data.BlockCtorDefinition is null)
					throw ErrorHelper.CreateError (data.LinkContext.App, 99, caller, ins, Errors.MX0099, $"could not find the constructor ObjCRuntime.BlockLiteral (void*, object, string)");
			}
			return caller.Module.ImportReference (data.BlockCtorDefinition);
		}

		static bool ProcessProtocolInterfaceStaticConstructor (OptimizeGeneratedCodeData data, MethodDefinition method)
		{
			// The static cctor in protocol interfaces exists only to preserve the protocol's members, for inspection by the registrar(s).
			// If we're registering protocols, then we don't need to preserve protocol members, because the registrar
			// already knows everything about it => we can remove the static cctor.

			if (!(method.DeclaringType.IsInterface && method.IsStatic && method.IsConstructor && method.HasBody))
				return false;

			if (data.Optimizations.RegisterProtocols != true) {
				data.App.Log (4, "Did not optimize static constructor in the protocol interface {0}: the 'register-protocols' optimization is disabled.", method.DeclaringType.FullName);
				return false;
			}

			if (!method.DeclaringType.HasCustomAttributes || !method.DeclaringType.CustomAttributes.Any (v => v.AttributeType.Is ("Foundation", "ProtocolAttribute"))) {
				data.App.Log (4, "Did not optimize static constructor in the protocol interface {0}: no Protocol attribute found.", method.DeclaringType.FullName);
				return false;
			}

			var ins = SkipNops (method.Body.Instructions.First ());
			if (ins is null) {
				ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2112, method, ins, Errors.MX2112_A /* Could not optimize the static constructor in the interface {0} because it did not have the expected instruction sequence (found end of method too soon). */, method.DeclaringType.FullName));
				return false;
			} else if (ins.OpCode != OpCodes.Ldnull) {
				ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2112, method, ins, Errors.MX2112_B /* Could not optimize the static constructor in the interface {0} because it had an unexpected instruction {1} at offset {2}. */, method.DeclaringType.FullName, ins.OpCode, ins.Offset));
				return false;
			}

			ins = SkipNops (ins.Next);
			if (ins is null) {
				ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2112, method, ins, Errors.MX2112_A /* Could not optimize the static constructor in the interface {0} because it did not have the expected instruction sequence (found end of method too soon). */, method.DeclaringType.FullName));
				return false;
			}
			var callGCKeepAlive = ins;
			if (callGCKeepAlive.OpCode != OpCodes.Call || !(callGCKeepAlive.Operand is MethodReference methodOperand) || methodOperand.Name != "KeepAlive" || !methodOperand.DeclaringType.Is ("System", "GC")) {
				ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2112, method, ins, Errors.MX2112_B /* Could not optimize the static constructor in the interface {0} because it had an unexpected instruction {1} at offset {2}. */, method.DeclaringType.FullName, ins.OpCode, ins.Offset));
				return false;
			}

			ins = SkipNops (ins.Next);
			if (ins is null) {
				ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2112, method, ins, Errors.MX2112_A /* Could not optimize the static constructor in the interface {0} because it did not have the expected instruction sequence (found end of method too soon). */, method.DeclaringType.FullName));
				return false;
			} else if (ins.OpCode != OpCodes.Ret) {
				ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2112, method, ins, Errors.MX2112_B /* Could not optimize the static constructor in the interface {0} because it had an unexpected instruction {1} at offset {2}. */, method.DeclaringType.FullName, ins.OpCode, ins.Offset));
				return false;
			}

			ins = SkipNops (ins.Next);
			if (ins is not null) {
				ErrorHelper.Show (data.App, ErrorHelper.CreateWarning (data.LinkContext.App, 2112, method, ins, Errors.MX2112_B /* Could not optimize the static constructor in the interface {0} because it had an unexpected instruction {1} at offset {2}. */, method.DeclaringType.FullName, ins.OpCode, ins.Offset));
				return false;
			}

			// We can just remove the entire method, however that confuses the linker later on, so just empty it out and remove all the attributes.
			data.App.Log (4, "Optimized static constructor in the protocol interface {0} (static constructor was cleared and custom attributes removed)", method.DeclaringType.FullName);
			method.Body.Instructions.Clear ();
			method.Body.Instructions.Add (Instruction.Create (OpCodes.Ret));

			// Only remove DynamicDependency attributes that takes a single string argument.
			// The generator generates other DynamicDependency attributes, and we don't want to remove those.
			for (var i = method.CustomAttributes.Count - 1; i >= 0; i--) {
				var ca = method.CustomAttributes [i];

				if (!ca.AttributeType.Is ("System.Diagnostics.CodeAnalysis", "DynamicDependencyAttribute"))
					continue;

				if (!ca.HasConstructorArguments)
					continue;

				if (ca.ConstructorArguments.Count != 1)
					continue;

				if (!ca.ConstructorArguments [0].Type.Is ("System", "String"))
					continue;

				method.CustomAttributes.RemoveAt (i);
			}

			return true;
		}
	}

	public class OptimizeGeneratedCodeData {
		public required Xamarin.Tuner.DerivedLinkContext LinkContext;
		public required Optimizations Optimizations;

		public MethodDefinition? SetupBlockImplDefinition;
		public MethodDefinition? BlockCtorDefinition;
		public MethodDefinition? NSObjectGetHandleDefinition;
		public MethodDefinition? NativeHandleToIntPtrDefinition;
		// Maps each objc_msgSendSuper P/Invoke to the corresponding objc_msgSend P/Invoke (or null if there isn't one).
		public Dictionary<MethodDefinition, MethodDefinition?> DirectMessageSendDefinitions = new ();

		public Application App => LinkContext.App;
	}

}
