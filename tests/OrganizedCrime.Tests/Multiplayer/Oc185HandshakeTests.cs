using OrganizedCrime.Core.Multiplayer;
using OrganizedCrime.Model.Multiplayer;
using OrganizedCrime.Runtime.Multiplayer;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

public sealed class Oc185HandshakeTests
{
    private static readonly OcBuildFingerprint Build = new(1, Guid.Parse("00000000-0000-0000-0000-000000000001"));
    private static readonly byte[] Hash = new byte[32];
    private static byte[] Hello(ushort count = 1) => OcHelloCodec.Encode(Build, Hash, count);
    private static TimeSpan At(double seconds) => TimeSpan.FromSeconds(seconds);

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t\r\n")]
    public void Oc185_empty_host_version_is_rejected(string version) =>
        Assert.Throws<ArgumentException>(() => new OcPeerAdmission(-1, Build, Hash, version));

    private sealed class Wire : IOcPeerHostTransport
    {
        public readonly List<string> Calls = new();
        public bool FailSend;
        public bool FailCount;
        public Action? OnRebuild;
        public Action<long>? OnDisconnect;
        public void SendReject(long token, string version, OcRejectReason reason)
        { Calls.Add($"reject:{token}:{reason}"); if (FailSend) throw new InvalidOperationException(); }
        public void Disconnect(long token) { Calls.Add($"disconnect:{token}"); OnDisconnect?.Invoke(token); }
        public void RebuildObservers(long token) { OnRebuild?.Invoke(); Calls.Add($"rebuild:{token}"); }
        public (int Observed, int Spawned) CountObservers(long token) => FailCount ? throw new InvalidOperationException() : (2, 3);
        public void Notify(string text) => Calls.Add("banner:" + text);
        public void Log(string text) => Calls.Add("log:" + text);
    }
    private static (OcPeerHostHandshake Host, Wire Wire, OcPeerAdmissionHost Hold) Host(bool available = true)
    {
        var hold = new OcPeerAdmissionHost();
        hold.Initialize(() => available, _ => { });
        var wire = new Wire();
        return (new OcPeerHostHandshake(hold, wire, Build, () => Hash, "2.1.0"), wire, hold);
    }

    [Fact]
    public void Oc185_match_marks_ready_before_one_rebuild_and_counts_observers()
    {
        var (h, w, hold) = Host();
        w.OnRebuild = () => Assert.True(hold.IsReady(70));
        h.Connected(7, 70, At(0)); h.Hello(7, 70, Hello(), At(1));
        h.Hello(7, 70, Hello(2), At(11)); h.Tick(At(40));
        Assert.True(hold.IsReady(70));
        Assert.Single(w.Calls, c => c == "rebuild:70");
        Assert.Contains("log:admitted guest guest-1: observes 2/3 OC objects", w.Calls);
        Assert.DoesNotContain(w.Calls, c => c.StartsWith("reject:"));
    }

    [Fact]
    public void Oc185_throwing_observer_diagnostic_does_not_revoke_admission()
    {
        var (h, w, hold) = Host(); w.FailCount = true;
        h.Connected(7, 70, At(0)); h.Hello(7, 70, Hello(), At(1));
        h.Tick(At(40));
        Assert.True(hold.IsReady(70)); Assert.True(hold.HoldAvailable);
        Assert.Single(w.Calls, c => c == "rebuild:70");
        Assert.DoesNotContain(w.Calls, c => c.StartsWith("reject:") || c.StartsWith("disconnect:"));
        Assert.Contains("log:admitted guest guest-1: observer diagnostic unavailable", w.Calls);
    }

    [Theory]
    [InlineData("build", OcRejectReason.Mismatch)]
    [InlineData("manifest", OcRejectReason.Mismatch)]
    [InlineData("malformed", OcRejectReason.Malformed)]
    [InlineData("timeout", OcRejectReason.Timeout)]
    public void Oc185_reject_precedes_disconnect_exactly_once(string kind, OcRejectReason reason)
    {
        var (h, w, hold) = Host(); h.Connected(7, 70, At(0));
        var frame = Hello();
        if (kind == "build") frame[OcHelloCodec.BuildIdOffset]++;
        if (kind == "manifest") frame[OcHelloCodec.ManifestHashOffset]++;
        if (kind == "malformed") frame = new byte[3];
        if (kind == "timeout") { h.Tick(At(29.9)); Assert.Empty(w.Calls); h.Tick(At(30)); }
        else h.Hello(7, 70, frame, At(1));
        h.Tick(At(40)); h.Hello(7, 70, frame, At(41));
        Assert.Equal($"reject:70:{reason}", w.Calls[0]);
        Assert.Equal("disconnect:70", w.Calls[1]);
        Assert.Single(w.Calls, c => c.StartsWith("disconnect:"));
        Assert.False(hold.IsReady(70));
    }

    [Theory]
    [InlineData(29.9, true)]
    [InlineData(30, false)]
    public void Oc185_manifest_completion_does_not_extend_authentication_deadline(double seconds, bool admitted)
    {
        var hold = new OcPeerAdmissionHost(); hold.Initialize(() => true, _ => { });
        var w = new Wire(); var hash = Enumerable.Repeat((byte)1, 32).ToArray();
        var h = new OcPeerHostHandshake(hold, w, Build, () => hash, "2.1.0");
        h.Connected(7, 70, At(0)); h.Tick(At(10));
        hash = Hash; h.Hello(7, 70, Hello(), At(seconds));
        Assert.Equal(admitted, hold.IsReady(70));
        if (!admitted) Assert.Contains("reject:70:Timeout", w.Calls);
    }

