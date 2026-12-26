using OrganizedCrime.Core.Multiplayer;
using OrganizedCrime.Model.Multiplayer;

namespace OrganizedCrime.Runtime.Multiplayer;

internal sealed record OcRemoteAdmissionStatus(string Alias, string State, string Reason,
    double? SecondsLeft, (int Observed, int Spawned)? Observers);
internal sealed record OcHostAdmissionStatus(OcBuildFingerprint Build, byte[] ManifestHash,
    bool ManifestFinal, bool HoldAvailable, IReadOnlyList<OcRemoteAdmissionStatus> Peers);

public enum OcRejectReason : byte { Mismatch = 1, Malformed = 2, Timeout = 3, HoldUnavailable = 4 }

public interface IOcPeerHostTransport
{
    void SendReject(long token, string version, OcRejectReason reason);
    void Disconnect(long token);
    void DisconnectAfterNotice(long token) => Disconnect(token);
    void RebuildObservers(long token);
    (int Observed, int Spawned) CountObservers(long token);
    void Notify(string text);
    void Log(string text);
}

/// <summary>Serialized host-thread effects; no native objects or timers are retained here.</summary>
public sealed class OcPeerHostHandshake
{
    private sealed class Peer
    {
        public long Token;
        public TimeSpan ConnectedAt;
        public string Alias = "";
        public bool Kicked;
        public OcRejectReason? RejectReason;
        public (int Observed, int Spawned)? Observers;
        public OcPeerAdmission Admission = null!;
        public bool HelloSeen;
        public byte[]? BufferedHello;
    }
    private readonly Dictionary<int, Peer> _peers = new();
    private readonly List<OcRemoteAdmissionStatus> _departed = new();
    private readonly OcPeerAdmissionHost _hold;
    private readonly IOcPeerHostTransport _wire;
    private readonly OcBuildFingerprint _build;
    private readonly Func<byte[]> _hash;
    private readonly string _version;
    private readonly bool _initialManifestFinal;
    private byte[]? _finalHash;
    private bool _manifestInvalid;
    private TimeSpan _finalAt;
    public bool HostManifestFinal { get; private set; }
    private int _alias;
    private bool _holdNotice;
    public bool HasPeers => _peers.Values.Any(p => !p.Kicked);

    public OcPeerHostHandshake(OcPeerAdmissionHost hold, IOcPeerHostTransport wire,
        OcBuildFingerprint build, Func<byte[]> hash, string version, bool hostManifestFinal = true)
    { _hold = hold; _wire = wire; _build = build; _hash = hash; _version = version; _initialManifestFinal = hostManifestFinal; HostManifestFinal = hostManifestFinal; }

    internal OcHostAdmissionStatus ReadStatus(TimeSpan now) => new(_build,
        (_finalHash ?? _hash()).ToArray(), HostManifestFinal, _hold.HoldAvailable,
        _departed.Concat(_peers.Select(pair => ReadPeer(pair.Key, pair.Value, now))).ToArray());

    private OcRemoteAdmissionStatus ReadPeer(int id, Peer peer, TimeSpan now)
    {
        var state = peer.Admission.GetState(id);
        var pending = !peer.Kicked && state == OcPeerState.Pending;
        var start = peer.ConnectedAt > _finalAt ? peer.ConnectedAt : _finalAt;
        return new(peer.Alias, peer.Kicked ? "Kicked" : state?.ToString() ?? "UNKNOWN",
            peer.RejectReason?.ToString() ?? (pending
                ? HostManifestFinal ? "AwaitingHello" : "AwaitingHostManifest" : "Matched"),
            pending ? HostManifestFinal ? Math.Max(0, (start + OcPeerAdmission.AdmissionTimeout - now).TotalSeconds) : null : 0,
            peer.Observers);
    }

    public void Connected(int id, long token, TimeSpan now)
    {
        if (token == 0) return;
        if (_peers.TryGetValue(id, out var old))
        {
            if (old.Token == token) return;
            Disconnected(id, old.Token);
        }
        var peer = new Peer { Token = token, ConnectedAt = now, Alias = "guest-" + ++_alias };
        peer.Admission = CreateAdmission(id, now);
        _peers.Add(id, peer);
        if (!_hold.HoldAvailable) Refuse(peer, OcRejectReason.HoldUnavailable);
        else if (_manifestInvalid) Refuse(peer, OcRejectReason.Mismatch);
    }

    public void Hello(int id, long token, byte[] frame, TimeSpan now)
    {
        if (!_peers.TryGetValue(id, out var p) || p.Token != token || p.Kicked) return;
        if (!_hold.HoldAvailable) { Refuse(p, OcRejectReason.HoldUnavailable); return; }
        if (!HostManifestFinal)
        {
            // One bounded owned frame per live token. Oversize is retained as malformed.
            p.BufferedHello = frame.Length <= OcHelloCodec.FrameSize ? frame.ToArray() : Array.Empty<byte>();
            return;
        }
        if (!p.HelloSeen)
        {
            // Explicit finality pins one manifest and the later connection/final deadline.
            // Already-final callers retain their original connection deadline.
            p.Admission = CreateAdmission(id, p.ConnectedAt);
            p.HelloSeen = true;
        }
        Execute(p, p.Admission.Hello(id, frame, now));
    }

