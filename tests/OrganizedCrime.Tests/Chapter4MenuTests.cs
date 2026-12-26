using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.Tests.TestKit;
using Xunit;
using static OrganizedCrime.Model.Chapter4Stage;

namespace OrganizedCrime.Tests;

public sealed class Chapter4MenuTests : IWalletWorld
{
    private sealed class Roster : IChapter4Staff
    {
        internal readonly Chapter4Employee Handler = new(Guid.NewGuid(), "Jack", "Docks Warehouse", "Handler", null);
        internal readonly Chapter4Employee Cleaner = new(Guid.NewGuid(), "Jo", "Sweatshop", "Cleaner", null);
        internal Chapter4Employee[]? Snapshot;
        public IReadOnlyList<Chapter4Employee> Employees() => Snapshot ?? new[] { Handler, Cleaner };
    }

    private readonly Roster _roster = new();
    private readonly Chapter4Menu _menu = new();
    private readonly Chapter4StateStore _store;
    private long _now = 141 * 1440;
    private int _roll = 50;
    private float _cash = 1_000_000;
    private bool _ambiguous;
    private bool _allow = true;
    private int _walletCalls;
    private Chapter4SaveEnvelope Saved => _store.Load().Envelope!;
    private Chapter4Dock Dock => Saved.Dock!;
    private Chapter4Session Session => new(_store, _now);

    public Chapter4MenuTests()
    {
        _menu.StaffSource = _roster;
        var host = new FakeMutableHostContext { Snapshot = new(Guid.NewGuid(), 1, "owner", Path.GetTempPath()) };
        var warehouse = Chapter4StoryTests.Warehouse();
        Assert.True(Chapter4StateStore.TryOpen(host.TryRead, warehouse, out var store, new FakeSidecarFileSystem()));
        _store = store!;
        Assert.True(Session.Start(warehouse, true, true, Chapter3DemandProductType.Weed, "sample"));
        Acknowledge(Finale);
        Assert.True(Session.Visit(true));
        Assert.True(Session.RecordProduction(1, "sample", 250));
        Assert.True(Session.Deliver(1, Chapter3DemandProductType.Weed, 250));
        Acknowledge(AwaitingNews);
        Assert.True(Session.News());
        Acknowledge(FirstContract);
    }

    private void Acknowledge(Chapter4Stage stage)
    {
        Assert.Equal(stage, Saved.Story.Stage);
        Assert.Null(Build());
        Assert.True(_store.TryAcknowledge(Saved.Story.Revision));
    }

    private Release1DecisionPromptCard? Build()
    {
        var current = Saved;
        return _menu.Build(Session, current, this, () => _roll, action =>
            _allow && Saved == current && action());
    }

    private Release1DecisionPromptCard Find(string label)
    {
        var card = Build()!;
        for (var i = 0; i < 16; i++)
        {
            Assert.InRange(card.Body.Split('\n').Length, 1, 6);
            Assert.All(card.Body.Split('\n'), line => Assert.InRange(line.Length, 1, 52));
            Assert.DoesNotContain("Import", card.Title);
            Assert.DoesNotContain("Export", card.Title);
            Assert.DoesNotContain("/100", card.Body);
            if (card.PrimaryLabel == label) return card;
            if (card.SecondaryAction is null) break;
            card.SecondaryAction();
            card = Build()!;
        }
        throw new InvalidOperationException($"Could not find {label} from {card.Title}.");
    }

    private void Pick(string label) => Find(label).PrimaryAction();

    private void Confirm(string label)
    {
        var before = Saved;
        Pick(label);
        Assert.Equal(before, Saved);
        var card = Build()!;
        Assert.Equal("Back", card.PrimaryLabel);
        Assert.Equal(label, card.SecondaryLabel);
        card.SecondaryAction!();
    }

    private void Sail(bool story)
    {
        Pick(story ? "Story job" : "Side job");
        Assert.Equal(story, Dock.Authored);
        Assert.Equal(Chapter4Contract.Commission, Dock.Trip!.Kind);
        Assert.Contains("$25,000", Find("Accept").Body);
        Pick("Accept");
        Pick("Stage 40");
        Assert.Equal(40, Dock.Trip!.Staged);
        if (Session.AtRisk)
            Assert.Contains(Session.Office!.Stats.Concealment ? "40% seizure" : "80% seizure", Find("Dispatch").Body);
        Confirm("Dispatch");
        Assert.Contains("28h", Build()!.Body);
        _now = Dock.Trip!.Arrival;
        Assert.True(Session.Tick());
    }

    private void PurchaseOffer(bool promise)
    {
        foreach (var next in new[] { SecondContract, Scrutiny, ArthurQuestions, AwaitingCall })
        {
            if (next == AwaitingCall && promise) Confirm("Promise Arthur");
            Sail(true);
            Acknowledge(next);
            Pick("Collect");
        }
        Pick("Answer");
        Acknowledge(PurchaseOffered);
    }

    private void Buy()
    {
        Assert.Contains("$500,000", Find("Buy Dock").Body);
        Confirm("Buy Dock");
        Acknowledge(DockOwned);
        Assert.Contains("headquarters", Build()!.Body);
        Assert.True(Session.Loss()); // Headquarters owns the final conversation.
        Acknowledge(Complete);
    }

    private sealed class Hotbar : IChapter4Inventory
    {
        public int Slots => 5;
        public Chapter4Stack? Stack = new(3, "sample", "carton", 2, 12, 10);
        public int Writes;
        public bool Readable = true, Ignore, Interrupt, Swapped;

        public bool Read(int slot, out Chapter4Stack? stack, out string name)
        {
            name = "Sample";
            stack = Stack;
            return slot == 3 && Readable;
        }

        public bool AttemptRemoval(Chapter4Deposit receipt)
        {
            if (Swapped)
            {
                Stack = null;
                return false;
            }
            ++Writes;
            Assert.Equal(Stack, receipt.Before);
            if (Ignore) return true;
            Stack = receipt.Remaining == 0 ? null : Stack! with { Count = receipt.Remaining };
            if (Interrupt) Readable = false;
            return true;
        }
    }

    [Fact]
    public void Deliveries_confirm_one_stack_and_stop_at_the_physical_storage_limit()
    {
        var bag = new Hotbar();
        _menu.Inventory = bag;
        Assert.False(Session.Deposit(bag, new(bag.Stack!, 1)));
        PurchaseOffer(false);
        Buy();
        Pick("Deliver goods");
        Pick("Slot 4 x1");
        var stale = Build()!;
        bag.Stack = bag.Stack! with { Quality = 1 };
        stale.SecondaryAction!();
        Assert.Equal(0, bag.Writes);
        Pick("Deliver goods");
        Confirm("Slot 4 x1");
        Assert.Equal(10, Dock.Freight);
        Assert.Equal(11, bag.Stack!.Count);
        Assert.False(Session.Deposit(bag, new(bag.Stack!, int.MaxValue)));
        Pick("Deliver goods");
        Confirm("Slot 4 x9");
        Assert.Equal(100, Dock.Freight);
        Assert.Equal(2, bag.Stack!.Count);
        Assert.Equal(2, bag.Writes);
    }

    [Fact]
    public void A_failed_or_interrupted_debit_cannot_be_repeated_or_credit_a_different_item()
    {
        PurchaseOffer(false);
        Buy();
        var bag = new Hotbar { Ignore = true };
        var receipt = new Chapter4Deposit(bag.Stack!, 1);
        Assert.False(Session.Deposit(bag, receipt));
        Assert.Null(Dock.Deposit);
        bag.Ignore = false;
        bag.Interrupt = true;
        Assert.False(Session.Deposit(bag, receipt));
        Assert.Equal(receipt, Dock.Deposit);
        Assert.False(Session.Tick());
        Assert.False(Session.Deposit(bag, receipt));
        Assert.Equal(0, Dock.Freight);
        bag.Readable = true;
        bag.Stack = bag.Stack! with { Product = "other" };
        Assert.False(Session.CheckDeposit(bag));
        bag.Stack = bag.Stack with { Product = "sample" };
        Assert.True(Session.CheckDeposit(bag));
        Assert.False(Session.CheckDeposit(bag));
        Assert.Equal(2, bag.Writes);
        Assert.Equal(10, Dock.Freight);
    }

    [Fact]
    public void Moving_a_stack_out_just_before_the_debit_does_not_earn_freight()
    {
        PurchaseOffer(false);
        Buy();
        var bag = new Hotbar { Swapped = true };
        Assert.False(Session.Deposit(bag, new(bag.Stack!, 12)));
        Assert.Null(Dock.Deposit);
        Assert.Equal(0, Dock.Freight);
        Assert.Equal(0, bag.Writes);
    }

    [Fact]
    public void Empty_slot_is_only_a_receipt_for_a_full_stack_and_cannot_be_used_twice()
    {
        PurchaseOffer(false);
        Buy();
        var bag = new Hotbar { Stack = new(3, "sample", "single", 2, 20, 1) };
        var session = Session;
        var receipt = new Chapter4Deposit(bag.Stack, 20);
        Assert.True(session.Deposit(bag, receipt));
        Assert.False(session.Deposit(bag, receipt));
        Assert.Null(bag.Stack);
        Assert.Equal(20, Dock.Freight);
        Assert.Equal(1, bag.Writes);
    }

    [Fact]
    public void Manual_delivery_never_creates_stock_and_a_cancelled_crate_cannot_load_a_new_order()
    {
        _menu.Physical = true;
        Pick("Story job");
        Pick("Accept");
        Pick("Pick up");
        Assert.False(Session.StageSupplied(40));
        Assert.False(Session.HandToLoader());
        Assert.Equal(40, Dock.Batch);
        Assert.Equal(0, Dock.Trip!.Staged);
        Pick("Put down");
        Assert.Equal(0, Dock.Freight);
        Pick("Pick up");
        var stale = Session;
        Confirm("Cancel job");
        Assert.Equal(Chapter4Delivery.None, Dock.Delivery);
        Pick("Story job");
        Pick("Accept");
        Pick("Pick up");
        Assert.False(stale.UnloadAtBerth(Chapter4Delivery.Player));
        Assert.Equal(0, Dock.Trip!.Staged);
        _now = Dock.Trip.Deadline + 1;
        Assert.True(Session.Tick());
        Assert.Equal(Chapter4Delivery.None, Dock.Delivery);
        Assert.Equal(0, Dock.Freight);
        Assert.Equal(0, Dock.Uncollected);
    }

