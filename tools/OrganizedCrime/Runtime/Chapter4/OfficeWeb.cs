using OrganizedCrime.Model;
using OrganizedCrime.Persistence;

namespace OrganizedCrime.Runtime;

internal enum OfficePayment { None, Demand, Protection, Intervention }

// A view of an existing offer, never an independent account. Do not expose
// the underlying pressure scores or unavailable future story mechanics.
internal sealed record OfficeWeb(string Standing, string Detail, string Heading,
    string Effect, string Alternative, OfficePayment Payment = OfficePayment.None,
    int Price = 0, long Revision = 0, bool Paid = false, bool ShowInfluence = false)
{
    // Keep the just-paid amount on the receipt even if a new offer is
    // available immediately. Standing and restrictions still come from live data.
    internal OfficeWeb Receipt(OfficeWeb previous) => this with
    {
        Heading = previous.Payment switch
        {
            OfficePayment.Demand => "Campbell's demand paid",
            OfficePayment.Protection => "Protection payment received",
            _ => "Intervention paid"
        },
        Effect = previous.Payment switch
        {
            OfficePayment.Demand => "The payment covers Campbell's demand. It leaves federal pressure alone.",
            OfficePayment.Protection => "You paid for seven days of local cover. Check the current end date on the left.",
            _ => "One day came off the hold. This payment has no effect on your local standing."
        },
        Alternative = previous.Payment == OfficePayment.Intervention ? Alternative :
            "Refresh the file for the latest terms. This receipt will close when you leave the site.",
        Payment = OfficePayment.None,
        Price = previous.Price,
        Paid = true,
        ShowInfluence = false
    };

    internal static int LocalCost(Release1ChiefRecord? file, LocalPressureTier? tier, int day)
    {
        if (file == null || tier == null || Release1ChiefLedger.IsProtected(file, day)) return 0;
        if (file.LockdownEngaged || tier == LocalPressureTier.Critical) return 20;
        if (tier == LocalPressureTier.Watched) return 10;
        return Release1ChiefLedger.IsUnpaid(file) ? 5 : 0;
    }

    internal static OfficeWeb Police(Release1ChiefRecord? file, LocalPressureTier? tier, int day)
    {
        if (tier == null || file == null)
            return new("Unavailable", "No current file", "Desk offline",
                "The local office has not confirmed your records. No payment can be made.",
                "Check back when Campbell's file is available.");

        var cover = Release1ChiefLedger.IsProtected(file, day);
        var detail = file.LockdownEngaged ? "Lockdown in effect" :
            cover ? $"Covered until day {file.ProtectedUntilDay}" : "No active protection";
        var standing = tier.Value.ToString();
        if (file.State is Release1ChiefState.Paying or Release1ChiefState.PayingProtection)
            return new(standing, detail, "Payment in review",
                "Campbell's office is checking the previous payment. A second charge is blocked.",
                "Check your messages for confirmation.");
        if (Release1ChiefLedger.IsUnpaid(file))
            return new(standing, detail, "Settle Campbell's demand",
                "This bribe clears local heat and Campbell's lockdown. It leaves federal pressure and active pursuits alone.",
                "You can leave this unpaid. Cooling off can lift a lockdown, but the demand remains.",
                OfficePayment.Demand, file.Demand, file.Revision);
        if (!file.ProtectionOffered)
            return new(standing, detail, "No open demand",
                "There is no local debt to settle. Campbell will contact you if he offers protection.",
                "Keeping a low profile lets local pressure cool over time.");
        if (Release1ChiefLedger.ProtectionRoom(file, day) < Release1ChiefProtection.CoverDaysPerPurchase)
            return new(standing, detail, "Protection on file",
                $"Cover is limited to {Release1ChiefProtection.MaxBankedDays} days ahead. There is no room for another full week.",
                "Return when seven days of cover or less remain.");
        var end = Math.Max(day, file.ProtectedUntilDay ?? day) + Release1ChiefProtection.CoverDaysPerPurchase;
        return new(standing, detail, cover ? "Extend protection" : "Buy protection",
            $"Campbell's cover runs until day {end}. It limits local enforcement for one more week. Your record stays on file.",
            "Protection is optional. It has no effect on a federal case.",
            OfficePayment.Protection, Release1ChiefProtection.ProtectionWeeklyPrice, file.Revision);
    }

    internal static OfficeWeb Federal(Chapter4SaveEnvelope? save, long? minute = null)
    {
        if (save?.Dock is not { } dock || save.Story.Stage < Chapter4Stage.FirstContract ||
            dock.Pressure.Tier == FederalTier.Inactive)
            return new("Inactive", "No restrictions", "No active case",
                "There is no federal case on file. No intervention is available.",
                "Local matters belong to the Hyland Police desk.");
        var pressure = minute is long now && Chapter4Dock.ValidMinute(now) && dock.Pending == null &&
            dock.Cargo == null && dock.Deposit == null && save.PendingObjective == null
            ? dock.Pressure.AdvanceClock(dock.Minute, now) : dock.Pressure;
        var quiet = pressure.IdleHoursToDrop == 0 ? "At minimum pressure. Local standing is separate." :
            $"Next drop in {pressure.IdleHoursToDrop}h of idle time. " +
            (pressure.LastResolvedId != pressure.LastDispatchedId ? "Paused until settlement." : "Breaks between trips add up.");
        var standing = pressure.Tier.ToString();
        var impound = dock.Inquiry?.Held(pressure.LastDay) == true ? dock.Inquiry : null;
        if (!pressure.CaseActive && impound != null)
            return new(standing, "Ship impounded", impound.FollowUp(pressure.LastDay) != null ? "Federal follow-up" :
                impound.Open(pressure.LastDay) ? "Property review" : "Federal impound",
                OfficeJournal.Impound(impound, pressure.LastDay), "Local payments do not release a ship.");
        if (!pressure.CaseActive && dock.Inquiry?.FollowUp(dock.Day) is { } site)
            return new(standing, "Departures cleared", "Federal follow-up",
                $"Visit {site.Name} from day {site.Report!.Interview!.ReturnDay}. Press F5 to sign your statement.",
                $"This review expires on day {site.Report.Interview.Deadline}. Pier expansion waits for all reviews.");
        if (!pressure.CaseActive && dock.ReviewsOpen)
            return new(standing, "Departures cleared", "Property review",
                "The ship is free to leave. Check in at the listed entrances to release crews and resume pier work.",
                $"Reviews end on day {dock.Inquiry!.ReleaseDay}. Any seized payment or freight stays on file.");
        if (pressure.OneIncidentFromCase && save.Story.Stage == Chapter4Stage.Complete)
            return new(standing, "Seizure risk", "One incident from a case",
                "A case impounds the ship and seizes 80% of the return, or 40% with Concealment.", dock.Inquiry switch
                {
                    null => quiet,
                    { PreviousCases: 0 } => "Repeat warrant. Arrests, property seizure and a 15% IRS levy.",
                    _ => "Maximum heat. Dead or alive, property seizure and a 30% IRS levy."
                });
        if (!pressure.CaseActive)
            return new(standing, "No federal hold", "Case desk",
                "This office only accepts a payment during a federal case. Current scrutiny does not block departures.", quiet);

        var days = pressure.RecoveryDaysRemaining;
        var detail = days == 1 ? "1 day on hold" : $"{days} days on hold";
        var wait = impound != null ? $"Separate ship impound to day {impound.ShipReleaseDay}. See Nell at HQ after reviews." :
            $"Free option   /   Wait until day {pressure.LastDay + days}. The hold lifts automatically.";
        if (pressure.InterventionUsed)
            return new(standing, detail, "Intervention recorded",
                "One day was removed from this hold. Only one bribe is allowed per case.", wait);
        if (save.PendingObjective != null || dock.Pending != null || dock.Deposit != null || dock.Cargo != null)
            return new(standing, detail, "Action required",
                "Check Dispatch at the Dock for a waiting message or an unfinished transfer.", wait);
        if (!dock.Accounts.Stats.Influence)
        {
            if (dock.Accounts.BonusesPaused && dock.Accounts.Upgrades.HasFlag(Chapter4Upgrade.Influence))
                return new(standing, detail, "Departures suspended",
                    "Influence is suspended. Settle overdue bills at the Dock to restore your benefits.", wait);
            return new(standing, detail, "Departures suspended",
                $"Influence unlocks a single ${FederalPressure.InterventionCost:N0} intervention to shorten the hold by one day.",
                wait, ShowInfluence: true);
        }

        return new(standing, detail, "Shorten the hold",
            (days == 1 ? "This bribe lifts the case hold today." : "This bribe removes one day from the hold.") +
            (dock.Inquiry != null ? " Seizures and property reviews are separate. Local pressure stays unchanged." :
                " One intervention per case. Local pressure stays unchanged."), wait,
            OfficePayment.Intervention, FederalPressure.InterventionCost, dock.Version);
    }
}
