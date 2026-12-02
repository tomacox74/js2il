using Acornima.Ast;
using System.Reflection;
using System.Linq;
using Jroc.Services;
using Jroc.Utilities;
using Microsoft.Extensions.Logging;

namespace Jroc.SymbolTables
{
    /// <summary>
    /// Builds a SymbolTable from a JavaScript AST.
    /// </summary>
    public partial class SymbolTableBuilder
    {
        public const string DefaultClassesNamespace = "Classes";

        // Track visited function expression nodes to avoid duplicating scopes when traversal
        // reaches the same AST node via multiple paths (explicit handling + reflective walk).
        private readonly HashSet<Node> _visitedArrowFunctions = new();
        private readonly HashSet<Node> _visitedFunctionExpressions = new();
        private readonly HashSet<Node> _visitedClasses = new();
        private readonly JavaScriptParser _parser = new();
        private readonly JavaScriptRuntime.IRuntimeIntrinsicCatalog _runtimeIntrinsicCatalog;
        private readonly ILogger<SymbolTableBuilder> _diagnosticLogger;
        private readonly bool _verbose;

        public SymbolTableBuilder()
            : this(
                new JavaScriptRuntime.RuntimeIntrinsicCatalog(),
                Microsoft.Extensions.Logging.Abstractions.NullLogger<SymbolTableBuilder>.Instance,
                verbose: false)
        {
        }

        public SymbolTableBuilder(JavaScriptRuntime.IRuntimeIntrinsicCatalog runtimeIntrinsicCatalog)
            : this(
                runtimeIntrinsicCatalog,
                Microsoft.Extensions.Logging.Abstractions.NullLogger<SymbolTableBuilder>.Instance,
                verbose: false)
        {
        }

        public SymbolTableBuilder(
            JavaScriptRuntime.IRuntimeIntrinsicCatalog runtimeIntrinsicCatalog,
            ILogger<SymbolTableBuilder>? diagnosticLogger,
            CompilerOptions options)
            : this(
                runtimeIntrinsicCatalog,
                diagnosticLogger,
                options?.Verbose ?? false)
        {
        }

        private SymbolTableBuilder(
            JavaScriptRuntime.IRuntimeIntrinsicCatalog runtimeIntrinsicCatalog,
            ILogger<SymbolTableBuilder>? diagnosticLogger,
            bool verbose)
        {
            _runtimeIntrinsicCatalog = runtimeIntrinsicCatalog ?? throw new ArgumentNullException(nameof(runtimeIntrinsicCatalog));
            _diagnosticLogger = diagnosticLogger
                ?? Microsoft.Extensions.Logging.Abstractions.NullLogger<SymbolTableBuilder>.Instance;
            _verbose = verbose;
        }

        private static string BuildClassRegistryNamespace(Scope globalScope, Scope currentScope, Node classNode, bool forceUniqueSuffix)
        {
            var baseNamespace = DefaultClassesNamespace + "." + globalScope.Name;
            if (!forceUniqueSuffix && currentScope.Kind == ScopeKind.Global)
            {
                return baseNamespace;
            }

            var loc = classNode.Location.Start;
            return $"{baseNamespace}.L{loc.Line}C{loc.Column + 1}";
        }

        private int _closureCounter = 0;
        private string? _currentAssignmentTarget = null;
        private string _currentModulePath = string.Empty;
        private int _activeWithDepth;
        private Dictionary<Node, Node>? _globalBindingParentMap;
        private readonly List<(Scope Scope, Node Site, Node Callee, IEnumerable<Node> Arguments)> _dynamicFunctionSites = new();

        private static BindingInfo? TryResolveBinding(Scope scope, string name)
        {
            var current = scope;
            while (current != null)
            {
                if (current.Bindings.TryGetValue(name, out var binding))
                {
                    return binding;
                }
                current = current.UsesGlobalScopeSemantics ? null : current.Parent;
            }

            return null;
        }

        private static void MarkWritten(Scope scope, string name)
        {
            var binding = TryResolveBinding(scope, name);
            if (binding == null)
            {
                // Ensure unresolved assignment/update targets are materialized as global bindings
                // before recording write metadata.
                binding = scope.FindSymbol(name).BindingInfo;
            }

            binding.HasWrite = true;
            binding.HasNonInitializationWrite = true;
        }

        private static bool IsIdentifierNamed(Node? node, string name)
            => node is Identifier identifier && string.Equals(identifier.Name, name, StringComparison.Ordinal);

        private static bool IsStringLiteral(Node? node, string value)
        {
            return node switch
            {
                StringLiteral stringLiteral => string.Equals(stringLiteral.Value, value, StringComparison.Ordinal),
                Literal literal when literal.Value is string literalValue => string.Equals(literalValue, value, StringComparison.Ordinal),
                _ => false
            };
        }

        private static bool ThisMayBeGlobal(Scope scope)
        {
            for (var current = scope; current != null; current = current.Parent)
            {
                if (current.Kind == ScopeKind.Function
                    && current.AstNode is not ArrowFunctionExpression)
                {
                    return current.Parent?.Kind != ScopeKind.Class;
                }

                if (current.Kind == ScopeKind.Class)
                {
                    return false;
                }
            }

            return true;
        }

        private void BuildStrictIdentityOperand(Scope globalScope, Node operand, Scope currentScope)
        {
            switch (operand)
            {
                case ParenthesizedExpression parenthesized:
                    BuildStrictIdentityOperand(globalScope, parenthesized.Expression, currentScope);
                    break;
                case ThisExpression:
                    if (currentScope.Kind == ScopeKind.Global)
                    {
                        currentScope.UsesGlobalThisValue = true;
                    }
                    break;
                case Identifier { Name: "globalThis" }:
                    if (currentScope.Kind == ScopeKind.Global)
                    {
                        currentScope.UsesGlobalThisValue = true;
                    }
                    break;
                case Identifier { Name: "global" }:
                    break;
                default:
                    BuildScopeRecursive(globalScope, operand, currentScope);
                    break;
            }
        }

        private static bool TryGetDirectGlobalObjectProperty(Scope scope, Node? node, out string propertyName)
        {
            propertyName = "";
            if (node is not MemberExpression member
                || (member.Object is not Identifier { Name: "globalThis" or "global" }
                    && (member.Object is not ThisExpression || !ThisMayBeGlobal(scope))))
            {
                return false;
            }

            if (!member.Computed && member.Property is Identifier identifier)
            {
                propertyName = identifier.Name;
                return true;
            }

            if (member.Computed && member.Property is StringLiteral literal)
            {
                propertyName = literal.Value;
                return true;
            }

            return false;
        }

        private static readonly string[] StabilityTrackedGlobalObjects = ["Math", "console"];

        private static bool IsKnownGlobalThisObjectExpression(Node? node, string globalName)
        {
            return node is MemberExpression member
                && IsIdentifierNamed(member.Object, "globalThis")
                && ((!member.Computed && IsIdentifierNamed(member.Property, globalName))
                    || (member.Computed && IsStringLiteral(member.Property, globalName)));
        }

        private static bool IsKnownGlobalObjectExpression(Node? node, string globalName)
            => IsIdentifierNamed(node, globalName) || IsKnownGlobalThisObjectExpression(node, globalName);

        private static bool IsKnownGlobalObjectMemberExpression(Node? node, string globalName)
            => node is MemberExpression member && IsKnownGlobalObjectExpression(member.Object, globalName);

        private static bool IsGlobalObjectMutationTarget(Node? node, string globalName)
            => IsKnownGlobalObjectExpression(node, globalName) || IsKnownGlobalObjectMemberExpression(node, globalName);

        private static bool ExpressionExposesGlobalObject(Node? node, string globalName)
        {
            switch (node)
            {
                case null:
                    return false;
                case ParenthesizedExpression parenthesized:
                    return ExpressionExposesGlobalObject(parenthesized.Expression, globalName);
                case Identifier identifier:
                    return string.Equals(identifier.Name, globalName, StringComparison.Ordinal);
                case MemberExpression member:
                    if (IsKnownGlobalThisObjectExpression(member, globalName))
                    {
                        return true;
                    }

                    if (IsKnownGlobalObjectMemberExpression(member, globalName))
                    {
                        return member.Computed && ExpressionExposesGlobalObject(member.Property, globalName);
                    }

                    return ExpressionExposesGlobalObject(member.Object, globalName)
                        || (member.Computed && ExpressionExposesGlobalObject(member.Property, globalName));
                case CallExpression call:
                    return ExpressionExposesGlobalObject(call.Callee, globalName)
                        || call.Arguments.Any(arg => ExpressionExposesGlobalObject(arg as Node, globalName));
                case NewExpression newExpression:
                    return ExpressionExposesGlobalObject(newExpression.Callee, globalName)
                        || newExpression.Arguments.Any(arg => ExpressionExposesGlobalObject(arg as Node, globalName));
                case AssignmentExpression assignment:
                    return ExpressionExposesGlobalObject(assignment.Right, globalName);
                case BinaryExpression binary:
                    return ExpressionExposesGlobalObject(binary.Left, globalName)
                        || ExpressionExposesGlobalObject(binary.Right, globalName);
                case ConditionalExpression conditional:
                    return ExpressionExposesGlobalObject(conditional.Test, globalName)
                        || ExpressionExposesGlobalObject(conditional.Consequent, globalName)
                        || ExpressionExposesGlobalObject(conditional.Alternate, globalName);
                case UnaryExpression unary:
                    return ExpressionExposesGlobalObject(unary.Argument, globalName);
                case AwaitExpression awaitExpression:
                    return ExpressionExposesGlobalObject(awaitExpression.Argument, globalName);
                case YieldExpression yieldExpression:
                    return ExpressionExposesGlobalObject(yieldExpression.Argument, globalName);
                case SequenceExpression sequence:
                    return sequence.Expressions.Any(expression => ExpressionExposesGlobalObject(expression, globalName));
                case SpreadElement spread:
                    return ExpressionExposesGlobalObject(spread.Argument, globalName);
                case ArrayExpression array:
                    return array.Elements.Any(element => ExpressionExposesGlobalObject(element as Node, globalName));
                case ObjectExpression objectExpression:
                    return objectExpression.Properties.Any(prop => ExpressionExposesGlobalObject(prop as Node, globalName));
                case Property property:
                    return (property.Computed && ExpressionExposesGlobalObject(property.Key as Node, globalName))
                        || ExpressionExposesGlobalObject(property.Value as Node, globalName);
                default:
                    return false;
            }
        }

        private static bool CallMayMutateOrExposeGlobalObject(CallExpression callExpr, string globalName)
        {
            if (callExpr.Arguments.Any(arg => ExpressionExposesGlobalObject(arg as Node, globalName)))
            {
                return true;
            }

            if (callExpr.Arguments.Count >= 2
                && IsIdentifierNamed(callExpr.Arguments[0] as Node, "globalThis")
                && IsStringLiteral(callExpr.Arguments[1] as Node, globalName))
            {
                return true;
            }

            return false;
        }

        private static void MarkExposedStabilityTrackedGlobalObjects(Scope scope, Node? expression)
        {
            foreach (var globalName in StabilityTrackedGlobalObjects)
            {
                if (ExpressionExposesGlobalObject(expression, globalName))
                {
                    MarkWritten(scope, globalName);
                }
            }
        }

        private static bool MarkStabilityTrackedGlobalObjectMutation(Scope scope, Node? target)
        {
            var marked = false;
            foreach (var globalName in StabilityTrackedGlobalObjects)
            {
                if (IsGlobalObjectMutationTarget(target, globalName))
                {
                    MarkWritten(scope, globalName);
                    marked = true;
                }
            }

            return marked;
        }

        private static void MarkStabilityTrackedGlobalObjectsExposedByCall(Scope scope, CallExpression call)
        {
            foreach (var globalName in StabilityTrackedGlobalObjects)
            {
                if (CallMayMutateOrExposeGlobalObject(call, globalName))
                {
                    MarkWritten(scope, globalName);
                }
            }
        }

        private bool TryBuildDirectEvalLiteralScope(Scope globalScope, Scope currentScope, CallExpression callExpr)
        {
            if (callExpr.Callee is not Identifier { Name: "eval" }
                || callExpr.Arguments.Count != 1
                || callExpr.Arguments[0] is not StringLiteral stringLiteral)
            {
                return false;
            }

            var evalProgram = _parser.ParseJavaScript(stringLiteral.Value, $"{_currentModulePath}:eval");
            var wasBuildingInlineEval = _buildingInlineEvalScope;
            _buildingInlineEvalScope = true;
            try
            {
                BuildScopeRecursive(globalScope, evalProgram, currentScope);
            }
            finally
            {
                _buildingInlineEvalScope = wasBuildingInlineEval;
            }
            return true;
        }

        public void Build(ModuleDefinition module)
        {
            _globalBindingParentMap = null;
            _dynamicFunctionSites.Clear();
            _annexBFunctionCandidates.Clear();
            _allowAnnexBFunctions = !module.UsesNativeStaticEsm
                && module.Ast is not Acornima.Ast.Module
                && module.ModuleRecord?.HasStaticModuleSyntax != true;
            _currentModulePath = module.Path;
            var globalScope = new Scope(module.Name, ScopeKind.Global, null, module.Ast)
            {
                ModuleId = module.ModuleId,
                ModulePath = module.Path,
                UsesScriptSemantics = module.UsesScriptSemantics,
                UsesEvalScriptSemantics = module.UsesEvalScriptSemantics
            };
            globalScope.UsesGlobalEvalDeclarations = module.UsesEvalScriptSemantics
                && !ArgumentsObjectSemantics.IsStrictScope(globalScope);

            foreach (var (node, span) in module.DebugSequencePointOverrides)
            {
                globalScope.DebugSequencePointOverrides[node] = span;
            }

            if (!module.UsesScriptSemantics)
            {
                AddModuleBuiltInParameters(globalScope, module.Ast);
            }

            var topLevelAwaitCount = CountAwaitExpressions(module.Ast);
            if (topLevelAwaitCount > 0)
            {
                globalScope.IsAsync = true;
                globalScope.AwaitPointCount = topLevelAwaitCount;
            }

            BuildScopeRecursive(globalScope, module.Ast, globalScope);
            for (var i = 0; i < _dynamicFunctionSites.Count; i++)
            {
                var site = _dynamicFunctionSites[i];
                TryCreateDynamicFunctionScope(globalScope, site.Scope, site.Site, site.Callee, site.Arguments);
            }
            _globalBindingParentMap = null;
            if (module.UsesNativeStaticEsm)
            {
                ApplyNativeEsmBindings(globalScope, module);
            }
            AddAnnexBFunctionBindings();
            _analysisCache = new ScopeAnalysisCache();
            try
            {
                AnalyzeFreeVariables(globalScope);
                MarkCapturedVariables(globalScope);
                AnalyzeCallableMaterialization(globalScope);
                if (module.UsesNativeStaticEsm)
                {
                    FixupNativeEsmExportedCallables(globalScope);
                }
                AnalyzeRuntimeTemporalDeadZoneChecks(globalScope);
                AnalyzeCompileTimeConstants(globalScope);

                InferTypesToFixedPoint(globalScope);

                foreach (var binding in globalScope.Bindings.Values.Where(binding => binding.IsScriptGlobalBinding))
                {
                    binding.IsStableType = false;
                    binding.ClrType = null;
                    binding.CanUseUnboxedLocal = false;
                    binding.IsCompileTimeConstant = false;
                }

                module.SymbolTable = new SymbolTable(globalScope);
            }
            finally
            {
                _analysisCache = null;
            }
        }

        private void AddModuleBuiltInParameters(Scope globalScope, Node astNode)
        {
            // Add built-in parameters for module system using shared ModuleParameters definition
            foreach (var param in JavaScriptRuntime.Modules.CommonJS.ModuleParameters.Parameters)
            {
                var bindingKind = param.IsConst ? BindingKind.Const : BindingKind.Var;
                globalScope.Bindings[param.Name] = new BindingInfo(param.Name, bindingKind, globalScope, astNode);
                globalScope.Parameters.Add(param.Name);
            }
        }

