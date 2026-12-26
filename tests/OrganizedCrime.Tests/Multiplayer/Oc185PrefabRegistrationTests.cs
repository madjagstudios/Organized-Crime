using OrganizedCrime.Model;
using OrganizedCrime.Runtime.Multiplayer;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

public sealed class Oc185PrefabRegistrationTests
{
    [Fact]
    public void Oc185_collection_ids_are_distinct_and_warehouse_matches_existing_definition()
    {
        Assert.Equal(65000, OcPrefabRegistry.WarehouseCollectionId);
        Assert.Equal(65001, OcPrefabRegistry.OfficerCollectionId);
        Assert.Equal(65002, OcPrefabRegistry.CheckpointCollectionId);
        Assert.Equal(OcPrefabRegistry.WarehouseCollectionId, RuntimePropertyDefinition.FishWarehouse.RuntimeCollectionId);
    }

    [Fact]
    public void Oc185_in_process_fakes_produce_deterministic_first_slot_and_manifest()
    {
        var host = new OcPrefabRegistry();
        var guest = new OcPrefabRegistry();
        var first = new FakeRegistration();
        var second = new FakeRegistration();
        host.RegisterWarehouse(first);
        guest.RegisterWarehouse(second);
        Assert.Equal(host.Manifest.Hash(), guest.Manifest.Hash());
        var entry = Assert.Single(guest.Manifest.Entries);
        Assert.Equal("Warehouse", entry.Family);
        Assert.Equal((ushort)65000, entry.CollectionId);
        Assert.Equal((ushort)0, entry.PrefabId);
        Assert.Equal("OC_FishWarehouse_PropertyRoot", entry.StableName);
        Assert.Equal(new[] { "ScheduleOne.Property.Property" }, entry.BehaviourSignature);
        Assert.Equal(new[] { "count", "add:true", "count", "resolve:True:0", "resolve:False:0", "signature" }, second.Calls);
        Assert.True(guest.WarehouseRegistered);
    }

    [Theory]
    [InlineData("occupied")]
    [InlineData("no-add")]
    [InlineData("wrong-id")]
    [InlineData("wrong-collection")]
    [InlineData("server-lookup")]
    [InlineData("client-lookup")]
    [InlineData("signature-throws")]
    public void Oc185_failed_registration_never_publishes_ready_or_manifest(string fault)
    {
        var registry = new OcPrefabRegistry();
        var target = new FakeRegistration { Fault = fault };
        Assert.ThrowsAny<Exception>(() => registry.RegisterWarehouse(target));
        Assert.False(registry.WarehouseRegistered);
        Assert.Empty(registry.Manifest.Entries);
        if (fault == "occupied") Assert.DoesNotContain("add:true", target.Calls);
    }

    [Fact]
    public void Oc185_duplicate_is_rejected_and_reset_allows_same_manifest_next_scene()
    {
        var registry = new OcPrefabRegistry();
        registry.RegisterWarehouse(new FakeRegistration());
        var first = registry.Manifest;
        var other = new FakeRegistration();
        Assert.Throws<InvalidOperationException>(() => registry.RegisterWarehouse(other));
        Assert.Empty(other.Calls);
        registry.ForgetWarehouse();
        Assert.False(registry.WarehouseRegistered);
        Assert.Empty(registry.Manifest.Entries);
        registry.RegisterWarehouse(other);
        Assert.Equal(first.Hash(), registry.Manifest.Hash());
        Assert.Single(first.Entries);
    }

    [Fact]
    public void Oc185_signature_preserves_observed_order_and_snapshots_input()
    {
        var registry = new OcPrefabRegistry();
        var target = new FakeRegistration { Signature = new[] { "B", "A" } };
        registry.RegisterWarehouse(target);
        target.Signature[0] = "mutated";
        Assert.Equal(new[] { "B", "A" }, Assert.Single(registry.Manifest.Entries).BehaviourSignature);
    }

    internal sealed class FakeRegistration : IOcPrefabRegistration
    {
        public string? Fault { get; set; }
        public string[] Signature { get; set; } = { "ScheduleOne.Property.Property" };
        public List<string> Calls { get; } = new();
        private int _count;
        public int Count { get { Calls.Add("count"); return Fault == "occupied" ? 1 : _count; } }
        public ushort PrefabId => (ushort)(Fault == "wrong-id" ? 1 : 0);
        public ushort CollectionId => (ushort)(Fault == "wrong-collection" ? 0 : 65000);
        public void Add() { Calls.Add("add:true"); if (Fault != "no-add") _count++; }
        public bool Resolves(bool asServer, ushort prefabId)
        {
            Calls.Add($"resolve:{asServer}:{prefabId}");
            return Fault != (asServer ? "server-lookup" : "client-lookup");
        }
        public IReadOnlyList<string> ReadBehaviourSignature()
        {
            Calls.Add("signature");
            if (Fault == "signature-throws") throw new InvalidOperationException();
            return Signature;
        }
    }
}
