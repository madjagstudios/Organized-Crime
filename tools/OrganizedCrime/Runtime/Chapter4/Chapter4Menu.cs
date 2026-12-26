using System.Globalization;
using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime.Release1.World;
using static OrganizedCrime.Model.Chapter4Stage;

namespace OrganizedCrime.Runtime;

// Keep only the cursor between frames. Every button binds to the current
// session and quote, including the second click on a confirmation card.
internal sealed class Chapter4Menu
{
    internal bool Physical { get; set; }
    internal Func<int, int>? LocalCost { get; set; }
    internal bool AtOfficeDesk { get; set; }
    internal IChapter4Inventory? Inventory { get; set; }
    internal IChapter4Staff? StaffSource { get; set; }
    private static string FederalRisk(Chapter4Dock dock) => dock.Inquiry?.PreviousCases switch
    {
        null => "Arrest warrant at raid sites.",
        0 => "Arrests, property seizure and 15% IRS levy.",
        _ => "DEAD OR ALIVE / Seizure and 30% IRS levy."
    };

    internal Func<IReadOnlyList<FederalAddress>>? Properties { get; set; }
    internal enum Page { Office, Delivery, Staff, Employee, Dock, Ship, Specialties }
    private sealed record Item(string Label, string Title, string Body, Func<bool> Run,
        bool Confirm = false, string? Terms = null);
    private Page _page;
    private string? _selection;
    private int _slot;
    private int _rosterOffset;
    private string? _confirmation;
    private long _generation;

    internal void Reset() => Navigate(Page.Office);

    internal void LeaveScene()
    {
        Inventory = null;
        StaffSource = null;
        Properties = null;
        LocalCost = null;
        AtOfficeDesk = false;
        _rosterOffset = 0;
    }

    private bool Navigate(Page page, string? selection = null, int slot = 0, string? confirmation = null)
    {
        _generation++;
        _page = page;
        _selection = selection;
        _slot = slot;
        _confirmation = confirmation;
        return true;
    }

    private static string Money(long value) => "$" + value.ToString("N0", CultureInfo.InvariantCulture);
    private static string Shortfall(IWalletWorld wallet, long cost)
    {
        if (wallet.TryReadCashBalance(out var balance) != Release1SmallCourtesyWorldReadStatus.Ready ||
            !float.IsFinite(balance) || balance < 0) return "\nWallet unavailable. Try again shortly.";
        return balance >= cost ? "" : $"\nStill needed  {Money((long)Math.Ceiling(cost - (double)balance))}";
    }

    private static string TimeLeft(long minutes) => minutes < 0 ? "late" : $"{minutes / 60}h {minutes % 60}m";

    internal Release1DecisionPromptCard? Build(Chapter4Session session, Chapter4SaveEnvelope saved,
        IWalletWorld wallet, Func<int> roll, Func<Func<bool>, bool> execute)
    {
        if (saved.PendingObjective is not null || session.Office is not { } office) return null;
        var dock = office.Dock;
        var page = _page;
        var slot = _slot;
        var generation = _generation;
        var choices = new List<Item>();
        if (dock.Deposit is { } deposit)
        {
            var inventory = Inventory;
            choices.Add(new("Check delivery", "Delivery on hold",
                $"Check hotbar slot {deposit.Before.Slot + 1} for {deposit.Remaining} remaining.\n" +
                "Leave that slot unchanged until verified.\nThis check never removes items.",
                () => inventory != null && session.CheckDeposit(inventory)));
        }
        else if (dock.Pending is { } receipt)
        {
            choices.Add(new("Check receipt", "Payment on hold",
                $"{receipt.Kind}  {Money(Math.Abs((long)receipt.Delta))}\n" +
                "Check the wallet against the saved receipt.\nNo money will move during this check.",
                () => session.Reconcile(wallet)));
        }
        else if (dock.Cargo is not null || !dock.Accounts.Owned &&
                 dock.Trip is { IsClosed: false, Kind: not (Chapter4Contract.Commission or Chapter4Contract.Bulk) })
        {
            choices.Add(new("Review", "Cargo on hold",
                "This order needs a cargo transfer.\nTransfers are unavailable at this desk.",
                () => Navigate(Page.Office)));
        }
        else if (page == Page.Office || !dock.Accounts.Owned)
            choices.AddRange(Office(session, saved.Story.Stage, office, wallet, roll));
        else
        {
            choices.AddRange(page == Page.Delivery ? Deliveries(session, dock) : page is Page.Staff or Page.Employee
                ? Staff(session, office, slot)
                : Upgrades(session, office, wallet, page));
            choices.Add(new("Back", "Dock office", "Return to jobs and accounts.", () => Navigate(Page.Office)));
        }

        var index = Math.Max(0, choices.FindIndex(x => x.Label == _selection));
        var item = choices[index];
        var next = choices[(index + 1) % choices.Count];
        var id = $"oc.chapter4.menu.{page}.{slot}.{item.Label}";
        var passive = AtOfficeDesk ? $"Vince's office - {item.Title}" : $"Dock - {item.Title}";
        var quote = $"{id}.{dock.Trip?.Id}.{item.Terms ?? item.Body}";

        Action Guard(Func<bool> action) => () => execute(() =>
        {
            if (generation != _generation) return false;
            Reset();
            return action();
        });

        // Repeating Enter on the review screen always backs out. Only the
        // other button can commit the exact terms the player just reviewed.
        var entries = choices.Select(entry => (entry.Label,
            Guard(() => Navigate(page, entry.Label, slot)))).ToArray();
        var board = new Chapter4Board(office, entries, index, AtOfficeDesk);
        if (item.Confirm && quote == _confirmation)
            return new(id + ".confirm", passive, "Confirm - " + item.Title, item.Body,
                "Back", Guard(() => Navigate(page, item.Label, slot)), item.Label, Guard(item.Run))
                { Board = board };

        var review = item.Confirm ? Guard(() => Navigate(page, item.Label, slot, quote)) : Guard(item.Run);
        return new(id, passive, item.Title, item.Body, item.Label, review,
            choices.Count > 1 ? $"Next {index + 1}/{choices.Count}" : null,
            choices.Count > 1 ? Guard(() => Navigate(page, next.Label, slot)) : null)
            { Board = board };
    }

