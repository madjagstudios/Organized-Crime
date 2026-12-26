using OrganizedCrime.Core.Multiplayer;
using OrganizedCrime.Model.Multiplayer;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Multiplayer;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

public sealed class Oc185EagerHostTests
{
    private static readonly OcBuildFingerprint Build = new(1, Guid.Empty);
    private static TimeSpan At(double seconds) => TimeSpan.FromSeconds(seconds);
    private sealed class Wire : IOcPeerHostTransport
    {
        public readonly List<OcRejectReason> Rejections = new();
        public readonly List<string> Logs = new();
        public int Rebuilds;
        public void SendReject(long token, string version, OcRejectReason reason) => Rejections.Add(reason);
        public void Disconnect(long token) { }
        public void RebuildObservers(long token) => Rebuilds++;
        public (int Observed, int Spawned) CountObservers(long token) => (0, 0);
        public void Notify(string text) { }
        public void Log(string text) => Logs.Add(text);
    }
    private static (OcPeerHostHandshake Host, Wire Wire, OcPeerAdmissionHost Hold) Host(Func<byte[]>? hash = null)
    {
        var hold = new OcPeerAdmissionHost(); hold.Initialize(() => true, _ => { });
        var wire = new Wire();
        return (new OcPeerHostHandshake(hold, wire, Build, hash ?? (() => new byte[32]), "2.1.0", hostManifestFinal: false), wire, hold);
    }

    [Fact]
    public void Oc185_early_hello_keeps_latest_owned_frame_and_is_judged_only_after_host_final()
    {
        var (h, w, hold) = Host();
        h.Connected(7, 70, At(0));
        h.Hello(7, 70, new byte[3], At(1));
        var frame = OcHelloCodec.Encode(Build, new byte[32], 2);
        h.Hello(7, 70, frame, At(2)); frame[0] ^= 255;
        h.Tick(At(120));
        Assert.False(hold.IsReady(70)); Assert.Empty(w.Rejections);
        h.SetHostManifestFinal(At(121));
        Assert.True(h.HostManifestFinal); Assert.True(hold.IsReady(70));
        Assert.Equal(1, w.Rebuilds);
        h.SetHostManifestFinal(At(122)); Assert.Equal(1, w.Rebuilds);
    }

    [Theory]
    [InlineData(0, 100, 129.9, false)]
    [InlineData(0, 100, 130, true)]
    [InlineData(110, 100, 139.9, false)]
    [InlineData(110, 100, 140, true)]
    public void Oc185_deadline_starts_at_later_of_connection_and_host_final(double connected, double final, double tick, bool timeout)
    {
        var (h, w, _) = Host();
        if (connected < final) h.Connected(7, 70, At(connected));
        h.SetHostManifestFinal(At(final));
        if (connected >= final) h.Connected(7, 70, At(connected));
        h.Tick(At(tick));
        Assert.Equal(timeout ? new[] { OcRejectReason.Timeout } : Array.Empty<OcRejectReason>(), w.Rejections);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Oc185_final_host_missing_family_accepts_only_same_manifest(bool guestIncludesFamily)
    {
        var hostManifest = new OcPrefabManifest(Array.Empty<OcPrefabManifest.Entry>());
        var guestManifest = guestIncludesFamily
            ? new OcPrefabManifest(new[] { new OcPrefabManifest.Entry("Officer", 65001, 0, "OC_OfficerTemplate:source=test", new[] { "Officer" }) })
            : hostManifest;
        var (h, w, hold) = Host(hostManifest.Hash);
        h.Connected(7, 70, At(0));
        h.Hello(7, 70, OcHelloCodec.Encode(Build, guestManifest.Hash(), 1), At(1));
        h.SetHostManifestFinal(At(40));
        Assert.Equal(!guestIncludesFamily, hold.IsReady(70));
        if (guestIncludesFamily) Assert.Contains(w.Logs, s => s.Contains("prefab manifest mismatch"));
    }

    [Fact]
    public void Oc185_reset_discards_buffer_and_final_state_and_reconnect_discards_old_hello()
    {
        var (h, w, hold) = Host();
        h.Connected(7, 70, At(0)); h.Hello(7, 70, OcHelloCodec.Encode(Build, new byte[32], 1), At(1));
        h.Disconnected(7, 70); h.Connected(7, 71, At(2)); h.SetHostManifestFinal(At(50));
        Assert.False(hold.IsReady(71)); Assert.Equal(0, w.Rebuilds);
        h.Reset(); Assert.False(h.HostManifestFinal);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1000000)]
    public void Oc185_last_malformed_hello_is_bounded_and_rejected_after_final(int size)
    {
        var (h, w, hold) = Host();
        h.Connected(7, 70, At(0));
        h.Hello(7, 70, OcHelloCodec.Encode(Build, new byte[32], 1), At(1));
        h.Hello(7, 70, new byte[size], At(2));
        Assert.Empty(w.Rejections);
        h.SetHostManifestFinal(At(100));
        Assert.Equal(new[] { OcRejectReason.Malformed }, w.Rejections);
        Assert.False(hold.IsReady(70));
    }

