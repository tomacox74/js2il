using Jroc.HIR;
using Jroc.Services;
using Jroc.Services.ScopesAbi;
using TwoPhase = Jroc.Services.TwoPhaseCompilation;
using Jroc.Utilities;
using Jroc.SymbolTables;

namespace Jroc.IR;

public sealed partial class HIRToLIRLowerer
{
    private void EmitGlobalVarBindingInitializationIfNeeded()
    {
        if (_scope?.UsesScriptSemantics == true)
        {
            var bindings = _scope.Bindings.Values.Where(binding => binding.IsScriptGlobalBinding).ToArray();
            var arguments = new List<TempVariable>();
            foreach (var names in new[]
            {
                bindings.Where(binding => binding.Kind is BindingKind.Let or BindingKind.Const),
                bindings.Where(binding => binding.Kind == BindingKind.Const),
                bindings.Where(binding => binding.Kind == BindingKind.Function || binding.HasHoistedFunctionDeclaration),
                bindings.Where(binding => binding.Kind == BindingKind.Var)
            })
            {
                var argument = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRConstString(string.Join('\0', names.Select(binding => binding.Name)), argument));
                DefineTempStorage(argument, new ValueStorage(ValueStorageKind.Reference, typeof(string)));
                arguments.Add(argument);
            }
            _methodBodyIR.Instructions.Add(new LIRCallIntrinsicStaticVoid(
                nameof(JavaScriptRuntime.ObjectRuntime),
                _scope.UsesGlobalEvalDeclarations
                    ? nameof(JavaScriptRuntime.ObjectRuntime.InstantiateEvalGlobalDeclarations)
                    : nameof(JavaScriptRuntime.ObjectRuntime.InstantiateGlobalDeclarations),
                arguments));
            return;
        }
        if (_scope == null || _scope.Kind != ScopeKind.Global || !_scope.UsesGlobalThisValue)
        {
            return;
        }

        foreach (var binding in _scope.Bindings.Values)
        {
            if (binding.Kind != BindingKind.Var)
            {
                continue;
            }

            var nameTemp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRConstString(binding.Name, nameTemp));
            DefineTempStorage(nameTemp, new ValueStorage(ValueStorageKind.Reference, typeof(string)));

