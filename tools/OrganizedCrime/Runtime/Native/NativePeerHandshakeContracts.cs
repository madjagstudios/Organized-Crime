using Il2CppFishNet;
using Il2CppFishNet.Broadcast;
using Il2CppFishNet.Connection;
using Il2CppFishNet.Managing.Client;
using Il2CppFishNet.Managing.Server;
using Il2CppFishNet.Serializing;
using Il2CppFishNet.Transporting;
using OrganizedCrime.Runtime.Multiplayer;

namespace OrganizedCrime.Runtime.Native;

public static class NativePeerHandshakeContracts
{
    public static IReadOnlyList<NativeContract> OcPeerConnectionClassifier()
    {
        const string c = "OcPeerConnectionClassifier";
        return new NativeContract[]
        {
            new NativePropertyContract(c, typeof(InstanceFinder), "TransportManager", typeof(Il2CppFishNet.Managing.Transporting.TransportManager), true, false, true),
            new NativeMethodContract(c, typeof(Il2CppFishNet.Managing.Transporting.TransportManager), "IsLocalTransport", new[] { typeof(int) }, typeof(bool), false, false),
            new NativePropertyContract(c, typeof(InstanceFinder), "ClientManager", typeof(ClientManager), true, false, true),
            new NativePropertyContract(c, typeof(ClientManager), "Started", typeof(bool), true, false, false),
            new NativePropertyContract(c, typeof(ClientManager), "Connection", typeof(NetworkConnection), true, false, false),
            new NativePropertyContract(c, typeof(NetworkConnection), "Authenticated", typeof(bool), true, false, false),
            new NativePropertyContract(c, typeof(NetworkConnection), "IsLocalClient", typeof(bool), true, false, false),
            new NativePropertyContract(c, typeof(NetworkConnection), "ClientId", typeof(int), true, false, false),
        };
    }

