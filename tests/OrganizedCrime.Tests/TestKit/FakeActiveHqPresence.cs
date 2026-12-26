using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeActiveHqPresence : IChapter3HqPresence
{
    public bool Chapter = true;
    public bool Inside;
    public bool ChapterActive => Chapter;
    public bool PlayerInsideHq => Inside;
}
