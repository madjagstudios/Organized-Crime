using OrganizedCrime.Core.Multiplayer;
using OrganizedCrime.Model.Multiplayer;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

// OC-199: the host owns admission; time and transport effects are caller supplied.
public sealed class OcPeerAdmissionTests
{
    private static TimeSpan At(double seconds) => TimeSpan.FromSeconds(seconds);
    private static OcPeerAdmission Host(OcHelloCodec? codec = null) =>
        new(0, OcHelloCodecTests.Fingerprint, OcHelloCodecTests.Hash, "2.1.0", codec);

    private static void AssertRefusal(IReadOnlyList<OcPeerAction> actions, int id)
    {
        Assert.Equal(2, actions.Count);
        var kick = Assert.IsType<OcPeerAction.Kick>(actions[0]);
        Assert.Equal(id, kick.Id);
        var notice = Assert.IsType<OcPeerAction.Notify>(actions[1]);
        foreach (var text in new[] { kick.Reason, notice.Text })
        {
            Assert.Contains("Organized Crime 2.1.0", text);
            Assert.DoesNotContain(id.ToString(System.Globalization.CultureInfo.InvariantCulture), text);
            Assert.All(text, c => Assert.InRange((int)c, 0, 127));
        }
    }

    [Fact]
    public void Oc199_matching_hello_admits_once_and_stays_ready_after_deadline()
    {
        var host = Host();
        Assert.Null(host.GetState(42));
        Assert.Empty(host.Connected(42, At(10)));
        Assert.Equal(OcPeerState.Pending, host.GetState(42));
        var admit = Assert.IsType<OcPeerAction.Admit>(Assert.Single(host.Hello(42, OcHelloCodecTests.Frame(), At(11))));
        Assert.Equal(42, admit.Id);
        Assert.Equal(OcPeerState.Ready, host.GetState(42));
        Assert.Empty(host.Tick(At(100)));
    }

    [Theory]
    [InlineData("build", OcPeerState.Mismatch)]
    [InlineData("manifest", OcPeerState.Mismatch)]
    [InlineData("protocol", OcPeerState.Mismatch)]
    [InlineData("unknown", OcPeerState.Malformed)]
    [InlineData("malformed", OcPeerState.Malformed)]
    public void Oc199_refusal_is_terminal_and_emitted_once(string change, OcPeerState expected)
    {
        var host = Host(new OcHelloCodec(new ushort[] { 1, 2 }));
        host.Connected(42, At(0));
        var frame = Changed(change);
        AssertRefusal(host.Hello(42, frame, At(1)), 42);
        Assert.Equal(expected, host.GetState(42));
        Assert.Empty(host.Connected(42, At(2)));
        Assert.Empty(host.Hello(42, OcHelloCodecTests.Frame(), At(3)));
        Assert.Empty(host.Tick(At(60)));
        Assert.Equal(expected, host.GetState(42));
    }

    [Theory]
    [InlineData(29.9, false)]
    [InlineData(30, true)]
    [InlineData(30.1, true)]
    public void Oc199_tick_enforces_exact_deadline_from_connection(double elapsed, bool expired)
    {
        var host = Host();
        host.Connected(42, At(100));
        var actions = host.Tick(At(100 + elapsed));
        if (expired)
        {
            AssertRefusal(actions, 42);
            Assert.Equal(OcPeerState.TimedOut, host.GetState(42));
            Assert.Empty(host.Hello(42, OcHelloCodecTests.Frame(), At(140)));
            Assert.Empty(host.Tick(At(150)));
        }
        else
        {
            Assert.Empty(actions);
            Assert.Equal(OcPeerState.Pending, host.GetState(42));
        }
    }

    [Theory]
    [InlineData(29.9, false)]
    [InlineData(30, true)]
    [InlineData(31, true)]
    public void Oc199_hello_checks_deadline_even_without_tick(double elapsed, bool expired)
    {
        var host = Host();
        host.Connected(42, At(0));
        var actions = host.Hello(42, OcHelloCodecTests.Frame(), At(elapsed));
        if (expired)
        {
            AssertRefusal(actions, 42);
            Assert.Equal(OcPeerState.TimedOut, host.GetState(42));
        }
        else Assert.IsType<OcPeerAction.Admit>(Assert.Single(actions));
    }