        /// <summary>
        /// Second pass for native static ES modules. Runs after the normal scope build (so declared
        /// exports already have bindings) and before free-variable/capture analysis. It:
        /// <list type="bullet">
        /// <item>flags exported local bindings with their runtime export cell identity,</item>
        /// <item>creates hidden module-scope bindings that hold required source module objects,</item>
        /// <item>creates local import bindings (named reads are intercepted; default/namespace bindings
        /// are initialized once), and</item>
        /// <item>records an ordered <see cref="EsModuleLinkPlan"/> consumed by the lowerer prologue.</item>
        /// </list>
        /// </summary>
        private void ApplyNativeEsmBindings(Scope globalScope, ModuleDefinition module)
        {
            var record = module.ModuleRecord;
            if (record == null)
            {
                return;
            }

            var plan = new EsModuleLinkPlan { ModuleId = module.ModuleId };
            globalScope.EsModuleLink = plan;

            // 1. Imports: one hidden source binding per distinct specifier, plus per-specifier local bindings.
            var sourceBindingBySpecifier = new Dictionary<(string Specifier, string Phase, string? Type), BindingInfo>();

            BindingInfo GetOrCreateSourceBinding(
                string specifier,
                Node declarationNode,
                string? importType = null,
                string? phaseOverride = null)
            {
                var phase = phaseOverride ?? ModuleRequestSyntax.GetPhase(declarationNode);
                importType ??= ModuleRequestSyntax.GetImportType(declarationNode);
                var key = (specifier, phase, importType);
                if (sourceBindingBySpecifier.TryGetValue(key, out var existing))
                {
                    return existing;
                }

                var sourceBinding = new BindingInfo(
                    phase == "None" && importType is null
                        ? EsModuleNames.SourceBindingName(specifier)
                        : $"*esm-{phase}-{importType}-src:{specifier}",
                    BindingKind.Const,
                    globalScope,
                    declarationNode)
                {
                    // Written once in the prologue and read from nested functions (live named imports),
                    // so it must live on the module scope instance.
                    IsCaptured = true,
                    HasWrite = true
                };
                globalScope.Bindings[sourceBinding.Name] = sourceBinding;
                sourceBindingBySpecifier[key] = sourceBinding;
                plan.Requires.Add(new EsModuleSourceRequire
                {
                    Specifier = specifier,
                    SourceBinding = sourceBinding,
                    Phase = phase,
                    ImportType = importType
                });
                return sourceBinding;
            }

            void CreateImportLocal(string localName, Node declarationNode, BindingInfo sourceBinding, EsModuleImportKind kind, string? importName)
            {
                var localBinding = new BindingInfo(localName, BindingKind.Const, globalScope, declarationNode)
                {
                    EsModuleImport = new EsModuleImportBinding
                    {
                        SourceModuleBinding = sourceBinding,
                        Kind = kind,
                        ImportName = importName
                    }
                };
                globalScope.Bindings[localName] = localBinding;

                if (kind == EsModuleImportKind.Namespace)
                {
                    // Namespace imports hold a stable object; value imports are read live.
                    localBinding.HasWrite = true;
                    plan.ImportInits.Add(new EsModuleImportInit
                    {
                        LocalBinding = localBinding,
                        SourceBinding = sourceBinding,
                        Kind = kind
                    });
                }
            }

            // Establish source module require order following source order of all module-request-bearing
            // declarations (imports, `export ... from`, `export *`, `export * as`). ECMA-262 evaluates
            // dependencies in `[[RequestedModules]]` (source) order, so seed the shared source bindings
            // here before the per-declaration passes below reuse them.
            foreach (var statement in module.Ast.Body)
            {
                switch (statement)
                {
                    case ImportDeclaration { Source: StringLiteral importSource } importDeclaration:
                        GetOrCreateSourceBinding(importSource.Value, importDeclaration);
                        break;
                    case ExportNamedDeclaration { Source: StringLiteral exportSource } exportFrom:
                        GetOrCreateSourceBinding(exportSource.Value, exportFrom);
                        break;
                    case ExportAllDeclaration { Source: StringLiteral exportAllSource } exportAll:
                        GetOrCreateSourceBinding(exportAllSource.Value, exportAll);
                        break;
                }
            }

            foreach (var statement in module.Ast.Body)
            {
                if (statement is not ImportDeclaration { Source: StringLiteral sourceLiteral } importDeclaration)
                {
                    continue;
                }

                var specifier = sourceLiteral.Value;
                var sourceBinding = GetOrCreateSourceBinding(specifier, importDeclaration);

                foreach (var specifierNode in importDeclaration.Specifiers)
                {
                    switch (specifierNode)
                    {
                        case ImportDefaultSpecifier { Local: Identifier defaultLocal }:
                            CreateImportLocal(defaultLocal.Name, specifierNode, sourceBinding, EsModuleImportKind.Default, importName: null);
                            break;
                        case ImportNamespaceSpecifier { Local: Identifier namespaceLocal }:
                            CreateImportLocal(namespaceLocal.Name, specifierNode, sourceBinding, EsModuleImportKind.Namespace, importName: null);
                            break;
                        case ImportSpecifier { Local: Identifier importLocal } importSpecifier:
                            CreateImportLocal(importLocal.Name, specifierNode, sourceBinding, EsModuleImportKind.Named, GetExportName(importSpecifier.Imported));
                            break;
                    }
                }
            }

            // 2. Exports: flag the backing local binding (creating a synthetic *default* for expression defaults).
            // Anonymous `export default function/class` declarations were already bound by the scope builder
            // under a synthetic Closure{N}/Class{N} name; resolve that binding by its declaration node.
            var anonymousDefaultBinding = TryResolveAnonymousDefaultBinding(globalScope, module.Ast);
            var seenExportNames = new HashSet<string>(StringComparer.Ordinal);
            foreach (var exportEntry in record.LocalExportEntries)
            {
                var exportName = exportEntry.ExportName;
                var localName = exportEntry.LocalName ?? exportName;

                // Re-export of a named import (`export { imported as exported }`): a named import never
                // writes its own binding cell, so forward the export live to the source module instead of
                // installing a cell-backed local export.
                if (globalScope.Bindings.TryGetValue(localName, out var reexportCandidate)
                    && reexportCandidate.EsModuleImport is { Kind: EsModuleImportKind.Named } reexportImport)
                {
                    plan.Reexports.Add(new EsModuleReexport
                    {
                        ExportName = exportName,
                        SourceBinding = reexportImport.SourceModuleBinding,
                        ImportName = reexportImport.ImportName ?? localName
                    });
                    continue;
                }

                if (seenExportNames.Add(exportName))
                {
                    plan.LocalExportNames.Add(exportName);
                }

                if (!globalScope.Bindings.TryGetValue(localName, out var localBinding))
                {
                    if (exportEntry.Kind == ModuleExportKind.Default && anonymousDefaultBinding != null)
                    {
                        // `export default function () {}` / `export default class {}`: the anonymous
                        // declaration's own synthetic binding backs the default export cell.
                        localBinding = anonymousDefaultBinding;
                    }
                    else if (exportEntry.Kind == ModuleExportKind.Default)
                    {
                        // `export default <expression>`: create the synthetic binding that receives the value.
                        localBinding = new BindingInfo(EsModuleNames.SyntheticDefault, BindingKind.Const, globalScope, module.Ast);
                        globalScope.Bindings[EsModuleNames.SyntheticDefault] = localBinding;
                    }
                    else
                    {
                        continue;
                    }
                }

                localBinding.EsModuleExports ??= new List<EsModuleExportBinding>();
                if (!localBinding.EsModuleExports.Any(existing => string.Equals(existing.ExportName, exportName, StringComparison.Ordinal)))
                {
                    localBinding.EsModuleExports.Add(new EsModuleExportBinding
                    {
                        ModuleId = module.ModuleId,
                        ExportName = exportName
                    });
                }
            }

            // 3. Indirect exports (`export { x as y } from "mod"`) and namespace re-exports
            // (`export * as ns from "mod"`). Both require the source module and install a live accessor
            // on the exports object; neither writes a local binding cell.
            foreach (var indirectExport in record.IndirectExportEntries)
            {
                if (string.IsNullOrEmpty(indirectExport.ModuleRequest))
                {
                    continue;
                }

                var sourceBinding = GetOrCreateSourceBinding(
                    indirectExport.ModuleRequest!,
                    module.Ast,
                    indirectExport.ImportType,
                    indirectExport.Phase);
                if (indirectExport.Kind == ModuleExportKind.Namespace)
                {
                    plan.NamespaceReexports.Add(new EsModuleNamespaceReexport
                    {
                        ExportName = indirectExport.ExportName,
                        SourceBinding = sourceBinding
                    });
                }
                else
                {
                    plan.Reexports.Add(new EsModuleReexport
                    {
                        ExportName = indirectExport.ExportName,
                        SourceBinding = sourceBinding,
                        ImportName = indirectExport.LocalName ?? indirectExport.ExportName
                    });
                }
            }

            // 4. Star re-exports (`export * from "mod"`): require the source module and, at initialization,
            // forward its own enumerable keys (except `default` and names already exported locally).
            foreach (var starExport in record.StarExportEntries)
            {
                if (string.IsNullOrEmpty(starExport.ModuleRequest))
                {
                    continue;
                }

                var sourceBinding = GetOrCreateSourceBinding(starExport.ModuleRequest!, module.Ast, starExport.ImportType);
                plan.StarReexports.Add(new EsModuleStarReexport { SourceBinding = sourceBinding });
            }
        }

