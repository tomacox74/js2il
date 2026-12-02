namespace Jroc.HIR;

public sealed class HIRExpressionStatement : HIRStatement
{
    public HIRExpressionStatement(HIRExpression expression)
    {
        Expression = expression;
    }

    public HIRExpression Expression { get; init; }
    internal bool CaptureScriptCompletion { get; init; }
}