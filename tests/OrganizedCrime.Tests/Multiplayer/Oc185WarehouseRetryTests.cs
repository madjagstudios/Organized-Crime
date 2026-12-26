using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Composition;
using OrganizedCrime.Runtime.Multiplayer;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

public sealed class Oc185WarehouseRetryTests
{
    [Theory]
    [InlineData("Client", false)]
    [InlineData("Client", true)]
    [InlineData("ListenHost", false)]
    [InlineData("ListenHost", true)]
    public void Oc185_transient_warehouse_failure_recovers_into_final_manifest(string role, bool throws)
    {
        var rig = new Rig(role, throws);
        rig.Load();
        Assert.False(rig.Warehouse.Final);
        Assert.False(rig.Root.Prefabs.PreparationFinal);
        Assert.Empty(rig.Logs);
        rig.Target.Success = true;
        rig.Now = 999;
        rig.Load(); rig.Update();
        Assert.Equal(1, rig.Target.Attempts);
        Assert.False(rig.Warehouse.Registered);
        rig.Now = 1000;
        rig.Update();
        Assert.True(rig.Warehouse.Registered);
        Assert.True(rig.Warehouse.Final);
        Assert.True(rig.Root.Prefabs.FinalManifestValid);
        Assert.Equal((ushort)65000, Assert.Single(rig.Root.Prefabs.Manifest.Entries).CollectionId);
        Assert.DoesNotContain(rig.Logs, s => s.Contains("omits warehouse"));
        var hash = rig.Root.Prefabs.Manifest.Hash();
        rig.Now = 60000;
        rig.Load(); rig.Update();
        Assert.Equal(2, rig.Target.Attempts);
        Assert.Equal(hash, rig.Root.Prefabs.Manifest.Hash());
        Assert.Equal(role == "ListenHost" ? 2 : 0, rig.Target.HostAttempts);
    }

    [Theory]
    [InlineData("Client", false)]
    [InlineData("Client", true)]
    [InlineData("ListenHost", false)]
    [InlineData("ListenHost", true)]
    public void Oc185_permanent_warehouse_failure_finalizes_after_window_and_logs_omission_once(string role, bool throws)
    {
        var rig = new Rig(role, throws);
        rig.Load();
        for (var second = 1; second < 30; second++)
        {
            rig.Now = second * 1000;
            rig.Load(); rig.Update();
            Assert.False(rig.Warehouse.Final);
            Assert.False(rig.Root.Prefabs.PreparationFinal);
            Assert.Empty(rig.Logs);
        }
        rig.Now = 29999; rig.Update();
        Assert.False(rig.Warehouse.Final);
        Assert.Equal(30, rig.Target.Attempts);
        rig.Now = 30000; rig.Update();
        Assert.True(rig.Warehouse.Final);
        Assert.False(rig.Warehouse.Registered);
        Assert.True(rig.Root.Prefabs.FinalManifestValid);
        Assert.Empty(rig.Root.Prefabs.Manifest.Entries);
        rig.Target.Success = true;
        rig.Now = 60000; rig.Load(); rig.Update();
        Assert.Equal(31, rig.Target.Attempts);
        Assert.False(rig.Warehouse.Registered);
        Assert.False(rig.Root.Prefabs.WarehouseRegistered);
        Assert.Equal("OC final prefab manifest omits warehouse (65000): no usable scene source or preparation failed.",
            Assert.Single(rig.Logs, s => s.Contains("omits warehouse")));
        Assert.Equal(role == "ListenHost" ? 31 : 0, rig.Target.HostAttempts);
    }

