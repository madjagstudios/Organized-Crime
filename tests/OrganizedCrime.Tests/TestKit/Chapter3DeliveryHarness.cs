using FakeContext = OrganizedCrime.Tests.TestKit.FakeEpoch66HostContext;
using FakeGate = OrganizedCrime.Tests.TestKit.FakeStoryGate;
using FakeRepository = OrganizedCrime.Tests.TestKit.FakeChapter3Repository;
using DeadDropFakeWorld = OrganizedCrime.Tests.Chapter3DeadDropRuntimeTests.FakeWorld;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

internal sealed class Chapter3DeliveryHarness
{
    public DeadDropFakeWorld World { get; } = new();
    public FakeRepository Repository { get; } = new();
    public FakeClock Clock { get; } = new() { ElapsedDays = 11 };
    public List<string> Logs { get; } = new();
    public Chapter3RuntimeService Service { get; }

    public Chapter3DeliveryHarness()
    {
        Service = new Chapter3RuntimeService(
            new FakeContext(), Repository, new FakeGate { Satisfied = true }, Clock, Logs.Add);
        Service.Wallet = new Chapter3Wallet(World);
        Service.DeadDropWorld = World;
    }

    public void Activate()
    {
        Service.OnPreLoad();
        Service.OnLoadComplete();
        Service.OnDayPassed();
    }

    public void TickTo(int elapsedDays)
    {
        Clock.ElapsedDays = elapsedDays;
        Service.OnDayPassed();
    }
}
