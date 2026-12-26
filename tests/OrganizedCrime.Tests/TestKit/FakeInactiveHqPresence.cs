using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeInactiveHqPresence : IChapter3HqPresence
{
    public bool Chapter;
    public bool Inside;
    public bool ChapterActive => Chapter;
    public bool PlayerInsideHq => Inside;
}