    private IEnumerable<Item> Deliveries(Chapter4Session session, Chapter4Dock dock)
    {
        var any = false;
        if (Inventory is { } inventory)
        {
            var slots = inventory.Slots;
            for (int i = 0; i < slots; i++)
            {
                if (!inventory.Read(i, out var stack, out var name) || stack is not { Valid: true }) continue;
                var max = Math.Min(stack.Count, (dock.StorageLimit - dock.Freight) / stack.PackSize);
                if (max <= 0) continue;
                any = true;
                var title = (name ?? stack.Product).Replace('<', '(').Replace('>', ')').Replace('\n', ' ').Replace('\r', ' ');
                if (title.Length > 30) title = title[..30];
                foreach (var count in max == 1 ? new[] { 1 } : new[] { max, 1 })
                {
                    var receipt = new Chapter4Deposit(stack, count);
                    yield return new($"Slot {i + 1} x{count}", title,
                        $"Hotbar slot {i + 1}  /  {stack.PackSize} per package\n" +
                        $"Deliver {count} of {stack.Count} packages for {receipt.Units} Dock {(receipt.Units == 1 ? "unit" : "units")}.\n" +
                        $"Stock  {dock.Freight} to {dock.Freight + receipt.Units} / {dock.StorageLimit}\n" +
                        "You cannot take these packages back.\nComplete a shipping job to get paid.",
                        () => session.Deposit(inventory, receipt), true, $"{receipt}.{dock.Freight}.{dock.StorageLimit}");
                }
            }
        }
        if (!any)
            yield return new("No cargo", "No eligible packages",
                $"Free space  {dock.StorageLimit - dock.Freight} units\nBring packaged goods in your hotbar.\nPut away held items first. Locked slots stay put.",
                () => Navigate(Page.Office));
    }

