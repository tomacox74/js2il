using Jroc.HIR;
using Jroc.Services;
using Jroc.Services.ScopesAbi;
using System.Linq;
using TwoPhase = Jroc.Services.TwoPhaseCompilation;
using Jroc.Utilities;
using Jroc.SymbolTables;

namespace Jroc.IR;

public sealed partial class HIRToLIRLowerer
{
    /// <summary>
    /// Counts the number of await expressions in an HIR block.
    /// Used to determine if an async function needs full state machine support.
    /// </summary>
    private int CountAwaitExpressions(HIRBlock block)
    {
        int count = block.ResourceKind == HIRResourceKind.Async ? 1 : 0;
        foreach (var statement in block.Statements)
        {
            count += CountAwaitExpressionsInStatement(statement);
        }
        return count;
    }

    private int CountAwaitExpressionsInStatement(HIRStatement statement)
    {
        int count = 0;
        switch (statement)
        {
            case HIRDisposeResourcesStatement disposal:
                count += disposal.Kind == HIRResourceKind.Async ? 1 : 0;
                break;
            case HIRExpressionStatement exprStmt:
                count += CountAwaitExpressionsInExpression(exprStmt.Expression);
                break;
            case HIRVariableDeclaration varDecl:
                if (varDecl.Initializer != null)
                    count += CountAwaitExpressionsInExpression(varDecl.Initializer);
                break;
            case HIRReturnStatement returnStmt:
                if (returnStmt.Expression != null)
                {
                    if (_isAsync && _isGenerator)
                        count++;
                    count += CountAwaitExpressionsInExpression(returnStmt.Expression);
                }
                break;
            case HIRIfStatement ifStmt:
                count += CountAwaitExpressionsInExpression(ifStmt.Test);
                count += CountAwaitExpressionsInStatement(ifStmt.Consequent);
                if (ifStmt.Alternate != null)
                    count += CountAwaitExpressionsInStatement(ifStmt.Alternate);
                break;
            case HIRLabeledStatement labeled:
                count += CountAwaitExpressionsInStatement(labeled.Body);
                break;
            case HIRWithStatement withStatement:
                count += CountAwaitExpressionsInExpression(withStatement.Object);
                count += CountAwaitExpressionsInStatement(withStatement.Body);
                break;
            case HIRDoWhileStatement doWhile:
                count += CountAwaitExpressionsInStatement(doWhile.Body);
                count += CountAwaitExpressionsInExpression(doWhile.Test);
                break;
            case HIRSwitchStatement switchStatement:
                count += CountAwaitExpressionsInExpression(switchStatement.Discriminant);
                foreach (var item in switchStatement.LexicalPrologue)
                    count += CountAwaitExpressionsInStatement(item);
                foreach (var @case in switchStatement.Cases)
                {
                    if (@case.Test is not null)
                        count += CountAwaitExpressionsInExpression(@case.Test);
                    foreach (var item in @case.Consequent)
                        count += CountAwaitExpressionsInStatement(item);
                }
                break;
            case HIRWhileStatement whileStmt:
                count += CountAwaitExpressionsInExpression(whileStmt.Test);
                count += CountAwaitExpressionsInStatement(whileStmt.Body);
                break;
            case HIRForStatement forStmt:
                count += forStmt.ResourceKind == HIRResourceKind.Async ? 1 : 0;
                if (forStmt.Init != null)
                    count += CountAwaitExpressionsInStatement(forStmt.Init);
                if (forStmt.Test != null)
                    count += CountAwaitExpressionsInExpression(forStmt.Test);
                if (forStmt.Update != null)
                    count += CountAwaitExpressionsInExpression(forStmt.Update);
                count += CountAwaitExpressionsInStatement(forStmt.Body);
                break;
            case HIRForOfStatement forOfStmt:
                count += forOfStmt.ResourceKind == HIRResourceKind.Async ? 1 : 0;
                // for-await-of has an implicit await on IteratorNext.
                if (forOfStmt.IsAwait)
                {
                    // Lowering also includes an awaited AsyncIteratorClose on abrupt completion.
                    count += 2;
                }
                count += CountAwaitExpressionsInExpression(forOfStmt.Iterable);
                if (forOfStmt.Target is HIRInvalidCallTargetPattern forOfCallTarget)
                    count += CountAwaitExpressionsInExpression(forOfCallTarget.Target);
                count += CountAwaitExpressionsInStatement(forOfStmt.Body);
                break;
            case HIRForInStatement forInStmt:
                count += CountAwaitExpressionsInExpression(forInStmt.Enumerable);
                if (forInStmt.Target is HIRInvalidCallTargetPattern forInCallTarget)
                    count += CountAwaitExpressionsInExpression(forInCallTarget.Target);
                count += CountAwaitExpressionsInStatement(forInStmt.Body);
                break;
            case HIRTryStatement tryStmt:
                count += CountAwaitExpressionsInStatement(tryStmt.TryBlock);
                if (tryStmt.CatchBody != null)
                    count += CountAwaitExpressionsInStatement(tryStmt.CatchBody);
                if (tryStmt.FinallyBody != null)
                    count += CountAwaitExpressionsInStatement(tryStmt.FinallyBody);
                break;
            case HIRBlock blockStmt:
                count += CountAwaitExpressions(blockStmt);
                break;
            case HIRThrowStatement throwStmt:
                count += CountAwaitExpressionsInExpression(throwStmt.Argument);
                break;
        }
        return count;
    }

