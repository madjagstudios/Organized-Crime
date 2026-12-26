using OrganizedCrime.Model;
using OrganizedCrime.Runtime;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class Oc157Round1HelperTests
{
    [Theory]
    [InlineData("Release1RoomWithNoNameHarness+FakeWorld+FakeSubscription")]
    [InlineData("Release1ShortNoticeHarness+FakeWorld+FakeSubscription")]
    [InlineData("Release1SmallCourtesyDepositTests+FakeWorld+FakeSubscription")]
    [InlineData("Release1TheEnvelopeHarness+FakeSubscription")]
    [InlineData("Release1WrongAddressHarness+FakeWorld+FakeSubscription")]
    public void Oc157_callback_subscription_marks_disposed_before_callback_and_preserves_failures(string original)
    {
        var type = Resolve(original, "FakeCallbackDropSubscription");
        IRelease1SmallCourtesyDropSubscription? subscription = null;
        var calls = 0;
        var failure = new InvalidOperationException("callback failure");
        subscription = (IRelease1SmallCourtesyDropSubscription)Activator.CreateInstance(type, "drop-157", (Action)(() =>
        {
            calls++;
            subscription!.Dispose();
            throw failure;
        }))!;
        Assert.Equal("drop-157", subscription.DeadDropGuid);
        Assert.Same(failure, Assert.Throws<InvalidOperationException>(() => subscription.Dispose()));
        subscription.Dispose();
        Assert.Equal(1, calls);
        Assert.Equal("drop-157", subscription.DeadDropGuid);
    }

    [Theory]
    [InlineData("Release1RoomWithNoNameHarness+FakeWorld+WorldSnapshot")]
    [InlineData("Release1ShortNoticeHarness+FakeWorld+WorldSnapshot")]
    [InlineData("Release1WrongAddressHarness+FakeWorld+WorldSnapshot")]
    public void Oc157_world_snapshot_retains_dictionary_identity_and_cash(string original)
    {
        var type = Resolve(original, "WorldInventorySnapshot");
        var slots = new Dictionary<string, Dictionary<int, Release1SmallCourtesySlotSnapshot>>();
        var snapshot = Activator.CreateInstance(type, slots, 157.5f)!;
        Assert.Same(slots, type.GetProperty("DropSlots")!.GetValue(snapshot));
        Assert.Equal(157.5f, type.GetProperty("CashBalance")!.GetValue(snapshot));
        slots["drop-157"] = new();
        Assert.Single((Dictionary<string, Dictionary<int, Release1SmallCourtesySlotSnapshot>>)type.GetProperty("DropSlots")!.GetValue(snapshot)!);
        Assert.Equal(snapshot, Activator.CreateInstance(type, slots, 157.5f));
        Assert.NotEqual(snapshot, Activator.CreateInstance(type, slots, 0f));
    }

    [Theory]
    [InlineData("PostBenziesProofRuntimeTests+ProofRead")]
    [InlineData("Release1TransitionPublisherServiceTests+ReaderResult")]
    public void Oc157_unlock_read_payload_retains_status_and_snapshot(string original)
    {
        var type = Resolve(original, "UnlockReadResult");
        var snapshot = default(Release1PostBenziesUnlockSnapshot);
        var result = Activator.CreateInstance(type, Release1PostBenziesUnlockReadStatus.Pending, snapshot)!;
        Assert.Equal(Release1PostBenziesUnlockReadStatus.Pending, type.GetProperty("Status")!.GetValue(result));
        Assert.Equal(snapshot, type.GetProperty("Snapshot")!.GetValue(result));
    }

    private static Type Resolve(string original, string shared) =>
        typeof(Oc157Round1HelperTests).Assembly.GetType("OrganizedCrime.Tests." + original)
        ?? typeof(Oc157Round1HelperTests).Assembly.GetType("OrganizedCrime.Tests.TestKit." + shared, throwOnError: true)!;
}
