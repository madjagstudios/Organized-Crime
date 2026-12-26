using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: preserves the characterized clock variant; see OC-157-steps.md.
internal sealed class FakeClock : IChapter3DayClock
{
    public int ElapsedDays { get; set; }
    public bool Readable { get; set; } = true;
    public event Action? DayPassed;
    public event Action? WeekPassed;

    public bool TryReadElapsedDays(out int elapsedDays)
    {
        elapsedDays = ElapsedDays;
        return Readable;
    }

    public void RaiseDay() => DayPassed?.Invoke();

    public void RaiseWeek() => WeekPassed?.Invoke();
}