    [Theory]
    [InlineData("Client")]
    [InlineData("ListenHost")]
    public void Oc185_warehouse_window_starts_at_role_readiness_and_reset_clears_deadline(string role)
    {
        var rig = new Rig("OfflineOrStarting", false);
        rig.Load();
        rig.Now = 60000; rig.Update();
        Assert.Equal(0, rig.Target.Attempts);
        rig.Role = role; rig.Update();
        Assert.Equal(1, rig.Target.Attempts);
        Assert.False(rig.Warehouse.Final);
        rig.Now = 90000; rig.Update();
        Assert.True(rig.Warehouse.Final);
        rig.Role = "OfflineOrStarting";
        rig.Warehouse.Reset();
        rig.Root.Prefabs.ResetPreparation();
        Assert.Equal(1, rig.Target.Resets);
        Assert.False(rig.Warehouse.Final);
        rig.Role = role;
        rig.Update();
        Assert.Equal(2, rig.Target.Attempts);
        rig.Now = 100000; rig.Load();
        Assert.False(rig.Warehouse.Final);
        rig.Target.Success = true;
        rig.Now = 101000; rig.Update();
        Assert.True(rig.Warehouse.Registered);
        Assert.True(rig.Root.Prefabs.FinalManifestValid);
        Assert.Single(rig.Root.Prefabs.Manifest.Entries);
    }

    private sealed class Rig
    {
        public long Now;
        public string Role;
        public readonly List<string> Logs = new();
        public readonly OcCompositionRoot Root;
        public readonly Target Target;
        public OcWarehousePrefabClient Warehouse => Root.WarehousePrefabClient!;
        public Rig(string role, bool throws)
        {
            Role = role;
            Root = new OcCompositionRoot(new FakeOcEngineAdapters(), Logs.Add, _ => { });
            Target = new Target(Root.Prefabs, throws);
            Root.WarehousePrefabClient = new OcWarehousePrefabClient(() => Role, Target, true, () => Now);
            Root.OfficerPrefabClient = new OcOfficerPrefabClient(() => Role, Target, true, () => Now);
            Root.CheckpointPrefabClient = new OcCheckpointPrefabClient(() => Role, Target, true, () => Now);
        }
        public void Load()
        {
            Warehouse.OnLoadComplete();
            Root.OfficerPrefabClient!.OnLoadComplete();
            Root.CheckpointPrefabClient!.OnLoadComplete();
            Root.FinalizePrefabPreparation();
        }
        public void Update()
        {
            Warehouse.Update();
            Root.OfficerPrefabClient!.Update();
            Root.CheckpointPrefabClient!.Update();
            Root.FinalizePrefabPreparation();
        }
    }

    private sealed class Target : IOcWarehousePrefabClientTarget, IOcOfficerPrefabClientTarget, IOcCheckpointPrefabClientTarget
    {
        private readonly OcPrefabRegistry _registry;
        private readonly bool _throws;
        public bool Success;
        public int Attempts, HostAttempts, Resets;
        public Target(OcPrefabRegistry registry, bool throws) { _registry = registry; _throws = throws; }
        public bool RegisterGuestPrefab() => Prepare();
        public bool PrepareHostPrefab() { HostAttempts++; return Prepare(); }
        private bool Prepare()
        {
            Attempts++;
            if (!Success)
            {
                if (_throws) throw new InvalidOperationException("transient preparation failure");
                return false;
            }
            _registry.RegisterWarehouse(new Oc185PrefabRegistrationTests.FakeRegistration());
            return true;
        }
        public void ResetGuestPrefab() { Resets++; _registry.ForgetWarehouse(); }
        public OcOfficerWorldStatus RegisterGuestOfficerPrefab() => OcOfficerWorldStatus.Ok;
        public OcOfficerWorldStatus PrepareHostOfficerPrefab() => OcOfficerWorldStatus.Ok;
        public void ResetGuestOfficerPrefab() { }
        public void UsePrefabRegistry(OcPrefabRegistry registry) { }
        public Chapter3CheckpointWorldStatus RegisterGuestCheckpointPrefab() => Chapter3CheckpointWorldStatus.Ok;
        public Chapter3CheckpointWorldStatus PrepareHostCheckpointPrefab() => Chapter3CheckpointWorldStatus.Ok;
        public void ResetCheckpointPrefab() { }
    }
}
