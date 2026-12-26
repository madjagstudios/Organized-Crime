using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: preserves the characterized storyFail variant; see OC-157-steps.md.
internal sealed class FakeFailingStoryRepository : IRelease1StoryRepository, IRelease1StorySaveFolderBoundRepository
{
    public string BoundSaveFolder { get; } = Path.GetFullPath(Path.GetTempPath());
    public Release1StoryState? StoredState { get; private set; }
    public List<Release1StoryState> Updates { get; } = new();
    public int UpdateCalls { get; private set; }
    public int? FailOnUpdateCall { get; set; }

    public Release1StoryStoreLoadResult Load() =>
        new(
            true,
            StoredState is null ? Release1StoryStoreLoadStatus.Empty : Release1StoryStoreLoadStatus.Loaded,
            new Release1StorySaveEnvelope(Release1StorySaveCodec.CurrentSchemaVersion, StoredState),
            Release1StoryStoreFailureReason.None,
            string.Empty);

    public Release1StoryStoreUpdateResult Update(Release1StoryState? state)
    {
        UpdateCalls++;
        if (FailOnUpdateCall == UpdateCalls)
            return new(false, Release1StoryStoreUpdateStatus.Rejected, null, Release1StoryStoreFailureReason.AtomicReplacementFailed, "synthetic persistence failure");
        StoredState = state;
        if (state is not null) Updates.Add(state);
        return new(true, Release1StoryStoreUpdateStatus.Updated, new Release1StorySaveEnvelope(Release1StorySaveCodec.CurrentSchemaVersion, state), Release1StoryStoreFailureReason.None, string.Empty);
    }

    public void ResetEvidence()
    {
        Updates.Clear();
        UpdateCalls = 0;
        FailOnUpdateCall = null;
    }
}
