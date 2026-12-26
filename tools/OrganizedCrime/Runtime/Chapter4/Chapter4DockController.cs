using OrganizedCrime.Core.Time;
using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime.Release1.World;

namespace OrganizedCrime.Runtime;

internal sealed record FederalAddress(FederalNotice Notice, Release1WorldPoint Door);

internal sealed record FederalRaidSite(long Shipment, FederalNotice Notice, Release1WorldPoint Door)
{
    // One scene even where two eligible street entrances overlap.
    internal static FederalRaidSite? Nearby(FederalInquiry file, IReadOnlyList<FederalAddress> owned,
        Release1WorldPoint player, int? day = null)
    {
        FederalRaidSite? nearest = null;
        float distance = 17 * 17;
        foreach (var notice in new[] { file.First, file.Second })
        {
            if (notice == null || (day is int today ? !file.AtDoor(notice, today) : notice.Visited) ||
                owned.Count(a => a.Notice.Code == notice.Code) != 1) continue;
            var door = owned.First(a => a.Notice.Code == notice.Code).Door;
            var dx = door.X - player.X;
            var dz = door.Z - player.Z;
            var square = dx * dx + dz * dz;
            if (!(square < distance && Math.Abs(door.Y - player.Y) < 4)) continue;
            distance = square;
            nearest = new(file.Shipment, notice, door);
        }
        return nearest;
    }
}

// OC-42's observed entrance and the scene root are distinct. Check both so a
// different building, a moved map or another floor cannot activate the desk.
internal sealed record Chapter4Site(Release1WorldPoint Root, Release1WorldPoint Door, Release1WorldPoint Player)
{
    internal const string Path = "Map/Hyland Point/Region_Northtown/Small warehouse";
    internal IChapter4Staff? Staff { get; init; }
    internal Func<IReadOnlyList<FederalAddress>>? Properties { get; init; }
    internal bool AtNotice(FederalNotice? notice, IReadOnlyList<FederalAddress> addresses, bool followUp = false)
    {
        if (notice == null || notice.Visited != followUp || addresses.Count(a => a.Notice.Code == notice.Code) != 1)
            return false;
        var door = addresses.First(a => a.Notice.Code == notice.Code).Door;
        return Near(Player, door.X, door.Y, door.Z, 3.5f);
    }
    internal IChapter4Inventory? Inventory { get; init; }
    internal bool Loading { get; init; }
    internal bool FamilyDesk { get; init; }
    internal bool NeedsLanding => Loading && Valid && Player.Y is > -4 and < 1 &&
        (Player.X is >= -42 and <= -36 && Player.Z is >= 178 and <= 186 ||
         Player.X is >= -64 and <= -28 && Player.Z is >= 186 and <= 222);
    internal static bool CanUseSlot(string? folder, bool hostOwned)
    {
        if (!hostOwned || string.IsNullOrWhiteSpace(folder) || !System.IO.Path.IsPathFullyQualified(folder) ||
            !LocalPressureHostIdentity.TryGetCanonicalHostIdentity(folder, out _)) return false;
        var name = System.IO.Path.GetFileName(System.IO.Path.TrimEndingDirectorySeparator(folder));
        return int.TryParse(name.AsSpan("SaveGame_".Length), System.Globalization.NumberStyles.None,
            System.Globalization.CultureInfo.InvariantCulture, out var number) && number > 0;
    }

