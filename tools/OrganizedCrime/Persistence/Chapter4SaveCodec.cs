using System.Text.Json;
using OrganizedCrime.Core.Persistence;
using OrganizedCrime.Model;

namespace OrganizedCrime.Persistence;

// One outstanding objective at most. Its stable receipt is the story revision
// within this save and player. An acknowledged objective is still readable.
internal sealed record Chapter4SaveEnvelope(string PlayerId, Chapter4Story Story, long AcknowledgedRevision,
    Chapter4Dock? Dock = null)
    : SidecarEnvelope(Chapter4SaveCodec.Version)
{
    public Chapter4StoryPresentation? PendingObjective =>
        AcknowledgedRevision == Story.Revision ? null : Chapter4StoryPresentation.For(Story);
}

internal static class Chapter4SaveCodec
{
    internal const int Version = 2;

    internal static SidecarEncodeOutcome Encode(Chapter4SaveEnvelope envelope) =>
        SidecarEncodeOutcome.Succeeded(JsonSerializer.Serialize(new
        {
            schemaVersion = Version,
            playerId = envelope.PlayerId,
            stage = envelope.Story.Stage.ToString(),
            revision = envelope.Story.Revision,
            lastChangedDay = envelope.Story.LastChangedDay,
            acknowledgedRevision = envelope.AcknowledgedRevision,
            dock = envelope.Dock
        }));

    internal static SidecarDecodeOutcome<Chapter4SaveEnvelope> Decode(string json, string playerId)
    {
        static SidecarDecodeOutcome<Chapter4SaveEnvelope> Invalid(string reason) =>
            SidecarDecodeOutcome<Chapter4SaveEnvelope>.Failed("InvalidChapter4", reason);

        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("schemaVersion", out var version) || version.GetInt32() is not (1 or Version))
                return Invalid("Unknown Chapter 4 save format.");

            // Require every named field exactly once. Do not discard data
            // from a newer writer, accept duplicate keys or infer missing values.
            var legacy = version.GetInt32() == 1;
            if (root.EnumerateObject().Count() != (legacy ? 6 : 7) ||
                !root.TryGetProperty("playerId", out var owner) ||
                !root.TryGetProperty("stage", out var name) ||
                !root.TryGetProperty("revision", out var revision) ||
                !root.TryGetProperty("lastChangedDay", out var day) ||
                !root.TryGetProperty("acknowledgedRevision", out var receipt))
                return Invalid("Unexpected or missing Chapter 4 fields.");
            if (owner.GetString() != playerId)
                return Invalid("Chapter 4 belongs to a different player.");
            var text = name.GetString();
            if (!Enum.TryParse<Chapter4Stage>(text, out var stage) || !Enum.IsDefined(stage) || stage.ToString() != text)
                return Invalid("Unknown Chapter 4 stage.");

            var story = Chapter4Story.Restore(stage, revision.GetInt64(), day.GetInt32());
            var ack = receipt.GetInt64();
            if (story is null || (ack != story.Revision &&
                (ack != story.Revision - 1 || story.Stage == Chapter4Stage.Waiting)))
                return Invalid("Inconsistent Chapter 4 progress or receipt.");
            Chapter4Dock? dock = null;
            if (!legacy)
            {
                if (!root.TryGetProperty("dock", out var field)) return Invalid("Missing Dock data.");
                dock = field.Deserialize<Chapter4Dock>();
                if (dock is not null && (!dock.ValidFor(story) ||
                    !SameShape(field, JsonSerializer.SerializeToElement(dock))))
                    return Invalid("Inconsistent Dock records.");
            }
            return SidecarDecodeOutcome<Chapter4SaveEnvelope>.Succeeded(new(playerId, story, ack, dock));
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException)
        {
            return Invalid("Malformed Chapter 4 data.");
        }
    }

    // System.Text.Json otherwise fills absent constructor parameters with defaults
    // and ignores unknown or repeated fields. Never rewrite such a save.
    private static bool SameShape(JsonElement actual, JsonElement expected)
    {
        if (actual.ValueKind != expected.ValueKind) return false;
        if (expected.ValueKind != JsonValueKind.Object) return true;
        if (actual.EnumerateObject().Count() != expected.EnumerateObject().Count()) return false;
        foreach (var field in expected.EnumerateObject())
            if (!actual.TryGetProperty(field.Name, out var value) || !SameShape(value, field.Value)) return false;
        return true;
    }
}
