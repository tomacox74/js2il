using Acornima.Ast;
using Jroc.DebugSymbols;
using Jroc.Services.TwoPhaseCompilation;
using System;
using System.Collections.Generic;

namespace Jroc.SymbolTables;

public enum ScopeKind
{
    Global,
    Function,
    Block,
    Class
}

public class Scope
{
    private Type? _stableReturnClrType;
    private Type? _stableReturnArrayElementClrType;

    /// <summary>
    /// The name of the scope (used as the class name in .NET codegen).
    /// </summary>
    public string Name { get; }
    public string? ModuleId { get; set; }
    public string? ModulePath { get; set; }

    /// <summary>
    /// When set, this global (module) scope is compiled with native static ES module linking.
    /// The plan drives the module main prologue (export registration, source requires, and
    /// default/namespace import initialization). Null for non-module scopes and for modules that
    /// use the legacy source-rewrite path.
    /// </summary>
    public EsModuleLinkPlan? EsModuleLink { get; set; }

    public Scope? Parent { get; }
    public List<Scope> Children { get; } = new();
    public Dictionary<string, BindingInfo> Bindings { get; } = new();
    internal Dictionary<FunctionDeclaration, BindingInfo>? AnnexBFunctionTargets { get; set; }
    internal BindingInfo? SimpleCatchParameter { get; set; }

    public bool RequiresDynamicInstanceProperties { get; set; }
    public Dictionary<Node, SourceSpan> DebugSequencePointOverrides { get; } = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<Type> _directRequireContractsWithoutOverrides = new();

    /// <summary>
    /// True when whole-program analysis proves that a direct destructuring require of
    /// <paramref name="contractType"/> cannot observe an own-property override.
    /// </summary>
    public bool CanSkipDirectRequireNodeModuleOverrideGuard(Type contractType)
        => _directRequireContractsWithoutOverrides.Contains(contractType);

    internal void ClearDirectRequireNodeModuleOverrideGuards()
        => _directRequireContractsWithoutOverrides.Clear();

    internal void MarkDirectRequireNodeModuleOverrideGuardSafe(Type contractType)
        => _directRequireContractsWithoutOverrides.Add(contractType);

    /// <summary>
    /// Stable inferred CLR types for JavaScript class instance fields.
    /// Populated by SymbolTableBuilder inference and consumed by class/code generators.
    /// Only includes fields where all observed assignments agree on a supported CLR type.
    /// </summary>
    public Dictionary<string, Type> StableInstanceFieldClrTypes { get; } = new(StringComparer.Ordinal);

    /// <summary>
    /// Stable inferred user-class types for JavaScript class instance fields.
    /// Value is the JavaScript class name (scope name) for the constructed instance.
    /// Only includes fields where all observed assignments agree on a single user class type.
    /// </summary>
    public Dictionary<string, string> StableInstanceFieldUserClassNames { get; } = new(StringComparer.Ordinal);

    /// <summary>
    /// Stable inferred CLR return type for this callable scope.
    /// Only populated for very conservative cases (currently class methods with a single, top-level return).
    /// When null, the callable returns <see cref="object"/> (JavaScript value) in IL.
    /// </summary>
    public Type? StableReturnClrType
    {
        get => _stableReturnClrType;
        set
        {
            _stableReturnClrType = value;
            if (_stableReturnClrType != typeof(JavaScriptRuntime.Array))
            {
                _stableReturnArrayElementClrType = null;
            }
        }
    }

    /// <summary>
    /// For callables with a stable <see cref="JavaScriptRuntime.Array"/> return,
    /// tracks a conservative stable CLR element type for numeric indices.
    /// Null means unknown or unstable element type.
    /// </summary>
    public Type? StableReturnArrayElementClrType
    {
        get => _stableReturnArrayElementClrType;
        set
        {
            if (value != null && StableReturnClrType != typeof(JavaScriptRuntime.Array))
            {
                _stableReturnArrayElementClrType = null;
                return;
            }

            _stableReturnArrayElementClrType = value;
        }
    }

    /// <summary>
    /// True when this callable is a class instance method and we can conservatively prove
    /// it returns the implicit receiver via <c>return this;</c>.
    /// This enables emitting a class-typed return signature (rather than <see cref="object"/>)
    /// so chained calls can lower to direct user-class calls.
    /// </summary>
    public bool StableReturnIsThis { get; set; }

    /// <summary>
    /// Stable inferred CLR types for simple JavaScript parameters by 0-based parameter index.
    /// Populated only when all visible safe direct call sites pass the same supported primitive type.
    /// </summary>
    public Dictionary<int, Type> StableParameterClrTypes { get; } = new();

    /// <summary>
    /// Receiver facts observed at every statically proven call site for a
    /// parameter. Unlike <see cref="StableParameterClrTypes"/>, candidate
    /// unions do not change the callable ABI.
    /// </summary>
    internal Dictionary<int, ReceiverTypeSummary>
        ReceiverParameterTypeSummaries { get; } = new();

