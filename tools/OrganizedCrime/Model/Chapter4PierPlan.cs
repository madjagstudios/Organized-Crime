using static OrganizedCrime.Model.Chapter4Upgrade;

namespace OrganizedCrime.Model;

// World X/Z in the measured Northtown site. Each larger slab contains the
// previous one. The shore link is always six metres wide and eight long.
internal sealed record Chapter4PierPlan(int Level, string Name, int West, int East, int End,
    int Units, int Price, Chapter4Upgrade Includes)
{
    private static readonly Chapter4PierPlan[] Plans =
    {
        new(1, "Original Dock", -43, -35, 204, 80, 0, None),
        new(2, "Receiving pier", -48, -34, 208, 160, 600_000, Storage | Capacity),
        new(3, "Freight shed", -56, -30, 212, 240, 2_000_000, StaffSlots | Processing),
        new(4, "Engine refit", -56, -30, 212, 280, 1_500_000, Speed),
        new(5, "Shipyard", -64, -28, 214, 360, 5_500_000, Reliability | Risk),
        new(6, "Industrial terminal", -64, -28, 222, 480, 5_000_000, Efficiency)
    };

    // Container envelopes in metres. Keep the smaller ships' cargo clear of
    // the wheelhouse and the largest ship's two tiers within the crane arc.
    internal const float ContainerHeight = 2.59f;
    internal const float ContainerLength = 6.19f;
    internal float ContainerScale => Level >= 5 ? 1 : .73f;
    internal int Positions => Level >= 5 ? 8 : Level >= 3 ? 6 : 4;
    internal float ShipLength => Level >= 5 ? 26 : Level >= 3 ? 21 : 16;

    internal (float X, float H, float Z) Stow(int i, bool containers)
    {
        if (i < 0 || i >= Positions) throw new ArgumentOutOfRangeException(nameof(i));
        var height = containers ? ContainerHeight * ContainerScale : 2.24f;
        var h = 2.27f + height * (Level >= 5 ? .5f + i / 4 : .5f);
        float z = Level < 5 ? 7.6f - ShipLength / 2 + i / 2 * 4.7f :
            containers ? 9.15f - i / 2 % 2 * 6.34f : 8.7f - i / 2 % 2 * 4.7f;
        return (i % 2 == 0 ? -1.62f : 1.62f, h, z);
    }

    internal int Area => (East - West) * (End - 186) + 48;
    internal string Description => Level switch
    {
        2 => "Wider pier and extra storage",
        3 => "Loading shed, four staff slots and faster processing",
        4 => "Twin stacks and an 18-hour crossing",
        5 => "Service bay, crane and a safer, more reliable ship",
        6 => "New storage hall and lower weekly base expenses",
        _ => "Starter berth"
    };
    internal static Chapter4PierPlan For(int level) => Plans[level - 1];
    internal static bool Valid(int level, Chapter4Upgrade upgrades)
    {
        if (level is < 1 or > 6) return false;
        for (int i = 2; i <= level; ++i)
            if (!upgrades.HasFlag(For(i).Includes)) return false;
        return true;
    }

    internal int Cost(Chapter4Upgrade owned)
    {
        int price = Price;
        foreach (var track in Enum.GetValues<Chapter4Upgrade>())
            if (track != None && Includes.HasFlag(track) && owned.HasFlag(track))
                price -= Chapter4Upgrades.Price(track, true);
        return price;
    }
}
