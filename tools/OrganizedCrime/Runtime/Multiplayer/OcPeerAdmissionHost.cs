using OrganizedCrime.Core.Multiplayer;

namespace OrganizedCrime.Runtime.Multiplayer;

/// <summary>
/// Which connections have been admitted, keyed by native connection token. Call
/// it from the host thread. Remove a token on disconnect, before it can be
/// reused, and reset when the session ends. A connection that is unknown or
/// pending isn't ready.
/// </summary>
public sealed class OcPeerAdmissionHost
{
    private readonly HashSet<long> _ready = new();
    public bool HoldAvailable { get; private set; }

    public void Initialize(Func<bool> registerAndSelfTest, Action<string> warn)
    {
        DisableHold();
        try
        {
            if (registerAndSelfTest())
            {
                HoldAvailable = true;
                return;
            }
        }
        catch (Exception) { }
        // Do not include native exception messages, which can carry peer IDs.
        try { warn("OC peer hold unavailable; remote admission disabled."); }
        catch (Exception) { }
    }

    public bool IsReady(long token) => HoldAvailable && token != 0 && _ready.Contains(token);
    public bool CanObserve(bool isLocal, long token) => OcPeerObserverPolicy.Allows(isLocal, IsReady(token));

    public bool Ready(long token, Action rebuild)
    {
        if (!HoldAvailable || token == 0) return false;
        if (!_ready.Add(token)) return true;
        try
        {
            // Publish Ready before rebuild so native evaluation sees it.
            rebuild();
            return true;
        }
        catch (Exception)
        {
            _ready.Remove(token);
            throw;
        }
    }

    public void Disconnected(long token) => _ready.Remove(token);
    public void Reset() => _ready.Clear();
    public void DisableHold()
    {
        HoldAvailable = false;
        Reset();
    }
}
