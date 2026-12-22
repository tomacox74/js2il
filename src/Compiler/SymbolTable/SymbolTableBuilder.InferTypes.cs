using Acornima.Ast;
using Acornima;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Jroc.SymbolTables;

public partial class SymbolTableBuilder
{
    private const int MaxMaterializedTypedJsParameterCount = 13;

    /// <Summary>
    /// /// Infers variable CLR types from the JavaScript AST
    /// </Summary>
    private void InferVariableClrTypes(Scope scope)
    {
        InferVariableClrTypesRecursively(scope);
    }

    private void InferClassInstanceFieldClrTypes(Scope scope)
    {
        InferClassInstanceFieldClrTypesRecursively(scope);
    }

    private void InferCallableReturnClrTypes(Scope scope)
    {
        InferCallableReturnClrTypesRecursively(scope);
    }

    private void InferCallableParameterClrTypes(Scope root)
    {
        foreach (var functionScope in EnumerateScopes(root).Where(s => s.Kind == ScopeKind.Function))
        {
            if (TryGetSimpleParameterNames(functionScope.AstNode, out var parameterNames))
            {
                foreach (var (index, inferredType) in functionScope.StableParameterClrTypes)
                {
                    if (index >= 0
                        && index < parameterNames.Count
                        && functionScope.Bindings.TryGetValue(parameterNames[index], out var binding)
                        && binding.IsStableType
                        && binding.ClrType == inferredType)
                    {
                        binding.ClrType = null;
                        binding.IsStableType = false;
                    }
                }
            }

            functionScope.StableParameterClrTypes.Clear();
        }

        // Iterate to a fixed point so parameter types inferred for one callable can become
        // call-site evidence for another callable that receives that parameter. Each pass only
        // ever adds stable conclusions (parameter CLR types and unsafe flags are monotone), so the
        // analysis converges: once a pass makes no change the result is stable. There is no
        // iteration cap because the lattice height is finite (bottom -> a stable type -> unsafe per
        // parameter), which guarantees termination even for long propagation chains
        // (a -> c -> d -> e -> ...) and mutual recursion.
        while (InferCallableParameterClrTypesOnce(root))
        {
        }
    }

    private bool InferCallableParameterClrTypesOnce(Scope root)
    {
        var nodeScopes = BuildNodeScopeMap(root);
        var candidatesByScope = new Dictionary<Scope, ParameterInferenceCandidate>();
        foreach (var scope in EnumerateScopes(root).Where(s => s.Kind == ScopeKind.Function))
        {
            if (TryCreateParameterInferenceCandidate(scope, nodeScopes, out var candidate))
            {
                candidatesByScope[scope] = candidate;
            }
        }

        if (candidatesByScope.Count == 0)
        {
            return false;
        }

        var parentMap = BuildParentMap(root.AstNode);
        foreach (var candidate in candidatesByScope.Values)
        {
            if (IsWithinExportDeclaration(
                    candidate.Scope.AstNode,
                    parentMap)
                || candidate.Scope.AstNode is FunctionExpression functionExpression
                    && !HasAuditedFunctionExpressionUse(candidate.Scope, functionExpression, parentMap))
            {
                candidate.IsCallableUnsafe = true;
            }
        }

        var candidatesByMethodName = candidatesByScope.Values
            .Where(c => c.Scope.Parent?.Kind == ScopeKind.Class)
            .GroupBy(c => c.Scope.Name, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.ToArray(), StringComparer.Ordinal);

        var walker = new Jroc.Utilities.AstWalker();

        walker.Visit(root.AstNode, node =>
        {
            nodeScopes.TryGetValue(node, out var currentScope);
            currentScope ??= root;
            parentMap.TryGetValue(node, out var parent);

            if (node is CallExpression call)
            {
                if (TryResolveParameterInferenceCallTarget(call, currentScope, candidatesByScope, out var target))
                {
                    target.RecordCall(call.Arguments, currentScope, this);
                }
                return;
            }

            if (node is NewExpression newExpression)
            {
                // Statically-resolved `new Identifier(...)` constructor calls contribute the same
                // parameter evidence as direct calls. Arity mismatches and conflicting argument
                // types are handled conservatively inside RecordCall.
                if (TryResolveParameterInferenceNewTarget(newExpression, currentScope, candidatesByScope, out var newCallTarget))
                {
                    newCallTarget.RecordCall(newExpression.Arguments, currentScope, this);
                }
                return;
            }

            if (node is Identifier id)
            {
                if (parent is MemberExpression memberParent
                    && ReferenceEquals(memberParent.Property, id)
                    && !memberParent.Computed)
                {
                    return;
                }

                if (IsIdentifierDeclarationName(id, parent))
                {
                    return;
                }

                var binding = TryResolveBinding(currentScope, id.Name);
                var referencedScope = TryGetCallableScopeForBinding(root, binding);
                if (referencedScope != null
                    && candidatesByScope.TryGetValue(referencedScope, out var referencedCandidate)
                    && !IsDirectIdentifierCall(id, parent)
                    && !IsNewExpressionCallee(id, parent))
                {
                    referencedCandidate.IsCallableUnsafe = true;
                }

                if (binding?.DeclarationNode is ClassDeclaration classDecl
                    && !IsNewExpressionCallee(id, parent))
                {
                    var classScope = FindScopeByAstNode(root, classDecl);
                    if (classScope != null)
                    {
                        MarkClassMethodCandidatesUnsafe(classScope, candidatesByScope);
                    }
                }
            }

            if (node is MemberExpression member
                && TryGetStaticMemberName(member, out var methodName)
                && candidatesByMethodName.TryGetValue(methodName, out var methodCandidates)
                && !(parent is CallExpression memberCall
                     && ReferenceEquals(memberCall.Callee, member)
                     && TryResolveParameterInferenceCallTarget(memberCall, currentScope, candidatesByScope, out var resolvedMethod)
                     && methodCandidates.Contains(resolvedMethod)))
            {
                foreach (var methodCandidate in methodCandidates)
                {
                    methodCandidate.IsCallableUnsafe = true;
                }
            }
        });

        var changed = false;
        foreach (var candidate in candidatesByScope.Values)
        {
            if (candidate.IsCallableUnsafe)
            {
                continue;
            }

            for (var i = 0; i < candidate.ParameterNames.Count; i++)
            {
                if (!candidate.HasEvidence[i] || candidate.InferredTypes[i] == null)
                {
                    continue;
                }

                var inferredType = candidate.InferredTypes[i]!;
                if (!candidate.Scope.StableParameterClrTypes.TryGetValue(i, out var existing) || existing != inferredType)
                {
                    candidate.Scope.StableParameterClrTypes[i] = inferredType;
                    changed = true;
                }

                var parameterName = candidate.ParameterNames[i];
                if (candidate.Scope.Bindings.TryGetValue(parameterName, out var binding)
                    && (!binding.IsStableType || binding.ClrType != inferredType))
                {
                    binding.ClrType = inferredType;
                    binding.IsStableType = true;
                    changed = true;
                }
            }
        }

        return changed;
    }

    private bool HasAuditedFunctionExpressionUse(
        Scope scope,
        FunctionExpression functionExpression,
        IReadOnlyDictionary<Node, Node> parentMap)
    {
        parentMap.TryGetValue(functionExpression, out var parent);
        switch (parent)
        {
            case VariableDeclarator { Id: Identifier id } declarator
                when ReferenceEquals(declarator.Init, functionExpression) && scope.Parent != null:
                var binding = TryResolveBinding(scope.Parent, id.Name);
                return binding != null
                    && ReferenceEquals(binding.DeclarationNode, declarator)
                    && !binding.HasNonInitializationWrite
                    && !binding.IsScriptGlobalBinding;

            case CallExpression call:
                return ReferenceEquals(call.Callee, functionExpression);

            case MethodDefinition method:
                return scope.Parent?.Kind == ScopeKind.Class
                    && ReferenceEquals(method.Value, functionExpression);

            default:
                // Identifier-use auditing cannot see property storage, returned closures,
                // callbacks, or other escapes of the expression value itself.
                return false;
        }
    }

    private static bool TryGetStaticMemberName(MemberExpression member, out string name)
    {
        if (!member.Computed && member.Property is Identifier identifier)
        {
            name = identifier.Name;
            return true;
        }

        if (member.Computed && member.Property is Literal { Value: string literalName })
        {
            name = literalName;
            return true;
        }

        name = string.Empty;
        return false;
    }

    private sealed class ParameterInferenceCandidate
    {
        public ParameterInferenceCandidate(
            Scope scope,
            IReadOnlyList<string> parameterNames,
            IReadOnlyList<bool> hasDefaultValue,
            IReadOnlyList<bool> requiresNumericType)
        {
            Scope = scope;
            ParameterNames = parameterNames;
            RequiresNumericType = requiresNumericType;
            InferredTypes = new Type?[parameterNames.Count];
            HasEvidence = new bool[parameterNames.Count];
            IsParameterUnsafe = new bool[parameterNames.Count];
            for (var i = 0; i < hasDefaultValue.Count; i++)
            {
                // Typed parameters cannot currently represent the incoming undefined value
                // that triggers a JavaScript default initializer.
                IsParameterUnsafe[i] = hasDefaultValue[i];
            }
        }

        public Scope Scope { get; }
        public IReadOnlyList<string> ParameterNames { get; }
        public IReadOnlyList<bool> RequiresNumericType { get; }
        public Type?[] InferredTypes { get; }
        public bool[] HasEvidence { get; }
        public bool[] IsParameterUnsafe { get; }
        public bool IsCallableUnsafe { get; set; }

        public void RecordCall(in NodeList<Expression> arguments, Scope callScope, SymbolTableBuilder builder)
        {
            for (var i = 0; i < ParameterNames.Count; i++)
            {
                if (IsParameterUnsafe[i])
                {
                    continue;
                }

                if (i >= arguments.Count)
                {
                    MarkParameterUnsafe(i);
                    continue;
                }

                if (arguments[i] is SpreadElement)
                {
                    IsCallableUnsafe = true;
                    return;
                }

                if (arguments[i] is not Node arg)
                {
                    MarkParameterUnsafe(i);
                    continue;
                }

                var argType = builder.InferStableParameterArgumentClrType(arg, callScope);
                if (!IsSupportedStableParameterType(argType))
                {
                    MarkParameterUnsafe(i);
                    continue;
                }

                if (RequiresNumericType[i] && argType != typeof(double))
                {
                    MarkParameterUnsafe(i);
                    continue;
                }

                if (!HasEvidence[i])
                {
                    HasEvidence[i] = true;
                    InferredTypes[i] = argType;
                }
                else if (InferredTypes[i] != argType)
                {
                    MarkParameterUnsafe(i);
                }
            }
        }

        private void MarkParameterUnsafe(int index)
        {
            IsParameterUnsafe[index] = true;
            HasEvidence[index] = false;
            InferredTypes[index] = null;
        }
    }

    private Type? InferStableParameterArgumentClrType(Node argument, Scope callScope)
    {
        var inferredType = argument switch
        {
            NumericLiteral => typeof(double),
            StringLiteral => typeof(string),
            BooleanLiteral => typeof(bool),
            ArrayExpression => typeof(JavaScriptRuntime.Array),
            Identifier id => InferStableIdentifierArgumentClrType(callScope, id.Name),
            MemberExpression memberExpression => InferStableMemberArgumentClrType(memberExpression, callScope),
            NewExpression newExpression => InferStableNewArgumentClrType(newExpression, callScope),
            CallExpression callExpression => InferStableCallArgumentClrType(callExpression, callScope),
            NonUpdateUnaryExpression unaryExpression => InferStableUnaryArgumentClrType(unaryExpression, callScope),
            NonLogicalBinaryExpression binaryExpression => InferStableBinaryArgumentClrType(binaryExpression, callScope),
            _ => null
        };

        return IsSupportedStableParameterType(inferredType) ? inferredType : null;
    }

