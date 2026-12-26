using OrganizedCrime.Core.Persistence;
using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Tests.TestKit;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class Chapter4ProductionTests
{
    private readonly Chapter4Production _production = new();
    private readonly Chapter3ProductionDemandRuntimeTests.FakeDemandWorld _world = new();
    private readonly FakeSidecarFileSystem _files = new();
    private readonly Chapter4StateStore _store;
    private Chapter4Session Session => new(_store, 141 * 1440);
    private Chapter4SaveEnvelope Saved => _store.Load().Envelope!;
    private Chapter4Order Order => Saved.Dock!.Order!;

    public Chapter4ProductionTests()
    {
        var host = new FakeMutableHostContext { Snapshot = new(Guid.NewGuid(), 1, "owner", Path.GetTempPath()) };
        var source = Chapter4StoryTests.Warehouse() with { MadeProductIds = new[] { "sample" } };
        Assert.True(Chapter4StateStore.TryOpen(host.TryRead, source, out var store, _files));
        _store = store!;
        Assert.True(Session.Start(source, true, true, Chapter3DemandProductType.Weed, "sample"));
        Assert.True(_store.TryAcknowledge(Saved.Story.Revision));
    }

    private bool Poll(int quantity, bool finishing = false, string product = "sample")
    {
        _world.SeedStations(new Chapter3DemandStationSnapshot("station", Release1ProductionStationKind.LabOven,
            false, "", 0, finishing, new[] { new Chapter3DemandOutputSlot(0, product, quantity) }));
        return _production.Poll(Session, Saved, _world);
    }

    [Fact]
    public void Only_fresh_matching_units_after_the_visit_count_and_quota_does_not_finish_the_story()
    {
        _world.SeedLocker(new Chapter3DemandLockerSlot(0, "sample", 250, false, "", 1));
        Assert.False(Poll(5));
        Assert.False(Poll(10, true));
        Assert.True(Session.Visit(true));
        var writes = _files.WriteCalls;
        Assert.False(Poll(15, true)); // Existing output at the visit.
        Assert.False(Poll(15));
        Assert.False(Poll(20)); // Insertion.
        Assert.False(Poll(25, true, "other"));
        Assert.False(Poll(0));
        Assert.Equal(writes, _files.WriteCalls);
        Assert.True(Poll(10, true));
        Assert.False(Poll(10, true));
        Assert.Equal(10, Order.Produced);
        Assert.True(Poll(300, true));
        Assert.False(Poll(350, true));
        Assert.Equal(Order.Quantity, Order.Produced);
        Assert.Equal(Chapter4Stage.Finale, Saved.Story.Stage);
        Assert.Empty(_world.Changes);
        Assert.Empty(_world.LockedSlots);
        Assert.Empty(_world.Renames);
    }

    [Fact]
    public void Reload_and_unavailable_stations_break_the_observation_window()
    {
        Assert.True(Session.Visit(true));
        Assert.False(Poll(0));
        Assert.True(Poll(5, true));
        _production.Reset();
        Assert.False(Poll(10, true));
        _world.StationsStatus = Release1SmallCourtesyWorldReadStatus.Unavailable;
        Assert.False(Poll(15, true));
        _world.StationsStatus = Release1SmallCourtesyWorldReadStatus.Ready;
        Assert.False(Poll(20, true));
        Assert.True(Poll(25, true));
        Assert.Equal(10, Order.Produced);
    }

    [Fact]
    public void A_failed_save_retries_once_and_never_replays_over_newer_progress()
    {
        Assert.True(Session.Visit(true));
        Assert.False(Poll(0));
        _files.FailStage = SidecarIoStage.ReplaceAtomically;
        Assert.False(Poll(5, true));
        _files.FailStage = null;
        Assert.Equal(0, Order.Produced);
        Assert.True(Poll(5, true));
        Assert.False(Poll(5, true));
        Assert.Equal(5, Order.Produced);

        _files.FailStage = SidecarIoStage.ReplaceAtomically;
        Assert.False(Poll(10, true));
        _files.FailStage = null;
        Assert.True(Session.RecordProduction(Saved.Story.Revision, "sample", 5));
        Assert.False(Poll(10, true));
        Assert.Equal(10, Order.Produced);
    }

    [Fact]
    public void Another_player_or_attempt_cannot_supply_a_baseline()
    {
        Assert.True(Session.Visit(true));
        var saved = Saved;
        Assert.False(Poll(0));
        Assert.False(_production.Poll(Session, saved with { PlayerId = "other" }, _world));
        Assert.False(Poll(5, true));
        var retry = Chapter4Story.Restore(Chapter4Stage.Finale, 3, 148)!;
        Assert.False(_production.Poll(Session, saved with { Story = retry, AcknowledgedRevision = 3 }, _world));
        Assert.False(Poll(10, true));
        Assert.True(Poll(15, true));
        Assert.Equal(5, Order.Produced);
    }
}
