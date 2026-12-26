using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
/// <summary>Mirrors Release1ChiefWorldStub's own Chief-relevant subset exactly.</summary>
internal sealed class FakeChiefCompositionWorld : Release1ChiefWorldStub
{
    public float CashBalance { get; set; } = 100_000f;
    public double? TotalMinutes { get; set; } = 0d;
    public int DebitCalls { get; private set; }
    public float? LastDebitAmount { get; private set; }
    public Release1SmallCourtesyWorldMutationStatus DebitResult { get; set; } = Release1SmallCourtesyWorldMutationStatus.Succeeded;

    public override Release1SmallCourtesyWorldReadStatus TryReadCanonicalTotalMinutes(out double totalMinutes)
    {
        if (TotalMinutes is { } minutes) { totalMinutes = minutes; return Release1SmallCourtesyWorldReadStatus.Ready; }
        totalMinutes = 0d;
        return Release1SmallCourtesyWorldReadStatus.Unavailable;
    }

    public override Release1SmallCourtesyWorldReadStatus TryReadCashBalance(out float balance)
    {
        balance = CashBalance;
        return Release1SmallCourtesyWorldReadStatus.Ready;
    }

    public override Release1SmallCourtesyWorldMutationStatus TryDebitCashBalance(float amount)
    {
        DebitCalls++;
        LastDebitAmount = amount;
        if (DebitResult == Release1SmallCourtesyWorldMutationStatus.Succeeded) CashBalance += amount;
        return DebitResult;
    }

    public int EngageCalls { get; private set; }
    public int ReleaseCalls { get; private set; }
    public Release1SmallCourtesyWorldMutationStatus EngageResult { get; set; } = Release1SmallCourtesyWorldMutationStatus.Succeeded;
    public Release1SmallCourtesyWorldMutationStatus ReleaseResult { get; set; } = Release1SmallCourtesyWorldMutationStatus.Succeeded;
    public string EngageReason { get; set; } = string.Empty;
    public string ReleaseReason { get; set; } = string.Empty;

    public override Release1SmallCourtesyWorldMutationStatus TryEngageLockdown(out string reason)
    {
        EngageCalls++;
        reason = EngageReason;
        return EngageResult;
    }

    public override Release1SmallCourtesyWorldMutationStatus TryReleaseLockdown(out string reason)
    {
        ReleaseCalls++;
        reason = ReleaseReason;
        return ReleaseResult;
    }
}
