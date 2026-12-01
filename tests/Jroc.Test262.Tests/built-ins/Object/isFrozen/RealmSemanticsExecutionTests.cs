using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Object.isFrozen;

public sealed class RealmSemanticsExecutionTests : InMemoryExecutionTestsBase
{
    public RealmSemanticsExecutionTests() : base("built_ins.Object.isFrozen") { }

    [Fact(DisplayName = "proxy-no-ownkeys-returned-keys-order.js")]
    public Task Port_proxy_no_ownkeys_returned_keys_order() => ExecutionTestFromFile("proxy-no-ownkeys-returned-keys-order");
}
