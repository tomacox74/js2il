using Acornima.Ast;
using Jroc.HIR;
using Jroc.SymbolTables;
using Jroc.IR;
using Jroc.IL;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using Jroc.Utilities.Ecma335;
using Jroc.Services;
using Jroc.Services.TwoPhaseCompilation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ScopesCallableKind = Jroc.Services.ScopesAbi.CallableKind;
using Jroc.Utilities;

namespace Jroc;

sealed record MethodParameterDescriptor
{
    public MethodParameterDescriptor(string name, Type parameterType)
    {
        Name = name;
        ParameterType = parameterType;
    }

    public MethodParameterDescriptor(string name, EntityHandle parameterTypeHandle)
    {
        Name = name;
        ParameterType = typeof(object);
        ParameterTypeHandle = parameterTypeHandle;
    }

    public string Name { get; init; }
    public Type ParameterType { get; init; }
    public EntityHandle ParameterTypeHandle { get; init; }
}

sealed record MethodDescriptor
{
    public MethodDescriptor(string name, TypeBuilder typeBuilder, IReadOnlyList<MethodParameterDescriptor> parameters)
    {
        Name = name;
        TypeBuilder = typeBuilder;
        Parameters = parameters;
    }

    public string Name { get; init; }
    public TypeBuilder TypeBuilder { get; init; }
    public TypeDefinitionHandle ClassOwnerType { get; set; }
    public IReadOnlyList<MethodParameterDescriptor> Parameters { get; set; }

    /// <summary>
    ///  Default is to return an object
    /// </summary>
    public bool ReturnsVoid { get; set; } = false;

    /// <summary>
    /// CLR return type for the emitted method signature when <see cref="ReturnsVoid"/> is false.
    /// Defaults to <see cref="object"/> (JavaScript value).
    /// </summary>
    public Type ReturnClrType { get; set; } = typeof(object);

    /// <summary>
    /// Optional metadata handle for a non-BCL reference return type (e.g., a user-defined JS class TypeDef).
    /// When set, IL signature emission uses this handle instead of <see cref="ReturnClrType"/>.
    /// </summary>
    public EntityHandle ReturnTypeHandle { get; set; } = default;

    /// <summary>
    /// Only class instance methods are not static currently, so we default to static.
    /// </summary>
    public bool IsStatic {get; set; } = true;

    /// <summary>
    /// Whether the method has a scopes array as its first IL argument.
    /// User-defined functions have this (arg0 = scopes, arg1+ = JS params).
    /// Module Main methods don't have this (arg0+ = module wrapper params).
    /// </summary>
    public bool HasScopesParameter { get; set; } = true;

    public Jroc.Runtime.CallableScopeAbiKind ScopeAbiKind { get; set; } = Jroc.Runtime.CallableScopeAbiKind.ScopeArray;

    public EntityHandle SingleScopeTypeHandle { get; set; } = default;

    public bool EmitCallableScopeAbiAttribute { get; set; }

    /// <summary>
    /// Whether the method has a new.target parameter.
    /// User-defined functions have this (follows scopes parameter).
    /// For static functions: newTarget is arg1 (after scopes at arg0).
    /// For instance methods: newTarget is arg2 (after this at arg0, scopes at arg1).
    /// </summary>
    public bool HasNewTargetParameter { get; set; } = true;

    public bool HasInvocationContextParameter { get; set; }

    public JavaScriptRuntime.InvocationContextRequirements
        InvocationRequirements { get; set; }

    /// <summary>
    /// For instance methods that access parent scopes, this is the field handle to the _scopes field.
    /// When set, IL emission loads scopes via: ldarg.0 (this), ldfld ScopesFieldHandle
    /// </summary>
    public FieldDefinitionHandle? ScopesFieldHandle { get; set; }

    /// <summary>
    /// True if this method is a class constructor (.ctor).
    /// When true, the IL emitter will prepend a base System.Object::.ctor() call.
    /// </summary>
    public bool IsConstructor { get; set; } = false;

    /// <summary>
    /// True if this constructor belongs to a derived class (i.e., the class has an extends clause).
    /// CLR storage initialization is separate from the JavaScript <c>super(...)</c> call.
    /// </summary>
    public bool IsDerivedConstructor { get; set; } = false;

    public MethodDefinitionHandle StorageConstructor { get; set; }
}

/// <summary>
/// Per method compiling from JS to IL
/// </summary>
/// <remarks>
/// AST -> HIR -> LIR -> IL
/// </remarks>
internal sealed class JsMethodCompiler
{
    private readonly IServiceProvider _serviceProvider;
    private readonly MetadataBuilder _metadataBuilder;
    private readonly TypeReferenceRegistry _typeReferenceRegistry;
    private readonly MemberReferenceRegistry _memberReferenceRegistry;
    private readonly BaseClassLibraryReferences _bclReferences;
    private readonly Services.VariableBindings.ScopeMetadataRegistry _scopeMetadataRegistry;
    private readonly FunctionTypeMetadataRegistry _functionTypeMetadataRegistry;
    private readonly AnonymousCallableTypeMetadataRegistry _anonymousCallableTypeMetadataRegistry;
    private readonly Services.NestedTypeRelationshipRegistry _nestedTypeRelationshipRegistry;
    private readonly Services.ModuleTypeMetadataRegistry _moduleTypeRegistry;
    private readonly JavaScriptRuntime.IRuntimeIntrinsicCatalog _runtimeIntrinsicCatalog;
    private readonly ILogger<JsMethodCompiler> _diagnosticLogger;
    private readonly bool _diagnosticsEnabled;
    private readonly bool _captureScriptCompletion;
    private readonly CompilationCoverageCollector? _coverage;

    public JsMethodCompiler(
        MetadataBuilder metadataBuilder,
        TypeReferenceRegistry typeReferenceRegistry,
        MemberReferenceRegistry memberReferenceRegistry,
        BaseClassLibraryReferences bclReferences,
        Services.VariableBindings.ScopeMetadataRegistry scopeMetadataRegistry,
        FunctionTypeMetadataRegistry functionTypeMetadataRegistry,
        AnonymousCallableTypeMetadataRegistry anonymousCallableTypeMetadataRegistry,
        Services.NestedTypeRelationshipRegistry nestedTypeRelationshipRegistry,
        Services.ModuleTypeMetadataRegistry moduleTypeRegistry,
        JavaScriptRuntime.IRuntimeIntrinsicCatalog runtimeIntrinsicCatalog,
        CompilerOptions options,
        ILogger<JsMethodCompiler> diagnosticLogger,
        IServiceProvider serviceProvider)
    {
        _metadataBuilder = metadataBuilder;
        _typeReferenceRegistry = typeReferenceRegistry;
        _memberReferenceRegistry = memberReferenceRegistry;
        _bclReferences = bclReferences;
        _scopeMetadataRegistry = scopeMetadataRegistry;
        _functionTypeMetadataRegistry = functionTypeMetadataRegistry;
        _anonymousCallableTypeMetadataRegistry = anonymousCallableTypeMetadataRegistry;
        _nestedTypeRelationshipRegistry = nestedTypeRelationshipRegistry;
        _moduleTypeRegistry = moduleTypeRegistry;
        _runtimeIntrinsicCatalog = runtimeIntrinsicCatalog;
        _diagnosticsEnabled = options.DiagnosticsEnabled;
        _captureScriptCompletion = options.CaptureScriptCompletion;
        _coverage = options.CollectCompilationCoverage
            ? serviceProvider.GetRequiredService<CompilationCoverageCollector>()
            : null;
        _diagnosticLogger = diagnosticLogger;
        _serviceProvider = serviceProvider;
    }

