using OrganizedCrime.Core.Multiplayer;
using OrganizedCrime.Model;

namespace OrganizedCrime.Runtime;

internal interface IChapter4Waterfront : IDisposable
{
    void PrepareLanding(Chapter4Site? site);
    void PrepareFamilyScreen() { }
    bool Update(Model.Chapter4Dock dock, float delta);
}

// Share the established input, cursor and GUI implementation. Scene reads
// and file reads run on a bounded update, never in a Unity repaint.
internal sealed class Chapter4DockHost : IDisposable
{
    private readonly Chapter4DockController _controller;
    private readonly Release1DecisionPromptHost _prompt;
    private readonly Action<string> _warn;
    private float _untilPoll;
    private bool _suspended;
    private bool _faulted;
    private bool _worldFault;
    private bool _disposed;
    private readonly IChapter4Waterfront? _waterfront;
    internal OcPierView PresentedPier { get; private set; }

    internal static OcPierView View(Chapter4Dock dock)
    {
        var trip = dock.Trip;
        int level = dock.Accounts.PierLevel;
        int units = trip is { ClaimUnits: > 0 } ? trip.ClaimUnits : trip is { IsClosed: false } ? trip.Staged : 0;
        return new(level, dock.Freight, dock.StorageLimit, units,
            trip?.Stats.Capacity ?? Chapter4PierPlan.For(level).Units,
            trip?.Stage is Chapter4ShipmentStage.Underway or Chapter4ShipmentStage.Decision);
    }
    internal FederalRaidScene? Raids { get; init; }
    internal Chapter4Reminder? Reminder => _controller.Reminder;

    internal Chapter4DockHost(Chapter4DockController controller, IRelease1DecisionPromptPlatform platform,
        Action<string> warn, IChapter4Waterfront? waterfront = null)
    {
        _controller = controller;
        _prompt = new(() => controller.Card, platform, warn);
        _warn = warn;
        _waterfront = waterfront;
    }

    internal void Update(float delta, bool canInteract)
    {
        if (_disposed || _faulted) return;
        try
        {
            _untilPoll -= delta;
            var wasOpen = _prompt.ModalOpen;
            if (_untilPoll <= 0 || wasOpen && _controller.ClockChanged())
            {
                _controller.Refresh();
                Raids?.Poll(_controller);
                if (_controller.Desktop?.Inside == true) _waterfront?.PrepareFamilyScreen();
                if (!_worldFault && _controller.Waterfront is null)
                {
                    try { _waterfront?.PrepareLanding(_controller.LoadingSite); }
                    catch (Exception ex) { _warn($"Dock landing unavailable ({ex.GetType().Name})."); }
                }
                _untilPoll = 0.35f;
            }
            // Keep the ground in place during transient save/read holds.
            if (!_worldFault && _controller.Waterfront is { } dock)
            {
                try
                {
                    bool loaded = _waterfront?.Update(dock, delta) == true;
                    if (_waterfront is not null) PresentedPier = View(dock);
                    if (loaded) _controller.LoaderArrived(dock);
                }
                catch (Exception ex)
                {
                    _worldFault = true;
                    _controller.DisableScenery();
                    _warn($"Dock scenery held until next load ({ex}).");
                }
            }
            _suspended = !canInteract;
            if (!_suspended) _prompt.Update();
            else if (wasOpen) _prompt.OnPreSceneChange();
            if (wasOpen && !_prompt.ModalOpen) EndVisit();
        }
        catch (Exception ex) { Disable(ex); }
    }

    internal void Draw()
    {
        if (_disposed || _faulted || _suspended) return;
        try
        {
            var wasOpen = _prompt.ModalOpen;
            _prompt.OnGUI();
            if (wasOpen && !_prompt.ModalOpen) EndVisit();
        }
        catch (Exception ex) { Disable(ex); }
    }

    // Both the logoff button and the keyboard must discard a pending quote.
    private void EndVisit()
    {
        _controller.Dismiss();
        _untilPoll = 0;
    }

    private void Disable(Exception ex)
    {
        Raids?.Reset();
        _faulted = true;
        _warn($"Dock interaction disabled for this load ({ex.GetType().Name}).");
        _controller.Reset();
        try { _prompt.OnPreSceneChange(); }
        catch (Exception cleanup) { _warn($"Dock cursor restore failed ({cleanup.GetType().Name})."); }
    }

    internal void Reset()
    {
        if (_disposed) return;
        LeaveScene();
        _worldFault = false;
        _controller.EnableScenery();
        _untilPoll = 0;
        _faulted = false;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        LeaveScene();
    }

    private void LeaveScene()
    {
        _suspended = true;
        // Invalidate office links and return camera control before the monitor
        // disappears. A failed native cleanup must not skip the remaining owners.
        PresentedPier = default;
        _controller.LeaveScene();
        try
        {
            if (_disposed) _prompt.Dispose();
            else _prompt.OnPreLoad();
        }
        finally
        {
            try { Raids?.Reset(); }
            finally { _waterfront?.Dispose(); }
        }
    }
}
