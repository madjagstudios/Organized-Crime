using System.Text.Json;
using OrganizedCrime.Model;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class Chapter4FederalPressureTests
{
    [Fact]
    public void Midnight_is_not_a_day_off_and_short_breaks_survive_reload_and_voyages()
    {
        var profile = FederalPressure.Initial.Dispatch(1, 0).Resolve(1, 0, true, false);
        var late = Chapter4Dock.Initial with { Minute = 1439, Pressure = profile };
        var after = late.Advance(1441);
        Assert.Equal(25, after.Pressure.Score);
        Assert.Equal(late.Advance(1441), late.Advance(1440).Advance(1441));
        var atSea = after with { Pressure = Reload(after.Pressure).Dispatch(2, 1) };
        var arrived = atSea.Advance(4321);
        var home = arrived with { Pressure = arrived.Pressure.Resolve(2, 3, false, true) };
        Assert.Equal(35, home.Advance(5758).Pressure.Score);
        Assert.Equal(30, home.Advance(5759).Pressure.Score);
        Assert.Equal(home.Advance(7230), home.Advance(5100).Advance(7230));
    }

    [Fact]
    public void Recovery_does_not_bank_quiet_time_from_before_a_case_or_below_the_floor()
    {
        var active = new FederalPressure(65, 0, 6, 6, true, 0, false);
        var morning = (Chapter4Dock.Initial with { Pressure = active }).Advance(1000);
        var opened = morning.Pressure.Dispatch(7, 0).Resolve(7, 0, false, true);
        var dock = morning with { Pressure = opened };
        Assert.Equal(45, dock.Advance(4319).Pressure.Score);
        Assert.Equal(40, dock.Advance(4320).Pressure.Score);
        Assert.Equal(dock.Advance(4600), dock.Advance(1560).Advance(3010).Advance(4600));
        var floor = dock.Advance(20000);
        Assert.Equal(5, floor.Pressure.Score);
        var next = floor.Pressure.Dispatch(8, floor.Day).Resolve(8, floor.Day, false, true);
        Assert.Equal(15, (floor with { Pressure = next }).Advance(21439).Pressure.Score);
    }

    [Fact]
    public void Time_alone_never_activates_a_profile_and_the_first_dispatch_sets_a_floor()
    {
        var dormant = FederalPressure.Initial.Advance(8);
        Assert.True(dormant.IsValid);
        Assert.Equal(FederalTier.Inactive, dormant.Tier);
        Assert.Equal(0, dormant.Score);
        Assert.Same(dormant, dormant.Dispatch(0, 8));
        Assert.Same(dormant, dormant.Dispatch(1, 7));
        Assert.Same(dormant, dormant.Resolve(1, 9, true, true));

        var first = dormant.Dispatch(1, 8);
        Assert.Equal(FederalTier.Active, first.Tier);
        Assert.Equal(5, first.Score);
        Assert.Equal(5, first.Resolve(1, 10, false, false).Advance(int.MaxValue).Score);
        Assert.Equal(0, dormant.Score);
    }

    [Fact]
    public void Active_orders_do_not_count_as_quiet_days_even_when_saving_mid_trip()
    {
        var pressure = FederalPressure.Initial.Dispatch(1, 0).Resolve(1, 1, true, false);
        var pending = pressure.Dispatch(2, 1);
        var next = Reload(pending.Advance(2)).Resolve(2, 3, false, true);
        Assert.Equal(35, next.Score);
        Assert.Equal(next, pending.Resolve(2, 3, false, true));
        Assert.Equal(25, next.Advance(5).Score);
        Assert.Equal(5, next.Advance(20).Score);
    }

    [Fact]
    public void Repeated_two_day_incidents_can_open_a_case_and_two_idle_days_clear_it()
    {
        var profile = FederalPressure.Initial;
        for (int i = 1; i <= 7; i++)
        {
            Assert.False(profile.CaseActive);
            profile = Reload(profile.Dispatch(i, (i - 1) * 2)).Resolve(i, i * 2, false, true);
        }
        Assert.True(profile.CaseActive);
        Assert.Same(profile, profile.Dispatch(8, 15));
        Assert.Equal(45, profile.Advance(16).Score);
    }

    [Fact]
    public void Only_the_pending_trip_can_report_evidence_once_even_across_reload()
    {
        var pending = Reload(FederalPressure.Initial.Dispatch(3, 8));
        Assert.Same(pending, pending.Dispatch(4, 9));
        Assert.Same(pending, pending.Resolve(3, 7, true, true));
        Assert.Same(pending, pending.Resolve(4, 9, true, true));
        var settled = Reload(pending.Resolve(3, 9, scripted: true, adverse: true));
        Assert.Equal(35, settled.Score);
        Assert.Same(settled, settled.Resolve(3, 11, true, true));
        Assert.Same(settled, settled.Dispatch(2, 11));
        Assert.Same(settled, settled.Dispatch(3, 11));
        Assert.Same(settled, settled.Advance(8));

        var next = settled.Dispatch(5, 9);
        Assert.Same(next, next.Resolve(3, 9, false, true));
        Assert.Equal(45, next.Resolve(5, 9, true, true).Score);
    }

    [Fact]
    public void Warnings_change_at_25_50_and_75_and_quiet_days_respect_the_floor()
    {
        var scrutiny = FederalPressure.Initial.Dispatch(1, 0).Resolve(1, 0, true, false);
        Assert.Equal(25, scrutiny.Score);
        Assert.Equal(FederalTier.Scrutiny, scrutiny.Tier);
        Assert.Equal(FederalTier.Active, scrutiny.Advance(1).Tier);
        var targeted = AdverseTrips(scrutiny, 3).Advance(1);
        Assert.Equal(50, targeted.Score);
        Assert.Equal(FederalTier.Targeted, targeted.Tier);
        Assert.Equal(FederalTier.Scrutiny, targeted.Advance(2).Tier);
        var warning = AdverseTrips(targeted, 2);
        Assert.Equal(70, warning.Score);
        Assert.False(warning.CaseActive);
        Assert.Equal(5, warning.Advance(int.MaxValue).Score);
        var investigation = AdverseTrips(warning.Advance(2), 1);
        Assert.Equal(75, investigation.Score);
        Assert.Equal(FederalTier.Case, investigation.Tier);
    }

    [Fact]
    public void A_case_blocks_departures_and_recovers_once_after_two_days_even_during_sleep()
    {
        var active = Reload(AdverseTrips(FederalPressure.Initial, 7));
        Assert.True(active.CaseActive);
        Assert.Equal(2, active.RecoveryDaysRemaining);
        Assert.Same(active, active.Dispatch(8, 0));
        Assert.Same(active, active.Resolve(7, 1, true, true));
        var waiting = Reload(active.Advance(1));
        Assert.Equal(1, waiting.RecoveryDaysRemaining);
        Assert.Same(waiting, waiting.Advance(1));
        Assert.Same(waiting, waiting.Dispatch(8, 1));
        var recovered = waiting.Advance(2);
        Assert.False(recovered.CaseActive);
        Assert.Equal(45, recovered.Score);
        Assert.Equal(0, recovered.RecoveryDaysRemaining);
        Assert.Equal(recovered.Dispatch(8, 2), active.Dispatch(8, 2));
        Assert.Equal(35, active.Advance(4).Score);
        Assert.Equal(active.Advance(4), recovered.Advance(3).Advance(4));
    }

    [Fact]
    public void A_preexisting_trip_can_finish_without_restarting_a_case()
    {
        var active = AdverseTrips(FederalPressure.Initial, 7);
        var pending = Reload(active with { LastDispatchedId = 8 });
        var resolved = pending.Resolve(8, 1, true, true);
        Assert.Equal(8L, resolved.LastResolvedId);
        Assert.Equal(100, resolved.Score);
        Assert.Equal(1, resolved.RecoveryDaysRemaining);
        Assert.Equal(45, resolved.Advance(2).Score);
    }

    [Fact]
    public void Only_confirmed_influence_can_replace_one_day_per_case()
    {
        Assert.Equal(20_000, FederalPressure.InterventionCost);
        var active = AdverseTrips(FederalPressure.Initial, 7);
        Assert.Same(active, active.Intervene(0, influence: false, paymentConfirmed: true));
        Assert.Same(active, active.Intervene(0, influence: true, paymentConfirmed: false));
        var helped = Reload(active.Intervene(0, true, true));
        Assert.Equal(1, helped.RecoveryDaysRemaining);
        Assert.Same(helped, helped.Intervene(0, true, true));
        var recovered = helped.Advance(1);
        Assert.Equal(45, recovered.Score);
        Assert.Equal(recovered, active.Intervene(1, true, true));
        Assert.Same(recovered, recovered.Intervene(1, true, true));
        var reopened = AdverseTrips(recovered, 3);
        Assert.True(reopened.CaseActive);
        Assert.Same(reopened, reopened.Intervene(0, true, true));
        Assert.Equal(1, reopened.Intervene(1, true, true).RecoveryDaysRemaining);
    }

    [Fact]
    public void Invalid_receipts_and_inconsistent_case_flags_cannot_advance()
    {
        var active = AdverseTrips(FederalPressure.Initial, 7);
        Assert.False((active with { LastDay = -1 }).IsValid);
        Assert.False((active with { Score = 101 }).IsValid);
        Assert.False((active with { LastResolvedId = 8 }).IsValid);
        Assert.False((active with { InterventionUsed = true }).IsValid);
        Assert.False((FederalPressure.Initial with { ScriptedApplied = true }).IsValid);
        // Score 50 is legitimate after quiet days. A live case counter there is not.
        var broken = active with { Score = 50, CaseDays = 1 };
        Assert.False(broken.IsValid);
        Assert.Same(broken, broken.Advance(5));
        Assert.Same(broken, broken.Dispatch(8, 5));
        Assert.Same(broken, broken.Resolve(7, 5, true, true));
        Assert.Same(broken, broken.Intervene(5, true, true));
    }

    private static FederalPressure AdverseTrips(FederalPressure state, int count)
    {
        for (var i = 0; i < count; i++)
        {
            var id = state.LastDispatchedId + 1;
            state = state.Dispatch(id, state.LastDay).Resolve(id, state.LastDay, false, true);
            Assert.True(state.IsValid);
        }
        return state;
    }

    private static FederalPressure Reload(FederalPressure state)
    {
        var copy = JsonSerializer.Deserialize<FederalPressure>(JsonSerializer.Serialize(state));
        Assert.Equal(state, copy);
        Assert.True(copy!.IsValid);
        return copy;
    }
}
