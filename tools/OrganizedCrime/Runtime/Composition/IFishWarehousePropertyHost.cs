// The fish warehouse property host as the composition modules see it.
// RuntimePropertyHost implements it. Tests never name that class, because it needs
// the game's assemblies. IRuntimePropertyHost stays separate because several test fakes
// implement it.
using Il2CppScheduleOne.Persistence.Datas;
using Il2CppScheduleOne.Property;
using OrganizedCrime.Runtime.Multiplayer;

namespace OrganizedCrime.Runtime.Composition;

public interface IFishWarehousePropertyHost : IRuntimePropertyHost, IFishWarehouseLightingOwnerQa, IOcWarehousePrefabClientTarget
{
    public static IReadOnlyList<Native.NativeContract> Contracts => Native.NativeCompositionContracts.IFishWarehousePropertyHost();

    bool CanRestoreDeliveries { get; }
    bool PresentedRoom => false;
    bool PresentedBays => false;
    bool TryPlaceEmployeeHome();
    IFishWarehouseEmployeeCapacitySource? EmployeeCapacitySource { get; set; }
    Property? CurrentProperty { get; }
    bool TryCreateEmployeeReplayAdapter(
        PropertyData propertyData,
        out IFishWarehouseNativeEmployeeReplayAdapter adapter,
        out string? failureReason,
        IReadOnlyCollection<string>? inventoryRestoredEmployeeGuids = null);
    FishWarehouseEmployeeHomeAdoptionResult AssessRestoredEmployeeHome(IReadOnlyCollection<string>? savedHomeGuids = null);
    void EnsureManagementWorldspaceUiContainerForOpenCanvas();
    bool IsEmployeeInfrastructureReady { get; }
    bool TrySetEmployeeCapacity(int capacity);
    bool TryMoveIdlePointsToPlayer(out string report);
    bool TryReadEmployeeCapacity(out int capacity, out int idlePointCount);
    bool TryReadPlayerSpawns(out FishWarehousePlayerSpawnQaSnapshot snapshot);
    bool TryMovePlayerSpawnToPlayer(bool exterior, out string report);
}