    private IEnumerable<Item> Office(Chapter4Session session, Chapter4Stage stage, Chapter4Office office,
        IWalletWorld wallet, Func<int> roll)
    {
        var dock = office.Dock;
        var accounts = dock.Accounts;
        var pressure = dock.Pressure;
        var heat = session.AtRisk ? "One more incident risks seizure and impound." :
            office.FederalWarning ?? $"Federal heat  {pressure.Tier}";
        if (dock.Inquiry is { } receipt && receipt.Shipment == dock.Trip?.Id &&
            (dock.Uncollected > 0 || dock.Trip.ClaimUnits > 0)) heat = OfficeJournal.Loss(receipt) + "\n" + heat;
        var staged = office.Manifest;
        var overCapacity = staged is { Stage: Chapter4ShipmentStage.Staged } &&
            !office.Stats.Supports(staged.Quantity);
        Item Bill(string extra) => new("Pay bill", "Dock accounts",
            $"Outstanding  {Money(office.Invoice)}\nWeekly cost  {Money(accounts.WeeklyCost)}\n" +
            extra + Shortfall(wallet, office.Invoice), () => session.Pay(wallet, Chapter4Payment.Invoice), true);
        if (overCapacity && office.Invoice is > 0 and <= int.MaxValue)
            yield return Bill($"{staged!.Quantity} staged  /  {office.Stats.Capacity} available\n" +
                "Pay to restore capacity, or cancel the job\nand take a smaller order.");
        if (office.Manifest is { ClaimUnits: > 0 } claim)
        {
            yield return new("Claim freight", "Cargo waiting at the pier",
                $"{claim.ClaimUnits} units ready to move into Dock storage.\n" +
                $"In storage  {dock.Freight} / {dock.StorageLimit}\n{heat}",
                () => session.MoveFreight(Chapter4Transfer.Claim, claim.ClaimUnits));
        }
        else if (office.ReadyToCollect > 0)
        {
            var total = office.ReadyToCollect + dock.Credit;
            var cash = wallet.TryReadCashBalance(out var balance) == Release1SmallCourtesyWorldReadStatus.Ready
                ? dock.WalletReward(balance) : 0;
            var split = cash == 0 ? "Check wallet balance before collecting.\n" :
                cash < total ? $"{Money(cash)} cash now. {Money(total - cash)} carries forward.\n" : "";
            yield return new("Collect", "Shipment complete",
                $"Payment ready  {Money(total)}\n{split}{heat}",
                () => session.Pay(wallet, Chapter4Payment.Reward));
        }
        else if (office.Manifest is { IsClosed: false } trip)
        {
            foreach (var action in Manifest(session, office, trip, roll)) yield return action;
        }
        else if (stage == AwaitingCall)
        {
            yield return new("Answer", "Incoming call",
                "That unfamiliar number is calling again.", session.Call);
        }
        else if (dock.Impounded && dock.Inquiry is { } order)
        {
            yield return new("Impound", "Federal impound",
                OfficeJournal.Impound(order, dock.Day) + (pressure.CaseActive
                    ? $"\nSeparate hold through day {dock.Day + pressure.RecoveryDaysRemaining - 1}." : ""),
                () => true);
        }
        else if (office.CanOffer)
        {
            if (stage == ArthurQuestions && !dock.Promised)
                yield return new("Promise Arthur", "Arthur needs an answer",
                    "Promise to tell Arthur if Vince calls?\nFinish the story job to move on without it.",
                    session.PromiseArthur, true);

            if (stage == PurchaseOffered)
            {
                var owed = dock.Promised && !dock.ToldArthur;
                if (owed)
                    yield return new("Tell Arthur", "Keep your word",
                        "Tell Arthur what Vince said about the Boss\nbefore you sign for the Dock.",
                        session.TellArthur, true);
                var warning = owed ? "\nSigning now breaks your promise to Arthur." : "";
                yield return new("Buy Dock", "Sign for the Dock",
                    $"Purchase price  {Money(office.PurchasePrice)}\n" +
                    "Base expenses  $12,000 each week.\n" +
                    "Side jobs stay available while you save." +
                    Shortfall(wallet, office.PurchasePrice) + warning,
                    () => session.Pay(wallet, Chapter4Payment.Purchase), true);
            }

            var job = office.Commission;
            var terms = $"{job.Quantity} supplied units  /  {office.Stats.Capacity} ship capacity\n" +
                $"{Money(job.Reward)} on time  /  {TimeLeft(job.Deadline - dock.Minute)} window\n{heat}";
            var outcome = office.Manifest switch
            {
                { Stage: Chapter4ShipmentStage.Expired } => "Last job expired. Choose a new order.\n",
                { IsSettled: true, Succeeded: false } => "Last job missed its deadline. No payment.\n",
                _ => ""
            };
            if (stage is FirstContract or SecondContract or Scrutiny or ArthurQuestions)
            {
                var title = stage switch
                {
                    FirstContract => "Cover for Vince",
                    SecondContract => "The second commission",
                    Scrutiny => "Under scrutiny",
                    _ => "Arthur's doubts"
                };
                yield return new("Story job", title, $"{outcome}Complete this job to advance the story.\n{terms}",
                    () => session.Offer(job.Kind, job.Quantity, true));
            }
            var note = stage switch
            {
                DockOwned => "Meet Nell and Arthur at headquarters.",
                Complete => "Your ship is ready for the next order.",
                _ => "Earn cash without advancing the story."
            };
            yield return new("Side job", "Dock commission", $"{outcome}{note}\n{terms}",
                () => session.Offer(job.Kind, job.Quantity, false));
            if (accounts.Owned)
            {
                var units = Math.Min(office.Stats.Capacity, office.Stats.Storage);
                var reward = Chapter4Contracts.Quote(Chapter4Contract.Bulk, units);
                yield return new("Bulk job", "Family freight",
                    $"{units} supplied units  /  {Money(reward)} on time\n" +
                    $"Ship capacity  {office.Stats.Capacity}  /  Storage  {office.Stats.Storage}\n" +
                    $"Three days to finish.\n{heat}",
                    () => session.Offer(Chapter4Contract.Bulk, units, false));
                if (Inventory != null && dock.Freight < dock.StorageLimit)
                    yield return new("Deliver goods", "Stock the Dock",
                        $"Storage  {dock.Freight} / {dock.StorageLimit}\nChoose a hotbar slot to supply outgoing orders.\nOnly confirmed packages leave your inventory.",
                        () => Navigate(Page.Delivery));
                var cargo = office.Optional;
                var inbound = cargo.Kind == Chapter4Contract.Import;
                var stock = $"Dock stock  {dock.Freight} / {office.Stats.Storage} units";
                if (cargo.Quantity > 0)
                {
                    var trade = inbound ? $"Receive up to {cargo.Quantity} freight units." :
                        $"Ship {cargo.Quantity} from Dock stock for {Money(cargo.Reward)}.";
                    yield return new(cargo.Kind.ToString(), "Today's freight order",
                        $"{trade}\n{stock}\nWindow  {TimeLeft(cargo.Deadline - dock.Minute)}\n{heat}",
                        () => session.Offer(cargo.Kind, cargo.Quantity, false));
                }
                else
                {
                    var hint = inbound ? "No free space. Check tomorrow for outbound work." :
                        Inventory == null ? "Empty. Take the next import to restock." : "Deliver goods here or take the next import.";
                    yield return new("Inventory", "Today's freight order",
                        $"{stock}\n{hint}\nOrders rotate daily. Family jobs use separate cargo.", () => true);
                }
            }
        }

        if (pressure.CaseActive && !pressure.InterventionUsed && office.Stats.Influence)
            yield return new("Intervene", "Influence",
                $"{Money(FederalPressure.InterventionCost)} for one less day on hold.\n{office.FederalWarning}",
                () => session.Pay(wallet, Chapter4Payment.Intervention), true);

        if (!accounts.Owned) yield break;

        if (dock.Inquiry is { } file)
            yield return new("Case file", "The second address",
                OfficeJournal.CaseReport(file, dock.Day), () => true);

        if (stage == Complete && !dock.HearingFund && LocalCost?.Invoke(dock.Day) > 0)
            yield return new("Fund hearings", "Campbell's son",
                $"Cover staff wages during the town hearings.\n{Money(Chapter4Dock.HearingPrice)} once. Local costs fall by 5 points\non future cash jobs. Heat and debts remain.\nBack out to keep the current terms." +
                Shortfall(wallet, Chapter4Dock.HearingPrice),
                () => LocalCost?.Invoke(dock.Day) > 0 && session.Pay(wallet, Chapter4Payment.HearingFund), true);

        if (dock.Inquiry is { SupportCost: > 0 } review)
        {
            var recipients = new[] { review.First, review.Second }
                .Where(x => x?.Report?.Interview?.NeedsSupport == true)
                .Select(x => x!.Report!.Witness!);
            var names = string.Join(", ", recipients);
            yield return new("Crew support", "Compensate the crew",
                $"{(names.Length <= 48 ? names : names[..45] + "...")}\n" +
                $"{Money(review.SupportCost)} total   /   $12,000 each\nRestore one trust point per person.\nEnd their refusal. Other work rules apply.\nOnce per worker on this case." +
                Shortfall(wallet, review.SupportCost),
                () => session.Pay(wallet, Chapter4Payment.CrewSupport), true,
                $"{review.Shipment}|{names}|{review.SupportCost}");
        }

        if (!overCapacity && office.Invoice is > 0 and <= int.MaxValue)
            yield return Bill(accounts.BonusesPaused ? "Pay to resume bonuses." : accounts.GraceDaysLeft switch
            {
                0 => "Pay today to keep bonuses active.",
                1 => "Pay by tomorrow to keep bonuses active.",
                var days => $"Pay within {days} days to keep bonuses active."
            });

        if (stage == Complete && dock.NextPier is { } plan)
        {
            int price = plan.Cost(accounts.Upgrades);
            yield return new("Expand pier", $"Stage {plan.Level}   /   {plan.Name}",
                $"Deck including shore link  {plan.Area:N0} m²\n" +
                $"Ship capacity  {plan.Units} units\n{plan.Description}\n" +
                $"Build now  {Money(price)}  /  Credit  {Money(plan.Price - price)}" +
                Shortfall(wallet, price), () => session.Pay(wallet, Chapter4Payment.Construction), true);
        }
        yield return new("Staff", "Dock staff",
            $"{accounts.StaffCount} of {accounts.StaffSlots} slots filled\n" +
            "Hire and pay employees at their home property.\n" +
            $"Total weekly cost  {Money(accounts.WeeklyCost)}\n" +
            "Assign a Handler to load the ship.\nClerks speed up work. Mechanics cut delays.",
            () => Navigate(Page.Staff));
        yield return new("Dock upgrades", "Dock upgrades",
            $"Storage  {office.Stats.Storage} units  /  Staff slots  {accounts.StaffSlots}\n" +
            $"Processing  {office.Stats.ProcessingHours}h  /  Weekly cost  {Money(accounts.WeeklyCost)}",
            () => Navigate(Page.Dock));
        yield return new("Ship upgrades", "Ship upgrades",
            $"Capacity  {office.Stats.Capacity}  /  Travel  {office.Stats.TravelHours}h\n" +
            $"Reliability  {office.Stats.Reliability}%  /  Risk  {office.Stats.Risk}%\n" +
            "Specialties unlock after your first success\nas the owner.",
            () => Navigate(Page.Ship));
        if (accounts.OwnedTripCompleted)
            yield return new("Specialties", "Specialties",
                "Evasion, deception, concealment and influence\nchange the options on future trips.",
                () => Navigate(Page.Specialties));
    }

