using OrganizedCrime.Model;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;

namespace OrganizedCrime.Tests.TestKit;

// Shared strict world stub; overrides and exceptions are characterized in OC-157.
internal abstract class Release1ProductionOnlyWorld : IProductionActivityWorld
{


        public abstract Release1SmallCourtesyWorldReadStatus TryReadProductionActivity(out Release1ProductionActivitySnapshot activity);

}
