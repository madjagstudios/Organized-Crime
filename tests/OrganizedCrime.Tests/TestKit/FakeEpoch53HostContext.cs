using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeEpoch53HostContext : FakeReadyStoryHostContext
{
    public FakeEpoch53HostContext() : base(Guid.Parse("53535353-5353-5353-5353-535353535353")) { }
}
