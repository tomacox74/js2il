using Acornima.Ast;
using Jroc.Services;
using Jroc.SymbolTables;
using Jroc.Utilities;
using System;

namespace Jroc.Services.TwoPhaseCompilation;

/// <summary>
/// Discovers all callables in a module by walking the AST and symbol table.
/// This is Phase 1 step 1: identify every callable that will need declaration.
/// </summary>
/// <remarks>
/// CallableDiscovery produces a complete list of CallableIds without compiling anything.
/// The discovery is deterministic: the same AST always produces the same set of CallableIds
/// in the same order.
/// </remarks>
public sealed class CallableDiscovery
{
    private readonly SymbolTable _symbolTable;
    private readonly string _moduleName;
    private readonly List<CallableId> _discovered = new();

    public CallableDiscovery(SymbolTable symbolTable)
    {
        _symbolTable = symbolTable ?? throw new ArgumentNullException(nameof(symbolTable));
        _moduleName = symbolTable.Root.Name;
    }

    /// <summary>
    /// Discovers all callables in the module.
    /// Returns callables in a deterministic order suitable for declaration.
    /// </summary>
    public IReadOnlyList<CallableId> DiscoverAll()
    {
        _discovered.Clear();
        
        // Discover callables from the symbol table scope tree
        DiscoverFromScope(_symbolTable.Root, _moduleName);
        AssociateCallableDescriptors(_symbolTable.Root);
        
        return _discovered.AsReadOnly();
    }

    private void DiscoverFromScope(Scope scope, string currentScopeName)
    {
        foreach (var child in scope.Children)
        {
            switch (child.Kind)
            {
                case ScopeKind.Function:
                    DiscoverFunction(child, currentScopeName);
                    break;
                    
                case ScopeKind.Class:
                    DiscoverClass(child, currentScopeName);
                    break;
                    
                case ScopeKind.Block:
                    // Recurse into block scopes (may contain nested functions/classes)
                    var blockScopeName = $"{currentScopeName}/{child.Name}";
                    DiscoverFromScope(child, blockScopeName);
                    break;
            }
        }
    }

