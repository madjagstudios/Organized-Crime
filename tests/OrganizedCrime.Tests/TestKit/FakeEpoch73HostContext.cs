using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeEpoch73HostContext : FakeReadyStoryHostContext
{
    public FakeEpoch73HostContext() : base(Guid.Parse("73737373-7373-7373-7373-737373737373")) { }
}
