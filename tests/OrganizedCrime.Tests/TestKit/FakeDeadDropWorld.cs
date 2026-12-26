using OrganizedCrime.Model;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;

namespace OrganizedCrime.Tests.TestKit;

// Unconfigured calls throw. Handlers opt into only the capability a scenario exercises.
internal sealed class FakeDeadDropWorld : IDeadDropWorld
{
    public delegate Release1SmallCourtesyWorldReadStatus TryReadDeadDropSlotsCallback(string deadDropGuid, out IReadOnlyList<Release1SmallCourtesySlotSnapshot> slots);
    public TryReadDeadDropSlotsCallback? TryReadDeadDropSlotsHandler { get; set; }
    public Release1SmallCourtesyWorldReadStatus TryReadDeadDropSlots(string deadDropGuid, out IReadOnlyList<Release1SmallCourtesySlotSnapshot> slots)
    {
        if (TryReadDeadDropSlotsHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryReadDeadDropSlotsHandler(deadDropGuid, out slots);
    }

    public delegate Release1SmallCourtesyWorldMutationStatus TrySetSlotLockedCallback(string deadDropGuid, int slotIndex, bool locked);
    public TrySetSlotLockedCallback? TrySetSlotLockedHandler { get; set; }
    public Release1SmallCourtesyWorldMutationStatus TrySetSlotLocked(string deadDropGuid, int slotIndex, bool locked)
    {
        if (TrySetSlotLockedHandler is null)
        {
            throw new NotSupportedException();
        }
        return TrySetSlotLockedHandler(deadDropGuid, slotIndex, locked);
    }

    public delegate Release1SmallCourtesyWorldMutationStatus TryChangeSlotQuantityCallback(string deadDropGuid, int slotIndex, int amount);
    public TryChangeSlotQuantityCallback? TryChangeSlotQuantityHandler { get; set; }
    public Release1SmallCourtesyWorldMutationStatus TryChangeSlotQuantity(string deadDropGuid, int slotIndex, int amount)
    {
        if (TryChangeSlotQuantityHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryChangeSlotQuantityHandler(deadDropGuid, slotIndex, amount);
    }

    public delegate Release1SmallCourtesyWorldMutationStatus TryInsertPackagedProductCallback(string deadDropGuid, int slotIndex, string productId, string packagingId, int quantity, out string reason);
    public TryInsertPackagedProductCallback? TryInsertPackagedProductHandler { get; set; }
    public Release1SmallCourtesyWorldMutationStatus TryInsertPackagedProduct(string deadDropGuid, int slotIndex, string productId, string packagingId, int quantity, out string reason)
    {
        if (TryInsertPackagedProductHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryInsertPackagedProductHandler(deadDropGuid, slotIndex, productId, packagingId, quantity, out reason);
    }

    public delegate Release1SmallCourtesyWorldReadStatus TrySubscribeDeadDropClosedCallback(string deadDropGuid, Action<string> callback, out IRelease1SmallCourtesyDropSubscription? subscription);
    public TrySubscribeDeadDropClosedCallback? TrySubscribeDeadDropClosedHandler { get; set; }
    public Release1SmallCourtesyWorldReadStatus TrySubscribeDeadDropClosed(string deadDropGuid, Action<string> callback, out IRelease1SmallCourtesyDropSubscription? subscription)
    {
        if (TrySubscribeDeadDropClosedHandler is null)
        {
            throw new NotSupportedException();
        }
        return TrySubscribeDeadDropClosedHandler(deadDropGuid, callback, out subscription);
    }
}