    private void DiscoverFunction(Scope functionScope, string parentScopeName)
    {
        var astNode = functionScope.AstNode;
        
        if (astNode is FunctionDeclaration funcDecl)
        {
            var funcName = (funcDecl.Id as Identifier)?.Name ?? functionScope.Name;
            // Count only regular parameters (excluding rest parameters)
            var paramCount = CountJsParameters(funcDecl.Params);
            
            var callableId = new CallableId
            {
                Kind = CallableKind.FunctionDeclaration,
                DeclaringScopeName = parentScopeName,
                Name = funcName,
                Location = functionScope.Name == funcName ? default : SourceLocation.FromNode(funcDecl),
                JsParamCount = paramCount,
                NeedsArgumentsObject = HasImplicitArgumentsBinding(functionScope),
                HasRestParameters = functionScope.HasRestParameters,
                UsesMappedArgumentsObject = ArgumentsObjectSemantics.UsesMappedArgumentsObject(functionScope),
                ArgumentsParameterNames = ArgumentsObjectSemantics.GetMappedParameterNames(functionScope),
                IncludeCalleeInArgumentsObject = HasImplicitArgumentsBinding(functionScope) && ArgumentsObjectSemantics.UsesMappedArgumentsObject(functionScope),
                HasRestrictedFunctionProperties = ArgumentsObjectSemantics.IsStrictScope(functionScope),
                Semantics = CallableSemantics.FromNode(
                    funcDecl,
                    CallableKind.FunctionDeclaration,
                    ArgumentsObjectSemantics.IsStrictScope(functionScope)),
                AstNode = funcDecl
            };
            
            _discovered.Add(callableId);
            functionScope.Callable = callableId;
            
            // Recurse into nested functions
            var functionScopeName = $"{parentScopeName}/{functionScope.Name}";
            DiscoverFromScope(functionScope, functionScopeName);
        }
        else if (astNode is FunctionExpression funcExpr)
        {
            var location = SourceLocation.FromNode(funcExpr);
            var funcName = (funcExpr.Id as Identifier)?.Name;
            // Count only regular parameters (excluding rest parameters)
            var paramCount = CountJsParameters(funcExpr.Params);
            
            var callableId = new CallableId
            {
                Kind = CallableKind.FunctionExpression,
                DeclaringScopeName = parentScopeName,
                Name = funcName, // May be null for anonymous
                Location = location,
                JsParamCount = paramCount,
                NeedsArgumentsObject = HasImplicitArgumentsBinding(functionScope),
                HasRestParameters = functionScope.HasRestParameters,
                UsesMappedArgumentsObject = ArgumentsObjectSemantics.UsesMappedArgumentsObject(functionScope),
                ArgumentsParameterNames = ArgumentsObjectSemantics.GetMappedParameterNames(functionScope),
                IncludeCalleeInArgumentsObject = HasImplicitArgumentsBinding(functionScope) && ArgumentsObjectSemantics.UsesMappedArgumentsObject(functionScope),
                HasRestrictedFunctionProperties =
                    ArgumentsObjectSemantics.IsStrictScope(functionScope),
                IsMethodDefinition = functionScope.IsMethodDefinition,
                IsAccessorDefinition = functionScope.IsAccessorDefinition,
                ObjectMethodSource = JavaScriptParser.GetObjectMethodSource(funcExpr),
                Semantics = CallableSemantics.FromNode(
                    funcExpr,
                    CallableKind.FunctionExpression,
                    ArgumentsObjectSemantics.IsStrictScope(functionScope),
                    functionScope.IsMethodDefinition),
                AstNode = funcExpr
            };
            
            _discovered.Add(callableId);
            functionScope.Callable = callableId;
            
            // Recurse into nested functions
            // IMPORTANT: scope name must match SymbolTableBuilder naming so nested DeclaringScopeName
            // values line up with Scope.GetQualifiedName() used across the pipeline.
            // SymbolTableBuilder may name anonymous function-expression scopes using an assignment target.
            var scopeName = funcName != null
                ? $"{parentScopeName}/{funcName}"
                : $"{parentScopeName}/{functionScope.Name}";
            DiscoverFromScope(functionScope, scopeName);
        }
        else if (astNode is ArrowFunctionExpression arrowExpr)
        {
            var location = SourceLocation.FromNode(arrowExpr);
            // Count only regular parameters (excluding rest parameters)
            var paramCount = CountJsParameters(arrowExpr.Params);
            
            var callableId = new CallableId
            {
                Kind = CallableKind.Arrow,
                DeclaringScopeName = parentScopeName,
                Name = null,
                Location = location,
                JsParamCount = paramCount,
                NeedsArgumentsObject = false,
                HasRestParameters = functionScope.HasRestParameters,
                UsesMappedArgumentsObject = false,
                IncludeCalleeInArgumentsObject = false,
                HasRestrictedFunctionProperties = false,
                Semantics = CallableSemantics.FromNode(
                    arrowExpr,
                    CallableKind.Arrow),
                AstNode = arrowExpr
            };
            
            _discovered.Add(callableId);
            functionScope.Callable = callableId;
            
            // Recurse into nested functions (arrows can contain nested arrows/functions)
            // IMPORTANT: scope name must match SymbolTableBuilder naming (1-based column).
            var col1Based = arrowExpr.Location.Start.Column + 1;
            var scopeName = $"{parentScopeName}/ArrowFunction_L{arrowExpr.Location.Start.Line}C{col1Based}";
            DiscoverFromScope(functionScope, scopeName);
        }
    }

    private static Expression? UnwrapClassHeritageExpression(Expression? expression)
    {
        while (expression is ParenthesizedExpression parenthesized)
        {
            expression = parenthesized.Expression;
        }

        return expression;
    }