    internal static bool SameSlot(string? selected, string? current)
    {
        if (string.IsNullOrWhiteSpace(selected) || string.IsNullOrWhiteSpace(current) ||
            !System.IO.Path.IsPathFullyQualified(selected) || !System.IO.Path.IsPathFullyQualified(current))
            return false;
        static string Full(string value) =>
            System.IO.Path.TrimEndingDirectorySeparator(System.IO.Path.GetFullPath(value));
        return string.Equals(Full(selected), Full(current), OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
    }
    internal bool Valid => Near(Root, -29, -4, 170, 0.5f) &&
        Near(Door, -33.514f, -4, 171.593f, 0.6f) &&
        float.IsFinite(Player.X) && float.IsFinite(Player.Y) && float.IsFinite(Player.Z);

    internal bool AtGate => Valid && Player.X < -33.45f && Near(Player, -33.95f, -2.946f, 171.597f, 3f);
    // The street door and the computer are on opposite sides of the wall.
    // Limit the interaction to the office side of both the wall and partition.
    internal bool AtOfficeDesk => Valid && Player.X is > -33.37f and < -30.58f &&
        Player.Z > 169.55f && Near(Player, -32.77f, -4.04f, 171.15f, 2.05f);
    internal bool AtBerth(int level) => Valid && Near(Player, Chapter4PierPlan.For(level).West + 1.8f,
        -2.93f, 201, 2.1f);
    internal bool AtHq(IChapter3ProductionDemandWorld? world) => Valid && world is not null &&
        world.TryReadHqDoor(out var x, out var y, out var z) && Near(Player, x, y, z, 3f);

    private static bool Near(Release1WorldPoint p, float x, float y, float z, float radius)
    {
        var dx = p.X - x;
        var dz = p.Z - z;
        return Math.Abs(p.Y - y) <= Math.Min(2f, radius) && dx * dx + dz * dz <= radius * radius;
    }
}

// The engine polls this controller, never the GUI draw pass. Every command
// rechecks host, scene, proximity, clock and save version before it acts.
internal sealed class Chapter4DockController
{
    private enum Location { Away, Gate, Headquarters, OfficeDesk, Berth, FamilyDesk, FirstReview, SecondReview, Seized }
    internal OfficeDesktop? Desktop { get; init; }
    internal Func<FederalRaidSite?, string?>? RaidActivity { get; init; }
    private readonly Chapter4RuntimeService _service;
    private readonly Func<Chapter4Site?> _site;
    private readonly Func<IChapter3WarehouseAcquisition?> _ownership;
    private readonly Func<IChapter3ProductionDemandWorld?> _products;
    private readonly IGameTimeWorld _clock;
    private readonly IWalletWorld _wallet;
    private readonly Func<int> _roll;
    private readonly Action<string> _warn;
    private readonly Chapter4Production _production = new();
    private readonly Chapter4Menu _menu = new() { Physical = true };
    private long _generation;
    private long _presentedMinute;
    internal Chapter4Dock? Waterfront { get; private set; }
    internal FederalRaidSite? RaidSite { get; private set; }
    internal Chapter4Site? LoadingSite { get; private set; }
    private Location _location;
    private bool _notice;
    private (long Shipment, int Fee)? _releaseQuote;
    private FederalTitle? _purchaseQuote;

    internal bool UpdateOrder(long shipment, FederalOrder expected, FederalOrder next)
    {
        if (_service.OpenSession(_clock)?.UpdateOrder(shipment, expected, next) != true) return false;
        Refresh();
        return true;
    }
    private bool _faulted;
    internal Release1DecisionPromptCard? Card { get; private set; }
    internal Chapter4Reminder? Reminder { get; private set; }

    internal bool ClockChanged()
    {
        return _clock.TryReadCanonicalTotalMinutes(out var minutes) != Release1SmallCourtesyWorldReadStatus.Ready ||
            !double.IsFinite(minutes) || (long)minutes != _presentedMinute;
    }

    internal void Dismiss()
    {
        _generation++;
        Card = null;
        _releaseQuote = null;
        _purchaseQuote = null;
        _notice = false;
        _menu.Reset();
        Desktop?.Reset();
    }

    internal Chapter4DockController(Chapter4RuntimeService service, Func<Chapter4Site?> site,
        Func<IChapter3WarehouseAcquisition?> ownership, Func<IChapter3ProductionDemandWorld?> products,
        IGameTimeWorld clock, IWalletWorld wallet, Func<int> roll, Action<string> warn)
    {
        _service = service;
        _site = site;
        _ownership = ownership;
        _products = products;
        _clock = clock;
        _wallet = wallet;
        _roll = roll;
        _warn = warn;
    }

    internal void LeaveScene()
    {
        Reset();
        // An ordinary refresh during loading keeps the temporary landing alive.
        // A scene boundary must drop that site and all its scene adapters.
        LoadingSite = null;
        _menu.LeaveScene();
    }

    internal void Reset()
    {
        Dismiss();
        _purchaseQuote = null;
        Reminder = null;
        Waterfront = null;
        RaidSite = null;
        _location = Location.Away;
        _production.Reset();
        _service.SetSiteVerified(false);
    }

