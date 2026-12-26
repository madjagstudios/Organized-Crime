using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: preserves the characterized clock variant; see OC-157-steps.md.
internal sealed class FakeSweepClock : IChapter3DayClock
{
    public event Action? DayPassed { add { } remove { } }
    public event Action? WeekPassed { add { } remove { } }
    public bool TryReadElapsedDays(out int elapsedDays) { elapsedDays = 0; return true; }
}
