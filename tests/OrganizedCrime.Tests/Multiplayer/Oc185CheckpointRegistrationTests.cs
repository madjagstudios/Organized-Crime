using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Multiplayer;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

public sealed class Oc185CheckpointRegistrationTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Oc185_checkpoint_uses_dedicated_first_slot_and_preserves_game_collection(bool asServer)
    {
        var game = new Registration { CollectionId = 0, StoredCount = 217 };
        var checkpoint = new Registration();
        var registry = new OcPrefabRegistry();
        registry.RegisterCheckpoint(id => id == 65002 ? checkpoint : game, asServer, "Docks");
        Assert.Equal(217, game.Count);
        Assert.Equal(0, game.Adds);
        Assert.Equal(new[] { asServer }, checkpoint.Lookups);
        var entry = Assert.Single(registry.Manifest.Entries);
        Assert.Equal("Checkpoint", entry.Family);
        Assert.Equal("OC_CheckpointTemplate:source=Docks", entry.StableName);
        Assert.Equal((ushort)65002, entry.CollectionId);
        Assert.Equal((ushort)0, entry.PrefabId);
        Assert.Equal(checkpoint.Signature, entry.BehaviourSignature);
        Assert.True(registry.CheckpointRegistered);
    }

    [Theory]
    [InlineData("occupied")]
    [InlineData("wrong-collection")]
    [InlineData("wrong-slot")]
    [InlineData("no-add")]
    [InlineData("lookup")]
    [InlineData("signature")]
    [InlineData("empty-signature")]
    public void Oc185_checkpoint_registration_failure_never_publishes_readiness(string fault)
    {
        var registry = new OcPrefabRegistry();
        var target = new Registration { Fault = fault };
        Assert.ThrowsAny<Exception>(() => registry.RegisterCheckpoint(_ => target, false, "Docks"));
        Assert.False(registry.CheckpointRegistered);
        Assert.Empty(registry.Manifest.Entries);
        if (fault == "occupied") Assert.Equal(0, target.Adds);
    }

    [Fact]
    public void Oc185_checkpoint_manifest_records_every_ordered_type_and_resets_only_its_family()
    {
        var registry = new OcPrefabRegistry();
        var target = new Registration();
        registry.RegisterCheckpoint(_ => target, true, "Docks");
        registry.RegisterWarehouse(new Oc185PrefabRegistrationTests.FakeRegistration());
        var snapshot = registry.Manifest;
        Assert.Equal(new[] { "Warehouse", "Checkpoint" }, snapshot.Entries.Select(e => e.Family));
        target.Signature[1] = "changed";
        Assert.Equal("Child.Detector", snapshot.Entries[1].BehaviourSignature[1]);
        Assert.Throws<InvalidOperationException>(() => registry.RegisterCheckpoint(_ => new Registration(), true, "Docks"));
        registry.ForgetCheckpoint();
        Assert.False(registry.CheckpointRegistered);
        Assert.True(registry.WarehouseRegistered);
        registry.RegisterCheckpoint(_ => new Registration(), false, "Docks");
        Assert.Equal(snapshot.Hash(), registry.Manifest.Hash());
        var reordered = new OcPrefabRegistry();
        reordered.RegisterWarehouse(new Oc185PrefabRegistrationTests.FakeRegistration());
        reordered.RegisterCheckpoint(_ => new Registration { Signature = new[] { "Checkpoint", "Child.Gate", "Child.Detector" } }, false, "Docks");
        Assert.NotEqual(snapshot.Hash(), reordered.Manifest.Hash());
    }

    [Fact]
    public void Oc185_client_waits_for_source_then_registers_once_without_spawning()
    {
        var target = new Target();
        var role = "UNKNOWN";
        var client = new OcCheckpointPrefabClient(() => role, target);
        client.Update(); client.OnLoadComplete();
        Assert.Equal(0, target.Attempts);
        role = "Client";
        client.Update();
        Assert.False(client.Registered);
        target.Result = Chapter3CheckpointWorldStatus.NotReady;
        client.Update();
        Assert.False(client.Registered);
        target.Result = Chapter3CheckpointWorldStatus.Ok;
        client.Update(); client.Update(); client.OnLoadComplete();
        Assert.Equal(3, target.Attempts);
        Assert.True(client.Registered);
        role = "OfflineOrStarting";
        client.Reset();
        Assert.False(client.Registered);
        Assert.Equal(1, target.Resets);
        role = "Client";
        client.Update();
        Assert.Equal(3, target.Attempts);
        client.OnLoadComplete();
        Assert.Equal(4, target.Attempts);
    }

    [Theory]
    [InlineData("ListenHost")]
    [InlineData("ServerOnlyUnsupported")]
    [InlineData("OfflineOrStarting")]
    [InlineData("UNKNOWN")]
    public void Oc185_checkpoint_guest_requires_explicit_client_role(string role)
    {
        var target = new Target { Result = Chapter3CheckpointWorldStatus.Ok };
        var client = new OcCheckpointPrefabClient(() => role, target);
        client.OnLoadComplete(); client.Update(); client.Reset();
        Assert.Equal(0, target.Attempts);
        Assert.Equal(1, target.Resets);
        Assert.False(client.Registered);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Oc185_failed_client_build_stops_retrying_until_reset(bool throws)
    {
        var target = new Target { Result = Chapter3CheckpointWorldStatus.Failed, Throws = throws };
        var client = new OcCheckpointPrefabClient(() => "Client", target);
        client.OnLoadComplete(); client.Update();
        Assert.Equal(1, target.Attempts);
        Assert.False(client.Registered);
        client.Reset();
        target.Throws = false; target.Result = Chapter3CheckpointWorldStatus.Ok;
        client.OnLoadComplete();
        Assert.True(client.Registered);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    [InlineData("\u00e9")]
    public void Oc185_checkpoint_invalid_source_never_touches_collection(string? sourceId)
    {
        var registry = new OcPrefabRegistry();
        var calls = 0;
        Assert.Throws<ArgumentException>(() => registry.RegisterCheckpoint(_ => { calls++; return new Registration(); }, true, sourceId!));
        Assert.Equal(0, calls);
        Assert.False(registry.CheckpointRegistered);
    }

    [Fact]
    public void Oc185_checkpoint_source_identity_and_child_order_are_part_of_compatibility()
    {
        var host = new OcPrefabRegistry();
        host.RegisterCheckpoint(_ => new Registration(), true, "Docks");
        var guest = new OcPrefabRegistry();
        guest.RegisterCheckpoint(_ => new Registration(), false, "Docks");
        Assert.Equal(host.Manifest.Hash(), guest.Manifest.Hash());
        guest.ForgetCheckpoint();
        guest.RegisterCheckpoint(_ => new Registration(), false, "Western");
        Assert.NotEqual(host.Manifest.Hash(), guest.Manifest.Hash());
        guest.ForgetCheckpoint();
        guest.RegisterCheckpoint(_ => new Registration { Signature = new[] { "Checkpoint", "Child.Gate", "Child.Detector" } }, false, "Docks");
        Assert.NotEqual(host.Manifest.Hash(), guest.Manifest.Hash());
    }

    [Fact]
    public void Oc185_checkpoint_instance_must_match_registered_id_and_entire_ordered_signature()
    {
        var registry = new OcPrefabRegistry();
        var signature = new Registration().Signature;
        Assert.False(registry.CheckpointInstanceMatches(65002, 0, signature));
        registry.RegisterCheckpoint(_ => new Registration(), true, "Docks");
        Assert.True(registry.CheckpointInstanceMatches(65002, 0, signature));
        Assert.False(registry.CheckpointInstanceMatches(0, 0, signature));
        Assert.False(registry.CheckpointInstanceMatches(65002, 1, signature));
        Assert.False(registry.CheckpointInstanceMatches(65002, 0, signature.Take(1).ToArray()));
        Assert.False(registry.CheckpointInstanceMatches(65002, 0, signature.Reverse().ToArray()));
        Assert.False(registry.CheckpointInstanceMatches(65002, 0, signature.Append("UnexpectedChild").ToArray()));
        registry.ForgetCheckpoint();
        Assert.False(registry.CheckpointInstanceMatches(65002, 0, signature));
    }

    [Fact]
    public void Oc185_checkpoint_family_order_and_reset_preserve_both_other_families()
    {
        var registry = new OcPrefabRegistry();
        registry.RegisterCheckpoint(_ => new Registration(), false, "Docks");
        registry.RegisterOfficer(_ => new Registration { CollectionId = 65001 }, false, "officergreen");
        registry.RegisterWarehouse(new Oc185PrefabRegistrationTests.FakeRegistration());
        var snapshot = registry.Manifest;
        Assert.Equal(new[] { "Warehouse", "Officer", "Checkpoint" }, snapshot.Entries.Select(e => e.Family));
        registry.ForgetCheckpoint();
        Assert.True(registry.WarehouseRegistered);
        Assert.True(registry.OfficerRegistered);
        Assert.False(registry.CheckpointRegistered);
        registry.RegisterCheckpoint(_ => new Registration(), true, "Docks");
        Assert.Equal(snapshot.Hash(), registry.Manifest.Hash());
    }

    [Fact]
    public void Oc185_checkpoint_production_guest_registration_fails_closed_without_native_runtime()
    {
        var world = new Il2CppChapter3CheckpointWorld();
        var registry = new OcPrefabRegistry();
        world.UsePrefabRegistry(registry);
        Assert.Equal(Chapter3CheckpointWorldStatus.NotHost, world.RegisterGuestCheckpointPrefab());
        world.ResetCheckpointPrefab();
        world.ResetCheckpointPrefab();
        Assert.False(registry.CheckpointRegistered);
    }
    private sealed class Target : IOcCheckpointPrefabClientTarget
    {
        public Chapter3CheckpointWorldStatus Result = Chapter3CheckpointWorldStatus.NotReady;
        public bool Throws;
        public int Attempts;
        public int Resets;
        public void UsePrefabRegistry(OcPrefabRegistry registry) { }
        public Chapter3CheckpointWorldStatus RegisterGuestCheckpointPrefab()
        {
            Attempts++;
            if (Throws) throw new InvalidOperationException();
            return Result;
        }
        public void ResetCheckpointPrefab() => Resets++;
    }

    private sealed class Registration : IOcPrefabRegistration
    {
        public string? Fault;
        public int StoredCount;
        public int Adds;
        public List<bool> Lookups { get; } = new();
        public string[] Signature = { "Checkpoint", "Child.Detector", "Child.Gate" };
        public int Count => Fault == "occupied" ? 1 : StoredCount;
        public ushort PrefabId => (ushort)(Fault == "wrong-slot" ? 9 : 0);
        private ushort _collection = 65002;
        public ushort CollectionId { get => Fault == "wrong-collection" ? (ushort)0 : _collection; set => _collection = value; }
        public void Add() { Adds++; if (Fault != "no-add") StoredCount++; }
        public bool Resolves(bool asServer, ushort prefabId) { Lookups.Add(asServer); return Fault != "lookup"; }
        public IReadOnlyList<string> ReadBehaviourSignature() => Fault == "signature"
            ? throw new InvalidOperationException() : Fault == "empty-signature" ? Array.Empty<string>() : Signature;
    }
}
