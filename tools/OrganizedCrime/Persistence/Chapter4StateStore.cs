using OrganizedCrime.Core.Persistence;
using OrganizedCrime.Model;

namespace OrganizedCrime.Persistence;

internal delegate Release1StoryHostContextReadStatus Chapter4ReadHost(out Release1StoryHostContextSnapshot context);

/// <summary>Bound to one ready load. Only publish objectives returned by Load
/// after a successful write. Reopen on a new session, player or slot.</summary>
internal sealed class Chapter4StateStore
{
    private readonly Chapter4ReadHost _readHost;
    private readonly Release1StoryHostContextSnapshot _bound;
    private readonly SidecarStore<Chapter4SaveEnvelope> _store;
    private readonly object _gate;
    private SidecarLoadResult<Chapter4SaveEnvelope>? _checkpoint;
    private bool _commitWithGame;
    private bool _conflict;
    private Chapter4SaveEnvelope? _baseline;
    private Chapter4SaveEnvelope? _working;

    public string FilePath => _store.Path.SidecarFilePath;
    internal bool HasCheckpoint { get { lock (_gate) return _checkpoint is not null; } }

    public static bool TryOpen(Chapter4ReadHost readHost, Chapter3State? chapter,
        out Chapter4StateStore? store, ISidecarFileSystem? files = null, bool commitWithGame = false)
    {
        store = null;
        if (chapter?.Phase != Chapter3Phase.Active ||
            !TryBind(readHost, files, out var candidate) || candidate!._bound.PlayerId != chapter.PlayerId)
            return false;
        candidate._commitWithGame = commitWithGame;
        store = candidate;
        return true;
    }

    // Only the lifecycle uses this handle, without publishing it to gameplay.
    internal static bool TryBind(Chapter4ReadHost readHost, ISidecarFileSystem? files,
        out Chapter4StateStore? store)
    {
        store = null;
        if (readHost(out var host) != Release1StoryHostContextReadStatus.Ready ||
            host.SessionEpoch == Guid.Empty || host.LoadEpoch < 0 ||
            string.IsNullOrWhiteSpace(host.PlayerId) ||
            !SidecarPath.TryValidate(host.ActiveSaveFolder, "chapter4.json", SidecarPathWording.Short, out var path, out _))
            return false;
        store = new Chapter4StateStore(readHost, host, path!, files ?? new SidecarDefaultFileSystem());
        return true;
    }

    private Chapter4StateStore(Chapter4ReadHost readHost, Release1StoryHostContextSnapshot bound,
        SidecarPath path, ISidecarFileSystem files)
    {
        _readHost = readHost;
        _bound = bound;
        _gate = SidecarLocks.For(path.SidecarFilePath);
        _store = new(path, files, new SidecarStoreOptions<Chapter4SaveEnvelope>
        {
            CreateEmpty = () => new(bound.PlayerId, Chapter4Story.Initial, 0),
            Deserialize = json => Chapter4SaveCodec.Decode(json, bound.PlayerId),
            SerializeForValidation = Chapter4SaveCodec.Encode,
            SerializeForWrite = Chapter4SaveCodec.Encode,
            MergeCurrent = Merge
        });
    }

    private bool IsCurrent() =>
        _readHost(out var host) == Release1StoryHostContextReadStatus.Ready && host == _bound &&
        Directory.Exists(_store.Path.ActiveSaveFolder);

    public SidecarLoadResult<Chapter4SaveEnvelope> Load()
    {
        lock (_gate)
        {
            if (!IsCurrent() || _checkpoint is not null || _conflict)
                return new(false, SidecarLoadStatus.Failed, null, "Unavailable",
                    "Chapter 4 save context is unavailable.", null, SidecarIoFailure.None);
            _store.TryLoad(out var result);
            if (_working is not null)
            {
                if (result.Envelope != _baseline)
                    return new(false, SidecarLoadStatus.Failed, null, "Conflict",
                        "Chapter 4 changed outside this load.", null, result.IoFailure);
                return result with { Envelope = _working, Status = SidecarLoadStatus.Loaded };
            }
            return result;
        }
    }

    public bool TryStartFinale(Chapter3State source, bool warehouseReady, long revision) =>
        source.PlayerId == _bound.PlayerId && Advance(revision, story => story.StartFinale(source, warehouseReady));

    public bool TryApply(Chapter4Event result, long revision, int elapsedDay) =>
        Advance(revision, story => story.Apply(result, revision, elapsedDay));

