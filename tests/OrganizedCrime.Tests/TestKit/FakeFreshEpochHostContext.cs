using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeFreshEpochHostContext : IRelease1StoryHostContext
{
    public Release1StoryHostContextReadStatus TryRead(out Release1StoryHostContextSnapshot snapshot)
    {
        snapshot = new Release1StoryHostContextSnapshot(Guid.NewGuid(), 1, "76561190000000001", Path.GetTempPath());
        return Release1StoryHostContextReadStatus.Ready;
    }
}
