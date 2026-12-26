using OrganizedCrime.Model;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

public sealed class Oc185WarehouseCharacterizationTests
{
    private static string Host => CompositionAssertions.ReadProductionSource(
        "tools", "OrganizedCrime", "Runtime", "RuntimePropertyHost.cs");

    private static string Builder => CompositionAssertions.ReadProductionSource(
        "tools", "OrganizedCrime", "Runtime", "Multiplayer", "WarehouseNetworkPrefab.cs");

    [Fact]
    public void Guest_property_has_inactive_display_dependencies_before_registration()
    {
        var prepare = CompositionAssertions.Slice(Host, "private bool PrepareLocalPrefab()", "public void ResetGuestPrefab()");
        Ordered(prepare, "WarehouseNetworkPrefab.Create(", "WarehouseNetworkPrefab.ApplyIdentity(",
            "WarehouseNetworkPrefab.ReadPeerRole() == \"Client\"", "PreparePropertyDisplay(_guestPrefab.Root, _guestPrefab.Property)",
            "bounds.TryAttach(_guestPrefab.Property)", "spawns.TryAttach(new FishWarehousePropertySpawnTarget(_guestPrefab.Property)",
            "points.TryAttach(new FishWarehousePropertyInfrastructureTarget(_guestPrefab.Property))",
            "WarehouseNetworkPrefab.UpdateBehaviours(", "_prefabs.RegisterWarehouse(");
        Assert.DoesNotContain("InitializeSaveable(", prepare);
    }

    [Fact]
    public void Oc185_host_start_keeps_single_player_stage_order()
    {
        var start = CompositionAssertions.Slice(Host, "public RuntimePropertyHostResult Start(", "// StartPreconditions");
        Ordered(start, "StartPreconditions(", "StartIdentity(", "StartPropertyBounds(",
            "StartEmployeeInfrastructure(", "StartPlayerSpawns(", "StartLoadingDocks(",
            "StartPropertyRegistration(", "StartNetworkInitialization(", "StartNetworkRegistration(", "StartSpawn(");
    }

    [Fact]
    public void Oc185_host_builds_fresh_inactive_root_with_network_object_before_property()
    {
        var start = CompositionAssertions.Slice(Host, "private RuntimePropertyHostResult? StartPreconditions(", "private RuntimePropertyHostResult? StartIdentity(");
        Ordered(start, "FishNetHostGate.IsStartedOrFalse", "GetPrefabObjects<SinglePrefabObjects>(definition.RuntimeCollectionId, false)", "WarehouseNetworkPrefab.Create(definition, _anchor)");
        Ordered(Builder, "new GameObject(definition.RootName)", "SetPositionAndRotation(", "SetActive(false)",
            "AddComponent<NetworkObject>()", "AddComponent<Property>()");
    }

    [Fact]
    public void Oc185_host_registers_property_then_initializes_then_adds_first_prefab_then_spawns()
    {
        Assert.Equal((ushort)65000, RuntimePropertyDefinition.FishWarehouse.RuntimeCollectionId);
        var stages = CompositionAssertions.Slice(Host, "private RuntimePropertyHostResult? StartPropertyRegistration(", "#pragma warning restore");
        Ordered(stages, "RegisterPropertyCollections(_property)", "_property.InitializeSaveable()",
            "_root.SetActive(true)", "WarehouseNetworkPrefab.UpdateBehaviours(_networkObject)",
            "_property.NetworkInitializeIfDisabled()", "GetPrefabObjects<SinglePrefabObjects>(definition.RuntimeCollectionId, true)",
            "_prefabs.RegisterWarehouse(new WarehouseNetworkPrefab.Registration(_bucket, _networkObject))",
            "_serverManager.Spawn(_networkObject, null, _root.scene)");
        Ordered(Builder, "byte componentIndex = 0", "network.UpdateNetworkBehaviours(null, ref componentIndex)");
        Assert.Contains("postSpawnNetworkObjectSpawned &&", stages);
        Assert.Contains("postSpawnNetworkObjectServerInitialized &&", stages);
        Assert.Contains("postSpawnPropertySpawned;", stages);
        var lists = CompositionAssertions.Slice(Host, "private static void RegisterPropertyCollections(", "private static void RemovePropertyCollections(");
        Ordered(lists, "Property.Properties.Contains(property)", "Property.Properties.Add(property)",
            "Property.UnownedProperties.Contains(property)", "Property.UnownedProperties.Add(property)");
    }

    // Native allocation cannot run headless. The precondition forbids an existing
    // bucket and AddObject(..., true) assigns its first slot, 0. Live verification
    // of the native assignment remains an owner check; Task 3 will read it back.
    [Fact]
    public void Oc185_fresh_collection_first_slot_is_zero()
    {
        var registration = CompositionAssertions.Slice(Host, "private RuntimePropertyHostResult? StartNetworkRegistration(", "private RuntimePropertyHostResult StartSpawn(");
        Assert.Equal(1, registration.Split("_prefabs.RegisterWarehouse(").Length - 1);
        Assert.Contains("_bucket.AddObject(_network, true)", Builder);
        Assert.Contains("GetPrefabObjects<SinglePrefabObjects>(definition.RuntimeCollectionId, false) is not null", Host);
    }

    internal static void Ordered(string source, params string[] needles)
    {
        var position = 0;
        foreach (var needle in needles)
        {
            var found = source.IndexOf(needle, position, StringComparison.Ordinal);
            Assert.True(found >= 0, $"Missing ordered source step: {needle}");
            position = found + needle.Length;
        }
    }
}
