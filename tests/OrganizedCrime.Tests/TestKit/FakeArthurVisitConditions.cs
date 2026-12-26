using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeArthurVisitConditions : IChapter3ArthurVisitConditions
{
    public bool Readable = true;
    public bool OnFoot = true;
    public bool Outdoors = true;
    public bool Clear = true;
    public string Detail = "on foot, outdoors, clear of pursuit";

    public bool TryRead(out Chapter3ArthurVisitConditions conditions)
    {
        conditions = new Chapter3ArthurVisitConditions(OnFoot, Outdoors, Clear, Detail);
        return Readable;
    }
}
