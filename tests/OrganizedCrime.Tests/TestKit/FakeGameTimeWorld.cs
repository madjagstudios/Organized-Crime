using OrganizedCrime.Model;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;

namespace OrganizedCrime.Tests.TestKit;

// Unconfigured calls throw. Handlers opt into only the capability a scenario exercises.
internal sealed class FakeGameTimeWorld : IGameTimeWorld
{
    public delegate Release1SmallCourtesyWorldReadStatus TryReadContextCallback(out Release1StoryHostContextSnapshot context);
    public TryReadContextCallback? TryReadContextHandler { get; set; }
    public Release1SmallCourtesyWorldReadStatus TryReadContext(out Release1StoryHostContextSnapshot context)
    {
        if (TryReadContextHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryReadContextHandler(out context);
    }

    public delegate Release1SmallCourtesyWorldReadStatus TryReadCanonicalTotalMinutesCallback(out double totalMinutes);
    public TryReadCanonicalTotalMinutesCallback? TryReadCanonicalTotalMinutesHandler { get; set; }
    public Release1SmallCourtesyWorldReadStatus TryReadCanonicalTotalMinutes(out double totalMinutes)
    {
        if (TryReadCanonicalTotalMinutesHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryReadCanonicalTotalMinutesHandler(out totalMinutes);
    }
}
