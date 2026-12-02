using Acornima.Ast;
using Jroc.Utilities;

namespace Jroc.SymbolTables;

public partial class SymbolTableBuilder
{
    private readonly List<(FunctionDeclaration Declaration, Scope LexicalScope)> _annexBFunctionCandidates = [];
    private bool _allowAnnexBFunctions;
    private bool _buildingInlineEvalScope;

    private void BuildAnnexBLexicalStatement(Scope globalScope, Statement statement, Scope lexicalScope)
    {
        if (_allowAnnexBFunctions && !_buildingInlineEvalScope
            && statement is FunctionDeclaration { Id: Identifier, Async: false, Generator: false } declaration)
        {
            _annexBFunctionCandidates.Add((declaration, lexicalScope));
        }

        BuildScopeRecursive(globalScope, statement, lexicalScope);
    }

    private void BuildAnnexBIfBranchScope(Scope globalScope, Statement branch, Scope parent)
    {
        if (_allowAnnexBFunctions && !_buildingInlineEvalScope
            && !ArgumentsObjectSemantics.IsStrictScope(parent)
            && branch is FunctionDeclaration { Id: Identifier id, Async: false, Generator: false } declaration)
        {
            // Annex B treats a bare if-branch declaration as a one-statement lexical block.
            // Key that scope by the identifier, leaving the declaration node for the callable scope.
            var location = declaration.Location.Start;
            var lexicalScope = new Scope($"IfFunction_L{location.Line}C{location.Column}", ScopeKind.Block, parent, id);
            BuildAnnexBLexicalStatement(globalScope, branch, lexicalScope);
            return;
        }

        BuildScopeRecursive(globalScope, branch, parent);
    }

    private void AddAnnexBFunctionBindings()
    {
        foreach (var (declaration, lexicalScope) in _annexBFunctionCandidates)
        {
            if (!ArgumentsObjectSemantics.IsStrictScope(lexicalScope))
            {
                AddAnnexBFunctionBinding(declaration, lexicalScope, declaration.Id!.Name);
            }
        }
    }

    private static void AddAnnexBFunctionBinding(FunctionDeclaration declaration, Scope lexicalScope, string name)
    {
        var target = GetVarHoistingTarget(lexicalScope);
        for (var enclosing = lexicalScope.Parent; enclosing != null; enclosing = enclosing.Parent)
        {
            if (enclosing.Bindings.TryGetValue(name, out var binding)
                && !ReferenceEquals(binding, enclosing.SimpleCatchParameter)
                && (binding.Kind is BindingKind.Let or BindingKind.Const
                    || (!ReferenceEquals(enclosing, target) && binding.Kind == BindingKind.Function)))
            {
                return;
            }

            if (ReferenceEquals(enclosing, target))
            {
                break;
            }
        }

        target.Bindings.TryGetValue(name, out var variable);
        var function = target.IsVarHoistingScope ? target.Parent : target;
        var wouldCreateArgumentsObject = name == "arguments"
            && function?.AstNode is not ArrowFunctionExpression
            && (function?.HasParameterExpressions == true
                || variable is not ({ Kind: BindingKind.Function } or { HasHoistedFunctionDeclaration: true }));
        if (function?.Parameters.Contains(name) == true
            || function?.DestructuredParameters.Contains(name) == true
            || (function?.Kind == ScopeKind.Function && wouldCreateArgumentsObject))
        {
            return;
        }

        if (variable == null || variable.Kind == BindingKind.Global)
        {
            variable = new BindingInfo(name, BindingKind.Var, target, declaration) { IsAnnexBHoistedVariable = true };
            target.Bindings[name] = variable;
        }

        lexicalScope.Bindings[name].IsAnnexBFunctionSource = true;
        variable.HasAnnexBFunctionWrite = true;
        variable.HasWrite = true;
        variable.HasNonInitializationWrite = true;
        (lexicalScope.AnnexBFunctionTargets ??= new(ReferenceEqualityComparer.Instance))[declaration] = variable;
    }
}
