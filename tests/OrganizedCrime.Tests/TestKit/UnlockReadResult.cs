using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

internal readonly record struct UnlockReadResult(
    Release1PostBenziesUnlockReadStatus Status,
    Release1PostBenziesUnlockSnapshot Snapshot);
