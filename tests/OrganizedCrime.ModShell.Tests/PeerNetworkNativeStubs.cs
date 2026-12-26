// Native boundaries only. The session, admission and handshake run production code.
namespace Il2CppSystem
{
    public delegate void Action<T>(T value);
    public delegate void Action<T, U>(T first, U second);
}
namespace Il2CppInterop.Runtime
{
    public static class DelegateSupport
    {
        public static T ConvertDelegate<T>(System.Delegate action) where T : System.Delegate =>
            (T)System.Delegate.CreateDelegate(typeof(T), action.Target, action.Method);
    }
}
namespace Il2CppFishNet.Transporting
{
    public enum RemoteConnectionState { Stopped, Started = 2 }
    public enum LocalConnectionState { Stopped, Starting, Started, Stopping }
    public enum Channel { Reliable }
    public struct RemoteConnectionStateArgs { public RemoteConnectionState ConnectionState; }
    public struct ClientConnectionStateArgs { public LocalConnectionState ConnectionState; }
}
namespace Il2CppFishNet.Connection
{
    public sealed partial class NetworkConnection
    {
        public int ClientId { get; set; } = -1;
        public bool Authenticated { get; set; }
        public int Kicks { get; private set; }
        public void Disconnect(bool immediately) => Kicks++;
    }
}
namespace Il2CppFishNet.Managing.Transporting
{
    public sealed class TransportManager
    {
        public Func<int, bool> LocalTransport { get; set; } = _ => false;
        public bool IsLocalTransport(int id) => LocalTransport(id);
    }
}
namespace Il2CppFishNet.Managing.Server
{
    using Il2CppFishNet.Connection;
    using Il2CppFishNet.Transporting;
    public sealed class ServerManager
    {
        public bool Started { get; set; } = true;
        public bool SingleTransport { get; set; }
        public bool OneServerStarted() => Started && SingleTransport;
        public Dictionary<int, NetworkConnection> Clients { get; } = new();
        public Il2CppSystem.Action<NetworkConnection, bool>? OnAuthenticationResult;
        public Il2CppSystem.Action<NetworkConnection, RemoteConnectionStateArgs>? OnRemoteConnectionState;
        public ServerObjects Objects { get; } = new();
        public int Registrations { get; private set; }
        public void RegisterBroadcast<T>(Il2CppSystem.Action<NetworkConnection, T>? callback, bool authenticated) => Registrations++;
        public void UnregisterBroadcast<T>(Il2CppSystem.Action<NetworkConnection, T>? callback) { }
        public List<NetworkConnection> WorldRecipients { get; } = new();
        public void Broadcast<T>(NetworkConnection connection, T message, bool authenticated, Channel channel)
        {
            if (message is OrganizedCrime.Runtime.Multiplayer.OrganizedCrimeOcWorldBroadcastV1)
                WorldRecipients.Add(connection);
        }
        public void Authenticate(NetworkConnection connection)
        {
            Clients[connection.ClientId] = connection;
            connection.Authenticated = true;
            OnAuthenticationResult?.Invoke(connection, true);
        }
    }
    public sealed class ServerObjects
    {
        public List<NetworkConnection> Rebuilt { get; } = new();
        public void RebuildObservers(NetworkConnection connection, bool timedOnly) => Rebuilt.Add(connection);
    }
}
namespace Il2CppFishNet.Managing.Client
{
    using Il2CppFishNet.Connection;
    using Il2CppFishNet.Transporting;
    public sealed class ClientManager
    {
        public bool Started { get; set; } = true;
        public NetworkConnection? Connection { get; set; }
        public Il2CppSystem.Action<ClientConnectionStateArgs>? OnClientConnectionState;
        public bool StopConnection() { Started = false; return true; }
        public void RegisterBroadcast<T>(Il2CppSystem.Action<T>? callback) { }
        public void UnregisterBroadcast<T>(Il2CppSystem.Action<T>? callback) { }
        public void Broadcast<T>(T message, Channel channel) { }
    }
}
namespace Il2CppFishNet
{
    public static class InstanceFinder
    {
        private static readonly AsyncLocal<Managing.Server.ServerManager?> Server = new();
        private static readonly AsyncLocal<Managing.Client.ClientManager?> Client = new();
        private static readonly AsyncLocal<Managing.Transporting.TransportManager?> Transport = new();
        public static Managing.Server.ServerManager? ServerManager { get => Server.Value; set => Server.Value = value; }
        public static Managing.Client.ClientManager? ClientManager { get => Client.Value; set => Client.Value = value; }
        public static Managing.Transporting.TransportManager? TransportManager { get => Transport.Value; set => Transport.Value = value; }
    }
}
namespace OrganizedCrime.Runtime.Multiplayer
{
    internal sealed class OcPrefabRegistry
    {
        public TestManifest Manifest { get; } = new();
        public bool PreparationFinal => true;
        public bool FinalManifestValid => true;
        public bool WarehouseRegistered => true;
        public bool OfficerRegistered => true;
        public bool CheckpointRegistered => true;
        public event Action? PreparationCompleted { add { } remove { } }
        public event Action? ManifestInvalidated { add { } remove { } }
    }
    internal sealed class TestManifest { public byte[] Hash() => new byte[32]; }
    internal static class MultiplayerQaStatus
    {
        public static IReadOnlyList<string> FormatHostAdmission(OcHostAdmissionStatus status, OcPrefabRegistry prefabs) => status.Peers.Select(p => p.State).ToArray();
        public static string PeerRole(bool server, bool client) => "test";
        public static string FormatGuestAdmission(string role, OcGuestAdmissionStatus status, OcPrefabRegistry prefabs) => "guest";
    }
    internal sealed class OrganizedCrimeOcHelloBroadcastV1 { }
    internal sealed class OrganizedCrimeOcWorldBroadcastV1 { }
    internal sealed class OrganizedCrimeOcRejectBroadcastV1 { }
}
namespace OrganizedCrime.Runtime
{
    internal sealed class FishWarehouseHudBannerTarget
    {
        public bool IsAvailable() => false;
        public void ShowText(string text) { }
    }
}
