using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.Tests.TestKit;
using Xunit;
using static OrganizedCrime.Model.Chapter4Stage;

namespace OrganizedCrime.Tests;

public sealed class Chapter4WalkthroughTests : IWalletWorld, IChapter4Staff
{
    private readonly Chapter4Employee _employee = new(Guid.NewGuid(), "Mel", "Sweatshop", "Handler", null);
    IReadOnlyList<Chapter4Employee> IChapter4Staff.Employees() => new[] { _employee };
    private readonly FakeSidecarFileSystem _files = new();
    private readonly FakeMutableHostContext _host = new()
    {
        Snapshot = new(Guid.NewGuid(), 1, "owner", Path.GetTempPath())
    };
    private Chapter3State _chapter = Chapter4StoryTests.Warehouse();
    private long _now = 141 * 1440;
    private float _cash;
    private int _payments;
    private bool _interrupt;
    private int _readsUntilFailure;

    private Chapter4StateStore Open()
    {
        Assert.True(Chapter4StateStore.TryOpen(_host.TryRead, _chapter, out var store, _files));
        return store!;
    }

    // Every user action starts from a freshly decoded file.
    private Chapter4Session Session => new(Open(), _now);
    private Chapter4SaveEnvelope Read => Open().Load().Envelope!;
    private Chapter4Dock Dock => Read.Dock!;
    private void Ack(Chapter4Stage stage)
    {
        var saved = Read;
        Assert.Equal(stage, saved.Story.Stage);
        Assert.NotNull(saved.PendingObjective);
        Assert.True(Open().TryAcknowledge(saved.Story.Revision));
        if (saved.Dock!.Uncollected > 0) Collect();
    }

    private void FinishWarehouse()
    {
        Assert.False(Session.Start(_chapter, true, false, Chapter3DemandProductType.Weed, "sample"));
        Assert.True(Session.Start(_chapter, true, true, Chapter3DemandProductType.Weed, "sample"));
        var sent = new HashSet<string>();
        bool Display(Chapter4Scene scene)
        {
            Assert.DoesNotContain("betray", scene.Quest.Entries.Single().Text);
            Assert.Contains("Vince", scene.Text);
            sent.Add(scene.Key);
            return true;
        }
        Assert.False(Chapter4Projector.Publish(Open(), _ => false));
        _files.FailStage = OrganizedCrime.Core.Persistence.SidecarIoStage.ReplaceAtomically;
        Assert.False(Chapter4Projector.Publish(Open(), Display));
        _files.FailStage = null;
        Assert.True(Chapter4Projector.Publish(Open(), Display));
        Assert.Single(sent);
        Assert.False(Chapter4Projector.Publish(Open(), Display));
        Assert.False(Session.Visit(false));
        Assert.True(Session.Visit(true));
        Assert.False(Session.Deliver(1, Chapter3DemandProductType.Weed, 249));
        Assert.False(Session.Deliver(1, Chapter3DemandProductType.Weed, 250));
        Assert.True(Session.RecordProduction(1, "sample", 250));
        Assert.True(Session.Deliver(1, Chapter3DemandProductType.Weed, 250));
        Ack(AwaitingNews);
        Assert.True(Session.News());
        Ack(FirstContract);
    }

    private void Commission(bool authored, bool risk = false)
    {
        Assert.True(Session.Offer(Chapter4Contract.Commission, 40, authored));
        var old = Session;
        Assert.True(Session.Accept());
        Assert.False(old.Accept());
        Assert.True(Session.StageSupplied(40));
        Assert.True(Session.Dispatch(risk ? 0 : 99, 0));
        Assert.False(Session.Dispatch(99, 0));
        Assert.False(Session.Offer(Chapter4Contract.Commission, 40, false));
        _now = Dock.Trip!.Arrival;
        Assert.True(Session.Tick());
        if (risk)
        {
            Assert.Equal(Chapter4ShipmentStage.Decision, Dock.Trip!.Stage);
            _now += 1440;
            Assert.True(Session.Tick());
            Assert.True(Session.Choose(Chapter4Choice.Wait));
        }
        Assert.Equal(25000, Dock.Uncollected);
        if (authored) Assert.False(Session.Pay(this, Chapter4Payment.Reward));
        else Collect();
    }

