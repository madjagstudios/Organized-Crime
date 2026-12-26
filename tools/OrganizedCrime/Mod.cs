using MelonLoader;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Multiplayer;
using OrganizedCrime.Runtime.Composition;

[assembly: MelonInfo(
    typeof(OrganizedCrime.OrganizedCrimeMod),
    "Organized Crime",
    "3.1.0",
    "MadJag Studios")]

namespace OrganizedCrime;

// OC-151: the mod shell is a thin composition publisher. OnInitializeMelon keeps the
// duplicate-init guard, publishes the root before Build (so a mid-build throw leaves
// partial state visible exactly like the old partially assigned fields), and builds.
// Update, GUI and teardown delegate through the root, null-safe like the old fields.
// The lifetime object survives teardown, preserving the timer accumulators and QA toggles
// across a later reinit exactly like the old MelonMod fields.
public sealed class OrganizedCrimeMod : MelonMod
{
    private bool _initialized;
    private OcCompositionRoot? _root;
    private OcLoggingPolicy? _logging;
    private readonly OcCompositionLifetime _lifetime = new();

    public override void OnInitializeMelon()
    {
        if (_initialized)
        {
            LoggerInstance.Warning("duplicate initialization was ignored.");
            return;
        }
        _initialized = true;
        var logging = new OcLoggingPolicy(
            LoggerInstance.Msg,
            LoggerInstance.Warning);
        _logging = logging;
        OrganizedCrimeLog.DiagnosticSink = logging.Diagnostic;
        OrganizedCrimeLog.FlushWarningSummaries = logging.FlushWarningSummaries;
        OrganizedCrimeLog.CommandResponse = logging.CommandResponse;
        OcPeerHoldStartup.Initialize(logging.Warning);
        OcPeerBroadcastStartup.Initialize(logging.Warning);
        var root = new OcCompositionRoot(
            new MelonEngineAdapters(HarmonyInstance, logging.Warning, enabled => logging.DiagnosticsEnabled = enabled),
            logging.Information,
            logging.Warning,
            _lifetime);
        _root = root;
        root.Build();
        _lifetime.CheckNativeContracts(logging.Information, logging.Warning);
        logging.Startup(Info.Version, OcPeerHoldStartup.Admission.HoldAvailable ? "OC peer hold available (self-test passed at startup)." : null);
    }

    public override void OnDeinitializeMelon()
    {
        TeardownAndFlush(() =>
        {
            _root?.Teardown();
        }, _logging, message => LoggerInstance.Error(message), () =>
        {
            OcPeerHoldStartup.DisableHold();
            _root = null;
            _logging = null;
            _initialized = false;
        });
    }

    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        if (!_initialized || _logging is null || !string.Equals(sceneName, "Main", StringComparison.Ordinal)) return;
        OcPeerHoldStartup.RetryAtSceneLoad(_logging.Information, _logging.Warning);
        _root?.Lifecycle.HandleMainScene();
    }

    public override void OnUpdate() => _root?.Lifecycle.Update();

    public override void OnGUI() => _root?.Lifecycle.OnGUI();

    // Flush even after a root failure; always release shell state. Exception.ToString
    // retains the type and stack, and rethrow preserves exception visibility.
    private static void TeardownAndFlush(Action teardown, OcLoggingPolicy? logging, Action<string> error, Action reset)
    {
        try
        {
            teardown();
        }
        catch (Exception exception)
        {
            error($"teardown failed: {exception}");
            throw;
        }
        finally
        {
            try
            {
                logging?.FlushWarningSummaries();
            }
            catch (Exception exception)
            {
                error($"teardown warning-summary flush failed: {exception}");
                throw;
            }
            finally
            {
                reset();
            }
        }
    }
}
