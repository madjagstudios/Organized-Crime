using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using static OrganizedCrime.Model.Chapter4Stage;
using static OrganizedCrime.Model.Release1MissionState;

namespace OrganizedCrime.Runtime;

internal sealed record OfficeRecords(Release1StoryState Story, Chapter3State? Warehouse,
    string? MissionKey = null, string? ActiveEntry = null, bool WarehousePending = false, LocalPressureTier? Tier = null);
internal sealed record DeskEntry(string Title, string Tag, string Body);

internal sealed record OfficeJournal(int Chapter, string Role, string Title, string Objective,
    DeskEntry[] Jobs, DeskEntry[] Mail, DeskEntry[] Dates, DeskEntry[] Files)
{
    // The stage advances before its dialogue has been acknowledged. Neither a
    // second terminal nor reopening a save should disclose an unread scene.
    internal static Chapter4Stage Known(Chapter4Stage stage, bool pending) =>
        pending && stage > Waiting ? stage - 1 : stage;

    internal static DeskEntry[] Archive(Chapter4Stage known, bool family = false)
    {
        if (family || known < FirstContract) return Array.Empty<DeskEntry>();
        var files = new List<DeskEntry>
        {
            new("Wedding prints", "SENT MAIL", "Arthur wrote\nCan you get me a better copy? The one over the fireplace is going green.\n\nVince replied\nYou want the one where you're smiling or the one where your tie's straight?"),
            new("Friday cover", "SHIFT BOOK", "Leo needs Friday afternoon for the school play. I've put my name down for his shift.\n\nDon't take it out of his hours. He covered me twice last winter.\n\nV.")
        };
        if (known >= SecondContract)
            files.Add(new("Next week", "CALENDAR", "Monday     Meet the electrician at eight.\nTuesday    Take the truck in.\nThursday   Pick up the wedding prints.\n\nAsk for two. Arthur will say he only needs one."));
        if (known >= Scrutiny)
            files.Add(new("Two copies", "ROSTER", "Original     Office lead     Vince\nRevision    Office lead     Pending\n\nThe revised sheet was filed two days before Nell asked you to cover. The approval line is blank."));
        if (known >= PurchaseOffered)
        {
            files.Add(new("Handover notice", "ORIGINAL", "The Boss approved a permanent replacement before you met Vince. Your name is on the attached sheet.\n\nIn Vince's handwriting\nNell thought it was cover. Arthur didn't even know they were looking."));
            files.Add(new("Assurance withdrawn", "LETTER", "The federal office has withdrawn its written assurance to Vince. The date matches the morning he disappeared.\n\nHe saved both letters in the same folder. Under the second one he typed a single line.\n\nNeither of them meant it."));
        }
        if (known >= Complete)
            files.Add(new("Two copies, as ordered", "PHOTO SHOP", "Dear Vince,\n\nYour prints are ready for collection. We fixed the colour on both copies and left the edges as you asked.\n\nYou were right about the tie. Nobody's going to notice."));
        return files.ToArray();
    }

    private static string Brief(string key) => key switch
    {
        Release1MissionCatalog.SmallCourtesy => "Follow Nell's first message to the drop.",
        Release1MissionCatalog.WrongAddress => "Recover the package and check the handoff point in your journal.",
        Release1MissionCatalog.RoomWithNoName => "Use the storage closet inside family HQ. Check your journal for the current handoff.",
        Release1MissionCatalog.ShortNotice => "Check Nell's request and meet the supply deadline.",
        Release1MissionCatalog.KeepTheLightsOff => "Keep the requested operation shut down until the agreed time.",
        _ => "Bring the envelope to the family closet at HQ."
    };

    private static string WarehouseTask(Chapter3State state)
    {
        if (state.Ledger.HasOpenMakeGood) return "Settle the outstanding make-good with Nell.";
        if (state.Cuts.Entries.Any(c => c.Status == Chapter3WeeklyCutStatus.Due))
            return "A family cut is due. Check Nell's message before taking another job.";
        if (state.ActiveDemand is { } demand)
            return $"{demand.ProductName} at the family locker. {demand.Delivered} of {demand.Quantity} handed over. Due on day {state.CalendarDay(demand.DueDay)}.";
        if (state.JobBoard.ActiveJob is { } job)
            return $"An assignment is in progress. Complete it by day {state.CalendarDay(job.DeadlineDay)}. Check Family Work.";
        if (state.WarehouseOffer is { Purchased: false }) return "Nell has offered the Syndicate Warehouse. Review the terms in Upgrades.";
        if (state.JobBoard.OpenOffer != null) return "Nell has a new offer. Check your phone for the terms.";
        return state.WarehouseOffer?.Purchased == true
            ? "Keep up with weekly cuts and warehouse orders. Check Family Work for new assignments."
            : "Work through Nell's assignments to earn the warehouse offer.";
    }

    internal const string CaseTag = "FEDERAL CASE";
    internal static string Loss(FederalInquiry file) => file.Cash > 0 ? $"Payment seized   ${file.Cash:N0}" :
        file.Units > 0 ? $"Freight seized   {file.Units} units" : "No payment or freight seized.";

    internal static string Impound(FederalInquiry file, int day) =>
        $"Ship impounded until day {file.ShipReleaseDay}.\nNo orders or pier work. Bills continue.\n" +
        (file.Open(day) ? "Finish the reviews for early release at HQ.\nMissed visits or staff left alone add $100,000."
            : $"See Nell at HQ (F5) to pay ${file.ReleaseFee:N0}.\nOr wait for free release.");

    internal static string CaseReport(FederalInquiry file, int day)
    {
        var lines = new List<string> { $"Shipment {file.Shipment}   /   Day {file.Opened}", Loss(file) };
        foreach (var site in new[] { file.First, file.Second })
        {
            if (site == null) continue;
            var q = site.Report?.Interview;
            var status = q?.Pending(day) == true ? $"Return day {q.ReturnDay}" :
                site.Visited ? "Visited" : !file.Holds(site.Code, day) ? "Released" : q != null ? "Answer" : "Visit";
            // Two properties and two refusals still need to fit the six-line card.
            if (q != null && q.ResumeDay > day)
            {
                var worker = site.Report!.Witness!;
                status = $"{(worker.Length > 12 ? worker[..9] + "..." : worker)} off until day {q.ResumeDay}";
            }
            var prefix = status + "   /   ";
            int room = 52 - prefix.Length;
            lines.Add(prefix + (site.Name.Length > room ? site.Name[..(room - 3)] + "..." : site.Name));
        }
        if (file.FollowUp(day)?.Report?.Interview is { } review)
        {
            lines.Add($"Sign before day {review.Deadline}. F5 at the door.");
            if (!file.Held(day)) lines.Add("Pier expansion waits for all reviews to close.");
        }
        else if (file.Open(day))
        {
            lines.Add("Use F5 at each door. Answer for staff or step aside.");
            if (!file.Held(day)) lines.Add($"Pier work resumes after visits or day {file.ReleaseDay}.");
        }
        else lines.Add(file.First == null ? "No properties listed." : "Property review closed. Check Staff for shifts.");
        if (file.Held(day)) lines.Add($"Ship held to day {file.ShipReleaseDay}. Release at HQ.");
        return string.Join("\n", lines);
    }

    private static string Outcome(FederalRaidReport report, FederalInquiry file, int day)
    {
        if (report.Interview is not { } q) return "They logged the original shipment. No further losses.";
        if (q.Answer == FederalAnswer.Waiting)
            return day < file.ReleaseDay ? "Your answer is pending. Press F5 at the entrance." : "The deadline passed without a reply.";
        var outcome = q.Answer switch
        {
            FederalAnswer.Alone when q.Supported => "Crew support paid. Refusal lifted.",
            FederalAnswer.Alone => q.ResumeDay > day ? $"Off until day {q.ResumeDay}. See Crew support in Dispatch." : "No further hold on shifts.",
            FederalAnswer.Signed => "You signed the statement. Review closed.",
            _ => q.Pending(day) ? $"Return from day {q.ReturnDay} to sign before day {q.Deadline}." : "The follow-up expired."
        };
        return (q.Answer == FederalAnswer.Alone ? "You stepped aside." : "You backed them up.") +
            $" Trust {q.Trust:+0;-0;0}. {outcome}";
    }

    private static void Campbell(OfficeRecords records, int day, Chapter4Dock? business,
        List<DeskEntry> jobs, List<DeskEntry> mail)
    {
        var chief = records.Story.ChiefRecord;
        if (chief == null || chief.State == Release1ChiefState.Adopted && !chief.ProtectionOffered) return;
        var covered = Release1ChiefLedger.IsProtected(chief, day);
        var cost = business?.LocalRate(OfficeWeb.LocalCost(chief, records.Tier, day)) ?? 0;
        var consequence = business == null ? "Check the local police page at either office." :
            cost == 0 ? "No local cut on new Dock jobs." :
            $"Local delays cost {cost}% on new cash jobs. Check Dispatch before sailing.";
        var (subject, line) = chief switch
        {
            { LockdownEngaged: true } => ("Every light on", "I put every car on the road tonight. They took my boy off his beat to do it. You think I wanted him out there?"),
            { State: Release1ChiefState.Declined } => ("Your answer", "You said no. My boy heard me make that call. Now he wants to know why the chief takes cash."),
            { State: Release1ChiefState.DemandOpen, DemandRound: > 1 } => ("Carbon paper", "The price went up. My boy kept the carbon copy of your booking sheet. He learned that trick from me."),
            { State: Release1ChiefState.DemandOpen } => ("The blue folder", "Your file is on my desk. My son just got his badge. He still believes everything in a blue folder goes to court."),
            { ProtectionPurchases: > 1 } when covered => ("Another week", "Your week is paid. My boy asked for a transfer. He said he was tired of seeing the same names crossed out."),
            _ when covered => ("The duty roster", "Your cover is on the roster. My boy put his finger on the blank line and asked who used to work that beat."),
            { ProtectionPurchases: > 0 } => ("End of cover", "Your week ran out. My son put his name back on the roster. You can buy another week. I can't make him forget the first."),
            { ProtectionOffered: true } => ("A standing offer", "I can give you a week at a time. Call it protection. My boy calls it something else. He won't sit across from me at breakfast."),
            _ => ("The empty folder", "You paid. I gave you my word. My son saw me put an empty folder back in the cabinet. He hasn't called me Dad since.")
        };
        if (business?.HearingFund == true)
        {
            subject = "In the gallery";
            line = "Luke took the stand. He read my name into the record and I had to sit there and listen. He saved me a seat beside him afterward.";
            mail.Add(new("My own name", "LUKE CAMPBELL",
                "Your crew came to the hearing. One of them said it was the first time she could miss a shift and still pay rent. Dad stayed until the end."));
        }
        else if (cost > 0)
            mail.Add(new("A day in court", "LUKE CAMPBELL",
                "I'm the chief's son. I kept the copy. I'll testify, but your crew can't miss work for free.\n\nFund hearings in Dispatch covers lost wages for $50,000. Local costs fall by five percentage points."));
        mail.Add(new(subject, "CHIEF CAMPBELL", line + "\n\n" + consequence));
        var reply = Release1ChiefLedger.IsUnpaid(chief)
            ? $"Settle ${chief.Demand:N0} or leave the file open. Cooling alone leaves the debt."
            : covered ? $"Covered until day {chief.ProtectedUntilDay}. Only local patrols answer to Campbell."
            : chief.ProtectionOffered ? "The police site offers a week of cover. Renewal is optional."
            : "Campbell cleared the file. The federal office keeps its own records.";
        // The journal opens on the last entry added. Keep routine cover behind
        // the current assignment without demoting a demand or a lockdown.
        var optional = chief.ProtectionOffered && !chief.LockdownEngaged &&
            !Release1ChiefLedger.IsUnpaid(chief) && business?.HearingFund != true;
        var index = optional && jobs.Count > 0 ? jobs.Count - 1 : jobs.Count;
        jobs.Insert(index, new("The blue folder", "LOCAL POLICE", $"{subject}\n\n{reply}\n\n{consequence}"));
    }

    private static void Investigators(FederalInquiry file, List<DeskEntry> jobs, List<DeskEntry> mail)
    {
        var memory = file.History switch
        {
            PriorReview.Missed => "You missed a visit. Both addresses get an extra day of review.",
            PriorReview.Unsigned => "We never got your signature. Add one day to this review.",
            PriorReview.Signed => "You signed last time. I cut one day off this review.",
            PriorReview.Alone => "I remember who answered alone. This time I'd like your account.",
            PriorReview.Visited => "You made the rounds last time. We still have questions.",
            _ => "I have Vince's last timecard. Reed has the copy."
        };
        var clue = file.PreviousCases switch
        {
            0 => "Vince called my desk three times that night. The first two messages are blank. On the third he asks me to call Arthur.",
            1 => "Reed found the call sheet. Someone marked Vince safe before anybody picked up the phone.",
            _ => "The initials on that call sheet are mine. I was told he'd be safe. I should have called him back."
        };
        mail.Add(new("The third call", "AGENT MARA VALE", clue + "\n\n" + memory));
        jobs.Add(new("The call sheet", "AGENT ELI REED",
            $"Waterfront file {file.PreviousCases + 1}   /   Initial review ends day {file.ReleaseDay}\n\n" +
            (file.PreviousCases == 0 ? "Vale wants the original. Vince wrote a wedding date in the margin." :
             file.PreviousCases == 1 ? "The signature on my copy came before the call. Vale won't look me in the eye." :
             "I gave Vale the original. She signed a correction in front of me. It won't bring Vince back.") +
            "\n\n" + memory));
    }

    internal static OfficeJournal Read(OfficeRecords records, Chapter4SaveEnvelope? save, long minute,
        bool family, Chapter4Reminder? reminder)
    {
        var jobs = new List<DeskEntry>();
        var mail = new List<DeskEntry>();
        var dates = new List<DeskEntry>();
        var chapter = 1;
        string role = "Associate", title = "Family work", objective = "Check Nell's latest message.";
        foreach (var def in Release1MissionCatalog.All)
        {
            var mission = records.Story.Missions.FirstOrDefault(m => m.MissionKey == def.MissionKey);
            if (mission is null || mission.State == Locked) break;
            chapter = def.Chapter;
            if (Release1PresentationPlanner.PendingDeliveryText(records.Story, mission) is { } payment)
            {
                title = def.Title;
                objective = payment;
                jobs.Add(new(title, $"CH {chapter}   /   Save required", payment));
                break;
            }
            var done = mission.State == Satisfied;
            var status = done ? "Complete" : mission.State switch
            {
                Accepted or Active => "Active", Abandoned or MakeGoodOffered or MakeGoodActive => "Make good",
                RecoveryActive or RecoveryAvailable => "Recovery", _ => "Offered"
            };
            var body = mission.State switch
            {
                Satisfied => $"Assignment complete. Filed after attempt {mission.Attempt}.",
                Abandoned or MakeGoodOffered or RecoveryAvailable => "Check in with Nell to get this job back on track.",
                _ when records.MissionKey == def.MissionKey && !string.IsNullOrWhiteSpace(records.ActiveEntry)
                    => records.ActiveEntry,
                Offered or Deferred => "Reply to Nell on your phone to review the assignment.",
                _ => Brief(def.MissionKey)
            };
            jobs.Add(new(def.Title, $"CH {chapter}   /   {status}", body));
            if (!done)
            {
                title = def.Title;
                objective = body;
                if (mission.DeadlineGameTimeHours is double due)
                {
                    var left = (long)Math.Ceiling(due * 60 - minute);
                    dates.Add(new(title, "DEADLINE", left <= 0 ? "Window ended. Check the journal." :
                        $"{left / 60}h {left % 60}m left on the current assignment."));
                }
                break;
            }
            if (def.MissionKey == Release1MissionCatalog.TheEnvelope)
            {
                mail.Add(new("Deposit received", "NELL", "The envelope is here. Everything's accounted for. Keep this copy for your records."));
                if (records.Warehouse?.Phase != Chapter3Phase.Active && (save?.Story.Stage ?? Waiting) == Waiting)
                {
                    title = def.Title;
                    objective = "Deposit received. Sleep until tomorrow, then check your phone for family work.";
                    jobs[^1] = new(title, $"CH {chapter}   /   Complete", objective);
                }
            }
        }
        if (chapter == 2) role = "Family contact";
        var stage = save?.Story.Stage ?? Waiting;
        var lead = stage == Waiting ? reminder?.Entry.Text : null;
        if (records.Warehouse is { Phase: Chapter3Phase.Active } state)
        {
            chapter = 3;
            role = records.WarehousePending ? "Handover pending" :
                state.WarehouseOffer?.Purchased == true ? "Warehouse owner" : "Family member";
            title = "Family work";
            objective = lead ?? (records.WarehousePending
                ? "Warehouse paid for. Sleep or reload your saved game to finish the handover."
                : WarehouseTask(state));
            jobs.Add(new("Family work", "CH 3", $"{state.DemandsCompleted} warehouse orders completed.\n\n{objective}"));
            if (state.ActiveDemand is { } d)
                dates.Add(new("Family locker", "WAREHOUSE", $"{d.FreshCount} of {d.Quantity} made. {d.Delivered} handed over.\nDue on day {state.CalendarDay(d.DueDay)}."));
            if (state.JobBoard.ActiveJob is { } job)
                dates.Add(new("Family job", "DUE", $"Due on day {state.CalendarDay(job.DeadlineDay)}."));
            foreach (var cut in state.Cuts.Entries.Where(c => c.Status == Chapter3WeeklyCutStatus.Due))
                dates.Add(new($"Family cut   /   Day {state.CalendarDay(cut.DueDay)}", "PAYMENT DUE",
                    $"${cut.Amount:N0} due. Pay by day {state.CalendarDay(cut.GraceUntilDay)}."));
            if (records.WarehousePending)
                mail.Add(new("Warehouse handover", "NELL", "Payment received. Give me until the morning to get the place ready."));
            else if (state.WarehouseOffer?.Purchased == true)
                mail.Add(new("Warehouse keys", "NELL", "The Syndicate Warehouse is yours. The family locker stays here at HQ. Bring the orders to us."));
        }
        else if (lead != null) objective = lead;
        var pending = save?.PendingObjective != null;
        var known = Known(stage, pending);
        if (stage > Waiting)
        {
            chapter = stage == Finale ? 3 : 4;
            role = known >= DockOwned ? "Dock owner" : stage >= FirstContract ? "Acting manager" : role;
            title = stage == Finale ? "A Friend of the Family" : "Bigger Business";
            if (pending) objective = family ? "A message is waiting at the Dock in Northtown." : "Open Dispatch to read the waiting message.";
            else if (stage is Finale or AwaitingNews && reminder != null) objective = reminder.Entry.Text;
            else if (save?.Dock is { Delivery: Chapter4Delivery.Player }) objective = "Follow the arrows to Bay 01. Press F5 inside the stripes to load.";
            else if (save?.Dock is { Delivery: Chapter4Delivery.Crew }) objective = "Your Handler is loading the ship. Check the manifest in Dispatch.";
            else if (save?.Dock?.Trip is { ClaimUnits: > 0 } claim)
                objective = $"Claim {claim.ClaimUnits} units of freight in Dispatch before starting a new job.";
            else if (save?.Dock?.Trip is { IsClosed: false } trip)
                objective = $"Shipment {trip.Stage.ToString().ToLowerInvariant()}. {trip.Staged} of {trip.Quantity} units staged. Check Dispatch at the Dock.";
            else if (save?.Dock?.Uncollected > 0) objective = "Collect the shipment payment at the Dock.";
            else if (stage == Complete) objective = "The Dock is yours. Choose a contract or expand the pier.";
            else objective = Chapter4StoryPresentation.For(save!.Story)!.Objective;
            if (known >= Finale) jobs.Add(new("A Friend of the Family", "CH 3",
                stage == Finale ? objective : known == Finale ? "Meet Vince on the waterfront and complete his warehouse order." :
                "Vince found a new name on the roster. He promised to call."));
            if (known >= FirstContract) mail.Add(new("The top drawer", "NELL", "He hasn't come in. His keys are in the top drawer. Cover his desk until I hear something."));
            if (known >= ArthurQuestions) mail.Add(new("If he calls", "ARTHUR", "The Boss raised me. Vince was my best man. If he calls, let me hear it from you first."));
            if (known >= PurchaseOffered) mail.Add(new("I believe you", "NELL", "Arthur and I had no idea. Now I know who signed that order. Whatever happens next, I'm with you."));
            if (known >= Complete) mail.Add(new("After the meeting", "ARTHUR", save!.Dock?.ArthurConfides == true ?
                "You kept your word about Vince. I won't forget that. The Boss has been asking about you." :
                save!.Dock?.Promised == true ? "You said you'd call. I waited by the phone." : "I need some time alone."));
            if (chapter == 4) jobs.Add(new(title, known == Complete ? "CH 4   /   Complete" : "CH 4   /   Active",
                known == Complete ? Chapter4StoryPresentation.For(save!.Story)!.Objective : objective));
            if (save?.Dock?.Trip is { IsClosed: false, ClaimUnits: 0 } manifest)
            {
                var remaining = manifest.Deadline - minute;
                dates.Add(new("Shipping window", "DOCK", remaining < 0 ? "Deadline passed. Check Dispatch." :
                    $"{remaining / 60}h {remaining % 60}m remaining.\n{manifest.Staged} of {manifest.Quantity} units staged."));
            }
            if (known >= DockOwned && save?.Dock?.Accounts is { Owned: true } accounts)
            {
                var balance = accounts.AmountDue > 0 ? $"${accounts.AmountDue:N0} outstanding. Pay through Dispatch." :
                    $"Current weekly costs   ${accounts.WeeklyCost:N0}";
                dates.Add(new("Dock expenses", "ACCOUNTS", $"Due on day {accounts.NextBillingDay}.\n{balance}" +
                    (accounts.BonusesPaused ? "\nBonuses are on hold until payment." : "")));
            }
        }
        Campbell(records, Core.Time.GameClock.Day(minute), known == Complete ? save?.Dock : null, jobs, mail);
        if (known == Complete && save?.Dock is { Inquiry: { } file } dock)
        {
            var day = Core.Time.GameClock.Day(minute);
            if (file.Order is { } order)
            {
                var summary = order.Summary(day, file.Opened);
                jobs.Add(new("Federal orders", "DISTRICT COURT", summary));
                mail.Add(new("They have a warrant", "NELL", (order.Lethal
                    ? "Vale called. The order says dead or alive. They won't wait for you to fire."
                    : "The agents have your picture. If they catch you at a review, they'll take you in.") +
                    "\n\n" + summary));
            }
            Investigators(file, jobs, mail);
            foreach (var site in new[] { file.First, file.Second })
            {
                if (site?.Report is not { } report) continue;
                var interview = report.Witness is { } witness
                    ? site == file.First
                        ? $"They asked {witness} when they last saw Vince."
                        : $"They questioned {witness} about who took over Vince's desk."
                    : "No employee statement was taken.";
                jobs.Add(new(site.Name, "RAID REPORT", $"{file.Agent(site)}   /   Shipment {file.Shipment}\n\n" +
                    (report.StorageInspected ? "Agents inspected the storage area. " : "Agents searched the premises. ") +
                    interview + "\n\n" +
                    Outcome(report, file, day)));
                if (report.Interview is { Answer: not FederalAnswer.Waiting } q)
                {
                    var letter = q.Supported
                        ? q.Trust < 0 ? "The money covers the missed shifts. I'll be back. I still remember who walked away."
                            : "I got the money. We're square. Next time, stand beside me."
                        : q.Answer == FederalAnswer.Alone
                        ? q.ResumeDay > 0 ? $"You let me take that alone. Find someone else for the Dock until day {q.ResumeDay}."
                            : "I thought you'd stand beside me. I'll still come in."
                        : q.Trust == 2
                            ? "You stood up for me again. I told them what I remembered about Vince. They cut a day off the review."
                            : "I was halfway through spelling my name when you stepped in. Vince used to do that. Thank you.";
                    mail.Add(new("After the questions", report.Witness!, letter));
                    if (q.Pending(day)) dates.Insert(0, new("Federal follow-up", CaseTag,
                        $"{site.Name}   /   Day {q.ReturnDay} to {q.Deadline - 1}\n\nSign at the entrance with F5. Pier expansion waits. The crew is free."));
                }
            }
            jobs.Add(new("The second address", CaseTag, CaseReport(file, day)));
            if (file.Next(day) is { } next)
            {
                dates.Insert(0, new("Property review", CaseTag,
                    $"Initial reviews end on day {file.ReleaseDay}. Check each entrance. Follow-ups and personal shift holds have separate dates."));
                if (dock.Uncollected == 0 && dock.Trip is { IsClosed: true })
                    objective = $"Check on the crew at {next.Name}. Press F5 at the entrance.";
                mail.Add(new("The second address", "NELL", (file.Second == null
                    ? "They came asking for Vince again." : "Same questions at both doors. They still have Vince down as the man in charge.") +
                    "\n\nI told them he was gone. They asked me to spell his name.\n\nGo see the crew. They should hear it from you."));
            }
            else if (file.FollowUp(day) is { } follow)
            {
                var q = follow.Report!.Interview!;
                if (dock.Uncollected == 0 && dock.Trip is { IsClosed: true })
                    objective = $"Return to {follow.Name} from day {q.ReturnDay}. Sign at the entrance with F5.";
                mail.Add(new("One more signature", "NELL", $"They let the crew go. They want you back at {follow.Name} from day {q.ReturnDay}. " +
                    $"Pier work waits for your statement or day {q.Deadline}."));
            }
            else if (file.First != null)
            {
                var visited = file.First.Visited && file.Second is not { Visited: false };
                var alone = new[] { file.First, file.Second }
                    .FirstOrDefault(s => s?.Report?.Interview?.Answer == FederalAnswer.Alone);
                var note = alone != null
                    ? $"{alone.Report!.Witness} called me after you left. I remember Vince sitting through a whole shift with me so I wouldn't have to face those questions alone."
                    : visited ? "The crew told me you showed up. Vince used to do that after a bad run."
                    : "They closed the file this morning. The property reviews are over.";
                mail.Add(new("After the review", "NELL", note +
                    (dock.ArthurConfides ? "\n\nArthur saved you a seat. He brought the wedding album." :
                        "\n\nI called Arthur. He let it ring.")));
            }
        }
        if (known == Complete && save?.Dock?.Pressure.OneIncidentFromCase == true)
        {
            mail.Add(new("The address book", "NELL",
                "Someone from the federal office read me an address from Vince's little black book. Then another. He used to carry that thing everywhere.\n\n" +
                (records.Story.ChiefRecord == null ? "This goes beyond the local police. " :
                    "Whatever you settle with Campbell, the other file stays open. ") +
                "Check the federal desk before you send the ship out."));
        }
        mail.Insert(0, new("The family office", "NELL", "Use this desk to check your work. The closets are on the other side of the room. I'll still call when I need an answer."));
        if (dates.Count == 0) dates.Add(new("No deadlines", "TODAY", "No timed assignment is on file. Check the journal for your next step."));
        if (jobs.Count == 0) jobs.Add(new(title, "CURRENT", objective));
        jobs.Reverse();
        mail.Reverse();
        return new(chapter, role, title, objective, jobs.ToArray(), mail.ToArray(), dates.ToArray(), Archive(known, family));
    }
}
