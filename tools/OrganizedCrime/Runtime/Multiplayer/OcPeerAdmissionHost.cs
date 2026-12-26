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
    private readonly HashSet<long> _unclassifiedHeld = new();
    public bool HoldAvailable { get; private set; }

    public void Initialize(Func<bool> registerAndSelfTest, Action<string> warn, bool startupDiagnostics = false)
    {
        Reset();
        DisableHold();
        var detail = "registerAndSelfTest returned false";
        try
        {
            if (registerAndSelfTest())
            {
                HoldAvailable = true;
                return;
            }
        }
        catch (Exception exception)
        {
            detail = exception.GetType().Name + ": " + exception.Message;
            if (exception.InnerException is not null)
                detail += " -> " + exception.InnerException.GetType().Name + ": " + exception.InnerException.Message;
        }
        // Details are enabled only at startup, before any peer exists. Ordinary
        // admission callers retain the identity-free failure receipt.
        var warning = "OC peer hold unavailable; remote admission disabled.";
        if (startupDiagnostics) warning += " Self-test: " + detail.Replace('\r', ' ').Replace('\n', ' ');
        try { warn(warning); }
        catch (Exception) { }
    }

    public bool IsReady(long token) => HoldAvailable && token != 0 && _ready.Contains(token);
    public bool CanObserve(bool isLocal, long token) => OcPeerObserverPolicy.Allows(isLocal, IsReady(token));

    internal void HoldUnclassified(long token) { if (token != 0) _unclassifiedHeld.Add(token); }
    internal bool WasUnclassifiedHeld(long token) => _unclassifiedHeld.Contains(token);
    internal void ReleaseUnclassified(long token) => _unclassifiedHeld.Remove(token);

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

    public void Disconnected(long token) { _ready.Remove(token); _unclassifiedHeld.Remove(token); }
    public void Reset() { _ready.Clear(); _unclassifiedHeld.Clear(); }
    public void DisableHold()
    {
        HoldAvailable = false;
        _ready.Clear();
        // Disabling remote admission must not forget objects held from a local
        // connection whose identity has not resolved yet. Session Reset clears it.
    }
}