    private Type? InferStableBinaryArgumentClrType(
        NonLogicalBinaryExpression binaryExpression,
        Scope callScope)
    {
        if (binaryExpression.Operator is Operator.Equality
            or Operator.Inequality
            or Operator.StrictEquality
            or Operator.StrictInequality
            or Operator.LessThan
            or Operator.LessThanOrEqual
            or Operator.GreaterThan
            or Operator.GreaterThanOrEqual
            or Operator.In
            or Operator.InstanceOf)
        {
            return typeof(bool);
        }

        if (binaryExpression.Operator is not (
                Operator.Addition
                or Operator.Subtraction
                or Operator.Multiplication
                or Operator.Division
                or Operator.Remainder
                or Operator.Exponentiation
                or Operator.BitwiseAnd
                or Operator.BitwiseOr
                or Operator.BitwiseXor
                or Operator.LeftShift
                or Operator.RightShift
                or Operator.UnsignedRightShift))
        {
            return null;
        }

        if (callScope.MayUseBoundWithObject || ContainsWithStatement(callScope.AstNode))
        {
            return null;
        }

        var leftType = InferStableParameterArgumentClrType(binaryExpression.Left, callScope);
        var rightType = InferStableParameterArgumentClrType(binaryExpression.Right, callScope);

        // Requiring two proven Number operands keeps '+' away from string concatenation
        // and all numeric operators away from BigInt.
        return leftType == typeof(double) && rightType == typeof(double)
            ? typeof(double)
            : null;
    }

    private static bool ContainsWithStatement(Node node)
    {
        var containsWith = false;
        var walker = new Jroc.Utilities.AstWalker();
        walker.Visit(node, candidate =>
        {
            if (candidate is WithStatement)
            {
                containsWith = true;
            }
        });
        return containsWith;
    }

    private Type? InferStableIdentifierArgumentClrType(Scope callScope, string name)
    {
        if (callScope.MayUseBoundWithObject || ContainsWithStatement(callScope.AstNode))
        {
            return null;
        }

        var binding = TryResolveBinding(callScope, name);
        if (binding?.IsCompileTimeConstant == true)
        {
            return binding.CompileTimeConstantType switch
            {
                Jroc.Services.JavascriptType.Number => typeof(double),
                Jroc.Services.JavascriptType.String => typeof(string),
                Jroc.Services.JavascriptType.Boolean => typeof(bool),
                _ => null
            };
        }

        return binding?.IsStableType == true && IsSupportedStableParameterType(binding.ClrType)
            ? binding.ClrType
            : null;
    }

    private static Type? InferStableMemberArgumentClrType(MemberExpression memberExpression, Scope callScope)
    {
        if (memberExpression.Computed
            || memberExpression.Object is not ThisExpression
            || memberExpression.Property is not Identifier fieldId)
        {
            return null;
        }

        var classScope = FindEnclosingClassScope(callScope);
        return classScope?.StableInstanceFieldClrTypes.TryGetValue(fieldId.Name, out var fieldClrType) == true
            ? fieldClrType
            : null;
    }

    private static Type? InferStableNewArgumentClrType(NewExpression newExpression, Scope callScope)
    {
        if (callScope.MayUseBoundWithObject || ContainsWithStatement(callScope.AstNode))
        {
            return null;
        }

        if (newExpression.Callee is Identifier ctorId && string.Equals(ctorId.Name, "Array", StringComparison.Ordinal))
        {
            return IsIdentifierShadowed(callScope, "Array") ? null : typeof(JavaScriptRuntime.Array);
        }

        return null;
    }

    private Type? InferStableCallArgumentClrType(CallExpression callExpression, Scope callScope)
    {
        if (callScope.MayUseBoundWithObject || ContainsWithStatement(callScope.AstNode))
        {
            return null;
        }

        if (callExpression.Callee is Identifier calleeId)
        {
            var binding = TryResolveBinding(callScope, calleeId.Name);
            var root = FindRootScope(callScope) ?? callScope;
            var targetScope = TryGetStableDirectCallableScopeForBinding(root, binding);
            var stableReturnType = targetScope?.StableReturnClrType;
            if (IsSupportedStableParameterType(stableReturnType))
            {
                return stableReturnType;
            }
        }

        if (callExpression.Callee is not MemberExpression
            {
                Computed: false,
                Object: Identifier objectId,
                Property: Identifier propertyId
            })
        {
            return null;
        }

        if (string.Equals(objectId.Name, "Math", StringComparison.Ordinal)
            && !IsIdentifierShadowed(callScope, "Math")
            && IsSupportedMathNumberMethod(propertyId.Name))
        {
            return typeof(double);
        }

        if (string.Equals(objectId.Name, "String", StringComparison.Ordinal)
            && string.Equals(propertyId.Name, "fromCharCode", StringComparison.Ordinal)
            && !IsIdentifierShadowed(callScope, "String"))
        {
            return typeof(string);
        }

        if (string.Equals(objectId.Name, "Array", StringComparison.Ordinal)
            && !IsIdentifierShadowed(callScope, "Array"))
        {
            if (string.Equals(propertyId.Name, "of", StringComparison.Ordinal)
                || string.Equals(propertyId.Name, "from", StringComparison.Ordinal))
            {
                return typeof(JavaScriptRuntime.Array);
            }

            if (string.Equals(propertyId.Name, "isArray", StringComparison.Ordinal))
            {
                return typeof(bool);
            }
        }

        return null;
    }

    private Type? InferStableUnaryArgumentClrType(NonUpdateUnaryExpression unaryExpression, Scope callScope)
    {
        switch (unaryExpression.Operator)
        {
            case Operator.UnaryNegation:
            case Operator.UnaryPlus:
            case Operator.BitwiseNot:
                // Numeric unary operators over a provably stable double operand (e.g. `-CubeSize`)
                // produce a double. Other operand types (strings, BigInt, ...) stay conservative.
                var operandType = InferStableParameterArgumentClrType(unaryExpression.Argument, callScope);
                return operandType == typeof(double) ? typeof(double) : null;

            case Operator.LogicalNot:
                return typeof(bool);

            case Operator.TypeOf:
                return typeof(string);

            default:
                return null;
        }
    }

    private bool TryCreateParameterInferenceCandidate(
        Scope scope,
        IReadOnlyDictionary<Node, Scope> nodeScopes,
        out ParameterInferenceCandidate candidate)
    {
        candidate = null!;

        if (scope.IsAsync || scope.IsGenerator || scope.NeedsArgumentsObject || scope.HasRestParameters)
        {
            return false;
        }

        if (scope.AstNode is FunctionDeclaration declaration
            && scope.Parent?.AnnexBFunctionTargets?.ContainsKey(declaration) == true)
        {
            return false;
        }

        if (scope.Parent?.Kind != ScopeKind.Class
            && scope.AstNode is not FunctionDeclaration
            && scope.AstNode is not FunctionExpression
            && scope.AstNode is not ArrowFunctionExpression)
        {
            return false;
        }

        if (!TryGetSimpleParameterNames(scope.AstNode, out var parameterNames, out var hasDefaultValue))
        {
            return false;
        }

        if (parameterNames.Count == 0
            || parameterNames.Distinct(StringComparer.Ordinal).Count() != parameterNames.Count
            || scope.Parent?.UsesScriptSemantics == true)
        {
            return false;
        }

        if (scope.Parent?.Kind != ScopeKind.Class
            && parameterNames.Count > MaxMaterializedTypedJsParameterCount)
        {
            return false;
        }

        var requiresNumericType = new bool[parameterNames.Count];
        for (var parameterIndex = 0; parameterIndex < parameterNames.Count; parameterIndex++)
        {
            var parameterName = parameterNames[parameterIndex];
            if (!scope.Bindings.TryGetValue(parameterName, out var binding)
                || binding.IsCaptured)
            {
                return false;
            }

            var (hasNumericUpdate, hasOtherWrite) = AnalyzeParameterWrites(scope, binding, nodeScopes);
            if (hasOtherWrite || (binding.HasWrite && !hasNumericUpdate))
            {
                return false;
            }

            requiresNumericType[parameterIndex] = hasNumericUpdate;
        }

        candidate = new ParameterInferenceCandidate(
            scope,
            parameterNames,
            hasDefaultValue,
            requiresNumericType);
        return true;
    }

    private (bool HasNumericUpdate, bool HasOtherWrite) AnalyzeParameterWrites(
        Scope scope,
        BindingInfo binding,
        IReadOnlyDictionary<Node, Scope> nodeScopes)
    {
        var sawNumericUpdate = false;
        var sawOtherWrite = false;
        var walker = new Jroc.Utilities.AstWalker();

        walker.Visit(scope.AstNode, node =>
        {
            nodeScopes.TryGetValue(node, out var currentScope);
            currentScope ??= scope;

            switch (node)
            {
                case UpdateExpression { Argument: Identifier id }
                    when ReferenceEquals(TryResolveBinding(currentScope, id.Name), binding):
                    sawNumericUpdate = true;
                    break;
                case AssignmentExpression assignment
                    when IsBindingWriteTarget(assignment.Left, currentScope, binding):
                    sawOtherWrite = true;
                    break;
                case VariableDeclarator { Init: not null } declarator
                    when IsBindingWriteTarget(declarator.Id, currentScope, binding):
                    sawOtherWrite = true;
                    break;
                case FunctionDeclaration { Id: Identifier id }
                    when ReferenceEquals(TryResolveBinding(currentScope, id.Name), binding):
                    sawOtherWrite = true;
                    break;
                case ForOfStatement forOf
                    when IsLoopBindingWriteTarget(forOf.Left, currentScope, binding):
                    sawOtherWrite = true;
                    break;
                case ForInStatement forIn
                    when IsLoopBindingWriteTarget(forIn.Left, currentScope, binding):
                    sawOtherWrite = true;
                    break;
            }
        });

        return (sawNumericUpdate, sawOtherWrite);
    }

    private bool IsLoopBindingWriteTarget(Node target, Scope scope, BindingInfo binding)
    {
        if (target is not VariableDeclaration declaration)
        {
            return IsBindingWriteTarget(target, scope, binding);
        }

        return declaration.Kind == VariableDeclarationKind.Var
            && declaration.Declarations.Any(declarator =>
                IsBindingWriteTarget(declarator.Id, scope, binding));
    }

    private bool IsBindingWriteTarget(Node target, Scope scope, BindingInfo binding)
    {
        return target switch
        {
            Identifier id => ReferenceEquals(TryResolveBinding(scope, id.Name), binding),
            AssignmentPattern assignment => IsBindingWriteTarget(assignment.Left, scope, binding),
            RestElement rest => IsBindingWriteTarget(rest.Argument, scope, binding),
            ArrayPattern array => array.Elements
                .Where(element => element != null)
                .Any(element => IsBindingWriteTarget(element!, scope, binding)),
            ObjectPattern obj => obj.Properties.Any(property =>
                property switch
                {
                    Property item => IsBindingWriteTarget(item.Value, scope, binding),
                    RestElement rest => IsBindingWriteTarget(rest.Argument, scope, binding),
                    _ => false
                }),
            _ => false
        };
    }

    private static bool TryGetSimpleParameterNames(Node callableNode, out IReadOnlyList<string> parameterNames)
        => TryGetSimpleParameterNames(callableNode, out parameterNames, out _);

    private static bool TryGetSimpleParameterNames(
        Node callableNode,
        out IReadOnlyList<string> parameterNames,
        out IReadOnlyList<bool> hasDefaultValue)
    {
        parameterNames = Array.Empty<string>();
        hasDefaultValue = Array.Empty<bool>();

        NodeList<Node> parameters = callableNode switch
        {
            FunctionDeclaration functionDeclaration => functionDeclaration.Params,
            FunctionExpression functionExpression => functionExpression.Params,
            ArrowFunctionExpression arrowFunction => arrowFunction.Params,
            MethodDefinition { Value: FunctionExpression methodFunction } => methodFunction.Params,
            _ => default
        };

        var names = new List<string>(parameters.Count);
        var defaults = new List<bool>(parameters.Count);
        foreach (var parameter in parameters)
        {
            if (parameter is Identifier id)
            {
                names.Add(id.Name);
                defaults.Add(false);
                continue;
            }

            if (parameter is AssignmentPattern { Left: Identifier defaultId })
            {
                names.Add(defaultId.Name);
                defaults.Add(true);
                continue;
            }

            break;
        }

        parameterNames = names;
        hasDefaultValue = defaults;
        return names.Count > 0 || parameters.Count == 0;
    }

