using System.Diagnostics;
using Il2CppFishNet;
using Il2CppFishNet.Connection;
using Il2CppFishNet.Managing.Client;
using Il2CppFishNet.Managing.Server;
using Il2CppFishNet.Transporting;
using Il2CppInterop.Runtime;
using OrganizedCrime.Core.Multiplayer;
using OrganizedCrime.Model.Multiplayer;

namespace OrganizedCrime.Runtime.Multiplayer;

internal sealed class OcPeerNetworkSession : IOcPeerSession, IOcPeerHostTransport
{
    private readonly OcPrefabRegistry _prefabs;
    private readonly OcPeerHostHandshake _host;
    private readonly OcPeerAdmissionClient _guest;
    private readonly Dictionary<long, NetworkConnection> _connections = new();
    private readonly Dictionary<int, long> _connectionTokens = new();
    private readonly Dictionary<long, (int Id, TimeSpan Until)> _closing = new();
    private readonly HashSet<long> _unclassified = new();
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private ServerManager? _server;
    private ClientManager? _client;
    private readonly OcPeerSessionActivity _activity;
    private TimeSpan _nextTick;
    private Il2CppSystem.Action<NetworkConnection, bool>? _authenticated;
    private Il2CppSystem.Action<NetworkConnection, RemoteConnectionStateArgs>? _remoteState;
    private Il2CppSystem.Action<ClientConnectionStateArgs>? _clientState;
    private Il2CppSystem.Action<NetworkConnection, OrganizedCrimeOcHelloBroadcastV1>? _hello;
    private Il2CppSystem.Action<OrganizedCrimeOcRejectBroadcastV1>? _reject;
    private Il2CppSystem.Action<OrganizedCrimeOcWorldBroadcastV1>? _worldHandler;
    private readonly OcWorldReplication _world = new();
    private readonly Func<IOcGuestScene>? _createScene;
    private Func<OcWorldState>? _readWorld;
    private IOcGuestScene? _scene;
    private bool _worldWarning;
    public Action? Pump => _activity.Pump;

    public IReadOnlyList<string> ReadAdmission()
    {
        if (ListenHost) return MultiplayerQaStatus.FormatHostAdmission(_host.ReadStatus(_clock.Elapsed), _prefabs);
        var role = MultiplayerQaStatus.PeerRole(_server?.Started ?? false, _client?.Started ?? false);
        return new[] { MultiplayerQaStatus.FormatGuestAdmission(role, _guest.ReadStatus(), _prefabs) };
    }

    internal OcPeerNetworkSession(OcPrefabRegistry prefabs, string version, Func<IOcGuestScene>? createScene = null)
    {
        _prefabs = prefabs;
        _createScene = createScene;
        _activity = new OcPeerSessionActivity(RegisterHello, RegisterReject,
            () => _server?.UnregisterBroadcast(_hello), UnregisterGuest, Tick);
        var build = new OcBuildFingerprint(OcHelloCodec.CurrentProtocolVersion, typeof(OcPeerNetworkSession).Assembly.ManifestModule.ModuleVersionId);
        _host = new OcPeerHostHandshake(OcPeerHoldStartup.Admission, this, build, () => prefabs.Manifest.Hash(), version, hostManifestFinal: false);
        _guest = new OcPeerAdmissionClient(build, () => prefabs.Manifest.Hash(), SendHello, Notify,
            () => _client?.StopConnection(), Log);
        _prefabs.PreparationCompleted += ManifestPrepared;
        _prefabs.ManifestInvalidated += ManifestInvalidated;
    }

