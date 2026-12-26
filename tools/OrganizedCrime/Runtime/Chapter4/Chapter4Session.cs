using OrganizedCrime.Core.Time;
using OrganizedCrime.Model;
using OrganizedCrime.Persistence;

namespace OrganizedCrime.Runtime;

internal sealed record Chapter4Employee(Guid Id, string Name, string Employer, string Job, string? Hold,
    string? PropertyCode = null)
{
    internal bool Available => Hold == null;
    internal bool Handler => Job == "Handler";
}

internal interface IChapter4Staff
{
    IReadOnlyList<Chapter4Employee> Employees();
}

// Commands are bound to one loaded office view. Reopen after every accepted
// command. A stale callback cannot act on the next trip or on a retry.
internal sealed partial class Chapter4Session
{
    private readonly Chapter4StateStore _store;
    private readonly Chapter4SaveEnvelope? _view;
    private readonly Chapter4Dock _dock;
    private readonly long _now;
    private Chapter4Story Story => _view!.Story;
    internal long Minute => _now;
    // Refresh the saved tier at a mid-day drop without writing every minute.
    internal bool PressureChanged => Ready && _view!.Dock is { } dock && dock.Pressure.Score != _dock.Pressure.Score;
    internal Chapter4SaveEnvelope? Snapshot { get; }

    internal Chapter4Session(Chapter4StateStore store, long minute)
    {
        _store = store;
        _now = minute;
        var view = store.Load().Envelope;
        _dock = view?.Dock ?? Chapter4Dock.Initial;
        if (view is null || !Chapter4Dock.ValidMinute(minute) ||
            minute < _dock.Minute || GameClock.Day(minute) < view.Story.LastChangedDay)
            return;
        Snapshot = view;
        if (view.PendingObjective is not null) return;
        _view = view;
        if (_dock.Pending is null && _dock.Cargo is null && _dock.Deposit is null)
            _dock = _dock.Advance(minute);
    }

    private bool Ready => _view is not null && _dock.Pending is null && _dock.Cargo is null && _dock.Deposit is null;
    internal Chapter4Office? Office => _view is not null && (Story.ActingManager || Story.OwnsDock)
        ? Chapter4Office.For(_dock, Story) : null;
    private bool Commit(Chapter4Dock next, Chapter4Event? result = null)
    {
        if (!Ready) return false;
        var story = result.HasValue ? Story.Apply(result.Value, Story.Revision, next.Day) : Story;
        if (result.HasValue && story == Story || next == _view!.Dock && story == Story) return false;
        return Save(story, next);
    }

    private bool Save(Chapter4Story story, Chapter4Dock next) =>
        _store.TryCommit(_view!, story, next with { Version = _dock.Version + 1 });

    internal bool Start(Chapter3State source, bool ownershipSettled, bool siteReady,
        Chapter3DemandProductType product, string productId)
    {
        if (!Ready || !siteReady || string.IsNullOrWhiteSpace(productId) ||
            !Enum.IsDefined(product) || source.PlayerId != _view!.PlayerId ||
            source.LastProcessedElapsedDay != _dock.Day) return false;
        var started = Story.StartFinale(source, ownershipSettled);
        return started != Story && Save(started, _dock with { Order = new(product, false, productId) });
    }

    private bool OrderOpen => Ready && _dock.Order is not null && _dock.Day - Story.LastChangedDay <= 4;

    internal bool Visit(bool atVerifiedSite) =>
        atVerifiedSite && OrderOpen && !_dock.Order!.Visited &&
        Commit(_dock with { Order = _dock.Order with { Visited = true } });

    internal bool RecordProduction(long revision, string productId, int units)
    {
        if (!OrderOpen || Story.Revision != revision || _dock.Order is not { Visited: true } order ||
            order.ProductId is null || order.ProductId != productId || units <= 0 || order.Produced >= order.Quantity)
            return false;
        var credit = Math.Min(units, order.Quantity - order.Produced);
        return Commit(_dock with { Order = order with { Produced = order.Produced + credit } });
    }

    // The separate finale handover supplies its confirmed revision and quantity.
    // Neither weekly demand completions nor UI refreshes are delivery receipts.
    internal bool Deliver(long revision, Chapter3DemandProductType product, int quantity) =>
        OrderOpen && Story.Revision == revision && _dock.Order is { Visited: true } order &&
        order.Product == product && quantity == order.Quantity && order.Produced == quantity &&
        Commit(_dock with { Order = null }, Chapter4Event.FinaleCompleted);

