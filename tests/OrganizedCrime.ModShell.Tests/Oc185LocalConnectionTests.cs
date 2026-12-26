using System.Reflection;
using Il2CppFishNet;
using Il2CppFishNet.Connection;
using Il2CppFishNet.Managing.Client;
using Il2CppFishNet.Managing.Server;
using Il2CppFishNet.Managing.Transporting;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Multiplayer;
using Xunit;

namespace OrganizedCrime.ModShell.Tests;

[CollectionDefinition("OC-185 native session", DisableParallelization = true)]
public sealed class Oc185NativeSessionCollection { }

[Collection("OC-185 native session")]
public sealed class Oc185LocalConnectionTests
{
    // Stands in for the game's own observer check, so these tests cover what the session does after a
    // connection is held. Whether the game holds it needs a live test.
    private sealed class PreAuthenticationObservation
    {
        internal bool ConditionMet(NetworkConnection connection, bool added, out bool notProcessed)
        {
            notProcessed = false;
            var kind = OcPeerConnectionClassifier.Classify(connection);
            if (kind == OcPeerConnectionKind.Local) return true;
            if (kind == OcPeerConnectionKind.Unclassified)
                OcPeerHoldStartup.Admission.HoldUnclassified(connection.Pointer.ToInt64());
            return OcPeerHoldStartup.Admission.IsReady(connection.Pointer.ToInt64());
        }
    }
    [Fact]
    public void Multipass_host_needs_both_authenticated_local_connections_when_second_transport_opens()
    {
        using var rig = new Rig(true, true);
        static bool Host() => OrganizedCrime.Runtime.Platform.FishNetHostGate.IsHostNow();
        rig.Server.SingleTransport = true;
        Assert.True(Host());
        rig.Server.SingleTransport = false;
        Assert.False(Host());
        rig.PublishLocal();
        rig.Client.Connection!.ReadLocal = () => true;
        Assert.False(Host());
        rig.Server.Authenticate(rig.Local);
        Assert.True(Host());
        rig.Local.ReadLocal = () => false;
        Assert.False(Host());
        rig.Local.ReadLocal = () => true;
        rig.Local.Authenticated = false;
        Assert.False(Host());
        rig.Local.Authenticated = true;
        rig.Client.Connection.Authenticated = false;
        Assert.False(Host());
        rig.Client.Connection.Authenticated = true;
        rig.Client.Connection.ClientId++;
        Assert.False(Host());
        rig.Client.Connection.ClientId--;
        rig.Client.Started = false;
        Assert.False(Host());
        rig.Client.Started = true;
        rig.Server.Started = false;
        Assert.False(Host());
    }

