using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

internal sealed class FakeSweepClock : IChapter3DayClock
{
    public event Action? DayPassed { add { } remove { } }
    public event Action? WeekPassed { add { } remove { } }
    public bool TryReadElapsedDays(out int elapsedDays) { elapsedDays = 0; return true; }
}
