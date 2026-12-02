using System.Collections.Immutable;

namespace Jroc.HIR;

public sealed record HIRSwitchCase(HIRExpression? Test, ImmutableArray<HIRStatement> Consequent);

/// <summary>
/// Represents a switch statement.
/// </summary>
public sealed class HIRSwitchStatement : HIRStatement
{
    public HIRSwitchStatement(
        HIRExpression discriminant,
        IEnumerable<HIRSwitchCase> cases,
        string? scopeName = null,
        IEnumerable<HIRStatement>? lexicalPrologue = null)
    {
        Discriminant = discriminant;
        Cases = cases.ToImmutableArray();
        ScopeName = scopeName;
        LexicalPrologue = lexicalPrologue?.ToImmutableArray() ?? [];
    }

    public HIRExpression Discriminant { get; }
    public ImmutableArray<HIRSwitchCase> Cases { get; }
    public string? ScopeName { get; }
    public ImmutableArray<HIRStatement> LexicalPrologue { get; }
}
