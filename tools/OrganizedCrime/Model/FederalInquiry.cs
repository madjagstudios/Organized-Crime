using OrganizedCrime.Core.Time;
using System.Text.Json.Serialization;

namespace OrganizedCrime.Model;

// A completed scene leaves a short record. No live NPC references, movement
// orders, or additional seizures are ever restored from this receipt.
internal sealed record FederalRaidReport(string? Witness,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool StorageInspected = false,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] FederalInterview? Interview = null)
{
    internal bool Valid => Witness is null ? Interview == null : !string.IsNullOrWhiteSpace(Witness) && Witness.Length <= 32 &&
        Witness.All(c => !char.IsControl(c) && c is not ('<' or '>'));
}

// Ownership and the position of an entrance are always read again in town.
internal sealed record FederalNotice(string Code, string Name, bool Visited = false,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] FederalRaidReport? Report = null)
{
    internal bool Valid => Code is { Length: > 0 and <= 80 } && !Code.Equals("rv", StringComparison.OrdinalIgnoreCase) &&
        Code.All(c => char.IsLetterOrDigit(c) || c is '_' or '-') &&
        !string.IsNullOrWhiteSpace(Name) && Name.Length <= 48 &&
        Name.All(c => !char.IsControl(c) && c is not ('<' or '>')) && Report is not { Valid: false };
}

internal enum FederalImpound { Legacy, Held, Paid }

internal enum PriorReview { None, Visited, Missed, Signed, Alone, Unsigned }

