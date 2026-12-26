using OrganizedCrime.Core.Time;
using System.Text.Json.Serialization;

namespace OrganizedCrime.Model;

internal enum Chapter4Payment { Reward, Purchase, Upgrade, Invoice, Intervention, Construction, CrewSupport, HearingFund, ReleaseShip, BuyBack }
internal enum Chapter4Transfer { Stage, Withdraw, Claim }
internal enum Chapter4Delivery { None, Player, Crew }

internal sealed record Chapter4CargoIntent(Chapter4Transfer Kind, int Units, int Before, int Space)
{
    internal int Delta => Kind == Chapter4Transfer.Stage ? -Units : Units;

    internal Chapter4Shipment? ApplyTo(Chapter4Shipment? trip, long now)
    {
        if (trip is null || Units is <= 0 or > 480 || Before < 0 || Space < 0 ||
            Before + (long)Delta is < 0 or > int.MaxValue || Delta > Space) return null;
        var next = Kind switch
        {
            Chapter4Transfer.Stage when !trip.Supplied => trip.StageCargo(trip.Kind, Units, now),
            Chapter4Transfer.Withdraw when !trip.Supplied => trip.Withdraw(Units, Space, now),
            Chapter4Transfer.Claim when Units == trip.ClaimUnits => trip.Claim(Space, now),
            _ => trip
        };
        return next == trip ? null : next;
    }
}

internal sealed record Chapter4Stack(int Slot, string Product, string Packaging, int Quality, int Count, int PackSize)
{
    internal bool Valid => Slot is >= 0 and < 16 && !string.IsNullOrWhiteSpace(Product) &&
        !string.IsNullOrWhiteSpace(Packaging) && Count > 0 && PackSize is > 0 and <= 480;
}

internal sealed record Chapter4Deposit(Chapter4Stack Before, int Packages)
{
    internal int Units => Packages * Before.PackSize;
    internal int Remaining => Before.Count - Packages;
    internal bool Fits(Chapter4Dock dock) => Before is { Valid: true } && Packages > 0 &&
        Packages <= Before.Count && Packages <= (dock.StorageLimit - dock.Freight) / Before.PackSize &&
        dock.Accounts.Owned && dock.Trip is { IsClosed: true, ClaimUnits: 0 } && dock.Uncollected == 0 &&
        dock.Pending is null && dock.Cargo is null && dock.Delivery == Chapter4Delivery.None;
}

internal sealed record Chapter4Intent(Chapter4Payment Kind, Chapter4Upgrade Upgrade, float Before, int Delta)
{
    internal bool IsValid => float.IsFinite(Before) && Before >= 0 && Delta != 0 &&
        Before + Delta >= 0 && Math.Abs((double)(Before + Delta) - Before - Delta) <=
            Release1SmallCourtesyRewardIdentity.FixedVerificationTolerance;
}

internal sealed record Chapter4Order(Chapter3DemandProductType Product, bool Visited,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? ProductId = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int Produced = 0)
{
    internal int Quantity => Chapter3DemandPolicy.QuantityFor(Product);
    internal bool Valid => Enum.IsDefined(Product) && Produced >= 0 && Produced <= Quantity &&
        (ProductId is null ? Produced == 0 : !string.IsNullOrWhiteSpace(ProductId)) &&
        (Visited || Produced == 0);
}

