using OrganizedCrime.Core.Multiplayer;
using OrganizedCrime.Model.Multiplayer;

namespace OrganizedCrime.Runtime.Multiplayer;

internal sealed record OcGuestAdmissionStatus(ushort Sends, string State, OcRejectReason? Reason);

/// <summary>Guest retry clock. Without a Ready wire reply, three sends are the bound.</summary>
public sealed class OcPeerAdmissionClient
{
    private readonly OcBuildFingerprint _build;
    private readonly Func<byte[]> _hash;
    private readonly Action<byte[]> _send;
    private readonly Action<string> _banner;
    private readonly Action _stop;
    private readonly Action<string> _log;
    private ushort _sends;
    private TimeSpan _next;
    private bool _done;
    private string? _missing;
    private string _state = "WaitingForAuthentication";
    private OcRejectReason? _reason;
    internal OcGuestAdmissionStatus ReadStatus() => new(_sends, _state, _reason);
    public bool Finished => _done || _sends == 3 || _state == "WorldReady";
    internal bool AwaitingWorld => !_done && _sends > 0;
    internal void WorldReady()
    {
        if (AwaitingWorld) _state = "WorldReady";
    }

    public OcPeerAdmissionClient(OcBuildFingerprint build, Func<byte[]> hash,
        Action<byte[]> send, Action<string> banner, Action stop, Action<string> log)
    { _build = build; _hash = hash; _send = send; _banner = banner; _stop = stop; _log = log; }

    public void Tick(TimeSpan now, bool authenticated, bool warehouse, bool officer, bool checkpoint, bool manifestFinal = false)
    {
        if (Finished || !authenticated) return;
        if (!manifestFinal && (!warehouse || !officer || !checkpoint))
        {
            _state = "WaitingForPrefabs";
            var missing = string.Join(", ", new[] { warehouse ? null : "warehouse", officer ? null : "officer (no usable scene source)", checkpoint ? null : "checkpoint (no usable scene source)" }.Where(s => s is not null));
            if (_missing != missing) { _missing = missing; _log("OC hello withheld: unregistered " + missing + "; waiting for local prefab preparation to finish."); }
            return;
        }
        if (_sends != 0 && now < _next) return;
        _sends++;
        _next = now + TimeSpan.FromSeconds(10);
        _state = _sends == 3 ? "HelloSendsExhausted" : "HelloSent";
        _send(OcHelloCodec.Encode(_build, _hash(), _sends));
    }

    // Keep handling refusals even after the first host snapshot.
    public void Reject(string hostVersion, OcRejectReason reason)
    {
        if (_done) return;
        _done = true;
        _state = "Rejected";
        _reason = reason;
        var text = reason switch
        {
            OcRejectReason.Timeout => $"This host runs Organized Crime {hostVersion}. The join handshake timed out. Install the same version to join.",
            OcRejectReason.HoldUnavailable => $"This host runs Organized Crime {hostVersion}. Joining is unavailable because its OC hold is unavailable.",
            _ => $"This host runs Organized Crime {hostVersion}. Build or prefab manifest mismatch (including missing families). Install the same version and use matching scene sources to join."
        };
        // A joining client may not have an in-game HUD yet.
        try { _log(text); } catch { }
        try { _banner(text); } finally { _stop(); }
    }
    // Stop callbacks may run synchronously inside Reject. Keep the last notice readable.
    public void Disconnected() { _done = true; if (_reason is null) _state = "Disconnected"; }
    public void Reset() { _sends = 0; _next = default; _done = false; _missing = null; _state = "WaitingForAuthentication"; _reason = null; }
}
