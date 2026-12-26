using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Multiplayer;
using Xunit;

namespace OrganizedCrime.ModShell.Tests;

[Collection("OC-185 native session")]
public sealed class Oc185PeerHoldStartupTests
{
    [Fact]
    public void Oc199_bootstrap_without_manager_defers_one_probe_and_does_not_report_failure()
    {
        var warnings = new List<string>();
        var calls = 0;
        OcPeerObserverHold.Probe.Value = () => { calls++; return true; };
        try
        {
            OcPeerObserverHold.ManagerAvailable = false;
            OcPeerHoldStartup.Initialize(warnings.Add);
            Assert.False(OcPeerHoldStartup.Admission.HoldAvailable);
            Assert.Equal(0, calls);
            OcPeerObserverHold.ManagerAvailable = true;
            OcPeerHoldStartup.RetryAtSceneLoad(_ => { }, warnings.Add);
            OcPeerHoldStartup.RetryAtSceneLoad(_ => { }, warnings.Add);
            Assert.True(OcPeerHoldStartup.Admission.HoldAvailable);
            Assert.Equal(1, calls);
            Assert.Empty(warnings);
        }
        finally
        {
            OcPeerObserverHold.ManagerAvailable = true;
            OcPeerObserverHold.Probe.Value = null;
            OcPeerHoldStartup.DisableHold();
        }
    }

    [Fact]
    public void Oc185_retry_cannot_revive_hold_after_broadcast_startup_failure()
    {
        var calls = 0;
        OcPeerObserverHold.Probe.Value = () => ++calls > 1;
        OcHelloBroadcast.Probe.Value = () => throw new TypeLoadException("broadcast unavailable");
        try
        {
            OcPeerHoldStartup.Initialize(_ => { });
            OcPeerBroadcastStartup.Initialize(_ => { });
            OcPeerHoldStartup.RetryAtSceneLoad(_ => { }, _ => { });
            Assert.Equal(1, calls);
            Assert.False(OcPeerHoldStartup.Admission.HoldAvailable);
        }
        finally
        {
            OcPeerObserverHold.Probe.Value = null;
            OcHelloBroadcast.Probe.Value = null;
            OcPeerHoldStartup.DisableHold();
        }
    }

