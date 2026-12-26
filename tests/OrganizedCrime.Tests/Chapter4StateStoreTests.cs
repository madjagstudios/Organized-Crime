using System.Text.Json.Nodes;
using OrganizedCrime.Core.Persistence;
using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Tests.TestKit;
using Xunit;
using static OrganizedCrime.Model.Chapter4Event;

namespace OrganizedCrime.Tests;

public sealed class Chapter4StateStoreTests
{
    private readonly FakeSidecarFileSystem _files = new();
    private readonly FakeMutableHostContext _host = new()
    {
        Snapshot = new(Guid.NewGuid(), 1, "owner", Path.GetTempPath())
    };

    private Chapter4StateStore Open(ISidecarFileSystem? files = null)
    {
        Assert.True(Chapter4StateStore.TryOpen(_host.TryRead, Chapter4StoryTests.Warehouse(), out var store, files ?? _files));
        return store!;
    }

    [Fact]
    public void Only_a_ready_matching_active_story_can_open_and_a_missing_file_does_not_write()
    {
        var source = Chapter4StoryTests.Warehouse();
        foreach (var status in Enum.GetValues<Release1StoryHostContextReadStatus>().Where(s => s != Release1StoryHostContextReadStatus.Ready))
        {
            _host.Status = status;
            Assert.False(Chapter4StateStore.TryOpen(_host.TryRead, source, out _, _files));
        }
        _host.Status = Release1StoryHostContextReadStatus.Ready;
        Assert.False(Chapter4StateStore.TryOpen(_host.TryRead, Chapter3State.CreateInitial("owner"), out _, _files));
        Assert.False(Chapter4StateStore.TryOpen(_host.TryRead, source with { PlayerId = "other" }, out _, _files));
        var store = Open();
        Assert.EndsWith("chapter4.json", store.FilePath);
        var result = store.Load();
        Assert.Equal(SidecarLoadStatus.Empty, result.Status);
        Assert.Equal(Chapter4Story.Initial, result.Envelope!.Story);
        Assert.Null(result.Envelope.PendingObjective);
        Assert.False(store.TryStartFinale(source with { PlayerId = "other" }, true, 0));
        Assert.False(store.TryStartFinale(source, false, 0));
        Assert.True(store.TryBeginSave());
        Assert.True(store.TryFinishSave());
        Assert.Equal(0, _files.WriteCalls);
    }

    [Fact]
    public void Reopen_after_each_step_preserves_order_and_acknowledgement_without_replaying()
    {
        var source = Chapter4StoryTests.Warehouse();
        var store = Open();
        Assert.True(store.TryStartFinale(source, true, 0));
        var expected = Chapter4Story.Initial.StartFinale(source, true);
        var events = new[] { FinaleCompleted, VinceMissing, FirstContractSettled, SecondContractSettled,
            ScrutinyContractSettled, ArthurContractSettled, VinceCalled, DockPurchaseConfirmed, VinceLost };
        foreach (var step in events)
        {
            var current = Open().Load().Envelope!;
            Assert.Equal(expected, current.Story);
            Assert.Equal(Chapter4StoryPresentation.For(expected), current.PendingObjective);
            Assert.False(store.TryApply(step, expected.Revision, 150));
            Assert.False(store.TryAcknowledge(expected.Revision - 1));
            Assert.True(Open().TryAcknowledge(expected.Revision));
            var count = _files.WriteCalls;
            Assert.True(store.TryAcknowledge(expected.Revision));
            Assert.Null(Open().Load().Envelope!.PendingObjective);
            Assert.Equal(count, _files.WriteCalls);
            _files.FailStage = SidecarIoStage.ReplaceAtomically;
            Assert.False(store.TryApply(step, expected.Revision, 150));
            _files.FailStage = null;
            Assert.Equal(expected, Open().Load().Envelope!.Story);
            Assert.True(store.TryApply(step, expected.Revision, 150));
            Assert.False(Open().TryApply(step, expected.Revision, 150));
            expected = expected.Apply(step, expected.Revision, 150);
        }
        Assert.Equal(expected, Open().Load().Envelope!.Story);
        Assert.True(expected.ArthurLoyaltyFractured);
        Assert.True(Open().TryAcknowledge(expected.Revision));
        Assert.Null(Open().Load().Envelope!.PendingObjective);
    }

    [Fact]
    public void Failed_finale_keeps_its_cooldown_and_rejects_stale_attempts()
    {
        var store = Open();
        Assert.True(store.TryStartFinale(Chapter4StoryTests.Warehouse(), true, 0));
        Assert.True(store.TryAcknowledge(1));
        Assert.True(store.TryApply(FinaleFailed, 1, 145));
        Assert.Null(Open().Load().Envelope!.PendingObjective);
        Assert.False(Open().TryStartFinale(Chapter4StoryTests.Warehouse(26), true, 2));
        Assert.True(Open().TryStartFinale(Chapter4StoryTests.Warehouse(27), true, 2));
        Assert.True(Open().TryAcknowledge(3));
        Assert.False(store.TryApply(FinaleCompleted, 1, 147));
        Assert.True(store.TryApply(FinaleCompleted, 3, 147));
        Assert.True(Open().Load().Envelope!.Story.ChapterUnlocked);
    }