    /// <summary>
    /// Creates a new LIRToILCompiler instance for compiling a single method.
    /// </summary>
    private LIRToILCompiler CreateILCompiler()
    {
        return new LIRToILCompiler(_metadataBuilder, _typeReferenceRegistry, _memberReferenceRegistry, _bclReferences, _scopeMetadataRegistry, _serviceProvider);
    }

    private static Type GetStableParameterClrTypeOrObject(Scope scope, int jsParameterIndex)
    {
        return scope.StableParameterClrTypes.TryGetValue(jsParameterIndex, out var clrType)
        && (clrType == typeof(double)
            || clrType == typeof(bool)
            || clrType == typeof(string)
            || clrType == typeof(JavaScriptRuntime.Array))
        ? clrType
        : typeof(object);
    }

    #region Public API - Entry Points

    public CompiledCallableBody CompileClassConstructorBodyTwoPhase(
        CallableId callable,
        MethodDefinitionHandle expectedMethodDef,
        MethodBodyStreamEncoder methodBodyStreamEncoder,
        SymbolTable symbolTable,
        Scope classScope,
        Node classNode,
        Node? ctorNodeOverride,
        bool needsScopes)
    {
        if (expectedMethodDef.IsNil) throw new ArgumentException("Expected MethodDef cannot be nil.", nameof(expectedMethodDef));

        var (classBody, superClass) = classNode switch
        {
            ClassDeclaration classDecl => (classDecl.Body, classDecl.SuperClass),
            ClassExpression classExpr => (classExpr.Body, classExpr.SuperClass),
            _ => throw new InvalidOperationException($"Unsupported class node type: {classNode.Type}")
        };

        // Prefer IR pipeline (AST -> HIR -> LIR -> IL). HIRBuilder injects:
        // - this._scopes = scopes (when needsScopes)
        // - instance field initializers
        // LIRToILCompiler injects:
        // - base System.Object::.ctor() call for constructors
        Node ctorNode;
        Scope ctorScope;
        if (ctorNodeOverride is Acornima.Ast.MethodDefinition ctorMethodDef && ctorMethodDef.Value is FunctionExpression ctorFunc)
        {
            ctorNode = ctorMethodDef;
            ctorScope = symbolTable.FindScopeByAstNode(ctorFunc)
                ?? symbolTable.FindScopeByAstNode(ctorMethodDef)
                ?? classScope;
        }
        else
        {
            ctorNode = classBody;
            ctorScope = classScope;
        }

        var irBody = TryCompileCallableBody(
            callable: callable,
            expectedMethodDef: expectedMethodDef,
            ilMethodName: ".ctor",
            node: ctorNode,
            scope: ctorScope,
            methodBodyStreamEncoder: methodBodyStreamEncoder,
            isInstanceMethod: true,
            hasScopesParameter: needsScopes,
            scopesFieldHandle: null,
            returnsVoid: true,
            callableKindOverride: ScopesCallableKind.Constructor,
            isDerivedConstructor: superClass != null);

        if (irBody != null)
        {
            return irBody;
        }

        var lastFailure = IR.IRPipelineMetrics.GetLastFailure();
        var extra = string.IsNullOrWhiteSpace(lastFailure) ? string.Empty : $"\nIR failure: {lastFailure}";
        throw new NotSupportedException(
            $"IR pipeline could not compile class constructor body for callable '{callable}' (node={ctorNode.Type}, scope='{ctorScope.GetQualifiedName()}').{extra}");
    }

    public CompiledCallableBody CompileClassStaticInitializerBodyTwoPhase(
        CallableId callable,
        MethodDefinitionHandle expectedMethodDef,
        MethodBodyStreamEncoder methodBodyStreamEncoder,
        Scope classScope,
        Node classNode)
    {
        if (expectedMethodDef.IsNil) throw new ArgumentException("Expected MethodDef cannot be nil.", nameof(expectedMethodDef));

        var irBody = TryCompileCallableBody(
            callable: callable,
            expectedMethodDef: expectedMethodDef,
            ilMethodName: ".cctor",
            node: classNode,
            scope: classScope,
            methodBodyStreamEncoder: methodBodyStreamEncoder,
            isInstanceMethod: false,
            hasScopesParameter: false,
            scopesFieldHandle: null,
            returnsVoid: true,
            callableKindOverride: ScopesCallableKind.ClassStaticInitializer,
            emitCallableScopeAbiAttribute: false);

        if (irBody != null)
        {
            return irBody;
        }

        var lastFailure = IR.IRPipelineMetrics.GetLastFailure();
        var extra = string.IsNullOrWhiteSpace(lastFailure) ? string.Empty : $"\nIR failure: {lastFailure}";
        throw new NotSupportedException(
            $"IR pipeline could not compile class static initializer body for callable '{callable}' (node={classNode.Type}, scope='{classScope.GetQualifiedName()}').{extra}");
    }

