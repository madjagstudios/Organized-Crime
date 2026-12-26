using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeEpoch77HostContext : FakeReadyStoryHostContext
{
    public FakeEpoch77HostContext() : base(Guid.Parse("77777777-7777-7777-7777-777777777777")) { }
}
