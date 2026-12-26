using OrganizedCrime.Model;

namespace OrganizedCrime.Tests.TestKit;

internal readonly record struct WorldInventorySnapshot(
    Dictionary<string, Dictionary<int, Release1SmallCourtesySlotSnapshot>> DropSlots,
    float CashBalance);