    public CompiledCallableBody CompileClassMethodBodyTwoPhase(
        CallableId callable,
        MethodDefinitionHandle expectedMethodDef,
        MethodBodyStreamEncoder methodBodyStreamEncoder,
        ClassRegistry classRegistry,
        SymbolTable symbolTable,
        Scope classScope,
        Acornima.Ast.MethodDefinition methodDef,
        string clrMethodName,
        bool hasScopes)
    {
        if (expectedMethodDef.IsNil) throw new ArgumentException("Expected MethodDef cannot be nil.", nameof(expectedMethodDef));

        var className = ScopeNaming.GetRegistryClassName(classScope);
        var funcExpr = methodDef.Value as FunctionExpression;
        var methodScope = funcExpr != null ? symbolTable.FindScopeByAstNode(funcExpr) : null;
        // Some symbol table shapes attach the scope to the MethodDefinition rather than the FunctionExpression.
        methodScope ??= symbolTable.FindScopeByAstNode(methodDef);

        // Last-resort fallback: locate the method's function scope by name under the class scope.
        if (methodScope == null && methodDef.Key is Identifier methodNameIdent)
        {
            methodScope = classScope.Children.FirstOrDefault(s =>
                s.Kind == ScopeKind.Function
                && string.Equals(s.Name, methodNameIdent.Name, StringComparison.Ordinal));
        }

        methodScope ??= classScope;

        // Resumable class methods (async/generator) require the standard jroc calling convention
        // (leading scopes array) for state machine emission.
        bool isAsyncMethod = methodScope?.IsAsync == true || funcExpr?.Async == true;
        bool isGeneratorMethod = methodScope?.IsGenerator == true || funcExpr?.Generator == true;
        var hasScopesParameter = isAsyncMethod
            || isGeneratorMethod
            || (methodDef.Static
                && methodScope != null
                && (methodScope.ReferencesParentScopeVariables
                    || methodScope.HasDescendantCallableReferencingParentScopeVariables
                    || methodScope.Children.Any(child => child.Kind is ScopeKind.Function or ScopeKind.Class)));

        FieldDefinitionHandle? scopesFieldHandle = null;
        if (!methodDef.Static && hasScopes)
        {
            if (!classRegistry.TryGetPrivateField(className, "_scopes", out var scopesField))
            {
                throw new InvalidOperationException($"Class '{className}' expected to have a _scopes field but none was registered.");
            }
            scopesFieldHandle = scopesField;
        }

        var callableKindOverride = methodDef.Static ? ScopesCallableKind.ClassStaticMethod : ScopesCallableKind.ClassMethod;
        var irBody = TryCompileCallableBody(
            callable: callable,
            expectedMethodDef: expectedMethodDef,
            ilMethodName: clrMethodName,
            node: methodDef,
            scope: methodScope!,
            methodBodyStreamEncoder: methodBodyStreamEncoder,
            isInstanceMethod: !methodDef.Static,
            hasScopesParameter: hasScopesParameter,
            scopesFieldHandle: scopesFieldHandle,
            returnsVoid: false,
            callableKindOverride: callableKindOverride);

        if (irBody != null)
        {
            return irBody;
        }

        var lastFailure = IR.IRPipelineMetrics.GetLastFailure();
        var extra = string.IsNullOrWhiteSpace(lastFailure) ? string.Empty : $"\nIR failure: {lastFailure}";
        throw new NotSupportedException(
            $"IR pipeline could not compile class method body for callable '{callable}' (node={methodDef.Type}, scope='{methodScope!.GetQualifiedName()}').{extra}");
    }