            _methodBodyIR.Instructions.Add(new LIRCallIntrinsicStaticVoid(
                nameof(JavaScriptRuntime.ObjectRuntime),
                nameof(JavaScriptRuntime.ObjectRuntime.EnsureGlobalVarBinding),
                new[] { EnsureObject(nameTemp) }));
        }
    }

    private bool TryApplyInferredNameToDeclarationValue(HIRVariableDeclaration declaration, TempVariable value, out TempVariable namedValue)
        => TryApplyInferredNameToValue(
            declaration.Initializer,
            declaration.InferredName ?? declaration.Name.Name,
            value,
            out namedValue);

    private bool TryLowerExpressionWithInferredName(HIRExpression expression, string inferredName, out TempVariable value)
    {
        var previousName = _pendingAnonymousClassExpressionInferredName;
        if (expression is HIRInitializedUserClassTypeExpression
            {
                IsClassExpression: true
            } initializedClass && string.IsNullOrWhiteSpace(initializedClass.ExplicitName))
        {
            _pendingAnonymousClassExpressionInferredName = inferredName;
        }

        try
        {
            return TryLowerExpression(expression, out value);
        }
        finally
        {
            _pendingAnonymousClassExpressionInferredName = previousName;
        }
    }

    private bool TryApplyInferredNameToValue(
        HIRExpression? initializer,
        string inferredName,
        TempVariable value,
        out TempVariable namedValue)
    {
        namedValue = value;

        if (string.IsNullOrWhiteSpace(inferredName))
        {
            return true;
        }

        string? runtimeMethodName = initializer switch
        {
            HIRInitializedUserClassTypeExpression initializedClassExpr
                when initializedClassExpr.IsClassExpression
                    && initializedClassExpr.Decorators.Count == 0
                    && string.IsNullOrWhiteSpace(initializedClassExpr.ExplicitName)
                => nameof(JavaScriptRuntime.RuntimeServices.SetClassConstructorInferredName),

            HIRFunctionExpression funcExpr
                when funcExpr.CallableId.Semantics.IsAnonymousFunctionExpression
                    && funcExpr.FunctionScope.SyntheticOriginatingNode == null
                => nameof(JavaScriptRuntime.RuntimeServices.SetFunctionInferredName),

            HIRArrowFunctionExpression
                => nameof(JavaScriptRuntime.RuntimeServices.SetFunctionInferredName),

            _ => null
        };

        if (runtimeMethodName == null)
        {
            return true;
        }

        var inferredNameTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRConstString(inferredName, inferredNameTemp));
        DefineTempStorage(inferredNameTemp, new ValueStorage(ValueStorageKind.Reference, typeof(string)));

        namedValue = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
            MethodName: runtimeMethodName,
            Arguments: new[] { EnsureObject(value), EnsureObject(inferredNameTemp) },
            Result: namedValue));
        DefineTempStorage(namedValue, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
        return true;
    }

    private bool TryLowerVariableDeclaration(HIRVariableDeclaration exprStmt)
    {
        // Variable declarations define a new binding in the current scope.
        // Use BindingInfo as key for correct shadowing behavior.
        var binding = exprStmt.Name.BindingInfo;

        if (binding.IsScriptGlobalBinding
            && (binding.Kind != BindingKind.Var || exprStmt.Initializer is null))
        {
            if (exprStmt.Initializer is null && binding.Kind is BindingKind.Var or BindingKind.Function)
            {
                return true;
            }
            var name = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRConstString(binding.Name, name));
            DefineTempStorage(name, new ValueStorage(ValueStorageKind.Reference, typeof(string)));
            TempVariable initialValue;
            if (exprStmt.Initializer is not null)
            {
                if (!TryLowerExpressionWithInferredName(exprStmt.Initializer, exprStmt.InferredName ?? binding.Name, out initialValue)
                    || !TryApplyInferredNameToDeclarationValue(exprStmt, initialValue, out initialValue))
                {
                    return false;
                }
            }
            else
            {
                initialValue = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRConstUndefined(initialValue));
                DefineTempStorage(initialValue, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            }
            if (exprStmt.ResourceKind != HIRResourceKind.None)
                initialValue = AddDisposableResource(initialValue, exprStmt.ResourceKind);
            if (binding.Kind == BindingKind.Var)
            {
                return TryStoreToBinding(binding, initialValue, out _);
            }
            var result = CreateTempVariable();
            var initializer = binding.Kind == BindingKind.Function
                ? binding.DeclaringScope.UsesGlobalEvalDeclarations
                    ? nameof(JavaScriptRuntime.ObjectRuntime.InitializeEvalGlobalFunctionBinding)
                    : nameof(JavaScriptRuntime.ObjectRuntime.InitializeGlobalFunctionBinding)
                : nameof(JavaScriptRuntime.ObjectRuntime.InitializeGlobalLexicalBinding);
            _methodBodyIR.Instructions.Add(new LIRCallIntrinsicStatic(
                nameof(JavaScriptRuntime.ObjectRuntime), initializer,
                new[] { name, EnsureObject(initialValue) }, result));
            DefineTempStorage(result, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            return true;
        }

        var callableMaterialization = exprStmt.Initializer switch
        {
            HIRFunctionExpression function => function.MaterializationDecision,
            HIRArrowFunctionExpression arrow => arrow.MaterializationDecision,
            _ => null
        };
        if (callableMaterialization?.Kind == CallableMaterializationKind.DirectOnly)
        {
            if (binding.CallableMaterialization?.Kind != CallableMaterializationKind.DirectOnly)
            {
                throw new InvalidOperationException(
                    $"HIR callable materialization mismatch for binding '{binding.Name}'.");
            }

            return true;
        }

        // `var` declarations without an initializer are runtime no-ops on redeclaration.
        // Avoid clobbering an existing head-assigned loop value (e.g., for-of `var x` + body `var x;`).
        if (exprStmt.Initializer == null
            && (binding.Kind == BindingKind.Function
                || (binding.Kind == BindingKind.Var
                    && (_variableMap.ContainsKey(binding) || _parameterIndexMap.ContainsKey(binding)))))
        {
            return true;
        }

        // A proven numeric var has no observable read on any path before its first
        // numeric assignment, so its source-level `var x;` declaration is a runtime no-op.
        if (exprStmt.Initializer == null && binding.CanUseUnboxedLocal)
        {
            return true;
        }

        TempVariable value;
        TempVariable? withResolvedVarNameTemp = null;
        TempVariable? withResolvedVarShadowedTemp = null;

        if (exprStmt.Initializer != null
            && binding.Kind == BindingKind.Var
            && _activeWithObjects.Count > 0)
        {
            var preResolvedWithNameTemp = CreateTempVariable();
            withResolvedVarNameTemp = preResolvedWithNameTemp;
            _methodBodyIR.Instructions.Add(new LIRConstString(binding.Name, preResolvedWithNameTemp));
            DefineTempStorage(preResolvedWithNameTemp, new ValueStorage(ValueStorageKind.Reference, typeof(string)));

            var preResolvedShadowedTemp = CreateTempVariable();
            withResolvedVarShadowedTemp = preResolvedShadowedTemp;
            _methodBodyIR.Instructions.Add(new LIRCallIntrinsicStatic(
                nameof(JavaScriptRuntime.ObjectRuntime),
                nameof(JavaScriptRuntime.ObjectRuntime.HasWithBinding),
                new[] { EnsureObject(preResolvedWithNameTemp), _activeWithObjects.Peek() },
                preResolvedShadowedTemp));
            DefineTempStorage(preResolvedShadowedTemp, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));
        }

        if (exprStmt.Initializer != null)
        {
            if (!TryLowerExpressionWithInferredName(exprStmt.Initializer, exprStmt.InferredName ?? exprStmt.Name.Name, out value))
            {
                IRPipelineMetrics.RecordFailureIfUnset($"HIR->LIR: failed lowering variable initializer expression {exprStmt.Initializer.GetType().Name} for '{exprStmt.Name.Name}'");
                return false;
            }

            if (!TryApplyInferredNameToDeclarationValue(exprStmt, value, out value))
            {
                return false;
            }
        }
        else
        {
            // No initializer means 'undefined'
            value = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRConstUndefined(value));
            DefineTempStorage(value, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
        }

        if (exprStmt.ResourceKind != HIRResourceKind.None)
            value = AddDisposableResource(value, exprStmt.ResourceKind);

        if (exprStmt.Initializer != null
            && binding.Kind == BindingKind.Var
            && withResolvedVarNameTemp is TempVariable withNameTemp
            && withResolvedVarShadowedTemp is TempVariable shadowedTemp)
        {
            TempVariable fallbackValueTemp;
            if (_variableMap.TryGetValue(binding, out var existingBindingValue))
            {
                fallbackValueTemp = EnsureObject(existingBindingValue);
            }
            else
            {
                fallbackValueTemp = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRConstUndefined(fallbackValueTemp));
                DefineTempStorage(fallbackValueTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            }

            var withResolvedValueTemp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRCallIntrinsicStatic(
                nameof(JavaScriptRuntime.ObjectRuntime),
                nameof(JavaScriptRuntime.ObjectRuntime.ApplyResolvedWithVarInitializer),
                new[] { shadowedTemp, _activeWithObjects.Peek(), EnsureObject(withNameTemp), EnsureObject(value), EnsureObject(fallbackValueTemp) },
                withResolvedValueTemp));
            DefineTempStorage(withResolvedValueTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            value = withResolvedValueTemp;
        }

        // A declaration writes the binding, so any earlier numeric refinement is stale.
        ForgetNumericRefinement(binding);

        if (binding.IsScriptGlobalBinding)
        {
            var endLabel = CreateLabel();
            if (withResolvedVarShadowedTemp is TempVariable shadowed)
            {
                _methodBodyIR.Instructions.Add(new LIRBranchIfTrue(shadowed, endLabel));
            }
            if (!TryStoreToBindingCore(binding, value, out _))
            {
                return false;
            }
            _methodBodyIR.Instructions.Add(new LIRLabel(endLabel));
            return true;
        }

        if (_parameterIndexMap.ContainsKey(binding))
        {
            return TryStoreToBinding(binding, value, out _);
        }

        bool initializerProvesUnboxedDouble = exprStmt.Initializer != null
            && GetTempStorage(value).Kind == ValueStorageKind.UnboxedValue
            && GetTempStorage(value).ClrType == typeof(double);

        bool initializerProvesUnboxedBool = exprStmt.Initializer != null
            && GetTempStorage(value).Kind == ValueStorageKind.UnboxedValue
            && GetTempStorage(value).ClrType == typeof(bool);

        if (binding.IsCompileTimeConstant)
        {
            _variableMap[binding] = value;
            return true;
        }

        // Per-iteration environments: if this binding lives in an active materialized scope instance
        // (e.g., `for (let/const ...)` loop-head scope), store directly into that scope field.
        if (TryGetActiveScopeFieldStorage(binding, out var activeScopeTemp, out var activeScopeId, out var activeFieldId))
        {
            TempVariable fieldValue;
            if ((CanUseStablePrimitiveLocal(binding, typeof(double)))
                || (binding.Kind == BindingKind.Const && initializerProvesUnboxedDouble))
            {
                fieldValue = EnsureNumber(value);
            }
            else if ((CanUseStablePrimitiveLocal(binding, typeof(bool)))
                || (binding.Kind == BindingKind.Const && initializerProvesUnboxedBool))
            {
                fieldValue = EnsureBoolean(value);
            }
            else
            {
                fieldValue = EnsureObject(value);
            }

            _methodBodyIR.Instructions.Add(new LIRStoreScopeField(activeScopeTemp, binding, activeFieldId, activeScopeId, fieldValue));
            _variableMap[binding] = fieldValue;
            TryMirrorGlobalVarBinding(binding, fieldValue);
            MirrorEsModuleExport(binding, fieldValue);
            return true;
        }

        // Check if this binding should be stored in a scope field (captured variable)
        if (_environmentLayout != null)
        {
            var storage = _environmentLayout.GetStorage(binding);
            // Captured variable - store to leaf scope field
            if (storage != null &&
                storage.Kind == BindingStorageKind.LeafScopeField &&
                !storage.Field.IsNil &&
                !storage.DeclaringScope.IsNil)
            {
                // Captured variable - store to leaf scope field.
                // Most scope fields are object-typed, but stable inferred primitive fields can be typed.
                // For typed bool fields, do NOT box (stfld bool cannot consume object).
                var fieldValue = value;
                if (binding.Kind != BindingKind.Var && binding.IsStableType && binding.ClrType == typeof(bool))
                {
                    fieldValue = EnsureBoolean(value);
                }
                else
                {
                    fieldValue = EnsureObject(value);
                }

                _methodBodyIR.Instructions.Add(new LIRStoreLeafScopeField(binding, storage.Field, storage.DeclaringScope, fieldValue));
                // Also map in SSA for subsequent reads (though they'll use field load)
                _variableMap[binding] = value;
                TryMirrorGlobalVarBinding(binding, fieldValue);
                MirrorEsModuleExport(binding, fieldValue);
                return true;
            }
        }

        if (TryInitializeStringBuilderAccumulator(binding, exprStmt.Name.Name, exprStmt.Initializer, value))
        {
            TryMirrorGlobalVarBinding(binding, value);
            MirrorEsModuleExport(binding, value);
            return true;
        }

        TryEnableDynamicConcatAccumulator(binding, exprStmt.Initializer, value);

        // Non-captured variable - store into a stable local slot.
        // IMPORTANT: declared locals should never store raw unboxed JsNull into an object-typed IL local.
        // Use unboxed locals only for proven-stable primitives (double/bool); otherwise box to object.
        TempVariable slotValue;
        if (CanUseStablePrimitiveLocal(binding, typeof(double))
            || (binding.Kind == BindingKind.Const && initializerProvesUnboxedDouble))
        {
            slotValue = EnsureNumber(value);
        }
        else if (CanUseStablePrimitiveLocal(binding, typeof(bool))
            || (binding.Kind == BindingKind.Const && initializerProvesUnboxedBool))
        {
            slotValue = EnsureBoolean(value);
        }
        else
        {
            slotValue = EnsureObject(value);
        }

        var storageInfo = GetTempStorage(slotValue);
        var slot = GetOrCreateVariableSlot(binding, exprStmt.Name.Name, storageInfo);
        slotValue = EnsureTempMappedToSlot(slot, slotValue);

        _variableMap[binding] = slotValue;
        RecordDeclarationNumericRefinement(binding, value, slotValue);

        // Mark all variable slots as single-assignment initially.
        // This will be removed if the variable is reassigned later.
        // const variables are always single-assignment by definition.
        // let/var variables are single-assignment if never reassigned after initialization.
        _methodBodyIR.SingleAssignmentSlots.Add(slot);
        TryMirrorGlobalVarBinding(binding, slotValue);
        MirrorEsModuleExport(binding, slotValue);
        return true;
    }

    private bool TryLowerDestructuringVariableDeclaration(HIRDestructuringVariableDeclaration destructDecl)
    {
        // PL4.1: Destructuring variable declarators.
        if (!TryLowerExpression(destructDecl.Initializer, out var sourceTemp))
        {
            IRPipelineMetrics.RecordFailureIfUnset($"HIR->LIR: failed lowering destructuring initializer expression {destructDecl.Initializer.GetType().Name}");
            return false;
        }

        // Destructuring operates on JS values (boxed as object).
        sourceTemp = EnsureObject(sourceTemp);

        var sourceNameForError = TryGetSimpleSourceNameForDestructuring(destructDecl.Initializer);
        if (!TryLowerDestructuringPattern(destructDecl.Pattern, sourceTemp, DestructuringWriteMode.Declaration, sourceNameForError))
        {
            IRPipelineMetrics.RecordFailureIfUnset("HIR->LIR: failed lowering destructuring variable declaration");
            return false;
        }

        return true;
    }

    private void TryMirrorGlobalVarBinding(BindingInfo binding, TempVariable value)
    {
        if (binding.Kind != BindingKind.Var || binding.DeclaringScope.Kind != ScopeKind.Global)
        {
            return;
        }

        var scope = binding.DeclaringScope;
        while (scope.Parent != null)
        {
            scope = scope.Parent;
        }

        if (!scope.UsesGlobalThisValue)
        {
            return;
        }

        var globalThisTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallIntrinsicStatic(
            nameof(JavaScriptRuntime.GlobalThis),
            nameof(JavaScriptRuntime.GlobalThis.GetGlobalThis),
            global::System.Array.Empty<TempVariable>(),
            globalThisTemp));
        DefineTempStorage(globalThisTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));

        var nameTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRConstString(binding.Name, nameTemp));
        DefineTempStorage(nameTemp, new ValueStorage(ValueStorageKind.Reference, typeof(string)));

        var throwOnErrorTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRConstBoolean(false, throwOnErrorTemp));
        DefineTempStorage(throwOnErrorTemp, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));

        var resultTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallIntrinsicStatic(
            nameof(JavaScriptRuntime.ObjectRuntime),
            nameof(JavaScriptRuntime.ObjectRuntime.SetProperty),
            new[] { EnsureObject(globalThisTemp), EnsureObject(nameTemp), EnsureObject(value), throwOnErrorTemp },
            resultTemp));
        DefineTempStorage(resultTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
    }
}
