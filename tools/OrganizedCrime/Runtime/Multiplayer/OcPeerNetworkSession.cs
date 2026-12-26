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
    public Action? Pump => _activity.Pump;

    public IReadOnlyList<string> ReadAdmission()
    {
        if (ListenHost) return MultiplayerQaStatus.FormatHostAdmission(_host.ReadStatus(_clock.Elapsed), _prefabs);
        var role = MultiplayerQaStatus.PeerRole(_server?.Started ?? false, _client?.Started ?? false);
        return new[] { MultiplayerQaStatus.FormatGuestAdmission(role, _guest.ReadStatus(), _prefabs) };
    }

    internal OcPeerNetworkSession(OcPrefabRegistry prefabs, string version)
    {
        _prefabs = prefabs;
        _activity = new OcPeerSessionActivity(RegisterHello, RegisterReject,
            () => _server?.UnregisterBroadcast(_hello), () => _client?.UnregisterBroadcast(_reject), Tick);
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
                foreach (var connection in _server.Clients.Values)
                    if (connection.Authenticated) Authenticated(connection, true);
            }
            else if (_client.Started) BeginGuest();
        }
        catch
        {
            OcPeerHoldStartup.Admission.DisableHold();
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
        if (!success || connection == null || connection.IsLocalClient || !ListenHost) return;
        if (_activity.AwaitLocalIdentity(_client!.Connection?.Authenticated == true, _clock.Elapsed)) return;
        RegisterRemote(connection);
    }

    private void RegisterRemote(NetworkConnection connection)
    {
        var token = connection.Pointer.ToInt64();
        if (_connectionTokens.TryGetValue(connection.ClientId, out var previous) && previous != token)
            _connections.Remove(previous);
        _connectionTokens[connection.ClientId] = token;
        _connections[token] = connection;
        try
        {
            if (OcPeerBroadcastStartup.Available) _activity.RemoteAuthenticated();
        }
        catch { OcPeerHoldStartup.Admission.DisableHold(); }
        _host.Connected(connection.ClientId, token, _clock.Elapsed);
        if (_prefabs.PreparationFinal) ManifestPrepared();
        RefreshPump();
    }

    private void RemoteState(NetworkConnection connection, RemoteConnectionStateArgs args)
    {
        if (args.ConnectionState != RemoteConnectionState.Stopped) return;
        var token = connection.Pointer.ToInt64();
        _host.Disconnected(connection.ClientId, token);
        _connections.Remove(token);
        if (_connectionTokens.TryGetValue(connection.ClientId, out var current) && current == token)
            _connectionTokens.Remove(connection.ClientId);
        if (_connections.Count == 0) _activity.LastRemoteDisconnected();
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
            foreach (var connection in _server.Clients.Values)
                if (connection.Authenticated) Authenticated(connection, true);
        }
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
        _client!.RegisterBroadcast(_reject);
    }
    private void RefreshPump() => _activity.Refresh(_host.HasPeers, !_guest.Finished);
    private void Tick()
    {
        var now = _clock.Elapsed;
        if (ListenHost && _activity.TakeIdentityCheck(_client!.Connection?.Authenticated == true, now))
        {
            // Snapshot before refusals can mutate the server collection.
            var remaining = new List<NetworkConnection>();
            foreach (var connection in _server!.Clients.Values)
                if (connection.Authenticated && !connection.IsLocalClient &&
                    !_connections.ContainsKey(connection.Pointer.ToInt64()))
                    remaining.Add(connection);
            foreach (var connection in remaining)
                if (ListenHost && connection.Authenticated && !connection.IsLocalClient)
                    RegisterRemote(connection);
            RefreshPump();
        }
        if (now < _nextTick) return;
        _nextTick = now + TimeSpan.FromSeconds(1);
        if (ListenHost)
        {
            if (_prefabs.PreparationFinal)
            {
                _host.SetHostManifestFinal(now);
                if (!_prefabs.FinalManifestValid) _host.InvalidateHostManifest();
            }
            _host.Tick(now);
        }
        else if (_server != null && !_server.Started && _client != null && _client.Started)
            _guest.Tick(now, _client.Connection?.Authenticated == true, _prefabs.WarehouseRegistered, _prefabs.OfficerRegistered, _prefabs.CheckpointRegistered, _prefabs.PreparationFinal);
        RefreshPump();
    }
    private void ReceiveHello(NetworkConnection connection, OrganizedCrimeOcHelloBroadcastV1 message)
    {
        var frame = OcHelloBroadcast.TakeHello();
        if (!ListenHost || connection.IsLocalClient || !connection.Authenticated) return;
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
    public void Disconnect(long token) => _connections[token].Disconnect(true);
    public void RebuildObservers(long token) => _server!.Objects.RebuildObservers(_connections[token], false);
    public (int Observed, int Spawned) CountObservers(long token) => OcPeerObserverHold.CountObservers(_connections[token]);
    public void Notify(string text)
    {
        var banner = new FishWarehouseHudBannerTarget();
        if (banner.IsAvailable()) banner.ShowText(text);
    }
    public void Log(string text) => OrganizedCrimeLog.Receipt(text);
    public void Stop()
    {
        SafeCleanup(_activity.Stop);
        _host.Reset(); _guest.Disconnected(); OcPeerObserverHold.ResetOwned(); _connections.Clear(); _connectionTokens.Clear(); _nextTick = default;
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
        catch { OcPeerHoldStartup.Admission.DisableHold(); }
    }
    public void Dispose()
    {
        _prefabs.PreparationCompleted -= ManifestPrepared;
        _prefabs.ManifestInvalidated -= ManifestInvalidated;
        Stop();
    }
}
