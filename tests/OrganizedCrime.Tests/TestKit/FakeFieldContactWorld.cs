using OrganizedCrime.Model;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;

namespace OrganizedCrime.Tests.TestKit;

// Unconfigured calls throw. Handlers opt into only the capability a scenario exercises.
internal sealed class FakeFieldContactWorld : IFieldContactWorld
{
    public delegate Release1SmallCourtesyWorldMutationStatus TryParkFieldContactCallback(string contactId, out string reason);
    public TryParkFieldContactCallback? TryParkFieldContactHandler { get; set; }
    public Release1SmallCourtesyWorldMutationStatus TryParkFieldContact(string contactId, out string reason)
    {
        if (TryParkFieldContactHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryParkFieldContactHandler(contactId, out reason);
    }

    public delegate Release1SmallCourtesyWorldMutationStatus TryUnparkFieldContactCallback(string contactId, float aheadMetres, out string reason);
    public TryUnparkFieldContactCallback? TryUnparkFieldContactHandler { get; set; }
    public Release1SmallCourtesyWorldMutationStatus TryUnparkFieldContact(string contactId, float aheadMetres, out string reason)
    {
        if (TryUnparkFieldContactHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryUnparkFieldContactHandler(contactId, aheadMetres, out reason);
    }

    public delegate Release1SmallCourtesyWorldMutationStatus TryDespawnFieldContactCallback(string contactId, out string reason);
    public TryDespawnFieldContactCallback? TryDespawnFieldContactHandler { get; set; }
    public Release1SmallCourtesyWorldMutationStatus TryDespawnFieldContact(string contactId, out string reason)
    {
        if (TryDespawnFieldContactHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryDespawnFieldContactHandler(contactId, out reason);
    }

    public delegate Release1SmallCourtesyWorldMutationStatus TryProvokeFieldContactCallback(string contactId, out string reason);
    public TryProvokeFieldContactCallback? TryProvokeFieldContactHandler { get; set; }
    public Release1SmallCourtesyWorldMutationStatus TryProvokeFieldContact(string contactId, out string reason)
    {
        if (TryProvokeFieldContactHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryProvokeFieldContactHandler(contactId, out reason);
    }

    public delegate Release1SmallCourtesyWorldReadStatus TryReadFieldContactCallback(string contactId, out Release1FieldContactSnapshot snapshot);
    public TryReadFieldContactCallback? TryReadFieldContactHandler { get; set; }
    public Release1SmallCourtesyWorldReadStatus TryReadFieldContact(string contactId, out Release1FieldContactSnapshot snapshot)
    {
        if (TryReadFieldContactHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryReadFieldContactHandler(contactId, out snapshot);
    }
}
