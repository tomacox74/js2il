using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.DataView;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.DataView") { }

    [Fact(DisplayName = "custom-proto-access-resizes-buffer-invalid-by-length.js")]
    public Task Port_custom_proto_access_resizes_buffer_invalid_by_length() => ExecutionTestFromFile("custom-proto-access-resizes-buffer-invalid-by-length");

    [Fact(DisplayName = "custom-proto-access-resizes-buffer-invalid-by-offset.js")]
    public Task Port_custom_proto_access_resizes_buffer_invalid_by_offset() => ExecutionTestFromFile("custom-proto-access-resizes-buffer-invalid-by-offset");
}
