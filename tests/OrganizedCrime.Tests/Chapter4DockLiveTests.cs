using OrganizedCrime.Model;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.Tests.TestKit;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class Chapter4DockLiveTests : IGameTimeWorld, IWalletWorld
{
    private static readonly Release1WorldPoint Gate = new(-33.95f, -2.95f, 171.6f);
    private static readonly Release1WorldPoint Hq = new(10, 20, 30);
    private readonly FakeMutableHostContext _host = new()
    {
        Snapshot = new(Guid.NewGuid(), 1, "owner", Path.GetTempPath())
    };
    private readonly FakeWarehouseAcquisition _property = new() { Owned = true };
    private readonly FakeSidecarFileSystem _files = new();
    private readonly Chapter3ProductionDemandRuntimeTests.FakeDemandWorld _products = new();
    private Chapter3State _state = Chapter4StoryTests.Warehouse() with { MadeProductIds = new[] { "sample" } };
    private Chapter4Site? _site = new(new(-29, -4, 170), new(-33.514f, -4, 171.593f), Gate);
    private readonly Chapter4RuntimeService _service;
    private readonly Chapter4DockController _dock;
    private long _minute = 141 * 1440;
    private float _cash;

    public Chapter4DockLiveTests()
    {
        _products.Products["sample"] = new("sample", "Vince's sample", "Marijuana", 1);
        _service = new(_host, () => _state, _ => { }, _files);
        _dock = new(_service, () => _site, () => _property, () => _products, this, this,
            () => 99, _ => { });
    }

    private Release1DecisionPromptCard? Read()
    {
        _dock.Refresh();
        return _dock.Card;
    }

    private Chapter4DockController FamilyComputer(Func<bool> inside, Func<bool, bool> buy,
        Func<Release1ChiefRecord>? chief = null, Func<OfficePayment, bool>? pay = null)
    {
        var id = Release1LogicalCorrelation.Create("owner", Release1MissionCatalog.IntroScopeKey,
            0, Release1TransitionKind.IntroAccepted, "test-intro-receipt").Value;
        var story = Release1StoryState.CreateAccepted("owner", id);
        _site = _site! with { Player = Hq, FamilyDesk = true };
        return new(_service, () => _site, () => _property, () => _products, this, this, () => 99,
            warning => Assert.Fail(warning))
        {
            Desktop = new OfficeDesktop(() => new OfficeRecords(story with { ChiefRecord = chief?.Invoke() },
                _state, Tier: LocalPressureTier.Watched), inside, buy) { ChiefPayment = pay }
        };
    }

    [Fact]
    public void Early_family_computer_requires_room_access_and_never_opens_a_dock_save()
    {
        _state = Chapter3State.CreateInitial("owner");
        var inside = false;
        var controller = FamilyComputer(() => inside, _ => throw new InvalidOperationException());
        controller.Refresh();
        Assert.Null(controller.Card);
        inside = true;
        controller.Refresh();
        var screen = controller.Card!.Desktop!;
        Assert.Equal(1, screen.Journal.Chapter);
        Assert.Empty(screen.Journal.Files);
        Assert.Equal(new[] { "Today", "Journal", "Mail", "Calendar", "Upgrades", "Browser" },
            screen.Apps.Select(a => a.Label));
        screen.Apps.Single(a => a.Label == "Upgrades").Open();
        var store = controller.Card!.Desktop!;
        Assert.Equal("Warehouse", Assert.Single(store.Groups).Label);
        Assert.False(store.Actionable);
        inside = false;
        store.Rows[1].Open();
        Assert.Null(controller.Card);
        Assert.Null(_service.Store);
    }

    [Fact]
    public void Family_upgrade_checks_cash_cancellation_distance_and_prior_receipts()
    {
        int charges = 0;
        var desk = FamilyComputer(() => true, building =>
        {
            Assert.False(building);
            charges++;
            _state = _state with { WarehouseCapacityTier = 2, Revision = _state.Revision + 1 };
            return true;
        });
        void Browse()
        {
            desk.Refresh();
            desk.Card!.Desktop!.Apps.Single(a => a.Label == "Upgrades").Open();
            desk.Card!.Desktop!.Rows.Single(r => r.Label == "Room for 16").Open();
        }
        _cash = 13_000;
        Browse();
        Assert.False(desk.Card!.Desktop!.Actionable);
        Assert.Contains("37", desk.Card.Desktop.Status);
        _cash = 50_000;
        desk.Refresh();
        desk.Card!.PrimaryAction();
        Assert.True(desk.Card!.Desktop!.Confirm);
        var stale = desk.Card.SecondaryAction!;
        desk.Card.PrimaryAction();
        stale();
        Assert.False(desk.Card!.Desktop!.Confirm);
        desk.Card.PrimaryAction();
        _site = _site! with { FamilyDesk = false, Player = Gate };
        desk.Card!.SecondaryAction!();
        Assert.Null(desk.Card?.Desktop);
        Assert.Equal(0, charges);
        _site = _site with { FamilyDesk = true, Player = Hq };
        Browse();
        desk.Card!.PrimaryAction();
        var pay = desk.Card!.SecondaryAction!;
        pay();
        pay();
        Browse();
        Assert.Equal(1, charges);
        Assert.Equal("Installed", desk.Card!.Desktop!.Status);
        Assert.False(desk.Card.Desktop.Actionable);
    }

    [Fact]
    public void Police_site_rechecks_the_offer_funds_and_location_before_calling_the_chief()
    {
        _state = Chapter3State.CreateInitial("owner");
        var chief = Release1ChiefRecord.Adopt(LocalPressureTier.Watched, true) with
        {
            State = Release1ChiefState.Declined, DemandRound = 2, ProtectionOffered = true
        };
        var calls = new List<OfficePayment>();
        var desk = FamilyComputer(() => true, _ => throw new InvalidOperationException(),
            () => chief, kind => { calls.Add(kind); return true; });
        desk.Refresh();
        desk.Card!.Desktop!.Groups[1].Open();
        Assert.Equal("Inactive", desk.Card!.Desktop!.Site!.Standing);
        Assert.False(desk.Card.Desktop.Actionable);
        _cash = 29_000;
        desk.Card.Desktop.Groups[0].Open();
        Assert.Contains("1,000", desk.Card!.Desktop!.Status);
        Assert.False(desk.Card.Desktop.Actionable);
        _cash = 35_000;
        desk.Refresh();
        Assert.Equal(OfficePayment.Demand, desk.Card!.Desktop!.Site!.Payment);
        desk.Card.PrimaryAction();
        var stale = desk.Card!.SecondaryAction!;
        desk.Card.Desktop!.Groups[1].Open();
        stale();
        Assert.Empty(calls);
        desk.Card!.Desktop!.Groups[0].Open();
        desk.Card!.PrimaryAction();
        Assert.True(desk.Card!.Desktop!.Confirm);
        _cash = float.NaN;
        desk.Card.SecondaryAction!();
        Assert.Empty(calls);
        _cash = 35_000;
        desk.Refresh();
        desk.Card!.PrimaryAction();
        chief = chief with { Revision = 1, DemandRound = 3 };
        desk.Card!.SecondaryAction!();
        Assert.Empty(calls);
        Assert.False(desk.Card!.Desktop!.Confirm);
        desk.Card.Desktop.Groups[0].Open();
        Assert.Equal(35_000, desk.Card!.Desktop!.Site!.Price);
        desk.Card.PrimaryAction();
        var pay = desk.Card!.SecondaryAction!;
        pay();
        pay();
        Assert.Equal(OfficePayment.Demand, Assert.Single(calls));
        Assert.False(desk.Card!.Desktop!.Actionable);
        Assert.True(desk.Card.Desktop.Site!.Paid);
        Assert.Equal(35_000, desk.Card.Desktop.Site.Price);
        chief = chief with { Revision = 2, State = Release1ChiefState.Settled };
        desk.Refresh();
        desk.Card!.PrimaryAction();
        Assert.Equal(OfficePayment.Protection, desk.Card!.Desktop!.Site!.Payment);
        desk.Card.PrimaryAction();
        _site = _site! with { FamilyDesk = false, Player = Gate };
        desk.Card!.SecondaryAction!();
        Assert.Single(calls);
        Assert.Null(_service.Store);
    }

    [Fact]
    public void Local_protection_obeys_the_weekly_bank_and_blocks_unsettled_payments()
    {
        const LocalPressureTier quiet = LocalPressureTier.Quiet;
        var file = Release1ChiefRecord.Adopt(quiet, false);
        Assert.Equal(OfficePayment.None, OfficeWeb.Police(file, quiet, 10).Payment);
        file = file with { ProtectionOffered = true, ProtectedUntilDay = 17 };
        var offer = OfficeWeb.Police(file, quiet, 10);
        Assert.Equal(OfficePayment.Protection, offer.Payment);
        Assert.Equal(30_000, offer.Price);
        Assert.Contains("day 24", offer.Effect);
        Assert.Equal(OfficePayment.None, OfficeWeb.Police(file, quiet, 9).Payment);
        Assert.Equal(OfficePayment.None, OfficeWeb.Police(file, null, 10).Payment);
        Assert.Equal(OfficePayment.None, OfficeWeb.Police(null, quiet, 10).Payment);
        foreach (var state in new[] { Release1ChiefState.Paying, Release1ChiefState.PayingProtection })
            Assert.Equal(OfficePayment.None, OfficeWeb.Police(file with { State = state }, quiet, 10).Payment);
    }

    private void Click(string expected)
    {
        var card = Read();
        Assert.NotNull(card);
        Assert.Equal(expected, card.PrimaryLabel);
        card.PrimaryAction();
    }

    private void Begin()
    {
        Click("Meet Vince");
        Click("Continue");
        Click("Check in");
        Assert.True(_service.ReservesAssignment());
    }

    private void Confirm(string label)
    {
        Click(label);
        var confirmation = Read()!;
        Assert.Equal("Back", confirmation.PrimaryLabel);
        Assert.Equal(label, confirmation.SecondaryLabel);
        confirmation.SecondaryAction!();
    }

    [Theory]
    [InlineData(-31.5f, -4.05f, 171.1f, true, false)]
    [InlineData(-32.1f, -4.05f, 172.0f, true, false)]
    [InlineData(-30.1f, -4.05f, 171.1f, false, false)]
    [InlineData(-32.1f, -4.05f, 176.5f, false, false)]
    [InlineData(-32.1f, -.1f, 171.1f, false, false)]
    [InlineData(-33.95f, -2.95f, 171.59f, false, true)]
    [InlineData(-39.65f, -2.95f, 183, false, false)]
    public void Computer_is_inside_the_office_and_cannot_be_used_through_a_wall(
        float x, float y, float z, bool desk, bool street)
    {
        var site = _site! with { Player = new(x, y, z) };
        Assert.Equal(desk, site.AtOfficeDesk);
        Assert.Equal(street, site.AtGate);
        Assert.False((site with { Door = Hq }).AtOfficeDesk);
    }

    [Fact]
    public void Leaving_the_scene_forgets_temporary_ground_even_before_another_poll()
    {
        _site = _site! with { Loading = true, Player = new(-39, -3.4f, 200) };
        using var host = new Chapter4DockHost(_dock, new Input(), Assert.Fail);
        host.Update(.5f, true);
        Assert.NotNull(_dock.LoadingSite);
        host.Reset();
        Assert.Null(_dock.LoadingSite);
        Assert.Equal(0, _files.WriteCalls);
    }

    private sealed class ExitWaterfront(Action check) : IChapter4Waterfront
    {
        public void PrepareLanding(Chapter4Site? site) { }
        public bool Update(Chapter4Dock dock, float delta) => false;
        public void Dispose() => check();
    }

    [Fact]
    public void Exit_releases_office_focus_and_invalidates_links_before_removing_the_monitor()
    {
        _state = Chapter3State.CreateInitial("owner");
        var controller = FamilyComputer(() => true, _ => throw new InvalidOperationException());
        var input = new Input { CameraAvailable = true, CanFocus = true, Key = Release1DecisionPromptInput.Open };
        var removals = 0;
        var scene = new ExitWaterfront(() =>
        {
            Assert.False(input.CursorVisible);
            Assert.Null(controller.Card);
            Assert.Equal(1, input.Restores);
            removals++;
        });
        var host = new Chapter4DockHost(controller, input, Assert.Fail, scene);
        host.Update(.5f, true);
        Assert.True(input.CursorVisible);
        var stale = controller.Card!.Desktop!.Apps[1];
        host.Reset();
        stale.Open();
        Assert.Null(controller.Card);
        Assert.Equal(1, removals);
        host.Dispose();
        host.Dispose();
        host.Update(.5f, true);
        Assert.Null(controller.Card);
        Assert.Equal(2, removals);
    }

    [Fact]
    public void Loading_over_a_pier_can_only_request_temporary_ground()
    {
        _site = _site! with { Loading = true, Player = new(-39, -3.4f, 200) };
        Assert.Null(Read());
        Assert.NotNull(_dock.LoadingSite);
        Assert.Null(_dock.Waterfront);
        _site = _site with { Player = Gate };
        Assert.Null(Read());
        Assert.Null(_dock.LoadingSite);
        Assert.Equal(0, _files.WriteCalls);
    }

    [Fact]
    public void Solo_release_follows_a_canonical_save_without_a_launcher_and_rejects_other_sessions()
    {
        var root = Path.Combine(Path.GetTempPath(), "Saves", "76561198000000000");
        var first = Path.Combine(root, "SaveGame_1");
        var other = Path.Combine(root, "SaveGame_4");
        Assert.True(Chapter4Site.CanUseSlot(first, true));
        Assert.True(Chapter4Site.CanUseSlot(other + Path.DirectorySeparatorChar, true));
        Assert.False(Chapter4Site.CanUseSlot(first, false));
        Assert.False(Chapter4Site.CanUseSlot(null, true));
        Assert.False(Chapter4Site.CanUseSlot("SaveGame_4", true));
        Assert.False(Chapter4Site.CanUseSlot(Path.Combine(Path.GetTempPath(), "SaveGame_4"), true));
        Assert.False(Chapter4Site.CanUseSlot(first + ".bak", true));
        Assert.False(Chapter4Site.CanUseSlot(Path.Combine(first, "OrganizedCrime"), true));
        Assert.False(Chapter4Site.CanUseSlot(Path.Combine(root, "SaveGame_0"), true));
        Assert.False(Chapter4Site.SameSlot(first, other));
    }

    [Fact]
    public void Inventory_requires_one_exact_absolute_save_folder()
    {
        var slot = Path.Combine(Path.GetTempPath(), "SaveGame_4");
        Assert.False(Chapter4Site.SameSlot(null, slot));
        Assert.False(Chapter4Site.SameSlot("SaveGame_4", slot));
        Assert.False(Chapter4Site.SameSlot(slot, null));
        Assert.False(Chapter4Site.SameSlot(slot, slot + ".bak"));
        Assert.False(Chapter4Site.SameSlot(slot, Path.Combine(slot, "OrganizedCrime")));
        Assert.True(Chapter4Site.SameSlot(slot, slot + Path.DirectorySeparatorChar));
    }

    [Fact]
    public void Missing_moved_or_mismatched_site_cannot_start_and_old_cards_cannot_follow_the_player()
    {
        var good = _site!;
        foreach (var bad in new Chapter4Site?[] { null, good with { Root = Gate }, good with { Door = Hq },
            good with { Player = new(float.NaN, 0, 0) }, good with { Player = Gate with { Y = 8 } } })
        {
            _site = bad;
            Assert.Null(Read());
        }
        _site = good;
        var card = Read()!;
        _site = good with { Player = new(0,0,0) };
        card.PrimaryAction();
        Assert.Null(Read());
        _site = good;
        card = Read()!;
        _host.Status = Release1StoryHostContextReadStatus.UnsupportedMultiplayer;
        card.PrimaryAction();
        Assert.Null(Read());
        Assert.Equal(0, _files.WriteCalls);
    }

    [Fact]
    public void Reminder_keeps_existing_tasks_and_never_acknowledges_story_or_leaks_to_other_slots()
    {
        var original = new Chapter3PresentationPlan(Array.Empty<Chapter3DesiredMessage>(), null,
            new(Chapter3QuestCopy.QuestKey, Chapter3QuestCopy.QuestTitle,
                new[] { new Release1DesiredEntry("Keep me", Release1DesiredEntryState.Active, null) }));
        Assert.Equal("Meet Vince", Read()!.PrimaryLabel);
        var intro = _dock.Reminder!;
        Assert.Same(original, intro.Append(original, "other"));
        var shown = intro.Append(original, "owner");
        Assert.Contains("Vince", Assert.Single(shown.Messages).Text);
        Assert.Equal("Keep me", shown.Quest!.Entries[0].Text);
        Assert.Contains("Small Warehouse", shown.Quest.Entries[1].Text);
        Assert.NotNull(shown.Quest.Entries[1].Marker);
        Click("Meet Vince");
        Assert.Equal("Continue", Read()!.PrimaryLabel);
        Assert.Empty(_dock.Reminder!.Append(original, "owner").Messages);
        Assert.Equal("Continue", Read()!.PrimaryLabel);
        _dock.Reset();
        Assert.Null(_dock.Reminder);
    }

    [Fact]
    public void Qualified_player_can_finish_the_order_by_playing_and_resume_at_the_gate()
    {
        Begin();
        Click("Review");
        Assert.Equal(Chapter4Stage.Finale, _service.Store!.Load().Envelope!.Story.Stage);
        _site = _site! with { Player = new(0, 0, 0) };
        _products.SeedStations(new Chapter3DemandStationSnapshot("station", Release1ProductionStationKind.LabOven,
            false, "", 0, false, new[] { new Chapter3DemandOutputSlot(0, "sample", 0) }));
        Assert.Null(Read());
        _products.SeedStations(new Chapter3DemandStationSnapshot("station", Release1ProductionStationKind.LabOven,
            false, "", 0, true, new[] { new Chapter3DemandOutputSlot(0, "sample", 250) }));
        Assert.Null(Read());
        _service.OnSaveStart();
        _service.OnSaveComplete();
        _dock.Reset();
        _service.OnPreLoad();
        _host.Snapshot = _host.Snapshot with { LoadEpoch = 2 };
        _site = _site with { Player = Gate };
        Click("Report to Vince");
        Click("Continue");
        Assert.False(_service.ReservesAssignment());
        Click("Review");
        _minute += 1440;
        Click("Read message");
        Click("Continue");
        var gateOffer = Read()!;
        _site = _site with { Player = new(-39.8f, -2.93f, 183) };
        gateOffer.PrimaryAction();
        Assert.Null(_service.Store.Load().Envelope!.Dock!.Trip);
        Assert.Null(Read()); // The former outdoor computer no longer opens the office.
        _site = _site with { Player = new(-31.5f, -4.04f, 171.15f) };
        Assert.True(Read()!.Board!.AtOfficeDesk);
        Click("Story job");
        _site = _site with { Player = Gate };
        Assert.Equal(Chapter4ShipmentStage.Offered, _service.Store.Load().Envelope!.Dock!.Trip!.Stage);
        Assert.Empty(_products.Changes);
        Assert.Equal(0, _cash);
        for (var i = 0; i < 4; i++)
        {
            if (i == 3) Confirm("Promise Arthur");
            if (i > 0) Click("Story job");
            Click("Accept");
            Click("Pick up");
            Assert.Equal("Check load", Read()!.PrimaryLabel);
            _site = _site with { Player = new(-41.2f, -2.93f, 201) };
            var staleDrop = Read()!;
            _site = _site with { Player = Gate };
            staleDrop.PrimaryAction();
            Assert.Equal(0, _service.Store.Load().Envelope!.Dock!.Trip!.Staged);
            _site = _site with { Player = new(-41.2f, -2.93f, 201) };
            Click("Load ship");
            _site = _site with { Player = Gate };
            Confirm("Dispatch");
            Click("Check time");
            var sailing = _service.Store.Load().Envelope!.Dock!.Trip!;
            _minute = sailing.Arrival;
            _site = _site with { Player = new(0, 0, 0) };
            Assert.Null(Read());
            _site = _site with { Player = Gate };
            Click("Continue");
            Click("Collect");
        }
        Assert.Equal(100000, _cash);
        Click("Answer");
        Assert.Contains("Boss", Read()!.Body);
        Click("Continue");
        Confirm("Tell Arthur");
        _cash += 400000;
        _service.OnSaveStart();
        _service.OnSaveComplete();
        var input = new Input();
        using (var host = new Chapter4DockHost(_dock, input, _ => { }))
        {
            void Press(Release1DecisionPromptInput key)
            {
                input.Key = key;
                host.Update(0.01f, true);
            }
            Press(Release1DecisionPromptInput.Open);
            _minute++;
            Press(Release1DecisionPromptInput.Primary);
            Assert.Equal("Buy Dock", _dock.Card!.SecondaryLabel);
            Press(Release1DecisionPromptInput.Close);
            Assert.False(input.CursorVisible);
            Press(Release1DecisionPromptInput.Open);
            Assert.Equal("Buy Dock", _dock.Card!.PrimaryLabel);
            Press(Release1DecisionPromptInput.Secondary);
            Assert.Equal(500000, _cash);
            Assert.False(_service.Store.Load().Envelope!.Story.OwnsDock);
        }
        Confirm("Buy Dock");
        Assert.Equal(0, _cash);
        // Quit without saving. The game's wallet and Dock must both roll back.
        _dock.Reset();
        _service.OnPreLoad();
        _host.Snapshot = _host.Snapshot with { LoadEpoch = 3 };
        _cash = 500000;
        Assert.Equal("Buy Dock", Read()!.PrimaryLabel);
        Confirm("Buy Dock");
        Assert.Equal(0, _cash);
        _service.OnSaveStart();
        _service.OnSaveComplete();
        _dock.Reset();
        _service.OnPreLoad();
        _host.Snapshot = _host.Snapshot with { LoadEpoch = 4 };
        Click("Continue");
        Assert.True(_service.Store!.Load().Envelope!.Story.OwnsDock);
        Assert.NotEqual("Sit with Arthur", Read()!.PrimaryLabel);
        _site = _site with { Player = Hq };
        Click("Sit with Arthur");
        Assert.Contains("warning", Read()!.Body);
        var ending = Chapter4Projector.For(_service.Store!.Load().Envelope!)!;
        Assert.Equal(ending.Text, Read()!.Body);
        Assert.Equal(Release1DesiredEntryState.Complete, ending.Quest.Entries.Single().State);
        Click("Continue");
        Assert.True(_service.Store.Load().Envelope!.Story.ArthurLoyaltyFractured);
        Assert.Null(Read());
        _site = _site with { Player = Gate };
        Click("Side job");
        Assert.Equal("Accept", Read()!.PrimaryLabel);
    }

    [Fact]
    public void Away_from_the_dock_the_deadline_still_runs_and_cooldown_is_preserved()
    {
        Begin();
        _site = _site! with { Player = new(0, 0, 0) };
        _minute += 5 * 1440;
        _state = _state with { LastProcessedElapsedDay = 146 };
        Assert.Null(Read());
        Assert.Equal(Chapter4Stage.Waiting, _service.Store!.Load().Envelope!.Story.Stage);
        _site = _site with { Player = Gate };
        Assert.Null(Read());
        _state = _state with { LastProcessedElapsedDay = 148 };
        _minute += 2 * 1440;
        Assert.Equal("Meet Vince", Read()!.PrimaryLabel);
    }

    [Fact]
    public void Pending_card_cannot_run_after_slot_change_or_during_native_save()
    {
        Click("Meet Vince");
        var card = Read()!;
        _service.OnSaveStart();
        card.PrimaryAction();
        _service.OnSaveComplete();
        Assert.NotNull(_service.Store!.Load().Envelope!.PendingObjective);
        _dock.Reset();
        var next = Read()!;
        _host.Snapshot = _host.Snapshot with { LoadEpoch = 9 };
        next.PrimaryAction();
        Assert.Null(Read());
    }

    [Theory]
    [InlineData("escape")]
    [InlineData("leave")]
    [InlineData("phone")]
    [InlineData("load")]
    [InlineData("unavailable")]
    public void Desktop_camera_is_scoped_to_one_visit_even_when_interrupted(string exit)
    {
        var inside = true;
        var desk = FamilyComputer(() => inside, _ => throw new InvalidOperationException());
        desk.Refresh();
        var input = new Input
        {
            CameraAvailable = true, CanFocus = exit != "unavailable",
            Approaching = true, Key = Release1DecisionPromptInput.Open
        };
        using var host = new Release1DecisionPromptHost(() => desk.Card, input);
        host.Update();
        Assert.True(host.ModalOpen);
        Assert.True(input.Family);
        input.Key = Release1DecisionPromptInput.Primary;
        host.Update();
        Assert.Equal(input.CanFocus ? OfficeApp.Today : OfficeApp.Journal, desk.Card!.Desktop!.App);
        input.Key = Release1DecisionPromptInput.None;
        switch (exit)
        {
            case "load": host.OnPreLoad(); break;
            case "phone": input.VanillaUiOwnsCursor = true; break;
            case "leave": inside = false; desk.Refresh(); break;
            default: input.Key = Release1DecisionPromptInput.Close; break;
        }
        host.Update();
        Assert.False(host.ModalOpen);
        host.OnPreLoad();
        Assert.Equal(input.CanFocus ? 1 : 0, input.Restores);
    }

    private sealed class Input : IRelease1DecisionPromptPlatform, IOfficeCamera
    {
        internal bool CanFocus, Family;
        internal int Restores;
        public bool Approaching { get; init; }
        public bool Approach(bool family) { Family = family; return CanFocus; }
        public void Leave() => Restores++;
        public bool CameraAvailable { get; init; }
        public bool VanillaUiOwnsCursor { get; set; }
        public Release1CursorLockState CursorLockState => Release1CursorLockState.Locked;
        public bool CursorVisible { get; private set; }
        public string OpenKeyLabel => "F5";
        internal Release1DecisionPromptInput Key;
        public Release1DecisionPromptInput ReadInput(bool modalOpen) => Key;
        public void AddActiveUiElement(string token) { }
        public void RemoveActiveUiElement(string token) { }
        public void SetCanLook(bool value) { }
        public void FreeMouse() { }
        public void LockMouse() { }
        public void SetCursor(Release1CursorLockState state, bool visible) => CursorVisible = visible;
    }

    public Release1SmallCourtesyWorldReadStatus TryReadContext(out Release1StoryHostContextSnapshot context)
    {
        context = _host.Snapshot;
        return Release1SmallCourtesyWorldReadStatus.Ready;
    }
    public Release1SmallCourtesyWorldReadStatus TryReadCanonicalTotalMinutes(out double time)
    {
        time = _minute;
        return Release1SmallCourtesyWorldReadStatus.Ready;
    }
    public Release1SmallCourtesyWorldReadStatus TryReadCashBalance(out float balance)
    {
        balance = _cash;
        return Release1SmallCourtesyWorldReadStatus.Ready;
    }
    public Release1SmallCourtesyWorldMutationStatus TryChangeCashBalance(float amount)
    {
        _cash += amount;
        return Release1SmallCourtesyWorldMutationStatus.Succeeded;
    }
    public Release1SmallCourtesyWorldMutationStatus TryDebitCashBalance(float amount, float maximumDebit)
    {
        Assert.Equal(-maximumDebit, amount);
        _cash += amount;
        return Release1SmallCourtesyWorldMutationStatus.Succeeded;
    }
    public Release1SmallCourtesyWorldMutationStatus TryDebitCashBalance(float amount) =>
        throw new InvalidOperationException();
}