    /// <summary>
    /// Two-phase API: attempt to compile a callable body to IL without emitting a MethodDef row.
    /// Phase 1 must preallocate <paramref name="expectedMethodDef"/>.
    /// </summary>
    public CompiledCallableBody? TryCompileCallableBody(
        CallableId callable,
        MethodDefinitionHandle expectedMethodDef,
        string ilMethodName,
        Node node,
        Scope scope,
        MethodBodyStreamEncoder methodBodyStreamEncoder,
        bool isInstanceMethod,
        bool hasScopesParameter,
        FieldDefinitionHandle? scopesFieldHandle,
        bool returnsVoid = false,
        ScopesCallableKind? callableKindOverride = null,
        bool isDerivedConstructor = false,
        Jroc.Runtime.CallableScopeAbiKind? scopeAbiKind = null,
        string? singleScopeScopeName = null,
        bool emitCallableScopeAbiAttribute = true)
    {
        // Extract params/body from supported node shapes
        NodeList<Node>? functionParams = null;
        Node bodyNode = node;

        if (node is FunctionDeclaration funcDecl)
        {
            functionParams = funcDecl.Params;
            bodyNode = node;
        }
        else if (node is FunctionExpression funcExpr)
        {
            functionParams = funcExpr.Params;
            bodyNode = node;
        }
        else if (node is ArrowFunctionExpression arrowExpr)
        {
            functionParams = arrowExpr.Params;
            bodyNode = arrowExpr;
        }
        else if (node is Acornima.Ast.MethodDefinition classMethDef && classMethDef.Value is FunctionExpression methodFuncExpr)
        {
            functionParams = methodFuncExpr.Params;
            bodyNode = classMethDef; // HIRBuilder handles MethodDefinition
        }

        // IR pipeline supports identifier params, simple defaults, destructuring patterns, and rest parameters.
        if (functionParams.HasValue && !ParamsSupportedForIR(functionParams.Value))
        {
            return null;
        }

        var inferredKind = ScopesCallableKind.Function;
        if (isInstanceMethod)
        {
            inferredKind = hasScopesParameter ? ScopesCallableKind.Constructor : ScopesCallableKind.ClassMethod;
        }

        var callableKind = callableKindOverride ?? inferredKind;

        var inferredScopeAbi = scopeAbiKind.HasValue
            ? (kind: scopeAbiKind.Value, singleScopeScopeName)
            : ComputeCallableScopeAbi(scope, node, callableKind, hasScopesParameter);
        var effectiveScopeAbiKind = inferredScopeAbi.kind;
        singleScopeScopeName = inferredScopeAbi.singleScopeScopeName;

        if (effectiveScopeAbiKind == Jroc.Runtime.CallableScopeAbiKind.SingleScope && !hasScopesParameter)
        {
            throw new InvalidOperationException("SingleScope ABI requires an explicit scope parameter.");
        }

        if (!TryLowerASTToLIR(bodyNode, scope, callableKind, hasScopesParameter, out var lirMethod, callableId: callable, isDerivedConstructor: isDerivedConstructor))
        {
            return null;
        }

        EntityHandle singleScopeTypeHandle = default;
        if (effectiveScopeAbiKind == Jroc.Runtime.CallableScopeAbiKind.SingleScope)
        {
            if (string.IsNullOrWhiteSpace(singleScopeScopeName))
            {
                throw new InvalidOperationException($"Callable '{callable.DisplayName}' is SingleScope but no scope name was provided.");
            }

            singleScopeTypeHandle = _scopeMetadataRegistry.GetScopeTypeHandle(singleScopeScopeName);
        }

        var parameters = new List<MethodParameterDescriptor>();
        if (hasScopesParameter)
        {
            parameters.Add(effectiveScopeAbiKind == Jroc.Runtime.CallableScopeAbiKind.SingleScope
                ? new MethodParameterDescriptor("scope", singleScopeTypeHandle)
                : new MethodParameterDescriptor("scopes", typeof(object[])));
        }

        // Add hidden new.target parameter for function-style ABIs.
        // This includes regular functions and resumable class methods (async/generator),
        // including static class methods that are lowered through the standard scopes/newTarget
        // calling convention for state-machine emission.
        var hasNewTargetParameter = callableKind == ScopesCallableKind.Function 
            || (hasScopesParameter && (callableKind == ScopesCallableKind.ClassMethod
                || callableKind == ScopesCallableKind.ClassStaticMethod));
        if (hasNewTargetParameter)
        {
            parameters.Add(new MethodParameterDescriptor("newTarget", typeof(object)));
        }

        var generatedFunctionObjectRegistry =
            _serviceProvider.GetService<GeneratedFunctionObjectRegistry>();
        var generatedPlan =
            generatedFunctionObjectRegistry != null
            && generatedFunctionObjectRegistry.TryGetPlan(
                callable,
                out var plannedFunctionObject)
                ? plannedFunctionObject
                : null;
        var hasInvocationContextParameter =
            generatedPlan?.HasExplicitInvocationContextParameter == true;
        if (hasInvocationContextParameter)
        {
            parameters.Add(new MethodParameterDescriptor(
                "invocationContext",
                typeof(JavaScriptRuntime.GeneratedInvocationContext)));
        }

        for (var i = 0; i < lirMethod!.Parameters.Count; i++)
        {
            parameters.Add(new MethodParameterDescriptor(
                lirMethod.Parameters[i],
                GetStableParameterClrTypeOrObject(scope, i)));
        }

        // Dummy TypeBuilder (body-only compilation does not emit a TypeDef).
        // Use a deterministic unique name to avoid any future collisions if this ever changes.
        var dummyTypeName = $"<TwoPhaseDummy_M{MetadataTokens.GetRowNumber(expectedMethodDef)}>";
        var dummyType = new TypeBuilder(_metadataBuilder, "", dummyTypeName);

        Type? inferredReturnClrType = null;
        if (scope.Kind == ScopeKind.Function)
        {
            if (callableKind is ScopesCallableKind.ClassMethod or ScopesCallableKind.ClassStaticMethod)
            {
                inferredReturnClrType = scope.StableReturnClrType;
            }
            else if (scope.StableReturnClrType == typeof(JavaScriptRuntime.Array)
                || scope.StableReturnClrType == typeof(string))
            {
                // Keep non-class callable ABI object-typed by default, but allow stable Array/string
                // returns so generated signatures can expose specialized return types where proven.
                inferredReturnClrType = scope.StableReturnClrType;
            }
            else if (SupportsNoScopesZeroArgDoubleReturn(callable, effectiveScopeAbiKind, scope.StableReturnClrType))
            {
                inferredReturnClrType = scope.StableReturnClrType;
            }
        }

        var methodDescriptor = new MethodDescriptor(ilMethodName, dummyType, parameters)
        {
            IsStatic = !isInstanceMethod,
            HasScopesParameter = hasScopesParameter,
            ScopeAbiKind = effectiveScopeAbiKind,
            SingleScopeTypeHandle = singleScopeTypeHandle,
            HasNewTargetParameter = hasNewTargetParameter,
            HasInvocationContextParameter =
                hasInvocationContextParameter,
            InvocationRequirements =
                generatedPlan?.InvocationRequirements
                ?? JavaScriptRuntime.InvocationContextRequirements.None,
            ReturnsVoid = returnsVoid,
            ReturnClrType = returnsVoid
                ? typeof(void)
                : (lirMethod.IsGenerator
                    ? typeof(object)
                    : (inferredReturnClrType ?? typeof(object))),
            ReturnTypeHandle = default,
            ScopesFieldHandle = scopesFieldHandle,
            IsConstructor = callableKind == ScopesCallableKind.Constructor,
            IsDerivedConstructor = callableKind == ScopesCallableKind.Constructor && isDerivedConstructor,
            EmitCallableScopeAbiAttribute = emitCallableScopeAbiAttribute && callableKind != ScopesCallableKind.ClassStaticInitializer
        };
        if (methodDescriptor.IsConstructor)
        {
            var ownerScope = scope.Kind == ScopeKind.Class ? scope : scope.Parent
                ?? throw new InvalidOperationException("A class constructor has no declaring class.");
            methodDescriptor.StorageConstructor = _serviceProvider.GetRequiredService<ClassRegistry>()
                .GetStorageConstructor(ScopeNaming.GetRegistryClassName(ownerScope)).Constructor;
            _serviceProvider.GetRequiredService<ClassRegistry>().TryGet(
                ScopeNaming.GetRegistryClassName(ownerScope), out var classOwnerType);
            methodDescriptor.ClassOwnerType = classOwnerType;
        }

        // Allow class instance methods that `return this` to have a class-typed IL signature.
        // This enables fluent call chains without boxing back to object.
        if (!returnsVoid
            && !lirMethod.IsGenerator
            && scope.Kind == ScopeKind.Function
            && callableKind == ScopesCallableKind.ClassMethod
            && scope.Parent?.Kind == ScopeKind.Class
            && scope.StableReturnIsThis)
        {
            var classScope = scope.Parent;
            var classRegistry = _serviceProvider.GetRequiredService<Services.ClassRegistry>();
            var registryClassName = $"{classScope.DotNetNamespace ?? SymbolTableBuilder.DefaultClassesNamespace}.{classScope.DotNetTypeName ?? classScope.Name}";
            if (classRegistry.TryGet(registryClassName, out var classTypeDef) && !classTypeDef.IsNil)
            {
                methodDescriptor.ReturnTypeHandle = classTypeDef;
                methodDescriptor.ReturnClrType = typeof(object);
            }
        }

        var compiledBody = CreateILCompiler().TryCompileCallableBody(
            callable, expectedMethodDef, methodDescriptor, lirMethod!, methodBodyStreamEncoder);
        if (compiledBody == null)
        {
            IR.IRPipelineMetrics.RecordFailureIfUnset(
                $"LIR->IL emission failed for callable '{callable.DisplayName}'");
        }
        return compiledBody;
    }

    public MethodDefinitionHandle TryCompileMethod(TypeBuilder typeBuilder, string methodName, Node node, Scope scope, MethodBodyStreamEncoder methodBodyStreamEncoder)
        => TryCompileMethod(typeBuilder, methodName, node, scope, methodBodyStreamEncoder, scopesFieldHandle: null);

