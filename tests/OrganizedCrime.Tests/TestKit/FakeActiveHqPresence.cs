using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

internal sealed class FakeActiveHqPresence : IChapter3HqPresence
{
    public bool Chapter = true;
    public bool Inside;
    public bool ChapterActive => Chapter;
    public bool PlayerInsideHq => Inside;
}