    private void Collect()
    {
        Assert.True(Session.Pay(this, Chapter4Payment.Reward));
        Assert.False(Session.Pay(this, Chapter4Payment.Reward));
    }

    private void ThroughCall()
    {
        FinishWarehouse();
        Commission(false);
        Assert.Equal(FirstContract, Read.Story.Stage);
        Commission(true, true);
        Ack(SecondContract);
        Commission(true);
        Ack(Scrutiny);
        Assert.False(Session.Call());
        Commission(true);
        Assert.True(Dock.Pressure.ScriptedApplied);
        Ack(ArthurQuestions);
        Assert.True(Session.PromiseArthur());
        Commission(true);
        Ack(AwaitingCall);
        Assert.True(Session.Call());
        Ack(PurchaseOffered);
        Assert.True(Read.Story.NellSupportsPlayer);
    }

    [Fact]
    public void Story_survives_restart_from_warehouse_to_the_ending_and_post_story_trade()
    {
        ThroughCall();
        Assert.True(Session.TellArthur());
        Assert.False(Session.Pay(this, Chapter4Payment.Purchase));
        Assert.False(Read.Story.OwnsDock);
        for (var i = 0; i < 15; i++) Commission(false);
        Assert.True(Session.Pay(this, Chapter4Payment.Purchase));
        Assert.Equal(0, _cash);
        Ack(DockOwned);
        Assert.False(Session.Pay(this, Chapter4Payment.Purchase));
        Assert.True(Session.Loss());
        Ack(Complete);
        Assert.True(Read.Story.ArthurLoyaltyFractured);
        Assert.True(Dock.ArthurConfides);
        Commission(false);
        Assert.True(Dock.Accounts.OwnedTripCompleted);
        Assert.True(Session.StartShift(1, _employee.Id, this));
        Assert.True(Session.Assign(1, Chapter4Role.Mechanic));
        _now += 10 * 1440;
        Assert.True(Session.Tick());
        Assert.True(Dock.Accounts.BonusesPaused);
        Assert.True(Session.Pay(this, Chapter4Payment.Invoice));
        Assert.False(Dock.Accounts.BonusesPaused);
        Assert.Equal(13000, _cash);
    }

    [Fact]
    public void An_export_uses_only_the_selected_transfer_and_returns_stock_once()
    {
        FinishWarehouse();
        _now += 2 * 1440;
        Assert.True(Session.Offer(Chapter4Contract.Export, 50, false));
        Assert.True(Session.Accept());
        var cargo = new Cargo { Count = 50 };
        Assert.False(Session.Transfer(cargo, Chapter4Transfer.Stage, 51));
        cargo.ReadsUntilFailure = 2;
        Assert.False(Session.Transfer(cargo, Chapter4Transfer.Stage, 50));
        Assert.Null(Dock.Cargo);
        Assert.Equal(50, cargo.Count);
        Assert.True(Session.Transfer(cargo, Chapter4Transfer.Stage, 50));
        Assert.Equal(0, cargo.Count);
        Assert.True(Session.Transfer(cargo, Chapter4Transfer.Withdraw, 5));
        Assert.True(Session.Cancel());
        cargo.Space = 0;
        Assert.False(Session.Transfer(cargo, Chapter4Transfer.Claim, 45));
        Assert.Equal(45, Dock.Trip!.ClaimUnits);
        cargo.Space = 50;
        cargo.Ambiguous = true;
        Assert.False(Session.Transfer(cargo, Chapter4Transfer.Claim, 45));
        Assert.False(Session.Transfer(cargo, Chapter4Transfer.Claim, 45));
        Assert.True(Session.ReconcileCargo(cargo));
        Assert.False(Session.ReconcileCargo(cargo));
        Assert.Equal(50, cargo.Count);
        Assert.True(Dock.Trip!.IsClosed);
    }

