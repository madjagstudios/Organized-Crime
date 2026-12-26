namespace OrganizedCrime.Runtime.Multiplayer;

internal static class OcPeerMatchPolicy
{
    // A candidate namespace, never a claim of global reservation. The boundary
    // checks all four live maps before choosing and checks foreign members again.
    internal static bool IsHqLocker(string? guid) =>
        Guid.TryParse(guid, out var id) && Model.SyndicateHqStorageContract.Definitions.Any(d => d.Guid == id);

    internal static int SelectUnused(Func<int, bool> used)
    {
        for (var i = 0; i < 16; i++)
        {
            var candidate = 0x4F4300B9 + i;
            if (!used(candidate)) return candidate;
        }
        throw new InvalidOperationException("No unused OC match candidate.");
    }
    internal static void Join(Action add, Func<bool> contains, Action rebuild, Action remove)
    {
        try
        {
            add();
            if (!contains()) throw new InvalidOperationException("OC match add did not read back.");
            rebuild();
        }
        catch
        {
            // Add itself may mutate before throwing. Revoke even in that case.
            Leave(remove, contains, rebuild);
            throw;
        }
    }
    internal static void Leave(Action remove, Func<bool> contains, Action rebuild)
    {
        remove();
        if (contains()) throw new InvalidOperationException("OC match removal did not read back.");
        rebuild();
    }
}
