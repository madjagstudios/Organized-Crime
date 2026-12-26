namespace OrganizedCrime.Model;

[Flags]
internal enum Chapter4Upgrade
{
    None = 0,
    Storage = 1 << 0,
    StaffSlots = 1 << 1,
    Processing = 1 << 2,
    Efficiency = 1 << 3,
    Capacity = 1 << 4,
    Speed = 1 << 5,
    Reliability = 1 << 6,
    Risk = 1 << 7,
    Evasion = 1 << 8,
    Deception = 1 << 9,
    Concealment = 1 << 10,
    Influence = 1 << 11
}

internal static class Chapter4Upgrades
{
    private const Chapter4Upgrade Dock = Chapter4Upgrade.Storage | Chapter4Upgrade.StaffSlots |
        Chapter4Upgrade.Processing | Chapter4Upgrade.Efficiency;
    private const Chapter4Upgrade Ship = Chapter4Upgrade.Capacity | Chapter4Upgrade.Speed |
        Chapter4Upgrade.Reliability | Chapter4Upgrade.Risk;
    private const Chapter4Upgrade Themes = Chapter4Upgrade.Evasion | Chapter4Upgrade.Deception |
        Chapter4Upgrade.Concealment | Chapter4Upgrade.Influence;

    internal static bool Valid(Chapter4Upgrade tracks, bool ownedTripCompleted) =>
        (tracks & ~(Dock | Ship | Themes)) == 0 && (ownedTripCompleted || (tracks & Themes) == 0);

    // Zero means unavailable. Never quote a combined purchase.
    internal static int Price(Chapter4Upgrade track, bool ownedTripCompleted)
    {
        if (!Enum.IsDefined(track) || track == Chapter4Upgrade.None)
            return 0;
        if (Dock.HasFlag(track))
            return 40_000;
        if (Ship.HasFlag(track))
            return 60_000;
        return ownedTripCompleted && Themes.HasFlag(track) ? 30_000 : 0;
    }

    // Capture by value at dispatch. Roster edits and arrears only affect future trips.
    internal static Chapter4TripStats Snapshot(Chapter4Upgrade active, int clerks, int mechanics) =>
        new(active.HasFlag(Chapter4Upgrade.Storage) ? 150 : 100,
            active.HasFlag(Chapter4Upgrade.Capacity) ? 120 : 80,
            Math.Max(1, (active.HasFlag(Chapter4Upgrade.Processing) ? 3 : 4) - clerks),
            active.HasFlag(Chapter4Upgrade.Speed) ? 18 : 24,
            Math.Min(100, (active.HasFlag(Chapter4Upgrade.Reliability) ? 95 : 90) + mechanics * 3),
            active.HasFlag(Chapter4Upgrade.Risk) ? 15 : 20,
            active.HasFlag(Chapter4Upgrade.Evasion), active.HasFlag(Chapter4Upgrade.Deception),
            active.HasFlag(Chapter4Upgrade.Concealment), active.HasFlag(Chapter4Upgrade.Influence));
}
