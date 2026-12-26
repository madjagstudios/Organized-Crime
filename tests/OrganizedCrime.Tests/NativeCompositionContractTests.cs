using OrganizedCrime.Runtime.Native;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class NativeCompositionContractTests
{
    [Theory]
    [InlineData("Chapter3Module")]
    [InlineData("MelonEngineAdapters")]
    [InlineData("IOcEngineAdapters")]
    [InlineData("IFishWarehousePropertyHost")]
    public void Oc156_composition_reads_events_and_transport_types_match(string consumer)
    {
        var contracts = consumer switch
        {
            "Chapter3Module" => NativeCompositionContracts.Chapter3Module(),
            "MelonEngineAdapters" => NativeCompositionContracts.MelonEngineAdapters(),
            "IOcEngineAdapters" => NativeCompositionContracts.IOcEngineAdapters(),
            _ => NativeCompositionContracts.IFishWarehousePropertyHost(),
        };
        Assert.NotEmpty(contracts);
        Assert.All(contracts, c => Assert.Equal(consumer, c.Consumer));
        var report = NativeContractCheck.Verify(contracts);
        Assert.True(report.Warnings.Count == 0, string.Join(Environment.NewLine, report.Warnings));
        Assert.Equal(contracts.Count, report.OkCount);
    }
}
