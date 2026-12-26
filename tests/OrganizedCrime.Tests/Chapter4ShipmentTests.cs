using System.Text.Json;
using OrganizedCrime.Core.Time;
using OrganizedCrime.Model;
using Xunit;
using static OrganizedCrime.Model.Chapter4Contract;
using static OrganizedCrime.Model.Chapter4ShipmentStage;

namespace OrganizedCrime.Tests;

public sealed class Chapter4ShipmentTests
{
    [Theory]
    [InlineData(80)]
    [InlineData(100)]
    [InlineData(120)]
    [InlineData(160)]
    [InlineData(240)]
    [InlineData(280)]
    [InlineData(360)]
    [InlineData(480)]
    public void Two_leg_trade_beats_two_supplied_jobs_at_every_capacity(int units)
    {
        var family = Chapter4Contracts.Quote(Bulk, units);
        Assert.True(family > Chapter4Contracts.Quote(Commission, 40));
        Assert.True(Chapter4Contracts.Quote(Export, units) > family * 2);
    }

    private static readonly Chapter4TripStats Solo = new(100, 80, 4, 24, 90, 20, false, false, false, false);

    private static Chapter4Shipment Offer(Chapter4Contract kind = Export, Chapter4TripStats? stats = null) =>
        Chapter4Contracts.Offer(null, 1, kind, 80, 100, stats ?? Solo)!;

    private static Chapter4Shipment Ready(Chapter4Contract kind = Export, Chapter4TripStats? stats = null) =>
        Offer(kind, stats).Accept(100).StageCargo(kind, 80, 101);

    private static Chapter4Shipment Reload(Chapter4Shipment trip)
    {
        Assert.True(trip.IsValid);
        var restored = JsonSerializer.Deserialize<Chapter4Shipment>(JsonSerializer.Serialize(trip));
        Assert.Equal(trip, restored);
        return restored!;
    }

    [Fact]
    public void Earlier_bulk_manifest_keeps_its_quote_through_reload_and_settlement()
    {
        var old = Ready(Bulk) with { FamilyRate = 0 };
        Assert.DoesNotContain("FamilyRate", JsonSerializer.Serialize(old));
        var trip = Reload(old).Dispatch(102, 90, 10);
        Assert.Equal(41_110, Reload(trip).Advance(trip.Arrival).Reward);
        Assert.Equal(29_599, Reload(Ready(Bulk)).QuotedReward);
        Assert.False((Ready(Export) with { FamilyRate = 45 }).IsValid);
        Assert.False((old with { FamilyRate = 100 }).IsValid);
    }

    [Fact]
    public void A_single_manifest_checks_identity_capacity_and_every_transfer_before_accepting_units()
    {
        Assert.Null(Chapter4Contracts.Offer(null, 1, Export, 81, 100, Solo));
        Assert.Null(Chapter4Contracts.Offer(null, 1, Export, 101, 100, Solo with { Capacity = 120 }));
        var offer = Reload(Offer());
        Assert.Equal(Offered, offer.Stage);
        Assert.Same(offer, offer.StageCargo(Export, 1, 100));
        var accepted = Reload(offer.Accept(100));
        Assert.Equal(Accepted, accepted.Stage);
        Assert.Same(accepted, accepted.StageCargo(Specialist, 80, 100));
        Assert.Same(accepted, accepted.StageCargo(Export, 0, 100));
        var partial = accepted.StageCargo(Export, 45, 105);
        Assert.Same(partial, partial.StageCargo(Export, int.MaxValue, 105));
        Assert.Same(partial, partial.StageCargo(Export, 36, 105));
        Assert.Same(partial, partial.Dispatch(105, 20, 89));
        Assert.Same(partial, partial.Withdraw(45, 44, 105));
        Assert.Same(partial, partial.Withdraw(46, 46, 105));
        var full = Reload(partial.StageCargo(Export, 35, 106));
        Assert.Equal(Staged, full.Stage);
        Assert.Equal(79, full.Withdraw(1, 1, 107).Staged);
        Assert.Same(full, full.Withdraw(1, 1, 105));
        Assert.Same(full, Chapter4Contracts.Offer(full, 2, Commission, 40, 110, Solo));
    }