    public MethodDefinitionHandle TryCompileMethod(TypeBuilder typeBuilder, string methodName, Node node, Scope scope, MethodBodyStreamEncoder methodBodyStreamEncoder, FieldDefinitionHandle? scopesFieldHandle)
    {
        // Extract params and body from the node based on its type
        NodeList<Node>? functionParams = null;
        Node bodyNode = node;
        
        if (node is FunctionDeclaration funcDecl)
        {
            functionParams = funcDecl.Params;
            bodyNode = node;
        }
        else if (node is Acornima.Ast.MethodDefinition classMethDef && classMethDef.Value is FunctionExpression methodFuncExpr)
        {
            functionParams = methodFuncExpr.Params;
            bodyNode = classMethDef; // HIRBuilder handles MethodDefinition
        }

        // IR pipeline supports identifier params, simple defaults, destructuring patterns, and rest parameters.
        if (functionParams.HasValue && !ParamsSupportedForIR(functionParams.Value))
        {
            return default;
        }

        var callableKind = ScopesCallableKind.Function;
        if (node is Acornima.Ast.MethodDefinition md && !md.Static)
        {
            callableKind = ScopesCallableKind.ClassMethod;
        }

        var hasScopesParameter = true;
        if (node is Acornima.Ast.MethodDefinition md2 && !md2.Static)
        {
            hasScopesParameter = false;
        }

        if (!TryLowerASTToLIR(bodyNode, scope, callableKind, hasScopesParameter, out var lirMethod))
        {
            return default;
        }

        var (scopeAbiKind, singleScopeScopeName) = ComputeCallableScopeAbi(scope, node, callableKind, hasScopesParameter);
        EntityHandle singleScopeTypeHandle = default;
        if (scopeAbiKind == Jroc.Runtime.CallableScopeAbiKind.SingleScope)
        {
            if (string.IsNullOrWhiteSpace(singleScopeScopeName))
            {
                throw new InvalidOperationException($"Scope '{scope.GetQualifiedName()}' resolved to SingleScope without a scope name.");
            }

            singleScopeTypeHandle = _scopeMetadataRegistry.GetScopeTypeHandle(singleScopeScopeName);
        }

        // Build parameter descriptors: scopes array + newTarget + JS parameters
        var parameters = new List<MethodParameterDescriptor>();
        if (hasScopesParameter)
        {
            parameters.Add(scopeAbiKind == Jroc.Runtime.CallableScopeAbiKind.SingleScope
                ? new MethodParameterDescriptor("scope", singleScopeTypeHandle)
                : new MethodParameterDescriptor("scopes", typeof(object[])));
        }
        parameters.Add(new MethodParameterDescriptor("newTarget", typeof(object)));
        
        // Add JS function parameters.
        for (var i = 0; i < lirMethod!.Parameters.Count; i++)
        {
            parameters.Add(new MethodParameterDescriptor(
                lirMethod.Parameters[i],
                GetStableParameterClrTypeOrObject(scope, i)));
        }

        var methodDescriptor = new MethodDescriptor(
            methodName,
            typeBuilder,
            parameters);

        if (scope.Kind == ScopeKind.Function
            && scope.Parent?.Kind != ScopeKind.Class
            && (scope.StableReturnClrType == typeof(JavaScriptRuntime.Array)
                || scope.StableReturnClrType == typeof(string)))
        {
            methodDescriptor.ReturnClrType = scope.StableReturnClrType;
        }

        if (node is Acornima.Ast.MethodDefinition methodDef)
        {
                methodDescriptor.IsStatic = methodDef.Static;
                if (!methodDef.Static)
                {
                    // Instance methods don't have the scopes or newTarget parameters.
                    methodDescriptor.Parameters = parameters.Skip(hasScopesParameter ? 2 : 1).ToList();
                    methodDescriptor.HasScopesParameter = false;
                    methodDescriptor.HasNewTargetParameter = false;
                    methodDescriptor.ScopeAbiKind = Jroc.Runtime.CallableScopeAbiKind.NoScopes;

                // Instance methods access scopes via this._scopes field.
                if (scopesFieldHandle.HasValue)
                {
                    methodDescriptor.ScopesFieldHandle = scopesFieldHandle;
                }
            }
        }

        if (node is not Acornima.Ast.MethodDefinition { Static: false })
        {
            methodDescriptor.ScopeAbiKind = scopeAbiKind;
            methodDescriptor.SingleScopeTypeHandle = singleScopeTypeHandle;
        }

        methodDescriptor.EmitCallableScopeAbiAttribute = true;

        return CreateILCompiler().TryCompile(methodDescriptor, lirMethod!, methodBodyStreamEncoder);
    }

    private static bool SupportsNoScopesZeroArgDoubleReturn(
        CallableId callable,
        Jroc.Runtime.CallableScopeAbiKind scopeAbiKind,
        Type? returnClrType)
        => returnClrType == typeof(double)
            && scopeAbiKind == Jroc.Runtime.CallableScopeAbiKind.NoScopes
            && callable.JsParamCount == 0
            && callable.Kind is CallableKind.FunctionDeclaration
                or CallableKind.FunctionExpression
                or CallableKind.Arrow;

    public MethodDefinitionHandle TryCompileArrowFunction(string typeName, string methodName, Node node, Scope scope, MethodBodyStreamEncoder methodBodyStreamEncoder)
    {
        // Keep arrow-function IR support conservative for now; parameter destructuring for arrows
        // remains on the legacy path until snapshots are updated intentionally.
        if (node is ArrowFunctionExpression arrowFunc && !AllParamsAreSimpleIdentifiers(arrowFunc.Params))
        {
            return default;
        }

        if (!TryLowerASTToLIR(node, scope, ScopesCallableKind.Function, hasScopesParameter: true, out var lirMethod))
        {
            return default;
        }

        var (scopeAbiKind, singleScopeScopeName) = ComputeCallableScopeAbi(scope, node, ScopesCallableKind.Function, hasScopesParameter: true);
        EntityHandle singleScopeTypeHandle = default;
        if (scopeAbiKind == Jroc.Runtime.CallableScopeAbiKind.SingleScope)
        {
            if (string.IsNullOrWhiteSpace(singleScopeScopeName))
            {
                throw new InvalidOperationException($"Scope '{scope.GetQualifiedName()}' resolved to SingleScope without a scope name.");
            }

            singleScopeTypeHandle = _scopeMetadataRegistry.GetScopeTypeHandle(singleScopeScopeName);
        }

        // Create the type builder for the arrow function
        var arrowTypeBuilder = new TypeBuilder(_metadataBuilder, "Functions", typeName);

        // Build parameter descriptors: scopes array + newTarget + JS parameters
        var parameters = new List<MethodParameterDescriptor>
        {
            scopeAbiKind == Jroc.Runtime.CallableScopeAbiKind.SingleScope
                ? new MethodParameterDescriptor("scope", singleScopeTypeHandle)
                : new MethodParameterDescriptor("scopes", typeof(object[])),
            new MethodParameterDescriptor("newTarget", typeof(object))
        };
        
        // Add JS function parameters.
        for (var i = 0; i < lirMethod!.Parameters.Count; i++)
        {
            parameters.Add(new MethodParameterDescriptor(
                lirMethod.Parameters[i],
                GetStableParameterClrTypeOrObject(scope, i)));
        }

        var methodDescriptor = new MethodDescriptor(
            methodName,
            arrowTypeBuilder,
            parameters);
        methodDescriptor.ScopeAbiKind = scopeAbiKind;
        methodDescriptor.SingleScopeTypeHandle = singleScopeTypeHandle;
        methodDescriptor.EmitCallableScopeAbiAttribute = true;

        if (scope.Kind == ScopeKind.Function
            && scope.Parent?.Kind != ScopeKind.Class
            && (scope.StableReturnClrType == typeof(JavaScriptRuntime.Array)
                || scope.StableReturnClrType == typeof(string)))
        {
            methodDescriptor.ReturnClrType = scope.StableReturnClrType;
        }

        var methodDefinitionHandle = CreateILCompiler().TryCompile(methodDescriptor, lirMethod!, methodBodyStreamEncoder);

        // Define the arrow function type
        arrowTypeBuilder.AddTypeDefinition(
            TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Sealed | TypeAttributes.BeforeFieldInit,
            _bclReferences.ObjectType);

        return methodDefinitionHandle;
    }