    [Fact]
    public void The_single_loader_slot_cannot_change_mid_run_and_never_charges_a_second_wage()
    {
        PurchaseOffer(false);
        Buy();
        Assert.True(Session.StartShift(1, _roster.Handler.Id, _roster));
        Assert.True(Session.StartShift(2, _roster.Cleaner.Id, _roster));
        Assert.True(Session.Assign(1, Chapter4Role.Loader));
        Assert.False(Session.Assign(2, Chapter4Role.Loader));
        _menu.Physical = true;
        Pick("Side job");
        Pick("Accept");
        Pick("Send loader");
        Assert.False(Session.Assign(1, Chapter4Role.Clerk));
        Assert.True(Session.UnloadAtBerth(Chapter4Delivery.Crew));
        Assert.False(Session.UnloadAtBerth(Chapter4Delivery.Crew));
        Assert.True(Session.Release(1));
        Assert.True(Session.Release(2));
        Assert.Equal(12_000, Dock.Accounts.WeeklyCost);
        Assert.Equal(0, Dock.Accounts.StaffCount);
    }

    [Fact]
    public void A_missing_or_unpaid_hire_cannot_consume_stock_or_grant_a_bonus()
    {
        PurchaseOffer(false);
        Buy();
        var handler = _roster.Handler;
        Assert.True(Session.StartShift(1, handler.Id, _roster));
        Assert.False(Session.StartShift(2, handler.Id, _roster));
        Assert.True(Session.Assign(1, Chapter4Role.Mechanic));
        Assert.Equal(93, Dock.Accounts.Stats.Reliability);
        _roster.Snapshot = new[] { handler with { Hold = "Unpaid" } };
        Assert.True(Session.SyncStaff(_roster.Employees()));
        Assert.False(Session.SyncStaff(_roster.Employees()));
        Assert.Equal(90, Dock.Accounts.Stats.Reliability);
        Assert.True(Session.Assign(1, Chapter4Role.Loader));
        Assert.False(Dock.Accounts.LoaderReady);
        _roster.Snapshot = null;
        Assert.True(Session.SyncStaff(_roster.Employees()));
        _menu.Physical = true;
        Pick("Side job");
        Pick("Accept");
        Pick("Send loader");
        _roster.Snapshot = new[] { handler with { Id = Guid.NewGuid() } };
        Assert.True(Session.SyncStaff(_roster.Employees()));
        Assert.False(Session.UnloadAtBerth(Chapter4Delivery.Crew));
        Assert.Equal(0, Dock.Trip!.Staged);
        Pick("Recall loader");
        Pick("Pick up");
        Assert.True(Session.UnloadAtBerth(Chapter4Delivery.Player));
        Assert.Equal(40, Dock.Trip!.Staged);
    }

    [Fact]
    public void An_anonymous_shift_on_an_older_save_ends_without_losing_the_last_batch_or_bill()
    {
        PurchaseOffer(false);
        Buy();
        _menu.Physical = true;
        Pick("Side job");
        Pick("Accept");
        var before = Saved;
        var legacy = Dock.Accounts.Hire(1).Assign(1, Chapter4Role.Loader).RecordLoading();
        Assert.True(_store.TryCommit(before, before.Story, Dock with
        {
            Accounts = legacy, Delivery = Chapter4Delivery.Crew, Version = Dock.Version + 1
        }));
        Assert.True(Session.SyncStaff(_roster.Employees()));
        Assert.Equal(Chapter4Delivery.None, Dock.Delivery);
        Assert.Equal(0, Dock.Trip!.Staged);
        Assert.Equal(0, Dock.Accounts.StaffCount);
        Assert.Equal(14_000, Dock.Accounts.WeeklyCost);
        Assert.True(Session.StartShift(1, _roster.Handler.Id, _roster));
        var paid = Dock.Accounts.Advance(Dock.Accounts.LastDay + 7);
        Assert.Equal(14_000, paid.AmountDue);
        Assert.Equal(12_000, paid.WeeklyCost);
        Assert.Equal(26_000, paid.Advance(paid.LastDay + 7).AmountDue);
    }

    [Fact]
    public void Large_rosters_page_by_name_and_only_Handlers_can_load()
    {
        PurchaseOffer(false);
        Buy();
        _roster.Snapshot = Enumerable.Range(1, 15).Select(i =>
            _roster.Cleaner with { Id = Guid.NewGuid(), Name = "Jo" }).ToArray();
        Pick("Staff");
        Pick("Assign #1");
        Pick("More staff");
        Pick("More staff");
        Confirm("15. Jo");
        Assert.Equal(_roster.Snapshot[14].Id, Dock.Accounts.Crew!.At(1));
        Pick("Staff");
        Pick("Manage #1");
        var card = Build()!;
        for (int i = 0; i < 6; ++i)
        {
            Assert.NotEqual("Loader", card.PrimaryLabel);
            card.SecondaryAction!();
            card = Build()!;
        }
    }

    [Fact]
    public void A_shift_confirmation_is_bound_to_the_selected_native_employee()
    {
        PurchaseOffer(false);
        Buy();
        Pick("Staff");
        Pick("Assign #1");
        Pick("1. Jack");
        var stale = Build()!;
        _roster.Snapshot = new[] { _roster.Handler with { Id = Guid.NewGuid() } };
        Assert.NotEqual("Back", Build()!.PrimaryLabel);
        stale.SecondaryAction!();
        Assert.Equal(0, Dock.Accounts.StaffCount);
        _roster.Snapshot = Array.Empty<Chapter4Employee>();
        Pick("Staff");
        Pick("Assign #1");
        Assert.Contains("Hire", Find("Employees").Body);
        Assert.Null(Dock.Accounts.Crew);
    }

    [Fact]
    public void Crew_transfers_one_batch_per_arrival_and_preserves_partial_stock_on_recall()
    {
        _cash = 4_000_000;
        PurchaseOffer(false);
        Buy();
        Pick("Staff");
        Pick("Assign #1");
        Confirm("1. Jack");
        Pick("Staff");
        Pick("Manage #1");
        Pick("Loader");
        Assert.Equal(1, Dock.Accounts.Loaders);
        Assert.True(Session.Pay(this, Chapter4Payment.Upgrade, Chapter4Upgrade.Storage));
        Assert.True(Session.Pay(this, Chapter4Payment.Upgrade, Chapter4Upgrade.Capacity));
        _now += (3 - _now / 1440 % 3) * 1440;
        Pick("Import");
        Pick("Accept");
        Pick("Stage 120");
        Confirm("Dispatch");
        _now = Dock.Trip!.Arrival;
        Assert.True(Session.Tick());
        Pick("Claim freight");
        _now += (5 - _now / 1440 % 3) % 3 * 1440;
        Pick("Export");
        Pick("Accept");
        _menu.Physical = true;
        Pick("Pick up");
        Assert.Equal(Chapter4Delivery.Player, Dock.Delivery);
        _menu.AtOfficeDesk = true;
        Pick("Hand to loader");
        Assert.False(Session.Release(1));
        Assert.False(Session.Dispatch(99, 99));
        Assert.False(Session.UnloadAtBerth(Chapter4Delivery.Player));
        var arrival = Session;
        Assert.True(arrival.UnloadAtBerth(Chapter4Delivery.Crew));
        Assert.False(arrival.UnloadAtBerth(Chapter4Delivery.Crew));
        Assert.Equal(80, Dock.Trip!.Staged);
        Assert.Equal(0, Dock.Accounts.CommittedSlots);
        Assert.Equal(40, Dock.Freight);
        Pick("Recall loader");
        Assert.False(Session.UnloadAtBerth(Chapter4Delivery.Crew));
        Pick("Pick up");
        Assert.True(Session.UnloadAtBerth(Chapter4Delivery.Player));
        Assert.Equal(0, Dock.Freight);
        Assert.Equal(Chapter4Delivery.None, Dock.Delivery);
        Assert.Equal(120, Dock.Trip!.Staged);
    }

    [Fact]
    public void Pier_expands_in_order_and_the_final_ship_can_complete_a_full_job()
    {
        _cash = 20_000_000;
        PurchaseOffer(false);
        Buy();
        Assert.False(Session.Pay(this, Chapter4Payment.Construction));
        Sail(false);
        Pick("Collect");
        var start = _cash;
        foreach (var (level, area, capacity) in new[] {
            (2, 356, 160), (3, 724, 240), (4, 724, 280), (5, 1056, 360), (6, 1344, 480) })
        {
            Confirm("Expand pier");
            var accounts = Dock.Accounts;
            Assert.Equal(level, accounts.PierLevel);
            Assert.Equal(area, Chapter4PierPlan.For(level).Area);
            Assert.Equal(capacity, accounts.Stats.Capacity);
        }
        Assert.Equal(14_600_000f, start - _cash);
        Assert.False(Session.Pay(this, Chapter4Payment.Construction));
        Pick("Bulk job");
        Pick("Accept");
        Pick("Stage 480");
        Confirm("Dispatch");
        Assert.Equal(480, Dock.Trip!.Staged);
        _now = Dock.Trip.Arrival;
        Assert.True(Session.Tick());
        Pick("Collect");
        Assert.Equal(0, Dock.Uncollected);
    }

