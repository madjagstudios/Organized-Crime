using OrganizedCrime.Model;
using Xunit;
using Xunit.Abstractions;

namespace OrganizedCrime.Tests;

public sealed class Chapter4EconomyTests(ITestOutputHelper output)
{
    [Fact]
    public void Individual_upgrades_never_duplicate_the_next_expansion()
    {
        var tracks = Chapter4Upgrade.Capacity | Chapter4Upgrade.Storage | Chapter4Upgrade.Speed;
        int prior = 120;
        for (int level = 2; level <= 6; level++)
        {
            var plan = Chapter4PierPlan.For(level);
            tracks |= plan.Includes;
            var accounts = new Chapter4DockAccounts(0, 0, OwnedTripCompleted: true,
                Upgrades: tracks, Expansions: level - 1);
            Assert.True(accounts.IsValid && accounts.Stats.Supports(plan.Units));
            Assert.True(plan.Units > prior);
            Assert.True(Chapter4Contracts.UnitRate(plan.Units) < Chapter4Contracts.UnitRate(prior));
            prior = plan.Units;
        }
    }

    [Theory]
    [InlineData(150, 120)]
    [InlineData(200, 200)]
    public void Old_full_load_keeps_its_reward_and_schedule(int storage, int capacity)
    {
        var stats = new Chapter4TripStats(storage, capacity, 3, 18, 90, 20, false, false, false, false);
        var trip = Chapter4Contracts.Offer(null, 1, Chapter4Contract.Bulk, capacity, 0, stats)!;
        var sailing = trip.Accept(0).StageCargo(trip.Kind, capacity, 0).Dispatch(0, 99, 0);
        Assert.True(sailing.IsValid);
        Assert.Equal(21 * 60, sailing.Arrival);
        Assert.Equal(trip.QuotedReward, sailing.Advance(sailing.Arrival).Reward);
    }

    // Compare the same incident and delay rolls across all six developments.
    // Supplied freight has no inventory cost. Native wages are paid outside the Dock.
    [Theory]
    [InlineData(90, 0, false)]
    [InlineData(360, 20, false)]
    [InlineData(90, 0, true)]
    public void Full_year_includes_turnaround_bills_and_free_impound_expiry(int turnaround, int local, bool staffed)
    {
        const int weeks = 52, day = 1440, end = weeks * 7 * day;
        var sites = new[] { new FederalNotice("oc_fishwarehouse", "Warehouse"), new FederalNotice("sweatshop", "Sweatshop") };
        output.WriteLine($"Turnaround {turnaround} / local {local} / staffed {staffed}");
        long prior = 0;
        var tracks = Chapter4Upgrade.None;
        for (int level = 1; level <= 6; level++)
        {
            var plan = Chapter4PierPlan.For(level);
            tracks |= plan.Includes;
            var accounts = new Chapter4DockAccounts(PurchaseDay: 0, LastDay: 0, OwnedTripCompleted: true,
                Upgrades: tracks, Expansions: level - 1);
            if (staffed)
            {
                accounts = accounts.StartShift(1, new Guid(1, 0, 0, new byte[8])).Assign(1, Chapter4Role.Clerk)
                    .StartShift(2, new Guid(2, 0, 0, new byte[8])).Assign(2, Chapter4Role.Mechanic);
                Assert.Equal(2, accounts.StaffCount);
            }
            Assert.True(accounts.IsValid);
            var pressure = FederalPressure.Initial;
            FederalInquiry? file = null;
            long exposure = 0;
            var rolls = new Random(210);
            long minute = 0, net = 0, bills = 0;
            int trips = 0, cases = 0, incidents = 0;
            void Advance(long to)
            {
                pressure = pressure.AdvanceClock(minute, to);
                minute = to;
                accounts = accounts.Advance((int)(to / day));
                if (accounts.AmountDue == 0) return;
                bills += accounts.AmountDue;
                accounts = accounts.Pay(accounts.AmountDue, accounts.AmountDueDay);
            }
            while (minute + turnaround < end)
            {
                var stats = accounts.Stats;
                var trip = Chapter4Contracts.Offer(null, trips + 1, Chapter4Contract.Bulk, plan.Units, minute, stats)!;
                trip = trip.Accept(minute).StageCargo(trip.Kind, plan.Units, minute);
                Advance(minute + turnaround);
                trip = trip.Dispatch(minute, rolls.Next(100), rolls.Next(100)) with { LocalCost = local };
                Assert.True(trip.IsValid && trip.Dispatched);
                if (trip.Arrival > end) break;
                pressure = pressure.Dispatch(trip.Id, (int)(minute / day));
                Assert.Equal(trip.Id, pressure.LastDispatchedId);
                Advance(trip.Arrival);
                trip = trip.Advance(minute);
                if (trip.Incident)
                {
                    incidents++;
                    trip = trip.Decide(Chapter4Choice.Wait, minute);
                    if (pressure.WouldOpen(false)) trip = trip.ApplySeizure(major: true);
                }
                Assert.True(trip.IsValid && trip.Succeeded);
                net += trip.Reward;
                trips++;
                pressure = pressure.Resolve(trip.Id, (int)(minute / day), false, trip.Adverse);
                Assert.Equal(trip.Id, pressure.LastResolvedId);
                if (!pressure.CaseActive) continue;
                Assert.True(trip.Seized);
                file = FederalInquiry.Issue(trip, (int)(minute / day), sites, file);
                Assert.Equal(cases++, file.PreviousCases);
                // Sensitivity only. Model the same $850k bank at each order and
                // repurchase every eligible title before the next investigation.
                var order = file.Order! with { Balance = 850_000, Levy = LevyState.Applied };
                var cost = order.Amount + (order.Title?.Price ?? 0);
                Assert.Equal(cases switch { 1 => 0, 2 => 477_500, _ => 855_000 }, cost);
                exposure += cost;
                file = file with { Order = order with { Title = null } };
                var release = file.ShipReleaseDay * day;
                Advance(Math.Min(end, release));
            }
            Advance(end);
            Assert.Equal((long)weeks * accounts.WeeklyCost, bills);
            Assert.True(accounts.IsValid && pressure.IsValid);
            Assert.True(incidents > 0);
            net -= bills;
            output.WriteLine($"Level {level} / {trips} trips / {incidents} incidents / {cases} cases / weekly {net / weeks} / increase {(net - prior) / weeks} / after orders {(net - exposure) / weeks}");
            Assert.True(net > prior);
            prior = net;
        }
    }
}
