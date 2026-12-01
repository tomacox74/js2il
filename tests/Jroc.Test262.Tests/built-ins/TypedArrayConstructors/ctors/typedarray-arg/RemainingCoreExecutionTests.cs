using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.TypedArrayConstructors.ctors.typedarray_arg;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.TypedArrayConstructors.ctors.typedarray_arg") { }

    [Fact(DisplayName = "src-typedarray-resizable-buffer.js")]
    public Task Port_src_typedarray_resizable_buffer() => ExecutionTestFromFile("src-typedarray-resizable-buffer");
}
