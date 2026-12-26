using OrganizedCrime.Runtime.Multiplayer;
using Xunit;
namespace OrganizedCrime.Tests.Multiplayer;
public sealed class Oc185BroadcastLifecycleTests
{
    [Fact]
    public void Solo_start_waits_for_identity_then_returns_to_idle_without_registering_a_peer()
    {
        var calls = new List<string>();
        var a = Activity(calls);
        Assert.True(a.AwaitLocalIdentity(false, TimeSpan.Zero));
        a.Refresh(false, false);
        Assert.NotNull(a.Pump);
        Assert.False(a.TakeIdentityCheck(false, TimeSpan.FromMilliseconds(10)));
        Assert.True(a.TakeIdentityCheck(true, TimeSpan.FromMilliseconds(50)));
        Assert.False(a.TakeIdentityCheck(true, TimeSpan.FromMilliseconds(51)));
        a.Refresh(false, false);
        Assert.Null(a.Pump);
        Assert.Empty(calls);
        Assert.False(a.AwaitLocalIdentity(true, TimeSpan.FromSeconds(1)));
    }

    [Fact]
    public void Repeated_callbacks_do_not_extend_identity_wait_and_stop_drops_the_check()
    {
        var a = Activity(new List<string>());
        Assert.True(a.AwaitLocalIdentity(false, TimeSpan.Zero));
        Assert.True(a.AwaitLocalIdentity(false, TimeSpan.FromSeconds(2)));
        Assert.True(a.TakeIdentityCheck(false, TimeSpan.FromSeconds(3)));
        Assert.True(a.AwaitLocalIdentity(false, TimeSpan.FromSeconds(4)));
        a.Stop();
        Assert.Null(a.Pump);
        Assert.False(a.TakeIdentityCheck(true, TimeSpan.FromSeconds(5)));
    }

    [Fact]
    public void Oc185_single_player_has_no_broadcast_registrations_or_ticks()
    {
        var calls = new List<string>();
        var a = Activity(calls);
        for (var i = 0; i < 100; i++) { a.Refresh(false, true); a.Pump?.Invoke(); }
        a.Stop(); Assert.Empty(calls); Assert.Null(a.Pump);
    }
    [Fact]
    public void Oc185_remote_registration_once_and_last_disconnect_returns_to_idle()
    {
        var calls = new List<string>(); var a = Activity(calls);
        a.RemoteAuthenticated(); a.RemoteAuthenticated(); a.Refresh(true, false); a.Pump?.Invoke();
        a.LastRemoteDisconnected(); a.Refresh(false, false); a.Pump?.Invoke();
        Assert.Equal(new[] { "register-host", "tick", "unregister-host" }, calls);
        a.RemoteAuthenticated(); a.Stop(); Assert.Null(a.Pump);
        Assert.Equal(2, calls.Count(c => c == "register-host"));
    }
    [Fact]
    public void Oc185_guest_completion_removes_timer_but_keeps_reject_handler_until_disconnect()
    {
        var calls = new List<string>(); var a = Activity(calls);
        a.GuestStarted(); a.GuestStarted(); a.Refresh(false, true); a.Pump?.Invoke();
        a.Refresh(false, false); Assert.Null(a.Pump); Assert.True(a.GuestRegistered);
        a.Stop(); a.Stop(); Assert.False(a.GuestRegistered);
        Assert.Equal(new[] { "register-guest", "tick", "unregister-guest" }, calls);
    }
    private static OcPeerSessionActivity Activity(List<string> calls) => new(
        () => calls.Add("register-host"), () => calls.Add("register-guest"),
        () => calls.Add("unregister-host"), () => calls.Add("unregister-guest"), () => calls.Add("tick"));

    [Theory]
    [InlineData(0)] [InlineData(56)] [InlineData(256)]
    public void Oc185_wire_envelope_roundtrip_is_bounded(int length)
    {
        var payload = Enumerable.Range(0, length).Select(i => (byte)i).ToArray();
        var wire = new List<byte>(); OcBroadcastCodec.Write(payload, wire.Add);
        var position = 0;
        Assert.Equal(payload, OcBroadcastCodec.Read(() => wire.Count - position, () => wire[position++], 256));
        Assert.Equal(wire.Count, position);
    }
    [Theory]
    [InlineData(1, 0)] [InlineData(256, 4)] [InlineData(65535, 100)]
    public void Oc185_wire_envelope_rejects_truncation_or_oversize_before_allocating(int declared, int actual)
    {
        var wire = new[] { (byte)declared, (byte)(declared >> 8) }.Concat(new byte[actual]).ToArray(); var position = 0;
        Assert.Empty(OcBroadcastCodec.Read(() => wire.Length - position, () => wire[position++], 256));
        Assert.Equal(2, position);
    }
    [Theory]
    [InlineData(1)] [InlineData(64)]
    public void Oc185_reject_supports_ascii_version_up_to_64_bytes(int length)
    {
        var version = new string('X', length); var frame = OcBroadcastCodec.Reject(version, OcRejectReason.Timeout);
        Assert.True(OcBroadcastCodec.TryReject(frame, out var decoded, out var reason));
        Assert.Equal(version, decoded); Assert.Equal(OcRejectReason.Timeout, reason);
    }
    [Theory]
    [InlineData("")] [InlineData(" ")] [InlineData("\u00e9")] [InlineData("x\n")]
    public void Oc185_reject_refuses_invalid_versions(string version) =>
        Assert.Throws<ArgumentException>(() => OcBroadcastCodec.Reject(version, OcRejectReason.Mismatch));
    [Fact]
    public void Oc185_reject_refuses_long_version_and_unknown_reason()
    {
        Assert.Throws<ArgumentException>(() => OcBroadcastCodec.Reject(new string('x',65), OcRejectReason.Mismatch));
        Assert.False(OcBroadcastCodec.TryReject(new byte[] { 255, 88 }, out _, out _));
        Assert.False(OcBroadcastCodec.TryReject(new byte[] { 1, 255 }, out _, out _));
        Assert.False(OcBroadcastCodec.TryReject(new byte[] { 1 }, out _, out _));
    }
}
