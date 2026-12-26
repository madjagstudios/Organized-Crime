using System.Runtime.CompilerServices;

namespace OrganizedCrime.Runtime.Multiplayer;

// No native type references or initialization on the Mod constructor path.
internal static class OcPeerHoldStartup
{
    internal static OcPeerAdmissionHost Admission { get; } = new();
    internal static void Initialize(Action<string> warn) => Admission.Initialize(RegisterAndSelfTest, warn);

    // JIT/type-load failures stay inside Admission.Initialize's try boundary.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool RegisterAndSelfTest() => OcPeerObserverHold.RegisterAndSelfTest();
}
