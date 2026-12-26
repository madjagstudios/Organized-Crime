using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

public sealed class Oc185ObserverAttachmentTests
{
    [Fact]
    public void Oc185_nested_instance_observer_reference_is_bound_before_condition_list_attachment()
    {
        var source = CompositionAssertions.ReadProductionSource("tools", "OrganizedCrime", "Runtime",
            "Multiplayer", "OcPeerObserverHold.cs");
        Oc185WarehouseCharacterizationTests.Ordered(source,
            "ownedRoot.GetComponentsInChildren<NetworkObject>(true)", "if (network.IsSpawned)",
            "network.GetComponent<NetworkObserver>()", "network.gameObject.AddComponent<NetworkObserver>()",
            "network.NetworkObserver = observer", "observer.ObserverConditionsInternal", "conditions.Add(condition)");
    }

    [Theory]
    [InlineData("RuntimePropertyHost.cs", "_networkObject", "Warehouse", "_serverManager.Spawn(_networkObject")]
    [InlineData("Police/OcOfficerSpawner.cs", "network", "Officer", "InstanceFinder.ServerManager.Spawn(network)")]
    [InlineData("Il2CppChapter3CheckpointWorld.cs", "network", "Checkpoint", "InstanceFinder.ServerManager.Spawn(network)")]
    public void Oc185_owned_instance_attaches_hold_before_spawn(string file, string instance, string family, string spawn)
    {
        var source = CompositionAssertions.ReadProductionSource("tools", "OrganizedCrime", "Runtime", file);
        Oc185WarehouseCharacterizationTests.Ordered(source,
            $"OcPeerObserverHold.AttachBeforeSpawn({instance}, \"{family}\")", spawn);
    }
}