    [Theory]
    [InlineData("schemaVersion", "9")]
    [InlineData("playerId", "\"other\"")]
    [InlineData("stage", "\"Unknown\"")]
    [InlineData("stage", "\"Complete\"")]
    [InlineData("stage", "\"1\"")]
    [InlineData("revision", "2")]
    [InlineData("revision", "9223372036854775807")]
    [InlineData("lastChangedDay", "-1")]
    [InlineData("acknowledgedRevision", "2")]
    [InlineData("futureField", "1")]
    public void Untrusted_data_is_never_silently_reset(string key, string value)
    {
        var store = Open();
        Assert.True(store.TryStartFinale(Chapter4StoryTests.Warehouse(), true, 0));
        var json = JsonNode.Parse(_files.Seeded(store.FilePath)!)!.AsObject();
        json[key] = JsonNode.Parse(value);
        AssertProtected(json.ToJsonString());
    }

    [Fact]
    public void Schema_one_story_remains_readable_and_only_upgrades_after_an_accepted_action()
    {
        var store = Open();
        const string legacy = "{\"schemaVersion\":1,\"playerId\":\"owner\",\"stage\":\"FirstContract\",\"revision\":3,\"lastChangedDay\":141,\"acknowledgedRevision\":2}";
        _files.Seed(store.FilePath, legacy);
        Assert.Equal(Chapter4Stage.FirstContract, store.Load().Envelope!.Story.Stage);
        Assert.Equal(legacy, _files.Seeded(store.FilePath));
        Assert.True(store.TryAcknowledge(3));
        Assert.Equal(2, JsonNode.Parse(_files.Seeded(store.FilePath)!)!["schemaVersion"]!.GetValue<int>());
        Assert.Null(Open().Load().Envelope!.PendingObjective);
    }

    [Fact]
    public void Malformed_duplicate_and_missing_fields_are_preserved()
    {
        var store = Open();
        Assert.True(store.TryStartFinale(Chapter4StoryTests.Warehouse(), true, 0));
        var json = _files.Seeded(store.FilePath)!;
        AssertProtected("{");
        AssertProtected("{\"revision\":1," + json[1..]);
        var missing = JsonNode.Parse(json)!.AsObject();
        missing.Remove("acknowledgedRevision");
        AssertProtected(missing.ToJsonString());
    }

    private void AssertProtected(string raw)
    {
        var store = Open();
        _files.Seed(store.FilePath, raw);
        var read = store.Load();
        Assert.False(read.Succeeded);
        Assert.Equal(raw, read.RawContents);
        Assert.False(store.TryAcknowledge(1));
        Assert.False(store.TryStartFinale(Chapter4StoryTests.Warehouse(), true, 0));
        Assert.Equal(raw, _files.Seeded(store.FilePath));
        Assert.True(store.TryBeginSave());
        _files.DeleteFile(store.FilePath);
        Assert.True(store.TryFinishSave());
        Assert.Equal(raw, _files.Seeded(store.FilePath));
    }

    [Theory]
    [InlineData(SidecarIoStage.CreateDirectory)]
    [InlineData(SidecarIoStage.CreateTemporaryPath)]
    [InlineData(SidecarIoStage.WriteTemporary)]
    [InlineData(SidecarIoStage.ReplaceAtomically)]
    public void Interrupted_ack_or_transition_retains_last_committed_record(SidecarIoStage failure)
    {
        var store = Open();
        Assert.True(store.TryStartFinale(Chapter4StoryTests.Warehouse(), true, 0));
        _files.FailStage = failure;
        Assert.False(store.TryAcknowledge(1));
        Assert.NotNull(Open().Load().Envelope!.PendingObjective);
        _files.FailStage = null;
        Assert.True(store.TryAcknowledge(1));
        _files.FailStage = failure;
        Assert.False(store.TryApply(FinaleCompleted, 1, 142));
        Assert.Null(_files.Seeded(store.FilePath + ".tmp"));
        Assert.Equal(Chapter4Stage.Finale, Open().Load().Envelope!.Story.Stage);
        _files.FailStage = null;
        Assert.True(Open().TryApply(FinaleCompleted, 1, 142));
    }

