using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: preserves the characterized clock variant; see OC-157-steps.md.
internal sealed class FakeMutableDay11Clock : IChapter3DayClock
{
    internal int Day = 11;
    public event Action? DayPassed { add { } remove { } }
    public event Action? WeekPassed { add { } remove { } }
    public bool TryReadElapsedDays(out int day) { day = Day; return true; }
}
