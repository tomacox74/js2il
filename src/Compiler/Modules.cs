using Acornima.Ast;
using Jroc.DebugSymbols;
using Jroc.SymbolTables;
using System;
using System.Collections.Generic;

namespace Jroc;

internal static class ModuleRequestSyntax
{
    internal static string GetPhase(Node declaration)
        => declaration is ImportDeclaration import ? import.Phase.ToString() : "None";

    internal static IEnumerable<ImportAttribute> GetAttributes(Node declaration)
        => declaration switch
        {
            ImportDeclaration import => import.Attributes,
            ExportNamedDeclaration export => export.Attributes,
            ExportAllDeclaration export => export.Attributes,
            _ => []
        };

    internal static string? GetImportType(Node declaration)
        => GetAttributes(declaration).FirstOrDefault(attribute =>
            attribute.Key is Identifier { Name: "type" } or StringLiteral { Value: "type" })?.Value.Value;
}

public sealed class ModuleDefinition
{
    // Module definition details would go here
    public required Acornima.Ast.Program Ast { get; set; }

    /// <summary>
    /// Optional JavaScript-shaped contract model synthesized from package declaration metadata.
    /// Runtime compilation always uses <see cref="Ast"/>.
    /// </summary>
    internal Acornima.Ast.Program? ContractAst { get; set; }
    public required string Path { get; set; }

    /// <summary>
    /// Canonical logical module id used for runtime/hosting lookup (e.g. "calculator/index", "turndown/lib/index").
    /// This should be path-like (forward slashes), without a ".js" extension.
    /// </summary>
    public required string ModuleId { get; set; }

    /// <summary>
    /// Additional module ids that should resolve to this module (aliases).
    /// Example: requiring "pkg" may resolve to canonical "pkg/lib/index".
    /// </summary>
    public List<string> AliasModuleIds { get; } = new();

    /// <summary>
    /// Stable CLR type name for the module root type (used in generated type names).
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// CLR namespace for the generated module root type.
    /// When null/empty, the compiler falls back to "Modules" for local modules
    /// and "Packages" for npm package modules.
    /// </summary>
    public string? ClrNamespace { get; set; }

    /// <summary>
    /// CLR type name for the generated module root type.
    /// When null/empty, the compiler falls back to <see cref="Name"/>.
    /// </summary>
    public string? ClrTypeName { get; set; }

    /// <summary>
    /// True when this module originates from an npm package under node_modules.
    /// Package modules are emitted under a separate CLR namespace to avoid collisions.
    /// </summary>
    public bool IsPackageModule { get; set; }

    /// <summary>
    /// Compile-time resolved JavaScript module dependencies that should be loaded for this module.
    /// </summary>
    public List<ModuleDependency> Dependencies { get; } = new();

    /// <summary>
    /// Explicit module-record metadata extracted before static import/export lowering.
    /// This is used for graph-driven link/evaluate planning.
    /// This may remain null for legacy/common cases until the loader materializes a record.
    /// </summary>
    public ModuleRecord? ModuleRecord { get; set; }

    /// <summary>
    /// True when this module is compiled with native static ES module linking (direct compiler/runtime
    /// lowering of <c>import</c>/<c>export</c>) rather than the legacy source-rewrite path. Native
    /// eligibility requires static module syntax with no indirect (<c>export ... from</c>) or star
    /// (<c>export *</c>) export entries.
    /// </summary>
    public bool UsesNativeStaticEsm { get; set; }
    public bool UsesScriptSemantics { get; set; }
    internal bool UsesEvalScriptSemantics { get; set; }

    internal string? DeferredSyntaxError { get; set; }
    internal string? DeferredResolutionError { get; set; }
    internal string? JsonSource { get; set; }
    internal string? TextSource { get; set; }
    internal string? BytesSource { get; set; }
    internal bool IsDataOnly { get; set; }
    internal bool NeedsRawImportSources { get; set; }

    public SymbolTable? SymbolTable { get; set; }

    public Dictionary<Node, SourceSpan> DebugSequencePointOverrides { get; } = new(ReferenceEqualityComparer.Instance);
}

public sealed class ModuleDependency
{
    public required string Request { get; set; }

    public required string ResolvedPath { get; set; }

    public string? RequestedAliasModuleId { get; set; }

    public bool IsDynamicImport { get; init; }

    public bool IsEsModule { get; init; }

    public string? ImportType { get; init; }
}

public enum ModuleLinkPhase
{
    Unlinked,
    Linking,
    Linked,
    LinkError
}

public enum ModuleEvaluationPhase
{
    Unevaluated,
    Planned,
    Evaluating,
    Evaluated,
    EvaluationError
}

public enum ModuleImportKind
{
    SideEffect,
    Default,
    Named,
    Namespace
}

public enum ModuleExportKind
{
    Local,
    Default,
    Indirect,
    Star,
    Namespace
}

public sealed class ModuleRequestRecord
{
    public required string Specifier { get; set; }

    public required string ResolvedPath { get; set; }

    public string Phase { get; init; } = "None";

    public string? ImportType { get; init; }
}

public sealed class ModuleImportEntry
{
    public required ModuleImportKind Kind { get; set; }

    public required string ModuleRequest { get; set; }

    public string Phase { get; init; } = "None";

    public string? LocalName { get; set; }

    public string? ImportName { get; set; }

    public string? ImportType { get; init; }
}

public sealed class ModuleExportEntry
{
    public required ModuleExportKind Kind { get; set; }

    public required string ExportName { get; set; }

    public string Phase { get; init; } = "None";

    public string? ImportType { get; init; }

    public string? LocalName { get; set; }

    public string? ModuleRequest { get; set; }
}

public sealed class ModuleResolvedExport
{
    public required string ExportName { get; set; }

    public string? ImportType { get; init; }

    public required ModuleDefinition TargetModule { get; set; }

    public required string BindingName { get; set; }

    public required ModuleExportKind Kind { get; set; }
}

public sealed class ModuleRecord
{
    public List<ModuleRequestRecord> RequestedModules { get; } = new();

    public List<ModuleImportEntry> ImportEntries { get; } = new();

    public List<ModuleExportEntry> LocalExportEntries { get; } = new();

    public List<ModuleExportEntry> IndirectExportEntries { get; } = new();

    public List<ModuleExportEntry> StarExportEntries { get; } = new();

    public bool HasStaticModuleSyntax { get; set; }

    public Dictionary<string, ModuleResolvedExport> ResolvedExports { get; } = new(StringComparer.Ordinal);

    public List<string> LinkErrors { get; } = new();

    public ModuleLinkPhase LinkPhase { get; set; } = ModuleLinkPhase.Unlinked;

    public ModuleEvaluationPhase EvaluationPhase { get; set; } = ModuleEvaluationPhase.Unevaluated;

    public int EvaluationOrder { get; set; } = -1;

    public int EvaluationComponent { get; set; } = -1;
}

public sealed class Modules
{
    public required ModuleDefinition rootModule;

    public List<ModuleDefinition> EntryModules { get; } = [];

    public Dictionary<string, ModuleDefinition> _modules = new (
        OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
}