    [Fact]
    public void Interrupted_recovery_retains_the_checkpoint_until_a_successful_retry()
    {
        var store = Open();
        Assert.True(store.TryStartFinale(Chapter4StoryTests.Warehouse(), true, 0));
        var before = store.Load().Envelope!;
        Assert.True(store.TryBeginSave());
        _files.DeleteFile(store.FilePath);
        _files.FailStage = SidecarIoStage.ReplaceAtomically;
        Assert.False(store.TryFinishSave());
        _files.FailStage = null;
        Assert.False(store.TryBeginSave());
        Assert.False(store.TryStartFinale(Chapter4StoryTests.Warehouse(), true, 0));
        Assert.True(store.TryFinishSave());
        Assert.False(store.TryFinishSave());
        Assert.Equal(before, Open().Load().Envelope);
    }

    [Fact]
    public void A_replaced_host_or_missing_slot_cannot_receive_a_checkpoint()
    {
        var folder = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "OC205-" + Guid.NewGuid().ToString("N")));
        var original = _host.Snapshot with { ActiveSaveFolder = folder.FullName };
        _host.Snapshot = original;
        var store = Open();
        Assert.True(store.TryStartFinale(Chapter4StoryTests.Warehouse(), true, 0));
        Assert.True(store.TryBeginSave());
        _files.DeleteFile(store.FilePath);
        try
        {
            _host.Snapshot = original with { PlayerId = "new" };
            Assert.False(store.TryFinishSave());
            _host.Snapshot = original with { SessionEpoch = Guid.NewGuid() };
            Assert.False(store.TryFinishSave());
            _host.Snapshot = original with { ActiveSaveFolder = Path.GetTempPath() };
            Assert.False(store.TryFinishSave());
        }
        finally
        {
            folder.Delete();
        }
        _host.Snapshot = original;
        Assert.False(store.TryFinishSave());
        Assert.Null(_files.Seeded(store.FilePath));
    }

    [Fact]
    public void Save_checkpoint_does_not_overwrite_newer_content_or_cross_slots()
    {
        var store = Open();
        Assert.True(store.TryStartFinale(Chapter4StoryTests.Warehouse(), true, 0));
        Assert.True(store.TryBeginSave());
        Assert.False(store.TryAcknowledge(1));
        Assert.True(Open().TryAcknowledge(1));
        Assert.False(store.TryFinishSave());
        Assert.Null(Open().Load().Envelope!.PendingObjective);
        store = Open();
        Assert.True(store.TryBeginSave());
        _files.DeleteFile(store.FilePath);
        _host.Snapshot = _host.Snapshot with { LoadEpoch = 2 };
        Assert.False(store.TryFinishSave());
        Assert.False(store.Load().Succeeded);
        Assert.False(store.TryStartFinale(Chapter4StoryTests.Warehouse(), true, 0));
        Assert.Null(_files.Seeded(store.FilePath));
    }

    [Fact]
    public void Read_failures_and_lost_authority_do_not_create_or_reset_progress()
    {
        var store = Open();
        Assert.True(store.TryStartFinale(Chapter4StoryTests.Warehouse(), true, 0));
        _files.ThrowOnRead = true;
        Assert.False(store.TryBeginSave());
        Assert.False(store.TryAcknowledge(1));
        _files.ThrowOnRead = false;
        _host.Status = Release1StoryHostContextReadStatus.UnsupportedMultiplayer;
        Assert.False(store.Load().Succeeded);
        Assert.False(store.TryAcknowledge(1));
        _host.Status = Release1StoryHostContextReadStatus.Ready;
        Assert.NotNull(Open().Load().Envelope!.PendingObjective);
    }

    [Fact]
    public void Real_files_survive_native_save_cleanup_without_touching_chapter_three()
    {
        var folder = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "OC205-" + Guid.NewGuid().ToString("N")));
        _host.Snapshot = _host.Snapshot with { ActiveSaveFolder = folder.FullName };
        var directory = Directory.CreateDirectory(Path.Combine(folder.FullName, "OrganizedCrime"));
        var previous = Path.Combine(directory.FullName, "chapter3.json");
        var store = Open(new SidecarDefaultFileSystem());
        try
        {
            File.WriteAllText(previous, "unchanged");
            Assert.True(store.TryStartFinale(Chapter4StoryTests.Warehouse(), true, 0));
            Assert.True(store.TryAcknowledge(1));
            Assert.True(store.TryBeginSave());
            File.Delete(store.FilePath);
            Assert.True(store.TryFinishSave());
            var loaded = Open(new SidecarDefaultFileSystem()).Load().Envelope!;
            Assert.Equal(Chapter4Stage.Finale, loaded.Story.Stage);
            Assert.Null(loaded.PendingObjective);
            Assert.Equal("unchanged", File.ReadAllText(previous));
        }
        finally
        {
            File.Delete(store.FilePath);
            File.Delete(previous);
            directory.Delete();
            folder.Delete();
        }
    }
}
