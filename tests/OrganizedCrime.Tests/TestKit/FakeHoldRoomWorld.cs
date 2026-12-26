using OrganizedCrime.Model;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;

namespace OrganizedCrime.Tests.TestKit;

// Unconfigured calls throw. Handlers opt into only the capability a scenario exercises.
internal sealed class FakeHoldRoomWorld : IHoldRoomWorld
{
    public delegate Release1SmallCourtesyWorldReadStatus TryReadHoldRoomCallback(out Release1HoldRoomSnapshot room);
    public TryReadHoldRoomCallback? TryReadHoldRoomHandler { get; set; }
    public Release1SmallCourtesyWorldReadStatus TryReadHoldRoom(out Release1HoldRoomSnapshot room)
    {
        if (TryReadHoldRoomHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryReadHoldRoomHandler(out room);
    }

    public delegate Release1SmallCourtesyWorldReadStatus TryReadHoldRoomSlotCashBalanceCallback(string closetGuid, int slotIndex, out float balance);
    public TryReadHoldRoomSlotCashBalanceCallback? TryReadHoldRoomSlotCashBalanceHandler { get; set; }
    public Release1SmallCourtesyWorldReadStatus TryReadHoldRoomSlotCashBalance(string closetGuid, int slotIndex, out float balance)
    {
        if (TryReadHoldRoomSlotCashBalanceHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryReadHoldRoomSlotCashBalanceHandler(closetGuid, slotIndex, out balance);
    }

    public delegate Release1SmallCourtesyWorldMutationStatus TrySetHoldRoomSlotLockedCallback(string closetGuid, int slotIndex, bool locked);
    public TrySetHoldRoomSlotLockedCallback? TrySetHoldRoomSlotLockedHandler { get; set; }
    public Release1SmallCourtesyWorldMutationStatus TrySetHoldRoomSlotLocked(string closetGuid, int slotIndex, bool locked)
    {
        if (TrySetHoldRoomSlotLockedHandler is null)
        {
            throw new NotSupportedException();
        }
        return TrySetHoldRoomSlotLockedHandler(closetGuid, slotIndex, locked);
    }

    public delegate Release1SmallCourtesyWorldMutationStatus TryChangeHoldRoomSlotCashBalanceCallback(string closetGuid, int slotIndex, float amount);
    public TryChangeHoldRoomSlotCashBalanceCallback? TryChangeHoldRoomSlotCashBalanceHandler { get; set; }
    public Release1SmallCourtesyWorldMutationStatus TryChangeHoldRoomSlotCashBalance(string closetGuid, int slotIndex, float amount)
    {
        if (TryChangeHoldRoomSlotCashBalanceHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryChangeHoldRoomSlotCashBalanceHandler(closetGuid, slotIndex, amount);
    }
}