    internal bool News() => Commit(_dock, Chapter4Event.VinceMissing);
    internal bool PromiseArthur() => Ready && Story.Stage == Chapter4Stage.ArthurQuestions &&
        !_dock.Promised && Commit(_dock with { Promised = true });
    internal bool Call() => Commit(_dock, Chapter4Event.VinceCalled);
    internal bool TellArthur() => Ready && Story.Stage == Chapter4Stage.PurchaseOffered &&
        _dock.Promised && !_dock.ToldArthur && Commit(_dock with { ToldArthur = true });
    internal bool Loss() => Commit(_dock with { ArthurConfides = _dock.ToldArthur }, Chapter4Event.VinceLost);

    internal bool Offer(Chapter4Contract kind, int quantity, bool authored)
    {
        if (!Ready || Office is not { CanOffer: true } ||
            (kind is not (Chapter4Contract.Commission or Chapter4Contract.Bulk) && kind != Chapter4Contracts.Rotation(_now)) ||
            (kind == Chapter4Contract.Bulk && (!Story.OwnsDock ||
                quantity != Math.Min(_dock.Accounts.Stats.Capacity, _dock.Accounts.Stats.Storage))) ||
            (kind == Chapter4Contract.Commission && quantity != Chapter4Contracts.CommissionUnits) ||
            authored && (kind != Chapter4Contract.Commission || NextAssignment() is null))
            return false;
        var last = _dock.Trip;
        var trip = Chapter4Contracts.Offer(last, (last?.Id ?? 0) + 1, kind, quantity, _now, _dock.Accounts.Stats);
        return trip is not null && trip != last && Commit(_dock with { Trip = trip, Authored = authored });
    }

    private Chapter4Event? NextAssignment() => Story.Stage switch
    {
        Chapter4Stage.FirstContract => Chapter4Event.FirstContractSettled,
        Chapter4Stage.SecondContract => Chapter4Event.SecondContractSettled,
        Chapter4Stage.Scrutiny => Chapter4Event.ScrutinyContractSettled,
        Chapter4Stage.ArthurQuestions => Chapter4Event.ArthurContractSettled,
        _ => null
    };

    private bool ChangeTrip(Chapter4Shipment? trip) =>
        Ready && trip is not null && trip != _dock.Trip &&
        Commit(_dock with { Trip = trip, Delivery = Chapter4Delivery.None });

    internal bool StartDelivery(Chapter4Delivery who) =>
        Ready && _dock.CanLoad && _dock.Delivery == Chapter4Delivery.None &&
        (who == Chapter4Delivery.Player || who == Chapter4Delivery.Crew && _dock.Accounts.LoaderReady) &&
        !_dock.Trip!.TooLateToDepart(_now, _dock.Accounts.Stats) &&
        Commit(_dock with { Delivery = who });

    internal bool StopDelivery() => Ready && _dock.Delivery != Chapter4Delivery.None &&
        Commit(_dock with { Delivery = Chapter4Delivery.None });

    internal bool HandToLoader() => Ready && _dock.Delivery == Chapter4Delivery.Player &&
        _dock.Accounts.LoaderReady && _dock.CanLoad && !_dock.Trip!.TooLateToDepart(_now, _dock.Accounts.Stats) &&
        Commit(_dock with { Delivery = Chapter4Delivery.Crew });

    internal bool UnloadAtBerth(Chapter4Delivery who)
    {
        if (!Ready || who == Chapter4Delivery.None || who != _dock.Delivery || !_dock.CanLoad ||
            who == Chapter4Delivery.Crew && !_dock.Accounts.LoaderReady ||
            _dock.Trip is not { } trip || trip.TooLateToDepart(_now, _dock.Accounts.Stats)) return false;
        var next = trip.StageCargo(trip.Kind, _dock.Batch, _now);
        if (next == trip) return false;
        return Commit(_dock with
        {
            Trip = next,
            Accounts = who == Chapter4Delivery.Crew ? _dock.Accounts.RecordLoading() : _dock.Accounts,
            Freight = trip.Supplied ? _dock.Freight : _dock.Freight - _dock.Batch,
            Delivery = who == Chapter4Delivery.Crew && next.Stage == Chapter4ShipmentStage.Accepted
                ? who : Chapter4Delivery.None
        });
    }

