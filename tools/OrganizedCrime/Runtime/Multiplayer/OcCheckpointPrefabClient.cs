namespace OrganizedCrime.Runtime.Multiplayer;

/// <summary>Registration and template lifetime only; never spawns or binds officers.</summary>
public interface IOcCheckpointPrefabClientTarget
{
    void UsePrefabRegistry(OcPrefabRegistry registry);
    Chapter3CheckpointWorldStatus RegisterGuestCheckpointPrefab();
    Chapter3CheckpointWorldStatus PrepareHostCheckpointPrefab() => Chapter3CheckpointWorldStatus.Failed;
    void ResetCheckpointPrefab();
}

/// <summary>Registration-only lifecycle; composition opts listen hosts into eager preparation.</summary>
public sealed class OcCheckpointPrefabClient
{
    private readonly Func<string> _readRole;
    private readonly IOcCheckpointPrefabClientTarget _target;
    private readonly bool _prepareHost;
    private readonly Func<long> _nowMilliseconds;
    private long? _startedAt;
    private bool _loaded;
    private bool _failed;
    public bool Registered { get; private set; }
    public bool Final => Registered || _failed;

    public OcCheckpointPrefabClient(Func<string> readRole, IOcCheckpointPrefabClientTarget target, bool prepareHost = false, Func<long>? nowMilliseconds = null)
    {
        _prepareHost = prepareHost;
        _nowMilliseconds = nowMilliseconds ?? (() => Environment.TickCount64);
        _readRole = readRole ?? throw new ArgumentNullException(nameof(readRole));
        _target = target ?? throw new ArgumentNullException(nameof(target));
    }

    public void OnLoadComplete()
    {
        _loaded = true;
        Update();
    }

    public void Update()
    {
        if (!_loaded || Registered || _failed || !CanPrepare()) return;
        _startedAt ??= _nowMilliseconds();
        try
        {
            var result = _readRole() == "ListenHost" ? _target.PrepareHostCheckpointPrefab() : _target.RegisterGuestCheckpointPrefab();
            Registered = result == Chapter3CheckpointWorldStatus.Ok;
            _failed = (result != Chapter3CheckpointWorldStatus.Ok && result != Chapter3CheckpointWorldStatus.NotReady) ||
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
        // The same world owns the host template. Cleanup must also work after role loss.
        _target.ResetCheckpointPrefab();
    }
}
