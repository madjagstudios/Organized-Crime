using Il2CppFishNet;
using Il2CppFishNet.Managing.Server;
using OrganizedCrime.Core.Hosting;

namespace OrganizedCrime.Runtime.Platform;

/// <summary>
/// The production <see cref="IHostGate"/> over FishNet's server read, plus the
/// named call-site variants. The only production file that names
/// <c>OneServerStarted</c>; every former call site keeps its exact null
/// handling and throw mapping through the variant it uses.
/// </summary>
public sealed class FishNetHostGate : IHostGate
{
    public static global::System.Collections.Generic.IReadOnlyList<global::OrganizedCrime.Runtime.Native.NativeContract> Contracts => global::OrganizedCrime.Runtime.Native.NativePoliceHqContracts.FishNetHostGate();

    public bool IsHost => IsHostNow();

    /// <summary>
    /// The Mod shape: host when a server manager exists and reports a
    /// started server, false on any fault. Reads FishNet's static once.
    /// Never throws.
    /// </summary>
    public static bool IsHostNow()
    {
        try
        {
            var serverManager = InstanceFinder.ServerManager;
            return IsStartedOrFalse(serverManager);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// The Il2Cpp-world shape: reads FishNet's static twice, exactly as the
    /// pre-refactor worlds did (null-check on the first read, started-read
    /// on the second), so a null or throwing second read maps to false.
    /// Never throws.
    /// </summary>
    public static bool IsHostNowDoubleRead() =>
        DoubleRead(static () => InstanceFinder.ServerManager, static manager => IsStarted(manager));

    /// <summary>
    /// The double-read evaluation behind <see cref="IsHostNowDoubleRead"/>.
    /// The reader runs twice and the started-read runs on the second value,
    /// so a null or throwing second read maps to false. Internal so tests
    /// pin the evaluation without the engine; production passes FishNet's
    /// static and the real started-read unchanged.
    /// </summary>
    internal static bool DoubleRead<TManager>(Func<TManager?> readManager, Func<TManager, bool> readStarted)
        where TManager : class
    {
        try
        {
            return readManager() is not null && readStarted(readManager()!);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Raw started read for call sites that already null-checked the manager
    /// and map throws themselves (LocalPressure, the HQ context, the storage
    /// patch). A null manager throws exactly like the direct call.
    /// </summary>
    public static bool IsStarted(ServerManager manager)
    {
        // OneServerStarted becomes false when Multipass opens a guest transport
        // alongside the local one. Require both halves of the listen host then.
        if (manager.OneServerStarted()) return true;
        if (!manager.Started) return false;
        var client = InstanceFinder.ClientManager;
        if (client == null || !client.Started) return false;
        var local = client.Connection;
        return local != null && local.Authenticated && local.IsLocalClient && local.ClientId >= 0 &&
            manager.Clients != null && manager.Clients.TryGetValue(local.ClientId, out var peer) &&
            peer != null && peer.IsLocalClient && peer.Authenticated && peer.ClientId == local.ClientId;
    }

    // Server initialization alone also holds for every guest on the host.
    // Only a local player on the authenticated host connection can act for OC.
    internal static bool IsHostPlayer(bool serverInitialized, bool localPlayer, Il2CppFishNet.Connection.NetworkConnection? connection)
    {
        if (!serverInitialized || !localPlayer || connection == null || !connection.IsLocalClient ||
            !connection.Authenticated || connection.ClientId < 0 || !IsHostNow()) return false;
        var client = InstanceFinder.ClientManager;
        var local = client?.Connection;
        return client != null && client.Started && local != null && local.Authenticated &&
            local.IsLocalClient && local.ClientId == connection.ClientId;
    }

    /// <summary>
    /// Null-safe started read that still lets throws propagate, for call
    /// sites with their own fault mapping (the RuntimeProperty reads).
    /// </summary>
    public static bool IsStartedOrFalse(ServerManager? manager) =>
        manager is not null && IsStarted(manager);
}