    internal bool Accept() => ChangeTrip(_dock.Trip?.Accept(_now));
    internal bool Cancel() => ChangeTrip(_dock.Trip?.Cancel(_now));
    internal bool StageSupplied(int units) => _dock.Delivery == Chapter4Delivery.None && _dock.Trip is { Supplied: true } trip &&
        ChangeTrip(trip.StageCargo(trip.Kind, units, _now));
    internal bool WithdrawSupplied(int units) => _dock.Trip is { Supplied: true } trip &&
        ChangeTrip(trip.Withdraw(units, 0, _now));

    internal Chapter4Shipment QuoteDeparture(Chapter4Shipment trip, int localCost)
    {
        if (Story.Stage != Chapter4Stage.Complete || _dock.Authored || trip.Kind == Chapter4Contract.Import)
            return trip;
        var accounts = _dock.Accounts;
        int points = 0;
        if (accounts.Crew is { } crew && _dock.Inquiry?.Loyalty is { } staff)
        {
            for (int slot = 1; slot <= accounts.StaffSlots; ++slot)
                if ((crew.Paused & (1 << (slot - 1))) == 0 && staff.Find(crew.At(slot)) is { } worker)
                    points += worker.Score;
        }
        return trip with { LocalCost = _dock.LocalRate(localCost), CrewRate = Math.Clamp(points * 5, -10, accounts.BonusesPaused ? 0 : 10) };
    }

    internal bool Dispatch(int riskRoll, int reliabilityRoll, int localCost = 0)
    {
        if (!Ready || _dock.Trip is not { } trip || _dock.Impounded || _dock.Pressure.CaseActive) return false;
        var sailing = trip.Dispatch(_now, riskRoll, reliabilityRoll, _dock.Accounts.Stats);
        if (sailing == trip) return false;
        sailing = QuoteDeparture(sailing, localCost);
        if (!sailing.IsValid) return false;
        var pressure = _dock.Pressure.Dispatch(trip.Id, _dock.Day);
        return pressure != _dock.Pressure &&
            Commit(_dock with { Trip = sailing, Pressure = pressure, Accounts = _dock.Accounts.RecordDeparture() });
    }

    internal bool Tick()
    {
        if (!Ready || _view!.Dock is null) return false;
        if (_dock.Order is not null && !OrderOpen)
            return Commit(_dock with { Order = null }, Chapter4Event.FinaleFailed);
        if (_dock.Trip is { } trip)
        {
            var next = trip.Advance(_now);
            if (next != trip) return Resolve(next);
        }
        return Commit(_dock);
    }

    internal bool AtRisk => Ready && Story.Stage == Chapter4Stage.Complete && _dock.Accounts.Owned &&
        !_dock.Authored && _dock.Pressure.OneIncidentFromCase;

    internal Chapter4Shipment Preview(Chapter4Shipment trip, Chapter4Choice choice)
    {
        var next = trip.Decide(choice, _now);
        return CaseFor(choice) && trip.CanChoose(choice) ? next.ApplySeizure(major: true) : next;
    }

    internal bool CaseFor(Chapter4Choice choice) => AtRisk && _dock.Pressure.WouldOpen(choice == Chapter4Choice.Influence);

    internal bool Choose(Chapter4Choice choice, Func<IReadOnlyList<FederalAddress>>? properties = null) =>
        Ready && _dock.Trip is { } trip && trip.CanChoose(choice) && Resolve(Preview(trip, choice), properties);

    internal bool UpdateOrder(long shipment, FederalOrder expected, FederalOrder next) =>
        Ready && _dock.Inquiry is { } file && file.Shipment == shipment && file.Order == expected &&
        expected.Allows(next) && next.ValidFor(file.PreviousCases) &&
        Commit(_dock with { Inquiry = file with { Order = next } });

    internal bool CheckIn(string code) => Ready && _dock.Inquiry is { } file && file.Holds(code, _dock.Day) &&
        file.Site(code)?.Report?.Interview == null &&
        Commit(_dock with { Inquiry = file.Visit(code, _dock.Day) });

    internal bool Answer(long shipment, string code, FederalAnswer answer)
    {
        if (!Ready || _dock.Inquiry is not { } file || file.Shipment != shipment) return false;
        var next = file.Answer(code, _dock.Day, answer);
        return next != file && Commit(_dock with { Inquiry = next });
    }

    internal bool FileRaid(long shipment, string code, FederalRaidReport report)
    {
        if (!Ready || _dock.Inquiry is not { } file || file.Shipment != shipment) return false;
        var next = file.Record(code, _dock.Day, report);
        return next != file && Commit(_dock with { Inquiry = next });
    }

