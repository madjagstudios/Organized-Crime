using OrganizedCrime.Core.Persistence;
using OrganizedCrime.Model;
using OrganizedCrime.Runtime;
using OrganizedCrime.Tests.TestKit;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class Chapter4RuntimeTests
{
    private readonly FakeMutableHostContext _host = new()
    {
        Snapshot = new(Guid.NewGuid(), 1, "owner", Path.GetTempPath())
    };
    private readonly FakeSidecarFileSystem _files = new();
    private Chapter3State? _chapter;
    private readonly List<string> _warnings = new();
    private Chapter4RuntimeService Service() => new(_host, () => _chapter, _warnings.Add, _files);

    [Fact]
    public void Reservation_keeps_existing_offers_without_charging_a_refusal_or_pausing_the_warehouse()
    {
        var state = Chapter4StoryTests.Warehouse();
        var offer = new Chapter3JobOffer(1, Chapter3JobType.DeadDrop, 100, 40, 41);
        state = state with { JobBoard = state.JobBoard with { OpenOffer = offer, NextOfferId = 2, LastProcessedDay = 41 } };
        var tick = Chapter3State.ProcessDayTick(state, 145, true, 145);
        Assert.Equal(145, tick.State.LastProcessedElapsedDay);
        Assert.Equal(46, tick.State.JobBoard.OpenOffer!.RespondByDay);
        Assert.Empty(tick.Effects);
        var resumed = Chapter3State.ProcessDayTick(tick.State, 146, true, 145);
        Assert.Equal(0, resumed.State.JobBoard.RefusalStreak);
        Assert.Equal(offer.OfferId, resumed.State.JobBoard.OpenOffer!.OfferId);
        var jumped = Chapter3State.ProcessDayTick(state, 146, true, 145);
        Assert.Equal(resumed.State.JobBoard.OpenOffer, jumped.State.JobBoard.OpenOffer);
        var free = Chapter3State.ProcessDayTick(Chapter4StoryTests.Warehouse(), 144, true, 145);
        Assert.Null(free.State.JobBoard.OpenOffer);
        Assert.Equal(1, Chapter3State.ProcessDayTick(state, 145, true).State.JobBoard.RefusalStreak);
    }

    [Fact]
    public void Introduction_requires_current_host_clock_settled_ownership_and_an_eligible_product()
    {
        _chapter = Chapter4StoryTests.Warehouse() with { MadeProductIds = new[] { "sample" } };
        var service = Service();
        service.OnLoadComplete();
        var minutes = 141 * 1440d;
        var context = _host.Snapshot;
        var clock = new FakeGameTimeWorld
        {
            TryReadContextHandler = (out Release1StoryHostContextSnapshot value) =>
            {
                value = context;
                return Release1SmallCourtesyWorldReadStatus.Ready;
            },
            TryReadCanonicalTotalMinutesHandler = (out double value) =>
            {
                value = minutes;
                return Release1SmallCourtesyWorldReadStatus.Ready;
            }
        };
        var ownership = new FakeWarehouseAcquisition { Owned = true, Settled = false };
        var products = new Chapter3ProductionDemandRuntimeTests.FakeDemandWorld();
        bool Start() => service.TryIntroduce(clock, true, ownership, products);
        Assert.False(Start());
        ownership.Settled = true;
        Assert.False(Start());
        products.Products["sample"] = new("sample", "Sample", "Marijuana", 1);
        Assert.False(service.TryIntroduce(clock, false, ownership, products));
        minutes = double.NaN;
        Assert.False(Start());
        minutes = 141 * 1440d;
        context = context with { PlayerId = "guest" };
        Assert.False(Start());
        context = _host.Snapshot;
        Assert.Equal(0, _files.WriteCalls);
        Assert.True(Start());
        Assert.False(Start());
        Assert.True(service.ReservesAssignment());
        service.OnSaveStart();
        service.OnSaveComplete();
        service.OnPreLoad();
        _host.Snapshot = context = context with { LoadEpoch = 2 };
        service.OnLoadComplete();
        Assert.True(service.ReservesAssignment());
        Assert.Null(service.OpenSession(clock));
        service.SetSiteVerified(true);
        Assert.NotNull(service.OpenSession(clock));
        _chapter = _chapter with { LastProcessedElapsedDay = 146 };
        Assert.False(service.ReservesAssignment());
        Assert.Empty(products.Changes);
    }

    [Fact]
    public void Late_readiness_and_duplicate_load_do_not_create_progress_or_cross_loads()
    {
        var service = Service();
        service.OnLoadComplete();
        Assert.Null(service.Store);
        _chapter = Chapter4StoryTests.Warehouse();
        _host.Status = Release1StoryHostContextReadStatus.UnsupportedMultiplayer;
        service.OnSaveStart();
        Assert.Null(service.Store);
        _host.Status = Release1StoryHostContextReadStatus.Ready;
        service.OnLoadComplete();
        var store = service.Store!;
        service.OnLoadComplete();
        Assert.Same(store, service.Store);
        service.OnSaveStart();
        service.OnSaveComplete();
        Assert.Equal(0, _files.WriteCalls);
        Assert.True(store.TryStartFinale(_chapter, true, 0));
        service.OnSaveStart();
        _files.DeleteFile(store.FilePath);
        _host.Snapshot = _host.Snapshot with { LoadEpoch = 9 };
        service.OnPreLoad();
        service.OnSaveComplete();
        Assert.Null(service.Store);
        Assert.Null(_files.Seeded(store.FilePath));
        Assert.False(store.TryAcknowledge(1));
    }

    [Fact]
    public void Preserve_a_prior_file_when_the_warehouse_story_is_unavailable()
    {
        _chapter = Chapter4StoryTests.Warehouse();
        var service = Service();
        service.OnLoadComplete();
        var path = service.Store!.FilePath;
        service.OnPreLoad();
        _chapter = null;
        _files.Seed(path, "unrecognized file");
        service.OnSaveStart();
        Assert.Null(service.Store);
        _files.DeleteFile(path);
        _files.FailStage = SidecarIoStage.ReplaceAtomically;
        service.OnSaveComplete();
        _files.FailStage = null;
        _files.Seed(path, "repaired version");
        service.OnSaveStart();
        _files.DeleteFile(path);
        service.OnSaveComplete();
        Assert.Equal("repaired version", _files.Seeded(path));
        Assert.Null(service.Store);
    }

    [Fact]
    public void External_file_before_cleanup_survives_and_blocks_staged_progress_until_reload()
    {
        _chapter = Chapter4StoryTests.Warehouse();
        var service = Service();
        service.OnLoadComplete();
        var store = service.Store!;
        Assert.True(store.TryStartFinale(_chapter, true, 0));
        _files.Seed(store.FilePath, "future version");
        Assert.False(store.Load().Succeeded);
        service.OnSaveStart();
        _files.DeleteFile(store.FilePath);
        service.OnSaveComplete();
        Assert.Equal("future version", _files.Seeded(store.FilePath));
        Assert.NotEmpty(_warnings);
        _files.DeleteFile(store.FilePath);
        Assert.False(store.Load().Succeeded);
        service.OnPreLoad();
        _host.Snapshot = _host.Snapshot with { LoadEpoch = 2 };
        service.OnLoadComplete();
        Assert.Equal(Chapter4Story.Initial, service.Store!.Load().Envelope!.Story);
    }

    [Fact]
    public void Cleanup_retry_precedes_another_save_and_does_not_replace_pending_receipts()
    {
        var service = Service();
        _chapter = Chapter4StoryTests.Warehouse();
        service.OnLoadComplete();
        var store = service.Store!;
        Assert.True(store.TryStartFinale(_chapter, true, 0));
        service.OnSaveStart();
        service.OnSaveStart();
        _files.DeleteFile(store.FilePath);
        service.OnLoadComplete();
        _files.FailStage = SidecarIoStage.ReplaceAtomically;
        service.OnSaveComplete();
        Assert.NotEmpty(_warnings);
        Assert.False(store.Load().Succeeded);
        _files.FailStage = null;
        service.OnSaveStart();
        Assert.NotNull(_files.Seeded(store.FilePath));
        service.OnSaveComplete();
        Assert.NotNull(store.Load().Envelope!.PendingObjective);
    }
}
