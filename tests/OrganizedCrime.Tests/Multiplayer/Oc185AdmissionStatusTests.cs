using System.Globalization;
using OrganizedCrime.Core.Multiplayer;
using OrganizedCrime.Model.Multiplayer;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Multiplayer;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

public sealed class Oc185AdmissionStatusTests
{
    private static readonly OcBuildFingerprint Build = new(1, Guid.Parse("12345678-90ab-cdef-1234-567890abcdef"));
    private static readonly byte[] Hash = Enumerable.Range(0, 32).Select(i => (byte)i).ToArray();
    private static TimeSpan At(double seconds) => TimeSpan.FromSeconds(seconds);
    private sealed class Wire : IOcPeerHostTransport
    {
        public int Effects;
        public bool FailCount;
        public Action<long>? OnDisconnect;
        public void SendReject(long token, string version, OcRejectReason reason) => Effects++;
        public void Disconnect(long token) { Effects++; OnDisconnect?.Invoke(token); }
        public void RebuildObservers(long token) => Effects++;
        public (int Observed, int Spawned) CountObservers(long token)
        { Effects++; if (FailCount) throw new Exception("private ID"); return (2, 3); }
        public void Notify(string text) => Effects++;
        public void Log(string text) => Effects++;
    }
    private static (OcPeerHostHandshake Host, Wire Wire) Host(bool final = true, bool available = true)
    {
        var hold = new OcPeerAdmissionHost(); hold.Initialize(() => available, _ => { });
        var wire = new Wire();
        return (new OcPeerHostHandshake(hold, wire, Build, () => Hash, "2.1.0", final), wire);
    }
    private static string[] Lines(OcPeerHostHandshake host, double now = 5) =>
        MultiplayerQaStatus.FormatHostAdmission(host.ReadStatus(At(now)), new OcPrefabRegistry()).ToArray();
    private const string Header = "MP admission: role=ListenHost protocol=1 build=12345678 manifest=00010203 final=True families=none HoldAvailable=True.";

    [Fact]
    public void Oc185_status_host_without_guests_has_exact_short_identity_and_no_effects()
    {
        var (host, wire) = Host();
        Assert.Equal(new[] { Header, "MP admission remotes: none." }, Lines(host));
        Assert.Equal(0, wire.Effects);
    }

