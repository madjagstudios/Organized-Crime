using Il2CppFishNet;
using Il2CppFishNet.Object;
using Il2CppFishNet.Managing.Object;
using OrganizedCrime.Runtime.Multiplayer;
using Il2CppScheduleOne.DevUtilities;
using Il2CppScheduleOne.Dialogue;
using Il2CppScheduleOne.Law;
using Il2CppScheduleOne.Map;
using Il2CppScheduleOne.NPCs;
using Il2CppScheduleOne.NPCs.Actions;
using Il2CppScheduleOne.NPCs.Behaviour;
using Il2CppScheduleOne.NPCs.Framework;
using Il2CppScheduleOne.NPCs.Responses;
using Il2CppScheduleOne.Police;
using Il2CppScheduleOne.VoiceOver;
using OrganizedCrime.Core.Time;
using OrganizedCrime.Runtime.Platform;
using UnityEngine;
using Avatar = Il2CppScheduleOne.AvatarFramework.Avatar;
using Object = UnityEngine.Object;

using OfficerTemplate = OrganizedCrime.Runtime.Police.OcOfficerWorldContext.OfficerTemplate;

namespace OrganizedCrime.Runtime.Police;

internal sealed class OcOfficerTemplateBuilder
{
    public static global::System.Collections.Generic.IReadOnlyList<global::OrganizedCrime.Runtime.Native.NativeContract> Contracts => global::OrganizedCrime.Runtime.Native.NativePoliceHqContracts.OcOfficerTemplateBuilder();

    private const long StableSourceMs = 5000;
    private readonly OcOfficerWorldContext _context;

    internal OcOfficerTemplateBuilder(OcOfficerWorldContext context)
    {
        _context = context;
    }

    public OcOfficerWorldStatus TryEnsureTemplate(string templateId, out OcOfficerTemplateStatus status, out string detail)
    {
        if (!_context.IsHost)
        {
            status = new OcOfficerTemplateStatus(false, false, 0, null);
            detail = "not host";
            return OcOfficerWorldStatus.NotHost;
        }
        return TryEnsureLocalTemplate(templateId, out status, out detail);
    }

    internal OcOfficerWorldStatus RegisterGuestOfficerPrefab()
    {
        if (WarehouseNetworkPrefab.ReadPeerRole() != "Client") return OcOfficerWorldStatus.NotHost;
        var result = TryEnsureLocalTemplate("oc_officer_template", out _, out var detail);
        if (result == OcOfficerWorldStatus.Failed) _context._warn($"OC guest officer template: {detail}");
        return result;
    }

    internal OcOfficerWorldStatus PrepareHostOfficerPrefab()
    {
        if (WarehouseNetworkPrefab.ReadPeerRole() != "ListenHost") return OcOfficerWorldStatus.NotHost;
        return TryEnsureLocalTemplate("oc_officer_template", out _, out _);
    }

    private OcOfficerWorldStatus TryEnsureLocalTemplate(string templateId, out OcOfficerTemplateStatus status, out string detail)
    {
        status = new OcOfficerTemplateStatus(Present: false, Registered: false, PrefabId: 0, TemplateId: null);
        detail = string.Empty;
        try
        {
            if (TemplateValid(out status))
            {
                detail = $"template PrefabId {status.PrefabId} still registered";
                return OcOfficerWorldStatus.Ok;
            }
            DestroyTemplateObject();
            if (!TryFindSource(out var source, out var sourceId, out var sourceRoot, out var findDetail))
            {
                detail = findDetail;
                return OcOfficerWorldStatus.NotReady;
            }
            if (!TryConfirmStableSource(sourceId, sourceRoot, out var stableDetail))
            {
                detail = stableDetail;
                return OcOfficerWorldStatus.NotReady;
            }
            if (!TryBuildTemplate(source, sourceId, sourceRoot, templateId, out status, out detail, out var retry))
                return retry ? OcOfficerWorldStatus.NotReady : OcOfficerWorldStatus.Failed;
            detail = $"template PrefabId {status.PrefabId} from {sourceId}; {DetailSuffix(detail)}";
            return OcOfficerWorldStatus.Ok;
        }
        catch (Exception exception)
        {
            _context._warn($"OC officer template failed ({exception.GetType().Name}).");
            DestroyTemplateObject();
            detail = $"template failed ({exception.GetType().Name})";
            return OcOfficerWorldStatus.Failed;
        }
    }

