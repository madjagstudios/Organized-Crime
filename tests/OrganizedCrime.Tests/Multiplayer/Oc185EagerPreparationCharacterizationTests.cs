using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

public sealed class Oc185EagerPreparationCharacterizationTests
{
    private static string Host => CompositionAssertions.ReadProductionSource(
        "tools", "OrganizedCrime", "Runtime", "RuntimePropertyHost.cs");

    [Fact]
    public void Oc185_existing_collection_is_rejected_before_root_or_property_mutation()
    {
        var pre = CompositionAssertions.Slice(Host, "private RuntimePropertyHostResult? StartPreconditions(",
            "private RuntimePropertyHostResult? StartIdentity(");
        Oc185WarehouseCharacterizationTests.Ordered(pre,
            "FishNetHostGate.IsStartedOrFalse", "FindProperty(definition.PropertyCode)",
            "GetPrefabObjects<SinglePrefabObjects>(definition.RuntimeCollectionId, false)",
            "Runtime prefab collection", "WarehouseNetworkPrefab.Create(definition, _anchor)");
        Assert.DoesNotContain("RegisterPropertyCollections(", pre);
        Assert.DoesNotContain(".Spawn(", pre);
    }

    [Fact]
    public void Oc185_preparation_does_not_own_or_activate_or_register_a_game_property()
    {
        var prepare = CompositionAssertions.Slice(Host, "public bool RegisterGuestPrefab()", "public void ResetGuestPrefab()");
        Assert.Contains("WarehouseNetworkPrefab.Create(", prepare);
        Assert.Contains("_prefabs.RegisterWarehouse(", prepare);
        foreach (var forbidden in new[] { "SetActive(true)", ".Spawn(", "RegisterPropertyCollections(",
                     "InitializeSaveable(", "IsOwned", "StartPropertyBounds(", "StartEmployeeInfrastructure(" })
            Assert.DoesNotContain(forbidden, prepare);
    }

    [Fact]
    public void Oc185_host_reuses_exact_prepared_warehouse_and_rechecks_layout_before_spawn()
    {
        var pre = CompositionAssertions.Slice(Host, "private RuntimePropertyHostResult? StartPreconditions(",
            "private RuntimePropertyHostResult? StartIdentity(");
        Assert.Contains("_guestManager == _networkManager ? _guestPrefab?.Network : null", pre);
        Oc185WarehouseCharacterizationTests.Ordered(pre, "!PreparedWarehouseMatches(",
            "var prefab = _guestPrefab ?? WarehouseNetworkPrefab.Create(definition, _anchor)",
            "_root = prefab.Root", "_networkObject = prefab.Network", "_property = prefab.Property",
            "_bucket = _guestBucket", "_guestPrefab = null", "_guestManager = null", "_guestBucket = null");
        var match = CompositionAssertions.Slice(Host, "private bool PreparedWarehouseMatches(", "private void LogPrefabRegistration(");
        Assert.Contains("!UnityLife.IsAlive(bucket) || !UnityLife.IsAlive(template)", match);
        Assert.Contains("registration.Resolves(true, 0), registration.Resolves(false, 0)", match);
        Assert.Contains(".BehaviourSignature.SequenceEqual(registration.ReadBehaviourSignature()", match);
        var registration = CompositionAssertions.Slice(Host, "private RuntimePropertyHostResult? StartNetworkRegistration(", "private RuntimePropertyHostResult StartSpawn(");
        Oc185WarehouseCharacterizationTests.Ordered(registration, "if (_prefabs.WarehouseRegistered)",
            "!PreparedWarehouseMatches(_bucket, _networkObject)", "else", "_prefabs.RegisterWarehouse(");
    }

    [Fact]
    public void Oc185_host_and_guest_share_native_builders_and_host_preparation_has_no_spawn_capability()
    {
        var officer = CompositionAssertions.ReadProductionSource("tools", "OrganizedCrime", "Runtime", "Police", "OcOfficerTemplateBuilder.cs");
        var hostOfficer = CompositionAssertions.Slice(officer, "internal OcOfficerWorldStatus PrepareHostOfficerPrefab()", "private OcOfficerWorldStatus TryEnsureLocalTemplate(");
        Assert.Contains("ReadPeerRole() != \"ListenHost\"", hostOfficer);
        Assert.Contains("TryEnsureLocalTemplate(\"oc_officer_template\"", hostOfficer);
        var checkpoint = CompositionAssertions.ReadProductionSource("tools", "OrganizedCrime", "Runtime", "Il2CppChapter3CheckpointWorld.cs");
        var prepare = CompositionAssertions.Slice(checkpoint, "public Chapter3CheckpointWorldStatus PrepareHostCheckpointPrefab()", "private void EnsureCheckpointTemplate(");
        Assert.Contains("PrepareLocalCheckpointPrefab(true)", prepare);
        Assert.Contains("PrepareLocalCheckpointPrefab(false)", prepare);
        Assert.DoesNotContain(".Spawn(", prepare);
        Assert.DoesNotContain("EnableClone(", prepare);
        var warehouse = CompositionAssertions.Slice(Host, "public bool PrepareHostPrefab()", "private bool PrepareLocalPrefab()");
        Assert.Contains("ReadPeerRole() != \"ListenHost\"", warehouse);
        Assert.Contains("return PrepareLocalPrefab()", warehouse);
    }
}
