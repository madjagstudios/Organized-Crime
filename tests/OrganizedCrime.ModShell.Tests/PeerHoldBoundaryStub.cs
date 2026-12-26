namespace OrganizedCrime.Runtime.Multiplayer;

// Only the native bridge is stubbed; Mod.cs and the startup containment run for real.
internal static class OcPeerObserverHold
{
    internal static bool ManagerAvailable { get; set; } = true;
    internal static readonly System.Threading.AsyncLocal<Func<bool>?> Probe = new();
    internal static readonly System.Threading.AsyncLocal<Action?> PrimeProbe = new();
    internal static void PrimeWrapperTypes() => PrimeProbe.Value?.Invoke();
    internal static readonly HashSet<long> MatchMembers = new();
    internal static void Local(Il2CppFishNet.Connection.NetworkConnection connection) => MatchMembers.Add(connection.Pointer.ToInt64());
    internal static void Admit(Il2CppFishNet.Connection.NetworkConnection connection) => MatchMembers.Add(connection.Pointer.ToInt64());
    internal static void Disconnected(Il2CppFishNet.Connection.NetworkConnection connection) => MatchMembers.Remove(connection.Pointer.ToInt64());
    internal static void ResetOwned() { MatchMembers.Clear(); }
    internal static (int Observed, int Spawned) CountObservers(Il2CppFishNet.Connection.NetworkConnection connection) => (0, 0);
    internal static void LogDecision(bool local, bool allowed) { }
    internal static bool RegisterAndSelfTest() => Probe.Value?.Invoke() ?? true;
}
