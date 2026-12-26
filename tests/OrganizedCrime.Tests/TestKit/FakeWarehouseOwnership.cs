using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

internal sealed class FakeWarehouseOwnership : IChapter3WarehouseOwnership
{
    public bool Owned { get; set; }
    public bool IsOwned() => Owned;
}
