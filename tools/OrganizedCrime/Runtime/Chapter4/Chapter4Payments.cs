using OrganizedCrime.Model;
using OrganizedCrime.Runtime.Release1.World;

namespace OrganizedCrime.Runtime;

internal sealed partial class Chapter4Session
{
    // Freeze the exact quote and pre-image before calling the existing wallet.
    // On any ambiguous result leave a receipt for explicit reconciliation.
    internal bool Pay(IWalletWorld wallet, Chapter4Payment kind, Chapter4Upgrade upgrade = Chapter4Upgrade.None)
    {
        if (!Ready || _store.Load().Envelope != _view) return false;
        if (wallet.TryReadCashBalance(out var before) != Release1SmallCourtesyWorldReadStatus.Ready)
            return false;
        var delta = _dock.Quote(Story, kind, upgrade, before);
        var intent = new Chapter4Intent(kind, upgrade, before, delta);
        if (!intent.IsValid || !Commit(_dock with { Pending = intent })) return false;

        var pending = new Chapter4Session(_store, _now);
        if (pending._view is null || pending._dock.Pending != intent ||
            pending._dock.Version != _dock.Version + 1) return false;
        if (wallet.TryReadCashBalance(out var check) != Release1SmallCourtesyWorldReadStatus.Ready ||
            check != before)
        {
            // No wallet call has been attempted. Release only this reservation.
            pending.Save(Story, pending._dock with { Pending = null });
            return false;
        }
        if (_store.Load().Envelope != pending._view) return false;

        var status = delta < 0 ? wallet.TryDebitCashBalance(delta, -delta) : wallet.TryChangeCashBalance(delta);
        if (status is Release1SmallCourtesyWorldMutationStatus.Rejected or Release1SmallCourtesyWorldMutationStatus.Unavailable)
        {
            if (wallet.TryReadCashBalance(out var unchanged) == Release1SmallCourtesyWorldReadStatus.Ready &&
                unchanged == before)
                pending.Save(Story, pending._dock with { Pending = null });
            return false;
        }
        return status == Release1SmallCourtesyWorldMutationStatus.Succeeded && pending.Reconcile(wallet);
    }

    // Never mutate the wallet during recovery. An unexpected balance is held.
    internal bool Reconcile(IWalletWorld wallet)
    {
        if (_view is null || _dock.Pending is not { } intent || _store.Load().Envelope != _view ||
            wallet.TryReadCashBalance(out var after) != Release1SmallCourtesyWorldReadStatus.Ready ||
            after != intent.Before + intent.Delta) return false;
        var story = Story;
        var next = _dock with { Pending = null };
        var paid = -(long)intent.Delta;
        var accounts = next.Accounts;
        switch (intent.Kind)
        {
            case Chapter4Payment.Purchase:
                accounts = accounts.Purchase(story, next.Day, paid);
                story = story.Apply(Chapter4Event.DockPurchaseConfirmed, story.Revision, next.Day);
                break;
            case Chapter4Payment.Invoice:
                accounts = accounts.Pay(paid, accounts.AmountDueDay);
                break;
            case Chapter4Payment.Upgrade:
                accounts = accounts.Buy(intent.Upgrade, paid);
                break;
            case Chapter4Payment.Construction:
                if (next.NextPier is not { } plan || paid != plan.Cost(accounts.Upgrades)) return false;
                accounts = accounts with
                {
                    Expansions = accounts.Expansions + 1,
                    Upgrades = accounts.Upgrades | plan.Includes
                };
                break;
            case Chapter4Payment.Intervention:
                next = next with { Pressure = next.Pressure.Intervene(next.Day, accounts.Stats.Influence, true) };
                break;
            case Chapter4Payment.BuyBack:
                if (next.Inquiry is not { Order: { Title: { } title } active } fileToRestore ||
                    paid != title.Price) return false;
                next = next with { Inquiry = fileToRestore with { Order = active with { Title = null } } };
                break;
            case Chapter4Payment.ReleaseShip:
                if (next.Inquiry is not { } order || paid != order.QuoteRelease(next.Day)) return false;
                next = next with { Inquiry = order with { Impound = FederalImpound.Paid } };
                break;
            case Chapter4Payment.HearingFund:
                if (next.HearingFund || paid != Chapter4Dock.HearingPrice) return false;
                next = next with { HearingFund = true };
                break;
            case Chapter4Payment.CrewSupport:
                if (next.Inquiry is not { } file || paid != file.SupportCost) return false;
                next = next with { Inquiry = file.Support() };
                break;
            case Chapter4Payment.Reward:
                next = next with { Credit = next.Uncollected + next.Credit - intent.Delta, Uncollected = 0 };
                break;
            default:
                return false;
        }
        return Save(story, next with { Accounts = accounts });
    }
}