    public void Start()
    {
        if (_server != null && _server == InstanceFinder.ServerManager && _client != null && _client == InstanceFinder.ClientManager) return;
        Stop();
        try
        {
            _server = InstanceFinder.ServerManager;
            _client = InstanceFinder.ClientManager;
            if (_server == null || _client == null) return;
            _authenticated = DelegateSupport.ConvertDelegate<Il2CppSystem.Action<NetworkConnection, bool>>(new Action<NetworkConnection, bool>(Authenticated));
            _remoteState = DelegateSupport.ConvertDelegate<Il2CppSystem.Action<NetworkConnection, RemoteConnectionStateArgs>>(new Action<NetworkConnection, RemoteConnectionStateArgs>(RemoteState));
            _clientState = DelegateSupport.ConvertDelegate<Il2CppSystem.Action<ClientConnectionStateArgs>>(new Action<ClientConnectionStateArgs>(ClientState));
            // Lifecycle subscriptions only. No remote broadcast or pump for single player.
            _server.OnAuthenticationResult += _authenticated;
            _server.OnRemoteConnectionState += _remoteState;
            _client.OnClientConnectionState += _clientState;
            if (_server.Started)
            {
                CheckExistingConnections();
            }
            else if (_client.Started) BeginGuest();
        }
        catch
        {
            OcPeerHoldStartup.DisableHold();
            Log("OC connection lifecycle unavailable; remote admission disabled.");
            // Keep any established callbacks alive so remotes are refused.
        }
    }

    private void ManifestInvalidated()
    {
        if (ListenHost) _host.InvalidateHostManifest();
        RefreshPump();
    }

    private void ManifestPrepared()
    {
        if (ListenHost)
        {
            _host.SetHostManifestFinal(_clock.Elapsed);
            if (!_prefabs.FinalManifestValid) _host.InvalidateHostManifest();
        }
        RefreshPump();
    }

    private bool ListenHost => _server != null && _server.Started && _client != null && _client.Started;
    private void Authenticated(NetworkConnection connection, bool success)
    {
        if (!success || connection == null || !ListenHost) return;
        var token = connection.Pointer.ToInt64();
        if (_connectionTokens.TryGetValue(connection.ClientId, out var previous) && previous != token)
        {
            if (_connections.TryGetValue(previous, out var replaced))
                SafeCleanup(() => OcPeerObserverHold.Disconnected(replaced));
            _host.Disconnected(connection.ClientId, previous);
            OcPeerHoldStartup.Admission.Disconnected(previous);
            ForgetConnection(connection.ClientId, previous);
        }
        var kind = OcPeerConnectionClassifier.Classify(connection);
        if (kind == OcPeerConnectionKind.Local)
        {
            // MatchCondition has no managed local shortcut. Add the local token
            // explicitly; failure disables remotes but must never kick the host.
            try { OcPeerObserverHold.Local(connection); }
            catch { OcPeerHoldStartup.DisableHold(); }
            var wasHeld = OcPeerHoldStartup.Admission.WasUnclassifiedHeld(token);
            _host.Disconnected(connection.ClientId, token);
            if (_unclassified.Contains(token) || wasHeld)
            {
                // Unknown network transports may have been held by ConditionMet.
                // Retry a failed rebuild on later pumps; never admit/kick the host.
                try { _server!.Objects.RebuildObservers(connection, false); }
                catch
                {
                    _connectionTokens[connection.ClientId] = token;
                    _connections[token] = connection;
                    _unclassified.Add(token);
                    RefreshPump();
                    return;
                }
            }
            OcPeerHoldStartup.Admission.ReleaseUnclassified(token);
            ForgetConnection(connection.ClientId, token);
            RefreshPump();
            return;
        }
        _connectionTokens[connection.ClientId] = token;
        _connections[token] = connection;
        if (kind == OcPeerConnectionKind.Unclassified)
        {
            OcPeerHoldStartup.Admission.HoldUnclassified(token);
            _unclassified.Add(token);
            RefreshPump();
            return;
        }
        _unclassified.Remove(token);
        OcPeerHoldStartup.Admission.ReleaseUnclassified(token);
        try
        {
            if (OcPeerBroadcastStartup.Available) _activity.RemoteAuthenticated();
        }
        catch { OcPeerHoldStartup.DisableHold(); }
        _host.Connected(connection.ClientId, token, _clock.Elapsed);
        if (_prefabs.PreparationFinal) ManifestPrepared();
        RefreshPump();
    }

