using OrganizedCrime.Runtime;
using Xunit;

namespace OrganizedCrime.Tests;

[Collection("OC-151 composition scope")]
public sealed class MultiplayerQaCompositionTests
{
    private sealed class AdmissionSession : OrganizedCrime.Runtime.Multiplayer.IOcPeerSession
    {
        public int Reads;
        public Action? Pump => throw new Exception("status must not pump");
        public void Start() => throw new Exception("status must not start");
        public void Stop() => throw new Exception("status must not stop");
        public void Dispose() { }
        public IReadOnlyList<string> ReadAdmission() { Reads++; return new[] { "MP admission remotes: none." }; }
    }

    [Fact]
    public void Oc185_owner_command_reads_live_session_once_and_gate_prevents_any_read()
    {
        var session = new AdmissionSession();
        using var scope = new CompositionScope(e => e.PeerSessionResult = session);
        scope.Root.HqContext = null;
        Assert.Equal(new[] { "MP QA commands are disabled: OwnerQaKeys is off." },
            MultiplayerQaStatus.Execute(Array.Empty<string>(), false, MultiplayerQaAccess.ReadServices!));
        Assert.Equal(new[] { "Usage: oc_mp_status" },
            MultiplayerQaStatus.Execute(new[] { "tick" }, true, MultiplayerQaAccess.ReadServices!));
        Assert.Equal(0, session.Reads);
        var trace = scope.Engine.Trace.ToArray();
        var lines = MultiplayerQaStatus.Execute(Array.Empty<string>(), true, MultiplayerQaAccess.ReadServices!);
        Assert.Contains("MP admission remotes: none.", lines);
        Assert.Equal(1, session.Reads); Assert.Equal(trace, scope.Engine.Trace);
    }

    [Fact]
    public void Oc185_admission_read_failures_are_isolated_and_do_not_leak_details()
    {
        Assert.Equal(new[] { "MP admission: UNKNOWN (session not constructed)." }, MultiplayerQaStatus.ReadAdmission(null));
        Assert.Equal(new[] { "MP admission: UNKNOWN (read failed)." }, MultiplayerQaStatus.ReadAdmission(() => throw new Exception("Steam ID")));
    }

    [Fact]
    public void Status_reads_leave_unloaded_services_and_engine_lifecycle_unchanged()
    {
        using var scope = new CompositionScope();
        // Avoid native interop in a unit test; UNKNOWN is the required unavailable result.
        scope.Root.HqContext = null;
        var trace = scope.Engine.Trace.ToArray();
        var logs = scope.Logs.ToArray();
        var storyPhase = scope.Root.Story!.Phase;
        var chapterPhase = scope.Root.Chapter3!.Phase;
        var pressurePhase = scope.Root.LocalPressure!.Service.Phase;
        var warehouseState = scope.Root.WarehouseRuntime!.State;
        var beforeSave = scope.Root.WarehousePersistence!.CurrentState;

        var first = scope.Root.ReadMultiplayerServices();
        var second = scope.Root.ReadMultiplayerServices();

        Assert.Equal(first, second);
        Assert.Contains(first, line => line.StartsWith("Story: context=UNKNOWN") && line.Contains($"phase={storyPhase}"));
        Assert.Contains(first, line => line.StartsWith("Chapter3:") && line.Contains($"phase={chapterPhase}"));
        Assert.Equal(storyPhase, scope.Root.Story.Phase);
        Assert.Equal(chapterPhase, scope.Root.Chapter3.Phase);
        Assert.Equal(pressurePhase, scope.Root.LocalPressure.Service.Phase);
        Assert.Equal(warehouseState, scope.Root.WarehouseRuntime.State);
        Assert.Same(beforeSave, scope.Root.WarehousePersistence.CurrentState);
        Assert.Equal(trace, scope.Engine.Trace);
        Assert.Equal(logs, scope.Logs);
    }

    [Fact]
    public void Teardown_releases_the_static_diagnostic_reader()
    {
        using var scope = new CompositionScope();
        Assert.NotNull(MultiplayerQaAccess.ReadServices);
        scope.Root.Teardown();
        Assert.Null(MultiplayerQaAccess.ReadServices);
    }
}
