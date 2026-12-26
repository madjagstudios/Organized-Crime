using OrganizedCrime.Model;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;

namespace OrganizedCrime.Tests.TestKit;

// Unconfigured calls throw. Handlers opt into only the capability a scenario exercises.
internal sealed class FakeProductCatalogWorld : IProductCatalogWorld
{
    public delegate Release1SmallCourtesyWorldReadStatus TryReadProductsCallback(out IReadOnlyList<Release1SmallCourtesyProductCandidate> products);
    public TryReadProductsCallback? TryReadProductsHandler { get; set; }
    public Release1SmallCourtesyWorldReadStatus TryReadProducts(out IReadOnlyList<Release1SmallCourtesyProductCandidate> products)
    {
        if (TryReadProductsHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryReadProductsHandler(out products);
    }

    public delegate Release1SmallCourtesyWorldReadStatus TryReadDeadDropsCallback(out IReadOnlyList<Release1SmallCourtesyDropCandidate> drops);
    public TryReadDeadDropsCallback? TryReadDeadDropsHandler { get; set; }
    public Release1SmallCourtesyWorldReadStatus TryReadDeadDrops(out IReadOnlyList<Release1SmallCourtesyDropCandidate> drops)
    {
        if (TryReadDeadDropsHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryReadDeadDropsHandler(out drops);
    }

    public delegate Release1SmallCourtesyWorldReadStatus TryReadPackagingCallback(Release1SmallCourtesyPackageKind kind, out Release1SmallCourtesyPackagingCandidate packaging);
    public TryReadPackagingCallback? TryReadPackagingHandler { get; set; }
    public Release1SmallCourtesyWorldReadStatus TryReadPackaging(Release1SmallCourtesyPackageKind kind, out Release1SmallCourtesyPackagingCandidate packaging)
    {
        if (TryReadPackagingHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryReadPackagingHandler(kind, out packaging);
    }
}
