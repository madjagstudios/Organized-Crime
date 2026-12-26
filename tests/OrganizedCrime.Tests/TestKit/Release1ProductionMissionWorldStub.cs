using OrganizedCrime.Model;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;

namespace OrganizedCrime.Tests.TestKit;

// Shared strict world stub; overrides and exceptions are characterized in OC-157.
internal abstract class Release1ProductionMissionWorldStub : IProductionActivityMissionWorld
{
    private FakeGameTimeWorld GameTime { get; } = new();

        public abstract Release1SmallCourtesyWorldReadStatus TryReadProductionActivity(out Release1ProductionActivitySnapshot activity);
        public Release1SmallCourtesyWorldReadStatus TryReadContext(out Release1StoryHostContextSnapshot context) => GameTime.TryReadContext(out context);
        public virtual Release1SmallCourtesyWorldReadStatus TryReadCanonicalTotalMinutes(out double totalMinutes) => GameTime.TryReadCanonicalTotalMinutes(out totalMinutes);

}
