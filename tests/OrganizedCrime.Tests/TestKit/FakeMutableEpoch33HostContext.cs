using OrganizedCrime.Model;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

internal sealed class FakeMutableEpoch33HostContext : IRelease1StoryHostContext
{
    public Release1StoryHostContextSnapshot Snapshot { get; set; } = new(Guid.Parse("33333333-3333-3333-3333-333333333333"), 1, "76561190000000001", Path.GetFullPath(Path.GetTempPath()));
    public Release1StoryHostContextReadStatus TryRead(out Release1StoryHostContextSnapshot snapshot) { snapshot = Snapshot; return Release1StoryHostContextReadStatus.Ready; }
}