    private void DiscoverClass(Scope classScope, string parentScopeName)
    {
        var astNode = classScope.AstNode;
        var discoveredClassMethods = new List<ClassMethodSemantics>();

        ClassBody? classBody = null;
        Node? classNodeForCctor = null;
        string className;

        if (astNode is ClassDeclaration classDecl)
        {
            classBody = classDecl.Body;
            classNodeForCctor = classDecl;
            className = (classDecl.Id as Identifier)?.Name ?? classScope.Name;
        }
        else if (astNode is ClassExpression classExpr)
        {
            classBody = classExpr.Body;
            classNodeForCctor = classExpr;
            className = (classExpr.Id as Identifier)?.Name ?? classScope.Name;
        }
        else
        {
            return;
        }

        var superClassExpression = astNode switch
        {
            ClassDeclaration cd => cd.SuperClass,
            ClassExpression ce => ce.SuperClass,
            _ => null
        };
        superClassExpression = UnwrapExpression(superClassExpression);

        if (superClassExpression is FunctionExpression superFunc
            && TryFindDescendantScopeForAstNode(classScope, superFunc, out var superFuncScope))
        {
            _discovered.Add(new CallableId
            {
                Kind = CallableKind.FunctionExpression,
                DeclaringScopeName = $"{parentScopeName}/{className}",
                Name = (superFunc.Id as Identifier)?.Name,
                Location = SourceLocation.FromNode(superFunc),
                JsParamCount = CountJsParameters(superFunc.Params),
                NeedsArgumentsObject = HasImplicitArgumentsBinding(superFuncScope),
                HasRestParameters = superFuncScope.HasRestParameters,
                UsesMappedArgumentsObject = ArgumentsObjectSemantics.UsesMappedArgumentsObject(superFuncScope),
                ArgumentsParameterNames = ArgumentsObjectSemantics.GetMappedParameterNames(superFuncScope),
                IncludeCalleeInArgumentsObject = false,
                HasRestrictedFunctionProperties = ArgumentsObjectSemantics.IsStrictScope(superFuncScope),
                Semantics = CallableSemantics.FromNode(
                    superFunc,
                    CallableKind.FunctionExpression,
                    ArgumentsObjectSemantics.IsStrictScope(superFuncScope)),
                AstNode = superFunc
            });
        }
        
        // Discover constructor
        var ctor = classBody.Body
            .OfType<MethodDefinition>()
            .FirstOrDefault(ClassElementNames.IsConstructor);
            
        if (ctor != null)
        {
            var ctorFunc = ctor.Value as FunctionExpression;
            var ctorParamCount = ctorFunc != null ? CountJsParameters(ctorFunc.Params) : 0;
            var ctorScope = FindMethodScope(classScope, ctor);
            var hasRestParams = ctorScope?.HasRestParameters ?? false;
            var ctorNeedsArgumentsObject = ctorScope != null && HasImplicitArgumentsBinding(ctorScope);
             
            var ctorId = new CallableId
            {
                Kind = CallableKind.ClassConstructor,
                DeclaringScopeName = parentScopeName,
                Name = className,
                Location = SourceLocation.FromNode(astNode!),
                JsParamCount = ctorParamCount,
                NeedsArgumentsObject = ctorNeedsArgumentsObject,
                HasRestParameters = hasRestParams,
                UsesMappedArgumentsObject = ctorScope != null && ArgumentsObjectSemantics.UsesMappedArgumentsObject(ctorScope),
                ArgumentsParameterNames = ctorScope != null ? ArgumentsObjectSemantics.GetMappedParameterNames(ctorScope) : Array.Empty<string>(),
                IncludeCalleeInArgumentsObject = ctorNeedsArgumentsObject && ctorScope != null && ArgumentsObjectSemantics.UsesMappedArgumentsObject(ctorScope),
                HasRestrictedFunctionProperties = false,
                Semantics = CallableSemantics.FromNode(
                    ctor,
                    CallableKind.ClassConstructor),
                AstNode = ctor
            };
            
            _discovered.Add(ctorId);
            if (ctorScope != null)
            {
                ctorScope.Callable = ctorId;
            }
        }
        else
        {
            // Default constructor (no parameters, no rest)
            var ctorId = new CallableId
            {
                Kind = CallableKind.ClassConstructor,
                DeclaringScopeName = parentScopeName,
                Name = className,
                Location = SourceLocation.FromNode(astNode!),
                JsParamCount = 0,
                NeedsArgumentsObject = false,
                HasRestParameters = false,
                UsesMappedArgumentsObject = false,
                IncludeCalleeInArgumentsObject = false,
                HasRestrictedFunctionProperties = false,
                Semantics = CallableSemantics.FromNode(
                    classBody,
                    CallableKind.ClassConstructor),
                // For synthetic callables we still want a stable AST node for indexing,
                // but it must be unique per callable (CallableRegistry indexes Node -> CallableId).
                // Use ClassBody for the default ctor; use ClassDeclaration for .cctor.
                AstNode = classBody
            };
            
            _discovered.Add(ctorId);
        }
        
        // Check if the class has static fields with initializers -> needs a .cctor
        bool hasStaticClassEvaluation = classBody.Body.Any(element =>
            element is StaticBlock
            || element is PropertyDefinition propertyDefinition && propertyDefinition.Static && (propertyDefinition.Value != null || propertyDefinition.Computed)
            || element is MethodDefinition methodDefinition && methodDefinition.Static && methodDefinition.Computed);
        if (hasStaticClassEvaluation)
        {
            var cctorId = new CallableId
            {
                Kind = CallableKind.ClassStaticInitializer,
                DeclaringScopeName = parentScopeName,
                Name = className,
                Location = SourceLocation.FromNode(astNode!),
                JsParamCount = 0,
                NeedsArgumentsObject = false,
                HasRestParameters = false,
                UsesMappedArgumentsObject = false,
                IncludeCalleeInArgumentsObject = false,
                HasRestrictedFunctionProperties = false,
                Semantics = CallableSemantics.FromNode(
                    classNodeForCctor,
                    CallableKind.ClassStaticInitializer),
                AstNode = classNodeForCctor!
            };
            _discovered.Add(cctorId);
        }
        
        // Discover methods
        foreach (var member in classBody.Body.OfType<MethodDefinition>())
        {
            if (ClassElementNames.IsConstructor(member))
            {
                continue;
            }

            string? methodName = null;
            var hasResolvedMethodName = ClassElementNames.TryGetPropertyName(member.Key, member.Computed, out methodName);

            if (member.Computed && !hasResolvedMethodName)
            {
                if (member.Value is FunctionExpression computedFunc)
                {
                    var methodLocation = SourceLocation.FromNode(computedFunc);
                    var computedMethodParamCount = CountJsParameters(computedFunc.Params);
                    var dynamicMethodScope = FindMethodScope(classScope, member);
                    var dynamicMethodHasRestParams = dynamicMethodScope?.HasRestParameters ?? false;
                    var dynamicMethodNeedsArgumentsObject = dynamicMethodScope != null && HasImplicitArgumentsBinding(dynamicMethodScope);

                    _discovered.Add(new CallableId
                    {
                        Kind = CallableKind.FunctionExpression,
                        DeclaringScopeName = $"{parentScopeName}/{className}",
                        Name = (computedFunc.Id as Identifier)?.Name,
                        Location = methodLocation,
                        JsParamCount = computedMethodParamCount,
                        NeedsArgumentsObject = dynamicMethodNeedsArgumentsObject,
                        HasRestParameters = dynamicMethodHasRestParams,
                        UsesMappedArgumentsObject = dynamicMethodScope != null && ArgumentsObjectSemantics.UsesMappedArgumentsObject(dynamicMethodScope),
                        ArgumentsParameterNames = dynamicMethodScope != null ? ArgumentsObjectSemantics.GetMappedParameterNames(dynamicMethodScope) : Array.Empty<string>(),
                        IncludeCalleeInArgumentsObject = dynamicMethodNeedsArgumentsObject && dynamicMethodScope != null && ArgumentsObjectSemantics.UsesMappedArgumentsObject(dynamicMethodScope),
                        HasRestrictedFunctionProperties =
                            dynamicMethodScope != null
                            && ArgumentsObjectSemantics.IsStrictScope(dynamicMethodScope),
                        IsMethodDefinition = true,
                        IsAccessorDefinition = member.Kind is PropertyKind.Get or PropertyKind.Set,
                        Semantics = CallableSemantics.FromNode(
                            computedFunc,
                            CallableKind.FunctionExpression,
                            dynamicMethodScope != null
                            && ArgumentsObjectSemantics.IsStrictScope(dynamicMethodScope),
                            isMethodDefinition: true),
                        AstNode = computedFunc
                    });
                }

                continue;
            }

            if (!hasResolvedMethodName || methodName == null)
            {
                continue;
            }

            // Count only regular parameters (excluding rest parameters)
            var methodParamCount = (member.Value as FunctionExpression)?.Params.Count ?? 0;
            if (member.Value is FunctionExpression mfe)
            {
                methodParamCount = CountJsParameters(mfe.Params);
            }
            var location = SourceLocation.FromNode(member);

            // Distinguish methods vs accessors so CallableId keys remain unique.
            // Acornima models class members as MethodDefinition with a Kind (PropertyKind).
            // We keep CLR method naming concerns in the emitters; here we just classify callables.
            CallableKind kind;
            var memberKind = member.Kind;
            if (memberKind == PropertyKind.Get)
            {
                kind = member.Static ? CallableKind.ClassStaticGetter : CallableKind.ClassGetter;
            }
            else if (memberKind == PropertyKind.Set)
            {
                kind = member.Static ? CallableKind.ClassStaticSetter : CallableKind.ClassSetter;
            }
            else
            {
                kind = member.Static ? CallableKind.ClassStaticMethod : CallableKind.ClassMethod;
            }

            var effectiveMethodName = member.Key is PrivateIdentifier
                ? member.Kind switch
                {
                    PropertyKind.Get => ClassElementNames.ManglePrivateAccessorMethodName("get", methodName),
                    PropertyKind.Set => ClassElementNames.ManglePrivateAccessorMethodName("set", methodName),
                    _ => ClassElementNames.ManglePrivateMethodName(methodName)
                }
                : methodName;

            var callableName = kind switch
            {
                CallableKind.ClassGetter or CallableKind.ClassStaticGetter => JavaScriptCallableNaming.MakeClassAccessorCallableName(className, "get", effectiveMethodName),
                CallableKind.ClassSetter or CallableKind.ClassStaticSetter => JavaScriptCallableNaming.MakeClassAccessorCallableName(className, "set", effectiveMethodName),
                _ => JavaScriptCallableNaming.MakeClassMethodCallableName(className, effectiveMethodName)
            };
            
            var methodScope = FindMethodScope(classScope, member);
            var methodHasRestParams = methodScope?.HasRestParameters ?? false;
            var methodNeedsArgumentsObject = methodScope != null && HasImplicitArgumentsBinding(methodScope);
             
            var methodId = new CallableId
            {
                Kind = kind,
                DeclaringScopeName = parentScopeName,
                Name = callableName,
                Location = location,
                JsParamCount = methodParamCount,
                NeedsArgumentsObject = methodNeedsArgumentsObject,
                HasRestParameters = methodHasRestParams,
                UsesMappedArgumentsObject = methodScope != null && ArgumentsObjectSemantics.UsesMappedArgumentsObject(methodScope),
                ArgumentsParameterNames = methodScope != null ? ArgumentsObjectSemantics.GetMappedParameterNames(methodScope) : Array.Empty<string>(),
                IncludeCalleeInArgumentsObject = methodNeedsArgumentsObject && methodScope != null && ArgumentsObjectSemantics.UsesMappedArgumentsObject(methodScope),
                HasRestrictedFunctionProperties = true,
                Semantics = CallableSemantics.FromNode(
                    member,
                    kind,
                    hasRestrictedFunctionProperties: true,
                    isMethodDefinition: true),
                AstNode = member
            };
            
            _discovered.Add(methodId);
            if (methodScope != null)
            {
                methodScope.Callable = methodId;
            }
            discoveredClassMethods.Add(new ClassMethodSemantics(
                effectiveMethodName,
                methodId,
                member.Static,
                member.Key is PrivateIdentifier));
        }

        var constructor = _discovered.Last(callable =>
            callable.Kind == CallableKind.ClassConstructor
            && string.Equals(callable.DeclaringScopeName, parentScopeName, StringComparison.Ordinal)
            && string.Equals(callable.Name, className, StringComparison.Ordinal));
        var (baseClassRegistryName, baseIntrinsicName) =
            ResolveBaseClassSemantics(classScope, superClassExpression);
        classScope.ClassSemantics = new ClassSemantics(
            className,
            $"{classScope.DotNetNamespace ?? "Classes"}.{classScope.DotNetTypeName ?? classScope.Name}",
            astNode is ClassExpression,
            superClassExpression != null,
            constructor,
            discoveredClassMethods,
            baseClassRegistryName,
            baseIntrinsicName,
            ClassRequiresParentScopes(classScope),
            astNode is ClassDeclaration { Decorators.Count: > 0 }
                or ClassExpression { Decorators.Count: > 0 },
            classBody.Body.Any(element => element is MethodDefinition { Decorators.Count: > 0 }
                or PropertyDefinition { Decorators.Count: > 0 }));
        
        // Recurse into class scope for any nested callables in method bodies
        // (e.g., arrows defined inside methods)
        var classScopeName = $"{parentScopeName}/{className}";
        var methodFunctionNodes = classBody.Body
            .OfType<MethodDefinition>()
            .Select(member => member.Value)
            .OfType<FunctionExpression>()
            .ToHashSet(ReferenceEqualityComparer.Instance);

        foreach (var child in classScope.Children)
        {
            if (child.Kind == ScopeKind.Class)
            {
                DiscoverClass(child, classScopeName);
                continue;
            }

            if (child.Kind == ScopeKind.Block)
            {
                DiscoverFromScope(child, $"{classScopeName}/{child.Name}");
                continue;
            }

            if (child.Kind == ScopeKind.Function
                && child.AstNode is FunctionExpression or ArrowFunctionExpression)
            {
                if (child.AstNode is not FunctionExpression childFunction
                    || !methodFunctionNodes.Contains(childFunction))
                {
                    DiscoverFunction(child, classScopeName);
                    continue;
                }

                // This is a method body scope - check for nested callables
                // IMPORTANT: include the method scope name so nested callables end up with a
                // DeclaringScopeName that matches Scope.GetQualifiedName() (e.g. "C/m" or "C/constructor").
                var methodScopeName = $"{classScopeName}/{child.Name}";
                DiscoverFromScope(child, methodScopeName);
            }
        }
    }

