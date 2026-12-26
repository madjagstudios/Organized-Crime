// State that outlives the composition root: the two once-a-second timers and the QA toggles. The root
// is discarded on teardown, so the mod keeps this object and hands it to each new root.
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
