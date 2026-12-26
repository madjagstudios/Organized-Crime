namespace OrganizedCrime.Runtime.Native;

public sealed record NativeLiveProbe(string Name, Func<string> Read);

// Per-mod lifetime, read-only diagnostic. Consume the attempt before any factory,
// enumeration, reader or logger can fail; missing state never schedules a retry.
public sealed class NativeLiveProbes
{
    private int _ran;

    public void RunOnce(Func<IEnumerable<NativeLiveProbe>> create, Action<string> log, Action<string> warn)
    {
        if (System.Threading.Interlocked.Exchange(ref _ran, 1) != 0) return;
        try
        {
            foreach (var probe in create())
            {
                try
                {
                    var value = probe.Read();
                    NativeContractDiagnostics.Write(log, $"native probe: {probe.Name} = {value}");
                }
                catch (Exception ex)
                {
                    NativeContractDiagnostics.Write(warn, $"native probe: {probe.Name}: {ex.GetType().Name}: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            NativeContractDiagnostics.Write(warn, $"native probe: construction: {ex.GetType().Name}: {ex.Message}");
        }
    }
}