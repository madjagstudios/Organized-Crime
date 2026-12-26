namespace OrganizedCrime.Runtime.Multiplayer;

/// <summary>Remote-only broadcast subscriptions and a nullable existing-fanout pump.</summary>
internal sealed class OcPeerSessionActivity
{
    private readonly Action _registerHost, _registerGuest, _unregisterHost, _unregisterGuest, _tick;
    internal bool HostRegistered { get; private set; }
    internal bool GuestRegistered { get; private set; }
    private TimeSpan? _identifyBy;
    // The solo host can receive the server authentication callback before
    // FishNet publishes its own client connection. Re-read the server list
    // once the local identity arrives. Never mark an unknown peer ready.
    internal bool AwaitLocalIdentity(bool authenticated, TimeSpan now)
    {
        if (authenticated) return false;
        _identifyBy ??= now + TimeSpan.FromSeconds(3);
        Pump = _tick;
        return true;
    }
    internal bool TakeIdentityCheck(bool authenticated, TimeSpan now)
    {
        if (_identifyBy is not { } by || !authenticated && now < by) return false;
        _identifyBy = null;
        return true;
    }
    internal Action? Pump { get; private set; }
    internal OcPeerSessionActivity(Action registerHost, Action registerGuest,
        Action unregisterHost, Action unregisterGuest, Action tick)
    { _registerHost = registerHost; _registerGuest = registerGuest; _unregisterHost = unregisterHost; _unregisterGuest = unregisterGuest; _tick = tick; }
    internal void RemoteAuthenticated()
    {
        if (HostRegistered) return;
        _registerHost(); HostRegistered = true;
    }
    internal void GuestStarted()
    {
        if (GuestRegistered) return;
        _registerGuest(); GuestRegistered = true;
    }
    internal void LastRemoteDisconnected()
    {
        if (!HostRegistered) return;
        HostRegistered = false;
        _unregisterHost();
    }
    internal void Refresh(bool hostHasPeers, bool guestPending) =>
        Pump = _identifyBy.HasValue || hostHasPeers || (GuestRegistered && guestPending) ? _tick : null;
    internal void Stop()
    {
        _identifyBy = null;
        Pump = null;
        try { LastRemoteDisconnected(); }
        finally
        {
            if (GuestRegistered) { GuestRegistered = false; _unregisterGuest(); }
        }
    }
}