    private Chapter4Session? Read(out Location location)
    {
        RaidSite = null;
        location = Location.Away;
        var site = _site();
        LoadingSite = site is { NeedsLanding: true } ? site : null;
        if (site is not { Valid: true, Loading: false }) return null;
        _service.SetSiteVerified(true);
        if (site.FamilyDesk && Desktop?.Inside == true) location = Location.FamilyDesk;
        var session = _service.OpenSession(_clock);
        if (session?.Snapshot is not { } saved) return null;
        _menu.Inventory = site.Inventory;
        _menu.StaffSource = site.Staff;
        _menu.Properties = site.Properties;
        _menu.LocalCost = Desktop == null ? null : Desktop.LocalCost;
        if (site.Staff != null && saved.Dock?.Accounts.StaffCount > 0 && session.SyncStaff(site.Staff.Employees()))
        {
            session = _service.OpenSession(_clock);
            if (session?.Snapshot is not { } refreshed) return null;
            saved = refreshed;
        }
        if (location == Location.FamilyDesk) return session;
        if (site.AtGate) location = Location.Gate;
        else if (saved.Dock is { } dock && (dock.Delivery == Chapter4Delivery.Player || dock.Impounded)
            && site.AtBerth(dock.Accounts.PierLevel))
            location = Location.Berth;
        else if (site.AtOfficeDesk && saved.Story.Stage >= Chapter4Stage.FirstContract && saved.Dock is not null)
            location = Location.OfficeDesk;
        else if (saved.Story.Stage is Chapter4Stage.Waiting or Chapter4Stage.DockOwned or Chapter4Stage.Complete &&
            site.AtHq(_products())) location = Location.Headquarters;
        else if (site.Properties != null && saved.PendingObjective == null &&
            session.Office?.Dock is { ReviewsOpen: true, Pending: null, Cargo: null, Deposit: null, Inquiry: { } file })
        {
            var addresses = site.Properties();
            RaidSite = FederalRaidSite.Nearby(file, addresses, site.Player, GameClock.Day(session.Minute));
            if (RaidSite?.Notice is { } door && site.AtNotice(door, addresses, door.Visited))
                location = door == file.First ? Location.FirstReview : Location.SecondReview;
        }
        if (location == Location.Away && session.Office?.Dock is
            { Inquiry.Order.Title: { } title, Pending: null, Cargo: null, Deposit: null } &&
            site.Properties != null && site.AtNotice(title.Site, site.Properties()))
            location = Location.Seized;
        return session;
    }

    internal bool FileRaid(FederalRaidSite site, FederalRaidReport report)
    {
        var session = Read(out _);
        return session != null && RaidSite == site &&
            session.FileRaid(site.Shipment, site.Notice.Code, report);
    }

    internal void Refresh()
    {
        try
        {
            var session = Read(out var location);
            if (session?.Snapshot is not { } saved)
            {
                // Before the warehouse chapter there is no Dock save or session.
                if (location == Location.FamilyDesk && Desktop != null &&
                    _clock.TryReadCanonicalTotalMinutes(out var minutes) == Release1SmallCourtesyWorldReadStatus.Ready &&
                    double.IsFinite(minutes) && minutes >= 0 && minutes < long.MaxValue)
                {
                    if (_location != location) Dismiss();
                    _location = location;
                    Reminder = null;
                    _presentedMinute = (long)minutes;
                    var generation = ++_generation;
                    Card = Desktop.Build(true, _presentedMinute, null, null, _wallet, null,
                        action =>
                        {
                            if (generation != _generation) return false;
                            var valid = Read(out var here) == null && here == Location.FamilyDesk && !ClockChanged();
                            var applied = valid && action();
                            Refresh();
                            return applied;
                        }, _menu.Reset);
                    return;
                }
                Reset();
                return;
            }
            _faulted = false;
            if (location != _location)
            {
                _menu.Reset();
                Desktop?.Reset();
                _notice = false;
                _releaseQuote = null;
                _purchaseQuote = null;
                _location = location;
            }
            _generation++;
            Card = null;
            var dock = saved.Dock;
            if (saved.PendingObjective is null && dock is not null)
            {
                var day = GameClock.Day(session.Minute);
                var due = day > dock.Day || session.PressureChanged ||
                    dock.Trip is { IsClosed: false } trip && trip.Advance(session.Minute) != trip;
                if (due && session.Tick())
                {
                    session = _service.OpenSession(_clock);
                    if (session?.Snapshot is not { } refreshed) return;
                    saved = refreshed;
                    dock = saved.Dock;
                }
            }
            if (dock?.Order is not null && _products() is { } world)
            {
                if (_production.Poll(session, saved, world))
                {
                    session = _service.OpenSession(_clock);
                    if (session?.Snapshot is not { } refreshed) return;
                    saved = refreshed;
                }
            }
            else _production.Reset();
            _menu.AtOfficeDesk = location == Location.OfficeDesk;
            _presentedMinute = session.Minute;
            Waterfront = saved.Story.Stage >= Chapter4Stage.Finale ? saved.Dock : null;
            Reminder = Chapter4Reminder.For(saved, session.Minute, saved.Story.Stage == Chapter4Stage.Waiting &&
                _service.Eligible(saved.Story, _ownership()), _menu.Properties, _products);
            if (location != Location.Away) Card = Build(session, saved, location, _generation);
        }
        catch (Exception ex) { Fault(ex); }
    }

