using Jroc.SymbolTables;

namespace Jroc.HIR;

internal sealed class HIRAnnexBFunctionBindingCopy(BindingInfo lexicalBinding, BindingInfo variableBinding) : HIRStatement
{
    public BindingInfo LexicalBinding { get; } = lexicalBinding;
    public BindingInfo VariableBinding { get; } = variableBinding;
}
