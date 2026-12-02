using Jroc.HIR;
using Jroc.Services;
using Jroc.Services.ScopesAbi;
using TwoPhase = Jroc.Services.TwoPhaseCompilation;
using Jroc.Utilities;
using Jroc.SymbolTables;
using System;

namespace Jroc.IR;

public sealed partial class HIRToLIRLowerer
{
    private bool TryLowerExpressionDiscardResult(HIRExpression expression)
    {
        if (NeedsSynchronousExpressionProtection)
        {
            return TryLowerExpression(expression, out _);
        }

        // Expression statements and for-loop update clauses do not consume the expression result.
        // Special-case update expressions so we can avoid materializing the postfix return value
        // (which otherwise becomes a dead box/pop sequence in the generated IL).
        if (expression is HIRUpdateExpression updateExpr)
        {
            return TryLowerUpdateExpression(updateExpr, out _, resultUsed: false);
        }

        if (expression is HIRAssignmentExpression assignmentExpr)
        {
            return TryLowerAssignmentExpression(assignmentExpr, out _, resultUsed: false);
        }

        if (expression is HIRSequenceExpression seqExpr)
        {
            for (int i = 0; i < seqExpr.Expressions.Count; i++)
            {
                if (!TryLowerExpressionDiscardResult(seqExpr.Expressions[i]))
                {
                    return false;
                }
            }
            return true;
        }

        if (expression is HIRUnaryExpression
            {
                Operator: Acornima.Operator.UnaryPlus
            } unaryPlus)
        {
            if (!TryLowerExpression(unaryPlus.Argument, out var argument))
            {
                return false;
            }

            _methodBodyIR.Instructions.Add(new LIRConvertToNumberDiscard(argument));
            return true;
        }

        if (expression is HIRCallExpression
            {
                Callee: HIRVariableExpression { Name: { Name: "Number" } numberSymbol }
            } numberCall
            && CanUseOriginalGlobalBinding(numberSymbol))
        {
            if (!TryEvaluateCallArguments(numberCall.Arguments, 1, out var args))
            {
                return false;
            }

            if (args.Count > 0)
            {
                _methodBodyIR.Instructions.Add(new LIRConvertToNumberDiscard(args[0]));
            }

            return true;
        }

        if (expression is HIRCallExpression
            {
                Callee: HIRVariableExpression { Name: { Name: "String" } stringSymbol }
            } stringCall
            && CanUseOriginalGlobalBinding(stringSymbol))
        {
            if (!TryEvaluateCallArguments(stringCall.Arguments, 1, out var args))
            {
                return false;
            }

            if (args.Count > 0)
            {
                _methodBodyIR.Instructions.Add(new LIRConvertToStringDiscard(args[0]));
            }

            return true;
        }

        if (expression is HIRCallExpression
            {
                Callee: HIRVariableExpression { Name: { Name: "Symbol" } symbolSymbol }
            } symbolCall
            && CanUseOriginalGlobalBinding(symbolSymbol))
        {
            if (!TryEvaluateCallArguments(symbolCall.Arguments, 1, out var args))
            {
                return false;
            }

            _methodBodyIR.Instructions.Add(new LIRCallIntrinsicStaticVoid(
                "Symbol",
                "Call",
                args.Count == 0 ? Array.Empty<TempVariable>() : new[] { args[0] }));
            return true;
        }

        return TryLowerExpression(expression, out _);
    }