    [Fact]
    public void Cancelled_stock_is_held_until_an_atomic_claim_and_supplied_tokens_never_become_inventory()
    {
        var cancelled = Reload(Ready().Cancel(102));
        Assert.Equal(Cancelled, cancelled.Stage);
        Assert.False(cancelled.Dispatched);
        Assert.Equal(80, cancelled.ClaimUnits);
        Assert.Same(cancelled, Chapter4Contracts.Offer(cancelled, 2, Commission, 40, 110, Solo));
        Assert.Same(cancelled, cancelled.Claim(79, 103));
        var closed = Reload(cancelled.Claim(80, 103));
        Assert.True(closed.IsClosed);
        Assert.Same(closed, closed.Claim(80, 104));
        Assert.Same(closed, Chapter4Contracts.Offer(closed, 1, Commission, 40, 110, Solo));
        Assert.Same(closed, Chapter4Contracts.Offer(closed, 2, Commission, 40, 102, Solo));
        Assert.Equal(2, Chapter4Contracts.Offer(closed, 2, Commission, 40, 110, Solo)!.Id);
        foreach (var kind in new[] { Commission, Import })
        {
            var supplied = Ready(kind);
            Assert.True(supplied.Cancel(110).IsClosed);
            Assert.Equal(0, supplied.Withdraw(80, 0, 110).Staged);
        }
    }

    [Fact]
    public void Solo_commission_freezes_terms_and_pays_once_at_the_canonical_arrival()
    {
        var ready = Ready(Commission);
        Assert.Same(ready, ready.Dispatch(101, -1, 0));
        Assert.Same(ready, ready.Dispatch(101, 0, 100));
        var trip = Reload(ready.Dispatch(101, 20, 89));
        Assert.Equal(Underway, trip.Stage);
        Assert.Equal(101 + 28 * 60, trip.Arrival);
        Assert.Same(trip, trip.Dispatch(102, 0, 0));
        Assert.Same(trip, trip.Cancel(102));
        Assert.Same(trip, trip.Withdraw(1, 1, 102));
        Assert.Same(trip, Chapter4Contracts.Offer(trip, 2, Import, 80, 102, Solo));
        Assert.Same(trip, trip.Advance(100));
        Assert.False(trip.Advance(trip.Arrival - 1).IsSettled);
        var result = Reload(trip.Advance(trip.Arrival));
        Assert.True(result.Succeeded);
        Assert.False(result.Adverse);
        Assert.Equal(25_000, result.Reward);
        Assert.Same(result, result.Advance(result.Arrival + GameClock.MinutesPerDay));
        Assert.Same(result, result.Claim(100, result.Arrival));
    }

    [Fact]
    public void Deadlines_check_arrival_instead_of_poll_time_and_preserve_unshipped_stock()
    {
        var ready = Ready(Specialist);
        var oneMinuteLate = ready.Deadline - 28 * 60 + 1;
        Assert.Same(ready, ready.Dispatch(oneMinuteLate, 99, 0));
        Assert.True(ready.Dispatch(oneMinuteLate, 99, 0, Solo with { TravelHours = 18 }).Dispatched);
        var exact = ready.Dispatch(ready.Deadline - 28 * 60, 99, 0);
        Assert.True(exact.Advance(exact.Deadline + 999).Succeeded);
        var delayed = ready.Dispatch(ready.Deadline - 28 * 60, 99, 90);
        var missed = Reload(delayed.Advance(delayed.Arrival));
        Assert.True(missed.IsSettled);
        Assert.False(missed.Succeeded);
        Assert.Equal(0, missed.Reward);
        Assert.Equal(80, missed.ClaimUnits);
        Assert.Same(ready, ready.Dispatch(ready.Deadline + 1, 99, 0));
        var expired = Reload(ready.Advance(ready.Deadline + 1));
        Assert.Equal(Expired, expired.Stage);
        Assert.False(expired.Dispatched);
        Assert.Equal(80, expired.ClaimUnits);
        Assert.True(expired.Claim(80, expired.LastMinute).IsClosed);
    }

    [Fact]
    public void Dispatch_rechecks_capacity_and_snapshots_current_bonuses()
    {
        var upgraded = Solo with { Capacity = 120, TravelHours = 18, Risk = 15, Reliability = 95 };
        var large = Chapter4Contracts.Offer(null, 1, Export, 100, 100, upgraded)!
            .Accept(100).StageCargo(Export, 100, 101);
        Assert.Same(large, large.Dispatch(102, 16, 91, Solo));
        var sailing = Reload(Ready().Dispatch(102, 16, 91, upgraded));
        Assert.Equal(upgraded, sailing.Stats);
        Assert.Equal(102 + 22 * 60, sailing.Arrival);
        Assert.False(sailing.Incident);
        Assert.Same(sailing, sailing.Dispatch(103, 16, 91, Solo));
    }

