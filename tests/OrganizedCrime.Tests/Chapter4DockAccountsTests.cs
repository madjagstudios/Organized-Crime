using System.Text.Json;
using OrganizedCrime.Model;
using Xunit;
using static OrganizedCrime.Model.Chapter4Role;
using static OrganizedCrime.Model.Chapter4Upgrade;

namespace OrganizedCrime.Tests;

public sealed class Chapter4DockAccountsTests
{
    private static readonly Chapter4Story Offer =
        Chapter4Story.Restore(Chapter4Stage.PurchaseOffered, 8, 100)!;

    private static Chapter4DockAccounts Owned =>
        Chapter4DockAccounts.Initial.Purchase(Offer, 100, 500_000);

    [Fact]
    public void Native_slots_require_matching_unique_identities_and_pause_only_occupied_slots()
    {
        var id = Guid.NewGuid();
        var worker = Owned.StartShift(1, id);
        Assert.True(worker.IsValid);
        Assert.Same(worker, worker.StartShift(2, id));
        Assert.Same(worker, worker.StartShift(2, Guid.Empty));
        Assert.Same(worker, worker.StartShift(3, Guid.NewGuid()));
        Assert.False((worker with { Crew = new(id, id) }).IsValid);
        Assert.False((worker with { Crew = new() }).IsValid);
        Assert.False((worker with { Crew = new(id, Paused: 2) }).IsValid);
        var duplicate = worker.StartShift(2, Guid.NewGuid()) with { Crew = new(id, id) };
        Assert.False(duplicate.IsValid);
        Assert.True(worker.Release(1).IsValid);
        Assert.DoesNotContain("\"Crew\"", JsonSerializer.Serialize(Owned));
        Assert.Equal(worker, JsonSerializer.Deserialize<Chapter4DockAccounts>(JsonSerializer.Serialize(worker)));
    }

    [Fact]
    public void Staff_used_at_departure_are_billed_once_even_if_released_before_payday()
    {
        var dock = Owned.Hire(1).Assign(1, Clerk).RecordDeparture().RecordDeparture().Release(1);
        Assert.Equal(14_000, dock.WeeklyCost);
        Assert.Equal(14_000, dock.Advance(107).AmountDue);
        Assert.Equal(26_000, dock.Advance(114).AmountDue);
        Assert.Equal(16_000, dock.Hire(2).Advance(107).AmountDue);
    }

    [Fact]
    public void Only_a_confirmed_full_purchase_after_the_call_grants_title_once()
    {
        var initial = Chapter4DockAccounts.Initial;
        Assert.True(initial.IsValid);
        Assert.False(initial.Owned);
        Assert.Equal(500_000, Chapter4DockAccounts.PurchasePrice);
        Assert.Same(initial, initial.Advance(120));
        Assert.Same(initial, initial.Hire(1));
        Assert.Same(initial, initial.CompleteOwnedTrip());
        Assert.Same(initial, initial.Buy(Storage, 40_000));
        var beforeCall = Chapter4Story.Restore(Chapter4Stage.AwaitingCall, 7, 100)!;
        Assert.Same(initial, initial.Purchase(beforeCall, 100, 500_000));
        Assert.Same(initial, initial.Purchase(Offer, 99, 500_000));
        foreach (var amount in new[] { -1, 0, 499_999, 500_001 })
            Assert.Same(initial, initial.Purchase(Offer, 100, amount));

        var dock = Owned;
        Assert.True(dock.IsValid);
        Assert.True(dock.Owned);
        Assert.Same(dock, dock.Purchase(Offer, 100, 500_000));
        Assert.Equal(0, dock.AmountDue);
        Assert.Equal(12_000, dock.WeeklyCost);
    }