    /// <summary>
    /// Attempts to compile a class constructor using the IR pipeline.
    /// Falls back to legacy emitter if IR compilation fails.
    /// Note: TypeBuilder is shared and managed by ClassesGenerator, not created here.
    /// </summary>
    /// <returns>A tuple of (MethodDefinitionHandle, BlobHandle signature), or default values if compilation fails.</returns>
    public (MethodDefinitionHandle MethodDef, BlobHandle Signature) TryCompileClassConstructor(
        TypeBuilder typeBuilder, 
        FunctionExpression ctorFunc, 
        Scope constructorScope, 
        MethodBodyStreamEncoder methodBodyStreamEncoder,
        bool needsScopes)
    {
        // IR pipeline doesn't yet handle:
        // - Base constructor calls (required for all constructors)
        // - Field initializations
        // - Scope parameter storage
        // - Constructor parameters
        // Fall back to legacy emitter for all these cases
        if (needsScopes || ctorFunc.Params.Count > 0)
        {
            return default;
        }

        if (!TryLowerASTToLIR(ctorFunc, constructorScope, ScopesCallableKind.Constructor, hasScopesParameter: false, out var lirMethod))
        {
            return default;
        }

        // For constructors: instance method, returns void, no parameters for now
        var methodDescriptor = new MethodDescriptor(
            ".ctor",
            typeBuilder,
            Array.Empty<MethodParameterDescriptor>());

        methodDescriptor.IsStatic = false;
        methodDescriptor.ReturnsVoid = true;
        methodDescriptor.IsConstructor = true;
        methodDescriptor.IsDerivedConstructor = constructorScope.Parent?.AstNode is ClassDeclaration cd && cd.SuperClass != null;
        methodDescriptor.ScopeAbiKind = Jroc.Runtime.CallableScopeAbiKind.NoScopes;
        methodDescriptor.EmitCallableScopeAbiAttribute = true;

        // Note: This won't produce valid constructor IL yet because we need:
        // 1. Base constructor call (ldarg.0 + call System.Object::.ctor)
        // 2. Field initializations
        // The IR pipeline needs to be extended to handle these in future PRs.
        // For now, this will compile but produce incomplete constructor IL,
        // so the fail-fast guards above should prevent reaching here.
        return CreateILCompiler().TryCompileWithSignature(methodDescriptor, lirMethod!, methodBodyStreamEncoder);
    }

    public MethodDefinitionHandle TryCompileMainMethod(string moduleName, Node node, Scope scope, MethodBodyStreamEncoder methodBodyStreamEncoder)
    {
        if (!TryLowerASTToLIR(node, scope, ScopesCallableKind.ModuleMain, hasScopesParameter: false, out var lirMethod))
        {
            return default;
        }

        // create the tools we need to generate the module type and method
        var programTypeBuilder = new TypeBuilder(_metadataBuilder, "Modules", moduleName);

        MethodParameterDescriptor[] parameters = [
            new MethodParameterDescriptor("exports", typeof(object)),
            new MethodParameterDescriptor("require", typeof(JavaScriptRuntime.Modules.CommonJS.RequireDelegate)),
            new MethodParameterDescriptor("module", typeof(object)),
            new MethodParameterDescriptor("__filename", typeof(string)),
            new MethodParameterDescriptor("__dirname", typeof(string))
        ];
        var methodDescriptor = new MethodDescriptor(
            "__js_module_init__",
            programTypeBuilder,
            parameters);

        methodDescriptor.ReturnsVoid = true;
        methodDescriptor.HasScopesParameter = false;
        methodDescriptor.HasNewTargetParameter = false;

        var methodDefinitionHandle = CreateILCompiler().TryCompile(methodDescriptor, lirMethod!, methodBodyStreamEncoder);

        RegisterModuleNesting(moduleName, scope);

        return methodDefinitionHandle;
    }

    public MethodDefinitionHandle TryCompileTopLevelAwaitMainBody(
        string moduleName,
        Node node,
        Scope scope,
        MethodDefinitionHandle expectedMethodDef,
        MethodBodyStreamEncoder methodBodyStreamEncoder)
    {
        if (expectedMethodDef.IsNil) throw new ArgumentException("Expected MethodDef cannot be nil.", nameof(expectedMethodDef));

        if (!TryLowerASTToLIR(node, scope, ScopesCallableKind.ModuleMain, hasScopesParameter: true, out var lirMethod))
        {
            return default;
        }

        lirMethod!.SelfMethodDefinitionHandle = expectedMethodDef;
        lirMethod.SelfJsParameterCount = JavaScriptRuntime.Modules.CommonJS.ModuleParameters.Count;

        // create the tools we need to generate the module type and method
        var programTypeBuilder = new TypeBuilder(_metadataBuilder, "Modules", moduleName);

        var parameters = new List<MethodParameterDescriptor>
        {
            new("scopes", typeof(object[])),
            new("newTarget", typeof(object))
        };
        parameters.AddRange(JavaScriptRuntime.Modules.CommonJS.ModuleParameters.Parameters
            .Select(p => new MethodParameterDescriptor(p.Name, p.Type)));

        var methodDescriptor = new MethodDescriptor(
            "__js_module_async_body__",
            programTypeBuilder,
            parameters)
        {
            ReturnsVoid = false,
            ReturnClrType = typeof(object),
            HasScopesParameter = true,
            HasNewTargetParameter = true,
            ScopeAbiKind = Jroc.Runtime.CallableScopeAbiKind.ScopeArray,
            EmitCallableScopeAbiAttribute = false
        };

        var methodDefinitionHandle = CreateILCompiler().TryCompile(methodDescriptor, lirMethod, methodBodyStreamEncoder);
        RegisterModuleNesting(moduleName, scope);

        return methodDefinitionHandle;
    }