    public static IReadOnlyList<NativeContract> OcHelloBroadcast()
    {
        const string c = "OcHelloBroadcast";
        return new NativeContract[]
        {
            new NativeMethodContract(c, typeof(Il2CppInterop.Runtime.Injection.ClassInjector), "RegisterTypeInIl2Cpp", new[] { typeof(Il2CppInterop.Runtime.Injection.RegisterTypeOptions) }, typeof(void), true, false) { GenericArguments = new[] { typeof(OrganizedCrimeOcHelloBroadcastV1) } },
            new NativeMethodContract(c, typeof(Il2CppInterop.Runtime.Injection.ClassInjector), "IsTypeRegisteredInIl2Cpp", Type.EmptyTypes, typeof(bool), true, false) { GenericArguments = new[] { typeof(OrganizedCrimeOcHelloBroadcastV1) } },
            new NativeMethodContract(c, typeof(Il2CppInterop.Runtime.Injection.ClassInjector), "DerivedConstructorPointer", Type.EmptyTypes, typeof(IntPtr), true, false) { GenericArguments = new[] { typeof(OrganizedCrimeOcHelloBroadcastV1) } },
            new NativeMethodContract(c, typeof(Il2CppInterop.Runtime.Injection.ClassInjector), "DerivedConstructorBody", new[] { typeof(Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase) }, typeof(void), true, false),
            new NativeConstructorContract(c, typeof(Il2CppSystem.Object), new[] { typeof(IntPtr) }),
            new NativeTypeNameContract(c, typeof(IBroadcast).AssemblyQualifiedName!),
            new NativeMethodContract(c, typeof(Writer), "WriteByte", new[] { typeof(byte) }, typeof(void), false, false),
            new NativeMethodContract(c, typeof(Reader), "ReadByte", Type.EmptyTypes, typeof(byte), false, false),
            new NativePropertyContract(c, typeof(Reader), "Remaining", typeof(int), true, false, false),
            new NativePropertyContract(c, typeof(GenericWriter<OrganizedCrimeOcHelloBroadcastV1>), "Write", typeof(Il2CppSystem.Action<Writer, OrganizedCrimeOcHelloBroadcastV1>), true, true, true),
            new NativePropertyContract(c, typeof(GenericReader<OrganizedCrimeOcHelloBroadcastV1>), "Read", typeof(Il2CppSystem.Func<Reader, OrganizedCrimeOcHelloBroadcastV1>), true, true, true),
            new NativePropertyContract(c, typeof(GenericWriter<OrganizedCrimeOcRejectBroadcastV1>), "Write", typeof(Il2CppSystem.Action<Writer, OrganizedCrimeOcRejectBroadcastV1>), true, true, true),
            new NativePropertyContract(c, typeof(GenericWriter<OrganizedCrimeOcWorldBroadcastV1>), "Write", typeof(Il2CppSystem.Action<Writer, OrganizedCrimeOcWorldBroadcastV1>), true, true, true),
            new NativePropertyContract(c, typeof(GenericReader<OrganizedCrimeOcRejectBroadcastV1>), "Read", typeof(Il2CppSystem.Func<Reader, OrganizedCrimeOcRejectBroadcastV1>), true, true, true),
            new NativePropertyContract(c, typeof(GenericReader<OrganizedCrimeOcWorldBroadcastV1>), "Read", typeof(Il2CppSystem.Func<Reader, OrganizedCrimeOcWorldBroadcastV1>), true, true, true),
        };
    }
    public static IReadOnlyList<NativeContract> OcPeerNetworkSession()
    {
        const string c = "OcPeerNetworkSession";
        return new NativeContract[]
        {
            new NativePropertyContract(c, typeof(InstanceFinder), "ServerManager", typeof(ServerManager), true, false, true),
            new NativePropertyContract(c, typeof(InstanceFinder), "ClientManager", typeof(ClientManager), true, false, true),
            new NativePropertyContract(c, typeof(ServerManager), "Started", typeof(bool), true, false, false),
            new NativePropertyContract(c, typeof(ClientManager), "Started", typeof(bool), true, false, false),
            new NativePropertyContract(c, typeof(ClientManager), "Connection", typeof(NetworkConnection), true, false, false),
            new NativePropertyContract(c, typeof(ServerManager), "Clients", typeof(Il2CppSystem.Collections.Generic.Dictionary<int, NetworkConnection>), true, false, false),
            new NativePropertyContract(c, typeof(NetworkConnection), "Authenticated", typeof(bool), true, false, false),
            new NativePropertyContract(c, typeof(NetworkConnection), "IsLocalClient", typeof(bool), true, false, false),
            new NativePropertyContract(c, typeof(NetworkConnection), "ClientId", typeof(int), true, false, false),
            new NativePropertyContract(c, typeof(Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "Pointer", typeof(IntPtr), true, false, false),
            new NativePropertyContract(c, typeof(ServerManager), "OnAuthenticationResult", typeof(Il2CppSystem.Action<NetworkConnection, bool>), true, true, false),
            new NativePropertyContract(c, typeof(ServerManager), "OnRemoteConnectionState", typeof(Il2CppSystem.Action<NetworkConnection, RemoteConnectionStateArgs>), true, true, false),
            new NativePropertyContract(c, typeof(ClientManager), "OnClientConnectionState", typeof(Il2CppSystem.Action<ClientConnectionStateArgs>), true, true, false),
            new NativeFieldContract(c, typeof(RemoteConnectionStateArgs), "ConnectionState", typeof(RemoteConnectionState), false),
            new NativeFieldContract(c, typeof(ClientConnectionStateArgs), "ConnectionState", typeof(LocalConnectionState), false),
            new NativeMethodContract(c, typeof(ServerManager), "RegisterBroadcast", new[] { typeof(Il2CppSystem.Action<NetworkConnection, OrganizedCrimeOcHelloBroadcastV1>), typeof(bool) }, typeof(void), false, false) { GenericArguments = new[] { typeof(OrganizedCrimeOcHelloBroadcastV1) } },
            new NativeMethodContract(c, typeof(ServerManager), "UnregisterBroadcast", new[] { typeof(Il2CppSystem.Action<NetworkConnection, OrganizedCrimeOcHelloBroadcastV1>) }, typeof(void), false, false) { GenericArguments = new[] { typeof(OrganizedCrimeOcHelloBroadcastV1) } },
            new NativeMethodContract(c, typeof(ClientManager), "RegisterBroadcast", new[] { typeof(Il2CppSystem.Action<OrganizedCrimeOcRejectBroadcastV1>) }, typeof(void), false, false) { GenericArguments = new[] { typeof(OrganizedCrimeOcRejectBroadcastV1) } },
            new NativeMethodContract(c, typeof(ClientManager), "RegisterBroadcast", new[] { typeof(Il2CppSystem.Action<OrganizedCrimeOcWorldBroadcastV1>) }, typeof(void), false, false) { GenericArguments = new[] { typeof(OrganizedCrimeOcWorldBroadcastV1) } },
            new NativeMethodContract(c, typeof(ClientManager), "UnregisterBroadcast", new[] { typeof(Il2CppSystem.Action<OrganizedCrimeOcRejectBroadcastV1>) }, typeof(void), false, false) { GenericArguments = new[] { typeof(OrganizedCrimeOcRejectBroadcastV1) } },
            new NativeMethodContract(c, typeof(ClientManager), "UnregisterBroadcast", new[] { typeof(Il2CppSystem.Action<OrganizedCrimeOcWorldBroadcastV1>) }, typeof(void), false, false) { GenericArguments = new[] { typeof(OrganizedCrimeOcWorldBroadcastV1) } },
            new NativeMethodContract(c, typeof(ServerManager), "Broadcast", new[] { typeof(NetworkConnection), typeof(OrganizedCrimeOcRejectBroadcastV1), typeof(bool), typeof(Channel) }, typeof(void), false, false) { GenericArguments = new[] { typeof(OrganizedCrimeOcRejectBroadcastV1) } },
            new NativeMethodContract(c, typeof(ServerManager), "Broadcast", new[] { typeof(NetworkConnection), typeof(OrganizedCrimeOcWorldBroadcastV1), typeof(bool), typeof(Channel) }, typeof(void), false, false) { GenericArguments = new[] { typeof(OrganizedCrimeOcWorldBroadcastV1) } },
            new NativeMethodContract(c, typeof(ClientManager), "Broadcast", new[] { typeof(OrganizedCrimeOcHelloBroadcastV1), typeof(Channel) }, typeof(void), false, false) { GenericArguments = new[] { typeof(OrganizedCrimeOcHelloBroadcastV1) } },
            new NativeMethodContract(c, typeof(NetworkConnection), "Disconnect", new[] { typeof(bool) }, typeof(void), false, false),
            new NativeMethodContract(c, typeof(ClientManager), "StopConnection", Type.EmptyTypes, typeof(bool), false, false),
            new NativePropertyContract(c, typeof(ServerManager), "Objects", typeof(ServerObjects), true, false, false),
            new NativeMethodContract(c, typeof(ServerObjects), "RebuildObservers", new[] { typeof(NetworkConnection), typeof(bool) }, typeof(void), false, false),
            new NativeEnumContract(c, typeof(Channel), new Dictionary<string, long> { ["Reliable"] = 0, ["Unreliable"] = 1 }),
            new NativeEnumContract(c, typeof(RemoteConnectionState), new Dictionary<string, long> { ["Stopped"] = 0, ["Started"] = 2 }),
            new NativeEnumContract(c, typeof(LocalConnectionState), new Dictionary<string, long> { ["Stopped"] = 0, ["Starting"] = 1, ["Started"] = 2, ["Stopping"] = 3 }),
        };
    }
}
