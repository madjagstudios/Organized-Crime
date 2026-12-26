using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// Shared read policy; named variants below retain the original fixture epochs.
internal class FakeReadyStoryHostContext : IRelease1StoryHostContext
{
    protected FakeReadyStoryHostContext(Guid epoch) =>
        Snapshot = new(epoch, 1, "76561190000000001", Path.GetTempPath());
    public Release1StoryHostContextSnapshot Snapshot { get; }
    public Release1StoryHostContextReadStatus TryRead(out Release1StoryHostContextSnapshot snapshot)
    {
        snapshot = Snapshot;
        return Release1StoryHostContextReadStatus.Ready;
    }
}
