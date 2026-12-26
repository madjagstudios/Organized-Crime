using OrganizedCrime.Model;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

internal sealed class FakeEpoch33HostContext : FakeReadyStoryHostContext
{
    public FakeEpoch33HostContext() : base(Guid.Parse("33333333-3333-3333-3333-333333333333")) { }
}
