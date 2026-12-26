using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

internal sealed class FakeZeroClock : IChapter3DayClock
{ public event Action? DayPassed { add { } remove { } } public event Action? WeekPassed { add { } remove { } } public bool TryReadElapsedDays(out int days) { days = 0; return true; } }
