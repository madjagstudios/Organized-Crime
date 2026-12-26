using OrganizedCrime.Model;
using Xunit;
using static OrganizedCrime.Model.Chapter4Event;

namespace OrganizedCrime.Tests;

public sealed class Chapter4StoryTests
{
    // Purchase on Chapter 3 day 20, long after the start of the save.
    internal static Chapter3State Warehouse(int age = 21, int demands = 3) =>
        new("owner", Chapter3Phase.Active, 100, 120 + age, 7,
            WarehouseOffer: new Chapter3WarehouseOffer(18, Purchased: true, PurchasedDay: 20),
            DemandsCompleted: demands);

    [Theory]
    [InlineData(20, 3, false)]
    [InlineData(21, 2, false)]
    [InlineData(21, 3, true)]
    [InlineData(55, 7, true)]
    public void Qualification_counts_ownership_in_chapter_days(int age, int demands, bool eligible)
    {
        var source = Warehouse(age, demands);
        var story = Chapter4Story.Initial;
        var result = story.StartFinale(source, warehouseReady: true);
        Assert.Equal(eligible, result.Stage == Chapter4Stage.Finale);
        Assert.False(result.ChapterUnlocked);
        Assert.Equal(Warehouse(age, demands), source);
        Assert.Equal(Chapter4Stage.Waiting, story.Stage);
    }

    [Fact]
    public void Unsettled_ownership_debt_and_active_assignments_block_the_finale()
    {
        var source = Warehouse();
        var story = Chapter4Story.Initial;
        Assert.Same(story, story.StartFinale(source, false));
        var due = new Chapter3WeeklyCut(5, 30000, 40, 42, Chapter3WeeklyCutStatus.Due);
        var debt = new Chapter3MakeGood(1, new Chapter3MissedCutSource(4), 30000, 35, 37,
            Chapter3MakeGoodStatus.Overdue, Chapter3MakeGoodStage.WarningDue, null, null);
        var job = new Chapter3ActiveJob(1, 1, Chapter3JobType.DeadDrop, 50, 40, 42, false);
        var demand = new Chapter3ProductionDemand("d1", "sample", "Sample", Chapter3DemandProductType.Weed,
            250, 10, 40, 43, 0, 0, 0, 0, 0, null, null, null, null);
        foreach (var blocked in new[]
        {
            Chapter3State.CreateInitial("owner"),
            source with { WarehouseOffer = null },
            source with { WarehouseOffer = new Chapter3WarehouseOffer(18) },
            source with { Cuts = new Chapter3WeeklyCuts(new[] { due }, 41) },
            source with { Ledger = new Chapter3MakeGoodLedger(new[] { debt }, 41, 2) },
            source with { JobBoard = source.JobBoard with { ActiveJob = job } },
            source with { ActiveDemand = demand }
        })
            Assert.Same(story, story.StartFinale(blocked, true));

        var paid = source with { Cuts = new Chapter3WeeklyCuts(
            new[] { due with { Status = Chapter3WeeklyCutStatus.Paid } }, 41) };
        Assert.Equal(Chapter4Stage.Finale, story.StartFinale(paid, true).Stage);
    }

    [Fact]
    public void A_failed_finale_rechecks_eligibility_and_rejects_the_old_attempt()
    {
        var attempt = Chapter4Story.Initial.StartFinale(Warehouse(), true);
        Assert.Same(attempt, attempt.StartFinale(Warehouse(), true));
        Assert.Same(attempt, attempt.Apply(FinaleCompleted, attempt.Revision, 140));
        var failed = attempt.Apply(FinaleFailed, attempt.Revision, 142);
        Assert.False(failed.ChapterUnlocked);
        Assert.Same(failed, failed.StartFinale(Warehouse(23), true));
        Assert.Same(failed, failed.StartFinale(Warehouse(24), false));
        var retry = failed.StartFinale(Warehouse(24), true);
        Assert.Equal(Chapter4Stage.Finale, retry.Stage);
        Assert.Same(retry, retry.Apply(FinaleCompleted, attempt.Revision, 145));
        Assert.True(retry.Apply(FinaleCompleted, retry.Revision, 145).ChapterUnlocked);
    }

    [Fact]
    public void Only_the_authored_sequence_advances_and_each_result_is_consumed_once()
    {
        var story = Chapter4Story.Initial;
        Assert.Same(story, story.Apply(FinaleCompleted, story.Revision, 141));
        story = story.StartFinale(Warehouse(), true);
        var steps = new[]
        {
            (FinaleCompleted, Chapter4Stage.AwaitingNews),
            (VinceMissing, Chapter4Stage.FirstContract),
            (FirstContractSettled, Chapter4Stage.SecondContract),
            (SecondContractSettled, Chapter4Stage.Scrutiny),
            (ScrutinyContractSettled, Chapter4Stage.ArthurQuestions),
            (ArthurContractSettled, Chapter4Stage.AwaitingCall),
            (VinceCalled, Chapter4Stage.PurchaseOffered),
            (DockPurchaseConfirmed, Chapter4Stage.DockOwned),
            (VinceLost, Chapter4Stage.Complete)
        };
        foreach (var (signal, expected) in steps)
        {
            foreach (var other in Enum.GetValues<Chapter4Event>().Except(new[] { signal, FinaleFailed }))
                Assert.Same(story, story.Apply(other, story.Revision, 150));
            var before = story;
            story = story.Apply(signal, before.Revision, 150);
            Assert.Equal(expected, story.Stage);
            Assert.Equal(before.Revision + 1, story.Revision);
            Assert.True(story.ChapterUnlocked);
            Assert.Same(story, story.Apply(signal, before.Revision, 150));
            Assert.Same(story, story.Apply(signal, story.Revision, 150));
            Assert.Same(story, story.Apply(FinaleFailed, story.Revision, 150));
            Assert.Same(story, story.StartFinale(Warehouse(31), true));
        }
        Assert.True(story.NellSupportsPlayer);
        Assert.True(story.ArthurLoyaltyFractured);
        Assert.True(story.OwnsDock);
        Assert.False(story.ActingManager);
        foreach (var signal in Enum.GetValues<Chapter4Event>())
            Assert.Same(story, story.Apply(signal, story.Revision, 151));
    }
}
