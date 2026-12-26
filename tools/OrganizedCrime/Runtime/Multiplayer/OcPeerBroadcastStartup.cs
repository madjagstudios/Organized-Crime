using System.Runtime.CompilerServices;

namespace OrganizedCrime.Runtime.Multiplayer;

internal static class OcPeerBroadcastStartup
{
    internal static bool Available { get; private set; }
    internal static void Initialize(Action<string> warn)
    {
        Available = false;
        try { Register(); Available = true; }
        catch
        {
            OcPeerHoldStartup.Admission.DisableHold();
            try { warn("OC handshake unavailable; remote admission disabled."); } catch { }
        }
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Register() => OcHelloBroadcast.Register();
}

internal interface IOcPeerSession : IDisposable
{
    Action? Pump { get; }
    IReadOnlyList<string> ReadAdmission();
    void Start();
    void Stop();
}
