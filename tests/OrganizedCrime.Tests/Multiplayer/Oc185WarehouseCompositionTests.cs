using OrganizedCrime.Runtime.Composition;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

[Collection("OC-151 composition scope")]
public sealed class Oc185WarehouseCompositionTests
{
    [Fact]
    public void Oc185_production_lifecycle_registers_guest_without_entering_host_capabilities()
    {
        using var scope = new CompositionScope(engine =>
        {
            engine.IsHostResult = false;
            engine.PeerRoleResult = "Client";
        });
        var tables = LifecycleTables.ForRoot(scope.Root);
        // BuildStubPropertyHost throws for Start (Property registration/spawn),
        // ownership, local facilities/lighting and persistence replay. Exercise
        // the production table delegates, not a replacement registration lambda.
        tables.PrefabLoadComplete!();
        tables.Update.PrefabUpdate!();
        Assert.Equal(1, scope.Engine.PropertyHost.GuestRegistrations);
        Assert.True(scope.Root.WarehousePrefabClient!.Registered);
        Assert.Empty(scope.Engine.PropertyHost.Calls);
        scope.Engine.PeerRoleResult = "OfflineOrStarting";
        scope.Root.Lifecycle.HandlePreLoad();
        Assert.False(scope.Root.WarehousePrefabClient.Registered);
        Assert.Equal(1, scope.Engine.PropertyHost.GuestResets);
        scope.Root.Lifecycle.HandlePreSceneChange();
        Assert.Equal(2, scope.Engine.PropertyHost.GuestResets);
        scope.Engine.PeerRoleResult = "Client";
        tables.PrefabLoadComplete();
        Assert.Equal(2, scope.Engine.PropertyHost.GuestRegistrations);
        scope.Root.Teardown();
        Assert.Equal(3, scope.Engine.PropertyHost.GuestResets);
    }

    [Fact]
    public void Oc185_native_guest_route_has_no_host_stages_or_side_effect_calls()
    {
        var source = CompositionAssertions.ReadProductionSource("tools", "OrganizedCrime", "Runtime", "RuntimePropertyHost.cs");
        var guest = CompositionAssertions.Slice(source, "public bool RegisterGuestPrefab()", "public void ResetGuestPrefab()");
        Oc185WarehouseCharacterizationTests.Ordered(guest, "ReadPeerRole() != \"Client\"",
            "FindAnchor(definition.AnchorPath)", "FindProperty(DocksWarehouseCode)",
            "WarehouseNetworkPrefab.Create(", "WarehouseNetworkPrefab.ApplyIdentity(",
            "WarehouseNetworkPrefab.UpdateBehaviours(", "_prefabs.RegisterWarehouse(");
        // Native Property.Awake needs these local anchors before FishNet
        // activates a guest copy. Any other attachment is still forbidden.
        const string bounds = "bounds.TryAttach(_guestPrefab.Property)";
        const string spawns = "spawns.TryAttach(new FishWarehousePropertySpawnTarget(_guestPrefab.Property), LogWarning)";
        const string points = "points.TryAttach(new FishWarehousePropertyInfrastructureTarget(_guestPrefab.Property))";
        Oc185WarehouseCharacterizationTests.Ordered(guest, bounds, spawns, points, "_prefabs.RegisterWarehouse(");
        Assert.Equal(3, guest.Split("TryAttach(", StringSplitOptions.None).Length - 1);
        guest = guest.Replace(bounds, "").Replace(spawns, "").Replace(points, "");
        foreach (var forbidden in new[] { "Start(", "StartProperty", "RegisterPropertyCollections", ".Spawn(",
            "InitializeSaveable", "SetActive(true)", "NetworkInitializeIfDisabled", "File.", "Save(",
            "FishWarehouseLighting", "TryAttach(", "_buildSurface", "_interiorRoom" })
            Assert.DoesNotContain(forbidden, guest, StringComparison.Ordinal);
        var builder = CompositionAssertions.ReadProductionSource("tools", "OrganizedCrime", "Runtime", "Multiplayer", "WarehouseNetworkPrefab.cs");
        foreach (var forbidden in new[] { "RegisterPropertyCollections", ".Spawn(", "InitializeSaveable", "SetActive(true)",
            "File.", "Save(", "TryAttach(", "Instantiate(", "AddComponent<Light>", "CreatePrimitive(" })
            Assert.DoesNotContain(forbidden, builder, StringComparison.Ordinal);
    }

    [Fact]
    public void Oc185_fanout_runs_prefab_load_before_other_load_steps_and_resets_without_host_gate()
    {
        var calls = new List<string>();
        var tables = new LifecycleTables
        {
            PrefabLoadComplete = () => calls.Add("prefabs"),
            LoadCompletePrepare = new LifecycleGateStep("prepare", () => { calls.Add("prepare"); return true; }),
            PrefabReset = () => calls.Add("reset"),
        };
        using var scope = new CompositionScope(engine => engine.IsHostResult = false);
        var fanout = new LifecycleFanout(tables, scope.Engine, () => scope.Root.Timing);
        fanout.HandleLoadComplete();
        fanout.HandlePreLoad();
        fanout.HandlePreSceneChange();
        Assert.Equal(new[] { "prefabs", "prepare", "reset", "reset" }, calls);
    }
}