    public OcOfficerWorldStatus TryDestroyTemplate(out string detail)
    {
        detail = "template absent";
        try
        {
            // Review fix (owner run 1): no host gate. The template is a local
            // DontDestroyOnLoad object, and pre-load runs before the server is up
            // (OC-108), so a host gate here leaked the template across loads.
            DestroyTemplateObject();
            _context._stableRoot = null;
            _context._stableId = null;
            _context._stableSinceMs = 0;
            detail = "template and owned officer collection removed";
            return OcOfficerWorldStatus.Ok;
        }
        catch (Exception exception)
        {
            _context._warn($"OC officer template destroy failed ({exception.GetType().Name}).");
            detail = $"template destroy failed ({exception.GetType().Name})";
            return OcOfficerWorldStatus.Failed;
        }
    }

    public OcOfficerWorldStatus TryReadTemplateStatus(out OcOfficerTemplateStatus status)
    {
        status = new OcOfficerTemplateStatus(Present: false, Registered: false, PrefabId: 0, TemplateId: null);
        try
        {
            if (!_context.IsHost)
                return OcOfficerWorldStatus.NotHost;
            TemplateValid(out status);
            return OcOfficerWorldStatus.Ok;
        }
        catch (Exception exception)
        {
            _context._warn($"OC officer template read failed ({exception.GetType().Name}).");
            return OcOfficerWorldStatus.Failed;
        }
    }

    internal bool TemplateValid(out OcOfficerTemplateStatus status)
    {
        status = new OcOfficerTemplateStatus(Present: false, Registered: false, PrefabId: 0, TemplateId: null);
        var template = _context._template;
        if (template is null)
            return false;
        try
        {
            if (template.Root == null || template.Network == null || template.Officer == null)
                return false;
            var registered = LocalRegistrationValid(template);
            status = new OcOfficerTemplateStatus(Present: true, Registered: registered, template.PrefabId, template.TemplateId);
            return registered;
        }
        catch
        {
            return false;
        }
    }

    private void DestroyTemplateObject()
    {
        var template = _context._template;
        _context._template = null;
        _context._prefabs.ForgetOfficer();
        var manager = _context._templateManager;
        var bucket = _context._templateBucket;
        _context._templateManager = null;
        _context._templateBucket = null;
        try
        {
            if (manager != null && bucket != null &&
                manager.GetPrefabObjects<SinglePrefabObjects>(OcPrefabRegistry.OfficerCollectionId, false) == bucket)
                manager.RemoveSpawnableCollection(OcPrefabRegistry.OfficerCollectionId);
        }
        catch (Exception exception)
        {
            _context._warn($"OC officer collection cleanup failed ({exception.GetType().Name}).");
        }
        if (template is null)
            return;
        try
        {
            var root = template.Root;
            if (root != null)
                Object.Destroy(root);
        }
        catch (Exception exception)
        {
            _context._warn($"OC officer template object destroy failed ({exception.GetType().Name}).");
        }
    }

    private bool TryConfirmStableSource(string sourceId, GameObject sourceRoot, out string detail)
    {
        detail = string.Empty;
        long rootPointer;
        try { rootPointer = sourceRoot.Pointer.ToInt64(); }
        catch
        {
            detail = "source root unreadable";
            return false;
        }
        var now = Environment.TickCount64;
        if (_context._stableRoot != rootPointer || _context._stableId != sourceId)
        {
            _context._stableRoot = rootPointer;
            _context._stableId = sourceId;
            _context._stableSinceMs = now;
            detail = $"source {sourceId} stabilizing (0s of 5s)";
            return false;
        }
        var waitedMs = now - _context._stableSinceMs;
        if (waitedMs < StableSourceMs)
        {
            detail = $"source {sourceId} stabilizing ({waitedMs / 1000}s of 5s)";
            return false;
        }
        return true;
    }

