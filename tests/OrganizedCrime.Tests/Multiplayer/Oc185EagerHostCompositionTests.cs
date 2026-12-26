using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Composition;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

[Collection("OC-151 composition scope")]
public sealed class Oc185EagerHostCompositionTests
{
    [Fact]
    public void Oc185_solo_lifecycle_prepares_all_families_without_touching_gameplay_or_ownership()
    {
        using var scope = new CompositionScope(engine =>
        {
            engine.IsHostResult = true;
            engine.PeerRoleResult = "ListenHost";
            engine.OfficerWorld.GuestResult = OcOfficerWorldStatus.NotReady;
            engine.CheckpointWorld.PrefabResult = Chapter3CheckpointWorldStatus.Ok;
        });
        var root = scope.Root;
        var tables = LifecycleTables.ForRoot(root);
        Assert.Null(root.PeerSession);
        // Ownership, native spawn, facilities and persistence capabilities throw
        // on these fakes. This is the real composition's preparation-only table.
        tables.PrefabLoadComplete!();
        Assert.Equal(1, scope.Engine.PropertyHost.HostPreparations);
        Assert.Equal(1, scope.Engine.OfficerWorld.HostPreparations);
        Assert.Equal(1, scope.Engine.CheckpointWorld.HostPreparations);
        Assert.False(root.Prefabs.PreparationFinal);
        scope.Engine.OfficerWorld.GuestResult = OcOfficerWorldStatus.Ok;
        tables.Update.PrefabUpdate!(); tables.Update.PrefabUpdate();
        Assert.True(root.Prefabs.PreparationFinal);
        Assert.Equal(1, scope.Engine.PropertyHost.HostPreparations);
        Assert.Equal(2, scope.Engine.OfficerWorld.HostPreparations);
        Assert.Equal(1, scope.Engine.CheckpointWorld.HostPreparations);
        Assert.Equal(0, scope.Engine.PropertyHost.GuestRegistrations);
        Assert.Equal(0, scope.Engine.OfficerWorld.GuestRegistrations);
        Assert.Empty(scope.Engine.PropertyHost.Calls);
        scope.Engine.PeerRoleResult = "OfflineOrStarting";
        tables.PrefabReset!();
        Assert.False(root.Prefabs.PreparationFinal);
        Assert.False(root.WarehousePrefabClient!.Registered);
        Assert.False(root.OfficerPrefabClient!.Registered);
        Assert.False(root.CheckpointPrefabClient!.Registered);
    }
}
