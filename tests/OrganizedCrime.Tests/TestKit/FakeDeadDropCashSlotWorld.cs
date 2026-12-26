using OrganizedCrime.Model;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;

namespace OrganizedCrime.Tests.TestKit;

// Unconfigured calls throw. Handlers opt into only the capability a scenario exercises.
internal sealed class FakeDeadDropCashSlotWorld : IDeadDropCashSlotWorld
{
    public delegate Release1SmallCourtesyWorldReadStatus TryReadDeadDropSlotCashBalanceCallback(string deadDropGuid, int slotIndex, out float balance);
    public TryReadDeadDropSlotCashBalanceCallback? TryReadDeadDropSlotCashBalanceHandler { get; set; }
    public Release1SmallCourtesyWorldReadStatus TryReadDeadDropSlotCashBalance(string deadDropGuid, int slotIndex, out float balance)
    {
        if (TryReadDeadDropSlotCashBalanceHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryReadDeadDropSlotCashBalanceHandler(deadDropGuid, slotIndex, out balance);
    }

    public delegate Release1SmallCourtesyWorldMutationStatus TryChangeDeadDropSlotCashBalanceCallback(string deadDropGuid, int slotIndex, float amount);
    public TryChangeDeadDropSlotCashBalanceCallback? TryChangeDeadDropSlotCashBalanceHandler { get; set; }
    public Release1SmallCourtesyWorldMutationStatus TryChangeDeadDropSlotCashBalance(string deadDropGuid, int slotIndex, float amount)
    {
        if (TryChangeDeadDropSlotCashBalanceHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryChangeDeadDropSlotCashBalanceHandler(deadDropGuid, slotIndex, amount);
    }
}
