using OrganizedCrime.Model;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

internal sealed class FakeStatusEpoch33HostContext : IRelease1StoryHostContext
{
    public Release1StoryHostContextReadStatus Status { get; set; } = Release1StoryHostContextReadStatus.Ready;
    public Release1StoryHostContextSnapshot Snapshot { get; } = new(Guid.Parse("33333333-3333-3333-3333-333333333333"), 1, "76561190000000001", System.IO.Path.GetTempPath());

    public Release1StoryHostContextReadStatus TryRead(out Release1StoryHostContextSnapshot snapshot)
    {
        snapshot = Snapshot;
        return Status;
    }
}
