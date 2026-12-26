using OrganizedCrime.Runtime.Native;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class NativeLiveProbeReaderContractTests
{
    [Fact]
    public void Oc156_deferred_probe_factory_performs_no_native_read()
    {
        var probes = NativeLiveProbeReaders.Create().ToArray();
        Assert.Equal(new[] { "Player.Local", "Player.Local.CrimeData.TimeSinceSighted" }, probes.Select(p => p.Name));
        Assert.All(probes, probe => Assert.NotNull(probe.Read));
    }

    [Fact]
    public void Oc156_live_probe_getters_match_referenced_metadata()
    {
        var contracts = NativeLiveProbeReaders.Contracts;
        Assert.Equal(3, contracts.Count);
        var report = NativeContractCheck.Verify(contracts);
        Assert.True(report.Warnings.Count == 0, string.Join(Environment.NewLine, report.Warnings));
        Assert.Equal(contracts.Count, report.OkCount);
    }
}
