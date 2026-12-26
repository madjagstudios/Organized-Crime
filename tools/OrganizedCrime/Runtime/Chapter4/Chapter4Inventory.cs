using OrganizedCrime.Model;

namespace OrganizedCrime.Runtime;

// A successful read with no stack means an empty slot. A locked, equipped,
// unrelated or unreadable item is never proof that a debit went through.
internal interface IChapter4Inventory
{
    int Slots { get; }
    bool Read(int slot, out Chapter4Stack? stack, out string name);
    // False means the adapter refused the write before calling the game.
    bool AttemptRemoval(Chapter4Deposit receipt);
}

internal sealed partial class Chapter4Session
{
    internal bool Deposit(IChapter4Inventory inventory, Chapter4Deposit receipt)
    {
        if (!Ready || !receipt.Fits(_dock) || _store.Load().Envelope != _view ||
            !inventory.Read(receipt.Before.Slot, out var stack, out _) || stack != receipt.Before ||
            !Commit(_dock with { Deposit = receipt })) return false;

        var reserved = new Chapter4Session(_store, _now);
        if (reserved._view is null || reserved._dock.Version != _dock.Version + 1 ||
            reserved._dock.Deposit != receipt || _store.Load().Envelope != reserved._view) return false;
        // The adapter verifies the exact stack again immediately before the one write.
        if (!inventory.AttemptRemoval(receipt))
        {
            reserved.Save(Story, reserved._dock with { Deposit = null });
            return false;
        }
        return reserved.CheckDeposit(inventory);
    }

    // Never retry the native debit. If it did nothing, clear the reservation
    // without credit. Any other discrepancy leaves both systems untouched.
    internal bool CheckDeposit(IChapter4Inventory inventory)
    {
        if (_view is null || _dock.Deposit is not { } receipt || _store.Load().Envelope != _view ||
            !inventory.Read(receipt.Before.Slot, out var stack, out _)) return false;
        if (stack == receipt.Before)
        {
            Save(Story, _dock with { Deposit = null });
            return false;
        }
        var after = receipt.Remaining == 0 ? null : receipt.Before with { Count = receipt.Remaining };
        return stack == after && Save(Story, _dock with { Deposit = null, Freight = _dock.Freight + receipt.Units });
    }
}