    private bool Resolve(Chapter4Shipment next, Func<IReadOnlyList<FederalAddress>>? properties = null)
    {
        if (next == _dock.Trip) return false;
        if (!next.IsSettled) return ChangeTrip(next);
        var assignment = _dock.Authored ? NextAssignment() : null;
        var pressure = _dock.Pressure.Resolve(next.Id, _dock.Day,
            assignment == Chapter4Event.ScrutinyContractSettled, next.Adverse, next.Choice == Chapter4Choice.Influence);
        if (pressure == _dock.Pressure) return false;
        var inquiry = AtRisk && pressure.CaseActive
            ? FederalInquiry.Issue(next, _dock.Day, properties?.Invoke().Select(x => x.Notice) ??
                Array.Empty<FederalNotice>(), _dock.Inquiry)
            : _dock.Inquiry;
        return Commit(_dock with
        {
            Trip = next, Pressure = pressure.CaseActive && inquiry?.Order?.Lethal == true
                ? pressure with { Score = 100 } : pressure, Uncollected = next.Reward, Inquiry = inquiry,
            Accounts = next.Succeeded ? _dock.Accounts.CompleteOwnedTrip() : _dock.Accounts
        }, next.Succeeded ? assignment : null);
    }

    private bool ChangeStaff(Chapter4DockAccounts accounts) =>
        accounts != _dock.Accounts && (_dock.Delivery != Chapter4Delivery.Crew || accounts.Loaders > 0) &&
        Commit(_dock with { Accounts = accounts });
    internal IReadOnlyList<Chapter4Employee> Roster(IChapter4Staff staff) =>
        staff.Employees().Select(e => e with { Hold = StaffHold(e) }).ToArray();

    private string? StaffHold(Chapter4Employee person)
    {
        if (_dock.Inquiry is { Order: { } order } file)
        {
            if (order.Confiscated(person.PropertyCode)) return "Property seized. Buy it back at the entrance.";
            if (order.Employee?.Id == person.Id && _dock.Day < (long)file.Opened + order.CustodyDays)
                return $"Federal custody until day {(long)file.Opened + order.CustodyDays}";
        }
        if (_dock.Inquiry?.Holds(person.PropertyCode, _dock.Day) == true) return "Federal review at home property";
        if (_dock.Inquiry?.Loyalty?.Find(person.Id) is { } trust && trust.Resume > _dock.Day)
            return $"Lost trust. Refuses Dock shifts until day {trust.Resume}";
        return person.Hold;
    }

    internal string TrustLabel(Guid id) => _dock.Inquiry?.Loyalty?.Find(id) is { } hire
        ? $"   /   Trust {hire.Score:+0;-0;0}" : "";

    internal bool StartShift(int slot, Guid id, IChapter4Staff staff) =>
        Roster(staff).Count(e => e.Id == id && e.Available) == 1 &&
        ChangeStaff(_dock.Accounts.StartShift(slot, id));

    // No employee is created, dismissed or matched by name. An anonymous old
    // shift ends without consuming the next batch or erasing outstanding bills.
    internal bool SyncStaff(IReadOnlyList<Chapter4Employee> staff)
    {
        var accounts = _dock.Accounts;
        if (!Ready || !accounts.Owned || accounts.StaffCount == 0) return false;
        if (accounts.Crew is not { } crew)
        {
            for (var i = 1; i <= accounts.StaffSlots; ++i) accounts = accounts.Release(i);
            return Commit(_dock with { Accounts = accounts, Delivery = _dock.Delivery == Chapter4Delivery.Crew
                ? Chapter4Delivery.None : _dock.Delivery });
        }
        int paused = 0;
        for (var slot = 1; slot <= accounts.StaffSlots; slot++)
        {
            var id = crew.At(slot);
            if (id == Guid.Empty) continue;
            var person = staff.FirstOrDefault(e => e.Id == id);
            if (person == null || StaffHold(person) != null || slot == accounts.LoaderSlot && !person.Handler)
                paused |= 1 << (slot - 1);
        }
        return paused != crew.Paused && ChangeStaff(accounts with { Crew = crew with { Paused = paused } });
    }

    internal bool Assign(int slot, Chapter4Role role) => ChangeStaff(_dock.Accounts.Assign(slot, role));
    internal bool Release(int slot) => ChangeStaff(_dock.Accounts.Release(slot));
}