    [Fact]
    public void Oc185_final_missing_guest_family_sends_actual_manifest_instead_of_waiting_forever()
    {
        var manifest = new OcPrefabManifest(Array.Empty<OcPrefabManifest.Entry>());
        var sent = new List<byte[]>();
        var guest = new OcPeerAdmissionClient(Build, manifest.Hash, sent.Add, _ => { }, () => { }, _ => { });
        guest.Tick(At(0), true, false, false, false);
        Assert.Empty(sent);
        guest.Tick(At(30), true, false, false, false, manifestFinal: true);
        Assert.True(new OcHelloCodec().TryDecode(Assert.Single(sent), out var hello));
        Assert.Equal(manifest.Hash(), hello.ManifestHash);
    }

    [Fact]
    public void Oc185_final_missing_families_are_logged_once_per_load_and_never_invented()
    {
        var registry = new OcPrefabRegistry();
        var logs = new List<string>();
        var finalized = 0;
        registry.PreparationCompleted += () => finalized++;
        registry.FinalizePreparation(logs.Add); registry.FinalizePreparation(logs.Add);
        Assert.True(registry.PreparationFinal);
        Assert.Equal(3, logs.Count); Assert.Equal(1, finalized);
        Assert.Empty(registry.Manifest.Entries);
        registry.ResetPreparation(); Assert.False(registry.PreparationFinal);
        registry.RegisterWarehouse(new Oc185PrefabRegistrationTests.FakeRegistration());
        logs.Clear(); registry.FinalizePreparation(logs.Add);
        Assert.Equal(2, logs.Count);
        Assert.DoesNotContain(logs, s => s.Contains("omits warehouse"));
        Assert.Equal(2, finalized);
    }

    [Fact]
    public void Oc185_late_family_cannot_silently_change_a_final_manifest_for_admitted_peers()
    {
        var registry = new OcPrefabRegistry();
        var (host, wire, hold) = Host(() => registry.Manifest.Hash());
        registry.ManifestInvalidated += host.InvalidateHostManifest;
        registry.FinalizePreparation(_ => { });
        host.SetHostManifestFinal(At(0)); host.Connected(7, 70, At(1));
        host.Hello(7, 70, OcHelloCodec.Encode(Build, registry.Manifest.Hash(), 1), At(2));
        Assert.True(hold.IsReady(70));
        // Solo gameplay can still prepare a newly available source. Remote reuse
        // of the old final manifest must fail before that family can spawn.
        registry.RegisterWarehouse(new Oc185PrefabRegistrationTests.FakeRegistration());
        Assert.True(registry.WarehouseRegistered);
        Assert.False(hold.IsReady(70)); Assert.Equal(new[] { OcRejectReason.Mismatch }, wire.Rejections);
        host.Connected(8, 80, At(3));
        Assert.Equal(2, wire.Rejections.Count);
        Assert.False(hold.IsReady(80));
    }

    [Theory]
    [InlineData("Client")]
    [InlineData("ListenHost")]
    public void Oc185_source_absence_waits_thirty_seconds_without_bypassing_stability(string role)
    {
        long now = 0;
        var target = new WaitingTarget();
        var officer = new OcOfficerPrefabClient(() => role, target, true, () => now);
        var checkpoint = new OcCheckpointPrefabClient(() => role, target, true, () => now);
        officer.OnLoadComplete(); checkpoint.OnLoadComplete();
        now = 29999; officer.Update(); checkpoint.Update();
        Assert.False(officer.Final); Assert.False(checkpoint.Final);
        now = 30000; officer.Update(); checkpoint.Update();
        Assert.True(officer.Final); Assert.True(checkpoint.Final);
        Assert.False(officer.Registered); Assert.False(checkpoint.Registered);
        var calls = target.Calls;
        officer.Update(); checkpoint.Update(); Assert.Equal(calls, target.Calls);
        officer.Reset(); checkpoint.Reset();
        target.Ready = true;
        officer.OnLoadComplete(); checkpoint.OnLoadComplete();
        Assert.True(officer.Registered); Assert.True(checkpoint.Registered);
    }

