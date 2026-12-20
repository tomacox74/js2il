using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.InteropServices;
using System.Collections.Immutable;
using Acornima.Ast;
using Jroc.DebugSymbols;
using Jroc.Services;
using Jroc.Services.TwoPhaseCompilation;
using Jroc.Utilities;
using ScopesCallableKind = Jroc.Services.ScopesAbi.CallableKind;

using Jroc.SymbolTables;

namespace Jroc.HIR;
public static class HIRBuilder
{
    internal static (bool RequiresContext, bool ContainsCallInBody)
        AnalyzeArrowSuperConstructorUsage(ArrowFunctionExpression arrow)
    {
        var containsCallInBody = ContainsSuperConstructorCall(arrow.Body);
        var requiresContext = containsCallInBody
            || arrow.Params.Any(ContainsSuperConstructorCall);
        return (requiresContext, containsCallInBody);
    }

    private static bool ContainsSuperConstructorCall(Node node)
    {
        var containsCall = false;
        new AstWalker().Visit(node, child =>
        {
            if (child is CallExpression { Callee: Super })
            {
                containsCall = true;
            }
        });
        return containsCall;
    }

    private static bool IsArrowLexicallyEnclosedByDerivedConstructor(Scope arrowScope)
    {
        FunctionExpression? enclosingFunction = null;
        var current = arrowScope.Parent;
        while (current != null)
        {
            if (current.AstNode is ArrowFunctionExpression)
            {
                current = current.Parent;
                continue;
            }

            if (current.AstNode is FunctionExpression function)
            {
                enclosingFunction = function;
                break;
            }

            if (current.Kind == ScopeKind.Function)
            {
                return false;
            }

            current = current.Parent;
        }

        if (enclosingFunction == null)
        {
            return false;
        }

        while (current != null && current.Kind != ScopeKind.Class)
        {
            current = current.Parent;
        }

        return current?.AstNode switch
        {
            ClassDeclaration classDeclaration => classDeclaration.SuperClass != null
                && classDeclaration.Body.Body
                    .OfType<MethodDefinition>()
                    .Any(method => ReferenceEquals(method.Value, enclosingFunction)
                        && ClassElementNames.IsConstructor(method)),
            ClassExpression classExpression => classExpression.SuperClass != null
                && classExpression.Body.Body
                    .OfType<MethodDefinition>()
                    .Any(method => ReferenceEquals(method.Value, enclosingFunction)
                        && ClassElementNames.IsConstructor(method)),
            _ => false
        };
    }

    private static Scope GetCallableBodyScope(Scope scope, BlockStatement bodyBlock)
    {
        var blockName = $"Block_L{bodyBlock.Location.Start.Line}C{bodyBlock.Location.Start.Column}";
        return scope.Children.FirstOrDefault(child =>
                   child.Kind == ScopeKind.Block
                   && (ReferenceEquals(child.AstNode, bodyBlock)
                       || string.Equals(child.Name, blockName, StringComparison.Ordinal)))
               ?? scope;
    }

    /// <summary>
    /// Attempts to parse a method from the AST node.
    /// Failure is not an error, just falls back to an older legacy IL emitter.
    /// TODO: Expand to make this the required path for IL emission.
    /// </summary>
    /// <param name="node"></param>
    /// <param name="method"></param>
    /// <returns></returns>
    public static bool TryParseMethod(
        [In, NotNull] Acornima.Ast.Node node,
        [In, NotNull] Scope scope,
        ScopesCallableKind callableKind,
        bool hasScopesParameter,
        out HIRMethod? method,
        bool captureScriptCompletion = false)
    {
        static bool TryGetEnclosingClass(
            Scope startingScope,
            [NotNullWhen(true)] out Scope? classScope,
            [NotNullWhen(true)] out Node? classNode,
            [NotNullWhen(true)] out ClassBody? classBody)
        {
            classScope = null;
            classNode = null;
            classBody = null;

            var current = startingScope;
            while (current != null)
            {
                if (current.Kind != ScopeKind.Class)
                {
                    current = current.Parent;
                    continue;
                }

                if (current.AstNode is ClassDeclaration cd)
                {
                    classScope = current;
                    classNode = cd;
                    classBody = cd.Body;
                    return true;
                }

                if (current.AstNode is ClassExpression ce)
                {
                    classScope = current;
                    classNode = ce;
                    classBody = ce.Body;
                    return true;
                }

                current = current.Parent;
            }

            return false;
        }

        static Expression? GetClassSuperClass(Node classNode)
        {
            return classNode switch
            {
                ClassDeclaration classDeclaration => classDeclaration.SuperClass,
                ClassExpression classExpression => classExpression.SuperClass,
                _ => null
            };
        }

        static Expression? UnwrapExpression(Expression? expression)
        {
            while (true)
            {
                expression = expression switch
                {
                    ParenthesizedExpression parenthesized => parenthesized.Expression,
                    ChainExpression chain => chain.Expression,
                    _ => expression
                };

                if (expression is not ParenthesizedExpression and not ChainExpression)
                {
                    return expression;
                }
            }
        }

        static bool TryParseSuperClassExpression(Scope classScope, Node classNode, out HIRExpression? superClassExpression)
        {
            superClassExpression = null;

            var superClass = UnwrapExpression(GetClassSuperClass(classNode));
            if (superClass == null)
            {
                return true;
            }

            var builder = new HIRMethodBuilder(classScope) { _classHeritageScope = classScope };
            return builder.TryParseExpressionForPrologue(superClass, out superClassExpression)
                && superClassExpression != null;
        }

        static bool HasStaticallyInvalidArrowHeritage(Node classNode)
            => UnwrapExpression(GetClassSuperClass(classNode)) is ArrowFunctionExpression;

        static string GetRegistryClassName(Scope classScope)
        {
            var ns = classScope.DotNetNamespace ?? "Classes";
            var name = classScope.DotNetTypeName ?? classScope.Name;
            return $"{ns}.{name}";
        }

        switch (node)
        {
            case Acornima.Ast.Program programAst:
                var builder = new HIRMethodBuilder(scope) { CaptureScriptCompletion = captureScriptCompletion && scope.UsesScriptSemantics };
                return builder.TryParseStatements(programAst.Body, [], out method);
            case Acornima.Ast.BlockStatement blockStmt:
                // Parse block statements by processing their body statements
                var blockBuilder = new HIRMethodBuilder(scope);
                return blockBuilder.TryParseStatements(blockStmt.Body, [], out method);

            case Acornima.Ast.ClassDeclaration classDeclNode when callableKind == ScopesCallableKind.ClassStaticInitializer:
                {
                    // JavaScript static elements are evaluated at class definition evaluation time,
                    // where the surrounding lexical environment is available. The CLR .cctor stays
                    // empty so IL static field writes do not replay JS initializer side effects.
                    var cctorBuilder = new HIRMethodBuilder(scope);
                    return cctorBuilder.TryParseStatements(Array.Empty<Statement>(), Array.Empty<HIRPattern>(), out method);
                }

            case Acornima.Ast.ClassExpression classExprNode when callableKind == ScopesCallableKind.ClassStaticInitializer:
                {
                    var cctorBuilder = new HIRMethodBuilder(scope);
                    return cctorBuilder.TryParseStatements(Array.Empty<Statement>(), Array.Empty<HIRPattern>(), out method);
                }

            case Acornima.Ast.ClassBody classBody when callableKind == ScopesCallableKind.Constructor:
                {
                    // Synthetic/implicit constructor body.
                    if (!TryGetEnclosingClass(scope, out var enclosingClassScope, out var enclosingClassNode, out var enclosingClassBody))
                    {
                        method = null!;
                        return false;
                    }

                    var registryClassName = GetRegistryClassName(enclosingClassScope);
                    var ctorStatements = new List<HIRStatement>();

                    var superClassNode = UnwrapExpression(GetClassSuperClass(enclosingClassNode));
                    var isDerivedConstructor = superClassNode != null && superClassNode is not ArrowFunctionExpression;
                    var emitImplicitSuperCall = isDerivedConstructor;

                    static int? GetMaxSuperCtorArgCount(Scope classScope, Node classNode)
                    {
                        if (GetClassSuperClass(classNode) is not Identifier superId)
                        {
                            return null;
                        }

                        // Promise has a fixed one-argument CLR constructor. Retaining that
                        // arity lets a synthesized derived constructor invoke it directly,
                        // rather than treating `super(...args)` as a dynamic construction.
                        if (string.Equals(superId.Name, "Promise", StringComparison.Ordinal))
                        {
                            return 1;
                        }

                        var superSymbol = classScope.FindSymbol(superId.Name);
                        ClassBody? baseBody = superSymbol.BindingInfo.DeclarationNode switch
                        {
                            ClassDeclaration baseDeclaration => baseDeclaration.Body,
                            ClassExpression baseExpression => baseExpression.Body,
                            _ => null
                        };

                        if (baseBody == null)
                        {
                            return null;
                        }

                        var baseCtor = baseBody.Body
                            .OfType<Acornima.Ast.MethodDefinition>()
                            .FirstOrDefault(m => (m.Key as Identifier)?.Name == "constructor");

                        if (baseCtor?.Value is not FunctionExpression baseCtorFunc)
                        {
                            return 0;
                        }

                        // If the base constructor uses rest parameters, we can't represent that
                        // in the IR pipeline today.
                        if (baseCtorFunc.Params.Any(p => p is RestElement))
                        {
                            return 0;
                        }

                        return baseCtorFunc.Params.Count;
                    }

                    // Retain the declared CLR signature; the default super call forwards the
                    // complete JavaScript invocation arguments independently of that signature.
                    var parameterPatterns = new List<HIRPattern>();
                    var superArgs = new List<HIRExpression>();
                    HIRExpression? superClassExpression = null;
                    if (emitImplicitSuperCall)
                    {
                        if (!TryParseSuperClassExpression(enclosingClassScope, enclosingClassNode, out superClassExpression))
                        {
                            method = null!;
                            return false;
                        }

                        var argCount = GetMaxSuperCtorArgCount(
                            enclosingClassScope,
                            enclosingClassNode);
                        if (argCount.HasValue)
                        {
                            for (int i = 0; i < argCount.Value; i++)
                            {
                                var paramName = $"__arg{i}";
                                if (!scope.Bindings.TryGetValue(paramName, out var binding))
                                {
                                    binding = new BindingInfo(paramName, BindingKind.Var, scope, classBody);
                                    scope.Bindings[paramName] = binding;
                                }

                                scope.Parameters.Add(paramName);
                                var sym = new Symbol(binding);
                                parameterPatterns.Add(new HIRIdentifierPattern(sym));
                                superArgs.Add(new HIRVariableExpression(sym));
                            }
                        }
                        else
                        {
                            const string paramName = "__args";
                            if (!scope.Bindings.TryGetValue(paramName, out var binding))
                            {
                                binding = new BindingInfo(paramName, BindingKind.Var, scope, classBody);
                                scope.Bindings[paramName] = binding;
                            }

                            var sym = new Symbol(binding);
                            parameterPatterns.Add(
                                new HIRRestPattern(new HIRIdentifierPattern(sym)));
                            superArgs.Add(
                                new HIRSpreadElement(new HIRVariableExpression(sym)));
                        }
                    }

                    // Derived constructors must call super() before accessing `this`.
                    // For implicit constructors in derived classes, insert an implicit super() call.
                    if (emitImplicitSuperCall)
                    {
                        ctorStatements.Add(new HIRExpressionStatement(
                            new HIRCallExpression(new HIRSuperExpression(), superArgs.ToArray())
                            {
                                IsDefaultDerivedConstructorCall = true
                            }));
                    }

                    // Store scopes array to this._scopes if constructor has scopes parameter.
                    if (hasScopesParameter)
                    {
                        ctorStatements.Add(new HIRStoreUserClassInstanceFieldStatement
                        {
                            RegistryClassName = registryClassName,
                            FieldName = "_scopes",
                            IsPrivateField = true,
                            Value = new HIRScopesArrayExpression(),
                            Location = SourceLocation.FromNode(classBody)
                        });
                    }

                    // Instance element initialization in declaration order.
                    foreach (var element in enclosingClassBody.Body)
                    {
                        switch (element)
                        {
                            case PropertyDefinition propertyDefinition when !propertyDefinition.Static:
                            {
                                var initBuilder = new HIRMethodBuilder(enclosingClassScope);
                                var propertyValueExpr = propertyDefinition.Value is Expression propertyInit
                                    ? propertyInit
                                    : null;
                                HIRExpression? initExpr = propertyValueExpr != null
                                    ? null
                                    : new HIRLiteralExpression(JavascriptType.Undefined, null);

                                if (propertyValueExpr != null
                                    && (!initBuilder.TryParseExpressionForPrologue(propertyValueExpr, out initExpr) || initExpr == null))
                                {
                                    method = null!;
                                    return false;
                                }

                                string? computedInstanceFieldName = null;
                                var hasResolvedInstanceFieldName = propertyDefinition.Computed
                                    && ClassElementNames.TryGetPropertyName(propertyDefinition.Key, computed: true, out computedInstanceFieldName)
                                    && !string.IsNullOrWhiteSpace(computedInstanceFieldName);

                                if (propertyDefinition.Computed && !hasResolvedInstanceFieldName)
                                {
                                    var computedKeyExpr = new HIRClassComputedFieldKeyExpression(
                                        registryClassName,
                                        ClassElementNames.GetFieldIdentity(propertyDefinition));

                                    ctorStatements.Add(new HIRExpressionStatement(
                                        new HIRDefineClassDataPropertyExpression(
                                            new HIRThisExpression(),
                                            computedKeyExpr,
                                            initExpr!,
                                            isField: true)));
                                }
                                else if (propertyDefinition.Computed)
                                {
                                    ctorStatements.Add(new HIRExpressionStatement(
                                        new HIRDefineClassDataPropertyExpression(
                                            new HIRThisExpression(),
                                            new HIRLiteralExpression(JavascriptType.String, computedInstanceFieldName!),
                                            initExpr!,
                                            isField: true)));
                                }
                                else if (propertyDefinition.Key is not Identifier and not PrivateIdentifier
                                    && ClassElementNames.TryGetPropertyName(propertyDefinition.Key, computed: false, out var literalFieldName))
                                {
                                    ctorStatements.Add(new HIRExpressionStatement(
                                        new HIRDefineClassDataPropertyExpression(
                                            new HIRThisExpression(),
                                            new HIRLiteralExpression(JavascriptType.String, literalFieldName),
                                            initExpr!,
                                            isField: true)
                                        {
                                            DecoratedFieldOwner = propertyDefinition.Decorators.Count > 0 ? registryClassName : null,
                                            DecoratedFieldName = literalFieldName
                                        }));
                                }
                                else if (propertyDefinition.Key is PrivateIdentifier priv)
                                {
                                    ctorStatements.Add(new HIRStoreUserClassInstanceFieldStatement
                                    {
                                        RegistryClassName = registryClassName,
                                        FieldName = priv.Name,
                                        IsPrivateField = true,
                                        Value = initExpr!,
                                        Location = SourceLocation.FromNode(propertyDefinition)
                                    });
                                }
                                else if (propertyDefinition.Key is Identifier pid)
                                {
                                    ctorStatements.Add(new HIRStoreUserClassInstanceFieldStatement
                                    {
                                        RegistryClassName = registryClassName,
                                        FieldName = pid.Name,
                                        IsPrivateField = false,
                                        HasDecorators = propertyDefinition.Decorators.Count > 0,
                                        Value = initExpr!,
                                        Location = SourceLocation.FromNode(propertyDefinition)
                                    });
                                }

                                break;
                            }

                        }
                    }

                    // Empty user body.
                    method = new HIRMethod
                    {
                        Parameters = parameterPatterns,
                        SuperClassExpression = superClassExpression,
                        Body = new HIRBlock(ctorStatements)
                        {
                            ResourceKind = HIRMethodBuilder.GetResourceKind(ctorStatements)
                        }
                    };

                    return true;
                }

            case Acornima.Ast.MethodDefinition classMethodDef:
                if (classMethodDef.Value is not FunctionExpression methodFuncExpr)
                {
                    Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                        $"HIR parse failed for class method value {classMethodDef.Value?.Type}");
                    method = null!;
                    return false;
                }

                if (!ParamsSupportedForIR(methodFuncExpr.Params))
                {
                    Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                        $"HIR parse rejected unsupported class method parameters for {classMethodDef.Key.Type}");
                    method = null!;
                    return false;
                }

