using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeEpoch11HostContext : FakeReadyStoryHostContext
{
    public FakeEpoch11HostContext() : base(Guid.Parse("11111111-1111-1111-1111-111111111111")) { }
}
