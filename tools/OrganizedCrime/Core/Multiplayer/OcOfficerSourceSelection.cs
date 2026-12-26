namespace OrganizedCrime.Core.Multiplayer;

/// <summary>Orders already-usable native IDs and retains scene-local source faults.</summary>
public sealed class OcOfficerSourceSelection
{
    private readonly HashSet<string> _faultedIds = new(StringComparer.Ordinal);

    public string? Select(IEnumerable<string> usableIds) => usableIds
        .GroupBy(id => id, StringComparer.Ordinal)
        .Where(group => group.Count() == 1 && !_faultedIds.Contains(group.Key))
        .Select(group => group.Key)
        .OrderBy(id => string.Equals(id, "officergreen", StringComparison.Ordinal) ? 0 : 1)
        .ThenBy(id => id, StringComparer.Ordinal)
        .FirstOrDefault();

    public void Fault(string sourceId) => _faultedIds.Add(sourceId);
    public void Reset() => _faultedIds.Clear();
}
