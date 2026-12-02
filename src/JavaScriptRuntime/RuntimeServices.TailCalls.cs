namespace JavaScriptRuntime;

public static partial class RuntimeServices
{
    public static object CreateTailCall(object? target, object? receiver, object?[] arguments)
        => new CallableOperations.TailCall(target, receiver, arguments);

    public static object? CompleteTailCall(object? result)
        => CallableOperations.CompleteTailCall(result);
}
