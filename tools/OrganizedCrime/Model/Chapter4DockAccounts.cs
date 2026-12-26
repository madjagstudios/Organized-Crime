using System.Text.Json.Serialization;

namespace OrganizedCrime.Model;

internal enum Chapter4Role { Empty, Unassigned, Clerk, Mechanic, Loader }

// GUIDs are the only persisted links to employees. Availability is refreshed
// from the current property roster before offering any work.
internal sealed record Chapter4Crew(Guid First = default, Guid Second = default,
    Guid Third = default, Guid Fourth = default, int Paused = 0)
{
    internal Guid At(int slot) => slot switch
    {
        1 => First, 2 => Second, 3 => Third, 4 => Fourth, _ => Guid.Empty
    };

    internal Chapter4Crew Set(int slot, Guid id)
    {
        var next = this with { Paused = Paused & ~(1 << (slot - 1)) };
        return slot switch
        {
            1 => next with { First = id }, 2 => next with { Second = id },
            3 => next with { Third = id }, 4 => next with { Fourth = id }, _ => this
        };
    }

    internal bool Contains(Guid id) => First == id || Second == id || Third == id || Fourth == id;

    internal bool Valid(int occupied)
    {
        if ((Paused & ~occupied) != 0) return false;
        for (int i = 1; i <= 4; ++i)
        {
            var id = At(i);
            if ((id != Guid.Empty) != ((occupied & 1 << (i - 1)) != 0)) return false;
            for (int j = 1; j < i; ++j)
                if (id != Guid.Empty && At(j) == id) return false;
        }
        return true;
    }
}