    internal OcOfficerWorldStatus FaultTemplate(OfficerTemplate template, string detail, out string detailOut)
    {
        _context._sourceSelection.Fault(template.SourceId);
        detailOut = detail;
        return OcOfficerWorldStatus.TemplateFault;
    }

    private bool TryFindSource(out PoliceOfficer source, out string sourceId, out GameObject root, out string detail)
    {
        source = null!;
        sourceId = string.Empty;
        root = null!;
        detail = string.Empty;
        var scanned = 0;
        var pooled = 0;
        var hidden = 0;
        var unreadable = 0;
        var rootless = 0;
        var officers = PoliceOfficer.Officers;
        if (officers is null)
        {
            detail = "native Officers list is unavailable";
            return false;
        }
        var candidates = new List<(string Id, PoliceOfficer Officer, GameObject Root)>();
        var templatePointer = TemplateOfficerPointer();
        for (var i = 0; i < officers.Count; i++)
        {
            PoliceOfficer candidate;
            try { candidate = officers[i]; }
            catch { unreadable++; continue; }
            if (candidate == null)
            {
                unreadable++;
                continue;
            }
            long pointer;
            try { pointer = candidate.Pointer.ToInt64(); }
            catch { unreadable++; continue; }
            scanned++;
            if (_context._ownPointers.Contains(pointer) || (templatePointer.HasValue && templatePointer.Value == pointer))
                continue;
            string id;
            bool authored;
            try
            {
                id = candidate.ID;
                authored = Core.Multiplayer.OcOfficerSourceSelection.IsSceneTemplate(id, candidate.NetworkObject?.SceneId ?? 0);
            }
            catch { unreadable++; continue; }
            // The authored source is a read-only donor. Its duty/pool flags
            // can change during a join. Never wake or remove the real NPC.
            if (!authored && IsPooled(pointer))
            {
                pooled++;
                continue;
            }
            if (!authored && !IsAvatarActive(candidate))
            {
                hidden++;
                continue;
            }
            if (string.IsNullOrWhiteSpace(id))
            {
                unreadable++;
                continue;
            }
            if (!HasAppearanceData(candidate))
            {
                unreadable++;
                continue;
            }
            if (!TryChooseCloneRoot(candidate, out var candidateRoot))
            {
                rootless++;
                continue;
            }
            candidates.Add((id, candidate, candidateRoot));
        }
        // Duplicate eligible IDs are ambiguous; the shared policy skips them.
        var selectedId = _context._sourceSelection.Select(candidates.Select(candidate => candidate.Id));
        if (selectedId is not null)
        {
            var selected = candidates.Single(candidate => string.Equals(candidate.Id, selectedId, StringComparison.Ordinal));
            source = selected.Officer;
            sourceId = selected.Id;
            root = selected.Root;
            detail = $"source {sourceId} ({scanned} scanned, {pooled} pooled, {hidden} avatar-inactive, {unreadable} unreadable, {rootless} rootless)";
            return true;
        }
        detail = $"no usable unambiguous non-faulted source ({scanned} scanned, {pooled} pooled, {hidden} avatar-inactive, {unreadable} unreadable, {rootless} rootless)";
        return false;
    }

    private long? TemplateOfficerPointer()
    {
        try
        {
            var officer = _context._template?.Officer;
            return officer is null || officer == null ? null : officer.Pointer.ToInt64();
        }
        catch
        {
            return null;
        }
    }

