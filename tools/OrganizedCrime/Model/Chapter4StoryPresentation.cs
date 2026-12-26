namespace OrganizedCrime.Model;

/// <summary>Read-only copy for the current objective. Waiting leaves the Chapter 3 UI alone.</summary>
internal sealed record Chapter4StoryPresentation(int Chapter, string Objective)
{
    public static Chapter4StoryPresentation? For(Chapter4Story story) => story.Stage switch
    {
        Chapter4Stage.Waiting => null,
        Chapter4Stage.Finale => new(3, "Finish Vince's warehouse order and meet him at the Dock."),
        Chapter4Stage.AwaitingNews => new(4, "Wait for news from the waterfront."),
        Chapter4Stage.FirstContract => new(4, "Vince is missing. Take charge of the Dock and stage the first order."),
        Chapter4Stage.SecondContract => new(4, "Check the ship's capacity and complete a second contract."),
        Chapter4Stage.Scrutiny => new(4, "Federal scrutiny is rising. Review the next contract at the Dock."),
        Chapter4Stage.ArthurQuestions => new(4, "Arthur doubts the family's story. Check in with him about the next job."),
        Chapter4Stage.AwaitingCall => new(4, "Answer the call from the waterfront."),
        Chapter4Stage.PurchaseOffered => new(4, "Vince says the Boss betrayed him. Nell is on your side. Review the Dock offer."),
        Chapter4Stage.DockOwned => new(4, "The Dock is yours. Meet Nell and Arthur at headquarters."),
        Chapter4Stage.Complete => new(4, "Vince is dead. Arthur has lost his best man and doubts the man who raised him."),
        _ => throw new ArgumentOutOfRangeException(nameof(story))
    };
}
