namespace JavaScriptRuntime;

internal sealed class HtmlDdaObject : JsFunctionObject
{
    public override bool RequiresInvocationContext => false;

    protected override object? CallCore(object? thisArgument, in JsCallArguments arguments)
        => arguments.Count == 0 || arguments.GetArgument(0) is ""
            ? JsNull.Null
            : null;
}
