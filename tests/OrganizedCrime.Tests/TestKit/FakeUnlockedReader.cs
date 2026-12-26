using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeUnlockedReader : IRelease1PostBenziesUnlockReader
{
    private readonly Release1StoryHostContextSnapshot _context;
    public FakeUnlockedReader(Release1StoryHostContextSnapshot context) => _context = context;
    public Release1PostBenziesUnlockReadStatus TryRead(out Release1PostBenziesUnlockSnapshot snapshot)
    {
        snapshot = new(_context, Release1CartelStatus.Defeated);
        return Release1PostBenziesUnlockReadStatus.Unlocked;
    }
}