    private void RegisterModuleNesting(string moduleName, Scope scope)
    {
        // Establish all nesting relationships now that the module type exists.
        // This is done in sorted order to satisfy ECMA-335 NestedClass table ordering.
        if (!_moduleTypeRegistry.TryGet(moduleName, out var moduleTypeHandle) || moduleTypeHandle.IsNil)
        {
            throw new InvalidOperationException($"Expected module type handle to be registered for module '{moduleName}', but none was found.");
        }

        var nestingPlanner = new Services.Nesting.ScopeNestingPlanner(
            _scopeMetadataRegistry,
            _functionTypeMetadataRegistry,
            _anonymousCallableTypeMetadataRegistry,
            _serviceProvider);

        foreach (var (nested, enclosing) in nestingPlanner.PlanModuleNesting(moduleName, moduleTypeHandle, scope))
        {
            try
            {
                _nestedTypeRelationshipRegistry.Add(nested, enclosing);
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(
                    $"Failed to register nesting for module '{moduleName}': " +
                    $"nested {DescribeRegisteredType(moduleName, nested)}, " +
                    $"enclosing {DescribeRegisteredType(moduleName, enclosing)}.",
                    ex);
            }
        }
    }

    private string DescribeRegisteredType(string moduleName, TypeDefinitionHandle handle)
    {
        if (_moduleTypeRegistry.TryGet(moduleName, out var moduleType)
            && moduleType == handle)
        {
            return $"module '{moduleName}'";
        }

        foreach (var scopeName in _scopeMetadataRegistry.GetAllScopeNames())
        {
            if (_scopeMetadataRegistry.TryGetScopeTypeHandle(scopeName, out var scopeType)
                && scopeType == handle)
            {
                return $"scope '{scopeName}'";
            }
        }

        foreach (var declaringScope in _functionTypeMetadataRegistry.GetAllForModule(moduleName))
        {
            foreach (var function in declaringScope.Value)
            {
                if (function.Value == handle)
                {
                    return $"function owner '{declaringScope.Key}/{function.Key}'";
                }
            }
        }

        foreach (var anonymous in _anonymousCallableTypeMetadataRegistry.GetAllForModule(moduleName))
        {
            if (anonymous.OwnerTypeHandle == handle)
            {
                return $"anonymous owner '{anonymous.DeclaringScopeName}/{anonymous.OwnerTypeName}'";
            }
        }

        var classRegistry = _serviceProvider.GetService<ClassRegistry>();
        if (classRegistry != null && classRegistry.TryGetName(handle, out var className))
        {
            return $"class '{className}'";
        }

        return $"TypeDef 0x{MetadataTokens.GetToken(handle):X8}";
    }

    #endregion

    #region Core Pipeline - AST to LIR to IL

    /// <summary>
    /// Returns true if all parameters are simple identifiers or simple default parameters.
    /// Supports: Identifier, AssignmentPattern with Identifier left-hand side.
    /// Does not support: destructuring patterns, rest patterns, nested defaults.
    /// Used to determine if the IR pipeline can be used for arrow functions.
    /// </summary>
    private static bool AllParamsAreSimpleIdentifiers(in NodeList<Node> parameters)
    {
        return parameters.All(param => param switch
        {
            Identifier => true,
            AssignmentPattern ap => ap.Left is Identifier,
            _ => false
        });
    }

    /// <summary>
    /// Returns true if parameters are supported by the IR pipeline for function declarations/methods.
    /// Supports: Identifier, AssignmentPattern with supported pattern left-hand side, ObjectPattern, ArrayPattern, RestElement.
    /// </summary>
    private static bool ParamsSupportedForIR(in NodeList<Node> parameters)
    {
        return parameters.All(param => param switch
        {
            Identifier => true,
            AssignmentPattern ap => IsSupportedParameterPattern(ap.Left),
            ObjectPattern => true,
            ArrayPattern => true,
            // RestElement at the parameter list level is a rest parameter (...args).
            RestElement => true,
            _ => false
        });
    }

    private static bool IsSupportedParameterPattern(Node pattern)
    {
        return pattern switch
        {
            Identifier => true,
            ObjectPattern => true,
            ArrayPattern => true,
            AssignmentPattern assignmentPattern => IsSupportedParameterPattern(assignmentPattern.Left),
            RestElement restElement => IsSupportedParameterPattern(restElement.Argument),
            _ => false
        };
    }

    private static (Jroc.Runtime.CallableScopeAbiKind kind, string? singleScopeScopeName) ComputeCallableScopeAbi(
        Scope scope,
        Node node,
        ScopesCallableKind callableKind,
        bool hasScopesParameter)
    {
        if (!hasScopesParameter)
        {
            return (Jroc.Runtime.CallableScopeAbiKind.NoScopes, null);
        }

        var isEligibleFunctionLike = callableKind == ScopesCallableKind.Function
            && node is FunctionDeclaration or FunctionExpression or ArrowFunctionExpression;
        if (!isEligibleFunctionLike)
        {
            return (Jroc.Runtime.CallableScopeAbiKind.ScopeArray, null);
        }

        var isResumable = node switch
        {
            FunctionDeclaration fd => fd.Async || fd.Generator,
            FunctionExpression fe => fe.Async || fe.Generator,
            ArrowFunctionExpression af => af.Async,
            _ => scope.Kind == ScopeKind.Global && scope.IsAsync
        };
        if (isResumable)
        {
            return (Jroc.Runtime.CallableScopeAbiKind.ScopeArray, null);
        }

        var layout = new Services.ScopesAbi.EnvironmentLayoutBuilder(new Services.VariableBindings.ScopeMetadataRegistry())
            .Build(scope, Services.ScopesAbi.CallableKind.Function);
        if (layout.Abi.ScopesSource == Services.ScopesAbi.ScopesSource.Argument
            && layout.ScopeChain.Slots.Count == 1)
        {
            return (Jroc.Runtime.CallableScopeAbiKind.SingleScope, layout.ScopeChain.Slots[0].ScopeName);
        }

        return (Jroc.Runtime.CallableScopeAbiKind.ScopeArray, null);
    }

