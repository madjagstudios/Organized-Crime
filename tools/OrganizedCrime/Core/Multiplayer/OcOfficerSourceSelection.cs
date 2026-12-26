namespace OrganizedCrime.Core.Multiplayer;

/// <summary>Orders already-usable native IDs and retains scene-local source faults.</summary>
public sealed class OcOfficerSourceSelection
{
    private readonly HashSet<string> _faultedIds = new(StringComparer.Ordinal);

    // Both 0.4.9f5 peers have this authored NPC even when their stations
    // report different duty rosters. Only this exact scene object can be
    // copied while dormant. A spawned clone has SceneId zero.
    public static bool IsSceneTemplate(string? id, ulong sceneId) =>
        id == "officer_bailey" && sceneId == 1693455147191399215UL;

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