    /// <summary>
    /// Gets statistics about the discovered callables.
    /// </summary>
    public DiscoveryStats GetStats()
    {
        return new DiscoveryStats
        {
            TotalCallables = _discovered.Count,
            FunctionDeclarations = _discovered.Count(c => c.Kind == CallableKind.FunctionDeclaration),
            FunctionExpressions = _discovered.Count(c => c.Kind == CallableKind.FunctionExpression),
            ArrowFunctions = _discovered.Count(c => c.Kind == CallableKind.Arrow),
            ClassConstructors = _discovered.Count(c => c.Kind == CallableKind.ClassConstructor),
            ClassMethods = _discovered.Count(c => c.Kind == CallableKind.ClassMethod),
            ClassStaticMethods = _discovered.Count(c => c.Kind == CallableKind.ClassStaticMethod),
            ClassStaticInitializers = _discovered.Count(c => c.Kind == CallableKind.ClassStaticInitializer)
        };
    }
    
    /// <summary>
    /// Finds the scope for a class method definition.
    /// </summary>
    private Scope? FindMethodScope(Scope classScope, MethodDefinition methodDef)
    {
        foreach (var child in classScope.Children)
        {
            if (child.Kind == ScopeKind.Function && 
                child.AstNode != null && 
                ReferenceEquals(child.AstNode, methodDef.Value))
            {
                return child;
            }
        }
        return null;
    }

