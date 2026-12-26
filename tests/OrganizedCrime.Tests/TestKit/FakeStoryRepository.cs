using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: preserves the characterized story variant; see OC-157-steps.md.
internal sealed class FakeStoryRepository : IRelease1StoryRepository, IRelease1StorySaveFolderBoundRepository
{
    public string BoundSaveFolder { get; } = Path.GetFullPath(Path.GetTempPath());
    public Release1StoryState? StoredState { get; private set; }
    public List<Release1StoryState> Updates { get; } = new();
    public bool FailNextUpdate { get; set; }

    public Release1StoryStoreLoadResult Load() => new(
        true,
        StoredState is null ? Release1StoryStoreLoadStatus.Empty : Release1StoryStoreLoadStatus.Loaded,
        new Release1StorySaveEnvelope(Release1StorySaveCodec.CurrentSchemaVersion, StoredState),
        Release1StoryStoreFailureReason.None,
        string.Empty);

    public Release1StoryStoreUpdateResult Update(Release1StoryState? state)
    {
        if (FailNextUpdate)
        {
            FailNextUpdate = false;
            return new(false, Release1StoryStoreUpdateStatus.Rejected, null, Release1StoryStoreFailureReason.AtomicReplacementFailed, "synthetic save failure");
        }
        StoredState = state;
        if (state is not null) Updates.Add(state);
        return new(true, Release1StoryStoreUpdateStatus.Updated, new Release1StorySaveEnvelope(Release1StorySaveCodec.CurrentSchemaVersion, state), Release1StoryStoreFailureReason.None, string.Empty);
    }

    public void ResetEvidence() => Updates.Clear();
}
