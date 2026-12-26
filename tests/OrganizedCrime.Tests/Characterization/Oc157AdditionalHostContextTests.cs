using OrganizedCrime.Runtime;
using OrganizedCrime.Model;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class Oc157AdditionalHostContextTests
{
    [Theory]
    [InlineData("Chapter3PresentationCommandRouterTests+FakeContext", "FakeEpoch55HostContext", "55", "fixed")]
    [InlineData("Chapter3PresentationProjectorTests+FakeContext", "FakeEpoch44HostContext", "44", "fixed")]
    [InlineData("Chapter3PresentationServiceTests+FakeContext", "FakeEpoch33HostContext", "33", "fixed")]
    [InlineData("Chapter3RecoveryRuntimeTests+FakeContext", "FakeEpoch66HostContext", "66", "fixed")]
    [InlineData("Chapter3WeeklyCutsRuntimeTests+FakeContext", "FakeEpoch22HostContext", "22", "fixed")]
    [InlineData("DeliveryHoldWarnOnceTests+FakeContext", "FakeEpoch66HostContext", "66", "fixed")]
    [InlineData("Chapter3CheckpointServiceTests+Ch3FakeContext", "FakeStatusEpoch33HostContext", "33", "status")]
    [InlineData("Release1StoryRuntimeServiceTests+FakeContext", "FakeStatusEpoch33HostContext", "33", "status")]
    [InlineData("Release1PhonePresentationAttemptTests+FakeContext", "FakeMutableEpoch33HostContext", "33", "mutable")]
    [InlineData("Release1PresentationReceiptTests+FakeContext", "FakeMutableEpoch33HostContext", "33", "mutable")]
    public void Oc157_context_variant_preserves_epoch_mutability_and_status(string original, string replacement, string epoch, string kind)
    {
        var type = GetType().Assembly.GetType("OrganizedCrime.Tests." + original)
            ?? GetType().Assembly.GetType("OrganizedCrime.Tests.TestKit." + replacement);
        var host = (IRelease1StoryHostContext)Activator.CreateInstance(type!, true)!;
        Assert.Equal(Release1StoryHostContextReadStatus.Ready, host.TryRead(out var first));
        Assert.Equal(Release1StoryHostContextReadStatus.Ready, host.TryRead(out var again));
        Assert.Equal(first, again); Assert.Equal("76561190000000001", first.PlayerId);
        Assert.Equal(1, first.LoadEpoch); Assert.Equal(Path.GetTempPath(), first.ActiveSaveFolder);
        Assert.Equal(string.Concat(Enumerable.Repeat(epoch, 16)), first.SessionEpoch.ToString("N"));
        if (kind == "status")
        {
            type!.GetProperty("Status")!.SetValue(host, Release1StoryHostContextReadStatus.Pending);
            Assert.Equal(Release1StoryHostContextReadStatus.Pending, host.TryRead(out again)); Assert.Equal(first, again);
        }
        if (kind == "mutable")
        {
            var replacementSnapshot = first with { PlayerId = "other", LoadEpoch = 9 };
            type!.GetProperty("Snapshot")!.SetValue(host, replacementSnapshot);
            Assert.Equal(Release1StoryHostContextReadStatus.Ready, host.TryRead(out again)); Assert.Equal(replacementSnapshot, again);
        }
    }
}
