using OrganizedCrime.Model;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

internal sealed class FakeEpoch55HostContext : FakeReadyStoryHostContext
{
    public FakeEpoch55HostContext() : base(Guid.Parse("55555555-5555-5555-5555-555555555555")) { }
}
