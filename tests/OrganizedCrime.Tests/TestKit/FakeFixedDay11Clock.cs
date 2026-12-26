using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: preserves the characterized clock variant; see OC-157-steps.md.
#pragma warning disable CS0067 // These events intentionally never fire, as in the original copies.
internal sealed class FakeFixedDay11Clock : IChapter3DayClock
{
    public event Action? DayPassed;
    public event Action? WeekPassed;

    public bool TryReadElapsedDays(out int elapsedDays)
    {
        elapsedDays = 11;
        return true;
    }
}
#pragma warning restore CS0067