                if (methodFuncExpr.Body is not BlockStatement methodBlock)
                {
                    Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                        $"HIR parse failed for class method body {methodFuncExpr.Body?.Type}");
                    method = null!;
                    return false;
                }

                var methodBuilder = new HIRMethodBuilder(scope);
                if (!methodBuilder.TryParseParameters(methodFuncExpr.Params, out var methodParams))
                {
                    Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                        $"HIR parse failed for class method parameters in {classMethodDef.Key.Type}");
                    method = null!;
                    return false;
                }

                if (callableKind == ScopesCallableKind.Constructor)
                {
                    if (!TryGetEnclosingClass(scope, out var enclosingClassScope, out var enclosingClassNode, out var enclosingClassBody))
                    {
                        Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                            "HIR parse failed to find enclosing class for constructor MethodDefinition");
                        method = null!;
                        return false;
                    }

                    var registryClassName = GetRegistryClassName(enclosingClassScope);
                    var isDerivedConstructor = GetClassSuperClass(enclosingClassNode) != null
                        && !HasStaticallyInvalidArrowHeritage(enclosingClassNode);
                    HIRExpression? superClassExpression = null;
                    if (isDerivedConstructor
                        && !TryParseSuperClassExpression(enclosingClassScope, enclosingClassNode, out superClassExpression))
                    {
                        Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                            "HIR parse failed for constructor superclass expression");
                        method = null!;
                        return false;
                    }

                    var initStatements = new List<HIRStatement>();

                    if (hasScopesParameter)
                    {
                        initStatements.Add(new HIRStoreUserClassInstanceFieldStatement
                        {
                            RegistryClassName = registryClassName,
                            FieldName = "_scopes",
                            IsPrivateField = true,
                            Value = new HIRScopesArrayExpression(),
                            Location = SourceLocation.FromNode(classMethodDef)
                        });
                    }

                    foreach (var element in enclosingClassBody.Body)
                    {
                        switch (element)
                        {
                            case PropertyDefinition propertyDefinition when !propertyDefinition.Static:
                            {
                                var initBuilder = new HIRMethodBuilder(enclosingClassScope);
                                var propertyValueExpr = propertyDefinition.Value is Expression propertyInit
                                    ? propertyInit
                                    : null;
                                HIRExpression? initExpr = propertyValueExpr != null
                                    ? null
                                    : new HIRLiteralExpression(JavascriptType.Undefined, null);

                                if (propertyValueExpr != null
                                    && (!initBuilder.TryParseExpressionForPrologue(propertyValueExpr, out initExpr) || initExpr == null))
                                {
                                    Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                                        $"HIR parse failed for constructor instance field initializer {propertyValueExpr.Type}");
                                    method = null!;
                                    return false;
                                }

                                string? computedInstanceFieldName = null;
                                var hasResolvedInstanceFieldName = propertyDefinition.Computed
                                    && ClassElementNames.TryGetPropertyName(propertyDefinition.Key, computed: true, out computedInstanceFieldName)
                                    && !string.IsNullOrWhiteSpace(computedInstanceFieldName);

                                if (propertyDefinition.Computed && !hasResolvedInstanceFieldName)
                                {
                                    var computedKeyExpr = new HIRClassComputedFieldKeyExpression(
                                        registryClassName,
                                        ClassElementNames.GetFieldIdentity(propertyDefinition));

                                    initStatements.Add(new HIRExpressionStatement(
                                        new HIRDefineClassDataPropertyExpression(
                                            new HIRThisExpression(),
                                            computedKeyExpr,
                                            initExpr!,
                                            isField: true)));
                                }
                                else if (propertyDefinition.Computed)
                                {
                                    initStatements.Add(new HIRExpressionStatement(
                                        new HIRDefineClassDataPropertyExpression(
                                            new HIRThisExpression(),
                                            new HIRLiteralExpression(JavascriptType.String, computedInstanceFieldName!),
                                            initExpr!,
                                            isField: true)));
                                }
                                else if (propertyDefinition.Key is not Identifier and not PrivateIdentifier
                                    && ClassElementNames.TryGetPropertyName(propertyDefinition.Key, computed: false, out var literalFieldName))
                                {
                                    initStatements.Add(new HIRExpressionStatement(
                                        new HIRDefineClassDataPropertyExpression(
                                            new HIRThisExpression(),
                                            new HIRLiteralExpression(JavascriptType.String, literalFieldName),
                                            initExpr!,
                                            isField: true)
                                        {
                                            DecoratedFieldOwner = propertyDefinition.Decorators.Count > 0 ? registryClassName : null,
                                            DecoratedFieldName = literalFieldName
                                        }));
                                }
                                else if (propertyDefinition.Key is PrivateIdentifier priv)
                                {
                                    initStatements.Add(new HIRStoreUserClassInstanceFieldStatement
                                    {
                                        RegistryClassName = registryClassName,
                                        FieldName = priv.Name,
                                        IsPrivateField = true,
                                        Value = initExpr!,
                                        Location = SourceLocation.FromNode(propertyDefinition)
                                    });
                                }
                                else if (propertyDefinition.Key is Identifier pid)
                                {
                                    initStatements.Add(new HIRStoreUserClassInstanceFieldStatement
                                    {
                                        RegistryClassName = registryClassName,
                                        FieldName = pid.Name,
                                        IsPrivateField = false,
                                        HasDecorators = propertyDefinition.Decorators.Count > 0,
                                        Value = initExpr!,
                                        Location = SourceLocation.FromNode(propertyDefinition)
                                    });
                                }

                                break;
                            }

                        }
                    }

                    if (!new HIRMethodBuilder(GetCallableBodyScope(scope, methodBlock)).TryParseStatementsToList(methodBlock.Body, out var bodyStatements))
                    {
                        Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                            "HIR parse failed while parsing explicit constructor body statements");
                        method = null!;
                        return false;
                    }

                    // Captured scopes belong to the CLR carrier, not the JavaScript `this`.
                    // They must be available even before super() or an explicit object return.
                    HIRStatement? scopesInitialization = null;
                    if (hasScopesParameter)
                    {
                        scopesInitialization = initStatements[0];
                        initStatements.RemoveAt(0);
                    }

                    if (!isDerivedConstructor)
                    {
                        bodyStatements.InsertRange(0, initStatements);
                    }

                    if (scopesInitialization != null)
                    {
                        bodyStatements.Insert(0, scopesInitialization);
                    }

                    method = new HIRMethod
                    {
                        Parameters = methodParams,
                        SuperClassExpression = superClassExpression,
                        Body = new HIRMethodBuilder(GetCallableBodyScope(scope, methodBlock)).CreateMethodBodyBlock(bodyStatements)
                    };

                    return true;
                }

                return new HIRMethodBuilder(GetCallableBodyScope(scope, methodBlock))
                    .TryParseStatements(methodBlock.Body, methodParams, out method);
            case Acornima.Ast.ArrowFunctionExpression arrowFunc:
                // IR pipeline supports identifier params, simple defaults, destructuring patterns, and rest parameters.
                if (!ParamsSupportedForIR(arrowFunc.Params))
                {
                    method = null!;
                    return false;
                }
                var isLexicallyEnclosedByDerivedConstructor =
                    IsArrowLexicallyEnclosedByDerivedConstructor(scope);
                var arrowBuilder = new HIRMethodBuilder(
                    scope,
                    isLexicallyEnclosedByDerivedConstructor);
                if (!arrowBuilder.TryParseParameters(arrowFunc.Params, out var arrowParams))
                {
                    method = null!;
                    return false;
                }

                // PL3.7a: concise-body arrows wrap implicit return
                if (arrowFunc.Body is BlockStatement arrowBlock)
                {
                    return new HIRMethodBuilder(
                            GetCallableBodyScope(scope, arrowBlock),
                            isLexicallyEnclosedByDerivedConstructor)
                        .TryParseStatements(arrowBlock.Body, arrowParams, out method);
                }

                if (arrowFunc.Body is Expression conciseExpr)
                {
                    return arrowBuilder.TryParseConciseBodyExpression(conciseExpr, arrowParams, out method);
                }

                method = null!;
                return false;
            case Acornima.Ast.FunctionExpression funcExpr:
                // FunctionExpression is used for class constructors and method values
                // IR pipeline supports identifier params, simple defaults, destructuring patterns, and rest parameters.
                if (!ParamsSupportedForIR(funcExpr.Params))
                {
                    Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                        "HIR parse rejected unsupported function expression parameters");
                    method = null!;
                    return false;
                }
                if (funcExpr.Body is not BlockStatement funcBlock)
                {
                    Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                        $"HIR parse failed for function expression body {funcExpr.Body?.Type}");
                    method = null!;
                    return false;
                }
                var funcExprBuilder = new HIRMethodBuilder(scope);
                if (!funcExprBuilder.TryParseParameters(funcExpr.Params, out var funcParams))
                {
                    Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                        "HIR parse failed for function expression parameters");
                    method = null!;
                    return false;
                }

                // If this is a class constructor, prepend implicit initializations.
                if (callableKind == ScopesCallableKind.Constructor)
                {
                    if (!TryGetEnclosingClass(scope, out var enclosingClassScope, out var enclosingClassNode, out var enclosingClassBody))
                    {
                        Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                            "HIR parse failed to find enclosing class for constructor function expression");
                        method = null!;
                        return false;
                    }

                    var registryClassName = GetRegistryClassName(enclosingClassScope);
                    var isDerivedConstructor = GetClassSuperClass(enclosingClassNode) != null
                        && !HasStaticallyInvalidArrowHeritage(enclosingClassNode);
                    HIRExpression? superClassExpression = null;
                    if (isDerivedConstructor
                        && !TryParseSuperClassExpression(enclosingClassScope, enclosingClassNode, out superClassExpression))
                    {
                        Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                            "HIR parse failed for function-expression constructor superclass expression");
                        method = null!;
                        return false;
                    }

                    var initStatements = new List<HIRStatement>();

                    if (hasScopesParameter)
                    {
                        initStatements.Add(new HIRStoreUserClassInstanceFieldStatement
                        {
                            RegistryClassName = registryClassName,
                            FieldName = "_scopes",
                            IsPrivateField = true,
                            Value = new HIRScopesArrayExpression(),
                            Location = SourceLocation.FromNode(funcExpr)
                        });
                    }

                    foreach (var element in enclosingClassBody.Body)
                    {
                        switch (element)
                        {
                            case PropertyDefinition propertyDefinition when !propertyDefinition.Static:
                            {
                                var initBuilder = new HIRMethodBuilder(enclosingClassScope);
                                var propertyValueExpr = propertyDefinition.Value is Expression propertyInit
                                    ? propertyInit
                                    : null;
                                HIRExpression? initExpr = propertyValueExpr != null
                                    ? null
                                    : new HIRLiteralExpression(JavascriptType.Undefined, null);

                                if (propertyValueExpr != null
                                    && (!initBuilder.TryParseExpressionForPrologue(propertyValueExpr, out initExpr) || initExpr == null))
                                {
                                    Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                                        $"HIR parse failed for function-expression constructor instance field initializer {propertyValueExpr.Type}");
                                    method = null!;
                                    return false;
                                }

                                string? computedInstanceFieldName = null;
                                var hasResolvedInstanceFieldName = propertyDefinition.Computed
                                    && ClassElementNames.TryGetPropertyName(propertyDefinition.Key, computed: true, out computedInstanceFieldName)
                                    && !string.IsNullOrWhiteSpace(computedInstanceFieldName);

                                if (propertyDefinition.Computed && !hasResolvedInstanceFieldName)
                                {
                                    var computedKeyExpr = new HIRClassComputedFieldKeyExpression(
                                        registryClassName,
                                        ClassElementNames.GetFieldIdentity(propertyDefinition));

                                    initStatements.Add(new HIRExpressionStatement(
                                        new HIRDefineClassDataPropertyExpression(
                                            new HIRThisExpression(),
                                            computedKeyExpr,
                                            initExpr!,
                                            isField: true)));
                                }
                                else if (hasResolvedInstanceFieldName)
                                {
                                    initStatements.Add(new HIRExpressionStatement(
                                        new HIRDefineClassDataPropertyExpression(
                                            new HIRThisExpression(),
                                            new HIRLiteralExpression(JavascriptType.String, computedInstanceFieldName!),
                                            initExpr!,
                                            isField: true)));
                                }
                                else if (propertyDefinition.Key is not Identifier and not PrivateIdentifier
                                    && ClassElementNames.TryGetPropertyName(propertyDefinition.Key, computed: false, out var literalFieldName))
                                {
                                    initStatements.Add(new HIRExpressionStatement(
                                        new HIRDefineClassDataPropertyExpression(
                                            new HIRThisExpression(),
                                            new HIRLiteralExpression(JavascriptType.String, literalFieldName),
                                            initExpr!,
                                            isField: true)
                                        {
                                            DecoratedFieldOwner = propertyDefinition.Decorators.Count > 0 ? registryClassName : null,
                                            DecoratedFieldName = literalFieldName
                                        }));
                                }
                                else if (propertyDefinition.Key is PrivateIdentifier priv)
                                {
                                    initStatements.Add(new HIRStoreUserClassInstanceFieldStatement
                                    {
                                        RegistryClassName = registryClassName,
                                        FieldName = priv.Name,
                                        IsPrivateField = true,
                                        Value = initExpr!,
                                        Location = SourceLocation.FromNode(propertyDefinition)
                                    });
                                }
                                else if (propertyDefinition.Key is Identifier pid)
                                {
                                    initStatements.Add(new HIRStoreUserClassInstanceFieldStatement
                                    {
                                        RegistryClassName = registryClassName,
                                        FieldName = pid.Name,
                                        IsPrivateField = false,
                                        HasDecorators = propertyDefinition.Decorators.Count > 0,
                                        Value = initExpr!,
                                        Location = SourceLocation.FromNode(propertyDefinition)
                                    });
                                }

                                break;
                            }

                        }
                    }

                    if (!new HIRMethodBuilder(GetCallableBodyScope(scope, funcBlock)).TryParseStatementsToList(funcBlock.Body, out var bodyStatements))
                    {
                        Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                            "HIR parse failed while parsing function-expression constructor body statements");
                        method = null!;
                        return false;
                    }

                    HIRStatement? scopesInitialization = null;
                    if (hasScopesParameter)
                    {
                        scopesInitialization = initStatements[0];
                        initStatements.RemoveAt(0);
                    }

                    if (!isDerivedConstructor)
                    {
                        bodyStatements.InsertRange(0, initStatements);
                    }

                    if (scopesInitialization != null)
                    {
                        bodyStatements.Insert(0, scopesInitialization);
                    }

                    method = new HIRMethod
                    {
                        Parameters = funcParams,
                        SuperClassExpression = superClassExpression,
                        Body = new HIRMethodBuilder(GetCallableBodyScope(scope, funcBlock)).CreateMethodBodyBlock(bodyStatements)
                    };

                    return true;
                }

                return new HIRMethodBuilder(GetCallableBodyScope(scope, funcBlock))
                    .TryParseStatements(funcBlock.Body, funcParams, out method);

            case Acornima.Ast.FunctionDeclaration funcDecl:
                // IR pipeline supports identifier params, simple defaults, destructuring patterns, and rest parameters.
                if (!ParamsSupportedForIR(funcDecl.Params))
                {
                    method = null!;
                    return false;
                }
                if (funcDecl.Body is not BlockStatement declBlock)
                {
                    method = null!;
                    return false;
                }
                var funcDeclBuilder = new HIRMethodBuilder(scope);
                if (!funcDeclBuilder.TryParseParameters(funcDecl.Params, out var declParams))
                {
                    method = null!;
                    return false;
                }
                return new HIRMethodBuilder(GetCallableBodyScope(scope, declBlock))
                    .TryParseStatements(declBlock.Body, declParams, out method);
            // Handle other node types as needed
            default:
                method = null!;
                return false;
        }
    }

    /// <summary>
    /// Returns true if all parameters are simple identifiers or simple default parameter patterns.
    /// Supports: Identifier, AssignmentPattern with Identifier left-hand side.
    /// Does not support: destructuring patterns, rest patterns, nested defaults.
    /// </summary>
    internal static bool AllParamsAreSimpleIdentifiers(in NodeList<Node> parameters)
    {
        return parameters.All(param => param switch
        {
            Acornima.Ast.Identifier => true,
            Acornima.Ast.AssignmentPattern ap => ap.Left is Acornima.Ast.Identifier,
            _ => false
        });
    }

    /// <summary>
    /// Returns true if parameters are supported by the IR pipeline for function expressions/arrow functions.
    /// Supports: Identifier, AssignmentPattern with supported pattern left-hand side, ObjectPattern, ArrayPattern, RestElement.
    /// RestElement must be the last parameter (enforced by JavaScript parser).
    /// </summary>
    internal static bool ParamsSupportedForIR(in NodeList<Node> parameters)
    {
        return parameters.All(param => param switch
        {
            Acornima.Ast.Identifier => true,
            Acornima.Ast.AssignmentPattern ap => IsSupportedParameterPattern(ap.Left),
            Acornima.Ast.ObjectPattern => true,
            Acornima.Ast.ArrayPattern => true,
            Acornima.Ast.RestElement => true,
            _ => false
        });
    }

    private static bool IsSupportedParameterPattern(Node pattern)
    {
        return pattern switch
        {
            Acornima.Ast.Identifier => true,
            Acornima.Ast.ObjectPattern => true,
            Acornima.Ast.ArrayPattern => true,
            Acornima.Ast.AssignmentPattern assignmentPattern => IsSupportedParameterPattern(assignmentPattern.Left),
            Acornima.Ast.RestElement restElement => IsSupportedParameterPattern(restElement.Argument),
            _ => false
        };
    }
}

partial class HIRMethodBuilder
{
    private static readonly JavaScriptRuntime.IRuntimeIntrinsicCatalog DefaultRuntimeIntrinsicCatalog =
        new JavaScriptRuntime.RuntimeIntrinsicCatalog();

    /// <summary>
    /// JavaScript global constants that can be compiled as literals when not shadowed.
    /// </summary>
    private static readonly Dictionary<string, (JavascriptType Kind, object? Value)> KnownGlobalConstants = new()
    {
        ["undefined"] = (JavascriptType.Undefined, null),
        ["NaN"] = (JavascriptType.Number, double.NaN),
        ["Infinity"] = (JavascriptType.Number, double.PositiveInfinity),
    };

    readonly Scope _rootScope;
    readonly bool _isLexicallyEnclosedByDerivedConstructor;
    Scope _currentScope;
    readonly List<HIRStatement> _statements = new();
    readonly Dictionary<ClassDeclaration, bool> _eagerClassMetadataOmissionCache = new();
    readonly JavaScriptParser _parser = new();
    string? _staticThisRegistryClassName;
    internal Scope? _classHeritageScope;
    int _activeWithDepth;
    internal bool CaptureScriptCompletion { get; init; }

    public HIRMethodBuilder(
        Scope scope,
        bool isLexicallyEnclosedByDerivedConstructor = false)
    {
        ArgumentNullException.ThrowIfNull(scope, nameof(scope));
        _rootScope = scope;
        _currentScope = scope;
        _isLexicallyEnclosedByDerivedConstructor = isLexicallyEnclosedByDerivedConstructor;
    }

    public HIRMethodBuilder WithStaticThisRegistryClassName(string? staticThisRegistryClassName)
    {
        _staticThisRegistryClassName = staticThisRegistryClassName;
        return this;
    }

    private static string GetDeclaringScopeName(Scope declaringScope)
    {
        var root = declaringScope;
        while (root.Parent != null)
        {
            root = root.Parent;
        }

        return declaringScope.Kind == ScopeKind.Global
            ? root.Name
            : $"{root.Name}/{declaringScope.GetQualifiedName()}";
    }

    private HIRFunctionExpression CreateFunctionExpressionValue(Scope functionScope, FunctionExpression funcExpr)
    {
        var isStrictFunction = ArgumentsObjectSemantics.IsStrictScope(functionScope)
            || IsCurrentClassHeritageFunctionExpression(funcExpr);
        var declaringScope = functionScope.Parent
            ?? throw new InvalidOperationException("Function-expression scope must have a declaring scope.");
        var callableId = CreateFunctionExpressionCallableId(
            functionScope,
            funcExpr,
            GetDeclaringScopeName(declaringScope),
            isStrictFunction);

        var isNonConstructible = functionScope.IsMethodDefinition
            || functionScope.AstNode is MethodDefinition methodDefinition
                && ReferenceEquals(methodDefinition.Value, funcExpr);
        return new HIRFunctionExpression(callableId, functionScope, isNonConstructible)
        {
            PrivateOwnerRegistryClassName = GetFunctionPrivateOwnerRegistryClassName(funcExpr)
        };
    }

    private string? GetFunctionPrivateOwnerRegistryClassName(Node function)
    {
        foreach (var child in function.ChildNodes)
        {
            var owner = FindOwner(child);
            if (owner != null)
            {
                return owner;
            }
        }

        return null;

        string? FindOwner(Node node)
        {
            if (node is PrivateIdentifier privateIdentifier
                && TryGetPrivateMemberClassDefinition(privateIdentifier.Name, out var classScope, out _))
            {
                return GetRegistryClassName(classScope);
            }

            if (node is ClassDeclaration or ClassExpression)
            {
                return null;
            }

            foreach (var child in node.ChildNodes)
            {
                var owner = FindOwner(child);
                if (owner != null)
                {
                    return owner;
                }
            }

            return null;
        }
    }

    private static void ApplyCallableMaterializationDecision(
        HIRExpression expression,
        CallableMaterializationDecision? decision)
    {
        if (decision == null)
        {
            return;
        }

        switch (expression)
        {
            case HIRFunctionExpression function:
                function.MaterializationDecision = decision;
                break;
            case HIRArrowFunctionExpression arrow:
                arrow.MaterializationDecision = decision;
                break;
        }
    }

    private static CallableId CreateFunctionExpressionCallableId(
        Scope functionScope,
        FunctionExpression funcExpr,
        string declaringScopeName,
        bool isStrictFunction)
    {
        return new CallableId
        {
            Kind = CallableKind.FunctionExpression,
            DeclaringScopeName = declaringScopeName,
            Name = (funcExpr.Id as Identifier)?.Name,
            Location = SourceLocation.FromNode(funcExpr),
            JsParamCount = funcExpr.Params.Count(p => p is not Acornima.Ast.RestElement),
            NeedsArgumentsObject = functionScope.NeedsArgumentsObject,
            HasRestParameters = functionScope.HasRestParameters,
            UsesMappedArgumentsObject = ArgumentsObjectSemantics.UsesMappedArgumentsObject(functionScope),
            ArgumentsParameterNames = ArgumentsObjectSemantics.GetMappedParameterNames(functionScope),
            IncludeCalleeInArgumentsObject = functionScope.NeedsArgumentsObject && ArgumentsObjectSemantics.UsesMappedArgumentsObject(functionScope),
            HasRestrictedFunctionProperties = isStrictFunction,
            IsMethodDefinition = functionScope.IsMethodDefinition,
            IsAccessorDefinition = functionScope.IsAccessorDefinition,
            Semantics = CallableSemantics.FromNode(
                funcExpr,
                CallableKind.FunctionExpression,
                isStrictFunction,
                functionScope.IsMethodDefinition),
            AstNode = funcExpr
        };
    }

    private static CallableId CreateArrowFunctionCallableId(
        Scope arrowScope,
        ArrowFunctionExpression arrowExpr)
    {
        var declaringScope = arrowScope.Parent
            ?? throw new InvalidOperationException("Arrow callable scope must have a declaring scope.");
        return new CallableId
        {
            Kind = CallableKind.Arrow,
            DeclaringScopeName = GetDeclaringScopeName(declaringScope),
            Name = null,
            Location = SourceLocation.FromNode(arrowExpr),
            JsParamCount = arrowExpr.Params.Count(p => p is not Acornima.Ast.RestElement),
            NeedsArgumentsObject = false,
            HasRestParameters = arrowScope.HasRestParameters,
            UsesMappedArgumentsObject = false,
            ArgumentsParameterNames = Array.Empty<string>(),
            IncludeCalleeInArgumentsObject = false,
            HasRestrictedFunctionProperties = false,
            Semantics = CallableSemantics.FromNode(
                arrowExpr,
                CallableKind.Arrow),
            AstNode = arrowExpr
        };
    }

    private bool IsCurrentClassHeritageFunctionExpression(FunctionExpression funcExpr)
    {
        if (_currentScope.Kind != ScopeKind.Class)
        {
            return false;
        }

        var superClass = _currentScope.AstNode switch
        {
            ClassDeclaration classDeclaration => classDeclaration.SuperClass,
            ClassExpression classExpression => classExpression.SuperClass,
            _ => null
        };

        return ReferenceEquals(UnwrapClassHeritageExpression(superClass), funcExpr);
    }

    private static Expression? UnwrapClassHeritageExpression(Expression? expression)
    {
        while (true)
        {
            var unwrapped = expression switch
            {
                ParenthesizedExpression p => p.Expression,
                ChainExpression c => c.Expression,
                _ => null
            };

            if (unwrapped == null)
            {
                return expression;
            }

            expression = unwrapped;
        }
    }

    private Scope? FindDynamicFunctionScopeForSite(Node siteNode)
    {
        var byReference = _currentScope.Children.FirstOrDefault(child => ReferenceEquals(child.SyntheticOriginatingNode, siteNode));
        if (byReference != null)
        {
            return byReference;
        }

        var baseScopeName = DynamicFunctionSupport.GetScopeName(siteNode);
        return _currentScope.Children.FirstOrDefault(child =>
            child.Kind == ScopeKind.Function
            && child.SyntheticOriginatingNode != null
            && child.Name.StartsWith(baseScopeName, StringComparison.Ordinal));
    }

    private bool TryCreateDynamicFunctionExpression(Node siteNode, out HIRExpression? hirExpr)
    {
        hirExpr = null;

        var callee = siteNode is CallExpression call ? call.Callee : ((NewExpression)siteNode).Callee;
        var arguments = siteNode is CallExpression callSite
            ? callSite.Arguments.Cast<Node>()
            : ((NewExpression)siteNode).Arguments.Cast<Node>();
        if (!DynamicFunctionSupport.TryGetFunctionConstructorKind(callee, ResolveInitializer, out var generator, out var async)
            || !DynamicFunctionSupport.TryGetStaticStringArguments(
                DynamicFunctionSupport.GetSourceArguments(callee, arguments),
                ResolveInitializer,
                out var sources)
            || !TryParseExpression(callee, out var calleeExpression)
            || calleeExpression == null)
        {
            return false;
        }

        var dynamicScope = FindDynamicFunctionScopeForSite(siteNode);
        HIRFunctionExpression? factory = null;
        string? syntaxError = null;
        if (dynamicScope?.AstNode is FunctionExpression dynamicFuncExpr)
        {
            if (!HIRBuilder.ParamsSupportedForIR(dynamicFuncExpr.Params))
            {
                return false;
            }
            factory = CreateFunctionExpressionValue(dynamicScope, dynamicFuncExpr);
        }
        else if (DynamicFunctionSupport.TryParseFunctionExpression(
                    _parser,
                    GetCurrentDocumentId(),
                    sources,
                    siteNode.Location.Start.Line,
                    siteNode.Location.Start.Column,
                    out _,
                    out syntaxError,
                    generator: generator,
                    async: async)
                || string.IsNullOrEmpty(syntaxError))
        {
            return false;
        }

        var argumentExpressions = new List<HIRExpression>();
        foreach (var argument in arguments)
        {
            if (!TryParseExpression((Expression)argument, out var expression) || expression == null)
            {
                return false;
            }
            argumentExpressions.Add(expression);
        }

        hirExpr = new HIRPreparedDynamicFunctionExpression(
            calleeExpression,
            argumentExpressions,
            factory,
            sources,
            siteNode is NewExpression,
            syntaxError);
        return true;

        Node? ResolveInitializer(string name)
        {
            for (var scope = _currentScope; scope != null; scope = scope.UsesGlobalScopeSemantics ? null : scope.Parent)
            {
                if (scope.Bindings.TryGetValue(name, out var binding))
                {
                    return binding.DeclarationNode is VariableDeclarator variable ? variable.Init ?? (Node)variable : binding.DeclarationNode;
                }
            }
            return null;
        }
    }

    private bool TryParseDirectEvalLiteral(CallExpression callExpr, out HIRExpression? hirExpr)
    {
        hirExpr = null;

        if (callExpr.Callee is not Identifier { Name: "eval" }
            || callExpr.Arguments.Count != 1
            || callExpr.Arguments[0] is not StringLiteral stringLiteral)
        {
            return false;
        }

        var program = _parser.ParseJavaScript(stringLiteral.Value, $"{GetCurrentDocumentId()}:eval");
        if (program.Body.Count == 1)
        {
            switch (program.Body[0])
            {
                case ExpressionStatement expressionStatement:
                    return TryParseExpression(expressionStatement.Expression, out hirExpr);

                case VariableDeclaration variableDeclaration:
                {
                    var expressions = new List<HIRExpression>();
                    foreach (var declaration in variableDeclaration.Declarations)
                    {
                        if (declaration.Id is not Identifier id)
                        {
                            return false;
                        }

                        if (declaration.Init != null)
                        {
                            if (!TryParseExpression(declaration.Init, out var initExpr) || initExpr == null)
                            {
                                return false;
                            }

                            var symbol = _currentScope.FindSymbol(id.Name);
                                expressions.Add(new HIRAssignmentExpression(symbol, Acornima.Operator.Assignment, initExpr)
                                {
                                    IsBindingInitialization = true
                                });
                        }
                    }

                    expressions.Add(new HIRLiteralExpression(JavascriptType.Undefined, null));
                    hirExpr = expressions.Count == 1 ? expressions[0] : new HIRSequenceExpression(expressions);
                    return true;
                }
            }
        }

        return false;
    }