// Pure ledger. Only the owner of a reconciled payment may pass a confirmed amount.
// Advance to the current elapsed day before changing rates, payroll or staff.
internal sealed record Chapter4DockAccounts(
    int PurchaseDay = -1,
    int LastDay = -1,
    int PaidWeeks = 0,
    int UnpaidStaffWeeks = 0,
    int DiscountedWeeks = 0,
    int CommittedSlots = 0,
    bool OwnedTripCompleted = false,
    Chapter4Upgrade Upgrades = Chapter4Upgrade.None,
    Chapter4Role Slot1 = Chapter4Role.Empty,
    Chapter4Role Slot2 = Chapter4Role.Empty,
    Chapter4Role Slot3 = Chapter4Role.Empty,
    Chapter4Role Slot4 = Chapter4Role.Empty,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int Expansions = 0,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] Chapter4Crew? Crew = null)
{
    public const int PurchasePrice = 500_000;
    public const int WeeklyWage = 2_000;
    private const int BaseCost = 12_000;
    private const int Saving = BaseCost / 10;
    private const int Week = 7;
    private const int GraceDays = 2;

    public static Chapter4DockAccounts Initial { get; } = new();

    [JsonIgnore] public bool Owned => PurchaseDay >= 0;
    [JsonIgnore] public int StaffSlots => Upgrades.HasFlag(Chapter4Upgrade.StaffSlots) ? 4 : 2;
    [JsonIgnore] public int StaffCount => 4 - Count(Chapter4Role.Empty);
    [JsonIgnore] public int WeeklyCost => Owned ? BaseCost - (Efficient ? Saving : 0) + WeeklyWage * Billable : 0;
    [JsonIgnore] public long AmountDue => (long)UnpaidWeeks * BaseCost +
        (long)UnpaidStaffWeeks * WeeklyWage - (long)DiscountedWeeks * Saving;
    internal long NextBillingDay => PurchaseDay + (PaidWeeks + 1L) * Week;
    [JsonIgnore] public long AmountDueDay => UnpaidWeeks == 0 ? 0 : NextBillingDay;
    [JsonIgnore] public bool BonusesPaused => UnpaidWeeks > 0 && LastDay > AmountDueDay + GraceDays;
    internal long GraceDaysLeft => Math.Max(0, AmountDueDay + GraceDays - LastDay);
    internal int PierLevel => Expansions + 1;
    internal int Loaders => Count(Chapter4Role.Loader);
    internal int LoaderSlot
    {
        get
        {
            for (int i = 1; i <= StaffSlots; ++i)
                if (RoleAt(i) == Chapter4Role.Loader) return i;
            return 0;
        }
    }
    internal bool LoaderReady => LoaderSlot > 0 && Active(LoaderSlot);
    private bool Active(int slot) => ((Crew?.Paused ?? 0) & 1 << (slot - 1)) == 0;
    private int Working(Chapter4Role role)
    {
        int total = 0;
        for (int i = 1; i <= StaffSlots; ++i)
            if (RoleAt(i) == role && Active(i)) total++;
        return total;
    }
    internal int StorageLimit => !Owned ? 0 : Math.Max(Chapter4PierPlan.For(PierLevel).Units,
        Upgrades.HasFlag(Chapter4Upgrade.Storage) ? 150 : 100);
    [JsonIgnore] public Chapter4TripStats Stats
    {
        get
        {
            if (BonusesPaused) return Chapter4Upgrades.Snapshot(Chapter4Upgrade.None, 0, 0);
            var stats = Chapter4Upgrades.Snapshot(Upgrades, Working(Chapter4Role.Clerk), Working(Chapter4Role.Mechanic));
            return PierLevel == 1 ? stats : stats with { Storage = StorageLimit, Capacity = StorageLimit };
        }
    }

    private bool Efficient => Upgrades.HasFlag(Chapter4Upgrade.Efficiency);
    private int CompletedWeeks => (LastDay - PurchaseDay) / Week;
    private int UnpaidWeeks => CompletedWeeks - PaidWeeks;
    // Legacy paid slots keep their committed charges. Native wages stay with the employer.
    private int Billable => System.Numerics.BitOperations.PopCount((uint)((Crew == null ? Roster : 0) | CommittedSlots));
    private int Roster => (Slot1 == 0 ? 0 : 1) | (Slot2 == 0 ? 0 : 2) |
        (Slot3 == 0 ? 0 : 4) | (Slot4 == 0 ? 0 : 8);

    public Chapter4DockAccounts RecordDeparture() => !Owned || BonusesPaused || Crew != null ? this :
        this with { CommittedSlots = CommittedSlots | Roster };

    internal Chapter4DockAccounts RecordLoading()
    {
        if (Crew != null) return this;
        for (int slot = 1; slot <= StaffSlots; ++slot)
            if (RoleAt(slot) == Chapter4Role.Loader)
                return this with { CommittedSlots = CommittedSlots | (1 << (slot - 1)) };
        return this;
    }

    [JsonIgnore]
    public bool IsValid => !Owned ? this == Initial :
        LastDay >= PurchaseDay && Chapter4Upgrades.Valid(Upgrades, OwnedTripCompleted) &&
        (Expansions == 0 || OwnedTripCompleted) && Chapter4PierPlan.Valid(PierLevel, Upgrades) &&
        CommittedSlots >= 0 && CommittedSlots < (1 << StaffSlots) &&
        (Crew == null || Crew.Valid(Roster)) && Loaders <= 1 && Enum.IsDefined(Slot1) && Enum.IsDefined(Slot2) && Enum.IsDefined(Slot3) && Enum.IsDefined(Slot4) &&
        (StaffSlots == 4 || (Slot3 == Chapter4Role.Empty && Slot4 == Chapter4Role.Empty)) &&
        PaidWeeks >= 0 && PaidWeeks <= CompletedWeeks &&
        UnpaidStaffWeeks >= 0 && UnpaidStaffWeeks <= UnpaidWeeks * StaffSlots &&
        DiscountedWeeks >= 0 && DiscountedWeeks <= UnpaidWeeks && (Efficient || DiscountedWeeks == 0);

    public Chapter4DockAccounts Purchase(Chapter4Story story, int day, long confirmedPayment) =>
        this == Initial && story.Stage == Chapter4Stage.PurchaseOffered && day >= story.LastChangedDay &&
        confirmedPayment == PurchasePrice ? this with { PurchaseDay = day, LastDay = day } : this;

    public Chapter4DockAccounts CompleteOwnedTrip() =>
        Owned && !OwnedTripCompleted ? this with { OwnedTripCompleted = true } : this;

    public int UpgradePrice(Chapter4Upgrade upgrade) =>
        !Owned || Upgrades.HasFlag(upgrade) ? 0 : Chapter4Upgrades.Price(upgrade, OwnedTripCompleted);

    public Chapter4DockAccounts Buy(Chapter4Upgrade upgrade, long confirmedPayment) =>
        confirmedPayment > 0 && confirmedPayment == UpgradePrice(upgrade)
            ? this with { Upgrades = Upgrades | upgrade } : this;

    // Charge current staff plus slots used on departures this week. On a time
    // skip the remaining weeks only include staff still on the roster.
    public Chapter4DockAccounts Advance(int day)
    {
        if (!Owned || day <= LastDay)
            return this;

        int paidSlots = Crew == null ? StaffCount : 0;
        var weeks = (day - PurchaseDay) / Week - CompletedWeeks;
        return this with
        {
            LastDay = day,
            CommittedSlots = weeks > 0 ? 0 : CommittedSlots,
            UnpaidStaffWeeks = UnpaidStaffWeeks + weeks * paidSlots + (weeks > 0 ? Billable - paidSlots : 0),
            DiscountedWeeks = DiscountedWeeks + (Efficient ? weeks : 0)
        };
    }

    // A receipt for an earlier week cannot clear a later invoice at the same price.
    public Chapter4DockAccounts Pay(long confirmedPayment, long expectedAmountDueDay) =>
        confirmedPayment > 0 && confirmedPayment == AmountDue && expectedAmountDueDay == AmountDueDay
            ? this with { PaidWeeks = CompletedWeeks, UnpaidStaffWeeks = 0, DiscountedWeeks = 0 }
            : this;

    public Chapter4Role RoleAt(int slot) => slot switch
    {
        1 => Slot1,
        2 => Slot2,
        3 => Slot3,
        4 => Slot4,
        _ => Chapter4Role.Empty
    };

    internal Chapter4DockAccounts StartShift(int slot, Guid id) =>
        Owned && slot >= 1 && slot <= StaffSlots && RoleAt(slot) == Chapter4Role.Empty &&
        id != Guid.Empty && (Crew == null ? Roster == 0 : !Crew.Contains(id))
            ? SetRole(slot, Chapter4Role.Unassigned) with { Crew = (Crew ?? new()).Set(slot, id) } : this;

    public Chapter4DockAccounts Hire(int slot) =>
        Crew == null && Owned && slot >= 1 && slot <= StaffSlots && RoleAt(slot) == Chapter4Role.Empty
            ? SetRole(slot, Chapter4Role.Unassigned) : this;

    public Chapter4DockAccounts Assign(int slot, Chapter4Role role) =>
        role != Chapter4Role.Empty && (role != Chapter4Role.Loader || Loaders == 0) &&
        Enum.IsDefined(role) && RoleAt(slot) != Chapter4Role.Empty &&
        RoleAt(slot) != role ? SetRole(slot, role) : this;

    public Chapter4DockAccounts Release(int slot) =>
        RoleAt(slot) != Chapter4Role.Empty ? SetRole(slot, Chapter4Role.Empty) with { Crew = Crew?.Set(slot, Guid.Empty) } : this;

    private Chapter4DockAccounts SetRole(int slot, Chapter4Role role) => slot switch
    {
        1 => this with { Slot1 = role },
        2 => this with { Slot2 = role },
        3 => this with { Slot3 = role },
        4 => this with { Slot4 = role },
        _ => this
    };

    private int Count(Chapter4Role role) =>
        (Slot1 == role ? 1 : 0) + (Slot2 == role ? 1 : 0) +
        (Slot3 == role ? 1 : 0) + (Slot4 == role ? 1 : 0);
}