    [Fact]
    public void Oc185_real_shell_retries_on_first_main_scene_only_and_cancels_on_teardown()
    {
        var savedDiagnostic = OrganizedCrimeLog.DiagnosticSink;
        var savedFlush = OrganizedCrimeLog.FlushWarningSummaries;
        var savedResponse = OrganizedCrimeLog.CommandResponse;
        var calls = 0;
        OcPeerObserverHold.Probe.Value = () => ++calls > 1;
        var mod = new OrganizedCrimeMod();
        try
        {
            mod.OnSceneWasLoaded(1, "Main");
            Assert.Equal(0, calls);
            mod.OnInitializeMelon();
            Assert.False(OcPeerHoldStartup.Admission.HoldAvailable);
            mod.OnSceneWasLoaded(0, "Menu");
            Assert.Equal(1, calls);
            mod.OnSceneWasLoaded(1, "Main");
            Assert.Equal(2, calls);
            Assert.True(OcPeerHoldStartup.Admission.HoldAvailable);
            Assert.Contains("OC peer hold available (self-test passed at scene load).", mod.LoggerInstance.Information);
            mod.OnSceneWasLoaded(1, "Main");
            Assert.Equal(2, calls);
            mod.OnDeinitializeMelon();
            mod.OnSceneWasLoaded(1, "Main");
            Assert.Equal(2, calls);
            Assert.False(OcPeerHoldStartup.Admission.HoldAvailable);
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

    [Fact]
    public void Oc185_primes_before_registration_and_keeps_hold_false_during_both()
    {
        var calls = new List<string>();
        OcPeerObserverHold.PrimeProbe.Value = () =>
        {
            Assert.False(OcPeerHoldStartup.Admission.HoldAvailable);
            calls.Add("prime");
        };
        OcPeerObserverHold.Probe.Value = () =>
        {
            Assert.False(OcPeerHoldStartup.Admission.HoldAvailable);
            calls.Add("register and self-test");
            return true;
        };
        try
        {
            OcPeerHoldStartup.Initialize(_ => { });
            Assert.Equal(new[] { "prime", "register and self-test" }, calls);
            Assert.True(OcPeerHoldStartup.Admission.HoldAvailable);
        }
        finally
        {
            OcPeerObserverHold.PrimeProbe.Value = null;
            OcPeerObserverHold.Probe.Value = null;
            OcPeerHoldStartup.Admission.DisableHold();
        }
    }

    [Theory]
    [InlineData("prime", true)]
    [InlineData("register", true)]
    [InlineData("false", true)]
    [InlineData("prime", false)]
    [InlineData("register", false)]
    [InlineData("false", false)]
    public void Oc185_failed_startup_retries_once_and_publishes_only_after_pass(string failure, bool retryPasses)
    {
        var primes = 0;
        var registers = 0;
        var warnings = new List<string>();
        var information = new List<string>();
        OcPeerObserverHold.PrimeProbe.Value = () =>
        {
            primes++;
            Assert.False(OcPeerHoldStartup.Admission.HoldAvailable);
            if (failure == "prime" && (primes == 1 || !retryPasses))
                throw new InvalidOperationException("NativeClassPtr is zero: NetworkObject");
        };
        OcPeerObserverHold.Probe.Value = () =>
        {
            registers++;
            Assert.False(OcPeerHoldStartup.Admission.HoldAvailable);
            if (primes == 1 || !retryPasses)
            {
                if (failure == "register") throw new TypeLoadException("registration failed");
                return false;
            }
            return true;
        };
        try
        {
            OcPeerHoldStartup.Initialize(warnings.Add);
            Assert.False(OcPeerHoldStartup.Admission.HoldAvailable);
            Assert.Single(warnings);
            Assert.Contains("Attempt: startup.", warnings[0]);
            OcPeerHoldStartup.RetryAtSceneLoad(information.Add, warnings.Add);
            Assert.Equal(2, primes);
            Assert.Equal(failure == "prime" ? (retryPasses ? 1 : 0) : 2, registers);
            Assert.Equal(retryPasses, OcPeerHoldStartup.Admission.HoldAvailable);
            Assert.Equal(retryPasses ? 1 : 2, warnings.Count);
            if (retryPasses) Assert.Contains("OC peer hold available (self-test passed at scene load).", information);
            else
            {
                Assert.Empty(information);
                Assert.Contains("Attempt: scene load.", warnings[1]);
            }
            // A second scene load cannot spend another retry, including after failure.
            OcPeerHoldStartup.RetryAtSceneLoad(information.Add, warnings.Add);
            Assert.Equal(2, primes);
        }
        finally
        {
            OcPeerObserverHold.PrimeProbe.Value = null;
            OcPeerObserverHold.Probe.Value = null;
            OcPeerHoldStartup.Admission.DisableHold();
        }
    }

    [Fact]
    public void Oc185_shutdown_cancels_retry_and_reinitialization_rearms_it()
    {
        var calls = 0;
        OcPeerObserverHold.Probe.Value = () => { calls++; return false; };
        try
        {
            OcPeerHoldStartup.Initialize(_ => { });
            OcPeerHoldStartup.DisableHold();
            OcPeerHoldStartup.RetryAtSceneLoad(_ => { }, _ => { });
            Assert.Equal(1, calls);
            OcPeerHoldStartup.Initialize(_ => { });
            OcPeerHoldStartup.RetryAtSceneLoad(_ => { }, _ => { });
            Assert.Equal(3, calls);
            Assert.False(OcPeerHoldStartup.Admission.HoldAvailable);
        }
        finally
        {
            OcPeerObserverHold.Probe.Value = null;
            OcPeerHoldStartup.DisableHold();
        }
    }

    [Fact]
    public void Oc185_successful_startup_does_not_retry_even_if_attachment_later_disables_hold()
    {
        var calls = 0;
        OcPeerObserverHold.Probe.Value = () => { calls++; return true; };
        try
        {
            OcPeerHoldStartup.Initialize(_ => { });
            OcPeerHoldStartup.Admission.DisableHold();
            OcPeerHoldStartup.RetryAtSceneLoad(_ => throw new Exception("unexpected receipt"), _ => { });
            Assert.Equal(1, calls);
            Assert.False(OcPeerHoldStartup.Admission.HoldAvailable);
        }
        finally { OcPeerObserverHold.Probe.Value = null; }
    }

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