    private int CountAwaitExpressionsInExpression(HIRExpression expression)
    {
        int count = 0;
        switch (expression)
        {
            case HIRImportExpression importExpression:
                count += CountAwaitExpressionsInExpression(importExpression.Specifier);
                if (importExpression.Options != null)
                    count += CountAwaitExpressionsInExpression(importExpression.Options);
                break;
            case HIRInitializedUserClassTypeExpression classExpression:
                foreach (var decorator in classExpression.Decorators)
                    count += CountAwaitExpressionsInExpression(decorator);
                if (classExpression.SuperClass != null)
                    count += CountAwaitExpressionsInExpression(classExpression.SuperClass);
                foreach (var statement in classExpression.InitializationStatements)
                {
                    if (statement is HIRVariableDeclaration
                        {
                            Initializer: HIRInitializedUserClassTypeExpression bindingInitializer
                        }
                        && ReferenceEquals(bindingInitializer.ClassScope, classExpression.ClassScope))
                        continue;
                    count += CountAwaitExpressionsInStatement(statement);
                }
                break;
            case HIRYieldExpression yieldExpr:
                // Ordinary async yield awaits its operand; yield* awaits the iterator result.
                count = 1;
                if (yieldExpr.Argument != null)
                    count += CountAwaitExpressionsInExpression(yieldExpr.Argument);
                break;
            case HIRAwaitExpression awaitExpr:
                count = 1; // Found one!
                count += CountAwaitExpressionsInExpression(awaitExpr.Argument);
                break;
            case HIRBinaryExpression binExpr:
                count += CountAwaitExpressionsInExpression(binExpr.Left);
                count += CountAwaitExpressionsInExpression(binExpr.Right);
                break;
            case HIRUnaryExpression unaryExpr:
                count += CountAwaitExpressionsInExpression(unaryExpr.Argument);
                break;
            case HIRPreparedDynamicFunctionExpression preparedFunction:
                count += CountAwaitExpressionsInExpression(preparedFunction.Callee);
                foreach (var argument in preparedFunction.Arguments)
                    count += CountAwaitExpressionsInExpression(argument);
                break;
            case HIRCallExpression callExpr:
                count += CountAwaitExpressionsInExpression(callExpr.Callee);
                foreach (var arg in callExpr.Arguments)
                    count += CountAwaitExpressionsInExpression(arg);
                break;
            case HIRPropertyAccessExpression propAccessExpr:
                count += CountAwaitExpressionsInExpression(propAccessExpr.Object);
                break;
            case HIRDefineClassDataPropertyExpression defineClassDataProperty:
                count += CountAwaitExpressionsInExpression(defineClassDataProperty.Target);
                count += CountAwaitExpressionsInExpression(defineClassDataProperty.Key);
                count += CountAwaitExpressionsInExpression(defineClassDataProperty.Value);
                break;
            case HIRCaptureClassComputedFieldKeyExpression captureKey:
                count += CountAwaitExpressionsInExpression(captureKey.Owner);
                count += CountAwaitExpressionsInExpression(captureKey.Key);
                break;
            case HIRClassComputedFieldKeyExpression fieldKey:
                count += CountAwaitExpressionsInExpression(fieldKey.Receiver);
                break;
            case HIRDefineClassAccessorPropertyExpression defineClassAccessorProperty:
                count += CountAwaitExpressionsInExpression(defineClassAccessorProperty.Target);
                count += CountAwaitExpressionsInExpression(defineClassAccessorProperty.Key);
                if (defineClassAccessorProperty.Getter != null)
                {
                    count += CountAwaitExpressionsInExpression(defineClassAccessorProperty.Getter);
                }
                if (defineClassAccessorProperty.Setter != null)
                {
                    count += CountAwaitExpressionsInExpression(defineClassAccessorProperty.Setter);
                }
                break;
            case HIRConditionalExpression condExpr:
                count += CountAwaitExpressionsInExpression(condExpr.Test);
                count += CountAwaitExpressionsInExpression(condExpr.Consequent);
                count += CountAwaitExpressionsInExpression(condExpr.Alternate);
                break;
            case HIRArrayExpression arrayExpr:
                foreach (var elem in arrayExpr.Elements.Where(static elem => elem != null))
                {
                    count += CountAwaitExpressionsInExpression(elem!);
                }
                break;
            case HIRObjectExpression objExpr:
                foreach (var member in objExpr.Members)
                {
                    switch (member)
                    {
                        case HIRObjectProperty prop:
                            count += CountAwaitExpressionsInExpression(prop.Value);
                            break;
                        case HIRObjectComputedProperty computed:
                            count += CountAwaitExpressionsInExpression(computed.KeyExpression);
                            count += CountAwaitExpressionsInExpression(computed.Value);
                            break;
                        case HIRObjectAccessorProperty accessor:
                            if (accessor.Getter != null)
                            {
                                count += CountAwaitExpressionsInExpression(accessor.Getter);
                            }
                            if (accessor.Setter != null)
                            {
                                count += CountAwaitExpressionsInExpression(accessor.Setter);
                            }
                            break;
                        case HIRObjectComputedAccessorProperty computedAccessor:
                            count += CountAwaitExpressionsInExpression(computedAccessor.KeyExpression);
                            if (computedAccessor.Getter != null)
                            {
                                count += CountAwaitExpressionsInExpression(computedAccessor.Getter);
                            }
                            if (computedAccessor.Setter != null)
                            {
                                count += CountAwaitExpressionsInExpression(computedAccessor.Setter);
                            }
                            break;
                        case HIRObjectSpreadProperty spread:
                            count += CountAwaitExpressionsInExpression(spread.Argument);
                            break;
                        default:
                            throw new NotSupportedException($"Unhandled object literal member type in await counter: {member.GetType().FullName}");
                    }
                }
                break;
            case HIRAssignmentExpression assignExpr:
                count += CountAwaitExpressionsInExpression(assignExpr.Value);
                break;
            case HIRInvalidCallTargetExpression invalidTarget:
                count += CountAwaitExpressionsInExpression(invalidTarget.Call);
                break;
            case HIRNewExpression newExpr:
                count += CountAwaitExpressionsInExpression(newExpr.Callee);
                foreach (var arg in newExpr.Arguments)
                    count += CountAwaitExpressionsInExpression(arg);
                break;
        }
        return count;
    }
}
