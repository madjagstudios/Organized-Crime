using OrganizedCrime.Model;

namespace OrganizedCrime.Runtime;

internal sealed record Chapter4Terms(Chapter4Contract Kind, int Quantity, int Reward, long Deadline);

// The office shows today's terms separately from a ship already underway.
// Reading the board cannot accept a contract, settle a trip or pay a bill.
internal sealed record Chapter4Office(Chapter4Dock Dock, Chapter4Terms Commission, Chapter4Terms Optional,
    int PurchasePrice)
{
    internal Chapter4TripStats Stats => Dock.Accounts.Stats;
    internal Chapter4Shipment? Manifest => Dock.Trip;
    internal long Invoice => Dock.Accounts.AmountDue;
    internal int ReadyToCollect => Dock.Uncollected;
    internal bool CanWait => Manifest?.CanChoose(Chapter4Choice.Wait) == true;
    internal bool CanUseInfluence => Manifest?.CanChoose(Chapter4Choice.Influence) == true;
    internal bool CanOffer => Hold is null;
    internal string? Hold => Dock.Pending is not null || Dock.Cargo is not null || Dock.Deposit is not null
        ? "Confirm the outstanding transfer before continuing."
        : ReadyToCollect > 0 ? "Collect your last payment first."
        : Manifest?.ClaimUnits > 0 ? "Make room and collect the waiting cargo."
        : Manifest is { IsClosed: false } ? "Finish or cancel the current contract first."
        : Dock.Impounded ? $"Ship impounded until day {Dock.Inquiry!.ShipReleaseDay}."
        : null;
    internal string? FederalWarning => Dock.Pressure.Tier switch
    {
        FederalTier.Case => $"Departures on hold. Quiet days remaining — {Dock.Pressure.RecoveryDaysRemaining}.",
        FederalTier.Targeted => "Federal investigators are asking about your ship.",
        FederalTier.Scrutiny => "The waterfront is drawing federal attention.",
        _ => null
    };

    internal static Chapter4Office For(Chapter4Dock dock, Chapter4Story story)
    {
        Chapter4Terms Terms(Chapter4Contract kind, int units) =>
            new(kind, units, Chapter4Contracts.Quote(kind, units),
                dock.Minute + Chapter4Contracts.WindowMinutes(kind));
        var kind = Chapter4Contracts.Rotation(dock.Minute);
        var stats = dock.Accounts.Stats;
        var available = kind == Chapter4Contract.Import ? Math.Max(0, stats.Storage - dock.Freight) : dock.Freight;
        var units = Math.Min(available, Math.Min(stats.Storage, stats.Capacity));
        return new(dock, Terms(Chapter4Contract.Commission, Chapter4Contracts.CommissionUnits),
            Terms(kind, dock.Accounts.Owned ? units : stats.Capacity),
            story.Stage == Chapter4Stage.PurchaseOffered ? Chapter4DockAccounts.PurchasePrice : 0);
    }
}
