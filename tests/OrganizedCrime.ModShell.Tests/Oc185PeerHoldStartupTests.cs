using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Multiplayer;
using Xunit;

namespace OrganizedCrime.ModShell.Tests;

public sealed class Oc185PeerHoldStartupTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Oc112_oc185_real_shell_contains_registration_and_self_test_failure(bool throws)
    {
        var savedDiagnostic = OrganizedCrimeLog.DiagnosticSink;
        var savedFlush = OrganizedCrimeLog.FlushWarningSummaries;
        var savedResponse = OrganizedCrimeLog.CommandResponse;
        var calls = 0;
        OcPeerObserverHold.Probe.Value = () =>
        {
            calls++;
            if (throws) throw new TypeInitializationException("native", new InvalidOperationException("probe"));
            return false;
        };
        var mod = new OrganizedCrimeMod();
        try
        {
            mod.OnInitializeMelon();
            Assert.Equal(1, calls);
            Assert.False(OcPeerHoldStartup.Admission.HoldAvailable);
            Assert.False(OcPeerHoldStartup.Admission.Ready(27, () => throw new Exception("must not rebuild")));
            Assert.True(OcPeerHoldStartup.Admission.CanObserve(true, 27));
            Assert.False(OcPeerHoldStartup.Admission.CanObserve(false, 27));
            Assert.Contains(mod.LoggerInstance.Warnings, line => line.Contains("peer hold unavailable"));
            Assert.Contains(mod.LoggerInstance.Information, line => line.StartsWith("v1.0.1 ready;"));
        }
        finally
        {
            mod.OnDeinitializeMelon();
            OcPeerObserverHold.Probe.Value = null;
            OrganizedCrimeLog.DiagnosticSink = savedDiagnostic;
            OrganizedCrimeLog.FlushWarningSummaries = savedFlush;
            OrganizedCrimeLog.CommandResponse = savedResponse;
        }
    }
}
