using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeEpoch88HostContext : FakeReadyStoryHostContext
{
    public FakeEpoch88HostContext() : base(Guid.Parse("88888888-8888-8888-8888-888888888888")) { }
}