    // Native IDs and handles may both be reused. End timers and snapshot
    // suppression at the same boundary as the connection that owns them.
    private void ForgetConnection(int id, long token)
    {
        _connections.Remove(token);
        _unclassified.Remove(token);
        _closing.Remove(token);
        _world.Forget(token);
        if (_connectionTokens.TryGetValue(id, out var current) && current == token)
            _connectionTokens.Remove(id);
    }

    private void RemoteState(NetworkConnection connection, RemoteConnectionStateArgs args)
    {
        if (args.ConnectionState != RemoteConnectionState.Stopped) return;
        var token = connection.Pointer.ToInt64();
        SafeCleanup(() => OcPeerObserverHold.Disconnected(connection));
        _host.Disconnected(connection.ClientId, token);
        OcPeerHoldStartup.Admission.Disconnected(token);
        ForgetConnection(connection.ClientId, token);
        if (_connections.Count == _unclassified.Count) _activity.LastRemoteDisconnected();
        RefreshPump();
    }
    private void ClientState(ClientConnectionStateArgs args)
    {
        if (args.ConnectionState == LocalConnectionState.Stopped) { Stop(); return; }
        if (args.ConnectionState != LocalConnectionState.Started || _server == null) return;
        if (!_server.Started) BeginGuest();
        else
        {
            // Host-local authentication can finish after remote authentication.
            CheckExistingConnections();
        }
    }
    // Refusing a client can synchronously remove it from the native table.
    private void CheckExistingConnections()
    {
        var server = _server!;
        var pending = new List<NetworkConnection>();
        foreach (var candidate in server.Clients.Values) pending.Add(candidate);
        foreach (var connection in pending)
            if (connection != null && connection.Authenticated &&
                server.Clients.TryGetValue(connection.ClientId, out var current) &&
                current != null && current.Pointer == connection.Pointer)
                Authenticated(connection, true);
    }

    private void BeginGuest()
    {
        if (!OcPeerBroadcastStartup.Available) return;
        try
        {
            if (!_activity.GuestRegistered) _guest.Reset();
            _activity.GuestStarted();
            RefreshPump();
        }
        catch { Log("OC guest handshake registration failed; no hello will be sent."); }
    }
    private void RegisterHello()
    {
        _hello ??= DelegateSupport.ConvertDelegate<Il2CppSystem.Action<NetworkConnection, OrganizedCrimeOcHelloBroadcastV1>>(new Action<NetworkConnection, OrganizedCrimeOcHelloBroadcastV1>(ReceiveHello));
        _server!.RegisterBroadcast(_hello, true);
    }
    private void RegisterReject()
    {
        _reject ??= DelegateSupport.ConvertDelegate<Il2CppSystem.Action<OrganizedCrimeOcRejectBroadcastV1>>(new Action<OrganizedCrimeOcRejectBroadcastV1>(ReceiveReject));
        _worldHandler ??= DelegateSupport.ConvertDelegate<Il2CppSystem.Action<OrganizedCrimeOcWorldBroadcastV1>>(new Action<OrganizedCrimeOcWorldBroadcastV1>(ReceiveWorld));
        _client!.RegisterBroadcast(_reject);
        try { _client.RegisterBroadcast(_worldHandler); }
        catch { _client.UnregisterBroadcast(_reject); throw; }
    }
    private void UnregisterGuest()
    {
        try { _client?.UnregisterBroadcast(_worldHandler); }
        finally { _client?.UnregisterBroadcast(_reject); }
    }
    public void BindWorld(Func<OcWorldState> read) => _readWorld = read;
    private void PublishWorld(TimeSpan now)
    {
        if (_readWorld is null || !_prefabs.PreparationFinal || !_prefabs.FinalManifestValid) return;
        OcWorldState? snapshot = null;
        foreach (var (token, peer) in _connections.ToArray())
        {
            try
            {
                if (!OcPeerHoldStartup.Admission.IsReady(token) || !peer.Authenticated ||
                    OcPeerConnectionClassifier.Classify(peer) != OcPeerConnectionKind.Remote ||
                    !_server!.Clients.TryGetValue(peer.ClientId, out var current) || current == null ||
                    current.Pointer.ToInt64() != token) continue;
                snapshot ??= _readWorld();
                _world.Publish(token, true, now, snapshot.Value, frame =>
                    OcHelloBroadcast.Send(frame, () => _server.Broadcast(peer, new OrganizedCrimeOcWorldBroadcastV1(), true, Channel.Reliable)));
            }
            catch (Exception ex) { WorldWarning(ex); }
        }
    }
    private bool ActiveGuest => _activity.GuestRegistered && _server != null && !_server.Started &&
        _client != null && _client.Started && _client.Connection?.Authenticated == true &&
        _guest.AwaitingWorld && _prefabs.PreparationFinal && _prefabs.FinalManifestValid;

