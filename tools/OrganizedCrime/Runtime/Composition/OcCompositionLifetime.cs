// OC-151: mod-instance lifetime state preserved across deinit/reinit. Base Mod.cs kept
// the two 1 Hz timer accumulators and the three QA toggle bools as MelonMod instance
// fields, so they survived OnDeinitializeMelon and a later OnInitializeMelon. The
// composition root is discarded on teardown, so the shell owns one lifetime object and
// passes it into each root; the fanout and QA keys read/write through it.
namespace OrganizedCrime.Runtime.Composition;

internal sealed class OcCompositionLifetime
{
    private Native.NativeContractDiagnostics? _nativeContracts;
    private Native.NativeLiveProbes? _nativeProbes;

    public void CheckNativeContracts(Action<string> log, Action<string> warn)
    {
        try { CheckNativeContractsCore(log, warn); }
        catch (Exception ex) { Native.NativeContractDiagnostics.Write(warn, $"native contract: initialization: {ex.GetType().Name}: {ex.Message}"); }
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private void CheckNativeContractsCore(Action<string> log, Action<string> warn) =>
        System.Threading.LazyInitializer.EnsureInitialized(ref _nativeContracts).RunOnce(CreateNativeCatalog, log, warn);

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static IEnumerable<Native.NativeContractSet> CreateNativeCatalog() => Native.NativeContractCatalog.Create();

    public void ReadNativeProbes(Func<IEnumerable<Native.NativeLiveProbe>> create, Action<string> log, Action<string> warn)
    {
        try { System.Threading.LazyInitializer.EnsureInitialized(ref _nativeProbes).RunOnce(create, log, warn); }
        catch (Exception ex) { Native.NativeContractDiagnostics.Write(warn, $"native probe: initialization: {ex.GetType().Name}: {ex.Message}"); }
    }

    public float EmergencyPollSeconds { get; set; }
    public float DemandPollSeconds { get; set; }
    public bool TheEnvelopeCashGateDumpNext { get; set; } = true;
    public bool TheEnvelopeClosetCashGateDumpNext { get; set; } = true;
    public bool KeepTheLightsOffProductionGateDumpNext { get; set; } = true;
}
