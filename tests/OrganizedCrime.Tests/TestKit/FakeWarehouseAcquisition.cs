using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeWarehouseAcquisition : IChapter3WarehouseAcquisition
{
    public bool Owned { get; set; }
    public bool Settled { get; set; } = true;
    public bool CanAcquireValue { get; set; } = true;
    public bool AcquireResult { get; set; } = true;
    public List<string> Calls { get; } = new();

    public bool IsOwned() => Owned;
    public bool IsOwnershipSettled() => Settled;
    public bool CanAcquire() => CanAcquireValue;

    public bool TryAcquire()
    {
        Calls.Add("acquire");
        if (AcquireResult)
            Owned = true;
        return AcquireResult;
    }
}
