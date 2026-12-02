using Jroc.HIR;
using Jroc.Services;
using Jroc.Services.ScopesAbi;
using TwoPhase = Jroc.Services.TwoPhaseCompilation;
using Jroc.Utilities;
using Jroc.SymbolTables;

namespace Jroc.IR;

public sealed partial class HIRToLIRLowerer
{
    private bool TryLowerSwitchStatement(HIRSwitchStatement switchStmt)
    {
        var lirInstructions = _methodBodyIR.Instructions;

        if (!TryLowerExpression(switchStmt.Discriminant, out var discriminantTemp))
        {
            return false;
        }

        discriminantTemp = EnsureObject(discriminantTemp);

        var endLabel = CreateLabel();
        _controlFlowStack.Push(new ControlFlowContext(endLabel, null, null));
        var hadPreviousScope = false;
        var previousScopeTemp = default(TempVariable);

        try
        {
            if (!string.IsNullOrEmpty(switchStmt.ScopeName))
            {
                var scopeName = switchStmt.ScopeName!;
                var switchScopeTemp = CreateTempVariable();
                DefineTempStorage(switchScopeTemp, new ValueStorage(ValueStorageKind.Reference, typeof(object), ScopeName: scopeName));
                SetTempVariableSlot(switchScopeTemp, CreateAnonymousVariableSlot($"$switch_lexenv_{scopeName}", new ValueStorage(ValueStorageKind.Reference, typeof(object), ScopeName: scopeName)));
                lirInstructions.Add(new LIRCreateScopeInstance(new ScopeId(scopeName), switchScopeTemp));

                hadPreviousScope = _activeScopeTempsByScopeName.TryGetValue(scopeName, out previousScopeTemp);
                _activeScopeTempsByScopeName[scopeName] = switchScopeTemp;
            }

            if (!TryLowerStatements(switchStmt.LexicalPrologue))
            {
                return false;
            }

            // Create a label for each case start.
            var caseLabels = new int[switchStmt.Cases.Length];
            for (int i = 0; i < caseLabels.Length; i++)
            {
                caseLabels[i] = CreateLabel();
            }

            int? defaultCaseIndex = null;
            for (int i = 0; i < switchStmt.Cases.Length; i++)
            {
                if (switchStmt.Cases[i].Test == null)
                {
                    defaultCaseIndex = i;
                    break;
                }
            }

            // Dispatch: compare discriminant === caseTest in order.
            for (int i = 0; i < switchStmt.Cases.Length; i++)
            {
                var sc = switchStmt.Cases[i];
                if (sc.Test == null)
                {
                    continue;
                }

                if (!TryLowerExpression(sc.Test, out var testTemp))
                {
                    return false;
                }

                testTemp = EnsureObject(testTemp);
                var cmpTemp = CreateTempVariable();
                lirInstructions.Add(new LIRStrictEqualDynamic(discriminantTemp, testTemp, cmpTemp));
                DefineTempStorage(cmpTemp, new ValueStorage(ValueStorageKind.UnboxedValue, typeof(bool)));
                lirInstructions.Add(new LIRBranchIfTrue(cmpTemp, caseLabels[i]));
            }

            // No match: jump to default if present, else end.
            lirInstructions.Add(new LIRBranch(defaultCaseIndex.HasValue ? caseLabels[defaultCaseIndex.Value] : endLabel));

            // Emit case bodies in order; fallthrough is natural.
            for (int i = 0; i < switchStmt.Cases.Length; i++)
            {
                lirInstructions.Add(new LIRLabel(caseLabels[i]));
                if (!TryLowerStatements(switchStmt.Cases[i].Consequent))
                {
                    return false;
                }
            }

            // End of switch.
            lirInstructions.Add(new LIRLabel(endLabel));
            return true;
        }
        finally
        {
            if (!string.IsNullOrEmpty(switchStmt.ScopeName))
            {
                var scopeName = switchStmt.ScopeName!;
                if (hadPreviousScope)
                {
                    _activeScopeTempsByScopeName[scopeName] = previousScopeTemp;
                }
                else
                {
                    _activeScopeTempsByScopeName.Remove(scopeName);
                }
            }
            _controlFlowStack.Pop();
        }
    }
}
