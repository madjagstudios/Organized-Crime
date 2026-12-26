namespace OrganizedCrime.Model;

// These states describe story milestones only. A trip, wallet or presentation
// callback must first be reconciled by its owner before reporting a result.
internal enum Chapter4Stage
{
    // Version 1 stores names and validates revisions against these step counts.
    Waiting = 0,
    Finale = 1,
    AwaitingNews = 2,
    FirstContract = 3,
    SecondContract = 4,
    Scrutiny = 5,
    ArthurQuestions = 6,
    AwaitingCall = 7,
    PurchaseOffered = 8,
    DockOwned = 9,
    Complete = 10
}

internal enum Chapter4Event
{
    FinaleFailed,
    FinaleCompleted,
    VinceMissing,
    FirstContractSettled,
    SecondContractSettled,
    ScrutinyContractSettled,
    ArthurContractSettled,
    VinceCalled,
    DockPurchaseConfirmed,
    VinceLost
}

internal sealed record Chapter4Story
{
    // Provisional playtest values. Purchase age is measured in chapter days.
    private const int OwnershipDays = 21;
    private const int RequiredDemands = 3;
    private const int RetryDays = 2;

    private Chapter4Story() { }

    public static Chapter4Story Initial { get; } = new();
    public Chapter4Stage Stage { get; private init; }
    public long Revision { get; private init; }
    internal int LastChangedDay { get; private init; }

    // Each failed attempt adds Start + Fail. A new attempt must wait two days.
    // The first failure itself has no preceding cooldown.
    internal static Chapter4Story? Restore(Chapter4Stage stage, long revision, int day)
    {
        if (!Enum.IsDefined(stage) || revision <= 0 || day < 0)
            return null;
        var extraSteps = revision - (int)stage;
        if (extraSteps < 0 || extraSteps % 2 != 0)
            return null;
        var retries = extraSteps / 2 - (stage == Chapter4Stage.Waiting ? 1 : 0);
        if (retries > day / RetryDays)
            return null;
        return new Chapter4Story { Stage = stage, Revision = revision, LastChangedDay = day };
    }

    public bool ChapterUnlocked => Stage is not (Chapter4Stage.Waiting or Chapter4Stage.Finale);
    public bool OwnsDock => Stage is Chapter4Stage.DockOwned or Chapter4Stage.Complete;
    public bool ActingManager => ChapterUnlocked && Stage != Chapter4Stage.AwaitingNews && !OwnsDock;
    public bool NellSupportsPlayer => Stage == Chapter4Stage.PurchaseOffered || OwnsDock;
    public bool ArthurLoyaltyFractured => Stage == Chapter4Stage.Complete;

    // The caller confirms settled live ownership. An offer alone can still fall through.
    public Chapter4Story StartFinale(Chapter3State source, bool warehouseReady)
    {
        if (Stage != Chapter4Stage.Waiting || !warehouseReady ||
            source.WarehouseOffer is not { Purchased: true, PurchasedDay: int purchased } ||
            source.ChapterDayAt(source.LastProcessedElapsedDay) is not int day ||
            day - purchased < OwnershipDays || source.DemandsCompleted < RequiredDemands ||
            source.Ledger.HasOpenMakeGood || source.Cuts.Entries.Any(c => c.Status == Chapter3WeeklyCutStatus.Due) ||
            source.ActiveDemand is not null || source.JobBoard.ActiveJob is not null)
            return this;

        // Returning to Waiting after a failure is the only retry path.
        if (Revision != 0 && source.LastProcessedElapsedDay - LastChangedDay < RetryDays)
            return this;

        return Advance(Chapter4Stage.Finale, source.LastProcessedElapsedDay);
    }

    // Bind a result to the revision that requested it. An old finale success
    // must never satisfy a new attempt, even when the stage is identical.
    public Chapter4Story Apply(Chapter4Event result, long expectedRevision, int elapsedDay)
    {
        if (expectedRevision != Revision || elapsedDay < LastChangedDay)
            return this;

        var next = (Stage, result) switch
        {
            (Chapter4Stage.Finale, Chapter4Event.FinaleFailed) => Chapter4Stage.Waiting,
            (Chapter4Stage.Finale, Chapter4Event.FinaleCompleted) => Chapter4Stage.AwaitingNews,
            (Chapter4Stage.AwaitingNews, Chapter4Event.VinceMissing) => Chapter4Stage.FirstContract,
            (Chapter4Stage.FirstContract, Chapter4Event.FirstContractSettled) => Chapter4Stage.SecondContract,
            (Chapter4Stage.SecondContract, Chapter4Event.SecondContractSettled) => Chapter4Stage.Scrutiny,
            (Chapter4Stage.Scrutiny, Chapter4Event.ScrutinyContractSettled) => Chapter4Stage.ArthurQuestions,
            (Chapter4Stage.ArthurQuestions, Chapter4Event.ArthurContractSettled) => Chapter4Stage.AwaitingCall,
            (Chapter4Stage.AwaitingCall, Chapter4Event.VinceCalled) => Chapter4Stage.PurchaseOffered,
            (Chapter4Stage.PurchaseOffered, Chapter4Event.DockPurchaseConfirmed) => Chapter4Stage.DockOwned,
            (Chapter4Stage.DockOwned, Chapter4Event.VinceLost) => Chapter4Stage.Complete,
            _ => Stage
        };
        return next == Stage ? this : Advance(next, elapsedDay);
    }

    private Chapter4Story Advance(Chapter4Stage next, int elapsedDay) =>
        this with { Stage = next, LastChangedDay = elapsedDay, Revision = Revision + 1 };
}
