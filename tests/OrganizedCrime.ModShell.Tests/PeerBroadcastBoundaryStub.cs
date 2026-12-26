namespace OrganizedCrime.Runtime.Multiplayer;
internal static class OcHelloBroadcast
{
    internal static readonly System.Threading.AsyncLocal<Action?> Probe = new();
    internal static void Register() => Probe.Value?.Invoke();
}
