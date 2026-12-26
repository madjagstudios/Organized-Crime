using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Composition;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

[Collection("OC-151 composition scope")]
public sealed class Oc185OfficerCompositionTests
{
    [Fact]
    public void Oc185_actual_guest_lifecycle_waits_registers_and_clears_without_host_calls()
    {
        using var scope = new CompositionScope(engine =>
        {
            engine.IsHostResult = false;
            engine.PeerRoleResult = "Client";
        });
        var tables = LifecycleTables.ForRoot(scope.Root);
        var world = scope.Engine.OfficerWorld;
        // All gameplay methods on this fake throw. Only the registration
        // capability can return successfully through the real lifecycle table.
        tables.PrefabLoadComplete!();
        Assert.False(scope.Root.OfficerPrefabClient!.Registered);
        world.GuestResult = OcOfficerWorldStatus.Ok;
        tables.Update.PrefabUpdate!();
        tables.Update.PrefabUpdate!();
        Assert.True(scope.Root.OfficerPrefabClient.Registered);
        Assert.Equal(2, world.GuestRegistrations);
        scope.Engine.PeerRoleResult = "OfflineOrStarting";
        scope.Root.Lifecycle.HandlePreLoad();
        Assert.False(scope.Root.OfficerPrefabClient.Registered);
        Assert.Equal(1, world.GuestResets);
        scope.Root.Lifecycle.HandlePreSceneChange();
        Assert.Equal(1, world.GuestResets);
        scope.Engine.PeerRoleResult = "Client";
        tables.PrefabLoadComplete();
        Assert.Equal(3, world.GuestRegistrations);
        scope.Root.Teardown();
        Assert.Equal(2, world.GuestResets);
    }

    [Fact]
    public void Oc185_native_template_uses_only_dedicated_registration_and_full_child_signature()
    {
        var builder = Read("Police", "OcOfficerTemplateBuilder.cs");
        Assert.DoesNotContain("SpawnablePrefabs", builder);
        Assert.DoesNotContain("PrefabResolves", builder);
        Assert.DoesNotContain("both peers", builder);
        Assert.Contains("GetPrefabObjects<SinglePrefabObjects>(id, true)", builder);
        Assert.Contains("network.SpawnableCollectionId = id", builder);
        Assert.Contains("_context._prefabs.RegisterOfficer(", builder);
        Assert.Contains("_bucket.AddObject(_network, true)", builder);
        Assert.Contains("_network.NetworkBehaviours", builder);
        Assert.Contains("_root.GetComponentsInChildren<NetworkBehaviour>(true)", builder);
        Assert.Contains("ordered.Length != children.Length", builder);
        Assert.Contains("behaviour.GetIl2CppType().FullName", builder);
        Assert.DoesNotContain(".Spawn(", builder);
        Assert.DoesNotContain("File.", builder);
        var guest = CompositionAssertions.Slice(builder, "internal OcOfficerWorldStatus RegisterGuestOfficerPrefab()", "private OcOfficerWorldStatus TryEnsureLocalTemplate(");
        Oc185WarehouseCharacterizationTests.Ordered(guest, "ReadPeerRole() != \"Client\"", "TryEnsureLocalTemplate(");
        Assert.Contains("TryEnsureLocalTemplate(templateId, out status, out detail)", builder);
    }

    [Fact]
    public void Oc185_selection_uses_ordered_policy_and_keeps_original_usability_and_stability_gates()
    {
        var builder = Read("Police", "OcOfficerTemplateBuilder.cs");
        var select = CompositionAssertions.Slice(builder, "private bool TryFindSource(", "private long? TemplateOfficerPointer(");
        Assert.Contains("_context._sourceSelection.Select(candidates.Select(candidate => candidate.Id))", select);
        Assert.Contains("_context._ownPointers.Contains(pointer)", select);
        Assert.Contains("templatePointer.Value == pointer", select);
        Assert.Contains("IsSceneTemplate(id, candidate.NetworkObject?.SceneId ?? 0)", select);
        Assert.Contains("!authored && IsPooled(pointer)", select);
        Assert.Contains("!authored && !IsAvatarActive(candidate)", select);
        Assert.DoesNotContain("SetActive(", select);
        Assert.Contains("OcOfficerSpawner.WakeTargets(templateRoot, officers[0])", builder);
        Assert.Contains("HasAppearanceData(candidate)", select);
        Assert.Contains("TryChooseCloneRoot(candidate", select);
        var ensure = CompositionAssertions.Slice(builder, "private OcOfficerWorldStatus TryEnsureLocalTemplate(", "public OcOfficerWorldStatus TryDestroyTemplate(");
        Oc185WarehouseCharacterizationTests.Ordered(ensure, "TryFindSource(", "return OcOfficerWorldStatus.NotReady", "TryConfirmStableSource(", "return OcOfficerWorldStatus.NotReady", "TryBuildTemplate(");
    }

    [Fact]
    public void Oc185_cleanup_removes_only_owned_collection_and_resets_readiness_before_destroy()
    {
        var builder = Read("Police", "OcOfficerTemplateBuilder.cs");
        var cleanup = CompositionAssertions.Slice(builder, "private void DestroyTemplateObject()", "private bool TryConfirmStableSource(");
        Oc185WarehouseCharacterizationTests.Ordered(cleanup, "_context._prefabs.ForgetOfficer()", "_context._templateManager = null",
            "_context._templateBucket = null", "GetPrefabObjects<SinglePrefabObjects>(OcPrefabRegistry.OfficerCollectionId, false) == bucket",
            "RemoveSpawnableCollection(OcPrefabRegistry.OfficerCollectionId)", "Object.Destroy(root)");
        Assert.DoesNotContain("IsHost", cleanup);
    }

    [Fact]
    public void Oc185_native_source_faults_survive_rebuild_and_guest_reset_clears_them()
    {
        var builder = Read("Police", "OcOfficerTemplateBuilder.cs");
        var fault = CompositionAssertions.Slice(builder, "internal OcOfficerWorldStatus FaultTemplate(", "private bool TryFindSource(");
        Assert.Contains("_context._sourceSelection.Fault(template.SourceId)", fault);
        Assert.DoesNotContain("_sourceSelection.Reset()", builder);
        Assert.Contains("}, _context.IsHost, sourceId)", builder);
        var world = CompositionAssertions.ReadProductionSource("tools", "OrganizedCrime", "Runtime", "Il2CppOcOfficerWorld.cs");
        Assert.Contains("public void ResetOfficerSources() => _context._sourceSelection.Reset()", world);
        var guestReset = CompositionAssertions.Slice(world, "public void ResetGuestOfficerPrefab()", "OcOfficerWorldStatus IOcPatrolWorld.TryReadPatrolState(");
        Oc185WarehouseCharacterizationTests.Ordered(guestReset, "ResetOfficerSources()", "_templates.TryDestroyTemplate(out _)");
    }

    private static string Read(string folder, string file) => CompositionAssertions.ReadProductionSource(
        "tools", "OrganizedCrime", "Runtime", folder, file);
}
