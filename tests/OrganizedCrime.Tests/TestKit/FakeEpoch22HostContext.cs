using OrganizedCrime.Model;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

internal sealed class FakeEpoch22HostContext : FakeReadyStoryHostContext
{
    public FakeEpoch22HostContext() : base(Guid.Parse("22222222-2222-2222-2222-222222222222")) { }
}