    [Fact]
    public void Oc199_duplicate_connect_cannot_extend_deadline()
    {
        var host = Host();
        host.Connected(42, At(0));
        host.Connected(42, At(29));
        AssertRefusal(host.Tick(At(30)), 42);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void Oc199_duplicate_hello_after_ready_ignores_retry_counter(int counter)
    {
        var host = Host();
        host.Connected(42, At(0));
        host.Hello(42, OcHelloCodecTests.Frame(), At(1));
        Assert.Empty(host.Hello(42, OcHelloCodecTests.Frame((ushort)counter), At(2)));
        Assert.Equal(OcPeerState.Ready, host.GetState(42));
    }

    [Theory]
    [InlineData("build")]
    [InlineData("manifest")]
    [InlineData("protocol")]
    [InlineData("unknown")]
    [InlineData("malformed")]
    public void Oc199_conflicting_or_invalid_hello_after_ready_is_malformed(string change)
    {
        var host = Host(new OcHelloCodec(new ushort[] { 1, 2 }));
        host.Connected(42, At(0));
        host.Hello(42, OcHelloCodecTests.Frame(), At(1));
        AssertRefusal(host.Hello(42, Changed(change), At(2)), 42);
        Assert.Equal(OcPeerState.Malformed, host.GetState(42));
        Assert.Empty(host.Hello(42, OcHelloCodecTests.Frame(), At(3)));
        Assert.Empty(host.Tick(At(40)));
    }

    [Theory]
    [InlineData("ready")]
    [InlineData("timeout")]
    [InlineData("mismatch")]
    public void Oc199_disconnect_then_reconnect_requires_fresh_admission(string prior)
    {
        var host = Host();
        host.Connected(42, At(0));
        if (prior == "timeout") host.Tick(At(30));
        else host.Hello(42, prior == "ready" ? OcHelloCodecTests.Frame() : Changed("build"), At(1));
        Assert.Empty(host.Disconnected(42));
        Assert.Null(host.GetState(42));
        Assert.Empty(host.Hello(42, OcHelloCodecTests.Frame(), At(31)));
        host.Connected(42, At(32));
        Assert.Equal(OcPeerState.Pending, host.GetState(42));
        Assert.IsType<OcPeerAction.Admit>(Assert.Single(host.Hello(42, OcHelloCodecTests.Frame(), At(33))));
    }

    [Fact]
    public void Oc199_local_connection_is_always_ready_without_actions()
    {
        var host = Host();
        Assert.Equal(OcPeerState.Ready, host.GetState(0));
        Assert.Empty(host.Connected(0, At(0)));
        Assert.Empty(host.Hello(0, Array.Empty<byte>(), At(1)));
        Assert.Empty(host.Tick(At(100)));
        Assert.Empty(host.Disconnected(0));
        Assert.Equal(OcPeerState.Ready, host.GetState(0));
        Assert.Empty(host.Tick(At(200)));
    }

    [Fact]
    public void Oc199_unknown_hello_never_creates_a_connection()
    {
        var host = Host();
        Assert.Empty(host.Hello(42, OcHelloCodecTests.Frame(), At(0)));
        Assert.Null(host.GetState(42));
        Assert.Empty(host.Disconnected(42));
        Assert.Empty(host.Tick(At(30)));
    }

    [Fact]
    public void Oc199_two_guests_have_independent_states_and_deadlines()
    {
        var host = Host();
        host.Connected(42, At(0));
        host.Connected(43, At(10));
        Assert.IsType<OcPeerAction.Admit>(Assert.Single(host.Hello(42, OcHelloCodecTests.Frame(), At(20))));
        Assert.Empty(host.Tick(At(30)));
        Assert.Equal(OcPeerState.Pending, host.GetState(43));
        AssertRefusal(host.Tick(At(40)), 43);
        Assert.Equal(OcPeerState.Ready, host.GetState(42));
        Assert.Equal(OcPeerState.TimedOut, host.GetState(43));
    }

    [Fact]
    public void Oc199_simultaneous_timeouts_have_deterministic_action_order()
    {
        var host = Host();
        host.Connected(43, At(0));
        host.Connected(42, At(0));
        var actions = host.Tick(At(30));
        Assert.Equal(4, actions.Count);
        AssertRefusal(actions.Take(2).ToArray(), 42);
        AssertRefusal(actions.Skip(2).ToArray(), 43);
        Assert.Empty(host.Tick(At(31)));
    }

    [Fact]
    public void Oc199_host_hash_is_snapshotted()
    {
        var hash = OcHelloCodecTests.Hash;
        var host = new OcPeerAdmission(0, OcHelloCodecTests.Fingerprint, hash, "2.1.0");
        hash[0] ^= 0xff;
        host.Connected(42, At(0));
        Assert.IsType<OcPeerAction.Admit>(Assert.Single(host.Hello(42, OcHelloCodecTests.Frame(), At(1))));
    }

    [Theory]
    [InlineData("2.1.\u00e9")]
    [InlineData("\ud83d\ude00")]
    public void Oc199_non_ascii_host_version_is_rejected(string version) =>
        Assert.Throws<ArgumentException>(() =>
            new OcPeerAdmission(0, OcHelloCodecTests.Fingerprint, OcHelloCodecTests.Hash, version));

    [Fact]
    public void Oc199_invalid_host_configuration_is_rejected()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new OcPeerAdmission(0, OcHelloCodecTests.Fingerprint, OcHelloCodecTests.Hash, null!));
        Assert.Throws<ArgumentException>(() =>
            new OcPeerAdmission(0, OcHelloCodecTests.Fingerprint, new byte[31], "2.1.0"));
        Assert.Throws<ArgumentException>(() =>
            new OcPeerAdmission(0, new OcBuildFingerprint(2, Guid.Empty), OcHelloCodecTests.Hash, "2.1.0"));
    }

    [Fact]
    public void Oc199_time_must_be_nonnegative_and_monotonic_without_changing_state_on_error()
    {
        var host = Host();
        Assert.Throws<ArgumentOutOfRangeException>(() => host.Connected(42, At(-1)));
        Assert.Null(host.GetState(42));
        host.Connected(42, At(10));
        Assert.Throws<ArgumentOutOfRangeException>(() => host.Tick(At(9)));
        Assert.Throws<ArgumentOutOfRangeException>(() => host.Hello(42, OcHelloCodecTests.Frame(), At(9)));
        Assert.Equal(OcPeerState.Pending, host.GetState(42));
        AssertRefusal(host.Tick(At(40)), 42);
    }

    private static byte[] Changed(string change)
    {
        var fingerprint = OcHelloCodecTests.Fingerprint;
        var hash = OcHelloCodecTests.Hash;
        if (change == "build") fingerprint = new OcBuildFingerprint(1, Guid.Empty);
        if (change == "protocol") fingerprint = new OcBuildFingerprint(2, fingerprint.BuildId);
        if (change == "unknown") fingerprint = new OcBuildFingerprint(65535, fingerprint.BuildId);
        if (change == "manifest") hash[0] ^= 0xff;
        return change == "malformed" ? Array.Empty<byte>() : OcHelloCodec.Encode(fingerprint, hash, 1);
    }
}
