using OrganizedCrime.Runtime.Native;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class NativePoliceHqContractTests
{
    public static IEnumerable<object[]> Consumers()
    {
        yield return new object[] { "FishNetHostGate", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.FishNetHostGate) };
        yield return new object[] { "Il2CppChapter3CheckpointWorld", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.Il2CppChapter3CheckpointWorld) };
        yield return new object[] { "Il2CppOcPatrolNative", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.Il2CppOcPatrolNative) };
        yield return new object[] { "NativePoliceDispatchBoundary", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.NativePoliceDispatchBoundary) };
        yield return new object[] { "OcCheckpointSwapPatch", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.OcCheckpointSwapPatch) };
        yield return new object[] { "OcCheckpointSwapState", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.OcCheckpointSwapState) };
        yield return new object[] { "OcOfficerAttachmentCleanup", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.OcOfficerAttachmentCleanup) };
        yield return new object[] { "OcOfficerDiagnostics", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.OcOfficerDiagnostics) };
        yield return new object[] { "OcOfficerDutyBinder", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.OcOfficerDutyBinder) };
        yield return new object[] { "OcOfficerNativeLifetime", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.OcOfficerNativeLifetime) };
        yield return new object[] { "OcOfficerSpawner", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.OcOfficerSpawner) };
        yield return new object[] { "OcOfficerTemplateBuilder", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.OcOfficerTemplateBuilder) };
        yield return new object[] { "PoliceCustodyPatch", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.PoliceCustodyPatch) };
        yield return new object[] { "SyndicateHqDoorListenerRegistration", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.SyndicateHqDoorListenerRegistration) };
        yield return new object[] { "SyndicateHqDoorObserver", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.SyndicateHqDoorObserver) };
        yield return new object[] { "SyndicateHqHostContextAdapter", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.SyndicateHqHostContextAdapter) };
        yield return new object[] { "SyndicateHqInteriorRuntime", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.SyndicateHqInteriorRuntime) };
        yield return new object[] { "SyndicateHqNativePlayerTransport", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.SyndicateHqNativePlayerTransport) };
        yield return new object[] { "SyndicateHqNativeStorageBoundary", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.SyndicateHqNativeStorageBoundary) };
        yield return new object[] { "SyndicateHqRuntimeService", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.SyndicateHqRuntimeService) };
        yield return new object[] { "SyndicateHqStorageLoadContextAdapter", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.SyndicateHqStorageLoadContextAdapter) };
        yield return new object[] { "SyndicateHqStorageLoadPatch", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.SyndicateHqStorageLoadPatch) };
        yield return new object[] { "UnityLife", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.UnityLife) };
        yield return new object[] { "UnityNativeNavigationAdapter", new Func<IReadOnlyList<NativeContract>>(NativePoliceHqContracts.UnityNativeNavigationAdapter) };
    }

    [Theory]
    [MemberData(nameof(Consumers))]
    public void Oc156_police_hq_shapes_match_referenced_metadata(string consumer, Func<IReadOnlyList<NativeContract>> read)
    {
        var contracts = read();
        Assert.NotEmpty(contracts);
        Assert.All(contracts, contract => Assert.Equal(consumer, contract.Consumer));
        var report = NativeContractCheck.Verify(contracts);
        Assert.True(report.Warnings.Count == 0, string.Join(Environment.NewLine, report.Warnings));
        Assert.Equal(contracts.Count, report.OkCount);
    }
}