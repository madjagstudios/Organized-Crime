using OrganizedCrime.Model;

namespace OrganizedCrime.Runtime;

// Only the explicit Dock transfer surface belongs here. No general inventory,
// warehouse, employee or stash enumeration is available through this contract.
internal interface IChapter4CargoWorld
{
    bool Read(Chapter4Contract kind, out int units, out int free);
    Release1SmallCourtesyWorldMutationStatus Apply(Chapter4Contract kind, int delta);
}

internal sealed partial class Chapter4Session
{
    // The manifest and dedicated Dock stock share a save boundary. No wallet,
    // player inventory, family locker or external transfer is involved.
    internal bool MoveFreight(Chapter4Transfer kind, int units)
    {
        if (!Ready || _dock.Delivery != Chapter4Delivery.None || !_dock.Accounts.Owned || _dock.Trip is not { } trip) return false;
        var intent = new Chapter4CargoIntent(kind, units, _dock.Freight, _dock.StorageLimit - _dock.Freight);
        if (intent.ApplyTo(trip, _now) is not { } next) return false;
        return Commit(_dock with { Trip = next, Freight = _dock.Freight + intent.Delta });
    }

    internal bool Transfer(IChapter4CargoWorld world, Chapter4Transfer kind, int units)
    {
        if (!Ready || _dock.Delivery != Chapter4Delivery.None || _dock.Trip is not { } trip || _store.Load().Envelope != _view ||
            !world.Read(trip.Kind, out var before, out var free)) return false;
        var intent = new Chapter4CargoIntent(kind, units, before, free);
        if (intent.ApplyTo(trip, _now) is null || !Commit(_dock with { Cargo = intent })) return false;

        var reserved = new Chapter4Session(_store, _now);
        if (reserved._view is null || reserved._dock.Version != _dock.Version + 1 ||
            reserved._dock.Cargo != intent) return false;
        if (!world.Read(trip.Kind, out var check, out var room) || check != before || room < intent.Delta)
        {
            reserved.Save(Story, reserved._dock with { Cargo = null });
            return false;
        }
        if (_store.Load().Envelope != reserved._view) return false;
        var outcome = world.Apply(trip.Kind, intent.Delta);
        if (outcome is (Release1SmallCourtesyWorldMutationStatus.Rejected or Release1SmallCourtesyWorldMutationStatus.Unavailable) &&
            world.Read(trip.Kind, out var unchanged, out _) && unchanged == before)
            reserved.Save(Story, reserved._dock with { Cargo = null });
        return outcome == Release1SmallCourtesyWorldMutationStatus.Succeeded && reserved.ReconcileCargo(world);
    }

    internal bool ReconcileCargo(IChapter4CargoWorld world)
    {
        if (_view is null || _dock.Cargo is not { } intent || _dock.Trip is not { } trip ||
            _store.Load().Envelope != _view || !world.Read(trip.Kind, out var current, out _) ||
            current != intent.Before + intent.Delta || intent.ApplyTo(trip, _dock.Minute) is not { } next)
            return false;
        return Save(Story, _dock with { Cargo = null, Trip = next });
    }
}
