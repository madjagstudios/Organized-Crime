using S1API.Law;

namespace OrganizedCrime.Runtime;

/// <summary>
/// The game reads behind <see cref="IChapter3ArthurVisitConditions"/>. The player reads (on foot,
/// outdoors, pursuit level) come from the shared <see cref="IChapter3PlayerExposureReader"/>. Clear
/// of pursuit means a None level, which rules out wanted, investigating and lethal in one check.
/// Any fault reads as blocked; nothing here throws.
/// </summary>
public sealed class S1ApiChapter3ArthurVisitConditions : IChapter3ArthurVisitConditions
{
    public static IReadOnlyList<Native.NativeContract> Contracts => Native.NativeStoryContracts.S1ApiChapter3ArthurVisitConditions();

    private readonly Action<string> _warn;
    private readonly IChapter3PlayerExposureReader _exposure;
    private bool _disposed;

    public S1ApiChapter3ArthurVisitConditions(Action<string> warn, IChapter3PlayerExposureReader? exposure = null)
    {
        _warn = warn ?? throw new ArgumentNullException(nameof(warn));
        _exposure = exposure ?? new S1ApiChapter3PlayerExposureReader(warn);
    }

    public bool TryRead(out Chapter3ArthurVisitConditions conditions)
    {
        conditions = Chapter3ArthurVisitConditions.Blocked(false, false, false, "the visit conditions were unreadable.");
        if (_disposed)
            return false;
        try
        {
            if (!_exposure.TryRead(out var exposure))
            {
                conditions = Chapter3ArthurVisitConditions.Blocked(false, false, false, exposure.Detail);
                return false;
            }
            var clear = exposure.PursuitLevel == (int)PursuitLevel.None;
            conditions = exposure.OnFoot && exposure.Outdoors && clear
                ? Chapter3ArthurVisitConditions.Clear()
                : Chapter3ArthurVisitConditions.Blocked(exposure.OnFoot, exposure.Outdoors, clear, exposure.Detail);
            return true;
        }
        catch (Exception exception)
        {
            _warn($"Chapter 3 Arthur visit conditions failed closed: {exception.GetType().Name}.");
            conditions = Chapter3ArthurVisitConditions.Blocked(false, false, false, "the visit conditions threw.");
            return false;
        }
    }

    public void Dispose() => _disposed = true;
}
