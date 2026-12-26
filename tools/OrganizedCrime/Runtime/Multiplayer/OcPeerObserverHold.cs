using Il2CppFishNet;
using Il2CppFishNet.Component.Observing;
using Il2CppFishNet.Connection;
using Il2CppFishNet.Managing;
using Il2CppFishNet.Object;
using Il2CppFishNet.Observing;
using Il2CppInterop.Runtime;
using OrganizedCrime.Core.Multiplayer;
using OrganizedCrime.Runtime.Platform;

namespace OrganizedCrime.Runtime.Multiplayer;

internal static class OcPeerObserverHold
{
    private static readonly Dictionary<long, NetworkObject> Owned = new();
    private static readonly Dictionary<long, (NetworkObject Object, NetworkManager Manager, int Match)> Leases = new();
    private static readonly Dictionary<long, NetworkConnection> Members = new();
    private static readonly HashSet<string> LoggedFamilies = new(StringComparer.Ordinal);
    private static NetworkManager? _manager;
    private static int? _match;
    private static int? _privateMatch;
    private static readonly HashSet<long> LocalMembers = new();
    private static bool _failing;
    internal static bool ManagerAvailable => InstanceFinder.NetworkManager != null;
    internal static bool HoldAvailable => OcPeerHoldStartup.Admission.HoldAvailable;

    internal static void PrimeWrapperTypes()
    {
        Prime<UnityEngine.ScriptableObject>();
        Prime<MatchCondition>();
        Prime<NetworkObject>();
        Prime<NetworkConnection>();
    }
    private static void Prime<T>()
    {
        if (Il2CppClassPointerStore<T>.NativeClassPtr == IntPtr.Zero)
            throw new InvalidOperationException($"NativeClassPtr is zero: {typeof(T).FullName}");
    }
    private static MatchCondition CreateCondition()
    {
        var condition = UnityEngine.ScriptableObject.CreateInstance(Il2CppType.Of<MatchCondition>()).Cast<MatchCondition>();
        if (!condition.GetIsEnabled())
        {
            UnityEngine.Object.Destroy(condition);
            throw new InvalidOperationException("Native MatchCondition is disabled.");
        }
        return condition;
    }
    internal static bool RegisterAndSelfTest()
    {
        // No injection and no null-connection virtual callback probe.
        var condition = CreateCondition();
        ObserverCondition? clone = null;
        try
        {
            clone = condition.Clone();
            if (clone == null || clone.TryCast<MatchCondition>() == null || !clone.GetIsEnabled())
                throw new InvalidOperationException("Native MatchCondition clone probe failed.");
            EnsureMatch();
            return true;
        }
        finally
        {
            if (clone != null) UnityEngine.Object.Destroy(clone);
            UnityEngine.Object.Destroy(condition);
        }
    }
    private static void EnsureMatch()
    {
        var manager = InstanceFinder.NetworkManager;
        if (manager == null) throw new InvalidOperationException("Match manager unavailable.");
        if (_manager != null && _manager != manager)
            throw new InvalidOperationException("OC match manager changed without session reset.");
        AssertVanillaObservers(manager);
        if (_match.HasValue) { AssertExclusive(); return; }
        var objects = MatchCondition.GetMatchObjects(manager);
        var connections = MatchCondition.GetMatchConnections(manager);
        var objectMatches = MatchCondition.GetObjectMatches(manager);
        var connectionMatches = MatchCondition.GetConnectionMatches(manager);
        if (objects == null || connections == null || objectMatches == null || connectionMatches == null)
            throw new InvalidOperationException("Match maps unavailable.");
        var used = new HashSet<int>();
        foreach (var id in objects.Keys) used.Add(id);
        foreach (var id in connections.Keys) used.Add(id);
        foreach (var matches in objectMatches.Values) foreach (var id in matches) used.Add(id);
        foreach (var matches in connectionMatches.Values) foreach (var id in matches) used.Add(id);
        var match = OcPeerMatchPolicy.SelectUnused(used.Contains);
        used.Add(match);
        _privateMatch = OcPeerMatchPolicy.SelectUnused(used.Contains);
        _manager = manager;
        _match = match;
        OrganizedCrimeLog.Receipt($"OC native match reserved: {match}; four manager maps checked.");
    }
    private static bool HasMatchCondition(Il2CppSystem.Collections.Generic.List<ObserverCondition>? conditions)
    {
        if (conditions == null) return false;
        for (var i = 0; i < conditions.Count; i++)
            if (conditions[i] != null && conditions[i].TryCast<MatchCondition>() != null) return true;
        return false;
    }
    private static void AssertVanillaObservers(NetworkManager manager)
    {
        // Matching an owner connection can also affect non-OC objects. Do not
        // enable this mode when vanilla/shared defaults already use matching.
        var observerManager = manager.ObserverManager;
        if (observerManager == null || observerManager._defaultConditions == null)
            throw new InvalidOperationException("Observer defaults unavailable.");
        if (HasMatchCondition(observerManager._defaultConditions))
            throw new InvalidOperationException("Shared defaults already use native matching.");
        foreach (var network in manager.ServerManager.Objects.Spawned.Values)
        {
            if (network == null || Leases.ContainsKey(network.Pointer.ToInt64())) continue;
            var observer = network.NetworkObserver;
            if (observer != null && HasMatchCondition(observer.ObserverConditionsInternal))
                throw new InvalidOperationException("A non-OC object already uses native matching.");
        }
    }
    private static void AssertExclusive()
    {
        if (_manager == null || !_match.HasValue) throw new InvalidOperationException("OC match not initialized.");
        CheckMembership(_match.Value, false);
        CheckMembership(_privateMatch!.Value, true);
    }