    private IEnumerable<Item> Manifest(Chapter4Session session, Chapter4Office office,
        Chapter4Shipment trip, Func<int> roll)
    {
        var dock = office.Dock;
        var title = trip.Kind switch
        {
            Chapter4Contract.Import => "Inbound freight",
            Chapter4Contract.Export => "Outbound freight",
            Chapter4Contract.Specialist => "Priority freight",
            Chapter4Contract.Bulk => "Family freight",
            _ => dock.Authored ? "Story commission" : "Side commission"
        };
        var source = trip.Supplied ? "supplied" : "Dock";
        var reward = trip.Kind == Chapter4Contract.Import ? $"{trip.Quantity} inbound units" : Money(trip.QuotedReward);
        var terms = $"{trip.Staged}/{trip.Quantity} {source} units staged\n" +
            $"{reward}  /  {TimeLeft(trip.Deadline - dock.Minute)} left";
        var late = trip.TooLateToDepart(dock.Minute, office.Stats);
        var returns = trip.Supplied ? "Supplied units return to the family." : "Claim any staged units at the pier.";
        switch (trip.Stage)
        {
            case var _ when late:
                yield return new("Cancel job", title,
                    $"Too late to finish with this ship.\n{TimeLeft(trip.Deadline - dock.Minute)} left  /  " +
                    $"{office.Stats.ProcessingHours + office.Stats.TravelHours}h needed\n" +
                    $"Cancel for free to take a new order.\n{returns}", session.Cancel, true, "late");
                break;
            case Chapter4ShipmentStage.Offered:
                var origin = trip.Supplied ? "The family supplies this order." : "Only staged Dock stock will sail.";
                var preview = office.Stats;
                yield return new("Accept", title, $"{terms}\n{origin}\n" +
                    $"Processing  {preview.ProcessingHours}h  /  Sailing  {preview.TravelHours}h\n" +
                    $"Capacity  {preview.Capacity}  /  Risk  {preview.Risk}%\n" +
                    $"Weekly expenses  {Money(dock.Accounts.WeeklyCost)}", session.Accept);
                break;
            case Chapter4ShipmentStage.Accepted:
                if (dock.Delivery != Chapter4Delivery.None)
                {
                    var player = dock.Delivery == Chapter4Delivery.Player;
                    if (player && AtOfficeDesk && dock.Accounts.LoaderReady)
                        yield return new("Hand to loader", title, $"{terms}\n" +
                            "Leave your crate for the loader here.\nThey will finish the remaining runs.",
                            session.HandToLoader);
                    yield return new("Check load", title, $"{terms}\n" + (player
                        ? $"Carrying {dock.Batch} units. Close the office.\nFollow the yellow arrows to the ship.\nPress F5 in Bay 01 to hand over."
                        : dock.Accounts.LoaderReady
                            ? "Your Handler is collecting the freight.\nYou can leave the desk while they work."
                            : "Handler unavailable. Check pay and duties.\nRecall the load to carry it yourself."),
                        () => true);
                    yield return new(player ? "Put down" : "Recall loader", title,
                        "Stop this run. Staged freight stays aboard.", session.StopDelivery);
                    yield return new("Cancel job", title, returns, session.Cancel, true);
                    yield break;
                }
                if (Physical && trip.Kind != Chapter4Contract.Import)
                {
                    if (dock.Accounts.LoaderReady)
                        yield return new("Send loader", title,
                            $"{terms}\nYour loader will take up to 80 units per run.\nCome back to dispatch when fully loaded.",
                            () => session.StartDelivery(Chapter4Delivery.Crew));
                    yield return new("Pick up", title, $"{terms}\nCarry {dock.Batch} units to the ship.\n" +
                        "Follow the yellow arrows to the ship.\nPress F5 in Bay 01.",
                        () => session.StartDelivery(Chapter4Delivery.Player));
                    break;
                }
                var units = trip.Quantity - trip.Staged;
                var instruction = trip.Supplied ? "Use only the family's supplied cargo.\nYour own stock stays put." :
                    $"Move {units} units from Dock storage.\nYour personal stash stays put.";
                yield return new($"Stage {units}", title, $"{terms}\n{instruction}",
                    () => trip.Supplied ? session.StageSupplied(units) : session.MoveFreight(Chapter4Transfer.Stage, units));
                break;
            case Chapter4ShipmentStage.Staged:
                if (!office.Stats.Supports(trip.Quantity)) break;
                if (dock.Pressure.CaseActive)
                    yield return new("Check hold", "Departures on hold",
                        $"{office.FederalWarning}\n{terms}", () => true);
                else
                {
                    var stats = office.Stats;
                    var hours = stats.ProcessingHours + stats.TravelHours;
                    // Recheck the projected payout, not the moving countdown.
                    var voyage = $"Travel & prep {hours}h / Reliability {stats.Reliability}% / Risk {stats.Risk}%\n" +
                        (session.AtRisk ? $"If a case opens   /   {Chapter4Shipment.SeizurePercent(stats.Concealment)}% seizure.\n{FederalRisk(dock)}\n" : "") +
                        "You cannot cancel after departure.";
                    int Cost() => LocalCost?.Invoke(dock.Day) ?? 0;
                    int bookedCost = Cost();
                    var offer = session.QuoteDeparture(trip, bookedCost);
                    var bill = terms;
                    if (offer.LocalCost != 0 || offer.CrewRate != 0)
                    {
                        bill = $"Base {reward}   /   On time {Money(offer.DeparturePay)}\n" +
                            $"Local {(-offer.LocalCost):+0;-0;0}%   /   Crew {offer.CrewRate:+0;-0;0}%";
                    }
                    var summary = $"{bill}\n{voyage}";
                    yield return new("Dispatch", title, summary,
                        () => offer == session.QuoteDeparture(trip, Cost()) &&
                            session.Dispatch(roll(), roll(), bookedCost), true,
                        $"{voyage}|{offer.LocalCost}|{offer.CrewRate}");
                }
                break;
            case Chapter4ShipmentStage.Underway:
                var expected = trip.DepartedAt + (trip.Stats.ProcessingHours + trip.Stats.TravelHours) * 60;
                var eta = trip.DelayPreviewHours.HasValue ? trip.Arrival : expected;
                var remaining = eta < dock.Minute ? "Delayed" : TimeLeft(eta - dock.Minute);
                var forecast = trip.DelayPreviewHours is int delay ? $"Delay  {delay}h" : "Delays are possible.";
                yield return new("Check time", "Ship underway",
                    $"Estimated return  {remaining}\n{forecast}\n" +
                    "Close the office and let game time pass.", () => true);
                yield break;
            case Chapter4ShipmentStage.Decision:
                foreach (var choice in Enum.GetValues<Chapter4Choice>())
                {
                    if (!trip.CanChoose(choice)) continue;
                    var result = session.Preview(trip, choice);
                    var inbound = trip.Kind == Chapter4Contract.Import;
                    var effect = choice switch
                    {
                        Chapter4Choice.Wait => "Use six hours of deadline time.",
                        Chapter4Choice.Partial when inbound => "Accept a smaller shipment.",
                        Chapter4Choice.Deception when inbound => "Keep the full shipment if on time.",
                        Chapter4Choice.Influence when inbound => "Give up 10% of freight for half incident heat.",
                        Chapter4Choice.Partial => "Take a partial payment.",
                        Chapter4Choice.Deception => "Keep the full on-time payment.",
                        _ => "Give up 10% of pay for half incident heat."
                    };
                    var outcome = !result.Succeeded ? "Miss the deadline. No payment." :
                        trip.Kind == Chapter4Contract.Import ? $"Receive {result.ClaimUnits} units." : $"Payment  {Money(result.Reward)}";
                    var locked = (!trip.Stats.Deception ? result.Seized ? "\nDeception was unavailable at departure." :
                            "\nFull return requires Deception at departure." : "") +
                        (!trip.Stats.Influence ? "\nHeat relief requires Influence at departure." : "");
                    var warning = session.CaseFor(choice) ? $"Case. Ship impounded for {FederalInquiry.Days((dock.Inquiry?.PreviousCases ?? -1) + 1)} days." :
                        choice == Chapter4Choice.Influence ? "Federal heat +5. No case this time." : "Federal heat rises.";
                    if (result.Seized)
                    {
                        if (choice == Chapter4Choice.Deception) effect = "Full return before federal seizure.";
                        if (choice == Chapter4Choice.Partial) effect = inbound
                            ? $"Partial shipment  {result.SeizedUnits + result.ClaimUnits} units before seizure."
                            : $"Partial payment  {Money(result.SeizedCash + result.Reward)} before seizure.";
                        outcome = inbound ? $"Seized  {result.SeizedUnits} units\nNet delivery  {result.ClaimUnits} units" :
                            $"Seized  {Money(result.SeizedCash)}\nNet payment  {Money(result.Reward)}";
                    }
                    yield return new(choice.ToString(), "A delay at sea",
                        $"{effect}\n{outcome}\n{warning}{(result.Seized ? "\n" + FederalRisk(dock) : locked)}",
                        () => session.Choose(choice, Properties), true);
                }
                yield break;
        }

        if (trip.Staged > 0)
            yield return new("Withdraw", title, (trip.Supplied ? "Return staged units to the family." :
                "Return staged units to Dock storage.") + "\nThe order stays open.",
                () => trip.Supplied ? session.WithdrawSupplied(trip.Staged) :
                    session.MoveFreight(Chapter4Transfer.Withdraw, trip.Staged));
        if (!late)
            yield return new("Cancel job", title, "Close this order without payment.\n" + returns, session.Cancel, true);
    }

