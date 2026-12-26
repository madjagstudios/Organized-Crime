using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Multiplayer;
using Xunit;
namespace OrganizedCrime.ModShell.Tests;
public sealed class Oc185PeerBroadcastStartupTests
{
    [Fact]
    public void Oc112_oc185_real_mod_contains_broadcast_registration_failure()
    {
        var savedDiagnostic = OrganizedCrimeLog.DiagnosticSink;
        var savedFlush = OrganizedCrimeLog.FlushWarningSummaries;
        var savedResponse = OrganizedCrimeLog.CommandResponse;
        var calls = 0;
        OcHelloBroadcast.Probe.Value = () => { calls++; throw new TypeInitializationException("native", new Exception()); };
        var mod = new OrganizedCrimeMod();
        try
        {
            mod.OnInitializeMelon();
            Assert.Equal(1, calls);
            Assert.False(OcPeerBroadcastStartup.Available);
            Assert.False(OcPeerHoldStartup.Admission.HoldAvailable);
            Assert.Contains(mod.LoggerInstance.Warnings, s => s.Contains("handshake unavailable"));
            mod.OnUpdate();
        }
        finally
        {
            mod.OnDeinitializeMelon(); OcHelloBroadcast.Probe.Value = null;
            OrganizedCrimeLog.DiagnosticSink = savedDiagnostic;
            OrganizedCrimeLog.FlushWarningSummaries = savedFlush;
            OrganizedCrimeLog.CommandResponse = savedResponse;
        }
    }
}
