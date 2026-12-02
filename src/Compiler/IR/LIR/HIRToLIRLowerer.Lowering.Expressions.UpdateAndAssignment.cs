using Jroc.HIR;
using Jroc.Services;
using Jroc.Services.ScopesAbi;
using TwoPhase = Jroc.Services.TwoPhaseCompilation;
using Jroc.Utilities;
using Jroc.SymbolTables;

namespace Jroc.IR;

public sealed partial class HIRToLIRLowerer
{
    private bool TryLowerUpdateExpression(HIRUpdateExpression updateExpr, out TempVariable resultTempVar, bool resultUsed = true)
    {
        resultTempVar = default;

        // If the result is unused (expression statement, for-loop update clause), we can skip
        // materializing the postfix return value.
        var needsPostfixValue = resultUsed && !updateExpr.Prefix;

        if (updateExpr.Operator != Acornima.Operator.Increment && updateExpr.Operator != Acornima.Operator.Decrement)
        {
            return false;
        }

        var isIncrement = updateExpr.Operator == Acornima.Operator.Increment;

        if (updateExpr.Argument is HIRVariableExpression withUpdateVar
            && _activeWithObjects.Count > 0)
        {
            return TryLowerActiveWithUpdateExpression(
                updateExpr,
                withUpdateVar,
                isIncrement,
                needsPostfixValue,
                out resultTempVar);
        }

        if (!_suppressBoundWithReferenceLowering
            && updateExpr.Argument is HIRVariableExpression boundWithUpdateVar
            && MayUseBoundWithEnvironmentForIdentifier(boundWithUpdateVar.Name.BindingInfo))
        {
            return TryLowerBoundWithUpdateExpression(
                updateExpr,
                boundWithUpdateVar,
                isIncrement,
                needsPostfixValue,
                out resultTempVar);
        }

        // Support ++/-- on identifiers, property access, and index access.
        // This is needed for common JS patterns like `obj.prop++` and `obj[idx]++`.
        if (updateExpr.Argument is HIRPropertyAccessExpression propAccessExpr)
        {
            return TryLowerUpdatePropertyAccessExpression(
                propAccessExpr,
                isIncrement,
                updateExpr.Prefix,
                needsPostfixValue,
                out resultTempVar);
        }

        if (updateExpr.Argument is HIRIndexAccessExpression indexAccessExpr)
        {
            return TryLowerUpdateIndexAccessExpression(
                indexAccessExpr,
                isIncrement,
                updateExpr.Prefix,
                needsPostfixValue,
                out resultTempVar);
        }

        if (updateExpr.Argument is not HIRVariableExpression updateVarExpr)
        {
            return false;
        }

        var updateBinding = updateVarExpr.Name.BindingInfo;

        // Updating a const is a runtime TypeError.
        if (updateBinding.Kind == BindingKind.Const)
        {
            _methodBodyIR.Instructions.Add(new LIRThrowNewTypeError("Assignment to constant variable."));
            resultTempVar = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRConstUndefined(resultTempVar));
            DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            return true;
        }

        // Load the current value (handles both captured and non-captured variables)
        if (!TryLoadVariable(updateBinding, out var currentValue))
        {
            return false;
        }

        // Environment-stored update path:
        // - Captured variables live in scope fields
        // - Parameters live in IL arguments
        // Do not rely on the temp storage kind here, since other lowering steps may propagate
        // stable unboxed types for captured fields.
        TempVariable activeScopeTemp = default;
        ScopeId activeScopeId = default;
        FieldId activeFieldId = default;
        var isActiveScopeStored = updateBinding.Kind != BindingKind.Global && !updateBinding.IsScriptGlobalBinding
            && TryGetActiveScopeFieldStorage(updateBinding, out activeScopeTemp, out activeScopeId, out activeFieldId);
        var updateStorage = isActiveScopeStored || updateBinding.Kind == BindingKind.Global || updateBinding.IsScriptGlobalBinding
            ? null
            : _environmentLayout?.GetStorage(updateBinding);
        var isEnvironmentStored = updateBinding.Kind != BindingKind.Global && !updateBinding.IsScriptGlobalBinding
            && (isActiveScopeStored || (updateStorage != null && updateStorage.Kind != BindingStorageKind.IlLocal));

        // Implement numeric coercion via runtime TypeUtilities.ToNumber(object?) and then store
        // the boxed updated value back to the appropriate storage location.
        if (isEnvironmentStored)
        {
            // Note: if we're in this branch and not using an active scope temp, updateStorage must be non-null.
            var isTypedNumericParameter =
                updateStorage?.Kind == BindingStorageKind.IlArgument
                && updateBinding.IsStableType
                && updateBinding.ClrType == typeof(double);

            var currentNumeric = EnsureNumeric(currentValue);

            // For postfix, we must capture the old (ToNumber-coerced) value before the store happens.
            // Use LIRCopyTemp so the captured value is materialized as a snapshot.
            TempVariable? originalSnapshotForPostfix = null;
            if (needsPostfixValue)
            {
                var snapshotValue = isTypedNumericParameter
                    ? currentNumeric
                    : EnsureObject(currentNumeric);
                var snapshot = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRCopyTemp(snapshotValue, snapshot));
                DefineTempStorage(
                    snapshot,
                    isTypedNumericParameter
                        ? GetTempStorage(snapshotValue)
                        : new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                originalSnapshotForPostfix = snapshot;
            }

            var updatedNumeric = EmitNumericUpdate(currentNumeric, isIncrement);

            var storedValue = isTypedNumericParameter
                ? updatedNumeric
                : EnsureObject(updatedNumeric);

            if (isActiveScopeStored)
            {
                _methodBodyIR.Instructions.Add(new LIRStoreScopeField(activeScopeTemp, updateBinding, activeFieldId, activeScopeId, storedValue));
            }
            else
            {
                switch (updateStorage!.Kind)
                {
                    case BindingStorageKind.IlArgument:
                        if (updateStorage.JsParameterIndex < 0)
                        {
                            return false;
                        }
                        _methodBodyIR.Instructions.Add(new LIRStoreParameter(updateStorage.JsParameterIndex, storedValue));
                        break;

                    case BindingStorageKind.LeafScopeField:
                        if (updateStorage.Field.IsNil || updateStorage.DeclaringScope.IsNil)
                        {
                            return false;
                        }
                        _methodBodyIR.Instructions.Add(new LIRStoreLeafScopeField(updateBinding, updateStorage.Field, updateStorage.DeclaringScope, storedValue));
                        break;

                    case BindingStorageKind.ParentScopeField:
                        if (updateStorage.ParentScopeIndex < 0 || updateStorage.Field.IsNil || updateStorage.DeclaringScope.IsNil)
                        {
                            return false;
                        }
                        {
                            var parentIndex = AdjustParentScopeFieldIndexForCurrentMethod(updateStorage.ParentScopeIndex);
                            _methodBodyIR.Instructions.Add(new LIRStoreParentScopeField(updateBinding, updateStorage.Field, updateStorage.DeclaringScope, parentIndex, storedValue));
                        }
                        break;

                    default:
                        // Not a captured storage - fall back to local update path.
                        return false;
                }
            }

            // Update SSA map for subsequent reads.
            _variableMap[updateBinding] = storedValue;
            _numericRefinements.Remove(updateBinding);

            if (updateExpr.Prefix)
            {
                resultTempVar = storedValue;
                return true;
            }

            resultTempVar = needsPostfixValue ? originalSnapshotForPostfix!.Value : storedValue;
            return true;
        }

        // For non-captured locals, support both numeric (double) and boxed/object paths.
        // Only use the unboxed-double fast path for bindings inferred as stable double.
        // Otherwise, even if the current value temp is unboxed double (due to propagation), we must
        // treat the variable as object-typed and store the boxed result back to its slot.
        var isStableDoubleBinding = updateBinding.Kind != BindingKind.Global
            && updateBinding.IsStableType
            && updateBinding.ClrType == typeof(double);

        if (!isStableDoubleBinding)
        {
            // Boxed/local update path (e.g., object-typed locals).
            var currentNumeric = EnsureNumeric(currentValue);

            TempVariable? originalSnapshotForPostfix = null;
            if (needsPostfixValue)
            {
                originalSnapshotForPostfix = EnsureObject(currentNumeric);
            }

            var updatedBoxed = EnsureObject(EmitNumericUpdate(currentNumeric, isIncrement));

            if (!TryStoreToBinding(updateBinding, updatedBoxed, out var storedValue))
            {
                return false;
            }

            if (updateExpr.Prefix)
            {
                resultTempVar = EnsureObject(storedValue);
                return true;
            }

            resultTempVar = needsPostfixValue ? originalSnapshotForPostfix!.Value : EnsureObject(storedValue);
            return true;
        }

