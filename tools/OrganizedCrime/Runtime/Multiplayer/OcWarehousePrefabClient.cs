namespace OrganizedCrime.Runtime.Multiplayer;

/// <summary>The preparation capability excludes gameplay, geometry and persistence operations.</summary>
public interface IOcWarehousePrefabClientTarget
{
    bool RegisterGuestPrefab();
    bool PrepareHostPrefab() => false;
    void ResetGuestPrefab();
}

/// <summary>Registration-only lifecycle; composition opts listen hosts into eager preparation.</summary>
public sealed class OcWarehousePrefabClient
{
    private readonly Func<string> _readRole;
    private readonly IOcWarehousePrefabClientTarget _target;
    private readonly bool _prepareHost;
    private readonly Func<long> _nowMilliseconds;
    private bool _loaded;
    private const long RetryIntervalMilliseconds = 1000;
    private long? _startedAt;
    private long? _lastAttemptAt;
    private bool _failed;
    public bool Registered { get; private set; }
    public bool Final => Registered || _failed;

    public OcWarehousePrefabClient(Func<string> readRole, IOcWarehousePrefabClientTarget target, bool prepareHost = false, Func<long>? nowMilliseconds = null)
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
        if (!_loaded || Final || !CanPrepare()) return;
        var now = _nowMilliseconds();
        _startedAt ??= now;
        var expired = now - _startedAt.Value >= OcPrefabRegistry.PreparationTimeoutMilliseconds;
        // Keep retries bounded without doing native preparation on every frame.
        // The deadline gets a final attempt even if the previous one was recent.
        if (!expired && _lastAttemptAt.HasValue && now - _lastAttemptAt.Value < RetryIntervalMilliseconds) return;
        _lastAttemptAt = now;
        try { Registered = _readRole() == "ListenHost" ? _target.PrepareHostPrefab() : _target.RegisterGuestPrefab(); }
        catch { Registered = false; }
        _failed = !Registered && expired;
    }

    private bool CanPrepare() => _readRole() == "Client" || (_prepareHost && _readRole() == "ListenHost");

    public void Reset()
    {
        _loaded = false;
        _startedAt = null;
        _lastAttemptAt = null;
        _failed = false;
        Registered = false;
        _target.ResetGuestPrefab();
    }
}
