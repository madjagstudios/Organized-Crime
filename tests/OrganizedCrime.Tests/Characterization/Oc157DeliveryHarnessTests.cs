using OrganizedCrime.Model;
using OrganizedCrime.Runtime;
using OrganizedCrime.Tests.TestKit;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class Oc157DeliveryHarnessTests
{
    [Theory]
    [InlineData("Chapter3EmergencySupplyRuntimeTests")]
    [InlineData("DeliveryHoldWarnOnceTests")]
    public void Oc157_delivery_harness_keeps_shared_world_wiring_and_lifecycle_order(string owner)
    {
        var type = GetType().Assembly.GetType("OrganizedCrime.Tests." + owner + "+Harness")
            ?? GetType().Assembly.GetType("OrganizedCrime.Tests.TestKit.Chapter3DeliveryHarness");
        var harness = Activator.CreateInstance(type!, true)!;
        var service = (Chapter3RuntimeService)type!.GetProperty("Service")!.GetValue(harness)!;
        var world = type.GetProperty("World")!.GetValue(harness);
        var clock = (FakeClock)type.GetProperty("Clock")!.GetValue(harness)!;
        var repository = (FakeChapter3Repository)type.GetProperty("Repository")!.GetValue(harness)!;
        Assert.Same(world, service.DeadDropWorld); Assert.IsType<Chapter3Wallet>(service.Wallet);
        Assert.Equal(11, clock.ElapsedDays); Assert.Null(repository.Stored);
        type.GetMethod("Activate")!.Invoke(harness, null);
        Assert.NotNull(service.State); Assert.Equal(Chapter3Phase.Active, service.State!.Phase);
        Assert.Null(repository.Stored);
        type.GetMethod("TickTo")!.Invoke(harness, new object[] { 14 }); Assert.Equal(14, clock.ElapsedDays);
        Assert.Null(repository.Stored);
        service.Dispose();
    }
}