    private static bool IsPooled(long pointer)
    {
        try
        {
            var stations = PoliceStation.PoliceStations;
            if (stations is null)
                return true;
            for (var i = 0; i < stations.Count; i++)
            {
                PoliceStation station;
                try { station = stations[i]; }
                catch { return true; }
                if (station == null)
                    continue;
                Il2CppSystem.Collections.Generic.List<PoliceOfficer>? pool;
                try { pool = station.OfficerPool; }
                catch { return true; }
                if (pool is null)
                    continue;
                for (var j = 0; j < pool.Count; j++)
                {
                    try
                    {
                        var member = pool[j];
                        if (member != null && member.Pointer.ToInt64() == pointer)
                            return true;
                    }
                    catch
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        catch
        {
            return true;
        }
    }

    private static bool IsAvatarActive(PoliceOfficer officer)
    {
        try
        {
            var avatars = officer.gameObject.GetComponentsInChildren<Avatar>(true);
            return avatars.Length != 0 && avatars[0] != null && avatars[0].gameObject.activeInHierarchy;
        }
        catch
        {
            return false;
        }
    }

    private static bool HasAppearanceData(PoliceOfficer officer)
    {
        try
        {
            return officer._NPCData_k__BackingField?.Appearance is not null;
        }
        catch
        {
            return false;
        }
    }

    private static bool TryChooseCloneRoot(PoliceOfficer source, out GameObject root)
    {
        root = null!;
        try
        {
            if (source.Movement == null)
                return false;
            var candidate = source.transform;
            foreach (var component in OfficerReferences(source))
            {
                if (component == null)
                    continue;
                while (candidate != null && component.transform != candidate && !component.transform.IsChildOf(candidate))
                    candidate = candidate.parent;
                if (candidate == null)
                    return false;
            }
            var npcs = candidate.GetComponentsInChildren<NPC>(true);
            var stations = candidate.GetComponentsInChildren<PoliceStation>(true);
            if (npcs.Length != 1 || npcs[0] == null || npcs[0].Pointer != source.Pointer || stations.Length != 0)
                return false;
            root = candidate.gameObject;
            return true;
        }
        catch
        {
            return false;
        }
    }

    internal static Component?[] OfficerReferences(PoliceOfficer officer) => new Component?[]
    {
        officer.Movement,
        officer.FootPatrolBehaviour,
        officer.CheckpointBehaviour,
        officer.SentryBehaviour,
        officer.VehiclePatrolBehaviour,
        officer.PursuitBehaviour,
        officer.BodySearchBehaviour
    };

    private bool TryBuildTemplate(PoliceOfficer source, string sourceId, GameObject sourceRoot, string templateId, out OcOfficerTemplateStatus status, out string detail, out bool retry)
    {
        retry = false;
        status = new OcOfficerTemplateStatus(Present: false, Registered: false, PrefabId: 0, TemplateId: null);
        detail = string.Empty;
        GameObject? templateRoot = null;
        try
        {
            var staging = new GameObject("OC_OfficerTemplateStaging");
            staging.SetActive(false);
            try
            {
                templateRoot = Object.Instantiate(sourceRoot, staging.transform, false);
                templateRoot.SetActive(false);
                templateRoot.transform.SetParent(null, true);
            }
            finally
            {
                try { Object.Destroy(staging); }
                catch { }
            }
            templateRoot.name = "OC_OfficerTemplate";
            templateRoot.hideFlags = HideFlags.HideAndDontSave;
            Object.DontDestroyOnLoad(templateRoot);
            var officers = templateRoot.GetComponentsInChildren<PoliceOfficer>(true);
            if (officers.Length != 1 || officers[0] == null)
            {
                detail = $"template copy holds {officers.Length} officers, expected 1";
                return false;
            }
            // Keep the registered client template free of copied runtime equipment too.
            OcOfficerNativeLifetime.StripCopies(templateRoot, officers[0]);
            // Restore required children only under the inactive copy. A
            // station can have hidden the original avatar during the join.
            OcOfficerSpawner.WakeTargets(templateRoot, officers[0]);
            // FishNet activates the registered guest copy without the host spawner.
            // Drop unbound appearance attachments while this copy is inactive.
            OcOfficerAttachmentCleanup.RemoveBeforeActivation(templateRoot, officers[0]);
            if (!OcOfficerSpawner.TrySelectTopNetwork(templateRoot, officers[0], out var network))
            {
                detail = "template has no single top NetworkObject";
                return false;
            }
            // A joining client can copy an officer while another network root is
            // still parented to it. Discard that copy before allocating a bucket.
            // Re-check the signature on the next stable sample, within the
            // existing preparation timeout. Never strip an unknown network root.
            RemoveRuntimeEquipmentCopy(templateRoot, network);
            var members = templateRoot.GetComponentsInChildren<NetworkObject>(true);
            if (members.Length != 1 || members[0] != network)
            {
                retry = true;
                _context._stableSinceMs = Environment.TickCount64;
                detail = "waiting for a single officer network root";
                return false;
            }
            foreach (var member in members)
                member.SceneId = 0;
            var manager = InstanceFinder.NetworkManager;
            if (manager == null)
            {
                detail = "NetworkManager unavailable";
                return false;
            }
            if (manager.GetPrefabObjects<SinglePrefabObjects>(OcPrefabRegistry.OfficerCollectionId, false) != null)
                throw new InvalidOperationException("Officer collection already exists; refusing to replace it.");
            var collectionId = OcPrefabRegistry.OfficerCollectionId;
            _context._prefabs.RegisterOfficer(id =>
            {
                network.SpawnableCollectionId = id;
                _context._templateManager = manager;
                var bucket = manager.GetPrefabObjects<SinglePrefabObjects>(id, true);
                _context._templateBucket = bucket;
                return new Registration(bucket, network, templateRoot);
            }, _context.IsHost, sourceId);
            var prefabId = network.PrefabId;
            _context._template = new OfficerTemplate(templateRoot, officers[0], network, prefabId, collectionId, templateId, sourceId);
            _context._stableRoot = null;
            _context._stableId = null;
            templateRoot = null;
            status = new OcOfficerTemplateStatus(Present: true, Registered: true, prefabId, templateId);
            TryWriteTemplateId(_context._template.Officer, source, templateId, out detail);
            var entry = _context._prefabs.Manifest.Entries.Single(e => e.CollectionId == collectionId);
            try { OrganizedCrimeLog.Receipt($"OC officer family registered: source={sourceId} collection={collectionId} prefab={prefabId} name={entry.StableName} behaviours=[{string.Join(",", entry.BehaviourSignature)}] manifest={Convert.ToHexString(_context._prefabs.Manifest.Hash())}"); }
            catch { }
            return true;
        }
        catch (Exception exception)
        {
            detail = $"template build failed ({exception.GetType().Name}: {exception.Message})";
            return false;
        }
        finally
        {
            // Managed check: Unity's == needs the IL2CPP runtime, which a
            // finally block cannot assume, so it never runs here.
            if (templateRoot is not null)
            {
                DestroyTemplateObject();
                try { Object.DestroyImmediate(templateRoot); }
                catch { }
            }
        }
    }

    private static void RemoveRuntimeEquipmentCopy(GameObject copy, NetworkObject root)
    {
        if (copy.activeSelf || copy.activeInHierarchy || copy != root.gameObject) return;
        var members = copy.GetComponentsInChildren<NetworkObject>(true);
        if (members.Length != 2 || members[0] != root || members[1] == null) return;
        var child = members[1].gameObject;
        var types = child.GetComponentsInChildren<NetworkBehaviour>(true)
            .Select(item => item.GetIl2CppType().FullName).ToArray();
        if (!OcOfficerPrefabClient.IsRuntimeEquipment(child.name, child.transform.parent == copy.transform, types)) return;
        Object.DestroyImmediate(child);
        OrganizedCrimeLog.Receipt("OC officer template omitted the live equipment child from its inactive copy.");
    }

    private bool LocalRegistrationValid(OfficerTemplate template)
    {
        try
        {
            var manager = _context._templateManager;
            var bucket = _context._templateBucket;
            return _context._prefabs.OfficerRegistered && manager != null && bucket != null &&
                manager == InstanceFinder.NetworkManager &&
                manager.GetPrefabObjects<SinglePrefabObjects>(OcPrefabRegistry.OfficerCollectionId, false) == bucket &&
                template.Network.SpawnableCollectionId == OcPrefabRegistry.OfficerCollectionId &&
                template.Network.PrefabId == 0 && bucket.GetObject(_context.IsHost, 0) == template.Network;
        }
        catch
        {
            return false;
        }
    }

    private sealed class Registration : IOcPrefabRegistration
    {
        private readonly PrefabObjects _bucket;
        private readonly NetworkObject _network;
        private readonly GameObject _root;
        internal Registration(PrefabObjects bucket, NetworkObject network, GameObject root)
        {
            _bucket = bucket;
            _network = network;
            _root = root;
        }
        public int Count => _bucket.GetObjectCount();
        public ushort PrefabId => _network.PrefabId;
        public ushort CollectionId => _network.SpawnableCollectionId;
        public void Add() => _bucket.AddObject(_network, true);
        public bool Resolves(bool asServer, ushort prefabId) => _bucket.GetObject(asServer, prefabId) == _network;

        public IReadOnlyList<string> ReadBehaviourSignature()
        {
            // The indexed array is FishNet's wire order and includes child behaviours.
            // Check the whole hierarchy, not just GetComponents on the officer root.
            var networks = _root.GetComponentsInChildren<NetworkObject>(true);
            if (networks.Length != 1 || networks[0] != _network)
                throw new InvalidOperationException("Officer template has an unexpected nested network layout.");
            var ordered = _network.NetworkBehaviours;
            var children = _root.GetComponentsInChildren<NetworkBehaviour>(true);
            if (ordered is null || ordered.Length == 0 || ordered.Length != children.Length)
                throw new InvalidOperationException("Officer network behaviour layout is incomplete.");
            var seen = new HashSet<long>();
            var names = new List<string>();
            foreach (var behaviour in ordered)
            {
                if (behaviour == null || !seen.Add(behaviour.Pointer.ToInt64()) ||
                    !children.Any(child => child != null && child.Pointer == behaviour.Pointer))
                    throw new InvalidOperationException("Officer network behaviour is missing, duplicated or outside the template.");
                names.Add(behaviour.GetIl2CppType().FullName);
            }
            return names;
        }
    }

    private bool TryWriteTemplateId(PoliceOfficer templateOfficer, PoliceOfficer source, string templateId, out string detail)
    {
        detail = string.Empty;
        try
        {
            var templateData = templateOfficer._NPCData_k__BackingField;
            var sourceData = source._NPCData_k__BackingField;
            if (templateData is null || sourceData is null)
            {
                detail = "runtime NPCData unreadable; template ID left as-is";
                return false;
            }
            if (templateData.Pointer == sourceData.Pointer)
            {
                detail = "template shares the source NPCData; template ID left as-is";
                return false;
            }
            var templateBasic = templateData.BasicInfo;
            var sourceBasic = sourceData.BasicInfo;
            if (templateBasic is null || sourceBasic is null)
            {
                detail = "runtime BasicInfo unreadable; template ID left as-is";
                return false;
            }
            if (templateBasic.Pointer == sourceBasic.Pointer)
            {
                detail = "template shares the source BasicInfo; template ID left as-is";
                return false;
            }
            templateBasic.ID = templateId;
            var readBack = templateBasic.ID;
            string sourceId;
            try { sourceId = sourceBasic.ID; }
            catch { sourceId = "unreadable"; }
            detail = $"template ID {readBack}; source still {sourceId}";
            return readBack == templateId;
        }
        catch (Exception exception)
        {
            _context._warn($"OC officer template ID write failed ({exception.GetType().Name}).");
            detail = $"template ID write failed ({exception.GetType().Name})";
            return false;
        }
    }

    private static string DetailSuffix(string detail) => detail.Length <= 120 ? detail : detail[..120];
}
