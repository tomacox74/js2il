using System.Collections.Generic;
using Jroc.SymbolTables;

namespace Jroc.HIR;

public abstract class HIRPattern;

public sealed class HIRInvalidCallTargetPattern(HIRInvalidCallTargetExpression target) : HIRPattern
{
    public HIRInvalidCallTargetExpression Target { get; } = target;
}

public sealed class HIRIdentifierPattern : HIRPattern
{
    public HIRIdentifierPattern(Symbol symbol)
    {
        Symbol = symbol;
    }

    public Symbol Symbol { get; }
}

public sealed class HIRPropertyTargetPattern : HIRPattern
{
    public HIRPropertyTargetPattern(HIRExpression @object, string propertyName)
    {
        Object = @object;
        PropertyName = propertyName;
    }

    public HIRExpression Object { get; }

    public string PropertyName { get; }
}

public sealed class HIRIndexTargetPattern : HIRPattern
{
    public HIRIndexTargetPattern(HIRExpression @object, HIRExpression index)
    {
        Object = @object;
        Index = index;
    }

    public HIRExpression Object { get; }

    public HIRExpression Index { get; }
}

public sealed class HIRPrivateTargetPattern : HIRPattern
{
    public required HIRExpression Receiver { get; init; }
    public required string RegistryClassName { get; init; }
    public string? FieldName { get; init; }
    public string? SetterMethodName { get; init; }
}

public sealed class HIRDefaultPattern : HIRPattern
{
    public HIRDefaultPattern(HIRPattern target, HIRExpression @default)
    {
        Target = target;
        Default = @default;
    }

    public HIRPattern Target { get; }

    public HIRExpression Default { get; }
}

public sealed class HIRRestPattern : HIRPattern
{
    public HIRRestPattern(HIRPattern target)
    {
        Target = target;
    }

    public HIRPattern Target { get; }
}

public readonly record struct HIRObjectPatternProperty(string? Key, HIRExpression? ComputedKey, HIRPattern Value);

public sealed class HIRObjectPattern : HIRPattern
{
    public HIRObjectPattern(IReadOnlyList<HIRObjectPatternProperty> properties, HIRRestPattern? rest)
    {
        Properties = properties;
        Rest = rest;
    }

    public IReadOnlyList<HIRObjectPatternProperty> Properties { get; }

    public HIRRestPattern? Rest { get; }
}

public sealed class HIRArrayPattern : HIRPattern
{
    public HIRArrayPattern(IReadOnlyList<HIRPattern?> elements, HIRRestPattern? rest)
    {
        Elements = elements;
        Rest = rest;
    }

    public IReadOnlyList<HIRPattern?> Elements { get; }

    public HIRRestPattern? Rest { get; }
}
