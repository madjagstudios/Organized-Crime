using OrganizedCrime.Model;
using static OrganizedCrime.Runtime.Chapter4Menu;

namespace OrganizedCrime.Runtime;

internal sealed record OfficeOffer(string Key, string Name, string Detail, int Price,
    string Status, Func<bool>? Buy);

internal static class OfficeCatalog
{
    internal static readonly string[] Groups = { "Warehouse", "Pier", "Dock", "Ship", "Specialties" };

    internal static IEnumerable<OfficeOffer> Read(string group, OfficeRecords records,
        Chapter4Session? session, Func<bool, bool> warehousePurchase, Release1.World.IWalletWorld wallet)
    {
        var saved = session?.Snapshot;
        var office = session?.Office;
        var dock = office?.Dock;
        var accounts = dock?.Accounts;
        var hold = saved?.PendingObjective != null ? "Read the waiting message at the Dock." :
            dock is { Pending: not null } or { Deposit: not null } or { Cargo: not null }
                ? "Resolve the pending transfer at the Dock first." : null;
        if (group == "Warehouse")
        {
            var warehouse = records.Warehouse;
            if (records.WarehousePending) hold = "Finish the handover after sleeping or loading your save.";
            else if (warehouse?.Ledger.HasOpenMakeGood == true) hold = "Settle the make-good with Nell first.";
            var active = warehouse is { Phase: Chapter3Phase.Active };
            var owned = active && warehouse!.WarehouseOffer?.Purchased == true;
            var tier = owned ? warehouse!.WarehouseCapacityTier : 0;
            var canBuy = active && !owned && warehouse!.WarehouseOffer != null;
            var description = owned ? $"Current employee limit   {Chapter3WarehouseCapacityTiers.CapacityForTier(tier)}" :
                "Room for 12 employees. The warehouse opens after you sleep or load your save.";
            yield return new("building", "Syndicate Warehouse", records.WarehousePending ? hold! : description,
                Chapter3PaymentTuning.WarehousePrice, records.WarehousePending ? "Paid" : owned ? "Owned" :
                    !canBuy ? "Wait for Nell's offer." : hold ?? "Available",
                canBuy && hold == null ? () => warehousePurchase(true) : null);
            for (int level = 2; level <= Chapter3WarehouseCapacityTiers.MaxTier; level++)
            {
                int count = Chapter3WarehouseCapacityTiers.UnlockThresholdForTier(level);
                var capacity = Chapter3WarehouseCapacityTiers.CapacityForTier(level);
                var available = owned && Chapter3WarehouseCapacityTiers.OpenOfferTier(true, tier,
                    warehouse!.DemandsCompleted) == level;
                yield return new($"staff{level}", $"Room for {capacity}", $"Employee limit   {Chapter3WarehouseCapacityTiers.CapacityForTier(level - 1)} to {capacity}\n" +
                    $"Completed orders   {warehouse?.DemandsCompleted ?? 0} of {count} required",
                    Chapter3PaymentTuning.CapacityPriceForTier(level),
                    tier >= level ? "Installed" : !owned ? "Buy the warehouse first." :
                    tier < level - 1 ? "Install the smaller expansion first." :
                    available ? hold ?? "Available" : "Complete more warehouse orders.",
                    available && hold == null ? () => warehousePurchase(false) : null);
            }
            yield break;
        }

        if (group == "Pier")
        {
            if (dock?.Impounded == true) hold ??= $"Ship impounded until day {dock.Inquiry!.ShipReleaseDay}.";
            if (dock?.ReviewsOpen == true) hold ??= "Property review. Check the federal case file.";
            for (int level = 1; level <= 6; level++)
            {
                var plan = Chapter4PierPlan.For(level);
                var installed = level <= (accounts?.PierLevel ?? 0);
                var ready = hold == null && saved?.Story.Stage == Chapter4Stage.Complete && dock?.NextPier == plan;
                int price = plan.Cost(accounts?.Upgrades ?? Chapter4Upgrade.None);
                string credit = plan.Price > price && !installed ? $"\nIncludes ${plan.Price - price:N0} credit for equipment." : "";
                var status = installed ? "Installed" : hold ?? (accounts?.Owned != true ? "Requires Dock ownership." :
                    saved?.Story.Stage != Chapter4Stage.Complete ? "Finish the chapter first." :
                    accounts.PierLevel + 1 != level ? "Complete the previous stage first." :
                    ready ? "Available" : "Finish one owner job, settle invoices and close the order.");
                yield return new($"level{level}", $"{level}   {plan.Name}", $"{plan.Area:N0} m²   /   {plan.Units} ship units\n{plan.Description}{credit}",
                    price, status, ready ? () => session!.Pay(wallet, Chapter4Payment.Construction) : null);
            }
            yield break;
        }

        foreach (var (category, track, benefit) in Tracks)
        {
            if (category.ToString() != group) continue;
            var installed = accounts?.Upgrades.HasFlag(track) == true;
            var price = Chapter4Upgrades.Price(track, true);
            var ready = hold == null && !installed && accounts?.UpgradePrice(track) == price;
            var name = track == Chapter4Upgrade.StaffSlots ? "Staff slots" : track.ToString();
            string status = installed ? "Installed" : hold ?? (accounts?.Owned != true ?
                "Requires Dock ownership." : !ready ? "Complete a successful trip as owner." : "Available");
            string current = office == null ? "" : category switch
            {
                Page.Dock => $"\n\nNow   {office.Stats.Storage} storage   /   {accounts!.StaffSlots} staff   /   {office.Stats.ProcessingHours}h processing",
                Page.Ship => $"\n\nNow   {office.Stats.Capacity} units   /   {office.Stats.TravelHours}h travel\n{office.Stats.Reliability}% reliability   /   {office.Stats.Risk}% risk",
                _ => ""
            };
            var paused = accounts?.BonusesPaused == true ? "\nPay outstanding bills to restore bonuses." : "";
            yield return new(track.ToString(), name, benefit + current + paused, price, status, ready ?
                () => session!.Pay(wallet, Chapter4Payment.Upgrade, track) : null);
        }
    }
}
