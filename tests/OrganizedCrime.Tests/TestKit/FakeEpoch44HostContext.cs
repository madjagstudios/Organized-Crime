using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeEpoch44HostContext : FakeReadyStoryHostContext
{
    public FakeEpoch44HostContext() : base(Guid.Parse("44444444-4444-4444-4444-444444444444")) { }
}
