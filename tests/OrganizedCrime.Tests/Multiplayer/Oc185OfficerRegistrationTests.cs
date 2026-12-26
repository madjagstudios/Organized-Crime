using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Multiplayer;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

public sealed class Oc185OfficerRegistrationTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Oc185_officer_uses_dedicated_first_slot_and_preserves_game_collection(bool asServer)
    {
        var game = new Registration { CollectionId = 0, StoredCount = 217 };
        var officer = new Registration();
        var registry = new OcPrefabRegistry();
        registry.RegisterOfficer(id => id == 65001 ? officer : game, asServer, "officergreen");
        Assert.Equal(217, game.Count);
        Assert.Equal(0, game.Adds);
        Assert.Equal(new[] { asServer }, officer.Lookups);
        var entry = Assert.Single(registry.Manifest.Entries);
        Assert.Equal("Officer", entry.Family);
        Assert.Equal("OC_OfficerTemplate:source=officergreen", entry.StableName);
        Assert.Equal((ushort)65001, entry.CollectionId);
        Assert.Equal((ushort)0, entry.PrefabId);
        Assert.Equal(officer.Signature, entry.BehaviourSignature);
        Assert.True(registry.OfficerRegistered);
    }

    [Theory]
    [InlineData("occupied")]
    [InlineData("wrong-collection")]
    [InlineData("wrong-slot")]
    [InlineData("no-add")]
    [InlineData("lookup")]
    [InlineData("signature")]
    [InlineData("empty-signature")]
    public void Oc185_officer_registration_failure_never_publishes_readiness(string fault)
    {
        var registry = new OcPrefabRegistry();
        var target = new Registration { Fault = fault };
        Assert.ThrowsAny<Exception>(() => registry.RegisterOfficer(_ => target, false, "officergreen"));
        Assert.False(registry.OfficerRegistered);
        Assert.Empty(registry.Manifest.Entries);
        if (fault == "occupied") Assert.Equal(0, target.Adds);
    }

    [Fact]
    public void Oc185_officer_manifest_records_every_ordered_type_and_resets_only_its_family()
    {
        var registry = new OcPrefabRegistry();
        var target = new Registration();
        registry.RegisterOfficer(_ => target, true, "officergreen");
        registry.RegisterWarehouse(new Oc185PrefabRegistrationTests.FakeRegistration());
        var snapshot = registry.Manifest;
        Assert.Equal(new[] { "Warehouse", "Officer" }, snapshot.Entries.Select(e => e.Family));
        target.Signature[1] = "changed";
        Assert.Equal("Child.Movement", snapshot.Entries[1].BehaviourSignature[1]);
        Assert.Throws<InvalidOperationException>(() => registry.RegisterOfficer(_ => new Registration(), true, "officergreen"));
        registry.ForgetOfficer();
        Assert.False(registry.OfficerRegistered);
        Assert.True(registry.WarehouseRegistered);
        registry.RegisterOfficer(_ => new Registration(), false, "officergreen");
        Assert.Equal(snapshot.Hash(), registry.Manifest.Hash());
        var reordered = new OcPrefabRegistry();
        reordered.RegisterWarehouse(new Oc185PrefabRegistrationTests.FakeRegistration());
        reordered.RegisterOfficer(_ => new Registration { Signature = new[] { "Officer", "Child.Combat", "Child.Movement" } }, false, "officergreen");
        Assert.NotEqual(snapshot.Hash(), reordered.Manifest.Hash());
    }

    [Fact]
    public void Oc185_client_waits_for_source_and_stability_then_registers_once_without_spawning()
    {
        var target = new Target();
        var role = "UNKNOWN";
        var client = new OcOfficerPrefabClient(() => role, target);
        client.Update(); client.OnLoadComplete();
        Assert.Equal(0, target.Attempts);
        role = "Client";
        client.Update();
        Assert.False(client.Registered);
        target.Result = OcOfficerWorldStatus.NotReady;
        client.Update();
        Assert.False(client.Registered);
        target.Result = OcOfficerWorldStatus.Ok;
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
    public void Oc185_officer_guest_requires_explicit_client_role(string role)
    {
        var target = new Target { Result = OcOfficerWorldStatus.Ok };
        var client = new OcOfficerPrefabClient(() => role, target);
        client.OnLoadComplete(); client.Update(); client.Reset();
        Assert.Equal(0, target.Attempts);
        Assert.Equal(0, target.Resets);
        Assert.False(client.Registered);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Oc185_failed_client_build_stops_retrying_until_reset(bool throws)
    {
        var target = new Target { Result = OcOfficerWorldStatus.Failed, Throws = throws };
        var client = new OcOfficerPrefabClient(() => "Client", target);
        client.OnLoadComplete(); client.Update();
        Assert.Equal(1, target.Attempts);
        Assert.False(client.Registered);
        client.Reset();
        target.Throws = false; target.Result = OcOfficerWorldStatus.Ok;
        client.OnLoadComplete();
        Assert.True(client.Registered);
    }

    private sealed class Target : IOcOfficerPrefabClientTarget
    {
        public OcOfficerWorldStatus Result = OcOfficerWorldStatus.NotReady;
        public bool Throws;
        public int Attempts;
        public int Resets;
        public OcOfficerWorldStatus RegisterGuestOfficerPrefab()
        {
            Attempts++;
            if (Throws) throw new InvalidOperationException();
            return Result;
        }
        public void ResetGuestOfficerPrefab() => Resets++;
    }

    private sealed class Registration : IOcPrefabRegistration
    {
        public string? Fault;
        public int StoredCount;
        public int Adds;
        public List<bool> Lookups { get; } = new();
        public string[] Signature = { "Officer", "Child.Movement", "Child.Combat" };
        public int Count => Fault == "occupied" ? 1 : StoredCount;
        public ushort PrefabId => (ushort)(Fault == "wrong-slot" ? 9 : 0);
        private ushort _collection = 65001;
        public ushort CollectionId { get => Fault == "wrong-collection" ? (ushort)0 : _collection; set => _collection = value; }
        public void Add() { Adds++; if (Fault != "no-add") StoredCount++; }
        public bool Resolves(bool asServer, ushort prefabId) { Lookups.Add(asServer); return Fault != "lookup"; }
        public IReadOnlyList<string> ReadBehaviourSignature() => Fault == "signature"
            ? throw new InvalidOperationException() : Fault == "empty-signature" ? Array.Empty<string>() : Signature;
    }
}
