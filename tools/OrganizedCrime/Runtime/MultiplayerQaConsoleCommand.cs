using Il2CppFishNet;
using Il2CppScheduleOne.PlayerScripts;
using OrganizedCrime.Runtime.Platform;
using S1API.Console;

namespace OrganizedCrime.Runtime;

/// <summary>Explicitly registered with the existing owner QA command; no auto-discovery.</summary>
public sealed class MultiplayerQaConsoleCommand : BaseConsoleCommand
{
    public static IReadOnlyList<Native.NativeContract> Contracts => Native.NativeStoryContracts.MultiplayerQaConsoleCommand();

    internal MultiplayerQaConsoleCommand() { }
    public override string CommandWord => MultiplayerQaStatus.CommandWord;
    public override string CommandDescription => "Read-only owner multiplayer admission, peer and service gate diagnostics.";
    public override string ExampleUsage => "oc_mp_status";

    public override void ExecuteCommand(List<string> args)
    {
        try
        {
            foreach (var line in MultiplayerQaStatus.Execute(args, OwnerQaKeysPreference.Read(), ReadStatus))
                OrganizedCrimeLog.CommandResponse(line);
        }
        catch (Exception exception)
        {
            OrganizedCrimeLog.Warning($"MP QA command failed: {exception.GetType().Name}.");
        }
    }

    private static IReadOnlyList<string> ReadStatus()
    {
        bool? server = null;
        bool? client = null;
        int? players = null;
        try
        {
            var manager = InstanceFinder.ServerManager;
            if (manager is not null) server = FishNetHostGate.IsStarted(manager);
        }
        catch { /* A failed native read remains unknown. */ }
        try
        {
            var manager = InstanceFinder.ClientManager;
            if (manager is not null) client = manager.Started;
        }
        catch { /* Keep the other peer read. */ }
        try
        {
            var registry = Player.PlayerList;
            if (registry is not null)
            {
                var count = 0;
                foreach (var player in registry) if (player is not null) count++;
                players = count;
            }
        }
        catch { /* Unknown must never become zero. */ }
        var lines = new List<string>
        {
            MultiplayerQaStatus.FormatPeer(server, client, players),
            "MP scope: experimental listen-host co-op. The host controls OC progress. WorldReady confirms a host snapshot only. Dedicated servers are unsupported."
        };
        var services = MultiplayerQaAccess.ReadServices;
        if (services is null) lines.Add("MP services: UNKNOWN (composition not constructed).");
        else
        {
            try { lines.AddRange(services()); }
            catch { lines.Add("MP services: UNKNOWN (read failed)."); }
        }
        return lines;
    }
}