    private void ReceiveWorld(OrganizedCrimeOcWorldBroadcastV1 message)
    {
        var frame = OcHelloBroadcast.TakeWorld();
        if (!_world.Accept(ActiveGuest, frame)) return;
        _guest.WorldReady();
        RefreshPump();
        var state = _world.Received!.Value;
        Log($"OC guest world · HQ={state.Office}/{state.Unlocked} warehouse={state.Warehouse}/{state.Docks} pier={state.Pier.Level} stock={state.Pier.Stock} units={state.Pier.Units} away={state.Pier.Away}.");
    }
    public void UpdateGuest(float delta)
    {
        if (_createScene is null || _world.Received is not { } state || !ActiveGuest) return;
        try { (_scene ??= _createScene()).Present(state, delta); }
        catch (Exception ex) { WorldWarning(ex); }
    }
    private void WorldWarning(Exception ex)
    {
        if (_worldWarning) return;
        _worldWarning = true;
        Log($"OC world presentation unavailable ({ex.GetType().Name}).");
    }
    public void ClearWorld()
    {
        _world.Reset();
        _worldWarning = false;
        var scene = _scene;
        _scene = null;
        try { scene?.Dispose(); }
        catch (Exception ex) { WorldWarning(ex); }
    }
    private void RefreshPump() => _activity.Refresh(_host.HasPeers || _unclassified.Count != 0 || _closing.Count != 0, !_guest.Finished);
    private void Tick()
    {
        var now = _clock.Elapsed;
        if (_closing.Count > 0) FlushRefusals(now);
        if (now < _nextTick) return;
        _nextTick = now + TimeSpan.FromSeconds(1);
        if (ListenHost)
        {
            foreach (var token in _unclassified.ToArray())
                if (_connections.TryGetValue(token, out var connection)) Authenticated(connection, true);
            // Reclassification starts admission at its own current time.
            now = _clock.Elapsed;
            if (_prefabs.PreparationFinal)
            {
                _host.SetHostManifestFinal(now);
                if (!_prefabs.FinalManifestValid) _host.InvalidateHostManifest();
            }
            _host.Tick(now);
            PublishWorld(now);
        }
        else if (_server != null && !_server.Started && _client != null && _client.Started)
            _guest.Tick(now, _client.Connection?.Authenticated == true, _prefabs.WarehouseRegistered, _prefabs.OfficerRegistered, _prefabs.CheckpointRegistered, _prefabs.PreparationFinal);
        RefreshPump();
    }
    private void ReceiveHello(NetworkConnection connection, OrganizedCrimeOcHelloBroadcastV1 message)
    {
        var frame = OcHelloBroadcast.TakeHello();
        if (!ListenHost || !connection.Authenticated || OcPeerConnectionClassifier.Classify(connection) != OcPeerConnectionKind.Remote) return;
        _host.Hello(connection.ClientId, connection.Pointer.ToInt64(), frame, _clock.Elapsed);
        RefreshPump();
    }
    private void ReceiveReject(OrganizedCrimeOcRejectBroadcastV1 message)
    {
        var frame = OcHelloBroadcast.TakeReject();
        if (_server == null || _server.Started || !_activity.GuestRegistered) return;
        if (!OcBroadcastCodec.TryReject(frame, out var version, out var reason)) return;
        _guest.Reject(version, reason);
        RefreshPump();
    }
    private void SendHello(byte[] frame) => OcHelloBroadcast.Send(frame,
        () => _client!.Broadcast(new OrganizedCrimeOcHelloBroadcastV1(), Channel.Reliable));
    public void SendReject(long token, string version, OcRejectReason reason)
    {
        if (!OcPeerBroadcastStartup.Available) return;
        var frame = OcBroadcastCodec.Reject(version, reason);
        OcHelloBroadcast.Send(frame, () => _server!.Broadcast(_connections[token], new OrganizedCrimeOcRejectBroadcastV1(), true, Channel.Reliable));
    }
    public void DisconnectAfterNotice(long token)
    {
        var peer = _connections[token];
        OcPeerObserverHold.Disconnected(peer);
        _closing[token] = (peer.ClientId, _clock.Elapsed + TimeSpan.FromMilliseconds(750));
        RefreshPump();
    }

