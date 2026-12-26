using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

internal sealed class FakeUnboundChapter3Repository : IChapter3Repository
{
    public Chapter3StoreLoadResult Load() =>
        new(true, Chapter3StoreLoadStatus.Empty, Chapter3SaveEnvelope.CreateEmpty(), Chapter3StoreFailureReason.None, "Fake empty sidecar.");

    public Chapter3StoreUpdateResult Update(Chapter3State? state) =>
        new(true, Chapter3StoreUpdateStatus.Updated, null, Chapter3StoreFailureReason.None, "Fake stored.");
}