    internal void LoaderArrived(Chapter4Dock expected)
    {
        try
        {
            var session = Read(out _);
            if (session?.Snapshot?.Dock == expected && session.UnloadAtBerth(Chapter4Delivery.Crew))
                Refresh();
        }
        catch (Exception ex) { Fault(ex); }
    }

    internal void DisableScenery()
    {
        _menu.Physical = false;
        Refresh();
    }

    internal void EnableScenery() => _menu.Physical = true;

    private void Fault(Exception ex)
    {
        Reset();
        if (!_faulted) _warn($"Dock interaction held ({ex.GetType().Name}).");
        _faulted = true;
    }

    private Release1DecisionPromptCard? Build(Chapter4Session session, Chapter4SaveEnvelope saved,
        Location location, long generation)
    {
        bool Execute(Func<bool> action)
        {
            if (generation != _generation) return false;
            try
            {
                var current = Read(out var here);
                if (current is null || here != location || current.Snapshot != saved ||
                    current.Minute != session.Minute)
                {
                    Refresh();
                    return false;
                }
                _generation++;
                var ok = action();
                _notice = !ok;
                Refresh();
                return ok;
            }
            catch (Exception ex) { Fault(ex); return false; }
        }

        Release1DecisionPromptCard CardFor(string key, string title, string body, string label, Func<bool> action) =>
            new(key, title, title, body, label, () => Execute(action));
        Release1DecisionPromptCard Info(string body) =>
            CardFor("oc.chapter4.info", "Waterfront order", body, "Review", () => true);

        if (location == Location.Seized && saved.Dock?.Inquiry?.Order?.Title is { } deed)
        {
            string caption = $"Federal seizure / {deed.Site.Name}";
            string terms = $"Repurchase from the authorities for ${deed.Price:N0}.\nContents preserved. Staff in custody must still serve their time.";
            if (_wallet.TryReadCashBalance(out var money) != Release1SmallCourtesyWorldReadStatus.Ready || money < deed.Price)
                return CardFor("oc.chapter4.deed.funds", caption, terms + "\nInsufficient cash.", "Read notice", () => true);
            if (_purchaseQuote != deed)
                return CardFor("oc.chapter4.deed", caption, terms, "Review purchase", () =>
                {
                    _purchaseQuote = deed;
                    return true;
                });
            return new("oc.chapter4.deed.pay", caption, caption, terms,
                "Back", () => Execute(() => { _purchaseQuote = null; return true; }),
                $"Pay ${deed.Price:N0}", () => Execute(() =>
                {
                    _purchaseQuote = null;
                    return session.Pay(_wallet, Chapter4Payment.BuyBack);
                }));
        }

        if (location == Location.Berth && session.Office?.Dock is { Impounded: true, Inquiry: { } posted } berth)
            return CardFor("oc.chapter4.seal", "Federal order / Vessel detained",
                $"Agent Vale has sealed the loading bay. Shipment {posted.Shipment}.\n" +
                OfficeJournal.Impound(posted, berth.Day), "Read notice", () => true);

        if (location == Location.Headquarters && saved.PendingObjective == null &&
            session.Office?.Dock is { Impounded: true, Inquiry: { } order, Pending: null, Cargo: null, Deposit: null } held)
        {
            const string title = "Nell / Federal impound";
            int fee = order.QuoteRelease(held.Day);
            string terms = OfficeJournal.Impound(order, held.Day);
            if (fee == 0) return CardFor("oc.chapter4.reviews", title, terms, "Review", () => true);
            if (_wallet.TryReadCashBalance(out var cash) != Release1SmallCourtesyWorldReadStatus.Ready || cash < fee)
                return CardFor("oc.chapter4.funds", title, terms + "\nInsufficient cash for early release.", "Review", () => true);
            if (_releaseQuote != (order.Shipment, fee))
                return CardFor("oc.chapter4.order", title, terms, "Review release", () =>
                {
                    _releaseQuote = (order.Shipment, fee);
                    return true;
                });
            return new("oc.chapter4.release", title, title,
                $"Pay ${fee:N0} to release the ship early? The seizure stands." +
                (held.Pressure.CaseActive ? $"\nDepartures still suspended until day {held.Day + held.Pressure.RecoveryDaysRemaining}." : "") +
                $"\nWait until day {order.ShipReleaseDay} to pay nothing.",
                "Back", () => Execute(() => { _releaseQuote = null; return true; }),
                $"Pay ${fee:N0}", () => Execute(() =>
                {
                    _releaseQuote = null;
                    return session.Pay(_wallet, Chapter4Payment.ReleaseShip);
                }));
        }

        if (location is Location.FirstReview or Location.SecondReview && saved.Dock?.Inquiry is { } file)
        {
            var visit = location == Location.FirstReview ? file.First! : file.Second!;
            var activity = RaidSite?.Notice.Code == visit.Code ? RaidActivity?.Invoke(RaidSite) : null;
            if (activity == "Federal pursuit") return null;
            if (file.Order is { Served: false } warrant && saved.Dock.Pressure.CaseActive && activity != null)
                return CardFor("oc.chapter4.warrant", "Federal warrant", warrant.Lethal
                    ? "Wanted dead or alive. The officers have orders to use lethal force."
                    : "The agents have a warrant for your arrest. They will take you in if they reach you.",
                    "Read notice", () => true);
            if (visit.Report?.Interview is { } q)
            {
                var name = visit.Report.Witness;
                bool present = activity == "Agent waiting";
                void Respond(FederalAnswer answer) => Execute(() => session.Answer(file.Shipment, visit.Code, answer));
                if (q.Answer == FederalAnswer.Backed)
                    return new("oc.chapter4.statement", "Federal follow-up", file.Agent(visit) + " / Statement",
                        (present ? "The agent slides a page across." : "A statement awaits your signature.") +
                        $" \"You took responsibility for {name}'s shift. " +
                        "Will you sign as the person in charge?\"\n\nSigning closes this review. Esc to decide later. " +
                        $"The review expires on day {q.Deadline}.",
                        "Sign statement", () => Respond(FederalAnswer.Signed));
                var score = file.Loyalty?.Find(q.Employee)?.Score ?? 0;
                var decline = q.Decide(FederalAnswer.Alone, saved.Dock.Day, score);
                var cost = decline.ResumeDay == 0 ? "Trust drops. They keep working." :
                    $"They refuse Dock shifts until day {decline.ResumeDay}.";
                var support = q.Decide(FederalAnswer.Backed, saved.Dock.Day, score);
                var bond = support.Trust == 2 ? "Full trust. Review ends a day earlier." : "Trust rises.";
                return new("oc.chapter4.interview", $"Speak up for {name}?", file.Agent(visit) + " / Questioning",
                    (present ? "The agent turns to you." : "The agent left a question for you.") +
                    $" \"Who answers for Vince's last shift, you or {name}?\"\n\n" +
                    $"\"I'll answer.\" {bond} Pier review until day {support.Deadline}. Sign early from day {support.ReturnDay}.\n\n" +
                    $"\"Ask them.\" {cost}",
                    "Back them up", () => Respond(FederalAnswer.Backed),
                    "Step aside", () => Respond(FederalAnswer.Alone));
            }
            var line = location == Location.FirstReview
                ? "Nell left a copy of the notice. Vince's name is still on the first page."
                : saved.Dock.ArthurConfides
                    ? "Arthur left a message. \"Vince stood beside me at my wedding. I'm standing with you.\""
                    : "Arthur left a folded note. \"They asked about Vince here, too. I'll call when I can.\"";
            var status = visit.Report != null ? "Raid report filed in Journal. " :
                activity != null ? "Esc to watch and answer questions. Checking in now skips them. " : "";
            return CardFor("oc.chapter4.property", activity ?? "The second address", file.Agent(visit) + " / " + visit.Name + "\n\n" + line +
                "\n\n" + status + (file.Order?.Confiscated(visit.Code) == true
                    ? "Check in, then return here to buy back the property."
                    : "Check in to clear this review. Custody orders still apply.") +
                (saved.Dock.Pressure.CaseActive ? " The ship has a separate hold." : ""),
                "Check on crew", () => session.CheckIn(visit.Code));
        }
        if (Desktop != null && location is Location.OfficeDesk or Location.FamilyDesk)
        {
            var terminal = Desktop.Build(location == Location.FamilyDesk, session.Minute, session, Reminder, _wallet,
                location == Location.OfficeDesk ? Operation() : null, Execute,
                () => { _menu.Reset(); _notice = false; });
            if (terminal != null || location == Location.FamilyDesk) return terminal;
        }
        return Operation();

        Release1DecisionPromptCard? Operation()
        {
            if (_notice) return Info("That action is on hold. Check available cash, the current order and your save before trying again.");
            var story = saved.Story;
            if (location == Location.Berth && saved.Dock is { Delivery: Chapter4Delivery.Player } freight)
                return CardFor("oc.chapter4.berth", "Ship loading",
                    $"Hand over {freight.Batch} units. Return to Vince's office after loading.",
                    "Load ship", () => session.UnloadAtBerth(Chapter4Delivery.Player));
            if (saved.PendingObjective is not null && Chapter4Projector.For(saved) is { } scene)
                return CardFor(scene.Key, scene.Speaker, story.Stage == Chapter4Stage.Complete
                    ? scene.Text
                    : scene.Text + "\n\n" + scene.Quest.Entries[0].Text,
                    "Continue", () => _service.Store!.TryAcknowledge(story.Revision));

            switch (story.Stage)
            {
                case Chapter4Stage.Waiting:
                    if (!_service.Eligible(story, _ownership())) return null;
                    return CardFor("oc.chapter4.intro", "Nell  /  A Friend of the Family",
                        "Vince has a separate warehouse order. Check in at the Small Warehouse on the Northtown waterfront. You have four days. Regular job offers will wait.",
                        "Meet Vince", () => _service.TryIntroduce(_clock, true, _ownership(), _products()));
                case Chapter4Stage.Finale:
                    if (saved.Dock?.Order is not { } order || order.ProductId is null)
                        return Info("This earlier order has no product record. No goods have been moved.");
                    if (!order.Visited)
                        return CardFor("oc.chapter4.visit", "Vince  /  The Dock",
                            "Arthur told me you'd be good for it. Check in here, then bring me the production report. Leave the family locker out of this one.",
                            "Check in", () => session.Visit(true));
                    if (order.Produced < order.Quantity)
                    {
                        var name = order.ProductId;
                        if (_products()?.TryReadProductInfo(name, out var product) == Release1SmallCourtesyWorldReadStatus.Ready &&
                            product is not null) name = product.ProductName;
                        return Info($"{name}   {order.Produced} / {order.Quantity} new units\n" +
                            $"Due by day {story.LastChangedDay + 4L}.\nReturn here when the warehouse finishes the order.");
                    }
                    return CardFor("oc.chapter4.report", "Vince  /  Production report",
                        $"All {order.Quantity} units accounted for. Hand Vince the report. This won't use the family locker.",
                        "Report to Vince", () => session.Deliver(story.Revision, order.Product, order.Quantity));
                case Chapter4Stage.AwaitingNews:
                    if (GameClock.Day(session.Minute) <= story.LastChangedDay)
                        return Info("Vince said he'd call. Come back to the waterfront tomorrow.");
                    return CardFor("oc.chapter4.news", "The empty office", "Vince hasn't shown up. Nell left a message.",
                        "Read message", session.News);
                case Chapter4Stage.DockOwned when location == Location.Headquarters:
                    return CardFor("oc.chapter4.loss", "At headquarters",
                        "Nell opens the door. Arthur's still wearing his coat. He hasn't said a word since you got here.",
                        "Sit with Arthur", session.Loss);
                default:
                    return location is Location.Gate or Location.OfficeDesk
                        ? _menu.Build(session, saved, _wallet, _roll, Execute) : null;
            }
        }
    }
}
