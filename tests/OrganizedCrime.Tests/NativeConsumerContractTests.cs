using OrganizedCrime.Runtime.Native;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class NativeConsumerContractTests
{
    [Theory]
    [InlineData("S1ApiChapter3WantedWriter")]
    [InlineData("S1ApiChapter3CurfewReader")]
    [InlineData("S1ApiChapter3PlayerExposureReader")]
    [InlineData("S1ApiChapter3PursuitHold")]
    [InlineData("S1ApiRelease1ProtectionCheckpointWorld")]
    [InlineData("FishWarehouseInteriorShellDefinition")]
    [InlineData("SyndicateHqIdentity")]
    public void Oc156_declared_consumer_shapes_match_referenced_assemblies(string consumer)
    {
        IReadOnlyList<NativeContract> contracts = consumer switch
        {
            "S1ApiChapter3WantedWriter" => NativeForcedWantedContracts.WantedWriter(),
            "S1ApiChapter3CurfewReader" => NativeForcedWantedContracts.CurfewReader(),
            "S1ApiChapter3PlayerExposureReader" => NativeForcedWantedContracts.ExposureReader(),
            "S1ApiChapter3PursuitHold" => NativeForcedWantedContracts.PursuitHold(),
            "S1ApiRelease1ProtectionCheckpointWorld" => NativeProtectionContracts.CheckpointWorld(),
            "FishWarehouseInteriorShellDefinition" => NativeModelNameContracts.WarehouseShell,
            "SyndicateHqIdentity" => NativeModelNameContracts.HqIdentity,
            _ => throw new ArgumentOutOfRangeException(nameof(consumer)),
        };
        Assert.NotEmpty(contracts);
        Assert.All(contracts, contract => Assert.Equal(consumer, contract.Consumer));
        var report = NativeContractCheck.Verify(contracts);
        Assert.True(report.Warnings.Count == 0, string.Join(Environment.NewLine, report.Warnings));
        Assert.Equal(contracts.Count, report.OkCount);
    }
}
