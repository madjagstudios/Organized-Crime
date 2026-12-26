using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeEpoch51HostContext : FakeReadyStoryHostContext
{
    public FakeEpoch51HostContext() : base(Guid.Parse("51515151-5151-5151-5151-515151515151")) { }
}
