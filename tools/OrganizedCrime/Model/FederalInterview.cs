namespace OrganizedCrime.Model;

internal enum FederalAnswer { Waiting, Backed, Alone, Signed }

internal sealed record FederalInterview(Guid Employee, FederalAnswer Answer = FederalAnswer.Waiting,
    int Day = 0, int Trust = 0,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    bool Supported = false)
{
    internal long ReturnDay => (long)Day + 1;
    // A trusted witness shortens the wait, never the crew's availability.
    internal long Deadline => (long)Day + (Trust == 2 ? 3 : 4);
    internal bool Pending(int day) => Answer == FederalAnswer.Backed && day >= Day && day < Deadline;
    internal bool Due(int day) => Pending(day) && day >= ReturnDay;
    internal bool NeedsSupport => Answer == FederalAnswer.Alone && Trust < 0 && !Supported;
    internal long ResumeDay => NeedsSupport ? (long)Day + 1 - Trust : 0;

    internal FederalInterview Decide(FederalAnswer answer, int day, int score) =>
        this with { Answer = answer, Day = day,
            Trust = Math.Clamp(score + (answer == FederalAnswer.Backed ? 1 : -1), -2, 2) };

    internal bool ValidFor(bool visited, int opened, int today, long? release = null) =>
        Employee != Guid.Empty && Enum.IsDefined(Answer) && Trust is >= -2 and <= 2 &&
        (!Supported || Answer == FederalAnswer.Alone && Trust is -1 or 0) &&
        (Answer == FederalAnswer.Waiting ? !visited && Day == 0 && Trust == 0 :
            visited && Day >= opened && Day < (release ?? (long)opened + 3) && Day <= today &&
            (Answer != FederalAnswer.Signed || today >= ReturnDay));
}

// Recent hires by stable ID. A bounded immutable list keeps value equality
// across the sidecar's compare-and-commit round trip.
internal sealed record FederalTrust(Guid Employee, int Score, long Resume, FederalTrust? Prior)
{
    internal FederalTrust? Find(Guid id) => Employee == id ? this : Prior?.Find(id);

    internal bool Valid(int day)
    {
        var seen = new HashSet<Guid>();
        for (var p = this; p != null; p = p.Prior)
            if (!seen.Add(p.Employee) || seen.Count > 16 || p.Employee == Guid.Empty ||
                p.Score is < -2 or > 2 || p.Resume < 0 || p.Resume > (long)day + 3 ||
                p.Resume != 0 && p.Score >= 0) return false;
        return true;
    }

    internal FederalTrust? Except(Guid id, int limit = 15) => limit == 0 ? null :
        Employee == id ? Prior?.Except(id, limit) : this with { Prior = Prior?.Except(id, limit - 1) };
}