    [Fact]
    public void Sleep_cannot_choose_for_the_player_or_spend_the_decision_window()
    {
        var trip = Ready().Dispatch(101, 19, 89);
        Assert.Same(trip, trip.Decide(Chapter4Choice.Wait, 102));
        var decision = Reload(trip.Advance(trip.Deadline + 500));
        Assert.Equal(Decision, decision.Stage);
        Assert.Equal(0, decision.Reward);
        Assert.Same(decision, decision.Advance(decision.LastMinute + 200));
        Assert.Same(decision, decision.Decide(Chapter4Choice.Wait, decision.LastMinute - 1));
        foreach (var choice in new[] { Chapter4Choice.None, Chapter4Choice.Deception, Chapter4Choice.Influence })
            Assert.Same(decision, decision.Decide(choice, decision.LastMinute));
        var waited = Reload(decision.Decide(Chapter4Choice.Wait, decision.LastMinute));
        Assert.True(waited.Succeeded);
        Assert.Equal(waited.QuotedReward, waited.Reward);
        Assert.Same(waited, waited.Decide(Chapter4Choice.Partial, waited.LastMinute));
    }

    [Fact]
    public void Upgrade_snapshot_changes_specific_choices_and_penalties_only()
    {
        var upgrades = Solo with { Evasion = true, Deception = true, Concealment = true, Influence = true };
        var basic = Ready().Dispatch(101, 0, 90);
        var upgraded = Ready(Export, upgrades).Dispatch(101, 0, 90);
        Assert.Null(basic.DelayPreviewHours);
        Assert.True(upgraded.DelayPreviewHours > 0);
        var plain = basic.Advance(basic.Arrival).Decide(Chapter4Choice.Partial, basic.Arrival);
        var decision = Reload(upgraded.Advance(upgraded.Arrival));
        var limited = decision.Decide(Chapter4Choice.Partial, upgraded.Arrival);
        Assert.True(plain.Adverse);
        Assert.InRange(limited.Reward, plain.Reward + 1, plain.QuotedReward - 1);
        var cleared = decision.Decide(Chapter4Choice.Deception, upgraded.Arrival);
        Assert.Equal(plain.QuotedReward, cleared.Reward);
        Assert.False(decision.Decide(Chapter4Choice.Influence, upgraded.Arrival).Adverse);
    }

    [Fact]
    public void Import_holds_a_partial_outcome_until_there_is_space()
    {
        var trip = Ready(Import).Dispatch(101, 0, 0);
        var result = Reload(trip.Advance(trip.Arrival).Decide(Chapter4Choice.Partial, trip.Arrival));
        Assert.Equal(0, result.Reward);
        Assert.Equal(40, result.ClaimUnits);
        Assert.Same(result, result.Claim(39, result.LastMinute));
        Assert.True(Reload(result.Claim(40, result.LastMinute)).IsClosed);
    }

    [Fact]
    public void Rotation_preserves_volume_pricing_without_a_better_unit_rate()
    {
        Assert.Equal(new[] { Import, Specialist, Export, Import },
            Enumerable.Range(0, 4).Select(day => Chapter4Contracts.Rotation(day * GameClock.MinutesPerDay)));
        Assert.Equal(43_333, Chapter4Contracts.ExportReward(50));
        Assert.Equal(80_000, Chapter4Contracts.ExportReward(100));
        for (var q = 2; q <= 120; q++)
        {
            Assert.True(Chapter4Contracts.ExportReward(q) > Chapter4Contracts.ExportReward(q - 1));
            Assert.True(Chapter4Contracts.UnitRate(q) < Chapter4Contracts.UnitRate(q - 1));
        }
    }

    [Fact]
    public void Impossible_snapshots_and_out_of_range_times_fail_closed()
    {
        Assert.Null(Chapter4Contracts.Offer(null, 1, Export, 80, long.MaxValue, Solo));
        Assert.Null(Chapter4Contracts.Offer(null, 1, Export, 80, 100, Solo with { Risk = -1 }));
        var trip = Ready().Dispatch(101, 99, 0);
        foreach (var corrupt in new[]
        {
            trip with { Arrival = 101 },
            trip with { Staged = 79 },
            trip with { Stage = Settled },
            trip with { Kind = (Chapter4Contract)999 },
            trip with { Stats = null! }
        })
        {
            Assert.False(corrupt.IsValid);
            Assert.Same(corrupt, corrupt.Advance(trip.Arrival));
        }
    }
}