    private bool TryResolveParameterInferenceCallTarget(
        CallExpression call,
        Scope callScope,
        IReadOnlyDictionary<Scope, ParameterInferenceCandidate> candidatesByScope,
        out ParameterInferenceCandidate candidate)
    {
        candidate = null!;

        Scope? targetScope = null;
        if (call.Callee is Identifier calleeId)
        {
            var binding = TryResolveBinding(callScope, calleeId.Name);
            targetScope = TryGetCallableScopeForBinding(FindRootScope(callScope) ?? callScope, binding);
        }
        else if (call.Callee is FunctionExpression or ArrowFunctionExpression)
        {
            var root = FindRootScope(callScope) ?? callScope;
            targetScope = FindScopeByAstNode(root, call.Callee);
        }
        else if (call.Callee is MemberExpression member
                 && !member.Computed
                 && member.Property is Identifier methodId)
        {
            targetScope = TryGetClassMethodScopeForReceiver(callScope, member.Object, methodId.Name);
        }

        return targetScope != null && candidatesByScope.TryGetValue(targetScope, out candidate!);
    }

    private bool TryResolveParameterInferenceNewTarget(
        NewExpression newExpression,
        Scope callScope,
        IReadOnlyDictionary<Scope, ParameterInferenceCandidate> candidatesByScope,
        out ParameterInferenceCandidate candidate)
    {
        candidate = null!;

        // Only statically-known `new Identifier(...)` constructor targets contribute evidence.
        // Dynamic or computed constructor targets stay conservative.
        if (newExpression.Callee is not Identifier calleeId)
        {
            return false;
        }

        var root = FindRootScope(callScope) ?? callScope;
        var binding = TryResolveBinding(callScope, calleeId.Name);
        var classScope = binding?.DeclarationNode switch
        {
            ClassDeclaration classDeclaration => FindScopeByAstNode(root, classDeclaration),
            _ => null
        };
        var targetScope = classScope?.Children.FirstOrDefault(scope =>
            scope.Kind == ScopeKind.Function
            && string.Equals(scope.Name, "constructor", StringComparison.Ordinal))
            ?? TryGetCallableScopeForBinding(root, binding);
        return targetScope != null && candidatesByScope.TryGetValue(targetScope, out candidate!);
    }

    private Scope? TryGetCallableScopeForBinding(Scope root, BindingInfo? binding)
    {
        if (binding == null || binding.ParticipatesInAnnexBFunctionCopy)
        {
            return null;
        }

        return binding.DeclarationNode switch
        {
            FunctionDeclaration functionDeclaration => FindScopeByAstNode(root, functionDeclaration),
            FunctionExpression functionExpression => FindScopeByAstNode(root, functionExpression),
            VariableDeclarator { Init: FunctionExpression functionExpression } => FindScopeByAstNode(root, functionExpression),
            VariableDeclarator { Init: ArrowFunctionExpression arrowFunction } => FindScopeByAstNode(root, arrowFunction),
            _ => null
        };
    }

    private Scope? TryGetStableDirectCallableScopeForBinding(Scope root, BindingInfo? binding)
    {
        if (binding == null || binding.ParticipatesInAnnexBFunctionCopy)
        {
            return null;
        }

        if (binding.DeclarationNode is FunctionDeclaration functionDeclaration)
        {
            return FindScopeByAstNode(root, functionDeclaration);
        }

        if (binding.Kind == BindingKind.Const
            && binding.DeclarationNode is VariableDeclarator { Init: FunctionExpression or ArrowFunctionExpression } declarator)
        {
            return FindScopeByAstNode(root, declarator.Init);
        }

        return null;
    }

    private Scope? TryGetClassMethodScopeForReceiver(Scope callScope, Node receiver, string methodName)
    {
        if (receiver is ThisExpression)
        {
            var classScope = FindEnclosingClassScope(callScope);
            return classScope?.Children.FirstOrDefault(s =>
                s.Kind == ScopeKind.Function
                && s.Parent == classScope
                && string.Equals(s.Name, methodName, StringComparison.Ordinal));
        }

        if (receiver is MemberExpression
            {
                Object: ThisExpression,
                Computed: false,
                Property: Identifier fieldId
            })
        {
            var classScope = FindEnclosingClassScope(callScope);
            if (classScope != null
                && classScope.StableInstanceFieldUserClassNames.TryGetValue(fieldId.Name, out var receiverClassName))
            {
                var root = FindRootScope(classScope);
                var receiverClassScope = root != null ? FindClassScopeRecursive(root, receiverClassName) : null;
                return receiverClassScope?.Children.FirstOrDefault(s =>
                    s.Kind == ScopeKind.Function
                    && s.Parent == receiverClassScope
                    && string.Equals(s.Name, methodName, StringComparison.Ordinal));
            }
        }

        return null;
    }

    private static bool IsSupportedStableParameterType(Type? type)
        => type == typeof(double)
            || type == typeof(bool)
            || type == typeof(string)
            || type == typeof(JavaScriptRuntime.Array);

    private static bool IsSupportedMathNumberMethod(string? name) =>
        name != null && (name == "abs" || name == "acos" || name == "acosh" || name == "asin" || name == "asinh" ||
                         name == "atan" || name == "atan2" || name == "atanh" || name == "cbrt" || name == "ceil" ||
                         name == "clz32" || name == "cos" || name == "cosh" || name == "exp" || name == "expm1" ||
                         name == "floor" || name == "fround" || name == "hypot" || name == "imul" || name == "log" ||
                         name == "log10" || name == "log1p" || name == "log2" || name == "max" || name == "min" ||
                         name == "pow" || name == "random" || name == "round" || name == "sign" || name == "sin" ||
                         name == "sinh" || name == "sqrt" || name == "tan" || name == "tanh" || name == "trunc");

    private static bool IsIdentifierShadowed(Scope? scope, string name)
    {
        var current = scope;
        while (current != null)
        {
            if (current.Bindings.ContainsKey(name))
            {
                return true;
            }

            current = current.Parent;
        }

        return false;
    }

    private static bool IsDirectIdentifierCall(Identifier id, Node? parent)
        => parent is CallExpression call && ReferenceEquals(call.Callee, id);

    private static bool IsNewExpressionCallee(Identifier id, Node? parent)
        => parent is NewExpression newExpression && ReferenceEquals(newExpression.Callee, id);

    private static bool IsIdentifierDeclarationName(Identifier id, Node? parent)
        => parent switch
        {
            FunctionDeclaration functionDeclaration when ReferenceEquals(functionDeclaration.Id, id) => true,
            FunctionExpression functionExpression when ReferenceEquals(functionExpression.Id, id) => true,
            VariableDeclarator variableDeclarator when ReferenceEquals(variableDeclarator.Id, id) => true,
            ClassDeclaration classDeclaration when ReferenceEquals(classDeclaration.Id, id) => true,
            _ => false
        };

    private static void MarkClassMethodCandidatesUnsafe(
        Scope classScope,
        IReadOnlyDictionary<Scope, ParameterInferenceCandidate> candidatesByScope)
    {
        foreach (var methodScope in classScope.Children.Where(s => s.Kind == ScopeKind.Function))
        {
            if (candidatesByScope.TryGetValue(methodScope, out var candidate))
            {
                candidate.IsCallableUnsafe = true;
            }
        }
    }

    private static Dictionary<Node, Node> BuildParentMap(Node rootNode)
    {
        var parentMap = new Dictionary<Node, Node>(ReferenceEqualityComparer.Instance);
        var stack = new Stack<Node>();
        var walker = new Jroc.Utilities.AstWalker();
        walker.VisitWithContext(
            rootNode,
            node =>
            {
                if (stack.Count > 0)
                {
                    parentMap[node] = stack.Peek();
                }
                stack.Push(node);
            },
            node =>
            {
                if (stack.Count > 0 && ReferenceEquals(stack.Peek(), node))
                {
                    stack.Pop();
                }
            });
        return parentMap;
    }

    private Dictionary<Node, Scope> BuildNodeScopeMap(Scope root)
    {
        var scopeRoots = new Dictionary<Node, Scope>(ReferenceEqualityComparer.Instance);
        foreach (var scope in EnumerateScopes(root))
        {
            scopeRoots.TryAdd(scope.AstNode, scope);
        }
        var scopeMap = new Dictionary<Node, Scope>(ReferenceEqualityComparer.Instance);
        var scopeStack = new Stack<Scope>();
        var pushedScopes = new Stack<Scope?>();
        scopeStack.Push(root);

        var walker = new Jroc.Utilities.AstWalker();
        walker.VisitWithContext(
            root.AstNode,
            node =>
            {
                Scope? pushed = null;
                if (!ReferenceEquals(node, root.AstNode))
                {
                    scopeRoots.TryGetValue(node, out var nodeScope);
                    if (nodeScope != null && !ReferenceEquals(nodeScope, scopeStack.Peek()))
                    {
                        scopeStack.Push(nodeScope);
                        pushed = nodeScope;
                    }
                }

                pushedScopes.Push(pushed);
                scopeMap[node] = scopeStack.Peek();
            },
            _ =>
            {
                var pushed = pushedScopes.Pop();
                if (pushed != null)
                {
                    scopeStack.Pop();
                }
            });

        return scopeMap;
    }

    private static IEnumerable<Scope> EnumerateScopes(Scope scope)
    {
        yield return scope;
        foreach (var child in scope.Children)
        {
            foreach (var nested in EnumerateScopes(child))
            {
                yield return nested;
            }
        }
    }

    private static Scope? FindRootScope(Scope? scope)
    {
        var current = scope;
        while (current?.Parent != null)
        {
            current = current.Parent;
        }

        return current;
    }

    private static Scope? FindScopeByAstNode(Scope scope, Node astNode)
    {
        if (ReferenceEquals(scope.AstNode, astNode))
        {
            return scope;
        }

        foreach (var child in scope.Children)
        {
            var found = FindScopeByAstNode(child, astNode);
            if (found != null)
            {
                return found;
            }
        }

        return null;
    }

    private static Scope? FindClassScopeRecursive(Scope scope, string className)
    {
        if (scope.Kind == ScopeKind.Class && string.Equals(scope.Name, className, StringComparison.Ordinal))
        {
            return scope;
        }

        foreach (var child in scope.Children)
        {
            var found = FindClassScopeRecursive(child, className);
            if (found != null)
            {
                return found;
            }
        }

        return null;
    }

    private static Scope? FindEnclosingClassScope(Scope? scope)
    {
        var current = scope;
        while (current != null)
        {
            if (current.Kind == ScopeKind.Class)
            {
                return current;
            }

            current = current.Parent;
        }

        return null;
    }

    private void InferCallableReturnClrTypesRecursively(Scope scope)
    {
        // Very conservative: only infer stable return types when we can trivially prove
        // a single stable primitive return (bool/double) with no control-flow ambiguity.
        if (scope.Kind == ScopeKind.Function)
        {
            // Reset per-run inferred markers.
            scope.StableReturnIsThis = false;
            scope.StableReturnArrayElementClrType = null;

            // Async/generator callables never return the direct expression value in JS;
            // they return a Promise/Iterator wrapper object.
            // Inferring a primitive return CLR type here would corrupt the emitted method signature.
            scope.StableReturnClrType = (scope.IsAsync || scope.IsGenerator)
                ? null
                : InferStableReturnClrTypeForCallableScope(scope);
        }

        foreach (var child in scope.Children)
        {
            InferCallableReturnClrTypesRecursively(child);
        }
    }

    private Type? InferStableReturnClrTypeForCallableScope(Scope callableScope)
    {
        // Ignore class constructors.
        if (callableScope.Parent?.Kind == ScopeKind.Class &&
            string.Equals(callableScope.Name, "constructor", StringComparison.Ordinal))
        {
            return null;
        }

        // Class methods are commonly represented as MethodDefinition scopes (not FunctionExpression),
        // with the actual function body living on MethodDefinition.Value.
        if (callableScope.AstNode is MethodDefinition md && md.Value is FunctionExpression mfunc)
        {
            if (mfunc.Body is not BlockStatement mbody)
            {
                return null;
            }

            return InferStableReturnClrTypeFromBlockBody(callableScope, mfunc, mbody);
        }

        if (callableScope.AstNode is FunctionExpression funcExpr)
        {
            if (funcExpr.Body is not BlockStatement body)
            {
                return null;
            }

            return InferStableReturnClrTypeFromBlockBody(callableScope, funcExpr, body);
        }

        if (callableScope.AstNode is FunctionDeclaration funcDecl)
        {
            if (funcDecl.Body is not BlockStatement body)
            {
                return null;
            }

            return InferStableReturnClrTypeFromBlockBody(callableScope, funcDecl, body);
        }

        if (callableScope.AstNode is ArrowFunctionExpression arrowExpr)
        {
            // Expression-bodied arrows are an implicit return.
            if (arrowExpr.Body is not BlockStatement body)
            {
                var inferredExpr = InferExpressionClrType(arrowExpr.Body, callableScope);
                return inferredExpr == typeof(double)
                    || inferredExpr == typeof(bool)
                    || inferredExpr == typeof(JavaScriptRuntime.Array)
                    ? inferredExpr
                    : null;
            }

            return InferStableReturnClrTypeFromBlockBody(callableScope, arrowExpr, body);
        }

        return null;
    }

