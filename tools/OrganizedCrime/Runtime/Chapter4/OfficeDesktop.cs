using OrganizedCrime.Model;
using OrganizedCrime.Runtime.Release1.World;

namespace OrganizedCrime.Runtime;

internal enum OfficeApp { Today, Journal, Mail, Calendar, Upgrades, Browser, Dispatch, Files }
internal sealed record DeskLink(string Label, Action Open);
internal sealed record OfficeScreen(OfficeApp App, bool Family, OfficeJournal Journal, long Minute,
    string Cash, string Summary, DeskLink[] Apps, DeskLink[] Groups, int Group,
    DeskLink[] Rows, int Selected, string Tag, string Status, bool Confirm, bool Actionable, OfficeWeb? Site);

// Navigation is local to a single visit. Every view is projected again from
// the story and payment services. No second ledger or file unlock flags.
internal sealed class OfficeDesktop
{
    private readonly Func<OfficeRecords?> _read;
    private readonly Func<bool> _inside;
    private readonly Func<bool, bool> _warehousePurchase;
    private OfficeApp _app;
    private int _group, _row;
    private string? _quote;
    private string? _receipt;
    private OfficeWeb? _paid;

    internal OfficeDesktop(Func<OfficeRecords?> read, Func<bool> inside, Func<bool, bool> warehousePurchase)
    {
        _read = read;
        _inside = inside;
        _warehousePurchase = warehousePurchase;
    }

    internal Func<OfficePayment, bool>? ChiefPayment { get; init; }
    internal bool Inside => _inside();

    internal int LocalCost(int day)
    {
        var records = _read();
        return OfficeWeb.LocalCost(records?.Story.ChiefRecord, records?.Tier, day);
    }

    internal void Reset() => Visit(OfficeApp.Today);

    private void Visit(OfficeApp app, int row = 0, int group = 0)
    {
        _app = app;
        _group = group;
        _row = row;
        _quote = _receipt = null;
        _paid = null;
    }

