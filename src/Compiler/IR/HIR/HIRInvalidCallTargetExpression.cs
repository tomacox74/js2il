namespace Jroc.HIR;

public sealed class HIRInvalidCallTargetExpression(HIRExpression call) : HIRExpression
{
    public HIRExpression Call { get; } = call;
}
