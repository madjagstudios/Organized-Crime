using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeEpoch62HostContext : FakeReadyStoryHostContext
{
    public FakeEpoch62HostContext() : base(Guid.Parse("62626262-6262-6262-6262-626262626262")) { }
}