    [Fact]
    public void Oc185_status_pending_does_not_pump_even_past_deadline_and_is_culture_invariant()
    {
        var (host, wire) = Host(); host.Connected(987654321, 76561198000000000, At(0));
        var old = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
            Assert.Equal("MP admission guest-1: state=Pending reason=AwaitingHello secondsLeft=25.0 observes=UNKNOWN (last Admit).", Lines(host)[1]);
            Assert.Equal("MP admission guest-1: state=Pending reason=AwaitingHello secondsLeft=0.0 observes=UNKNOWN (last Admit).", Lines(host, 31)[1]);
        }
        finally { CultureInfo.CurrentCulture = old; }
        Assert.Equal(0, wire.Effects);
        Assert.DoesNotContain("987654321", string.Join(" ", Lines(host)));
        Assert.DoesNotContain("76561198000000000", string.Join(" ", Lines(host)));
        Assert.DoesNotContain(Build.BuildId.ToString("N"), string.Join(" ", Lines(host)));
        Assert.DoesNotContain(Convert.ToHexString(Hash), string.Join(" ", Lines(host)));
    }

    [Fact]
    public void Oc185_status_finality_starts_deadline_and_ready_uses_last_admit_count()
    {
        var (host, wire) = Host(false); host.Connected(7, 70, At(0));
        Assert.Equal(Header.Replace("final=True", "final=False"), Lines(host)[0]);
        Assert.Equal("MP admission guest-1: state=Pending reason=AwaitingHostManifest secondsLeft=WAITING_FOR_MANIFEST observes=UNKNOWN (last Admit).", Lines(host)[1]);
        host.SetHostManifestFinal(At(20));
        Assert.Equal("MP admission guest-1: state=Pending reason=AwaitingHello secondsLeft=25.0 observes=UNKNOWN (last Admit).", Lines(host, 25)[1]);
        host.Hello(7, 70, OcHelloCodec.Encode(Build, Hash, 1), At(26));
        var effects = wire.Effects; wire.FailCount = true;
        var snapshot = host.ReadStatus(At(27));
        Assert.Equal("MP admission guest-1: state=Ready reason=Matched secondsLeft=0.0 observes=2/3 (last Admit).", Lines(host, 27)[1]);
        Assert.Equal(Lines(host, 27), Lines(host, 90)); Assert.Equal(effects, wire.Effects);
        host.Disconnected(7, 70);
        Assert.Single(snapshot.Peers); Assert.Equal("MP admission remotes: none.", Lines(host, 90)[1]);
    }

    [Theory]
    [InlineData(OcRejectReason.Mismatch)]
    [InlineData(OcRejectReason.Malformed)]
    [InlineData(OcRejectReason.Timeout)]
    [InlineData(OcRejectReason.HoldUnavailable)]
    public void Oc185_status_kicked_is_retained_after_synchronous_disconnect_and_alias_not_reused(OcRejectReason reason)
    {
        var (host, wire) = Host(available: reason != OcRejectReason.HoldUnavailable);
        wire.OnDisconnect = token => host.Disconnected(7, token);
        host.Connected(7, 70, At(0));
        if (reason == OcRejectReason.Timeout) host.Tick(At(30));
        else if (reason != OcRejectReason.HoldUnavailable)
        {
            var frame = OcHelloCodec.Encode(Build, Hash, 1);
            if (reason == OcRejectReason.Malformed) frame = new byte[2]; else frame[OcHelloCodec.BuildIdOffset]++;
            host.Hello(7, 70, frame, At(1));
        }
        Assert.Equal($"MP admission guest-1: state=Kicked reason={reason} secondsLeft=0.0 observes=UNKNOWN (last Admit).", Lines(host, 31)[1]);
        var effects = wire.Effects; Lines(host, 32); Assert.Equal(effects, wire.Effects);
        host.Connected(8, 80, At(32));
        Assert.StartsWith("MP admission guest-2:", Lines(host, 33)[2]);
        host.Reset(); Assert.Equal("MP admission remotes: none.", Lines(host, 34)[1]);
    }

    [Fact]
    public void Oc185_status_failed_diagnostic_remains_ready_with_unknown_count()
    {
        var (host, wire) = Host(); wire.FailCount = true;
        host.Connected(7, 70, At(0)); host.Hello(7, 70, OcHelloCodec.Encode(Build, Hash, 1), At(1));
        Assert.Equal("MP admission guest-1: state=Ready reason=Matched secondsLeft=0.0 observes=UNKNOWN (last Admit).", Lines(host)[1]);
    }

    [Fact]
    public void Oc185_status_families_use_registered_ledger_in_collection_order()
    {
        var registry = new OcPrefabRegistry();
        registry.RegisterWarehouse(new Oc185PrefabRegistrationTests.FakeRegistration());
        var (host, _) = Host();
        Assert.Equal(Header.Replace("families=none", "families=Warehouse(65000)"), MultiplayerQaStatus.FormatHostAdmission(host.ReadStatus(At(5)), registry)[0]);
    }

    [Fact]
    public void Only_a_current_guest_hello_can_be_acknowledged_and_a_later_refusal_still_wins()
    {
        int sends = 0, stops = 0;
        var guest = new OcPeerAdmissionClient(Build, () => Hash, _ => sends++, _ => { }, () => stops++, _ => { });
        guest.WorldReady();
        Assert.False(guest.Finished);
        guest.Tick(At(0), true, true, true, true);
        guest.WorldReady();
        guest.Tick(At(20), true, true, true, true);
        Assert.Equal(1, sends);
        Assert.Equal("WorldReady", guest.ReadStatus().State);
        guest.Reject("3.1.0", OcRejectReason.HoldUnavailable);
        guest.WorldReady();
        Assert.Equal("Rejected", guest.ReadStatus().State);
        Assert.Equal(1, stops);
        guest.Disconnected();
        guest.Reset();
        guest.Tick(At(21), true, true, true, true);
        Assert.Equal(2, sends);
        Assert.False(guest.Finished);
    }

    private sealed class Registration : IOcPrefabRegistration
    {
        public int Count { get; private set; }
        public ushort PrefabId => 0;
        public ushort CollectionId { get; init; }
        public void Add() => Count++;
        public bool Resolves(bool asServer, ushort prefabId) => true;
        public IReadOnlyList<string> ReadBehaviourSignature() => new[] { "Behaviour" };
    }

    [Fact]
    public void Oc185_status_all_families_and_mixed_remote_states_have_exact_lines()
    {
        var registry = new OcPrefabRegistry();
        registry.RegisterCheckpoint(id => new Registration { CollectionId = id }, true, "source");
        registry.RegisterWarehouse(new Registration { CollectionId = 65000 });
        registry.RegisterOfficer(id => new Registration { CollectionId = id }, true, "source");
        var (host, _) = Host();
        host.Connected(7, 70, At(0)); host.Connected(8, 80, At(0)); host.Connected(9, 90, At(0));
        host.Hello(8, 80, OcHelloCodec.Encode(Build, Hash, 1), At(1));
        host.Hello(9, 90, new byte[2], At(1));
        Assert.Equal(new[]
        {
            Header.Replace("families=none", "families=Warehouse(65000),Officer(65001),Checkpoint(65002)"),
            "MP admission guest-1: state=Pending reason=AwaitingHello secondsLeft=25.0 observes=UNKNOWN (last Admit).",
            "MP admission guest-2: state=Ready reason=Matched secondsLeft=0.0 observes=2/3 (last Admit).",
            "MP admission guest-3: state=Kicked reason=Malformed secondsLeft=0.0 observes=UNKNOWN (last Admit)."
        }, MultiplayerQaStatus.FormatHostAdmission(host.ReadStatus(At(5)), registry));
    }

    [Fact]
    public void Oc185_native_session_status_wiring_does_not_drive_lifecycle_and_retains_rejection()
    {
        var source = CompositionAssertions.ReadProductionSource("tools", "OrganizedCrime", "Runtime", "Multiplayer", "OcPeerNetworkSession.cs");
        var read = CompositionAssertions.Slice(source, "public IReadOnlyList<string> ReadAdmission()", "internal OcPeerNetworkSession(");
        Assert.Contains("_host.ReadStatus(_clock.Elapsed)", read);
        Assert.Contains("_guest.ReadStatus()", read);
        foreach (var effect in new[] { "Tick(", "Pump", "CountObservers(", "RebuildObservers(", ".Ready(", ".Stop(", ".Start(" })
            Assert.DoesNotContain(effect, read);
        var stop = CompositionAssertions.Slice(source, "public void Stop()", "private static void SafeCleanup(");
        Assert.Contains("_guest.Disconnected()", stop); Assert.DoesNotContain("_guest.Reset()", stop);
        Assert.Contains("if (!_activity.GuestRegistered) _guest.Reset();", source);
    }

    [Fact]
    public void Oc185_status_guest_reports_preparation_sends_exhaustion_and_reset_without_effects()
    {
        var effects = 0; var registry = new OcPrefabRegistry();
        var guest = new OcPeerAdmissionClient(Build, () => Hash, _ => effects++, _ => effects++, () => effects++, _ => effects++);
        string Line() => MultiplayerQaStatus.FormatGuestAdmission("Client", guest.ReadStatus(), registry);
        Assert.Equal("MP admission: role=Client families=none helloSends=0/3 state=WaitingForAuthentication reason=none.", Line());
        guest.Tick(At(0), true, false, false, false);
        Assert.Equal("MP admission: role=Client families=none helloSends=0/3 state=WaitingForPrefabs reason=none.", Line());
        registry.RegisterWarehouse(new Oc185PrefabRegistrationTests.FakeRegistration());
        guest.Tick(At(1), true, true, false, false, manifestFinal: true);
        Assert.Equal("MP admission: role=Client families=Warehouse(65000) helloSends=1/3 state=HelloSent reason=none.", Line());
        guest.Tick(At(11), true, true, false, false, manifestFinal: true);
        guest.Tick(At(21), true, true, false, false, manifestFinal: true);
        var before = effects;
        Assert.Equal("MP admission: role=Client families=Warehouse(65000) helloSends=3/3 state=HelloSendsExhausted reason=none.", Line());
        Assert.Equal(before, effects);
        guest.Reset();
        Assert.Equal("MP admission: role=Client families=Warehouse(65000) helloSends=0/3 state=WaitingForAuthentication reason=none.", Line());
    }

    [Theory]
    [InlineData(OcRejectReason.Mismatch)]
    [InlineData(OcRejectReason.Malformed)]
    [InlineData(OcRejectReason.Timeout)]
    [InlineData(OcRejectReason.HoldUnavailable)]
    public void Oc185_status_guest_retains_reject_after_stop(OcRejectReason reason)
    {
        OcPeerAdmissionClient? guest = null;
        guest = new OcPeerAdmissionClient(Build, () => Hash, _ => { }, _ => { }, () => guest!.Disconnected(), _ => { });
        guest.Reject("2.1.0", reason);
        Assert.Equal($"MP admission: role=OfflineOrStarting families=none helloSends=0/3 state=Rejected reason={reason}.",
            MultiplayerQaStatus.FormatGuestAdmission("OfflineOrStarting", guest.ReadStatus(), new OcPrefabRegistry()));
    }
}
