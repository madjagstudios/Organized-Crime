using OrganizedCrime.Model;
using Xunit;
using static OrganizedCrime.Model.Chapter4Event;

namespace OrganizedCrime.Tests;

public sealed class Chapter4StoryPresentationTests
{
    [Fact]
    public void No_spoilers_and_no_management_until_the_disappearance()
    {
        var waiting = Chapter4StoryPresentation.For(Chapter4Story.Initial);
        Assert.Null(waiting);
        var story = Chapter4Story.Initial.StartFinale(Chapter4StoryTests.Warehouse(), true);
        var finale = Chapter4StoryPresentation.For(story)!;
        Assert.Equal(3, finale.Chapter);
        Assert.Contains("Vince", finale.Objective);
        var failed = story.Apply(FinaleFailed, story.Revision, 141);
        Assert.Null(Chapter4StoryPresentation.For(failed));
        story = story.Apply(FinaleCompleted, story.Revision, 142);
        Assert.False(story.ActingManager);
        Assert.Equal(4, Chapter4StoryPresentation.For(story)!.Chapter);

        foreach (var step in new[] { VinceMissing, FirstContractSettled, SecondContractSettled,
            ScrutinyContractSettled, ArthurContractSettled })
        {
            story = story.Apply(step, story.Revision, 143);
            var card = Chapter4StoryPresentation.For(story)!;
            Assert.True(story.ActingManager);
            Assert.False(story.OwnsDock);
            Assert.False(story.NellSupportsPlayer);
            Assert.False(story.ArthurLoyaltyFractured);
            Assert.DoesNotContain("Boss", card.Objective);
            Assert.DoesNotContain("dies", card.Objective);
            Assert.Equal(card, Chapter4StoryPresentation.For(story));
        }
        var revealed = story.Apply(VinceCalled, story.Revision, 144);
        Assert.True(revealed.ActingManager);
        Assert.True(revealed.NellSupportsPlayer);
        Assert.False(revealed.OwnsDock);
        Assert.Contains("Boss", Chapter4StoryPresentation.For(revealed)!.Objective);
        var owned = revealed.Apply(DockPurchaseConfirmed, revealed.Revision, 145);
        Assert.False(owned.ActingManager);
        Assert.True(owned.OwnsDock);
        Assert.False(owned.ArthurLoyaltyFractured);
        var end = owned.Apply(VinceLost, owned.Revision, 146);
        Assert.Contains("Arthur", Chapter4StoryPresentation.For(end)!.Objective);
        Assert.True(end.ArthurLoyaltyFractured);
    }
}