    private Type? InferStableReturnClrTypeFromBlockBody(Scope callableScope, Node functionBoundaryNode, BlockStatement body)
    {
        bool canInferStableArrayReturn = callableScope.Parent?.Kind != ScopeKind.Class;

        // Bail out on try/finally/catch: return epilogues in lowering are currently object-typed.
        bool hasTry = false;
        var returns = new List<ReturnStatement>();

        void Walk(Node? node)
        {
            if (node == null || hasTry)
            {
                return;
            }

            // Do not traverse into nested function boundaries.
            if (node is FunctionDeclaration or FunctionExpression or ArrowFunctionExpression)
            {
                if (!ReferenceEquals(node, functionBoundaryNode))
                {
                    return;
                }
            }

            if (node is TryStatement)
            {
                hasTry = true;
                return;
            }

            if (node is ReturnStatement rs)
            {
                returns.Add(rs);
                return;
            }

            foreach (var child in node.ChildNodes)
            {
                Walk(child);
                if (hasTry) return;
            }
        }

        Walk(body);

        if (hasTry)
        {
            return null;
        }

        // Stable `return this` inference for class instance methods.
        // If every return statement returns `this` (and there are no bare returns), we can safely
        // treat the callable as returning the receiver type for chaining.
        if (callableScope.Parent?.Kind == ScopeKind.Class
            && returns.Count > 0
            && returns.All(r => r.Argument is ThisExpression))
        {
            callableScope.StableReturnIsThis = true;
            return null;
        }

        // Multi-return array inference (non-class callables only):
        // require a final top-level return and all observed returns to resolve to Array.
        if (returns.Count > 1
            && canInferStableArrayReturn
            && body.Body.Count > 0
            && body.Body.Last() is ReturnStatement lastTopLevelReturn
            && lastTopLevelReturn.Argument != null)
        {
            var finalType = InferExpressionClrType(lastTopLevelReturn.Argument, callableScope);
            if (finalType == typeof(JavaScriptRuntime.Array)
                && returns.All(r =>
                    r.Argument != null
                    && InferExpressionClrType(r.Argument, callableScope) == typeof(JavaScriptRuntime.Array)))
            {
                callableScope.StableReturnArrayElementClrType = InferCommonStableArrayElementClrType(
                    returns
                        .Where(r => r.Argument != null)
                        .Select(r => r.Argument!),
                    callableScope);
                return typeof(JavaScriptRuntime.Array);
            }
        }

        // Require exactly one return statement.
        if (returns.Count != 1)
        {
            return null;
        }

        var onlyReturn = returns[0];
        if (onlyReturn.Argument == null)
        {
            return null;
        }

        // Special-case: class instance methods that return `this`.
        // We record this separately from StableReturnClrType because the target CLR type is a user-defined
        // generated TypeDef (not representable as a System.Type at inference time).
        if (callableScope.Parent?.Kind == ScopeKind.Class
            && onlyReturn.Argument is ThisExpression)
        {
            callableScope.StableReturnIsThis = true;
            return null;
        }

        // Require the return to be the final *top-level* statement.
        // If the return is nested (if/loop), control-flow analysis is required; we don't do that here.
        if (body.Body.Count == 0 || !ReferenceEquals(body.Body.Last(), onlyReturn))
        {
            return null;
        }

        if (onlyReturn.Argument is Identifier returnedIdentifier)
        {
            var returnedBinding = TryResolveBinding(callableScope, returnedIdentifier.Name);
            if (returnedBinding != null
                && (returnedBinding.Kind == BindingKind.Var || _unsafeNumericBindings.Contains(returnedBinding))
                && !returnedBinding.DeclaringScope.Parameters.Contains(returnedBinding.Name)
                && returnedBinding.ClrType == null)
            {
                return null;
            }
        }

        var inferred = InferExpressionClrType(onlyReturn.Argument, callableScope);

        bool IsIdentifierForcedNumericBeforeReturn(string name)
        {
            bool forcedNumeric = false;

            void Walk(Node? node)
            {
                if (node == null)
                {
                    return;
                }

                // Do not traverse into nested function boundaries.
                if (node is FunctionDeclaration or FunctionExpression or ArrowFunctionExpression)
                {
                    if (!ReferenceEquals(node, functionBoundaryNode))
                    {
                        return;
                    }
                }

                if (node is UpdateExpression ue && ue.Argument is Identifier uid && string.Equals(uid.Name, name, StringComparison.Ordinal))
                {
                    // ++/-- forces ToNumber and the variable becomes a number afterwards.
                    forcedNumeric = true;
                    return;
                }

                if (node is AssignmentExpression ae && ae.Left is Identifier aid && string.Equals(aid.Name, name, StringComparison.Ordinal))
                {
                    var rhs = InferExpressionClrType(ae.Right, callableScope);
                    if (rhs == typeof(double))
                    {
                        forcedNumeric = true;
                        return;
                    }

                    // Any clearly non-numeric assignment makes it unsafe to infer.
                    if (rhs != null && rhs != typeof(double))
                    {
                        forcedNumeric = false;
                        return;
                    }
                }

                foreach (var child in node.ChildNodes)
                {
                    Walk(child);
                }
            }

            // Walk everything except the return itself.
            foreach (var stmt in body.Body)
            {
                if (ReferenceEquals(stmt, onlyReturn))
                {
                    break;
                }
                Walk(stmt);
            }

            return forcedNumeric;
        }

        if (inferred == null && onlyReturn.Argument is Identifier rid)
        {
            // Common Prime-style pattern in class methods:
            // searchBitFalse(index) { while (...) { index++; } return index; }
            // Parameters are object-typed, but update expressions force them numeric.
            if (IsIdentifierForcedNumericBeforeReturn(rid.Name))
            {
                inferred = typeof(double);
            }
        }

        // Only allow a small, well-understood value-like primitive set.
        if (inferred == typeof(double) || inferred == typeof(bool))
        {
            return inferred;
        }

        if (canInferStableArrayReturn && inferred == typeof(JavaScriptRuntime.Array))
        {
            callableScope.StableReturnArrayElementClrType = InferExpressionArrayElementClrType(
                onlyReturn.Argument,
                callableScope);
            return inferred;
        }

        // Allow string return typing for stable String.fromCharCode(...) call sites.
        // This keeps string-return ABI specialization targeted and predictable.
        if (inferred == typeof(string)
            && onlyReturn.Argument is CallExpression returnCall
            && returnCall.Callee is MemberExpression returnMember
            && !returnMember.Computed
            && returnMember.Object is Identifier returnObject
            && returnMember.Property is Identifier returnProperty
            && string.Equals(returnObject.Name, "String", StringComparison.Ordinal)
            && string.Equals(returnProperty.Name, "fromCharCode", StringComparison.Ordinal))
        {
            return typeof(string);
        }

        return null;
    }

    void InferVariableClrTypesForScope(Scope scope)
    {
        // these are temporary gates as we slowing roll out type inference
        bool isClassMethod(Scope? scope) =>
            scope != null &&
            scope.Kind == ScopeKind.Function &&
            scope.Parent != null &&
            scope.Parent.Kind == ScopeKind.Class;

        bool isFunctionOrArrowFunction(Scope? scope) =>
            scope != null &&
            scope.Kind == ScopeKind.Function;

        // Check if this is a block scope that is a descendant of a class method,
        // without crossing another function boundary (e.g., nested function or arrow function).
        // Valid: classMethod -> block -> block -> block
        // Invalid: classMethod -> function -> block (crosses function boundary)
        bool isBlockScopeInClassMethod(Scope? scope)
        {
            if (scope == null || scope.Kind != ScopeKind.Block)
                return false;
            
            var current = scope.Parent;
            while (current != null)
            {
                if (isClassMethod(current))
                    return true; // Found class method ancestor - valid!
                
                if (current.Kind == ScopeKind.Function)
                    return false; // Hit another function before class method - invalid
                
                // Continue walking up through block scopes
                current = current.Parent;
            }
            return false;
        }

        // Check if this is a block scope that is a descendant of a function/arrow function,
        // without crossing another function boundary.
        // Valid: function -> block -> block -> block
        // Invalid: function -> function -> block (crosses function boundary)
        bool isBlockScopeInFunction(Scope? scope)
        {
            if (scope == null || scope.Kind != ScopeKind.Block)
                return false;

            var current = scope.Parent;
            while (current != null)
            {
                if (isFunctionOrArrowFunction(current))
                    return true;

                if (current.Kind == ScopeKind.Function)
                    return false;

                current = current.Parent;
            }
            return false;
        }

        // Check if this is a block scope that reaches the Global (module) scope only
        // through other block scopes (e.g., a top-level for-loop head scope or block
        // statement). These are analyzed the same way as blocks inside functions.
        // Valid: global -> block -> block
        // Invalid: global -> function -> block (covered by isBlockScopeInFunction)
        bool isBlockScopeInGlobal(Scope? scope)
        {
            if (scope == null || scope.Kind != ScopeKind.Block)
                return false;

            var current = scope.Parent;
            while (current != null)
            {
                if (current.Kind == ScopeKind.Global)
                    return true;

                if (current.Kind != ScopeKind.Block)
                    return false;

                current = current.Parent;
            }
            return false;
        }

        if (scope.Kind != ScopeKind.Global &&
            isClassMethod(scope) == false &&
            isBlockScopeInClassMethod(scope) == false &&
            isFunctionOrArrowFunction(scope) == false &&
            isBlockScopeInFunction(scope) == false &&
            isBlockScopeInGlobal(scope) == false)
        {
            return;
        }

        foreach (var binding in scope.Bindings.Values)
        {
            binding.StableElementClrType = null;
        }

        var proposedClrTypes = new Dictionary<string, Type>();
        var unitializedClrTypes = new HashSet<string>();

        // Type inference is currently conservative:
        // - We infer stable types for uncaptured variables.
        // - Additionally, we infer stable types for captured const bindings (safe: cannot be reassigned).
        foreach (var binding in scope.Bindings.Values)
        {
            if (binding.HasAnnexBFunctionWrite)
            {
                binding.IsStableType = false;
                binding.ClrType = null;
                continue;
            }

            if (binding.IsCaptured && binding.Kind != BindingKind.Const)
            {
                if (TryInferStableCapturedBindingClrType(scope, binding, proposedClrTypes, out var capturedType)
                    && capturedType != null)
                {
                    proposedClrTypes[binding.Name] = capturedType;
                }

                continue;
            }

            if (binding.DeclarationNode is VariableDeclarator variableDeclarator)
            {
                // for some types we can still infer the type later via assignments
                // this doesn't work for value types.. i.e. a number can't also be null in the CLR type system
                // to consider.. use Nullable<T> for value types in future optimizations?
                if (variableDeclarator.Init == null)
                {
                    unitializedClrTypes.Add(binding.Name);
                    continue;
                }

                if (variableDeclarator.Id is not Identifier)
                {
                    continue;
                }

                var inferredType = InferExpressionClrType(variableDeclarator.Init, scope, proposedClrTypes, binding, scope);
                if (inferredType != null)
                {
                    proposedClrTypes[binding.Name] = inferredType;
                }
            }
        }

        Scope GetScopeForNode(Scope currentScope, Node node)
        {
            return FindChildScopeByAstNode(currentScope, node) ?? currentScope;
        }

        bool ResolvesToCurrentScopeBinding(Scope currentScope, string name)
        {
            return scope.Bindings.TryGetValue(name, out var targetBinding)
                && ReferenceEquals(TryResolveBinding(currentScope, name), targetBinding);
        }

        bool AnalyzeAssignmentLikeNode(Node node, Scope currentScope)
        {
            bool changed = false;
            currentScope = GetScopeForNode(currentScope, node);

            switch (node)
            {
                case AssignmentExpression assignExpr when assignExpr.Left is Identifier identifier:
                    if (!ResolvesToCurrentScopeBinding(currentScope, identifier.Name))
                    {
                        break;
                    }

                    if (proposedClrTypes.TryGetValue(identifier.Name, out var inferredType))
                    {
                        // If any assignment conflicts with the inferred type, remove the proposed type.
                        var rightType = InferExpressionClrType(assignExpr.Right, currentScope, proposedClrTypes, scope.Bindings[identifier.Name], scope);
                        if (rightType != inferredType)
                        {
                            changed |= proposedClrTypes.Remove(identifier.Name);
                        }
                    }
                    else if (unitializedClrTypes.Contains(identifier.Name))
                    {
                        // An uninitialized variable can still be a nullable/reference type.
                        var rightType = InferExpressionClrType(assignExpr.Right, currentScope, proposedClrTypes, scope.Bindings[identifier.Name], scope);
                        if (rightType?.IsValueType == false)
                        {
                            if (!proposedClrTypes.TryGetValue(identifier.Name, out var existingType) || existingType != rightType)
                            {
                                proposedClrTypes[identifier.Name] = rightType;
                                changed = true;
                            }
                        }
                        changed |= unitializedClrTypes.Remove(identifier.Name);
                    }
                    break;

                case UpdateExpression updateExpr when updateExpr.Argument is Identifier updateVariableIdentity:
                    if (!ResolvesToCurrentScopeBinding(currentScope, updateVariableIdentity.Name))
                    {
                        break;
                    }

                    // Update expressions only valid for number types.
                    if (proposedClrTypes.TryGetValue(updateVariableIdentity.Name, out var updateInferredType)
                        && updateInferredType != typeof(double))
                    {
                        changed |= proposedClrTypes.Remove(updateVariableIdentity.Name);
                    }

                    changed |= unitializedClrTypes.Remove(updateVariableIdentity.Name);
                    break;
            }

            foreach (var child in node.ChildNodes)
            {
                changed |= AnalyzeAssignmentLikeNode(child, currentScope);
            }

            return changed;
        }

        // Walk statements to a fixpoint so assignment analysis remains order-independent:
        // later invalidation of one binding can force earlier dependent bindings to widen.
        bool assignmentInferenceChanged;
        do
        {
            assignmentInferenceChanged = false;
            foreach (var statement in scope.AstNode.ChildNodes)
            {
                assignmentInferenceChanged |= AnalyzeAssignmentLikeNode(statement, scope);
            }
        }
        while (assignmentInferenceChanged);

        // For uninitialized uncaptured bindings, also consider assignments in nested blocks/scopes.
        // This mirrors the captured-binding write analysis but is limited to reference types.
        foreach (var uninitializedBindingName in unitializedClrTypes.ToArray())
        {
            if (!scope.Bindings.TryGetValue(uninitializedBindingName, out var binding))
            {
                continue;
            }

            if (binding.IsCaptured && binding.Kind != BindingKind.Const)
            {
                continue;
            }

            var assignedType = InferCapturedBindingReferenceTypeFromWrites(scope, binding, proposedClrTypes);
            if (assignedType == null || assignedType.IsValueType)
            {
                continue;
            }

            if (!AreCapturedBindingWritesCompatible(scope, binding, assignedType, proposedClrTypes))
            {
                continue;
            }

            proposedClrTypes[uninitializedBindingName] = assignedType;
        }

        foreach (var kvp in proposedClrTypes)
        {
            var binding = scope.Bindings[kvp.Key];
            binding.ClrType = kvp.Value;
            binding.IsStableType = true;
        }
    }