    private sealed class Cargo : IChapter4CargoWorld
    {
        public int Count, Space = 50;
        public int ReadsUntilFailure;
        public bool Ambiguous;
        public bool Read(Chapter4Contract kind, out int units, out int free)
        {
            units = Count;
            free = Space;
            return --ReadsUntilFailure != 0 && kind == Chapter4Contract.Export;
        }
        public Release1SmallCourtesyWorldMutationStatus Apply(Chapter4Contract kind, int delta)
        {
            Count += delta;
            Space -= delta;
            return Ambiguous ? Release1SmallCourtesyWorldMutationStatus.Ambiguous :
                Release1SmallCourtesyWorldMutationStatus.Succeeded;
        }
    }

    [Fact]
    public void Office_shows_terms_holds_and_frozen_benefits_without_altering_the_save()
    {
        ThroughCall();
        var writes = _files.WriteCalls;
        var offer = Session.Office!;
        Assert.Equal(500000, offer.PurchasePrice);
        Assert.Equal(25000, offer.Commission.Reward);
        Assert.Equal(80, offer.Stats.Capacity);
        Assert.Equal(writes, _files.WriteCalls);
        _cash = 900000;
        Assert.True(Session.Pay(this, Chapter4Payment.Purchase));
        Ack(DockOwned);
        Assert.True(Session.Pay(this, Chapter4Payment.Upgrade, Chapter4Upgrade.Speed));
        Assert.False(Session.Pay(this, Chapter4Payment.Upgrade, Chapter4Upgrade.Speed));
        Assert.True(Session.Offer(Chapter4Contract.Commission, 40, false));
        Assert.True(Session.Accept());
        Assert.True(Session.StageSupplied(40));
        Assert.True(Session.Dispatch(0, 0));
        Assert.True(Session.StartShift(1, _employee.Id, this));
        Assert.True(Session.Assign(1, Chapter4Role.Clerk));
        Assert.Equal(4, Session.Office!.Manifest!.Stats.ProcessingHours);
        Assert.Equal(3, Session.Office!.Stats.ProcessingHours);
        Assert.Equal(18, Session.Office!.Stats.TravelHours);
        _now = Dock.Trip!.Arrival;
        Assert.True(Session.Tick());
        Assert.True(Session.Office!.CanWait);
        Assert.False(Session.Office!.CanUseInfluence);
        Assert.True(Session.Choose(Chapter4Choice.Partial));
        Assert.Equal(12500, Session.Office!.ReadyToCollect);
        Assert.False(Session.Office!.CanOffer);
        Assert.True(Session.Pay(this, Chapter4Payment.Reward));
        Assert.True(Session.Office!.CanOffer);
    }

    [Fact]
    public void A_fractional_wallet_can_collect_a_whole_dollar_reward()
    {
        _cash = 100.1f;
        FinishWarehouse();
        Commission(false);
        Assert.Equal(25100.1f, _cash);
        Assert.False(new Chapter4Intent(Chapter4Payment.Reward, Chapter4Upgrade.None, float.MaxValue, 25000).IsValid);
    }

    [Fact]
    public void A_newer_or_inconsistent_nested_save_cannot_authorize_a_payment()
    {
        ThroughCall();
        _cash = 600000;
        var path = Open().FilePath;
        var original = _files.Seeded(path)!;
        foreach (var field in new[] { "LastDay", "Score", "NewField" })
        {
            var json = System.Text.Json.Nodes.JsonNode.Parse(original)!;
            var profile = json["dock"]!["Pressure"]!.AsObject();
            if (field == "LastDay") Assert.True(profile.Remove(field));
            else profile[field] = 101;
            var raw = json.ToJsonString();
            _files.Seed(path, raw);
            Assert.False(Open().Load().Succeeded);
            Assert.False(Session.Pay(this, Chapter4Payment.Purchase));
            Assert.Equal(raw, _files.Seeded(path));
            Assert.Equal(600000, _cash);
        }
    }

