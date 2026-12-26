using System.Text.Json.Serialization;
using OrganizedCrime.Core.Time;

namespace OrganizedCrime.Model;

internal enum FederalTier { Inactive, Active, Scrutiny, Targeted, Case }

// One ship means the two receipt IDs represent at most one outstanding trip.
// The chapter owns cargo, story eligibility and confirmed wallet effects.
internal sealed record FederalPressure(
    int Score,
    int LastDay,
    long LastDispatchedId,
    long LastResolvedId,
    bool ScriptedApplied,
    int CaseDays,
    bool InterventionUsed,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int QuietMinutes = 0)
{
    private const int Floor = 5;
    private const int CaseThreshold = 75;
    private const int IncidentEvidence = 10;
    private const int RecoveryDays = 2;
    private const int RecoveryScore = 45;
    public const int InterventionCost = 20_000;

    public static FederalPressure Initial { get; } = new(0, 0, 0, 0, false, 0, false);

    [JsonIgnore]
    public FederalTier Tier => Score switch
    {
        >= CaseThreshold => FederalTier.Case,
        >= 50 => FederalTier.Targeted,
        >= 25 => FederalTier.Scrutiny,
        >= Floor => FederalTier.Active,
        _ => FederalTier.Inactive
    };

    [JsonIgnore]
    public bool CaseActive => Tier == FederalTier.Case;

    internal int IdleHoursToDrop => Score <= Floor || CaseActive ? 0 :
        (GameClock.MinutesPerDay - QuietMinutes + 59) / 60;

    internal bool OneIncidentFromCase => WouldOpen(false);
    internal bool WouldOpen(bool influence) => !CaseActive && Score + Evidence(influence) >= CaseThreshold;
    private static int Evidence(bool influence) => influence ? IncidentEvidence / 2 : IncidentEvidence;

    [JsonIgnore]
    public int RecoveryDaysRemaining => CaseActive ? RecoveryDays - CaseDays : 0;

    [JsonIgnore]
    public bool IsValid =>
        QuietMinutes is >= 0 and < GameClock.MinutesPerDay &&
        (QuietMinutes == 0 || Score > Floor && !CaseActive) &&
        LastDay >= 0 && LastResolvedId >= 0 && LastResolvedId <= LastDispatchedId &&
        (LastDispatchedId == 0 ? Score == 0 : Score is >= Floor and <= 100 && Score % 5 == 0) &&
        (LastResolvedId != 0 || (!ScriptedApplied && Score <= Floor)) &&
        (CaseActive
            ? CaseDays is >= 0 and < RecoveryDays && (!InterventionUsed || CaseDays == 1)
            : CaseDays == 0 && !InterventionUsed);

    public FederalPressure Advance(int day) => AdvanceClock(
        (long)LastDay * GameClock.MinutesPerDay, (long)day * GameClock.MinutesPerDay);

    internal FederalPressure AdvanceClock(long from, long to)
    {
        if (!IsValid || to <= from || GameClock.Day(from) != LastDay)
            return this;
        int day = GameClock.Day(to);

        // The only ship is busy until its result is settled. Cooling during
        // a two-day voyage used to erase an entire incident before the next.
        if (!CaseActive && LastResolvedId != LastDispatchedId)
            return this with { LastDay = day };

        var elapsed = day - LastDay;
        if (elapsed < RecoveryDaysRemaining)
            return this with { LastDay = day, CaseDays = CaseDays + elapsed };

        // Case deadlines are calendar dates. A short break across midnight
        // contributes exactly as much cooling as the same break at noon.
        var quiet = CaseActive
            ? to - ((long)LastDay + RecoveryDaysRemaining) * GameClock.MinutesPerDay
            : QuietMinutes + to - from;
        int score = CaseActive ? RecoveryScore : Score;
        if (score > Floor)
            score = (int)Math.Max(Floor, score - 5L * (quiet / GameClock.MinutesPerDay));
        return this with
        {
            LastDay = day,
            Score = score,
            QuietMinutes = score > Floor ? (int)(quiet % GameClock.MinutesPerDay) : 0,
            CaseDays = 0,
            InterventionUsed = false
        };
    }

    public FederalPressure Dispatch(long shipmentId, int day)
    {
        if (!IsValid || day < LastDay || shipmentId <= LastDispatchedId || LastDispatchedId != LastResolvedId)
            return this;

        var current = Advance(day);
        if (current.CaseActive)
            return this;
        return current with { LastDispatchedId = shipmentId, Score = Math.Max(Floor, current.Score) };
    }

    public FederalPressure Resolve(long shipmentId, int day, bool scripted, bool adverse, bool influenced = false)
    {
        if (!IsValid || day < LastDay || shipmentId != LastDispatchedId || shipmentId <= LastResolvedId)
            return this;

        var current = Advance(day);
        var evidence = (scripted && !ScriptedApplied ? 20 : 0) +
            (adverse || influenced ? Evidence(influenced) : 0);
        var score = Math.Min(100, current.Score + evidence);
        return current with
        {
            LastResolvedId = shipmentId,
            Score = score,
            QuietMinutes = score >= CaseThreshold ? 0 : current.QuietMinutes,
            ScriptedApplied = ScriptedApplied || scripted
        };
    }

    public FederalPressure Intervene(int day, bool influence, bool paymentConfirmed)
    {
        if (!IsValid || day < LastDay || !CaseActive || InterventionUsed || !influence || !paymentConfirmed)
            return this;

        var current = Advance(day);
        return current.RecoveryDaysRemaining switch
        {
            2 => current with { InterventionUsed = true, CaseDays = 1 },
            1 => current with { Score = RecoveryScore, CaseDays = 0 },
            _ => this
        };
    }
}
