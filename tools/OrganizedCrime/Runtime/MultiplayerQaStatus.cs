using System.Globalization;
using OrganizedCrime.Runtime.Multiplayer;

namespace OrganizedCrime.Runtime;

internal sealed record MultiplayerQaRead(string Name, Func<string> Read);

/// <summary>Read-only owner diagnostics. Readers must never drive a service lifecycle.</summary>
internal static class MultiplayerQaStatus
{
    internal const string CommandWord = "oc_mp_status";

    internal static string PeerRole(bool? server, bool? client) => (server, client) switch
    {
        (true, true) => "ListenHost",
        (true, false) => "ServerOnlyUnsupported",
        (false, true) => "Client",
        (false, false) => "OfflineOrStarting",
        _ => "UNKNOWN"
    };

    internal static string FormatPeer(bool? server, bool? client, int? players) =>
        $"MP peer: role={PeerRole(server, client)} serverStarted={Flag(server)} clientStarted={Flag(client)} players={players?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "UNKNOWN"} (local non-null player registry; not lobby occupancy).";

    private static string Flag(bool? value) => value?.ToString() ?? "UNKNOWN";

    internal static IReadOnlyList<string> Execute(IReadOnlyList<string> args, bool enabled, Func<IReadOnlyList<string>> read)
    {
        if (!enabled) return new[] { "MP QA commands are disabled: OwnerQaKeys is off." };
        if (args.Count != 0) return new[] { "Usage: oc_mp_status" };
        return read();
    }

    internal static IReadOnlyList<string> FormatHostAdmission(OcHostAdmissionStatus status, OcPrefabRegistry registry)
    {
        var lines = new List<string>
        {
            $"MP admission: role=ListenHost protocol={status.Build.ProtocolVersion} build={status.Build.BuildId.ToString("N")[..8]} manifest={Convert.ToHexString(status.ManifestHash)[..8].ToLowerInvariant()} final={status.ManifestFinal} families={Families(registry)} HoldAvailable={status.HoldAvailable}."
        };
        if (status.Peers.Count == 0) lines.Add("MP admission remotes: none.");
        foreach (var peer in status.Peers)
        {
            var seconds = peer.SecondsLeft?.ToString("F1", CultureInfo.InvariantCulture) ?? "WAITING_FOR_MANIFEST";
            var observed = peer.Observers is { } count ? $"{count.Observed}/{count.Spawned}" : "UNKNOWN";
            lines.Add($"MP admission {peer.Alias}: state={peer.State} reason={peer.Reason} secondsLeft={seconds} observes={observed} (last Admit).");
        }
        return lines;
    }

    internal static string FormatGuestAdmission(string role, OcGuestAdmissionStatus status, OcPrefabRegistry registry) =>
        $"MP admission: role={role} families={Families(registry)} helloSends={status.Sends}/3 state={status.State} reason={status.Reason?.ToString() ?? "none"}.";

    private static string Families(OcPrefabRegistry registry) => registry.Manifest.Entries.Count == 0 ? "none" :
        string.Join(",", registry.Manifest.Entries.Select(entry => $"{entry.Family}({entry.CollectionId})"));

    internal static IReadOnlyList<string> ReadAdmission(Func<IReadOnlyList<string>>? read)
    {
        if (read is null) return new[] { "MP admission: UNKNOWN (session not constructed)." };
        try { return read(); }
        catch { return new[] { "MP admission: UNKNOWN (read failed)." }; }
    }

    internal static IReadOnlyList<string> ReadStatuses(IEnumerable<MultiplayerQaRead> readers) =>
        readers.Select(reader => $"{reader.Name}: {Read(reader.Read)}").ToArray();

    private static string Read(Func<string> reader)
    {
        try { return reader(); }
        catch { return "UNKNOWN (read failed)"; }
    }

    internal static string ReadContext(IRelease1StoryHostContext? context) =>
        context is null ? "UNKNOWN (not constructed)" : context.TryRead(out _).ToString();

    internal static string ReadPressureAuthority(ILocalPressureRuntimeHostAdapter? adapter) =>
        adapter is null ? "UNKNOWN (not constructed)" : adapter.ReadHostAuthority().ToString();

    internal static string ReadPressurePlayers(ILocalPressureRuntimeHostAdapter? adapter) =>
        adapter is null ? "UNKNOWN (not constructed)" : adapter.TryReadSupportedPlayers(out _).ToString();
}

internal static class MultiplayerQaAccess
{
    internal static Func<IReadOnlyList<string>>? ReadServices { get; set; }
}