    void InferVariableClrTypesRecursively(Scope scope)
    {
        InferVariableClrTypesForScope(scope);

        foreach (var childScope in scope.Children)
        {
            InferVariableClrTypesRecursively(childScope);
        }

        InferStableArrayElementClrTypesForScope(scope);
    }

    private void InferStableArrayElementClrTypesForScope(Scope scope)
    {
        var proposedClrTypes = scope.Bindings
            .Where(kvp => kvp.Value.ClrType != null)
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value.ClrType!);

        foreach (var binding in scope.Bindings.Values)
        {
            if (!binding.IsStableType || binding.ClrType != typeof(JavaScriptRuntime.Array))
            {
                binding.StableElementClrType = null;
                continue;
            }

            binding.StableElementClrType = InferStableArrayElementClrTypeFromWrites(scope, binding, proposedClrTypes);
        }
    }

    private bool TryInferStableCapturedBindingClrType(
        Scope declaringScope,
        BindingInfo binding,
        Dictionary<string, Type> proposedClrTypes,
        out Type? inferredType)
    {
        inferredType = null;

        if (!binding.IsCaptured || binding.Kind == BindingKind.Const)
        {
            return false;
        }

        if (binding.DeclarationNode is not VariableDeclarator declarator)
        {
            return false;
        }

        if (declarator.Init == null)
        {
            var assignedType = InferCapturedBindingReferenceTypeFromWrites(declaringScope, binding, proposedClrTypes);
            if (assignedType == null)
            {
                return false;
            }

            if (!AreCapturedBindingWritesCompatible(declaringScope, binding, assignedType, proposedClrTypes))
            {
                return false;
            }

            inferredType = assignedType;
            return true;
        }

        if (declarator.Id is not Identifier)
        {
            return false;
        }

        var initializerType = InferExpressionClrType(declarator.Init, declaringScope, proposedClrTypes, binding);
        if (initializerType == null || initializerType.IsValueType)
        {
            return false;
        }

        if (!AreCapturedBindingWritesCompatible(declaringScope, binding, initializerType, proposedClrTypes))
        {
            return false;
        }

        inferredType = initializerType;
        return true;
    }

    private Type? InferCapturedBindingReferenceTypeFromWrites(
        Scope scope,
        BindingInfo targetBinding,
        Dictionary<string, Type> proposedClrTypes)
    {
        if (!HasIdentifierWrites(scope, targetBinding))
        {
            return null;
        }

        Type? inferred = null;
        bool sawWrite = false;
        bool isCompatible = true;

        void WalkScope(Scope currentScope)
        {
            if (!isCompatible)
            {
                return;
            }
            // If this scope resolves the name to a different binding (shadowing), this subtree cannot
            // write to the captured binding we are validating.
            if (!ReferenceEquals(TryResolveBinding(currentScope, targetBinding.Name), targetBinding))
            {
                return;
            }

            bool IsChildScopeRoot(Node node)
                => FindChildScopeByAstNode(currentScope, node) != null;

            void WalkNode(Node? node)
            {
                if (node == null || !isCompatible)
                {
                    return;
                }

                // Nested scope roots are validated in their own scope context.
                if (!ReferenceEquals(node, currentScope.AstNode) && IsChildScopeRoot(node))
                {
                    return;
                }

                if (node is AssignmentExpression assignExpr
                    && assignExpr.Left is Identifier id
                    && ReferenceEquals(TryResolveBinding(currentScope, id.Name), targetBinding))
                {
                    if (assignExpr.Operator != Operator.Assignment)
                    {
                        isCompatible = false;
                        return;
                    }

                    var rightType = InferExpressionClrType(assignExpr.Right, currentScope, proposedClrTypes, targetBinding);
                    if (rightType == null || rightType.IsValueType)
                    {
                        isCompatible = false;
                        return;
                    }

                    sawWrite = true;
                    if (inferred == null)
                    {
                        inferred = rightType;
                        return;
                    }

                    if (inferred != rightType)
                    {
                        isCompatible = false;
                        return;
                    }
                }
                else if (node is UpdateExpression updateExpr
                    && updateExpr.Argument is Identifier updateId
                    && ReferenceEquals(TryResolveBinding(currentScope, updateId.Name), targetBinding))
                {
                    isCompatible = false;
                    return;
                }

                foreach (var child in node.ChildNodes)
                {
                    WalkNode(child);
                }
            }

            WalkNode(currentScope.AstNode);

            foreach (var childScope in currentScope.Children)
            {
                WalkScope(childScope);
            }
        }

        WalkScope(scope);
        return isCompatible && sawWrite ? inferred : null;
    }

    private bool AreCapturedBindingWritesCompatible(
        Scope scope,
        BindingInfo targetBinding,
        Type expectedType,
        Dictionary<string, Type> proposedClrTypes)
    {
        if (!HasIdentifierWrites(scope, targetBinding))
        {
            return true;
        }

        bool isCompatible = true;

        void WalkScope(Scope currentScope)
        {
            if (!isCompatible)
            {
                return;
            }

            // If this scope resolves the name to a different binding (shadowing), this subtree cannot
            // write to the captured binding we are validating.
            if (!ReferenceEquals(TryResolveBinding(currentScope, targetBinding.Name), targetBinding))
            {
                return;
            }

            bool IsChildScopeRoot(Node node)
                => FindChildScopeByAstNode(currentScope, node) != null;

            void WalkNode(Node? node)
            {
                if (node == null || !isCompatible)
                {
                    return;
                }

                // Nested scope roots are validated in their own scope context.
                if (!ReferenceEquals(node, currentScope.AstNode) && IsChildScopeRoot(node))
                {
                    return;
                }

                if (node is AssignmentExpression assignExpr
                    && assignExpr.Left is Identifier id
                    && ReferenceEquals(TryResolveBinding(currentScope, id.Name), targetBinding))
                {
                    if (assignExpr.Operator != Operator.Assignment)
                    {
                        isCompatible = false;
                        return;
                    }

                    var rightType = InferExpressionClrType(assignExpr.Right, currentScope, proposedClrTypes, targetBinding);
                    if (rightType != expectedType)
                    {
                        isCompatible = false;
                        return;
                    }
                }
                else if (node is UpdateExpression updateExpr
                    && updateExpr.Argument is Identifier updateId
                    && ReferenceEquals(TryResolveBinding(currentScope, updateId.Name), targetBinding))
                {
                    isCompatible = false;
                    return;
                }

                foreach (var child in node.ChildNodes)
                {
                    WalkNode(child);
                }
            }

            WalkNode(currentScope.AstNode);

            foreach (var childScope in currentScope.Children)
            {
                WalkScope(childScope);
            }
        }

        WalkScope(scope);
        return isCompatible;
    }

    private Type? InferCommonStableArrayElementClrType(IEnumerable<Node> returnExpressions, Scope scope)
    {
        Type? common = null;
        foreach (var returnExpr in returnExpressions)
        {
            var candidate = InferExpressionArrayElementClrType(returnExpr, scope);
            if (candidate == null)
            {
                return null;
            }

            if (common == null)
            {
                common = candidate;
                continue;
            }

            if (common != candidate)
            {
                return null;
            }
        }

        return common;
    }

    private Type? InferExpressionArrayElementClrType(Node expr, Scope? scope = null, Dictionary<string, Type>? proposedTypes = null)
    {
        static Scope? FindRootScope(Scope? s)
        {
            var current = s;
            while (current?.Parent != null)
            {
                current = current.Parent;
            }

            return current;
        }

        static Scope? FindScopeByAstNodeRecursive(Scope scopeNode, Node astNode)
        {
            if (ReferenceEquals(scopeNode.AstNode, astNode))
            {
                return scopeNode;
            }

            foreach (var child in scopeNode.Children)
            {
                var found = FindScopeByAstNodeRecursive(child, astNode);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        switch (expr)
        {
            case Identifier id when scope != null:
            {
                var binding = TryResolveBinding(scope, id.Name);
                if (binding?.IsStableType == true
                    && binding.ClrType == typeof(JavaScriptRuntime.Array))
                {
                    return binding.StableElementClrType;
                }

                return null;
            }

            case ArrayExpression arrayExpr:
            {
                Type? common = null;
                foreach (var elementNode in arrayExpr.Elements)
                {
                    if (elementNode is not Node element)
                    {
                        // Holes in array literals are not considered stable element evidence.
                        return null;
                    }

                    var elementType = InferExpressionClrType(element, scope, proposedTypes);
                    if (elementType == null || elementType.IsValueType)
                    {
                        return null;
                    }

                    if (common == null)
                    {
                        common = elementType;
                        continue;
                    }

                    if (common != elementType)
                    {
                        return null;
                    }
                }

                return common;
            }

            case CallExpression callExpr:
            {
                if (callExpr.Callee is Identifier calleeId && scope != null)
                {
                    var calleeBinding = TryResolveBinding(scope, calleeId.Name);
                    if (calleeBinding?.Kind == BindingKind.Function && calleeBinding.DeclarationNode != null)
                    {
                        var root = FindRootScope(scope);
                        if (root != null)
                        {
                            var calleeScope = FindScopeByAstNodeRecursive(root, calleeBinding.DeclarationNode);
                            if (calleeScope?.StableReturnClrType == typeof(JavaScriptRuntime.Array))
                            {
                                return calleeScope.StableReturnArrayElementClrType;
                            }
                        }
                    }
                }

                // Preserve element type for array copy-like operations.
                if (callExpr.Callee is MemberExpression member
                    && !member.Computed
                    && member.Property is Identifier methodId
                    && string.Equals(methodId.Name, "slice", StringComparison.Ordinal)
                    && InferExpressionClrType(member.Object, scope, proposedTypes) == typeof(JavaScriptRuntime.Array))
                {
                    return InferExpressionArrayElementClrType(member.Object, scope, proposedTypes);
                }

                return null;
            }
        }

        return null;
    }

    private Type? InferStableArrayElementClrTypeFromWrites(
        Scope scope,
        BindingInfo targetBinding,
        Dictionary<string, Type> proposedClrTypes)
    {
        // The write walk can only prove string elements. A nonempty literal that already
        // fails that proof cannot be repaired by later writes, regardless of aliases.
        if (targetBinding.DeclarationNode is VariableDeclarator { Init: ArrayExpression { Elements.Count: > 0 } literal }
            && InferExpressionArrayElementClrType(literal, scope, proposedClrTypes) != typeof(string))
        {
            return null;
        }

        Type? inferred = null;
        bool sawEvidence = false;
        bool isCompatible = true;
        var aliasBindings = new HashSet<BindingInfo> { targetBinding };

        static bool IsSupportedNumberLike(Type? t) =>
            t == typeof(double) || t == typeof(bool) || t == typeof(JavaScriptRuntime.JsNull);

        bool IsNeutralArrayInitialization(Node rhs, Scope currentScope, Dictionary<string, Type> proposed)
        {
            if (rhs is ArrayExpression arr)
            {
                return arr.Elements.Count == 0;
            }

            if (rhs is NewExpression ne
                && ne.Callee is Identifier ctorId
                && string.Equals(ctorId.Name, "Array", StringComparison.Ordinal))
            {
                if (ne.Arguments.Count == 0)
                {
                    return true;
                }

                if (ne.Arguments.Count == 1)
                {
                    var arg0 = ne.Arguments[0] as Node;
                    var arg0Type = arg0 != null ? InferExpressionClrType(arg0, currentScope, proposed) : null;
                    return IsSupportedNumberLike(arg0Type);
                }
            }

            return false;
        }

        void MergeCandidate(Type? candidate)
        {
            if (candidate != typeof(string))
            {
                isCompatible = false;
                return;
            }

            sawEvidence = true;
            if (inferred == null)
            {
                inferred = candidate;
                return;
            }

            if (inferred != candidate)
            {
                isCompatible = false;
            }
        }

        bool IsTargetOrAliasBinding(BindingInfo? binding) =>
            binding != null && aliasBindings.Contains(binding);

        void TrackAliasBindingFromAssignment(BindingInfo? leftBinding, Node? rightExpr, Scope currentScope)
        {
            if (leftBinding == null || rightExpr == null || ReferenceEquals(leftBinding, targetBinding))
            {
                return;
            }

            if (rightExpr is not Identifier rightIdentifier)
            {
                return;
            }

            var rightBinding = TryResolveBinding(currentScope, rightIdentifier.Name);
            if (IsTargetOrAliasBinding(rightBinding))
            {
                aliasBindings.Add(leftBinding);
            }
        }

        void ProcessArrayAssignmentRhs(Node rhs, Scope currentScope)
        {
            var rhsType = InferExpressionClrType(rhs, currentScope, proposedClrTypes);
            if (rhsType != typeof(JavaScriptRuntime.Array))
            {
                isCompatible = false;
                return;
            }

            var rhsElementType = InferExpressionArrayElementClrType(rhs, currentScope, proposedClrTypes);
            if (rhsElementType == null)
            {
                if (IsNeutralArrayInitialization(rhs, currentScope, proposedClrTypes))
                {
                    return;
                }

                isCompatible = false;
                return;
            }

            MergeCandidate(rhsElementType);
        }

        void WalkScope(Scope currentScope)
        {
            if (!isCompatible)
            {
                return;
            }

            // If this scope resolves the name to a different binding (shadowing), this subtree cannot
            // read/write the target binding.
            if (!ReferenceEquals(TryResolveBinding(currentScope, targetBinding.Name), targetBinding))
            {
                return;
            }

            bool IsChildScopeRoot(Node node)
                => FindChildScopeByAstNode(currentScope, node) != null;

            void WalkNode(Node? node)
            {
                if (node == null || !isCompatible)
                {
                    return;
                }

                // Nested scope roots are validated in their own scope context.
                if (!ReferenceEquals(node, currentScope.AstNode) && IsChildScopeRoot(node))
                {
                    return;
                }

                if (node is VariableDeclarator declarator
                    && declarator.Id is Identifier declId
                    && declarator.Init != null)
                {
                    var declBinding = TryResolveBinding(currentScope, declId.Name);
                    TrackAliasBindingFromAssignment(declBinding, declarator.Init, currentScope);
                    if (ReferenceEquals(declBinding, targetBinding))
                    {
                        ProcessArrayAssignmentRhs(declarator.Init, currentScope);
                    }
                }
                else if (node is AssignmentExpression assignExpr)
                {
                    var leftIdentifierBinding = assignExpr.Left is Identifier assignIdentifier
                        ? TryResolveBinding(currentScope, assignIdentifier.Name)
                        : null;

                    if (assignExpr.Operator == Operator.Assignment)
                    {
                        TrackAliasBindingFromAssignment(leftIdentifierBinding, assignExpr.Right, currentScope);
                    }

                    if (assignExpr.Operator != Operator.Assignment)
                    {
                        // Compound assignments against the target are not stable for element typing.
                        if (ReferenceEquals(leftIdentifierBinding, targetBinding))
                        {
                            isCompatible = false;
                            return;
                        }

                        if (assignExpr.Left is MemberExpression compoundMember
                            && compoundMember.Object is Identifier compoundMemberObjectId
                            && ReferenceEquals(TryResolveBinding(currentScope, compoundMemberObjectId.Name), targetBinding))
                        {
                            isCompatible = false;
                            return;
                        }
                    }

                    if (ReferenceEquals(leftIdentifierBinding, targetBinding))
                    {
                        ProcessArrayAssignmentRhs(assignExpr.Right, currentScope);
                    }
                    else if (assignExpr.Left is MemberExpression memberAssign
                        && memberAssign.Object is Identifier memberObjectId
                        && IsTargetOrAliasBinding(TryResolveBinding(currentScope, memberObjectId.Name)))
                    {
                        if (!memberAssign.Computed)
                        {
                            // Non-computed writes like arr.length mutate array shape; treat as unstable.
                            isCompatible = false;
                            return;
                        }

                        var indexType = InferExpressionClrType(memberAssign.Property, currentScope, proposedClrTypes);
                        if (memberAssign.Property is StringLiteral || indexType == typeof(string))
                        {
                            isCompatible = false;
                            return;
                        }

                        var rhsType = InferExpressionClrType(assignExpr.Right, currentScope, proposedClrTypes);
                        MergeCandidate(rhsType);
                    }
                }
                else if (node is UpdateExpression updateExpr)
                {
                    if (updateExpr.Argument is Identifier updateId
                        && ReferenceEquals(TryResolveBinding(currentScope, updateId.Name), targetBinding))
                    {
                        isCompatible = false;
                        return;
                    }

                    if (updateExpr.Argument is MemberExpression memberUpdate
                        && memberUpdate.Object is Identifier updateObjectId
                        && IsTargetOrAliasBinding(TryResolveBinding(currentScope, updateObjectId.Name)))
                    {
                        isCompatible = false;
                        return;
                    }
                }

                foreach (var child in node.ChildNodes)
                {
                    WalkNode(child);
                }
            }

            WalkNode(currentScope.AstNode);

            foreach (var childScope in currentScope.Children)
            {
                WalkScope(childScope);
            }
        }

        WalkScope(scope);
        return isCompatible && sawEvidence ? inferred : null;
    }

    private void InferClassInstanceFieldClrTypesRecursively(Scope scope)
    {
        if (scope.Kind == ScopeKind.Class)
        {
            scope.RequiresDynamicInstanceProperties = ClassMayUseReplacementReceiver(scope, new HashSet<Scope>());
        }

        if (scope.Kind == ScopeKind.Class && scope.AstNode is ClassDeclaration classDecl)
        {
            InferClassInstanceFieldClrTypesForClassScope(scope, classDecl);
        }

        foreach (var childScope in scope.Children)
        {
            InferClassInstanceFieldClrTypesRecursively(childScope);
        }
    }

    private bool ClassMayUseReplacementReceiver(Scope classScope, HashSet<Scope> visited)
    {
        if (!visited.Add(classScope))
        {
            return true;
        }

        var superClass = classScope.AstNode switch
        {
            ClassDeclaration declaration => declaration.SuperClass,
            ClassExpression expression => expression.SuperClass,
            _ => null
        };
        if (superClass == null)
        {
            return false;
        }

        if (superClass is Identifier identifier)
        {
            var binding = TryResolveBinding(classScope.Parent ?? classScope, identifier.Name);
            if (binding?.ClassScope is { } baseScope)
            {
                return ClassMayUseReplacementReceiver(baseScope, visited);
            }

            if ((binding == null || binding.Kind == BindingKind.Global)
                && _runtimeIntrinsicCatalog.TryGetIntrinsicObject(identifier.Name, out var intrinsic)
                && intrinsic?.Type is { IsClass: true, IsSealed: false })
            {
                return false;
            }
        }

        // Function-valued and sealed native bases construct a JS receiver distinct from the CLR instance.
        return true;
    }

    private void InferClassInstanceFieldClrTypesForClassScope(Scope classScope, ClassDeclaration classDecl)
    {
        // Clear any previous results (builder should be single-use, but keep this deterministic).
        classScope.StableInstanceFieldClrTypes.Clear();
        classScope.StableInstanceFieldUserClassNames.Clear();

        if (classScope.RequiresDynamicInstanceProperties)
        {
            return;
        }

        var proposedClr = new Dictionary<string, Type>(StringComparer.Ordinal);
        var proposedUserClass = new Dictionary<string, string>(StringComparer.Ordinal);
        var conflicted = new HashSet<string>(StringComparer.Ordinal);
        var nodeScopes = BuildNodeScopeMap(classScope);

        void MarkConflict(string name)
        {
            conflicted.Add(name);
            proposedClr.Remove(name);
            proposedUserClass.Remove(name);
        }

        void ProposeClr(string name, Type? t)
        {
            if (string.IsNullOrEmpty(name)) return;
            if (conflicted.Contains(name)) return;

            // Mixing user-class and primitive proposals is non-stable.
            if (proposedUserClass.ContainsKey(name))
            {
                MarkConflict(name);
                return;
            }

            // Any unknown assignment makes the field non-stable.
            if (t == null)
            {
                MarkConflict(name);
                return;
            }

            if (!proposedClr.TryGetValue(name, out var existing))
            {
                proposedClr[name] = t;
                return;
            }

            if (existing != t)
            {
                MarkConflict(name);
            }
        }

        void ProposeUserClass(string name, string? jsClassName)
        {
            if (string.IsNullOrEmpty(name)) return;
            if (conflicted.Contains(name)) return;

            // Any unknown assignment makes the field non-stable.
            if (string.IsNullOrEmpty(jsClassName))
            {
                MarkConflict(name);
                return;
            }

            // Mixing primitive and user-class proposals is non-stable.
            if (proposedClr.ContainsKey(name))
            {
                MarkConflict(name);
                return;
            }

            if (!proposedUserClass.TryGetValue(name, out var existing))
            {
                proposedUserClass[name] = jsClassName;
                return;
            }

            if (!string.Equals(existing, jsClassName, StringComparison.Ordinal))
            {
                MarkConflict(name);
            }
        }

        string? TryInferNewExpressionUserClassName(Node expr)
        {
            if (expr is not NewExpression ne)
            {
                return null;
            }

            if (ne.Callee is not Identifier calleeId)
            {
                return null;
            }

            // Only treat it as a stable user class if we can resolve a class scope with that name.
            var root = classScope;
            while (root.Parent != null)
            {
                root = root.Parent;
            }

            static Scope? FindClassScopeRecursive(Scope scope, string className)
            {
                foreach (var child in scope.Children)
                {
                    if (child.Kind == ScopeKind.Class && string.Equals(child.Name, className, StringComparison.Ordinal))
                    {
                        return child;
                    }

                    var found = FindClassScopeRecursive(child, className);
                    if (found != null)
                    {
                        return found;
                    }
                }

                return null;
            }

            var classScopeMatch = FindClassScopeRecursive(root, calleeId.Name);
            return classScopeMatch != null ? calleeId.Name : null;
        }

        Type? TryInferNewExpressionIntrinsicClrType(Node expr)
        {
            if (expr is not NewExpression ne)
            {
                return null;
            }

            if (ne.Callee is not Identifier calleeId)
            {
                return null;
            }

            // If the callee name maps to an intrinsic runtime type, infer that CLR type.
            // This enables strongly-typed class fields for patterns like: this.buf = new Int32Array(n)
            // (and similar intrinsic constructors).
            return _runtimeIntrinsicCatalog.TryGetIntrinsicObject(calleeId.Name, out var intrinsic) && intrinsic != null
                ? intrinsic.Type
                : null;
        }

        Type? InferClassFieldExpressionClrType(Node expr, Scope currentScope)
        {
            switch (expr)
            {
                case Identifier id:
                {
                    var binding = TryResolveBinding(currentScope, id.Name);
                    return binding?.IsStableType == true ? binding.ClrType : null;
                }
                case NumericLiteral:
                    return typeof(double);
                case StringLiteral:
                    return typeof(string);
                case BooleanLiteral:
                    return typeof(bool);
                case NullLiteral:
                    return typeof(JavaScriptRuntime.JsNull);
                case Literal regexLiteral when regexLiteral.Raw != null && regexLiteral.Raw.TrimStart().StartsWith("/", StringComparison.Ordinal):
                    return typeof(JavaScriptRuntime.RegExp);
                case MemberExpression me when me.Object is ThisExpression && !me.Computed:
                {
                    var name = me.Property switch
                    {
                        Identifier id => id.Name,
                        PrivateIdentifier pid => pid.Name,
                        _ => null
                    };

                    if (name != null && proposedClr.TryGetValue(name, out var existingType))
                    {
                        return existingType;
                    }

                    return null;
                }
                case NonLogicalBinaryExpression binExpr:
                {
                    var leftType = InferClassFieldExpressionClrType(binExpr.Left, currentScope);
                    var rightType = InferClassFieldExpressionClrType(binExpr.Right, currentScope);

                    switch (binExpr.Operator)
                    {
                        case Operator.Addition:
                        {
                            if (leftType == typeof(string) || rightType == typeof(string))
                            {
                                return typeof(string);
                            }

                            bool leftIsSupportedNumberLike = leftType == typeof(double) || leftType == typeof(bool) || leftType == typeof(JavaScriptRuntime.JsNull);
                            bool rightIsSupportedNumberLike = rightType == typeof(double) || rightType == typeof(bool) || rightType == typeof(JavaScriptRuntime.JsNull);

                            return (leftIsSupportedNumberLike && rightIsSupportedNumberLike) ? typeof(double) : null;
                        }
                        case Operator.Subtraction:
                        case Operator.Multiplication:
                        case Operator.Division:
                        case Operator.Remainder:
                        case Operator.Exponentiation:
                        {
                            bool leftIsSupportedNumberLike = leftType == typeof(double) || leftType == typeof(bool) || leftType == typeof(JavaScriptRuntime.JsNull);
                            bool rightIsSupportedNumberLike = rightType == typeof(double) || rightType == typeof(bool) || rightType == typeof(JavaScriptRuntime.JsNull);
                            return (leftIsSupportedNumberLike && rightIsSupportedNumberLike) ? typeof(double) : null;
                        }
                        case Operator.BitwiseAnd:
                        case Operator.BitwiseOr:
                        case Operator.BitwiseXor:
                        case Operator.LeftShift:
                        case Operator.RightShift:
                            return InferSignedBitwiseResultType(leftType, rightType);
                        case Operator.UnsignedRightShift:
                            return typeof(double);
                    }

                    return null;
                }
                case NonUpdateUnaryExpression unaryExpr:
                {
                    if (unaryExpr.Operator == Operator.BitwiseNot)
                    {
                        return typeof(double);
                    }

                    return null;
                }
            }

            return null;
        }

        // Include class field initializers: `field = <expr>`.
        foreach (var pdef in classDecl.Body.Body.Where(n => n is PropertyDefinition).Cast<PropertyDefinition>())
        {
            if (pdef.Static)
            {
                continue;
            }

            string? name = pdef.Key switch
            {
                Identifier id => id.Name,
                PrivateIdentifier pid => pid.Name,
                _ => null
            };

            if (name == null)
            {
                continue;
            }

            if (pdef.Value is Node init)
            {
                var userClassName = TryInferNewExpressionUserClassName(init);
                if (userClassName != null)
                {
                    ProposeUserClass(name, userClassName);
                }
                else
                {
                    var intrinsicClr = TryInferNewExpressionIntrinsicClrType(init);
                    ProposeClr(name, intrinsicClr ?? InferExpressionClrType(init));
                }
            }
        }

        void Walk(Node? node, Scope currentScope)
        {
            if (node == null) return;
            if (nodeScopes.TryGetValue(node, out var nodeScope))
            {
                currentScope = nodeScope;
            }

            // Assignment: this.x = <expr>
            if (node is AssignmentExpression assign
                && assign.Left is MemberExpression me
                && me.Object is ThisExpression
                && !me.Computed)
            {
                var propName = me.Property switch
                {
                    Identifier id => id.Name,
                    PrivateIdentifier pid => pid.Name,
                    _ => null
                };

                if (propName != null)
                {
                    var userClassName = TryInferNewExpressionUserClassName(assign.Right);
                    if (userClassName != null)
                    {
                        ProposeUserClass(propName, userClassName);
                    }
                    else
                    {
                        var intrinsicClr = TryInferNewExpressionIntrinsicClrType(assign.Right);
                        ProposeClr(propName, intrinsicClr ?? InferClassFieldExpressionClrType(assign.Right, currentScope));
                    }
                }
            }

            // Update: this.x++ / this.x--
            if (node is UpdateExpression update
                && update.Argument is MemberExpression ume
                && ume.Object is ThisExpression
                && !ume.Computed)
            {
                var propName = ume.Property switch
                {
                    Identifier id => id.Name,
                    PrivateIdentifier pid => pid.Name,
                    _ => null
                };
                if (propName != null)
                {
                    // Update expressions are numeric.
                    ProposeClr(propName, typeof(double));
                }
            }

            foreach (var child in node.ChildNodes)
            {
                Walk(child, currentScope);
            }
        }

        // Walk all method bodies and collect assignments.
        foreach (var method in classDecl.Body.Body.Where(n => n is MethodDefinition).Cast<MethodDefinition>())
        {
            if (method.Value is FunctionExpression fe)
            {
                var methodScope = FindScopeByAstNode(classScope, fe) ?? classScope;
                Walk(fe.Body, methodScope);
            }
            else if (method.Value is not null)
            {
                // Normal class methods (including getters/setters) are typically FunctionExpression,
                // but walk any other representation to avoid missing assignments.
                Walk(method.Value, classScope);
            }
        }

        // Persist stable results.
        foreach (var kvp in proposedClr)
        {
            classScope.StableInstanceFieldClrTypes[kvp.Key] = kvp.Value;
        }

        foreach (var kvp in proposedUserClass)
        {
            classScope.StableInstanceFieldUserClassNames[kvp.Key] = kvp.Value;
        }
    }

    Type? InferExpressionClrType(Node expr, Scope? scope = null, Dictionary<string, Type>? proposedTypes = null, BindingInfo? excludedBinding = null, Scope? inferenceRootScope = null)
    {
        static bool IsSupportedNumberLike(Type? t) =>
            t == typeof(double) || t == typeof(bool) || t == typeof(JavaScriptRuntime.JsNull);

        Scope? FindEnclosingClassScope(Scope? s)
        {
            var current = s;
            while (current != null)
            {
                if (current.Kind == ScopeKind.Class)
                {
                    return current;
                }
                current = current.Parent;
            }
            return null;
        }

        static Scope? FindRootScope(Scope? s)
        {
            var current = s;
            while (current?.Parent != null)
            {
                current = current.Parent;
            }
            return current;
        }

        static Scope? FindScopeByAstNode(Scope scopeNode, Node astNode)
        {
            if (ReferenceEquals(scopeNode.AstNode, astNode))
            {
                return scopeNode;
            }

            foreach (var child in scopeNode.Children)
            {
                var found = FindScopeByAstNode(child, astNode);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        static Scope? FindClassScopeRecursive(Scope scope, string className)
        {
            if (scope.Kind == ScopeKind.Class && string.Equals(scope.Name, className, StringComparison.Ordinal))
            {
                return scope;
            }

            foreach (var child in scope.Children)
            {
                var found = FindClassScopeRecursive(child, className);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        static Scope? FindScopeByAstNodeRecursive(Scope scope, Node astNode)
        {
            if (ReferenceEquals(scope.AstNode, astNode))
            {
                return scope;
            }

            foreach (var child in scope.Children)
            {
                var found = FindScopeByAstNodeRecursive(child, astNode);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        switch (expr)
        {
            case Identifier id:
            {
                // First check proposedTypes (types being inferred in current pass)
                if (proposedTypes != null && proposedTypes.TryGetValue(id.Name, out var proposedType))
                {
                    return proposedType;
                }
                
                // Then look up the identifier's type from bindings in the current scope or parent scopes
                if (scope != null)
                {
                    var currentScope = scope;
                    while (currentScope != null)
                    {
                        if (currentScope.Bindings.TryGetValue(id.Name, out var binding))
                        {
                            if (proposedTypes != null
                                && excludedBinding != null
                                && ReferenceEquals(binding, excludedBinding))
                            {
                                return null;
                            }

                            if (binding.ClrType != null)
                            {
                                return binding.ClrType;
                            }

                            if (proposedTypes != null
                                && inferenceRootScope != null
                                && ReferenceEquals(currentScope, inferenceRootScope))
                            {
                                return null;
                            }

                            if (binding.DeclarationNode is VariableDeclarator { Init: not null } declarator
                                && declarator.Id is Identifier)
                            {
                                var initializerType = InferExpressionClrType(declarator.Init, currentScope, proposedTypes, excludedBinding, inferenceRootScope);
                                if (initializerType != null)
                                {
                                    return initializerType;
                                }
                            }
                        }
                        currentScope = currentScope.Parent;
                    }
                }
                return null;
            }
            case NumericLiteral:
                return typeof(double);
            case StringLiteral:
                return typeof(string);
            case BooleanLiteral:
                return typeof(bool);
            case NullLiteral:
                // Treat JavaScript `null` as a distinct known value.
                return typeof(JavaScriptRuntime.JsNull);
            case Literal regexLiteral when regexLiteral.Raw != null && regexLiteral.Raw.TrimStart().StartsWith("/", StringComparison.Ordinal):
                return typeof(JavaScriptRuntime.RegExp);
            case ArrayExpression:
                // Array literals always compile to the runtime Array implementation.
                return typeof(JavaScriptRuntime.Array);
            case NewExpression ne:
            {
                // new Array(...)
                if (ne.Callee is Identifier ctorId && string.Equals(ctorId.Name, "Array", StringComparison.Ordinal))
                {
                    return IsIdentifierShadowed(scope, "Array") ? null : typeof(JavaScriptRuntime.Array);
                }

                // new <Intrinsic>(...) (e.g., Int32Array)
                if (ne.Callee is Identifier intrinsicCtorId)
                {
                    return _runtimeIntrinsicCatalog.TryGetIntrinsicObject(intrinsicCtorId.Name, out var intrinsic) && intrinsic != null
                        ? intrinsic.Type
                        : null;
                }

                return null;
            }
            case MemberExpression me:
            {
                // this.<field>
                if (me.Object is ThisExpression && !me.Computed)
                {
                    var fieldName = me.Property switch
                    {
                        Identifier fid => fid.Name,
                        PrivateIdentifier pid => pid.Name,
                        _ => null
                    };

                    if (!string.IsNullOrEmpty(fieldName))
                    {
                        var classScope = FindEnclosingClassScope(scope);
                        if (classScope != null && classScope.StableInstanceFieldClrTypes.TryGetValue(fieldName, out var fieldClrType))
                        {
                            return fieldClrType;
                        }
                    }

                    return null;
                }

                // <expr>.length
                if (!me.Computed && me.Property is Identifier propId && string.Equals(propId.Name, "length", StringComparison.Ordinal))
                {
                    var receiverType = InferExpressionClrType(me.Object, scope, proposedTypes, inferenceRootScope: inferenceRootScope);
                    if (receiverType == typeof(JavaScriptRuntime.Array)
                        || (receiverType != null && typeof(JavaScriptRuntime.TypedArrayBase).IsAssignableFrom(receiverType)))
                    {
                        return typeof(double);
                    }
                }

                // <typedArray>[index]
                if (me.Computed)
                {
                    var receiverType = InferExpressionClrType(me.Object, scope, proposedTypes, inferenceRootScope: inferenceRootScope);
                    if (receiverType != null && typeof(JavaScriptRuntime.TypedArrayBase).IsAssignableFrom(receiverType))
                    {
                        var indexType = InferExpressionClrType(me.Property, scope, proposedTypes, inferenceRootScope: inferenceRootScope);
                        // Numeric index required (JS will ToNumber, but we only infer when it's already clearly number-like).
                        if (IsSupportedNumberLike(indexType))
                        {
                            return typeof(double);
                        }
                    }

                    if (receiverType == typeof(JavaScriptRuntime.Array))
                    {
                        var indexType = InferExpressionClrType(me.Property, scope, proposedTypes, inferenceRootScope: inferenceRootScope);
                        if (IsSupportedNumberLike(indexType))
                        {
                            return InferExpressionArrayElementClrType(me.Object, scope, proposedTypes);
                        }
                    }
                }

                return null;
            }
            case CallExpression ce:
            {
                if (ce.Callee is Identifier { Name: "require" }
                    && scope != null
                    && TryResolveBinding(scope, "require") is { } requireBinding
                    && requireBinding.DeclaringScope.Kind == ScopeKind.Global
                    && requireBinding.DeclaringScope.Parameters.Contains("require")
                    && ReferenceEquals(requireBinding.DeclarationNode, requireBinding.DeclaringScope.AstNode)
                    && !requireBinding.HasWrite
                    && ce.Arguments.Count == 1
                    && ce.Arguments[0] is Literal { Value: string moduleSpecifier })
                {
                    return ResolveNodeModuleType(NormalizeModuleName(moduleSpecifier));
                }

                // Direct call to a known function declaration/expression binding.
                // If the callee has a stable inferred return type, propagate it to this expression.
                if (ce.Callee is Identifier calleeId && scope != null)
                {
                    var calleeBinding = TryResolveBinding(scope, calleeId.Name);
                    var root = FindRootScope(scope);
                    var calleeScope = root != null
                        ? TryGetStableDirectCallableScopeForBinding(root, calleeBinding)
                        : null;
                    var stableReturn = calleeScope?.StableReturnClrType;
                    if (IsSupportedStableParameterType(stableReturn))
                    {
                        return stableReturn;
                    }
                }

                // Math.*(...) numeric helpers
                // (e.g., const q = Math.ceil(Math.sqrt(this.sieveSizeInBits));)
                if (ce.Callee is MemberExpression mathMe &&
                    !mathMe.Computed &&
                    mathMe.Object is Identifier mathId &&
                    string.Equals(mathId.Name, "Math", StringComparison.Ordinal) &&
                    mathMe.Property is Identifier mathMethodId &&
                    !IsIdentifierShadowed(scope, "Math") &&
                    IsSupportedMathNumberMethod(mathMethodId.Name))
                {
                    return typeof(double);
                }

                // Calls to function declarations with stable inferred primitive return types.
                if (ce.Callee is Identifier functionId && scope != null)
                {
                    var resolvedBinding = TryResolveBinding(scope, functionId.Name);
                    if (resolvedBinding is { ParticipatesInAnnexBFunctionCopy: false, DeclarationNode: FunctionDeclaration functionDecl })
                    {
                        var root = FindRootScope(scope);
                        var functionScope = root != null ? FindScopeByAstNode(root, functionDecl) : null;
                        var stableReturnType = functionScope?.StableReturnClrType;
                        if (stableReturnType == typeof(double) || stableReturnType == typeof(bool) || stableReturnType == typeof(string))
                        {
                            return stableReturnType;
                        }
                    }
                }

                // this.<field>.<method>(...) where <field> is a user-class instance
                // and the method has a stable inferred primitive return type.
                if (ce.Callee is MemberExpression userMethodMe
                    && !userMethodMe.Computed
                    && userMethodMe.Property is Identifier userMethodId
                    && userMethodMe.Object is MemberExpression receiverFieldMe
                    && receiverFieldMe.Object is ThisExpression
                    && !receiverFieldMe.Computed
                    && receiverFieldMe.Property is Identifier receiverFieldId)
                {
                    var classScope = FindEnclosingClassScope(scope);
                    if (classScope != null
                        && classScope.StableInstanceFieldUserClassNames.TryGetValue(receiverFieldId.Name, out var receiverUserClassName)
                        && !string.IsNullOrEmpty(receiverUserClassName))
                    {
                        var root = FindRootScope(classScope);
                        if (root != null)
                        {
                            var receiverClassScope = FindClassScopeRecursive(root, receiverUserClassName);
                            if (receiverClassScope != null)
                            {
                                var methodScope = receiverClassScope.Children.FirstOrDefault(s =>
                                    s.Kind == ScopeKind.Function &&
                                    s.Parent?.Kind == ScopeKind.Class &&
                                    string.Equals(s.Name, userMethodId.Name, StringComparison.Ordinal));

                                if (methodScope?.StableReturnClrType == typeof(double) || methodScope?.StableReturnClrType == typeof(bool))
                                {
                                    return methodScope.StableReturnClrType;
                                }
                            }
                        }
                    }
                }

                // Array.of(...) / Array.from(...)
                if (ce.Callee is MemberExpression me
                    && !me.Computed
                    && me.Object is Identifier objId
                    && string.Equals(objId.Name, "Array", StringComparison.Ordinal)
                    && !IsIdentifierShadowed(scope, "Array"))
                {
                    if (me.Property is Identifier propId)
                    {
                        if (string.Equals(propId.Name, "of", StringComparison.Ordinal))
                        {
                            return typeof(JavaScriptRuntime.Array);
                        }
                        if (string.Equals(propId.Name, "from", StringComparison.Ordinal))
                        {
                            return typeof(JavaScriptRuntime.Array);
                        }
                        if (string.Equals(propId.Name, "isArray", StringComparison.Ordinal))
                        {
                            return typeof(bool);
                        }
                    }
                }

                // String.fromCharCode(...)
                if (ce.Callee is MemberExpression stringMe
                    && !stringMe.Computed
                    && stringMe.Object is Identifier stringId
                    && string.Equals(stringId.Name, "String", StringComparison.Ordinal)
                    && stringMe.Property is Identifier stringMethodId
                    && string.Equals(stringMethodId.Name, "fromCharCode", StringComparison.Ordinal)
                    && !IsIdentifierShadowed(scope, "String"))
                {
                    return typeof(string);
                }

                // Array instance methods - use reflection to get return type
                if (ce.Callee is MemberExpression instanceMe && instanceMe.Property is Identifier methodId)
                {
                    var receiverType = InferExpressionClrType(instanceMe.Object, scope, proposedTypes, inferenceRootScope: inferenceRootScope);
                    if (receiverType == typeof(JavaScriptRuntime.Array))
                    {
                        if (string.Equals(
                                methodId.Name,
                                "slice",
                                StringComparison.Ordinal))
                        {
                            return typeof(JavaScriptRuntime.Array);
                        }

                        // Use reflection to determine return type of Array methods
                        // GetMethods to handle overloads - we just need to check if any overload returns a specific type
                        var methods = receiverType.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
                            .Where(m => string.Equals(m.Name, methodId.Name, StringComparison.Ordinal))
                            .ToList();
                        
                        if (methods.Count > 0)
                        {
                            // Check if all overloads have the same return type
                            var returnType = methods[0].ReturnType;
                            if (methods.All(m => m.ReturnType == returnType) && returnType != typeof(void))
                            {
                                // Only return primitive types that we can safely infer
                                if (returnType == typeof(bool) || returnType == typeof(double))
                                {
                                    return returnType;
                                }
                                // Some array methods (slice/map/filter/concat/...) return Array.
                                // Preserve that to unlock downstream typed array calls/indexing.
                                else if (returnType == receiverType)
                                {
                                    return receiverType;
                                }
                            }
                        }
                    }
                }

                return null;
            }
            case NonLogicalBinaryExpression binExpr:
            {

                switch (binExpr.Operator)
                {
                    case Operator.Addition:
                        return InferAddOperatorType(binExpr, scope, proposedTypes, excludedBinding, inferenceRootScope);
                    case Operator.Subtraction:
                    case Operator.Multiplication:
                    case Operator.Division:
                    case Operator.Remainder:
                    case Operator.Exponentiation:
                        return InferNumericBinaryOperatorType(binExpr, scope, proposedTypes);
                    case Operator.BitwiseAnd:
                    case Operator.BitwiseOr:
                    case Operator.BitwiseXor:
                    case Operator.LeftShift:
                    case Operator.RightShift:
                        return InferSignedBitwiseResultType(
                            InferExpressionClrType(binExpr.Left, scope, proposedTypes, excludedBinding, inferenceRootScope),
                            InferExpressionClrType(binExpr.Right, scope, proposedTypes, excludedBinding, inferenceRootScope));
                    case Operator.UnsignedRightShift:
                        return typeof(double);
                }

                return null;
            }
            case NonUpdateUnaryExpression unaryExpr:
            {
                if (unaryExpr.Operator == Operator.BitwiseNot)
                {
                    return typeof(double);
                }
                return  null;
            }
        }

        // Add more inference rules as needed
        return null;
    }

    Type? InferAddOperatorType(NonLogicalBinaryExpression binaryExpression, Scope? scope, Dictionary<string, Type>? proposedTypes, BindingInfo? excludedBinding = null, Scope? inferenceRootScope = null)
    {
        var leftType = InferExpressionClrType(binaryExpression.Left, scope, proposedTypes, excludedBinding, inferenceRootScope);
        var rightType = InferExpressionClrType(binaryExpression.Right, scope, proposedTypes, excludedBinding, inferenceRootScope);

        // If either side is a string, + performs string concatenation
        if (leftType == typeof(string) || rightType == typeof(string))
        {
            return typeof(string);
        }

        // Only infer numeric `+` when we can prove both sides are number-like.
        // IMPORTANT: `null` here means "unknown/uninferred", not JavaScript null/undefined.
        bool LeftIsSupportedNumberLike = leftType == typeof(double) || leftType == typeof(bool) || leftType == typeof(JavaScriptRuntime.JsNull);
        bool RightIsSupportedNumberLike = rightType == typeof(double) || rightType == typeof(bool) || rightType == typeof(JavaScriptRuntime.JsNull);

        if (LeftIsSupportedNumberLike && RightIsSupportedNumberLike)
        {
            return typeof(double);
        }

        // If we get here, at least one side is an unsupported/unknown non-string type
        // (e.g. Object, Symbol, BigInt or some other Type) - we don't infer the result.
        return null;
    }

    Type? InferNumericBinaryOperatorType(NonLogicalBinaryExpression binaryExpression, Scope? scope, Dictionary<string, Type>? proposedTypes)
    {
        var leftType = InferExpressionClrType(binaryExpression.Left, scope, proposedTypes);
        var rightType = InferExpressionClrType(binaryExpression.Right, scope, proposedTypes);

        // Only infer numeric operators when we can prove both sides are number-like.
        // IMPORTANT: `null` here means "unknown/uninferred", not JavaScript null/undefined.
        bool leftIsSupportedNumberLike = leftType == typeof(double) || leftType == typeof(bool) || leftType == typeof(JavaScriptRuntime.JsNull);
        bool rightIsSupportedNumberLike = rightType == typeof(double) || rightType == typeof(bool) || rightType == typeof(JavaScriptRuntime.JsNull);

        if (leftIsSupportedNumberLike && rightIsSupportedNumberLike)
        {
            return typeof(double);
        }

        return null;
    }

    private static Type? InferSignedBitwiseResultType(Type? left, Type? right)
    {
        // One proven Number-like operand rules out a BigInt result: mixing Number
        // and BigInt throws rather than returning a value.
        static bool IsNumberLike(Type? type)
            => type == typeof(double) || type == typeof(bool) || type == typeof(JavaScriptRuntime.JsNull);

        return IsNumberLike(left) || IsNumberLike(right) ? typeof(double) : null;
    }
}
