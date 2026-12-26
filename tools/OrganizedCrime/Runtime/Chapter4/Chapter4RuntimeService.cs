using OrganizedCrime.Core.Persistence;
using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime.Release1.World;

namespace OrganizedCrime.Runtime;

// One store per load. A separate opt-in interaction verifies the scene and slot.
internal sealed class Chapter4RuntimeService
{
    private readonly IRelease1StoryHostContext _host;
    private readonly Func<Chapter3State?> _chapter;
    private readonly Action<string> _warn;
    private readonly ISidecarFileSystem? _files;
    private bool _saving;
    private bool _retry;
    private Chapter4StateStore? _capture;
    private bool _verifiedSite;

    public Chapter4RuntimeService(IRelease1StoryHostContext host, Func<Chapter3State?> chapter,
        Action<string> warn, ISidecarFileSystem? files = null)
    {
        _host = host;
        _chapter = chapter;
        _warn = warn;
        _files = files;
    }

    internal Chapter4StateStore? Store { get; private set; }

    public void OnPreLoad()
    {
        Store = null;
        _capture = null;
        _verifiedSite = false;
        _saving = _retry = false;
    }

    public void OnLoadComplete()
    {
        if (_saving || _retry || Store is not null) return;
        if (Chapter4StateStore.TryOpen(_host.TryRead, _chapter(), out var store, _files, commitWithGame: true))
            Store = store;
    }

    public void OnSaveStart()
    {
        if (_saving) return;
        if (_retry) Finish();
        if (_retry) return;
        OnLoadComplete(); // Chapter 3 or the host may have become ready late.
        _capture = Store;
        if (_capture is null && !Chapter4StateStore.TryBind(_host.TryRead, _files, out _capture)) return;
        _saving = _capture!.TryBeginSave();
        if (!_saving) _warn("Chapter 4 save could not be captured. Check host and slot availability.");
    }

    internal void SetSiteVerified(bool verified) => _verifiedSite = verified;

    internal bool Eligible(Chapter4Story story, IChapter3WarehouseAcquisition? ownership) =>
        _chapter() is { } source && ownership is not null && source.MadeProductIds.Count > 0 &&
        ownership.IsOwnershipSettled() && ownership.IsOwned() && story.StartFinale(source, true) != story;

    internal Chapter4Session? OpenSession(IGameTimeWorld clock)
    {
        if (_saving || _retry || !_verifiedSite || _chapter()?.Phase != Chapter3Phase.Active)
            return null;
        OnLoadComplete();
        if (Store is null || _host.TryRead(out var host) != Release1StoryHostContextReadStatus.Ready ||
            clock.TryReadContext(out var current) != Release1SmallCourtesyWorldReadStatus.Ready ||
            current != host || clock.TryReadCanonicalTotalMinutes(out var minutes) != Release1SmallCourtesyWorldReadStatus.Ready ||
            !double.IsFinite(minutes) || minutes < 0 || minutes >= long.MaxValue) return null;
        return new Chapter4Session(Store, (long)minutes);
    }

    // Called only by an explicit introduction action after site verification.
    // Re-read all gates. A cached phone offer grants no authority to start.
    internal bool TryIntroduce(IGameTimeWorld clock, bool siteReady,
        IChapter3WarehouseAcquisition? ownership, IChapter3ProductionDemandWorld? products)
    {
        SetSiteVerified(siteReady);
        if (!siteReady || _chapter() is not { } source || products is null || ownership is null) return false;
        try
        {
            if (!ownership.IsOwnershipSettled() || !ownership.IsOwned() ||
                !Chapter3DemandPolicy.TryPickProduct(source.MadeProductIds, source.LastProcessedElapsedDay / 7,
                    out var id) || id is null ||
                products.TryReadProductInfo(id, out var product) != Release1SmallCourtesyWorldReadStatus.Ready ||
                product is null || product.ProductId != id ||
                !Chapter3DemandPolicy.TryParseProductType(product.DrugTypeName, out var type)) return false;
            var session = OpenSession(clock);
            return session is not null && _chapter() == source && session.Start(source, true, siteReady, type, id);
        }
        catch (Exception ex)
        {
            _warn($"Chapter 4 introduction held ({ex.GetType().Name}).");
            return false;
        }
    }

    internal bool ReservesAssignment() => ReservedThrough() is not null;

    internal long? ReservedThrough()
    {
        if (_chapter() is not { } source ||
            Store?.Load().Envelope is not { Dock.Order: not null } saved) return null;
        return saved.PlayerId == source.PlayerId &&
            source.LastProcessedElapsedDay - saved.Story.LastChangedDay is >= 0 and <= 4
            ? saved.Story.LastChangedDay + 4L : null;
    }

    public void OnSaveComplete()
    {
        if (!_saving && !_retry) return;
        _saving = false;
        Finish();
    }

    private void Finish()
    {
        if (_capture!.TryFinishSave())
        {
            _retry = false;
            return;
        }

        _retry = _capture.HasCheckpoint;
        _warn(_retry
            ? "Chapter 4 recovery is pending. Retry before leaving this save."
            : "Chapter 4 changed outside this session. Kept the external file. Reload before using the Dock.");
    }
}