        /// <summary>
        /// Resolves the synthetic binding created for an anonymous <c>export default function () {}</c> or
        /// <c>export default class {}</c> declaration (bound by the scope builder under a
        /// <c>Closure{N}</c>/<c>Class{N}</c> name). Returns null when the module has no anonymous default.
        /// </summary>
        private static BindingInfo? TryResolveAnonymousDefaultBinding(Scope globalScope, Acornima.Ast.Program ast)
        {
            foreach (var statement in ast.Body)
            {
                if (statement is not ExportDefaultDeclaration exportDefault
                    || exportDefault.Declaration is not (FunctionDeclaration { Id: null } or ClassDeclaration { Id: null }))
                {
                    continue;
                }

                var declarationNode = (Node)exportDefault.Declaration;
                foreach (var binding in globalScope.Bindings.Values)
                {
                    if (ReferenceEquals(binding.DeclarationNode, declarationNode))
                    {
                        return binding;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Exported bindings escape via the runtime export cell, so any callable export that
        /// callable-materialization analysis proved direct-only must still be materialized as a value.
        /// </summary>
        private void FixupNativeEsmExportedCallables(Scope globalScope)
        {
            foreach (var binding in globalScope.Bindings.Values)
            {
                if (binding.EsModuleExports == null)
                {
                    continue;
                }

                if (binding.CallableMaterialization?.Kind == CallableMaterializationKind.DirectOnly)
                {
                    binding.CallableMaterialization = CallableMaterializationDecision.UnboundEvaluation;
                }
            }
        }

        private static string GetExportName(Expression expression)
            => expression switch
            {
                Identifier identifier => identifier.Name,
                StringLiteral stringLiteral => stringLiteral.Value,
                _ => expression.ToString() ?? string.Empty
            };

        private void TryCreateDynamicFunctionScope(
            Scope globalScope,
            Scope currentScope,
            Node siteNode,
            Node calleeId,
            IEnumerable<Node> arguments)
        {
            Node? ResolveDynamicSource(string name)
            {
                var declaration = TryResolveBinding(currentScope, name)?.DeclarationNode;
                return declaration is VariableDeclarator variable ? variable.Init ?? (Node)variable : declaration;
            }
            if (!DynamicFunctionSupport.TryGetFunctionConstructorKind(calleeId, ResolveDynamicSource, out var generator, out var async))
            {
                return;
            }

            if (currentScope.Children.Any(child => ReferenceEquals(child.SyntheticOriginatingNode, siteNode)))
            {
                return;
            }

            if (!DynamicFunctionSupport.TryGetStaticStringArguments(
                    DynamicFunctionSupport.GetSourceArguments(calleeId, arguments),
                    ResolveDynamicSource,
                    out var literalArgs))
            {
                return;
            }

            var loc = siteNode.Location.Start;
            if (!DynamicFunctionSupport.TryParseFunctionExpression(
                    _parser,
                    _currentModulePath,
                    literalArgs,
                    loc.Line,
                    loc.Column,
                    out var parsedFunctionExpr,
                    out _,
                    createFactory: true,
                    generator: generator,
                    async: async)
                || parsedFunctionExpr == null)
            {
                return;
            }

            _visitedFunctionExpressions.Add(parsedFunctionExpr);

            var baseScopeName = DynamicFunctionSupport.GetScopeName(siteNode);
            var scopeName = baseScopeName;
            var suffix = 2;
            while (currentScope.Children.Any(child => string.Equals(child.Name, scopeName, StringComparison.Ordinal)))
            {
                scopeName = $"{baseScopeName}_{suffix++}";
            }

            var dynamicScope = new Scope(scopeName, ScopeKind.Function, currentScope, parsedFunctionExpr)
            {
                SyntheticOriginatingNode = siteNode,
                UsesGlobalScopeSemantics = true,
                IsAsync = parsedFunctionExpr.Async,
                IsGenerator = parsedFunctionExpr.Generator
            };

            if (dynamicScope.IsAsync)
            {
                dynamicScope.AwaitPointCount = CountAwaitExpressions(parsedFunctionExpr.Body, parsedFunctionExpr.Generator);
            }

            if (dynamicScope.IsGenerator)
            {
                dynamicScope.YieldPointCount = CountYieldExpressions(parsedFunctionExpr.Body);
            }

            BindObjectPatternParameters(parsedFunctionExpr.Params, dynamicScope);

            if (dynamicScope.IsGenerator)
            {
                foreach (var p in dynamicScope.Parameters.Where(dynamicScope.Bindings.ContainsKey))
                {
                    dynamicScope.Bindings[p].IsCaptured = true;
                }

                foreach (var p in dynamicScope.DestructuredParameters.Where(dynamicScope.Bindings.ContainsKey))
                {
                    dynamicScope.Bindings[p].IsCaptured = true;
                }
            }

            if (parsedFunctionExpr.Body is BlockStatement functionBlock)
            {
                foreach (var statement in functionBlock.Body)
                {
                    BuildScopeRecursive(globalScope, statement, dynamicScope);
                }
            }
            else
            {
                BuildScopeRecursive(globalScope, parsedFunctionExpr.Body, dynamicScope);
            }

            foreach (var generatedFunction in dynamicScope.Children.Where(child => child.Kind == ScopeKind.Function))
            {
                generatedFunction.UsesGlobalScopeSemantics = true;
            }
            AddImplicitArgumentsBinding(dynamicScope);
        }

        /// <summary>
        /// Recursively checks if an AST node contains any identifier that isn't in the local variables set.
        /// Stops at nested function boundaries.
        /// </summary>
        private static void CollectBindingNames(Node pattern, HashSet<string> names)
        {
            switch (pattern)
            {
                case Identifier id:
                    names.Add(id.Name);
                    return;
                case AssignmentPattern assignment:
                    CollectBindingNames(assignment.Left, names);
                    return;
                case RestElement rest:
                    CollectBindingNames(rest.Argument, names);
                    return;
                case ObjectPattern obj:
                    foreach (var property in obj.Properties)
                    {
                        if (property is Property prop)
                        {
                            CollectBindingNames(prop.Value, names);
                        }
                        else if (property is RestElement restProperty)
                        {
                            CollectBindingNames(restProperty.Argument, names);
                        }
                    }
                    return;
                case ArrayPattern array:
                    foreach (var element in array.Elements)
                    {
                        if (element != null)
                        {
                            CollectBindingNames(element, names);
                        }
                    }
                    return;
            }
        }

        private bool ContainsFreeVariable(Node? node, HashSet<string> localVariables)
        {
            if (node == null) return false;

            switch (node)
            {
                case Identifier id:
                    // Check if this identifier is not local and not a known global intrinsic
                    return !localVariables.Contains(id.Name) && !IsKnownGlobalIntrinsic(id.Name);

                case VariableDeclaration vd:
                    // Add declared variables to local set for subsequent analysis
                    var newLocals = new HashSet<string>(localVariables);
                    foreach (var decl in vd.Declarations)
                    {
                        if (decl.Id is Identifier vid)
                        {
                            newLocals.Add(vid.Name);
                        }
                    }
                    // Check initializers with updated local set
                    foreach (var decl in vd.Declarations)
                    {
                        if (ContainsFreeVariable(decl.Init, newLocals)) return true;
                    }
                    return false;

                case BlockStatement bs:
                    return bs.Body.Any(stmt => ContainsFreeVariable(stmt, localVariables));

                case ExpressionStatement es:
                    return ContainsFreeVariable(es.Expression, localVariables);

                case ReturnStatement rs:
                    return ContainsFreeVariable(rs.Argument, localVariables);

                case ThrowStatement ts:
                    return ContainsFreeVariable(ts.Argument, localVariables);

                case TryStatement ts:
                    return ContainsFreeVariable(ts.Block, localVariables) ||
                           ContainsFreeVariable(ts.Handler, localVariables) ||
                           ContainsFreeVariable(ts.Finalizer, localVariables);

                case CatchClause cc:
                    // catch (e) { ... } introduces a new local binding for the catch parameter.
                    var catchLocals = new HashSet<string>(localVariables);
                    if (cc.Param is Identifier catchId)
                    {
                        catchLocals.Add(catchId.Name);
                    }
                    return ContainsFreeVariable(cc.Body, catchLocals);

                case IfStatement ifs:
                    return ContainsFreeVariable(ifs.Test, localVariables) ||
                           ContainsFreeVariable(ifs.Consequent, localVariables) ||
                           ContainsFreeVariable(ifs.Alternate, localVariables);

                case ForStatement fs:
                    return ContainsFreeVariable(fs.Init as Node, localVariables) ||
                           ContainsFreeVariable(fs.Test, localVariables) ||
                           ContainsFreeVariable(fs.Update, localVariables) ||
                           ContainsFreeVariable(fs.Body, localVariables);

                case ForOfStatement forOf:
                {
                    // for (const x of iterable) { ... }
                    // The iteration variable is in scope for the loop body.
                    var loopLocals = new HashSet<string>(localVariables);
                    if (forOf.Left is VariableDeclaration forOfDecl)
                    {
                        foreach (var decl in forOfDecl.Declarations)
                        {
                            CollectBindingNames(decl.Id, loopLocals);
                        }
                        return forOfDecl.Declarations.Any(decl => ContainsFreeVariable(decl.Id, loopLocals)) ||
                               ContainsFreeVariable(forOf.Right, localVariables) ||
                               ContainsFreeVariable(forOf.Body, loopLocals);
                    }

                    return ContainsFreeVariable(forOf.Left as Node, localVariables) ||
                           ContainsFreeVariable(forOf.Right, localVariables) ||
                           ContainsFreeVariable(forOf.Body, localVariables);
                }

                case ForInStatement forIn:
                {
                    // for (const k in obj) { ... }
                    var loopLocals = new HashSet<string>(localVariables);
                    if (forIn.Left is VariableDeclaration forInDecl)
                    {
                        foreach (var decl in forInDecl.Declarations)
                        {
                            CollectBindingNames(decl.Id, loopLocals);
                        }
                        return forInDecl.Declarations.Any(decl => ContainsFreeVariable(decl.Id, loopLocals)
                                   || ContainsFreeVariable(decl.Init, loopLocals)) ||
                               ContainsFreeVariable(forIn.Right, localVariables) ||
                               ContainsFreeVariable(forIn.Body, loopLocals);
                    }

                    return ContainsFreeVariable(forIn.Left as Node, localVariables) ||
                           ContainsFreeVariable(forIn.Right, localVariables) ||
                           ContainsFreeVariable(forIn.Body, localVariables);
                }

                case WithStatement withStatement:
                    return ContainsFreeVariable(withStatement.Object, localVariables) ||
                           ContainsFreeVariable(withStatement.Body, localVariables);

                case WhileStatement ws:
                    return ContainsFreeVariable(ws.Test, localVariables) ||
                           ContainsFreeVariable(ws.Body, localVariables);

                case DoWhileStatement dws:
                    return ContainsFreeVariable(dws.Body, localVariables) ||
                           ContainsFreeVariable(dws.Test, localVariables);

                case SwitchStatement ss:
                    return ContainsFreeVariable(ss.Discriminant, localVariables) ||
                           ss.Cases.Any(c => ContainsFreeVariable(c, localVariables));

                case SwitchCase sc:
                    if (ContainsFreeVariable(sc.Test, localVariables))
                    {
                        return true;
                    }
                    return sc.Consequent.Any(stmt => ContainsFreeVariable(stmt, localVariables));

                case LabeledStatement labeled:
                    // Labels do not introduce bindings; traverse into the labeled body.
                    return ContainsFreeVariable(labeled.Body, localVariables);

                case BinaryExpression be:
                    return ContainsFreeVariable(be.Left, localVariables) ||
                           ContainsFreeVariable(be.Right, localVariables);

                case UpdateExpression upe:
                    return ContainsFreeVariable(upe.Argument, localVariables);

                case UnaryExpression ue:
                    return ContainsFreeVariable(ue.Argument, localVariables);

                case SequenceExpression se:
                    return se.Expressions.Any(expr => ContainsFreeVariable(expr, localVariables));

                case CallExpression ce:
                    return ContainsFreeVariable(ce.Callee, localVariables) ||
                           ce.Arguments.Any(arg => ContainsFreeVariable(arg as Node, localVariables));

                case NewExpression ne:
                    return ContainsFreeVariable(ne.Callee, localVariables) ||
                           ne.Arguments.Any(arg => ContainsFreeVariable(arg as Node, localVariables));

                case MemberExpression me:
                    return ContainsFreeVariable(me.Object, localVariables) ||
                           (me.Computed && ContainsFreeVariable(me.Property as Node, localVariables));

                case AssignmentExpression ae:
                    return ContainsFreeVariable(ae.Left, localVariables) ||
                           ContainsFreeVariable(ae.Right, localVariables);

                case ConditionalExpression ce:
                    return ContainsFreeVariable(ce.Test, localVariables) ||
                           ContainsFreeVariable(ce.Consequent, localVariables) ||
                           ContainsFreeVariable(ce.Alternate, localVariables);

                case ArrayExpression arr:
                    return arr.Elements.Any(elem => ContainsFreeVariable(elem as Node, localVariables));

                case ObjectExpression obj:
                    return obj.Properties.Any(prop => ContainsFreeVariable(prop, localVariables));

                case Property prop:
                    return ContainsFreeVariable(prop.Key as Node, localVariables) ||
                           ContainsFreeVariable(prop.Value as Node, localVariables);

                case SpreadElement se:
                    return ContainsFreeVariable(se.Argument, localVariables);

                case MethodDefinition md:
                    return ContainsFreeVariable(md.Key as Node, localVariables) ||
                           ContainsFreeVariable(md.Value as Node, localVariables);

                case TemplateLiteral tl:
                    // Template strings: only expressions can reference variables (quasis are raw text)
                    return tl.Expressions.Any(expr => ContainsFreeVariable(expr as Node, localVariables));

                case TaggedTemplateExpression tte:
                    return ContainsFreeVariable(tte.Tag, localVariables) ||
                           ContainsFreeVariable(tte.Quasi, localVariables);

                // Classes: check method bodies for free variable references
                case ClassDeclaration classDecl:
                    if (classDecl.Decorators.Any(decorator =>
                            ContainsFreeVariable(decorator.Expression, localVariables)))
                    {
                        return true;
                    }
                    foreach (var element in classDecl.Body.Body)
                    {
                        if (element is MethodDefinition mdef && mdef.Value is FunctionExpression mfunc)
                        {
                            if (mdef.Computed && ContainsFreeVariable(mdef.Key as Node, localVariables))
                            {
                                return true;
                            }

                            // Build local variables set for this method (includes parameters)
                            var methodLocals = new HashSet<string>(localVariables);
                            foreach (var param in mfunc.Params)
                            {
                                if (param is Identifier pid)
                                {
                                    methodLocals.Add(pid.Name);
                                }
                            }
                            
                            // Check method body for free variables
                            if (mfunc.Body is BlockStatement mblock)
                            {
                                foreach (var stmt in mblock.Body)
                                {
                                    if (ContainsFreeVariable(stmt, methodLocals))
                                    {
                                        return true;
                                    }
                                }
                            }
                        }
                        else if (element is PropertyDefinition propDef)
                        {
                            if (propDef.Computed && ContainsFreeVariable(propDef.Key as Node, localVariables))
                            {
                                return true;
                            }

                            // Check field initializer expressions (instance or static fields)
                            if (propDef.Value != null && ContainsFreeVariable(propDef.Value, localVariables))
                            {
                                return true;
                            }
                        }
                    }
                    return false;

                case ClassExpression classExpr:
                    if (classExpr.Decorators.Any(decorator =>
                            ContainsFreeVariable(decorator.Expression, localVariables)))
                    {
                        return true;
                    }
                    foreach (var element in classExpr.Body.Body)
                    {
                        if (element is MethodDefinition mdef && mdef.Value is FunctionExpression mfunc)
                        {
                            if (mdef.Computed && ContainsFreeVariable(mdef.Key as Node, localVariables))
                            {
                                return true;
                            }

                            var methodLocals = new HashSet<string>(localVariables);
                            foreach (var param in mfunc.Params)
                            {
                                if (param is Identifier pid)
                                {
                                    methodLocals.Add(pid.Name);
                                }
                            }

                            if (mfunc.Body is BlockStatement mblock)
                            {
                                foreach (var stmt in mblock.Body)
                                {
                                    if (ContainsFreeVariable(stmt, methodLocals))
                                    {
                                        return true;
                                    }
                                }
                            }
                        }
                        else if (element is PropertyDefinition propDef)
                        {
                            if (propDef.Computed && ContainsFreeVariable(propDef.Key as Node, localVariables))
                            {
                                return true;
                            }

                            if (propDef.Value != null && ContainsFreeVariable(propDef.Value, localVariables))
                            {
                                return true;
                            }
                        }
                    }
                    return false;

                // Stop at nested function boundaries - they have their own scope
                case FunctionExpression:
                case FunctionDeclaration:
                case ArrowFunctionExpression:
                    return false;

                default:
                    // For unknown node types, conservatively return false
                    return false;
            }
        }

        /// <summary>
        /// Checks if an identifier is a known global intrinsic that doesn't require scope access.
        /// </summary>
        private bool IsKnownGlobalIntrinsic(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;

            // These are not real "variables" but can appear as Identifier nodes.
            if (string.Equals(name, "undefined", StringComparison.Ordinal) ||
                string.Equals(name, "null", StringComparison.Ordinal))
            {
                return true;
            }

            return KnownGlobalIntrinsicNames.Value.Contains(name)
                || _runtimeIntrinsicCatalog.TryGetGlobalBinding(name, out _)
                || _runtimeIntrinsicCatalog.TryGetKnownGlobal(name, out _)
                || _runtimeIntrinsicCatalog.TryGetIntrinsicObject(name, out _);
        }

        private static readonly Lazy<HashSet<string>> KnownGlobalIntrinsicNames =
            new(BuildKnownGlobalIntrinsicNameSet, LazyThreadSafetyMode.ExecutionAndPublication);

        private static HashSet<string> BuildKnownGlobalIntrinsicNameSet()
        {
            var intrinsicNames = new HashSet<string>(StringComparer.Ordinal)
            {
                // Keep these in the set too, in case a caller checks membership directly.
                "undefined",
                "null",
            };

            // Surface globals exposed via the runtime GlobalThis (Node-like today).
            var globalThisType = typeof(JavaScriptRuntime.GlobalThis);
            foreach (var prop in globalThisType.GetProperties(BindingFlags.Public | BindingFlags.Static))
            {
                intrinsicNames.Add(prop.Name);
            }

            foreach (var method in globalThisType.GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                if (method.IsSpecialName) continue;
                if (!ReferenceEquals(method.DeclaringType, globalThisType)) continue;
                if (string.Equals(method.Name, "Get", StringComparison.Ordinal)) continue;

                intrinsicNames.Add(method.Name);
            }

            // Surface intrinsic constructors/helpers via [IntrinsicObject("...")] on runtime types.
            var runtimeAssembly = typeof(JavaScriptRuntime.IntrinsicObjectAttribute).Assembly;
            foreach (var t in runtimeAssembly.GetTypes())
            {
                var attr = (JavaScriptRuntime.IntrinsicObjectAttribute?)
                    t.GetCustomAttributes(typeof(JavaScriptRuntime.IntrinsicObjectAttribute), inherit: false)
                        .FirstOrDefault();

                if (attr != null && !string.IsNullOrWhiteSpace(attr.Name))
                {
                    intrinsicNames.Add(attr.Name);
                }
            }

            return intrinsicNames;
        }

        private static string NormalizeModuleName(string s)
        {
            return JavaScriptRuntime.Node.NodeModuleRegistry.NormalizeModuleName(s);
        }

        private Type? ResolveNodeModuleType(string key)
        {
            if (JavaScriptRuntime.Node.NodeModuleRegistry.TryGetModuleContractType(key, out var contractType))
            {
                return contractType;
            }

            return _runtimeIntrinsicCatalog.TryGetModuleBinding(key, out var descriptor) && descriptor != null
                ? descriptor.ModuleType
                : null;
        }

        private static string SanitizeForMetadata(string name)
        {
            if (string.IsNullOrEmpty(name)) return "_";
            var chars = name.Select(ch => char.IsLetterOrDigit(ch) || ch == '_' ? ch : '_').ToArray();
            var result = new string(chars);
            if (char.IsDigit(result[0])) result = "_" + result;
            return result;
        }

        private void TryAssignClrTypeForRequireInit(VariableDeclarator decl, BindingInfo binding)
        {
            // Pattern: const name = require('path') or require("path")
            var init = decl.Init;
            if (init is CallExpression call && call.Callee is Identifier calleeId && calleeId.Name == "require")
            {
                if (call.Arguments.Count == 1 && call.Arguments[0] is Literal lit && lit.Value is string s)
                {
                    var moduleKey = NormalizeModuleName(s);
                    var t = ResolveNodeModuleType(moduleKey);
                    binding.ClrType = t;
                }
            }
        }

        private Type? TryResolveRequiredModulePropertyType(
            Expression? initializer,
            string propertyName)
        {
            if (initializer is not CallExpression
            {
                Callee: Identifier { Name: "require" },
                Arguments.Count: 1,
                Arguments: [Literal { Value: string moduleSpecifier }]
            })
            {
                return null;
            }

            var moduleContract = ResolveNodeModuleType(NormalizeModuleName(moduleSpecifier));
            if (moduleContract == null)
            {
                return null;
            }

            foreach (var property in moduleContract.GetProperties(
                         BindingFlags.Public | BindingFlags.Instance))
            {
                var memberName = property.GetCustomAttributes(
                        typeof(Jroc.Runtime.Node.Contracts.NodeModuleMemberAttribute),
                        inherit: false)
                    .OfType<Jroc.Runtime.Node.Contracts.NodeModuleMemberAttribute>()
                    .SingleOrDefault()
                    ?.MemberName
                    ?? property.Name;
                if (string.Equals(memberName, propertyName, StringComparison.Ordinal))
                {
                    return property.PropertyType;
                }
            }

            return null;
        }

        /// <summary>
        /// Analyzes all scopes to determine which ones reference variables from parent scopes.
        /// This is used to determine if classes need _scopes fields and if functions need scope arrays.
        /// </summary>
        private void AnalyzeFreeVariables(Scope scope)
        {
            // Process children first (bottom-up)
            foreach (var child in scope.Children)
            {
                AnalyzeFreeVariables(child);
            }

            if (scope.UsesGlobalScopeSemantics)
            {
                scope.ReferencesParentScopeVariables = false;
            }
            // For class scopes, check if any method child references parent variables
            else if (scope.Kind == ScopeKind.Class)
            {
                foreach (var methodScope in scope.Children.Where(c => c.Kind == ScopeKind.Function))
                {
                    if (methodScope.ReferencesParentScopeVariables)
                    {
                        scope.ReferencesParentScopeVariables = true;
                        break;
                    }
                }
                
                // Also check class field initializers directly
                if (!scope.ReferencesParentScopeVariables
                    && (scope.AstNode is ClassDeclaration || scope.AstNode is ClassExpression))
                {
                    var localVariables = new HashSet<string>(scope.Bindings.Keys);
                    var superClass = scope.AstNode switch
                    {
                        ClassDeclaration classDecl => classDecl.SuperClass,
                        ClassExpression classExpr => classExpr.SuperClass,
                        _ => null
                    };
                    if (ContainsFreeVariable(superClass, localVariables))
                    {
                        scope.ReferencesParentScopeVariables = true;
                    }

                    var classBody = scope.AstNode switch
                    {
                        ClassDeclaration classDecl => classDecl.Body.Body,
                        ClassExpression classExpr => classExpr.Body.Body,
                        _ => default
                    };

                    foreach (var element in classBody)
                    {
                        if (element is PropertyDefinition propDef)
                        {
                            if (propDef.Computed && ContainsFreeVariable(propDef.Key as Node, localVariables))
                            {
                                scope.ReferencesParentScopeVariables = true;
                                break;
                            }

                            if (propDef.Value != null && ContainsFreeVariable(propDef.Value, localVariables))
                            {
                                scope.ReferencesParentScopeVariables = true;
                                break;
                            }
                        }
                    }
                }
            }
            // For function scopes, check if the function body references any non-local variables
            else if (scope.Kind == ScopeKind.Function && scope.AstNode is FunctionExpression funcExpr)
            {
                scope.ReferencesParentScopeVariables = CheckFunctionReferencesParentVariables(funcExpr, scope);
            }
            else if (scope.Kind == ScopeKind.Function && scope.AstNode is FunctionDeclaration funcDecl)
            {
                // Convert FunctionDeclaration to use its body like FunctionExpression
                if (funcDecl.Body is BlockStatement body)
                {
                    scope.ReferencesParentScopeVariables =
                        ScopeReferencesAncestorVariables(scope) || CheckBodyReferencesParentVariables(body, scope);
                }
            }
            else if (scope.Kind == ScopeKind.Function && scope.AstNode is ArrowFunctionExpression arrowExpr)
            {
                scope.ReferencesParentScopeVariables =
                    ScopeReferencesAncestorVariables(scope) || CheckArrowFunctionReferencesParentVariables(arrowExpr, scope);
            }

            var hasDescendantCallableReferencingParentScopeVariables = scope.Children.Any(child =>
                ((child.Kind == ScopeKind.Function || child.Kind == ScopeKind.Class) && child.ReferencesParentScopeVariables)
                || child.HasDescendantCallableReferencingParentScopeVariables);
            scope.HasDescendantCallableReferencingParentScopeVariables = hasDescendantCallableReferencingParentScopeVariables;

            // IMPORTANT: for function scopes, also propagate child-scope parent references.
            // Nested functions may reference globals/parent scopes even when the immediate
            // parent function body does not. Closures still require the parent scope slot(s)
            // in the scopes array to exist to avoid IndexOutOfRange at runtime.
            if (scope.Kind == ScopeKind.Function
                && !scope.ReferencesParentScopeVariables
                && !scope.UsesGlobalScopeSemantics)
            {
                scope.ReferencesParentScopeVariables = hasDescendantCallableReferencingParentScopeVariables;
            }
        }

        private void BuildScopeRecursive(Scope globalScope, Node node, Scope currentScope)
        {
            switch (node)
            {
                case Acornima.Ast.Program program:
                    foreach (var statement in program.Body)
                        BuildScopeRecursive(globalScope, statement, currentScope);
                    break;
                case ClassDeclaration classDecl:
                    if (_visitedClasses.Contains(classDecl))
                    {
                        break;
                    }
                    _visitedClasses.Add(classDecl);
                    foreach (var decorator in classDecl.Decorators)
                    {
                        BuildScopeRecursive(globalScope, decorator.Expression, currentScope);
                    }
                    var className = (classDecl.Id as Identifier)?.Name ?? $"Class{++_closureCounter}";
                    var classScope = new Scope(className, ScopeKind.Class, currentScope, classDecl);
                    // Author authoritative .NET naming for classes here
                    classScope.DotNetNamespace = BuildClassRegistryNamespace(globalScope, currentScope, classDecl, forceUniqueSuffix: currentScope.Kind != ScopeKind.Global);
                    classScope.DotNetTypeName = SanitizeForMetadata(className);
                    currentScope.Bindings[className] = new BindingInfo(className, BindingKind.Let, currentScope, classDecl);
                    classScope.Bindings[className] = new BindingInfo(className, BindingKind.Const, classScope, classDecl);
                    if (classDecl.Decorators.Count > 0)
                    {
                        classScope.Bindings[className].IsCaptured = true;
                    }
                    if (UnwrapExpression(classDecl.SuperClass) is FunctionExpression classSuperFunction)
                    {
                        BuildScopeRecursive(globalScope, classSuperFunction, classScope);
                    }
                    else if (classDecl.SuperClass != null)
                    {
                        BuildScopeRecursive(globalScope, classDecl.SuperClass, classScope);
                    }
                    // Process class body members for nested functions or fields later if needed
                    foreach (var element in classDecl.Body.Body)
                    {
                        // Methods are represented as MethodDefinition (not to be confused with IL). We can capture their keys if needed later.
                        if (element is MethodDefinition mdef && mdef.Value is FunctionExpression mfunc)
                        {
                            if (mdef.Computed)
                            {
                                BuildScopeRecursive(globalScope, mdef.Key, classScope);
                            }

                            // Create a pseudo-scope for the method if we compile methods as functions later
                            var mname = (mdef.Key as Identifier)?.Name ?? $"Method_L{mdef.Location.Start.Line}C{mdef.Location.Start.Column}";
                            var methodScope = new Scope(mname, ScopeKind.Function, classScope, mfunc);
                            methodScope.MayUseBoundWithObject = _activeWithDepth > 0;
                            methodScope.IsMethodDefinition = !ClassElementNames.IsConstructor(mdef);
                            methodScope.IsAccessorDefinition = mdef.Kind is PropertyKind.Get or PropertyKind.Set;

                            // Class methods can be async/generators; propagate these flags so type generation
                            // and IL lowering can emit the correct state-machine fields.
                            methodScope.IsAsync = mfunc.Async;
                            if (mfunc.Async)
                            {
                                methodScope.AwaitPointCount = CountAwaitExpressions(mfunc.Body, mfunc.Generator);
                            }
                            methodScope.IsGenerator = mfunc.Generator;
                            if (mfunc.Generator)
                            {
                                methodScope.YieldPointCount = CountYieldExpressions(mfunc.Body);
                            }

                            // Author a distinct CLR type name for class member scopes so nested types don't collide.
                            // Examples:
                            // - constructor -> Scope_ctor
                            // - get x() -> Scope_get_x
                            // - set x(v) -> Scope_set_x
                            // - foo() -> Scope_foo
                            var sanitizedMemberName = SanitizeForMetadata(mname);
                            if (string.Equals(mname, "constructor", StringComparison.Ordinal))
                            {
                                methodScope.DotNetTypeName = "Scope_ctor";
                            }
                            else if (mdef.Kind == PropertyKind.Get)
                            {
                                methodScope.DotNetTypeName = $"Scope_get_{sanitizedMemberName}";
                            }
                            else if (mdef.Kind == PropertyKind.Set)
                            {
                                methodScope.DotNetTypeName = $"Scope_set_{sanitizedMemberName}";
                            }
                            else
                            {
                                methodScope.DotNetTypeName = $"Scope_{sanitizedMemberName}";
                            }

                            BindObjectPatternParameters(mfunc.Params, methodScope);

                            methodScope.HasParameterExpressions = Jroc.Utilities.ArgumentsObjectSemantics.HasParameterExpressions(mfunc);
                            BuildFunctionParameterScopes(globalScope, mfunc.Params, methodScope);

                            if (mfunc.Body is BlockStatement mblock)
                            {
                                var methodBodyScope = GetOrCreateCallableBodyScope(methodScope, mblock);
                                foreach (var st in mblock.Body) BuildScopeRecursive(globalScope, st, methodBodyScope);
                            }

                            AddImplicitArgumentsBinding(methodScope);
                        }
                        else if (element is PropertyDefinition propertyDefinition)
                        {
                            if (propertyDefinition.Computed)
                            {
                                BuildScopeRecursive(globalScope, propertyDefinition.Key, classScope);
                            }
                            if (propertyDefinition.Value != null)
                            {
                                BuildScopeRecursive(globalScope, propertyDefinition.Value, classScope);
                            }
                        }
                        else if (element is StaticBlock staticBlock)
                        {
                            BuildScopeRecursive(globalScope, staticBlock, classScope);
                        }
                    }
                    break;

                case ClassExpression classExpr:
                    if (_visitedClasses.Contains(classExpr))
                    {
                        break;
                    }
                    _visitedClasses.Add(classExpr);
                    foreach (var decorator in classExpr.Decorators)
                    {
                        BuildScopeRecursive(globalScope, decorator.Expression, currentScope);
                    }
                    // Model class expressions as a class scope so the IR pipeline and class emitters can
                    // treat `module.exports = class Foo { ... }` as exporting the compiled class type.
                    // NOTE: The class name (if present) is a binding within the class body, not the
                    // enclosing scope.
                    var classExprName = (classExpr.Id as Identifier)?.Name;
                    if (string.IsNullOrWhiteSpace(classExprName))
                    {
                        // Deterministic naming for anonymous class expressions.
                        var classCol1Based = classExpr.Location.Start.Column + 1;
                        classExprName = $"ClassExpression_L{classExpr.Location.Start.Line}C{classCol1Based}";
                    }

                    var classExprScope = new Scope(classExprName!, ScopeKind.Class, currentScope, classExpr);
                    classExprScope.DotNetNamespace = BuildClassRegistryNamespace(globalScope, currentScope, classExpr, forceUniqueSuffix: true);
                    classExprScope.DotNetTypeName = SanitizeForMetadata(classExprName!);

                    // Named class expressions create an immutable internal binding for the class name that
                    // is only visible inside the class body.
                    if (!classExprScope.Bindings.ContainsKey(classExprName!))
                    {
                        classExprScope.Bindings[classExprName!] = new BindingInfo(classExprName!, BindingKind.Const, classExprScope, classExpr);
                    }
                    if (classExpr.Decorators.Count > 0 && classExpr.Id != null)
                    {
                        classExprScope.Bindings[classExprName!].IsCaptured = true;
                    }

                    if (UnwrapExpression(classExpr.SuperClass) is FunctionExpression classExprSuperFunction)
                    {
                        BuildScopeRecursive(globalScope, classExprSuperFunction, classExprScope);
                    }
                    else if (classExpr.SuperClass != null)
                    {
                        BuildScopeRecursive(globalScope, classExpr.SuperClass, classExprScope);
                    }

                    foreach (var element in classExpr.Body.Body)
                    {
                        if (element is MethodDefinition mdef && mdef.Value is FunctionExpression mfunc)
                        {
                            if (mdef.Computed)
                            {
                                BuildScopeRecursive(globalScope, mdef.Key, classExprScope);
                            }

                            var mname = (mdef.Key as Identifier)?.Name ?? $"Method_L{mdef.Location.Start.Line}C{mdef.Location.Start.Column}";
                            var methodScope = new Scope(mname, ScopeKind.Function, classExprScope, mfunc);
                            methodScope.MayUseBoundWithObject = _activeWithDepth > 0;
                            methodScope.IsMethodDefinition = !ClassElementNames.IsConstructor(mdef);
                            methodScope.IsAccessorDefinition = mdef.Kind is PropertyKind.Get or PropertyKind.Set;
                            methodScope.IsAsync = mfunc.Async;
                            if (mfunc.Async)
                            {
                                methodScope.AwaitPointCount = CountAwaitExpressions(mfunc.Body, mfunc.Generator);
                            }
                            methodScope.IsGenerator = mfunc.Generator;
                            if (mfunc.Generator)
                            {
                                methodScope.YieldPointCount = CountYieldExpressions(mfunc.Body);
                            }

                            var sanitizedMemberName = SanitizeForMetadata(mname);
                            if (string.Equals(mname, "constructor", StringComparison.Ordinal))
                            {
                                methodScope.DotNetTypeName = "Scope_ctor";
                            }
                            else if (mdef.Kind == PropertyKind.Get)
                            {
                                methodScope.DotNetTypeName = $"Scope_get_{sanitizedMemberName}";
                            }
                            else if (mdef.Kind == PropertyKind.Set)
                            {
                                methodScope.DotNetTypeName = $"Scope_set_{sanitizedMemberName}";
                            }
                            else
                            {
                                methodScope.DotNetTypeName = $"Scope_{sanitizedMemberName}";
                            }

                            BindObjectPatternParameters(mfunc.Params, methodScope);

                            methodScope.HasParameterExpressions = Jroc.Utilities.ArgumentsObjectSemantics.HasParameterExpressions(mfunc);
                            BuildFunctionParameterScopes(globalScope, mfunc.Params, methodScope);

                            if (mfunc.Body is BlockStatement mblock)
                            {
                                var methodBodyScope = GetOrCreateCallableBodyScope(methodScope, mblock);
                                foreach (var st in mblock.Body) BuildScopeRecursive(globalScope, st, methodBodyScope);
                            }

                            AddImplicitArgumentsBinding(methodScope);
                        }
                        else if (element is PropertyDefinition propertyDefinition)
                        {
                            if (propertyDefinition.Computed)
                            {
                                BuildScopeRecursive(globalScope, propertyDefinition.Key, classExprScope);
                            }
                            if (propertyDefinition.Value != null)
                            {
                                BuildScopeRecursive(globalScope, propertyDefinition.Value, classExprScope);
                            }
                        }
                        else if (element is StaticBlock staticBlock)
                        {
                            BuildScopeRecursive(globalScope, staticBlock, classExprScope);
                        }
                    }
                    break;
                case FunctionDeclaration funcDecl:
                    var funcName = (funcDecl.Id as Identifier)?.Name ?? $"Closure{++_closureCounter}";
                    var scopeName = funcName;
                    if (currentScope.Children.Any(child => child.Kind == ScopeKind.Function && child.Name == funcName))
                    {
                        scopeName = $"{funcName}_L{funcDecl.Location.Start.Line}C{funcDecl.Location.Start.Column + 1}";
                    }
                    var funcScope = new Scope(scopeName, ScopeKind.Function, currentScope, funcDecl);
                    if (scopeName != funcName)
                    {
                        funcScope.DotNetTypeName = $"Scope_L{funcDecl.Location.Start.Line}C{funcDecl.Location.Start.Column + 1}";
                    }
                    funcScope.IsAsync = funcDecl.Async;
                    if (funcDecl.Async)
                    {
                        funcScope.AwaitPointCount = CountAwaitExpressions(funcDecl.Body, funcDecl.Generator);
                    }
                    funcScope.IsGenerator = funcDecl.Generator;
                    if (funcDecl.Generator)
                    {
                        funcScope.YieldPointCount = CountYieldExpressions(funcDecl.Body);
                    }
                    // Function declarations are hoisted like `var` and assign a function value to the binding.
                    // If there is an injected module parameter with the same name, do not create a new binding;
                    // treat this as a write to the existing binding.
                    if (currentScope.Parameters.Contains(funcName)
                        && currentScope.Bindings.TryGetValue(funcName, out var existingParamBinding)
                        && ReferenceEquals(existingParamBinding.DeclarationNode, currentScope.AstNode))
                    {
                        existingParamBinding.HasWrite = true;
                    }
                    else
                    {
                        currentScope.Bindings[funcName] = new BindingInfo(funcName, BindingKind.Function, currentScope, funcDecl)
                        {
                            HasWrite = true
                        };
                    }
                        // Register parameters (identifiers + object pattern properties) via helper
                        BindObjectPatternParameters(funcDecl.Params, funcScope);
                        funcScope.HasParameterExpressions = Jroc.Utilities.ArgumentsObjectSemantics.HasParameterExpressions(funcDecl);
                        BuildFunctionParameterScopes(globalScope, funcDecl.Params, funcScope);

                        if (funcDecl.Body is BlockStatement fblock)
                        {
                            var functionBodyScope = GetOrCreateCallableBodyScope(funcScope, fblock);
                            foreach (var statement in fblock.Body)
                                BuildScopeRecursive(globalScope, statement, functionBodyScope);
                        }
                        else
                        {
                            BuildScopeRecursive(globalScope, funcDecl.Body, funcScope);
                        }

                        AddImplicitArgumentsBinding(funcScope);
                        if (funcScope.IsGenerator)
                        {
                            MarkGeneratorFrameBindingsAsCaptured(funcScope);
                        }
                        break;
                case FunctionExpression funcExpr:
                    // Global de-duplication: if we've already processed this exact FunctionExpression node,
                    // skip creating another scope for it.
                    if (_visitedFunctionExpressions.Contains(funcExpr))
                    {
                        break;
                    }
                    _visitedFunctionExpressions.Add(funcExpr);
                    // Naming must align with function-expression naming: FunctionExpression_<assignmentTarget> OR FunctionExpression_L{line}C{col}
                    // Additionally, scope names must be unique among siblings; duplicate names can cause type/metadata collisions.
                    var baseFuncExprName = (funcExpr.Id as Identifier)?.Name ??
                        (!string.IsNullOrEmpty(_currentAssignmentTarget)
                            ? $"FunctionExpression_{_currentAssignmentTarget}"
                            : $"FunctionExpression_L{funcExpr.Location.Start.Line}C{funcExpr.Location.Start.Column}");

                    var funcExprName = baseFuncExprName;
                    if (currentScope.Children.Any(c => c.Name == baseFuncExprName))
                    {
                        funcExprName = $"{baseFuncExprName}_L{funcExpr.Location.Start.Line}C{funcExpr.Location.Start.Column}";
                    }
                    // Create the scope (constructor links it to the parent); no manual add to avoid duplicates
                    var funcExprScope = new Scope(funcExprName, ScopeKind.Function, currentScope, funcExpr);
                    funcExprScope.MayUseBoundWithObject = _activeWithDepth > 0;
                    funcExprScope.IsAsync = funcExpr.Async;
                    if (funcExpr.Async)
                    {
                        funcExprScope.AwaitPointCount = CountAwaitExpressions(funcExpr.Body, funcExpr.Generator);
                    }
                    funcExprScope.IsGenerator = funcExpr.Generator;
                    if (funcExpr.Generator)
                    {
                        funcExprScope.YieldPointCount = CountYieldExpressions(funcExpr.Body);
                    }
                    // Named function expressions create an internal binding for the function name that is
                    // only visible inside the function body (used for recursion). It must not leak to the
                    // outer scope. Authoritative binding here so downstream codegen can allocate a field.
                    if (funcExpr.Id is Identifier internalId && !funcExprScope.Bindings.ContainsKey(internalId.Name))
                    {
                        funcExprScope.Bindings[internalId.Name] = new BindingInfo(internalId.Name, BindingKind.Function, funcExprScope, funcExpr);
                    }
                    BindObjectPatternParameters(funcExpr.Params, funcExprScope);
                    funcExprScope.HasParameterExpressions = Jroc.Utilities.ArgumentsObjectSemantics.HasParameterExpressions(funcExpr);
                    BuildFunctionParameterScopes(globalScope, funcExpr.Params, funcExprScope);

                    if (funcExpr.Body is BlockStatement funcExprBlock)
                    {
                        var functionBodyScope = GetOrCreateCallableBodyScope(funcExprScope, funcExprBlock);
                        foreach (var statement in funcExprBlock.Body)
                            BuildScopeRecursive(globalScope, statement, functionBodyScope);
                    }
                    else
                    {
                        // Non-block body (expression body)
                        BuildScopeRecursive(globalScope, funcExpr.Body, funcExprScope);
                    }

                    AddImplicitArgumentsBinding(funcExprScope);
                    if (funcExprScope.IsGenerator)
                    {
                        MarkGeneratorFrameBindingsAsCaptured(funcExprScope);
                    }
                    break;
                case VariableDeclaration varDecl:
                    foreach (var decl in varDecl.Declarations)
                    {
                        // Support simple identifier declarations
                        if (decl.Id is Identifier id)
                        {
                            var kind = varDecl.Kind switch
                            {
                                VariableDeclarationKind.Var => BindingKind.Var,
                                VariableDeclarationKind.Let => BindingKind.Let,
                                VariableDeclarationKind.Const => BindingKind.Const,
                                VariableDeclarationKind.Using or VariableDeclarationKind.AwaitUsing => BindingKind.Const,
                                _ => BindingKind.Var
                            };

                            // Hoist `var` declared inside block statements to the nearest function/global scope
                            // per JavaScript semantics. `let`/`const` remain block-scoped.
                            Scope targetScope = kind == BindingKind.Var
                                ? GetVarHoistingTarget(currentScope)
                                : currentScope;

                                // If this scope already has an injected module parameter with this name,
                                // `var <name>` must not create a new binding (JavaScript semantics).
                                // An initializer still represents a write to the existing binding.
                                if (kind == BindingKind.Var
                                    && targetScope.Parameters.Contains(id.Name)
                                    && targetScope.Bindings.TryGetValue(id.Name, out var existingModuleParamBinding)
                                    && ReferenceEquals(existingModuleParamBinding.DeclarationNode, targetScope.AstNode))
                                {
                                    if (decl.Init != null)
                                    {
                                        existingModuleParamBinding.HasWrite = true;
                                    }
                                }
                                else
                                {
                                    var binding = new BindingInfo(id.Name, kind, targetScope, decl);
                                    binding.HasHoistedFunctionDeclaration =
                                        targetScope.Bindings.TryGetValue(id.Name, out var previousBinding)
                                        && (previousBinding.Kind == BindingKind.Function
                                            || previousBinding.HasHoistedFunctionDeclaration);
                                    // Attempt early CLR type resolution for: const x = require('<module>')
                                    TryAssignClrTypeForRequireInit(decl, binding);
                                    if (decl.Init != null)
                                    {
                                        binding.HasWrite = true;
                                    }
                                    targetScope.Bindings[id.Name] = binding;
                                }

                            // Track assignment target for naming nested functions
                            if (decl.Init != null)
                            {
                                MarkExposedStabilityTrackedGlobalObjects(currentScope, decl.Init);

                                var previousTarget = _currentAssignmentTarget;
                                _currentAssignmentTarget = id.Name;
                                BuildScopeRecursive(globalScope, decl.Init, currentScope);
                                _currentAssignmentTarget = previousTarget;
                            }
                            continue;
                        }

                        // Handle object destructuring patterns, e.g., const { performance } = require('perf_hooks');
                        if (decl.Id is ObjectPattern objPattern)
                        {
                            var kind = varDecl.Kind switch
                            {
                                VariableDeclarationKind.Var => BindingKind.Var,
                                VariableDeclarationKind.Let => BindingKind.Let,
                                VariableDeclarationKind.Const => BindingKind.Const,
                                VariableDeclarationKind.Using or VariableDeclarationKind.AwaitUsing => BindingKind.Const,
                                _ => BindingKind.Var
                            };

                            // Determine hoisting target for `var` declarations made inside blocks
                            Scope targetScope = kind == BindingKind.Var
                                ? GetVarHoistingTarget(currentScope)
                                : currentScope;

                            // Synthetic temporary binding to hold the initializer object so IL can mirror snapshots
                            // Name policy: use "perf" when destructuring a perf_hooks require; otherwise a generic name.
                            string tempName = "__obj";
                            if (decl.Init is CallExpression call && call.Callee is Identifier calleeId && calleeId.Name == "require"
                                && call.Arguments.Count == 1 && call.Arguments[0] is Literal lit && lit.Value is string s && NormalizeModuleName(s) == "perf_hooks")
                            {
                                tempName = "perf";
                            }
                            if (!targetScope.Bindings.ContainsKey(tempName))
                            {
                                var tempBinding = new BindingInfo(tempName, kind, targetScope, decl)
                                {
                                    IsSynthetic = true
                                };
                                TryAssignClrTypeForRequireInit(decl, tempBinding);
                                targetScope.Bindings[tempName] = tempBinding;
                            }

                            // Create bindings for each property in the pattern (only simple identifiers for now)
                            foreach (var prop in objPattern.Properties.OfType<Property>())
                            {
                                // The binding identifier is in prop.Value for patterns like { performance }
                                if (prop.Value is Identifier bid)
                                {
                                    if (!targetScope.Bindings.ContainsKey(bid.Name))
                                    {
                                        var binding = new BindingInfo(bid.Name, kind, targetScope, decl);
                                        var propertyName = prop.Key switch
                                        {
                                            Identifier propertyIdentifier => propertyIdentifier.Name,
                                            Literal { Value: string propertyString } => propertyString,
                                            _ => null
                                        };
                                        if (propertyName != null)
                                        {
                                            binding.ClrType = TryResolveRequiredModulePropertyType(
                                                decl.Init,
                                                propertyName);
                                        }
                                        targetScope.Bindings[bid.Name] = binding;
                                    }
                                }
                            }

                            BindPatternBindings(objPattern, kind, targetScope, decl);
                            BuildPatternInitializerScopes(globalScope, objPattern, currentScope);

                            // Visit initializer expression to record any nested references
                            if (decl.Init != null)
                            {
                                MarkExposedStabilityTrackedGlobalObjects(currentScope, decl.Init);

                                var previousTarget = _currentAssignmentTarget;
                                _currentAssignmentTarget = tempName;
                                BuildScopeRecursive(globalScope, decl.Init, currentScope);
                                _currentAssignmentTarget = previousTarget;
                            }

                            continue;
                        }

                        if (decl.Id is ArrayPattern)
                        {
                            var kind = varDecl.Kind switch
                            {
                                VariableDeclarationKind.Var => BindingKind.Var,
                                VariableDeclarationKind.Let => BindingKind.Let,
                                VariableDeclarationKind.Const => BindingKind.Const,
                                VariableDeclarationKind.Using or VariableDeclarationKind.AwaitUsing => BindingKind.Const,
                                _ => BindingKind.Var
                            };

                            Scope targetScope = kind == BindingKind.Var
                                ? GetVarHoistingTarget(currentScope)
                                : currentScope;

                            BindPatternBindings(decl.Id, kind, targetScope, decl);
                            BuildPatternInitializerScopes(globalScope, decl.Id, currentScope);

                            if (decl.Init != null)
                            {
                                MarkExposedStabilityTrackedGlobalObjects(currentScope, decl.Init);

                                BuildScopeRecursive(globalScope, decl.Init, currentScope);
                            }

                            continue;
                        }

                        // Fallback: just visit the initializer if present
                        if (decl.Init != null)
                        {
                            MarkExposedStabilityTrackedGlobalObjects(currentScope, decl.Init);

                            BuildScopeRecursive(globalScope, decl.Init, currentScope);
                        }
                    }
                    break;
                case StaticBlock staticBlock:
                    var staticBlockScope = new Scope(
                        $"StaticBlock_L{staticBlock.Location.Start.Line}C{staticBlock.Location.Start.Column}",
                        ScopeKind.Block,
                        currentScope,
                        staticBlock)
                    {
                        IsVarHoistingScope = true
                    };
                    foreach (var statement in staticBlock.Body)
                    {
                        BuildScopeRecursive(globalScope, statement, staticBlockScope);
                    }
                    break;
                case BlockStatement blockStmt:
                    // Compute deterministic block scope name (must match codegen expectations)
                    var blockName = $"Block_L{blockStmt.Location.Start.Line}C{blockStmt.Location.Start.Column}";
                    // Guard: reflection-based traversal may encounter the same BlockStatement twice (e.g., via multiple properties).
                    // Avoid creating duplicate scopes by checking for an existing child with the same name under the current scope.
                    var existingBlock = currentScope.Children.FirstOrDefault(s => s.Kind == ScopeKind.Block && s.Name == blockName);
                    if (existingBlock != null)
                    {
                        // Already processed this block; skip to avoid duplicate nested types
                        break;
                    }

                    var blockScope = new Scope(blockName, ScopeKind.Block, currentScope, blockStmt);
                    foreach (var statement in blockStmt.Body)
                        BuildAnnexBLexicalStatement(globalScope, statement, blockScope);
                    break;
                case IfStatement ifStatement when ifStatement.Consequent is FunctionDeclaration
                    || ifStatement.Alternate is FunctionDeclaration:
                    BuildScopeRecursive(globalScope, ifStatement.Test, currentScope);
                    BuildAnnexBIfBranchScope(globalScope, ifStatement.Consequent, currentScope);
                    if (ifStatement.Alternate != null)
                    {
                        BuildAnnexBIfBranchScope(globalScope, ifStatement.Alternate, currentScope);
                    }
                    break;
                case SwitchStatement switchStmt:
                    var switchScopeName = $"Switch_L{switchStmt.Location.Start.Line}C{switchStmt.Location.Start.Column}";
                    var existingSwitchScope = currentScope.Children.FirstOrDefault(s => s.Kind == ScopeKind.Block && s.Name == switchScopeName);
                    if (existingSwitchScope != null)
                    {
                        break;
                    }

                    var switchScope = new Scope(switchScopeName, ScopeKind.Block, currentScope, switchStmt);
                    BuildScopeRecursive(globalScope, switchStmt.Discriminant, currentScope);
                    foreach (var switchCase in switchStmt.Cases)
                    {
                        if (switchCase.Test != null)
                        {
                            BuildScopeRecursive(globalScope, switchCase.Test, switchScope);
                        }

                        foreach (var statement in switchCase.Consequent)
                        {
                            BuildAnnexBLexicalStatement(globalScope, statement, switchScope);
                        }
                    }
                    break;
                case ExpressionStatement exprStmt:
                    BuildScopeRecursive(globalScope, exprStmt.Expression, currentScope);
                    break;
                case BinaryExpression binaryExpr when binaryExpr.Operator is
                    Acornima.Operator.StrictEquality or Acornima.Operator.StrictInequality:
                    // Identity checks consume the object without exposing it or invoking coercion.
                    BuildStrictIdentityOperand(globalScope, binaryExpr.Left, currentScope);
                    BuildStrictIdentityOperand(globalScope, binaryExpr.Right, currentScope);
                    break;
                case AssignmentExpression assignExpr:
                    if (assignExpr.Left is Identifier assignId)
                    {
                        MarkWritten(currentScope, assignId.Name);
                    }
                    else
                    {
                        MarkStabilityTrackedGlobalObjectMutation(currentScope, assignExpr.Left);
                        if (TryGetDirectGlobalObjectProperty(currentScope, assignExpr.Left, out var assignedGlobal))
                        {
                            globalScope.WrittenGlobalObjectProperties.Add(assignedGlobal);
                        }
                    }
                    MarkExposedStabilityTrackedGlobalObjects(currentScope, assignExpr.Right);
                    BuildScopeRecursive(globalScope, assignExpr.Right, currentScope);
                    BuildScopeRecursive(globalScope, assignExpr.Left, currentScope);
                    break;
                case UpdateExpression updateExpr:
                    if (updateExpr.Argument is Identifier updateId)
                    {
                        MarkWritten(currentScope, updateId.Name);
                    }
                    else
                    {
                        MarkStabilityTrackedGlobalObjectMutation(currentScope, updateExpr.Argument);
                        if (TryGetDirectGlobalObjectProperty(currentScope, updateExpr.Argument, out var updatedGlobal))
                        {
                            globalScope.WrittenGlobalObjectProperties.Add(updatedGlobal);
                        }
                    }
                    BuildScopeRecursive(globalScope, updateExpr.Argument, currentScope);
                    break;
                case UnaryExpression unaryExpr:
                    if (unaryExpr.Operator == Acornima.Operator.Delete)
                    {
                        MarkStabilityTrackedGlobalObjectMutation(currentScope, unaryExpr.Argument);
                        if (TryGetDirectGlobalObjectProperty(currentScope, unaryExpr.Argument, out var deletedGlobal))
                        {
                            globalScope.WrittenGlobalObjectProperties.Add(deletedGlobal);
                        }
                    }
                    BuildScopeRecursive(globalScope, unaryExpr.Argument, currentScope);
                    break;
                case ArrowFunctionExpression arrowFunc:
                    // Avoid duplicate scopes for the same ArrowFunctionExpression node
                    if (_visitedArrowFunctions.Contains(arrowFunc))
                    {
                        break;
                    }
                    _visitedArrowFunctions.Add(arrowFunc);
                    // Stable arrow-function naming: ArrowFunction_L{line}C{col1Based}
                    // (use 1-based column to match SourceLocation conventions and tests)
                    var col1Based = arrowFunc.Location.Start.Column + 1;
                    var arrowName = $"ArrowFunction_L{arrowFunc.Location.Start.Line}C{col1Based}";
                    var arrowScope = new Scope(arrowName, ScopeKind.Function, currentScope, arrowFunc);
                    arrowScope.MayUseBoundWithObject = _activeWithDepth > 0;
                    arrowScope.IsAsync = arrowFunc.Async;
                    if (arrowFunc.Async)
                    {
                        arrowScope.AwaitPointCount = CountAwaitExpressions(arrowFunc.Body);
                    }
                    
                    // Check if the last parameter is a rest parameter
                    var paramList = arrowFunc.Params.ToList();
                    if (paramList.Count > 0 && paramList[^1] is RestElement)
                    {
                        arrowScope.HasRestParameters = true;
                    }
                    
                    int syntheticIndex = 0;
                    foreach (var param in arrowFunc.Params)
                    {
                        if (param is Identifier id)
                        {
                            arrowScope.Bindings[id.Name] = new BindingInfo(id.Name, BindingKind.Var, arrowScope, id);
                            arrowScope.Parameters.Add(id.Name);
                        }
                        else if (param is AssignmentPattern ap && ap.Left is Identifier apId)
                        {
                            // Parameter with default value (e.g., a = 10)
                            arrowScope.Bindings[apId.Name] = new BindingInfo(apId.Name, BindingKind.Var, arrowScope, apId);
                            arrowScope.Parameters.Add(apId.Name);
                        }
                        else if (param is ObjectPattern or ArrayPattern
                            || param is AssignmentPattern { Left: ObjectPattern or ArrayPattern })
                        {
                            var pattern = param is AssignmentPattern assignment ? assignment.Left : param;
                            foreach (var bindId in EnumerateBindingIdentifiers(pattern))
                            {
                                if (!arrowScope.Bindings.ContainsKey(bindId.Name))
                                {
                                    arrowScope.Bindings[bindId.Name] = new BindingInfo(bindId.Name, BindingKind.Var, arrowScope, bindId);
                                    // Mark as parameter so TypeGenerator creates fields for them
                                    arrowScope.Parameters.Add(bindId.Name);
                                }

                                // Track that this is a destructured parameter (needs field/local storage; not an IL argument)
                                if (!arrowScope.DestructuredParameters.Contains(bindId.Name))
                                {
                                    arrowScope.DestructuredParameters.Add(bindId.Name);
                                }
                            }
                            // Parameter list will still receive a synthetic name during codegen; no binding needed for it.
                        }
                        else if (param is RestElement rest)
                        {
                            // Rest parameter: bind the identifier inside the RestElement
                            if (rest.Argument is Identifier restId)
                            {
                                if (!arrowScope.Bindings.ContainsKey(restId.Name))
                                {
                                    arrowScope.Bindings[restId.Name] = new BindingInfo(restId.Name, BindingKind.Var, arrowScope, restId);
                                }
                                // Note: Rest parameters are NOT added to arrowScope.Parameters because they don't become IL parameters
                                // They are initialized from the ambient arguments array at runtime
                            }
                            else if (rest.Argument is ObjectPattern or ArrayPattern)
                            {
                                foreach (var bindId in EnumerateBindingIdentifiers(rest.Argument))
                                {
                                    arrowScope.Bindings[bindId.Name] = new BindingInfo(bindId.Name, BindingKind.Var, arrowScope, bindId);
                                    arrowScope.Parameters.Add(bindId.Name);
                                    arrowScope.DestructuredParameters.Add(bindId.Name);
                                }
                            }
                        }
                        else
                        {
                            // Fallback: attempt to read a 'Name' property via reflection to support alternate AST shapes
                            try
                            {
                                var prop = param.GetType().GetProperty("Name");
                                var name = prop?.GetValue(param) as string;
                                if (!string.IsNullOrEmpty(name))
                                {
                                    arrowScope.Bindings[name!] = new BindingInfo(name!, BindingKind.Var, arrowScope, param);
                                    arrowScope.Parameters.Add(name!);
                                }
                                else
                                {
                                    var syn = $"p{syntheticIndex++}";
                                    arrowScope.Bindings[syn] = new BindingInfo(syn, BindingKind.Var, arrowScope, param);
                                    arrowScope.Parameters.Add(syn);
                                }
                            }
                            catch
                            {
                                var syn = $"p{syntheticIndex++}";
                                arrowScope.Bindings[syn] = new BindingInfo(syn, BindingKind.Var, arrowScope, param);
                                arrowScope.Parameters.Add(syn);
                            }
                        }
                    }
                    arrowScope.HasParameterExpressions = Jroc.Utilities.ArgumentsObjectSemantics.HasParameterExpressions(arrowFunc);
                    BuildFunctionParameterScopes(globalScope, arrowFunc.Params, arrowScope);

                    if (arrowFunc.Body is BlockStatement arrowBlock)
                    {
                        var arrowBodyScope = GetOrCreateCallableBodyScope(arrowScope, arrowBlock);
                        foreach (var statement in arrowBlock.Body)
                            BuildScopeRecursive(globalScope, statement, arrowBodyScope);
                    }
                    else
                    {
                        // Arrow function with expression body
                        MarkExposedStabilityTrackedGlobalObjects(arrowScope, arrowFunc.Body);

                        BuildScopeRecursive(globalScope, arrowFunc.Body, arrowScope);
                    }
                    break;

                case ObjectExpression objExpr:
                    // Object literal keys are not identifier references unless computed.
                    // Handle explicitly so ProcessChildNodes doesn't walk non-computed keys and
                    // accidentally treat `{ arguments: 1 }` as a reference to the intrinsic `arguments`.
                    foreach (var prop in objExpr.Properties)
                    {
                        BuildScopeRecursive(globalScope, prop as Node, currentScope);
                    }
                    break;

                case Property prop:
                    if (prop.Computed)
                    {
                        BuildScopeRecursive(globalScope, prop.Key as Node, currentScope);
                    }
                    BuildScopeRecursive(globalScope, prop.Value as Node, currentScope);
                    if (prop.Value is FunctionExpression propertyFunction
                        && (prop.Method || prop.Kind is PropertyKind.Get or PropertyKind.Set))
                    {
                        var propertyScope = currentScope.Children.LastOrDefault(child =>
                            ReferenceEquals(child.AstNode, propertyFunction));
                        if (propertyScope != null)
                        {
                            propertyScope.IsMethodDefinition = true;
                            propertyScope.IsAccessorDefinition =
                                prop.Kind is PropertyKind.Get or PropertyKind.Set;
                        }
                    }
                    break;

                case MethodDefinition methodDef:
                    // Class method keys are not identifier references unless computed.
                    if (methodDef.Computed)
                    {
                        BuildScopeRecursive(globalScope, methodDef.Key as Node, currentScope);
                    }
                    BuildScopeRecursive(globalScope, methodDef.Value as Node, currentScope);
                    break;

                case Identifier id:
                    if (string.Equals(id.Name, "arguments", StringComparison.Ordinal))
                    {
                        MarkNearestArgumentsOwnerScopeAsNeedingArguments(currentScope);
                    }

                    if (string.Equals(id.Name, "globalThis", StringComparison.Ordinal)
                        || string.Equals(id.Name, "global", StringComparison.Ordinal))
                    {
                        globalScope.MayMutateGlobalCallableBindings = true;
                    }
                    if (currentScope.Kind == ScopeKind.Global
                        && string.Equals(id.Name, "globalThis", StringComparison.Ordinal))
                    {
                        currentScope.UsesGlobalThisValue = true;
                    }

                    if (string.Equals(id.Name, "globalThis", StringComparison.Ordinal))
                    {
                        // Any use of globalThis can escape a tracked object through an alias
                        // (for example, `const g = globalThis; g.console.log = replacement`).
                        // The source analysis deliberately deoptimizes rather than attempting
                        // alias tracking across arbitrary runtime calls.
                        foreach (var globalName in StabilityTrackedGlobalObjects)
                        {
                            MarkWritten(currentScope, globalName);
                        }
                        MarkWritten(currentScope, "Object");
                    }
                    break;
                case ThisExpression thisExpression:
                    {
                        if (!globalScope.MayMutateGlobalCallableBindings
                            && ThisMayBeGlobal(currentScope)
                            && !IsNonEscapingGlobalThisAlias(globalScope, currentScope, thisExpression))
                        {
                            globalScope.MayMutateGlobalCallableBindings = true;
                        }
                        if (currentScope.Kind == ScopeKind.Global)
                        {
                            currentScope.UsesGlobalThisValue = true;
                            foreach (var globalName in StabilityTrackedGlobalObjects)
                            {
                                MarkWritten(currentScope, globalName);
                            }
                            MarkWritten(currentScope, "Object");
                        }
                    }
                    break;
                case CallExpression callExpr:
                    if (TryBuildDirectEvalLiteralScope(globalScope, currentScope, callExpr))
                    {
                        break;
                    }

                    MarkStabilityTrackedGlobalObjectsExposedByCall(currentScope, callExpr);

                    TryCreateDynamicFunctionScope(globalScope, currentScope, callExpr, callExpr.Callee, callExpr.Arguments.Cast<Node>());
                    _dynamicFunctionSites.Add((currentScope, callExpr, callExpr.Callee, callExpr.Arguments.Cast<Node>()));

                    // Process callee and arguments but don't create scopes for call expressions themselves
                    BuildScopeRecursive(globalScope, callExpr.Callee, currentScope);
                    foreach (var arg in callExpr.Arguments)
                    {
                        BuildScopeRecursive(globalScope, arg, currentScope);
                    }
                    break;
                case ReturnStatement returnStmt:
                    MarkExposedStabilityTrackedGlobalObjects(currentScope, returnStmt.Argument);

                    if (returnStmt.Argument != null)
                    {
                        BuildScopeRecursive(globalScope, returnStmt.Argument, currentScope);
                    }
                    break;
                case NewExpression newExpr:
                    foreach (var argument in newExpr.Arguments)
                    {
                        MarkExposedStabilityTrackedGlobalObjects(currentScope, argument as Node);
                    }

                    TryCreateDynamicFunctionScope(globalScope, currentScope, newExpr, newExpr.Callee, newExpr.Arguments.Cast<Node>());
                    _dynamicFunctionSites.Add((currentScope, newExpr, newExpr.Callee, newExpr.Arguments.Cast<Node>()));

                    BuildScopeRecursive(globalScope, newExpr.Callee, currentScope);
                    foreach (var arg in newExpr.Arguments)
                    {
                        BuildScopeRecursive(globalScope, arg, currentScope);
                    }
                    break;
                case MemberExpression memberExpr:
                    if (TryGetDirectGlobalObjectProperty(currentScope, memberExpr, out var globalProperty)
                        && globalProperty is not ("globalThis" or "global"))
                    {
                        if (currentScope.Kind == ScopeKind.Global
                            && memberExpr.Object is Identifier { Name: "globalThis" } or ThisExpression)
                        {
                            currentScope.UsesGlobalThisValue = true;
                        }
                    }
                    else
                    {
                        BuildScopeRecursive(globalScope, memberExpr.Object, currentScope);
                    }
                    if (memberExpr.Computed)
                    {
                        BuildScopeRecursive(globalScope, memberExpr.Property, currentScope);
                    }
                    break;
                case ArrayExpression arrayExpr:
                    foreach (var element in arrayExpr.Elements)
                    {
                        if (element != null)
                        {
                            BuildScopeRecursive(globalScope, element, currentScope);
                        }
                    }
                    break;
                case ForStatement forStmt:
                    // Per ECMA-262, `for (let/const ...)` introduces a lexical environment for
                    // the loop head bindings. Model that as a dedicated block-like scope so
                    // captured loop-head bindings can be materialized per iteration.
                    var forScope = currentScope;
                    if (forStmt.Init is VariableDeclaration forInitDecl &&
                        (forInitDecl.Kind is VariableDeclarationKind.Let or VariableDeclarationKind.Const
                            or VariableDeclarationKind.Using or VariableDeclarationKind.AwaitUsing))
                    {
                        var loc = forInitDecl.Location.Start;
                        var forScopeName = $"For_L{loc.Line}C{loc.Column}";
                        var existingForScope = currentScope.Children.FirstOrDefault(s => s.Kind == ScopeKind.Block && s.Name == forScopeName);
                        forScope = existingForScope ?? new Scope(forScopeName, ScopeKind.Block, currentScope, forInitDecl);
                    }

                    // Process init, test, and update expressions
                    if (forStmt.Init != null)
                        BuildScopeRecursive(globalScope, forStmt.Init, forScope);
                    if (forStmt.Test != null)
                        BuildScopeRecursive(globalScope, forStmt.Test, forScope);
                    if (forStmt.Update != null)
                        BuildScopeRecursive(globalScope, forStmt.Update, forScope);
                    
                    // Process the body statement (which may be a block or a single statement)
                    if (forStmt.Body != null)
                        BuildScopeRecursive(globalScope, forStmt.Body, forScope);
                    break;
                case ForOfStatement forOf:
                    // Per ECMA-262, `for (let/const ... of ...)` introduces a lexical environment for
                    // the loop head bindings. Model that as a dedicated block-like scope so captured
                    // loop-head bindings can be materialized per iteration.
                    var forOfScope = currentScope;
                    if (forOf.Left is VariableDeclaration forOfInitDecl &&
                        (forOfInitDecl.Kind is VariableDeclarationKind.Let
                            or VariableDeclarationKind.Const
                            or VariableDeclarationKind.Using
                            or VariableDeclarationKind.AwaitUsing))
                    {
                        var loc = forOfInitDecl.Location.Start;
                        var forScopeName = $"ForOf_L{loc.Line}C{loc.Column}";
                        var existingForScope = currentScope.Children.FirstOrDefault(s => s.Kind == ScopeKind.Block && s.Name == forScopeName);
                        forOfScope = existingForScope ?? new Scope(forScopeName, ScopeKind.Block, currentScope, forOfInitDecl);
                    }

                    // Register loop variable bindings if declared (e.g., for (const x of arr), for (let {a} of arr))
                    if (forOf.Left is VariableDeclaration forOfDecl)
                    {
                        var kind = forOfDecl.Kind switch
                        {
                            VariableDeclarationKind.Var => BindingKind.Var,
                            VariableDeclarationKind.Let => BindingKind.Let,
                            VariableDeclarationKind.Const => BindingKind.Const,
                            VariableDeclarationKind.Using or VariableDeclarationKind.AwaitUsing => BindingKind.Const,
                            _ => BindingKind.Var
                        };

                        // Hoist `var` declared inside blocks to the nearest function/global scope.
                        Scope targetScope = kind == BindingKind.Var
                            ? GetVarHoistingTarget(currentScope)
                            : forOfScope;

                        foreach (var decl in forOfDecl.Declarations)
                        {
                            BindPatternBindings(decl.Id, kind, targetScope, decl);
                            BuildPatternInitializerScopes(globalScope, decl.Id, forOfScope);
                        }
                    }
                    else
                    {
                        BuildAssignmentPatternTargetScopes(globalScope, forOf.Left, forOfScope);
                    }

                    // The loop-head lexical environment is active while the iterable expression
                    // is evaluated. This keeps closures created by the expression bound to the
                    // uninitialized loop binding until an iteration initializes it.
                    BuildScopeRecursive(globalScope, forOf.Right, forOfScope);

                    // Visit loop body within the loop-head scope when present.
                    if (forOf.Body != null)
                        BuildScopeRecursive(globalScope, forOf.Body, forOfScope);
                    break;
                case ForInStatement forIn:
                    // Per ECMA-262, `for (let/const ... in ...)` introduces a lexical environment for
                    // the loop head bindings. Model that as a dedicated block-like scope so captured
                    // loop-head bindings can be materialized per iteration.
                    var forInScope = currentScope;
                    if (forIn.Left is VariableDeclaration forInInitDecl &&
                        (forInInitDecl.Kind == VariableDeclarationKind.Let || forInInitDecl.Kind == VariableDeclarationKind.Const))
                    {
                        var loc = forInInitDecl.Location.Start;
                        var forScopeName = $"ForIn_L{loc.Line}C{loc.Column}";
                        var existingForScope = currentScope.Children.FirstOrDefault(s => s.Kind == ScopeKind.Block && s.Name == forScopeName);
                        forInScope = existingForScope ?? new Scope(forScopeName, ScopeKind.Block, currentScope, forInInitDecl);
                    }

                    // Register loop variable bindings if declared (e.g., for (const k in obj), for (let {a} in obj))
                    if (forIn.Left is VariableDeclaration forInDecl)
                    {
                        var kind = forInDecl.Kind switch
                        {
                            VariableDeclarationKind.Var => BindingKind.Var,
                            VariableDeclarationKind.Let => BindingKind.Let,
                            VariableDeclarationKind.Const => BindingKind.Const,
                            _ => BindingKind.Var
                        };

                        Scope targetScope = kind == BindingKind.Var
                            ? GetVarHoistingTarget(currentScope)
                            : forInScope;

                        foreach (var decl in forInDecl.Declarations)
                        {
                            BindPatternBindings(decl.Id, kind, targetScope, decl);
                            BuildPatternInitializerScopes(globalScope, decl.Id, forInScope);
                            if (decl.Init != null)
                            {
                                BuildScopeRecursive(globalScope, decl.Init, forInScope);
                            }
                        }
                    }
                    else
                    {
                        BuildAssignmentPatternTargetScopes(globalScope, forIn.Left, forInScope);
                    }

                    // The loop-head lexical environment is active while the object expression
                    // is evaluated. This keeps closures created by the expression bound to the
                    // uninitialized loop binding until an iteration initializes it.
                    BuildScopeRecursive(globalScope, forIn.Right, forInScope);

                    // Visit loop body within the loop-head scope when present.
                    if (forIn.Body != null)
                        BuildScopeRecursive(globalScope, forIn.Body, forInScope);
                    break;

                case TryStatement tryStmt:
                    // Process try block
                    BuildScopeRecursive(globalScope, tryStmt.Block, currentScope);

                    // Destructuring defaults need a parameter environment distinct from the
                    // body's lexical environment. Simple/absent parameters have no expressions
                    // that could observe that distinction, so retain their combined scope.
                    if (tryStmt.Handler != null)
                    {
                        var handler = tryStmt.Handler;
                        if (handler.Body is BlockStatement catchBlock)
                        {
                            var hasParameterExpressions = handler.Param is ObjectPattern or ArrayPattern;
                            var catchBlockName = hasParameterExpressions
                                ? $"Catch_L{handler.Location.Start.Line}C{handler.Location.Start.Column}"
                                : $"Block_L{catchBlock.Location.Start.Line}C{catchBlock.Location.Start.Column}";
                            var existingCatchScope = currentScope.Children.FirstOrDefault(s => s.Kind == ScopeKind.Block && s.Name == catchBlockName);
                            var catchScope = existingCatchScope ?? new Scope(
                                catchBlockName, ScopeKind.Block, currentScope,
                                hasParameterExpressions ? (Node)handler : catchBlock);

                            if (handler.Param is Identifier cid)
                            {
                                if (!catchScope.Bindings.ContainsKey(cid.Name))
                                {
                                    var catchBinding = new BindingInfo(cid.Name, BindingKind.Let, catchScope, cid);
                                    catchScope.Bindings[cid.Name] = catchBinding;
                                    catchScope.SimpleCatchParameter = catchBinding;
                                }
                            }
                            else if (handler.Param != null)
                            {
                                BindPatternBindings(handler.Param, BindingKind.Let, catchScope, handler.Param);
                            }

                            if (handler.Param != null)
                            {
                                // Discover functions/classes and computed keys in binding defaults.
                                BuildScopeRecursive(globalScope, handler.Param, catchScope);
                            }
                            if (hasParameterExpressions)
                            {
                                BuildScopeRecursive(globalScope, catchBlock, catchScope);
                            }
                            else
                            {
                                foreach (var statement in catchBlock.Body)
                                {
                                    BuildAnnexBLexicalStatement(globalScope, statement, catchScope);
                                }
                            }
                        }
                        else
                        {
                            BuildScopeRecursive(globalScope, handler.Body, currentScope);
                        }
                    }

                    // Process finally
                    if (tryStmt.Finalizer != null)
                    {
                        BuildScopeRecursive(globalScope, tryStmt.Finalizer, currentScope);
                    }
                    break;
                case WithStatement withStmt:
                    MarkExposedStabilityTrackedGlobalObjects(currentScope, withStmt.Object);
                    BuildScopeRecursive(globalScope, withStmt.Object, currentScope);
                    _activeWithDepth++;
                    try
                    {
                        BuildScopeRecursive(globalScope, withStmt.Body, currentScope);
                    }
                    finally
                    {
                        _activeWithDepth--;
                    }
                    break;
                case ImportDeclaration:
                    // Native ESM: import bindings are created in ApplyNativeEsmBindings. There are no
                    // inner scopes to build. Handling this explicitly avoids the reflective child walk,
                    // which would otherwise visit specifier identifiers redundantly.
                    break;
                case ExportNamedDeclaration exportNamedDeclaration:
                    // Recurse into the wrapped declaration exactly once. The reflective default walk would
                    // visit the declaration twice (via both the Declaration property and ChildNodes),
                    // creating duplicate function/class scopes.
                    if (exportNamedDeclaration.Declaration != null)
                    {
                        BuildScopeRecursive(globalScope, exportNamedDeclaration.Declaration, currentScope);
                    }
                    break;
                case ExportDefaultDeclaration exportDefaultDeclaration:
                    BuildScopeRecursive(globalScope, exportDefaultDeclaration.Declaration, currentScope);
                    break;
                case ExportAllDeclaration:
                    // Gated out of native modules; no scopes to build.
                    break;
                default:
                    // For other node types, recursively process their children
                    ProcessChildNodes(globalScope, node, currentScope);
                    break;
                // Add more cases as needed for other node types
            }
        }

        private static void AddImplicitArgumentsBinding(Scope functionScope)
        {
            // Only non-arrow function scopes have an implicit `arguments` binding.
            if (functionScope.Kind != ScopeKind.Function)
            {
                return;
            }

            if (functionScope.AstNode is ArrowFunctionExpression)
            {
                return;
            }

            // Don't force an arguments binding unless it is actually referenced.
            // This matches typical engine behavior (lazy arguments materialization) and
            // prevents every function from requiring a scope instance/field.
            if (!functionScope.NeedsArgumentsObject)
            {
                return;
            }

            // Parameter default expressions evaluate in a separate environment from body declarations.
            // When a function has parameter expressions, default initializers should still resolve the
            // implicit arguments object even if the body declares its own `arguments` binding.
            // A plain `var arguments` redeclares that implicit binding; unlike
            // a parameter or function declaration, it must not suppress its initialization.
            if (functionScope.Bindings.TryGetValue("arguments", out var existingArguments)
                && (existingArguments.Kind != BindingKind.Var
                    || existingArguments.DeclarationNode is FunctionDeclaration)
                && !Jroc.Utilities.ArgumentsObjectSemantics.HasParameterExpressions(functionScope.AstNode))
            {
                return;
            }

            // Use the function node as the declaration node so we can distinguish this implicit binding.
            var binding = new BindingInfo("arguments", BindingKind.Var, functionScope, functionScope.AstNode)
            {
                // Inform downstream analysis/normalization; still emit as object field/local.
                ClrType = typeof(JavaScriptRuntime.ArgumentsObject),
                IsStableType = false,
                // Force backing storage as a scope field so reads/writes are representable without
                // synthesizing an explicit JS var declaration.
                IsCaptured = true
            };

            functionScope.Bindings["arguments"] = binding;

            if (!Jroc.Utilities.ArgumentsObjectSemantics.UsesMappedArgumentsObject(functionScope))
            {
                return;
            }

            foreach (var parameterName in Jroc.Utilities.ArgumentsObjectSemantics.GetMappedParameterNames(functionScope))
            {
                if (functionScope.Bindings.TryGetValue(parameterName, out var parameterBinding))
                {
                    parameterBinding.IsCaptured = true;
                }
            }
        }

        private static void MarkNearestArgumentsOwnerScopeAsNeedingArguments(Scope currentScope)
        {
            // Walk upward to the nearest *non-arrow* function scope.
            var scope = currentScope;
            while (scope != null)
            {
                if (scope.Kind == ScopeKind.Function && scope.AstNode is not ArrowFunctionExpression)
                {
                    scope.NeedsArgumentsObject = true;
                    return;
                }

                scope = scope.Parent;
            }
        }

        private static Expression? UnwrapExpression(Expression? expression)
        {
            while (true)
            {
                expression = expression switch
                {
                    ParenthesizedExpression parenthesized => parenthesized.Expression,
                    ChainExpression chain => chain.Expression,
                    _ => expression
                };

                if (expression is not ParenthesizedExpression and not ChainExpression)
                {
                    return expression;
                }
            }
        }

        /// <summary>
        /// Checks if an arrow function references variables not declared locally or in parameters.
        /// </summary>
        private bool CheckArrowFunctionReferencesParentVariables(ArrowFunctionExpression arrowExpr, Scope functionScope)
        {
            if (arrowExpr.Body is BlockStatement body)
            {
                return CheckBodyReferencesParentVariables(body, functionScope);
            }
            else
            {
                // Expression body - check the expression directly
                var localVariables = new HashSet<string>(functionScope.Bindings.Keys);
                localVariables.UnionWith(functionScope.Parameters);
                return ContainsFreeVariable(arrowExpr.Body, localVariables);
            }
        }

        /// <summary>
        /// Checks if a block statement references variables not declared in the given scope or its parameters.
        /// </summary>
        private bool CheckBodyReferencesParentVariables(BlockStatement body, Scope scope)
        {
            var localVariables = new HashSet<string>(scope.Bindings.Keys);
            localVariables.UnionWith(scope.Parameters);
            return ContainsFreeVariable(body, localVariables);
        }

        /// <summary>
        /// Checks if a function expression references variables not declared locally or in parameters.
        /// </summary>
        private bool CheckFunctionReferencesParentVariables(FunctionExpression funcExpr, Scope functionScope)
        {
            if (funcExpr.Body is not BlockStatement body) return false;
            return ScopeReferencesAncestorVariables(functionScope)
                || CheckBodyReferencesParentVariables(body, functionScope);
        }

        private bool ScopeReferencesAncestorVariables(Scope scope)
            => scope.Parent != null && CollectReferencedParentVariables(scope, scope.Parent).Count > 0;

        /// <summary>
        /// Recursively collects identifiers that are not in localVariables but are in targetVariables.
        /// </summary>
        private void CollectFreeVariables(Node? node, HashSet<string> localVariables, HashSet<string> targetVariables, HashSet<string> result)
        {
            if (node == null) return;

            switch (node)
            {
                case Identifier id:
                    // If an ancestor declares this name, that binding shadows any runtime global intrinsic.
                    if (!localVariables.Contains(id.Name) && targetVariables.Contains(id.Name))
                    {
                        result.Add(id.Name);
                    }
                    break;

                case ChainExpression chain:
                    CollectFreeVariables(chain.Expression, localVariables, targetVariables, result);
                    break;

                case ParenthesizedExpression parenthesized:
                    CollectFreeVariables(parenthesized.Expression, localVariables, targetVariables, result);
                    break;

                case VariableDeclaration vd:
                    // Add declared variables to local set
                    var newLocals = new HashSet<string>(localVariables);
                    foreach (var decl in vd.Declarations)
                    {
                        if (decl.Id is Identifier vid)
                        {
                            newLocals.Add(vid.Name);
                        }
                    }
                    // Check initializers with updated local set
                    foreach (var decl in vd.Declarations)
                    {
                        CollectFreeVariables(decl.Id, newLocals, targetVariables, result);
                        CollectFreeVariables(decl.Init, newLocals, targetVariables, result);
                    }
                    break;

                case BlockStatement bs:
                    foreach (var stmt in bs.Body)
                    {
                        CollectFreeVariables(stmt, localVariables, targetVariables, result);
                    }
                    break;

                case ExpressionStatement es:
                    CollectFreeVariables(es.Expression, localVariables, targetVariables, result);
                    break;

                case ReturnStatement rs:
                    CollectFreeVariables(rs.Argument, localVariables, targetVariables, result);
                    break;

                case YieldExpression ye:
                    CollectFreeVariables(ye.Argument, localVariables, targetVariables, result);
                    break;

                case AwaitExpression ae:
                    CollectFreeVariables(ae.Argument, localVariables, targetVariables, result);
                    break;

                case ThrowStatement ts:
                    CollectFreeVariables(ts.Argument, localVariables, targetVariables, result);
                    break;

                case TryStatement ts:
                    CollectFreeVariables(ts.Block, localVariables, targetVariables, result);
                    CollectFreeVariables(ts.Handler, localVariables, targetVariables, result);
                    CollectFreeVariables(ts.Finalizer, localVariables, targetVariables, result);
                    break;

                case CatchClause cc:
                    // catch (e) { ... } introduces a new local binding for the catch parameter.
                    var catchLocals = new HashSet<string>(localVariables);
                    if (cc.Param is Identifier catchId)
                    {
                        catchLocals.Add(catchId.Name);
                    }
                    CollectFreeVariables(cc.Body, catchLocals, targetVariables, result);
                    break;

                case IfStatement ifs:
                    CollectFreeVariables(ifs.Test, localVariables, targetVariables, result);
                    CollectFreeVariables(ifs.Consequent, localVariables, targetVariables, result);
                    CollectFreeVariables(ifs.Alternate, localVariables, targetVariables, result);
                    break;

                case ForStatement fs:
                    CollectFreeVariables(fs.Init as Node, localVariables, targetVariables, result);
                    CollectFreeVariables(fs.Test, localVariables, targetVariables, result);
                    CollectFreeVariables(fs.Update, localVariables, targetVariables, result);
                    CollectFreeVariables(fs.Body, localVariables, targetVariables, result);
                    break;

                case ForOfStatement forOf:
                {
                    // The iteration variable is in scope for the loop body.
                    var loopLocals = localVariables;
                    if (forOf.Left is VariableDeclaration forOfDecl)
                    {
                        var forOfLocals = new HashSet<string>(localVariables);
                        foreach (var decl in forOfDecl.Declarations)
                        {
                            CollectBindingNames(decl.Id, forOfLocals);
                        }
                        loopLocals = forOfLocals;

                        foreach (var decl in forOfDecl.Declarations)
                        {
                            CollectFreeVariables(decl.Id, loopLocals, targetVariables, result);
                        }
                    }
                    else
                    {
                        CollectFreeVariables(forOf.Left as Node, localVariables, targetVariables, result);
                    }

                    CollectFreeVariables(forOf.Right, localVariables, targetVariables, result);
                    CollectFreeVariables(forOf.Body, loopLocals, targetVariables, result);
                    break;
                }

                case ForInStatement forIn:
                {
                    var loopLocals = localVariables;
                    if (forIn.Left is VariableDeclaration forInDecl)
                    {
                        var forInLocals = new HashSet<string>(localVariables);
                        foreach (var decl in forInDecl.Declarations)
                        {
                            CollectBindingNames(decl.Id, forInLocals);
                        }
                        loopLocals = forInLocals;
                        foreach (var decl in forInDecl.Declarations)
                        {
                            CollectFreeVariables(decl.Id, loopLocals, targetVariables, result);
                            CollectFreeVariables(decl.Init, loopLocals, targetVariables, result);
                        }
                    }
                    else
                    {
                        CollectFreeVariables(forIn.Left as Node, localVariables, targetVariables, result);
                    }

                    CollectFreeVariables(forIn.Right, localVariables, targetVariables, result);
                    CollectFreeVariables(forIn.Body, loopLocals, targetVariables, result);
                    break;
                }

                case WithStatement withStatement:
                    CollectFreeVariables(withStatement.Object, localVariables, targetVariables, result);
                    CollectFreeVariables(withStatement.Body, localVariables, targetVariables, result);
                    break;

                case WhileStatement ws:
                    CollectFreeVariables(ws.Test, localVariables, targetVariables, result);
                    CollectFreeVariables(ws.Body, localVariables, targetVariables, result);
                    break;

                case DoWhileStatement dws:
                    CollectFreeVariables(dws.Body, localVariables, targetVariables, result);
                    CollectFreeVariables(dws.Test, localVariables, targetVariables, result);
                    break;

                case SwitchStatement ss:
                    CollectFreeVariables(ss.Discriminant, localVariables, targetVariables, result);
                    foreach (var c in ss.Cases)
                    {
                        CollectFreeVariables(c, localVariables, targetVariables, result);
                    }
                    break;

                case SwitchCase sc:
                    CollectFreeVariables(sc.Test, localVariables, targetVariables, result);
                    foreach (var stmt in sc.Consequent)
                    {
                        CollectFreeVariables(stmt, localVariables, targetVariables, result);
                    }
                    break;

                case LabeledStatement labeled:
                    // Labels do not introduce bindings; traverse the labeled body.
                    CollectFreeVariables(labeled.Body, localVariables, targetVariables, result);
                    break;

                case BinaryExpression be:
                    CollectFreeVariables(be.Left, localVariables, targetVariables, result);
                    CollectFreeVariables(be.Right, localVariables, targetVariables, result);
                    break;

                case UpdateExpression upe:
                    CollectFreeVariables(upe.Argument, localVariables, targetVariables, result);
                    break;

                case UnaryExpression ue:
                    CollectFreeVariables(ue.Argument, localVariables, targetVariables, result);
                    break;

                case CallExpression ce:
                    CollectFreeVariables(ce.Callee, localVariables, targetVariables, result);
                    foreach (var arg in ce.Arguments)
                    {
                        CollectFreeVariables(arg as Node, localVariables, targetVariables, result);
                    }
                    break;

                case NewExpression ne:
                    CollectFreeVariables(ne.Callee, localVariables, targetVariables, result);
                    foreach (var arg in ne.Arguments)
                    {
                        CollectFreeVariables(arg as Node, localVariables, targetVariables, result);
                    }
                    break;

                case MemberExpression me:
                    CollectFreeVariables(me.Object, localVariables, targetVariables, result);
                    if (me.Computed)
                    {
                        CollectFreeVariables(me.Property as Node, localVariables, targetVariables, result);
                    }
                    break;

                case TemplateLiteral template:
                    // Only expressions can reference identifiers; quasis are static strings.
                    foreach (var expr in template.Expressions)
                    {
                        CollectFreeVariables(expr, localVariables, targetVariables, result);
                    }
                    break;

                case TaggedTemplateExpression tagged:
                    CollectFreeVariables(tagged.Tag, localVariables, targetVariables, result);
                    CollectFreeVariables(tagged.Quasi, localVariables, targetVariables, result);
                    break;

                case SequenceExpression se:
                    foreach (var expr in se.Expressions)
                    {
                        CollectFreeVariables(expr, localVariables, targetVariables, result);
                    }
                    break;

                case AssignmentExpression ae:
                    CollectFreeVariables(ae.Left, localVariables, targetVariables, result);
                    CollectFreeVariables(ae.Right, localVariables, targetVariables, result);
                    break;

                case AssignmentPattern ap:
                    CollectFreeVariables(ap.Left, localVariables, targetVariables, result);
                    CollectFreeVariables(ap.Right, localVariables, targetVariables, result);
                    break;

                case RestElement rest:
                    CollectFreeVariables(rest.Argument, localVariables, targetVariables, result);
                    break;

                case ObjectPattern objectPattern:
                    foreach (var propNode in objectPattern.Properties)
                    {
                        CollectFreeVariables(propNode, localVariables, targetVariables, result);
                    }
                    break;

                case ArrayPattern arrayPattern:
                    foreach (var element in arrayPattern.Elements)
                    {
                        CollectFreeVariables(element, localVariables, targetVariables, result);
                    }
                    break;

                case ConditionalExpression ce:
                    CollectFreeVariables(ce.Test, localVariables, targetVariables, result);
                    CollectFreeVariables(ce.Consequent, localVariables, targetVariables, result);
                    CollectFreeVariables(ce.Alternate, localVariables, targetVariables, result);
                    break;

                case ArrayExpression arr:
                    foreach (var elem in arr.Elements)
                    {
                        CollectFreeVariables(elem as Node, localVariables, targetVariables, result);
                    }
                    break;

                case ObjectExpression obj:
                    foreach (var prop in obj.Properties)
                    {
                        CollectFreeVariables(prop, localVariables, targetVariables, result);
                    }
                    break;

                case Property prop:
                    if (prop.Computed)
                    {
                        CollectFreeVariables(prop.Key as Node, localVariables, targetVariables, result);
                    }
                    CollectFreeVariables(prop.Value as Node, localVariables, targetVariables, result);
                    break;

                case SpreadElement spread:
                    CollectFreeVariables(spread.Argument, localVariables, targetVariables, result);
                    break;

                case FunctionDeclaration funcDecl:
                    // Process the function body with the function's local variables
                    if (funcDecl.Body is BlockStatement funcBody)
                    {
                        foreach (var stmt in funcBody.Body)
                        {
                            CollectFreeVariables(stmt, localVariables, targetVariables, result);
                        }
                    }
                    break;

                case FunctionExpression funcExpr:
                    // Process the function body with the function's local variables
                    if (funcExpr.Body is BlockStatement funcExprBody)
                    {
                        foreach (var stmt in funcExprBody.Body)
                        {
                            CollectFreeVariables(stmt, localVariables, targetVariables, result);
                        }
                    }
                    break;

                case ArrowFunctionExpression arrowExpr:
                    // Process the arrow function body
                    if (arrowExpr.Body is BlockStatement arrowBody)
                    {
                        foreach (var stmt in arrowBody.Body)
                        {
                            CollectFreeVariables(stmt, localVariables, targetVariables, result);
                        }
                    }
                    else
                    {
                        // Expression body
                        CollectFreeVariables(arrowExpr.Body, localVariables, targetVariables, result);
                    }
                    break;

                case ClassDeclaration classDecl:
                    foreach (var decorator in classDecl.Decorators)
                    {
                        CollectFreeVariables(
                            decorator.Expression, localVariables, targetVariables, result);
                    }
                    CollectFreeVariables(
                        classDecl.SuperClass,
                        localVariables,
                        targetVariables,
                        result);
                    // Process class methods and field initializers
                    foreach (var element in classDecl.Body.Body)
                    {
                        if (element is MethodDefinition mdef && mdef.Value is FunctionExpression mfunc)
                        {
                            if (mdef.Computed)
                            {
                                CollectFreeVariables(mdef.Key, localVariables, targetVariables, result);
                            }

                            // Process method body
                            if (mfunc.Body is BlockStatement mblock)
                            {
                                foreach (var stmt in mblock.Body)
                                {
                                    CollectFreeVariables(stmt, localVariables, targetVariables, result);
                                }
                            }
                        }
                        else if (element is PropertyDefinition propDef)
                        {
                            if (propDef.Computed)
                            {
                                CollectFreeVariables(propDef.Key, localVariables, targetVariables, result);
                            }

                            // Process field initializer expression
                            if (propDef.Value != null)
                            {
                                CollectFreeVariables(propDef.Value, localVariables, targetVariables, result);
                            }
                        }
                    }
                    break;

                case ClassExpression classExpr:
                    foreach (var decorator in classExpr.Decorators)
                    {
                        CollectFreeVariables(
                            decorator.Expression, localVariables, targetVariables, result);
                    }
                    CollectFreeVariables(
                        classExpr.SuperClass,
                        localVariables,
                        targetVariables,
                        result);
                    foreach (var element in classExpr.Body.Body)
                    {
                        if (element is MethodDefinition classExprMethod && classExprMethod.Value is FunctionExpression classExprFunc)
                        {
                            if (classExprMethod.Computed)
                            {
                                CollectFreeVariables(classExprMethod.Key, localVariables, targetVariables, result);
                            }

                            if (classExprFunc.Body is BlockStatement classExprBlock)
                            {
                                foreach (var stmt in classExprBlock.Body)
                                {
                                    CollectFreeVariables(stmt, localVariables, targetVariables, result);
                                }
                            }
                        }
                        else if (element is PropertyDefinition classExprProperty)
                        {
                            if (classExprProperty.Computed)
                            {
                                CollectFreeVariables(classExprProperty.Key, localVariables, targetVariables, result);
                            }

                            if (classExprProperty.Value != null)
                            {
                                CollectFreeVariables(classExprProperty.Value, localVariables, targetVariables, result);
                            }
                        }
                    }
                    break;

                default:
                    // For unknown node types, do nothing
                    break;
            }
        }

        /// <summary>
        /// Collects the names of variables from targetScope (and its ancestors) that are referenced in childScope's AST node.
        /// </summary>
        private HashSet<string> CollectReferencedParentVariables(Scope childScope, Scope targetScope)
        {
            if (_analysisCache == null)
            {
                return CollectReferencedParentVariablesCore(childScope, targetScope);
            }

            var key = (childScope, targetScope);
            if (!_analysisCache.ParentReferences.TryGetValue(key, out var references))
            {
                references = CollectReferencedParentVariablesCore(childScope, targetScope);
                _analysisCache.ParentReferences.Add(key, references);
            }
            return references;
        }

        private HashSet<string> CollectReferencedParentVariablesCore(Scope childScope, Scope targetScope)
        {
            var result = new HashSet<string>();
            if (childScope.UsesGlobalScopeSemantics)
            {
                return result;
            }

            var childLocals = new HashSet<string>(childScope.Bindings.Keys);
            childLocals.UnionWith(childScope.Parameters);
            
            // Collect all ancestor variables, not just immediate parent
            if (_analysisCache == null
                || !_analysisCache.AncestorNames.TryGetValue(targetScope, out var ancestorVariables))
            {
                ancestorVariables = new HashSet<string>();
                var currentAncestor = targetScope;
                while (currentAncestor != null)
                {
                    ancestorVariables.UnionWith(currentAncestor.Bindings.Keys);
                    currentAncestor = currentAncestor.UsesGlobalScopeSemantics ? null : currentAncestor.Parent;
                }
                _analysisCache?.AncestorNames.Add(targetScope, ancestorVariables);
            }
            
            if (childScope.AstNode != null)
            {
                // IMPORTANT: For function/arrow scopes, analyze the body, not the function node.
                // The free-variable collector intentionally stops at nested function boundaries,
                // so passing the FunctionDeclaration/FunctionExpression node would yield no results.
                switch (childScope.AstNode)
                {
                    case FunctionDeclaration fd when fd.Body is BlockStatement fdb:
                        foreach (var parameter in fd.Params)
                        {
                            CollectFreeVariables(parameter, new HashSet<string>(childScope.Parameters), ancestorVariables, result);
                        }
                        CollectFreeVariables(fdb, childLocals, ancestorVariables, result);
                        break;
                    case FunctionExpression fe when fe.Body is BlockStatement feb:
                        foreach (var parameter in fe.Params)
                        {
                            CollectFreeVariables(parameter, new HashSet<string>(childScope.Parameters), ancestorVariables, result);
                        }
                        CollectFreeVariables(feb, childLocals, ancestorVariables, result);
                        break;
                    case ArrowFunctionExpression af:
                        foreach (var parameter in af.Params)
                        {
                            CollectFreeVariables(parameter, new HashSet<string>(childScope.Parameters), ancestorVariables, result);
                        }
                        if (af.Body is BlockStatement ab)
                        {
                            CollectFreeVariables(ab, childLocals, ancestorVariables, result);
                        }
                        else
                        {
                            CollectFreeVariables(af.Body, childLocals, ancestorVariables, result);
                        }
                        break;
                    default:
                        CollectFreeVariables(childScope.AstNode, childLocals, ancestorVariables, result);
                        break;
                }
            }
            
            return result;
        }

        /// <summary>
        /// Marks variables as captured if they are referenced by any child scope.
        /// This enables optimization: uncaptured variables can use local variables instead of fields.
        /// </summary>
        private void MarkCapturedVariables(Scope scope)
        {
            // For each child scope that references parent variables
            foreach (var child in scope.Children)
            {
                // Only mark variables as captured if the child scope is a function or class scope
                // Block scopes don't create closures, so variables referenced from block scopes
                // don't need to be captured (they can use locals)
                // Function scopes create closures, class scopes have field initializers that may reference outer variables
                if (child.Kind == ScopeKind.Function || child.Kind == ScopeKind.Class)
                {
                    // Find which specific variables from this scope (and ancestors) are referenced by the child
                    var capturedVars = CollectReferencedParentVariables(child, scope);
                    foreach (var varName in capturedVars)
                    {
                        // Mark the variable in whichever ancestor scope it's declared
                        var searchScope = scope;
                        while (searchScope != null)
                        {
                            if (searchScope.Bindings.TryGetValue(varName, out var binding))
                            {
                                binding.IsCaptured = true;
                                break;
                            }
                            searchScope = searchScope.Parent;
                        }
                    }
                }
                
                // Recurse into child scopes
                MarkCapturedVariables(child);
            }
        }

        private void ProcessChildNodes(Scope globalScope, Node node, Scope currentScope)
        {
            foreach (var child in node.ChildNodes)
            {
                if (child is not null)
                {
                    BuildScopeRecursive(globalScope, child, currentScope);
                }
            }
        }
    }
}

namespace Jroc.SymbolTables
{
    public partial class SymbolTableBuilder
    {
        /// <summary>
        /// Visits parameter AST nodes inside the function scope so nested default initializers can
        /// declare any inner callables before body compilation.
        /// </summary>
        private void BuildFunctionParameterScopes(Scope globalScope, IEnumerable<Node> parameters, Scope functionScope)
        {
            foreach (var parameter in parameters)
            {
                BuildScopeRecursive(globalScope, parameter, functionScope);
            }
        }

        private static void MarkGeneratorFrameBindingsAsCaptured(Scope functionScope)
        {
            // Generator frames can suspend before ordinary local variables are consumed again.
            // Store every function-scope binding on the scope object so it survives resume.
            foreach (var binding in functionScope.Bindings.Values)
            {
                binding.IsCaptured = true;
            }
        }

        /// <summary>
        /// Helper to bind identifier parameters and destructuring patterns uniformly.
        /// </summary>
        private static void BindObjectPatternParameters(IEnumerable<Node> parameters, Scope scope)
        {
            var paramList = parameters.ToList();
            
            // Check if the last parameter is a rest parameter
            if (paramList.Count > 0 && paramList[^1] is RestElement)
            {
                scope.HasRestParameters = true;
            }
            
            foreach (var p in paramList)
            {
                if (p is Identifier id)
                {
                    if (!scope.Bindings.ContainsKey(id.Name))
                    {
                        scope.Bindings[id.Name] = new BindingInfo(id.Name, BindingKind.Var, scope, id);
                    }
                    if (!scope.Parameters.Contains(id.Name))
                    {
                        scope.Parameters.Add(id.Name);
                    }
                }
                else if (p is AssignmentPattern ap && ap.Left is Identifier apId)
                {
                    // Parameter with default value (e.g., a = 10)
                    // Extract the identifier from the left side and register it as a parameter
                    if (!scope.Bindings.ContainsKey(apId.Name))
                    {
                        scope.Bindings[apId.Name] = new BindingInfo(apId.Name, BindingKind.Var, scope, apId);
                    }
                    if (!scope.Parameters.Contains(apId.Name))
                    {
                        scope.Parameters.Add(apId.Name);
                    }
                }
                else if (p is RestElement rest)
                {
                    // Rest parameter: bind the identifier inside the RestElement
                    if (rest.Argument is Identifier restId)
                    {
                        if (!scope.Bindings.ContainsKey(restId.Name))
                        {
                            scope.Bindings[restId.Name] = new BindingInfo(restId.Name, BindingKind.Var, scope, restId);
                        }
                        // Note: Rest parameters are NOT added to scope.Parameters because they don't become IL parameters
                        // They are initialized from the ambient arguments array at runtime
                    }
                    else if (rest.Argument is ObjectPattern or ArrayPattern)
                    {
                        foreach (var bindId in EnumerateBindingIdentifiers(rest.Argument))
                        {
                            scope.Bindings[bindId.Name] = new BindingInfo(bindId.Name, BindingKind.Var, scope, bindId);
                            scope.Parameters.Add(bindId.Name);
                            scope.DestructuredParameters.Add(bindId.Name);
                        }
                    }
                }
                else if (p is ObjectPattern or ArrayPattern)
                {
                    foreach (var bindId in EnumerateBindingIdentifiers(p))
                    {
                        if (!scope.Bindings.ContainsKey(bindId.Name))
                        {
                            scope.Bindings[bindId.Name] = new BindingInfo(bindId.Name, BindingKind.Var, scope, bindId);
                        }
                        if (!scope.Parameters.Contains(bindId.Name))
                        {
                            scope.Parameters.Add(bindId.Name);
                        }
                        if (!scope.DestructuredParameters.Contains(bindId.Name))
                        {
                            scope.DestructuredParameters.Add(bindId.Name);
                        }
                    }
                }
                else if (p is AssignmentPattern { Left: ObjectPattern or ArrayPattern } patternWithDefault)
                {
                    foreach (var bindId in EnumerateBindingIdentifiers(patternWithDefault.Left))
                    {
                        if (!scope.Bindings.ContainsKey(bindId.Name))
                        {
                            scope.Bindings[bindId.Name] = new BindingInfo(bindId.Name, BindingKind.Var, scope, bindId);
                        }
                        if (!scope.Parameters.Contains(bindId.Name))
                        {
                            scope.Parameters.Add(bindId.Name);
                        }
                        if (!scope.DestructuredParameters.Contains(bindId.Name))
                        {
                            scope.DestructuredParameters.Add(bindId.Name);
                        }
                    }
                }
            }
        }

        private static IEnumerable<Identifier> EnumerateBindingIdentifiers(Node pattern)
        {
            switch (pattern)
            {
                case Identifier identifier:
                    yield return identifier;
                    yield break;

                case AssignmentPattern assignment:
                    foreach (var identifier in EnumerateBindingIdentifiers(assignment.Left))
                    {
                        yield return identifier;
                    }
                    yield break;

                case RestElement rest:
                    foreach (var identifier in EnumerateBindingIdentifiers(rest.Argument))
                    {
                        yield return identifier;
                    }
                    yield break;

                case ObjectPattern objectPattern:
                    foreach (var property in objectPattern.Properties)
                    {
                        var target = property switch
                        {
                            Property item => item.Value,
                            RestElement restProperty => restProperty.Argument,
                            _ => null
                        };
                        if (target == null)
                        {
                            continue;
                        }
                        foreach (var identifier in EnumerateBindingIdentifiers(target))
                        {
                            yield return identifier;
                        }
                    }
                    yield break;

                case ArrayPattern arrayPattern:
                    foreach (var element in arrayPattern.Elements)
                    {
                        if (element == null)
                        {
                            continue;
                        }
                        foreach (var identifier in EnumerateBindingIdentifiers(element))
                        {
                            yield return identifier;
                        }
                    }
                    yield break;
            }
        }

        private static Scope GetVarHoistingTarget(Scope currentScope)
        {
            var scope = currentScope;
            while (scope.Kind == ScopeKind.Block && !scope.IsVarHoistingScope)
            {
                scope = scope.Parent ?? scope;
            }

            return scope;
        }

        private static Scope GetOrCreateCallableBodyScope(Scope functionScope, BlockStatement bodyBlock)
        {
            if (!functionScope.HasParameterExpressions)
            {
                return functionScope;
            }

            var blockName = $"Block_L{bodyBlock.Location.Start.Line}C{bodyBlock.Location.Start.Column}";
            var existingBlock = functionScope.Children.FirstOrDefault(child =>
                child.Kind == ScopeKind.Block
                && (ReferenceEquals(child.AstNode, bodyBlock)
                    || string.Equals(child.Name, blockName, StringComparison.Ordinal)));

            if (existingBlock != null)
            {
                existingBlock.IsVarHoistingScope = true;
                return existingBlock;
            }

            return new Scope(blockName, ScopeKind.Block, functionScope, bodyBlock)
            {
                IsVarHoistingScope = true
            };
        }

        private static void BindPatternBindings(Node pattern, BindingKind kind, Scope targetScope, Node declarationNode)
        {
            switch (pattern)
            {
                case Identifier id:
                    targetScope.Bindings[id.Name] = new BindingInfo(id.Name, kind, targetScope, declarationNode);
                    return;

                case AssignmentPattern ap:
                    BindPatternBindings(ap.Left, kind, targetScope, declarationNode);
                    return;

                case RestElement re:
                    BindPatternBindings(re.Argument, kind, targetScope, declarationNode);
                    return;

                case ObjectPattern op:
                    foreach (var pnode in op.Properties)
                    {
                        if (pnode is Property prop)
                        {
                            // For pattern properties, the binding pattern is in prop.Value.
                            BindPatternBindings(prop.Value, kind, targetScope, declarationNode);
                        }
                        else if (pnode is RestElement rest)
                        {
                            BindPatternBindings(rest.Argument, kind, targetScope, declarationNode);
                        }
                    }
                    return;

                case ArrayPattern arr:
                    foreach (var el in arr.Elements.Where(el => el != null))
                    {
                        BindPatternBindings(el!, kind, targetScope, declarationNode);
                    }
                    return;

                default:
                    // Unsupported pattern node kinds are ignored here. Validation + HIR parsing
                    // will reject patterns we cannot lower.
                    return;
            }
        }


        private void BuildPatternInitializerScopes(Scope globalScope, Node pattern, Scope currentScope)
        {
            switch (pattern)
            {
                case AssignmentPattern ap:
                    BuildPatternInitializerScopes(globalScope, ap.Left, currentScope);
                    BuildScopeRecursive(globalScope, ap.Right, currentScope);
                    return;

                case RestElement re:
                    BuildPatternInitializerScopes(globalScope, re.Argument, currentScope);
                    return;

                case ObjectPattern op:
                    foreach (var pnode in op.Properties)
                    {
                        if (pnode is Property prop)
                        {
                            if (prop.Computed)
                            {
                                BuildScopeRecursive(globalScope, prop.Key as Node, currentScope);
                            }
                            BuildPatternInitializerScopes(globalScope, prop.Value, currentScope);
                        }
                        else if (pnode is RestElement rest)
                        {
                            BuildPatternInitializerScopes(globalScope, rest.Argument, currentScope);
                        }
                    }
                    return;

                case ArrayPattern arr:
                    foreach (var el in arr.Elements.Where(el => el != null))
                    {
                        BuildPatternInitializerScopes(globalScope, el!, currentScope);
                    }
                    return;
            }
        }

        private void BuildAssignmentPatternTargetScopes(Scope globalScope, Node target, Scope currentScope)
        {
            switch (target)
            {
                case MemberExpression member:
                    BuildScopeRecursive(globalScope, member.Object, currentScope);
                    if (member.Computed)
                    {
                        BuildScopeRecursive(globalScope, member.Property, currentScope);
                    }
                    return;

                case AssignmentPattern assignment:
                    BuildAssignmentPatternTargetScopes(globalScope, assignment.Left, currentScope);
                    BuildScopeRecursive(globalScope, assignment.Right, currentScope);
                    return;

                case RestElement rest:
                    BuildAssignmentPatternTargetScopes(globalScope, rest.Argument, currentScope);
                    return;

                case ObjectPattern obj:
                    foreach (var property in obj.Properties)
                    {
                        if (property is Property patternProperty)
                        {
                            if (patternProperty.Computed)
                            {
                                BuildScopeRecursive(globalScope, patternProperty.Key as Node, currentScope);
                            }

                            BuildAssignmentPatternTargetScopes(
                                globalScope,
                                patternProperty.Value,
                                currentScope);
                        }
                        else if (property is RestElement restProperty)
                        {
                            BuildAssignmentPatternTargetScopes(
                                globalScope,
                                restProperty.Argument,
                                currentScope);
                        }
                    }
                    return;

                case ArrayPattern array:
                    foreach (var element in array.Elements)
                    {
                        if (element != null)
                        {
                            BuildAssignmentPatternTargetScopes(globalScope, element, currentScope);
                        }
                    }
                    return;
            }
        }

        /// <summary>
        /// Counts the number of await expressions in a function body.
        /// Does not descend into nested functions (each gets its own count).
        /// </summary>
        private static int CountAwaitExpressions(Node? node, bool isAsyncGenerator = false)
        {
            if (node == null) return 0;

            int count = 0;

            // Ordinary async yield awaits its value; delegation awaits the iterator result.
            if (node is AwaitExpression or YieldExpression)
            {
                count = 1;
            }
            if (node is VariableDeclaration { Kind: VariableDeclarationKind.AwaitUsing })
            {
                count++;
            }
            if (isAsyncGenerator && node is ReturnStatement { Argument: not null })
            {
                count++;
            }

            // for-await-of introduces implicit awaits:
            //  - await IteratorNext(nextResult)
            //  - await AsyncIteratorClose(return()) on abrupt completion
            if (node is ForOfStatement forOf && forOf.Await)
            {
                count += 2;
            }

            // Don't descend into nested functions - they have their own await counts
            if (node is FunctionDeclaration || node is FunctionExpression || node is ArrowFunctionExpression)
            {
                return count;
            }

            foreach (var child in node.ChildNodes)
            {
                count += CountAwaitExpressions(child, isAsyncGenerator);
            }

            return count;
        }

        private static int CountYieldExpressions(Node? node)
        {
            if (node == null) return 0;

            // Yield counting is for the current function body only; do not descend into nested functions.
            if (node is FunctionDeclaration or FunctionExpression or ArrowFunctionExpression)
            {
                return 0;
            }

            int count = node is YieldExpression ? 1 : 0;

            foreach (var child in node.ChildNodes)
            {
                if (child is not null)
                {
                    count += CountYieldExpressions(child);
                }
            }

            return count;
        }
    }
}