    private bool Advance(long revision, Func<Chapter4Story, Chapter4Story> transition)
    {
        lock (_gate)
        {
            var current = Load().Envelope;
            if (current is null || current.Dock is not null || current.Story.Revision != revision || current.PendingObjective is not null)
                return false;
            var next = transition(current.Story);
            if (next == current.Story)
                return false;
            // A failed finale returns to Waiting and has no objective to display.
            var ack = next.Stage == Chapter4Stage.Waiting ? next.Revision : revision;
            return Update(current, new(_bound.PlayerId, next, ack));
        }
    }

    public bool TryAcknowledge(long revision)
    {
        lock (_gate)
        {
            var current = Load().Envelope;
            if (current is null || revision <= 0 || current.Story.Revision != revision)
                return false;
            return current.AcknowledgedRevision == revision ||
                Update(current, current with { AcknowledgedRevision = revision });
        }
    }

    // A session acts on exactly one displayed version. Both the story and the
    // business change in a single atomic replacement, never two commits.
    internal bool TryCommit(Chapter4SaveEnvelope expected, Chapter4Story story, Chapter4Dock dock)
    {
        lock (_gate)
        {
            if (expected.PendingObjective is not null || Load().Envelope != expected ||
                !dock.ValidFor(story)) return false;
            var ack = story.Stage == Chapter4Stage.Waiting ? story.Revision : expected.Story.Revision;
            return Update(expected, new(_bound.PlayerId, story, ack, dock));
        }
    }

    // A live wallet reverts to the last native save on quit. Keep the same
    // boundary for the chapter, including the intent and its settlement.
    // Standalone repositories can still persist each accepted transition.
    private bool Update(Chapter4SaveEnvelope current, Chapter4SaveEnvelope next)
    {
        if (!_commitWithGame) return _store.TryUpdate(next, out _);
        if (!Merge(current, next).Proceed) return false;
        _baseline ??= current;
        _working = next;
        return true;
    }

    private SidecarMergeOutcome<Chapter4SaveEnvelope> Merge(Chapter4SaveEnvelope current, Chapter4SaveEnvelope next)
    {
        var revision = current.Story.Revision;
        var valid = current.AcknowledgedRevision == revision
            ? next.Dock is null
                ? current.Dock is null && next.Story.Revision == revision + 1
                : next.Dock.Version == (current.Dock?.Version ?? 0) + 1 &&
                    (next.Story == current.Story || next.Story.Revision == revision + 1)
            : next.Story == current.Story && next.Dock == current.Dock && next.AcknowledgedRevision == revision;
        return valid && IsCurrent()
            ? SidecarMergeOutcome<Chapter4SaveEnvelope>.ProceedWith(next)
            : SidecarMergeOutcome<Chapter4SaveEnvelope>.Reject("Conflict", "Chapter 4 progress or host changed.");
    }

    // The native save can remove sidecars. Freeze all transitions until this
    // specific load has finished saving. Preserve rejected JSON verbatim.
    public bool TryBeginSave()
    {
        lock (_gate)
        {
            if (!IsCurrent() || _checkpoint is not null) return false;
            _store.TryLoad(out var result);
            if (!result.Succeeded && result.RawContents is null)
                return false;
            // Native cleanup can remove even an unreadable replacement.
            // Preserve that snapshot, never fold staged changes into it.
            if (_working is not null && result.Envelope != _baseline)
            {
                _conflict = true;
                _working = _baseline = null;
            }
            _checkpoint = result;
            return true;
        }
    }

    public bool TryFinishSave()
    {
        lock (_gate)
        {
            if (_checkpoint is not { } snapshot || !IsCurrent())
                return false;
            _store.TryLoad(out var now);
            if (now.IoFailure.Stage != SidecarIoStage.None || !IsCurrent())
                return false;
            if (_working is not null && (now.Status == SidecarLoadStatus.Empty || now.Envelope == _baseline))
            {
                if (!_store.TryPreserveRawContents(Chapter4SaveCodec.Encode(_working).Json!, out _))
                    return false;
            }
            else if (now.Status == SidecarLoadStatus.Empty && snapshot.Status != SidecarLoadStatus.Empty)
            {
                var contents = snapshot.RawContents ?? Chapter4SaveCodec.Encode(snapshot.Envelope!).Json!;
                if (!_store.TryPreserveRawContents(contents, out _))
                    return false; // Keep the snapshot for a retry.
            }
            else if (snapshot.Envelope != now.Envelope || snapshot.RawContents != now.RawContents)
            {
                _conflict = true;
                _working = _baseline = null;
                _checkpoint = null;
                return false; // Never revert a newer or externally changed file.
            }
            _working = _baseline = null;
            _checkpoint = null;
            return !_conflict;
        }
    }
}
