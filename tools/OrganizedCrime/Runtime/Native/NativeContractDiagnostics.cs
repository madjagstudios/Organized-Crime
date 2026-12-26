namespace OrganizedCrime.Runtime.Native;

// Per-mod-lifetime guard, deliberately not a static initializer. The catalog factory
// must be invoked inside this boundary: a missing interop Type can fail before Verify.
public sealed class NativeContractDiagnostics
{
    private int _ran;

    public void RunOnce(Func<IEnumerable<NativeContractSet>> catalog, Action<string> log, Action<string> warn)
    {
        if (System.Threading.Interlocked.Exchange(ref _ran, 1) != 0) return;
        try
        {
            var report = NativeContractCheck.VerifySets(catalog());
            if (report.Warnings.Count == 0)
                Write(log, $"native contract: {report.OkCount} ok");
            else
                foreach (var warning in report.Warnings) Write(warn, warning);
        }
        catch (Exception ex)
        {
            Write(warn, $"native contract: catalog / construction: {ex.GetType().Name}: {ex.Message}");
        }
    }

    internal static void Write(Action<string> sink, string message)
    {
        try { sink(message); }
        catch { /* Diagnostics must never disable the mod, including a failing logger. */ }
    }
}