    private bool TryLowerExpression(HIRExpression expression, out TempVariable resultTempVar)
    {
        resultTempVar = default;

        if (NeedsSynchronousExpressionProtection)
        {
            var start = _methodBodyIR.Instructions.Count;
            _generatorExpressionProtectionDepth++;
            try
            {
                if (!TryLowerExpression(expression, out resultTempVar))
                {
                    return false;
                }
            }
            finally
            {
                _generatorExpressionProtectionDepth--;
            }
            ProtectGeneratorExpression(start);
            return true;
        }

        switch (expression)
        {
            case HIRPreparedDynamicFunctionExpression preparedFunction:
                return TryLowerPreparedDynamicFunction(preparedFunction, out resultTempVar);

            case HIRSequenceExpression seqExpr:
                {
                    if (seqExpr.Expressions.Count == 0)
                    {
                        return false;
                    }

                    // Evaluate each expression left-to-right; the sequence's value is the last.
                    for (int i = 0; i < seqExpr.Expressions.Count - 1; i++)
                    {
                        if (!TryLowerExpressionDiscardResult(seqExpr.Expressions[i]))
                        {
                            return false;
                        }
                    }

                    return TryLowerExpression(seqExpr.Expressions[seqExpr.Expressions.Count - 1], out resultTempVar);
                }

            case HIRChainExpression chainExpression:
                return TryLowerChainExpression(chainExpression, out resultTempVar);

            case HIROptionalPropertyAccessExpression optionalPropAccessExpr:
                return TryLowerOptionalPropertyAccessExpression(optionalPropAccessExpr, out resultTempVar);

            case HIROptionalIndexAccessExpression optionalIndexAccessExpr:
                return TryLowerOptionalIndexAccessExpression(optionalIndexAccessExpr, out resultTempVar);

            case HIROptionalCallExpression optionalCallExpr:
                return TryLowerOptionalCallExpression(optionalCallExpr, out resultTempVar);

            case HIRAwaitExpression awaitExpr:
                return TryLowerAwaitExpression(awaitExpr, out resultTempVar);

            case HIRYieldExpression yieldExpr:
                return TryLowerYieldExpression(yieldExpr, out resultTempVar);

            case HIRScopesArrayExpression:
                // Only currently emitted for constructors that receive a scopes argument.
                if (_callableKind != CallableKind.Constructor)
                {
                    return false;
                }
                resultTempVar = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRLoadScopesArgument(resultTempVar));
                DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object[])));
                return true;

            case HIRThisExpression thisExpr:
                // PL3.5: ThisExpression.
                if (thisExpr.StaticClassRegistryName != null)
                {
                    if (_classInitializationOwnerTempsByRegistryName.TryGetValue(
                            thisExpr.StaticClassRegistryName,
                            out resultTempVar))
                    {
                        return true;
                    }
                    resultTempVar = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRGetUserClassType(thisExpr.StaticClassRegistryName, resultTempVar));
                    DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(Type)));
                    return true;
                }

                if (_callableKind == CallableKind.ClassStaticInitializer
                    && TryGetEnclosingClassRegistryName(out var staticInitializerClass)
                    && staticInitializerClass != null)
                {
                    resultTempVar = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRGetUserClassType(staticInitializerClass, resultTempVar));
                    DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(Type)));
                    return true;
                }

                if (IsNativeEsModuleMain)
                {
                    resultTempVar = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRConstUndefined(resultTempVar));
                    DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                    return true;
                }

                // Only supported for instance callables where IL arg0 is the receiver.
                if (_callableKind is not CallableKind.ClassMethod
                    and not CallableKind.ClassStaticMethod
                    and not CallableKind.Constructor
                    and not CallableKind.Function
                    and not CallableKind.ModuleMain)
                {
                    return false;
                }

                // Derived class constructors must call super() before accessing `this`.
                if (_callableKind == CallableKind.Constructor && _isDerivedConstructor && !_superConstructorCalled)
                {
                    var errTemp = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRNewBuiltInError("ReferenceError", Message: null, errTemp));
                    DefineTempStorage(errTemp, GetBuiltInErrorStorage("ReferenceError"));
                    _methodBodyIR.Instructions.Add(new LIRThrow(errTemp));

                    resultTempVar = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRConstUndefined(resultTempVar));
                    DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                    return true;
                }

                resultTempVar = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRLoadThis(resultTempVar));
                DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                if (_isLexicallyEnclosedByDerivedConstructor)
                {
                    // Resolving a derived lexical binding can throw even when its value is unused.
                    var resolvedThis = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                        nameof(JavaScriptRuntime.RuntimeServices.ResolveLexicalThis),
                        new[] { resultTempVar },
                        resolvedThis));
                    DefineTempStorage(resolvedThis, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                    resultTempVar = resolvedThis;
                }
                return true;

            case HIRNewTargetExpression:
                if (_callableKind == CallableKind.ClassMethod)
                {
                    resultTempVar = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRConstUndefined(resultTempVar));
                    DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                    return true;
                }
                if (_callableKind == CallableKind.Constructor && _isDerivedConstructor)
                {
                    resultTempVar = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                        MethodName: nameof(JavaScriptRuntime.RuntimeServices.GetCurrentNewTarget),
                        Arguments: Array.Empty<TempVariable>(),
                        Result: resultTempVar));
                    DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                    return true;
                }

                if (_callableKind == CallableKind.Constructor)
                {
                    var thisTemp = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRLoadThis(thisTemp));
                    DefineTempStorage(thisTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));

                    resultTempVar = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                        MethodName: nameof(JavaScriptRuntime.RuntimeServices.GetCurrentNewTargetOrReceiverType),
                        Arguments: [EnsureObject(thisTemp)],
                        Result: resultTempVar));
                    DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                    return true;
                }

                resultTempVar = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRLoadNewTarget(resultTempVar));
                DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                return true;

            case HIRImportMetaExpression:
                {
                    if (!TryLowerCurrentModuleId(out var moduleIdTemp)
                        || !TryLowerCurrentModulePath(out var modulePathTemp))
                    {
                        return false;
                    }

                    resultTempVar = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                        MethodName: nameof(JavaScriptRuntime.RuntimeServices.GetImportMeta),
                        Arguments: new[] { moduleIdTemp, modulePathTemp },
                        Result: resultTempVar));
                    DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                    return true;
                }

            case HIRSuperExpression:
                // `super` is only meaningful as the callee of a call expression (super(...))
                // or as the receiver in property access (super.m).
                return false;

            case HIRLiteralExpression literal:
                // All literals allocate a new SSA value.
                resultTempVar = CreateTempVariable();
                switch (literal.Kind)
                {
                    case JavascriptType.String:
                        _methodBodyIR.Instructions.Add(new LIRConstString((string)literal.Value!, resultTempVar));
                        this.DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(string)));
                        return true;

                    case JavascriptType.Number:
                        double value = 0;
                        if (literal.Value != null)
                        {
                            value = (double)literal.Value;
                        }

                        _methodBodyIR.Instructions.Add(new LIRConstNumber(value, resultTempVar));
                        this.DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(double)));
                        return true;

                    case JavascriptType.Boolean:
                        bool boolValue = literal.Value != null && (bool)literal.Value;
                        _methodBodyIR.Instructions.Add(new LIRConstBoolean(boolValue, resultTempVar));
                        this.DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));
                        return true;

                    case JavascriptType.Null:
                        // JavaScript 'null' literal - raw value, boxing added by EnsureObject when needed
                        _methodBodyIR.Instructions.Add(new LIRConstNull(resultTempVar));
                        this.DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(JavaScriptRuntime.JsNull)));
                        return true;

                    case JavascriptType.Undefined:
                        // JavaScript 'undefined' - represented as CLR null
                        _methodBodyIR.Instructions.Add(new LIRConstUndefined(resultTempVar));
                        this.DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                        return true;

                    default:
                        // Unsupported literal type
                        return false;
                }

            case HIRBinaryExpression binaryExpr:
                return TryLowerBinaryExpression(binaryExpr, out resultTempVar);

            case HIRConditionalExpression conditionalExpr:
                return TryLowerConditionalExpression(conditionalExpr, out resultTempVar);

            case HIRCallExpression callExpr:
                if (!TryLowerCallExpression(callExpr, out resultTempVar))
                {
                    if (callExpr.Callee is HIRPropertyAccessExpression pa)
                    {
                        var recv = pa.Object;
                        var recvDesc = recv switch
                        {
                            HIRVariableExpression ve => $"{ve.Name.Name} ({ve.Name.Kind})",
                            _ => recv.GetType().Name
                        };
                        IRPipelineMetrics.RecordFailureIfUnset($"HIR->LIR: failed lowering CallExpression (property '{pa.PropertyName}' on {recvDesc})");
                    }
                    else
                    {
                        IRPipelineMetrics.RecordFailureIfUnset($"HIR->LIR: failed lowering CallExpression (callee={callExpr.Callee.GetType().Name})");
                    }
                    return false;
                }
                return true;

            case HIRImportExpression importExpr:
                if (!TryLowerImportExpression(importExpr, out resultTempVar))
                {
                    IRPipelineMetrics.RecordFailureIfUnset($"HIR->LIR: failed lowering ImportExpression");
                    return false;
                }
                return true;

            case HIRNewExpression newExpr:
                if (!TryLowerNewExpression(newExpr, out resultTempVar))
                {
                    IRPipelineMetrics.RecordFailureIfUnset($"HIR->LIR: failed lowering NewExpression (callee={newExpr.Callee.GetType().Name})");
                    return false;
                }
                return true;

            case HIRUnaryExpression unaryExpr:
                return TryLowerUnaryExpression(unaryExpr, out resultTempVar);

            case HIRUpdateExpression updateExpr:
                return TryLowerUpdateExpression(updateExpr, out resultTempVar);

            case HIRTaggedTemplateExpression taggedTemplateExpr:
                if (!TryLowerTaggedTemplateExpression(taggedTemplateExpr, out resultTempVar))
                {
                    IRPipelineMetrics.RecordFailure("HIR->LIR: failed lowering TaggedTemplateExpression");
                    return false;
                }
                return true;

            case HIRTemplateLiteralExpression templateLiteral:
                if (!TryLowerTemplateLiteralExpression(templateLiteral, out resultTempVar))
                {
                    IRPipelineMetrics.RecordFailure("HIR->LIR: failed lowering TemplateLiteralExpression");
                    return false;
                }
                return true;

            case HIRAssignmentExpression assignExpr:
                return TryLowerAssignmentExpression(assignExpr, out resultTempVar);

            case HIRClassElementDecoratorsExpression elementDecorators:
                return TryLowerClassElementDecorators(elementDecorators, out resultTempVar);

            case HIRApplyClassElementDecoratorsExpression applyElementDecorators:
                if (!TryLowerExpression(new HIRUserClassTypeExpression(applyElementDecorators.RegistryClassName), out var decoratedOwner))
                {
                    resultTempVar = default;
                    return false;
                }
                resultTempVar = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                    nameof(JavaScriptRuntime.RuntimeServices.ApplyClassElementDecorators),
                    [EnsureObject(decoratedOwner)], resultTempVar, [typeof(object)]));
                DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                return true;

            case HIRClassNameTDZExpression classNameTdz:
                var classNameTdzTemp = CreateStringConstant(classNameTdz.Name);
                resultTempVar = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                    nameof(JavaScriptRuntime.RuntimeServices.ThrowClassNameTDZ),
                    [classNameTdzTemp], resultTempVar, [typeof(string)]));
                DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                return true;

            case HIRThrowTypeErrorExpression throwTypeErrorExpr:
                _methodBodyIR.Instructions.Add(new LIRThrowNewTypeError(throwTypeErrorExpr.Message));
                resultTempVar = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRConstUndefined(resultTempVar));
                DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                return true;

            case HIRInvalidCallTargetExpression invalidTarget:
                resultTempVar = default;
                return TryLowerExpression(invalidTarget.Call, out _)
                    && TryEmitThrownBuiltInError("ReferenceError", "Invalid assignment target", out resultTempVar);

            case HIRPropertyAssignmentExpression propAssignExpr:
                return TryLowerPropertyAssignmentExpression(propAssignExpr, out resultTempVar);

            case HIRIndexAssignmentExpression indexAssignExpr:
                return TryLowerIndexAssignmentExpression(indexAssignExpr, out resultTempVar);

            case HIRDestructuringAssignmentExpression destructAssignExpr:
                return TryLowerDestructuringAssignmentExpression(destructAssignExpr, out resultTempVar);

            case HIRArrayExpression arrayExpr:
                if (!TryLowerArrayExpression(arrayExpr, out resultTempVar))
                {
                    IRPipelineMetrics.RecordFailure("HIR->LIR: failed lowering ArrayExpression");
                    return false;
                }
                return true;

            case HIRObjectExpression objectExpr:
                return TryLowerObjectExpression(objectExpr, out resultTempVar);

            case HIRRefreshClassConstructorDescriptorsExpression refreshClass:
                if (!TryLowerExpression(refreshClass.Constructor, out var constructorToRefresh))
                {
                    return false;
                }

                resultTempVar = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                    nameof(JavaScriptRuntime.RuntimeServices.RefreshClassConstructorDescriptors),
                    [EnsureObject(constructorToRefresh)],
                    resultTempVar));
                DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                return true;

            case HIRPropertyAccessExpression propAccessExpr:
                if (!TryLowerPropertyAccessExpression(propAccessExpr, out resultTempVar))
                {
                    IRPipelineMetrics.RecordFailure($"HIR->LIR: failed lowering PropertyAccessExpression (property='{propAccessExpr.PropertyName}')");
                    return false;
                }
                return true;

            case HIRLoadUserClassInstanceFieldExpression loadUserField:
                resultTempVar = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRLoadUserClassInstanceField(
                    loadUserField.RegistryClassName,
                    loadUserField.FieldName,
                    loadUserField.IsPrivateField,
                    resultTempVar));
                var stableFieldType = TryGetStableThisFieldClrType(loadUserField.FieldName);
                DefineTempStorage(resultTempVar, GetPreferredFieldReadStorage(stableFieldType));
                return true;

            case HIRPrivateBrandCheckExpression privateBrandCheck:
                if (!TryLowerExpression(privateBrandCheck.Value, out var privateBrandTarget))
                {
                    return false;
                }

                resultTempVar = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRPrivateBrandCheck(
                    privateBrandCheck.RegistryClassName,
                    EnsureObject(privateBrandTarget),
                    resultTempVar));
                DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));
                return true;

            case HIRLoadPrivateReceiverFieldExpression privateReceiverLoad:
                if (!TryLowerExpression(privateReceiverLoad.Receiver, out var privateLoadReceiver))
                {
                    return false;
                }
                return TryLowerPrivateReceiverField(privateReceiverLoad, privateLoadReceiver, out resultTempVar);

            case HIRStorePrivateReceiverFieldExpression privateReceiverStore:
                if (!TryLowerExpression(privateReceiverStore.Receiver, out var privateStoreReceiver)
                    || !TryLowerExpression(privateReceiverStore.Value, out var privateStoreValue))
                {
                    return false;
                }

                if (UsesInstancePrivateField(privateReceiverStore.RegistryClassName, privateReceiverStore.FieldName))
                {
                    resultTempVar = EmitPrivateFieldOperation(
                        nameof(JavaScriptRuntime.RuntimeServices.SetClassPrivateField),
                        privateReceiverStore.RegistryClassName, privateReceiverStore.FieldName,
                        privateStoreReceiver, privateStoreValue);
                    return true;
                }
                _methodBodyIR.Instructions.Add(new LIRStorePrivateReceiverField(
                    privateReceiverStore.RegistryClassName,
                    privateReceiverStore.FieldName,
                    EnsureObject(privateStoreReceiver),
                    privateStoreValue));
                resultTempVar = privateStoreValue;
                return true;

            case HIRPrivateReadModifyWriteExpression privateLogicalAssignment:
                if (!TryLowerExpression(
                        privateLogicalAssignment.Receiver,
                        out var privateReceiver))
                {
                    return false;
                }

                privateReceiver = EnsureObject(privateReceiver);
                var privateOwnerType = CreateTempVariable();
                _methodBodyIR.Instructions.Add(
                    new LIRGetUserClassType(
                        privateLogicalAssignment.RegistryClassName,
                        privateOwnerType));
                DefineTempStorage(
                    privateOwnerType,
                    new ValueStorage(
                        ValueStorageKind.Reference,
                        typeof(Type)));

                TempVariable privateCurrentValue;
                if (privateLogicalAssignment.GetterMethodName
                    is { } getterMethodName)
                {
                    var getterName = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(
                        new LIRConstString(
                            getterMethodName,
                            getterName));
                    DefineTempStorage(
                        getterName,
                        new ValueStorage(
                            ValueStorageKind.Reference,
                            typeof(string)));

                    var getterArguments = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(
                        new LIRBuildArray(
                            Array.Empty<TempVariable>(),
                            getterArguments));
                    DefineTempStorage(
                        getterArguments,
                        new ValueStorage(
                            ValueStorageKind.Reference,
                            typeof(object[])));

                    privateCurrentValue = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(
                        new LIRCallRuntimeServicesStatic(
                            nameof(JavaScriptRuntime.RuntimeServices.CallDirectClassPrivateMethod),
                            new[]
                            {
                                privateReceiver,
                                privateOwnerType,
                                getterName,
                                getterArguments
                            },
                            privateCurrentValue,
                            new[]
                            {
                                typeof(object),
                                typeof(Type),
                                typeof(string),
                                typeof(object[])
                            }));
                    DefineTempStorage(
                        privateCurrentValue,
                        new ValueStorage(
                            ValueStorageKind.Reference,
                            typeof(object)));
                }
                else if (privateLogicalAssignment.MethodName
                    is { } methodName)
                {
                    var methodPropertyName = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(
                        new LIRConstString(
                            methodName,
                            methodPropertyName));
                    DefineTempStorage(
                        methodPropertyName,
                        new ValueStorage(
                            ValueStorageKind.Reference,
                            typeof(string)));

                    privateCurrentValue = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(
                        new LIRCallRuntimeServicesStatic(
                            nameof(JavaScriptRuntime.RuntimeServices.GetDirectClassPrivateMethodValue),
                            new[]
                            {
                                privateReceiver,
                                privateOwnerType,
                                methodPropertyName
                            },
                            privateCurrentValue,
                            new[]
                            {
                                typeof(object),
                                typeof(Type),
                                typeof(string)
                            }));
                    DefineTempStorage(
                        privateCurrentValue,
                        new ValueStorage(
                            ValueStorageKind.Reference,
                            typeof(object)));
                }
                else if (privateLogicalAssignment.HasAccessor)
                {
                    var validatedReceiver = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(
                        new LIRCallRuntimeServicesStatic(
                            nameof(JavaScriptRuntime.RuntimeServices.ValidateDirectClassPrivateMethodReceiver),
                            new[]
                            {
                                privateReceiver,
                                privateOwnerType
                            },
                            validatedReceiver,
                            new[]
                            {
                                typeof(object),
                                typeof(Type)
                            }));
                    DefineTempStorage(
                        validatedReceiver,
                        new ValueStorage(
                            ValueStorageKind.Reference,
                            typeof(object)));

                    privateCurrentValue = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(
                        new LIRConstUndefined(
                            privateCurrentValue));
                    DefineTempStorage(
                        privateCurrentValue,
                        new ValueStorage(
                            ValueStorageKind.Reference,
                            typeof(object)));
                }
                else if (privateLogicalAssignment.FieldName
                    is { } fieldName)
                {
                    if (UsesInstancePrivateField(privateLogicalAssignment.RegistryClassName, fieldName))
                    {
                        privateCurrentValue = EmitPrivateFieldOperation(
                            nameof(JavaScriptRuntime.RuntimeServices.GetClassPrivateField),
                            privateLogicalAssignment.RegistryClassName, fieldName, privateReceiver);
                    }
                    else
                    {
                        privateCurrentValue = CreateTempVariable();
                        _methodBodyIR.Instructions.Add(new LIRLoadPrivateReceiverField(
                            privateLogicalAssignment.RegistryClassName, fieldName,
                            privateReceiver, privateCurrentValue));
                        DefineTempStorage(privateCurrentValue, GetPreferredFieldReadStorage(
                            _classRegistry != null
                            && _classRegistry.TryGetPrivateFieldClrType(
                                privateLogicalAssignment.RegistryClassName, fieldName, out var privateFieldType)
                                ? privateFieldType : typeof(object)));
                    }
                }
                else
                {
                    return false;
                }

                var privateCurrentBoxed = EnsureObject(privateCurrentValue);
                var privateShortCircuitLabel = CreateLabel();
                var privateEndLabel = CreateLabel();
                var privateLogicalOperator = privateLogicalAssignment.Operator is
                    Acornima.Operator.LogicalAndAssignment
                    or Acornima.Operator.LogicalOrAssignment
                    or Acornima.Operator.NullishCoalescingAssignment;
                resultTempVar = CreateTempVariable();

                switch (privateLogicalAssignment.Operator)
                {
                    case Acornima.Operator.LogicalAndAssignment:
                    {
                        var isTruthy = CreateTempVariable();
                        _methodBodyIR.Instructions.Add(new LIRCallIsTruthy(privateCurrentBoxed, isTruthy));
                        DefineTempStorage(isTruthy, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));
                        _methodBodyIR.Instructions.Add(new LIRBranchIfFalse(isTruthy, privateShortCircuitLabel));
                        break;
                    }

                    case Acornima.Operator.LogicalOrAssignment:
                    {
                        var isTruthy = CreateTempVariable();
                        _methodBodyIR.Instructions.Add(new LIRCallIsTruthy(privateCurrentBoxed, isTruthy));
                        DefineTempStorage(isTruthy, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));
                        _methodBodyIR.Instructions.Add(new LIRBranchIfTrue(isTruthy, privateShortCircuitLabel));
                        break;
                    }

                    case Acornima.Operator.NullishCoalescingAssignment:
                    {
                        var isNullish = EmitIsNullish(privateCurrentBoxed);
                        _methodBodyIR.Instructions.Add(new LIRBranchIfFalse(isNullish, privateShortCircuitLabel));
                        break;
                    }

                    default:
                        break;
                }

                if (!TryLowerExpression(
                        privateLogicalAssignment.Value,
                        out var privateAssignedValue))
                {
                    return false;
                }
                privateAssignedValue = EnsureObject(privateAssignedValue);
                if (!privateLogicalOperator)
                {
                    if (!TryLowerCompoundOperation(
                            privateLogicalAssignment.Operator,
                            privateCurrentBoxed,
                            privateAssignedValue,
                            out privateAssignedValue))
                    {
                        return false;
                    }
                    privateAssignedValue = EnsureObject(privateAssignedValue);
                }

                if (privateLogicalAssignment.SetterMethodName
                    is { } setterMethodName)
                {
                    var setterName = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(
                        new LIRConstString(
                            setterMethodName,
                            setterName));
                    DefineTempStorage(
                        setterName,
                        new ValueStorage(
                            ValueStorageKind.Reference,
                            typeof(string)));

                    var setterArguments = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(
                        new LIRBuildArray(
                            new[] { privateAssignedValue },
                            setterArguments));
                    DefineTempStorage(
                        setterArguments,
                        new ValueStorage(
                            ValueStorageKind.Reference,
                            typeof(object[])));

                    var setterResult = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(
                        new LIRCallRuntimeServicesStatic(
                            nameof(JavaScriptRuntime.RuntimeServices.CallDirectClassPrivateMethod),
                            new[]
                            {
                                privateReceiver,
                                privateOwnerType,
                                setterName,
                                setterArguments
                            },
                            setterResult,
                            new[]
                            {
                                typeof(object),
                                typeof(Type),
                                typeof(string),
                                typeof(object[])
                            }));
                    DefineTempStorage(
                        setterResult,
                        new ValueStorage(
                            ValueStorageKind.Reference,
                            typeof(object)));
                }
                else if (privateLogicalAssignment.HasAccessor
                    || privateLogicalAssignment.MethodName != null)
                {
                    _methodBodyIR.Instructions.Add(new LIRThrowNewTypeError(
                        "Private member was defined without a setter"));
                }
                else if (privateLogicalAssignment.FieldName
                    is { } writableFieldName)
                {
                    if (UsesInstancePrivateField(privateLogicalAssignment.RegistryClassName, writableFieldName))
                    {
                        EmitPrivateFieldOperation(
                            nameof(JavaScriptRuntime.RuntimeServices.SetClassPrivateField),
                            privateLogicalAssignment.RegistryClassName, writableFieldName,
                            privateReceiver, privateAssignedValue);
                    }
                    else
                    {
                        _methodBodyIR.Instructions.Add(new LIRStorePrivateReceiverField(
                            privateLogicalAssignment.RegistryClassName, writableFieldName,
                            privateReceiver, privateAssignedValue));
                    }
                }
                else
                {
                    return false;
                }

                _methodBodyIR.Instructions.Add(
                    new LIRCopyTemp(
                        privateAssignedValue,
                        resultTempVar));
                if (privateLogicalOperator)
                {
                    _methodBodyIR.Instructions.Add(
                        new LIRBranch(privateEndLabel));

                    _methodBodyIR.Instructions.Add(new LIRLabel(privateShortCircuitLabel));
                    ClearNumericRefinementsAtLabel();
                    _methodBodyIR.Instructions.Add(
                        new LIRCopyTemp(privateCurrentBoxed, resultTempVar));
                    _methodBodyIR.Instructions.Add(new LIRLabel(privateEndLabel));
                    ClearNumericRefinementsAtLabel();
                }
                DefineTempStorage(
                    resultTempVar,
                    new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                return true;

            case HIRPrivateFieldAssignmentExpression privateFieldAssignExpr:
                if (!TryLowerExpression(privateFieldAssignExpr.Value, out var privateFieldValueTemp))
                {
                    return false;
                }

                privateFieldValueTemp = EnsureObject(privateFieldValueTemp);
                _methodBodyIR.Instructions.Add(new LIRStoreUserClassInstanceField(
                    privateFieldAssignExpr.RegistryClassName,
                    privateFieldAssignExpr.FieldName,
                    IsPrivateField: true,
                    privateFieldValueTemp));

                resultTempVar = privateFieldValueTemp;
                return true;

            case HIRPrivateAccessorAssignmentExpression privateAccessorAssignExpr:
                if (!TryLowerExpression(privateAccessorAssignExpr.Receiver, out var privateAccessorReceiver)
                    || !TryLowerExpression(privateAccessorAssignExpr.Value, out var privateAccessorValueTemp))
                {
                    return false;
                }

                if (!TryLowerPrivateAccessorStore(
                    privateAccessorAssignExpr.RegistryClassName,
                    privateAccessorAssignExpr.SetterMethodName,
                    privateAccessorReceiver,
                    privateAccessorValueTemp))
                {
                    return false;
                }

                resultTempVar = privateAccessorValueTemp;
                return true;

            case HIRIndexAccessExpression indexAccessExpr:
                return TryLowerIndexAccessExpression(indexAccessExpr, out resultTempVar);

            case HIRVariableExpression varExpr:
                // Look up the binding using the Symbol's BindingInfo directly
                // This correctly resolves shadowed variables to the right binding
                var binding = varExpr.Name.BindingInfo;

                // Live named imports re-read the source module property on every access.
                if (TryLowerNamedEsModuleImportRead(binding, out resultTempVar))
                {
                    return true;
                }

                if (binding.CallableMaterialization?.Kind
                    == CallableMaterializationKind.DirectOnly)
                {
                    throw new InvalidOperationException(
                        $"Direct-only callable binding '{binding.Name}' reached value lowering. "
                        + "Callable-use analysis must materialize every non-call read.");
                }
                var activeWithBindingProbe = EmitWithBindingProbe(binding.Name);

                if (binding.IsScriptGlobalBinding)
                {
                    if (activeWithBindingProbe is { } probe)
                    {
                        resultTempVar = EmitResolveActiveWithGlobalBinding(probe);
                        return true;
                    }
                    var name = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRConstString(binding.Name, name));
                    DefineTempStorage(name, new ValueStorage(ValueStorageKind.Reference, typeof(string)));
                    resultTempVar = CreateTempVariable();
                    if (MayUseBoundWithEnvironmentForIdentifier(binding))
                    {
                        resultTempVar = EmitResolveBoundWithGlobalValue(name);
                    }
                    else
                    {
                        _methodBodyIR.Instructions.Add(new LIRCallIntrinsicStatic(
                            nameof(JavaScriptRuntime.ObjectRuntime),
                            nameof(JavaScriptRuntime.ObjectRuntime.GetGlobalBindingValue),
                            new[] { name }, resultTempVar));
                    }
                    DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                    return true;
                }

                if (TryEmitCompileTimeConstant(binding, out resultTempVar))
                {
                    resultTempVar = EmitResolveWithBindingOrDefault(binding, resultTempVar);
                    resultTempVar = EmitResolveActiveWithBindingOrDefault(
                        activeWithBindingProbe,
                        resultTempVar);
                    return true;
                }

                // Preserve initialized constructor objects before considering lazy class metadata.
                if (TryGetClassSemantics(
                        binding,
                        out var classScope,
                        out var classSemantics))
                {
                    // Prefer the already-initialized binding value so class identity is stable across
                    // constructor/method/accessor reads. During evaluation-before-initialization, the
                    // scope-field load will still surface the TDZ sentinel as the correct runtime error.
                    if (_variableMap.TryGetValue(binding, out resultTempVar))
                    {
                        resultTempVar = EmitResolveActiveWithBindingOrDefault(
                            activeWithBindingProbe,
                            resultTempVar);
                        return true;
                    }

                    if (TryLoadVariable(binding, out resultTempVar))
                    {
                        resultTempVar = EmitResolveActiveWithBindingOrDefault(
                            activeWithBindingProbe,
                            resultTempVar);
                        return true;
                    }

                    var registryClassName = classSemantics.RegistryClassName;

                    if (_scope != null)
                    {
                        if (classScope != null && TryLowerClassConstructorObject(registryClassName, classScope, out resultTempVar))
                        {
                            resultTempVar = EmitResolveActiveWithBindingOrDefault(
                                activeWithBindingProbe,
                                resultTempVar);
                            return true;
                        }
                        // Fall through when constructor-object lowering fails (e.g. static method with no
                        // scopes access), emit a simple type token instead.
                    }

                    resultTempVar = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRGetUserClassType(registryClassName, resultTempVar));
                    DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(Type)));
                    resultTempVar = EmitResolveActiveWithBindingOrDefault(
                        activeWithBindingProbe,
                        resultTempVar);
                    return true;
                }

                ValueStorage GetPreferredBindingReadStorage(BindingInfo b)
                {
                    if (IsSafeInjectedCommonJsRequireBinding(b))
                    {
                        return new ValueStorage(
                            ValueStorageKind.Reference,
                            _preserveRawInjectedCommonJsRequireRead
                                ? typeof(global::JavaScriptRuntime.Modules.CommonJS.RequireDelegate)
                                : typeof(global::JavaScriptRuntime.BuiltinDelegateFunctionAdapter));
                    }

                    // var bindings can be observed as `undefined` before their initializer runs.
                    // Keep reads boxed to preserve that state shape across all control-flow paths.
                    if (b.Kind == BindingKind.Var
                        && !b.DeclaringScope.Parameters.Contains(b.Name)
                        && !b.CanUseUnboxedLocal)
                    {
                        return new ValueStorage(ValueStorageKind.Reference, typeof(object));
                    }

                    if (b.RequiresRuntimeTemporalDeadZoneChecks)
                    {
                        return new ValueStorage(ValueStorageKind.Reference, typeof(object));
                    }

                    // Propagate unboxed primitives for stable inferred types. This matches the current
                    // typed-scope-field support in TypeGenerator/VariableRegistry.
                    if (b.IsStableType)
                    {
                        if (b.ClrType == typeof(double))
                        {
                            return new ValueStorage(ValueStorageKind.UnboxedValue, typeof(double));
                        }
                        if (b.ClrType == typeof(bool))
                        {
                            return new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool));
                        }
                        if (b.ClrType == typeof(string) && CanUseStringLocalStorage(b))
                        {
                            return new ValueStorage(ValueStorageKind.Reference, typeof(string));
                        }
                        if (b.ClrType == typeof(JavaScriptRuntime.Array))
                        {
                            return new ValueStorage(ValueStorageKind.Reference, typeof(JavaScriptRuntime.Array));
                        }
                        if (b.ClrType != null && !b.ClrType.IsValueType)
                        {
                            return new ValueStorage(ValueStorageKind.Reference, b.ClrType);
                        }
                    }

                    return new ValueStorage(ValueStorageKind.Reference, typeof(object));
                }

                TempVariable EmitTemporalDeadZoneReferenceError(BindingInfo b)
                {
                    var messageTemp = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRConstString($"Cannot access '{b.Name}' before initialization", messageTemp));
                    DefineTempStorage(messageTemp, new ValueStorage(ValueStorageKind.Reference, typeof(string)));

                    var errorTemp = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRNewBuiltInError("ReferenceError", messageTemp, errorTemp));
                    DefineTempStorage(errorTemp, GetBuiltInErrorStorage("ReferenceError"));

                    _methodBodyIR.Instructions.Add(new LIRThrow(errorTemp));

                    var result = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRConstUndefined(result));
                    DefineTempStorage(result, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                    return result;
                }

                bool IsParameterTemporallyUninitialized(BindingInfo b)
                    => _scope?.HasParameterExpressions == true
                       && _currentDefaultParameterIndex is int defaultParameterIndex
                       && _parameterIndexMap.TryGetValue(b, out var referencedParameterIndex)
                       && referencedParameterIndex >= defaultParameterIndex;

                if (IsParameterTemporallyUninitialized(binding))
                {
                    resultTempVar = EmitTemporalDeadZoneReferenceError(binding);
                    return true;
                }

                if (_scope?.HasParameterExpressions == true
                    && _currentDefaultParameterIndex is int currentDefaultParameterIndex
                    && _parameterIndexMap.TryGetValue(binding, out var referencedParameterIndex)
                    && referencedParameterIndex < currentDefaultParameterIndex)
                {
                    resultTempVar = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRLoadParameter(referencedParameterIndex, resultTempVar));
                    DefineTempStorage(resultTempVar, GetPreferredBindingReadStorage(binding));
                    resultTempVar = EmitResolveActiveWithBindingOrDefault(
                        activeWithBindingProbe,
                        resultTempVar);
                    return true;
                }

                // Per-iteration environments: if this binding lives in an active materialized scope instance
                // (e.g., `for (let/const ...)` loop-head scope), load directly from that scope field.
                if (binding.Kind != BindingKind.Global
                    && TryGetActiveScopeFieldStorage(binding, out var activeScopeTemp, out var activeScopeId, out var activeFieldId))
                {
                    resultTempVar = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRLoadScopeField(activeScopeTemp, binding, activeFieldId, activeScopeId, resultTempVar));
                    DefineTempStorage(resultTempVar, GetPreferredBindingReadStorage(binding));
                    resultTempVar = EmitResolveActiveWithBindingOrDefault(
                        activeWithBindingProbe,
                        resultTempVar);
                    return true;
                }

                // Flow-sensitive numeric refinement: if this binding was previously proven to hold an
                // unboxed double (e.g. via an earlier Number(x) call or EnsureNumber coercion within
                // this basic block), return that temp directly to avoid a redundant ToNumber call.
                SyncNumericRefinementStateWithLabels();
                if (CanTrackNumericRefinement(binding) && _numericRefinements.TryGetValue(binding, out var numericRefined))
                {
                    resultTempVar = numericRefined;
                    resultTempVar = EmitResolveActiveWithBindingOrDefault(
                        activeWithBindingProbe,
                        resultTempVar);
                    return true;
                }
                
                // Check if this binding is stored in a scope field (captured variable)
                if (binding.Kind != BindingKind.Global && _environmentLayout != null)
                {
                    var storage = _environmentLayout.GetStorage(binding);
                    if (storage == null
                        && _scope != null
                        && binding.IsCaptured)
                    {
                        // Fallback: if the environment layout didn't include this binding (e.g., due to
                        // a BindingInfo identity mismatch or overly-conservative storage map), try to
                        // compute scope-field storage from the caller's scope chain.
                        //
                        // This is only valid for captured bindings that are stored as fields on their
                        // declaring scope type.
                        var declaringScope = binding.DeclaringScope;

                        if (declaringScope != null)
                        {
                            var declaringRegistryName = ScopeNaming.GetRegistryScopeName(declaringScope);
                            var scopeId = new ScopeId(declaringRegistryName);
                            var fieldId = new FieldId(declaringRegistryName, binding.Name);

                            if (!ReferenceEquals(declaringScope, _scope))
                            {
                                var parentIndex = _environmentLayout.ScopeChain.IndexOf(declaringRegistryName);
                                if (parentIndex < 0
                                    && declaringScope.Kind == ScopeKind.Global
                                    && _environmentLayout.Abi.ScopesSource is ScopesSource.Argument or ScopesSource.ThisField)
                                {
                                    parentIndex = 0;
                                }
                                if (parentIndex >= 0)
                                {
                                    storage = BindingStorage.ForParentScopeField(fieldId, scopeId, parentIndex);
                                }
                            }
                            else
                            {
                                storage = BindingStorage.ForLeafScopeField(fieldId, scopeId);
                            }
                        }
                    }
                    if (storage != null)
                    {
                        switch (storage.Kind)
                        {
                            case BindingStorageKind.IlArgument:
                                // Non-captured parameter - use LIRLoadParameter
                                if (storage.JsParameterIndex >= 0)
                                {
                                    resultTempVar = CreateTempVariable();
                                    _methodBodyIR.Instructions.Add(new LIRLoadParameter(storage.JsParameterIndex, resultTempVar));
                                    DefineTempStorage(
                                        resultTempVar,
                                        GetPreferredBindingReadStorage(binding));
                                    resultTempVar = EmitResolveActiveWithBindingOrDefault(
                                        activeWithBindingProbe,
                                        resultTempVar);
                                    return true;
                                }
                                break;

                            case BindingStorageKind.LeafScopeField:
                                // Captured variable in current scope - load from leaf scope field
                                if (!storage.Field.IsNil && !storage.DeclaringScope.IsNil)
                                {
                                    resultTempVar = CreateTempVariable();
                                    _methodBodyIR.Instructions.Add(new LIRLoadLeafScopeField(binding, storage.Field, storage.DeclaringScope, resultTempVar));
                                    DefineTempStorage(resultTempVar, GetPreferredBindingReadStorage(binding));
                                    resultTempVar = EmitResolveWithBindingOrDefault(binding, resultTempVar);
                                    resultTempVar = EmitResolveActiveWithBindingOrDefault(
                                        activeWithBindingProbe,
                                        resultTempVar);
                                    return true;
                                }
                                break;

                            case BindingStorageKind.ParentScopeField:
                                // Captured variable in parent scope - load from parent scope field
                                if (storage.ParentScopeIndex >= 0 && !storage.Field.IsNil && !storage.DeclaringScope.IsNil)
                                {
                                    resultTempVar = CreateTempVariable();
                                    var parentIndex = AdjustParentScopeFieldIndexForCurrentMethod(storage.ParentScopeIndex);
                                    _methodBodyIR.Instructions.Add(new LIRLoadParentScopeField(binding, storage.Field, storage.DeclaringScope, parentIndex, resultTempVar));
                                    DefineTempStorage(resultTempVar, GetPreferredBindingReadStorage(binding));
                                    resultTempVar = EmitResolveWithBindingOrDefault(binding, resultTempVar);
                                    resultTempVar = EmitResolveActiveWithBindingOrDefault(
                                        activeWithBindingProbe,
                                        resultTempVar);
                                    return true;
                                }
                                break;

                            case BindingStorageKind.IlLocal:
                                // Non-captured local - use SSA temp (fall through to default behavior)
                                break;
                        }
                    }
                }
                
                // Fallback: Check if this is a parameter (legacy behavior)
                if (_parameterIndexMap.TryGetValue(binding, out var paramIndex))
                {
                    resultTempVar = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRLoadParameter(paramIndex, resultTempVar));
                    DefineTempStorage(
                        resultTempVar,
                        GetPreferredBindingReadStorage(binding));
                    resultTempVar = EmitResolveActiveWithBindingOrDefault(
                        activeWithBindingProbe,
                        resultTempVar);
                    return true;
                }
                
                if (TryMaterializeStringBuilderAccumulator(binding, out resultTempVar)
                    || TryMaterializeDynamicConcatAccumulator(binding, out resultTempVar))
                {
                    resultTempVar = EmitResolveActiveWithBindingOrDefault(
                        activeWithBindingProbe,
                        resultTempVar);
                    return true;
                }

                if (!_variableMap.TryGetValue(binding, out resultTempVar))
                {
                    if (binding.RequiresTemporalDeadZoneChecks)
                    {
                        resultTempVar = EmitTemporalDeadZoneReferenceError(binding);
                        return true;
                    }

                    if (binding.Kind == BindingKind.Var && _environmentLayout != null)
                    {
                        var storage = _environmentLayout.GetStorage(binding);
                        if (storage != null)
                        {
                            if (storage.Kind == BindingStorageKind.LeafScopeField
                                && !storage.Field.IsNil
                                && !storage.DeclaringScope.IsNil)
                            {
                                resultTempVar = CreateTempVariable();
                                _methodBodyIR.Instructions.Add(new LIRLoadLeafScopeField(binding, storage.Field, storage.DeclaringScope, resultTempVar));
                                DefineTempStorage(resultTempVar, GetPreferredBindingReadStorage(binding));
                                resultTempVar = EmitResolveWithBindingOrDefault(binding, resultTempVar);
                                _variableMap[binding] = resultTempVar;
                                resultTempVar = EmitResolveActiveWithBindingOrDefault(
                                    activeWithBindingProbe,
                                    resultTempVar);
                                return true;
                            }

                            if (storage.Kind == BindingStorageKind.IlLocal)
                            {
                                resultTempVar = CreateTempVariable();
                                var defaultStorage = new ValueStorage(ValueStorageKind.Reference, typeof(object));
                                _methodBodyIR.Instructions.Insert(0, new LIRConstUndefined(resultTempVar));
                                DefineTempStorage(resultTempVar, defaultStorage);
                                var slot = GetOrCreateVariableSlot(binding, varExpr.Name.Name, defaultStorage);
                                SetTempVariableSlot(resultTempVar, slot);
                                _variableMap[binding] = resultTempVar;
                                resultTempVar = EmitResolveActiveWithBindingOrDefault(
                                    activeWithBindingProbe,
                                    resultTempVar);
                                return true;
                            }
                        }
                    }

                    // Global bindings are resolved through the runtime global object so user code can
                    // observe mutations like `globalThis.Object = fakeObject`.
                    if (varExpr.Name.Kind == BindingKind.Global
                        || binding.DeclaringScope?.Kind == ScopeKind.Global)
                    {
                        var globalName = varExpr.Name.Name;

                        if (activeWithBindingProbe is { } activeProbe)
                        {
                            resultTempVar =
                                EmitResolveActiveWithGlobalBinding(
                                    activeProbe);
                            return true;
                        }

                        var keyTemp = CreateTempVariable();
                        _methodBodyIR.Instructions.Add(new LIRConstString(globalName, keyTemp));
                        DefineTempStorage(keyTemp, new ValueStorage(ValueStorageKind.Reference, typeof(string)));

                        resultTempVar = CreateTempVariable();
                        if (_scope?.MayUseBoundWithObject == true)
                        {
                            resultTempVar = EmitResolveBoundWithGlobalValue(keyTemp);
                        }
                        else
                        {
                            _methodBodyIR.Instructions.Add(
                                new LIRCallIntrinsicStatic(
                                    nameof(JavaScriptRuntime.ObjectRuntime),
                                    nameof(JavaScriptRuntime.ObjectRuntime.GetGlobalBindingValue),
                                    new[] { EnsureObject(keyTemp) },
                                    resultTempVar));
                        }
                        DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                        resultTempVar = EmitResolveActiveWithBindingOrDefault(
                            activeWithBindingProbe,
                            resultTempVar);
                        return true;
                    }

                    // Function declarations are compiled separately and are not SSA-assigned in the HIR body.
                    // When a function declaration identifier is used as a value (e.g., returned or assigned),
                    // create a delegate and bind it to the appropriate scopes array.
                    if (varExpr.Name.BindingInfo.Kind == BindingKind.Function)
                    {
                        var callableId = varExpr.Name.BindingInfo.Callable;
                        if (callableId == null)
                        {
                            return false;
                        }

                        var scopesTemp = CreateTempVariable();
                        if (!TryBuildScopesArrayForCallee(varExpr.Name, scopesTemp))
                        {
                            return false;
                        }
                        DefineTempStorage(scopesTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object[])));

                        resultTempVar = CreateTempVariable();
                        var isAsync = callableId.Semantics.IsAsync;
                        var isAsyncGeneratorFunction =
                            callableId.Semantics.IsAsync
                            && callableId.Semantics.IsGenerator;

                        _methodBodyIR.Instructions.Add(new LIRCreateBoundFunctionExpression(
                            callableId,
                            scopesTemp,
                            resultTempVar,
                            IsAsyncGeneratorFunction: isAsyncGeneratorFunction,
                            IsAsync: isAsync));
                        DefineTempStorage(resultTempVar, GetMaterializedCallableStorage(callableId));

                        // Cache the function value so repeated reads of the identifier within the same
                        // method return the same object identity (required for `.prototype` mutations).
                        _variableMap[binding] = resultTempVar;
                        resultTempVar = EmitResolveActiveWithBindingOrDefault(
                            activeWithBindingProbe,
                            resultTempVar);
                        return true;
                    }

                    IRPipelineMetrics.RecordFailureIfUnset(
                        $"HIR->LIR: no storage for variable '{binding.Name}' (kind={binding.Kind}, captured={binding.IsCaptured}, hasEnv={_environmentLayout != null}, scope='{_scope?.GetQualifiedName() ?? "<null>"}')");
                    return false;
                }

                // Variable reads are SSA value lookups (no load instruction).
                resultTempVar = EmitResolveActiveWithBindingOrDefault(
                    activeWithBindingProbe,
                    resultTempVar);
                return true;

            case HIRArrowFunctionExpression arrowExpr:
                return TryLowerArrowFunctionExpression(arrowExpr, out resultTempVar);
            case HIRFunctionExpression funcExpr:
                return TryLowerFunctionExpression(funcExpr, out resultTempVar);
            case HIRInitializedUserClassTypeExpression initializedUserClassType:
                if (initializedUserClassType.Decorators.Count > 0)
                {
                    return TryLowerDecoratedClass(initializedUserClassType, out resultTempVar);
                }

                if (TryLowerNamedClassInitialization(initializedUserClassType, out resultTempVar))
                {
                    return true;
                }

                if (!string.IsNullOrWhiteSpace(_pendingAnonymousClassExpressionInferredName))
                {
                    var classTypeTemp = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRGetUserClassType(initializedUserClassType.RegistryClassName, classTypeTemp));
                    DefineTempStorage(classTypeTemp, new ValueStorage(ValueStorageKind.Reference, typeof(Type)));

                    var inferredNameTemp = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRConstString(_pendingAnonymousClassExpressionInferredName, inferredNameTemp));
                    DefineTempStorage(inferredNameTemp, new ValueStorage(ValueStorageKind.Reference, typeof(string)));

                    var namedClassTypeTemp = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                        MethodName: nameof(JavaScriptRuntime.RuntimeServices.SetClassConstructorInferredName),
                        Arguments: new[] { EnsureObject(classTypeTemp), EnsureObject(inferredNameTemp) },
                        Result: namedClassTypeTemp));
                    DefineTempStorage(namedClassTypeTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                    SetTempVariableSlot(
                        namedClassTypeTemp,
                        CreateAnonymousVariableSlot("$anon_class_type_with_inferred_name", new ValueStorage(ValueStorageKind.Reference, typeof(object))));
                }

                var className = _pendingAnonymousClassExpressionInferredName
                    ?? initializedUserClassType.ExplicitName
                    ?? (initializedUserClassType.IsClassExpression ? string.Empty : null);
                var hasInitialization = initializedUserClassType.InitializationStatements.Count > 0;
                if (initializedUserClassType.SuperClass != null || hasInitialization)
                {
                    if (!TryLowerClassConstructorObject(
                            initializedUserClassType.RegistryClassName,
                            initializedUserClassType.ClassScope,
                            out resultTempVar,
                            freshIdentity: true)
                        && !TryLowerFreshClassConstructorFallback(
                            initializedUserClassType.RegistryClassName,
                            initializedUserClassType.ClassScope,
                            out resultTempVar))
                    {
                        resultTempVar = CreateTempVariable();
                        _methodBodyIR.Instructions.Add(new LIRGetUserClassType(initializedUserClassType.RegistryClassName, resultTempVar));
                        DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(Type)));
                    }

                    if (!TryLinkClassConstructorToSuperClass(initializedUserClassType, ref resultTempVar))
                    {
                        resultTempVar = default;
                        return false;
                    }
                    if (className != null)
                    {
                        resultTempVar = EmitInitializedClassName(resultTempVar, className);
                    }
                    if (hasInitialization)
                    {
                        _classInitializationOwnerTempsByRegistryName[
                            initializedUserClassType.RegistryClassName] = resultTempVar;
                    }
                }

                try
                {
                    foreach (var initStatement in initializedUserClassType.InitializationStatements)
                    {
                        if (!TryLowerStatement(initStatement))
                        {
                            resultTempVar = default;
                            return false;
                        }
                    }
                }
                finally
                {
                    if (hasInitialization)
                    {
                        _classInitializationOwnerTempsByRegistryName.Remove(
                            initializedUserClassType.RegistryClassName);
                    }
                }

                if (initializedUserClassType.IsClassExpression
                    && initializedUserClassType.SuperClass != null)
                {
                    var refreshedConstructor = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                        nameof(JavaScriptRuntime.RuntimeServices.RefreshClassConstructorDescriptors),
                        [EnsureObject(resultTempVar)],
                        refreshedConstructor));
                    DefineTempStorage(refreshedConstructor, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                    resultTempVar = refreshedConstructor;
                }

                if (initializedUserClassType.SuperClass == null
                    && !hasInitialization
                    && !TryLowerClassConstructorObject(
                        initializedUserClassType.RegistryClassName,
                        initializedUserClassType.ClassScope,
                        out resultTempVar)
                    && !TryLowerFreshClassConstructorFallback(
                        initializedUserClassType.RegistryClassName,
                        initializedUserClassType.ClassScope,
                        out resultTempVar))
                {
                    resultTempVar = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRGetUserClassType(initializedUserClassType.RegistryClassName, resultTempVar));
                    DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(Type)));
                }

                if (className != null
                    && initializedUserClassType.SuperClass == null
                    && !hasInitialization)
                {
                    var inferredNameTemp = CreateStringConstant(className);
                    var namedClassConstructorTemp = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                        MethodName: nameof(JavaScriptRuntime.RuntimeServices.SetClassConstructorInferredName),
                        Arguments: new[] { EnsureObject(resultTempVar), EnsureObject(inferredNameTemp) },
                        Result: namedClassConstructorTemp));
                    DefineTempStorage(namedClassConstructorTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                    resultTempVar = namedClassConstructorTemp;
                }
                return true;
            case Jroc.HIR.HIRUserClassTypeExpression userClassType:
                if (_classInitializationOwnerTempsByRegistryName.TryGetValue(
                        userClassType.RegistryClassName,
                        out resultTempVar))
                {
                    return true;
                }
                resultTempVar = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRGetUserClassType(userClassType.RegistryClassName, resultTempVar));
                DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(Type)));
                return true;
            case HIRCaptureClassComputedFieldKeyExpression captureFieldKey:
                return TryLowerCaptureClassComputedFieldKey(captureFieldKey, out resultTempVar);
            case HIRClassComputedFieldKeyExpression fieldKey:
                return TryLowerClassComputedFieldKey(fieldKey, out resultTempVar);
            case HIRClassHeritageValidationExpression validateClassHeritage:
                return TryLowerClassHeritageValidationExpression(validateClassHeritage, out resultTempVar);
            case HIRDefineClassDataPropertyExpression defineClassDataProperty:
                return TryLowerDefineClassDataPropertyExpression(defineClassDataProperty, out resultTempVar);
            case HIRDefineClassAccessorPropertyExpression defineClassAccessorProperty:
                return TryLowerDefineClassAccessorPropertyExpression(defineClassAccessorProperty, out resultTempVar);
            case HIRDefineClassAccessorMethodPropertyExpression defineClassAccessorMethodProperty:
                return TryLowerDefineClassAccessorMethodPropertyExpression(defineClassAccessorMethodProperty, out resultTempVar);
            case HIRDefineClassMethodDataPropertiesExpression defineClassMethodDataProperties:
                return TryLowerDefineClassMethodDataPropertiesExpression(defineClassMethodDataProperties, out resultTempVar);
            // Handle different expression types here
            default:
                // Unsupported expression type
                IRPipelineMetrics.RecordFailure($"HIR->LIR: unsupported expression type {expression.GetType().Name}");
                return false;
        }
    }

    private TempVariable EmitInitializedClassName(TempVariable constructor, string name)
    {
        var nameTemp = CreateStringConstant(name);
        var result = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
            nameof(JavaScriptRuntime.RuntimeServices.SetClassConstructorInferredName),
            [EnsureObject(constructor), EnsureObject(nameTemp)],
            result));
        DefineTempStorage(result, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
        return result;
    }

    private bool TryLowerPrivateAccessorStore(
        string registryClassName,
        string setterMethodName,
        TempVariable receiver,
        TempVariable value)
    {
        var owner = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRGetUserClassType(registryClassName, owner));
        DefineTempStorage(owner, new ValueStorage(ValueStorageKind.Reference, typeof(Type)));
        var callee = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
            nameof(JavaScriptRuntime.RuntimeServices.GetCurrentCallee),
            Array.Empty<TempVariable>(), callee));
        DefineTempStorage(callee, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
        if (!TryLowerExpression(new HIRThisExpression(), out var lexicalThis))
        {
            return false;
        }

        var arguments = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRBuildArray([EnsureObject(value)], arguments));
        DefineTempStorage(arguments, new ValueStorage(ValueStorageKind.Reference, typeof(object[])));
        var result = CreateTempVariable();
        DefineTempStorage(result, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
        _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
            nameof(JavaScriptRuntime.RuntimeServices.CallDirectClassPrivateMethod),
            [EnsureObject(receiver), owner, CreateStringConstant(setterMethodName),
                arguments, callee, EnsureObject(lexicalThis)],
            result,
            [typeof(object), typeof(Type), typeof(string), typeof(object[]), typeof(object), typeof(object)]));
        return true;
    }

    private bool TryLowerPrivateReceiverField(
        HIRLoadPrivateReceiverFieldExpression access,
        TempVariable receiver,
        out TempVariable resultTempVar)
    {
        receiver = EnsureObject(receiver);
        if (access.GetterMethodName != null || access.MethodName != null || access.HasAccessor)
        {
            var ownerType = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRGetUserClassType(access.RegistryClassName, ownerType));
            DefineTempStorage(ownerType, new ValueStorage(ValueStorageKind.Reference, typeof(Type)));
            var activeCallee = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                nameof(JavaScriptRuntime.RuntimeServices.GetCurrentCallee), [], activeCallee));
            DefineTempStorage(activeCallee, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            if (!TryLowerExpression(new HIRThisExpression(), out var lexicalThis))
            {
                resultTempVar = default;
                return false;
            }

            var methodName = access.GetterMethodName ?? access.MethodName;
            if (methodName != null)
            {
                var methodNameTemp = CreateStringConstant(methodName);
                resultTempVar = CreateTempVariable();
                if (access.GetterMethodName != null)
                {
                    var arguments = CreateTempVariable();
                    _methodBodyIR.Instructions.Add(new LIRBuildArray([], arguments));
                    DefineTempStorage(arguments, new ValueStorage(ValueStorageKind.Reference, typeof(object[])));
                    _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                        nameof(JavaScriptRuntime.RuntimeServices.CallDirectClassPrivateMethod),
                        [receiver, ownerType, methodNameTemp, arguments, activeCallee, EnsureObject(lexicalThis)],
                        resultTempVar,
                        [typeof(object), typeof(Type), typeof(string), typeof(object[]), typeof(object), typeof(object)]));
                }
                else
                {
                    _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                        nameof(JavaScriptRuntime.RuntimeServices.GetDirectClassPrivateMethodValue),
                        [receiver, ownerType, methodNameTemp, activeCallee, EnsureObject(lexicalThis)],
                        resultTempVar,
                        [typeof(object), typeof(Type), typeof(string), typeof(object), typeof(object)]));
                }
            }
            else
            {
                var validatedReceiver = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                    nameof(JavaScriptRuntime.RuntimeServices.ValidateDirectClassPrivateMethodReceiver),
                    [receiver, ownerType, activeCallee, EnsureObject(lexicalThis)],
                    validatedReceiver,
                    [typeof(object), typeof(Type), typeof(object), typeof(object)]));
                DefineTempStorage(validatedReceiver, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                resultTempVar = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRThrowNewTypeError(
                    $"Private member '#{access.FieldName}' was defined without a getter"));
                _methodBodyIR.Instructions.Add(new LIRConstUndefined(resultTempVar));
            }
            DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            return true;
        }

        if (UsesInstancePrivateField(access.RegistryClassName, access.FieldName))
        {
            resultTempVar = EmitPrivateFieldOperation(
                nameof(JavaScriptRuntime.RuntimeServices.GetClassPrivateField),
                access.RegistryClassName, access.FieldName, receiver);
            return true;
        }
        resultTempVar = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRLoadPrivateReceiverField(
            access.RegistryClassName, access.FieldName, receiver, resultTempVar));
        DefineTempStorage(resultTempVar, GetPreferredFieldReadStorage(
            _classRegistry != null
            && _classRegistry.TryGetPrivateFieldClrType(access.RegistryClassName, access.FieldName, out var fieldType)
                ? fieldType
                : typeof(object)));
        return true;
    }

    private bool TryLowerNamedClassInitialization(HIRInitializedUserClassTypeExpression initializedUserClassType, out TempVariable resultTempVar)
    {
        resultTempVar = default;

        if (string.IsNullOrWhiteSpace(initializedUserClassType.ExplicitName)
            || !initializedUserClassType.ClassScope.Bindings.TryGetValue(
                initializedUserClassType.ExplicitName,
                out var classNameBinding))
        {
            return false;
        }

        var classNameBindingDeclarationIndex = -1;
        for (var index = 0; index < initializedUserClassType.InitializationStatements.Count; index++)
        {
            if (initializedUserClassType.InitializationStatements[index] is HIRVariableDeclaration variableDeclaration
                && ReferenceEquals(variableDeclaration.Name.BindingInfo, classNameBinding)
                && variableDeclaration.Initializer is HIRInitializedUserClassTypeExpression initializer
                && ReferenceEquals(initializer.ClassScope, initializedUserClassType.ClassScope)
                && initializer.InitializationStatements.Count == 0)
            {
                classNameBindingDeclarationIndex = index;
                break;
            }
        }

        if (classNameBindingDeclarationIndex < 0)
        {
            return false;
        }

        var classScopeName = ScopeNaming.GetRegistryScopeName(initializedUserClassType.ClassScope);
        var classScopeTemp = CreateTempVariable();
        DefineTempStorage(classScopeTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object), ScopeName: classScopeName));
        SetTempVariableSlot(classScopeTemp, CreateAnonymousVariableSlot($"$class_lexenv_{classScopeName}", new ValueStorage(ValueStorageKind.Reference, typeof(object), ScopeName: classScopeName)));
        _methodBodyIR.Instructions.Add(new LIRCreateScopeInstance(new ScopeId(classScopeName), classScopeTemp));

        var hadPreviousScope = _activeScopeTempsByScopeName.TryGetValue(classScopeName, out var previousScopeTemp);
        _activeScopeTempsByScopeName[classScopeName] = classScopeTemp;
        try
        {
            if (!string.IsNullOrWhiteSpace(_pendingAnonymousClassExpressionInferredName))
            {
                var classTypeTemp = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRGetUserClassType(initializedUserClassType.RegistryClassName, classTypeTemp));
                DefineTempStorage(classTypeTemp, new ValueStorage(ValueStorageKind.Reference, typeof(Type)));

                var inferredNameTemp = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRConstString(_pendingAnonymousClassExpressionInferredName, inferredNameTemp));
                DefineTempStorage(inferredNameTemp, new ValueStorage(ValueStorageKind.Reference, typeof(string)));

                var namedClassTypeTemp = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                    MethodName: nameof(JavaScriptRuntime.RuntimeServices.SetClassConstructorInferredName),
                    Arguments: new[] { EnsureObject(classTypeTemp), EnsureObject(inferredNameTemp) },
                    Result: namedClassTypeTemp));
                DefineTempStorage(namedClassTypeTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                SetTempVariableSlot(
                    namedClassTypeTemp,
                    CreateAnonymousVariableSlot("$anon_class_type_with_inferred_name", new ValueStorage(ValueStorageKind.Reference, typeof(object))));
            }

            if (!TryLowerClassConstructorObject(initializedUserClassType.RegistryClassName, initializedUserClassType.ClassScope, out var classConstructorValue, freshIdentity: true))
            {
                return false;
            }

            if (!TryLinkClassConstructorToSuperClass(initializedUserClassType, ref classConstructorValue))
            {
                return false;
            }
            _classInitializationOwnerTempsByRegistryName[
                initializedUserClassType.RegistryClassName] = classConstructorValue;

            if (!string.IsNullOrWhiteSpace(_pendingAnonymousClassExpressionInferredName))
            {
                var inferredNameTemp = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRConstString(_pendingAnonymousClassExpressionInferredName, inferredNameTemp));
                DefineTempStorage(inferredNameTemp, new ValueStorage(ValueStorageKind.Reference, typeof(string)));

                var namedClassConstructorTemp = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                    MethodName: nameof(JavaScriptRuntime.RuntimeServices.SetClassConstructorInferredName),
                    Arguments: new[] { EnsureObject(classConstructorValue), EnsureObject(inferredNameTemp) },
                    Result: namedClassConstructorTemp));
                DefineTempStorage(namedClassConstructorTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
                classConstructorValue = namedClassConstructorTemp;
            }

            for (var index = 0; index < initializedUserClassType.InitializationStatements.Count; index++)
            {
                if (index == classNameBindingDeclarationIndex)
                {
                    if (!TryStoreToBinding(classNameBinding, classConstructorValue, out _))
                    {
                        return false;
                    }

                    continue;
                }

                if (!TryLowerStatement(initializedUserClassType.InitializationStatements[index]))
                {
                    return false;
                }
            }

            resultTempVar = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                MethodName:
                    nameof(JavaScriptRuntime.RuntimeServices.RefreshClassConstructorDescriptors),
                Arguments: [EnsureObject(classConstructorValue)],
                Result: resultTempVar));
            DefineTempStorage(
                resultTempVar,
                new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            return true;
        }
        finally
        {
            _classInitializationOwnerTempsByRegistryName.Remove(
                initializedUserClassType.RegistryClassName);
            if (hadPreviousScope)
            {
                _activeScopeTempsByScopeName[classScopeName] = previousScopeTemp;
            }
            else
            {
                _activeScopeTempsByScopeName.Remove(classScopeName);
            }
        }
    }

    private bool TryLowerClassConstructorObject(string registryClassName, Scope classScope, out TempVariable resultTempVar, bool freshIdentity = false)
    {
        if (_classInitializationOwnerTempsByRegistryName.TryGetValue(registryClassName, out resultTempVar))
        {
            return true;
        }
        // Build scopes array first — if this fails, nothing has been emitted yet so the caller
        // can fall back to a simple LIRGetUserClassType without leaving orphaned IR instructions.
        // This happens in static CLR methods (property getters/setters) that have ScopesSource.None.
        var scopesTemp = CreateTempVariable();
        var allowEmptyOnUnmappedGlobal = !DoesClassNeedParentScopes(classScope);
        if (!TryBuildScopesArrayForClassConstructor(classScope, scopesTemp, allowEmptyOnUnmappedGlobal))
        {
            if (!_classMethodScopesTempsByRegistryName.Remove(
                    registryClassName,
                    out scopesTemp))
            {
                resultTempVar = default;
                return false;
            }
        }
        else
        {
            DefineTempStorage(scopesTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object[])));
        }

        var typeTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRGetUserClassType(registryClassName, typeTemp));
        DefineTempStorage(typeTemp, new ValueStorage(ValueStorageKind.Reference, typeof(Type)));

        if (!TryGetClassConstructorCallableId(classScope, out var callableId))
        {
            resultTempVar = default;
            return false;
        }

        // Look up the formal parameter count for Function.length semantics.
        var minParamCount = 0;
        if (_classRegistry != null
            && _classRegistry.TryGetConstructor(
                registryClassName,
                out _,
                out _,
                out var minP,
                out _))
        {
            minParamCount = minP;
        }

        resultTempVar = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCreateBoundFunctionExpression(
            CallableId: callableId,
            ScopesArray: scopesTemp,
            Result: resultTempVar,
            ClassConstructorType: typeTemp,
            ClassConstructorLength: minParamCount,
            IsFreshClassConstructor: freshIdentity || classScope.ClassSemantics?.IsExpression == true));
        DefineTempStorage(
            resultTempVar,
            GetMaterializedCallableStorage(callableId));
        if (freshIdentity || classScope.ClassSemantics?.IsExpression == true)
            AttachClassLexicalPrivateBrand(classScope, resultTempVar);

        return true;
    }

    private bool TryLowerFreshClassConstructorFallback(
        string registryClassName,
        Scope classScope,
        out TempVariable resultTempVar)
    {
        resultTempVar = default;
        if (classScope.ClassSemantics?.IsExpression != true
            || DoesClassNeedParentScopes(classScope))
        {
            return false;
        }

        var typeTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(
            new LIRGetUserClassType(registryClassName, typeTemp));
        DefineTempStorage(
            typeTemp,
            new ValueStorage(ValueStorageKind.Reference, typeof(Type)));

        var scopesTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
            MethodName: nameof(JavaScriptRuntime.RuntimeServices.GetEmptyScopes),
            Arguments: Array.Empty<TempVariable>(),
            Result: scopesTemp));
        DefineTempStorage(
            scopesTemp,
            new ValueStorage(ValueStorageKind.Reference, typeof(object[])));

        var parameterCount = 0;
        if (_classRegistry != null
            && _classRegistry.TryGetConstructor(
                registryClassName,
                out _,
                out _,
                out var minimumParameterCount,
                out _))
        {
            parameterCount = minimumParameterCount;
        }

        if (!TryGetClassConstructorCallableId(classScope, out var callableId))
        {
            return false;
        }

        resultTempVar = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCreateBoundFunctionExpression(
            CallableId: callableId,
            ScopesArray: scopesTemp,
            Result: resultTempVar,
            ClassConstructorType: typeTemp,
            ClassConstructorLength: parameterCount,
            IsFreshClassConstructor: true));
        DefineTempStorage(
            resultTempVar,
            GetMaterializedCallableStorage(callableId));
        AttachClassLexicalPrivateBrand(classScope, resultTempVar);
        return true;
    }

    private bool TryGetClassConstructorCallableId(
        Scope classScope,
        out TwoPhase.CallableId callableId)
    {
        callableId = null!;
        if (_callableRegistry == null)
        {
            return false;
        }

        callableId = classScope.ClassSemantics?.Constructor!;
        return callableId != null;
    }

    private bool TryLinkClassConstructorToSuperClass(
        HIRInitializedUserClassTypeExpression classExpression,
        ref TempVariable classConstructorTemp)
    {
        if (classExpression.SuperClass == null)
        {
            return true;
        }

        if (!TryLowerExpression(classExpression.SuperClass, out var superClassTemp))
        {
            return false;
        }

        var linkedConstructorTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
            MethodName: nameof(JavaScriptRuntime.RuntimeServices.SetClassConstructorPrototype),
            Arguments: new[] { EnsureObject(classConstructorTemp), EnsureObject(superClassTemp) },
            Result: linkedConstructorTemp));
        DefineTempStorage(linkedConstructorTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
        classConstructorTemp = linkedConstructorTemp;
        return true;
    }

    private bool TryLowerFunctionExpression(HIRFunctionExpression funcExpr, out TempVariable resultTempVar, TempVariable? homeObject = null)
    {
        TempVariable? privateBrand = null;
        if (funcExpr.PrivateOwnerRegistryClassName is { } ownerName)
        {
            var ownerType = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRGetUserClassType(ownerName, ownerType));
            DefineTempStorage(ownerType, new ValueStorage(ValueStorageKind.Reference, typeof(Type)));
            if (!TryLowerExpression(new HIRThisExpression(), out var lexicalThis))
            {
                resultTempVar = default;
                return false;
            }

            var callee = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                nameof(JavaScriptRuntime.RuntimeServices.GetCurrentCallee),
                Array.Empty<TempVariable>(),
                callee));
            DefineTempStorage(callee, new ValueStorage(ValueStorageKind.Reference, typeof(object)));

            privateBrand = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                nameof(JavaScriptRuntime.RuntimeServices.CaptureClassPrivateBrand),
                [ownerType, EnsureObject(lexicalThis), callee],
                privateBrand.Value,
                [typeof(Type), typeof(object), typeof(object)]));
            DefineTempStorage(privateBrand.Value, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
        }

        return TryLowerFunctionExpression(
            funcExpr,
            homeObject,
            privateBrand,
            functionName: null,
            out resultTempVar);
    }

    private bool TryLowerFunctionExpression(
        HIRFunctionExpression funcExpr,
        TempVariable? homeObject,
        TempVariable? privateBrand,
        string? functionName,
        out TempVariable resultTempVar)
    {
        resultTempVar = default;

        if (_scope == null)
        {
            return false;
        }

        // Scope is resolved during HIR construction (avoid keeping AST nodes in HIR).
        var funcScope = funcExpr.FunctionScope;

        // Build scopes[] to bind for closure semantics.
        var scopesTemp = CreateTempVariable();
        if (!TryBuildScopesArrayForClosureBinding(funcScope, scopesTemp))
        {
            return false;
        }
        DefineTempStorage(scopesTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object[])));

        resultTempVar = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCreateBoundFunctionExpression(
            CallableId: funcExpr.CallableId,
            ScopesArray: scopesTemp,
            Result: resultTempVar,
            IsAsyncGeneratorFunction: funcScope.IsAsync && funcScope.IsGenerator,
            IsAsync: funcScope.IsAsync,
            IsNonConstructible: funcExpr.IsNonConstructible,
            HomeObject: homeObject,
            PrivateBrand: privateBrand,
            FunctionName: functionName));
        DefineTempStorage(
            resultTempVar,
            GetMaterializedCallableStorage(funcExpr.CallableId));

        resultTempVar = EmitBindWithObjectIfNeeded(resultTempVar);

        return true;
    }

    private bool TryLowerArrowFunctionExpression(HIRArrowFunctionExpression arrowExpr, out TempVariable resultTempVar)
    {
        resultTempVar = default;

        if (_scope == null)
        {
            return false;
        }

        // Scope is resolved during HIR construction (avoid keeping AST nodes in HIR).
        var arrowScope = arrowExpr.FunctionScope;

        // Build scopes[] to bind for closure semantics.
        var scopesTemp = CreateTempVariable();
        if (!TryBuildScopesArrayForClosureBinding(arrowScope, scopesTemp))
        {
            return false;
        }
        DefineTempStorage(scopesTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object[])));

        TempVariable? lexicalThis = null;
        if (arrowExpr.CapturedThis != null)
        {
            if (!TryLowerExpression(arrowExpr.CapturedThis, out var capturedThis))
            {
                return false;
            }
            lexicalThis = EnsureObject(capturedThis);
        }

        TempVariable? homeObject = null;
        if (_callableKind == CallableKind.Constructor
            && (arrowExpr.CallableId.Semantics.UsesSuper || arrowExpr.CallableId.Semantics.NestedArrowUsesSuper)
            && !arrowExpr.RequiresLexicalSuperConstructorContext
            && TryGetEnclosingClassRegistryName(out var className)
            && className != null)
        {
            var owner = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRGetUserClassType(className, owner));
            DefineTempStorage(owner, new ValueStorage(ValueStorageKind.Reference, typeof(Type)));
            homeObject = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
                nameof(JavaScriptRuntime.RuntimeServices.GetConstructorHomeObject),
                [owner], homeObject.Value, [typeof(Type)]));
            DefineTempStorage(homeObject.Value, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
        }

        resultTempVar = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCreateBoundArrowFunction(
            CallableId: arrowExpr.CallableId,
            ScopesArray: scopesTemp,
            IsAsync: arrowScope.IsAsync,
            RequiresLexicalSuperConstructorContext: arrowExpr.RequiresLexicalSuperConstructorContext,
            Result: resultTempVar,
            LexicalThis: lexicalThis,
            HomeObject: homeObject));
        DefineTempStorage(resultTempVar, GetMaterializedCallableStorage(arrowExpr.CallableId));

        resultTempVar = EmitBindWithObjectIfNeeded(resultTempVar);
        return true;
    }

    private bool TryBuildScopesArrayForClosureBinding(Scope calleeScope, TempVariable resultTemp)
    {
        // Mirror the call-site logic: even when the callee doesn't reference parent variables,
        // preserve the ABI expectation that scopes[0] is the global scope when available.
        if (!calleeScope.ReferencesParentScopeVariables)
        {
            if (_scope == null)
            {
                _methodBodyIR.Instructions.Add(new LIRBuildScopesArray(Array.Empty<ScopeSlotSource>(), resultTemp));
                return true;
            }

            var root = _scope;
            while (root.Parent != null)
            {
                root = root.Parent;
            }
            var moduleName = root.Name;
            var globalSlot = new ScopeSlot(Index: 0, ScopeName: moduleName, ScopeId: new ScopeId(moduleName));
            if (!TryMapScopeSlotToSource(globalSlot, out var globalSlotSource))
            {
                // Some call sites (notably synchronous class methods/constructors) may not have
                // access to a global scope instance when no scopes parameter/_scopes field is present.
                // For callables that don't reference parent-scope variables, fall back to the ABI-compatible
                // empty scopes array (1-element null) rather than failing compilation.
                _methodBodyIR.Instructions.Add(new LIRBuildScopesArray(Array.Empty<ScopeSlotSource>(), resultTemp));
                return true;
            }

            _methodBodyIR.Instructions.Add(new LIRBuildScopesArray(new[] { globalSlotSource }, resultTemp));
            return true;
        }

        return TryBuildScopesArrayFromLayout(calleeScope, CallableKind.Function, resultTemp);
    }

    private bool TryLowerTemplateLiteralExpression(HIRTemplateLiteralExpression templateLiteral, out TempVariable resultTempVar)
    {
        resultTempVar = default;

        var quasis = templateLiteral.Quasis;
        var exprs = templateLiteral.Expressions;

        // Start with the first quasi (or empty string if missing).
        var current = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRConstString(quasis.Count > 0 ? quasis[0] ?? string.Empty : string.Empty, current));
        DefineTempStorage(current, new ValueStorage(ValueStorageKind.Reference, typeof(string)));

        for (int i = 0; i < exprs.Count; i++)
        {
            if (!TryLowerExpression(exprs[i], out var exprTemp))
            {
                return false;
            }

            // Interpolations are converted to string using JS semantics.
            var exprAsString = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRConvertToString(exprTemp, exprAsString));
            DefineTempStorage(exprAsString, new ValueStorage(ValueStorageKind.Reference, typeof(string)));

            var concat1 = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRConcatStrings(current, exprAsString, concat1));
            DefineTempStorage(concat1, new ValueStorage(ValueStorageKind.Reference, typeof(string)));
            current = concat1;

            // Append the tail quasi (if present). Missing quasis are treated as empty string.
            var tail = (i + 1) < quasis.Count ? quasis[i + 1] : string.Empty;
            if (!string.IsNullOrEmpty(tail))
            {
                var tailTemp = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRConstString(tail, tailTemp));
                DefineTempStorage(tailTemp, new ValueStorage(ValueStorageKind.Reference, typeof(string)));

                var concat2 = CreateTempVariable();
                _methodBodyIR.Instructions.Add(new LIRConcatStrings(current, tailTemp, concat2));
                DefineTempStorage(concat2, new ValueStorage(ValueStorageKind.Reference, typeof(string)));
                current = concat2;
            }
        }

        resultTempVar = current;
        DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(string)));
        return true;
    }

    private bool TryLowerTaggedTemplateExpression(HIRTaggedTemplateExpression taggedTemplate, out TempVariable resultTempVar)
    {
        resultTempVar = default;
        if (!TryLowerTaggedTemplateCall(taggedTemplate, out var tag, out var receiver, out var arguments))
        {
            return false;
        }

        resultTempVar = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
            nameof(JavaScriptRuntime.RuntimeServices.CallWithThis),
            [tag, receiver, arguments],
            resultTempVar,
            [typeof(object), typeof(object), typeof(object[])]));
        DefineTempStorage(resultTempVar, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
        return true;
    }

    private bool TryLowerTaggedTemplateCall(
        HIRTaggedTemplateExpression taggedTemplate,
        out TempVariable tag,
        out TempVariable tagReceiver,
        out TempVariable argsArrayTemp)
    {
        tag = default;
        argsArrayTemp = default;

        var template = taggedTemplate.Template;
        var quasis = template.Quasis;
        var rawQuasis = template.RawQuasis;
        var exprs = template.Expressions;

        // 1. Evaluate the tag expression
        if (!TryLowerCallReference(taggedTemplate.Tag, out var tagTemp, out tagReceiver))
        {
            return false;
        }

        // 2. Create the template object (cooked + raw strings)
        var scopeName = _scope?.GetQualifiedName() ?? "UnknownScope";
        var callSiteId = taggedTemplate.Location is { } location
            ? $"{scopeName}:TaggedTemplate_{location}"
            : $"{scopeName}:TaggedTemplate";
        
        // Create cooked strings array
        var cookedStringTemps = new List<TempVariable>();
        for (int i = 0; i < quasis.Count; i++)
        {
            var stringTemp = CreateTempVariable();
            if (quasis[i] is { } cooked)
            {
                _methodBodyIR.Instructions.Add(new LIRConstString(cooked, stringTemp));
                DefineTempStorage(stringTemp, new ValueStorage(ValueStorageKind.Reference, typeof(string)));
            }
            else
            {
                _methodBodyIR.Instructions.Add(new LIRConstUndefined(stringTemp));
                DefineTempStorage(stringTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object)));
            }
            cookedStringTemps.Add(stringTemp);
        }

        var cookedArrayTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRBuildArray(cookedStringTemps, cookedArrayTemp));
        DefineTempStorage(cookedArrayTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object[])));

        // Create raw strings array (rawQuasis has same length as quasis when present)
        var rawStringTemps = new List<TempVariable>();
        var rawArrayCount = quasis.Count;
        for (int i = 0; i < rawArrayCount; i++)
        {
            var rawString = rawQuasis?[i] ?? quasis[i] ?? string.Empty;
            var stringTemp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRConstString(rawString, stringTemp));
            DefineTempStorage(stringTemp, new ValueStorage(ValueStorageKind.Reference, typeof(string)));
            rawStringTemps.Add(stringTemp);
        }

        var rawArrayTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRBuildArray(rawStringTemps, rawArrayTemp));
        DefineTempStorage(rawArrayTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object[])));

        // Call RuntimeServices.CreateTemplateObject
        var callSiteIdTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRConstString(callSiteId, callSiteIdTemp));
        DefineTempStorage(callSiteIdTemp, new ValueStorage(ValueStorageKind.Reference, typeof(string)));

        var templateObjectTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRCallRuntimeServicesStatic(
            nameof(JavaScriptRuntime.RuntimeServices.CreateTemplateObject),
            new[] { callSiteIdTemp, cookedArrayTemp, rawArrayTemp },
            templateObjectTemp));
        DefineTempStorage(templateObjectTemp, new ValueStorage(ValueStorageKind.Reference, typeof(JavaScriptRuntime.Array)));

        // 3. Evaluate substitution expressions left-to-right
        var substitutionTemps = new List<TempVariable>();
        foreach (var expr in exprs)
        {
            if (!TryLowerExpression(expr, out var exprTemp))
            {
                return false;
            }
            // Ensure substitution temps are object-compatible
            var objectTemp = CreateTempVariable();
            _methodBodyIR.Instructions.Add(new LIRConvertToObject(exprTemp, typeof(object), objectTemp));
            DefineTempStorage(objectTemp, new ValueStorage(ValueStorageKind.BoxedValue, typeof(object)));
            substitutionTemps.Add(objectTemp);
        }

        // 4. Build arguments array: [templateObject, ...substitutions]
        var allArgTemps = new List<TempVariable> { templateObjectTemp };
        allArgTemps.AddRange(substitutionTemps);

        argsArrayTemp = CreateTempVariable();
        _methodBodyIR.Instructions.Add(new LIRBuildArray(allArgTemps, argsArrayTemp));
        DefineTempStorage(argsArrayTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object[])));

        tag = EnsureObject(tagTemp);
        return true;
    }

    private Scope? FindDeclaringScope(BindingInfo binding)
    {
        if (binding.DeclaringScope != null)
        {
            return binding.DeclaringScope;
        }

        var current = _scope;
        while (current != null)
        {
            if (current.Bindings.TryGetValue(binding.Name, out var candidate) && ReferenceEquals(candidate, binding))
            {
                return current;
            }
            current = current.Parent;
        }
        return null;
    }

}
