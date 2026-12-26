using OrganizedCrime.Model;
using OrganizedCrime.Persistence;

namespace OrganizedCrime.Runtime;

// OC-208: independent observations for Vince's assignment. The weekly
// demand owns its own baseline, eligibility list and locker transactions.
internal sealed class Chapter4Production
{
    private (string Player, long Revision, string Product, int Produced) _expected;
    private IReadOnlyList<Chapter3DemandStationSnapshot>? _previous;
    private int _pending;

    internal void Reset()
    {
        _expected = default;
        _previous = null;
        _pending = 0;
    }

    internal bool Poll(Chapter4Session session, Chapter4SaveEnvelope saved, IChapter3ProductionDemandWorld world)
    {
        if (saved.Story.Stage != Chapter4Stage.Finale || saved.AcknowledgedRevision != saved.Story.Revision ||
            saved.Dock?.Order is not { Visited: true } order || string.IsNullOrWhiteSpace(order.ProductId) ||
            order.Produced >= order.Quantity)
        {
            Reset();
            return false;
        }

        var key = (saved.PlayerId, saved.Story.Revision, order.ProductId, order.Produced);
        if (key != _expected) Reset();
        IReadOnlyList<Chapter3DemandStationSnapshot> current;
        try
        {
            if (world.TryReadWarehouseStations(out current) != Release1SmallCourtesyWorldReadStatus.Ready ||
                current is null)
            {
                Reset();
                return false;
            }
        }
        catch (Exception)
        {
            Reset();
            return false;
        }

        var gain = Chapter3DemandCounter.Process(_previous, current, order.ProductId, null).FreshGain;
        _previous = current;
        _expected = key;
        // Advance the baseline even if saving fails. Retry only the observed
        // units while the same attempt still has the same saved progress.
        if (gain > 0) _pending += Math.Min(gain, order.Quantity - order.Produced - _pending);
        if (_pending == 0 || !session.RecordProduction(saved.Story.Revision, order.ProductId, _pending))
            return false;

        _expected.Produced += _pending;
        _pending = 0;
        return true;
    }
}
