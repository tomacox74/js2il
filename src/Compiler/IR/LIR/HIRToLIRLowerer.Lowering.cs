using Jroc.HIR;
using Jroc.Services;
using Jroc.Services.ScopesAbi;
using TwoPhase = Jroc.Services.TwoPhaseCompilation;
using Jroc.Utilities;
using Jroc.SymbolTables;

namespace Jroc.IR;

public sealed partial class HIRToLIRLowerer
{
    private bool _captureScriptCompletion;

    private TempVariable EmitScriptCompletion(TempVariable? value = null)
    {
        if (value is null)
        {
            var undefined = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRConstUndefined(undefined));
            DefineTempStorage(undefined, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            value = undefined;
        }

        var previous = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
            nameof(JavaScriptRuntime.RuntimeServices.ExchangeDynamicScriptCompletion),
            [EnsureObject(value.Value)], previous, [typeof(object)]));
        DefineTempStorage(previous, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
        return previous;
    }

    private bool TryLowerStatement(HIRStatement statement)
    {
        var lirInstructions = _methodBodyIR.Instructions;

        if (_captureScriptCompletion && statement is HIRWithStatement or HIRSwitchStatement or HIRTryStatement
            or HIRIfStatement or HIRForStatement or HIRForOfStatement or HIRForInStatement
            or HIRWhileStatement or HIRDoWhileStatement)
        {
            EmitScriptCompletion();
        }

        switch (statement)
        {
            case HIRAnnexBFunctionBindingCopy copy:
                // This targets two environment records directly, not a with-object property.
                return TryLoadVariable(copy.LexicalBinding, out var function, resolveBoundWith: false)
                    && TryStoreToBinding(copy.VariableBinding, function, out _);
            case HIRDisposeResourcesStatement disposal:
                return TryLowerDisposeResources(disposal);
            case HIRClassDecorationApplicationStatement decoration:
                return TryLowerClassDecorationApplication(decoration);
            case HIRSequencePointStatement sequencePoint:
                {
                    lirInstructions.Add(new LIRSequencePoint(sequencePoint.Span));
                    return true;
                }
            case HIRStoreUserClassInstanceFieldStatement storeInstanceField:
                {
                    if (!TryLowerExpression(storeInstanceField.Value, out var valueTemp))
                    {
                        return false;
                    }
                    TempVariable? decoratedReceiver = null;
                    if (storeInstanceField.HasDecorators)
                    {
                        if (!TryLowerExpression(new HIRThisExpression(), out var receiver))
                            return false;
                        decoratedReceiver = receiver;
                        valueTemp = EmitDecoratedClassField(storeInstanceField.RegistryClassName,
                            receiver, storeInstanceField.FieldName, valueTemp);
                    }
                    if (!storeInstanceField.IsPrivateField)
                    {
                        if (!TryLowerExpression(new HIRThisExpression(), out var receiver))
                            return false;
                        var key = CreateStringConstant(storeInstanceField.FieldName);
                        var defined = CreateTempVariable();
                        lirInstructions.Add(new LIRCallIntrinsicStatic(
                            nameof(JavaScriptRuntime.ObjectRuntime),
                            nameof(JavaScriptRuntime.ObjectRuntime.DefineClassFieldDataProperty),
                            [EnsureObject(receiver), key, EnsureObject(valueTemp)], defined));
                        DefineTempStorage(defined, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                    }
                    if (storeInstanceField.IsPrivateField && storeInstanceField.FieldName != "_scopes")
                    {
                        if (!TryLowerExpression(new HIRThisExpression(), out var receiverTemp))
                            return false;
                        if (UsesInstancePrivateField(storeInstanceField.RegistryClassName, storeInstanceField.FieldName))
                        {
                            EmitPrivateFieldOperation(
                                nameof(JavaScriptRuntime.RuntimeServices.InitializeClassPrivateField),
                                storeInstanceField.RegistryClassName, storeInstanceField.FieldName, receiverTemp, valueTemp);
                        }
                        var checkedReceiver = CreateTempVariable();
                        lirInstructions.Add(new LIRCallIntrinsicStatic(
                            nameof(JavaScriptRuntime.ObjectRuntime),
                            nameof(JavaScriptRuntime.ObjectRuntime.EnsureCanAddPrivateElement),
                            [EnsureObject(receiverTemp)], checkedReceiver));
                        DefineTempStorage(checkedReceiver, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                    }
                    if (_isLexicallyEnclosedByDerivedConstructor && storeInstanceField.FieldName != "_scopes")
                    {
                        if (decoratedReceiver.HasValue)
                            EmitDecoratedClassField(storeInstanceField.RegistryClassName,
                                decoratedReceiver.Value, storeInstanceField.FieldName);
                        return true;
                    }

                    // Only force object boxing when the declared field type is unknown/object.
                    // For stable typed fields (double/bool/string), keep the value in its preferred form.
                    var stableFieldType = TryGetStableThisFieldClrType(storeInstanceField.FieldName);
                    if (stableFieldType == null || stableFieldType == typeof(object))
                    {
                        valueTemp = EnsureObject(valueTemp);
                    }
                    lirInstructions.Add(new LIRStoreUserClassInstanceField(
                        storeInstanceField.RegistryClassName,
                        storeInstanceField.FieldName,
                        storeInstanceField.IsPrivateField,
                        valueTemp) { PropertyAlreadyDefined = !storeInstanceField.IsPrivateField });
                    if (decoratedReceiver.HasValue)
                        EmitDecoratedClassField(storeInstanceField.RegistryClassName,
                            decoratedReceiver.Value, storeInstanceField.FieldName);
                    return true;
                }

            case HIRStoreUserClassStaticFieldStatement storeStaticField:
                {
                    if (!TryLowerExpression(storeStaticField.Value, out var valueTemp))
                    {
                        return false;
                    }
                    TempVariable? decoratedReceiver = null;
                    if (storeStaticField.HasDecorators)
                    {
                        if (!TryLowerExpression(new HIRUserClassTypeExpression(storeStaticField.RegistryClassName), out var receiver))
                            return false;
                        decoratedReceiver = receiver;
                        valueTemp = EmitDecoratedClassField(storeStaticField.RegistryClassName,
                            receiver, storeStaticField.FieldName, valueTemp);
                    }
                    if (!TryApplyInferredNameToValue(
                            storeStaticField.Value,
                            storeStaticField.IsPrivateField
                                ? $"#{storeStaticField.FieldName}"
                                : storeStaticField.FieldName,
                            valueTemp,
                            out valueTemp))
                    {
                        return false;
                    }
                    valueTemp = EnsureObject(valueTemp);
                    lirInstructions.Add(new LIRStoreUserClassStaticField(
                        storeStaticField.RegistryClassName,
                        storeStaticField.FieldName,
                        valueTemp,
                        storeStaticField.IsPrivateField));
                    if (!storeStaticField.IsPrivateField)
                    {
                        if (!_classInitializationOwnerTempsByRegistryName.TryGetValue(
                                storeStaticField.RegistryClassName,
                                out var owner))
                        {
                            owner = CreateTempVariable();
                            lirInstructions.Add(new LIRGetUserClassType(storeStaticField.RegistryClassName, owner));
                            DefineTempStorage(owner, new ValueStorage(ValueStorageKind.Reference, typeof(Type)));
                        }
                        var key = EmitConstString(storeStaticField.FieldName);
                        var defined = CreateTempVariable();
                        lirInstructions.Add(new LIRCallIntrinsicStatic(
                            nameof(JavaScriptRuntime.ObjectRuntime),
                            nameof(JavaScriptRuntime.ObjectRuntime.DefineClassFieldDataProperty),
                            [EnsureObject(owner), key, valueTemp],
                            defined));
                        DefineTempStorage(defined, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                    }
                    if (decoratedReceiver.HasValue)
                        EmitDecoratedClassField(storeStaticField.RegistryClassName,
                            decoratedReceiver.Value, storeStaticField.FieldName);
                    return true;
                }

            case HIRVariableDeclaration exprStmt:
                return TryLowerVariableDeclaration(exprStmt);
            case HIRDestructuringVariableDeclaration destructDecl:
                return TryLowerDestructuringVariableDeclaration(destructDecl);
            case HIRWithStatement withStmt:
                {
                    if (!TryLowerExpression(withStmt.Object, out var withObject))
                    {
                        return false;
                    }

                    var withObjectValue = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRCallIntrinsicStatic(
                        nameof(JavaScriptRuntime.ObjectRuntime),
                        nameof(JavaScriptRuntime.ObjectRuntime.ToObject),
                        [EnsureObject(withObject)],
                        withObjectValue));
                    DefineTempStorage(withObjectValue, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                    if (GetTempVariableSlot(withObjectValue) < 0)
                    {
                        SetTempVariableSlot(withObjectValue, CreateAnonymousVariableSlot(
                            "$with_object", GetTempStorage(withObjectValue)));
                    }
                    _activeWithObjects.Push(withObjectValue);
                    try
                    {
                        return TryLowerStatement(withStmt.Body);
                    }
                    finally
                    {
                        _activeWithObjects.Pop();
                    }
                }
            case HIRExpressionStatement exprStmt:
                {
                    if (exprStmt.CaptureScriptCompletion)
                    {
                        if (!TryLowerExpression(exprStmt.Expression, out var completion))
                            return false;
                        EmitScriptCompletion(completion);
                        return true;
                    }
                    // Lower the expression and discard the result
                    if (!TryLowerExpressionDiscardResult(exprStmt.Expression))
                    {
                        IRPipelineMetrics.RecordFailureIfUnset($"HIR->LIR: failed lowering expression statement {exprStmt.Expression.GetType().Name}");
                        return false;
                    }
                    return true;
                }
            case HIRReturnStatement returnStmt:
                return TryLowerReturnStatement(returnStmt);
            case HIRLabeledStatement labeledStmt:
                {
                    var endLabel = CreateLabel();
                    _controlFlowStack.Push(new ControlFlowContext(endLabel, null, labeledStmt.Label));
                    try
                    {
                        if (!TryLowerStatement(labeledStmt.Body))
                        {
                            return false;
                        }
                    }
                    finally
                    {
                        _controlFlowStack.Pop();
                    }

                    lirInstructions.Add(new LIRLabel(endLabel));
                    return true;
                }
            case HIRSwitchStatement switchStmt:
                return TryLowerSwitchStatement(switchStmt);
            case HIRTryStatement tryStmt:
                return TryLowerTryStatement(tryStmt);
            case HIRThrowStatement throwStmt:
                return TryLowerThrowStatement(throwStmt);
            case HIRIfStatement ifStmt:
                return TryLowerIfStatement(ifStmt);
            case HIRForStatement forStmt:
                return TryLowerForStatement(forStmt);

            case Jroc.HIR.HIRForOfStatement forOfStmt:
                return TryLowerForOfStatement(forOfStmt);

            case Jroc.HIR.HIRForInStatement forInStmt:
                return TryLowerForInStatement(forInStmt);
            case HIRWhileStatement whileStmt:
                return TryLowerWhileStatement(whileStmt);
            case HIRDoWhileStatement doWhileStmt:
                return TryLowerDoWhileStatement(doWhileStmt);
            case HIRBreakStatement breakStmt:
                return TryLowerBreakStatement(breakStmt);
            case HIRContinueStatement continueStmt:
                return TryLowerContinueStatement(continueStmt);
            case HIRBlock block:
                return TryLowerBlockStatement(block);
            default:
                // Unsupported statement type
                return false;
        }
    }

    private bool TryLowerBlockStatement(HIRBlock block)
        => TryLowerInBlockScope(block.ScopeName, () => TryLowerBlockStatements(block));

    private bool TryLowerInBlockScope(string? scopeName, Func<bool> lowerBody)
    {
        if (string.IsNullOrEmpty(scopeName))
        {
            return lowerBody();
        }

        var blockScopeTemp = CreateTempVariable();
        DefineTempStorage(blockScopeTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object), ScopeName: scopeName));
        SetTempVariableSlot(blockScopeTemp, CreateAnonymousVariableSlot($"$block_lexenv_{scopeName}", new ValueStorage(ValueStorageKind.Reference, typeof(object), ScopeName: scopeName)));
        _methodBodyIR.Instructions.Add(new LIRCreateScopeInstance(new ScopeId(scopeName), blockScopeTemp));

        var hadPreviousScope = _activeScopeTempsByScopeName.TryGetValue(scopeName, out var previousScopeTemp);
        _activeScopeTempsByScopeName[scopeName] = blockScopeTemp;
        try
        {
            return lowerBody();
        }
        finally
        {
            if (hadPreviousScope)
            {
                _activeScopeTempsByScopeName[scopeName] = previousScopeTemp;
            }
            else
            {
                _activeScopeTempsByScopeName.Remove(scopeName);
            }
        }
    }

    private bool TryLowerBlockStatements(HIRBlock block)
    {
        if (block.ResourceKind != HIRResourceKind.None)
            return TryLowerResourceScope(new HIRBlock(block.Statements), block.ResourceKind);
        for (var index = 0; index < block.Statements.Length; index++)
        {
            var statement = block.Statements[index];
            if (statement is HIRSequencePointStatement
                && index + 1 < block.Statements.Length
                && block.Statements[index + 1] is HIRVariableDeclaration declaration
                && declaration.Name.BindingInfo.IsCompileTimeConstant)
            {
                continue;
            }

            if (!TryLowerStatement(statement))
            {
                return false;
            }
        }

        return true;
    }

    private bool TryLowerAsyncTryCatchWithAwait(HIRTryStatement tryStmt)
    {
        if (_methodBodyIR.AsyncInfo == null || _methodBodyIR.LeafScopeId.IsNil)
        {
            return false;
        }

        var asyncInfo = _methodBodyIR.AsyncInfo;
        var scopeName = _methodBodyIR.LeafScopeId.Name;
        const string pendingExceptionField = nameof(JavaScriptRuntime.AsyncScope._pendingException);

        var catchStateId = asyncInfo.AllocateResumeStateId();
        var catchLabel = CreateLabel();
        asyncInfo.RegisterResumeLabel(catchStateId, catchLabel);

        var endLabel = CreateLabel();

        // Clear pending exception before entering try
        var clearTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRConstNull(clearTemp));
        DefineTempStorage(clearTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
        _methodBodyIR.Instructions.Add(new LIRStoreScopeFieldByName(scopeName, pendingExceptionField, clearTemp));

        _asyncTryCatchStack.Push(new AsyncTryCatchContext(catchStateId, catchLabel, pendingExceptionField));
        try
        {
            if (!TryLowerStatement(tryStmt.TryBlock))
            {
                return false;
            }
        }
        finally
        {
            _asyncTryCatchStack.Pop();
        }

        _methodBodyIR.Instructions.Add(new LIRBranch(endLabel));

        // Catch label (used for both rejected awaits and explicit throws in try)
        _methodBodyIR.Instructions.Add(new LIRLabel(catchLabel));

        var pendingTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRLoadScopeFieldByName(scopeName, pendingExceptionField, pendingTemp));
        DefineTempStorage(pendingTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));

        // Clear pending exception after loading
        var clearAfterTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRConstNull(clearAfterTemp));
        DefineTempStorage(clearAfterTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
        _methodBodyIR.Instructions.Add(new LIRStoreScopeFieldByName(scopeName, pendingExceptionField, clearAfterTemp));

        if (!TryLowerCatchBody(tryStmt, pendingTemp))
        {
            return false;
        }

        _methodBodyIR.Instructions.Add(new LIRBranch(endLabel));
        _methodBodyIR.Instructions.Add(new LIRLabel(endLabel));
        return true;
    }

    private bool TryLowerAsyncTryWithFinallyWithAwait(HIRTryStatement tryStmt, Func<bool>? lowerTryBlock = null)
    {
        if (_methodBodyIR.AsyncInfo == null || _methodBodyIR.LeafScopeId.IsNil)
        {
            return false;
        }

        if (tryStmt.FinallyBody == null)
        {
            return false;
        }

        var asyncInfo = _methodBodyIR.AsyncInfo;
        var scopeName = _methodBodyIR.LeafScopeId.Name;

        const string pendingExceptionField = nameof(JavaScriptRuntime.AsyncScope._pendingException);
        const string hasPendingExceptionField = nameof(JavaScriptRuntime.AsyncScope._hasPendingException);
        const string pendingReturnField = nameof(JavaScriptRuntime.AsyncScope._pendingReturnValue);
        const string hasPendingReturnField = nameof(JavaScriptRuntime.AsyncScope._hasPendingReturn);

        bool hasCatch = tryStmt.CatchBody != null;
        var savedCompletions = _asyncTryFinallyStack.Count > 0
            ? SavePendingCompletions(
                (pendingExceptionField, typeof(object)), (hasPendingExceptionField, typeof(bool)),
                (pendingReturnField, typeof(object)), (hasPendingReturnField, typeof(bool)))
            : [];
        var pendingAbruptTarget = CreateNumberSlotTemp("$asyncFinally_abruptTarget", 0d);
        var abruptTargets = new Dictionary<int, SyncAbruptTarget>();

        // Synthetic labels used by the async state machine.
        var afterTryLabel = CreateLabel();
        var finallyEntryLabel = CreateLabel();
        var finallyExitLabel = CreateLabel();

        // Rejection/exception routing labels (used as resume targets for await rejection).
        var exceptionToFinallyStateId = asyncInfo.AllocateResumeStateId();
        var exceptionToFinallyLabel = CreateLabel();
        asyncInfo.RegisterResumeLabel(exceptionToFinallyStateId, exceptionToFinallyLabel);

        var exceptionInFinallyStateId = asyncInfo.AllocateResumeStateId();
        var exceptionInFinallyLabel = CreateLabel();
        asyncInfo.RegisterResumeLabel(exceptionInFinallyStateId, exceptionInFinallyLabel);

        int catchStateId = 0;
        int catchLabel = 0;
        if (hasCatch)
        {
            catchStateId = asyncInfo.AllocateResumeStateId();
            catchLabel = CreateLabel();
            asyncInfo.RegisterResumeLabel(catchStateId, catchLabel);
        }

        var finallyContext = new AsyncTryFinallyContext(
            finallyEntryLabel, finallyExitLabel,
            pendingExceptionField, hasPendingExceptionField, pendingReturnField, hasPendingReturnField,
            IsInFinally: false, _controlFlowStack.Count, pendingAbruptTarget, abruptTargets);

        // Reset pending completion fields on entry.
        {
            var nullTemp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRConstNull(nullTemp));
            DefineTempStorage(nullTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            _methodBodyIR.Instructions.Add(new LIRStoreScopeFieldByName(scopeName, pendingExceptionField, nullTemp));
            _methodBodyIR.Instructions.Add(new LIRStoreScopeFieldByName(scopeName, pendingReturnField, nullTemp));

            var falseTemp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRConstBoolean(false, falseTemp));
            DefineTempStorage(falseTemp, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));
            _methodBodyIR.Instructions.Add(new LIRStoreScopeFieldByName(scopeName, hasPendingExceptionField, falseTemp));
            _methodBodyIR.Instructions.Add(new LIRStoreScopeFieldByName(scopeName, hasPendingReturnField, falseTemp));
        }

        // --- Try block ---
        _asyncTryFinallyStack.Push(finallyContext);
        _asyncTryCatchStack.Push(new AsyncTryCatchContext(
            CatchStateId: hasCatch ? catchStateId : exceptionToFinallyStateId,
            CatchLabelId: hasCatch ? catchLabel : exceptionToFinallyLabel,
            PendingExceptionFieldName: pendingExceptionField));
        try
        {
            if (!(lowerTryBlock?.Invoke() ?? TryLowerStatement(tryStmt.TryBlock)))
            {
                return false;
            }
        }
        finally
        {
            _asyncTryCatchStack.Pop();
            _asyncTryFinallyStack.Pop();
        }

        // Normal completion flows into finally.
        _methodBodyIR.Instructions.Add(new LIRBranch(finallyEntryLabel));

        // --- Catch handler (synthetic) ---
        if (hasCatch)
        {
            _methodBodyIR.Instructions.Add(new LIRLabel(catchLabel));

            // Mark that we arrived due to an exception/rejection.
            var trueTemp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRConstBoolean(true, trueTemp));
            DefineTempStorage(trueTemp, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));
            _methodBodyIR.Instructions.Add(new LIRStoreScopeFieldByName(scopeName, hasPendingExceptionField, trueTemp));

            // Load pending exception into temp and clear it (the catch is handling it).
            var pendingTemp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRLoadScopeFieldByName(scopeName, pendingExceptionField, pendingTemp));
            DefineTempStorage(pendingTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));

            var nullTemp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRConstNull(nullTemp));
            DefineTempStorage(nullTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            _methodBodyIR.Instructions.Add(new LIRStoreScopeFieldByName(scopeName, pendingExceptionField, nullTemp));

            var falseTemp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRConstBoolean(false, falseTemp));
            DefineTempStorage(falseTemp, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));
            _methodBodyIR.Instructions.Add(new LIRStoreScopeFieldByName(scopeName, hasPendingExceptionField, falseTemp));

            _asyncTryFinallyStack.Push(finallyContext);
            _asyncTryCatchStack.Push(new AsyncTryCatchContext(
                CatchStateId: exceptionToFinallyStateId,
                CatchLabelId: exceptionToFinallyLabel,
                PendingExceptionFieldName: pendingExceptionField));
            try
            {
                if (!TryLowerCatchBody(tryStmt, pendingTemp))
                {
                    return false;
                }
            }
            finally
            {
                _asyncTryCatchStack.Pop();
                _asyncTryFinallyStack.Pop();
            }

            _methodBodyIR.Instructions.Add(new LIRBranch(finallyEntryLabel));
        }

        // --- Exception path into finally (synthetic; used for await rejection / throw) ---
        _methodBodyIR.Instructions.Add(new LIRLabel(exceptionToFinallyLabel));
        {
            var trueTemp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRConstBoolean(true, trueTemp));
            DefineTempStorage(trueTemp, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));
            _methodBodyIR.Instructions.Add(new LIRStoreScopeFieldByName(scopeName, hasPendingExceptionField, trueTemp));

            var falseTemp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRConstBoolean(false, falseTemp));
            DefineTempStorage(falseTemp, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));
            _methodBodyIR.Instructions.Add(new LIRStoreScopeFieldByName(scopeName, hasPendingReturnField, falseTemp));

            _methodBodyIR.Instructions.Add(new LIRBranch(finallyEntryLabel));
        }

        // --- Finally block ---
        _methodBodyIR.Instructions.Add(new LIRLabel(finallyEntryLabel));
        _asyncTryFinallyStack.Push(finallyContext with { IsInFinally = true });
        _asyncTryCatchStack.Push(new AsyncTryCatchContext(
            CatchStateId: exceptionInFinallyStateId,
            CatchLabelId: exceptionInFinallyLabel,
            PendingExceptionFieldName: pendingExceptionField));
        try
        {
            EmitProcessExitGuard();
            if (!TryLowerStatement(tryStmt.FinallyBody))
            {
                return false;
            }
        }
        finally
        {
            _asyncTryCatchStack.Pop();
            _asyncTryFinallyStack.Pop();
        }
        _methodBodyIR.Instructions.Add(new LIRBranch(finallyExitLabel));

        // --- Exception inside finally overrides prior completion ---
        _methodBodyIR.Instructions.Add(new LIRLabel(exceptionInFinallyLabel));
        {
            var trueTemp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRConstBoolean(true, trueTemp));
            DefineTempStorage(trueTemp, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));
            _methodBodyIR.Instructions.Add(new LIRStoreScopeFieldByName(scopeName, hasPendingExceptionField, trueTemp));

            var falseTemp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRConstBoolean(false, falseTemp));
            DefineTempStorage(falseTemp, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));
            _methodBodyIR.Instructions.Add(new LIRStoreScopeFieldByName(scopeName, hasPendingReturnField, falseTemp));

            _methodBodyIR.Instructions.Add(new LIRBranch(finallyExitLabel));
        }

        // --- After finally: dispatch based on completion ---
        _methodBodyIR.Instructions.Add(new LIRLabel(finallyExitLabel));

        var checkReturnLabel = CreateLabel();
        {
            var hasExTemp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRLoadScopeFieldByName(scopeName, hasPendingExceptionField, hasExTemp));
            DefineTempStorage(hasExTemp, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));
            SetTempVariableSlot(hasExTemp, CreateAnonymousVariableSlot("$finally_hasEx", new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool))));

            _methodBodyIR.Instructions.Add(new LIRBranchIfFalse(hasExTemp, checkReturnLabel));

            var exTemp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRLoadScopeFieldByName(scopeName, pendingExceptionField, exTemp));
            DefineTempStorage(exTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));

            if (_asyncTryCatchStack.Count > 0)
            {
                var outer = _asyncTryCatchStack.Peek();
                _methodBodyIR.Instructions.Add(new LIRStoreScopeFieldByName(scopeName, outer.PendingExceptionFieldName, exTemp));
                _methodBodyIR.Instructions.Add(new LIRBranch(outer.CatchLabelId));
            }
            else
            {
                _methodBodyIR.Instructions.Add(new LIRAsyncReject(exTemp));
            }
        }

        _methodBodyIR.Instructions.Add(new LIRLabel(checkReturnLabel));
        {
            var hasReturnTemp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRLoadScopeFieldByName(scopeName, hasPendingReturnField, hasReturnTemp));
            DefineTempStorage(hasReturnTemp, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));
            SetTempVariableSlot(hasReturnTemp, CreateAnonymousVariableSlot("$finally_hasReturn", new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool))));

            var checkAbrupt = CreateLabel();
            _methodBodyIR.Instructions.Add(new LIRBranchIfFalse(hasReturnTemp, checkAbrupt));

            var retTemp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRLoadScopeFieldByName(scopeName, pendingReturnField, retTemp));
            DefineTempStorage(retTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            if (!EmitReturnCompletion(retTemp))
                return false;
            _methodBodyIR.Instructions.Add(new LIRLabel(checkAbrupt));
            foreach (var (targetLabel, target) in abruptTargets)
            {
                var id = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRConstNumber(target.Id, id));
                DefineTempStorage(id, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(double)));
                var matches = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRCompareNumberEqual(pendingAbruptTarget, id, matches));
                DefineTempStorage(matches, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));
                var next = CreateLabel();
                _methodBodyIR.Instructions.Add(new LIRBranchIfFalse(matches, next));
                if (!TryEmitAbruptThroughSyncFinally(targetLabel, target.MatchedAbsoluteIndex)
                    && !TryEmitAbruptThroughAsyncFinally(targetLabel, target.MatchedAbsoluteIndex))
                    _methodBodyIR.Instructions.Add(new LIRBranch(targetLabel));
                _methodBodyIR.Instructions.Add(new LIRLabel(next));
            }
        }

        _methodBodyIR.Instructions.Add(new LIRLabel(afterTryLabel));
        RestorePendingCompletions(savedCompletions);
        return true;
    }

}
