namespace JavaScriptRuntime;

/// <summary>
/// Base class for JavaScript function values implemented as runtime objects.
/// </summary>
public abstract class JsFunctionObject : JsObject
{
    // [[Realm]] must remain stable while the function is reachable.
    private readonly RuntimeIntrinsics _owningIntrinsics;
    private object? _boundWithObject;
    private InvocationContextRequirements _plannedInvocationRequirements;
    private bool _hasPlannedInvocationRequirements;
    private bool _supportsExplicitInvocationContext;

    protected JsFunctionObject()
        : this(RuntimeIntrinsics.Current)
    {
    }

    private protected JsFunctionObject(RuntimeIntrinsics intrinsics)
    {
        _owningIntrinsics = intrinsics;
        PrototypeChain.InitializePrototype(this, Function.GetPrototype(intrinsics));
    }

    internal RuntimeIntrinsics OwningIntrinsics => _owningIntrinsics;

    internal string? SourceText { get; set; }

    /// <summary>
    /// Gets whether this function implements ECMAScript [[Construct]].
    /// </summary>
    public virtual bool IsConstructor => false;

    internal virtual bool SelectsConstructedPrototype => false;

    /// <summary>
    /// Gets whether invocation must populate ambient runtime call state.
    /// </summary>
    public virtual bool RequiresInvocationContext => true;

    public InvocationContextRequirements InvocationRequirements
        => _hasPlannedInvocationRequirements
            ? _plannedInvocationRequirements
            : RequiresInvocationContext
                ? InvocationContextRequirements.All
                : InvocationContextRequirements.None;

    public bool SupportsExplicitInvocationContext
        => _supportsExplicitInvocationContext;

    protected void InitializeInvocationContext(
        int requirements,
        bool supportsExplicitInvocationContext)
    {
        _plannedInvocationRequirements =
            (InvocationContextRequirements)requirements;
        _hasPlannedInvocationRequirements = true;
        _supportsExplicitInvocationContext =
            supportsExplicitInvocationContext;
    }

    internal object? InvokeCall(object? thisArgument, in JsCallArguments arguments)
        => CallCore(thisArgument, arguments);

    internal object? InvokeConstruct(in JsCallArguments arguments, object? newTarget)
        => ConstructCore(arguments, newTarget);

    internal object? InvokeConstructBody(
        object receiver,
        in JsCallArguments arguments,
        object? newTarget)
        => CallableOperations.CompleteTailCall(ConstructBodyCore(receiver, arguments, newTarget));

    internal object? ResolveThisArgument(object? thisArgument)
    {
        using var realmScope = RuntimeServices.EnterFunctionRealm(this);
        return ResolveThisArgumentCore(thisArgument);
    }

    internal object? ResolveCallNewTarget()
        => ResolveCallNewTargetCore();

    internal object? GetLexicalSuperReceiver()
        => GetLexicalSuperReceiverCore();

    internal object[]? GetLexicalSuperScopes()
        => GetLexicalSuperScopesCore();

    internal object? BoundWithObject
    {
        get => _boundWithObject;
        set => _boundWithObject = value;
    }

    /// <summary>
    /// Implements ECMAScript [[Call]] for this function object.
    /// </summary>
    protected abstract object? CallCore(object? thisArgument, in JsCallArguments arguments);

    protected virtual object? ResolveThisArgumentCore(object? thisArgument)
        => thisArgument;

    protected virtual object? ResolveCallNewTargetCore()
        => null;

    protected virtual object? GetLexicalSuperReceiverCore()
        => null;

    protected virtual object[]? GetLexicalSuperScopesCore()
        => null;

    /// <summary>
    /// Implements ECMAScript [[Construct]] for constructable function objects.
    /// </summary>
    protected virtual object? ConstructCore(in JsCallArguments arguments, object? newTarget)
        => throw new TypeError("Value is not a constructor");

    /// <summary>
    /// Invokes the callable body for an already allocated construction receiver.
    /// Generated ordinary functions override this separately from <see cref="CallCore"/>.
    /// </summary>
    protected virtual object? ConstructBodyCore(
        object receiver,
        in JsCallArguments arguments,
        object? newTarget)
    {
        var result = ConstructCore(arguments, newTarget);
        ObjectRuntime.ApplyConstructedPrototype(result, this, newTarget);
        return result;
    }
}