    internal Release1DecisionPromptCard? Build(bool family, long minute, Chapter4Session? session,
        Chapter4Reminder? reminder, IWalletWorld wallet, Release1DecisionPromptCard? dispatch,
        Func<Func<bool>, bool> execute, Action clearMenu)
    {
        var records = _read();
        var saved = session?.Snapshot;
        if (records == null || family && !Inside || !family && dispatch == null ||
            saved == null && records.Warehouse?.Phase == Chapter3Phase.Active ||
            saved != null && saved.PlayerId != records.Story.PlayerId)
            return null;
        var journal = OfficeJournal.Read(records, saved, minute, family, reminder);
        var dock = saved?.Dock;
        var balanceKnown = wallet.TryReadCashBalance(out var funds) == Release1SmallCourtesyWorldReadStatus.Ready &&
            float.IsFinite(funds) && funds >= 0;
        var cash = balanceKnown ? $"${funds:N0}" : "Unavailable";
        var summary = dock != null && journal.Chapter == 4 ?
            $"Pier {dock.Accounts.PierLevel}/6   /   Stock {dock.Freight}   /   Crew {dock.Accounts.StaffCount}   /   Federal {dock.Pressure.Tier}" :
            records.Warehouse is { Phase: Chapter3Phase.Active } warehouse ?
                $"Warehouse orders   {warehouse.DemandsCompleted}     /     Standing   {records.Story.Standing}" :
                $"Family standing   {records.Story.Standing}";

        // Call the same freshness guard as a Dock job, then check older chapters
        // as well. Neither a move across the room nor a phone purchase can reuse a quote.
        Action Bind(Action action) => () => execute(() =>
        {
            if (_read() != records || family && !Inside) { Reset(); return true; }
            action();
            return true;
        });

        var apps = new List<DeskLink>();
        void Add(OfficeApp app, string name) => apps.Add(new(name, Bind(() => { clearMenu(); Visit(app); })));
        Add(OfficeApp.Today, "Today");
        Add(OfficeApp.Journal, "Journal");
        Add(OfficeApp.Mail, "Mail");
        Add(OfficeApp.Calendar, "Calendar");
        Add(OfficeApp.Upgrades, "Upgrades");
        Add(OfficeApp.Browser, "Browser");
        if (!family && dispatch != null) Add(OfficeApp.Dispatch, "Dispatch");
        if (journal.Files.Length != 0) Add(OfficeApp.Files, "Vince's files");
        if ((int)_app >= apps.Count) Reset();

        var groups = Array.Empty<DeskLink>();
        var rows = Array.Empty<DeskLink>();
        var selected = 0;
        var tag = "CHAPTER " + journal.Chapter;
        string status = journal.Role;
        bool confirming = false, actionable = true;
        var title = journal.Title;
        var body = journal.Objective;
        var label = family ? "Open journal" : "Open dispatch";
        Action primary = family ? apps[1].Open : apps[(int)OfficeApp.Dispatch].Open;
        string? alternate = "Next app";
        Action? secondary = apps[((int)_app + 1) % apps.Count].Open;
        Release1DecisionPromptCard? operation = null;

        if (_app is OfficeApp.Today or OfficeApp.Browser)
        {
            DeskLink Bookmark(string name, int index) => new(name, Bind(() => { clearMenu(); Visit(OfficeApp.Browser, 0, index); }));
            groups = new[] { Bookmark("Local police", 0), Bookmark("Federal", 1) };
        }
        OfficeWeb? site = null;
        if (_app == OfficeApp.Browser)
        {
            var day = (int)(minute / 1440);
            site = _group == 0 ? OfficeWeb.Police(records.Story.ChiefRecord, records.Tier, day) : OfficeWeb.Federal(saved, minute);
            if (_paid != null) site = site.Receipt(_paid);
            var other = groups[1 - _group];
            var here = groups[_group];
            title = site.Heading;
            tag = here.Label;
            body = site.Effect + "\n\n" + site.Alternative;
            var key = $"{records.Story.PlayerId}/{site.Payment}/{site.Price}/{site.Revision}/{day}";
            var offered = site.Payment != OfficePayment.None && site.Price > 0 &&
                          (site.Payment == OfficePayment.Intervention ? session != null : ChiefPayment != null);
            var busy = dock?.Pending != null ||
                records.Story.ChiefRecord?.State is Release1ChiefState.Paying or Release1ChiefState.PayingProtection;
            actionable = offered && !busy && balanceKnown && funds >= site.Price && _receipt == null;
            confirming = actionable && key == _quote;
            if (!confirming) _quote = null;
            var price = $"${site.Price:N0}";
            status = _receipt ?? (busy ? "A payment is still being checked. Wait for it to settle." :
                !offered ? "No payment due." :
                !balanceKnown ? "Wallet unavailable." :
                !actionable ? $"You need ${site.Price - funds:N0} more in cash." :
                confirming ? $"Confirm a single {price} payment from your wallet." :
                "Review the terms before paying. Your wallet has not been charged.");
            label = actionable ? site.Payment == OfficePayment.Protection ? "Review cover" : "Review bribe" : "Today";
            primary = actionable ? Bind(() => _quote = key) : apps[0].Open;
            secondary = other.Open;
            alternate = other.Label;
            if (confirming)
            {
                label = "Cancel";
                primary = here.Open;
                alternate = "Pay " + price;
                secondary = Bind(() =>
                {
                    if (key != _quote) return;
                    _quote = null;
                    if (wallet.TryReadCashBalance(out var available) != Release1SmallCourtesyWorldReadStatus.Ready ||
                        !float.IsFinite(available) || available < site.Price) return;
                    var paid = site.Payment == OfficePayment.Intervention ?
                        session!.Pay(wallet, Chapter4Payment.Intervention) : ChiefPayment!(site.Payment);
                    if (paid) _paid = site;
                    _receipt = paid ? $"{here.Label}   /   {price} payment recorded." :
                        "Payment not confirmed. Check your wallet and the current file.";
                });
            }
            else if (_receipt != null)
            {
                label = "Refresh file";
                primary = here.Open;
            }
            else if (site.ShowInfluence && journal.Chapter == 4)
            {
                label = "View Influence";
                primary = Bind(() =>
                {
                    const string category = nameof(Chapter4Menu.Page.Specialties);
                    var options = OfficeCatalog.Read(category, records, session, _warehousePurchase, wallet);
                    int row = options.ToList().FindIndex(x => x.Key == nameof(Chapter4Upgrade.Influence));
                    Visit(OfficeApp.Upgrades, Math.Max(0, row), Array.IndexOf(OfficeCatalog.Groups, category));
                });
            }
        }
        else if (_app == OfficeApp.Dispatch && dispatch != null)
        {
            operation = dispatch;
            rows = dispatch.Board?.Items.Select(i => new DeskLink(i.Label, i.Select)).ToArray() ?? Array.Empty<DeskLink>();
            selected = dispatch.Board?.Selected ?? 0;
            tag = dispatch.Board == null ? "FAMILY LINE" : "PORT AUTHORITY";
            status = summary;
            confirming = dispatch.Id.EndsWith(".confirm", StringComparison.Ordinal);
        }
        else if (_app == OfficeApp.Upgrades)
        {
            var tabs = journal.Chapter == 4 ? OfficeCatalog.Groups : OfficeCatalog.Groups[..1];
            if (_group >= tabs.Length) Visit(OfficeApp.Upgrades);
            groups = tabs.Select((key, i) => new DeskLink(key, Bind(() => Visit(OfficeApp.Upgrades, 0, i)))).ToArray();
            var offers = OfficeCatalog.Read(tabs[_group], records, session, _warehousePurchase, wallet).ToArray();
            selected = Math.Min(_row, offers.Length - 1);
            var group = _group;
            var item = offers[selected];
            rows = offers.Select((o, i) => new DeskLink(o.Name, Bind(() => Visit(OfficeApp.Upgrades, i, group)))).ToArray();
            title = item.Name;
            var price = item.Price == 0 ? "Included" : $"${item.Price:N0}";
            var key = $"{item.Key}/{item.Price}/{records.Warehouse?.Revision}/{saved?.Dock?.Version}";
            actionable = item.Buy != null && balanceKnown && funds >= item.Price;
            confirming = actionable && key == _quote;
            if (!confirming) _quote = null;
            tag = confirming ? "CONFIRM PURCHASE" : tabs[group].ToUpperInvariant();
            status = _receipt ?? (item.Buy == null || actionable ? item.Status :
                !balanceKnown ? "Wallet unavailable." : $"You need ${item.Price - funds:N0} more in cash.");
            body = item.Detail;
            if (item.Status is not ("Installed" or "Owned" or "Paid")) body += $"\n\nPrice    {price}";
            if (confirming)
            {
                body += "\nThis will debit your wallet once.";
                label = "Cancel";
                primary = rows[selected].Open;
                alternate = "Pay " + price;
                secondary = Bind(() =>
                {
                    _quote = null;
                    _receipt = item.Buy!() ? "Purchase recorded" : "Payment not confirmed. Check your wallet and records.";
                });
            }
            else
            {
                label = actionable ? "Review purchase" : groups.Length > 1 ? "Next category" : "Today";
                primary = actionable ? Bind(() => { _receipt = null; _quote = key; }) :
                    groups.Length > 1 ? groups[(group + 1) % groups.Length].Open : apps[0].Open;
                secondary = rows[(selected + 1) % rows.Length].Open;
                alternate = "Next item";
            }
        }
        else if (_app != OfficeApp.Today)
        {
            var app = _app;
            var entries = app switch
            {
                OfficeApp.Journal => journal.Jobs,
                OfficeApp.Mail => journal.Mail,
                OfficeApp.Files => journal.Files.Reverse().ToArray(),
                _ => journal.Dates
            };
            rows = entries.Select((entry, i) => new DeskLink(entry.Title, Bind(() => Visit(app, i)))).ToArray();
            selected = Math.Min(_row, rows.Length - 1);
            var entry = entries[selected];
            tag = entry.Tag;
            title = entry.Title;
            body = entry.Body;
            status = app == OfficeApp.Files ? "Local disk   /   Vince" : "Family records";
            label = "Today";
            primary = apps[0].Open;
            alternate = rows.Length > 1 ? "Next entry" : "Next app";
            if (rows.Length > 1) secondary = rows[(selected + 1) % rows.Length].Open;
        }

        var desktop = new OfficeScreen(_app, family, journal, minute, cash, summary, apps.ToArray(),
            groups, _group, rows, selected, tag, status, confirming, actionable, site);
        var card = operation ?? new Release1DecisionPromptCard("oc.desktop." + _app,
            family ? "Family office computer" : "Vince's computer", title, body, label, primary, alternate, secondary);
        return card with { Desktop = desktop };
    }
}
