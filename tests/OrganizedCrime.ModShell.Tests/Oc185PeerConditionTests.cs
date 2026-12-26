using Il2CppFishNet.Connection;
using Il2CppFishNet.Object;
using Il2CppFishNet.Observing;
using OrganizedCrime.Runtime.Multiplayer;
using Xunit;

namespace OrganizedCrime.ModShell.Tests;

public sealed class Oc185PeerConditionTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Oc185_local_always_passes_without_admission_or_remote_pointer(bool currentlyAdded)
    {
        var condition = OcPeerReadyCondition.Create(null);
        var local = new NetworkConnection
        {
            ReadLocal = () => true,
            ReadPointer = () => throw new InvalidOperationException("remote read")
        };
        Assert.True(condition.ConditionMet(local, currentlyAdded, out var notProcessed));
        Assert.False(notProcessed);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Oc185_clone_shares_admission_and_remote_hold_ignores_current_membership(bool currentlyAdded)
    {
        var host = new OcPeerAdmissionHost();
        host.Initialize(() => true, _ => { });
        var original = OcPeerReadyCondition.Create(host);
        var clone = Assert.IsType<OcPeerReadyCondition>(original.Clone());
        Assert.NotSame(original, clone);
        Assert.True(original._isEnabled);
        Assert.True(clone._isEnabled);
        Assert.Equal(ObserverConditionType.Normal, clone.GetConditionType());
        var remote = new NetworkConnection();
        Assert.False(clone.ConditionMet(remote, currentlyAdded, out var notProcessed));
        Assert.False(notProcessed);
        host.Ready(27, () => { });
        Assert.True(clone.ConditionMet(remote, currentlyAdded, out notProcessed));
        Assert.False(notProcessed);
        Assert.True(original.ConditionMet(remote, currentlyAdded, out notProcessed));
        Assert.False(notProcessed);
        host.Disconnected(27);
        Assert.False(clone.ConditionMet(remote, currentlyAdded, out notProcessed));
        Assert.False(notProcessed);
    }

    [Fact]
    public void Oc185_native_read_exception_and_no_connection_fail_closed_with_processed_out_flag()
    {
        var condition = OcPeerReadyCondition.Create(null);
        var remote = new NetworkConnection { ReadLocal = () => throw new InvalidOperationException() };
        Assert.False(condition.ConditionMet(remote, true, out var notProcessed));
        Assert.False(notProcessed);
        remote.ReadLocal = () => false;
        remote.ReadPointer = () => throw new InvalidOperationException();
        var host = new OcPeerAdmissionHost();
        condition.Configure(host);
        Assert.False(condition.ConditionMet(remote, true, out notProcessed));
        Assert.False(notProcessed);
        Assert.False(condition.ConditionMet(null!, true, out notProcessed));
        Assert.False(notProcessed);
    }

    [Fact]
    public void Oc185_initialize_and_deinitialize_only_store_and_clear_network_object()
    {
        var condition = OcPeerReadyCondition.Create(null);
        var network = new NetworkObject();
        condition.Initialize(network);
        Assert.Same(network, condition.NetworkObject);
        condition.Deinitialize(false);
        Assert.Null(condition.NetworkObject);
        condition.Deinitialize(true);
        Assert.Null(condition.NetworkObject);
    }
}
