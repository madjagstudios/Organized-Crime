using OrganizedCrime.Model;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;

namespace OrganizedCrime.Tests.TestKit;

// Unconfigured calls throw. Handlers opt into only the capability a scenario exercises.
internal sealed class FakeLockdownWorld : ILockdownWorld
{
    public delegate Release1SmallCourtesyWorldMutationStatus TryEngageLockdownCallback(out string reason);
    public TryEngageLockdownCallback? TryEngageLockdownHandler { get; set; }
    public Release1SmallCourtesyWorldMutationStatus TryEngageLockdown(out string reason)
    {
        if (TryEngageLockdownHandler is null)
        {
            reason = string.Empty;
            throw new NotSupportedException();
        }
        return TryEngageLockdownHandler(out reason);
    }

    public delegate Release1SmallCourtesyWorldMutationStatus TryReleaseLockdownCallback(out string reason);
    public TryReleaseLockdownCallback? TryReleaseLockdownHandler { get; set; }
    public Release1SmallCourtesyWorldMutationStatus TryReleaseLockdown(out string reason)
    {
        if (TryReleaseLockdownHandler is null)
        {
            reason = string.Empty;
            throw new NotSupportedException();
        }
        return TryReleaseLockdownHandler(out reason);
    }
}