    private bool ShowRoster(int slot, int offset)
    {
        _rosterOffset = offset;
        return Navigate(Page.Employee, slot: slot);
    }

    private IEnumerable<Item> Staff(Chapter4Session session, Chapter4Office office, int slot)
    {
        var accounts = office.Dock.Accounts;
        var source = StaffSource;
        var people = source == null ? Array.Empty<Chapter4Employee>() : session.Roster(source);
        Chapter4Employee? Find(int index) => people.FirstOrDefault(p => p.Id == accounts.Crew?.At(index));
        if (slot == 0)
        {
            for (var i = 1; i <= accounts.StaffSlots; i++)
            {
                var number = i;
                var role = accounts.RoleAt(number);
                if (role == Chapter4Role.Empty)
                    yield return new($"Assign #{number}", $"Staff slot {number}",
                        "Choose a regular employee you already hired.\nThey keep their current home and wages.\nOnly a Handler can load the ship.",
                        () => ShowRoster(number, 0));
                else
                {
                    var person = Find(number);
                    var state = person == null ? "Employee unavailable" : (person.Hold ?? "Ready") + session.TrustLabel(person.Id);
                    yield return new($"Manage #{number}", $"Staff slot {number}",
                        $"{person?.Name ?? "Vacant"}  /  {role}\n{state}\nChange duties or end the Dock shift.",
                        () => Navigate(Page.Employee, slot: number));
                }
            }
            yield break;
        }

        var current = accounts.RoleAt(slot);
        if (current == Chapter4Role.Empty)
        {
            const int pageSize = 7;
            var free = people.Where(p => accounts.Crew?.Contains(p.Id) != true).ToArray();
            var offset = _rosterOffset < free.Length ? _rosterOffset : 0;
            for (int i = offset; i < Math.Min(free.Length, offset + pageSize); i++)
            {
                var candidate = free[i];
                var status = (candidate.Hold ?? "Ready for a Dock shift") + session.TrustLabel(candidate.Id);
                var details = $"{candidate.Job}  /  {candidate.Employer}\n{status}\nWages stay with the home property.";
                var name = candidate.Name.Length <= 12 ? candidate.Name : candidate.Name[..11] + "…";
                var label = $"{i + 1}. {name}";
                yield return new(label, candidate.Name, details,
                    () => candidate.Available ? session.StartShift(slot, candidate.Id, source!) : ShowRoster(slot, offset),
                    candidate.Available, $"{candidate.Id}.{details}");
            }
            if (free.Length > pageSize)
            {
                var next = offset + pageSize >= free.Length ? 0 : offset + pageSize;
                yield return new(next == 0 ? "First page" : "More staff", $"Staff slot {slot}",
                    $"Show employees {next + 1} to {Math.Min(free.Length, next + pageSize)} of {free.Length}.",
                    () => ShowRoster(slot, next));
            }
            if (free.Length == 0)
                yield return new("Employees", "No free employees",
                    "Hire an employee through the usual agency.\nSet up their home and pay them there.\nReturn here to assign a Dock shift.",
                    () => Navigate(Page.Staff));
            yield break;
        }
        var worker = Find(slot);
        var title = $"{worker?.Name ?? "Unavailable"}  /  {current}";
        foreach (var role in new[] { Chapter4Role.Clerk, Chapter4Role.Mechanic, Chapter4Role.Loader, Chapter4Role.Unassigned })
        {
            if (worker == null || role == current ||
                role == Chapter4Role.Loader && (accounts.Loaders > 0 || !worker.Handler)) continue;
            var benefit = role switch
            {
                Chapter4Role.Clerk => "One hour faster processing, down to 1h.",
                Chapter4Role.Mechanic => "Add 3 reliability points, up to 100%.",
                Chapter4Role.Loader => "Carry outbound freight from the pier to the ship.",
                _ => "Clear the current duty and keep the slot."
            };
            yield return new(role.ToString(), title, $"{benefit}\nApplies to future departures.",
                () => session.Assign(slot, role));
        }
        yield return new("Release", title,
            "End this Dock shift.\nThey keep their job at the home property.",
            () => session.Release(slot), true);
    }

