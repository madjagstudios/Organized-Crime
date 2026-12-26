using OrganizedCrime.Model;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;

namespace OrganizedCrime.Tests.TestKit;

// Unconfigured calls throw. Handlers opt into only the capability a scenario exercises.
internal sealed class FakeProductionActivityWorld : IProductionActivityWorld
{
    public delegate Release1SmallCourtesyWorldReadStatus TryReadProductionActivityCallback(out Release1ProductionActivitySnapshot activity);
    public TryReadProductionActivityCallback? TryReadProductionActivityHandler { get; set; }
    public Release1SmallCourtesyWorldReadStatus TryReadProductionActivity(out Release1ProductionActivitySnapshot activity)
    {
        if (TryReadProductionActivityHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryReadProductionActivityHandler(out activity);
    }
}
