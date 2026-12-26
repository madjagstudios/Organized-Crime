using OrganizedCrime.Model;
using S1API.Quests;
using S1API.Quests.Constants;
using UnityEngine;

namespace OrganizedCrime.Runtime;

/// <summary>
/// The Keep the Lights Off quest rendered through S1API. Structurally identical to
/// <see cref="Release1ShortNoticeQuest"/>, except this quest's one entry never carries a marker, at
/// any stage: nothing is ever selected at any dead drop or HQ closet for this mission (Decision 13),
/// so <see cref="Release1DesiredEntry.Marker"/> is always null in every plan Task 6 builds for it, and
/// <see cref="ApplyEntry"/> clears its POI through <see cref="QuestEntry.ClearPOI"/> while
/// preserving the desired journal entry state. Located through
/// <c>QuestManager.GetQuestByName</c>, which matches the quest's (get-only, abstract)
/// <see cref="Title"/>; <see cref="DisplayTitle"/> doubles as both the player-facing title and the
/// S1API lookup key for this quest.
/// </summary>
public sealed class Release1KeepTheLightsOffQuest : Quest
{
    public static IReadOnlyList<Native.NativeContract> Contracts => Native.NativeStoryContracts.Release1KeepTheLightsOffQuest();

    public const string DisplayTitle = "Keep the Lights Off";

    private readonly QuestEntry[] _entries;

    public Release1KeepTheLightsOffQuest()
    {
        var placeholder = Release1PlayerCopy.Normalize(DisplayTitle);
        _entries = new[] { AddEntry(placeholder, (Vector3?)null) };
    }

    protected override string Title => Release1PlayerCopy.Normalize(DisplayTitle);

    protected override string Description => Release1PlayerCopy.Normalize(DisplayTitle);

    /// <summary>
    /// Projects a desired plan onto the tracked entry: title, POI, and Begin/Complete/SetState. The
    /// desired entry count must match the quest's native entry count exactly (fixed at construction,
    /// one); a mismatch throws rather than silently dropping extra entries or leaving missing ones at
    /// their placeholder state, so the boundary's catch-all maps it to a logged, reported failure
    /// instead of a silent partial projection.
    /// </summary>
    public void Project(Release1DesiredQuest quest)
    {
        ArgumentNullException.ThrowIfNull(quest);
        if (quest.Entries.Count != _entries.Length)
            throw new InvalidOperationException(
                $"Release 1 Keep the Lights Off quest desired entry count ({quest.Entries.Count}) does not match the quest's native entry count ({_entries.Length}).");

        for (var i = 0; i < _entries.Length; i++)
            ApplyEntry(_entries[i], quest.Entries[i]);
    }

    /// <summary>Reads the tracked entries' native states back into the plan's desired-state enum.</summary>
    public IReadOnlyList<Release1DesiredEntryState> ReadEntryStates() =>
        _entries.Select(entry => MapState(entry.State)).ToArray();

    private static void ApplyEntry(QuestEntry entry, Release1DesiredEntry desired)
    {
        entry.Title = Release1PlayerCopy.Normalize(desired.Text);
        if (desired.Marker is null)
            entry.ClearPOI();
        else
            entry.POIPosition = new Vector3(desired.Marker.X, desired.Marker.Y, desired.Marker.Z);

        switch (Release1NativePresentationSupport.ClassifyEntryAction(desired.State))
        {
            case Release1QuestEntryProjectionAction.Begin:
                entry.Begin();
                break;
            case Release1QuestEntryProjectionAction.Complete:
                entry.Complete();
                break;
            default:
                entry.SetState(QuestState.Inactive);
                break;
        }
    }

    private static Release1DesiredEntryState MapState(QuestState state) => state switch
    {
        QuestState.Completed => Release1DesiredEntryState.Complete,
        QuestState.Active => Release1DesiredEntryState.Active,
        _ => Release1DesiredEntryState.Inactive
    };
}