// One case per settlement. This is a receipt, never an instruction to
// confiscate inventory on a later load. A new case replaces the old file.
internal sealed record FederalInquiry(long Shipment, int Opened, int Cash, int Units,
    FederalNotice? First, FederalNotice? Second,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] FederalTrust? Loyalty = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int PreviousCases = 0,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] PriorReview History = PriorReview.None,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] FederalImpound Impound = FederalImpound.Legacy,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] FederalOrder? Order = null)
{
    // Old receipts keep their original terms. A review can expire without a
    // reachable address, so neither a missing property nor an empty wallet traps a save.
    internal static int Days(int prior) => prior switch { 0 => 7, 1 => 10, _ => 14 };
    internal long ShipReleaseDay => (long)Opened + Days(PreviousCases);
    internal bool Held(int day) => Impound == FederalImpound.Held && day < ShipReleaseDay;
    internal int ReleaseFee => (PreviousCases switch { 0 => 150_000, 1 => 300_000, _ => 500_000 }) +
        (Disposition() is PriorReview.Missed or PriorReview.Unsigned or PriorReview.Alone ? 100_000 : 0);
    internal int QuoteRelease(int day) => Held(day) && day >= Opened && !Open(day) ? ReleaseFee : 0;

    internal long ReleaseDay => (long)Opened + (History switch
    {
        PriorReview.Signed => 2,
        PriorReview.Missed or PriorReview.Unsigned => 4,
        _ => 3
    });

    // Keep a single disposition, not a chain of receipts or live NPC handles.
    private PriorReview Disposition()
    {
        if (First is { Visited: false } || Second is { Visited: false }) return PriorReview.Missed;
        var a = First?.Report?.Interview?.Answer;
        var b = Second?.Report?.Interview?.Answer;
        if (a == FederalAnswer.Backed || b == FederalAnswer.Backed) return PriorReview.Unsigned;
        if (a == FederalAnswer.Alone || b == FederalAnswer.Alone) return PriorReview.Alone;
        if (a == FederalAnswer.Signed || b == FederalAnswer.Signed) return PriorReview.Signed;
        return PriorReview.Visited;
    }

    internal string Agent(FederalNotice notice) => notice.Code == First?.Code ? "Agent Vale" : "Agent Reed";
    internal FederalNotice? Next(int day) => day < Opened || day >= ReleaseDay ? null :
        First is { Visited: false } ? First : Second is { Visited: false } ? Second : null;
    internal FederalNotice? FollowUp(int day)
    {
        var first = First?.Report?.Interview;
        var second = Second?.Report?.Interview;
        if (first?.Pending(day) != true) return second?.Pending(day) == true ? Second : null;
        return second?.Pending(day) == true && second.Day < first.Day ? Second : First;
    }
    internal bool AtDoor(FederalNotice site, int day) =>
        Holds(site.Code, day) || site.Report?.Interview?.Due(day) == true;

    internal bool Open(int day) => Next(day) != null || FollowUp(day) != null;
    internal bool Holds(string? code, int day) => code != null && Next(day) != null &&
        (First is { Visited: false } a && a.Code == code || Second is { Visited: false } b && b.Code == code);
    internal FederalInquiry Visit(string code, int day)
    {
        if (!Holds(code, day) || Site(code)?.Report?.Interview != null) return this;
        return First?.Code == code ? this with { First = First with { Visited = true } } :
            this with { Second = Second! with { Visited = true } };
    }

    internal FederalNotice? Site(string code) => First?.Code == code ? First : Second?.Code == code ? Second : null;

    internal FederalInquiry Answer(string code, int day, FederalAnswer answer)
    {
        var site = Site(code);
        if (site?.Report?.Interview is not { } question) return this;
        var trust = Loyalty;
        if (answer == FederalAnswer.Signed && question.Due(day))
            question = question with { Answer = answer };
        else if (answer is FederalAnswer.Backed or FederalAnswer.Alone &&
            question.Answer == FederalAnswer.Waiting && Holds(code, day))
        {
            int score = trust?.Find(question.Employee)?.Score ?? 0;
            question = question.Decide(answer, day, score);
            trust = new(question.Employee, question.Trust, question.ResumeDay, trust?.Except(question.Employee));
        }
        else return this;
        var result = site with { Visited = true, Report = site.Report with { Interview = question } };
        return this with { First = site == First ? result : First, Second = site == Second ? result : Second, Loyalty = trust };
    }

    internal const int SupportPerHire = 12000;
    internal int SupportCost => (First?.Report?.Interview?.NeedsSupport == true ? SupportPerHire : 0) +
        (Second?.Report?.Interview?.NeedsSupport == true ? SupportPerHire : 0);

    // Tie compensation to the named statements in this receipt. A replay
    // cannot improve the same worker twice or reimburse a different case.
    internal FederalInquiry Support()
    {
        var trust = Loyalty;
        FederalNotice? Pay(FederalNotice? site)
        {
            if (site?.Report?.Interview is not { NeedsSupport: true } q) return site;
            var helped = q with { Supported = true, Trust = q.Trust + 1 };
            trust = new(q.Employee, helped.Trust, 0, trust?.Except(q.Employee));
            return site with { Report = site.Report with { Interview = helped } };
        }
        var first = Pay(First);
        var second = Pay(Second);
        return this with { First = first, Second = second, Loyalty = trust };
    }

    internal bool Interviewed(Guid id) =>
        First?.Report?.Interview?.Employee == id || Second?.Report?.Interview?.Employee == id;

    internal FederalInquiry Record(string code, int day, FederalRaidReport report)
    {
        if (!Holds(code, day) || !report.Valid || report.Interview?.ValidFor(false, Opened, day) == false) return this;
        // A transferred employee can be present at both doors. The second
        // statement is still recorded, but earns no second trust decision.
        if (report.Interview is { } q && Interviewed(q.Employee)) report = report with { Interview = null };
        if (First?.Code == code && First.Report == null) return this with { First = First with { Report = report } };
        if (Second?.Code == code && Second.Report == null) return this with { Second = Second with { Report = report } };
        return this;
    }

    internal static FederalInquiry Issue(Chapter4Shipment trip, int day, IEnumerable<FederalNotice> owned,
        FederalInquiry? previous)
    {
        var sites = owned.Where(x => x.Valid && !x.Visited && x.Report == null).GroupBy(x => x.Code, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() == 1).Select(group => group.Single())
            .OrderByDescending(x => x.Code == "oc_fishwarehouse")
            .ThenBy(x => x.Code, StringComparer.Ordinal).ToList();
        var first = sites.FirstOrDefault();
        var others = sites.Skip(1).ToList();
        // Follow a different secondary address on successive visits.
        var next = others.FindIndex(x => x.Code == previous?.Second?.Code) + 1;
        var second = others.Count == 0 ? null : others[next % others.Count];
        return new(trip.Id, day, trip.SeizedCash, trip.SeizedUnits, first, second, previous?.Loyalty,
            previous == null ? 0 : Math.Min(previous.PreviousCases + 1, 999),
            previous?.Disposition() ?? PriorReview.None, FederalImpound.Held,
            FederalOrder.Issue(previous, first, second));
    }

    private bool ValidResponse(FederalNotice? notice, int day)
    {
        if (notice?.Report?.Interview is not { } q) return true;
        if (!q.ValidFor(notice.Visited, Opened, day, ReleaseDay)) return false;
        if (q.Answer == FederalAnswer.Waiting) return true;
        var hire = Loyalty?.Find(q.Employee);
        return hire != null && hire.Score == q.Trust && hire.Resume == q.ResumeDay;
    }

    internal bool ValidFor(Chapter4Dock dock)
    {
        // Once another trip starts, only the receipt remains. Bound it by
        // the largest specialist payout including the maximum crew bonus.
        int capacity = Chapter4PierPlan.For(6).Units;
        int maxCash = Impound == FederalImpound.Legacy ? 200_000 :
            Chapter4Contracts.Quote(Chapter4Contract.Specialist, capacity) * 110 / 100 * 4 / 5;
        int maxUnits = Impound == FederalImpound.Legacy ? capacity / 2 : capacity * 4 / 5;
        if (Order != null && (Impound == FederalImpound.Legacy || !Order.ValidFor(PreviousCases)) ||
            Shipment <= 0 || Shipment > dock.Pressure.LastResolvedId ||
            PreviousCases is < 0 or > 999 || PreviousCases >= Shipment ||
            !Enum.IsDefined(Impound) || Impound == FederalImpound.Paid && Open(dock.Day) ||
            Held(dock.Day) && dock.Trip?.Id != Shipment ||
            !Enum.IsDefined(History) || (PreviousCases == 0) != (History == PriorReview.None) ||
            Opened < dock.Accounts.PurchaseDay || Opened > dock.Day ||
            First is { Valid: false } || Second is { Valid: false } ||
            Loyalty?.Valid(dock.Day) == false ||
            !ValidResponse(First, dock.Day) || !ValidResponse(Second, dock.Day) ||
            First?.Report?.Interview is { } first && Second?.Report?.Interview?.Employee == first.Employee ||
            Second != null && (First == null || string.Equals(First.Code, Second.Code, StringComparison.OrdinalIgnoreCase)) ||
            Cash < 0 || Cash > maxCash || Units < 0 || Units > maxUnits || Cash > 0 && Units > 0 ||
            dock.Trip is not { } trip || trip.Id < Shipment) return false;
        if (dock.Pressure.CaseActive && (Shipment != dock.Pressure.LastResolvedId ||
            dock.Day - Opened > dock.Pressure.CaseDays)) return false;
        if (trip.Id != Shipment) return true;
        // A later claim updates LastMinute. The settlement still falls
        // between the actual arrival and that last recorded action.
        if (Opened < GameClock.Day(trip.Arrival) || Opened > GameClock.Day(trip.LastMinute) ||
            !trip.Claimed && Opened != GameClock.Day(trip.LastMinute)) return false;
        return !dock.Authored && trip.Incident && trip.SeizedCash == Cash && trip.SeizedUnits == Units &&
            trip == trip.ApplySeizure(Impound != FederalImpound.Legacy);
    }
}