    /// <summary>
    /// Receiver facts produced by this callable's conservatively analyzed
    /// return expressions.
    /// </summary>
    internal ReceiverTypeSummary ReceiverReturnTypeSummary { get; set; } =
        ReceiverTypeSummary.Empty;

    /// <summary>
    /// Candidate receiver facts for the callable's dynamic <c>this</c> value.
    /// These facts never change the callable ABI and always require a runtime
    /// guard when ordinary JavaScript invocation can supply another receiver.
    /// </summary>
    internal ReceiverTypeSummary ReceiverThisTypeSummary { get; set; } =
        ReceiverTypeSummary.Empty;

    /// <summary>
    /// Captured receiver facts proven at entry to a non-escaping direct-only
    /// closure.
    /// </summary>
    internal Dictionary<BindingInfo, ReceiverTypeSummary>
        ReceiverCapturedEntryTypeSummaries { get; } = new();

    /// <summary>
    /// Conservative transitive effects used when deciding whether an
    /// intrinsic prototype assumption can span a direct call.
    /// </summary>
    internal IntrinsicGuardEffectSummary IntrinsicGuardEffects { get; set; } =
        IntrinsicGuardEffectSummary.None;

    // Names of parameters (for function scopes) so we can avoid generating backing fields for them.
    public HashSet<string> Parameters { get; } = new();
    /// <summary>
    /// Names of parameters that come from destructuring patterns (e.g., {x, y} in function foo({x, y})).
    /// These require fields because they're extracted from the incoming object, not passed directly as IL arguments.
    /// </summary>
    public HashSet<string> DestructuredParameters { get; } = new();
    public ScopeKind Kind { get; }
    public Node AstNode { get; }

    /// <summary>
    /// Callable identity assigned by phase-one discovery for function scopes.
    /// Consumers after syntax analysis use this descriptor rather than matching AST identity.
    /// </summary>
    public CallableId? Callable { get; set; }

    /// <summary>
    /// Class behavior assigned by phase-one discovery. This is the AST-independent
    /// class/callable bridge used by HIR lowering.
    /// </summary>
    public ClassSemantics? ClassSemantics { get; set; }

    /// <summary>
    /// Eligible ES5 constructor layout for this function body, when present.
    /// </summary>
    public ConstructorShapeInfo? ConstructorShape { get; set; }

    /// <summary>
    /// For synthetic dynamic functions created from <c>Function(...)</c> / <c>new Function(...)</c>,
    /// points at the original constructor call/new site in the source AST.
    /// </summary>
    public Node? SyntheticOriginatingNode { get; set; }

    /// <summary>
    /// When true, unresolved identifiers in this scope resolve as global bindings instead of walking
    /// the structural parent chain. This is used for Function-constructor-created callables, which
    /// must not close over outer lexical/module scopes.
    /// </summary>
    public bool UsesGlobalScopeSemantics { get; set; }
    public bool UsesScriptSemantics { get; set; }
    internal bool UsesEvalScriptSemantics { get; set; }
    internal bool UsesGlobalEvalDeclarations { get; set; }

    /// <summary>
    /// Authoritative .NET namespace for this scope's generated type (if any).
    /// When null, generators may apply a default.
    /// </summary>
    public string? DotNetNamespace { get; set; }

    /// <summary>
    /// Authoritative .NET simple type name for this scope's generated type (if any).
    /// When null, generators may use <see cref="Name"/>.
    /// </summary>
    public string? DotNetTypeName { get; set; }

    /// <summary>
    /// Indicates whether this scope (or its child scopes) references variables declared in parent scopes.
    /// Set during symbol table construction for classes and functions.
    /// Used by code generators to determine if scope arrays need to be passed/stored.
    /// </summary>
    public bool ReferencesParentScopeVariables { get; set; }

    /// <summary>
    /// Indicates whether any descendant callable/class scope under this scope references parent-scope variables.
    /// Computed during bottom-up free-variable analysis to avoid repeated subtree scans.
    /// </summary>
    public bool HasDescendantCallableReferencingParentScopeVariables { get; set; }

    /// <summary>
    /// True when this (non-arrow) function scope requires an implicit <c>arguments</c> object.
    /// This is set during symbol table construction when an Identifier reference to <c>arguments</c>
    /// occurs within this function or within an arrow function nested inside it.
    /// </summary>
    public bool NeedsArgumentsObject { get; set; }

    /// <summary>
    /// True when this function scope has rest parameters (...args).
    /// Rest parameters need the ambient arguments array to be set at runtime.
    /// </summary>
    public bool HasRestParameters { get; set; }

    /// <summary>
    /// True when this function scope is the body of an object/class method or accessor.
    /// Method functions are callable but never constructable.
    /// </summary>
    public bool IsMethodDefinition { get; set; }

    /// <summary>
    /// True when this method definition is a getter or setter.
    /// </summary>
    public bool IsAccessorDefinition { get; set; }