    private static void CheckMembership(int match, bool hostOnly)
    {
        bool ExpectedObject(long key) => Owned.ContainsKey(key) && Leases.TryGetValue(key, out var lease) && lease.Match == match;
        bool ExpectedConnection(long key) => Members.ContainsKey(key) && (!hostOnly || LocalMembers.Contains(key));
        foreach (var pair in MatchCondition.GetObjectMatches(_manager))
            if (pair.Value.Contains(match) && !ExpectedObject(pair.Key.Pointer.ToInt64()))
                throw new InvalidOperationException("Foreign object occupies OC match.");
        foreach (var pair in MatchCondition.GetConnectionMatches(_manager))
            if (pair.Value.Contains(match) && !ExpectedConnection(pair.Key.Pointer.ToInt64()))
                throw new InvalidOperationException("Foreign connection occupies OC match.");
        var objects = MatchCondition.GetMatchObjects(_manager);
        if (objects.TryGetValue(match, out var objectSet))
            foreach (var item in objectSet)
                if (!ExpectedObject(item.Pointer.ToInt64())) throw new InvalidOperationException("Foreign object in OC forward map.");
        var connections = MatchCondition.GetMatchConnections(_manager);
        if (connections.TryGetValue(match, out var connectionSet))
            foreach (var item in connectionSet)
                if (!ExpectedConnection(item.Pointer.ToInt64())) throw new InvalidOperationException("Foreign connection in OC forward map.");
    }
    internal static void AttachBeforeSpawn(NetworkObject ownedRoot, string family) =>
        Attach(ownedRoot, family, false);

    // The native HQ lockers belong to the host's private storage grid. They
    // must never arrive on a client, even after normal world admission.
    internal static void AttachLocker(NetworkObject root) => Attach(root, "HQ locker", true);