    [Fact]
    public void Each_track_is_paid_once_and_the_four_themes_need_an_owned_trip()
    {
        var dock = Owned;
        var dispatch = dock.Stats;
        foreach (var track in new[] { Evasion, Deception, Concealment, Influence })
        {
            Assert.Equal(0, dock.UpgradePrice(track));
            Assert.Same(dock, dock.Buy(track, 30_000));
        }

        dock = dock.CompleteOwnedTrip();
        Assert.True(dock.OwnedTripCompleted);
        Assert.Same(dock, dock.CompleteOwnedTrip());
        Assert.Same(dock, dock.Buy(Storage | Capacity, 40_000));
        Assert.Same(dock, dock.Buy((Chapter4Upgrade)0, 0));
        foreach (var track in new[] { Storage, StaffSlots, Processing, Efficiency,
                     Capacity, Speed, Reliability, Risk, Evasion, Deception, Concealment, Influence })
        {
            int price = track switch
            {
                Storage or StaffSlots or Processing or Efficiency => 40_000,
                Capacity or Speed or Reliability or Risk => 60_000,
                _ => 30_000
            };
            Assert.Equal(price, dock.UpgradePrice(track));
            Assert.Same(dock, dock.Buy(track, price - 1));
            dock = dock.Buy(track, price);
            Assert.True(dock.IsValid);
            Assert.Equal(0, dock.UpgradePrice(track));
            Assert.Same(dock, dock.Buy(track, price));
        }

        Assert.Equal(new Chapter4TripStats(100, 80, 4, 24, 90, 20, false, false, false, false), dispatch);
        Assert.Equal(new Chapter4TripStats(150, 120, 3, 18, 95, 15, true, true, true, true), dock.Stats);
        Assert.Equal(10_800, dock.WeeklyCost);
        Assert.Equal(4, dock.StaffSlots);
    }

    [Fact]
    public void Roster_changes_affect_future_dispatches_and_never_double_count_a_worker()
    {
        var dock = Owned.Hire(1).Hire(2);
        Assert.Equal(2, dock.StaffSlots);
        Assert.Equal(2, dock.StaffCount);
        Assert.Equal(16_000, dock.WeeklyCost);
        Assert.Equal(Unassigned, dock.RoleAt(1));
        Assert.Same(dock, dock.Hire(0));
        Assert.Same(dock, dock.Hire(1));
        Assert.Same(dock, dock.Hire(3));
        Assert.Same(dock, dock.Assign(3, Clerk));
        Assert.Same(dock, dock.Assign(1, Empty));
        Assert.Same(dock, dock.Assign(1, (Chapter4Role)42));

        dock = dock.Assign(1, Clerk).Assign(2, Mechanic);
        var dispatch = dock.Stats;
        dock = dock.Buy(StaffSlots, 40_000).Hire(3).Hire(4)
            .Assign(1, Mechanic).Assign(3, Mechanic).Assign(4, Mechanic);
        Assert.Equal(4, dock.StaffCount);
        Assert.Equal(20_000, dock.WeeklyCost);
        Assert.Equal(100, dock.Stats.Reliability);
        Assert.Equal(4, dock.Stats.ProcessingHours);
        Assert.Same(dock, dock.Hire(5));
        dock = dock.Release(1).Assign(2, Unassigned);
        Assert.Equal(3, dock.StaffCount);
        Assert.Same(dock, dock.Release(1));
        Assert.Equal(18_000, dock.WeeklyCost);
        Assert.Equal(96, dock.Stats.Reliability);
        Assert.Equal(3, dispatch.ProcessingHours);
        Assert.Equal(93, dispatch.Reliability);
    }

    [Fact]
    public void Grace_then_suspension_preserve_records_and_payment_resumes_bonuses()
    {
        var dock = Owned.Hire(1).Assign(1, Clerk).Buy(Speed, 60_000)
            .CompleteOwnedTrip().Buy(Evasion, 30_000);
        Assert.Equal(0, dock.Advance(106).AmountDue);
        var due = dock.Advance(107);
        Assert.Equal(107, due.AmountDueDay);
        Assert.Equal(14_000, due.AmountDue);
        Assert.Same(due, due.Advance(107));
        Assert.Same(due, due.Advance(106));
        Assert.False(due.Advance(109).BonusesPaused);
        var paused = due.Advance(110);
        Assert.True(paused.BonusesPaused);
        Assert.True(paused.Owned);
        Assert.Equal(Clerk, paused.RoleAt(1));
        Assert.Equal(Chapter4DockAccounts.Initial.Stats, paused.Stats);
        Assert.Same(paused, paused.Pay(0, 107));
        Assert.Same(paused, paused.Pay(14_000, 108));

        var paid = paused.Pay(14_000, 107);
        Assert.True(paid.IsValid);
        Assert.False(paid.BonusesPaused);
        Assert.Equal(dock.Stats, paid.Stats);
        Assert.Equal(0, paid.AmountDue);
        Assert.Same(paid, paid.Pay(14_000, 107));
        var next = paid.Advance(114);
        Assert.Equal(14_000, next.AmountDue);
        Assert.Same(next, next.Pay(14_000, 107));
    }