    private bool TryLowerASTToLIR(Node node, Scope scope, ScopesCallableKind callableKind, bool hasScopesParameter, out MethodBodyIR? methodBody, CallableId? callableId = null, bool isDerivedConstructor = false)
    {
        methodBody = null;

        var isAsyncCallable = node switch
        {
            FunctionDeclaration fd => fd.Async,
            FunctionExpression fe => fe.Async,
            ArrowFunctionExpression af => af.Async,
            Acornima.Ast.MethodDefinition md when md.Value is FunctionExpression mfe => mfe.Async,
            _ => scope.Kind == ScopeKind.Global && scope.IsAsync
        };

        var isGeneratorCallable = node switch
        {
            FunctionDeclaration fd => fd.Generator,
            FunctionExpression fe => fe.Generator,
            // Arrow functions cannot be generators.
            Acornima.Ast.MethodDefinition md when md.Value is FunctionExpression mfe => mfe.Generator,
            _ => false
        };

        if (!HIRBuilder.TryParseMethod(node, scope, callableKind, hasScopesParameter, out var hirMethod, _captureScriptCompletion))
        {
            _coverage?.RecordUnsupported(Jroc.DebugSymbols.SourceSpan.FromNode(node, scope.ModuleId ?? string.Empty),
                $"HIR cannot lower {node.Type}.");
            IR.IRPipelineMetrics.RecordFailureIfUnset($"HIR parse failed for node type {node.Type}");
            return false;
        }

        var classRegistry = _serviceProvider.GetService<Jroc.Services.ClassRegistry>();
        var callableRegistry = _serviceProvider.GetService<CallableRegistry>();
        if (!HIRToLIRLowerer.TryLower(hirMethod!, scope, _scopeMetadataRegistry, callableKind, hasScopesParameter, classRegistry, out var lirMethod, isAsync: isAsyncCallable, isGenerator: isGeneratorCallable, callableId: callableId, isDerivedConstructor: isDerivedConstructor, callableRegistry: callableRegistry, generatedFunctionObjectRegistry: _serviceProvider.GetService<GeneratedFunctionObjectRegistry>(), runtimeIntrinsicCatalog: _runtimeIntrinsicCatalog))
        {
            _coverage?.RecordUnsupported(Jroc.DebugSymbols.SourceSpan.FromNode(node, scope.ModuleId ?? string.Empty),
                $"LIR cannot lower {node.Type}.");
            IR.IRPipelineMetrics.RecordFailureIfUnset($"HIR->LIR lowering failed for scope '{scope.GetQualifiedName()}' (kind={scope.Kind}) node={node.Type}");
            return false;
        }

        lirMethod!.ModuleId = scope.ModuleId;
        PopulateIntrinsicGuardEffectSummaries(lirMethod!, scope);

        LIRVectorNormalization.Normalize(lirMethod!);

        // Normalize intrinsic-specific patterns (e.g., Int32Array element access) into explicit LIR instructions.
        // This keeps the LIR->IL compiler simpler and avoids fragile late pattern-matching.
        var callableReader = _serviceProvider.GetService<ICallableDeclarationReader>();
        LIRIntrinsicNormalization.Normalize(lirMethod!, classRegistry, callableReader);

        // Normalize generic member calls into explicit early-bound typed member call instructions when provably safe.
        // This keeps the LIR->IL compiler focused on IL mechanics rather than type-directed rewrites.
        LIRMemberCallNormalization.Normalize(lirMethod!, classRegistry);

        // Normalize generic LIR patterns into more explicit typed forms when provably safe.
        // This keeps LIR->IL focused on IL mechanics rather than type-directed rewrites.
        LIRTypeNormalization.Normalize(lirMethod!, classRegistry);

        // Some numeric coercions are introduced by type normalization. Fuse late member-call numeric
        // patterns without rerunning the full intrinsic pass, which may have already removed temps.
        LIRIntrinsicNormalization.NormalizeLateNumericMemberCalls(lirMethod!);

        // CSE: eliminate redundant coercions (ToNumber/ToBoolean/IsTruthy) within basic blocks
        // when the source is a known primitive. This avoids repeated helper calls in tight loops.
        LIRCoercionCSE.Optimize(lirMethod!);

        // Coalesce producer temps that are immediately copied into a binding's stable variable slot
        // so the producer stores directly into that slot. Runs last so it sees the final instruction
        // sequence produced by the normalization and CSE passes above.
        LIRVariableSlotCoalescing.Optimize(lirMethod!);

        // Compute per-program-point receiver facts over the final control-flow
        // graph. These facts are analysis-only until a guarded specialization
        // explicitly consumes them.
        var receiverDiagnostics = _diagnosticsEnabled
            ? new ReceiverTypeFlowDiagnosticTrace()
            : null;
        var requiresReceiverAnalysis = receiverDiagnostics != null
            ? ReceiverTypeFlowAnalysis.RequiresAnalysis(lirMethod!)
            : ReceiverTypeFlowAnalysis
                .RequiresSpecializationAnalysis(lirMethod!);
        if (requiresReceiverAnalysis)
        {
            lirMethod!.ReceiverTypeFlowFacts =
                ReceiverTypeFlowAnalysis.Analyze(
                    lirMethod,
                    receiverDiagnostics,
                    specializationOnly: receiverDiagnostics == null);
        }

        LIRReceiverSpecialization.Normalize(
            lirMethod!,
            receiverDiagnostics);
        LIRIntrinsicGuardHoisting.Normalize(lirMethod!);
        LIRInt32LocalPromotion.Optimize(lirMethod!);
        LIRTaggedNumericNormalization.Normalize(lirMethod!);
        if (receiverDiagnostics != null)
        {
            var scopeName = scope.GetQualifiedName();
            receiverDiagnostics.LogTo(
                _diagnosticLogger,
                string.IsNullOrEmpty(scopeName)
                    ? scope.Name
                    : scopeName);
        }

        _coverage?.RecordMethod(lirMethod!);
        methodBody = lirMethod!;
        return true;
    }

    private static void PopulateIntrinsicGuardEffectSummaries(
        MethodBodyIR methodBody,
        Scope scope)
    {
        var root = scope;
        while (root.Parent != null)
        {
            root = root.Parent;
        }

        var pending = new Stack<Scope>();
        pending.Push(root);
        while (pending.Count > 0)
        {
            var current = pending.Pop();
            if (current.Callable is { } callable)
            {
                methodBody.IntrinsicGuardEffectSummaries[callable] =
                    current.IntrinsicGuardEffects;
            }

            for (var index = current.Children.Count - 1;
                 index >= 0;
                 index--)
            {
                pending.Push(current.Children[index]);
            }
        }
    }

    // Backward-compatible helper for existing call sites.
    private bool TryLowerASTToLIR(Node node, Scope scope, out MethodBodyIR? methodBody)
        => TryLowerASTToLIR(node, scope, ScopesCallableKind.Function, hasScopesParameter: true, out methodBody);

    #endregion
}