    private static void Attach(NetworkObject ownedRoot, string family, bool hostOnly)
    {
        if (!FishNetHostGate.IsHostNow()) throw new InvalidOperationException("Only the host may attach the OC peer hold.");
        if (!HoldAvailable) { RequireSolo(); return; }
        try
        {
            EnsureMatch();
            var match = (hostOnly ? _privateMatch : _match)!.Value;
            var roots = hostOnly ? new[] { ownedRoot } : ownedRoot.GetComponentsInChildren<NetworkObject>(true).ToArray();
            foreach (var network in roots)
            {
                if (Leases.TryGetValue(network.Pointer.ToInt64(), out var existing) &&
                    existing.Manager == _manager && existing.Match == match && existing.Object == network) continue;
                if (network.IsSpawned) throw new InvalidOperationException("OC match must attach before Spawn.");
                if (network.Owner != null && network.Owner.IsValid)
                    throw new InvalidOperationException("OC match objects must be server-owned.");
                var memberships = MatchCondition.GetObjectMatches(_manager);
                if (memberships.TryGetValue(network, out var existingMatches) && existingMatches.Count != 0)
                    throw new InvalidOperationException("OC object already has match membership.");
                var observer = network.GetComponent<NetworkObserver>();
                if (observer == null) observer = network.gameObject.AddComponent<NetworkObserver>();
                network.NetworkObserver = observer;
                observer.OverrideType = (NetworkObserver.ConditionOverrideType)OcPeerObserverPolicy.PreserveConditionsMode((int)observer.OverrideType);
                var conditions = observer.ObserverConditionsInternal;
                if (conditions == null)
                {
                    conditions = new Il2CppSystem.Collections.Generic.List<ObserverCondition>();
                    observer.ObserverConditionsInternal = conditions;
                }
                var condition = CreateCondition();
                conditions.Add(condition);
                Owned[network.Pointer.ToInt64()] = network;
                Leases[network.Pointer.ToInt64()] = (network, _manager!, match);
                MatchCondition.AddToMatch(match, network, _manager, false);
                if (!memberships.TryGetValue(network, out var matches) || matches.Count != 1 || !matches.Contains(match) ||
                    !MatchCondition.GetMatchObjects(_manager).TryGetValue(match, out var objects) || !objects.Contains(network))
                    throw new InvalidOperationException("OC object match did not read back.");
            }
            // Native matching has no special managed local predicate. Publish
            // positively-local membership before the first spawn can be observed.
            foreach (var connection in InstanceFinder.ServerManager.Clients.Values)
                if (connection.Authenticated && OcPeerConnectionClassifier.Classify(connection) == OcPeerConnectionKind.Local)
                    Local(connection);
            if (LoggedFamilies.Add(family))
                OrganizedCrimeLog.Receipt($"OC native match {family}: {match}; attached before Spawn; defaults retained.");
        }
        catch { FailClosed(); throw; }
    }
    private static bool Contains(NetworkConnection connection, int match, bool either = false)
    {
        var marked = MatchCondition.GetConnectionMatches(_manager).TryGetValue(connection, out var matches) && matches.Contains(match);
        var listed = MatchCondition.GetMatchConnections(_manager).TryGetValue(match, out var peers) && peers.Contains(connection);
        return either ? marked || listed : marked && listed;
    }
    private static void Remove(NetworkConnection connection, int match)
    {
        if (Contains(connection, match, true)) MatchCondition.RemoveFromMatch(match, connection, _manager);
    }
    private static void Join(NetworkConnection connection, bool local)
    {
        EnsureMatch();
        var token = connection.Pointer.ToInt64();
        var shared = _match!.Value;
        var restricted = _privateMatch!.Value;
        if (!local && (LocalMembers.Contains(token) || Contains(connection, restricted, true)))
            throw new InvalidOperationException("Remote connection already has a private membership.");
        bool Joined() => Contains(connection, shared) && (!local || Contains(connection, restricted));
        if (Members.ContainsKey(token) && Joined()) return;
        Members[token] = connection;
        if (local) LocalMembers.Add(token);
        OcPeerMatchPolicy.Join(
            () =>
            {
                MatchCondition.AddToMatch(shared, connection, _manager, false);
                if (local) MatchCondition.AddToMatch(restricted, connection, _manager, false);
            },
            Joined,
            () => _manager!.ServerManager.Objects.RebuildObservers(connection, false),
            () =>
            {
                Remove(connection, shared);
                if (local) Remove(connection, restricted);
                if (Contains(connection, shared, true) || Contains(connection, restricted, true))
                    throw new InvalidOperationException("OC rollback did not remove both memberships.");
            });
    }
    internal static void Local(NetworkConnection connection)
    {
        if (OcPeerConnectionClassifier.Classify(connection) != OcPeerConnectionKind.Local)
            throw new InvalidOperationException("Local OC membership needs positive local evidence.");
        if (!HoldAvailable) return;
        try { Join(connection, true); }
        catch { FailClosed(); throw; }
    }
    internal static void Admit(NetworkConnection connection)
    {
        if (!HoldAvailable || !OcPeerHoldStartup.Admission.IsReady(connection.Pointer.ToInt64()))
            throw new InvalidOperationException("OC membership needs completed admission.");
        try { Join(connection, false); }
        catch { FailClosed(); throw; }
    }
    internal static void Disconnected(NetworkConnection connection)
    {
        var token = connection.Pointer.ToInt64();
        OcPeerHoldStartup.Admission.Disconnected(token);
        if (!Members.ContainsKey(token) || _manager == null || !_match.HasValue) return;
        try
        {
            OcPeerMatchPolicy.Leave(
                () =>
                {
                    Remove(connection, _match.Value);
                    if (LocalMembers.Contains(token)) Remove(connection, _privateMatch!.Value);
                },
                () => Contains(connection, _match.Value, true) || Contains(connection, _privateMatch!.Value, true),
                () => _manager.ServerManager.Objects.RebuildObservers(connection, false));
            Members.Remove(token);
            LocalMembers.Remove(token);
        }
        catch { FailClosed(); throw; }
    }
    private static List<NetworkConnection> ConnectionsSnapshot()
    {
        var connections = new List<NetworkConnection>();
        foreach (var connection in InstanceFinder.ServerManager.Clients.Values) connections.Add(connection);
        return connections;
    }
    private static void FailClosed()
    {
        OcPeerHoldStartup.DisableHold();
        if (_failing) return;
        _failing = true;
        try
        {
            // Native disconnect can re-enter session callbacks; never recurse.
            foreach (var connection in ConnectionsSnapshot())
                if (OcPeerConnectionClassifier.Classify(connection) == OcPeerConnectionKind.Remote)
                    try { connection.Disconnect(true); } catch { }
        }
        finally { _failing = false; }
    }
    private static void RequireSolo()
    {
        var uncertain = false;
        foreach (var connection in ConnectionsSnapshot())
        {
            var kind = OcPeerConnectionClassifier.Classify(connection);
            if (kind == OcPeerConnectionKind.Local) continue;
            uncertain = true;
            if (kind == OcPeerConnectionKind.Remote) connection.Disconnect(true);
        }
        if (uncertain) throw new InvalidOperationException("OC solo fallback waits until only the local connection remains.");
    }
    internal static (int Observed, int Spawned) CountObservers(NetworkConnection connection)
    {
        var observed = 0;
        var spawned = 0;
        foreach (var network in Owned.Values)
        {
            if (network == null || !network.IsSpawned) continue;
            if (Leases.TryGetValue(network.Pointer.ToInt64(), out var lease) && lease.Match == _privateMatch) continue;
            spawned++;
            if (network.Observers.Contains(connection)) observed++;
        }
        return (observed, spawned);
    }
    // Called by the owning spawners after Despawn, before their final Destroy.
    // Keep the original manager/match across PeerSession.Stop ordering.
    internal static void ReleaseDespawned(NetworkObject root)
    {
        if (root == null) return;
        foreach (var network in root.GetComponentsInChildren<NetworkObject>(true))
            ReleaseOne(network.Pointer.ToInt64());
    }
    private static void ReleaseOne(long pointer)
    {
        if (!Leases.TryGetValue(pointer, out var lease)) return;
        if (lease.Object == null) { Leases.Remove(pointer); return; }
        if (lease.Object.IsSpawned) return;
        MatchCondition.RemoveFromMatch(lease.Match, lease.Object, lease.Manager);
        Leases.Remove(pointer);
        Owned.Remove(pointer);
    }
    internal static void ResetOwned()
    {
        foreach (var connection in Members.Values.ToArray()) Disconnected(connection);
        foreach (var pointer in Leases.Keys.ToArray()) ReleaseOne(pointer);
        Owned.Clear(); Members.Clear(); LocalMembers.Clear(); LoggedFamilies.Clear();
        _manager = null; _match = null; _privateMatch = null;
    }
}
