using OrganizedCrime.Model;
using OrganizedCrime.Model.Multiplayer;

namespace OrganizedCrime.Runtime.Multiplayer;

/// <summary>Local registration readback; lookup modes are not proof about another peer.</summary>
public interface IOcPrefabRegistration
{
    int Count { get; }
    ushort PrefabId { get; }
    ushort CollectionId { get; }
    void Add();
    bool Resolves(bool asServer, ushort prefabId);
    IReadOnlyList<string> ReadBehaviourSignature();
}

/// <summary>Owns OC collection identities and the ordered, successfully registered ledger.</summary>
public sealed class OcPrefabRegistry
{
    public const long PreparationTimeoutMilliseconds = 30000;
    public event Action? PreparationCompleted;
    public event Action? ManifestInvalidated;
    private byte[]? _finalHash;
    private bool _invalidated;
    public const ushort WarehouseCollectionId = 65000;
    public const ushort OfficerCollectionId = 65001;
    public const ushort CheckpointCollectionId = 65002;
    private readonly List<OcPrefabManifest.Entry> _entries = new();

    public bool PreparationFinal { get; private set; }
    public bool FinalManifestValid => PreparationFinal && !_invalidated;
    public void ResetPreparation() { PreparationFinal = false; _finalHash = null; _invalidated = false; }
    public void FinalizePreparation(Action<string> log)
    {
        if (PreparationFinal) return;
        _finalHash = Manifest.Hash();
        PreparationFinal = true;
        if (!WarehouseRegistered) log("OC final prefab manifest omits warehouse (65000): no usable scene source or preparation failed.");
        if (!OfficerRegistered) log("OC final prefab manifest omits officer (65001): no usable scene source or preparation failed.");
        if (!CheckpointRegistered) log("OC final prefab manifest omits checkpoint (65002): no usable scene source or preparation failed.");
        PreparationCompleted?.Invoke();
    }

    private void CheckFinalManifest()
    {
        if (!PreparationFinal || _invalidated || Manifest.Hash().SequenceEqual(_finalHash!)) return;
        _invalidated = true;
        ManifestInvalidated?.Invoke();
    }

    public static bool IsPreparedWarehouseSlot(int count, ushort prefabId, ushort collectionId,
        bool resolvesServer, bool resolvesClient) => count == 1 && prefabId == 0 &&
        collectionId == WarehouseCollectionId && resolvesServer && resolvesClient;

    public bool WarehouseRegistered => _entries.Any(entry => entry.CollectionId == WarehouseCollectionId);
    public bool OfficerRegistered => _entries.Any(entry => entry.CollectionId == OfficerCollectionId);
    public bool CheckpointRegistered => _entries.Any(entry => entry.CollectionId == CheckpointCollectionId);
    // Family order is fixed even when local source readiness completes in a different order.
    public OcPrefabManifest Manifest => new(_entries.OrderBy(entry => entry.CollectionId));

    public void RegisterWarehouse(IOcPrefabRegistration registration)
    {
        ArgumentNullException.ThrowIfNull(registration);
        if (WarehouseRegistered)
            throw new InvalidOperationException("Warehouse prefab is already registered.");
        if (registration.Count != 0)
            throw new InvalidOperationException("Warehouse prefab collection must be empty.");
        registration.Add();
        if (registration.Count != 1 || registration.PrefabId != 0 ||
            registration.CollectionId != WarehouseCollectionId ||
            !registration.Resolves(true, 0) || !registration.Resolves(false, 0))
            throw new InvalidOperationException("Warehouse prefab did not resolve locally at (65000, 0).");
        _entries.Add(new OcPrefabManifest.Entry("Warehouse", WarehouseCollectionId, 0,
            RuntimePropertyDefinition.FishWarehouse.RootName, registration.ReadBehaviourSignature()));
        CheckFinalManifest();
    }

    public void ForgetWarehouse() => _entries.RemoveAll(entry => entry.CollectionId == WarehouseCollectionId);

    public void RegisterOfficer(Func<ushort, IOcPrefabRegistration> getOrCreate, bool asServer, string sourceId)
    {
        ArgumentNullException.ThrowIfNull(getOrCreate);
        if (string.IsNullOrWhiteSpace(sourceId) || sourceId.Any(c => c > 127))
            throw new ArgumentException("Officer source ID must be nonempty ASCII.", nameof(sourceId));
        if (OfficerRegistered)
            throw new InvalidOperationException("Officer prefab is already registered.");
        var registration = getOrCreate(OfficerCollectionId);
        if (registration.Count != 0)
            throw new InvalidOperationException("Officer prefab collection must be empty.");
        registration.Add();
        if (registration.Count != 1 || registration.PrefabId != 0 ||
            registration.CollectionId != OfficerCollectionId || !registration.Resolves(asServer, 0))
            throw new InvalidOperationException("Officer prefab did not resolve locally at (65001, 0).");
        var signature = registration.ReadBehaviourSignature();
        if (signature.Count == 0)
            throw new InvalidOperationException("Officer prefab has no network behaviours.");
        _entries.Add(new OcPrefabManifest.Entry("Officer", OfficerCollectionId, 0,
            "OC_OfficerTemplate:source=" + sourceId, signature));
        CheckFinalManifest();
    }

    public void ForgetOfficer() => _entries.RemoveAll(entry => entry.CollectionId == OfficerCollectionId);

    public void RegisterCheckpoint(Func<ushort, IOcPrefabRegistration> getOrCreate, bool asServer, string sourceId)
    {
        ArgumentNullException.ThrowIfNull(getOrCreate);
        if (string.IsNullOrWhiteSpace(sourceId) || sourceId.Any(c => c > 127))
            throw new ArgumentException("Checkpoint source ID must be nonempty ASCII.", nameof(sourceId));
        if (CheckpointRegistered)
            throw new InvalidOperationException("Checkpoint prefab is already registered.");
        var registration = getOrCreate(CheckpointCollectionId);
        if (registration.Count != 0)
            throw new InvalidOperationException("Checkpoint prefab collection must be empty.");
        registration.Add();
        if (registration.Count != 1 || registration.PrefabId != 0 ||
            registration.CollectionId != CheckpointCollectionId || !registration.Resolves(asServer, 0))
            throw new InvalidOperationException("Checkpoint prefab did not resolve locally at (65002, 0).");
        var signature = registration.ReadBehaviourSignature();
        if (signature.Count == 0)
            throw new InvalidOperationException("Checkpoint prefab has no network behaviours.");
        _entries.Add(new OcPrefabManifest.Entry("Checkpoint", CheckpointCollectionId, 0,
            "OC_CheckpointTemplate:source=" + sourceId, signature));
        CheckFinalManifest();
    }

    public bool CheckpointInstanceMatches(ushort collectionId, ushort prefabId, IReadOnlyList<string> signature)
    {
        var entry = _entries.SingleOrDefault(e => e.CollectionId == CheckpointCollectionId);
        return entry is not null && collectionId == entry.CollectionId && prefabId == entry.PrefabId &&
            entry.BehaviourSignature.SequenceEqual(signature, StringComparer.Ordinal);
    }

    public void ForgetCheckpoint() => _entries.RemoveAll(entry => entry.CollectionId == CheckpointCollectionId);
}
