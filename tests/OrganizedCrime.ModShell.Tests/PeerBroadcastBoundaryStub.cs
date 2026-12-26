namespace OrganizedCrime.Runtime.Multiplayer;
internal static class OcHelloBroadcast
{
    internal static byte[] TakeHello() => Array.Empty<byte>();
    internal static byte[] TakeWorld() => Array.Empty<byte>();
    internal static byte[] TakeReject() => Array.Empty<byte>();
    internal static void Send(byte[] frame, Action send) => send();
    internal static readonly System.Threading.AsyncLocal<Action?> Probe = new();
    internal static void Register() => Probe.Value?.Invoke();
}
