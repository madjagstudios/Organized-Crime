using OrganizedCrime.Core.Time;

namespace OrganizedCrime.Model;

internal enum Chapter4Contract { Commission, Import, Specialist, Export, Bulk }

internal sealed record Chapter4TripStats(
    int Storage, int Capacity, int ProcessingHours, int TravelHours, int Reliability, int Risk,
    bool Evasion, bool Deception, bool Concealment, bool Influence)
{
    internal bool Supports(int quantity) =>
        ((Storage is 100 or 150 && Capacity is 80 or 120) ||
            // A save may contain a 200-unit manifest from the earlier pier layout.
            (Storage is 160 or 200 or 240 or 280 or 360 or 480 && Capacity == Storage)) &&
        ProcessingHours is >= 1 and <= 4 && TravelHours is 18 or 24 &&
        Reliability is 90 or 93 or 95 or 96 or 98 or 99 or 100 && Risk is 15 or 20 &&
        quantity > 0 && quantity <= Math.Min(Storage, Capacity);
}

internal static class Chapter4Contracts
{
    internal const int CommissionUnits = 40;
    internal const int FamilyRatePercent = 45;
    // Commission is always available alongside one rotating optional contract.
    public static Chapter4Contract Rotation(long now) => (now / GameClock.MinutesPerDay % 3) switch
    {
        0 => Chapter4Contract.Import,
        1 => Chapter4Contract.Specialist,
        _ => Chapter4Contract.Export
    };

    public static Chapter4Shipment? Offer(Chapter4Shipment? current, long id, Chapter4Contract kind,
        int quantity, long now, Chapter4TripStats stats)
    {
        if (current is not null && (!current.IsValid || !current.IsClosed ||
            id <= current.Id || now < current.LastMinute))
            return current;

        var offer = new Chapter4Shipment(id, kind, quantity, stats, now, now,
            FamilyRate: kind == Chapter4Contract.Bulk ? FamilyRatePercent : 0);
        return offer.IsValid ? offer : current;
    }

    internal static int WindowMinutes(Chapter4Contract kind) =>
        kind == Chapter4Contract.Specialist ? 30 * 60 : 3 * GameClock.MinutesPerDay;

    internal static int Quote(Chapter4Contract kind, int quantity) => kind switch
    {
        Chapter4Contract.Commission => 25_000,
        // Two supplied trips should pay less than importing and exporting
        // the same volume on the single ship.
        Chapter4Contract.Bulk => ExportReward(quantity) * FamilyRatePercent / 100,
        Chapter4Contract.Import => 0, // Inbound supplies are the reward.
        Chapter4Contract.Specialist => ExportReward(quantity) + 5_000,
        Chapter4Contract.Export => ExportReward(quantity),
        _ => 0
    };

    // $1,000 base × (0.6 + 40 / (100 + q)). Divide last for an exact whole-dollar floor.
    public static decimal UnitRate(int quantity) => 600m + 40_000m / (100 + quantity);
    public static int ExportReward(int quantity) => 600 * quantity + 40_000 * quantity / (100 + quantity);
}