    [Fact]
    public void Oc185_reconnect_rejects_old_token_and_requires_fresh_hello()
    {
        var (h, w, hold) = Host(); h.Connected(7, 70, At(0)); h.Hello(7, 70, Hello(), At(1));
        h.Disconnected(7, 70); h.Connected(7, 71, At(2)); h.Hello(7, 70, Hello(), At(3));
        Assert.False(hold.IsReady(70)); Assert.False(hold.IsReady(71));
        h.Hello(7, 71, Hello(), At(4)); Assert.True(hold.IsReady(71));
        Assert.Equal(2, w.Calls.Count(c => c.StartsWith("rebuild:")));
    }

    [Fact]
    public void Oc185_unavailable_hold_kicks_everyone_and_notifies_once()
    {
        var (h, w, _) = Host(false); h.Connected(7, 70, At(0)); h.Connected(8, 80, At(0));
        h.Tick(At(1)); h.Connected(7, 70, At(2));
        Assert.Equal(2, w.Calls.Count(c => c.EndsWith(":HoldUnavailable")));
        Assert.Equal(2, w.Calls.Count(c => c.StartsWith("disconnect:")));
        Assert.Single(w.Calls, c => c.StartsWith("banner:"));
        Assert.Single(w.Calls, c => c.StartsWith("log:"));
    }

    [Fact]
    public void Oc185_send_failure_still_disconnects_and_revokes_ready()
    {
        var (h, w, hold) = Host(); h.Connected(7, 70, At(0)); h.Hello(7, 70, Hello(), At(1));
        w.FailSend = true; h.Hello(7, 70, new byte[3], At(2));
        Assert.False(hold.IsReady(70)); Assert.Contains("disconnect:70", w.Calls);
    }

    [Fact]
    public void Oc185_client_three_sends_ten_seconds_apart_or_stops_on_kick()
    {
        var sent = new List<byte[]>(); var events = new List<string>();
        var c = new OcPeerAdmissionClient(Build, () => Hash, sent.Add, events.Add, () => events.Add("stop"), events.Add);
        c.Tick(At(0), true, true, true, true);
        c.Tick(At(9.9), true, true, true, true); Assert.Single(sent);
        c.Tick(At(10), true, true, true, true); c.Tick(At(20), true, true, true, true);
        c.Tick(At(30), true, true, true, true); Assert.Equal(3, sent.Count);
        c.Reset(); c.Tick(At(40), true, true, true, true);
        c.Reject("2.1.0", OcRejectReason.Mismatch);
        c.Tick(At(50), true, true, true, true); Assert.Equal(4, sent.Count);
        Assert.StartsWith("This host runs Organized Crime 2.1.0.", events[^2]); Assert.Equal("stop", events[^1]);
    }

    [Fact]
    public void Oc185_losing_hold_revokes_ready_and_refuses_all_live_peers_once()
    {
        var (h, w, hold) = Host();
        h.Connected(7, 70, At(0)); h.Connected(8, 80, At(0));
        h.Hello(7, 70, Hello(), At(1)); hold.DisableHold();
        // Native disconnect may synchronously run the connection-stopped callback.
        w.OnDisconnect = token => h.Disconnected(token == 70 ? 7 : 8, token);
        h.Tick(At(2)); h.Tick(At(3));
        Assert.False(hold.IsReady(70)); Assert.False(h.HasPeers);
        Assert.Equal(2, w.Calls.Count(c => c.StartsWith("disconnect:")));
        Assert.Single(w.Calls, c => c.StartsWith("banner:"));
    }

    [Fact]
    public void Oc185_rebuild_failure_refuses_without_ready_token()
    {
        var (h, w, hold) = Host(); w.OnRebuild = () => throw new InvalidOperationException();
        h.Connected(7, 70, At(0)); h.Hello(7, 70, Hello(), At(1));
        Assert.False(hold.IsReady(70)); Assert.False(hold.HoldAvailable);
        Assert.Contains("reject:70:HoldUnavailable", w.Calls);
        Assert.Single(w.Calls, c => c == "disconnect:70");
    }

    [Theory]
    [InlineData(OcRejectReason.Mismatch, "Build or prefab manifest mismatch")]
    [InlineData(OcRejectReason.Timeout, "timed out")]
    [InlineData(OcRejectReason.HoldUnavailable, "hold is unavailable")]
    public void Oc185_guest_reject_variants_stop_once(OcRejectReason reason, string phrase)
    {
        var events = new List<string>();
        var logs = new List<string>();
        var c = new OcPeerAdmissionClient(Build, () => Hash, _ => { }, events.Add, () => events.Add("stop"), logs.Add);
        c.Reject("3.1.0", reason); c.Reject("3.1.0", reason);
        Assert.Contains(phrase, events[0]); Assert.Equal("stop", events[1]); Assert.Equal(2, events.Count);
        Assert.Equal(events[0], Assert.Single(logs));
        Assert.Contains("Organized Crime 3.1.0", logs[0]);
    }

    [Theory]
    [InlineData(false, true, true, true)]
    [InlineData(true, false, true, true)]
    [InlineData(true, true, false, true)]
    [InlineData(true, true, true, false)]
    public void Oc185_client_never_sends_before_auth_and_all_families(bool auth, bool warehouse, bool officer, bool checkpoint)
    {
        var sent = new List<byte[]>(); var logs = new List<string>();
        var c = new OcPeerAdmissionClient(Build, () => Hash, sent.Add, _ => { }, () => { }, logs.Add);
        c.Tick(At(0), auth, warehouse, officer, checkpoint); c.Tick(At(30), auth, warehouse, officer, checkpoint);
        Assert.Empty(sent);
        if (auth) Assert.Contains(logs, s => s.Contains("hello withheld") && s.Contains("unregistered"));
    }
}