    private sealed class WaitingTarget : IOcOfficerPrefabClientTarget, IOcCheckpointPrefabClientTarget
    {
        public int Calls;
        public bool Ready;
        public OcOfficerWorldStatus RegisterGuestOfficerPrefab() { Calls++; return Ready ? OcOfficerWorldStatus.Ok : OcOfficerWorldStatus.NotReady; }
        public OcOfficerWorldStatus PrepareHostOfficerPrefab() => RegisterGuestOfficerPrefab();
        public void ResetGuestOfficerPrefab() { }
        public void UsePrefabRegistry(OcPrefabRegistry registry) { }
        public Chapter3CheckpointWorldStatus RegisterGuestCheckpointPrefab() { Calls++; return Ready ? Chapter3CheckpointWorldStatus.Ok : Chapter3CheckpointWorldStatus.NotReady; }
        public Chapter3CheckpointWorldStatus PrepareHostCheckpointPrefab() => RegisterGuestCheckpointPrefab();
        public void ResetCheckpointPrefab() { }
    }

    private sealed class Targets : IOcWarehousePrefabClientTarget, IOcOfficerPrefabClientTarget, IOcCheckpointPrefabClientTarget
    {
        public int Warehouses, Officers, Checkpoints, Resets;
        public bool Missing;
        public bool Stable;
        public bool RegisterGuestPrefab() => throw new InvalidOperationException("guest route on host");
        public bool PrepareHostPrefab() { Warehouses++; return !Missing; }
        public void ResetGuestPrefab() => Resets++;
        public OcOfficerWorldStatus RegisterGuestOfficerPrefab() => throw new InvalidOperationException("guest route on host");
        public OcOfficerWorldStatus PrepareHostOfficerPrefab() { Officers++; return Stable && !Missing ? OcOfficerWorldStatus.Ok : OcOfficerWorldStatus.NotReady; }
        public void ResetGuestOfficerPrefab() => Resets++;
        public void UsePrefabRegistry(OcPrefabRegistry registry) { }
        public Chapter3CheckpointWorldStatus RegisterGuestCheckpointPrefab() => throw new InvalidOperationException("guest route on host");
        public Chapter3CheckpointWorldStatus PrepareHostCheckpointPrefab() { Checkpoints++; return Missing ? Chapter3CheckpointWorldStatus.Failed : Chapter3CheckpointWorldStatus.Ok; }
        public void ResetCheckpointPrefab() => Resets++;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Oc185_listen_host_prepares_all_families_once_and_waits_for_officer_stability(bool missing)
    {
        var target = new Targets { Missing = missing };
        var role = "OfflineOrStarting";
        long milliseconds = 0;
        var warehouse = new OcWarehousePrefabClient(() => role, target, prepareHost: true, nowMilliseconds: () => milliseconds);
        var officer = new OcOfficerPrefabClient(() => role, target, prepareHost: true, nowMilliseconds: () => milliseconds);
        var checkpoint = new OcCheckpointPrefabClient(() => role, target, prepareHost: true);
        warehouse.OnLoadComplete(); officer.OnLoadComplete(); checkpoint.OnLoadComplete();
        Assert.False(warehouse.Final); Assert.False(officer.Final); Assert.False(checkpoint.Final);
        role = "ListenHost";
        warehouse.Update(); officer.Update(); checkpoint.Update();
        Assert.Equal(!missing, warehouse.Final); Assert.True(checkpoint.Final); Assert.False(officer.Final);
        target.Stable = true;
        if (missing) milliseconds = 30000;
        warehouse.Update(); officer.Update(); checkpoint.Update();
        Assert.True(warehouse.Final); Assert.True(officer.Final); Assert.Equal(missing ? 2 : 1, target.Warehouses); Assert.Equal(1, target.Checkpoints);
        Assert.Equal(2, target.Officers);
        Assert.Equal(!missing, warehouse.Registered); Assert.Equal(!missing, officer.Registered);
        role = "OfflineOrStarting";
        warehouse.Reset(); officer.Reset(); checkpoint.Reset();
        Assert.False(warehouse.Final); Assert.False(officer.Final); Assert.False(checkpoint.Final);
        Assert.Equal(3, target.Resets);
    }

    [Theory]
    [InlineData(1, 0, 65000, true, true, true)]
    [InlineData(2, 0, 65000, true, true, false)]
    [InlineData(0, 0, 65000, true, true, false)]
    [InlineData(1, 1, 65000, true, true, false)]
    [InlineData(1, 0, 65001, true, true, false)]
    [InlineData(1, 0, 65000, false, true, false)]
    [InlineData(1, 0, 65000, true, false, false)]
    public void Oc185_warehouse_reuse_requires_exact_prepared_slot(int count, ushort prefab, ushort collection, bool server, bool client, bool expected)
    {
        Assert.Equal(expected, OcPrefabRegistry.IsPreparedWarehouseSlot(count, prefab, collection, server, client));
    }
}
