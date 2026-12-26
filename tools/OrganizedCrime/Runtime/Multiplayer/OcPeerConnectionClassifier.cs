using Il2CppFishNet;
using Il2CppFishNet.Connection;

namespace OrganizedCrime.Runtime.Multiplayer;

internal enum OcPeerConnectionKind { Unclassified, Local, Remote }

internal static class OcPeerConnectionClassifier
{
    internal static OcPeerConnectionKind Classify(NetworkConnection? connection)
    {
        if (connection is null) return OcPeerConnectionKind.Unclassified;
        try
        {
            if (connection.IsLocalClient) return OcPeerConnectionKind.Local;
        }
        catch { }
        try
        {
            // Yak (including Yak behind Multipass) identifies local transport
            // before the client receives its authentication result and client ID.
            if (InstanceFinder.TransportManager?.IsLocalTransport(connection.ClientId) == true)
                return OcPeerConnectionKind.Local;
        }
        catch { }
        try
        {
            var client = InstanceFinder.ClientManager;
            var local = client?.Connection;
            if (client?.Started != true || local?.Authenticated != true || local.ClientId < 0 || connection.ClientId < 0)
                return OcPeerConnectionKind.Unclassified;
            // Client and server use the same global client ID, not wrapper identity.
            return local.ClientId == connection.ClientId ? OcPeerConnectionKind.Local : OcPeerConnectionKind.Remote;
        }
        catch
        {
            // A failed native read is not evidence that this is a guest.
            return OcPeerConnectionKind.Unclassified;
        }
    }
}
