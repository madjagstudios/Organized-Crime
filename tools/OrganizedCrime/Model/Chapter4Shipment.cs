using System.Text.Json.Serialization;
using OrganizedCrime.Core.Time;

namespace OrganizedCrime.Model;

internal enum Chapter4ShipmentStage { Offered, Accepted, Staged, Underway, Decision, Settled, Cancelled, Expired }
internal enum Chapter4Choice { None, Wait, Partial, Deception, Influence }

// All times are whole canonical game minutes. This record describes entitlements only.
// The caller must independently confirm each external transfer before committing it.
internal sealed record Chapter4Shipment(
    long Id, Chapter4Contract Kind, int Quantity, Chapter4TripStats Stats, long OfferedAt, long LastMinute,
    Chapter4ShipmentStage Stage = Chapter4ShipmentStage.Offered, int Staged = 0,
    long DepartedAt = 0, long Arrival = 0, int RiskRoll = -1, int ReliabilityRoll = -1,
    Chapter4Choice Choice = Chapter4Choice.None, bool Claimed = false,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int FamilyRate = 0,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool Seized = false,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int LocalCost = 0,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int CrewRate = 0,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool MajorSeizure = false)
{
    private const int DelayHours = 6;
    private const long MaxMinute = ((long)int.MaxValue + 1) * GameClock.MinutesPerDay - 1;

    [JsonIgnore] public long Deadline => OfferedAt + Chapter4Contracts.WindowMinutes(Kind);
    [JsonIgnore] public bool Supplied => Kind is Chapter4Contract.Commission or Chapter4Contract.Import or Chapter4Contract.Bulk;
    [JsonIgnore] public bool Dispatched => Arrival > 0;
    [JsonIgnore] public bool Incident => Dispatched && RiskRoll < Stats.Risk;
    [JsonIgnore] public int? DelayPreviewHours => Dispatched && Stats.Evasion ? Delay : null;
    [JsonIgnore] public bool IsSettled => Stage == Chapter4ShipmentStage.Settled;
    [JsonIgnore] public bool IsClosed => (IsSettled || Stage is Chapter4ShipmentStage.Cancelled
        or Chapter4ShipmentStage.Expired) && ClaimUnits == 0;

    // Waiting spends six hours of contract slack, never time spent away from the prompt.
    [JsonIgnore] public bool Succeeded => IsSettled &&
        Arrival + (Choice == Chapter4Choice.Wait ? DelayHours * 60 : 0) <= Deadline;
    [JsonIgnore] public bool Adverse => IsSettled && Incident && Choice != Chapter4Choice.Influence;
    // Existing saves have no rate. Honor the original whole-dollar quote
    // through acceptance, arrival, partial payment and receipt recovery.
    [JsonIgnore] public int QuotedReward => Kind != Chapter4Contract.Bulk ? Chapter4Contracts.Quote(Kind, Quantity) :
        FamilyRate == 0 ? Chapter4Contracts.ExportReward(Quantity) * 5 / 8 :
            Chapter4Contracts.ExportReward(Quantity) * FamilyRate / 100;
    // Only the new settlement is exposed. Never debit the player or touch
    // already stored cargo, previous wallet credits or cancelled orders.
    // Rates are fixed at departure. A change in police standing, crew or
    // wallet during the voyage cannot alter a confirmed or pending transfer.
    internal int DeparturePay => QuotedReward * (100 - LocalCost + CrewRate) / 100;
    private int Gross => Succeeded ? DeparturePay * CompletionPercent / 100 : 0;
    private int Inbound => Succeeded && Kind == Chapter4Contract.Import ? Math.Max(1, Quantity * CompletionPercent / 100) : 0;
    internal static int SeizurePercent(bool concealed) => concealed ? 40 : 80;
    private int Loss(int amount) => !Seized ? 0 : MajorSeizure
        ? amount * SeizurePercent(Stats.Concealment) / 100
        : amount / (Stats.Concealment ? 4 : 2);
    [JsonIgnore] public int SeizedCash => Loss(Gross);
    [JsonIgnore] public int SeizedUnits => Loss(Inbound);
    [JsonIgnore] public int Reward => Gross - SeizedCash;
    [JsonIgnore] public int ClaimUnits => Claimed ? 0 : Entitlement;

    internal Chapter4Shipment ApplySeizure(bool major = false)
    {
        if (!Incident || !Succeeded) return this;
        var seized = this with { Seized = true, MajorSeizure = major };
        return seized.SeizedCash + seized.SeizedUnits > 0 ? seized : this;
    }

    private int Delay => ReliabilityRoll >= Stats.Reliability ? DelayHours : 0;
    private int CompletionPercent => Choice switch
    {
        Chapter4Choice.Partial => Stats.Concealment ? 80 : 50,
        Chapter4Choice.Influence => 90,
        _ => 100
    };

    // A blocked return or inbound delivery remains on this manifest until confirmed.
    // Family-provided tokens can never be withdrawn into a player's inventory.
    private int Entitlement => Stage switch
    {
        Chapter4ShipmentStage.Settled when Succeeded => Inbound - SeizedUnits,
        Chapter4ShipmentStage.Cancelled or Chapter4ShipmentStage.Expired or Chapter4ShipmentStage.Settled =>
            Supplied ? 0 : Staged,
        _ => 0
    };

    [JsonIgnore]
    public bool IsValid
    {
        get
        {
            if (Id <= 0 || !Enum.IsDefined(Kind) || Stats is null || !Stats.Supports(Quantity) ||
                MajorSeizure && !Seized || Seized && (!Succeeded || !Incident || SeizedCash + SeizedUnits == 0) ||
                LocalCost is not (0 or 5 or 10 or 15 or 20) || CrewRate is not (-10 or -5 or 0 or 5 or 10) ||
                (LocalCost != 0 || CrewRate != 0) && (!Dispatched || Kind == Chapter4Contract.Import) ||
                FamilyRate != 0 && (Kind != Chapter4Contract.Bulk || FamilyRate != Chapter4Contracts.FamilyRatePercent) ||
                Staged < 0 || Staged > Quantity || OfferedAt < 0 || LastMinute < OfferedAt ||
                LastMinute > MaxMinute || Deadline > MaxMinute || (Claimed && Entitlement == 0))
                return false;

            if (!Dispatched)
            {
                if (Arrival != 0 || DepartedAt != 0 || RiskRoll != -1 || ReliabilityRoll != -1 ||
                    Choice != Chapter4Choice.None)
                    return false;
                return Stage switch
                {
                    Chapter4ShipmentStage.Offered => Staged == 0 && LastMinute == OfferedAt,
                    Chapter4ShipmentStage.Accepted => Staged < Quantity && LastMinute <= Deadline,
                    Chapter4ShipmentStage.Staged => Staged == Quantity && LastMinute <= Deadline,
                    Chapter4ShipmentStage.Cancelled => Claimed || LastMinute <= Deadline,
                    Chapter4ShipmentStage.Expired => LastMinute > Deadline,
                    _ => false
                };
            }

            if (Staged != Quantity || DepartedAt < OfferedAt || DepartedAt > Deadline ||
                LastMinute < DepartedAt || Arrival > MaxMinute ||
                RiskRoll is < 0 or >= 100 || ReliabilityRoll is < 0 or >= 100 ||
                Arrival != DepartedAt + (Stats.ProcessingHours + Stats.TravelHours + Delay) * 60)
                return false;

            return Stage switch
            {
                Chapter4ShipmentStage.Underway => LastMinute == DepartedAt && Choice == Chapter4Choice.None,
                Chapter4ShipmentStage.Decision => LastMinute >= Arrival && Incident && Choice == Chapter4Choice.None,
                Chapter4ShipmentStage.Settled => LastMinute >= Arrival &&
                    (Incident ? Allowed(Choice) : Choice == Chapter4Choice.None),
                _ => false
            };
        }
    }

    private bool CanAct(long now) => now >= LastMinute && now <= MaxMinute && IsValid;

    public Chapter4Shipment Accept(long now) =>
        Stage == Chapter4ShipmentStage.Offered && CanAct(now) && now <= Deadline
            ? this with { Stage = Chapter4ShipmentStage.Accepted, LastMinute = now } : this;

    public Chapter4Shipment StageCargo(Chapter4Contract kind, int units, long now)
    {
        if (Stage != Chapter4ShipmentStage.Accepted || kind != Kind || !CanAct(now) ||
            now > Deadline || units <= 0 || units > Quantity - Staged)
            return this;

        return this with
        {
            Staged = Staged + units, LastMinute = now,
            Stage = Staged + units == Quantity ? Chapter4ShipmentStage.Staged : Chapter4ShipmentStage.Accepted
        };
    }

    public Chapter4Shipment Withdraw(int units, int freeSpace, long now) =>
        Stage is Chapter4ShipmentStage.Accepted or Chapter4ShipmentStage.Staged &&
        CanAct(now) && now <= Deadline && units > 0 && units <= Staged && (Supplied || freeSpace >= units)
            ? this with { Stage = Chapter4ShipmentStage.Accepted, Staged = Staged - units, LastMinute = now }
            : this;

    private bool BeforeDeparture => Stage is Chapter4ShipmentStage.Offered or Chapter4ShipmentStage.Accepted
        or Chapter4ShipmentStage.Staged;

    public Chapter4Shipment Cancel(long now) =>
        BeforeDeparture && CanAct(now) && now <= Deadline
            ? this with { Stage = Chapter4ShipmentStage.Cancelled, LastMinute = now } : this;

    // A random delay can still cost the reward. Never commit the ship to
    // a trip that cannot finish even with a perfect reliability roll.
    internal bool TooLateToDepart(long now, Chapter4TripStats stats) =>
        BeforeDeparture && Deadline - now < (stats.ProcessingHours + stats.TravelHours) * 60;

    public Chapter4Shipment Dispatch(long now, int riskRoll, int reliabilityRoll, Chapter4TripStats? stats = null)
    {
        stats ??= Stats;
        if (Stage != Chapter4ShipmentStage.Staged || !CanAct(now) || !stats.Supports(Quantity) ||
            TooLateToDepart(now, stats) || riskRoll is < 0 or >= 100 || reliabilityRoll is < 0 or >= 100)
            return this;

        var delay = reliabilityRoll >= stats.Reliability ? DelayHours : 0;
        var arrival = now + (stats.ProcessingHours + stats.TravelHours + delay) * 60;
        return arrival > MaxMinute ? this : this with
        {
            Stage = Chapter4ShipmentStage.Underway, DepartedAt = now, Arrival = arrival, LastMinute = now,
            Stats = stats, RiskRoll = riskRoll, ReliabilityRoll = reliabilityRoll
        };
    }

    public Chapter4Shipment Advance(long now)
    {
        if (!CanAct(now))
            return this;
        if (BeforeDeparture && now > Deadline)
            return this with { Stage = Chapter4ShipmentStage.Expired, LastMinute = now };
        if (Stage != Chapter4ShipmentStage.Underway || now < Arrival)
            return this;
        return this with
        {
            Stage = Incident ? Chapter4ShipmentStage.Decision : Chapter4ShipmentStage.Settled,
            LastMinute = now
        };
    }

    private bool Allowed(Chapter4Choice choice) => choice switch
    {
        Chapter4Choice.Wait or Chapter4Choice.Partial => true,
        Chapter4Choice.Deception => Stats.Deception,
        Chapter4Choice.Influence => Stats.Influence,
        _ => false
    };

    public bool CanChoose(Chapter4Choice choice) =>
        Stage == Chapter4ShipmentStage.Decision && IsValid && Allowed(choice);

    public Chapter4Shipment Decide(Chapter4Choice choice, long now) =>
        CanChoose(choice) && now >= LastMinute && now <= MaxMinute
            ? this with { Stage = Chapter4ShipmentStage.Settled, Choice = choice, LastMinute = now }
            : this;

    public Chapter4Shipment Claim(int freeSpace, long now) =>
        CanAct(now) && ClaimUnits > 0 && freeSpace >= ClaimUnits
            ? this with { Claimed = true, LastMinute = now } : this;
}
