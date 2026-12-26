using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: preserves the characterized clock variant; see OC-157-steps.md.
internal sealed class FakeAlwaysReadableClock : IChapter3DayClock
{
    public int ElapsedDays { get; set; }
    public event Action? DayPassed;
    public event Action? WeekPassed;

    public bool TryReadElapsedDays(out int elapsedDays)
    {
        elapsedDays = ElapsedDays;
        return true;
    }

    public void RaiseDay() => DayPassed?.Invoke();

    public void RaiseWeek() => WeekPassed?.Invoke();
}