    private OcPeerAdmission CreateAdmission(int id, TimeSpan connectedAt)
    {
        var admission = new OcPeerAdmission(-1, _build, _finalHash ?? _hash(), _version);
        admission.Connected(id, connectedAt > _finalAt ? connectedAt : _finalAt);
        return admission;
    }

    public void InvalidateHostManifest()
    {
        if (_manifestInvalid) return;
        _manifestInvalid = true;
        _hold.Reset();
        foreach (var peer in _peers.Values.ToArray()) Refuse(peer, OcRejectReason.Mismatch);
        Safe(() => _wire.Log("OC final prefab manifest changed; remote admission disabled until the next load."));
    }

    public void SetHostManifestFinal(TimeSpan now)
    {
        if (HostManifestFinal) return;
        _finalHash = _hash().ToArray();
        _finalAt = now;
        HostManifestFinal = true;
        foreach (var (id, p) in _peers.ToArray())
        {
            if (p.Kicked) continue;
            p.Admission = CreateAdmission(id, p.ConnectedAt);
            var buffered = p.BufferedHello;
            p.BufferedHello = null;
            if (buffered is not null) Hello(id, p.Token, buffered, now);
        }
    }

    public void Tick(TimeSpan now)
    {
        // Disconnect can synchronously invoke callbacks which remove peers.
        foreach (var (id, p) in _peers.ToArray())
        {
            if (p.Kicked) continue;
            if (!_hold.HoldAvailable) { Refuse(p, OcRejectReason.HoldUnavailable); continue; }
            if (HostManifestFinal) Execute(p, p.Admission.Tick(now));
        }
    }

    private void Execute(Peer p, IReadOnlyList<OcPeerAction> actions)
    {
        foreach (var action in actions)
        {
            if (action is OcPeerAction.Admit)
            {
                try
                {
                    if (!_hold.Ready(p.Token, () => _wire.RebuildObservers(p.Token)))
                    { Refuse(p, OcRejectReason.HoldUnavailable); continue; }
                }
                catch { _hold.DisableHold(); Refuse(p, OcRejectReason.HoldUnavailable); continue; }
                // Diagnostics cannot disable the hold or undo successful admission.
                try
                {
                    var counts = _wire.CountObservers(p.Token);
                    p.Observers = counts;
                    Safe(() => _wire.Log($"admitted guest {p.Alias}: observes {counts.Observed}/{counts.Spawned} OC objects"));
                }
                catch { Safe(() => _wire.Log($"admitted guest {p.Alias}: observer diagnostic unavailable")); }
            }
            else if (action is OcPeerAction.Kick kick)
            {
                var reason = p.Admission!.GetState(kick.Id) switch
                {
                    OcPeerState.TimedOut => OcRejectReason.Timeout,
                    OcPeerState.Malformed => OcRejectReason.Malformed,
                    _ => OcRejectReason.Mismatch
                };
                Refuse(p, reason);
            }
            // Refuse owns the notification, including timeout/hold-specific wording.
        }
    }

    private void Refuse(Peer p, OcRejectReason reason)
    {
        if (p.Kicked) return;
        p.Kicked = true;
        p.RejectReason = reason;
        // A first, well-formed but incompatible hello has a reader for the
        // version notice. Never defer revocation, timeouts, lost hold or a
        // previously admitted peer. A send failure also closes immediately.
        bool canFlush = reason == OcRejectReason.Mismatch && p.HelloSeen &&
            !_manifestInvalid && !_hold.IsReady(p.Token);
        _hold.Disconnected(p.Token);
        bool queued = false;
        try
        {
            _wire.SendReject(p.Token, _version, reason);
            if (canFlush)
            {
                _wire.DisconnectAfterNotice(p.Token);
                queued = true;
            }
        }
        catch { }
        if (!queued) Safe(() => _wire.Disconnect(p.Token));
        if (reason == OcRejectReason.HoldUnavailable)
        {
            if (_holdNotice) return;
            _holdNotice = true;
            Safe(() => _wire.Log("OC remote admission refused: hold unavailable."));
            Safe(() => _wire.Notify("Players cannot join: Organized Crime hold unavailable."));
        }
        else
        {
            if (reason == OcRejectReason.Mismatch)
                Safe(() => _wire.Log("OC peer build or prefab manifest mismatch: every family, source and behaviour must match the host final manifest (including omitted families)."));
            Safe(() => _wire.Notify(reason == OcRejectReason.Timeout
            ? $"A player was removed: Organized Crime {_version} handshake timed out."
            : $"A player was removed: they don't have matching Organized Crime {_version}."));
        }
    }

    public void Disconnected(int id, long token)
    {
        if (!_peers.TryGetValue(id, out var p) || p.Token != token) return;
        if (p.Kicked) _departed.Add(ReadPeer(id, p, TimeSpan.Zero));
        _hold.Disconnected(token); _peers.Remove(id);
    }
    public void Reset() { _hold.Reset(); _peers.Clear(); _departed.Clear(); _holdNotice = false; _alias = 0; HostManifestFinal = _initialManifestFinal; _finalHash = null; _manifestInvalid = false; _finalAt = default; }
    private static void Safe(Action action) { try { action(); } catch { } }
}