        // Stable-double non-captured local variable.
        // Get or create a variable slot for this binding.
        // Note: Captured variables are rejected earlier (Reference/object check), so we only reach here
        // for IlLocal bindings or when there's no environment layout.
        var slot = GetOrCreateVariableSlot(updateBinding, updateVarExpr.Name.Name, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(double)));

        // In SSA: ++/-- produces a new value and updates the variable binding.
        // Prefix returns updated value; postfix returns original value.
        // Ensure we operate on a true unboxed double even if the current value has been boxed.
        var originalTemp = EnsureNumber(currentValue);

        // For postfix, capture/box the original value *before* we emit the update that overwrites
        // the stable variable local slot. Otherwise, later loads of originalTemp would observe the
        // updated value.
        TempVariable? boxedOriginalForPostfix = null;
        if (needsPostfixValue)
        {
            boxedOriginalForPostfix = EnsureObject(originalTemp);
        }

        var deltaTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRConstNumber(1.0, deltaTemp));
        this.DefineTempStorage(deltaTemp, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(double)));

        var updatedTemp = CreateTempVariable();
        if (isIncrement)
        {
            _methodBodyIR.Instructions.Add(new LIRAddNumber(originalTemp, deltaTemp, updatedTemp));
        }
        else
        {
            _methodBodyIR.Instructions.Add(new LIRSubNumber(originalTemp, deltaTemp, updatedTemp));
        }
        this.DefineTempStorage(updatedTemp, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(double)));

        // Store back to the appropriate location.
        // Note: Captured variables (LeafScopeField, ParentScopeField) are rejected earlier at line ~877
        // because they load as Reference/object type. Only IlLocal and no-environment-layout cases reach here.
        //
        // IMPORTANT: In loops (e.g., `for (...; ...; i--)`), the updated value must be materialized
        // into the stable variable slot at the update point so it survives the back-edge.
        // Relying on slot mapping alone can allow later materialization/stackification to elide the
        // store when source and destination share the same slot.
        var slotValue = CoerceToVariableSlotStorage(slot, updatedTemp);
        var storeTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCopyTemp(slotValue, storeTemp));
        DefineTempStorage(storeTemp, GetTempStorage(slotValue));
        SetTempVariableSlot(storeTemp, slot);

        _variableMap[updateBinding] = storeTemp;
        _numericRefinements.Remove(updateBinding);
        // Remove it from the single-assignment set to prevent incorrect inlining.
        _methodBodyIR.SingleAssignmentSlots.Remove(slot);

        if (updateExpr.Prefix)
        {
            // Prefix returns the updated value, boxed to object so we can store/emit without extra locals.
            resultTempVar = EnsureObject(storeTemp);
            return true;
        }

        // Postfix returns the original value.
        resultTempVar = needsPostfixValue ? boxedOriginalForPostfix!.Value : EnsureObject(storeTemp);
        return true;
    }

    private bool TryLowerActiveWithUpdateExpression(
        HIRUpdateExpression updateExpr,
        HIRVariableExpression updateVarExpr,
        bool isIncrement,
        bool needsPostfixValue,
        out TempVariable resultTempVar)
    {
        var binding = updateVarExpr.Name.BindingInfo;
        var probe = EmitWithBindingProbe(binding.Name)
            ?? throw new InvalidOperationException("Active with update requires a binding probe.");
        var lexicalLabel = CreateLabel();
        var endLabel = CreateLabel();
        resultTempVar = CreateTempVariable();

        var hadPreviousValue = _variableMap.TryGetValue(binding, out var previousValue);

        _methodBodyIR.Instructions.Add(new LIRBranchIfFalse(probe.HasBinding, lexicalLabel));

        var withValue = EmitGetWithBindingValue(probe.WithObject, probe.Name);

        var withNumeric = EnsureNumeric(withValue);
        var withUpdated = EmitNumericUpdate(withNumeric, isIncrement);

        var withSetResult = EmitSetWithBindingValue(probe.WithObject, probe.Name, withUpdated);

        var withExpressionValue = updateExpr.Prefix || !needsPostfixValue
            ? EnsureObject(withUpdated)
            : EnsureObject(withNumeric);
        _methodBodyIR.Instructions.Add(new LIRCopyTemp(withExpressionValue, resultTempVar));
        _methodBodyIR.Instructions.Add(new LIRBranch(endLabel));

        _methodBodyIR.Instructions.Add(new LIRLabel(lexicalLabel));
        ClearNumericRefinementsAtLabel();

        TempVariable lexicalResult;
        var activeWithObject = _activeWithObjects.Pop();
        try
        {
            if (!TryLowerUpdateExpression(updateExpr, out lexicalResult))
            {
                return false;
            }
        }
        finally
        {
            _activeWithObjects.Push(activeWithObject);
        }

        _methodBodyIR.Instructions.Add(new LIRCopyTemp(EnsureObject(lexicalResult), resultTempVar));
        _methodBodyIR.Instructions.Add(new LIRLabel(endLabel));
        ClearNumericRefinementsAtLabel();
        DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));

        if (hadPreviousValue)
        {
            _variableMap[binding] = previousValue;
        }
        else
        {
            _variableMap.Remove(binding);
        }
        _numericRefinements.Remove(binding);
        return true;
    }

    private bool TryLowerBoundWithUpdateExpression(
        HIRUpdateExpression updateExpr,
        HIRVariableExpression variableExpression,
        bool isIncrement,
        bool needsPostfixValue,
        out TempVariable resultTempVar)
    {
        var binding = variableExpression.Name.BindingInfo;
        resultTempVar = CreateTempVariable();
        var hadPreviousValue = _variableMap.TryGetValue(binding, out var previousValue);

        var nameTemp = EmitConstString(variableExpression.Name.Name);
        var hasBinding = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
            nameof(JavaScriptRuntime.RuntimeServices.HasBoundWithBinding),
            new[] { EnsureObject(nameTemp) },
            hasBinding));
        DefineTempStorage(hasBinding, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));

        var lexicalLabel = CreateLabel();
        var endLabel = CreateLabel();
        _methodBodyIR.Instructions.Add(new LIRBranchIfFalse(hasBinding, lexicalLabel));

        var current = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
            nameof(JavaScriptRuntime.RuntimeServices.GetBoundWithBindingValue),
            new[] { EnsureObject(nameTemp), EmitWithStrictFlag() },
            current,
            new[] { typeof(object), typeof(bool) }));
        DefineTempStorage(current, new ValueStorage(ValueStorageKind.Reference, typeof(object)));

        var currentNumeric = EnsureNumeric(current);
        TempVariable? originalSnapshot = null;
        if (needsPostfixValue)
        {
            originalSnapshot = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRCopyTemp(EnsureObject(currentNumeric), originalSnapshot.Value));
            DefineTempStorage(originalSnapshot.Value, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
        }

        var updatedNumeric = EmitNumericUpdate(currentNumeric, isIncrement);
        var strictTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRConstBoolean(UsesStrictAssignmentSemantics(), strictTemp));
        DefineTempStorage(strictTemp, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));

        var setResult = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
            nameof(JavaScriptRuntime.RuntimeServices.SetBoundWithBindingValue),
            new[] { EnsureObject(nameTemp), EnsureObject(updatedNumeric), strictTemp },
            setResult,
            new[] { typeof(object), typeof(object), typeof(bool) }));
        DefineTempStorage(setResult, new ValueStorage(ValueStorageKind.Reference, typeof(object)));

        var withResult = updateExpr.Prefix || !needsPostfixValue
            ? EnsureObject(updatedNumeric)
            : originalSnapshot!.Value;
        _methodBodyIR.Instructions.Add(new LIRCopyTemp(withResult, resultTempVar));
        _methodBodyIR.Instructions.Add(new LIRBranch(endLabel));

        _methodBodyIR.Instructions.Add(new LIRLabel(lexicalLabel));
        ClearNumericRefinementsAtLabel();

        TempVariable lexicalResult;
        _suppressBoundWithReferenceLowering = true;
        try
        {
            if (!TryLowerUpdateExpression(updateExpr, out lexicalResult))
            {
                return false;
            }
        }
        finally
        {
            _suppressBoundWithReferenceLowering = false;
        }

        _methodBodyIR.Instructions.Add(new LIRCopyTemp(EnsureObject(lexicalResult), resultTempVar));
        _methodBodyIR.Instructions.Add(new LIRLabel(endLabel));
        ClearNumericRefinementsAtLabel();
        DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));

        if (hadPreviousValue)
        {
            _variableMap[binding] = previousValue;
        }
        else
        {
            _variableMap.Remove(binding);
        }
        _numericRefinements.Remove(binding);
        return true;
    }

    private bool TryLowerUpdatePropertyAccessExpression(
        HIRPropertyAccessExpression propAccessExpr,
        bool isIncrement,
        bool prefix,
        bool needsPostfixValue,
        out TempVariable resultTempVar)
    {
        resultTempVar = default;

        if (propAccessExpr.Object is HIRSuperExpression)
        {
            return TryLowerSuperUpdate(null, propAccessExpr.PropertyName, isIncrement, prefix, needsPostfixValue, out resultTempVar);
        }

        // Early-bound object-literal member update (phase 4, #1432): read-modify-write
        // through the generated accessors so the backing field stays in sync.
        if (TryGetInferredObjectLiteralMember(propAccessExpr.Object, propAccessExpr.PropertyName, out var inferredShape, out var inferredMember))
        {
            if (!TryLowerExpression(propAccessExpr.Object, out var inferredReceiver))
            {
                return false;
            }
            var receiver = EnsureObject(inferredReceiver);

            var currentValue = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRGetInferredMember(inferredShape, inferredMember.Name, receiver, currentValue));
            DefineTempStorage(currentValue, GetInferredMemberStorage(inferredMember));

            var inferredCurrentNumeric = EnsureNumeric(currentValue);

            TempVariable? snapshotForPostfix = null;
            if (needsPostfixValue)
            {
                var snapshotValue = EnsureObject(inferredCurrentNumeric);
                var snapshot = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRCopyTemp(snapshotValue, snapshot));
                DefineTempStorage(snapshot, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                snapshotForPostfix = snapshot;
            }

            var newNumeric = EmitNumericUpdate(inferredCurrentNumeric, isIncrement);

            _methodBodyIR.Instructions.Add(new LIRSetInferredMember(inferredShape, inferredMember.Name, receiver, newNumeric));

            var newBoxed = EnsureObject(newNumeric);
            if (prefix)
            {
                resultTempVar = newBoxed;
                return true;
            }

            resultTempVar = needsPostfixValue ? snapshotForPostfix!.Value : newBoxed;
            return true;
        }

        if (!TryLowerExpression(propAccessExpr.Object, out var objTemp))
        {
            return false;
        }
        objTemp = EnsureObject(objTemp);

        var keyTemp = EmitConstString(propAccessExpr.PropertyName);
        var boxedKey = EnsureObject(keyTemp);

        var current = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRGetItem(objTemp, boxedKey, current));
        DefineTempStorage(current, new ValueStorage(ValueStorageKind.Reference, typeof(object)));

        var currentNumeric = EnsureNumeric(current);

        TempVariable? originalSnapshotForPostfix = null;
        if (needsPostfixValue)
        {
            var snapshotValue = EnsureObject(currentNumeric);
            var snapshot = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRCopyTemp(snapshotValue, snapshot));
            DefineTempStorage(snapshot, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            originalSnapshotForPostfix = snapshot;
        }

        var updatedNumeric = EmitNumericUpdate(currentNumeric, isIncrement);
        var valueForSet = updatedNumeric;
        var updatedBoxed = EnsureObject(updatedNumeric);

        var setResult = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRSetItem(objTemp, boxedKey, valueForSet, setResult, UsesStrictAssignmentSemantics()));
        DefineTempStorage(setResult, new ValueStorage(ValueStorageKind.Reference, typeof(object)));

        if (prefix)
        {
            resultTempVar = updatedBoxed;
            return true;
        }

        resultTempVar = needsPostfixValue ? originalSnapshotForPostfix!.Value : updatedBoxed;
        return true;
    }

    private bool TryLowerUpdateIndexAccessExpression(
        HIRIndexAccessExpression indexAccessExpr,
        bool isIncrement,
        bool prefix,
        bool needsPostfixValue,
        out TempVariable resultTempVar)
    {
        resultTempVar = default;

        if (indexAccessExpr.Object is HIRSuperExpression)
        {
            return TryLowerSuperUpdate(indexAccessExpr.Index, null, isIncrement, prefix, needsPostfixValue, out resultTempVar);
        }

        if (!TryLowerExpression(indexAccessExpr.Object, out var objTemp))
        {
            return false;
        }
        objTemp = EnsureObject(objTemp);

        if (!TryLowerExpression(indexAccessExpr.Index, out var indexTemp))
        {
            return false;
        }

        var propertyKey = PrepareAssignmentPropertyKey(ref objTemp, indexTemp);

        var current = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRGetItem(objTemp, propertyKey, current));
        DefineTempStorage(current, new ValueStorage(ValueStorageKind.Reference, typeof(object)));

        var currentNumeric = EnsureNumeric(current);

        TempVariable? originalSnapshotForPostfix = null;
        if (needsPostfixValue)
        {
            var snapshotValue = EnsureObject(currentNumeric);
            var snapshot = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRCopyTemp(snapshotValue, snapshot));
            DefineTempStorage(snapshot, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            originalSnapshotForPostfix = snapshot;
        }

        var updatedNumeric = EmitNumericUpdate(currentNumeric, isIncrement);
        var valueForSet = updatedNumeric;
        var updatedBoxed = EnsureObject(updatedNumeric);

        var setResult = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRSetItem(objTemp, propertyKey, valueForSet, setResult, UsesStrictAssignmentSemantics()));
        DefineTempStorage(setResult, new ValueStorage(ValueStorageKind.Reference, typeof(object)));

        if (prefix)
        {
            resultTempVar = updatedBoxed;
            return true;
        }

        resultTempVar = needsPostfixValue ? originalSnapshotForPostfix!.Value : updatedBoxed;
        return true;
    }

    private TempVariable EnsureNumber(TempVariable tempVar)
    {
        SyncNumericRefinementStateWithLabels();
        var storage = GetTempStorage(tempVar);

        if (storage.Kind == ValueStorageKind.UnboxedValue && storage.ClrType == typeof(double))
        {
            return tempVar;
        }

        // Fast path for common numeric hot loops:
        // collapse a just-emitted dynamic '+' followed by ToNumber into one runtime call.
        if (TryRewriteLatestDynamicAddToNumber(tempVar, out var fusedNumberTemp))
        {
            return fusedNumberTemp;
        }

        // Dynamic numeric coercion: object -> double via runtime helper.
        // NOTE: the coerced result must not be recorded as a refinement of the source binding. The
        // binding still holds its original value, so later reads in non-numeric contexts (`a + b`,
        // string relational comparison, typeof) would observe a Number instead of the real value,
        // and objects would skip repeated valueOf/toString calls. Only assignments of a proven
        // double (see InvalidateNumericRefinement) may refine a binding.
        var numberTempVar = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRConvertToNumber(EnsureObject(tempVar), numberTempVar));
        DefineTempStorage(numberTempVar, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(double)));
        return numberTempVar;
    }

    private TempVariable EnsureNumeric(TempVariable tempVar)
    {
        var storage = GetTempStorage(tempVar);
        if (storage.Kind == ValueStorageKind.UnboxedValue
            && storage.ClrType == typeof(double))
        {
            return tempVar;
        }

        var numericTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
            nameof(JavaScriptRuntime.RuntimeServices.ToNumeric),
            new[] { EnsureObject(tempVar) },
            numericTemp));
        DefineTempStorage(numericTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
        return numericTemp;
    }

    private TempVariable EmitNumericUpdate(TempVariable numericValue, bool isIncrement)
    {
        var storage = GetTempStorage(numericValue);
        if (storage.Kind == ValueStorageKind.UnboxedValue
            && storage.ClrType == typeof(double))
        {
            var oneTemp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRConstNumber(1d, oneTemp));
            DefineTempStorage(oneTemp, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(double)));

            var updatedNumber = CreateTempVariable();
            _methodBodyIR.Instructions.Add(isIncrement
                ? new LIRAddNumber(numericValue, oneTemp, updatedNumber)
                : new LIRSubNumber(numericValue, oneTemp, updatedNumber));
            DefineTempStorage(updatedNumber, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(double)));
            return updatedNumber;
        }

        var incrementTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRConstBoolean(isIncrement, incrementTemp));
        DefineTempStorage(incrementTemp, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));

        var updatedNumeric = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
            nameof(JavaScriptRuntime.RuntimeServices.ApplyNumericUpdate),
            new[] { EnsureObject(numericValue), incrementTemp },
            updatedNumeric,
            ParameterTypes: [typeof(object), typeof(bool)]));
        DefineTempStorage(updatedNumeric, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
        return updatedNumeric;
    }

    // Invalidate or update the numeric refinement for a binding after an assignment.
    // Call this whenever a binding is written so stale refinements cannot be used.
    // Pass the new value temp so we can carry the refinement forward when the newly
    // assigned value is itself an unboxed double (e.g. after x = Number(x)).
    private void InvalidateNumericRefinement(BindingInfo binding, TempVariable newValue)
    {
        SyncNumericRefinementStateWithLabels();
        if (!CanTrackNumericRefinement(binding))
        {
            _numericRefinements.Remove(binding);
            return;
        }

        var storage = GetTempStorage(newValue);
        if (storage.Kind == ValueStorageKind.UnboxedValue && storage.ClrType == typeof(double))
        {
            _numericRefinements[binding] = newValue;
        }
        else
        {
            _numericRefinements.Remove(binding);
        }
    }

    private void ForgetNumericRefinement(BindingInfo binding)
    {
        SyncNumericRefinementStateWithLabels();
        _numericRefinements.Remove(binding);
    }

    // Declarations store through a slot temp. When the slot itself is an unboxed double that temp is
    // the natural refinement. When the slot is object-typed but the initializer produced an unboxed
    // double (e.g. `var d = b - a`), snapshot the double into a fresh copy so later numeric reads in
    // the same block skip ToNumber. The copy matters: the initializer temp could be a rematerialized
    // load (parameter / class field) that would observe later writes to its source.
    private void RecordDeclarationNumericRefinement(BindingInfo binding, TempVariable initializerValue, TempVariable slotValue)
    {
        SyncNumericRefinementStateWithLabels();
        if (!CanTrackNumericRefinement(binding))
        {
            _numericRefinements.Remove(binding);
            return;
        }

        var slotStorage = GetTempStorage(slotValue);
        if (slotStorage.Kind == ValueStorageKind.UnboxedValue && slotStorage.ClrType == typeof(double))
        {
            _numericRefinements[binding] = slotValue;
            return;
        }

        var initializerStorage = GetTempStorage(initializerValue);
        if (initializerStorage.Kind == ValueStorageKind.UnboxedValue && initializerStorage.ClrType == typeof(double))
        {
            if (IsStableNumericRefinementSource(initializerValue))
            {
                _numericRefinements[binding] = initializerValue;
                return;
            }

            var snapshot = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRCopyTemp(initializerValue, snapshot));
            DefineTempStorage(snapshot, initializerStorage);
            _numericRefinements[binding] = snapshot;
            return;
        }

        _numericRefinements.Remove(binding);
    }

    // A temp is a stable refinement source when its definition is a recent computation. Temps mapped to
    // a variable slot alias that variable's mutable IL local, and loads that IL emission may
    // rematerialize from mutable storage (LIRLoadParameter, LIRLoadUserClassInstanceField) observe later
    // writes; neither is stable. An unknown (older) definition is treated as unstable too.
    private bool IsStableNumericRefinementSource(TempVariable temp)
    {
        if (GetTempVariableSlot(temp) != -1)
        {
            return false;
        }

        const int lookback = 32;
        var instructions = _methodBodyIR.Instructions;
        var stop = Math.Max(0, instructions.Count - lookback);
        for (int i = instructions.Count - 1; i >= stop; i--)
        {
            var instruction = instructions[i];
            if (!Jroc.IL.LIRInstructionInfo.TryGetDefinedTemp(instruction, out var defined) || defined != temp)
            {
                continue;
            }

            return instruction is not (LIRLoadParameter or LIRLoadUserClassInstanceField);
        }

        return false;
    }

    private bool TryRewriteLatestDynamicAddToNumber(TempVariable tempVar, out TempVariable numberTempVar)
    {
        numberTempVar = default;

        if (_methodBodyIR.Instructions.Count == 0)
        {
            return false;
        }

        var lastIndex = _methodBodyIR.Instructions.Count - 1;
        var lastInstruction = _methodBodyIR.Instructions[lastIndex];

        TempVariable left;
        TempVariable right;
        switch (lastInstruction)
        {
            case LIRAddDynamic addDynamic when addDynamic.Result == tempVar:
                left = addDynamic.Left;
                right = addDynamic.Right;
                break;
            case LIRAddDynamicDoubleObject addDynamicDoubleObject when addDynamicDoubleObject.Result == tempVar:
                left = addDynamicDoubleObject.LeftDouble;
                right = addDynamicDoubleObject.RightObject;
                break;
            case LIRAddDynamicObjectDouble addDynamicObjectDouble when addDynamicObjectDouble.Result == tempVar:
                left = addDynamicObjectDouble.LeftObject;
                right = addDynamicObjectDouble.RightDouble;
                break;
            default:
                return false;
        }

        _methodBodyIR.Instructions.RemoveAt(lastIndex);

        numberTempVar = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRAddAndToNumber(left, right, numberTempVar));
        DefineTempStorage(numberTempVar, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(double)));
        return true;
    }

    private TempVariable EnsureBoolean(TempVariable tempVar)
    {
        var storage = GetTempStorage(tempVar);

        if (storage.Kind == ValueStorageKind.UnboxedValue && storage.ClrType == typeof(bool))
        {
            return tempVar;
        }

        var boolTempVar = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRConvertToBoolean(EnsureObject(tempVar), boolTempVar));
        DefineTempStorage(boolTempVar, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));
        return boolTempVar;
    }

    private TempVariable EnsureString(TempVariable tempVar)
    {
        var storage = GetTempStorage(tempVar);

        if (storage.Kind == ValueStorageKind.Reference && storage.ClrType == typeof(string))
        {
            return tempVar;
        }

        var stringTempVar = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRConvertToString(EnsureObject(tempVar), stringTempVar));
        DefineTempStorage(stringTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(string)));
        return stringTempVar;
    }

    private bool CanUseStringLocalStorage(BindingInfo binding)
    {
        return binding.IsStableType
            && binding.ClrType == typeof(string)
            && _stringBuilderAccumulators.ContainsKey(binding);
    }

    private void CollectStringBuilderAccumulatorCandidates(IEnumerable<HIRStatement> statements)
    {
        foreach (var statement in statements)
        {
            CollectStringBuilderAccumulatorCandidates(statement);
        }
    }

    private void CollectStringBuilderAccumulatorCandidates(HIRStatement? statement)
    {
        switch (statement)
        {
            case null:
                return;

            case HIRBlock block:
                CollectStringBuilderAccumulatorCandidates(block.Statements);
                return;

            case HIRVariableDeclaration variableDeclaration:
                if (variableDeclaration.Initializer != null)
                {
                    CollectStringBuilderAccumulatorCandidates(variableDeclaration.Initializer);
                }
                return;

            case HIRDestructuringVariableDeclaration destructuringVariableDeclaration:
                CollectStringBuilderAccumulatorCandidates(destructuringVariableDeclaration.Initializer);
                return;

            case HIRExpressionStatement expressionStatement:
                CollectStringBuilderAccumulatorCandidates(expressionStatement.Expression);
                return;

            case HIRReturnStatement returnStatement:
                if (returnStatement.Expression != null)
                {
                    CollectStringBuilderAccumulatorCandidates(returnStatement.Expression);
                }
                return;

            case HIRThrowStatement throwStatement:
                CollectStringBuilderAccumulatorCandidates(throwStatement.Argument);
                return;

            case HIRIfStatement ifStatement:
                CollectStringBuilderAccumulatorCandidates(ifStatement.Test);
                CollectStringBuilderAccumulatorCandidates(ifStatement.Consequent);
                CollectStringBuilderAccumulatorCandidates(ifStatement.Alternate);
                return;

            case HIRForStatement forStatement:
                CollectStringBuilderAccumulatorCandidates(forStatement.Init);
                if (forStatement.Test != null)
                {
                    CollectStringBuilderAccumulatorCandidates(forStatement.Test);
                }
                if (forStatement.Update != null)
                {
                    CollectStringBuilderAccumulatorCandidates(forStatement.Update);
                }
                CollectStringBuilderAccumulatorCandidates(forStatement.Body);
                return;

            case HIRWhileStatement whileStatement:
                CollectStringBuilderAccumulatorCandidates(whileStatement.Test);
                CollectStringBuilderAccumulatorCandidates(whileStatement.Body);
                return;

            case HIRDoWhileStatement doWhileStatement:
                CollectStringBuilderAccumulatorCandidates(doWhileStatement.Body);
                CollectStringBuilderAccumulatorCandidates(doWhileStatement.Test);
                return;

            case HIRForInStatement forInStatement:
                CollectStringBuilderAccumulatorCandidates(forInStatement.Enumerable);
                CollectStringBuilderAccumulatorCandidates(forInStatement.Body);
                return;

            case HIRForOfStatement forOfStatement:
                CollectStringBuilderAccumulatorCandidates(forOfStatement.Iterable);
                CollectStringBuilderAccumulatorCandidates(forOfStatement.Body);
                return;

            case HIRSwitchStatement switchStatement:
                CollectStringBuilderAccumulatorCandidates(switchStatement.Discriminant);
                CollectStringBuilderAccumulatorCandidates(switchStatement.LexicalPrologue);
                foreach (var switchCase in switchStatement.Cases)
                {
                    if (switchCase.Test != null)
                    {
                        CollectStringBuilderAccumulatorCandidates(switchCase.Test);
                    }
                    CollectStringBuilderAccumulatorCandidates(switchCase.Consequent);
                }
                return;

            case HIRTryStatement tryStatement:
                CollectStringBuilderAccumulatorCandidates(tryStatement.TryBlock);
                CollectStringBuilderAccumulatorCandidates(tryStatement.CatchBody);
                CollectStringBuilderAccumulatorCandidates(tryStatement.FinallyBody);
                return;

            case HIRLabeledStatement labeledStatement:
                CollectStringBuilderAccumulatorCandidates(labeledStatement.Body);
                return;

            case HIRWithStatement withStatement:
                _containsWithStatement = true;
                CollectStringBuilderAccumulatorCandidates(withStatement.Object);
                CollectStringBuilderAccumulatorCandidates(withStatement.Body);
                return;

            case HIRStoreUserClassInstanceFieldStatement storeInstance:
                CollectStringBuilderAccumulatorCandidates(storeInstance.Value);
                return;

            case HIRStoreUserClassStaticFieldStatement storeStatic:
                CollectStringBuilderAccumulatorCandidates(storeStatic.Value);
                return;

            case HIRSequencePointStatement:
            case HIRBreakStatement:
            case HIRContinueStatement:
                return;
        }
    }

    private void CollectStringBuilderAccumulatorCandidates(HIRExpression expression)
    {
        switch (expression)
        {
            case HIRAssignmentExpression assignment:
                if (assignment.Operator == Acornima.Operator.AdditionAssignment
                    && CanUseStringBuilderAccumulator(assignment.Target.BindingInfo)
                    && !ExpressionMayAssignBinding(assignment.Value, assignment.Target.BindingInfo))
                {
                    _stringBuilderAccumulatorCandidates.Add(assignment.Target.BindingInfo);
                    if (IsStaticallyStringExpression(assignment.Value))
                    {
                        _stringRhsAccumulatorCandidates.Add(assignment.Target.BindingInfo);
                    }
                }
                CollectStringBuilderAccumulatorCandidates(assignment.Value);
                return;

            case HIRBinaryExpression binary:
                CollectStringBuilderAccumulatorCandidates(binary.Left);
                CollectStringBuilderAccumulatorCandidates(binary.Right);
                return;

            case HIRUnaryExpression unary:
                CollectStringBuilderAccumulatorCandidates(unary.Argument);
                return;

            case HIRUpdateExpression update:
                if (update.Argument is HIRVariableExpression updateVariable)
                {
                    _stringBuilderAccumulatorDisqualifiedBindings.Add(updateVariable.Name.BindingInfo);
                }
                CollectStringBuilderAccumulatorCandidates(update.Argument);
                return;

            case HIRCallExpression call:
                CollectStringBuilderAccumulatorCandidates(call.Callee);
                foreach (var arg in call.Arguments)
                {
                    CollectStringBuilderAccumulatorCandidates(arg);
                }
                return;

            case HIROptionalCallExpression optionalCall:
                CollectStringBuilderAccumulatorCandidates(optionalCall.Callee);
                foreach (var arg in optionalCall.Arguments)
                {
                    CollectStringBuilderAccumulatorCandidates(arg);
                }
                return;

            case HIRIndexAccessExpression index:
                CollectStringBuilderAccumulatorCandidates(index.Object);
                CollectStringBuilderAccumulatorCandidates(index.Index);
                return;

            case HIROptionalIndexAccessExpression optionalIndex:
                CollectStringBuilderAccumulatorCandidates(optionalIndex.Object);
                CollectStringBuilderAccumulatorCandidates(optionalIndex.Index);
                return;

            case HIRPropertyAccessExpression property:
                CollectStringBuilderAccumulatorCandidates(property.Object);
                return;

            case HIROptionalPropertyAccessExpression optionalProperty:
                CollectStringBuilderAccumulatorCandidates(optionalProperty.Object);
                return;

            case HIRConditionalExpression conditional:
                CollectStringBuilderAccumulatorCandidates(conditional.Test);
                CollectStringBuilderAccumulatorCandidates(conditional.Consequent);
                CollectStringBuilderAccumulatorCandidates(conditional.Alternate);
                return;

            case HIRSequenceExpression sequence:
                foreach (var expr in sequence.Expressions)
                {
                    CollectStringBuilderAccumulatorCandidates(expr);
                }
                return;

            case HIRTemplateLiteralExpression template:
                foreach (var expr in template.Expressions)
                {
                    CollectStringBuilderAccumulatorCandidates(expr);
                }
                return;

            case HIRNewExpression newExpression:
                CollectStringBuilderAccumulatorCandidates(newExpression.Callee);
                foreach (var arg in newExpression.Arguments)
                {
                    CollectStringBuilderAccumulatorCandidates(arg);
                }
                return;

            case HIRSpreadElement spread:
                CollectStringBuilderAccumulatorCandidates(spread.Argument);
                return;

            case HIRAwaitExpression awaitExpression:
                CollectStringBuilderAccumulatorCandidates(awaitExpression.Argument);
                return;

            case HIRYieldExpression yieldExpression:
                if (yieldExpression.Argument != null)
                {
                    CollectStringBuilderAccumulatorCandidates(yieldExpression.Argument);
                }
                return;

            case HIRIndexAssignmentExpression indexAssignment:
                CollectStringBuilderAccumulatorCandidates(indexAssignment.Object);
                CollectStringBuilderAccumulatorCandidates(indexAssignment.Index);
                CollectStringBuilderAccumulatorCandidates(indexAssignment.Value);
                return;

            case HIRPropertyAssignmentExpression propertyAssignment:
                CollectStringBuilderAccumulatorCandidates(propertyAssignment.Object);
                CollectStringBuilderAccumulatorCandidates(propertyAssignment.Value);
                return;

            case HIRDestructuringAssignmentExpression destructuringAssignment:
                CollectStringBuilderAccumulatorCandidates(destructuringAssignment.Value);
                return;

            case HIRDefineClassDataPropertyExpression dataProperty:
                CollectStringBuilderAccumulatorCandidates(dataProperty.Target);
                CollectStringBuilderAccumulatorCandidates(dataProperty.Key);
                CollectStringBuilderAccumulatorCandidates(dataProperty.Value);
                return;

            case HIRDefineClassAccessorPropertyExpression accessorProperty:
                CollectStringBuilderAccumulatorCandidates(accessorProperty.Target);
                CollectStringBuilderAccumulatorCandidates(accessorProperty.Key);
                if (accessorProperty.Getter != null)
                {
                    CollectStringBuilderAccumulatorCandidates(accessorProperty.Getter);
                }
                if (accessorProperty.Setter != null)
                {
                    CollectStringBuilderAccumulatorCandidates(accessorProperty.Setter);
                }
                return;
        }
    }

    private bool CanUseStringBuilderAccumulator(BindingInfo binding)
    {
        if (_isAsync || _isGenerator)
        {
            return false;
        }

        if (binding.Kind is BindingKind.Const or BindingKind.Global || binding.HasAnnexBFunctionWrite)
        {
            return false;
        }

        if (binding.IsCaptured)
        {
            return false;
        }

        if (_stringBuilderAccumulatorDisqualifiedBindings.Contains(binding))
        {
            return false;
        }

        if (_parameterIndexMap.ContainsKey(binding))
        {
            return false;
        }

        if (_environmentLayout != null)
        {
            var storage = _environmentLayout.GetStorage(binding);
            if (storage != null && storage.Kind != BindingStorageKind.IlLocal)
            {
                return false;
            }
        }

        return true;
    }

    private TempVariable CreateStringBuilderAccumulator(BindingInfo binding, string displayName, TempVariable initialValue)
    {
        var initialString = EnsureString(initialValue);
        var builder = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallIntrinsicStatic(
            "String",
            nameof(JavaScriptRuntime.String.CreateConcatBuilder),
            new[] { initialString },
            builder));
        var builderStorage = new ValueStorage(ValueStorageKind.Reference, typeof(System.Text.StringBuilder));
        DefineTempStorage(builder, builderStorage);

        if (!_stringBuilderAccumulatorSlots.TryGetValue(binding, out var slot))
        {
            slot = CreateAnonymousVariableSlot($"${displayName}_stringBuilder", builderStorage);
            _stringBuilderAccumulatorSlots[binding] = slot;
        }

        builder = EnsureTempMappedToSlot(slot, builder);
        _stringBuilderAccumulators[binding] = builder;
        _variableMap[binding] = builder;
        return builder;
    }

    private bool TryInitializeStringBuilderAccumulator(BindingInfo binding, string displayName, HIRExpression? initializer, TempVariable initialValue)
    {
        if (initializer == null
            || !_stringBuilderAccumulatorCandidates.Contains(binding)
            || !CanUseStringBuilderAccumulator(binding))
        {
            return false;
        }

        var initialStorage = GetTempStorage(initialValue);
        if (initialStorage.Kind != ValueStorageKind.Reference || initialStorage.ClrType != typeof(string))
        {
            return false;
        }

        CreateStringBuilderAccumulator(binding, displayName, initialValue);
        return true;
    }

    private bool TryMaterializeStringBuilderAccumulator(BindingInfo binding, out TempVariable result)
    {
        result = default;

        if (!_stringBuilderAccumulators.TryGetValue(binding, out var builder))
        {
            return false;
        }

        result = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallIntrinsicStatic(
            "String",
            nameof(JavaScriptRuntime.String.MaterializeConcatBuilder),
            new[] { builder },
            result));
        DefineTempStorage(result, new ValueStorage(ValueStorageKind.Reference, typeof(string)));
        return true;
    }

    private void InvalidateStringBuilderAccumulator(BindingInfo binding)
    {
        _stringBuilderAccumulators.Remove(binding);
        _stringBuilderAccumulatorSlots.Remove(binding);
    }

    private bool TryPrepareStringBuilderAccumulatorForGenericAssignment(BindingInfo binding)
    {
        if (!TryMaterializeStringBuilderAccumulator(binding, out var materialized))
        {
            return true;
        }

        _variableMap[binding] = materialized;
        InvalidateStringBuilderAccumulator(binding);
        return true;
    }

    private static bool IsStaticallyStringExpression(HIRExpression expression)
    {
        return expression switch
        {
            HIRLiteralExpression literal => literal.Kind == JavascriptType.String && literal.Value is string,
            HIRTemplateLiteralExpression => true,
            _ => false,
        };
    }

    /// <summary>
    /// Enables the dynamic concat accumulator for a declared local whose initializer is not statically a
    /// string but which is appended to with statically-string values (e.g. <c>var s = new String();</c>).
    /// The local keeps its ordinary object-typed slot; only the <c>+=</c> and read lowering change.
    /// </summary>
    private void TryEnableDynamicConcatAccumulator(BindingInfo binding, HIRExpression? initializer, TempVariable initialValue)
    {
        if (initializer == null
            || _containsWithStatement
            || binding.IsStableType
            || !_stringRhsAccumulatorCandidates.Contains(binding)
            || !CanUseStringBuilderAccumulator(binding)
            || CanUseStablePrimitiveLocal(binding, typeof(double))
            || CanUseStablePrimitiveLocal(binding, typeof(bool)))
        {
            return;
        }

        var initialStorage = GetTempStorage(initialValue);
        if (initialStorage.Kind != ValueStorageKind.Reference || initialStorage.ClrType != typeof(object))
        {
            return;
        }

        _dynamicConcatAccumulatorBindings.Add(binding);
    }

    private bool TryMaterializeDynamicConcatAccumulator(BindingInfo binding, out TempVariable result)
    {
        result = default;

        if (!_dynamicConcatAccumulatorBindings.Contains(binding)
            || !_variableMap.TryGetValue(binding, out var current))
        {
            return false;
        }

        result = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallIntrinsicStatic(
            "String",
            nameof(JavaScriptRuntime.String.MaterializeConcatValue),
            new[] { EnsureObject(current) },
            result));
        DefineTempStorage(result, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
        return true;
    }

    private bool TryLowerDynamicConcatAccumulatorAssignment(
        HIRAssignmentExpression assignExpr,
        BindingInfo binding,
        bool resultUsed,
        out TempVariable resultTempVar)
    {
        resultTempVar = default;

        if (!_dynamicConcatAccumulatorBindings.Contains(binding)
            || assignExpr.Operator != Acornima.Operator.AdditionAssignment
            || ExpressionMayAssignBinding(assignExpr.Value, binding)
            || !_variableMap.TryGetValue(binding, out var current))
        {
            return false;
        }

        // Only statically-string RHS values can skip the generic `+` operator: `x + "s"` is always a
        // string concatenation once ToPrimitive(x) runs, which AppendConcatValue performs on first use.
        if (!TryLowerExpression(assignExpr.Value, out var rhsValue))
        {
            return false;
        }

        var rhsStorage = GetTempStorage(rhsValue);
        if (rhsStorage.Kind != ValueStorageKind.Reference || rhsStorage.ClrType != typeof(string))
        {
            // Fall back to the generic compound assignment using the already lowered RHS.
            if (!TryMaterializeDynamicConcatAccumulator(binding, out var materialized)
                || !TryLowerCompoundOperation(assignExpr.Operator, materialized, rhsValue, out var summed))
            {
                return false;
            }

            resultTempVar = StoreDynamicConcatAccumulatorValue(binding, assignExpr.Target.Name, EnsureObject(summed));
            return true;
        }

        var appended = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallIntrinsicStatic(
            "String",
            nameof(JavaScriptRuntime.String.AppendConcatValue),
            new[] { EnsureObject(current), rhsValue },
            appended));
        DefineTempStorage(appended, new ValueStorage(ValueStorageKind.Reference, typeof(object)));

        var stored = StoreDynamicConcatAccumulatorValue(binding, assignExpr.Target.Name, appended);
        if (resultUsed)
        {
            return TryMaterializeDynamicConcatAccumulator(binding, out resultTempVar);
        }

        resultTempVar = stored;
        return true;
    }

    private TempVariable StoreDynamicConcatAccumulatorValue(BindingInfo binding, string displayName, TempVariable value)
    {
        var slotStorage = new ValueStorage(ValueStorageKind.Reference, typeof(object));
        var slot = GetOrCreateVariableSlot(binding, displayName, slotStorage);
        var slotValue = CoerceToVariableSlotStorage(slot, value);

        // Mirror the generic local-store path: copy through a slot-less temp so the store is never elided.
        var sourceCopy = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCopyTemp(slotValue, sourceCopy));
        DefineTempStorage(sourceCopy, GetTempStorage(slotValue));

        var storeTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCopyTemp(sourceCopy, storeTemp));
        DefineTempStorage(storeTemp, GetTempStorage(sourceCopy));
        SetTempVariableSlot(storeTemp, slot);

        _variableMap[binding] = storeTemp;
        InvalidateNumericRefinement(binding, storeTemp);
        MirrorEsModuleExport(binding, storeTemp);
        _methodBodyIR.SingleAssignmentSlots.Remove(slot);
        return storeTemp;
    }

    private bool TryLowerStringBuilderAccumulatorAssignment(
        HIRAssignmentExpression assignExpr,
        BindingInfo binding,
        bool resultUsed,
        out TempVariable resultTempVar)
    {
        resultTempVar = default;

        if (!_stringBuilderAccumulatorCandidates.Contains(binding)
            || !CanUseStringBuilderAccumulator(binding))
        {
            return false;
        }

        if (assignExpr.Operator != Acornima.Operator.AdditionAssignment)
        {
            return false;
        }

        if (ExpressionMayAssignBinding(assignExpr.Value, binding))
        {
            return false;
        }

        if (!_stringBuilderAccumulators.TryGetValue(binding, out var accumulatorBuilder))
        {
            return false;
        }

        if (!TryLowerExpression(assignExpr.Value, out var rhsValue))
        {
            return false;
        }

        var rhsString = EnsureString(rhsValue);
        _methodBodyIR.Instructions.Add(new LIRCallIntrinsicStaticVoid(
            "String",
            nameof(JavaScriptRuntime.String.AppendConcatBuilder),
            new[] { accumulatorBuilder, rhsString }));

        _variableMap[binding] = accumulatorBuilder;
        _numericRefinements.Remove(binding);

        if (resultUsed)
        {
            return TryMaterializeStringBuilderAccumulator(binding, out resultTempVar);
        }

        resultTempVar = accumulatorBuilder;
        return true;
    }

    private static bool ExpressionMayAssignBinding(HIRExpression expression, BindingInfo binding)
    {
        switch (expression)
        {
            case HIRAssignmentExpression assignment:
                return ReferenceEquals(assignment.Target.BindingInfo, binding)
                    || ExpressionMayAssignBinding(assignment.Value, binding);

            case HIRUpdateExpression update:
                return update.Argument is HIRVariableExpression variable
                    && ReferenceEquals(variable.Name.BindingInfo, binding);

            case HIRBinaryExpression binary:
                return ExpressionMayAssignBinding(binary.Left, binding)
                    || ExpressionMayAssignBinding(binary.Right, binding);

            case HIRUnaryExpression unary:
                return ExpressionMayAssignBinding(unary.Argument, binding);

            case HIRCallExpression call:
                return ExpressionMayAssignBinding(call.Callee, binding)
                    || call.Arguments.Any(arg => ExpressionMayAssignBinding(arg, binding));

            case HIRIndexAccessExpression index:
                return ExpressionMayAssignBinding(index.Object, binding)
                    || ExpressionMayAssignBinding(index.Index, binding);

            case HIRPropertyAccessExpression property:
                return ExpressionMayAssignBinding(property.Object, binding);

            case HIRConditionalExpression conditional:
                return ExpressionMayAssignBinding(conditional.Test, binding)
                    || ExpressionMayAssignBinding(conditional.Consequent, binding)
                    || ExpressionMayAssignBinding(conditional.Alternate, binding);

            case HIRSequenceExpression sequence:
                return sequence.Expressions.Any(expr => ExpressionMayAssignBinding(expr, binding));

            case HIRTemplateLiteralExpression template:
                return template.Expressions.Any(expr => ExpressionMayAssignBinding(expr, binding));

            case HIROptionalPropertyAccessExpression optionalProperty:
                return ExpressionMayAssignBinding(optionalProperty.Object, binding);

            case HIROptionalIndexAccessExpression optionalIndex:
                return ExpressionMayAssignBinding(optionalIndex.Object, binding)
                    || ExpressionMayAssignBinding(optionalIndex.Index, binding);

            case HIROptionalCallExpression optionalCall:
                return ExpressionMayAssignBinding(optionalCall.Callee, binding)
                    || optionalCall.Arguments.Any(arg => ExpressionMayAssignBinding(arg, binding));

            case HIRNewExpression newExpression:
                return ExpressionMayAssignBinding(newExpression.Callee, binding)
                    || newExpression.Arguments.Any(arg => ExpressionMayAssignBinding(arg, binding));

            case HIRSpreadElement spread:
                return ExpressionMayAssignBinding(spread.Argument, binding);

            case HIRAwaitExpression awaitExpression:
                return ExpressionMayAssignBinding(awaitExpression.Argument, binding);

            case HIRYieldExpression yieldExpression:
                return yieldExpression.Argument != null
                    && ExpressionMayAssignBinding(yieldExpression.Argument, binding);

            case HIRVariableExpression:
            case HIRLiteralExpression:
            case HIRThisExpression:
            case HIRSuperExpression:
            case HIRFunctionExpression:
            case HIRArrowFunctionExpression:
            case HIRUserClassTypeExpression:
            case HIRInitializedUserClassTypeExpression:
            case HIRScopesArrayExpression:
            case HIRImportMetaExpression:
            case HIRNewTargetExpression:
                return false;

            default:
                return true;
        }
    }

    private TempVariable CoerceToVariableSlotStorage(int slot, TempVariable value)
    {
        if (slot < 0 || slot >= _methodBodyIR.VariableStorages.Count)
        {
            return value;
        }

        var slotStorage = _methodBodyIR.VariableStorages[slot];
        if (slotStorage.Kind == ValueStorageKind.UnboxedValue && slotStorage.ClrType == typeof(double))
        {
            return EnsureNumber(value);
        }

        if (slotStorage.Kind == ValueStorageKind.UnboxedValue && slotStorage.ClrType == typeof(bool))
        {
            return EnsureBoolean(value);
        }

        if (slotStorage.Kind is ValueStorageKind.Reference or ValueStorageKind.BoxedValue)
        {
            return EnsureObject(value);
        }

        return value;
    }

    private bool TryStoreToBinding(BindingInfo binding, TempVariable valueToStore, out TempVariable storedValue)
    {
        if (!TryStoreToBindingCore(binding, valueToStore, out storedValue))
        {
            return false;
        }

        // Reassignments/updates to an exported local binding mirror the new value into its export cell.
        MirrorEsModuleExport(binding, storedValue);
        return true;
    }

    private bool TryStoreToBindingCore(BindingInfo binding, TempVariable valueToStore, out TempVariable storedValue)
    {
        storedValue = default;

        var lirInstructions = _methodBodyIR.Instructions;

        if (binding.Kind == BindingKind.Global || binding.IsScriptGlobalBinding)
        {
            var nameTemp = CreateTempVariable();
            lirInstructions.Add(new LIRConstString(binding.Name, nameTemp));
            DefineTempStorage(nameTemp, new ValueStorage(ValueStorageKind.Reference, typeof(string)));

            var strictTemp = CreateTempVariable();
            lirInstructions.Add(new LIRConstBoolean(UsesStrictAssignmentSemantics(), strictTemp));
            DefineTempStorage(strictTemp, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));

            storedValue = CreateTempVariable();
            var boxedValue = EnsureObject(valueToStore);
            lirInstructions.Add(new LIRCallIntrinsicStatic(
                nameof(JavaScriptRuntime.ObjectRuntime),
                nameof(JavaScriptRuntime.ObjectRuntime.SetGlobalBindingValue),
                new[] { EnsureObject(nameTemp), boxedValue, strictTemp },
                storedValue));
            DefineTempStorage(storedValue, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            InvalidateNumericRefinement(binding, storedValue);
            return true;
        }

        // Per-iteration environments: if this binding lives in an active materialized scope instance
        // (e.g., for-loop iteration scope), store into that scope temp.
        if (TryGetActiveScopeFieldStorage(binding, out var activeScopeTemp, out var activeScopeId, out var activeFieldId))
        {
            var boxedValue = EnsureObject(valueToStore);
            lirInstructions.Add(new LIRStoreScopeField(activeScopeTemp, binding, activeFieldId, activeScopeId, boxedValue));
            _variableMap[binding] = boxedValue;
            InvalidateNumericRefinement(binding, valueToStore);
            storedValue = boxedValue;
            return true;
        }

        // Store via environment layout (captured vars, parameters)
        if (_environmentLayout != null)
        {
            var storage = _environmentLayout.GetStorage(binding);
            if (storage != null)
            {
                switch (storage.Kind)
                {
                    case BindingStorageKind.LeafScopeField:
                        if (!storage.Field.IsNil && !storage.DeclaringScope.IsNil)
                        {
                            var boxedValue = EnsureObject(valueToStore);
                            lirInstructions.Add(new LIRStoreLeafScopeField(binding, storage.Field, storage.DeclaringScope, boxedValue));
                            _variableMap[binding] = boxedValue;
                            InvalidateNumericRefinement(binding, valueToStore);
                            storedValue = boxedValue;
                            return true;
                        }
                        break;

                    case BindingStorageKind.ParentScopeField:
                        if (storage.ParentScopeIndex >= 0 && !storage.Field.IsNil && !storage.DeclaringScope.IsNil)
                        {
                            var boxedValue = EnsureObject(valueToStore);
                            {
                                var parentIndex = AdjustParentScopeFieldIndexForCurrentMethod(storage.ParentScopeIndex);
                                lirInstructions.Add(new LIRStoreParentScopeField(binding, storage.Field, storage.DeclaringScope, parentIndex, boxedValue));
                            }
                            _variableMap[binding] = boxedValue;
                            InvalidateNumericRefinement(binding, valueToStore);
                            storedValue = boxedValue;
                            return true;
                        }
                        break;

                    case BindingStorageKind.IlArgument:
                        if (storage.JsParameterIndex >= 0)
                        {
                            var boxedValue = EnsureObject(valueToStore);
                            lirInstructions.Add(new LIRStoreParameter(storage.JsParameterIndex, boxedValue));
                            InvalidateNumericRefinement(binding, valueToStore);
                            storedValue = boxedValue;
                            return true;
                        }
                        break;

                    case BindingStorageKind.IlLocal:
                        // Non-captured local - fall through to local-slot behavior
                        break;
                }
            }
        }

        // Fallback parameter index map (when environment layout isn't present)
        if (_parameterIndexMap.TryGetValue(binding, out var paramIndex))
        {
            var boxedValue = EnsureObject(valueToStore);
            lirInstructions.Add(new LIRStoreParameter(paramIndex, boxedValue));
            InvalidateNumericRefinement(binding, valueToStore);
            storedValue = boxedValue;
            return true;
        }

        // Non-captured variable - use a stable variable slot.
        // IMPORTANT: do not derive the slot storage from the RHS temp storage.
        // For example, `null` is represented as unboxed JsNull and must never force an
        // object-typed JS variable into an unboxed local slot.
        TempVariable slotValue;
        ValueStorage slotStorage;
        if (CanUseStablePrimitiveLocal(binding, typeof(double)))
        {
            slotValue = EnsureNumber(valueToStore);
            slotStorage = new ValueStorage(ValueStorageKind.UnboxedValue, typeof(double));
        }
        else if (CanUseStablePrimitiveLocal(binding, typeof(bool)))
        {
            slotValue = EnsureBoolean(valueToStore);
            slotStorage = new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool));
        }
        else if (CanUseStringLocalStorage(binding))
        {
            slotValue = EnsureString(valueToStore);
            slotStorage = new ValueStorage(ValueStorageKind.Reference, typeof(string));
        }
        else
        {
            slotValue = EnsureObject(valueToStore);
            slotStorage = new ValueStorage(ValueStorageKind.Reference, typeof(object));
        }

        var slot = GetOrCreateVariableSlot(binding, binding.Name, slotStorage);
        slotValue = CoerceToVariableSlotStorage(slot, slotValue);

        // IMPORTANT: locals are not truly SSA across loops/back-edges.
        // Always materialize an assignment into the variable slot *at the assignment point*
        // so subsequent iterations/branches observe the updated value.
        //
        // Do NOT rely on the source temp's slot mapping: if the source temp already maps to
        // the same IL local slot as the destination, LIRCopyTemp can be optimized away.
        // Copy through an intermediate temp (no slot) to force an actual store.
        var sourceCopy = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCopyTemp(slotValue, sourceCopy));
        DefineTempStorage(sourceCopy, GetTempStorage(slotValue));

        var storeTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCopyTemp(sourceCopy, storeTemp));
        DefineTempStorage(storeTemp, GetTempStorage(sourceCopy));
        SetTempVariableSlot(storeTemp, slot);

        _variableMap[binding] = storeTemp;
        InvalidateNumericRefinement(binding, storeTemp);
        _methodBodyIR.SingleAssignmentSlots.Remove(slot);
        storedValue = storeTemp;
        return true;
    }

    private List<BindingInfo> GetLoopHeadLexicalBindingsForForInit(HIRStatement? init)
    {
        var result = new List<BindingInfo>();

        void CollectFromStatement(HIRStatement? st)
        {
            if (st == null)
            {
                return;
            }

            if (st is HIRVariableDeclaration vd)
            {
                var binding = vd.Name.BindingInfo;
                if (binding.Kind is BindingKind.Let or BindingKind.Const)
                {
                    result.Add(binding);
                }
                return;
            }

            if (st is HIRBlock block)
            {
                foreach (var inner in block.Statements)
                {
                    CollectFromStatement(inner);
                }
            }
        }

        CollectFromStatement(init);
        return result;
    }

    private bool CanSafelyRecreateLeafScopeForPerIterationBindings(IReadOnlyList<BindingInfo> bindings)
    {
        if (bindings.Count == 0)
        {
            return false;
        }

        // Only supported for non-resumables.
        if (_methodBodyIR.IsAsync || _methodBodyIR.IsGenerator)
        {
            return false;
        }

        if (!_methodBodyIR.NeedsLeafScopeLocal || _methodBodyIR.LeafScopeId.IsNil)
        {
            return false;
        }

        if (_environmentLayout == null)
        {
            return false;
        }

        // Ensure all per-iteration bindings live in the leaf scope.
        foreach (var storage in bindings.Select(_environmentLayout.GetStorage))
        {
            if (storage == null || storage.Kind != BindingStorageKind.LeafScopeField)
            {
                return false;
            }

            if (storage.DeclaringScope.IsNil || storage.DeclaringScope != _methodBodyIR.LeafScopeId)
            {
                return false;
            }
        }

        // Guard: leaf scope must not contain other captured fields.
        // Otherwise, recreating the leaf scope would change closure semantics for those bindings.
        var leafScopeFieldBindings = _environmentLayout.StorageByBinding
            .Where(kvp => kvp.Value.Kind == BindingStorageKind.LeafScopeField && kvp.Value.DeclaringScope == _methodBodyIR.LeafScopeId)
            .Select(kvp => kvp.Key)
            .ToHashSet();

        return leafScopeFieldBindings.SetEquals(bindings);
    }

    private void EmitRecreateLeafScopeForPerIterationBindings(IReadOnlyList<BindingInfo> bindings)
    {
        if (_environmentLayout == null)
        {
            throw new InvalidOperationException("Cannot recreate leaf scope without environment layout.");
        }

        // Load current values before overwriting leaf local.
        var temps = new Dictionary<BindingInfo, TempVariable>();
        foreach (var binding in bindings)
        {
            var storage = _environmentLayout.GetStorage(binding)
                ?? throw new InvalidOperationException("Missing storage for per-iteration binding.");

            var temp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRLoadLeafScopeField(binding, storage.Field, storage.DeclaringScope, temp));
            DefineTempStorage(temp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            temps[binding] = temp;
        }

        // Overwrite leaf scope local with a new instance.
        _methodBodyIR.Instructions.Add(new LIRCreateLeafScopeInstance(_methodBodyIR.LeafScopeId));

        // Store values into the new leaf scope instance.
        foreach (var binding in bindings)
        {
            var storage = _environmentLayout.GetStorage(binding)
                ?? throw new InvalidOperationException("Missing storage for per-iteration binding.");
            var valueTemp = temps[binding];
            _methodBodyIR.Instructions.Add(new LIRStoreLeafScopeField(binding, storage.Field, storage.DeclaringScope, EnsureObject(valueTemp)));
        }
    }

    private void EmitRecreatePerIterationScopeFromTemp(TempVariable scopeInstanceTemp, ScopeId scopeId, string scopeName, IReadOnlyList<BindingInfo> bindings)
    {
        // Load current values before overwriting the loop scope instance.
        var valueTemps = new Dictionary<BindingInfo, TempVariable>();
        foreach (var binding in bindings)
        {
            var temp = CreateTempVariable();
            var fieldId = new FieldId(scopeName, binding.Name);
            _methodBodyIR.Instructions.Add(new LIRLoadScopeField(scopeInstanceTemp, binding, fieldId, scopeId, temp));
            DefineTempStorage(temp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            valueTemps[binding] = temp;
        }

        // Create a new scope instance for the next iteration.
        var newScopeTemp = CreateTempVariable();
        DefineTempStorage(newScopeTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object), ScopeName: scopeName));
        _methodBodyIR.Instructions.Add(new LIRCreateScopeInstance(scopeId, newScopeTemp));

        // Copy values into the new scope instance.
        foreach (var binding in bindings)
        {
            var fieldId = new FieldId(scopeName, binding.Name);
            var valueTemp = valueTemps[binding];
            _methodBodyIR.Instructions.Add(new LIRStoreScopeField(newScopeTemp, binding, fieldId, scopeId, EnsureObject(valueTemp)));
        }

        // Update the loop's current scope instance (backed by a stable variable slot).
        _methodBodyIR.Instructions.Add(new LIRCopyTemp(newScopeTemp, scopeInstanceTemp));
    }

    private TempVariable CreateLoopScopeInstance(ScopeId scopeId, string scopeName, string slotName)
    {
        var scopeTemp = CreateTempVariable();
        DefineTempStorage(scopeTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object), ScopeName: scopeName));
        SetTempVariableSlot(
            scopeTemp,
            CreateAnonymousVariableSlot(
                slotName,
                new ValueStorage(ValueStorageKind.Reference, typeof(object), ScopeName: scopeName)));
        _methodBodyIR.Instructions.Add(new LIRCreateScopeInstance(scopeId, scopeTemp));
        return scopeTemp;
    }

    private bool TryLowerActiveWithSimpleAssignment(
        HIRAssignmentExpression assignmentExpression,
        BindingInfo binding,
        out TempVariable resultTempVar)
    {
        var probe = EmitWithBindingProbe(binding.Name)
            ?? throw new InvalidOperationException("Active with assignment requires a binding probe.");
        var hadPreviousValue = _variableMap.TryGetValue(binding, out var previousValue);

        var inferredName = assignmentExpression.InferName ? binding.Name : string.Empty;
        if (!TryLowerExpressionWithInferredName(assignmentExpression.Value, inferredName, out var valueToStore)
            || !TryApplyInferredNameToValue(
                assignmentExpression.Value,
                inferredName,
                valueToStore,
                out valueToStore))
        {
            resultTempVar = default;
            return false;
        }

        var lexicalLabel = CreateLabel();
        var endLabel = CreateLabel();
        resultTempVar = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRBranchIfFalse(probe.HasBinding, lexicalLabel));

        var withSetResult = EmitSetWithBindingValue(probe.WithObject, probe.Name, valueToStore);
        _methodBodyIR.Instructions.Add(new LIRCopyTemp(withSetResult, resultTempVar));
        _methodBodyIR.Instructions.Add(new LIRBranch(endLabel));

        _methodBodyIR.Instructions.Add(new LIRLabel(lexicalLabel));
        ClearNumericRefinementsAtLabel();
        if (!TryStoreToBinding(binding, valueToStore, out var lexicalValue))
        {
            return false;
        }
        _methodBodyIR.Instructions.Add(new LIRCopyTemp(EnsureObject(lexicalValue), resultTempVar));

        _methodBodyIR.Instructions.Add(new LIRLabel(endLabel));
        ClearNumericRefinementsAtLabel();
        DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));

        if (hadPreviousValue)
        {
            _variableMap[binding] = previousValue;
        }
        else
        {
            _variableMap.Remove(binding);
        }
        _numericRefinements.Remove(binding);
        return true;
    }

    private bool TryLowerBoundWithSimpleAssignment(
        HIRAssignmentExpression assignmentExpression,
        BindingInfo binding,
        out TempVariable resultTempVar)
    {
        var hadPreviousValue = _variableMap.TryGetValue(binding, out var previousValue);
        var nameTemp = EmitConstString(binding.Name);
        var hasBinding = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
            nameof(JavaScriptRuntime.RuntimeServices.HasBoundWithBinding),
            new[] { EnsureObject(nameTemp) },
            hasBinding));
        DefineTempStorage(hasBinding, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));

        var inferredName = assignmentExpression.InferName ? binding.Name : string.Empty;
        if (!TryLowerExpressionWithInferredName(assignmentExpression.Value, inferredName, out var valueToStore)
            || !TryApplyInferredNameToValue(
                assignmentExpression.Value,
                inferredName,
                valueToStore,
                out valueToStore))
        {
            resultTempVar = default;
            return false;
        }

        var lexicalLabel = CreateLabel();
        var endLabel = CreateLabel();
        resultTempVar = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRBranchIfFalse(hasBinding, lexicalLabel));

        var strictTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRConstBoolean(UsesStrictAssignmentSemantics(), strictTemp));
        DefineTempStorage(strictTemp, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));

        var withSetResult = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
            nameof(JavaScriptRuntime.RuntimeServices.SetBoundWithBindingValue),
            new[] { EnsureObject(nameTemp), EnsureObject(valueToStore), strictTemp },
            withSetResult,
            new[] { typeof(object), typeof(object), typeof(bool) }));
        DefineTempStorage(withSetResult, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
        _methodBodyIR.Instructions.Add(new LIRCopyTemp(withSetResult, resultTempVar));
        _methodBodyIR.Instructions.Add(new LIRBranch(endLabel));

        _methodBodyIR.Instructions.Add(new LIRLabel(lexicalLabel));
        ClearNumericRefinementsAtLabel();
        if (!TryStoreToBinding(binding, valueToStore, out var lexicalValue))
        {
            return false;
        }
        _methodBodyIR.Instructions.Add(new LIRCopyTemp(EnsureObject(lexicalValue), resultTempVar));

        _methodBodyIR.Instructions.Add(new LIRLabel(endLabel));
        ClearNumericRefinementsAtLabel();
        DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));

        if (hadPreviousValue)
        {
            _variableMap[binding] = previousValue;
        }
        else
        {
            _variableMap.Remove(binding);
        }
        _numericRefinements.Remove(binding);
        return true;
    }

    private bool TryLowerWithCompoundAssignment(
        HIRAssignmentExpression assignment,
        bool boundWith,
        out TempVariable result,
        bool resultUsed)
    {
        var binding = assignment.Target.BindingInfo;
        ActiveWithBindingProbe probe;
        if (boundWith)
        {
            var name = EmitConstString(binding.Name);
            var withObject = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                nameof(JavaScriptRuntime.RuntimeServices.GetBoundWithBindingObject),
                new[] { EnsureObject(name) },
                withObject));
            DefineTempStorage(withObject, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            probe = new ActiveWithBindingProbe(withObject, name, withObject);
        }
        else
        {
            probe = EmitWithBindingProbe(binding.Name)
                ?? throw new InvalidOperationException("With compound assignment requires a binding probe.");
        }

        var hadPreviousValue = _variableMap.TryGetValue(binding, out var previousValue);
        var lexicalLabel = CreateLabel();
        var endLabel = CreateLabel();
        result = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRBranchIfFalse(probe.HasBinding, lexicalLabel));

        var current = EmitGetWithBindingValue(probe.WithObject, probe.Name);
        if (!TryLowerExpression(assignment.Value, out var rhs)
            || !TryLowerCompoundOperation(assignment.Operator, current, rhs, out var value))
        {
            return false;
        }

        var stored = EmitSetWithBindingValue(probe.WithObject, probe.Name, value);
        _methodBodyIR.Instructions.Add(new LIRCopyTemp(stored, result));
        _methodBodyIR.Instructions.Add(new LIRBranch(endLabel));

        _methodBodyIR.Instructions.Add(new LIRLabel(lexicalLabel));
        ClearNumericRefinementsAtLabel();
        var previousSuppression = _suppressBoundWithReferenceLowering;
        var activeObject = boundWith ? (TempVariable?)null : _activeWithObjects.Pop();
        try
        {
            if (boundWith)
            {
                _suppressBoundWithReferenceLowering = true;
            }
            if (!TryLowerAssignmentExpression(assignment, out var lexicalResult, resultUsed))
            {
                return false;
            }
            _methodBodyIR.Instructions.Add(new LIRCopyTemp(EnsureObject(lexicalResult), result));
        }
        finally
        {
            _suppressBoundWithReferenceLowering = previousSuppression;
            if (activeObject.HasValue)
            {
                _activeWithObjects.Push(activeObject.Value);
            }
        }
        _methodBodyIR.Instructions.Add(new LIRLabel(endLabel));
        ClearNumericRefinementsAtLabel();
        DefineTempStorage(result, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
        if (hadPreviousValue)
        {
            _variableMap[binding] = previousValue;
        }
        else
        {
            _variableMap.Remove(binding);
        }
        _numericRefinements.Remove(binding);
        return true;
    }

    private bool TryLowerAssignmentExpression(HIRAssignmentExpression assignExpr, out TempVariable resultTempVar, bool resultUsed = true)
    {
        resultTempVar = default;

        var binding = assignExpr.Target.BindingInfo;
        var lirInstructions = _methodBodyIR.Instructions;

        if (assignExpr.Operator is not (Acornima.Operator.Assignment
            or Acornima.Operator.LogicalAndAssignment
            or Acornima.Operator.LogicalOrAssignment
            or Acornima.Operator.NullishCoalescingAssignment))
        {
            if (_activeWithObjects.Count > 0)
            {
                return TryLowerWithCompoundAssignment(assignExpr, boundWith: false, out resultTempVar, resultUsed);
            }
            if (!_suppressBoundWithReferenceLowering && MayUseBoundWithEnvironmentForIdentifier(binding))
            {
                return TryLowerWithCompoundAssignment(assignExpr, boundWith: true, out resultTempVar, resultUsed);
            }
        }

        if (assignExpr.Operator is Acornima.Operator.LogicalAndAssignment
            or Acornima.Operator.LogicalOrAssignment)
        {
            if (!TryLoadVariable(binding, out var currentValue))
            {
                return false;
            }

            var currentBoxed = EnsureObject(currentValue);
            var isTruthy = CreateTempVariable();
            lirInstructions.Add(new LIRCallIsTruthy(currentBoxed, isTruthy));
            DefineTempStorage(isTruthy, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));
            resultTempVar = CreateTempVariable();
            var shortCircuitLabel = CreateLabel();
            var endLabel = CreateLabel();
            lirInstructions.Add(assignExpr.Operator == Acornima.Operator.LogicalAndAssignment
                ? new LIRBranchIfFalse(isTruthy, shortCircuitLabel)
                : new LIRBranchIfTrue(isTruthy, shortCircuitLabel));

            if (!TryLowerAssignmentExpression(
                    new HIRAssignmentExpression(assignExpr.Target, Acornima.Operator.Assignment, assignExpr.Value),
                    out var assignedValue,
                    resultUsed))
            {
                return false;
            }

            lirInstructions.Add(new LIRCopyTemp(EnsureObject(assignedValue), resultTempVar));
            lirInstructions.Add(new LIRBranch(endLabel));
            lirInstructions.Add(new LIRLabel(shortCircuitLabel));
            ClearNumericRefinementsAtLabel();
            lirInstructions.Add(new LIRCopyTemp(currentBoxed, resultTempVar));
            lirInstructions.Add(new LIRLabel(endLabel));
            ClearNumericRefinementsAtLabel();
            DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            if (_variableMap.ContainsKey(binding))
            {
                _variableMap[binding] = resultTempVar;
            }
            return true;
        }

        // Assigning to a const is a runtime TypeError.
        if (binding.Kind == BindingKind.Const)
        {
            lirInstructions.Add(new LIRThrowNewTypeError("Assignment to constant variable."));
            resultTempVar = CreateTempVariable();
            return true;
        }

        if (IsImmutableFunctionExpressionNameBinding(binding))
        {
            if (UsesStrictAssignmentSemantics())
            {
                lirInstructions.Add(new LIRThrowNewTypeError("Assignment to constant variable."));
                resultTempVar = CreateTempVariable();
                return true;
            }

            return TryLowerExpression(assignExpr.Value, out resultTempVar);
        }

        if (assignExpr.Operator == Acornima.Operator.Assignment
            && _activeWithObjects.Count > 0)
        {
            return TryLowerActiveWithSimpleAssignment(assignExpr, binding, out resultTempVar);
        }

        if (assignExpr.Operator == Acornima.Operator.Assignment
            && !_suppressBoundWithReferenceLowering
            && MayUseBoundWithEnvironmentForIdentifier(binding))
        {
            return TryLowerBoundWithSimpleAssignment(assignExpr, binding, out resultTempVar);
        }

        if (assignExpr.Operator == Acornima.Operator.NullishCoalescingAssignment)
        {
            if (!TryLoadVariable(binding, out var currentValue))
            {
                return false;
            }

            var currentBoxed = EnsureObject(currentValue);
            resultTempVar = CreateTempVariable();
            var assignLabel = CreateLabel();
            var endLabel = CreateLabel();

            lirInstructions.Add(new LIRBranchIfFalse(currentBoxed, assignLabel));
            var isNull = CreateTempVariable();
            lirInstructions.Add(new LIRIsInstanceOf(
                typeof(JavaScriptRuntime.JsNull),
                currentBoxed,
                isNull));
            DefineTempStorage(isNull, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            lirInstructions.Add(new LIRBranchIfTrue(isNull, assignLabel));
            lirInstructions.Add(new LIRCopyTemp(currentBoxed, resultTempVar));
            lirInstructions.Add(new LIRBranch(endLabel));

            lirInstructions.Add(new LIRLabel(assignLabel));
            ClearNumericRefinementsAtLabel();
            var simpleAssignment = new HIRAssignmentExpression(
                assignExpr.Target,
                Acornima.Operator.Assignment,
                assignExpr.Value);
            if (!TryLowerAssignmentExpression(simpleAssignment, out var assignedValue, resultUsed))
            {
                return false;
            }
            lirInstructions.Add(new LIRCopyTemp(EnsureObject(assignedValue), resultTempVar));

            lirInstructions.Add(new LIRLabel(endLabel));
            ClearNumericRefinementsAtLabel();
            DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            return true;
        }

        if (assignExpr.Operator == Acornima.Operator.AdditionAssignment
            && _stringBuilderAccumulators.ContainsKey(binding)
            && ExpressionMayAssignBinding(assignExpr.Value, binding))
        {
            TryPrepareStringBuilderAccumulatorForGenericAssignment(binding);
        }
        else if (TryLowerStringBuilderAccumulatorAssignment(assignExpr, binding, resultUsed, out resultTempVar))
        {
            return true;
        }
        else if (TryLowerDynamicConcatAccumulatorAssignment(assignExpr, binding, resultUsed, out resultTempVar))
        {
            return true;
        }
        else if (_stringBuilderAccumulators.ContainsKey(binding))
        {
            TryPrepareStringBuilderAccumulatorForGenericAssignment(binding);
        }

        // For compound assignment (+=, -=, etc.), we need to load the current value first
        TempVariable valueToStore;
        TempVariable? strictGlobalTarget = null;
        TempVariable strictGlobalName = default;
        if (assignExpr.Operator == Acornima.Operator.Assignment)
        {
            if (binding.Kind == BindingKind.Global && !assignExpr.IsBindingInitialization && UsesStrictAssignmentSemantics())
            {
                strictGlobalName = EmitConstString(binding.Name);
                strictGlobalTarget = CreateTempVariable();
                lirInstructions.Add(new LIRCallIntrinsicStatic(
                    nameof(JavaScriptRuntime.ObjectRuntime),
                    nameof(JavaScriptRuntime.ObjectRuntime.ResolveStrictGlobalAssignmentTarget),
                    new[] { EnsureObject(strictGlobalName) },
                    strictGlobalTarget.Value));
                DefineTempStorage(strictGlobalTarget.Value, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            }

            // Simple assignment: x = expr
            var inferredName = assignExpr.InferName ? binding.Name : string.Empty;
            if (!TryLowerExpressionWithInferredName(assignExpr.Value, inferredName, out valueToStore))
            {
                return false;
            }

            if (!TryApplyInferredNameToValue(
                    assignExpr.Value,
                    inferredName,
                    valueToStore,
                    out valueToStore))
            {
                return false;
            }

            // PutValue must check an existing lexical binding after evaluating the RHS.
            // Unlike declaration initialization, a closure's simple assignment cannot
            // replace the captured environment's TDZ sentinel.
            // HIR explicitly distinguishes declaration initialization (including
            // class bindings) from ordinary writes to an existing lexical binding.
            if (!assignExpr.IsBindingInitialization
                && binding.Kind == BindingKind.Let
                && binding.RequiresRuntimeTemporalDeadZoneChecks
                && !TryEnsureLexicalBindingInitializedForAssignment(binding))
            {
                return false;
            }
        }
        else
        {
            // Compound assignment: x += expr, x -= expr, etc.
            // First, load the current value of the variable
            TempVariable currentValue;
            if (!TryLoadVariable(binding, out currentValue))
            {
                return false;
            }

            // Lower the RHS expression
            if (!TryLowerExpression(assignExpr.Value, out var rhsValue))
            {
                return false;
            }

            // Perform the compound operation
            if (!TryLowerCompoundOperation(assignExpr.Operator, currentValue, rhsValue, out valueToStore))
            {
                return false;
            }
        }

        // Store the value to the appropriate location
        if (strictGlobalTarget is { } target)
        {
            var boxedValue = EnsureObject(valueToStore);
            resultTempVar = CreateTempVariable();
            lirInstructions.Add(new LIRCallIntrinsicStatic(
                nameof(JavaScriptRuntime.ObjectRuntime),
                nameof(JavaScriptRuntime.ObjectRuntime.SetResolvedStrictGlobalBindingValue),
                new[] { target, EnsureObject(strictGlobalName), boxedValue },
                resultTempVar));
            DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            InvalidateNumericRefinement(binding, resultTempVar);
            return true;
        }

        if (binding.Kind == BindingKind.Global || binding.IsScriptGlobalBinding)
        {
            return TryStoreToBinding(binding, valueToStore, out resultTempVar);
        }

        // Per-iteration environments: if this binding lives in an active materialized scope instance,
        // store into that scope temp.
        if (TryGetActiveScopeFieldStorage(binding, out var activeScopeTemp, out var activeScopeId, out var activeFieldId))
        {
            var boxedValue = EnsureObject(valueToStore);
            lirInstructions.Add(new LIRStoreScopeField(activeScopeTemp, binding, activeFieldId, activeScopeId, boxedValue));
            _variableMap[binding] = boxedValue;
            InvalidateNumericRefinement(binding, valueToStore);
            MirrorEsModuleExport(binding, boxedValue);
            resultTempVar = boxedValue;
            return true;
        }

        // Check if this binding should be stored in a scope field (captured variable)
        if (_environmentLayout != null)
        {
            var storage = _environmentLayout.GetStorage(binding);
            if (storage != null)
            {
                switch (storage.Kind)
                {
                    case BindingStorageKind.LeafScopeField:
                        // Captured variable in current scope - store to leaf scope field
                        if (!storage.Field.IsNil && !storage.DeclaringScope.IsNil)
                        {
                            var boxedValue = EnsureObject(valueToStore);
                            lirInstructions.Add(new LIRStoreLeafScopeField(binding, storage.Field, storage.DeclaringScope, boxedValue));
                            // Also update SSA map for subsequent reads
                            _variableMap[binding] = boxedValue;
                            InvalidateNumericRefinement(binding, valueToStore);
                            MirrorEsModuleExport(binding, boxedValue);
                            resultTempVar = boxedValue;
                            return true;
                        }
                        break;

                    case BindingStorageKind.ParentScopeField:
                        // Captured variable in parent scope - store to parent scope field
                        if (storage.ParentScopeIndex >= 0 && !storage.Field.IsNil && !storage.DeclaringScope.IsNil)
                        {
                            var boxedValue = EnsureObject(valueToStore);
                            {
                                var parentIndex = AdjustParentScopeFieldIndexForCurrentMethod(storage.ParentScopeIndex);
                                lirInstructions.Add(new LIRStoreParentScopeField(binding, storage.Field, storage.DeclaringScope, parentIndex, boxedValue));
                            }
                            // Also update SSA map for subsequent reads, mirroring leaf-scope behavior
                            _variableMap[binding] = boxedValue;
                            InvalidateNumericRefinement(binding, valueToStore);
                            MirrorEsModuleExport(binding, boxedValue);
                            resultTempVar = boxedValue;
                            return true;
                        }
                        break;

                    case BindingStorageKind.IlArgument:
                        // Storing to a parameter
                        if (storage.JsParameterIndex >= 0)
                        {
                            var boxedValue = EnsureObject(valueToStore);
                            lirInstructions.Add(new LIRStoreParameter(storage.JsParameterIndex, boxedValue));
                            InvalidateNumericRefinement(binding, valueToStore);
                            resultTempVar = boxedValue;
                            return true;
                        }
                        break;

                    case BindingStorageKind.IlLocal:
                        // Non-captured local - use SSA temp (fall through to default behavior)
                        break;
                }
            }
        }

        // Check parameter index map for parameters (fallback)
        if (_parameterIndexMap.TryGetValue(binding, out var paramIndex))
        {
            var boxedValue = EnsureObject(valueToStore);
            lirInstructions.Add(new LIRStoreParameter(paramIndex, boxedValue));
            InvalidateNumericRefinement(binding, valueToStore);
            resultTempVar = boxedValue;
            return true;
        }

        // Non-captured local variable - update SSA map.
        // IMPORTANT: do not derive the slot storage from the RHS temp storage.
        // `null` is represented as unboxed JsNull and must never force object variables
        // into an unboxed local slot.
        TempVariable slotValue;
        ValueStorage slotStorage;
        if (CanUseStablePrimitiveLocal(binding, typeof(double)))
        {
            slotValue = EnsureNumber(valueToStore);
            slotStorage = new ValueStorage(ValueStorageKind.UnboxedValue, typeof(double));
        }
        else if (CanUseStablePrimitiveLocal(binding, typeof(bool)))
        {
            slotValue = EnsureBoolean(valueToStore);
            slotStorage = new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool));
        }
        else if (CanUseStringLocalStorage(binding))
        {
            slotValue = EnsureString(valueToStore);
            slotStorage = new ValueStorage(ValueStorageKind.Reference, typeof(string));
        }
        else
        {
            slotValue = EnsureObject(valueToStore);
            slotStorage = new ValueStorage(ValueStorageKind.Reference, typeof(object));
        }

        var slot = GetOrCreateVariableSlot(binding, assignExpr.Target.Name, slotStorage);
        slotValue = CoerceToVariableSlotStorage(slot, slotValue);

        // IMPORTANT: locals are not truly SSA across loops/back-edges.
        // Always materialize an assignment into the variable slot *at the assignment point*
        // so subsequent iterations/branches observe the updated value.
        //
        // Do NOT rely on the source temp's slot mapping: if the source temp already maps to
        // the same IL local slot as the destination, LIRCopyTemp can be optimized away.
        // Copy through an intermediate temp (no slot) to force an actual store.
        var sourceCopy = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCopyTemp(slotValue, sourceCopy));
        DefineTempStorage(sourceCopy, GetTempStorage(slotValue));

        var storeTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCopyTemp(sourceCopy, storeTemp));
        DefineTempStorage(storeTemp, GetTempStorage(sourceCopy));
        SetTempVariableSlot(storeTemp, slot);

        _variableMap[binding] = storeTemp;
        InvalidateNumericRefinement(binding, storeTemp);
        MirrorEsModuleExport(binding, storeTemp);
        resultTempVar = storeTemp;

        // This is a reassignment (not initial declaration), so the variable is not single-assignment.
        // Remove it from the single-assignment set to prevent incorrect inlining.
        _methodBodyIR.SingleAssignmentSlots.Remove(slot);
        return true;
    }

    private static bool IsImmutableFunctionExpressionNameBinding(BindingInfo binding)
        => binding.Kind == BindingKind.Function
           && binding.Callable?.Semantics.IsNamedFunctionExpression == true
           && string.Equals(binding.Callable.Name, binding.Name, StringComparison.Ordinal);

    private bool DoesClassNeedParentScopes(Scope classScope)
        => classScope.ClassSemantics?.RequiresParentScopes
           ?? (classScope.ReferencesParentScopeVariables
               || classScope.HasDescendantCallableReferencingParentScopeVariables);

}
