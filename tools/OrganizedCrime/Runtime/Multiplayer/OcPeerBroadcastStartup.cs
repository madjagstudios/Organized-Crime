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
            OcPeerHoldStartup.DisableHold();
            try { warn("OC handshake unavailable; remote admission disabled."); } catch { }
        }
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Register() => OcHelloBroadcast.Register();
}

internal interface IOcGuestScene : IDisposable
{
    void Present(Core.Multiplayer.OcWorldState state, float delta);
}

internal interface IOcPeerSession : IDisposable
{
    void BindWorld(Func<Core.Multiplayer.OcWorldState> read) { }
    void UpdateGuest(float delta) { }
    void ClearWorld() { }
    Action? Pump { get; }
    IReadOnlyList<string> ReadAdmission();
    void Start();
    void Stop();
}
