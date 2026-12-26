using System.Reflection;
using Il2CppFishNet.Managing.Server;
using Il2CppFishNet.Managing.Client;
using OrganizedCrime.Runtime.Multiplayer;
using Xunit;
namespace OrganizedCrime.Tests.Multiplayer;
public sealed class Oc185HandshakeNativeTests
{
    [Fact]
    public void Oc185_installed_require_authentication_defaults_are_true()
    {
        var register = typeof(ServerManager).GetMethods().Single(m => m.Name == "RegisterBroadcast" && m.IsGenericMethodDefinition);
        var send = typeof(ServerManager).GetMethods().Single(m => m.Name == "Broadcast" && m.IsGenericMethodDefinition && m.GetParameters().Length == 4 && m.GetParameters()[0].ParameterType == typeof(Il2CppFishNet.Connection.NetworkConnection));
        Assert.Equal(true, register.GetParameters()[1].DefaultValue);
        Assert.Equal(true, send.GetParameters()[2].DefaultValue);
        Assert.Single(typeof(ClientManager).GetMethods(), m => m.Name == "RegisterBroadcast" && m.IsGenericMethodDefinition);
    }
    [Fact]
    public void Oc185_native_bridge_registers_authenticated_callbacks_and_flushes_on_disconnect()
    {
        var source = CompositionAssertions.ReadProductionSource("tools", "OrganizedCrime", "Runtime", "Multiplayer", "OcPeerNetworkSession.cs");
        Assert.Contains("_server.OnAuthenticationResult += _authenticated", source);
        Assert.Contains("_server.OnRemoteConnectionState += _remoteState", source);
        Assert.Contains("_client.OnClientConnectionState += _clientState", source);
        Assert.Contains("_server!.RegisterBroadcast(_hello, true)", source);
        Assert.Contains("OcPeerObserverHold.Disconnected(connection)", source);
        Assert.Contains("connection.Disconnect(immediately: false)", source);
        Assert.Contains("() => _client?.StopConnection()", source);
        Assert.Contains("_host.Disconnected(connection.ClientId, token)", source);
        Assert.Contains("OcPeerObserverHold.Admit(_connections[token])", source);
        Assert.Contains("now + TimeSpan.FromSeconds(1)", source);
        Assert.Contains("OcPeerObserverHold.CountObservers(_connections[token])", source);
    }
    [Fact]
    public void Oc185_broadcast_injection_is_explicit_and_uses_original_unique_types()
    {
        var source = CompositionAssertions.ReadProductionSource("tools", "OrganizedCrime", "Runtime", "Multiplayer", "OcHelloBroadcast.cs");
        Assert.DoesNotContain("[RegisterTypeInIl2Cpp", source);
        Assert.Contains("Interfaces = new[] { typeof(IBroadcast) }", source);
        Assert.Contains("GenericWriter<OrganizedCrimeOcHelloBroadcastV1>.Write", source);
        Assert.Contains("GenericReader<OrganizedCrimeOcRejectBroadcastV1>.Read", source);
        Assert.DoesNotContain("S1API.Internal", source);
        Assert.NotEqual(typeof(OrganizedCrimeOcHelloBroadcastV1).Name, typeof(OrganizedCrimeOcRejectBroadcastV1).Name);
    }
}