    [Fact]
    public void An_overdue_dock_can_still_earn_its_way_out_without_changing_a_trip_in_progress()
    {
        var dock = Owned.Hire(1).Assign(1, Clerk).Advance(109);
        const long now = 109 * 24 * 60;
        const Chapter4Contract kind = Chapter4Contract.Commission;
        var trip = Chapter4Contracts.Offer(null, 1, kind, 50, now, dock.Stats)!
            .Accept(now).StageCargo(kind, 50, now).Dispatch(now, 99, 0);
        var paused = dock.Advance(110).Release(1);
        Assert.True(paused.BonusesPaused);
        Assert.Equal(now + 27 * 60, trip.Arrival);
        var settled = trip.Advance(trip.Arrival);
        Assert.True(settled.Succeeded);

        var recovery = Chapter4Contracts.Offer(settled, 2, kind, 50, trip.Arrival, paused.Stats)!
            .Accept(trip.Arrival).StageCargo(kind, 50, trip.Arrival).Dispatch(trip.Arrival, 99, 0);
        Assert.Equal(trip.Arrival + 28 * 60, recovery.Arrival);
        var reward = recovery.Advance(recovery.Arrival).Reward;
        Assert.True(reward >= paused.AmountDue);
        Assert.False(paused.Advance(111).Pay(paused.AmountDue, paused.AmountDueDay).BonusesPaused);
    }

    [Fact]
    public void Catch_up_keeps_old_rates_and_round_trips_without_rebilling()
    {
        var due = Owned.Hire(1).Hire(2).Advance(107);
        var changed = due.Release(2).Buy(Efficiency, 40_000);
        Assert.Equal(12_800, changed.WeeklyCost);
        Assert.Equal(16_000, changed.AmountDue);
        var later = changed.Advance(121);
        Assert.Equal(changed.Advance(114).Advance(121), later);
        Assert.Equal(16_000 + 2 * 12_800, later.AmountDue);
        Assert.Same(later, later.Pay(16_000, 107));
        var loaded = JsonSerializer.Deserialize<Chapter4DockAccounts>(JsonSerializer.Serialize(later))!;
        Assert.True(loaded.IsValid);
        Assert.Equal(later, loaded);
        Assert.Same(loaded, loaded.Advance(121));
        var paid = loaded.Pay(loaded.AmountDue, 107);
        Assert.Equal(0, paid.AmountDue);
        Assert.True(paid.Advance(int.MaxValue).AmountDue > int.MaxValue);
    }

    [Fact]
    public void Impossible_save_combinations_fail_validation()
    {
        Assert.False((Chapter4DockAccounts.Initial with { OwnedTripCompleted = true }).IsValid);
        Assert.False((Owned with { LastDay = 99 }).IsValid);
        Assert.False((Owned with { Slot3 = Clerk }).IsValid);
        Assert.False((Owned with { Slot1 = (Chapter4Role)80 }).IsValid);
        Assert.False((Owned with { Upgrades = Evasion }).IsValid);
        Assert.False((Owned with { Upgrades = (Chapter4Upgrade)(1 << 29) }).IsValid);
        Assert.False((Owned with { PaidWeeks = 1 }).IsValid);
        Assert.False((Owned with { UnpaidStaffWeeks = 1 }).IsValid);
        Assert.False((Owned.Advance(107) with { DiscountedWeeks = 1 }).IsValid);
    }
}
