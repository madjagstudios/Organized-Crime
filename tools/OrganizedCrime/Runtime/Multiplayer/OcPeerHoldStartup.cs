using System.Runtime.CompilerServices;

namespace OrganizedCrime.Runtime.Multiplayer;

// No native type references or initialization on the Mod constructor path.
internal static class OcPeerHoldStartup
{
    private static bool _retryPending;
    internal static OcPeerAdmissionHost Admission { get; } = new();

    internal static void Initialize(Action<string> warn)
    {
        _retryPending = false;
        // Melon initializes in Bootstrap, before the game's NetworkManager.
        // Stay closed until Main rather than reporting a false startup failure.
        try
        {
            if (!OcPeerObserverHold.ManagerAvailable)
            {
                Admission.Reset();
                Admission.DisableHold();
                _retryPending = true;
                return;
            }
        }
        catch (Exception) { /* The diagnostic probe below owns native failures. */ }
        Attempt("startup", warn);
        _retryPending = !Admission.HoldAvailable;
    }

    // Called before peer start and every OC load-complete/preparation participant.
    // Spend the retry before invoking native code, so failure/re-entry cannot loop.
    internal static void RetryAtSceneLoad(Action<string> info, Action<string> warn)
    {
        if (!_retryPending) return;
        _retryPending = false;
        Attempt("scene load", warn);
        if (Admission.HoldAvailable)
        {
            try { info("OC peer hold available (self-test passed at scene load)."); }
            catch (Exception) { }
        }
    }

    // Teardown or another native failure must not be undone by this retry.
    internal static void DisableHold()
    {
        _retryPending = false;
        Admission.DisableHold();
    }

    private static void Attempt(string phase, Action<string> warn) =>
        Admission.Initialize(RegisterAndSelfTest, message => warn(message + " Attempt: " + phase + "."), startupDiagnostics: true);

    // JIT/type-load failures stay inside Admission.Initialize's try boundary.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool RegisterAndSelfTest()
    {
        OcPeerObserverHold.PrimeWrapperTypes();
        return OcPeerObserverHold.RegisterAndSelfTest();
    }
}
