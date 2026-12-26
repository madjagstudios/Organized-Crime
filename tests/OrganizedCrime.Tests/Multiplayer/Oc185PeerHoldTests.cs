using OrganizedCrime.Core.Multiplayer;
using OrganizedCrime.Runtime.Multiplayer;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

public sealed class Oc185PeerHoldTests
{
    [Theory]
    [InlineData(true, null, true)]
    [InlineData(true, OcPeerState.Pending, true)]
    [InlineData(true, OcPeerState.Ready, true)]
    [InlineData(false, null, false)]
    [InlineData(false, OcPeerState.Pending, false)]
    [InlineData(false, OcPeerState.Ready, true)]
    [InlineData(false, OcPeerState.Mismatch, false)]
    [InlineData(false, OcPeerState.TimedOut, false)]
    [InlineData(false, OcPeerState.Malformed, false)]
    public void Oc185_decision_table(bool local, OcPeerState? state, bool expected) =>
        Assert.Equal(expected, OcPeerObserverPolicy.Allows(local, state == OcPeerState.Ready));

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    [InlineData(3, 1)]
    public void Oc185_override_keeps_instance_hold_and_manager_defaults(int before, int after) =>
        Assert.Equal(after, OcPeerObserverPolicy.PreserveConditionsMode(before));

    [Fact]
    public void Oc185_ready_publishes_before_rebuild_once_and_disconnect_blocks_reused_token()
    {
        var host = new OcPeerAdmissionHost();
        var rebuilds = 0;
        Assert.False(host.HoldAvailable);
        Assert.False(host.Ready(7, () => rebuilds++));
        host.Initialize(() => true, _ => throw new Exception("no warning expected"));
        Assert.False(host.CanObserve(false, 7)); // Unknown/Pending
        Assert.True(host.CanObserve(true, 7));
        void Rebuild()
        {
            Assert.True(host.IsReady(7));
            Assert.True(host.CanObserve(false, 7));
            Assert.False(host.CanObserve(false, 8));
            rebuilds++;
        }
        Assert.True(host.Ready(7, Rebuild));
        Assert.True(host.Ready(7, Rebuild));
        Assert.Equal(1, rebuilds);
        host.Disconnected(7);
        Assert.False(host.IsReady(7));
        Assert.False(host.CanObserve(false, 7));
        Assert.True(host.Ready(7, Rebuild));
        Assert.Equal(2, rebuilds);
        host.Reset();
        Assert.False(host.IsReady(7));
        Assert.True(host.HoldAvailable);
        Assert.False(host.Ready(0, Rebuild));
        Assert.False(host.IsReady(0));
    }

    [Fact]
    public void Oc185_failed_rebuild_rolls_back_ready_and_can_retry()
    {
        var host = new OcPeerAdmissionHost();
        host.Initialize(() => true, _ => { });
        Assert.Throws<InvalidOperationException>(() => host.Ready(3, () => throw new InvalidOperationException()));
        Assert.False(host.IsReady(3));
        Assert.True(host.Ready(3, () => { }));
        Assert.True(host.IsReady(3));
        host.DisableHold();
        Assert.False(host.HoldAvailable);
        Assert.False(host.IsReady(3));
        Assert.False(host.CanObserve(false, 3));
        Assert.True(host.CanObserve(true, 3));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Oc185_startup_failure_clears_old_readiness_and_contains_warning_sink(bool throws)
    {
        var host = new OcPeerAdmissionHost();
        host.Initialize(() => true, _ => { });
        host.Ready(3, () => { });
        string? warning = null;
        host.Initialize(() => throws ? throw new TypeLoadException("peer 123 private") : false,
            message => { warning = message; throw new Exception("sink"); });
        Assert.False(host.HoldAvailable);
        Assert.False(host.IsReady(3));
        Assert.False(host.Ready(4, () => throw new Exception("must not rebuild")));
        Assert.Equal("OC peer hold unavailable; remote admission disabled.", warning);
        host.Initialize(() => true, _ => { });
        Assert.False(host.IsReady(3));
    }
}