    [Fact]
    public void Construction_respects_existing_investments_and_pending_receipts()
    {
        _cash = 4_000_000;
        PurchaseOffer(false);
        Buy();
        Sail(false);
        Pick("Collect");
        Pick("Ship upgrades");
        Confirm("Capacity");
        Assert.Contains("$540,000", Find("Expand pier").Body);
        Pick("Side job");
        Assert.False(Session.Pay(this, Chapter4Payment.Construction));
        Confirm("Cancel job");
        var before = _cash;
        _ambiguous = true;
        Assert.False(Session.Pay(this, Chapter4Payment.Construction));
        Assert.Equal(1, Dock.Accounts.PierLevel);
        Assert.True(Session.Reconcile(this));
        Assert.Equal(2, Dock.Accounts.PierLevel);
        Assert.Equal(before - 540_000, _cash);
        Assert.False(Session.Reconcile(this));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Story_and_repeat_jobs_coexist_and_Arthur_only_confides_if_told(bool tell)
    {
        Sail(false);
        Assert.Equal(FirstContract, Saved.Story.Stage);
        Pick("Collect");
        PurchaseOffer(true);
        if (tell) Confirm("Tell Arthur");
        Buy();
        Assert.True(Saved.Story.ArthurLoyaltyFractured);
        Assert.Equal(tell, Dock.ArthurConfides);
        Sail(false);
        Pick("Collect");
        Assert.Equal(650_000, _cash);
    }

    [Fact]
    public void Imported_stock_is_explicit_and_cancellation_returns_it_exactly_once()
    {
        PurchaseOffer(false);
        Buy();
        _now += (3 - _now / 1440 % 3) * 1440;
        Pick("Import");
        Pick("Accept");
        Pick("Stage 80");
        Confirm("Dispatch");
        _now = Dock.Trip!.Arrival;
        Assert.True(Session.Tick());
        Assert.Equal(0, Dock.Freight);
        var receipt = Find("Claim freight");
        receipt.PrimaryAction();
        receipt.PrimaryAction();
        Assert.Equal(80, Dock.Freight);
        Assert.False(Session.MoveFreight(Chapter4Transfer.Claim, 80));
        _now += (5 - _now / 1440 % 3) % 3 * 1440;
        Pick("Export");
        Pick("Accept");
        Assert.False(Session.MoveFreight(Chapter4Transfer.Stage, 81));
        Pick("Stage 80");
        Assert.Equal(0, Dock.Freight);
        Pick("Withdraw");
        Assert.Equal(80, Dock.Freight);
        Pick("Stage 80");
        Confirm("Cancel job");
        Pick("Claim freight");
        Assert.Equal(80, Dock.Freight);
        Pick("Export");
        Pick("Accept");
        Pick("Stage 80");
        Confirm("Dispatch");
        _now = Dock.Trip!.Arrival;
        Assert.True(Session.Tick());
        Pick("Collect");
        Assert.Equal(0, Dock.Freight);
        Assert.Equal(600_000 + Chapter4Contracts.ExportReward(80), _cash);
        Assert.Equal(Complete, Saved.Story.Stage);
    }

    [Fact]
    public void High_balance_bulk_payments_keep_every_dollar_in_the_wallet_or_on_account()
    {
        PurchaseOffer(false);
        Buy();
        _cash = 100_000_000f;
        for (var i = 1; i <= 8; i++)
        {
            Pick("Bulk job");
            Pick("Accept");
            Pick("Stage 80");
            Confirm("Dispatch");
            _now = Dock.Trip!.Arrival;
            Assert.True(Session.Tick());
            Pick("Collect");
            Assert.Equal(0, Dock.Uncollected);
            Assert.Equal(100_000_000L + i * 29_599L, (long)_cash + Dock.Credit);
        }
        Assert.Equal(0, Dock.Credit);
    }

    [Fact]
    public void Twenty_on_time_commissions_fund_the_dock_without_skipping_a_story_choice()
    {
        _cash = 0;
        var start = _now;
        PurchaseOffer(false);
        Assert.Equal(100_000, _cash);
        Assert.Contains("Still needed  $400,000", Find("Buy Dock").Body);
        for (var i = 0; i < 16; i++)
        {
            Sail(false);
            Pick("Collect");
            Assert.Equal(PurchaseOffered, Saved.Story.Stage);
        }
        Assert.Equal(20 * 28 * 60, _now - start);
        Assert.Equal(500_000, _cash);
        Buy();
        Assert.Equal(0, _cash);
        _now += 7 * 1440;
        Assert.True(Session.Tick());
        Assert.Contains("Pay within 2 days", Find("Pay bill").Body);
        _now += 1440;
        Assert.True(Session.Tick());
        Assert.Contains("Pay by tomorrow", Find("Pay bill").Body);
        _now += 1440;
        Assert.True(Session.Tick());
        Assert.Contains("Pay today", Find("Pay bill").Body);
        _now += 1440;
        Assert.True(Session.Tick());
        Assert.True(Dock.Accounts.BonusesPaused);
        Assert.Contains("Pay to resume bonuses", Find("Pay bill").Body);
        Assert.Contains("Still needed  $12,000", Find("Pay bill").Body);
        Sail(false);
        Pick("Collect");
        Confirm("Pay bill");
        Assert.Equal(13_000, _cash);
        Assert.False(Dock.Accounts.BonusesPaused);
    }

    [Fact]
    public void Owned_bulk_commissions_use_both_capacity_upgrades_and_reduce_unit_margin()
    {
        Assert.False(Session.Offer(Chapter4Contract.Bulk, 80, false));
        PurchaseOffer(false);
        Buy();
        Assert.Contains("80 supplied", Find("Bulk job").Body);
        Pick("Ship upgrades");
        Confirm("Capacity");
        Assert.Contains("100 supplied", Find("Bulk job").Body);
        Pick("Dock upgrades");
        Confirm("Storage");
        Assert.Contains("120 supplied", Find("Bulk job").Body);
        Pick("Bulk job");
        Pick("Accept");
        Pick("Stage 120");
        Confirm("Dispatch");
        _now = Dock.Trip!.Arrival;
        Assert.True(Session.Tick());
        var payment = Dock.Uncollected;
        var baseJob = Chapter4Contracts.Quote(Chapter4Contract.Bulk, 80);
        Assert.True(payment > baseJob && payment * 80 < baseJob * 120);
        Assert.Equal(0, Dock.Trip!.ClaimUnits);
        Assert.Equal(Complete, Saved.Story.Stage);
        Pick("Collect");
        Assert.Equal(0, Dock.Uncollected);
    }

    [Fact]
    public void Navigation_and_first_click_never_commit_and_old_callbacks_do_not_dispatch()
    {
        var before = Saved;
        _allow = false;
        Build()!.SecondaryAction!();
        _allow = true;
        Assert.Equal("Story job", Build()!.PrimaryLabel);
        Assert.Equal(before, Saved);
        Pick("Story job");
        Pick("Accept");
        Pick("Stage 40");
        Pick("Dispatch");
        var stale = Build()!.SecondaryAction!;
        Build()!.PrimaryAction();
        stale();
        Assert.False(Dock.Trip!.Dispatched);
        Pick("Withdraw");
        Assert.Equal(0, Dock.Trip!.Staged);
        Confirm("Cancel job");
        Assert.True(Dock.Trip!.IsClosed);
        Pick("Story job");
        Pick("Accept");
        Pick("Stage 40");
        Pick("Dispatch");
        _menu.Reset();
        Assert.Equal("Dispatch", Build()!.PrimaryLabel);
        stale();
        Assert.False(Dock.Trip!.Dispatched);
    }

    [Fact]
    public void Dispatch_survives_clock_ticks_but_an_impossible_deadline_offers_free_cancellation()
    {
        Pick("Story job");
        Pick("Accept");
        Pick("Stage 40");
        Pick("Dispatch");
        _now++;
        Assert.True(Session.Tick());
        Assert.Equal("Back", Build()!.PrimaryLabel);
        _now = Dock.Trip!.Deadline - 60;
        Assert.True(Session.Tick());
        Assert.Equal("Cancel job", Build()!.PrimaryLabel);
        Assert.Contains("Too late", Build()!.Body);
        Assert.False(Session.Dispatch(99, 0));
        Assert.False(Dock.Trip!.Dispatched);
        Confirm("Cancel job");
        Pick("Story job");
        Assert.Equal("Accept", Build()!.PrimaryLabel);
    }

    [Fact]
    public void Overdue_capacity_loss_keeps_the_load_and_points_to_a_bill_or_free_cancellation()
    {
        PurchaseOffer(false);
        Buy();
        Pick("Dock upgrades");
        Confirm("Storage");
        Pick("Ship upgrades");
        Confirm("Capacity");
        _now += 9 * 1440;
        Pick("Bulk job");
        Pick("Accept");
        Pick("Stage 120");
        _now += 1440;
        Assert.True(Session.Tick());
        Assert.Equal("Pay bill", Build()!.PrimaryLabel);
        Assert.Contains("80", Build()!.Body);
        Assert.Contains("120", Build()!.Body);
        Assert.False(Session.Dispatch(0, 0));
        Assert.NotNull(Find("Cancel job"));
        Confirm("Pay bill");
        Assert.Equal(120, Dock.Trip!.Staged);
        Confirm("Dispatch");
        Assert.True(Dock.Trip!.Dispatched);
    }

    [Fact]
    public void Paid_case_relief_shortens_the_hold_once_then_quiet_time_allows_departure()
    {
        PurchaseOffer(false);
        Buy();
        Sail(false);
        Pick("Collect");
        Pick("Specialties");
        Confirm("Influence");
        Pick("Side job");
        Pick("Accept");
        Pick("Stage 40");
        var current = Saved;
        var dock = current.Dock!;
        Assert.True(_store.TryCommit(current, current.Story, dock with
        {
            Version = dock.Version + 1,
            Pressure = dock.Pressure with { Score = 75 }
        }));
        Assert.Equal("Check hold", Build()!.PrimaryLabel);
        Assert.Contains("Quiet days remaining", Build()!.Body);
        Assert.Contains("$20,000", Find("Intervene").Body);
        Confirm("Intervene");
        Assert.Equal(575_000, _cash);
        Assert.Equal(1, Dock.Pressure.RecoveryDaysRemaining);
        _now += 1440;
        Assert.True(Session.Tick());
        Confirm("Dispatch");
        Assert.True(Dock.Trip!.Dispatched);
    }

    private readonly FederalAddress[] _sites =
    {
        new(new("dockswarehouse", "Docks Warehouse"), new(-76, -2, -60)),
        new(new("oc_fishwarehouse", "Syndicate Warehouse"), new(-58, -1, -76)),
        new(new("motelroom", "Motel Room"), new(12, 1, 34))
    };

    [Fact]
    public void Campbell_coverage_and_funded_hearings_change_only_future_dispatch_quotes()
    {
        var file = Release1ChiefRecord.Adopt(LocalPressureTier.Noticed, true) with
        {
            State = Release1ChiefState.DemandOpen, DemandRound = 1
        };
        Assert.Equal(5, OfficeWeb.LocalCost(file, LocalPressureTier.Noticed, 2));
        Assert.Equal(10, OfficeWeb.LocalCost(file, LocalPressureTier.Watched, 2));
        Assert.Equal(20, OfficeWeb.LocalCost(file, LocalPressureTier.Critical, 2));
        Assert.Equal(0, OfficeWeb.LocalCost(file with { ProtectedUntilDay = 3 }, LocalPressureTier.Critical, 2));
        Assert.Equal(0, OfficeWeb.LocalCost(null, null, 2));

        Assert.False(Session.Pay(this, Chapter4Payment.HearingFund));
        PurchaseOffer(false);
        Buy();
        int rate = 10;
        _menu.LocalCost = _ => rate;
        Pick("Side job");
        Pick("Accept");
        Pick("Stage 40");
        Assert.Contains("$22,500", Find("Dispatch").Body);
        Pick("Dispatch");
        var stale = Build()!;
        rate = 20;
        stale.SecondaryAction!();
        Assert.False(Dock.Trip!.Dispatched);
        var cash = _cash;
        var pressure = Dock.Pressure;
        _ambiguous = true;
        Assert.False(Session.Pay(this, Chapter4Payment.HearingFund));
        Assert.False(Dock.HearingFund);
        Assert.True(Session.Reconcile(this));
        Assert.True(Dock.HearingFund);
        Assert.False(Session.Pay(this, Chapter4Payment.HearingFund));
        Assert.Equal(cash - 50000, _cash);
        Assert.Equal(pressure, Dock.Pressure);
        _ambiguous = false;
        Assert.Contains("$21,250", Find("Dispatch").Body);
        Confirm("Dispatch");
        rate = 0;
        _now = Dock.Trip.Arrival;
        Assert.True(Session.Tick());
        Assert.Equal(21250, Dock.Uncollected);
        Pick("Collect");
        Assert.Equal(cash - 50000 + 21250, _cash);
    }

    [Theory]
    [InlineData(65, 70, 22500)]
    [InlineData(70, 75, 4500)]
    public void Influence_has_half_heat_and_the_preview_matches_the_saved_receipt(int start, int end, int pay)
    {
        RiskyTrip();
        var current = Saved;
        var dock = current.Dock!;
        var trip = dock.Trip!;
        Assert.True(_store.TryCommit(current, current.Story, dock with
        {
            Version = dock.Version + 1, Pressure = dock.Pressure with { Score = start },
            Trip = trip with { Stats = trip.Stats with { Influence = true } }
        }));
        var snapshot = Session;
        var preview = snapshot.Preview(Dock.Trip!, Chapter4Choice.Influence);
        Assert.Equal(pay, preview.Reward);
        Assert.Equal(end == 75, preview.Seized);
        Confirm("Influence");
        Assert.Equal(end, Dock.Pressure.Score);
        Assert.Equal(pay, Dock.Uncollected);
        Assert.Equal(end == 75, Dock.Inquiry != null);
        Assert.False(snapshot.Choose(Chapter4Choice.Influence));
        Assert.Equal(Saved, Chapter4SaveCodec.Decode(Chapter4SaveCodec.Encode(Saved).Json!, Saved.PlayerId).Envelope);
    }

    [Fact]
    public void Compensation_reconciles_two_hires_once_without_reversing_the_loss()
    {
        RiskyTrip();
        Confirm("Wait");
        var before = _cash;
        var id = Dock.Inquiry!.Shipment;
        foreach (var code in new[] { "oc_fishwarehouse", "dockswarehouse" })
        {
            Assert.True(Session.FileRaid(id, code, new("Pat", true, new(Guid.NewGuid()))));
            Assert.True(Session.Answer(id, code, FederalAnswer.Alone));
        }
        Assert.Equal(24000, Dock.Inquiry!.SupportCost);
        var stale = Session;
        _ambiguous = true;
        Assert.False(stale.Pay(this, Chapter4Payment.CrewSupport));
        Assert.False(stale.Pay(this, Chapter4Payment.CrewSupport));
        Assert.True(Session.Reconcile(this));
        Assert.False(Session.Reconcile(this));
        Assert.False(Session.Pay(this, Chapter4Payment.CrewSupport));
        Assert.Equal(before - 24000, _cash);
        Assert.Equal(0, Dock.Inquiry!.SupportCost);
        Assert.Equal(5000, Dock.Uncollected);
        Assert.Equal(20000, Dock.Inquiry.Cash);
        Assert.True(Dock.Inquiry.First!.Report!.Interview!.Supported);
        Assert.Equal(0, Dock.Inquiry.Second!.Report!.Interview!.Trust);
    }

    [Theory]
    [InlineData("signed", 2)]
    [InlineData("missed", 4)]
    [InlineData("unsigned", 4)]
    [InlineData("alone", 3)]
    public void Next_review_uses_previous_response_and_accepts_answers_through_its_last_day(string response, int days)
    {
        RiskyTrip();
        Confirm("Wait");
        var prior = Dock.Inquiry!;
        var first = prior.First!;
        var second = prior.Second!;
        var opened = prior.Opened;
        if (response != "missed")
        {
            prior = prior.Visit(second.Code, opened)
                .Record(first.Code, opened, new("Pat", true, new(Guid.NewGuid())))
                .Answer(first.Code, opened, response == "alone" ? FederalAnswer.Alone : FederalAnswer.Backed);
            if (response == "signed")
                prior = prior.Answer(first.Code, opened + 1, FederalAnswer.Signed);
        }

        var day = opened + 8;
        var file = FederalInquiry.Issue(Dock.Trip! with { Id = prior.Shipment + 1 }, day, new[] { first, second }, prior);
        Assert.Equal(1, file.PreviousCases);
        Assert.Equal(day + days, file.ReleaseDay);
        var last = day + days - 1;
        var pending = file.Record(first.Code, last, new("Kim", true, new(Guid.NewGuid())));
        var signed = pending.Answer(first.Code, last, FederalAnswer.Backed)
            .Answer(first.Code, last + 1, FederalAnswer.Signed);
        var answer = signed.First!.Report!.Interview!;
        Assert.Equal(FederalAnswer.Signed, answer.Answer);
        Assert.True(answer.ValidFor(true, day, last + 1, signed.ReleaseDay));
        Assert.Equal(pending, pending.Answer(first.Code, last + 1, FederalAnswer.Alone));
    }

    private void RiskyTrip()
    {
        PurchaseOffer(false);
        Buy();
        _menu.Properties = () => _sites;
        var current = Saved;
        var dock = current.Dock!;
        Assert.True(_store.TryCommit(current, current.Story, dock with
        {
            Version = dock.Version + 1,
            Pressure = dock.Pressure with { Score = 65 }
        }));
        _roll = 0;
        Sail(false);
        Assert.True(Session.AtRisk);
    }

    [Fact]
    public void Case_is_quoted_once_collected_net_and_releases_the_right_shifts_one_door_at_a_time()
    {
        RiskyTrip();
        var person = _roster.Handler with { PropertyCode = "dockswarehouse" };
        _roster.Snapshot = new[] { person, _roster.Cleaner };
        Assert.True(Session.StartShift(1, person.Id, _roster));
        Assert.True(Session.Assign(1, Chapter4Role.Loader));
        var cash = _cash;
        var before = Session;
        Assert.Contains("Net payment  $5,000", Find("Wait").Body);
        Assert.Contains("Seized  $10,000", Find("Partial").Body);
        Confirm("Wait");
        Assert.False(before.Choose(Chapter4Choice.Wait));
        var file = Dock.Inquiry!;
        Assert.Equal(75, Dock.Pressure.Score);
        Assert.Equal(cash, _cash);
        Assert.Equal(20000, file.Cash);
        Assert.Equal(5000, Dock.Uncollected);
        Assert.Contains("Syndicate Warehouse", Find("Case file").Body);
        Assert.True(Session.SyncStaff(_roster.Employees()));
        Assert.False(Dock.Accounts.LoaderReady);
        Assert.True(Session.Roster(_roster)[1].Available);
        Pick("Collect");
        Assert.False(Session.Pay(this, Chapter4Payment.Reward));
        Assert.Equal(cash + 5000, _cash);
        Assert.Null(Dock.NextPier);
        Assert.False(Session.Pay(this, Chapter4Payment.Construction));
        Assert.False(Session.CheckIn("motelroom"));
        Assert.Equal(_sites[1].Door, Chapter4Reminder.For(Saved, _now, true, () => _sites)!.Entry.Marker);
        Assert.True(Session.CheckIn("oc_fishwarehouse"));
        Assert.False(Session.CheckIn("oc_fishwarehouse"));
        Assert.Equal(_sites[0].Door, Chapter4Reminder.For(Saved, _now, true, () => _sites)!.Entry.Marker);
        Assert.False(Dock.Accounts.LoaderReady);
        Assert.True(Session.CheckIn("dockswarehouse"));
        Assert.Contains("HQ", Chapter4Reminder.For(Saved, _now, true)!.Entry.Text);
        Assert.True(Session.SyncStaff(_roster.Employees()));
        Assert.True(Dock.Accounts.LoaderReady);
        Assert.True(Dock.Pressure.CaseActive);
        Assert.False(Dock.ReviewsOpen);
        Assert.Null(Dock.NextPier);
        Assert.True(Session.Pay(this, Chapter4Payment.ReleaseShip));
        Assert.Equal(cash + 5000 - 150000, _cash);
        Assert.False(Session.Pay(this, Chapter4Payment.ReleaseShip));
        Assert.True(Dock.Pressure.CaseActive);
        Assert.NotNull(Dock.NextPier);
    }

    [Fact]
    public void Impound_preserves_prior_half_seizure_and_recovers_one_ambiguous_release()
    {
        RiskyTrip();
        Confirm("Wait");
        var dock = Dock;
        var old = Saved with
        {
            Dock = dock with
            {
                Trip = dock.Trip! with { MajorSeizure = false },
                Uncollected = 12500,
                Inquiry = dock.Inquiry! with { Impound = FederalImpound.Legacy, Cash = 12500, Order = null }
            }
        };
        var encoded = Chapter4SaveCodec.Encode(old).Json!;
        Assert.DoesNotContain("Impound", encoded);
        Assert.Equal(old, Chapter4SaveCodec.Decode(encoded, old.PlayerId).Envelope);
        Assert.False(old.Dock!.Impounded);
        Pick("Collect");
        Assert.True(Session.CheckIn("oc_fishwarehouse"));
        Assert.True(Session.CheckIn("dockswarehouse"));
        Assert.Contains("$150,000", Find("Impound").Body);
        _cash = 149999;
        int calls = _walletCalls;
        Assert.False(Session.Pay(this, Chapter4Payment.ReleaseShip));
        Assert.True(Dock.Impounded);
        Assert.Equal(calls, _walletCalls);
        _cash = 200000;
        _ambiguous = true;
        Assert.False(Session.Pay(this, Chapter4Payment.ReleaseShip));
        Assert.True(Dock.Impounded);
        Assert.Equal(50000, _cash);
        Assert.Equal(Saved, Chapter4SaveCodec.Decode(Chapter4SaveCodec.Encode(Saved).Json!, Saved.PlayerId).Envelope);
        Assert.False(Session.Pay(this, Chapter4Payment.ReleaseShip));
        Assert.True(Session.Reconcile(this));
        Assert.False(Session.Reconcile(this));
        Assert.False(Dock.Impounded);
        Assert.Equal(calls + 1, _walletCalls);
        Assert.Equal(75, Dock.Pressure.Score);
    }

    [Fact]
    public void Legacy_case_keeps_its_reward_and_invalid_receipts_cannot_overwrite_a_save()
    {
        RiskyTrip();
        Confirm("Wait");
        var saved = Saved;
        var dock = saved.Dock!;
        var file = dock.Inquiry!;
        var json = Chapter4SaveCodec.Encode(saved).Json!;
        Assert.Equal(saved, Chapter4SaveCodec.Decode(json, saved.PlayerId).Envelope);
        void Reject(Chapter4Dock bad)
        {
            var edited = Chapter4SaveCodec.Encode(saved with { Dock = bad }).Json!;
            Assert.False(Chapter4SaveCodec.Decode(edited, saved.PlayerId).Ok);
        }
        Reject(dock with { Uncollected = 25000 });
        Reject(dock with { Inquiry = null });
        Reject(dock with { Inquiry = file with { Second = file.First } });
        Reject(dock with { Inquiry = file with { Opened = file.Opened + 1 } });
        Reject(dock with { Inquiry = file with { Shipment = file.Shipment - 1 } });
        Reject(dock with { Inquiry = file with { Cash = file.Cash + 1 } });
        Reject(dock with { Inquiry = file with { Second = new("rv", "RV") } });
        var legacy = dock with { Trip = dock.Trip! with { Seized = false, MajorSeizure = false }, Uncollected = 25000, Inquiry = null };
        var old = Chapter4SaveCodec.Encode(saved with { Dock = legacy }).Json!;
        Assert.DoesNotContain("Seized", old);
        Assert.DoesNotContain("Inquiry", old);
        Assert.Equal(legacy, Chapter4SaveCodec.Decode(old, saved.PlayerId).Envelope!.Dock);
        Assert.Equal(25000, legacy.Advance(_now + 1440 * 5).Uncollected);
    }

    [Fact]
    public void Property_review_can_outlast_hold_and_expires_for_free_even_if_the_site_disappears()
    {
        RiskyTrip();
        Confirm("Wait");
        Pick("Collect");
        var hold = Dock.Inquiry!;
        var money = _cash;
        Assert.True(Dock.ReviewsOpen);
        Assert.Null(Chapter4Reminder.For(Saved, _now, true, () => Array.Empty<FederalAddress>())!.Entry.Marker);
        _now += 2 * 1440;
        Assert.True(Session.Tick());
        Assert.False(Dock.Pressure.CaseActive);
        Assert.Equal("Property review", OfficeWeb.Federal(Saved).Heading);
        Assert.True(Dock.ReviewsOpen);
        Assert.False(Session.Offer(Chapter4Contract.Commission, 40, false));
        Assert.False(Session.Pay(this, Chapter4Payment.ReleaseShip));
        _now += 1440;
        Assert.True(Session.Tick());
        Assert.False(Dock.ReviewsOpen);
        Assert.False(Session.CheckIn("oc_fishwarehouse"));
        Assert.Equal(hold, Dock.Inquiry);
        Assert.Equal(money, _cash);
        Assert.Contains("$250,000", Chapter4Reminder.For(Saved, _now, true)!.Entry.Text);
        Assert.Null(Dock.NextPier);
        _now += 4 * 1440;
        Assert.True(Session.Tick());
        Assert.Null(Chapter4Reminder.For(Saved, _now, true));
        Assert.False(Dock.Impounded);
        Assert.True(Session.Offer(Chapter4Contract.Commission, 40, false));
        Assert.True(Session.Cancel());
        Assert.Null(Dock.NextPier);
        Assert.True(Dock.Accounts.AmountDue > 0);
        Confirm("Pay bill");
        Assert.NotNull(Dock.NextPier);
    }

    [Fact]
    public void Multiple_cases_rotate_secondary_sites_and_never_use_an_ambiguous_or_mobile_address()
    {
        RiskyTrip();
        Confirm("Wait");
        var first = Dock.Inquiry!;
        var sites = _sites.Select(a => a.Notice).ToArray();
        var second = FederalInquiry.Issue(Dock.Trip!, Dock.Day, sites.Reverse(), first);
        Assert.Equal(first.First, second.First);
        Assert.Equal("motelroom", second.Second!.Code);
        var single = FederalInquiry.Issue(Dock.Trip!, Dock.Day,
            new[] { sites[0], sites[0], sites[1], new("rv", "RV"), new("a", "<oops>") }, first);
        Assert.Equal(sites[1], single.First);
        Assert.Null(single.Second);
        var none = FederalInquiry.Issue(Dock.Trip!, Dock.Day, Array.Empty<FederalNotice>(), first);
        Assert.False(none.Open(Dock.Day));
        Assert.Equal(first.Cash, none.Cash);
        var site = new Chapter4Site(new(-29, -4, 170), new(-33.514f, -4, 171.593f), _sites[0].Door);
        Assert.True(site.AtNotice(first.Second, _sites));
        Assert.False(site.AtNotice(first.Second, _sites.Concat(_sites).ToArray()));
        Assert.False(site.AtNotice(first.Second, _sites.Skip(1).ToArray()));
        Assert.False(site.AtNotice(first.First, _sites));
    }

    [Theory]
    [InlineData(1, true, 0, 1)]
    [InlineData(3, true, 1, 2)]
    [InlineData(40, false, 32, 8)]
    [InlineData(40, true, 16, 24)]
    [InlineData(480, false, 384, 96)]
    public void Inbound_seizure_uses_departure_stats_and_never_duplicates_a_claim(int quantity, bool protectedTrip,
        int loss, int incoming)
    {
        RiskyTrip();
        var saved = Saved;
        var dock = saved.Dock!;
        var trip = dock.Trip!;
        var stats = trip.Stats with { Storage = 480, Capacity = 480, Concealment = protectedTrip };
        Assert.True(_store.TryCommit(saved, saved.Story, dock with
        {
            Version = dock.Version + 1,
            Trip = trip with { Kind = Chapter4Contract.Import, Stats = stats, Quantity = quantity, Staged = quantity }
        }));
        var cash = _cash;
        Assert.True(Session.Choose(Chapter4Choice.Wait, () => _sites));
        Assert.Equal(loss, Dock.Inquiry!.Units);
        Assert.Equal(0, Dock.Uncollected);
        Assert.Equal(incoming, Dock.Trip!.ClaimUnits);
        Assert.Equal(cash, _cash);
        if (incoming > Dock.StorageLimit)
        {
            Assert.False(Session.MoveFreight(Chapter4Transfer.Claim, incoming));
            Assert.Equal(incoming, Dock.Trip!.ClaimUnits);
            return;
        }
        Pick("Claim freight");
        Assert.Equal(incoming, Dock.Freight);
        Assert.False(Session.MoveFreight(Chapter4Transfer.Claim, incoming));
        Assert.Equal(loss, Dock.Inquiry!.Units);
    }

    [Fact]
    public void Largest_specialist_seizure_with_loyal_staff_settles_and_survives_reload()
    {
        RiskyTrip();
        var saved = Saved;
        var dock = saved.Dock!;
        var trip = dock.Trip!;
        int size = Chapter4PierPlan.For(6).Units;
        var stats = trip.Stats with { Storage = size, Capacity = size, Deception = true };
        Assert.True(_store.TryCommit(saved, saved.Story, dock with
        {
            Version = dock.Version + 1,
            Trip = trip with { Kind = Chapter4Contract.Specialist, Stats = stats, Quantity = size, Staged = size, CrewRate = 10 }
        }));
        var full = Chapter4Contracts.Quote(Chapter4Contract.Specialist, size) * 110 / 100;
        Assert.True(Session.Choose(Chapter4Choice.Deception, () => _sites));
        Assert.True(Dock.Inquiry!.Cash > 200_000);
        Assert.Equal(full * 4 / 5, Dock.Inquiry.Cash);
        Assert.Equal(full, Dock.Inquiry.Cash + Dock.Uncollected);
        Assert.Equal(Saved, Chapter4SaveCodec.Decode(Chapter4SaveCodec.Encode(Saved).Json!, Saved.PlayerId).Envelope);
    }

    [Fact]
    public void Repeat_warrant_keeps_the_deed_after_expiry_and_reconciles_a_single_buyback()
    {
        RiskyTrip();
        Confirm("Wait");
        Pick("Collect");
        var first = Dock.Inquiry!;
        Assert.Equal(0, first.Order!.Rate);
        var served = first.Order with { Served = true };
        Assert.True(Session.UpdateOrder(first.Shipment, first.Order, served));
        Assert.False(Session.UpdateOrder(first.Shipment, first.Order, served));
        Assert.False(Session.UpdateOrder(first.Shipment, served, first.Order));
        _now += 7 * 1440;
        Assert.True(Session.Tick());
        for (int i = 0; i < 6 && !Dock.Pressure.CaseActive; ++i)
        {
            if (Dock.Accounts.AmountDue > 0) Confirm("Pay bill");
            Sail(false);
            Confirm("Wait");
            Pick("Collect");
        }
        var file = Dock.Inquiry!;
        var order = file.Order!;
        Assert.Equal(15, order.Rate);
        Assert.Equal("motelroom", order.Title!.Site.Code);
        var reserved = order with { Levy = LevyState.Reserved, Balance = 1_000_000,
            Employee = new(_roster.Handler.Id, "Jack"), Dealer = new(Guid.NewGuid(), "Jill") };
        Assert.True(Session.UpdateOrder(file.Shipment, order, reserved));
        Assert.False(Session.UpdateOrder(file.Shipment, order, reserved));
        Assert.Equal(150000, reserved.Amount);
        Assert.Contains("Federal custody", Session.Roster(_roster).First().Hold);
        Assert.Equal(Saved, Chapter4SaveCodec.Decode(Chapter4SaveCodec.Encode(Saved).Json!, Saved.PlayerId).Envelope);
        var applied = reserved with { Levy = LevyState.Applied };
        Assert.True(Session.UpdateOrder(file.Shipment, reserved, applied));
        Assert.False(Session.UpdateOrder(file.Shipment, reserved, applied));
        Assert.False(Session.UpdateOrder(file.Shipment, applied, order));
        Assert.False(Session.UpdateOrder(file.Shipment, applied, applied with { Title = null }));
        _now += 11 * 1440;
        Assert.True(Session.Tick());
        Assert.Null(Session.Roster(_roster).First().Hold);
        Assert.False(Dock.Impounded);
        Assert.Equal(order.Title, FederalOrder.Issue(Dock.Inquiry, first.First, first.Second).Title);
        _cash = 349999;
        Assert.False(Session.Pay(this, Chapter4Payment.BuyBack));
        _cash = 400000;
        _ambiguous = true;
        var calls = _walletCalls;
        Assert.False(Session.Pay(this, Chapter4Payment.BuyBack));
        Assert.NotNull(Dock.Inquiry!.Order!.Title);
        Assert.True(Session.Reconcile(this));
        Assert.Null(Dock.Inquiry!.Order!.Title);
        Assert.Equal(50000, _cash);
        Assert.False(Session.Pay(this, Chapter4Payment.BuyBack));
        Assert.Equal(calls + 1, _walletCalls);
        var max = FederalOrder.Issue(Dock.Inquiry, first.First, first.Second);
        Assert.True(max.Lethal);
        Assert.Equal(600000, max.Title!.Price);
        Assert.Equal(300000, (max with { Balance = 1_000_000 }).Amount);
    }

    [Fact]
    public void Consecutive_owner_incidents_reach_two_real_cases_with_no_pressure_edits()
    {
        PurchaseOffer(false);
        Buy();
        _menu.Properties = () => _sites;
        _roll = 0;
        var start = Dock.Pressure.Score;
        Assert.Equal(25, start);
        foreach (var secondary in new[] { "dockswarehouse", "motelroom" })
        {
            var trips = 0;
            while (!Dock.Pressure.CaseActive && trips++ < 6)
            {
                var score = Dock.Pressure.Score;
                Sail(false);
                Confirm("Wait");
                Assert.Equal(score + 10, Dock.Pressure.Score);
                Assert.Equal(Dock.Pressure.CaseActive ? 5000 : 25000, Dock.Uncollected);
                Pick("Collect");
            }
            Assert.True(Dock.Pressure.CaseActive);
            Assert.Equal(secondary, Dock.Inquiry!.Second!.Code);
            Assert.Equal(Dock.Trip!.Id, Dock.Inquiry.Shipment);
            _now += 2 * 1440;
            Assert.True(Session.Tick());
            Assert.False(Dock.Pressure.CaseActive);
            Assert.Equal(45, Dock.Pressure.Score);
            Assert.Equal(secondary == "dockswarehouse" ? 7L : 10L, Dock.Inquiry.ShipReleaseDay - Dock.Inquiry.Opened);
            Assert.True(Session.CheckIn("oc_fishwarehouse"));
            Assert.True(Session.CheckIn(secondary));
            Assert.Equal(secondary == "dockswarehouse" ? 150000 : 300000, Dock.Inquiry.ReleaseFee);
            Assert.True(Session.Pay(this, Chapter4Payment.ReleaseShip));
        }
    }

    [Fact]
    public void Influence_or_missed_deadline_never_seizes_unearned_proceeds_or_returned_stock()
    {
        RiskyTrip();
        var trip = Dock.Trip!;
        var influence = trip with { Stats = trip.Stats with { Influence = true } };
        var safe = Session.Preview(influence, Chapter4Choice.Influence);
        Assert.False(safe.Seized);
        Assert.False(safe.Adverse);
        Assert.Equal(22500, safe.Reward);
        var specialist = trip with { Kind = Chapter4Contract.Specialist };
        var missed = Session.Preview(specialist, Chapter4Choice.Wait);
        Assert.True(missed.Adverse);
        Assert.False(missed.Succeeded);
        Assert.False(missed.Seized);
        Assert.Equal(0, missed.Reward);
        Assert.Equal(trip.Quantity, missed.ClaimUnits);
        Assert.Equal(0, missed.SeizedUnits);
    }

    [Fact]
    public void Agency_mail_follows_the_file_and_does_not_disclose_Campbell_before_contact()
    {
        var id = Release1LogicalCorrelation.Create("owner", Release1MissionCatalog.IntroScopeKey,
            0, Release1TransitionKind.IntroAccepted, "test-intro-receipt").Value;
        var records = new OfficeRecords(Release1StoryState.CreateAccepted("owner", id), Chapter4StoryTests.Warehouse());
        OfficeJournal Desk(bool family = true) => OfficeJournal.Read(records, Saved, _now, family, null);
        Assert.DoesNotContain(Desk().Mail, entry => entry.Title == "The address book");
        RiskyTrip();
        Assert.Equal("The address book", Desk().Mail[0].Title);
        Assert.DoesNotContain("Campbell", Desk().Mail[0].Body);
        Confirm("Wait");
        Assert.Equal(Desk().Jobs[0], Desk(false).Jobs[0]);
        Assert.Equal(OfficeJournal.CaseTag, Desk().Jobs[0].Tag);
        Assert.Contains("Docks Warehouse", Desk().Jobs[0].Body);
        Assert.Contains("Vince", Desk().Mail[0].Body);
        Assert.True(Session.CheckIn("dockswarehouse"));
        Assert.Contains("Visited   /   Docks Warehouse", Desk().Jobs[0].Body);
        _now += 1440 * 3;
        Assert.True(Session.Tick());
        Assert.Equal("After the review", Desk().Mail[0].Title);
        Assert.Contains("closed", Desk().Jobs[0].Body);
        Assert.Equal(5000, Dock.Uncollected);
        Pick("Collect");
        Assert.False(Session.Pay(this, Chapter4Payment.Reward));
    }

    [Fact]
    public void Raid_reports_belong_to_one_held_address_and_never_repeat_a_seizure()
    {
        RiskyTrip();
        Confirm("Wait");
        var before = Saved;
        var file = Dock.Inquiry!;
        var receipt = new FederalRaidReport("Ashley");
        Assert.False(Session.FileRaid(file.Shipment - 1, "dockswarehouse", receipt));
        Assert.False(Session.FileRaid(file.Shipment, "motelroom", receipt));
        Assert.False(Session.FileRaid(file.Shipment, "dockswarehouse", new("<invalid>")));
        Assert.Equal(before, Saved);
        var stale = Session;
        Assert.True(Session.FileRaid(file.Shipment, "dockswarehouse", receipt));
        Assert.False(stale.FileRaid(file.Shipment, "oc_fishwarehouse", receipt));
        Assert.False(Session.FileRaid(file.Shipment, "dockswarehouse", new("Other")));
        var reload = Chapter4SaveCodec.Decode(Chapter4SaveCodec.Encode(Saved).Json!, Saved.PlayerId);
        Assert.Equal(Saved, reload.Envelope);
        Assert.Equal(receipt, reload.Envelope!.Dock!.Inquiry!.Second!.Report);
        Assert.True(Dock.ReviewsOpen);
        Assert.Equal(before.Dock!.Pressure, Dock.Pressure);
        Assert.Equal(before.Dock.Uncollected, Dock.Uncollected);
        Assert.Equal(before.Dock.Trip, Dock.Trip);
        Assert.True(Session.CheckIn("dockswarehouse"));
        Assert.False(Session.FileRaid(file.Shipment, "dockswarehouse", receipt));
        Assert.True(Session.FileRaid(file.Shipment, "oc_fishwarehouse", new(null)));
        Assert.Null(Dock.Inquiry!.First!.Report!.Witness);
        Assert.True(Session.CheckIn("oc_fishwarehouse"));
        Assert.False(Dock.ReviewsOpen);
        Assert.Equal(5000, Dock.Uncollected);
    }

    [Fact]
    public void Only_a_nearby_verified_door_can_receive_agents()
    {
        RiskyTrip();
        Confirm("Wait");
        var file = Dock.Inquiry!;
        var here = _sites[0].Door;
        Assert.Null(FederalRaidSite.Nearby(file, _sites, new(0, 0, 0)));
        Assert.Null(FederalRaidSite.Nearby(file, _sites, new(here.X, here.Y + 5, here.Z)));
        Assert.Null(FederalRaidSite.Nearby(file, _sites.Skip(1).ToArray(), here));
        Assert.Null(FederalRaidSite.Nearby(file, _sites.Concat(_sites).ToArray(), here));
        var adjacent = new[] { _sites[1] with { Door = new(here.X + 8, here.Y, here.Z) }, _sites[0] };
        Assert.Equal(file.Second, FederalRaidSite.Nearby(file, adjacent, here)!.Notice);
        Assert.Equal(file.First, FederalRaidSite.Nearby(file, adjacent, adjacent[0].Door)!.Notice);
        Assert.Null(FederalRaidSite.Nearby(file.Visit("dockswarehouse", Dock.Day), _sites, here));
    }

    [Fact]
    public void Both_offices_show_only_the_observed_raid_and_late_actors_cannot_file()
    {
        var id = Release1LogicalCorrelation.Create("owner", Release1MissionCatalog.IntroScopeKey,
            0, Release1TransitionKind.IntroAccepted, "test-intro-receipt").Value;
        var records = new OfficeRecords(Release1StoryState.CreateAccepted("owner", id), Chapter4StoryTests.Warehouse());
        OfficeJournal Desk(bool family) => OfficeJournal.Read(records, Saved, _now, family, null);

        RiskyTrip();
        Confirm("Wait");
        var file = Dock.Inquiry!;
        var legacy = Chapter4SaveCodec.Encode(Saved).Json!;
        Assert.DoesNotContain("Report", legacy);
        Assert.Equal(Saved, Chapter4SaveCodec.Decode(legacy, Saved.PlayerId).Envelope);
        Assert.True(Session.FileRaid(file.Shipment, "dockswarehouse", new("Ashley", true)));
        var saved = Chapter4SaveCodec.Encode(Saved).Json!;
        Assert.Equal(Saved, Chapter4SaveCodec.Decode(saved, Saved.PlayerId).Envelope);
        foreach (bool family in new[] { true, false })
        {
            var raid = Assert.Single(Desk(family).Jobs.Where(j => j.Tag == "RAID REPORT"));
            Assert.Equal("Docks Warehouse", raid.Title);
            Assert.Contains("storage area", raid.Body);
            Assert.Contains("Ashley", raid.Body);
            Assert.Equal(OfficeJournal.CaseTag, Desk(family).Jobs[0].Tag);
        }

        _now += 1440 * 3;
        Assert.True(Session.Tick());
        Assert.False(Session.FileRaid(file.Shipment, "oc_fishwarehouse", new(null)));
        Assert.Null(Dock.Inquiry!.First!.Report);
        Assert.True(Dock.Inquiry.Second!.Report!.StorageInspected);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Federal_answers_bind_one_hire_and_survive_sidecar_round_trip(bool support)
    {
        RiskyTrip();
        var hire = _roster.Handler with { PropertyCode = "dockswarehouse" };
        _roster.Snapshot = new[] { hire, hire with { Id = Guid.NewGuid() } };
        Assert.True(Session.StartShift(1, hire.Id, _roster));
        Assert.True(Session.Assign(1, Chapter4Role.Loader));
        Confirm("Wait");
        var file = Dock.Inquiry!;
        string code = hire.PropertyCode!;
        var report = new FederalRaidReport("Jack", true, new(hire.Id));
        Assert.False(Session.FileRaid(file.Shipment, code, report with { Interview = new(Guid.Empty) }));
        Assert.True(Session.FileRaid(file.Shipment, code, report));
        Assert.True(Session.SyncStaff(_roster.Employees()));
        Assert.False(Session.CheckIn(code));
        Assert.False(Session.Answer(file.Shipment, code, FederalAnswer.Signed));
        Assert.False(Session.Answer(file.Shipment - 1, code, FederalAnswer.Alone));
        var stale = Session;
        var answer = support ? FederalAnswer.Backed : FederalAnswer.Alone;
        Assert.True(Session.Answer(file.Shipment, code, answer));
        Assert.False(stale.Answer(file.Shipment, code, answer));
        Assert.False(Session.Answer(file.Shipment, code, answer));
        Assert.True(Session.CheckIn("oc_fishwarehouse"));
        Assert.Equal(support, Session.SyncStaff(_roster.Employees()));
        Assert.Equal(support, Dock.Accounts.LoaderReady);
        Assert.Equal(support, Session.Roster(_roster)[0].Available);
        Assert.True(Session.Roster(_roster)[1].Available);
        Assert.Equal(support ? 1 : -1, Dock.Inquiry!.Loyalty!.Find(hire.Id)!.Score);
        Assert.Equal(Saved, Chapter4SaveCodec.Decode(Chapter4SaveCodec.Encode(Saved).Json!, Saved.PlayerId).Envelope);
        Assert.Equal(5000, Dock.Uncollected);
        Assert.Equal(75, Dock.Pressure.Score);
        Assert.False(Session.Answer(file.Shipment, code, FederalAnswer.Signed));
        _now += 1440;
        Assert.True(Session.Tick());
        Assert.Equal(support, Dock.ReviewsOpen);
        Assert.Equal(support, Session.Answer(file.Shipment, code, FederalAnswer.Signed));
        Assert.False(Session.Answer(file.Shipment, code, FederalAnswer.Signed));
        Assert.False(Dock.ReviewsOpen);
        _now += 1440;
        Assert.True(Session.Tick());
        Session.SyncStaff(_roster.Employees());
        Assert.True(Dock.Accounts.LoaderReady);
        Assert.Equal(5000, Dock.Uncollected);
    }

    [Fact]
    public void Follow_up_outlasts_ship_and_expires_without_extending_original_crew_holds()
    {
        RiskyTrip();
        Confirm("Wait");
        var file = Dock.Inquiry!;
        var id = _roster.Handler.Id;
        const string site = "dockswarehouse";
        Assert.True(Session.FileRaid(file.Shipment, site, new("Jack", false, new(id))));
        Assert.True(Session.Answer(file.Shipment, site, FederalAnswer.Backed));
        Pick("Collect");
        _now += 3 * 1440;
        Assert.True(Session.Tick());
        var later = Dock.Inquiry!;
        Assert.False(Dock.Pressure.CaseActive);
        Assert.Null(later.Next(Dock.Day));
        Assert.Equal(later.Second, later.FollowUp(Dock.Day));
        Assert.False(later.Holds("oc_fishwarehouse", Dock.Day));
        Assert.True(Dock.ReviewsOpen);
        Assert.Null(Dock.NextPier);
        Assert.Equal(_sites[0].Door, Chapter4Reminder.For(Saved, _now, true, () => _sites)!.Entry.Marker);
        Assert.Contains("Federal follow-up", OfficeWeb.Federal(Saved).Heading);
        _now += 1440;
        Assert.True(Session.Tick());
        Assert.False(Dock.ReviewsOpen);
        Assert.False(Session.Answer(file.Shipment, site, FederalAnswer.Signed));
        Assert.Contains("$250,000", Chapter4Reminder.For(Saved, _now, true)!.Entry.Text);
        Assert.Equal(1, Dock.Inquiry!.Loyalty!.Find(id)!.Score);
    }

    [Fact]
    public void Federal_page_uses_elapsed_minutes_before_the_next_persisted_score_change()
    {
        PurchaseOffer(false);
        Buy();
        var snapshot = Saved;
        Assert.Equal(25, Dock.Pressure.Score);
        _now += 1410;
        Assert.False(Session.PressureChanged);
        Assert.Contains("1h of idle time", OfficeWeb.Federal(snapshot, _now).Alternative);
        Assert.Equal(snapshot, Saved);
        _now += 30;
        Assert.True(Session.PressureChanged);
        Assert.True(Session.Tick());
        Assert.Equal(20, Dock.Pressure.Score);
        Assert.False(Session.PressureChanged);
        Assert.Contains("24h of idle time", OfficeWeb.Federal(Saved, _now).Alternative);
    }

    [Fact]
    public void Both_staff_absences_fit_the_case_card_even_with_a_long_employer_and_an_open_review()
    {
        var a = new FederalNotice("one", new string('A', 48));
        var b = new FederalNotice("two", new string('B', 48));
        var file = new FederalInquiry(6, 54, 10000, 0, a, b);
        foreach (var code in new[] { "one", "two" })
        {
            file = file.Record(code, 54, new(new string('C', 32), true, new(Guid.NewGuid())))
                .Answer(code, 54, FederalAnswer.Alone);
            var body = OfficeJournal.CaseReport(file, 54);
            Assert.Contains("off until day 56", body);
            Assert.InRange(body.Split('\n').Length, 1, 6);
            Assert.All(body.Split('\n'), line => Assert.InRange(line.Length, 1, 52));
        }
        Assert.Equal(2, OfficeJournal.CaseReport(file, 54).Split("off until day 56").Length - 1);
    }

    [Fact]
    public void One_loader_builds_trust_loses_it_and_returns_across_six_cases_and_ordinary_paydays()
    {
        PurchaseOffer(false);
        Buy();
        _menu.Properties = () => _sites.Take(2).ToArray();
        _roll = 0;
        const string site = "dockswarehouse";
        var hire = _roster.Handler with { PropertyCode = site };
        _roster.Snapshot = new[] { hire };
        Assert.True(Session.StartShift(1, hire.Id, _roster));
        Assert.True(Session.Assign(1, Chapter4Role.Loader));
        var began = Dock.Day;
        int jobs = 0;
        int lastTrust = 0;
        _cash = 9_000_000;
        foreach (int expected in new[] { 1, 2, 1, 0, -1, -2 })
        {
            for (int i = 0; i < 5 && !Dock.Pressure.CaseActive; ++i)
            {
                if (Dock.Accounts.AmountDue > 0) Confirm("Pay bill");
                Sail(false);
                Confirm("Wait");
                var before = _cash;
                Pick("Collect");
                int quote = 25000 + 1250 * lastTrust;
                Assert.Equal(before + (Dock.Pressure.CaseActive ? quote / 5 : quote), _cash);
                ++jobs;
            }
            Assert.True(Dock.Pressure.CaseActive);
            long id = Dock.Inquiry!.Shipment;
            Assert.True(Session.SyncStaff(_roster.Employees()));
            Assert.True(Session.FileRaid(id, site, new("Jack", true, new(hire.Id))));
            Assert.True(Session.Answer(id, site, jobs <= 8 ? FederalAnswer.Backed : FederalAnswer.Alone));
            Assert.True(Session.CheckIn("oc_fishwarehouse"));
            if (jobs > 5)
            {
                Assert.False(Session.SyncStaff(_roster.Employees()));
                Assert.False(Dock.Accounts.LoaderReady);
                Assert.True(Session.Pay(this, Chapter4Payment.BuyBack));
                Assert.False(Session.Pay(this, Chapter4Payment.BuyBack));
                if (jobs > 8) Assert.Equal(100, Dock.Pressure.Score);
            }
            Assert.Equal(expected >= 0, Session.SyncStaff(_roster.Employees()));
            var q = Dock.Inquiry!.Second!.Report!.Interview!;
            Assert.Equal(expected, q.Trust);
            lastTrust = expected;
            Assert.Equal(expected >= 0, Dock.Accounts.LoaderReady);
            Assert.Equal(Saved, Chapter4SaveCodec.Decode(Chapter4SaveCodec.Encode(Saved).Json!, Saved.PlayerId).Envelope);
            if (q.Answer == FederalAnswer.Backed)
                Assert.Equal((long)Dock.Day + (expected == 2 ? 3 : 4), q.Deadline);
            _now += 2 * 1440;
            Assert.True(Session.Tick());
            Session.SyncStaff(_roster.Employees());
            Assert.Equal(expected != -2, Dock.Accounts.LoaderReady);
            if (q.Answer == FederalAnswer.Backed) Assert.True(Session.Answer(id, site, FederalAnswer.Signed));
            Assert.False(Dock.ReviewsOpen);
            Assert.True(Session.Pay(this, Chapter4Payment.ReleaseShip));
        }
        _now += 1440;
        Assert.True(Session.Tick());
        Assert.True(Session.SyncStaff(_roster.Employees()));
        Assert.True(Dock.Accounts.LoaderReady);
        Assert.Equal(20, jobs);
        Assert.True(Dock.Day - began >= 35);
    }

    [Fact]
    public void Repeated_cases_remember_only_the_hire_and_trust_buffers_one_setback()
    {
        RiskyTrip();
        Confirm("Wait");
        var id = _roster.Handler.Id;
        var day = Dock.Day;
        var file = Dock.Inquiry!;
        const string code = "dockswarehouse";
        FederalInquiry Respond(FederalAnswer answer)
        {
            var issued = FederalInquiry.Issue(Dock.Trip!, day, new[] { new FederalNotice(code, "Docks Warehouse") }, file);
            Assert.Null(issued.First!.Report);
            var active = issued.Record(code, day, new("Jack", true, new(id)));
            Assert.Equal(active, active.Answer(code, (int)active.ReleaseDay, answer));
            return active.Answer(code, day, answer);
        }
        file = Respond(FederalAnswer.Backed);
        Assert.Equal(1, file.Loyalty!.Score);
        file = Respond(FederalAnswer.Alone);
        Assert.Equal(0, file.Loyalty!.Score);
        Assert.Equal(0, file.Loyalty.Resume);
        file = Respond(FederalAnswer.Alone);
        Assert.Equal(day + 2, file.Loyalty!.Resume);
        file = Respond(FederalAnswer.Alone);
        Assert.Equal(day + 3, file.Loyalty!.Resume);
        Assert.Null(file.Loyalty.Prior);
        Assert.False((file.Loyalty with { Prior = file.Loyalty }).Valid(day));
    }

    [Fact]
    public void Transferring_a_hire_cannot_double_count_a_statement_or_reward()
    {
        RiskyTrip();
        Confirm("Wait");
        var file = Dock.Inquiry!;
        var report = new FederalRaidReport("Jack", false, new(_roster.Handler.Id));
        Assert.True(Session.FileRaid(file.Shipment, "oc_fishwarehouse", report));
        Assert.True(Session.Answer(file.Shipment, "oc_fishwarehouse", FederalAnswer.Alone));
        Assert.True(Session.FileRaid(file.Shipment, "dockswarehouse", report));
        Assert.Null(Dock.Inquiry!.Second!.Report!.Interview);
        Assert.False(Session.Answer(file.Shipment, "dockswarehouse", FederalAnswer.Backed));
        Assert.True(Session.CheckIn("dockswarehouse"));
        var closed = Dock.Inquiry!;
        Assert.False((closed with { Loyalty = null }).ValidFor(Dock));
        Assert.False((closed with { Loyalty = closed.Loyalty! with { Score = -2 } }).ValidFor(Dock));
        Assert.Equal(-1, closed.Loyalty!.Score);
    }

    [Fact]
    public void An_unanswered_question_expires_without_assigning_blame()
    {
        RiskyTrip();
        Confirm("Wait");
        var file = Dock.Inquiry!;
        var id = _roster.Handler.Id;
        Assert.True(Session.FileRaid(file.Shipment, "dockswarehouse", new("Jack", true, new(id))));
        _now += 3 * 1440;
        Assert.True(Session.Tick());
        Assert.False(Session.Answer(file.Shipment, "dockswarehouse", FederalAnswer.Alone));
        Assert.Null(Dock.Inquiry!.Loyalty);
        Assert.False(Dock.ReviewsOpen);
        Assert.Null(FederalRaidSite.Nearby(Dock.Inquiry, _sites, _sites[0].Door, Dock.Day));
        Assert.Equal(5000, Dock.Uncollected);
    }

    [Fact]
    public void Federal_site_shares_the_case_and_receipt_with_dispatch()
    {
        Assert.Equal("Inactive", OfficeWeb.Federal(Saved).Standing);
        PurchaseOffer(false);
        Buy();
        Sail(false);
        Pick("Collect");
        Pick("Specialties");
        Confirm("Influence");
        var current = Saved;
        var dock = current.Dock!;
        Assert.True(_store.TryCommit(current, current.Story, dock with
        {
            Version = dock.Version + 1,
            Pressure = dock.Pressure with { Score = 75 }
        }));

        var id = Release1LogicalCorrelation.Create("owner", Release1MissionCatalog.IntroScopeKey,
            0, Release1TransitionKind.IntroAccepted, "test-intro-receipt").Value;
        var story = Release1StoryState.CreateAccepted("owner", id);
        var records = new OfficeRecords(story, Chapter4StoryTests.Warehouse());
        var desktop = new OfficeDesktop(() => records, () => true, _ => throw new InvalidOperationException())
        {
            ChiefPayment = _ => throw new InvalidOperationException()
        };
        Release1DecisionPromptCard Read() =>
            desktop.Build(true, _now, Session, null, this, null, run => run(), _menu.Reset)!;
        Read().Desktop!.Groups[1].Open();
        var offer = Read();
        Assert.Equal(20_000, offer.Desktop!.Site!.Price);
        Assert.Contains("Free option", offer.Body);
        var unavailable = Saved with { Dock = Dock with { Accounts = Dock.Accounts with { Upgrades = Chapter4Upgrade.None } } };
        Assert.Contains("Influence", OfficeWeb.Federal(unavailable).Effect);
        Assert.True(OfficeWeb.Federal(unavailable).ShowInfluence);
        Assert.Equal(OfficePayment.None, OfficeWeb.Federal(unavailable).Payment);
        var before = _cash;
        var calls = _walletCalls;
        offer.PrimaryAction();
        Assert.True(Read().Desktop!.Confirm);
        var stale = Read().SecondaryAction!;
        Read().PrimaryAction();
        stale();
        Assert.Equal(calls, _walletCalls);
        Read().PrimaryAction();
        var pay = Read().SecondaryAction!;
        pay();
        pay();
        Assert.Equal(calls + 1, _walletCalls);
        Assert.Equal(before - 20_000, _cash);
        Assert.True(Dock.Pressure.InterventionUsed);
        Assert.Equal(1, Dock.Pressure.RecoveryDaysRemaining);
        Assert.False(Read().Desktop!.Actionable);
        Assert.True(Read().Desktop!.Site!.Paid);
        Assert.Equal(20_000, Read().Desktop!.Site!.Price);
        Assert.Equal(OfficePayment.None, OfficeWeb.Federal(Saved).Payment);
        Assert.False(Session.Pay(this, Chapter4Payment.Intervention));
        Assert.Equal(calls + 1, _walletCalls);
        _now += 1440;
        Assert.True(Session.Tick());
        Assert.False(Dock.Pressure.CaseActive);
        Assert.Equal("Scrutiny", Read().Desktop!.Site!.Standing);
    }

    [Fact]
    public void Interrupted_purchase_checks_the_receipt_without_retrying_the_debit()
    {
        PurchaseOffer(false);
        _cash = 100;
        Confirm("Buy Dock");
        Assert.False(Saved.Story.OwnsDock);
        Assert.Equal(4, _walletCalls);
        _cash = 500_000;
        _ambiguous = true;
        Confirm("Buy Dock");
        Assert.NotNull(Dock.Pending);
        Assert.Equal(0, _cash);
        Pick("Check receipt");
        Acknowledge(DockOwned);
        Assert.Equal(5, _walletCalls);
    }

    [Theory]
    [InlineData("Wait", 25000)]
    [InlineData("Partial", 20000)]
    [InlineData("Deception", 25000)]
    [InlineData("Influence", 22500)]
    public void Incidents_use_only_departure_benefits_and_show_the_payout(string choice, int reward)
    {
        PurchaseOffer(false);
        Buy();
        Sail(false);
        Pick("Collect");
        foreach (var track in new[] { "Deception", "Influence", "Concealment" })
        {
            Pick("Specialties");
            Confirm(track);
        }
        _roll = 0;
        Sail(false);
        Assert.Contains("$" + reward.ToString("N0", System.Globalization.CultureInfo.InvariantCulture),
            Find(choice).Body);
        Confirm(choice);
        Assert.Equal(reward, Dock.Uncollected);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Desktop_mail_and_billing_follow_the_save_on_either_ending(bool tell)
    {
        var intro = Release1LogicalCorrelation.Create("owner", Release1MissionCatalog.IntroScopeKey,
            0, Release1TransitionKind.IntroAccepted, "test-intro-receipt").Value;
        var records = new OfficeRecords(Release1StoryState.CreateAccepted("owner", intro), Chapter4StoryTests.Warehouse());
        OfficeJournal Journal(bool family) => OfficeJournal.Read(records, Saved, _now, family, null);
        Assert.Equal(2, Journal(false).Files.Length);
        PurchaseOffer(true);
        Assert.Equal(6, Journal(false).Files.Length);
        if (tell) Confirm("Tell Arthur");
        Buy();
        Assert.Equal(7, Journal(false).Files.Length);
        Assert.Empty(Journal(true).Files);
        var letter = Journal(true).Mail[0];
        Assert.Equal("After the meeting", letter.Title);
        Assert.Contains(tell ? "kept your word" : "waited by the phone", letter.Body);
        Assert.Equal(letter, Journal(false).Mail[0]);
        var due = Dock.Accounts.PurchaseDay + 7;
        var invoice = Journal(true).Dates.Single(d => d.Title == "Dock expenses");
        Assert.Contains($"day {due}", invoice.Body);
        _now += 10 * 1440;
        Assert.True(Session.Tick());
        Assert.Contains("on hold", Journal(false).Dates.Single(d => d.Title == "Dock expenses").Body);
        Confirm("Pay bill");
        Assert.Contains($"day {due + 7}", Journal(true).Dates.Single(d => d.Title == "Dock expenses").Body);
    }

    [Fact]
    public void Staff_and_upgrade_changes_are_priced_and_invoices_can_be_paid()
    {
        PurchaseOffer(false);
        Buy();
        Pick("Dock upgrades");
        Confirm("Staff slots");
        Pick("Ship upgrades");
        Confirm("Speed");
        Assert.Equal(500_000, _cash);
        Pick("Staff");
        Pick("Assign #4");
        Assert.Contains("Wages stay", Find("1. Jack").Body);
        Confirm("1. Jack");
        Pick("Staff");
        Pick("Manage #4");
        Pick("Mechanic");
        Assert.Equal(93, Dock.Accounts.Stats.Reliability);
        _now += 10 * 1440;
        Assert.True(Session.Tick());
        Assert.True(Dock.Accounts.BonusesPaused);
        Assert.Contains("$12,000", Find("Pay bill").Body);
        Confirm("Pay bill");
        Assert.Equal(488_000, _cash);
        Pick("Staff");
        Pick("Manage #4");
        Confirm("Release");
        Assert.Equal(0, Dock.Accounts.StaffCount);
    }

    public Release1SmallCourtesyWorldReadStatus TryReadCashBalance(out float balance)
    {
        balance = _cash;
        return Release1SmallCourtesyWorldReadStatus.Ready;
    }

    public Release1SmallCourtesyWorldMutationStatus TryDebitCashBalance(float amount) =>
        throw new InvalidOperationException("Use a bounded debit.");

    public Release1SmallCourtesyWorldMutationStatus TryDebitCashBalance(float amount, float maximumDebit)
    {
        Assert.Equal(-amount, maximumDebit);
        return TryChangeCashBalance(amount);
    }

    public Release1SmallCourtesyWorldMutationStatus TryChangeCashBalance(float amount)
    {
        _cash += amount;
        _walletCalls++;
        return _ambiguous ? Release1SmallCourtesyWorldMutationStatus.Ambiguous :
            Release1SmallCourtesyWorldMutationStatus.Succeeded;
    }
}
