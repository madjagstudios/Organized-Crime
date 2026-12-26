using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeEpoch66HostContext : FakeReadyStoryHostContext
{
    public FakeEpoch66HostContext() : base(Guid.Parse("66666666-6666-6666-6666-666666666666")) { }
}