    internal static readonly (Page Group, Chapter4Upgrade Track, string Benefit)[] Tracks =
    {
        (Page.Dock, Chapter4Upgrade.Storage, "Increase storage to 150 units."),
        (Page.Dock, Chapter4Upgrade.StaffSlots, "Expand the roster to four employees."),
        (Page.Dock, Chapter4Upgrade.Processing, "Reduce base processing time to 3h."),
        (Page.Dock, Chapter4Upgrade.Efficiency, "Reduce base operating costs by 10%."),
        (Page.Ship, Chapter4Upgrade.Capacity, "Increase ship capacity to 120 units."),
        (Page.Ship, Chapter4Upgrade.Speed, "Reduce travel time to 18h."),
        (Page.Ship, Chapter4Upgrade.Reliability, "Raise base reliability to 95%."),
        (Page.Ship, Chapter4Upgrade.Risk, "Reduce incident risk to 15%."),
        (Page.Specialties, Chapter4Upgrade.Evasion, "Preview delays while the ship is underway."),
        (Page.Specialties, Chapter4Upgrade.Deception, "Unlock the full payment incident choice."),
        (Page.Specialties, Chapter4Upgrade.Concealment, "Increase partial payments from 50% to 80%."),
        (Page.Specialties, Chapter4Upgrade.Influence, "Unlock the reduced heat incident choice\nand paid relief during a federal case.")
    };

    private static IEnumerable<Item> Upgrades(Chapter4Session session, Chapter4Office office,
        IWalletWorld wallet, Page page)
    {
        var accounts = office.Dock.Accounts;
        foreach (var (group, track, benefit) in Tracks)
        {
            if (group != page) continue;
            var name = track == Chapter4Upgrade.StaffSlots ? "Staff slots" : track.ToString();
            var price = accounts.UpgradePrice(track);
            var paused = accounts.BonusesPaused ? "\nPay overdue bills to restore bonuses." : "";
            if (price > 0)
                yield return new(name, name + " upgrade", $"{benefit}\nPrice  {Money(price)}{paused}" +
                    Shortfall(wallet, price),
                    () => session.Pay(wallet, Chapter4Payment.Upgrade, track), true);
            else if (accounts.Upgrades.HasFlag(track))
                yield return new(name, name + " installed", $"{benefit}{paused}\nReturn to the office.", () => true);
        }
    }
}