// Version identifies one office view. Story revisions only change at plot milestones.
internal sealed record Chapter4Dock(
    long Version, long Minute, Chapter4DockAccounts Accounts, FederalPressure Pressure,
    Chapter4Order? Order = null, Chapter4Shipment? Trip = null, bool Authored = false,
    int Uncollected = 0, bool Promised = false, bool ArthurConfides = false, Chapter4Intent? Pending = null,
    Chapter4CargoIntent? Cargo = null, bool ToldArthur = false,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int Freight = 0,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int Credit = 0,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] Chapter4Delivery Delivery = default,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] Chapter4Deposit? Deposit = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] FederalInquiry? Inquiry = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool HearingFund = false)
{
    // Freight stays in the manifest's source until a physical handoff.
    // A route can restart on reload without duplicating or losing stock.
    internal int Batch => Trip is { Stage: Chapter4ShipmentStage.Accepted, Kind: not Chapter4Contract.Import } trip
        ? Math.Min(80, trip.Quantity - trip.Staged) : 0;
    internal bool CanLoad => Batch > 0 && (Trip!.Supplied || Freight >= Batch);
    internal int Day => GameClock.Day(Minute);
    internal static bool ValidMinute(long now) => now >= 0 && now / GameClock.MinutesPerDay < int.MaxValue;
    internal static Chapter4Dock Initial => new(0, 0, Chapter4DockAccounts.Initial, FederalPressure.Initial);

    internal bool ValidFor(Chapter4Story story)
    {
        if (Version <= 0 || Version == long.MaxValue || !ValidMinute(Minute) || Day < story.LastChangedDay ||
            Accounts is not { IsValid: true } || Accounts.Owned != story.OwnsDock ||
            HearingFund && story.Stage != Chapter4Stage.Complete ||
            Freight < 0 || Freight > StorageLimit ||
            Credit is < 0 or > 1023 || Credit > 0 && Trip is null ||
            Accounts.Owned && (Accounts.LastDay != Day || Accounts.PurchaseDay > story.LastChangedDay) ||
            Pressure is not { IsValid: true } || Pressure.LastDay != Day ||
            (story.Stage == Chapter4Stage.Finale) != (Order is not null) ||
            Order is { Valid: false } ||
            Promised && story.Stage < Chapter4Stage.ArthurQuestions ||
            ToldArthur && (!Promised || story.Stage < Chapter4Stage.PurchaseOffered) ||
            ArthurConfides != (ToldArthur && story.Stage == Chapter4Stage.Complete))
            return false;

        if (Trip is null)
        {
            if (Authored || Uncollected != 0 || Pressure.LastDispatchedId != 0 ||
                story.Stage > Chapter4Stage.FirstContract) return false;
        }
        else if (!Trip.IsValid || Trip.LastMinute > Minute || story.Stage < Chapter4Stage.FirstContract ||
            Authored && Trip.Kind != Chapter4Contract.Commission ||
            (Trip.LocalCost != 0 || Trip.CrewRate != 0) && (story.Stage != Chapter4Stage.Complete || Authored) ||
            Uncollected != 0 && Uncollected != Trip.Reward ||
            (Trip.Dispatched ? Pressure.LastDispatchedId != Trip.Id : Pressure.LastDispatchedId >= Trip.Id) ||
            (Trip.Dispatched && !Trip.IsSettled) != (Pressure.LastDispatchedId != Pressure.LastResolvedId))
            return false;
        if (Inquiry != null && (story.Stage != Chapter4Stage.Complete || !Inquiry.ValidFor(this)) ||
            Trip is { Seized: true } && Inquiry?.Shipment != Trip.Id) return false;
        if (!Enum.IsDefined(Delivery) || Delivery != Chapter4Delivery.None &&
            (!CanLoad || Cargo is not null || Delivery == Chapter4Delivery.Crew && Accounts.Loaders == 0))
            return false;
        if (Deposit is not null) return Deposit.Fits(this);
        if (Cargo is not null) return Pending is null && Cargo.ApplyTo(Trip, Minute) is not null;
        if (Pending is not { } intent) return true;
        return intent.IsValid && intent.Delta == Quote(story, intent.Kind, intent.Upgrade, intent.Before);
    }

    // Arrears can pause the expansion, but cannot erase cargo already in storage.
    internal int StorageLimit => Accounts.StorageLimit;

    internal const int HearingPrice = 50000;
    internal int LocalRate(int rate) => HearingFund ? Math.Max(0, rate - 5) : rate;
    internal bool Impounded => Inquiry?.Held(Day) == true;
    internal bool ReviewsOpen => Inquiry?.Open(Day) == true;
    internal Chapter4PierPlan? NextPier => !Impounded && !ReviewsOpen && Accounts is
        { Owned: true, OwnedTripCompleted: true, PierLevel: < 6, AmountDue: 0 } &&
        Trip is { IsClosed: true } && Uncollected == 0
            ? Chapter4PierPlan.For(Accounts.PierLevel + 1) : null;

    // The native wallet is a float. At $100M it moves in $8 steps. Pay only
    // a representable delta and include the rest in the next settlement.
    internal int WalletReward(float balance)
    {
        if (Uncollected <= 0 || !float.IsFinite(balance) || balance < 0) return 0;
        var due = Uncollected + Credit;
        var after = balance + due;
        if (new Chapter4Intent(Chapter4Payment.Reward, Chapter4Upgrade.None, balance, due).IsValid) return due;
        if ((double)after - balance > due) after = MathF.BitDecrement(after);
        var amount = (double)after - balance;
        return amount > 0 && amount <= due && due - amount <= 1023 ? (int)amount : 0;
    }

    internal int Quote(Chapter4Story story, Chapter4Payment kind, Chapter4Upgrade upgrade, float balance = 0)
    {
        if (kind != Chapter4Payment.Upgrade && upgrade != Chapter4Upgrade.None) return 0;
        return kind switch
        {
            Chapter4Payment.Purchase when story.Stage == Chapter4Stage.PurchaseOffered &&
                Trip is { IsClosed: true } && Uncollected == 0 => -Chapter4DockAccounts.PurchasePrice,
            Chapter4Payment.Reward => WalletReward(balance),
            Chapter4Payment.BuyBack when story.Stage == Chapter4Stage.Complete && Inquiry?.Order?.Title is { } title =>
                -title.Price,
            Chapter4Payment.ReleaseShip when story.Stage == Chapter4Stage.Complete && Inquiry != null =>
                -Inquiry.QuoteRelease(Day),
            Chapter4Payment.HearingFund when story.Stage == Chapter4Stage.Complete && !HearingFund => -HearingPrice,
            Chapter4Payment.CrewSupport when story.Stage == Chapter4Stage.Complete && Inquiry != null =>
                -Inquiry.SupportCost,
            Chapter4Payment.Invoice when Accounts.AmountDue <= int.MaxValue => -(int)Accounts.AmountDue,
            Chapter4Payment.Upgrade => -Accounts.UpgradePrice(upgrade),
            Chapter4Payment.Construction when story.Stage == Chapter4Stage.Complete && NextPier is { } plan =>
                -plan.Cost(Accounts.Upgrades),
            Chapter4Payment.Intervention when Pressure.CaseActive && !Pressure.InterventionUsed &&
                Accounts.Stats.Influence => -FederalPressure.InterventionCost,
            _ => 0
        };
    }

    internal Chapter4Dock Advance(long minute) => this with
    {
        Minute = minute,
        Pressure = Pressure.AdvanceClock(Minute, minute),
        Accounts = Accounts.Advance(GameClock.Day(minute))
    };
}
