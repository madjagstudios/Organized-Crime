using Il2CppFishNet;
using Il2CppFishNet.Managing.Object;
using Il2CppFishNet.Object;
using Il2CppScheduleOne.Property;
using OrganizedCrime.Model;
using OrganizedCrime.Runtime.Platform;
using UnityEngine;

namespace OrganizedCrime.Runtime.Multiplayer;

/// <summary>
/// Shared network root, not the host's local facilities. Keep inactive on the
/// guest: Property Awake/save initialization belongs to the spawned instance.
/// </summary>
internal sealed class WarehouseNetworkPrefab
{
    public static IReadOnlyList<Native.NativeContract> Contracts => Native.NativeMultiplayerContracts.WarehouseNetworkPrefab();
    // Unity ignores fields absent from a particular player build. 0.4.7 reads
    // propertyName. 0.4.8 reads a LocalizableString in NonLocalized mode (0).
    // Read back the public name and code below before registering either root.
    internal const string IdentityJson = "{\"propertyCode\":\"oc_fishwarehouse\",\"propertyName\":\"Syndicate Warehouse\",\"_localizedName\":{\"_mode\":0,\"_nonLocalizedValue\":\"Syndicate Warehouse\"}}";
    public GameObject Root { get; }
    public NetworkObject Network { get; }
    public Property Property { get; }

    private WarehouseNetworkPrefab(GameObject root, NetworkObject network, Property property)
    {
        Root = root;
        Network = network;
        Property = property;
    }

    public static WarehouseNetworkPrefab Create(RuntimePropertyDefinition definition, Transform anchor)
    {
        var root = new GameObject(definition.RootName);
        try
        {
            root.transform.SetPositionAndRotation(anchor.position, anchor.rotation);
            root.SetActive(false);
            var network = root.AddComponent<NetworkObject>();
            var property = root.AddComponent<Property>();
            return new WarehouseNetworkPrefab(root, network, property);
        }
        catch
        {
            UnityEngine.Object.DestroyImmediate(root);
            throw;
        }
    }

    public static bool ApplyIdentity(Property property, RuntimePropertyDefinition definition)
    {
        JsonUtility.FromJsonOverwrite(IdentityJson, property);
        return string.Equals(property.PropertyCode, definition.PropertyCode, StringComparison.Ordinal) &&
            string.Equals(property.PropertyName, definition.DisplayName, StringComparison.Ordinal);
    }

    public static void UpdateBehaviours(NetworkObject network)
    {
        byte componentIndex = 0;
        network.UpdateNetworkBehaviours(null, ref componentIndex);
    }

    public static string ReadPeerRole()
    {
        bool? server = null;
        bool? client = null;
        try
        {
            var manager = InstanceFinder.ServerManager;
            if (manager is not null) server = FishNetHostGate.IsStarted(manager);
        }
        catch { /* Unknown must not become Client. */ }
        try
        {
            var manager = InstanceFinder.ClientManager;
            if (manager is not null) client = manager.Started;
        }
        catch { /* Unknown must not become Client. */ }
        return MultiplayerQaStatus.PeerRole(server, client);
    }

    internal sealed class Registration : IOcPrefabRegistration
    {
        private readonly PrefabObjects _bucket;
        private readonly NetworkObject _network;
        public Registration(PrefabObjects bucket, NetworkObject network)
        {
            _bucket = bucket;
            _network = network;
        }
        public int Count => _bucket.GetObjectCount();
        public ushort PrefabId => _network.PrefabId;
        public ushort CollectionId => _network.SpawnableCollectionId;
        public void Add() => _bucket.AddObject(_network, true);
        public bool Resolves(bool asServer, ushort prefabId) => _bucket.GetObject(asServer, prefabId) == _network;

        public IReadOnlyList<string> ReadBehaviourSignature()
        {
            // Both peers build only Property as a network behaviour. Check the
            // host AFTER its local facilities have been attached so a changed
            // native clone cannot silently extend the wire layout on one peer.
            var behaviours = _network.NetworkBehaviours;
            if (behaviours is null || behaviours.Length != 1 || behaviours[0] is null)
                throw new InvalidOperationException("Warehouse network behaviour layout changed.");
            var names = behaviours.Select(behaviour => behaviour.GetIl2CppType().FullName).ToArray();
            if (names[0] != "ScheduleOne.Property.Property" || behaviours[0].gameObject != _network.gameObject ||
                _network.GetComponentsInChildren<NetworkObject>(true).Length != 1)
                throw new InvalidOperationException("Warehouse network root layout changed.");
            return names;
        }
    }
}