    private static bool TryCreateClassExpressionNameValue(Symbol symbol, out HIRExpression? hirExpr)
    {
        hirExpr = null;
        var binding = symbol.BindingInfo;
        if (binding.DeclaringScope.Kind != ScopeKind.Class
            || binding.DeclaringScope.AstNode is not ClassExpression classExpression
            || classExpression.Id is not Identifier className
            || !string.Equals(className.Name, binding.Name, StringComparison.Ordinal))
        {
            return false;
        }

        hirExpr = new HIRVariableExpression(symbol);
        return true;
    }

    private static Expression? UnwrapExpression(Expression? expression)
    {
        while (true)
        {
            expression = expression switch
            {
                ParenthesizedExpression parenthesized => parenthesized.Expression,
                ChainExpression chain => chain.Expression,
                _ => expression
            };

            if (expression is not ParenthesizedExpression and not ChainExpression)
            {
                return expression;
            }
        }
    }

    private Scope? FindFunctionScopeForFunctionExpression(FunctionExpression funcExpr)
    {
        var scope = FindChildScopeForAstNode(funcExpr);
        if (scope != null)
        {
            return scope;
        }

        foreach (var child in _currentScope.Children)
        {
            if (child.Kind != ScopeKind.Function)
            {
                continue;
            }

            if (ReferenceEquals(child.AstNode, funcExpr)
                || child.AstNode is MethodDefinition methodDefinition && ReferenceEquals(methodDefinition.Value, funcExpr))
            {
                return child;
            }
        }

        var root = _currentScope;
        while (root.Parent != null)
        {
            root = root.Parent;
        }

        return FindDescendantFunctionScopeForFunctionExpression(root, funcExpr);
    }

    private static Scope? FindDescendantFunctionScopeForFunctionExpression(
        Scope scope,
        FunctionExpression funcExpr)
    {
        foreach (var child in scope.Children)
        {
            if (child.Kind == ScopeKind.Function
                && (ReferenceEquals(child.AstNode, funcExpr)
                    || child.AstNode is MethodDefinition methodDefinition
                    && ReferenceEquals(methodDefinition.Value, funcExpr)))
            {
                return child;
            }

            var nested = FindDescendantFunctionScopeForFunctionExpression(child, funcExpr);
            if (nested != null)
            {
                return nested;
            }
        }

        return null;
    }

    private static string? GetMaterializedBlockScopeName(Scope? scope)
    {
        // Uncaptured block bindings lower to IL locals, so only blocks with runtime
        // field storage need a lexical-environment instance.
        return scope?.RequiresRuntimeBlockScopeInstance == true
            ? ScopeNaming.GetRegistryScopeName(scope)
            : null;
    }

    private bool TryGetEnclosingClassDefinition([NotNullWhen(true)] out Scope? classScope, [NotNullWhen(true)] out ClassBody? classBody)
    {
        classScope = null;
        classBody = null;

        var current = _currentScope;
        while (current != null)
        {
            if (current.Kind == ScopeKind.Class)
            {
                switch (current.AstNode)
                {
                    case ClassDeclaration declaration:
                        classScope = current;
                        classBody = declaration.Body;
                        return true;
                    case ClassExpression expression:
                        classScope = current;
                        classBody = expression.Body;
                        return true;
                }
            }

            current = current.Parent;
        }

        return false;
    }

    private bool TryResolvePrivateAccessorOrMethod(
        PrivateIdentifier privateIdentifier,
        [NotNullWhen(true)] out Scope? classScope,
        out string? getterMethodName,
        out string? setterMethodName,
        out string? methodName,
        out bool hasAccessor)
    {
        getterMethodName = null;
        setterMethodName = null;
        methodName = null;
        hasAccessor = false;

        if (!TryGetPrivateMemberClassDefinition(privateIdentifier.Name, out classScope, out var classBody))
        {
            return false;
        }

        foreach (var method in classBody.Body.OfType<MethodDefinition>())
        {
            if (method.Key is not PrivateIdentifier methodPrivateId
                || !string.Equals(methodPrivateId.Name, privateIdentifier.Name, StringComparison.Ordinal))
            {
                continue;
            }

            if (method.Kind == PropertyKind.Get)
            {
                hasAccessor = true;
                getterMethodName = ClassElementNames.ManglePrivateAccessorMethodName("get", privateIdentifier.Name);
            }
            else if (method.Kind == PropertyKind.Set)
            {
                hasAccessor = true;
                setterMethodName = ClassElementNames.ManglePrivateAccessorMethodName("set", privateIdentifier.Name);
            }
            else
            {
                methodName = ClassElementNames.ManglePrivateMethodName(privateIdentifier.Name);
            }
        }

        return getterMethodName != null || setterMethodName != null || methodName != null || hasAccessor;
    }

    private bool TryGetPrivateMemberClassDefinition(
        string name,
        [NotNullWhen(true)] out Scope? classScope,
        [NotNullWhen(true)] out ClassBody? classBody)
    {
        for (var current = _currentScope; current != null; current = current.Parent)
        {
            if (current.Kind != ScopeKind.Class)
            {
                continue;
            }

            var body = current.AstNode switch
            {
                ClassDeclaration declaration => declaration.Body,
                ClassExpression expression => expression.Body,
                _ => null
            };
            if (body == null || !body.Body.Any(element => element switch
                {
                    PropertyDefinition field => field.Key is PrivateIdentifier key && key.Name == name,
                    MethodDefinition method => method.Key is PrivateIdentifier key && key.Name == name,
                    _ => false
                }))
            {
                continue;
            }

            classScope = current;
            classBody = body;
            return true;
        }

        classScope = null;
        classBody = null;
        return false;
    }

    public void AddPrologueStatement([In, NotNull] HIRStatement statement)
    {
        ArgumentNullException.ThrowIfNull(statement, nameof(statement));
        _statements.Add(statement);
    }

    /// <summary>
    /// Yields hoistable function declarations, unwrapping native ES module export wrappers
    /// (<c>export function f(){}</c> / <c>export default function f(){}</c>) so their bindings are
    /// hoisted and materialized like ordinary top-level function declarations.
    /// </summary>
    private IEnumerable<FunctionDeclaration> EnumerateHoistableFunctionDeclarations(IEnumerable<Acornima.Ast.Statement> statements)
    {
        var isNativeEsm = _currentScope.Kind == ScopeKind.Global && _currentScope.EsModuleLink != null;
        foreach (var statement in statements)
        {
            switch (statement)
            {
                case FunctionDeclaration functionDeclaration:
                    yield return functionDeclaration;
                    break;
                case ExportNamedDeclaration { Declaration: FunctionDeclaration exportedFunction } when isNativeEsm:
                    yield return exportedFunction;
                    break;
                case ExportDefaultDeclaration { Declaration: FunctionDeclaration defaultFunction } when isNativeEsm:
                    // Named and anonymous `export default function` declarations (including async and
                    // generator forms) are hoistable declarations, hoisted like ordinary top-level
                    // function declarations.
                    yield return defaultFunction;
                    break;
            }
        }
    }

    private bool TryAppendHoistedFunctionDeclarations(
        IEnumerable<Acornima.Ast.Statement> statements,
        List<HIRStatement> hirStatements)
    {
        if (_currentScope.Kind is not (ScopeKind.Global or ScopeKind.Function or ScopeKind.Block))
        {
            return true;
        }

        // Function declarations are hoisted in JavaScript: the binding is initialized to the function
        // object before any statements execute (including `module.exports = Foo;` patterns).
        // The two-phase compilation pipeline compiles the callable bodies separately, but we still
        // must emit runtime initialization in the executable body.
        foreach (var fd in EnumerateHoistableFunctionDeclarations(statements))
        {
            if (!HIRBuilder.ParamsSupportedForIR(fd.Params))
            {
                return false;
            }

            var functionScope = FindChildScopeForAstNode(fd);
            if (functionScope == null)
            {
                return false;
            }

            string bindingName;
            CallableId callableId;
            if (fd.Id is Identifier id && !string.IsNullOrWhiteSpace(id.Name))
            {
                bindingName = id.Name;

                var root = _currentScope;
                while (root.Parent != null)
                {
                    root = root.Parent;
                }
                var moduleName = root.Name;
                var declaringScopeName = _currentScope.Kind == ScopeKind.Global
                    ? moduleName
                    : $"{moduleName}/{_currentScope.GetQualifiedName()}";

                callableId = new CallableId
                {
                    Kind = CallableKind.FunctionDeclaration,
                    DeclaringScopeName = declaringScopeName,
                    Name = id.Name,
                    Location = functionScope.Name == id.Name ? default : SourceLocation.FromNode(fd),
                    JsParamCount = fd.Params.Count(p => p is not Acornima.Ast.RestElement),
                    NeedsArgumentsObject = functionScope.NeedsArgumentsObject,
                    HasRestParameters = functionScope.HasRestParameters,
                    UsesMappedArgumentsObject = ArgumentsObjectSemantics.UsesMappedArgumentsObject(functionScope),
                    ArgumentsParameterNames = ArgumentsObjectSemantics.GetMappedParameterNames(functionScope),
                    IncludeCalleeInArgumentsObject = functionScope.NeedsArgumentsObject && ArgumentsObjectSemantics.UsesMappedArgumentsObject(functionScope),
                    HasRestrictedFunctionProperties = ArgumentsObjectSemantics.IsStrictScope(functionScope),
                    Semantics = CallableSemantics.FromNode(
                        fd,
                        CallableKind.FunctionDeclaration,
                        ArgumentsObjectSemantics.IsStrictScope(functionScope)),
                    AstNode = fd
                };
            }
            else if (functionScope.Callable != null)
            {
                // Anonymous `export default function` (native ESM only): the scope builder bound it
                // under a synthetic Closure{N} name and callable discovery already produced its
                // CallableId. Reuse both so the hoisted value matches the declared callable.
                bindingName = functionScope.Name;
                callableId = functionScope.Callable;
            }
            else
            {
                // Anonymous function declarations are otherwise not valid standard JavaScript syntax.
                continue;
            }

            var symbol = _currentScope.FindSymbol(bindingName);
            var funcValue = new HIRFunctionExpression(callableId, functionScope)
            {
                PrivateOwnerRegistryClassName = GetFunctionPrivateOwnerRegistryClassName(fd),
                MaterializationDecision = symbol.BindingInfo.CallableMaterialization
                    ?? CallableMaterializationDecision.UnboundEvaluation
            };
            hirStatements.Add(new HIRVariableDeclaration(symbol, funcValue));
        }

        return true;
    }

    public bool TryParseStatementsToList([In, NotNull] IEnumerable<Acornima.Ast.Statement> statements, out List<HIRStatement> hirStatements)
    {
        hirStatements = new List<HIRStatement>(_statements.Count + 16);
        hirStatements.AddRange(_statements);
        if (_currentScope.Kind != ScopeKind.Global)
        {
            foreach (var binding in _currentScope.Bindings.Values)
            {
                if (binding.IsAnnexBHoistedVariable)
                {
                    hirStatements.Add(new HIRVariableDeclaration(new Symbol(binding), null));
                }
            }
        }
        if (!TryAppendHoistedFunctionDeclarations(statements, hirStatements))
        {
            return false;
        }

        var documentId = GetCurrentDocumentId();

        foreach (var statement in statements)
        {
            var span = TryGetDebugSequencePointOverride(statement, out var overrideSpan)
                ? overrideSpan
                : SourceSpan.FromNode(statement, documentId);

            hirStatements.Add(new HIRSequencePointStatement
            {
                Span = span
            });

            if (!TryParseStatement(statement, out var hirStatement))
            {
                Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                    $"HIR parse failed for statement {statement.Type}");
                return false;
            }
            hirStatements.Add(hirStatement!);
        }

