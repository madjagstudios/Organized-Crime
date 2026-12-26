using Il2CppFishNet;
using Il2CppFishNet.Connection;
using Il2CppFishNet.Object;
using Il2CppFishNet.Observing;
using Il2CppInterop.Runtime.Injection;
using OrganizedCrime.Core.Multiplayer;
using OrganizedCrime.Runtime.Platform;

namespace OrganizedCrime.Runtime.Multiplayer;

internal static class OcPeerObserverHold
{
    private static readonly Dictionary<long, NetworkObject> Owned = new();
    private static readonly HashSet<string> LoggedFamilies = new(StringComparer.Ordinal);
    private static readonly HashSet<string> LoggedDecisions = new(StringComparer.Ordinal);
    internal static bool HoldAvailable => OcPeerHoldStartup.Admission.HoldAvailable;

    internal static bool RegisterAndSelfTest()
    {
        if (!ClassInjector.IsTypeRegisteredInIl2Cpp<OcPeerReadyCondition>())
            ClassInjector.RegisterTypeInIl2Cpp<OcPeerReadyCondition>();
        var condition = OcPeerReadyCondition.Create(OcPeerHoldStartup.Admission);
        try
        {
            // A distinct BASE wrapper forces il2cpp_object_get_virtual_method and
            // il2cpp_runtime_invoke. Casting the managed instance would not do so.
            var native = new ObserverCondition(condition.Pointer);
            var result = native.ConditionMet(null!, false, out var notProcessed);
            return !result && !notProcessed && condition.DispatchCount() == 1 && native.GetIsEnabled();
        }
        finally
        {
            UnityEngine.Object.Destroy(condition);
        }
    }

    internal static void AttachBeforeSpawn(NetworkObject ownedRoot, string family)
    {
        if (!FishNetHostGate.IsHostNow())
            throw new InvalidOperationException("Only the host may attach the OC peer hold.");
        // Startup failure preserves single player. Task 7 refuses every remote
        // while HoldAvailable is false; it must never admit via another path.
        if (!HoldAvailable) return;
        try
        {
            var beforeModes = new SortedSet<int>();
            var afterModes = new SortedSet<int>();
            foreach (var network in ownedRoot.GetComponentsInChildren<NetworkObject>(true))
            {
                if (network.IsSpawned)
                    throw new InvalidOperationException("OC peer hold must attach before Spawn.");
                Owned[network.Pointer.ToInt64()] = network;
                var observer = network.GetComponent<NetworkObserver>();
                if (observer == null) observer = network.gameObject.AddComponent<NetworkObserver>();
                // Bind the instance's native reference as well as its component.
                // Do not depend on an earlier Awake or a later native cache refresh.
                network.NetworkObserver = observer;
                var before = (int)observer.OverrideType;
                var after = OcPeerObserverPolicy.PreserveConditionsMode(before);
                beforeModes.Add(before);
                afterModes.Add(after);
                if (before != after)
                    observer.OverrideType = (NetworkObserver.ConditionOverrideType)after;
                var conditions = observer.ObserverConditionsInternal;
                if (conditions is null)
                {
                    conditions = new Il2CppSystem.Collections.Generic.List<ObserverCondition>();
                    observer.ObserverConditionsInternal = conditions;
                }
                var attached = false;
                for (var i = 0; i < conditions.Count; i++)
                {
                    var existing = conditions[i]?.TryCast<OcPeerReadyCondition>();
                    if (existing is null) continue;
                    existing.Configure(OcPeerHoldStartup.Admission);
                    attached = true;
                }
                if (!attached)
                {
                    var condition = OcPeerReadyCondition.Create(OcPeerHoldStartup.Admission);
                    conditions.Add(condition);
                }
            }
            if (LoggedFamilies.Add(family))
            {
                try
                {
                    OrganizedCrimeLog.Diagnostic($"OC peer hold {family}: override before={string.Join(",", beforeModes)} after={string.Join(",", afterModes)}; defaults retained.");
                }
                catch (Exception) { }
            }
        }
        catch (Exception)
        {
            OcPeerHoldStartup.Admission.DisableHold();
            throw;
        }
    }

    // Bounded, host-only diagnostics. No connection identity enters this logger.
    internal static void LogDecision(bool local, bool allowed)
    {
        try
        {
            if (!FishNetHostGate.IsHostNow()) return;
            var decision = local ? "local=allow" : allowed ? "remote=ready" : "remote=hold";
            if (LoggedDecisions.Add(decision))
                OrganizedCrimeLog.Diagnostic("OC peer hold decision: " + decision);
        }
        catch (Exception) { }
    }

    internal static (int Observed, int Spawned) CountObservers(NetworkConnection connection)
    {
        var observed = 0;
        var spawned = 0;
        foreach (var pair in Owned.ToArray())
        {
            var network = pair.Value;
            if (network == null) { Owned.Remove(pair.Key); continue; }
            if (!network.IsSpawned) continue;
            spawned++;
            if (network.Observers.Contains(connection)) observed++;
        }
        return (observed, spawned);
    }

    internal static void ResetOwned() { Owned.Clear(); LoggedFamilies.Clear(); LoggedDecisions.Clear(); }

    // Task 7 supplies only the authenticated connection whose Admit action it consumes.
    internal static bool Ready(NetworkConnection connection)
    {
        if (!FishNetHostGate.IsHostNow()) return false;
        return OcPeerHoldStartup.Admission.Ready(connection.Pointer.ToInt64(),
            () => InstanceFinder.ServerManager.Objects.RebuildObservers(connection, false));
    }

    internal static void Disconnected(NetworkConnection connection) =>
        OcPeerHoldStartup.Admission.Disconnected(connection.Pointer.ToInt64());
}
