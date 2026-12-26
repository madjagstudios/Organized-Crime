namespace OrganizedCrime.Runtime.Multiplayer;

// Only the native bridge is stubbed; Mod.cs and the startup containment run for real.
internal static class OcPeerObserverHold
{
    internal static readonly System.Threading.AsyncLocal<Func<bool>?> Probe = new();
    internal static void LogDecision(bool local, bool allowed) { }
    internal static bool RegisterAndSelfTest() => Probe.Value?.Invoke() ?? true;
}