        return true;
    }

    private static int FindInitializerInsertionIndexForDerivedConstructor(
        IReadOnlyList<HIRStatement> bodyStatements,
        IReadOnlyList<HIRStatement> initStatements)
    {
        var directSuperCallIndex = bodyStatements
            .Select((statement, index) => (statement, index))
            .FirstOrDefault(entry =>
                entry.statement is HIRExpressionStatement expressionStatement
                && expressionStatement.Expression is HIRCallExpression callExpression
                && callExpression.Callee is HIRSuperExpression)
            .index;

        if (directSuperCallIndex > 0
            || (bodyStatements.Count > 0
                && bodyStatements[0] is HIRExpressionStatement firstExpressionStatement
                && firstExpressionStatement.Expression is HIRCallExpression firstCallExpression
                && firstCallExpression.Callee is HIRSuperExpression))
        {
            return directSuperCallIndex;
        }

        if (!HasOnlyScopesInitialization(initStatements))
        {
            return -1;
        }

        for (int i = 0; i < bodyStatements.Count; i++)
        {
            if (StatementContainsDirectSuperCall(bodyStatements[i]))
            {
                return i;
            }
        }

        return -1;
    }

    private static bool HasOnlyScopesInitialization(IReadOnlyList<HIRStatement> initStatements)
        => initStatements.Count > 0
        && initStatements.All(statement =>
            statement is HIRStoreUserClassInstanceFieldStatement instanceFieldStore
            && instanceFieldStore.IsPrivateField
            && string.Equals(instanceFieldStore.FieldName, "_scopes", StringComparison.Ordinal));

    private static bool StatementContainsDirectSuperCall(HIRStatement statement)
        => statement switch
        {
            HIRExpressionStatement expressionStatement => ExpressionContainsDirectSuperCall(expressionStatement.Expression),
            HIRBlock block => block.Statements.Any(StatementContainsDirectSuperCall),
            _ => false
        };

    private static bool ExpressionContainsDirectSuperCall(HIRExpression expression)
        => expression switch
        {
            HIRCallExpression callExpression => callExpression.Callee is HIRSuperExpression
                || ExpressionContainsDirectSuperCall(callExpression.Callee)
                || callExpression.Arguments.Any(ExpressionContainsDirectSuperCall),
            HIRIndexAccessExpression indexAccessExpression => ExpressionContainsDirectSuperCall(indexAccessExpression.Object)
                || ExpressionContainsDirectSuperCall(indexAccessExpression.Index),
            HIRPropertyAccessExpression propertyAccessExpression => ExpressionContainsDirectSuperCall(propertyAccessExpression.Object),
            HIRChainExpression chainExpression =>
                (chainExpression.BaseExpression is HIRSuperExpression
                    && chainExpression.Segments.FirstOrDefault()
                        is HIRChainCallSegment)
                || ExpressionContainsDirectSuperCall(chainExpression.BaseExpression)
                || chainExpression.Segments.Any(segment => segment switch
                {
                    HIRChainIndexSegment index =>
                        ExpressionContainsDirectSuperCall(index.Index),
                    HIRChainCallSegment call =>
                        call.Arguments.Any(ExpressionContainsDirectSuperCall),
                    _ => false
                }),
            HIRArrowFunctionExpression arrowFunctionExpression =>
                arrowFunctionExpression.ContainsSuperConstructorCallInBody,
            _ => false
        };

    private bool TryGetDebugSequencePointOverride(Statement statement, out SourceSpan span)
    {
        var scope = _rootScope;
        while (scope != null)
        {
            if (scope.DebugSequencePointOverrides.TryGetValue(statement, out span))
            {
                return true;
            }

            scope = scope.Parent;
        }

        span = default;
        return false;
    }

    private string GetCurrentDocumentId()
    {
        // Currently the best stable identifier available throughout the pipeline is the module id
        // (global scope name). PDB generation can later map this to an actual file path.
        var scope = _currentScope;
        while (scope.Parent != null)
        {
            scope = scope.Parent;
        }

        return scope.Name;
    }

    public bool TryParseExpressionForPrologue([In, NotNull] Acornima.Ast.Expression expression, out HIRExpression? hirExpression)
    {
        return TryParseExpression(expression, out hirExpression);
    }

    public bool TryBuildClassStaticInitializationStatements(
        [In, NotNull] Node classNode,
        [In, NotNull] Scope classScope,
        out List<HIRStatement> statements,
        out int classNameBindingInsertIndex)
    {
        statements = new List<HIRStatement>();
        classNameBindingInsertIndex = -1;

        var classBody = classNode switch
        {
            ClassDeclaration classDeclarationNode => classDeclarationNode.Body,
            ClassExpression classExpression => classExpression.Body,
            _ => null
        };

        if (classBody == null)
        {
            return true;
        }

        var skipPublicStaticMethodBrand = classBody.Body.OfType<PropertyDefinition>()
            .Any(field => field.Static && field.Key is PrivateIdentifier)
            && !classBody.Body.OfType<MethodDefinition>()
                .Any(method => method.Static && method.Key is PrivateIdentifier);
        var registryClassName = GetRegistryClassName(classScope);
        var classTypeExpr = new HIRUserClassTypeExpression(registryClassName);
        var prototypeTypeExpr = new HIRPropertyAccessExpression(classTypeExpr, "prototype");
        var staticInitializers = new List<HIRStatement>();
        var hasElementDecorators = false;
        var omitEagerMetadata = classNode is ClassDeclaration classDeclaration
            && CanOmitEagerClassMetadata(classDeclaration)
            && !classBody.Body.OfType<MethodDefinition>().Any(method => method.Key is PrivateIdentifier);
        var previousScope = _currentScope;
        var previousStaticThisRegistryClassName = _staticThisRegistryClassName;
        _currentScope = classScope;
        _staticThisRegistryClassName = registryClassName;

        try
        {
            foreach (var element in classBody.Body)
            {
                if (!TryBuildClassElementDecoratorPreparation(element, registryClassName, out var preparation))
                    return false;
                if (preparation != null)
                {
                    statements.Add(new HIRExpressionStatement(preparation));
                    hasElementDecorators = true;
                }
                switch (element)
                {
                    case PropertyDefinition instanceField when !instanceField.Static
                        && instanceField.Computed
                        && !ClassElementNames.TryGetPropertyName(instanceField.Key, computed: true, out _):
                    {
                        var evaluationBuilder = CreateClassElementEvaluationBuilder(classScope);
                        if (!evaluationBuilder.TryParseExpressionForPrologue(instanceField.Key, out var key)
                            || key == null)
                        {
                            Jroc.IR.IRPipelineMetrics.RecordFailure("Could not evaluate computed instance field name.");
                            return false;
                        }
                        statements.Add(new HIRExpressionStatement(
                            new HIRCaptureClassComputedFieldKeyExpression(
                                classTypeExpr,
                                ClassElementNames.GetFieldIdentity(instanceField),
                                key)));
                        break;
                    }
                    case PropertyDefinition propertyDefinition when propertyDefinition.Static:
                    {
                        var propertyValueExpr = propertyDefinition.Value is Expression propertyInit
                            ? propertyInit
                            : null;
                        HIRExpression? hirValue = propertyValueExpr != null
                            ? null
                            : new HIRLiteralExpression(JavascriptType.Undefined, null);

                        if (propertyValueExpr != null
                            && (!TryParseExpressionForPrologue(propertyValueExpr, out hirValue) || hirValue == null))
                        {
                            Jroc.IR.IRPipelineMetrics.RecordFailure($"HIR parse failed for static property initializer expression {propertyValueExpr.Type}");
                            return false;
                        }

                        string? computedStaticFieldName = null;
                        var hasResolvedStaticFieldName = propertyDefinition.Computed
                            && ClassElementNames.TryGetPropertyName(propertyDefinition.Key, computed: true, out computedStaticFieldName)
                            && !string.IsNullOrWhiteSpace(computedStaticFieldName);

                        if (propertyDefinition.Computed)
                        {
                            HIRExpression hirKey;
                            if (hasResolvedStaticFieldName)
                            {
                                hirKey = new HIRLiteralExpression(JavascriptType.String, computedStaticFieldName);
                            }
                            else
                            {
                                var evaluationBuilder = CreateClassElementEvaluationBuilder(classScope);
                                if (!evaluationBuilder.TryParseExpressionForPrologue((Expression)propertyDefinition.Key, out var parsedKey) || parsedKey == null)
                                {
                                    Jroc.IR.IRPipelineMetrics.RecordFailure($"HIR parse failed for computed static property key expression {propertyDefinition.Key.Type}");
                                    return false;
                                }

                                statements.Add(new HIRExpressionStatement(
                                    new HIRCaptureClassComputedFieldKeyExpression(
                                        classTypeExpr,
                                        ClassElementNames.GetFieldIdentity(propertyDefinition),
                                        parsedKey)));
                                hirKey = new HIRClassComputedFieldKeyExpression(
                                    registryClassName,
                                    ClassElementNames.GetFieldIdentity(propertyDefinition),
                                    classTypeExpr);
                            }

                            staticInitializers.Add(new HIRExpressionStatement(
                                new HIRDefineClassDataPropertyExpression(
                                    classTypeExpr,
                                    hirKey,
                                    hirValue!,
                                    isField: true)));
                            break;
                        }

                        if (propertyDefinition.Key is not Identifier and not PrivateIdentifier
                            && ClassElementNames.TryGetPropertyName(propertyDefinition.Key, computed: false, out var literalStaticFieldName))
                        {
                            staticInitializers.Add(new HIRExpressionStatement(
                                new HIRDefineClassDataPropertyExpression(
                                    classTypeExpr,
                                    new HIRLiteralExpression(JavascriptType.String, literalStaticFieldName),
                                    hirValue!,
                                    isField: true)
                                {
                                    DecoratedFieldOwner = propertyDefinition.Decorators.Count > 0 ? registryClassName : null,
                                    DecoratedFieldName = literalStaticFieldName
                                }));
                            break;
                        }

                        if (propertyDefinition.Key is PrivateIdentifier priv)
                        {
                            staticInitializers.Add(new HIRStoreUserClassStaticFieldStatement
                            {
                                RegistryClassName = registryClassName,
                                FieldName = priv.Name,
                                IsPrivateField = true,
                                Value = hirValue!,
                                Location = SourceLocation.FromNode(propertyDefinition)
                            });
                        }
                        else if (propertyDefinition.Key is Identifier pid)
                        {
                            staticInitializers.Add(new HIRStoreUserClassStaticFieldStatement
                            {
                                RegistryClassName = registryClassName,
                                FieldName = pid.Name,
                                IsPrivateField = false,
                                HasDecorators = propertyDefinition.Decorators.Count > 0,
                                Value = hirValue!,
                                Location = SourceLocation.FromNode(propertyDefinition)
                            });
                        }
                        break;
                    }

                    case MethodDefinition methodDefinition
                        when !ClassElementNames.IsConstructor(methodDefinition)
                            && methodDefinition.Kind is PropertyKind.Get or PropertyKind.Set
                            && methodDefinition.Key is not PrivateIdentifier
                            && ClassElementNames.TryGetPropertyName(methodDefinition.Key, methodDefinition.Computed, out var accessorName)
                            && accessorName != null:
                    {
                        HIRExpression targetExpr = methodDefinition.Static ? classTypeExpr : prototypeTypeExpr;
                        var keyExpr = new HIRLiteralExpression(JavascriptType.String, accessorName);
                        var clrMethodName = ClassElementNames.GetMethodRegistryName(methodDefinition);
                        var functionName = methodDefinition.Kind == PropertyKind.Get
                            ? $"get {accessorName}"
                            : $"set {accessorName}";
                        var isPrivate = methodDefinition.Key is PrivateIdentifier;
                        var methodFunction = (FunctionExpression)methodDefinition.Value;
                        HIRExpression definitionExpression = new HIRDefineClassAccessorMethodPropertyExpression(
                            targetExpr,
                            classTypeExpr,
                            keyExpr,
                            classScope,
                            CreateClassMethodCallableId(classScope, methodDefinition),
                            clrMethodName,
                            CountExpectedFunctionLength(methodFunction.Params),
                            functionName,
                            methodDefinition.Static,
                            isPrivate,
                            methodDefinition.Kind == PropertyKind.Set,
                            methodFunction.Generator,
                            methodFunction.Async,
                            skipPublicStaticMethodBrand);

                        statements.Add(new HIRExpressionStatement(definitionExpression));
                        break;
                    }

                    case MethodDefinition methodDefinition
                        when !ClassElementNames.IsConstructor(methodDefinition)
                            && methodDefinition.Kind != PropertyKind.Get
                            && methodDefinition.Kind != PropertyKind.Set
                            && (!methodDefinition.Computed
                                || ClassElementNames.TryGetPropertyName(methodDefinition.Key, computed: true, out _)):
                    {
                        if (methodDefinition.Value is not FunctionExpression methodFunction)
                        {
                            break;
                        }

                        if (omitEagerMetadata)
                        {
                            break;
                        }

                        var isPrivate = methodDefinition.Key is PrivateIdentifier;
                        var clrMethodName = ClassElementNames.GetMethodRegistryName(methodDefinition);
                        var propertyKey = isPrivate
                            ? clrMethodName
                            : ClassElementNames.TryGetPropertyName(methodDefinition.Key, methodDefinition.Computed, out var resolvedName)
                                && resolvedName != null
                                    ? resolvedName!
                                    : clrMethodName;
                        var functionName = methodDefinition.Key is PrivateIdentifier privateIdentifier
                            ? $"#{privateIdentifier.Name}"
                            : propertyKey;

                        var definition = new HIRClassMethodDataPropertyDefinition(
                            CreateClassMethodCallableId(classScope, methodDefinition),
                            propertyKey,
                            clrMethodName,
                            CountExpectedFunctionLength(methodFunction.Params),
                            functionName,
                            methodDefinition.Static,
                            isPrivate,
                            methodFunction.Generator,
                            methodFunction.Async);

                        AppendClassMethodDataPropertyDefinition(
                            statements,
                            classTypeExpr,
                            prototypeTypeExpr,
                            classScope,
                            definition,
                            skipPublicStaticMethodBrand);
                        break;
                    }

                    case MethodDefinition methodDefinition when methodDefinition.Computed
                        && !ClassElementNames.TryGetPropertyName(methodDefinition.Key, computed: true, out _):
                    {
                        var evaluationBuilder = CreateClassElementEvaluationBuilder(classScope, registryClassName);
                        if (!evaluationBuilder.TryParseExpressionForPrologue((Expression)methodDefinition.Key, out var hirKey) || hirKey == null)
                        {
                            Jroc.IR.IRPipelineMetrics.RecordFailure($"HIR parse failed for computed class element key expression {methodDefinition.Key.Type}");
                            return false;
                        }

                        if (!TryParseExpressionForPrologue((Expression)methodDefinition.Value, out var hirMethodValue) || hirMethodValue == null)
                        {
                            Jroc.IR.IRPipelineMetrics.RecordFailure($"HIR parse failed for computed class element value expression {methodDefinition.Value.Type}");
                            return false;
                        }

                        HIRExpression targetExpr = methodDefinition.Static ? classTypeExpr : prototypeTypeExpr;
                        HIRExpression definitionExpression = methodDefinition.Kind switch
                        {
                            PropertyKind.Get => new HIRDefineClassAccessorPropertyExpression(targetExpr, hirKey, hirMethodValue, null),
                            PropertyKind.Set => new HIRDefineClassAccessorPropertyExpression(targetExpr, hirKey, null, hirMethodValue),
                            _ => new HIRDefineClassDataPropertyExpression(targetExpr, hirKey, hirMethodValue)
                        };

                        statements.Add(new HIRExpressionStatement(
                            definitionExpression));
                        break;
                    }

                    case StaticBlock staticBlock:
                    {
                        var staticBlockScope = FindChildScopeForAstNode(staticBlock);
                        if (staticBlockScope == null)
                        {
                            Jroc.IR.IRPipelineMetrics.RecordFailure("Class static block scope was not discovered.");
                            return false;
                        }
                        _currentScope = staticBlockScope;
                        try
                        {
                            if (!TryParseStatementsToList(staticBlock.Body, out var staticBlockStatements))
                            {
                                return false;
                            }
                            staticInitializers.Add(new HIRBlock(
                                staticBlockStatements,
                                GetMaterializedBlockScopeName(staticBlockScope))
                            {
                                ResourceKind = GetResourceKind(staticBlockStatements)
                            });
                        }
                        finally
                        {
                            _currentScope = classScope;
                        }
                        break;
                    }
                }
            }

            classNameBindingInsertIndex = statements.Count;
            if (hasElementDecorators)
                statements.Add(new HIRExpressionStatement(new HIRApplyClassElementDecoratorsExpression(registryClassName)));
            statements.AddRange(staticInitializers);
            return true;
        }
        finally
        {
            _currentScope = previousScope;
            _staticThisRegistryClassName = previousStaticThisRegistryClassName;
        }
    }

    private static Scope GetClassElementEvaluationScope(Scope classScope)
        => classScope;

    private HIRMethodBuilder CreateClassElementEvaluationBuilder(Scope classScope, string? staticThisRegistryClassName = null)
    {
        var builder = new HIRMethodBuilder(GetClassElementEvaluationScope(classScope))
        {
            _staticThisRegistryClassName = staticThisRegistryClassName
        };
        return builder;
    }

    private bool CanOmitEagerClassMetadata(ClassDeclaration classDeclaration)
    {
        if (_eagerClassMetadataOmissionCache.TryGetValue(classDeclaration, out var cachedResult))
        {
            return cachedResult;
        }

        var result = CanOmitEagerClassMetadataCore(classDeclaration);
        _eagerClassMetadataOmissionCache[classDeclaration] = result;
        return result;
    }

    private bool CanOmitEagerClassMetadataCore(ClassDeclaration classDeclaration)
    {
        if (classDeclaration.Id is not Identifier classIdentifier
            || string.IsNullOrWhiteSpace(classIdentifier.Name)
            || classDeclaration.SuperClass != null
            || _rootScope.Bindings.TryGetValue(classIdentifier.Name, out var classBinding)
                && classBinding.EsModuleExports is { Count: > 0 })
        {
            return false;
        }

        var directMethodNames = new HashSet<string>(StringComparer.Ordinal);
        foreach (var element in classDeclaration.Body.Body)
        {
            switch (element)
            {
                case MethodDefinition methodDefinition when ClassElementNames.IsConstructor(methodDefinition):
                    break;
                case MethodDefinition methodDefinition:
                    if (methodDefinition.Static
                        || methodDefinition.Computed
                        || methodDefinition.Kind is PropertyKind.Get or PropertyKind.Set
                        || methodDefinition.Key is not Identifier methodIdentifier
                        || methodDefinition.Value is not FunctionExpression methodFunction
                        || methodFunction.Async
                        || methodFunction.Generator)
                    {
                        return false;
                    }

                    directMethodNames.Add(methodIdentifier.Name);
                    break;
                case PropertyDefinition propertyDefinition:
                    if (propertyDefinition.Static
                        || propertyDefinition.Computed
                        || propertyDefinition.Key is PrivateIdentifier)
                    {
                        return false;
                    }
                    break;
                case StaticBlock:
                    return false;
            }
        }

        var className = classIdentifier.Name;
        var directInstanceNames = new HashSet<string>(StringComparer.Ordinal);
        var canOmit = true;

        void CollectDirectInstances(Node? node)
        {
            if (node == null)
            {
                return;
            }

            if (node is VariableDeclarator declarator
                && declarator.Id is Identifier declaredIdentifier
                && IsDirectNewOfClass(declarator.Init as Expression, className))
            {
                directInstanceNames.Add(declaredIdentifier.Name);
            }

            foreach (var child in node.ChildNodes)
            {
                CollectDirectInstances(child);
            }
        }

        void Walk(Node? node, Node? parent = null, Node? grandparent = null)
        {
            if (!canOmit || node == null)
            {
                return;
            }

            switch (node)
            {
                case ClassDeclaration nestedClass when ReferenceEquals(nestedClass, classDeclaration):
                    Walk(nestedClass.Body, nestedClass, parent);
                    return;

                case VariableDeclarator declarator
                    when declarator.Id is Identifier declaredIdentifier
                        && IsDirectNewOfClass(declarator.Init as Expression, className):
                    directInstanceNames.Add(declaredIdentifier.Name);
                    foreach (var argument in ((NewExpression)UnwrapMetadataAnalysisExpression(declarator.Init as Expression)!).Arguments)
                    {
                        Walk(argument as Node, declarator, parent);
                    }
                    return;

                case NewExpression newExpression when IsDirectNewOfClass(newExpression, className):
                    if (!IsAllowedDirectNewUse(newExpression, parent, grandparent, directMethodNames))
                    {
                        canOmit = false;
                        return;
                    }

                    foreach (var argument in newExpression.Arguments)
                    {
                        Walk(argument as Node, newExpression, parent);
                    }
                    return;

                case MemberExpression memberExpression when memberExpression.Object is ThisExpression:
                    if (!IsAllowedThisMemberUse(memberExpression, parent, directMethodNames))
                    {
                        canOmit = false;
                    }
                    return;

                case Identifier identifier when string.Equals(identifier.Name, className, StringComparison.Ordinal):
                    if (!IsAllowedClassIdentifierUse(identifier, parent, classDeclaration))
                    {
                        canOmit = false;
                    }
                    return;

                case Identifier identifier when directInstanceNames.Contains(identifier.Name):
                    if (!IsAllowedDirectInstanceUse(identifier, parent, grandparent, directMethodNames))
                    {
                        canOmit = false;
                    }
                    return;
            }

            foreach (var child in node.ChildNodes)
            {
                Walk(child, node, parent);
                if (!canOmit)
                {
                    return;
                }
            }
        }

        CollectDirectInstances(_rootScope.AstNode);
        Walk(_rootScope.AstNode);
        return canOmit;
    }

    private static Expression? UnwrapMetadataAnalysisExpression(Expression? expression)
    {
        while (expression is ParenthesizedExpression parenthesized)
        {
            expression = parenthesized.Expression;
        }

        return expression;
    }

    private static bool IsDirectNewOfClass(Expression? expression, string className)
    {
        expression = UnwrapMetadataAnalysisExpression(expression);
        return expression is NewExpression { Callee: Identifier callee }
            && string.Equals(callee.Name, className, StringComparison.Ordinal);
    }

    private static bool IsAllowedDirectNewUse(
        NewExpression newExpression,
        Node? parent,
        Node? grandparent,
        HashSet<string> directMethodNames)
    {
        if (parent is VariableDeclarator declarator && ReferenceEquals(declarator.Init, newExpression))
        {
            return true;
        }

        if (parent is ExpressionStatement expressionStatement && ReferenceEquals(expressionStatement.Expression, newExpression))
        {
            return true;
        }

        return parent is MemberExpression memberExpression
            && ReferenceEquals(memberExpression.Object, newExpression)
            && IsDirectMethodCall(memberExpression, grandparent, directMethodNames);
    }

    private static bool IsAllowedClassIdentifierUse(
        Identifier identifier,
        Node? parent,
        ClassDeclaration classDeclaration)
    {
        if (parent is ClassDeclaration parentClass
            && ReferenceEquals(parentClass, classDeclaration)
            && ReferenceEquals(parentClass.Id, identifier))
        {
            return true;
        }

        if (parent is NewExpression newExpression && ReferenceEquals(newExpression.Callee, identifier))
        {
            return true;
        }

        if (parent is MemberExpression { Computed: false } memberExpression
            && ReferenceEquals(memberExpression.Property, identifier))
        {
            return true;
        }

        if (parent is MethodDefinition { Computed: false } methodDefinition
            && ReferenceEquals(methodDefinition.Key, identifier))
        {
            return true;
        }

        // A shorthand key is also a value read and can expose the class.
        return parent is Property { Computed: false, Shorthand: false } property
            && ReferenceEquals(property.Key, identifier);
    }

    private static bool IsAllowedDirectInstanceUse(
        Identifier identifier,
        Node? parent,
        Node? grandparent,
        HashSet<string> directMethodNames)
        => parent is MemberExpression memberExpression
            && ReferenceEquals(memberExpression.Object, identifier)
            && IsDirectMethodCall(memberExpression, grandparent, directMethodNames);

    private static bool IsDirectMethodCall(
        MemberExpression memberExpression,
        Node? parent,
        HashSet<string> directMethodNames)
    {
        if (memberExpression.Computed
            || memberExpression.Property is not Identifier methodIdentifier
            || !directMethodNames.Contains(methodIdentifier.Name))
        {
            return false;
        }

        return parent is CallExpression callExpression
            && ReferenceEquals(callExpression.Callee, memberExpression);
    }

    private static bool IsAllowedThisMemberUse(
        MemberExpression memberExpression,
        Node? parent,
        HashSet<string> directMethodNames)
    {
        if (memberExpression.Computed
            || memberExpression.Property is not Identifier propertyIdentifier)
        {
            return false;
        }

        var propertyName = propertyIdentifier.Name;
        if (string.Equals(propertyName, "constructor", StringComparison.Ordinal)
            || string.Equals(propertyName, "__proto__", StringComparison.Ordinal)
            || string.Equals(propertyName, "prototype", StringComparison.Ordinal))
        {
            return false;
        }

        return !directMethodNames.Contains(propertyName)
            || IsDirectMethodCall(memberExpression, parent, directMethodNames);
    }

    private static void AppendClassMethodDataPropertyDefinition(
        List<HIRStatement> statements,
        HIRExpression classTypeExpr,
        HIRExpression prototypeTypeExpr,
        Scope classScope,
        HIRClassMethodDataPropertyDefinition definition,
        bool skipPublicStaticMethodBrand)
    {
        if (statements.Count > 0
            && statements[^1] is HIRExpressionStatement { Expression: HIRDefineClassMethodDataPropertiesExpression existing }
            && ReferenceEquals(existing.ClassScope, classScope))
        {
            existing.MethodDefinitions.Add(definition);
            return;
        }

        statements.Add(new HIRExpressionStatement(
            new HIRDefineClassMethodDataPropertiesExpression(
                classTypeExpr,
                prototypeTypeExpr,
                classScope,
                new List<HIRClassMethodDataPropertyDefinition> { definition },
                skipPublicStaticMethodBrand)));
    }

    private static CallableId CreateClassMethodCallableId(
        Scope classScope,
        MethodDefinition methodDefinition)
    {
        var className = classScope.AstNode switch
        {
            ClassDeclaration { Id: Identifier id } => id.Name,
            ClassExpression { Id: Identifier id } => id.Name,
            _ => classScope.Name
        };
        if (!ClassElementNames.TryGetPropertyName(
                methodDefinition.Key,
                methodDefinition.Computed,
                out var methodName)
            || methodName == null)
        {
            throw new InvalidOperationException(
                "A generated class method object requires a stable property name.");
        }

        var kind = methodDefinition.Kind switch
        {
            PropertyKind.Get => methodDefinition.Static
                ? CallableKind.ClassStaticGetter
                : CallableKind.ClassGetter,
            PropertyKind.Set => methodDefinition.Static
                ? CallableKind.ClassStaticSetter
                : CallableKind.ClassSetter,
            _ => methodDefinition.Static
                ? CallableKind.ClassStaticMethod
                : CallableKind.ClassMethod
        };
        var effectiveMethodName = methodDefinition.Key is PrivateIdentifier
            ? methodDefinition.Kind switch
            {
                PropertyKind.Get =>
                    ClassElementNames.ManglePrivateAccessorMethodName(
                        "get",
                        methodName),
                PropertyKind.Set =>
                    ClassElementNames.ManglePrivateAccessorMethodName(
                        "set",
                        methodName),
                _ => ClassElementNames.ManglePrivateMethodName(methodName)
            }
            : methodName;
        var callableName = kind switch
        {
            CallableKind.ClassGetter or CallableKind.ClassStaticGetter =>
                JavaScriptCallableNaming.MakeClassAccessorCallableName(
                    className,
                    "get",
                    effectiveMethodName),
            CallableKind.ClassSetter or CallableKind.ClassStaticSetter =>
                JavaScriptCallableNaming.MakeClassAccessorCallableName(
                    className,
                    "set",
                    effectiveMethodName),
            _ => JavaScriptCallableNaming.MakeClassMethodCallableName(
                className,
                effectiveMethodName)
        };

        var methodFunction = (FunctionExpression)methodDefinition.Value;
        var methodScope = classScope.Children.FirstOrDefault(scope =>
            ReferenceEquals(scope.AstNode, methodFunction));
        var root = classScope;
        while (root.Parent != null)
        {
            root = root.Parent;
        }
        var parentScope = classScope.Parent;
        var declaringScopeName = parentScope == null
            || parentScope.Kind == ScopeKind.Global
                ? root.Name
                : $"{root.Name}/{parentScope.GetQualifiedName()}";

        return new CallableId
        {
            Kind = kind,
            DeclaringScopeName = declaringScopeName,
            Name = callableName,
            Location = SourceLocation.FromNode(methodDefinition),
            JsParamCount = methodFunction.Params.Count(parameter =>
                parameter is not RestElement),
            NeedsArgumentsObject = methodScope?.NeedsArgumentsObject ?? false,
            HasRestParameters = methodScope?.HasRestParameters ?? false,
            UsesMappedArgumentsObject = methodScope != null
                && ArgumentsObjectSemantics.UsesMappedArgumentsObject(methodScope),
            ArgumentsParameterNames = methodScope != null
                ? ArgumentsObjectSemantics.GetMappedParameterNames(methodScope)
                : Array.Empty<string>(),
            IncludeCalleeInArgumentsObject = false,
            HasRestrictedFunctionProperties = true,
            IsMethodDefinition = true,
            IsAccessorDefinition =
                methodDefinition.Kind is PropertyKind.Get or PropertyKind.Set,
            Semantics = CallableSemantics.FromNode(
                methodDefinition,
                kind,
                hasRestrictedFunctionProperties: true,
                isMethodDefinition: true),
            AstNode = methodDefinition
        };
    }

    private static int CountExpectedFunctionLength(NodeList<Node> parameters)
    {
        var count = 0;
        foreach (var parameter in parameters)
        {
            if (parameter is RestElement or AssignmentPattern)
            {
                break;
            }

            count++;
        }

        return count;
    }

    public bool TryParseStatements([In, NotNull] IEnumerable<Acornima.Ast.Statement> statements, IReadOnlyList<HIRPattern> parameters, out HIRMethod? method)
    {
        method = null;

        if (!TryParseStatementsToList(statements, out var hirStatements))
        {
            return false;
        }

        method = new HIRMethod
        {
            Parameters = parameters,
            IsLexicallyEnclosedByDerivedConstructor = _isLexicallyEnclosedByDerivedConstructor,
            CaptureScriptCompletion = CaptureScriptCompletion,
            Body = CreateMethodBodyBlock(hirStatements)
        };

        return true;
    }

    public bool TryParseConciseBodyExpression([In, NotNull] Acornima.Ast.Expression expression, IReadOnlyList<HIRPattern> parameters, out HIRMethod? method)
    {
        method = null;

        if (!TryParseExpression(expression, out var hirExpr))
        {
            return false;
        }

        method = new HIRMethod
        {
            Parameters = parameters,
            IsLexicallyEnclosedByDerivedConstructor = _isLexicallyEnclosedByDerivedConstructor,
            Body = new HIRBlock(new List<HIRStatement> { new HIRReturnStatement(hirExpr) })
        };

        return true;
    }

    internal HIRBlock CreateMethodBodyBlock(List<HIRStatement> statements)
    {
        return new HIRBlock(statements, GetMaterializedBlockScopeName(_currentScope))
        {
            ResourceKind = GetResourceKind(statements)
        };
    }

    public bool TryParseParameters(in NodeList<Node> parameters, [NotNullWhen(true)] out IReadOnlyList<HIRPattern>? hirParameters)
    {
        hirParameters = null;

        var patterns = new List<HIRPattern>(parameters.Count);
        foreach (var param in parameters)
        {
            if (!TryParsePattern(param, out var pattern) || pattern == null)
            {
                return false;
            }
            patterns.Add(pattern);
        }

        hirParameters = patterns;
        return true;
    }

    private bool TryParseIfBranch(Statement branch, out HIRStatement? hirStatement)
    {
        if (branch is not FunctionDeclaration { Id: Identifier id }
            || FindChildScopeForAstNode(id) is not { Kind: ScopeKind.Block } blockScope)
        {
            return TryParseNestedStatement(branch, out hirStatement);
        }

        var previousScope = _currentScope;
        _currentScope = blockScope;
        try
        {
            hirStatement = null;
            var statements = new List<HIRStatement>();
            if (!TryAppendHoistedFunctionDeclarations([branch], statements)
                || !TryParseNestedStatement(branch, out var declaration))
            {
                return false;
            }

            statements.Add(declaration!);
            hirStatement = new HIRBlock(statements, GetMaterializedBlockScopeName(blockScope));
            return true;
        }
        finally
        {
            _currentScope = previousScope;
        }
    }

    private bool TryParseStatement(Acornima.Ast.Statement statement, out HIRStatement? hirStatement)
    {
        hirStatement = null;

        switch (statement)
        {
            case EmptyStatement:
            case DebuggerStatement:
                // This host does not supply a debugger statement hook.
                hirStatement = new HIRBlock([]);
                return true;

            case VariableDeclaration declStmt:
                // Variable declarations can have multiple declarators, handle them as a block
                var declStatements = new List<HIRStatement>();
                foreach (var decl in declStmt.Declarations)
                {
                    if (!TryParseDeclarator(decl, out var declHir))
                    {
                        return false;
                    }
                    declStatements.Add(MarkResourceDeclaration(declHir!, declStmt.Kind));
                }
                // If single declaration, return it directly; otherwise wrap in block
                hirStatement = declStatements.Count == 1
                    ? declStatements[0]
                    : new HIRBlock(declStatements);
                return true;

            case ExpressionStatement exprStmt:
                if (!TryParseExpression(exprStmt.Expression, out var hirExpr))
                {
                    Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                        $"HIR parse failed for expression statement {exprStmt.Expression.Type}");
                    return false;
                }
                hirStatement = new HIRExpressionStatement(hirExpr!) { CaptureScriptCompletion = CaptureScriptCompletion };
                return true;

            case IfStatement ifStmt:
                if (!TryParseExpression(ifStmt.Test, out var testExpr))
                {
                    return false;
                }

                if (!TryParseIfBranch(ifStmt.Consequent, out var consequentStmt))
                {
                    return false;
                }

                HIRStatement? alternateStmt = null;
                if (ifStmt.Alternate != null && !TryParseIfBranch(ifStmt.Alternate, out alternateStmt))
                {
                    return false;
                }

                hirStatement = new HIRIfStatement(testExpr!, consequentStmt!, alternateStmt);
                return true;

            case BlockStatement blockStmt:
                // Find the child scope for this block statement (if one exists)
                var blockScope = FindChildScopeForAstNode(blockStmt);
                var previousScope = _currentScope;
                if (blockScope != null)
                {
                    _currentScope = blockScope;
                }
                
                var blockStatements = new List<HIRStatement>();
                if (!TryAppendHoistedFunctionDeclarations(blockStmt.Body, blockStatements))
                {
                    _currentScope = previousScope;
                    return false;
                }

                foreach (var innerStmt in blockStmt.Body)
                {
                    if (!TryParseNestedStatement(innerStmt, out var innerHir))
                    {
                        _currentScope = previousScope;
                        return false;
                    }
                    blockStatements.Add(innerHir!);
                }
                
                // Restore the previous scope
                _currentScope = previousScope;
                hirStatement = new HIRBlock(
                    blockStatements,
                    GetMaterializedBlockScopeName(blockScope))
                {
                    ResourceKind = GetResourceKind(blockStatements)
                };
                return true;

            case FunctionDeclaration declaration:
                // Annex B copies the current lexical value when execution reaches the declaration.
                hirStatement = declaration.Id is Identifier functionId
                    && _currentScope.AnnexBFunctionTargets?.TryGetValue(declaration, out var target) == true
                    ? new HIRAnnexBFunctionBindingCopy(_currentScope.Bindings[functionId.Name], target)
                    : new HIRBlock([]);
                return true;

            case ClassDeclaration classDecl:
                {
                    var classScope = FindChildScopeForAstNode(classDecl);
                    if (classScope == null)
                    {
                        hirStatement = new HIRBlock([]);
                        return true;
                    }

                    if (classDecl.Decorators.Count > 0)
                    {
                        if (!TryBuildDecoratedClass(classDecl, classScope, out var decoratedClass)
                            || decoratedClass == null)
                        {
                            return false;
                        }
                        var name = classDecl.Id?.Name ?? classScope.Name;
                        var binding = _currentScope.Bindings[name];
                        hirStatement = binding.IsScriptGlobalBinding
                            ? new HIRVariableDeclaration(new Symbol(binding), decoratedClass)
                            : new HIRExpressionStatement(new HIRAssignmentExpression(
                                new Symbol(binding), Acornima.Operator.Assignment, decoratedClass)
                            {
                                IsBindingInitialization = true
                            });
                        return true;
                    }

                    if (!TryBuildClassStaticInitializationStatements(classDecl, classScope, out var staticInitStatements, out var classNameBindingInsertIndex))
                    {
                        return false;
                    }
                    var hasInitialization = staticInitStatements.Count > 0;

                    // Store the generated class constructor object before static field initializers
                    // or static blocks run. Computed class element names are evaluated earlier, while the outer
                    // binding is still in TDZ, so only expose the binding once the spec-visible initialization
                    // phase that can reference the class name begins.
                    // Anonymous default classes (`export default class {}`) have no user name; the scope
                    // builder bound them under a synthetic Class{N} name (== classScope.Name).
                    var cdClassName = (classDecl.Id as Identifier)?.Name;
                    var cdBindingName = cdClassName ?? classScope.Name;
                    HIRExpression? cdSuperClass = null;
                    if (classDecl.SuperClass != null)
                    {
                        var heritageExpression = UnwrapClassHeritageExpression(classDecl.SuperClass)!;
                        if (heritageExpression is ArrowFunctionExpression)
                        {
                            staticInitStatements.Insert(0, new HIRExpressionStatement(
                                new HIRThrowTypeErrorExpression("Class extends value is not a constructor or null")));
                        }
                        else
                        {
                            var heritageBuilder = new HIRMethodBuilder(classScope) { _classHeritageScope = classScope };
                            if (!heritageBuilder.TryParseExpressionForPrologue(
                                    heritageExpression,
                                    out cdSuperClass)
                                || cdSuperClass == null)
                            {
                                return false;
                            }
                        }
                    }

                    // Exported class bindings must be materialized eagerly so their export cell is written
                    // (the lazy-metadata optimization would otherwise never assign the binding).
                    if (cdClassName != null
                        && classScope.Bindings.TryGetValue(cdClassName, out var innerClassBinding)
                        && innerClassBinding.IsCaptured)
                    {
                        var innerInitialization = new HIRInitializedUserClassTypeExpression(
                            GetRegistryClassName(classScope), classScope, [], cdSuperClass,
                            explicitName: cdClassName);
                        staticInitStatements.Insert(
                            classNameBindingInsertIndex >= 0 ? classNameBindingInsertIndex : staticInitStatements.Count,
                            new HIRVariableDeclaration(new Symbol(innerClassBinding), innerInitialization));
                        hasInitialization = true;
                    }
                    if (_currentScope?.Bindings.TryGetValue(cdBindingName, out var cdClassBinding) == true
                        && (hasInitialization
                            || !CanOmitEagerClassMetadata(classDecl)
                            || classDecl.SuperClass != null
                            || cdClassBinding.EsModuleExports != null
                            || cdClassBinding.IsScriptGlobalBinding))
                    {
                        var cdRegistryClassName = GetRegistryClassName(classScope);
                        HIRExpression classConstructorValueExpr = hasInitialization
                            ? new HIRUserClassTypeExpression(cdRegistryClassName)
                            : new HIRInitializedUserClassTypeExpression(
                                cdRegistryClassName,
                                classScope,
                                [],
                                cdSuperClass);
                        var bindingInsertionIndex = classNameBindingInsertIndex >= 0
                            ? classNameBindingInsertIndex
                            : staticInitStatements.Count;
                        var classSymbol = new Symbol(cdClassBinding);
                        staticInitStatements.Insert(bindingInsertionIndex,
                            cdClassBinding.IsScriptGlobalBinding
                                ? new HIRVariableDeclaration(classSymbol, classConstructorValueExpr)
                                : new HIRExpressionStatement(
                                    new HIRAssignmentExpression(classSymbol, Acornima.Operator.Assignment, classConstructorValueExpr)
                                    {
                                        IsBindingInitialization = true
                                    }));

                        if (classDecl.Body.Body.OfType<PropertyDefinition>()
                            .Any(field => field.Static && field.Key is PrivateIdentifier))
                        {
                            staticInitStatements.Add(new HIRExpressionStatement(
                                new HIRRefreshClassConstructorDescriptorsExpression(
                                    new HIRVariableExpression(classSymbol))));
                        }
                    }

                    hirStatement = hasInitialization
                        ? new HIRExpressionStatement(new HIRInitializedUserClassTypeExpression(
                            GetRegistryClassName(classScope),
                            classScope,
                            staticInitStatements,
                            cdSuperClass,
                            explicitName: cdClassName ?? "default"))
                        : new HIRBlock(staticInitStatements);
                    return true;
                }

            case WithStatement withStmt:
                {
                    if (!TryParseExpression(withStmt.Object, out var withObjectExpr))
                    {
                        return false;
                    }

                    _activeWithDepth++;
                    try
                    {
                        if (!TryParseNestedStatement(withStmt.Body, out var withBody))
                        {
                            return false;
                        }

                        hirStatement = new HIRWithStatement(withObjectExpr!, withBody!);
                        return true;
                    }
                    finally
                    {
                        _activeWithDepth--;
                    }
                }

            case ReturnStatement returnStmt:
                HIRExpression? returnExpr = null;
                if (returnStmt.Argument != null)
                {
                    if (!TryParseExpression(returnStmt.Argument, out returnExpr))
                    {
                        return false;
                    }
                }
                hirStatement = new HIRReturnStatement(returnExpr);
                return true;

            case ForStatement forStmt:
                {
                    // For loops with `let/const` loop-head bindings create a dedicated block-like scope.
                    // SymbolTableBuilder models this scope as a child whose AstNode is the init VariableDeclaration,
                    // not the ForStatement itself.
                    Scope? forScope = null;
                    if (forStmt.Init is VariableDeclaration forInitDecl
                        && forInitDecl.Kind is VariableDeclarationKind.Let or VariableDeclarationKind.Const
                            or VariableDeclarationKind.Using or VariableDeclarationKind.AwaitUsing)
                    {
                        forScope = FindChildScopeForAstNode(forInitDecl);
                    }

                    forScope ??= FindChildScopeForAstNode(forStmt);
                    var previousForScope = _currentScope;
                    if (forScope != null)
                    {
                        _currentScope = forScope;
                    }

                    // Parse init - can be VariableDeclaration or Expression
                    HIRStatement? forInitStmt = null;
                    if (forStmt.Init != null)
                    {
                        if (forStmt.Init is VariableDeclaration varDecl)
                        {
                            var forDeclStatements = new List<HIRStatement>();
                            foreach (var decl in varDecl.Declarations)
                            {
                                if (!TryParseDeclarator(decl, out var declHir))
                                {
                                    _currentScope = previousForScope;
                                    return false;
                                }
                                forDeclStatements.Add(MarkResourceDeclaration(declHir!, varDecl.Kind));
                            }
                            forInitStmt = forDeclStatements.Count == 1
                                ? forDeclStatements[0]
                                : new HIRBlock(forDeclStatements);
                        }
                        else if (forStmt.Init is Acornima.Ast.Expression initExpr)
                        {
                            if (!TryParseExpression(initExpr, out var hirInitExpr))
                            {
                                _currentScope = previousForScope;
                                return false;
                            }
                            forInitStmt = new HIRExpressionStatement(hirInitExpr!);
                        }
                        else
                        {
                            _currentScope = previousForScope;
                            return false;
                        }
                    }

                    // Parse test condition
                    HIRExpression? forTestExpr = null;
                    if (forStmt.Test != null && !TryParseExpression(forStmt.Test, out forTestExpr))
                    {
                        _currentScope = previousForScope;
                        return false;
                    }

                    // Parse update expression
                    HIRExpression? updateExpr = null;
                    if (forStmt.Update != null && !TryParseExpression(forStmt.Update, out updateExpr))
                    {
                        _currentScope = previousForScope;
                        return false;
                    }

                    // Parse body
                    if (!TryParseNestedStatement(forStmt.Body, out var bodyStmt))
                    {
                        _currentScope = previousForScope;
                        return false;
                    }

                    // Restore the previous scope
                    _currentScope = previousForScope;
                    hirStatement = new HIRForStatement(forInitStmt, forTestExpr, updateExpr, bodyStmt!)
                    {
                        ResourceKind = forInitStmt is null ? HIRResourceKind.None : GetResourceKind([forInitStmt]),
                        BitsetCountPattern = TryRecognizeBitsetCount(forStmt),
                        Int32ArrayVectorOrPattern = TryRecognizeInt32ArrayVectorOr(forStmt),
                        Int32ArrayLocalVectorOrPattern = TryRecognizeInt32ArrayLocalVectorOr(forStmt)
                    };
                    return true;
                }

            case ForOfStatement forOfStmt:
                {
                    var previousForOfScope = _currentScope;

                    static BindingKind MapDeclarationKind(VariableDeclarationKind kind) => kind switch
                    {
                        VariableDeclarationKind.Var => BindingKind.Var,
                        VariableDeclarationKind.Let => BindingKind.Let,
                        VariableDeclarationKind.Const => BindingKind.Const,
                        VariableDeclarationKind.Using or VariableDeclarationKind.AwaitUsing => BindingKind.Const,
                        _ => BindingKind.Var
                    };

                    static void CollectBindings(HIRPattern pattern, List<BindingInfo> bindings)
                    {
                        switch (pattern)
                        {
                            case HIRIdentifierPattern id:
                                bindings.Add(id.Symbol.BindingInfo);
                                break;

                            case HIRDefaultPattern def:
                                CollectBindings(def.Target, bindings);
                                break;

                            case HIRRestPattern rest:
                                CollectBindings(rest.Target, bindings);
                                break;

                            case HIRObjectPattern obj:
                                foreach (var prop in obj.Properties)
                                {
                                    CollectBindings(prop.Value, bindings);
                                }
                                if (obj.Rest != null)
                                {
                                    CollectBindings(obj.Rest, bindings);
                                }
                                break;

                            case HIRArrayPattern arr:
                                foreach (var el in arr.Elements.Where(el => el != null))
                                {
                                    CollectBindings(el!, bindings);
                                }
                                if (arr.Rest != null)
                                {
                                    CollectBindings(arr.Rest, bindings);
                                }
                                break;
                        }
                    }

                    // Determine whether the left-hand side is a declaration and whether it has a
                    // dedicated loop-head scope (for let/const).
                    bool isDeclaration = false;
                    var declarationKind = BindingKind.Var;
                    Scope? forScope = null;
                    Node? declIdNode = null;

                    if (forOfStmt.Left is VariableDeclaration forOfDecl && forOfDecl.Declarations.Count == 1)
                    {
                        isDeclaration = true;
                        declarationKind = MapDeclarationKind(forOfDecl.Kind);
                        declIdNode = forOfDecl.Declarations[0].Id;

                        if (forOfDecl.Kind is VariableDeclarationKind.Let
                            or VariableDeclarationKind.Const
                            or VariableDeclarationKind.Using
                            or VariableDeclarationKind.AwaitUsing)
                        {
                            forScope = FindChildScopeForAstNode(forOfDecl);
                        }
                    }

                    // For lexical for-of declarations, the loop-head bindings are in TDZ while the
                    // RHS is evaluated, so parse it in the loop scope when one exists.
                    _currentScope = forScope ?? previousForOfScope;
                    if (!TryParseExpression(forOfStmt.Right, out var iterableExpr))
                    {
                        Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                            $"HIR parse failed for for-of iterable expression {forOfStmt.Right.Type}");
                        _currentScope = previousForOfScope;
                        return false;
                    }

                    // Parse target + body in the loop scope when present.
                    _currentScope = forScope ?? previousForOfScope;

                    HIRPattern? targetPattern = null;
                    var loopHeadBindings = new List<BindingInfo>();

                    if (isDeclaration)
                    {
                        if (declIdNode == null)
                        {
                            Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                                "HIR parse failed for for-of declaration without an id");
                            _currentScope = previousForOfScope;
                            return false;
                        }

                        if (!TryParsePattern(declIdNode, out targetPattern))
                        {
                            Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                                $"HIR parse failed for for-of declaration pattern {declIdNode.Type}");
                            _currentScope = previousForOfScope;
                            return false;
                        }

                        CollectBindings(targetPattern!, loopHeadBindings);
                    }
                    else if (forOfStmt.Left is Identifier id)
                    {
                        var symbol = _currentScope.FindSymbol(id.Name);
                        if (symbol == null)
                        {
                            Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                                $"HIR parse failed to resolve for-of target identifier {id.Name}");
                            _currentScope = previousForOfScope;
                            return false;
                        }
                        targetPattern = new HIRIdentifierPattern(symbol);
                    }
                    else if (forOfStmt.Left is ObjectPattern or ArrayPattern or AssignmentPattern or RestElement or MemberExpression or CallExpression)
                    {
                        if (!TryParsePattern(forOfStmt.Left, out targetPattern))
                        {
                            Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                                $"HIR parse failed for for-of target pattern {forOfStmt.Left.Type}");
                            _currentScope = previousForOfScope;
                            return false;
                        }
                    }
                    else
                    {
                        Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                            $"HIR parse rejected unsupported for-of target {forOfStmt.Left.Type}");
                        _currentScope = previousForOfScope;
                        return false;
                    }

                    if (!TryParseNestedStatement(forOfStmt.Body, out var bodyStmt))
                    {
                        Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                            $"HIR parse failed for for-of body statement {forOfStmt.Body.Type}");
                        _currentScope = previousForOfScope;
                        return false;
                    }

                    _currentScope = previousForOfScope;
                    hirStatement = new HIRForOfStatement(targetPattern!, isDeclaration, declarationKind, forOfStmt.Await, loopHeadBindings, iterableExpr!, bodyStmt!)
                    {
                        ResourceKind = forOfStmt.Left is VariableDeclaration resourceDeclaration
                            ? GetResourceKind(resourceDeclaration.Kind)
                            : HIRResourceKind.None
                    };
                    return true;
                }

            case ForInStatement forInStmt:
                {
                    var previousForInScope = _currentScope;

                    static BindingKind MapDeclarationKind(VariableDeclarationKind kind) => kind switch
                    {
                        VariableDeclarationKind.Var => BindingKind.Var,
                        VariableDeclarationKind.Let => BindingKind.Let,
                        VariableDeclarationKind.Const => BindingKind.Const,
                        _ => BindingKind.Var
                    };

                    static void CollectBindings(HIRPattern pattern, List<BindingInfo> bindings)
                    {
                        switch (pattern)
                        {
                            case HIRIdentifierPattern id:
                                bindings.Add(id.Symbol.BindingInfo);
                                break;

                            case HIRDefaultPattern def:
                                CollectBindings(def.Target, bindings);
                                break;

                            case HIRRestPattern rest:
                                CollectBindings(rest.Target, bindings);
                                break;

                            case HIRObjectPattern obj:
                                foreach (var prop in obj.Properties)
                                {
                                    CollectBindings(prop.Value, bindings);
                                }
                                if (obj.Rest != null)
                                {
                                    CollectBindings(obj.Rest, bindings);
                                }
                                break;

                            case HIRArrayPattern arr:
                                foreach (var el in arr.Elements.Where(el => el != null))
                                {
                                    CollectBindings(el!, bindings);
                                }
                                if (arr.Rest != null)
                                {
                                    CollectBindings(arr.Rest, bindings);
                                }
                                break;
                        }
                    }

                    bool isDeclaration = false;
                    var declarationKind = BindingKind.Var;
                    Scope? forScope = null;
                    Node? declIdNode = null;

                    if (forInStmt.Left is VariableDeclaration forInDecl && forInDecl.Declarations.Count == 1)
                    {
                        isDeclaration = true;
                        declarationKind = MapDeclarationKind(forInDecl.Kind);
                        declIdNode = forInDecl.Declarations[0].Id;

                        if (forInDecl.Kind == VariableDeclarationKind.Let || forInDecl.Kind == VariableDeclarationKind.Const)
                        {
                            forScope = FindChildScopeForAstNode(forInDecl);
                        }
                    }

                    // For lexical for-in declarations, the loop-head bindings are in TDZ while the
                    // RHS is evaluated, so parse it in the loop scope when one exists.
                    _currentScope = forScope ?? previousForInScope;
                    if (!TryParseExpression(forInStmt.Right, out var enumerableExpr))
                    {
                        _currentScope = previousForInScope;
                        return false;
                    }

                    // Parse target + body in the loop scope when present.
                    _currentScope = forScope ?? previousForInScope;

                    HIRPattern? targetPattern = null;
                    var loopHeadBindings = new List<BindingInfo>();

                    if (isDeclaration)
                    {
                        if (declIdNode == null)
                        {
                            _currentScope = previousForInScope;
                            return false;
                        }

                        if (!TryParsePattern(declIdNode, out targetPattern))
                        {
                            _currentScope = previousForInScope;
                            return false;
                        }

                        CollectBindings(targetPattern!, loopHeadBindings);
                    }
                    else if (forInStmt.Left is Identifier id)
                    {
                        var symbol = _currentScope.FindSymbol(id.Name);
                        if (symbol == null)
                        {
                            _currentScope = previousForInScope;
                            return false;
                        }
                        targetPattern = new HIRIdentifierPattern(symbol);
                    }
                    else if (forInStmt.Left is ObjectPattern or ArrayPattern or AssignmentPattern or RestElement or MemberExpression or CallExpression)
                    {
                        if (!TryParsePattern(forInStmt.Left, out targetPattern))
                        {
                            _currentScope = previousForInScope;
                            return false;
                        }
                    }
                    else
                    {
                        _currentScope = previousForInScope;
                        return false;
                    }

                    if (!TryParseNestedStatement(forInStmt.Body, out var bodyStmt))
                    {
                        _currentScope = previousForInScope;
                        return false;
                    }

                    if (forInStmt.Left is VariableDeclaration { Kind: VariableDeclarationKind.Var } varHead
                        && varHead.Declarations[0].Init is { } initializer)
                    {
                        if (targetPattern is not HIRIdentifierPattern identifier
                            || !TryParseExpression(initializer, out var value))
                        {
                            _currentScope = previousForInScope;
                            return false;
                        }
                        var assignment = new HIRAssignmentExpression(identifier.Symbol, Acornima.Operator.Assignment, value!)
                        {
                            IsBindingInitialization = true
                        };
                        enumerableExpr = new HIRSequenceExpression([assignment, enumerableExpr!]);
                    }

                    _currentScope = previousForInScope;
                    hirStatement = new HIRForInStatement(targetPattern!, isDeclaration, declarationKind, loopHeadBindings, enumerableExpr!, bodyStmt!);
                    return true;
                }

            case WhileStatement whileStmt:
                {
                    if (!TryParseExpression(whileStmt.Test, out var whileTestExpr))
                    {
                        return false;
                    }

                    if (!TryParseNestedStatement(whileStmt.Body, out var bodyStmt))
                    {
                        return false;
                    }

                    hirStatement = new HIRWhileStatement(whileTestExpr!, bodyStmt!)
                    {
                        BitsetSearchFieldName = TryRecognizeBitsetSearch(whileStmt)
                    };
                    return true;
                }

            case DoWhileStatement doWhileStmt:
                {
                    if (!TryParseNestedStatement(doWhileStmt.Body, out var bodyStmt))
                    {
                        return false;
                    }

                    if (!TryParseExpression(doWhileStmt.Test, out var doWhileTestExpr))
                    {
                        return false;
                    }

                    hirStatement = new HIRDoWhileStatement(bodyStmt!, doWhileTestExpr!);
                    return true;
                }

            case BreakStatement breakStmt:
                hirStatement = new HIRBreakStatement(breakStmt.Label?.Name);
                return true;

            case ContinueStatement continueStmt:
                hirStatement = new HIRContinueStatement(continueStmt.Label?.Name);
                return true;

            case LabeledStatement labeledStmt:
                {
                    // Preserve loop-bodied labels as loops so labeled continue can still bind to
                    // the loop's continue target. Outer nested-statement wrapping applies to the
                    // labeled statement node itself when needed.
                    if (!TryParseStatement(labeledStmt.Body, out var labeledBody))
                    {
                        return false;
                    }

                    var labelName = labeledStmt.Label?.Name;
                    if (string.IsNullOrEmpty(labelName))
                    {
                        return false;
                    }

                    hirStatement = labeledBody switch
                    {
                        HIRForStatement forStmt => new HIRForStatement(forStmt.Init, forStmt.Test, forStmt.Update, forStmt.Body, labelName)
                        {
                            ResourceKind = forStmt.ResourceKind
                        },
                        HIRForOfStatement forOfStmt => new HIRForOfStatement(forOfStmt.Target, forOfStmt.IsDeclaration, forOfStmt.DeclarationKind, forOfStmt.IsAwait, forOfStmt.LoopHeadBindings, forOfStmt.Iterable, forOfStmt.Body, labelName)
                        {
                            ResourceKind = forOfStmt.ResourceKind
                        },
                        HIRForInStatement forInStmt => new HIRForInStatement(forInStmt.Target, forInStmt.IsDeclaration, forInStmt.DeclarationKind, forInStmt.LoopHeadBindings, forInStmt.Enumerable, forInStmt.Body, labelName),
                        HIRWhileStatement whileStmt => new HIRWhileStatement(whileStmt.Test, whileStmt.Body, labelName),
                        HIRDoWhileStatement dws => new HIRDoWhileStatement(dws.Body, dws.Test, labelName),
                        _ => new HIRLabeledStatement(labelName, labeledBody!)
                    };

                    return true;
                }

            case SwitchStatement switchStmt:
                {
                    var switchScope = FindChildScopeForAstNode(switchStmt);
                    var previousSwitchScope = _currentScope;
                    if (!TryParseExpression(switchStmt.Discriminant, out var discriminant))
                    {
                        return false;
                    }

                    if (switchScope != null)
                    {
                        _currentScope = switchScope;
                    }

                    var hoistedDeclarations = new List<HIRStatement>();
                    if (!TryAppendHoistedFunctionDeclarations(
                            switchStmt.Cases.SelectMany(@case => @case.Consequent),
                            hoistedDeclarations))
                    {
                        _currentScope = previousSwitchScope;
                        return false;
                    }

                    var cases = new List<HIRSwitchCase>();
                    foreach (var sc in switchStmt.Cases)
                    {
                        HIRExpression? test = null;
                        if (sc.Test != null && !TryParseExpression(sc.Test, out test))
                        {
                            _currentScope = previousSwitchScope;
                            return false;
                        }

                        var consequent = new List<HIRStatement>();
                        foreach (var consStmt in sc.Consequent)
                        {
                            if (!TryParseNestedStatement(consStmt, out var consHir))
                            {
                                _currentScope = previousSwitchScope;
                                return false;
                            }
                            consequent.Add(consHir!);
                        }

                        cases.Add(new HIRSwitchCase(test, consequent.ToImmutableArray()));
                    }

                    _currentScope = previousSwitchScope;
                    hirStatement = new HIRSwitchStatement(
                        discriminant!,
                        cases,
                        GetMaterializedBlockScopeName(switchScope),
                        hoistedDeclarations);
                    return true;
                }

            case TryStatement tryStmt:
                {
                    if (!TryParseNestedStatement(tryStmt.Block, out var tryBlock))
                    {
                        return false;
                    }

                    BindingInfo? catchParamBinding = null;
                    HIRPattern? catchParamPattern = null;
                    HIRStatement? catchBody = null;
                    string? catchScopeName = null;
                    if (tryStmt.Handler != null)
                    {
                        var previousCatchScope = _currentScope;
                        var catchScope = FindChildScopeForAstNode(tryStmt.Handler)
                            ?? FindChildScopeForAstNode(tryStmt.Handler.Body)
                            ?? _currentScope;
                        catchScopeName = GetMaterializedBlockScopeName(catchScope);
                        _currentScope = catchScope;
                        try
                        {
                            if (tryStmt.Handler.Param is Identifier catchId)
                            {
                                catchParamBinding = catchScope.FindSymbol(catchId.Name).BindingInfo;
                            }
                            else if (tryStmt.Handler.Param != null
                                && !TryParsePattern(tryStmt.Handler.Param, out catchParamPattern))
                            {
                                return false;
                            }
                            if (!TryParseNestedStatement(tryStmt.Handler.Body, out catchBody))
                            {
                                return false;
                            }
                        }
                        finally
                        {
                            _currentScope = previousCatchScope;
                        }
                    }

                    HIRStatement? finallyBody = null;
                    if (tryStmt.Finalizer != null)
                    {
                        if (!TryParseNestedStatement(tryStmt.Finalizer, out finallyBody))
                        {
                            return false;
                        }
                    }

                    hirStatement = new HIRTryStatement(tryBlock!, catchParamBinding, catchParamPattern, catchBody, finallyBody, catchScopeName);
                    return true;
                }

            case ThrowStatement throwStmt:
                {
                    if (throwStmt.Argument == null || !TryParseExpression(throwStmt.Argument, out var argExpr))
                    {
                        return false;
                    }
                    hirStatement = new HIRThrowStatement(argExpr!);
                    return true;
                }

            case ImportDeclaration:
                // Native ESM imports are linked in the module main prologue (source require + default/
                // namespace binding init); named import reads are intercepted at use sites. No inline
                // statement is emitted here.
                hirStatement = new HIRBlock([]);
                return true;

            case ExportNamedDeclaration exportNamedDeclaration:
                if (exportNamedDeclaration.Declaration is Acornima.Ast.Statement exportedDeclaration)
                {
                    // Emit the wrapped declaration (let/const/var/function/class) normally; the write to
                    // the exported binding is mirrored into the runtime export cell during lowering.
                    return TryParseStatement(exportedDeclaration, out hirStatement);
                }

                // `export { a, b as c }` specifier lists carry no runtime statement: the local bindings are
                // flagged as exports and registered in the prologue.
                hirStatement = new HIRBlock([]);
                return true;

            case ExportDefaultDeclaration exportDefaultDeclaration:
                return TryParseNativeExportDefault(exportDefaultDeclaration, out hirStatement);

            case ExportAllDeclaration:
                // Native modules are gated to exclude `export *`; treat defensively as a no-op.
                hirStatement = new HIRBlock([]);
                return true;

            default:
                // Unsupported statement type
                return false;
        }
    }

    /// <summary>
    /// Builds the runtime statement for a native <c>export default</c> declaration. Named
    /// function/class defaults are hoisted/materialized like ordinary declarations (and flagged as the
    /// default export in the symbol table); an expression default is stored into the synthetic
    /// <c>*default*</c> binding at this source position so its export cell initializes here.
    /// </summary>
    private bool TryParseNativeExportDefault(ExportDefaultDeclaration exportDefaultDeclaration, out HIRStatement? hirStatement)
    {
        hirStatement = null;

        switch (exportDefaultDeclaration.Declaration)
        {
            case FunctionDeclaration defaultFunction:
                // Named and anonymous default functions are hoisted (see
                // EnumerateHoistableFunctionDeclarations); the declaration itself lowers to a no-op.
                return TryParseStatement(defaultFunction, out hirStatement);
            case ClassDeclaration defaultClass:
                // Named and anonymous default classes are evaluated in place; the ClassDeclaration
                // lowering assigns the class value to its (possibly synthetic) binding, mirroring the cell.
                return TryParseStatement(defaultClass, out hirStatement);
        }

        if (exportDefaultDeclaration.Declaration is not Acornima.Ast.Expression defaultExpression)
        {
            return false;
        }

        if (!_currentScope.Bindings.ContainsKey(EsModuleNames.SyntheticDefault))
        {
            return false;
        }

        var symbol = _currentScope.FindSymbol(EsModuleNames.SyntheticDefault);
        if (!TryParseExpression(defaultExpression, out var initExpr))
        {
            return false;
        }

        hirStatement = new HIRVariableDeclaration(symbol, initExpr!) { InferredName = "default" };
        return true;
    }

    private static bool TryGetEnclosingClassScope(Scope startingScope, [NotNullWhen(true)] out Scope? classScope)
    {
        classScope = null;

        var current = startingScope;
        while (current != null)
        {
            if (current.Kind == ScopeKind.Class)
            {
                classScope = current;
                return true;
            }
            current = current.Parent;
        }

        return false;
    }

    private bool TryParseNestedStatement(Acornima.Ast.Statement statement, out HIRStatement? hirStatement)
    {
        hirStatement = null;
        if (!TryParseStatement(statement, out var parsedStatement))
        {
            return false;
        }

        if (statement is BlockStatement
            || parsedStatement is HIRBlock { Statements.IsDefaultOrEmpty: true })
        {
            hirStatement = parsedStatement;
            return true;
        }

        var span = TryGetDebugSequencePointOverride(statement, out var overrideSpan)
            ? overrideSpan
            : SourceSpan.FromNode(statement, GetCurrentDocumentId());

        hirStatement = new HIRBlock(new HIRStatement[]
        {
            new HIRSequencePointStatement
            {
                Span = span
            },
            parsedStatement!
        });
        return true;
    }

    private static string GetRegistryClassName(Scope classScope)
    {
        var ns = classScope.DotNetNamespace ?? "Classes";
        var name = classScope.DotNetTypeName ?? classScope.Name;
        return $"{ns}.{name}";
    }

    private bool TryParseDeclarator(Acornima.Ast.VariableDeclarator decl, out HIRStatement? hirStatement)
    {
        hirStatement = null;

        if (decl.Id is Identifier id)
        {
            var symbol = _currentScope.FindSymbol(id.Name);
            if (decl.Init != null)
            {
                if (!TryParseExpression(decl.Init, out var hirInitExpr))
                {
                    return false;
                }

                ApplyCallableMaterializationDecision(
                    hirInitExpr!,
                    symbol.BindingInfo.CallableMaterialization);
                hirStatement = new HIRVariableDeclaration(symbol, hirInitExpr);
                return true;
            }
            hirStatement = new HIRVariableDeclaration(symbol);
            return true;
        }

        // PL4.1: Variable declarator destructuring (object/array patterns, including nested defaults/rest)
        if (decl.Id is Acornima.Ast.ObjectPattern or Acornima.Ast.ArrayPattern)
        {
            if (decl.Init == null)
            {
                return false;
            }

            if (!TryParseExpression(decl.Init, out var hirInitExpr))
            {
                IR.IRPipelineMetrics.RecordFailureIfUnset(
                    $"HIR parse failed for destructuring initializer {decl.Init.Type}");
                return false;
            }

            if (!TryParsePattern(decl.Id, out var hirPattern))
            {
                IR.IRPipelineMetrics.RecordFailureIfUnset(
                    $"HIR parse failed for destructuring pattern {decl.Id.Type}");
                return false;
            }

            hirStatement = new HIRDestructuringVariableDeclaration(hirPattern!, hirInitExpr!);
            return true;
        }

        return false;
    }

    private bool TryParsePattern(Acornima.Ast.Node node, out HIRPattern? pattern)
    {
        pattern = null;

        switch (node)
        {
            case Acornima.Ast.Identifier id:
                pattern = new HIRIdentifierPattern(_currentScope.FindSymbol(id.Name));
                return true;

            case CallExpression callTarget:
                if (!TryParseExpression(callTarget, out var callTargetExpr))
                {
                    return false;
                }
                pattern = new HIRInvalidCallTargetPattern(new HIRInvalidCallTargetExpression(callTargetExpr!));
                return true;

            case Acornima.Ast.MemberExpression memberExpr:
                if (!TryParseExpression(memberExpr.Object, out var targetObjectExpr))
                {
                    return false;
                }

                if (memberExpr.Computed)
                {
                    if (!TryParseExpression(memberExpr.Property, out var targetIndexExpr))
                    {
                        return false;
                    }

                    pattern = new HIRIndexTargetPattern(targetObjectExpr!, targetIndexExpr!);
                    return true;
                }

                if (memberExpr.Property is PrivateIdentifier privateTargetId)
                {
                    if (!TryGetPrivateMemberClassDefinition(privateTargetId.Name, out var privateOwner, out _))
                    {
                        return false;
                    }

                    var isAccessorOrMethod = TryResolvePrivateAccessorOrMethod(
                        privateTargetId, out _, out _, out var setterName, out _, out _);
                    pattern = new HIRPrivateTargetPattern
                    {
                        Receiver = targetObjectExpr!,
                        RegistryClassName = GetRegistryClassName(privateOwner),
                        FieldName = isAccessorOrMethod ? null : privateTargetId.Name,
                        SetterMethodName = setterName
                    };
                    return true;
                }

                if (memberExpr.Property is not Acornima.Ast.Identifier targetPropertyId)
                {
                    return false;
                }

                pattern = new HIRPropertyTargetPattern(targetObjectExpr!, targetPropertyId.Name);
                return true;

            case Acornima.Ast.AssignmentPattern ap:
                if (!TryParsePattern(ap.Left, out var targetPattern))
                {
                    return false;
                }
                if (!TryParseExpression(ap.Right, out var defaultExpr))
                {
                    return false;
                }
                pattern = new HIRDefaultPattern(targetPattern!, defaultExpr!);
                return true;

            case Acornima.Ast.RestElement rest:
                if (!TryParsePattern(rest.Argument, out var restTargetPattern))
                {
                    return false;
                }
                pattern = new HIRRestPattern(restTargetPattern!);
                return true;

            case Acornima.Ast.ObjectPattern objPat:
                {
                    var props = new List<HIRObjectPatternProperty>();
                    HIRRestPattern? restPattern = null;

                    foreach (var propNode in objPat.Properties)
                    {
                        if (propNode is Acornima.Ast.Property p)
                        {
                            string? key = null;
                            HIRExpression? computedKey = null;
                            if (p.Computed)
                            {
                                if (!TryParseExpression(p.Key, out computedKey))
                                {
                                    IR.IRPipelineMetrics.RecordFailureIfUnset(
                                        $"HIR parse failed for computed destructuring key {p.Key.Type}");
                                    return false;
                                }
                            }
                            else
                            {
                                key = p.Key switch
                                {
                                    Acornima.Ast.Identifier kid => kid.Name,
                                    Acornima.Ast.StringLiteral sl => sl.Value,
                                    Acornima.Ast.NumericLiteral nl => nl.Value.ToString(System.Globalization.CultureInfo.InvariantCulture),
                                    Acornima.Ast.Literal lit when TryGetBigIntPropertyName(lit, out var bigIntName) => bigIntName,
                                    Acornima.Ast.Literal lit when lit.Value is string s => s,
                                    Acornima.Ast.Literal lit when lit.Value is double d => d.ToString(System.Globalization.CultureInfo.InvariantCulture),
                                    _ => null
                                };

                                if (string.IsNullOrEmpty(key))
                                {
                                    return false;
                                }
                            }

                            if (!TryParsePattern(p.Value, out var valuePattern))
                            {
                                IR.IRPipelineMetrics.RecordFailureIfUnset(
                                    $"HIR parse failed for destructuring value pattern {p.Value.Type}");
                                return false;
                            }

                            props.Add(new HIRObjectPatternProperty(key, computedKey, valuePattern!));
                            continue;
                        }

                        if (propNode is Acornima.Ast.RestElement re)
                        {
                            if (!TryParsePattern(re.Argument, out var restTargetPattern2))
                            {
                                return false;
                            }

                            restPattern = new HIRRestPattern(restTargetPattern2!);
                            continue;
                        }

                        return false;
                    }

                    pattern = new HIRObjectPattern(props, restPattern);
                    return true;
                }

            case Acornima.Ast.ArrayPattern arrPat:
                {
                    var elements = new List<HIRPattern?>();
                    HIRRestPattern? restPattern = null;

                    foreach (var el in arrPat.Elements)
                    {
                        if (el == null)
                        {
                            elements.Add(null);
                            continue;
                        }

                        if (el is Acornima.Ast.RestElement re)
                        {
                            if (!TryParsePattern(re.Argument, out var restTargetPattern3))
                            {
                                return false;
                            }
                            restPattern = new HIRRestPattern(restTargetPattern3!);
                            continue;
                        }

                        if (!TryParsePattern(el, out var elementPattern))
                        {
                            return false;
                        }
                        elements.Add(elementPattern);
                    }

                    pattern = new HIRArrayPattern(elements, restPattern);
                    return true;
                }

            default:
                return false;
        }
    }

    private bool TryParseExpression(Acornima.Ast.Expression? expr, out HIRExpression? hirExpr)
    {
        hirExpr = null;

        switch (expr)
        {
            case ChainExpression chainExpr:
                return TryParseChainExpression(chainExpr, out hirExpr);

            case SequenceExpression seqExpr:
                {
                    // Comma operator: evaluate left-to-right, result is the last expression.
                    var expressions = new List<HIRExpression>(seqExpr.Expressions.Count);
                    foreach (var e in seqExpr.Expressions)
                    {
                        if (!TryParseExpression(e, out var parsed) || parsed == null)
                        {
                            return false;
                        }
                        expressions.Add(parsed);
                    }

                    hirExpr = new HIRSequenceExpression(expressions);
                    return true;
                }

            case AwaitExpression awaitExpr:
                {
                    if (!TryParseExpression(awaitExpr.Argument, out var awaitedArg) || awaitedArg == null)
                    {
                        return false;
                    }

                    hirExpr = new HIRAwaitExpression(awaitedArg);
                    return true;
                }

            case YieldExpression yieldExpr:
                {
                    // yield may omit an argument (yield;), which yields undefined.
                    HIRExpression? yieldedArg = null;
                    if (yieldExpr.Argument != null)
                    {
                        if (!TryParseExpression(yieldExpr.Argument, out var parsed) || parsed == null)
                        {
                            return false;
                        }
                        yieldedArg = parsed;
                    }

                    hirExpr = new HIRYieldExpression(yieldedArg, yieldExpr.Delegate);
                    return true;
                }

            case ThisExpression:
                // PL3.5: ThisExpression support.
                // Support 'this' in function scopes, including arrow functions.
                // Non-arrow functions get their dynamic 'this' from the runtime call sites.
                // Arrow functions get lexical 'this' via binding at closure creation time.
                var allowsThis = _staticThisRegistryClassName != null;
                for (var scopeCursor = _currentScope; !allowsThis && scopeCursor != null; scopeCursor = scopeCursor.Parent)
                {
                    allowsThis =
                        scopeCursor.Kind == ScopeKind.Global
                        || scopeCursor.Kind == ScopeKind.Class
                        || scopeCursor.Parent?.Kind == ScopeKind.Class
                        || scopeCursor.AstNode is FunctionExpression
                        || scopeCursor.AstNode is FunctionDeclaration
                        || scopeCursor.AstNode is ArrowFunctionExpression;
                }
                if (!allowsThis)
                {
                    return false;
                }
                hirExpr = new HIRThisExpression(_staticThisRegistryClassName);
                return true;

            case Super:
                hirExpr = new HIRSuperExpression(_staticThisRegistryClassName);
                return true;

            case MetaProperty metaProp:
                // Handle MetaProperty forms used by jroc.
                if (metaProp.Meta.Name == "new" && metaProp.Property.Name == "target")
                {
                    for (var scopeCursor = _currentScope; scopeCursor != null; scopeCursor = scopeCursor.Parent)
                    {
                        if (scopeCursor.AstNode is StaticBlock)
                        {
                            hirExpr = new HIRLiteralExpression(JavascriptType.Undefined, null);
                            return true;
                        }
                        if (scopeCursor.Kind == ScopeKind.Function
                            && scopeCursor.AstNode is not ArrowFunctionExpression)
                        {
                            break;
                        }
                    }
                    hirExpr = new HIRNewTargetExpression();
                    return true;
                }
                if (metaProp.Meta.Name == "import" && metaProp.Property.Name == "meta")
                {
                    hirExpr = new HIRImportMetaExpression();
                    return true;
                }
                // Validation should have caught unsupported meta properties.
                return false;

            case TemplateLiteral templateLiteral:
                {
                    static string GetQuasiText(TemplateElement te)
                    {
                        var val = te.Value;
                        return val.Cooked ?? string.Empty;
                    }

                    var quasis = new List<string?>(templateLiteral.Quasis.Count);
                    foreach (var quasi in templateLiteral.Quasis)
                    {
                        quasis.Add(GetQuasiText(quasi));
                    }

                    var expressions = new List<HIRExpression>(templateLiteral.Expressions.Count);
                    foreach (var exprNode in templateLiteral.Expressions)
                    {
                        if (!TryParseExpression(exprNode, out var parsedExpr))
                        {
                            return false;
                        }
                        expressions.Add(parsedExpr!);
                    }

                    hirExpr = new HIRTemplateLiteralExpression(quasis, expressions);
                    return true;
                }

            case TaggedTemplateExpression taggedTemplate:
                {
                    // Parse the tag expression (function to call)
                    if (!TryParseExpression(taggedTemplate.Tag, out var tagExpr))
                    {
                        return false;
                    }

                    // Parse the template literal with raw strings
                    var templateLiteral = taggedTemplate.Quasi;
                    
                    var quasis = new List<string?>(templateLiteral.Quasis.Count);
                    var rawQuasis = new List<string>(templateLiteral.Quasis.Count);
                    
                    foreach (var quasi in templateLiteral.Quasis)
                    {
                        var val = quasi.Value;
                        // Cooked strings (with escape sequences processed)
                        quasis.Add(val.Cooked);
                        // Raw strings (escape sequences not processed)
                        rawQuasis.Add(val.Raw ?? string.Empty);
                    }

                    var expressions = new List<HIRExpression>(templateLiteral.Expressions.Count);
                    foreach (var exprNode in templateLiteral.Expressions)
                    {
                        if (!TryParseExpression(exprNode, out var parsedExpr))
                        {
                            return false;
                        }
                        expressions.Add(parsedExpr!);
                    }

                    var template = new HIRTemplateLiteralExpression(quasis, expressions, rawQuasis);
                    var location = SourceLocation.FromNode(taggedTemplate.Quasi);
                    hirExpr = new HIRTaggedTemplateExpression(tagExpr!, template, location);
                    return true;
                }

            case ConditionalExpression conditionalExpr:
                // Handle conditional (ternary) expressions: test ? consequent : alternate
                if (!TryParseExpression(conditionalExpr.Test, out var testExpr) ||
                    !TryParseExpression(conditionalExpr.Consequent, out var consequentExpr) ||
                    !TryParseExpression(conditionalExpr.Alternate, out var alternateExpr))
                {
                    return false;
                }

                hirExpr = new HIRConditionalExpression(testExpr!, consequentExpr!, alternateExpr!);
                return true;

            case LogicalExpression logicalExpr:
                // Handle logical expressions (&&, ||) as binary expressions.
                // Short-circuit semantics are handled during lowering.
                if (!TryParseExpression(logicalExpr.Left, out var logicalLeft) ||
                    !TryParseExpression(logicalExpr.Right, out var logicalRight))
                {
                    return false;
                }

                hirExpr = new HIRBinaryExpression(logicalExpr.Operator, logicalLeft!, logicalRight!);
                return true;

            case BinaryExpression binaryExpr:
                if (binaryExpr.Operator == Acornima.Operator.In
                    && binaryExpr.Left is PrivateIdentifier brandIdentifier
                    && TryGetPrivateMemberClassDefinition(brandIdentifier.Name, out var brandClassScope, out var brandClassBody)
                    && !brandClassBody.Body.Any(element => element switch
                    {
                        PropertyDefinition property =>
                            property.Key is PrivateIdentifier privateKey
                            && string.Equals(privateKey.Name, brandIdentifier.Name, StringComparison.Ordinal)
                            && property.Static,
                        MethodDefinition method =>
                            method.Key is PrivateIdentifier privateKey
                            && string.Equals(privateKey.Name, brandIdentifier.Name, StringComparison.Ordinal)
                            && method.Static,
                        _ => false
                    })
                    && TryParseExpression(binaryExpr.Right, out var brandTarget))
                {
                    hirExpr = new HIRPrivateBrandCheckExpression
                    {
                        RegistryClassName = GetRegistryClassName(brandClassScope),
                        Value = brandTarget!
                    };
                    return true;
                }

                // Handle binary expressions
                HIRExpression? leftExpr;
                HIRExpression? rightExpr;

                if (!TryParseExpression(binaryExpr.Left, out leftExpr) ||
                    !TryParseExpression(binaryExpr.Right, out rightExpr))
                {
                    return false;
                }

                hirExpr = new HIRBinaryExpression(binaryExpr.Operator, leftExpr!, rightExpr!);
                return true;

            case CallExpression callExpr:
                if (TryParseDirectEvalLiteral(callExpr, out var evalExpr))
                {
                    hirExpr = evalExpr;
                    return true;
                }

                if (TryCreateDynamicFunctionExpression(callExpr, out var dynamicFunctionExpr))
                {
                    hirExpr = dynamicFunctionExpr;
                    return true;
                }

                // Handle call expressions
                HIRExpression? calleeExpr;
                var argExprs = new List<HIRExpression>();
                Acornima.Ast.Expression normalizedCallee = callExpr.Callee;
                while (normalizedCallee is ParenthesizedExpression parenthesizedCallee)
                {
                    normalizedCallee = parenthesizedCallee.Expression;
                }

                if (!TryParseExpression(normalizedCallee, out calleeExpr))
                {
                    Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                        $"HIR parse failed for call callee expression {normalizedCallee.Type}");
                    return false;
                }

                foreach (var arg in callExpr.Arguments)
                {
                    // Support spread arguments: f(...iterable)
                    if (arg is SpreadElement spread)
                    {
                        if (!TryParseExpression(spread.Argument, out var spreadArg) || spreadArg == null)
                        {
                            Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                                $"HIR parse failed for call spread argument {spread.Argument.Type}");
                            return false;
                        }
                        argExprs.Add(new HIRSpreadElement(spreadArg));
                        continue;
                    }

                    if (!TryParseExpression(arg, out var argHirExpr) || argHirExpr == null)
                    {
                        Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                            $"HIR parse failed for call argument {arg.Type}");
                        return false;
                    }
                    argExprs.Add(argHirExpr);
                }

                if (callExpr.Optional
                    && calleeExpr is HIRChainExpression calleeChain)
                {
                    hirExpr = new HIRChainExpression(
                        calleeChain.BaseExpression,
                        calleeChain.Segments
                            .Concat(new[]
                            {
                                new HIRChainCallSegment(
                                    argExprs,
                                    callExpr.Optional)
                            })
                            .ToArray());
                    return true;
                }

                if (callExpr.Optional)
                {
                    hirExpr = new HIROptionalCallExpression(calleeExpr!, argExprs);
                    return true;
                }

                TryCreateStableDirectCallableTarget(
                    callExpr,
                    calleeExpr!,
                    out var stableDirectCallableTarget);
                if (calleeExpr is HIRVariableExpression directOnlyVariable
                    && directOnlyVariable.Name.BindingInfo.CallableMaterialization?.Kind
                        == CallableMaterializationKind.DirectOnly
                    && stableDirectCallableTarget == null)
                {
                    Jroc.IR.IRPipelineMetrics.RecordFailureIfUnset(
                        $"HIR stable-call invariant failed for direct-only binding '{directOnlyVariable.Name.Name}'");
                    return false;
                }
                hirExpr = new HIRCallExpression(
                    calleeExpr!,
                    argExprs,
                    stableDirectCallableTarget,
                    ResolveStaticClassMethodTarget(calleeExpr!));
                if (calleeExpr is HIRSuperExpression)
                {
                    if (!TryBuildSuperCallInitializers(out var instanceInitializers))
                        return false;
                    hirExpr = new HIRCallExpression(calleeExpr, argExprs)
                    {
                        InstanceInitializers = instanceInitializers
                    };
                }
                return true;

            case ImportExpression importExpr:
                if (!TryParseExpression(importExpr.Source, out var specifierExpr) || specifierExpr == null)
                {
                    return false;
                }
                
                HIRExpression? importOptions = null;
                if (importExpr.Options != null
                    && !TryParseExpression(importExpr.Options, out importOptions))
                {
                    return false;
                }

                hirExpr = new HIRImportExpression(specifierExpr, importOptions, importExpr.Phase.ToString());
                return true;

            case NewExpression newExpr:
                if (TryCreateDynamicFunctionExpression(newExpr, out var dynamicCtorExpr))
                {
                    hirExpr = dynamicCtorExpr;
                    return true;
                }

                // PL3.3: NewExpression support in IR pipeline.
                // - PL3.3a: built-in Error types
                // - PL3.3b: user-defined classes
                // - PL3.3c: dynamic/new-on-value (e.g., const C = require('...'); new C(...))
                // - PL3.3d: Array constructor semantics
                // - PL3.3e/f: String/Boolean/Number constructor sugar
                // - PL3.3g: intrinsic runtime constructors (Date/RegExp/Set/Promise/Int32Array/etc.)
                if (newExpr.Callee is not Identifier newCalleeId)
                {
                    // Dynamic/new-on-value fallback: allow `new <expr>(...)` where the constructor
                    // is computed (e.g., `new impl.Window(...)`). Lowering will emit a call to
                    // JavaScriptRuntime.ObjectRuntime.ConstructValue.
                    if (!TryParseExpression(newExpr.Callee, out var dynamicCallee) || dynamicCallee == null)
                    {
                        return false;
                    }

                    if (!TryParseArguments(newExpr.Arguments, out var dynamicArgs))
                    {
                        return false;
                    }

                    hirExpr = new HIRNewExpression(dynamicCallee, dynamicArgs);
                    return true;
                }

                var newCalleeSymbol = _currentScope.FindSymbol(newCalleeId.Name);
                if (newCalleeSymbol.Kind != BindingKind.Global)
                {
                    if (!TryParseArguments(newExpr.Arguments, out var userArgs))
                    {
                        return false;
                    }

                    // If this is a user-defined class declaration, lowering will take the direct class ctor fast-path.
                    // Otherwise, lowering will fall back to dynamic construction (runtime ConstructValue).

                    hirExpr = new HIRNewExpression(new HIRVariableExpression(newCalleeSymbol), userArgs);
                    return true;
                }

                var calleeName = newCalleeId.Name;

                bool isBuiltInError = Jroc.IR.BuiltInErrorTypes.IsBuiltInErrorTypeName(calleeName);
                bool isArrayCtor = string.Equals(calleeName, "Array", StringComparison.Ordinal);
                bool isStringCtor = string.Equals(calleeName, "String", StringComparison.Ordinal);
                bool isBooleanCtor = string.Equals(calleeName, "Boolean", StringComparison.Ordinal);
                bool isNumberCtor = string.Equals(calleeName, "Number", StringComparison.Ordinal);
                bool isFunctionCtor = string.Equals(calleeName, "Function", StringComparison.Ordinal);
                var intrinsicType = DefaultRuntimeIntrinsicCatalog.TryGetIntrinsicObject(calleeName, out var intrinsic)
                    && intrinsic != null
                    ? intrinsic.Type
                    : null;

                var globalThisProperty = typeof(JavaScriptRuntime.GlobalThis).GetProperty(
                    calleeName,
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                bool isConstructibleGlobalThisProperty =
                    globalThisProperty != null
                    && (typeof(Delegate).IsAssignableFrom(globalThisProperty.PropertyType)
                        || typeof(JavaScriptRuntime.JsFunctionObject).IsAssignableFrom(
                            globalThisProperty.PropertyType)
                        || typeof(Type).IsAssignableFrom(globalThisProperty.PropertyType));

                if (!TryParseArguments(newExpr.Arguments, out var newArgExprs))
                {
                    return false;
                }

                if (newArgExprs.Any(argument => argument is HIRSpreadElement))
                {
                    hirExpr = new HIRNewExpression(new HIRVariableExpression(newCalleeSymbol), newArgExprs);
                    return true;
                }

                if (!isBuiltInError
                    && !isArrayCtor
                    && !isStringCtor
                    && !isBooleanCtor
                    && !isNumberCtor
                    && !isFunctionCtor
                    && intrinsicType == null
                    && !isConstructibleGlobalThisProperty)
                {
                    // Unknown global constructor values (for example legacy host globals like Enumerator)
                    // should lower through the dynamic ConstructValue path rather than being rejected.
                    hirExpr = new HIRNewExpression(new HIRVariableExpression(newCalleeSymbol), newArgExprs);
                    return true;
                }

                var maximumBuiltInErrorArguments =
                    string.Equals(calleeName, "SuppressedError", StringComparison.Ordinal)
                    || string.Equals(calleeName, "AggregateError", StringComparison.Ordinal)
                    ? 3
                    : 2;
                if (isBuiltInError && newArgExprs.Count > maximumBuiltInErrorArguments)
                {
                    return false;
                }

                // For constructor-sugar primitives, accept 0 or 1 argument only.
                if ((isStringCtor || isBooleanCtor || isNumberCtor) && newArgExprs.Count > 1)
                {
                    return false;
                }

                // For generic intrinsic ctors, keep the IR surface conservative for now.
                // We only lower common ctor shapes: .ctor(), .ctor(object), .ctor(object, object),
                // and .ctor(object, object, object).
                if (intrinsicType != null
                    && !(isArrayCtor || isStringCtor || isBooleanCtor || isNumberCtor)
                    && !string.Equals(calleeName, "Date", StringComparison.Ordinal))
                {
                    // Namespace objects and user replacements use the dynamic
                    // path, where constructibility is checked at runtime.
                    if (!(intrinsicType.IsAbstract && intrinsicType.IsSealed) && !isFunctionCtor && newArgExprs.Count > 3)
                    {
                        return false;
                    }
                }

                hirExpr = new HIRNewExpression(new HIRVariableExpression(newCalleeSymbol), newArgExprs);
                return true;

            case UpdateExpression updateExpr:
                if (!TryParseExpression(updateExpr.Argument, out var updateArgExpr))
                {
                    return false;
                }

                hirExpr = updateExpr.Argument is CallExpression
                    ? new HIRInvalidCallTargetExpression(updateArgExpr!)
                    : new HIRUpdateExpression(updateExpr.Operator, updateExpr.Prefix, updateArgExpr!);
                return true;

            case UnaryExpression unaryExpr:
                if (unaryExpr.Operator == Acornima.Operator.Delete && unaryExpr.Argument is Identifier deleteIdentifier)
                {
                    hirExpr = new HIRUnaryExpression(unaryExpr.Operator,
                        new HIRVariableExpression(_currentScope.FindSymbol(deleteIdentifier.Name)));
                    return true;
                }
                if (!TryParseExpression(unaryExpr.Argument, out var unaryArgExpr))
                {
                    return false;
                }

                hirExpr = new HIRUnaryExpression(unaryExpr.Operator, unaryArgExpr!);
                return true;
            case Identifier identifierExpr:
                // FindSymbol always returns a Symbol; BindingKind.Global indicates an undeclared/ambient global.
                // If the symbol is user-declared (var/let/const/function), it shadows any global constant.
                var symbol = _currentScope.FindSymbol(identifierExpr.Name);
                if (_classHeritageScope != null
                    && ReferenceEquals(symbol.BindingInfo.DeclaringScope, _classHeritageScope))
                {
                    hirExpr = new HIRClassNameTDZExpression(identifierExpr.Name);
                    return true;
                }
                if (symbol.Kind != BindingKind.Global)
                {
                    if (TryCreateClassExpressionNameValue(symbol, out var classExpressionNameValue))
                    {
                        hirExpr = classExpressionNameValue;
                        return true;
                    }

                    hirExpr = new HIRVariableExpression(symbol);
                    return true;
                }

                // Synthetic global binding: prefer known global constants when not shadowed.
                if (_activeWithDepth == 0
                    && !_rootScope.MayUseBoundWithObject
                    && KnownGlobalConstants.TryGetValue(identifierExpr.Name, out var constant))
                {
                    hirExpr = new HIRLiteralExpression(constant.Kind, constant.Value);
                    return true;
                }

                // Otherwise treat it as a global variable reference (e.g., console/require).
                hirExpr = new HIRVariableExpression(symbol);
                return true;
            case AssignmentExpression assignExpr:
                if (assignExpr.Left is CallExpression lhsCall)
                {
                    if (!TryParseExpression(lhsCall, out var lhsCallExpr))
                    {
                        return false;
                    }
                    hirExpr = new HIRInvalidCallTargetExpression(lhsCallExpr!);
                    return true;
                }
                // Handle assignment expressions (e.g., x = 5, y = x + 1)
                if (!TryParseExpression(assignExpr.Right, out var assignValueExpr))
                {
                    return false;
                }

                // Identifier assignment: x = expr / x += expr
                if (assignExpr.Left is Identifier assignTargetId)
                {
                    var targetSymbol = _currentScope.FindSymbol(assignTargetId.Name);
                    if (TryCreateClassExpressionNameValue(targetSymbol, out _))
                    {
                        hirExpr = new HIRThrowTypeErrorExpression("Cannot assign to class name in class expression");
                        return true;
                    }

                    hirExpr = new HIRAssignmentExpression(targetSymbol, assignExpr.Operator, assignValueExpr!)
                    {
                        InferName = assignExpr.Start == assignTargetId.Start
                    };
                    return true;
                }

                // PL4.2a/b: Member assignments (obj.prop = value, obj[index] = value)
                if (assignExpr.Left is MemberExpression memberTarget)
                {
                    if (!TryParseExpression(memberTarget.Object, out var memberObjectExpr))
                    {
                        return false;
                    }

                    if (memberTarget.Computed)
                    {
                        if (!TryParseExpression(memberTarget.Property, out var memberIndexExpr))
                        {
                            return false;
                        }

                        hirExpr = new HIRIndexAssignmentExpression(memberObjectExpr!, memberIndexExpr!, assignExpr.Operator, assignValueExpr!);
                        return true;
                    }

                    if (!memberTarget.Computed && memberTarget.Property is PrivateIdentifier privateMemberId)
                    {
                        if (!TryGetPrivateMemberClassDefinition(privateMemberId.Name, out var privateClassScope, out _))
                        {
                            return false;
                        }

                        var hasPrivateAccessorOrMethod = TryResolvePrivateAccessorOrMethod(
                            privateMemberId,
                            out _,
                            out var getterMethodName,
                            out var setterMethodName,
                            out var privateMethodName,
                            out var hasAccessor);

                        if (assignExpr.Operator != Acornima.Operator.Assignment)
                        {
                            hirExpr = new HIRPrivateReadModifyWriteExpression
                            {
                                Operator = assignExpr.Operator,
                                Receiver = memberObjectExpr!,
                                RegistryClassName =
                                    GetRegistryClassName(
                                        privateClassScope),
                                FieldName =
                                    hasPrivateAccessorOrMethod
                                        ? null
                                        : privateMemberId.Name,
                                GetterMethodName = getterMethodName,
                                SetterMethodName = setterMethodName,
                                MethodName = privateMethodName,
                                HasAccessor = hasAccessor,
                                Value = assignValueExpr!,
                            };
                            return true;
                        }

                        if (hasPrivateAccessorOrMethod)
                        {
                            if (setterMethodName != null)
                            {
                                hirExpr = new HIRPrivateAccessorAssignmentExpression
                                {
                                    Receiver = memberObjectExpr!,
                                    RegistryClassName = GetRegistryClassName(privateClassScope),
                                    SetterMethodName = setterMethodName,
                                    Value = assignValueExpr!
                                };
                                return true;
                            }

                            if (hasAccessor || privateMethodName != null)
                            {
                                hirExpr = new HIRThrowTypeErrorExpression($"'#{privateMemberId.Name}' was defined without a setter");
                                return true;
                            }
                        }

                        hirExpr = new HIRStorePrivateReceiverFieldExpression
                        {
                            RegistryClassName = GetRegistryClassName(privateClassScope),
                            FieldName = privateMemberId.Name,
                            Receiver = memberObjectExpr!,
                            Value = assignValueExpr!
                        };
                        return true;
                    }

                    if (memberTarget.Property is not Identifier memberPropId)
                    {
                        return false;
                    }

                    hirExpr = new HIRPropertyAssignmentExpression(memberObjectExpr!, memberPropId.Name, assignExpr.Operator, assignValueExpr!);
                    return true;
                }

                // PL4.2c: Destructuring assignment (only simple '=' supported)
                if (assignExpr.Operator != Acornima.Operator.Assignment)
                {
                    return false;
                }

                if (assignExpr.Left is Acornima.Ast.ObjectPattern or Acornima.Ast.ArrayPattern)
                {
                    if (!TryParsePattern(assignExpr.Left, out var hirPattern))
                    {
                        return false;
                    }

                    hirExpr = new HIRDestructuringAssignmentExpression(hirPattern!, assignValueExpr!);
                    return true;
                }

                return false;

            case MemberExpression memberExpr:
                // Handle member expressions
                HIRExpression? objectExpr;

                // Private instance member access: this.#name
                if (!memberExpr.Computed && memberExpr.Object is ThisExpression
                    && _staticThisRegistryClassName == null
                    && memberExpr.Property is Acornima.Ast.PrivateIdentifier ppid
                    && TryGetEnclosingClassScope(_currentScope, out var immediateClassScope)
                    && TryGetPrivateMemberClassDefinition(ppid.Name, out var ownerClassScope, out _)
                    && ReferenceEquals(immediateClassScope, ownerClassScope))
                {
                    if (!TryGetEnclosingClassScope(_currentScope, out var classScope))
                    {
                        return false;
                    }

                    if (TryResolvePrivateAccessorOrMethod(ppid, out _, out var getterMethodName, out _, out var privateMethodName, out var hasAccessor))
                    {
                        hirExpr = new HIRLoadPrivateReceiverFieldExpression
                        {
                            RegistryClassName = GetRegistryClassName(classScope),
                            FieldName = ppid.Name,
                            Receiver = new HIRThisExpression(),
                            GetterMethodName = getterMethodName,
                            MethodName = privateMethodName,
                            HasAccessor = hasAccessor
                        };
                        return true;
                    }

                    hirExpr = new HIRLoadPrivateReceiverFieldExpression
                    {
                        RegistryClassName = GetRegistryClassName(classScope),
                        FieldName = ppid.Name,
                        Receiver = new HIRThisExpression()
                    };
                    return true;
                }

                if (!TryParseExpression(memberExpr.Object, out objectExpr))
                {
                    return false;
                }

                if (!memberExpr.Computed && memberExpr.Property is PrivateIdentifier privateReceiverField)
                {
                    if (!TryGetPrivateMemberClassDefinition(privateReceiverField.Name, out var privateReceiverClassScope, out _))
                    {
                        return false;
                    }

                    TryResolvePrivateAccessorOrMethod(privateReceiverField, out _,
                        out var getterMethodName, out _, out var privateMethodName, out var hasAccessor);
                    hirExpr = new HIRLoadPrivateReceiverFieldExpression
                    {
                        RegistryClassName = GetRegistryClassName(privateReceiverClassScope),
                        FieldName = privateReceiverField.Name,
                        Receiver = objectExpr!,
                        GetterMethodName = getterMethodName,
                        MethodName = privateMethodName,
                        HasAccessor = hasAccessor
                    };
                    return true;
                }

                // Optional chaining: obj?.prop / obj?.[expr]
                if (memberExpr.Optional)
                {
                    if (memberExpr.Computed)
                    {
                        if (!TryParseExpression(memberExpr.Property, out var optionalIndexExpr))
                        {
                            return false;
                        }

                        hirExpr = new HIROptionalIndexAccessExpression(objectExpr!, optionalIndexExpr!);
                        return true;
                    }

                    if (memberExpr.Property is not Identifier optionalPropertyIdentifier)
                    {
                        return false;
                    }

                    hirExpr = new HIROptionalPropertyAccessExpression(objectExpr!, optionalPropertyIdentifier.Name);
                    return true;
                }

                if (memberExpr.Computed)
                {
                    // Computed property access: obj[expr]
                    if (!TryParseExpression(memberExpr.Property, out var indexExpr))
                    {
                        return false;
                    }
                    hirExpr = new HIRIndexAccessExpression(objectExpr!, indexExpr!);
                    return true;
                }

                if (memberExpr.Property is not Identifier propertyIdentifier)
                {
                    return false; // Only support identifier properties for non-computed access
                }

                hirExpr = new HIRPropertyAccessExpression(objectExpr!, propertyIdentifier.Name);
                return true;

            case ClassExpression classExpr:
                {
                    // ClassExpression used as a value (e.g., module.exports = class Foo {...}).
                    // The class is emitted as a CLR type; the expression value is the System.Type.
                    var classExprScope = FindChildScopeForAstNode(classExpr);
                    if (classExprScope == null)
                    {
                        return false;
                    }

                    if (classExpr.Decorators.Count > 0)
                    {
                        return TryBuildDecoratedClass(classExpr, classExprScope, out hirExpr);
                    }

                    var registryClassName = $"{(classExprScope.DotNetNamespace ?? "Classes")}.{(classExprScope.DotNetTypeName ?? classExprScope.Name)}";
                    if (!TryBuildClassStaticInitializationStatements(classExpr, classExprScope, out var staticInitStatements, out var classNameBindingInsertIndex))
                    {
                        return false;
                    }

                    HIRExpression? classExprSuperClass = null;
                    if (classExpr.SuperClass != null)
                    {
                        var heritageExpression = UnwrapClassHeritageExpression(classExpr.SuperClass)!;
                        if (heritageExpression is ArrowFunctionExpression)
                        {
                            staticInitStatements.Insert(0, new HIRExpressionStatement(
                                new HIRThrowTypeErrorExpression("Class extends value is not a constructor or null")));
                        }
                        else
                        {
                            var heritageBuilder = new HIRMethodBuilder(classExprScope) { _classHeritageScope = classExprScope };
                            if (!heritageBuilder.TryParseExpressionForPrologue(
                                    heritageExpression,
                                    out classExprSuperClass)
                                || classExprSuperClass == null)
                            {
                                return false;
                            }
                        }

                    }

                    var explicitClassName = (classExpr.Id as Identifier)?.Name;
                    if (classExpr.Id is Identifier className
                        && classExprScope.Bindings.TryGetValue(className.Name, out var classNameBinding)
                        && classNameBinding.IsCaptured)
                    {
                        var classConstructorValueExpr = new HIRInitializedUserClassTypeExpression(
                            registryClassName,
                            classExprScope,
                            [],
                            classExprSuperClass,
                            isClassExpression: true,
                            explicitName: explicitClassName);
                        var classSymbol = new Symbol(classNameBinding);
                        var bindingInsertionIndex = classNameBindingInsertIndex >= 0
                            ? classNameBindingInsertIndex
                            : staticInitStatements.Count;
                        staticInitStatements.Insert(bindingInsertionIndex, new HIRVariableDeclaration(classSymbol, classConstructorValueExpr));
                    }

                    hirExpr = new HIRInitializedUserClassTypeExpression(
                        registryClassName,
                        classExprScope,
                        staticInitStatements,
                        classExprSuperClass,
                        isClassExpression: true,
                        explicitName: explicitClassName);
                    return true;
                }

            case ArrowFunctionExpression arrowExpr:
                // PL3.7: ArrowFunctionExpression as an expression (closure creation)
                // We treat the arrow as an opaque callable value; its body is compiled separately.
                // Support matches current IR pipeline: identifiers, simple defaults, and destructuring patterns.
                // Rest parameters are not supported.
                if (!HIRBuilder.ParamsSupportedForIR(arrowExpr.Params))
                {
                    return false;
                }

                var arrowScope = FindChildScopeForAstNode(arrowExpr)
                    ?? FindDescendantArrowScopeForAstNode(arrowExpr);
                if (arrowScope == null)
                {
                    return false;
                }

                var superConstructorUsage =
                    HIRBuilder.AnalyzeArrowSuperConstructorUsage(arrowExpr);
                hirExpr = new HIRArrowFunctionExpression(
                    CreateArrowFunctionCallableId(arrowScope, arrowExpr),
                    arrowScope,
                    superConstructorUsage.RequiresContext,
                    superConstructorUsage.ContainsCallInBody)
                {
                    CapturedThis = _staticThisRegistryClassName == null
                        ? null
                        : new HIRUserClassTypeExpression(_staticThisRegistryClassName)
                };
                return true;

            case FunctionExpression funcExpr:
                // PL3.6: FunctionExpression as an expression (closure creation)
                // Treat the function expression as an opaque callable value; its body is compiled separately.
                // Support matches current IR pipeline: identifiers, simple defaults, and destructuring patterns.
                // Rest parameters are not supported.
                if (!HIRBuilder.ParamsSupportedForIR(funcExpr.Params))
                {
                    return false;
                }

                var funcScope = FindFunctionScopeForFunctionExpression(funcExpr);
                if (funcScope == null)
                {
                    return false;
                }

                hirExpr = CreateFunctionExpressionValue(funcScope, funcExpr);
                return true;

            case NumericLiteral literalExpr:
                hirExpr = new HIRLiteralExpression(JavascriptType.Number, literalExpr.Value);
                return true;
            case StringLiteral stringLiteralExpr:
                hirExpr = new HIRLiteralExpression(JavascriptType.String, stringLiteralExpr.Value);
                return true;
            case BooleanLiteral booleanLiteralExpr:
                hirExpr = new HIRLiteralExpression(JavascriptType.Boolean, booleanLiteralExpr.Value);
                return true;
            case Literal bigIntLiteral when TryCreateBigIntLiteralExpression(bigIntLiteral, out hirExpr):
                return true;
            case Literal regexLiteral when regexLiteral.Raw != null && regexLiteral.Raw.TrimStart().StartsWith("/"):
                // Regex literal like /pattern/flags.
                // NOTE: Acornima 1.1.1 does not expose parsed pattern/flags on Literal,
                // so we extract from Literal.Value when possible and otherwise parse Literal.Raw.
                if (TryExtractRegexLiteral(regexLiteral, out var pattern, out var flags))
                {
                    var regExpSymbol = _currentScope.FindSymbol("RegExp");
                    hirExpr = new HIRNewExpression(
                        new HIRVariableExpression(regExpSymbol),
                        new List<HIRExpression>
                        {
                            new HIRLiteralExpression(JavascriptType.String, pattern),
                            new HIRLiteralExpression(JavascriptType.String, flags)
                        },
                        isRegExpLiteral: true);
                    return true;
                }
                return false;
            case Literal genericLiteral when genericLiteral.Value is null:
                // JavaScript 'null' literal
                hirExpr = new HIRLiteralExpression(JavascriptType.Null, null);
                return true;

            case ArrayExpression arrayExpr:
                // Parse array literal elements including spread elements
                var arrayElements = new List<HIRExpression>();
                foreach (var element in arrayExpr.Elements)
                {
                    if (element == null)
                    {
                        arrayElements.Add(new HIRArrayHoleExpression());
                        continue;
                    }

                    if (element is SpreadElement spreadElement)
                    {
                        // Parse the spread element's argument
                        if (!TryParseExpression(spreadElement.Argument, out var spreadArgHir))
                        {
                            return false;
                        }
                        arrayElements.Add(new HIRSpreadElement(spreadArgHir!));
                    }
                    else
                    {
                        if (!TryParseExpression(element, out var elementHir))
                        {
                            return false;
                        }
                        arrayElements.Add(elementHir!);
                    }
                }
                hirExpr = new HIRArrayExpression(arrayElements);
                return true;

            case ObjectExpression objExpr:
                // Parse object literal properties
                var objectMembers = new List<HIRObjectMember>();
                foreach (var property in objExpr.Properties)
                {
                    if (property is SpreadElement spread)
                    {
                        // Spread member: { ...expr }
                        if (!TryParseExpression(spread.Argument, out var spreadArgHir))
                        {
                            return false;
                        }

                        objectMembers.Add(new HIRObjectSpreadProperty(spreadArgHir!));
                        continue;
                    }

                    if (property is MethodDefinition methodDef)
                    {
                        if (methodDef.Value is not Acornima.Ast.Expression methodValueExpression)
                        {
                            return false;
                        }

                        if (!TryParseExpression(methodValueExpression, out var methodValueHir))
                        {
                            return false;
                        }

                        if (methodDef.Kind == PropertyKind.Get || methodDef.Kind == PropertyKind.Set)
                        {
                            var getterValue = methodDef.Kind == PropertyKind.Get ? methodValueHir : null;
                            var setterValue = methodDef.Kind == PropertyKind.Set ? methodValueHir : null;

                            if (methodDef.Computed)
                            {
                                if (methodDef.Key is not Acornima.Ast.Expression methodKeyExpression)
                                {
                                    return false;
                                }
                                if (!TryParseExpression(methodKeyExpression, out var accessorKeyExprHir))
                                {
                                    return false;
                                }

                                objectMembers.Add(new HIRObjectComputedAccessorProperty(accessorKeyExprHir!, getterValue, setterValue));
                            }
                            else
                            {
                                if (!TryGetNonComputedPropertyName(methodDef.Key, out var methodName))
                                {
                                    return false;
                                }

                                objectMembers.Add(new HIRObjectAccessorProperty(methodName!, getterValue, setterValue));
                            }

                            continue;
                        }

                        if (methodDef.Kind != PropertyKind.Init)
                        {
                            return false;
                        }

                        if (methodDef.Computed)
                        {
                            if (methodDef.Key is not Acornima.Ast.Expression methodKeyExpression)
                            {
                                return false;
                            }
                            if (!TryParseExpression(methodKeyExpression, out var keyExprHir))
                            {
                                return false;
                            }
                            objectMembers.Add(new HIRObjectComputedProperty(keyExprHir!, methodValueHir!, isMethodDefinition: true));
                        }
                        else
                        {
                            if (!TryGetNonComputedPropertyName(methodDef.Key, out var methodName))
                            {
                                return false;
                            }

                            objectMembers.Add(new HIRObjectProperty(methodName!, methodValueHir!, isMethodDefinition: true));
                        }

                        continue;
                    }

                    if (property is not ObjectProperty objProp)
                    {
                        // Unhandled object member type
                        return false;
                    }

                    if (objProp.Kind == PropertyKind.Get || objProp.Kind == PropertyKind.Set)
                    {
                        if (objProp.Value is not Acornima.Ast.Expression accessorValueExpression)
                        {
                            return false;
                        }
                        if (!TryParseExpression(accessorValueExpression, out var accessorValueExpr))
                        {
                            return false;
                        }

                        var getterValue = objProp.Kind == PropertyKind.Get ? accessorValueExpr : null;
                        var setterValue = objProp.Kind == PropertyKind.Set ? accessorValueExpr : null;

                        if (objProp.Computed)
                        {
                            if (objProp.Key is not Acornima.Ast.Expression accessorKeyExpression)
                            {
                                return false;
                            }
                            if (!TryParseExpression(accessorKeyExpression, out var accessorKeyExpr))
                            {
                                return false;
                            }

                            objectMembers.Add(new HIRObjectComputedAccessorProperty(accessorKeyExpr!, getterValue, setterValue));
                            continue;
                        }

                        if (!TryGetNonComputedPropertyName(objProp.Key, out var accessorName))
                        {
                            return false;
                        }

                        objectMembers.Add(new HIRObjectAccessorProperty(accessorName!, getterValue, setterValue));
                        continue;
                    }

                    if (objProp.Kind != PropertyKind.Init)
                    {
                        return false;
                    }

                    // Computed property: { [expr]: value }
                    if (objProp.Computed)
                    {
                        if (objProp.Key is not Acornima.Ast.Expression keyExpression)
                        {
                            return false;
                        }
                        if (!TryParseExpression(keyExpression, out var keyExprHir))
                        {
                            return false;
                        }

                        if (objProp.Value is not Acornima.Ast.Expression computedValueExpression)
                        {
                            return false;
                        }
                        if (!TryParseExpression(computedValueExpression, out var computedValueExpr))
                        {
                            return false;
                        }
                        if (objProp.Method
                            && computedValueExpr is HIRFunctionExpression computedMethod)
                        {
                            computedValueExpr = new HIRFunctionExpression(
                                computedMethod.CallableId,
                                computedMethod.FunctionScope,
                                isNonConstructible: true)
                            {
                                PrivateOwnerRegistryClassName = computedMethod.PrivateOwnerRegistryClassName
                            };
                        }

                        objectMembers.Add(new HIRObjectComputedProperty(
                            keyExprHir!,
                            computedValueExpr!,
                            isMethodDefinition: objProp.Method));
                        continue;
                    }

                    // Determine property key name
                    if (!TryGetNonComputedPropertyName(objProp.Key, out var propName))
                    {
                        return false;
                    }

                    // Parse property value (Value is a Node, cast to Expression)
                    if (objProp.Value is not Acornima.Ast.Expression valueExpression)
                    {
                        // Property value is not an expression (e.g., shorthand method)
                        return false;
                    }
                    if (!TryParseExpression(valueExpression, out var valueExpr))
                    {
                        return false;
                    }
                    if (objProp.Method && valueExpr is HIRFunctionExpression method)
                    {
                        valueExpr = new HIRFunctionExpression(
                            method.CallableId,
                            method.FunctionScope,
                            isNonConstructible: true)
                        {
                            PrivateOwnerRegistryClassName = method.PrivateOwnerRegistryClassName
                        };
                    }

                    objectMembers.Add(new HIRObjectProperty(
                        propName!,
                        valueExpr!,
                        isPrototypeMutation: !objProp.Shorthand && string.Equals(propName, "__proto__", StringComparison.Ordinal),
                        isMethodDefinition: objProp.Method));
                }
                hirExpr = new HIRObjectExpression(objectMembers, FindObjectLiteralShape(objExpr));
                return true;

            // Handle other expression types as needed
            default:
                return false;
        }
    }

    private bool TryParseChainExpression(
        ChainExpression chainExpression,
        out HIRExpression? hirExpression)
    {
        hirExpression = null;
        var segments = new List<HIRChainSegment>();
        if (!TryParseChainElement(
                chainExpression.Expression,
                segments,
                out var baseExpression)
            || baseExpression == null)
        {
            return false;
        }

        hirExpression = new HIRChainExpression(baseExpression, segments);
        return true;
    }

    private bool TryParseChainElement(
        Acornima.Ast.Expression expression,
        List<HIRChainSegment> segments,
        out HIRExpression? baseExpression)
    {
        switch (expression)
        {
            case MemberExpression memberExpression:
                if (!TryParseChainElement(
                        memberExpression.Object,
                        segments,
                        out baseExpression))
                {
                    return false;
                }

                if (memberExpression.Computed)
                {
                    if (!TryParseExpression(
                            memberExpression.Property,
                            out var indexExpression)
                        || indexExpression == null)
                    {
                        return false;
                    }

                    segments.Add(new HIRChainIndexSegment(
                        indexExpression,
                        memberExpression.Optional));
                    return true;
                }

                if (memberExpression.Property is PrivateIdentifier)
                {
                    if (!TryParseExpression(memberExpression, out var access)
                        || access is not HIRLoadPrivateReceiverFieldExpression privateAccess)
                    {
                        return false;
                    }
                    segments.Add(new HIRChainPrivateSegment(privateAccess, memberExpression.Optional));
                    return true;
                }

                if (memberExpression.Property is not Identifier propertyIdentifier)
                {
                    return false;
                }

                segments.Add(new HIRChainPropertySegment(
                    propertyIdentifier.Name,
                    memberExpression.Optional));
                return true;

            case CallExpression callExpression:
                if (!callExpression.Optional
                    && !ContainsOptionalChainElement(callExpression.Callee))
                {
                    return TryParseExpression(callExpression, out baseExpression);
                }

                if (!TryParseChainElement(
                        callExpression.Callee,
                        segments,
                        out baseExpression)
                    || !TryParseArguments(
                        callExpression.Arguments,
                        out var arguments))
                {
                    return false;
                }

                if (callExpression.Optional
                    && baseExpression is HIRChainExpression nestedChain)
                {
                    segments.AddRange(nestedChain.Segments);
                    baseExpression = nestedChain.BaseExpression;
                }

                segments.Add(new HIRChainCallSegment(
                    arguments,
                    callExpression.Optional));
                return true;

            default:
                return TryParseExpression(expression, out baseExpression);
        }
    }

    private static bool ContainsOptionalChainElement(
        Acornima.Ast.Expression expression)
        => expression switch
        {
            MemberExpression member =>
                member.Optional
                || ContainsOptionalChainElement(member.Object),
            CallExpression call =>
                call.Optional
                || ContainsOptionalChainElement(call.Callee),
            ChainExpression => true,
            _ => false
        };

    private bool TryParseArguments(
        in NodeList<Expression> argumentNodes,
        out IReadOnlyList<HIRExpression> arguments)
    {
        var parsedArguments = new List<HIRExpression>(argumentNodes.Count);
        foreach (var argument in argumentNodes)
        {
            if (argument is SpreadElement spread)
            {
                if (!TryParseExpression(spread.Argument, out var spreadArgument)
                    || spreadArgument == null)
                {
                    arguments = Array.Empty<HIRExpression>();
                    return false;
                }

                parsedArguments.Add(new HIRSpreadElement(spreadArgument));
                continue;
            }

            if (!TryParseExpression(argument, out var parsedArgument)
                || parsedArgument == null)
            {
                arguments = Array.Empty<HIRExpression>();
                return false;
            }

            parsedArguments.Add(parsedArgument);
        }

        arguments = parsedArguments;
        return true;
    }

    private bool TryCreateBigIntLiteralExpression(Literal literal, out HIRExpression? hirExpr)
    {
        hirExpr = null;

        var raw = literal.Raw?.Trim();
        if (string.IsNullOrWhiteSpace(raw) || !raw.EndsWith("n", StringComparison.Ordinal))
        {
            return false;
        }

        var canonical = raw[..^1].Replace("_", string.Empty, StringComparison.Ordinal);
        if (canonical.Length == 0)
        {
            return false;
        }

        var bigIntSymbol = _currentScope.FindSymbol("BigInt");
        hirExpr = new HIRCallExpression(
            new HIRVariableExpression(bigIntSymbol),
            new[] { new HIRLiteralExpression(JavascriptType.String, canonical) })
        {
            IsBigIntLiteral = true
        };
        return true;
    }

    private static bool TryGetBigIntPropertyName(Literal literal, out string? propertyName)
    {
        var raw = literal.Raw?.Trim();
        if (string.IsNullOrWhiteSpace(raw) || !raw.EndsWith("n", StringComparison.Ordinal))
        {
            propertyName = null;
            return false;
        }

        propertyName = raw[..^1].Replace("_", string.Empty, StringComparison.Ordinal);
        return propertyName.Length > 0;
    }

    private static bool TryGetNonComputedPropertyName(Node? keyNode, out string? propertyName)
    {
        switch (keyNode)
        {
            case Identifier keyId:
                propertyName = keyId.Name;
                return true;

            case StringLiteral strLit:
                propertyName = strLit.Value;
                return true;

            case NumericLiteral numLit:
                propertyName = numLit.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
                return true;

            case Literal bigIntLiteral when TryGetBigIntPropertyName(bigIntLiteral, out propertyName):
                return true;

            default:
                propertyName = null;
                return false;
        }
    }

    private static bool TryExtractRegexLiteral(Literal literal, out string pattern, out string flags)
    {
        pattern = string.Empty;
        flags = string.Empty;

        // Prefer structured data if Acornima provides it via Literal.Value (implementation detail).
        // We use reflection to avoid hard dependency on internal Acornima types.
        if (literal.Value != null)
        {
            var valueType = literal.Value.GetType();
            var patternProp = valueType.GetProperty("Pattern") ?? valueType.GetProperty("pattern");
            var flagsProp = valueType.GetProperty("Flags") ?? valueType.GetProperty("flags");
            if (patternProp != null && flagsProp != null)
            {
                var p = patternProp.GetValue(literal.Value) as string;
                var f = flagsProp.GetValue(literal.Value) as string;
                if (p != null && f != null)
                {
                    pattern = p;
                    flags = f;
                    return true;
                }
            }
        }

        // Acornima represents regex literals as Literal with Raw like "/b/g".
        var raw = literal.Raw;
        if (string.IsNullOrWhiteSpace(raw))
        {
            return false;
        }
        raw = raw.Trim();
        if (raw.Length < 2 || raw[0] != '/')
        {
            return false;
        }

        // Find the final unescaped '/'
        int lastSlash = -1;
        bool escaped = false;
        for (int i = 1; i < raw.Length; i++)
        {
            char c = raw[i];
            if (!escaped && c == '/')
            {
                lastSlash = i;
            }
            escaped = (!escaped && c == '\\');
        }

        if (lastSlash <= 0)
        {
            return false;
        }

        pattern = raw.Substring(1, lastSlash - 1);
        flags = raw.Substring(lastSlash + 1);
        return true;
    }
    
    /// <summary>
    /// Finds the child scope that corresponds to the given AST node.
    /// Returns null if no matching child scope exists.
    /// </summary>
    private Scope? FindChildScopeForAstNode(Node astNode)
    {
        // Primary: exact AST node identity match (fast path when the HIR is built from
        // the same AST instance that was used to build the SymbolTable).
        var byReference = _currentScope.Children.FirstOrDefault(child => ReferenceEquals(child.AstNode, astNode));
        if (byReference != null)
        {
            return byReference;
        }

        // Fallback: match block scopes by deterministic location-based name.
        // This makes scope resolution resilient if AST nodes are not reference-identical
        // across phases (e.g., if the AST is reparsed).
        if (astNode is BlockStatement blockStmt)
        {
            var blockName = $"Block_L{blockStmt.Location.Start.Line}C{blockStmt.Location.Start.Column}";
            return _currentScope.Children.FirstOrDefault(child => child.Kind == ScopeKind.Block && child.Name == blockName);
        }

        // Fallback for `for (let/const ...)` loop-head scopes.
        // SymbolTableBuilder creates these with AstNode = init VariableDeclaration and name `For_L{line}C{col}`.
        if (astNode is VariableDeclaration decl
            && decl.Kind is VariableDeclarationKind.Let or VariableDeclarationKind.Const
                or VariableDeclarationKind.Using or VariableDeclarationKind.AwaitUsing)
        {
            var loc = decl.Location.Start;
            var forName = $"For_L{loc.Line}C{loc.Column}";
            return _currentScope.Children.FirstOrDefault(child => child.Kind == ScopeKind.Block && child.Name == forName);
        }

        if (astNode is ArrowFunctionExpression arrow)
        {
            var arrowName = $"ArrowFunction_L{arrow.Location.Start.Line}C{arrow.Location.Start.Column + 1}";
            return _currentScope.Children.FirstOrDefault(child => child.Kind == ScopeKind.Function && child.Name == arrowName);
        }

        return null;
    }

    private ObjectLiteralShapeInfo? FindObjectLiteralShape(ObjectExpression objectExpression)
    {
        foreach (var scope in EnumerateScopes(_rootScope))
        {
            foreach (var binding in scope.Bindings.Values)
            {
                var shape = binding.ObjectLiteralShape;
                if (shape is { IsEligible: true }
                    && ReferenceEquals(shape.Literal, objectExpression))
                {
                    return shape;
                }
            }
        }

        return null;

        static IEnumerable<Scope> EnumerateScopes(Scope root)
        {
            yield return root;

            foreach (var child in root.Children)
            {
                foreach (var descendant in EnumerateScopes(child))
                {
                    yield return descendant;
                }
            }
        }
    }

    private static Scope GetCallableBodyScope(Scope scope, BlockStatement bodyBlock)
    {
        var blockName = $"Block_L{bodyBlock.Location.Start.Line}C{bodyBlock.Location.Start.Column}";
        return scope.Children.FirstOrDefault(child =>
                   child.Kind == ScopeKind.Block
                   && (ReferenceEquals(child.AstNode, bodyBlock)
                       || string.Equals(child.Name, blockName, StringComparison.Ordinal)))
               ?? scope;
    }

    private Scope? FindDescendantArrowScopeForAstNode(ArrowFunctionExpression arrow)
    {
        var arrowName = $"ArrowFunction_L{arrow.Location.Start.Line}C{arrow.Location.Start.Column + 1}";
        var root = _currentScope;
        while (root.Parent != null)
        {
            root = root.Parent;
        }

        static Scope? Search(Scope scope, ArrowFunctionExpression arrow, string arrowName)
        {
            foreach (var child in scope.Children)
            {
                if (child.Kind == ScopeKind.Function
                    && (ReferenceEquals(child.AstNode, arrow) || child.Name == arrowName))
                {
                    return child;
                }

                var nested = Search(child, arrow, arrowName);
                if (nested != null)
                {
                    return nested;
                }
            }

            return null;
        }

        return Search(root, arrow, arrowName);
    }
}
