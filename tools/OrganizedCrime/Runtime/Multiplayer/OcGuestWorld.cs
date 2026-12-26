using OrganizedCrime.Core.Multiplayer;

namespace OrganizedCrime.Runtime.Multiplayer;

// Local-only projections. The prefab registry and FishNet retain ownership of
// network objects. Never start a second campaign, storage or navigation owner.
internal sealed class OcGuestWorld : IOcGuestScene
{
    private readonly Action<string> _log, _warn;
    private const string Prefix = "Organized Crime · ";
    private readonly FishWarehouseStaffReturnBannerSender _banner = new(new FishWarehouseHudBannerTarget(), null, Prefix);
    private readonly Func<bool> _ready, _help;
    private float _hideIn;
    private bool _deferFacilities = true;
    private Chapter4Waterfront? _pier;
    private RuntimePropertyHost.GuestRoom? _warehouse;
    private SyndicateHqInteriorRuntime? _room;
    private SyndicateHqDoorObserver? _door;
    private float _poll;
    private bool _notified, _unlocked, _fault, _warned;
    private OcWorldState? _previous;

    internal OcGuestWorld(Action<string> log, Action<string> warn, Func<bool> ready, Func<bool> help)
    {
        _log = log;
        _warn = warn;
        _ready = ready;
        _help = help;
    }

    public void Present(OcWorldState state, float delta)
    {
        _unlocked = state.Unlocked;
        if (state.Pier.Level == 0)
        {
            _pier?.Dispose();
            _pier = null;
            _fault = false;
        }
        else if (!_fault)
        {
            try { (_pier ??= new(_log, () => false)).PresentGuest(state.Pier, delta); }
            catch (Exception ex) { _fault = true; Warn("pier", ex); }
        }

        // Prioritize the pier floor and split the three independent scene
        // searches over frames. They can be expensive on a crowded map.
        if (_deferFacilities && state.Pier.Level > 0) { _deferFacilities = false; return; }
        _poll -= delta;
        if (_poll <= 0 || state != _previous)
        {
            bool opening = state.Office && _room is null;
            try { PresentOffice(state.Office); } catch (Exception ex) { Warn("office", ex); }
            if (opening && _room != null) return;
            _previous = state;
            _poll = 2;
            try
            {
                if (state.Warehouse) (_warehouse ??= new()).TryPresent(state.Docks);
                else { _warehouse?.Dispose(); _warehouse = null; }
            }
            catch (Exception ex) { Warn("warehouse", ex); }
        }

        _room?.Present();
        if (_hideIn > 0 && (_hideIn -= delta) <= 0) _banner.Reset();
        if ((!_notified || _help()) && _ready())
            _notified = Explain("The host manages family jobs, storage and payments.") || _notified;
    }

    private bool Explain(string message)
    {
        if (!_banner.TryShow(Prefix + message)) return false;
        _hideIn = 5;
        return true;
    }

    private void PresentOffice(bool present)
    {
        if (!present)
        {
            ClearOffice();
            return;
        }
        if (_room is not null) return;
        _door ??= new SyndicateHqDoorObserver((door, generation) =>
        {
            if (_door?.IsCurrent(door, generation) == true && _ready())
                Explain(_unlocked ? "Family office · The host handles family business." : "The family office is locked.");
        }, _log);
        if (_door.CurrentFingerprint is null && !_door.TryAttach()) return;
        if (_door.CurrentFingerprint is not { } fingerprint) return;
        var room = new SyndicateHqInteriorRuntime(_log);
        if (!room.TryEnsure(fingerprint.Position)) { room.Dispose(); return; }
        _room = room;
        _log("OC guest family office ready without private storage.");
    }

    private void Warn(string part, Exception ex)
    {
        if (_warned) return;
        _warned = true;
        _warn($"OC guest {part} unavailable ({ex}).");
    }

    private void ClearOffice()
    {
        try { _door?.TryDispose(); }
        finally { _door = null; _room?.Dispose(); _room = null; }
    }

    public void Dispose()
    {
        _banner.Reset();
        try { _pier?.Dispose(); }
        finally
        {
            try { _warehouse?.Dispose(); }
            finally { ClearOffice(); }
        }
    }
}
