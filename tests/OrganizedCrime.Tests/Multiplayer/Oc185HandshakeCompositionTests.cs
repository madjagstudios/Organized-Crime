using OrganizedCrime.Runtime.Multiplayer;
using Xunit;
using OrganizedCrime.Runtime.Composition;
namespace OrganizedCrime.Tests.Multiplayer;
[Collection("OC-151 composition scope")]
public sealed class Oc185HandshakeCompositionTests
{
    private sealed class Session : IOcPeerSession
    {
        public List<string> Calls = new();
        public Action? Pump { get; set; }
        public IReadOnlyList<string> ReadAdmission() => Array.Empty<string>();
        public void Start() => Calls.Add("start");
        public void Stop() => Calls.Add("stop");
        public void Dispose() => Calls.Add("dispose");
    }
    [Fact]
    public void Oc185_real_composition_starts_stops_and_pumps_peer_session()
    {
        var session = new Session();
        using var scope = new CompositionScope(e => e.PeerSessionResult = session);
        // Exercise the real fanout and real peer table bindings; unrelated game
        // participants require Unity and are covered by their existing tests.
        var tables = LifecycleTables.ForRoot(scope.Root);
        var fanout = new LifecycleFanout(new LifecycleTables
        {
            PeerStart = tables.PeerStart, PeerStop = tables.PeerStop,
            Update = new LifecycleSlots { PrefabUpdate = tables.Update.PrefabUpdate }
        }, scope.Engine, () => scope.Root.Timing);
        fanout.HandlePreLoad();
        Assert.Equal(new[] { "stop", "start" }, session.Calls);
        fanout.HandleLoadComplete();
        Assert.Equal("start", session.Calls[^1]);
        session.Pump = () => session.Calls.Add("tick");
        fanout.Update(); Assert.Equal("tick", session.Calls[^1]);
        session.Pump = null; fanout.Update();
        Assert.Single(session.Calls, s => s == "tick");
        scope.Root.Teardown(); Assert.Equal("dispose", session.Calls[^1]);
    }
}