    /// <summary>
    /// True when this callable has parameter expressions (defaults, rest, or destructuring)
    /// that require a distinct parameter environment.
    /// </summary>
    public bool HasParameterExpressions { get; set; }

    /// <summary>
    /// True when this callable value can be created inside a <c>with</c> statement and therefore
    /// may need captured-with-object identifier resolution when invoked later.
    /// </summary>
    public bool MayUseBoundWithObject { get; set; }

    /// <summary>
    /// True when this block scope is the hoisting target for <c>var</c> declarations.
    /// Used for synthetic function-body scopes created when parameter expressions require
    /// separate parameter/body environments.
    /// </summary>
    public bool IsVarHoistingScope { get; set; }

    /// <summary>
    /// True when this block scope has bindings that require runtime field storage.
    /// Uncaptured lexical bindings use IL locals and do not require a scope instance.
    /// </summary>
    public bool RequiresRuntimeBlockScopeInstance
        => Kind == ScopeKind.Block
           && Bindings.Values.Any(binding =>
               (binding.IsCaptured && !binding.IsCompileTimeConstant)
               || binding.Kind == BindingKind.Function);

    /// <summary>
    /// True when source code in this module referenced the ECMAScript globalThis binding.
    /// Used to gate global-var mirroring onto the global object so we only emit the extra
    /// global-object write when user code actually observes the global object.
    /// </summary>
    public bool UsesGlobalThisValue { get; set; }

    internal bool MayMutateGlobalCallableBindings { get; set; }

    internal HashSet<string> WrittenGlobalObjectProperties { get; } = new(StringComparer.Ordinal);

    internal bool AssumeOriginalGlobalBindings { get; set; }

    internal IReadOnlySet<string> PotentiallyModifiedGlobalBindings { get; set; } =
        new HashSet<string>(StringComparer.Ordinal);

    /// <summary>
    /// Indicates whether this is an async function scope.
    /// Set during symbol table construction for function scopes.
    /// Used by TypeGenerator to add async state fields (_asyncState, _deferred).
    /// </summary>
    public bool IsAsync { get; set; }

    /// <summary>
    /// The number of await expressions in this async function scope.
    /// Set during symbol table construction for async function scopes.
    /// Used by TypeGenerator to add awaited result fields (_awaited1, _awaited2, etc.).
    /// </summary>
    public int AwaitPointCount { get; set; }

    /// <summary>
    /// Indicates whether this is a generator function scope.
    /// Set during symbol table construction for function scopes.
    /// Used by TypeGenerator/IL emission to include generator state fields.
    /// </summary>
    public bool IsGenerator { get; set; }

    /// <summary>
    /// The number of yield expressions in this generator function scope.
    /// Set during symbol table construction for generator function scopes.
    /// Used for diagnostics and potential future storage decisions.
    /// </summary>
    public int YieldPointCount { get; set; }

    public Scope(string name, ScopeKind kind, Scope? parent, Node astNode)
    {
        Name = name;
        ModuleId = parent?.ModuleId;
        Kind = kind;
        Parent = parent;
        AstNode = astNode;
        Parent?.Children.Add(this);
    }

    /// <summary>
    /// Finds a symbol by name in this scope and parent scopes
    /// </summary>
    /// <remarks>
    /// This method throws if the symbol is not found.
    /// </remarks>
    public Symbol FindSymbol(string name)
    {
        if (this.Bindings.ContainsKey(name) == false)
        {
            var resolutionParent = UsesGlobalScopeSemantics ? null : Parent;
            if (resolutionParent != null)
            {
                return resolutionParent.FindSymbol(name);
            }
            
            // parent is null and we have undeclard symbol
            // this actually can occur.. for example "console" or "require"
            var globalBinding = new BindingInfo(name, BindingKind.Global, this, AstNode);
            Bindings[name] = globalBinding;
            if (Kind == ScopeKind.Global && string.Equals(name, "globalThis", StringComparison.Ordinal))
            {
                UsesGlobalThisValue = true;
            }
            return new Symbol(globalBinding);
        }

        var bindingInfo = Bindings[name];
        if (Kind == ScopeKind.Global && string.Equals(name, "globalThis", StringComparison.Ordinal))
        {
            UsesGlobalThisValue = true;
        }
        return new Symbol(bindingInfo);
    }

    /// <summary>
    /// Gets the fully qualified scope name by walking up the parent chain.
    /// E.g., "Point/constructor" for a constructor in the Point class.
    /// For the global scope, returns its name directly.
    /// </summary>
    public string GetQualifiedName()
    {
        // Special case: global scope returns its name
        if (Kind == ScopeKind.Global)
        {
            return Name;
        }
        
        var parts = new System.Collections.Generic.List<string>();
        var current = this;
        while (current != null)
        {
            // Don't include the global scope in the qualified path
            if (current.Kind != ScopeKind.Global)
            {
                parts.Add(current.Name);
            }
            current = current.Parent;
        }
        parts.Reverse();
        return string.Join("/", parts);
    }
}
