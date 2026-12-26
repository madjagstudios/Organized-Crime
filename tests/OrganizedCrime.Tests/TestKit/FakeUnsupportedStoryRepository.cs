using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: preserves the characterized unsupportedStory variant; see OC-157-steps.md.
internal sealed class FakeUnsupportedStoryRepository : IRelease1StoryRepository
{
    public Release1StoryStoreLoadResult Load() => throw new NotSupportedException();

    public Release1StoryStoreUpdateResult Update(Release1StoryState? state) => throw new NotSupportedException();
}
