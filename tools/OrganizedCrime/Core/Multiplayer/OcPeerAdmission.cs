using OrganizedCrime.Model.Multiplayer;

namespace OrganizedCrime.Core.Multiplayer;

public enum OcPeerState
{
    Pending,
    Ready,
    Mismatch,
    TimedOut,
    Malformed
}

/// <summary>Effects to be performed by the host adapter, never by the pure service.</summary>
public abstract record OcPeerAction
{
    public sealed record Admit(int Id) : OcPeerAction;
    public sealed record Kick(int Id, string Reason) : OcPeerAction;
    public sealed record Notify(string Text) : OcPeerAction;
}

/// <summary>
/// Host-owned admission state keyed by the caller's live connection ID.
/// Calls must be serialized and now must be nonnegative, monotonic elapsed real
/// time from one clock, never game time or wall-clock time. No timers run here.
/// The adapter must deliver Disconnected before reusing an ID and must not route
/// queued messages from an old connection into its replacement.
/// Unknown IDs remain unready. Only the configured local connection bypasses hello.
/// </summary>
public sealed class OcPeerAdmission
{
    public static readonly TimeSpan AdmissionTimeout = TimeSpan.FromSeconds(30);

    private sealed class Peer
    {
        public TimeSpan ConnectedAt { get; }
        public OcPeerState State { get; set; } = OcPeerState.Pending;
        public Peer(TimeSpan connectedAt) => ConnectedAt = connectedAt;
    }

    private readonly int _localConnectionId;
    private readonly OcBuildFingerprint _hostFingerprint;
    private readonly byte[] _manifestHash;
    private readonly OcHelloCodec _codec;
    private readonly string _kickReason;
    private readonly string _notice;
    private readonly SortedDictionary<int, Peer> _peers = new();
    private TimeSpan _lastNow;

    public OcPeerAdmission(int localConnectionId, OcBuildFingerprint hostFingerprint,
        ReadOnlySpan<byte> manifestHash, string hostVersion, OcHelloCodec? codec = null)
    {
        ArgumentNullException.ThrowIfNull(hostVersion);
        if (string.IsNullOrWhiteSpace(hostVersion) || hostVersion.Any(c => c > 127))
            throw new ArgumentException("Host version must be nonempty ASCII.", nameof(hostVersion));
        if (manifestHash.Length != OcHelloCodec.ManifestHashSize)
            throw new ArgumentException("Manifest hash must contain 32 bytes.", nameof(manifestHash));

        _codec = codec ?? new OcHelloCodec();
        if (!_codec.IsKnownProtocol(hostFingerprint.ProtocolVersion))
            throw new ArgumentException("Host protocol must be known to the codec.", nameof(hostFingerprint));
        _localConnectionId = localConnectionId;
        _hostFingerprint = hostFingerprint;
        _manifestHash = manifestHash.ToArray();
        _kickReason = $"This host runs Organized Crime {hostVersion}. Install the same version to join.";
        _notice = $"A player was removed: they don't have matching Organized Crime {hostVersion}.";
    }

    /// <summary>Null means unknown and must be held by the adapter.</summary>
    public OcPeerState? GetState(int id) =>
        id == _localConnectionId ? OcPeerState.Ready :
        _peers.TryGetValue(id, out var peer) ? peer.State : null;

    public IReadOnlyList<OcPeerAction> Connected(int id, TimeSpan now)
    {
        ObserveTime(now);
        if (id != _localConnectionId && !_peers.ContainsKey(id))
            _peers.Add(id, new Peer(now));
        return Array.Empty<OcPeerAction>();
    }

    public IReadOnlyList<OcPeerAction> Hello(int id, ReadOnlySpan<byte> frame, TimeSpan now)
    {
        ObserveTime(now);
        if (id == _localConnectionId || !_peers.TryGetValue(id, out var peer) || IsTerminal(peer.State))
            return Array.Empty<OcPeerAction>();

        // The deadline wins even if Tick has not yet run in this update.
        if (peer.State == OcPeerState.Pending && now - peer.ConnectedAt >= AdmissionTimeout)
            return Refuse(id, peer, OcPeerState.TimedOut);
        if (!_codec.TryDecode(frame, out var hello))
            return Refuse(id, peer, OcPeerState.Malformed);

        var matches = hello.Fingerprint == _hostFingerprint &&
            hello.ManifestHash.SequenceEqual(_manifestHash);
        if (peer.State == OcPeerState.Ready)
        {
            // Retry counters may change; compatibility identity must not.
            return matches ? Array.Empty<OcPeerAction>() : Refuse(id, peer, OcPeerState.Malformed);
        }
        if (!matches)
            return Refuse(id, peer, OcPeerState.Mismatch);

        peer.State = OcPeerState.Ready;
        return new OcPeerAction[] { new OcPeerAction.Admit(id) };
    }

    public IReadOnlyList<OcPeerAction> Tick(TimeSpan now)
    {
        ObserveTime(now);
        var actions = new List<OcPeerAction>();
        foreach (var (id, peer) in _peers)
        {
            if (peer.State == OcPeerState.Pending && now - peer.ConnectedAt >= AdmissionTimeout)
                actions.AddRange(Refuse(id, peer, OcPeerState.TimedOut));
        }
        return actions;
    }

    public IReadOnlyList<OcPeerAction> Disconnected(int id)
    {
        _peers.Remove(id);
        return Array.Empty<OcPeerAction>();
    }

    private IReadOnlyList<OcPeerAction> Refuse(int id, Peer peer, OcPeerState state)
    {
        peer.State = state;
        return new OcPeerAction[]
        {
            new OcPeerAction.Kick(id, _kickReason),
            new OcPeerAction.Notify(_notice)
        };
    }

    private static bool IsTerminal(OcPeerState state) =>
        state is OcPeerState.Mismatch or OcPeerState.TimedOut or OcPeerState.Malformed;

    private void ObserveTime(TimeSpan now)
    {
        if (now < _lastNow)
            throw new ArgumentOutOfRangeException(nameof(now), "Time must be nonnegative and monotonic.");
        _lastNow = now;
    }
}
