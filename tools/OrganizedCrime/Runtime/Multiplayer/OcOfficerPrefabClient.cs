namespace OrganizedCrime.Runtime.Multiplayer;

/// <summary>Registration only: this capability cannot spawn, bind duties or write saves.</summary>
public interface IOcOfficerPrefabClientTarget
{
    OcOfficerWorldStatus RegisterGuestOfficerPrefab();
    OcOfficerWorldStatus PrepareHostOfficerPrefab() => OcOfficerWorldStatus.Failed;
    void ResetGuestOfficerPrefab();
}

/// <summary>Waits for the shared builder's source/stability gate; never invents readiness.</summary>
public sealed class OcOfficerPrefabClient
{
    private readonly Func<string> _readRole;
    private readonly IOcOfficerPrefabClientTarget _target;
    private readonly bool _prepareHost;
    private readonly Func<long> _nowMilliseconds;
    private long? _startedAt;
    private bool _loaded;
    private bool _attempted;
    private bool _failed;
    public bool Registered { get; private set; }
    public bool Final => Registered || _failed;

    public OcOfficerPrefabClient(Func<string> readRole, IOcOfficerPrefabClientTarget target, bool prepareHost = false, Func<long>? nowMilliseconds = null)
    {
        _prepareHost = prepareHost;
        _nowMilliseconds = nowMilliseconds ?? (() => Environment.TickCount64);
        _readRole = readRole ?? throw new ArgumentNullException(nameof(readRole));
        _target = target ?? throw new ArgumentNullException(nameof(target));
    }

    // A live officer can already have the game's own equipment child attached.
    // It has a separate network identity and is not part of the officer prefab.
    internal static bool IsRuntimeEquipment(string? name, bool directChild, IReadOnlyList<string> behaviours) =>
        directChild && name == "EquippedItemHandler(Clone)" && behaviours.Count == 2 &&
        behaviours.Contains("ScheduleOne.Equipping.EquippedItemHandler", StringComparer.Ordinal) &&
        behaviours.Contains("FishNet.Component.Ownership.PredictedSpawn", StringComparer.Ordinal);

    public void OnLoadComplete()
    {
        _loaded = true;
        Update();
    }

    public void Update()
    {
        if (!_loaded || Registered || _failed || !CanPrepare()) return;
        _attempted = true;
        _startedAt ??= _nowMilliseconds();
        try
        {
            var result = _readRole() == "ListenHost" ? _target.PrepareHostOfficerPrefab() : _target.RegisterGuestOfficerPrefab();
            Registered = result == OcOfficerWorldStatus.Ok;
            _failed = (result != OcOfficerWorldStatus.Ok && result != OcOfficerWorldStatus.NotReady) ||
                (!Registered && _nowMilliseconds() - _startedAt.Value >= OcPrefabRegistry.PreparationTimeoutMilliseconds);
        }
        catch { _failed = true; }
    }

    private bool CanPrepare() => _readRole() == "Client" || (_prepareHost && _readRole() == "ListenHost");

    public void Reset()
    {
        _startedAt = null;
        _loaded = false;
        Registered = false;
        _failed = false;
        var attempted = _attempted;
        _attempted = false;
        // Tear down only if this registration-only lifecycle actually ran.
        if (attempted) _target.ResetGuestOfficerPrefab();
    }
}