    private static bool TryFindDescendantScopeForAstNode(Scope scope, Node astNode, out Scope found)
    {
        foreach (var child in scope.Children)
        {
            if (ReferenceEquals(child.AstNode, astNode))
            {
                found = child;
                return true;
            }

            if (TryFindDescendantScopeForAstNode(child, astNode, out found))
            {
                return true;
            }
        }

        found = null!;
        return false;
    }

    private static bool HasImplicitArgumentsBinding(Scope functionScope)
    {
        return functionScope.Bindings.TryGetValue("arguments", out var binding)
            && binding.Kind == BindingKind.Var
            && ReferenceEquals(binding.DeclarationNode, functionScope.AstNode);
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
    
    /// <summary>
    /// Counts the number of JavaScript parameters (excluding rest parameters).
    /// Rest parameters don't become IL parameters; they're collected from the runtime arguments array.
    /// </summary>
    private static int CountJsParameters(NodeList<Node> parameters)
    {
        int count = 0;
        foreach (var param in parameters)
        {
            // Rest parameters (e.g., ...args) are not counted as IL parameters
            if (param is not RestElement)
            {
                count++;
            }
        }
        return count;
    }

    private (string? RegistryClassName, string? IntrinsicName) ResolveBaseClassSemantics(
        Scope classScope,
        Expression? superClassExpression)
    {
        if (UnwrapExpression(superClassExpression) is not Identifier identifier)
        {
            return (null, null);
        }

        if (string.Equals(identifier.Name, "Array", StringComparison.Ordinal)
            || string.Equals(identifier.Name, "Promise", StringComparison.Ordinal))
        {
            return (null, identifier.Name);
        }

        var binding = classScope.FindSymbol(identifier.Name).BindingInfo;
        var baseScope = FindScopeForClassBinding(_symbolTable.Root, binding);
        return baseScope == null
            ? (null, null)
            : ($"{baseScope.DotNetNamespace ?? "Classes"}.{baseScope.DotNetTypeName ?? baseScope.Name}", null);
    }

    private static bool ClassRequiresParentScopes(Scope classScope)
        => classScope.ReferencesParentScopeVariables
           || classScope.HasDescendantCallableReferencingParentScopeVariables;

    private static Scope? FindScopeForClassBinding(
        Scope scope,
        BindingInfo binding)
    {
        if (scope.Kind == ScopeKind.Class
            && (ReferenceEquals(scope.AstNode, binding.DeclarationNode)
                || binding.DeclarationNode is VariableDeclarator
                {
                    Init: { } initializer
                }
                && ReferenceEquals(scope.AstNode, initializer)))
        {
            return scope;
        }

        foreach (var child in scope.Children)
        {
            if (FindScopeForClassBinding(child, binding) is { } found)
            {
                return found;
            }
        }

        return null;
    }

    private void AssociateCallableDescriptors(Scope scope)
    {
        foreach (var binding in scope.Bindings.Values)
        {
            binding.Callable ??= _discovered.FirstOrDefault(callable =>
                ReferenceEquals(callable.AstNode, binding.DeclarationNode)
                || binding.DeclarationNode is VariableDeclarator
                {
                    Init: { } initializer
                }
                && ReferenceEquals(callable.AstNode, initializer));
            binding.ClassScope ??= FindScopeForClassBinding(
                _symbolTable.Root,
                binding);
        }

        foreach (var child in scope.Children)
        {
            AssociateCallableDescriptors(child);
        }
    }
}

/// <summary>
/// Statistics about discovered callables.
/// </summary>
public record struct DiscoveryStats
{
    public int TotalCallables { get; init; }
    public int FunctionDeclarations { get; init; }
    public int FunctionExpressions { get; init; }
    public int ArrowFunctions { get; init; }
    public int ClassConstructors { get; init; }
    public int ClassMethods { get; init; }
    public int ClassStaticMethods { get; init; }
    public int ClassStaticInitializers { get; init; }
}