    internal void FlushRefusals(TimeSpan now)
    {
        foreach (var (token, item) in _closing.ToArray())
        {
            if (now < item.Until) continue;
            _closing.Remove(token);
            // A client that read the notice normally already left. Never
            // close the replacement if its native ID has since been reused.
            if (!_connectionTokens.TryGetValue(item.Id, out var current) || current != token ||
                !_connections.TryGetValue(token, out var connection) || _server == null ||
                !_server.Clients.TryGetValue(item.Id, out var active) || active == null ||
                active.Pointer.ToInt64() != token || connection.ClientId != item.Id) continue;
            connection.Disconnect(immediately: false);
        }
    }

    public void Disconnect(long token)
    {
        var connection = _connections[token];
        try { OcPeerObserverHold.Disconnected(connection); }
        // Membership is already revoked. Allow the reliable version notice
        // to leave before closing this peer, even on a local transport.
        finally { connection.Disconnect(immediately: false); }
    }
    public void RebuildObservers(long token) => OcPeerObserverHold.Admit(_connections[token]);
    public (int Observed, int Spawned) CountObservers(long token) => OcPeerObserverHold.CountObservers(_connections[token]);
    public void Notify(string text)
    {
        var banner = new FishWarehouseHudBannerTarget();
        if (banner.IsAvailable()) banner.ShowText(text);
    }
    public void Log(string text) => OrganizedCrimeLog.Receipt(text);
    public void Stop()
    {
        if (_closing.Count > 0) SafeCleanup(() => FlushRefusals(TimeSpan.MaxValue));
        _closing.Clear();
        ClearWorld();
        SafeCleanup(_activity.Stop);
        _host.Reset(); _guest.Disconnected(); SafeCleanup(OcPeerObserverHold.ResetOwned); _connections.Clear(); _connectionTokens.Clear(); _unclassified.Clear(); _nextTick = default;
        try
        {
            if (_server != null)
            {
                if (_authenticated != null) SafeCleanup(() => _server.OnAuthenticationResult -= _authenticated);
                if (_remoteState != null) SafeCleanup(() => _server.OnRemoteConnectionState -= _remoteState);
            }
            if (_client != null)
            {
                if (_clientState != null) SafeCleanup(() => _client.OnClientConnectionState -= _clientState);
            }
        }
        finally { _server = null; _client = null; }
    }
    private static void SafeCleanup(Action action)
    {
        try { action(); }
        catch { OcPeerHoldStartup.DisableHold(); }
    }
    public void Dispose()
    {
        _prefabs.PreparationCompleted -= ManifestPrepared;
        _prefabs.ManifestInvalidated -= ManifestInvalidated;
        Stop();
    }
}
