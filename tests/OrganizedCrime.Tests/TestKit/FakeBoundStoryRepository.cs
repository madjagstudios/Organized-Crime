using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeBoundStoryRepository : IRelease1StoryRepository, IRelease1StorySaveFolderBoundRepository
{
    public FakeBoundStoryRepository(string folder) => BoundSaveFolder = folder;
    public string BoundSaveFolder { get; }
    public Release1StoryState? StoredState { get; set; }
    public Release1StoryStoreLoadResult Load() => new(true, StoredState is null ? Release1StoryStoreLoadStatus.Empty : Release1StoryStoreLoadStatus.Loaded, new Release1StorySaveEnvelope(1, StoredState), Release1StoryStoreFailureReason.None, string.Empty);
    public Release1StoryStoreUpdateResult Update(Release1StoryState? state) { StoredState = state; return new(true, Release1StoryStoreUpdateStatus.Updated, new Release1StorySaveEnvelope(1, state), Release1StoryStoreFailureReason.None, string.Empty); }
}
