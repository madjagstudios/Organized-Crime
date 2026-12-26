namespace OrganizedCrime.Runtime.Multiplayer;

/// <summary>Remote-only broadcast subscriptions and a nullable existing-fanout pump.</summary>
internal sealed class OcPeerSessionActivity
{
    private readonly Action _registerHost, _registerGuest, _unregisterHost, _unregisterGuest, _tick;
    internal bool HostRegistered { get; private set; }
    internal bool GuestRegistered { get; private set; }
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
        Pump = hostHasPeers || (GuestRegistered && guestPending) ? _tick : null;
    internal void Stop()
    {
        Pump = null;
        try { LastRemoteDisconnected(); }
        finally
        {
            if (GuestRegistered) { GuestRegistered = false; _unregisterGuest(); }
        }
    }
}