    [Fact]
    public void An_interrupted_purchase_never_debits_twice()
    {
        ThroughCall();
        _cash = 600000;
        _readsUntilFailure = 2;
        Assert.False(Session.Pay(this, Chapter4Payment.Purchase));
        Assert.Null(Dock.Pending);
        Assert.Equal(600000, _cash);
        _interrupt = true;
        Assert.False(Session.Pay(this, Chapter4Payment.Purchase));
        _files.FailStage = null;
        Assert.NotNull(Dock.Pending);
        Assert.False(Session.Pay(this, Chapter4Payment.Purchase));
        Assert.False(Session.Offer(Chapter4Contract.Commission, 40, false));
        var calls = _payments;
        _cash++;
        Assert.False(Session.Reconcile(this));
        _cash--;
        Assert.True(Session.Reconcile(this));
        Assert.False(Session.Reconcile(this));
        Assert.Equal(calls, _payments);
        Assert.Equal(100000, _cash);
        Ack(DockOwned);
        Assert.False(Session.TellArthur());
        Assert.True(Session.Loss());
        Assert.False(Dock.ArthurConfides);
        Assert.True(Read.Story.ArthurLoyaltyFractured);
        Assert.DoesNotContain("warning", Chapter4Projector.For(Read)!.Text);
    }

    [Fact]
    public void Late_delivery_cannot_finish_a_second_attempt()
    {
        Assert.True(Session.Start(_chapter, true, true, Chapter3DemandProductType.Weed, "sample"));
        Ack(Finale);
        _now += 5 * 1440;
        Assert.True(Session.Tick());
        Assert.Equal(Waiting, Read.Story.Stage);
        _chapter = Chapter4StoryTests.Warehouse(26);
        Assert.False(Session.Start(_chapter, true, true, Chapter3DemandProductType.Weed, "sample"));
        _now += 2 * 1440;
        _chapter = Chapter4StoryTests.Warehouse(28);
        Assert.True(Session.Start(_chapter, true, true, Chapter3DemandProductType.Weed, "sample"));
        Ack(Finale);
        Assert.True(Session.Visit(true));
        Assert.False(Session.Deliver(1, Chapter3DemandProductType.Weed, 250));
        Assert.False(Session.RecordProduction(1, "sample", 250));
        Assert.True(Session.RecordProduction(3, "sample", 250));
        Assert.True(Session.Deliver(3, Chapter3DemandProductType.Weed, 250));
    }

    public Release1SmallCourtesyWorldReadStatus TryReadCashBalance(out float balance)
    {
        balance = _cash;
        if (--_readsUntilFailure == 0) return Release1SmallCourtesyWorldReadStatus.Unavailable;
        return Release1SmallCourtesyWorldReadStatus.Ready;
    }

    public Release1SmallCourtesyWorldMutationStatus TryChangeCashBalance(float amount)
    {
        Assert.True(amount > 0);
        _cash += amount;
        _payments++;
        return Release1SmallCourtesyWorldMutationStatus.Succeeded;
    }

    public Release1SmallCourtesyWorldMutationStatus TryDebitCashBalance(float amount) =>
        throw new InvalidOperationException("Expected bounded debit");

    public Release1SmallCourtesyWorldMutationStatus TryDebitCashBalance(float amount, float maximumDebit)
    {
        Assert.Equal(-maximumDebit, amount);
        _cash += amount;
        _payments++;
        if (_interrupt)
            _files.FailStage = OrganizedCrime.Core.Persistence.SidecarIoStage.ReplaceAtomically;
        return Release1SmallCourtesyWorldMutationStatus.Succeeded;
    }
}