    [Fact]
    public void Only_the_authenticated_host_player_can_advance_host_services()
    {
        using var rig = new Rig(true, true);
        rig.Server.SingleTransport = true;
        rig.PublishLocal();
        rig.Client.Connection!.ReadLocal = () => true;
        rig.Server.Authenticate(rig.Local);
        var guest = rig.Connection(6, 106);
        rig.Server.Authenticate(guest);
        static bool Owner(bool initialized, bool self, NetworkConnection? c) =>
            OrganizedCrime.Runtime.Platform.FishNetHostGate.IsHostPlayer(initialized, self, c);
        Assert.True(Owner(true, true, rig.Local));
        Assert.False(Owner(true, false, guest));
        Assert.False(Owner(true, true, guest));
        Assert.False(Owner(false, true, rig.Local));
        Assert.False(Owner(true, true, null));
        guest.ReadLocal = () => true;
        Assert.False(Owner(true, true, guest));
        rig.Local.Authenticated = false;
        Assert.False(Owner(true, true, rig.Local));
        rig.Server.Started = false;
        Assert.False(Owner(true, true, rig.Client.Connection));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Refused_peer_never_gets_world_access_during_flush_or_kicks_a_replacement(bool replace)
    {
        using var rig = new Rig(false, true);
        rig.PublishLocal();
        var guest = rig.Connection(8, 108);
        rig.Server.Authenticate(guest);
        rig.Host.SetHostManifestFinal(TimeSpan.Zero);
        var status = rig.Host.ReadStatus(TimeSpan.Zero);
        var wrong = status.ManifestHash.ToArray();
        wrong[0] ^= 1;
        var hello = OrganizedCrime.Core.Multiplayer.OcHelloCodec.Encode(status.Build, wrong, 1);
        rig.Host.Hello(8, 108, hello, TimeSpan.FromSeconds(1));
        Assert.False(OcPeerHoldStartup.Admission.IsReady(108));
        Assert.DoesNotContain(108L, OcPeerObserverHold.MatchMembers);
        Assert.NotNull(rig.Session.Pump);
        rig.Session.FlushRefusals(TimeSpan.Zero);
        Assert.Equal(0, guest.Kicks);
        var next = rig.Connection(8, 208);
        if (replace) rig.Server.Authenticate(next);
        rig.Session.FlushRefusals(TimeSpan.MaxValue);
        rig.Session.FlushRefusals(TimeSpan.MaxValue);
        Assert.Equal(replace ? 0 : 1, guest.Kicks);
        Assert.Equal(0, next.Kicks);
        Assert.Equal(0, rig.Local.Kicks);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Stopped_peer_does_not_leave_snapshot_or_delayed_close_on_a_recycled_handle(bool mismatch)
    {
        using var rig = new Rig(false, true);
        rig.PublishLocal();
        rig.Session.BindWorld(() => default);
        var clock = (System.Diagnostics.Stopwatch)typeof(OcPeerNetworkSession)
            .GetField("_clock", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(rig.Session)!;
        NetworkConnection Join(bool fail)
        {
            var guest = rig.Connection(8, 108);
            rig.Server.Authenticate(guest);
            var status = rig.Host.ReadStatus(TimeSpan.Zero);
            var hash = status.ManifestHash.ToArray();
            if (fail) hash[0] ^= 1;
            var hello = OrganizedCrime.Core.Multiplayer.OcHelloCodec.Encode(status.Build, hash, 1);
            rig.Host.Hello(8, 108, hello, clock.Elapsed);
            rig.Pump();
            return guest;
        }
        var old = Join(mismatch);
        if (mismatch) Assert.Empty(rig.Server.WorldRecipients);
        else Assert.Same(old, Assert.Single(rig.Server.WorldRecipients));
        rig.Server.WorldRecipients.Clear();
        rig.Server.Clients.Remove(8);
        rig.Server.OnRemoteConnectionState!.Invoke(old, new() { ConnectionState = Il2CppFishNet.Transporting.RemoteConnectionState.Stopped });
        var next = Join(false);
        rig.Session.FlushRefusals(TimeSpan.MaxValue);
        Assert.Equal(0, next.Kicks);
        Assert.Same(next, Assert.Single(rig.Server.WorldRecipients));
        Assert.True(OcPeerHoldStartup.Admission.IsReady(108));
    }

    private sealed class Rig : IDisposable
    {
        internal readonly ServerManager Server = new();
        internal readonly ClientManager Client = new();
        internal readonly TransportManager Transport = new();
        internal readonly OcPeerNetworkSession Session;
        internal readonly NetworkConnection Local;
        internal OcPeerHostHandshake Host => (OcPeerHostHandshake)typeof(OcPeerNetworkSession)
            .GetField("_host", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(Session)!;
        internal Rig(bool yak, bool hold)
        {
            InstanceFinder.ServerManager = Server;
            InstanceFinder.ClientManager = Client;
            InstanceFinder.TransportManager = Transport;
            Transport.LocalTransport = _ => yak;
            OcPeerHoldStartup.Admission.Initialize(() => hold, _ => { });
            Local = Connection(4, 104);
            Session = new OcPeerNetworkSession(new OcPrefabRegistry(), "test");
            Session.Start();
        }
        internal NetworkConnection Connection(int id, int token) => new()
        {
            ClientId = id, ReadPointer = () => new IntPtr(token),
            ReadLocal = () => Client.Connection?.Authenticated == true && Client.Connection.ClientId == id
        };
        internal void PublishLocal() => Client.Connection = new NetworkConnection { ClientId = Local.ClientId, Authenticated = true };
        internal void Pump()
        {
            typeof(OcPeerNetworkSession).GetField("_nextTick", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(Session, TimeSpan.Zero);
            Session.Pump?.Invoke();
        }
        public void Dispose()
        {
            Session.Dispose();
            InstanceFinder.ServerManager = null;
            InstanceFinder.ClientManager = null;
            InstanceFinder.TransportManager = null;
        }
    }

    [Fact]
    public void Oc185_pending_guest_never_joins_match_and_ready_guest_is_revoked_on_reject()
    {
        using var rig = new Rig(false, true);
        rig.PublishLocal();
        var guest = rig.Connection(8, 108);
        rig.Server.Authenticate(guest);
        Assert.DoesNotContain(108L, OcPeerObserverHold.MatchMembers);
        rig.Host.SetHostManifestFinal(TimeSpan.Zero);
        var status = rig.Host.ReadStatus(TimeSpan.Zero);
        var hello = OrganizedCrime.Core.Multiplayer.OcHelloCodec.Encode(status.Build, status.ManifestHash, 1);
        rig.Host.Hello(8, 108, hello, TimeSpan.FromSeconds(1));
        Assert.Contains(108L, OcPeerObserverHold.MatchMembers);
        rig.Host.InvalidateHostManifest();
        Assert.DoesNotContain(108L, OcPeerObserverHold.MatchMembers);
        Assert.Equal(1, guest.Kicks);
    }

    [Fact]
    public void Oc185_replaced_connection_revokes_the_old_native_membership()
    {
        using var rig = new Rig(false, true);
        rig.PublishLocal();
        var old = rig.Connection(8, 108);
        rig.Server.Authenticate(old);
        rig.Host.SetHostManifestFinal(TimeSpan.Zero);
        var status = rig.Host.ReadStatus(TimeSpan.Zero);
        rig.Host.Hello(8, 108, OrganizedCrime.Core.Multiplayer.OcHelloCodec.Encode(status.Build, status.ManifestHash, 1), TimeSpan.FromSeconds(1));
        Assert.Contains(108L, OcPeerObserverHold.MatchMembers);
        rig.Server.Authenticate(rig.Connection(8, 208));
        Assert.DoesNotContain(108L, OcPeerObserverHold.MatchMembers);
        Assert.DoesNotContain(208L, OcPeerObserverHold.MatchMembers);
    }

    [Fact]
    public void Oc185_local_joins_native_match_and_disconnect_revokes_it()
    {
        using var rig = new Rig(true, true);
        rig.Server.Authenticate(rig.Local);
        Assert.Contains(104L, OcPeerObserverHold.MatchMembers);
        rig.Server.OnRemoteConnectionState!.Invoke(rig.Local, new Il2CppFishNet.Transporting.RemoteConnectionStateArgs
        { ConnectionState = Il2CppFishNet.Transporting.RemoteConnectionState.Stopped });
        Assert.DoesNotContain(104L, OcPeerObserverHold.MatchMembers);
    }

    [Fact]
    public void Oc185_yak_local_evidence_survives_failed_IsLocalClient_read()
    {
        using var rig = new Rig(true, false);
        rig.Local.ReadLocal = () => throw new InvalidOperationException("local flag unavailable");
        Assert.True(new PreAuthenticationObservation().ConditionMet(rig.Local, false, out _));
        rig.Server.Authenticate(rig.Local);
        Assert.Empty(rig.Host.ReadStatus(TimeSpan.Zero).Peers);
        Assert.Null(rig.Session.Pump);
        Assert.Equal(0, rig.Local.Kicks);
    }

    [Fact]
    public void Oc185_published_local_identity_survives_failed_transport_read()
    {
        using var rig = new Rig(false, false);
        rig.Local.ReadLocal = () => false;
        rig.Transport.LocalTransport = _ => throw new InvalidOperationException("transport unavailable");
        rig.PublishLocal();
        Assert.True(new PreAuthenticationObservation().ConditionMet(rig.Local, false, out _));
        rig.Server.Authenticate(rig.Local);
        Assert.Empty(rig.Host.ReadStatus(TimeSpan.Zero).Peers);
        Assert.Null(rig.Session.Pump);
        Assert.Equal(0, rig.Local.Kicks);
    }

    [Fact]
    public void Oc185_hold_disable_keeps_local_rebuild_obligation_until_identity_resolves()
    {
        using var rig = new Rig(false, true);
        Assert.False(new PreAuthenticationObservation().ConditionMet(rig.Local, false, out _));
        OcPeerHoldStartup.Admission.DisableHold();
        rig.PublishLocal();
        rig.Server.Authenticate(rig.Local);
        Assert.Contains(rig.Local, rig.Server.Objects.Rebuilt);
        Assert.Empty(rig.Host.ReadStatus(TimeSpan.Zero).Peers);
        Assert.Equal(0, rig.Local.Kicks);
    }

    [Fact]
    public void Oc185_unknown_disconnect_clears_pump_and_reused_id_does_not_inherit_hold()
    {
        using var rig = new Rig(false, true);
        var old = rig.Connection(8, 108);
        Assert.False(new PreAuthenticationObservation().ConditionMet(old, false, out _));
        rig.Server.Authenticate(old);
        rig.Server.OnRemoteConnectionState!.Invoke(old, new Il2CppFishNet.Transporting.RemoteConnectionStateArgs
        { ConnectionState = Il2CppFishNet.Transporting.RemoteConnectionState.Stopped });
        Assert.Null(rig.Session.Pump);
        Assert.False(OcPeerHoldStartup.Admission.WasUnclassifiedHeld(108));
        rig.PublishLocal();
        var guest = rig.Connection(8, 208);
        rig.Server.Authenticate(guest);
        Assert.Single(rig.Host.ReadStatus(TimeSpan.Zero).Peers);
        Assert.DoesNotContain(old, rig.Server.Objects.Rebuilt);
        Assert.Equal(0, old.Kicks);
    }

    [Fact]
    public void Oc185_native_classification_failure_stays_unclassified_until_positive_local_signal()
    {
        using var rig = new Rig(false, false);
        rig.Transport.LocalTransport = _ => throw new InvalidOperationException("transport not ready");
        rig.Server.Authenticate(rig.Local);
        rig.Pump();
        rig.Pump();
        Assert.NotNull(rig.Session.Pump);
        Assert.Empty(rig.Host.ReadStatus(TimeSpan.Zero).Peers);
        Assert.Equal(0, rig.Local.Kicks);
        rig.PublishLocal();
        rig.Pump();
        Assert.Null(rig.Session.Pump);
        Assert.Equal(0, rig.Local.Kicks);
    }

    [Fact]
    public void Oc185_unpublished_client_identity_cannot_make_another_id_remote()
    {
        using var rig = new Rig(false, false);
        rig.Client.Connection = new NetworkConnection { ClientId = 99, Authenticated = false };
        rig.Server.Authenticate(rig.Local);
        Assert.Empty(rig.Host.ReadStatus(TimeSpan.Zero).Peers);
        Assert.Equal(0, rig.Local.Kicks);
        rig.Local.ReadLocal = () => false; // Use the published ID even if this flag lags.
        rig.PublishLocal();
        rig.Pump();
        Assert.Empty(rig.Host.ReadStatus(TimeSpan.Zero).Peers);
        Assert.Equal(0, rig.Local.Kicks);
        Assert.Null(rig.Session.Pump);
    }

    [Fact]
    public void Oc185_stop_clears_deferred_connections_and_held_visibility()
    {
        using var rig = new Rig(false, true);
        Assert.False(new PreAuthenticationObservation().ConditionMet(rig.Local, false, out _));
        rig.Server.Authenticate(rig.Local);
        rig.Session.Stop();
        Assert.Null(rig.Session.Pump);
        Assert.Empty(rig.Host.ReadStatus(TimeSpan.Zero).Peers);
        Assert.False(OcPeerHoldStartup.Admission.WasUnclassifiedHeld(104));
        rig.PublishLocal();
        rig.Session.Start();
        Assert.Equal(0, rig.Local.Kicks);
        Assert.Empty(rig.Server.Objects.Rebuilt);
    }

    [Fact]
    public void Oc185_condition_held_before_authentication_rebuilds_when_identity_is_already_local_at_auth()
    {
        using var rig = new Rig(false, true);
        Assert.False(new PreAuthenticationObservation().ConditionMet(rig.Local, false, out _));
        rig.PublishLocal();
        rig.Server.Authenticate(rig.Local);
        Assert.Contains(rig.Local, rig.Server.Objects.Rebuilt);
        Assert.Empty(rig.Host.ReadStatus(TimeSpan.Zero).Peers);
    }

    [Fact]
    public void Oc185_successful_real_startup_emits_pass_receipt()
    {
        var savedDiagnostic = OrganizedCrimeLog.DiagnosticSink;
        var savedFlush = OrganizedCrimeLog.FlushWarningSummaries;
        var savedResponse = OrganizedCrimeLog.CommandResponse;
        OcPeerObserverHold.Probe.Value = () => true;
        var mod = new OrganizedCrimeMod();
        try
        {
            mod.OnInitializeMelon();
            Assert.Contains(mod.LoggerInstance.Information, line => line.Contains("OC peer hold available (self-test passed at startup)."));
        }
        finally
        {
            mod.OnDeinitializeMelon();
            OcPeerObserverHold.Probe.Value = null;
            OrganizedCrimeLog.DiagnosticSink = savedDiagnostic;
            OrganizedCrimeLog.FlushWarningSummaries = savedFlush;
            OrganizedCrimeLog.CommandResponse = savedResponse;
        }
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void Oc185_host_authenticates_before_local_identity_without_admission_or_kick(bool yak, bool hold)
    {
        using var rig = new Rig(yak, hold);
        Assert.False(rig.Local.IsLocalClient);
        rig.Server.Authenticate(rig.Local);
        Assert.Empty(rig.Host.ReadStatus(TimeSpan.Zero).Peers);
        Assert.Equal(0, rig.Local.Kicks);
        if (!yak) Assert.NotNull(rig.Session.Pump);
        rig.Host.Tick(TimeSpan.FromDays(1)); // Unclassified has no admission deadline.
        Assert.Equal(0, rig.Local.Kicks);
        rig.PublishLocal();
        rig.Pump();
        Assert.Empty(rig.Host.ReadStatus(TimeSpan.Zero).Peers);
        Assert.Equal(0, rig.Local.Kicks);
        Assert.Null(rig.Session.Pump);
        Assert.Equal(0, rig.Server.Registrations);
        if (!yak) Assert.Contains(rig.Local, rig.Server.Objects.Rebuilt);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Oc185_listen_guest_waits_for_positive_identity_and_only_guest_enters_admission(bool hold)
    {
        using var rig = new Rig(false, hold);
        var guest = rig.Connection(8, 108);
        rig.Server.Authenticate(guest); // Deliberately guest first; order is not identity.
        rig.Server.Authenticate(rig.Local);
        Assert.Empty(rig.Host.ReadStatus(TimeSpan.Zero).Peers);
        rig.Host.Tick(TimeSpan.FromDays(1));
        Assert.Equal(0, guest.Kicks);
        Assert.Equal(0, rig.Local.Kicks);
        rig.PublishLocal();
        rig.Pump();
        var peer = Assert.Single(rig.Host.ReadStatus(TimeSpan.Zero).Peers);
        Assert.Equal(hold ? "Pending" : "Kicked", peer.State);
        Assert.Equal(hold ? 0 : 1, guest.Kicks);
        Assert.Equal(0, rig.Local.Kicks);
        if (hold) Assert.True(peer.SecondsLeft >= 30);
        Assert.Contains(rig.Local, rig.Server.Objects.Rebuilt);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Oc185_yak_observers_pass_before_local_identity_even_when_hold_failed(bool hold)
    {
        using var rig = new Rig(true, hold);
        var condition = new PreAuthenticationObservation();
        Assert.False(rig.Local.IsLocalClient);
        Assert.True(condition.ConditionMet(rig.Local, false, out var notProcessed));
        Assert.False(notProcessed);
    }

    [Fact]
    public void Oc185_network_unknown_is_held_without_admission_then_local_rebuilds()
    {
        using var rig = new Rig(false, true);
        var condition = new PreAuthenticationObservation();
        Assert.False(condition.ConditionMet(rig.Local, true, out _));
        rig.Server.Authenticate(rig.Local);
        rig.PublishLocal();
        rig.Pump();
        Assert.True(condition.ConditionMet(rig.Local, false, out _));
        Assert.Contains(rig.Local, rig.Server.Objects.Rebuilt);
        Assert.Empty(rig.Host.ReadStatus(TimeSpan.Zero).Peers);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Oc185_startup_reports_exact_probe_failure_on_one_line(bool throws)
    {
        OcPeerObserverHold.Probe.Value = () => throws ? throw new InvalidOperationException("native probe failed") : false;
        var warnings = new List<string>();
        try
        {
            OcPeerHoldStartup.Initialize(warnings.Add);
            var warning = Assert.Single(warnings);
            Assert.Contains(throws ? "InvalidOperationException: native probe failed" : "registerAndSelfTest returned false", warning);
            Assert.DoesNotContain("\n", warning);
            Assert.False(OcPeerHoldStartup.Admission.HoldAvailable);
        }
        finally { OcPeerObserverHold.Probe.Value = null; }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Oc185_real_startup_self_test_failure_still_allows_solo_load(bool throws)
    {
        var savedDiagnostic = OrganizedCrimeLog.DiagnosticSink;
        var savedFlush = OrganizedCrimeLog.FlushWarningSummaries;
        var savedResponse = OrganizedCrimeLog.CommandResponse;
        OcPeerObserverHold.Probe.Value = () => throws ? throw new InvalidOperationException("native probe failed") : false;
        var mod = new OrganizedCrimeMod();
        try
        {
            mod.OnInitializeMelon();
            Assert.False(OcPeerHoldStartup.Admission.HoldAvailable);
            using var rig = new Rig(true, false);
            rig.Server.Authenticate(rig.Local);
            rig.PublishLocal();
            rig.Pump();
            Assert.Equal(0, rig.Local.Kicks);
            Assert.Empty(rig.Host.ReadStatus(TimeSpan.Zero).Peers);
            Assert.True(new PreAuthenticationObservation().ConditionMet(rig.Local, false, out _));
            var warning = Assert.Single(mod.LoggerInstance.Warnings, w => w.Contains("peer hold unavailable"));
            Assert.Contains(throws ? "InvalidOperationException: native probe failed" : "registerAndSelfTest returned false", warning);
        }
        finally
        {
            mod.OnDeinitializeMelon();
            OcPeerObserverHold.Probe.Value = null;
            OrganizedCrimeLog.DiagnosticSink = savedDiagnostic;
            OrganizedCrimeLog.FlushWarningSummaries = savedFlush;
            OrganizedCrimeLog.CommandResponse = savedResponse;
        }
    }
}
